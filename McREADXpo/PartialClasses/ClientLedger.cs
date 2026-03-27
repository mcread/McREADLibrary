using DevExpress.Data.Filtering;
using DevExpress.Xpo;
using DevExpress.Xpo.DB;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Enterprise.Types.GeneratedTypes.XPO
{

    public partial class ClientLedger
    {
        public ClientLedger Load(Int32 ClientLedgerId)
        {
            return this.Session.GetObjectByKey(this.ClassInfo, ClientLedgerId) as ClientLedger;

        }
        public static ClientLedger GetByClientLedgerId(Int32 ClientLedgerId, Session session = null)
        {
            if (session == null)
            { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }
            return session.GetObjectByKey(typeof(ClientLedger), ClientLedgerId) as ClientLedger;
        }

        public static ClientLedger GetByDocumentId(Int32 documentId, Session session = null)
        {
            if (session == null)
            { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }

            string criteria = "DocumentId=" + documentId.ToString();
            XPCollection ClientLedgerList = new XPCollection(session, typeof(ClientLedger), CriteriaOperator.Parse(criteria));
            if (ClientLedgerList.Count == 1)
                return ClientLedgerList[0] as ClientLedger;
            else
                return null;
        }

        public static ClientLedger GetByClientIdAndDocumentId(Int32 ClientId, Int32 documentId, Session session = null)
        {
            if (session == null)
            { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }

            var op1 = new BinaryOperator("ClientId", ClientId, BinaryOperatorType.Equal);
            var op2 = new BinaryOperator("DocumentId", documentId, BinaryOperatorType.Equal);
            XPCollection ClientLedgerList = new XPCollection(session, typeof(ClientLedger), GroupOperator.Combine(GroupOperatorType.And, op1, op2));
            if (ClientLedgerList.Count == 1)
                return ClientLedgerList[0] as ClientLedger;
            else
                return null;
        }
        public static ClientLedger GetByVoucherDetailId(Int32 voucherDetailId, Session session = null)
        {
            if (session == null)
            { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }

            var op = new BinaryOperator("VoucherDetailId", Convert.ToInt32(voucherDetailId), BinaryOperatorType.Equal);
            XPCollection ClientLedgerList = new XPCollection(session, typeof(ClientLedger), op);
            if (ClientLedgerList.Count == 1)
                return ClientLedgerList[0] as ClientLedger;
            else
                return null;
        }


        public static ClientLedger GetClientLedgerByLastClientLedgerId(Int32 lastClientLedgerId, Session session = null)
        {
            if (session == null)
            { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }

            ClientLedger ClientLedger = null;
            XPCollection ClientLedgers = new XPCollection(new Session(), typeof(ClientLedger), CriteriaOperator.Parse("LastClientLedgerId=" + lastClientLedgerId));
            foreach (ClientLedger item in ClientLedgers)
                ClientLedger = item;
            return ClientLedger;
        }

        public ICollection GetByClientIdAndStartingLedgerId(Int32 ClientId, Int32 startingClientLedgerId)
        {
            string criteria = "ClientId=" + ClientId.ToString() + " AND ClientLedgerId > " + startingClientLedgerId.ToString();
            string selectQry = "Select * from ClientLedger where " + criteria + " Order By ClientLedgerId";
            ICollection LedgerList = this.Session.GetObjectsByKeyFromQuery(this.ClassInfo, true, selectQry);
            // XPCollection AccountsReceivableTradeLedgerList = new XPCollection(new Session(), typeof(AccountsReceivableTradeLedger), CriteriaOperator.Parse(criteria));
            //AccountsReceivableTradeLedgerList.Sorting.Add(new SortProperty("AccountsReceivableTradeLedgerId", DevExpress.Xpo.DB.SortingDirection.Ascending));

            return LedgerList;
        }
        public XPCollection GetByClientId(Int32 ClientId)
        {
            string criteria = "ClientId=" + ClientId.ToString(); // + " AND ClientLedgerId > " + startingClientLedgerId.ToString();
                                                                     // string selectQry = "Select * from ClientLedger where " + criteria + " Order By ClientLedgerId";

            XPCollection LedgerList = new XPCollection(this.Session, this.ClassInfo, CriteriaOperator.Parse(criteria));
            return LedgerList;
        }

        public static void UpdateClientLedgerBalance(ClientLedger baseClientLedgerEntry, Session session, decimal? beginningBalance = null, bool IsDownwards = true)
        {
            if (beginningBalance != null)
            {
                baseClientLedgerEntry.PreviousBalance = Convert.ToDecimal(beginningBalance);
                baseClientLedgerEntry.CurrentBalance = baseClientLedgerEntry.PreviousBalance + baseClientLedgerEntry.Debit - baseClientLedgerEntry.Credit;
                //baseClientLedgerEntry.LastClientLedgerId = baselastEntry.ClientLedgerId;
                baseClientLedgerEntry.Save();
            }

            ClientLedger lastEntry = baseClientLedgerEntry;
            //get reszt of the ledger entries
            ICollection ClientLedgerList = baseClientLedgerEntry.GetByClientIdAndStartingLedgerId(baseClientLedgerEntry.ClientId, baseClientLedgerEntry.ClientLedgerId);

            if (ClientLedgerList.Count > 0)
            {
                foreach (ClientLedger clientLedger in ClientLedgerList)
                {
                    clientLedger.PreviousBalance = lastEntry.CurrentBalance;
                    clientLedger.CurrentBalance = clientLedger.PreviousBalance + clientLedger.Debit - clientLedger.Credit;
                    clientLedger.LastClientLedgerId = lastEntry.ClientLedgerId;
                    clientLedger.Save();
                    lastEntry = clientLedger;
                }

                ClientSubsidiaryAccount ClientSubAccount = ClientSubsidiaryAccount.GetByClientIdAndAccountId(lastEntry.ClientId, lastEntry.AccountId, session: session);
                if (ClientSubAccount != null)
                {
                    ClientSubAccount.ClientLedgerId = lastEntry.ClientLedgerId;
                    ClientSubAccount.Save();
                }

                ClientSubAccount = null;
            }

            lastEntry = null;
            baseClientLedgerEntry = null;
        }



        public static void UpdateClientLedgerBalance(ClientLedger baseClientLedgerEntry, decimal? beginningBalance = null, bool IsDownwards = true)
        {
            if (beginningBalance != null)
            {
                baseClientLedgerEntry.PreviousBalance = Convert.ToDecimal(beginningBalance);
                baseClientLedgerEntry.CurrentBalance = baseClientLedgerEntry.PreviousBalance - baseClientLedgerEntry.Debit + baseClientLedgerEntry.Credit;
                //baseClientLedgerEntry.LastClientLedgerId = baselastEntry.ClientLedgerId;
                baseClientLedgerEntry.Save();
                baseClientLedgerEntry.Reload();

            }
            ClientLedger lastEntry = baseClientLedgerEntry;
            //get reszt of the ledger entries
            //ICollection ClientLedgerList = baseClientLedgerEntry.GetByClientIdAndStartingLedgerId(baseClientLedgerEntry.ClientId, baseClientLedgerEntry.ClientLedgerId);
            XPCollection ledgerList = ClientLedger.GetByLedgerIdAndClientIdAndAccountIdAndHostClientId(ledgerId: baseClientLedgerEntry.ClientLedgerId, branchId: baseClientLedgerEntry.ClientId, accountId: baseClientLedgerEntry.AccountId, hostClientId: (int)baseClientLedgerEntry.HostBranchId);
            if (ledgerList.Count > 0)
            {
                var account = ChartOfAccount.GetByAccountId(baseClientLedgerEntry.AccountId);
                foreach (ClientLedger ledgerEntry in ledgerList)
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

                    ledgerEntry.LastClientLedgerId = lastEntry.ClientLedgerId;
                    ledgerEntry.Save();
                    ledgerEntry.Reload();
                    lastEntry = ledgerEntry;
                }

                if (lastEntry.AccountId > 0)
                {
                    ClientSubsidiaryAccount subAccountSettings = ClientSubsidiaryAccount.GetByClientIdAndAccountId((int)lastEntry.ClientId, (int)lastEntry.AccountId);
                    if (subAccountSettings != null)
                    {
                        subAccountSettings.ClientLedgerId = lastEntry.ClientLedgerId;
                        subAccountSettings.Save();
                        subAccountSettings.Reload();
                    }

                    subAccountSettings = null;
                }
                else
                {
                    Client entity = Client.GetByClientId(lastEntry.ClientId);
                    entity.LastClientLedgerId = lastEntry.ClientLedgerId;
                    entity.Save();
                    entity.Reload();
                    entity = null;
                }
            }

            lastEntry = null;
            baseClientLedgerEntry = null;
        }


        public static XPCollection GetByLedgerIdAndClientIdAndAccountIdAndHostClientId(Int32 ledgerId, int branchId, int accountId, int hostClientId, Session session = null)
        {
            if (session == null)
                session = new Session();

            CriteriaOperator filter1 = new BinaryOperator("ClientLedgerId", ledgerId, BinaryOperatorType.Greater);
            CriteriaOperator filter2 = new BinaryOperator("ClientId", branchId, BinaryOperatorType.Equal);
            CriteriaOperator filter3 = new BinaryOperator("AccountId", accountId, BinaryOperatorType.Equal);
            CriteriaOperator filter4 = new BinaryOperator("HostClientId", hostClientId, BinaryOperatorType.Equal);
            //, new BinaryOperator("CompoundKey1.CheckTime", dat1, BinaryOperatorType.GreaterOrEqual), new BinaryOperator("CompoundKey1.CheckTime", dat2, BinaryOperatorType.LessOrEqual));
            SortingCollection sortCollection = new SortingCollection();

            sortCollection.Add(new SortProperty("ClientLedgerId", SortingDirection.Ascending));
            XPCollection ledgerDetailList = new XPCollection(session, typeof(ClientLedger), GroupOperator.Combine(GroupOperatorType.And, filter1, filter2, filter3, filter4));
            return ledgerDetailList;

        }



        public static XPCollection GetByClientIdAndAccountIdAndHostBranchId(int clientId, int accountId, int hostBranchId, Session session = null)
        {
            if (session == null)
                session = new Session();

            //CriteriaOperator filter1 = new BinaryOperator("ClientLedgerId", ledgerId, BinaryOperatorType.Greater);
            CriteriaOperator filter2 = new BinaryOperator("ClientId", clientId, BinaryOperatorType.Equal);
            CriteriaOperator filter3 = new BinaryOperator("AccountId", accountId, BinaryOperatorType.Equal);
            CriteriaOperator filter4 = new BinaryOperator("HostBranchId", hostBranchId, BinaryOperatorType.Equal);
            //, new BinaryOperator("CompoundKey1.CheckTime", dat1, BinaryOperatorType.GreaterOrEqual), new BinaryOperator("CompoundKey1.CheckTime", dat2, BinaryOperatorType.LessOrEqual));
            SortingCollection sortCollection = new SortingCollection();

            sortCollection.Add(new SortProperty("ClientLedgerId", SortingDirection.Ascending));
            XPCollection ledgerDetailList = new XPCollection(session, typeof(ClientLedger), GroupOperator.Combine(GroupOperatorType.And, filter2, filter3, filter4));
            return ledgerDetailList;

        }


        public static void UpdateClientLedgerBalance(int clientId, int accountId, int hostBranchId, Session session = null)// ClientLedger baseClientLedgerEntry, decimal? beginningBalance = null, bool IsDownwards = true)
        {
            if (session == null)
                session = new Session();

            ClientLedger lastEntry = new ClientLedger();
            lastEntry.AccountId = accountId;
            //get reszt of the ledger entries
            //ICollection ClientLedgerList = baseClientLedgerEntry.GetByClientIdAndStartingLedgerId(baseClientLedgerEntry.ClientId, baseClientLedgerEntry.ClientLedgerId);
            XPCollection ledgerList = ClientLedger.GetByClientIdAndAccountIdAndHostBranchId(clientId: clientId, accountId: accountId, hostBranchId: (int)hostBranchId);
            if (ledgerList.Count > 0)
            {
                var account = ChartOfAccount.GetByAccountId(accountId);
                foreach (ClientLedger ledgerEntry in ledgerList)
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

                    ledgerEntry.LastClientLedgerId = lastEntry.ClientLedgerId;
                    ledgerEntry.Save();
                    ledgerEntry.Reload();
                    lastEntry = ledgerEntry;
                }

                if (lastEntry.AccountId > 0)
                {
                    ClientSubsidiaryAccount subAccountSettings = ClientSubsidiaryAccount.GetByClientIdAndAccountId((int)lastEntry.ClientId, (int)lastEntry.AccountId);
                    if (subAccountSettings != null)
                    {
                        subAccountSettings.ClientLedgerId = lastEntry.ClientLedgerId;
                        subAccountSettings.Save();
                        subAccountSettings.Reload();
                    }

                    subAccountSettings = null;
                }
                else
                {
                    Client entity = Client.GetByClientId(lastEntry.ClientId);
                    entity.LastClientLedgerId = lastEntry.ClientLedgerId;
                    entity.Save();
                    entity.Reload();
                    entity = null;
                }
            }

            lastEntry = null;

        }






    }


    public partial class ClientSubsidiaryAccount
    {
      
        public static ClientSubsidiaryAccount GetClientSubsidiaryAccountByClientIdAndAccountId(Client Client, Int32 accountId, Session session = null)
        {
            if (session == null)
            { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }

            ClientSubsidiaryAccount ClientSubsidiaryAccount = null;
            XPCollection ClientSubsidiaryAccounts = new XPCollection(new Session(), typeof(ClientSubsidiaryAccount), CriteriaOperator.Parse("ClientId=" + Client.ClientId + " AND AccountId=" + accountId));
            foreach (ClientSubsidiaryAccount item in ClientSubsidiaryAccounts)
                ClientSubsidiaryAccount = item;
            if (ClientSubsidiaryAccount == null)
            {
                ClientSubsidiaryAccount = new XPO.ClientSubsidiaryAccount(session);
                ClientSubsidiaryAccount.ClientId = Client.ClientId;
                ClientSubsidiaryAccount.AccountId = accountId;
                ClientSubsidiaryAccount.ClientLedgerId = Convert.ToInt32(Client.LastClientLedgerId);
                ClientSubsidiaryAccount.Save();
            }
            return ClientSubsidiaryAccount;
        }


        public static ClientSubsidiaryAccount GetByClientIdAndAccountId(int ClientId, Int32 accountId, Session session = null)
        {
            if (session == null)
            { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }

            ClientSubsidiaryAccount ClientSubsidiaryAccount = null;
            XPCollection ClientSubsidiaryAccounts = new XPCollection(new Session(), typeof(ClientSubsidiaryAccount), CriteriaOperator.Parse("ClientId=" + ClientId + " AND AccountId=" + accountId));
            foreach (ClientSubsidiaryAccount item in ClientSubsidiaryAccounts)
                ClientSubsidiaryAccount = item;
            if (ClientSubsidiaryAccount == null)
            {
                ClientSubsidiaryAccount = new XPO.ClientSubsidiaryAccount(session);
                ClientSubsidiaryAccount.ClientId = ClientId;
                ClientSubsidiaryAccount.AccountId = accountId;
                ClientSubsidiaryAccount.ClientLedgerId = 0;
                ClientSubsidiaryAccount.Save();
            }
            return ClientSubsidiaryAccount;
        }

        public static int CountClientSubsidiaryAccountByClientId(Int32 ClientId, int accountId, Session session = null)
        {
            if (session == null)
            { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }

            ClientSubsidiaryAccount ClientSubsidiaryAccount = null;
            XPCollection ClientSubsidiaryAccounts = new XPCollection(new Session(), typeof(ClientSubsidiaryAccount), CriteriaOperator.Parse("ClientId=" + ClientId));
            foreach (ClientSubsidiaryAccount item in ClientSubsidiaryAccounts)
                ClientSubsidiaryAccount = item;
            if (ClientSubsidiaryAccount == null)
            {
                ClientSubsidiaryAccount = new XPO.ClientSubsidiaryAccount(session);
                ClientSubsidiaryAccount.ClientId = ClientId;
                ClientSubsidiaryAccount.ClientLedgerId = 0;
                ClientSubsidiaryAccount.AccountId = accountId;
                ClientSubsidiaryAccount.Save();
                return 1;
            }
            return ClientSubsidiaryAccounts.Count;
        }

    }


}
