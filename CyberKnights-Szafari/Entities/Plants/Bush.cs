using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CyberKnights_Szafari.Entities.Plants
{
    public class Bush : Plant
    {
        public Bush(Double x, Double y) : base(x, y, 25, 100) 
        {
            Price = 20;
        }
    }
}
