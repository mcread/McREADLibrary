using System;
using DevExpress.Xpo;
using DevExpress.Xpo.Metadata;
using DevExpress.Data.Filtering;
using System.Collections.Generic;
using System.ComponentModel;
using System.Reflection;
namespace Enterprise.Types.Generated.XPO.Coop
{

    public partial class MemberSubsidiaryAccount
    {
        
        public static MemberSubsidiaryAccount GetByMemberIdAndAccountId(Int32 MemberId, Int32 accountId, Session session = null)
        {
            if (accountId > 0)
            {
                if (session == null)
                     { if (XpoDefault.Session == null) session = new Session(); else session=XpoDefault.Session;}

                MemberSubsidiaryAccount MemberSubsidiaryAccount = null;
                XPCollection MemberSubsidiaryAccounts = new XPCollection(new Session(), typeof(MemberSubsidiaryAccount), CriteriaOperator.Parse("MemberId=" + MemberId + " AND AccountId=" + accountId));
                foreach (MemberSubsidiaryAccount item in MemberSubsidiaryAccounts)
                    MemberSubsidiaryAccount = item;
                if (MemberSubsidiaryAccount == null)
                {
                    MemberSubsidiaryAccount = new MemberSubsidiaryAccount(session);
                    MemberSubsidiaryAccount.MemberId = MemberId;
                    MemberSubsidiaryAccount.AccountId = accountId;
                    MemberSubsidiaryAccount.MemberLedgerId = 0;
                    MemberSubsidiaryAccount.Save();

                }
                return MemberSubsidiaryAccount;
            }
            else
                return null;
        }

        public static int CountMemberSubsidiaryAccountByMemberId(Int32 MemberId, int accountId, Session session = null)
        {
            if (session == null)
                 { if (XpoDefault.Session == null) session = new Session(); else session=XpoDefault.Session;}

            MemberSubsidiaryAccount MemberSubsidiaryAccount = null;
            XPCollection MemberSubsidiaryAccounts = new XPCollection(new Session(), typeof(MemberSubsidiaryAccount), CriteriaOperator.Parse("MemberId=" + MemberId));
            foreach (MemberSubsidiaryAccount item in MemberSubsidiaryAccounts)
                MemberSubsidiaryAccount = item;
            if (MemberSubsidiaryAccount == null)
            {
                MemberSubsidiaryAccount = new MemberSubsidiaryAccount(session);
                MemberSubsidiaryAccount.MemberId = MemberId;
                MemberSubsidiaryAccount.MemberLedgerId = 0;
                MemberSubsidiaryAccount.AccountId = accountId;
                MemberSubsidiaryAccount.Save();
                return 1;
            }
            return MemberSubsidiaryAccounts.Count;
        }



        public MemberSubsidiaryAccount() : base(new Session()) { }
        public MemberSubsidiaryAccount(Session session) : base(session) { }
        public override void AfterConstruction() { base.AfterConstruction(); }
    }

}
