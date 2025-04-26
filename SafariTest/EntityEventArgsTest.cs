using CyberKnights_Szafari.Entities;
using CyberKnights_Szafari.Model.SafariEventArgs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SafariTest
{
    [TestClass]
    public class EntityEventArgsTest
    {
        [TestMethod]
        public void EntityEventArgs_ConstructorTest()
        {
            Entity dummyEntity = new DummyEntity(1,1);
            EntityEventArgs ea = new EntityEventArgs(dummyEntity);
            Assert.IsNotNull(ea);
            Assert.IsNotNull(ea.Entity);
            Assert.AreEqual(dummyEntity, ea.Entity);

        }
    }
}
