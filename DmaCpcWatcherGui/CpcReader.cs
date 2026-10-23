using System;
using System.Collections.Concurrent;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.IO.Ports;
using System.Text;
using System.Threading;

namespace DmaCpcWatcherGui
{
    public sealed class CpcReader : IDisposable
    {
        private readonly SerialPort port;
        private readonly int concentrationColumnIndex;

        private readonly ConcurrentQueue<CpcSample> queue =
            new ConcurrentQueue<CpcSample>();

        // DataReceived は1行ずつ届くとは限らないため、未完の行をここに溜める
        private readonly StringBuilder lineBuffer = new StringBuilder();
        private const int LineBufferSafetyLimit = 64 * 1024;

        private Stopwatch measurementStopwatch;
        private bool handlerAttached;

        /// <summary>
        /// OA STREAM の送出間隔（秒）。Start() の前に設定する。
        /// </summary>
        public double StreamIntervalSec { get; set; } = 1.0;

        /// <summary>
        /// 受信・パース中に発生した例外を通知する（黙殺しないため）。
        /// </summary>
        public event EventHandler<string> ErrorOccurred;

        public CpcReader(string portName, int baudRate, int concentrationColumnIndex)
        {
            this.concentrationColumnIndex = concentrationColumnIndex;

            port = new SerialPort(portName, baudRate, Parity.None, 8, StopBits.One)
            {
                DtrEnable = true,   // OpenCPC は DTR/CTS On が必要
                RtsEnable = true,
                ReadTimeout = 1000,
                WriteTimeout = 1000,
                NewLine = "\r"      // コマンド送信の終端は CR
            };
        }

        public void SetStopwatch(Stopwatch stopwatch)
        {
            measurementStopwatch = stopwatch;
        }

        public void Start()
        {
            if (!port.IsOpen)
                port.Open();

            // ストリームをきれいに保つため、エコーと応答メッセージを抑制
            SendCommand("OA ECHO OFF");
            Thread.Sleep(50);
            SendCommand("OA RESP OFF");
            Thread.Sleep(50);

            // 機器側から定期送出させる（これが無いとデータは来ない）
            string interval = StreamIntervalSec.ToString("0.0", CultureInfo.InvariantCulture);
            SendCommand("OA STREAM " + interval);
            Thread.Sleep(100);

            // 設定コマンドのエコー残りを捨ててから受信を始める
            port.DiscardInBuffer();
            lineBuffer.Clear();

            if (!handlerAttached)
            {
                port.DataReceived += Port_DataReceived;
                handlerAttached = true;
            }
        }

        public void Stop()
        {
            if (handlerAttached)
            {
                port.DataReceived -= Port_DataReceived;
                handlerAttached = false;
            }

            if (port.IsOpen)
            {
                try
                {
                    SendCommand("OA STREAM OFF");
                    Thread.Sleep(50);
                }
                catch (Exception ex)
                {
                    OnError("Failed to stop stream: " + ex.Message);
                }

                port.Close();
            }
        }

        public void ClearBuffer()
        {
            while (queue.TryDequeue(out _))
            {
            }
        }

        private void SendCommand(string command)
        {
            port.Write(command + "\r");
        }

        private void Port_DataReceived(object sender, SerialDataReceivedEventArgs e)
        {
            try
            {
                if (!port.IsOpen)
                    return;

                // ReadExisting は届いている分だけを返し、ブロックしない
                string chunk = port.ReadExisting();

                if (string.IsNullOrEmpty(chunk))
                    return;

                lineBuffer.Append(chunk);
                ExtractCompleteLines();

                // 終端文字が来ないまま肥大化した場合の保険
                if (lineBuffer.Length > LineBufferSafetyLimit)
                {
                    lineBuffer.Clear();
                    OnError("Line buffer overflowed without a line terminator; buffer cleared.");
                }
            }
            catch (Exception ex) when (
                ex is IOException ||
                ex is InvalidOperationException ||
                ex is ObjectDisposedException)
            {
                // ポートのクローズ/切断に伴う想定内の例外
                OnError("Receive (transient): " + ex.Message);
            }
            catch (Exception ex)
            {
                OnError("Receive: " + ex.Message);
            }
        }

        private void ExtractCompleteLines()
        {
            while (true)
            {
                string buf = lineBuffer.ToString();
                int idx = buf.IndexOfAny(new[] { '\r', '\n' });

                if (idx < 0)
                    break;

                string line = buf.Substring(0, idx).Trim();

                int removeLen = idx + 1;

                // CRLF はまとめて取り除く
                if (buf[idx] == '\r' &&
                    idx + 1 < buf.Length &&
                    buf[idx + 1] == '\n')
                {
                    removeLen++;
                }

                lineBuffer.Remove(0, removeLen);

                if (line.Length > 0)
                    ProcessLine(line);
            }
        }

        private void ProcessLine(string line)
        {
            if (!TryParseConcentration(line, out double concentration))
                return;

            double elapsedSec = measurementStopwatch != null
                ? measurementStopwatch.Elapsed.TotalSeconds
                : double.NaN;

            queue.Enqueue(new CpcSample
            {
                Timestamp = DateTime.Now,
                ElapsedSec = elapsedSec,
                Concentration = concentration,
                RawLine = line
            });
        }

        private bool TryParseConcentration(string line, out double concentration)
        {
            concentration = double.NaN;

            if (string.IsNullOrWhiteSpace(line))
                return false;

            string[] cols = line.Split(',');

            if (cols.Length <= concentrationColumnIndex)
                return false;

            string text = cols[concentrationColumnIndex].Trim();

            // ヘッダー行など数値でないものは弾く
            if (text.IndexOf("Conc", StringComparison.OrdinalIgnoreCase) >= 0)
                return false;

            return double.TryParse(
                text,
                NumberStyles.Float,
                CultureInfo.InvariantCulture,
                out concentration);
        }

        public double[] CollectSamplesUntil(
            double endElapsedSec,
            Stopwatch stopwatch,
            Func<bool> stopRequested,
            StreamWriter rawWriter,
            string experimentId,
            string conditionId,
            string commandId,
            string sampleName,
            double setHv,
            double hvAoVoltage,
            FlowPidController flowController)
        {
            var samples = new System.Collections.Generic.List<double>();

            while (stopwatch.Elapsed.TotalSeconds < endElapsedSec && !stopRequested())
            {
                while (queue.TryDequeue(out CpcSample sample))
                {
                    samples.Add(sample.Concentration);

                    double flowSetpoint = double.NaN;
                    double flowMeasured = double.NaN;
                    double flowAo = double.NaN;
                    double flowError = double.NaN;

                    if (flowController != null && flowController.IsRunning)
                    {
                        flowController.GetCurrentValues(
                            out flowSetpoint,
                            out flowMeasured,
                            out flowAo,
                            out flowError);
                    }

                    string safeRaw = sample.RawLine.Replace("\"", "\"\"");

                    rawWriter.WriteLine(
                        $"{sample.Timestamp:yyyy-MM-dd HH:mm:ss.fff}," +
                        $"{Csv(experimentId)},{Csv(conditionId)},{Csv(commandId)}," +
                        $"{sample.ElapsedSec:F6}," +
                        $"{Csv(sampleName)}," +
                        $"{setHv:F6}," +
                        $"{hvAoVoltage:F6}," +
                        $"{sample.Concentration:G8}," +
                        $"{flowSetpoint:G8}," +
                        $"{flowMeasured:G8}," +
                        $"{flowAo:G8}," +
                        $"{flowError:G8}," +
                        $"\"{safeRaw}\"");
                }

                rawWriter.Flush();
                Thread.Sleep(5);
            }

            return samples.ToArray();
        }

        private static string Csv(string text)
        {
            string value = text ?? string.Empty;
            return "\"" + value.Replace("\"", "\"\"") + "\"";
        }

        private void OnError(string message)
        {
            ErrorOccurred?.Invoke(this, message);
        }

        public void Dispose()
        {
            try
            {
                Stop();
            }
            catch (Exception ex)
            {
                OnError("Dispose/Stop: " + ex.Message);
            }

            if (handlerAttached)
            {
                port.DataReceived -= Port_DataReceived;
                handlerAttached = false;
            }

            port.Dispose();
        }

        private struct CpcSample
        {
            public DateTime Timestamp;
            public double ElapsedSec;
            public double Concentration;
            public string RawLine;
        }
    }
}
