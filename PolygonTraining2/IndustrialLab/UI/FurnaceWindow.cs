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
            lblTemperature.Text = "800 Cdeg"; 
            
        }

        private void btnStop_Click(object sender, EventArgs e)
        {
            furnace.Stop();
            lblStatus.Text = furnace.Status;
            lblTemperature.Text = "0 Cdeg";
        }



        private void trkTargetTemperature_Scroll(object sender, EventArgs e)
        {
            lblTargetTemperature.Text = $"{trkTargetTemperature.Value} °C";
        }



    }
}
