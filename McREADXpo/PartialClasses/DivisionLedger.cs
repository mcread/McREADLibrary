using System;
using System.Collections;
using System.Linq;
using System.Text;
using DevExpress.Xpo;
using DevExpress.Data.Filtering;
using DevExpress.Xpo.DB;

namespace Enterprise.Types.GeneratedTypes.XPO
{
    public partial class DivisionLedger
    {
        public DivisionLedger Load(Int32 DivisionLedgerId)
        {
            return this.Session.GetObjectByKey(this.ClassInfo, DivisionLedgerId) as DivisionLedger;

        }
        public static DivisionLedger GetByDivisionLedgerId(Int32 DivisionLedgerId, Session session = null)
        {
            if (session == null)
            { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }
            return session.GetObjectByKey(typeof(DivisionLedger), DivisionLedgerId) as DivisionLedger;
        }

        public static DivisionLedger GetByDocumentId(Int32 documentId, Session session = null)
        {
            if (session == null)
            { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }

            string criteria = "DocumentId=" + documentId.ToString();
            XPCollection DivisionLedgerList = new XPCollection(session, typeof(DivisionLedger), CriteriaOperator.Parse(criteria));
            if (DivisionLedgerList.Count == 1)
                return DivisionLedgerList[0] as DivisionLedger;
            else
                return null;
        }

        public static DivisionLedger GetByDivisionIdAndDocumentId(Int32 customerId, Int32 documentId, Session session = null)
        {
            if (session == null)
            { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }

            var op1 = new BinaryOperator("DivisionId", customerId, BinaryOperatorType.Equal);
            var op2 = new BinaryOperator("DocumentId", documentId, BinaryOperatorType.Equal);
            XPCollection DivisionLedgerList = new XPCollection(session, typeof(DivisionLedger), GroupOperator.Combine(GroupOperatorType.And, op1, op2));
            if (DivisionLedgerList.Count == 1)
                return DivisionLedgerList[0] as DivisionLedger;
            else
                return null;
        }
        public static DivisionLedger GetByVoucherDetailId(Int32 voucherDetailId, Session session = null)
        {
            if (session == null)
            { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }

            var op = new BinaryOperator("VoucherDetailId", Convert.ToInt32(voucherDetailId), BinaryOperatorType.Equal);
            XPCollection DivisionLedgerList = new XPCollection(session, typeof(DivisionLedger), op);
            if (DivisionLedgerList.Count == 1)
                return DivisionLedgerList[0] as DivisionLedger;
            else
                return null;
        }


        public static DivisionLedger GetDivisionLedgerByLastDivisionLedgerId(Int32 lastDivisionLedgerId, Session session = null)
        {
            if (session == null)
            { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }

            DivisionLedger DivisionLedger = null;
            XPCollection DivisionLedgers = new XPCollection(new Session(), typeof(DivisionLedger), CriteriaOperator.Parse("LastDivisionLedgerId=" + lastDivisionLedgerId));
            foreach (DivisionLedger item in DivisionLedgers)
                DivisionLedger = item;
            return DivisionLedger;
        }

        public ICollection GetByDivisionIdAndStartingLedgerId(Int32 DivisionId, Int32 startingDivisionLedgerId)
        {
            string criteria = "DivisionId=" + DivisionId.ToString() + " AND DivisionLedgerId > " + startingDivisionLedgerId.ToString();
            string selectQry = "Select * from DivisionLedger where " + criteria + " Order By DivisionLedgerId";
            ICollection LedgerList = this.Session.GetObjectsByKeyFromQuery(this.ClassInfo, true, selectQry);
            // XPCollection AccountsReceivableTradeLedgerList = new XPCollection(new Session(), typeof(AccountsReceivableTradeLedger), CriteriaOperator.Parse(criteria));
            //AccountsReceivableTradeLedgerList.Sorting.Add(new SortProperty("AccountsReceivableTradeLedgerId", DevExpress.Xpo.DB.SortingDirection.Ascending));

            return LedgerList;
        }
        public XPCollection GetByDivisionId(Int32 DivisionId)
        {
            string criteria = "DivisionId=" + DivisionId.ToString(); // + " AND DivisionLedgerId > " + startingDivisionLedgerId.ToString();
                                                                     // string selectQry = "Select * from DivisionLedger where " + criteria + " Order By DivisionLedgerId";

            XPCollection LedgerList = new XPCollection(this.Session, this.ClassInfo, CriteriaOperator.Parse(criteria));
            return LedgerList;
        }

        public static void UpdateDivisionLedgerBalance(DivisionLedger baseDivisionLedgerEntry, Session session, decimal? beginningBalance = null, bool IsDownwards = true)
        {
            if (beginningBalance != null)
            {
                baseDivisionLedgerEntry.PreviousBalance = Convert.ToDecimal(beginningBalance);
                baseDivisionLedgerEntry.CurrentBalance = baseDivisionLedgerEntry.PreviousBalance + baseDivisionLedgerEntry.Debit - baseDivisionLedgerEntry.Credit;
                //baseDivisionLedgerEntry.LastDivisionLedgerId = baselastEntry.DivisionLedgerId;
                baseDivisionLedgerEntry.Save();
            }

            DivisionLedger lastEntry = baseDivisionLedgerEntry;
            //get reszt of the ledger entries
            ICollection customerLedgerList = baseDivisionLedgerEntry.GetByDivisionIdAndStartingLedgerId(baseDivisionLedgerEntry.DivisionId, baseDivisionLedgerEntry.DivisionLedgerId);

            if (customerLedgerList.Count > 0)
            {
                foreach (DivisionLedger custLedger in customerLedgerList)
                {
                    custLedger.PreviousBalance = lastEntry.CurrentBalance;
                    custLedger.CurrentBalance = custLedger.PreviousBalance + custLedger.Debit - custLedger.Credit;
                    custLedger.LastDivisionLedgerId = lastEntry.DivisionLedgerId;
                    custLedger.Save();
                    lastEntry = custLedger;
                }

                DivisionSubsidiaryAccount DivisionSubAccount = DivisionSubsidiaryAccount.GetByDivisionIdAndAccountId(lastEntry.DivisionId,(int) lastEntry.AccountId, session: session);
                if (DivisionSubAccount != null)
                {
                    DivisionSubAccount.DivisionLedgerId = lastEntry.DivisionLedgerId;
                    DivisionSubAccount.Save();
                }

                DivisionSubAccount = null;
            }

            lastEntry = null;
            baseDivisionLedgerEntry = null;
        }


        public static void UpdateDivisionLedgerBalance(DivisionLedger baseDivisionLedgerEntry, decimal? beginningBalance = null, bool IsDownwards = true)
        {
            if (beginningBalance != null)
            {
                baseDivisionLedgerEntry.PreviousBalance = Convert.ToDecimal(beginningBalance);
                baseDivisionLedgerEntry.CurrentBalance = baseDivisionLedgerEntry.PreviousBalance - baseDivisionLedgerEntry.Debit + baseDivisionLedgerEntry.Credit;
                //baseDivisionLedgerEntry.LastDivisionLedgerId = baselastEntry.DivisionLedgerId;
                baseDivisionLedgerEntry.Save();
                baseDivisionLedgerEntry.Reload();

            }
            DivisionLedger lastEntry = baseDivisionLedgerEntry;
            //get reszt of the ledger entries
            //ICollection DivisionLedgerList = baseDivisionLedgerEntry.GetByDivisionIdAndStartingLedgerId(baseDivisionLedgerEntry.DivisionId, baseDivisionLedgerEntry.DivisionLedgerId);
            XPCollection ledgerList = DivisionLedger.GetByLedgerIdAndDivisionIdAndAccountIdAndHostBranchId(ledgerId: baseDivisionLedgerEntry.DivisionLedgerId, customerId:baseDivisionLedgerEntry.DivisionId, accountId:(int) baseDivisionLedgerEntry.AccountId, hostBranchId: (int)baseDivisionLedgerEntry.HostBranchId);
            if (ledgerList.Count > 0)
            {
                var account = ChartOfAccount.GetByAccountId(Convert.ToInt32(baseDivisionLedgerEntry.AccountId));
                foreach (DivisionLedger ledgerEntry in ledgerList)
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

                    ledgerEntry.LastDivisionLedgerId = lastEntry.DivisionLedgerId;
                    ledgerEntry.Save();
                    ledgerEntry.Reload();
                    lastEntry = ledgerEntry;
                }

                if (lastEntry.AccountId > 0)
                {
                    DivisionSubsidiaryAccount subAccountSettings = DivisionSubsidiaryAccount.GetByDivisionIdAndAccountId((int)lastEntry.DivisionId, (int)lastEntry.AccountId);
                    if (subAccountSettings != null)
                    {
                        subAccountSettings.DivisionLedgerId = lastEntry.DivisionLedgerId;
                        subAccountSettings.Save();
                        subAccountSettings.Reload();
                    }

                    subAccountSettings = null;
                }
                else
                {
                    Division entity = Division.GetByDivisionId(lastEntry.DivisionId);
                    entity.LastDivisionLedgerId = lastEntry.DivisionLedgerId;
                    entity.Save();
                    entity.Reload();
                    entity = null;
                }
            }

            lastEntry = null;
            baseDivisionLedgerEntry = null;
        }


        public static XPCollection GetByLedgerIdAndDivisionIdAndAccountIdAndHostBranchId(Int32 ledgerId, int customerId, int accountId, int hostBranchId, Session session = null)
        {
            if (session == null)
                session = new Session();

            CriteriaOperator filter1 = new BinaryOperator("DivisionLedgerId", ledgerId, BinaryOperatorType.Greater);
            CriteriaOperator filter2 = new BinaryOperator("DivisionId", customerId, BinaryOperatorType.Equal);
            CriteriaOperator filter3 = new BinaryOperator("AccountId", accountId, BinaryOperatorType.Equal);
            CriteriaOperator filter4 = new BinaryOperator("HostBranchId", hostBranchId, BinaryOperatorType.Equal);
            //, new BinaryOperator("CompoundKey1.CheckTime", dat1, BinaryOperatorType.GreaterOrEqual), new BinaryOperator("CompoundKey1.CheckTime", dat2, BinaryOperatorType.LessOrEqual));
            SortingCollection sortCollection = new SortingCollection();

            sortCollection.Add(new SortProperty("DivisionLedgerId", SortingDirection.Ascending));
            XPCollection ledgerDetailList = new XPCollection(session, typeof(DivisionLedger), GroupOperator.Combine(GroupOperatorType.And, filter1, filter2, filter3, filter4));
            return ledgerDetailList;

        }


        public static XPCollection GetByDivisionIdAndAccountIdAndHostBranchId(int customerId, int accountId, int hostBranchId, Session session = null)
        {
            if (session == null)
                session = new Session();

            //CriteriaOperator filter1 = new BinaryOperator("DivisionLedgerId", ledgerId, BinaryOperatorType.Greater);
            CriteriaOperator filter2 = new BinaryOperator("DivisionId", customerId, BinaryOperatorType.Equal);
            CriteriaOperator filter3 = new BinaryOperator("AccountId", accountId, BinaryOperatorType.Equal);
            CriteriaOperator filter4 = new BinaryOperator("HostBranchId", hostBranchId, BinaryOperatorType.Equal);
            //, new BinaryOperator("CompoundKey1.CheckTime", dat1, BinaryOperatorType.GreaterOrEqual), new BinaryOperator("CompoundKey1.CheckTime", dat2, BinaryOperatorType.LessOrEqual));
            SortingCollection sortCollection = new SortingCollection();

            sortCollection.Add(new SortProperty("DivisionLedgerId", SortingDirection.Ascending));
            XPCollection ledgerDetailList = new XPCollection(session, typeof(DivisionLedger), GroupOperator.Combine(GroupOperatorType.And, filter2, filter3, filter4));
            return ledgerDetailList;

        }


        public static void UpdateDivisionLedgerBalance(int customerId, int accountId, int hostBranchId, Session session = null)// DivisionLedger baseDivisionLedgerEntry, decimal? beginningBalance = null, bool IsDownwards = true)
        {
            if (session == null)
                session = new Session();

            DivisionLedger lastEntry = new DivisionLedger();
            lastEntry.AccountId = accountId;
            //get reszt of the ledger entries
            //ICollection DivisionLedgerList = baseDivisionLedgerEntry.GetByDivisionIdAndStartingLedgerId(baseDivisionLedgerEntry.DivisionId, baseDivisionLedgerEntry.DivisionLedgerId);
            XPCollection ledgerList = DivisionLedger.GetByDivisionIdAndAccountIdAndHostBranchId(customerId: customerId, accountId: accountId, hostBranchId: (int)hostBranchId);
            if (ledgerList.Count > 0)
            {
                var account = ChartOfAccount.GetByAccountId(accountId);
                foreach (DivisionLedger ledgerEntry in ledgerList)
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

                    ledgerEntry.LastDivisionLedgerId = lastEntry.DivisionLedgerId;
                    ledgerEntry.Save();
                    ledgerEntry.Reload();
                    lastEntry = ledgerEntry;
                }

                if (lastEntry.AccountId > 0)
                {
                    DivisionSubsidiaryAccount subAccountSettings = DivisionSubsidiaryAccount.GetByDivisionIdAndAccountId((int)lastEntry.DivisionId, (int)lastEntry.AccountId);
                    if (subAccountSettings != null)
                    {
                        subAccountSettings.DivisionLedgerId = lastEntry.DivisionLedgerId;
                        subAccountSettings.Save();
                        subAccountSettings.Reload();
                    }

                    subAccountSettings = null;
                }
                else
                {
                    Division entity = Division.GetByDivisionId(lastEntry.DivisionId);
                    entity.LastDivisionLedgerId = lastEntry.DivisionLedgerId;
                    entity.Save();
                    entity.Reload();
                    entity = null;
                }
            }

            lastEntry = null;
           
        }





    }


    public partial class DivisionSubsidiaryAccount
    {
        public DivisionSubsidiaryAccount Load(Int32 DivisionSubsidiaryAccountId)
        {
            return this.Session.GetObjectByKey(this.ClassInfo, DivisionSubsidiaryAccountId) as DivisionSubsidiaryAccount;

        }

        public static DivisionSubsidiaryAccount GetDivisionSubsidiaryAccountByDivisionIdAndAccountId(Division customer, Int32 accountId, Session session = null)
        {
            if (session == null)
                 { if (XpoDefault.Session == null) session = new Session(); else session=XpoDefault.Session;}

            DivisionSubsidiaryAccount DivisionSubsidiaryAccount = null;
            XPCollection DivisionSubsidiaryAccounts = new XPCollection(new Session(), typeof(DivisionSubsidiaryAccount), CriteriaOperator.Parse("DivisionId=" + customer.DivisionId + " AND AccountId=" + accountId));
            foreach (DivisionSubsidiaryAccount item in DivisionSubsidiaryAccounts)
                DivisionSubsidiaryAccount = item;
            if (DivisionSubsidiaryAccount == null)
            {
                DivisionSubsidiaryAccount = new XPO.DivisionSubsidiaryAccount(session);
                DivisionSubsidiaryAccount.DivisionId = customer.DivisionId;
                DivisionSubsidiaryAccount.AccountId = accountId;
                DivisionSubsidiaryAccount.DivisionLedgerId = Convert.ToInt32(customer.LastDivisionLedgerId);
                DivisionSubsidiaryAccount.Save();
            }
            return DivisionSubsidiaryAccount;
        }


        public static DivisionSubsidiaryAccount GetByDivisionIdAndAccountId(int customerId, Int32 accountId, Session session = null)
        {
            if (session == null)
                 { if (XpoDefault.Session == null) session = new Session(); else session=XpoDefault.Session;}

            DivisionSubsidiaryAccount DivisionSubsidiaryAccount = null;
            XPCollection DivisionSubsidiaryAccounts = new XPCollection(new Session(), typeof(DivisionSubsidiaryAccount), CriteriaOperator.Parse("DivisionId=" + customerId + " AND AccountId=" + accountId));
            foreach (DivisionSubsidiaryAccount item in DivisionSubsidiaryAccounts)
                DivisionSubsidiaryAccount = item;
            if (DivisionSubsidiaryAccount == null)
            {
                DivisionSubsidiaryAccount = new XPO.DivisionSubsidiaryAccount(session);
                DivisionSubsidiaryAccount.DivisionId = customerId;
                DivisionSubsidiaryAccount.AccountId = accountId;
                DivisionSubsidiaryAccount.DivisionLedgerId = 0;
                DivisionSubsidiaryAccount.Save();
            }
            return DivisionSubsidiaryAccount;
        }

        public static int  CountDivisionSubsidiaryAccountByDivisionId(Int32 DivisionId, int accountId, Session session = null)
        {
            if (session == null)
                 { if (XpoDefault.Session == null) session = new Session(); else session=XpoDefault.Session;}

            DivisionSubsidiaryAccount DivisionSubsidiaryAccount = null;
            XPCollection DivisionSubsidiaryAccounts = new XPCollection(new Session(), typeof(DivisionSubsidiaryAccount), CriteriaOperator.Parse("DivisionId=" + DivisionId));
            foreach (DivisionSubsidiaryAccount item in DivisionSubsidiaryAccounts)
                DivisionSubsidiaryAccount = item;
            if (DivisionSubsidiaryAccount == null)
            {
                DivisionSubsidiaryAccount = new XPO.DivisionSubsidiaryAccount(session);
                DivisionSubsidiaryAccount.DivisionId = DivisionId;
                DivisionSubsidiaryAccount.DivisionLedgerId = 0;
                DivisionSubsidiaryAccount.AccountId = accountId;
                DivisionSubsidiaryAccount.Save();
                return 1;
            }
            return DivisionSubsidiaryAccounts.Count;
        }

    }

}
