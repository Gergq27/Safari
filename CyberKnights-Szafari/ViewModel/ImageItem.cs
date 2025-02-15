using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CyberKnights_Szafari.ViewModel
{
    public class ImageItem
    {
        /// <summary>
        /// Path to the image file.
        /// </summary>
        public string? ImagePath { get; set; }
        /// <summary>
        /// Image width.
        /// </summary>
        public double Width { get; set; }
        /// <summary>
        /// Image height.
        /// </summary>
        public double Height { get; set; }
        /// <summary>
        /// X coordinate of the image.
        /// </summary>
        public double X { get; set; }
        /// <summary>
        /// Y coordinate of the image.
        /// </summary>
        public double Y { get; set; }
    }
}
