using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using DevExpress.Xpo;
using DevExpress.Data.Filtering;




namespace Enterprise.Types.GeneratedTypes.XPO
{
    public partial class AccountsReceivableConfig
    {
        public static XPCollection GetAll(Session session = null)
        {

            if (session == null)
                 { if (XpoDefault.Session == null) session = new Session(); else session=XpoDefault.Session;}

            // string criteria = "VoucherId=" + VoucherId.ToString();

            return new XPCollection(session, typeof(AccountsReceivableConfig));
        }

        public AccountsReceivableConfig Load(Int32 id)
        {
            return this.Session.GetObjectByKey(this.ClassInfo, id, true) as AccountsReceivableConfig;
        }

        public static AccountsReceivableConfig GetByAccountsReceivableConfigId(Int32 id, Session session=null)
        {
            if (session == null)
                 { if (XpoDefault.Session == null) session = new Session(); else session=XpoDefault.Session;}

            return session.GetObjectByKey(typeof(AccountsReceivableConfig), id, true ) as AccountsReceivableConfig;
        }

        public static AccountsReceivableConfig GetByDebitAccountId(int debitAccountId, Session session = null)
        {
                if (session == null)
                     { if (XpoDefault.Session == null) session = new Session(); else session=XpoDefault.Session;}

                AccountsReceivableConfig accountsReceivableConfig =null;
            XPCollection AccountsReceivableConfigs = new XPCollection(session,typeof(AccountsReceivableConfig), CriteriaOperator.Parse("DebitAccountId=" + debitAccountId));
            foreach (AccountsReceivableConfig AccountsReceivableConfig in AccountsReceivableConfigs)
                accountsReceivableConfig = AccountsReceivableConfig;
            return accountsReceivableConfig;
        }

        public static XPCollection GetAllByDebitAccountId(int debitAccountId, Session session = null)
        {
            if (session == null)
            { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }

            AccountsReceivableConfig accountsReceivableConfig = null;
            return new XPCollection(session, typeof(AccountsReceivableConfig), CriteriaOperator.Parse("DebitAccountId=" + debitAccountId));
           
        }

        public  static AccountsReceivableConfig GetByCreditAccountId(int creditAccountId, Session session=null)
        {
            if (session == null)
                 { if (XpoDefault.Session == null) session = new Session(); else session=XpoDefault.Session;}

            AccountsReceivableConfig accountsReceivableConfig =null;
            XPCollection AccountsReceivableConfigs = new XPCollection(session, typeof(AccountsReceivableConfig), CriteriaOperator.Parse("CreditAccountId=" + creditAccountId));
            foreach (AccountsReceivableConfig AccountsReceivableConfig in AccountsReceivableConfigs)
                accountsReceivableConfig = AccountsReceivableConfig;
            return accountsReceivableConfig;
        }

     public  static AccountsReceivableConfig GetByDebitAndCreditAccountId(int debitAccountId,int creditAccountId, Session session=null)
        {
            if (session == null)
                 { if (XpoDefault.Session == null) session = new Session(); else session=XpoDefault.Session;}

            AccountsReceivableConfig accountsReceivableConfig =null;
            XPCollection AccountsReceivableConfigs = new XPCollection(session, typeof(AccountsReceivableConfig), CriteriaOperator.Parse("CreditAccountId=" + creditAccountId + " AND DebitAccountId="+debitAccountId));
            foreach (AccountsReceivableConfig AccountsReceivableConfig in AccountsReceivableConfigs)
                accountsReceivableConfig = AccountsReceivableConfig;
            return accountsReceivableConfig;
        }


    
    }
}

