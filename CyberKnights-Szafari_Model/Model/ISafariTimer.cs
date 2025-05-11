using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CyberKnights_Szafari.Model
{
    /// <summary>
    /// Egy időzítő interfész, amely a szafari szimuláció időzítését kezeli.
    /// </summary>
    public interface ISafariTimer
    {
        /// <summary>
        /// Esemény, amely akkor váltódik ki, amikor az időzítő egy tick-et hajt végre.
        /// </summary>
        event EventHandler Tick;

        /// <summary>
        /// Elindítja az időzítőt.
        /// </summary>
        void Start();

        /// <summary>
        /// Leállítja az időzítőt.
        /// </summary>
        void Stop();
    }
}
