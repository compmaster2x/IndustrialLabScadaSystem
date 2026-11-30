using PolygonTraining2.IndustrialLab.Machines;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Windows.Forms;

namespace PolygonTraining2.IndustrialLab.UI
{


    public partial class StorageWindow : Form
    {
        private Storage machine;

        
        

        public StorageWindow(Storage storage)
        {
            InitializeComponent();
            machine = storage;
            
            storageGrid.Controls.Clear();

            storageGrid.ColumnCount = 10;
            storageGrid.RowCount = 10;

            storageGrid.ColumnStyles.Clear();
            storageGrid.RowStyles.Clear();

            for (int i = 0; i < 10; i++)
            {
                storageGrid.ColumnStyles.Add(
                    new ColumnStyle(SizeType.Percent, 10)
                );

                storageGrid.RowStyles.Add(
                    new RowStyle(SizeType.Percent, 10)
                );
            }

            string imagePath = Path.Combine(
     Application.StartupPath,
     "IndustrialLab",
     "Resources",
     "coal.png"
 );

            

            PictureBox coalPicture = new PictureBox();

            coalPicture.Image = Image.FromFile(imagePath);
            coalPicture.SizeMode = PictureBoxSizeMode.Zoom;
            coalPicture.Dock = DockStyle.Fill;

            storageGrid.Controls.Add(coalPicture, 0, 0);

        }


    }
}
