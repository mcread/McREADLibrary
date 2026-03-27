using System;
using DevExpress.Xpo;
using DevExpress.Xpo.Metadata;
using DevExpress.Data.Filtering;
using System.Collections.Generic;
using System.ComponentModel;
using System.Reflection;
using Enterprise.Types;
using System.Runtime.Serialization;
namespace Enterprise.Types.Generated.XPO.Database
{
    [DataContract]
    public partial class StockReceiptDetailView
    {
        public static System.Collections.Generic.ICollection<StockReceiptDetailView> GetByPurchaseOrderStockId(Int32 id, Session session = null)
        {
            if (session == null)
            { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }


            string WhereClause = " PurchaseOrderStockId="+id.ToString();
            string strFields = TypesHelper.GetObjectPropertiesAsStringList(typeof(StockReceiptDetailView), session);
            
            string strSQL = "SELECT " +strFields + " FROM StockReceiptDetailView ";
            
            if (WhereClause != null)
                strSQL += " WHERE " + WhereClause;

            return session.GetObjectsFromQuery<StockReceiptDetailView>(strSQL);
        }


        public StockReceiptDetailView(Session session) : base(session) { }
        public override void AfterConstruction() { base.AfterConstruction(); }
    }

}
