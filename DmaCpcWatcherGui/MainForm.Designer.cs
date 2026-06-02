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
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea3 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Legend legend3 = new System.Windows.Forms.DataVisualization.Charting.Legend();
            System.Windows.Forms.DataVisualization.Charting.Series series3 = new System.Windows.Forms.DataVisualization.Charting.Series();
            this.btnStartWatch = new System.Windows.Forms.Button();
            this.btnStopWatch = new System.Windows.Forms.Button();
            this.btnStartFlow = new System.Windows.Forms.Button();
            this.btnStopFlow = new System.Windows.Forms.Button();
            this.txtFlowAoChannel = new System.Windows.Forms.TextBox();
            this.txtFlowAiChannel = new System.Windows.Forms.TextBox();
            this.txtLog = new System.Windows.Forms.TextBox();
            this.textBox4 = new System.Windows.Forms.TextBox();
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
            this.SuspendLayout();
            // 
            // btnStartWatch
            // 
            this.btnStartWatch.Location = new System.Drawing.Point(12, 12);
            this.btnStartWatch.Name = "btnStartWatch";
            this.btnStartWatch.Size = new System.Drawing.Size(75, 23);
            this.btnStartWatch.TabIndex = 0;
            this.btnStartWatch.Text = "button1";
            this.btnStartWatch.UseVisualStyleBackColor = true;
            // 
            // btnStopWatch
            // 
            this.btnStopWatch.Location = new System.Drawing.Point(12, 69);
            this.btnStopWatch.Name = "btnStopWatch";
            this.btnStopWatch.Size = new System.Drawing.Size(75, 23);
            this.btnStopWatch.TabIndex = 1;
            this.btnStopWatch.Text = "button2";
            this.btnStopWatch.UseVisualStyleBackColor = true;
            // 
            // btnStartFlow
            // 
            this.btnStartFlow.Location = new System.Drawing.Point(12, 151);
            this.btnStartFlow.Name = "btnStartFlow";
            this.btnStartFlow.Size = new System.Drawing.Size(75, 23);
            this.btnStartFlow.TabIndex = 2;
            this.btnStartFlow.Text = "button3";
            this.btnStartFlow.UseVisualStyleBackColor = true;
            // 
            // btnStopFlow
            // 
            this.btnStopFlow.Location = new System.Drawing.Point(12, 224);
            this.btnStopFlow.Name = "btnStopFlow";
            this.btnStopFlow.Size = new System.Drawing.Size(75, 23);
            this.btnStopFlow.TabIndex = 3;
            this.btnStopFlow.Text = "button4";
            this.btnStopFlow.UseVisualStyleBackColor = true;
            // 
            // txtFlowAoChannel
            // 
            this.txtFlowAoChannel.Location = new System.Drawing.Point(167, 14);
            this.txtFlowAoChannel.Name = "txtFlowAoChannel";
            this.txtFlowAoChannel.Size = new System.Drawing.Size(100, 19);
            this.txtFlowAoChannel.TabIndex = 4;
            // 
            // txtFlowAiChannel
            // 
            this.txtFlowAiChannel.Location = new System.Drawing.Point(167, 71);
            this.txtFlowAiChannel.Name = "txtFlowAiChannel";
            this.txtFlowAiChannel.Size = new System.Drawing.Size(100, 19);
            this.txtFlowAiChannel.TabIndex = 5;
            // 
            // txtLog
            // 
            this.txtLog.Location = new System.Drawing.Point(466, 347);
            this.txtLog.Multiline = true;
            this.txtLog.Name = "txtLog";
            this.txtLog.ReadOnly = true;
            this.txtLog.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtLog.Size = new System.Drawing.Size(300, 75);
            this.txtLog.TabIndex = 6;
            // 
            // textBox4
            // 
            this.textBox4.Location = new System.Drawing.Point(167, 208);
            this.textBox4.Name = "textBox4";
            this.textBox4.Size = new System.Drawing.Size(100, 19);
            this.textBox4.TabIndex = 7;
            // 
            // btnClearGraph
            // 
            this.btnClearGraph.Location = new System.Drawing.Point(12, 280);
            this.btnClearGraph.Name = "btnClearGraph";
            this.btnClearGraph.Size = new System.Drawing.Size(75, 23);
            this.btnClearGraph.TabIndex = 8;
            this.btnClearGraph.Text = "button1";
            this.btnClearGraph.UseVisualStyleBackColor = true;
            // 
            // lblStatus
            // 
            this.lblStatus.AutoSize = true;
            this.lblStatus.Location = new System.Drawing.Point(109, 17);
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.Size = new System.Drawing.Size(35, 12);
            this.lblStatus.TabIndex = 9;
            this.lblStatus.Text = "label1";
            // 
            // lblHv
            // 
            this.lblHv.AutoSize = true;
            this.lblHv.Location = new System.Drawing.Point(109, 74);
            this.lblHv.Name = "lblHv";
            this.lblHv.Size = new System.Drawing.Size(35, 12);
            this.lblHv.TabIndex = 9;
            this.lblHv.Text = "label1";
            // 
            // lblHvAo
            // 
            this.lblHvAo.AutoSize = true;
            this.lblHvAo.Location = new System.Drawing.Point(109, 125);
            this.lblHvAo.Name = "lblHvAo";
            this.lblHvAo.Size = new System.Drawing.Size(35, 12);
            this.lblHvAo.TabIndex = 9;
            this.lblHvAo.Text = "label1";
            // 
            // lblCpc
            // 
            this.lblCpc.AutoSize = true;
            this.lblCpc.Location = new System.Drawing.Point(109, 176);
            this.lblCpc.Name = "lblCpc";
            this.lblCpc.Size = new System.Drawing.Size(35, 12);
            this.lblCpc.TabIndex = 9;
            this.lblCpc.Text = "label1";
            // 
            // lblCurrentFile
            // 
            this.lblCurrentFile.AutoSize = true;
            this.lblCurrentFile.Location = new System.Drawing.Point(109, 224);
            this.lblCurrentFile.Name = "lblCurrentFile";
            this.lblCurrentFile.Size = new System.Drawing.Size(35, 12);
            this.lblCurrentFile.TabIndex = 9;
            this.lblCurrentFile.Text = "label1";
            // 
            // lblFlowSetpoint
            // 
            this.lblFlowSetpoint.AutoSize = true;
            this.lblFlowSetpoint.Location = new System.Drawing.Point(109, 274);
            this.lblFlowSetpoint.Name = "lblFlowSetpoint";
            this.lblFlowSetpoint.Size = new System.Drawing.Size(35, 12);
            this.lblFlowSetpoint.TabIndex = 9;
            this.lblFlowSetpoint.Text = "label1";
            // 
            // lblFlowMeasured
            // 
            this.lblFlowMeasured.AutoSize = true;
            this.lblFlowMeasured.Location = new System.Drawing.Point(109, 311);
            this.lblFlowMeasured.Name = "lblFlowMeasured";
            this.lblFlowMeasured.Size = new System.Drawing.Size(35, 12);
            this.lblFlowMeasured.TabIndex = 9;
            this.lblFlowMeasured.Text = "label1";
            // 
            // lblFlowAo
            // 
            this.lblFlowAo.AutoSize = true;
            this.lblFlowAo.Location = new System.Drawing.Point(109, 354);
            this.lblFlowAo.Name = "lblFlowAo";
            this.lblFlowAo.Size = new System.Drawing.Size(35, 12);
            this.lblFlowAo.TabIndex = 9;
            this.lblFlowAo.Text = "label1";
            // 
            // lblFlowError
            // 
            this.lblFlowError.AutoSize = true;
            this.lblFlowError.Location = new System.Drawing.Point(109, 395);
            this.lblFlowError.Name = "lblFlowError";
            this.lblFlowError.Size = new System.Drawing.Size(35, 12);
            this.lblFlowError.TabIndex = 9;
            this.lblFlowError.Text = "label1";
            // 
            // numFlowSetpoint
            // 
            this.numFlowSetpoint.Location = new System.Drawing.Point(300, 15);
            this.numFlowSetpoint.Name = "numFlowSetpoint";
            this.numFlowSetpoint.Size = new System.Drawing.Size(120, 19);
            this.numFlowSetpoint.TabIndex = 10;
            // 
            // numFlowKp
            // 
            this.numFlowKp.Location = new System.Drawing.Point(300, 40);
            this.numFlowKp.Name = "numFlowKp";
            this.numFlowKp.Size = new System.Drawing.Size(120, 19);
            this.numFlowKp.TabIndex = 10;
            // 
            // numFlowKi
            // 
            this.numFlowKi.Location = new System.Drawing.Point(300, 65);
            this.numFlowKi.Name = "numFlowKi";
            this.numFlowKi.Size = new System.Drawing.Size(120, 19);
            this.numFlowKi.TabIndex = 10;
            // 
            // numFlowKd
            // 
            this.numFlowKd.Location = new System.Drawing.Point(300, 90);
            this.numFlowKd.Name = "numFlowKd";
            this.numFlowKd.Size = new System.Drawing.Size(120, 19);
            this.numFlowKd.TabIndex = 10;
            // 
            // numFlowSensorMinV
            // 
            this.numFlowSensorMinV.Location = new System.Drawing.Point(300, 144);
            this.numFlowSensorMinV.Name = "numFlowSensorMinV";
            this.numFlowSensorMinV.Size = new System.Drawing.Size(120, 19);
            this.numFlowSensorMinV.TabIndex = 10;
            // 
            // numFlowSensorMaxV
            // 
            this.numFlowSensorMaxV.Location = new System.Drawing.Point(300, 169);
            this.numFlowSensorMaxV.Name = "numFlowSensorMaxV";
            this.numFlowSensorMaxV.Size = new System.Drawing.Size(120, 19);
            this.numFlowSensorMaxV.TabIndex = 10;
            // 
            // numFlowAtMinV
            // 
            this.numFlowAtMinV.Location = new System.Drawing.Point(300, 194);
            this.numFlowAtMinV.Name = "numFlowAtMinV";
            this.numFlowAtMinV.Size = new System.Drawing.Size(120, 19);
            this.numFlowAtMinV.TabIndex = 10;
            // 
            // numFlowAtMaxV
            // 
            this.numFlowAtMaxV.Location = new System.Drawing.Point(300, 219);
            this.numFlowAtMaxV.Name = "numFlowAtMaxV";
            this.numFlowAtMaxV.Size = new System.Drawing.Size(120, 19);
            this.numFlowAtMaxV.TabIndex = 10;
            // 
            // numFlowControlMinV
            // 
            this.numFlowControlMinV.Location = new System.Drawing.Point(300, 244);
            this.numFlowControlMinV.Name = "numFlowControlMinV";
            this.numFlowControlMinV.Size = new System.Drawing.Size(120, 19);
            this.numFlowControlMinV.TabIndex = 10;
            // 
            // numFlowControlMaxV
            // 
            this.numFlowControlMaxV.Location = new System.Drawing.Point(300, 269);
            this.numFlowControlMaxV.Name = "numFlowControlMaxV";
            this.numFlowControlMaxV.Size = new System.Drawing.Size(120, 19);
            this.numFlowControlMaxV.TabIndex = 10;
            // 
            // numFlowInitialV
            // 
            this.numFlowInitialV.Location = new System.Drawing.Point(300, 294);
            this.numFlowInitialV.Name = "numFlowInitialV";
            this.numFlowInitialV.Size = new System.Drawing.Size(120, 19);
            this.numFlowInitialV.TabIndex = 10;
            // 
            // chartCpc
            // 
            chartArea3.Name = "ChartArea1";
            this.chartCpc.ChartAreas.Add(chartArea3);
            legend3.Name = "Legend1";
            this.chartCpc.Legends.Add(legend3);
            this.chartCpc.Location = new System.Drawing.Point(466, 12);
            this.chartCpc.Name = "chartCpc";
            series3.ChartArea = "ChartArea1";
            series3.Legend = "Legend1";
            series3.Name = "Series1";
            this.chartCpc.Series.Add(series3);
            this.chartCpc.Size = new System.Drawing.Size(300, 300);
            this.chartCpc.TabIndex = 11;
            this.chartCpc.Text = "chart1";
            // 
            // numFlowInterval
            // 
            this.numFlowInterval.Location = new System.Drawing.Point(300, 115);
            this.numFlowInterval.Name = "numFlowInterval";
            this.numFlowInterval.Size = new System.Drawing.Size(120, 19);
            this.numFlowInterval.TabIndex = 10;
            // 
            // MainForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.chartCpc);
            this.Controls.Add(this.numFlowInitialV);
            this.Controls.Add(this.numFlowControlMaxV);
            this.Controls.Add(this.numFlowControlMinV);
            this.Controls.Add(this.numFlowAtMaxV);
            this.Controls.Add(this.numFlowAtMinV);
            this.Controls.Add(this.numFlowSensorMaxV);
            this.Controls.Add(this.numFlowSensorMinV);
            this.Controls.Add(this.numFlowInterval);
            this.Controls.Add(this.numFlowKd);
            this.Controls.Add(this.numFlowKi);
            this.Controls.Add(this.numFlowKp);
            this.Controls.Add(this.numFlowSetpoint);
            this.Controls.Add(this.lblFlowError);
            this.Controls.Add(this.lblFlowAo);
            this.Controls.Add(this.lblFlowMeasured);
            this.Controls.Add(this.lblFlowSetpoint);
            this.Controls.Add(this.lblCurrentFile);
            this.Controls.Add(this.lblCpc);
            this.Controls.Add(this.lblHvAo);
            this.Controls.Add(this.lblHv);
            this.Controls.Add(this.lblStatus);
            this.Controls.Add(this.btnClearGraph);
            this.Controls.Add(this.textBox4);
            this.Controls.Add(this.txtLog);
            this.Controls.Add(this.txtFlowAiChannel);
            this.Controls.Add(this.txtFlowAoChannel);
            this.Controls.Add(this.btnStopFlow);
            this.Controls.Add(this.btnStartFlow);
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
        private System.Windows.Forms.TextBox textBox4;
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
    }
}

