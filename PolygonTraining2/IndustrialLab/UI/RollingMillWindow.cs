using IndustrialLab.Machines;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace PolygonTraining2.IndustrialLab.UI
{
    public partial class RollingMillWindow : Form
    {
        public RollingMillWindow()
        {
            InitializeComponent();
        }

        private RollingMill machine;
        int remainingTime = 10;

        public RollingMillWindow(RollingMill machine)
        {
            InitializeComponent();

            storageTable.ColumnCount = 5; //количество столбиков
            storageTable.RowCount = 2; //строк

            storageTable.Controls.Clear(); //очистка табл изначально
            storageTable.ColumnStyles.Clear(); //чистим стиль ячеек
            storageTable.RowStyles.Clear();

            for (int i = 0; i < 5; i++) //обходим все столбики
            {
                storageTable.ColumnStyles.Add(
                    new ColumnStyle(SizeType.Percent, 20F)); //добавляем новый вид даных для заполнения
            }

            storageTable.RowStyles.Add(new RowStyle(SizeType.Percent, 50F)); //пол таблицы по высоте строки занимают
            storageTable.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));

            for (int i = 0; i < 5; i++) //снова обход столбцов табл
            {
                Label thicknessLabel = new Label(); //делаем название для толщин
                thicknessLabel.Text = (i + 1).ToString(); //начинаем с 1 и на рост
                thicknessLabel.Dock = DockStyle.Fill; //тип заполение
                thicknessLabel.TextAlign = ContentAlignment.MiddleCenter;  //поцентру надпись делаем

                Label quantityLabel = new Label(); // делаем название на количество
                quantityLabel.Text = "0"; //изначально все по нулям
                quantityLabel.Dock = DockStyle.Fill;
                quantityLabel.TextAlign = ContentAlignment.MiddleCenter;

                storageTable.Controls.Add(thicknessLabel, i, 0); //заполняем первую строку
                storageTable.Controls.Add(quantityLabel, i, 1);
            }

            this.machine = machine;
            pressureBar.Scroll += pressureBar_Scroll;
            thickTrack.Scroll += thickTrack_Scroll;
        }

        private void pressureBar_Scroll(object sender, EventArgs e)
        {
            label6.Text = pressureBar.Value + " bar";
        }

        private void thickTrack_Scroll(object sender, EventArgs e)
        {
            label7.Text = thickTrack.Value + " mm";
        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void productionTimer_Tick(object sender, EventArgs e)
        {
            remainingTime--;

            estimatedTime.Text = remainingTime.ToString();

            if (remainingTime <= 0)
            {
                productionTimer.Stop();

                int outputThickness = (int)CalculateOutputThickness();

                AddProducedPlate(outputThickness);

                
                thickTrack.Enabled = true;
                pressureBar.Enabled = true; 
            }


        }


        private void radStart_CheckedChanged(object sender, EventArgs e)
        {
            remainingTime = 10;
            estimatedTime.Text = remainingTime.ToString();
            thickTrack.Enabled = false;
            pressureBar.Enabled = false;
            productionTimer.Start();
        }


        private double CalculateOutputThickness()
        {
            double inputThickness = thickTrack.Value; 
            double pressure = pressureBar.Value;

            double outputThickness = inputThickness * (1 - 0.95 * pressure / 200);

            outputThickness = Math.Max(1, Math.Min(5, outputThickness));

            return Math.Round(outputThickness, MidpointRounding.AwayFromZero);
        }

        private void AddProducedPlate(int thickness)
        {
            Label quantityLabel = (Label)storageTable.GetControlFromPosition(thickness - 1, 1); //чтобы задать правильное место

            int quantity = int.Parse(quantityLabel.Text); //парсим входные даные

            quantity++; //увеличиваем соответствующий лейбл

            quantityLabel.Text = quantity.ToString(); //переобразуем количество в строку
        }





    }
}
