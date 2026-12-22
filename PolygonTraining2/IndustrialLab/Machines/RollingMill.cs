using System.Collections.Generic;

namespace IndustrialLab.Machines //указание пространства имен "IndustrialLab.Machines"
{
    public class RollingMill : Machine //название класса "RollingMill" (прокатный стан) и указание, что он наследуется от базового класса "Machine"
    {
        public override IReadOnlyCollection<ResourceType> InputResources
    => new[]
    {
        ResourceType.IronIngot
    };

        public override IReadOnlyCollection<ResourceType> OutputResources
            => new[]
            {
        ResourceType.IronPlate
            };
        public RollingMill() : base("Rolling Mill") //конструктор класса "RollingMill", который вызывает конструктор базового класса "Machine" с именем "Rolling Mill"
        {

        }
    }
}