using System;
using NationalInstruments.DAQmx;

using NITask = NationalInstruments.DAQmx.Task;

namespace DmaCpcWatcherGui
{
    public sealed class DaqAoController : IDisposable
    {
        private readonly NITask task;
        private readonly AnalogSingleChannelWriter writer;
        private readonly double minVoltage;
        private readonly double maxVoltage;

        public DaqAoController(string physicalChannel, double minVoltage, double maxVoltage)
        {
            this.minVoltage = minVoltage;
            this.maxVoltage = maxVoltage;

            task = new NITask();

            task.AOChannels.CreateVoltageChannel(
                physicalChannel,
                "",
                minVoltage,
                maxVoltage,
                AOVoltageUnits.Volts);

            writer = new AnalogSingleChannelWriter(task.Stream);

            task.Start();

            WriteVoltage(0.0);
        }

        public void WriteVoltage(double voltage)
        {
            if (voltage < minVoltage || voltage > maxVoltage)
            {
                throw new ArgumentOutOfRangeException(
                    nameof(voltage),
                    $"AO voltage {voltage} V is outside {minVoltage}–{maxVoltage} V.");
            }

            writer.WriteSingleSample(true, voltage);
        }

        public void Dispose()
        {
            try
            {
                WriteVoltage(0.0);
            }
            catch
            {
            }

            try
            {
                task?.Stop();
            }
            catch
            {
            }

            task?.Dispose();
        }
    }
}