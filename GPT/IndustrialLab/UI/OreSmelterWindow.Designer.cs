namespace PolygonTraining2.IndustrialLab.UI
{
    partial class OreSmelterWindow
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
            lblOre = new Label();
            lblIngot = new Label();
            progressBarSmelting = new ProgressBar();
            label6 = new Label();
            label7 = new Label();
            label8 = new Label();
            lblSmeltStatus = new Label();
            lblTemperature = new Label();
            lblConnection = new Label();
            btnStartSmelting = new Button();
            btnStopSmelting = new Button();
            timer1 = new System.Windows.Forms.Timer(components);
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(167, 9);
            label1.Name = "label1";
            label1.Size = new Size(50, 20);
            label1.TabIndex = 0;
            label1.Text = "label1";
            // 
            // lblOre
            // 
            lblOre.AutoSize = true;
            lblOre.Location = new Point(48, 78);
            lblOre.Name = "lblOre";
            lblOre.Size = new Size(76, 20);
            lblOre.TabIndex = 1;
            lblOre.Text = "Iron ore: 0";
            // 
            // lblIngot
            // 
            lblIngot.AutoSize = true;
            lblIngot.Location = new Point(339, 78);
            lblIngot.Name = "lblIngot";
            lblIngot.Size = new Size(89, 20);
            lblIngot.TabIndex = 1;
            lblIngot.Text = "Iron ingot: 0";
            // 
            // progressBarSmelting
            // 
            progressBarSmelting.Location = new Point(131, 75);
            progressBarSmelting.Name = "progressBarSmelting";
            progressBarSmelting.Size = new Size(159, 23);
            progressBarSmelting.TabIndex = 2;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(48, 163);
            label6.Name = "label6";
            label6.Size = new Size(82, 20);
            label6.TabIndex = 1;
            label6.Text = "connection";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(48, 201);
            label7.Name = "label7";
            label7.Size = new Size(91, 20);
            label7.TabIndex = 1;
            label7.Text = "temperature";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(48, 236);
            label8.Name = "label8";
            label8.Size = new Size(71, 20);
            label8.TabIndex = 1;
            label8.Text = "readiness";
            // 
            // lblSmeltStatus
            // 
            lblSmeltStatus.AutoSize = true;
            lblSmeltStatus.Location = new Point(219, 236);
            lblSmeltStatus.Name = "lblSmeltStatus";
            lblSmeltStatus.Size = new Size(50, 20);
            lblSmeltStatus.TabIndex = 1;
            lblSmeltStatus.Text = "label2";
            // 
            // lblTemperature
            // 
            lblTemperature.AutoSize = true;
            lblTemperature.Location = new Point(219, 201);
            lblTemperature.Name = "lblTemperature";
            lblTemperature.Size = new Size(50, 20);
            lblTemperature.TabIndex = 1;
            lblTemperature.Text = "label2";
            // 
            // lblConnection
            // 
            lblConnection.AutoSize = true;
            lblConnection.Location = new Point(219, 163);
            lblConnection.Name = "lblConnection";
            lblConnection.Size = new Size(50, 20);
            lblConnection.TabIndex = 1;
            lblConnection.Text = "label2";
            // 
            // btnStartSmelting
            // 
            btnStartSmelting.Location = new Point(320, 145);
            btnStartSmelting.Name = "btnStartSmelting";
            btnStartSmelting.Size = new Size(86, 38);
            btnStartSmelting.TabIndex = 3;
            btnStartSmelting.Text = "start";
            btnStartSmelting.UseVisualStyleBackColor = true;
            // 
            // btnStopSmelting
            // 
            btnStopSmelting.Location = new Point(320, 201);
            btnStopSmelting.Name = "btnStopSmelting";
            btnStopSmelting.Size = new Size(86, 40);
            btnStopSmelting.TabIndex = 3;
            btnStopSmelting.Text = "stop";
            btnStopSmelting.UseVisualStyleBackColor = true;
            // 
            // OreSmelterWindow
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(192, 192, 0);
            ClientSize = new Size(453, 304);
            Controls.Add(btnStopSmelting);
            Controls.Add(btnStartSmelting);
            Controls.Add(progressBarSmelting);
            Controls.Add(lblIngot);
            Controls.Add(lblConnection);
            Controls.Add(lblTemperature);
            Controls.Add(lblSmeltStatus);
            Controls.Add(label8);
            Controls.Add(label7);
            Controls.Add(label6);
            Controls.Add(lblOre);
            Controls.Add(label1);
            Name = "OreSmelterWindow";
            Text = "OreSmelterWindow";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label lblOre;
        private Label lblIngot;
        private ProgressBar progressBarSmelting;
        private Label label6;
        private Label label7;
        private Label label8;
        private Label lblSmeltStatus;
        private Label lblTemperature;
        private Label lblConnection;
        private Button btnStartSmelting;
        private Button btnStopSmelting;
        private System.Windows.Forms.Timer timer1;
    }
}