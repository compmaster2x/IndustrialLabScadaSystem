namespace PolygonTraining2.IndustrialLab.UI
{
    partial class RollingMillWindow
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
            components = new System.ComponentModel.Container();
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea1 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Legend legend1 = new System.Windows.Forms.DataVisualization.Charting.Legend();
            System.Windows.Forms.DataVisualization.Charting.Series series1 = new System.Windows.Forms.DataVisualization.Charting.Series();
            pictureBox1 = new PictureBox();
            speedBar1 = new ProgressBar();
            inThicknessBar = new ProgressBar();
            outThicknessBar = new ProgressBar();
            hidroPressBar = new ProgressBar();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            speedBar = new TrackBar();
            pressureBar = new TrackBar();
            label5 = new Label();
            label6 = new Label();
            thickTrack = new TrackBar();
            label7 = new Label();
            radStart = new RadioButton();
            radStop = new RadioButton();
            radReset = new RadioButton();
            storageTable = new TableLayoutPanel();
            chart1 = new System.Windows.Forms.DataVisualization.Charting.Chart();
            estimatedTime = new Label();
            productionTimer = new System.Windows.Forms.Timer(components);
            count = new Label();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)speedBar).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pressureBar).BeginInit();
            ((System.ComponentModel.ISupportInitialize)thickTrack).BeginInit();
            ((System.ComponentModel.ISupportInitialize)chart1).BeginInit();
            SuspendLayout();
            // 
            // pictureBox1
            // 
            pictureBox1.Image = Properties.Resources.Снимок_экрана_2026_11_19_184420;
            pictureBox1.Location = new Point(202, 116);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(391, 159);
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox1.TabIndex = 0;
            pictureBox1.TabStop = false;
            // 
            // speedBar1
            // 
            speedBar1.Location = new Point(37, 38);
            speedBar1.Name = "speedBar1";
            speedBar1.Size = new Size(100, 23);
            speedBar1.TabIndex = 1;
            // 
            // inThicknessBar
            // 
            inThicknessBar.Location = new Point(232, 38);
            inThicknessBar.Name = "inThicknessBar";
            inThicknessBar.Size = new Size(100, 23);
            inThicknessBar.TabIndex = 1;
            // 
            // outThicknessBar
            // 
            outThicknessBar.Location = new Point(464, 38);
            outThicknessBar.Name = "outThicknessBar";
            outThicknessBar.Size = new Size(100, 23);
            outThicknessBar.TabIndex = 1;
            // 
            // hidroPressBar
            // 
            hidroPressBar.Location = new Point(658, 38);
            hidroPressBar.Name = "hidroPressBar";
            hidroPressBar.Size = new Size(100, 23);
            hidroPressBar.TabIndex = 1;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(64, 14);
            label1.Name = "label1";
            label1.Size = new Size(49, 20);
            label1.TabIndex = 2;
            label1.Text = "speed";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(232, 9);
            label2.Name = "label2";
            label2.Size = new Size(83, 20);
            label2.TabIndex = 2;
            label2.Text = "InThickness";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(464, 9);
            label3.Name = "label3";
            label3.Size = new Size(88, 20);
            label3.TabIndex = 2;
            label3.Text = "OutThikness";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(658, 9);
            label4.Name = "label4";
            label4.Size = new Size(123, 20);
            label4.TabIndex = 2;
            label4.Text = "HidraulicPressure";
            label4.Click += label4_Click;
            // 
            // speedBar
            // 
            speedBar.Location = new Point(9, 96);
            speedBar.Name = "speedBar";
            speedBar.Size = new Size(104, 45);
            speedBar.TabIndex = 3;
            // 
            // pressureBar
            // 
            pressureBar.Location = new Point(12, 207);
            pressureBar.Maximum = 200;
            pressureBar.Name = "pressureBar";
            pressureBar.Size = new Size(104, 45);
            pressureBar.TabIndex = 3;
            pressureBar.TickFrequency = 20;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(12, 144);
            label5.Name = "label5";
            label5.Size = new Size(49, 20);
            label5.TabIndex = 2;
            label5.Text = "speed";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(11, 255);
            label6.Name = "label6";
            label6.Size = new Size(64, 20);
            label6.TabIndex = 2;
            label6.Text = "pressure";
            // 
            // thickTrack
            // 
            thickTrack.Location = new Point(9, 304);
            thickTrack.Maximum = 20;
            thickTrack.Minimum = 1;
            thickTrack.Name = "thickTrack";
            thickTrack.Size = new Size(104, 45);
            thickTrack.TabIndex = 3;
            thickTrack.Value = 1;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(9, 364);
            label7.Name = "label7";
            label7.Size = new Size(83, 20);
            label7.TabIndex = 2;
            label7.Text = "inThickness";
            // 
            // radStart
            // 
            radStart.AutoSize = true;
            radStart.Location = new Point(151, 281);
            radStart.Name = "radStart";
            radStart.Size = new Size(114, 24);
            radStart.TabIndex = 4;
            radStart.TabStop = true;
            radStart.Text = "radioButton1";
            radStart.UseVisualStyleBackColor = true;
            radStart.CheckedChanged += radStart_CheckedChanged;
            // 
            // radStop
            // 
            radStop.AutoSize = true;
            radStop.Location = new Point(151, 311);
            radStop.Name = "radStop";
            radStop.Size = new Size(114, 24);
            radStop.TabIndex = 4;
            radStop.TabStop = true;
            radStop.Text = "radioButton1";
            radStop.UseVisualStyleBackColor = true;
            radStop.CheckedChanged += radStop_CheckedChanged;
            // 
            // radReset
            // 
            radReset.AutoSize = true;
            radReset.Location = new Point(151, 341);
            radReset.Name = "radReset";
            radReset.Size = new Size(114, 24);
            radReset.TabIndex = 4;
            radReset.TabStop = true;
            radReset.Text = "radioButton1";
            radReset.UseVisualStyleBackColor = true;
            radReset.CheckedChanged += radReset_CheckedChanged;
            // 
            // storageTable
            // 
            storageTable.ColumnCount = 2;
            storageTable.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            storageTable.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            storageTable.Location = new Point(599, 116);
            storageTable.Name = "storageTable";
            storageTable.RowCount = 2;
            storageTable.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            storageTable.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            storageTable.Size = new Size(189, 136);
            storageTable.TabIndex = 5;
            // 
            // chart1
            // 
            chartArea1.Name = "ChartArea1";
            chart1.ChartAreas.Add(chartArea1);
            legend1.Name = "Legend1";
            chart1.Legends.Add(legend1);
            chart1.Location = new Point(293, 281);
            chart1.Name = "chart1";
            series1.ChartArea = "ChartArea1";
            series1.Legend = "Legend1";
            series1.Name = "Series1";
            chart1.Series.Add(series1);
            chart1.Size = new Size(300, 138);
            chart1.TabIndex = 6;
            chart1.Text = "chart1";
            // 
            // estimatedTime
            // 
            estimatedTime.AutoSize = true;
            estimatedTime.Location = new Point(188, 399);
            estimatedTime.Name = "estimatedTime";
            estimatedTime.Size = new Size(25, 20);
            estimatedTime.TabIndex = 7;
            estimatedTime.Text = "10";
            // 
            // productionTimer
            // 
            productionTimer.Interval = 1000;
            productionTimer.Tick += productionTimer_Tick;
            // 
            // count
            // 
            count.AutoSize = true;
            count.Location = new Point(699, 285);
            count.Name = "count";
            count.Size = new Size(25, 20);
            count.TabIndex = 7;
            count.Text = "10";
            // 
            // RollingMillWindow
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(255, 128, 0);
            ClientSize = new Size(800, 464);
            Controls.Add(count);
            Controls.Add(estimatedTime);
            Controls.Add(chart1);
            Controls.Add(storageTable);
            Controls.Add(radReset);
            Controls.Add(radStop);
            Controls.Add(radStart);
            Controls.Add(thickTrack);
            Controls.Add(pressureBar);
            Controls.Add(speedBar);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label7);
            Controls.Add(label2);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(label1);
            Controls.Add(hidroPressBar);
            Controls.Add(outThicknessBar);
            Controls.Add(inThicknessBar);
            Controls.Add(speedBar1);
            Controls.Add(pictureBox1);
            Name = "RollingMillWindow";
            Text = "RollingMill";
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ((System.ComponentModel.ISupportInitialize)speedBar).EndInit();
            ((System.ComponentModel.ISupportInitialize)pressureBar).EndInit();
            ((System.ComponentModel.ISupportInitialize)thickTrack).EndInit();
            ((System.ComponentModel.ISupportInitialize)chart1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private PictureBox pictureBox1;
        private ProgressBar speedBar1;
        private ProgressBar inThicknessBar;
        private ProgressBar outThicknessBar;
        private ProgressBar hidroPressBar;
        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;   
        private TrackBar speedBar;
        private TrackBar pressureBar;

        private Label label5;
        private Label label6;
        private TrackBar thickTrack;
        private Label label7;
        private RadioButton radStart;
        private RadioButton radStop;
        private RadioButton radReset;
        private TableLayoutPanel storageTable;
        private System.Windows.Forms.DataVisualization.Charting.Chart chart1;
        private Label estimatedTime;
        private System.Windows.Forms.Timer productionTimer;
        private Label count;
    }
}