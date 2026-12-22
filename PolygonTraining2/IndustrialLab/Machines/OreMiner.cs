using System;
using System.Collections.Generic;


namespace IndustrialLab.Machines
{
    public class OreMiner : Machine
    {
        public override IReadOnlyCollection<ResourceType> OutputResources
    => new[]
    {
        ResourceType.RawIronOre,
        ResourceType.RawCopperOre,
        ResourceType.Coal
    };
        // Выбор ресурсов
        public bool MineCoal { get; set; }
        public bool MineIron { get; set; }
        public bool MineCopper { get; set; }

        // Хранилища
        public int MaxStorage { get; } = 20;
        public bool StorageFull { get; private set; }
        public int CoalStorage { get; private set; }
        public int IronStorage { get; private set; }
        public int CopperStorage { get; private set; }

        public bool CoalStorageFull => CoalStorage >= MaxStorage;
        public bool IronStorageFull => IronStorage >= MaxStorage;
        public bool CopperStorageFull => CopperStorage >= MaxStorage;

        // Скорость и прогресс
        public int CoalSpeed { get; set; } = 1;
        public int IronSpeed { get; set; } = 1;
        public int CopperSpeed { get; set; } = 1;

        private int coalElapsed;
        private int ironElapsed;
        private int copperElapsed;

        public int CoalProgress => GetProgress(coalElapsed, CoalSpeed);
        public int IronProgress => GetProgress(ironElapsed, IronSpeed);
        public int CopperProgress => GetProgress(copperElapsed, CopperSpeed);

        // Топливо
        public int MaxFuel { get; } = 100000;
        public int Fuel { get; private set; } = 990;
        public bool OutOfFuel { get; private set; }

        // Состояние машины
        public bool IsRunning { get; private set; }

        private OreWasher transferTarget;
        private int transferElapsed;

        public bool IsTransferring { get; private set; }

        public void StartTransfer(OreWasher washer)
        {
            if (!IsRunning || washer == null)
                return;

            transferTarget = washer;
            transferElapsed = 0;
            IsTransferring = true;
        }

        public void StopTransfer()
        {
            IsTransferring = false;
            transferTarget = null;
            transferElapsed = 0;
        }

        public void UpdateTransfer()
        {
            if (!IsTransferring || transferTarget == null)
                return;

            transferElapsed++;

            if (transferElapsed >= 2)
            {
                transferElapsed = 0;

                if (TryRemoveIron())
                    transferTarget.AddRawOre(1);
            }
        }

        public OreMiner() : base("Ore Miner") { }

        public void StartMining()
        {
            IsRunning = true;
            OutOfFuel = false;
            StorageFull = false;
        }

        public void StopMining()
        {
            IsRunning = false;
            StopTransfer();
        }

        public void Update()
        {
            if (!IsRunning)
                return;

            if (!ProcessResource(MineCoal, CoalStorageFull, CoalSpeed,
                ref coalElapsed, AddCoal))
                return;

            if (!ProcessResource(MineIron, IronStorageFull, IronSpeed,
                ref ironElapsed, AddIron))
                return;

            if (!ProcessResource(MineCopper, CopperStorageFull, CopperSpeed,
                ref copperElapsed, AddCopper))
                return;


            if ((MineCoal || MineIron || MineCopper) &&
    (!MineCoal || CoalStorageFull) &&
    (!MineIron || IronStorageFull) &&
    (!MineCopper || CopperStorageFull))
            {
                StopMining();
                StorageFull = true;
            }
        }

        private bool ProcessResource( //для каждого ресурса
            bool selected, bool storageFull, int speed, //состояние, заполненость, скорость
            ref int elapsed, Action addResource) // время, действие добавки реса
        {
            if (!selected || storageFull) // если не выбран или хранилище заполнено
                return true; //то продолжаем, но не делаем ничего

            elapsed += 1000; //время добычи + сек

            int totalTime = GetMiningTime(speed) * 1000; //добыча в мс

            if (elapsed >= totalTime) //если прошла добыча
            {
                int fuelCost = 10 + (speed - 1); // расход топлива 10 + по формуле

                if (!ConsumeFuel(fuelCost)) //если нет топлива
                {
                    StopMining(); //стоп машина
                    OutOfFuel = true; //белый флаг
                    return false;
                }

                addResource(); //добавляем ресурс в хранилище
                elapsed = 0; //обнуляем время добычи
            }

            return true;
        }

        private void AddCoal()
        {
            if (!CoalStorageFull) //
                CoalStorage++;
        }

        private void AddIron()
        {
            if (!IronStorageFull)
                IronStorage++;
        }

        public bool TryRemoveIron()
        {
            if (IronStorage <= 0)
                return false;

            IronStorage--;
            return true;
        }

        private void AddCopper()
        {
            if (!CopperStorageFull)
                CopperStorage++;
        }

        private bool ConsumeFuel(int amount)
        {
            if (Fuel < amount)
                return false;

            Fuel -= amount;
            return true;
        }

        public void AddFuel(int amount)
        {
            Fuel += amount; //добываем горючее

            if (Fuel > MaxFuel)
                Fuel = MaxFuel; //не больше чем надо
        }

        private int GetProgress(int elapsed, int speed)
        {
            int totalTime = GetMiningTime(speed) * 1000; //время добычи в мс
            return Math.Min(100, (int)((double)elapsed / totalTime * 100)); //прогресс в процентах равный прошедшему время на тотальное
        }


        public void Refuel()
        {
            Fuel = MaxFuel;
        }

        private int GetMiningTime(int speed)
        {
            switch (speed)
            {
                case 1: return 10;
                case 2: return 7;
                case 3: return 4;
                case 4: return 2;
                default: return 10;
            }
        }



    }
}