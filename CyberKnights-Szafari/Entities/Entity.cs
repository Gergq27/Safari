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
        public Int32 Width { protected set; get; }
        public Int32 Height { protected set; get; }
        public String Name { init; get; }
        public bool IsVisible { get; set; }

        protected Entity(Double x, Double y, int width, int height, string name)
        {
            Width = width;
            Height = height;
            // Place entity to the middle
            X = x - width / 2;
            Y = y - height / 2;
            Name = name;
            IsVisible = true;
        }
    }
}
