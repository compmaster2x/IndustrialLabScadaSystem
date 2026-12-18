namespace PolygonTraining2
{
    partial class mainForm
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(mainForm));
            mainWorkspace = new Panel();
            mainToolStrip = new ToolStrip();
            btnStart = new ToolStripButton();
            btnStop = new ToolStripButton();
            btnSave = new ToolStripButton();
            mainMenu = new MenuStrip();
            editToolStripMenuItem = new ToolStripMenuItem();
            editToolStripMenuItem1 = new ToolStripMenuItem();
            viewToolStripMenuItem = new ToolStripMenuItem();
            equipmentToolStripMenuItem = new ToolStripMenuItem();
            helpToolStripMenuItem = new ToolStripMenuItem();
            leftPanel = new Panel();
            lblSelectedEquipment = new Label();
            equipmentList = new ListBox();
            lblEquipment = new Label();
            mainWorkspace.SuspendLayout();
            mainToolStrip.SuspendLayout();
            mainMenu.SuspendLayout();
            leftPanel.SuspendLayout();
            SuspendLayout();
            // 
            // mainWorkspace
            // 
            mainWorkspace.AllowDrop = true;
            mainWorkspace.BackColor = SystemColors.ButtonShadow;
            mainWorkspace.Controls.Add(mainToolStrip);
            mainWorkspace.Controls.Add(mainMenu);
            mainWorkspace.Dock = DockStyle.Fill;
            mainWorkspace.Location = new Point(0, 0);
            mainWorkspace.Name = "mainWorkspace";
            mainWorkspace.Size = new Size(2076, 1171);
            mainWorkspace.TabIndex = 1;
            mainWorkspace.DragDrop += mainWorkspace_DragDrop;
            mainWorkspace.DragEnter += mainWorkspace_DragEnter;
            // 
            // mainToolStrip
            // 
            mainToolStrip.Dock = DockStyle.None;
            mainToolStrip.Items.AddRange(new ToolStripItem[] { btnStart, btnStop, btnSave });
            mainToolStrip.Location = new Point(203, 1137);
            mainToolStrip.Name = "mainToolStrip";
            mainToolStrip.Size = new Size(81, 25);
            mainToolStrip.TabIndex = 1;
            mainToolStrip.Text = "toolStrip1";
            // 
            // btnStart
            // 
            btnStart.DisplayStyle = ToolStripItemDisplayStyle.Image;
            btnStart.Image = (Image)resources.GetObject("btnStart.Image");
            btnStart.ImageTransparentColor = Color.Magenta;
            btnStart.Name = "btnStart";
            btnStart.Size = new Size(23, 22);
            btnStart.Text = "s";
            // 
            // btnStop
            // 
            btnStop.DisplayStyle = ToolStripItemDisplayStyle.Image;
            btnStop.Image = (Image)resources.GetObject("btnStop.Image");
            btnStop.ImageTransparentColor = Color.Magenta;
            btnStop.Name = "btnStop";
            btnStop.Size = new Size(23, 22);
            btnStop.Text = "st";
            // 
            // btnSave
            // 
            btnSave.DisplayStyle = ToolStripItemDisplayStyle.Image;
            btnSave.Image = (Image)resources.GetObject("btnSave.Image");
            btnSave.ImageTransparentColor = Color.Magenta;
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(23, 22);
            btnSave.Text = "sv";
            // 
            // mainMenu
            // 
            mainMenu.Dock = DockStyle.None;
            mainMenu.Items.AddRange(new ToolStripItem[] { editToolStripMenuItem, editToolStripMenuItem1, viewToolStripMenuItem, equipmentToolStripMenuItem, helpToolStripMenuItem });
            mainMenu.Location = new Point(203, 9);
            mainMenu.Name = "mainMenu";
            mainMenu.Size = new Size(294, 28);
            mainMenu.TabIndex = 0;
            mainMenu.Text = "menuStrip1";
            // 
            // editToolStripMenuItem
            // 
            editToolStripMenuItem.Name = "editToolStripMenuItem";
            editToolStripMenuItem.Size = new Size(42, 24);
            editToolStripMenuItem.Text = "file";
            // 
            // editToolStripMenuItem1
            // 
            editToolStripMenuItem1.Name = "editToolStripMenuItem1";
            editToolStripMenuItem1.Size = new Size(47, 24);
            editToolStripMenuItem1.Text = "edit";
            // 
            // viewToolStripMenuItem
            // 
            viewToolStripMenuItem.Name = "viewToolStripMenuItem";
            viewToolStripMenuItem.Size = new Size(51, 24);
            viewToolStripMenuItem.Text = "view";
            // 
            // equipmentToolStripMenuItem
            // 
            equipmentToolStripMenuItem.Name = "equipmentToolStripMenuItem";
            equipmentToolStripMenuItem.Size = new Size(93, 24);
            equipmentToolStripMenuItem.Text = "Equipment";
            // 
            // helpToolStripMenuItem
            // 
            helpToolStripMenuItem.Name = "helpToolStripMenuItem";
            helpToolStripMenuItem.Size = new Size(53, 24);
            helpToolStripMenuItem.Text = "Help";
            // 
            // leftPanel
            // 
            leftPanel.BackColor = SystemColors.AppWorkspace;
            leftPanel.Controls.Add(lblSelectedEquipment);
            leftPanel.Controls.Add(equipmentList);
            leftPanel.Controls.Add(lblEquipment);
            leftPanel.Dock = DockStyle.Left;
            leftPanel.Location = new Point(0, 0);
            leftPanel.Name = "leftPanel";
            leftPanel.Size = new Size(200, 1171);
            leftPanel.TabIndex = 2;
            // 
            // lblSelectedEquipment
            // 
            lblSelectedEquipment.AutoSize = true;
            lblSelectedEquipment.Location = new Point(0, 1108);
            lblSelectedEquipment.Name = "lblSelectedEquipment";
            lblSelectedEquipment.Size = new Size(164, 20);
            lblSelectedEquipment.TabIndex = 2;
            lblSelectedEquipment.Text = "No equipment selected";
            // 
            // equipmentList
            // 
            equipmentList.FormattingEnabled = true;
            equipmentList.Items.AddRange(new object[] { "Furnace", "Crusher", "Conveyor", "Pump", "Reformer", "RollingMill", "Ore Miner", "Smelter", "Ore Washer", "Storage" });
            equipmentList.Location = new Point(12, 56);
            equipmentList.Name = "equipmentList";
            equipmentList.Size = new Size(169, 1024);
            equipmentList.TabIndex = 1;
            equipmentList.SelectedIndexChanged += equipmentList_SelectedIndexChanged;
            equipmentList.MouseDown += equipmentList_MouseDown;
            // 
            // lblEquipment
            // 
            lblEquipment.AutoSize = true;
            lblEquipment.Location = new Point(56, 17);
            lblEquipment.Name = "lblEquipment";
            lblEquipment.Size = new Size(81, 20);
            lblEquipment.TabIndex = 0;
            lblEquipment.Text = "Equipment";
            // 
            // mainForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(2076, 1171);
            Controls.Add(leftPanel);
            Controls.Add(mainWorkspace);
            Name = "mainForm";
            Text = "Form1";
            mainWorkspace.ResumeLayout(false);
            mainWorkspace.PerformLayout();
            mainToolStrip.ResumeLayout(false);
            mainToolStrip.PerformLayout();
            mainMenu.ResumeLayout(false);
            mainMenu.PerformLayout();
            leftPanel.ResumeLayout(false);
            leftPanel.PerformLayout();
            ResumeLayout(false);
        }

        #endregion
        private Panel mainWorkspace;
        private Panel leftPanel;
        private MenuStrip mainMenu;
        private ToolStripMenuItem editToolStripMenuItem;
        private ToolStripMenuItem editToolStripMenuItem1;
        private ToolStripMenuItem viewToolStripMenuItem;
        private ToolStripMenuItem equipmentToolStripMenuItem;
        private ToolStripMenuItem helpToolStripMenuItem;
        private ToolStrip mainToolStrip;
        private ToolStripButton btnStart;
        private ToolStripButton btnStop;
        private ToolStripButton btnSave;
        private Label lblEquipment;
        private ListBox equipmentList;
        private Label lblSelectedEquipment;
    }
}
