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
        }

        private void chart1_Click(object sender, EventArgs e)
        {

        }


        private void btnStart_Click(object sender, EventArgs e)
        {
            reformer.Start();
            label2.Text = "Active";
            label3.Text = "Processing bottles...";
        }


        private void btnStop_Click(object sender, EventArgs e)
        {
            reformer.Stop();
            label2.Text = "Inactive";
            label3.Text = "Waiting for bottles...";
        }



    }
}
