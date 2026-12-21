namespace PolygonTraining2.IndustrialLab.UI
{
    partial class OreWasherWindow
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
            label1 = new Label();
            lblRawOre = new Label();
            label3 = new Label();
            label4 = new Label();
            lblCleanOre = new Label();
            timer1 = new System.Windows.Forms.Timer(components);
            progressBarWash = new ProgressBar();
            progressBarWater = new ProgressBar();
            lblWater = new Label();
            btnStart = new Button();
            btnStop = new Button();
            lblWashStatus = new Label();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(203, 9);
            label1.Name = "label1";
            label1.Size = new Size(55, 20);
            label1.TabIndex = 0;
            label1.Text = "washer";
            // 
            // lblRawOre
            // 
            lblRawOre.AutoSize = true;
            lblRawOre.Location = new Point(12, 84);
            lblRawOre.Name = "lblRawOre";
            lblRawOre.Size = new Size(60, 20);
            lblRawOre.TabIndex = 0;
            lblRawOre.Text = "amount";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(12, 38);
            label3.Name = "label3";
            label3.Size = new Size(57, 20);
            label3.TabIndex = 0;
            label3.Text = "rawOre";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(383, 38);
            label4.Name = "label4";
            label4.Size = new Size(68, 20);
            label4.TabIndex = 0;
            label4.Text = "cleanOre";
            // 
            // lblCleanOre
            // 
            lblCleanOre.AutoSize = true;
            lblCleanOre.Location = new Point(383, 84);
            lblCleanOre.Name = "lblCleanOre";
            lblCleanOre.Size = new Size(60, 20);
            lblCleanOre.TabIndex = 0;
            lblCleanOre.Text = "amount";
            // 
            // progressBarWash
            // 
            progressBarWash.Location = new Point(80, 111);
            progressBarWash.Name = "progressBarWash";
            progressBarWash.Size = new Size(272, 23);
            progressBarWash.TabIndex = 1;
            // 
            // progressBarWater
            // 
            progressBarWater.Location = new Point(12, 160);
            progressBarWater.Name = "progressBarWater";
            progressBarWater.Size = new Size(452, 23);
            progressBarWater.TabIndex = 1;
            // 
            // lblWater
            // 
            lblWater.AutoSize = true;
            lblWater.Location = new Point(12, 137);
            lblWater.Name = "lblWater";
            lblWater.Size = new Size(61, 20);
            lblWater.TabIndex = 0;
            lblWater.Text = "waterlvl";
            // 
            // btnStart
            // 
            btnStart.Location = new Point(12, 213);
            btnStart.Name = "btnStart";
            btnStart.Size = new Size(75, 41);
            btnStart.TabIndex = 2;
            btnStart.Text = "start";
            btnStart.UseVisualStyleBackColor = true;
            // 
            // btnStop
            // 
            btnStop.Location = new Point(389, 213);
            btnStop.Name = "btnStop";
            btnStop.Size = new Size(75, 41);
            btnStop.TabIndex = 2;
            btnStop.Text = "stop";
            btnStop.UseVisualStyleBackColor = true;
            // 
            // lblWashStatus
            // 
            lblWashStatus.AutoSize = true;
            lblWashStatus.Location = new Point(203, 38);
            lblWashStatus.Name = "lblWashStatus";
            lblWashStatus.Size = new Size(55, 20);
            lblWashStatus.TabIndex = 0;
            lblWashStatus.Text = "washer";
            // 
            // OreWasherWindow
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(476, 266);
            Controls.Add(btnStop);
            Controls.Add(btnStart);
            Controls.Add(progressBarWater);
            Controls.Add(progressBarWash);
            Controls.Add(lblCleanOre);
            Controls.Add(lblWater);
            Controls.Add(lblRawOre);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(lblWashStatus);
            Controls.Add(label1);
            Name = "OreWasherWindow";
            Text = "OreWasherWindow";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label lblRawOre;
        private Label label3;
        private Label label4;
        private Label lblCleanOre;
        private System.Windows.Forms.Timer timer1;
        private ProgressBar progressBarWash;
        private ProgressBar progressBarWater;
        private Label lblWater;
        private Button btnStart;
        private Button btnStop;
        private Label lblWashStatus;
    }
}