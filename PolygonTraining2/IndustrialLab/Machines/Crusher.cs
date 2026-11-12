namespace IndustrialLab.Machines
{
    public class Crusher : Machine
    {
        public int RawOre { get; set; } = 0;
        public int ProcessedOre { get; set; } = 0;
        public int ProcessingSpeed { get; set; } = 5;

        public Crusher(string name) : base(name)
        {
        }
    }
}