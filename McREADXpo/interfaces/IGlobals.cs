using DevExpress.Xpo;
using DevExpress.Xpo.DB;
using Enterprise.Types.Generated.XPO.HelperClasses;
using Enterprise.Types.GeneratedTypes.XPO;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Enterprise.Types.Generated.XPO.interfaces
{

    public interface IGlobals
    {
         string ServerName
        {
            get;        
        }

        string DatabaseName
        {
            get;        
        }

        string DBUserName
        {
            get;        
        }
        string DBPassword
        {
            get;        
        }

        bool IsTrustServerCertificate
        {
            get;        
        }

        bool IsEncryptConnection
        {
            get;        
        }

        int DatabaseConnectionTimeout
        {
            get;
        }

        bool IsEmailError
        {
            get;
        }

        string ReportSourceFolder
        {
            get;        
        }
        string ReportOutputFolder
        {
            get;
        }

        string EmailSaveFolder
        {
            get;        
        }


        string PMSUpdatesFolder
        {
            get;
        }


        string DefaultLayoutConfigFolder
        {
            get;
        }


        string PMSInboxEmailAddress
        {
            get;
        }
        string PersonnelPhotoURL
        {
            get;
        }

        string BackgroundImagePath
        {
            get;
        }

        string DefaultSkinName
        {
            get;
        }

        int? DefaultStockIssuanceTypeId
        {
            get;
        }
        int? DefaultDeliveryIssuanceTypeId
        {
            get;
        }


        string DefaultStockReceiptMode
        {
            get;
        }

        string StockNamingConventionPrefix
        {
            get;
        }

        int VoucherHeaderParticularsLength
        {
            get;
        }
        string RegularShiftCode
        {
            get;
        }

        bool IsModemPresent
        {
            get;
        }

        object SMSClient
        {
            get;
        }

        bool IsUpdateInventoryOnSales
        {
            get;
        }

        bool IsUpdateSubsidiaryLedgersUponChecked
        {
            get;

        }
        //public object dataServiceClient
        //{ 
        //    get;
        //    set;

        //}
        MSSqlConnectionProvider DefaultDatabaseConnectionProvider
        {
            get;
        }

        bool ExplicitTransactionIsInProgress
        {
            get; 
        }

        bool IsDoNotLoadLayout
        {
            get;
        }

        System.Data.SqlClient.SqlConnection DefaultSqlConnection
        {
            get;
        }


        string DefaultSqlConnectionString
        {
            get;
        }

        int HostBranchId
        {
            get;
        }

        string SettingsFolder
        {
            get;
        }

        //Enterprise.Types.Generated.XPO.Enterprise.Payroll.User LoggedUser
        //{
        //    get;        
        //}
        bool IsConfigure
        {
            get;
        }

        bool IsDoNotHideNotAllowedItems
        {
            get;
        }

        bool IsPrintEpsonOnly
        {
            get;
        }

        bool IsFrontEndForFood
        {
            get;
        }

        bool IsUseVAT
        {
            get; 
        }

        decimal VAT_InputRate
        {
            get;            
        }


        decimal VAT_OutputRate
        {
            get;
        }

        bool IsGiveSeniorCitizenPWDDiscount
        {
            get;
        }

        decimal DiscountRate
        {
            get;
        }

        bool IsUseBranch
        {
            get;
        }


        bool IsUseMember
        {
            get;
        }

        bool IsUseClient
        {
            get;
        }

        bool IsUseSubsidiary
        {
            get;
        }

        bool IsUseDepartment
        {
            get;
        }

        bool IsUseDivision
        {
            get;
        }

        bool IsUseSection
        {
            get;
        }

        string CV_Filename
        {
            get;
        }

        string PO_Filename
        {
            get;
        }

        string DefaultUserName
        {
            get;
        }
        string DefaultPassword
        {
            get;
        }

        bool IsKeepUsernamePassword
        {
            get;
        }

        //public static string DefaultSkinName
        //{
        //    get;
        //    set;
        //}
        //public static string BackgroundImagePath
        //{
        //    get;
        //    set;
        //}

        string LocalServerName
        {
            get;
        }

        string LocalDatabaseName
        {
            get;
        }


        string LocalUserName
        {
            get;
        }

        string LocalPassword
        {
            get;
        }

        Session LocalSession
        {
            get;
        }

        SecurityLog SecurityLog
        {
            get;
        }

        Personnel LoggedPersonnel
        {
            get;
        }

        int DefaultPageWidth
        {
            get;
        }

        Company DefaultCompany
        {
            get;
        }
        ContactInfo CompanyContactInfo
        {
            get;
        }
        ContactInfo BranchContactInfo
        {
            get;
        }
        Branch DefaultBranch
        {
            get;
        }

        DateTime StartDate
        {
            get;
        }

        DateTime EndDate
        {
            get;
        }


        #region "Payroll Settings"

        int PayslipDoubleWidth
        {
            get;
        }

        int PayslipDoubleHeight
        {
            get;
        }

        int PayslipDoubleLeftMargin
        {
            get;
        }

        int PayslipDoubleRightMargin
        {
            get;
        }


        int PayslipDoubleTopMargin
        {
            get;
        }

        int PayslipDoubleBottomMargin
        {
            get;
        }

        int PayslipSingleWidth
        {
            get;
        }

        int PayslipSingleHeight
        {
            get;
        }

        int PayslipSingleLeftMargin
        {
            get;
        }

        int PayslipSingleRightMargin
        {
            get;
        }

        int PayslipSingleTopMargin
        {
            get;
        }

        int PayslipSingleBottomMargin
        {
            get;
        }

        #endregion "Payroll Settings"


        #region "Accounting"

        decimal CreditableTaxWithheld_2307_Rate { get; }
        decimal FinalTaxWithheld_2306_Rate { get;  }

        int CreditableTaxWithheld_2307_AccountId { get; }
        int FinalTaxWithheld_2306_AccountId { get;  }



        bool IsDoNotUpdateSubsidiaryLedgers
        {
            get;
        }

        int? DefaultAccountsReceivableNonTradeConfigId
        {
            get;
        }
        int? DefaultAccountsReceivableTradeConfigId
        {
            get;
        }

        bool IsDoNotChangeTransactionDate
        {
            get;
        }

        bool IsSuppressShowingOfVoucherSignature
        {
            get;
        }


        CompanyAccountingSetup CompanyAccountSetup
        {
            get;
        }

        Cashier LoggedCashier
        { 
            get;
        }

        SelectedData GetVoucherHeaderView(string WhereClause = "");
       
        //SelectedData GetVoucherHeaderView2(string strSQL, string WhereClause = "", Session session = null);
        


        bool IsApprovalByAmountAllowed
        {
            get;
        }


        int CustomerIdSelected
        {
            get;
        }

        bool IsCustomerChecked
        {
            get;
        }

        //CashRegisterTransactionDetail CashRegisterCashIN(int cashRegisterId, decimal CashInAmount, VoucherHeader voucherHeader, Session session = null, int? voucherDetailId = null, int? documentId = null, bool isModify = false, decimal netSalesAmount = 0, decimal amountTendered = 0, decimal changeAmount = 0, int salesHeaderId = 0, SalesHeader salesHeader = null, string paymentForm = "cash");
        
        //CashRegisterTransactionDetail CashRegisterCashOUT(int cashRegisterId, decimal CashOutAmount, VoucherHeader voucherHeader, Session session = null, int? voucherDetailId = null);
              
        //List<StockReceivingCostingInfoWithPO> GetTotalByPurchaseOrder(this EnterpriseDataset enterpriseDataset)

        //List<StockReceivingCostingInfoWithPO> GetTotalWithPO(this EnterpriseDataset enterpriseDataset, int transactionId);
        

        //List<StockReceivingCostingInfoWithoutPO> GetTotalWithoutPO(this EnterpriseDataset enterpriseDataset, int transactionId);
               
        //List<StockReceivingCostingInfoBySalesInvoice> GetTotalBySalesInvoice(this EnterpriseDataset enterpriseDataset);
      
        //object GetDRItems(this EnterpriseDataset enterpriseDataset);
      

        bool IsVoucherBalanced(int voucherId, Session session = null);
       
       
       //void UpdateSubsidiaryLedgers(int VoucherId, Personnel loggedPersonnel, bool IsForced = false);
       

        //void UpdateSubsidiaryLedgers(int VoucherId, Personnel loggedPersonnel = null);

        /// <summary>
        /// Fixed not balance debit side. This module will balance the deit side to make it balance
        /// </summary>
        /// <param name="voucherId"></param>

        //decimal FixVoucherDebitSide(int voucherId);     

        //bool IsSameAccountInfo(this McREAD.GlobalClasses.cVoucherDetail voucherDetail, VoucherDetail accountToCompare, bool hasDebitValue = false, bool hasCreditValue = false);
      
        //McREAD.GlobalClasses.cVoucherDetail GetVoucherDetail(this List<McREAD.GlobalClasses.cVoucherDetail> voucherDetailList, VoucherDetail accountToCompare, bool hasDebitValue = false, bool hasCreditValue = false, bool isAppend = false);
        
        //VoucherHeader AdjustSalesEntry(VoucherParameter app, bool isNotify = true, bool IsEdit = false, Session session = null)
     
        //void CancelSpecialSubsidiary(VoucherHeader voucherHeader);
     


        //bool CancelVoucher(int DocumentId, string Reason, bool IsNotify = false, bool IsTransactionOpen = false, Session session = null);
        
        //AccountTransactionDetails GetBalanceAmount(this VoucherHeader voucherHeader, Session session, decimal adjustmentAmount = 0);
        
        //T CopyToPoco<T>(XPCustomObject xpoObject);        

        //T ConvertToPoco<T>(T xpoObject)
        
        // Usage:
        // var poco = ConvertToPoco<CustomerDTO>(xpoCustomer);

        // Usage:
        // var poco = CopyToPoco<MyPocoClass>(xpoObject);


       //McREAD.GlobalClasses.cVoucher CopyPropertyValuesFrom(this McREAD.GlobalClasses.cVoucher targetObject, VoucherHeader sourceObject);
       



        //McREAD.GlobalClasses.cVoucherDetail CopyPropertyValuesFrom(this McREAD.GlobalClasses.cVoucherDetail targetObject, VoucherDetail sourceObject);
        

        //decimal GetBalanceAmount(string[] documentIds, bool isPayable, Session session);
        

        //bool AddCreditMemo<THeader>(THeader stockReceipt, DocumentInfoView rrDocLog, DocumentInfoView poDocLog, decimal netCost, decimal VATInputAmount, decimal DiscountAmount, int hostBranchId, ref int? CM_VoucherId, string poReferenceNumbers = null, string cmRemarks = null, string vAT_InputRemarks = null, string apDetails = null, int? costCenterId = null, Session session = null);
        
        //VoucherHeader SaveCreditMemo(VoucherParameter app = null, bool isNotify = true, bool IsEdit = false, Session session = null);


        //cVoucherDetail AddDebitDetail(string DocCode, int AccountId, decimal Amount, decimal previousAmount = 0, string additionalInfo = "", int? accountsReceivableId = null, int? accountsReceivableNonTradeId = null, int? accountsPayableId = null, int? accountsPayableNonTradeId = null, int? customerId = null, int? contactId = null, int? clientId = null, int? personnelId = null, int? providerId = null, string remarks = null, int? accountsPayableConfigId = null, int? accountsReceivableConfigId = null, int? memberId = null, int? branchId = null, int? subsidiaryAccountId = null, int? costCenterId = null, int? departmentId = null, int? divisionId = null, int? sectionId = null, int? voucherDetailId = null);
        
        //VoucherDetail AddCreditDetail(string DocCode, int AccountId, decimal Amount, decimal previousAmount = 0, string additionalInfo = "", int? accountsReceivableId = null, int? accountsReceivableNonTradeId = null, int? accountsPayableId = null, int? accountsPayableNonTradeId = null, int? customerId = null, int? contactId = null, int? clientId = null, int? personnelId = null, int? providerId = null, string remarks = null, int? accountsPayableConfigId = null, int? accountsReceivableConfigId = null, int? memberId = null, int? branchId = null, int? subsidiaryAccountId = null, int? costCenterId = null, int? departmentId = null, int? divisionId = null, int? sectionId = null, int? voucherDetailId = null);

        //VoucherHeader GenerateVoucher(McREAD.GlobalClasses.cVoucher voucherStruct, Session session = null);
       

       //  void SetSubsidiaryEntity<TDocHeader>(this cVoucherDetail voucherDetail, int accountId, TDocHeader header)
        //  where TDocHeader : Enterprise.Types.IEntity
      

        //void SetSubsidiaryEntity<TDocHeader>(this cVoucher voucherDetail, TDocHeader header)
        //     where TDocHeader : Enterprise.Types.IEntity
       


        //void SetSubsidiaryEntity<TDocHeader>(this cVoucherHeader voucherDetail, int accountId, TDocHeader header)
         // where TDocHeader : Enterprise.Types.IEntity
      



        //void SetSubsidiaryEntity(this cVoucherDetail voucherDetail, int accountId, int? customerId = null, int? contactId = null, int? clientId = null, int? personnelId = null, int? providerId = null, int? memberId = null, int? branchId = null, int? subsidiaryAccountId = null, int? departmentId = null, int? divisionId = null, int? sectionId = null);
      

        //void SetSubsidiaryEntity(this cVoucherHeader voucherHeader, int? customerId = null, int? contactId = null, int? clientId = null, int? personnelId = null, int? providerId = null, int? memberId = null, int? branchId = null, int? subsidiaryAccountId = null, int? departmentId = null, int? divisionId = null, int? sectionId = null);
        


       // void SetSubsidiaryEntity(this cVoucher voucher, int? customerId = null, int? contactId = null, int? clientId = null, int? personnelId = null, int? providerId = null, int? memberId = null, int? branchId = null, int? subsidiaryAccountId = null, int? departmentId = null, int? divisionId = null, int? sectionId = null);
        


        //bool IsCheckingBankAccount(ChartOfAccount acc, McREAD.GlobalClasses.cVoucherDetail drv, Session session = null);
        


        void PreviewVoucherByVoucherId(int voucherId, Session session = null);
        

        void PreviewVoucherByDocumentId(int documentId, Session session = null);
        

        

        #endregion "Accounting"

    }
}
