using System;
using System.Collections.Generic;
using System.Configuration;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Threading;

namespace DmaCpcWatcherGui
{
    /// <summary>HV の AO と出力イネーブル（DaqAoController）。テストで差し替えるための口。</summary>
    public interface IHvOutput
    {
        void WriteVoltage(double aoVoltage);
        void DisableOutput();
    }

    /// <summary>
    /// 走査の終わりに HV を少しずつ下げる設定（App.config の appSettings）。既定は OFF（今の動き：一気に 0 V）。
    /// </summary>
    public sealed class HvRampSettings
    {
        public const string EnabledKey = "HvRampDownEnabled";
        public const string RateKey = "HvRampDownRateVPerSec";
        public const string StepKey = "HvRampDownStepMs";
        public const string MaxKey = "HvRampDownMaxSec";

        /// <summary>下げるかどうか。既定 false（今の動き）。</summary>
        public bool Enabled { get; set; }
        /// <summary>下げる速さ [V/s]（HV の電圧。AO ではない）。既定 500 V/s（5000 V → 0 V が 10 s）。</summary>
        public double RateVPerSec { get; set; } = 500.0;
        /// <summary>1 段の時間 [ms]。既定 200 ms。</summary>
        public int StepMs { get; set; } = 200;
        /// <summary>下げるのにかける時間の上限 [s]。これを超えるときは速さを上げて収める。既定 20 s。</summary>
        public double MaxSec { get; set; } = 20.0;

        public static HvRampSettings Off => new HvRampSettings { Enabled = false };

        /// <summary>appSettings から読む。キーがない・読めない値は既定に戻し、理由を log に出す。</summary>
        public static HvRampSettings Load(Action<string> log)
        {
            var s = new HvRampSettings();
            try
            {
                var app = ConfigurationManager.AppSettings;
                s.Enabled = ReadBool(app[EnabledKey], false, EnabledKey, log);
                s.RateVPerSec = ReadDouble(app[RateKey], s.RateVPerSec, RateKey, 1.0, 100000.0, log);
                s.StepMs = (int)ReadDouble(app[StepKey], s.StepMs, StepKey, 10.0, 10000.0, log);
                s.MaxSec = ReadDouble(app[MaxKey], s.MaxSec, MaxKey, 0.1, 600.0, log);
            }
            catch (Exception ex)
            {
                log?.Invoke("HV ramp-down settings could not be read (" + ex.Message + "); ramp-down is off.");
                return Off;
            }
            return s;
        }

        private static bool ReadBool(string raw, bool def, string key, Action<string> log)
        {
            if (string.IsNullOrWhiteSpace(raw)) return def;
            if (bool.TryParse(raw.Trim(), out bool v)) return v;
            log?.Invoke($"Setting {key}=\"{raw}\" is not true/false; using {def}.");
            return def;
        }

        private static double ReadDouble(string raw, double def, string key, double min, double max, Action<string> log)
        {
            if (string.IsNullOrWhiteSpace(raw)) return def;
            if (double.TryParse(raw.Trim(), NumberStyles.Float, CultureInfo.InvariantCulture, out double v) &&
                v >= min && v <= max)
                return v;
            log?.Invoke($"Setting {key}=\"{raw}\" is not a number in {min}–{max}; using {def}.");
            return def;
        }

        public override string ToString() =>
            Enabled
                ? string.Format(CultureInfo.InvariantCulture, "on, {0} V/s, step {1} ms, max {2} s", RateVPerSec, StepMs, MaxSec)
                : "off";
    }

    /// <summary>走査の終わり（正常・中止・例外のどれでも）の HV の止め方。</summary>
    public static class HvShutdown
    {
        /// <summary>1 段ぶん。テストと記録用。</summary>
        public struct RampStep
        {
            public double ElapsedSec;
            public double Hv;
            public double Ao;
        }

        /// <summary>
        /// 下げる段の HV 電圧の列（0 V は含めない。最後の 0 V は呼び出し側の WriteVoltage(0.0)）。
        /// 時間が MaxSec を超えるときは段の数を減らして収める。
        /// </summary>
        public static List<double> PlanSteps(double lastHv, HvRampSettings s)
        {
            var list = new List<double>();
            if (s == null || !s.Enabled || !(lastHv > 0) || double.IsInfinity(lastHv)) return list;

            double rate = Math.Max(s.RateVPerSec, lastHv / s.MaxSec);
            double dv = rate * s.StepMs / 1000.0;
            int n = (int)Math.Ceiling(lastHv / dv - 1e-9);   // 0 V に着くまでの段の数
            for (int k = 1; k < n; k++)
                list.Add(lastHv - k * dv);
            return list;
        }

        /// <summary>
        /// MeasurementController の finally の中身。設定が OFF なら今と同じ
        /// （WriteVoltage(0.0) → CPC 停止 → DisableOutput、それぞれ例外は握りつぶす）。
        /// ON なら、その前に lastHv から段階的に下げる。下げている間は CPC のデータを平均・raw に入れない
        /// （CPC の記録は CollectSamplesUntil の中だけで行われるため、ここでは何も記録されない）。
        /// 下げる途中で例外が出たら、すぐ 0 V に落とす。DisableOutput は必ず呼ぶ。
        /// </summary>
        public static List<RampStep> ShutDown(
            IHvOutput hv,
            double lastHv,
            Func<double, double> hvToAo,
            HvRampSettings settings,
            Action stopCpc,
            Action<string> log,
            Stopwatch clock,
            string rampLogPath = null,
            Action<int> sleep = null)
        {
            var sent = new List<RampStep>();
            sleep = sleep ?? Thread.Sleep;

            if (settings != null && settings.Enabled)
            {
                try
                {
                    List<double> steps = PlanSteps(lastHv, settings);
                    if (steps.Count > 0)
                        log?.Invoke($"HV ramp-down from {lastHv:F3} V ({settings}, {steps.Count + 1} steps).");
                    foreach (double v in steps)
                    {
                        double ao = hvToAo(v);
                        hv.WriteVoltage(ao);
                        var step = new RampStep { ElapsedSec = clock.Elapsed.TotalSeconds, Hv = v, Ao = ao };
                        sent.Add(step);
                        log?.Invoke($"Ramp HV = {v:F3} V, HV AO = {ao:F4} V, t = {step.ElapsedSec:F3} s");
                        sleep(settings.StepMs);
                    }
                }
                catch (Exception ex)
                {
                    log?.Invoke("HV ramp-down failed (" + ex.Message + "); setting 0 V now.");
                }
            }

            // ここから下は変更前の finally と同じ順番
            try
            {
                hv.WriteVoltage(0.0);
                if (settings != null && settings.Enabled)
                    sent.Add(new RampStep { ElapsedSec = clock.Elapsed.TotalSeconds, Hv = 0.0, Ao = 0.0 });
            }
            catch
            {
            }

            try
            {
                stopCpc?.Invoke();
            }
            catch
            {
            }

            try
            {
                hv.DisableOutput();
            }
            catch
            {
            }

            if (settings != null && settings.Enabled && rampLogPath != null)
                WriteRampLog(rampLogPath, sent, log);

            log?.Invoke("HV AO set to 0 V. Flow control remains running.");
            return sent;
        }

        private static void WriteRampLog(string path, List<RampStep> sent, Action<string> log)
        {
            try
            {
                using (var w = new StreamWriter(path, false))
                {
                    w.WriteLine("ElapsedSec,SetHV_V,HV_AO_V");
                    foreach (RampStep s in sent)
                        w.WriteLine(string.Format(CultureInfo.InvariantCulture, "{0:F6},{1:F6},{2:F6}", s.ElapsedSec, s.Hv, s.Ao));
                }
            }
            catch (Exception ex)
            {
                log?.Invoke("HV ramp log could not be written: " + ex.Message);
            }
        }
    }
}
