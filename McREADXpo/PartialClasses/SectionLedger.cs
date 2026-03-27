using System;
using System.Collections;
using System.Linq;
using System.Text;
using DevExpress.Xpo;
using DevExpress.Data.Filtering;
using DevExpress.Xpo.DB;

namespace Enterprise.Types.GeneratedTypes.XPO
{
    public partial class SectionLedger
    {
        public SectionLedger Load(Int32 SectionLedgerId)
        {
            return this.Session.GetObjectByKey(this.ClassInfo, SectionLedgerId) as SectionLedger;

        }
        public static SectionLedger GetBySectionLedgerId(Int32 SectionLedgerId, Session session = null)
        {
            if (session == null)
            { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }
            return session.GetObjectByKey(typeof(SectionLedger), SectionLedgerId) as SectionLedger;
        }

        public static SectionLedger GetByDocumentId(Int32 documentId, Session session = null)
        {
            if (session == null)
            { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }

            string criteria = "DocumentId=" + documentId.ToString();
            XPCollection SectionLedgerList = new XPCollection(session, typeof(SectionLedger), CriteriaOperator.Parse(criteria));
            if (SectionLedgerList.Count == 1)
                return SectionLedgerList[0] as SectionLedger;
            else
                return null;
        }

        public static SectionLedger GetBySectionIdAndDocumentId(Int32 customerId, Int32 documentId, Session session = null)
        {
            if (session == null)
            { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }

            var op1 = new BinaryOperator("SectionId", customerId, BinaryOperatorType.Equal);
            var op2 = new BinaryOperator("DocumentId", documentId, BinaryOperatorType.Equal);
            XPCollection SectionLedgerList = new XPCollection(session, typeof(SectionLedger), GroupOperator.Combine(GroupOperatorType.And, op1, op2));
            if (SectionLedgerList.Count == 1)
                return SectionLedgerList[0] as SectionLedger;
            else
                return null;
        }
        public static SectionLedger GetByVoucherDetailId(Int32 voucherDetailId, Session session = null)
        {
            if (session == null)
            { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }

            var op = new BinaryOperator("VoucherDetailId", Convert.ToInt32(voucherDetailId), BinaryOperatorType.Equal);
            XPCollection SectionLedgerList = new XPCollection(session, typeof(SectionLedger), op);
            if (SectionLedgerList.Count == 1)
                return SectionLedgerList[0] as SectionLedger;
            else
                return null;
        }


        public static SectionLedger GetSectionLedgerByLastSectionLedgerId(Int32 lastSectionLedgerId, Session session = null)
        {
            if (session == null)
            { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }

            SectionLedger SectionLedger = null;
            XPCollection SectionLedgers = new XPCollection(new Session(), typeof(SectionLedger), CriteriaOperator.Parse("LastSectionLedgerId=" + lastSectionLedgerId));
            foreach (SectionLedger item in SectionLedgers)
                SectionLedger = item;
            return SectionLedger;
        }

        public ICollection GetBySectionIdAndStartingLedgerId(Int32 SectionId, Int32 startingSectionLedgerId)
        {
            string criteria = "SectionId=" + SectionId.ToString() + " AND SectionLedgerId > " + startingSectionLedgerId.ToString();
            string selectQry = "Select * from SectionLedger where " + criteria + " Order By SectionLedgerId";
            ICollection LedgerList = this.Session.GetObjectsByKeyFromQuery(this.ClassInfo, true, selectQry);
            // XPCollection AccountsReceivableTradeLedgerList = new XPCollection(new Session(), typeof(AccountsReceivableTradeLedger), CriteriaOperator.Parse(criteria));
            //AccountsReceivableTradeLedgerList.Sorting.Add(new SortProperty("AccountsReceivableTradeLedgerId", DevExpress.Xpo.DB.SortingDirection.Ascending));

            return LedgerList;
        }
        public XPCollection GetBySectionId(Int32 SectionId)
        {
            string criteria = "SectionId=" + SectionId.ToString(); // + " AND SectionLedgerId > " + startingSectionLedgerId.ToString();
                                                                     // string selectQry = "Select * from SectionLedger where " + criteria + " Order By SectionLedgerId";

            XPCollection LedgerList = new XPCollection(this.Session, this.ClassInfo, CriteriaOperator.Parse(criteria));
            return LedgerList;
        }

        public static void UpdateSectionLedgerBalance(SectionLedger baseSectionLedgerEntry, Session session, decimal? beginningBalance = null, bool IsDownwards = true)
        {
            if (beginningBalance != null)
            {
                baseSectionLedgerEntry.PreviousBalance = Convert.ToDecimal(beginningBalance);
                baseSectionLedgerEntry.CurrentBalance = baseSectionLedgerEntry.PreviousBalance + baseSectionLedgerEntry.Debit - baseSectionLedgerEntry.Credit;
                //baseSectionLedgerEntry.LastSectionLedgerId = baselastEntry.SectionLedgerId;
                baseSectionLedgerEntry.Save();
            }

            SectionLedger lastEntry = baseSectionLedgerEntry;
            //get reszt of the ledger entries
            ICollection customerLedgerList = baseSectionLedgerEntry.GetBySectionIdAndStartingLedgerId(baseSectionLedgerEntry.SectionId, baseSectionLedgerEntry.SectionLedgerId);

            if (customerLedgerList.Count > 0)
            {
                foreach (SectionLedger custLedger in customerLedgerList)
                {
                    custLedger.PreviousBalance = lastEntry.CurrentBalance;
                    custLedger.CurrentBalance = custLedger.PreviousBalance + custLedger.Debit - custLedger.Credit;
                    custLedger.LastSectionLedgerId = lastEntry.SectionLedgerId;
                    custLedger.Save();
                    lastEntry = custLedger;
                }

                SectionSubsidiaryAccount SectionSubAccount = SectionSubsidiaryAccount.GetBySectionIdAndAccountId(lastEntry.SectionId,(int) lastEntry.AccountId, session: session);
                if (SectionSubAccount != null)
                {
                    SectionSubAccount.SectionLedgerId = lastEntry.SectionLedgerId;
                    SectionSubAccount.Save();
                }

                SectionSubAccount = null;
            }

            lastEntry = null;
            baseSectionLedgerEntry = null;
        }


        public static void UpdateSectionLedgerBalance(SectionLedger baseSectionLedgerEntry, decimal? beginningBalance = null, bool IsDownwards = true)
        {
            if (beginningBalance != null)
            {
                baseSectionLedgerEntry.PreviousBalance = Convert.ToDecimal(beginningBalance);
                baseSectionLedgerEntry.CurrentBalance = baseSectionLedgerEntry.PreviousBalance - baseSectionLedgerEntry.Debit + baseSectionLedgerEntry.Credit;
                //baseSectionLedgerEntry.LastSectionLedgerId = baselastEntry.SectionLedgerId;
                baseSectionLedgerEntry.Save();
                baseSectionLedgerEntry.Reload();

            }
            SectionLedger lastEntry = baseSectionLedgerEntry;
            //get reszt of the ledger entries
            //ICollection SectionLedgerList = baseSectionLedgerEntry.GetBySectionIdAndStartingLedgerId(baseSectionLedgerEntry.SectionId, baseSectionLedgerEntry.SectionLedgerId);
            XPCollection ledgerList = SectionLedger.GetByLedgerIdAndSectionIdAndAccountIdAndHostBranchId(ledgerId: baseSectionLedgerEntry.SectionLedgerId, customerId: baseSectionLedgerEntry.SectionId, accountId:(int) baseSectionLedgerEntry.AccountId, hostBranchId: (int)baseSectionLedgerEntry.HostBranchId);
            if (ledgerList.Count > 0)
            {
                var account = ChartOfAccount.GetByAccountId(Convert.ToInt32(baseSectionLedgerEntry.AccountId));
                foreach (SectionLedger ledgerEntry in ledgerList)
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

                    ledgerEntry.LastSectionLedgerId = lastEntry.SectionLedgerId;
                    ledgerEntry.Save();
                    ledgerEntry.Reload();
                    lastEntry = ledgerEntry;
                }

                if (lastEntry.AccountId > 0)
                {
                    SectionSubsidiaryAccount subAccountSettings = SectionSubsidiaryAccount.GetBySectionIdAndAccountId((int)lastEntry.SectionId, (int)lastEntry.AccountId);
                    if (subAccountSettings != null)
                    {
                        subAccountSettings.SectionLedgerId = lastEntry.SectionLedgerId;
                        subAccountSettings.Save();
                        subAccountSettings.Reload();
                    }

                    subAccountSettings = null;
                }
                else
                {
                    Section entity = Section.GetBySectionId(lastEntry.SectionId);
                    entity.LastSectionLedgerId = Convert.ToInt32(lastEntry.SectionLedgerId);
                    entity.Save();
                    entity.Reload();
                    entity = null;
                }
            }

            lastEntry = null;
            baseSectionLedgerEntry = null;
        }


        public static XPCollection GetByLedgerIdAndSectionIdAndAccountIdAndHostBranchId(Int32 ledgerId, int customerId, int accountId, int hostBranchId, Session session = null)
        {
            if (session == null)
                session = new Session();

            CriteriaOperator filter1 = new BinaryOperator("SectionLedgerId", ledgerId, BinaryOperatorType.Greater);
            CriteriaOperator filter2 = new BinaryOperator("SectionId", customerId, BinaryOperatorType.Equal);
            CriteriaOperator filter3 = new BinaryOperator("AccountId", accountId, BinaryOperatorType.Equal);
            CriteriaOperator filter4 = new BinaryOperator("HostBranchId", hostBranchId, BinaryOperatorType.Equal);
            //, new BinaryOperator("CompoundKey1.CheckTime", dat1, BinaryOperatorType.GreaterOrEqual), new BinaryOperator("CompoundKey1.CheckTime", dat2, BinaryOperatorType.LessOrEqual));
            SortingCollection sortCollection = new SortingCollection();

            sortCollection.Add(new SortProperty("SectionLedgerId", SortingDirection.Ascending));
            XPCollection ledgerDetailList = new XPCollection(session, typeof(SectionLedger), GroupOperator.Combine(GroupOperatorType.And, filter1, filter2, filter3, filter4));
            return ledgerDetailList;

        }


        public static XPCollection GetBySectionIdAndAccountIdAndHostBranchId(int customerId, int accountId, int hostBranchId, Session session = null)
        {
            if (session == null)
                session = new Session();

            //CriteriaOperator filter1 = new BinaryOperator("SectionLedgerId", ledgerId, BinaryOperatorType.Greater);
            CriteriaOperator filter2 = new BinaryOperator("SectionId", customerId, BinaryOperatorType.Equal);
            CriteriaOperator filter3 = new BinaryOperator("AccountId", accountId, BinaryOperatorType.Equal);
            CriteriaOperator filter4 = new BinaryOperator("HostBranchId", hostBranchId, BinaryOperatorType.Equal);
            //, new BinaryOperator("CompoundKey1.CheckTime", dat1, BinaryOperatorType.GreaterOrEqual), new BinaryOperator("CompoundKey1.CheckTime", dat2, BinaryOperatorType.LessOrEqual));
            SortingCollection sortCollection = new SortingCollection();

            sortCollection.Add(new SortProperty("SectionLedgerId", SortingDirection.Ascending));
            XPCollection ledgerDetailList = new XPCollection(session, typeof(SectionLedger), GroupOperator.Combine(GroupOperatorType.And, filter2, filter3, filter4));
            return ledgerDetailList;

        }


        public static void UpdateSectionLedgerBalance(int customerId, int accountId, int hostBranchId, Session session = null)// SectionLedger baseSectionLedgerEntry, decimal? beginningBalance = null, bool IsDownwards = true)
        {
            if (session == null)
                session = new Session();

            SectionLedger lastEntry = new SectionLedger();
            lastEntry.AccountId = accountId;
            //get reszt of the ledger entries
            //ICollection SectionLedgerList = baseSectionLedgerEntry.GetBySectionIdAndStartingLedgerId(baseSectionLedgerEntry.SectionId, baseSectionLedgerEntry.SectionLedgerId);
            XPCollection ledgerList = SectionLedger.GetBySectionIdAndAccountIdAndHostBranchId(customerId: customerId, accountId: accountId, hostBranchId: (int)hostBranchId);
            if (ledgerList.Count > 0)
            {
                var account = ChartOfAccount.GetByAccountId(accountId);
                foreach (SectionLedger ledgerEntry in ledgerList)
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

                    ledgerEntry.LastSectionLedgerId = lastEntry.SectionLedgerId;
                    ledgerEntry.Save();
                    ledgerEntry.Reload();
                    lastEntry = ledgerEntry;
                }

                if (lastEntry.AccountId > 0)
                {
                    SectionSubsidiaryAccount subAccountSettings = SectionSubsidiaryAccount.GetBySectionIdAndAccountId((int)lastEntry.SectionId, (int)lastEntry.AccountId);
                    if (subAccountSettings != null)
                    {
                        subAccountSettings.SectionLedgerId = lastEntry.SectionLedgerId;
                        subAccountSettings.Save();
                        subAccountSettings.Reload();
                    }

                    subAccountSettings = null;
                }
                else
                {
                    Section entity = Section.GetBySectionId(lastEntry.SectionId);
                    entity.LastSectionLedgerId = lastEntry.SectionLedgerId;
                    entity.Save();
                    entity.Reload();
                    entity = null;
                }
            }

            lastEntry = null;
           
        }





    }


    public partial class SectionSubsidiaryAccount
    {
        public SectionSubsidiaryAccount Load(Int32 SectionSubsidiaryAccountId)
        {
            return this.Session.GetObjectByKey(this.ClassInfo, SectionSubsidiaryAccountId) as SectionSubsidiaryAccount;

        }

        public static SectionSubsidiaryAccount GetSectionSubsidiaryAccountBySectionIdAndAccountId(Section customer, Int32 accountId, Session session = null)
        {
            if (session == null)
                 { if (XpoDefault.Session == null) session = new Session(); else session=XpoDefault.Session;}

            SectionSubsidiaryAccount SectionSubsidiaryAccount = null;
            XPCollection SectionSubsidiaryAccounts = new XPCollection(new Session(), typeof(SectionSubsidiaryAccount), CriteriaOperator.Parse("SectionId=" + customer.SectionId + " AND AccountId=" + accountId));
            foreach (SectionSubsidiaryAccount item in SectionSubsidiaryAccounts)
                SectionSubsidiaryAccount = item;
            if (SectionSubsidiaryAccount == null)
            {
                SectionSubsidiaryAccount = new XPO.SectionSubsidiaryAccount(session);
                SectionSubsidiaryAccount.SectionId = customer.SectionId;
                SectionSubsidiaryAccount.AccountId = accountId;
                SectionSubsidiaryAccount.SectionLedgerId = Convert.ToInt32(customer.LastSectionLedgerId);
                SectionSubsidiaryAccount.Save();
            }
            return SectionSubsidiaryAccount;
        }


        public static SectionSubsidiaryAccount GetBySectionIdAndAccountId(int customerId, Int32 accountId, Session session = null)
        {
            if (session == null)
                 { if (XpoDefault.Session == null) session = new Session(); else session=XpoDefault.Session;}

            SectionSubsidiaryAccount SectionSubsidiaryAccount = null;
            XPCollection SectionSubsidiaryAccounts = new XPCollection(new Session(), typeof(SectionSubsidiaryAccount), CriteriaOperator.Parse("SectionId=" + customerId + " AND AccountId=" + accountId));
            foreach (SectionSubsidiaryAccount item in SectionSubsidiaryAccounts)
                SectionSubsidiaryAccount = item;
            if (SectionSubsidiaryAccount == null)
            {
                SectionSubsidiaryAccount = new XPO.SectionSubsidiaryAccount(session);
                SectionSubsidiaryAccount.SectionId = customerId;
                SectionSubsidiaryAccount.AccountId = accountId;
                SectionSubsidiaryAccount.SectionLedgerId = 0;
                SectionSubsidiaryAccount.Save();
            }
            return SectionSubsidiaryAccount;
        }

        public static int  CountSectionSubsidiaryAccountBySectionId(Int32 SectionId, int accountId, Session session = null)
        {
            if (session == null)
                 { if (XpoDefault.Session == null) session = new Session(); else session=XpoDefault.Session;}

            SectionSubsidiaryAccount SectionSubsidiaryAccount = null;
            XPCollection SectionSubsidiaryAccounts = new XPCollection(new Session(), typeof(SectionSubsidiaryAccount), CriteriaOperator.Parse("SectionId=" + SectionId));
            foreach (SectionSubsidiaryAccount item in SectionSubsidiaryAccounts)
                SectionSubsidiaryAccount = item;
            if (SectionSubsidiaryAccount == null)
            {
                SectionSubsidiaryAccount = new XPO.SectionSubsidiaryAccount(session);
                SectionSubsidiaryAccount.SectionId = SectionId;
                SectionSubsidiaryAccount.SectionLedgerId = 0;
                SectionSubsidiaryAccount.AccountId = accountId;
                SectionSubsidiaryAccount.Save();
                return 1;
            }
            return SectionSubsidiaryAccounts.Count;
        }

    }

}
