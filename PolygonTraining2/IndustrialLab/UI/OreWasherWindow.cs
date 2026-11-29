using IndustrialLab.Machines;
using System;
using System.Windows.Forms;

namespace PolygonTraining2.IndustrialLab.UI
{
    public partial class OreWasherWindow : Form
    {
        private OreWasher machine;

        public OreWasherWindow(OreWasher machine)
        {
            InitializeComponent();
            
            btnStart.Click += btnStart_Click;
            btnStop.Click += btnStop_Click;

            machine.ProgressChanged += UpdateProgress;
            machine.ResourcesChanged += UpdateResources;

            progressBarWash.Minimum = 0;
            progressBarWash.Maximum = 10;

            this.machine = machine;
            UpdateResources();
        }

        private void btnStart_Click(object sender, EventArgs e)
        {
            if (machine.StartWashing())
            {
                lblWashStatus.Text = "Washing...";
            }
            else
            {
                lblWashStatus.Text = "Cannot start";
            }
        }

        private void btnStop_Click(object sender, EventArgs e)
        {
            machine.StopWashing();
            lblWashStatus.Text = "Stopped";
        }

        private void UpdateProgress(int seconds)
        {
            progressBarWash.Value = seconds;
        }
        private void UpdateResources()
        {
            lblRawOre.Text = $"Iron Ore (Raw): {machine.RawOreAmount}";
            lblCleanOre.Text = $"Iron Ore (Clean): {machine.CleanOreAmount}";
            lblWater.Text = $"Water: {machine.WaterAmount} L";

            progressBarWater.Value = machine.WaterAmount;
        }




    }
}