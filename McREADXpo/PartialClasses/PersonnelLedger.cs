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
    public partial class PersonnelLedger
    {
        public PersonnelLedger Load(Int32 personnelLedgerId)
        {
            return this.Session.GetObjectByKey(this.ClassInfo, personnelLedgerId) as PersonnelLedger;

        }

        public static PersonnelLedger GetByDocumentId(Int32 documentId, Session session = null)
        {
            if (session == null)
            { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }

            string criteria = "DocumentId=" + documentId.ToString();
            XPCollection PersonnelLedgerList = new XPCollection(session, typeof(PersonnelLedger), CriteriaOperator.Parse(criteria));
            if (PersonnelLedgerList.Count == 1)
                return PersonnelLedgerList[0] as PersonnelLedger;
            else
                return null;
        }



        public static PersonnelLedger GetByPersonnelIdAndDocumentId(Int32 PersonnelId, Int32 documentId, Session session = null)
        {
            if (session == null)
            { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }

            var op1 = new BinaryOperator("PersonnelId", PersonnelId, BinaryOperatorType.Equal);
            var op2 = new BinaryOperator("DocumentId", documentId, BinaryOperatorType.Equal);
            XPCollection PersonnelLedgerList = new XPCollection(session, typeof(PersonnelLedger), GroupOperator.Combine(GroupOperatorType.And, op1, op2));
            if (PersonnelLedgerList.Count == 1)
                return PersonnelLedgerList[0] as PersonnelLedger;
            else
                return null;
        }

        public static PersonnelLedger GetByVoucherDetailId(Int32 voucherDetailId, Session session = null)
        {
            if (session == null)
                 { if (XpoDefault.Session == null) session = new Session(); else session=XpoDefault.Session;}

            string criteria = "VoucherDetailId=" + voucherDetailId.ToString();
            XPCollection PersonnelLedgerList = new XPCollection(session, typeof(PersonnelLedger), CriteriaOperator.Parse(criteria));
            if (PersonnelLedgerList.Count == 1)
                return PersonnelLedgerList[0] as PersonnelLedger;
            else
                return null;
        }
        public static PersonnelLedger GetByPersonnelLedgerId(Int32 personnelLedgerId, Session session=null)
        {
            if (session == null)
                 { if (XpoDefault.Session == null) session = new Session(); else session=XpoDefault.Session;}

            return session.GetObjectByKey(typeof(PersonnelLedger), personnelLedgerId, true) as PersonnelLedger;

        }   

        public static PersonnelLedger GetPersonnelLedgerByPersonnelLedgerIdAndAccountId(Int32 PersonnelLedgerId, Int32 accountId, Session session=null)
        {
           if (session == null)
                 { if (XpoDefault.Session == null) session = new Session(); else session=XpoDefault.Session;}

            PersonnelLedger personnelLedger = null;
            XPCollection PersonnelLedgers = new XPCollection(new Session(), typeof(PersonnelLedger), CriteriaOperator.Parse("PersonnelLedgerId=" + PersonnelLedgerId + " AND AccountId=" + accountId));
            foreach (PersonnelLedger item in PersonnelLedgers)
                personnelLedger = item;
            return personnelLedger;
        }


        public static PersonnelLedger GetPersonnelLedgerByLastPersonnelLedgerId(Int32 lastPersonnelLedgerId, Session session = null)
        {
            if (session == null)
                 { if (XpoDefault.Session == null) session = new Session(); else session=XpoDefault.Session;}

            PersonnelLedger PersonnelLedger = null;
            XPCollection PersonnelLedgers = new XPCollection(new Session(), typeof(PersonnelLedger), CriteriaOperator.Parse("LastPersonnelLedgerId=" + lastPersonnelLedgerId));
            foreach (PersonnelLedger item in PersonnelLedgers)
                PersonnelLedger = item;
            return PersonnelLedger;
        }


        public ICollection GetByPersonnelIdAndStartingLedgerId(Int32 PersonnelId, Int32 startingPersonnelLedgerId)
        {
            string criteria = "PersonnelId=" + PersonnelId.ToString() + " AND PersonnelLedgerId > " + startingPersonnelLedgerId.ToString();
            string selectQry = "Select * from PersonnelLedger where " + criteria + " Order By PersonnelLedgerId";
            ICollection LedgerList = this.Session.GetObjectsByKeyFromQuery(this.ClassInfo, true, selectQry);
            // XPCollection AccountsReceivableTradeLedgerList = new XPCollection(new Session(), typeof(AccountsReceivableTradeLedger), CriteriaOperator.Parse(criteria));
            //AccountsReceivableTradeLedgerList.Sorting.Add(new SortProperty("AccountsReceivableTradeLedgerId", DevExpress.Xpo.DB.SortingDirection.Ascending));

            return LedgerList;
        }

        /*
        public static void UpdatePersonnelLedgerBalance(PersonnelLedger basePersonnelLedgerEntry, bool IsDownwards = true)
        {
            PersonnelLedger lastEntry = basePersonnelLedgerEntry;
            //get reszt of the ledger entries
            ICollection PersonnelLedgerList = basePersonnelLedgerEntry.GetByPersonnelIdAndStartingLedgerId(basePersonnelLedgerEntry.PersonnelId, basePersonnelLedgerEntry.PersonnelLedgerId);

            if (PersonnelLedgerList.Count > 0)
            {
                foreach (PersonnelLedger personnelLedger in PersonnelLedgerList)
                {
                    personnelLedger.PreviousBalance = lastEntry.CurrentBalance;
                    personnelLedger.CurrentBalance = personnelLedger.PreviousBalance - personnelLedger.Debit + personnelLedger.Credit;
                    personnelLedger.LastPersonnelLedgerId = lastEntry.PersonnelLedgerId;
                    personnelLedger.Save();
                    lastEntry = personnelLedger;
                }

                PersonnelSubsidiaryAccount PersonnelSubAccount = PersonnelSubsidiaryAccount.GetByPersonnelIdIdAndAccountId(lastEntry.PersonnelId, lastEntry.AccountId);
                if (PersonnelSubAccount != null)
                {
                    PersonnelSubAccount.PersonnelLedgerId = lastEntry.PersonnelLedgerId;
                    PersonnelSubAccount.Save();
                }

                PersonnelSubAccount = null;
            }

            lastEntry = null;
            basePersonnelLedgerEntry = null;
        }
        */


        public static void UpdatePersonnelLedgerBalance(PersonnelLedger basePersonnelLedgerEntry, decimal? beginningBalance = null, bool IsDownwards = true)
        {
            if (beginningBalance != null)
            {
                basePersonnelLedgerEntry.PreviousBalance = Convert.ToDecimal(beginningBalance);
                basePersonnelLedgerEntry.CurrentBalance = basePersonnelLedgerEntry.PreviousBalance - basePersonnelLedgerEntry.Debit + basePersonnelLedgerEntry.Credit;
                //basePersonnelLedgerEntry.LastPersonnelLedgerId = baselastEntry.PersonnelLedgerId;
                basePersonnelLedgerEntry.Save();
                basePersonnelLedgerEntry.Reload();

            }
            PersonnelLedger lastEntry = basePersonnelLedgerEntry;
            //get reszt of the ledger entries
            //ICollection PersonnelLedgerList = basePersonnelLedgerEntry.GetByPersonnelIdAndStartingLedgerId(basePersonnelLedgerEntry.PersonnelId, basePersonnelLedgerEntry.PersonnelLedgerId);
            XPCollection ledgerList = PersonnelLedger.GetByLedgerIdAndPersonnelIdAndAccountIdAndHostBranchId(ledgerId: basePersonnelLedgerEntry.PersonnelLedgerId, branchId: basePersonnelLedgerEntry.PersonnelId, accountId:(int) basePersonnelLedgerEntry.AccountId, hostBranchId: (int)basePersonnelLedgerEntry.HostBranchId);
            if (ledgerList.Count > 0)
            {
                var account = ChartOfAccount.GetByAccountId(basePersonnelLedgerEntry.AccountId);
                foreach (PersonnelLedger ledgerEntry in ledgerList)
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

                    ledgerEntry.LastPersonnelLedgerId = lastEntry.PersonnelLedgerId;
                    ledgerEntry.Save();
                    ledgerEntry.Reload();
                    lastEntry = ledgerEntry;
                }

                if (lastEntry.AccountId > 0)
                {
                    PersonnelSubsidiaryAccount subAccountSettings = PersonnelSubsidiaryAccount.GetByPersonnelIdAndAccountId((int)lastEntry.PersonnelId, (int)lastEntry.AccountId);
                    if (subAccountSettings != null)
                    {
                        subAccountSettings.PersonnelLedgerId = lastEntry.PersonnelLedgerId;
                        subAccountSettings.Save();
                        subAccountSettings.Reload();
                    }

                    subAccountSettings = null;
                }
                else
                {
                    Personnel entity = Personnel.GetByPersonnelId(lastEntry.PersonnelId);
                    entity.LastPersonnelLedgerId = lastEntry.PersonnelLedgerId;
                    entity.Save();
                    entity.Reload();
                    entity = null;
                }
            }

            lastEntry = null;
            basePersonnelLedgerEntry = null;
        }


        public static XPCollection GetByLedgerIdAndPersonnelIdAndAccountIdAndHostBranchId(Int32 ledgerId, int branchId, int accountId, int hostBranchId, Session session = null)
        {
            if (session == null)
                session = new Session();

            CriteriaOperator filter1 = new BinaryOperator("PersonnelLedgerId", ledgerId, BinaryOperatorType.Greater);
            CriteriaOperator filter2 = new BinaryOperator("PersonnelId", branchId, BinaryOperatorType.Equal);
            CriteriaOperator filter3 = new BinaryOperator("AccountId", accountId, BinaryOperatorType.Equal);
            CriteriaOperator filter4 = new BinaryOperator("HostBranchId", hostBranchId, BinaryOperatorType.Equal);
            //, new BinaryOperator("CompoundKey1.CheckTime", dat1, BinaryOperatorType.GreaterOrEqual), new BinaryOperator("CompoundKey1.CheckTime", dat2, BinaryOperatorType.LessOrEqual));
            SortingCollection sortCollection = new SortingCollection();

            sortCollection.Add(new SortProperty("PersonnelLedgerId", SortingDirection.Ascending));
            XPCollection ledgerDetailList = new XPCollection(session, typeof(PersonnelLedger), GroupOperator.Combine(GroupOperatorType.And, filter1, filter2, filter3, filter4));
            return ledgerDetailList;

        }



        public static XPCollection GetByPersonnelIdAndAccountIdAndHostBranchId(int personnelId, int accountId, int hostBranchId, Session session = null)
        {
            if (session == null)
                session = new Session();

            //CriteriaOperator filter1 = new BinaryOperator("PersonnelLedgerId", ledgerId, BinaryOperatorType.Greater);
            CriteriaOperator filter2 = new BinaryOperator("PersonnelId", personnelId, BinaryOperatorType.Equal);
            CriteriaOperator filter3 = new BinaryOperator("AccountId", accountId, BinaryOperatorType.Equal);
            CriteriaOperator filter4 = new BinaryOperator("HostBranchId", hostBranchId, BinaryOperatorType.Equal);
            //, new BinaryOperator("CompoundKey1.CheckTime", dat1, BinaryOperatorType.GreaterOrEqual), new BinaryOperator("CompoundKey1.CheckTime", dat2, BinaryOperatorType.LessOrEqual));
            SortingCollection sortCollection = new SortingCollection();

            sortCollection.Add(new SortProperty("PersonnelLedgerId", SortingDirection.Ascending));
            XPCollection ledgerDetailList = new XPCollection(session, typeof(PersonnelLedger), GroupOperator.Combine(GroupOperatorType.And, filter2, filter3, filter4));
            return ledgerDetailList;

        }


        public static void UpdatePersonnelLedgerBalance(int personnelId, int accountId, int hostBranchId, Session session = null)// PersonnelLedger basePersonnelLedgerEntry, decimal? beginningBalance = null, bool IsDownwards = true)
        {
            if (session == null)
                session = new Session();

            PersonnelLedger lastEntry = new PersonnelLedger();
            lastEntry.AccountId = accountId;
            //get reszt of the ledger entries
            //ICollection PersonnelLedgerList = basePersonnelLedgerEntry.GetByPersonnelIdAndStartingLedgerId(basePersonnelLedgerEntry.PersonnelId, basePersonnelLedgerEntry.PersonnelLedgerId);
            XPCollection ledgerList = PersonnelLedger.GetByPersonnelIdAndAccountIdAndHostBranchId(personnelId: personnelId, accountId: accountId, hostBranchId: (int)hostBranchId);
            if (ledgerList.Count > 0)
            {
                var account = ChartOfAccount.GetByAccountId(accountId);
                foreach (PersonnelLedger ledgerEntry in ledgerList)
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

                    ledgerEntry.LastPersonnelLedgerId = lastEntry.PersonnelLedgerId;
                    ledgerEntry.Save();
                    ledgerEntry.Reload();
                    lastEntry = ledgerEntry;
                }

                if (lastEntry.AccountId > 0)
                {
                    PersonnelSubsidiaryAccount subAccountSettings = PersonnelSubsidiaryAccount.GetByPersonnelIdAndAccountId((int)lastEntry.PersonnelId, (int)lastEntry.AccountId);
                    if (subAccountSettings != null)
                    {
                        subAccountSettings.PersonnelLedgerId = lastEntry.PersonnelLedgerId;
                        subAccountSettings.Save();
                        subAccountSettings.Reload();
                    }

                    subAccountSettings = null;
                }
                else
                {
                    Personnel entity = Personnel.GetByPersonnelId(lastEntry.PersonnelId);
                    entity.LastPersonnelLedgerId = lastEntry.PersonnelLedgerId;
                    entity.Save();
                    entity.Reload();
                    entity = null;
                }
            }

            lastEntry = null;

        }





    }

    public partial class PersonnelSubsidiaryAccount
    {
        public PersonnelSubsidiaryAccount Load(Int32 personnelSubsidiaryAccountId)
        {
            return this.Session.GetObjectByKey(this.ClassInfo, personnelSubsidiaryAccountId) as PersonnelSubsidiaryAccount;

        }

        public static PersonnelSubsidiaryAccount GetByPersonnelIdAndAccountId(int personnelId, Int32 accountId,Session session=null)
        {
            if (session == null)
                 { if (XpoDefault.Session == null) session = new Session(); else session=XpoDefault.Session;}

            PersonnelSubsidiaryAccount personnelSubsidiaryAccount = null;
            XPCollection PersonnelSubsidiaryAccounts = new XPCollection(new Session(), typeof(PersonnelSubsidiaryAccount), CriteriaOperator.Parse("PersonnelId=" + personnelId + " AND AccountId=" + accountId));
            foreach (PersonnelSubsidiaryAccount item in PersonnelSubsidiaryAccounts)
                personnelSubsidiaryAccount= item;
            if (personnelSubsidiaryAccount==null)
            {
                personnelSubsidiaryAccount = new XPO.PersonnelSubsidiaryAccount(session);
                personnelSubsidiaryAccount.PersonnelId = personnelId;
                personnelSubsidiaryAccount.AccountId = accountId;
                personnelSubsidiaryAccount.PersonnelLedgerId = 0;
                personnelSubsidiaryAccount.Save();
            }
            return personnelSubsidiaryAccount;
        }


        public static PersonnelSubsidiaryAccount GetPersonnelSubsidiaryAccountByPersonnelIdIdAndAccountId(Personnel personnel, Int32 accountId,Session session=null)
        {
            if (session == null)
                 { if (XpoDefault.Session == null) session = new Session(); else session=XpoDefault.Session;}

            PersonnelSubsidiaryAccount personnelSubsidiaryAccount = null;
            XPCollection PersonnelSubsidiaryAccounts = new XPCollection(new Session(), typeof(PersonnelSubsidiaryAccount), CriteriaOperator.Parse("PersonnelId=" + personnel.PersonnelId + " AND AccountId=" + accountId));
            foreach (PersonnelSubsidiaryAccount item in PersonnelSubsidiaryAccounts)
                personnelSubsidiaryAccount= item;
            if (personnelSubsidiaryAccount==null)
            {
                personnelSubsidiaryAccount = new XPO.PersonnelSubsidiaryAccount(session);
                personnelSubsidiaryAccount.PersonnelId = personnel.PersonnelId;
                personnelSubsidiaryAccount.AccountId = accountId;
                personnelSubsidiaryAccount.PersonnelLedgerId = personnel.LastPersonnelLedgerId;
                personnelSubsidiaryAccount.Save();
            }
            return personnelSubsidiaryAccount;
        }


        public static int CountPersonnelSubsidiaryAccountByPersonnelId(Int32 PersonnelId, int accountId,  Session session = null)
        {
            if (session == null)
                 { if (XpoDefault.Session == null) session = new Session(); else session=XpoDefault.Session;}

            PersonnelSubsidiaryAccount PersonnelSubsidiaryAccount = null;
            XPCollection PersonnelSubsidiaryAccounts = new XPCollection(new Session(), typeof(PersonnelSubsidiaryAccount), CriteriaOperator.Parse("PersonnelId=" + PersonnelId));
            foreach (PersonnelSubsidiaryAccount item in PersonnelSubsidiaryAccounts)
                PersonnelSubsidiaryAccount = item;
            if (PersonnelSubsidiaryAccount == null)
            {
                PersonnelSubsidiaryAccount = new XPO.PersonnelSubsidiaryAccount(session);
                PersonnelSubsidiaryAccount.AccountId = accountId;
                PersonnelSubsidiaryAccount.PersonnelId = PersonnelId;
                PersonnelSubsidiaryAccount.PersonnelLedgerId = 0;
                PersonnelSubsidiaryAccount.Save();
                return 1;
            }
            return PersonnelSubsidiaryAccounts.Count;
        }



    }

}
