using DevExpress.Xpo;
using DevExpress.Xpo.Metadata;
using Enterprise.Types.Generated.XPO.Coop;
using Enterprise.Types.Generated.XPO.Database;
using Enterprise.Types.Generated.XPO.HelperClasses;
using Enterprise.Types.GeneratedTypes.XPO;
using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;

namespace McREAD.Interfaces.Globals
{
    public interface IGlobals
    {
        #region "Undo Entry"
        bool IsUndoable(StockReceipt stockReceipt);
        bool IsUndoable(Delivery deliveryReceipt);
        bool IsUndoable(SalesHeader salesHeader);
        bool IsUndoable(VoucherHeader voucherHeader);
        void UndoItemTracking<TStockDetail>(TStockDetail stockDetail, Session session = null) where TStockDetail : XPCustomObject, new();
        bool UndoTracking(string[] deletedSerialNumber, int stockId, Session session = null);
        void UndoSalesDetail(SalesDetail salesDetail, Session session = null);
        void UndoStockReceipt(StockReceipt stockReceipt, Personnel grantedByPersonnel, Session session = null);
        void UndoStockBeginningBalanceHeader(StockBeginningBalanceHeader stockBeginningBalanceHeader, Personnel grantedByPersonnel, Session session = null);
        void UndoSalesHeader(SalesHeader salesHeader, Personnel grantedByPersonnel, Session session = null);
        void UndoARTrade(AccountsReceivableTrade arTrade, Personnel grantedByPersonnel, bool IsDoNotRemoveCashReceipts = false, bool IsDoNotUpdateLedgers = false, Session session = null);
        void UndoAPTrade(AccountsPayableTrade apTrade, Personnel grantedByPersonnel, Session session = null);
        void UndoCashReceipt(CashReceipt cashReceipt, Personnel grantedByPersonnel, Session session = null);
        bool UndoCashReceiptDetails(int cashReceiptId, int transactionId, bool isUndoOperation = false);
        void UndoDelivery(Delivery deliveryReceipt, Personnel grantedByPersonnel, Session session = null);
        bool UndoDREntries(int deliveryId, int transactionId, bool isUndoOperation = false);
        bool UndoSalesEntries(SalesHeader salesHeader, int transactionId, bool isUndoOperation = false);
        bool UndoRREntries(int stockReceiptId, int transactionId, bool isUndoOperation = false);
        bool UndoStockBeginningBalanceDetailEntries(int stockReceiptId, int transactionId, bool isUndoOperation = false);
        bool UndoVoucher(VoucherHeader voucherHeader, Personnel grantedByPersonnel, bool IsDoNotRemoveCashReceipts = false, bool IsDoNotUpdateLedger = false, Session session = null);
        #endregion "Undo Entry"


        #region "Permisions"
        Enterprise.Types.GeneratedTypes.XPO.UserPermission UserPermission { get; set; }

        bool GrantAuthority(Personnel askingPersonnel, string action, out Personnel grantingPersonnel);
        bool CanApproveCR();
        bool CanApproveCV();
        bool CanEnterCR();
        bool CanEnterCustomer();
        bool CanEnterCT();
        bool CanEnterJV();
        bool CanEnterRR();
        bool CanEnterPRet();
        bool CanEnterPO();
        bool CanEnterPQ();
        bool CanEnterPR();
        bool CanEnterCV();
        bool CanGenerateSalesContract();
        bool CanGenerateReservationContract();
        bool CanGenerateInfoSheet();

        #endregion "Permissions"


        #region "Marketing"

        int CustomerIdSelected { get; set; }
        bool IsCustomerChecked { get; set; }


        bool IsUpdateInventoryOnSales { get; set; }

        bool IsUseVAT { get; set; }
        decimal VAT_InputRate { get; set; }
        decimal VAT_OutputRate { get; set; }
        bool IsGiveSeniorCitizenPWDDiscount { get; set; }
        decimal DiscountRate { get; set; }

        #endregion "Marketing"


        #region "Payroll"

        Enterprise.Types.Generated.XPO.Enterprise.Payroll.User LoggedUser { get; set; }

        string PMSUpdatesFolder { get; set; }

        int PayslipDoubleWidth { get; set; }
        int PayslipDoubleHeight { get; set; }
        int PayslipDoubleLeftMargin { get; set; }
        int PayslipDoubleRightMargin { get; set; }
        int PayslipDoubleTopMargin { get; set; }
        int PayslipDoubleBottomMargin { get; set; }
        int PayslipSingleWidth { get; set; }
        int PayslipSingleHeight { get; set; }
        int PayslipSingleLeftMargin { get; set; }
        int PayslipSingleRightMargin { get; set; }
        int PayslipSingleTopMargin { get; set; }
        int PayslipSingleBottomMargin { get; set; }
        string PMSInboxEmailAddress { get; set; }
        string PersonnelPhotoURL { get; set; }


        #endregion "Payroll"


        #region "Accounting"

        #region "Properties"

        bool IsUpdateSubsidiaryLedgersUponApproval { get; set; }
        int VoucherHeaderParticularsLength { get; set; }
        decimal CreditableTaxWithheld_2307_Rate { get; set; }
        decimal FinalTaxWithheld_2306_Rate { get; set; }
        int CreditableTaxWithheld_2307_AccountId { get; set; }
        int FinalTaxWithheld_2306_AccountId { get; set; }
        bool IsDoNotUpdateSubsidiaryLedgers { get; set; }
        int? DefaultAccountsReceivableNonTradeConfigId { get; set; }
        int? DefaultAccountsReceivableTradeConfigId { get; set; }
        bool IsDoNotChangeTransactionDate { get; set; }
        bool IsSuppressShowingOfVoucherSignature { get; set; }
        Enterprise.Types.GeneratedTypes.XPO.CompanyAccountingSetup CompanyAccountSetup { get; set; }
        Cashier LoggedCashier { get; set; }
        bool IsApprovalByAmountAllowed { get; set; }

        #endregion "Properties"

        #region "Methods"

        DevExpress.Xpo.DB.SelectedData GetVoucherHeaderView(string WhereClause = "");
        DevExpress.Xpo.DB.SelectedData GetVoucherHeaderView2(string strSQL, string WhereClause = "", Session session = null);
        CashRegisterTransactionDetail CashRegisterCashIN(int cashRegisterId, decimal CashInAmount, VoucherHeader voucherHeader, Session session = null, int? voucherDetailId = null, int? documentId = null, bool isModify = false, decimal netSalesAmount = 0, decimal amountTendered = 0, decimal changeAmount = 0, int salesHeaderId = 0, SalesHeader salesHeader = null, string paymentForm = "cash");
        CashRegisterTransactionDetail CashRegisterCashOUT(int cashRegisterId, decimal CashOutAmount, VoucherHeader voucherHeader, Session session = null, int? voucherDetailId = null);

        void AddColumnToAccountDetails<TEnterpriseDataset>(ref TEnterpriseDataset enterpriseDataset, string columnName, Type dataType);


        void AddColumn<TEnterpriseDataset>(ref TEnterpriseDataset enterpriseDataset, string columnName, Type dataType);

        bool IsVoucherBalanced(int voucherId, Session session = null);
        void UpdateSubsidiaryLedgers(int VoucherId, Personnel loggedPersonnel, bool IsForced = false);
        void UpdateSubsidiaryLedgers(int VoucherId, Personnel loggedPersonnel = null);
        decimal FixVoucherDebitSide(int voucherId);
        // bool IsSameAccountInfo<TcVoucherDetail>(this TcVoucherDetail voucherDetail, VoucherDetail accountToCompare, bool hasDebitValue = false, bool hasCreditValue = false);
        //TcVoucherDetail GetVoucherDetail<TcVoucherDetail>(this List<TcVoucherDetail> voucherDetailList, VoucherDetail accountToCompare, bool hasDebitValue = false, bool hasCreditValue = false, bool isAppend = false);
        VoucherHeader AdjustSalesEntry<TVoucherParameter>(TVoucherParameter app, bool isNotify = true, bool IsEdit = false, Session session = null);
        void CancelSpecialSubsidiary(VoucherHeader voucherHeader);
        bool CancelVoucher(int DocumentId, string Reason, bool IsNotify = false, bool IsTransactionOpen = false, Session session = null);
        //AccountTransactionDetails GetBalanceAmount(this VoucherHeader voucherHeader, Session session, decimal adjustmentAmount = 0);


        void RemoveLedgerEntry(VoucherHeader voucherHeader, bool IsDoNotUpdateLedger = false);
        List<VoucherAdjustDetail> GetAdjustmentByVoucherId(Stock stock, decimal qty, string serialNumbers, List<VoucherAdjustDetail> AdjustItems, int voucherId, decimal unitPrice, decimal unitCost, decimal unitTaxAmount, bool isSold = false, int referenceDocumentId = 0, int sourceDocumentId = 0);


        // TcVoucher CopyPropertyValuesFrom<TcVoucher>(this TcVoucher targetObject, VoucherHeader sourceObject);
        //TcVoucherDetail CopyPropertyValuesFrom<TcVoucherDetail>(this TcVoucherDetail targetObject, VoucherDetail sourceObject);

        decimal GetBalanceAmount(string[] documentIds, bool isPayable, Session session);
        TcVoucherDetail AddDebitDetail<TcVoucherDetail>(string DocCode, int AccountId, decimal Amount, decimal previousAmount = 0, string additionalInfo = "", int? accountsReceivableId = null, int? accountsReceivableNonTradeId = null, int? accountsPayableId = null, int? accountsPayableNonTradeId = null, int? customerId = null, int? contactId = null, int? clientId = null, int? personnelId = null, int? providerId = null, string remarks = null, int? accountsPayableConfigId = null, int? accountsReceivableConfigId = null, int? memberId = null, int? branchId = null, int? subsidiaryAccountId = null, int? costCenterId = null, int? departmentId = null, int? divisionId = null, int? sectionId = null, int? voucherDetailId = null);
        TcVoucherDetail AddCreditDetail<TcVoucherDetail>(string DocCode, int AccountId, decimal Amount, decimal previousAmount = 0, string additionalInfo = "", int? accountsReceivableId = null, int? accountsReceivableNonTradeId = null, int? accountsPayableId = null, int? accountsPayableNonTradeId = null, int? customerId = null, int? contactId = null, int? clientId = null, int? personnelId = null, int? providerId = null, string remarks = null, int? accountsPayableConfigId = null, int? accountsReceivableConfigId = null, int? memberId = null, int? branchId = null, int? subsidiaryAccountId = null, int? costCenterId = null, int? departmentId = null, int? divisionId = null, int? sectionId = null, int? voucherDetailId = null);
        VoucherHeader GenerateVoucher<TcVoucher>(TcVoucher voucherStruct, Session session = null);
      
        bool IsUpdateSubsidiaryLedgersUponChecked { get; set; }
        bool IsCheckingBankAccount<TcVoucherDetail>(ChartOfAccount acc, TcVoucherDetail drv, Session session = null);
        void PreviewVoucherByVoucherId(int voucherId, Session session = null);
        void PreviewVoucherByDocumentId(int documentId, Session session = null);
        #endregion "Methods"

        #endregion "Accounting"


           #region "Inventory"
        //StockReceivingCostingInfo GetCurrentARAdjustment<TEnterpriseDataset>(this TEnterpriseDataset enterpriseDataset, int salesVoucherId);
        //StockReceivingCostingInfo GetCurrentAPAdjustment<TEnterpriseDataset>(this TEnterpriseDataset enterpriseDataset, int apVoucherId);
        //List<StockReceivingCostingInfoWithPO> GetTotalWithPO<TEnterpriseDataset>(this TEnterpriseDataset enterpriseDataset, int transactionId);
        //List<StockReceivingCostingInfoWithoutPO> GetTotalWithoutPO<TEnterpriseDataset>(this TEnterpriseDataset enterpriseDataset, int transactionId);
        //List<StockReceivingCostingInfoBySalesInvoice> GetTotalBySalesInvoice<TEnterpriseDataset>(this TEnterpriseDataset enterpriseDataset);
        //object GetDRItems<TEnterpriseDataset>(this TEnterpriseDataset enterpriseDataset);

        bool IsEnableInventory { get; set; }
        bool IsIgnoreCosting { get; set; }
        bool IsAllowNegativeInventory { get; set; }
        string QuantityDisplayFormatString { get; set; }
        bool IsMergeConsignmentsOfTheSameProvider { get; set; }
        int? WarehouseCount { get; set; }
        XPCollection ButtonAssignments { get; set; }
        int BackTrackDaysAllowedForNonRecordedSerializedItemWithdrawal { get; set; }
        XPCollection Stocks { get; set; }
        XPCollection StockInventories { get; set; }
        System.Collections.ICollection StockInventoryList { get; set; }
        XPCollection StockList { get; set; }
        XPDataView ItemTrackingStatusLookup { get; set; }
        XPCollection<MeasurementUnit> UnitofMeasures { get; set; }
        int? DefaultStockIssuanceTypeId { get; set; }
        int? DefaultDeliveryIssuanceTypeId { get; set; }
        string DefaultStockReceiptMode { get; set; }
        string StockNamingConventionPrefix { get; set; }
        void GetQtyOrWeight(ref StockOutItem stockOutItem);
        //void GetQtyOrWeight<TStockTransactionDetail>(StockInventory inv, ref TStockTransactionDetail xctlStockTransactionDetail, ref xctlPOS xctlPOS1);
        //void ProcessKeyboardInput<TStockTransactionDetail>(string keyboardBufferValue, ref TStockTransactionDetail stockTransactionDetails, xctlPOS xctlPOS1 = null);
        //void ProcessStockReceiptItem<TStockTransactionDetail>(string keyboardBufferValue, StockReceiptDetail rrStock, ref TStockTransactionDetail stockTransactionDetails, xctlPOS xctlPOS1 = null, bool IsEditMode = false);
        void GetStockBySerialNumber<TStockTransactionDetail>(ref TStockTransactionDetail stockTransactionDetails);
        void ShowStockClass<TStockTransactionDetail>(ref TStockTransactionDetail stockTransactionDetails, string strInnerJoin = null, string strWhere = null);
        void ShowStockInventory<TStockTransactionDetail>(ref TStockTransactionDetail stockTransactionDetails, int stockClassId = 0, int warehouseId = 0, int hostBranchId = 0);
        void GetStockOutDetails<TStockTransactionDetail>(int stockInventoryId, ref TStockTransactionDetail stockTransactionDetails);

        void ButtonAssignmentsRefresh(Session session = null);
        Stock GetStockByStockId(int stockId, Session session = null);
        void ComputeCost(DevExpress.XtraGrid.Views.Grid.GridView gridView1, DevExpress.XtraGrid.Views.Base.CellValueChangedEventArgs e);
        void ComputeCost(DevExpress.XtraGrid.Views.Grid.GridView gridView1, DevExpress.XtraGrid.Views.Grid.CustomRowCellEditEventArgs e);
        void ComputePrice(DevExpress.XtraGrid.Views.Grid.GridView gridView1, DevExpress.XtraGrid.Views.Base.CellValueChangedEventArgs e);
        void ComputeCost(ref DataRowView Columns, bool IsBundleMode = false);
        void ComputePrice(ref DataRowView Columns);
        void ComputePrice(ref DataRow Columns);
        void ComputeCost(ref DataRow Columns, bool IsBundleMode = false);
        void ComputePrice(DataRow Columns);
        void ApplyCost(int stockReceiptDetailId);
        string GetInsideComponents(int stockId, string serialNumber, Session session = null);
        VoucherHeader GetAccountsByStockAndSerialNumber(int stockId, string serialNumber, out int voucherId, out decimal unitCost, out decimal unitPrice, out decimal unitCostTax, out bool isSold, out int referenceDocumentId, out int sourceDocumentId, Session session = null, int? customerId = null, int? providerId = null);
        void SaveToItemTracking<TStock, TStockInventory, TStockHeader, TStockDetail>(TStock stock, TStockInventory stockInventory, string serialNumbers, TStockHeader stockHeader, TStockDetail stockDetail, Session session, bool IsEdit) where TStock : Stock where TStockInventory : StockInventory where TStockHeader : XPCustomObject, new() where TStockDetail : XPCustomObject, new();
        string GetInsideComponentsDescription(int stockConversionHeaderId);
        void ShowItemTrackingStatusByStockReceiptDetailId(int? StockInventoryId, int? StockReceiptDetailId, Session session, bool IsLoadProvider = true);
        void ShowItemTrackingStatusBySalesReturnDetailId(int? StockInventoryId, int? SalesReturnDetailId, Session session, bool IsLoadProvider = true);
        void ShowItemTrackingStatusByStockInventoryId(int? StockInventoryId);
        void ShowItemTrackingStatusByStockMovementId(int? StockInventoryId, int StockMovementLedgerId, Session session);
        void ShowItemTrackingStatusBySerialNumbers(int? StockInventoryId, string serialNumbers, string position = "M");
        string GetSerialNumbers(Stock stock, string serialNumbers, int itemQty, out int itemCount, out string[] toBeSeparateSerialNumbers, bool IsEdit = true, int? StockReceiptDetailId = null, int QuantityLimit = 0);
        string GetSerialNumbersFromItemTracking(Stock stock, int StockInventoryId, string serialNumbers, out int itemCount, out decimal unitPrice, out decimal unitCost, out decimal freightCost, int? deliveryDetailId = null, int? stockIssuanceDetailId = null, int? stockReceiptDetailId = null, int? stockBeginningBalanceDetailId = null, int? salesDetailId = null, int? purchaseOrderDetailId = null, int? purchaseReturnDetailId = null, int? salesReturnDetailId = null, bool IsBegBal = false, bool IsEdit = false);
        string GetSerialNumbersFromStockReceipts(Stock stock, int StockInventoryId, string serialNumbers, out int itemCount, out decimal unitPrice, out decimal unitCost, out decimal freightCost, int? deliveryDetailId = null, int? stockIssuanceDetailId = null, int? stockReceiptDetailId = null, int? stockBeginningBalanceDetailId = null, bool IsBegBal = false);
        //void DeleteFromItemTracking(Stock stock, StockInventory stockInventory, Delivery deliveryHeader, DeliveryDetail deliveryDetail, ItemStatus itemStatus, Session session = null);
        //void UpdateItemTracking<TStock, TStockInventory, TDelivery, TDeliveryDetail>(TStock stock, TStockInventory stockInventory, string serialNumbers, TDelivery stockHeader, TDeliveryDetail stockDetail, ItemStatus itemStatus, int? stockMovementLedgerId = null, Session session = null, bool IsEdit = false, DataRowView MergeIntoStockRow = null) where TStock : Stock where TStockInventory : StockInventory where TDelivery : XPCustomObject, new() where TDeliveryDetail : XPCustomObject, new();

        #endregion "Inventory"

        #region "Entities"
        XPCollection Customers { get; set; }
        XPCollection Contacts { get; set; }
        XPCollection Persons { get; set; }
        XPCollection Providers { get; set; }
        #endregion "Entities"

        #region "LookupTables"

        XPCollection ChartOfAccounts { get; set; }

        XPDataView CustomerLookUp { get; set; }
        XPDataView ClientLookUp { get; set; }
        XPDataView ContactLookUp { get; set; }
        XPDataView SectionLookUp { get; set; }
        XPDataView DivisionLookUp { get; set; }
        XPDataView OfficeLookUp { get; set; }
        XPDataView DepartmentLookUp { get; set; }
        XPDataView JobPositionLookUp { get; set; }
        string ProviderClass { get; set; }
        XPDataView ProviderLookUp { get; set; }
        XPDataView MemberLookUp { get; set; }
        XPDataView PersonnelLookUp { get; set; }
        XPDataView ProvinceLookUp { get; set; }
        XPDataView BranchLookUp { get; set; }
        //TXPDataViewSubsidiary SubsidiaryLookUp<TXPDataViewSubsidiary> { get; set; }
        XPDataView ChartOfAccountLookUp { get; set; }
        XPDataView BankCodeLookUp { get; set; }

        void StockInventoryListRefresh();
        void StockListRefresh();
        XPDataView CustomerLookUpRefresh();
        void ContactLookUpRefresh();
        void SectionLookUpRefresh();
        void DivisionLookUpRefresh();
        void DepartmentLookUpRefresh();
        void JobPositionLookUpRefresh();
        void MemberLookUpRefresh();
        XPDataView ProviderLookUpRefresh(string providerClass = "GS");
        void PersonnelLookUpRefresh();
        void SubsidiaryAccountLookUpRefresh();
        void ChartOfAccountLookUpRefresh();
        void BankCodeLookUpRefresh();

        #endregion "LookupTables"

        //Enterprise.Controls.DataSources DataSessions { get; set; }

            #region "System Utilities"
        bool OpenDataStore();
        string AcquireSemaphore(int semaphoreID, string description, string ip_address, string mac_address, Session session = null);
        //string GetFields<TXPDataView>(this TXPDataView xpDataView, string prefix = null, DataTable sourceTableOrView = null);
        //System.Collections.Generic.List<StockReceivingCostingInfoWithPO> GetTotalByPurchaseOrder<TEnterpriseDataset>(this TEnterpriseDataset enterpriseDataset);
        T CopyToPoco<T>(XPCustomObject xpoObject) where T : new();
        T ConvertToPoco<T>(T xpoObject) where T : XPCustomObject, new();
        void LogError(Exception error, string userName = null, Session session = null);
        //bool IsInDesignMode(this DevExpress.XtraEditors.XtraUserControl control);
        //bool IsInDesignMode(this DevExpress.Xpo.XPDataView control);
        bool IsInDesignMode();
        void RecordLogin(Personnel pers);
        void DoLogOff();
        void ReadConfiguration();
        bool InitAppSettings(string[] args = null);
        IDataLayer GetDataLayer(DataSource dataSource, out DevExpress.Xpo.DB.ConnectionProviderSql DatabaseConnectionProvider, bool IsSafeThreadLayer = false, XPDictionary xpDictionary = null);
        void SetSettingsFolder();
        string SendSMS(string txtMessage = null, string phoneNo = null);
        void ChangePassword();
        bool DetectModem();
        Enterprise.Types.EntityInfo GetEntityInfo<THeader>(THeader stockHeader, Session session = null);
        void CopyToDataSet<T>(string viewName, string whereClause, ref T dataSet, UnitOfWork session = null) where T : DataSet, new();
        System.Threading.Tasks.Task CopyToDataSetAsync<T>(string viewName, T dataSet, string whereClause = null, UnitOfWork session = null) where T : DataSet, new();
        string DefaultLayoutConfigFolder { get; set; }
        string BackgroundImagePath { get; set; }
        //Configuration Config { get; set; }
        string DefaultSkinName { get; set; }
        object SMSClient { get; set; }
        DevExpress.Xpo.DB.MSSqlConnectionProvider DefaultDatabaseConnectionProvider { get; set; }
        bool ExplicitTransactionIsInProgress { get; set; }

        SecurityLog SecurityLog { get; set; }

        #endregion "System Utilities"

    }

    public interface ISystemSettings
    {
        #region "SystemSettings"

        Personnel LoggedPersonnel { get; set; }
        int DefaultPageWidth { get; set; }
        Company DefaultCompany { get; set; }
        ContactInfo CompanyContactInfo { get; set; }
        ContactInfo BranchContactInfo { get; set; }
        Branch DefaultBranch { get; set; }
        DateTime StartDate { get; set; }
        DateTime EndDate { get; set; }

        string NetworkFolder { get; set; }
        string System_MAC_Address { get; set; }
        string System_IP_Address { get; set; }
        bool IsUseProvider { get; set; }
        bool IsUseContact { get; set; }
        bool IsUsePersonnel { get; set; }
        bool IsUseCustomer { get; set; }
        bool IsEnableAccounting { get; set; }
        XPCollection AccessPermissions { get; set; }
        XPCollection PermissionDetails { get; set; }

        bool IsUseBranch { get; set; }
        bool IsUseMember { get; set; }
        bool IsUseClient { get; set; }
        bool IsUseSubsidiary { get; set; }
        bool IsUseDepartment { get; set; }
        bool IsUseDivision { get; set; }
        bool IsUseSection { get; set; }
        string CV_Filename { get; set; }
        string PO_Filename { get; set; }
        string DefaultUserName { get; set; }
        string DefaultPassword { get; set; }
        bool IsKeepUsernamePassword { get; set; }
        string LocalServerName { get; set; }
        string LocalDatabaseName { get; set; }
        string LocalUserName { get; set; }
        string LocalPassword { get; set; }
        Session LocalSession { get; set; }

        bool IsDoNotLoadLayout { get; set; }
        System.Data.SqlClient.SqlConnection DefaultSqlConnection { get; set; }
        string DefaultSqlConnectionString { get; set; }
        int HostBranchId { get; set; }
        string SettingsFolder { get; set; }
        bool IsConfigure { get; set; }
        bool IsDoNotHideNotAllowedItems { get; set; }
        bool IsPrintEpsonOnly { get; set; }
        bool IsFrontEndForFood { get; set; }

        string ServerName { get; set; }
        string DatabaseName { get; set; }
        string DBUserName { get; set; }
        string DBPassword { get; set; }
        bool IsTrustServerCertificate { get; set; }
        bool IsEncryptConnection { get; set; }
        int DatabaseConnectionTimeout { get; set; }
        bool IsEmailError { get; set; }
        string ReportSourceFolder { get; set; }
        string ReportOutputFolder { get; set; }
        string EmailSaveFolder { get; set; }


        #endregion "SystemSettings"

    }

    public interface ITimekeeping
    {
        #region "Timekeeping"
        Enterprise.Types.Generated.XPO.Timekeeping.TimekeepingSession ActiveTimekeepingSession { get; set; }
        bool IsAutoUpdateBiometricUserUponTimeDataDownload { get; set; }
        Enterprise.Types.Generated.XPO.Timekeeping.ShiftSchedule RegularShift { get; set; }
        string[] RestDays { get; set; }
        int MinimumOverTime { get; set; }
        string RegularShiftCode { get; set; }
        bool IsModemPresent { get; set; }

        #endregion "Timekeeping"

    }
}
