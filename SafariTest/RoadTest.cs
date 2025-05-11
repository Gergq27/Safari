using CyberKnights_Szafari.Roads;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Drawing;

namespace SafariTest
{
    [TestClass]
    public class RoadTest
    {
        [TestMethod]
        public void TestConstructor()
        {
            Random rand = new Random();
            //100 pontot hozzáadunk az úthoz - sikeresen hozzá lettek e adva
            List<Point> pontok = new List<Point>();
            for (int i = 0; i < 100; i++)
            {
                pontok.Add(new Point(rand.Next(), rand.Next()));
            }
            Road ut = new Road(pontok);
            Assert.IsTrue(pontok.SequenceEqual(ut.Points));
        }
    }
}
