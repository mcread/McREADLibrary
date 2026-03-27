using System;
using System.Collections;
using System.Linq;
using System.Text;
using DevExpress.Xpo;
using Enterprise.Types.GeneratedTypes.XPO;
using DevExpress.Data.Filtering;
using DevExpress.Xpo.DB;

namespace Enterprise.Types.GeneratedTypes.XPO
{
    public partial class BranchLedger
    {
        public BranchLedger Load(Int32 id)
        {
            return this.Session.GetObjectByKey(this.ClassInfo, id) as BranchLedger;
        }

        public static BranchLedger GetByDocumentId(Int32 documentId, Session session = null)
        {
            if (session == null)
            { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }

            string criteria = "DocumentId=" + documentId.ToString();
            XPCollection BranchLedgerList = new XPCollection(session, typeof(BranchLedger), CriteriaOperator.Parse(criteria));
            if (BranchLedgerList.Count == 1)
                return BranchLedgerList[0] as BranchLedger;
            else
                return null;
        }

        SubsidiaryAccountLedger tess = null;
        public static BranchLedger GetByBranchIdAndDocumentId(Int32 BranchId, Int32 documentId, Session session = null)
        {
            if (session == null)
            { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }

            var op1 = new BinaryOperator("BranchId", BranchId, BinaryOperatorType.Equal);
            var op2 = new BinaryOperator("DocumentId", documentId, BinaryOperatorType.Equal);
            XPCollection BranchLedgerList = new XPCollection(session, typeof(BranchLedger), GroupOperator.Combine(GroupOperatorType.And, op1, op2));
            if (BranchLedgerList.Count == 1)
                return BranchLedgerList[0] as BranchLedger;
            else
                return null;
        }

        public static BranchLedger GetByVoucherDetailId(Int32 voucherDetailId, Session session = null)
        {
            if (session == null)
                 { if (XpoDefault.Session == null) session = new Session(); else session=XpoDefault.Session;}

            string criteria = "VoucherDetailId=" + voucherDetailId.ToString();
            XPCollection BranchLedgerList = new XPCollection(session, typeof(BranchLedger), CriteriaOperator.Parse(criteria));
            if (BranchLedgerList.Count == 1)
                return BranchLedgerList[0] as BranchLedger;
            else
                return null;
        }

        //public static BranchLedger GetByDocumentId(Int32 documentId, Session session = null)
        //{
        //    if (session == null)
        //         { if (XpoDefault.Session == null) session = new Session(); else session=XpoDefault.Session;}

        //    string criteria = "DocumentId=" + documentId.ToString();
        //    XPCollection BranchLedgerList = new XPCollection(new Session(), typeof(BranchLedger), CriteriaOperator.Parse(criteria));
        //    if (BranchLedgerList.Count > 0)
        //        return BranchLedgerList[0] as BranchLedger;
        //    return null;
        //}

        public static BranchLedger GetByBranchLedgerId(Int32 BranchLedgerId, Session session = null)
        {
            if (session == null)
                 { if (XpoDefault.Session == null) session = new Session(); else session=XpoDefault.Session;}

            return session.GetObjectByKey(typeof(BranchLedger), BranchLedgerId, true) as BranchLedger;

        }

        public static BranchLedger GetBranchLedgerByBranchLedgerIdAndAccountId(Int32 BranchLedgerId, Int32 accountId, Session session = null)
        {
            if (session == null)
                 { if (XpoDefault.Session == null) session = new Session(); else session=XpoDefault.Session;}

            BranchLedger BranchLedger = null;
            XPCollection BranchLedgers = new XPCollection(new Session(), typeof(BranchLedger), CriteriaOperator.Parse("BranchLedgerId=" + BranchLedgerId + " AND AccountId=" + accountId));
            foreach (BranchLedger item in BranchLedgers)
                BranchLedger = item;
            return BranchLedger;
        }

        public static BranchLedger GetBranchLedgerByLastBranchLedgerId(Int32 lastBranchLedgerId, Session session = null)
        {
            if (session == null)
                 { if (XpoDefault.Session == null) session = new Session(); else session=XpoDefault.Session;}

            BranchLedger BranchLedger = null;
            XPCollection BranchLedgers = new XPCollection(new Session(), typeof(BranchLedger), CriteriaOperator.Parse("LastBranchLedgerId=" + lastBranchLedgerId));
            foreach (BranchLedger item in BranchLedgers)
                BranchLedger = item;
            return BranchLedger;
        }


        public ICollection GetByBranchIdAndStartingLedgerId(Int32 BranchId, Int32 startingBranchLedgerId)
        {
            string criteria = "BranchId=" + BranchId.ToString() + " AND BranchLedgerId > " + startingBranchLedgerId.ToString();
            string selectQry = "Select * from BranchLedger where " + criteria + " Order By BranchLedgerId";
            ICollection LedgerList = this.Session.GetObjectsByKeyFromQuery(this.ClassInfo, true, selectQry);
            // XPCollection AccountsReceivableTradeLedgerList = new XPCollection(new Session(), typeof(AccountsReceivableTradeLedger), CriteriaOperator.Parse(criteria));
            //AccountsReceivableTradeLedgerList.Sorting.Add(new SortProperty("AccountsReceivableTradeLedgerId", DevExpress.Xpo.DB.SortingDirection.Ascending));

            return LedgerList;
        }

        

        public static void UpdateBranchLedgerBalance(BranchLedger baseBranchLedgerEntry, decimal? beginningBalance=null, bool IsDownwards = true)
        {
            if (beginningBalance!=null)
            {
                baseBranchLedgerEntry.PreviousBalance = Convert.ToDecimal(beginningBalance);
                baseBranchLedgerEntry.CurrentBalance = baseBranchLedgerEntry.PreviousBalance - baseBranchLedgerEntry.Debit + baseBranchLedgerEntry.Credit;
                //baseBranchLedgerEntry.LastBranchLedgerId = baselastEntry.BranchLedgerId;
                baseBranchLedgerEntry.Save();
                baseBranchLedgerEntry.Reload();

            }
            BranchLedger lastEntry = baseBranchLedgerEntry;
            //get reszt of the ledger entries
            //ICollection BranchLedgerList = baseBranchLedgerEntry.GetByBranchIdAndStartingLedgerId(baseBranchLedgerEntry.BranchId, baseBranchLedgerEntry.BranchLedgerId);
            XPCollection ledgerList = BranchLedger.GetByLedgerIdAndBranchIdAndAccountIdAndHostBranchId(ledgerId: baseBranchLedgerEntry.BranchLedgerId, branchId: baseBranchLedgerEntry.BranchId, accountId: baseBranchLedgerEntry.AccountId, hostBranchId: (int) baseBranchLedgerEntry.HostBranchId);
            if (ledgerList.Count > 0)
            {
                var account = ChartOfAccount.GetByAccountId(baseBranchLedgerEntry.AccountId);
                foreach (BranchLedger ledgerEntry in ledgerList)
                {
                    ledgerEntry.PreviousBalance = lastEntry.CurrentBalance;
                    if (account.AccountFamilyName == "ASSET")
                        ledgerEntry.CurrentBalance = ledgerEntry.PreviousBalance + ledgerEntry.Debit - ledgerEntry.Credit;

                    if (account.AccountFamilyName == "EXPENSE")
                        ledgerEntry.CurrentBalance = ledgerEntry.PreviousBalance + ledgerEntry.Debit - ledgerEntry.Credit;

                    if (account.AccountFamilyName == "REVENUE")
                        ledgerEntry.CurrentBalance = ledgerEntry.PreviousBalance - ledgerEntry.Debit + ledgerEntry.Credit;

                    if (account.AccountFamilyName == "LIABILITY")
                        ledgerEntry.CurrentBalance = ledgerEntry.PreviousBalance - ledgerEntry.Debit + ledgerEntry.Credit;

                    ledgerEntry.LastBranchLedgerId = lastEntry.BranchLedgerId;
                    ledgerEntry.Save();
                    ledgerEntry.Reload();
                    lastEntry = ledgerEntry;
                }

                if (lastEntry.AccountId > 0)
                {
                    BranchSubsidiaryAccount subAccountSettings = BranchSubsidiaryAccount.GetByBranchIdAndAccountId((int)lastEntry.BranchId,(int) lastEntry.AccountId);
                    if (subAccountSettings != null)
                    {
                        subAccountSettings.BranchLedgerId = lastEntry.BranchLedgerId;
                        subAccountSettings.Save();
                        subAccountSettings.Reload();
                    }

                    subAccountSettings = null;
                }
                else
                {
                    Branch entity = Branch.GetByBranchId(lastEntry.BranchId);
                    entity.LastBranchLedgerId = lastEntry.BranchLedgerId;
                    entity.Save();
                    entity.Reload();
                    entity = null;
                }
            }

            lastEntry = null;
            baseBranchLedgerEntry = null;
        }


        public static XPCollection GetByLedgerIdAndBranchIdAndAccountIdAndHostBranchId(Int32 ledgerId,int branchId, int accountId, int hostBranchId, Session session = null)
        {
            if (session == null)
                session = new Session();
          
                CriteriaOperator filter1 = new BinaryOperator("BranchLedgerId", ledgerId, BinaryOperatorType.Greater);
                CriteriaOperator filter2 = new BinaryOperator("BranchId", branchId, BinaryOperatorType.Equal);
                CriteriaOperator filter3 = new BinaryOperator("AccountId", accountId, BinaryOperatorType.Equal);
                 CriteriaOperator filter4 = new BinaryOperator("HostBranchId", hostBranchId, BinaryOperatorType.Equal);
          //, new BinaryOperator("CompoundKey1.CheckTime", dat1, BinaryOperatorType.GreaterOrEqual), new BinaryOperator("CompoundKey1.CheckTime", dat2, BinaryOperatorType.LessOrEqual));
            SortingCollection sortCollection = new SortingCollection();

                sortCollection.Add(new SortProperty("BranchLedgerId", SortingDirection.Ascending));
                XPCollection ledgerDetailList = new XPCollection(session, typeof(BranchLedger), GroupOperator.Combine(GroupOperatorType.And, filter1, filter2, filter3, filter4));
                return ledgerDetailList;
            
        }


        public static XPCollection GetByBranchIdAndAccountIdAndHostBranchId(int branchId, int accountId, int hostBranchId, Session session = null)
        {
            if (session == null)
                session = new Session();

            //CriteriaOperator filter1 = new BinaryOperator("BranchLedgerId", ledgerId, BinaryOperatorType.Greater);
            CriteriaOperator filter2 = new BinaryOperator("BranchId", branchId, BinaryOperatorType.Equal);
            CriteriaOperator filter3 = new BinaryOperator("AccountId", accountId, BinaryOperatorType.Equal);
            CriteriaOperator filter4 = new BinaryOperator("HostBranchId", hostBranchId, BinaryOperatorType.Equal);
            //, new BinaryOperator("CompoundKey1.CheckTime", dat1, BinaryOperatorType.GreaterOrEqual), new BinaryOperator("CompoundKey1.CheckTime", dat2, BinaryOperatorType.LessOrEqual));
            SortingCollection sortCollection = new SortingCollection();

            sortCollection.Add(new SortProperty("BranchLedgerId", SortingDirection.Ascending));
            XPCollection ledgerDetailList = new XPCollection(session, typeof(BranchLedger), GroupOperator.Combine(GroupOperatorType.And, filter2, filter3, filter4));
            return ledgerDetailList;

        }


        public static void UpdateBranchLedgerBalance(int branchId, int accountId, int hostBranchId, Session session = null)// BranchLedger baseBranchLedgerEntry, decimal? beginningBalance = null, bool IsDownwards = true)
        {
            if (session == null)
                session = new Session();

            BranchLedger lastEntry = new BranchLedger();
            lastEntry.AccountId = accountId;
            //get reszt of the ledger entries
            //ICollection BranchLedgerList = baseBranchLedgerEntry.GetByBranchIdAndStartingLedgerId(baseBranchLedgerEntry.BranchId, baseBranchLedgerEntry.BranchLedgerId);
            XPCollection ledgerList = null;
            ledgerList = BranchLedger.GetByBranchIdAndAccountIdAndHostBranchId(branchId: branchId, accountId: accountId, hostBranchId: (int)hostBranchId);
            ledgerList.Sorting = new SortingCollection(new SortProperty("BranchLedgerId", SortingDirection.Ascending));
            if (ledgerList.Count > 0)
            {
                var account = ChartOfAccount.GetByAccountId(accountId);
                foreach (BranchLedger ledgerEntry in ledgerList)
                {
                    ledgerEntry.PreviousBalance = lastEntry.CurrentBalance;
                    if (account.AccountFamilyName == "ASSET")
                        ledgerEntry.CurrentBalance = ledgerEntry.PreviousBalance + ledgerEntry.Debit - ledgerEntry.Credit;

                    if (account.AccountFamilyName == "EXPENSE")
                        ledgerEntry.CurrentBalance = ledgerEntry.PreviousBalance + ledgerEntry.Debit - ledgerEntry.Credit;

                    if (account.AccountFamilyName == "REVENUE")
                        ledgerEntry.CurrentBalance = ledgerEntry.PreviousBalance - ledgerEntry.Debit + ledgerEntry.Credit;

                    if (account.AccountFamilyName == "LIABILITY")
                        ledgerEntry.CurrentBalance = ledgerEntry.PreviousBalance - ledgerEntry.Debit + ledgerEntry.Credit;

                    ledgerEntry.LastBranchLedgerId = lastEntry.BranchLedgerId;
                    ledgerEntry.Save();
                    ledgerEntry.Reload();
                    lastEntry = ledgerEntry;
                }

                if (lastEntry.AccountId > 0)
                {
                    BranchSubsidiaryAccount subAccountSettings = BranchSubsidiaryAccount.GetByBranchIdAndAccountId((int)lastEntry.BranchId, (int)lastEntry.AccountId);
                    if (subAccountSettings != null)
                    {
                        subAccountSettings.BranchLedgerId = lastEntry.BranchLedgerId;
                        subAccountSettings.Save();
                        subAccountSettings.Reload();
                    }

                    subAccountSettings = null;
                }
                else
                {
                    Branch entity = Branch.GetByBranchId(lastEntry.BranchId);
                    entity.LastBranchLedgerId = lastEntry.BranchLedgerId;
                    entity.Save();
                    entity.Reload();
                    entity = null;
                }
            }

            lastEntry = null;

        }




    }

    //public partial class BranchSubsidiaryAccount
    //{
    //    public BranchSubsidiaryAccount Load(Int32 BranchSubsidiaryAccountId)
    //    {
    //        return this.Session.GetObjectByKey(this.ClassInfo, BranchSubsidiaryAccountId) as BranchSubsidiaryAccount;

    //    }

    //    public static BranchSubsidiaryAccount GetBranchSubsidiaryAccountByBranchIdAndAccountId(Int32 BranchId, Int32 accountId,Session session=null)
    //    {
    //        if (accountId > 0)
    //        {
    //            if (session == null)
    //                 { if (XpoDefault.Session == null) session = new Session(); else session=XpoDefault.Session;}

    //            BranchSubsidiaryAccount BranchSubsidiaryAccount = null;
    //            XPCollection BranchSubsidiaryAccounts = new XPCollection(new Session(), typeof(BranchSubsidiaryAccount), CriteriaOperator.Parse("BranchId=" + BranchId + " AND AccountId=" + accountId));
    //            foreach (BranchSubsidiaryAccount item in BranchSubsidiaryAccounts)
    //                BranchSubsidiaryAccount = item;
    //            if (BranchSubsidiaryAccount == null)
    //            {
    //                BranchSubsidiaryAccount = new XPO.BranchSubsidiaryAccount(session);
    //                BranchSubsidiaryAccount.BranchId = BranchId;
    //                BranchSubsidiaryAccount.AccountId = accountId;
    //                BranchSubsidiaryAccount.BranchLedgerId = 0;
    //                BranchSubsidiaryAccount.Save();

    //            }
    //            return BranchSubsidiaryAccount;
    //        }
    //        else
    //            return null;
    //    }


    //    public static BranchSubsidiaryAccount GetBranchSubsidiaryAccountByBranchIdAndAccountId(Branch Branch, Int32 accountId,Session session=null)
    //    {
    //        if (accountId > 0)
    //        {
    //            if (session == null)
    //                 { if (XpoDefault.Session == null) session = new Session(); else session=XpoDefault.Session;}

    //            BranchSubsidiaryAccount BranchSubsidiaryAccount = null;
    //            XPCollection BranchSubsidiaryAccounts = new XPCollection(new Session(), typeof(BranchSubsidiaryAccount), CriteriaOperator.Parse("BranchId=" + Branch.BranchId + " AND AccountId=" + accountId));
    //            foreach (BranchSubsidiaryAccount item in BranchSubsidiaryAccounts)
    //                BranchSubsidiaryAccount = item;
    //            if (BranchSubsidiaryAccount == null)
    //            {
    //                BranchSubsidiaryAccount = new XPO.BranchSubsidiaryAccount(session);
    //                BranchSubsidiaryAccount.BranchId = Branch.BranchId;
    //                BranchSubsidiaryAccount.AccountId = accountId;
    //                BranchSubsidiaryAccount.BranchLedgerId = Convert.ToInt32(Branch.LastBranchLedgerId);
    //                BranchSubsidiaryAccount.Save();

    //            }
    //            return BranchSubsidiaryAccount;
    //        }
    //        else
    //            return null;
    //    }

    //    public static int CountBranchSubsidiaryAccountByBranchId(Int32 BranchId, int accountId, Session session = null)
    //    {
    //        if (session == null)
    //             { if (XpoDefault.Session == null) session = new Session(); else session=XpoDefault.Session;}

    //        BranchSubsidiaryAccount BranchSubsidiaryAccount = null;
    //        XPCollection BranchSubsidiaryAccounts = new XPCollection(new Session(), typeof(BranchSubsidiaryAccount), CriteriaOperator.Parse("BranchId=" + BranchId));
    //        foreach (BranchSubsidiaryAccount item in BranchSubsidiaryAccounts)
    //            BranchSubsidiaryAccount = item;
    //        if (BranchSubsidiaryAccount == null)
    //        {
    //            BranchSubsidiaryAccount = new XPO.BranchSubsidiaryAccount(session);
    //            BranchSubsidiaryAccount.BranchId = BranchId;
    //            BranchSubsidiaryAccount.BranchLedgerId = 0;
    //            BranchSubsidiaryAccount.AccountId = accountId;
    //            BranchSubsidiaryAccount.Save();
    //            return 1;
    //        }
    //        return BranchSubsidiaryAccounts.Count;
    //    }

    //}
}
