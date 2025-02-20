using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CyberKnights_Szafari.Entities.Plants
{
    public abstract class Plant : Entity
    {
        protected Plant(Double x, Double y, int width, int height, string name) : base(x, y, width, height, name) { }
    }
}
