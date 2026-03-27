using System;
using System.Collections;
using System.Linq;
using System.Text;
using DevExpress.Xpo;
using DevExpress.Data.Filtering;
using DevExpress.Xpo.DB;

namespace Enterprise.Types.GeneratedTypes.XPO
{
    public partial class DepartmentLedger
    {
        public DepartmentLedger Load(Int32 DepartmentLedgerId)
        {
            return this.Session.GetObjectByKey(this.ClassInfo, DepartmentLedgerId) as DepartmentLedger;

        }
        public static DepartmentLedger GetByDepartmentLedgerId(Int32 DepartmentLedgerId, Session session = null)
        {
            if (session == null)
            { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }
            return session.GetObjectByKey(typeof(DepartmentLedger), DepartmentLedgerId) as DepartmentLedger;
        }

        public static DepartmentLedger GetByDocumentId(Int32 documentId, Session session = null)
        {
            if (session == null)
            { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }

            string criteria = "DocumentId=" + documentId.ToString();
            XPCollection DepartmentLedgerList = new XPCollection(session, typeof(DepartmentLedger), CriteriaOperator.Parse(criteria));
            if (DepartmentLedgerList.Count == 1)
                return DepartmentLedgerList[0] as DepartmentLedger;
            else
                return null;
        }

        public static DepartmentLedger GetByDepartmentIdAndDocumentId(Int32 customerId, Int32 documentId, Session session = null)
        {
            if (session == null)
            { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }

            var op1 = new BinaryOperator("DepartmentId", customerId, BinaryOperatorType.Equal);
            var op2 = new BinaryOperator("DocumentId", documentId, BinaryOperatorType.Equal);
            XPCollection DepartmentLedgerList = new XPCollection(session, typeof(DepartmentLedger), GroupOperator.Combine(GroupOperatorType.And, op1, op2));
            if (DepartmentLedgerList.Count == 1)
                return DepartmentLedgerList[0] as DepartmentLedger;
            else
                return null;
        }
        public static DepartmentLedger GetByVoucherDetailId(Int32 voucherDetailId, Session session = null)
        {
            if (session == null)
            { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }

            var op = new BinaryOperator("VoucherDetailId", Convert.ToInt32(voucherDetailId), BinaryOperatorType.Equal);
            XPCollection DepartmentLedgerList = new XPCollection(session, typeof(DepartmentLedger), op);
            if (DepartmentLedgerList.Count == 1)
                return DepartmentLedgerList[0] as DepartmentLedger;
            else
                return null;
        }


        public static DepartmentLedger GetDepartmentLedgerByLastDepartmentLedgerId(Int32 lastDepartmentLedgerId, Session session = null)
        {
            if (session == null)
            { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }

            DepartmentLedger DepartmentLedger = null;
            XPCollection DepartmentLedgers = new XPCollection(new Session(), typeof(DepartmentLedger), CriteriaOperator.Parse("LastDepartmentLedgerId=" + lastDepartmentLedgerId));
            foreach (DepartmentLedger item in DepartmentLedgers)
                DepartmentLedger = item;
            return DepartmentLedger;
        }

        public ICollection GetByDepartmentIdAndStartingLedgerId(Int32 DepartmentId, Int32 startingDepartmentLedgerId)
        {
            string criteria = "DepartmentId=" + DepartmentId.ToString() + " AND DepartmentLedgerId > " + startingDepartmentLedgerId.ToString();
            string selectQry = "Select * from DepartmentLedger where " + criteria + " Order By DepartmentLedgerId";
            ICollection LedgerList = this.Session.GetObjectsByKeyFromQuery(this.ClassInfo, true, selectQry);
            // XPCollection AccountsReceivableTradeLedgerList = new XPCollection(new Session(), typeof(AccountsReceivableTradeLedger), CriteriaOperator.Parse(criteria));
            //AccountsReceivableTradeLedgerList.Sorting.Add(new SortProperty("AccountsReceivableTradeLedgerId", DevExpress.Xpo.DB.SortingDirection.Ascending));

            return LedgerList;
        }
        public XPCollection GetByDepartmentId(Int32 DepartmentId)
        {
            string criteria = "DepartmentId=" + DepartmentId.ToString(); // + " AND DepartmentLedgerId > " + startingDepartmentLedgerId.ToString();
                                                                     // string selectQry = "Select * from DepartmentLedger where " + criteria + " Order By DepartmentLedgerId";

            XPCollection LedgerList = new XPCollection(this.Session, this.ClassInfo, CriteriaOperator.Parse(criteria));
            return LedgerList;
        }

        public static void UpdateDepartmentLedgerBalance(DepartmentLedger baseDepartmentLedgerEntry, Session session, decimal? beginningBalance = null, bool IsDownwards = true)
        {
            if (beginningBalance != null)
            {
                baseDepartmentLedgerEntry.PreviousBalance = Convert.ToDecimal(beginningBalance);
                baseDepartmentLedgerEntry.CurrentBalance = baseDepartmentLedgerEntry.PreviousBalance + baseDepartmentLedgerEntry.Debit - baseDepartmentLedgerEntry.Credit;
                //baseDepartmentLedgerEntry.LastDepartmentLedgerId = baselastEntry.DepartmentLedgerId;
                baseDepartmentLedgerEntry.Save();
            }

            DepartmentLedger lastEntry = baseDepartmentLedgerEntry;
            //get reszt of the ledger entries
            ICollection customerLedgerList = baseDepartmentLedgerEntry.GetByDepartmentIdAndStartingLedgerId(baseDepartmentLedgerEntry.DepartmentId, baseDepartmentLedgerEntry.DepartmentLedgerId);

            if (customerLedgerList.Count > 0)
            {
                foreach (DepartmentLedger custLedger in customerLedgerList)
                {
                    custLedger.PreviousBalance = lastEntry.CurrentBalance;
                    custLedger.CurrentBalance = custLedger.PreviousBalance + custLedger.Debit - custLedger.Credit;
                    custLedger.LastDepartmentLedgerId = lastEntry.DepartmentLedgerId;
                    custLedger.Save();
                    lastEntry = custLedger;
                }

                DepartmentSubsidiaryAccount DepartmentSubAccount = DepartmentSubsidiaryAccount.GetByDepartmentIdAndAccountId(lastEntry.DepartmentId,(int) lastEntry.AccountId, session: session);
                if (DepartmentSubAccount != null)
                {
                    DepartmentSubAccount.DepartmentLedgerId = lastEntry.DepartmentLedgerId;
                    DepartmentSubAccount.Save();
                }

                DepartmentSubAccount = null;
            }

            lastEntry = null;
            baseDepartmentLedgerEntry = null;
        }


        public static void UpdateDepartmentLedgerBalance(DepartmentLedger baseDepartmentLedgerEntry, decimal? beginningBalance = null, bool IsDownwards = true)
        {
            if (beginningBalance != null)
            {
                baseDepartmentLedgerEntry.PreviousBalance = Convert.ToDecimal(beginningBalance);
                baseDepartmentLedgerEntry.CurrentBalance = baseDepartmentLedgerEntry.PreviousBalance - baseDepartmentLedgerEntry.Debit + baseDepartmentLedgerEntry.Credit;
                //baseDepartmentLedgerEntry.LastDepartmentLedgerId = baselastEntry.DepartmentLedgerId;
                baseDepartmentLedgerEntry.Save();
                baseDepartmentLedgerEntry.Reload();

            }
            DepartmentLedger lastEntry = baseDepartmentLedgerEntry;
            //get reszt of the ledger entries
            //ICollection DepartmentLedgerList = baseDepartmentLedgerEntry.GetByDepartmentIdAndStartingLedgerId(baseDepartmentLedgerEntry.DepartmentId, baseDepartmentLedgerEntry.DepartmentLedgerId);
            XPCollection ledgerList = DepartmentLedger.GetByLedgerIdAndDepartmentIdAndAccountIdAndHostBranchId(ledgerId: baseDepartmentLedgerEntry.DepartmentLedgerId, customerId: baseDepartmentLedgerEntry.DepartmentId, accountId: (int) baseDepartmentLedgerEntry.AccountId, hostBranchId: (int)baseDepartmentLedgerEntry.HostBranchId);
            if (ledgerList.Count > 0)
            {
                var account = ChartOfAccount.GetByAccountId(Convert.ToInt32(baseDepartmentLedgerEntry.AccountId));
                foreach (DepartmentLedger ledgerEntry in ledgerList)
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

                    ledgerEntry.LastDepartmentLedgerId = lastEntry.DepartmentLedgerId;
                    ledgerEntry.Save();
                    ledgerEntry.Reload();
                    lastEntry = ledgerEntry;
                }

                if (lastEntry.AccountId > 0)
                {
                    DepartmentSubsidiaryAccount subAccountSettings = DepartmentSubsidiaryAccount.GetByDepartmentIdAndAccountId((int)lastEntry.DepartmentId, (int)lastEntry.AccountId);
                    if (subAccountSettings != null)
                    {
                        subAccountSettings.DepartmentLedgerId = lastEntry.DepartmentLedgerId;
                        subAccountSettings.Save();
                        subAccountSettings.Reload();
                    }

                    subAccountSettings = null;
                }
                else
                {
                    Department entity = Department.GetByDepartmentId(lastEntry.DepartmentId);
                    entity.LastDepartmentLedgerId = lastEntry.DepartmentLedgerId;
                    entity.Save();
                    entity.Reload();
                    entity = null;
                }
            }

            lastEntry = null;
            baseDepartmentLedgerEntry = null;
        }


        public static XPCollection GetByLedgerIdAndDepartmentIdAndAccountIdAndHostBranchId(Int32 ledgerId, int customerId, int accountId, int hostBranchId, Session session = null)
        {
            if (session == null)
                session = new Session();

            CriteriaOperator filter1 = new BinaryOperator("DepartmentLedgerId", ledgerId, BinaryOperatorType.Greater);
            CriteriaOperator filter2 = new BinaryOperator("DepartmentId", customerId, BinaryOperatorType.Equal);
            CriteriaOperator filter3 = new BinaryOperator("AccountId", accountId, BinaryOperatorType.Equal);
            CriteriaOperator filter4 = new BinaryOperator("HostBranchId", hostBranchId, BinaryOperatorType.Equal);
            //, new BinaryOperator("CompoundKey1.CheckTime", dat1, BinaryOperatorType.GreaterOrEqual), new BinaryOperator("CompoundKey1.CheckTime", dat2, BinaryOperatorType.LessOrEqual));
            SortingCollection sortCollection = new SortingCollection();

            sortCollection.Add(new SortProperty("DepartmentLedgerId", SortingDirection.Ascending));
            XPCollection ledgerDetailList = new XPCollection(session, typeof(DepartmentLedger), GroupOperator.Combine(GroupOperatorType.And, filter1, filter2, filter3, filter4));
            return ledgerDetailList;

        }


        public static XPCollection GetByDepartmentIdAndAccountIdAndHostBranchId(int customerId, int accountId, int hostBranchId, Session session = null)
        {
            if (session == null)
                session = new Session();

            //CriteriaOperator filter1 = new BinaryOperator("DepartmentLedgerId", ledgerId, BinaryOperatorType.Greater);
            CriteriaOperator filter2 = new BinaryOperator("DepartmentId", customerId, BinaryOperatorType.Equal);
            CriteriaOperator filter3 = new BinaryOperator("AccountId", accountId, BinaryOperatorType.Equal);
            CriteriaOperator filter4 = new BinaryOperator("HostBranchId", hostBranchId, BinaryOperatorType.Equal);
            //, new BinaryOperator("CompoundKey1.CheckTime", dat1, BinaryOperatorType.GreaterOrEqual), new BinaryOperator("CompoundKey1.CheckTime", dat2, BinaryOperatorType.LessOrEqual));
            SortingCollection sortCollection = new SortingCollection();

            sortCollection.Add(new SortProperty("DepartmentLedgerId", SortingDirection.Ascending));
            XPCollection ledgerDetailList = new XPCollection(session, typeof(DepartmentLedger), GroupOperator.Combine(GroupOperatorType.And, filter2, filter3, filter4));
            return ledgerDetailList;

        }


        public static void UpdateDepartmentLedgerBalance(int customerId, int accountId, int hostBranchId, Session session = null)// DepartmentLedger baseDepartmentLedgerEntry, decimal? beginningBalance = null, bool IsDownwards = true)
        {
            if (session == null)
                session = new Session();

            DepartmentLedger lastEntry = new DepartmentLedger();
            lastEntry.AccountId = accountId;
            //get reszt of the ledger entries
            //ICollection DepartmentLedgerList = baseDepartmentLedgerEntry.GetByDepartmentIdAndStartingLedgerId(baseDepartmentLedgerEntry.DepartmentId, baseDepartmentLedgerEntry.DepartmentLedgerId);
            XPCollection ledgerList = DepartmentLedger.GetByDepartmentIdAndAccountIdAndHostBranchId(customerId: customerId, accountId: accountId, hostBranchId: (int)hostBranchId);
            if (ledgerList.Count > 0)
            {
                var account = ChartOfAccount.GetByAccountId(accountId);
                foreach (DepartmentLedger ledgerEntry in ledgerList)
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

                    ledgerEntry.LastDepartmentLedgerId = lastEntry.DepartmentLedgerId;
                    ledgerEntry.Save();
                    ledgerEntry.Reload();
                    lastEntry = ledgerEntry;
                }

                if (lastEntry.AccountId > 0)
                {
                    DepartmentSubsidiaryAccount subAccountSettings = DepartmentSubsidiaryAccount.GetByDepartmentIdAndAccountId((int)lastEntry.DepartmentId, (int)lastEntry.AccountId);
                    if (subAccountSettings != null)
                    {
                        subAccountSettings.DepartmentLedgerId = lastEntry.DepartmentLedgerId;
                        subAccountSettings.Save();
                        subAccountSettings.Reload();
                    }

                    subAccountSettings = null;
                }
                else
                {
                    Department entity = Department.GetByDepartmentId(lastEntry.DepartmentId);
                    entity.LastDepartmentLedgerId = lastEntry.DepartmentLedgerId;
                    entity.Save();
                    entity.Reload();
                    entity = null;
                }
            }

            lastEntry = null;
           
        }





    }


    public partial class DepartmentSubsidiaryAccount
    {
        public DepartmentSubsidiaryAccount Load(Int32 DepartmentSubsidiaryAccountId)
        {
            return this.Session.GetObjectByKey(this.ClassInfo, DepartmentSubsidiaryAccountId) as DepartmentSubsidiaryAccount;

        }

        public static DepartmentSubsidiaryAccount GetDepartmentSubsidiaryAccountByDepartmentIdAndAccountId(Department customer, Int32 accountId, Session session = null)
        {
            if (session == null)
                 { if (XpoDefault.Session == null) session = new Session(); else session=XpoDefault.Session;}

            DepartmentSubsidiaryAccount DepartmentSubsidiaryAccount = null;
            XPCollection DepartmentSubsidiaryAccounts = new XPCollection(new Session(), typeof(DepartmentSubsidiaryAccount), CriteriaOperator.Parse("DepartmentId=" + customer.DepartmentId + " AND AccountId=" + accountId));
            foreach (DepartmentSubsidiaryAccount item in DepartmentSubsidiaryAccounts)
                DepartmentSubsidiaryAccount = item;
            if (DepartmentSubsidiaryAccount == null)
            {
                DepartmentSubsidiaryAccount = new XPO.DepartmentSubsidiaryAccount(session);
                DepartmentSubsidiaryAccount.DepartmentId = customer.DepartmentId;
                DepartmentSubsidiaryAccount.AccountId = accountId;
                DepartmentSubsidiaryAccount.DepartmentLedgerId = Convert.ToInt32(customer.LastDepartmentLedgerId);
                DepartmentSubsidiaryAccount.Save();
            }
            return DepartmentSubsidiaryAccount;
        }


        public static DepartmentSubsidiaryAccount GetByDepartmentIdAndAccountId(int customerId, Int32 accountId, Session session = null)
        {
            if (session == null)
                 { if (XpoDefault.Session == null) session = new Session(); else session=XpoDefault.Session;}

            DepartmentSubsidiaryAccount DepartmentSubsidiaryAccount = null;
            XPCollection DepartmentSubsidiaryAccounts = new XPCollection(new Session(), typeof(DepartmentSubsidiaryAccount), CriteriaOperator.Parse("DepartmentId=" + customerId + " AND AccountId=" + accountId));
            foreach (DepartmentSubsidiaryAccount item in DepartmentSubsidiaryAccounts)
                DepartmentSubsidiaryAccount = item;
            if (DepartmentSubsidiaryAccount == null)
            {
                DepartmentSubsidiaryAccount = new XPO.DepartmentSubsidiaryAccount(session);
                DepartmentSubsidiaryAccount.DepartmentId = customerId;
                DepartmentSubsidiaryAccount.AccountId = accountId;
                DepartmentSubsidiaryAccount.DepartmentLedgerId = 0;
                DepartmentSubsidiaryAccount.Save();
            }
            return DepartmentSubsidiaryAccount;
        }

        public static int  CountDepartmentSubsidiaryAccountByDepartmentId(Int32 DepartmentId, int accountId, Session session = null)
        {
            if (session == null)
                 { if (XpoDefault.Session == null) session = new Session(); else session=XpoDefault.Session;}

            DepartmentSubsidiaryAccount DepartmentSubsidiaryAccount = null;
            XPCollection DepartmentSubsidiaryAccounts = new XPCollection(new Session(), typeof(DepartmentSubsidiaryAccount), CriteriaOperator.Parse("DepartmentId=" + DepartmentId));
            foreach (DepartmentSubsidiaryAccount item in DepartmentSubsidiaryAccounts)
                DepartmentSubsidiaryAccount = item;
            if (DepartmentSubsidiaryAccount == null)
            {
                DepartmentSubsidiaryAccount = new XPO.DepartmentSubsidiaryAccount(session);
                DepartmentSubsidiaryAccount.DepartmentId = DepartmentId;
                DepartmentSubsidiaryAccount.DepartmentLedgerId = 0;
                DepartmentSubsidiaryAccount.AccountId = accountId;
                DepartmentSubsidiaryAccount.Save();
                return 1;
            }
            return DepartmentSubsidiaryAccounts.Count;
        }

    }

}
