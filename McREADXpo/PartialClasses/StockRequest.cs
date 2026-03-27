using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using DevExpress.Xpo;
using DevExpress.Xpo.DB;
using DevExpress.Data.Filtering;

namespace Enterprise.Types.GeneratedTypes.XPO
{
    public partial class StockRequest 
    {

        #region Methods

        public StockRequest Load(Int32 id)
        {
            return this.Session.GetObjectByKey(this.ClassInfo, id) as StockRequest;
        }

        public static StockRequest GetByStockRequestId(Int32 id, Session session = null)
        {
            if (session == null)
                 { if (XpoDefault.Session == null) session = new Session(); else session=XpoDefault.Session;}
            return session.GetObjectByKey(typeof(StockRequest), id) as StockRequest;
        }


        public static int GetRowCount(Session session = null)
        {
            if (session == null)
                 { if (XpoDefault.Session == null) session = new Session(); else session=XpoDefault.Session;}
            var rows = session.ExecuteScalar("Select Count(*) From StockRequest");
            return Convert.ToInt32(rows);
        }

        public static StockRequest GetByDocumentId(Int32 documentId, Session session = null)
        {
            if (session == null)
                 { if (XpoDefault.Session == null) session = new Session(); else session=XpoDefault.Session;}

            string criteria = "DocumentId=" + documentId.ToString();
            XPCollection StockRequestList = new XPCollection(session, typeof(StockRequest), CriteriaOperator.Parse(criteria));
            if (StockRequestList.Count > 0)
                return StockRequestList[0] as StockRequest;
            else
                return null;
        }

        #endregion
    }
}
