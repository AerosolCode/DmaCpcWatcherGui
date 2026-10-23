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
        private readonly object lifecycleLock = new object();
        private volatile bool isRunning;

        private double integral = 0.0;
        private double previousError = 0.0;
        private bool hasPreviousError = false;

        private readonly object valueLock = new object();

        private double currentFlowLpm;
        private double currentControlVoltage;
        private double currentErrorLpm;

        public bool IsRunning => isRunning;

        public FlowPidController(FlowControlSettings settings)
        {
            this.settings = settings;
            this.settings.Validate();

            try
            {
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
            catch
            {
                try { aoWriter?.WriteSingleSample(true, 0.0); } catch { }
                try { aiTask?.Dispose(); } catch { }
                try { aoTask?.Dispose(); } catch { }
                throw;
            }
        }

        public void Start()
        {
            lock (lifecycleLock)
            {
                if (isRunning) return;
                cts?.Dispose();
                cts = new CancellationTokenSource();
                integral = 0.0;
                previousError = 0.0;
                hasPreviousError = false;
                isRunning = true;
                loopTask = System.Threading.Tasks.Task.Run(() => ControlLoop(cts.Token));
            }

            LogMessage?.Invoke(this, "Flow PID started.");
        }

        public void Stop()
        {
            CancellationTokenSource source;
            System.Threading.Tasks.Task task;
            lock (lifecycleLock)
            {
                source = cts;
                task = loopTask;
            }

            try
            {
                source?.Cancel();
                task?.Wait();
            }
            catch
            {
            }

            isRunning = false;
            try { WriteControlVoltage(0.0); } catch { }

            LogMessage?.Invoke(this, "Flow PID stopped. Flow AO set to 0 V.");
        }

        private void ControlLoop(CancellationToken token)
        {
            double dt = settings.IntervalMs / 1000.0;
            try
            {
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

                    if (token.WaitHandle.WaitOne(settings.IntervalMs)) break;
                }
            }
            catch (Exception ex)
            {
                LogMessage?.Invoke(this, "Flow PID failed: " + ex.Message);
            }
            finally
            {
                try { WriteControlVoltage(0.0); } catch { }
                isRunning = false;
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
