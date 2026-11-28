using IndustrialLab.Machines;
using System;
using System.Windows.Forms;

namespace PolygonTraining2.IndustrialLab.UI
{
    public partial class OreWasherWindow : Form
    {
        private OreWasher machine;

        public OreWasherWindow(OreWasher machine)
        {
            InitializeComponent();

            this.machine = machine;
        }



    }
}