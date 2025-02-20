using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CyberKnights_Szafari.Entities.Animals
{
    public abstract class Herbivore : Animal
    {
        protected Herbivore(Double x, Double y, int width, int height, string name) : base(x, y, width, height, name) { }
    }
}
