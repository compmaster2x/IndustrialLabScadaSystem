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
            lblName = new Label();
            lblStatus = new Label();
            lblRawOre = new Label();
            lblProcessedOre = new Label();
            progressProcessing = new Label();
            progressBar1 = new ProgressBar();
            this.btnStart = new Button();
            btnStop = new Button();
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
            lblRawOre.Location = new Point(33, 107);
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
            // progressProcessing
            // 
            progressProcessing.AutoSize = true;
            progressProcessing.Location = new Point(33, 200);
            progressProcessing.Name = "progressProcessing";
            progressProcessing.Size = new Size(50, 20);
            progressProcessing.TabIndex = 1;
            progressProcessing.Text = "label3";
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
            this.btnStart.Location = new Point(33, 310);
            this.btnStart.Name = "btnStart";
            this.btnStart.Size = new Size(101, 48);
            this.btnStart.TabIndex = 3;
            this.btnStart.Text = "button1";
            this.btnStart.UseVisualStyleBackColor = true;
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
            // CrusherWindow
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Fuchsia;
            ClientSize = new Size(467, 382);
            Controls.Add(btnStop);
            Controls.Add(this.btnStart);
            Controls.Add(progressBar1);
            Controls.Add(progressProcessing);
            Controls.Add(lblProcessedOre);
            Controls.Add(lblRawOre);
            Controls.Add(lblStatus);
            Controls.Add(lblName);
            Name = "CrusherWindow";
            Text = "CrusherWindow";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblName;
        private Label lblStatus;
        private Label lblRawOre;
        private Label lblProcessedOre;
        private Label progressProcessing;
        private Label label6;
        private ProgressBar progressBar1;
        private Button btnStart;
        private Button btnStop;
    }
}