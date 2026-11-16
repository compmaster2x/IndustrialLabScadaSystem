using IndustrialLab.Machines;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PolygonTraining2.IndustrialLab.UI
{
    public partial class ReformerWindow : Form
    {
        private Reformer reformer;
        public ReformerWindow()
        {
            InitializeComponent();

            
        }

        public ReformerWindow(Reformer reformer)
        {
            InitializeComponent();
            this.reformer = reformer;

            workTimer.Interval = 1000;
            workTimer.Tick += (s, e) => reformer_work();
        }

        private void chart1_Click(object sender, EventArgs e)
        {

        }


        private void btnStart_Click(object sender, EventArgs e)
        {
            reformer.Start();
            label2.Text = "Active";
            label3.Text = "Processing bottles...";
            if (reformer.AutoMode)
                workTimer.Start();
        }


        private void btnStop_Click(object sender, EventArgs e)
        {
            reformer.Stop();
            label2.Text = "Inactive";
            label3.Text = "Waiting for bottles...";
            workTimer.Stop();
        }

        private void reformer_work()
        {
            if (reformer.PowerOn && reformer.AutoMode)
            {
                p1.BackColor = Color.Blue;
                p2.BackColor = Color.Blue;
                p3.BackColor = Color.Blue;
                p4.BackColor = Color.Blue;
                p5.BackColor = Color.Blue;

                reformer.NextStep((int)blowTime.Value, (int)changeTime.Value);

                switch (reformer.CurrentStep)
                {
                    case 1: p1.BackColor = Color.Red; break;
                    case 2: p2.BackColor = Color.Red; break;
                    case 3: p3.BackColor = Color.Red; break;
                    case 4: p4.BackColor = Color.Red; break;
                    case 5: p5.BackColor = Color.Red; break;
                }
            }
        }


        private void button5_Click(object sender, EventArgs e)
        {
            reformer.AutoMode = !reformer.AutoMode;

            if (reformer.AutoMode)
                label12.Text = "Auto";
            else
                label12.Text = "Manual";
        }






    }
}
