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
    public class MeasurementController
    {
        public event EventHandler<string> StatusChanged;
        public event EventHandler<string> LogMessage;
        public event EventHandler<string> CurrentFileChanged;
        public event EventHandler<MeasurementPoint> MeasurementPointReceived;

        private readonly string baseFolder = @"C:\DMA_Measurement";
        private readonly string incomingFolder;
        private readonly string runningFolder;
        private readonly string doneFolder;
        private readonly string errorFolder;
        private readonly string resultFolder;

        private FileSystemWatcher watcher;
        private CancellationTokenSource cts;

        private bool measurementRunning = false;
        private readonly object measurementLock = new object();

        private FlowPidController flowController;

        public MeasurementController()
        {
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
            cts = new CancellationTokenSource();

            watcher = new FileSystemWatcher
            {
                Path = incomingFolder,
                Filter = "*.json",
                NotifyFilter = NotifyFilters.FileName | NotifyFilters.LastWrite,
                EnableRaisingEvents = true
            };

            watcher.Created += Watcher_Created;
            watcher.Renamed += Watcher_Renamed;

            OnStatusChanged("Waiting");
            OnLogMessage("Watching folder: " + incomingFolder);

            ProcessExistingFiles();
        }

        public void StopWatching()
        {
            try
            {
                cts?.Cancel();

                if (watcher != null)
                {
                    watcher.EnableRaisingEvents = false;
                    watcher.Created -= Watcher_Created;
                    watcher.Renamed -= Watcher_Renamed;
                    watcher.Dispose();
                    watcher = null;
                }

                OnStatusChanged("Stopped");
            }
            catch
            {
            }
        }

        private void Watcher_Created(object sender, FileSystemEventArgs e)
        {
            QueueMeasurement(e.FullPath);
        }

        private void Watcher_Renamed(object sender, RenamedEventArgs e)
        {
            QueueMeasurement(e.FullPath);
        }

        private void ProcessExistingFiles()
        {
            string[] files = Directory.GetFiles(incomingFolder, "*.json")
                                      .OrderBy(f => f)
                                      .ToArray();

            foreach (string file in files)
                QueueMeasurement(file);
        }

        private void QueueMeasurement(string filePath)
        {
            Task.Run(() =>
            {
                lock (measurementLock)
                {
                    if (measurementRunning)
                    {
                        OnLogMessage("Measurement is already running. File remains in incoming.");
                        return;
                    }

                    measurementRunning = true;
                }

                try
                {
                    RunMeasurementJob(filePath, cts.Token);
                }
                catch (OperationCanceledException)
                {
                    OnLogMessage("Measurement canceled.");
                }
                catch (Exception ex)
                {
                    OnStatusChanged("Error");
                    OnLogMessage("Error: " + ex.Message);
                }
                finally
                {
                    lock (measurementLock)
                    {
                        measurementRunning = false;
                    }

                    if (cts != null && !cts.IsCancellationRequested)
                    {
                        OnStatusChanged("Waiting");
                        ProcessExistingFiles();
                    }
                }
            });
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

            string summaryPath = Path.Combine(resultFolder, $"{timestamp}_{safeName}_summary.csv");
            string rawPath = Path.Combine(resultFolder, $"{timestamp}_{safeName}_raw.csv");

            var summaryWriter = new StreamWriter(summaryPath, false);
            var rawWriter = new StreamWriter(rawPath, false);

            summaryWriter.WriteLine(
                "Timestamp,ElapsedSec,StepStartElapsedSec,SettlingEndElapsedSec,DwellEndElapsedSec," +
                "SampleName,ScanMode,SetHV_V,HV_AO_V," +
                "MeanConcentration_cm-3,StdConcentration_cm-3,SampleCount," +
                "FlowSetpoint_Lpm,FlowMeasured_Lpm,FlowControl_AO_V,FlowError_Lpm");

            rawWriter.WriteLine(
                "Timestamp,ElapsedSec,SampleName,SetHV_V,HV_AO_V," +
                "Concentration_cm-3,FlowSetpoint_Lpm,FlowMeasured_Lpm,FlowControl_AO_V,FlowError_Lpm,RawLine");

            double[] voltages = GenerateScanVoltages(c);

            var hvDaq = new DaqAoController(
                c.AoPhysicalChannel,
                c.AoMinVoltage,
                c.AoMaxVoltage);

            var cpc = new CpcReader(
                c.CpcComPort,
                c.CpcBaudRate,
                c.ConcentrationColumnIndex);

            Stopwatch sw = Stopwatch.StartNew();

            cpc.SetStopwatch(sw);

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
                        sampleName: c.SampleName,
                        setHv: hv,
                        hvAoVoltage: hvAo,
                        flowController: flowController);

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
                        $"{elapsedSec:F6}," +
                        $"{stepStartSec:F6}," +
                        $"{settlingEndSec:F6}," +
                        $"{dwellEndSec:F6}," +
                        $"{c.SampleName}," +
                        $"{c.ScanMode}," +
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
                try
                {
                    hvDaq.WriteVoltage(0.0);
                }
                catch
                {
                }

                try
                {
                    cpc.Stop();
                }
                catch
                {
                }

                OnLogMessage("HV AO set to 0 V. Flow control remains running.");
            }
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
                    FileStream stream = File.Open(
                        path,
                        FileMode.Open,
                        FileAccess.Read,
                        FileShare.None);

                    return true;
                }
                catch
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