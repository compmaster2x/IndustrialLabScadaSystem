using System;

namespace IndustrialLab.Machines
{
    public class Reformer : Machine
    {
        public bool PowerOn { get; private set; } = false;
        public int ProcessedBottles { get; private set; } = 0;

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

        public void NextStep()
        {
            CurrentStep++;

            if (CurrentStep > 5)
                CurrentStep = 1;
        }

    }
}