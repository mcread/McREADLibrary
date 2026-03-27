using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using DevExpress.Data.Filtering;
using DevExpress.Xpo;

namespace Enterprise.Types.GeneratedTypes.XPO
{
    public partial class PurchaseOrderDetailForStock
    {
        public PurchaseOrderDetailForStock Load(Int32 id)
        {
            return this.Session.GetObjectByKey(this.ClassInfo, id) as PurchaseOrderDetailForStock;
        }

        public static XPCollection GetByPurchaseRequestDetailId(int prId, Session session = null)
        {
            if (session == null)
                session = new Session();

            CriteriaOperator filter = new BinaryOperator("PurchaseRequestDetailId", prId, BinaryOperatorType.Equal);

            return new XPCollection(session, typeof(PurchaseOrderDetailForStock), filter);
        }


        public static PurchaseOrderDetailForStock GetByPurchaseOrderStockId(Int32 id, Session session = null)
        {
            if (session == null)
                 { if (XpoDefault.Session == null) session = new Session(); else session=XpoDefault.Session;}
            return session.GetObjectByKey(typeof(PurchaseOrderDetailForStock), id) as PurchaseOrderDetailForStock;
        
        }

        public static XPCollection GetByPrepaymentVoucherId(int voucherId, Session session)
        {
            if (session == null)
                session = new Session();

            string criteria = "PrepaymentVoucherId=" + voucherId.ToString();

            return new XPCollection(session, typeof(PurchaseOrderDetailForStock), CriteriaOperator.Parse(criteria));


        }

        public static PurchaseOrderDetailForStock UpdateQuantityServed(int  poItemId, decimal quantity, Session session = null)
        {
            if (session == null)
            { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }

            var poItem = PurchaseOrderDetailForStock.GetByPurchaseOrderStockId((int)poItemId, session: session);
            if (poItem.QuantityServed != null)
                if (poItem.QuantityServed > 0)
                {
                    poItem.QuantityServed += quantity;
                    poItem.ChangePOItemStatus(isSave: true);
                    poItem.Save();
                    poItem.Reload();
                }
            return poItem;
        }
        public  static PurchaseOrderDetailForStock UpdatePackedQtyServed(int poItemId, decimal quantity, Session session= null)
        {
            if (session == null)
            { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }


            var poItem = PurchaseOrderDetailForStock.GetByPurchaseOrderStockId((int)poItemId, session: session);      
            poItem.PackedQtyServed += quantity;
            poItem.ChangePOItemStatus(isSave: true);

            return poItem;
        }
        public PurchaseOrderDetailForStock ChangePOItemStatus(bool isSave = true)
        {
            
            if (this.Quantity > 0 && this.QuantityServed == this.Quantity)
                this.StatusId = Convert.ToByte(Enterprise.Types.Enum.DocumentStatusActionTaken.Served);
            else if (this.Quantity > 0 && this.QuantityServed > 0 && this.Quantity < this.QuantityServed)
                this.StatusId = Convert.ToByte(Enterprise.Types.Enum.DocumentStatusActionTaken.Partial);
            else if (this.Quantity > 0 && this.QuantityServed == 0)
                this.StatusId = Convert.ToByte(Enterprise.Types.Enum.DocumentStatusActionTaken.Pending);

            if (this.PackedQty > 0 && this.PackedQtyServed == this.PackedQty)
                this.StatusId = Convert.ToByte(Enterprise.Types.Enum.DocumentStatusActionTaken.Served);
            else if (this.PackedQty > 0 && this.PackedQtyServed > 0 && this.PackedQty < this.PackedQtyServed)
                this.StatusId = Convert.ToByte(Enterprise.Types.Enum.DocumentStatusActionTaken.Partial);
            else if (this.PackedQty > 0 && this.PackedQtyServed == 0)
                this.StatusId = Convert.ToByte(Enterprise.Types.Enum.DocumentStatusActionTaken.Pending);

            if (isSave)
            {
                this.Save();
                this.Reload();
            }

            return this;


        }


        public PurchaseOrderDetailForStock UpdatePrepaymentDocumentIds(int? PrepaymentDocumentId, bool isRemove = false)
        {
            if (PrepaymentDocumentId != null)
            {
                if (this.PrepaymentDocumentIds == null)
                    this.PrepaymentDocumentIds = PrepaymentDocumentId.ToString();
                else
                {
                    bool isPrepaymentDocumentIdExists = false;
                    int[] nums = Array.ConvertAll(this.PrepaymentDocumentIds.Split(','), int.Parse);
                    foreach (int n in nums)
                    {
                        if (n == PrepaymentDocumentId)
                        {
                            isPrepaymentDocumentIdExists = true;
                            break;
                        }
                    }
                    if (!isPrepaymentDocumentIdExists && !isRemove)
                        this.PrepaymentDocumentIds += "," + PrepaymentDocumentId;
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

       

    }
}
