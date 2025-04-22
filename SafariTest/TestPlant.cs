using CyberKnights_Szafari.Entities.Landmarks;
using CyberKnights_Szafari.Entities.Plants;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SafariTest
{
    [TestClass]
    public class TestPlant
    {
        [TestMethod]
        public void TestPlants_Eat()
        {
            Bush bush = new Bush(100,100);
            Flower flower = new Flower(100, 100);
            Grass grass = new Grass(100, 100);
            Tree tree = new Tree(100, 100);
            double maxBush = bush.GetLevel();
            double maxFlower = flower.GetLevel();
            double maxGrass = grass.GetLevel();
            double maxTree = tree.GetLevel();


            //Megpróbálunk csak egy picit enni
            double eatedBush = bush.Eat(1);
            double eatedFlower = flower.Eat(1);
            double eatedGrass = grass.Eat(1);
            double eatedTree = tree.Eat(1);
            Assert.AreEqual(1, eatedBush);
            Assert.AreEqual(1, eatedFlower);
            Assert.AreEqual(1, eatedGrass);
            Assert.AreEqual(1, eatedTree);
            Assert.AreEqual(maxBush - 1, bush.GetLevel());
            Assert.AreEqual(maxFlower - 1, flower.GetLevel());
            Assert.AreEqual(maxGrass - 1, grass.GetLevel());
            Assert.AreEqual(maxTree - 1, tree.GetLevel());

            //TÖbbet eszünk, mint ami benne van
            double eatedBush2 = bush.Eat(1000);
            double eatedFlower2 = flower.Eat(1000);
            double eatedGrass2 = grass.Eat(1000);
            double eatedTree2 = tree.Eat(1000);
            Assert.AreEqual(maxBush, eatedBush2+eatedBush);
            Assert.AreEqual(maxFlower, eatedFlower2 + eatedFlower);
            Assert.AreEqual(maxGrass, eatedGrass2 + eatedGrass);
            Assert.AreEqual(maxTree, eatedTree2 + eatedTree);
            Assert.AreEqual(0, bush.GetLevel());
            Assert.AreEqual(0, flower.GetLevel());
            Assert.AreEqual(0, grass.GetLevel());
            Assert.AreEqual(0, tree.GetLevel());

        }
    }
}
