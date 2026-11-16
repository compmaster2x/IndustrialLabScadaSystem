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
        public Reformer() : base("Reformer")
        {

        }


        public void Start()
        {
            PowerOn = true;
            Status = "Running";
        }

        public void Stop()
        {
            PowerOn = false;
            Status = "Stopped";
        }

        public void NextStep(int blowTime, int changeTime)
        {
            StepTime++; //отвечает за время работы текущего шага

            int requiredTime = 1;

            if (CurrentStep == 3)
                requiredTime = blowTime;

            if (CurrentStep == 5)
                requiredTime = changeTime;

            if (StepTime >= requiredTime)
            {
                CurrentStep++;

                if (CurrentStep > 5)
                    CurrentStep = 1;

                StepTime = 0;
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