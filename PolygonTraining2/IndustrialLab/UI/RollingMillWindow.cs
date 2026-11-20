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

                double outputThickness = CalculateOutputThickness();

                MessageBox.Show($"Plate produced successfully!\nOutput Thickness: {outputThickness:F2} mm");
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



    }
}
