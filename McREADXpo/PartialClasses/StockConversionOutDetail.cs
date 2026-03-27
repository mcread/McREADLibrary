using System;
using System.Collections;
using System.Linq;
using System.Text;
using DevExpress.Xpo;
using DevExpress.Data.Filtering ;
using DevExpress.Xpo.DB ;

namespace Enterprise.Types.GeneratedTypes.XPO
{
    public partial class StockConversionOutDetail
    {
        public StockConversionOutDetail Load(Int32 VoucherHeaderId)
        {
            return this.Session.GetObjectByKey(this.ClassInfo, VoucherHeaderId) as StockConversionOutDetail;

        }

        public static StockConversionOutDetail GetByStockMovementId(Int32 stockMovementId, Session session = null)
        {
            if (session == null)
            { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }

            string criteria = "StockMovementId=" + stockMovementId.ToString();
            XPCollection StockConversionOutDetailList = new XPCollection(session, typeof(StockConversionOutDetail), CriteriaOperator.Parse(criteria));
            if (StockConversionOutDetailList.Count > 0)
                return StockConversionOutDetailList[0] as StockConversionOutDetail;
            else
                return null;
        }
        public static StockConversionOutDetail GetByStockConversionOutDetailId(Int32 StockConversionOutDetailId, Session session = null)

        {
            if (session == null)
                 { if (XpoDefault.Session == null) session = new Session(); else session=XpoDefault.Session;}
            return session.GetObjectByKey(typeof(StockConversionOutDetail), StockConversionOutDetailId) as StockConversionOutDetail;

        }
        public void ChangeUnitCost(decimal newAmount)
        {
            this.UnitCost = newAmount;
            this.TotalCost = this.UnitCost * this.Quantity;
            this.Margin = this.TotalAmount = this.TotalCost;
            this.Save();
            this.Reload();
        }

        public void ChangeUnitPrice(decimal newAmount)
        {
            this.UnitPrice = newAmount;
            this.TotalAmount = this.Quantity * this.UnitPrice;
            this.Margin = this.TotalAmount = this.TotalCost;
            this.Save();
            this.Reload();
        }


        public ICollection GetByStockConversionId(Int32 StockConversionId)
        {
            string criteria = "StockConversionId=" + StockConversionId.ToString();

            ICollection stockConversionItems;
            SortingCollection sortCollection = new SortingCollection();

            sortCollection.Add(new SortProperty("StockConversionOutDetailId", SortingDirection.Ascending));

            stockConversionItems = this.Session.GetObjects(this.ClassInfo, CriteriaOperator.Parse(criteria), sortCollection, 100, false, true);

            return stockConversionItems;


        }

        public static XPCollection GetByStockConversionId(Int32 StockConversionId, Session session = null)
        {
            if (session == null)
            {
                if (XpoDefault.Session == null)
                    session = new Session();
                else
                    session = XpoDefault.Session;
            }

            string criteria = "StockConversionId=" + StockConversionId.ToString();

            XPCollection OutItems;
            SortingCollection sortCollection = new SortingCollection();

            sortCollection.Add(new SortProperty("StockConversionOutDetailId", SortingDirection.Ascending));

            OutItems = new XPCollection(new Session(), typeof(StockConversionOutDetail), CriteriaOperator.Parse(criteria));

            return OutItems;


        }
        public bool CancelEntry(bool isDoNotUpdateInventory, bool IsEnableInventory)
        {
            //Get stock definition details 
            Stock stock = new Stock();
            stock = stock.Load(Convert.ToInt32(this.StockId));
            StockInventory stockInventory = StockInventory.GetByInventoryId(Convert.ToInt32(this.InventoryId));
            StockConversion stockConversion = new XPO.StockConversion();
            stockConversion = StockConversion.GetByStockConversionId(Convert.ToInt32(this.StockConversionId));
            //stockInventory.Load(Convert.ToInt32(StockConversionOutDetail.InventoryId));
            if (!isDoNotUpdateInventory && IsEnableInventory)
                //     if (stockCategory.IsActive && stock.IsActive)
                if (stock.IsActive && !stock.IsDerivedStock)
                {
                    if (stockInventory.IsOnline)
                    {
                        StockMovementLedger stockMovementLedger = new StockMovementLedger();
                        if (stockMovementLedger.LastStockMovementId != null)
                            stockMovementLedger = stockMovementLedger.Load(Convert.ToInt32(stockInventory.LastStockMovementId));
                        if (stockMovementLedger != null)
                        {
                            if (stockMovementLedger.TransactionDate.Date <= stockConversion.TransactionDate.Date)
                                stockInventory.Update(this, stock, stockConversion, true);
                        }
                        else
                            stockInventory.Update(this, stock, stockConversion, true);

                        //  if (Convert.ToBoolean(outStock["IsConsigned"]))
                        //     consignedAmount += Convert.ToDecimal(outStock["UnitCost"]);
                    }
                }

            //this.TotalAmount = 0;
            this.ItemIsCancelled = true;
            this.Save();
            return true;
        }

        public bool ChangeQuantity(bool isDoNotUpdateInventory, bool IsEnableInventory, decimal quantity)
        {
            //Get stock definition details 
            Stock stock = new Stock();
            stock = stock.Load(Convert.ToInt32(this.StockId));
            StockInventory stockInventory = StockInventory.GetByInventoryId(Convert.ToInt32(this.InventoryId));
            StockConversion stockConversion = new XPO.StockConversion();
            stockConversion = StockConversion.GetByStockConversionId(Convert.ToInt32(this.StockConversionId));
            //stockInventory.Load(Convert.ToInt32(StockConversionOutDetail.InventoryId));
            if (!isDoNotUpdateInventory && IsEnableInventory)
                //     if (stockCategory.IsActive && stock.IsActive)
                if (stock.IsActive && !stock.IsDerivedStock)
                {
                    if (stockInventory.IsOnline)
                    {
                        StockMovementLedger stockMovementLedger = new StockMovementLedger();
                        if (stockMovementLedger.LastStockMovementId != null)
                            stockMovementLedger = stockMovementLedger.Load(Convert.ToInt32(stockInventory.LastStockMovementId));
                        if (stockMovementLedger != null)
                        {
                            if (stockMovementLedger.TransactionDate.Date <= stockConversion.TransactionDate.Date)
                                stockInventory.Update(this, stock, stockConversion, false, quantity);
                        }
                        else
                            stockInventory.Update(this, stock, stockConversion, false, quantity);

                        //  if (Convert.ToBoolean(outStock["IsConsigned"]))
                        //     consignedAmount += Convert.ToDecimal(outStock["UnitCost"]);
                    }
                }

            //this.TotalAmount = 0;
           // this.ItemIsCancelled = true;
            this.Save();
            return true;
        }

        public bool ChangeItem(bool isDoNotUpdateInventory, bool IsEnableInventory, StockConversionOutDetail oldstockConversionItem)
        {
            //Get stock definition details 
            Stock stock = new Stock();
            stock = stock.Load(Convert.ToInt32(this.StockId));
            StockInventory stockInventory = StockInventory.GetByInventoryId(Convert.ToInt32(this.InventoryId));
            StockConversion stockConversion = new XPO.StockConversion();
            stockConversion = StockConversion.GetByStockConversionId(Convert.ToInt32(this.StockConversionId));
            //stockInventory.Load(Convert.ToInt32(StockConversionOutDetail.InventoryId));
            if (!isDoNotUpdateInventory && IsEnableInventory)
                //     if (stockCategory.IsActive && stock.IsActive)
                if (stock.IsActive && !stock.IsDerivedStock)
                {
                    if (stockInventory.IsOnline)
                    {
                        StockMovementLedger stockMovementLedger = new StockMovementLedger();
                        if (stockMovementLedger.LastStockMovementId != null)
                            stockMovementLedger = stockMovementLedger.Load(Convert.ToInt32(stockInventory.LastStockMovementId));
                        if (stockMovementLedger != null)
                        {
                            if (stockMovementLedger.TransactionDate.Date <= stockConversion.TransactionDate.Date)
                                stockInventory.Update(this, stock, stockConversion, false, 0);
                        }
                        else
                            stockInventory.Update(this, stock, stockConversion, false, 0);

                        //  if (Convert.ToBoolean(outStock["IsConsigned"]))
                        //     consignedAmount += Convert.ToDecimal(outStock["UnitCost"]);
                    }
                }

            //this.TotalAmount = 0;
            //this.ItemIsCancelled = true;
            //this.Save();
            return true;
        }


        public static string GetItemsAsString(int StockConversionId, Session session = null )
        {
            int count = 0;
            string items = "";
            XPCollection StockConversionOutDetailList = StockConversionOutDetail.GetByStockConversionId(StockConversionId, session: session);

            foreach (StockConversionOutDetail outStock in StockConversionOutDetailList)
            {
              
                var  stock = Stock.GetByStockId(Convert.ToInt32(outStock.StockId), session: session);
                if (count > 0)
                    items += ",\r\n(" + Convert.ToInt32(outStock.Quantity) + " " +  outStock.UnitOfMeasure.Trim() +") ";
                else
                    items += "(" + Convert.ToInt32(outStock.Quantity) + " " + outStock.UnitOfMeasure.Trim() + ") ";
                if (stock.ShortDescription != null)
                    items += stock.ShortDescription;
                else
                    items += stock.Description.Replace(outStock.UnitOfMeasure.Trim(), "");

                if (outStock.SerialNumbers != null)
                    items += (outStock.SerialNumbers.Contains(",")? " SNs: " :" SN:" ) + outStock.SerialNumbers.Trim();
              
                count++;
            }
            return items;
        }
    }
}
