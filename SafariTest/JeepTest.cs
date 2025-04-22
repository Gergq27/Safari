using CyberKnights_Szafari.Entities;
using CyberKnights_Szafari.Entities.Jeep;
using CyberKnights_Szafari.Entities.Plants;
using CyberKnights_Szafari.Roads;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SafariTest
{
    [TestClass]
    public sealed class JeepTest
    {
        [TestMethod]
        public void TestJeepConstructor()
        {
            //Create jeep
            IJeepMock mockToModel = new IJeepMock();
            mockToModel.Money = 500;
            Tree tree = new Tree(10, 10);
            Bush bush = new Bush(500, 500);
            mockToModel.Entities.Add(tree);
            mockToModel.Entities.Add(bush);
            List<Point> roadPoints = new List<Point>();
            roadPoints.Add(new Point(0, 0));
            roadPoints.Add(new Point(100, 100)); //100x100-as a park
            Road r = new Road(roadPoints);
            mockToModel.Roads.Add(r);
            mockToModel.GameSpeed = 1;
            mockToModel.ViewHorizonRadius = 10;
            Jeep jeep = new Jeep(mockToModel);
            //Test
            Assert.AreEqual(jeep.X, 0);
            Assert.AreEqual(jeep.Y, 0);
            Assert.AreEqual(jeep.RoadId, -1);
            Assert.AreEqual(jeep.RoadPointId, 0);
            Assert.AreEqual(jeep.State, JeepState.Waiting);
            Assert.AreEqual(jeep.CarriedVisitorCount, 0);
            Assert.AreEqual(jeep.SeenEntities.Count, 0);
            Assert.AreEqual(jeep.IsVisible, false);
        }
        [TestMethod]
        public void TestJeepSetRoad()
        {
            //Create jeep
            IJeepMock mockToModel = new IJeepMock();
            mockToModel.Money = 500;
            Tree tree = new Tree(10, 10);
            Bush bush = new Bush(500, 500);
            mockToModel.Entities.Add(tree);
            mockToModel.Entities.Add(bush);
            List<Point> roadPoints = new List<Point>();
            roadPoints.Add(new Point(10, 11));
            roadPoints.Add(new Point(99, 100)); //100x100-as a park
            Road r = new Road(roadPoints);
            mockToModel.Roads.Add(r);
            mockToModel.GameSpeed = 1;
            mockToModel.ViewHorizonRadius = 10;
            Jeep jeep = new Jeep(mockToModel);
            //Set road
            jeep.SetRoad(1, 0);
            //Test
            Assert.AreEqual(jeep.RoadId, 0);
            Assert.AreEqual(jeep.RoadPointId, 0);
            Assert.AreEqual(jeep.State, JeepState.MovingForward);
            Assert.AreEqual(jeep.X, 10);
            Assert.AreEqual(jeep.Y, 11);
            Assert.AreEqual(jeep.IsVisible, true);
            Assert.AreEqual(jeep.CarriedVisitorCount, 1);
            Assert.AreEqual(jeep.SeenEntities.Count, 0);
        }
        [TestMethod]
        public void TestJeepStepJeep_RoadGiven_Forward()
        {
            //Create jeep
            IJeepMock mockToModel = new IJeepMock();
            mockToModel.Money = 500;
            Tree tree = new Tree(10, 10);
            Bush bush = new Bush(500, 500);
            mockToModel.Entities.Add(tree);
            mockToModel.Entities.Add(bush);
            List<Point> roadPoints = new List<Point>();
            roadPoints.Add(new Point(10, 11));
            roadPoints.Add(new Point(99, 100)); //100x100-as a park
            Road r = new Road(roadPoints);
            mockToModel.Roads.Add(r);
            mockToModel.GameSpeed = 1;
            mockToModel.ViewHorizonRadius = 10;
            Jeep jeep = new Jeep(mockToModel);
            //Set road
            jeep.SetRoad(4, 0);
            //Step
            jeep.StepJeep();
            //Test
            Assert.AreEqual(jeep.RoadId, 0);
            Assert.AreEqual(jeep.RoadPointId, 0);
            Assert.AreEqual(jeep.CarriedVisitorCount, 4);
            Assert.AreEqual(jeep.State, JeepState.MovingForward);
            Assert.IsTrue(jeep.IsVisible);
            Assert.IsFalse(jeep.X == 10);
            Assert.IsFalse(jeep.Y == 11);
        }
        [TestMethod]
        public void TestJeepStepJeep_RoadGiven_Backward()
        {
            //Create jeep
            IJeepMock mockToModel = new IJeepMock();
            mockToModel.Money = 500;
            Tree tree = new Tree(10, 10);
            Bush bush = new Bush(500, 500);
            mockToModel.Entities.Add(tree);
            mockToModel.Entities.Add(bush);
            List<Point> roadPoints = new List<Point>();
            roadPoints.Add(new Point(10, 11));
            roadPoints.Add(new Point(99, 100)); //100x100-as a park
            Road r = new Road(roadPoints);
            mockToModel.Roads.Add(r);
            mockToModel.GameSpeed = 1;
            mockToModel.ViewHorizonRadius = 10;
            Jeep jeep = new Jeep(mockToModel);
            //Set road
            jeep.SetRoad(4, 0);
            //Step while forward
            int lepesszam = 0;
            while (jeep.State == JeepState.MovingForward)
            {
                jeep.StepJeep();
                lepesszam++;
            }
            //Test
            Assert.AreEqual(jeep.State, JeepState.MovingBackward);
            Assert.AreEqual(jeep.RoadId, 0);
            Assert.AreEqual(jeep.RoadPointId, 1);
            Assert.AreEqual(jeep.CarriedVisitorCount, 4);
            Assert.IsTrue(jeep.IsVisible);
            Assert.IsTrue(jeep.X == 99);
            Assert.IsTrue(jeep.Y == 100);
            //Megfelelő lépésszám alatt értem oda (ez a nagyon fontos!)
            Assert.AreEqual(lepesszam, Math.Floor(Math.Sqrt(Math.Pow(10 - 99, 2) + Math.Pow(11 - 100, 2)) / mockToModel.GameSpeed));
        }
        [TestMethod]
        public void TestJeepStepJeep_RoadGiven_MoreSpeed()
        {
            //Create jeep
            IJeepMock mockToModel = new IJeepMock();
            mockToModel.Money = 500;
            Tree tree = new Tree(10, 10);
            Bush bush = new Bush(500, 500);
            mockToModel.Entities.Add(tree);
            mockToModel.Entities.Add(bush);
            List<Point> roadPoints = new List<Point>();
            roadPoints.Add(new Point(10, 11));
            roadPoints.Add(new Point(99, 100)); //100x100-as a park
            Road r = new Road(roadPoints);
            mockToModel.Roads.Add(r);
            mockToModel.GameSpeed = 5;
            mockToModel.ViewHorizonRadius = 10;
            Jeep jeep = new Jeep(mockToModel);
            //Set road
            jeep.SetRoad(4, 0);
            //Step while forward
            int lepesszam = 0;
            while (jeep.State == JeepState.MovingForward)
            {
                jeep.StepJeep();
                lepesszam++;
            }
            //Test
            Assert.AreEqual(jeep.State, JeepState.MovingBackward);
            Assert.AreEqual(jeep.RoadId, 0);
            Assert.AreEqual(jeep.RoadPointId, 1);
            Assert.AreEqual(jeep.CarriedVisitorCount, 4);
            Assert.IsTrue(jeep.IsVisible);
            Assert.IsTrue(jeep.X == 99);
            Assert.IsTrue(jeep.Y == 100);
            //Megfelelő lépésszám alatt értem oda (ez a nagyon fontos!)
            Assert.AreEqual(lepesszam, Math.Floor(Math.Sqrt(Math.Pow(10 - 99, 2) + Math.Pow(11 - 100, 2)) / mockToModel.GameSpeed));
        }
        [TestMethod]
        public void TestJeepStepJeep_RoadGiven_Backward_OneStep()
        {
            //Create jeep
            IJeepMock mockToModel = new IJeepMock();
            mockToModel.Money = 500;
            Tree tree = new Tree(10, 10);
            Bush bush = new Bush(500, 500);
            mockToModel.Entities.Add(tree);
            mockToModel.Entities.Add(bush);
            List<Point> roadPoints = new List<Point>();
            roadPoints.Add(new Point(10, 11));
            roadPoints.Add(new Point(99, 100)); //100x100-as a park
            Road r = new Road(roadPoints);
            mockToModel.Roads.Add(r);
            mockToModel.GameSpeed = 1;
            mockToModel.ViewHorizonRadius = 10;
            Jeep jeep = new Jeep(mockToModel);
            //Set road
            jeep.SetRoad(4, 0);
            //Step while forward
            int lepesszam = 0;
            while (jeep.State == JeepState.MovingForward)
            {
                jeep.StepJeep();
                lepesszam++;
            }
            //Test
            Assert.AreEqual(jeep.State, JeepState.MovingBackward);
            Assert.AreEqual(jeep.RoadId, 0);
            Assert.AreEqual(jeep.RoadPointId, 1);
            Assert.AreEqual(jeep.CarriedVisitorCount, 4);
            Assert.IsTrue(jeep.IsVisible);
            Assert.IsTrue(jeep.X == 99);
            Assert.IsTrue(jeep.Y == 100);
            //Megfelelő lépésszám alatt értem oda (ez a nagyon fontos!)
            Assert.AreEqual(lepesszam, Math.Floor(Math.Sqrt(Math.Pow(10 - 99, 2) + Math.Pow(11 - 100, 2)) / mockToModel.GameSpeed));
            //Visszafelé is jól jön
            jeep.StepJeep();
            Assert.AreEqual(jeep.State, JeepState.MovingBackward);
            Assert.AreEqual(jeep.RoadId, 0);
            Assert.AreEqual(jeep.RoadPointId, 1);
            Assert.AreEqual(jeep.CarriedVisitorCount, 4);
            Assert.IsTrue(jeep.IsVisible);
            Assert.IsFalse(jeep.X == 99);
            Assert.IsFalse(jeep.Y == 100);

        }
        [TestMethod]
        public void TestJeepStepJeep_RoadGiven_BackwardGoing()
        {
            //Create jeep
            IJeepMock mockToModel = new IJeepMock();
            mockToModel.Money = 500;
            Tree tree = new Tree(10, 10);
            Bush bush = new Bush(500, 500);
            mockToModel.Entities.Add(tree);
            mockToModel.Entities.Add(bush);
            List<Point> roadPoints = new List<Point>();
            roadPoints.Add(new Point(10, 11));
            roadPoints.Add(new Point(99, 100)); //100x100-as a park
            Road r = new Road(roadPoints);
            mockToModel.Roads.Add(r);
            mockToModel.GameSpeed = 2;
            mockToModel.ViewHorizonRadius = 10;
            Jeep jeep = new Jeep(mockToModel);
            //Set road
            jeep.SetRoad(4, 0);
            //Step while forward
            int lepesszam = 0;
            while (jeep.State == JeepState.MovingForward)
            {
                jeep.StepJeep();
                lepesszam++;
            }
            //Step while waiting
            while (jeep.State == JeepState.MovingBackward)
            {
                jeep.StepJeep();
                lepesszam++;
            }
            //Test
            Assert.AreEqual(jeep.State, JeepState.Waiting);
            Assert.AreEqual(jeep.RoadId, -1);
            Assert.AreEqual(jeep.RoadPointId, 0);
            Assert.IsFalse(jeep.IsVisible);
            //Megfelelő lépésszám alatt értem oda (ez a nagyon fontos!)
            Assert.AreEqual(lepesszam, Math.Floor(Math.Sqrt(Math.Pow(10 - 99, 2) + Math.Pow(11 - 100, 2)) / mockToModel.GameSpeed) * 2);
        }
        [TestMethod]
        public void TestJeepStepJeep_NoRoadGiven()
        {
            //Create jeep
            IJeepMock mockToModel = new IJeepMock();
            mockToModel.Money = 500;
            Tree tree = new Tree(10, 10);
            Bush bush = new Bush(500, 500);
            mockToModel.Entities.Add(tree);
            mockToModel.Entities.Add(bush);
            List<Point> roadPoints = new List<Point>();
            roadPoints.Add(new Point(10, 11));
            roadPoints.Add(new Point(99, 100)); //100x100-as a park
            Road r = new Road(roadPoints);
            mockToModel.Roads.Add(r);
            mockToModel.GameSpeed = 2;
            mockToModel.ViewHorizonRadius = 10;
            Jeep jeep = new Jeep(mockToModel);

            for(int i = 0; i < 100; i++)
            {
                jeep.StepJeep();
            }

            //Test
            Assert.AreEqual(jeep.State, JeepState.Waiting);
            Assert.AreEqual(jeep.RoadId, -1);
            Assert.AreEqual(jeep.RoadPointId, 0);
            Assert.IsFalse(jeep.IsVisible);
            Assert.AreEqual(jeep.X, 0);
            Assert.AreEqual(jeep.Y, 0);
            Assert.AreEqual(jeep.CarriedVisitorCount, 0);
            Assert.AreEqual(jeep.SeenEntities.Count, 0);
        }
        [TestMethod]
        public void TestJeepStepJeep_SeenEntities()
        {
            //Create jeep
            IJeepMock mockToModel = new IJeepMock();
            mockToModel.Money = 500;
            Tree tree = new Tree(10, 10);
            Bush bush = new Bush(50, 50);
            mockToModel.Entities.Add(tree);
            mockToModel.Entities.Add(bush);
            List<Point> roadPoints = new List<Point>();
            roadPoints.Add(new Point(10, 11));
            roadPoints.Add(new Point(99, 100)); //100x100-as a park
            Road r = new Road(roadPoints);
            mockToModel.Roads.Add(r);
            mockToModel.GameSpeed = 1;
            mockToModel.ViewHorizonRadius = 10;
            Jeep jeep = new Jeep(mockToModel);
            //Set road
            jeep.SetRoad(4, 0);
            //Step while forward
            while (jeep.State == JeepState.MovingForward)
            {
                jeep.StepJeep();
            }
            //Test
            //Ugye már mindent láttuk az úton
            Assert.AreEqual(2, jeep.SeenEntities.Count);
            Assert.IsTrue(jeep.SeenEntities.Contains(tree));
            Assert.IsTrue(jeep.SeenEntities.Contains(bush));
            //Visszafelé pedig mán szintén láttunk mindent
            while (jeep.State == JeepState.MovingBackward)
            {
                jeep.StepJeep();
            }
            Assert.AreEqual(2, jeep.SeenEntities.Count);
            Assert.IsTrue(jeep.SeenEntities.Contains(tree));
            Assert.IsTrue(jeep.SeenEntities.Contains(bush));
        }
        [TestMethod]
        public void TestJeepStepJeep_MoneyMore()
        {
            //Create jeep
            IJeepMock mockToModel = new IJeepMock();
            mockToModel.Money = 500;
            Tree tree = new Tree(10, 10);
            Bush bush = new Bush(50, 50);
            mockToModel.Entities.Add(tree);
            mockToModel.Entities.Add(bush);
            List<Point> roadPoints = new List<Point>();
            roadPoints.Add(new Point(10, 11));
            roadPoints.Add(new Point(99, 100)); //100x100-as a park
            Road r = new Road(roadPoints);
            mockToModel.Roads.Add(r);
            mockToModel.GameSpeed = 1;
            mockToModel.ViewHorizonRadius = 10;
            Jeep jeep = new Jeep(mockToModel);
            //Set road
            jeep.SetRoad(4, 0);
            //Step while forward
            while (jeep.State == JeepState.MovingForward)
            {
                jeep.StepJeep();
            }
            //Test
            //Ugye már mindent láttuk az úton - több lett a pénz
            Assert.IsTrue(mockToModel.Money > 500);
            int money = mockToModel.Money;
            //Visszafelé pedig mán szintén láttunk mindent
            while (jeep.State == JeepState.MovingBackward)
            {
                jeep.StepJeep();
            }
            Assert.AreEqual(money, mockToModel.Money);
        }
    }

        public class IJeepMock : IJeep
        {
            public int Money { get; set; }
            public List<Entity> Entities { get; set; } = new List<Entity>();
            public List<Road> Roads { get; set; } = new List<Road>();
            public double ViewHorizonRadius { get; set; }
            public double GameSpeed { get; set; }
            public List<Entity> GetEntitiesInRadius(double x, double y, double radius)
            {
                List<Entity> entities = new List<Entity>();
                foreach (Entity entity in Entities)
                {
                    if (Math.Sqrt((entity.X - x) * (entity.X - x) + (entity.Y - y) * (entity.Y - y)) <= radius)
                    {
                        entities.Add(entity);
                    }
                }
                return entities;
            }
        }
    }

