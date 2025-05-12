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
    public abstract class Predator : Animal
    {
        #region Constructor
        protected Predator() : base() { }
        protected Predator(Double x, Double y, int r, IAnimal animalInterfaceToModel) : base(x, y, r, animalInterfaceToModel) { }
        #endregion

        /// <summary>
        /// Kiválasztja a célt, ahova az állat menni fog.
        /// </summary>
        protected override void SelectTarget()
        {
            if (_target != null) return;
            //Szomjas -e
            if (Thirst > MaxThirst / 3 && Thirst >= Hunger)
            {
                //Keressük a legközelebbi vizet
                Water? nearestWater = null;
                Double nearestDistance = Double.MaxValue;
                foreach (Landmark landmark in _knownLandmarks)
                {
                    if (landmark is Water water)
                    {
                        Double distance = Math.Sqrt(Math.Pow(water.X - X, 2) + Math.Pow(water.Y - Y, 2));
                        if (distance < nearestDistance)
                        {
                            nearestDistance = distance;
                            nearestWater = water;
                        }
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
            if (Hunger > MaxHunger / 3 && Hunger > Thirst)
            {
                //Keressük a legközelebbi prédát, ami növényevő
                Herbivore? herbivore = null;
                Double nearestDistance = Double.MaxValue;
                foreach (Animal animal in _knownOtherAnimals)
                {
                    if (animal is Herbivore otherAnimal)
                    {
                        Double distance = Math.Sqrt(Math.Pow(otherAnimal.X - X, 2) + Math.Pow(otherAnimal.Y - Y, 2));
                        if (distance < nearestDistance)
                        {
                            nearestDistance = distance;
                            herbivore = otherAnimal;
                        }
                    }
                }
                //Ha van prédánk, akkor menjünk oda
                if (herbivore != null)
                {
                    _target = herbivore;
                    _state = AnimalState.Hungry;
                    return;
                }
            }
            //Most random döntünk arról, hogy a csordában akarunk -e maradni, vagy random mozgunk
            Random rand = new();
            if (rand.Next(0, 100) < 20)
            {
                //Random helyre mozgás
                Random random = new();
                double randomX = random.NextDouble() * (_animalInterfaceToModel.ParkWidth / 8); // Random X koordináta
                double randomY = random.NextDouble() * (_animalInterfaceToModel.ParkHeight / 8); // Random Y koordináta
                DummyEntity de = new(this.X + (randomX - 50) * (Math.Pow(-1, random.Next(0, 2))), this.Y + (randomY - 50) * (Math.Pow(-1, random.Next(0, 2))));
                //Ez bent van -e a pályán?
                if (de.X < 0 || de.X > _animalInterfaceToModel.ParkWidth || de.Y < 0 || de.Y > _animalInterfaceToModel.ParkHeight)
                {
                    //Ha nem, akkor semmi
                    _target = null;
                    _state = AnimalState.Group;
                    return;
                }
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
                    Predator? nearestAnimal = null;
                    Double nearestDistance = Double.MaxValue;
                    foreach (Animal animal in _knownOtherAnimals)
                    {
                        if (animal is Predator otherAnimal && otherAnimal.GetType() == GetType() && otherAnimal != this)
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
        /// Ez mozgatja az állatot a target felé.
        /// </summary>
        protected override String MoveAnimal(double stepSize)
        {
            if (_target == null) return null!;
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
                //Ha preda volt a cél, akkor együk meg
                else if (_target is Herbivore)
                {
                    Herbivore herbivore = (Herbivore)_target;
                    herbivore.Kill();
                    this.Hunger = 0;
                }
                _target = null;
                return null!;
            }
            else
            {
                if (_knownOtherAnimals.Count > 0 && _target is not Water && _target is not Plant)
                {
                    //Keressük a legközelebbi csordatársat, aki velünk egytípusú
                    Predator? nearestAnimal = null;
                    Double nearestDistance = Double.MaxValue;
                    foreach (Animal animal in _knownOtherAnimals)
                    {
                        if (animal is Predator otherAnimal && otherAnimal.GetType() == GetType() && otherAnimal != this)
                        {
                            Double distance0 = Math.Sqrt(Math.Pow(otherAnimal.X - X, 2) + Math.Pow(otherAnimal.Y - Y, 2));
                            if (distance < nearestDistance)
                            {
                                nearestDistance = distance0;
                                nearestAnimal = otherAnimal;
                            }
                        }
                    }
                    if (nearestAnimal != null && nearestAnimal.YearsToReproduce == 0)
                    {
                        Random random = new();
                        if (random.Next(0, 1000) < 1 && YearsToReproduce == 0 && nearestDistance < Radius * 2)
                        {
                            this.YearsToReproduce = 1000;
                            nearestAnimal.YearsToReproduce = 1000;
                            return this.GetType().Name.ToLower();
                        }
                    }
                }

                //Mozgunk a cél felé
                //Lépés irányának kiszámítása
                Double stepX = (_target.X - X) / distance;
                Double stepY = (_target.Y - Y) / distance;

                //Lépés
                X += stepX * stepSize;
                Y += stepY * stepSize;
                return null!;
            } 
        }
    }
}
