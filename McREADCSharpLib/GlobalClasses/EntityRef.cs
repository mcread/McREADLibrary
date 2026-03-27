using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace McREAD.Utilities.GlobalClasses
{
    public class EntityRef
    {
        public string Entity { get; private set; }
        public int Id { get; private set; }

        public EntityRef(string entity, int id)
        {
            Entity = entity;
            Id = id;
        }
    }
}
