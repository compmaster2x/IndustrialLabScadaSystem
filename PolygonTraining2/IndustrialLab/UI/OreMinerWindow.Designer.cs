namespace PolygonTraining2.IndustrialLab.UI
{
    partial class OreMinerWindow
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
            chkCoal = new CheckBox();
            chkIron = new CheckBox();
            chkCopper = new CheckBox();
            checkBox4 = new CheckBox();
            checkBox5 = new CheckBox();
            button1 = new Button();
            button2 = new Button();
            lblCoal = new Label();
            lblIron = new Label();
            lblCopper = new Label();
            label4 = new Label();
            label5 = new Label();
            coalProgress = new ProgressBar();
            ironProgress = new ProgressBar();
            copperProgress = new ProgressBar();
            progressBar4 = new ProgressBar();
            progressBar5 = new ProgressBar();
            CoalTimer = new System.Windows.Forms.Timer(components);
            ironTimer = new System.Windows.Forms.Timer(components);
            copperTimer = new System.Windows.Forms.Timer(components);
            timer4 = new System.Windows.Forms.Timer(components);
            timer5 = new System.Windows.Forms.Timer(components);
            lblFuelDisplay = new Label();
            lblRunLed = new Label();
            coalSpeed = new TrackBar();
            ironSpeed = new TrackBar();
            copperSpeed = new TrackBar();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            butRefuel = new Button();
            Transport = new Button();
            ((System.ComponentModel.ISupportInitialize)coalSpeed).BeginInit();
            ((System.ComponentModel.ISupportInitialize)ironSpeed).BeginInit();
            ((System.ComponentModel.ISupportInitialize)copperSpeed).BeginInit();
            SuspendLayout();
            // 
            // chkCoal
            // 
            chkCoal.AutoSize = true;
            chkCoal.Location = new Point(12, 24);
            chkCoal.Name = "chkCoal";
            chkCoal.Size = new Size(56, 24);
            chkCoal.TabIndex = 0;
            chkCoal.Text = "coal";
            chkCoal.UseVisualStyleBackColor = true;
            // 
            // chkIron
            // 
            chkIron.AutoSize = true;
            chkIron.Location = new Point(15, 94);
            chkIron.Name = "chkIron";
            chkIron.Size = new Size(54, 24);
            chkIron.TabIndex = 0;
            chkIron.Text = "iron";
            chkIron.UseVisualStyleBackColor = true;
            // 
            // chkCopper
            // 
            chkCopper.AutoSize = true;
            chkCopper.Location = new Point(12, 153);
            chkCopper.Name = "chkCopper";
            chkCopper.Size = new Size(75, 24);
            chkCopper.TabIndex = 0;
            chkCopper.Text = "copper";
            chkCopper.UseVisualStyleBackColor = true;
            // 
            // checkBox4
            // 
            checkBox4.AutoSize = true;
            checkBox4.Location = new Point(12, 183);
            checkBox4.Name = "checkBox4";
            checkBox4.Size = new Size(57, 24);
            checkBox4.TabIndex = 0;
            checkBox4.Text = "lead";
            checkBox4.UseVisualStyleBackColor = true;
            // 
            // checkBox5
            // 
            checkBox5.AutoSize = true;
            checkBox5.Location = new Point(12, 213);
            checkBox5.Name = "checkBox5";
            checkBox5.Size = new Size(45, 24);
            checkBox5.TabIndex = 0;
            checkBox5.Text = "tin";
            checkBox5.UseVisualStyleBackColor = true;
            // 
            // button1
            // 
            button1.Location = new Point(698, 12);
            button1.Name = "button1";
            button1.Size = new Size(75, 36);
            button1.TabIndex = 1;
            button1.Text = "start";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // button2
            // 
            button2.Location = new Point(698, 55);
            button2.Name = "button2";
            button2.Size = new Size(75, 39);
            button2.TabIndex = 1;
            button2.Text = "stop";
            button2.UseVisualStyleBackColor = true;
            button2.Click += button2_Click;
            // 
            // lblCoal
            // 
            lblCoal.AutoSize = true;
            lblCoal.Location = new Point(364, 28);
            lblCoal.Name = "lblCoal";
            lblCoal.Size = new Size(50, 20);
            lblCoal.TabIndex = 2;
            lblCoal.Text = "label1";
            // 
            // lblIron
            // 
            lblIron.AutoSize = true;
            lblIron.Location = new Point(364, 95);
            lblIron.Name = "lblIron";
            lblIron.Size = new Size(50, 20);
            lblIron.TabIndex = 2;
            lblIron.Text = "label1";
            // 
            // lblCopper
            // 
            lblCopper.AutoSize = true;
            lblCopper.Location = new Point(364, 157);
            lblCopper.Name = "lblCopper";
            lblCopper.Size = new Size(50, 20);
            lblCopper.TabIndex = 2;
            lblCopper.Text = "label1";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(364, 183);
            label4.Name = "label4";
            label4.Size = new Size(50, 20);
            label4.TabIndex = 2;
            label4.Text = "label1";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(364, 217);
            label5.Name = "label5";
            label5.Size = new Size(50, 20);
            label5.TabIndex = 2;
            label5.Text = "label1";
            // 
            // coalProgress
            // 
            coalProgress.Location = new Point(108, 24);
            coalProgress.Name = "coalProgress";
            coalProgress.Size = new Size(237, 23);
            coalProgress.TabIndex = 3;
            // 
            // ironProgress
            // 
            ironProgress.Location = new Point(108, 92);
            ironProgress.Name = "ironProgress";
            ironProgress.Size = new Size(237, 23);
            ironProgress.TabIndex = 3;
            // 
            // copperProgress
            // 
            copperProgress.Location = new Point(108, 151);
            copperProgress.Name = "copperProgress";
            copperProgress.Size = new Size(237, 23);
            copperProgress.TabIndex = 3;
            // 
            // progressBar4
            // 
            progressBar4.Location = new Point(108, 184);
            progressBar4.Name = "progressBar4";
            progressBar4.Size = new Size(237, 23);
            progressBar4.TabIndex = 3;
            // 
            // progressBar5
            // 
            progressBar5.Location = new Point(108, 213);
            progressBar5.Name = "progressBar5";
            progressBar5.Size = new Size(237, 23);
            progressBar5.TabIndex = 3;
            // 
            // CoalTimer
            // 
            CoalTimer.Tick += CoalTimer_Tick;
            // 
            // ironTimer
            // 
            ironTimer.Tick += IronTimer_Tick;
            // 
            // copperTimer
            // 
            copperTimer.Tick += CopperTimer_Tick;
            // 
            // lblFuelDisplay
            // 
            lblFuelDisplay.AutoSize = true;
            lblFuelDisplay.BackColor = Color.Black;
            lblFuelDisplay.Font = new Font("Microsoft YaHei UI", 27.75F, FontStyle.Bold, GraphicsUnit.Point, 204);
            lblFuelDisplay.ForeColor = Color.Lime;
            lblFuelDisplay.Location = new Point(648, 124);
            lblFuelDisplay.Name = "lblFuelDisplay";
            lblFuelDisplay.Size = new Size(148, 50);
            lblFuelDisplay.TabIndex = 4;
            lblFuelDisplay.Text = "1000.0";
            // 
            // lblRunLed
            // 
            lblRunLed.AutoSize = true;
            lblRunLed.Location = new Point(626, 20);
            lblRunLed.Name = "lblRunLed";
            lblRunLed.Size = new Size(18, 20);
            lblRunLed.TabIndex = 5;
            lblRunLed.Text = "●";
            // 
            // coalSpeed
            // 
            coalSpeed.Location = new Point(451, 28);
            coalSpeed.Maximum = 4;
            coalSpeed.Minimum = 1;
            coalSpeed.Name = "coalSpeed";
            coalSpeed.Size = new Size(104, 45);
            coalSpeed.TabIndex = 6;
            coalSpeed.Value = 1;
            // 
            // ironSpeed
            // 
            ironSpeed.Location = new Point(451, 92);
            ironSpeed.Maximum = 4;
            ironSpeed.Minimum = 1;
            ironSpeed.Name = "ironSpeed";
            ironSpeed.Size = new Size(104, 45);
            ironSpeed.TabIndex = 6;
            ironSpeed.Value = 1;
            // 
            // copperSpeed
            // 
            copperSpeed.Location = new Point(451, 162);
            copperSpeed.Maximum = 4;
            copperSpeed.Minimum = 1;
            copperSpeed.Name = "copperSpeed";
            copperSpeed.Size = new Size(104, 45);
            copperSpeed.TabIndex = 6;
            copperSpeed.Value = 1;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(561, 28);
            label1.Name = "label1";
            label1.Size = new Size(50, 20);
            label1.TabIndex = 7;
            label1.Text = "label1";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(561, 92);
            label2.Name = "label2";
            label2.Size = new Size(50, 20);
            label2.TabIndex = 7;
            label2.Text = "label1";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(561, 162);
            label3.Name = "label3";
            label3.Size = new Size(50, 20);
            label3.TabIndex = 7;
            label3.Text = "label1";
            // 
            // butRefuel
            // 
            butRefuel.Location = new Point(686, 184);
            butRefuel.Name = "butRefuel";
            butRefuel.Size = new Size(102, 52);
            butRefuel.TabIndex = 8;
            butRefuel.Text = "refuel";
            butRefuel.UseVisualStyleBackColor = true;
            // 
            // Transport
            // 
            Transport.Location = new Point(686, 242);
            Transport.Name = "Transport";
            Transport.Size = new Size(102, 41);
            Transport.TabIndex = 9;
            Transport.Text = "transfer";
            Transport.UseVisualStyleBackColor = true;
            Transport.Click += Transport_Click;
            // 
            // OreMinerWindow
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(192, 0, 0);
            ClientSize = new Size(800, 450);
            Controls.Add(Transport);
            Controls.Add(butRefuel);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(copperSpeed);
            Controls.Add(ironSpeed);
            Controls.Add(coalSpeed);
            Controls.Add(lblRunLed);
            Controls.Add(lblFuelDisplay);
            Controls.Add(progressBar5);
            Controls.Add(progressBar4);
            Controls.Add(copperProgress);
            Controls.Add(ironProgress);
            Controls.Add(coalProgress);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(lblCopper);
            Controls.Add(lblIron);
            Controls.Add(lblCoal);
            Controls.Add(button2);
            Controls.Add(button1);
            Controls.Add(checkBox5);
            Controls.Add(checkBox4);
            Controls.Add(chkCopper);
            Controls.Add(chkIron);
            Controls.Add(chkCoal);
            Name = "OreMinerWindow";
            Text = "OreMinerWindow";
            Load += OreMinerWindow_Load;
            ((System.ComponentModel.ISupportInitialize)coalSpeed).EndInit();
            ((System.ComponentModel.ISupportInitialize)ironSpeed).EndInit();
            ((System.ComponentModel.ISupportInitialize)copperSpeed).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private CheckBox chkCoal;
        private CheckBox chkIron;
        private CheckBox chkCopper;
        private CheckBox checkBox4;
        private CheckBox checkBox5;
        private Button button1;
        private Button button2;
        private Label lblCoal;
        private Label lblIron;
        private Label lblCopper;
        private Label label4;
        private Label label5;
        private ProgressBar coalProgress;
        private ProgressBar ironProgress;
        private ProgressBar copperProgress;
        private ProgressBar progressBar4;
        private ProgressBar progressBar5;
        private System.Windows.Forms.Timer CoalTimer;
        private System.Windows.Forms.Timer ironTimer;
        private System.Windows.Forms.Timer copperTimer;
        private System.Windows.Forms.Timer timer4;
        private System.Windows.Forms.Timer timer5;
        private Label lblFuelDisplay;
        private Label lblRunLed;
        private TrackBar coalSpeed;
        private TrackBar ironSpeed;
        private TrackBar copperSpeed;
        private Label label1;
        private Label label2;
        private Label label3;
        private Button butRefuel;
        private Button Transport;
    }
}