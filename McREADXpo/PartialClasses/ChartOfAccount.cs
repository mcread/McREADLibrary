using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using DevExpress.Xpo;
using DevExpress.Xpo.DB;

namespace Enterprise.Types.GeneratedTypes.XPO
{
    public partial class ChartOfAccount
    {
        public static XPCollection GetAll(Session session = null)
        {

            if (session == null)
                 { if (XpoDefault.Session == null) session = new Session(); else session=XpoDefault.Session;}

            // string criteria = "VoucherId=" + VoucherId.ToString();

            return new XPCollection(session, typeof(ChartOfAccount));
        }
        public ChartOfAccount Load(Int32 ChartOfAccountId)
        {
            return this.Session.GetObjectByKey(this.ClassInfo, ChartOfAccountId) as ChartOfAccount;

        }

        public static ChartOfAccount GetByAccountId(Int32 ChartOfAccountId, Session session = null)
        {
            try
            {

                if (session == null)
                    return new Session().GetObjectByKey(typeof(ChartOfAccount), ChartOfAccountId) as ChartOfAccount;
                else
                    return session.GetObjectByKey(typeof(ChartOfAccount), ChartOfAccountId) as ChartOfAccount;
            }
            catch ( Exception err )
            {
                throw err;
            }
        }

        public int GetDepthLevel(int AccountId)
        {
            int nthLevel = 1;
            ChartOfAccount acc = new ChartOfAccount();

            acc = acc.Load(AccountId);
            while (acc.ParentAccountId != null)
            {
                acc = acc.Load(Convert.ToInt32(acc.ParentAccountId));
                nthLevel++;
            }
            acc = null;
            return nthLevel;
        }

        // Fields...
        private string _AccountShortName;
        [Size(50)]
        public string AccountShortName
        {
            get
            {
                return _AccountShortName;
            }
            set
            {
                SetPropertyValue("AccountShortName", ref _AccountShortName, value);
            }
        }

        public static XPDataView GetChartOfAccountLookup(Session session=null)
        {
            if (session == null)
            { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }

            SelectedData resultSet = session.ExecuteQuery("SELECT ChartOfAccount.AccountName, ChartOfAccount.AccountId,ChartOfAccount.AccountFamilyName,ChartOfAccount.AccountClassName,ChartOfAccount.AccountShortName,ChartOfAccount.AccountCode FROM ChartOfAccount  WHERE (ChartOfAccount.IsActive = 1 AND ChartOfAccount.IsVisible = 1) ORDER BY ChartOfAccount.AccountName");

            XPDataView xpd = new XPDataView();
            xpd.AddProperty("AccountName", typeof(string));
            xpd.AddProperty("AccountId", typeof(int));
            xpd.AddProperty("AccountFamilyName", typeof(string));
            xpd.AddProperty("AccountClassName", typeof(string));
            xpd.AddProperty("AccountShortName", typeof(string));
            xpd.AddProperty("AccountCode", typeof(string));

            xpd.LoadData(resultSet);

            return xpd;
        }

     






    }
}
