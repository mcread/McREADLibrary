using System;
using DevExpress.Xpo;
using DevExpress.Xpo.Metadata;
using DevExpress.Data.Filtering;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Reflection;
using DevExpress.Xpo.DB;
using Enterprise.Types.GeneratedTypes.XPO;

namespace Enterprise.Types.Generated.XPO.Coop
{

    public partial class MemberLedger
    {

        public static MemberLedger GetByDocumentId(Int32 documentId, Session session = null)
        {
            if (session == null)
            { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }

            string criteria = "DocumentId=" + documentId.ToString();
            XPCollection MemberLedgerList = new XPCollection(session, typeof(MemberLedger), CriteriaOperator.Parse(criteria));
            if (MemberLedgerList.Count == 1)
                return MemberLedgerList[0] as MemberLedger;
            else
                return null;
        }


        public static MemberLedger GetByMemberIdAndDocumentId(Int32 MemberId, Int32 documentId, Session session = null)
        {
            if (session == null)
            { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }

            var op1 = new BinaryOperator("MemberId", MemberId, BinaryOperatorType.Equal);
            var op2 = new BinaryOperator("DocumentId", documentId, BinaryOperatorType.Equal);
            XPCollection MemberLedgerList = new XPCollection(session, typeof(MemberLedger), GroupOperator.Combine(GroupOperatorType.And, op1, op2));
            if (MemberLedgerList.Count == 1)
                return MemberLedgerList[0] as MemberLedger;
            else
                return null;
        }


        public static MemberLedger GetByVoucherDetailId(Int32 voucherDetailId, Session session = null)
        {
            if (session == null)
                 { if (XpoDefault.Session == null) session = new Session(); else session=XpoDefault.Session;}

            string criteria = "VoucherDetailId=" + voucherDetailId.ToString();
            XPCollection MemberLedgerList = new XPCollection(session, typeof(MemberLedger), CriteriaOperator.Parse(criteria));
            if (MemberLedgerList.Count == 1)
                return MemberLedgerList[0] as MemberLedger;
            else
                return null;
        }
        //public static MemberLedger GetByDocumentId(Int32 documentId, Session session = null)
        //{
        //    if (session == null)
        //         { if (XpoDefault.Session == null) session = new Session(); else session=XpoDefault.Session;}

        //    string criteria = "DocumentId=" + documentId.ToString();
        //    XPCollection MemberLedgerList = new XPCollection(new Session(), typeof(MemberLedger), CriteriaOperator.Parse(criteria));
        //    if (MemberLedgerList.Count > 0)
        //        return MemberLedgerList[0] as MemberLedger;
        //    return null;
        //}

        public static MemberLedger GetByMemberLedgerId(Int32 MemberLedgerId, Session session = null)
        {
            if (session == null)
                 { if (XpoDefault.Session == null) session = new Session(); else session=XpoDefault.Session;}

            return session.GetObjectByKey(typeof(MemberLedger), MemberLedgerId, true) as MemberLedger;

        }

        public static MemberLedger GetMemberLedgerByMemberLedgerIdAndAccountId(Int32 MemberLedgerId, Int32 accountId, Session session = null)
        {
            if (session == null)
                 { if (XpoDefault.Session == null) session = new Session(); else session=XpoDefault.Session;}

            MemberLedger MemberLedger = null;
            XPCollection MemberLedgers = new XPCollection(new Session(), typeof(MemberLedger), CriteriaOperator.Parse("MemberLedgerId=" + MemberLedgerId + " AND AccountId=" + accountId));
            foreach (MemberLedger item in MemberLedgers)
                MemberLedger = item;
            return MemberLedger;
        }

        public static MemberLedger GetMemberLedgerByLastMemberLedgerId(Int32 lastMemberLedgerId, Session session = null)
        {
            if (session == null)
                 { if (XpoDefault.Session == null) session = new Session(); else session=XpoDefault.Session;}

            MemberLedger MemberLedger = null;
            XPCollection MemberLedgers = new XPCollection(new Session(), typeof(MemberLedger), CriteriaOperator.Parse("LastMemberLedgerId=" + lastMemberLedgerId));
            foreach (MemberLedger item in MemberLedgers)
                MemberLedger = item;
            return MemberLedger;
        }


        public ICollection GetByMemberIdAndStartingLedgerId(Int32 MemberId, Int32 startingMemberLedgerId)
        {
            string criteria = "MemberId=" + MemberId.ToString() + " AND MemberLedgerId > " + startingMemberLedgerId.ToString();
            string selectQry = "Select * from MemberLedger where " + criteria + " Order By MemberLedgerId";
            ICollection LedgerList = this.Session.GetObjectsByKeyFromQuery(this.ClassInfo, true, selectQry);
            // XPCollection AccountsReceivableTradeLedgerList = new XPCollection(new Session(), typeof(AccountsReceivableTradeLedger), CriteriaOperator.Parse(criteria));
            //AccountsReceivableTradeLedgerList.Sorting.Add(new SortProperty("AccountsReceivableTradeLedgerId", DevExpress.Xpo.DB.SortingDirection.Ascending));

            return LedgerList;
        }

        public static void UpdateMemberLedgerBalance(MemberLedger baseMemberLedgerEntry, decimal? beginningBalance = null, bool IsDownwards = true)
        {
            if (beginningBalance != null)
            {
                baseMemberLedgerEntry.PreviousBalance = Convert.ToDecimal(beginningBalance);
                baseMemberLedgerEntry.CurrentBalance = baseMemberLedgerEntry.PreviousBalance - baseMemberLedgerEntry.Debit + baseMemberLedgerEntry.Credit;
                //baseMemberLedgerEntry.LastMemberLedgerId = baselastEntry.MemberLedgerId;
                baseMemberLedgerEntry.Save();

            }
            MemberLedger lastEntry = baseMemberLedgerEntry;
            //get reszt of the ledger entries
            ICollection MemberLedgerList = baseMemberLedgerEntry.GetByMemberIdAndStartingLedgerId(baseMemberLedgerEntry.MemberId, baseMemberLedgerEntry.MemberLedgerId);

            if (MemberLedgerList.Count > 0)
            {
                foreach (MemberLedger memberLedger in MemberLedgerList)
                {
                    memberLedger.PreviousBalance = lastEntry.CurrentBalance;
                    memberLedger.CurrentBalance = memberLedger.PreviousBalance - memberLedger.Debit + memberLedger.Credit;
                    memberLedger.LastMemberLedgerId = lastEntry.MemberLedgerId;
                    memberLedger.Save();
                    lastEntry = memberLedger;
                }

                if (lastEntry.AccountId > 0)
                {
                    MemberSubsidiaryAccount MemberSubAccount = MemberSubsidiaryAccount.GetByMemberIdAndAccountId((int)lastEntry.MemberId, (int)lastEntry.AccountId);
                    if (MemberSubAccount != null)
                    {
                        MemberSubAccount.MemberLedgerId = lastEntry.MemberLedgerId;
                        MemberSubAccount.Save();
                    }

                    MemberSubAccount = null;
                }
                else
                {
                    Member member = Member.GetByMemberId(lastEntry.MemberId);
                    member.LastMemberLedgerId = lastEntry.MemberLedgerId;
                    member.Save();
                    member = null;
                }
            }

            lastEntry = null;
            baseMemberLedgerEntry = null;
        }


        public static void UpdateMemberLedgerBalance(MemberLedger baseMemberLedgerEntry, Session session, decimal? beginningBalance = null, bool IsDownwards = true)
        {
            if (beginningBalance != null)
            {
                baseMemberLedgerEntry.PreviousBalance = Convert.ToDecimal(beginningBalance);
                baseMemberLedgerEntry.CurrentBalance = baseMemberLedgerEntry.PreviousBalance + baseMemberLedgerEntry.Debit - baseMemberLedgerEntry.Credit;
                //baseMemberLedgerEntry.LastMemberLedgerId = baselastEntry.MemberLedgerId;
                baseMemberLedgerEntry.Save();
            }

            MemberLedger lastEntry = baseMemberLedgerEntry;
            //get reszt of the ledger entries
            ICollection customerLedgerList = baseMemberLedgerEntry.GetByMemberIdAndStartingLedgerId(baseMemberLedgerEntry.MemberId, baseMemberLedgerEntry.MemberLedgerId);

            if (customerLedgerList.Count > 0)
            {
                foreach (MemberLedger custLedger in customerLedgerList)
                {
                    custLedger.PreviousBalance = lastEntry.CurrentBalance;
                    custLedger.CurrentBalance = custLedger.PreviousBalance + custLedger.Debit - custLedger.Credit;
                    custLedger.LastMemberLedgerId = lastEntry.MemberLedgerId;
                    custLedger.Save();
                    lastEntry = custLedger;
                }

                MemberSubsidiaryAccount MemberSubAccount = MemberSubsidiaryAccount.GetByMemberIdAndAccountId(lastEntry.MemberId, lastEntry.AccountId, session: session);
                if (MemberSubAccount != null)
                {
                    MemberSubAccount.MemberLedgerId = lastEntry.MemberLedgerId;
                    MemberSubAccount.Save();
                }

                MemberSubAccount = null;
            }

            lastEntry = null;
            baseMemberLedgerEntry = null;
        }


        public static XPCollection GetByMemberIdAndAccountIdAndHostBranchId(int memberId, int accountId, int hostBranchId, Session session = null)
        {
            if (session == null)
                session = new Session();

            //CriteriaOperator filter1 = new BinaryOperator("MemberLedgerId", ledgerId, BinaryOperatorType.Greater);
            CriteriaOperator filter2 = new BinaryOperator("MemberId", memberId, BinaryOperatorType.Equal);
            CriteriaOperator filter3 = new BinaryOperator("AccountId", accountId, BinaryOperatorType.Equal);
            CriteriaOperator filter4 = new BinaryOperator("HostBranchId", hostBranchId, BinaryOperatorType.Equal);
            //, new BinaryOperator("CompoundKey1.CheckTime", dat1, BinaryOperatorType.GreaterOrEqual), new BinaryOperator("CompoundKey1.CheckTime", dat2, BinaryOperatorType.LessOrEqual));
            SortingCollection sortCollection = new SortingCollection();

            sortCollection.Add(new SortProperty("MemberLedgerId", SortingDirection.Ascending));
            XPCollection ledgerDetailList = new XPCollection(session, typeof(MemberLedger), GroupOperator.Combine(GroupOperatorType.And, filter2, filter3, filter4));
            return ledgerDetailList;

        }


        public static void UpdateMemberLedgerBalance(int memberId, int accountId, int hostBranchId, Session session = null)// MemberLedger baseMemberLedgerEntry, decimal? beginningBalance = null, bool IsDownwards = true)
        {
            if (session == null)
                session = new Session();

            MemberLedger lastEntry = new MemberLedger();
            lastEntry.AccountId = accountId;
            //get reszt of the ledger entries
            //ICollection MemberLedgerList = baseMemberLedgerEntry.GetByMemberIdAndStartingLedgerId(baseMemberLedgerEntry.MemberId, baseMemberLedgerEntry.MemberLedgerId);
            XPCollection ledgerList = MemberLedger.GetByMemberIdAndAccountIdAndHostBranchId(memberId: memberId, accountId: accountId, hostBranchId: (int)hostBranchId);
            if (ledgerList.Count > 0)
            {
                var account = ChartOfAccount.GetByAccountId(accountId);
                foreach (MemberLedger ledgerEntry in ledgerList)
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

                    ledgerEntry.LastMemberLedgerId = lastEntry.MemberLedgerId;
                    ledgerEntry.Save();
                    ledgerEntry.Reload();
                    lastEntry = ledgerEntry;
                }

                if (lastEntry.AccountId > 0)
                {
                    MemberSubsidiaryAccount subAccountSettings = MemberSubsidiaryAccount.GetByMemberIdAndAccountId((int)lastEntry.MemberId, (int)lastEntry.AccountId);
                    if (subAccountSettings != null)
                    {
                        subAccountSettings.MemberLedgerId = lastEntry.MemberLedgerId;
                        subAccountSettings.Save();
                        subAccountSettings.Reload();
                    }

                    subAccountSettings = null;
                }
                else
                {
                    Member entity = Member.GetByMemberId(lastEntry.MemberId);
                    entity.LastMemberLedgerId = lastEntry.MemberLedgerId;
                    entity.Save();
                    entity.Reload();
                    entity = null;
                }
            }

            lastEntry = null;

        }




        public MemberLedger() : base(new Session()) { }
        public MemberLedger(Session session) : base(session) { }
        public override void AfterConstruction() { base.AfterConstruction(); }
    }

}
