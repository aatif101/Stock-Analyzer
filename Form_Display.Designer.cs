namespace Project3
{
    partial class Form_Display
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
            this.components = new System.ComponentModel.Container();
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea1 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea2 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Legend legend1 = new System.Windows.Forms.DataVisualization.Charting.Legend();
            System.Windows.Forms.DataVisualization.Charting.Series series1 = new System.Windows.Forms.DataVisualization.Charting.Series();
            System.Windows.Forms.DataVisualization.Charting.Series series2 = new System.Windows.Forms.DataVisualization.Charting.Series();
            this.button_Refresh = new System.Windows.Forms.Button();
            this.openFileDialog_LoadTicker = new System.Windows.Forms.OpenFileDialog();
            this.dateTimePicker_StartDate = new System.Windows.Forms.DateTimePicker();
            this.dateTimePicker_EndDate = new System.Windows.Forms.DateTimePicker();
            this.label_StartDate = new System.Windows.Forms.Label();
            this.label_EndDate = new System.Windows.Forms.Label();
            this.chart_LoadTicker = new System.Windows.Forms.DataVisualization.Charting.Chart();
            this.hScrollBar_Margin = new System.Windows.Forms.HScrollBar();
            this.label_Margin = new System.Windows.Forms.Label();
            this.textBox_Margin = new System.Windows.Forms.TextBox();
            this.label_DownWaves = new System.Windows.Forms.Label();
            this.label_UpWaves = new System.Windows.Forms.Label();
            this.checkedListBox_UpWaves = new System.Windows.Forms.CheckedListBox();
            this.checkedListBox_DownWaves = new System.Windows.Forms.CheckedListBox();
            this.button_StartStop = new System.Windows.Forms.Button();
            this.timer_Simulation = new System.Windows.Forms.Timer(this.components);
            this.button_Increase = new System.Windows.Forms.Button();
            this.button_Decrease = new System.Windows.Forms.Button();
            this.label_Simulation = new System.Windows.Forms.Label();
            this.label_ConfirmCount = new System.Windows.Forms.Label();
            this.hScrollBar_PercentRange = new System.Windows.Forms.HScrollBar();
            this.label_PercentRange = new System.Windows.Forms.Label();
            this.label_StepSize = new System.Windows.Forms.Label();
            this.hScrollBar_StepSize = new System.Windows.Forms.HScrollBar();
            this.label_Price = new System.Windows.Forms.Label();
            this.hScrollBar_Tolerance = new System.Windows.Forms.HScrollBar();
            this.label_Tolerance = new System.Windows.Forms.Label();
            this.BindingSource_Candlestick = new System.Windows.Forms.BindingSource(this.components);
            ((System.ComponentModel.ISupportInitialize)(this.chart_LoadTicker)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.BindingSource_Candlestick)).BeginInit();
            this.SuspendLayout();
            // 
            // button_Refresh
            // 
            this.button_Refresh.Location = new System.Drawing.Point(1149, 705);
            this.button_Refresh.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.button_Refresh.Name = "button_Refresh";
            this.button_Refresh.Size = new System.Drawing.Size(91, 54);
            this.button_Refresh.TabIndex = 0;
            this.button_Refresh.Text = "Refresh";
            this.button_Refresh.UseVisualStyleBackColor = true;
            this.button_Refresh.Click += new System.EventHandler(this.button_Refresh_Click);
            // 
            // openFileDialog_LoadTicker
            // 
            this.openFileDialog_LoadTicker.FileName = "AAPL-Month.csv";
            this.openFileDialog_LoadTicker.Multiselect = true;
            // 
            // dateTimePicker_StartDate
            // 
            this.dateTimePicker_StartDate.Location = new System.Drawing.Point(1068, 615);
            this.dateTimePicker_StartDate.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.dateTimePicker_StartDate.Name = "dateTimePicker_StartDate";
            this.dateTimePicker_StartDate.Size = new System.Drawing.Size(272, 22);
            this.dateTimePicker_StartDate.TabIndex = 1;
            this.dateTimePicker_StartDate.Value = new System.DateTime(2022, 1, 1, 0, 0, 0, 0);
            // 
            // dateTimePicker_EndDate
            // 
            this.dateTimePicker_EndDate.Location = new System.Drawing.Point(1068, 662);
            this.dateTimePicker_EndDate.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.dateTimePicker_EndDate.Name = "dateTimePicker_EndDate";
            this.dateTimePicker_EndDate.Size = new System.Drawing.Size(272, 22);
            this.dateTimePicker_EndDate.TabIndex = 2;
            // 
            // label_StartDate
            // 
            this.label_StartDate.AutoSize = true;
            this.label_StartDate.Location = new System.Drawing.Point(979, 619);
            this.label_StartDate.Name = "label_StartDate";
            this.label_StartDate.Size = new System.Drawing.Size(69, 16);
            this.label_StartDate.TabIndex = 3;
            this.label_StartDate.Text = "Start Date:";
            // 
            // label_EndDate
            // 
            this.label_EndDate.AutoSize = true;
            this.label_EndDate.Location = new System.Drawing.Point(979, 666);
            this.label_EndDate.Name = "label_EndDate";
            this.label_EndDate.Size = new System.Drawing.Size(66, 16);
            this.label_EndDate.TabIndex = 4;
            this.label_EndDate.Text = "End Date:";
            // 
            // chart_LoadTicker
            // 
            chartArea1.Name = "ChartArea_OHLC";
            chartArea2.AlignWithChartArea = "ChartArea_OHLC";
            chartArea2.Name = "ChartArea_Volume";
            chartArea2.Visible = false;
            this.chart_LoadTicker.ChartAreas.Add(chartArea1);
            this.chart_LoadTicker.ChartAreas.Add(chartArea2);
            this.chart_LoadTicker.DataSource = this.BindingSource_Candlestick;
            this.chart_LoadTicker.Dock = System.Windows.Forms.DockStyle.Top;
            legend1.Enabled = false;
            legend1.Name = "Legend1";
            this.chart_LoadTicker.Legends.Add(legend1);
            this.chart_LoadTicker.Location = new System.Drawing.Point(0, 0);
            this.chart_LoadTicker.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.chart_LoadTicker.Name = "chart_LoadTicker";
            series1.ChartArea = "ChartArea_OHLC";
            series1.ChartType = System.Windows.Forms.DataVisualization.Charting.SeriesChartType.Candlestick;
            series1.CustomProperties = "PriceDownColor=Red, PriceUpColor=Lime";
            series1.IsXValueIndexed = true;
            series1.Legend = "Legend1";
            series1.Name = "Series_OHLC";
            series1.XValueMember = "Date";
            series1.XValueType = System.Windows.Forms.DataVisualization.Charting.ChartValueType.DateTime;
            series1.YValueMembers = "High, Low, Open, Close";
            series1.YValuesPerPoint = 4;
            series2.ChartArea = "ChartArea_Volume";
            series2.IsXValueIndexed = true;
            series2.Legend = "Legend1";
            series2.Name = "Series_Volume";
            series2.XValueMember = "Date";
            series2.XValueType = System.Windows.Forms.DataVisualization.Charting.ChartValueType.Date;
            series2.YValueMembers = "Volume";
            this.chart_LoadTicker.Series.Add(series1);
            this.chart_LoadTicker.Series.Add(series2);
            this.chart_LoadTicker.Size = new System.Drawing.Size(1404, 597);
            this.chart_LoadTicker.TabIndex = 6;
            this.chart_LoadTicker.Text = "Stock";
            this.chart_LoadTicker.MouseDown += new System.Windows.Forms.MouseEventHandler(this.chart_LoadTicker_MouseDown);
            this.chart_LoadTicker.MouseMove += new System.Windows.Forms.MouseEventHandler(this.chart_LoadTicker_MouseMove);
            this.chart_LoadTicker.MouseUp += new System.Windows.Forms.MouseEventHandler(this.chart_LoadTicker_MouseUp);
            // 
            // hScrollBar_Margin
            // 
            this.hScrollBar_Margin.LargeChange = 1;
            this.hScrollBar_Margin.Location = new System.Drawing.Point(573, 638);
            this.hScrollBar_Margin.Name = "hScrollBar_Margin";
            this.hScrollBar_Margin.Size = new System.Drawing.Size(109, 34);
            this.hScrollBar_Margin.TabIndex = 9;
            this.hScrollBar_Margin.Scroll += new System.Windows.Forms.ScrollEventHandler(this.hScrollBar_Margin_Scroll);
            // 
            // label_Margin
            // 
            this.label_Margin.AutoSize = true;
            this.label_Margin.Location = new System.Drawing.Point(603, 614);
            this.label_Margin.Name = "label_Margin";
            this.label_Margin.Size = new System.Drawing.Size(48, 16);
            this.label_Margin.TabIndex = 10;
            this.label_Margin.Text = "Margin";
            // 
            // textBox_Margin
            // 
            this.textBox_Margin.Location = new System.Drawing.Point(597, 674);
            this.textBox_Margin.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.textBox_Margin.Name = "textBox_Margin";
            this.textBox_Margin.Size = new System.Drawing.Size(68, 22);
            this.textBox_Margin.TabIndex = 11;
            this.textBox_Margin.TextChanged += new System.EventHandler(this.textBox_Margin_TextChanged);
            // 
            // label_DownWaves
            // 
            this.label_DownWaves.AutoSize = true;
            this.label_DownWaves.Location = new System.Drawing.Point(131, 614);
            this.label_DownWaves.Name = "label_DownWaves";
            this.label_DownWaves.Size = new System.Drawing.Size(87, 16);
            this.label_DownWaves.TabIndex = 17;
            this.label_DownWaves.Text = "Down Waves";
            // 
            // label_UpWaves
            // 
            this.label_UpWaves.AutoSize = true;
            this.label_UpWaves.Location = new System.Drawing.Point(376, 614);
            this.label_UpWaves.Name = "label_UpWaves";
            this.label_UpWaves.Size = new System.Drawing.Size(71, 16);
            this.label_UpWaves.TabIndex = 16;
            this.label_UpWaves.Text = "Up Waves";
            // 
            // checkedListBox_UpWaves
            // 
            this.checkedListBox_UpWaves.FormattingEnabled = true;
            this.checkedListBox_UpWaves.Location = new System.Drawing.Point(311, 638);
            this.checkedListBox_UpWaves.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.checkedListBox_UpWaves.Name = "checkedListBox_UpWaves";
            this.checkedListBox_UpWaves.Size = new System.Drawing.Size(198, 89);
            this.checkedListBox_UpWaves.TabIndex = 15;
            this.checkedListBox_UpWaves.ItemCheck += new System.Windows.Forms.ItemCheckEventHandler(this.checkedListBox_UpWaves_ItemCheck);
            // 
            // checkedListBox_DownWaves
            // 
            this.checkedListBox_DownWaves.FormattingEnabled = true;
            this.checkedListBox_DownWaves.Location = new System.Drawing.Point(29, 638);
            this.checkedListBox_DownWaves.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.checkedListBox_DownWaves.Name = "checkedListBox_DownWaves";
            this.checkedListBox_DownWaves.Size = new System.Drawing.Size(209, 89);
            this.checkedListBox_DownWaves.TabIndex = 14;
            this.checkedListBox_DownWaves.ItemCheck += new System.Windows.Forms.ItemCheckEventHandler(this.checkedListBox_DownWaves_ItemCheck);
            // 
            // button_StartStop
            // 
            this.button_StartStop.Location = new System.Drawing.Point(776, 619);
            this.button_StartStop.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.button_StartStop.Name = "button_StartStop";
            this.button_StartStop.Size = new System.Drawing.Size(101, 38);
            this.button_StartStop.TabIndex = 18;
            this.button_StartStop.Text = "Start\r\n";
            this.button_StartStop.UseVisualStyleBackColor = true;
            this.button_StartStop.Click += new System.EventHandler(this.button_StartStop_Click);
            // 
            // timer_Simulation
            // 
            this.timer_Simulation.Tick += new System.EventHandler(this.timer_Simulation_Tick);
            // 
            // button_Increase
            // 
            this.button_Increase.Location = new System.Drawing.Point(736, 666);
            this.button_Increase.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.button_Increase.Name = "button_Increase";
            this.button_Increase.Size = new System.Drawing.Size(81, 28);
            this.button_Increase.TabIndex = 19;
            this.button_Increase.Text = "+";
            this.button_Increase.UseVisualStyleBackColor = true;
            this.button_Increase.Click += new System.EventHandler(this.button_Increase_Click);
            // 
            // button_Decrease
            // 
            this.button_Decrease.Location = new System.Drawing.Point(848, 666);
            this.button_Decrease.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.button_Decrease.Name = "button_Decrease";
            this.button_Decrease.Size = new System.Drawing.Size(79, 28);
            this.button_Decrease.TabIndex = 20;
            this.button_Decrease.Text = "-";
            this.button_Decrease.UseVisualStyleBackColor = true;
            this.button_Decrease.Click += new System.EventHandler(this.button_Decrease_Click);
            // 
            // label_Simulation
            // 
            this.label_Simulation.AutoSize = true;
            this.label_Simulation.Location = new System.Drawing.Point(795, 601);
            this.label_Simulation.Name = "label_Simulation";
            this.label_Simulation.Size = new System.Drawing.Size(69, 16);
            this.label_Simulation.TabIndex = 21;
            this.label_Simulation.Text = "Simulation";
            // 
            // label_ConfirmCount
            // 
            this.label_ConfirmCount.AutoSize = true;
            this.label_ConfirmCount.Location = new System.Drawing.Point(745, 702);
            this.label_ConfirmCount.Name = "label_ConfirmCount";
            this.label_ConfirmCount.Size = new System.Drawing.Size(141, 16);
            this.label_ConfirmCount.TabIndex = 22;
            this.label_ConfirmCount.Text = "Confirmations Count : 0";
            // 
            // hScrollBar_PercentRange
            // 
            this.hScrollBar_PercentRange.LargeChange = 5;
            this.hScrollBar_PercentRange.Location = new System.Drawing.Point(124, 738);
            this.hScrollBar_PercentRange.Minimum = 1;
            this.hScrollBar_PercentRange.Name = "hScrollBar_PercentRange";
            this.hScrollBar_PercentRange.Size = new System.Drawing.Size(101, 34);
            this.hScrollBar_PercentRange.TabIndex = 100;
            this.hScrollBar_PercentRange.Value = 20;
            this.hScrollBar_PercentRange.Scroll += new System.Windows.Forms.ScrollEventHandler(this.hScrollBar_PercentRange_Scroll);
            // 
            // label_PercentRange
            // 
            this.label_PercentRange.AutoSize = true;
            this.label_PercentRange.Location = new System.Drawing.Point(26, 741);
            this.label_PercentRange.Name = "label_PercentRange";
            this.label_PercentRange.Size = new System.Drawing.Size(95, 16);
            this.label_PercentRange.TabIndex = 24;
            this.label_PercentRange.Text = "Range (20%) - ";
            // 
            // label_StepSize
            // 
            this.label_StepSize.AutoSize = true;
            this.label_StepSize.Location = new System.Drawing.Point(286, 741);
            this.label_StepSize.Name = "label_StepSize";
            this.label_StepSize.Size = new System.Drawing.Size(96, 16);
            this.label_StepSize.TabIndex = 25;
            this.label_StepSize.Text = "Step Size (20) -";
            // 
            // hScrollBar_StepSize
            // 
            this.hScrollBar_StepSize.LargeChange = 5;
            this.hScrollBar_StepSize.Location = new System.Drawing.Point(406, 741);
            this.hScrollBar_StepSize.Minimum = 1;
            this.hScrollBar_StepSize.Name = "hScrollBar_StepSize";
            this.hScrollBar_StepSize.Size = new System.Drawing.Size(103, 29);
            this.hScrollBar_StepSize.TabIndex = 26;
            this.hScrollBar_StepSize.Value = 20;
            this.hScrollBar_StepSize.Scroll += new System.Windows.Forms.ScrollEventHandler(this.hScrollBar_StepSize_Scroll);
            // 
            // label_Price
            // 
            this.label_Price.AutoSize = true;
            this.label_Price.Location = new System.Drawing.Point(805, 724);
            this.label_Price.Name = "label_Price";
            this.label_Price.Size = new System.Drawing.Size(48, 16);
            this.label_Price.TabIndex = 27;
            this.label_Price.Text = "Price - ";
            // 
            // hScrollBar_Tolerance
            // 
            this.hScrollBar_Tolerance.LargeChange = 1;
            this.hScrollBar_Tolerance.Location = new System.Drawing.Point(573, 724);
            this.hScrollBar_Tolerance.Maximum = 5;
            this.hScrollBar_Tolerance.Name = "hScrollBar_Tolerance";
            this.hScrollBar_Tolerance.Size = new System.Drawing.Size(163, 33);
            this.hScrollBar_Tolerance.TabIndex = 28;
            this.hScrollBar_Tolerance.Value = 1;
            this.hScrollBar_Tolerance.Scroll += new System.Windows.Forms.ScrollEventHandler(this.hScrollBar_Tolerance_Scroll);
            // 
            // label_Tolerance
            // 
            this.label_Tolerance.AutoSize = true;
            this.label_Tolerance.Location = new System.Drawing.Point(570, 708);
            this.label_Tolerance.Name = "label_Tolerance";
            this.label_Tolerance.Size = new System.Drawing.Size(154, 16);
            this.label_Tolerance.TabIndex = 29;
            this.label_Tolerance.Text = "Confrimation Percentage";
            this.label_Tolerance.Click += new System.EventHandler(this.label1_Click);
            // 
            // BindingSource_Candlestick
            // 
            this.BindingSource_Candlestick.DataSource = typeof(Project3.Candlestick);
            // 
            // Form_Display
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoSize = true;
            this.ClientSize = new System.Drawing.Size(1404, 773);
            this.Controls.Add(this.label_Tolerance);
            this.Controls.Add(this.hScrollBar_Tolerance);
            this.Controls.Add(this.label_Price);
            this.Controls.Add(this.hScrollBar_StepSize);
            this.Controls.Add(this.label_StepSize);
            this.Controls.Add(this.label_PercentRange);
            this.Controls.Add(this.hScrollBar_PercentRange);
            this.Controls.Add(this.label_ConfirmCount);
            this.Controls.Add(this.label_Simulation);
            this.Controls.Add(this.button_Decrease);
            this.Controls.Add(this.button_Increase);
            this.Controls.Add(this.button_StartStop);
            this.Controls.Add(this.label_DownWaves);
            this.Controls.Add(this.label_UpWaves);
            this.Controls.Add(this.checkedListBox_UpWaves);
            this.Controls.Add(this.checkedListBox_DownWaves);
            this.Controls.Add(this.textBox_Margin);
            this.Controls.Add(this.label_Margin);
            this.Controls.Add(this.hScrollBar_Margin);
            this.Controls.Add(this.chart_LoadTicker);
            this.Controls.Add(this.label_EndDate);
            this.Controls.Add(this.label_StartDate);
            this.Controls.Add(this.dateTimePicker_EndDate);
            this.Controls.Add(this.dateTimePicker_StartDate);
            this.Controls.Add(this.button_Refresh);
            this.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.MinimizeBox = false;
            this.Name = "Form_Display";
            this.Text = "Stock Analysis Project";
            this.Load += new System.EventHandler(this.Form_Display_Load);
            ((System.ComponentModel.ISupportInitialize)(this.chart_LoadTicker)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.BindingSource_Candlestick)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button button_Refresh;
        private System.Windows.Forms.OpenFileDialog openFileDialog_LoadTicker;
        private System.Windows.Forms.DateTimePicker dateTimePicker_StartDate;
        private System.Windows.Forms.DateTimePicker dateTimePicker_EndDate;
        private System.Windows.Forms.Label label_StartDate;
        private System.Windows.Forms.Label label_EndDate;
        private System.Windows.Forms.BindingSource BindingSource_Candlestick;
        private System.Windows.Forms.DataVisualization.Charting.Chart chart_LoadTicker;
        private System.Windows.Forms.HScrollBar hScrollBar_Margin;
        private System.Windows.Forms.Label label_Margin;
        private System.Windows.Forms.TextBox textBox_Margin;
        private System.Windows.Forms.Label label_DownWaves;
        private System.Windows.Forms.Label label_UpWaves;
        private System.Windows.Forms.CheckedListBox checkedListBox_UpWaves;
        private System.Windows.Forms.CheckedListBox checkedListBox_DownWaves;
        private System.Windows.Forms.Button button_StartStop;
        private System.Windows.Forms.Timer timer_Simulation;
        private System.Windows.Forms.Button button_Increase;
        private System.Windows.Forms.Button button_Decrease;
        private System.Windows.Forms.Label label_Simulation;
        private System.Windows.Forms.Label label_ConfirmCount;
        private System.Windows.Forms.HScrollBar hScrollBar_PercentRange;
        private System.Windows.Forms.Label label_PercentRange;
        private System.Windows.Forms.Label label_StepSize;
        private System.Windows.Forms.HScrollBar hScrollBar_StepSize;
        private System.Windows.Forms.Label label_Price;
        private System.Windows.Forms.HScrollBar hScrollBar_Tolerance;
        private System.Windows.Forms.Label label_Tolerance;
    }
}

