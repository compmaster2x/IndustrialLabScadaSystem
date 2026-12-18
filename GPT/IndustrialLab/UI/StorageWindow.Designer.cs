namespace PolygonTraining2.IndustrialLab.UI
{
    partial class StorageWindow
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
            storageGrid = new TableLayoutPanel();
            SuspendLayout();
            // 
            // storageGrid
            // 
            storageGrid.ColumnCount = 10;
            storageGrid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            storageGrid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            storageGrid.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 20F));
            storageGrid.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 20F));
            storageGrid.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 20F));
            storageGrid.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 20F));
            storageGrid.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 20F));
            storageGrid.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 20F));
            storageGrid.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 20F));
            storageGrid.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 20F));
            storageGrid.Location = new Point(12, 12);
            storageGrid.Name = "storageGrid";
            storageGrid.RowCount = 11;
            storageGrid.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            storageGrid.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            storageGrid.RowStyles.Add(new RowStyle(SizeType.Absolute, 20F));
            storageGrid.RowStyles.Add(new RowStyle(SizeType.Absolute, 20F));
            storageGrid.RowStyles.Add(new RowStyle(SizeType.Absolute, 20F));
            storageGrid.RowStyles.Add(new RowStyle(SizeType.Absolute, 20F));
            storageGrid.RowStyles.Add(new RowStyle(SizeType.Absolute, 20F));
            storageGrid.RowStyles.Add(new RowStyle(SizeType.Absolute, 20F));
            storageGrid.RowStyles.Add(new RowStyle(SizeType.Absolute, 20F));
            storageGrid.RowStyles.Add(new RowStyle(SizeType.Absolute, 20F));
            storageGrid.RowStyles.Add(new RowStyle(SizeType.Absolute, 20F));
            storageGrid.Size = new Size(600, 572);
            storageGrid.TabIndex = 0;
            // 
            // StorageWindow
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(624, 596);
            Controls.Add(storageGrid);
            Name = "StorageWindow";
            Text = "Storage";
            ResumeLayout(false);
        }

        #endregion

        private TableLayoutPanel storageGrid;
    }
}