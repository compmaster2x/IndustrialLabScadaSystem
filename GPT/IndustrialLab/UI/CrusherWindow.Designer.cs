namespace PolygonTraining2.IndustrialLab.UI
{
    partial class CrusherWindow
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
            lblRawOre = new Label();
            lblProcessedOre = new Label();
            lblSpeed = new Label();
            progressBar1 = new ProgressBar();
            btnStart = new Button();
            btnStop = new Button();
            cmbOreType = new ComboBox();
            btnTransport = new Button();
            pnlFuelLeds = new Panel();
            lblFuel = new Label();
            processingTimer2 = new System.Windows.Forms.Timer(components);
            trackSpeed = new TrackBar();
            ((System.ComponentModel.ISupportInitialize)trackSpeed).BeginInit();
            SuspendLayout();
            // 
            // lblName
            // 
            lblName.AutoSize = true;
            lblName.Location = new Point(199, 24);
            lblName.Name = "lblName";
            lblName.Size = new Size(50, 20);
            lblName.TabIndex = 0;
            lblName.Text = "label1";
            // 
            // lblStatus
            // 
            lblStatus.AutoSize = true;
            lblStatus.Location = new Point(199, 65);
            lblStatus.Name = "lblStatus";
            lblStatus.Size = new Size(50, 20);
            lblStatus.TabIndex = 0;
            lblStatus.Text = "label1";
            // 
            // lblRawOre
            // 
            lblRawOre.AutoSize = true;
            lblRawOre.Location = new Point(33, 91);
            lblRawOre.Name = "lblRawOre";
            lblRawOre.Size = new Size(50, 20);
            lblRawOre.TabIndex = 1;
            lblRawOre.Text = "label3";
            // 
            // lblProcessedOre
            // 
            lblProcessedOre.AutoSize = true;
            lblProcessedOre.Location = new Point(33, 160);
            lblProcessedOre.Name = "lblProcessedOre";
            lblProcessedOre.Size = new Size(50, 20);
            lblProcessedOre.TabIndex = 1;
            lblProcessedOre.Text = "label3";
            // 
            // lblSpeed
            // 
            lblSpeed.AutoSize = true;
            lblSpeed.Location = new Point(199, 117);
            lblSpeed.Name = "lblSpeed";
            lblSpeed.Size = new Size(50, 20);
            lblSpeed.TabIndex = 1;
            lblSpeed.Text = "label3";
            // 
            // progressBar1
            // 
            progressBar1.Location = new Point(33, 223);
            progressBar1.Name = "progressBar1";
            progressBar1.Size = new Size(392, 35);
            progressBar1.TabIndex = 2;
            // 
            // btnStart
            // 
            btnStart.Location = new Point(33, 310);
            btnStart.Name = "btnStart";
            btnStart.Size = new Size(101, 48);
            btnStart.TabIndex = 3;
            btnStart.Text = "button1";
            btnStart.UseVisualStyleBackColor = true;
            // 
            // btnStop
            // 
            btnStop.Location = new Point(258, 310);
            btnStop.Name = "btnStop";
            btnStop.Size = new Size(99, 48);
            btnStop.TabIndex = 3;
            btnStop.Text = "button1";
            btnStop.UseVisualStyleBackColor = true;
            // 
            // cmbOreType
            // 
            cmbOreType.FormattingEnabled = true;
            cmbOreType.Location = new Point(33, 114);
            cmbOreType.Name = "cmbOreType";
            cmbOreType.Size = new Size(121, 28);
            cmbOreType.TabIndex = 4;
            cmbOreType.SelectedIndexChanged += cmbOreType_SelectedIndexChanged;
            // 
            // btnTransport
            // 
            btnTransport.Location = new Point(376, 140);
            btnTransport.Name = "btnTransport";
            btnTransport.Size = new Size(79, 40);
            btnTransport.TabIndex = 5;
            btnTransport.Text = "trans";
            btnTransport.UseVisualStyleBackColor = true;
            // 
            // pnlFuelLeds
            // 
            pnlFuelLeds.Location = new Point(322, 24);
            pnlFuelLeds.Name = "pnlFuelLeds";
            pnlFuelLeds.Size = new Size(35, 180);
            pnlFuelLeds.TabIndex = 6;
            // 
            // lblFuel
            // 
            lblFuel.AutoSize = true;
            lblFuel.Location = new Point(387, 82);
            lblFuel.Name = "lblFuel";
            lblFuel.Size = new Size(50, 20);
            lblFuel.TabIndex = 7;
            lblFuel.Text = "label1";
            // 
            // trackSpeed
            // 
            trackSpeed.Location = new Point(258, 100);
            trackSpeed.Maximum = 2;
            trackSpeed.Name = "trackSpeed";
            trackSpeed.Orientation = Orientation.Vertical;
            trackSpeed.Size = new Size(45, 104);
            trackSpeed.TabIndex = 8;
            trackSpeed.TickStyle = TickStyle.Both;
            trackSpeed.Value = 1;
            trackSpeed.Scroll += trackSpeed_Scroll;
            // 
            // CrusherWindow
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Fuchsia;
            ClientSize = new Size(467, 382);
            Controls.Add(trackSpeed);
            Controls.Add(lblFuel);
            Controls.Add(pnlFuelLeds);
            Controls.Add(btnTransport);
            Controls.Add(cmbOreType);
            Controls.Add(btnStop);
            Controls.Add(btnStart);
            Controls.Add(progressBar1);
            Controls.Add(lblSpeed);
            Controls.Add(lblProcessedOre);
            Controls.Add(lblRawOre);
            Controls.Add(lblStatus);
            Controls.Add(lblName);
            Name = "CrusherWindow";
            Text = "CrusherWindow";
            ((System.ComponentModel.ISupportInitialize)trackSpeed).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblName;
        private Label lblStatus;
        private Label lblRawOre;
        private Label lblProcessedOre;
        private Label lblSpeed;
        private Label label6;
        private ProgressBar progressBar1;
        private Button btnStart;
        private Button btnStop;
        private ComboBox cmbOreType;
        private Button btnTransport;
        private Panel pnlFuelLeds;
        private Label lblFuel;
        private System.Windows.Forms.Timer processingTimer2;
        private TrackBar trackSpeed;
    }
}