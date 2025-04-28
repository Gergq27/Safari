using CyberKnights_Szafari.Entities;
using CyberKnights_Szafari.Entities.Animals;
using CyberKnights_Szafari.Entities.Landmarks;
using CyberKnights_Szafari.Entities.Plants;
using CyberKnights_Szafari.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SafariTest
{
    [TestClass]
    public class HerbvioreTest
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
            DummyTestHerbviore herbivore = new DummyTestHerbviore(0, 0, 25, animalMockToModel);
            //test
            Assert.IsNotNull(herbivore);
            Assert.AreEqual(0, herbivore.X);
            Assert.AreEqual(0, herbivore.Y);
            Assert.AreEqual(0, herbivore.Hunger);
            Assert.AreEqual(0, herbivore.Thirst);
            Assert.AreEqual(0, herbivore.Age);
            Assert.AreEqual(0, herbivore.PublicKnownLandmarks.Count);
            Assert.AreEqual(0, herbivore.PublicKnownOtherAnimals.Count);
            Assert.IsTrue(herbivore.MaxAge > 0);
            Assert.IsTrue(herbivore.MaxHunger > 0);
            Assert.IsTrue(herbivore.MaxThirst > 0);
            Assert.AreEqual(null, herbivore.PublicTarget);
        }
        [TestMethod]
        public void TestSelectTarget_Hungry()
        {
            //Create interface and animal
            IAnimalMock animalMockToModel = new IAnimalMock();
            animalMockToModel.Difficulty = Difficulty.Medium;
            animalMockToModel.ParkHeight = 100;
            animalMockToModel.ParkWidth = 100;
            animalMockToModel.ViewHorizonRadius = 100;
            animalMockToModel.GameSpeed = 1;
            //Create plant
            Grass grass = new Grass(10, 10);
            animalMockToModel.entities.Add(grass);

            DummyTestHerbviore herbivore = new DummyTestHerbviore(0, 0, 25, animalMockToModel);

            //Set hunger
            herbivore.Hunger = herbivore.MaxHunger - herbivore.PublicHungerRate*2;
            //Step animal
            herbivore.StepAnimal();

            //Test
            Assert.AreEqual(1,herbivore.PublicKnownLandmarks.Count);
            Assert.IsNotNull(herbivore.PublicTarget);
            Assert.IsInstanceOfType(herbivore.PublicTarget, typeof(Grass));
        }
        [TestMethod]
        public void TestSelectTarget_Thirsty()
        {
            //Create interface and animal
            IAnimalMock animalMockToModel = new IAnimalMock();
            animalMockToModel.Difficulty = Difficulty.Medium;
            animalMockToModel.ParkHeight = 100;
            animalMockToModel.ParkWidth = 100;
            animalMockToModel.ViewHorizonRadius = 100;
            animalMockToModel.GameSpeed = 1;
            //Create plant
            Water water = new Water(10, 10,100);
            animalMockToModel.entities.Add(water);
            DummyTestHerbviore herbivore = new DummyTestHerbviore(0, 0, 25, animalMockToModel);
            //Set thirst
            herbivore.Thirst = herbivore.MaxThirst - herbivore.PublicThirstRate * 2;
            //Step animal
            herbivore.StepAnimal();
            //Test
            Assert.AreEqual(1, herbivore.PublicKnownLandmarks.Count);
            Assert.IsNotNull(herbivore.PublicTarget);
            Assert.IsInstanceOfType(herbivore.PublicTarget, typeof(Water));
        }
        [TestMethod]
        public void GroupOrRandomTest()
        {
            //Create interface and animal
            IAnimalMock animalMockToModel = new IAnimalMock();
            animalMockToModel.Difficulty = Difficulty.Medium;
            animalMockToModel.ParkHeight = 100;
            animalMockToModel.ParkWidth = 100;
            animalMockToModel.ViewHorizonRadius = 100;
            animalMockToModel.GameSpeed = 1;

            DummyTestHerbviore herbivore = new DummyTestHerbviore(0, 0, 25, animalMockToModel);
            DummyTestHerbviore buddy = new DummyTestHerbviore(10, 10, 25, animalMockToModel);
            animalMockToModel.entities.Add(herbivore);
            animalMockToModel.entities.Add(buddy);
            herbivore.Hunger = 0;
            herbivore.Thirst = 0;
            buddy.Hunger = 0;
            buddy.Thirst = 0;

            herbivore.StepAnimal();

            //Test
            Entity? target = herbivore.PublicTarget;
            Assert.IsNotNull(target);

            if (target is Herbivore)
            {
                Assert.AreSame(buddy, target);
                Assert.AreEqual(AnimalState.Group, herbivore.PublicState);
            }
            else
            {
                Assert.IsInstanceOfType(target, typeof(DummyEntity));
                Assert.AreEqual(AnimalState.Random, herbivore.PublicState);
            }
        }
        [TestMethod]
        public void TestMoveAnimal_0()
        {
            IAnimalMock animalMockToModel = new IAnimalMock();
            animalMockToModel.Difficulty = Difficulty.Medium;
            animalMockToModel.ParkHeight = 100;
            animalMockToModel.ParkWidth = 100;
            animalMockToModel.ViewHorizonRadius = 100; 
            animalMockToModel.GameSpeed = 1;

            DummyTestHerbviore herbivore = new DummyTestHerbviore(0, 0, 25, animalMockToModel);
            DummyTestHerbviore buddy = new DummyTestHerbviore(10, 10, 25, animalMockToModel);
            animalMockToModel.entities.Add(herbivore);
            animalMockToModel.entities.Add(buddy);

            herbivore.Hunger = 0;
            herbivore.Thirst = 0;

            double startX = herbivore.X;
            double startY = herbivore.Y;

            herbivore.StepAnimal();

            Assert.AreEqual(startX + animalMockToModel.GameSpeed, herbivore.X);
            Assert.AreEqual(startY + animalMockToModel.GameSpeed, herbivore.Y);

            Entity? target = herbivore.PublicTarget;
            Assert.IsNotNull(target);
            if (target is Herbivore)
            {
                Assert.AreSame(buddy, target);
                Assert.AreEqual(AnimalState.Group, herbivore.PublicState);
            }
            else
            {
                Assert.IsInstanceOfType(target, typeof(DummyEntity));
                Assert.AreEqual(AnimalState.Random, herbivore.PublicState);
            }
        }

    }
    class DummyTestHerbviore : Herbivore
    {
        public double PublicHungerRate
        {
            get => _hungerRate;
            set => _hungerRate = value;
        }
        public double PublicThirstRate
        {
            get => _thirstRate;
            set => _thirstRate = value;
        }
        public AnimalState PublicState => _state;
        public Entity? PublicTarget
        {
            get => _target;
            set => _target = value;
        }
        public List<Landmark> PublicKnownLandmarks => _knownLandmarks;
        public List<Animal> PublicKnownOtherAnimals => _knownOtherAnimals;
        public new double Hunger
        {
            get => base.Hunger;
            set => base.Hunger = value;
        }
        public new double Thirst
        {
            get => base.Thirst;
            set => base.Thirst = value;
        }

        public new int Age
        {
            get => base.Age;
            set => base.Age = value;
        }

        public DummyTestHerbviore(double x, double y, int r, IAnimal animalInterfaceToModel)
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

        protected override String MoveAnimal(double stepSize)
        {
            X += stepSize;
            Y += stepSize;
            return null!;
        }
        public void MoveAnimal()
        {
            MoveAnimal(1);
        }
    }
}
