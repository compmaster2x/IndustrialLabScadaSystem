using IndustrialLab.Machines;
using IndustrialLab.Machines;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Security.AccessControl;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;




namespace PolygonTraining2.IndustrialLab.UI
{
    public partial class CrusherWindow : Form
    {
        private Crusher crusher;
        private Panel[] fuelLeds = new Panel[10];

        public CrusherWindow(Crusher crusher)
        {
            InitializeComponent();
            this.crusher = crusher;
            CreateFuelLeds();
            crusher.LoadOre(50, crusher.OreType);
            cmbOreType.Items.Add("Iron Ore");
            cmbOreType.Items.Add("Copper Ore");
            cmbOreType.Items.Add("Gold Ore");
            cmbOreType.Items.Add("Coal");

            cmbOreType.SelectedItem = crusher.OreType;
            lblRawOre.Text = $"Raw Ore: {crusher.OreType} ({crusher.RawOre})";
        }

        private void CreateFuelLeds()
        {
            for (int i = 0; i < fuelLeds.Length; i++)
            {
                fuelLeds[i] = new Panel();

                fuelLeds[i].Size = new Size(25, 12);
                fuelLeds[i].Location = new Point(5, 165 - i * 16);
                fuelLeds[i].BackColor = Color.Gray;

                pnlFuelLeds.Controls.Add(fuelLeds[i]);
            }
        }

        private void cmbOreType_SelectedIndexChanged(object sender, EventArgs e)
        {
            crusher.OreType = cmbOreType.SelectedItem.ToString();
        }





    }
}
