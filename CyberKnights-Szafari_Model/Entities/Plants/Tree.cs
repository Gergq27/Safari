using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CyberKnights_Szafari.Entities.Plants
{
    public class Tree : Plant
    {
        public Tree(Double x, Double y) : base(x, y, 30, 200) 
        {
            Price = 50;
        }
    }
}
