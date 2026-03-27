using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using DevExpress.Xpo;
using DevExpress.Data.Filtering;




namespace Enterprise.Types.GeneratedTypes.XPO
{
    public partial class AccountsPayableConfig
    {
        public static XPCollection GetAll(Session session = null)
        {

            if (session == null)
                 { if (XpoDefault.Session == null) session = new Session(); else session=XpoDefault.Session;}

            // string criteria = "VoucherId=" + VoucherId.ToString();

            return new XPCollection(session, typeof(AccountsPayableConfig));
        }

        public AccountsPayableConfig Load(Int32 id)
        {
            return this.Session.GetObjectByKey(this.ClassInfo, id) as AccountsPayableConfig;
        }

        public static AccountsPayableConfig GetByAccountsPayableConfigId(int id, Session session = null)
        {
            if (session == null)
                 { if (XpoDefault.Session == null) session = new Session(); else session=XpoDefault.Session;}
            return session.GetObjectByKey(typeof(AccountsPayableConfig), id, true) as AccountsPayableConfig;
        }


        public static AccountsPayableConfig GetByCreditAccountId(int CreditAccountId, Session session = null)
        {
            if (session == null)
                 { if (XpoDefault.Session == null) session = new Session(); else session=XpoDefault.Session;}

            AccountsPayableConfig accountsPayableConfig = null;
            XPCollection AccountsPayableConfigs = new XPCollection(session, typeof(AccountsPayableConfig), CriteriaOperator.Parse($"CreditAccountId={CreditAccountId}"));
            if (AccountsPayableConfigs.Count > 0)
            {
                foreach (AccountsPayableConfig AccountsPayableConfig in AccountsPayableConfigs)
                {
                    accountsPayableConfig = AccountsPayableConfig;
                    break;
                }
            }
            return accountsPayableConfig;
        }


        public static XPCollection GetAllByCreditAccountId(int CreditAccountId, Session session = null)
        {
            if (session == null)
            { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }

        
            return new XPCollection(session, typeof(AccountsPayableConfig), CriteriaOperator.Parse($"CreditAccountId={CreditAccountId}"));

        }


        public static AccountsPayableConfig GetByDebitAccountId(int DebitAccountId, Session session = null)
        {
            if (session == null)
                 { if (XpoDefault.Session == null) session = new Session(); else session=XpoDefault.Session;}

            AccountsPayableConfig accountsPayableConfig = null;
            XPCollection AccountsPayableConfigs = new XPCollection(session, typeof(AccountsPayableConfig), CriteriaOperator.Parse("DebitAccountId=" + DebitAccountId));
            foreach (AccountsPayableConfig AccountsPayableConfig in AccountsPayableConfigs)
                accountsPayableConfig = AccountsPayableConfig;
            return accountsPayableConfig;
        }




  public static AccountsPayableConfig GetByDebitAndCreditAccountId(int DebitAccountId, int CreditAccountId, Session session = null)
        {
            if (session == null)
                 { if (XpoDefault.Session == null) session = new Session(); else session=XpoDefault.Session;}

            AccountsPayableConfig accountsPayableConfig = null;
            XPCollection AccountsPayableConfigs = new XPCollection(session, typeof(AccountsPayableConfig), CriteriaOperator.Parse("DebitAccountId=" + DebitAccountId + " AND CreditAccountId="+ CreditAccountId));
            foreach (AccountsPayableConfig AccountsPayableConfig in AccountsPayableConfigs)
                accountsPayableConfig = AccountsPayableConfig;
            return accountsPayableConfig;
        }

    }
}

