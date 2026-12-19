
using IndustrialLab.Machines;
using PolygonTraining2.IndustrialLab.Machines;
using PolygonTraining2.IndustrialLab.UI;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;
using RollingMillMachine = IndustrialLab.Machines.RollingMill;

namespace PolygonTraining2
{
    public partial class mainForm : Form
    {
        private int furnaceCount = 0;
        private int crusherCount = 0;
        private int reformerCount = 0;

        private List<Reformer> reformers = new List<Reformer>();
        private List<OreMiner> oreMiners = new List<OreMiner>();
        private List<Crusher> crushers = new List<Crusher>();
        private List<Furnace> furnaces = new List<Furnace>();

        private bool isDrawingPipe = false;
        private Point pipeStartPoint;
        private Point pipeCurrentPoint;
        private bool horizontalFirst;
        private bool directionSelected = false;

        private System.Windows.Forms.Timer machineTimer =
            new System.Windows.Forms.Timer();

        private List<Point> fixedPipePoints = new List<Point>();
        private List<List<Point>> completedPipes = new List<List<Point>>();
        private MachineView pipeSourceView;


        public mainForm()
        {
            InitializeComponent();

            machineTimer.Interval = 1000;
            machineTimer.Tick += MachineTimer_Tick;
            machineTimer.Start();

            mainWorkspace.Paint += MainWorkspace_Paint;
            mainWorkspace.MouseMove += MainWorkspace_MouseMove;
            mainWorkspace.MouseDown += MainWorkspace_MouseDown;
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
                string equipment =
                    (string)e.Data.GetData(typeof(string));

                if (equipment == "Furnace")
                {
                    Furnace furnace =
                        new Furnace($"Furnace {furnaceCount:00}");

                    furnaces.Add(furnace);
                    furnaceCount++;

                    MachineView furnaceView = new MachineView(furnace);

                    Point location = mainWorkspace.PointToClient(
                        new Point(e.X, e.Y)
                    );

                    furnaceView.Location = location;

                    mainWorkspace.Controls.Add(furnaceView);
                    ConfigureMachineView(furnaceView);
                    furnaceView.BringToFront();
                }
                else if (equipment == "Crusher")
                {
                    crusherCount++;

                    Crusher crusher =
                        new Crusher($"Crusher {crusherCount:00}");

                    crushers.Add(crusher);

                    MachineView crusherView = new MachineView(crusher);

                    Point location = mainWorkspace.PointToClient(
                        new Point(e.X, e.Y)
                    );

                    crusherView.Location = location;

                    mainWorkspace.Controls.Add(crusherView);
                    ConfigureMachineView(crusherView);
                    crusherView.BringToFront();
                }
                else if (equipment == "Reformer")
                {
                    reformerCount++;

                    Reformer reformer = new Reformer();
                    reformers.Add(reformer);

                    MachineView reformerView = new MachineView(reformer);

                    Point location = mainWorkspace.PointToClient(
                        new Point(e.X, e.Y)
                    );

                    reformerView.Location = location;

                    mainWorkspace.Controls.Add(reformerView);
                    ConfigureMachineView(reformerView);
                    reformerView.BringToFront();
                }
                else if (equipment == "RollingMill")
                {
                    RollingMillMachine rollingMill =
                        new RollingMillMachine();

                    MachineView rollingMillView =
                        new MachineView(rollingMill);

                    Point location = mainWorkspace.PointToClient(
                        new Point(e.X, e.Y)
                    );

                    rollingMillView.Location = location;

                    mainWorkspace.Controls.Add(rollingMillView);
                    ConfigureMachineView(rollingMillView);
                    rollingMillView.BringToFront();
                }
                else if (equipment == "Ore Miner")
                {
                    OreMiner oreMiner = new OreMiner();

                    oreMiners.Add(oreMiner);

                    MachineView oreMinerView = new MachineView(oreMiner);

                    Point location = mainWorkspace.PointToClient(
                        new Point(e.X, e.Y)
                    );

                    oreMinerView.Location = location;

                    mainWorkspace.Controls.Add(oreMinerView);
                    ConfigureMachineView(oreMinerView);
                    oreMinerView.BringToFront();
                }
                else if (equipment == "Smelter")
                {
                    OreSmelter smelter =
                        new OreSmelter("Ore Smelter");

                    MachineView smelterView = new MachineView(smelter);

                    Point location = mainWorkspace.PointToClient(
                        new Point(e.X, e.Y)
                    );

                    smelterView.Location = location;

                    mainWorkspace.Controls.Add(smelterView);
                    ConfigureMachineView(smelterView);
                    smelterView.BringToFront();
                }
                else if (equipment == "Ore Washer")
                {
                    OreWasher oreWasher = new OreWasher();

                    MachineView oreWasherView = new MachineView(oreWasher);

                    Point location = mainWorkspace.PointToClient(
                        new Point(e.X, e.Y)
                    );

                    oreWasherView.Location = location;

                    mainWorkspace.Controls.Add(oreWasherView);
                    ConfigureMachineView(oreWasherView);
                    oreWasherView.BringToFront();
                }
                else if (equipment == "Storage")
                {
                    Storage storage = new Storage();

                    MachineView storageView = new MachineView(storage);

                    Point location = mainWorkspace.PointToClient(
                        new Point(e.X, e.Y)
                    );

                    storageView.Location = location;

                    mainWorkspace.Controls.Add(storageView);
                    ConfigureMachineView(storageView);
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
                if (oreminer.IsRunning)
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

        private void MachineView_OutputPortClicked(object sender, EventArgs e)
        {
            horizontalFirst = false;

            MachineView view = (MachineView)sender;
            pipeSourceView = view;
            pipeStartPoint = mainWorkspace.PointToClient(
                view.PointToScreen(view.OutputPortCenter)
            );

            pipeCurrentPoint = pipeStartPoint;

            fixedPipePoints.Clear();
            fixedPipePoints.Add(pipeStartPoint);

            isDrawingPipe = true;
            directionSelected = false;

            
            mainWorkspace.Invalidate();
        }

        private void MainWorkspace_MouseMove(object sender, MouseEventArgs e)
        {
            if (!isDrawingPipe) return;

            int dx = Math.Abs(e.X - pipeStartPoint.X);
            int dy = Math.Abs(e.Y - pipeStartPoint.Y);

            if (dx <= 14 && dy <= 14)
            {
                directionSelected = false;
            }
            else if (!directionSelected)
            {
                horizontalFirst = dx >= dy;
                directionSelected = true;
            }

            pipeCurrentPoint = e.Location;

            mainWorkspace.Invalidate();
        }

        private void MainWorkspace_Paint(object sender, PaintEventArgs e)
        {
            using (Pen pipePen = new Pen(Color.Black, 3))
            {

                foreach (List<Point> pipe in completedPipes)
                {
                    for (int i = 1; i < pipe.Count; i++)
                    {
                        e.Graphics.DrawLine(
                            pipePen,
                            pipe[i - 1],
                            pipe[i]
                        );
                    }
                }
                for (int i = 1; i < fixedPipePoints.Count; i++)
                {
                    e.Graphics.DrawLine(
                        pipePen,
                        fixedPipePoints[i - 1],
                        fixedPipePoints[i]
                    );
                }

                if (!isDrawingPipe) return;

                Point bendPoint = horizontalFirst
                    ? new Point(pipeCurrentPoint.X, pipeStartPoint.Y)
                    : new Point(pipeStartPoint.X, pipeCurrentPoint.Y);

                e.Graphics.DrawLine(pipePen, pipeStartPoint, bendPoint);
                e.Graphics.DrawLine(pipePen, bendPoint, pipeCurrentPoint);
            }
        }

        private void MainWorkspace_MouseDown(object sender, MouseEventArgs e)
        {
            if (!isDrawingPipe || e.Button != MouseButtons.Left) return;

            pipeCurrentPoint = e.Location;

            if (!directionSelected || pipeCurrentPoint == pipeStartPoint)
                return;

            Point bendPoint = horizontalFirst
                ? new Point(pipeCurrentPoint.X, pipeStartPoint.Y)
                : new Point(pipeStartPoint.X, pipeCurrentPoint.Y);

            if (bendPoint != fixedPipePoints[fixedPipePoints.Count - 1])
                fixedPipePoints.Add(bendPoint);

            fixedPipePoints.Add(pipeCurrentPoint);

            pipeStartPoint = pipeCurrentPoint;
            pipeCurrentPoint = pipeStartPoint;

            directionSelected = false;
            horizontalFirst = false;

            mainWorkspace.Invalidate();
        }

        private void ConfigureMachineView(MachineView view)
        {
            view.OutputPortClicked += MachineView_OutputPortClicked;
            view.InputPortClicked += MachineView_InputPortClicked;
            
        }


        private void MachineView_InputPortClicked(object sender, EventArgs e)
        {
            if (!isDrawingPipe)
                return;

            MachineView targetView = (MachineView)sender;

            // Запрещаем соединение машины с самой собой
            if (targetView == pipeSourceView)
                return;

            Point targetPoint = mainWorkspace.PointToClient(
                targetView.PointToScreen(targetView.InputPortCenter)
            );

            Point lastPoint = fixedPipePoints[fixedPipePoints.Count - 1];

            // Стандартная точка входа — за 24 пикселя до порта
            int entryX = targetPoint.X - 24;

            // Проверяем направление последнего сегмента
            if (fixedPipePoints.Count >= 2)
            {
                Point previousPoint = fixedPipePoints[fixedPipePoints.Count - 2];

                bool lastSegmentVertical = previousPoint.X == lastPoint.X;

                // Если вертикальный участок уже левее точки входа,
                // продолжаем его без дополнительного поворота
                if (lastSegmentVertical && lastPoint.X <= entryX)
                {
                    entryX = lastPoint.X;
                }
            }

            // Подводим трубу к точке входа
            Point approachPoint = new Point(entryX, lastPoint.Y);

            if (approachPoint != lastPoint)
                fixedPipePoints.Add(approachPoint);

            // Выравниваемся по высоте входного порта
            Point entryPoint = new Point(entryX, targetPoint.Y);

            if (entryPoint != approachPoint)
                fixedPipePoints.Add(entryPoint);

            // Последний участок всегда горизонтальный
            if (targetPoint != entryPoint)
                fixedPipePoints.Add(targetPoint);

            completedPipes.Add(new List<Point>(fixedPipePoints));

            fixedPipePoints.Clear();

            isDrawingPipe = false;
            directionSelected = false;
            pipeSourceView = null;

            mainWorkspace.Invalidate();
        }

        private void equipmentList_SelectedIndexChanged(object sender, EventArgs e)
        {
        }
    }
}

//checkpoint c69