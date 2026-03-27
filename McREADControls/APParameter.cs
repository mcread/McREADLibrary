using System;
using System.Collections.Generic;
using Enterprise.Types.Generated.XPO.HelperClasses;
using Enterprise.Types.GeneratedTypes.XPO;


namespace Enterprise.Controls
{
    public class APParameter
    {
        public int? DocumentId { get; set; }
        public Provider Provider { get; set; }

        // public Contact Contact { get; set; }

        public int? ContactId { get; set; }

        public AccountsPayableConfig APConfig { get; set; }

        public bool IsBeginningBalance { get; set; }


        public int RRTransactionId { get; set; }

        public int? ProviderId { get; set; }


        public int? PersonnelId
        {
            get { return personnelId; }
            set
            {
                personnelId = value;
            }
        }

        public int? SubsidiaryAccountId
        {
            get;
            set;
        }

        public int? BranchId
        {
            get { return branchId; }
            set
            {
                branchId = value;
            }
        }


        public int? CustomerId
        {
            get { return customerId; }
            set
            {
                customerId = value;
            }
        }


        public int? MemberId
        {
            get { return memberId; }
            set
            {
                memberId = value;
            }
        }

        public DateTime TransactionDate { get; set; }


        public double TotalAmount { get; set; }


        public Personnel SessionUser { get; set; }

        public int APAccountId { get; set; }

        public int? PrePaymentVoucherId
        {
            get;
            set;
        }

        public decimal PrePaymentAmount
        {
            get;
            set;
        }
        public decimal VATInputAmount
        {
            get;
            set;
        }

        public decimal Discount
        {
            get;
            set;
        }

        public int? DiscountAccountId
        {
            get;
            set;
        }
        public int? PrepaymentAccountId
        {
            get;
            set;
        }

        public decimal FreightInAmount
        {
            get;
            set;
        }

        public int? FreightInHandlingPayableAccountId
        {
            get;
            set;
        }

        public int? VATInputAccountId
        {
            get;
            set;
        }
        // Fields...
        int? customerId;
        int? branchId;
        int? personnelId;
        int? memberId;
        private int _CreditAccountId;
        private int _DebitAccountId;

        public int DebitAccountId
        {
            get { return _DebitAccountId; }
            set
            {
                _DebitAccountId = value;
            }
        }


        public int CreditAccountId
        {
            get { return _CreditAccountId; }
            set
            {
                _CreditAccountId = value;
            }
        }


        public DateTime DueDate { get; set; }

        public bool IsIgnoreDuplicate
        {
            get;
            set;
        }

        public string ReferenceDoc { get; set; }

        public string ReferenceDoc2 { get; set; }

        public string VAT_InputRemarks { get; set; }

        public string AP_Remarks { get; set; }

        public string Particulars { get; set; }

        public int? TransactionId
        {
            get;
            set;
        }

        public int? HostBranchId
        {
            get;
            set;
        }

        public bool IsDoNotCheckForDuplicates
        {
            get;
            set;
        }
        public int? ClientId { get; set; }

        public int? CostCenterId
        { 
            get;
            set;
        }

        public AccountTransactionDetails LiquidationAccountDetails { get; set; }
        public int ServiceDocumentId { get;  set; }
        public int ReferenceDocumentId { get;  set; }
        public int? DepartmentId { get;  set; }
        public int? DivisionId { get;  set; }
        public int? SectionId { get;  set; }
        public bool IsFreightOnly { get; set; }
        public int FreightInAccountId { get; set; }
    }

    public struct VoucherParameter
    {
        public int? DocumentId { get; set; }
        public Provider Provider { get; set; }

        // public Contact Contact { get; set; }

        public int? ContactId { get; set; }

        public AccountsPayableConfig APConfig { get; set; }

        public AccountsReceivableConfig ARConfig { get; set; }

        public bool IsBeginningBalance { get; set; }


        public int RRTransactionId { get; set; }

        public int? ProviderId { get; set; }


        public int? PersonnelId
        {
            get { return personnelId; }
            set
            {
                personnelId = value;
            }
        }

        public int? SubsidiaryAccountId
        {
            get;
            set;
        }

        public int? BranchId
        {
            get { return branchId; }
            set
            {
                branchId = value;
            }
        }


        public int? CustomerId
        {
            get { return customerId; }
            set
            {
                customerId = value;
            }
        }


        public int? MemberId
        {
            get { return memberId; }
            set
            {
                memberId = value;
            }
        }

        public DateTime TransactionDate { get; set; }


        public double TotalAmount { get; set; }


        public Personnel SessionUser { get; set; }

        public int APAccountId { get; set; }
        public int ARAccountId { get; set; }

        public int? PrePaymentVoucherId
        {
            get;
            set;
        }

        public decimal PrePaymentAmount
        {
            get;
            set;
        }
        public decimal VATInputAmount
        {
            get;
            set;
        }

        public decimal Discount
        {
            get;
            set;
        }

        public int? DiscountAccountId
        {
            get;
            set;
        }
        public int? PrepaymentAccountId
        {
            get;
            set;
        }

        public int? VATInputAccountId
        {
            get;
            set;
        }       

        public int? VATOutputAccountId
        {
            get;
            set;
        }

        public decimal? VATOutputAmount
        {
            get;
            set;
        }

        // Fields...
        int? customerId;
        int? branchId;
        int? personnelId;
        int? memberId;
        private int _CreditAccountId;
        private int _DebitAccountId;

        public int DebitAccountId
        {
            get { return _DebitAccountId; }
            set
            {
                _DebitAccountId = value;
            }
        }


        public int CreditAccountId
        {
            get { return _CreditAccountId; }
            set
            {
                _CreditAccountId = value;
            }
        }


        public DateTime DueDate { get; set; }

        public bool IsIgnoreDuplicate
        {
            get;
            set;
        }

        public string ReferenceDoc { get; set; }

        public string ReferenceDoc2 { get; set; }

        public string VAT_Remarks { get; set; }

        public string Remarks { get; set; }

        public string Particulars { get; set; }

        public int? TransactionId
        {
            get;
            set;
        }

        public int? HostBranchId
        {
            get;
            set;
        }

        public bool IsDoNotCheckForDuplicates
        {
            get;
            set;
        }
        public int? ClientId { get; set; }

        public int? CostCenterId
        { get; set; }
           public bool IsFreightOnly { get; internal set; }
        public decimal FreightInAmount { get; internal set; }
        public object FreightIncomeAccountId { get; internal set; }
        public int SalesHeaderId { get; internal set; }
    }

}
