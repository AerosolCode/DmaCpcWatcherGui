using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;

namespace DmaCpcWatcherGui.Tests
{
    /// <summary>タスク 3：走査の終わりの HV の下げ方（既定 OFF）。</summary>
    internal static class HvShutdownTests
    {
        // ESIcontrol が送る値：AO 0〜6 V ↔ HV 0〜10000 V
        private static double ToAo(double hv) => 0.0 + (hv - 0.0) * (6.0 - 0.0) / (10000.0 - 0.0);

        private static DaqAoController NewDaq()
        {
            var d = new DaqAoController("Dev1/ao0", 0.0, 6.0, "Dev1/port0/line0");
            DeviceLog.Clear();   // 初期化の命令は数えない
            return d;
        }

        /// <summary>変更前の finally（MeasurementController.cs 416〜446 行）をそのまま写したもの。</summary>
        private static void OriginalFinally(DaqAoController hvDaq, Action cpcStop, Action<string> log)
        {
            try { hvDaq.WriteVoltage(0.0); } catch { }
            try { cpcStop(); } catch { }
            try { hvDaq.DisableOutput(); } catch { }
            log("HV AO set to 0 V. Flow control remains running.");
        }

        [Test]
        public static void 設定がOFFなら変更前と同じ命令列()
        {
            var logOld = new List<string>();
            using (DaqAoController d = NewDaq())
            {
                d.WriteVoltage(ToAo(5000));
                DeviceLog.Clear();
                OriginalFinally(d, () => DeviceLog.Add("CPC stop"), logOld.Add);
            }
            List<string> before = DeviceLog.Snapshot().Take(3).ToList();

            var logNew = new List<string>();
            using (DaqAoController d = NewDaq())
            {
                d.WriteVoltage(ToAo(5000));
                DeviceLog.Clear();
                HvShutdown.ShutDown(d, 5000, ToAo, HvRampSettings.Off, () => DeviceLog.Add("CPC stop"),
                    logNew.Add, Stopwatch.StartNew(), Path.Combine(Path.GetTempPath(), "never_" + Guid.NewGuid() + ".csv"));
            }
            List<string> after = DeviceLog.Snapshot().Take(3).ToList();

            Assert.Sequence(new[] { "AO Dev1/ao0 0", "CPC stop", "DO Dev1/port0/line0 High" }, before, "変更前");
            Assert.Sequence(before, after, "OFF の命令列");
            Assert.Sequence(logOld, logNew, "ログも同じ");
        }

        [Test]
        public static void 設定ファイルにキーがなければOFF()
        {
            var log = new List<string>();
            HvRampSettings s = HvRampSettings.Load(log.Add);   // テストの exe には appSettings がない
            Assert.True(!s.Enabled, "既定は OFF");
            Assert.Equal(0, log.Count, "警告なし");
        }

        [Test]
        public static void ONなら5000Vから500Vpsで下げ_最後に0Vと出力無効()
        {
            var s = new HvRampSettings { Enabled = true, RateVPerSec = 500, StepMs = 200, MaxSec = 20 };
            string rampLog = Path.Combine(Path.GetTempPath(), "hvramp_" + Guid.NewGuid().ToString("N") + ".csv");
            int slept = 0;
            List<HvShutdown.RampStep> sent;
            using (DaqAoController d = NewDaq())
            {
                sent = HvShutdown.ShutDown(d, 5000, ToAo, s, () => DeviceLog.Add("CPC stop"), null,
                    Stopwatch.StartNew(), rampLog, ms => slept += ms);
            }
            List<string> cmds = DeviceLog.Snapshot();

            // 100 V ずつ 49 段（4900〜100 V）＋ 0 V
            Assert.Equal(50, sent.Count, "送った段の数（0 V を含む）");
            Assert.Near(4900, sent[0].Hv, 1e-9, "最初の段");
            Assert.Near(2.94, sent[0].Ao, 1e-9, "最初の段の AO");
            Assert.Near(100, sent[48].Hv, 1e-9, "最後の 0 V でない段");
            Assert.Equal(0.0, sent[49].Hv, "最後は 0 V");
            Assert.Equal(49 * 200, slept, "下げる時間 [ms]（9.8 s ＜ ESIcontrol の余裕 30 s）");
            Assert.Equal("AO Dev1/ao0 2.94", cmds[0], "最初の命令");
            Assert.Sequence(new[] { "AO Dev1/ao0 0.06", "AO Dev1/ao0 0", "CPC stop", "DO Dev1/port0/line0 High" },
                cmds.Skip(48).Take(4).ToList(), "終わりの順番");

            string[] lines = File.ReadAllLines(rampLog);
            File.Delete(rampLog);
            Assert.Equal("ElapsedSec,SetHV_V,HV_AO_V", lines[0], "記録の見出し");
            Assert.Equal(51, lines.Length, "記録の行数");
        }

        [Test]
        public static void 上限時間を超えるときは速さを上げて収める()
        {
            var s = new HvRampSettings { Enabled = true, RateVPerSec = 100, StepMs = 200, MaxSec = 20 };
            List<double> steps = HvShutdown.PlanSteps(5000, s);   // 100 V/s だと 50 s → 250 V/s に上げる
            Assert.Equal(99, steps.Count, "段の数（50 V ずつ）");
            Assert.True((steps.Count + 1) * s.StepMs / 1000.0 <= s.MaxSec + 1e-9, "上限に収まる");
            Assert.Equal(0, HvShutdown.PlanSteps(0, s).Count, "0 V からは下げない");
            Assert.Equal(0, HvShutdown.PlanSteps(5000, HvRampSettings.Off).Count, "OFF");
        }

        private sealed class FailingHv : IHvOutput
        {
            public int FailAt;
            public readonly List<string> Calls = new List<string>();
            public void WriteVoltage(double ao)
            {
                Calls.Add("AO " + ao.ToString("0.####"));
                if (Calls.Count == FailAt) throw new InvalidOperationException("DAQ error");
            }
            public void DisableOutput() { Calls.Add("DISABLE"); }
        }

        [Test]
        public static void 下げる途中で例外が出たらすぐ0Vにして出力無効()
        {
            var hv = new FailingHv { FailAt = 3 };
            var log = new List<string>();
            var s = new HvRampSettings { Enabled = true, RateVPerSec = 500, StepMs = 200, MaxSec = 20 };
            HvShutdown.ShutDown(hv, 5000, ToAo, s, () => hv.Calls.Add("CPC stop"), log.Add, Stopwatch.StartNew(), null, ms => { });
            Assert.Sequence(new[] { "AO 2.94", "AO 2.88", "AO 2.82", "AO 0", "CPC stop", "DISABLE" }, hv.Calls, "命令列");
            Assert.True(log.Any(l => l.Contains("HV ramp-down failed")), "ログ");
        }

        [Test]
        public static void 中止のときも下げる_ShutDownは中止の合図を見ない()
        {
            // MeasurementController は正常・中止（token）・例外のどれでも finally から ShutDown を呼ぶ。
            // ShutDown 自体は CancellationToken を受け取らないので、中止後でも最後まで下げる。
            var hv = new FailingHv { FailAt = -1 };
            var s = new HvRampSettings { Enabled = true, RateVPerSec = 1000, StepMs = 500, MaxSec = 20 };
            HvShutdown.ShutDown(hv, 2000, ToAo, s, null, null, Stopwatch.StartNew(), null, ms => { });
            Assert.Sequence(new[] { "AO 0.9", "AO 0.6", "AO 0.3", "AO 0", "DISABLE" }, hv.Calls, "2000 V から 500 V ずつ");
        }
    }
}
