using System;
using System.Collections;
using System.Linq;
using System.Text;
using DevExpress.Xpo;
using DevExpress.Data.Filtering;
using DevExpress.Xpo.DB;
using Enterprise.Types.Generated.XPO.HelperClasses;


namespace Enterprise.Types.GeneratedTypes.XPO
{
    public partial class StockReceipt : IEntityReadOnly
    {
        public StockReceipt Load(Int32 id)
        {
            return this.Session.GetObjectByKey(this.ClassInfo, id, true) as StockReceipt;
        }
        public static StockReceipt GetByStockReceiptId(Int32 id, Session session = null)
        {
            if (session == null)
                 { if (XpoDefault.Session == null) session = new Session(); else session=XpoDefault.Session;}

            return session.GetObjectByKey(typeof(StockReceipt), id, true) as StockReceipt;
      }
        //public StockReceipt GetByDocumentId(Int32 documentId)
        //{
        //    ICollection stockReceipts;
        //    StockReceipt stockReceipt = null;
        //    string criteria = "DocumentId=" + documentId.ToString();
        //    SortingCollection sortCollection = new SortingCollection();

        //    sortCollection.Add(new SortProperty("StockReceiptId", SortingDirection.Ascending));


        //    stockReceipts = this.Session.GetObjects(this.ClassInfo, CriteriaOperator.Parse(criteria), sortCollection, 1, false, true);


        //    foreach (StockReceipt header in stockReceipts)
        //    {
        //        stockReceipt = header;
        //    }
        //    return stockReceipt;
        //}

        public static StockReceipt GetByDocumentId(Int32 documentId, Session session = null)
        {
            if (session == null)
                 { if (XpoDefault.Session == null) session = new Session(); else session=XpoDefault.Session;}

            string criteria = "DocumentId=" + documentId.ToString();
            XPCollection StockReceiptList = new XPCollection(session, typeof(StockReceipt), CriteriaOperator.Parse(criteria));
            if (StockReceiptList.Count > 0)
                return StockReceiptList[0] as StockReceipt;
            else
                return null;
        }

        public bool CancelEntry(Personnel approvingPersonnel, string strReason)
        {
            if (!this.IsCancelled)
            {
                try
                {
                    this.Remarks = "*** CANCELLED: Reason:" + strReason + "..." + this.Remarks;
                    this.IsCancelled = true;
                    this.Status = Convert.ToByte(Enterprise.Types.Enum.DocumentStatusActionTaken.Cancelled);

                    this.Save();
                    this.Reload();

               
                    return true;
                }
                catch (Exception err)
                {
                    return true;
                }
            }
            return false;

        }




        public StockReceipt UpdateAP_VoucherIds(int? AP_VoucherId, bool isRemove = false)
        {
           return (StockReceipt) this.UpdateIDWithValue(IDField:"AP_VoucherIds", id: AP_VoucherId, isRemove: isRemove);
        }



    }
}
