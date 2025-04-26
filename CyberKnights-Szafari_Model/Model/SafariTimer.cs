using System;
using System.Threading;

namespace CyberKnights_Szafari.Model
{
    /// <summary>
    /// 60 FPS (~16,67 ms) platform-független időzítő,
    /// amely a konstruáláskor érvényes SynchronizationContext-re marshal-olja a Tick eseményt.
    /// </summary>
    public sealed class SafariTimer : ISafariTimer, IDisposable
    {
        public event EventHandler? Tick;

        private readonly TimeSpan _interval = TimeSpan.FromMilliseconds(1000d / 60);
        private readonly Timer _timer;
        private readonly SynchronizationContext? _syncContext;

        public SafariTimer()
        {
            _syncContext = SynchronizationContext.Current;              // UI-szálon hozd létre!
            _timer = new Timer(OnTimer, null,
                                     Timeout.InfiniteTimeSpan,
                                     Timeout.InfiniteTimeSpan);
        }

        private void OnTimer(object? _)
        {
            // Ha van dispatcher-képességű context: oda postolunk, különben direkt hívás
            if (_syncContext is not null)
            {
                _syncContext.Post(static state =>
                {
                    var self = (SafariTimer)state!;
                    self.Tick?.Invoke(self, EventArgs.Empty);
                }, this);
            }
            else
            {
                Tick?.Invoke(this, EventArgs.Empty);
            }
        }

        public void Start() => _timer.Change(TimeSpan.Zero, _interval);

        public void Stop() => _timer.Change(Timeout.InfiniteTimeSpan, Timeout.InfiniteTimeSpan);

        public void Dispose() => _timer.Dispose();
    }
}
