using System;
using System.Collections;
using System.Linq;
using System.Text;
using DevExpress.Xpo;
using DevExpress.Data.Filtering;
using DevExpress.Xpo.DB;


namespace Enterprise.Types.GeneratedTypes.XPO
{
    public partial class StockIssuance : IEntityReadOnly
    {
        public StockIssuance Load(Int32 id)
        {
            return this.Session.GetObjectByKey(typeof(StockIssuance), id, true) as StockIssuance;

        }

        public static StockIssuance GetByDocumentId(Int32 documentId, Session session = null)
        {
            if (session == null)
            { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }

            string criteria = "DocumentId=" + documentId.ToString();
            XPCollection StockIssuanceList = new XPCollection(session, typeof(StockIssuance), CriteriaOperator.Parse(criteria));
            if (StockIssuanceList.Count > 0)
                return StockIssuanceList[0] as StockIssuance;
            else
                return null;
        }


        public static StockIssuance GetByStockIssuanceId(Int32 Id, Session session = null)
        {
            if (session == null)
                 { if (XpoDefault.Session == null) session = new Session(); else session=XpoDefault.Session;}
            return session.GetObjectByKey(typeof(StockIssuance), Id, true) as StockIssuance;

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


    }
}


