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
            UpdateFuelLeds();
            cmbOreType.Items.Add("Iron Ore");
            cmbOreType.Items.Add("Copper Ore");
            cmbOreType.Items.Add("Gold Ore");
            cmbOreType.Items.Add("Coal");
            btnTransport.Click += btnTransport_Click;
            cmbOreType.SelectedItem = crusher.OreType;
            lblRawOre.Text = $"Raw Ore: {crusher.OreType} ({crusher.RawOre})";
            trackSpeed.Value = crusher.SpeedMode; // Set the trackSpeed value based on the crusher's SpeedMode

            lblProcessedOre.Text = $"Processed Ore: {crusher.ProcessedOre} ({crusher.ProcessedOreType})";// Set the label to show the current processed ore amount

            lblSpeed.Text = trackSpeed.Value == 0 ? "ECO" :
                            trackSpeed.Value == 1 ? "NORMAL" : "TURBO"; // Set the label to show the current speed mode based on the trackSpeed value


            processingTimer2.Interval = 500;
            processingTimer2.Tick += ProcessingTimer2_Tick;

            processingTimer2.Start();

            progressBar1.Minimum = 0;

            progressBar1.Maximum = 100;
            progressBar1.Value = crusher.ProcessingProgress;

            btnStart.Click += btnStart_Click;
            btnStop.Click += btnStop_Click;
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
            if (crusher.ProcessedOre > 0)
            {
                cmbOreType.SelectedItem = crusher.OreType;
                return;
            }

            crusher.OreType = cmbOreType.SelectedItem.ToString();

            lblRawOre.Text = $"Raw Ore: {crusher.OreType}";
        }

        private void btnStart_Click(object sender, EventArgs e)
        {
            crusher.StartProcessing();
            processingTimer2.Start();

            lblStatus.Text = "Running";
        }

        private void btnStop_Click(object sender, EventArgs e)
        {
            crusher.StopProcessing();
            lblStatus.Text = "Stopped";
        }


        private void ProcessingTimer2_Tick(object sender, EventArgs e)
        {
            progressBar1.Maximum = 100; //макс знач прог бара
            progressBar1.Value = crusher.ProcessingProgress; // обновляем пб на основе процпрога

            lblRawOre.Text = $"Raw Ore: {crusher.OreType} ({crusher.RawOre})"; // обновить лбл с типом и сырой рудой
            lblProcessedOre.Text = $"Processed Ore: {crusher.ProcessedOre} ({crusher.ProcessedOreType})";

            UpdateFuelLeds(); //обнова топлива

            lblStatus.Text = crusher.IsProcessing ? "Running" : "Stopped"; // обнова статуса
        }

        private void UpdateFuelLeds()
        {
            int activeLeds = (int)(crusher.Fuel / 10); // Calculate the number of active LEDs based on the fuel level (assuming each LED represents 10 units of fuel)

            for (int i = 0; i < fuelLeds.Length; i++) // Loop through each LED panel
            {
                if (i < activeLeds) // If the current index is less than the number of active LEDs
                    fuelLeds[i].BackColor = Color.LimeGreen; // Set the LED color to green to indicate active fuel
                else
                    fuelLeds[i].BackColor = Color.Gray;     // Set the LED color to gray to indicate inactive fuel
            }
        }

        private void btnTransport_Click(object sender, EventArgs e)
        {
            crusher.ProcessedOre = 0;
            crusher.ProcessedOreType = "";

            lblProcessedOre.Text = "Processed Ore: 0";

            cmbOreType.Enabled = true;
        }

        private void trackSpeed_Scroll(object sender, EventArgs e)
        {
            crusher.SpeedMode = trackSpeed.Value; // Update the crusher's SpeedMode based on the trackSpeed value
            switch (trackSpeed.Value)
            {
                case 0:
                    lblSpeed.Text = "ECO";
                    break;

                case 1:
                    lblSpeed.Text = "NORMAL";
                    break;

                case 2:
                    lblSpeed.Text = "TURBO";
                    break;
            }
        }




    }
}
