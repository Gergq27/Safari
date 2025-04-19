using CyberKnights_Szafari.Entities.Landmarks;
using CyberKnights_Szafari.Entities.Plants;
using System;
using System.Collections.Generic;
using System.Diagnostics;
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
            yearsToReproduce = 2000;
        }
        /// <summary>
        /// Tölti az állat által ismert entitásokat.
        /// </summary>
        /// <param name="entities"></param>
        public override void SeenEntities(List<Entity> entities, double viewHorizonRadius)
        {
            //Töröljük a látosugáron belüli dolgokat
            for (int i = _knownWaters.Count - 1; i >= 0; i--)
            {
                if (Math.Sqrt(Math.Pow(_knownWaters[i].X - X, 2) + Math.Pow(_knownWaters[i].Y - Y, 2)) <= viewHorizonRadius)
                {
                    _knownWaters.RemoveAt(i);
                }
            }
            for (int i = _knownPlants.Count - 1; i >= 0; i--)
            {
                if (Math.Sqrt(Math.Pow(_knownPlants[i].X - X, 2) + Math.Pow(_knownPlants[i].Y - Y, 2)) <= viewHorizonRadius)
                {
                    _knownPlants.RemoveAt(i);
                }
            }
            for (int i = _knownOtherAnimals.Count - 1; i >= 0; i--)
            {
                if (Math.Sqrt(Math.Pow(_knownOtherAnimals[i].X - X, 2) + Math.Pow(_knownOtherAnimals[i].Y - Y, 2)) <= viewHorizonRadius)
                {
                    _knownOtherAnimals.RemoveAt(i);
                }
            }

            //Belepakoljuk a listákba azt, ami még nicns benne
            foreach (Entity entity in entities)
            {
                if (entity is Water water && !_knownWaters.Contains(water))
                {
                    _knownWaters.Add(water);
                }
                else if (entity is Plant plant && !_knownPlants.Contains(plant))
                {
                    _knownPlants.Add(plant);
                }
                else if (entity is Animal animal && !_knownOtherAnimals.Contains(animal) && animal != this)
                {
                    _knownOtherAnimals.Add(animal);
                }
            }
        }


        /// <summary>
        /// Ez eggyel lépteti az állatot.
        /// </summary>
        protected override void SelectTarget()
        {
            if (_target != null) return;

            //Szomjas -e
            if (Thirst > Animal._maxThirst / 2 && Thirst > Hunger)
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
                    return;
                }
            }
            //Éhes -e
            if (Hunger > Animal._maxHunger / 2 && Hunger > Thirst)
            {
                //Keressük a legközelebbi növényt
                Plant? nearestPlant = null;
                Double nearestDistance = Double.MaxValue;
                foreach (Plant plant in _knownPlants)
                {
                    Double distance = Math.Sqrt(Math.Pow(plant.X - X, 2) + Math.Pow(plant.Y - Y, 2));
                    if (distance < nearestDistance)
                    {
                        nearestDistance = distance;
                        nearestPlant = plant;
                    }
                }
                //Ha van növény, akkor menjünk oda
                if (nearestPlant != null)
                {
                    _target = nearestPlant;
                    _state = AnimalState.Hungry;
                    return;
                }
            }
            //Most random döntünk arról, hogy a csordában akarunk -e maradni, vagy random mozgunk
            Random rand = new Random();
            if (rand.Next(0, 100) < 60)
            {
                //Random helyre mozgás
                Random random = new Random();
                double randomX = random.NextDouble() * 100; // Random X koordináta
                double randomY = random.NextDouble() * 100; // Random Y koordináta
                DummyEntity de = new DummyEntity(this.X + (randomX - 50) * (Math.Pow(-1, random.Next(0, 2))), this.Y + (randomY - 50) * (Math.Pow(-1, random.Next(0, 2))));
                _target = de;
                _state = AnimalState.Random;
                return;
            }
            else
            {
                //Ha van csordatársunk, akkor menjünk oda
                if (_knownOtherAnimals.Count > 0)
                {
                    //Keressük a legközelebbi csordatársat, aki velünk egytípusú
                    Herbivore? nearestAnimal = null;
                    Double nearestDistance = Double.MaxValue;
                    foreach (Animal animal in _knownOtherAnimals)
                    {
                        if (animal is Herbivore otherAnimal && otherAnimal.GetType() == GetType() && otherAnimal != this)
                        {
                            Double distance = Math.Sqrt(Math.Pow(otherAnimal.X - X, 2) + Math.Pow(otherAnimal.Y - Y, 2));
                            if (distance < nearestDistance)
                            {
                                nearestDistance = distance;
                                nearestAnimal = otherAnimal;
                            }
                        }
                    }
                    // Ha van csordatársunk, akkor menjünk oda
                    if (nearestAnimal != null)
                    {
                        _target = nearestAnimal;
                        _state = AnimalState.Group;
                        return;
                    }
                }
            }
        }

        /// <summary>
        /// Ez mozgatja az állatot.
        /// </summary>
        protected override void MoveAnimal(double stepSize)
        {
            if (_target == null) return;
            //Mindig mozogjunk a cél fele
            double distance = Math.Sqrt(Math.Pow(_target.X - X, 2) + Math.Pow(_target.Y - Y, 2));
            //Odaérünk -e?
            if (distance < 10)
            {
                //Ha víz volt a cél, akkor igyunk
                if (_target is Water)
                {
                    Water water = (Water)_target;
                    double drunk = water.Drink(Thirst);
                    Thirst -= drunk;
                }
                //Ha növény volt a cél, akkor együnk
                else if (_target is Plant)
                {
                    Plant plant = (Plant)_target;
                    double eaten = plant.Eat(Hunger);
                    Hunger -= eaten;
                }
                _target = null;
            }
            else
            {
                //Mozgunk a cél felé
                //Lépés irányának kiszámítása
                Double stepX = (_target.X - X) / distance;
                Double stepY = (_target.Y - Y) / distance;

                //Lépés
                X += stepX * stepSize;
                Y += stepY * stepSize;
            }
        }

        /// <summary>
        /// Ez eggyel lépteti az állatot.
        /// </summary>
        public override void StepAnimal(double stepSize)
        {
            //Kellene fogyniuk a víznek és az ételnek
            this.Hunger += _hungerRate;
            this.Thirst += _thirstRate;
            this.yearsToReproduce -= 1; if (yearsToReproduce < 0) yearsToReproduce = 0;
            this.Age += 1;
            SelectTarget();
            MoveAnimal(stepSize);

            //DEBUG
            Debug.WriteLine(
            $"Hunger: {Hunger:F2}, " +
            $"Thirst: {Thirst:F2}, " +
            $"AnimalState: {_state}, " +
            $"Target: {_target?.GetType().Name}, " +
            $"YRP: {yearsToReproduce}, " +
            $"Age: {Age}"
            );
        }
        #endregion


    }
}
