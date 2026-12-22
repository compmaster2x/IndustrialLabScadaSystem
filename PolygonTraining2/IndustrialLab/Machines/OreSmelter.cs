using System;
using System.Windows.Forms;
using System.Collections.Generic;


namespace IndustrialLab.Machines
{
    public class OreSmelter : Machine
    {
        public override IReadOnlyCollection<ResourceType> InputResources
    => new[]
    {
        ResourceType.CrushedIronOre
    };

        public override IReadOnlyCollection<ResourceType> OutputResources
            => new[]
            {
        ResourceType.IronIngot
            };
        public string OreType { get; set; } = "Iron Ore";
        public int OreAmount { get; set; } = 10;
        public int IngotAmount { get; set; } = 0;

        public string IngotType { get; set; } = "Iron Ingot";
        public bool IsConnected { get; set; } = true;
        public int CurrentTemperature { get; set; } = 790;

        public int RequiredTemperature { get; set; } = 700;
        public bool CanSmelt => IsConnected && CurrentTemperature >= RequiredTemperature;

        private System.Windows.Forms.Timer smeltTimer;
        private int smeltSeconds = 0;

        public bool IsSmelting => smeltTimer.Enabled;

        public event Action ResourcesChanged;
        public event Action<int> SmeltingProgressChanged;

        public OreSmelter(string name) : base(name)
        {
            smeltTimer = new System.Windows.Forms.Timer();
            smeltTimer.Interval = 1000;
            smeltTimer.Tick += SmeltTimer_Tick;

        }


        public bool StartSmelting()
        {
            if (!CanSmelt || OreAmount < 1 || IsSmelting)
                return false;
            

            smeltSeconds = 0;
            smeltTimer.Start();
            Start();

            return true;
        }

        private void SmeltTimer_Tick(object sender, EventArgs e)
        {
            smeltSeconds++;
            SmeltingProgressChanged?.Invoke(smeltSeconds);
            if (smeltSeconds >= 10)
            {
                OreAmount--;
                IngotAmount++;

                ResourcesChanged?.Invoke();

                smeltSeconds = 0;

                if (!CanSmelt || OreAmount < 1)
                {
                    smeltTimer.Stop();
                    Stop();
                }
            }
        }

        public void StopSmelting()
        {
            smeltTimer.Stop();
            smeltSeconds = 0;
            SmeltingProgressChanged?.Invoke(0);
            Stop();
        }






    }
}
