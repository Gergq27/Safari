using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Threading;

namespace CyberKnights_Szafari.Model
{
    public class SafariTimer : ISafariTimer
    {
        public event EventHandler? Tick;
        private DispatcherTimer _timer = new DispatcherTimer();
        public SafariTimer()
        {
            _timer.Interval = TimeSpan.FromMilliseconds(1000/60); // 60 FPS
            _timer.Tick += Timer_Tick;
        }
        private void Timer_Tick(object? sender, EventArgs e)
        {
            Tick?.Invoke(this, EventArgs.Empty);
        }
        public void Start()
        {
            _timer.Start();
        }
        public void Stop()
        {
            _timer.Stop();
        }
    }
}
