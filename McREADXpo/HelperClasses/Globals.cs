using DevExpress.Xpo;
using DevExpress.Xpo.DB;
using Enterprise.Types.Generated.XPO.Database;
using Enterprise.Types.GeneratedTypes.XPO;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Enterprise.Types.Generated.XPO.HelperClasses
{



    public class StockReceivingCostingInfoWithPO
    {
        public int PurchaseOrderId
        {
            get; set;
        }
        public int PurchaseRequestBranchId
        {
            get;
            set;
        }
        public decimal TotalCost
        {
            get; set;
        }
        public decimal TotalCostTaxExcluded
        {
            get; set;
        }
        public decimal TotalCostTaxIncluded
        {
            get; set;
        }
        public decimal VAT_InputAmount
        {
            get; set;
        }
        public decimal VAT_OutputAmount
        {
            get; set;
        }

        public decimal Discount
        {
            get; set;
        }

        public decimal FreightIn
        {
            get; set;
        }

        public decimal FreightOut
        {
            get; set;
        }

        public int? CostCenterId
        { get; set; }

        public int? VoucherId
        {
            get;
            set;
        }

        public string PrepaymentDocumentIds
        {
            get;
            set;
        }

        public System.Collections.Generic.List<StockReceivingCostingInfo> StockPOItems
        {
            get;
            set;
        }

        public string LiquidationDocumentIds
        {
            get;
            set;
        }
        public int PurchaseOrderStockId { get; set; }
        public decimal Quantity { get; set; }
        public string APDocumentIds { get; set; }
    }


    public class StockReceivingCostingInfoWithoutPO
    {
        public int PurchaseOrderId
        {
            get; set;
        }
        public int PurchaseRequestBranchId
        {
            get;
            set;
        }
        public decimal TotalCost
        {
            get; set;
        }
        public decimal TotalCostTaxExcluded
        {
            get; set;
        }
        public decimal TotalCostTaxIncluded
        {
            get; set;
        }
        public decimal VAT_InputAmount
        {
            get; set;
        }
        public decimal VAT_OutputAmount
        {
            get; set;
        }

        public decimal Discount
        {
            get; set;
        }

        public decimal FreightIn
        {
            get; set;
        }

        public decimal FreightOut
        {
            get; set;
        }

        public int? CostCenterId
        { get; set; }

        public int? VoucherId
        {
            get;
            set;
        }

        public string PrepaymentDocumentIds
        {
            get;
            set;
        }

        public string APDocumentIds
        {
            get;
            set;
        }
        public System.Collections.Generic.List<StockReceivingCostingInfo> StockPOItems
        {
            get;
            set;
        }

        public string LiquidationDocumentIds
        {
            get;
            set;
        }
        public int PurchaseOrderStockId { get; set; }
        public decimal Quantity { get; set; }
    }

    public class StockReceivingCostingInfoBySalesInvoice
    {
        public int SalesHeaderId
        {
            get; set;
        }
        public int PurchaseRequestBranchId
        {
            get;
            set;
        }
        public decimal TotalCost
        {
            get; set;
        }
        public decimal TotalCostTaxExcluded
        {
            get; set;
        }
        public decimal TotalCostTaxIncluded
        {
            get; set;
        }
        public decimal VAT_InputAmount
        {
            get; set;
        }

        public decimal VAT_OutputAmount
        {
            get; set;
        }
        public decimal Discount
        {
            get; set;
        }

        public decimal FreightIn
        {
            get; set;
        }

        public decimal FreightOut
        {
            get; set;
        }

        public int? CostCenterId
        { get; set; }

        public int? VoucherId
        {
            get;
            set;
        }

        public System.Collections.Generic.List<StockReceivingCostingInfo> StockSalesItems
        {
            get;
            set;
        }
        public decimal TotalPrice { get; set; }
        public decimal TotalPriceTaxExcluded { get; set; }
        public decimal TotalPriceTaxIncluded { get; set; }
    }

    public class StockReceivingCostingInfo
    {
        public int VoucherId
        {
            get; set;
        }
        public string LiquidationVoucherIds
        {
            get; set;
        }

        public string CreditMemoVoucherIds
        {
            get; set;
        }

        public string AdjustmentVoucherIds
        {
            get; set;
        }
        public int PurchaseOrderStockId
        {
            get; set;
        }

        public string PurchaseOrderStockIds
        {
            get; set;
        }

        public int PurchaseOrderId
        {
            get; set;
        }

        public string PurchaseOrderIds
        {
            get; set;
        }

        public int StockReceiptId
        {
            get; set;
        }

        public int PurchaseRequestBranchId
        {
            get; set;
        }
        public string PurchaseOrderStockIdAndPrepaymentVoucherId
        { get; set; }
        public string StockReceiptDetailIds
        { get; set; }

        public int SalesHeaderId
        {
            get; set;
        }

        public int StockReceiptDetailId
        {
            get; set;
        }

        public string SalesDetailIds
        { get; set; }


        public int SalesReturnId
        {
            get; set;
        }

        public string SalesReturnDetailIds
        {
            get; set;
        }


        public string PurchaseReturnDetailIds
        {
            get; set;
        }

        public int DeliveryId
        {
            get;
            set;
        }

        public string ItemDescription
        { get; set; }
        public decimal TotalCost
        {
            get; set;
        }
        public decimal TotalCostTaxExcluded
        {
            get; set;
        }
        public decimal TotalCostTaxIncluded
        {
            get; set;
        }

        public decimal TotalPriceTaxExcluded
        {
            get; set;
        }
        public decimal TotalPriceTaxIncluded
        {
            get; set;
        }
        public decimal VAT_InputAmount
        {
            get; set;
        }

        public decimal VAT_OutputAmount
        {
            get; set;
        }

        public decimal Discount
        {
            get; set;
        }

        public decimal FreightIn
        {
            get; set;
        }

        public decimal FreightOut
        {
            get; set;
        }

        public int? CostCenterId
        {
            get;
            set;
        }

        public int TransactionId
        {
            get;
            set;
        }

        public decimal TotalPrice { get; set; }

        public string PrepaymentDocumentIds
        {
            get; set;
        }
        public string LiquidationDocumentIds
        {
            get; set;
        }
        public string APDocumentIds
        {
            get; set;
        }
        public decimal Quantity { get; set; }

        public System.Collections.Generic.List<StockReceivingCostingInfo> StockWithPOItems
        {
            get;
            set;
        }

        public System.Collections.Generic.List<StockReceivingCostingInfo> StockWithoutPOItems
        {
            get;
            set;
        }
    }

    public class AccountTransactionDetails
    {
        public int VoucherId
        { get; set; }

        public AccountsPayableConfig APConfig
        { get; set; }

        public AccountsReceivableConfig ARConfig
        { get; set; }

        public AccountsReceivableTrade ARAccount
        { get; set; }

        public DocumentInfoView AR_DocInfo
        {
            get;
            set;
        }

        public DocumentInfoView AP_DocInfo
        {
            get;
            set;
        }

        public VoucherHeader AR_Voucher
        {
            get;
            set;
        }

        public VoucherHeader AP_Voucher
        {
            get;
            set;
        }



        public AccountsPayableTrade APAccount
        {
            get;
            set;
        }

        public List<VoucherDetail> LiquidationVoucherDetails
        {
            get;
            set;
        }

        public List<VoucherDetail> PaymentVoucherDetails
        {
            get;
            set;
        }

        public string LiquidationRemarks
        {
            get;
            set;
        }

        public string PaymentRemarks
        {
            get;
            set;
        }

        public VoucherHeader VoucherHeader { get; set; }

        public DocumentInfoView VoucherDocInfo
        {
            get;
            set;
        }

        public decimal ARBalanceAmount
        {
            get; set;
        }

        public decimal AR_Amount
        { get; set; }
        public decimal AP_Amount
        { get; set; }
        public decimal AR_TaxAmount
        { get; set; }
        public decimal AP_TaxAmount
        { get; set; }
        public decimal APBalanceAmount
        {
            get; set;
        }

        public decimal ToBeLiquidatedAmount
        { get; set; }
        public VoucherDetail AccountToBeLiquidated { get; set; }

        public int? LiquidationVoucherId
        { get; set; }

        public string Remarks
        {
            get;
            set;
        }
    }

    public class PrepaymentDetails
    {
        public int ProviderId
        { get; set; }

        public int HostBranchId
        { get; set; }

        public int? CostCenterId
        { get; set; }

        public int PurchaseOrderId
        { get; set; }

        public DocumentInfoView PODocInfo
        { get; set; }

        public int PurchaseOrderStockId
        { get; set; }
        public string ItemDescription
        { get; set; }
        public decimal TotalCostTaxIncluded
        { get; set; }
        public int? VoucherId
        { get; set; }
        public decimal PrepaymentAmount
        { get; set; }
        public System.Collections.Generic.List<StockReceivingCostingInfo> StockPOItems
        { get; set; }

        public bool IsPartialPayment
        { get; set; }

        public bool IsFinalPayment
        { get; set; }
        public string PurchaseOrderStockIds
        { get; set; }


        public DateTime DisbursementDate
        { get; set; }

    }


    public static class DocumentTypeCodes
    {
        public static string AcknowledgementReceiptDocumentCode
        {
            get;
            set;
        }
        public static string OfficialReceiptDocumentCode
        {
            get;
            set;
        }

        public static string CollectionReceiptDocumentCode
        {
            get;
            set;
        }

        public static string DailyCashPositionDocumentCode
        {
            get;
            set;
        }
        public static string ChargeSalesInvoiceDocumentCode
        {
            get; set;
        }

        public static string CashSalesInvoiceDocumentCode
        {
            get; set;
        }

        public static string PettyCashVoucherDocumentCode
        {
            get; set;
        }

        public static string CheckVoucherDocumentCode
        {
            get; set;
        }

        public static string FundTransferDocumentCode
        {
            get; set;
        }
        public static string AccountsPayableDocumentCode
        {
            get; set;
        }

        public static string AccountsReceivableDocumentCode
        {
            get; set;
        }

        public static string CreditMemoDocumentCode
        {
            get; set;
        }
        public static string DebitMemoDocumentCode
        {
            get; set;
        }
        public static string DeliveryReceiptDocumentCode
        {
            get;
            set;
        }
        public static string SalesOrderDocumentCode
        {
            get;
            set;
        }
        public static string CommercialDeliveryReceiptDocumentCode
        {
            get;
            set;
        }
        public static string WithdrawalSlipDocumentCode
        {
            get;
            set;
        }

        public static string PurchaseOrderDocumentCode
        {
            get;
            set;
        }

        public static string PurchaseReturnDocumentCode
        {
            get;
            set;
        }

        public static string PurchaseRequestDocumentCode
        {
            get;
            set;
        }

        public static string CashVoucherDocumentCode { get; set; }

        public static string GeneralJournalDocumentCode { get; set; }

        public static string StockReceivingDocumentCode
        {
            get; set;
        }

        public static string SalesReturnDocumentCode
        {
            get;
            set;
        }

        public static string StockReturnDocumentCode
        {
            get;
            set;
        }

        public static string JobOrderDocumentCode
        {
            get;
            set;
        }

        public static string StockAdjustmentDocumentCode
        {
            get;
            set;
        }

        public static string PriceQuotationDocumentCode
        {
            get;
            set;
        }


    }


    public class DataSources
    {
        public ArrayList DataSourceList
        {
            get;
            set;
        }

        public DataSource MainDataSource
        {
            get;
            set;
        }

        public DevExpress.Xpo.Session SessionHRIS
        {
            get;
            set;
        }

        public DevExpress.Xpo.Session SessionATT
        {
            get;
            set;
        }
        public DevExpress.Xpo.Session SessionAMS
        {
            get;
            set;
        }
        public DevExpress.Xpo.Session SessionPMS
        {
            get;
            set;
        }
        public DevExpress.Xpo.Session SessionLocal
        {
            get;
            set;
        }
        public DevExpress.Xpo.Session SessionCloud
        {
            get;
            set;
        }
        public DevExpress.Xpo.Session SessionMain //Main Server
        {
            get;
            set;
        }
        public DevExpress.Xpo.Session SessionSafeThreading
        {
            get;
            set;
        }

        public DevExpress.Xpo.Session SessionDocs
        {
            get;
            set;
        }

        public DevExpress.Xpo.Session SessionState
        {
            get;
            set;
        }

        /*
        public static Session SetDefaultSession(DataSource dataSource)
        {
            ConnectionProviderSql DatabaseConnectionProviderDummyObject = null;

            // Enterprise.Controls.Globals.DefaultDatabaseConnectionProvider;
            var session = McREAD.Utilities.Database.CFunctions.SetDefaultDataLayer(serverName: @dataSource.ServerName.Trim(), dbName: @dataSource.DatabaseName.Trim(), dbUserName: @dataSource.DBUsername.Trim(), dbPassword: @dataSource.DBPassword.Trim(), out DatabaseConnectionProviderDummyObject, DB_Engine: dataSource.DBEngine, IsDefault: true);
            if (DatabaseConnectionProviderDummyObject != null)
                if (DatabaseConnectionProviderDummyObject is MSSqlConnectionProvider)
                    Controls.Globals.DefaultDatabaseConnectionProvider = DatabaseConnectionProviderDummyObject as MSSqlConnectionProvider;

            return session;
        }
   */

      

    }

    public class PaymentInfo
    {
        public double AmountTendered
        { get; set; }

        public string CashType
        {
            get;
            set;
        }

        public string CheckNO
        {
            get;
            set;
        }


        public string PayingBank
        {
            get;
            set;
        }

        public decimal CheckAmount
        {
            get;
            set;
        }

        public DateTime CheckDate
        {
            get;
            set;
        }

        public string CardNumber
        {
            get;
            set;
        }

        public int CardExpiryMonth
        {
            get;
            set;
        }

        public int CardExpiryYear
        {
            get;
            set;
        }


        public int CardSecurityCode
        {
            get;
            set;
        }

        public string ReferenceTransactionNumber
        {
            get;
            set;
        }

        public Bank ReceivingBank
        {
            get;
            set;
        }

        public decimal DepositAmount
        {
            get;
            set;
        }

        public DateTime DepositDate
        {
            get;
            set;
        }
    }

    public enum AccessRoles
    {
        Public = 100,
        Accounting = 101,
        Inventory = 102,
        Marketing = 103,
        Manager = 104,
        Production = 105,
        Purchasing = 106,
        Cashierring = 107,
        Admin = 108,
        VoucherChecker = 109,
        DocumentChecker = 110,
        Supervisor = 111,
        Personnel = 112
    }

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
            get; set;
        }

        public string VAT_OutputRemarks
        { get; set; }

        public int? VAT_OutputAccountId
        {
            get; set;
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
            get; set;
        }

        public string VAT_OutputRemarks
        { get; set; }

        public int? VAT_OutputAccountId
        {
            get; set;
        }

        public int? CostCenterId
        {
            get;
            set;
        }
    }


}
