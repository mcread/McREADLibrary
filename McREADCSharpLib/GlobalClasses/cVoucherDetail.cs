using System;

namespace McREAD.GlobalClasses
{

    public class cVoucherDetail : IVoucherDetail
    {
        public int VoucherDetailId
        {
            get;
            set;
        }
        public int VoucherId
        {
            get;
            set;
        }
        public int AccountId
        {
            get;
            set;
        }
        public DateTime TransactionDate
        {
            get;
            set;
        }
        public decimal Debit
        {
            get;
            set;
        }
        public decimal Credit
        {
            get;
            set;
        }

        public decimal PreviousDebit
        {
            get;
            set;
        }
        public decimal PreviousCredit
        {
            get;
            set;
        }

        public int? CustomerId
        {
            get;
            set;
        }
        public int? ProviderId
        {
            get;
            set;
        }
        public int? PersonnelId
        {
            get;
            set;
        }
        public int? ContactId
        {
            get;
            set;
        }

        public int? MemberId
        {
            get;
            set;
        }

        public int? ClientId
        {
            get;
            set;
        }


        public int? BranchId
        {
            get;
            set;
        }

        public int? SubsidiaryAccountId
        {
            get;
            set;
        }

        public int? AccountsPayableNonTradeId
        {
            get;
            set;
        }

        public int? AccountsReceivableNonTradeId
        {
            get;
            set;
        }

        public int? AccountsPayableId
        {
            get;
            set;
        }

        public int? AccountsReceivableId
        {
            get;
            set;
        }

        public int? PurchaseRequestId
        {
            get;
            set;
        }

        public int? DepartmentId
        {
            get;
            set;
        }

        public int? DivisionId
        {
            get;
            set;
        }
        public int? SectionId
        {
            get;
            set;
        }
        public bool IsCancelled
        {
            get;
            set;
        }

        public string Remarks
        {
            get;
            set;
        }

        public int? AccountsPayableConfigId
        {
            get;
            set;
        }

        public int? AccountsReceivableConfigId
        {
            get;
            set;
        }

        public int? LedgerId
        {
            get;
            set;
        }

        public int? CostCenterId
        {
            get;
            set;
        }

        public string AdditionalInfo
        {
            get;
            set;
        }

        public bool IsToBeCancelled
        {
            get;
            set;
        }

        public bool IsDuplicateOf(cVoucherDetail other)
        {
            if (other == null) return false;

            return AccountId == other.AccountId &&
                  // TransactionDate == other.TransactionDate &&
                   PreviousCredit == other.PreviousCredit &&
                   PreviousDebit == other.PreviousDebit &&
                   Debit == other.Debit &&
                   Credit == other.Credit &&
                   CustomerId == other.CustomerId &&
                   ProviderId == other.ProviderId &&
                   PersonnelId == other.PersonnelId &&
                   ContactId == other.ContactId &&
                   MemberId == other.MemberId &&
                   ClientId == other.ClientId &&
                   BranchId == other.BranchId &&
                   SubsidiaryAccountId == other.SubsidiaryAccountId &&
                   AccountsPayableNonTradeId == other.AccountsPayableNonTradeId &&
                   AccountsReceivableNonTradeId == other.AccountsReceivableNonTradeId &&
                   AccountsPayableId == other.AccountsPayableId &&
                   AccountsReceivableId == other.AccountsReceivableId &&
                   PurchaseRequestId == other.PurchaseRequestId &&
                   DepartmentId == other.DepartmentId &&
                   DivisionId == other.DivisionId &&
                   SectionId == other.SectionId &&
                   //Remarks == other.Remarks &&
                   //LedgerId == other.LedgerId &&
                   AdditionalInfo == other.AdditionalInfo;
        }

        public bool IsAccountAndEntityExist(cVoucherDetail other)
        {
            if (other == null) return false;

            return AccountId == other.AccountId &&
                   // TransactionDate == other.TransactionDate &&
                   //PreviousCredit == other.PreviousCredit &&
                   //PreviousDebit == other.PreviousDebit &&
                   //Debit == other.Debit &&
                   //Credit == other.Credit &&
                   CustomerId == other.CustomerId &&
                   ProviderId == other.ProviderId &&
                   PersonnelId == other.PersonnelId &&
                   ContactId == other.ContactId &&
                   MemberId == other.MemberId &&
                   ClientId == other.ClientId &&
                   BranchId == other.BranchId &&
                   SubsidiaryAccountId == other.SubsidiaryAccountId &&
                 //AccountsPayableNonTradeId == other.AccountsPayableNonTradeId &&
                 //AccountsReceivableNonTradeId == other.AccountsReceivableNonTradeId &&
                 //AccountsPayableId == other.AccountsPayableId &&
                 //AccountsReceivableId == other.AccountsReceivableId &&
                 //AccountsPayableConfigId == other.AccountsPayableConfigId &&
                 //AccountsReceivableConfigId == other.AccountsReceivableConfigId &&
                  // PurchaseRequestId == other.PurchaseRequestId &&
                   DepartmentId == other.DepartmentId &&
                   DivisionId == other.DivisionId &&
                   SectionId == other.SectionId; //&&
                   //Remarks == other.Remarks &&
                   //LedgerId == other.LedgerId &&
                   //AdditionalInfo == other.AdditionalInfo;
        }



        public bool HasSameCoreValues(cVoucherDetail other)
        {
            if (other == null) return false;

            // Check only the most critical properties for duplicates
            return AccountId == other.AccountId; //&&
                  // TransactionDate.Date == other.TransactionDate.Date &&
                   //Debit == other.Debit &&
                   //Credit == other.Credit &&
                   //Remarks == other.Remarks;
        }

    }





}
