
using IndustrialLab.Machines;
using System;
using System.Data.Common;
using System.Windows.Forms;

namespace PolygonTraining2.IndustrialLab.UI
{
    public partial class OreSmelterWindow : Form
    {
        private OreSmelter smelter;

        public OreSmelterWindow(OreSmelter smelter)
        {
            InitializeComponent();

            this.smelter = smelter;

            lblOre.Text = $"{smelter.OreType}: {smelter.OreAmount}";
            lblIngot.Text = $"Iron Ingot: {smelter.IngotAmount}";

            lblConnection.Text = smelter.IsConnected ? "Connected" : "Disconnected";
            lblTemperature.Text = smelter.CurrentTemperature + " °C";
            lblSmeltStatus.Text = smelter.CanSmelt ? "Ready to smelt" : "Not ready";
            btnStartSmelting.Click += btnStartSmelting_Click;
            smelter.ResourcesChanged += UpdateResources;

            progressBarSmelting.Minimum = 0;
            progressBarSmelting.Maximum = 10;
            progressBarSmelting.Value = 0;

            smelter.SmeltingProgressChanged += UpdateSmeltingProgress;
            btnStopSmelting.Click += btnStopSmelting_Click;
        }


        private void btnStartSmelting_Click(object sender, EventArgs e)
        {
            if (smelter.StartSmelting())
            {
                lblSmeltStatus.Text = "Smelting...";
            }
            else
            {
                lblSmeltStatus.Text = "Cannot start smelting";
            }
        }
        private void UpdateResources()
        {
            lblOre.Text = $"{smelter.OreType}: {smelter.OreAmount}";
            lblIngot.Text = $"{smelter.IngotType}: {smelter.IngotAmount}";

            lblSmeltStatus.Text = "Smelting completed";
            progressBarSmelting.Value = 0;
        }

        private void UpdateSmeltingProgress(int seconds)
        {
            progressBarSmelting.Value = seconds;
        }


        private void btnStopSmelting_Click(object sender, EventArgs e)
        {
            smelter.StopSmelting();
            lblSmeltStatus.Text = "Stopped";
        }





    }
}
