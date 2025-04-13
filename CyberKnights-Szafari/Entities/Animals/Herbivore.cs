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

        }
        /// <summary>
        /// Tölti az állat által ismert entitásokat.
        /// </summary>
        /// <param name="entities"></param>
        public override void SeenEntities(List<Entity> entities)
        {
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
            // Szomjúság
            if (_state == AnimalState.Group && Thirst > 3 && Thirst > Hunger)
            {
                // Keressük a legközelebbi vizet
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
                // Ha van víz, akkor menjünk oda
                if (nearestWater != null)
                {
                    _target = nearestWater;
                    _state = AnimalState.Thirsty;
                }
            }
            // Éhség
            else if (_state == AnimalState.Group && Hunger > 3 && Hunger > Thirst)
            {
                // Keressük a legközelebbi növényt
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
                // Ha van növény, akkor menjünk oda
                if (nearestPlant != null)
                {
                    _target = nearestPlant;
                    _state = AnimalState.Hungry;
                }
            }
            // Egyébként pedig a csordában maradunk
            else
            {
                _state = AnimalState.Group;
                // Keressük a legközelebbi csordatársat, aki velünk egytípusú
                Herbivore? nearestAnimal = null;
                Double nearestDistance = Double.MaxValue;
                foreach (Animal animal in _knownOtherAnimals)
                {
                    if (animal is Herbivore otherAnimal && otherAnimal.GetType() == GetType() && otherAnimal._state == AnimalState.Group && otherAnimal != this)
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
                }
            }
        }

        /// <summary>
        /// Ez mozgatja az állatot.
        /// </summary>
        protected override void MoveAnimal(double stepSize)
        {
            //Ha nincs target, akkor random
            if (_target == null)
            {
                Random rand = new Random();
                X += (rand.NextDouble()-0.5)*2 * stepSize;
                Y += (rand.NextDouble()-0.5)*2 * stepSize;
                return;
            }
            //Ha csordában akarunk maradni
            if (_state == AnimalState.Group && _target!=null)
            {
                //Néha oda is mozgunk, néha random megyünk valamennyit
                Random rand = new Random();
                if(rand.Next(0,100)<20)
                {
                    X += (rand.NextDouble() - 0.5) * 2 * stepSize;
                    Y += (rand.NextDouble() - 0.5) * 2 * stepSize;
                }
                else
                {
                    //megyünk a csordatársunkhoz
                    Double d = Math.Sqrt(Math.Pow(_target.X - X, 2) + Math.Pow(_target.Y - Y, 2));
                    //random kiválaszjuk, hogy mennyrie közel
                    double wantedDistance = rand.Next(10,50);
                    if (d > wantedDistance)
                    {
                        //Lépés irányának kiszámítása
                        Double stepX = (_target.X - X) / d;
                        Double stepY = (_target.Y - Y) / d;
                        //Lépés
                        X += stepX * stepSize;
                        Y += stepY * stepSize;
                    }
                    //Ha elértük a célt, akkor állítsuk le
                    else
                    {
                        _target=null;
                        _state = AnimalState.Group;
                    }
                    return;
                }
            }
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
                //Maradjunk a csordában
                _state = AnimalState.Group;
                //A csordában maradás esetében menjünk random is valamennyit
                Random rand = new Random();
                //X += rand.NextDouble() * stepSize;
                //Y += rand.NextDouble() * stepSize;
                //Eltávolítjuk a célt
                _target = null;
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
            this.Age += 1;
            SelectTarget();
            MoveAnimal(stepSize);

            //DEBUG
            //Debug.WriteLine($"Hunger: {Hunger}, Thirst: {Thirst}, AnimalState: {_state}, Target: {_target?.GetType().Name}");
        }
        #endregion


    }
}
