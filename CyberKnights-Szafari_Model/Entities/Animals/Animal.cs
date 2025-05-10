using CyberKnights_Szafari.Entities.Landmarks;
using CyberKnights_Szafari.Model;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Reflection.Emit;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace CyberKnights_Szafari.Entities.Animals
{
    public abstract class Animal : Entity
    {
        protected Animal() : base(0, 0, 0)
        {
        }
        public Int32 Age { get; protected set; } //Az állat életkorát tárolja (minden framben 1 év)
        public double Hunger { get; protected set; } 
        public double Thirst { get; protected set; }
        public Int32 MaxAge { get; protected set; }
        public Int32 MaxHunger { get; protected set; }
        public Int32 MaxThirst { get; protected set; }
        public Int32 YearsToReproduce { get; protected set; } = 100;
        public override String Info => $"Hunger: {Hunger:F1}/{MaxHunger} Thirst: {Thirst:F1}/{MaxThirst}";

        [JsonProperty]
        protected IAnimal _animalInterfaceToModel;
        [JsonProperty]
        protected double _hungerRate;
        [JsonProperty]
        protected double _thirstRate;
        [JsonProperty]
        protected AnimalState _state;
        [JsonProperty]
        protected Entity? _target;
        [JsonProperty]
        protected List<Landmark> _knownLandmarks = new List<Landmark>();
        [JsonProperty]
        protected List<Animal> _knownOtherAnimals = new List<Animal>();

        public void ReAttach(IAnimal model)
        {
            _animalInterfaceToModel = model;
        }


        protected Animal(Double x, Double y, int r, IAnimal animalInterfaceToModel) : base(x, y, r)
        {
            Age = 0;
            Hunger = 0;
            Thirst = 0;
            _state = AnimalState.Group;
            _target = null;
            _animalInterfaceToModel = animalInterfaceToModel;

            Random random = new Random();
            //Random hunger and thirst rates depending on the difficulty
            
            switch(_animalInterfaceToModel.Difficulty)
            {
                case Difficulty.Easy:
                    _hungerRate = random.NextDouble() * 0.001 + 0.005;
                    _thirstRate = random.NextDouble() * 0.002 + 0.005;
                    MaxAge = 20000;
                    MaxHunger = 150;
                    MaxThirst = 150;
                    break;
                case Difficulty.Medium:
                    _hungerRate = random.NextDouble() * 0.002 + 0.05;
                    _thirstRate = random.NextDouble() * 0.002 + 0.05;
                    MaxAge = 10000;
                    MaxHunger = 100;
                    MaxThirst = 100;
                    break;
                case Difficulty.Hard:
                    _hungerRate = random.NextDouble() * 0.003 + 0.05;
                    _thirstRate = random.NextDouble() * 0.003 + 0.05;
                    MaxAge = 5000;
                    MaxHunger = 80;
                    MaxThirst = 80;
                    break;
            }
        }

        /// <summary>
        /// Okosan frissíti az állat memóriáját. A már nem létező entitásokat törli a memóriából, és a látósugáron belüli újakat hozzáadja.
        /// </summary>
        protected void UpdateAnimalMemory()
        {
            //Ki kell törölni a mostani látósugáron belüli entitásokat
            List<Landmark> landmarksToRemove = new List<Landmark>();
            List<Animal> animalsToRemove = new List<Animal>();
            foreach (Landmark landmark in _knownLandmarks)
            {
                if (Math.Sqrt(Math.Pow(landmark.X - X, 2) + Math.Pow(landmark.Y - Y, 2)) <= _animalInterfaceToModel.ViewHorizonRadius)
                {
                    landmarksToRemove.Add(landmark);
                }
            }
            foreach (Animal animal in _knownOtherAnimals)
            {
                if (Math.Sqrt(Math.Pow(animal.X - X, 2) + Math.Pow(animal.Y - Y, 2)) <= _animalInterfaceToModel.ViewHorizonRadius)
                {
                    animalsToRemove.Add(animal);
                }
            }
            foreach (Landmark landmark in landmarksToRemove)
            {
                _knownLandmarks.Remove(landmark);
            }
            foreach (Animal animal in animalsToRemove)
            {
                _knownOtherAnimals.Remove(animal);
            }
            //Belepakolni a mostani látósugáron belüli entitásokat
            List<Entity> entities = _animalInterfaceToModel.GetEntitiesInRadius(X, Y, _animalInterfaceToModel.ViewHorizonRadius);
            foreach (Entity entity in entities)
            {
                if (entity is Landmark landmark && !_knownLandmarks.Contains(landmark))
                {
                    _knownLandmarks.Add(landmark);
                }
                else if (entity is Animal animal && !_knownOtherAnimals.Contains(animal) && animal != this)
                {
                    _knownOtherAnimals.Add(animal);
                }
            }
        }

        /// <summary>
        /// Az állat léptetése.
        /// </summary>
        public String StepAnimal()
        {
            //Kellene fogyniuk a víznek és az ételnek
            this.Hunger += _hungerRate*_animalInterfaceToModel.GameSpeed;
            this.Thirst += _thirstRate* _animalInterfaceToModel.GameSpeed;
            this.YearsToReproduce -= (int)(1*_animalInterfaceToModel.GameSpeed); if (YearsToReproduce < 0) YearsToReproduce = 0;
            this.Age += 1;

            String newAnimal = null!;

            UpdateAnimalMemory();
            SelectTarget();
            newAnimal = (MoveAnimal(_animalInterfaceToModel.GameSpeed));
            CheckIfDead();
            
            
            //DEBUG
            Debug.WriteLine(
                $"Hunger: {Hunger:F2}, " +
                $"Thirst: {Thirst:F2}, " +
                $"AnimalState: {_state}, " +
                $"Target: {_target?.GetType().Name}, " +
                $"YRP: {YearsToReproduce}, " +
                $"Age: {Age}" +
                $"L: {_knownLandmarks.Count}, " +
                $"A: {_knownOtherAnimals.Count}, " 
                );
            return newAnimal;
        }
        protected abstract void SelectTarget();
        protected abstract String MoveAnimal(double stepSize);

        protected void CheckIfDead()
        {
            if (Hunger >= MaxHunger || Thirst >= MaxThirst || Age >= MaxAge)
            {
                _animalInterfaceToModel.DeleteEntity(this);
            }
        }

        public void Kill()
        {
            this.Age = MaxAge;
        }
    }
}
