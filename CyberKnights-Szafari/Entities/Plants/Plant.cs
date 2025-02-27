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
        protected Int32 Level;

        protected Plant(Double x, Double y, Int32 r, Int32 l) : base(x, y, r) {
            Level = l;
        }
    }
}
