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
        private bool isDragging = false;
        private Point dragStartPoint;
        private Point controlStartPoint;
        private Panel outputPort;
        private Panel inputPort;
        public Machine AssociatedMachine => machine;
        public Func<OreWasher> GetConnectedWasher { get; set; }
        public event EventHandler OutputPortClicked;
        public event EventHandler InputPortClicked;
        public MachineView()
        {
            InitializeComponent();
        }

        public MachineView(Machine machine) // Constructor that takes a Machine object as a parameter
        {
            InitializeComponent();
            CreateOutputPort();
            CreateInputPort();
            inputPort.Click += InputPort_Click;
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

            this.MouseDown += MachineView_MouseDown;
            this.MouseMove += MachineView_MouseMove;
            this.MouseUp += MachineView_MouseUp;

            lblName.MouseDown += MachineView_MouseDown;
            lblName.MouseMove += MachineView_MouseMove;
            lblName.MouseUp += MachineView_MouseUp;

            lblStatus.MouseDown += MachineView_MouseDown;
            lblStatus.MouseMove += MachineView_MouseMove;
            lblStatus.MouseUp += MachineView_MouseUp;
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
                OreMinerWindow window =
    new OreMinerWindow(oreMiner, GetConnectedWasher);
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

        private void MachineView_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                isDragging = true;
                dragStartPoint = Cursor.Position;
                controlStartPoint = this.Location;
            }
        }

        private void MachineView_MouseMove(object sender, MouseEventArgs e)
        {
            if (isDragging)
            {
                int deltaX = Cursor.Position.X - dragStartPoint.X;
                int deltaY = Cursor.Position.Y - dragStartPoint.Y;

                this.Location = new Point(
                    controlStartPoint.X + deltaX,
                    controlStartPoint.Y + deltaY
                );
            }
        }

        private void MachineView_MouseUp(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                isDragging = false;
            }
        }

        private void CreateOutputPort()
        {
            outputPort = new Panel();

            outputPort.Size = new Size(14, 14);
            outputPort.BackColor = Color.Orange;
            outputPort.Cursor = Cursors.Hand;

            outputPort.Location = new Point(
                this.ClientSize.Width - outputPort.Width,
                (this.ClientSize.Height - outputPort.Height) / 2
            );

            outputPort.Anchor = AnchorStyles.Top | AnchorStyles.Right;

            outputPort.Region = new Region(
                new Rectangle(0, 0, outputPort.Width, outputPort.Height)
            );

            outputPort.Click += OutputPort_Click;

            this.Controls.Add(outputPort);
            outputPort.BringToFront();
        }

        private void CreateInputPort()
        {
            inputPort = new Panel(); //добавляем на панель

            inputPort.Size = new Size(14, 14); //размер порта
            inputPort.BackColor = Color.LimeGreen; //цвет порта
            inputPort.Cursor = Cursors.Hand; 

            inputPort.Location = new Point(
                0,
                (this.ClientSize.Height - inputPort.Height) / 2
            );

            inputPort.Anchor = AnchorStyles.Top | AnchorStyles.Left;

            inputPort.Region = new Region(
                new Rectangle(0, 0, inputPort.Width, inputPort.Height)
            );

            this.Controls.Add(inputPort);
            inputPort.BringToFront();
        }

        public Point OutputPortCenter => new Point( //создаем точку выхода трубы
    outputPort.Left + outputPort.Width / 2,
    outputPort.Top + outputPort.Height / 2
        );

        public Point InputPortCenter => new Point(
    inputPort.Left + inputPort.Width / 2,
    inputPort.Top + inputPort.Height / 2
);

        private void OutputPort_Click(object sender, EventArgs e)
        {
            OutputPortClicked?.Invoke(this, EventArgs.Empty);
        }

        private void InputPort_Click(object sender, EventArgs e)
        {
            InputPortClicked?.Invoke(this, EventArgs.Empty);
        }

        private void MachineView_Load(object sender, EventArgs e)
        {

        }
    }
}
