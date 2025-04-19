using CyberKnights_Szafari.Entities.Landmarks;
using CyberKnights_Szafari.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CyberKnights_Szafari.Entities.Animals
{
    public abstract class Animal : Entity
    {
        public Int32 Age;
        public double Hunger;
        public double Thirst;
        protected double _hungerRate;
        protected double _thirstRate;
        protected AnimalState _state;
        protected Entity? _target;
        public const Int32 _maxAge=10000;
        public const Int32 _maxHunger=100;
        public const Int32 _maxThirst = 100;
        public Int32 yearsToReproduce = 100;

        /// <summary>
        /// Tárolja a már látott vizeket.
        /// </summary>
        protected List<Water> _knownWaters = new List<Water>();

        /// <summary>
        /// Tárolja a rajta kívül látott állatokat a csordához.
        /// </summary>
        protected List<Animal> _knownOtherAnimals = new List<Animal>();

        protected Animal(Double x, Double y, int r) : base(x, y, r)
        {
            Age = 0;
            Hunger = 0;
            Thirst = 0;
            _state = AnimalState.Group;
            _target = null;
            //Random hunger and thirst rates
            Random random = new Random();
            _hungerRate = random.NextDouble() * 0.01 + 0.05;
            _thirstRate = random.NextDouble() * 0.01 + 0.05;
        }

        /// <summary>
        /// Az állat léptetése.
        /// </summary>
        public abstract void StepAnimal(double stepSize);

        /// <summary>
        /// Kiválasztja a célt.
        /// </summary>
        protected abstract void SelectTarget();

        /// <summary>
        /// Ez mozgatja az állatot.
        /// </summary>
        protected abstract void MoveAnimal(double stepSize);

        /// <summary>
        /// Az állat átaltal látott entitik.
        /// </summary>
        public abstract void SeenEntities(List<Entity> entities, double viewHorizonRadius);
    }
}
