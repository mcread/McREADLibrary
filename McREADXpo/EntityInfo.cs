using Enterprise.Types.GeneratedTypes.XPO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Enterprise.Types
{
    public class EntityInfo
    {
        public int EntityId
            { get; set; }
        public string EntityName
            { get; set; }
        public ContactInfo ContactInfo { get; set; }
        public string BusinessStyle { get; set; }
        public string TIN
            { get; set; }
        public string Alias
            { get; set; }
        public string EntityType
            { get; set; }
        public string EntityClass
            { get; set; }

        public string ContactName
        {
            get;set;
        }
        public EntityInfo() {
            EntityId = 0;
            ContactInfo = null;
            EntityName = null;
            BusinessStyle = null;
            TIN = null;
            Alias = null;     
            EntityType = null;  
            EntityClass = null;
            ContactName = null;
        }

    }
}
