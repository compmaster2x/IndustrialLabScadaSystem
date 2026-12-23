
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
        private List<PipeConnection> completedPipes =
    new List<PipeConnection>();
        private MachineView pipeSourceView;
        private PipeConnection draggedPipe;
        private int draggedPipeStartIndex = -1;
        private int draggedPipeEndIndex = -1;
        private Point lastPipeDragPoint;
        private int draggedPipeStartCoordinate;

        private class PipeConnection
        {
            public MachineView SourceView { get; }
            public MachineView TargetView { get; }

            // Текущие координаты трубы
            public List<Point> Points { get; }

            // Исходная форма трубы, не изменяется при перемещении
            public List<Point> OriginalPoints { get; }

            public Point SourcePortPosition { get; set; }
            public Point TargetPortPosition { get; set; }

            public PipeConnection(
                MachineView sourceView,
                MachineView targetView,
                List<Point> points,
                Point sourcePortPosition,
                Point targetPortPosition)
            {
                SourceView = sourceView;
                TargetView = targetView;

                Points = new List<Point>(points);
                OriginalPoints = new List<Point>(points);

                SourcePortPosition = sourcePortPosition;
                TargetPortPosition = targetPortPosition;
            }
        }


        public mainForm()
        {
            InitializeComponent();
            KeyPreview = true;
            KeyDown += MainForm_KeyDown;
            machineTimer.Interval = 1000;
            machineTimer.Tick += MachineTimer_Tick;
            machineTimer.Start();

            mainWorkspace.Paint += MainWorkspace_Paint;
            mainWorkspace.MouseMove += MainWorkspace_MouseMove;
            mainWorkspace.MouseDown += MainWorkspace_MouseDown;
            mainWorkspace.MouseUp += MainWorkspace_MouseUp;
        }

        // Отмена текущей прокладки трубы по Q
        private void MainForm_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode != Keys.Q || !isDrawingPipe)
                return;

            // Прерываем прокладку и очищаем временные точки
            isDrawingPipe = false;
            directionSelected = false;
            horizontalFirst = false;

            fixedPipePoints.Clear();

            // Сбрасываем выбранную исходную машину
            pipeSourceView = null;

            // Обновляем рабочую область
            mainWorkspace.Invalidate();

            e.Handled = true;
            e.SuppressKeyPress = true;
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
                    oreminer.Update();

                oreminer.UpdateTransfer();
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

            if (HasOutgoingConnection(view))
            {
                MessageBox.Show(
                    "This machine's output is already connected!",
                    "Pipe Connection",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );

                return;
            }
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

            

            if (draggedPipe != null)
            {
                MovePipeSegment(e.Location);
                return;
            }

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
            using (Pen pipePen = new Pen(Color.Black, 10))
            {

                foreach (PipeConnection pipe in completedPipes)
                {
                    for (int i = 1; i < pipe.Points.Count; i++)
                    {
                        e.Graphics.DrawLine(
                            pipePen,
                            pipe.Points[i - 1],
                            pipe.Points[i]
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
            if (e.Button != MouseButtons.Left) return;

            if (!isDrawingPipe)
            {
                TryStartPipeSegmentDrag(e.Location);
                return;
            }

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

        private bool TryStartPipeSegmentDrag(Point location)
        {
            PipeConnection selectedPipe = null;
            int selectedIndex = -1;

            int bestDistanceSquared = 12 * 12;

            foreach (PipeConnection pipe in completedPipes)
            {
                List<Point> points = pipe.Points;

                for (int i = 2; i < points.Count - 1; i++)
                {
                    Point a = points[i - 1];
                    Point b = points[i];

                    long distanceSquared;

                    if (a.Y == b.Y)
                    {
                        int nearestX = Math.Max(
                            Math.Min(a.X, b.X),
                            Math.Min(location.X, Math.Max(a.X, b.X))
                        );

                        long dx = location.X - nearestX;
                        long dy = location.Y - a.Y;

                        distanceSquared = dx * dx + dy * dy;
                    }
                    else if (a.X == b.X)
                    {
                        int nearestY = Math.Max(
                            Math.Min(a.Y, b.Y),
                            Math.Min(location.Y, Math.Max(a.Y, b.Y))
                        );

                        long dx = location.X - a.X;
                        long dy = location.Y - nearestY;

                        distanceSquared = dx * dx + dy * dy;
                    }
                    else
                    {
                        continue;
                    }

                    if (distanceSquared <= bestDistanceSquared)
                    {
                        bestDistanceSquared = (int)distanceSquared;
                        selectedPipe = pipe;
                        selectedIndex = i;
                    }
                }
            }

            if (selectedPipe == null)
                return false;

            List<Point> selectedPoints = selectedPipe.Points;

            bool horizontal =
                selectedPoints[selectedIndex - 1].Y ==
                selectedPoints[selectedIndex].Y;

            int startIndex = selectedIndex;
            int endIndex = selectedIndex;

            // Ищем начало всей прямой линии
            while (startIndex > 1)
            {
                Point a = selectedPoints[startIndex - 2];
                Point b = selectedPoints[startIndex - 1];

                bool sameDirection = horizontal
                    ? a.Y == b.Y
                    : a.X == b.X;

                if (!sameDirection)
                    break;

                startIndex--;
            }

            // Ищем конец всей прямой линии
            while (endIndex < selectedPoints.Count - 1)
            {
                Point a = selectedPoints[endIndex];
                Point b = selectedPoints[endIndex + 1];

                bool sameDirection = horizontal
                    ? a.Y == b.Y
                    : a.X == b.X;

                if (!sameDirection)
                    break;

                endIndex++;
            }

            // Не разрешаем двигать участок, доходящий до порта машины
            if (startIndex <= 1 || endIndex >= selectedPoints.Count - 1)
                return false;

            // Запоминаем исходную координату линии для ограничения перемещения
            draggedPipeStartCoordinate = horizontal
                ? selectedPoints[startIndex - 1].Y
                : selectedPoints[startIndex - 1].X;
            selectedPipe.OriginalPoints.Clear();
            selectedPipe.OriginalPoints.AddRange(selectedPipe.Points);

            selectedPipe.SourcePortPosition =
                GetPortPosition(selectedPipe.SourceView, true);

            selectedPipe.TargetPortPosition =
                GetPortPosition(selectedPipe.TargetView, false);

            draggedPipe = selectedPipe;
            draggedPipeStartIndex = startIndex;
            draggedPipeEndIndex = endIndex;
            lastPipeDragPoint = location;

            return true;
        }

        private void MovePipeSegment(Point location)
        {
            List<Point> points = draggedPipe.Points;
            List<Point> original = draggedPipe.OriginalPoints;

            int firstPoint = draggedPipeStartIndex - 1;
            int lastPoint = draggedPipeEndIndex;

            Point a = points[firstPoint];
            Point b = points[firstPoint + 1];

            if (a.Y == b.Y)
            {
                // Двигаем всю горизонтальную линию
                int requestedY = a.Y + location.Y - lastPipeDragPoint.Y;

                int newY = ClampPipeSegmentPosition(
                    draggedPipeStartCoordinate,
                    points[firstPoint - 1].Y,
                    points[lastPoint + 1].Y,
                    requestedY
                );

                int delta = newY - a.Y;

                for (int i = firstPoint; i <= lastPoint; i++)
                {
                    points[i] = new Point(points[i].X, newY);

                    original[i] = new Point(
                        original[i].X,
                        original[i].Y + delta
                    );
                }
            }
            else
            {
                // Двигаем всю вертикальную линию
                int requestedX = a.X + location.X - lastPipeDragPoint.X;

                int newX = ClampPipeSegmentPosition(
                    draggedPipeStartCoordinate,
                    points[firstPoint - 1].X,
                    points[lastPoint + 1].X,
                    requestedX
                );

                int delta = newX - a.X;

                for (int i = firstPoint; i <= lastPoint; i++)
                {
                    points[i] = new Point(newX, points[i].Y);

                    original[i] = new Point(
                        original[i].X + delta,
                        original[i].Y
                    );
                }
            }

            lastPipeDragPoint = location;

            mainWorkspace.Invalidate();
        }

        private int ClampPipeSegmentPosition(
    int startPosition,
    int firstAnchor,
    int secondAnchor,
    int requested)
        {
            int min = int.MinValue;
            int max = int.MaxValue;

            // Сохраняем исходное направление относительно первой точки
            if (startPosition > firstAnchor)
                min = Math.Max(min, firstAnchor);
            else if (startPosition < firstAnchor)
                max = Math.Min(max, firstAnchor);

            // Сохраняем исходное направление относительно второй точки
            if (startPosition > secondAnchor)
                min = Math.Max(min, secondAnchor);
            else if (startPosition < secondAnchor)
                max = Math.Min(max, secondAnchor);

            if (min > max)
                return startPosition;

            // Теперь разрешено точно совпасть с координатой соседней точки
            return Math.Max(min, Math.Min(max, requested));
        }

        private void MainWorkspace_MouseUp(object sender, MouseEventArgs e)
        {
            if (e.Button != MouseButtons.Left)
                return;

            // Объединяем прямые участки после завершения перемещения
            if (draggedPipe != null)
            {
                NormalizePipePoints(draggedPipe);
                mainWorkspace.Invalidate();
            }

            // Сбрасываем состояние перетаскивания
            draggedPipe = null;
            draggedPipeStartIndex = -1;
            draggedPipeEndIndex = -1;
        }

        private void ConfigureMachineView(MachineView view)
        {
            view.OutputPortClicked += MachineView_OutputPortClicked;
            view.InputPortClicked += MachineView_InputPortClicked;
            view.LocationChanged += MachineView_LocationChanged;

            view.GetConnectedWasher = () => GetConnectedWasher(view);
        }

        private OreWasher GetConnectedWasher(MachineView sourceView)
        {
            foreach (PipeConnection pipe in completedPipes)
            {
                if (pipe.SourceView == sourceView &&
                    pipe.TargetView.AssociatedMachine is OreWasher washer)
                {
                    return washer;
                }
            }

            return null;
        }

        private bool HasOutgoingConnection(MachineView view)
        {
            foreach (PipeConnection pipe in completedPipes)
            {
                if (pipe.SourceView == view)
                    return true;
            }

            return false;
        }

        private bool HasIncomingConnection(MachineView view)
        {
            foreach (PipeConnection pipe in completedPipes)
            {
                if (pipe.TargetView == view)
                    return true;
            }

            return false;
        }

        private bool CanConnect(Machine source, Machine target)
        {
            foreach (ResourceType outputResource in source.OutputResources)
            {
                foreach (ResourceType inputResource in target.InputResources)
                {
                    if (outputResource == inputResource)
                        return true;
                }
            }

            return false;
        }

        private Point GetPortPosition(MachineView view, bool isOutput)
        {
            Point portCenter = isOutput
                ? view.OutputPortCenter
                : view.InputPortCenter;

            return mainWorkspace.PointToClient(
                view.PointToScreen(portCenter)
            );
        }

        private void MachineView_LocationChanged(object sender, EventArgs e)
        {
            MachineView movedView = (MachineView)sender;

            foreach (PipeConnection pipe in completedPipes)
            {
                if (pipe.SourceView == movedView ||
                    pipe.TargetView == movedView)
                {
                    UpdatePipeConnection(pipe);
                }
            }

            mainWorkspace.Invalidate();
        }

        private void UpdatePipeConnection(PipeConnection pipe)
        {
            List<Point> original = pipe.OriginalPoints;
            List<Point> points = pipe.Points;

            if (original.Count < 2)
                return;

            Point newSource = GetPortPosition(pipe.SourceView, true);
            Point newTarget = GetPortPosition(pipe.TargetView, false);

            int sourceDeltaX =
                newSource.X - pipe.SourcePortPosition.X;

            int sourceDeltaY =
                newSource.Y - pipe.SourcePortPosition.Y;

            int targetDeltaX =
                newTarget.X - pipe.TargetPortPosition.X;

            int targetDeltaY =
                newTarget.Y - pipe.TargetPortPosition.Y;

            int totalHorizontal = 0;
            int totalVertical = 0;

            for (int i = 1; i < original.Count; i++)
            {
                totalHorizontal += Math.Abs(
                    original[i].X - original[i - 1].X
                );

                totalVertical += Math.Abs(
                    original[i].Y - original[i - 1].Y
                );
            }

            // Если исходная труба была горизонтальной,
            // но машины оказались на разной высоте
            if (totalVertical == 0 &&
                newSource.Y != newTarget.Y)
            {
                int middleX =
                    newSource.X + (newTarget.X - newSource.X) / 2;

                points.Clear();
                points.Add(newSource);
                points.Add(new Point(middleX, newSource.Y));
                points.Add(new Point(middleX, newTarget.Y));
                points.Add(newTarget);

                return;
            }

            // Если исходная труба была вертикальной,
            // но машины оказались на разной координате X
            if (totalHorizontal == 0 &&
                newSource.X != newTarget.X)
            {
                int middleY =
                    newSource.Y + (newTarget.Y - newSource.Y) / 2;

                points.Clear();
                points.Add(newSource);
                points.Add(new Point(newSource.X, middleY));
                points.Add(new Point(newTarget.X, middleY));
                points.Add(newTarget);

                return;
            }

            int horizontalProgress = 0;
            int verticalProgress = 0;

            points[0] = newSource;

            for (int i = 1; i < original.Count - 1; i++)
            {
                horizontalProgress += Math.Abs(
                    original[i].X - original[i - 1].X
                );

                verticalProgress += Math.Abs(
                    original[i].Y - original[i - 1].Y
                );

                double horizontalRatio = totalHorizontal == 0
                    ? 0
                    : (double)horizontalProgress / totalHorizontal;

                double verticalRatio = totalVertical == 0
                    ? 0
                    : (double)verticalProgress / totalVertical;

                int offsetX = (int)Math.Round(
                    sourceDeltaX +
                    (targetDeltaX - sourceDeltaX) * horizontalRatio
                );

                int offsetY = (int)Math.Round(
                    sourceDeltaY +
                    (targetDeltaY - sourceDeltaY) * verticalRatio
                );

                points[i] = new Point(
                    original[i].X + offsetX,
                    original[i].Y + offsetY
                );
            }

            points[points.Count - 1] = newTarget;
        }

        private void MachineView_InputPortClicked(object sender, EventArgs e)
        {
            if (!isDrawingPipe)
                return;

            MachineView targetView = (MachineView)sender;

            if (HasIncomingConnection(targetView))
            {
                MessageBox.Show(
                    "This machine's input is already connected!",
                    "Pipe Connection",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );

                return;
            }

            // Запрещаем соединение машины с самой собой
            if (targetView == pipeSourceView)
                return;

            if (!CanConnect(
                pipeSourceView.AssociatedMachine,
                targetView.AssociatedMachine))
            {
                MessageBox.Show(
                    "These machines cannot be connected!",
                    "Pipe Connection",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );

                return;
            }

            Point targetPoint = mainWorkspace.PointToClient(
                targetView.PointToScreen(targetView.InputPortCenter)
            );

            Point lastPoint = fixedPipePoints[fixedPipePoints.Count - 1];

            // Стандартная точка входа — за 24 пикселя до порта
            int entryX = targetPoint.X - 24;

            bool connectedOnExistingVertical = false;

            // Проверяем, можно ли использовать существующий вертикальный участок
            if (fixedPipePoints.Count >= 2)
            {
                int lastIndex = fixedPipePoints.Count - 1;

                Point previousPoint = fixedPipePoints[lastIndex - 1];

                bool lastSegmentVertical = previousPoint.X == lastPoint.X;

                if (lastSegmentVertical && lastPoint.X <= entryX)
                {
                    entryX = lastPoint.X;

                    bool targetIntersectsLastSegment =
                        targetPoint.Y >= Math.Min(previousPoint.Y, lastPoint.Y) &&
                        targetPoint.Y <= Math.Max(previousPoint.Y, lastPoint.Y);

                    if (targetIntersectsLastSegment)
                    {
                        Point shortenedPoint = new Point(
                            lastPoint.X,
                            targetPoint.Y
                        );

                        // Убираем лишнюю конечную точку вертикального участка
                        if (shortenedPoint == previousPoint)
                        {
                            fixedPipePoints.RemoveAt(lastIndex);
                            lastPoint = previousPoint;
                        }
                        else
                        {
                            fixedPipePoints[lastIndex] = shortenedPoint;
                            lastPoint = shortenedPoint;
                        }

                        connectedOnExistingVertical = true;
                    }
                }
            }

            // Если существующий вертикальный участок не подходит,
            // прокладываем трубу обычным способом
            if (!connectedOnExistingVertical)
            {
                Point approachPoint = new Point(entryX, lastPoint.Y);

                if (approachPoint != lastPoint)
                    fixedPipePoints.Add(approachPoint);

                Point entryPoint = new Point(entryX, targetPoint.Y);

                if (entryPoint != approachPoint)
                    fixedPipePoints.Add(entryPoint);
            }

            // Последний участок всегда горизонтальный
            if (targetPoint != fixedPipePoints[fixedPipePoints.Count - 1])
                fixedPipePoints.Add(targetPoint);

            completedPipes.Add(new PipeConnection(
                pipeSourceView,
                targetView,
                new List<Point>(fixedPipePoints),
                fixedPipePoints[0],
                targetPoint
            ));

            fixedPipePoints.Clear();

            isDrawingPipe = false;
            directionSelected = false;
            pipeSourceView = null;

            mainWorkspace.Invalidate();
        }


        // Удаляет нулевые сегменты и объединяет прямые участки трубы
        private void NormalizePipePoints(PipeConnection pipe)
        {
            List<Point> points = pipe.Points;

            for (int i = 1; i < points.Count - 1;)
            {
                Point previous = points[i - 1];
                Point current = points[i];
                Point next = points[i + 1];

                // Проверяем наличие нулевого сегмента
                bool duplicate =
                    current == previous ||
                    current == next;

                // Проверяем, продолжают ли три точки одну горизонтальную линию
                bool horizontal =
                    previous.Y == current.Y &&
                    current.Y == next.Y &&
                    current.X >= Math.Min(previous.X, next.X) &&
                    current.X <= Math.Max(previous.X, next.X);

                // Проверяем, продолжают ли три точки одну вертикальную линию
                bool vertical =
                    previous.X == current.X &&
                    current.X == next.X &&
                    current.Y >= Math.Min(previous.Y, next.Y) &&
                    current.Y <= Math.Max(previous.Y, next.Y);

                // Удаляем лишнюю точку, сохраняя крайние точки линии
                if (duplicate || horizontal || vertical)
                {
                    points.RemoveAt(i);
                }
                else
                {
                    i++;
                }
            }

            // Обновляем исходную геометрию после объединения
            pipe.OriginalPoints.Clear();
            pipe.OriginalPoints.AddRange(points);
        }

        private void equipmentList_SelectedIndexChanged(object sender, EventArgs e)
        {
        }
    }
}

//checkpoint c80