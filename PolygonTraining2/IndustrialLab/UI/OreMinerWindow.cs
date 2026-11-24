using IndustrialLab.Machines;
using System;
using System.Windows.Forms;

namespace PolygonTraining2.IndustrialLab.UI
{
    public partial class OreMinerWindow : Form
    {
        private OreMiner machine; 
        private bool isStarted = false;


        public OreMinerWindow(OreMiner machine)
        {
            InitializeComponent();
            coalProgress.Maximum = 10;
            ironProgress.Maximum = 10;
            copperProgress.Maximum = 10;
            this.machine = machine;
            chkCoal.CheckedChanged += (s, e) =>
            {
                machine.MineCoal = chkCoal.Checked;

                if (isStarted)
                {
                    if (chkCoal.Checked) CoalTimer.Start();
                    else CoalTimer.Stop();
                }
            };

            chkIron.CheckedChanged += (s, e) =>
            {
                machine.MineIron = chkIron.Checked;

                if (isStarted)
                {
                    if (chkIron.Checked) ironTimer.Start();
                    else ironTimer.Stop();
                }
            };

            chkCopper.CheckedChanged += (s, e) =>
            {
                machine.MineCopper = chkCopper.Checked;

                if (isStarted)
                {
                    if (chkCopper.Checked) copperTimer.Start();
                    else copperTimer.Stop();
                }
            };


            CoalTimer.Tick += CoalTimer_Tick;
            ironTimer.Tick += IronTimer_Tick;
            copperTimer.Tick += CopperTimer_Tick;

            coalSpeed.ValueChanged += (s, e) =>
            CoalTimer.Interval = GetMiningTime(coalSpeed.Value) * 100;

            ironSpeed.ValueChanged += (s, e) =>
                ironTimer.Interval = GetMiningTime(ironSpeed.Value) * 100;

            copperSpeed.ValueChanged += (s, e) =>
                copperTimer.Interval = GetMiningTime(copperSpeed.Value) * 100;


            CoalTimer.Interval = GetMiningTime(coalSpeed.Value) * 100;
            ironTimer.Interval = GetMiningTime(ironSpeed.Value) * 100;
            copperTimer.Interval = GetMiningTime(copperSpeed.Value) * 100;
        }


        private void CoalTimer_Tick(object sender, EventArgs e)
        {
            if (coalProgress.Value < coalProgress.Maximum)
                coalProgress.Value++;

            if (coalProgress.Value >= coalProgress.Maximum)
            {
                if (machine.ConsumeFuel(10))
                {
                    machine.AddCoal();
                    lblCoal.Text = $"Coal: {machine.CoalStorage}";
                    lblFuelDisplay.Text = $"{machine.Fuel}";
                }
                else
                {
                    StopMining();
                }

                coalProgress.Value = 0;
            }
        }

        private void IronTimer_Tick(object sender, EventArgs e)
        {
            if (ironProgress.Value < ironProgress.Maximum)
                ironProgress.Value++;

            if (ironProgress.Value >= ironProgress.Maximum)
            {
                if (machine.ConsumeFuel(10))
                {
                    machine.AddIron();
                    lblIron.Text = $"Iron: {machine.IronStorage}";
                    lblFuelDisplay.Text = $"{machine.Fuel}";
                }
                else
                {
                    StopMining();
                }

                ironProgress.Value = 0;
            }
        }

        private void CopperTimer_Tick(object sender, EventArgs e)
        {
            if (copperProgress.Value < copperProgress.Maximum)
                copperProgress.Value++;

            if (copperProgress.Value >= copperProgress.Maximum)
            {
                if (machine.ConsumeFuel(10))
                {
                    machine.AddCopper();
                    lblCopper.Text = $"Copper: {machine.CopperStorage}";
                    lblFuelDisplay.Text = $"{machine.Fuel}";
                }
                else
                {
                    StopMining();
                }

                copperProgress.Value = 0;
            }
        }


        private void StartMining()
        {
            isStarted = true;
            lblRunLed.ForeColor = Color.LimeGreen;

            if (chkCoal.Checked) CoalTimer.Start();
            if (chkIron.Checked) ironTimer.Start();
            if (chkCopper.Checked) copperTimer.Start();
        }

        private void StopMining()
        {
            isStarted = false;
            lblRunLed.ForeColor = Color.Black;

            CoalTimer.Stop();
            ironTimer.Stop();
            copperTimer.Stop();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            StartMining();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            StopMining();
        }


        private int GetMiningTime(int speed)
        {
            switch (speed)
            {
                case 1: return 10;
                case 2: return 7;
                case 3: return 4;
                case 4: return 2;
                default: return 10;
            }
        }












    }
}