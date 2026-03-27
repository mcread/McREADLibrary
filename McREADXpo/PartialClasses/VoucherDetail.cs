using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using DevExpress.Xpo ;
using DevExpress.Data.Filtering ;
using System.Collections;
using DevExpress.Xpo.DB;
using System.Runtime.CompilerServices;

namespace Enterprise.Types.GeneratedTypes.XPO
{
    public partial class VoucherDetail : IEntityReadOnly
    {
        public VoucherDetail Load(Int32 id)
        {
            return this.Session.GetObjectByKey(this.ClassInfo, id, true) as VoucherDetail;
        }

    public static VoucherDetail GetByVoucherDetailId(Int32 id, Session session=null)
        {
            if (session == null)
                 { if (XpoDefault.Session == null) session = new Session(); else session=XpoDefault.Session;}

            return session.GetObjectByKey(typeof(VoucherDetail), id, true) as VoucherDetail;
        }

        public void ChangeDebitAmount(decimal newAmount)
        {
            this.Debit = newAmount;
            this.Save();
        }

        public void ChangeCreditAmount(decimal newAmount)
        {
            this.Credit = newAmount;
            this.Save();
        }

        public static XPCollection GetByVoucherId(Int32 VoucherId, Session session = null)
        {
            if (session == null)
                session = new Session();

            string criteria = "VoucherId=" + VoucherId.ToString() + " AND IsCancelled=0";

            XPCollection VoucherDetailList = new XPCollection(session, typeof(VoucherDetail), CriteriaOperator.Parse(criteria));

            return VoucherDetailList; 

        }

        public static bool IsDebitEqualsCredit(Int32 VoucherId, out string accountDetails, Session session = null)
        {
          
            decimal totalDebit = 0;
            decimal totalCredit = 0;
            accountDetails = "";
            if (session == null)
                session = new Session();

            string criteria = "VoucherId=" + VoucherId.ToString() + " AND IsCancelled=0";

            XPCollection VoucherDetailList = new XPCollection(session, typeof(VoucherDetail), CriteriaOperator.Parse(criteria));
            foreach (VoucherDetail vDtl in VoucherDetailList)
            {
                var account = ChartOfAccount.GetByAccountId(vDtl.AccountId, session: session);
                if (vDtl.Debit > 0)
                {
                    accountDetails += $"Debit: {string.Format("{0:N2}",vDtl.Debit)} ({account.AccountName})\n";
                    totalDebit += vDtl.Debit;
                }
                if (vDtl.Credit > 0)
                {
                    accountDetails += $"Credit: {string.Format("{0:N2}", vDtl.Credit)} ({account.AccountName})\n";
                    totalCredit += vDtl.Credit;
                }
            }
            accountDetails += $"Total Debit: {string.Format("{0:N2}",totalDebit)}, Total Credit: {string.Format("{0:N2}",totalCredit)}\n";
            VoucherDetailList = null;
            return totalDebit == totalCredit;

        }



        public static SelectedData GetByAccountsPayableId(Int32 accountsPayableId,string docCode, Session session = null)
        {
            if (session == null)
                session = new Session();
            string strSQL = "Select * from VoucherDetail inner join VoucherHeader on VoucherHeader.VoucherId=VoucherDetail.VoucherId INNER Join DocumentLog ON VoucherHeader.DocumentId=DocumentLog.DocumentId";
            string criteria = "AccountsPayableId=" + accountsPayableId.ToString() + " AND VoucherHeader.IsCancelled=0 and DocumentLog.DocCode='" + docCode+"'";
            strSQL += " WHERE " + criteria;
          return session.ExecuteQuery(strSQL);
          

        }
        public VoucherDetail  GetByVoucherHeaderIdAndAccountId(Int32 VoucherId,int AccountId)
        {
            VoucherDetail voucherDetail=null;
            string criteria = "VoucherId=" + VoucherId.ToString() + " And AccountId=" + AccountId.ToString();

            XPCollection VoucherDetailList = new XPCollection(new Session(), typeof(VoucherDetail), CriteriaOperator.Parse(criteria));

            foreach (VoucherDetail item in VoucherDetailList)
            {
                voucherDetail = item ;
            }

            return voucherDetail;


        }

        public VoucherDetail GetByCreditSideAccountsByVoucherHeaderIdAndCreditAmount(Int32 VoucherId, decimal CreditAmount)
        {
            VoucherDetail voucherDetail = null;
            string criteria = "VoucherId=" + VoucherId.ToString() + " And Credit=" + CreditAmount.ToString();

            XPCollection VoucherDetailList = new XPCollection(new Session(), typeof(VoucherDetail), CriteriaOperator.Parse(criteria));

            foreach (VoucherDetail item in VoucherDetailList)
            {
                voucherDetail = item;
            }

            return voucherDetail;
        }

        public static bool IsCancellable(int voucherId, decimal testAmount, Session session = null)
        {
            if (session == null)
                session = new Session();

            decimal totalDebit = 0;
            decimal totalCredit = 0;
            var xpVdtl = VoucherDetail.GetByVoucherId(voucherId, session: session);
            foreach (VoucherDetail vdtl in xpVdtl)
            {
                totalDebit += Convert.ToDecimal(vdtl.Debit);
                totalCredit += Convert.ToDecimal(vdtl.Credit);
            }

            if (totalDebit == totalCredit)
                if (totalDebit == testAmount)
                    return true;

            return false;


        }

        public static bool IsSameAccountInfo(VoucherDetail voucherDetail, VoucherDetail accountToCompare)
        {
            bool isSameAccountInfo = false;

            if (voucherDetail.AccountId == accountToCompare.AccountId)
                if (voucherDetail.AccountsPayableId == accountToCompare.AccountsPayableId)
                    if (voucherDetail.AccountsPayableNonTradeId == accountToCompare.AccountsPayableNonTradeId)
                        if (voucherDetail.AccountsReceivableId == accountToCompare.AccountsReceivableId)
                            if (voucherDetail.AccountsReceivableNonTradeId == accountToCompare.AccountsReceivableNonTradeId)
                                if (voucherDetail.ProviderId == accountToCompare.ProviderId)
                                    if (voucherDetail.CustomerId == accountToCompare.CustomerId)
                                        if (voucherDetail.ContactId == accountToCompare.ContactId)
                                            if (voucherDetail.PersonnelId == accountToCompare.PersonnelId)
                                                if (voucherDetail.MemberId == accountToCompare.MemberId)
                                                    if (voucherDetail.ClientId == accountToCompare.ClientId)
                                                        if (voucherDetail.BranchId == accountToCompare.BranchId)
                                                            if (voucherDetail.SubsidiaryAccountId == accountToCompare.SubsidiaryAccountId)
                                                                if (voucherDetail.DepartmentId == accountToCompare.DepartmentId)
                                                                    if (voucherDetail.DivisionId == accountToCompare.DivisionId)
                                                                        if (voucherDetail.SectionId == accountToCompare.SectionId)
                                                                        {
                                                                            isSameAccountInfo = true;
                                                                        }
            return isSameAccountInfo;
        }
    }
}
