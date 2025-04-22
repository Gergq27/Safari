using CyberKnights_Szafari.Entities;
using CyberKnights_Szafari.Entities.Animals;
using CyberKnights_Szafari.Entities.Landmarks;
using CyberKnights_Szafari.Entities.Plants;
using CyberKnights_Szafari.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Cache;
using System.Text;
using System.Threading.Tasks;

namespace SafariTest
{
    [TestClass]
    public class AnimalTest
    {
        [TestMethod]
        public void TestConstructor()
        {
            //Create interface and animal
            IAnimalMock animalMockToModel = new IAnimalMock();
            animalMockToModel.Difficulty = Difficulty.Medium;
            animalMockToModel.ParkHeight = 100;
            animalMockToModel.ParkWidth = 100;
            animalMockToModel.ViewHorizonRadius = 20;
            animalMockToModel.GameSpeed = 1;
            DummyTestAnimal animal = new DummyTestAnimal(0, 0, 25, animalMockToModel);
            //test
            Assert.IsNotNull(animal);
            Assert.AreEqual(0, animal.X);
            Assert.AreEqual(0, animal.Y);
            Assert.AreEqual(25, animal.Radius);
            Assert.AreEqual(0, animal.Hunger);
            Assert.AreEqual(0, animal.Thirst);
            Assert.AreEqual(0, animal.Age);
            Assert.AreEqual(0, animal.PublicKnownLandmarks.Count);
            Assert.AreEqual(0, animal.PublicKnownOtherAnimals.Count);
            Assert.IsTrue(animal.MaxAge > 0);
            Assert.IsTrue(animal.MaxHunger > 0);
            Assert.IsTrue(animal.MaxThirst > 0);
            Assert.AreEqual(null, animal.PublicTarget);
        }
        [TestMethod]
        public void TestCheckIfDead()
        {
            //Create interface and animal
            IAnimalMock animalMockToModel = new IAnimalMock();
            animalMockToModel.Difficulty = Difficulty.Medium;
            animalMockToModel.ParkHeight = 100;
            animalMockToModel.ParkWidth = 100;
            animalMockToModel.ViewHorizonRadius = 20;
            animalMockToModel.GameSpeed = 1;
            DummyTestAnimal animal = new DummyTestAnimal(0, 0, 25, animalMockToModel);
            animalMockToModel.entities.Add(animal);
            //Test
            animal.Age = animal.MaxAge - 1;
            animal.PublicCheckIfDead();
            Assert.AreEqual(1, animalMockToModel.entities.Count);
            animal.Age = animal.MaxAge;
            animal.PublicCheckIfDead();
            Assert.AreEqual(0, animalMockToModel.entities.Count);
        }
        [TestMethod]
        public void TestKillAnimal()
        {
            //Create interface and animal
            IAnimalMock animalMockToModel = new IAnimalMock();
            animalMockToModel.Difficulty = Difficulty.Medium;
            animalMockToModel.ParkHeight = 100;
            animalMockToModel.ParkWidth = 100;
            animalMockToModel.ViewHorizonRadius = 20;
            animalMockToModel.GameSpeed = 1;
            DummyTestAnimal animal = new DummyTestAnimal(0, 0, 25, animalMockToModel);
            animalMockToModel.entities.Add(animal);
            //Test
            Assert.AreEqual(1, animalMockToModel.entities.Count);
            animal.Kill();
            Assert.AreEqual(animal.MaxAge, animal.Age);
            animal.PublicCheckIfDead();
            Assert.AreEqual(0, animalMockToModel.entities.Count);
        }
        [TestMethod]
        public void TestDeadAnimal()
        {
            //Create interface and animal
            IAnimalMock animalMockToModel = new IAnimalMock();
            animalMockToModel.Difficulty = Difficulty.Medium;
            animalMockToModel.ParkHeight = 100;
            animalMockToModel.ParkWidth = 100;
            animalMockToModel.ViewHorizonRadius = 20;
            animalMockToModel.GameSpeed = 1;
            DummyTestAnimal animal = new DummyTestAnimal(0, 0, 25, animalMockToModel);
            animalMockToModel.entities.Add(animal);
            //Test - idővel meghal -e az állat
            Assert.AreEqual(1, animalMockToModel.entities.Count);
            for(int i = 0; i < animal.MaxAge; i++)
            {
                animal.StepAnimal();
            }
            animal.PublicCheckIfDead();
            Assert.AreEqual(0, animalMockToModel.entities.Count);
        }
        [TestMethod]
        public void TestUpdateAnimalMemory()
        {
            //Create interface and animal
            IAnimalMock animalMockToModel = new IAnimalMock();
            animalMockToModel.Difficulty = Difficulty.Medium;
            animalMockToModel.ParkHeight = 100;
            animalMockToModel.ParkWidth = 100;
            animalMockToModel.ViewHorizonRadius = 20;
            animalMockToModel.GameSpeed = 1;
            DummyTestAnimal animal = new DummyTestAnimal(0, 0, 25, animalMockToModel);
            //Teszünk még a parkba dolgokat
            Tree tree = new Tree(0, 0);
            Bush bush = new Bush(80, 80);
            animalMockToModel.entities.Add(tree);
            animalMockToModel.entities.Add(bush);
            Gazelle gazelle = new Gazelle(82,82,animalMockToModel);
            animalMockToModel.entities.Add(gazelle);
            //Ha a fához megy, látja -e?
            animal.X = 0;
            animal.Y = 0;
            animal.PublicUpdateAnimalMemory();
            Assert.AreEqual(1, animal.PublicKnownLandmarks.Count);
            Assert.IsTrue(animal.PublicKnownLandmarks.Contains(tree));
            //Most menjen a sarokba
            animal.X = 81;
            animal.Y = 81;
            animal.PublicUpdateAnimalMemory();
            Assert.AreEqual(2, animal.PublicKnownLandmarks.Count);
            Assert.IsTrue(animal.PublicKnownLandmarks.Contains(tree));
            Assert.IsTrue(animal.PublicKnownLandmarks.Contains(bush));
            Assert.AreEqual(1, animal.PublicKnownOtherAnimals.Count);
            Assert.IsTrue(animal.PublicKnownOtherAnimals.Contains(gazelle));
            //Kitöröljük a gazéllát és a busht is
            animalMockToModel.entities.Remove(bush);
            animalMockToModel.entities.Remove(gazelle);
            animal.PublicUpdateAnimalMemory();
            Assert.AreEqual(1, animal.PublicKnownLandmarks.Count);
            Assert.IsTrue(animal.PublicKnownLandmarks.Contains(tree));
            Assert.AreEqual(0, animal.PublicKnownOtherAnimals.Count);
        }
    }


    class DummyTestAnimal : Animal
    {
        public double PublicHungerRate => _hungerRate;
        public double PublicThirstRate => _thirstRate;
        public AnimalState PublicState => _state;
        public Entity? PublicTarget => _target;
        public List<Landmark> PublicKnownLandmarks => _knownLandmarks;
        public List<Animal> PublicKnownOtherAnimals => _knownOtherAnimals;

        public new int Age
        {
            get => base.Age;
            set => base.Age = value;
        }

        public DummyTestAnimal(double x, double y, int r, IAnimal animalInterfaceToModel)
            : base(x, y, r, animalInterfaceToModel)
        {
        }
        public void PublicUpdateAnimalMemory()
        {
            UpdateAnimalMemory();
        }

        public void PublicCheckIfDead()
        {
            CheckIfDead();
        }

        protected override void SelectTarget()
        {
            _target = null;
        }

        protected override void MoveAnimal(double stepSize)
        {
            X += stepSize;
            Y += stepSize;
        }
    }
    class IAnimalMock : IAnimal
    {
        public List<Entity> entities = new List<Entity>();
        public double ParkWidth { get; set; }
        public double ParkHeight { get; set; }
        public double ViewHorizonRadius { get; set; }
        public double GameSpeed { get; set; }
        public Difficulty Difficulty { get; set; }
        public List<Entity> GetEntitiesInRadius(double x, double y, double radius)
        {
            var found = new List<Entity>();
            foreach (Entity e in this.entities)
            {
                double dx = e.X - x;
                double dy = e.Y - y;
                if (Math.Sqrt(dx * dx + dy * dy) <= radius)
                    found.Add(e);
            }
            return found;
        }
        public void CreateEntity(String? type, Double x, Double y)
        {
        }

        public void DeleteEntity(Entity e)
        {
            if (entities.Contains(e))
            {
                entities.Remove(e);
            }
        }
    }
}
