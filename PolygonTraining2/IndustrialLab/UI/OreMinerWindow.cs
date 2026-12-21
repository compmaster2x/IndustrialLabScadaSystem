using IndustrialLab.Machines;
using System;
using System.Windows.Forms;

namespace PolygonTraining2.IndustrialLab.UI
{
    public partial class OreMinerWindow : Form
    {
        private OreMiner machine;
        private Func<OreWasher> getConnectedWasher;

        public OreMinerWindow(OreMiner machine, Func<OreWasher> getConnectedWasher)
        {
            InitializeComponent();

            this.machine = machine;
            this.getConnectedWasher = getConnectedWasher;

            Transport.Text = machine.IsTransferring
                ? "Stop Transfer"
                : "Transfer";

            Transport.Enabled = machine.IsRunning;

            lblCoal.Text = machine.CoalStorage.ToString();
            coalProgress.Maximum = 100;

            chkCoal.Checked = machine.MineCoal;
            chkIron.Checked = machine.MineIron;
            chkCopper.Checked = machine.MineCopper;

            chkIron.CheckedChanged += (s, e) =>
                machine.MineIron = chkIron.Checked;

            chkCopper.CheckedChanged += (s, e) =>
                machine.MineCopper = chkCopper.Checked;

            ironSpeed.Value = machine.IronSpeed;
            copperSpeed.Value = machine.CopperSpeed;

            label2.Text = machine.IronSpeed.ToString();
            label3.Text = machine.CopperSpeed.ToString();

            ironSpeed.ValueChanged += (s, e) =>
            {
                machine.IronSpeed = (int)ironSpeed.Value;
                label2.Text = ironSpeed.Value.ToString();
            };

            copperSpeed.ValueChanged += (s, e) =>
            {
                machine.CopperSpeed = (int)copperSpeed.Value;
                label3.Text = copperSpeed.Value.ToString();
            };

            ironProgress.Maximum = 100;
            copperProgress.Maximum = 100;

            coalTimer.Interval = 500;
            coalTimer.Tick += (s, e) =>
            {
                lblCoal.Text = machine.CoalStorage.ToString();
                lblIron.Text = machine.IronStorage.ToString();
                lblCopper.Text = machine.CopperStorage.ToString();

                Transport.Enabled = machine.IsRunning;

                Transport.Text = machine.IsTransferring
                    ? "Stop Transfer"
                    : "Transfer";

                if (machine.OutOfFuel)
                {
                    coalTimer.Stop();
                    lblRunLed.ForeColor = Color.Black;

                    MessageBox.Show(
                        "У шахтёра закончилось топливо!",
                        "Ore Miner",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                }

                if (machine.StorageFull)
                {
                    coalTimer.Stop();
                    lblRunLed.ForeColor = Color.Black;

                    MessageBox.Show(
                        "Хранилища заполнены!",
                        "Ore Miner",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                }
            };

            coalTimer.Start();
            lblRunLed.ForeColor = machine.IsRunning ? Color.LimeGreen : Color.Black;

            chkCoal.CheckedChanged += (s, e) =>
            {
                machine.MineCoal = chkCoal.Checked;
            };
                

            coalTimer.Tick += (s, e) =>
            {
                coalProgress.Value = Math.Min(100, machine.CoalProgress);
                ironProgress.Value = Math.Min(100, machine.IronProgress);
                copperProgress.Value = Math.Min(100, machine.CopperProgress);
                lblFuelDisplay.Text = machine.Fuel.ToString();
            };

            coalSpeed.Value = machine.CoalSpeed;
            label1.Text = machine.CoalSpeed.ToString();

            coalSpeed.ValueChanged += (s, e) =>
            {
                machine.CoalSpeed = (int)coalSpeed.Value;
                label1.Text = coalSpeed.Value.ToString();
            };

            lblFuelDisplay.Text = machine.Fuel.ToString();

            Transport.Click += Transport_Click;
            butRefuel.Click += Refuel_Click;


        }

        private void button1_Click(object sender, EventArgs e)
        {
            
            StartMiner();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            StopMiner();
        }



        private void StartMiner()
        {
            machine.StartMining(); //начинаем майнить
            lblRunLed.ForeColor = Color.LimeGreen; // цвет настроения зеленый
        }

        private void StopMiner()
        {
            machine.StopMining();
            lblRunLed.ForeColor = Color.Black;
        }

        private void Refuel_Click(object sender, EventArgs e)
        {
            machine.Refuel();
            lblFuelDisplay.Text = machine.Fuel.ToString();
        }

        private void Transport_Click(object sender, EventArgs e)
        {
            if (!machine.IsRunning)
                return;

            if (machine.IsTransferring)
            {
                machine.StopTransfer();
                Transport.Text = "Transfer";

                MessageBox.Show("Iron transfer stopped!");
                return;
            }

            OreWasher washer = getConnectedWasher?.Invoke();

            if (washer == null)
            {
                MessageBox.Show(
                    "Connection to Ore Washer is missing!",
                    "Ore Miner",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );

                return;
            }

            machine.StartTransfer(washer);
            Transport.Text = "Stop Transfer";

            MessageBox.Show("Iron transfer started!");
        }





    }
}