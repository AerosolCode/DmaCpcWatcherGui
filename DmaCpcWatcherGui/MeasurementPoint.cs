using System;

namespace DmaCpcWatcherGui
{
    public class MeasurementPoint
    {
        public DateTime Timestamp { get; set; }
        public double ElapsedSec { get; set; }

        public double SetHv { get; set; }
        public double HvAoVoltage { get; set; }

        public double Concentration { get; set; }

        public double FlowSetpointLpm { get; set; }
        public double FlowMeasuredLpm { get; set; }
        public double FlowControlVoltage { get; set; }
        public double FlowErrorLpm { get; set; }
    }
}