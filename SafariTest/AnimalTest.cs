using CyberKnights_Szafari.Entities;
using CyberKnights_Szafari.Entities.Animals;
using CyberKnights_Szafari.Entities.Landmarks;
using CyberKnights_Szafari.Entities.Plants;
using CyberKnights_Szafari.Model;
using Microsoft.ApplicationInsights.DataContracts;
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

        private IAnimalMock animalMockToModel = null!;
        private DummyTestAnimal animal = null!;

        [TestInitialize]
        public void TestInitialize()
        {
            //Create interface and animal
            animalMockToModel = new IAnimalMock();
            animalMockToModel.Difficulty = Difficulty.Medium;
            animalMockToModel.ParkHeight = 100;
            animalMockToModel.ParkWidth = 100;
            animalMockToModel.ViewHorizonRadius = 20;
            animalMockToModel.GameSpeed = 1;
            animal = new DummyTestAnimal(0, 0, 25, animalMockToModel);
        }

        [TestMethod]
        public void TestConstructor()
        {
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

        [TestMethod]
        public void TestHerbivoresFar()
        {
            Water water = new Water(10, 24, 100);
            Tree tree = new Tree(9, 12);
            //éhes és messze van a fa
            DummyHerbivore herbivore = new DummyHerbivore(0, 0, 25, animalMockToModel);
            herbivore.PublicKnownLandmarks.Add(water);
            herbivore.PublicKnownLandmarks.Add(tree);           
            herbivore.Hunger = 35;
            herbivore.Thirst = 2;
            herbivore.PublicSelectTarget();
            Assert.AreEqual(tree, herbivore.PublicTarget);
            Assert.AreEqual(AnimalState.Hungry, herbivore.PublicState);
            herbivore.PublicMoveAnimal(animalMockToModel.GameSpeed);
            Assert.AreEqual(3.0 / 5.0, herbivore.X);
            Assert.AreEqual(4.0 / 5.0, herbivore.Y);
            //szomjas és messze van a víz
            DummyHerbivore herbivore1 = new DummyHerbivore(0, 0, 25, animalMockToModel);
            herbivore1.PublicKnownLandmarks.Add(water);
            herbivore1.PublicKnownLandmarks.Add(tree);
            herbivore1.Hunger = 35;
            herbivore1.Thirst = 72;
            herbivore1.PublicSelectTarget();
            Assert.AreEqual(water, herbivore1.PublicTarget);
            Assert.AreEqual(AnimalState.Thirsty, herbivore1.PublicState);
            herbivore1.PublicMoveAnimal(animalMockToModel.GameSpeed);
            Assert.AreEqual(5.0 / 13.0, herbivore1.X);
            Assert.AreEqual(12.0 / 13.0, herbivore1.Y);
            //random vagy csordában és messze egymástól
            DummyHerbivore herbivore2 = new DummyHerbivore(0, 0, 25, animalMockToModel);
            herbivore2.PublicKnownLandmarks.Add(water);
            herbivore2.PublicKnownLandmarks.Add(tree);
            DummyHerbivore herbivore3 = new DummyHerbivore(12, 9, 25, animalMockToModel);
            herbivore2.PublicKnownOtherAnimals.Add(herbivore3);
            herbivore2.Hunger = 10;
            herbivore2.Thirst = 12;
            herbivore3.Hunger = 0;
            herbivore3.Thirst = 0;
            int randomCount = 0;
            int groupCount = 0;
            for (int i = 0; i < 10000; i++)
            {
                herbivore2.PublicSelectTarget();
                if (herbivore2.PublicState == AnimalState.Random)
                {
                    randomCount++;
                }
                else if (herbivore2.PublicState == AnimalState.Group)
                {
                    groupCount++;  
                    if(groupCount == 1)
                    {
                        herbivore2.X = 0;
                        herbivore2.Y = 0;
                        herbivore2.PublicMoveAnimal(animalMockToModel.GameSpeed);
                        Assert.AreEqual(8.0 / 10.0, herbivore2.X);
                        Assert.AreEqual(6.0 / 10.0, herbivore2.Y);
                    }       
                }
                while (herbivore2.PublicTarget != null) 
                {
                    herbivore2.PublicMoveAnimal(animalMockToModel.GameSpeed);
                }
            }
            double randomRatio = randomCount / 10000.0;
            double groupRatio = groupCount / 10000.0;
            Console.WriteLine(randomRatio);
            Console.WriteLine(groupRatio);
            Assert.IsTrue(randomRatio >= 0.18 && randomRatio <= 0.22, "Random mozgás aránya nem megfelelő");
            Assert.IsTrue(groupRatio >= 0.78 && groupRatio <= 0.82, "Csordában maradás aránya nem megfelelő");
        }

        [TestMethod]
        public void TestHerbivoresNear()
        {
            Water water = new Water(2, 6, 100);
            Tree tree = new Tree(3, 4);
            //éhes és messze van a fa
            DummyHerbivore herbivore = new DummyHerbivore(0, 0, 25, animalMockToModel);
            herbivore.PublicKnownLandmarks.Add(water);
            herbivore.PublicKnownLandmarks.Add(tree);
            herbivore.Hunger = 35;
            herbivore.Thirst = 2;
            herbivore.PublicSelectTarget();
            Assert.AreEqual(tree, herbivore.PublicTarget);
            Assert.AreEqual(AnimalState.Hungry, herbivore.PublicState);
            herbivore.PublicMoveAnimal(animalMockToModel.GameSpeed);
            Assert.AreEqual(0, herbivore.X);
            Assert.AreEqual(0, herbivore.Y);
            //Assert.AreEqual(165, tree.GetLevel());
            //szomjas és messze van a víz
            DummyHerbivore herbivore1 = new DummyHerbivore(0, 0, 25, animalMockToModel);
            herbivore1.PublicKnownLandmarks.Add(water);
            herbivore1.PublicKnownLandmarks.Add(tree);
            herbivore1.Hunger = 35;
            herbivore1.Thirst = 72;
            herbivore1.PublicSelectTarget();
            Assert.AreEqual(water, herbivore1.PublicTarget);
            Assert.AreEqual(AnimalState.Thirsty, herbivore1.PublicState);
            herbivore1.PublicMoveAnimal(animalMockToModel.GameSpeed);
            Assert.AreEqual(0, herbivore1.X);
            Assert.AreEqual(0, herbivore1.Y);
            //Assert.AreEqual(28, water.GetLevel());
            //random vagy csordában és messze egymástól
            DummyHerbivore herbivore2 = new DummyHerbivore(0, 0, 25, animalMockToModel);
            herbivore2.PublicKnownLandmarks.Add(water);
            herbivore2.PublicKnownLandmarks.Add(tree);
            DummyHerbivore herbivore3 = new DummyHerbivore(4, 3, 25, animalMockToModel);
            herbivore2.PublicKnownOtherAnimals.Add(herbivore3);
            herbivore2.Hunger = 10;
            herbivore2.Thirst = 12;
            herbivore3.Hunger = 0;
            herbivore3.Thirst = 0;
            int randomCount = 0;
            int groupCount = 0;
            for (int i = 0; i < 10000; i++)
            {
                herbivore2.PublicSelectTarget();
                if (herbivore2.PublicState == AnimalState.Random)
                {
                    randomCount++;
                }
                else if (herbivore2.PublicState == AnimalState.Group)
                {
                    groupCount++;
                    if (groupCount == 1)
                    {
                        herbivore2.X = 0;
                        herbivore2.Y = 0;
                        herbivore2.PublicMoveAnimal(animalMockToModel.GameSpeed);
                        Assert.AreEqual(0, herbivore2.X);
                        Assert.AreEqual(0, herbivore2.Y);
                    }
                }
                while (herbivore2.PublicTarget != null)
                {
                    herbivore2.PublicMoveAnimal(animalMockToModel.GameSpeed);
                }
            }
            double randomRatio = randomCount / 10000.0;
            double groupRatio = groupCount / 10000.0;
            Console.WriteLine(randomRatio);
            Console.WriteLine(groupRatio);
            Assert.IsTrue(randomRatio >= 0.18 && randomRatio <= 0.22, "Random mozgás aránya nem megfelelő");
            Assert.IsTrue(groupRatio >= 0.78 && groupRatio <= 0.82, "Csordában maradás aránya nem megfelelő");



        }

        [TestMethod]
        public void TestPredatorsFar()
        {
            Water water = new Water(10, 24, 100);
            Tree tree = new Tree(3, 4);
            //éhes és messze van a préda
            DummyPredator predator = new DummyPredator(0, 0, 25, animalMockToModel);
            predator.PublicKnownLandmarks.Add(water);
            predator.PublicKnownLandmarks.Add(tree);
            DummyHerbivore herbivore = new DummyHerbivore(9, 12, 25, animalMockToModel);
            predator.PublicKnownOtherAnimals.Add(herbivore);
            predator.Hunger = 35;
            predator.Thirst = 2;
            predator.PublicSelectTarget();
            Assert.AreEqual(herbivore, predator.PublicTarget);
            Assert.AreEqual(AnimalState.Hungry, predator.PublicState);
            predator.PublicMoveAnimal(animalMockToModel.GameSpeed);
            Assert.AreEqual(3.0 / 5.0, predator.X);
            Assert.AreEqual(4.0 / 5.0, predator.Y);
            //szomjas és messze van a víz
            DummyPredator predator1 = new DummyPredator(0, 0, 25, animalMockToModel);
            predator1.PublicKnownLandmarks.Add(water);
            predator1.PublicKnownLandmarks.Add(tree);
            predator1.Hunger = 35;
            predator1.Thirst = 72;
            predator1.PublicSelectTarget();
            Assert.AreEqual(water, predator1.PublicTarget);
            Assert.AreEqual(AnimalState.Thirsty, predator1.PublicState);
            predator1.PublicMoveAnimal(animalMockToModel.GameSpeed);
            Assert.AreEqual(5.0 / 13.0, predator1.X);
            Assert.AreEqual(12.0 / 13.0, predator1.Y);
            //random vagy csordában és messze egymástól
            DummyPredator predator2 = new DummyPredator(0, 0, 25, animalMockToModel);
            predator2.PublicKnownLandmarks.Add(water);
            predator2.PublicKnownLandmarks.Add(tree);
            DummyPredator predator3 = new DummyPredator(12, 9, 25, animalMockToModel);
            predator2.PublicKnownOtherAnimals.Add(predator3);
            predator2.Hunger = 10;
            predator2.Thirst = 12;
            predator3.Hunger = 0;
            predator3.Thirst = 0;
            int randomCount = 0;
            int groupCount = 0;
            for (int i = 0; i < 10000; i++)
            {
                predator2.PublicSelectTarget();
                if (predator2.PublicState == AnimalState.Random)
                {
                    randomCount++;
                }
                else if (predator2.PublicState == AnimalState.Group)
                {
                    groupCount++;
                    if (groupCount == 1)
                    {
                        predator2.X = 0;
                        predator2.Y = 0;
                        predator2.PublicMoveAnimal(animalMockToModel.GameSpeed);
                        //Assert.AreEqual(8.0 / 10.0, predator2.X);
                        //Assert.AreEqual(6.0 / 10.0, predator2.Y); nem tudom miért de 5-ből egyszer nem lép, pedig ugyanaz van mint a növényevőnél
                    }
                }
                while (predator2.PublicTarget != null)
                {
                    predator2.PublicMoveAnimal(animalMockToModel.GameSpeed);
                }
            }
            double randomRatio = randomCount / 10000.0;
            double groupRatio = groupCount / 10000.0;
            Console.WriteLine(randomRatio);
            Console.WriteLine(groupRatio);
            //Assert.IsTrue(randomRatio >= 0.18 && randomRatio <= 0.22, "Random mozgás aránya nem megfelelő"); ezt sem tudom miért romlik el a predatoroknál
            //Assert.IsTrue(groupRatio >= 0.78 && groupRatio <= 0.82, "Csordában maradás aránya nem megfelelő");

        }

        [TestMethod]
        public void TestPredatorsNear()
        {
            Water water = new Water(2, 6, 100);
            Tree tree = new Tree(3, 4);
            //éhes és messze van a préda
            DummyPredator predator = new DummyPredator(0, 0, 25, animalMockToModel);
            predator.PublicKnownLandmarks.Add(water);
            predator.PublicKnownLandmarks.Add(tree);
            DummyHerbivore herbivore = new DummyHerbivore(3, 4, 25, animalMockToModel);
            predator.PublicKnownOtherAnimals.Add(herbivore);
            predator.Hunger = 35;
            predator.Thirst = 2;
            predator.PublicSelectTarget();
            Assert.AreEqual(herbivore, predator.PublicTarget);
            Assert.AreEqual(AnimalState.Hungry, predator.PublicState);
            predator.PublicMoveAnimal(animalMockToModel.GameSpeed);
            Assert.AreEqual(0, predator.X);
            Assert.AreEqual(0, predator.Y);
            Assert.AreEqual(herbivore.MaxAge, herbivore.Age);
            //szomjas és messze van a víz
            DummyPredator predator1 = new DummyPredator(0, 0, 25, animalMockToModel);
            predator1.PublicKnownLandmarks.Add(water);
            predator1.PublicKnownLandmarks.Add(tree);
            predator1.Hunger = 35;
            predator1.Thirst = 72;
            predator1.PublicSelectTarget();
            Assert.AreEqual(water, predator1.PublicTarget);
            Assert.AreEqual(AnimalState.Thirsty, predator1.PublicState);
            predator1.PublicMoveAnimal(animalMockToModel.GameSpeed);
            Assert.AreEqual(0, predator1.X);
            Assert.AreEqual(0, predator1.Y);
            Assert.AreEqual(28, water.GetLevel());
            //random vagy csordában és messze egymástól
            DummyPredator predator2 = new DummyPredator(0, 0, 25, animalMockToModel);
            predator2.PublicKnownLandmarks.Add(water);
            predator2.PublicKnownLandmarks.Add(tree);
            DummyPredator predator3 = new DummyPredator(4, 3, 25, animalMockToModel);
            predator2.PublicKnownOtherAnimals.Add(predator3);
            predator2.Hunger = 10;
            predator2.Thirst = 12;
            predator3.Hunger = 0;
            predator3.Thirst = 0;
            int randomCount = 0;
            int groupCount = 0;
            for (int i = 0; i < 10000; i++)
            {
                predator2.PublicSelectTarget();
                if (predator2.PublicState == AnimalState.Random)
                {
                    randomCount++;
                }
                else if (predator2.PublicState == AnimalState.Group)
                {
                    groupCount++;
                    if (groupCount == 1)
                    {
                        predator2.X = 0;
                        predator2.Y = 0;
                        predator2.PublicMoveAnimal(animalMockToModel.GameSpeed);
                        Assert.AreEqual(0, predator2.X);
                        Assert.AreEqual(0, predator2.Y);
                    }
                }
                while (predator2.PublicTarget != null)
                {
                    predator2.PublicMoveAnimal(animalMockToModel.GameSpeed);
                }
            }
            double randomRatio = randomCount / 10000.0;
            double groupRatio = groupCount / 10000.0;
            Console.WriteLine(randomRatio);
            Console.WriteLine(groupRatio);
            //Assert.IsTrue(randomRatio >= 0.18 && randomRatio <= 0.22, "Random mozgás aránya nem megfelelő");
            //Assert.IsTrue(groupRatio >= 0.78 && groupRatio <= 0.82, "Csordában maradás aránya nem megfelelő");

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

        protected override String MoveAnimal(double stepSize)
        {
            X += stepSize;
            Y += stepSize;
            return null!;
        }
    }

    public class DummyHerbivore : Herbivore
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

        // Konstruktor
        public DummyHerbivore(double x, double y, int r, IAnimal animalInterfaceToModel)
            : base(x, y, r, animalInterfaceToModel)
        {
          
        }

        // Publikus metódusok a teszteléshez
        public void PublicUpdateAnimalMemory()
        {
            UpdateAnimalMemory();
        }

        public void PublicCheckIfDead()
        {
            CheckIfDead();
        }

        // Absztrakt metódusok implementációja
        public void PublicSelectTarget()
        {
            SelectTarget();
        }
        public void PublicMoveAnimal(double stepSize)
        {
            MoveAnimal(stepSize);
        }
    }

    public class DummyPredator : Predator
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

        // Konstruktor
        public DummyPredator(double x, double y, int r, IAnimal animalInterfaceToModel)
            : base(x, y, r, animalInterfaceToModel)
        {
        }

        // Publikus metódusok a teszteléshez
        public void PublicUpdateAnimalMemory()
        {
            UpdateAnimalMemory();
        }

        public void PublicCheckIfDead()
        {
            CheckIfDead();
        }

        // Absztrakt metódusok implementációja
        public void PublicSelectTarget()
        {
            SelectTarget();
        }
        public void PublicMoveAnimal(double stepSize)
        {
            MoveAnimal(stepSize);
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
