using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CyberKnights_Szafari.Entities.Plants
{
    public class Flower : Plant
    {
        public Flower(Double x, Double y) : base(x, y, 10, 100) 
        {
            Price = 30;
        }
    }
}
