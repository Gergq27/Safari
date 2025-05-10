using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CyberKnights_Szafari.Entities.Animals
{
    public class Lion : Predator
    {
        protected Lion() : base() { }
        public Lion(Double x, Double y, IAnimal animalInterfaceToModel) : base(x, y, 25, animalInterfaceToModel) {
            Price = 200;
        }
    }
}
