using System;
using DevExpress.Xpo;
using DevExpress.Data.Filtering;
namespace Enterprise.Types.GeneratedTypes.XPO
{

    public partial class AccountClass
    {
        public static AccountClass AddIfNotExist(string AccountClassName)
        {
            AccountClass AccountClass = new AccountClass();
            XPCollection AccountClassNames = new XPCollection(AccountClass.Session, typeof(AccountClass), CriteriaOperator.Parse("AccountClassName='" + AccountClassName.Trim() + "'"));
            if (AccountClassNames.Count == 0)
            {
                AccountClass.AccountClassName = AccountClassName.Trim();
                AccountClass.Save();
                return AccountClass;

            }
            else
            {
                foreach (AccountClass st in AccountClassNames)
                {
                    return st;
                }

            }
            return null;
        }

        public AccountClass() : base(new Session()) { }
        public AccountClass(Session session) : base(session) { }
        public override void AfterConstruction() { base.AfterConstruction(); }
    }

}
