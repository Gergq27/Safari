using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CyberKnights_Szafari.Entities.Animals
{
    public class Leopard : Predator
    {
        public Leopard(Double x, Double y) : base(x, y, 25)
        {
            Price = 200;
        }
    }
}
