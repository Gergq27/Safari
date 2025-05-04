using CyberKnights_Szafari.Entities.Landmarks;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CyberKnights_Szafari.Entities.Plants
{
    public abstract class Plant : Landmark
    {
        protected double Level;
        public double GetLevel() { return Level; }

        public override String Info => $"Szint: {Level}";

        protected Plant(Double x, Double y, Int32 r, Int32 l) : base(x, y, r) {
            Level = l;
        }

        public double Eat(double hunger)
        {
            double eaten = Math.Min(Level, hunger);
            Level -= eaten;
            if (Level <= 0)
            {
                Level = 0;
            }
            return (double)eaten;
        }
    }
}
