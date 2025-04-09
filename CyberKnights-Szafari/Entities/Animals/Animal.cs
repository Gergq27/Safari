using CyberKnights_Szafari.Entities.Landmarks;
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
        public Int32 Hunger;
        public Int32 Thirst;
        protected AnimalState _state;
        protected Entity? _target;

        /// <summary>
        /// Tárolja a már látott vizeket.
        /// </summary>
        protected List<Water> _knownWaters = new List<Water>();

        protected Animal(Double x, Double y, int r) : base(x, y, r)
        {
            Age = 0;
            Hunger = 0;
            Thirst = 0;
            _state = AnimalState.None;
            _target = null;
        }

        /// <summary>
        /// Hozzáad egy vízforrást a már látott vizek listájához.
        /// </summary>
        public void AddWater(Water water)
        {
            if (!_knownWaters.Contains(water))
            {
                _knownWaters.Add(water);
            }
        }
        /// <summary>
        /// Az állat léptetése.
        /// </summary>
        public abstract void StepAnimal();
    }
}
