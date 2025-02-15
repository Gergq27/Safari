using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CyberKnights_Szafari.Model.Road
{

    /// <summary>
    /// Az út típus osztálya.
    /// </summary>
    public class Road
    {
        #region Fields
        /// <summary>
        /// Egy utat pontok sorozaként tárolunk.
        /// </summary>
        List<Point> _points;

        #endregion

        #region Properties
        /// <summary>
        /// Az út pontjainak listája.
        /// </summary>
        public List<Point> Points { get { return new List<Point>(_points); } }
        #endregion

        #region Constructors
        public Road(List<Point> points)
        {
            _points = new List<Point>(points);
        }
        #endregion
    }
}
