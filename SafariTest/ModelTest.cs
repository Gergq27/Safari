using CyberKnights_Szafari.Entities;
using CyberKnights_Szafari.Entities.Animals;
using CyberKnights_Szafari.Entities.Landmarks;
using CyberKnights_Szafari.Entities.Plants;
using CyberKnights_Szafari.Model;
using CyberKnights_Szafari.Roads;
using System.Drawing;

namespace SafariTest
{
    [TestClass]
    public sealed class ModelTest
    {
        [TestMethod]
        public void TestConstructor()
        {
            double parkWidth = 1000;
            double parkHeight = 1000;
            int money = 500;
            ISafariTimer timer = new SafariTimerMock();
            SafariModel model = new SafariModel(parkWidth, parkHeight, money, timer);
            Assert.IsNotNull(model);
            Assert.AreEqual(parkWidth, model.ParkWidth);
            Assert.AreEqual(parkHeight, model.ParkHeight);
            Assert.AreEqual(money, model.Money);
            Assert.AreEqual(0, model.Animals.Count);
            Assert.AreEqual(0, model.Roads.Count);
            Assert.AreEqual(0, model.Landmarks.Count);
        }

        [TestMethod]
        public void TestTimeEllapsed()
        {
            SafariTimerMock timer = new SafariTimerMock();
            SafariModel model = new SafariModel(1000, 1000, 500, timer);
            model.GameSpeed = 1.0;
            model.Difficulty = Difficulty.Easy;
            Assert.AreEqual(0, model.Time.Ticks);
            for(int i = 1; i < 30; i++)
            {
                timer.RaiseTick();
                Assert.AreEqual(1.0 * model.GameSpeed*i, model.Time.Seconds);
            }          
        }
        [TestMethod]
        public void TestMaxVisitorCount()
        {
            SafariTimerMock timer = new SafariTimerMock();
            SafariModel model = new SafariModel(1000, 1000, 500, timer);
            model.GameSpeed = 1.0;
            model.Difficulty = Difficulty.Easy;
            for (int i = 1; i < 1000; i++)
            {
                timer.RaiseTick();
                Assert.IsTrue(model.VisitorCount <= 10);
            }
        }
        [TestMethod]
        public void TestBuyJeepNotEnoughMoney()
        {
            SafariTimerMock timer = new SafariTimerMock();
            SafariModel model = new SafariModel(1000, 1000, 0, timer);
            model.BuyJeep();
            Assert.AreEqual(0, model.Money);
            Assert.AreEqual(0, model.Jeeps.Count);
        }
        [TestMethod]
        public void TestBuyJeep()
        {
            SafariTimerMock timer = new SafariTimerMock();
            SafariModel model = new SafariModel(1000, 1000, 500, timer);
            for(int i = 1; i <= 5; i++)
            {
                model.BuyJeep();
                Assert.AreEqual(500 - i * 100, model.Money);
                Assert.AreEqual(i, model.Jeeps.Count);
            }
        }
        [TestMethod]
        public void TestBuyJeepMaxCount()
        {
            SafariTimerMock timer = new SafariTimerMock();
            SafariModel model = new SafariModel(1000, 1000, 500, timer);
            for (int i = 1; i <= 5; i++)
            {
                model.BuyJeep();
                Assert.AreEqual(500 - i * 100, model.Money);
                Assert.AreEqual(i, model.Jeeps.Count);
            }
            model.BuyJeep();
            Assert.AreEqual(0, model.Money);
            Assert.AreEqual(5, model.Jeeps.Count);
        }
        [TestMethod]
        public void TestRoadNotEnoughMoney()
        {
            SafariTimerMock timer = new SafariTimerMock();
            SafariModel model = new SafariModel(1000, 1000, 0, timer);
            //Új út
            List<Point> points = new List<Point>();
            points.Add(new Point(0, 0));
            points.Add(new Point((int)model.ParkWidth, (int)model.ParkHeight));
            Road road = new Road(points);
            //Teszt
            model.AddRoad(road);
            Assert.AreEqual(0, model.Money);
            Assert.AreEqual(0, model.Roads.Count);
        }
        [TestMethod]
        public void TestAddRoadEnoughMoney()
        {
            SafariTimerMock timer = new SafariTimerMock();
            SafariModel model = new SafariModel(1000, 1000, 500, timer);
            //Új út
            List<Point> points = new List<Point>();
            points.Add(new Point(0, 0));
            points.Add(new Point((int)model.ParkWidth, (int)model.ParkHeight));
            Road road = new Road(points);
            //Teszt
            model.AddRoad(road);
            Assert.AreEqual(500 - 100, model.Money);
            Assert.AreEqual(1, model.Roads.Count);
            Assert.IsTrue(model.IsTheRoadValid(road));
        }
        [TestMethod]
        public void TestInvalidRoadInvalidStart()
        {
            SafariTimerMock timer = new SafariTimerMock();
            SafariModel model = new SafariModel(1000, 1000, 500, timer);
            //Új út
            List<Point> points = new List<Point>();
            points.Add(new Point((int)model.ParkHeight/10+1, (int)model.ParkWidth / 10 + 1));
            points.Add(new Point((int)model.ParkWidth, (int)model.ParkHeight));
            Road road = new Road(points);
            //Teszt
            Assert.ThrowsException<ArgumentException>(() => model.AddRoad(road));
            Assert.AreEqual(500, model.Money);
            Assert.AreEqual(model.Roads.Count, 0);
            Assert.IsFalse(model.IsTheRoadValid(road));
        }
        [TestMethod]
        public void TestInvalidRoadInvalidEnd()
        {
            SafariTimerMock timer = new SafariTimerMock();
            SafariModel model = new SafariModel(1000, 1000, 500, timer);
            //Új út
            List<Point> points = new List<Point>();
            points.Add(new Point(0, 0));
            points.Add(new Point((int)model.ParkWidth / 10 - 1, (int)model.ParkHeight / 10 - 1));
            Road road = new Road(points);
            //Teszt
            Assert.ThrowsException<ArgumentException>(() => model.AddRoad(road));
            Assert.AreEqual(500, model.Money);
            Assert.AreEqual(model.Roads.Count, 0);
            Assert.IsFalse(model.IsTheRoadValid(road)); 
        }
        [TestMethod]
        public void TestInvalidRoadTooShort()
        {
            SafariTimerMock timer = new SafariTimerMock();
            SafariModel model = new SafariModel(1000, 1000, 500, timer);
            //Új út
            List<Point> points = new List<Point>();
            points.Add(new Point(0, 0));
            Road road = new Road(points);
            //Teszt
            Assert.ThrowsException<ArgumentException>(() => model.AddRoad(road));
            Assert.AreEqual(500, model.Money);
            Assert.AreEqual(model.Roads.Count, 0);
            Assert.IsFalse(model.IsTheRoadValid(road));
        }
        [TestMethod]
        [DataRow("grass", typeof(Grass))]
        [DataRow("flower", typeof(Flower))]
        [DataRow("bush", typeof(Bush))]
        [DataRow("water", typeof(Water))]
        [DataRow("tree", typeof(Tree))]
        [DataRow("gazelle", typeof(Gazelle))]
        [DataRow("lion", typeof(Lion))]
        [DataRow("zebra", typeof(Zebra))]
        [DataRow("leopard", typeof(Leopard))]
        [DataRow(null, null)] // Test for null type
        public void TestCreateEntity(String? type, Type? expectedType)
        {
            SafariTimerMock timer = new SafariTimerMock();
            SafariModel model = new SafariModel(1000, 1000, 500, timer);
            //Teszt
            if (type != null)
            {
                model.CreateEntity(type, 0, 0);
                Assert.IsTrue(model.Entities.Count > 0);
                Assert.IsInstanceOfType(model.Entities[0], expectedType);
                //Animals are special
                if(expectedType != null && typeof(Animal).IsAssignableFrom(expectedType))
                {
                    Assert.IsTrue(model.Animals.Count > 0);
                    Assert.IsInstanceOfType(model.Animals[0], expectedType);
                }
                else
                {
                    Assert.AreEqual(0, model.Animals.Count);
                }
                //Landmarks are special
                if (expectedType != null && typeof(Landmark).IsAssignableFrom(expectedType))
                {
                    Assert.IsTrue(model.Landmarks.Count > 0);
                    Assert.IsInstanceOfType(model.Landmarks[0], expectedType);
                }
                else
                {
                    Assert.AreEqual(0, model.Landmarks.Count);
                }

            }
            else
            {
                //Just return
                Assert.AreEqual(0, model.Entities.Count);
            }
        }
        [TestMethod]
        [DataRow("grass")]
        [DataRow("flower")]
        [DataRow("bush")]
        [DataRow("water")]
        [DataRow("tree")]
        [DataRow("gazelle")]
        [DataRow("lion")]
        [DataRow("zebra")]
        [DataRow("leopard")]
        public void TestCreateEntityNotEnoughMoney(String type)
        {
            SafariTimerMock timer = new SafariTimerMock();
            SafariModel model = new SafariModel(1000, 1000, 0, timer);
            //Teszt
            model.CreateEntity(type, 0, 0); 
            Assert.AreEqual(0, model.Money);
            Assert.AreEqual(0, model.Entities.Count);
        }
        [TestMethod]
        [DataRow("grass")]
        [DataRow("flower")]
        [DataRow("bush")]
        [DataRow("water")]
        [DataRow("tree")]
        [DataRow("gazelle")]
        [DataRow("lion")]
        [DataRow("zebra")]
        [DataRow("leopard")]
        public void TestDeleteEntity(String type)
        {
            SafariTimerMock timer = new SafariTimerMock();
            SafariModel model = new SafariModel(1000, 1000, 500, timer);
            //Teszt
            model.CreateEntity(type, 0, 0);
            Assert.IsTrue(model.Entities.Count == 1);
            Assert.IsInstanceOfType(model.Entities[0], typeof(Entity));
            int price = model.Entities[0].Price;
            model.DeleteEntity(model.Entities[0]);
            Assert.AreEqual(0, model.Entities.Count);
            Assert.AreEqual(500-price, model.Money);
        }
        [TestMethod]
        public void TestDeleteEmptyLandmarks()
        {
            SafariTimerMock timer = new SafariTimerMock();
            SafariModel model = new SafariModel(1000, 1000, Int32.MaxValue, timer);
            //Teszt
            model.CreateEntity("water", 0, 0);
            model.CreateEntity("tree", 100, 100);
            model.CreateEntity("bush", 200, 200);
            model.CreateEntity("flower", 300, 300);
            Assert.IsTrue(model.Entities.Count == 4);
            Assert.IsTrue(model.Landmarks.Count == 4);
            Assert.IsTrue(model.Animals.Count == 0);

            //Make them empty
            foreach (var entity in model.Entities)
            {
                if (entity is Water water)
                {
                    double l = water.GetLevel();
                    water.Drink(l);
                }
                else if (entity is Tree tree)
                {
                    double l = tree.GetLevel();
                    tree.Eat(l);
                }
                else if (entity is Bush bush)
                {
                    double l = bush.GetLevel();
                    bush.Eat(l);
                }
                else if (entity is Flower flower)
                {
                    double l = flower.GetLevel();
                    flower.Eat(l);
                }
            }
            Assert.IsTrue(model.Entities.Count == 4);
            Assert.IsTrue(model.Landmarks.Count == 4);
            Assert.IsTrue(model.Animals.Count == 0);
            //Delete empty landmarks on every tick
            timer.RaiseTick();
            Assert.IsTrue(model.Entities.Count == 0);
            Assert.IsTrue(model.Landmarks.Count == 0);
            Assert.IsTrue(model.Animals.Count == 0);
        }
        [TestMethod]
        public void TestGetEntitiesInRadius()
        {
            SafariTimerMock timer = new SafariTimerMock();
            SafariModel model = new SafariModel(1000, 1000, Int32.MaxValue, timer);
            //Teszt
            model.CreateEntity("water", 0, 0);
            model.CreateEntity("tree", 100, 100);
            model.CreateEntity("bush", 200, 200);
            model.CreateEntity("flower", 300, 300);
            //Get entities in radius
            List<Entity> e1 = model.GetEntitiesInRadius(0, 0, 100);
            Assert.AreEqual(1, e1.Count);

            // radius≈142 → water+tree
            List<Entity> e2 = model.GetEntitiesInRadius(0, 0, 142);
            Assert.AreEqual(2, e2.Count);

            // radius≈283 → water+tree+bush
            List<Entity> e3 = model.GetEntitiesInRadius(0, 0, 283);
            Assert.AreEqual(3, e3.Count);

        }


    }
}
