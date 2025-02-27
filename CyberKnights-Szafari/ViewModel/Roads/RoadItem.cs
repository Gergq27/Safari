using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Media;

namespace CyberKnights_Szafari.ViewModel
{
    /// <summary>
    /// Egy kirajzolható útnak a modellje. (Vigyázat! Itt teljes utakat kezelünk, nem csak egy-egy pontot!)
    /// </summary>
    public class RoadItem
    {
        public double X1 { get; set; }
        public double Y1 { get; set; }
        public double X2 { get; set; }
        public double Y2 { get; set; }
    }
}
