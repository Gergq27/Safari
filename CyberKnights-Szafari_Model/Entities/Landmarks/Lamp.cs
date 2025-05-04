using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;
using CyberKnights_Szafari.Entities.Landmarks;

namespace CyberKnights_Szafari_Model.Entities.Landmarks
{
    public class Lamp : Landmark
    {
        public Lamp(double x, double y) : base(x, y, 15) { }


        public override String Info => $"Tereptárgy";
    }
}
