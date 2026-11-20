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
    public partial class RollingMillWindow : Form
    {
        public RollingMillWindow()
        {
            InitializeComponent();
        }

        private RollingMill machine;

        public RollingMillWindow(RollingMill machine)
        {
            InitializeComponent();

            this.machine = machine;
            pressureBar.Scroll += pressureBar_Scroll;
            thickTrack.Scroll += thickTrack_Scroll;
        }

        private void pressureBar_Scroll(object sender, EventArgs e)
        {
            label6.Text = pressureBar.Value + " bar";
        }

        private void thickTrack_Scroll(object sender, EventArgs e)
        {
            label7.Text = thickTrack.Value + " mm";
        }

        private void label4_Click(object sender, EventArgs e)
        {

        }
    }
}
