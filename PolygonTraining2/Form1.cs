
using IndustrialLab.Machines;
using PolygonTraining2.IndustrialLab.UI;



namespace PolygonTraining2
{
    public partial class mainForm : Form
    {
        private int furnaceCount = 0;

        public mainForm()
        {
            InitializeComponent();
            
        }

        private void equipmentList_MouseDown(object sender, MouseEventArgs e)
        {
            if (equipmentList.SelectedItem != null)
            {
                equipmentList.DoDragDrop(
                    equipmentList.SelectedItem,
                    DragDropEffects.Copy
                );
            }
        }

        private void mainWorkspace_DragEnter(object sender, DragEventArgs e)
        {
            e.Effect = DragDropEffects.Copy;
        }

        private void mainWorkspace_DragDrop(object sender, DragEventArgs e)
        {
            if (e.Data.GetDataPresent(typeof(string)))
            {
                string equipment = (string)e.Data.GetData(typeof(string));

                if (equipment == "Furnace")
                {
                    furnaceCount++;

                    Furnace furnace = new Furnace($"Furnace {furnaceCount:00}");

                    MachineView furnaceView = new MachineView(furnace);

                    Point location = mainWorkspace.PointToClient(new Point(e.X, e.Y));

                    furnaceView.Location = location;

                    mainWorkspace.Controls.Add(furnaceView);
                    furnaceView.BringToFront();
                }
            }
        }



    }
}
