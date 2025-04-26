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
        public double ParkWidth { get; }
        public double ParkHeight { get; }
        public double ViewHorizonRadius { get; }
        public double GameSpeed { get; }
        public Difficulty Difficulty { get; }
        public List<Entity> GetEntitiesInRadius(double x, double y, double radius);
        public void CreateEntity(String? type, Double x, Double y);
        public void DeleteEntity(Entity e);
    }
}
