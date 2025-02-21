using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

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
        public string? param;
    }
}
