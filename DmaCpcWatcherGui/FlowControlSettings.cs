using System;

namespace DmaCpcWatcherGui
{
    public class FlowControlSettings
    {
        public string FlowAoPhysicalChannel { get; set; } = "Dev1/ao1";
        public string FlowAiPhysicalChannel { get; set; } = "Dev1/ai0";

        public double FlowSetpointLpm { get; set; } = 1.0;

        public double FlowSensorMinVoltage { get; set; } = 0.0;
        public double FlowSensorMaxVoltage { get; set; } = 5.0;
        public double FlowAtSensorMinVoltage { get; set; } = 0.0;
        public double FlowAtSensorMaxVoltage { get; set; } = 5.0;

        public double FlowControlMinVoltage { get; set; } = 0.0;
        public double FlowControlMaxVoltage { get; set; } = 5.0;
        public double FlowControlInitialVoltage { get; set; } = 1.0;

        public double Kp { get; set; } = 0.2;
        public double Ki { get; set; } = 0.05;
        public double Kd { get; set; } = 0.0;

        public int IntervalMs { get; set; } = 100;

        public void Validate()
        {
            if (string.IsNullOrWhiteSpace(FlowAoPhysicalChannel))
                throw new InvalidOperationException("Flow AO channel is empty.");

            if (string.IsNullOrWhiteSpace(FlowAiPhysicalChannel))
                throw new InvalidOperationException("Flow AI channel is empty.");

            if (FlowSensorMaxVoltage <= FlowSensorMinVoltage)
                throw new InvalidOperationException("Flow sensor voltage range is invalid.");

            if (Math.Abs(FlowAtSensorMaxVoltage - FlowAtSensorMinVoltage) < 1e-12)
                throw new InvalidOperationException("Flow sensor scaling is invalid.");

            if (FlowControlMaxVoltage <= FlowControlMinVoltage)
                throw new InvalidOperationException("Flow control voltage range is invalid.");

            if (FlowControlInitialVoltage < FlowControlMinVoltage ||
                FlowControlInitialVoltage > FlowControlMaxVoltage)
                throw new InvalidOperationException("Initial flow control voltage is outside range.");

            if (IntervalMs <= 0)
                throw new InvalidOperationException("PID interval must be positive.");
        }
    }
}