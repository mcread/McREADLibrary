using System;
using DevExpress.Xpo;
using DevExpress.Data.Filtering;
using System.Collections.Generic;
using System.ComponentModel;
namespace Enterprise.Types.GeneratedTypes.XPO
{

    public partial class StockInventoryToBeUpdated
    {

         public static void AddToBeUpdated(int inv, int movementId, Session session=null)
        {
            if (session == null)
                 { if (XpoDefault.Session == null) session = new Session(); else session=XpoDefault.Session;}

            StockInventoryToBeUpdated updt = new StockInventoryToBeUpdated(session);
            updt.StockInventoryId = inv;            
            updt.StockMovementId = movementId;
            updt.DateLogged = DateTime.Now;
            updt.Save();

        }

        public static void AddToBeUpdated(StockInventory inv, Session session = null)
        {
            if (session == null)
                 { if (XpoDefault.Session == null) session = new Session(); else session=XpoDefault.Session;}

            StockInventoryToBeUpdated updt = new StockInventoryToBeUpdated(session);
            updt.StockInventoryId = inv.StockInventoryId;
            updt.StockMovementId = Convert.ToInt32(inv.LastStockMovementId);
            updt.DateLogged = DateTime.Now;
            updt.Save();

        }
        public StockInventoryToBeUpdated() : base(new Session()) { }
        public StockInventoryToBeUpdated(Session session) : base(session) { }
        public override void AfterConstruction() { base.AfterConstruction(); }
    }

}
