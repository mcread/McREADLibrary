using System;
using System.Collections;
using System.Linq;
using System.Text;
using DevExpress.Xpo;
using DevExpress.Data.Filtering ;
using DevExpress.Xpo.DB ;

namespace Enterprise.Types.GeneratedTypes.XPO
{
    public partial class SalesOrderDetail
    {
     

        public SalesOrderDetail Load(Int32 VoucherHeaderId)
        {
            return this.Session.GetObjectByKey(this.ClassInfo, VoucherHeaderId) as SalesOrderDetail;

        }
        public static SalesOrderDetail GetBySalesOrderDetailId(Int32 SalesOrderDetailId, Session session = null)

        {
            if (session == null)
                 { if (XpoDefault.Session == null) session = new Session(); else session=XpoDefault.Session;}
            return session.GetObjectByKey(typeof(SalesOrderDetail), SalesOrderDetailId) as SalesOrderDetail;

        }
        public void ChangeUnitCost(decimal newAmount)
        {
            this.UnitCost = newAmount;
            this.TotalCost = this.UnitCost * this.Quantity;
            this.Margin = this.TotalAmount = this.TotalCost;
            this.Save();
        }

        public void ChangeUnitPrice(decimal newAmount)
        {
            this.UnitPrice = newAmount;
            this.TotalAmount = this.Quantity * this.UnitPrice;
            this.Margin = this.TotalAmount = this.TotalCost;

            this.Save();
        }


        public ICollection GetBySalesOrderId(Int32 salesOrderHeaderId)
        {
            string criteria = "SalesOrderId=" + salesOrderHeaderId.ToString();

            ICollection salesOrderItems;
            SortingCollection sortCollection = new SortingCollection();

            sortCollection.Add(new SortProperty("SalesOrderDetailId", SortingDirection.Ascending));

            salesOrderItems = this.Session.GetObjects(this.ClassInfo, CriteriaOperator.Parse(criteria), sortCollection, 100, false, true);

            return salesOrderItems;


        }

        public static XPCollection GetSalesOrderDetailsBySalesOrderId(Int32 salesOrderHeaderId, Session session = null)
        {
            if (session == null)
                 { if (XpoDefault.Session == null) session = new Session(); else session=XpoDefault.Session;}

            string criteria = "SalesOrderId=" + salesOrderHeaderId.ToString();

            XPCollection salesOrderItems;
            SortingCollection sortCollection = new SortingCollection();

            sortCollection.Add(new SortProperty("SalesOrderDetailId", SortingDirection.Ascending));

            salesOrderItems = new XPCollection(session, typeof(SalesOrderDetail), CriteriaOperator.Parse(criteria));

            return salesOrderItems;


        }
        public bool CancelEntry(bool isDoNotUpdateInventory, bool IsEnableInventory)
        {
       
            this.TotalAmount = 0;
            this.ItemIsCancelled = true;
            this.Save();
            return true;
        }

        public bool ChangeQuantity(bool isDoNotUpdateInventory, bool IsEnableInventory, decimal quantity)
        {
            //Get stock definition details 
            Stock stock = new Stock();
            stock =this.StockId;
            StockInventory stockInventory = this.InventoryId;
            SalesOrder salesOrder = new XPO.SalesOrder();
            salesOrder = this.SalesOrderId;
            //stockInventory.Load(Convert.ToInt32(salesOrderDetail.InventoryId));
            //if (!isDoNotUpdateInventory && IsEnableInventory)
            //    //     if (stockCategory.IsActive && stock.IsActive)
            //    if (stock.IsActive && !stock.IsDerivedStock)
            //    {
            //        if (stockInventory.IsOnline)
            //        {
            //            StockMovementLedger stockMovementLedger = new StockMovementLedger();
            //            if (stockMovementLedger.LastStockMovementId != null)
            //                stockMovementLedger = stockMovementLedger.Load(stockInventory.LastStockMovementId);
            //            if (stockMovementLedger != null)
            //            {
            //                if (stockMovementLedger.TransactionDate.Date <= salesOrder.TransactionDate.Date)
            //                    stockInventory.Update(this, stock, salesOrder, false, quantity);
            //            }
            //            else
            //                stockInventory.Update(this, stock, salesOrder, false, quantity);

            //            //  if (Convert.ToBoolean(drStock["IsConsigned"]))
            //            //     consignedAmount += Convert.ToDecimal(drStock["UnitCost"]);
            //        }
            //    }

            //this.TotalAmount = 0;
            // this.ItemIsCancelled = true;
            this.Save();
            return true;
        }

        public bool ChangeItem(bool isDoNotUpdateInventory, bool IsEnableInventory, SalesOrderDetail oldSalesItem)
        {
            //Get stock definition details 
            Stock stock = new Stock();
            stock = stock.Load(Convert.ToInt32(this.StockId));
            StockInventory stockInventory = StockInventory.GetByInventoryId(Convert.ToInt32(this.InventoryId));
            SalesOrder salesOrder = new XPO.SalesOrder();
            salesOrder = salesOrder.Load(Convert.ToInt32(this.SalesOrderId));
            //stockInventory.Load(Convert.ToInt32(salesOrderDetail.InventoryId));
            //if (!isDoNotUpdateInventory && IsEnableInventory)
            //    //     if (stockCategory.IsActive && stock.IsActive)
            //    if (stock.IsActive && !stock.IsDerivedStock)
            //    {
            //        if (stockInventory.IsOnline)
            //        {
            //            StockMovementLedger stockMovementLedger = new StockMovementLedger();
            //            if (stockMovementLedger.LastStockMovementId != null)
            //                stockMovementLedger = stockMovementLedger.Load(stockInventory.LastStockMovementId);
            //            if (stockMovementLedger != null)
            //            {
            //                if (stockMovementLedger.TransactionDate.Date <= salesOrder.TransactionDate.Date)
            //                    stockInventory.Update(this, stock, salesOrder, false, 0);
            //            }
            //            else
            //                stockInventory.Update(this, stock, salesOrder, false, 0);

            //            //  if (Convert.ToBoolean(drStock["IsConsigned"]))
            //            //     consignedAmount += Convert.ToDecimal(drStock["UnitCost"]);
            //        }
            //    }

            //this.TotalAmount = 0;
            //this.ItemIsCancelled = true;
            //this.Save();
            return true;
        }

    }
}
