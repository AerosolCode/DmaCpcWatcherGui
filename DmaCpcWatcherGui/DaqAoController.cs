using System;
using NationalInstruments.DAQmx;
using NITask = NationalInstruments.DAQmx.Task;

namespace DmaCpcWatcherGui
{
    public sealed class DaqAoController : IDisposable, IHvOutput
    {
        private readonly NITask aoTask;
        private readonly NITask doTask;

        private readonly AnalogSingleChannelWriter aoWriter;
        private readonly DigitalSingleChannelWriter doWriter;

        private readonly double minVoltage;
        private readonly double maxVoltage;

        private readonly bool hasEnableLine;

        // アクティブLow: Low = 出力ON / High = 出力OFF
        private const bool EnableLevel = false;
        private const bool DisableLevel = true;

        /// <summary>
        /// AO 出力に加えて、HV 電源のイネーブル用 DO ラインを制御する。
        /// doLine を null/空にすると AO のみで動作する（DO 制御は無効）。
        /// </summary>
        public DaqAoController(
            string physicalChannel,
            double minVoltage,
            double maxVoltage,
            string doLine = null)
        {
            this.minVoltage = minVoltage;
            this.maxVoltage = maxVoltage;

            try
            {
                // --- アナログ出力 ---
                aoTask = new NITask();
                aoTask.AOChannels.CreateVoltageChannel(
                    physicalChannel,
                    "",
                    minVoltage,
                    maxVoltage,
                    AOVoltageUnits.Volts);

                aoWriter = new AnalogSingleChannelWriter(aoTask.Stream);
                aoTask.Start();

                // --- デジタル出力（イネーブル）---
                hasEnableLine = !string.IsNullOrWhiteSpace(doLine);

                if (hasEnableLine)
                {
                    doTask = new NITask();
                    doTask.DOChannels.CreateChannel(
                        doLine,
                        "",
                        ChannelLineGrouping.OneChannelForEachLine);

                    doWriter = new DigitalSingleChannelWriter(doTask.Stream);
                    doTask.Start();
                    // Enableラインを先に安全側へ倒してからAOを操作する。
                    doWriter.WriteSingleSampleSingleLine(true, DisableLevel);
                }

                WriteRawVoltage(0.0);
            }
            catch
            {
                try { doWriter?.WriteSingleSampleSingleLine(true, DisableLevel); } catch { }
                try { aoWriter?.WriteSingleSample(true, 0.0); } catch { }
                try { doTask?.Dispose(); } catch { }
                try { aoTask?.Dispose(); } catch { }
                throw;
            }
        }

        /// <summary>
        /// AO 電圧（V）を書き込む。範囲外は例外。
        /// </summary>
        public void WriteVoltage(double voltage)
        {
            if (voltage < minVoltage || voltage > maxVoltage)
            {
                throw new ArgumentOutOfRangeException(
                    nameof(voltage),
                    $"AO voltage {voltage} V is outside {minVoltage}–{maxVoltage} V.");
            }

            WriteRawVoltage(voltage);
        }

        private void WriteRawVoltage(double voltage)
        {
            aoWriter.WriteSingleSample(true, voltage);
        }

        /// <summary>
        /// HV 出力を有効化（アクティブLow → Low を出力）。
        /// </summary>
        public void EnableOutput()
        {
            if (!hasEnableLine)
                return;

            doWriter.WriteSingleSampleSingleLine(true, EnableLevel);
        }

        /// <summary>
        /// HV 出力を無効化（アクティブLow → High を出力）。AO はそのまま。
        /// </summary>
        public void DisableOutput()
        {
            if (!hasEnableLine)
                return;

            doWriter.WriteSingleSampleSingleLine(true, DisableLevel);
        }

        /// <summary>
        /// AO=0V かつ出力無効。終了時・異常時の安全停止用。
        /// </summary>
        public void OutputOff()
        {
            try
            {
                WriteRawVoltage(0.0);
            }
            finally
            {
                if (hasEnableLine)
                    doWriter.WriteSingleSampleSingleLine(true, DisableLevel);
            }
        }

        public void Dispose()
        {
            try
            {
                OutputOff();
            }
            catch
            {
            }

            try
            {
                aoTask?.Stop();
            }
            catch
            {
            }

            try
            {
                doTask?.Stop();
            }
            catch
            {
            }

            aoTask?.Dispose();
            doTask?.Dispose();
        }
    }
}
