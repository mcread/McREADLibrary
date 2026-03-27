using System;
using DevExpress.Xpo;
using DevExpress.Xpo.DB;
using DevExpress.Data.Filtering;
namespace Enterprise.Types.GeneratedTypes.XPO
{

    public partial class BankCodes
    {
        public BankCodes Load(string bankCode)
        {
            return this.Session.GetObjectByKey(this.ClassInfo, bankCode) as BankCodes;

        }

        public static XPDataView GetBankCodeLookup(Session session = null)
        {

            if (session == null)
            { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }

            SelectedData resultSet = session.ExecuteQuery("SELECT BankCodes.BankCode FROM BankCodes ORDER BY BankCodes.BankCode");

            XPDataView xpd = new XPDataView();
            xpd.AddProperty("BankCode", typeof(string));
            xpd.LoadData(resultSet);

            return xpd;
        }   
    }

}
