namespace IndustrialLab.Machines
{
    public class Furnace : Machine
    {

        public int Temperature { get; set; } = 0;
        public int Fuel { get; set; } = 50;

        private int mode = 1;
        public int CurrentTemperature { get; set; } = 20;
        public int TargetTemperature { get; set; } = 500;
        public Furnace(string name) : base(name)
        {
        }


        public void Update()
        {
            if (Status == "Stopped")
            {
                if (CurrentTemperature > 20)
                    CurrentTemperature = Math.Max(20, CurrentTemperature - 10);

                return;
            }

            if (Fuel <= 0)
            {
                Stop();
                return;
            }

            if (CurrentTemperature < TargetTemperature)
                CurrentTemperature = Math.Min(CurrentTemperature + 10, TargetTemperature);
            else if (CurrentTemperature > TargetTemperature)
                CurrentTemperature = Math.Max(CurrentTemperature - 10, TargetTemperature);

            if (CurrentTemperature < TargetTemperature) //если тек темп меньше целевой
            {
                if (CurrentTemperature < 300) //если тек темп мен 300
                    mode = 1; //первый режим
                else if (CurrentTemperature < 500)
                    mode = 2;
                else
                    mode = 3;
            }

            Fuel = Math.Max(0, Fuel - mode); //расход топл в завис от реж
        }



    }
}