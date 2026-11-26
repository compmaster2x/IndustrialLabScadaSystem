
namespace IndustrialLab.Machines
{
    public class OreMiner : Machine
    {

        // Выбранные ресурсы для добычи
        public bool MineCoal { get; set; }
        public bool MineIron { get; set; }
        public bool MineCopper { get; set; }

        // Внутренние хранилища
        public int CoalStorage { get; private set; }
        public int IronStorage { get; private set; }
        public int CopperStorage { get; private set; }

        public bool CoalStorageFull => CoalStorage >= MaxStorage;
        public bool IronStorageFull => IronStorage >= MaxStorage;
        public bool CopperStorageFull => CopperStorage >= MaxStorage;


        public int MaxStorage { get; } = 20;
        public OreMiner() : base("Ore Miner")
        {
        }

        // Вместимость хранилищ
        public int MaxFuel { get; } = 100000;
        

        // Текущие запасы
        public int Fuel { get; private set; } = 90000;



        public void AddCoal()
        {
            if (!CoalStorageFull)
                CoalStorage++;
        }

        public void AddIron()
        {
            if (!IronStorageFull)
                IronStorage++;
        }

        public void AddCopper()
        {
            if (!CopperStorageFull)
                CopperStorage++;
        }

        public bool ConsumeFuel(double amount)
        {
            if (Fuel < amount)
                return false;

            Fuel -= (int)amount;
            return true;
        }


        public void AddFuel(double amount)
        {
            Fuel += (int)amount;

            if (Fuel > MaxFuel)
                Fuel = MaxFuel;
        }






    }
}
