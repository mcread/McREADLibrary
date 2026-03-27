using System;
using System.Collections.Generic;
using Enterprise.Types.Generated.XPO.HelperClasses;
using Enterprise.Types.GeneratedTypes.XPO;

namespace Enterprise.Controls
{
    public class VoucherAdjustDetail
    {
        public int VoucherId
        { get; set; }
        public decimal AmountToAdjust
        { get; set; }
        public decimal TaxAmountToAdjust
        {
            get;
            set;
        }
        public string Remarks
        {
            get;
            set;
        }
    }

    public class ARParameter
    {
        public bool IsBeginningBalance { get; set; }
        public int SalesHeaderId { get; set; }

        public int? DeliveryId { get; set; }

        public int? CustomerId { get; set; }

        public int? ClientId { get; set; }
        public int? BranchId
        {
            get { return branchId; }
            set
            {
                branchId = value;
            }
        }

        public int? ContactId
        {
            get { return contactId; }
            set
            {
                contactId = value;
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

        public int? PersonnelId
        {
            get { return personnelId; }
            set
            {
                personnelId = value;
            }
        }

        public int? ProviderId
        {
            get { return providerId; }
            set
            {
                providerId = value;
            }
        }



        public DateTime TransactionDate { get; set; }


        public double TotalAmount { get; set; }


        public Personnel SessionUser { get; set; }

        public int ARAccountId { get; set; }



        // Fields...
        int? contactId;
        int? branchId;
        int? memberId;
        int? personnelId;
        int? providerId;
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

        public string ReferenceDoc { get; set; }

        public string Remarks { get; set; }
        public string CustomerReference { get; set; }

        public bool IsEditMode
        {
            get; set;
        }

        public AccountsReceivableTrade ARTrade
        { get; set; }

        public AccountsReceivableConfig ARConfig
        { get; set; }

        /// <summary>
        /// Subsidiary Account To be updated
        /// </summary>
        public int? SubsidiaryAccountId
        {
            get; set;
        }

        public bool IsCheckOneOnly
        {
            get;
            set;
        }

        public decimal FreightInAmount
        {
            get; set;
        }

        public int? FreightReceivableAccountId
        {
            get;
            set;
        }

  public int? FreightIncomeAccountId
        {
            get;
            set;
        }

        public bool IsFreightOnly
        { get; set; }

        public int? DocumentId { get; set; }

        public string Particulars
        {
            get;
            set;
        }
        public int? DRTransactionId { get; set; }
        public string AR_Remarks { get; set; }
        public string ReferenceDoc2 { get; set; }

        public decimal VAT_OutputAmount
        {
            get;set;
        }

        public string VAT_OutputRemarks
        { get; set; }

        public int? VAT_OutputAccountId
        {
            get;set;
        }

        public int? CostCenterId
        {
            get;
            set;
        }
        public SalesHeader SalesHeader { get; set; }

        public List<AccountTransactionDetails> LiquidationAccountDetails { get; set; }
        public int ServiceDocumentId { get; set; }
        public int ReferenceDocumentId { get; set; }
        public int? DepartmentId { get; set; }
        public int? DivisionId { get; set; }
        public int? SectionId { get; set; }

        public List<VoucherAdjustDetail> VoucherAdjustDetails { get; set; }

    }


    public class CRParameter
    {
        public bool IsBeginningBalance { get; set; }
        public int SalesHeaderId { get; set; }

        public int? DeliveryId { get; set; }

        public int? CustomerId { get; set; }

        public int? BranchId
        {
            get { return branchId; }
            set
            {
                branchId = value;
            }
        }

        public int? ContactId
        {
            get { return contactId; }
            set
            {
                contactId = value;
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

        public int? PersonnelId
        {
            get { return personnelId; }
            set
            {
                personnelId = value;
            }
        }

        public int? ProviderId
        {
            get { return providerId; }
            set
            {
                providerId = value;
            }
        }



        public DateTime TransactionDate { get; set; }


        public double TotalAmount { get; set; }


        public Personnel SessionUser { get; set; }

        public int ARAccountId { get; set; }



        // Fields...
        int? contactId;
        int? branchId;
        int? memberId;
        int? personnelId;
        int? providerId;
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

        public string ReferenceDoc { get; set; }

        public string Remarks { get; set; }
        public string CustomerReference { get; set; }

        public bool IsEditMode
        {
            get; set;
        }

        public AccountsReceivableTrade ARTrade
        { get; set; }

        public AccountsReceivableConfig ARConfig
        { get; set; }

        /// <summary>
        /// Subsidiary Account To be updated
        /// </summary>
        public int? SubsidiaryAccountId
        {
            get; set;
        }
        public int? ClientId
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
        public bool IsCheckOneOnly
        {
            get;
            set;
        }

        public decimal FreightInAmount
        {
            get; set;
        }

        public int? FreightReceivableAccountId
        {
            get;
            set;
        }

  public int? FreightIncomeAccountId
        {
            get;
            set;
        }

        public bool IsFreightOnly
        { get; set; }

        public int? DocumentId { get; set; }

        public string Particulars
        {
            get;
            set;
        }
        public int? DRTransactionId { get; set; }
        public string AR_Remarks { get; set; }
        public string ReferenceDoc2 { get; set; }

        public decimal VAT_OutputAmount
        {
            get;set;
        }

        public string VAT_OutputRemarks
        { get; set; }

        public int? VAT_OutputAccountId
        {
            get;set;
        }

        public int? CostCenterId
        {
            get;
            set;
        }
    }


}
