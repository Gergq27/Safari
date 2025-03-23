using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CyberKnights_Szafari.Entities.Landmarks
{
    public class Water : Landmark
    {
        public Int32 Level;

        public Water(Double x, Double y, Int32 l) : base(x, y, 50)
        {
            Level = l;
            Price = 20;
        }
    }
}
