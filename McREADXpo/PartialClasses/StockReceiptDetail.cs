using DevExpress.Data.Filtering;
using DevExpress.Xpo;
using DevExpress.Xpo.DB;
using Enterprise.Types.Generated.XPO.Database;
using Enterprise.Types.Generated.XPO.HelperClasses;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
namespace Enterprise.Types.GeneratedTypes.XPO
{
    public partial class StockReceiptDetail
    {
        public StockReceiptDetail Load(Int32 id)
        {
            return this.Session.GetObjectByKey(this.ClassInfo, id, true) as StockReceiptDetail;
        }


        public static StockReceiptDetail GetByStockReceiptDetailId(int id, Session session = null)
        {
            if (session == null)
            { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }
            return (StockReceiptDetail)session.GetObjectByKey(typeof(StockReceiptDetail), id);

        }

        public static StockReceiptDetail GetByStockMovementId(Int32 stockMovementId, Session session = null)
        {
            if (session == null)
            { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }

            string criteria = "StockMovementId=" + stockMovementId.ToString();
            XPCollection StockReceiptDetailList = new XPCollection(session, typeof(StockReceiptDetail), CriteriaOperator.Parse(criteria));
            if (StockReceiptDetailList.Count > 0)
                return StockReceiptDetailList[0] as StockReceiptDetail;
            else
                return null;
        }

        public static XPCollection GetByStockReceiptId(Int32 StockReceiptId, Session session = null)
        {
            if (session == null)
                session = new Session();

            string criteria = "StockReceiptId=" + StockReceiptId.ToString();

            XPCollection StockReceiptDetailList = new XPCollection(session, typeof(StockReceiptDetail), CriteriaOperator.Parse(criteria));

            return StockReceiptDetailList;

        }


        public ICollection GetByStockReceiptId(Int32 StockReceiptId)
        {
            string criteria = "StockReceiptId=" + StockReceiptId.ToString();

            ICollection stockReceiptItems;
            SortingCollection sortCollection = new SortingCollection();

            sortCollection.Add(new SortProperty("StockReceiptDetailId", SortingDirection.Ascending));

            stockReceiptItems = this.Session.GetObjects(this.ClassInfo, CriteriaOperator.Parse(criteria), sortCollection, 100, false, true);

            return stockReceiptItems;

        }

        public bool CancelEntry(Personnel approvingPersonnel)
        {
            if (!this.IsCancelled)
            {
                try
                {
                    this.IsCancelled = true;
                    this.Save();
                    return true;
                }
                catch (Exception err)
                {
                    return true;
                }
            }
            return false;

        }


        public static XPCollection GetByPurchaseOrderStockId(Int32 id, Session session = null)
        {
            if (session == null)
            { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }
            var criteria = new BinaryOperator("PurchaseOrderStockId", id, BinaryOperatorType.Equal);
            XPCollection rcpt = new XPCollection(session, typeof(StockReceiptDetail), criteria);
            if (rcpt.Count > 0)
                return rcpt;
            else
                return null;
        }

        public static string GetItemsAsString(int StockReceiptId, Session session = null)
        {
            int count = 0;
            string items = "";
            var stockReceipt = StockReceipt.GetByStockReceiptId(StockReceiptId, session);
            var rr_DocInfo = DocumentInfoView.GetByDocumentId(stockReceipt.DocumentId, session: session);
            if (rr_DocInfo != null)
            {

                XPCollection StockReceiptetailList = StockReceiptDetail.GetByStockReceiptId(StockReceiptId, session: session);

                foreach (StockReceiptDetail inStock in StockReceiptetailList)
                {

                    var stock = Stock.GetByStockId(Convert.ToInt32(inStock.StockId), session: session);
                    if (count > 0)
                        items += ",\r\n(" + Convert.ToInt32(inStock.QuantityIn) + " " + inStock.UnitOfMeasure.Trim() + ") ";
                    else
                        items += "(" + Convert.ToInt32(inStock.QuantityIn) + " " + inStock.UnitOfMeasure.Trim() + ") ";
                    if (stock.ShortDescription != null)
                        items += stock.ShortDescription;
                    else
                        items += stock.Description.Replace(inStock.UnitOfMeasure.Trim(), "");

                    if (inStock.SerialNumbers != null)
                        items += (inStock.SerialNumbers.Contains(",") ? " SNs: " : " SN:") + inStock.SerialNumbers.Trim();

                    if (inStock.PurchaseOrderStockId != null)
                    {
                        var po_StockDetail = PurchaseOrderDetailForStock.GetByPurchaseOrderStockId(Convert.ToInt32(inStock.PurchaseOrderStockId), session: session);
                        if (po_StockDetail != null)
                        {
                            var po = PurchaseOrder.GetByPurchaseOrderId(po_StockDetail.PurchaseOrderId, session: session);
                            if (po != null)
                            {
                                var po_DocInfo = DocumentInfoView.GetByDocumentId(po.DocumentId, session: session);
                                if (po_DocInfo != null)
                                {
                                    items += $", PO#:{po_DocInfo.DocNo} PO Date:{string.Format("{0:D2}", po.TransactionDate)}";
                                }
                            }

                        }
                    }

                    items += $" Ref Doc:{stockReceipt.ReferenceDoc}";

                    count++;
                }
            }

            return items;

        }



        public static string GetItemAsString(int stockReceiptDetailId, Session session = null, string serialNumber = null)
        {
            int count = 0;
            string itemDescription = "";
            {
                StockReceiptDetail stockReceiptDetail = StockReceiptDetail.GetByStockReceiptDetailId(Convert.ToInt32(stockReceiptDetailId), session: session) as StockReceiptDetail;

                if (stockReceiptDetail != null)
                {
                    var stockReceipt = StockReceipt.GetByStockReceiptId(Convert.ToInt32(stockReceiptDetail.StockReceiptId), session);
                    if (stockReceipt != null)
                    {
                        var rr_DocInfo = DocumentInfoView.GetByDocumentId(stockReceipt.DocumentId, session: session);

                        if (rr_DocInfo != null)
                        {
                            var stock = Stock.GetByStockId(Convert.ToInt32(stockReceiptDetail.StockId), session: session);

                            if (count > 0)
                                itemDescription += ",\r\n(" + Convert.ToInt32(stockReceiptDetail.QuantityIn) + " " + stockReceiptDetail.UnitOfMeasure.Trim() + ") ";
                            else
                                itemDescription += $"({Convert.ToInt32(1)} {stockReceiptDetail.UnitOfMeasure.Trim()})";

                            if (stock.ShortDescription != null)
                                itemDescription += stock.ShortDescription;
                            else
                                itemDescription += stock.Description.Replace(stockReceiptDetail.UnitOfMeasure.Trim(), "");

                            if (serialNumber != null)
                                itemDescription += (serialNumber.Contains(",") ? " SNs: " : " SN:") + serialNumber.Trim();

                            if (stockReceiptDetail.PurchaseOrderStockId != null)
                            {
                                var po_StockDetail = PurchaseOrderDetailForStock.GetByPurchaseOrderStockId(Convert.ToInt32(stockReceiptDetail.PurchaseOrderStockId), session: session);
                                if (po_StockDetail != null)
                                {
                                    var po = PurchaseOrder.GetByPurchaseOrderId(po_StockDetail.PurchaseOrderId, session: session);
                                    if (po != null)
                                    {
                                        var po_DocInfo = DocumentInfoView.GetByDocumentId(po.DocumentId, session: session);
                                        if (po_DocInfo != null)
                                        {
                                            itemDescription += $", PO#:{po_DocInfo.DocNo} PO Date:{po.TransactionDate.ToString("MMM d, yyyy")}";
                                        }
                                    }

                                }
                            }

                            itemDescription += $" Ref Doc:{stockReceipt.ReferenceDoc}";
                        }
                    }
                
                    count++;
                }
            }

            return itemDescription;

        }


        public StockReceiptDetail UpdatePrepaymentDocumentIds(int? PrepaymentDocumentId, bool isRemove = false)
        {
            if (PrepaymentDocumentId != null)
            {
                if (this.PrepaymentDocumentIds == null)
                    this.PrepaymentDocumentIds = PrepaymentDocumentId.ToString();
                else
                {
                    bool isPrepaymentDocumentIdExists = false;
                    int[] nums = this.GetIDsOnly("PrepaymentDocumentIds");
                    foreach (int n in nums)
                    {
                        if (n == PrepaymentDocumentId)
                        {
                            isPrepaymentDocumentIdExists = true;
                            break;
                        }
                    }
                    if (!isPrepaymentDocumentIdExists && !isRemove)
                        this.PrepaymentDocumentIds += (!string.IsNullOrEmpty(this.PrepaymentDocumentIds)? "," :"") + PrepaymentDocumentId;
                    else
                    {
                        if (isRemove)
                        {
                            int numIndex = Array.IndexOf(nums, PrepaymentDocumentId);
                            nums = nums.Where((val, idx) => idx != numIndex).ToArray();
                        }
                        //     else                            
                        //       nums = nums.Where(val => val != PrepaymentDocumentId).ToArray();

                        if (nums.Length > 0)
                            this.PrepaymentDocumentIds = nums.Select(a => a.ToString()).Aggregate((i, j) => i + "," + j);
                        else
                            this.PrepaymentDocumentIds = null;
                    }
                }
            }

            this.Save();
            this.Reload();
            return this;
        }

        public StockReceiptDetail UpdateLiquidationDocumentIds(int? LiquidationDocumentId,  bool isRemove = false)
        {
            if (LiquidationDocumentId != null)
            {
                if (this.LiquidationDocumentIds == null)
                    this.LiquidationDocumentIds = LiquidationDocumentId.ToString();
                else
                {
                    bool isLiquidationDocumentIdExists = false;
                    int[] nums = this.GetIDsOnly("LiquidationDocumentIds");
                    foreach (int n in nums)
                    {
                        if (n == LiquidationDocumentId)
                        {
                            isLiquidationDocumentIdExists = true;
                            break;
                        }
                    }
                    if (!isLiquidationDocumentIdExists && !isRemove)
                        this.LiquidationDocumentIds += (!string.IsNullOrEmpty(this.LiquidationDocumentIds) ? "," : "") + LiquidationDocumentId;
                    else
                    {
                        if (isRemove)
                        {
                            int numIndex = Array.IndexOf(nums, LiquidationDocumentId);
                            nums = nums.Where((val, idx) => idx != numIndex).ToArray();
                        }
                        //     else                            
                        //       nums = nums.Where(val => val != LiquidationDocumentId).ToArray();

                        if (nums.Length > 0)
                            this.LiquidationDocumentIds = nums.Select(a => a.ToString()).Aggregate((i, j) => i + "," + j);
                        else
                            this.LiquidationDocumentIds = null;
                    }
                }
            }

            this.Save();
            this.Reload();
            return this;
        }


        public StockReceiptDetail UpdateAPDocumentIds(int? APDocumentId, bool isRemove = false)
        {
            if (APDocumentId != null)
            {
                if (this.APDocumentIds == null)
                    this.APDocumentIds = APDocumentId.ToString();
                else
                {
                    bool isAPDocumentIdExists = false;
                    int[] nums = this.GetIDsOnly("APDocumentIds");
                    foreach (int n in nums)
                    {
                        if (n == APDocumentId)
                        {
                            isAPDocumentIdExists = true;
                            break;
                        }
                    }
                    if (!isAPDocumentIdExists && !isRemove)
                        this.APDocumentIds += (!string.IsNullOrEmpty(this.APDocumentIds) ? "," : "") + APDocumentId;
                    else
                    {
                        if (isRemove)
                        {
                            int numIndex = Array.IndexOf(nums, APDocumentId);
                            nums = nums.Where((val, idx) => idx != numIndex).ToArray();
                        }
                        //     else                            
                        //       nums = nums.Where(val => val != APDocumentId).ToArray();

                        if (nums.Length > 0)
                            this.APDocumentIds = nums.Select(a => a.ToString()).Aggregate((i, j) => i + "," + j);
                        else
                            this.APDocumentIds = null;
                    }
                }
            }

            this.Save();
            this.Reload();
            return this;
        }

   
    }
}
