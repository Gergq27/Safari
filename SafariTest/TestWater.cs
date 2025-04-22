using CyberKnights_Szafari.Entities.Landmarks;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SafariTest
{
    [TestClass]
    public class TestWater
    {
        [TestMethod]
        public void TestWater_Drink()
        {
            Water water = new Water(0, 0, 100);
            Assert.AreEqual(100, water.GetLevel());
            //Megpróbálunk csak egy picit inni
            double drinked = water.Drink(10);
            Assert.AreEqual(10, drinked);
            Assert.AreEqual(90, water.GetLevel());
            //Megisszuk az összes vizet
            drinked = water.Drink(100);
            Assert.AreEqual(90, drinked);
            Assert.AreEqual(0, water.GetLevel());
        }
    }
}
