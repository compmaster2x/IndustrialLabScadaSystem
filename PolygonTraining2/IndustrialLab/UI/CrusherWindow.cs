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
using IndustrialLab.Machines;
namespace PolygonTraining2.IndustrialLab.UI
{
    public partial class CrusherWindow : Form
    {
        private Crusher crusher;

        public CrusherWindow(Crusher crusher)
        {
            InitializeComponent();
            this.crusher = crusher;
        }
    }
}
