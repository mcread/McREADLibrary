using System;
using System.Collections;
using System.Linq;
using System.Text;
using DevExpress.Xpo;
using DevExpress.Data.Filtering;
using DevExpress.Xpo.DB;

namespace Enterprise.Types.GeneratedTypes.XPO
{
    public partial class PurchaseReturn : IEntityReadOnly
    {       


        #region Methods

        public PurchaseReturn Load(Int32 id)
        {
            return this.Session.GetObjectByKey(this.ClassInfo, id) as PurchaseReturn;
        }

        public static PurchaseReturn GetByPurchaseReturnId(Int32 id, Session session = null)
        {
            if (session == null)
            { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }
            return session.GetObjectByKey(typeof(PurchaseReturn), id) as PurchaseReturn;
        }


        public static int GetRowCount(Session session = null)
        {
            if (session == null)
            { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }
            var rows = session.ExecuteScalar("Select Count(*) From PurchaseReturn");
            return Convert.ToInt32(rows);
        }

        public static PurchaseReturn GetByDocumentId(Int32 documentId, Session session = null)
        {
            if (session == null)
            { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }

            string criteria = "DocumentId=" + documentId.ToString();
            XPCollection PurchaseReturnList = new XPCollection(session, typeof(PurchaseReturn), CriteriaOperator.Parse(criteria));
            if (PurchaseReturnList.Count > 0)
                return PurchaseReturnList[0] as PurchaseReturn;
            else
                return null;
        }




        #endregion






    }
}
