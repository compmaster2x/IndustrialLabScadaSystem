using IndustrialLab.Machines;
using System;
using System.Windows.Forms;

namespace PolygonTraining2.IndustrialLab.UI
{
    public partial class OreMinerWindow : Form
    {
        private OreMiner machine;
        private bool isStarted = false;
        private int coalElapsed = 0;
        private int ironElapsed = 0;
        private int copperElapsed = 0;

        public OreMinerWindow(OreMiner machine)
        {
            InitializeComponent();
            coalProgress.Maximum = 100;
            ironProgress.Maximum = 100;
            copperProgress.Maximum = 100;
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

            Transport.Click += Transport_Click;
            butRefuel.Click += Refuel_Click;


        }



        private void CoalTimer_Tick(object sender, EventArgs e)
        {
            if (machine.CoalStorageFull)
            {
                CoalTimer.Stop();
                return;
            }
            coalElapsed += 100;

            int totalTime = GetMiningTime(coalSpeed.Value) * 1000;

            coalProgress.Value = coalElapsed * 100 / totalTime;

            if (coalElapsed >= totalTime) //если проход уголька больше за полное время нужное
            {
                int fuelCost = 10 + (coalSpeed.Value - 1);

                if (machine.ConsumeFuel(fuelCost))
                {
                    machine.AddCoal(); //добавляем уголь
                    lblCoal.Text = $"Coal: {machine.CoalStorage}";
                    lblFuelDisplay.Text = $"{machine.Fuel}";
                }
                else
                {
                    StopMining();
                    MessageBox.Show("Недостаточно топлива!", "Ore Miner",
        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }

                coalElapsed = 0;
                coalProgress.Value = 0;
            }
        }


        private void IronTimer_Tick(object sender, EventArgs e)
        {
            if (machine.IronStorageFull)
            {
                ironTimer.Stop();
                return;
            }
            ironElapsed += 100;

            int totalTime = GetMiningTime(ironSpeed.Value) * 1000;

            ironProgress.Value = ironElapsed * 100 / totalTime;

            if (ironElapsed >= totalTime)
            {


                int fuelCost = 10 + (ironSpeed.Value - 1);

                if (machine.ConsumeFuel(fuelCost))
                {
                    machine.AddIron();
                    lblIron.Text = $"Iron: {machine.IronStorage}";
                    lblFuelDisplay.Text = $"{machine.Fuel}";
                }
                else
                {
                    StopMining();
                    MessageBox.Show("Недостаточно топлива!", "Ore Miner",
        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }

                ironElapsed = 0;
                ironProgress.Value = 0;
            }
        }

        private void CopperTimer_Tick(object sender, EventArgs e)
        {
            if (machine.CopperStorageFull)
            {
                copperTimer.Stop();
                return;
            }
            copperElapsed += 100;

            int totalTime = GetMiningTime(copperSpeed.Value) * 1000;

            copperProgress.Value = copperElapsed * 100 / totalTime;

            if (copperElapsed >= totalTime)
            {
                int fuelCost = 10 + (copperSpeed.Value - 1);

                if (machine.ConsumeFuel(fuelCost))
                {
                    machine.AddCopper();
                    lblCopper.Text = $"Copper: {machine.CopperStorage}";
                    lblFuelDisplay.Text = $"{machine.Fuel}";
                }
                else
                {
                    StopMining();
                    MessageBox.Show("Недостаточно топлива!", "Ore Miner",
        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }

                copperElapsed = 0;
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

        private void Refuel_Click(object sender, EventArgs e)
        {
            machine.AddFuel(200);
            lblFuelDisplay.Text = $"{machine.Fuel}";
        }

        private void Transport_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Посылка отправлена!", "Ore Miner",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void OreMinerWindow_Load(object sender, EventArgs e)
        {

        }
    }
}