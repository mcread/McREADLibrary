using System;
using System.Collections;
using System.Linq;
using System.Text;
using DevExpress.Xpo;
using DevExpress.Data.Filtering;
using DevExpress.Xpo.DB;


namespace Enterprise.Types.GeneratedTypes.XPO
{
    public partial class StockIssuanceType
    {
        public static XPCollection GetAll(Session session = null)
        {

            if (session == null)
                 { if (XpoDefault.Session == null) session = new Session(); else session=XpoDefault.Session;}

            // string criteria = "VoucherId=" + VoucherId.ToString();

            return new XPCollection(session, typeof(StockIssuanceType));
        }


        public static StockIssuanceType GetByIssuanceTypeId(Int32 id, Session session=null)
        {
            if (session == null)
                 { if (XpoDefault.Session == null) session = new Session(); else session=XpoDefault.Session;}

           return session.GetObjectByKey(typeof(StockIssuanceType), id) as StockIssuanceType;
        }
        public static void AddIfNotExist(ChartOfAccount account, Session session = null)
        {
            if (session == null)
                 { if (XpoDefault.Session == null) session = new Session(); else session=XpoDefault.Session;}

            StockIssuanceType st = StockIssuanceType.GetByAccountId(account.AccountId, session);
            if (st == null)
            {
                st = new StockIssuanceType(session);
                st.AccountId = account.AccountId;
                st.Description = account.AccountName;
                st.Save();
            }

        }

        public static StockIssuanceType GetByAccountId(int accountId, Session session = null)
        {
            if (session == null)
                return new Session().GetObjectByKey(typeof(StockIssuanceType), accountId) as StockIssuanceType;
            else
                return session.GetObjectByKey(typeof(StockIssuanceType), accountId) as StockIssuanceType;
        }



    }
}
