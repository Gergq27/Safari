using CyberKnights_Szafari.Entities;
using CyberKnights_Szafari.Entities.Plants;
using CyberKnights_Szafari.Entities.Animals;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CyberKnights_Szafari.ViewModel
{
    public class DrawableEntity : ViewModelBase
    {
        public Entity e;
        public string? ImagePath { get; set; }

        public DrawableEntity(Entity e)
        {
            this.e = e;
            ImagePath = GetImage(e);
        }

        public Double X => e.X;
        public Double Y => e.Y;
        public Double Width => e.Radius * 2;
        public Double Height => e.Radius * 2;

        public static String GetImage(Entity e)
        {
            switch (e)
            {
                case Tree: return @"../Assets/Images/tree.png";
                case Bush: return @"../Assets/Images/bush.png";
                case Flower: return @"../Assets/Images/flower1.png";
                case Gazelle: return @"../Assets/Images/flower2.png";
                case Lion: return @"../Assets/Images/flower3.png";
                default: return "";
            }
        }
    }
}
