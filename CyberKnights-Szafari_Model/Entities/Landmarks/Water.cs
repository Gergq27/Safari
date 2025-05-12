using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CyberKnights_Szafari.Entities.Landmarks
{
    public class Water : Landmark
    {
        [JsonProperty]
        protected double Level;
        public double GetLevel() { return Level; }


        public override String Info => $"Víz szintje: {Level}";

        public Water(Double x, Double y, Int32 l) : base(x, y, 150)
        {
            Level = l;
            Price = 20;
        }

        public double Drink(double thirst)
        {
            double drunk = Math.Min(Level, thirst);
            Level -= drunk;
            if (Level <= 0)
            {
                Level = 0;
            }
            return (double)drunk;
        }
    }
}
