using System;

namespace DmaCpcWatcherGui
{
    public class FlowStatus
    {
        public DateTime Timestamp { get; set; }
        public double SetpointLpm { get; set; }
        public double MeasuredLpm { get; set; }
        public double ControlVoltage { get; set; }
        public double ErrorLpm { get; set; }
    }
}