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
using System.Windows.Forms.DataVisualization.Charting;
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
        bool isPaused = false;

        public RollingMillWindow(RollingMill machine)
        {
            InitializeComponent();
            radReset.CheckedChanged += radReset_CheckedChanged;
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

            inThicknessBar.Minimum = 1;
            inThicknessBar.Maximum = 20;

            hidroPressBar.Minimum = 0;
            hidroPressBar.Maximum = 200;

            outThicknessBar.Minimum = 1;
            outThicknessBar.Maximum = 5;

            speedBar.Minimum = 0;
            speedBar.Maximum = 3;
            speedBar.Value = 0;
            speedBar.TickFrequency = 1;

            speedBar1.Minimum = 0;
            speedBar1.Maximum = 3;
            speedBar1.Value = 0;

            chart1.Series.Clear();
            chart1.ChartAreas.Clear();

            ChartArea area = new ChartArea();

            area.AxisX.Title = "Номер пластины";
            area.AxisY.Title = "Давление (bar)";
            area.AxisY.Minimum = 0;
            area.AxisY.Maximum = 200;

            area.AxisY2.Enabled = AxisEnabled.True;
            area.AxisY2.Title = "Скорость / Толщина";
            area.AxisY2.Minimum = 0;
            area.AxisY2.Maximum = 5;

            chart1.ChartAreas.Add(area);

            Series speedSeries = new Series("Speed");
            speedSeries.ChartType = SeriesChartType.Line;
            speedSeries.BorderWidth = 2;
            speedSeries.YAxisType = AxisType.Secondary;

            Series thicknessSeries = new Series("Thickness");
            thicknessSeries.ChartType = SeriesChartType.Line;
            thicknessSeries.BorderWidth = 2;
            thicknessSeries.YAxisType = AxisType.Secondary;

            Series pressureSeries = new Series("Pressure");
            pressureSeries.ChartType = SeriesChartType.Line;
            pressureSeries.BorderWidth = 2;
            pressureSeries.YAxisType = AxisType.Primary;

            chart1.Series.Add(speedSeries);
            chart1.Series.Add(thicknessSeries);
            chart1.Series.Add(pressureSeries);

            speedBar.Scroll += speedBar_Scroll;
        }

        private void speedBar_Scroll(object sender, EventArgs e)
        {
            estimatedTime.Text = GetProductionTime().ToString() + " sec";
            speedBar1.Value = speedBar.Value;
        }

        private void pressureBar_Scroll(object sender, EventArgs e)
        {
            label6.Text = pressureBar.Value + " bar";
            hidroPressBar.Value = pressureBar.Value;
        }

        private void thickTrack_Scroll(object sender, EventArgs e)
        {
            label7.Text = thickTrack.Value + " mm";
            inThicknessBar.Value = thickTrack.Value;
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
                estimatedTime.Text = "0";

                int outputThickness = (int)CalculateOutputThickness();
                
                int plateNumber = chart1.Series["Speed"].Points.Count + 1;

                
                chart1.Series["Speed"].Points.AddXY(plateNumber, speedBar.Value);
                chart1.Series["Thickness"].Points.AddXY(plateNumber, outputThickness);
                chart1.Series["Pressure"].Points.AddXY(plateNumber, pressureBar.Value);

                AddProducedPlate(outputThickness);

                int pipeCount = int.Parse(count.Text);

                pipeCount--;

                count.Text = pipeCount.ToString();

                outThicknessBar.Value = outputThickness;

                if (pipeCount > 0)
                {
                    remainingTime = GetProductionTime();
                    estimatedTime.Text = remainingTime.ToString();

                    productionTimer.Start();
                }
                else
                {
                    thickTrack.Enabled = true;
                    pressureBar.Enabled = true;
                    speedBar.Enabled = true;
                }
            }


        }


        private void radStart_CheckedChanged(object sender, EventArgs e)
        {
            if (!radStart.Checked)
                return;

            if (int.Parse(count.Text) <= 0)
            {
                MessageBox.Show("Not enough raw material!");
                radStop.Checked = true;
                return;
            }

            if (!isPaused)
            {
                remainingTime = GetProductionTime();
                estimatedTime.Text = remainingTime.ToString();
            }

            isPaused = false;

            thickTrack.Enabled = false;
            pressureBar.Enabled = false;
            speedBar.Enabled = false;
            productionTimer.Start();
        }


        private void radStop_CheckedChanged(object sender, EventArgs e)
        {
            if (!radStop.Checked)
                return;

            productionTimer.Stop();
            isPaused = true;

            radStart.Checked = false;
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

        private int GetProductionTime()
        {
            switch (speedBar.Value)
            {
                case 0: return 10;
                case 1: return 6;
                case 2: return 5;
                case 3: return 2;
                default: return 10;
            }
        }


        private void radReset_CheckedChanged(object sender, EventArgs e)
        {
            if (!radReset.Checked)
                return;

            productionTimer.Stop();
            
            remainingTime = 10;
            isPaused = false;

            pressureBar.Value = 0;
            thickTrack.Value = 1;
            speedBar.Value = 0;

            
            hidroPressBar.Value = 0;
            inThicknessBar.Value = 1;
            outThicknessBar.Value = 1;
            speedBar1.Value = 0;

            
            label6.Text = "0 bar";
            label7.Text = "1 mm";
            estimatedTime.Text = GetProductionTime().ToString() + " sec";

            
            pressureBar.Enabled = true;
            thickTrack.Enabled = true;
            speedBar.Enabled = true;

            
            radStart.Checked = false;
            radStop.Checked = false;
        }



    }
}
