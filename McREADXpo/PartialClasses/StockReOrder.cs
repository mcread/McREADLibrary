using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Enterprise.Types.GeneratedTypes.XPO
{
    public partial class StockReOrder
    {
        public StockReOrder Load(Int32 id)
        {
            return this.Session.GetObjectByKey(this.ClassInfo, id, true) as StockReOrder;
        }

 
    }
}
