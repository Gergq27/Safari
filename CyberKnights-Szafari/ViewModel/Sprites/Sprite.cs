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
using CyberKnights_Szafari.Entities.Jeep;
using System.Windows.Media.Animation;
using System.Windows.Media;
using System.Windows;
using CyberKnights_Szafari_Model.Entities.Landmarks;
using System.Windows.Input;
using CommunityToolkit.Mvvm.Input;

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

        public Double Angle => Entity.Angle;
        public Double CenterX => Width / 2;
        public Double CenterY => Height / 2;

        /// <summary>
        /// Az entitás világításánal sugara, ha null, akkor nem világít
        /// </summary>
        public Double LightRadius { private set; get; } = 0;

        public EllipseGeometry? Light { private set; get; } = null;

        public ICommand SelectSpriteCommand { get; set; }

        /// <summary>
        /// Sprite kirajzolása
        /// </summary>
        /// <param name="entity">A kirajzolandó entitás</param>
        public Sprite(Entity entity)
        {
            Entity = entity;
            GetImage();
            if (LightRadius != 0) Light = new EllipseGeometry(new Point(Entity.X, Entity.Y), LightRadius, LightRadius);

            SelectSpriteCommand = new RelayCommand<Object>((sender) =>
            {
                Debug.WriteLine(sender);
                Debug.WriteLine("Selected sprite!: " + entity);
            });
        }

        public void UpdatePosition()
        {
            OnPropertyChanged(nameof(X));
            OnPropertyChanged(nameof(Y));
            OnPropertyChanged(nameof(Angle));
            OnPropertyChanged(nameof(BoundX));
            OnPropertyChanged(nameof(BoundY));
        }

        public void UpdateLighting()
        {
            if (Light == null) return;
            Light.Center = new Point(Entity.X, Entity.Y);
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
                    Height = 30;
                    Offset = 10;
                    Color = "#c6e1b2";
                    break;
                case Flower:
                    Image = @"../Assets/Images/flower.png";
                    Width = 35;
                    Height = 30;
                    Offset = 10;
                    Color = "#ae1e23";
                    break;
                case Bush:
                    Image = @"../Assets/Images/bush.png";
                    Width = 130;
                    Height = 80;
                    Offset = 40;
                    Color = "#4cb848";
                    break;
                case Tree:
                    Image = @"../Assets/Images/tree.png";
                    Width = 150;
                    Height = 230;
                    Offset = 40;
                    Color = "#0d8542";
                    break;
                case Water:
                    Image = @"../Assets/Images/water.png";
                    Width = 165;
                    Height = 130;
                    Offset = 50;
                    Color = "#0ca8c5";
                    break;
                case Gazelle:
                    Image = @"../Assets/Images/gazelle.png";
                    Width = 100;
                    Height = 100;
                    Offset = 50;
                    Color = "#d98947";
                    break;
                case Zebra:
                    Image = @"../Assets/Images/zebra.png";
                    Width = 100;
                    Height = 100;
                    Offset = 50;
                    Color = "#202b34";
                    break;
                case Lion:
                    Image = @"../Assets/Images/lion.png";
                    Width = 100;
                    Height = 100;
                    Offset = 50;
                    Color = "#905628";
                    break;
                case Leopard:
                    Image = @"../Assets/Images/leopard.png";
                    Width = 100;
                    Height = 100;
                    Offset = 50;
                    Color = "#e6a136";
                    break;
                case Jeep:
                    Image = @"../Assets/Images/car.png";
                    Width = 90;
                    Height = 50;
                    Offset = 25;
                    Color = "#f2633b";
                    LightRadius = 200;
                    break;
                case Lamp:
                    Image = @"../Assets/Images/lamp.png";
                    Width = 35;
                    Height = 55;
                    Offset = 20;
                    LightRadius = 300;
                    Color = "orange";
                    break;
                default:
                    Image = @"../Assets/Images/flower1.png";
                    break;

            }
        }
    }
}
