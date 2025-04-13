using CyberKnights_Szafari.Entities.Plants;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CyberKnights_Szafari.Entities.Animals
{
    public abstract class Predator : Animal
    {
        #region Fields
        /// <summary>
        /// Tárolja a már látott prédákat.
        /// </summary>
        protected List<Animal> _knownPreys = new List<Animal>();
        #endregion

        #region Constructor
        protected Predator(Double x, Double y, int r) : base(x, y, r)
        {

        }
        #endregion

        #region Public Methods
        public void AddPrey(Animal prey)
        {
            if (!_knownPreys.Contains(prey))
            {
                _knownPreys.Add(prey);
            }
        }

        public override void StepAnimal()
        {
            throw new NotImplementedException();
        }

        #endregion
    }
}
