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
        
        private int processingProgress = 0;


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


            
            processingTimer2.Interval = 100;
            processingTimer2.Tick += ProcessingTimer2_Tick;

            progressBar1.Minimum = 0;
            //progressBar1.Maximum = 100;
            progressBar1.Value = 0;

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
            if (crusher.RawOre > 0 && crusher.Fuel > 0)
            {
                processingProgress = 0;
                progressBar1.Value = 0;
                processingTimer2.Start();
                lblStatus.Text = "Running";
            }
        }

        private void btnStop_Click(object sender, EventArgs e)
        {
            processingTimer2.Stop();
            processingProgress = 0;
            progressBar1.Value = 0;
            lblStatus.Text = "Stopped";
        }


        //private void ProcessingTimer2_Tick(object sender, EventArgs e)
        //{
        //    processingProgress++;// Increment the processing progress
        //    progressBar1.Value = processingProgress; // Update the progress bar value

        //    if (processingProgress >= 50) // Check if the processing progress has reached the threshold
        //    {
        //        crusher.ProcessOre(); // Call the ProcessOre method of the crusher to process the ore
        //        UpdateFuelLeds();
        //        lblRawOre.Text = $"Raw Ore: {crusher.OreType} ({crusher.RawOre})"; // Update the label to show the current raw ore amount
        //        lblProcessedOre.Text = $"Processed Ore: {crusher.ProcessedOre} ({crusher.ProcessedOreType})"; // Update the label to show the current processed ore amount

        //        processingProgress = 0; // Reset the processing progress
        //        progressBar1.Value = 0; // Reset the progress bar value

        //        if (crusher.RawOre <= 0 || crusher.Fuel <= 0) // Check if the crusher has run out of raw ore or fuel
        //        {
        //            processingTimer2.Stop(); // Stop the processing timer
        //            lblStatus.Text = "Stopped"; // Update the status label to indicate that processing has stopped  
        //        }
        //    }
        //}


        private void ProcessingTimer2_Tick(object sender, EventArgs e)
        {
            processingProgress++;
            progressBar1.Value = processingProgress;

            int cycleTime = 50;
            double fuelCost = 1;

            switch (trackSpeed.Value)
            {
                case 0:
                    cycleTime = 100;
                    fuelCost = 0.5;
                    break;

                case 1:
                    cycleTime = 50;
                    fuelCost = 1;
                    break;

                case 2:
                    cycleTime = 20;
                    fuelCost = 2;
                    break;
            }

            progressBar1.Maximum = cycleTime;

            if (processingProgress >= cycleTime)
            {
                crusher.ProcessOre(fuelCost);
                UpdateFuelLeds();

                lblRawOre.Text = $"Raw Ore: {crusher.OreType} ({crusher.RawOre})";
                lblProcessedOre.Text = $"Processed Ore: {crusher.ProcessedOre} ({crusher.ProcessedOreType})";

                processingProgress = 0;
                progressBar1.Value = 0;

                if (crusher.RawOre <= 0 || crusher.Fuel < fuelCost)
                {
                    processingTimer2.Stop();
                    lblStatus.Text = "Stopped";
                }
            }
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
