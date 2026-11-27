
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
        }
    }
}
