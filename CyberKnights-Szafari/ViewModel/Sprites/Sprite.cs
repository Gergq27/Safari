using CyberKnights_Szafari.Entities;
using CyberKnights_Szafari.Entities.Plants;
using CyberKnights_Szafari.Entities.Animals;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Diagnostics;
using CyberKnights_Szafari.Entities.Landmarks;

namespace CyberKnights_Szafari.ViewModel
{
    public class Sprite : ViewModelBase
    {
        /// <summary>
        /// A Kirajzolandó Entitás
        /// </summary>
        public Entity Entity { private set; get; }

        /// <summary>
        /// A sprite képének útvonala
        /// </summary>
        public String Image { private set; get; } = @"../Assets/Images/grass.png";

        /// <summary>   
        /// A Minimapen megjelenő ikon színe
        /// </summary>
        public String Color { private set; get; } = "Red";

        /// <summary>
        /// A sprite szélessége
        /// </summary>
        public Int32 Width { private set; get; } = 50;

        /// <summary>
        /// A sprite magassága
        /// </summary>      
        public Int32 Height { private set; get; } = 50;

        /// <summary>
        /// A sprite magassága eltolása
        /// </summary>  
        public Int32 Offset { private set; get; } = 25;

        /// <summary>   
        /// A Sprite X koordinátája
        /// </summary> 
        public Double X => Entity.X - Width / 2;

        /// <summary>
        /// A Sprite Y koordinátája 
        /// </summary>
        public Double Y => Entity.Y - Height + Offset;

        /// <summary>
        /// A Sprite Z koordinátája
        /// </summary>
        public Double Z => Entity.Y;

        /// <summary>
        /// A entitás sugara a modelben
        /// </summary>
        public Double Radius => Entity.Radius;

        /// <summary>
        /// A minimapen és bounding circle megjelenő bounding circle átmérője
        /// </summary>
        public Double Diameter => Radius * 2;

        /// <summary>
        /// A entitás X koordinátájának bal oldali határa a minimapen és bounding circle-nél
        /// </summary>
        public Double BoundX => Entity.X - Radius;

        /// <summary>
        /// A entitás Y koordinátájának felső határa a minimapen és bounding circle-nél
        /// </summary>
        public Double BoundY => Entity.Y - Radius;

        /// <summary>
        /// Sprite kirajzolása
        /// </summary>
        /// <param name="entity">A kirajzolandó entitás</param>
        public Sprite(Entity entity)
        {
            Entity = entity;
            GetImage();
        }

        public void UpdatePosition()
        {
            OnPropertyChanged(nameof(X));
            OnPropertyChanged(nameof(Y));
            OnPropertyChanged(nameof(BoundX));
            OnPropertyChanged(nameof(BoundY));
        }

        public void RedrawSprite()
        {
            Debug.WriteLine("Redrawing Sprite!");
            GetImage();
            UpdatePosition();
        }

        /// <summary>
        /// Entitás képének beállítása és méretezése
        /// </summary>
        private void GetImage()
        {
            switch (Entity)
            {
                case Grass:
                    Image = @"../Assets/Images/grass.png";
                    Width = 35;
                    Height = 35;
                    Offset = 5;
                    Color = "lightgreen";
                    break;
                case Flower:
                    Image = @"../Assets/Images/flower.png";
                    Width = 25;
                    Height = 45;
                    Offset = 10;
                    Color = "Red";
                    break;
                case Bush:
                    Image = @"../Assets/Images/bush.png";
                    Width = 80;
                    Height = 80;
                    Offset = 40;
                    Color = "Green";
                    break;
                case Tree:
                    Image = @"../Assets/Images/tree.png";
                    Width = 100;
                    Height = 165;
                    Offset = 20;
                    Color = "forestgreen";
                    break;
                case Water:
                    Image = @"../Assets/Images/water.png";
                    Width = 120;
                    Height = 120;
                    Offset = 60;
                    Color = "blue";
                    break;
                case Herbivore:
                    Image = @"../Assets/Images/flower1.png";
                    Width = 50;
                    Height = 50;
                    Offset = 25;
                    Color = "green";
                    break;
                case Predator:
                    Image = @"../Assets/Images/flower2.png";
                    Width = 50;
                    Height = 50;
                    Offset = 25;
                    Color = "red";
                    break;
                default:
                    Image = @"../Assets/Images/flower1.png";
                    break;

            }
        }
    }
}
