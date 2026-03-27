using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Collections;
using System.Linq;
using System.Text;
using DevExpress.Xpo;
using Enterprise.Types.GeneratedTypes.XPO;
using DevExpress.Data.Filtering;



namespace Enterprise.Types.GeneratedTypes.XPO
{

    public partial class BranchSubsidiaryAccount
    {
        public static BranchSubsidiaryAccount GetBranchSubsidiaryAccountByBranchIdAndAccountId(Int32 BranchId, Int32 accountId, Session session = null)
        {
            if (accountId > 0)
            {
                if (session == null)
                { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }

                BranchSubsidiaryAccount BranchSubsidiaryAccount = null;
                XPCollection BranchSubsidiaryAccounts = new XPCollection(new Session(), typeof(BranchSubsidiaryAccount), CriteriaOperator.Parse("BranchId=" + BranchId + " AND AccountId=" + accountId));
                foreach (BranchSubsidiaryAccount item in BranchSubsidiaryAccounts)
                    BranchSubsidiaryAccount = item;
                if (BranchSubsidiaryAccount == null)
                {
                    BranchSubsidiaryAccount = new BranchSubsidiaryAccount(session);
                    BranchSubsidiaryAccount.BranchId = BranchId;
                    BranchSubsidiaryAccount.AccountId = accountId;
                    BranchSubsidiaryAccount.BranchLedgerId = 0;
                    BranchSubsidiaryAccount.Save();

                }
                return BranchSubsidiaryAccount;
            }
            else
                return null;
        }


        public static BranchSubsidiaryAccount GetBranchSubsidiaryAccountByBranchIdAndAccountId(Branch branch, Int32 accountId, Session session = null)
        {
            if (accountId > 0)
            {
                if (session == null)
                { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }

                BranchSubsidiaryAccount BranchSubsidiaryAccount = null;
                XPCollection BranchSubsidiaryAccounts = new XPCollection(new Session(), typeof(BranchSubsidiaryAccount), CriteriaOperator.Parse("BranchId=" + branch.BranchId + " AND AccountId=" + accountId));
                foreach (BranchSubsidiaryAccount item in BranchSubsidiaryAccounts)
                    BranchSubsidiaryAccount = item;
                if (BranchSubsidiaryAccount == null)
                {
                    BranchSubsidiaryAccount = new BranchSubsidiaryAccount(session);
                    BranchSubsidiaryAccount.BranchId = branch.BranchId;
                    BranchSubsidiaryAccount.AccountId = accountId;
                    BranchSubsidiaryAccount.BranchLedgerId = Convert.ToInt32(branch.LastBranchLedgerId);
                    BranchSubsidiaryAccount.Save();

                }
                return BranchSubsidiaryAccount;
            }
            else
                return null;
        }

        public static int CountBranchSubsidiaryAccountByBranchId(Int32 BranchId, int accountId, Session session = null)
        {
            if (session == null)
            { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }

            BranchSubsidiaryAccount BranchSubsidiaryAccount = null;
            XPCollection BranchSubsidiaryAccounts = new XPCollection(new Session(), typeof(BranchSubsidiaryAccount), CriteriaOperator.Parse("BranchId=" + BranchId));
            foreach (BranchSubsidiaryAccount item in BranchSubsidiaryAccounts)
                BranchSubsidiaryAccount = item;
            if (BranchSubsidiaryAccount == null)
            {
                BranchSubsidiaryAccount = new BranchSubsidiaryAccount(session);
                BranchSubsidiaryAccount.BranchId = BranchId;
                BranchSubsidiaryAccount.BranchLedgerId = 0;
                BranchSubsidiaryAccount.AccountId = accountId;
                BranchSubsidiaryAccount.Save();
                return 1;
            }
            return BranchSubsidiaryAccounts.Count;
        }


        public static BranchSubsidiaryAccount GetByBranchIdAndAccountId(Int32 BranchId, Int32 accountId, Session session = null)
        {
            if (accountId > 0)
            {
                if (session == null)
                     { if (XpoDefault.Session == null) session = new Session(); else session=XpoDefault.Session;}

                BranchSubsidiaryAccount BranchSubsidiaryAccount = null;
                XPCollection BranchSubsidiaryAccounts = new XPCollection(new Session(), typeof(BranchSubsidiaryAccount), CriteriaOperator.Parse("BranchId=" + BranchId + " AND AccountId=" + accountId));
                foreach (BranchSubsidiaryAccount item in BranchSubsidiaryAccounts)
                    BranchSubsidiaryAccount = item;
                if (BranchSubsidiaryAccount == null)
                {
                    BranchSubsidiaryAccount = new BranchSubsidiaryAccount(session);
                    BranchSubsidiaryAccount.BranchId = BranchId;
                    BranchSubsidiaryAccount.AccountId = accountId;
                    BranchSubsidiaryAccount.BranchLedgerId = 0;
                    BranchSubsidiaryAccount.Save();

                }
                return BranchSubsidiaryAccount;
            }
            else
                return null;
        }


        public static BranchSubsidiaryAccount GetByBranchAndAccountId(Branch branch, Int32 accountId, Session session = null)
        {
            if (accountId > 0)
            {
                if (session == null)
                     { if (XpoDefault.Session == null) session = new Session(); else session=XpoDefault.Session;}

                BranchSubsidiaryAccount BranchSubsidiaryAccount = null;
                XPCollection BranchSubsidiaryAccounts = new XPCollection(new Session(), typeof(BranchSubsidiaryAccount), CriteriaOperator.Parse("BranchId=" + branch.BranchId + " AND AccountId=" + accountId));
                foreach (BranchSubsidiaryAccount item in BranchSubsidiaryAccounts)
                    BranchSubsidiaryAccount = item;
                if (BranchSubsidiaryAccount == null)
                {
                    BranchSubsidiaryAccount = new BranchSubsidiaryAccount(session);
                    BranchSubsidiaryAccount.BranchId = branch.BranchId;
                    BranchSubsidiaryAccount.AccountId = accountId;
                    BranchSubsidiaryAccount.BranchLedgerId = Convert.ToInt32(branch.LastBranchLedgerId);
                    BranchSubsidiaryAccount.Save();
                }
                return BranchSubsidiaryAccount;
            }
            else
                return null;
        }

        //public static int CountBranchSubsidiaryAccountByBranchId(Int32 BranchId, int accountId, Session session = null)
        //{
        //    if (session == null)
        //         { if (XpoDefault.Session == null) session = new Session(); else session=XpoDefault.Session;}

        //    BranchSubsidiaryAccount BranchSubsidiaryAccount = null;
        //    XPCollection BranchSubsidiaryAccounts = new XPCollection(new Session(), typeof(BranchSubsidiaryAccount), CriteriaOperator.Parse("BranchId=" + BranchId));
        //    foreach (BranchSubsidiaryAccount item in BranchSubsidiaryAccounts)
        //        BranchSubsidiaryAccount = item;
        //    if (BranchSubsidiaryAccount == null)
        //    {
        //        BranchSubsidiaryAccount = new BranchSubsidiaryAccount(session);
        //        BranchSubsidiaryAccount.BranchId = BranchId;
        //        BranchSubsidiaryAccount.BranchLedgerId = 0;
        //        BranchSubsidiaryAccount.AccountId = accountId;
        //        BranchSubsidiaryAccount.Save();
        //        return 1;
        //    }
        //    return BranchSubsidiaryAccounts.Count;
        //}


    }
}
