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

            lblTemperature.Text = $"{furnace.CurrentTemperature} °C"; //отображать тек темп

            trkTargetTemperature.Value = furnace.TargetTemperature; //установить ползунок в тек темп
            lblTargetTemperature.Text = $"{furnace.TargetTemperature} °C"; //отображать целтемп

            timerTemperature.Start();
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
            furnace.TargetTemperature = trkTargetTemperature.Value; //обновить цел темп в обьекте печи
        }

        private void timerTemperature_Tick(object sender, EventArgs e)
        {
            lblTemperature.Text = $"{furnace.CurrentTemperature} °C";
            lblFuel.Text = $"{furnace.Fuel} %";
            lblStatus.Text = furnace.Status;
        }



        private void FurnaceWindow_Load(object sender, EventArgs e)
        {

        }
    }
}
