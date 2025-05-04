using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CyberKnights_Szafari.Entities
{
    public abstract class Entity
    {
        public Double X { set; get; }
        public Double Y { set; get; }
        public Double Angle { get; set; } = 0;
        public Int32 Radius { protected set; get; }
        public Int32 Price { protected set; get; }
        public bool IsVisible { get; set; }
        public virtual String Info => "N/A";

        protected Entity(Double x, Double y, int r)
        {
            Radius = r;
            X = x;
            Y = y;
            IsVisible = true;
        }
    }
}
