using System;

namespace IndustrialLab.Machines
{
    public class Reformer : Machine
    {
        public bool PowerOn { get; private set; } = false;
        public int ProcessedBottles { get; private set; } = 0;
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



    }
}