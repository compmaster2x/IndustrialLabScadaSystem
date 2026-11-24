using IndustrialLab.Machines;
using System;
using System.Windows.Forms;

namespace PolygonTraining2.IndustrialLab.UI
{
    public partial class OreMinerWindow : Form
    {
        private OreMiner machine;

        public OreMinerWindow(OreMiner machine)
        {
            InitializeComponent();

            this.machine = machine;
            chkCoal.CheckedChanged += (s, e) =>
            machine.MineCoal = chkCoal.Checked;

            chkIron.CheckedChanged += (s, e) =>
                machine.MineIron = chkIron.Checked;

            chkCopper.CheckedChanged += (s, e) =>
                machine.MineCopper = chkCopper.Checked;


            coalTimer.Tick += CoalTimer_Tick;
            ironTimer.Tick += IronTimer_Tick;
            copperTimer.Tick += CopperTimer_Tick;
        }


        private void CoalTimer_Tick(object sender, EventArgs e)
        {
            if (!machine.MineCoal) return;

            if (machine.CoalStorage < machine.MaxStorage)
            {
                machine.AddCoal();
                lblCoal.Text = $"Coal: {machine.CoalStorage}";
            }
        }

        private void IronTimer_Tick(object sender, EventArgs e)
        {
            if (!machine.MineIron) return;

            if (machine.IronStorage < machine.MaxStorage)
            {
                machine.AddIron();
                lblIron.Text = $"Iron: {machine.IronStorage}";
            }
        }

        private void CopperTimer_Tick(object sender, EventArgs e)
        {
            if (!machine.MineCopper) return;

            if (machine.CopperStorage < machine.MaxStorage)
            {
                machine.AddCopper();
                lblCopper.Text = $"Copper: {machine.CopperStorage}";
            }
        }


        private void StartMining()
        {
            lblRunLed.ForeColor = Color.LimeGreen;
        }

        private void StopMining()
        {
            lblRunLed.ForeColor = Color.Black;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            StartMining();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            StopMining();
        }
    }
}