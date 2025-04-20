using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CyberKnights_Szafari.Model
{
    public class SafariTimerMock : ISafariTimer
    {
        public event EventHandler? Tick;

        public void Start() { /* Nincs szükség rá mockban */ }
        public void Stop() { /* Nincs szükség rá mockban */ }

        public void RaiseTick()
        {
            Tick?.Invoke(this, EventArgs.Empty);
        }
    }
}
