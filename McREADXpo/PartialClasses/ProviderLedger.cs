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
    public partial class ProviderLedger
    {
        public ProviderLedger Load(Int32 id)
        {
            return this.Session.GetObjectByKey(this.ClassInfo, id) as ProviderLedger;
        }


        public static ProviderLedger GetByDocumentId(Int32 documentId, Session session = null)
        {
            if (session == null)
            { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }

            string criteria = "DocumentId=" + documentId.ToString();
            XPCollection ProviderLedgerList = new XPCollection(session, typeof(ProviderLedger), CriteriaOperator.Parse(criteria));
            if (ProviderLedgerList.Count == 1)
                return ProviderLedgerList[0] as ProviderLedger;
            else
                return null;
        }


        public static ProviderLedger GetByProviderIdAndDocumentId(Int32 ProviderId, Int32 documentId, Session session = null)
        {
            if (session == null)
            { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }

            var op1 = new BinaryOperator("ProviderId", ProviderId, BinaryOperatorType.Equal);
            var op2 = new BinaryOperator("DocumentId", documentId, BinaryOperatorType.Equal);
            XPCollection ProviderLedgerList = new XPCollection(session, typeof(ProviderLedger), GroupOperator.Combine(GroupOperatorType.And, op1, op2));
            if (ProviderLedgerList.Count == 1)
                return ProviderLedgerList[0] as ProviderLedger;
            else
                return null;
        }


        public static ProviderLedger GetByVoucherDetailId(Int32 voucherDetailId, Session session = null)
        {
            if (session == null)
            { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }

            string criteria = "VoucherDetailId=" + voucherDetailId.ToString();
            XPCollection ProviderLedgerList = new XPCollection(session, typeof(ProviderLedger), CriteriaOperator.Parse(criteria));
            if (ProviderLedgerList.Count == 1)
                return ProviderLedgerList[0] as ProviderLedger;
            else
                return null;
        }

        //public static ProviderLedger GetByDocumentId(Int32 documentId, Session session = null)
        //{
        //    if (session == null)
        //         { if (XpoDefault.Session == null) session = new Session(); else session=XpoDefault.Session;}

        //    string criteria = "DocumentId=" + documentId.ToString();
        //    XPCollection ProviderLedgerList = new XPCollection(new Session(), typeof(ProviderLedger), CriteriaOperator.Parse(criteria));
        //    if (ProviderLedgerList.Count > 0)
        //        return ProviderLedgerList[0] as ProviderLedger;
        //    return null;
        //}

        public static ProviderLedger GetByProviderLedgerId(Int32 ProviderLedgerId, Session session = null)
        {
            if (session == null)
            { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }

            return session.GetObjectByKey(typeof(ProviderLedger), ProviderLedgerId, true) as ProviderLedger;

        }

        public static ProviderLedger GetProviderLedgerByProviderLedgerIdAndAccountId(Int32 ProviderLedgerId, Int32 accountId, Session session = null)
        {
            if (session == null)
            { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }

            ProviderLedger ProviderLedger = null;
            XPCollection ProviderLedgers = new XPCollection(new Session(), typeof(ProviderLedger), CriteriaOperator.Parse("ProviderLedgerId=" + ProviderLedgerId + " AND AccountId=" + accountId));
            foreach (ProviderLedger item in ProviderLedgers)
                ProviderLedger = item;
            return ProviderLedger;
        }

        public static ProviderLedger GetProviderLedgerByLastProviderLedgerId(Int32 lastProviderLedgerId, Session session = null)
        {
            if (session == null)
            { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }

            ProviderLedger ProviderLedger = null;
            XPCollection ProviderLedgers = new XPCollection(new Session(), typeof(ProviderLedger), CriteriaOperator.Parse("LastProviderLedgerId=" + lastProviderLedgerId));
            foreach (ProviderLedger item in ProviderLedgers)
                ProviderLedger = item;
            return ProviderLedger;
        }


        public ICollection GetByProviderIdAndStartingLedgerId(Int32 ProviderId, Int32 startingProviderLedgerId)
        {
            string criteria = "ProviderId=" + ProviderId.ToString() + " AND ProviderLedgerId > " + startingProviderLedgerId.ToString();
            string selectQry = "Select * from ProviderLedger where " + criteria + " Order By ProviderLedgerId";
            ICollection LedgerList = this.Session.GetObjectsByKeyFromQuery(this.ClassInfo, true, selectQry);
            // XPCollection AccountsReceivableTradeLedgerList = new XPCollection(new Session(), typeof(AccountsReceivableTradeLedger), CriteriaOperator.Parse(criteria));
            //AccountsReceivableTradeLedgerList.Sorting.Add(new SortProperty("AccountsReceivableTradeLedgerId", DevExpress.Xpo.DB.SortingDirection.Ascending));

            return LedgerList;
        }

        /*
        public static void UpdateProviderLedgerBalance(ProviderLedger baseProviderLedgerEntry, decimal? beginningBalance=null, bool IsDownwards = true)
        {
            if (beginningBalance!=null)
            {
                baseProviderLedgerEntry.PreviousBalance = Convert.ToDecimal(beginningBalance);
                baseProviderLedgerEntry.CurrentBalance = baseProviderLedgerEntry.PreviousBalance - baseProviderLedgerEntry.Debit + baseProviderLedgerEntry.Credit;
                //baseProviderLedgerEntry.LastProviderLedgerId = baselastEntry.ProviderLedgerId;
                baseProviderLedgerEntry.Save();
                baseProviderLedgerEntry.Reload();

            }
            ProviderLedger lastEntry = baseProviderLedgerEntry;
            //get reszt of the ledger entries
            ICollection ProviderLedgerList = baseProviderLedgerEntry.GetByProviderIdAndStartingLedgerId(baseProviderLedgerEntry.ProviderId, baseProviderLedgerEntry.ProviderLedgerId);

            if (ProviderLedgerList.Count > 0)
            {
                foreach (ProviderLedger providerLedger in ProviderLedgerList)
                {                    
                    providerLedger.PreviousBalance = lastEntry.CurrentBalance;
                    providerLedger.CurrentBalance = providerLedger.PreviousBalance - providerLedger.Debit + providerLedger.Credit;
                    providerLedger.LastProviderLedgerId = lastEntry.ProviderLedgerId;
                    providerLedger.Save();
                    providerLedger.Reload();
                    lastEntry = providerLedger;
                }

                if (lastEntry.AccountId > 0)
                {
                    ProviderSubsidiaryAccount ProviderSubAccount = ProviderSubsidiaryAccount.GetByProviderIdAndAccountId((int)lastEntry.ProviderId,(int) lastEntry.AccountId);
                    if (ProviderSubAccount != null)
                    {
                        ProviderSubAccount.ProviderLedgerId = lastEntry.ProviderLedgerId;
                        ProviderSubAccount.Save();
                        ProviderSubAccount.Reload();
                    }

                    ProviderSubAccount = null;
                }
                else
                {
                    Provider provider = Provider.GetByProviderId(lastEntry.ProviderId);
                    provider.LastProviderLedgerId = lastEntry.ProviderLedgerId;
                    provider.Save();
                    provider.Reload();
                    provider = null;
                }
            }

            lastEntry = null;
            baseProviderLedgerEntry = null;
        }
        */

        public static void UpdateProviderLedgerBalance(ProviderLedger baseProviderLedgerEntry, decimal? beginningBalance = null, bool IsDownwards = true)
        {
            if (beginningBalance != null)
            {
                baseProviderLedgerEntry.PreviousBalance = Convert.ToDecimal(beginningBalance);
                baseProviderLedgerEntry.CurrentBalance = baseProviderLedgerEntry.PreviousBalance - baseProviderLedgerEntry.Debit + baseProviderLedgerEntry.Credit;
                //baseProviderLedgerEntry.LastProviderLedgerId = baselastEntry.ProviderLedgerId;
                baseProviderLedgerEntry.Save();
                baseProviderLedgerEntry.Reload();

            }
            ProviderLedger lastEntry = baseProviderLedgerEntry;
            //get reszt of the ledger entries
            //ICollection ProviderLedgerList = baseProviderLedgerEntry.GetByProviderIdAndStartingLedgerId(baseProviderLedgerEntry.ProviderId, baseProviderLedgerEntry.ProviderLedgerId);
            XPCollection ledgerList = ProviderLedger.GetByLedgerIdAndProviderIdAndAccountIdAndHostProviderId(ledgerId: baseProviderLedgerEntry.ProviderLedgerId, providerId: baseProviderLedgerEntry.ProviderId, accountId: (int)baseProviderLedgerEntry.AccountId, hostBranchId: (int)baseProviderLedgerEntry.HostBranchId);
            if (ledgerList.Count > 0)
            {
                var account = ChartOfAccount.GetByAccountId((int)baseProviderLedgerEntry.AccountId);
                foreach (ProviderLedger ledgerEntry in ledgerList)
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

                    ledgerEntry.LastProviderLedgerId = lastEntry.ProviderLedgerId;
                    ledgerEntry.Save();
                    ledgerEntry.Reload();
                    lastEntry = ledgerEntry;
                }

                if (lastEntry.AccountId > 0)
                {
                    ProviderSubsidiaryAccount subAccountSettings = ProviderSubsidiaryAccount.GetByProviderIdAndAccountId((int)lastEntry.ProviderId, (int)lastEntry.AccountId);
                    if (subAccountSettings != null)
                    {
                        subAccountSettings.ProviderLedgerId = lastEntry.ProviderLedgerId;
                        subAccountSettings.Save();
                        subAccountSettings.Reload();
                    }

                    subAccountSettings = null;
                }
                else
                {
                    Provider entity = Provider.GetByProviderId(lastEntry.ProviderId);
                    entity.LastProviderLedgerId = lastEntry.ProviderLedgerId;
                    entity.Save();
                    entity.Reload();
                    entity = null;
                }
            }

            lastEntry = null;
            baseProviderLedgerEntry = null;
        }

        /*
                public static void UpdateLedgerBalance<TProviderLedger, TChartOfAccount>(
            TProviderLedger baseProviderLedgerEntry,
            decimal? beginningBalance = null,
            bool isDownwards = true)
            where TProviderLedger : ProviderLedger
            where TChartOfAccount : ChartOfAccount
                {
                    if (beginningBalance != null)
                    {
                        baseProviderLedgerEntry.PreviousBalance = Convert.ToDecimal(beginningBalance);
                        baseProviderLedgerEntry.CurrentBalance = baseProviderLedgerEntry.PreviousBalance - baseProviderLedgerEntry.Debit + baseProviderLedgerEntry.Credit;
                        baseProviderLedgerEntry.Save();
                        baseProviderLedgerEntry.Reload();
                    }

                    TProviderLedger lastEntry = baseProviderLedgerEntry;

                    XPCollection ledgerList = ProviderLedger.GetByLedgerIdAndProviderIdAndAccountIdAndHostProviderId(
                        ledgerId: baseProviderLedgerEntry.ProviderLedgerId,
                        providerId: baseProviderLedgerEntry.ProviderId,
                        accountId: (int)baseProviderLedgerEntry.AccountId,
                        hostBranchId: (int)baseProviderLedgerEntry.HostBranchId);

                    if (ledgerList.Count > 0)
                    {
                        var account = ChartOfAccount.GetByAccountId((int)baseProviderLedgerEntry.AccountId);

                        foreach (TProviderLedger ledgerEntry in ledgerList)
                        {
                            ledgerEntry.PreviousBalance = lastEntry.CurrentBalance;

                            if (account.AccountFamilyName == "ASSET" || account.AccountFamilyName == "EXPENSE")
                                ledgerEntry.CurrentBalance = ledgerEntry.PreviousBalance + ledgerEntry.Debit - ledgerEntry.Credit;
                            else if (account.AccountFamilyName == "REVENUE" || account.AccountFamilyName == "LIABILITY")
                                ledgerEntry.CurrentBalance = ledgerEntry.PreviousBalance - ledgerEntry.Debit + ledgerEntry.Credit;

                            ledgerEntry.LastProviderLedgerId = lastEntry.ProviderLedgerId;
                            ledgerEntry.Save();
                            ledgerEntry.Reload();
                            lastEntry = ledgerEntry;
                        }

                        if (lastEntry.AccountId > 0)
                        {
                            ProviderSubsidiaryAccount subAccountSettings = ProviderSubsidiaryAccount.GetByProviderIdAndAccountId(
                                (int)lastEntry.ProviderId,
                                (int)lastEntry.AccountId);

                            if (subAccountSettings != null)
                            {
                                subAccountSettings.ProviderLedgerId = lastEntry.ProviderLedgerId;
                                subAccountSettings.Save();
                                subAccountSettings.Reload();
                            }

                            subAccountSettings = null;
                        }
                        else
                        {
                            Provider entity = Provider.GetByProviderId(lastEntry.ProviderId);
                            entity.LastProviderLedgerId = lastEntry.ProviderLedgerId;
                            entity.Save();
                            entity.Reload();
                            entity = null;
                        }
                    }

                    lastEntry = null;
                    baseProviderLedgerEntry = null;
                }

        */

        public static XPCollection GetByLedgerIdAndProviderIdAndAccountIdAndHostProviderId(Int32 ledgerId, int providerId, int accountId, int hostBranchId, Session session = null)
        {
            if (session == null)
                session = new Session();

            CriteriaOperator filter1 = new BinaryOperator("ProviderLedgerId", ledgerId, BinaryOperatorType.Greater);
            CriteriaOperator filter2 = new BinaryOperator("ProviderId", providerId, BinaryOperatorType.Equal);
            CriteriaOperator filter3 = new BinaryOperator("AccountId", accountId, BinaryOperatorType.Equal);
            CriteriaOperator filter4 = new BinaryOperator("HostBranchId", hostBranchId, BinaryOperatorType.Equal);
            //, new BinaryOperator("CompoundKey1.CheckTime", dat1, BinaryOperatorType.GreaterOrEqual), new BinaryOperator("CompoundKey1.CheckTime", dat2, BinaryOperatorType.LessOrEqual));
            SortingCollection sortCollection = new SortingCollection();

            sortCollection.Add(new SortProperty("ProviderLedgerId", SortingDirection.Ascending));
            XPCollection ledgerDetailList = new XPCollection(session, typeof(ProviderLedger), GroupOperator.Combine(GroupOperatorType.And, filter1, filter2, filter3, filter4));
            return ledgerDetailList;

        }



        public static XPCollection GetByProviderIdAndAccountIdAndHostBranchId(int providerId, int accountId, int hostBranchId, Session session = null)
        {
            if (session == null)
                session = new Session();

            //CriteriaOperator filter1 = new BinaryOperator("ProviderLedgerId", ledgerId, BinaryOperatorType.Greater);
            CriteriaOperator filter2 = new BinaryOperator("ProviderId", providerId, BinaryOperatorType.Equal);
            CriteriaOperator filter3 = new BinaryOperator("AccountId", accountId, BinaryOperatorType.Equal);
            CriteriaOperator filter4 = new BinaryOperator("HostBranchId", hostBranchId, BinaryOperatorType.Equal);
            //, new BinaryOperator("CompoundKey1.CheckTime", dat1, BinaryOperatorType.GreaterOrEqual), new BinaryOperator("CompoundKey1.CheckTime", dat2, BinaryOperatorType.LessOrEqual));
            SortingCollection sortCollection = new SortingCollection();

            sortCollection.Add(new SortProperty("ProviderLedgerId", SortingDirection.Ascending));
            XPCollection ledgerDetailList = new XPCollection(session, typeof(ProviderLedger), GroupOperator.Combine(GroupOperatorType.And, filter2, filter3, filter4));
            return ledgerDetailList;

        }


        public static void UpdateProviderLedgerBalance(int providerId, int accountId, int hostBranchId, Session session = null)// ProviderLedger baseProviderLedgerEntry, decimal? beginningBalance = null, bool IsDownwards = true)
        {
            if (session == null)
                session = new Session();

            ProviderLedger lastEntry = new ProviderLedger();
            lastEntry.AccountId = accountId;
            //get reszt of the ledger entries
            //ICollection ProviderLedgerList = baseProviderLedgerEntry.GetByProviderIdAndStartingLedgerId(baseProviderLedgerEntry.ProviderId, baseProviderLedgerEntry.ProviderLedgerId);
            XPCollection ledgerList = ProviderLedger.GetByProviderIdAndAccountIdAndHostBranchId(providerId: providerId, accountId: accountId, hostBranchId: (int)hostBranchId);
            if (ledgerList.Count > 0)
            {
                var account = ChartOfAccount.GetByAccountId(accountId);
                foreach (ProviderLedger ledgerEntry in ledgerList)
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

                    ledgerEntry.LastProviderLedgerId = lastEntry.ProviderLedgerId;
                    ledgerEntry.Save();
                    ledgerEntry.Reload();
                    lastEntry = ledgerEntry;
                }

                if (lastEntry.AccountId > 0)
                {
                    ProviderSubsidiaryAccount subAccountSettings = ProviderSubsidiaryAccount.GetByProviderIdAndAccountId((int)lastEntry.ProviderId, (int)lastEntry.AccountId);
                    if (subAccountSettings != null)
                    {
                        subAccountSettings.ProviderLedgerId = lastEntry.ProviderLedgerId;
                        subAccountSettings.Save();
                        subAccountSettings.Reload();
                    }

                    subAccountSettings = null;
                }
                else
                {
                    Provider entity = Provider.GetByProviderId(lastEntry.ProviderId);
                    entity.LastProviderLedgerId = lastEntry.ProviderLedgerId;
                    entity.Save();
                    entity.Reload();
                    entity = null;
                }
            }

            lastEntry = null;

        }






    }

    public partial class ProviderSubsidiaryAccount
    {
        public ProviderSubsidiaryAccount Load(Int32 ProviderSubsidiaryAccountId)
        {
            return this.Session.GetObjectByKey(this.ClassInfo, ProviderSubsidiaryAccountId) as ProviderSubsidiaryAccount;

        }

        public static ProviderSubsidiaryAccount GetByProviderIdAndAccountId(Int32 ProviderId, Int32 accountId,Session session=null)
        {
            if (accountId > 0)
            {
                if (session == null)
                     { if (XpoDefault.Session == null) session = new Session(); else session=XpoDefault.Session;}

                ProviderSubsidiaryAccount ProviderSubsidiaryAccount = null;
                XPCollection ProviderSubsidiaryAccounts = new XPCollection(new Session(), typeof(ProviderSubsidiaryAccount), CriteriaOperator.Parse("ProviderId=" + ProviderId + " AND AccountId=" + accountId));
                foreach (ProviderSubsidiaryAccount item in ProviderSubsidiaryAccounts)
                    ProviderSubsidiaryAccount = item;
                if (ProviderSubsidiaryAccount == null)
                {
                    ProviderSubsidiaryAccount = new XPO.ProviderSubsidiaryAccount(session);
                    ProviderSubsidiaryAccount.ProviderId = ProviderId;
                    ProviderSubsidiaryAccount.AccountId = accountId;
                    ProviderSubsidiaryAccount.ProviderLedgerId = 0;
                    ProviderSubsidiaryAccount.Save();
              
                }
                return ProviderSubsidiaryAccount;
            }
            else
                return null;
        }


        public static ProviderSubsidiaryAccount GetProviderSubsidiaryAccountByProviderIdAndAccountId(Provider provider, Int32 accountId,Session session=null)
        {
            if (accountId > 0)
            {
                if (session == null)
                     { if (XpoDefault.Session == null) session = new Session(); else session=XpoDefault.Session;}

                ProviderSubsidiaryAccount ProviderSubsidiaryAccount = null;
                XPCollection ProviderSubsidiaryAccounts = new XPCollection(new Session(), typeof(ProviderSubsidiaryAccount), CriteriaOperator.Parse("ProviderId=" + provider.ProviderId + " AND AccountId=" + accountId));
                foreach (ProviderSubsidiaryAccount item in ProviderSubsidiaryAccounts)
                    ProviderSubsidiaryAccount = item;
                if (ProviderSubsidiaryAccount == null)
                {
                    ProviderSubsidiaryAccount = new XPO.ProviderSubsidiaryAccount(session);
                    ProviderSubsidiaryAccount.ProviderId = provider.ProviderId;
                    ProviderSubsidiaryAccount.AccountId = accountId;
                    ProviderSubsidiaryAccount.ProviderLedgerId = Convert.ToInt32(provider.LastProviderLedgerId);
                    ProviderSubsidiaryAccount.Save();
              
                }
                return ProviderSubsidiaryAccount;
            }
            else
                return null;
        }

        public static int CountProviderSubsidiaryAccountByProviderId(Int32 ProviderId, int accountId, Session session = null)
        {
            if (session == null)
                 { if (XpoDefault.Session == null) session = new Session(); else session=XpoDefault.Session;}

            ProviderSubsidiaryAccount ProviderSubsidiaryAccount = null;
            XPCollection ProviderSubsidiaryAccounts = new XPCollection(new Session(), typeof(ProviderSubsidiaryAccount), CriteriaOperator.Parse("ProviderId=" + ProviderId));
            foreach (ProviderSubsidiaryAccount item in ProviderSubsidiaryAccounts)
                ProviderSubsidiaryAccount = item;
            if (ProviderSubsidiaryAccount == null)
            {
                ProviderSubsidiaryAccount = new XPO.ProviderSubsidiaryAccount(session);
                ProviderSubsidiaryAccount.ProviderId = ProviderId;
                ProviderSubsidiaryAccount.ProviderLedgerId = 0;
                ProviderSubsidiaryAccount.AccountId = accountId;
                ProviderSubsidiaryAccount.Save();
                return 1;
            }
            return ProviderSubsidiaryAccounts.Count;
        }

    }
}
