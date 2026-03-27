using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace McREAD.GlobalClasses
{

    public interface IVoucherDetail : IEntityReadOnly, IVoucherDetailReadOnly
    {
        new int VoucherDetailId
        {
            get; set;
        }
        new int VoucherId
        {
            get; set;

        }
        new int AccountId
        {
            get; set;

        }
        new DateTime TransactionDate
        {
            get; set;

        }
        new decimal Debit
        {
            get; set;

        }
        new decimal Credit
        {
            get; set;

        }

        new decimal PreviousDebit
        {
            get; set;

        }
        new decimal PreviousCredit
        {
            get; set;

        }

        //int? CustomerId
        //{
        //    get; set;

        //}
        //int? ProviderId
        //{
        //    get; set;

        //}
        //int? PersonnelId
        //{
        //    get; set;

        //}
        //int? ContactId
        //{
        //    get; set;

        //}

        //int? MemberId
        //{
        //    get; set;

        //}

        //int? ClientId
        //{
        //    get; set;

        //}


        //int? BranchId
        //{
        //    get; set;

        //}

        //int? SubsidiaryAccountId
        //{
        //    get; set;

        //}

        new int? AccountsPayableNonTradeId
        {
            get; set;

        }

        new int? AccountsReceivableNonTradeId
        {
            get; set;

        }

        new int? AccountsPayableId
        {
            get; set;

        }

        new int? AccountsReceivableId
        {
            get; set;

        }

        new int? PurchaseRequestId
        {
            get; set;

        }

        //int? DepartmentId
        //{
        //    get; set;

        //}

        //int? DivisionId
        //{
        //    get; set;

        //}
        //int? SectionId
        //{
        //    get; set;

        //}

        new bool IsCancelled
        {
            get; set;

        }

        new string Remarks
        {
            get; set;

        }

        new int? AccountsPayableConfigId
        {
            get; set;

        }

        new int? AccountsReceivableConfigId
        {
            get; set;

        }

        new int? LedgerId
        {
            get; set;

        }

        new int? CostCenterId
        {
            get; set;

        }

        new string AdditionalInfo
        {
            get; set;

        }

        new bool IsToBeCancelled
        {
            get; set;

        }

    }



    public interface IVoucherDetailReadOnly : IEntityReadOnly
    {
        int VoucherDetailId
        {
            get;
        }
        int VoucherId
        {
            get;

        }
        int AccountId
        {
            get;

        }
        DateTime TransactionDate
        {
            get;

        }
        decimal Debit
        {
            get;

        }
        decimal Credit
        {
            get;

        }

        decimal PreviousDebit
        {
            get;

        }
        decimal PreviousCredit
        {
            get;

        }

        //int? CustomerId
        //{
        //    get;

        //}
        //int? ProviderId
        //{
        //    get;

        //}
        //int? PersonnelId
        //{
        //    get;

        //}
        //int? ContactId
        //{
        //    get;

        //}

        //int? MemberId
        //{
        //    get;

        //}

        //int? ClientId
        //{
        //    get;

        //}


        //int? BranchId
        //{
        //    get;

        //}

        //int? SubsidiaryAccountId
        //{
        //    get;

        //}

        int? AccountsPayableNonTradeId
        {
            get;

        }

        int? AccountsReceivableNonTradeId
        {
            get;

        }

        int? AccountsPayableId
        {
            get;

        }

        int? AccountsReceivableId
        {
            get;

        }

        int? PurchaseRequestId
        {
            get;

        }

        //int? DepartmentId
        //{
        //    get;

        //}

        //int? DivisionId
        //{
        //    get;

        //}
        //int? SectionId
        //{
        //    get;

        //}

        bool IsCancelled
        {
            get;

        }

        string Remarks
        {
            get;

        }

        int? AccountsPayableConfigId
        {
            get;

        }

        int? AccountsReceivableConfigId
        {
            get;

        }

        int? LedgerId
        {
            get;

        }

        int? CostCenterId
        {
            get;

        }

        string AdditionalInfo
        {
            get;

        }

        bool IsToBeCancelled
        {
            get;

        }

    }


}
