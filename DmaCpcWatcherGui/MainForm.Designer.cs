namespace DmaCpcWatcherGui
{
    partial class MainForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea4 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Legend legend4 = new System.Windows.Forms.DataVisualization.Charting.Legend();
            System.Windows.Forms.DataVisualization.Charting.Series series4 = new System.Windows.Forms.DataVisualization.Charting.Series();
            this.btnStartWatch = new System.Windows.Forms.Button();
            this.btnStopWatch = new System.Windows.Forms.Button();
            this.btnStartFlow = new System.Windows.Forms.Button();
            this.btnStopFlow = new System.Windows.Forms.Button();
            this.txtFlowAoChannel = new System.Windows.Forms.TextBox();
            this.txtFlowAiChannel = new System.Windows.Forms.TextBox();
            this.txtLog = new System.Windows.Forms.TextBox();
            this.btnClearGraph = new System.Windows.Forms.Button();
            this.lblStatus = new System.Windows.Forms.Label();
            this.lblHv = new System.Windows.Forms.Label();
            this.lblHvAo = new System.Windows.Forms.Label();
            this.lblCpc = new System.Windows.Forms.Label();
            this.lblCurrentFile = new System.Windows.Forms.Label();
            this.lblFlowSetpoint = new System.Windows.Forms.Label();
            this.lblFlowMeasured = new System.Windows.Forms.Label();
            this.lblFlowAo = new System.Windows.Forms.Label();
            this.lblFlowError = new System.Windows.Forms.Label();
            this.numFlowSetpoint = new System.Windows.Forms.NumericUpDown();
            this.numFlowKp = new System.Windows.Forms.NumericUpDown();
            this.numFlowKi = new System.Windows.Forms.NumericUpDown();
            this.numFlowKd = new System.Windows.Forms.NumericUpDown();
            this.numFlowSensorMinV = new System.Windows.Forms.NumericUpDown();
            this.numFlowSensorMaxV = new System.Windows.Forms.NumericUpDown();
            this.numFlowAtMinV = new System.Windows.Forms.NumericUpDown();
            this.numFlowAtMaxV = new System.Windows.Forms.NumericUpDown();
            this.numFlowControlMinV = new System.Windows.Forms.NumericUpDown();
            this.numFlowControlMaxV = new System.Windows.Forms.NumericUpDown();
            this.numFlowInitialV = new System.Windows.Forms.NumericUpDown();
            this.chartCpc = new System.Windows.Forms.DataVisualization.Charting.Chart();
            this.numFlowInterval = new System.Windows.Forms.NumericUpDown();
            this.panel1 = new System.Windows.Forms.Panel();
            ((System.ComponentModel.ISupportInitialize)(this.numFlowSetpoint)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numFlowKp)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numFlowKi)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numFlowKd)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numFlowSensorMinV)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numFlowSensorMaxV)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numFlowAtMinV)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numFlowAtMaxV)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numFlowControlMinV)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numFlowControlMaxV)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numFlowInitialV)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.chartCpc)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numFlowInterval)).BeginInit();
            this.panel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // btnStartWatch
            // 
            this.btnStartWatch.Location = new System.Drawing.Point(24, 17);
            this.btnStartWatch.Name = "btnStartWatch";
            this.btnStartWatch.Size = new System.Drawing.Size(86, 23);
            this.btnStartWatch.TabIndex = 0;
            this.btnStartWatch.Text = "Start SMPS";
            this.btnStartWatch.UseVisualStyleBackColor = true;
            this.btnStartWatch.Click += new System.EventHandler(this.btnStartWatch_Click);
            // 
            // btnStopWatch
            // 
            this.btnStopWatch.Location = new System.Drawing.Point(24, 46);
            this.btnStopWatch.Name = "btnStopWatch";
            this.btnStopWatch.Size = new System.Drawing.Size(86, 23);
            this.btnStopWatch.TabIndex = 1;
            this.btnStopWatch.Text = "StopSMPS";
            this.btnStopWatch.UseVisualStyleBackColor = true;
            this.btnStopWatch.Click += new System.EventHandler(this.btnStopWatch_Click);
            // 
            // btnStartFlow
            // 
            this.btnStartFlow.Location = new System.Drawing.Point(283, 125);
            this.btnStartFlow.Name = "btnStartFlow";
            this.btnStartFlow.Size = new System.Drawing.Size(86, 23);
            this.btnStartFlow.TabIndex = 2;
            this.btnStartFlow.Text = "Start Sheath";
            this.btnStartFlow.UseVisualStyleBackColor = true;
            this.btnStartFlow.Click += new System.EventHandler(this.btnStartFlow_Click);
            // 
            // btnStopFlow
            // 
            this.btnStopFlow.Location = new System.Drawing.Point(283, 162);
            this.btnStopFlow.Name = "btnStopFlow";
            this.btnStopFlow.Size = new System.Drawing.Size(86, 23);
            this.btnStopFlow.TabIndex = 3;
            this.btnStopFlow.Text = "Stop Sheath";
            this.btnStopFlow.UseVisualStyleBackColor = true;
            this.btnStopFlow.Click += new System.EventHandler(this.btnStopFlow_Click);
            // 
            // txtFlowAoChannel
            // 
            this.txtFlowAoChannel.Location = new System.Drawing.Point(13, 19);
            this.txtFlowAoChannel.Name = "txtFlowAoChannel";
            this.txtFlowAoChannel.Size = new System.Drawing.Size(100, 19);
            this.txtFlowAoChannel.TabIndex = 4;
            this.txtFlowAoChannel.Text = "Flow AO channel";
            // 
            // txtFlowAiChannel
            // 
            this.txtFlowAiChannel.Location = new System.Drawing.Point(14, 44);
            this.txtFlowAiChannel.Name = "txtFlowAiChannel";
            this.txtFlowAiChannel.Size = new System.Drawing.Size(100, 19);
            this.txtFlowAiChannel.TabIndex = 5;
            this.txtFlowAiChannel.Text = "Flow AI channel";
            // 
            // txtLog
            // 
            this.txtLog.Location = new System.Drawing.Point(180, 17);
            this.txtLog.Multiline = true;
            this.txtLog.Name = "txtLog";
            this.txtLog.ReadOnly = true;
            this.txtLog.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtLog.Size = new System.Drawing.Size(232, 80);
            this.txtLog.TabIndex = 6;
            // 
            // btnClearGraph
            // 
            this.btnClearGraph.Location = new System.Drawing.Point(787, 345);
            this.btnClearGraph.Name = "btnClearGraph";
            this.btnClearGraph.Size = new System.Drawing.Size(86, 23);
            this.btnClearGraph.TabIndex = 8;
            this.btnClearGraph.Text = "Clear Graph";
            this.btnClearGraph.UseVisualStyleBackColor = true;
            this.btnClearGraph.Click += new System.EventHandler(this.btnClearGraph_Click);
            // 
            // lblStatus
            // 
            this.lblStatus.AutoSize = true;
            this.lblStatus.Location = new System.Drawing.Point(24, 74);
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.Size = new System.Drawing.Size(38, 12);
            this.lblStatus.TabIndex = 9;
            this.lblStatus.Text = "Status";
            // 
            // lblHv
            // 
            this.lblHv.AutoSize = true;
            this.lblHv.Location = new System.Drawing.Point(121, 46);
            this.lblHv.Name = "lblHv";
            this.lblHv.Size = new System.Drawing.Size(21, 12);
            this.lblHv.TabIndex = 9;
            this.lblHv.Text = "HV";
            // 
            // lblHvAo
            // 
            this.lblHvAo.AutoSize = true;
            this.lblHvAo.Location = new System.Drawing.Point(121, 74);
            this.lblHvAo.Name = "lblHvAo";
            this.lblHvAo.Size = new System.Drawing.Size(41, 12);
            this.lblHvAo.TabIndex = 9;
            this.lblHvAo.Text = "HV AO";
            // 
            // lblCpc
            // 
            this.lblCpc.AutoSize = true;
            this.lblCpc.Location = new System.Drawing.Point(121, 22);
            this.lblCpc.Name = "lblCpc";
            this.lblCpc.Size = new System.Drawing.Size(28, 12);
            this.lblCpc.TabIndex = 9;
            this.lblCpc.Text = "CPC";
            // 
            // lblCurrentFile
            // 
            this.lblCurrentFile.AutoSize = true;
            this.lblCurrentFile.Location = new System.Drawing.Point(24, 104);
            this.lblCurrentFile.Name = "lblCurrentFile";
            this.lblCurrentFile.Size = new System.Drawing.Size(66, 12);
            this.lblCurrentFile.TabIndex = 9;
            this.lblCurrentFile.Text = "Current File";
            // 
            // lblFlowSetpoint
            // 
            this.lblFlowSetpoint.AutoSize = true;
            this.lblFlowSetpoint.Location = new System.Drawing.Point(281, 44);
            this.lblFlowSetpoint.Name = "lblFlowSetpoint";
            this.lblFlowSetpoint.Size = new System.Drawing.Size(48, 12);
            this.lblFlowSetpoint.TabIndex = 9;
            this.lblFlowSetpoint.Text = "Flow SV";
            // 
            // lblFlowMeasured
            // 
            this.lblFlowMeasured.AutoSize = true;
            this.lblFlowMeasured.Location = new System.Drawing.Point(280, 70);
            this.lblFlowMeasured.Name = "lblFlowMeasured";
            this.lblFlowMeasured.Size = new System.Drawing.Size(50, 12);
            this.lblFlowMeasured.TabIndex = 9;
            this.lblFlowMeasured.Text = "Flow MV";
            // 
            // lblFlowAo
            // 
            this.lblFlowAo.AutoSize = true;
            this.lblFlowAo.Location = new System.Drawing.Point(280, 20);
            this.lblFlowAo.Name = "lblFlowAo";
            this.lblFlowAo.Size = new System.Drawing.Size(49, 12);
            this.lblFlowAo.TabIndex = 9;
            this.lblFlowAo.Text = "Flow AO";
            // 
            // lblFlowError
            // 
            this.lblFlowError.AutoSize = true;
            this.lblFlowError.Location = new System.Drawing.Point(280, 97);
            this.lblFlowError.Name = "lblFlowError";
            this.lblFlowError.Size = new System.Drawing.Size(58, 12);
            this.lblFlowError.TabIndex = 9;
            this.lblFlowError.Text = "Flow Error";
            // 
            // numFlowSetpoint
            // 
            this.numFlowSetpoint.Location = new System.Drawing.Point(13, 72);
            this.numFlowSetpoint.Name = "numFlowSetpoint";
            this.numFlowSetpoint.Size = new System.Drawing.Size(101, 19);
            this.numFlowSetpoint.TabIndex = 10;
            // 
            // numFlowKp
            // 
            this.numFlowKp.Location = new System.Drawing.Point(14, 145);
            this.numFlowKp.Name = "numFlowKp";
            this.numFlowKp.Size = new System.Drawing.Size(101, 19);
            this.numFlowKp.TabIndex = 10;
            // 
            // numFlowKi
            // 
            this.numFlowKi.Location = new System.Drawing.Point(15, 171);
            this.numFlowKi.Name = "numFlowKi";
            this.numFlowKi.Size = new System.Drawing.Size(100, 19);
            this.numFlowKi.TabIndex = 10;
            // 
            // numFlowKd
            // 
            this.numFlowKd.Location = new System.Drawing.Point(15, 196);
            this.numFlowKd.Name = "numFlowKd";
            this.numFlowKd.Size = new System.Drawing.Size(100, 19);
            this.numFlowKd.TabIndex = 10;
            // 
            // numFlowSensorMinV
            // 
            this.numFlowSensorMinV.Location = new System.Drawing.Point(138, 45);
            this.numFlowSensorMinV.Name = "numFlowSensorMinV";
            this.numFlowSensorMinV.Size = new System.Drawing.Size(120, 19);
            this.numFlowSensorMinV.TabIndex = 10;
            // 
            // numFlowSensorMaxV
            // 
            this.numFlowSensorMaxV.Location = new System.Drawing.Point(138, 70);
            this.numFlowSensorMaxV.Name = "numFlowSensorMaxV";
            this.numFlowSensorMaxV.Size = new System.Drawing.Size(120, 19);
            this.numFlowSensorMaxV.TabIndex = 10;
            // 
            // numFlowAtMinV
            // 
            this.numFlowAtMinV.Location = new System.Drawing.Point(138, 95);
            this.numFlowAtMinV.Name = "numFlowAtMinV";
            this.numFlowAtMinV.Size = new System.Drawing.Size(120, 19);
            this.numFlowAtMinV.TabIndex = 10;
            // 
            // numFlowAtMaxV
            // 
            this.numFlowAtMaxV.Location = new System.Drawing.Point(138, 120);
            this.numFlowAtMaxV.Name = "numFlowAtMaxV";
            this.numFlowAtMaxV.Size = new System.Drawing.Size(120, 19);
            this.numFlowAtMaxV.TabIndex = 10;
            // 
            // numFlowControlMinV
            // 
            this.numFlowControlMinV.Location = new System.Drawing.Point(138, 145);
            this.numFlowControlMinV.Name = "numFlowControlMinV";
            this.numFlowControlMinV.Size = new System.Drawing.Size(120, 19);
            this.numFlowControlMinV.TabIndex = 10;
            // 
            // numFlowControlMaxV
            // 
            this.numFlowControlMaxV.Location = new System.Drawing.Point(138, 170);
            this.numFlowControlMaxV.Name = "numFlowControlMaxV";
            this.numFlowControlMaxV.Size = new System.Drawing.Size(120, 19);
            this.numFlowControlMaxV.TabIndex = 10;
            // 
            // numFlowInitialV
            // 
            this.numFlowInitialV.Location = new System.Drawing.Point(138, 195);
            this.numFlowInitialV.Name = "numFlowInitialV";
            this.numFlowInitialV.Size = new System.Drawing.Size(120, 19);
            this.numFlowInitialV.TabIndex = 10;
            // 
            // chartCpc
            // 
            chartArea4.Name = "ChartArea1";
            this.chartCpc.ChartAreas.Add(chartArea4);
            legend4.Name = "Legend1";
            this.chartCpc.Legends.Add(legend4);
            this.chartCpc.Location = new System.Drawing.Point(433, 12);
            this.chartCpc.Name = "chartCpc";
            series4.ChartArea = "ChartArea1";
            series4.Legend = "Legend1";
            series4.Name = "Series1";
            this.chartCpc.Series.Add(series4);
            this.chartCpc.Size = new System.Drawing.Size(440, 327);
            this.chartCpc.TabIndex = 11;
            this.chartCpc.Text = "chart1";
            // 
            // numFlowInterval
            // 
            this.numFlowInterval.Location = new System.Drawing.Point(138, 20);
            this.numFlowInterval.Name = "numFlowInterval";
            this.numFlowInterval.Size = new System.Drawing.Size(120, 19);
            this.numFlowInterval.TabIndex = 10;
            // 
            // panel1
            //
            this.panel1.Controls.Add(this.txtFlowAiChannel);
            this.panel1.Controls.Add(this.txtFlowAoChannel);
            this.panel1.Controls.Add(this.numFlowInitialV);
            this.panel1.Controls.Add(this.lblFlowSetpoint);
            this.panel1.Controls.Add(this.numFlowControlMaxV);
            this.panel1.Controls.Add(this.lblFlowMeasured);
            this.panel1.Controls.Add(this.numFlowControlMinV);
            this.panel1.Controls.Add(this.lblFlowAo);
            this.panel1.Controls.Add(this.numFlowAtMaxV);
            this.panel1.Controls.Add(this.lblFlowError);
            this.panel1.Controls.Add(this.numFlowAtMinV);
            this.panel1.Controls.Add(this.btnStartFlow);
            this.panel1.Controls.Add(this.numFlowSensorMaxV);
            this.panel1.Controls.Add(this.numFlowSensorMinV);
            this.panel1.Controls.Add(this.btnStopFlow);
            this.panel1.Controls.Add(this.numFlowInterval);
            this.panel1.Controls.Add(this.numFlowSetpoint);
            this.panel1.Controls.Add(this.numFlowKp);
            this.panel1.Controls.Add(this.numFlowKd);
            this.panel1.Controls.Add(this.numFlowKi);
            this.panel1.Location = new System.Drawing.Point(26, 134);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(386, 234);
            this.panel1.TabIndex = 12;
            //
            // MainForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(903, 393);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.chartCpc);
            this.Controls.Add(this.lblCurrentFile);
            this.Controls.Add(this.lblCpc);
            this.Controls.Add(this.lblHvAo);
            this.Controls.Add(this.lblHv);
            this.Controls.Add(this.lblStatus);
            this.Controls.Add(this.btnClearGraph);
            this.Controls.Add(this.txtLog);
            this.Controls.Add(this.btnStopWatch);
            this.Controls.Add(this.btnStartWatch);
            this.Name = "MainForm";
            this.Text = "Form1";
            ((System.ComponentModel.ISupportInitialize)(this.numFlowSetpoint)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numFlowKp)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numFlowKi)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numFlowKd)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numFlowSensorMinV)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numFlowSensorMaxV)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numFlowAtMinV)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numFlowAtMaxV)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numFlowControlMinV)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numFlowControlMaxV)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numFlowInitialV)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.chartCpc)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numFlowInterval)).EndInit();
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btnStartWatch;
        private System.Windows.Forms.Button btnStopWatch;
        private System.Windows.Forms.Button btnStartFlow;
        private System.Windows.Forms.Button btnStopFlow;
        private System.Windows.Forms.TextBox txtFlowAoChannel;
        private System.Windows.Forms.TextBox txtFlowAiChannel;
        private System.Windows.Forms.TextBox txtLog;
        private System.Windows.Forms.Button btnClearGraph;
        private System.Windows.Forms.Label lblStatus;
        private System.Windows.Forms.Label lblHv;
        private System.Windows.Forms.Label lblHvAo;
        private System.Windows.Forms.Label lblCpc;
        private System.Windows.Forms.Label lblCurrentFile;
        private System.Windows.Forms.Label lblFlowSetpoint;
        private System.Windows.Forms.Label lblFlowMeasured;
        private System.Windows.Forms.Label lblFlowAo;
        private System.Windows.Forms.Label lblFlowError;
        private System.Windows.Forms.NumericUpDown numFlowSetpoint;
        private System.Windows.Forms.NumericUpDown numFlowKp;
        private System.Windows.Forms.NumericUpDown numFlowKi;
        private System.Windows.Forms.NumericUpDown numFlowKd;
        private System.Windows.Forms.NumericUpDown numFlowSensorMinV;
        private System.Windows.Forms.NumericUpDown numFlowSensorMaxV;
        private System.Windows.Forms.NumericUpDown numFlowAtMinV;
        private System.Windows.Forms.NumericUpDown numFlowAtMaxV;
        private System.Windows.Forms.NumericUpDown numFlowControlMinV;
        private System.Windows.Forms.NumericUpDown numFlowControlMaxV;
        private System.Windows.Forms.NumericUpDown numFlowInitialV;
        private System.Windows.Forms.DataVisualization.Charting.Chart chartCpc;
        private System.Windows.Forms.NumericUpDown numFlowInterval;
        private System.Windows.Forms.Panel panel1;
    }
}

