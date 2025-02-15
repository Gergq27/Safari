using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CyberKnights_Szafari.Model.GroundItem
{
    public class Flower1 : SafariParkGroundItem
    {
        #region Properties
        public bool Visible { get; set; }
        public double X { get; set; }
        public double Y { get; set; }
        public double Width { get; set; }
        public double Height { get; set; }
        #endregion

        #region Constructor
        public Flower1(double x, double y, double width, double height)
        {
            X = x;
            Y = y;
            Width = width;
            Height = height;
            Visible = true;
        }
        
        #endregion
    }
}
