using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CyberKnights_Szafari.Entities.Landmarks
{
    public abstract class Landmark : Entity
    {
        protected Landmark(Double x, Double y, Int32 r) : base(x, y, r) { }
    }
}
