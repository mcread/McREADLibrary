using System;
using System.Collections;
using System.Linq;
using System.Text;
using DevExpress.Xpo;
using DevExpress.Data.Filtering ;
using DevExpress.Xpo.DB ;

namespace Enterprise.Types.GeneratedTypes.XPO
{
    public partial class SalesDetail
    {
        public SalesDetail Load(Int32 VoucherHeaderId)
        {
            return this.Session.GetObjectByKey(this.ClassInfo, VoucherHeaderId) as SalesDetail;

        }

        public static SalesDetail GetByStockMovementId(Int32 stockMovementId, Session session = null)
        {
            if (session == null)
            { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }

            string criteria = "StockMovementId=" + stockMovementId.ToString();
            XPCollection SalesDetailList = new XPCollection(session, typeof(SalesDetail), CriteriaOperator.Parse(criteria));
            if (SalesDetailList.Count > 0)
                return SalesDetailList[0] as SalesDetail;
            else
                return null;
        }

        public static XPCollection GetByCustomerIdAndStockInventoryId(int customerId, int stockInventoryId,  Session session = null)
        {
            if (session == null)
            { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }

            string criteria = $"InventoryId={stockInventoryId} AND CustomerId={customerId}";
            return  new XPCollection(session, typeof(SalesDetail), CriteriaOperator.Parse(criteria));
            
        }

        public static SalesDetail GetBySalesDetailId(Int32 SalesDetailId, Session session = null)

        {
            if (session == null)
                 { if (XpoDefault.Session == null) session = new Session(); else session=XpoDefault.Session;}
            return session.GetObjectByKey(typeof(SalesDetail), SalesDetailId) as SalesDetail;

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


        public ICollection GetBySalesHeaderId(Int32 salesHeaderId)
        {
            string criteria = "SalesHeaderId=" + salesHeaderId.ToString();

            ICollection salesItems;
            SortingCollection sortCollection = new SortingCollection();

            sortCollection.Add(new SortProperty("SalesDetailId", SortingDirection.Ascending));

            salesItems = this.Session.GetObjects(this.ClassInfo, CriteriaOperator.Parse(criteria), sortCollection, 100, false, true);

            return salesItems;


        }

        public static XPCollection GetBySalesHeaderId(Int32 salesHeaderId, Session session = null)
        {
            if (session == null)
            {
                if (XpoDefault.Session == null)
                    session = new Session();
                else
                    session = XpoDefault.Session;
            }

            string criteria = "SalesHeaderId=" + salesHeaderId.ToString();

            XPCollection salesItems;
            SortingCollection sortCollection = new SortingCollection();

            sortCollection.Add(new SortProperty("SalesDetailId", SortingDirection.Ascending));

            salesItems = new XPCollection(new Session(), typeof(SalesDetail), CriteriaOperator.Parse(criteria));

            return salesItems;


        }
        public bool CancelEntry(bool isDoNotUpdateInventory, bool IsEnableInventory)
        {
            //Get stock definition details 
            Stock stock = new Stock();
            stock = stock.Load(Convert.ToInt32(this.StockId));
            StockInventory stockInventory = StockInventory.GetByInventoryId(Convert.ToInt32(this.InventoryId));
            SalesHeader sales = new XPO.SalesHeader();
            sales = sales.Load(Convert.ToInt32(this.SalesHeaderId));
            //stockInventory.Load(Convert.ToInt32(salesDetail.InventoryId));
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
                            if (stockMovementLedger.TransactionDate.Date <= sales.TransactionDate.Date)
                                stockInventory.Update(this, stock, sales, true);
                        }
                        else
                            stockInventory.Update(this, stock, sales, true);

                        //  if (Convert.ToBoolean(drStock["IsConsigned"]))
                        //     consignedAmount += Convert.ToDecimal(drStock["UnitCost"]);
                    }
                }

            //this.TotalAmount = 0;
            this.ItemIsCancelled = true;
            this.Save();
            this.Reload();
            return true;
        }

        public bool ChangeQuantity(bool isDoNotUpdateInventory, bool IsEnableInventory, decimal quantity)
        {
            //Get stock definition details 
            Stock stock = new Stock();
            stock = stock.Load(Convert.ToInt32(this.StockId));
            StockInventory stockInventory = StockInventory.GetByInventoryId(Convert.ToInt32(this.InventoryId));
            SalesHeader sales = new XPO.SalesHeader();
            sales = sales.Load(Convert.ToInt32(this.SalesHeaderId));
            //stockInventory.Load(Convert.ToInt32(salesDetail.InventoryId));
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
                            if (stockMovementLedger.TransactionDate.Date <= sales.TransactionDate.Date)
                                stockInventory.Update(this, stock, sales, false, quantity);
                        }
                        else
                            stockInventory.Update(this, stock, sales, false, quantity);

                        //  if (Convert.ToBoolean(drStock["IsConsigned"]))
                        //     consignedAmount += Convert.ToDecimal(drStock["UnitCost"]);
                    }
                }

            //this.TotalAmount = 0;
           // this.ItemIsCancelled = true;
            this.Save();
            return true;
        }

        public bool ChangeItem(bool isDoNotUpdateInventory, bool IsEnableInventory, SalesDetail oldSalesItem)
        {
            //Get stock definition details 
            Stock stock = new Stock();
            stock = stock.Load(Convert.ToInt32(this.StockId));
            StockInventory stockInventory = StockInventory.GetByInventoryId(Convert.ToInt32(this.InventoryId));
            SalesHeader sales = new XPO.SalesHeader();
            sales = sales.Load(Convert.ToInt32(this.SalesHeaderId));
            //stockInventory.Load(Convert.ToInt32(salesDetail.InventoryId));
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
                            if (stockMovementLedger.TransactionDate.Date <= sales.TransactionDate.Date)
                                stockInventory.Update(this, stock, sales, false, 0);
                        }
                        else
                            stockInventory.Update(this, stock, sales, false, 0);

                        //  if (Convert.ToBoolean(drStock["IsConsigned"]))
                        //     consignedAmount += Convert.ToDecimal(drStock["UnitCost"]);
                    }
                }

            //this.TotalAmount = 0;
            //this.ItemIsCancelled = true;
            //this.Save();
            return true;
        }

        public static string GetItemsAsString(int SalesHeaderId )
        {
            int count = 0;
            string items = "";
            XPCollection salesDetailList = SalesDetail.GetBySalesHeaderId(SalesHeaderId);

            foreach (SalesDetail drStock in salesDetailList)
            {
                var stock = new Stock();
                stock = stock.Load(Convert.ToInt32(drStock.StockId));
                if (count > 0)
                    items += ", (" + Convert.ToInt32(drStock.Quantity) + ") ";
                else
                    items += "(" + Convert.ToInt32(drStock.Quantity) + ") ";
                if (stock.ShortDescription != null)
                    items += stock.ShortDescription;
                else
                    items += stock.Description;


                if (drStock.SerialNumbers != null)
                    items += " SN:" + drStock.SerialNumbers.Trim();



                count++;
            }
            return items;
        }


        public SalesDetail UpdateSalesReturnDetailIds(int? SalesReturnDetailId, bool isRemove = false)
        {
            if (SalesReturnDetailId != null)
            {
                if (this.SalesReturnDetailIds == null)
                    this.SalesReturnDetailIds = SalesReturnDetailId.ToString();
                else
                {
                    bool isSalesReturnDetailIdExists = false;
                    int[] nums = Array.ConvertAll(this.SalesReturnDetailIds.Split(','), int.Parse);
                    foreach (int n in nums)
                    {
                        if (n == SalesReturnDetailId)
                        {
                            isSalesReturnDetailIdExists = true;
                            break;
                        }
                    }
                    if (!isSalesReturnDetailIdExists && !isRemove)
                        this.SalesReturnDetailIds += "," + SalesReturnDetailId;
                    else
                    {
                        if (isRemove)
                        {
                            int numIndex = Array.IndexOf(nums, SalesReturnDetailId);
                            nums = nums.Where((val, idx) => idx != numIndex).ToArray();
                        }
                        //     else                            
                        //       nums = nums.Where(val => val != AP_VoucherId).ToArray();

                        if (nums.Length > 0)
                            this.SalesReturnDetailIds = nums.Select(a => a.ToString()).Aggregate((i, j) => i + "," + j);
                        else
                            this.SalesReturnDetailIds = null;
                    }
                }
            }

            this.Save();
            this.Reload();
            return this;
        }

        public bool IsOKToDeductQty(out decimal quantityAvailable)
        {
            quantityAvailable = this.Quantity;

            bool IsOkay = true;
            if (this.SalesReturnDetailIds != null)
            {
                bool isSalesReturnDetailIdExists = false;
                int[] nums = Array.ConvertAll(this.SalesReturnDetailIds.Split(','), int.Parse);
                decimal totalQuantityReturned = 0;
                foreach (int n in nums)
                {
                    var salesReturnDetail = SalesReturnDetail.GetBySalesReturnDetailId(n);
                    if (salesReturnDetail != null)
                    {
                        totalQuantityReturned += salesReturnDetail.QuantityIn;
                    }
                }
                if (this.Quantity - totalQuantityReturned <= 0)
                {
                    IsOkay = false;                    
                }
                else
                {
                    quantityAvailable = this.Quantity - totalQuantityReturned;
                }
            }

            return IsOkay;
        }

    }
}
