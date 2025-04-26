using CyberKnights_Szafari.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CyberKnights_Szafari.Model.SafariEventArgs
{
    public class EntityEventArgs : EventArgs
    {
        public Entity Entity;

        public EntityEventArgs(Entity entity)
        {
            Entity = entity;
        }
    }
}
