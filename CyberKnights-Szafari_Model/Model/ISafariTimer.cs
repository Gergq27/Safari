using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CyberKnights_Szafari.Model
{
    public interface ISafariTimer
    {
        event EventHandler Tick;
        void Start();
        void Stop();
    }
}
