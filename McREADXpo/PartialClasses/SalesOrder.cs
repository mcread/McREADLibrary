using System;
using System.Collections;
using System.Linq;
using System.Text;
using  DevExpress.Xpo;
using DevExpress.Data.Filtering ;
using DevExpress.Xpo.DB ;
using System.Data;
using DevExpress.XtraRichEdit.Model;

namespace Enterprise.Types.GeneratedTypes.XPO
{
    public partial class SalesOrder : IEntityReadOnly
    {
        public SalesOrder Load(Int32 salesOrderId)
        {
            return this.Session.GetObjectByKey(this.ClassInfo, salesOrderId) as SalesOrder;

        }

        public static SalesOrder GetBySalesOrderId(Int32 SalesOrderId, Session session = null)

        {
            if (session == null)
                 { if (XpoDefault.Session == null) session = new Session(); else session=XpoDefault.Session;}
            return session.GetObjectByKey(typeof(SalesOrder), SalesOrderId) as SalesOrder;

        }

        public static  void UpdateStatus(int soHeaderId)
        {
            Session session = new Session();
            var soHeader = SalesOrder.GetBySalesOrderId(soHeaderId, session);
            if (soHeader!=null)
            {
                var soDetails = SalesOrderDetail.GetSalesOrderDetailsBySalesOrderId(soHeaderId,session);
                bool isServed = true;
                foreach(SalesOrderDetail soDetail in soDetails)
                {
                    if (soDetail.Quantity != soDetail.QuantityServed)
                    {
                        isServed = false;
                        break;
                    }
                }
                if (isServed)
                {
                    soHeader.IsServed = true;
                }
                else
                    soHeader.IsServed = false;

                soHeader.Save();
                soHeader.Reload();
            }

        }

        public static SalesOrder GetByDocumentId(Int32 documentId, Session session = null)
        {
            if (session == null)
            { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }

            string criteria = "DocumentId=" + documentId.ToString();
            XPCollection SalesOrderList = new XPCollection(session, typeof(SalesOrder), CriteriaOperator.Parse(criteria));
            if (SalesOrderList.Count > 0)
                return SalesOrderList[0] as SalesOrder;
            else
                return null;
        }

//        public  SalesOrder GetByDocumentId(Int32 documentId)
//        {
//            ICollection salesOrders;
//            SalesOrder salesOrder=null;
//            string criteria = "DocumentId=" + documentId.ToString();
//            SortingCollection sortCollection = new SortingCollection();
      
//sortCollection.Add(new SortProperty("SalesOrderId", SortingDirection.Ascending));

            
//           salesOrders = this.Session.GetObjects(this.ClassInfo , CriteriaOperator.Parse(criteria),sortCollection,1,false ,true);

//           foreach (SalesOrder header in salesOrders)
//           {
//               salesOrder = header;
//           }
//            return salesOrder;
//        }

        public void CancelEntry(bool isDoNotUpdateInventory, bool IsEnableInventory)
        {
            XPCollection salesDetailList = SalesOrderDetail.GetSalesOrderDetailsBySalesOrderId(this.SalesOrderId);
            foreach (SalesOrderDetail saleItem in salesDetailList)
            {
                saleItem.CancelEntry(isDoNotUpdateInventory,IsEnableInventory);
            }

            this.IsCancelled = true;
            this.Save();
        }
    }
}
