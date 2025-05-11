using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;
namespace CyberKnights_Szafari.ViewModel
{
    /// <summary>
    /// Ez az osztály tárolja, hogy a felhasználó éppen milyen műveletet hajt végre az egérrel.
    /// </summary>
    public class MouseStatus
    {
        /// <summary>
        /// Az következő egérkattintás milyen műveletet fog végrehajtani.
        /// </summary>
        public MouseClickStatus status = MouseClickStatus.None;

        /// <summary>
        /// A következő egérkattintáskor végrehajtandó művelet _szabad_ paramétere.
        /// </summary>
        public String? param;

        /// <summary>
        /// Utolsó ismert poziciója az egérnek
        /// </summary>
        public (Double, Double) poz;

        public Cursor Cursor { get
            {
                switch (status)
                {
                    case MouseClickStatus.None: return Cursors.Arrow;
                    case MouseClickStatus.Panning: return Cursors.SizeAll;
                    case MouseClickStatus.PlaceEntity: return Cursors.Cross;
                    case MouseClickStatus.RoadStart: return Cursors.Cross;
                    case MouseClickStatus.RoadMove: return Cursors.Cross;
                    default: return Cursors.Arrow;
                }
            } 
        }
    }
}
