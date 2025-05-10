using CyberKnights_Szafari.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Transactions;

namespace CyberKnights_Szafari.Entities.Animals
{
    /// <summary>
    /// Az állatok működéséhez szükséges interface.
    /// </summary>
    public interface IAnimal
    {
        /// <summary>
        /// A szafari park szélessége.
        /// </summary>
        public double ParkWidth { get; }

        /// <summary>
        /// A szafari park magassága.
        /// </summary>
        public double ParkHeight { get; }

        /// <summary>
        /// A látóhatár sugara, amely meghatározza, hogy az állatok milyen messzire látnak.
        /// </summary>
        public double ViewHorizonRadius { get; }

        /// <summary>
        /// A játék sebességének szorzója.
        /// </summary>
        public double GameSpeed { get; }

        /// <summary>
        /// A játék nehézségi szintje.
        /// </summary>
        public Difficulty Difficulty { get; }

        /// <summary>
        /// Megkeresi az összes entitást a megadott körön belül.
        /// </summary>
        /// <param name="x">A kör középpontjának X koordinátája.</param>
        /// <param name="y">A kör középpontjának Y koordinátája.</param>
        /// <param name="radius">A kör sugara.</param>
        /// <returns>A körön belüli entitások listája.</returns>
        public List<Entity> GetEntitiesInRadius(double x, double y, double radius);

        /// <summary>
        /// Létrehoz egy új entitást a megadott típus és koordináták alapján.
        /// </summary>
        /// <param name="type">Az entitás típusa.</param>
        /// <param name="x">Az entitás X koordinátája.</param>
        /// <param name="y">Az entitás Y koordinátája.</param>
        public void CreateEntity(String? type, Double x, Double y);

        /// <summary>
        /// Törli a megadott entitást a szafariból.
        /// </summary>
        /// <param name="e">A törlendő entitás.</param>
        public void DeleteEntity(Entity e);
    }
}

