using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CyberKnights_Szafari_Model.Model.Time
{
    public enum TimeOfDay
    {
        Daytime,
        Night,
    }

    public static class TimeOfDayExtensions
    {
        public static TimeOfDay GetTimeOfDay(this TimeSpan time)
        {
            if (time.Hours >= 6 && time.Hours < 18)
            {
                return TimeOfDay.Daytime;
            }
            else
            {
                return TimeOfDay.Night;
            }
        }
    }
}
