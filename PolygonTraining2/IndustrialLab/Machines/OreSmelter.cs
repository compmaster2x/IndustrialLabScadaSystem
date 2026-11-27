
namespace IndustrialLab.Machines
{
    public class OreSmelter : Machine
    {
        public string OreType { get; set; } = "Iron Ore";
        public int OreAmount { get; set; } = 10;
        public int IngotAmount { get; set; } = 0;

        public string IngotType { get; set; } = "Iron Ingot";
        public bool IsConnected { get; set; } = false;
        public int CurrentTemperature { get; set; } = 0;

        public int RequiredTemperature { get; set; } = 700;
        public bool CanSmelt => IsConnected && CurrentTemperature >= RequiredTemperature;

        public OreSmelter(string name) : base(name)
        {
        }
    }
}
