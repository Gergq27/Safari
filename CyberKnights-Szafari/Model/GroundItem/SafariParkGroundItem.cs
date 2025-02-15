using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CyberKnights_Szafari.Model.GroundItem
{
    public interface SafariParkGroundItem
    {
        /// <summary>
        /// Determines if the item is visible.
        /// </summary>
        public bool Visible { get; set; }

        /// <summary>
        /// X coordinate of the item.
        /// </summary>
        public double X { get; set; }

        /// <summary>
        /// Y coordinate of the item.
        /// </summary>
        public double Y { get; set; }

        /// <summary>
        /// The width of the item.
        /// </summary>
        public double Width { get; set; }

        /// <summary>
        /// The height of the item.
        /// </summary>
        public double Height { get; set; }
    }
}
