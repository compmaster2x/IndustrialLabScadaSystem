namespace IndustrialLab.Machines
{
    public class Crusher : Machine
    {
        public int RawOre { get; set; } = 0;
        public int ProcessedOre { get; set; } = 0;
        public int ProcessingSpeed { get; set; } = 5;
        public int SpeedMode { get; set; } = 1;
        public string OreType { get; set; } = "Iron Ore";
        public string ProcessedOreType { get; set; } = "";
        public double Fuel { get; set; } = 100;
        public bool IsProcessing { get; set; } = false;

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



    }
}