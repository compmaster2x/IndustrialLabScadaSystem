namespace IndustrialLab.Machines
{
    public class Machine
    {
        private static int nextID = 1;
        public int ID { get; set; }
        public string Name { get; set; }
        public string Status { get; set; }

        public Machine(string name)
        {
            ID = nextID++;
            Name = name;
            Status = "Stopped";
        }
    }
}