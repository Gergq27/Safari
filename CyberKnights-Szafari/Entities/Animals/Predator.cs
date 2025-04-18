using CyberKnights_Szafari.Entities.Landmarks;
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

        #endregion

        #region Constructor
        protected Predator(Double x, Double y, int r) : base(x, y, r)
        {

        }
        #endregion

        #region Public Methods
        /// <summary>
        /// Tölti az állat által ismert entitásokat.
        /// </summary>
        public override void SeenEntities(List<Entity> entities, double viewHorizonRadius)
        {

            //Kitörlünk minden a látósugáron belüli dolgokat
            _knownWaters.RemoveAll(water => Math.Sqrt(Math.Pow(water.X - X, 2) + Math.Pow(water.Y - Y, 2)) <= viewHorizonRadius);
            _knownOtherAnimals.RemoveAll(animal => Math.Sqrt(Math.Pow(animal.X - X, 2) + Math.Pow(animal.Y - Y, 2)) <= viewHorizonRadius);
            
            //Belepakoljuk a listákba azt, ami még nicns benne
            foreach (Entity entity in entities)
            {
                if (entity is Water water && !_knownWaters.Contains(water))
                {
                    _knownWaters.Add(water);
                }
                else if (entity is Animal animal && !_knownOtherAnimals.Contains(animal) && animal != this)
                {
                    _knownOtherAnimals.Add(animal);
                }
            }
            

        }

        protected override void SelectTarget()
        {
            //Szomjúság
            if (_state == AnimalState.Group && Thirst > 20)
            {
                //Keressük a legközelebbi vizet
                Water? nearestWater = null;
                Double nearestDistance = Double.MaxValue;
                foreach (Water water in _knownWaters)
                {
                    Double distance = Math.Sqrt(Math.Pow(water.X - X, 2) + Math.Pow(water.Y - Y, 2));
                    if (distance < nearestDistance)
                    {
                        nearestDistance = distance;
                        nearestWater = water;
                    }
                }
                //Ha van víz, akkor menjünk oda
                if (nearestWater != null)
                {
                    _target = nearestWater;
                    _state = AnimalState.Thirsty;
                }
            }
            //Éhség
            else if (_state == AnimalState.Group && Hunger > 20)
            {
                //megkeressük a legközelebbi prédát, aki növényevő
                Animal? nearestAnimal = null;
                Double nearestDistance = Double.MaxValue;
                foreach (Animal animal in _knownOtherAnimals)
                {
                    if (animal is Herbivore herbivore)
                    {
                        Double distance = Math.Sqrt(Math.Pow(herbivore.X - X, 2) + Math.Pow(herbivore.Y - Y, 2));
                        if (distance < nearestDistance)
                        {
                            nearestDistance = distance;
                            nearestAnimal = herbivore;
                        }
                    }
                }
                //Ha van prédánk, akkor menjünk oda
                if (nearestAnimal != null)
                {
                    _target = nearestAnimal;
                    _state = AnimalState.Hungry;
                }

            }
            //Egyébként pedig a csordában maradunk
            else
            {
                _state = AnimalState.Group;
                //Keressük a legközelebbi csordatársat, aki velünk egytípusú
                Predator? nearestAnimal = null;
                Double nearestDistance = Double.MaxValue;
                foreach (Animal animal in _knownOtherAnimals)
                {
                    if (animal is Predator predator && predator.GetType() == GetType() && predator._state == AnimalState.Group && predator!=this)
                    {
                        Double distance = Math.Sqrt(Math.Pow(predator.X - X, 2) + Math.Pow(predator.Y - Y, 2));
                        if (distance < nearestDistance)
                        {
                            nearestDistance = distance;
                            nearestAnimal = predator;
                        }
                    }
                }
                //Ha van csordatársunk, akkor menjünk oda
                if (nearestAnimal != null)
                {
                    _target = nearestAnimal;
                    _state = AnimalState.Group;
                }
            }

        }

        /// <summary>
        /// Ez mozgatja az állatot.
        /// </summary>
        protected override void MoveAnimal(double stepSize)
        {
            //Ha nincs target, akkor megállunk
            if (_target == null) return;
            //egyébként pedig lépünk a cél felé
            Double distance = Math.Sqrt(Math.Pow(_target.X - X, 2) + Math.Pow(_target.Y - Y, 2));
            if (distance > 10) //EZ ITT A THRESHOLD
            {
                //Lépés irányának kiszámítása
                Double stepX = (_target.X - X) / distance;
                Double stepY = (_target.Y - Y) / distance;
                //Lépés
                X += stepX * stepSize;
                Y += stepY * stepSize;
            }
            //Ha elértük a célt, akkor állítsuk le
            if (distance < 10)
            {
                _target = null;
                //Ha víz volt a cél, akkor igyunk
                if (_target is Water)
                {
                    Thirst = 0;
                }
                //Ha növény volt a cél, akkor együnk
                else if (_target is Plant)
                {
                    Hunger = 0;
                }
                //Maradjunk a csordában
                _state = AnimalState.Group;
            }
        }

        /// <summary>
        /// Ez eggyel lépteti az állatot.
        /// </summary>
        public override void StepAnimal(double stepSize)
        {
            SelectTarget();
            MoveAnimal(stepSize);
        }


        #endregion
    }
}
