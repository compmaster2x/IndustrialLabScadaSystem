using System;

namespace IndustrialLab.Machines
{
    public class Reformer : Machine
    {
        public bool PowerOn { get; private set; } = false;
        public int ProcessedBottles { get; private set; } = 0;

        public int StepTime { get; private set; } = 0;
        public bool AutoMode { get; set; } = true;
        public int CurrentStep { get; private set; } = 0;

        public int TargetPressure { get; set; } = 10;
        public double CurrentPressure { get; set; } = 2;
        public int PressureProgress { get; set; } = 0;

        public int BlowTime { get; set; } = 5;
        public int ChangeTime { get; set; } = 5;

        public bool EmergencyStopped { get; private set; } = false;

        private Random random = new Random();

        public int BasePressureProgress { get; private set; } = 15;
        public Reformer() : base("Reformer")
        {

        }


        public void Start()
        {
            if (EmergencyStopped)
                return;

            PowerOn = true;
            Status = "Running";
        }

        public void Stop()
        {
            PowerOn = false;
            Status = "Stopped";
        }

        public void EmergencyStop()
        {
            EmergencyStopped = true;
            PowerOn = false;
            Status = "Emergency Stopped";
        }

        public void ResetEmergencyStop()
        {
            EmergencyStopped = false;
            Status = "Stopped";
        }
        public void NextStep()
        {
            StepTime++;

            int requiredTime = 1;

            if (CurrentStep == 3)
                requiredTime = BlowTime;

            if (CurrentStep == 3)
            {
                PressureProgress = BasePressureProgress +
                    (100 - BasePressureProgress) * StepTime / BlowTime; //считает прогресс давления в процентах от BasePressureProgress до 100

                if (PressureProgress > 100)
                    PressureProgress = 100;

                CurrentPressure = 2 + (TargetPressure - 2) *
                    (PressureProgress - BasePressureProgress) /
                    (100.0 - BasePressureProgress); //считает текущее давление в зависимости от прогресса давления
            }

            if (CurrentStep == 5)
                requiredTime = ChangeTime;

            if (StepTime >= requiredTime)
            {
                CurrentStep++;
                if (CurrentStep == 5)
                    ProcessedBottles++;

                if (CurrentStep > 5)
                    CurrentStep = 1;

                StepTime = 0;

                if (CurrentStep == 1)
                {
                    BasePressureProgress = random.Next(15, 21);
                    PressureProgress = BasePressureProgress;
                    CurrentPressure = 2 + (TargetPressure - 2) * BasePressureProgress / 100.0;
                }
                else if (CurrentStep != 2 && CurrentStep != 3)
                {
                    PressureProgress = 0;
                    CurrentPressure = 2 + (TargetPressure - 2) * BasePressureProgress / 100.0;
                }
            }
        }

        public void ManualNextStep()
        {
            CurrentStep++;
            if (CurrentStep >= 5)
                CurrentStep = 0;
            StepTime = 0;
        }




    }
}