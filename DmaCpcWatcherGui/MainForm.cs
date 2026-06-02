using System;
using System.Drawing;
using System.Windows.Forms;

namespace DmaCpcWatcherGui
{
    public partial class MainForm : Form
    {
        private MeasurementController controller;
        private FlowPidController flowController;

        public MainForm()
        {
            InitializeComponent();

            InitializeController();
            InitializeInitialGuiValues();
            InitializeChart();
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
            lblStatus.Text = "Stopped";
            lblHv.Text = "-- V";
            lblHvAo.Text = "-- V";
            lblCpc.Text = "-- #/cm³";
            lblCurrentFile.Text = "Current file: -";

            lblFlowSetpoint.Text = "SP: -- L/min";
            lblFlowMeasured.Text = "PV: -- L/min";
            lblFlowAo.Text = "AO: -- V";
            lblFlowError.Text = "Error: -- L/min";

            btnStopWatch.Enabled = false;
            btnStopFlow.Enabled = false;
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
    }
}