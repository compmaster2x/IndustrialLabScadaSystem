
using IndustrialLab.Machines;
using PolygonTraining2.IndustrialLab.Machines;
using PolygonTraining2.IndustrialLab.UI;
using System.Drawing;
using System.Windows.Forms.DataVisualization.Charting;
using RollingMillMachine = IndustrialLab.Machines.RollingMill;

namespace PolygonTraining2
{
    public partial class mainForm : Form
    {
        private int furnaceCount = 0;
        private int crusherCount = 0;
        private int reformerCount = 0;
        private List<Reformer> reformers = new List<Reformer>(); //список дл€ хранени€ всех экземпл€ров Reformer
        private List<OreMiner> oreMiners = new List<OreMiner>();
        private List<Crusher> crushers = new List<Crusher>();
        private List<Furnace> furnaces = new List<Furnace>();

        private System.Windows.Forms.Timer machineTimer = new System.Windows.Forms.Timer();

        public mainForm()
        {
            InitializeComponent();

            machineTimer.Interval = 1000;
            machineTimer.Tick += MachineTimer_Tick;
            machineTimer.Start();

        }

        private void equipmentList_MouseDown(object sender, MouseEventArgs e) // Event handler for mouse down on the equipment list
        {
            if (equipmentList.SelectedItem != null) // Check if an item is selected in the equipment list
            {
                equipmentList.DoDragDrop( // Start a drag-and-drop operation with the selected item
                    equipmentList.SelectedItem, // The data to be dragged (the selected item)
                    DragDropEffects.Copy // The allowed effect for the drag-and-drop operation (copy in this case)
                );
            }
        }

        private void mainWorkspace_DragEnter(object sender, DragEventArgs e) // Event handler for drag enter on the main workspace
        {
            e.Effect = DragDropEffects.Copy; // Set the effect to copy when an item is dragged into the main workspace
        }

        private void mainWorkspace_DragDrop(object sender, DragEventArgs e) // Event handler for drag drop on the main workspace
        {
            if (e.Data.GetDataPresent(typeof(string))) // Check if the dragged data is of type string
            {
                string equipment = (string)e.Data.GetData(typeof(string)); // Get the dragged equipment name

                if (equipment == "Furnace") // Check if the dragged equipment is a furnace
                {
                    Furnace furnace = new Furnace($"Furnace {furnaceCount:00}"); // Create a new furnace instance with a unique name based on the count
                    furnaces.Add(furnace);
                    furnaceCount++; // Increment the furnace count

                    MachineView furnaceView = new MachineView(furnace); // Create a new MachineView for the furnace

                    Point location = mainWorkspace.PointToClient(new Point(e.X, e.Y)); // Convert the drop point from screen coordinates to client coordinates of the main workspace

                    furnaceView.Location = location; // Set the location of the furnace view to the drop point

                    mainWorkspace.Controls.Add(furnaceView); // Add the furnace view to the main workspace controls
                    furnaceView.BringToFront(); // Bring the furnace view to the front of the main workspace controls
                }
                else if (equipment == "Crusher")
                {
                    crusherCount++;

                    Crusher crusher = new Crusher($"Crusher {crusherCount:00}");
                    crushers.Add(crusher);

                    MachineView crusherView = new MachineView(crusher);

                    Point location = mainWorkspace.PointToClient(new Point(e.X, e.Y));

                    crusherView.Location = location;

                    mainWorkspace.Controls.Add(crusherView);
                    crusherView.BringToFront();
                }
                else if (equipment == "Reformer")
                {
                    reformerCount++;

                    Reformer reformer = new Reformer();
                    reformers.Add(reformer); //добавл€ем новый экземпл€р Reformer в список reformers    

                    MachineView reformerView = new MachineView(reformer);

                    Point location = mainWorkspace.PointToClient(new Point(e.X, e.Y));

                    reformerView.Location = location;

                    mainWorkspace.Controls.Add(reformerView);
                    reformerView.BringToFront();
                }

                else if (equipment == "RollingMill")
                {
                    RollingMillMachine rollingMill = new RollingMillMachine();

                    MachineView rollingMillView = new MachineView(rollingMill); //создать новый MachineView дл€ RollingMill

                    Point location = mainWorkspace.PointToClient(new Point(e.X, e.Y)); //получить координаты точки, где был сброшен объект, в координатах клиента mainWorkspace

                    rollingMillView.Location = location; //установить местоположение rollingMillView в точку сброса

                    mainWorkspace.Controls.Add(rollingMillView); //добавить rollingMillView в коллекцию Controls mainWorkspace
                    rollingMillView.BringToFront(); //переместить rollingMillView на передний план в коллекции Controls mainWorkspace
                    
                }
                else if (equipment == "Ore Miner")
                {
                    OreMiner oreMiner = new OreMiner();

                    oreMiners.Add(oreMiner);

                    MachineView oreMinerView = new MachineView(oreMiner);

                    Point location = mainWorkspace.PointToClient(new Point(e.X, e.Y));

                    oreMinerView.Location = location;

                    mainWorkspace.Controls.Add(oreMinerView);
                    oreMinerView.BringToFront();
                }

                else if (equipment == "Smelter")
                {
                    OreSmelter smelter = new OreSmelter("Ore Smelter");

                    MachineView smelterView = new MachineView(smelter);

                    Point location = mainWorkspace.PointToClient(new Point(e.X, e.Y));

                    smelterView.Location = location;

                    mainWorkspace.Controls.Add(smelterView);
                    smelterView.BringToFront();
                }

                else if (equipment == "Ore Washer")
                {
                    OreWasher oreWasher = new OreWasher();

                    MachineView oreWasherView = new MachineView(oreWasher);

                    Point location = mainWorkspace.PointToClient(new Point(e.X, e.Y));

                    oreWasherView.Location = location;

                    mainWorkspace.Controls.Add(oreWasherView);
                    oreWasherView.BringToFront();
                }

                else if (equipment == "Storage")
                {
                    Storage storage = new Storage();

                    MachineView storageView = new MachineView(storage);

                    Point location = mainWorkspace.PointToClient(new Point(e.X, e.Y));

                    storageView.Location = location;

                    mainWorkspace.Controls.Add(storageView);
                    storageView.BringToFront();
                }


            }

        }


        private void MachineTimer_Tick(object sender, EventArgs e)
        {
            foreach (Reformer reformer in reformers)
            {
                if (reformer.PowerOn && reformer.AutoMode)
                {
                    reformer.NextStep();
                }
            }

            foreach (OreMiner oreminer in oreMiners)
            {
                if (oreminer.IsRunning )
                {
                    oreminer.Update();
                }
            }

            foreach (Crusher crusher in crushers)
            {
                crusher.Update();
            }

            foreach (Furnace furnace in furnaces)
            {
                furnace.Update();
            }

        }

        private void equipmentList_SelectedIndexChanged(object sender, EventArgs e)
        {

        }



    }
}


//checkpoint62