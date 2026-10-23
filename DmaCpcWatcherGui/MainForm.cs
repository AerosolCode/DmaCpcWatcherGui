using System;
using System.Drawing;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DmaCpcWatcherGui
{
    public partial class MainForm : Form
    {
        private MeasurementController controller;
        private FlowPidController flowController;
        private bool closing;
        private bool closeReady;

        public MainForm()
        {
            InitializeComponent();

            InitializeController();
            InitializeInitialGuiValues();
            InitializeChart();
            AddLog("Shared data root: " + AppPaths.SharedRoot);
        }

        private void InitializeController()
        {
            controller = new MeasurementController();

            controller.StatusChanged += Controller_StatusChanged;
            controller.LogMessage += Controller_LogMessage;
            controller.CurrentFileChanged += Controller_CurrentFileChanged;
            controller.MeasurementPointReceived += Controller_MeasurementPointReceived;
        }

        private void InitializeInitialGuiValues()
        {
            txtFlowAoChannel.Text = "Dev3/ao1";
            txtFlowAiChannel.Text = "Dev3/ai1";

            SetNumeric(numFlowSetpoint, 1.000m, 0.000m, 100.000m, 3, 0.001m);

            SetNumeric(numFlowKp, 0.200m, 0.000m, 100.000m, 3, 0.001m);
            SetNumeric(numFlowKi, 0.050m, 0.000m, 100.000m, 3, 0.001m);
            SetNumeric(numFlowKd, 0.000m, 0.000m, 100.000m, 3, 0.001m);
            SetNumeric(numFlowInterval, 100m, 10m, 5000m, 0, 10m);

            // 流量センサ換算: 0–5 V → 0–5 L/min の例
            SetNumeric(numFlowSensorMinV, 0.000m, -10.000m, 10.000m, 3, 0.001m);
            SetNumeric(numFlowSensorMaxV, 5.000m, -10.000m, 10.000m, 3, 0.001m);
            SetNumeric(numFlowAtMinV, 0.000m, 0.000m, 100.000m, 3, 0.001m);
            SetNumeric(numFlowAtMaxV, 20.000m, 0.000m, 100.000m, 3, 0.001m);

            // 流量制御出力: 0–5 V の例
            SetNumeric(numFlowControlMinV, 0.000m, -10.000m, 10.000m, 3, 0.001m);
            SetNumeric(numFlowControlMaxV, 5.000m, -10.000m, 10.000m, 3, 0.001m);
            SetNumeric(numFlowInitialV, 1.000m, -10.000m, 10.000m, 3, 0.001m);

            lblFlowSetpoint.Text = "SP: -- L/min";
            lblFlowMeasured.Text = "PV: -- L/min";
            lblFlowAo.Text = "AO: -- V";
            lblFlowError.Text = "Error: -- L/min";

            btnStopFlow.Enabled = false;
        }

        private void SetNumeric(
            NumericUpDown control,
            decimal value,
            decimal min,
            decimal max,
            int decimalPlaces,
            decimal increment)
        {
            control.Minimum = min;
            control.Maximum = max;
            control.DecimalPlaces = decimalPlaces;
            control.Increment = increment;

            if (value < min) value = min;
            if (value > max) value = max;

            control.Value = value;
        }

        private void InitializeChart()
        {
            chartCpc.Series.Clear();
            chartCpc.ChartAreas.Clear();

            var area = new System.Windows.Forms.DataVisualization.Charting.ChartArea("MainArea");
            area.AxisX.Title = "Applied voltage / V";
            area.AxisY.Title = "CPC concentration / # cm⁻³";

            chartCpc.ChartAreas.Add(area);

            var series = new System.Windows.Forms.DataVisualization.Charting.Series("CPC");
            series.ChartType =
                System.Windows.Forms.DataVisualization.Charting.SeriesChartType.Line;
            series.BorderWidth = 2;

            chartCpc.Series.Add(series);
        }

        private void Controller_StatusChanged(object sender, string status)
        {
            SafeUi(() =>
            {
                if (status == "Running")
                    SetStatus("Running", Color.SeaGreen);
                else if (status == "Waiting")
                    SetStatus("Waiting", Color.RoyalBlue);
                else if (status == "Error")
                    SetStatus("Error", Color.Firebrick);
                else
                    SetStatus(status, Color.Gray);
            });
        }

        private void Controller_LogMessage(object sender, string message)
        {
            SafeUi(() => AddLog(message));
        }

        private void Controller_CurrentFileChanged(object sender, string fileName)
        {
            SafeUi(() =>
            {
                lblCurrentFile.Text = "Current file: " + fileName;

                if (chartCpc.Series.IndexOf("CPC") >= 0)
                    chartCpc.Series["CPC"].Points.Clear();
            });
        }

        private void Controller_MeasurementPointReceived(object sender, MeasurementPoint p)
        {
            SafeUi(() =>
            {
                lblHv.Text = p.SetHv.ToString("F1") + " V";
                lblHvAo.Text = p.HvAoVoltage.ToString("F4") + " V";

                if (double.IsNaN(p.Concentration))
                    lblCpc.Text = "NaN";
                else
                    lblCpc.Text = p.Concentration.ToString("G4") + " #/cm³";

                if (!double.IsNaN(p.FlowSetpointLpm))
                    lblFlowSetpoint.Text = "SP: " + p.FlowSetpointLpm.ToString("F3") + " L/min";

                if (!double.IsNaN(p.FlowMeasuredLpm))
                    lblFlowMeasured.Text = "PV: " + p.FlowMeasuredLpm.ToString("F3") + " L/min";

                if (!double.IsNaN(p.FlowControlVoltage))
                    lblFlowAo.Text = "AO: " + p.FlowControlVoltage.ToString("F3") + " V";

                if (!double.IsNaN(p.FlowErrorLpm))
                    lblFlowError.Text = "Error: " + p.FlowErrorLpm.ToString("F3") + " L/min";

                if (!double.IsNaN(p.Concentration))
                {
                    if (chartCpc.Series.IndexOf("CPC") >= 0)
                    {
                        chartCpc.Series["CPC"].Points.AddXY(p.SetHv, p.Concentration);
                        chartCpc.ChartAreas["MainArea"].RecalculateAxesScale();
                    }
                }
            });
        }

        private void SetStatus(string text, Color color)
        {
            lblStatus.Text = text;
            lblStatus.ForeColor = color;
        }

        private void AddLog(string message)
        {
            string line = $"[{DateTime.Now:HH:mm:ss}] {message}";

            txtLog.AppendText(line + Environment.NewLine);

            if (txtLog.Lines.Length > 400)
            {
                string[] lines = txtLog.Lines;
                string[] newLines = new string[250];

                Array.Copy(lines, lines.Length - 250, newLines, 0, 250);

                txtLog.Lines = newLines;
                txtLog.SelectionStart = txtLog.TextLength;
                txtLog.ScrollToCaret();
            }
        }

        private void SafeUi(Action action)
        {
            if (IsDisposed) return;

            if (InvokeRequired)
                BeginInvoke(action);
            else
                action();
        }

        private void btnStartWatch_Click(object sender, EventArgs e)
        {
            controller.StartWatching();

            btnStartWatch.Enabled = false;
            btnStopWatch.Enabled = true;

            SetStatus("Waiting", Color.RoyalBlue);
            AddLog("Started folder watching.");
        }

        private async void btnStopWatch_Click(object sender, EventArgs e)
        {
            btnStopWatch.Enabled = false;
            await controller.StopWatchingAsync();

            btnStartWatch.Enabled = true;

            SetStatus("Stopped", Color.Gray);
            AddLog("Stopped folder watching.");
        }

        private void btnStartFlow_Click(object sender, EventArgs e)
        {
            try
            {
                FlowControlSettings settings = ReadFlowSettingsFromGui();

                flowController = new FlowPidController(settings);
                flowController.FlowStatusUpdated += FlowController_FlowStatusUpdated;
                flowController.LogMessage += Controller_LogMessage;

                flowController.Start();

                controller.SetFlowController(flowController);

                btnStartFlow.Enabled = false;
                btnStopFlow.Enabled = true;

                SetFlowInputEnabled(false);

                AddLog("Flow control started.");
            }
            catch (Exception ex)
            {
                AddLog("Failed to start flow control: " + ex.Message);
                MessageBox.Show(ex.Message, "Flow control error");
            }
        }

        private void btnStopFlow_Click(object sender, EventArgs e)
        {
            try
            {
                FlowPidController oldController = flowController;
                flowController = null;
                controller.SetFlowController(null);
                oldController?.Stop();
                oldController?.Dispose();

                btnStartFlow.Enabled = true;
                btnStopFlow.Enabled = false;

                SetFlowInputEnabled(true);

                lblFlowSetpoint.Text = "SP: -- L/min";
                lblFlowMeasured.Text = "PV: -- L/min";
                lblFlowAo.Text = "AO: -- V";
                lblFlowError.Text = "Error: -- L/min";

                AddLog("Flow control stopped.");
            }
            catch (Exception ex)
            {
                AddLog("Failed to stop flow control: " + ex.Message);
            }
        }

        private FlowControlSettings ReadFlowSettingsFromGui()
        {
            var s = new FlowControlSettings
            {
                FlowAoPhysicalChannel = txtFlowAoChannel.Text.Trim(),
                FlowAiPhysicalChannel = txtFlowAiChannel.Text.Trim(),

                FlowSetpointLpm = (double)numFlowSetpoint.Value,

                FlowSensorMinVoltage = (double)numFlowSensorMinV.Value,
                FlowSensorMaxVoltage = (double)numFlowSensorMaxV.Value,
                FlowAtSensorMinVoltage = (double)numFlowAtMinV.Value,
                FlowAtSensorMaxVoltage = (double)numFlowAtMaxV.Value,

                FlowControlMinVoltage = (double)numFlowControlMinV.Value,
                FlowControlMaxVoltage = (double)numFlowControlMaxV.Value,
                FlowControlInitialVoltage = (double)numFlowInitialV.Value,

                Kp = (double)numFlowKp.Value,
                Ki = (double)numFlowKi.Value,
                Kd = (double)numFlowKd.Value,

                IntervalMs = (int)numFlowInterval.Value
            };

            s.Validate();
            return s;
        }

        private void FlowController_FlowStatusUpdated(object sender, FlowStatus status)
        {
            SafeUi(() =>
            {
                lblFlowSetpoint.Text = "SP: " + status.SetpointLpm.ToString("F3") + " L/min";
                lblFlowMeasured.Text = "PV: " + status.MeasuredLpm.ToString("F3") + " L/min";
                lblFlowAo.Text = "AO: " + status.ControlVoltage.ToString("F3") + " V";
                lblFlowError.Text = "Error: " + status.ErrorLpm.ToString("F3") + " L/min";
            });
        }

        private void SetFlowInputEnabled(bool enabled)
        {
            txtFlowAoChannel.Enabled = enabled;
            txtFlowAiChannel.Enabled = enabled;

            numFlowSetpoint.Enabled = enabled;
            numFlowKp.Enabled = enabled;
            numFlowKi.Enabled = enabled;
            numFlowKd.Enabled = enabled;
            numFlowInterval.Enabled = enabled;

            numFlowSensorMinV.Enabled = enabled;
            numFlowSensorMaxV.Enabled = enabled;
            numFlowAtMinV.Enabled = enabled;
            numFlowAtMaxV.Enabled = enabled;

            numFlowControlMinV.Enabled = enabled;
            numFlowControlMaxV.Enabled = enabled;
            numFlowInitialV.Enabled = enabled;
        }

        private void btnClearGraph_Click(object sender, EventArgs e)
        {
            chartCpc.Series["CPC"].Points.Clear();
            AddLog("Graph cleared.");
        }

        protected override async void OnFormClosing(FormClosingEventArgs e)
        {
            if (closeReady)
            {
                base.OnFormClosing(e);
                return;
            }

            e.Cancel = true;
            if (closing) return;
            closing = true;
            Enabled = false;

            try
            {
                await controller.StopWatchingAsync();
            }
            catch (Exception ex)
            {
                AddLog("Failed to stop measurement safely: " + ex.Message);
            }

            try
            {
                FlowPidController oldController = flowController;
                flowController = null;
                controller.SetFlowController(null);
                oldController?.Stop();
                oldController?.Dispose();
            }
            catch (Exception ex)
            {
                AddLog("Failed to stop flow safely: " + ex.Message);
            }

            controller.Dispose();
            closeReady = true;
            Close();
        }
    }
}
