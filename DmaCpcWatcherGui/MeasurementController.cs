using System;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Linq;
using Newtonsoft.Json;
using System.Threading;
using System.Threading.Tasks;

namespace DmaCpcWatcherGui
{
    public class MeasurementController : IDisposable
    {
        public event EventHandler<string> StatusChanged;
        public event EventHandler<string> LogMessage;
        public event EventHandler<string> CurrentFileChanged;
        public event EventHandler<MeasurementPoint> MeasurementPointReceived;

        private readonly string baseFolder;
        private readonly string incomingFolder;
        private readonly string runningFolder;
        private readonly string doneFolder;
        private readonly string errorFolder;
        private readonly string resultFolder;

        private FileSystemWatcher watcher;
        private CancellationTokenSource cts;
        private Task workerTask;
        private readonly SemaphoreSlim queueSignal = new SemaphoreSlim(0, 1);
        private readonly object lifecycleLock = new object();

        private FlowPidController flowController;

        public MeasurementController()
        {
            AppPaths.EnsureDirectories();
            baseFolder = AppPaths.DmaRoot;
            incomingFolder = Path.Combine(baseFolder, "incoming");
            runningFolder = Path.Combine(baseFolder, "running");
            doneFolder = Path.Combine(baseFolder, "done");
            errorFolder = Path.Combine(baseFolder, "error");
            resultFolder = Path.Combine(baseFolder, "results");

            Directory.CreateDirectory(incomingFolder);
            Directory.CreateDirectory(runningFolder);
            Directory.CreateDirectory(doneFolder);
            Directory.CreateDirectory(errorFolder);
            Directory.CreateDirectory(resultFolder);
        }

        public void SetFlowController(FlowPidController controller)
        {
            flowController = controller;
        }

        public void StartWatching()
        {
            lock (lifecycleLock)
            {
                if (workerTask != null && !workerTask.IsCompleted) return;

                cts?.Dispose();
                cts = new CancellationTokenSource();
                watcher = new FileSystemWatcher
                {
                    Path = incomingFolder,
                    Filter = "*.json",
                    NotifyFilter = NotifyFilters.FileName | NotifyFilters.LastWrite
                };

                watcher.Created += Watcher_Changed;
                watcher.Renamed += Watcher_Changed;
                watcher.EnableRaisingEvents = true;
                CancellationToken token = cts.Token;
                workerTask = Task.Run(() => ProcessQueueAsync(token));
            }

            OnStatusChanged("Waiting");
            OnLogMessage("Watching folder: " + incomingFolder);

            SignalQueue();
        }

        public async Task StopWatchingAsync()
        {
            FileSystemWatcher watcherToDispose;
            CancellationTokenSource ctsToCancel;
            Task workerToWait;

            lock (lifecycleLock)
            {
                watcherToDispose = watcher;
                watcher = null;
                ctsToCancel = cts;
                workerToWait = workerTask;
            }

            try
            {
                if (watcherToDispose != null)
                {
                    watcherToDispose.EnableRaisingEvents = false;
                    watcherToDispose.Created -= Watcher_Changed;
                    watcherToDispose.Renamed -= Watcher_Changed;
                    watcherToDispose.Dispose();
                }
                ctsToCancel?.Cancel();
                SignalQueue();
                if (workerToWait != null)
                    await workerToWait.ConfigureAwait(false);
            }
            catch (OperationCanceledException)
            {
            }
            catch (Exception ex)
            {
                OnStatusChanged("Error");
                OnLogMessage("Failed to stop measurement worker: " + ex.Message);
            }
            finally
            {
                lock (lifecycleLock)
                {
                    if (ReferenceEquals(workerTask, workerToWait)) workerTask = null;
                    if (ReferenceEquals(cts, ctsToCancel)) cts = null;
                }
                ctsToCancel?.Dispose();
                OnStatusChanged("Stopped");
            }
        }

        private void Watcher_Changed(object sender, FileSystemEventArgs e)
        {
            SignalQueue();
        }

        private void SignalQueue()
        {
            try
            {
                if (queueSignal.CurrentCount == 0) queueSignal.Release();
            }
            catch (ObjectDisposedException) { }
        }

        private async Task ProcessQueueAsync(CancellationToken token)
        {
            while (true)
            {
                token.ThrowIfCancellationRequested();
                string filePath = Directory.GetFiles(incomingFolder, "*.json")
                    .OrderBy(f => f, StringComparer.OrdinalIgnoreCase)
                    .FirstOrDefault();

                if (filePath == null)
                {
                    await queueSignal.WaitAsync(token).ConfigureAwait(false);
                    continue;
                }

                try
                {
                    RunMeasurementJob(filePath, token);
                }
                catch (OperationCanceledException ex)
                {
                    if (token.IsCancellationRequested)
                    {
                        OnLogMessage("Measurement canceled by watcher stop.");
                        throw;
                    }

                    OnStatusChanged("Error");
                    OnLogMessage("Measurement canceled at its ESI deadline: " + ex.Message);
                }
                catch (Exception ex)
                {
                    OnStatusChanged("Error");
                    OnLogMessage("Error: " + ex.Message);
                }
                finally
                {
                    if (!token.IsCancellationRequested)
                        OnStatusChanged("Waiting");
                }
            }
        }

        private void RunMeasurementJob(string originalFilePath, CancellationToken token)
        {
            if (!File.Exists(originalFilePath))
                return;

            OnStatusChanged("Running");
            OnLogMessage("Condition file detected: " + Path.GetFileName(originalFilePath));

            if (!WaitForFileReady(originalFilePath, 10))
            {
                MoveFileSafely(originalFilePath, errorFolder);
                throw new IOException("Condition file was not ready.");
            }

            string runningPath = Path.Combine(runningFolder, Path.GetFileName(originalFilePath));
            MoveFileOverwrite(originalFilePath, runningPath);

            CurrentFileChanged?.Invoke(this, Path.GetFileName(runningPath));

            MeasurementCondition condition;

            try
            {
                string json = File.ReadAllText(runningPath);

                condition = JsonConvert.DeserializeObject<MeasurementCondition>(json);

                if (condition == null)
                    throw new InvalidOperationException("Invalid condition file.");

                if (string.IsNullOrWhiteSpace(condition.CommandId))
                    condition.CommandId = Path.GetFileNameWithoutExtension(runningPath);

                condition.Validate();
            }
            catch
            {
                MoveFileSafely(runningPath, errorFolder);
                throw;
            }

            try
            {
                RunDmaCpcScan(condition, token);
                MoveFileSafely(runningPath, doneFolder);
                OnLogMessage("Measurement finished: " + condition.SampleName);
            }
            catch
            {
                MoveFileSafely(runningPath, errorFolder);
                throw;
            }
        }

        private void RunDmaCpcScan(MeasurementCondition c, CancellationToken token)
        {
            string timestamp = DateTime.Now.ToString("yyyyMMdd_HHmmss");
            string safeName = MakeSafeFileName(c.SampleName);

            string safeCommand = MakeSafeFileName(c.CommandId ?? "command");
            string summaryPath = Path.Combine(resultFolder, $"{timestamp}_{safeName}_{safeCommand}_summary.csv");
            string rawPath = Path.Combine(resultFolder, $"{timestamp}_{safeName}_{safeCommand}_raw.csv");

            double[] voltages = GenerateScanVoltages(c);
            using (var scanCts = CancellationTokenSource.CreateLinkedTokenSource(token))
            {
                if (c.MustCompleteBy.HasValue)
                {
                    TimeSpan remaining = c.MustCompleteBy.Value - DateTimeOffset.UtcNow;
                    if (remaining <= TimeSpan.Zero)
                        throw new OperationCanceledException("DMA deadline had already passed.");
                    scanCts.CancelAfter(remaining);
                }

                RunDmaCpcScanCore(c, voltages, scanCts.Token, summaryPath, rawPath);
            }
        }

        private void RunDmaCpcScanCore(
            MeasurementCondition c,
            double[] voltages,
            CancellationToken token,
            string summaryPath,
            string rawPath)
        {

            // StreamWriter / DAQ / CPC をすべて using で確実に解放する。
            // これをやらないと NI-DAQmx の AO/DO タスクやCOMポートが予約されたまま残り、
            // 2回目以降の new DaqAoController(...) / new CpcReader(...) で
            // 「リソースが予約済み」例外が出て error フォルダ行きになる。
            using (var summaryWriter = new StreamWriter(summaryPath, false))
            using (var rawWriter = new StreamWriter(rawPath, false))
            using (var hvDaq = new DaqAoController(
                       c.AoPhysicalChannel,
                       c.AoMinVoltage,
                       c.AoMaxVoltage,
                       c.DoPhysicalChannel))
            using (var cpc = new CpcReader(
                       c.CpcComPort,
                       c.CpcBaudRate,
                       c.ConcentrationColumnIndex))
            {
                summaryWriter.WriteLine(
                    "Timestamp,ExperimentId,ConditionId,CommandId,ElapsedSec,StepStartElapsedSec,SettlingEndElapsedSec,DwellEndElapsedSec," +
                    "SampleName,ScanMode,SetHV_V,HV_AO_V," +
                    "MeanConcentration_cm-3,StdConcentration_cm-3,SampleCount," +
                    "FlowSetpoint_Lpm,FlowMeasured_Lpm,FlowControl_AO_V,FlowError_Lpm");

                rawWriter.WriteLine(
                    "Timestamp,ExperimentId,ConditionId,CommandId,ElapsedSec,SampleName,SetHV_V,HV_AO_V," +
                    "Concentration_cm-3,FlowSetpoint_Lpm,FlowMeasured_Lpm,FlowControl_AO_V,FlowError_Lpm,RawLine");

                Stopwatch sw = Stopwatch.StartNew();

                cpc.SetStopwatch(sw);
                cpc.StreamIntervalSec = 0.5;

                hvDaq.EnableOutput();

                // 走査の終わりの HV の下げ方（既定 OFF＝今の動き）。直前に送った HV を覚えておく。
                HvRampSettings rampSettings = HvRampSettings.Load(OnLogMessage);
                double lastHv = 0.0;

                try
                {
                    cpc.Start();

                    double nextStepStartSec = 0.0;

                    foreach (double hv in voltages)
                    {
                        token.ThrowIfCancellationRequested();

                        WaitUntil(sw, nextStepStartSec, token);

                        double stepStartSec = sw.Elapsed.TotalSeconds;
                        double hvAo = ConvertHvToAoVoltage(hv, c);

                        hvDaq.WriteVoltage(hvAo);
                        lastHv = hv;

                        OnLogMessage(
                            $"Set HV = {hv:F3} V, HV AO = {hvAo:F4} V, t = {stepStartSec:F3} s");

                        double settlingEndSec = stepStartSec + c.SettlingTimeSec;
                        double dwellEndSec = settlingEndSec + c.DwellTimeSec;

                        // 電圧切替直後の過渡応答を捨てる
                        WaitUntil(sw, settlingEndSec, token);

                        // 捨て時間中に受けたCPCデータを平均対象から除外
                        cpc.ClearBuffer();

                        double[] samples = cpc.CollectSamplesUntil(
                            endElapsedSec: dwellEndSec,
                            stopwatch: sw,
                            stopRequested: () => token.IsCancellationRequested,
                            rawWriter: rawWriter,
                            experimentId: c.ExperimentId,
                            conditionId: c.ConditionId,
                            commandId: c.CommandId,
                            sampleName: c.SampleName,
                            setHv: hv,
                            hvAoVoltage: hvAo,
                            flowController: flowController);
                        token.ThrowIfCancellationRequested();

                        double concentration = samples.Length > 0
                            ? samples.Average()
                            : double.NaN;

                        double std = samples.Length > 1
                            ? CalculateStd(samples)
                            : 0.0;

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

                        double elapsedSec = sw.Elapsed.TotalSeconds;

                        MeasurementPointReceived?.Invoke(this, new MeasurementPoint
                        {
                            Timestamp = DateTime.Now,
                            ElapsedSec = elapsedSec,
                            SetHv = hv,
                            HvAoVoltage = hvAo,
                            Concentration = concentration,
                            FlowSetpointLpm = flowSetpoint,
                            FlowMeasuredLpm = flowMeasured,
                            FlowControlVoltage = flowAo,
                            FlowErrorLpm = flowError
                        });

                        summaryWriter.WriteLine(
                            $"{DateTime.Now:yyyy-MM-dd HH:mm:ss.fff}," +
                            $"{Csv(c.ExperimentId)},{Csv(c.ConditionId)},{Csv(c.CommandId)}," +
                            $"{elapsedSec:F6}," +
                            $"{stepStartSec:F6}," +
                            $"{settlingEndSec:F6}," +
                            $"{dwellEndSec:F6}," +
                            $"{Csv(c.SampleName)}," +
                            $"{Csv(c.ScanMode)}," +
                            $"{hv:F6}," +
                            $"{hvAo:F6}," +
                            $"{concentration:G8}," +
                            $"{std:G8}," +
                            $"{samples.Length}," +
                            $"{flowSetpoint:G8}," +
                            $"{flowMeasured:G8}," +
                            $"{flowAo:G8}," +
                            $"{flowError:G8}");

                        summaryWriter.Flush();

                        OnLogMessage(
                            $"CPC = {concentration:G4} #/cm3, n = {samples.Length}, " +
                            $"Flow = {flowMeasured:G4} L/min");

                        nextStepStartSec = dwellEndSec;
                    }
                }
                finally
                {
                    // 測定終了後はHVだけ0 Vへ戻す
                    // 流量PIDは止めない
                    // 設定が OFF なら変更前と同じ（0 V → CPC 停止 → 出力無効）。ON なら、その前に段階的に下げる。
                    // 正常終了・中止・例外のどれでもここを通る。
                    HvShutdown.ShutDown(
                        hvDaq,
                        lastHv,
                        v => ConvertHvToAoVoltage(v, c),
                        rampSettings,
                        () => cpc.Stop(),
                        OnLogMessage,
                        sw,
                        rampLogPath: rawPath.EndsWith("_raw.csv", StringComparison.OrdinalIgnoreCase)
                            ? rawPath.Substring(0, rawPath.Length - "_raw.csv".Length) + "_hvramp.csv"
                            : rawPath + ".hvramp.csv");
                }
            }
            // ここで using ブロックを抜けるときに
            // hvDaq.Dispose() / cpc.Dispose() / 各 StreamWriter.Dispose() が呼ばれ、
            // AO/DOタスク・COMポート・ファイルハンドルが解放される。
            // → 次のファイルが来たとき同じチャンネルを問題なく再取得できる。
        }

        private double[] GenerateScanVoltages(MeasurementCondition c)
        {
            string mode = c.ScanMode.Trim().ToLowerInvariant();

            if (mode == "linear")
                return GenerateLinearVoltages(c.StartHv, c.StopHv, c.StepHv);

            if (mode == "log")
                return GenerateLogVoltages(c.StartHv, c.StopHv, c.PointsPerDecade);

            throw new InvalidOperationException("Unknown scan mode.");
        }

        private double[] GenerateLinearVoltages(double start, double stop, double step)
        {
            if (step == 0)
                throw new ArgumentException("step must not be zero.");

            int direction = stop >= start ? 1 : -1;
            double signedStep = Math.Abs(step) * direction;

            var list = new System.Collections.Generic.List<double>();

            double v = start;

            if (direction > 0)
            {
                while (v <= stop + 1e-12)
                {
                    list.Add(v);
                    v += signedStep;
                }
            }
            else
            {
                while (v >= stop - 1e-12)
                {
                    list.Add(v);
                    v += signedStep;
                }
            }

            return list.ToArray();
        }

        private double[] GenerateLogVoltages(
            double start,
            double stop,
            int pointsPerDecade)
        {
            if (start <= 0.0 || stop <= 0.0)
                throw new ArgumentException("Log scan requires positive voltages.");

            if (pointsPerDecade <= 0)
                throw new ArgumentException("pointsPerDecade must be positive.");

            double logStart = Math.Log10(start);
            double logStop = Math.Log10(stop);

            double logStep = 1.0 / pointsPerDecade;

            int direction = logStop >= logStart ? 1 : -1;
            double signedLogStep = logStep * direction;

            var list = new System.Collections.Generic.List<double>();

            double x = logStart;

            if (direction > 0)
            {
                while (x <= logStop + 1e-12)
                {
                    list.Add(Math.Pow(10.0, x));
                    x += signedLogStep;
                }
            }
            else
            {
                while (x >= logStop - 1e-12)
                {
                    list.Add(Math.Pow(10.0, x));
                    x += signedLogStep;
                }
            }

            // stopHvを必ず最後に入れる
            if (Math.Abs(list.Last() - stop) / stop > 1e-9)
                list.Add(stop);

            return list.ToArray();
        }

        private double ConvertHvToAoVoltage(double hvVoltage, MeasurementCondition c)
        {
            double ao =
                c.AoMinVoltage +
                (hvVoltage - c.HvAtAoMin) *
                (c.AoMaxVoltage - c.AoMinVoltage) /
                (c.HvAtAoMax - c.HvAtAoMin);

            if (ao < c.AoMinVoltage || ao > c.AoMaxVoltage)
            {
                throw new InvalidOperationException(
                    $"Requested HV {hvVoltage} V corresponds to AO {ao} V, outside AO range.");
            }

            return ao;
        }

        private static double CalculateStd(double[] x)
        {
            if (x.Length <= 1) return 0.0;

            double mean = x.Average();
            double variance = x.Sum(v => (v - mean) * (v - mean)) / (x.Length - 1);

            return Math.Sqrt(variance);
        }

        private static void WaitUntil(
            Stopwatch stopwatch,
            double targetElapsedSec,
            CancellationToken token)
        {
            while (stopwatch.Elapsed.TotalSeconds < targetElapsedSec)
            {
                token.ThrowIfCancellationRequested();

                double remainingMs =
                    (targetElapsedSec - stopwatch.Elapsed.TotalSeconds) * 1000.0;

                if (remainingMs > 20)
                    Thread.Sleep(10);
                else if (remainingMs > 2)
                    Thread.Sleep(1);
                else
                    Thread.Yield();
            }
        }

        private bool WaitForFileReady(string path, int timeoutSec)
        {
            DateTime deadline = DateTime.Now.AddSeconds(timeoutSec);

            while (DateTime.Now < deadline)
            {
                try
                {
                    using (File.Open(path, FileMode.Open, FileAccess.Read, FileShare.None))
                    {
                        return true;   // using ブロックを抜けるときにハンドルが解放される
                    }
                }
                catch (IOException)
                {
                    Thread.Sleep(200);
                }
            }

            return false;
        }

        private void MoveFileSafely(string sourcePath, string targetFolder)
        {
            if (!File.Exists(sourcePath))
                return;

            Directory.CreateDirectory(targetFolder);

            string targetPath = Path.Combine(targetFolder, Path.GetFileName(sourcePath));

            MoveFileOverwrite(sourcePath, targetPath);
        }

        private void MoveFileOverwrite(string sourcePath, string targetPath)
        {
            Directory.CreateDirectory(Path.GetDirectoryName(targetPath));

            if (File.Exists(targetPath))
                File.Delete(targetPath);

            File.Move(sourcePath, targetPath);
        }

        private string MakeSafeFileName(string text)
        {
            foreach (char c in Path.GetInvalidFileNameChars())
                text = text.Replace(c, '_');

            return text;
        }

        private static string Csv(string text)
        {
            string value = text ?? string.Empty;
            return "\"" + value.Replace("\"", "\"\"") + "\"";
        }

        public void Dispose()
        {
            StopWatchingAsync().GetAwaiter().GetResult();
            queueSignal.Dispose();
        }

        private void OnStatusChanged(string status)
        {
            StatusChanged?.Invoke(this, status);
        }

        private void OnLogMessage(string message)
        {
            LogMessage?.Invoke(this, message);
        }
    }
}
