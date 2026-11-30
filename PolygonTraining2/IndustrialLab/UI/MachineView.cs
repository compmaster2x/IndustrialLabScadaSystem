using IndustrialLab.Machines;
using PolygonTraining2.IndustrialLab.Machines;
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
    public partial class MachineView : UserControl
    {
        private Machine machine; // Reference to the associated machine
        public MachineView()
        {
            InitializeComponent();
        }

        public MachineView(Machine machine) // Constructor that takes a Machine object as a parameter
        {
            InitializeComponent();

            this.machine = machine; // Store the reference to the associated machine
            machine.StatusChanged += Machine_StatusChanged;
            lblName.Text = machine.Name;
            lblStatus.Text = machine.Status;
            if (machine is RollingMill)
            {
                this.BackColor = Color.DarkGoldenrod;
            }
            this.DoubleClick += MachineView_DoubleClick; // Subscribe to the DoubleClick event of the MachineView control
            lblName.DoubleClick += MachineView_DoubleClick;
            lblStatus.DoubleClick += MachineView_DoubleClick;
        }


        private void MachineView_DoubleClick(object sender, EventArgs e)
        {

            if (machine is Furnace furnace)
            {
                FurnaceWindow window = new FurnaceWindow(furnace); // Create a new FurnaceWindow and pass the associated furnace to it
                window.Show();
            }
            else if (machine is Crusher crusher)
            {
                CrusherWindow window = new CrusherWindow(crusher);
                window.Show();
            }
            else if (machine is Reformer reformer)
            {


                ReformerWindow window = new ReformerWindow(reformer);



                window.Show();
            }

            else if (machine is RollingMill rollingMill)
            {
                RollingMillWindow window = new RollingMillWindow(rollingMill);
                window.Show();
            }

            else if (machine is OreMiner oreMiner)
            {
                OreMinerWindow window = new OreMinerWindow(oreMiner);
                window.Show();
            }

            else if (machine is OreSmelter smelter)
            {
                OreSmelterWindow window = new OreSmelterWindow(smelter);
                window.Show();
            }
            else if (machine is OreWasher oreWasher)
            {
                OreWasherWindow window = new OreWasherWindow(oreWasher);
                window.Show();
            }

            else if (machine is Storage storage)
            {
                StorageWindow window = new StorageWindow(storage);
                window.Show();
            }

        }


        private void Machine_StatusChanged(object sender, EventArgs e)
        {
            lblStatus.Text = machine.Status;
        }

        private void MachineView_Load(object sender, EventArgs e)
        {

        }
    }
}
