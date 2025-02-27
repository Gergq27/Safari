using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CyberKnights_Szafari.Entities
{
    public abstract class Entity
    {
        public Double X { protected set; get; }
        public Double Y { protected set; get; }
        public Int32 Radius { protected set; get; }
        public bool IsVisible { get; set; }

        protected Entity(Double x, Double y, int r)
        {
            Radius = r;
            // Place entity to the middle
            X = x - r / 2;
            Y = y - r / 2;
            IsVisible = true;
        }
    }
}
