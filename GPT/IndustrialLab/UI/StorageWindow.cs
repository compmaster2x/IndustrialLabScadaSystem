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

            int coalAmount = 64;

            Label coalCount = new Label();
            coalCount.Text = coalAmount.ToString();

            coalCount.Text = "64";
            coalCount.ForeColor = Color.White;
            coalCount.BackColor = Color.Transparent;
            coalCount.Font = new Font("Arial", 10, FontStyle.Bold);

            coalCount.AutoSize = true;
            coalCount.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;

            coalPicture.Controls.Add(coalCount);

            coalCount.Location = new Point(
                coalPicture.Width - coalCount.Width - 5,
                coalPicture.Height - coalCount.Height - 5
            );





            // Загружаем изображение железного слитка
            string ironPath = Path.Combine(
                Application.StartupPath,
                "IndustrialLab",
                "Resources",
                "IronIngot.jpg"
            );

            // Создаём PictureBox для железа
            PictureBox ironPicture = new PictureBox();

            ironPicture.Image = Image.FromFile(ironPath);
            ironPicture.SizeMode = PictureBoxSizeMode.Zoom;
            ironPicture.Dock = DockStyle.Fill;

            // Добавляем железо во вторую ячейку
            storageGrid.Controls.Add(ironPicture, 1, 0);

            // Количество железных слитков
            int ironAmount = 21;

            Label ironCount = new Label();
            ironCount.Text = ironAmount.ToString();
            ironCount.ForeColor = Color.White;
            ironCount.BackColor = Color.Transparent;
            ironCount.Font = new Font("Arial", 10, FontStyle.Bold);
            ironCount.AutoSize = true;
            ironCount.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;

            // Добавляем количество поверх изображения
            ironPicture.Controls.Add(ironCount);

            ironCount.Location = new Point(
                ironPicture.Width - ironCount.Width - 5,
                ironPicture.Height - ironCount.Height - 5
            );
        }


        


    }
}
