using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CyberKnights_Szafari.Entities
{
    public abstract class Entity
    {
        [JsonProperty]
        public Double X { set; get; }
        [JsonProperty]
        public Double Y { set; get; }
        [JsonProperty]
        public Double Angle { get; set; } = 0;
        [JsonProperty]
        public Int32 Radius { protected set; get; }
        [JsonProperty]
        public Int32 Price { protected set; get; }
        [JsonProperty]
        public bool IsVisible { get; set; }
        [JsonProperty]
        public virtual String Info => "N/A";

        protected Entity(Double x, Double y, int r)
        {
            Radius = r;
            X = x;
            Y = y;
            IsVisible = true;
        }
    }
}
