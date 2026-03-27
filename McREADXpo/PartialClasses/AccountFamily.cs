using System;
using DevExpress.Xpo;
using DevExpress.Data.Filtering;
namespace Enterprise.Types.GeneratedTypes.XPO
{

    public partial class AccountFamily
    {
        public static AccountFamily AddIfNotExist(string AccountFamilyName, Session session=null)
        {
            if (session == null)
                             { if (XpoDefault.Session == null) session = new Session(); else session=XpoDefault.Session;}
            AccountFamily AccountFamily = new AccountFamily();
            XPCollection AccountFamilyNames = new XPCollection(session, typeof(AccountFamily), CriteriaOperator.Parse("AccountFamilyName='" + AccountFamilyName.Trim() + "'"));
            if (AccountFamilyNames.Count == 0)
            {
                AccountFamily.AccountFamilyName = AccountFamilyName.Trim();
                AccountFamily.Save();
                return AccountFamily;

            }
            else
            {
                foreach (AccountFamily st in AccountFamilyNames)
                {
                    return st;
                }

            }
            return null;
        }

        public AccountFamily() : base(new Session()) { }
        public AccountFamily(Session session) : base(session) { }
        public override void AfterConstruction() { base.AfterConstruction(); }
    }

}
