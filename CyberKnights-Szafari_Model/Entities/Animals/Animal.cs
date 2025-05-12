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
    /// <summary>
    /// Az állatokat reprezentáló absztrakt osztály.
    /// </summary>
    public abstract class Animal : Entity
    {
        /// <summary>
        /// Létrehoz egy új <see cref="Animal"/> példányt alapértelmezett értékekkel.
        /// </summary>
        protected Animal() : base(0, 0, 0)
        {
        }

        /// <summary>
        /// Az állat életkora (minden framben 1 évvel nő).
        /// </summary>
        [JsonProperty]
        public Int32 Age { get; protected set; }

        /// <summary>
        /// Az állat éhségszintje.
        /// </summary>
        [JsonProperty]
        public double Hunger { get; protected set; }

        /// <summary>
        /// Az állat szomjúságszintje.
        /// </summary>
        [JsonProperty]
        public double Thirst { get; protected set; }

        /// <summary>
        /// Az állat maximális életkora.
        /// </summary>
        [JsonProperty]
        public Int32 MaxAge { get; protected set; }

        /// <summary>
        /// Az állat maximális éhségszintje.
        /// </summary>
        [JsonProperty]
        public Int32 MaxHunger { get; protected set; }

        /// <summary>
        /// Az állat maximális szomjúságszintje.
        /// </summary>
        [JsonProperty]
        public Int32 MaxThirst { get; protected set; }

        /// <summary>
        /// Az évek száma, amely után az állat képes szaporodni.
        /// </summary>
        [JsonProperty]
        public Int32 YearsToReproduce { get; protected set; } = 100;

        /// <summary>
        /// Az állat információs szövege, amely tartalmazza az éhség- és szomjúságszintet.
        /// </summary>
        public override String Info => $"Hunger: {Hunger:F1}/{MaxHunger} Thirst: {Thirst:F1}/{MaxThirst}";

        /// <summary>
        /// Az állatot vezérlő modell interfésze.
        /// </summary>
        [JsonProperty]
        protected IAnimal _animalInterfaceToModel;

        /// <summary>
        /// Az éhség növekedési üteme.
        /// </summary>
        [JsonProperty]
        protected double _hungerRate;

        /// <summary>
        /// A szomjúság növekedési üteme.
        /// </summary>
        [JsonProperty]
        protected double _thirstRate;

        /// <summary>
        /// Az állat aktuális állapota.
        /// </summary>
        [JsonProperty]
        protected AnimalState _state;

        /// <summary>
        /// Az állat aktuális célpontja.
        /// </summary>
        [JsonProperty]
        protected Entity? _target;

        /// <summary>
        /// Az állat által ismert landmarkok listája.
        /// </summary>
        [JsonProperty]
        protected List<Landmark> _knownLandmarks = [];

        /// <summary>
        /// Az állat által ismert más állatok listája.
        /// </summary>
        [JsonProperty]
        protected List<Animal> _knownOtherAnimals = [];

        /// <summary>
        /// Újrahozzárendeli az állatot a modellhez.
        /// </summary>
        /// <param name="model">A modell, amelyhez az állatot hozzá kell rendelni.</param>
        public void ReAttach(IAnimal model)
        {
            _animalInterfaceToModel = model;
        }

        /// <summary>
        /// Létrehoz egy új <see cref="Animal"/> példányt a megadott paraméterekkel.
        /// </summary>
        /// <param name="x">Az állat X koordinátája.</param>
        /// <param name="y">Az állat Y koordinátája.</param>
        /// <param name="r">Az állat sugara.</param>
        /// <param name="animalInterfaceToModel">A modell interfésze, amelyhez az állat tartozik.</param>
        protected Animal(Double x, Double y, int r, IAnimal animalInterfaceToModel) : base(x, y, r)
        {
            Age = 0;
            Hunger = 0;
            Thirst = 0;
            _state = AnimalState.Group;
            _target = null;
            _animalInterfaceToModel = animalInterfaceToModel;

            if(_animalInterfaceToModel == null)
            {
                return;
            }

            Random random = new();

            // Az éhség és szomjúság növekedési ütemének beállítása a nehézségi szint alapján.
            switch (_animalInterfaceToModel.Difficulty)
            {
                case Difficulty.Easy:
                    _hungerRate = random.NextDouble() * 0.0001 + 0.005;
                    _thirstRate = random.NextDouble() * 0.0002 + 0.005;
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
        /// Frissíti az állat memóriáját, eltávolítva a már nem létező entitásokat, és hozzáadva az újakat.
        /// </summary>
        protected void UpdateAnimalMemory()
        {
            // Ki kell törölni a mostani látósugáron belüli entitásokat.
            List<Landmark> landmarksToRemove = [];
            List<Animal> animalsToRemove = [];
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

            // Hozzáadja a mostani látósugáron belüli entitásokat.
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
        /// Az állat léptetése, amely frissíti az állapotát és mozgatja.
        /// </summary>
        /// <returns>Az új állat típusa, ha szaporodás történt; különben null.</returns>
        public String StepAnimal()
        {
            // Az éhség és szomjúság növelése.
            this.Hunger += _hungerRate * _animalInterfaceToModel.GameSpeed;
            this.Thirst += _thirstRate * _animalInterfaceToModel.GameSpeed;
            this.YearsToReproduce -= (int)(1 * _animalInterfaceToModel.GameSpeed);
            if (YearsToReproduce < 0) YearsToReproduce = 0;
            this.Age += 1;

            String newAnimal = null!;

            UpdateAnimalMemory();
            SelectTarget();
            newAnimal = (MoveAnimal(_animalInterfaceToModel.GameSpeed));
            CheckIfDead();

            // DEBUG információk kiírása.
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

        /// <summary>
        /// Az állat célpontjának kiválasztása.
        /// </summary>
        protected abstract void SelectTarget();

        /// <summary>
        /// Az állat mozgatása a megadott lépésmérettel.
        /// </summary>
        /// <param name="stepSize">A lépés mérete.</param>
        /// <returns>Az új állat típusa, ha szaporodás történt; különben null.</returns>
        protected abstract String MoveAnimal(double stepSize);

        /// <summary>
        /// Ellenőrzi, hogy az állat meghalt-e, és ha igen, eltávolítja a modellből.
        /// </summary>
        protected void CheckIfDead()
        {
            if (Hunger >= MaxHunger || Thirst >= MaxThirst || Age >= MaxAge)
            {
                _animalInterfaceToModel.DeleteEntity(this);
            }
        }

        /// <summary>
        /// Az állat azonnali megölése.
        /// </summary>
        public void Kill()
        {
            this.Age = MaxAge;
        }
    }
}
