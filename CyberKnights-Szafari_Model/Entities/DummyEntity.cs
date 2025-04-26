using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CyberKnights_Szafari.Entities
{
    /// <summary>
    /// DummyEntity segít az állatoknak random célpontra menni.
    /// </summary>
    public class DummyEntity : Entity
    {
        public DummyEntity(double x, double y) : base(x, y, 0)
        {

        }
    }
}
