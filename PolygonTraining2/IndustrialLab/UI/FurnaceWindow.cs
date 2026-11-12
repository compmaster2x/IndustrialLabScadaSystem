using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using IndustrialLab.Machines;

namespace PolygonTraining2.IndustrialLab.UI
{
    
    public partial class FurnaceWindow : Form
    {
        private Furnace furnace;
        private int currentTemperature = 20;
        private int fuelConsumption;
        private int mode = 1;
        public FurnaceWindow()
        {   
            InitializeComponent();
        }

        public FurnaceWindow(Furnace furnace)
        {
            InitializeComponent();

            this.furnace = furnace; // Store the reference to the associated furnace

            lblName.Text = furnace.Name;
            lblStatus.Text = furnace.Status;
            lblFuel.Text = $"{furnace.Fuel} %";
        }

        private void btnStart_Click(object sender, EventArgs e)
        {
            furnace.Start();
            lblStatus.Text = furnace.Status;
            
            
            timerTemperature.Start();
        }

        private void btnStop_Click(object sender, EventArgs e)
        {
            furnace.Stop();
            lblStatus.Text = furnace.Status;
            
            
        }



        private void trkTargetTemperature_Scroll(object sender, EventArgs e)
        {
            lblTargetTemperature.Text = $"{trkTargetTemperature.Value} °C";
        }

        private void timerTemperature_Tick(object sender, EventArgs e)
        {
            if (furnace.Status == "Stopped" || furnace.Fuel <= 0)
            {
                if (currentTemperature > 20)
                {
                    currentTemperature = Math.Max(20, currentTemperature - 10);
                    lblTemperature.Text = $"{currentTemperature} °C";
                }
                else
                {
                    timerTemperature.Stop();
                }

                return;
            }
            if (furnace.Fuel <= 0)
            {
                timerTemperature.Stop();
                furnace.Stop();
                lblStatus.Text = furnace.Status;
                return;
            }

            if (currentTemperature < trkTargetTemperature.Value)
            {
                currentTemperature = Math.Min(currentTemperature + 10, trkTargetTemperature.Value);
            }
            else if (currentTemperature > trkTargetTemperature.Value)
            {
                currentTemperature = Math.Max(currentTemperature - 10, trkTargetTemperature.Value);
            }

            lblTemperature.Text = $"{currentTemperature} °C";


            if (currentTemperature < trkTargetTemperature.Value)
            {
                
                if (currentTemperature < 300)
                {
                    fuelConsumption = 1;
                    mode = 1;
                }
                    
                else if (currentTemperature < 500)
                {
                    fuelConsumption = 2;
                    mode = 2;
                }
                    
                else
                {
                    fuelConsumption = 3;
                    mode = 3;
                }
                    
            }
            else if (currentTemperature == trkTargetTemperature.Value)
            {
                fuelConsumption = mode;
            }
            else
            {
                fuelConsumption = 0;
            }

            furnace.Fuel = Math.Max(0, furnace.Fuel - fuelConsumption);
            lblFuel.Text = $"{furnace.Fuel} %";
        }







    }
}
