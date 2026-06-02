using System;
using System.Threading;
using System.Threading.Tasks;
using NationalInstruments.DAQmx;

using NITask = NationalInstruments.DAQmx.Task;

namespace DmaCpcWatcherGui
{
    public sealed class FlowPidController : IDisposable
    {
        public event EventHandler<FlowStatus> FlowStatusUpdated;
        public event EventHandler<string> LogMessage;

        private readonly FlowControlSettings settings;

        private readonly NITask aoTask;
        private readonly NITask aiTask;

        private readonly AnalogSingleChannelWriter aoWriter;
        private readonly AnalogSingleChannelReader aiReader;

        private CancellationTokenSource cts;
        private System.Threading.Tasks.Task loopTask;

        private double integral = 0.0;
        private double previousError = 0.0;
        private bool hasPreviousError = false;

        private readonly object valueLock = new object();

        private double currentFlowLpm;
        private double currentControlVoltage;
        private double currentErrorLpm;

        public bool IsRunning { get; private set; }

        public FlowPidController(FlowControlSettings settings)
        {
            this.settings = settings;
            this.settings.Validate();

            aoTask = new NITask();
            aoTask.AOChannels.CreateVoltageChannel(
                settings.FlowAoPhysicalChannel,
                "",
                settings.FlowControlMinVoltage,
                settings.FlowControlMaxVoltage,
                AOVoltageUnits.Volts);

            aoWriter = new AnalogSingleChannelWriter(aoTask.Stream);
            aoTask.Start();

            aiTask = new NITask();
            aiTask.AIChannels.CreateVoltageChannel(
                settings.FlowAiPhysicalChannel,
                "",
                AITerminalConfiguration.Rse,
                settings.FlowSensorMinVoltage,
                settings.FlowSensorMaxVoltage,
                AIVoltageUnits.Volts);

            aiReader = new AnalogSingleChannelReader(aiTask.Stream);
            aiTask.Start();

            currentControlVoltage = Clamp(
                settings.FlowControlInitialVoltage,
                settings.FlowControlMinVoltage,
                settings.FlowControlMaxVoltage);

            WriteControlVoltage(currentControlVoltage);
        }

        public void Start()
        {
            if (IsRunning) return;

            cts = new CancellationTokenSource();
            IsRunning = true;

            loopTask = System.Threading.Tasks.Task.Run(() => ControlLoop(cts.Token));

            LogMessage?.Invoke(this, "Flow PID started.");
        }

        public void Stop()
        {
            if (!IsRunning) return;

            try
            {
                cts?.Cancel();
                loopTask?.Wait(1000);
            }
            catch
            {
            }

            IsRunning = false;

            WriteControlVoltage(0.0);

            LogMessage?.Invoke(this, "Flow PID stopped. Flow AO set to 0 V.");
        }

        private void ControlLoop(CancellationToken token)
        {
            double dt = settings.IntervalMs / 1000.0;

            while (!token.IsCancellationRequested)
            {
                double sensorVoltage = ReadSensorVoltage();
                double flow = ConvertSensorVoltageToFlow(sensorVoltage);

                // 前提：制御電圧↑ → 流量↑
                double error = settings.FlowSetpointLpm - flow;

                integral += error * dt;
                integral = Clamp(integral, -20.0, 20.0);

                double derivative = 0.0;

                if (hasPreviousError)
                    derivative = (error - previousError) / dt;

                previousError = error;
                hasPreviousError = true;

                double delta =
                    settings.Kp * error +
                    settings.Ki * integral +
                    settings.Kd * derivative;

                double newControlVoltage = currentControlVoltage + delta;

                newControlVoltage = Clamp(
                    newControlVoltage,
                    settings.FlowControlMinVoltage,
                    settings.FlowControlMaxVoltage);

                WriteControlVoltage(newControlVoltage);

                lock (valueLock)
                {
                    currentFlowLpm = flow;
                    currentErrorLpm = error;
                    currentControlVoltage = newControlVoltage;
                }

                FlowStatusUpdated?.Invoke(this, new FlowStatus
                {
                    Timestamp = DateTime.Now,
                    SetpointLpm = settings.FlowSetpointLpm,
                    MeasuredLpm = flow,
                    ControlVoltage = newControlVoltage,
                    ErrorLpm = error
                });

                Thread.Sleep(settings.IntervalMs);
            }
        }

        private double ReadSensorVoltage()
        {
            return aiReader.ReadSingleSample();
        }

        private double ConvertSensorVoltageToFlow(double voltage)
        {
            return settings.FlowAtSensorMinVoltage +
                   (voltage - settings.FlowSensorMinVoltage) *
                   (settings.FlowAtSensorMaxVoltage - settings.FlowAtSensorMinVoltage) /
                   (settings.FlowSensorMaxVoltage - settings.FlowSensorMinVoltage);
        }

        private void WriteControlVoltage(double voltage)
        {
            double v = Clamp(
                voltage,
                settings.FlowControlMinVoltage,
                settings.FlowControlMaxVoltage);

            aoWriter.WriteSingleSample(true, v);
        }

        public void GetCurrentValues(
            out double setpointLpm,
            out double measuredLpm,
            out double controlVoltage,
            out double errorLpm)
        {
            lock (valueLock)
            {
                setpointLpm = settings.FlowSetpointLpm;
                measuredLpm = currentFlowLpm;
                controlVoltage = currentControlVoltage;
                errorLpm = currentErrorLpm;
            }
        }

        private static double Clamp(double x, double min, double max)
        {
            if (x < min) return min;
            if (x > max) return max;
            return x;
        }

        public void Dispose()
        {
            Stop();

            try
            {
                aoTask?.Stop();
                aiTask?.Stop();
            }
            catch
            {
            }

            aoTask?.Dispose();
            aiTask?.Dispose();
            cts?.Dispose();
        }
    }
}