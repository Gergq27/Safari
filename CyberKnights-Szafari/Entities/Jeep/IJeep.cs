using CyberKnights_Szafari.Roads;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace CyberKnights_Szafari.Entities.Jeep
{
    /// <summary>
    /// A jeep működéséhez szükséges interface.
    /// </summary>
    public interface IJeep
    {
        public int Money { get;  set; }
        public List<Entity> Entities { get; }
        public List<Road> Roads { get; }
        public List<Entity> GetEntitiesInRadius(double x, double y, double radius);
        public double ViewHorizonRadius { get; }
        public double GameSpeed { get; }
    }
}
