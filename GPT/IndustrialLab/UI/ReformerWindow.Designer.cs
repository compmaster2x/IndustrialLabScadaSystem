namespace PolygonTraining2.IndustrialLab.UI
{
    partial class ReformerWindow
    {
        /// <summary> 
        /// Обязательная переменная конструктора.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary> 
        /// Освободить все используемые ресурсы.
        /// </summary>
        /// <param name="disposing">истинно, если управляемый ресурс должен быть удален; иначе ложно.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Код, автоматически созданный конструктором компонентов

        /// <summary> 
        /// Требуемый метод для поддержки конструктора — не изменяйте 
        /// содержимое этого метода с помощью редактора кода.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea2 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Legend legend2 = new System.Windows.Forms.DataVisualization.Charting.Legend();
            System.Windows.Forms.DataVisualization.Charting.Series series2 = new System.Windows.Forms.DataVisualization.Charting.Series();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ReformerWindow));
            pictureBoxReformer = new PictureBox();
            panel1 = new Panel();
            label3 = new Label();
            label2 = new Label();
            label1 = new Label();
            btnStop = new Button();
            btnStart = new Button();
            label4 = new Label();
            p1 = new Panel();
            p2 = new Panel();
            p3 = new Panel();
            p4 = new Panel();
            p5 = new Panel();
            l1 = new Label();
            l2 = new Label();
            l3 = new Label();
            l4 = new Label();
            l5 = new Label();
            panel2 = new Panel();
            label5 = new Label();
            release = new Button();
            btnEmergencyStop = new Button();
            air = new Button();
            takeOff = new Button();
            feed = new Button();
            clamp = new Button();
            panel3 = new Panel();
            changeTime = new NumericUpDown();
            numericUpDown2 = new NumericUpDown();
            blowTime = new NumericUpDown();
            label9 = new Label();
            label8 = new Label();
            label7 = new Label();
            label6 = new Label();
            richTextBox1 = new RichTextBox();
            button5 = new Button();
            button6 = new Button();
            button7 = new Button();
            productionChart = new System.Windows.Forms.DataVisualization.Charting.Chart();
            pictureBox1 = new PictureBox();
            airPressureBar = new ProgressBar();
            label10 = new Label();
            label11 = new Label();
            workTimer = new System.Windows.Forms.Timer(components);
            label12 = new Label();
            ((System.ComponentModel.ISupportInitialize)pictureBoxReformer).BeginInit();
            panel1.SuspendLayout();
            panel2.SuspendLayout();
            panel3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)changeTime).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numericUpDown2).BeginInit();
            ((System.ComponentModel.ISupportInitialize)blowTime).BeginInit();
            ((System.ComponentModel.ISupportInitialize)productionChart).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // pictureBoxReformer
            // 
            pictureBoxReformer.Image = Properties.Resources.ref_machine;
            pictureBoxReformer.Location = new Point(3, 3);
            pictureBoxReformer.Name = "pictureBoxReformer";
            pictureBoxReformer.Size = new Size(268, 336);
            pictureBoxReformer.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBoxReformer.TabIndex = 0;
            pictureBoxReformer.TabStop = false;
            // 
            // panel1
            // 
            panel1.BackColor = Color.Yellow;
            panel1.Controls.Add(label3);
            panel1.Controls.Add(label2);
            panel1.Controls.Add(label1);
            panel1.Controls.Add(btnStop);
            panel1.Controls.Add(btnStart);
            panel1.Location = new Point(277, 3);
            panel1.Name = "panel1";
            panel1.Size = new Size(294, 136);
            panel1.TabIndex = 1;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(191, 96);
            label3.Name = "label3";
            label3.Size = new Size(50, 20);
            label3.TabIndex = 1;
            label3.Text = "label1";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(191, 38);
            label2.Name = "label2";
            label2.Size = new Size(50, 20);
            label2.TabIndex = 1;
            label2.Text = "label1";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(104, 0);
            label1.Name = "label1";
            label1.Size = new Size(109, 20);
            label1.TabIndex = 1;
            label1.Text = "Machine Status";
            // 
            // btnStop
            // 
            btnStop.BackColor = Color.FromArgb(128, 128, 255);
            btnStop.Location = new Point(13, 79);
            btnStop.Name = "btnStop";
            btnStop.Size = new Size(85, 54);
            btnStop.TabIndex = 0;
            btnStop.Text = "stop";
            btnStop.UseVisualStyleBackColor = false;
            btnStop.Click += btnStop_Click;
            // 
            // btnStart
            // 
            btnStart.BackColor = Color.FromArgb(255, 128, 0);
            btnStart.Location = new Point(13, 24);
            btnStart.Name = "btnStart";
            btnStart.Size = new Size(85, 49);
            btnStart.TabIndex = 0;
            btnStart.Text = "start";
            btnStart.UseVisualStyleBackColor = false;
            btnStart.Click += btnStart_Click;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.BackColor = Color.DarkSeaGreen;
            label4.Location = new Point(640, 3);
            label4.Name = "label4";
            label4.Size = new Size(87, 20);
            label4.TabIndex = 2;
            label4.Text = "RefMachine";
            // 
            // p1
            // 
            p1.BackColor = Color.Blue;
            p1.Location = new Point(290, 155);
            p1.Name = "p1";
            p1.Size = new Size(56, 23);
            p1.TabIndex = 3;
            // 
            // p2
            // 
            p2.BackColor = Color.Blue;
            p2.Location = new Point(352, 155);
            p2.Name = "p2";
            p2.Size = new Size(56, 23);
            p2.TabIndex = 3;
            // 
            // p3
            // 
            p3.BackColor = Color.Blue;
            p3.Location = new Point(414, 155);
            p3.Name = "p3";
            p3.Size = new Size(56, 23);
            p3.TabIndex = 3;
            // 
            // p4
            // 
            p4.BackColor = Color.Blue;
            p4.Location = new Point(476, 155);
            p4.Name = "p4";
            p4.Size = new Size(56, 23);
            p4.TabIndex = 3;
            // 
            // p5
            // 
            p5.BackColor = Color.Blue;
            p5.Location = new Point(538, 155);
            p5.Name = "p5";
            p5.Size = new Size(56, 23);
            p5.TabIndex = 3;
            // 
            // l1
            // 
            l1.AutoSize = true;
            l1.Location = new Point(290, 192);
            l1.Name = "l1";
            l1.Size = new Size(17, 20);
            l1.TabIndex = 1;
            l1.Text = "1";
            // 
            // l2
            // 
            l2.AutoSize = true;
            l2.Location = new Point(358, 192);
            l2.Name = "l2";
            l2.Size = new Size(17, 20);
            l2.TabIndex = 1;
            l2.Text = "2";
            // 
            // l3
            // 
            l3.AutoSize = true;
            l3.Location = new Point(414, 192);
            l3.Name = "l3";
            l3.Size = new Size(17, 20);
            l3.TabIndex = 1;
            l3.Text = "3";
            // 
            // l4
            // 
            l4.AutoSize = true;
            l4.Location = new Point(476, 192);
            l4.Name = "l4";
            l4.Size = new Size(17, 20);
            l4.TabIndex = 1;
            l4.Text = "4";
            // 
            // l5
            // 
            l5.AutoSize = true;
            l5.Location = new Point(544, 192);
            l5.Name = "l5";
            l5.Size = new Size(17, 20);
            l5.TabIndex = 1;
            l5.Text = "5";
            // 
            // panel2
            // 
            panel2.BackColor = Color.Black;
            panel2.Controls.Add(label5);
            panel2.Controls.Add(release);
            panel2.Controls.Add(btnEmergencyStop);
            panel2.Controls.Add(air);
            panel2.Controls.Add(takeOff);
            panel2.Controls.Add(feed);
            panel2.Controls.Add(clamp);
            panel2.Location = new Point(290, 215);
            panel2.Name = "panel2";
            panel2.Size = new Size(304, 124);
            panel2.TabIndex = 4;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.ForeColor = SystemColors.ActiveCaption;
            label5.Location = new Point(108, 14);
            label5.Name = "label5";
            label5.Size = new Size(58, 20);
            label5.TabIndex = 1;
            label5.Text = "Control";
            // 
            // release
            // 
            release.BackColor = Color.FromArgb(128, 128, 255);
            release.Location = new Point(186, 37);
            release.Name = "release";
            release.Size = new Size(42, 39);
            release.TabIndex = 0;
            release.Text = "release";
            release.UseVisualStyleBackColor = false;
            // 
            // btnEmergencyStop
            // 
            btnEmergencyStop.BackColor = Color.Red;
            btnEmergencyStop.Location = new Point(13, 82);
            btnEmergencyStop.Name = "btnEmergencyStop";
            btnEmergencyStop.Size = new Size(268, 39);
            btnEmergencyStop.TabIndex = 0;
            btnEmergencyStop.Text = "stop emergency";
            btnEmergencyStop.UseVisualStyleBackColor = false;
            // 
            // air
            // 
            air.BackColor = Color.FromArgb(128, 128, 255);
            air.Location = new Point(121, 37);
            air.Name = "air";
            air.Size = new Size(45, 39);
            air.TabIndex = 0;
            air.Text = "air";
            air.UseVisualStyleBackColor = false;
            // 
            // takeOff
            // 
            takeOff.BackColor = Color.FromArgb(128, 128, 255);
            takeOff.Location = new Point(241, 37);
            takeOff.Name = "takeOff";
            takeOff.Size = new Size(40, 39);
            takeOff.TabIndex = 0;
            takeOff.Text = "to";
            takeOff.UseVisualStyleBackColor = false;
            // 
            // feed
            // 
            feed.BackColor = Color.FromArgb(128, 128, 255);
            feed.Location = new Point(13, 37);
            feed.Name = "feed";
            feed.Size = new Size(40, 39);
            feed.TabIndex = 0;
            feed.Text = "f";
            feed.UseVisualStyleBackColor = false;
            // 
            // clamp
            // 
            clamp.BackColor = Color.FromArgb(128, 128, 255);
            clamp.Location = new Point(62, 37);
            clamp.Name = "clamp";
            clamp.Size = new Size(40, 39);
            clamp.TabIndex = 0;
            clamp.Text = "clamp";
            clamp.UseVisualStyleBackColor = false;
            // 
            // panel3
            // 
            panel3.BackColor = Color.Orange;
            panel3.Controls.Add(changeTime);
            panel3.Controls.Add(numericUpDown2);
            panel3.Controls.Add(blowTime);
            panel3.Controls.Add(label9);
            panel3.Controls.Add(label8);
            panel3.Controls.Add(label7);
            panel3.Controls.Add(label6);
            panel3.Location = new Point(3, 345);
            panel3.Name = "panel3";
            panel3.Size = new Size(268, 177);
            panel3.TabIndex = 5;
            // 
            // changeTime
            // 
            changeTime.Location = new Point(145, 124);
            changeTime.Name = "changeTime";
            changeTime.Size = new Size(120, 27);
            changeTime.TabIndex = 6;
            // 
            // numericUpDown2
            // 
            numericUpDown2.Location = new Point(145, 83);
            numericUpDown2.Name = "numericUpDown2";
            numericUpDown2.Size = new Size(120, 27);
            numericUpDown2.TabIndex = 6;
            // 
            // blowTime
            // 
            blowTime.Location = new Point(145, 41);
            blowTime.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            blowTime.Name = "blowTime";
            blowTime.Size = new Size(120, 27);
            blowTime.TabIndex = 6;
            blowTime.Value = new decimal(new int[] { 2, 0, 0, 0 });
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Location = new Point(3, 131);
            label9.Name = "label9";
            label9.Size = new Size(109, 20);
            label9.TabIndex = 1;
            label9.Text = "cooldown time";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(3, 85);
            label8.Name = "label8";
            label8.Size = new Size(64, 20);
            label8.TabIndex = 1;
            label8.Text = "pressure";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(3, 43);
            label7.Name = "label7";
            label7.Size = new Size(97, 20);
            label7.TabIndex = 1;
            label7.Text = "blowing time";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.BackColor = Color.Fuchsia;
            label6.Location = new Point(3, 11);
            label6.Name = "label6";
            label6.Size = new Size(131, 20);
            label6.TabIndex = 2;
            label6.Text = "ProcessParameters";
            // 
            // richTextBox1
            // 
            richTextBox1.Location = new Point(3, 528);
            richTextBox1.Name = "richTextBox1";
            richTextBox1.Size = new Size(591, 83);
            richTextBox1.TabIndex = 6;
            richTextBox1.Text = "";
            // 
            // button5
            // 
            button5.BackColor = Color.FromArgb(128, 128, 255);
            button5.Location = new Point(678, 538);
            button5.Name = "button5";
            button5.Size = new Size(72, 70);
            button5.TabIndex = 0;
            button5.Text = "MA";
            button5.UseVisualStyleBackColor = false;
            button5.Click += button5_Click;
            // 
            // button6
            // 
            button6.BackColor = Color.FromArgb(128, 128, 255);
            button6.Location = new Point(600, 538);
            button6.Name = "button6";
            button6.Size = new Size(72, 70);
            button6.TabIndex = 0;
            button6.Text = "setings";
            button6.UseVisualStyleBackColor = false;
            // 
            // button7
            // 
            button7.BackColor = Color.FromArgb(128, 128, 255);
            button7.Location = new Point(756, 538);
            button7.Name = "button7";
            button7.Size = new Size(72, 70);
            button7.TabIndex = 0;
            button7.Text = "!";
            button7.UseVisualStyleBackColor = false;
            // 
            // productionChart
            // 
            chartArea2.Name = "ChartArea1";
            productionChart.ChartAreas.Add(chartArea2);
            legend2.Name = "Legend1";
            productionChart.Legends.Add(legend2);
            productionChart.Location = new Point(277, 356);
            productionChart.Name = "productionChart";
            series2.ChartArea = "ChartArea1";
            series2.Legend = "Legend1";
            series2.Name = "Series1";
            productionChart.Series.Add(series2);
            productionChart.Size = new Size(300, 166);
            productionChart.TabIndex = 7;
            productionChart.Text = "chart1";
            productionChart.Click += chart1_Click;
            // 
            // pictureBox1
            // 
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new Point(640, 41);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(125, 93);
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox1.TabIndex = 0;
            pictureBox1.TabStop = false;
            // 
            // airPressureBar
            // 
            airPressureBar.Location = new Point(627, 189);
            airPressureBar.Name = "airPressureBar";
            airPressureBar.Size = new Size(201, 23);
            airPressureBar.TabIndex = 8;
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.BackColor = Color.DeepSkyBlue;
            label10.Location = new Point(653, 158);
            label10.Name = "label10";
            label10.Size = new Size(84, 20);
            label10.TabIndex = 2;
            label10.Text = "air Pressure";
            // 
            // label11
            // 
            label11.AutoSize = true;
            label11.BackColor = SystemColors.GradientInactiveCaption;
            label11.Location = new Point(766, 158);
            label11.Name = "label11";
            label11.Size = new Size(17, 20);
            label11.TabIndex = 2;
            label11.Text = "0";
            // 
            // workTimer
            // 
            workTimer.Interval = 1000;
            // 
            // label12
            // 
            label12.AutoSize = true;
            label12.BackColor = Color.FromArgb(255, 128, 0);
            label12.ForeColor = SystemColors.ActiveCaption;
            label12.Location = new Point(692, 252);
            label12.Name = "label12";
            label12.Size = new Size(41, 20);
            label12.TabIndex = 1;
            label12.Text = "Auto";
            // 
            // ReformerWindow
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Lime;
            ClientSize = new Size(839, 617);
            Controls.Add(label12);
            Controls.Add(airPressureBar);
            Controls.Add(productionChart);
            Controls.Add(richTextBox1);
            Controls.Add(panel3);
            Controls.Add(panel2);
            Controls.Add(button6);
            Controls.Add(button7);
            Controls.Add(button5);
            Controls.Add(l5);
            Controls.Add(l4);
            Controls.Add(l3);
            Controls.Add(l2);
            Controls.Add(l1);
            Controls.Add(p5);
            Controls.Add(p4);
            Controls.Add(p3);
            Controls.Add(p2);
            Controls.Add(p1);
            Controls.Add(label11);
            Controls.Add(label10);
            Controls.Add(label4);
            Controls.Add(panel1);
            Controls.Add(pictureBox1);
            Controls.Add(pictureBoxReformer);
            Name = "ReformerWindow";
            ((System.ComponentModel.ISupportInitialize)pictureBoxReformer).EndInit();
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            panel3.ResumeLayout(false);
            panel3.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)changeTime).EndInit();
            ((System.ComponentModel.ISupportInitialize)numericUpDown2).EndInit();
            ((System.ComponentModel.ISupportInitialize)blowTime).EndInit();
            ((System.ComponentModel.ISupportInitialize)productionChart).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private PictureBox pictureBoxReformer;
        private Panel panel1;
        private Label label2;
        private Label label1;
        private Button btnStop;
        private Button btnStart;
        private Label label4;
        private Panel p1;
        private Panel p2;
        private Panel p3;
        private Panel p4;
        private Panel p5;
        private Label l1;
        private Label l2;
        private Label l3;
        private Label l4;
        private Label l5;
        private Panel panel2;
        private Label label5;
        private Button release;
        private Button btnEmergencyStop;
        private Button air;
        private Button clamp;
        private Panel panel3;
        private NumericUpDown changeTime;
        private NumericUpDown numericUpDown2;
        private NumericUpDown blowTime;
        private Label label9;
        private Label label8;
        private Label label7;
        private Label label6;
        private RichTextBox richTextBox1;
        private Button button5;
        private Button button6;
        private Button button7;
        private System.Windows.Forms.DataVisualization.Charting.Chart productionChart;
        private PictureBox pictureBox1;
        private ProgressBar airPressureBar;
        private Label label10;
        private Label label11;
        private Label label3;
        private System.Windows.Forms.Timer workTimer;
        private Label label12;
        private Button takeOff;
        private Button feed;
    }
}
