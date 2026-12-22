using System.Windows.Forms;
using System.Collections.Generic;


namespace IndustrialLab.Machines
{
    public class OreWasher : Machine
    {
        public override IReadOnlyCollection<ResourceType> InputResources
    => new[]
    {
        ResourceType.RawIronOre
    };

        public override IReadOnlyCollection<ResourceType> OutputResources
            => new[]
            {
        ResourceType.CleanIronOre
            };
        public int RawOreAmount { get; set; } = 20;
        public int CleanOreAmount { get; set; } = 0;

        public int WaterAmount { get; set; } = 100;
        public int WaterConsumption { get; set; } = 5;


        private System.Windows.Forms.Timer washTimer;
        private int washSeconds = 0;

        public bool IsWashing => washTimer.Enabled;

        public event Action<int> ProgressChanged;
        public event Action ResourcesChanged;
        


        public OreWasher() : base("Ore Washer")
        {
            washTimer = new System.Windows.Forms.Timer();
            washTimer.Interval = 1000;
            washTimer.Tick += WashTimer_Tick;
        }

        public void AddRawOre(int amount)
        {
            if (amount <= 0)
                return;

            RawOreAmount += amount;
            ResourcesChanged?.Invoke();
        }

        public bool StartWashing()
        {
            if (RawOreAmount < 1 || WaterAmount < WaterConsumption || IsWashing)
                return false;

            washSeconds = 0;
            washTimer.Start();
            Start();

            return true;
        }
        
        public void StopWashing()
        {
            washTimer.Stop();
            washSeconds = 0;

            ProgressChanged?.Invoke(0);
            Stop();
        }


        private void WashTimer_Tick(object sender, EventArgs e)
        {
            washSeconds++;

            ProgressChanged?.Invoke(washSeconds);

            if (washSeconds >= 10)
            {
                RawOreAmount--;
                CleanOreAmount++;
                WaterAmount -= WaterConsumption;

                ResourcesChanged?.Invoke();

                washSeconds = 0;
                ProgressChanged?.Invoke(0);

                if (RawOreAmount < 1 || WaterAmount < WaterConsumption)
                {
                    StopWashing();

                    if (WaterAmount < WaterConsumption)
                    {
                        MessageBox.Show(
                            "Water supply depleted! The washer has stopped.",
                            "Water shortage",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Warning
                        );
                    }
                }
            }
        }







    }
}