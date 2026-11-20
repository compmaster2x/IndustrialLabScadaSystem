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
        }

        private void label4_Click(object sender, EventArgs e)
        {

        }
    }
}
