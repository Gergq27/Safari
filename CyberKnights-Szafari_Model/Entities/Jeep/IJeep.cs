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
        /// <summary>
        /// A játékos aktuális pénzmennyisége.
        /// </summary>
        public int Money { get; set; }

        /// <summary>
        /// A szafariban található összes entitás listája.
        /// </summary>
        public List<Entity> Entities { get; }

        /// <summary>
        /// A szafariban található összes út listája.
        /// </summary>
        public List<Road> Roads { get; }

        /// <summary>
        /// Megkeresi az összes entitást a megadott körön belül.
        /// </summary>
        /// <param name="x">A kör középpontjának X koordinátája.</param>
        /// <param name="y">A kör középpontjának Y koordinátája.</param>
        /// <param name="radius">A kör sugara.</param>
        /// <returns>A körön belüli entitások listája.</returns>
        public List<Entity> GetEntitiesInRadius(double x, double y, double radius);

        /// <summary>
        /// A látóhatár sugara, amely meghatározza, hogy az entitások milyen messzire látnak.
        /// </summary>
        public double ViewHorizonRadius { get; }

        /// <summary>
        /// A játék sebességének szorzója.
        /// </summary>
        public double GameSpeed { get; }
    }
}

