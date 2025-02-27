using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CyberKnights_Szafari.Entities.Animals
{
    public abstract class Animal : Entity
    {
        public Int32 Age;
        public Int32 Hunger;

        protected Animal(Double x, Double y, int r) : base(x, y, r)
        {
            Age = 0;
            Hunger = 0;
        }
    }
}
