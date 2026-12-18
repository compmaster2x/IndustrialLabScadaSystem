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
    public partial class ReformerWindow : Form
    {
        private Reformer reformer;
        public ReformerWindow()
        {
            InitializeComponent();

            
        }

        private int chartSeconds = 0;
        private int lastBottleCount = 0;
        private int minuteNumber = 0;
        private int lastLoggedStep = 0;

        public ReformerWindow(Reformer reformer)
        {
            InitializeComponent();
            this.reformer = reformer;

            blowTime.Value = reformer.BlowTime;
            changeTime.Value = reformer.ChangeTime;

            blowTime.ValueChanged += (s, e) =>
            {
                reformer.BlowTime = (int)blowTime.Value; //при изменении значения в blowTime, обновляем BlowTime в объекте reformer, типо из реформера берем и в реформере обновляем значение BlowTime на то, что выбрал пользователь в numericUpDown
            };

            changeTime.ValueChanged += (s, e) =>
            {
                reformer.ChangeTime = (int)changeTime.Value;
            };

            workTimer.Interval = 1000;
            workTimer.Tick += (s, e) => reformer_work();
            workTimer.Start();
            airPressureBar.Minimum = 0;
            airPressureBar.Maximum = 100;
            airPressureBar.Value = 0;

            numericUpDown2.Minimum = 1;
            numericUpDown2.Maximum = 10;
            numericUpDown2.Value = 10;



            reformer.TargetPressure = (int)numericUpDown2.Value; //для установки начального значения давления при запуске формы

            numericUpDown2.ValueChanged += (s, e) => //при изменении значения в numericUpDown2, обновляем TargetPressure в объекте reformer
            {
                reformer.TargetPressure = (int)numericUpDown2.Value;
            };

            productionChart.Series.Clear();
            productionChart.ChartAreas[0].AxisX.Title = "Time (min)";
            productionChart.ChartAreas[0].AxisY.Title = "Bottles / min";

            productionChart.Series.Add("Production");
            productionChart.Series["Production"].ChartType =
                System.Windows.Forms.DataVisualization.Charting.SeriesChartType.Line;
            productionChart.Series["Production"].BorderWidth = 3;

            feed.Click += ManualStep_Click;
            clamp.Click += ManualStep_Click;
            air.Click += ManualStep_Click;
            release.Click += ManualStep_Click;
            takeOff.Click += ManualStep_Click;
            btnEmergencyStop.Click += btnEmergencyStop_Click;
        }

        private void chart1_Click(object sender, EventArgs e)
        {

        }


        private void btnStart_Click(object sender, EventArgs e)
        {
            reformer.Start();
            LogEvent("START: Reformer started");
            label2.Text = "Active";
            label3.Text = "Processing bottles...";
            if (reformer.AutoMode)
                workTimer.Start();
        }


        private void btnStop_Click(object sender, EventArgs e)
        {
            reformer.Stop();
            LogEvent("STOP: Reformer stopped");
            label2.Text = "Inactive";
            label3.Text = "Waiting for bottles...";
            workTimer.Stop();
        }

        private void reformer_work()
        {
            if (reformer.PowerOn && reformer.AutoMode)
            {
                p1.BackColor = Color.Blue;
                p2.BackColor = Color.Blue;
                p3.BackColor = Color.Blue;
                p4.BackColor = Color.Blue;
                p5.BackColor = Color.Blue;

                if (reformer.CurrentStep != lastLoggedStep)
                {
                    switch (reformer.CurrentStep)
                    {
                        case 1: LogEvent("STEP 1: Feeding"); break;
                        case 2: LogEvent("STEP 2: Clamping"); break;
                        case 3: LogEvent("STEP 3: Air supply"); break;
                        case 4: LogEvent("STEP 4: Releasing"); break;
                        case 5: LogEvent("STEP 5: Taking off bottle"); break;
                    }

                    lastLoggedStep = reformer.CurrentStep;
                }

                chartSeconds++; //увеличить счетчик секунд на 1

                if (chartSeconds >= 10)
                {
                    int producedThisMinute = reformer.ProcessedBottles - lastBottleCount; //выщитать количество произведенных бутылок за последнюю минуту

                    minuteNumber++; //увеличить номер минуты на 1

                    productionChart.Series["Production"].Points.AddXY(minuteNumber, producedThisMinute); //добавить точку на график с координатами (номер минуты, количество произведенных бутылок за последнюю минуту)

                    lastBottleCount = reformer.ProcessedBottles; //обновить количество произведенных бутылок на текущее значение, чтобы в следующей минуте можно было вычесть количество произведенных бутылок за последнюю минуту
                    chartSeconds = 0; //сбросить счетчик секунд на 0, чтобы начать отсчет следующей минуты
                }

                switch (reformer.CurrentStep)
                {
                    case 1: p1.BackColor = Color.Red; break;
                    case 2: p2.BackColor = Color.Red; break;
                    case 3: p3.BackColor = Color.Red; break;    
                    case 4: p4.BackColor = Color.Red; break;
                    case 5: p5.BackColor = Color.Red; break;
                }

                airPressureBar.Value = reformer.PressureProgress; //обновление прогресс-бара давления на основе текущего прогресса давления
                label11.Text = reformer.CurrentPressure.ToString("F1") + " bar";
            }
        }


        private void button5_Click(object sender, EventArgs e)
        {
            reformer.AutoMode = !reformer.AutoMode;

            if (reformer.AutoMode)
                label12.Text = "Auto";
            else
                label12.Text = "Manual";
        }

        private void ManualStep_Click(object sender, EventArgs e)
        {
            if (!reformer.PowerOn || reformer.AutoMode)
                return;

            reformer.ManualNextStep();
            UpdateManualButtons();

            p1.BackColor = Color.Blue;
            p2.BackColor = Color.Blue;
            p3.BackColor = Color.Blue;
            p4.BackColor = Color.Blue;
            p5.BackColor = Color.Blue;

            switch (reformer.CurrentStep)
            {
                case 1: p1.BackColor = Color.Red; break;
                case 2: p2.BackColor = Color.Red; break;
                case 3: p3.BackColor = Color.Red; break;
                case 4: p4.BackColor = Color.Red; break;
                case 5: p5.BackColor = Color.Red; break;
            }
        }



        private void UpdateManualButtons()
        {
            feed.Enabled = reformer.CurrentStep == 0;
            clamp.Enabled = reformer.CurrentStep == 1;
            air.Enabled = reformer.CurrentStep == 2;
            release.Enabled = reformer.CurrentStep == 3;
            takeOff.Enabled = reformer.CurrentStep == 4;
        }

        private void LogEvent(string message)
        {
            richTextBox1.AppendText(
                $"[{DateTime.Now:HH:mm:ss}] {message}\n");

            if (richTextBox1.Lines.Length > 10)
            {
                richTextBox1.Lines =
                    richTextBox1.Lines.Skip(1).ToArray(); //типо первую строку удаляем, чтобы оставалось только 10 последних сообщений, а toarray делает из IEnumerable массив строк
            }

            richTextBox1.SelectionStart = richTextBox1.Text.Length;
            richTextBox1.ScrollToCaret();
        }


        private void btnEmergencyStop_Click(object sender, EventArgs e)
        {
            if (!reformer.EmergencyStopped)
            {
                reformer.EmergencyStop();
                workTimer.Stop();

                LogEvent("EMERGENCY STOP: Machine locked");

                label2.Text = "EMERGENCY STOP";
                label3.Text = "Machine locked";
            }
            else
            {
                reformer.ResetEmergencyStop();

                LogEvent("EMERGENCY STOP RESET");

                label2.Text = "Inactive";
                label3.Text = "Waiting for bottles...";
            }
        }

    }
}
