using System;

namespace DmaCpcWatcherGui
{
    public class MeasurementCondition
    {
        public string ExperimentId { get; set; }
        public string ConditionId { get; set; }
        public string CommandId { get; set; }
        public string RequestedAt { get; set; }
        public DateTimeOffset? MustCompleteBy { get; set; }

        public string SampleName { get; set; } = "sample";

        // "linear" or "log"
        public string ScanMode { get; set; } = "linear";

        public double StartHv { get; set; }
        public double StopHv { get; set; }

        // linear scan用
        public double StepHv { get; set; } = 100.0;

        // log scan用
        public int PointsPerDecade { get; set; } = 20;

        public double DwellTimeSec { get; set; } = 5.0;
        public double SettlingTimeSec { get; set; } = 5.0;

        public string AoPhysicalChannel { get; set; } = "Dev3/ao0";

        public string DoPhysicalChannel { get; set; } = "Dev3/port0/line0";
        public double AoMinVoltage { get; set; } = 0.0;
        public double AoMaxVoltage { get; set; } = 5.0;

        public double HvAtAoMin { get; set; } = 0.0;
        public double HvAtAoMax { get; set; } = 10000.0;

        public string CpcComPort { get; set; } = "COM3";
        public int CpcBaudRate { get; set; } = 115200;
        public int ConcentrationColumnIndex { get; set; } = 1;

        public void Validate()
        {
            RequireFinite(StartHv, nameof(StartHv));
            RequireFinite(StopHv, nameof(StopHv));
            RequireFinite(DwellTimeSec, nameof(DwellTimeSec));
            RequireFinite(SettlingTimeSec, nameof(SettlingTimeSec));
            RequireFinite(AoMinVoltage, nameof(AoMinVoltage));
            RequireFinite(AoMaxVoltage, nameof(AoMaxVoltage));
            RequireFinite(HvAtAoMin, nameof(HvAtAoMin));
            RequireFinite(HvAtAoMax, nameof(HvAtAoMax));
            if (string.IsNullOrWhiteSpace(SampleName))
                throw new InvalidOperationException("SampleName is empty.");

            if (StartHv <= 0.0 || StopHv <= 0.0)
                throw new InvalidOperationException("StartHv and StopHv must be positive.");

            if (DwellTimeSec <= 0)
                throw new InvalidOperationException("DwellTimeSec must be positive.");

            if (SettlingTimeSec < 0)
                throw new InvalidOperationException("SettlingTimeSec must be zero or positive.");

            string mode = ScanMode.Trim().ToLowerInvariant();

            if (mode != "linear" && mode != "log")
                throw new InvalidOperationException("ScanMode must be 'linear' or 'log'.");

            if (mode == "linear" && StepHv == 0)
                throw new InvalidOperationException("StepHv must not be zero for linear scan.");

            if (mode == "log" && PointsPerDecade <= 0)
                throw new InvalidOperationException("PointsPerDecade must be positive for log scan.");

            if (AoMaxVoltage <= AoMinVoltage)
                throw new InvalidOperationException("AoMaxVoltage must be larger than AoMinVoltage.");

            if (Math.Abs(HvAtAoMax - HvAtAoMin) < 1e-12)
                throw new InvalidOperationException("HV scaling is invalid.");

            if (string.IsNullOrWhiteSpace(AoPhysicalChannel))
                throw new InvalidOperationException("AoPhysicalChannel is empty.");

            if (string.IsNullOrWhiteSpace(CpcComPort))
                throw new InvalidOperationException("CpcComPort is empty.");

            if (CpcBaudRate <= 0)
                throw new InvalidOperationException("CpcBaudRate is invalid.");

            if (ConcentrationColumnIndex < 0)
                throw new InvalidOperationException("ConcentrationColumnIndex is invalid.");
        }

        private static void RequireFinite(double value, string name)
        {
            if (double.IsNaN(value) || double.IsInfinity(value))
                throw new InvalidOperationException(name + " must be finite.");
        }
    }
}
