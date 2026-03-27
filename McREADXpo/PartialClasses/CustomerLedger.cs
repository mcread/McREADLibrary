using System;
using System.Collections;
using System.Linq;
using System.Text;
using DevExpress.Xpo;
using DevExpress.Data.Filtering;
using DevExpress.Xpo.DB;

namespace Enterprise.Types.GeneratedTypes.XPO
{
    public partial class CustomerLedger
    {
        public CustomerLedger Load(Int32 CustomerLedgerId)
        {
            return this.Session.GetObjectByKey(this.ClassInfo, CustomerLedgerId) as CustomerLedger;

        }
        public static CustomerLedger GetByCustomerLedgerId(Int32 CustomerLedgerId, Session session = null)
        {
            if (session == null)
            { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }
            return session.GetObjectByKey(typeof(CustomerLedger), CustomerLedgerId) as CustomerLedger;
        }

        public static CustomerLedger GetByDocumentId(Int32 documentId, Session session = null)
        {
            if (session == null)
            { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }

            string criteria = "DocumentId=" + documentId.ToString();
            XPCollection CustomerLedgerList = new XPCollection(session, typeof(CustomerLedger), CriteriaOperator.Parse(criteria));
            if (CustomerLedgerList.Count == 1)
                return CustomerLedgerList[0] as CustomerLedger;
            else
                return null;
        }

        public static CustomerLedger GetByCustomerIdAndDocumentId(Int32 customerId, Int32 documentId, Session session = null)
        {
            if (session == null)
            { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }

            var op1 = new BinaryOperator("CustomerId", customerId, BinaryOperatorType.Equal);
            var op2 = new BinaryOperator("DocumentId", documentId, BinaryOperatorType.Equal);
            XPCollection CustomerLedgerList = new XPCollection(session, typeof(CustomerLedger), GroupOperator.Combine(GroupOperatorType.And, op1, op2));
            if (CustomerLedgerList.Count == 1)
                return CustomerLedgerList[0] as CustomerLedger;
            else
                return null;
        }
        public static CustomerLedger GetByVoucherDetailId(Int32 voucherDetailId, Session session = null)
        {
            if (session == null)
            { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }

            var op = new BinaryOperator("VoucherDetailId", Convert.ToInt32(voucherDetailId), BinaryOperatorType.Equal);
            XPCollection CustomerLedgerList = new XPCollection(session, typeof(CustomerLedger), op);
            if (CustomerLedgerList.Count == 1)
                return CustomerLedgerList[0] as CustomerLedger;
            else
                return null;
        }


        public static CustomerLedger GetCustomerLedgerByLastCustomerLedgerId(Int32 lastCustomerLedgerId, Session session = null)
        {
            if (session == null)
            { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }

            CustomerLedger CustomerLedger = null;
            XPCollection CustomerLedgers = new XPCollection(new Session(), typeof(CustomerLedger), CriteriaOperator.Parse("LastCustomerLedgerId=" + lastCustomerLedgerId));
            foreach (CustomerLedger item in CustomerLedgers)
                CustomerLedger = item;
            return CustomerLedger;
        }

        public ICollection GetByCustomerIdAndStartingLedgerId(Int32 CustomerId, Int32 startingCustomerLedgerId)
        {
            string criteria = "CustomerId=" + CustomerId.ToString() + " AND CustomerLedgerId > " + startingCustomerLedgerId.ToString();
            string selectQry = "Select * from CustomerLedgerView where " + criteria + " Order By CustomerLedgerId";
            ICollection LedgerList = this.Session.GetObjectsByKeyFromQuery(this.ClassInfo, true, selectQry);
            // XPCollection AccountsReceivableTradeLedgerList = new XPCollection(new Session(), typeof(AccountsReceivableTradeLedger), CriteriaOperator.Parse(criteria));
            //AccountsReceivableTradeLedgerList.Sorting.Add(new SortProperty("AccountsReceivableTradeLedgerId", DevExpress.Xpo.DB.SortingDirection.Ascending));

            return LedgerList;
        }
        public XPCollection GetByCustomerId(Int32 CustomerId)
        {
            string criteria = "CustomerId=" + CustomerId.ToString(); // + " AND CustomerLedgerId > " + startingCustomerLedgerId.ToString();
                                                                     // string selectQry = "Select * from CustomerLedger where " + criteria + " Order By CustomerLedgerId";

            XPCollection LedgerList = new XPCollection(this.Session, this.ClassInfo, CriteriaOperator.Parse(criteria));
            return LedgerList;
        }

        public static void UpdateCustomerLedgerBalance(CustomerLedger baseCustomerLedgerEntry, Session session, decimal? beginningBalance = null, bool IsDownwards = true)
        {
            if (beginningBalance != null)
            {
                baseCustomerLedgerEntry.PreviousBalance = Convert.ToDecimal(beginningBalance);
                baseCustomerLedgerEntry.CurrentBalance = baseCustomerLedgerEntry.PreviousBalance + baseCustomerLedgerEntry.Debit - baseCustomerLedgerEntry.Credit;
                //baseCustomerLedgerEntry.LastCustomerLedgerId = baselastEntry.CustomerLedgerId;
                baseCustomerLedgerEntry.Save();
                baseCustomerLedgerEntry.Reload();
            }

            //session.PurgeDeletedObjects();

            CustomerLedger lastEntry = baseCustomerLedgerEntry;
            //get reszt of the ledger entries
            ICollection customerLedgerList = baseCustomerLedgerEntry.GetByCustomerIdAndStartingLedgerId(baseCustomerLedgerEntry.CustomerId, baseCustomerLedgerEntry.CustomerLedgerId);

            if (customerLedgerList.Count > 0)
            {
                foreach (CustomerLedger custLedger in customerLedgerList)
                {
                    custLedger.PreviousBalance = lastEntry.CurrentBalance;
                    custLedger.CurrentBalance = custLedger.PreviousBalance + custLedger.Debit - custLedger.Credit;
                    custLedger.LastCustomerLedgerId = lastEntry.CustomerLedgerId;
                    custLedger.Save();
                    custLedger.Reload();
                    lastEntry = custLedger;
                }

                CustomerSubsidiaryAccount CustomerSubAccount = CustomerSubsidiaryAccount.GetByCustomerIdAndAccountId(lastEntry.CustomerId, lastEntry.AccountId, session: session);
                if (CustomerSubAccount != null)
                {
                    CustomerSubAccount.CustomerLedgerId = lastEntry.CustomerLedgerId;
                    CustomerSubAccount.Save();
                    CustomerSubAccount.Reload();
                }

                CustomerSubAccount = null;
            }

            lastEntry = null;
            baseCustomerLedgerEntry = null;
        }


        public static void UpdateCustomerLedgerBalance(CustomerLedger baseCustomerLedgerEntry, decimal? beginningBalance = null, bool IsDownwards = true)
        {
            if (beginningBalance != null)
            {
                baseCustomerLedgerEntry.PreviousBalance = Convert.ToDecimal(beginningBalance);
                baseCustomerLedgerEntry.CurrentBalance = baseCustomerLedgerEntry.PreviousBalance - baseCustomerLedgerEntry.Debit + baseCustomerLedgerEntry.Credit;
                //baseCustomerLedgerEntry.LastCustomerLedgerId = baselastEntry.CustomerLedgerId;
                baseCustomerLedgerEntry.Save();
                baseCustomerLedgerEntry.Reload();

            }
            CustomerLedger lastEntry = baseCustomerLedgerEntry;
            //get reszt of the ledger entries
            //ICollection CustomerLedgerList = baseCustomerLedgerEntry.GetByCustomerIdAndStartingLedgerId(baseCustomerLedgerEntry.CustomerId, baseCustomerLedgerEntry.CustomerLedgerId);
            XPCollection ledgerList = CustomerLedger.GetByLedgerIdAndCustomerIdAndAccountIdAndHostBranchId(ledgerId: baseCustomerLedgerEntry.CustomerLedgerId, customerId: baseCustomerLedgerEntry.CustomerId, accountId: baseCustomerLedgerEntry.AccountId, hostBranchId: (int)baseCustomerLedgerEntry.HostBranchId);
            if (ledgerList.Count > 0)
            {
                var account = ChartOfAccount.GetByAccountId(baseCustomerLedgerEntry.AccountId);
                foreach (CustomerLedger ledgerEntry in ledgerList)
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

                    ledgerEntry.LastCustomerLedgerId = lastEntry.CustomerLedgerId;
                    ledgerEntry.Save();
                    ledgerEntry.Reload();
                    lastEntry = ledgerEntry;
                }

                if (lastEntry.AccountId > 0)
                {
                    CustomerSubsidiaryAccount subAccountSettings = CustomerSubsidiaryAccount.GetByCustomerIdAndAccountId((int)lastEntry.CustomerId, (int)lastEntry.AccountId);
                    if (subAccountSettings != null)
                    {
                        subAccountSettings.CustomerLedgerId = lastEntry.CustomerLedgerId;
                        subAccountSettings.Save();
                        subAccountSettings.Reload();
                    }

                    subAccountSettings = null;
                }
                else
                {
                    Customer entity = Customer.GetByCustomerId(lastEntry.CustomerId);
                    entity.LastCustomerLedgerId = lastEntry.CustomerLedgerId;
                    entity.Save();
                    entity.Reload();
                    entity = null;
                }
            }

            lastEntry = null;
            baseCustomerLedgerEntry = null;
        }


        public static XPCollection GetByLedgerIdAndCustomerIdAndAccountIdAndHostBranchId(Int32 ledgerId, int customerId, int accountId, int hostBranchId, Session session = null)
        {
            if (session == null)
                session = new Session();

            CriteriaOperator filter1 = new BinaryOperator("CustomerLedgerId", ledgerId, BinaryOperatorType.Greater);
            CriteriaOperator filter2 = new BinaryOperator("CustomerId", customerId, BinaryOperatorType.Equal);
            CriteriaOperator filter3 = new BinaryOperator("AccountId", accountId, BinaryOperatorType.Equal);
            CriteriaOperator filter4 = new BinaryOperator("HostBranchId", hostBranchId, BinaryOperatorType.Equal);
            //, new BinaryOperator("CompoundKey1.CheckTime", dat1, BinaryOperatorType.GreaterOrEqual), new BinaryOperator("CompoundKey1.CheckTime", dat2, BinaryOperatorType.LessOrEqual));
            SortingCollection sortCollection = new SortingCollection();

            sortCollection.Add(new SortProperty("CustomerLedgerId", SortingDirection.Ascending));
            XPCollection ledgerDetailList = new XPCollection(session, typeof(CustomerLedger), GroupOperator.Combine(GroupOperatorType.And, filter1, filter2, filter3, filter4));
            return ledgerDetailList;

        }


        public static XPCollection GetByCustomerIdAndAccountIdAndHostBranchId(int customerId, int accountId, int hostBranchId, Session session = null)
        {
            if (session == null)
                session = new Session();

            //CriteriaOperator filter1 = new BinaryOperator("CustomerLedgerId", ledgerId, BinaryOperatorType.Greater);
            CriteriaOperator filter2 = new BinaryOperator("CustomerId", customerId, BinaryOperatorType.Equal);
            CriteriaOperator filter3 = new BinaryOperator("AccountId", accountId, BinaryOperatorType.Equal);
            CriteriaOperator filter4 = new BinaryOperator("HostBranchId", hostBranchId, BinaryOperatorType.Equal);
            //, new BinaryOperator("CompoundKey1.CheckTime", dat1, BinaryOperatorType.GreaterOrEqual), new BinaryOperator("CompoundKey1.CheckTime", dat2, BinaryOperatorType.LessOrEqual));
            SortingCollection sortCollection = new SortingCollection();

            sortCollection.Add(new SortProperty("CustomerLedgerId", SortingDirection.Ascending));
            XPCollection ledgerDetailList = new XPCollection(session, typeof(CustomerLedger), GroupOperator.Combine(GroupOperatorType.And, filter2, filter3, filter4));
            return ledgerDetailList;

        }


        public static void UpdateCustomerLedgerBalance(int customerId, int accountId, int hostBranchId, Session session = null)// CustomerLedger baseCustomerLedgerEntry, decimal? beginningBalance = null, bool IsDownwards = true)
        {
            if (session == null)
                session = new Session();

            CustomerLedger lastEntry = new CustomerLedger();
            lastEntry.AccountId = accountId;
            //get reszt of the ledger entries
            //ICollection CustomerLedgerList = baseCustomerLedgerEntry.GetByCustomerIdAndStartingLedgerId(baseCustomerLedgerEntry.CustomerId, baseCustomerLedgerEntry.CustomerLedgerId);
            XPCollection ledgerList = CustomerLedger.GetByCustomerIdAndAccountIdAndHostBranchId(customerId: customerId, accountId: accountId, hostBranchId: (int)hostBranchId);
            if (ledgerList.Count > 0)
            {
                var account = ChartOfAccount.GetByAccountId(accountId);
                foreach (CustomerLedger ledgerEntry in ledgerList)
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

                    ledgerEntry.LastCustomerLedgerId = lastEntry.CustomerLedgerId;
                    ledgerEntry.Save();
                    ledgerEntry.Reload();
                    lastEntry = ledgerEntry;
                }

                if (lastEntry.AccountId > 0)
                {
                    CustomerSubsidiaryAccount subAccountSettings = CustomerSubsidiaryAccount.GetByCustomerIdAndAccountId((int)lastEntry.CustomerId, (int)lastEntry.AccountId);
                    if (subAccountSettings != null)
                    {
                        subAccountSettings.CustomerLedgerId = lastEntry.CustomerLedgerId;
                        subAccountSettings.Save();
                        subAccountSettings.Reload();
                    }

                    subAccountSettings = null;
                }
                else
                {
                    Customer entity = Customer.GetByCustomerId(lastEntry.CustomerId);
                    entity.LastCustomerLedgerId = lastEntry.CustomerLedgerId;
                    entity.Save();
                    entity.Reload();
                    entity = null;
                }
            }

            lastEntry = null;
           
        }





    }


    public partial class CustomerSubsidiaryAccount
    {
        public CustomerSubsidiaryAccount Load(Int32 CustomerSubsidiaryAccountId)
        {
            return this.Session.GetObjectByKey(this.ClassInfo, CustomerSubsidiaryAccountId) as CustomerSubsidiaryAccount;

        }

        public static CustomerSubsidiaryAccount GetCustomerSubsidiaryAccountByCustomerIdAndAccountId(Customer customer, Int32 accountId, Session session = null)
        {
            if (session == null)
                 { if (XpoDefault.Session == null) session = new Session(); else session=XpoDefault.Session;}

            CustomerSubsidiaryAccount CustomerSubsidiaryAccount = null;
            XPCollection CustomerSubsidiaryAccounts = new XPCollection(new Session(), typeof(CustomerSubsidiaryAccount), CriteriaOperator.Parse("CustomerId=" + customer.CustomerId + " AND AccountId=" + accountId));
            foreach (CustomerSubsidiaryAccount item in CustomerSubsidiaryAccounts)
                CustomerSubsidiaryAccount = item;
            if (CustomerSubsidiaryAccount == null)
            {
                CustomerSubsidiaryAccount = new XPO.CustomerSubsidiaryAccount(session);
                CustomerSubsidiaryAccount.CustomerId = customer.CustomerId;
                CustomerSubsidiaryAccount.AccountId = accountId;
                CustomerSubsidiaryAccount.CustomerLedgerId = Convert.ToInt32(customer.LastCustomerLedgerId);
                CustomerSubsidiaryAccount.Save();
                CustomerSubsidiaryAccount.Reload();
            }
            return CustomerSubsidiaryAccount;
        }


        public static CustomerSubsidiaryAccount GetByCustomerIdAndAccountId(int customerId, Int32 accountId, Session session = null)
        {
            if (session == null)
                 { if (XpoDefault.Session == null) session = new Session(); else session=XpoDefault.Session;}

            CustomerSubsidiaryAccount CustomerSubsidiaryAccount = null;
            XPCollection CustomerSubsidiaryAccounts = new XPCollection(new Session(), typeof(CustomerSubsidiaryAccount), CriteriaOperator.Parse("CustomerId=" + customerId + " AND AccountId=" + accountId));
            foreach (CustomerSubsidiaryAccount item in CustomerSubsidiaryAccounts)
                CustomerSubsidiaryAccount = item;
            if (CustomerSubsidiaryAccount == null)
            {
                CustomerSubsidiaryAccount = new XPO.CustomerSubsidiaryAccount(session);
                CustomerSubsidiaryAccount.CustomerId = customerId;
                CustomerSubsidiaryAccount.AccountId = accountId;
                CustomerSubsidiaryAccount.CustomerLedgerId = 0;
                CustomerSubsidiaryAccount.Save();
                CustomerSubsidiaryAccount.Reload();
            }
            return CustomerSubsidiaryAccount;
        }

        public static int  CountCustomerSubsidiaryAccountByCustomerId(Int32 CustomerId, int accountId, Session session = null)
        {
            if (session == null)
                 { if (XpoDefault.Session == null) session = new Session(); else session=XpoDefault.Session;}

            CustomerSubsidiaryAccount CustomerSubsidiaryAccount = null;
            XPCollection CustomerSubsidiaryAccounts = new XPCollection(new Session(), typeof(CustomerSubsidiaryAccount), CriteriaOperator.Parse("CustomerId=" + CustomerId));
            foreach (CustomerSubsidiaryAccount item in CustomerSubsidiaryAccounts)
                CustomerSubsidiaryAccount = item;
            if (CustomerSubsidiaryAccount == null)
            {
                CustomerSubsidiaryAccount = new XPO.CustomerSubsidiaryAccount(session);
                CustomerSubsidiaryAccount.CustomerId = CustomerId;
                CustomerSubsidiaryAccount.CustomerLedgerId = 0;
                CustomerSubsidiaryAccount.AccountId = accountId;
                CustomerSubsidiaryAccount.Save();
                CustomerSubsidiaryAccount.Reload();
                return 1;
            }
            return CustomerSubsidiaryAccounts.Count;
        }

    }


}
