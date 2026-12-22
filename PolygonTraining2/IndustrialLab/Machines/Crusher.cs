using System.Collections.Generic;


namespace IndustrialLab.Machines
{
    public class Crusher : Machine
    {
        public override IReadOnlyCollection<ResourceType> InputResources
    => new[]
    {
        ResourceType.CleanIronOre
    };

        public override IReadOnlyCollection<ResourceType> OutputResources
            => new[]
            {
        ResourceType.CrushedIronOre
            };
        public int RawOre { get; set; } = 0;
        public int ProcessedOre { get; set; } = 0;
        public int ProcessingSpeed { get; set; } = 5;
        public int SpeedMode { get; set; } = 1;
        public string OreType { get; set; } = "Iron Ore";
        public string ProcessedOreType { get; set; } = "";
        public double Fuel { get; set; } = 100;
        public bool IsProcessing { get; set; } = false;

        private int processingElapsed = 0;

        public int ProcessingProgress
        {
            get
            {
                int cycleTime = GetCycleTime();
                return (int)((double)processingElapsed / cycleTime * 100);
            }
        }

        public Crusher(string name) : base(name)
        {
            RawOre = 50;
        }


        public void LoadOre(int amount, string oreType)
        {
            if (oreType == OreType)
            {
                RawOre += amount;
            }
        }


        public void ProcessOre(double fuelCost)
        {
            if (RawOre > 0 && Fuel >= fuelCost)
            {
                RawOre--;
                ProcessedOre += 2;
                ProcessedOreType = OreType;
                Fuel -= fuelCost;
            }
        }


        private int GetCycleTime()
        {
            switch (SpeedMode)
            {
                case 0: return 10000; // ECO
                case 1: return 5000;  // NORMAL
                case 2: return 2000;  // TURBO
                default: return 5000;
            }
        }


        private double GetFuelCost()
        {
            switch (SpeedMode)
            {
                case 0: return 0.5;
                case 1: return 1;
                case 2: return 2;
                default: return 1;
            }
        }


        public void Update()
        {
            if (!IsProcessing)
                return;

            if (RawOre <= 0 || Fuel < GetFuelCost())
            {
                StopProcessing();
                return;
            }

            processingElapsed += 1000;

            if (processingElapsed >= GetCycleTime())
            {
                ProcessOre(GetFuelCost());
                processingElapsed = 0;
            }
        }


        public void StartProcessing()
        {
            IsProcessing = true;
            Status = "Running";
        }

        public void StopProcessing()
        {
            IsProcessing = false;   
            Status = "Stopped";
        }




    }
}