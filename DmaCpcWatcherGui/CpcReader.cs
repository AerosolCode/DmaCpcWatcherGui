using System;
using System.Collections.Concurrent;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.IO.Ports;
using System.Linq;
using System.Threading;

namespace DmaCpcWatcherGui
{
    public sealed class CpcReader : IDisposable
    {
        private readonly SerialPort port;
        private readonly int concentrationColumnIndex;

        private readonly ConcurrentQueue<CpcSample> queue =
            new ConcurrentQueue<CpcSample>();

        private Stopwatch measurementStopwatch;

        public CpcReader(string portName, int baudRate, int concentrationColumnIndex)
        {
            this.concentrationColumnIndex = concentrationColumnIndex;

            port = new SerialPort(portName, baudRate)
            {
                NewLine = "\n",
                ReadTimeout = 1000,
                WriteTimeout = 1000
            };

            port.DataReceived += Port_DataReceived;
        }

        public void SetStopwatch(Stopwatch stopwatch)
        {
            measurementStopwatch = stopwatch;
        }

        public void Start()
        {
            if (!port.IsOpen)
                port.Open();
        }

        public void Stop()
        {
            if (port.IsOpen)
                port.Close();
        }

        public void ClearBuffer()
        {
            while (queue.TryDequeue(out _))
            {
            }
        }

        private void Port_DataReceived(object sender, SerialDataReceivedEventArgs e)
        {
            try
            {
                while (port.IsOpen && port.BytesToRead > 0)
                {
                    string line = port.ReadLine().Trim();

                    if (TryParseConcentration(line, out double concentration))
                    {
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
                }
            }
            catch
            {
                // シリアル受信タイミング由来の例外は無視
            }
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
                        $"{sample.ElapsedSec:F6}," +
                        $"{sampleName}," +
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

        public void Dispose()
        {
            try
            {
                Stop();
            }
            catch
            {
            }

            port.DataReceived -= Port_DataReceived;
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