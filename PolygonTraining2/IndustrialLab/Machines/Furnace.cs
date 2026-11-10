namespace IndustrialLab.Machines
{
    public class Furnace : Machine
    {

        public int Temperature { get; set; } = 0;
        public int Fuel { get; set; } = 50;
        public Furnace(string name) : base(name)
        {
        }
    }
}