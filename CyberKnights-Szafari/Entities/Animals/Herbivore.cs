using CyberKnights_Szafari.Entities.Landmarks;
using CyberKnights_Szafari.Entities.Plants;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CyberKnights_Szafari.Entities.Animals
{
    public abstract class Herbivore : Animal
    {
        #region Fields
        /// <summary>
        /// Tárolja a már látott növényeket.
        /// </summary>
        protected List<Plant> _knownPlants = new List<Plant>();
 

        #endregion

        #region Constructor
        protected Herbivore(Double x, Double y, int r) : base(x, y, r)
        {

        }
        #endregion

        #region Public Methods
        /// <summary>
        /// Hozzáad egy növényt a már látott növények listájához.
        /// </summary>
        /// <param name="plant"></param>
        public void AddPlant(Plant plant)
        {
            if (!_knownPlants.Contains(plant))
            {
                _knownPlants.Add(plant);
            }
        }

        /// <summary>
        /// Ez eggyel lépteti az állatot.
        /// </summary>
        public override void StepAnimal()
        {
            //Ha még nincs semmi akció, akkor meg kell nézni, hogy kell e valamit csinálni
            if (_state == AnimalState.None)
            {
                //TODO
            }
        }
        #endregion


    }
}
