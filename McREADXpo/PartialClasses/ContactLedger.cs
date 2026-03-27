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
    public partial class ContactLedger
    {
        public ContactLedger Load(Int32 contactLedgerId)
        {
            return this.Session.GetObjectByKey(this.ClassInfo, contactLedgerId) as ContactLedger;

        }

           public static ContactLedger GetByDocumentId(Int32 documentId, Session session = null)
        {
            if (session == null)
                 { if (XpoDefault.Session == null) session = new Session(); else session=XpoDefault.Session;}

            string criteria = "DocumentId=" + documentId.ToString();
            XPCollection ContactLedgerList = new XPCollection(session, typeof(ContactLedger), CriteriaOperator.Parse(criteria));
            if (ContactLedgerList.Count == 1)
                return ContactLedgerList[0] as ContactLedger;
            else
                return null;
        }

        public static ContactLedger GetByContactIdAndDocumentId(Int32 ContactId, Int32 documentId, Session session = null)
        {
            if (session == null)
            { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }

            var op1 = new BinaryOperator("ContactId", ContactId, BinaryOperatorType.Equal);
            var op2 = new BinaryOperator("DocumentId", documentId, BinaryOperatorType.Equal);
            XPCollection ContactLedgerList = new XPCollection(session, typeof(ContactLedger), GroupOperator.Combine(GroupOperatorType.And, op1, op2));
            if (ContactLedgerList.Count == 1)
                return ContactLedgerList[0] as ContactLedger;
            else
                return null;
        }

        public static ContactLedger GetByVoucherDetailId(Int32 voucherDetailId, Session session = null)
        {
            if (session == null)
                 { if (XpoDefault.Session == null) session = new Session(); else session=XpoDefault.Session;}

            string criteria = "VoucherDetailId=" + voucherDetailId.ToString();
            XPCollection ContactLedgerList = new XPCollection(session, typeof(ContactLedger), CriteriaOperator.Parse(criteria));
            if (ContactLedgerList.Count == 1)
                return ContactLedgerList[0] as ContactLedger;
            else
                return null;
        }

        public static ContactLedger GetByContactLedgerId(Int32 ContactLedgerId, Session session = null)
        {
            if (session == null)
                 { if (XpoDefault.Session == null) session = new Session(); else session=XpoDefault.Session;}

            return session.GetObjectByKey(typeof(ContactLedger), ContactLedgerId, true) as ContactLedger;

        }

        public static ContactLedger GetContactLedgerByContactLedgerIdAndAccountId(Int32 ContactLedgerId, Int32 accountId, Session session = null)
        {
            if (session == null)
                 { if (XpoDefault.Session == null) session = new Session(); else session=XpoDefault.Session;}

            ContactLedger ContactLedger = null;
            XPCollection ContactLedgers = new XPCollection(new Session(), typeof(ContactLedger), CriteriaOperator.Parse("ContactLedgerId=" + ContactLedgerId + " AND AccountId=" + accountId));
            foreach (ContactLedger item in ContactLedgers)
                ContactLedger = item;
            return ContactLedger;
        }


        public static ContactLedger GetContactLedgerByLastContactLedgerId(Int32 lastContactLedgerId, Session session = null)
        {
            if (session == null)
                 { if (XpoDefault.Session == null) session = new Session(); else session=XpoDefault.Session;}

            ContactLedger ContactLedger = null;
            XPCollection ContactLedgers = new XPCollection(new Session(), typeof(ContactLedger), CriteriaOperator.Parse("LastContactLedgerId=" + lastContactLedgerId));
            foreach (ContactLedger item in ContactLedgers)
                ContactLedger = item;
            return ContactLedger;
        }


        public ICollection GetByContactIdAndStartingLedgerId(Int32 ContactId, Int32 startingContactLedgerId)
        {
            string criteria = "ContactId=" + ContactId.ToString() + " AND ContactLedgerId > " + startingContactLedgerId.ToString();
            string selectQry = "Select * from ContactLedger where " + criteria + " Order By ContactLedgerId";
            ICollection LedgerList = this.Session.GetObjectsByKeyFromQuery(this.ClassInfo, true, selectQry);
            // XPCollection AccountsReceivableTradeLedgerList = new XPCollection(new Session(), typeof(AccountsReceivableTradeLedger), CriteriaOperator.Parse(criteria));
            //AccountsReceivableTradeLedgerList.Sorting.Add(new SortProperty("AccountsReceivableTradeLedgerId", DevExpress.Xpo.DB.SortingDirection.Ascending));

            return LedgerList;
        }

        /*
        public static void UpdateContactLedgerBalance(ContactLedger baseContactLedgerEntry, bool IsDownwards = true)
        {
            ContactLedger lastEntry = baseContactLedgerEntry;
            //get reszt of the ledger entries
            ICollection ContactLedgerList = baseContactLedgerEntry.GetByContactIdAndStartingLedgerId(Convert.ToInt32(baseContactLedgerEntry.ContactId), baseContactLedgerEntry.ContactLedgerId);

            if (ContactLedgerList.Count > 0)
            {
                foreach (ContactLedger contactLedger in ContactLedgerList)
                {
                    contactLedger.PreviousBalance = lastEntry.CurrentBalance;
                    contactLedger.CurrentBalance = contactLedger.PreviousBalance - contactLedger.Debit + contactLedger.Credit;
                    contactLedger.LastContactLedgerId = lastEntry.ContactLedgerId;
                    contactLedger.Save();
                    lastEntry = contactLedger;
                }

                ContactSubsidiaryAccount ContactSubAccount = ContactSubsidiaryAccount.GetByContactIdIdAndAccountId(Convert.ToInt32(lastEntry.ContactId), lastEntry.AccountId);
                if (ContactSubAccount != null)
                {
                    ContactSubAccount.ContactLedgerId = lastEntry.ContactLedgerId;
                    ContactSubAccount.Save();
                }

                ContactSubAccount = null;
            }

            lastEntry = null;
            baseContactLedgerEntry = null;
        }
        */

        public static void UpdateContactLedgerBalance(ContactLedger baseContactLedgerEntry, decimal? beginningBalance = null, bool IsDownwards = true)
        {
            if (beginningBalance != null)
            {
                baseContactLedgerEntry.PreviousBalance = Convert.ToDecimal(beginningBalance);
                baseContactLedgerEntry.CurrentBalance = baseContactLedgerEntry.PreviousBalance - baseContactLedgerEntry.Debit + baseContactLedgerEntry.Credit;
                //baseContactLedgerEntry.LastContactLedgerId = baselastEntry.ContactLedgerId;
                baseContactLedgerEntry.Save();
                baseContactLedgerEntry.Reload();

            }
            ContactLedger lastEntry = baseContactLedgerEntry;
            //get reszt of the ledger entries
            //ICollection ContactLedgerList = baseContactLedgerEntry.GetByContactIdAndStartingLedgerId(baseContactLedgerEntry.ContactId, baseContactLedgerEntry.ContactLedgerId);
            XPCollection ledgerList = ContactLedger.GetByLedgerIdAndContactIdAndAccountIdAndHostContactId(ledgerId: baseContactLedgerEntry.ContactLedgerId, branchId: (int) baseContactLedgerEntry.ContactId, accountId: baseContactLedgerEntry.AccountId, hostContactId: (int)baseContactLedgerEntry.HostBranchId);
            if (ledgerList.Count > 0)
            {
                var account = ChartOfAccount.GetByAccountId(baseContactLedgerEntry.AccountId);
                foreach (ContactLedger ledgerEntry in ledgerList)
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

                    ledgerEntry.LastContactLedgerId = lastEntry.ContactLedgerId;
                    ledgerEntry.Save();
                    ledgerEntry.Reload();
                    lastEntry = ledgerEntry;
                }

                if (lastEntry.AccountId > 0)
                {
                    ContactSubsidiaryAccount subAccountSettings = ContactSubsidiaryAccount.GetByContactIdAndAccountId((int)lastEntry.ContactId, (int)lastEntry.AccountId);
                    if (subAccountSettings != null)
                    {
                        subAccountSettings.ContactLedgerId = lastEntry.ContactLedgerId;
                        subAccountSettings.Save();
                        subAccountSettings.Reload();
                    }

                    subAccountSettings = null;
                }
                else
                {
                    Contact entity = Contact.GetByContactId((int)lastEntry.ContactId);
                    entity.LastContactLedgerId = lastEntry.ContactLedgerId;
                    entity.Save();
                    entity.Reload();
                    entity = null;
                }
            }

            lastEntry = null;
            baseContactLedgerEntry = null;
        }


        public static XPCollection GetByLedgerIdAndContactIdAndAccountIdAndHostContactId(Int32 ledgerId, int branchId, int accountId, int hostContactId, Session session = null)
        {
            if (session == null)
                session = new Session();

            CriteriaOperator filter1 = new BinaryOperator("ContactLedgerId", ledgerId, BinaryOperatorType.Greater);
            CriteriaOperator filter2 = new BinaryOperator("ContactId", branchId, BinaryOperatorType.Equal);
            CriteriaOperator filter3 = new BinaryOperator("AccountId", accountId, BinaryOperatorType.Equal);
            CriteriaOperator filter4 = new BinaryOperator("HostContactId", hostContactId, BinaryOperatorType.Equal);
            //, new BinaryOperator("CompoundKey1.CheckTime", dat1, BinaryOperatorType.GreaterOrEqual), new BinaryOperator("CompoundKey1.CheckTime", dat2, BinaryOperatorType.LessOrEqual));
            SortingCollection sortCollection = new SortingCollection();

            sortCollection.Add(new SortProperty("ContactLedgerId", SortingDirection.Ascending));
            XPCollection ledgerDetailList = new XPCollection(session, typeof(ContactLedger), GroupOperator.Combine(GroupOperatorType.And, filter1, filter2, filter3, filter4));
            return ledgerDetailList;

        }


        public static XPCollection GetByContactIdAndAccountIdAndHostBranchId(int contactId, int accountId, int hostBranchId, Session session = null)
        {
            if (session == null)
                session = new Session();

            //CriteriaOperator filter1 = new BinaryOperator("ContactLedgerId", ledgerId, BinaryOperatorType.Greater);
            CriteriaOperator filter2 = new BinaryOperator("ContactId", contactId, BinaryOperatorType.Equal);
            CriteriaOperator filter3 = new BinaryOperator("AccountId", accountId, BinaryOperatorType.Equal);
            CriteriaOperator filter4 = new BinaryOperator("HostBranchId", hostBranchId, BinaryOperatorType.Equal);
            //, new BinaryOperator("CompoundKey1.CheckTime", dat1, BinaryOperatorType.GreaterOrEqual), new BinaryOperator("CompoundKey1.CheckTime", dat2, BinaryOperatorType.LessOrEqual));
            SortingCollection sortCollection = new SortingCollection();

            sortCollection.Add(new SortProperty("ContactLedgerId", SortingDirection.Ascending));
            XPCollection ledgerDetailList = new XPCollection(session, typeof(ContactLedger), GroupOperator.Combine(GroupOperatorType.And, filter2, filter3, filter4));
            return ledgerDetailList;

        }


        public static void UpdateContactLedgerBalance(int contactId, int accountId, int hostBranchId, Session session = null)// ContactLedger baseContactLedgerEntry, decimal? beginningBalance = null, bool IsDownwards = true)
        {
            if (session == null)
                session = new Session();

            ContactLedger lastEntry = new ContactLedger();
            lastEntry.AccountId = accountId;
            //get reszt of the ledger entries
            //ICollection ContactLedgerList = baseContactLedgerEntry.GetByContactIdAndStartingLedgerId(baseContactLedgerEntry.ContactId, baseContactLedgerEntry.ContactLedgerId);
            XPCollection ledgerList = ContactLedger.GetByContactIdAndAccountIdAndHostBranchId(contactId: contactId, accountId: accountId, hostBranchId: (int)hostBranchId);
            if (ledgerList.Count > 0)
            {
                var account = ChartOfAccount.GetByAccountId(accountId);
                foreach (ContactLedger ledgerEntry in ledgerList)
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

                    ledgerEntry.LastContactLedgerId = lastEntry.ContactLedgerId;
                    ledgerEntry.Save();
                    ledgerEntry.Reload();
                    lastEntry = ledgerEntry;
                }

                if (lastEntry.AccountId > 0)
                {
                    ContactSubsidiaryAccount subAccountSettings = ContactSubsidiaryAccount.GetByContactIdAndAccountId((int)lastEntry.ContactId, (int)lastEntry.AccountId);
                    if (subAccountSettings != null)
                    {
                        subAccountSettings.ContactLedgerId = lastEntry.ContactLedgerId;
                        subAccountSettings.Save();
                        subAccountSettings.Reload();
                    }

                    subAccountSettings = null;
                }
                else
                {
                    Contact entity = Contact.GetByContactId((int)lastEntry.ContactId);
                    entity.LastContactLedgerId = lastEntry.ContactLedgerId;
                    entity.Save();
                    entity.Reload();
                    entity = null;
                }
            }

            lastEntry = null;

        }






    }

    public partial class ContactSubsidiaryAccount
    {
        public ContactSubsidiaryAccount Load(Int32 ContactSubsidiaryAccountId)
        {
            return this.Session.GetObjectByKey(this.ClassInfo, ContactSubsidiaryAccountId) as ContactSubsidiaryAccount;

        }

        public static ContactSubsidiaryAccount GetByContactIdAndAccountId(Int32 ContactId, Int32 accountId, Session session=null)
        {

            if (session == null)
                 { if (XpoDefault.Session == null) session = new Session(); else session=XpoDefault.Session;}

            ContactSubsidiaryAccount ContactSubsidiaryAccount = null;
            XPCollection ContactSubsidiaryAccounts = new XPCollection(new Session(), typeof(ContactSubsidiaryAccount), CriteriaOperator.Parse("ContactId=" + ContactId + " AND AccountId=" + accountId));
            foreach (ContactSubsidiaryAccount item in ContactSubsidiaryAccounts)
                ContactSubsidiaryAccount = item;
            if (ContactSubsidiaryAccount == null)
            {
                ContactSubsidiaryAccount = new XPO.ContactSubsidiaryAccount(session);
                ContactSubsidiaryAccount.ContactId = ContactId;
                ContactSubsidiaryAccount.AccountId = accountId;
                ContactSubsidiaryAccount.ContactLedgerId = 0;
                ContactSubsidiaryAccount.Save();
            }
            return ContactSubsidiaryAccount;
        }


        public static ContactSubsidiaryAccount GetContactSubsidiaryAccountByContactIdIdAndAccountId(Contact contact, Int32 accountId, Session session=null)
        {

            if (session == null)
                 { if (XpoDefault.Session == null) session = new Session(); else session=XpoDefault.Session;}

            ContactSubsidiaryAccount ContactSubsidiaryAccount = null;
            XPCollection ContactSubsidiaryAccounts = new XPCollection(new Session(), typeof(ContactSubsidiaryAccount), CriteriaOperator.Parse("ContactId=" + contact.ContactId + " AND AccountId=" + accountId));
            foreach (ContactSubsidiaryAccount item in ContactSubsidiaryAccounts)
                ContactSubsidiaryAccount = item;
            if (ContactSubsidiaryAccount == null)
            {
                ContactSubsidiaryAccount = new XPO.ContactSubsidiaryAccount(session);
                ContactSubsidiaryAccount.ContactId = contact.ContactId;
                ContactSubsidiaryAccount.AccountId = accountId;
                ContactSubsidiaryAccount.ContactLedgerId = Convert.ToInt32(contact.LastContactLedgerId);
                ContactSubsidiaryAccount.Save();
            }
            return ContactSubsidiaryAccount;
        }



        public static int CountContactSubsidiaryAccountByContactId(Int32 ContactId, int accountId, Session session = null)
        {
            if (session == null)
                 { if (XpoDefault.Session == null) session = new Session(); else session=XpoDefault.Session;}

            ContactSubsidiaryAccount ContactSubsidiaryAccount = null;
            XPCollection ContactSubsidiaryAccounts = new XPCollection(new Session(), typeof(ContactSubsidiaryAccount), CriteriaOperator.Parse("ContactId=" + ContactId));
            foreach (ContactSubsidiaryAccount item in ContactSubsidiaryAccounts)
                ContactSubsidiaryAccount = item;
            if (ContactSubsidiaryAccount == null)
            {
                ContactSubsidiaryAccount = new XPO.ContactSubsidiaryAccount(session);
                ContactSubsidiaryAccount.ContactId = ContactId;
                ContactSubsidiaryAccount.ContactLedgerId = 0;
                ContactSubsidiaryAccount.AccountId = accountId;
                ContactSubsidiaryAccount.Save();
                return 1;
            }
            return ContactSubsidiaryAccounts.Count;
        }


    }
}
