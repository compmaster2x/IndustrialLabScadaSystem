using System;
using System.Collections.Generic;

namespace IndustrialLab.Machines
{
    public class Machine
    {
        private static int nextID = 1;
        public int ID { get; set; }
        public string Name { get; set; }
        public event EventHandler StatusChanged;
        public virtual IReadOnlyCollection<ResourceType> InputResources
    => Array.Empty<ResourceType>();

        public virtual IReadOnlyCollection<ResourceType> OutputResources
            => Array.Empty<ResourceType>();
        private string status;

        public string Status
        {
            get { return status; }
            set
            {
                status = value;
                StatusChanged?.Invoke(this, EventArgs.Empty); // Raise the StatusChanged event whenever the status is updated
            }
        }

        public Machine(string name)
        {
            ID = nextID++;
            Name = name;
            Status = "Stopped";
        }

        public void Start()
        {
            Status = "Running";
        }

        public void Stop()
        {
            Status = "Stopped";
        }



    }
}