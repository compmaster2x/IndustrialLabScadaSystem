namespace PolygonTraining2.IndustrialLab.UI
{
    partial class FurnaceWindow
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
            lblName = new Label();
            lblStatus = new Label();
            lblTemperature = new Label();
            lblFuel = new Label();
            btnStart = new Button();
            btnStop = new Button();
            trkTargetTemperature = new TrackBar();
            lblTargetTemperature = new Label();
            timerTemperature = new System.Windows.Forms.Timer(components);
            ((System.ComponentModel.ISupportInitialize)trkTargetTemperature).BeginInit();
            SuspendLayout();
            // 
            // lblName
            // 
            lblName.AutoSize = true;
            lblName.Location = new Point(140, 19);
            lblName.Name = "lblName";
            lblName.Size = new Size(50, 20);
            lblName.TabIndex = 0;
            lblName.Text = "label1";
            // 
            // lblStatus
            // 
            lblStatus.AutoSize = true;
            lblStatus.Location = new Point(140, 70);
            lblStatus.Name = "lblStatus";
            lblStatus.Size = new Size(50, 20);
            lblStatus.TabIndex = 0;
            lblStatus.Text = "label1";
            // 
            // lblTemperature
            // 
            lblTemperature.AutoSize = true;
            lblTemperature.Location = new Point(84, 121);
            lblTemperature.Name = "lblTemperature";
            lblTemperature.Size = new Size(50, 20);
            lblTemperature.TabIndex = 0;
            lblTemperature.Text = "label1";
            // 
            // lblFuel
            // 
            lblFuel.AutoSize = true;
            lblFuel.Location = new Point(84, 210);
            lblFuel.Name = "lblFuel";
            lblFuel.Size = new Size(50, 20);
            lblFuel.TabIndex = 0;
            lblFuel.Text = "label1";
            // 
            // btnStart
            // 
            btnStart.Location = new Point(168, 210);
            btnStart.Name = "btnStart";
            btnStart.Size = new Size(92, 40);
            btnStart.TabIndex = 1;
            btnStart.Text = "start";
            btnStart.UseVisualStyleBackColor = true;
            btnStart.Click += btnStart_Click;
            // 
            // btnStop
            // 
            btnStop.Location = new Point(280, 208);
            btnStop.Name = "btnStop";
            btnStop.Size = new Size(92, 42);
            btnStop.TabIndex = 1;
            btnStop.Text = "stop";
            btnStop.UseVisualStyleBackColor = true;
            btnStop.Click += btnStop_Click;
            // 
            // trkTargetTemperature
            // 
            trkTargetTemperature.LargeChange = 50;
            trkTargetTemperature.Location = new Point(168, 121);
            trkTargetTemperature.Maximum = 1000;
            trkTargetTemperature.Minimum = 200;
            trkTargetTemperature.Name = "trkTargetTemperature";
            trkTargetTemperature.Size = new Size(104, 45);
            trkTargetTemperature.SmallChange = 10;
            trkTargetTemperature.TabIndex = 2;
            trkTargetTemperature.TickFrequency = 100;
            trkTargetTemperature.Value = 800;
            trkTargetTemperature.Scroll += trkTargetTemperature_Scroll;
            // 
            // lblTargetTemperature
            // 
            lblTargetTemperature.AutoSize = true;
            lblTargetTemperature.Location = new Point(297, 121);
            lblTargetTemperature.Name = "lblTargetTemperature";
            lblTargetTemperature.Size = new Size(52, 20);
            lblTargetTemperature.TabIndex = 3;
            lblTargetTemperature.Text = "800 °C";
            // 
            // timerTemperature
            // 
            timerTemperature.Interval = 1000;
            timerTemperature.Tick += timerTemperature_Tick;
            // 
            // FurnaceWindow
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(403, 287);
            Controls.Add(lblTargetTemperature);
            Controls.Add(trkTargetTemperature);
            Controls.Add(btnStop);
            Controls.Add(btnStart);
            Controls.Add(lblFuel);
            Controls.Add(lblTemperature);
            Controls.Add(lblStatus);
            Controls.Add(lblName);
            Name = "FurnaceWindow";
            Text = "FurnaceWindow";
            Load += FurnaceWindow_Load;
            ((System.ComponentModel.ISupportInitialize)trkTargetTemperature).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblName;
        private Label lblStatus;
        private Label lblTemperature;
        private Label lblFuel;
        private Button btnStart;
        private Button btnStop;
        private TrackBar trkTargetTemperature;
        private Label lblTargetTemperature;
        private System.Windows.Forms.Timer timerTemperature;
    }
}