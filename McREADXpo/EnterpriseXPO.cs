using System;
using System.Collections;
using DevExpress.Xpo;
using DevExpress.Xpo.DB;
using DevExpress.Data.Filtering;
using System.Threading;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Linq;
using System.ServiceModel;
//using System.ServiceModel.Web;
using System.Runtime.Serialization;

namespace Enterprise.Types.GeneratedTypes.XPO
{
    /// <summary>
    /// Created: january 3, 2017 12:43
    /// Purpose: Contains the stock Inventory and Hot key assignment for Sales entry prdefined buttons
    /// </summary>
    /// 


    public struct StockOutItem
    {
        public StockInventory stockInventory
        {
            get;
            set;
        }

        public Stock stock
        {
            get;
            set;
        }

        public Decimal Quantity
        {
            get;
            set;
        }
        public string SerialNumbers
        {
            get;
            set;
        }

        public decimal UnitCost
        {
            get;
            set;
        }

        public decimal UnitPrice
        {
            get;
            set;
        }

        public decimal PercentDiscount
        {
            get;
            set;
        }

        public decimal DiscountAmount
        {
            get;
            set;
        }

        public bool IsTakeOut
        {
            get;
            set;
        }
        public bool IsTakeOUT { get; internal set; }
        public bool IsIgnoreCost
        {
            get;
            set;
        }

        public int? CustomerId
        {
            get;
            set;
        }
        public int? PersonnelId
        {
            get;
            set;
        }

        public int? ProviderId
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
        public int? ContactId
        {
            get;
            set;
        }

        public bool IsDealer
        {
            get;
            set;
        }

        public decimal FreightCost
        {
            get;
            set;
        }

        public int? StockReceiptDetailId
        {
            get;
            set;
        }

        public bool IsAborted
        {
            get;
            set;
        }
        public bool IsNotVATable { get; set; }
        public decimal UnitPriceDiscount { get; set; }
        public string IP_Address { get; set; }
        public string MachineName { get; set; }
        public string TransDate { get; set; }
        public string TransTime { get; set; }
        public decimal OnHand { get; set; }
        public decimal? TotalCostTaxExcluded { get; set; }
        public decimal? TotalCostTaxIncluded { get; set; }
        public decimal? TotalCost { get; set; }
        public int PurchaseOrderStockId { get; set; }
        public int PurchaseOrderId { get; set; }
        public int SalesReturnDetailId
        {
            get;
            set;
        }
        public int SalesReturnId
        {
            get;
            set;
        }
        public bool IsUnitCostTaxIncluded { get; set; }
        public bool IsTaxIncluded { get; set; }
        public int VoucherId { get; set; }
        public int HostBranchId { get; set; }
        public decimal? TotalVATAmount { get; set; }
    }


    public struct StockInItem
    {
        public StockInventory stockInventory
        {
            get;
            set;
        }

        public Stock stock
        {
            get;
            set;
        }

        public Decimal Quantity
        {
            get;
            set;
        }
        public string UnitOfMeasure
        {
            get;
            set;
        }

        public string SerialNumbers
        {
            get;
            set;
        }

        public decimal UnitCost
        {
            get;
            set;
        }

        public decimal UnitPrice
        {
            get;
            set;
        }

        public decimal UnitPriceTaxIncluded
        {
            get;
            set;
        }

        public decimal UnitPriceTaxExcluded
        {
            get;
            set;
        }

        public decimal UnitPriceDiscount
        {
            get;
            set;
        }

        public decimal PercentDiscount
        {
            get;
            set;
        }

        public decimal DiscountAmount
        {
            get;
            set;
        }

        public bool IsTakeOut
        {
            get;
            set;
        }
        public bool IsTakeOUT { get; internal set; }
        public bool IsIgnoreCost
        {
            get;
            set;
        }

        public int? CustomerId
        {
            get;
            set;
        }
        public int? PersonnelId
        {
            get;
            set;
        }

        public int? ProviderId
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
        public int? ContactId
        {
            get;
            set;
        }

        public bool IsDealer
        {
            get;
            set;
        }

        public decimal FreightCost
        {
            get;
            set;
        }

        public int? StockReceiptDetailId
        {
            get;
            set;
        }

        public bool IsAborted
        {
            get;
            set;
        }
        public bool IsNotVATable { get; set; }
        public string IP_Address { get; set; }
        public string MachineName { get; set; }
        public string TransDate { get; set; }
        public string TransTime { get; set; }
        public decimal OnHand { get; set; }
        public int TransactionId { get; set; }
        public XPCollection StockInventoryList { get; set; }
        public decimal RetailPrice { get; set; }
        public decimal WholesalePrice { get; set; }
        public int PackageId { get; set; }
        public string TagName { get; set; }
        public int WarehouseId { get; set; }
        public bool IsGiveAway { get; set; }
        public bool StoreAsPacked { get; set; }
        public int HostBranchId { get; set; }
        public DateTime ExpiryDate { get; set; }
        public decimal? TotalCostTaxExcluded { get; set; }
        public decimal? TotalCostTaxIncluded { get; set; }
        public decimal? TotalPriceTaxExcluded { get; set; }
        public decimal TotalSalesTax { get; set; }
        public decimal? TotalPriceTaxIncluded { get; set; }
        public decimal TotalCost { get; set; }
        public int SalesDetailId { get; set; }
        public int SalesHeaderId { get; set; }
        public bool IsTaxIncluded { get; set; }
        public bool IsUnitPriceTaxIncluded { get; set; }
        public bool UnitCostIsTaxIncluded { get; set; }
        
        public bool IsZeroRate { get; set; }
        public int VoucherId { get; set; }

        public int PurchaseOrderId
        {
            get;
            set;
        }

        public int PurchaseOrderStockId
        {
            get;
            set;
        }
        public decimal UnitSalesTax
        {
            get;
            set;
        }
    }



    public static class ConnectionHelper
    {

        static Type[] persistentTypes = new Type[] {
            typeof(AccountClass),
            typeof(AccountFamily),
            typeof(AccountingPeriod),
           // typeof(AccountingReportDetail),
            typeof(AccountingReportHeader),
            typeof(AccountsPayable),
            typeof(AccountsPayableConfig),
            typeof(AccountsPayableNonTrade),
            typeof(AccountsPayableNonTradeLedger),
            typeof(AccountsPayableTrade),
            typeof(AccountsPayableTradeLedger),
            typeof(AccountsReceivableConfig),
            typeof(AccountsReceivableNonTrade),
            typeof(AccountsReceivableNonTradeLedger),
            typeof(AccountsReceivableTrade),
            typeof(AccountsReceivableTradeLedger),
            //typeof(ALOBS),
            //typeof(ALOBSDetail),
            typeof(Bank),
            typeof(BankDeposit),
            typeof(Barangay),
            typeof(BeginningBalance),
            //typeof(BinaryNetwork),
            typeof(BinsCategory),
            typeof(Brand),
             typeof(BranchLedger),
             typeof(BranchSubsidiaryAccount),
             typeof(BuyerDiscount),
           typeof(CashForm),
            typeof(Cashier),
            typeof(CashMovementRegister),
            typeof(CashReceipt),
            typeof(CashReceiptDetail),
            typeof(CashRegister),
            typeof(CashRegisterTransactionDetail),
            typeof(ChartOfAccount),
            typeof(CheckPayment),
            typeof(CheckPrintSetting),
            typeof(CheckReceipt),
            typeof(CheckRegister),
            typeof(CityTown),
            typeof(Client),
            typeof(ClientCreditLimit),
            typeof(ClientDiscount),
            typeof(ClientLedger),
            //typeof(CollectionTally),
            //typeof(CollectionTallyDetail),
           // typeof(Collector),
            typeof(Company),
            typeof(CompanyAccountingSetup),
           // typeof(CompanyChartOfAccounts),
            typeof(CompanyDocument),
            typeof(Contact),
            typeof(ContactInfo),
            typeof(ContactLedger),
            typeof(CostCenter),
            //typeof(CReportPart),
            typeof(Customer),
            typeof(CustomerCreditLimit),
           // typeof(CustomerDiscount),
            typeof(CustomerLedger),
            //typeof(Deduction),
            //typeof(DeductionAdjustment),
            //typeof(DeductionAuthorization),
            //typeof(DeductionCategory),
            //typeof(DeductionJournal),
            //typeof(DeductionLedger),
            //typeof(DeductionLedgerHeader),
            //typeof(DeductionSetup),
            typeof(Delivery),
            typeof(DeliveryDetail),
            //typeof(Department),
            typeof(DepositedItem),
            //typeof(Division),
            typeof(DocumentMedia),
            typeof(DocumentLog),
            typeof(DocumentType),
            typeof(DocumentActionTaken),
            typeof(DocumentActionLog),
            //typeof(Enterprise.Types.Generated.XPO.Enterprise.Employee),
            //typeof(EmployeePayrollSetup),
            //typeof(Employment),
            //typeof(EmploymentLog),
            typeof(EntityType),
            //typeof(ExpenseAccount),
            typeof(ExpiryStock),
            //typeof(FinalTaxSetup),
            //typeof(GSIS),
            //typeof(HDMF),
            //typeof(HealthCareTaxExemption),
            //typeof(HouseModel),
            //typeof(HousingStatus),
            //typeof(HousingUnit),
            typeof(Incentive),
            //typeof(Income),
            //typeof(IncomeCategory),
            //typeof(IncomeJournal),
            //typeof(IncomeSetup),
            typeof(InventoryCostingMethod),
            typeof(InventoryExpiryDate),
            //typeof(ITWSetup),
            //typeof(JobPosition),
            typeof(JournalDetail),
            typeof(JournalDetailArchive),
            typeof(JournalHeader),
            typeof(JournalHeaderArchive),
            //typeof(Leave),
            typeof(VoucherTemplate),
            typeof(VoucherTemplateDetail),
            typeof(JV_Liquidation),
                        //typeof(LeaveCredit),
            //typeof(LeaveLedger),
            //typeof(LGUConfig),
            typeof(LoanRegister),
            typeof(Location),
            typeof(LocationType),
            typeof(MakeType),
            //typeof(Manhour),
            //typeof(ManhourDeduction),
            //typeof(ManhourJournal),
            typeof(MeasurementUnit),
            //typeof(ModuleInfo),
            typeof(Package),
            typeof(PackageAlias),
            typeof(PackageDetail),
            typeof(PackageType),
            //typeof(PagIBIG),
            //typeof(PayrollGroup),
            //typeof(PayrollJournal),
            //typeof(PayrollPeriod),
            //typeof(PayrollRegister),
            //typeof(PayrollReport),
            //typeof(PayrollSession),
            //typeof(PayrollTransaction),
            //typeof(PersonalServicesExpense),
            typeof(Personnel),
            typeof(PersonnelAction),
            typeof(PersonnelClass),
            typeof(PersonnelLedger),
            //typeof(PhilHealth),
            //typeof(Position),
            typeof(PriceQuotation),
            typeof(Provider),
            typeof(ProviderLedger),
            typeof(Province),
            typeof(PurchaseOrder),
            typeof(PurchaseOrderDetailForService),
            typeof(PurchaseOrderDetailForStock),
            typeof(PurchaseRequest),
            typeof(PurchaseRequestDetail),
            typeof(PurchaseReturn),
            typeof(PurchaseReturnDetail),
            typeof(Route),
            typeof(SalesDetail),
            typeof(SalesHeader),
            typeof(SalesOrder),
            typeof(SalesOrderDetail),
            typeof(SalesPerson),
            typeof(SalesRebate),
            typeof(SalesReturn),
            typeof(SalesReturnDetail),
            typeof(Section),
            typeof(SecurityLog),
            typeof(SecurityTag),
            typeof(SellingPrice),
            typeof(SellingPriceSetup),
            typeof(Service),
            typeof(ServiceDetail),
            typeof(ServiceQuotation),
            typeof(Semaphore),
            typeof(Stock),
            typeof(VendorDiscount),
            typeof(StockBeginningBalanceDetail),
            typeof(StockBeginningBalanceHeader),
            typeof(StockCategory),
            typeof(StockClass),
            typeof(StockClassBrand),
            typeof(StockClassCategory),
            typeof(StockClassUnitOfMeasure),
            typeof(StockFamily),
            typeof(StockGenericDescription),
            typeof(StockDefinitionRequest),
            typeof(StockGenericName),
            typeof(StockInventory),
            typeof(StockIssuance),
            typeof(StockIssuanceDetail),
            typeof(StockIssuanceType),
            typeof(StockMovementLedger),
            typeof(StockQuotation),
            typeof(StockReceipt),
            typeof(StockReceiptDetail),
            typeof(StockReOrder),
            typeof(StockReturnType),
            typeof(StockConversionDetail),
            typeof(StockConversionInDetail),
            typeof(StockConversion),
            typeof(StockConversionOutDetail),
          //typeof(SubDivision),
            typeof(SubsidiaryAccount),
            typeof(SubsidiarySetup),
            //typeof(TaxCode),
            typeof(TransactionLog),
            typeof(TrialBalanceArchive),
            typeof(TempTrialBalanceDetail),
            typeof(TrialBalanceDetail),
             typeof(TrialBalanceHeader),
            typeof(TrialBalanceHeaderArchive),
            //typeof(TripFuelDetail),
            //typeof(TripTicket),
            //typeof(TripTicketDetail),
            typeof(TypeOfCustomer),
            //typeof(TypeOfFuel),
            typeof(TypeOfMake),
            typeof(TypeOfMeasure),
            typeof(TypeOfStockIssuance),
            //typeof(TypeOfVehicle),
            //typeof(Vehicle),
            //typeof(VehicleDriver),
            typeof(VoucherDetail),
            typeof(VoucherHeader),
            //typeof(WageType),
            typeof(Warehouse),
            //typeof(LanguagesSpoken),
            //typeof(BillPeriod),
            //typeof(TrainingsAttended),
            //typeof(Agencies),
            //typeof(Languages),
            //typeof(MeritsAwardsReceived),
            typeof(CheckWithNoVoucher),
            //typeof(Rates),
            //typeof(TrainingTitles),
            //typeof(MeritsAwards),
            //typeof(WorkExperciences),
            //typeof(Subscriber),
            typeof(Branch),
            //typeof(Bill),
            //typeof(Biodata),
            //typeof(MeterReading),
            //typeof(SubscriberStatus),
            typeof(BranchDocumentCounter),
            //typeof(Schools),
            //typeof(ExaminationsPassed),
            //typeof(District),
            //typeof(SchoolsAttended),
            typeof(ErrorInfo),
            typeof(UserPermission),
            typeof(BankCodes),
            //typeof(PersonalBankInfo),
            typeof(Job),
            typeof(JobOrder),
            typeof(JobOrderDetail),
            //typeof(Dependent),
            //typeof(Batch),
            //typeof(LeaveSetup),
            //typeof(Office),
            //typeof(PayType),
            //typeof(SalaryGrade),
            //typeof(PHIC),
            typeof(StockAdjustment),
            typeof(StockAdjustmentDetail),
            typeof(StockRequest),
            typeof(StockRequestDetail),
            //typeof(MemberClass),
            //typeof(sysdiagrams),
            //typeof(FormulationHeader),
            typeof(FormulationDetail),
            typeof(ButtonAssignment),
            typeof(DataSource),
            typeof(CustomerSubsidiaryAccount),
            typeof(AdjustItems),
            typeof(PersonnelSubsidiaryAccount),
            typeof(Formulation),
            typeof(CashCount),
            typeof(ProviderSubsidiaryAccount),
            //typeof(CTHeaderView),
            //typeof(CustomerLedgerView),
            //typeof(CustomerViewByLocation),
            //typeof(DeductionDetailView),
            //typeof(DeductionJournalSumByPayrollIdAndDeductionIdView),
            //typeof(DeductionJournalView),
            //typeof(DeductionLedgerHeaderView),
            //typeof(DeductionSummaryView),
            //typeof(DeductionView),
            //typeof(DeliveryDetailView),
            //typeof(DRHeaderView),
            //typeof(EmployeeDeductionView),
            //typeof(EmployeeNamesDetailedView),
            //typeof(StockIssuanceDetailView),
            //typeof(EmployeeNamesView),
            //typeof(EmployeeNamesView2),
            //typeof(GovExpensesView),
            //typeof(HousingUnitsView),
            //typeof(IncomeJournalView),
            //typeof(IncomeSummaryView),
            //typeof(ItemizedDeduction),
            //typeof(ManagersView),
            //typeof(PayrollJournalSummaryView),
            //typeof(PayrollJournalView),
            //typeof(PayrollSessionsView),
            //typeof(PersonnelLedgerView),
            //typeof(PersonnelNamesView),
            //typeof(PersonnelView),
            //typeof(POHeaderView),
            //typeof(PQHeaderView),
            //typeof(PRHeaderView),
            //typeof(ProviderLedgerView),
            //typeof(ProviderView),
            //typeof(SRHeaderView),
            //typeof(StockClassBrandView),
            //typeof(StockClassCategoryView),
            //typeof(StockGenericDescriptionView),
            //typeof(StockGenericDescriptionView2),
            //typeof(StockInventoryLookUp),
            //typeof(StockInventoryStatusView),
            //typeof(StockInventoryView),
            //typeof(StockInventoryView1),
            //typeof(StockInventoryView12),
            //typeof(StockMovementLedgerView),
            //typeof(StockQuotationDetailedByPQView),
            //typeof(StockQuotationDetailedByPRView),
            //typeof(StockQuotationView),
            //typeof(StockReceiptView),
            //typeof(StockRequestDetailView),
            //typeof(StocksInConsignment),
            //typeof(StockViewByDescription),
            //typeof(TrialBalanceDetailSummary),
            //typeof(VoucherDetailView),
            //typeof(VoucherDetailView2),
            //typeof(VoucherHeaderView),
            //typeof(CustomerView),
            //typeof(DocumentInfoView),
            //typeof(IncomeView),
            //typeof(JobOrderView),
            //typeof(PRStockDetailsByGenericDescriptionView),
            //typeof(PRStockDetailsView),
            //typeof(PurchaseOrderDetailforStockView),
            //typeof(SalesViewByStockItem),
            //typeof(StockView),
            //typeof(TrialBalanceDetailView),
            //typeof(TrialBalanceSummaryByDocCodeView),
            //typeof(APNonTradeRegisterView),
            //typeof(APRegisterView),
            //typeof(APTradeRegisterView),
            //typeof(ClassNameView),
            //typeof(ARNonTradeRegisterView),
            //typeof(ARTradeRegisterView),
            //typeof(CashReceiptView),
            //typeof(CashRegisterTransactionDetailView),
            //typeof(StckIssuanceDetailView),
            //typeof(CashPosition),
            //typeof(CashReceiptHeaderView),
            //typeof(ChartOfAccountLookUpView),
            //typeof(ContactLedgerView),
            //typeof(ContactView),
            typeof(OrderExInclusion),
            typeof(ExInclusion),
            typeof(SellingPrice),
            typeof(ItemTracking),
            typeof(ItemTrackingLedger),
            typeof(ItemTrackingType),
            //typeof(WarrantyTracking),
            //typeof(ExpiryTracking),
            //typeof(DeletedStockMovementLedger),
            //typeof(AssetTracking),
            typeof(ItemTrackingStatus),
            //typeof(AccessPermission),
            //typeof(AccessPermissionDetail),
            typeof(StockInventoryToBeUpdated),
            //typeof(AccessRole),
            typeof(ContactSubsidiaryAccount),
            typeof(SubsidiaryAccount),
            typeof(SubsidiaryAccountLedger),
            typeof(SubsidiarySetup),
            typeof(StatementOfAccount),
            typeof(StatementOfAccountDetail)
            //typeof(StockMovementHeaderIssuance),
            //typeof(StockMovementHeaderSales),
            //typeof(StockMovementHeaderStockIN),
            //typeof(StockMovementHeaderStore),
            //typeof(StockReceiptHeaderView),
            //typeof(StoreItemsView),
            //typeof(StockIssuanceHeaderView),
            //typeof(ARTradeAccordingToStatementOfAccountView2),
            //typeof(BrandName),
            //typeof(StockMovementHeader),
            //typeof(StockReceiptDetailView),
            //typeof(ARTradeSummaryByCustomerMonthYear)
        };
        public static Type[] GetPersistentTypes()
        {
            Type[] copy = new Type[persistentTypes.Length];
            Array.Copy(persistentTypes, copy, persistentTypes.Length);
            return copy;
        }

        public static Type[] AddPersistentTypes(Type[] sourceTypes)
        {
            foreach (Type type in persistentTypes)
            {
                sourceTypes = sourceTypes.Append(type);
            }
            // Array.Copy(persistentTypes, sourceTypes, persistentTypes.Length);
            return sourceTypes;
        }

        public static T[] Append<T>(this T[] array, T item)
        {
            if (array == null)
            {
                return new T[] { item };
            }

            T[] result = new T[array.Length + 1];
            for (int i = 0; i < array.Length; i++)
            {
                result[i] = array[i];
            }

            result[array.Length] = item;
            return result;
        }

        static Type[] nonPersistentTypes = new Type[] {
            //typeof(Customer_GetByContactResult),
            //typeof(InsertALOBSByPayrollIdResult),
            //typeof(InsertALOBSDetailResult),
            //typeof(InsertIncomeWithPayroll_IdResult),
            //typeof(InsertPersonalServicesExpenseResult),
            //typeof(ProtectDeductionEditByEmployeeIdAndDeductionIdResult),
            //typeof(sp_GetTrialBalanceDetailResult),
            //typeof(StockMovementLedger_GetByIdResult),
            //typeof(TransactionLog_GetAllResult),
            //typeof(UpdateDeductionWithZeroValueByDeductionIdAndOfficeCodeResult),
            //typeof(UpdateIncomeByEmployeeIdAndIncomeIdResult),
            //typeof(GetAllEmployeeNamesResult),
            //typeof(GetAllFromDeductionSetupResult),
            //typeof(GetAllFromIncomeSetupResult),
            //typeof(GetAllFromPayrollJournalResult),
            //typeof(GetBatchByBatchCodeResult),
            //typeof(GetDeductionAmountByEmployeeIdAndDeductionIdResult),
            //typeof(GetDeductionAuthorizationByAuthorization_IDResult),
            //typeof(GetDeductionByEmployeeIdAndDeductionIdResult),
            //typeof(GetDeductionJournalByDeductionIdAndOfficeCodeResult),
            //typeof(GetDeductionJournalByDJournal_IDResult),
            //typeof(GetDeductionJournalViewByEmployeeIdAndPayrollIdResult),
            //typeof(GetDeductionJournalViewByPayroll_IDAndEmployee_IDResult),
            //typeof(GetDeductionSetupByActiveOnlyResult),
            //typeof(GetDeductionSetupByDeduction_IDResult),
            //typeof(GetDeductionTotalByEmployeeIdResult),
            //typeof(GetDeductionViewByDeductionIdResult),
            //typeof(GetDepartmentByDepartmentCodeResult),
            //typeof(GetDivisionByDepartmentCodeResult),
            //typeof(sp_helpdiagramsResult),
            //typeof(sp_helpdiagramdefinitionResult),
            //typeof(GetEmployeeBenefitsByEmployee_IDResult),
            //typeof(GetEmployeeByEmployee_IDResult),
            //typeof(GetEmployeeDeductionByEmployee_IDResult),
            //typeof(GetEmployeeNameByEmployeeIdResult),
            //typeof(GetEmployeeNamesDetailedViewByOfficeCodeResult),
            //typeof(GetEmploymentByEmploymentStatusResult),
            //typeof(GetFinalTaxSetupByMaximumTaxableAmountAndByMinimumTaxableAmountResult),
            //typeof(GetGovExpenseByPayrollIdResult),
            //typeof(GetGSISBySalaryRangeResult),
            //typeof(GetHDMFBySalaryRangeResult),
            //typeof(GetHealthCareTaxExemptionByEmployee_IDResult),
            //typeof(GetIncomeByEmployee_IDResult),
            //typeof(GetIncomeJournalByEmployee_IDAndByIncome_IDAndByPJournal_IDResult),
            //typeof(GetIncomeJournalViewByEmployeeIdAndPayrollIdResult),
            //typeof(GetITWSetupByPayTypeAndExemptionCodeAndSalaryResult),
            //typeof(GetJobPositionByJobPositionCodeResult),
            //typeof(GetManhourByEmployee_IDResult),
            //typeof(GetManhourByEmployee_IDAndPayroll_IDResult),
            //typeof(GetManhourDeductionByEmployee_IDAndPayroll_IDResult),
            //typeof(GetOfficebyOfficeCodeResult),
            //typeof(GetPayJournalSumbyPayrollIdResult),
            //typeof(GetPayListByOfficeCodeResult),
            //typeof(CashForm_GetAllResult),
            //typeof(GetPayrollJournalByEmployee_IDAndPayroll_IDResult),
            //typeof(GetPayrollJournalByPayroll_IDResult),
            //typeof(CashReceipt_GetAllResult),
            //typeof(GetPayrollJournalViewByEmployeeIdResult),
            //typeof(GetPayrollPeriodByPeriodResult),
            //typeof(GetPayrollSessionByPayroll_IDResult),
            //typeof(Company_GetAllResult),
            //typeof(GetPayrollSessionByPeriodResult),
            //typeof(GetPayrollSessionViewByPeriodAndProcessFlagResult),
            //typeof(GetPayrollSessionViewByProcessedFlagResult),
            //typeof(Contact_GetAllResult),
            //typeof(GetPHICBySalaryRangeResult),
            //typeof(GetSalaryGradeBySalaryGrade_IDResult),
            //typeof(GetTaxCodeByTaxExemptionCodeResult),
            //typeof(ContactInfo_GetAllResult),
            //typeof(GetTotalDeductionByEmployee_IDResult),
            //typeof(GetTrialBalanceDetailByDateRangeResult),
            //typeof(GetVoucherDetailByDateRangeResult)
        };
        public static Type[] GetNonPersistentTypes()
        {
            Type[] copy = new Type[nonPersistentTypes.Length];
            Array.Copy(nonPersistentTypes, copy, nonPersistentTypes.Length);

            return copy;
        }
#warning We recommend moving the connection string out of your source code (for instance, to a configuration file) to improve your application's maintainability and security.
        public const string ConnectionString = "XpoProvider=MSSqlServer;data source=127.0.0.1;user id=sa;password=cybergene;initial catalog=blankdb;Persist Security Info=true";
        public static void Connect(DevExpress.Xpo.DB.AutoCreateOption autoCreateOption, bool threadSafe = false)
        {
            if (threadSafe)
            {
                var provider = XpoDefault.GetConnectionProvider(ConnectionString, autoCreateOption);
                var dictionary = new DevExpress.Xpo.Metadata.ReflectionDictionary();
                dictionary.GetDataStoreSchema(persistentTypes);
                dictionary.CollectClassInfos(nonPersistentTypes);
                XpoDefault.DataLayer = new ThreadSafeDataLayer(dictionary, provider);
            }
            else
            {
                XpoDefault.DataLayer = XpoDefault.GetDataLayer(ConnectionString, autoCreateOption);
            }
            XpoDefault.Session = null;
        }
        public static DevExpress.Xpo.DB.IDataStore GetConnectionProvider(DevExpress.Xpo.DB.AutoCreateOption autoCreateOption)
        {
            return XpoDefault.GetConnectionProvider(ConnectionString, autoCreateOption);
        }
        public static DevExpress.Xpo.DB.IDataStore GetConnectionProvider(DevExpress.Xpo.DB.AutoCreateOption autoCreateOption, out IDisposable[] objectsToDisposeOnDisconnect)
        {
            return XpoDefault.GetConnectionProvider(ConnectionString, autoCreateOption, out objectsToDisposeOnDisconnect);
        }
        public static IDataLayer GetDataLayer(DevExpress.Xpo.DB.AutoCreateOption autoCreateOption)
        {
            return XpoDefault.GetDataLayer(ConnectionString, autoCreateOption);
        }
    }




    public partial class ButtonAssignment : XPCustomObject
    {

        //string fButtonName;
        //[Key]
        //public string ButtonName
        //{
        //    get { return fButtonName; }
        //    set { SetPropertyValue<string>("ButtonName", ref fButtonName, value); }
        //}
        public struct CompoundKey1Struct
        {
            [Persistent("InstanceName")]
            public string InstanceName { get; set; }
            [Persistent("ButtonName")]
            public string ButtonName { get; set; }
            [Persistent("BranchId")]
            public int BranchId { get; set; }
            [Persistent("PageId")]
            public int PageId { get; set; }
        }
        [Key, Persistent]
        public CompoundKey1Struct CompoundKey1;

        //int? fPageNumber;
        //public int? PageId
        //{
        //    get { return fPageNumber; }
        //    set { SetPropertyValue<int?>("PageNumber", ref fPageNumber, value); }
        //}

        int? fStockInventoryId;
        public int? StockInventoryId
        {
            get { return fStockInventoryId; }
            set { SetPropertyValue<int?>("StockInventoryId", ref fStockInventoryId, value); }
        }

        int? fStockId;
        public int? StockId
        {
            get { return fStockId; }
            set { SetPropertyValue<int?>("StockId", ref fStockId, value); }
        }

        int? fStockClassId;
        public int? StockClassId
        {
            get { return fStockClassId; }
            set { SetPropertyValue<int?>("StockClassId", ref fStockClassId, value); }
        }

        string fClassName;
        public string ClassName
        {
            get { return fClassName; }
            set { SetPropertyValue<string>("ClassName", ref fClassName, value); }
        }

        int? fStockCategoryId;
        public int? StockCategoryId
        {
            get { return fStockCategoryId; }
            set { SetPropertyValue<int?>("StockCategoryId", ref fStockCategoryId, value); }
        }

        string fCategoryName;
        public string CategoryName
        {
            get { return fCategoryName; }
            set { SetPropertyValue<string>("CategoryName", ref fCategoryName, value); }
        }

        int? fAccountId;
        public int? AccountId
        {
            get { return fAccountId; }
            set { SetPropertyValue<int?>("AccountId", ref fAccountId, value); }
        }

        string fAccountName;
        public string AccountName
        {
            get { return fAccountName; }
            set { SetPropertyValue<string>("AccountName", ref fAccountName, value); }
        }

        string fShortDescription;
        public string ShortDescription
        {
            get { return fShortDescription; }
            set { SetPropertyValue<string>("ShortDescription", ref fShortDescription, value); }
        }

        int? fButtonForeColor;
        public int? ButtonForeColor
        {
            get { return fButtonForeColor; }
            set { SetPropertyValue<int?>("ButtonForeColor", ref fButtonForeColor, value); }
        }

        int? fButtonColor;
        public int? ButtonColor
        {
            get { return fButtonColor; }
            set { SetPropertyValue<int?>("ButtonColor", ref fButtonColor, value); }
        }

        int? fButtonColor2;
        public int? ButtonColor2
        {
            get { return fButtonColor2; }
            set { SetPropertyValue<int?>("ButtonColor2", ref fButtonColor2, value); }
        }

        int fHotKey;
        public int HotKey
        {
            get { return fHotKey; }
            set { SetPropertyValue<int>("HotKey", ref fHotKey, value); }
        }
        byte[] fImage;
        public byte[] Image
        {
            get { return fImage; }
            set { SetPropertyValue<byte[]>("Image", ref fImage, value); }
        }

        string fRemarks;
        [Size(50)]
        public string Remarks
        {
            get { return fRemarks; }
            set { SetPropertyValue<string>("Remarks", ref fRemarks, value); }
        }

        string fFontAsString;
        [Size(50)]
        public string FontAsString
        {
            get { return fFontAsString; }
            set { SetPropertyValue<string>("FontAsString", ref fFontAsString, value); }
        }

        int? fDestinationPageId;
        public int? DestinationPageId
        {
            get { return fDestinationPageId; }
            set { SetPropertyValue<int?>("DestinationPageId", ref fDestinationPageId, value); }
        }

        bool fIsPageGroup;
        public bool IsPageGroup
        {
            get { return fIsPageGroup; }
            set { SetPropertyValue<bool>("IsPageGroup", ref fIsPageGroup, value); }
        }

        int? fPartnerAccountId;
        public int? PartnerAccountId
        {
            get { return fPartnerAccountId; }
            set { SetPropertyValue<int?>("PartnerAccountId", ref fPartnerAccountId, value); }
        }

        string fPartnerAccountName;
        
        public string PartnerAccountName
        {
            get { return fPartnerAccountName; }
            set { SetPropertyValue<string>("PartnerAccountName", ref fPartnerAccountName, value); }
        }

        public static ButtonAssignment GetByButtonByNameAndBranchIdAndPageIdAndInstanceName(string buttonName, string instanceName, int branchId, int pageId, Session session = null)
        {
            if (session == null)
            { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }
            ButtonAssignment.CompoundKey1Struct key = new CompoundKey1Struct();
            key.InstanceName = instanceName;
            key.ButtonName = buttonName;
            key.PageId = pageId;
            key.BranchId = branchId;

            return (ButtonAssignment)session.GetObjectByKey(typeof(ButtonAssignment), key);
        }

        public static ButtonAssignment GetByButtonName(string buttonName, int? pageId, string instanceName, Session session = null)
        {
            if (session == null)
            { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }
            string criteria = "ButtonName='" + buttonName + "' AND PageId=" + pageId.ToString() + " InstanceName='" + instanceName + "'";
            XPCollection ButtonAssignmentList = new XPCollection(new Session(), typeof(ButtonAssignment), CriteriaOperator.Parse(criteria));

            if (ButtonAssignmentList.Count == 0)
                return null;
            else
                return ButtonAssignmentList[0] as ButtonAssignment;
        }
        public static XPCollection GetByPageId(Int32 pageId, string instanceName, int branchId, Session session = null)
        {
            if (session == null)
            { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }

            string criteria = "CompoundKey1.PageId=" + pageId.ToString() + "  And CompoundKey1.InstanceName='" + instanceName + "' And CompoundKey1.BranchId=" + branchId;

            XPCollection ButtonAssignmentList = new XPCollection(session, typeof(ButtonAssignment), CriteriaOperator.Parse(criteria));

            return ButtonAssignmentList;
        }

        public static XPCollection GetAllButtonAssignments(int branchId, Session session = null)
        {
            if (session == null)
            { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }
            string criteria = "CompoundKey.BranchId=" + branchId;
            XPCollection ButtonAssignmentList = new XPCollection(session, typeof(ButtonAssignment), CriteriaOperator.Parse(criteria));

            return ButtonAssignmentList;
        }

        public static XPCollection GetButtonAssignmentByBranchId(int BranchId, Session session = null)
        {
            if (session == null)
            { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }

            string criteria = "CompoundKey.BranchId = " + BranchId;
            XPCollection ButtonAssignmentList = new XPCollection(session, typeof(ButtonAssignment), CriteriaOperator.Parse(criteria));

            return ButtonAssignmentList;



        }

        public ButtonAssignment GetByAccountId(Int32 AccountId)
        {
            string criteria = "AccountId=" + AccountId.ToString();
            XPCollection ButtonAssignmentList = new XPCollection(new Session(), typeof(ButtonAssignment), CriteriaOperator.Parse(criteria));

            return ButtonAssignmentList[0] as ButtonAssignment;
        }
        public ButtonAssignment GetByStockInventoryId(Int32 StockInventoryId)
        {
            string criteria = "StockInventoryId=" + StockInventoryId.ToString();
            XPCollection ButtonAssignmentList = new XPCollection(new Session(), typeof(ButtonAssignment), CriteriaOperator.Parse(criteria));

            return ButtonAssignmentList[0] as ButtonAssignment;
        }


        public static int GetLastPageId(Session session = null)
        {
            if (session == null)
            { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }

            string strSQL = "SELECT DISTINCT TOP 1 DestinationPageId FROM ButtonAssignment ORDER BY DestinationPageId DESC ";

            return Convert.ToInt32(session.ExecuteScalar(strSQL));
        }


        public ButtonAssignment() : base(new Session()) { }
        public ButtonAssignment(Session session) : base(session) { }
        public override void AfterConstruction() { base.AfterConstruction(); }
    }

    [DataContract]
    public partial class AdjustItems : XPCustomObject
    {
        // Fields...
        private string _AccountName;
        private int _AdjustId;
        private int _SortOrder;
        private int _AccountId;
        private string _AdjustItem;

        [Key(true)]
        public int AdjustId
        {
            get
            {
                return _AdjustId;
            }
            set
            {
                SetPropertyValue("AdjustId", ref _AdjustId, value);
            }
        }

        public string AccountName
        {
            get
            {
                return _AccountName;
            }
            set
            {
                SetPropertyValue("AccountName", ref _AccountName, value);
            }
        }
        [Size(15)]
        public string AdjustItem
        {
            get
            {
                return _AdjustItem;
            }
            set
            {
                SetPropertyValue("AdjustItem", ref _AdjustItem, value);
            }
        }

        public int SortOrder
        {
            get
            {
                return _SortOrder;
            }
            set
            {
                SetPropertyValue("SortOrder", ref _SortOrder, value);
            }
        }

        public int AccountId
        {
            get
            {
                return _AccountId;
            }
            set
            {
                SetPropertyValue("AccountId", ref _AccountId, value);
            }
        }

        public static AdjustItems GetByAccountId(int AccountId)
        {
            string criteria = "AccountId='" + AccountId.ToString() + "'";
            XPCollection adjList = new XPCollection(new Session(), typeof(AdjustItems), CriteriaOperator.Parse(criteria));
            if (adjList.Count > 0)
                return adjList[0] as AdjustItems;
            else
                return null;
        }

        public AdjustItems() : base(new Session()) { }
        public AdjustItems(Session session) : base(session) { }
        public override void AfterConstruction() { base.AfterConstruction(); }
    }

    public partial class BankCodes : XPCustomObject
    {
        // Fields...
        private string _BankCode;

        [Key(false)]
        public string BankCode
        {
            get
            {
                return _BankCode;
            }
            set
            {
                SetPropertyValue("BankCode", ref _BankCode, value);
            }
        }
        public BankCodes() : base(new Session()) { }
        public BankCodes(Session session) : base(session) { }
        public override void AfterConstruction() { base.AfterConstruction(); }
    }

    public partial class jobOrder : XPCustomObject
    {
        // Fields...

        private string _ReferenceDoc;
        private int _TransactedBy;
        private bool _IsCancelled;
        private int _DocumentId;
        private bool _IsServed;
        private string _Remarks;
        private int _ContactId;
        private DateTime _RequiredDate;
        private DateTime _TransactionDate;
        private int _JobOrderId;
        [Key(true)]
        public int JobOrderId
        {
            get
            {
                return _JobOrderId;
            }
            set
            {
                SetPropertyValue("JobOrderId", ref _JobOrderId, value);
            }
        }


        Nullable<int> fCustomerId;
        public Nullable<int> CustomerId
        {
            get { return fCustomerId; }
            set { SetPropertyValue<Nullable<int>>("CustomerId", ref fCustomerId, value); }
        }
        int fTotalQuantity;

        Nullable<int> fMemberId;
        public Nullable<int> MemberId
        {
            get { return fMemberId; }
            set { SetPropertyValue<Nullable<int>>("MemberId", ref fMemberId, value); }
        }

        Nullable<int> fSubsidiaryAccountId;
        public Nullable<int> SubsidiaryAccountId
        {
            get { return fSubsidiaryAccountId; }
            set { SetPropertyValue<Nullable<int>>("SubsidiaryAccountId", ref fSubsidiaryAccountId, value); }
        }

        public DateTime TransactionDate
        {
            get
            {
                return _TransactionDate;
            }
            set
            {
                SetPropertyValue("TransactionDate", ref _TransactionDate, value);
            }
        }

        public DateTime RequiredDate
        {
            get
            {
                return _RequiredDate;
            }
            set
            {
                SetPropertyValue("RequiredDate", ref _RequiredDate, value);
            }
        }

        int? fBranchId;
        public int? BranchId
        {
            get { return fBranchId; }
            set { SetPropertyValue<int?>("BranchId", ref fBranchId, value); }
        }

        int? fHostBranchId;
        public int? HostBranchId
        {
            get { return fHostBranchId; }
            set { SetPropertyValue<int?>("HostBranchId", ref fHostBranchId, value); }
        }


        int? fPersonnelId;
        public int? PersonnelId
        {
            get { return fPersonnelId; }
            set { SetPropertyValue<int?>("PersonnelId", ref fPersonnelId, value); }
        }

        int? fContactId;
        public int? ContactId
        {
            get { return fContactId; }
            set { SetPropertyValue<int?>("ContactId", ref fContactId, value); }
        }

        int? fProviderId;
        public int? ProviderId
        {
            get { return fProviderId; }
            set { SetPropertyValue<int?>("ProviderId", ref fProviderId, value); }
        }

        int? fClientId;
        public int? ClientId
        {
            get { return fClientId; }
            set { SetPropertyValue<int?>("ClientId", ref fClientId, value); }
        }

        public string Remarks
        {
            get
            {
                return _Remarks;
            }
            set
            {
                SetPropertyValue("Remarks", ref _Remarks, value);
            }
        }


        public bool IsServed
        {
            get
            {
                return _IsServed;
            }
            set
            {
                SetPropertyValue("IsServed", ref _IsServed, value);
            }
        }


        public int DocumentId
        {
            get
            {
                return _DocumentId;
            }
            set
            {
                SetPropertyValue("DocumentId", ref _DocumentId, value);
            }
        }


        public bool IsCancelled
        {
            get
            {
                return _IsCancelled;
            }
            set
            {
                SetPropertyValue("IsCancelled", ref _IsCancelled, value);
            }
        }


        public string ReferenceDoc
        {
            get
            {
                return _ReferenceDoc;
            }
            set
            {
                SetPropertyValue("ReferenceDoc", ref _ReferenceDoc, value);
            }
        }

        public int TransactedBy
        {
            get
            {
                return _TransactedBy;
            }
            set
            {
                SetPropertyValue("TransactedBy", ref _TransactedBy, value);
            }
        }

        byte fJOStatus;
        public byte JOStatus
        {
            get { return fJOStatus; }
            set { SetPropertyValue<byte>("JOStatus", ref fJOStatus, value); }
        }


        string fDeliveryDocumentIds;
        public string DeliveryDocumentIds
        {
            get { return fDeliveryDocumentIds; }
            set { SetPropertyValue<string>("DeliveryDocumentIds", ref fDeliveryDocumentIds, value); }
        }


        int? fCostCenterId;
        public int? CostCenterId
        {
            get { return fCostCenterId; }
            set { SetPropertyValue<int?>("CostCenterId", ref fCostCenterId, value); }
        }


        public jobOrder() : base(new Session()) { }
        public jobOrder(Session session) : base(session) { }
        public override void AfterConstruction() { base.AfterConstruction(); }
    }

    public partial class JobOrder : XPCustomObject
    {
        int? transactionId;
        int fSalesHeaderId;
        private DateTime _RequiredDate;

        private int _JobOrderId;
        [Key(true)]
        public int JobOrderId
        {
            get
            {
                return _JobOrderId;
            }
            set
            {
                SetPropertyValue("JobOrderId", ref _JobOrderId, value);
            }
        }
        int fDocumentId;
        public int DocumentId
        {
            get { return fDocumentId; }
            set { SetPropertyValue<int>("DocumentId", ref fDocumentId, value); }
        }
        Nullable<int> fSalesOrderId;
        public Nullable<int> SalesOrderId
        {
            get { return fSalesOrderId; }
            set { SetPropertyValue<Nullable<int>>("SalesOrderId", ref fSalesOrderId, value); }
        }

        Nullable<int> fDeliveryId;
        public Nullable<int> DeliveryId
        {
            get { return fDeliveryId; }
            set { SetPropertyValue<Nullable<int>>("DeliveryId", ref fDeliveryId, value); }
        }

        string fDeliveryDocumentIds;
        public string DeliveryDocumentIds
        {
            get { return fDeliveryDocumentIds; }
            set { SetPropertyValue<string>("DeliveryDocumentIds", ref fDeliveryDocumentIds, value); }
        }

        int? fSourceBranchId;
        public int? SourceBranchId
        {
            get { return fSourceBranchId; }
            set { SetPropertyValue<int?>("SourceBranchId", ref fSourceBranchId, value); }
        }
        string fNameOfBuyer;
        [Size(75)]
        public string NameOfBuyer
        {
            get { return fNameOfBuyer; }
            set { SetPropertyValue<string>("NameOfBuyer", ref fNameOfBuyer, value); }

        }
        Nullable<int> fBuyerContactInfoId;
        public Nullable<int> BuyerContactInfoId
        {
            get { return fBuyerContactInfoId; }
            set { SetPropertyValue<Nullable<int>>("BuyerContactInfoId", ref fBuyerContactInfoId, value); }
        }

        string fReferenceDoc;
        [Size(25)]
        public string ReferenceDoc
        {
            get { return fReferenceDoc; }
            set { SetPropertyValue<string>("ReferenceDoc", ref fReferenceDoc, value); }
        }

        DateTime fDocReceiptDate;
        public DateTime DocReceiptDate
        {
            get { return fDocReceiptDate; }
            set { SetPropertyValue<DateTime>("DocReceiptDate", ref fDocReceiptDate, value); }
        }


        public DateTime RequiredDate
        {
            get
            {
                return _RequiredDate;
            }
            set
            {
                SetPropertyValue("RequiredDate", ref _RequiredDate, value);
            }
        }


        int? fPaymentTerms;
        public int? PaymentTerms
        {
            get { return fPaymentTerms; }
            set { SetPropertyValue<int?>("PaymentTerms", ref fPaymentTerms, value); }
        }

        Nullable<int> fCustomerId;
        public Nullable<int> CustomerId
        {
            get { return fCustomerId; }
            set { SetPropertyValue<Nullable<int>>("CustomerId", ref fCustomerId, value); }
        }
        int? fContactId;
        public int? ContactId
        {
            get { return fContactId; }
            set { SetPropertyValue<int?>("ContactId", ref fContactId, value); }
        }
        int? fPersonnelId;
        public int? PersonnelId
        {
            get { return fPersonnelId; }
            set { SetPropertyValue<int?>("PersonnelId", ref fPersonnelId, value); }
        }

        int? fClientId;
        public int? ClientId
        {
            get { return fClientId; }
            set { SetPropertyValue<int?>("ClientId", ref fClientId, value); }
        }

        int? fBranchId;
        public int? BranchId
        {
            get { return fBranchId; }
            set { SetPropertyValue<int?>("BranchId", ref fBranchId, value); }
        }
        int? fSubsidiaryAccountId;
        public int? SubsidiaryAccountId
        {
            get { return fSubsidiaryAccountId; }
            set { SetPropertyValue<int?>("SubsidiaryAccountId", ref fSubsidiaryAccountId, value); }
        }

        DateTime fTransactionDate;
        public DateTime TransactionDate
        {
            get { return fTransactionDate; }
            set { SetPropertyValue<DateTime>("TransactionDate", ref fTransactionDate, value); }
        }
        char fSalesType;
        public char SalesType
        {
            get { return fSalesType; }
            set { SetPropertyValue<char>("SalesType", ref fSalesType, value); }
        }
        decimal fGrossAmount;
        public decimal GrossAmount
        {
            get { return fGrossAmount; }
            set { SetPropertyValue<decimal>("GrossAmount", ref fGrossAmount, value); }
        }
        decimal fTotalSalesTax;
        public decimal TotalSalesTax
        {
            get { return fTotalSalesTax; }
            set { SetPropertyValue<decimal>("TotalSalesTax", ref fTotalSalesTax, value); }
        }

        decimal fNetOfVAT;
        public decimal NetOfVAT
        {
            get { return fNetOfVAT; }
            set { SetPropertyValue<decimal>("NetOfVAT", ref fNetOfVAT, value); }
        }

        decimal fTotalDiscount;
        public decimal TotalDiscount
        {
            get { return fTotalDiscount; }
            set { SetPropertyValue<decimal>("TotalDiscount", ref fTotalDiscount, value); }
        }

        decimal? fVATBeforeDiscount;
        public decimal? VATBeforeDiscount
        {
            get { return fVATBeforeDiscount; }
            set { SetPropertyValue<decimal?>("VATBeforeDiscount", ref fVATBeforeDiscount, value); }
        }


        decimal? fVATAfterDiscount;
        public decimal? VATAfterDiscount
        {
            get { return fVATAfterDiscount; }
            set { SetPropertyValue<decimal?>("VATAfterDiscount", ref fVATAfterDiscount, value); }
        }

        decimal fNetAmount;
        public decimal NetAmount
        {
            get { return fNetAmount; }
            set { SetPropertyValue<decimal>("NetAmount", ref fNetAmount, value); }
        }


        bool fSaleIsCash;
        public bool SaleIsCash
        {
            get { return fSaleIsCash; }
            set { SetPropertyValue<bool>("SaleIsCash", ref fSaleIsCash, value); }
        }
        int fTransactedBy;
        public int TransactedBy
        {
            get { return fTransactedBy; }
            set { SetPropertyValue<int>("TransactedBy", ref fTransactedBy, value); }
        }
        bool fIsDiscountByItem;
        public bool IsDiscountByItem
        {
            get { return fIsDiscountByItem; }
            set { SetPropertyValue<bool>("IsDiscountByItem", ref fIsDiscountByItem, value); }
        }
        bool fIsCancelled;
        public bool IsCancelled
        {
            get { return fIsCancelled; }
            set { SetPropertyValue<bool>("IsCancelled", ref fIsCancelled, value); }
        }

        public int? TransactionId
        {
            get => transactionId;
            set => SetPropertyValue(nameof(TransactionId), ref transactionId, value);
        }

        int? fMemberId;
        public int? MemberId
        {
            get { return fMemberId; }
            set { SetPropertyValue<int?>("MemberId", ref fMemberId, value); }
        }
        int? fProviderId;
        public int? ProviderId
        {
            get { return fProviderId; }
            set { SetPropertyValue<int?>("ProviderId", ref fProviderId, value); }
        }
        int? fHostBranchId;
        public int? HostBranchId
        {
            get { return fHostBranchId; }
            set { SetPropertyValue<int?>("HostBranchId", ref fHostBranchId, value); }
        }
        decimal? fVATableSales;
        public decimal? VATableSales
        {
            get { return fVATableSales; }
            set { SetPropertyValue<decimal?>("VATableSales", ref fVATableSales, value); }
        }
        decimal? fVATExemptSales;
        public decimal? VATExemptSales
        {
            get { return fVATExemptSales; }
            set { SetPropertyValue<decimal?>("VATExemptSales", ref fVATExemptSales, value); }
        }
        decimal? fZeroRatedSales;
        public decimal? ZeroRatedSales
        {
            get { return fZeroRatedSales; }
            set { SetPropertyValue<decimal?>("ZeroRatedSales", ref fZeroRatedSales, value); }
        }

        bool fIsUploaded;
        public bool IsUploaded
        {
            get { return fIsUploaded; }
            set { SetPropertyValue<bool>("IsUploaded", ref fIsUploaded, value); }
        }


        byte? fStatus;
        public byte? Status
        {
            get { return fStatus; }
            set { SetPropertyValue<byte?>("Status", ref fStatus, value); }
        }


        string fRemarks;
        [Size(254)]
        public string Remarks
        {
            get { return fRemarks; }
            set { SetPropertyValue<string>("Remarks", ref fRemarks, value); }
        }

        //int? fSellerId;
        //public int? SellerId
        //{
        //    get { return fSellerId; }
        //    set { SetPropertyValue<int?>("SellerId", ref fSellerId, value); }
        //}


        int? fCostCenterId;
        public int? CostCenterId
        {
            get { return fCostCenterId; }
            set { SetPropertyValue<int?>("CostCenterId", ref fCostCenterId, value); }
        }


        int? fARVoucherId;
        public int? ARVoucherId
        {
            get { return fARVoucherId; }
            set { SetPropertyValue<int?>("ARVoucherId", ref fARVoucherId, value); }
        }


        int? fDepartmentId;
        public int? DepartmentId
        {
            get { return fDepartmentId; }
            set { SetPropertyValue<int?>("DepartmentId", ref fDepartmentId, value); }
        }

        int? fDivisionId;
        public int? DivisionId
        {
            get { return fDivisionId; }
            set { SetPropertyValue<int?>("DivisionId", ref fDivisionId, value); }
        }
        int? fSectionId;
        public int? SectionId
        {
            get { return fSectionId; }
            set { SetPropertyValue<int?>("SectionId", ref fSectionId, value); }
        }

        public JobOrder(Session session) : base(session) { }
        public JobOrder() : base(new Session()) { }
        public override void AfterConstruction() { base.AfterConstruction(); }
    }


    public partial class JobOrderDetail : XPCustomObject
    {
        int fJobOrderDetailId;
        [Key(true)]
        public int JobOrderDetailId
        {
            get { return fJobOrderDetailId; }
            set { SetPropertyValue<int>("JobOrderDetailId", ref fJobOrderDetailId, value); }
        }
        int fJobOrderId;
        public int JobOrderId
        {
            get { return fJobOrderId; }
            set { SetPropertyValue<int>("JobOrderId", ref fJobOrderId, value); }
        }
        int? fInventoryId;
        public int? InventoryId
        {
            get { return fInventoryId; }
            set { SetPropertyValue<int?>("InventoryId", ref fInventoryId, value); }
        }
        Nullable<int> fPackageId;
        public Nullable<int> PackageId
        {
            get { return fPackageId; }
            set { SetPropertyValue<Nullable<int>>("PackageId", ref fPackageId, value); }
        }
        Nullable<int> fStockId;
        public Nullable<int> StockId
        {
            get { return fStockId; }
            set { SetPropertyValue<Nullable<int>>("StockId", ref fStockId, value); }
        }

        Nullable<int> fJobId;
        public Nullable<int> JobId
        {
            get { return fJobId; }
            set { SetPropertyValue<Nullable<int>>("JobId", ref fJobId, value); }
        }


        Nullable<int> fStartSeries;
        public Nullable<int> StartSeries
        {
            get { return fStartSeries; }
            set { SetPropertyValue<Nullable<int>>("StartSeries", ref fStartSeries, value); }
        }

        Nullable<int> fEndSeries;
        public Nullable<int> EndSeries
        {
            get { return fEndSeries; }
            set { SetPropertyValue<Nullable<int>>("EndSeries", ref fEndSeries, value); }
        }



        int? fStockMovementId;
        public int? StockMovementId
        {
            get { return fStockMovementId; }
            set { SetPropertyValue<int?>("StockMovementId", ref fStockMovementId, value); }
        }

        int? fSalesOrderDetailId;
        public int? SalesOrderDetailId
        {
            get { return fSalesOrderDetailId; }
            set { SetPropertyValue<int?>("SalesOrderDetailId", ref fSalesOrderDetailId, value); }
        }

        int? fDeliveryDetailId;
        public int? DeliveryDetailId
        {
            get { return fDeliveryDetailId; }
            set { SetPropertyValue<int?>("DeliveryDetailId", ref fDeliveryDetailId, value); }
        }
        string fUnitOfMeasure;
        [Size(10)]
        public string UnitOfMeasure
        {
            get { return fUnitOfMeasure; }
            set { SetPropertyValue<string>("UnitOfMeasure", ref fUnitOfMeasure, value); }
        }

        string fStockCode;
        [Size(25)]
        public string StockCode
        {
            get { return fStockCode; }
            set { SetPropertyValue<string>("StockCode", ref fStockCode, value); }
        }

        string fStockDescription;
        [Size(127)]
        public string StockDescription
        {
            get { return fStockDescription; }
            set { SetPropertyValue<string>("StockDescription", ref fStockDescription, value); }
        }

        string fSerialNumbers;
        [Size(SizeAttribute.Unlimited)]
        public string SerialNumbers
        {
            get { return fSerialNumbers; }
            set { SetPropertyValue<string>("SerialNumbers", ref fSerialNumbers, value); }
        }



        string fSpecs;
        [Size(SizeAttribute.Unlimited)]
        public string Specs
        {
            get { return fSpecs; }
            set { SetPropertyValue<string>("Specs", ref fSpecs, value); }
        }


        string fRemarks;
        [Size(SizeAttribute.Unlimited)]
        public string Remarks
        {
            get { return fRemarks; }
            set { SetPropertyValue<string>("Remarks", ref fRemarks, value); }
        }

        Nullable<int> fNumberOfBuys;
        public Nullable<int> NumberOfBuys
        {
            get { return fNumberOfBuys; }
            set { SetPropertyValue<Nullable<int>>("NumberOfBuys", ref fNumberOfBuys, value); }
        }

        decimal fQuantity;
        public decimal Quantity
        {
            get { return fQuantity; }
            set { SetPropertyValue<decimal>("Quantity", ref fQuantity, value); }
        }

        decimal? fRetailPrice;
        public decimal? RetailPrice
        {
            get { return fRetailPrice; }
            set { SetPropertyValue<decimal?>("RetailPrice", ref fRetailPrice, value); }
        }

        decimal? fUnitPriceDiscount;
        public decimal? UnitPriceDiscount
        {
            get { return fUnitPriceDiscount; }
            set { SetPropertyValue<decimal?>("UnitPriceDiscount", ref fUnitPriceDiscount, value); }
        }



        decimal fUnitPrice;
        public decimal UnitPrice
        {
            get { return fUnitPrice; }
            set { SetPropertyValue<decimal>("UnitPrice", ref fUnitPrice, value); }
        }

        decimal fUnitPriceTaxExcluded;
        [ColumnDefaultValue(0)]
        public decimal UnitPriceTaxExcluded
        {
            get { return fUnitPriceTaxExcluded; }
            set { SetPropertyValue<decimal>("UnitPriceTaxExcluded", ref fUnitPriceTaxExcluded, value); }
        }


        decimal fTotalAmount;
        public decimal TotalAmount
        {
            get { return fTotalAmount; }
            set { SetPropertyValue<decimal>("TotalAmount", ref fTotalAmount, value); }
        }
        decimal fUnitSalesTax;
        [ColumnDefaultValue(0)]
        public decimal UnitSalesTax
        {
            get { return fUnitSalesTax; }
            set { SetPropertyValue<decimal>("UnitSalesTax", ref fUnitSalesTax, value); }
        }
        decimal fTotalSalesTax;
        public decimal TotalSalesTax
        {
            get { return fTotalSalesTax; }
            set { SetPropertyValue<decimal>("TotalSalesTax", ref fTotalSalesTax, value); }
        }

        decimal fDiscount;
        public decimal Discount
        {
            get { return fDiscount; }
            set { SetPropertyValue<decimal>("Discount", ref fDiscount, value); }
        }
        bool fItemIsCancelled;
        public bool ItemIsCancelled
        {
            get { return fItemIsCancelled; }
            set { SetPropertyValue<bool>("ItemIsCancelled", ref fItemIsCancelled, value); }
        }
        decimal fUnitCost;
        public decimal UnitCost
        {
            get { return fUnitCost; }
            set { SetPropertyValue<decimal>("UnitCost", ref fUnitCost, value); }
        }
        decimal fTotalCost;
        public decimal TotalCost
        {
            get { return fTotalCost; }
            set { SetPropertyValue<decimal>("TotalCost", ref fTotalCost, value); }
        }
        decimal fMargin;
        public decimal Margin
        {
            get { return fMargin; }
            set { SetPropertyValue<decimal>("Margin", ref fMargin, value); }
        }

        DateTime fTransactionDate;
        public DateTime TransactionDate
        {
            get { return fTransactionDate; }
            set { SetPropertyValue<DateTime>("TransactionDate", ref fTransactionDate, value); }
        }

        int fTime;
        public int Time
        {
            get { return fTime; }
            set { SetPropertyValue<int>("Time", ref fTime, value); }
        }
        string fIP_Address;
        [Size(19)]
        public string IP_Address
        {
            get { return fIP_Address; }
            set { SetPropertyValue<string>("IP_Address", ref fIP_Address, value); }
        }

        string fMAC_Address;
        [Size(19)]
        public string MAC_Address
        {
            get { return fMAC_Address; }
            set { SetPropertyValue<string>("MAC_Address", ref fMAC_Address, value); }
        }
        string fMachineName;
        [Size(19)]
        public string MachineName
        {
            get { return fMachineName; }
            set { SetPropertyValue<string>("MachineName", ref fMachineName, value); }
        }

        int fReceiptNumber;
        [Size(19)]
        public int ReceiptNumber
        {
            get { return fReceiptNumber; }
            set { SetPropertyValue<int>("ReceiptNumber", ref fReceiptNumber, value); }
        }

        bool fIsProcessedForDerivatives;
        public bool IsProcessedForDerivatives
        {
            get { return fIsProcessedForDerivatives; }
            set { SetPropertyValue<bool>("IsProcessedForDerivatives", ref fIsProcessedForDerivatives, value); }
        }

        bool? fIsTakeOut;
        public bool? IsTakeOut
        {
            get { return fIsTakeOut; }
            set { SetPropertyValue<bool?>("IsTakeOut", ref fIsTakeOut, value); }
        }
        bool fIsServed;
        public bool IsServed
        {
            get { return fIsServed; }
            set { SetPropertyValue<bool>("IsServed", ref fIsServed, value); }
        }

        bool fIsTaxIncluded;
        public bool IsTaxIncluded
        {
            get { return fIsTaxIncluded; }
            set { SetPropertyValue<bool>("IsTaxIncluded", ref fIsTaxIncluded, value); }
        }
        bool fUnitPriceIsTaxIncluded;
        public bool UnitPriceIsTaxIncluded
        {
            get { return fUnitPriceIsTaxIncluded; }
            set { SetPropertyValue<bool>("UnitPriceIsTaxIncluded", ref fUnitPriceIsTaxIncluded, value); }
        }
        bool fIsZeroRate;
        public bool IsZeroRate
        {
            get { return fIsZeroRate; }
            set { SetPropertyValue<bool>("IsZeroRate", ref fIsZeroRate, value); }
        }
        bool fIsInventoryUpdated;
        public bool IsInventoryUpdated
        {
            get { return fIsInventoryUpdated; }
            set { SetPropertyValue<bool>("IsInventoryUpdated", ref fIsInventoryUpdated, value); }
        }

        decimal? fTotalPriceTaxIncluded;
        public decimal? TotalPriceTaxIncluded
        {
            get { return fTotalPriceTaxIncluded; }
            set { SetPropertyValue<decimal?>("TotalPriceTaxIncluded", ref fTotalPriceTaxIncluded, value); }
        }
        decimal? fTotalPriceTaxExcluded;
        public decimal? TotalPriceTaxExcluded
        {
            get { return fTotalPriceTaxExcluded; }
            set { SetPropertyValue<decimal?>("TotalPriceTaxExcluded", ref fTotalPriceTaxExcluded, value); }
        }

        bool fIsUploaded;
        public bool IsUploaded
        {
            get { return fIsUploaded; }
            set { SetPropertyValue<bool>("IsUploaded", ref fIsUploaded, value); }
        }

        int? fCostCenterId;
        public int? CostCenterId
        {
            get { return fCostCenterId; }
            set { SetPropertyValue<int?>("CostCenterId", ref fCostCenterId, value); }
        }

        decimal fQuantityServed;
        public decimal QuantityServed
        {
            get { return fQuantityServed; }
            set { SetPropertyValue<decimal>("QuantityServed", ref fQuantityServed, value); }
        }

        int? fStatusId;
        public int? StatusId
        {
            get { return fStatusId; }
            set { SetPropertyValue<int?>("StatusId", ref fStatusId, value); }
        }

        public JobOrderDetail(Session session) : base(session) { }
        public JobOrderDetail() : base(new Session()) { }
        public override void AfterConstruction() { base.AfterConstruction(); }


    }

    public partial class Job : XPCustomObject
    {


        // Fields...
        private bool _HasNumberSeries;
        private string _JobDescription;
        private string _JobCode;
        private int _JobId;
        [Key(true)]
        public int JobId
        {
            get
            {
                return _JobId;
            }
            set
            {
                SetPropertyValue("JobId", ref _JobId, value);
            }
        }


        public string JobCode
        {
            get
            {
                return _JobCode;
            }
            set
            {
                SetPropertyValue("JobCode", ref _JobCode, value);
            }
        }


        public string JobDescription
        {
            get
            {
                return _JobDescription;
            }
            set
            {
                SetPropertyValue("JobDescription", ref _JobDescription, value);
            }
        }


        public bool HasNumberSeries
        {
            get
            {
                return _HasNumberSeries;
            }
            set
            {
                SetPropertyValue("HasNumberSeries", ref _HasNumberSeries, value);
            }
        }


        public Job() : base(new Session()) { }
        public Job(Session session) : base(session) { }
        public override void AfterConstruction() { base.AfterConstruction(); }


    }

    public partial class FixedAsset : XPCustomObject
    {
        // Fields...
        private decimal _NetBookValue;
        private decimal _MonthlyDepreciation;
        private decimal _SalvageValue;
        private short _LifeSpanMonths;
        private decimal _OriginalCost;
        private int _ExpenseAccountId;
        private int _ContraAccountId;
        private int _AccountId;
        private int _PropertyName;
        private int _FixedAssetId;

        public int FixedAssetId
        {
            get
            {
                return _FixedAssetId;
            }
            set
            {
                SetPropertyValue("FixedAssetId", ref _FixedAssetId, value);
            }
        }


        public int PropertyName
        {
            get
            {
                return _PropertyName;
            }
            set
            {
                SetPropertyValue("PropertyName", ref _PropertyName, value);
            }
        }


        public int AccountId
        {
            get
            {
                return _AccountId;
            }
            set
            {
                SetPropertyValue("AccountId", ref _AccountId, value);
            }
        }


        public int ContraAccountId
        {
            get
            {
                return _ContraAccountId;
            }
            set
            {
                SetPropertyValue("ContraAccountId", ref _ContraAccountId, value);
            }
        }


        public int ExpenseAccountId
        {
            get
            {
                return _ExpenseAccountId;
            }
            set
            {
                SetPropertyValue("ExpenseAccountId", ref _ExpenseAccountId, value);
            }
        }


        public decimal OriginalCost
        {
            get
            {
                return _OriginalCost;
            }
            set
            {
                SetPropertyValue("OriginalCost", ref _OriginalCost, value);
            }
        }


        public short LifeSpanMonths
        {
            get
            {
                return _LifeSpanMonths;
            }
            set
            {
                SetPropertyValue("LifeSpanMonths", ref _LifeSpanMonths, value);
            }
        }


        public decimal SalvageValue
        {
            get
            {
                return _SalvageValue;
            }
            set
            {
                SetPropertyValue("SalvageValue", ref _SalvageValue, value);
            }
        }


        public decimal MonthlyDepreciation
        {
            get
            {
                return _MonthlyDepreciation;
            }
            set
            {
                SetPropertyValue("MonthlyDepreciation", ref _MonthlyDepreciation, value);
            }
        }


        public decimal NetBookValue
        {
            get
            {
                return _NetBookValue;
            }
            set
            {
                SetPropertyValue("NetBookValue", ref _NetBookValue, value);
            }
        }


        byte? fStatus;
        public byte? Status
        {
            get { return fStatus; }
            set { SetPropertyValue<byte?>("Status", ref fStatus, value); }
        }

        int? fCostCenterId;
        public int? CostCenterId
        {
            get { return fCostCenterId; }
            set { SetPropertyValue<int?>("CostCenterId", ref fCostCenterId, value); }
        }



        public FixedAsset(Session session) : base(session) { }
        public FixedAsset() : base(new Session()) { }
        public override void AfterConstruction() { base.AfterConstruction(); }

    }

    public partial class BankDeposit : XPCustomObject
    {
        // Fields...
        private int _CashReceiptId;
        private int _BankDepositId;
        private DateTime _DepositDate;
        private decimal _DepositAmount;
        private string _TransactionNumber;
        private int _BankId;


        [Key(true)]
        public int BankDepositId
        {
            get
            {
                return _BankDepositId;
            }
            set
            {
                SetPropertyValue("BankDepositId", ref _BankDepositId, value);
            }
        }

        public int BankId
        {
            get
            {
                return _BankId;
            }
            set
            {
                SetPropertyValue("BankId", ref _BankId, value);
            }
        }


        public string TransactionNumber
        {
            get
            {
                return _TransactionNumber;
            }
            set
            {
                SetPropertyValue("TransactionNumber", ref _TransactionNumber, value);
            }
        }


        public decimal DepositAmount
        {
            get
            {
                return _DepositAmount;
            }
            set
            {
                SetPropertyValue("DepositAmount", ref _DepositAmount, value);
            }
        }


        public DateTime DepositDate
        {
            get
            {
                return _DepositDate;
            }
            set
            {
                SetPropertyValue("DepositDate", ref _DepositDate, value);
            }
        }


        public int CashReceiptId
        {
            get
            {
                return _CashReceiptId;
            }
            set
            {
                SetPropertyValue("CashReceiptId", ref _CashReceiptId, value);
            }
        }


        public BankDeposit(Session session) : base(session) { }
        public BankDeposit() : base(new Session()) { }
        public override void AfterConstruction() { base.AfterConstruction(); }


    }



    public partial class PurchaseOrderDetailForStock : XPCustomObject
    {
        int fPurchaseOrderId;
        public int PurchaseOrderId
        {
            get { return fPurchaseOrderId; }
            set { SetPropertyValue<int>("PurchaseOrderId", ref fPurchaseOrderId, value); }
        }
        int fPurchaseOrderStockId;
        [Key(true)]
        public int PurchaseOrderStockId
        {
            get { return fPurchaseOrderStockId; }
            set { SetPropertyValue<int>("PurchaseOrderStockId", ref fPurchaseOrderStockId, value); }
        }
        int? fPurchaseRequestDetailId;
        public int? PurchaseRequestDetailId
        {
            get { return fPurchaseRequestDetailId; }
            set { SetPropertyValue<int?>("PurchaseRequestDetailId", ref fPurchaseRequestDetailId, value); }
        }
        int fStockId;
        public int StockId
        {
            get { return fStockId; }
            set { SetPropertyValue<int>("StockId", ref fStockId, value); }
        }
        int fStockBrandId;
        public int StockBrandId
        {
            get { return fStockBrandId; }
            set { SetPropertyValue<int>("StockBrandId", ref fStockBrandId, value); }
        }
        int fStockGenericDescriptionId;
        public int StockGenericDescriptionId
        {
            get { return fStockGenericDescriptionId; }
            set { SetPropertyValue<int>("StockGenericDescriptionId", ref fStockGenericDescriptionId, value); }
        }
        string fUnitOfMeasure;
        [Size(10)]
        public string UnitOfMeasure
        {
            get { return fUnitOfMeasure; }
            set { SetPropertyValue<string>("UnitOfMeasure", ref fUnitOfMeasure, value); }
        }
        int fPackageId;
        public int PackageId
        {
            get { return fPackageId; }
            set { SetPropertyValue<int>("PackageId", ref fPackageId, value); }
        }
        decimal fQuantity;
        public decimal Quantity
        {
            get { return fQuantity; }
            set { SetPropertyValue<decimal>("Quantity", ref fQuantity, value); }
        }
        int fPackedQty;
        public int PackedQty
        {
            get { return fPackedQty; }
            set { SetPropertyValue<int>("PackedQty", ref fPackedQty, value); }
        }
        decimal fPackedUnitCost;
        public decimal PackedUnitCost
        {
            get { return fPackedUnitCost; }
            set { SetPropertyValue<decimal>("PackedUnitCost", ref fPackedUnitCost, value); }
        }
        decimal fPackedTotalCost;
        public decimal PackedTotalCost
        {
            get { return fPackedTotalCost; }
            set { SetPropertyValue<decimal>("PackedTotalCost", ref fPackedTotalCost, value); }
        }
        decimal? fPackedUnitCostTax;
        public decimal? PackedUnitCostTax
        {
            get { return fPackedUnitCostTax; }
            set { SetPropertyValue<decimal?>("PackedUnitCostTax", ref fPackedUnitCostTax, value); }
        }
        decimal? fPackedUnitCostTaxExcluded;
        public decimal? PackedUnitCostTaxExcluded
        {
            get { return fPackedUnitCostTaxExcluded; }
            set { SetPropertyValue<decimal?>("PackedUnitCostTaxExcluded", ref fPackedUnitCostTaxExcluded, value); }
        }

        decimal? fPackedUnitCostTaxIncluded;
        public decimal? PackedUnitCostTaxIncluded
        {
            get { return fPackedUnitCostTaxIncluded; }
            set { SetPropertyValue<decimal?>("PackedUnitCostTaxIncluded", ref fPackedUnitCostTaxIncluded, value); }
        }

        decimal? fPackedTotalCostTax;
        public decimal? PackedTotalCostTax
        {
            get { return fPackedTotalCostTax; }
            set { SetPropertyValue<decimal?>("PackedTotalCostTax", ref fPackedTotalCostTax, value); }
        }

        decimal? fPackedQtyServed;
        public decimal? PackedQtyServed
        {
            get { return fPackedQtyServed; }
            set { SetPropertyValue<decimal?>("PackedQtyServed", ref fPackedQtyServed, value); }
        }

        decimal? fRetailPrice;
        public decimal? RetailPrice
        {
            get { return fRetailPrice; }
            set { SetPropertyValue<decimal?>("RetailPrice", ref fRetailPrice, value); }
        }

        decimal? fUnitPriceDiscount;
        public decimal? UnitPriceDiscount
        {
            get { return fUnitPriceDiscount; }
            set { SetPropertyValue<decimal?>("UnitPriceDiscount", ref fUnitPriceDiscount, value); }
        }

        decimal fUnitCost;
        public decimal UnitCost
        {
            get { return fUnitCost; }
            set { SetPropertyValue<decimal>("UnitCost", ref fUnitCost, value); }
        }
        decimal? fUnitCostTax;
        public decimal? UnitCostTax
        {
            get { return fUnitCostTax; }
            set { SetPropertyValue<decimal?>("UnitCostTax", ref fUnitCostTax, value); }
        }

        decimal? fUnitCostTaxIncluded;
        public decimal? UnitCostTaxIncluded
        {
            get { return fUnitCostTaxIncluded; }
            set { SetPropertyValue<decimal?>("UnitCostTaxIncluded", ref fUnitCostTaxIncluded, value); }
        }
        decimal? fUnitCostTaxExcluded;
        public decimal? UnitCostTaxExcluded
        {
            get { return fUnitCostTaxExcluded; }
            set { SetPropertyValue<decimal?>("UnitCostTaxExcluded", ref fUnitCostTaxExcluded, value); }
        }
        bool fUnitCostIsTaxIncluded;
        public bool UnitCostIsTaxIncluded
        {
            get { return fUnitCostIsTaxIncluded; }
            set { SetPropertyValue<bool>("UnitCostIsTaxIncluded", ref fUnitCostIsTaxIncluded, value); }
        }

        decimal? fTotalCost;
        public decimal? TotalCost
        {
            get { return fTotalCost; }
            set { SetPropertyValue<decimal?>("TotalCost", ref fTotalCost, value); }
        }
        int fStockQuotationId;
        public int StockQuotationId
        {
            get { return fStockQuotationId; }
            set { SetPropertyValue<int>("StockQuotationId", ref fStockQuotationId, value); }
        }

        bool fIsTaxIncluded;
        public bool IsTaxIncluded
        {
            get { return fIsTaxIncluded; }
            set { SetPropertyValue<bool>("IsTaxIncluded", ref fIsTaxIncluded, value); }
        }

        bool fIsUnitCostTaxIncluded;
        public bool IsUnitCostTaxIncluded
        {
            get { return fIsUnitCostTaxIncluded; }
            set { SetPropertyValue<bool>("IsUnitCostTaxIncluded", ref fIsUnitCostTaxIncluded, value); }
        }

        decimal? fVATAmount;
        public decimal? VATAmount
        {
            get { return fVATAmount; }
            set { SetPropertyValue<decimal?>("VATAmount", ref fVATAmount, value); }
        }
        decimal? fQuantityServed;
        public decimal? QuantityServed
        {
            get { return fQuantityServed; }
            set { SetPropertyValue<decimal?>("QuantityServed", ref fQuantityServed, value); }
        }
        decimal? fTotalCostTaxIncluded;
        public decimal? TotalCostTaxIncluded
        {
            get { return fTotalCostTaxIncluded; }
            set { SetPropertyValue<decimal?>("TotalCostTaxIncluded", ref fTotalCostTaxIncluded, value); }
        }
        decimal? fTotalCostTaxExcluded;
        public decimal? TotalCostTaxExcluded
        {
            get { return fTotalCostTaxExcluded; }
            set { SetPropertyValue<decimal?>("TotalCostTaxExcluded", ref fTotalCostTaxExcluded, value); }
        }

        int? fStatusId;
        public int? StatusId
        {
            get { return fStatusId; }
            set { SetPropertyValue<int?>("StatusId", ref fStatusId, value); }
        }

        int? fPRBranchId;
        public int? PurchaseRequestBranchId
        {
            get { return fPRBranchId; }
            set { SetPropertyValue<int?>("PRBranchId", ref fPRBranchId, value); }
        }

        int? fPrepaymentVoucherId;
        public int? PrepaymentVoucherId
        {
            get { return fPrepaymentVoucherId; }
            set { SetPropertyValue<int?>("PrepaymentVoucherId", ref fPrepaymentVoucherId, value); }
        }

        bool fIsPRBranchPaid;
        public bool IsPurchaseRequestBranchPaid
        {
            get { return fIsPRBranchPaid; }
            set { SetPropertyValue<bool>("IsPRBranchPaid", ref fIsPRBranchPaid, value); }
        }

        string fDeliveryPlace;
        public string DeliveryPlace
        {
            get { return fDeliveryPlace; }
            set { SetPropertyValue<string>("DeliveryPlace", ref fDeliveryPlace, value); }
        }

        string fRemarks;
        public string Remarks
        {
            get { return fRemarks; }
            set { SetPropertyValue<string>("Remarks", ref fRemarks, value); }
        }

        int? fCostCenterId;
        public int? CostCenterId
        {
            get { return fCostCenterId; }
            set { SetPropertyValue<int?>("CostCenterId", ref fCostCenterId, value); }

        }

        string fPrepaymentDocumentIds;

        public string PrepaymentDocumentIds
        {
            get { return fPrepaymentDocumentIds; }
            set { SetPropertyValue<string>("PrepaymentDocumentIds", ref fPrepaymentDocumentIds, value); }
        }



        public PurchaseOrderDetailForStock(Session session) : base(session) { }
        public PurchaseOrderDetailForStock() : base(new Session()) { }
        public override void AfterConstruction() { base.AfterConstruction(); }
    }

    //public partial class AccountFamily : XPCustomObject
    //{
    //    string fAccountFamilyName;
    //    [Key]
    //    [Size(25)]
    //    public string AccountFamilyName
    //    {
    //        get { return fAccountFamilyName; }
    //        set { SetPropertyValue<string>("AccountFamilyName", ref fAccountFamilyName, value); }
    //    }
    //    DocumentType fDocCode;
    //    [Size(10)]
    //    public DocumentType DocCode
    //    {
    //        get { return fDocCode; }
    //        set { SetPropertyValue<DocumentType>("DocCode", ref fDocCode, value); }
    //    }
    //    public AccountFamily(Session session) : base(session) { }
    //    public AccountFamily() : base(new Session()) { }
    //    public override void AfterConstruction() { base.AfterConstruction(); }
    //}

    public partial class DocumentType : XPCustomObject
    {
        private string _LastDocReference;
        string fDocumentTitle;
        [Size(50)]
        public string DocumentTitle
        {
            get { return fDocumentTitle; }
            set { SetPropertyValue<string>("DocumentTitle", ref fDocumentTitle, value); }
        }
        int fCompanyId;
        public int CompanyId
        {
            get { return fCompanyId; }
            set { SetPropertyValue<int>("CompanyId", ref fCompanyId, value); }
        }

        string fDocCode;
        [Key]
        [Size(10)]
        public string DocCode
        {
            get { return fDocCode; }
            set { SetPropertyValue<string>("DocCode", ref fDocCode, value); }
        }
        string fDocCodeAlias;
        [Size(10)]
        public string DocCodeAlias
        {
            get { return fDocCodeAlias; }
            set { SetPropertyValue<string>("DocCodeAlias", ref fDocCodeAlias, value); }
        }
        string fPrefix;
        [Size(1)]
        public string Prefix
        {
            get { return fPrefix; }
            set { SetPropertyValue<string>("Prefix", ref fPrefix, value); }
        }
        int fLastSeries;
        public int LastSeries
        {
            get { return fLastSeries; }
            set { SetPropertyValue<int>("LastSeries", ref fLastSeries, value); }
        }
        int fStartSeries;
        public int StartSeries
        {
            get { return fStartSeries; }
            set { SetPropertyValue<int>("StartSeries", ref fStartSeries, value); }
        }

        int fEndSeries;
        public int EndSeries
        {
            get { return fEndSeries; }
            set { SetPropertyValue<int>("EndSeries", ref fEndSeries, value); }
        }
        byte fNumDigits;
        public byte NumDigits
        {
            get { return fNumDigits; }
            set { SetPropertyValue<byte>("NumDigits", ref fNumDigits, value); }
        }


        [Size(15)]
        public string LastDocReference
        {
            get
            {
                return _LastDocReference;
            }
            set
            {
                SetPropertyValue("LastDocReference", ref _LastDocReference, value);
            }
        }
        //int fCompanyId;
        //public int CompanyId
        //{
        //    get { return fCompanyId; }
        //    set { SetPropertyValue<int>("CompanyId", ref fCompanyId, value); }
        //}
        bool fIsActive;
        public bool IsActive
        {
            get { return fIsActive; }
            set { SetPropertyValue<bool>("IsActive", ref fIsActive, value); }
        }

        bool fIsVoucher;
        public bool IsVoucher
        {
            get { return fIsVoucher; }
            set { SetPropertyValue<bool>("IsVoucher", ref fIsVoucher, value); }
        }

        bool fIsNeedApproval;
        public bool IsNeedApproval
        {
            get { return fIsNeedApproval; }
            set { SetPropertyValue<bool>("IsNeedApproval", ref fIsNeedApproval, value); }
        }

        int fNumberOfApprovingPersonnel;
        [ColumnDefaultValue(0)]
        public int NumberOfApprovingPersonnel
        {
            get { return fNumberOfApprovingPersonnel; }
            set { SetPropertyValue<int>("NumberOfApprovingPersonnel", ref fNumberOfApprovingPersonnel, value); }
        }

        bool fIsAllowCheckForCorrectnessOfEntry;
        public bool IsAllowCheckForCorrectnessOfEntry
        {
            get { return fIsAllowCheckForCorrectnessOfEntry; }
            set { SetPropertyValue<bool>("IsAllowCheckForCorrectnessOfEntry", ref fIsAllowCheckForCorrectnessOfEntry, value); }
        }
        // Fields...
        private bool _IsAutoIncrementDocReference;

        public bool IsAutoIncrementDocReference
        {
            get
            {
                return _IsAutoIncrementDocReference;
            }
            set
            {
                SetPropertyValue("IsAutoIncrementDocReference", ref _IsAutoIncrementDocReference, value);
            }
        }
        // Fields...
        private bool _IsCashReceiptDocument;

        public bool IsCashReceiptDocument
        {
            get
            {
                return _IsCashReceiptDocument;
            }
            set
            {
                SetPropertyValue("IsCashReceiptDocument", ref _IsCashReceiptDocument, value);
            }
        }

        public DocumentType(Session session) : base(session) { }
        public DocumentType() : base(new Session()) { }
        public override void AfterConstruction() { base.AfterConstruction(); }
    }

    public partial class CheckRegister : XPCustomObject
    {
        private bool _IsExcluded;
        private DateTime _DateCredited;
        private int _BankSeqNo;
        private int _VoucherDetailId;
        int fCheckRegisterId;
        [Key(true)]
        public int CheckRegisterId
        {
            get { return fCheckRegisterId; }
            set { SetPropertyValue<int>("CheckRegisterId", ref fCheckRegisterId, value); }
        }
        int? fVoucherId;
        public int? VoucherId
        {
            get { return fVoucherId; }
            set { SetPropertyValue<int?>("VoucherId", ref fVoucherId, value); }
        }


        public int VoucherDetailId
        {
            get
            {
                return _VoucherDetailId;
            }
            set
            {
                SetPropertyValue("VoucherDetailId", ref _VoucherDetailId, value);
            }
        }

        int? fMergedCheckRegisterId;
        public int? MergedCheckRegisterId
        {
            get { return fMergedCheckRegisterId; }
            set { SetPropertyValue<int?>("MergedCheckRegisterId", ref fMergedCheckRegisterId, value); }
        }

        string fPayingBank;
        [Size(50)]
        public string PayingBank
        {
            get { return fPayingBank; }
            set { SetPropertyValue<string>("PayingBank", ref fPayingBank, value); }
        }
        string fCheckNumber;
        [Size(10)]
        public string CheckNumber
        {
            get { return fCheckNumber; }
            set { SetPropertyValue<string>("CheckNumber", ref fCheckNumber, value); }
        }
        string fVoucherNumber;
        [Size(10)]
        public string VoucherNumber
        {
            get { return fVoucherNumber; }
            set { SetPropertyValue<string>("VoucherNumber", ref fVoucherNumber, value); }
        }
        DateTime fTransactionDate;
        public DateTime TransactionDate
        {
            get { return fTransactionDate; }
            set { SetPropertyValue<DateTime>("TransactionDate", ref fTransactionDate, value); }
        }
        string fPayee;
        [Size(50)]
        public string Payee
        {
            get { return fPayee; }
            set { SetPropertyValue<string>("Payee", ref fPayee, value); }
        }
        DateTime fCheckDate;
        public DateTime CheckDate
        {
            get { return fCheckDate; }
            set { SetPropertyValue<DateTime>("CheckDate", ref fCheckDate, value); }
        }
        decimal fCheckAmount;
        public decimal CheckAmount
        {
            get { return fCheckAmount; }
            set { SetPropertyValue<decimal>("CheckAmount", ref fCheckAmount, value); }
        }

        string fAmountInWords;
        [Size(SizeAttribute.Unlimited)]
        public string AmountInWords
        {
            get { return fAmountInWords; }
            set { SetPropertyValue<string>("AmountInWords", ref fAmountInWords, value); }
        }

        Nullable<int> fContacId;
        public Nullable<int> ContacId
        {
            get { return fContacId; }
            set { SetPropertyValue<Nullable<int>>("ContacId", ref fContacId, value); }
        }

        Nullable<int> fCustomerId;
        public Nullable<int> CustomerId
        {
            get { return fCustomerId; }
            set { SetPropertyValue<Nullable<int>>("CustomerId", ref fCustomerId, value); }
        }
        Nullable<int> fPersonnelId;
        public Nullable<int> PersonnelId
        {
            get { return fPersonnelId; }
            set { SetPropertyValue<Nullable<int>>("PersonnelId", ref fPersonnelId, value); }
        }

        int? fClientId;
        public int? ClientId
        {
            get { return fClientId; }
            set { SetPropertyValue<int?>("ClientId", ref fClientId, value); }
        }
        int? fMemberId;
        public int? MemberId
        {
            get { return fMemberId; }
            set { SetPropertyValue<int?>("MemberId", ref fMemberId, value); }
        }
        int? fProviderId;
        public int? ProviderId
        {
            get { return fProviderId; }
            set { SetPropertyValue<int?>("ProviderId", ref fProviderId, value); }
        }

        int? fBranchId;
        public int? BranchId
        {
            get { return fBranchId; }
            set { SetPropertyValue<int?>("BranchId", ref fBranchId, value); }
        }

        int? fSubsidiaryAccountId;
        public int? SubsidiaryAccountId
        {
            get { return fSubsidiaryAccountId; }
            set { SetPropertyValue<int?>("SubsidiaryAccountId", ref fSubsidiaryAccountId, value); }
        }


        int fBankId;
        public int BankId
        {
            get { return fBankId; }
            set { SetPropertyValue<int>("BankId", ref fBankId, value); }
        }
        bool fIsPaid;
        public bool IsPaid
        {
            get { return fIsPaid; }
            set { SetPropertyValue<bool>("IsPaid", ref fIsPaid, value); }
        }
        bool fIsCancelled;
        public bool IsCancelled
        {
            get { return fIsCancelled; }
            set { SetPropertyValue<bool>("IsCancelled", ref fIsCancelled, value); }
        }

        public int BankSeqNo
        {
            get
            {
                return _BankSeqNo;
            }
            set
            {
                SetPropertyValue("BankSeqNo", ref _BankSeqNo, value);
            }
        }


        public DateTime DateCredited
        {
            get
            {
                return _DateCredited;
            }
            set
            {
                SetPropertyValue("DateCredited", ref _DateCredited, value);
            }
        }

        DateTime? fReleaseDate;
        public DateTime? ReleaseDate
        {
            get { return fReleaseDate; }
            set { SetPropertyValue<DateTime?>("ReleaseDate", ref fReleaseDate, value); }
        }

        public bool IsExcluded
        {
            get
            {
                return _IsExcluded;
            }
            set
            {
                SetPropertyValue("IsExcluded", ref _IsExcluded, value);
            }
        }


        string fCheckVoucherDocumentIds;

        public string CheckVoucherIds
        {
            get { return fCheckVoucherDocumentIds; }
            set { SetPropertyValue<string>("CheckVoucherDocumentIds", ref fCheckVoucherDocumentIds, value); }
        }

        public CheckRegister(Session session) : base(session) { }
        public CheckRegister() : base(new Session()) { }
        public override void AfterConstruction() { base.AfterConstruction(); }
    }


    public partial class CashMovementRegister : XPCustomObject, IEntity
    {
        private bool _IsExcluded;
        private DateTime _DateCredited;
        private int _BankSeqNo;
        private int _VoucherDetailId;
        int fCashMovementRegisterId;
        [Key(true)]
        public int CashMovementRegisterId
        {
            get { return fCashMovementRegisterId; }
            set { SetPropertyValue<int>("CashMovementRegisterId", ref fCashMovementRegisterId, value); }
        }
        int fVoucherId;
        public int VoucherId
        {
            get { return fVoucherId; }
            set { SetPropertyValue<int>("VoucherId", ref fVoucherId, value); }
        }


        public int VoucherDetailId
        {
            get
            {
                return _VoucherDetailId;
            }
            set
            {
                SetPropertyValue("VoucherDetailId", ref _VoucherDetailId, value);
            }
        }

        int fAccountId;
        public int AccountId
        {
            get { return fAccountId; }
            set { SetPropertyValue<int>("AccountId", ref fAccountId, value); }
        }

        string fDocCode;
        [Size(10)]
        public string DocCode
        {
            get { return fDocCode; }
            set { SetPropertyValue<string>("DocCode", ref fDocCode, value); }
        }

        string fVoucherNumber;
        [Size(10)]
        public string VoucherNumber
        {
            get { return fVoucherNumber; }
            set { SetPropertyValue<string>("VoucherNumber", ref fVoucherNumber, value); }
        }

        DateTime fTransactionDate;
        public DateTime TransactionDate
        {
            get { return fTransactionDate; }
            set { SetPropertyValue<DateTime>("TransactionDate", ref fTransactionDate, value); }
        }

        DateTime fDateCredited;
        public DateTime DateCredited
        {
            get { return fDateCredited; }
            set { SetPropertyValue<DateTime>("DateCredited", ref fDateCredited, value); }
        }
        string fPayee;
        [Size(50)]
        public string Payee
        {
            get { return fPayee; }
            set { SetPropertyValue<string>("Payee", ref fPayee, value); }
        }

        string fPayingBank;
        [Size(50)]
        public string PayingBank
        {
            get { return fPayingBank; }
            set { SetPropertyValue<string>("PayingBank", ref fPayingBank, value); }
        }
        string fCheckNumber;
        [Size(10)]
        public string CheckNumber
        {
            get { return fCheckNumber; }
            set { SetPropertyValue<string>("CheckNumber", ref fCheckNumber, value); }
        }

        DateTime fCashMovementDate;
        public DateTime CashMovementDate
        {
            get { return fCashMovementDate; }
            set { SetPropertyValue<DateTime>("CashMovementDate", ref fCashMovementDate, value); }
        }

        decimal fDebitAmount;
        public decimal DebitAmount
        {
            get { return fDebitAmount; }
            set { SetPropertyValue<decimal>("DebitAmount", ref fDebitAmount, value); }
        }
        decimal fCreditAmount;
        public decimal CreditAmount
        {
            get { return fCreditAmount; }
            set { SetPropertyValue<decimal>("CreditAmount", ref fCreditAmount, value); }
        }
        string fAmountInWords;
        [Size(SizeAttribute.Unlimited)]
        public string AmountInWords
        {
            get { return fAmountInWords; }
            set { SetPropertyValue<string>("AmountInWords", ref fAmountInWords, value); }
        }



        Nullable<int> fCustomerId;
        public Nullable<int> CustomerId
        {
            get { return fCustomerId; }
            set { SetPropertyValue<Nullable<int>>("CustomerId", ref fCustomerId, value); }
        }
        Nullable<int> fPersonnelId;
        public Nullable<int> PersonnelId
        {
            get { return fPersonnelId; }
            set { SetPropertyValue<Nullable<int>>("PersonnelId", ref fPersonnelId, value); }
        }

        int? fClientId;
        public int? ClientId
        {
            get { return fClientId; }
            set { SetPropertyValue<int?>("ClientId", ref fClientId, value); }
        }
        int? fMemberId;
        public int? MemberId
        {
            get { return fMemberId; }
            set { SetPropertyValue<int?>("MemberId", ref fMemberId, value); }
        }
        int? fProviderId;
        public int? ProviderId
        {
            get { return fProviderId; }
            set { SetPropertyValue<int?>("ProviderId", ref fProviderId, value); }
        }

        int? fContactId;
        public int? ContactId
        {
            get { return fContactId; }
            set { SetPropertyValue<int?>("ContactId", ref fContactId, value); }
        }

        int? fBranchId;
        public int? BranchId
        {
            get { return fBranchId; }
            set { SetPropertyValue<int?>("BranchId", ref fBranchId, value); }
        }

        int? fSubsidiaryAccountId;
        public int? SubsidiaryAccountId
        {
            get { return fSubsidiaryAccountId; }
            set { SetPropertyValue<int?>("SubsidiaryAccountId", ref fSubsidiaryAccountId, value); }
        }

        int? fDepartmentId;
        public int? DepartmentId
        {
            get { return fDepartmentId; }
            set { SetPropertyValue<int?>("DepartmentId", ref fDepartmentId, value); }
        }

        int? fDivisionId;
        public int? DivisionId
        {
            get { return fDivisionId; }
            set { SetPropertyValue<int?>("DivisionId", ref fDivisionId, value); }
        }

        int? fSectionId;
        public int? SectionId
        {
            get { return fSectionId; }
            set { SetPropertyValue<int?>("SectionId", ref fSectionId, value); }
        }

        int? fBankId;
        public int? BankId
        {
            get { return fBankId; }
            set { SetPropertyValue<int?>("BankId", ref fBankId, value); }
        }
        bool fIsPaid;
        public bool IsPaid
        {
            get { return fIsPaid; }
            set { SetPropertyValue<bool>("IsPaid", ref fIsPaid, value); }
        }
        bool fIsCancelled;
        public bool IsCancelled
        {
            get { return fIsCancelled; }
            set { SetPropertyValue<bool>("IsCancelled", ref fIsCancelled, value); }
        }


        public bool IsExcluded
        {
            get
            {
                return _IsExcluded;
            }
            set
            {
                SetPropertyValue("IsExcluded", ref _IsExcluded, value);
            }
        }

        public CashMovementRegister(Session session) : base(session) { }
        public CashMovementRegister() : base(new Session()) { }
        public override void AfterConstruction() { base.AfterConstruction(); }

        public static CashMovementRegister GetByCashMovementRegisterId(int id, Session session = null)
        {
            if (session == null)
            { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }

            return session.GetObjectByKey(typeof(CashMovementRegister), id, true) as CashMovementRegister;

        }

        public static CashMovementRegister GetByVoucherDetailId(Int32 VoucherDetailId, Session session = null)
        {
            if (session == null)
            { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }

            string criteria = "VoucherDetailId=" + VoucherDetailId.ToString();
            XPCollection CashMovementRegisterList = new XPCollection(session, typeof(CashMovementRegister), CriteriaOperator.Parse(criteria));
            if (CashMovementRegisterList.Count > 0)
                return CashMovementRegisterList[0] as CashMovementRegister;
            else
                return null;
        }
        public static XPCollection GetByVoucherId(Int32 VoucherId, Session session = null)
        {
            if (session == null)
            { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }

            string criteria = "VoucherId=" + VoucherId.ToString();
            return new XPCollection(session, typeof(CashMovementRegister), CriteriaOperator.Parse(criteria));

        }

    }


    public partial class Division : XPCustomObject
    {
        int fDivisionId;
        [Key(true)]
        public int DivisionId
        {
            get { return fDivisionId; }
            set { SetPropertyValue<int>("DivisionId", ref fDivisionId, value); }
        }
        string fDivisionCode;
        [Size(25)]
        public string DivisionCode
        {
            get { return fDivisionCode; }
            set { SetPropertyValue<string>("DivisionCode", ref fDivisionCode, value); }
        }
        string fDivisionName;
        [Size(50)]
        public string DivisionName
        {
            get { return fDivisionName; }
            set { SetPropertyValue<string>("DivisionName", ref fDivisionName, value); }
        }
        int fCompanyId;
        public int CompanyId
        {
            get { return fCompanyId; }
            set { SetPropertyValue<int>("CompanyId", ref fCompanyId, value); }
        }
        bool fIsActive;
        public bool IsActive
        {
            get { return fIsActive; }
            set { SetPropertyValue<bool>("IsActive", ref fIsActive, value); }
        }

        int fLastDivisionLedgerId;
        public int LastDivisionLedgerId
        {
            get { return fLastDivisionLedgerId; }
            set { SetPropertyValue<int>("LastDivisionLedgerId", ref fLastDivisionLedgerId, value); }
        }

        Nullable<int> fContactInfoId;
        public Nullable<int> ContactInfoId
        {
            get { return fContactInfoId; }
            set { SetPropertyValue<Nullable<int>>("ContactInfoId", ref fContactInfoId, value); }
        }
        public Division(Session session) : base(session) { }
        public Division() : base(new Session()) { }
        public override void AfterConstruction() { base.AfterConstruction(); }
    }

    public partial class CostCenter : XPCustomObject
    {
        private string _CostCenterName;
        private Nullable<int> _CompanyId;
        private int _CostCenterId;
        [Key(true)]
        public int CostCenterId
        {
            get
            {
                return _CostCenterId;
            }
            set
            {
                SetPropertyValue("CostCenterId", ref _CostCenterId, value);
            }
        }


        public string CostCenterName
        {
            get
            {
                return _CostCenterName;
            }
            set
            {
                SetPropertyValue("CostCenterName", ref _CostCenterName, value);
            }
        }

        public Nullable<int> CompanyId
        {
            get
            {
                return _CompanyId;
            }
            set
            {
                SetPropertyValue("CompanyId", ref _CompanyId, value);
            }
        }


        Nullable<int> fBranchId;

        public Nullable<int> BranchId
        {
            get { return fBranchId; }
            set { SetPropertyValue<Nullable<int>>("BranchId", ref fBranchId, value); }
        }

        Nullable<int> fDivisionId;

        public Nullable<int> DivisionId
        {
            get { return fDivisionId; }
            set { SetPropertyValue<Nullable<int>>("DivisionId", ref fDivisionId, value); }
        }
        Nullable<int> fSectionId;
        public Nullable<int> SectionId
        {
            get { return fSectionId; }
            set { SetPropertyValue<Nullable<int>>("SectionId", ref fSectionId, value); }
        }


        Nullable<int> fContactId;
        public Nullable<int> ContactId
        {
            get { return fContactId; }
            set { SetPropertyValue<Nullable<int>>("ContactId", ref fContactId, value); }
        }


        Nullable<int> fProviderId;
        public Nullable<int> ProviderId
        {
            get { return fProviderId; }
            set { SetPropertyValue<Nullable<int>>("ProviderId", ref fProviderId, value); }
        }
        Nullable<int> fCustomerId;
        public Nullable<int> CustomerId
        {
            get { return fCustomerId; }
            set { SetPropertyValue<Nullable<int>>("CustomerId", ref fCustomerId, value); }
        }
        Nullable<int> fPersonnelId;
        public Nullable<int> PersonnelId
        {
            get { return fPersonnelId; }
            set { SetPropertyValue<Nullable<int>>("PersonnelId", ref fPersonnelId, value); }
        }

        bool fIsActive;
        public bool IsActive
        {
            get { return fIsActive; }
            set { SetPropertyValue<bool>("IsActive", ref fIsActive, value); }
        }

        int? fParentCostCenterId;
        public int? ParentCostCenterId
        {
            get { return fParentCostCenterId; }
            set { SetPropertyValue<int?>("ParentCostCenterId", ref fParentCostCenterId, value); }
        }

        int? fHostBranchId;
        public int? HostBranchId
        {
            get { return fHostBranchId; }
            set { SetPropertyValue<int?>("HostBranchId", ref fHostBranchId, value); }
        }
        public CostCenter(Session session) : base(session) { }
        public CostCenter() : base(new Session()) { }
        public override void AfterConstruction() { base.AfterConstruction(); }
    }



    public partial class AccountsReceivableNonTradeLedger : XPCustomObject
    {
        private int _AccountId;
        private int _LastAccountsReceivableNonTradeLedgerId;
        int fAccountsReceivableNonTradeLedgerId;
        [Key(true)]
        public int AccountsReceivableNonTradeLedgerId
        {
            get { return fAccountsReceivableNonTradeLedgerId; }
            set { SetPropertyValue<int>("AccountsReceivableNonTradeLedgerId", ref fAccountsReceivableNonTradeLedgerId, value); }
        }
        int fAccountsReceivableNonTradeId;
        public int AccountsReceivableNonTradeId
        {
            get { return fAccountsReceivableNonTradeId; }
            set { SetPropertyValue<int>("AccountsReceivableNonTradeId", ref fAccountsReceivableNonTradeId, value); }
        }


        public int AccountId
        {
            get
            {
                return _AccountId;
            }
            set
            {
                SetPropertyValue("AccountId", ref _AccountId, value);
            }
        }

      

        DateTime fTransactionDate;
        public DateTime TransactionDate
        {
            get { return fTransactionDate; }
            set { SetPropertyValue<DateTime>("TransactionDate", ref fTransactionDate, value); }
        }
        decimal fDebit;
        public decimal Debit
        {
            get { return fDebit; }
            set { SetPropertyValue<decimal>("Debit", ref fDebit, value); }
        }
        decimal fCredit;
        public decimal Credit
        {
            get { return fCredit; }
            set { SetPropertyValue<decimal>("Credit", ref fCredit, value); }
        }
        string fRemarks;
        [Size(50)]
        public string Remarks
        {
            get { return fRemarks; }
            set { SetPropertyValue<string>("Remarks", ref fRemarks, value); }
        }
        int fCollectorId;
        public int CollectorId
        {
            get { return fCollectorId; }
            set { SetPropertyValue<int>("CollectorId", ref fCollectorId, value); }
        }


        public int LastAccountsReceivableNonTradeLedgerId
        {
            get
            {
                return _LastAccountsReceivableNonTradeLedgerId;
            }
            set
            {
                SetPropertyValue("LastAccountsReceivableNonTradeLedgerId", ref _LastAccountsReceivableNonTradeLedgerId, value);
            }
        }

        int? fContactId;
        public int? ContactId
        {
            get { return fContactId; }
            set { SetPropertyValue<int?>("ContactId", ref fContactId, value); }
        }
        int? fCustomerId;
        public int? CustomerId
        {
            get { return fCustomerId; }
            set { SetPropertyValue<int?>("CustomerId", ref fCustomerId, value); }
        }
        int? fPersonnelId;
        public int? PersonnelId
        {
            get { return fPersonnelId; }
            set { SetPropertyValue<int?>("PersonnelId", ref fPersonnelId, value); }
        }
        int? fProviderId;
        public int? ProviderId
        {
            get { return fProviderId; }
            set { SetPropertyValue<int?>("ProviderId", ref fProviderId, value); }
        }
        int? fBranchId;
        public int? BranchId
        {
            get { return fBranchId; }
            set { SetPropertyValue<int?>("BranchId", ref fBranchId, value); }
        }
        int? fMemberId;
        public int? MemberId
        {
            get { return fMemberId; }
            set { SetPropertyValue<int?>("MemberId", ref fMemberId, value); }
        }

        int? fHostBranchId;
        public int? HostBranchId
        {
            get { return fHostBranchId; }
            set { SetPropertyValue<int?>("HostBranchId", ref fHostBranchId, value); }
        }

        int? fVoucherDetailId;
        public int? VoucherDetailId
        {
            get { return fVoucherDetailId; }
            set { SetPropertyValue<int?>("VoucherDetailId", ref fVoucherDetailId, value); }
        }

        int? fDepartmentId;
        public int? DepartmentId
        {
            get { return fDepartmentId; }
            set { SetPropertyValue<int?>("DepartmentId", ref fDepartmentId, value); }
        }

        int? fDivisionId;
        public int? DivisionId
        {
            get { return fDivisionId; }
            set { SetPropertyValue<int?>("DivisionId", ref fDivisionId, value); }
        }
        int? fSectionId;
        public int? SectionId
        {
            get { return fSectionId; }
            set { SetPropertyValue<int?>("SectionId", ref fSectionId, value); }
        }


        public AccountsReceivableNonTradeLedger(Session session) : base(session) { }
        public AccountsReceivableNonTradeLedger() : base(new Session()) { }
        public override void AfterConstruction() { base.AfterConstruction(); }
    }

    public partial class StockMovementLedger : XPCustomObject
    {
        private int? _LastStockMovementId;
        int fStockMovementId;
        [Key(true)]
        public int StockMovementId
        {
            get { return fStockMovementId; }
            set { SetPropertyValue<int>("StockMovementId", ref fStockMovementId, value); }
        }
        int fStockInventoryId;
        public int StockInventoryId
        {
            get { return fStockInventoryId; }
            set { SetPropertyValue<int>("StockInventoryId", ref fStockInventoryId, value); }
        }


        int? fWarehouseId;
        public int? WarehouseId
        {
            get { return fWarehouseId; }
            set { SetPropertyValue<int?>("WarehouseId", ref fWarehouseId, value); }
        }

        int fLocationId;
        public int LocationId
        {
            get { return fLocationId; }
            set { SetPropertyValue<int>("LocationId", ref fLocationId, value); }
        }
        int? fPackageId;
        public int? PackageId
        {
            get { return fPackageId; }
            set { SetPropertyValue<int?>("PackageId", ref fPackageId, value); }
        }
        Nullable<int> fStockId;
        public Nullable<int> StockId
        {
            get { return fStockId; }
            set { SetPropertyValue<Nullable<int>>("StockId", ref fStockId, value); }
        }
        DateTime fTransactionDate;
        public DateTime TransactionDate
        {
            get { return fTransactionDate; }
            set { SetPropertyValue<DateTime>("TransactionDate", ref fTransactionDate, value); }
        }
        decimal fQuantityIn;
        public decimal QuantityIn
        {
            get { return fQuantityIn; }
            set { SetPropertyValue<decimal>("QuantityIn", ref fQuantityIn, value); }
        }
        decimal fQuantityOut;
        public decimal QuantityOut
        {
            get { return fQuantityOut; }
            set { SetPropertyValue<decimal>("QuantityOut", ref fQuantityOut, value); }
        }
        decimal fQuantityAdjustment;
        public decimal QuantityAdjustment
        {
            get { return fQuantityAdjustment; }
            set { SetPropertyValue<decimal>("QuantityAdjustment", ref fQuantityAdjustment, value); }
        }
        decimal fEndingBalance;
        public decimal EndingBalance
        {
            get { return fEndingBalance; }
            set { SetPropertyValue<decimal>("EndingBalance", ref fEndingBalance, value); }
        }

        decimal fUnitPrice;
        public decimal UnitPrice
        {
            get { return fUnitPrice; }
            set { SetPropertyValue<decimal>("UnitPrice", ref fUnitPrice, value); }
        }
        decimal fTotalPrice;
        public decimal TotalPrice
        {
            get { return fTotalPrice; }
            set { SetPropertyValue<decimal>("TotalPrice", ref fTotalPrice, value); }
        }
        decimal fUnitcost;
        public decimal UnitCost
        {
            get { return fUnitcost; }
            set { SetPropertyValue<decimal>("Unitcost", ref fUnitcost, value); }
        }
        decimal fTotalCost;
        public decimal TotalCost
        {
            get { return fTotalCost; }
            set { SetPropertyValue<decimal>("TotalCost", ref fTotalCost, value); }
        }
        decimal fAverageCost;
        public decimal AverageCost
        {
            get { return fAverageCost; }
            set { SetPropertyValue<decimal>("AverageCost", ref fAverageCost, value); }
        }
        decimal fAverageTotalCost;
        public decimal AverageTotalCost
        {
            get { return fAverageTotalCost; }
            set { SetPropertyValue<decimal>("AverageTotalCost", ref fAverageTotalCost, value); }
        }
        decimal fFIFOUnitCost;
        public decimal FIFOUnitCost
        {
            get { return fFIFOUnitCost; }
            set { SetPropertyValue<decimal>("FIFOUnitCost", ref fFIFOUnitCost, value); }
        }
        decimal fFIFOTotalCost;
        public decimal FIFOTotalCost
        {
            get { return fFIFOTotalCost; }
            set { SetPropertyValue<decimal>("FIFOTotalCost", ref fFIFOTotalCost, value); }
        }
        decimal fLIFOUnitCost;
        public decimal LIFOUnitCost
        {
            get { return fLIFOUnitCost; }
            set { SetPropertyValue<decimal>("LIFOUnitCost", ref fLIFOUnitCost, value); }
        }
        decimal fLIFOTotalCost;
        public decimal LIFOTotalCost
        {
            get { return fLIFOTotalCost; }
            set { SetPropertyValue<decimal>("LIFOTotalCost", ref fLIFOTotalCost, value); }
        }
        decimal fTotalValuation;
        public decimal TotalValuation
        {
            get { return fTotalValuation; }
            set { SetPropertyValue<decimal>("TotalValuation", ref fTotalValuation, value); }
        }
        int fDocumentId;
        public int DocumentId
        {
            get { return fDocumentId; }
            set { SetPropertyValue<int>("DocumentId", ref fDocumentId, value); }
        }
        DateTime fTransacted;
        public DateTime Transacted
        {
            get { return fTransacted; }
            set { SetPropertyValue<DateTime>("Transacted", ref fTransacted, value); }
        }
        int fTransactedBy;
        public int TransactedBy
        {
            get { return fTransactedBy; }
            set { SetPropertyValue<int>("TransactedBy", ref fTransactedBy, value); }
        }
        int fTransactionId;
        public int TransactionId
        {
            get { return fTransactionId; }
            set { SetPropertyValue<int>("TransactionId", ref fTransactionId, value); }
        }
        string fRemarks;
        [Size(50)]
        public string Remarks
        {
            get { return fRemarks; }
            set { SetPropertyValue<string>("Remarks", ref fRemarks, value); }
        }


        public int? LastStockMovementId
        {
            get
            {
                return _LastStockMovementId;
            }
            set
            {
                SetPropertyValue("LastStockMovementId", ref _LastStockMovementId, value);
            }
        }

        decimal? fAddedCost;
        public decimal? AddedCost
        {
            get { return fAddedCost; }
            set { SetPropertyValue<decimal?>("AddedCost", ref fAddedCost, value); }
        }

        decimal? fAddedUnitCost;
        public decimal? AddedUnitCost
        {
            get { return fAddedUnitCost; }
            set { SetPropertyValue<decimal?>("AddedUnitCost", ref fAddedUnitCost, value); }
        }

        decimal? fAdjustedAverageCost;
        public decimal? AdjustedAverageCost
        {
            get { return fAdjustedAverageCost; }
            set { SetPropertyValue<decimal?>("AdjustedAverageCost", ref fAdjustedAverageCost, value); }
        }
        int? fCostAdjustmentVoucherId;
        public int? CostAdjustmentVoucherId
        {
            get { return fCostAdjustmentVoucherId; }
            set { SetPropertyValue<int?>("CostAdjustmentVoucherId", ref fCostAdjustmentVoucherId, value); }
        }

        int? fHostBranchId;
        public int? HostBranchId
        {
            get { return fHostBranchId; }
            set { SetPropertyValue<int?>("HostBranchId", ref fHostBranchId, value); }
        }
        public StockMovementLedger(Session session) : base(session) { }
        public StockMovementLedger() : base(new Session()) { }
        public override void AfterConstruction() { base.AfterConstruction(); }
    }

    public partial class CashForm : XPCustomObject
    {
        string fCashType;
        [Key]
        [Size(10)]
        public string CashType
        {
            get { return fCashType; }
            set { SetPropertyValue<string>("CashType", ref fCashType, value); }
        }
        public CashForm(Session session) : base(session) { }
        public CashForm() : base(new Session()) { }
        public override void AfterConstruction() { base.AfterConstruction(); }
    }

    public partial class PackageDetail : XPCustomObject
    {
        int fPackageDetailId;
        [Key(true)]
        public int PackageDetailId
        {
            get { return fPackageDetailId; }
            set { SetPropertyValue<int>("PackageDetailId", ref fPackageDetailId, value); }
        }
        Package fPackageId;
        public Package PackageId
        {
            get { return fPackageId; }
            set { SetPropertyValue<Package>("PackageId", ref fPackageId, value); }
        }
        Stock fStockID;
        public Stock StockID
        {
            get { return fStockID; }
            set { SetPropertyValue<Stock>("StockID", ref fStockID, value); }
        }
        decimal fQuantity;
        public decimal Quantity
        {
            get { return fQuantity; }
            set { SetPropertyValue<decimal>("Quantity", ref fQuantity, value); }
        }
        public PackageDetail(Session session) : base(session) { }
        public PackageDetail() : base(new Session()) { }
        public override void AfterConstruction() { base.AfterConstruction(); }
    }

    public partial class PackageType : XPCustomObject
    {
        string fStockPackageType;
        [Key]
        [Size(10)]
        public string StockPackageType
        {
            get { return fStockPackageType; }
            set { SetPropertyValue<string>("StockPackageType", ref fStockPackageType, value); }
        }
        public PackageType(Session session) : base(session) { }
        public PackageType() : base(new Session()) { }
        public override void AfterConstruction() { base.AfterConstruction(); }
    }

    //public partial class CollectionTallyDetail : XPCustomObject
    ////{
    ////    int fCollectionTallyDetailId;
    ////    [Key(true)]
    ////    public int CollectionTallyDetailId
    ////    {
    ////        get { return fCollectionTallyDetailId; }
    ////        set { SetPropertyValue<int>("CollectionTallyDetailId", ref fCollectionTallyDetailId, value); }
    ////    }
    ////    CollectionTally fCollectionTallyId;
    ////    public CollectionTally CollectionTallyId
    ////    {
    ////        get { return fCollectionTallyId; }
    ////        set { SetPropertyValue<CollectionTally>("CollectionTallyId", ref fCollectionTallyId, value); }
    ////    }
    ////    Customer fCustomerId;
    ////    public Customer CustomerId
    ////    {
    ////        get { return fCustomerId; }
    ////        set { SetPropertyValue<Customer>("CustomerId", ref fCustomerId, value); }
    ////    }
    ////    DateTime fDateOfCollection;
    ////    public DateTime DateOfCollection
    ////    {
    ////        get { return fDateOfCollection; }
    ////        set { SetPropertyValue<DateTime>("DateOfCollection", ref fDateOfCollection, value); }
    ////    }
    ////    decimal fToBeCollectedAmount;
    ////    public decimal ToBeCollectedAmount
    ////    {
    ////        get { return fToBeCollectedAmount; }
    ////        set { SetPropertyValue<decimal>("ToBeCollectedAmount", ref fToBeCollectedAmount, value); }
    ////    }
    ////    byte fNumberOfPaymentsApplied;
    ////    public byte NumberOfPaymentsApplied
    ////    {
    ////        get { return fNumberOfPaymentsApplied; }
    ////        set { SetPropertyValue<byte>("NumberOfPaymentsApplied", ref fNumberOfPaymentsApplied, value); }
    ////    }
    ////    decimal fCollectedAmount;
    ////    public decimal CollectedAmount
    ////    {
    ////        get { return fCollectedAmount; }
    ////        set { SetPropertyValue<decimal>("CollectedAmount", ref fCollectedAmount, value); }
    ////    }
    ////    public CollectionTallyDetail(Session session) : base(session) { }
    ////    public CollectionTallyDetail() : base(new Session()) { }
    ////    public override void AfterConstruction() { base.AfterConstruction(); }
    ////}

    public partial class Barangay : XPCustomObject
    {
        string fBarangayName;
        [Size(50)]
        public string BarangayName
        {
            get { return fBarangayName; }
            set { SetPropertyValue<string>("BarangayName", ref fBarangayName, value); }
        }

        string fBarangayClassification;
        [Size(10)]
        public string BarangayClassification
        {
            get { return fBarangayClassification; }
            set { SetPropertyValue<string>("BarangayClassification", ref fBarangayClassification, value); }
        }
        int fBarangayID;
        [Key(true)]
        public int BarangayID
        {
            get { return fBarangayID; }
            set { SetPropertyValue<int>("BarangayID", ref fBarangayID, value); }
        }
        int fCityTownID;
        public int CityTownID
        {
            get { return fCityTownID; }
            set { SetPropertyValue<int>("CityTownID", ref fCityTownID, value); }
        }
        public Barangay(Session session) : base(session) { }
        public Barangay() : base(new Session()) { }
        public override void AfterConstruction() { base.AfterConstruction(); }
    }

    
    public partial class ProviderLedger : XPCustomObject
    {
        private int? _AccountId;
        private int _LastProviderLedgerId;
        private string _Remarks;
        int fProviderLedgerId;
        [Key(true)]
        public int ProviderLedgerId
        {
            get { return fProviderLedgerId; }
            set { SetPropertyValue<int>("ProviderLedgerId", ref fProviderLedgerId, value); }
        }
        int fDocumentId;
        public int DocumentId
        {
            get { return fDocumentId; }
            set { SetPropertyValue<int>("DocumentId", ref fDocumentId, value); }
        }
        int fProviderId;
        public int ProviderId
        {
            get { return fProviderId; }
            set { SetPropertyValue<int>("ProviderId", ref fProviderId, value); }
        }
        DateTime fTransactionDate;
        public DateTime TransactionDate
        {
            get { return fTransactionDate; }
            set { SetPropertyValue<DateTime>("TransactionDate", ref fTransactionDate, value); }
        }


        public int? AccountId
        {
            get
            {
                return _AccountId;
            }
            set
            {
                SetPropertyValue("AccountId", ref _AccountId, value);
            }
        }

        decimal fPreviousBalance;
        public decimal PreviousBalance
        {
            get { return fPreviousBalance; }
            set { SetPropertyValue<decimal>("PreviousBalance", ref fPreviousBalance, value); }
        }
        decimal fDebit;
        public decimal Debit
        {
            get { return fDebit; }
            set { SetPropertyValue<decimal>("Debit", ref fDebit, value); }
        }
        decimal fCredit;
        public decimal Credit
        {
            get { return fCredit; }
            set { SetPropertyValue<decimal>("Credit", ref fCredit, value); }
        }
        decimal fCurrentBalance;
        public decimal CurrentBalance
        {
            get { return fCurrentBalance; }
            set { SetPropertyValue<decimal>("CurrentBalance", ref fCurrentBalance, value); }
        }
        string fDocReference;
        [Size(50)]
        public string DocReference
        {
            get { return fDocReference; }
            set { SetPropertyValue<string>("DocReference", ref fDocReference, value); }
        }
        int fPostedBy;
        public int PostedBy
        {
            get { return fPostedBy; }
            set { SetPropertyValue<int>("PostedBy", ref fPostedBy, value); }
        }
        DateTime fPosted;
        public DateTime Posted
        {
            get { return fPosted; }
            set { SetPropertyValue<DateTime>("Posted", ref fPosted, value); }
        }

        [Size(SizeAttribute.Unlimited)]
        public string Remarks
        {
            get
            {
                return _Remarks;
            }
            set
            {
                SetPropertyValue("Remarks", ref _Remarks, value);
            }
        }


        public int LastProviderLedgerId
        {
            get
            {
                return _LastProviderLedgerId;
            }
            set
            {
                SetPropertyValue("LastProviderLedgerId", ref _LastProviderLedgerId, value);
            }
        }

        int? fVoucherDetailId;
        public int? VoucherDetailId
        {
            get { return fVoucherDetailId; }
            set { SetPropertyValue<int?>("VoucherDetailId", ref fVoucherDetailId, value); }
        }

        bool fIsArchived;
        public bool IsArchived
        {
            get { return fIsArchived; }
            set { SetPropertyValue<bool>("IsArchived", ref fIsArchived, value); }
        }


        int? fHostBranchId;
        public int? HostBranchId
        {
            get { return fHostBranchId; }
            set { SetPropertyValue<int?>("HostBranchId", ref fHostBranchId, value); }
        }
        public ProviderLedger(Session session) : base(session) { }
        public ProviderLedger() : base(new Session()) { }
        public override void AfterConstruction() { base.AfterConstruction(); }
    }


    public partial class DepartmentLedger : XPCustomObject
    {
        private int? _AccountId;
        private int _LastDepartmentLedgerId;
        private string _Remarks;
        int fDepartmentLedgerId;
        [Key(true)]
        public int DepartmentLedgerId
        {
            get { return fDepartmentLedgerId; }
            set { SetPropertyValue<int>("DepartmentLedgerId", ref fDepartmentLedgerId, value); }
        }
        int fDocumentId;
        public int DocumentId
        {
            get { return fDocumentId; }
            set { SetPropertyValue<int>("DocumentId", ref fDocumentId, value); }
        }
        int fDepartmentId;
        public int DepartmentId
        {
            get { return fDepartmentId; }
            set { SetPropertyValue<int>("DepartmentId", ref fDepartmentId, value); }
        }
        DateTime fTransactionDate;
        public DateTime TransactionDate
        {
            get { return fTransactionDate; }
            set { SetPropertyValue<DateTime>("TransactionDate", ref fTransactionDate, value); }
        }


        public int? AccountId
        {
            get
            {
                return _AccountId;
            }
            set
            {
                SetPropertyValue("AccountId", ref _AccountId, value);
            }
        }

        decimal fPreviousBalance;
        public decimal PreviousBalance
        {
            get { return fPreviousBalance; }
            set { SetPropertyValue<decimal>("PreviousBalance", ref fPreviousBalance, value); }
        }
        decimal fDebit;
        public decimal Debit
        {
            get { return fDebit; }
            set { SetPropertyValue<decimal>("Debit", ref fDebit, value); }
        }
        decimal fCredit;
        public decimal Credit
        {
            get { return fCredit; }
            set { SetPropertyValue<decimal>("Credit", ref fCredit, value); }
        }
        decimal fCurrentBalance;
        public decimal CurrentBalance
        {
            get { return fCurrentBalance; }
            set { SetPropertyValue<decimal>("CurrentBalance", ref fCurrentBalance, value); }
        }
        string fDocReference;
        [Size(50)]
        public string DocReference
        {
            get { return fDocReference; }
            set { SetPropertyValue<string>("DocReference", ref fDocReference, value); }
        }
        int fPostedBy;
        public int PostedBy
        {
            get { return fPostedBy; }
            set { SetPropertyValue<int>("PostedBy", ref fPostedBy, value); }
        }
        DateTime fPosted;
        public DateTime Posted
        {
            get { return fPosted; }
            set { SetPropertyValue<DateTime>("Posted", ref fPosted, value); }
        }

        [Size(SizeAttribute.Unlimited)]
        public string Remarks
        {
            get
            {
                return _Remarks;
            }
            set
            {
                SetPropertyValue("Remarks", ref _Remarks, value);
            }
        }


        public int LastDepartmentLedgerId
        {
            get
            {
                return _LastDepartmentLedgerId;
            }
            set
            {
                SetPropertyValue("LastDepartmentLedgerId", ref _LastDepartmentLedgerId, value);
            }
        }

        int? fVoucherDetailId;
        public int? VoucherDetailId
        {
            get { return fVoucherDetailId; }
            set { SetPropertyValue<int?>("VoucherDetailId", ref fVoucherDetailId, value); }
        }

        bool fIsArchived;
        public bool IsArchived
        {
            get { return fIsArchived; }
            set { SetPropertyValue<bool>("IsArchived", ref fIsArchived, value); }
        }


        int? fHostBranchId;
        public int? HostBranchId
        {
            get { return fHostBranchId; }
            set { SetPropertyValue<int?>("HostBranchId", ref fHostBranchId, value); }
        }
        public DepartmentLedger(Session session) : base(session) { }
        public DepartmentLedger() : base(new Session()) { }
        public override void AfterConstruction() { base.AfterConstruction(); }
    }


    public partial class DivisionLedger : XPCustomObject
    {
        private int? _AccountId;
        private int _LastDivisionLedgerId;
        private string _Remarks;
        int fDivisionLedgerId;
        [Key(true)]
        public int DivisionLedgerId
        {
            get { return fDivisionLedgerId; }
            set { SetPropertyValue<int>("DivisionLedgerId", ref fDivisionLedgerId, value); }
        }
        int fDocumentId;
        public int DocumentId
        {
            get { return fDocumentId; }
            set { SetPropertyValue<int>("DocumentId", ref fDocumentId, value); }
        }
        int fDivisionId;
        public int DivisionId
        {
            get { return fDivisionId; }
            set { SetPropertyValue<int>("DivisionId", ref fDivisionId, value); }
        }
        DateTime fTransactionDate;
        public DateTime TransactionDate
        {
            get { return fTransactionDate; }
            set { SetPropertyValue<DateTime>("TransactionDate", ref fTransactionDate, value); }
        }


        public int? AccountId
        {
            get
            {
                return _AccountId;
            }
            set
            {
                SetPropertyValue("AccountId", ref _AccountId, value);
            }
        }

        decimal fPreviousBalance;
        public decimal PreviousBalance
        {
            get { return fPreviousBalance; }
            set { SetPropertyValue<decimal>("PreviousBalance", ref fPreviousBalance, value); }
        }
        decimal fDebit;
        public decimal Debit
        {
            get { return fDebit; }
            set { SetPropertyValue<decimal>("Debit", ref fDebit, value); }
        }
        decimal fCredit;
        public decimal Credit
        {
            get { return fCredit; }
            set { SetPropertyValue<decimal>("Credit", ref fCredit, value); }
        }
        decimal fCurrentBalance;
        public decimal CurrentBalance
        {
            get { return fCurrentBalance; }
            set { SetPropertyValue<decimal>("CurrentBalance", ref fCurrentBalance, value); }
        }
        string fDocReference;
        [Size(50)]
        public string DocReference
        {
            get { return fDocReference; }
            set { SetPropertyValue<string>("DocReference", ref fDocReference, value); }
        }
        int fPostedBy;
        public int PostedBy
        {
            get { return fPostedBy; }
            set { SetPropertyValue<int>("PostedBy", ref fPostedBy, value); }
        }
        DateTime fPosted;
        public DateTime Posted
        {
            get { return fPosted; }
            set { SetPropertyValue<DateTime>("Posted", ref fPosted, value); }
        }

        [Size(SizeAttribute.Unlimited)]
        public string Remarks
        {
            get
            {
                return _Remarks;
            }
            set
            {
                SetPropertyValue("Remarks", ref _Remarks, value);
            }
        }


        public int LastDivisionLedgerId
        {
            get
            {
                return _LastDivisionLedgerId;
            }
            set
            {
                SetPropertyValue("LastDivisionLedgerId", ref _LastDivisionLedgerId, value);
            }
        }

        int? fVoucherDetailId;
        public int? VoucherDetailId
        {
            get { return fVoucherDetailId; }
            set { SetPropertyValue<int?>("VoucherDetailId", ref fVoucherDetailId, value); }
        }

        bool fIsArchived;
        public bool IsArchived
        {
            get { return fIsArchived; }
            set { SetPropertyValue<bool>("IsArchived", ref fIsArchived, value); }
        }


        int? fHostBranchId;
        public int? HostBranchId
        {
            get { return fHostBranchId; }
            set { SetPropertyValue<int?>("HostBranchId", ref fHostBranchId, value); }
        }
        public DivisionLedger(Session session) : base(session) { }
        public DivisionLedger() : base(new Session()) { }
        public override void AfterConstruction() { base.AfterConstruction(); }
    }


    public partial class SectionLedger : XPCustomObject
    {
        private int? _AccountId;
        private int _LastSectionLedgerId;
        private string _Remarks;
        int fSectionLedgerId;
        [Key(true)]
        public int SectionLedgerId
        {
            get { return fSectionLedgerId; }
            set { SetPropertyValue<int>("SectionLedgerId", ref fSectionLedgerId, value); }
        }
        int fDocumentId;
        public int DocumentId
        {
            get { return fDocumentId; }
            set { SetPropertyValue<int>("DocumentId", ref fDocumentId, value); }
        }
        int fSectionId;
        public int SectionId
        {
            get { return fSectionId; }
            set { SetPropertyValue<int>("SectionId", ref fSectionId, value); }
        }
        DateTime fTransactionDate;
        public DateTime TransactionDate
        {
            get { return fTransactionDate; }
            set { SetPropertyValue<DateTime>("TransactionDate", ref fTransactionDate, value); }
        }


        public int? AccountId
        {
            get
            {
                return _AccountId;
            }
            set
            {
                SetPropertyValue("AccountId", ref _AccountId, value);
            }
        }

        decimal fPreviousBalance;
        public decimal PreviousBalance
        {
            get { return fPreviousBalance; }
            set { SetPropertyValue<decimal>("PreviousBalance", ref fPreviousBalance, value); }
        }
        decimal fDebit;
        public decimal Debit
        {
            get { return fDebit; }
            set { SetPropertyValue<decimal>("Debit", ref fDebit, value); }
        }
        decimal fCredit;
        public decimal Credit
        {
            get { return fCredit; }
            set { SetPropertyValue<decimal>("Credit", ref fCredit, value); }
        }
        decimal fCurrentBalance;
        public decimal CurrentBalance
        {
            get { return fCurrentBalance; }
            set { SetPropertyValue<decimal>("CurrentBalance", ref fCurrentBalance, value); }
        }
        string fDocReference;
        [Size(50)]
        public string DocReference
        {
            get { return fDocReference; }
            set { SetPropertyValue<string>("DocReference", ref fDocReference, value); }
        }
        int fPostedBy;
        public int PostedBy
        {
            get { return fPostedBy; }
            set { SetPropertyValue<int>("PostedBy", ref fPostedBy, value); }
        }
        DateTime fPosted;
        public DateTime Posted
        {
            get { return fPosted; }
            set { SetPropertyValue<DateTime>("Posted", ref fPosted, value); }
        }

        [Size(SizeAttribute.Unlimited)]
        public string Remarks
        {
            get
            {
                return _Remarks;
            }
            set
            {
                SetPropertyValue("Remarks", ref _Remarks, value);
            }
        }


        public int LastSectionLedgerId
        {
            get
            {
                return _LastSectionLedgerId;
            }
            set
            {
                SetPropertyValue("LastSectionLedgerId", ref _LastSectionLedgerId, value);
            }
        }

        int? fVoucherDetailId;
        public int? VoucherDetailId
        {
            get { return fVoucherDetailId; }
            set { SetPropertyValue<int?>("VoucherDetailId", ref fVoucherDetailId, value); }
        }

        bool fIsArchived;
        public bool IsArchived
        {
            get { return fIsArchived; }
            set { SetPropertyValue<bool>("IsArchived", ref fIsArchived, value); }
        }


        int? fHostBranchId;
        public int? HostBranchId
        {
            get { return fHostBranchId; }
            set { SetPropertyValue<int?>("HostBranchId", ref fHostBranchId, value); }
        }
        public SectionLedger(Session session) : base(session) { }
        public SectionLedger() : base(new Session()) { }
        public override void AfterConstruction() { base.AfterConstruction(); }
    }





    /*

    public partial  class ProviderLedger : LedgerBase<Provider>
    {
        int fProviderLedgerId;

        [Key(true)]
        public int ProviderLedgerId
        {
            get { return fProviderLedgerId; }
            set { SetPropertyValue<int>("ProviderLedgerId", ref fProviderLedgerId, value); }
        }

        int fProviderId;
        public int ProviderId
        {
            get { return fProviderId; }
            set { SetPropertyValue<int>("ProviderId", ref fProviderId, value); }
        }


        private int _LastProviderLedgerId;

        public int LastProviderLedgerId
        {
            get { return _LastProviderLedgerId; }
            set { SetPropertyValue("LastProviderLedgerId", ref _LastProviderLedgerId, value); }
        }

        public ProviderLedger(Session session) : base(session) { }
        public ProviderLedger() : base(new Session()) { }
        public override void AfterConstruction() { base.AfterConstruction(); }

    }

    */
    public partial class BinsCategory : XPCustomObject
    {
        string fBinCategory;
        [Key]
        [Size(10)]
        public string BinCategory
        {
            get { return fBinCategory; }
            set { SetPropertyValue<string>("BinCategory", ref fBinCategory, value); }
        }
        string fDescription;
        [Size(20)]
        public string Description
        {
            get { return fDescription; }
            set { SetPropertyValue<string>("Description", ref fDescription, value); }
        }
        public BinsCategory(Session session) : base(session) { }
        public BinsCategory() : base(new Session()) { }
        public override void AfterConstruction() { base.AfterConstruction(); }
    }

    public partial class TypeOfMake : XPCustomObject
    {
        string fStockMakeType;
        [Key]
        [Size(10)]
        public string StockMakeType
        {
            get { return fStockMakeType; }
            set { SetPropertyValue<string>("StockMakeType", ref fStockMakeType, value); }
        }
        public TypeOfMake(Session session) : base(session) { }
        public TypeOfMake() : base(new Session()) { }
        public override void AfterConstruction() { base.AfterConstruction(); }
    }

    public partial class StockFamily : XPCustomObject
    {
        int fStockFamilyID;
        [Key(true)]
        public int StockFamilyID
        {
            get { return fStockFamilyID; }
            set { SetPropertyValue<int>("StockFamilyID", ref fStockFamilyID, value); }
        }
        string fFamilyName;
        [Size(50)]
        public string FamilyName
        {
            get { return fFamilyName; }
            set { SetPropertyValue<string>("FamilyName", ref fFamilyName, value); }
        }
        public StockFamily(Session session) : base(session) { }
        public StockFamily() : base(new Session()) { }
        public override void AfterConstruction() { base.AfterConstruction(); }
    }

    public partial class VoucherDetail : XPCustomObject
    {
        private Nullable<int> _AccountsPayableNonTradeId;
        private Nullable<int> _AccountsReceivableNonTradeId;
        private Nullable<int> _AccountsPayableId;
        private Nullable<int> _AccountsReceivableId;
        int fVoucherDetailId;
        [Key(true)]
        public int VoucherDetailId
        {
            get { return fVoucherDetailId; }
            set { SetPropertyValue<int>("VoucherDetailId", ref fVoucherDetailId, value); }
        }
        int fVoucherId;
        public int VoucherId
        {
            get { return fVoucherId; }
            set { SetPropertyValue<int>("VoucherId", ref fVoucherId, value); }
        }
        int fAccountId;
        public int AccountId
        {
            get { return fAccountId; }
            set { SetPropertyValue<int>("AccountId", ref fAccountId, value); }
        }
        DateTime fTransactionDate;
        public DateTime TransactionDate
        {
            get { return fTransactionDate; }
            set { SetPropertyValue<DateTime>("TransactionDate", ref fTransactionDate, value); }
        }
        decimal fDebit;
        public decimal Debit
        {
            get { return fDebit; }
            set { SetPropertyValue<decimal>("Debit", ref fDebit, value); }
        }
        decimal fCredit;
        public decimal Credit
        {
            get { return fCredit; }
            set { SetPropertyValue<decimal>("Credit", ref fCredit, value); }
        }

        decimal fPreviousDebit;
        public decimal PreviousDebit
        {
            get { return fPreviousDebit; }
            set { SetPropertyValue<decimal>("PreviousDebit", ref fPreviousDebit, value); }
        }
        decimal fPreviousCredit;
        public decimal PreviousCredit
        {
            get { return fPreviousCredit; }
            set { SetPropertyValue<decimal>("PreviousCredit", ref fPreviousCredit, value); }
        }

        Nullable<int> fCustomerId;
        public Nullable<int> CustomerId
        {
            get { return fCustomerId; }
            set { SetPropertyValue<Nullable<int>>("CustomerId", ref fCustomerId, value); }
        }
        Nullable<int> fProviderId;
        public Nullable<int> ProviderId
        {
            get { return fProviderId; }
            set { SetPropertyValue<Nullable<int>>("ProviderId", ref fProviderId, value); }
        }
        Nullable<int> fPersonnelId;
        public Nullable<int> PersonnelId
        {
            get { return fPersonnelId; }
            set { SetPropertyValue<Nullable<int>>("PersonnelId", ref fPersonnelId, value); }
        }
        Nullable<int> fContactId;
        public Nullable<int> ContactId
        {
            get { return fContactId; }
            set { SetPropertyValue<Nullable<int>>("ContactId", ref fContactId, value); }
        }

        Nullable<int> fMemberId;
        public Nullable<int> MemberId
        {
            get { return fMemberId; }
            set { SetPropertyValue<Nullable<int>>("MemberId", ref fMemberId, value); }
        }

        int? fBranchId;
        public int? BranchId
        {
            get { return fBranchId; }
            set { SetPropertyValue<int?>("BranchId", ref fBranchId, value); }
        }

        int? fClientId;
        public int? ClientId
        {
            get { return fClientId; }
            set { SetPropertyValue<int?>("ClientId", ref fClientId, value); }
        }

        int? fSubsidiaryAccountId;
        public int? SubsidiaryAccountId
        {
            get { return fSubsidiaryAccountId; }
            set { SetPropertyValue<int?>("SubsidiaryAccountId", ref fSubsidiaryAccountId, value); }
        }

        public Nullable<int> AccountsPayableNonTradeId
        {
            get
            {
                return _AccountsPayableNonTradeId;
            }
            set
            {
                SetPropertyValue("AccountsPayableNonTradeId", ref _AccountsPayableNonTradeId, value);
            }
        }

        public Nullable<int> AccountsReceivableNonTradeId
        {
            get
            {
                return _AccountsReceivableNonTradeId;
            }
            set
            {
                SetPropertyValue("AccountsReceivableNonTradeId", ref _AccountsReceivableNonTradeId, value);
            }
        }

        public Nullable<int> AccountsPayableId
        {
            get
            {
                return _AccountsPayableId;
            }
            set
            {
                SetPropertyValue("AccountsPayableId", ref _AccountsPayableId, value);
            }
        }

        public Nullable<int> AccountsReceivableId
        {
            get
            {
                return _AccountsReceivableId;
            }
            set
            {
                SetPropertyValue("AccountsReceivableId", ref _AccountsReceivableId, value);
            }
        }

        int? fPurchaseRequestId;
        public int? PurchaseRequestId
        {
            get { return fPurchaseRequestId; }
            set { SetPropertyValue<int?>("PurchaseRequestId", ref fPurchaseRequestId, value); }
        }

        int? fDepartmentId;
        public int? DepartmentId
        {
            get { return fDepartmentId; }
            set { SetPropertyValue<int?>("DepartmentId", ref fDepartmentId, value); }
        }

        int? fDivisionId;
        public int? DivisionId
        {
            get { return fDivisionId; }
            set { SetPropertyValue<int?>("DivisionId", ref fDivisionId, value); }
        }
        int? fSectionId;
        public int? SectionId
        {
            get { return fSectionId; }
            set { SetPropertyValue<int?>("SectionId", ref fSectionId, value); }
        }
        bool fIsCancelled;
        public bool IsCancelled
        {
            get { return fIsCancelled; }
            set { SetPropertyValue<bool>("IsCancelled", ref fIsCancelled, value); }
        }

        string fRemarks;
        [Size(100)]
        public string Remarks
        {
            get { return fRemarks; }
            set
            {
                if (value != null)
                    SetPropertyValue<string>("Remarks", ref fRemarks, value.Substring(0, Math.Min(value.Length, 50)));
            }
        }

        int? fAccountsPayableConfigId;
        public int? AccountsPayableConfigId
        {
            get { return fAccountsPayableConfigId; }
            set { SetPropertyValue<int?>("AccountsPayableConfigId", ref fAccountsPayableConfigId, value); }
        }

        int? fAccountsReceivableConfigId;
        public int? AccountsReceivableConfigId
        {
            get { return fAccountsReceivableConfigId; }
            set { SetPropertyValue<int?>("AccountsReceivableConfigId", ref fAccountsReceivableConfigId, value); }
        }

        int? fLedgerId;
        public int? LedgerId
        {
            get { return fLedgerId; }
            set { SetPropertyValue<int?>("LedgerId", ref fLedgerId, value); }
        }

        int? fCostCenterId;
        public int? CostCenterId
        {
            get { return fCostCenterId; }
            set { SetPropertyValue<int?>("CostCenterId", ref fCostCenterId, value); }
        }

        public VoucherDetail(Session session) : base(session) { }
        public VoucherDetail() : base(new Session()) { }
        public override void AfterConstruction() { base.AfterConstruction(); }
    }

    public partial class Client : XPCustomObject
    {
        private int _LastClientLedgerId;
        int fClientId;
        [Key(true)]
        public int ClientId
        {
            get { return fClientId; }
            set { SetPropertyValue<int>("ClientId", ref fClientId, value); }
        }
        string fClientName;
        [Size(100)]
        public string ClientName
        {
            get { return fClientName; }
            set { SetPropertyValue<string>("ClientName", ref fClientName, value); }
        }

        string fBusinessStyle;
        [Size(100)]
        public string BusinessStyle
        {
            get { return fBusinessStyle; }
            set { SetPropertyValue<string>("BusinessStyle", ref fBusinessStyle, value); }
        }

        string fNickName;
        [Size(25)]
        public string NickName
        {
            get { return fNickName; }
            set { SetPropertyValue<string>("NickName", ref fNickName, value); }
        }

        string fLastName;
        [Size(25)]
        public string LastName
        {
            get { return fLastName; }
            set { SetPropertyValue<string>("LastName", ref fLastName, value); }
        }
        string fFirstName;
        [Size(25)]
        public string FirstName
        {
            get { return fFirstName; }
            set { SetPropertyValue<string>("FirstName", ref fFirstName, value); }
        }
        string fMiddleName;
        [Size(25)]
        public string MiddleName
        {
            get { return fMiddleName; }
            set { SetPropertyValue<string>("MiddleName", ref fMiddleName, value); }
        }
        string fNameSuffix;
        [Size(10)]
        public string NameSuffix
        {
            get { return fNameSuffix; }
            set { SetPropertyValue<string>("NameSuffix", ref fNameSuffix, value); }
        }
        string fTitleOfCourtesy;
        [Size(10)]
        public string TitleOfCourtesy
        {
            get { return fTitleOfCourtesy; }
            set { SetPropertyValue<string>("TitleOfCourtesy", ref fTitleOfCourtesy, value); }
        }

        string fContactPerson;
        [Size(50)]
        public string ContactPerson
        {
            get { return fContactPerson; }
            set { SetPropertyValue<string>("ContactPerson", ref fContactPerson, value); }
        }
        string fContactTitle;
        [Size(30)]
        public string ContactTitle
        {
            get { return fContactTitle; }
            set { SetPropertyValue<string>("ContactTitle", ref fContactTitle, value); }
        }
        int fContactPersonContactId;
        public int ContactPersonContactId
        {
            get { return fContactPersonContactId; }
            set { SetPropertyValue<int>("ContactPersonContactId", ref fContactPersonContactId, value); }
        }
        int fClientContactInfoId;
        public int ClientContactInfoId
        {
            get { return fClientContactInfoId; }
            set { SetPropertyValue<int>("ClientContactInfoId", ref fClientContactInfoId, value); }
        }


        public int LastClientLedgerId
        {
            get
            {
                return _LastClientLedgerId;
            }
            set
            {
                SetPropertyValue("LastClientLedgerId", ref _LastClientLedgerId, value);
            }
        }

        bool fIsAllowSpecialPrice;
        public bool IsAllowSpecialPrice
        {
            get { return fIsAllowSpecialPrice; }
            set { SetPropertyValue<bool>("IsAllowSpecialPrice", ref fIsAllowSpecialPrice, value); }
        }


        bool fIsDealer;
        public bool IsDealer
        {
            get { return fIsDealer; }
            set { SetPropertyValue<bool>("IsDealer", ref fIsDealer, value); }
        }

        private bool _IsActive;
        public bool IsActive
        {
            get
            {
                return _IsActive;
            }
            set
            {
                SetPropertyValue("IsActive", ref _IsActive, value);
            }
        }

        int? fBranchId;

        public int? BranchId
        {
            get { return fBranchId; }
            set { SetPropertyValue<int?>("BranchId", ref fBranchId, value); }
        }

        int? fCompanyId;

        public int? CompanyId
        {
            get { return fCompanyId; }
            set { SetPropertyValue<int?>("CompanyId", ref fCompanyId, value); }
        }

        string fTIN;
        [Size(25)]
        public string TIN
        {
            get { return fTIN; }
            set { SetPropertyValue<string>("TIN", ref fTIN, value); }
        }
        public Client(Session session) : base(session) { }
        public Client() : base(new Session()) { }
        public override void AfterConstruction() { base.AfterConstruction(); }
    }

    public partial class StockReceipt : XPCustomObject
    {

        private DateTime _DueDate;
        int fStockReceiptId;
        [Key(true)]
        public int StockReceiptId
        {
            get { return fStockReceiptId; }
            set { SetPropertyValue<int>("StockReceiptId", ref fStockReceiptId, value); }
        }
        int fDocumentId;
        public int DocumentId
        {
            get { return fDocumentId; }
            set { SetPropertyValue<int>("DocumentId", ref fDocumentId, value); }
        }

        private Nullable<int> _PurchaseOrderId;

        public Nullable<int> PurchaseOrderId
        {
            get
            {
                return _PurchaseOrderId;
            }
            set
            {
                SetPropertyValue<Nullable<int>>("PurchaseOrderId", ref _PurchaseOrderId, value);
            }
        }

        string fReferenceDoc;
        [Size(25)]
        public string ReferenceDoc
        {
            get { return fReferenceDoc; }
            set { SetPropertyValue<string>("ReferenceDoc", ref fReferenceDoc, value); }
        }
        DateTime fTransactionDate;
        public DateTime TransactionDate
        {
            get { return fTransactionDate; }
            set { SetPropertyValue<DateTime>("TransactionDate", ref fTransactionDate, value); }
        }

        public DateTime DueDate
        {
            get
            {
                return _DueDate;
            }
            set
            {
                SetPropertyValue("DueDate", ref _DueDate, value);
            }
        }
        int fStockReceivedBy;
        public int StockReceivedBy
        {
            get { return fStockReceivedBy; }
            set { SetPropertyValue<int>("StockReceivedBy", ref fStockReceivedBy, value); }
        }
        Nullable<int> fProviderId;
        public Nullable<int> ProviderId
        {
            get { return fProviderId; }
            set {
                SetPropertyValue<Nullable<int>>("ProviderId", ref fProviderId, value);
            }
        }

        int? fBranchId;
        public int? BranchId
        {
            get { return fBranchId; }
            set { SetPropertyValue<int?>("BranchId", ref fBranchId, value); }
        }


        int? fContactId;
        public int? ContactId
        {
            get { return fContactId; }
            set { SetPropertyValue<int?>("ContactId", ref fContactId, value); }
        }
        int? fCustomerId;
        public int? CustomerId
        {
            get { return fCustomerId; }
            set { SetPropertyValue<int?>("CustomerId", ref fCustomerId, value); }
        }

        int? fClientId;
        public int? ClientId
        {
            get { return fClientId; }
            set { SetPropertyValue<int?>("ClientId", ref fClientId, value); }
        }

        int? fPersonnelId;
        public int? PersonnelId
        {
            get { return fPersonnelId; }
            set { SetPropertyValue<int?>("PersonnelId", ref fPersonnelId, value); }
        }
        int? fMemberId;
        public int? MemberId
        {
            get { return fMemberId; }
            set { SetPropertyValue<int?>("MemberId", ref fMemberId, value); }
        }

        int? fSubsidiaryAccountId;
        public int? SubsidiaryAccountId
        {
            get { return fSubsidiaryAccountId; }
            set { SetPropertyValue<int?>("SubsidiaryAccountId", ref fSubsidiaryAccountId, value); }
        }


        int? fDeliveryId;
        public int? DeliveryId
        {
            get { return fDeliveryId; }
            set { SetPropertyValue<int?>("DeliveryId", ref fDeliveryId, value); }
        }

        bool fIsConsignment;
        public bool IsConsignment
        {
            get { return fIsConsignment; }
            set { SetPropertyValue<bool>("IsConsignment", ref fIsConsignment, value); }
        }
        decimal fTotalCost;
        public decimal TotalCost
        {
            get { return fTotalCost; }
            set { SetPropertyValue<decimal>("TotalCost", ref fTotalCost, value); }
        }

        decimal fFreightCharge;
        //[ColumnDefaultValue(0)]
        public decimal FreightCharge
        {
            get { return fFreightCharge; }
            set { SetPropertyValue<decimal>("FreightCharge", ref fFreightCharge, value); }
        }

        decimal fDiscount;
        //[ColumnDefaultValue(0)]
        public decimal Discount
        {
            get { return fDiscount; }
            set { SetPropertyValue<decimal>("Discount", ref fDiscount, value); }
        }

        int? fAP_VoucherId;
        public int? AP_VoucherId
        {
            get { return fAP_VoucherId; }
            set { SetPropertyValue<int?>("AP_VoucherId", ref fAP_VoucherId, value); }
        }

        string fAP_VoucherIds;
        public string AP_VoucherIds
        {
            get { return fAP_VoucherIds; }
            set { SetPropertyValue<string>("AP_VoucherIds", ref fAP_VoucherIds, value); }
        }

        int? fFreight_VoucherId;
        public int? Freight_VoucherId
        {
            get { return fFreight_VoucherId; }
            set { SetPropertyValue<int?>("Freight_VoucherId", ref fFreight_VoucherId, value); }
        }

        bool fIsFreightPartial;
        public bool IsFreightPartial
        {
            get { return fIsFreightPartial; }
            set { SetPropertyValue<bool>("IsFreightPartial", ref fIsFreightPartial, value); }
        }

        bool fIsCancelled;
        public bool IsCancelled
        {
            get { return fIsCancelled; }
            set { SetPropertyValue<bool>("IsCancelled", ref fIsCancelled, value); }
        }

        int? fTransactionId;
        public int? TransactionId
        {
            get { return fTransactionId; }
            set { SetPropertyValue<int?>("TransactionId", ref fTransactionId, value); }
        }

        int? hostBranchId;
        public int? HostBranchId
        {
            get => hostBranchId;
            set => SetPropertyValue(nameof(HostBranchId), ref hostBranchId, value);
        }

        string fRemarks;
        [Size(100)]
        public string Remarks
        {
            get { return fRemarks; }
            set { SetPropertyValue<string>("Remarks", ref fRemarks, value); }
        }

        byte? fStatus;
        public byte? Status
        {
            get { return fStatus; }
            set { SetPropertyValue<byte?>("Status", ref fStatus, value); }
        }

        int? fCostCenterId;
        public int? CostCenterId
        {
            get { return fCostCenterId; }
            set { SetPropertyValue<int?>("CostCenterId", ref fCostCenterId, value); }
        }

        int? fDepartmentId;
        public int? DepartmentId
        {
            get { return fDepartmentId; }
            set { SetPropertyValue<int?>("DepartmentId", ref fDepartmentId, value); }
        }

        int? fDivisionId;
        public int? DivisionId
        {
            get { return fDivisionId; }
            set { SetPropertyValue<int?>("DivisionId", ref fDivisionId, value); }
        }
        int? fSectionId;
        public int? SectionId
        {
            get { return fSectionId; }
            set { SetPropertyValue<int?>("SectionId", ref fSectionId, value); }
        }
        public StockReceipt(Session session) : base(session) { }
        public StockReceipt() : base(new Session()) { }
        public override void AfterConstruction() { base.AfterConstruction(); }
    }
    public partial class CashCount : XPCustomObject
    {
        int fCashCountId;
        [Key(true)]
        public int CashCountId
        {
            get { return fCashCountId; }
            set { SetPropertyValue<int>("CashCountId", ref fCashCountId, value); }
        }

        int fCashRegisterId;
        public int CashRegisterId
        {
            get { return fCashRegisterId; }
            set { SetPropertyValue<int>("CashRegisterId", ref fCashRegisterId, value); }
        }


        int fBill1000;
        public int Bill1000
        {
            get { return fBill1000; }
            set { SetPropertyValue<int>("Bill1000", ref fBill1000, value); }
        }

        int fBill500;
        public int Bill500
        {
            get { return fBill500; }
            set { SetPropertyValue<int>("Bill500", ref fBill500, value); }
        }

        int fBill200;
        public int Bill200
        {
            get { return fBill200; }
            set { SetPropertyValue<int>("Bill200", ref fBill200, value); }
        }

        int fBill100;
        public int Bill100
        {
            get { return fBill100; }
            set { SetPropertyValue<int>("Bill100", ref fBill100, value); }
        }

        int fBill50;
        public int Bill50
        {
            get { return fBill50; }
            set { SetPropertyValue<int>("Bill50", ref fBill50, value); }
        }

        int fBill20;
        public int Bill20
        {
            get { return fBill20; }
            set { SetPropertyValue<int>("Bill20", ref fBill20, value); }
        }

        int fBill10;
        public int Bill10
        {
            get { return fBill10; }
            set { SetPropertyValue<int>("Bill10", ref fBill10, value); }
        }

        int fBill5;
        public int Bill5
        {
            get { return fBill5; }
            set { SetPropertyValue<int>("Bill5", ref fBill5, value); }
        }

        int fBill1;
        public int Bill1
        {
            get { return fBill1; }
            set { SetPropertyValue<int>("Bill1", ref fBill1, value); }
        }


        int fBill025;
        public int Bill025
        {
            get { return fBill025; }
            set { SetPropertyValue<int>("Bill025", ref fBill025, value); }
        }

        int fBill010;
        public int Bill010
        {
            get { return fBill010; }
            set { SetPropertyValue<int>("Bill010", ref fBill010, value); }
        }

        int fBill005;
        public int Bill005
        {
            get { return fBill005; }
            set { SetPropertyValue<int>("Bill005", ref fBill005, value); }
        }

        int fBill001;
        public int Bill001
        {
            get { return fBill001; }
            set { SetPropertyValue<int>("Bill001", ref fBill001, value); }
        }

        decimal fTotalAmount;
        public decimal TotalAmount
        {
            get { return fTotalAmount; }
            set { SetPropertyValue<decimal>("TotalAmount", ref fTotalAmount, value); }
        }

        int fPersonnelId;
        public int PersonnelId
        {
            get { return fPersonnelId; }
            set { SetPropertyValue<int>("PersonnelId", ref fPersonnelId, value); }
        }

        DateTime fTimeStamp;
        public DateTime TimeStamp
        {
            get { return fTimeStamp; }
            set { SetPropertyValue<DateTime>("TimeStamp", ref fTimeStamp, value); }
        }

        bool fIsClosing;
        public bool IsClosing
        {
            get { return fIsClosing; }
            set { SetPropertyValue<bool>("IsClosing", ref fIsClosing, value); }
        }

        int fTransactionLogId;
        public int TransactionLogId
        {
            get { return fTransactionLogId; }
            set { SetPropertyValue<int>("TransactionLogId", ref fTransactionLogId, value); }
        }
        public CashCount(Session session) : base(session) { }
        public CashCount() : base(new Session()) { }
        public override void AfterConstruction() { base.AfterConstruction(); }
    }

    public partial class CashRegister : XPCustomObject
    {
        int fCashRegisterId;
        [Key(true)]
        public int CashRegisterId
        {
            get { return fCashRegisterId; }
            set { SetPropertyValue<int>("CashRegisterId", ref fCashRegisterId, value); }
        }
        string fBrand;
        [Size(15)]
        public string Brand
        {
            get { return fBrand; }
            set { SetPropertyValue<string>("Brand", ref fBrand, value); }
        }
        string fModel;
        [Size(10)]
        public string Model
        {
            get { return fModel; }
            set { SetPropertyValue<string>("Model", ref fModel, value); }
        }
        string fSerialNo;
        [Size(10)]
        public string SerialNo
        {
            get { return fSerialNo; }
            set { SetPropertyValue<string>("SerialNo", ref fSerialNo, value); }
        }
        decimal fOpeningCashBalance;
        public decimal OpeningCashBalance
        {
            get { return fOpeningCashBalance; }
            set { SetPropertyValue<decimal>("OpeningCashBalance", ref fOpeningCashBalance, value); }
        }
        decimal fTotalCashIN;
        public decimal TotalCashIN
        {
            get { return fTotalCashIN; }
            set { SetPropertyValue<decimal>("TotalCashIN", ref fTotalCashIN, value); }
        }
        decimal fTotalCashOUT;
        public decimal TotalCashOUT
        {
            get { return fTotalCashOUT; }
            set { SetPropertyValue<decimal>("TotalCashOUT", ref fTotalCashOUT, value); }
        }
        decimal fEndingCashBalance;
        public decimal EndingCashBalance
        {
            get { return fEndingCashBalance; }
            set { SetPropertyValue<decimal>("EndingCashBalance", ref fEndingCashBalance, value); }
        }
        int fCurrentCashierEmpID;
        public int CurrentCashierEmpID
        {
            get { return fCurrentCashierEmpID; }
            set { SetPropertyValue<int>("CurrentCashierEmpID", ref fCurrentCashierEmpID, value); }
        }
        DateTime fLastTransaction;
        public DateTime LastTransaction
        {
            get { return fLastTransaction; }
            set { SetPropertyValue<DateTime>("LastTransaction", ref fLastTransaction, value); }
        }
        string fLocation;
        [Size(50)]
        public string Location
        {
            get { return fLocation; }
            set { SetPropertyValue<string>("Location", ref fLocation, value); }
        }

        int fTransactionLogId;
        public int TransactionLogId
        {
            get { return fTransactionLogId; }
            set { SetPropertyValue<int>("TransactionLogId", ref fTransactionLogId, value); }
        }


        bool fIsOpen;
        public bool IsOpen
        {
            get { return fIsOpen; }
            set { SetPropertyValue<bool>("IsOpen", ref fIsOpen, value); }
        }

        DateTime fTransactionStarted;
        public DateTime TransactionStarted
        {
            get { return fTransactionStarted; }
            set { SetPropertyValue<DateTime>("TransactionStarted", ref fTransactionStarted, value); }
        }

        int? fLastCashRegisterTransactionDetailId;
        public int? LastCashRegisterTransactionDetailId
        {
            get { return fLastCashRegisterTransactionDetailId; }
            set { SetPropertyValue<int?>("LastCashRegisterTransactionDetailId", ref fLastCashRegisterTransactionDetailId, value); }
        }

        public CashRegister(Session session) : base(session) { }
        public CashRegister() : base(new Session()) { }
        public override void AfterConstruction() { base.AfterConstruction(); }
    }

    public partial class JournalHeader : XPCustomObject
    {
        int? hostBranchId;
        private Nullable<int> _CostCenterId;
        int fJournalHeaderId;
        [Key(true)]
        public int JournalHeaderId
        {
            get { return fJournalHeaderId; }
            set { SetPropertyValue<int>("JournalHeaderId", ref fJournalHeaderId, value); }
        }
        int fDocumentId;
        public int DocumentId
        {
            get { return fDocumentId; }
            set { SetPropertyValue<int>("DocumentId", ref fDocumentId, value); }
        }
        DateTime fTransactionDate;
        public DateTime TransactionDate
        {
            get { return fTransactionDate; }
            set { SetPropertyValue<DateTime>("TransactionDate", ref fTransactionDate, value); }
        }
        string fName;
        [Size(50)]
        public string Name
        {
            get { return fName; }
            set { SetPropertyValue<string>("Name", ref fName, value); }
        }
        Nullable<int> fVoucherId;
        public Nullable<int> VoucherId
        {
            get { return fVoucherId; }
            set { SetPropertyValue<Nullable<int>>("VoucherId", ref fVoucherId, value); }
        }
        Nullable<int> fCustomerId;
        public Nullable<int> CustomerId
        {
            get { return fCustomerId; }
            set { SetPropertyValue<Nullable<int>>("CustomerId", ref fCustomerId, value); }
        }
        Nullable<int> fPersonnelId;
        public Nullable<int> PersonnelId
        {
            get { return fPersonnelId; }
            set { SetPropertyValue<Nullable<int>>("PersonnelId", ref fPersonnelId, value); }
        }
        Nullable<int> fProviderId;
        public Nullable<int> ProviderId
        {
            get { return fProviderId; }
            set { SetPropertyValue<Nullable<int>>("ProviderId", ref fProviderId, value); }
        }
        Nullable<int> fClientId;
        public Nullable<int> ClientId
        {
            get { return fClientId; }
            set { SetPropertyValue<Nullable<int>>("ClientId", ref fClientId, value); }
        }
        Nullable<int> fContactId;
        public Nullable<int> ContactId
        {
            get { return fContactId; }
            set { SetPropertyValue<Nullable<int>>("ContactId", ref fContactId, value); }
        }

        bool fIsCancelled;
        public bool IsCancelled
        {
            get { return fIsCancelled; }
            set { SetPropertyValue<bool>("IsCancelled", ref fIsCancelled, value); }
        }
        Nullable<int> fTransactionId;
        public Nullable<int> TransactionId
        {
            get { return fTransactionId; }
            set { SetPropertyValue<Nullable<int>>("TransactionId", ref fTransactionId, value); }
        }
        string fParticulars;
        [Size(50)]
        public string Particulars
        {
            get { return fParticulars; }
            set { SetPropertyValue<string>("Particulars", ref fParticulars, value); }
        }

        public Nullable<int> CostCenterId
        {
            get
            {
                return _CostCenterId;
            }
            set
            {
                SetPropertyValue("CostCenterId", ref _CostCenterId, value);
            }
        }

        public int? HostBranchId
        {
            get => hostBranchId;
            set => SetPropertyValue(nameof(HostBranchId), ref hostBranchId, value);
        }

        public JournalHeader(Session session) : base(session) { }
        public JournalHeader() : base(new Session()) { }
        public override void AfterConstruction() { base.AfterConstruction(); }
    }

    public partial class CustomerLedger : XPCustomObject
    {
        private int _AccountId;
        private int _LastCustomerLedgerId;
        private string _Remarks;
        int fCustomerLedgerId;
        [Key(true)]
        public int CustomerLedgerId
        {
            get { return fCustomerLedgerId; }
            set { SetPropertyValue<int>("CustomerLedgerId", ref fCustomerLedgerId, value); }
        }
        int fDocumentId;
        public int DocumentId
        {
            get { return fDocumentId; }
            set { SetPropertyValue<int>("DocumentId", ref fDocumentId, value); }
        }
        int fCustomerId;
        public int CustomerId
        {
            get { return fCustomerId; }
            set { SetPropertyValue<int>("CustomerId", ref fCustomerId, value); }
        }
        DateTime fTransactionDate;
        public DateTime TransactionDate
        {
            get { return fTransactionDate; }
            set { SetPropertyValue<DateTime>("TransactionDate", ref fTransactionDate, value); }
        }


        public int AccountId
        {
            get
            {
                return _AccountId;
            }
            set
            {
                SetPropertyValue("AccountId", ref _AccountId, value);
            }
        }

        decimal fPreviousBalance;
        public decimal PreviousBalance
        {
            get { return fPreviousBalance; }
            set { SetPropertyValue<decimal>("PreviousBalance", ref fPreviousBalance, value); }
        }
        decimal fDebit;
        public decimal Debit
        {
            get { return fDebit; }
            set { SetPropertyValue<decimal>("Debit", ref fDebit, value); }
        }
        decimal fCredit;
        public decimal Credit
        {
            get { return fCredit; }
            set { SetPropertyValue<decimal>("Credit", ref fCredit, value); }
        }
        decimal fCurrentBalance;
        public decimal CurrentBalance
        {
            get { return fCurrentBalance; }
            set { SetPropertyValue<decimal>("CurrentBalance", ref fCurrentBalance, value); }
        }
        string fDocReference;
        [Size(50)]
        public string DocReference
        {
            get { return fDocReference; }
            set { SetPropertyValue<string>("DocReference", ref fDocReference, value); }
        }
        int fPostedBy;
        public int PostedBy
        {
            get { return fPostedBy; }
            set { SetPropertyValue<int>("PostedBy", ref fPostedBy, value); }
        }
        DateTime fPosted;
        public DateTime Posted
        {
            get { return fPosted; }
            set { SetPropertyValue<DateTime>("Posted", ref fPosted, value); }
        }

        [Size(SizeAttribute.Unlimited)]
        public string Remarks
        {
            get
            {
                return _Remarks;
            }
            set
            {
                SetPropertyValue("Remarks", ref _Remarks, value);
            }
        }


        public int LastCustomerLedgerId
        {
            get
            {
                return _LastCustomerLedgerId;
            }
            set
            {
                SetPropertyValue("LastCustomerLedgerId", ref _LastCustomerLedgerId, value);
            }
        }

        int? fVoucherDetailId;
        public int? VoucherDetailId
        {
            get { return fVoucherDetailId; }
            set { SetPropertyValue<int?>("VoucherDetailId", ref fVoucherDetailId, value); }
        }

        bool fIsArchived;
        public bool IsArchived
        {
            get { return fIsArchived; }
            set { SetPropertyValue<bool>("IsArchived", ref fIsArchived, value); }
        }

        int? fHostBranchId;
        public int? HostBranchId
        {
            get { return fHostBranchId; }
            set { SetPropertyValue<int?>("HostBranchId", ref fHostBranchId, value); }
        }
        public CustomerLedger(Session session) : base(session) { }
        public CustomerLedger() : base(new Session()) { }
        public override void AfterConstruction() { base.AfterConstruction(); }
    }

    //public partial class AccountClass : XPCustomObject
    //{
    //    string fAccountClassName;
    //    [Key]
    //    [Size(50)]
    //    public string AccountClassName
    //    {
    //        get { return fAccountClassName; }
    //        set { SetPropertyValue<string>("AccountClassName", ref fAccountClassName, value); }
    //    }
    //    string fAccountCode;
    //    [Size(10)]
    //    public string AccountCode
    //    {
    //        get { return fAccountCode; }
    //        set { SetPropertyValue<string>("AccountCode", ref fAccountCode, value); }
    //    }
    //    string fDescription;
    //    [Size(50)]
    //    public string Description
    //    {
    //        get { return fDescription; }
    //        set { SetPropertyValue<string>("Description", ref fDescription, value); }
    //    }
    //    string fDocCode;
    //    [Size(10)]
    //    public string DocCode
    //    {
    //        get { return fDocCode; }
    //        set { SetPropertyValue<string>("DocCode", ref fDocCode, value); }
    //    }
    //    public AccountClass(Session session) : base(session) { }
    //    public AccountClass() : base(new Session()) { }
    //    public override void AfterConstruction() { base.AfterConstruction(); }
    //}

    public partial class AccountingPeriod : XPCustomObject
    {
        int fAccountingPeriodId;
        [Key(true)]
        public int AccountingPeriodId
        {
            get { return fAccountingPeriodId; }
            set { SetPropertyValue<int>("AccountingPeriodId", ref fAccountingPeriodId, value); }
        }
        DateTime fStartDate;
        public DateTime StartDate
        {
            get { return fStartDate; }
            set { SetPropertyValue<DateTime>("StartDate", ref fStartDate, value); }
        }
        DateTime fEndDate;
        public DateTime EndDate
        {
            get { return fEndDate; }
            set { SetPropertyValue<DateTime>("EndDate", ref fEndDate, value); }
        }
        bool fIsActive;
        public bool IsActive
        {
            get { return fIsActive; }
            set { SetPropertyValue<bool>("IsActive", ref fIsActive, value); }
        }
        bool fIsArchive;
        public bool IsArchive
        {
            get { return fIsArchive; }
            set { SetPropertyValue<bool>("IsArchive", ref fIsArchive, value); }
        }
        public AccountingPeriod(Session session) : base(session) { }
        public AccountingPeriod() : base(new Session()) { }
        public override void AfterConstruction() { base.AfterConstruction(); }
    }

    public partial class VoucherTemplate : XPCustomObject
    {
        int fVoucherTemplateId;
        [Key(true)]
        public int VoucherTemplateId
        {
            get { return fVoucherTemplateId; }
            set { SetPropertyValue<int>("VoucherTemplateId", ref fVoucherTemplateId, value); }
        }

        string fTemplateName;
        public string TemplateName
        {
            get { return fTemplateName; }
            set { SetPropertyValue<string>("TemplateName", ref fTemplateName, value); }
        }

        string fDocCode;
        public string DocCode
        {
            get { return fDocCode; }
            set { SetPropertyValue<string>("DocCode", ref fDocCode, value); }
        }     

        int fAccountId;
        public int AccountId
        {
            get { return fAccountId; }
            set { SetPropertyValue<int>("AccountId", ref fAccountId, value); }
        }

        string fAccountName;
        public string AccountName
        {
            get { return fAccountName; }
            set { SetPropertyValue<string>("AccountName", ref fAccountName, value); }
        }

        public VoucherTemplate(Session session) : base(session) { }
        public VoucherTemplate() : base(new Session()) { }
        public override void AfterConstruction() { base.AfterConstruction(); }




    }

    public partial class VoucherTemplateDetail : XPCustomObject
    {
        int fVoucherTemplateDetailId;
        [Key(true)]
        public int VoucherTemplateDetailId
        {
            get { return fVoucherTemplateDetailId; }
            set { SetPropertyValue<int>("VoucherTemplateDetailId", ref fVoucherTemplateDetailId, value); }
        }

        int fVoucherTemplateId;
        public int VoucherTemplateId
        {
            get { return fVoucherTemplateId; }
            set { SetPropertyValue<int>("VoucherTemplateId", ref fVoucherTemplateId, value); }
        }

        int fAccountId;
        public int AccountId
        {
            get { return fAccountId; }
            set { SetPropertyValue<int>("AccountId", ref fAccountId, value); }
        }

        string fAccountName;
        [Size(50)]
        public string AccountName
        {
            get { return fAccountName; }
            set { SetPropertyValue<string>("AccountName", ref fAccountName, value); }
        }

        string fDebitCredit;
        [Size(6)]
        public string DebitCredit
        {
            get { return fDebitCredit; }
            set { SetPropertyValue<string>("DebitCredit", ref fDebitCredit, value); }
        }

        string fInputKey;
        [Size(10)]
        public string InputKey
        {
            get { return fInputKey; }
            set { SetPropertyValue<string>("InputKey", ref fInputKey, value); }
        }

        bool fIsRequired;
        public bool IsRequired
        {
            get { return fIsRequired; }
            set { SetPropertyValue<bool>("IsRequired", ref fIsRequired, value); }
        }



        public VoucherTemplateDetail(Session session) : base(session) { }
        public VoucherTemplateDetail() : base(new Session()) { }
        public override void AfterConstruction() { base.AfterConstruction(); }


    }

    public partial class JV_Liquidation : XPCustomObject
    {
        int fJV_LiquidationId;
        [Key(true)]
        public int JV_LiquidationId
        {
            get { return fJV_LiquidationId; }
            set { SetPropertyValue<int>("JV_LiquidationId", ref fJV_LiquidationId, value); }
        }

        int? fLiquidationTemplateId;
        public int? LiquidationTemplateId
        {
            get { return fLiquidationTemplateId; }
            set { SetPropertyValue<int?>("LiquidationTemplateId", ref fLiquidationTemplateId, value); }
        }

        int? fReferenceDocumentId;
        public int? ReferenceDocumentId
        {
            get { return fReferenceDocumentId; }
            set { SetPropertyValue<int?>("ReferenceDocumentId", ref fReferenceDocumentId, value); }
        }
        int? fReferenceServiceDocumentId;
        public int? ReferenceServiceDocumentId
        {
            get { return fReferenceServiceDocumentId; }
            set { SetPropertyValue<int?>("ReferenceServiceDocumentId", ref fReferenceServiceDocumentId, value); }
        }
        int? fMother_VoucherId;
        public int? Mother_VoucherId
        {
            get { return fMother_VoucherId; }
            set { SetPropertyValue<int?>("Mother_VoucherId", ref fMother_VoucherId, value); }
        }

        int? fLiquidation_VoucherId;
        public int? Liquidation_VoucherId
        {
            get { return fLiquidation_VoucherId; }
            set { SetPropertyValue<int?>("Liquidation_VoucherId", ref fLiquidation_VoucherId, value); }
        }


        int fReferenceServiceDetailId;
        public int ReferenceServiceDetailId
        {
            get { return fReferenceServiceDetailId; }
            set { SetPropertyValue<int>("ReferenceServiceDetailId", ref fReferenceServiceDetailId, value); }
        }

        decimal fLiquidationAmount;
        public decimal LiquidationAmount
        {
            get { return fLiquidationAmount; }
            set { SetPropertyValue<decimal>("LiquidationAmount", ref fLiquidationAmount, value); }
        }

        string fReferenceServiceDetailIds;
        public string ReferenceServiceDetailIds
        {
            get { return fReferenceServiceDetailIds; }
            set { SetPropertyValue<string>("ReferenceServiceDetailIds", ref fReferenceServiceDetailIds, value); }
        }

        bool fIsCancelled;
        public bool IsCancelled
        {
            get { return fIsCancelled; }
            set { SetPropertyValue<bool>("IsCancelled", ref fIsCancelled, value); }
        }

        public JV_Liquidation(Session session) : base(session) { }
        public JV_Liquidation() : base(new Session()) { }
        public override void AfterConstruction() { base.AfterConstruction(); }


    }

    //public partial class SalesPerson : XPCustomObject
    //{
    //    int fSellerId;
    //    [Key(true)]
    //    public int SellerId
    //    {
    //        get { return fSellerId; }
    //        set { SetPropertyValue<int>("SellerId", ref fSellerId, value); }
    //    }
    //    int fPersonneld;
    //    public int Personneld
    //    {
    //        get { return fPersonneld; }
    //        set { SetPropertyValue<int>("Personneld", ref fPersonneld, value); }
    //    }
    //    float fCommissionRate;
    //    public float CommissionRate
    //    {
    //        get { return fCommissionRate; }
    //        set { SetPropertyValue<float>("CommissionRate", ref fCommissionRate, value); }
    //    }

    //    DateTime fGrantRoleDate;
    //    public DateTime GrantRoleDate
    //    {
    //        get { return fGrantRoleDate; }
    //        set { SetPropertyValue<DateTime>("GrantRoleDate", ref fGrantRoleDate, value); }
    //    }
    //    DateTime fRevokeRoleDate;
    //    public DateTime RevokeRoleDate
    //    {
    //        get { return fRevokeRoleDate; }
    //        set { SetPropertyValue<DateTime>("RevokeRoleDate", ref fRevokeRoleDate, value); }
    //    }
    //    bool fIsActive;
    //    public bool IsActive
    //    {
    //        get { return fIsActive; }
    //        set { SetPropertyValue<bool>("IsActive", ref fIsActive, value); }
    //    }

    //    public SalesPerson(Session session) : base(session) { }
    //    public SalesPerson() : base(new Session()) { }
    //    public override void AfterConstruction() { base.AfterConstruction(); }
    //}

    public partial class TransactionLog : XPCustomObject
    {
        int fTransactionId;
        [Key(true)]
        public int TransactionId
        {
            get { return fTransactionId; }
            set { SetPropertyValue<int>("TransactionId", ref fTransactionId, value); }
        }
        int fCompanyId;
        public int CompanyId
        {
            get { return fCompanyId; }
            set { SetPropertyValue<int>("CompanyId", ref fCompanyId, value); }
        }
        string fUserName;
        [Size(50)]
        public string UserName
        {
            get { return fUserName; }
            set { SetPropertyValue<string>("UserName", ref fUserName, value); }
        }
        int fPersonnelId;
        public int PersonnelId
        {
            get { return fPersonnelId; }
            set { SetPropertyValue<int>("PersonnelId", ref fPersonnelId, value); }
        }
        DateTime fTransactionDate;
        public DateTime TransactionDate
        {
            get { return fTransactionDate; }
            set { SetPropertyValue<DateTime>("TransactionDate", ref fTransactionDate, value); }
        }
        string fDescription;
        [Size(255)]
        public string Description
        {
            get { return fDescription; }
            set { SetPropertyValue<string>("Description", ref fDescription, value); }
        }
        string fAction;
        [Size(255)]
        public string Action
        {
            get { return fAction; }
            set { SetPropertyValue<string>("Action", ref fAction, value); }
        }
        int fBranchId;
        public int BranchId
        {
            get { return fBranchId; }
            set { SetPropertyValue<int>("BranchId", ref fBranchId, value); }
        }
        string fFormCaption;
        public string FormCaption
        {
            get { return fFormCaption; }
            set { SetPropertyValue<string>("FormCaption", ref fFormCaption, value); }
        }
        string fActionType;
        public string ActionType
        {
            get { return fActionType; }
            set { SetPropertyValue<string>("ActionType", ref fActionType, value); }
        }

        int? fDocumentId;
        public int? DocumentId
        {
            get { return fDocumentId; }
            set { SetPropertyValue<int?>("DocumentId", ref fDocumentId, value); }
        }

        string fMAC_Address;
        public string MAC_Address
        {
            get { return fMAC_Address; }
            set { SetPropertyValue<string>("MAC_Address", ref fMAC_Address, value); }
        }

        public TransactionLog(Session session) : base(session) { }
        public TransactionLog() : base(new Session()) { }
        public override void AfterConstruction() { base.AfterConstruction(); }
    }

    public partial class PurchaseOrderDetailForService : XPCustomObject
    {
        int fPurchaseOrderServiceId;
        [Key(true)]
        public int PurchaseOrderServiceId
        {
            get { return fPurchaseOrderServiceId; }
            set { SetPropertyValue<int>("PurchaseOrderServiceId", ref fPurchaseOrderServiceId, value); }
        }
        PurchaseOrder fPurchaseOrderId;
        public PurchaseOrder PurchaseOrderId
        {
            get { return fPurchaseOrderId; }
            set { SetPropertyValue<PurchaseOrder>("PurchaseOrderId", ref fPurchaseOrderId, value); }
        }
        int fServiceId;
        public int ServiceId
        {
            get { return fServiceId; }
            set { SetPropertyValue<int>("ServiceId", ref fServiceId, value); }
        }
        decimal fQuantity;
        public decimal Quantity
        {
            get { return fQuantity; }
            set { SetPropertyValue<decimal>("Quantity", ref fQuantity, value); }
        }
        decimal fUnitCost;
        public decimal UnitCost
        {
            get { return fUnitCost; }
            set { SetPropertyValue<decimal>("UnitCost", ref fUnitCost, value); }
        }
        decimal fTotalCost;
        public decimal TotalCost
        {
            get { return fTotalCost; }
            set { SetPropertyValue<decimal>("TotalCost", ref fTotalCost, value); }
        }
        int fServiceQuotationDetailId;
        public int ServiceQuotationDetailId
        {
            get { return fServiceQuotationDetailId; }
            set { SetPropertyValue<int>("ServiceQuotationDetailId", ref fServiceQuotationDetailId, value); }
        }

        int? fCostCenterId;
        public int? CostCenterId
        {
            get { return fCostCenterId; }
            set { SetPropertyValue<int?>("CostCenterId", ref fCostCenterId, value); }
        }

        public PurchaseOrderDetailForService(Session session) : base(session) { }
        public PurchaseOrderDetailForService() : base(new Session()) { }
        public override void AfterConstruction() { base.AfterConstruction(); }
    }

    public partial class ServiceDetail : XPCustomObject
    {
        int fServiceDetailId;
        [Key(true)]
        public int ServiceDetailId
        {
            get { return fServiceDetailId; }
            set { SetPropertyValue<int>("ServiceDetailId", ref fServiceDetailId, value); }
        }
        Service fServiceId;
        public Service ServiceId
        {
            get { return fServiceId; }
            set { SetPropertyValue<Service>("ServiceId", ref fServiceId, value); }
        }
        byte[] fScopeOfWork;
        public byte[] ScopeOfWork
        {
            get { return fScopeOfWork; }
            set { SetPropertyValue<byte[]>("ScopeOfWork", ref fScopeOfWork, value); }
        }

        int? fCostCenterId;
        public int? CostCenterId
        {
            get { return fCostCenterId; }
            set { SetPropertyValue<int?>("CostCenterId", ref fCostCenterId, value); }
        }

        public ServiceDetail(Session session) : base(session) { }
        public ServiceDetail() : base(new Session()) { }
        public override void AfterConstruction() { base.AfterConstruction(); }
    }

    public partial class Company : XPCustomObject
    {
        int fCompanyId;
        [Key(true)]
        public int CompanyId
        {
            get { return fCompanyId; }
            set { SetPropertyValue<int>("CompanyId", ref fCompanyId, value); }
        }
        string fCompanyCode;
        [Size(50)]
        public string CompanyCode
        {
            get { return fCompanyCode; }
            set { SetPropertyValue<string>("CompanyCode", ref fCompanyCode, value); }
        }
        string fCompanyName;
        [Size(150)]
        public string CompanyName
        {
            get { return fCompanyName; }
            set { SetPropertyValue<string>("CompanyName", ref fCompanyName, value); }
        }
        string fCompanyAddress;
        [Size(255)]
        public string CompanyAddress
        {
            get { return fCompanyAddress; }
            set { SetPropertyValue<string>("CompanyAddress", ref fCompanyAddress, value); }
        }
        string fCompanyAddress2;
        [Size(255)]
        public string CompanyAddress2
        {
            get { return fCompanyAddress2; }
            set { SetPropertyValue<string>("CompanyAddress2", ref fCompanyAddress2, value); }
        }
        string fContactPersonName;
        [Size(50)]
        public string ContactPersonName
        {
            get { return fContactPersonName; }
            set { SetPropertyValue<string>("ContactPersonName", ref fContactPersonName, value); }
        }
        string fContactPersonTitle;
        [Size(50)]
        public string ContactPersonTitle
        {
            get { return fContactPersonTitle; }
            set { SetPropertyValue<string>("ContactPersonTitle", ref fContactPersonTitle, value); }
        }

        byte[] fCompanyLogo;

        public byte[] CompanyLogo
        {
            get { return fCompanyLogo; }
            set { SetPropertyValue<byte[]>("CompanyLogo", ref fCompanyLogo, value); }
        }
        int? fContactInfoId;
        public int? ContactInfoId
        {
            get { return fContactInfoId; }
            set { SetPropertyValue<int?>("ContactInfoId", ref fContactInfoId, value); }
        }
        int fCompanyContactInfoId;
        public int CompanyContactInfoId
        {
            get { return fCompanyContactInfoId; }
            set { SetPropertyValue<int>("CompanyContactInfoId", ref fCompanyContactInfoId, value); }
        }
        string fCompanyClass;
        [Size(10)]
        public string CompanyClass
        {
            get { return fCompanyClass; }
            set { SetPropertyValue<string>("CompanyClass", ref fCompanyClass, value); }
        }
        string fCompanyType;
        public string CompanyType
        {
            get { return fCompanyType; }
            set { SetPropertyValue<string>("CompanyType", ref fCompanyType, value); }
        }
        private bool _IsActive;
        public bool IsActive
        {
            get
            {
                return _IsActive;
            }
            set
            {
                SetPropertyValue("IsActive", ref _IsActive, value);
            }
        }

        // Fields...
        private string _TIN;
        private string _Address2;
        [Size(150)]
        public string Address2
        {
            get
            {
                return _Address2;
            }
            set
            {
                SetPropertyValue("Address2", ref _Address2, value);
            }
        }

        [Size(75)]
        public string TIN
        {
            get
            {
                return _TIN;
            }
            set
            {
                SetPropertyValue("TIN", ref _TIN, value);
            }
        }
        public Company(Session session) : base(session) { }
        public Company() : base(new Session()) { }
        public override void AfterConstruction() { base.AfterConstruction(); }
    }

    public partial class StockClass : XPCustomObject
    {
        int fStockClassId;
        [Key(true)]
        public int StockClassId
        {
            get { return fStockClassId; }
            set { SetPropertyValue<int>("StockClassId", ref fStockClassId, value); }
        }
        string fClassName;
        [Size(50)]
        public string ClassName
        {
            get { return fClassName; }
            set { SetPropertyValue<string>("ClassName", ref fClassName, value); }
        }

        byte? fStatus;
        public byte? Status
        {
            get { return fStatus; }
            set { SetPropertyValue<byte?>("Status", ref fStatus, value); }
        }


        public StockClass(Session session) : base(session) { }
        public StockClass() : base(new Session()) { }
        public override void AfterConstruction() { base.AfterConstruction(); }
    }
    public partial class StockGenericDescription : XPCustomObject
    {
        private bool _IsActive;
        int fStockGenericDescriptionId;
        [Key(true)]
        public int StockGenericDescriptionId
        {
            get { return fStockGenericDescriptionId; }
            set { SetPropertyValue<int>("StockGenericDescriptionId", ref fStockGenericDescriptionId, value); }
        }

        Nullable<int> fStockClassId;
        public Nullable<int> StockClassId
        {
            get { return fStockClassId; }
            set { SetPropertyValue<Nullable<int>>("StockClassId", ref fStockClassId, value); }
        }

        Nullable<int> fStockBrandId;
        public Nullable<int> StockBrandId
        {
            get { return fStockBrandId; }
            set { SetPropertyValue<Nullable<int>>("StockBrandId", ref fStockBrandId, value); }
        }
        string fStockModel;
        public string StockModel
        {
            get { return fStockModel; }
            set { SetPropertyValue<string>("StockModel", ref fStockModel, value); }
        }

        Nullable<int> fStockCategoryId;
        public Nullable<int> StockCategoryId
        {
            get { return fStockCategoryId; }
            set { SetPropertyValue<Nullable<int>>("StockCategoryId", ref fStockCategoryId, value); }
        }
        string fPartNumber;
        public string PartNumber
        {
            get { return fPartNumber; }
            set { SetPropertyValue<string>("PartNumber", ref fPartNumber, value); }
        }

        string fDescription;
        public string Description
        {
            get { return fDescription; }
            set { SetPropertyValue<string>("Description", ref fDescription, value); }
        }

        string fSpecs;
        public string Specs
        {
            get { return fSpecs; }
            set { SetPropertyValue<string>("Specs", ref fSpecs, value); }
        }

        string fUnitOfMeasure;
        [Size(16)]
        public string UnitOfMeasure
        {
            get { return fUnitOfMeasure; }
            set { SetPropertyValue<string>("UnitOfMeasure", ref fUnitOfMeasure, value); }
        }

        public bool IsActive
        {
            get
            {
                return _IsActive;
            }
            set
            {
                SetPropertyValue("IsActive", ref _IsActive, value);
            }
        }


        public StockGenericDescription(Session session) : base(session) { }
        public StockGenericDescription() : base(new Session()) { }
        public override void AfterConstruction() { base.AfterConstruction(); }
    }

    public partial class StockDefinitionRequest : XPCustomObject
    {
        private bool _IsApproved;
        int fStockDefinitionRequestId;
        [Key(true)]
        public int StockDefinitionRequestId
        {
            get { return fStockDefinitionRequestId; }
            set { SetPropertyValue<int>("StockDefinitionRequestId", ref fStockDefinitionRequestId, value); }
        }

        Nullable<int> fStockClassId;
        public Nullable<int> StockClassId
        {
            get { return fStockClassId; }
            set { SetPropertyValue<Nullable<int>>("StockClassId", ref fStockClassId, value); }
        }

        Nullable<int> fStockCategoryId;
        public Nullable<int> StockCategoryId
        {
            get { return fStockCategoryId; }
            set { SetPropertyValue<Nullable<int>>("StockCategoryId", ref fStockCategoryId, value); }
        }
        string fDescription;
        [Size(1000)]
        public string Description
        {
            get { return fDescription; }
            set { SetPropertyValue<string>("Description", ref fDescription, value); }
        }

        string fShortDescription;
        [Size(80)]
        public string ShortDescription
        {
            get { return fShortDescription; }
            set { SetPropertyValue<string>("ShortDescription", ref fShortDescription, value); }
        }
        string fPartNumber;
        public string PartNumber
        {
            get { return fPartNumber; }
            set { SetPropertyValue<string>("PartNumber", ref fPartNumber, value); }
        }

        string fSpecs;
        public string Specs
        {
            get { return fSpecs; }
            set { SetPropertyValue<string>("Specs", ref fSpecs, value); }
        }


        bool fIsSerialized;
        public bool IsSerialized
        {
            get { return fIsSerialized; }
            set { SetPropertyValue<bool>("IsSerialized", ref fIsSerialized, value); }
        }

        public bool IsApproved
        {
            get
            {
                return _IsApproved;
            }

            set
            {
                SetPropertyValue("IsApproved", ref _IsApproved, value);
            }
        }


        public StockDefinitionRequest(Session session) : base(session) { }
        public StockDefinitionRequest() : base(new Session()) { }
        public override void AfterConstruction() { base.AfterConstruction(); }
    }



    public partial class CashRegisterTransactionDetail : XPCustomObject
    {
        int fCashRegisterTransactionEntryID;
        [Key(true)]
        public int CashRegisterTransactionEntryID
        {
            get { return fCashRegisterTransactionEntryID; }
            set { SetPropertyValue<int>("CashRegisterTransactionEntryID", ref fCashRegisterTransactionEntryID, value); }
        }
        int fCashRegisterId;
        public int CashRegisterId
        {
            get { return fCashRegisterId; }
            set { SetPropertyValue<int>("CashRegisterId", ref fCashRegisterId, value); }
        }

        int fTransactionLogId;
        public int TransactionLogId
        {
            get { return fTransactionLogId; }
            set { SetPropertyValue<int>("TransactionLogId", ref fTransactionLogId, value); }
        }



        Nullable<int> fSaleHeaderId;
        public Nullable<int> SalesHeaderId
        {
            get { return fSaleHeaderId; }
            set { SetPropertyValue<Nullable<int>>("SalesHeaderId", ref fSaleHeaderId, value); }
        }

        Nullable<int> fDocumentId;
        public Nullable<int> DocumentId
        {
            get { return fDocumentId; }
            set { SetPropertyValue<Nullable<int>>("DocumentId", ref fDocumentId, value); }
        }

        int fCashierId;
        public int CashierId
        {
            get { return fCashierId; }
            set { SetPropertyValue<int>("CashierId", ref fCashierId, value); }
        }
        decimal fPreviousCashBalance;
        public decimal PreviousCashBalance
        {
            get { return fPreviousCashBalance; }
            set { SetPropertyValue<decimal>("PreviousCashBalance", ref fPreviousCashBalance, value); }
        }
        decimal fNetSalesAmount;
        public decimal NetSalesAmount
        {
            get { return fNetSalesAmount; }
            set { SetPropertyValue<decimal>("NetSalesAmount", ref fNetSalesAmount, value); }
        }
        decimal fAmountTendered;
        public decimal AmountTendered
        {
            get { return fAmountTendered; }
            set { SetPropertyValue<decimal>("AmountTendered", ref fAmountTendered, value); }
        }
        decimal fChange;
        public decimal Change
        {
            get { return fChange; }
            set { SetPropertyValue<decimal>("Change", ref fChange, value); }
        }

        decimal fCashIN;

        public decimal CashIN
        {
            get { return fCashIN; }
            set { SetPropertyValue<decimal>("CashIN", ref fCashIN, value); }
        }

        decimal fCashOUT;

        public decimal CashOUT
        {
            get { return fCashOUT; }
            set { SetPropertyValue<decimal>("CashOUT", ref fCashOUT, value); }
        }
        decimal fCommulativeCashIN;

        public decimal CommulativeCashIN
        {
            get { return fCommulativeCashIN; }
            set { SetPropertyValue<decimal>("CommulativeCashIN", ref fCommulativeCashIN, value); }
        }

        decimal fCommulativeCashOUT;

        public decimal CommulativeCashOUT
        {
            get { return fCommulativeCashOUT; }
            set { SetPropertyValue<decimal>("CommulativeCashOUT", ref fCommulativeCashOUT, value); }
        }
        decimal fNewCashBalance;
        public decimal NewCashBalance
        {
            get { return fNewCashBalance; }
            set { SetPropertyValue<decimal>("NewCashBalance", ref fNewCashBalance, value); }
        }
        string fCashType;
        [Size(10)]
        public string CashType
        {
            get { return fCashType; }
            set { SetPropertyValue<string>("CashType", ref fCashType, value); }
        }

        bool fIsBeginCashTrans;
        public bool IsBeginCashTrans
        {
            get { return fIsBeginCashTrans; }
            set { SetPropertyValue<bool>("IsBeginCashTrans", ref fIsBeginCashTrans, value); }
        }


        int fVoucherDetailId;
        public int VoucherDetailId
        {
            get { return fVoucherDetailId; }
            set { SetPropertyValue<int>("VoucherDetailId", ref fVoucherDetailId, value); }
        }


        int fLastCashRegisterTransactionEntryId;
        public int LastCashRegisterTransactionEntryId
        {
            get { return fLastCashRegisterTransactionEntryId; }
            set { SetPropertyValue<int>("LastCashRegisterTransactionEntryId", ref fLastCashRegisterTransactionEntryId, value); }
        }


        public CashRegisterTransactionDetail(Session session) : base(session) { }
        public CashRegisterTransactionDetail() : base(new Session()) { }
        public override void AfterConstruction() { base.AfterConstruction(); }
    }

    public partial class Incentive : XPCustomObject
    {
        byte fNetworkLevel;
        [Key]
        public byte NetworkLevel
        {
            get { return fNetworkLevel; }
            set { SetPropertyValue<byte>("NetworkLevel", ref fNetworkLevel, value); }
        }
        decimal fIncentiveRate;
        public decimal IncentiveRate
        {
            get { return fIncentiveRate; }
            set { SetPropertyValue<decimal>("IncentiveRate", ref fIncentiveRate, value); }
        }
        decimal fMinimumPurchase;
        public decimal MinimumPurchase
        {
            get { return fMinimumPurchase; }
            set { SetPropertyValue<decimal>("MinimumPurchase", ref fMinimumPurchase, value); }
        }
        decimal fMaximumPurchase;
        public decimal MaximumPurchase
        {
            get { return fMaximumPurchase; }
            set { SetPropertyValue<decimal>("MaximumPurchase", ref fMaximumPurchase, value); }
        }
        public Incentive(Session session) : base(session) { }
        public Incentive() : base(new Session()) { }
        public override void AfterConstruction() { base.AfterConstruction(); }
    }

    public partial class PurchaseReturnDetail : XPCustomObject
    {
        int fPurchaseReturnDetailId;
        [Key(true)]
        public int PurchaseReturnDetailId
        {
            get { return fPurchaseReturnDetailId; }
            set { SetPropertyValue<int>("PurchaseReturnDetailId", ref fPurchaseReturnDetailId, value); }
        }
        int fPurchaseReturnId;
        public int PurchaseReturnId
        {
            get { return fPurchaseReturnId; }
            set { SetPropertyValue<int>("PurchaseReturnId", ref fPurchaseReturnId, value); }
        }


        int fPurchaseOrderStockId;
        public int PurchaseOrderStockId
        {
            get { return fPurchaseOrderStockId; }
            set { SetPropertyValue<int>("PurchaseOrderStockId", ref fPurchaseOrderStockId, value); }
        }

        int fStockInventoryId;
        public int StockInventoryId
        {
            get { return fStockInventoryId; }
            set { SetPropertyValue<int>("StockInventoryId", ref fStockInventoryId, value); }
        }

        int fStockId;
        public int StockId
        {
            get { return fStockId; }
            set { SetPropertyValue<int>("StockId", ref fStockId, value); }
        }

        int fPackageId;
         public int PackageId
        {
            get { return fPackageId; }
            set { SetPropertyValue<int>("PackageId", ref fPackageId, value); }
        }


        int? fStockMovementId;
        public int? StockMovementId
        {
            get { return fStockMovementId; }
            set { SetPropertyValue<int?>("StockMovementId", ref fStockMovementId, value); }
        }


        decimal fQuantity;
        public decimal Quantity
        {
            get { return fQuantity; }
            set { SetPropertyValue<decimal>("Quantity", ref fQuantity, value); }
        }
        string fUnitOfMeasure;
        [Size(10)]
        public string UnitOfMeasure
        {
            get { return fUnitOfMeasure; }
            set { SetPropertyValue<string>("UnitOfMeasure", ref fUnitOfMeasure, value); }
        }

        string fSerialNumbers;
        [Size(SizeAttribute.Unlimited)]
        public string SerialNumbers
        {
            get { return fSerialNumbers; }
            set { SetPropertyValue<string>("SerialNumbers", ref fSerialNumbers, value); }
        }



        decimal fUnitCost;
        public decimal UnitCost
        {
            get { return fUnitCost; }
            set { SetPropertyValue<decimal>("UnitCost", ref fUnitCost, value); }
        }
        decimal fTotalCost;
        public decimal TotalCost
        {
            get { return fTotalCost; }
            set { SetPropertyValue<decimal>("TotalCost", ref fTotalCost, value); }
        }


        decimal fUnitPrice;
        public decimal UnitPrice
        {
            get { return fUnitPrice; }
            set { SetPropertyValue<decimal>("UnitPrice", ref fUnitPrice, value); }
        }


        decimal fTotalPrice;
        public decimal TotalPrice
        {
            get { return fTotalPrice; }
            set { SetPropertyValue<decimal>("TotalPrice", ref fTotalPrice, value); }
        }

       
        decimal? fUnitCostTax;
        public decimal? UnitCostTax
        {
            get { return fUnitCostTax; }
            set { SetPropertyValue<decimal?>("UnitCostTax", ref fUnitCostTax, value); }
        }

        decimal? fUnitCostTaxIncluded;
        public decimal? UnitCostTaxIncluded
        {
            get { return fUnitCostTaxIncluded; }
            set { SetPropertyValue<decimal?>("UnitCostTaxIncluded", ref fUnitCostTaxIncluded, value); }
        }
        decimal? fUnitCostTaxExcluded;
        public decimal? UnitCostTaxExcluded
        {
            get { return fUnitCostTaxExcluded; }
            set { SetPropertyValue<decimal?>("UnitCostTaxExcluded", ref fUnitCostTaxExcluded, value); }
        }
        bool fUnitCostIsTaxIncluded;
        public bool UnitCostIsTaxIncluded
        {
            get { return fUnitCostIsTaxIncluded; }
            set { SetPropertyValue<bool>("UnitCostIsTaxIncluded", ref fUnitCostIsTaxIncluded, value); }
        }


        decimal? fVATAmount;
        public decimal? VATAmount
        {
            get { return fVATAmount; }
            set { SetPropertyValue<decimal?>("VATAmount", ref fVATAmount, value); }
        }
       
        decimal? fTotalCostTaxIncluded;
        public decimal? TotalCostTaxIncluded
        {
            get { return fTotalCostTaxIncluded; }
            set { SetPropertyValue<decimal?>("TotalCostTaxIncluded", ref fTotalCostTaxIncluded, value); }
        }
        decimal? fTotalCostTaxExcluded;
        public decimal? TotalCostTaxExcluded
        {
            get { return fTotalCostTaxExcluded; }
            set { SetPropertyValue<decimal?>("TotalCostTaxExcluded", ref fTotalCostTaxExcluded, value); }
        }


        bool fIsTaxIncluded;
        public bool IsTaxIncluded
        {
            get { return fIsTaxIncluded; }
            set { SetPropertyValue<bool>("IsTaxIncluded", ref fIsTaxIncluded, value); }
        }
        bool fUnitPriceIsTaxIncluded;
        public bool UnitPriceIsTaxIncluded
        {
            get { return fUnitPriceIsTaxIncluded; }
            set { SetPropertyValue<bool>("UnitPriceIsTaxIncluded", ref fUnitPriceIsTaxIncluded, value); }
        }

        int? fCostCenterId;
        public int? CostCenterId
        {
            get { return fCostCenterId; }
            set { SetPropertyValue<int?>("CostCenterId", ref fCostCenterId, value); }
        }

        bool fIsItemCancelled;
        public bool IsItemCancelled
        {
            get { return fIsItemCancelled; }
            set { SetPropertyValue<bool>("IsItemCancelled", ref fIsItemCancelled, value); }
        }


        public PurchaseReturnDetail(Session session) : base(session) { }
        public PurchaseReturnDetail() : base(new Session()) { }
        public override void AfterConstruction() { base.AfterConstruction(); }
    }

    public partial class LoanRegister : XPCustomObject
    {
        int fLoanId;
        [Key(true)]
        public int LoanId
        {
            get { return fLoanId; }
            set { SetPropertyValue<int>("LoanId", ref fLoanId, value); }
        }
        int fContactId;
        public int ContactId
        {
            get { return fContactId; }
            set { SetPropertyValue<int>("ContactId", ref fContactId, value); }
        }
        DateTime fTransactionDate;
        public DateTime TransactionDate
        {
            get { return fTransactionDate; }
            set { SetPropertyValue<DateTime>("TransactionDate", ref fTransactionDate, value); }
        }
        string fLoanMode;
        [Size(1)]
        public string LoanMode
        {
            get { return fLoanMode; }
            set { SetPropertyValue<string>("LoanMode", ref fLoanMode, value); }
        }
        string fLoanType;
        [Size(2)]
        public string LoanType
        {
            get { return fLoanType; }
            set { SetPropertyValue<string>("LoanType", ref fLoanType, value); }
        }
        int fPurposeId;
        public int PurposeId
        {
            get { return fPurposeId; }
            set { SetPropertyValue<int>("PurposeId", ref fPurposeId, value); }
        }
        int fAccountId;
        public int AccountId
        {
            get { return fAccountId; }
            set { SetPropertyValue<int>("AccountId", ref fAccountId, value); }
        }
        decimal fPRINCIPAL_AMOUNT;
        public decimal PRINCIPAL_AMOUNT
        {
            get { return fPRINCIPAL_AMOUNT; }
            set { SetPropertyValue<decimal>("PRINCIPAL_AMOUNT", ref fPRINCIPAL_AMOUNT, value); }
        }
        decimal fPRINCIPAL_PAID;
        public decimal PRINCIPAL_PAID
        {
            get { return fPRINCIPAL_PAID; }
            set { SetPropertyValue<decimal>("PRINCIPAL_PAID", ref fPRINCIPAL_PAID, value); }
        }
        decimal fPRINCIPAL_INST;
        public decimal PRINCIPAL_INST
        {
            get { return fPRINCIPAL_INST; }
            set { SetPropertyValue<decimal>("PRINCIPAL_INST", ref fPRINCIPAL_INST, value); }
        }
        decimal fPRINCIPAL_BALANCE;
        public decimal PRINCIPAL_BALANCE
        {
            get { return fPRINCIPAL_BALANCE; }
            set { SetPropertyValue<decimal>("PRINCIPAL_BALANCE", ref fPRINCIPAL_BALANCE, value); }
        }
        decimal fPRINCIPAL_DISCOUNT;
        public decimal PRINCIPAL_DISCOUNT
        {
            get { return fPRINCIPAL_DISCOUNT; }
            set { SetPropertyValue<decimal>("PRINCIPAL_DISCOUNT", ref fPRINCIPAL_DISCOUNT, value); }
        }
        decimal fPRINCIPAL_ARREARS;
        public decimal PRINCIPAL_ARREARS
        {
            get { return fPRINCIPAL_ARREARS; }
            set { SetPropertyValue<decimal>("PRINCIPAL_ARREARS", ref fPRINCIPAL_ARREARS, value); }
        }
        decimal fPRINCIPAL_LASTPAID;
        public decimal PRINCIPAL_LASTPAID
        {
            get { return fPRINCIPAL_LASTPAID; }
            set { SetPropertyValue<decimal>("PRINCIPAL_LASTPAID", ref fPRINCIPAL_LASTPAID, value); }
        }
        char fPRINCIPAL_NO_COLLECT;
        public char PRINCIPAL_NO_COLLECT
        {
            get { return fPRINCIPAL_NO_COLLECT; }
            set { SetPropertyValue<char>("PRINCIPAL_NO_COLLECT", ref fPRINCIPAL_NO_COLLECT, value); }
        }
        decimal fINTEREST_PERCENT;
        public decimal INTEREST_PERCENT
        {
            get { return fINTEREST_PERCENT; }
            set { SetPropertyValue<decimal>("INTEREST_PERCENT", ref fINTEREST_PERCENT, value); }
        }
        decimal fINTEREST_AMOUNT;
        public decimal INTEREST_AMOUNT
        {
            get { return fINTEREST_AMOUNT; }
            set { SetPropertyValue<decimal>("INTEREST_AMOUNT", ref fINTEREST_AMOUNT, value); }
        }
        decimal fINTEREST_ADV;
        public decimal INTEREST_ADV
        {
            get { return fINTEREST_ADV; }
            set { SetPropertyValue<decimal>("INTEREST_ADV", ref fINTEREST_ADV, value); }
        }
        decimal fINTEREST_INST;
        public decimal INTEREST_INST
        {
            get { return fINTEREST_INST; }
            set { SetPropertyValue<decimal>("INTEREST_INST", ref fINTEREST_INST, value); }
        }
        decimal fINTEREST_PAID;
        public decimal INTEREST_PAID
        {
            get { return fINTEREST_PAID; }
            set { SetPropertyValue<decimal>("INTEREST_PAID", ref fINTEREST_PAID, value); }
        }
        decimal fINTEREST_BALANCE;
        public decimal INTEREST_BALANCE
        {
            get { return fINTEREST_BALANCE; }
            set { SetPropertyValue<decimal>("INTEREST_BALANCE", ref fINTEREST_BALANCE, value); }
        }
        decimal fINTEREST_ARREARS;
        public decimal INTEREST_ARREARS
        {
            get { return fINTEREST_ARREARS; }
            set { SetPropertyValue<decimal>("INTEREST_ARREARS", ref fINTEREST_ARREARS, value); }
        }
        decimal fINTEREST_DISCOUNT;
        public decimal INTEREST_DISCOUNT
        {
            get { return fINTEREST_DISCOUNT; }
            set { SetPropertyValue<decimal>("INTEREST_DISCOUNT", ref fINTEREST_DISCOUNT, value); }
        }
        decimal fINTEREST_LASTPAID;
        public decimal INTEREST_LASTPAID
        {
            get { return fINTEREST_LASTPAID; }
            set { SetPropertyValue<decimal>("INTEREST_LASTPAID", ref fINTEREST_LASTPAID, value); }
        }
        char fINTEREST_NO_COLLECT;
        public char INTEREST_NO_COLLECT
        {
            get { return fINTEREST_NO_COLLECT; }
            set { SetPropertyValue<char>("INTEREST_NO_COLLECT", ref fINTEREST_NO_COLLECT, value); }
        }
        decimal fTOTAL_INST;
        public decimal TOTAL_INST
        {
            get { return fTOTAL_INST; }
            set { SetPropertyValue<decimal>("TOTAL_INST", ref fTOTAL_INST, value); }
        }
        decimal fNETAMOUNT;
        public decimal NETAMOUNT
        {
            get { return fNETAMOUNT; }
            set { SetPropertyValue<decimal>("NETAMOUNT", ref fNETAMOUNT, value); }
        }
        int fPAYMENT_TERMS;
        public int PAYMENT_TERMS
        {
            get { return fPAYMENT_TERMS; }
            set { SetPropertyValue<int>("PAYMENT_TERMS", ref fPAYMENT_TERMS, value); }
        }
        int fPAYMENT_TERMS_DAYS;
        public int PAYMENT_TERMS_DAYS
        {
            get { return fPAYMENT_TERMS_DAYS; }
            set { SetPropertyValue<int>("PAYMENT_TERMS_DAYS", ref fPAYMENT_TERMS_DAYS, value); }
        }
        int fPAYMENT_INTERVAL;
        public int PAYMENT_INTERVAL
        {
            get { return fPAYMENT_INTERVAL; }
            set { SetPropertyValue<int>("PAYMENT_INTERVAL", ref fPAYMENT_INTERVAL, value); }
        }
        char fTERM_TYPE;
        public char TERM_TYPE
        {
            get { return fTERM_TYPE; }
            set { SetPropertyValue<char>("TERM_TYPE", ref fTERM_TYPE, value); }
        }
        short fPAYMENTS_MADE;
        public short PAYMENTS_MADE
        {
            get { return fPAYMENTS_MADE; }
            set { SetPropertyValue<short>("PAYMENTS_MADE", ref fPAYMENTS_MADE, value); }
        }
        string fLAST_RECEIPTNO;
        [Size(6)]
        public string LAST_RECEIPTNO
        {
            get { return fLAST_RECEIPTNO; }
            set { SetPropertyValue<string>("LAST_RECEIPTNO", ref fLAST_RECEIPTNO, value); }
        }
        string fCV_NO;
        [Size(6)]
        public string CV_NO
        {
            get { return fCV_NO; }
            set { SetPropertyValue<string>("CV_NO", ref fCV_NO, value); }
        }
        string fCHKNO;
        [Size(12)]
        public string CHKNO
        {
            get { return fCHKNO; }
            set { SetPropertyValue<string>("CHKNO", ref fCHKNO, value); }
        }
        double fCHKAMT;
        public double CHKAMT
        {
            get { return fCHKAMT; }
            set { SetPropertyValue<double>("CHKAMT", ref fCHKAMT, value); }
        }
        DateTime fCHKDT;
        public DateTime CHKDT
        {
            get { return fCHKDT; }
            set { SetPropertyValue<DateTime>("CHKDT", ref fCHKDT, value); }
        }
        string fBANK;
        [Size(10)]
        public string BANK
        {
            get { return fBANK; }
            set { SetPropertyValue<string>("BANK", ref fBANK, value); }
        }
        DateTime fDATE_LASTPAID;
        public DateTime DATE_LASTPAID
        {
            get { return fDATE_LASTPAID; }
            set { SetPropertyValue<DateTime>("DATE_LASTPAID", ref fDATE_LASTPAID, value); }
        }
        DateTime fDATE_PRNPAID;
        public DateTime DATE_PRNPAID
        {
            get { return fDATE_PRNPAID; }
            set { SetPropertyValue<DateTime>("DATE_PRNPAID", ref fDATE_PRNPAID, value); }
        }
        DateTime fDATE_INTPAID;
        public DateTime DATE_INTPAID
        {
            get { return fDATE_INTPAID; }
            set { SetPropertyValue<DateTime>("DATE_INTPAID", ref fDATE_INTPAID, value); }
        }
        DateTime fDATE_DUE;
        public DateTime DATE_DUE
        {
            get { return fDATE_DUE; }
            set { SetPropertyValue<DateTime>("DATE_DUE", ref fDATE_DUE, value); }
        }
        DateTime fDATE_PAID;
        public DateTime DATE_PAID
        {
            get { return fDATE_PAID; }
            set { SetPropertyValue<DateTime>("DATE_PAID", ref fDATE_PAID, value); }
        }
        DateTime fDATE_ENCODED;
        public DateTime DATE_ENCODED
        {
            get { return fDATE_ENCODED; }
            set { SetPropertyValue<DateTime>("DATE_ENCODED", ref fDATE_ENCODED, value); }
        }
        DateTime fDATE_CLOSED;
        public DateTime DATE_CLOSED
        {
            get { return fDATE_CLOSED; }
            set { SetPropertyValue<DateTime>("DATE_CLOSED", ref fDATE_CLOSED, value); }
        }
        DateTime fBILL_START;
        public DateTime BILL_START
        {
            get { return fBILL_START; }
            set { SetPropertyValue<DateTime>("BILL_START", ref fBILL_START, value); }
        }
        DateTime fBILL_NEXT;
        public DateTime BILL_NEXT
        {
            get { return fBILL_NEXT; }
            set { SetPropertyValue<DateTime>("BILL_NEXT", ref fBILL_NEXT, value); }
        }
        DateTime fBILL_LAST;
        public DateTime BILL_LAST
        {
            get { return fBILL_LAST; }
            set { SetPropertyValue<DateTime>("BILL_LAST", ref fBILL_LAST, value); }
        }
        string fBATCHNO;
        [Size(3)]
        public string BATCHNO
        {
            get { return fBATCHNO; }
            set { SetPropertyValue<string>("BATCHNO", ref fBATCHNO, value); }
        }
        int fCOMAKER;
        public int COMAKER
        {
            get { return fCOMAKER; }
            set { SetPropertyValue<int>("COMAKER", ref fCOMAKER, value); }
        }
        char fPAID;
        public char PAID
        {
            get { return fPAID; }
            set { SetPropertyValue<char>("PAID", ref fPAID, value); }
        }
        char fCANCEL;
        public char CANCEL
        {
            get { return fCANCEL; }
            set { SetPropertyValue<char>("CANCEL", ref fCANCEL, value); }
        }
        char fCLOSED;
        public char CLOSED
        {
            get { return fCLOSED; }
            set { SetPropertyValue<char>("CLOSED", ref fCLOSED, value); }
        }
        string fUSER;
        [Size(8)]
        public string USER
        {
            get { return fUSER; }
            set { SetPropertyValue<string>("USER", ref fUSER, value); }
        }

        byte? fStatus;
        public byte? Status
        {
            get { return fStatus; }
            set { SetPropertyValue<byte?>("Status", ref fStatus, value); }
        }


        public LoanRegister(Session session) : base(session) { }
        public LoanRegister() : base(new Session()) { }
        public override void AfterConstruction() { base.AfterConstruction(); }
    }

    public partial class ContactInfo : XPCustomObject
    {
        private string _Phase;
        private string _FacebookId;
        private int _SubdivisionId;
        private string _LotNo;
        private int _PhaseNo;
        private string _BlockNo;
        int fContactInfoId;
        [Key(true)]
        public int ContactInfoId
        {
            get { return fContactInfoId; }
            set { SetPropertyValue<int>("ContactInfoId", ref fContactInfoId, value); }
        }

        string fAddress1;
        [Size(50)]
        public string Address1
        {
            get { return fAddress1; }
            set { SetPropertyValue<string>("Address1", ref fAddress1, value); }
        }
        string fAddress2;
        [Size(50)]
        public string Address2
        {
            get { return fAddress2; }
            set { SetPropertyValue<string>("Address2", ref fAddress2, value); }
        }
        string fHouseStreet;
        public string HouseStreet
        {
            get { return fHouseStreet; }
            set { SetPropertyValue<string>("HouseStreet", ref fHouseStreet, value); }
        }
        Nullable<int> fCityTownID;
        public Nullable<int> CityTownID
        {
            get { return fCityTownID; }
            set { SetPropertyValue<Nullable<int>>("CityTownID", ref fCityTownID, value); }
        }
        Nullable<int> fBarangayID;
        public Nullable<int> BarangayID
        {
            get { return fBarangayID; }
            set { SetPropertyValue<Nullable<int>>("BarangayID", ref fBarangayID, value); }
        }
        Nullable<int> fProvinceID;
        public Nullable<int> ProvinceID
        {
            get { return fProvinceID; }
            set { SetPropertyValue<Nullable<int>>("ProvinceID", ref fProvinceID, value); }
        }
        byte fRegionID;
        public byte RegionID
        {
            get { return fRegionID; }
            set { SetPropertyValue<byte>("RegionID", ref fRegionID, value); }
        }
        string fPostalCode;
        [Size(4)]
        public string PostalCode
        {
            get { return fPostalCode; }
            set { SetPropertyValue<string>("PostalCode", ref fPostalCode, value); }
        }
        string fCountryCode;
        [Size(3)]
        public string CountryCode
        {
            get { return fCountryCode; }
            set { SetPropertyValue<string>("CountryCode", ref fCountryCode, value); }
        }
        string fPhone;
        [Size(50)]
        public string Phone
        {
            get { return fPhone; }
            set { SetPropertyValue<string>("Phone", ref fPhone, value); }
        }
        string fPhoneGlb;
        [Size(50)]
        public string PhoneGlb
        {
            get { return fPhoneGlb; }
            set { SetPropertyValue<string>("PhoneGlb", ref fPhoneGlb, value); }
        }

        string fPhoneSun;
        [Size(50)]
        public string PhoneSun
        {
            get { return fPhoneSun; }
            set { SetPropertyValue<string>("PhoneSun", ref fPhoneSun, value); }
        }


        string fFax;
        [Size(50)]
        public string Fax
        {
            get { return fFax; }
            set { SetPropertyValue<string>("Fax", ref fFax, value); }
        }
        string fEmail;
        [Size(50)]
        public string Email
        {
            get { return fEmail; }
            set { SetPropertyValue<string>("Email", ref fEmail, value); }
        }
        string fEmailPassword;
        [Size(255)]
        public string EmailPassword
        {
            get { return fEmailPassword; }
            set { SetPropertyValue<string>("EmailPassword", ref fEmailPassword, value); }
        }

        public int SubdivisionId
        {
            get
            {
                return _SubdivisionId;
            }
            set
            {
                SetPropertyValue("SubdivisionName", ref _SubdivisionId, value);
            }
        }
        [Size(10)]
        public string LotNo
        {
            get
            {
                return _LotNo;
            }
            set
            {
                SetPropertyValue("LotNo", ref _LotNo, value);
            }
        }

        [Size(5)]
        public string Phase
        {
            get
            {
                return _Phase;
            }
            set
            {
                SetPropertyValue("Phase", ref _Phase, value);
            }
        }
        public int PhaseNo
        {
            get
            {
                return _PhaseNo;
            }
            set
            {
                SetPropertyValue("PhaseNo", ref _PhaseNo, value);
            }
        }
        [Size(2)]
        public string BlockNo
        {
            get
            {
                return _BlockNo;
            }
            set
            {
                SetPropertyValue("BlockNo", ref _BlockNo, value);
            }
        }


        public string FacebookId
        {
            get
            {
                return _FacebookId;
            }
            set
            {
                SetPropertyValue("facebookId", ref _FacebookId, value);
            }
        }
        int fEmployeeId;
        public int EmployeeId
        {
            get { return fEmployeeId; }
            set { SetPropertyValue<int>("EmployeeId", ref fEmployeeId, value); }
        }

        int? fMemberId;
        public int? MemberId
        {
            get { return fMemberId; }
            set { SetPropertyValue<int?>("MemberId", ref fMemberId, value); }
        }
        public ContactInfo(Session session) : base(session) { }
        public ContactInfo() : base(new Session()) { }
        public override void AfterConstruction() { base.AfterConstruction(); }
    }

    public partial class ClientCreditLimit : XPCustomObject
    {
        Client fClientId;
        [Key]
        public Client ClientId
        {
            get { return fClientId; }
            set { SetPropertyValue<Client>("ClientId", ref fClientId, value); }
        }
        decimal fCreditLimit;
        public decimal CreditLimit
        {
            get { return fCreditLimit; }
            set { SetPropertyValue<decimal>("CreditLimit", ref fCreditLimit, value); }
        }
        public ClientCreditLimit(Session session) : base(session) { }
        public ClientCreditLimit() : base(new Session()) { }
        public override void AfterConstruction() { base.AfterConstruction(); }
    }

    public partial class CheckPrintSetting : XPCustomObject
    {
        string fBankName;
        [Size(50)]
        public string BankName
        {
            get { return fBankName; }
            set { SetPropertyValue<string>("BankName", ref fBankName, value); }
        }
        Bank fBankId;
        [Key(true)]
        public Bank BankId
        {
            get { return fBankId; }
            set { SetPropertyValue<Bank>("BankId", ref fBankId, value); }
        }
        int fCheckDate_Top;
        public int CheckDate_Top
        {
            get { return fCheckDate_Top; }
            set { SetPropertyValue<int>("CheckDate_Top", ref fCheckDate_Top, value); }
        }
        int fCheckDate_Left;
        public int CheckDate_Left
        {
            get { return fCheckDate_Left; }
            set { SetPropertyValue<int>("CheckDate_Left", ref fCheckDate_Left, value); }
        }
        int fCheckAmount_Top;
        public int CheckAmount_Top
        {
            get { return fCheckAmount_Top; }
            set { SetPropertyValue<int>("CheckAmount_Top", ref fCheckAmount_Top, value); }
        }
        int fCheckAmount_Left;
        public int CheckAmount_Left
        {
            get { return fCheckAmount_Left; }
            set { SetPropertyValue<int>("CheckAmount_Left", ref fCheckAmount_Left, value); }
        }
        int fPayee_Top;
        public int Payee_Top
        {
            get { return fPayee_Top; }
            set { SetPropertyValue<int>("Payee_Top", ref fPayee_Top, value); }
        }
        int fPayee_Left;
        public int Payee_Left
        {
            get { return fPayee_Left; }
            set { SetPropertyValue<int>("Payee_Left", ref fPayee_Left, value); }
        }
        int fInWords_Top;
        public int InWords_Top
        {
            get { return fInWords_Top; }
            set { SetPropertyValue<int>("InWords_Top", ref fInWords_Top, value); }
        }
        int fInWords_Left;
        public int InWords_Left
        {
            get { return fInWords_Left; }
            set { SetPropertyValue<int>("InWords_Left", ref fInWords_Left, value); }
        }
        int fVoucherNumber_Top;
        public int VoucherNumber_Top
        {
            get { return fVoucherNumber_Top; }
            set { SetPropertyValue<int>("VoucherNumber_Top", ref fVoucherNumber_Top, value); }
        }
        int fVoucherNumber_Left;
        public int VoucherNumber_Left
        {
            get { return fVoucherNumber_Left; }
            set { SetPropertyValue<int>("VoucherNumber_Left", ref fVoucherNumber_Left, value); }
        }
        public CheckPrintSetting(Session session) : base(session) { }
        public CheckPrintSetting() : base(new Session()) { }
        public override void AfterConstruction() { base.AfterConstruction(); }
    }

    public partial class PriceQuotation : XPCustomObject
    {
        int fPriceQuotationId;
        [Key(true)]
        public int PriceQuotationId
        {
            get { return fPriceQuotationId; }
            set { SetPropertyValue<int>("PriceQuotationId", ref fPriceQuotationId, value); }
        }
        int fPurchaseRequestId;
        public int PurchaseRequestId
        {
            get { return fPurchaseRequestId; }
            set { SetPropertyValue<int>("PurchaseRequestId", ref fPurchaseRequestId, value); }
        }
        int fDocumentId;
        public int DocumentId
        {
            get { return fDocumentId; }
            set { SetPropertyValue<int>("DocumentId", ref fDocumentId, value); }
        }
        int fProviderId;
        public int ProviderId
        {
            get { return fProviderId; }
            set { SetPropertyValue<int>("ProviderId", ref fProviderId, value); }
        }
        DateTime fTransactionDate;
        public DateTime TransactionDate
        {
            get { return fTransactionDate; }
            set { SetPropertyValue<DateTime>("TransactionDate", ref fTransactionDate, value); }
        }
        int fTransactionId;
        public int TransactionId
        {
            get { return fTransactionId; }
            set { SetPropertyValue<int>("TransactionId", ref fTransactionId, value); }
        }
        DateTime fPriceValidityDate;
        public DateTime PriceValidityDate
        {
            get { return fPriceValidityDate; }
            set { SetPropertyValue<DateTime>("PriceValidityDate", ref fPriceValidityDate, value); }
        }
        short fPaymentTerm;
        public short PaymentTerm
        {
            get { return fPaymentTerm; }
            set { SetPropertyValue<short>("PaymentTerm", ref fPaymentTerm, value); }
        }
        bool fIsCancelled;
        public bool IsCancelled
        {
            get { return fIsCancelled; }
            set { SetPropertyValue<bool>("IsCancelled", ref fIsCancelled, value); }
        }
        public PriceQuotation(Session session) : base(session) { }
        public PriceQuotation() : base(new Session()) { }
        public override void AfterConstruction() { base.AfterConstruction(); }
    }

    public partial class StockReturnType : XPCustomObject
    {
        string fReturnType;
        [Key]
        [Size(2)]
        public string ReturnType
        {
            get { return fReturnType; }
            set { SetPropertyValue<string>("ReturnType", ref fReturnType, value); }
        }
        string fReturnDescription;
        [Size(50)]
        public string ReturnDescription
        {
            get { return fReturnDescription; }
            set { SetPropertyValue<string>("ReturnDescription", ref fReturnDescription, value); }
        }
        public StockReturnType(Session session) : base(session) { }
        public StockReturnType() : base(new Session()) { }
        public override void AfterConstruction() { base.AfterConstruction(); }
    }

    public partial class CashReceiptDetail : XPCustomObject
    {
        int fCashReceiptDetailId;
        [Key(true)]
        public int CashReceiptDetailId
        {
            get { return fCashReceiptDetailId; }
            set { SetPropertyValue<int>("CashReceiptDetailId", ref fCashReceiptDetailId, value); }
        }
        int fCashReceiptId;
        public int CashReceiptId
        {
            get { return fCashReceiptId; }
            set { SetPropertyValue<int>("CashReceiptId", ref fCashReceiptId, value); }
        }
        decimal fAmount;
        public decimal Amount
        {
            get { return fAmount; }
            set { SetPropertyValue<decimal>("Amount", ref fAmount, value); }
        }

        decimal? fPreviousAmount;
        public decimal? PreviousAmount
        {
            get { return fPreviousAmount; }
            set { SetPropertyValue<decimal?>("PreviousAmount", ref fPreviousAmount, value); }
        }

        int? fAccountId;
        public int? AccountId
        {
            get { return fAccountId; }
            set { SetPropertyValue<int?>("AccountId", ref fAccountId, value); }
        }

        int? fAccountsReceivableId;
        public int? AccountsReceivableId
        {
            get { return fAccountsReceivableId; }
            set { SetPropertyValue<int?>("AccountsReceivableId", ref fAccountsReceivableId, value); }
        }
        int? fAccountsReceivableNonTradeId;
        public int? AccountsReceivableNonTradeId
        {
            get { return fAccountsReceivableNonTradeId; }
            set { SetPropertyValue<int?>("AccountsReceivableNontradeId", ref fAccountsReceivableNonTradeId, value); }
        }
        int? fCustomerId;
        public int? CustomerId
        {
            get { return fCustomerId; }
            set { SetPropertyValue<int?>("CustomerId", ref fCustomerId, value); }
        }
        int? fContactId;
        public int? ContactId
        {
            get { return fContactId; }
            set { SetPropertyValue<int?>("ContactId", ref fContactId, value); }
        }
        int? fPersonnelId;
        public int? PersonnelId
        {
            get { return fPersonnelId; }
            set { SetPropertyValue<int?>("PersonnelId", ref fPersonnelId, value); }
        }
        int? fClientId;
        public int? ClientId
        {
            get { return fClientId; }
            set { SetPropertyValue<int?>("ClientId", ref fClientId, value); }
        }
        int? fMemberId;
        public int? MemberId
        {
            get { return fMemberId; }
            set { SetPropertyValue<int?>("MemberId", ref fMemberId, value); }
        }
        int? fProviderId;
        public int? ProviderId
        {
            get { return fProviderId; }
            set { SetPropertyValue<int?>("ProviderId", ref fProviderId, value); }
        }

        int? fBranchId;
        public int? BranchId
        {
            get { return fBranchId; }
            set { SetPropertyValue<int?>("BranchId", ref fBranchId, value); }
        }

        int? fAccountsPayableConfigId;
        public int? AccountsPayableConfigId
        {
            get { return fAccountsPayableConfigId; }
            set { SetPropertyValue<int?>("AccountsPayableConfigId", ref fAccountsPayableConfigId, value); }
        }
        int? fAccountsReceivableConfigId;
        public int? AccountsReceivableConfigId
        {
            get { return fAccountsReceivableConfigId; }
            set { SetPropertyValue<int?>("AccountsReceivableConfigId", ref fAccountsReceivableConfigId, value); }
        }
        int? fVoucherDetailId;
        public int? VoucherDetailId
        {
            get { return fVoucherDetailId; }
            set { SetPropertyValue<int?>("VoucherDetailIId", ref fVoucherDetailId, value); }
        }

        int? fSubsidiaryAccountId;

        public int? SubsidiaryAccountId
        {
            get { return fSubsidiaryAccountId; }
            set { SetPropertyValue<int?>("SubsidiaryAccountIId", ref fSubsidiaryAccountId, value); }
        }

        int? fCostCenterId;
        public int? CostCenterId
        {
            get { return fCostCenterId; }
            set { SetPropertyValue<int?>("CostCenterId", ref fCostCenterId, value); }
        }

        public CashReceiptDetail(Session session) : base(session) { }
        public CashReceiptDetail() : base(new Session()) { }
        public override void AfterConstruction() { base.AfterConstruction(); }
    }

    public partial class StockQuotation : XPCustomObject
    {
        int fStockQuotationId;
        [Key(true)]
        public int StockQuotationId
        {
            get { return fStockQuotationId; }
            set { SetPropertyValue<int>("StockQuotationId", ref fStockQuotationId, value); }
        }
        int fPriceQuotationId;
        public int PriceQuotationId
        {
            get { return fPriceQuotationId; }
            set { SetPropertyValue<int>("PriceQuotationId", ref fPriceQuotationId, value); }
        }
        int fPurchaseRequestDetailId;
        public int PurchaseRequestDetailId
        {
            get { return fPurchaseRequestDetailId; }
            set { SetPropertyValue<int>("PurchaseRequestDetailId", ref fPurchaseRequestDetailId, value); }
        }
        int fStockGenericDescriptionId;
        public int StockGenericDescriptionId
        {
            get { return fStockGenericDescriptionId; }
            set { SetPropertyValue<int>("StockGenericDescriptionId", ref fStockGenericDescriptionId, value); }
        }
        int fStockId;
        public int StockId
        {
            get { return fStockId; }
            set { SetPropertyValue<int>("StockId", ref fStockId, value); }
        }

        string fUnitOfMeasure;
        [Size(10)]
        public string UnitOfMeasure
        {
            get { return fUnitOfMeasure; }
            set { SetPropertyValue<string>("UnitOfMeasure", ref fUnitOfMeasure, value); }
        }

        int fPackageId;
        int fStockBrandId;
        public int StockBrandId
        {
            get { return fStockBrandId; }
            set { SetPropertyValue<int>("StockBrandId", ref fStockBrandId, value); }
        }
        public int PackageId
        {
            get { return fPackageId; }
            set { SetPropertyValue<int>("PackageId", ref fPackageId, value); }
        }
        int fPackedQty;
        public int PackedQty
        {
            get { return fPackedQty; }
            set { SetPropertyValue<int>("PackedQty", ref fPackedQty, value); }
        }
        decimal fPackedUnitCost;
        public decimal PackedUnitCost
        {
            get { return fPackedUnitCost; }
            set { SetPropertyValue<decimal>("PackedUnitCost", ref fPackedUnitCost, value); }
        }
        decimal fPackedTotalCost;
        public decimal PackedTotalCost
        {
            get { return fPackedTotalCost; }
            set { SetPropertyValue<decimal>("PackedTotalCost", ref fPackedTotalCost, value); }
        }
        decimal fUnitCost;
        public decimal UnitCost
        {
            get { return fUnitCost; }
            set { SetPropertyValue<decimal>("UnitCost", ref fUnitCost, value); }
        }
        bool fIsStockAvailable;
        public bool IsStockAvailable
        {
            get { return fIsStockAvailable; }
            set { SetPropertyValue<bool>("IsStockAvailable", ref fIsStockAvailable, value); }
        }


        decimal? fPackedTotalCostTaxIncluded;
        public decimal? PackedTotalCostTaxIncluded
        {
            get { return fPackedTotalCostTaxIncluded; }
            set { SetPropertyValue<decimal?>("PackedTotalCostTaxIncluded", ref fPackedTotalCostTaxIncluded, value); }
        }
        decimal? fUnitCostTaxIncluded;
        public decimal? UnitCostTaxIncluded
        {
            get { return fUnitCostTaxIncluded; }
            set { SetPropertyValue<decimal?>("UnitCostTaxIncluded", ref fUnitCostTaxIncluded, value); }
        }
        decimal? fPackedTotalTax;
        public decimal? PackedTotalTax
        {
            get { return fPackedTotalTax; }
            set { SetPropertyValue<decimal?>("PackedTotalTax", ref fPackedTotalTax, value); }
        }
        decimal? fUnitCostTax;
        public decimal? UnitCostTax
        {
            get { return fUnitCostTax; }
            set { SetPropertyValue<decimal?>("UnitCostTax", ref fUnitCostTax, value); }
        }

        public StockQuotation(Session session) : base(session) { }
        public StockQuotation() : base(new Session()) { }
        public override void AfterConstruction() { base.AfterConstruction(); }
    }

    //public partial class EmploymentLog : XPCustomObject
    //{
    //    int fEmploymentLogId;
    //    [Key(true)]
    //    public int EmploymentLogId
    //    {
    //        get { return fEmploymentLogId; }
    //        set { SetPropertyValue<int>("EmploymentLogId", ref fEmploymentLogId, value); }
    //    }
    //    int fEmployeeId;
    //    public int EmployeeId
    //    {
    //        get { return fEmployeeId; }
    //        set { SetPropertyValue<int>("EmployeeId", ref fEmployeeId, value); }
    //    }
    //    DateTime fStartDate;
    //    public DateTime StartDate
    //    {
    //        get { return fStartDate; }
    //        set { SetPropertyValue<DateTime>("StartDate", ref fStartDate, value); }
    //    }
    //    DateTime fEndDate;
    //    public DateTime EndDate
    //    {
    //        get { return fEndDate; }
    //        set { SetPropertyValue<DateTime>("EndDate", ref fEndDate, value); }
    //    }
    //    decimal fSalary;
    //    public decimal Salary
    //    {
    //        get { return fSalary; }
    //        set { SetPropertyValue<decimal>("Salary", ref fSalary, value); }
    //    }
    //    string fPayType;
    //    [Size(50)]
    //    public string PayType
    //    {
    //        get { return fPayType; }
    //        set { SetPropertyValue<string>("PayType", ref fPayType, value); }
    //    }
    //    PersonnelAction fPersonnelActionId;
    //    public PersonnelAction PersonnelActionId
    //    {
    //        get { return fPersonnelActionId; }
    //        set { SetPropertyValue<PersonnelAction>("PersonnelActionId", ref fPersonnelActionId, value); }
    //    }
    //    Employment fEmploymentStatus;
    //    [Size(10)]
    //    public Employment EmploymentStatus
    //    {
    //        get { return fEmploymentStatus; }
    //        set { SetPropertyValue<Employment>("EmploymentStatus", ref fEmploymentStatus, value); }
    //    }
    //    int fDocumentId;
    //    public int DocumentId
    //    {
    //        get { return fDocumentId; }
    //        set { SetPropertyValue<int>("DocumentId", ref fDocumentId, value); }
    //    }
    //    string fDocNo;
    //    [Size(10)]
    //    public string DocNo
    //    {
    //        get { return fDocNo; }
    //        set { SetPropertyValue<string>("DocNo", ref fDocNo, value); }
    //    }
    //    public EmploymentLog(Session session) : base(session) { }
    //    public EmploymentLog() : base(new Session()) { }
    //    public override void AfterConstruction() { base.AfterConstruction(); }
    //}

    public partial class CustomerCreditLimit : XPCustomObject
    {
        Customer fCustomerId;
        [Key]
        public Customer CustomerId
        {
            get { return fCustomerId; }
            set { SetPropertyValue<Customer>("CustomerId", ref fCustomerId, value); }
        }
        decimal fCreditLimit;
        public decimal CreditLimit
        {
            get { return fCreditLimit; }
            set { SetPropertyValue<decimal>("CreditLimit", ref fCreditLimit, value); }
        }
        public CustomerCreditLimit(Session session) : base(session) { }
        public CustomerCreditLimit() : base(new Session()) { }
        public override void AfterConstruction() { base.AfterConstruction(); }
    }

    public partial class StockReceiptDetail : XPCustomObject
    {
        int fStockReceiptDetailId;
        [Key(true)]
        public int StockReceiptDetailId
        {
            get { return fStockReceiptDetailId; }
            set { SetPropertyValue<int>("StockReceiptDetailId", ref fStockReceiptDetailId, value); }
        }
        Nullable<int> fStockReceiptId;
        public Nullable<int> StockReceiptId
        {
            get { return fStockReceiptId; }
            set { SetPropertyValue<Nullable<int>>("StockReceiptId", ref fStockReceiptId, value); }
        }
        Nullable<int> fPurchaseOrderStockId;
        public Nullable<int> PurchaseOrderStockId
        {
            get { return fPurchaseOrderStockId; }
            set { SetPropertyValue<Nullable<int>>("PurchaseOrderStockId", ref fPurchaseOrderStockId, value); }
        }
        Nullable<int> fPackageId;
        public Nullable<int> PackageId
        {
            get { return fPackageId; }
            set { SetPropertyValue<Nullable<int>>("PackageId", ref fPackageId, value); }
        }
        Nullable<int> fStockId;
        public Nullable<int> StockId
        {
            get { return fStockId; }
            set { SetPropertyValue<Nullable<int>>("StockId", ref fStockId, value); }
        }

        int? fStockMovementId;
        public int? StockMovementId
        {
            get { return fStockMovementId; }
            set { SetPropertyValue<int?>("StockMovementId", ref fStockMovementId, value); }
        }

        DateTime fReceiptDate;
        public DateTime ReceiptDate
        {
            get { return fReceiptDate; }
            set { SetPropertyValue<DateTime>("ReceiptDate", ref fReceiptDate, value); }
        }
        decimal fQuantityIn;
        public decimal QuantityIn
        {
            get { return fQuantityIn; }
            set { SetPropertyValue<decimal>("QuantityIn", ref fQuantityIn, value); }
        }
        string fUnitOfMeasure;
        [Size(10)]
        public string UnitOfMeasure
        {
            get { return fUnitOfMeasure; }
            set { SetPropertyValue<string>("UnitOfMeasure", ref fUnitOfMeasure, value); }
        }
        decimal fUnitCost;
        public decimal UnitCost
        {
            get { return fUnitCost; }
            set { SetPropertyValue<decimal>("UnitCost", ref fUnitCost, value); }
        }
        decimal? fUnitCostTaxExcluded;
        public decimal? UnitCostTaxExcluded
        {
            get { return fUnitCostTaxExcluded; }
            set { SetPropertyValue<decimal?>("UnitCostTaxExcluded", ref fUnitCostTaxExcluded, value); }
        }
        decimal? fUnitCostTax;
        public decimal? UnitCostTax
        {
            get { return fUnitCostTax; }
            set { SetPropertyValue<decimal?>("UnitCostTax", ref fUnitCostTax, value); }
        }

        decimal? fUnitCostTaxIncluded;
        public decimal? UnitCostTaxIncluded
        {
            get { return fUnitCostTaxIncluded; }
            set { SetPropertyValue<decimal?>("UnitCostTaxIncluded", ref fUnitCostTaxIncluded, value); }
        }
        decimal? fPackedUnitCostTaxIncluded;
        public decimal? PackedUnitCostTaxIncluded
        {
            get { return fPackedUnitCostTaxIncluded; }
            set { SetPropertyValue<decimal?>("PackedUnitCostTaxIncluded", ref fPackedUnitCostTaxIncluded, value);
            }
        }

        decimal? fPackedUnitCostTaxExcluded;
        public decimal? PackedUnitCostTaxExcluded
        {
            get { return fPackedUnitCostTaxExcluded; }
            set { SetPropertyValue<decimal?>("PackedUnitCostTaxExcluded", ref fPackedUnitCostTaxExcluded, value); }
        }

        decimal fTotalCost;
        public decimal TotalCost
        {
            get { return fTotalCost; }
            set { SetPropertyValue<decimal>("TotalCost", ref fTotalCost, value); }
        }

        decimal? fTotalCostTaxExcluded;
        public decimal? TotalCostTaxExcluded
        {
            get { return fTotalCostTaxExcluded; }
            set { SetPropertyValue<decimal?>("TotalCostTaxExcluded", ref fTotalCostTaxExcluded, value); }
        }
        decimal? fPackedTotalCostTaxExcluded;
        public decimal? PackedTotalCostTaxExcluded
        {
            get { return fPackedTotalCostTaxExcluded; }
            set { SetPropertyValue<decimal?>("PackedTotalCostTaxExcluded", ref fPackedTotalCostTaxExcluded, value); }
        }
        decimal? fVATAmount;
        public decimal? VATAmount
        {
            get { return fVATAmount; }
            set { SetPropertyValue<decimal?>("VATAmount", ref fVATAmount, value); }
        }

        decimal? fTotalCostTaxIncluded;
        public decimal? TotalCostTaxIncluded
        {
            get { return fTotalCostTaxIncluded; }
            set { SetPropertyValue<decimal?>("TotalCostTaxIncluded", ref fTotalCostTaxIncluded, value); }
        }
        decimal? fPackedTotalCostTaxIncluded;
        public decimal? PackedTotalCostTaxIncluded
        {
            get { return fPackedTotalCostTaxIncluded; }
            set { SetPropertyValue<decimal?>("PackedTotalCostTaxIncluded", ref fPackedTotalCostTaxIncluded, value); }
        }

        int? fInventoryId;
        public int? InventoryId
        {
            get { return fInventoryId; }
            set { SetPropertyValue<int?>("InventoryId", ref fInventoryId, value); }
        }

        bool fIsCancelled;
        public bool IsCancelled
        {
            get { return fIsCancelled; }
            set { SetPropertyValue<bool>("IsCancelled", ref fIsCancelled, value); }
        }

        string fSerialNumbers;
        [Size(SizeAttribute.Unlimited)]
        public string SerialNumbers
        {
            get { return fSerialNumbers; }
            set { SetPropertyValue<string>("SerialNumbers", ref fSerialNumbers, value); }
        }

        decimal fFreightCharge;
        //[ColumnDefaultValue(0)]
        public decimal FreightCharge
        {
            get { return fFreightCharge; }
            set { SetPropertyValue<decimal>("FreightCharge", ref fFreightCharge, value); }
        }

        decimal fFreightOutCharge;
        //[ColumnDefaultValue(0)]
        public decimal FreightOutCharge
        {
            get { return fFreightOutCharge; }
            set { SetPropertyValue<decimal>("FreightOutCharge", ref fFreightOutCharge, value); }
        }

        decimal fDiscount;
        //[ColumnDefaultValue(0)]
        public decimal Discount
        {
            get { return fDiscount; }
            set { SetPropertyValue<decimal>("Discount", ref fDiscount, value); }
        }

        string fDeliveryPlace;
        public string DeliveryPlace
        {
            get { return fDeliveryPlace; }
            set { SetPropertyValue<string>("DeliveryPlace", ref fDeliveryPlace, value); }
        }

        string fRemarks;
        public string Remarks
        {
            get { return fRemarks; }
            set { SetPropertyValue<string>("Remarks", ref fRemarks, value); }
        }

        Nullable<int> fFormulationId;
        public Nullable<int> FormulationId
        {
            get { return fFormulationId; }
            set { SetPropertyValue<Nullable<int>>("FormulationId", ref fFormulationId, value); }
        }

        bool fIsUnitCostTaxIncluded;
        public bool IsUnitCostTaxIncluded
        {
            get { return fIsUnitCostTaxIncluded; }
            set { SetPropertyValue<bool>("IsUnitCostTaxIncluded", ref fIsUnitCostTaxIncluded, value); }
        }

        int? fDeliveryDetailId;
        public int? DeliveryDetailId
        {
            get { return fDeliveryDetailId; }
            set { SetPropertyValue<int?>("DeliveryDetailId", ref fDeliveryDetailId, value); }
        }

        int? fPrepaymentVoucherId;
        public int? PrepaymentVoucherId
        {
            get { return fPrepaymentVoucherId; }
            set { SetPropertyValue<int?>("PrepaymentVoucherId", ref fPrepaymentVoucherId, value); }
        }

        int? fLiquidationVoucherId;
        public int? LiquidationVoucherId
        {
            get { return fLiquidationVoucherId; }
            set { SetPropertyValue<int?>("LiquidationVoucherId", ref fLiquidationVoucherId, value); }
        }

        int? fAP_VoucherId;
        public int? AP_VoucherId
        {
            get { return fAP_VoucherId; }
            set { SetPropertyValue<int?>("AP_VoucherId", ref fAP_VoucherId, value); }
        }

        DateTime fExpiryDate;
        public DateTime ExpiryDate
        {
            get { return fExpiryDate; }
            set { SetPropertyValue<DateTime>("ExpiryDate", ref fExpiryDate, value); }
        }

        int? fPRBranchId;
        public int? PurchaseRequestBranchId
        {
            get { return fPRBranchId; }
            set { SetPropertyValue<int?>("PurchaseRequestBranchId", ref fPRBranchId, value); }
        }

        int? fPurchaseRequestDetailId;
        public int? PurchaseRequestDetailId
        {
            get { return fPurchaseRequestDetailId; }
            set { SetPropertyValue<int?>("PurchaseRequestDetailId", ref fPurchaseRequestDetailId, value); }
        }

        int? fCostCenterId;
        public int? CostCenterId
        {
            get { return fCostCenterId; }
            set { SetPropertyValue<int?>("CostCenterId", ref fCostCenterId, value); }
        }


        string fPrepaymentDocumentIds;

        public string PrepaymentDocumentIds
        {
            get { return fPrepaymentDocumentIds; }
            set { SetPropertyValue<string>("PrepaymentDocumentIds", ref fPrepaymentDocumentIds, value); }
        }


        string fLiquidationDocumentIds;

        public string LiquidationDocumentIds
        {
            get { return fLiquidationDocumentIds; }
            set { SetPropertyValue<string>("LiquidationDocumentIds", ref fLiquidationDocumentIds, value); }
        }

        string fAPDocumentIds;

        public string APDocumentIds
        {
            get { return fAPDocumentIds; }
            set { SetPropertyValue<string>("APDocumentIds", ref fAPDocumentIds, value); }
        }



        public StockReceiptDetail(Session session) : base(session) { }
        public StockReceiptDetail() : base(new Session()) { }
        public override void AfterConstruction() { base.AfterConstruction(); }
    }

    public partial class SalesHeader : XPCustomObject
    {
        int transactionId;
        int fSalesHeaderId;
        [Key(true)]
        public int SalesHeaderId
        {
            get { return fSalesHeaderId; }
            set { SetPropertyValue<int>("SalesHeaderId", ref fSalesHeaderId, value); }
        }
        int fDocumentId;
        public int DocumentId
        {
            get { return fDocumentId; }
            set { SetPropertyValue<int>("DocumentId", ref fDocumentId, value); }
        }
        Nullable<int> fSalesOrderId;
        public Nullable<int> SalesOrderId
        {
            get { return fSalesOrderId; }
            set { SetPropertyValue<Nullable<int>>("SalesOrderId", ref fSalesOrderId, value); }
        }

        Nullable<int> fDeliveryId;
        public Nullable<int> DeliveryId
        {
            get { return fDeliveryId; }
            set { SetPropertyValue<Nullable<int>>("DeliveryId", ref fDeliveryId, value); }
        }

        int fVoucherId;
        public int VoucherId
        {
            get { return fVoucherId; }
            set { SetPropertyValue<int>("VoucherId", ref fVoucherId, value); }
        }

        string fAdj_DocumentIds;
        public string Adj_DocumentIds
        {
            get { return fAdj_DocumentIds; }
            set { SetPropertyValue<string>("Adj_DocumentIds", ref fAdj_DocumentIds, value); }
        }

        string fDR_DocumentIds;
        public string DR_DocumentIds
        {
            get { return fDR_DocumentIds; }
            set { SetPropertyValue<string>("DR_DocumentIds", ref fDR_DocumentIds, value); }
        }

        int? fSourceBranchId;
        public int? SourceBranchId
        {
            get { return fSourceBranchId; }
            set { SetPropertyValue<int?>("SourceBranchId", ref fSourceBranchId, value); }
        }
        string fNameOfBuyer;
        [Size(75)]
        public string NameOfBuyer
        {
            get { return fNameOfBuyer; }
            set { SetPropertyValue<string>("NameOfBuyer", ref fNameOfBuyer, value); }

        }
        Nullable<int> fBuyerContactInfoId;
        public Nullable<int> BuyerContactInfoId
        {
            get { return fBuyerContactInfoId; }
            set { SetPropertyValue<Nullable<int>>("BuyerContactInfoId", ref fBuyerContactInfoId, value); }
        }

        string fReferenceDoc;
        [Size(25)]
        public string ReferenceDoc
        {
            get { return fReferenceDoc; }
            set { SetPropertyValue<string>("ReferenceDoc", ref fReferenceDoc, value); }
        }

        DateTime fDocReceiptDate;
        public DateTime DocReceiptDate
        {
            get { return fDocReceiptDate; }
            set { SetPropertyValue<DateTime>("DocReceiptDate", ref fDocReceiptDate, value); }
        }

        int? fPaymentTerms;
        public int? PaymentTerms
        {
            get { return fPaymentTerms; }
            set { SetPropertyValue<int?>("PaymentTerms", ref fPaymentTerms, value); }
        }

        Nullable<int> fCustomerId;
        public Nullable<int> CustomerId
        {
            get { return fCustomerId; }
            set { SetPropertyValue<Nullable<int>>("CustomerId", ref fCustomerId, value); }
        }
        int? fContactId;
        public int? ContactId
        {
            get { return fContactId; }
            set { SetPropertyValue<int?>("ContactId", ref fContactId, value); }
        }
        int? fPersonnelId;
        public int? PersonnelId
        {
            get { return fPersonnelId; }
            set { SetPropertyValue<int?>("PersonnelId", ref fPersonnelId, value); }
        }

        int? fClientId;
        public int? ClientId
        {
            get { return fClientId; }
            set { SetPropertyValue<int?>("ClientId", ref fClientId, value); }
        }

        int? fBranchId;
        public int? BranchId
        {
            get { return fBranchId; }
            set { SetPropertyValue<int?>("BranchId", ref fBranchId, value); }
        } int? fSubsidiaryAccountId;
        public int? SubsidiaryAccountId
        {
            get { return fSubsidiaryAccountId; }
            set { SetPropertyValue<int?>("SubsidiaryAccountId", ref fSubsidiaryAccountId, value); }
        }

        DateTime fTransactionDate;
        public DateTime TransactionDate
        {
            get { return fTransactionDate; }
            set { SetPropertyValue<DateTime>("TransactionDate", ref fTransactionDate, value); }
        }
        char fSalesType;
        public char SalesType
        {
            get { return fSalesType; }
            set { SetPropertyValue<char>("SalesType", ref fSalesType, value); }
        }
        decimal fGrossAmount;
        public decimal GrossAmount
        {
            get { return fGrossAmount; }
            set { SetPropertyValue<decimal>("GrossAmount", ref fGrossAmount, value); }
        }
        decimal fTotalSalesTax;
        public decimal TotalSalesTax
        {
            get { return fTotalSalesTax; }
            set { SetPropertyValue<decimal>("TotalSalesTax", ref fTotalSalesTax, value); }
        }

        decimal fNetOfVAT;
        public decimal NetOfVAT
        {
            get { return fNetOfVAT; }
            set { SetPropertyValue<decimal>("NetOfVAT", ref fNetOfVAT, value); }
        }

        decimal fTotalDiscount;
        public decimal TotalDiscount
        {
            get { return fTotalDiscount; }
            set { SetPropertyValue<decimal>("TotalDiscount", ref fTotalDiscount, value); }
        }

        decimal? fVATBeforeDiscount;
        public decimal? VATBeforeDiscount
        {
            get { return fVATBeforeDiscount; }
            set { SetPropertyValue<decimal?>("VATBeforeDiscount", ref fVATBeforeDiscount, value); }
        }


        decimal? fVATAfterDiscount;
        public decimal? VATAfterDiscount
        {
            get { return fVATAfterDiscount; }
            set { SetPropertyValue<decimal?>("VATAfterDiscount", ref fVATAfterDiscount, value); }
        }

        decimal fTotalWithHoldingTax;
        public decimal TotalWithHoldingTax
        {
            get { return fTotalWithHoldingTax; }
            set { SetPropertyValue<decimal>("TotalWithHoldingTax", ref fTotalWithHoldingTax, value); }
        }

        decimal fNetAmount;
        public decimal NetAmount
        {
            get { return fNetAmount; }
            set { SetPropertyValue<decimal>("NetAmount", ref fNetAmount, value); }
        }


        bool fSaleIsCash;
        public bool SaleIsCash
        {
            get { return fSaleIsCash; }
            set { SetPropertyValue<bool>("SaleIsCash", ref fSaleIsCash, value); }
        }
        int fSaleTransactedBy;
        public int SaleTransactedBy
        {
            get { return fSaleTransactedBy; }
            set { SetPropertyValue<int>("SaleTransactedBy", ref fSaleTransactedBy, value); }
        }
        bool fIsDiscountByItem;
        public bool IsDiscountByItem
        {
            get { return fIsDiscountByItem; }
            set { SetPropertyValue<bool>("IsDiscountByItem", ref fIsDiscountByItem, value); }
        }
        bool fIsCancelled;
        public bool IsCancelled
        {
            get { return fIsCancelled; }
            set { SetPropertyValue<bool>("IsCancelled", ref fIsCancelled, value); }
        }

        public int TransactionId
        {
            get => transactionId;
            set => SetPropertyValue(nameof(TransactionId), ref transactionId, value);
        }

        int? fMemberId;
        public int? MemberId
        {
            get { return fMemberId; }
            set { SetPropertyValue<int?>("MemberId", ref fMemberId, value); }
        }
        int? fProviderId;
        public int? ProviderId
        {
            get { return fProviderId; }
            set { SetPropertyValue<int?>("ProviderId", ref fProviderId, value); }
        }
        int? fHostBranchId;
        public int? HostBranchId
        {
            get { return fHostBranchId; }
            set { SetPropertyValue<int?>("HostBranchId", ref fHostBranchId, value); }
        }
        decimal? fVATableSales;
        public decimal? VATableSales
        {
            get { return fVATableSales; }
            set { SetPropertyValue<decimal?>("VATableSales", ref fVATableSales, value); }
        }
        decimal? fVATExemptSales;
        public decimal? VATExemptSales
        {
            get { return fVATExemptSales; }
            set { SetPropertyValue<decimal?>("VATExemptSales", ref fVATExemptSales, value); }
        }
        decimal? fZeroRatedSales;
        public decimal? ZeroRatedSales
        {
            get { return fZeroRatedSales; }
            set { SetPropertyValue<decimal?>("ZeroRatedSales", ref fZeroRatedSales, value); }
        }

        bool fIsUploaded;
        public bool IsUploaded
        {
            get { return fIsUploaded; }
            set { SetPropertyValue<bool>("IsUploaded", ref fIsUploaded, value); }
        }


        byte? fStatus;
        public byte? Status
        {
            get { return fStatus; }
            set { SetPropertyValue<byte?>("Status", ref fStatus, value); }
        }

        Nullable<int> fJobOrderId;
        public Nullable<int> JobOrderId
        {
            get { return fJobOrderId; }
            set { SetPropertyValue<Nullable<int>>("JobOrderId", ref fJobOrderId, value); }
        }

        string fRemarks;
        [Size(254)]
        public string Remarks
        {
            get { return fRemarks; }
            set { SetPropertyValue<string>("Remarks", ref fRemarks, value); }
        }

        //int? fSellerId;
        //public int? SellerId
        //{
        //    get { return fSellerId; }
        //    set { SetPropertyValue<int?>("SellerId", ref fSellerId, value); }
        //}


        int? fCostCenterId;
        public int? CostCenterId
        {
            get { return fCostCenterId; }
            set { SetPropertyValue<int?>("CostCenterId", ref fCostCenterId, value); }
        }

        int? fDepartmentId;
        public int? DepartmentId
        {
            get { return fDepartmentId; }
            set { SetPropertyValue<int?>("DepartmentId", ref fDepartmentId, value); }
        }

        int? fDivisionId;
        public int? DivisionId
        {
            get { return fDivisionId; }
            set { SetPropertyValue<int?>("DivisionId", ref fDivisionId, value); }
        }
        int? fSectionId;
        public int? SectionId
        {
            get { return fSectionId; }
            set { SetPropertyValue<int?>("SectionId", ref fSectionId, value); }
        }
        public SalesHeader(Session session) : base(session) { }
        public SalesHeader() : base(new Session()) { }
        public override void AfterConstruction() { base.AfterConstruction(); }
    }

    public partial class Department : XPCustomObject
    {
        int fDepartmentId;
        [Key(true)]
        public int DepartmentId
        {
            get { return fDepartmentId; }
            set { SetPropertyValue<int>("DepartmentId", ref fDepartmentId, value); }
        }
        string fDepartmentCode;
        [Size(25)]
        public string DepartmentCode
        {
            get { return fDepartmentCode; }
            set { SetPropertyValue<string>("DepartmentCode", ref fDepartmentCode, value); }
        }
        string fDepartmentName;
        [Size(50)]
        public string DepartmentName
        {
            get { return fDepartmentName; }
            set { SetPropertyValue<string>("DepartmentName", ref fDepartmentName, value); }
        }
        int fDivisionId;
        public int DivisionId
        {
            get { return fDivisionId; }
            set { SetPropertyValue<int>("DivisionId", ref fDivisionId, value); }
        }
        int fCompanyId;
        public int CompanyId
        {
            get { return fCompanyId; }
            set { SetPropertyValue<int>("CompanyId", ref fCompanyId, value); }
        }
        bool fIsActive;
        public bool IsActive
        {
            get { return fIsActive; }
            set { SetPropertyValue<bool>("IsActive", ref fIsActive, value); }
        }

        int fLastDepartmentLedgerId;
        public int LastDepartmentLedgerId
        {
            get { return fLastDepartmentLedgerId; }
            set { SetPropertyValue<int>("LastDepartmentLedgerId", ref fLastDepartmentLedgerId, value); }
        }

        Nullable<int> fContactInfoId;
        public Nullable<int> ContactInfoId
        {
            get { return fContactInfoId; }
            set { SetPropertyValue<Nullable<int>>("ContactInfoId", ref fContactInfoId, value); }
        }

        public Department(Session session) : base(session) { }
        public Department() : base(new Session()) { }
        public override void AfterConstruction() { base.AfterConstruction(); }
    }

    public partial class Location : XPCustomObject
    {
        int fStockLocationId;
        [Key(true)]
        public int StockLocationId
        {
            get { return fStockLocationId; }
            set { SetPropertyValue<int>("StockLocationId", ref fStockLocationId, value); }
        }
        string fBinCode;
        [Size(10)]
        public string BinCode
        {
            get { return fBinCode; }
            set { SetPropertyValue<string>("BinCode", ref fBinCode, value); }
        }
        byte fWarehouseID;
        public byte WarehouseID
        {
            get { return fWarehouseID; }
            set { SetPropertyValue<byte>("WarehouseID", ref fWarehouseID, value); }
        }
        BinsCategory fBinCategory;
        [Size(10)]
        public BinsCategory BinCategory
        {
            get { return fBinCategory; }
            set { SetPropertyValue<BinsCategory>("BinCategory", ref fBinCategory, value); }
        }
        public Location(Session session) : base(session) { }
        public Location() : base(new Session()) { }
        public override void AfterConstruction() { base.AfterConstruction(); }
    }

    public partial class StockClassBrand : XPCustomObject
    {
        int fStockBrandId;
        [Key(true)]
        public int StockBrandId
        {
            get { return fStockBrandId; }
            set { SetPropertyValue<int>("StockBrandId", ref fStockBrandId, value); }
        }
        Nullable<int> fBrandId;
        public Nullable<int> BrandId
        {
            get { return fBrandId; }
            set { SetPropertyValue<Nullable<int>>("BrandId", ref fBrandId, value); }
        }
        Nullable<int> fStockClassId;
        public Nullable<int> StockClassId
        {
            get { return fStockClassId; }
            set { SetPropertyValue<Nullable<int>>("StockClassId", ref fStockClassId, value); }
        }
        public StockClassBrand(Session session) : base(session) { }
        public StockClassBrand() : base(new Session()) { }
        public override void AfterConstruction() { base.AfterConstruction(); }
    }

    public partial class SecurityTag : XPCustomObject
    {
        int fSecurityTagId;
        [Key(true)]
        public int SecurityTagId
        {
            get { return fSecurityTagId; }
            set { SetPropertyValue<int>("SecurityTagId", ref fSecurityTagId, value); }
        }
        string fSecurityTagName;
        [Size(25)]
        public string SecurityTagName
        {
            get { return fSecurityTagName; }
            set { SetPropertyValue<string>("SecurityTagName", ref fSecurityTagName, value); }
        }
        byte fSecurityLevel;
        public byte SecurityLevel
        {
            get { return fSecurityLevel; }
            set { SetPropertyValue<byte>("SecurityLevel", ref fSecurityLevel, value); }
        }
        string fLogin_ID;
        [Size(25)]
        public string Login_ID
        {
            get { return fLogin_ID; }
            set { SetPropertyValue<string>("Login_ID", ref fLogin_ID, value); }
        }
        string fPassword;
        [Size(25)]
        public string Password
        {
            get { return fPassword; }
            set { SetPropertyValue<string>("Password", ref fPassword, value); }
        }
        public SecurityTag(Session session) : base(session) { }
        public SecurityTag() : base(new Session()) { }
        public override void AfterConstruction() { base.AfterConstruction(); }
    }

    public partial class JournalDetail : XPCustomObject
    {
        int? memberId;
        int? branchId;
        int? subsidiaryAccountId;

        int fJournalDetailId;
        [Key(true)]
        public int JournalDetailId
        {
            get { return fJournalDetailId; }
            set { SetPropertyValue<int>("JournalDetailId", ref fJournalDetailId, value); }
        }
        int fJournalHeaderId;
        public int JournalHeaderId
        {
            get { return fJournalHeaderId; }
            set { SetPropertyValue<int>("JournalHeaderId", ref fJournalHeaderId, value); }
        }
        Nullable<int> fCustomerId;
        public Nullable<int> CustomerId
        {
            get { return fCustomerId; }
            set { SetPropertyValue<Nullable<int>>("CustomerId", ref fCustomerId, value); }
        }
        Nullable<int> fProviderId;
        public Nullable<int> ProviderId
        {
            get { return fProviderId; }
            set { SetPropertyValue<Nullable<int>>("ProviderId", ref fProviderId, value); }
        }
        Nullable<int> fContactId;
        public Nullable<int> ContactId
        {
            get { return fContactId; }
            set { SetPropertyValue<Nullable<int>>("ContactId", ref fContactId, value); }
        }
        Nullable<int> fPersonnelId;
        public Nullable<int> PersonnelId
        {
            get { return fPersonnelId; }
            set { SetPropertyValue<Nullable<int>>("PersonnelId", ref fPersonnelId, value); }
        }
        Nullable<int> fClientId;
        public Nullable<int> ClientId
        {
            get { return fClientId; }
            set { SetPropertyValue<Nullable<int>>("ClientId", ref fClientId, value); }
        }



        int fAccountId;
        public int AccountId
        {
            get { return fAccountId; }
            set { SetPropertyValue<int>("AccountId", ref fAccountId, value); }
        }
        decimal fDebit;
        public decimal Debit
        {
            get { return fDebit; }
            set { SetPropertyValue<decimal>("Debit", ref fDebit, value); }
        }
        decimal fCredit;
        public decimal Credit
        {
            get { return fCredit; }
            set { SetPropertyValue<decimal>("Credit", ref fCredit, value); }
        }
        private Nullable<int> _AccountsPayableNonTradeId;
        private Nullable<int> _AccountsReceivableNonTradeId;
        private Nullable<int> _AccountsPayableId;
        private Nullable<int> _AccountsReceivableId;

        public Nullable<int> AccountsPayableNonTradeId
        {
            get
            {
                return _AccountsPayableNonTradeId;
            }
            set
            {
                SetPropertyValue("AccountsPayableNonTradeId", ref _AccountsPayableNonTradeId, value);
            }
        }

        public Nullable<int> AccountsReceivableNonTradeId
        {
            get
            {
                return _AccountsReceivableNonTradeId;
            }
            set
            {
                SetPropertyValue("AccountsReceivableNonTradeId", ref _AccountsReceivableNonTradeId, value);
            }
        }

        public Nullable<int> AccountsPayableId
        {
            get
            {
                return _AccountsPayableId;
            }
            set
            {
                SetPropertyValue("AccountsPayableId", ref _AccountsPayableId, value);
            }
        }

        public Nullable<int> AccountsReceivableId
        {
            get
            {
                return _AccountsReceivableId;
            }
            set
            {
                SetPropertyValue("AccountsReceivableId", ref _AccountsReceivableId, value);
            }
        }

        public int? MemberId
        {
            get => memberId;
            set => SetPropertyValue(nameof(MemberId), ref memberId, value);
        }

        public int? BranchId
        {
            get => branchId;
            set => SetPropertyValue(nameof(BranchId), ref branchId, value);
        }

        public int? SubsidiaryAccountId
        {
            get => SubsidiaryAccountId;
            set => SetPropertyValue(nameof(SubsidiaryAccountId), ref subsidiaryAccountId, value);
        }

        string fRemarks;
        [Size(100)]
        public string Remarks
        {
            get { return fRemarks; }
            set
            {
                if (value != null)
                    SetPropertyValue<string>("Remarks", ref fRemarks, value.Substring(0, Math.Min(value.Length, 50)));
            }
        }

        bool fIsCancelled;
        public bool IsCancelled
        {
            get { return fIsCancelled; }
            set { SetPropertyValue<bool>("IsCancelled", ref fIsCancelled, value); }
        }



        public JournalDetail(Session session) : base(session) { }
        public JournalDetail() : base(new Session()) { }
        public override void AfterConstruction() { base.AfterConstruction(); }
    }

    public partial class StockIssuance : XPCustomObject
    {
        int? hostBranchId;
        private string _ReferenceDoc;
        private string _Remarks;

        private int _TransactionId;
        int fStockIssuanceId;
        [Key(true)]
        public int StockIssuanceId
        {
            get { return fStockIssuanceId; }
            set { SetPropertyValue<int>("StockIssuanceId", ref fStockIssuanceId, value); }
        }
        int fDocumentId;
        public int DocumentId
        {
            get { return fDocumentId; }
            set { SetPropertyValue<int>("DocumentId", ref fDocumentId, value); }
        }

        private Nullable<int> _ProviderId;

        public Nullable<int> ProviderId
        {
            get
            {
                return _ProviderId;
            }
            set
            {
                SetPropertyValue<Nullable<int>>("ProviderId", ref _ProviderId, value);
            }
        }

        Nullable<int> fContactId;
        public Nullable<int> ContactId
        {
            get { return fContactId; }
            set { SetPropertyValue<Nullable<int>>("ContactId", ref fContactId, value); }
        }
        Nullable<int> fCustomerId;
        public Nullable<int> CustomerId
        {
            get { return fCustomerId; }
            set { SetPropertyValue<Nullable<int>>("CustomerId", ref fCustomerId, value); }
        }
        Nullable<int> fPersonnelId;
        public Nullable<int> PersonnelId
        {
            get { return fPersonnelId; }
            set { SetPropertyValue<Nullable<int>>("EmployeeId", ref fPersonnelId, value); }
        }

        Nullable<int> fSellerId;
        public Nullable<int> SellerId
        {
            get { return fSellerId; }
            set { SetPropertyValue<Nullable<int>>("SellerId", ref fSellerId, value); }
        }

        int? fClientId;
        public int? ClientId
        {
            get { return fClientId; }
            set { SetPropertyValue<int?>("ClientId", ref fClientId, value); }
        }

        DateTime fTransactionDate;
        public DateTime TransactionDate
        {
            get { return fTransactionDate; }
            set { SetPropertyValue<DateTime>("TransactionDate", ref fTransactionDate, value); }
        }
        Nullable<int> fStockIssuedBy;
        public Nullable<int> StockIssuedBy
        {
            get { return fStockIssuedBy; }
            set { SetPropertyValue<Nullable<int>>("StockIssuedBy", ref fStockIssuedBy, value); }
        }

        private Nullable<int> _IssuanceTypeId;

        public Nullable<int> IssuanceTypeId
        {
            get
            {
                return _IssuanceTypeId;
            }
            set
            {
                SetPropertyValue<Nullable<int>>("IssuanceTypeId", ref _IssuanceTypeId, value);
            }
        }

        bool fIsVATable;
        public bool IsVATable
        {
            get { return fIsVATable; }
            set { SetPropertyValue<bool>("IsVATable", ref fIsVATable, value); }
        }

        public int TransactionId
        {
            get
            {
                return _TransactionId;
            }
            set
            {
                SetPropertyValue("TransactionId", ref _TransactionId, value);
            }
        }


        public string Remarks
        {
            get
            {
                return _Remarks;
            }
            set
            {
                SetPropertyValue("Remarks", ref _Remarks, value);
            }
        }

        public string ReferenceDoc
        {
            get
            {
                return _ReferenceDoc;
            }
            set
            {
                SetPropertyValue("ReferenceDoc", ref _ReferenceDoc, value);
            }
        }


        private string _IssueToName;
        public string IssueToName
        {
            get
            {
                return _IssueToName;
            }
            set
            {
                SetPropertyValue("IssueToName", ref _IssueToName, value);
            }
        }

        bool fIsCancelled;
        public bool IsCancelled
        {
            get { return fIsCancelled; }
            set { SetPropertyValue<bool>("IsCancelled", ref fIsCancelled, value); }
        }

        int? fBranchId;
        public int? BranchId
        {
            get { return fBranchId; }
            set { SetPropertyValue<int?>("BranchId", ref fBranchId, value); }
        }

        int? fMemberId;
        public int? MemberId
        {
            get { return fMemberId; }
            set { SetPropertyValue<int?>("MemberId", ref fMemberId, value); }
        }

        int? fSubsidiaryAccountId;
        public int? SubsidiaryAccountId
        {
            get { return fSubsidiaryAccountId; }
            set { SetPropertyValue<int?>("SubsidiaryAccountId", ref fSubsidiaryAccountId, value); }
        }

        public int? HostBranchId
        {
            get => hostBranchId;
            set => SetPropertyValue(nameof(HostBranchId), ref hostBranchId, value);
        }


        byte? fStatus;
        public byte? Status
        {
            get { return fStatus; }
            set { SetPropertyValue<byte?>("Status", ref fStatus, value); }
        }


        int? fCostCenterId;
        public int? CostCenterId
        {
            get { return fCostCenterId; }
            set { SetPropertyValue<int?>("CostCenterId", ref fCostCenterId, value); }
        }

        int? fDepartmentId;
        public int? DepartmentId
        {
            get { return fDepartmentId; }
            set { SetPropertyValue<int?>("DepartmentId", ref fDepartmentId, value); }
        }

        int? fDivisionId;
        public int? DivisionId
        {
            get { return fDivisionId; }
            set { SetPropertyValue<int?>("DivisionId", ref fDivisionId, value); }
        }
        int? fSectionId;
        public int? SectionId
        {
            get { return fSectionId; }
            set { SetPropertyValue<int?>("SectionId", ref fSectionId, value); }
        }
        public StockIssuance(Session session) : base(session) { }
        public StockIssuance() : base(new Session()) { }
        public override void AfterConstruction() { base.AfterConstruction(); }
    }


    public partial class StockAdjustment : XPCustomObject
    {
        private string _Remarks;
        private int _TransactionId;
        int fStockAdjustmentId;
        [Key(true)]
        public int StockAdjustmentId
        {
            get { return fStockAdjustmentId; }
            set { SetPropertyValue<int>("StockAdjustmentId", ref fStockAdjustmentId, value); }
        }
        int fDocumentId;
        public int DocumentId
        {
            get { return fDocumentId; }
            set { SetPropertyValue<int>("DocumentId", ref fDocumentId, value); }
        }

        private Nullable<int> _ProviderId;

        public Nullable<int> ProviderId
        {
            get
            {
                return _ProviderId;
            }
            set
            {
                SetPropertyValue<Nullable<int>>("ProviderId", ref _ProviderId, value);
            }
        }

        Nullable<int> fContactId;
        public Nullable<int> ContactId
        {
            get { return fContactId; }
            set { SetPropertyValue<Nullable<int>>("ContactId", ref fContactId, value); }
        }
        Nullable<int> fCustomerId;
        public Nullable<int> CustomerId
        {
            get { return fCustomerId; }
            set { SetPropertyValue<Nullable<int>>("CustomerId", ref fCustomerId, value); }
        }
        Nullable<int> fPersonnelId;
        public Nullable<int> PersonnelId
        {
            get { return fPersonnelId; }
            set { SetPropertyValue<Nullable<int>>("EmployeeId", ref fPersonnelId, value); }
        }

        int? fMemberId;
        public int? MemberId
        {
            get { return fMemberId; }
            set { SetPropertyValue<int?>("MemberId", ref fMemberId, value); }
        }


        int? fBranchId;
        public int? BranchId
        {
            get { return fBranchId; }
            set { SetPropertyValue<int?>("BranchId", ref fBranchId, value); }
        }

        int? fSubsidiaryAccountId;
        public int? SubsidiaryAccountId
        {
            get { return fSubsidiaryAccountId; }
            set { SetPropertyValue<int?>("SubsidiaryAccountId", ref fSubsidiaryAccountId, value); }
        }

        int? fDepartmentId;
        public int? DepartmentId
        {
            get { return fDepartmentId; }
            set { SetPropertyValue<int?>("DepartmentId", ref fDepartmentId, value); }
        }

        int? fDivisionId;
        public int? DivisionId
        {
            get { return fDivisionId; }
            set { SetPropertyValue<int?>("DivisionId", ref fDivisionId, value); }
        }
        int? fSectionId;
        public int? SectionId
        {
            get { return fSectionId; }
            set { SetPropertyValue<int?>("SectionId", ref fSectionId, value); }
        }

        private Nullable<int> _SellerId;

        public Nullable<int> SellerId
        {
            get
            {
                return _SellerId;
            }
            set
            {
                SetPropertyValue<Nullable<int>>("SellerId", ref _SellerId, value);
            }
        }
        DateTime fTransactionDate;
        public DateTime TransactionDate
        {
            get { return fTransactionDate; }
            set { SetPropertyValue<DateTime>("TransactionDate", ref fTransactionDate, value); }
        }
        Nullable<int> fStockAdjustdBy;
        public Nullable<int> StockAdjustdBy
        {
            get { return fStockAdjustdBy; }
            set { SetPropertyValue<Nullable<int>>("StockAdjustdBy", ref fStockAdjustdBy, value); }
        }

        private Nullable<int> _AdjustmentTypeId;

        public Nullable<int> AdjustmentTypeId
        {
            get
            {
                return _AdjustmentTypeId;
            }
            set
            {
                SetPropertyValue<Nullable<int>>("AdjustmentTypeId", ref _AdjustmentTypeId, value);
            }
        }


        public int TransactionId
        {
            get
            {
                return _TransactionId;
            }
            set
            {
                SetPropertyValue("TransactionId", ref _TransactionId, value);
            }
        }

        int? fHostBranchId;
        public int? HostBranchId
        {
            get { return fHostBranchId; }
            set { SetPropertyValue<int?>("HostBranchId", ref fHostBranchId, value); }
        }


        public string Remarks
        {
            get
            {
                return _Remarks;
            }
            set
            {
                SetPropertyValue("Remarks", ref _Remarks, value);
            }
        }

        bool fIsCancelled;
        public bool IsCancelled
        {
            get { return fIsCancelled; }
            set { SetPropertyValue<bool>("IsCancelled", ref fIsCancelled, value); }
        }


        public StockAdjustment(Session session) : base(session) { }
        public StockAdjustment() : base(new Session()) { }
        public override void AfterConstruction() { base.AfterConstruction(); }
    }

    public partial class CheckReceipt : XPCustomObject
    {
        int fCheckReceiptId;
        [Key(true)]
        public int CheckReceiptId
        {
            get { return fCheckReceiptId; }
            set { SetPropertyValue<int>("CheckReceiptId", ref fCheckReceiptId, value); }
        }
        int fCashReceiptId;
        public int CashReceiptId
        {
            get { return fCashReceiptId; }
            set { SetPropertyValue<int>("CashReceiptId", ref fCashReceiptId, value); }
        }

        private Nullable<int> _AccountId;
        public Nullable<int> AccountId
        {
            get
            {
                return _AccountId;
            }
            set
            {
                SetPropertyValue("AccountId", ref _AccountId, value);
            }
        }


        Nullable<int> fSaleTransactionId;
        public Nullable<int> SaleTransactionId
        {
            get { return fSaleTransactionId; }
            set { SetPropertyValue<Nullable<int>>("SaleTransactionId", ref fSaleTransactionId, value); }
        }
        decimal fCheckAmount;
        public decimal CheckAmount
        {
            get { return fCheckAmount; }
            set { SetPropertyValue<decimal>("CheckAmount", ref fCheckAmount, value); }
        }
        DateTime fCheckDate;
        public DateTime CheckDate
        {
            get { return fCheckDate; }
            set { SetPropertyValue<DateTime>("CheckDate", ref fCheckDate, value); }
        }
        string fPayingBank;
        [Size(15)]
        public string PayingBank
        {
            get { return fPayingBank; }
            set { SetPropertyValue<string>("PayingBank", ref fPayingBank, value); }
        }
        string fCheckNumber;
        [Size(15)]
        public string CheckNumber
        {
            get { return fCheckNumber; }
            set { SetPropertyValue<string>("CheckNumber", ref fCheckNumber, value); }
        }
        public CheckReceipt(Session session) : base(session) { }
        public CheckReceipt() : base(new Session()) { }
        public override void AfterConstruction() { base.AfterConstruction(); }




    }

    //public partial class Collector : XPCustomObject
    //{
    //    int fCollectorId;
    //    [Key(true)]
    //    public int CollectorId
    //    {
    //        get { return fCollectorId; }
    //        set { SetPropertyValue<int>("CollectorId", ref fCollectorId, value); }
    //    }
    //    Employee fEmployeeId;
    //    public Employee EmployeeId
    //    {
    //        get { return fEmployeeId; }
    //        set { SetPropertyValue<Employee>("EmployeeId", ref fEmployeeId, value); }
    //    }
    //    Route fRouteCode;
    //    [Size(15)]
    //    public Route RouteCode
    //    {
    //        get { return fRouteCode; }
    //        set { SetPropertyValue<Route>("RouteCode", ref fRouteCode, value); }
    //    }
    //    public Collector(Session session) : base(session) { }
    //    public Collector() : base(new Session()) { }
    //    public override void AfterConstruction() { base.AfterConstruction(); }
    //}

    public partial class SubsidiaryAccount : XPCustomObject
    {
        int fSLAccountId;
        [Key(true)]
        public int SubsidiaryAccountId
        {
            get { return fSLAccountId; }
            set { SetPropertyValue<int>("SLAccountId", ref fSLAccountId, value); }
        }
        int fSubsidiaryId;
        public int SubsidiaryId
        {
            get { return fSubsidiaryId; }
            set { SetPropertyValue<int>("SubsidiaryId", ref fSubsidiaryId, value); }
        }
        string fSLAccountCode;
        [Size(10)]
        public string SubsidiaryAccountCode
        {
            get { return fSLAccountCode; }
            set { SetPropertyValue<string>("SLAccountCode", ref fSLAccountCode, value); }
        }
        string fAccountName;
        [Size(50)]
        public string AccountName
        {
            get { return fAccountName; }
            set { SetPropertyValue<string>("AccountName", ref fAccountName, value); }
        }

        string fBusinessStyle;
        [Size(100)]
        public string BusinessStyle
        {
            get { return fBusinessStyle; }
            set { SetPropertyValue<string>("BusinessStyle", ref fBusinessStyle, value); }
        }

        int fAccountId;
        public int AccountId
        {
            get { return fAccountId; }
            set { SetPropertyValue<int>("AccountId", ref fAccountId, value); }
        }
        decimal fDebitBalance;
        public decimal DebitBalance
        {
            get { return fDebitBalance; }
            set { SetPropertyValue<decimal>("DebitBalance", ref fDebitBalance, value); }
        }
        decimal fDebit;
        public decimal Debit
        {
            get { return fDebit; }
            set { SetPropertyValue<decimal>("Debit", ref fDebit, value); }
        }
        decimal fCredit;
        public decimal Credit
        {
            get { return fCredit; }
            set { SetPropertyValue<decimal>("Credit", ref fCredit, value); }
        }
        decimal fCreditBalance;
        public decimal CreditBalance
        {
            get { return fCreditBalance; }
            set { SetPropertyValue<decimal>("CreditBalance", ref fCreditBalance, value); }
        }

        int fLastSubsidiaryAccountId;
        public int LastSubsidiaryAccountLedgerId
        {
            get { return fLastSubsidiaryAccountId; }
            set { SetPropertyValue<int>("LastSubsidiaryAccountId", ref fLastSubsidiaryAccountId, value); }
        }


        int fHostBranchId;
        public int HostBranchId
        {
            get { return fHostBranchId; }
            set { SetPropertyValue<int>("HostBranchId", ref fHostBranchId, value); }
        }
        bool fIsActive;
        public bool IsActive
        {
            get { return fIsActive; }
            set { SetPropertyValue<bool>("IsActive", ref fIsActive, value); }
        }

        DateTime fCreatedDate;
        public DateTime CreatedDate
        {
            get { return fCreatedDate; }
            set { SetPropertyValue<DateTime>("CreatedDate", ref fCreatedDate, value); }
        }

        string fTypeName;
        [Size(100)]
        public string TypeName
        {
            get { return fTypeName; }
            set { SetPropertyValue<string>("TypeName", ref fTypeName, value); }
        }

        int fTypeNameIdId;
        public int TypeNameId
        {
            get { return fTypeNameIdId; }
            set { SetPropertyValue<int>("TypeNameIdId", ref fTypeNameIdId, value); }
        }


        int? fContactInfoId;
        public int? ContactInfoId
        {
            get { return fContactInfoId; }
            set { SetPropertyValue<int?>("ContactInfoId", ref fContactInfoId, value); }
        }

        string fRemarks;
        [Size(100)]
        public string Remarks
        {
            get { return fRemarks; }
            set { SetPropertyValue<string>("Remarks", ref fRemarks, value); }
        }


        bool fIsAllowSpecialPrice;
        public bool IsAllowSpecialPrice
        {
            get { return fIsAllowSpecialPrice; }
            set { SetPropertyValue<bool>("IsAllowSpecialPrice", ref fIsAllowSpecialPrice, value); }
        }

        bool fAccountIsRoaming;
        public bool AccountIsRoaming
        {
            get { return fAccountIsRoaming; }
            set { SetPropertyValue<bool>("AccountIsRoaming", ref fAccountIsRoaming, value); }
        }

        bool fIsNonNegativeBalance;
        public bool IsNonNegativeBalance
        {
            get { return fIsNonNegativeBalance; }
            set { SetPropertyValue<bool>("IsNonNegativeBalance", ref fIsNonNegativeBalance, value); }
        }


        public SubsidiaryAccount(Session session) : base(session) { }
        public SubsidiaryAccount() : base(new Session()) { }
        public override void AfterConstruction() { base.AfterConstruction(); }

        public static SubsidiaryAccount CreateNewSubsidiaryAccount(string accountName, ChartOfAccount account, string accountCode, string typeName, int typeNameId, int hostBranchId, string remarks, Session session = null, bool IsFromChartOfAccount = false, bool IsFromCustomers = false, bool IsFromConntacts = false, bool IsFromPersonnel = false, bool IsFromSuppliers = false, bool IsFromBranches = false, bool IsFromMembers = false, bool IsFromSubsidiaryAccount = false)
        {
            if (session == null)
            { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }

            var subsidiarySetup = SubsidiarySetup.GetByAccountId(Convert.ToInt32(account.AccountId));
            if (subsidiarySetup == null)
            {
                subsidiarySetup = new SubsidiarySetup(session);
                subsidiarySetup.AccountId = account.AccountId;
            }
            subsidiarySetup.IsFromSubsidiaryAccount = IsFromSubsidiaryAccount;
            subsidiarySetup.IsFromCustomers = IsFromCustomers;
            subsidiarySetup.IsFromContacts = IsFromConntacts;
            subsidiarySetup.IsFromPersonnel = IsFromPersonnel;
            subsidiarySetup.IsFromSuppliers = IsFromSuppliers;
            subsidiarySetup.IsFromChartOfAccount = IsFromChartOfAccount;

            subsidiarySetup.Save();

            SubsidiaryAccount subsidiaryAccount = null;

            if (subsidiarySetup.IsFromChartOfAccount)
                subsidiaryAccount = SubsidiaryAccount.GetByAccountId(subsidiarySetup.AccountId);

            if (subsidiaryAccount == null)
                subsidiaryAccount = new SubsidiaryAccount(session);

            subsidiaryAccount.AccountName = accountName;
            subsidiaryAccount.AccountId = subsidiarySetup.AccountId;
            subsidiaryAccount.SubsidiaryId = subsidiarySetup.SubsidiaryId;
            subsidiaryAccount.SubsidiaryAccountCode = accountCode;
            subsidiaryAccount.IsActive = true;
            subsidiaryAccount.HostBranchId = hostBranchId;
            subsidiaryAccount.Credit = 0;
            subsidiaryAccount.Debit = 0;
            subsidiaryAccount.CreatedDate = DateTime.Now;
            subsidiaryAccount.TypeName = typeName;
            subsidiaryAccount.TypeNameId = typeNameId;
            subsidiaryAccount.Remarks = remarks;
            subsidiaryAccount.Save();

            if (subsidiaryAccount.SubsidiaryAccountId > 0)
                return subsidiaryAccount;
            else
                return null;
        }

        public static SubsidiaryAccount GetBySubsidiaryAccountId(int v, Session session = null)
        {
            if (session == null)
            { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }


            return session.GetObjectByKey(typeof(SubsidiaryAccount), v) as SubsidiaryAccount;
        }

        public static bool IsEnoughBalance(int v, ChartOfAccount account, decimal testAmount, out decimal BalanceAvailable, Session session = null)
        {
            bool returnValue = false;
            BalanceAvailable = 0;
            if (session == null)
            { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }


            var subSidiaryAccount = session.GetObjectByKey(typeof(SubsidiaryAccount), v) as SubsidiaryAccount;
            if (subSidiaryAccount != null)
            {
                if (subSidiaryAccount.IsNonNegativeBalance)
                {
                    if (account.AccountFamilyName == "ASSET")
                    {
                        BalanceAvailable = subSidiaryAccount.DebitBalance;
                        if (subSidiaryAccount.DebitBalance > 0)
                            if (subSidiaryAccount.DebitBalance >= testAmount)
                                returnValue = true;
                    }
                    else if (account.AccountFamilyName == "LIABILITY")
                    {
                        BalanceAvailable = subSidiaryAccount.CreditBalance;
                        if (subSidiaryAccount.CreditBalance > 0)
                            if (subSidiaryAccount.CreditBalance >= testAmount)
                                returnValue = true;
                    }
                }
                else
                    returnValue = true;
            }

            return returnValue;
        }

        public static SubsidiaryAccount GetByAccountId(Int32 AccountId, Session session = null)
        {

            if (session == null)
            { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }

            string criteria = "AccountId=" + AccountId.ToString();
            XPCollection SubsidiaryAccountList = new XPCollection(session, typeof(SubsidiaryAccount), CriteriaOperator.Parse(criteria));
            if (SubsidiaryAccountList.Count == 1)
                return SubsidiaryAccountList[0] as SubsidiaryAccount;
            else
                return null;

        }


        public static SubsidiaryAccount GetBySubsidiaryAccountIdAndAccountId(int subsidiaryAccountId, int accountId, Session session = null)
        {
            if (session == null)
            { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }


            return null;
        }
        public static XPDataView GetByBranchId(int branchId, Session session = null)
        {
            if (session == null)
            { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }





            return null;
        }

        public static XPDataView GetLookUpSubsidiary()
        {
            throw new NotImplementedException();
        }

        public static int GetRowCount()
        {
            var rows = new Session().ExecuteScalar("Select Count(*) from SubsidiaryAccount");
            return Convert.ToInt32(rows);
        }
        public static int GetRowCount(Session session)
        {
            var rows = session.ExecuteScalar("Select Count(*) from SubsidiaryAccount");
            return Convert.ToInt32(rows);
        }

        public static XPDataView GetSubsidiaryAccountLookupByBranchIdAndSubsidiaryAccountIdList(int branchId, string SubsidiaryAccountIdList, Session session = null)
        {
            if (session == null)
            { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }

            string strWhere = null; ;
            XPDataView xpd = null;
            string[] SubsidiaryAccountIds = null;
            if (SubsidiaryAccount.GetRowCount(session) > 0)
            {
                if (SubsidiaryAccountIdList != null)
                {
                    SubsidiaryAccountIds = SubsidiaryAccountIdList.Split(',');
                    if (SubsidiaryAccountIds.Length > 1)
                    {
                        strWhere = " SubsidiaryAccountId IN (" + SubsidiaryAccountIdList.Trim() + ")";
                    }
                    else
                        strWhere = " SubsidiaryAccountId LIKE '" + SubsidiaryAccountIdList + "%'";
                }
                //  else
                // strWhere = " SubsidiaryAccountClass='G' OR SubsidiaryAccountClass='S' OR SubsidiaryAccountClass='GS' ";

                var strSQL = "SELECT SubsidiaryAccount.AccountName, SubsidiaryAccount.SubsidiaryAccountId FROM SubsidiaryAccount  WHERE (SubsidiaryAccount.IsActive = 1 AND " + strWhere + " AND (HostBranchId=" + branchId + " OR AccountIsRoaming=1)) ORDER BY SubsidiaryAccount.AccountName";
                SelectedData resultSet = session.ExecuteQuery(strSQL);

                xpd = new XPDataView();
                xpd.AddProperty("AccountName", typeof(string));
                xpd.AddProperty("SubsidiaryAccountId", typeof(int));
                xpd.LoadData(resultSet);
            }

            return xpd;
        }
    }


    public partial class SubsidiaryAccountLedger : XPCustomObject
    {
        private int? _AccountId;
        private int _LastSubsidiaryAccountLedgerId;
        private string _Remarks;
        int fSubsidiaryAccountLedgerId;
        [Key(true)]
        public int SubsidiaryAccountLedgerId
        {
            get { return fSubsidiaryAccountLedgerId; }
            set { SetPropertyValue<int>("SubsidiaryAccountLedgerId", ref fSubsidiaryAccountLedgerId, value); }
        }
        int fDocumentId;
        public int DocumentId
        {
            get { return fDocumentId; }
            set { SetPropertyValue<int>("DocumentId", ref fDocumentId, value); }
        }

        int fSubsidiaryAccountId;
        public int SubsidiaryAccountId
        {
            get { return fSubsidiaryAccountId; }
            set { SetPropertyValue<int>("SubsidiaryAccountId", ref fSubsidiaryAccountId, value); }
        }
        DateTime fTransactionDate;
        public DateTime TransactionDate
        {
            get { return fTransactionDate; }
            set { SetPropertyValue<DateTime>("TransactionDate", ref fTransactionDate, value); }
        }

        public int? AccountId
        {
            get
            {
                return _AccountId;
            }
            set
            {
                SetPropertyValue("AccountId", ref _AccountId, value);
            }
        }

        decimal fPreviousBalance;
        public decimal PreviousBalance
        {
            get { return fPreviousBalance; }
            set { SetPropertyValue<decimal>("PreviousBalance", ref fPreviousBalance, value); }
        }
        decimal fDebit;
        public decimal Debit
        {
            get { return fDebit; }
            set { SetPropertyValue<decimal>("Debit", ref fDebit, value); }
        }
        decimal fCredit;
        public decimal Credit
        {
            get { return fCredit; }
            set { SetPropertyValue<decimal>("Credit", ref fCredit, value); }
        }
        decimal fCurrentBalance;
        public decimal CurrentBalance
        {
            get { return fCurrentBalance; }
            set { SetPropertyValue<decimal>("CurrentBalance", ref fCurrentBalance, value); }
        }
        string fDocReference;
        [Size(50)]
        public string DocReference
        {
            get { return fDocReference; }
            set { SetPropertyValue<string>("DocReference", ref fDocReference, value); }
        }
        int fPostedBy;
        public int PostedBy
        {
            get { return fPostedBy; }
            set { SetPropertyValue<int>("PostedBy", ref fPostedBy, value); }
        }
        DateTime fPosted;
        public DateTime Posted
        {
            get { return fPosted; }
            set { SetPropertyValue<DateTime>("Posted", ref fPosted, value); }
        }

        [Size(SizeAttribute.Unlimited)]
        public string Remarks
        {
            get
            {
                return _Remarks;
            }
            set
            {
                SetPropertyValue("Remarks", ref _Remarks, value);
            }
        }


        public int LastSubsidiaryAccountLedgerId
        {
            get
            {
                return _LastSubsidiaryAccountLedgerId;
            }
            set
            {
                SetPropertyValue("LastSubsidiaryAccountLedgerId", ref _LastSubsidiaryAccountLedgerId, value);
            }
        }

        int? fVoucherDetailId;
        public int? VoucherDetailId
        {
            get { return fVoucherDetailId; }
            set { SetPropertyValue<int?>("VoucherDetailId", ref fVoucherDetailId, value); }
        }

        bool fIsArchived;
        public bool IsArchived
        {
            get { return fIsArchived; }
            set { SetPropertyValue<bool>("IsArchived", ref fIsArchived, value); }
        }

        int? fHostBranchId;
        public int? HostBranchId
        {
            get { return fHostBranchId; }
            set { SetPropertyValue<int?>("HostBranchId", ref fHostBranchId, value); }
        }
        public SubsidiaryAccountLedger(Session session) : base(session) { }
        public SubsidiaryAccountLedger() : base(new Session()) { }
        public override void AfterConstruction() { base.AfterConstruction(); }

        public static SubsidiaryAccountLedger GetBySubsidiaryAccountLedgerId(int v, Session session = null)
        {
            if (session == null)
            { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }

            return session.GetObjectByKey(typeof(SubsidiaryAccountLedger), v) as SubsidiaryAccountLedger;
        }

        public static SubsidiaryAccountLedger GetByVoucherDetailId(int voucherDetailId, Session session = null)
        {
            if (session == null)
            { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }

            string criteria = "VoucherDetailId=" + voucherDetailId.ToString();
            XPCollection SubsidiaryAccountLedgerList = new XPCollection(session, typeof(SubsidiaryAccountLedger), CriteriaOperator.Parse(criteria));
            if (SubsidiaryAccountLedgerList.Count == 1)
                return SubsidiaryAccountLedgerList[0] as SubsidiaryAccountLedger;
            else
                return null;

        }

        public static SubsidiaryAccountLedger GetByDocumentId(Int32 documentId, Session session = null)
        {

            if (session == null)
            { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }

            string criteria = "DocumentId=" + documentId.ToString();
            XPCollection SubsidiaryAccountLedgerList = new XPCollection(session, typeof(SubsidiaryAccountLedger), CriteriaOperator.Parse(criteria));
            if (SubsidiaryAccountLedgerList.Count == 1)
                return SubsidiaryAccountLedgerList[0] as SubsidiaryAccountLedger;
            else
                return null;

        }


        public static SubsidiaryAccountLedger GetBySubsidiaryAccountIdAndDocumentId(Int32 SubsidiaryAccountId, Int32 documentId, Session session = null)
        {
            if (session == null)
            { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }

            var op1 = new BinaryOperator("SubsidiaryAccountId", SubsidiaryAccountId, BinaryOperatorType.Equal);
            var op2 = new BinaryOperator("DocumentId", documentId, BinaryOperatorType.Equal);
            XPCollection SubsidiaryAccountLedgerList = new XPCollection(session, typeof(SubsidiaryAccountLedger), GroupOperator.Combine(GroupOperatorType.And, op1, op2));
            if (SubsidiaryAccountLedgerList.Count == 1)
                return SubsidiaryAccountLedgerList[0] as SubsidiaryAccountLedger;
            else
                return null;
        }


        public static void UpdateSubsidiaryAccountLedgerBalance(SubsidiaryAccountLedger baseSubsidiaryAccountLedgerEntry, Session session, decimal? beginningBalance = null, bool IsDownwards = true)
        {
            if (beginningBalance != null)
            {
                baseSubsidiaryAccountLedgerEntry.PreviousBalance = Convert.ToDecimal(beginningBalance);
                baseSubsidiaryAccountLedgerEntry.CurrentBalance = baseSubsidiaryAccountLedgerEntry.PreviousBalance + baseSubsidiaryAccountLedgerEntry.Debit - baseSubsidiaryAccountLedgerEntry.Credit;
                //baseSubsidiaryAccountLedgerEntry.LastSubsidiaryAccountLedgerId = baselastEntry.SubsidiaryAccountLedgerId;
                baseSubsidiaryAccountLedgerEntry.Save();
            }

            SubsidiaryAccountLedger lastEntry = baseSubsidiaryAccountLedgerEntry;
            //get reszt of the ledger entries
            ICollection SubsidiaryAccountLedgerList = baseSubsidiaryAccountLedgerEntry.GetBySubsidiaryAccountIdAndStartingLedgerId(baseSubsidiaryAccountLedgerEntry.SubsidiaryAccountId, baseSubsidiaryAccountLedgerEntry.SubsidiaryAccountLedgerId);

            if (SubsidiaryAccountLedgerList.Count > 0)
            {
                SubsidiaryAccountLedger subsidiaryAccountLedger;
                foreach (SubsidiaryAccountLedger subSidiaryAccountLedger in SubsidiaryAccountLedgerList)
                {
                    subsidiaryAccountLedger = SubsidiaryAccountLedger.GetBySubsidiaryAccountLedgerId(subSidiaryAccountLedger.SubsidiaryAccountLedgerId);
                    subsidiaryAccountLedger.PreviousBalance = lastEntry.CurrentBalance;
                    subsidiaryAccountLedger.CurrentBalance = subSidiaryAccountLedger.PreviousBalance + subSidiaryAccountLedger.Debit - subSidiaryAccountLedger.Credit;
                    subsidiaryAccountLedger.LastSubsidiaryAccountLedgerId = lastEntry.SubsidiaryAccountLedgerId;
                    subsidiaryAccountLedger.Save();
                    lastEntry = subsidiaryAccountLedger;
                }

                SubsidiaryAccount subsidiaryAccountSubAccount = SubsidiaryAccount.GetBySubsidiaryAccountId(lastEntry.SubsidiaryAccountId, session: session);
                if (subsidiaryAccountSubAccount != null)
                {
                    var account = ChartOfAccount.GetByAccountId(subsidiaryAccountSubAccount.AccountId);
                    if (account.AccountFamilyName == "LIABILITY")
                    {
                        subsidiaryAccountSubAccount.CreditBalance = lastEntry.CurrentBalance;
                    }
                    else
                    {
                        subsidiaryAccountSubAccount.DebitBalance = lastEntry.CurrentBalance;
                    }

                    subsidiaryAccountSubAccount.LastSubsidiaryAccountLedgerId = lastEntry.SubsidiaryAccountLedgerId;
                    subsidiaryAccountSubAccount.Save();
                }

                subsidiaryAccountSubAccount = null;
            }

            lastEntry = null;
            baseSubsidiaryAccountLedgerEntry = null;
        }

        private ICollection GetBySubsidiaryAccountIdAndStartingLedgerId(int subsidiaryAccountId, int startingSubsidiaryAccountLedgerId)
        {
            string criteria = "SubsidiaryAccountId=" + subsidiaryAccountId.ToString() + " AND SubsidiaryAccountLedgerId > " + startingSubsidiaryAccountLedgerId.ToString();
            string selectQry = "Select * from SubsidiaryAccountLedger where " + criteria + " Order By SubsidiaryAccountLedgerId";
            ICollection LedgerList = this.Session.GetObjectsByKeyFromQuery(this.ClassInfo, true, selectQry);
            // XPCollection AccountsReceivableTradeLedgerList = new XPCollection(new Session(), typeof(AccountsReceivableTradeLedger), CriteriaOperator.Parse(criteria));
            //AccountsReceivableTradeLedgerList.Sorting.Add(new SortProperty("AccountsReceivableTradeLedgerId", DevExpress.Xpo.DB.SortingDirection.Ascending));

            return LedgerList;

        }


        public static void UpdateSubsidiaryAccountLedgerBalance(SubsidiaryAccountLedger baseSubsidiaryAccountLedgerEntry, decimal? beginningBalance = null, bool IsDownwards = true)
        {
            if (beginningBalance != null)
            {
                baseSubsidiaryAccountLedgerEntry.PreviousBalance = Convert.ToDecimal(beginningBalance);
                baseSubsidiaryAccountLedgerEntry.CurrentBalance = baseSubsidiaryAccountLedgerEntry.PreviousBalance - baseSubsidiaryAccountLedgerEntry.Debit + baseSubsidiaryAccountLedgerEntry.Credit;
                //baseSubsidiaryAccountLedgerEntry.LastSubsidiaryAccountLedgerId = baselastEntry.SubsidiaryAccountLedgerId;
                baseSubsidiaryAccountLedgerEntry.Save();
                baseSubsidiaryAccountLedgerEntry.Reload();

            }
            SubsidiaryAccountLedger lastEntry = baseSubsidiaryAccountLedgerEntry;
            //get reszt of the ledger entries
            //ICollection SubsidiaryAccountLedgerList = baseSubsidiaryAccountLedgerEntry.GetBySubsidiaryAccountIdAndStartingLedgerId(baseSubsidiaryAccountLedgerEntry.SubsidiaryAccountId, baseSubsidiaryAccountLedgerEntry.SubsidiaryAccountLedgerId);
            XPCollection ledgerList = SubsidiaryAccountLedger.GetByLedgerIdAndSubsidiaryAccountIdAndAccountIdAndHostSubsidiaryAccountId(ledgerId: baseSubsidiaryAccountLedgerEntry.SubsidiaryAccountLedgerId, branchId: baseSubsidiaryAccountLedgerEntry.SubsidiaryAccountId, accountId: (int)baseSubsidiaryAccountLedgerEntry.AccountId, hostSubsidiaryAccountId: (int)baseSubsidiaryAccountLedgerEntry.HostBranchId);
            if (ledgerList.Count > 0)
            {
                var account = ChartOfAccount.GetByAccountId((int)baseSubsidiaryAccountLedgerEntry.AccountId);
                foreach (SubsidiaryAccountLedger ledgerEntry in ledgerList)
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

                    ledgerEntry.LastSubsidiaryAccountLedgerId = lastEntry.SubsidiaryAccountLedgerId;
                    ledgerEntry.Save();
                    ledgerEntry.Reload();
                    lastEntry = ledgerEntry;
                }

                if (lastEntry.AccountId > 0)
                {
                    SubsidiaryAccount subAccountSettings = SubsidiaryAccount.GetBySubsidiaryAccountIdAndAccountId((int)lastEntry.SubsidiaryAccountId, (int)lastEntry.AccountId);
                    if (subAccountSettings != null)
                    {
                        subAccountSettings.LastSubsidiaryAccountLedgerId = lastEntry.SubsidiaryAccountLedgerId;
                        subAccountSettings.Save();
                        subAccountSettings.Reload();
                    }

                    subAccountSettings = null;
                }
                else
                {
                    SubsidiaryAccount entity = SubsidiaryAccount.GetBySubsidiaryAccountId(lastEntry.SubsidiaryAccountId);
                    entity.LastSubsidiaryAccountLedgerId = lastEntry.SubsidiaryAccountLedgerId;
                    entity.Save();
                    entity.Reload();
                    entity = null;
                }
            }

            lastEntry = null;
            baseSubsidiaryAccountLedgerEntry = null;
        }


        public static XPCollection GetByLedgerIdAndSubsidiaryAccountIdAndAccountIdAndHostSubsidiaryAccountId(Int32 ledgerId, int branchId, int accountId, int hostSubsidiaryAccountId, Session session = null)
        {
            if (session == null)
                session = new Session();

            CriteriaOperator filter1 = new BinaryOperator("SubsidiaryAccountLedgerId", ledgerId, BinaryOperatorType.Greater);
            CriteriaOperator filter2 = new BinaryOperator("SubsidiaryAccountId", branchId, BinaryOperatorType.Equal);
            CriteriaOperator filter3 = new BinaryOperator("AccountId", accountId, BinaryOperatorType.Equal);
            CriteriaOperator filter4 = new BinaryOperator("HostSubsidiaryAccountId", hostSubsidiaryAccountId, BinaryOperatorType.Equal);
            //, new BinaryOperator("CompoundKey1.CheckTime", dat1, BinaryOperatorType.GreaterOrEqual), new BinaryOperator("CompoundKey1.CheckTime", dat2, BinaryOperatorType.LessOrEqual));
            SortingCollection sortCollection = new SortingCollection();

            sortCollection.Add(new SortProperty("SubsidiaryAccountLedgerId", SortingDirection.Ascending));
            XPCollection ledgerDetailList = new XPCollection(session, typeof(SubsidiaryAccountLedger), GroupOperator.Combine(GroupOperatorType.And, filter1, filter2, filter3, filter4));
            return ledgerDetailList;

        }


        public static XPCollection GetBySubsidiaryAccountIdAndAccountIdAndHostBranchId(int subsidiaryAccountId, int accountId, int hostBranchId, Session session = null)
        {
            if (session == null)
                session = new Session();

            //CriteriaOperator filter1 = new BinaryOperator("SubsidiaryAccountLedgerId", ledgerId, BinaryOperatorType.Greater);
            CriteriaOperator filter2 = new BinaryOperator("SubsidiaryAccountId", subsidiaryAccountId, BinaryOperatorType.Equal);
            CriteriaOperator filter3 = new BinaryOperator("AccountId", accountId, BinaryOperatorType.Equal);
            CriteriaOperator filter4 = new BinaryOperator("HostBranchId", hostBranchId, BinaryOperatorType.Equal);
            //, new BinaryOperator("CompoundKey1.CheckTime", dat1, BinaryOperatorType.GreaterOrEqual), new BinaryOperator("CompoundKey1.CheckTime", dat2, BinaryOperatorType.LessOrEqual));
            SortingCollection sortCollection = new SortingCollection();

            sortCollection.Add(new SortProperty("SubsidiaryAccountLedgerId", SortingDirection.Ascending));
            XPCollection ledgerDetailList = new XPCollection(session, typeof(SubsidiaryAccountLedger), GroupOperator.Combine(GroupOperatorType.And, filter2, filter3, filter4));
            return ledgerDetailList;

        }


        public static void UpdateSubsidiaryAccountLedgerBalance(int subsidiaryAccountId, int accountId, int hostBranchId, Session session = null)// SubsidiaryAccountLedger baseSubsidiaryAccountLedgerEntry, decimal? beginningBalance = null, bool IsDownwards = true)
        {
            if (session == null)
                session = new Session();

            SubsidiaryAccountLedger lastEntry = new SubsidiaryAccountLedger();
            lastEntry.AccountId = accountId;
            //get reszt of the ledger entries
            //ICollection SubsidiaryAccountLedgerList = baseSubsidiaryAccountLedgerEntry.GetBySubsidiaryAccountIdAndStartingLedgerId(baseSubsidiaryAccountLedgerEntry.SubsidiaryAccountId, baseSubsidiaryAccountLedgerEntry.SubsidiaryAccountLedgerId);
            XPCollection ledgerList = SubsidiaryAccountLedger.GetBySubsidiaryAccountIdAndAccountIdAndHostBranchId(subsidiaryAccountId: subsidiaryAccountId, accountId: accountId, hostBranchId: (int)hostBranchId);
            if (ledgerList.Count > 0)
            {
                var account = ChartOfAccount.GetByAccountId(accountId);
                foreach (SubsidiaryAccountLedger ledgerEntry in ledgerList)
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

                    ledgerEntry.LastSubsidiaryAccountLedgerId = lastEntry.SubsidiaryAccountLedgerId;
                    ledgerEntry.Save();
                    ledgerEntry.Reload();
                    lastEntry = ledgerEntry;
                }

                if (lastEntry.AccountId > 0)
                {
                    SubsidiaryAccount subAccountSettings = SubsidiaryAccount.GetBySubsidiaryAccountIdAndAccountId((int)lastEntry.SubsidiaryAccountId, (int)lastEntry.AccountId);
                    if (subAccountSettings != null)
                    {
                        subAccountSettings.LastSubsidiaryAccountLedgerId = lastEntry.SubsidiaryAccountLedgerId;
                        subAccountSettings.Save();
                        subAccountSettings.Reload();
                    }

                    subAccountSettings = null;
                }
                else
                {
                    SubsidiaryAccount entity = SubsidiaryAccount.GetBySubsidiaryAccountId(lastEntry.SubsidiaryAccountId);
                    entity.LastSubsidiaryAccountLedgerId = lastEntry.SubsidiaryAccountLedgerId;
                    entity.Save();
                    entity.Reload();
                    entity = null;
                }
            }

            lastEntry = null;

        }



    }




    public partial class StockClassCategory : XPCustomObject
    {
        int fClassCategoryId;
        [Key(true)]
        public int ClassCategoryId
        {
            get { return fClassCategoryId; }
            set { SetPropertyValue<int>("ClassCategoryId", ref fClassCategoryId, value); }
        }
        int fStockClassId;
        public int StockClassId
        {
            get { return fStockClassId; }
            set { SetPropertyValue<int>("StockClassId", ref fStockClassId, value); }
        }
        int fStockCategoryId;
        public int StockCategoryId
        {
            get { return fStockCategoryId; }
            set { SetPropertyValue<int>("StockCategoryId", ref fStockCategoryId, value); }
        }
        public StockClassCategory(Session session) : base(session) { }
        public StockClassCategory() : base(new Session()) { }
        public override void AfterConstruction() { base.AfterConstruction(); }
    }

    public partial class PersonnelClass : XPCustomObject
    {
        char fPersonnelType;
        [Key]
        public char PersonnelType
        {
            get { return fPersonnelType; }
            set { SetPropertyValue<char>("PersonnelType", ref fPersonnelType, value); }
        }
        string fDescription;
        [Size(10)]
        public string Description
        {
            get { return fDescription; }
            set { SetPropertyValue<string>("Description", ref fDescription, value); }
        }
        public PersonnelClass(Session session) : base(session) { }
        public PersonnelClass() : base(new Session()) { }
        public override void AfterConstruction() { base.AfterConstruction(); }
    }

    public partial class BuyerDiscount : XPCustomObject
    {
        int fBuyerDiscountId;
        [Key(true)]
        public int BuyerDiscountId
        {
            get { return fBuyerDiscountId; }
            set { SetPropertyValue<int>("BuyerDiscountId", ref fBuyerDiscountId, value); }
        }

        int? fHomeBranchId;
        public int? HomeBranchId
        {
            get { return fHomeBranchId; }
            set { SetPropertyValue<int?>("HomeBranchId", ref fHomeBranchId, value); }
        }

        bool fBuyerIsDealer;
        public bool BuyerIsDealer
        {
            get { return fBuyerIsDealer; }
            set { SetPropertyValue<bool>("BuyerIsDealer", ref fBuyerIsDealer, value); }
        }

        bool fIsActive;
        public bool IsActive
        {
            get { return fIsActive; }
            set { SetPropertyValue<bool>("IsActive", ref fIsActive, value); }
        }


        Nullable<int> fCustomerId;
        public Nullable<int> CustomerId
        {
            get { return fCustomerId; }
            set { SetPropertyValue<Nullable<int>>("CustomerId", ref fCustomerId, value); }
        }
        Nullable<int> fProviderId;
        public Nullable<int> ProviderId
        {
            get { return fProviderId; }
            set { SetPropertyValue<Nullable<int>>("ProviderId", ref fProviderId, value); }
        }
        Nullable<int> fPersonnelId;
        public Nullable<int> PersonnelId
        {
            get { return fPersonnelId; }
            set { SetPropertyValue<Nullable<int>>("PersonnelId", ref fPersonnelId, value); }
        }
        Nullable<int> fContactId;
        public Nullable<int> ContactId
        {
            get { return fContactId; }
            set { SetPropertyValue<Nullable<int>>("ContactId", ref fContactId, value); }
        }

        Nullable<int> fMemberId;
        public Nullable<int> MemberId
        {
            get { return fMemberId; }
            set { SetPropertyValue<Nullable<int>>("MemberId", ref fMemberId, value); }
        }



        int? fClientId;
        public int? ClientId
        {
            get { return fClientId; }
            set { SetPropertyValue<int?>("ClientId", ref fClientId, value); }
        }

        int? fSubsidiaryAccountId;
        public int? SubsidiaryAccountId
        {
            get { return fSubsidiaryAccountId; }
            set { SetPropertyValue<int?>("SubsidiaryAccountId", ref fSubsidiaryAccountId, value); }
        }
        int? fBranchId;
        public int? BranchId
        {
            get { return fBranchId; }
            set { SetPropertyValue<int?>("BranchId", ref fBranchId, value); }
        }

        string fBuyerType;
        [Size(10)]
        public string BuyerType
        {
            get { return fBuyerType; }
            set { SetPropertyValue<string>("BuyerType", ref fBuyerType, value); }
        }


        decimal fDiscountRate;
        public decimal DiscountRate
        {
            get { return fDiscountRate; }
            set { SetPropertyValue<decimal>("DiscountRate", ref fDiscountRate, value); }
        }
        decimal fMinimumPurchase;
        public decimal MinimumPurchase
        {
            get { return fMinimumPurchase; }
            set { SetPropertyValue<decimal>("MinimumPurchase", ref fMinimumPurchase, value); }
        }
        decimal fMaximumPurchase;
        public decimal MaximumPurchase
        {
            get { return fMaximumPurchase; }
            set { SetPropertyValue<decimal>("MaximumPurchase", ref fMaximumPurchase, value); }
        }

        int? fStockId;
        public int? StockId
        {
            get { return fStockId; }
            set { SetPropertyValue<int?>("StockId", ref fStockId, value); }
        }

        Nullable<Int32> fStockFamilyId;
        public Nullable<Int32> StockFamilyId
        {
            get { return fStockFamilyId; }
            set { SetPropertyValue<Nullable<Int32>>("StockFamilyId", ref fStockFamilyId, value); }
        }
        Nullable<Int32> fStockCategoryId;
        public Nullable<Int32> StockCategoryId
        {
            get { return fStockCategoryId; }
            set { SetPropertyValue<Nullable<Int32>>("StockCategoryId", ref fStockCategoryId, value); }
        }
        Nullable<Int32> fStockClassId;
        public Nullable<Int32> StockClassId
        {
            get { return fStockClassId; }
            set { SetPropertyValue<Nullable<Int32>>("StockClassId", ref fStockClassId, value); }
        }



        Nullable<Int32> fStockBrandId;
        public Nullable<Int32> StockBrandId
        {
            get { return fStockBrandId; }
            set { SetPropertyValue<Nullable<Int32>>("StockBrandId", ref fStockBrandId, value); }
        }
        string fPartNumber;
        [Size(25)]
        public string PartNumber
        {
            get { return fPartNumber; }
            set { SetPropertyValue<string>("PartNumber", ref fPartNumber, value); }
        }



        public BuyerDiscount(Session session) : base(session) { }
        public BuyerDiscount() : base(new Session()) { }
        public override void AfterConstruction() { base.AfterConstruction(); }
    }

    public partial class AccountsReceivableNonTrade : XPCustomObject
    {
        private string _Remarks;
        private int _AccountId;
        int fAccountsReceivableNonTradeId;
        [Key(true)]
        public int AccountsReceivableNonTradeId
        {
            get { return fAccountsReceivableNonTradeId; }
            set { SetPropertyValue<int>("AccountsReceivableNonTradeId", ref fAccountsReceivableNonTradeId, value); }
        }

        int fAccountsReceivableConfigId;
        public int AccountsReceivableConfigId
        {
            get { return fAccountsReceivableConfigId; }
            set { SetPropertyValue<int>("AccountsReceivableConfigId", ref fAccountsReceivableConfigId, value); }
        }

        public int AccountId
        {
            get
            {
                return _AccountId;
            }
            set
            {
                SetPropertyValue("AccountId", ref _AccountId, value);
            }
        }

        int fDocumentId;
        public int DocumentId
        {
            get { return fDocumentId; }
            set { SetPropertyValue<int>("DocumentId", ref fDocumentId, value); }
        }

        int? fContactId;
        public int? ContactId
        {
            get { return fContactId; }
            set { SetPropertyValue<int?>("ContactId", ref fContactId, value); }
        }
        int? fCustomerId;
        public int? CustomerId
        {
            get { return fCustomerId; }
            set { SetPropertyValue<int?>("CustomerId", ref fCustomerId, value); }
        }
        int? fPersonnelId;
        public int? PersonnelId
        {
            get { return fPersonnelId; }
            set { SetPropertyValue<int?>("PersonnelId", ref fPersonnelId, value); }
        }
        int? fProviderId;
        public int? ProviderId
        {
            get { return fProviderId; }
            set { SetPropertyValue<int?>("ProviderId", ref fProviderId, value); }
        }
        int? fBranchId;
        public int? BranchId
        {
            get { return fBranchId; }
            set { SetPropertyValue<int?>("BranchId", ref fBranchId, value); }
        }
        int? fMemberId;
        public int? MemberId
        {
            get { return fMemberId; }
            set { SetPropertyValue<int?>("MemberId", ref fMemberId, value); }
        }


        int? fSubsidiaryAccountId;
        public int? SubsidiaryAccountId
        {
            get { return fSubsidiaryAccountId; }
            set { SetPropertyValue<int?>("SubsidiaryAccountId", ref fSubsidiaryAccountId, value); }
        }

        int? fHostBranchId;
        public int? HostBranchId
        {
            get { return fHostBranchId; }
            set { SetPropertyValue<int?>("HostBranchId", ref fHostBranchId, value); }
        }


        DateTime fTransactionDate;
        public DateTime TransactionDate
        {
            get { return fTransactionDate; }
            set { SetPropertyValue<DateTime>("TransactionDate", ref fTransactionDate, value); }
        }


        DateTime fDueDate;
        public DateTime DueDate
        {
            get { return fDueDate; }
            set { SetPropertyValue<DateTime>("DueDate", ref fDueDate, value); }
        }
        decimal fAmount;
        public decimal Amount
        {
            get { return fAmount; }
            set { SetPropertyValue<decimal>("Amount", ref fAmount, value); }
        }
        [Size(50)]
        public string Remarks
        {
            get
            {
                return _Remarks;
            }
            set
            {
                SetPropertyValue("Remarks", ref _Remarks, value);
            }
        }
        string fReference;
        [Size(15)]
        public string Reference
        {
            get { return fReference; }
            set { SetPropertyValue<string>("Reference", ref fReference, value); }
        }
        decimal fAmountPaid;
        public decimal AmountPaid
        {
            get { return fAmountPaid; }
            set { SetPropertyValue<decimal>("AmountPaid", ref fAmountPaid, value); }
        }
        decimal fBalance;
        public decimal Balance
        {
            get { return fBalance; }
            set { SetPropertyValue<decimal>("Balance", ref fBalance, value); }
        }
        decimal fAmortizationAmount;
        public decimal AmortizationAmount
        {
            get { return fAmortizationAmount; }
            set { SetPropertyValue<decimal>("AmortizationAmount", ref fAmortizationAmount, value); }
        }
        decimal fAmountPending;
        public decimal AmountPending
        {
            get { return fAmountPending; }
            set { SetPropertyValue<decimal>("AmountPending", ref fAmountPending, value); }
        }
        DateTime fDateLastPaid;
        public DateTime DateLastPaid
        {
            get { return fDateLastPaid; }
            set { SetPropertyValue<DateTime>("DateLastPaid", ref fDateLastPaid, value); }
        }
        bool fIsCancelled;
        public bool IsCancelled
        {
            get { return fIsCancelled; }
            set { SetPropertyValue<bool>("IsCancelled", ref fIsCancelled, value); }
        }

        int? fCostCenterId;
        public int? CostCenterId
        {
            get { return fCostCenterId; }
            set { SetPropertyValue<int?>("CostCenterId", ref fCostCenterId, value); }
        }


        string fLiquidationVoucherDetailIds;
        [Size(100)]
        public string LiquidationVoucherDetailIds
        {
            get { return fLiquidationVoucherDetailIds; }
            set
            {
                if (value != null)
                    SetPropertyValue<string>("LiquidationVoucherDetailIds", ref fLiquidationVoucherDetailIds, value.Substring(0, Math.Min(value.Length, 100)));
            }
        }

        string fAdjustmentVoucherDetailIds;
        [Size(100)]
        public string AdjustmentVoucherDetailIds
        {
            get { return fAdjustmentVoucherDetailIds; }
            set
            {
                if (value != null)
                    SetPropertyValue<string>("AdjustmentVoucherDetailIds", ref fAdjustmentVoucherDetailIds, value.Substring(0, Math.Min(value.Length, 50)));
            }
        }
      

        int? fDepartmentId;
        public int? DepartmentId
        {
            get { return fDepartmentId; }
            set { SetPropertyValue<int?>("DepartmentId", ref fDepartmentId, value); }
        }

        int? fDivisionId;
        public int? DivisionId
        {
            get { return fDivisionId; }
            set { SetPropertyValue<int?>("DivisionId", ref fDivisionId, value); }
        }
        int? fSectionId;
        public int? SectionId
        {
            get { return fSectionId; }
            set { SetPropertyValue<int?>("SectionId", ref fSectionId, value); }
        }


        public AccountsReceivableNonTrade(Session session) : base(session) { }
        public AccountsReceivableNonTrade() : base(new Session()) { }
        public override void AfterConstruction() { base.AfterConstruction(); }
    }

    public partial class InventoryExpiryDate : XPCustomObject
    {
        int fInventoryExpiryId;
        [Key(true)]
        public int InventoryExpiryId
        {
            get { return fInventoryExpiryId; }
            set { SetPropertyValue<int>("InventoryExpiryId", ref fInventoryExpiryId, value); }
        }
        StockInventory fStockInventoryId;
        public StockInventory StockInventoryId
        {
            get { return fStockInventoryId; }
            set { SetPropertyValue<StockInventory>("StockInventoryId", ref fStockInventoryId, value); }
        }
        DateTime fExpireDate;
        public DateTime ExpireDate
        {
            get { return fExpireDate; }
            set { SetPropertyValue<DateTime>("ExpireDate", ref fExpireDate, value); }
        }
        public InventoryExpiryDate(Session session) : base(session) { }
        public InventoryExpiryDate() : base(new Session()) { }
        public override void AfterConstruction() { base.AfterConstruction(); }
    }

    /*
    public partial class SalesReturnDetail : XPCustomObject
    {
        int fSalesReturnDetailId;
        [Key(true)]
        public int SalesReturnDetailId
        {
            get { return fSalesReturnDetailId; }
            set { SetPropertyValue<int>("SalesReturnDetailId", ref fSalesReturnDetailId, value); }
        }
        int fSalesReturnId;
        public int SalesReturnId
        {
            get { return fSalesReturnId; }
            set { SetPropertyValue<int>("SalesReturnId", ref fSalesReturnId, value); }
        }
        int fStockInventoryId;
        public int StockInventoryId
        {
            get { return fStockInventoryId; }
            set { SetPropertyValue<int>("StockInventoryId", ref fStockInventoryId, value); }
        }
        int? fStockId;
        public int? StockId
        {
            get { return fStockId; }
            set { SetPropertyValue<int?>("StockId", ref fStockId, value); }
        }


        int? fStockMovementId;
        public int? StockMovementId
        {
            get { return fStockMovementId; }
            set { SetPropertyValue<int?>("StockMovementId", ref fStockMovementId, value); }
        }


        int? fSalesDetailId;
        public int? SalesDetailId
        {
            get { return fSalesDetailId; }
            set { SetPropertyValue<int?>("SalesDetailId", ref fSalesDetailId, value); }
        }

        decimal fQuantity;
        public decimal Quantity
        {
            get { return fQuantity; }
            set { SetPropertyValue<decimal>("Quantity", ref fQuantity, value); }
        }
        string fUnitOfMeasure;
        [Size(10)]
        public string UnitOfMeasure
        {
            get { return fUnitOfMeasure; }
            set { SetPropertyValue<string>("UnitOfMeasure", ref fUnitOfMeasure, value); }
        }
        decimal fUnitCost;
        public decimal UnitCost
        {
            get { return fUnitCost; }
            set { SetPropertyValue<decimal>("UnitCost", ref fUnitCost, value); }
        }
        decimal fTotalCost;
        public decimal TotalCost
        {
            get { return fTotalCost; }
            set { SetPropertyValue<decimal>("TotalCost", ref fTotalCost, value); }
        }

        decimal fUnitPrice;
        public decimal UnitPrice
        {
            get { return fUnitPrice; }
            set { SetPropertyValue<decimal>("UnitPrice", ref fUnitPrice, value); }
        }

        decimal fTotalPrice;
        public decimal TotalPrice
        {
            get { return fTotalPrice; }
            set { SetPropertyValue<decimal>("TotalPrice", ref fTotalPrice, value); }
        }


       

        bool fIsItemCancelled;
        public bool ItemIsCancelled
        {
            get { return fIsItemCancelled; }
            set { SetPropertyValue<bool>("IsItemCancelled", ref fIsItemCancelled, value); }
        }

        Nullable<int> fPurchaseOrderStockId;
        public Nullable<int> PurchaseOrderStockId
        {
            get { return fPurchaseOrderStockId; }
            set { SetPropertyValue<Nullable<int>>("PurchaseOrderStockId", ref fPurchaseOrderStockId, value); }
        }
        Nullable<int> fPackageId;
        public Nullable<int> PackageId
        {
            get { return fPackageId; }
            set { SetPropertyValue<Nullable<int>>("PackageId", ref fPackageId, value); }
        }
      

        DateTime fReceiptDate;
        public DateTime ReceiptDate
        {
            get { return fReceiptDate; }
            set { SetPropertyValue<DateTime>("ReceiptDate", ref fReceiptDate, value); }
        }
        decimal fQuantityIn;
        public decimal QuantityIn
        {
            get { return fQuantityIn; }
            set { SetPropertyValue<decimal>("QuantityIn", ref fQuantityIn, value); }
        }
     
       
        decimal fUnitCostTaxExcluded;
        public decimal UnitCostTaxExcluded
        {
            get { return fUnitCostTaxExcluded; }
            set { SetPropertyValue<decimal>("UnitCostTaxExcluded", ref fUnitCostTaxExcluded, value); }
        }
        decimal fUnitCostTax;
        public decimal UnitCostTax
        {
            get { return fUnitCostTax; }
            set { SetPropertyValue<decimal>("UnitCostTax", ref fUnitCostTax, value); }
        }

        decimal fUnitCostTaxIncluded;
        public decimal UnitCostTaxIncluded
        {
            get { return fUnitCostTaxIncluded; }
            set { SetPropertyValue<decimal>("UnitCostTaxIncluded", ref fUnitCostTaxIncluded, value); }
        }
        decimal fPackedUnitCostTaxIncluded;
        public decimal PackedUnitCostTaxIncluded
        {
            get { return fPackedUnitCostTaxIncluded; }
            set
            {
                SetPropertyValue<decimal>("PackedUnitCostTaxIncluded", ref fPackedUnitCostTaxIncluded, value);
            }
        }

        decimal fPackedUnitCostTaxExcluded;
        public decimal PackedUnitCostTaxExcluded
        {
            get { return fPackedUnitCostTaxExcluded; }
            set { SetPropertyValue<decimal>("PackedUnitCostTaxExcluded", ref fPackedUnitCostTaxExcluded, value); }
        }

       

        decimal fTotalCostTaxExcluded;
        public decimal TotalCostTaxExcluded
        {
            get { return fTotalCostTaxExcluded; }
            set { SetPropertyValue<decimal>("TotalCostTaxExcluded", ref fTotalCostTaxExcluded, value); }
        }
        decimal fPackedTotalCostTaxExcluded;
        public decimal PackedTotalCostTaxExcluded
        {
            get { return fPackedTotalCostTaxExcluded; }
            set { SetPropertyValue<decimal>("PackedTotalCostTaxExcluded", ref fPackedTotalCostTaxExcluded, value); }
        }
        decimal fVATAmount;
        public decimal VATAmount
        {
            get { return fVATAmount; }
            set { SetPropertyValue<decimal>("VATAmount", ref fVATAmount, value); }
        }

        decimal fTotalCostTaxIncluded;
        public decimal TotalCostTaxIncluded
        {
            get { return fTotalCostTaxIncluded; }
            set { SetPropertyValue<decimal>("TotalCostTaxIncluded", ref fTotalCostTaxIncluded, value); }
        }
        decimal fPackedTotalCostTaxIncluded;
        public decimal PackedTotalCostTaxIncluded
        {
            get { return fPackedTotalCostTaxIncluded; }
            set { SetPropertyValue<decimal>("PackedTotalCostTaxIncluded", ref fPackedTotalCostTaxIncluded, value); }
        }

        int? fInventoryId;
        public int? InventoryId
        {
            get { return fInventoryId; }
            set { SetPropertyValue<int?>("InventoryId", ref fInventoryId, value); }
        }

        bool fIsCancelled;
        public bool IsCancelled
        {
            get { return fIsCancelled; }
            set { SetPropertyValue<bool>("IsCancelled", ref fIsCancelled, value); }
        }

        string fSerialNumbers;
        [Size(SizeAttribute.Unlimited)]
        public string SerialNumbers
        {
            get { return fSerialNumbers; }
            set { SetPropertyValue<string>("SerialNumbers", ref fSerialNumbers, value); }
        }

        decimal fFreightCharge;
        //[ColumnDefaultValue(0)]
        public decimal FreightCharge
        {
            get { return fFreightCharge; }
            set { SetPropertyValue<decimal>("FreightCharge", ref fFreightCharge, value); }
        }

        decimal fFreightOutCharge;
        //[ColumnDefaultValue(0)]
        public decimal FreightOutCharge
        {
            get { return fFreightOutCharge; }
            set { SetPropertyValue<decimal>("FreightOutCharge", ref fFreightOutCharge, value); }
        }

        decimal fDiscount;
        //[ColumnDefaultValue(0)]
        public decimal Discount
        {
            get { return fDiscount; }
            set { SetPropertyValue<decimal>("Discount", ref fDiscount, value); }
        }

        string fDeliveryPlace;
        public string DeliveryPlace
        {
            get { return fDeliveryPlace; }
            set { SetPropertyValue<string>("DeliveryPlace", ref fDeliveryPlace, value); }
        }

        string fRemarks;
        public string Remarks
        {
            get { return fRemarks; }
            set { SetPropertyValue<string>("Remarks", ref fRemarks, value); }
        }

        Nullable<int> fFormulationId;
        public Nullable<int> FormulationId
        {
            get { return fFormulationId; }
            set { SetPropertyValue<Nullable<int>>("FormulationId", ref fFormulationId, value); }
        }

        bool fIsUnitCostTaxIncluded;
        public bool IsUnitCostTaxIncluded
        {
            get { return fIsUnitCostTaxIncluded; }
            set { SetPropertyValue<bool>("IsUnitCostTaxIncluded", ref fIsUnitCostTaxIncluded, value); }
        }

        int? fDeliveryDetailId;
        public int? DeliveryDetailId
        {
            get { return fDeliveryDetailId; }
            set { SetPropertyValue<int?>("DeliveryDetailId", ref fDeliveryDetailId, value); }
        }

        int? fPrepaymentVoucherId;
        public int? PrepaymentVoucherId
        {
            get { return fPrepaymentVoucherId; }
            set { SetPropertyValue<int?>("PrepaymentVoucherId", ref fPrepaymentVoucherId, value); }
        }

        int? fadjustmentVoucherId;
        public int? AdjustmentVoucherId
        {
            get { return fadjustmentVoucherId; }
            set { SetPropertyValue<int?>("AdjustmentVoucherId", ref fadjustmentVoucherId, value); }
        }

        int? fSalesVoucherId;
        public int? SalesVoucherId
        {
            get { return fSalesVoucherId; }
            set { SetPropertyValue<int?>("SalesVoucherId", ref fSalesVoucherId, value); }
        }

        DateTime fExpiryDate;
        public DateTime ExpiryDate
        {
            get { return fExpiryDate; }
            set { SetPropertyValue<DateTime>("ExpiryDate", ref fExpiryDate, value); }
        }

        int? fPurchaseRequestDetailId;
        public int? PurchaseRequestDetailId
        {
            get { return fPurchaseRequestDetailId; }
            set { SetPropertyValue<int?>("PurchaseRequestDetailId", ref fPurchaseRequestDetailId, value); }
        }

        int? fCostCenterId;
        public int? CostCenterId
        {
            get { return fCostCenterId; }
            set { SetPropertyValue<int?>("CostCenterId", ref fCostCenterId, value); }
        }

        int? fAP_VoucherId;
        public int? AP_VoucherId
        {
            get { return fAP_VoucherId; }
            set { SetPropertyValue<int?>("AP_VoucherId", ref fAP_VoucherId, value); }
        }


        public SalesReturnDetail(Session session) : base(session) { }
        public SalesReturnDetail() : base(new Session()) { }
        public override void AfterConstruction() { base.AfterConstruction(); }
    }
    */
    public partial class MeasurementUnit : XPCustomObject
    {
        string fUnitOfMeasure;
        [Key]
        [Size(10)]
        public string UnitOfMeasure
        {
            get { return fUnitOfMeasure; }
            set { SetPropertyValue<string>("UnitOfMeasure", ref fUnitOfMeasure, value); }
        }
        string fAbbrevation;
        [Size(10)]
        public string Abbrevation
        {
            get { return fAbbrevation; }
            set { SetPropertyValue<string>("Abbrevation", ref fAbbrevation, value); }
        }


        bool fIsUoMWeightBased;
        public bool IsUoMWeightBased
        {
            get { return fIsUoMWeightBased; }
            set { SetPropertyValue<bool>("IsUoMWeightBased", ref fIsUoMWeightBased, value); }
        }

        public MeasurementUnit(Session session) : base(session) { }
        public MeasurementUnit() : base(new Session()) { }
        public override void AfterConstruction() { base.AfterConstruction(); }
    }

    public partial class AccountsReceivableTradeLedger : XPCustomObject
    {
        private int _CustomerId;
        private int _AccountId;
        int fAccountsReceivableTradeLedgerId;
        [Key(true)]
        public int AccountsReceivableTradeLedgerId
        {
            get { return fAccountsReceivableTradeLedgerId; }
            set { SetPropertyValue<int>("AccountsReceivableTradeLedgerId", ref fAccountsReceivableTradeLedgerId, value); }
        }
        int fAccountReceivableId;
        public int AccountReceivableId
        {
            get { return fAccountReceivableId; }
            set { SetPropertyValue<int>("AccountReceivableId", ref fAccountReceivableId, value); }
        }


        public int AccountId
        {
            get
            {
                return _AccountId;
            }
            set
            {
                SetPropertyValue("AccountId", ref _AccountId, value);
            }
        }

       


        int? fContactId;
        public int? ContactId
        {
            get { return fContactId; }
            set { SetPropertyValue<int?>("ContactId", ref fContactId, value); }
        }
        int? fCustomerId;
        public int? CustomerId
        {
            get { return fCustomerId; }
            set { SetPropertyValue<int?>("CustomerId", ref fCustomerId, value); }
        }
        int? fClientId;
        public int? ClientId
        {
            get { return fClientId; }
            set { SetPropertyValue<int?>("ClientId", ref fClientId, value); }
        } int? fPersonnelId;
        public int? PersonnelId
        {
            get { return fPersonnelId; }
            set { SetPropertyValue<int?>("PersonnelId", ref fPersonnelId, value); }
        }
        int? fProviderId;
        public int? ProviderId
        {
            get { return fProviderId; }
            set { SetPropertyValue<int?>("ProviderId", ref fProviderId, value); }
        }
        int? fBranchId;
        public int? BranchId
        {
            get { return fBranchId; }
            set { SetPropertyValue<int?>("BranchId", ref fBranchId, value); }
        }
        int? fMemberId;
        public int? MemberId
        {
            get { return fMemberId; }
            set { SetPropertyValue<int?>("MemberId", ref fMemberId, value); }
        }

        int? fSubsidiaryAccountId;
        public int? SubsidiaryAccountId
        {
            get { return fSubsidiaryAccountId; }
            set { SetPropertyValue<int?>("SubsidiaryAccountId", ref fSubsidiaryAccountId, value); }
        }


        Nullable<int> fSalesDetailId;
        public Nullable<int> SalesDetailId
        {
            get { return fSalesDetailId; }
            set { SetPropertyValue<Nullable<int>>("SalesDetailId", ref fSalesDetailId, value); }
        }
        DateTime fTransactionDate;
        public DateTime TransactionDate
        {
            get { return fTransactionDate; }
            set { SetPropertyValue<DateTime>("TransactionDate", ref fTransactionDate, value); }
        }
        decimal fDebit;
        public decimal Debit
        {
            get { return fDebit; }
            set { SetPropertyValue<decimal>("Debit", ref fDebit, value); }
        }
        decimal fCredit;
        public decimal Credit
        {
            get { return fCredit; }
            set { SetPropertyValue<decimal>("Credit", ref fCredit, value); }
        }
        string fRemarks;
        [Size(50)]
        public string Remarks
        {
            get { return fRemarks; }
            set { SetPropertyValue<string>("Remarks", ref fRemarks, value); }
        }
        Nullable<int> fCollectorId;
        public Nullable<int> CollectorId
        {
            get { return fCollectorId; }
            set { SetPropertyValue<Nullable<int>>("CollectorId", ref fCollectorId, value); }
        }

        int? fVoucherDetailId;
        public int? VoucherDetailId
        {
            get { return fVoucherDetailId; }
            set { SetPropertyValue<int?>("VoucherDetailId", ref fVoucherDetailId, value); }
        }

        int? fDepartmentId;
        public int? DepartmentId
        {
            get { return fDepartmentId; }
            set { SetPropertyValue<int?>("DepartmentId", ref fDepartmentId, value); }
        }

        int? fDivisionId;
        public int? DivisionId
        {
            get { return fDivisionId; }
            set { SetPropertyValue<int?>("DivisionId", ref fDivisionId, value); }
        }
        int? fSectionId;
        public int? SectionId
        {
            get { return fSectionId; }
            set { SetPropertyValue<int?>("SectionId", ref fSectionId, value); }
        }

        public AccountsReceivableTradeLedger(Session session) : base(session) { }
        public AccountsReceivableTradeLedger() : base(new Session()) { }
        public override void AfterConstruction() { base.AfterConstruction(); }
    }
    public partial class AccountsPayableTradeLedger : XPCustomObject
    {
        private string _ReferenceDoc;
        private int _VoucherId;
        private int _DocumentId;
        private int _ProviderId;
        private int _AccountId;
        int fAccountsPayableTradeLedgerId;
        [Key(true)]
        public int AccountsPayableTradeLedgerId
        {
            get { return fAccountsPayableTradeLedgerId; }
            set { SetPropertyValue<int>("AccountsPayableTradeLedgerId", ref fAccountsPayableTradeLedgerId, value); }
        }
        int fAccountPayableId;
        public int AccountPayableId
        {
            get { return fAccountPayableId; }
            set { SetPropertyValue<int>("AccountPayableId", ref fAccountPayableId, value); }
        }


        public int AccountId
        {
            get
            {
                return _AccountId;
            }
            set
            {
                SetPropertyValue("AccountId", ref _AccountId, value);
            }
        }

        int? fVoucherDetailId;
        public int? VoucherDetailId
        {
            get { return fVoucherDetailId; }
            set { SetPropertyValue<int?>("VoucherDetailId", ref fVoucherDetailId, value); }
        }

        int? fContactId;
        public int? ContactId
        {
            get { return fContactId; }
            set { SetPropertyValue<int?>("ContactId", ref fContactId, value); }
        }
        int? fCustomerId;
        public int? CustomerId
        {
            get { return fCustomerId; }
            set { SetPropertyValue<int?>("CustomerId", ref fCustomerId, value); }
        }
        int? fPersonnelId;
        public int? PersonnelId
        {
            get { return fPersonnelId; }
            set { SetPropertyValue<int?>("PersonnelId", ref fPersonnelId, value); }
        }
        int? fProviderId;
        public int? ProviderId
        {
            get { return fProviderId; }
            set { SetPropertyValue<int?>("ProviderId", ref fProviderId, value); }
        }
        int? fBranchId;
        public int? BranchId
        {
            get { return fBranchId; }
            set { SetPropertyValue<int?>("BranchId", ref fBranchId, value); }
        }
        int? fMemberId;
        public int? MemberId
        {
            get { return fMemberId; }
            set { SetPropertyValue<int?>("MemberId", ref fMemberId, value); }
        }

        int? fSubsidiaryAccountId;
        public int? SubsidiaryAccountId
        {
            get { return fSubsidiaryAccountId; }
            set { SetPropertyValue<int?>("SubsidiaryAccountId", ref fSubsidiaryAccountId, value); }
        }

        int? fClientId;
        public int? ClientId
        {
            get { return fClientId; }
            set { SetPropertyValue<int?>("ClientId", ref fClientId, value); }
        }

        DateTime fTransactionDate;
        public DateTime TransactionDate
        {
            get { return fTransactionDate; }
            set { SetPropertyValue<DateTime>("TransactionDate", ref fTransactionDate, value); }
        }
        decimal fDebit;
        public decimal Debit
        {
            get { return fDebit; }
            set { SetPropertyValue<decimal>("Debit", ref fDebit, value); }
        }
        decimal fCredit;
        public decimal Credit
        {
            get { return fCredit; }
            set { SetPropertyValue<decimal>("Credit", ref fCredit, value); }
        }
        string fRemarks;
        [Size(50)]
        public string Remarks
        {
            get { return fRemarks; }
            set { SetPropertyValue<string>("Remarks", ref fRemarks, value); }
        }

        public int DocumentId
        {
            get
            {
                return _DocumentId;
            }
            set
            {
                SetPropertyValue("DocumentId", ref _DocumentId, value);
            }
        }


        public int VoucherId
        {
            get
            {
                return _VoucherId;
            }
            set
            {
                SetPropertyValue("VoucherId", ref _VoucherId, value);
            }
        }


        public string ReferenceDoc
        {
            get
            {
                return _ReferenceDoc;
            }
            set
            {
                SetPropertyValue("ReferenceDoc", ref _ReferenceDoc, value);
            }
        }

        int? fDepartmentId;
        public int? DepartmentId
        {
            get { return fDepartmentId; }
            set { SetPropertyValue<int?>("DepartmentId", ref fDepartmentId, value); }
        }

        int? fDivisionId;
        public int? DivisionId
        {
            get { return fDivisionId; }
            set { SetPropertyValue<int?>("DivisionId", ref fDivisionId, value); }
        }
        int? fSectionId;
        public int? SectionId
        {
            get { return fSectionId; }
            set { SetPropertyValue<int?>("SectionId", ref fSectionId, value); }
        }


        public AccountsPayableTradeLedger(Session session) : base(session) { }
        public AccountsPayableTradeLedger() : base(new Session()) { }
        public override void AfterConstruction() { base.AfterConstruction(); }
    }

    public partial class AccountsPayableNonTradeLedger : XPCustomObject
    {
        private int _AccountId;
        int fAccountsPayableTradeLedgerId;
        [Key(true)]
        public int AccountsPayableNonTradeLedgerId
        {
            get { return fAccountsPayableTradeLedgerId; }
            set { SetPropertyValue<int>("AccountsPayableNonTradeLedgerId", ref fAccountsPayableTradeLedgerId, value); }
        }
        int fAccountsPayableId;
        public int AccountsPayableNonTradeId
        {
            get { return fAccountsPayableId; }
            set { SetPropertyValue<int>("AccountsPayableNonTradeId", ref fAccountsPayableId, value); }
        }


        public int AccountId
        {
            get
            {
                return _AccountId;
            }
            set
            {
                SetPropertyValue("AccountId", ref _AccountId, value);
            }
        }

        int? fVoucherDetailId;
        public int? VoucherDetailId
        {
            get { return fVoucherDetailId; }
            set { SetPropertyValue<int?>("VoucherDetailId", ref fVoucherDetailId, value); }
        }

        int? fContactId;
        public int? ContactId
        {
            get { return fContactId; }
            set { SetPropertyValue<int?>("ContactId", ref fContactId, value); }
        }
        int? fCustomerId;
        public int? CustomerId
        {
            get { return fCustomerId; }
            set { SetPropertyValue<int?>("CustomerId", ref fCustomerId, value); }
        }
        int? fSubsidiaryAccountId;
        public int? SubsidiaryAccountId
        {
            get { return fSubsidiaryAccountId; }
            set { SetPropertyValue<int?>("SubsidiaryAccountId", ref fSubsidiaryAccountId, value); }
        }
        int? fClientId;
        public int? ClientId
        {
            get { return fClientId; }
            set { SetPropertyValue<int?>("ClientId", ref fClientId, value); }
        } int? fPersonnelId;
        public int? PersonnelId
        {
            get { return fPersonnelId; }
            set { SetPropertyValue<int?>("PersonnelId", ref fPersonnelId, value); }
        }
        int? fProviderId;
        public int? ProviderId
        {
            get { return fProviderId; }
            set { SetPropertyValue<int?>("ProviderId", ref fProviderId, value); }
        }
        int? fBranchId;
        public int? BranchId
        {
            get { return fBranchId; }
            set { SetPropertyValue<int?>("BranchId", ref fBranchId, value); }
        }
        int? fMemberId;
        public int? MemberId
        {
            get { return fMemberId; }
            set { SetPropertyValue<int?>("MemberId", ref fMemberId, value); }
        }




        DateTime fTransactionDate;
        public DateTime TransactionDate
        {
            get { return fTransactionDate; }
            set { SetPropertyValue<DateTime>("TransactionDate", ref fTransactionDate, value); }
        }
        decimal fDebit;
        public decimal Debit
        {
            get { return fDebit; }
            set { SetPropertyValue<decimal>("Debit", ref fDebit, value); }
        }
        decimal fCredit;
        public decimal Credit
        {
            get { return fCredit; }
            set { SetPropertyValue<decimal>("Credit", ref fCredit, value); }
        }
        string fRemarks;
        [Size(50)]
        public string Remarks
        {
            get { return fRemarks; }
            set { SetPropertyValue<string>("Remarks", ref fRemarks, value); }
        }
        public AccountsPayableNonTradeLedger(Session session) : base(session) { }
        public AccountsPayableNonTradeLedger() : base(new Session()) { }
        public override void AfterConstruction() { base.AfterConstruction(); }
    }


    public partial class CityTown : XPCustomObject
    {
        string fCityTownName;
        [Size(50)]
        public string CityTownName
        {
            get { return fCityTownName; }
            set { SetPropertyValue<string>("CityTownName", ref fCityTownName, value); }
        }
        int fCityTownID;
        [Key(true)]
        public int CityTownID
        {
            get { return fCityTownID; }
            set { SetPropertyValue<int>("CityTownID", ref fCityTownID, value); }
        }
        int? fProvinceID;
        public int? ProvinceID
        {
            get { return fProvinceID; }
            set { SetPropertyValue<int?>("ProvinceID", ref fProvinceID, value); }
        }
        string fZipCode;
        [Size(5)]
        public string ZipCode
        {
            get { return fZipCode; }
            set { SetPropertyValue<string>("ZipCode", ref fZipCode, value); }
        }
        bool fIsTown;
        public bool IsTown
        {
            get { return fIsTown; }
            set { SetPropertyValue<bool>("IsTown", ref fIsTown, value); }
        }
        public CityTown(Session session) : base(session) { }
        public CityTown() : base(new Session()) { }
        public override void AfterConstruction() { base.AfterConstruction(); }
    }

    public partial class CashReceipt : XPCustomObject
    {
        private int _VoucherId;
        int fCashReceiptId;
        [Key(true)]
        public int CashReceiptId
        {
            get { return fCashReceiptId; }
            set { SetPropertyValue<int>("CashReceiptId", ref fCashReceiptId, value); }
        }


        public int VoucherId
        {
            get
            {
                return _VoucherId;
            }
            set
            {
                SetPropertyValue("VoucherId", ref _VoucherId, value);
            }
        }

        Nullable<int> fDocumentId;
        public Nullable<int> DocumentId
        {
            get { return fDocumentId; }
            set { SetPropertyValue<Nullable<int>>("DocumentId", ref fDocumentId, value); }
        }
        DateTime fTransactionDate;
        public DateTime TransactionDate
        {
            get { return fTransactionDate; }
            set { SetPropertyValue<DateTime>("TransactionDate", ref fTransactionDate, value); }
        }
        Nullable<int> fCustomerId;
        public Nullable<int> CustomerId
        {
            get { return fCustomerId; }
            set { SetPropertyValue<Nullable<int>>("CustomerId", ref fCustomerId, value); }
        }
        string fPayor;
        [Size(50)]
        public string Payor
        {
            get { return fPayor; }
            set { SetPropertyValue<string>("Payor", ref fPayor, value); }
        }
        decimal fAmount;
        public decimal Amount
        {
            get { return fAmount; }
            set { SetPropertyValue<decimal>("Amount", ref fAmount, value); }
        }
        decimal fAmountTendered;
        public decimal AmountTendered
        {
            get { return fAmountTendered; }
            set { SetPropertyValue<decimal>("AmountTendered", ref fAmountTendered, value); }
        }
        decimal fChangeAmount;
        public decimal ChangeAmount
        {
            get { return fChangeAmount; }
            set { SetPropertyValue<decimal>("ChangeAmount", ref fChangeAmount, value); }
        }
        string fCashType;
        [Size(10)]
        public string CashType
        {
            get { return fCashType; }
            set { SetPropertyValue<string>("CashType", ref fCashType, value); }
        }
        int? fContactId;
        public int? ContactId
        {
            get { return fContactId; }
            set { SetPropertyValue<int?>("ContactId", ref fContactId, value); }
        }
        int? fClientId;
        public int? ClientId
        {
            get { return fClientId; }
            set { SetPropertyValue<int?>("ClientId", ref fClientId, value); }
        }

        int? fProviderId;
        public int? ProviderId
        {
            get { return fProviderId; }
            set { SetPropertyValue<int?>("ProviderId", ref fProviderId, value); }
        }

        int? fSubsidiaryAccountId;
        public int? SubsidiaryAccountId
        {
            get { return fSubsidiaryAccountId; }
            set { SetPropertyValue<int?>("SubsidiaryAccountId", ref fSubsidiaryAccountId, value); }
        }

        int? fPersonnelId;
        public int? PersonnelId
        {
            get { return fPersonnelId; }
            set { SetPropertyValue<int?>("PersonnelId", ref fPersonnelId, value); }
        }

        int? fMemberId;
        public int? MemberId
        {
            get { return fMemberId; }
            set { SetPropertyValue<int?>("MemberId", ref fMemberId, value); }
        }

        int? fBranchId;
        public int? BranchId
        {
            get { return fBranchId; }
            set { SetPropertyValue<int?>("BranchId", ref fBranchId, value); }
        }


        DateTime fEncodeDate;
        public DateTime EncodeDate
        {
            get { return fEncodeDate; }
            set { SetPropertyValue<DateTime>("EncodeDate", ref fEncodeDate, value); }
        }
        int fCashReceivedBy;
        public int CashReceivedBy
        {
            get { return fCashReceivedBy; }
            set { SetPropertyValue<int>("CashReceivedBy", ref fCashReceivedBy, value); }
        }
        bool fIsCancelled;
        public bool IsCancelled
        {
            get { return fIsCancelled; }
            set { SetPropertyValue<bool>("IsCancelled", ref fIsCancelled, value); }
        }

        int? fCostCenterId;
        public int? CostCenterId
        {
            get { return fCostCenterId; }
            set { SetPropertyValue<int?>("CostCenterId", ref fCostCenterId, value); }
        }

        bool fIsRecordedToCashRegister;
        public bool IsRecordedToCashRegister
        {
            get { return fIsRecordedToCashRegister; }
            set { SetPropertyValue<bool>("IsRecordedToCashRegister", ref fIsRecordedToCashRegister, value); }
        }

        int? fDepartmentId;
        public int? DepartmentId
        {
            get { return fDepartmentId; }
            set { SetPropertyValue<int?>("DepartmentId", ref fDepartmentId, value); }
        }

        int? fDivisionId;
        public int? DivisionId
        {
            get { return fDivisionId; }
            set { SetPropertyValue<int?>("DivisionId", ref fDivisionId, value); }
        }
        int? fSectionId;
        public int? SectionId
        {
            get { return fSectionId; }
            set { SetPropertyValue<int?>("SectionId", ref fSectionId, value); }
        }

        public CashReceipt(Session session) : base(session) { }
        public CashReceipt() : base(new Session()) { }
        public override void AfterConstruction() { base.AfterConstruction(); }
    }

    public partial class DepositedItem : XPCustomObject
    {
        int fItemDepositId;
        [Key(true)]
        public int ItemDepositId
        {
            get { return fItemDepositId; }
            set { SetPropertyValue<int>("ItemDepositId", ref fItemDepositId, value); }
        }
        SalesDetail fSalesTransactionDetaildId;
        public SalesDetail SalesTransactionDetaildId
        {
            get { return fSalesTransactionDetaildId; }
            set { SetPropertyValue<SalesDetail>("SalesTransactionDetaildId", ref fSalesTransactionDetaildId, value); }
        }
        AccountsReceivableTrade fAccountsReceivableId;
        public AccountsReceivableTrade AccountsReceivableId
        {
            get { return fAccountsReceivableId; }
            set { SetPropertyValue<AccountsReceivableTrade>("AccountsReceivableId", ref fAccountsReceivableId, value); }
        }
        int fItemReceivedBy;
        public int ItemReceivedBy
        {
            get { return fItemReceivedBy; }
            set { SetPropertyValue<int>("ItemReceivedBy", ref fItemReceivedBy, value); }
        }
        DateTime fDueDate;
        public DateTime DueDate
        {
            get { return fDueDate; }
            set { SetPropertyValue<DateTime>("DueDate", ref fDueDate, value); }
        }
        bool fIsRedeemed;
        public bool IsRedeemed
        {
            get { return fIsRedeemed; }
            set { SetPropertyValue<bool>("IsRedeemed", ref fIsRedeemed, value); }
        }
        DateTime fDateDeposited;
        public DateTime DateDeposited
        {
            get { return fDateDeposited; }
            set { SetPropertyValue<DateTime>("DateDeposited", ref fDateDeposited, value); }
        }
        DateTime fRedemptionDate;
        public DateTime RedemptionDate
        {
            get { return fRedemptionDate; }
            set { SetPropertyValue<DateTime>("RedemptionDate", ref fRedemptionDate, value); }
        }

        public DepositedItem(Session session) : base(session) { }
        public DepositedItem() : base(new Session()) { }
        public override void AfterConstruction() { base.AfterConstruction(); }
    }

    public partial class DeliveryDetail : XPCustomObject
    {
        int fDeliveryDetailId;
        [Key(true)]
        public int DeliveryDetailId
        {
            get { return fDeliveryDetailId; }
            set { SetPropertyValue<int>("DeliveryDetailId", ref fDeliveryDetailId, value); }
        }
        int fDeliveryId;
        public int DeliveryId
        {
            get { return fDeliveryId; }
            set { SetPropertyValue<int>("DeliveryId", ref fDeliveryId, value); }
        }
        int fStockId;
        public int StockId
        {
            get { return fStockId; }
            set { SetPropertyValue<int>("StockId", ref fStockId, value); }
        }
        int? fPackageId;
        public int? PackageId
        {
            get { return fPackageId; }
            set { SetPropertyValue<int?>("PackageId", ref fPackageId, value); }
        }
        decimal fQuantity;
        public decimal Quantity
        {
            get { return fQuantity; }
            set { SetPropertyValue<decimal>("Quantity", ref fQuantity, value); }
        }
        string fUnitOfMeasure;
        [Size(10)]
        public string UnitOfMeasure
        {
            get { return fUnitOfMeasure; }
            set { SetPropertyValue<string>("UnitOfMeasure", ref fUnitOfMeasure, value); }
        }
        decimal fTotalAmount;
        public decimal TotalAmount
        {
            get { return fTotalAmount; }
            set { SetPropertyValue<decimal>("TotalAmount", ref fTotalAmount, value); }
        }

        decimal? fRetailPrice;
        public decimal? RetailPrice
        {
            get { return fRetailPrice; }
            set { SetPropertyValue<decimal?>("RetailPrice", ref fRetailPrice, value); }
        }

        decimal? fUnitPriceDiscount;
        public decimal? UnitPriceDiscount
        {
            get { return fUnitPriceDiscount; }
            set { SetPropertyValue<decimal?>("UnitPriceDiscount", ref fUnitPriceDiscount, value); }
        }

        decimal fUnitPrice;
        public decimal UnitPrice
        {
            get { return fUnitPrice; }
            set { SetPropertyValue<decimal>("UnitPrice", ref fUnitPrice, value); }
        }
        decimal fUnitCost;
        public decimal UnitCost
        {
            get { return fUnitCost; }
            set { SetPropertyValue<decimal>("UnitCost", ref fUnitCost, value); }
        }
        int fStockInventoryId;
        public int StockInventoryId
        {
            get { return fStockInventoryId; }
            set { SetPropertyValue<int>("StockInventoryId", ref fStockInventoryId, value); }
        }
        int fInventoryId;
        public int InventoryId
        {
            get { return fInventoryId; }
            set { SetPropertyValue<int>("InventoryId", ref fInventoryId, value); }
        }
        decimal fOnHand;
        public decimal OnHand
        {
            get { return fOnHand; }
            set { SetPropertyValue<decimal>("OnHand", ref fOnHand, value); }
        }
        decimal fQtyRqstd;
        public decimal QtyRqstd
        {
            get { return fQtyRqstd; }
            set { SetPropertyValue<decimal>("QtyRqstd", ref fQtyRqstd, value); }
        }
        string fSerialNumbers;
        [Size(SizeAttribute.Unlimited)]
        public string SerialNumbers
        {
            get { return fSerialNumbers; }
            set { SetPropertyValue<string>("SerialNumbers", ref fSerialNumbers, value); }
        }
        int? fStockMovementId;
        public int? StockMovementId
        {
            get { return fStockMovementId; }
            set { SetPropertyValue<int?>("StockMovementId", ref fStockMovementId, value); }
        }
        int? fStockReceiptDetailId;
        public int? StockReceiptDetailId
        {
            get { return fStockReceiptDetailId; }
            set { SetPropertyValue<int?>("StockReceiptDetailId", ref fStockReceiptDetailId, value); }
        }

        decimal? fTotalCost;
        public decimal? TotalCost
        {
            get { return fTotalCost; }
            set { SetPropertyValue<decimal?>("TotalCost", ref fTotalCost, value); }
        }
        decimal? fUnitCostTaxIncluded;
        public decimal? UnitCostTaxIncluded
        {
            get { return fUnitCostTaxIncluded; }
            set { SetPropertyValue<decimal?>("UnitCostTaxIncluded", ref fUnitCostTaxIncluded, value); }
        }
        decimal? fUnitCostTaxExcluded;
        public decimal? UnitCostTaxExcluded
        {
            get { return fUnitCostTaxExcluded; }
            set { SetPropertyValue<decimal?>("UnitCostTaxExcluded", ref fUnitCostTaxExcluded, value); }
        }
        decimal? fTotalCostTaxExcluded;
        public decimal? TotalCostTaxExcluded
        {
            get { return fTotalCostTaxExcluded; }
            set { SetPropertyValue<decimal?>("TotalCostTaxExcluded", ref fTotalCostTaxExcluded, value); }
        }
        decimal? fTotalCostTaxIncluded;
        public decimal? TotalCostTaxIncluded
        {
            get { return fTotalCostTaxIncluded; }
            set { SetPropertyValue<decimal?>("TotalCostTaxIncluded", ref fTotalCostTaxIncluded, value); }
        }
        decimal? fUnitPriceTaxIncluded;
        public decimal? UnitPriceTaxIncluded
        {
            get { return fUnitPriceTaxIncluded; }
            set { SetPropertyValue<decimal?>("UnitPriceTaxIncluded", ref fUnitPriceTaxIncluded, value); }
        }
        decimal? fUnitPriceTaxExcluded;
        public decimal? UnitPriceTaxExcluded
        {
            get { return fUnitPriceTaxExcluded; }
            set { SetPropertyValue<decimal?>("UnitPriceTaxExcluded", ref fUnitPriceTaxExcluded, value); }
        }
        decimal? fTotalPriceTaxIncluded;
        public decimal? TotalPriceTaxIncluded
        {
            get { return fTotalPriceTaxIncluded; }
            set { SetPropertyValue<decimal?>("TotalPriceTaxIncluded", ref fTotalPriceTaxIncluded, value); }
        }
        decimal? fTotalPriceTaxExcluded;
        public decimal? TotalPriceTaxExcluded
        {
            get { return fTotalPriceTaxExcluded; }
            set { SetPropertyValue<decimal?>("TotalPriceTaxExcluded", ref fTotalPriceTaxExcluded, value); }
        }

        decimal? fDiscount;
        public decimal? Discount
        {
            get { return fDiscount; }
            set { SetPropertyValue<decimal?>("Discount", ref fDiscount, value); }
        }

        decimal? fFreightUnitCost;
        public decimal? FreightUnitCost
        {
            get { return fFreightUnitCost; }
            set { SetPropertyValue<decimal?>("FreightUnitCost", ref fFreightUnitCost, value); }
        }

        decimal? fFreightTotalCost;
        public decimal? FreightTotalCost
        {
            get { return fFreightTotalCost; }
            set { SetPropertyValue<decimal?>("FreightTotalCost", ref fFreightTotalCost, value); }
        }

        int? fWarehouseInventoryId;
        public int? WarehouseInventoryId
        {
            get { return fWarehouseInventoryId; }
            set { SetPropertyValue<int?>("WarehouseInventoryId", ref fWarehouseInventoryId, value); }
        }

        private bool _IsItemCancelled;

        public bool IsItemCancelled
        {
            get
            {
                return _IsItemCancelled;
            }
            set
            {
                SetPropertyValue("IsItemCancelled", ref _IsItemCancelled, value);
            }
        }

        bool fIsFreightCostEstimated;
        public bool IsFreightCostEstimated
        {
            get { return fIsFreightCostEstimated; }
            set { SetPropertyValue<bool>("IsFreightCostEstimated", ref fIsFreightCostEstimated, value); }
        }

        DateTime fExpiryDate;
        public DateTime ExpiryDate
        {
            get { return fExpiryDate; }
            set { SetPropertyValue<DateTime>("ExpiryDate", ref fExpiryDate, value); }
        }

        bool fIsTaxIncluded;
        public bool IsTaxIncluded
        {
            get { return fIsTaxIncluded; }
            set { SetPropertyValue<bool>("IsTaxIncluded", ref fIsTaxIncluded, value); }
        }
        bool fUnitPriceIsTaxIncluded;
        public bool UnitPriceIsTaxIncluded
        {
            get { return fUnitPriceIsTaxIncluded; }
            set { SetPropertyValue<bool>("UnitPriceIsTaxIncluded", ref fUnitPriceIsTaxIncluded, value); }
        }
        bool fIsZeroRate;
        public bool IsZeroRate
        {
            get { return fIsZeroRate; }
            set { SetPropertyValue<bool>("IsZeroRate", ref fIsZeroRate, value); }
        }


        int? fPurchaseRequestDetailId;
        public int? PurchaseRequestDetailId
        {
            get { return fPurchaseRequestDetailId; }
            set { SetPropertyValue<int?>("PurchaseRequestDetailId", ref fPurchaseRequestDetailId, value); }
        }

        int? fCostCenterId;
        public int? CostCenterId
        {
            get { return fCostCenterId; }
            set { SetPropertyValue<int?>("CostCenterId", ref fCostCenterId, value); }
        }

        int? fSalesReturnDetailId;
          public int? SalesReturnDetailId
        {
            get { return fSalesReturnDetailId; }
            set { SetPropertyValue<int?>("SalesReturnDetailId", ref fSalesReturnDetailId, value); }
        }

        int? fPurchaseReturnDetailId;
        public int? PurchaseReturnDetailId
        {
            get { return fPurchaseReturnDetailId; }
            set { SetPropertyValue<int?>("PurchaseReturnDetailId", ref fPurchaseReturnDetailId, value); }
        }

        int? fStockBeginningBalanceDetailId;
        public int? StockBeginningBalanceDetailId
        {
            get { return fStockBeginningBalanceDetailId; }
            set { SetPropertyValue<int?>("StockBeginningBalanceDetailId", ref fStockBeginningBalanceDetailId, value); }
        }

        public DeliveryDetail(Session session) : base(session) { }
        public DeliveryDetail() : base(new Session()) { }
        public override void AfterConstruction() { base.AfterConstruction(); }
    }

    public partial class StockRequestDetail : XPCustomObject
    {
        int fStockRequestDetailId;
        [Key(true)]
        public int StockRequestDetailId
        {
            get { return fStockRequestDetailId; }
            set { SetPropertyValue<int>("StockRequestDetailId", ref fStockRequestDetailId, value); }
        }
        StockRequest fStockRequestId;
        public StockRequest StockRequestId
        {
            get { return fStockRequestId; }
            set { SetPropertyValue<StockRequest>("StockRequestId", ref fStockRequestId, value); }
        }
        Stock fStockId;
        public Stock StockId
        {
            get { return fStockId; }
            set { SetPropertyValue<Stock>("StockId", ref fStockId, value); }
        }

        int fInventoryId;
        public int InventoryId
        {
            get { return fInventoryId; }
            set { SetPropertyValue<int>("InventoryId", ref fInventoryId, value); }
        }

        Package fPackageId;
        public Package PackageId
        {
            get { return fPackageId; }
            set { SetPropertyValue<Package>("PackageId", ref fPackageId, value); }
        }

        decimal fOnHand;
        public decimal OnHand
        {
            get { return fOnHand; }
            set { SetPropertyValue<decimal>("OnHand", ref fOnHand, value); }
        }

        decimal fQtyRqstd;
        public decimal QtyRqstd
        {
            get { return fQtyRqstd; }
            set { SetPropertyValue<decimal>("QtyRqstd", ref fQtyRqstd, value); }
        }
        decimal fQuantity;
        public decimal Quantity
        {
            get { return fQuantity; }
            set { SetPropertyValue<decimal>("Quantity", ref fQuantity, value); }
        } string fUnitOfMeasure;
        [Size(10)]
        public string UnitOfMeasure
        {
            get { return fUnitOfMeasure; }
            set { SetPropertyValue<string>("UnitOfMeasure", ref fUnitOfMeasure, value); }
        }
        decimal fUnitCost;
        public decimal UnitCost
        {
            get { return fUnitCost; }
            set { SetPropertyValue<decimal>("UnitCost", ref fUnitCost, value); }
        }
        decimal fUnitPrice;
        public decimal UnitPrice
        {
            get { return fUnitPrice; }
            set { SetPropertyValue<decimal>("UnitPrice", ref fUnitPrice, value); }
        }
        decimal fTotalAmount;
        public decimal TotalAmount
        {
            get { return fTotalAmount; }
            set { SetPropertyValue<decimal>("TotalAmount", ref fTotalAmount, value); }
        }

        int? fCostCenterId;
        public int? CostCenterId
        {
            get { return fCostCenterId; }
            set { SetPropertyValue<int?>("CostCenterId", ref fCostCenterId, value); }
        }

        public StockRequestDetail(Session session) : base(session) { }
        public StockRequestDetail() : base(new Session()) { }
        public override void AfterConstruction() { base.AfterConstruction(); }

    }


    public partial class JournalHeaderArchive : XPCustomObject
    {
        int fJournalHeaderId;
        [Key]
        public int JournalHeaderId
        {
            get { return fJournalHeaderId; }
            set { SetPropertyValue<int>("JournalHeaderId", ref fJournalHeaderId, value); }
        }
        int fDocumentId;
        public int DocumentId
        {
            get { return fDocumentId; }
            set { SetPropertyValue<int>("DocumentId", ref fDocumentId, value); }
        }
        DateTime fTransactionDate;
        public DateTime TransactionDate
        {
            get { return fTransactionDate; }
            set { SetPropertyValue<DateTime>("TransactionDate", ref fTransactionDate, value); }
        }
        string fName;
        [Size(50)]
        public string Name
        {
            get { return fName; }
            set { SetPropertyValue<string>("Name", ref fName, value); }
        }
        int fVoucherId;
        public int VoucherId
        {
            get { return fVoucherId; }
            set { SetPropertyValue<int>("VoucherId", ref fVoucherId, value); }
        }
        bool fIsCancelled;
        public bool IsCancelled
        {
            get { return fIsCancelled; }
            set { SetPropertyValue<bool>("IsCancelled", ref fIsCancelled, value); }
        }
        int fTransactionId;
        public int TransactionId
        {
            get { return fTransactionId; }
            set { SetPropertyValue<int>("TransactionId", ref fTransactionId, value); }
        }
        public JournalHeaderArchive(Session session) : base(session) { }
        public JournalHeaderArchive() : base(new Session()) { }
        public override void AfterConstruction() { base.AfterConstruction(); }
    }

    public partial class StockClassUnitOfMeasure : XPCustomObject
    {
        int fStockClassUOMId;
        [Key(true)]
        public int StockClassUOMId
        {
            get { return fStockClassUOMId; }
            set { SetPropertyValue<int>("StockClassUOMId", ref fStockClassUOMId, value); }
        }
        int fStockClassId;
        public int StockClassId
        {
            get { return fStockClassId; }
            set { SetPropertyValue<int>("StockClassId", ref fStockClassId, value); }
        }
        string fUnitOfMeasure;
        [Size(10)]
        public string UnitOfMeasure
        {
            get { return fUnitOfMeasure; }
            set { SetPropertyValue<string>("UnitOfMeasure", ref fUnitOfMeasure, value); }
        }
        public StockClassUnitOfMeasure(Session session) : base(session) { }
        public StockClassUnitOfMeasure() : base(new Session()) { }
        public override void AfterConstruction() { base.AfterConstruction(); }
    }

    public partial class StockGenericName : XPCustomObject
    {
        int fStockGenericId;
        [Key(true)]
        public int StockGenericId
        {
            get { return fStockGenericId; }
            set { SetPropertyValue<int>("StockGenericId", ref fStockGenericId, value); }
        }
        string fGenericName;
        [Size(50)]
        public string GenericName
        {
            get { return fGenericName; }
            set { SetPropertyValue<string>("GenericName", ref fGenericName, value); }
        }
        public StockGenericName(Session session) : base(session) { }
        public StockGenericName() : base(new Session()) { }
        public override void AfterConstruction() { base.AfterConstruction(); }
    }

    public partial class TrialBalanceHeader : XPCustomObject
    {
        private int _AccountingPeriodId;
        int fTrialBalanceId;
        [Key(true)]
        public int TrialBalanceId
        {
            get { return fTrialBalanceId; }
            set { SetPropertyValue<int>("TrialBalanceId", ref fTrialBalanceId, value); }
        }
        int fDocumentId;


        public int AccountingPeriodId
        {
            get
            {
                return _AccountingPeriodId;
            }
            set
            {
                SetPropertyValue("AccountingPeriodId", ref _AccountingPeriodId, value);
            }
        }
        public int DocumentId
        {
            get { return fDocumentId; }
            set { SetPropertyValue<int>("DocumentId", ref fDocumentId, value); }
        }

        DateTime fStartDate;
        public DateTime StartDate
        {
            get { return fStartDate; }
            set { SetPropertyValue<DateTime>("StartDate", ref fStartDate, value); }
        }
        DateTime fEndDate;
        public DateTime EndDate
        {
            get { return fEndDate; }
            set { SetPropertyValue<DateTime>("EndDate", ref fEndDate, value); }
        }
        decimal fDebitTotal;
        public decimal DebitTotal
        {
            get { return fDebitTotal; }
            set { SetPropertyValue<decimal>("DebitTotal", ref fDebitTotal, value); }
        }
        decimal fCreditTotal;
        public decimal CreditTotal
        {
            get { return fCreditTotal; }
            set { SetPropertyValue<decimal>("CreditTotal", ref fCreditTotal, value); }
        }
        bool fIsActive;
        public bool IsActive
        {
            get { return fIsActive; }
            set { SetPropertyValue<bool>("IsActive", ref fIsActive, value); }
        }
        int fTransactionId;
        public int TransactionId
        {
            get { return fTransactionId; }
            set { SetPropertyValue<int>("TransactionId", ref fTransactionId, value); }
        }
        public TrialBalanceHeader(Session session) : base(session) { }
        public TrialBalanceHeader() : base(new Session()) { }
        public override void AfterConstruction() { base.AfterConstruction(); }
    }

    public partial class MakeType : XPCustomObject
    {
        string fStockMakeType;
        [Key]
        [Size(10)]
        public string StockMakeType
        {
            get { return fStockMakeType; }
            set { SetPropertyValue<string>("StockMakeType", ref fStockMakeType, value); }
        }
        public MakeType(Session session) : base(session) { }
        public MakeType() : base(new Session()) { }
        public override void AfterConstruction() { base.AfterConstruction(); }
    }

    public partial class Provider : XPCustomObject
    {
        private bool _IsActive;
        private Nullable<int> _LastProviderLedgerId;
        int fProviderId;
        [Key(true)]
        public int ProviderId
        {
            get { return fProviderId; }
            set { SetPropertyValue<int>("ProviderId", ref fProviderId, value); }
        }
        string fProviderType;
        public string ProviderType
        {
            get { return fProviderType; }
            set { SetPropertyValue<string>("ProviderType", ref fProviderType, value); }
        }
        string fProviderName;
        [Size(75)]
        public string ProviderName
        {
            get { return fProviderName; }
            set { SetPropertyValue<string>("ProviderName", ref fProviderName, value); }
        }

        string fBusinessStyle;
        [Size(100)]
        public string BusinessStyle
        {
            get { return fBusinessStyle; }
            set { SetPropertyValue<string>("BusinessStyle", ref fBusinessStyle, value); }
        }

        string fShortName;
        [Size(25)]
        public string ShortName
        {
            get { return fShortName; }
            set { SetPropertyValue<string>("ShortName", ref fShortName, value); }
        }

        string fNickName;
        [Size(25)]
        public string NickName
        {
            get { return fNickName; }
            set { SetPropertyValue<string>("NickName", ref fNickName, value); }
        }

        string fLastName;
        [Size(50)]
        public string LastName
        {
            get { return fLastName; }
            set { SetPropertyValue<string>("LastName", ref fLastName, value); }
        }
        string fFirstName;
        [Size(50)]
        public string FirstName
        {
            get { return fFirstName; }
            set { SetPropertyValue<string>("FirstName", ref fFirstName, value); }
        }
        string fMiddleName;
        [Size(50)]
        public string MiddleName
        {
            get { return fMiddleName; }
            set { SetPropertyValue<string>("MiddleName", ref fMiddleName, value); }
        }
        string fNameSuffix;
        [Size(10)]
        public string NameSuffix
        {
            get { return fNameSuffix; }
            set { SetPropertyValue<string>("NameSuffix", ref fNameSuffix, value); }
        }
        string fTitleOfCourtesy;
        [Size(10)]
        public string TitleOfCourtesy
        {
            get { return fTitleOfCourtesy; }
            set { SetPropertyValue<string>("TitleOfCourtesy", ref fTitleOfCourtesy, value); }
        }

        string fContactPerson;
        [Size(30)]
        public string ContactPerson
        {
            get { return fContactPerson; }
            set { SetPropertyValue<string>("ContactPerson", ref fContactPerson, value); }
        }
        string fContactTitle;
        [Size(30)]
        public string ContactTitle
        {
            get { return fContactTitle; }
            set { SetPropertyValue<string>("ContactTitle", ref fContactTitle, value); }
        }
        Nullable<int> fContactPersonContactId;
        public Nullable<int> ContactPersonContactId
        {
            get { return fContactPersonContactId; }
            set { SetPropertyValue<Nullable<int>>("ContactPersonContactId", ref fContactPersonContactId, value); }
        }
        Nullable<int> fContactInfoId;
        public Nullable<int> ContactInfoId
        {
            get { return fContactInfoId; }
            set { SetPropertyValue<Nullable<int>>("ContactInfoId", ref fContactInfoId, value); }
        }
        string fProviderClass;
        [Size(10)]
        public string ProviderClass
        {
            get { return fProviderClass; }
            set { SetPropertyValue<string>("ProviderClass", ref fProviderClass, value); }
        }
        Nullable<int> fTransactionId;
        public Nullable<int> TransactionId
        {
            get { return fTransactionId; }
            set { SetPropertyValue<Nullable<int>>("TransactionId", ref fTransactionId, value); }
        }



        public Nullable<int> LastProviderLedgerId
        {
            get
            {
                return _LastProviderLedgerId;
            }
            set
            {
                SetPropertyValue<Nullable<int>>("LastProviderLedgerId", ref _LastProviderLedgerId, value);
            }
        }

        public bool IsActive
        {
            get
            {
                return _IsActive;
            }
            set
            {
                SetPropertyValue("IsActive", ref _IsActive, value);
            }
        }

        bool fAccountIsRoaming;
        public bool AccountIsRoaming
        {
            get { return fAccountIsRoaming; }
            set { SetPropertyValue<bool>("AccountIsRoaming", ref fAccountIsRoaming, value); }
        }
        string fProviderCode;
        [Size(10)]
        public string ProviderCode
        {
            get { return fProviderCode; }
            set { SetPropertyValue<string>("ProviderCode", ref fProviderCode, value); }
        }
        int? fTerm;
        public int? Term
        {
            get { return fTerm; }
            set { SetPropertyValue<int?>("Term", ref fTerm, value); }
        }
        string fRemarks;
        public string Remarks
        {
            get { return fRemarks; }
            set { SetPropertyValue<string>("Remarks", ref fRemarks, value); }
        }

        string fTIN;
        [Size(20)]
        public string TIN
        {
            get { return fTIN; }
            set { SetPropertyValue<string>("TIN", ref fTIN, value); }
        }

        string fBankAccountNumber;
        [Size(50)]
        public string BankAccountNumber
        {
            get { return fBankAccountNumber; }
            set { SetPropertyValue<string>("BankAccountNumber", ref fBankAccountNumber, value); }
        }

        bool fIsAllowSpecialPrice;
        public bool IsAllowSpecialPrice
        {
            get { return fIsAllowSpecialPrice; }
            set { SetPropertyValue<bool>("IsAllowSpecialPrice", ref fIsAllowSpecialPrice, value); }
        }


        bool fIsDealer;
        public bool IsDealer
        {
            get { return fIsDealer; }
            set { SetPropertyValue<bool>(nameof(IsDealer), ref fIsDealer, value); }
        }


        byte? fStatus;
        public byte? Status
        {
            get { return fStatus; }
            set { SetPropertyValue<byte?>("Status", ref fStatus, value); }
        }


        public Provider(Session session) : base(session) { }
        public Provider() : base(new Session()) { }
        public override void AfterConstruction() { base.AfterConstruction(); }
    }

    public partial class StockCategory : XPCustomObject
    {
        int fStockCategoryId;
        [Key(true)]
        public int StockCategoryId
        {
            get { return fStockCategoryId; }
            set { SetPropertyValue<int>("StockCategoryId", ref fStockCategoryId, value); }
        }
        string fCategoryName;
        [Size(50)]
        public string CategoryName
        {
            get { return fCategoryName; }
            set { SetPropertyValue<string>("CategoryName", ref fCategoryName, value); }
        }

        bool fIsActive;
        public bool IsActive
        {
            get { return fIsActive; }
            set { SetPropertyValue<bool>("IsActive", ref fIsActive, value); }
        }

        byte? fStatus;
        public byte? Status
        {
            get { return fStatus; }
            set { SetPropertyValue<byte?>("Status", ref fStatus, value); }
        }


        public StockCategory(Session session) : base(session) { }
        public StockCategory() : base(new Session()) { }
        public override void AfterConstruction() { base.AfterConstruction(); }
    }

    public partial class Province : XPCustomObject
    {
        string fProvinceName;
        [Size(50)]
        public string ProvinceName
        {
            get { return fProvinceName; }
            set { SetPropertyValue<string>("ProvinceName", ref fProvinceName, value); }
        }
        int fProvinceID;
        [Key(true)]
        public int ProvinceID
        {
            get { return fProvinceID; }
            set { SetPropertyValue<int>("ProvinceID", ref fProvinceID, value); }
        }
        int fRegionID;
        public int RegionID
        {
            get { return fRegionID; }
            set { SetPropertyValue<int>("RegionID", ref fRegionID, value); }
        }
        public Province(Session session) : base(session) { }
        public Province() : base(new Session()) { }
        public override void AfterConstruction() { base.AfterConstruction(); }
    }

    public partial class ExpiryStock : XPCustomObject
    {
        int fExpiryStockId;
        [Key(true)]
        public int ExpiryStockId
        {
            get { return fExpiryStockId; }
            set { SetPropertyValue<int>("ExpiryStockId", ref fExpiryStockId, value); }
        }
        Stock fStockId;
        public Stock StockId
        {
            get { return fStockId; }
            set { SetPropertyValue<Stock>("StockId", ref fStockId, value); }
        }
        int fShelfLife;
        public int ShelfLife
        {
            get { return fShelfLife; }
            set { SetPropertyValue<int>("ShelfLife", ref fShelfLife, value); }
        }
        byte fStorageTemperature;
        public byte StorageTemperature
        {
            get { return fStorageTemperature; }
            set { SetPropertyValue<byte>("StorageTemperature", ref fStorageTemperature, value); }
        }
        public ExpiryStock(Session session) : base(session) { }
        public ExpiryStock() : base(new Session()) { }
        public override void AfterConstruction() { base.AfterConstruction(); }
    }

    public partial class Section : XPCustomObject
    {
        int fSectionId;
        [Key(true)]
        public int SectionId
        {
            get { return fSectionId; }
            set { SetPropertyValue<int>("SectionId", ref fSectionId, value); }
        }
        string fSectionCode;
        [Size(25)]
        public string SectionCode
        {
            get { return fSectionCode; }
            set { SetPropertyValue<string>("SectionCode", ref fSectionCode, value); }
        }
        string fSectionName;
        [Size(50)]
        public string SectionName
        {
            get { return fSectionName; }
            set { SetPropertyValue<string>("SectionName", ref fSectionName, value); }
        }
        int fDepartmentId;
        public int DepartmentId
        {
            get { return fDepartmentId; }
            set { SetPropertyValue<int>("DepartmentId", ref fDepartmentId, value); }
        }
        int fDivisionId;
        public int DivisionId
        {
            get { return fDivisionId; }
            set { SetPropertyValue<int>("DivisionId", ref fDivisionId, value); }
        }
        int fCompanyId;
        public int CompanyId
        {
            get { return fCompanyId; }
            set { SetPropertyValue<int>("CompanyId", ref fCompanyId, value); }
        }
        bool fIsActive;
        public bool IsActive
        {
            get { return fIsActive; }
            set { SetPropertyValue<bool>("IsActive", ref fIsActive, value); }
        }

        int fLastSectionLedgerId;
        public int LastSectionLedgerId
        {
            get { return fLastSectionLedgerId; }
            set { SetPropertyValue<int>("LastSectionLedgerId", ref fLastSectionLedgerId, value); }
        }

        Nullable<int> fContactInfoId;
        public Nullable<int> ContactInfoId
        {
            get { return fContactInfoId; }
            set { SetPropertyValue<Nullable<int>>("ContactInfoId", ref fContactInfoId, value); }
        }

        public Section(Session session) : base(session) { }
        public Section() : base(new Session()) { }
        public override void AfterConstruction() { base.AfterConstruction(); }
    }

    public partial class Brand : XPCustomObject
    {
        int fBrandId;
        [Key(true)]
        public int BrandId
        {
            get { return fBrandId; }
            set { SetPropertyValue<int>("BrandId", ref fBrandId, value); }
        }
        string fBrandName;
        [Size(20)]
        public string BrandName
        {
            get { return fBrandName; }
            set { SetPropertyValue<string>("BrandName", ref fBrandName, value); }
        }
        public Brand(Session session) : base(session) { }
        public Brand() : base(new Session()) { }
        public override void AfterConstruction() { base.AfterConstruction(); }
    }

    public partial class LocationType : XPCustomObject
    {
        string fLocationTypes;
        [Key]
        [Size(10)]
        public string LocationTypes
        {
            get { return fLocationTypes; }
            set { SetPropertyValue<string>("LocationTypes", ref fLocationTypes, value); }
        }
        public LocationType(Session session) : base(session) { }
        public LocationType() : base(new Session()) { }
        public override void AfterConstruction() { base.AfterConstruction(); }
    }

    public partial class CheckPayment : XPCustomObject
    {
        int fCheckPaymentId;
        [Key(true)]
        public int CheckPaymentId
        {
            get { return fCheckPaymentId; }
            set { SetPropertyValue<int>("CheckPaymentId", ref fCheckPaymentId, value); }
        }
        int fDocumentId;
        public int DocumentId
        {
            get { return fDocumentId; }
            set { SetPropertyValue<int>("DocumentId", ref fDocumentId, value); }
        }
        int fVoucherId;
        public int VoucherId
        {
            get { return fVoucherId; }
            set { SetPropertyValue<int>("VoucherId", ref fVoucherId, value); }
        }
        string fPayingBank;
        [Size(10)]
        public string PayingBank
        {
            get { return fPayingBank; }
            set { SetPropertyValue<string>("PayingBank", ref fPayingBank, value); }
        }
        string fCheckNumber;
        [Size(10)]
        public string CheckNumber
        {
            get { return fCheckNumber; }
            set { SetPropertyValue<string>("CheckNumber", ref fCheckNumber, value); }
        }
        DateTime fTransactionDate;
        public DateTime TransactionDate
        {
            get { return fTransactionDate; }
            set { SetPropertyValue<DateTime>("TransactionDate", ref fTransactionDate, value); }
        }
        string fPayee;
        [Size(50)]
        public string Payee
        {
            get { return fPayee; }
            set { SetPropertyValue<string>("Payee", ref fPayee, value); }
        }
        DateTime fCheckDate;
        public DateTime CheckDate
        {
            get { return fCheckDate; }
            set { SetPropertyValue<DateTime>("CheckDate", ref fCheckDate, value); }
        }
        decimal fCheckAmount;
        public decimal CheckAmount
        {
            get { return fCheckAmount; }
            set { SetPropertyValue<decimal>("CheckAmount", ref fCheckAmount, value); }
        }
        int fApprovedBy;
        public int ApprovedBy
        {
            get { return fApprovedBy; }
            set { SetPropertyValue<int>("ApprovedBy", ref fApprovedBy, value); }
        }
        Provider fProviderId;
        public Provider ProviderId
        {
            get { return fProviderId; }
            set { SetPropertyValue<Provider>("ProviderId", ref fProviderId, value); }
        }
        Contact fContactId;
        public Contact ContactId
        {
            get { return fContactId; }
            set { SetPropertyValue<Contact>("ContactId", ref fContactId, value); }
        }
        Bank fBankId;
        public Bank BankId
        {
            get { return fBankId; }
            set { SetPropertyValue<Bank>("BankId", ref fBankId, value); }
        }
        bool fIsPaid;
        public bool IsPaid
        {
            get { return fIsPaid; }
            set { SetPropertyValue<bool>("IsPaid", ref fIsPaid, value); }
        }
        bool fIsCancelled;
        public bool IsCancelled
        {
            get { return fIsCancelled; }
            set { SetPropertyValue<bool>("IsCancelled", ref fIsCancelled, value); }
        }
        public CheckPayment(Session session) : base(session) { }
        public CheckPayment() : base(new Session()) { }
        public override void AfterConstruction() { base.AfterConstruction(); }
    }

    public partial class PurchaseRequest : XPCustomObject
    {
        int fPurchaseRequestId;
        [Key(true)]
        public int PurchaseRequestId
        {
            get { return fPurchaseRequestId; }
            set { SetPropertyValue<int>("PurchaseRequestId", ref fPurchaseRequestId, value); }
        }
        int fDocumentId;
        public int DocumentId
        {
            get { return fDocumentId; }
            set { SetPropertyValue<int>("DocumentId", ref fDocumentId, value); }
        }
        DateTime fTransactionDate;
        public DateTime TransactionDate
        {
            get { return fTransactionDate; }
            set { SetPropertyValue<DateTime>("TransactionDate", ref fTransactionDate, value); }
        }
        DateTime fRequiredDate;
        public DateTime RequiredDate
        {
            get { return fRequiredDate; }
            set { SetPropertyValue<DateTime>("RequiredDate", ref fRequiredDate, value); }
        }
        string fRemarks;
        public string Remarks
        {
            get { return fRemarks; }
            set { SetPropertyValue<string>("Remarks", ref fRemarks, value); }
        }
        int? fRequestedBy;
        public int? RequestedBy
        {
            get { return fRequestedBy; }
            set { SetPropertyValue<int?>("RequestedBy", ref fRequestedBy, value); }
        }
        int fPurchaserPersonnelId;
        public int PurchaserPersonnelId
        {
            get { return fPurchaserPersonnelId; }
            set { SetPropertyValue<int>("PurchaserPersonnelId", ref fPurchaserPersonnelId, value); }
        }
        byte fPRStatus;
        public byte PRStatus
        {
            get { return fPRStatus; }
            set { SetPropertyValue<byte>("PRStatus", ref fPRStatus, value); }
        }
        bool fIsCancelled;
        public bool IsCancelled
        {
            get { return fIsCancelled; }
            set { SetPropertyValue<bool>("IsCancelled", ref fIsCancelled, value); }
        }
        DateTime fDateOfApproval;
        public DateTime DateOfApproval
        {
            get { return fDateOfApproval; }
            set { SetPropertyValue<DateTime>("DateOfApproval", ref fDateOfApproval, value); }
        }

        int? fProviderId;
        public int? ProviderId
        {
            get { return fProviderId; }
            set { SetPropertyValue<int?>("ProviderId", ref fProviderId, value); }
        }
        string fCustomerReferenceDoc;
        public string CustomerReferenceDoc
        {
            get { return fCustomerReferenceDoc; }
            set { SetPropertyValue<string>("CustomerReferenceDoc", ref fCustomerReferenceDoc, value); }
        }
        string fDeliveryPlace;
        public string DeliveryPlace
        {
            get { return fDeliveryPlace; }
            set { SetPropertyValue<string>("DeliveryPlace", ref fDeliveryPlace, value); }
        }
        int? fDeliveryLeadTime;
        public int? DeliveryLeadTime
        {
            get { return fDeliveryLeadTime; }
            set { SetPropertyValue<int?>("DeliveryLeadTime", ref fDeliveryLeadTime, value); }
        }
        int? fPurchasePaymentTerms;
        public int? PurchasePaymentTerms
        {
            get { return fPurchasePaymentTerms; }
            set { SetPropertyValue<int?>("PurchasePaymentTerms", ref fPurchasePaymentTerms, value); }
        }
        int? fHostBranchId;
        public int? HostBranchId
        {
            get { return fHostBranchId; }
            set { SetPropertyValue<int?>("HostBranchId", ref fHostBranchId, value); }
        }

        byte? fStatus;
        public byte? Status
        {
            get { return fStatus; }
            set { SetPropertyValue<byte?>("Status", ref fStatus, value); }
        }

        int? fCostCenterId;
        public int? CostCenterId
        {
            get { return fCostCenterId; }
            set { SetPropertyValue<int?>("CostCenterId", ref fCostCenterId, value); }
        }


        int? fBranchId;
        public int? BranchId
        {
            get { return fBranchId; }
            set { SetPropertyValue<int?>("BranchId", ref fBranchId, value); }
        }


        int? fContactId;
        public int? ContactId
        {
            get { return fContactId; }
            set { SetPropertyValue<int?>("ContactId", ref fContactId, value); }
        }
        int? fCustomerId;
        public int? CustomerId
        {
            get { return fCustomerId; }
            set { SetPropertyValue<int?>("CustomerId", ref fCustomerId, value); }
        }

        int? fClientId;
        public int? ClientId
        {
            get { return fClientId; }
            set { SetPropertyValue<int?>("ClientId", ref fClientId, value); }
        }

        int? fPersonnelId;
        public int? PersonnelId
        {
            get { return fPersonnelId; }
            set { SetPropertyValue<int?>("PersonnelId", ref fPersonnelId, value); }
        }
        int? fMemberId;
        public int? MemberId
        {
            get { return fMemberId; }
            set { SetPropertyValue<int?>("MemberId", ref fMemberId, value); }
        }

        int? fSubsidiaryAccountId;
        public int? SubsidiaryAccountId
        {
            get { return fSubsidiaryAccountId; }
            set { SetPropertyValue<int?>("SubsidiaryAccountId", ref fSubsidiaryAccountId, value); }
        }


        int? fDepartmentId;
        public int? DepartmentId
        {
            get { return fDepartmentId; }
            set { SetPropertyValue<int?>("DepartmentId", ref fDepartmentId, value); }
        }

        int? fDivisionId;
        public int? DivisionId
        {
            get { return fDivisionId; }
            set { SetPropertyValue<int?>("DivisionId", ref fDivisionId, value); }
        }
        int? fSectionId;
        public int? SectionId
        {
            get { return fSectionId; }
            set { SetPropertyValue<int?>("SectionId", ref fSectionId, value); }
        }
        public PurchaseRequest(Session session) : base(session) { }
        public PurchaseRequest() : base(new Session()) { }
        public override void AfterConstruction() { base.AfterConstruction(); }
    }

    public partial class Customer : XPCustomObject
    {
        int fCustomerId;
        [Key(true)]
        public int CustomerId
        {
            get { return fCustomerId; }
            set { SetPropertyValue<int>("CustomerId", ref fCustomerId, value); }
        }
        string fCustomerName;
        [Size(100)]
        public string CustomerName
        {
            get { return fCustomerName; }
            set { SetPropertyValue<string>("CustomerName", ref fCustomerName, value); }
        }
        string fBusinessStyle;
        [Size(100)]
        public string BusinessStyle
        {
            get { return fBusinessStyle; }
            set { SetPropertyValue<string>("BusinessStyle", ref fBusinessStyle, value); }
        }

        string fNickName;
        [Size(25)]
        public string NickName
        {
            get { return fNickName; }
            set { SetPropertyValue<string>("NickName", ref fNickName, value); }
        }

        string fLastName;
        [Size(50)]
        public string LastName
        {
            get { return fLastName; }
            set { SetPropertyValue<string>("LastName", ref fLastName, value); }
        }
        string fFirstName;
        [Size(50)]
        public string FirstName
        {
            get { return fFirstName; }
            set { SetPropertyValue<string>("FirstName", ref fFirstName, value); }
        }
        string fMiddleName;
        [Size(50)]
        public string MiddleName
        {
            get { return fMiddleName; }
            set { SetPropertyValue<string>("MiddleName", ref fMiddleName, value); }
        }
        string fNameSuffix;
        [Size(10)]
        public string NameSuffix
        {
            get { return fNameSuffix; }
            set { SetPropertyValue<string>("NameSuffix", ref fNameSuffix, value); }
        }
        string fTitleOfCourtesy;
        [Size(10)]
        public string TitleOfCourtesy
        {
            get { return fTitleOfCourtesy; }
            set { SetPropertyValue<string>("TitleOfCourtesy", ref fTitleOfCourtesy, value); }
        }
        string fCustomerType;
        public string CustomerType
        {
            get { return fCustomerType; }
            set { SetPropertyValue<string>("CustomerType", ref fCustomerType, value); }
        }
        Nullable<int> fSellerId;
        public Nullable<int> SellerId
        {
            get { return fSellerId; }
            set { SetPropertyValue<Nullable<int>>("SellerId", ref fSellerId, value); }
        }
        string fShortName;
        [Size(50)]
        public string ShortName
        {
            get { return fShortName; }
            set { SetPropertyValue<string>("ShortName", ref fShortName, value); }
        }
        string fContactPerson;
        [Size(100)]
        public string ContactPerson
        {
            get { return fContactPerson; }
            set { SetPropertyValue<string>("ContactPerson", ref fContactPerson, value); }
        }
        string fContactTitle;
        [Size(50)]
        public string ContactTitle
        {
            get { return fContactTitle; }
            set { SetPropertyValue<string>("ContactTitle", ref fContactTitle, value); }
        }
        Nullable<int> fContactPersonContactId;
        public Nullable<int> ContactPersonContactId
        {
            get { return fContactPersonContactId; }
            set { SetPropertyValue<Nullable<int>>("ContactPersonContactId", ref fContactPersonContactId, value); }
        }
        Nullable<int> fCustomerContactInfoId;
        public Nullable<int> CustomerContactInfoId
        {
            get { return fCustomerContactInfoId; }
            set { SetPropertyValue<Nullable<int>>("CustomerContactInfoId", ref fCustomerContactInfoId, value); }
        }
        Nullable<int> fContactInfoId;
        public Nullable<int> ContactInfoId
        {
            get { return fContactInfoId; }
            set { SetPropertyValue<Nullable<int>>("ContactInfoId", ref fContactInfoId, value); }
        }
        Nullable<int> fSponsorId;
        public Nullable<int> SponsorId
        {
            get { return fSponsorId; }
            set { SetPropertyValue<Nullable<int>>("SponsorId", ref fSponsorId, value); }
        }
        string fCustomerClass;
        [Size(10)]


        public string CustomerClass
        {
            get { return fCustomerClass; }
            set { SetPropertyValue<string>("CustomerClass", ref fCustomerClass, value); }
        }
        Nullable<int> fLastCustomerLedgerId;
        public Nullable<int> LastCustomerLedgerId
        {
            get { return fLastCustomerLedgerId; }
            set { SetPropertyValue<Nullable<int>>("LastCustomerLedgerId", ref fLastCustomerLedgerId, value); }
        }

        private bool _IsActive;

        public bool IsActive
        {
            get
            {
                return _IsActive;
            }
            set
            {
                SetPropertyValue("IsActive", ref _IsActive, value);
            }
        }

        bool fAccountIsRoaming;
        public bool AccountIsRoaming
        {
            get { return fAccountIsRoaming; }
            set { SetPropertyValue<bool>("AccountIsRoaming", ref fAccountIsRoaming, value); }
        }

        string fTIN;
        [Size(25)]
        public string TIN
        {
            get { return fTIN; }
            set { SetPropertyValue<string>("TIN", ref fTIN, value); }
        }

        bool fIsAllowSpecialPrice;
        public bool IsAllowSpecialPrice
        {
            get { return fIsAllowSpecialPrice; }
            set { SetPropertyValue<bool>("IsAllowSpecialPrice", ref fIsAllowSpecialPrice, value); }
        }

        bool fIsDealer;
        public bool IsDealer
        {
            get { return fIsDealer; }
            set { SetPropertyValue<bool>("IsDealer", ref fIsDealer, value); }
        }

        int? fPaymentTerms;
        public int? PaymentTerms
        {
            get { return fPaymentTerms; }
            set { SetPropertyValue<int?>("PaymentTerms", ref fPaymentTerms, value); }
        }

        public Customer(Session session) : base(session) { }
        public Customer() : base(new Session()) { }
        public override void AfterConstruction() { base.AfterConstruction(); }

    }


    //public partial class Client : XPCustomObject
    //{
    //    int fClientId;
    //    [Key(true)]
    //    public int ClientId
    //    {
    //        get { return fClientId; }
    //        set { SetPropertyValue<int>("ClientId", ref fClientId, value); }
    //    }
    //    string fClientName;
    //    [Size(100)]
    //    public string ClientName
    //    {
    //        get { return fClientName; }
    //        set { SetPropertyValue<string>("ClientName", ref fClientName, value); }
    //    }

    //    string fNickName;
    //    [Size(25)]
    //    public string NickName
    //    {
    //        get { return fNickName; }
    //        set { SetPropertyValue<string>("NickName", ref fNickName, value); }
    //    }

    //    string fLastName;
    //    [Size(50)]
    //    public string LastName
    //    {
    //        get { return fLastName; }
    //        set { SetPropertyValue<string>("LastName", ref fLastName, value); }
    //    }
    //    string fFirstName;
    //    [Size(50)]
    //    public string FirstName
    //    {
    //        get { return fFirstName; }
    //        set { SetPropertyValue<string>("FirstName", ref fFirstName, value); }
    //    }
    //    string fMiddleName;
    //    [Size(50)]
    //    public string MiddleName
    //    {
    //        get { return fMiddleName; }
    //        set { SetPropertyValue<string>("MiddleName", ref fMiddleName, value); }
    //    }
    //    string fNameSuffix;
    //    [Size(10)]
    //    public string NameSuffix
    //    {
    //        get { return fNameSuffix; }
    //        set { SetPropertyValue<string>("NameSuffix", ref fNameSuffix, value); }
    //    }
    //    string fTitleOfCourtesy;
    //    [Size(10)]
    //    public string TitleOfCourtesy
    //    {
    //        get { return fTitleOfCourtesy; }
    //        set { SetPropertyValue<string>("TitleOfCourtesy", ref fTitleOfCourtesy, value); }
    //    }
    //    string fClientType;
    //    public string ClientType
    //    {
    //        get { return fClientType; }
    //        set { SetPropertyValue<string>("ClientType", ref fClientType, value); }
    //    }
    //    Nullable<int> fSellerId;
    //    public Nullable<int> SellerId
    //    {
    //        get { return fSellerId; }
    //        set { SetPropertyValue<Nullable<int>>("SellerId", ref fSellerId, value); }
    //    }
    //    string fShortName;
    //    [Size(50)]
    //    public string ShortName
    //    {
    //        get { return fShortName; }
    //        set { SetPropertyValue<string>("ShortName", ref fShortName, value); }
    //    }
    //    string fContactPerson;
    //    [Size(100)]
    //    public string ContactPerson
    //    {
    //        get { return fContactPerson; }
    //        set { SetPropertyValue<string>("ContactPerson", ref fContactPerson, value); }
    //    }
    //    string fContactTitle;
    //    [Size(50)]
    //    public string ContactTitle
    //    {
    //        get { return fContactTitle; }
    //        set { SetPropertyValue<string>("ContactTitle", ref fContactTitle, value); }
    //    }
    //    Nullable<int> fContactPersonContactId;
    //    public Nullable<int> ContactPersonContactId
    //    {
    //        get { return fContactPersonContactId; }
    //        set { SetPropertyValue<Nullable<int>>("ContactPersonContactId", ref fContactPersonContactId, value); }
    //    }
    //    Nullable<int> fClientContactInfoId;
    //    public Nullable<int> ClientContactInfoId
    //    {
    //        get { return fClientContactInfoId; }
    //        set { SetPropertyValue<Nullable<int>>("ClientContactInfoId", ref fClientContactInfoId, value); }
    //    }
    //    Nullable<int> fContactInfoId;
    //    public Nullable<int> ContactInfoId
    //    {
    //        get { return fContactInfoId; }
    //        set { SetPropertyValue<Nullable<int>>("ContactInfoId", ref fContactInfoId, value); }
    //    }
    //    Nullable<int> fSponsorId;
    //    public Nullable<int> SponsorId
    //    {
    //        get { return fSponsorId; }
    //        set { SetPropertyValue<Nullable<int>>("SponsorId", ref fSponsorId, value); }
    //    }
    //    string fClientClass;
    //    [Size(10)]
    //    public string ClientClass
    //    {
    //        get { return fClientClass; }
    //        set { SetPropertyValue<string>("ClientClass", ref fClientClass, value); }
    //    }
    //    Nullable<int> fLastClientLedgerId;
    //    public Nullable<int> LastClientLedgerId
    //    {
    //        get { return fLastClientLedgerId; }
    //        set { SetPropertyValue<Nullable<int>>("LastClientLedgerId", ref fLastClientLedgerId, value); }
    //    }

    //    private bool _IsActive;

    //    public bool IsActive
    //    {
    //        get
    //        {
    //            return _IsActive;
    //        }
    //        set
    //        {
    //            SetPropertyValue("IsActive", ref _IsActive, value);
    //        }
    //    }

    //    bool fAccountIsRoaming;
    //    public bool AccountIsRoaming
    //    {
    //        get { return fAccountIsRoaming; }
    //        set { SetPropertyValue<bool>("AccountIsRoaming", ref fAccountIsRoaming, value); }
    //    }

    //    string fTIN;
    //    [Size(25)]
    //    public string TIN
    //    {
    //        get { return fTIN; }
    //        set { SetPropertyValue<string>("TIN", ref fTIN, value); }
    //    }

    //    bool fIsAllowSpecialPrice;
    //    public bool IsAllowSpecialPrice
    //    {
    //        get { return fIsAllowSpecialPrice; }
    //        set { SetPropertyValue<bool>("IsAllowSpecialPrice", ref fIsAllowSpecialPrice, value); }
    //    }

    //    bool fIsDealer;
    //    public bool IsDealer
    //    {
    //        get { return fIsDealer; }
    //        set { SetPropertyValue<bool>("IsDealer", ref fIsDealer, value); }
    //    }

    //    public Client(Session session) : base(session) { }
    //    public Client() : base(new Session()) { }
    //    public override void AfterConstruction() { base.AfterConstruction(); }
    //}

    public partial class TrialBalanceDetail : XPCustomObject
    {
        int fTrialBalanceDetailId;
        [Key(true)]
        public int TrialBalanceDetailId
        {
            get { return fTrialBalanceDetailId; }
            set { SetPropertyValue<int>("TrialBalanceDetailId", ref fTrialBalanceDetailId, value); }
        }
        int fTrialBalanceId;
        public int TrialBalanceId
        {
            get { return fTrialBalanceId; }
            set { SetPropertyValue<int>("TrialBalanceId", ref fTrialBalanceId, value); }
        }
        int? fCompanyId;
        public int? CompanyId
        {
            get { return fCompanyId; }
            set { SetPropertyValue<int?>("CompanyId", ref fCompanyId, value); }
        }
        int? fHostBranchId;
        public int? HostBranchId
        {
            get { return fHostBranchId; }
            set { SetPropertyValue<int?>("HostBranchId", ref fHostBranchId, value); }
        }
        int? fBranchId;
        public int? BranchId
        {
            get { return fBranchId; }
            set { SetPropertyValue<int?>("BranchId", ref fBranchId, value); }
        }
        int? fDivisionId;
        public int? DivisionId
        {
            get { return fDivisionId; }
            set { SetPropertyValue<int?>("DivisionId", ref fDivisionId, value); }
        }
        int? fDepartmentId;
        public int? DepartmentId
        {
            get { return fDepartmentId; }
            set { SetPropertyValue<int?>("DepartmentId", ref fDepartmentId, value); }
        }
        int? fSectionId;
        public int? SectionId
        {
            get { return fSectionId; }
            set { SetPropertyValue<int?>("SectionId", ref fSectionId, value); }
        }
        int? fCostCenterId;
        public int? CostCenterId
        {
            get { return fCostCenterId; }
            set { SetPropertyValue<int?>("CostCenterId", ref fCostCenterId, value); }
        }

        int fAccountId;
        public int AccountId
        {
            get { return fAccountId; }
            set { SetPropertyValue<int>("AccountId", ref fAccountId, value); }
        }
        int fParentAccountId;
        public int ParentAccountId
        {
            get { return fParentAccountId; }
            set { SetPropertyValue<int>("ParentAccountId", ref fParentAccountId, value); }
        } decimal fDebit;
        public decimal Debit
        {
            get { return fDebit; }
            set { SetPropertyValue<decimal>("Debit", ref fDebit, value); }
        }
        decimal fCredit;
        public decimal Credit
        {
            get { return fCredit; }
            set { SetPropertyValue<decimal>("Credit", ref fCredit, value); }
        }
        public TrialBalanceDetail(Session session) : base(session) { }
        public TrialBalanceDetail() : base(new Session()) { }
        public override void AfterConstruction() { base.AfterConstruction(); }

    }


    public partial class TempTrialBalanceDetail : XPCustomObject
    {
        int fTrialBalanceDetailId;
        [Key(true)]
        public int TrialBalanceDetailId
        {
            get { return fTrialBalanceDetailId; }
            set { SetPropertyValue<int>("TrialBalanceDetailId", ref fTrialBalanceDetailId, value); }
        }
        int fTrialBalanceId;
        public int TrialBalanceId
        {
            get { return fTrialBalanceId; }
            set { SetPropertyValue<int>("TrialBalanceId", ref fTrialBalanceId, value); }
        }
        int? fCompanyId;
        public int? CompanyId
        {
            get { return fCompanyId; }
            set { SetPropertyValue<int?>("CompanyId", ref fCompanyId, value); }
        }
        int? fBranchId;
        public int? BranchId
        {
            get { return fBranchId; }
            set { SetPropertyValue<int?>("BranchId", ref fBranchId, value); }
        }
        int? fDivisionId;
        public int? DivisionId
        {
            get { return fDivisionId; }
            set { SetPropertyValue<int?>("DivisionId", ref fDivisionId, value); }
        }
        int? fDepartmentId;
        public int? DepartmentId
        {
            get { return fDepartmentId; }
            set { SetPropertyValue<int?>("DepartmentId", ref fDepartmentId, value); }
        }
        int? fSectionId;
        public int? SectionId
        {
            get { return fSectionId; }
            set { SetPropertyValue<int?>("SectionId", ref fSectionId, value); }
        }
        int? fCostCenterId;
        public int? CostCenterId
        {
            get { return fCostCenterId; }
            set { SetPropertyValue<int?>("CostCenterId", ref fCostCenterId, value); }
        }

        int fAccountId;
        public int AccountId
        {
            get { return fAccountId; }
            set { SetPropertyValue<int>("AccountId", ref fAccountId, value); }
        }
        int fParentAccountId;
        public int ParentAccountId
        {
            get { return fParentAccountId; }
            set { SetPropertyValue<int>("ParentAccountId", ref fParentAccountId, value); }
        }
        decimal fDebit;
        public decimal Debit
        {
            get { return fDebit; }
            set { SetPropertyValue<decimal>("Debit", ref fDebit, value); }
        }
        decimal fCredit;
        public decimal Credit
        {
            get { return fCredit; }
            set { SetPropertyValue<decimal>("Credit", ref fCredit, value); }
        }
        public TempTrialBalanceDetail(Session session) : base(session) { }
        public TempTrialBalanceDetail() : base(new Session()) { }
        public override void AfterConstruction() { base.AfterConstruction(); }

    }



    public partial class Route : XPCustomObject
    {
        string fRouteCode;
        [Key]
        [Size(15)]
        public string RouteCode
        {
            get { return fRouteCode; }
            set { SetPropertyValue<string>("RouteCode", ref fRouteCode, value); }
        }
        string fAreaOfJurisdiction;
        [Size(50)]
        public string AreaOfJurisdiction
        {
            get { return fAreaOfJurisdiction; }
            set { SetPropertyValue<string>("AreaOfJurisdiction", ref fAreaOfJurisdiction, value); }
        }
        public Route(Session session) : base(session) { }
        public Route() : base(new Session()) { }
        public override void AfterConstruction() { base.AfterConstruction(); }
    }

    //public partial class Employee : XPCustomObject
    //{
    //    int fEmployeeId;
    //    [Key(true)]
    //    public int EmployeeId
    //    {
    //        get { return fEmployeeId; }
    //        set { SetPropertyValue<int>("EmployeeId", ref fEmployeeId, value); }
    //    }
    //    int fPersonnelId;
    //    public int PersonnelId
    //    {
    //        get { return fPersonnelId; }
    //        set { SetPropertyValue<int>("PersonnelId", ref fPersonnelId, value); }
    //    }
    //    string fName;
    //    [Size(50)]
    //    public string Name
    //    {
    //        get { return fName; }
    //        set { SetPropertyValue<string>("Name", ref fName, value); }
    //    }
    //    DateTime fBirthDate;
    //    public DateTime BirthDate
    //    {
    //        get { return fBirthDate; }
    //        set { SetPropertyValue<DateTime>("BirthDate", ref fBirthDate, value); }
    //    }
    //    DateTime fDateHired;
    //    public DateTime DateHired
    //    {
    //        get { return fDateHired; }
    //        set { SetPropertyValue<DateTime>("DateHired", ref fDateHired, value); }
    //    }
    //    JobPosition fJobPositionId;
    //    public JobPosition JobPositionId
    //    {
    //        get { return fJobPositionId; }
    //        set { SetPropertyValue<JobPosition>("JobPositionId", ref fJobPositionId, value); }
    //    }
    //    string fEmploymentStatus;
    //    [Size(10)]
    //    public string EmploymentStatus
    //    {
    //        get { return fEmploymentStatus; }
    //        set { SetPropertyValue<string>("EmploymentStatus", ref fEmploymentStatus, value); }
    //    }
    //    string fSSSNo;
    //    [Size(15)]
    //    public string SSSNo
    //    {
    //        get { return fSSSNo; }
    //        set { SetPropertyValue<string>("SSSNo", ref fSSSNo, value); }
    //    }
    //    string fGSISNo;
    //    [Size(15)]
    //    public string GSISNo
    //    {
    //        get { return fGSISNo; }
    //        set { SetPropertyValue<string>("GSISNo", ref fGSISNo, value); }
    //    }
    //    string fHDMFNo;
    //    [Size(15)]
    //    public string HDMFNo
    //    {
    //        get { return fHDMFNo; }
    //        set { SetPropertyValue<string>("HDMFNo", ref fHDMFNo, value); }
    //    }
    //    string fPHICNo;
    //    [Size(15)]
    //    public string PHICNo
    //    {
    //        get { return fPHICNo; }
    //        set { SetPropertyValue<string>("PHICNo", ref fPHICNo, value); }
    //    }
    //    string fTIN;
    //    [Size(15)]
    //    public string TIN
    //    {
    //        get { return fTIN; }
    //        set { SetPropertyValue<string>("TIN", ref fTIN, value); }
    //    }
    //    int fCompanyId;
    //    public int CompanyId
    //    {
    //        get { return fCompanyId; }
    //        set { SetPropertyValue<int>("CompanyId", ref fCompanyId, value); }
    //    }
    //    int fDepartmentId;
    //    public int DepartmentId
    //    {
    //        get { return fDepartmentId; }
    //        set { SetPropertyValue<int>("DepartmentId", ref fDepartmentId, value); }
    //    }
    //    int fDivisionId;
    //    public int DivisionId
    //    {
    //        get { return fDivisionId; }
    //        set { SetPropertyValue<int>("DivisionId", ref fDivisionId, value); }
    //    }
    //    int fSectionId;
    //    public int SectionId
    //    {
    //        get { return fSectionId; }
    //        set { SetPropertyValue<int>("SectionId", ref fSectionId, value); }
    //    }
    //    bool fHasPayroll;
    //    public bool HasPayroll
    //    {
    //        get { return fHasPayroll; }
    //        set { SetPropertyValue<bool>("HasPayroll", ref fHasPayroll, value); }
    //    }
    //    bool fHasPHIC;
    //    public bool HasPHIC
    //    {
    //        get { return fHasPHIC; }
    //        set { SetPropertyValue<bool>("HasPHIC", ref fHasPHIC, value); }
    //    }
    //    bool fHasBIR;
    //    public bool HasBIR
    //    {
    //        get { return fHasBIR; }
    //        set { SetPropertyValue<bool>("HasBIR", ref fHasBIR, value); }
    //    }
    //    bool fHasHDMF;
    //    public bool HasHDMF
    //    {
    //        get { return fHasHDMF; }
    //        set { SetPropertyValue<bool>("HasHDMF", ref fHasHDMF, value); }
    //    }
    //    bool fHasSSS;
    //    public bool HasSSS
    //    {
    //        get { return fHasSSS; }
    //        set { SetPropertyValue<bool>("HasSSS", ref fHasSSS, value); }
    //    }
    //    public Employee(Session session) : base(session) { }
    //    public Employee() : base(new Session()) { }
    //    public override void AfterConstruction() { base.AfterConstruction(); }
    //}

    public partial class TrialBalanceHeaderArchive : XPCustomObject
    {
        int fTrialBalanceId;
        [Key]
        public int TrialBalanceId
        {
            get { return fTrialBalanceId; }
            set { SetPropertyValue<int>("TrialBalanceId", ref fTrialBalanceId, value); }
        }
        int fDocumentId;
        public int DocumentId
        {
            get { return fDocumentId; }
            set { SetPropertyValue<int>("DocumentId", ref fDocumentId, value); }
        }
        DateTime fStartDate;
        public DateTime StartDate
        {
            get { return fStartDate; }
            set { SetPropertyValue<DateTime>("StartDate", ref fStartDate, value); }
        }
        DateTime fEndDate;
        public DateTime EndDate
        {
            get { return fEndDate; }
            set { SetPropertyValue<DateTime>("EndDate", ref fEndDate, value); }
        }
        decimal fDebitTotal;
        public decimal DebitTotal
        {
            get { return fDebitTotal; }
            set { SetPropertyValue<decimal>("DebitTotal", ref fDebitTotal, value); }
        }
        decimal fCreditTotal;
        public decimal CreditTotal
        {
            get { return fCreditTotal; }
            set { SetPropertyValue<decimal>("CreditTotal", ref fCreditTotal, value); }
        }
        bool fIsActive;
        public bool IsActive
        {
            get { return fIsActive; }
            set { SetPropertyValue<bool>("IsActive", ref fIsActive, value); }
        }
        int fTransactionId;
        public int TransactionId
        {
            get { return fTransactionId; }
            set { SetPropertyValue<int>("TransactionId", ref fTransactionId, value); }
        }
        public TrialBalanceHeaderArchive(Session session) : base(session) { }
        public TrialBalanceHeaderArchive() : base(new Session()) { }
        public override void AfterConstruction() { base.AfterConstruction(); }
    }

    public partial class TypeOfMeasure : XPCustomObject
    {
        string fUnitOfMeasure;
        [Key]
        [Size(10)]
        public string UnitOfMeasure
        {
            get { return fUnitOfMeasure; }
            set { SetPropertyValue<string>("UnitOfMeasure", ref fUnitOfMeasure, value); }
        }

        bool fIsUoMWeightBased;
        public bool IsUoMWeightBased
        {
            get { return fIsUoMWeightBased; }
            set { SetPropertyValue<bool>("IsUoMWeightBased", ref fIsUoMWeightBased, value); }
        }




        public TypeOfMeasure(Session session) : base(session) { }
        public TypeOfMeasure() : base(new Session()) { }
        public override void AfterConstruction() { base.AfterConstruction(); }
    }

    public partial class Package : XPCustomObject
    {
        private int _StockGenericDescriptionId;
        int fPackageId;
        [Key(true)]
        public int PackageId
        {
            get { return fPackageId; }
            set { SetPropertyValue<int>("PackageId", ref fPackageId, value); }
        }

        public int StockGenericDescriptionId
        {
            get
            {
                return _StockGenericDescriptionId;
            }
            set
            {
                SetPropertyValue("StockGenericDescriptionId", ref _StockGenericDescriptionId, value);
            }
        }

        int fStockId;
        public int StockId
        {
            get { return fStockId; }
            set { SetPropertyValue<int>("StockId", ref fStockId, value); }
        }
        string fUnitOfMeasure;
        [Size(10)]
        public string UnitOfMeasure
        {
            get { return fUnitOfMeasure; }
            set { SetPropertyValue<string>("UnitOfMeasure", ref fUnitOfMeasure, value); }
        }
        string fStockPackageType;
        [Size(10)]
        public string StockPackageType
        {
            get { return fStockPackageType; }
            set { SetPropertyValue<string>("StockPackageType", ref fStockPackageType, value); }
        }
        decimal fNumberOfContents;
        public decimal NumberOfContents
        {
            get { return fNumberOfContents; }
            set { SetPropertyValue<decimal>("NumberOfContents", ref fNumberOfContents, value); }
        }
        decimal fVolume;
        public decimal Volume
        {
            get { return fVolume; }
            set { SetPropertyValue<decimal>("Volume", ref fVolume, value); }
        }
        string fVolumeUnit;
        [Size(10)]
        public string VolumeUnit
        {
            get { return fVolumeUnit; }
            set { SetPropertyValue<string>("VolumeUnit", ref fVolumeUnit, value); }
        }
        decimal fLength;
        public decimal Length
        {
            get { return fLength; }
            set { SetPropertyValue<decimal>("Length", ref fLength, value); }
        }
        decimal fWidth;
        public decimal Width
        {
            get { return fWidth; }
            set { SetPropertyValue<decimal>("Width", ref fWidth, value); }
        }
        decimal fHeight;
        public decimal Height
        {
            get { return fHeight; }
            set { SetPropertyValue<decimal>("Height", ref fHeight, value); }
        }
        string fDimensionUnit;
        [Size(10)]
        public string DimensionUnit
        {
            get { return fDimensionUnit; }
            set { SetPropertyValue<string>("DimensionUnit", ref fDimensionUnit, value); }
        }
        public Package(Session session) : base(session) { }
        public Package() : base(new Session()) { }
        public override void AfterConstruction() { base.AfterConstruction(); }


    }


    public partial class PackageAlias : XPCustomObject
    {
        int fPackageId;
        [Key(true)]
        public int PackageId
        {
            get { return fPackageId; }
            set { SetPropertyValue<int>("PackageId", ref fPackageId, value); }
        }

        string fUnitOfMeasure;
        [Size(10)]
        public string UnitOfMeasure
        {
            get { return fUnitOfMeasure; }
            set { SetPropertyValue<string>("UnitOfMeasure", ref fUnitOfMeasure, value); }
        }

        Nullable<int> fBranchId;
        public Nullable<int> HostBranchId
        {
            get { return fBranchId; }
            set { SetPropertyValue<Nullable<int>>("HostBranchId", ref fBranchId, value); }
        }

        public PackageAlias(Session session) : base(session) { }
        public PackageAlias() : base(new Session()) { }
        public override void AfterConstruction() { base.AfterConstruction(); }

        public static PackageAlias GetByPackageIdAndHostBranchId(int packageId, int hostBranchId, Session session = null)
        {
            if (session == null)
            { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }


            var op1 = new BinaryOperator("PackageId", packageId, BinaryOperatorType.Equal);
            var op2 = new BinaryOperator("HostBranchId", hostBranchId, BinaryOperatorType.Equal);


            XPCollection packageAliasList = new XPCollection(session, typeof(PackageAlias), GroupOperator.Combine(GroupOperatorType.And, op1, op2));
            if (packageAliasList.Count > 0)
                return packageAliasList[0] as PackageAlias;
            return null;
        }
    }



    public partial class ClientDiscount : XPCustomObject
    {
        string fClientType;
        [Key]
        [Size(10)]
        public string ClientType
        {
            get { return fClientType; }
            set { SetPropertyValue<string>("ClientType", ref fClientType, value); }
        }
        decimal fDiscountRate;
        public decimal DiscountRate
        {
            get { return fDiscountRate; }
            set { SetPropertyValue<decimal>("DiscountRate", ref fDiscountRate, value); }
        }
        decimal fMinimumPurchase;
        public decimal MinimumPurchase
        {
            get { return fMinimumPurchase; }
            set { SetPropertyValue<decimal>("MinimumPurchase", ref fMinimumPurchase, value); }
        }
        decimal fMaximumPuchase;
        public decimal MaximumPuchase
        {
            get { return fMaximumPuchase; }
            set { SetPropertyValue<decimal>("MaximumPuchase", ref fMaximumPuchase, value); }
        }
        public ClientDiscount(Session session) : base(session) { }
        public ClientDiscount() : base(new Session()) { }
        public override void AfterConstruction() { base.AfterConstruction(); }
    }

    public partial class StockInventory : XPCustomObject
    {
        int fStockInventoryId;
        [Key(true)]
        public int StockInventoryId
        {
            get { return fStockInventoryId; }
            set { SetPropertyValue<int>("StockInventoryId", ref fStockInventoryId, value); }
        }
        Nullable<int> fWarehouseId;
        public Nullable<int> WarehouseId
        {
            get { return fWarehouseId; }
            set { SetPropertyValue<Nullable<int>>("WarehouseId", ref fWarehouseId, value); }
        }

        Nullable<int> fProviderId;
        public Nullable<int> ProviderId
        {
            get { return fProviderId; }
            set { SetPropertyValue<Nullable<int>>("ProviderId", ref fProviderId, value); }
        }

        string fTag;
        [Size(50)]
        public string Tag
        {
            get { return fTag; }
            set { SetPropertyValue<string>("Tag", ref fTag, value); }
        }
        int fStockId;
        public int StockId
        {
            get { return fStockId; }
            set { SetPropertyValue<int>("StockId", ref fStockId, value); }
        }

        string fBarcode;
        [Size(15)]
        public string Barcode
        {
            get { return fBarcode; }
            set { SetPropertyValue<string>("Barcode", ref fBarcode, value); }
        }

        Nullable<int> fPackageId;
        public Nullable<int> PackageId
        {
            get { return fPackageId; }
            set { SetPropertyValue<Nullable<int>>("PackageId", ref fPackageId, value); }
        }
        int fStockLocationId;
        public int StockLocationId
        {
            get { return fStockLocationId; }
            set { SetPropertyValue<int>("StockLocationId", ref fStockLocationId, value); }
        }
        decimal fOnHand;
        public decimal OnHand
        {
            get { return fOnHand; }
            set { SetPropertyValue<decimal>("OnHand", ref fOnHand, value); }
        }
        decimal fUnitCost;
        public decimal UnitCost
        {
            get { return fUnitCost; }
            set { SetPropertyValue<decimal>("UnitCost", ref fUnitCost, value); }
        }

        decimal fAddedCost;
        public decimal AddedCost
        {
            get { return fAddedCost; }
            set { SetPropertyValue<decimal>("AddedCost", ref fAddedCost, value); }
        }


        decimal? fAverageCost;
        public decimal? AverageCost
        {
            get { return fAverageCost; }
            set { SetPropertyValue<decimal?>("AverageCost", ref fAverageCost, value); }
        }
        decimal? fFIFOCost;
        public decimal? FIFOCost
        {
            get { return fFIFOCost; }
            set { SetPropertyValue<decimal?>("FIFOCost", ref fFIFOCost, value); }
        }
        decimal? fLIFOCost;
        public decimal? LIFOCost
        {
            get { return fLIFOCost; }
            set { SetPropertyValue<decimal?>("LIFOCost", ref fLIFOCost, value); }
        }

        decimal? fLastPurchaseCost;
        public decimal? LastPurchaseCost
        {
            get { return fLastPurchaseCost; }
            set { SetPropertyValue<decimal?>("LastPurchaseCost", ref fLastPurchaseCost, value); }
        }

        decimal fRetailPrice;
        public decimal RetailPrice
        {
            get { return fRetailPrice; }
            set { SetPropertyValue<decimal>("RetailPrice", ref fRetailPrice, value); }
        }
        bool fIsRetailPriceVATExclusive;
        public bool IsRetailPriceVATExclusive
        {
            get { return fIsRetailPriceVATExclusive; }
            set { SetPropertyValue<bool>("IsRetailPriceVATExclusive", ref fIsRetailPriceVATExclusive, value); }
        }
        decimal fWholesalePrice;
        public decimal WholesalePrice
        {
            get { return fWholesalePrice; }
            set { SetPropertyValue<decimal>("WholesalePrice", ref fWholesalePrice, value); }
        }
        bool fIsConsigned;
        public bool IsConsigned
        {
            get { return fIsConsigned; }
            set { SetPropertyValue<bool>("IsConsigned", ref fIsConsigned, value); }
        }
        decimal fCashPrice;
        public decimal CashPrice
        {
            get { return fCashPrice; }
            set { SetPropertyValue<decimal>("CashPrice", ref fCashPrice, value); }
        }
        decimal fTermPrice;
        public decimal TermPrice
        {
            get { return fTermPrice; }
            set { SetPropertyValue<decimal>("TermPrice", ref fTermPrice, value); }
        }
        int? fLastStockMovementId;
        public int? LastStockMovementId
        {
            get { return fLastStockMovementId; }
            set { SetPropertyValue<int?>("LastStockMovementId", ref fLastStockMovementId, value); }
        }


        public bool IsQtyOnHandWeightBased
        { get; set; }

        bool fIsOnline;
        public bool IsOnline
        {
            get { return fIsOnline; }
            set { SetPropertyValue<bool>("IsOnline", ref fIsOnline, value); }
        }

        bool fIsGiveNoDiscount;
        public bool IsGiveNoDiscount
        {
            get { return fIsGiveNoDiscount; }
            set { SetPropertyValue<bool>("IsGiveNoDiscount", ref fIsGiveNoDiscount, value); }
        }

        bool fHasExInclusion;
        public bool HasExInclusion
        {
            get { return fHasExInclusion; }
            set { SetPropertyValue<bool>("HasExInclusion", ref fHasExInclusion, value); }
        }

        bool fIsForSale;
        public bool IsForSale
        {
            get { return fIsForSale; }
            set { SetPropertyValue<bool>("IsForSale", ref fIsForSale, value); }
        }

        int? fExInclusionId;
        public int? ExInclusionId
        {
            get { return fExInclusionId; }
            set { SetPropertyValue<int?>("ExInclusionId", ref fExInclusionId, value); }
        }

        private bool _IsActive;
        private decimal _POSSoldAmount;
        private decimal _POSQtySold;
        private decimal _POSPrice;
        private decimal _POSLastLevel;
        private decimal _POSLatestLevel;
        private string _ItemCode;
        [Size(16)]

        public string ItemCode
        {
            get
            {
                return _ItemCode;
            }
            set
            {
                SetPropertyValue("ItemCode", ref _ItemCode, value);
            }
        }

        public decimal POSSoldAmount
        {
            get
            {
                return _POSSoldAmount;
            }
            set
            {
                SetPropertyValue("POSSoldAmount", ref _POSSoldAmount, value);
            }
        }

        public decimal POSQtySold
        {
            get
            {
                return _POSQtySold;
            }
            set
            {
                SetPropertyValue("POSQtySold", ref _POSQtySold, value);
            }
        }

        public decimal POSPrice
        {
            get
            {
                return _POSPrice;
            }
            set
            {
                SetPropertyValue("POSPrice", ref _POSPrice, value);
            }
        }

        public decimal POSLastLevel
        {
            get
            {
                return _POSLastLevel;
            }
            set
            {
                SetPropertyValue("POSLastLevel", ref _POSLastLevel, value);
            }
        }
        public decimal POSLatestLevel
        {
            get
            {
                return _POSLatestLevel;
            }
            set
            {
                SetPropertyValue("POSLatestLevel", ref _POSLatestLevel, value);
            }
        }

        public bool IsActive
        {
            get
            {
                return _IsActive;
            }
            set
            {
                SetPropertyValue("IsActive", ref _IsActive, value);
            }
        }


        DateTime fExpiryDate;
        public DateTime ExpiryDate
        {
            get { return fExpiryDate; }
            set { SetPropertyValue<DateTime>("ExpiryDate", ref fExpiryDate, value); }
        }

        int? hostBranchId;
        public int? HostBranchId
        {
            get => hostBranchId;
            set => SetPropertyValue(nameof(HostBranchId), ref hostBranchId, value);
        }


        public StockInventory(Session session) : base(session) { }
        public StockInventory() : base(new Session()) { }
        public override void AfterConstruction() { base.AfterConstruction(); }
    }

    public partial class Cashier : XPCustomObject
    {
        int fCashierId;
        [Key(true)]
        public int CashierId
        {
            get { return fCashierId; }
            set { SetPropertyValue<int>("CashierId", ref fCashierId, value); }
        }
        int fEmployeeId;
        public int EmployeeId
        {
            get { return fEmployeeId; }
            set { SetPropertyValue<int>("EmployeeId", ref fEmployeeId, value); }
        }
        short fCashRegisterId;
        public short CashRegisterId
        {
            get { return fCashRegisterId; }
            set { SetPropertyValue<short>("CashRegisterId", ref fCashRegisterId, value); }
        }

        int fPersonnelId;
        public int PersonnelId
        {
            get { return fPersonnelId; }
            set { SetPropertyValue<int>("PersonnelId", ref fPersonnelId, value); }
        }

        bool fIsActive;
        public bool IsActive
        {
            get { return fIsActive; }
            set { SetPropertyValue<bool>("IsActive", ref fIsActive, value); }
        }
        DateTime fGrantAccessDate;
        public DateTime GrantAccessDate
        {
            get { return fGrantAccessDate; }
            set { SetPropertyValue<DateTime>("GrantAccessDate", ref fGrantAccessDate, value); }
        }
        DateTime fRevokeAccessDate;
        public DateTime RevokeAccessDate
        {
            get { return fRevokeAccessDate; }
            set { SetPropertyValue<DateTime>("RevokeAccessDate", ref fRevokeAccessDate, value); }
        }
        public Cashier(Session session) : base(session) { }
        public Cashier() : base(new Session()) { }
        public override void AfterConstruction() { base.AfterConstruction(); }
    }

    public partial class Warehouse : XPCustomObject
    {
        int fWarehouseID;
        [Key(true)]
        public int WarehouseID
        {
            get { return fWarehouseID; }
            set { SetPropertyValue<int>("WarehouseID", ref fWarehouseID, value); }
        }
        string fAddress;
        [Size(50)]
        public string Address
        {
            get { return fAddress; }
            set { SetPropertyValue<string>("Address", ref fAddress, value); }
        }
        string fLocation;
        [Size(50)]
        public string Location
        {
            get { return fLocation; }
            set { SetPropertyValue<string>("Location", ref fLocation, value); }
        }
        string fLocationType;
        [Size(10)]
        public string LocationType
        {
            get { return fLocationType; }
            set { SetPropertyValue<string>("LocationType", ref fLocationType, value); }
        }

        int? hostBranchId;

        public int? HostBranchId
        {
            get => hostBranchId;
            set => SetPropertyValue(nameof(HostBranchId), ref hostBranchId, value);
        }

        public Warehouse(Session session) : base(session) { }
        public Warehouse() : base(new Session()) { }
        public override void AfterConstruction() { base.AfterConstruction(); }
    }

    public partial class SalesOrder : XPCustomObject
    {
        int fSalesOrderId;
        [Key(true)]
        public int SalesOrderId
        {
            get { return fSalesOrderId; }
            set { SetPropertyValue<int>("SalesOrderId", ref fSalesOrderId, value); }
        }
        int fDocumentId;
        public int DocumentId
        {
            get { return fDocumentId; }
            set { SetPropertyValue<int>("DocumentId", ref fDocumentId, value); }
        }

        Nullable<int> fCustomerId;
        public Nullable<int> CustomerId
        {
            get { return fCustomerId; }
            set { SetPropertyValue<Nullable<int>>("CustomerId", ref fCustomerId, value); }
        }


        int fTransactionLogId;
        public int TransactionLogId
        {
            get { return fTransactionLogId; }
            set { SetPropertyValue<int>("TransactionLogId", ref fTransactionLogId, value); }
        }
        int? fHostBranchId;
        public int? HostBranchId
        {
            get { return fHostBranchId; }
            set { SetPropertyValue<int?>("HostBranchId", ref fHostBranchId, value); }
        }
        string fReferenceDoc;
        [Size(25)]
        public string ReferenceDoc
        {
            get { return fReferenceDoc; }
            set { SetPropertyValue<string>("ReferenceDoc", ref fReferenceDoc, value); }
        }

        DateTime fDocReceiptDate;
        public DateTime DocReceiptDate
        {
            get { return fDocReceiptDate; }
            set { SetPropertyValue<DateTime>("DocReceiptDate", ref fDocReceiptDate, value); }
        }


        DateTime fTransactionDate;
        public DateTime TransactionDate
        {
            get { return fTransactionDate; }
            set { SetPropertyValue<DateTime>("TransactionDate", ref fTransactionDate, value); }
        }

        decimal fGrossAmount;
        public decimal GrossAmount
        {
            get { return fGrossAmount; }
            set { SetPropertyValue<decimal>("GrossAmount", ref fGrossAmount, value); }
        }

        decimal fTotalDiscount;
        public decimal TotalDiscount
        {
            get { return fTotalDiscount; }
            set { SetPropertyValue<decimal>("TotalDiscount", ref fTotalDiscount, value); }
        }
        decimal fNetAmount;
        public decimal NetAmount
        {
            get { return fNetAmount; }
            set { SetPropertyValue<decimal>("NetAmount", ref fNetAmount, value); }
        }

        SalesPerson fSellerId;
        public SalesPerson SellerId
        {
            get { return fSellerId; }
            set { SetPropertyValue<SalesPerson>("SellerId", ref fSellerId, value); }
        }
        int fSellerEmpId;
        public int SellerPersonnelId
        {
            get { return fSellerEmpId; }
            set { SetPropertyValue<int>("SellerPersonnelId", ref fSellerEmpId, value); }
        }
        bool fIsCancelled;
        public bool IsCancelled
        {
            get { return fIsCancelled; }
            set { SetPropertyValue<bool>("IsCancelled", ref fIsCancelled, value); }
        }

        bool fIsServed;
        public bool IsServed
        {
            get { return fIsServed; }
            set { SetPropertyValue<bool>("IsServed", ref fIsServed, value); }
        }

        TransactionLog fTransactionId;
        public TransactionLog TransactionId
        {
            get { return fTransactionId; }
            set { SetPropertyValue<TransactionLog>("TransactionId", ref fTransactionId, value); }
        }

        int fSalesHeaderId;
        public int SalesHeaderId
        {
            get { return fSalesHeaderId; }
            set { SetPropertyValue<int>("SalesHeaderId", ref fSalesHeaderId, value); }
        }

        int? fProviderId;
        public int? ProviderId
        {
            get { return fProviderId; }
            set { SetPropertyValue<int?>("ProviderId", ref fProviderId, value); }
        }
        int? fPersonnelId;
        public int? PersonnelId
        {
            get { return fPersonnelId; }
            set { SetPropertyValue<int?>("PersonnelId", ref fPersonnelId, value); }
        }
        int? fContactId;
        public int? ContactId
        {
            get { return fContactId; }
            set { SetPropertyValue<int?>("ContactId", ref fContactId, value); }
        }

        int? fClientId;
        public int? ClientId
        {
            get { return fClientId; }
            set { SetPropertyValue<int?>("ClientId", ref fClientId, value); }
        }

        int? fMemberId;
        public int? MemberId
        {
            get { return fMemberId; }
            set { SetPropertyValue<int?>("MemberId", ref fMemberId, value); }
        }

        int? fBranchId;
        public int? BranchId
        {
            get { return fBranchId; }
            set { SetPropertyValue<int?>("BranchId", ref fBranchId, value); }
        }

        int? fSubsidiaryAccountId;
        public int? SubsidiaryAccountId
        {
            get { return fSubsidiaryAccountId; }
            set { SetPropertyValue<int?>("SubsidiaryAccountId", ref fSubsidiaryAccountId, value); }
        }

        string fRemarks;
        [Size(254)]
        public string Remarks
        {
            get { return fRemarks; }
            set { SetPropertyValue<string>("Remarks", ref fRemarks, value); }
        }

        int? fCostCenterId;
        public int? CostCenterId
        {
            get { return fCostCenterId; }
            set { SetPropertyValue<int?>("CostCenterId", ref fCostCenterId, value); }
        }

        int? fDepartmentId;
        public int? DepartmentId
        {
            get { return fDepartmentId; }
            set { SetPropertyValue<int?>("DepartmentId", ref fDepartmentId, value); }
        }

        int? fDivisionId;
        public int? DivisionId
        {
            get { return fDivisionId; }
            set { SetPropertyValue<int?>("DivisionId", ref fDivisionId, value); }
        }
        int? fSectionId;
        public int? SectionId
        {
            get { return fSectionId; }
            set { SetPropertyValue<int?>("SectionId", ref fSectionId, value); }
        }


        int? fPaymentTerms;
        public int? PaymentTerms
        {
            get { return fPaymentTerms; }
            set { SetPropertyValue<int?>("PaymentTerms", ref fPaymentTerms, value); }
        }

        char fSalesType;
        public char SalesType
        {
            get { return fSalesType; }
            set { SetPropertyValue<char>("SalesType", ref fSalesType, value); }
        }

        byte? fStatus;
        public byte? Status
        {
            get { return fStatus; }
            set { SetPropertyValue<byte?>("Status", ref fStatus, value); }
        }
        public SalesOrder(Session session) : base(session) { }
        public SalesOrder() : base(new Session()) { }
        public override void AfterConstruction() { base.AfterConstruction(); }
    }

    public partial class SalesReturn : XPCustomObject
    {
        int fSalesReturnId;
        [Key(true)]
        public int SalesReturnId
        {
            get { return fSalesReturnId; }
            set { SetPropertyValue<int>("SalesReturnId", ref fSalesReturnId, value); }
        }
        int fDocumentId;
        public int DocumentId
        {
            get { return fDocumentId; }
            set { SetPropertyValue<int>("DocumentId", ref fDocumentId, value); }
        }
        DateTime fTransactionDate;
        public DateTime TransactionDate
        {
            get { return fTransactionDate; }
            set { SetPropertyValue<DateTime>("TransactionDate", ref fTransactionDate, value); }
        }

        Nullable<int> fCustomerId;
        public Nullable<int> CustomerId
        {
            get { return fCustomerId; }
            set { SetPropertyValue<Nullable<int>>("CustomerId", ref fCustomerId, value); }
        }
        int? fContactId;
        public int? ContactId
        {
            get { return fContactId; }
            set { SetPropertyValue<int?>("ContactId", ref fContactId, value); }
        }
        int? fPersonnelId;
        public int? PersonnelId
        {
            get { return fPersonnelId; }
            set { SetPropertyValue<int?>("PersonnelId", ref fPersonnelId, value); }
        }

        int? fClientId;
        public int? ClientId
        {
            get { return fClientId; }
            set { SetPropertyValue<int?>("ClientId", ref fClientId, value); }
        }

        int? fProviderId;
        public int? ProviderId
        {
            get { return fProviderId; }
            set { SetPropertyValue<int?>("ProviderId", ref fProviderId, value); }
        }

        int? fMemberId;
        public int? MemberId
        {
            get { return fMemberId; }
            set { SetPropertyValue<int?>("MemberId", ref fMemberId, value); }
        }


        int? fBranchId;
        public int? BranchId
        {
            get { return fBranchId; }
            set { SetPropertyValue<int?>("BranchId", ref fBranchId, value); }
        }
        int? fSubsidiaryAccountId;
        public int? SubsidiaryAccountId
        {
            get { return fSubsidiaryAccountId; }
            set { SetPropertyValue<int?>("SubsidiaryAccountId", ref fSubsidiaryAccountId, value); }
        }

        int? fSaleId;
        public int? SalesHeaderId
        {
            get { return fSaleId; }
            set { SetPropertyValue<int?>("SalesHeaderId", ref fSaleId, value); }
        }
        int fReceivedBy;
        public int ReceivedBy
        {
            get { return fReceivedBy; }
            set { SetPropertyValue<int>("ReceivedBy", ref fReceivedBy, value); }
        }
        StockReturnType fReturnType;
        [Size(2)]
        public StockReturnType ReturnType
        {
            get { return fReturnType; }
            set { SetPropertyValue<StockReturnType>("ReturnType", ref fReturnType, value); }
        }
        decimal fTotalCost;
        public decimal TotalCost
        {
            get { return fTotalCost; }
            set { SetPropertyValue<decimal>("TotalCost", ref fTotalCost, value); }
        }
        bool fIsCancelled;
        public bool IsCancelled
        {
            get { return fIsCancelled; }
            set { SetPropertyValue<bool>("IsCancelled", ref fIsCancelled, value); }
        }
        int fTransactionId;
        public int TransactionId
        {
            get { return fTransactionId; }
            set { SetPropertyValue<int>("TransactionId", ref fTransactionId, value); }
        }

        int? fCostCenterId;
        public int? CostCenterId
        {
            get { return fCostCenterId; }
            set { SetPropertyValue<int?>("CostCenterId", ref fCostCenterId, value); }
        }

        int? fHostBranchId;
        public int? HostBranchId
        {
            get { return fHostBranchId; }
            set { SetPropertyValue<int?>("HostBranchId", ref fHostBranchId, value); }
        }

        private Nullable<int> _PurchaseOrderId;

        public Nullable<int> PurchaseOrderId
        {
            get
            {
                return _PurchaseOrderId;
            }
            set
            {
                SetPropertyValue<Nullable<int>>("PurchaseOrderId", ref _PurchaseOrderId, value);
            }
        }

        string fReferenceDoc;
        [Size(25)]
        public string ReferenceDoc
        {
            get { return fReferenceDoc; }
            set { SetPropertyValue<string>("ReferenceDoc", ref fReferenceDoc, value); }
        }

        DateTime _DueDate;
        public DateTime DueDate
        {
            get
            {
                return _DueDate;
            }
            set
            {
                SetPropertyValue("DueDate", ref _DueDate, value);
            }
        }
        int fStockReceivedBy;
        public int StockReceivedBy
        {
            get { return fStockReceivedBy; }
            set { SetPropertyValue<int>("StockReceivedBy", ref fStockReceivedBy, value); }
        }
     

        int? fDeliveryId;
        public int? DeliveryId
        {
            get { return fDeliveryId; }
            set { SetPropertyValue<int?>("DeliveryId", ref fDeliveryId, value); }
        }

        bool fIsConsignment;
        public bool IsConsignment
        {
            get { return fIsConsignment; }
            set { SetPropertyValue<bool>("IsConsignment", ref fIsConsignment, value); }
        }
     

        decimal fFreightCharge;
        //[ColumnDefaultValue(0)]
        public decimal FreightCharge
        {
            get { return fFreightCharge; }
            set { SetPropertyValue<decimal>("FreightCharge", ref fFreightCharge, value); }
        }

        decimal fDiscount;
        //[ColumnDefaultValue(0)]
        public decimal Discount
        {
            get { return fDiscount; }
            set { SetPropertyValue<decimal>("Discount", ref fDiscount, value); }
        }

        int? fCM_VoucherId;
        public int? CM_VoucherId
        {
            get { return fCM_VoucherId; }
            set { SetPropertyValue<int?>("CM_VoucherId", ref fCM_VoucherId, value); }
        }

        string fCM_VoucherIds;
        public string CM_VoucherIds
        {
            get { return fCM_VoucherIds; }
            set { SetPropertyValue<string>("CM_VoucherIds", ref fCM_VoucherIds, value); }
        }

        int? fFreight_VoucherId;
        public int? Freight_VoucherId
        {
            get { return fFreight_VoucherId; }
            set { SetPropertyValue<int?>("Freight_VoucherId", ref fFreight_VoucherId, value); }
        }

        bool fIsFreightPartial;
        public bool IsFreightPartial
        {
            get { return fIsFreightPartial; }
            set { SetPropertyValue<bool>("IsFreightPartial", ref fIsFreightPartial, value); }
        }      

        string fRemarks;
        [Size(100)]
        public string Remarks
        {
            get { return fRemarks; }
            set { SetPropertyValue<string>("Remarks", ref fRemarks, value); }
        }

        byte? fStatus;
        public byte? Status
        {
            get { return fStatus; }
            set { SetPropertyValue<byte?>("Status", ref fStatus, value); }
        }


        int? fDepartmentId;
        public int? DepartmentId
        {
            get { return fDepartmentId; }
            set { SetPropertyValue<int?>("DepartmentId", ref fDepartmentId, value); }
        }

        int? fDivisionId;
        public int? DivisionId
        {
            get { return fDivisionId; }
            set { SetPropertyValue<int?>("DivisionId", ref fDivisionId, value); }
        }
        int? fSectionId;
        public int? SectionId
        {
            get { return fSectionId; }
            set { SetPropertyValue<int?>("SectionId", ref fSectionId, value); }
        }

        public SalesReturn(Session session) : base(session) { }
        public SalesReturn() : base(new Session()) { }
        public override void AfterConstruction() { base.AfterConstruction(); }
      
    }


    public partial class SalesReturnDetail : XPCustomObject
    {
        int fSalesReturnDetailId;
        [Key(true)]
        public int SalesReturnDetailId
        {
            get { return fSalesReturnDetailId; }
            set { SetPropertyValue<int>("SalesReturnDetailId", ref fSalesReturnDetailId, value); }
        }
       int fSalesReturnId;
        public int SalesReturnId
        {
            get { return fSalesReturnId; }
            set { SetPropertyValue<int>("SalesReturnId", ref fSalesReturnId, value); }
        }
        Nullable<int> fPurchaseOrderStockId;
        public Nullable<int> PurchaseOrderStockId
        {
            get { return fPurchaseOrderStockId; }
            set { SetPropertyValue<Nullable<int>>("PurchaseOrderStockId", ref fPurchaseOrderStockId, value); }
        }
        Nullable<int> fPackageId;
        public Nullable<int> PackageId
        {
            get { return fPackageId; }
            set { SetPropertyValue<Nullable<int>>("PackageId", ref fPackageId, value); }
        }
        Nullable<int> fStockId;
        public Nullable<int> StockId
        {
            get { return fStockId; }
            set { SetPropertyValue<Nullable<int>>("StockId", ref fStockId, value); }
        }

        int? fStockMovementId;
        public int? StockMovementId
        {
            get { return fStockMovementId; }
            set { SetPropertyValue<int?>("StockMovementId", ref fStockMovementId, value); }
        }

        DateTime fReceiptDate;
        public DateTime ReceiptDate
        {
            get { return fReceiptDate; }
            set { SetPropertyValue<DateTime>("ReceiptDate", ref fReceiptDate, value); }
        }
        decimal fQuantityIn;
        public decimal QuantityIn
        {
            get { return fQuantityIn; }
            set { SetPropertyValue<decimal>("QuantityIn", ref fQuantityIn, value); }
        }
        string fUnitOfMeasure;
        [Size(10)]
        public string UnitOfMeasure
        {
            get { return fUnitOfMeasure; }
            set { SetPropertyValue<string>("UnitOfMeasure", ref fUnitOfMeasure, value); }
        }
        decimal fUnitCost;
        public decimal UnitCost
        {
            get { return fUnitCost; }
            set { SetPropertyValue<decimal>("UnitCost", ref fUnitCost, value); }
        }

        decimal fUnitPrice;
        public decimal UnitPrice
        {
            get { return fUnitPrice; }
            set { SetPropertyValue<decimal>("UnitPrice", ref fUnitPrice, value); }
        }


        decimal? fUnitCostTaxExcluded;
        public decimal? UnitCostTaxExcluded
        {
            get { return fUnitCostTaxExcluded; }
            set { SetPropertyValue<decimal?>("UnitCostTaxExcluded", ref fUnitCostTaxExcluded, value); }
        }
        decimal? fUnitCostTax;
        public decimal? UnitCostTax
        {
            get { return fUnitCostTax; }
            set { SetPropertyValue<decimal?>("UnitCostTax", ref fUnitCostTax, value); }
        }

        decimal? fUnitCostTaxIncluded;
        public decimal? UnitCostTaxIncluded
        {
            get { return fUnitCostTaxIncluded; }
            set { SetPropertyValue<decimal?>("UnitCostTaxIncluded", ref fUnitCostTaxIncluded, value); }
        }
        decimal? fPackedUnitCostTaxIncluded;
        public decimal? PackedUnitCostTaxIncluded
        {
            get { return fPackedUnitCostTaxIncluded; }
            set
            {
                SetPropertyValue<decimal?>("PackedUnitCostTaxIncluded", ref fPackedUnitCostTaxIncluded, value);
            }
        }

        decimal? fPackedUnitCostTaxExcluded;
        public decimal? PackedUnitCostTaxExcluded
        {
            get { return fPackedUnitCostTaxExcluded; }
            set { SetPropertyValue<decimal?>("PackedUnitCostTaxExcluded", ref fPackedUnitCostTaxExcluded, value); }
        }

        decimal fTotalCost;
        public decimal TotalCost
        {
            get { return fTotalCost; }
            set { SetPropertyValue<decimal>("TotalCost", ref fTotalCost, value); }
        }

        decimal? fTotalCostTaxExcluded;
        public decimal? TotalCostTaxExcluded
        {
            get { return fTotalCostTaxExcluded; }
            set { SetPropertyValue<decimal?>("TotalCostTaxExcluded", ref fTotalCostTaxExcluded, value); }
        }
        decimal? fPackedTotalCostTaxExcluded;
        public decimal? PackedTotalCostTaxExcluded
        {
            get { return fPackedTotalCostTaxExcluded; }
            set { SetPropertyValue<decimal?>("PackedTotalCostTaxExcluded", ref fPackedTotalCostTaxExcluded, value); }
        }
        decimal? fVATAmount;
        public decimal? VATAmount
        {
            get { return fVATAmount; }
            set { SetPropertyValue<decimal?>("VATAmount", ref fVATAmount, value); }
        }

        decimal? fTotalCostTaxIncluded;
        public decimal? TotalCostTaxIncluded
        {
            get { return fTotalCostTaxIncluded; }
            set { SetPropertyValue<decimal?>("TotalCostTaxIncluded", ref fTotalCostTaxIncluded, value); }
        }
        decimal? fPackedTotalCostTaxIncluded;
        public decimal? PackedTotalCostTaxIncluded
        {
            get { return fPackedTotalCostTaxIncluded; }
            set { SetPropertyValue<decimal?>("PackedTotalCostTaxIncluded", ref fPackedTotalCostTaxIncluded, value); }
        }

        int? fInventoryId;
        public int? InventoryId
        {
            get { return fInventoryId; }
            set { SetPropertyValue<int?>("InventoryId", ref fInventoryId, value); }
        }

        int fSalesDetailId;
        public int SalesDetailId
        {
            get { return fSalesDetailId; }
            set { SetPropertyValue<int>("SalesDetailId", ref fSalesDetailId, value); }
        }

        bool fIsCancelled;
        public bool IsCancelled
        {
            get { return fIsCancelled; }
            set { SetPropertyValue<bool>("IsCancelled", ref fIsCancelled, value); }
        }

        string fSerialNumbers;
        [Size(SizeAttribute.Unlimited)]
        public string SerialNumbers
        {
            get { return fSerialNumbers; }
            set { SetPropertyValue<string>("SerialNumbers", ref fSerialNumbers, value); }
        }

        decimal fFreightCharge;
        //[ColumnDefaultValue(0)]
        public decimal FreightCharge
        {
            get { return fFreightCharge; }
            set { SetPropertyValue<decimal>("FreightCharge", ref fFreightCharge, value); }
        }

        decimal fFreightOutCharge;
        //[ColumnDefaultValue(0)]
        public decimal FreightOutCharge
        {
            get { return fFreightOutCharge; }
            set { SetPropertyValue<decimal>("FreightOutCharge", ref fFreightOutCharge, value); }
        }

        decimal fDiscount;
        //[ColumnDefaultValue(0)]
        public decimal Discount
        {
            get { return fDiscount; }
            set { SetPropertyValue<decimal>("Discount", ref fDiscount, value); }
        }

        string fDeliveryPlace;
        public string DeliveryPlace
        {
            get { return fDeliveryPlace; }
            set { SetPropertyValue<string>("DeliveryPlace", ref fDeliveryPlace, value); }
        }

        string fRemarks;
        public string Remarks
        {
            get { return fRemarks; }
            set { SetPropertyValue<string>("Remarks", ref fRemarks, value); }
        }

        Nullable<int> fFormulationId;
        public Nullable<int> FormulationId
        {
            get { return fFormulationId; }
            set { SetPropertyValue<Nullable<int>>("FormulationId", ref fFormulationId, value); }
        }

        bool fIsUnitCostTaxIncluded;
        public bool IsUnitCostTaxIncluded
        {
            get { return fIsUnitCostTaxIncluded; }
            set { SetPropertyValue<bool>("IsUnitCostTaxIncluded", ref fIsUnitCostTaxIncluded, value); }
        }

        int? fDeliveryDetailId;
        public int? DeliveryDetailId
        {
            get { return fDeliveryDetailId; }
            set { SetPropertyValue<int?>("DeliveryDetailId", ref fDeliveryDetailId, value); }
        }

        int? fPrepaymentVoucherId;
        public int? PrepaymentVoucherId
        {
            get { return fPrepaymentVoucherId; }
            set { SetPropertyValue<int?>("PrepaymentVoucherId", ref fPrepaymentVoucherId, value); }
        }

        int? fLiquidationVoucherId;
        public int? LiquidationVoucherId
        {
            get { return fLiquidationVoucherId; }
            set { SetPropertyValue<int?>("LiquidationVoucherId", ref fLiquidationVoucherId, value); }
        }

        int? fAP_VoucherId;
        public int? AP_VoucherId
        {
            get { return fAP_VoucherId; }
            set { SetPropertyValue<int?>("AP_VoucherId", ref fAP_VoucherId, value); }
        }

        int? fSalesVoucherId;
        public int? SalesVoucherId
        {
            get { return fSalesVoucherId; }
            set { SetPropertyValue<int?>("SalesVoucherId", ref fSalesVoucherId, value); }
        }

        int? fAdjustmentVoucherId;
        public int? AdjustmentVoucherId
        {
            get { return fAdjustmentVoucherId; }
            set { SetPropertyValue<int?>("AdjustmentVoucherId", ref fAdjustmentVoucherId, value); }
        }

        DateTime fExpiryDate;
        public DateTime ExpiryDate
        {
            get { return fExpiryDate; }
            set { SetPropertyValue<DateTime>("ExpiryDate", ref fExpiryDate, value); }
        }

        int? fPurchaseRequestDetailId;
        public int? PurchaseRequestDetailId
        {
            get { return fPurchaseRequestDetailId; }
            set { SetPropertyValue<int?>("PurchaseRequestDetailId", ref fPurchaseRequestDetailId, value); }
        }

        int? fCostCenterId;
        public int? CostCenterId
        {
            get { return fCostCenterId; }
            set { SetPropertyValue<int?>("CostCenterId", ref fCostCenterId, value); }
        }


        decimal? fUnitPriceDiscount;
        public decimal? UnitPriceDiscount
        {
            get { return fUnitPriceDiscount; }
            set { SetPropertyValue<decimal?>("UnitPriceDiscount", ref fUnitPriceDiscount, value); }
        }



      

        decimal fUnitPriceTaxExcluded;
        [ColumnDefaultValue(0)]
        public decimal UnitPriceTaxExcluded
        {
            get { return fUnitPriceTaxExcluded; }
            set { SetPropertyValue<decimal>("UnitPriceTaxExcluded", ref fUnitPriceTaxExcluded, value); }
        }


        decimal fTotalPrice;
        public decimal TotalPrice
        {
            get { return fTotalPrice; }
            set { SetPropertyValue<decimal>("TotalPrice", ref fTotalPrice, value); }
        }
        decimal fUnitSalesTax;
        [ColumnDefaultValue(0)]
        public decimal UnitSalesTax
        {
            get { return fUnitSalesTax; }
            set { SetPropertyValue<decimal>("UnitSalesTax", ref fUnitSalesTax, value); }
        }
        decimal fTotalSalesTax;
        public decimal TotalSalesTax
        {
            get { return fTotalSalesTax; }
            set { SetPropertyValue<decimal>("TotalSalesTax", ref fTotalSalesTax, value); }
        }

     
        bool fItemIsCancelled;
        public bool ItemIsCancelled
        {
            get { return fItemIsCancelled; }
            set { SetPropertyValue<bool>("ItemIsCancelled", ref fItemIsCancelled, value); }
        }

        bool fIsTaxIncluded;
        public bool IsTaxIncluded
        {
            get { return fIsTaxIncluded; }
            set { SetPropertyValue<bool>("IsTaxIncluded", ref fIsTaxIncluded, value); }
        }
        bool fUnitPriceIsTaxIncluded;
        public bool UnitPriceIsTaxIncluded
        {
            get { return fUnitPriceIsTaxIncluded; }
            set { SetPropertyValue<bool>("UnitPriceIsTaxIncluded", ref fUnitPriceIsTaxIncluded, value); }
        }
        bool fIsZeroRate;
        public bool IsZeroRate
        {
            get { return fIsZeroRate; }
            set { SetPropertyValue<bool>("IsZeroRate", ref fIsZeroRate, value); }
        }
        bool fIsInventoryUpdated;
        public bool IsInventoryUpdated
        {
            get { return fIsInventoryUpdated; }
            set { SetPropertyValue<bool>("IsInventoryUpdated", ref fIsInventoryUpdated, value); }
        }

        decimal? fTotalPriceTaxIncluded;
        public decimal? TotalPriceTaxIncluded
        {
            get { return fTotalPriceTaxIncluded; }
            set { SetPropertyValue<decimal?>("TotalPriceTaxIncluded", ref fTotalPriceTaxIncluded, value); }
        }
        decimal? fTotalPriceTaxExcluded;
        public decimal? TotalPriceTaxExcluded
        {
            get { return fTotalPriceTaxExcluded; }
            set { SetPropertyValue<decimal?>("TotalPriceTaxExcluded", ref fTotalPriceTaxExcluded, value); }
        }

        public SalesReturnDetail(Session session) : base(session) { }
        public SalesReturnDetail() : base(new Session()) { }
        public override void AfterConstruction() { base.AfterConstruction(); }
    }




    //public partial class Employment : XPCustomObject
    //{
    //    string fEmploymentStatus;
    //    [Key]
    //    [Size(10)]
    //    public string EmploymentStatus
    //    {
    //        get { return fEmploymentStatus; }
    //        set { SetPropertyValue<string>("EmploymentStatus", ref fEmploymentStatus, value); }
    //    }
    //    public Employment(Session session) : base(session) { }
    //    public Employment() : base(new Session()) { }
    //    public override void AfterConstruction() { base.AfterConstruction(); }
    //}

    [DataContract]
    public partial class Personnel : XPCustomObject
    {
        private int? _BranchId;
        private byte[] _Signature;
        private int _LastPersonnelLedgerId;
        int fPersonnelId;
        [Key(true)]
        public int PersonnelId
        {
            get { return fPersonnelId; }
            set { SetPropertyValue<int>("PersonnelId", ref fPersonnelId, value); }
        }

        int? fResumeId;
        public int? ResumeId
        {
            get { return fResumeId; }
            set { SetPropertyValue<int?>("ResumeId", ref fResumeId, value); }
        }

        string fPersonName;
        [Size(75)]
        public string PersonName
        {
            get { return fPersonName; }
            set { SetPropertyValue<string>("PersonName", ref fPersonName, value); }
        }

        string fNickName;
        [Size(25)]
        public string NickName
        {
            get { return fNickName; }
            set { SetPropertyValue<string>("NickName", ref fNickName, value); }
        }


        char? fPersonnelType;
        public char? PersonnelType
        {
            get { return fPersonnelType; }
            set { SetPropertyValue<char?>("PersonnelType", ref fPersonnelType, value); }
        }
        string fLastName;
        [Size(40)]
        public string LastName
        {
            get { return fLastName; }
            set { SetPropertyValue<string>("LastName", ref fLastName, value); }
        }
        string fFirstName;
        [Size(40)]
        public string FirstName
        {
            get { return fFirstName; }
            set { SetPropertyValue<string>("FirstName", ref fFirstName, value); }
        }
        string fMiddleName;
        [Size(40)]
        public string MiddleName
        {
            get { return fMiddleName; }
            set { SetPropertyValue<string>("MiddleName", ref fMiddleName, value); }
        }
        string fNameSuffix;
        [Size(15)]
        public string NameSuffix
        {
            get { return fNameSuffix; }
            set { SetPropertyValue<string>("NameSuffix", ref fNameSuffix, value); }
        }

        int fJobPositionCode;
        public int JobPositionCode
        {
            get { return fJobPositionCode; }
            set { SetPropertyValue<int>("JobPositionCode", ref fJobPositionCode, value); }
        }
        string fTitle;
        [Size(30)]
        public string Title
        {
            get { return fTitle; }
            set { SetPropertyValue<string>("Title", ref fTitle, value); }
        }
        string fTitleOfCourtesy;
        [Size(25)]
        public string TitleOfCourtesy
        {
            get { return fTitleOfCourtesy; }
            set { SetPropertyValue<string>("TitleOfCourtesy", ref fTitleOfCourtesy, value); }
        }
        byte[] fPhoto;
        public byte[] Photo
        {
            get { return fPhoto; }
            set { SetPropertyValue<byte[]>("Photo", ref fPhoto, value); }
        }


        public byte[] Signature
        {
            get
            {
                return _Signature;
            }
            set
            {
                SetPropertyValue<byte[]>("Signature", ref _Signature, value);
            }
        }

        string fNotes;
        [Size(50)]
        public string Notes
        {
            get { return fNotes; }
            set { SetPropertyValue<string>("Notes", ref fNotes, value); }
        }
        Nullable<int> fCompanyId;
        public Nullable<int> CompanyId
        {
            get { return fCompanyId; }
            set { SetPropertyValue<Nullable<int>>("CompanyId", ref fCompanyId, value); }
        }
        Nullable<int> fContactInfoId;
        public Nullable<int> ContactInfoId
        {
            get { return fContactInfoId; }
            set { SetPropertyValue<Nullable<int>>("ContactInfoId", ref fContactInfoId, value); }
        }
        Nullable<int> fTransactionId;
        public Nullable<int> TransactionId
        {
            get { return fTransactionId; }
            set { SetPropertyValue<Nullable<int>>("TransactionId", ref fTransactionId, value); }
        }
        string fUsername;
        [Size(50)]
        public string Username
        {
            get { return fUsername; }
            set { SetPropertyValue<string>("Username", ref fUsername, value); }
        }
        string fPassword;
        [Size(255)]
        public string Password
        {
            get { return fPassword; }
            set { SetPropertyValue<string>("Password", ref fPassword, value); }
        }
        bool fIsActive;
        public bool IsActive
        {
            get { return fIsActive; }
            set { SetPropertyValue<bool>("IsActive", ref fIsActive, value); }
        }
        string fLastStatus;
        [Size(15)]
        public string LastStatus
        {
            get { return fLastStatus; }
            set { SetPropertyValue<string>("LastStatus", ref fLastStatus, value); }
        }


        public int LastPersonnelLedgerId
        {
            get
            {
                return _LastPersonnelLedgerId;
            }
            set
            {
                SetPropertyValue("LastPersonnelLedgerId", ref _LastPersonnelLedgerId, value);
            }
        }


        public int? BranchId
        {
            get
            {
                return _BranchId;
            }
            set
            {
                SetPropertyValue("BranchId", ref _BranchId, value);
            }
        }

        bool fUserAccountIsRoaming;
        public bool UserAccountIsRoaming
        {
            get { return fUserAccountIsRoaming; }
            set { SetPropertyValue<bool>("UserAccountIsRoaming", ref fUserAccountIsRoaming, value); }
        }

        bool fAccountIsRoaming;
        public bool AccountIsRoaming
        {
            get { return fAccountIsRoaming; }
            set { SetPropertyValue<bool>("AccountIsRoaming", ref fAccountIsRoaming, value); }
        }
        string fAccessRoleId;
        public string AccessRoleId
        {
            get { return fAccessRoleId; }
            set { SetPropertyValue<string>("AccessRoleId", ref fAccessRoleId, value); }
        }


        bool fIsAllowSpecialPrice;
        public bool IsAllowSpecialPrice
        {
            get { return fIsAllowSpecialPrice; }
            set { SetPropertyValue<bool>("IsAllowSpecialPrice", ref fIsAllowSpecialPrice, value); }
        }

        bool fIsDealer;
        public bool IsDealer
        {
            get { return fIsDealer; }
            set { SetPropertyValue<bool>(nameof(IsDealer), ref fIsDealer, value); }
        }

        public Personnel(Session session) : base(session) { }
        public Personnel() : base(new Session()) { }
        public override void AfterConstruction() { base.AfterConstruction(); }
    }

    public partial class TrialBalanceArchive : XPCustomObject
    {
        int fTrialBalanceDetailId;
        [Key]
        public int TrialBalanceDetailId
        {
            get { return fTrialBalanceDetailId; }
            set { SetPropertyValue<int>("TrialBalanceDetailId", ref fTrialBalanceDetailId, value); }
        }
        TrialBalanceHeaderArchive fTrialBalanceId;
        public TrialBalanceHeaderArchive TrialBalanceId
        {
            get { return fTrialBalanceId; }
            set { SetPropertyValue<TrialBalanceHeaderArchive>("TrialBalanceId", ref fTrialBalanceId, value); }
        }
        Nullable<int> fCompanyId;
        public Nullable<int> CompanyId
        {
            get { return fCompanyId; }
            set { SetPropertyValue<Nullable<int>>("CompanyId", ref fCompanyId, value); }
        }
        Nullable<int> fDivisionId;
        public Nullable<int> DivisionId
        {
            get { return fDivisionId; }
            set { SetPropertyValue<Nullable<int>>("DivisionId", ref fDivisionId, value); }
        }
        Nullable<int> fDepartmentId;
        public Nullable<int> DepartmentId
        {
            get { return fDepartmentId; }
            set { SetPropertyValue<Nullable<int>>("DepartmentId", ref fDepartmentId, value); }
        }
        Nullable<int> fSectionId;
        public Nullable<int> SectionId
        {
            get { return fSectionId; }
            set { SetPropertyValue<Nullable<int>>("SectionId", ref fSectionId, value); }
        }
        ChartOfAccount fAccountId;
        public ChartOfAccount AccountId
        {
            get { return fAccountId; }
            set { SetPropertyValue<ChartOfAccount>("AccountId", ref fAccountId, value); }
        }
        decimal fDebit;
        public decimal Debit
        {
            get { return fDebit; }
            set { SetPropertyValue<decimal>("Debit", ref fDebit, value); }
        }
        decimal fCredit;
        public decimal Credit
        {
            get { return fCredit; }
            set { SetPropertyValue<decimal>("Credit", ref fCredit, value); }
        }
        public TrialBalanceArchive(Session session) : base(session) { }
        public TrialBalanceArchive() : base(new Session()) { }
        public override void AfterConstruction() { base.AfterConstruction(); }
    }

    public partial class AccountsReceivableTrade : XPCustomObject
    {
        private string _Remarks;
        private int _AccountId;
        int fAccountsReceivableId;
        [Key(true)]
        public int AccountsReceivableId
        {
            get { return fAccountsReceivableId; }
            set { SetPropertyValue<int>("AccountsReceivableId", ref fAccountsReceivableId, value); }
        }

        int fAccountsReceivableConfigId;
        public int AccountsReceivableConfigId
        {
            get { return fAccountsReceivableConfigId; }
            set { SetPropertyValue<int>("AccountsReceivableConfigId", ref fAccountsReceivableConfigId, value); }
        }


        int fDocumentId;
        public int DocumentId
        {
            get { return fDocumentId; }
            set { SetPropertyValue<int>("DocumentId", ref fDocumentId, value); }
        }


        public int AccountId
        {
            get
            {
                return _AccountId;
            }
            set
            {
                SetPropertyValue("AccountId", ref _AccountId, value);
            }
        }


        int? fContactId;
        public int? ContactId
        {
            get { return fContactId; }
            set { SetPropertyValue<int?>("ContactId", ref fContactId, value); }
        }
        int? fCustomerId;
        public int? CustomerId
        {
            get { return fCustomerId; }
            set { SetPropertyValue<int?>("CustomerId", ref fCustomerId, value); }
        }
        int? fPersonnelId;
        public int? PersonnelId
        {
            get { return fPersonnelId; }
            set { SetPropertyValue<int?>("PersonnelId", ref fPersonnelId, value); }
        }
        int? fProviderId;
        public int? ProviderId
        {
            get { return fProviderId; }
            set { SetPropertyValue<int?>("ProviderId", ref fProviderId, value); }
        }
        int? fBranchId;
        public int? BranchId
        {
            get { return fBranchId; }
            set { SetPropertyValue<int?>("BranchId", ref fBranchId, value); }
        }
        int? fClientId;
        public int? ClientId
        {
            get { return fClientId; }
            set { SetPropertyValue<int?>("ClientId", ref fClientId, value); }
        }
        int? fMemberId;
        public int? MemberId
        {
            get { return fMemberId; }
            set { SetPropertyValue<int?>("MemberId", ref fMemberId, value); }
        }


        int? fSubsidiaryAccountId;
        public int? SubsidiaryAccountId
        {
            get { return fSubsidiaryAccountId; }
            set { SetPropertyValue<int?>("SubsidiaryAccountId", ref fSubsidiaryAccountId, value); }
        }

        int? fHostBranchId;
        public int? HostBranchId
        {
            get { return fHostBranchId; }
            set { SetPropertyValue<int?>("HostBranchId", ref fHostBranchId, value); }
        }


        Nullable<int> fSalesHeaderId;
        public Nullable<int> SalesHeaderId
        {
            get { return fSalesHeaderId; }
            set { SetPropertyValue<Nullable<int>>("SalesHeaderId", ref fSalesHeaderId, value); }
        }

        DateTime fTransactionDate;
        public DateTime TransactionDate
        {
            get { return fTransactionDate; }
            set { SetPropertyValue<DateTime>("TransactionDate", ref fTransactionDate, value); }
        }

        Nullable<int> fCollectorId;
        public Nullable<int> CollectorId
        {
            get { return fCollectorId; }
            set { SetPropertyValue<Nullable<int>>("CollectorId", ref fCollectorId, value); }
        }
        byte fPaymentInterval;
        public byte PaymentInterval
        {
            get { return fPaymentInterval; }
            set { SetPropertyValue<byte>("PaymentInterval", ref fPaymentInterval, value); }
        }
        DateTime fDueDate;
        public DateTime DueDate
        {
            get { return fDueDate; }
            set { SetPropertyValue<DateTime>("DueDate", ref fDueDate, value); }
        }
        decimal fAmount;
        public decimal Amount
        {
            get { return fAmount; }
            set { SetPropertyValue<decimal>("Amount", ref fAmount, value); }
        }
        decimal fSalesTaxAmount;
        public decimal SalesTaxAmount
        {
            get { return fSalesTaxAmount; }
            set { SetPropertyValue<decimal>("SalesTaxAmount", ref fSalesTaxAmount, value); }
        }
        decimal fSalesDiscount;
        public decimal SalesDiscount
        {
            get { return fSalesDiscount; }
            set { SetPropertyValue<decimal>("SalesDiscount", ref fSalesDiscount, value); }
        }
        [Size(50)]
        public string Remarks
        {
            get
            {
                return _Remarks;
            }
            set
            {
                SetPropertyValue("Remarks", ref _Remarks, value);
            }
        }

        string fReference;
        [Size(15)]
        public string Reference
        {
            get { return fReference; }
            set { SetPropertyValue<string>("Reference", ref fReference, value); }
        }
        string fCustomerReference;
        [Size(15)]
        public string CustomerReference
        {
            get { return fCustomerReference; }
            set { SetPropertyValue<string>("CustomerReference", ref fCustomerReference, value); }
        }

        decimal fAmountPaid;
        public decimal AmountPaid
        {
            get { return fAmountPaid; }
            set { SetPropertyValue<decimal>("AmountPaid", ref fAmountPaid, value); }
        }

        decimal? fAdjustmentAmount;
        public decimal? AdjustmentAmount
        {
            get { return fAdjustmentAmount; }
            set { SetPropertyValue<decimal?>("AdjustmentAmount", ref fAdjustmentAmount, value); }
        }

        decimal fBalance;
        public decimal Balance
        {
            get { return fBalance; }
            set { SetPropertyValue<decimal>("Balance", ref fBalance, value); }
        }
        decimal fAmountPending;
        public decimal AmountPending
        {
            get { return fAmountPending; }
            set { SetPropertyValue<decimal>("AmountPending", ref fAmountPending, value); }
        }
        DateTime fDateLastPaid;
        public DateTime DateLastPaid
        {
            get { return fDateLastPaid; }
            set { SetPropertyValue<DateTime>("DateLastPaid", ref fDateLastPaid, value); }
        }
        bool fIsCancelled;
        public bool IsCancelled
        {
            get { return fIsCancelled; }
            set {
                SetPropertyValue<bool>("IsCancelled", ref fIsCancelled, value);
            }
        }

        bool fIsSurcharged;
        public bool IsSurcharged
        {
            get { return fIsSurcharged; }
            set { SetPropertyValue<bool>("IsSurcharged", ref fIsSurcharged, value); }
        }

        int? fCostCenterId;
        public int? CostCenterId
        {
            get { return fCostCenterId; }
            set { SetPropertyValue<int?>("CostCenterId", ref fCostCenterId, value); }
        }

        string fLiquidationVoucherDetailIds;
        [Size(100)]
        public string LiquidationVoucherDetailIds
        {
            get { return fLiquidationVoucherDetailIds; }
            set
            {
                if (value != null)
                    SetPropertyValue<string>("LiquidationVoucherDetailIds", ref fLiquidationVoucherDetailIds, value.Substring(0, Math.Min(value.Length, 100)));
            }
        }

        string fAdjustmentVoucherDetailIds;
        [Size(100)]
        public string AdjustmentVoucherDetailIds
        {
            get { return fAdjustmentVoucherDetailIds; }
            set
            {
                if (value != null)
                    SetPropertyValue<string>("AdjustmentVoucherDetailIds", ref fAdjustmentVoucherDetailIds, value.Substring(0, Math.Min(value.Length, 50)));
            }
        }

        int? fDepartmentId;
        public int? DepartmentId
        {
            get { return fDepartmentId; }
            set { SetPropertyValue<int?>("DepartmentId", ref fDepartmentId, value); }
        }

        int? fDivisionId;
        public int? DivisionId
        {
            get { return fDivisionId; }
            set { SetPropertyValue<int?>("DivisionId", ref fDivisionId, value); }
        }
        int? fSectionId;
        public int? SectionId
        {
            get { return fSectionId; }
            set { SetPropertyValue<int?>("SectionId", ref fSectionId, value); }
        }

        public AccountsReceivableTrade(Session session) : base(session) { }
        public AccountsReceivableTrade() : base(new Session()) { }
        public override void AfterConstruction() { base.AfterConstruction(); }
    }
    public partial class AccountsPayableTrade : XPCustomObject
    {
        private int _AccountId;
        int fAccountsPayableId;
        [Key(true)]
        public int AccountsPayableId
        {
            get { return fAccountsPayableId; }
            set { SetPropertyValue<int>("AccountsPayableId", ref fAccountsPayableId, value); }
        }

        int? fAccountsPayableConfigId;
        public int? AccountsPayableConfigId
        {
            get { return fAccountsPayableConfigId; }
            set { SetPropertyValue<int?>("AccountsPayableConfigId", ref fAccountsPayableConfigId, value); }
        }

        int fDocumentId;
        public int DocumentId
        {
            get { return fDocumentId; }
            set { SetPropertyValue<int>("DocumentId", ref fDocumentId, value); }
        }


        public int AccountId
        {
            get
            {
                return _AccountId;
            }
            set
            {
                SetPropertyValue("AccountId", ref _AccountId, value);
            }
        }

        int? fContactId;
        public int? ContactId
        {
            get { return fContactId; }
            set { SetPropertyValue<int?>("ContactId", ref fContactId, value); }
        }
        int? fCustomerId;
        public int? CustomerId
        {
            get { return fCustomerId; }
            set { SetPropertyValue<int?>("CustomerId", ref fCustomerId, value); }
        }
        int? fPersonnelId;
        public int? PersonnelId
        {
            get { return fPersonnelId; }
            set { SetPropertyValue<int?>("PersonnelId", ref fPersonnelId, value); }
        }
        int? fProviderId;
        public int? ProviderId
        {
            get { return fProviderId; }
            set { SetPropertyValue<int?>("ProviderId", ref fProviderId, value); }
        }
        int? fBranchId;
        public int? BranchId
        {
            get { return fBranchId; }
            set { SetPropertyValue<int?>("BranchId", ref fBranchId, value); }
        }
        int? fMemberId;
        public int? MemberId
        {
            get { return fMemberId; }
            set { SetPropertyValue<int?>("MemberId", ref fMemberId, value); }
        }


        int? fSubsidiaryAccountId;
        public int? SubsidiaryAccountId
        {
            get { return fSubsidiaryAccountId; }
            set { SetPropertyValue<int?>("SubsidiaryAccountId", ref fSubsidiaryAccountId, value); }
        }

        int? fHostBranchId;
        public int? HostBranchId
        {
            get { return fHostBranchId; }
            set { SetPropertyValue<int?>("HostBranchId", ref fHostBranchId, value); }
        }

        int? fClientId;
        public int? ClientId
        {
            get { return fClientId; }
            set { SetPropertyValue<int?>("ClientId", ref fClientId, value); }
        }

        DateTime fTransactionDate;
        public DateTime TransactionDate
        {
            get { return fTransactionDate; }
            set { SetPropertyValue<DateTime>("TransactionDate", ref fTransactionDate, value); }
        }

        byte fPaymentInterval;
        public byte PaymentInterval
        {
            get { return fPaymentInterval; }
            set { SetPropertyValue<byte>("PaymentInterval", ref fPaymentInterval, value); }
        }
        DateTime fDueDate;
        public DateTime DueDate
        {
            get { return fDueDate; }
            set { SetPropertyValue<DateTime>("DueDate", ref fDueDate, value); }
        }
        decimal fAmount;
        public decimal Amount
        {
            get { return fAmount; }
            set { SetPropertyValue<decimal>("Amount", ref fAmount, value); }
        }
        string fReference;
        [Size(100)]
        public string Reference
        {
            get { return fReference; }
            set { SetPropertyValue<string>("Reference", ref fReference, value); }
        }
        decimal fAmountPaid;
        public decimal AmountPaid
        {
            get { return fAmountPaid; }
            set { SetPropertyValue<decimal>("AmountPaid", ref fAmountPaid, value); }
        }
        decimal fBalance;
        public decimal Balance
        {
            get { return fBalance; }
            set { SetPropertyValue<decimal>("Balance", ref fBalance, value); }
        }
        decimal fAmountPending;
        public decimal AmountPending
        {
            get { return fAmountPending; }
            set { SetPropertyValue<decimal>("AmountPending", ref fAmountPending, value); }
        }
        DateTime fDateLastPaid;
        public DateTime DateLastPaid
        {
            get { return fDateLastPaid; }
            set { SetPropertyValue<DateTime>("DateLastPaid", ref fDateLastPaid, value); }
        }
        bool fIsCancelled;
        public bool IsCancelled
        {
            get { return fIsCancelled; }
            set { SetPropertyValue<bool>("IsCancelled", ref fIsCancelled, value); }
        }

        string fLiquidationVoucherDetailIds;
        [Size(100)]
        public string LiquidationVoucherDetailIds
        {
            get { return fLiquidationVoucherDetailIds; }
            set
            {
                if (value != null)
                    SetPropertyValue<string>("LiquidationVoucherDetailIds", ref fLiquidationVoucherDetailIds, value.Substring(0, Math.Min(value.Length, 50)));
            }
        }

        string fAdjustmentVoucherDetailIds;
        [Size(100)]
        public string AdjustmentVoucherDetailIds
        {
            get { return fAdjustmentVoucherDetailIds; }
            set
            {
                if (value != null)
                    SetPropertyValue<string>("AdjustmentVoucherDetailIds", ref fAdjustmentVoucherDetailIds, value.Substring(0, Math.Min(value.Length, 50)));
            }
        }


        int? fCostCenterId;
        public int? CostCenterId
        {
            get { return fCostCenterId; }
            set { SetPropertyValue<int?>("CostCenterId", ref fCostCenterId, value); }
        }


        int? fDepartmentId;
        public int? DepartmentId
        {
            get { return fDepartmentId; }
            set { SetPropertyValue<int?>("DepartmentId", ref fDepartmentId, value); }
        }

        int? fDivisionId;
        public int? DivisionId
        {
            get { return fDivisionId; }
            set { SetPropertyValue<int?>("DivisionId", ref fDivisionId, value); }
        }
        int? fSectionId;
        public int? SectionId
        {
            get { return fSectionId; }
            set { SetPropertyValue<int?>("SectionId", ref fSectionId, value); }
        }




        public AccountsPayableTrade(Session session) : base(session) { }
        public AccountsPayableTrade() : base(new Session()) { }
        public override void AfterConstruction() { base.AfterConstruction(); }
    }

    public partial class AccountsPayableNonTrade : XPCustomObject
    {
        int? hostBranchId;
        private int _AccountsPayableNonTradeId;
        private decimal _AmortizationAmount;
        private int _AccountId;

        [Key(true)]
        public int AccountsPayableNonTradeId
        {
            get
            {
                return _AccountsPayableNonTradeId;
            }
            set
            {
                SetPropertyValue("AccountsPayableNonTradeId", ref _AccountsPayableNonTradeId, value);
            }
        }

        int? fAccountsPayableConfigId;
        public int? AccountsPayableConfigId
        {
            get { return fAccountsPayableConfigId; }
            set { SetPropertyValue<int?>("AccountsPayableConfigId", ref fAccountsPayableConfigId, value); }
        }

        int fDocumentId;
        public int DocumentId
        {
            get { return fDocumentId; }
            set { SetPropertyValue<int>("DocumentId", ref fDocumentId, value); }
        }


        public int AccountId
        {
            get
            {
                return _AccountId;
            }
            set
            {
                SetPropertyValue("AccountId", ref _AccountId, value);
            }
        }



        int? fContactId;
        public int? ContactId
        {
            get { return fContactId; }
            set { SetPropertyValue<int?>("ContactId", ref fContactId, value); }
        }
        int? fCustomerId;
        public int? CustomerId
        {
            get { return fCustomerId; }
            set { SetPropertyValue<int?>("CustomerId", ref fCustomerId, value); }
        }
        int? fClientId;
        public int? ClientId
        {
            get { return fClientId; }
            set { SetPropertyValue<int?>("ClientId", ref fClientId, value); }
        }
        int? fPersonnelId;
        public int? PersonnelId
        {
            get { return fPersonnelId; }
            set { SetPropertyValue<int?>("PersonnelId", ref fPersonnelId, value); }
        }

        int? fProviderId;
        public int? ProviderId
        {
            get { return fProviderId; }
            set { SetPropertyValue<int?>("ProviderId", ref fProviderId, value); }
        }
        int? fBranchId;
        public int? BranchId
        {
            get { return fBranchId; }
            set { SetPropertyValue<int?>("BranchId", ref fBranchId, value); }
        }
        int? fMemberId;
        public int? MemberId
        {
            get { return fMemberId; }
            set { SetPropertyValue<int?>("MemberId", ref fMemberId, value); }
        }


        int? fSubsidiaryAccountId;
        public int? SubsidiaryAccountId
        {
            get { return fSubsidiaryAccountId; }
            set { SetPropertyValue<int?>("SubsidiaryAccountId", ref fSubsidiaryAccountId, value); }
        }

        DateTime fTransactionDate;
        public DateTime TransactionDate
        {
            get { return fTransactionDate; }
            set { SetPropertyValue<DateTime>("TransactionDate", ref fTransactionDate, value); }
        }

        byte fPaymentInterval;
        public byte PaymentInterval
        {
            get { return fPaymentInterval; }
            set { SetPropertyValue<byte>("PaymentInterval", ref fPaymentInterval, value); }
        }
        DateTime fDueDate;
        public DateTime DueDate
        {
            get { return fDueDate; }
            set { SetPropertyValue<DateTime>("DueDate", ref fDueDate, value); }
        }
        decimal fAmount;
        public decimal Amount
        {
            get { return fAmount; }
            set { SetPropertyValue<decimal>("Amount", ref fAmount, value); }
        }
        string fReference;
        [Size(15)]
        public string Reference
        {
            get { return fReference; }
            set { SetPropertyValue<string>("Reference", ref fReference, value); }
        }
        decimal fAmountPaid;
        public decimal AmountPaid
        {
            get { return fAmountPaid; }
            set { SetPropertyValue<decimal>("AmountPaid", ref fAmountPaid, value); }
        }
        decimal fBalance;
        public decimal Balance
        {
            get { return fBalance; }
            set { SetPropertyValue<decimal>("Balance", ref fBalance, value); }
        }


        public decimal AmortizationAmount
        {
            get
            {
                return _AmortizationAmount;
            }
            set
            {
                SetPropertyValue("AmortizationAmount", ref _AmortizationAmount, value);
            }
        }
        decimal fAmountPending;
        public decimal AmountPending
        {
            get { return fAmountPending; }
            set { SetPropertyValue<decimal>("AmountPending", ref fAmountPending, value); }
        }
        DateTime fDateLastPaid;
        public DateTime DateLastPaid
        {
            get { return fDateLastPaid; }
            set { SetPropertyValue<DateTime>("DateLastPaid", ref fDateLastPaid, value); }
        }
        bool fIsCancelled;
        public bool IsCancelled
        {
            get { return fIsCancelled; }
            set { SetPropertyValue<bool>("IsCancelled", ref fIsCancelled, value); }
        }


        public int? HostBranchId
        {
            get => hostBranchId;
            set => SetPropertyValue(nameof(HostBranchId), ref hostBranchId, value);
        }

        int? fCostCenterId;
        public int? CostCenterId
        {
            get { return fCostCenterId; }
            set { SetPropertyValue<int?>("CostCenterId", ref fCostCenterId, value); }
        }


        string fLiquidationVoucherDetailIds;
        [Size(100)]
        public string LiquidationVoucherDetailIds
        {
            get { return fLiquidationVoucherDetailIds; }
            set
            {
                if (value != null)
                    SetPropertyValue<string>("LiquidationVoucherDetailIds", ref fLiquidationVoucherDetailIds, value.Substring(0, Math.Min(value.Length, 100)));
            }
        }

        string fAdjustmentVoucherDetailIds;
        [Size(100)]
        public string AdjustmentVoucherDetailIds
        {
            get { return fAdjustmentVoucherDetailIds; }
            set
            {
                if (value != null)
                    SetPropertyValue<string>("AdjustmentVoucherDetailIds", ref fAdjustmentVoucherDetailIds, value.Substring(0, Math.Min(value.Length, 50)));
            }
        }


        int? fDepartmentId;
        public int? DepartmentId
        {
            get { return fDepartmentId; }
            set { SetPropertyValue<int?>("DepartmentId", ref fDepartmentId, value); }
        }

        int? fDivisionId;
        public int? DivisionId
        {
            get { return fDivisionId; }
            set { SetPropertyValue<int?>("DivisionId", ref fDivisionId, value); }
        }
        int? fSectionId;
        public int? SectionId
        {
            get { return fSectionId; }
            set { SetPropertyValue<int?>("SectionId", ref fSectionId, value); }
        }

        public AccountsPayableNonTrade(Session session) : base(session) { }
        public AccountsPayableNonTrade() : base(new Session()) { }
        public override void AfterConstruction() { base.AfterConstruction(); }
    }


    public partial class TypeOfCustomer : XPCustomObject
    {
        string fCustomerType;
        [Key]
        [Size(10)]
        public string CustomerType
        {
            get { return fCustomerType; }
            set { SetPropertyValue<string>("CustomerType", ref fCustomerType, value); }
        }
        public TypeOfCustomer(Session session) : base(session) { }
        public TypeOfCustomer() : base(new Session()) { }
        public override void AfterConstruction() { base.AfterConstruction(); }
    }

    public partial class Contact : XPCustomObject
    {

        int fContactId;
        [Key(true)]
        public int ContactId
        {
            get { return fContactId; }
            set { SetPropertyValue<int>("ContactId", ref fContactId, value); }
        }
        string fContactName;
        [Size(50)]
        public string ContactName
        {
            get { return fContactName; }
            set { SetPropertyValue<string>("ContactName", ref fContactName, value); }
        }

        string fNickName;
        [Size(25)]
        public string NickName
        {
            get { return fNickName; }
            set { SetPropertyValue<string>("NickName", ref fNickName, value); }
        }


        string fLastName;
        [Size(25)]
        public string LastName
        {
            get { return fLastName; }
            set { SetPropertyValue<string>("LastName", ref fLastName, value); }
        }
        string fFirstName;
        [Size(25)]
        public string FirstName
        {
            get { return fFirstName; }
            set { SetPropertyValue<string>("FirstName", ref fFirstName, value); }
        }
        string fMiddleName;
        [Size(25)]
        public string MiddleName
        {
            get { return fMiddleName; }
            set { SetPropertyValue<string>("MiddleName", ref fMiddleName, value); }
        }
        string fNameSuffix;
        [Size(10)]
        public string NameSuffix
        {
            get { return fNameSuffix; }
            set { SetPropertyValue<string>("NameSuffix", ref fNameSuffix, value); }
        }
        string fTitleOfCourtesy;
        [Size(10)]
        public string TitleOfCourtesy
        {
            get { return fTitleOfCourtesy; }
            set { SetPropertyValue<string>("TitleOfCourtesy", ref fTitleOfCourtesy, value); }
        }
        Nullable<int> fCustomerId;
        public Nullable<int> CustomerId
        {
            get { return fCustomerId; }
            set { SetPropertyValue<Nullable<int>>("CustomerId", ref fCustomerId, value); }
        }
        Nullable<int> fProviderId;
        public Nullable<int> ProviderId
        {
            get { return fProviderId; }
            set { SetPropertyValue<Nullable<int>>("ProviderId", ref fProviderId, value); }
        }
        Nullable<int> fClientId;
        public Nullable<int> ClientId
        {
            get { return fClientId; }
            set { SetPropertyValue<Nullable<int>>("ClientId", ref fClientId, value); }
        }
        Nullable<int> fLastContactLedgerId;
        public Nullable<int> LastContactLedgerId
        {
            get { return fLastContactLedgerId; }
            set { SetPropertyValue<Nullable<int>>("LastContactLedgerId", ref fLastContactLedgerId, value); }
        }
        Nullable<int> fContactInfoId;
        public Nullable<int> ContactInfoId
        {
            get { return fContactInfoId; }
            set { SetPropertyValue<Nullable<int>>("ContactInfoId", ref fContactInfoId, value); }
        }
        private bool _IsActive;
        public bool IsActive
        {
            get
            {
                return _IsActive;
            }
            set
            {
                SetPropertyValue("IsActive", ref _IsActive, value);
            }
        }
        bool fAccountIsRoaming;
        public bool AccountIsRoaming
        {
            get { return fAccountIsRoaming; }
            set { SetPropertyValue<bool>("AccountIsRoaming", ref fAccountIsRoaming, value); }
        }


        bool fIsAllowSpecialPrice;
        public bool IsAllowSpecialPrice
        {
            get { return fIsAllowSpecialPrice; }
            set { SetPropertyValue<bool>("IsAllowSpecialPrice", ref fIsAllowSpecialPrice, value); }
        }

        string fTIN;
        [Size(25)]
        public string TIN
        {
            get { return fTIN; }
            set { SetPropertyValue<string>("TIN", ref fTIN, value); }
        }
        public Contact(Session session) : base(session) { }
        public Contact() : base(new Session()) { }
        public override void AfterConstruction() { base.AfterConstruction(); }
    }

    public partial class StockReOrder : XPCustomObject
    {
        int fStockReOrderId;
        [Key]
        public int StockReOrderId
        {
            get { return fStockReOrderId; }
            set { SetPropertyValue<int>("StockReOrderId", ref fStockReOrderId, value); }
        }
        int fStockId;
        public int StockId
        {
            get { return fStockId; }
            set { SetPropertyValue<int>("StockId", ref fStockId, value); }
        }
        int fReOrderLevel;
        public int ReOrderLevel
        {
            get { return fReOrderLevel; }
            set { SetPropertyValue<int>("ReOrderLevel", ref fReOrderLevel, value); }
        }
        int fMinimumLevel;
        public int MinimumLevel
        {
            get { return fMinimumLevel; }
            set { SetPropertyValue<int>("MinimumLevel", ref fMinimumLevel, value); }
        }
        int fMaximumLevel;
        public int MaximumLevel
        {
            get { return fMaximumLevel; }
            set { SetPropertyValue<int>("MaximumLevel", ref fMaximumLevel, value); }
        }
        public StockReOrder(Session session) : base(session) { }
        public StockReOrder() : base(new Session()) { }
        public override void AfterConstruction() { base.AfterConstruction(); }
    }

    public partial class ServiceQuotation : XPCustomObject
    {
        int fServiceQuotationId;
        [Key(true)]
        public int ServiceQuotationId
        {
            get { return fServiceQuotationId; }
            set { SetPropertyValue<int>("ServiceQuotationId", ref fServiceQuotationId, value); }
        }
        int fPriceQuotationId;
        public int PriceQuotationId
        {
            get { return fPriceQuotationId; }
            set { SetPropertyValue<int>("PriceQuotationId", ref fPriceQuotationId, value); }
        }
        int fServiceId;
        public int ServiceId
        {
            get { return fServiceId; }
            set { SetPropertyValue<int>("ServiceId", ref fServiceId, value); }
        }
        int fProviderId;
        public int ProviderId
        {
            get { return fProviderId; }
            set { SetPropertyValue<int>("ProviderId", ref fProviderId, value); }
        }
        decimal fUnitCost;
        public decimal UnitCost
        {
            get { return fUnitCost; }
            set { SetPropertyValue<decimal>("UnitCost", ref fUnitCost, value); }
        }
        bool fIsServiceAvailable;
        public bool IsServiceAvailable
        {
            get { return fIsServiceAvailable; }
            set { SetPropertyValue<bool>("IsServiceAvailable", ref fIsServiceAvailable, value); }
        }


        byte? fStatus;
        public byte? Status
        {
            get { return fStatus; }
            set { SetPropertyValue<byte?>("Status", ref fStatus, value); }
        }

        int? fCostCenterId;
        public int? CostCenterId
        {
            get { return fCostCenterId; }
            set { SetPropertyValue<int?>("CostCenterId", ref fCostCenterId, value); }
        }


        public ServiceQuotation(Session session) : base(session) { }
        public ServiceQuotation() : base(new Session()) { }
        public override void AfterConstruction() { base.AfterConstruction(); }
    }

    public partial class SecurityLog : XPCustomObject
    {
        int fLogId;
        [Key(true)]
        public int LogId
        {
            get { return fLogId; }
            set { SetPropertyValue<int>("LogId", ref fLogId, value); }
        }
        string fLoginId;
        [Size(25)]
        public string LoginId
        {
            get { return fLoginId; }
            set { SetPropertyValue<string>("LoginId", ref fLoginId, value); }
        }
        DateTime fLogin;
        public DateTime Login
        {
            get { return fLogin; }
            set { SetPropertyValue<DateTime>("Login", ref fLogin, value); }
        }
        DateTime fLogout;
        public DateTime Logout
        {
            get { return fLogout; }
            set { SetPropertyValue<DateTime>("Logout", ref fLogout, value); }
        }

        string fLoginType;
        [Size(25)]
        public string LoginType
        {
            get { return fLoginType; }
            set { SetPropertyValue<string>("LoginType", ref fLoginType, value); }
        }


        string fRemarks;
        [Size(100)]
        public string Remarks
        {
            get { return fRemarks; }
            set { SetPropertyValue<string>("Remarks", ref fRemarks, value); }
        }

        public SecurityLog(Session session) : base(session) { }
        public SecurityLog() : base(new Session()) { }
        public override void AfterConstruction() { base.AfterConstruction(); }
    }

    public partial class InventoryCostingMethod : XPCustomObject
    {
        string fCostingMethod;
        [Key]
        [Size(15)]
        public string CostingMethod
        {
            get { return fCostingMethod; }
            set { SetPropertyValue<string>("CostingMethod", ref fCostingMethod, value); }
        }
        public InventoryCostingMethod(Session session) : base(session) { }
        public InventoryCostingMethod() : base(new Session()) { }
        public override void AfterConstruction() { base.AfterConstruction(); }
    }

    public partial class AccountsPayable : XPCustomObject
    {
        int fAccountsPayableId;
        [Key(true)]
        public int AccountsPayableId
        {
            get { return fAccountsPayableId; }
            set { SetPropertyValue<int>("AccountsPayableId", ref fAccountsPayableId, value); }
        }
        int fDocumentId;
        public int DocumentId
        {
            get { return fDocumentId; }
            set { SetPropertyValue<int>("DocumentId", ref fDocumentId, value); }
        }
        Nullable<int> fPurchaseOrderId;
        public Nullable<int> PurchaseOrderId
        {
            get { return fPurchaseOrderId; }
            set { SetPropertyValue<Nullable<int>>("PurchaseOrderId", ref fPurchaseOrderId, value); }
        }
        Nullable<int> fContactId;
        public Nullable<int> ContactId
        {
            get { return fContactId; }
            set { SetPropertyValue<Nullable<int>>("ContactId", ref fContactId, value); }
        }
        DateTime fTransactionDate;
        public DateTime TransactionDate
        {
            get { return fTransactionDate; }
            set { SetPropertyValue<DateTime>("TransactionDate", ref fTransactionDate, value); }
        }
        Nullable<int> fProviderId;
        public Nullable<int> ProviderId
        {
            get { return fProviderId; }
            set { SetPropertyValue<Nullable<int>>("ProviderId", ref fProviderId, value); }
        }
        DateTime fDueDate;
        public DateTime DueDate
        {
            get { return fDueDate; }
            set { SetPropertyValue<DateTime>("DueDate", ref fDueDate, value); }
        }
        decimal fAmount;
        public decimal Amount
        {
            get { return fAmount; }
            set { SetPropertyValue<decimal>("Amount", ref fAmount, value); }
        }
        string fReference;
        [Size(15)]
        public string Reference
        {
            get { return fReference; }
            set { SetPropertyValue<string>("Reference", ref fReference, value); }
        }
        decimal fAmountPaid;
        public decimal AmountPaid
        {
            get { return fAmountPaid; }
            set { SetPropertyValue<decimal>("AmountPaid", ref fAmountPaid, value); }
        }
        decimal fBalance;
        public decimal Balance
        {
            get { return fBalance; }
            set { SetPropertyValue<decimal>("Balance", ref fBalance, value); }
        }
        DateTime fDateLastPaid;
        public DateTime DateLastPaid
        {
            get { return fDateLastPaid; }
            set { SetPropertyValue<DateTime>("DateLastPaid", ref fDateLastPaid, value); }
        }
        bool fIsCancelled;
        public bool IsCancelled
        {
            get { return fIsCancelled; }
            set { SetPropertyValue<bool>("IsCancelled", ref fIsCancelled, value); }
        }

        int? fCostCenterId;
        public int? CostCenterId
        {
            get { return fCostCenterId; }
            set { SetPropertyValue<int?>("CostCenterId", ref fCostCenterId, value); }
        }

        public AccountsPayable(Session session) : base(session) { }
        public AccountsPayable() : base(new Session()) { }
        public override void AfterConstruction() { base.AfterConstruction(); }
    }

    public partial class VoucherHeader : XPCustomObject
    {
        private string _DocReference;
        private Nullable<int> _CostCenterId;
        int fVoucherId;
        [Key(true)]
        public int VoucherId
        {
            get { return fVoucherId; }
            set { SetPropertyValue<int>("VoucherId", ref fVoucherId, value); }
        }
        int fDocumentId;
        public int DocumentId
        {
            get { return fDocumentId; }
            set { SetPropertyValue<int>("DocumentId", ref fDocumentId, value); }
        }
        string fVoucherNumber;
        [Size(10)]
        public string VoucherNumber
        {
            get { return fVoucherNumber; }
            set { SetPropertyValue<string>("VoucherNumber", ref fVoucherNumber, value); }
        }
        string fName;
        [Size(50)]
        public string Name
        {
            get { return fName; }
            set { SetPropertyValue<string>("Name", ref fName, value); }
        }

        Nullable<int> fBranchId;
        public Nullable<int> BranchId
        {
            get { return fBranchId; }
            set { SetPropertyValue<Nullable<int>>("BranchId", ref fBranchId, value); }
        }



        DateTime fTransactionDate;
        public DateTime TransactionDate
        {
            get { return fTransactionDate; }
            set { SetPropertyValue<DateTime>("TransactionDate", ref fTransactionDate, value); }
        }
        string fParticulars;
        [Size(1000)]
        public string Particulars
        {
            get { return fParticulars; }
            set
            {
                if (value != null)
                    SetPropertyValue<string>("Particulars", ref fParticulars, value.Substring(0, Math.Min(value.Length, 1000)));
            }
        }
        DateTime fDatePrepared;
        public DateTime DatePrepared
        {
            get { return fDatePrepared; }
            set { SetPropertyValue<DateTime>("DatePrepared", ref fDatePrepared, value); }
        }
        string fUserName;
        [Size(15)]
        public string UserName
        {
            get { return fUserName; }
            set { SetPropertyValue<string>("UserName", ref fUserName, value); }
        }
        string fPreparedBy;
        [Size(30)]
        public string PreparedBy
        {
            get { return fPreparedBy; }
            set { SetPropertyValue<string>("PreparedBy", ref fPreparedBy, value); }
        }
        Nullable<int> fCustomerId;
        public Nullable<int> CustomerId
        {
            get { return fCustomerId; }
            set { SetPropertyValue<Nullable<int>>("CustomerId", ref fCustomerId, value); }
        }
        Nullable<int> fProviderId;
        Nullable<int> fPersonnelId;
        public Nullable<int> PersonnelId
        {
            get { return fPersonnelId; }
            set { SetPropertyValue<Nullable<int>>("PersonnelId", ref fPersonnelId, value); }
        }
        public Nullable<int> ProviderId
        {
            get { return fProviderId; }
            set { SetPropertyValue<Nullable<int>>("ProviderId", ref fProviderId, value); }
        }
        int? fMemberId;
        public int? MemberId
        {
            get { return fMemberId; }
            set { SetPropertyValue<int?>("MemberId", ref fMemberId, value); }
        }

        int? fClientId;
        public int? ClientId
        {
            get { return fClientId; }
            set { SetPropertyValue<int?>("ClientId", ref fClientId, value); }
        }

        int? fSubsidiaryAccountId;
        public int? SubsidiaryAccountId
        {
            get { return fSubsidiaryAccountId; }
            set { SetPropertyValue<int?>("SubsidiaryAccountId", ref fSubsidiaryAccountId, value); }
        }

        Nullable<int> fContactId;
        public Nullable<int> ContactId
        {
            get { return fContactId; }
            set { SetPropertyValue<Nullable<int>>("ContactId", ref fContactId, value); }
        }

        bool fIsValidated;
        public bool IsValidated
        {
            get { return fIsValidated; }
            set { SetPropertyValue<bool>("IsValidated", ref fIsValidated, value); }
        }

        bool fIsCancelled;
        public bool IsCancelled
        {
            get { return fIsCancelled; }
            set { SetPropertyValue<bool>("IsCancelled", ref fIsCancelled, value); }
        }

        Nullable<int> fJournalHeaderId;
        public Nullable<int> JournalHeaderId
        {
            get { return fJournalHeaderId; }
            set { SetPropertyValue<Nullable<int>>("JournalHeaderId", ref fJournalHeaderId, value); }
        }
        int fTransactionId;
        public int TransactionId
        {
            get { return fTransactionId; }
            set { SetPropertyValue<int>("TransactionId", ref fTransactionId, value); }
        }


        public Nullable<int> CostCenterId
        {
            get
            {
                return _CostCenterId;
            }
            set
            {
                SetPropertyValue("CostCenterId", ref _CostCenterId, value);
            }
        }


        public string DocReference
        {
            get
            {
                return _DocReference;
            }
            set
            {
                SetPropertyValue("DocReference", ref _DocReference, value);
            }
        }


        int? fReferenceDocumentId;
        public int? ReferenceDocumentId
        {
            get { return fReferenceDocumentId; }
            set { SetPropertyValue<int?>("ReferenceDocumentId", ref fReferenceDocumentId, value); }
        }


        int? fCashRegisterTransactionEntryID;
        public int? CashRegisterTransactionEntryID
        {
            get { return fCashRegisterTransactionEntryID; }
            set { SetPropertyValue<int?>("CashRegisterTransactionEntryID", ref fCashRegisterTransactionEntryID, value); }
        }


        decimal fTotalAmount;
        public decimal TotalAmount
        {
            get { return fTotalAmount; }
            set { SetPropertyValue<decimal>("TotalAmount", ref fTotalAmount, value); }
        }

        short fNumberOfApprovingPersonnel;
        [ColumnDefaultValue(1)]
        public short NumberOfApprovingPersonnel
        {
            get { return fNumberOfApprovingPersonnel; }
            set { SetPropertyValue<short>("NumberOfApprovingPersonnel", ref fNumberOfApprovingPersonnel, value); }
        }

        bool fIsChecked;
        public bool IsChecked
        {
            get { return fIsChecked; }
            set { SetPropertyValue<bool>("IsChecked", ref fIsChecked, value); }
        }

        byte fStatusId;
        public byte StatusId
        {
            get { return fStatusId; }
            set { SetPropertyValue<byte>("Status", ref fStatusId, value); }
        }

        Nullable<int> fHostBranchId;
        public Nullable<int> HostBranchId
        {
            get { return fHostBranchId; }
            set { SetPropertyValue<Nullable<int>>("HostBranchId", ref fHostBranchId, value); }
        }

        bool fIsLedgerPosted;
        public bool IsLedgerPosted
        {
            get { return fIsLedgerPosted; }
            set { SetPropertyValue<bool>("IsLedgerPosted", ref fIsLedgerPosted, value); }
        }


        bool fIsForLiquidation;
        public bool IsForLiquidation
        {
            get { return fIsForLiquidation; }
            set { SetPropertyValue<bool>("IsForLiquidation", ref fIsForLiquidation, value); }
        }
        string ackRefDoc;
        public string AckRefDoc {
            get => ackRefDoc;
            set => SetPropertyValue(nameof(AckRefDoc), ref ackRefDoc, value);
        }

        int? fDepartmentId;
        public int? DepartmentId
        {
            get { return fDepartmentId; }
            set { SetPropertyValue<int?>("DepartmentId", ref fDepartmentId, value); }
        }

        int? fDivisionId;
        public int? DivisionId
        {
            get { return fDivisionId; }
            set { SetPropertyValue<int?>("DivisionId", ref fDivisionId, value); }
        }

        int? fSectionId;
        public int? SectionId
        {
            get { return fSectionId; }
            set { SetPropertyValue<int?>("SectionId", ref fSectionId, value); }
        }

        public VoucherHeader(Session session) : base(session) { }
        public VoucherHeader() : base(new Session()) { }
        public override void AfterConstruction() { base.AfterConstruction(); }
    }

    public partial class SubsidiarySetup : XPCustomObject
    {
        int fSubsidiaryId;
        [Key(true)]
        public int SubsidiaryId
        {
            get { return fSubsidiaryId; }
            set { SetPropertyValue<int>("SubsidiaryId", ref fSubsidiaryId, value); }
        }

        int fAccountId;
        public int AccountId
        {
            get { return fAccountId; }
            set { SetPropertyValue<int>("AccountId", ref fAccountId, value); }
        }
        bool fIsFromCustomers;
        public bool IsFromCustomers
        {
            get { return fIsFromCustomers; }
            set { SetPropertyValue<bool>("IsFromCustomers", ref fIsFromCustomers, value); }
        }
        bool fIsFromSuppliers;
        public bool IsFromSuppliers
        {
            get { return fIsFromSuppliers; }
            set { SetPropertyValue<bool>("IsFromSuppliers", ref fIsFromSuppliers, value); }
        }
        bool fIsFromContacts;
        public bool IsFromContacts
        {
            get { return fIsFromContacts; }
            set { SetPropertyValue<bool>("IsFromContacts", ref fIsFromContacts, value); }
        }
        bool fIsFromPersonnel;
        public bool IsFromPersonnel
        {
            get { return fIsFromPersonnel; }
            set { SetPropertyValue<bool>("IsFromPersonnel", ref fIsFromPersonnel, value); }
        }
        bool fIsFromSubsidiaryAccount;
        public bool IsFromSubsidiaryAccount
        {
            get { return fIsFromSubsidiaryAccount; }
            set { SetPropertyValue<bool>("IsFromSubsidiaryAccount", ref fIsFromSubsidiaryAccount, value); }
        }

        bool fIsFromChartOfAccount;
        public bool IsFromChartOfAccount
        {
            get { return fIsFromChartOfAccount; }
            set { SetPropertyValue<bool>("IsFromChartOfAccount", ref fIsFromChartOfAccount, value); }
        }

        public SubsidiarySetup(Session session) : base(session) { }
        public SubsidiarySetup() : base(new Session()) { }
        public override void AfterConstruction() { base.AfterConstruction(); }

        public static bool IsExist(int v)
        {
            if (SubsidiarySetup.GetByAccountId(v) != null)
                return true;
            else
                return false;
        }
        public static SubsidiarySetup GetByAccountId(Int32 AccountId, Session session = null)
        {
            if (session == null)
            { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }

            string criteria = "AccountId=" + AccountId.ToString();
            XPCollection SubsidiarySetupList = new XPCollection(session, typeof(SubsidiarySetup), CriteriaOperator.Parse(criteria));
            if (SubsidiarySetupList.Count > 0)
                return SubsidiarySetupList[0] as SubsidiarySetup;
            else
                return null;
        }


    }



    //public partial class SubsidiaryAccounts : XPCustomObject
    //{
    //    private string _Remarks;
    //    private int _AccountId;
    //    int fAccountsReceivableId;
    //    [Key(true)]
    //    public int AccountsReceivableId
    //    {
    //        get { return fAccountsReceivableId; }
    //        set { SetPropertyValue<int>("AccountsReceivableId", ref fAccountsReceivableId, value); }
    //    }

    //    int fAccountsReceivableConfigId;
    //    public int AccountsReceivableConfigId
    //    {
    //        get { return fAccountsReceivableConfigId; }
    //        set { SetPropertyValue<int>("AccountsReceivableConfigId", ref fAccountsReceivableConfigId, value); }
    //    }


    //    int fDocumentId;
    //    public int DocumentId
    //    {
    //        get { return fDocumentId; }
    //        set { SetPropertyValue<int>("DocumentId", ref fDocumentId, value); }
    //    }


    //    public int AccountId
    //    {
    //        get
    //        {
    //            return _AccountId;
    //        }
    //        set
    //        {
    //            SetPropertyValue("AccountId", ref _AccountId, value);
    //        }
    //    }


    //    int? fContactId;
    //    public int? ContactId
    //    {
    //        get { return fContactId; }
    //        set { SetPropertyValue<int?>("ContactId", ref fContactId, value); }
    //    }
    //    int? fCustomerId;
    //    public int? CustomerId
    //    {
    //        get { return fCustomerId; }
    //        set { SetPropertyValue<int?>("CustomerId", ref fCustomerId, value); }
    //    }
    //    int? fPersonnelId;
    //    public int? PersonnelId
    //    {
    //        get { return fPersonnelId; }
    //        set { SetPropertyValue<int?>("PersonnelId", ref fPersonnelId, value); }
    //    }
    //    int? fProviderId;
    //    public int? ProviderId
    //    {
    //        get { return fProviderId; }
    //        set { SetPropertyValue<int?>("ProviderId", ref fProviderId, value); }
    //    }
    //    int? fBranchId;
    //    public int? BranchId
    //    {
    //        get { return fBranchId; }
    //        set { SetPropertyValue<int?>("BranchId", ref fBranchId, value); }
    //    }
    //    int? fMemberId;
    //    public int? MemberId
    //    {
    //        get { return fMemberId; }
    //        set { SetPropertyValue<int?>("MemberId", ref fMemberId, value); }
    //    }

    //    int? fHostBranchId;
    //    public int? HostBranchId
    //    {
    //        get { return fHostBranchId; }
    //        set { SetPropertyValue<int?>("HostBranchId", ref fHostBranchId, value); }
    //    }


    //    Nullable<int> fSalesHeaderId;
    //    public Nullable<int> SalesHeaderId
    //    {
    //        get { return fSalesHeaderId; }
    //        set { SetPropertyValue<Nullable<int>>("SalesHeaderId", ref fSalesHeaderId, value); }
    //    }

    //    DateTime fTransactionDate;
    //    public DateTime TransactionDate
    //    {
    //        get { return fTransactionDate; }
    //        set { SetPropertyValue<DateTime>("TransactionDate", ref fTransactionDate, value); }
    //    }

    //    Nullable<int> fCollectorId;
    //    public Nullable<int> CollectorId
    //    {
    //        get { return fCollectorId; }
    //        set { SetPropertyValue<Nullable<int>>("CollectorId", ref fCollectorId, value); }
    //    }
    //    byte fPaymentInterval;
    //    public byte PaymentInterval
    //    {
    //        get { return fPaymentInterval; }
    //        set { SetPropertyValue<byte>("PaymentInterval", ref fPaymentInterval, value); }
    //    }
    //    DateTime fDueDate;
    //    public DateTime DueDate
    //    {
    //        get { return fDueDate; }
    //        set { SetPropertyValue<DateTime>("DueDate", ref fDueDate, value); }
    //    }
    //    decimal fAmount;
    //    public decimal Amount
    //    {
    //        get { return fAmount; }
    //        set { SetPropertyValue<decimal>("Amount", ref fAmount, value); }
    //    }
    //    decimal fSalesTaxAmount;
    //    public decimal SalesTaxAmount
    //    {
    //        get { return fSalesTaxAmount; }
    //        set { SetPropertyValue<decimal>("SalesTaxAmount", ref fSalesTaxAmount, value); }
    //    }
    //    decimal fSalesDiscount;
    //    public decimal SalesDiscount
    //    {
    //        get { return fSalesDiscount; }
    //        set { SetPropertyValue<decimal>("SalesDiscount", ref fSalesDiscount, value); }
    //    }
    //    [Size(50)]
    //    public string Remarks
    //    {
    //        get
    //        {
    //            return _Remarks;
    //        }
    //        set
    //        {
    //            SetPropertyValue("Remarks", ref _Remarks, value);
    //        }
    //    }

    //    string fReference;
    //    [Size(15)]
    //    public string Reference
    //    {
    //        get { return fReference; }
    //        set { SetPropertyValue<string>("Reference", ref fReference, value); }
    //    }
    //    string fCustomerReference;
    //    [Size(15)]
    //    public string CustomerReference
    //    {
    //        get { return fCustomerReference; }
    //        set { SetPropertyValue<string>("CustomerReference", ref fCustomerReference, value); }
    //    }

    //    decimal fAmountPaid;
    //    public decimal AmountPaid
    //    {
    //        get { return fAmountPaid; }
    //        set { SetPropertyValue<decimal>("AmountPaid", ref fAmountPaid, value); }
    //    }

    //    decimal? fAdjustmentAmount;
    //    public decimal? AdjustmentAmount
    //    {
    //        get { return fAdjustmentAmount; }
    //        set { SetPropertyValue<decimal?>("AdjustmentAmount", ref fAdjustmentAmount, value); }
    //    }

    //    decimal fBalance;
    //    public decimal Balance
    //    {
    //        get { return fBalance; }
    //        set { SetPropertyValue<decimal>("Balance", ref fBalance, value); }
    //    }
    //    decimal fAmountPending;
    //    public decimal AmountPending
    //    {
    //        get { return fAmountPending; }
    //        set { SetPropertyValue<decimal>("AmountPending", ref fAmountPending, value); }
    //    }
    //    DateTime fDateLastPaid;
    //    public DateTime DateLastPaid
    //    {
    //        get { return fDateLastPaid; }
    //        set { SetPropertyValue<DateTime>("DateLastPaid", ref fDateLastPaid, value); }
    //    }
    //    bool fIsCancelled;
    //    public bool IsCancelled
    //    {
    //        get { return fIsCancelled; }
    //        set { SetPropertyValue<bool>("IsCancelled", ref fIsCancelled, value); }
    //    }

    //    bool fIsSurcharged;
    //    public bool IsSurcharged
    //    {
    //        get { return fIsSurcharged; }
    //        set { SetPropertyValue<bool>("IsSurcharged", ref fIsSurcharged, value); }
    //    }
    //    public AccountsReceivableTrade(Session session) : base(session) { }
    //    public AccountsReceivableTrade() : base(new Session()) { }
    //    public override void AfterConstruction() { base.AfterConstruction(); }
    //}


    public partial class AccountingReportHeader : XPCustomObject
    {
        int fAccountingReportId;
        [Key(true)]
        public int AccountingReportId
        {
            get { return fAccountingReportId; }
            set { SetPropertyValue<int>("AccountingReportId", ref fAccountingReportId, value); }
        }
        int fAccountingPeriodId;
        public int AccountingPeriodId
        {
            get { return fAccountingPeriodId; }
            set { SetPropertyValue<int>("AccountingPeriodId", ref fAccountingPeriodId, value); }
        }
        int fDocumentId;
        public int DocumentId
        {
            get { return fDocumentId; }
            set { SetPropertyValue<int>("DocumentId", ref fDocumentId, value); }
        }
        DateTime fStartDate;
        public DateTime StartDate
        {
            get { return fStartDate; }
            set { SetPropertyValue<DateTime>("StartDate", ref fStartDate, value); }
        }
        DateTime fEndDate;
        public DateTime EndDate
        {
            get { return fEndDate; }
            set { SetPropertyValue<DateTime>("EndDate", ref fEndDate, value); }
        }
        DateTime fGenerationDate;
        public DateTime GenerationDate
        {
            get { return fGenerationDate; }
            set { SetPropertyValue<DateTime>("GenerationDate", ref fGenerationDate, value); }
        }
        int fTrialBalanceId;
        public int TrialBalanceId
        {
            get { return fTrialBalanceId; }
            set { SetPropertyValue<int>("TrialBalanceId", ref fTrialBalanceId, value); }
        }
        public AccountingReportHeader(Session session) : base(session) { }
        public AccountingReportHeader() : base(new Session()) { }
        public override void AfterConstruction() { base.AfterConstruction(); }
    }

    public partial class SalesDetail : XPCustomObject
    {
        int fSalesDetailId;
        [Key(true)]
        public int SalesDetailId
        {
            get { return fSalesDetailId; }
            set { SetPropertyValue<int>("SalesDetailId", ref fSalesDetailId, value); }
        }
        int fSalesHeaderId;
        public int SalesHeaderId
        {
            get { return fSalesHeaderId; }
            set { SetPropertyValue<int>("SalesHeaderId", ref fSalesHeaderId, value); }
        }
        int fInventoryId;
        public int InventoryId
        {
            get { return fInventoryId; }
            set { SetPropertyValue<int>("InventoryId", ref fInventoryId, value); }
        }
        Nullable<int> fPackageId;
        public Nullable<int> PackageId
        {
            get { return fPackageId; }
            set { SetPropertyValue<Nullable<int>>("PackageId", ref fPackageId, value); }
        }
        Nullable<int> fStockId;
        public Nullable<int> StockId
        {
            get { return fStockId; }
            set { SetPropertyValue<Nullable<int>>("StockId", ref fStockId, value); }
        }

        Nullable<int> fJobId;
        public Nullable<int> JobId
        {
            get { return fJobId; }
            set { SetPropertyValue<Nullable<int>>("JobId", ref fJobId, value); }
        }

        int? fStockMovementId;
        public int? StockMovementId
        {
            get { return fStockMovementId; }
            set { SetPropertyValue<int?>("StockMovementId", ref fStockMovementId, value); }
        }

        int? fSalesOrderDetailId;
        public int? SalesOrderDetailId
        {
            get { return fSalesOrderDetailId; }
            set { SetPropertyValue<int?>("SalesOrderDetailId", ref fSalesOrderDetailId, value); }
        }

        int? fJobOrderDetailId;
        public int? JobOrderDetailId
        {
            get { return fJobOrderDetailId; }
            set { SetPropertyValue<int?>("JobOrderDetailId", ref fJobOrderDetailId, value); }
        }
        int? fDeliveryDetailId;
        public int? DeliveryDetailId
        {
            get { return fDeliveryDetailId; }
            set { SetPropertyValue<int?>("DeliveryDetailId", ref fDeliveryDetailId, value); }
        }
        string fUnitOfMeasure;
        [Size(10)]
        public string UnitOfMeasure
        {
            get { return fUnitOfMeasure; }
            set { SetPropertyValue<string>("UnitOfMeasure", ref fUnitOfMeasure, value); }
        }

        string fStockCode;
        [Size(25)]
        public string StockCode
        {
            get { return fStockCode; }
            set { SetPropertyValue<string>("StockCode", ref fStockCode, value); }
        }

        string fStockDescription;
        [Size(127)]
        public string StockDescription
        {
            get { return fStockDescription; }
            set { SetPropertyValue<string>("StockDescription", ref fStockDescription, value); }
        }

        string fSerialNumbers;
        [Size(SizeAttribute.Unlimited)]
        public string SerialNumbers
        {
            get { return fSerialNumbers; }
            set { SetPropertyValue<string>("SerialNumbers", ref fSerialNumbers, value); }
        }

        Nullable<int> fNumberOfBuys;
        public Nullable<int> NumberOfBuys
        {
            get { return fNumberOfBuys; }
            set { SetPropertyValue<Nullable<int>>("NumberOfBuys", ref fNumberOfBuys, value); }
        }

        decimal fQuantity;
        public decimal Quantity
        {
            get { return fQuantity; }
            set { SetPropertyValue<decimal>("Quantity", ref fQuantity, value); }
        }

        decimal? fRetailPrice;
        public decimal? RetailPrice
        {
            get { return fRetailPrice; }
            set { SetPropertyValue<decimal?>("RetailPrice", ref fRetailPrice, value); }
        }

        decimal? fUnitPriceDiscount;
        public decimal? UnitPriceDiscount
        {
            get { return fUnitPriceDiscount; }
            set { SetPropertyValue<decimal?>("UnitPriceDiscount", ref fUnitPriceDiscount, value); }
        }



        decimal fUnitPrice;
        public decimal UnitPrice
        {
            get { return fUnitPrice; }
            set { SetPropertyValue<decimal>("UnitPrice", ref fUnitPrice, value); }
        }

        decimal fUnitPriceTaxExcluded;
        [ColumnDefaultValue(0)]
        public decimal UnitPriceTaxExcluded
        {
            get { return fUnitPriceTaxExcluded; }
            set { SetPropertyValue<decimal>("UnitPriceTaxExcluded", ref fUnitPriceTaxExcluded, value); }
        }


        decimal fTotalAmount;
        public decimal TotalAmount
        {
            get { return fTotalAmount; }
            set { SetPropertyValue<decimal>("TotalAmount", ref fTotalAmount, value); }
        }
        decimal fUnitSalesTax;
        [ColumnDefaultValue(0)]
        public decimal UnitSalesTax
        {
            get { return fUnitSalesTax; }
            set { SetPropertyValue<decimal>("UnitSalesTax", ref fUnitSalesTax, value); }
        }
        decimal fTotalSalesTax;
        public decimal TotalSalesTax
        {
            get { return fTotalSalesTax; }
            set { SetPropertyValue<decimal>("TotalSalesTax", ref fTotalSalesTax, value); }
        }

        decimal fDiscount;
        public decimal Discount
        {
            get { return fDiscount; }
            set { SetPropertyValue<decimal>("Discount", ref fDiscount, value); }
        }
        bool fItemIsCancelled;
        public bool ItemIsCancelled
        {
            get { return fItemIsCancelled; }
            set { SetPropertyValue<bool>("ItemIsCancelled", ref fItemIsCancelled, value); }
        }
        decimal fUnitCost;
        public decimal UnitCost
        {
            get { return fUnitCost; }
            set { SetPropertyValue<decimal>("UnitCost", ref fUnitCost, value); }
        }
        decimal fTotalCost;
        public decimal TotalCost
        {
            get { return fTotalCost; }
            set { SetPropertyValue<decimal>("TotalCost", ref fTotalCost, value); }
        }
        decimal fMargin;
        public decimal Margin
        {
            get { return fMargin; }
            set { SetPropertyValue<decimal>("Margin", ref fMargin, value); }
        }

        DateTime fTransactionDate;
        public DateTime TransactionDate
        {
            get { return fTransactionDate; }
            set { SetPropertyValue<DateTime>("TransactionDate", ref fTransactionDate, value); }
        }

        int fTime;
        public int Time
        {
            get { return fTime; }
            set { SetPropertyValue<int>("Time", ref fTime, value); }
        }
        string fIP_Address;
        [Size(19)]
        public string IP_Address
        {
            get { return fIP_Address; }
            set { SetPropertyValue<string>("IP_Address", ref fIP_Address, value); }
        }

        string fMAC_Address;
        [Size(19)]
        public string MAC_Address
        {
            get { return fMAC_Address; }
            set { SetPropertyValue<string>("MAC_Address", ref fMAC_Address, value); }
        }
        string fMachineName;
        [Size(19)]
        public string MachineName
        {
            get { return fMachineName; }
            set { SetPropertyValue<string>("MachineName", ref fMachineName, value); }
        }

        int fReceiptNumber;
        [Size(19)]
        public int ReceiptNumber
        {
            get { return fReceiptNumber; }
            set { SetPropertyValue<int>("ReceiptNumber", ref fReceiptNumber, value); }
        }

        bool fIsProcessedForDerivatives;
        public bool IsProcessedForDerivatives
        {
            get { return fIsProcessedForDerivatives; }
            set { SetPropertyValue<bool>("IsProcessedForDerivatives", ref fIsProcessedForDerivatives, value); }
        }

        bool? fIsTakeOut;
        public bool? IsTakeOut
        {
            get { return fIsTakeOut; }
            set { SetPropertyValue<bool?>("IsTakeOut", ref fIsTakeOut, value); }
        }
        bool fIsServed;
        public bool IsServed
        {
            get { return fIsServed; }
            set { SetPropertyValue<bool>("IsServed", ref fIsServed, value); }
        }

        bool fIsTaxIncluded;
        public bool IsTaxIncluded
        {
            get { return fIsTaxIncluded; }
            set { SetPropertyValue<bool>("IsTaxIncluded", ref fIsTaxIncluded, value); }
        }
        bool fUnitPriceIsTaxIncluded;
        public bool UnitPriceIsTaxIncluded
        {
            get { return fUnitPriceIsTaxIncluded; }
            set { SetPropertyValue<bool>("UnitPriceIsTaxIncluded", ref fUnitPriceIsTaxIncluded, value); }
        }
        bool fIsZeroRate;
        public bool IsZeroRate
        {
            get { return fIsZeroRate; }
            set { SetPropertyValue<bool>("IsZeroRate", ref fIsZeroRate, value); }
        }
        bool fIsInventoryUpdated;
        public bool IsInventoryUpdated
        {
            get { return fIsInventoryUpdated; }
            set { SetPropertyValue<bool>("IsInventoryUpdated", ref fIsInventoryUpdated, value); }
        }

        decimal? fTotalPriceTaxIncluded;
        public decimal? TotalPriceTaxIncluded
        {
            get { return fTotalPriceTaxIncluded; }
            set { SetPropertyValue<decimal?>("TotalPriceTaxIncluded", ref fTotalPriceTaxIncluded, value); }
        }
        decimal? fTotalPriceTaxExcluded;
        public decimal? TotalPriceTaxExcluded
        {
            get { return fTotalPriceTaxExcluded; }
            set { SetPropertyValue<decimal?>("TotalPriceTaxExcluded", ref fTotalPriceTaxExcluded, value); }
        }

        bool fIsUploaded;
        public bool IsUploaded
        {
            get { return fIsUploaded; }
            set { SetPropertyValue<bool>("IsUploaded", ref fIsUploaded, value); }
        }

        int? fCostCenterId;
        public int? CostCenterId
        {
            get { return fCostCenterId; }
            set { SetPropertyValue<int?>("CostCenterId", ref fCostCenterId, value); }
        }

        string fSalesReturnDetailIds;
        public string SalesReturnDetailIds
        {
            get { return fSalesReturnDetailIds; }
            set { SetPropertyValue<string>("SalesReturnDetailIds", ref fSalesReturnDetailIds, value); }
        }


        public SalesDetail(Session session) : base(session) { }
        public SalesDetail() : base(new Session()) { }
        public override void AfterConstruction() { base.AfterConstruction(); }


    }

    public partial class Delivery : XPCustomObject
    {
        int fDeliveryId;
        [Key(true)]
        public int DeliveryId
        {
            get { return fDeliveryId; }
            set { SetPropertyValue<int>("DeliveryId", ref fDeliveryId, value); }
        }
        int fDocumentId;
        public int DocumentId
        {
            get { return fDocumentId; }
            set { SetPropertyValue<int>("DocumentId", ref fDocumentId, value); }
        }

        int fTransactionId;
        public int TransactionId
        {
            get { return fTransactionId; }
            set { SetPropertyValue<int>("TransactionId", ref fTransactionId, value); }
        }

        DateTime fDeliveryDate;
        public DateTime DeliveryDate
        {
            get { return fDeliveryDate; }
            set { SetPropertyValue<DateTime>("DeliveryDate", ref fDeliveryDate, value); }
        }


        private string _ConsigneeName;
        [Size(100)]
        public string ConsigneeName
        {
            get
            {
                return _ConsigneeName;
            }
            set
            {
                SetPropertyValue("ConsigneeName", ref _ConsigneeName, value);
            }
        }



        private Nullable<int> _IssuanceTypeId;
        public Nullable<int> IssuanceTypeId
        {
            get
            {
                return _IssuanceTypeId;
            }
            set
            {
                SetPropertyValue<Nullable<int>>("IssuanceTypeId", ref _IssuanceTypeId, value);
            }
        }

        Nullable<int> fCustomerId;
        public Nullable<int> CustomerId
        {
            get { return fCustomerId; }
            set { SetPropertyValue<Nullable<int>>("CustomerId", ref fCustomerId, value); }
        }
        int fTotalQuantity;

        Nullable<int> fMemberId;
        public Nullable<int> MemberId
        {
            get { return fMemberId; }
            set { SetPropertyValue<Nullable<int>>("MemberId", ref fMemberId, value); }
        }

        Nullable<int> fSubsidiaryAccountId;
        public Nullable<int> SubsidiaryAccountId
        {
            get { return fSubsidiaryAccountId; }
            set { SetPropertyValue<Nullable<int>>("SubsidiaryAccountId", ref fSubsidiaryAccountId, value); }
        }

        public int TotalQuantity
        {
            get { return fTotalQuantity; }
            set { SetPropertyValue<int>("TotalQuantity", ref fTotalQuantity, value); }
        }
        decimal fTotalAmount;
        public decimal TotalAmount
        {
            get { return fTotalAmount; }
            set { SetPropertyValue<decimal>("TotalAmount", ref fTotalAmount, value); }
        }
        string fVehicleId;
        [Size(10)]
        public string VehicleId
        {
            get { return fVehicleId; }
            set { SetPropertyValue<string>("VehicleId", ref fVehicleId, value); }
        }
        Nullable<int> fTripTicketId;
        public Nullable<int> TripTicketId
        {
            get { return fTripTicketId; }
            set { SetPropertyValue<Nullable<int>>("TripTicketId", ref fTripTicketId, value); }
        }
        int? fBranchId;
        public int? BranchId
        {
            get { return fBranchId; }
            set { SetPropertyValue<int?>("BranchId", ref fBranchId, value); }
        }

        int? fClientId;
        public int? ClientId
        {
            get { return fClientId; }
            set { SetPropertyValue<int?>("ClientId", ref fClientId, value); }
        }

        int? fHostBranchId;
        public int? HostBranchId
        {
            get { return fHostBranchId; }
            set { SetPropertyValue<int?>("HostBranchId", ref fHostBranchId, value); }
        }

        int? fDestinationBranchId;
        public int? DestinationBranchId
        {
            get { return fDestinationBranchId; }
            set { SetPropertyValue<int?>("DestinationBranchId", ref fDestinationBranchId, value); }
        }
        int? fPersonnelId;
        public int? PersonnelId
        {
            get { return fPersonnelId; }
            set { SetPropertyValue<int?>("PersonnelId", ref fPersonnelId, value); }
        }
        int? fContactId;
        public int? ContactId
        {
            get { return fContactId; }
            set { SetPropertyValue<int?>("ContactId", ref fContactId, value); }
        }
        int? fProviderId;
        public int? ProviderId
        {
            get { return fProviderId; }
            set { SetPropertyValue<int?>("ProviderId", ref fProviderId, value); }
        }

        int? fStockRequestId;
        public int? StockRequestId
        {
            get { return fStockRequestId; }
            set { SetPropertyValue<int?>("StockRequestId", ref fStockRequestId, value); }
        }

        int? fPurchaseReturnId;
        public int? PurchaseReturnId
        {
            get { return fPurchaseReturnId; }
            set { SetPropertyValue<int?>("PurchaseReturnId", ref fPurchaseReturnId, value); }
        }



        private bool _IsDelivered;
        public bool IsDelivered
        {
            get
            {
                return _IsDelivered;
            }
            set
            {
                SetPropertyValue("IsDelivered", ref _IsDelivered, value);
            }
        }

        private bool _IsCancelled;

        public bool IsCancelled
        {
            get
            {
                return _IsCancelled;
            }
            set
            {
                SetPropertyValue("IsCancelled", ref _IsCancelled, value);
            }
        }

        private bool _IsApproved;

        public bool IsApproved
        {
            get
            {
                return _IsApproved;
            }
            set
            {
                SetPropertyValue("IsApproved", ref _IsApproved, value);
            }
        }

        private bool _IsInTransit;
        public bool IsInTransit
        {
            get
            {
                return _IsInTransit;
            }
            set
            {
                SetPropertyValue("IsInTransit", ref _IsInTransit, value);
            }
        }

        int? fDestinationWarehouseId;
        public int? DestinationWarehouseId
        {
            get { return fDestinationWarehouseId; }
            set { SetPropertyValue<int?>("DestinationWarehouseId", ref fDestinationWarehouseId, value); }
        }

        int? fStatementOfAccountId;
        public int? StatementOfAccountDetailId
        {
            get { return fStatementOfAccountId; }
            set { SetPropertyValue<int?>("StatementOfAccountId", ref fStatementOfAccountId, value); }
        }


        int? fAR_VoucherId;
        public int? AR_VoucherId
        {
            get { return fAR_VoucherId; }
            set { SetPropertyValue<int?>("AR_VoucherId", ref fAR_VoucherId, value); }
        }


        int? fAdjustment_VoucherId;
        public int? Adjustment_VoucherId
        {
            get { return fAdjustment_VoucherId; }
            set { SetPropertyValue<int?>("Adjustment_VoucherId", ref fAdjustment_VoucherId, value); }
        }



        string _Remarks;
        public string Remarks
        {
            get
            {
                return _Remarks;
            }
            set
            {
                SetPropertyValue("Remarks", ref _Remarks, value);
            }
        }

        string _ReceiverName;
        public string ReceiverName
        {
            get
            {
                return _ReceiverName;
            }
            set
            {
                SetPropertyValue("ReceiverName", ref _ReceiverName, value);
            }
        }

        DateTime fReceiptDate;
        public DateTime ReceiptDate
        {
            get { return fReceiptDate; }
            set { SetPropertyValue<DateTime>("ReceiptDate", ref fReceiptDate, value); }
        }


        byte? fStatus;
        public byte? Status
        {
            get { return fStatus; }
            set { SetPropertyValue<byte?>("Status", ref fStatus, value); }
        }

        int? fCostCenterId;
        public int? CostCenterId
        {
            get { return fCostCenterId; }
            set { SetPropertyValue<int?>("CostCenterId", ref fCostCenterId, value); }
        }


        int? fDepartmentId;
        public int? DepartmentId
        {
            get { return fDepartmentId; }
            set { SetPropertyValue<int?>("DepartmentId", ref fDepartmentId, value); }
        }

        int? fDivisionId;
        public int? DivisionId
        {
            get { return fDivisionId; }
            set { SetPropertyValue<int?>("DivisionId", ref fDivisionId, value); }
        }
        int? fSectionId;
        public int? SectionId
        {
            get { return fSectionId; }
            set { SetPropertyValue<int?>("SectionId", ref fSectionId, value); }
        }


        public Delivery(Session session) : base(session) { }
        public Delivery() : base(new Session()) { }
        public override void AfterConstruction() { base.AfterConstruction(); }
    }

    public partial class StockRequest : XPCustomObject
    {
        int fStockRequestId;
        [Key(true)]
        public int StockRequestId
        {
            get { return fStockRequestId; }
            set { SetPropertyValue<int>("StockRequestId", ref fStockRequestId, value); }
        }
        int fDocumentId;
        public int DocumentId
        {
            get { return fDocumentId; }
            set { SetPropertyValue<int>("DocumentId", ref fDocumentId, value); }
        }

        int fTransactionId;
        public int TransactionId
        {
            get { return fTransactionId; }
            set { SetPropertyValue<int>("TransactionId", ref fTransactionId, value); }
        }

        DateTime fStockRequestDate;
        public DateTime StockRequestDate
        {
            get { return fStockRequestDate; }
            set { SetPropertyValue<DateTime>("StockRequestDate", ref fStockRequestDate, value); }
        }
        Nullable<int> fCustomerId;
        public Nullable<int> CustomerId
        {
            get { return fCustomerId; }
            set { SetPropertyValue<Nullable<int>>("CustomerId", ref fCustomerId, value); }
        }
        int fTotalQuantity;
        public int TotalQuantity
        {
            get { return fTotalQuantity; }
            set { SetPropertyValue<int>("TotalQuantity", ref fTotalQuantity, value); }
        }
        decimal fTotalAmount;
        public decimal TotalAmount
        {
            get { return fTotalAmount; }
            set { SetPropertyValue<decimal>("TotalAmount", ref fTotalAmount, value); }
        }
        string fVehicleId;
        [Size(10)]
        public string VehicleId
        {
            get { return fVehicleId; }
            set { SetPropertyValue<string>("VehicleId", ref fVehicleId, value); }
        }
        Nullable<int> fTripTicketId;
        public Nullable<int> TripTicketId
        {
            get { return fTripTicketId; }
            set { SetPropertyValue<Nullable<int>>("TripTicketId", ref fTripTicketId, value); }
        }
        int? fBranchId;
        public int? BranchId
        {
            get { return fBranchId; }
            set { SetPropertyValue<int?>("BranchId", ref fBranchId, value); }
        }
        int? fPersonnelId;
        public int? PersonnelId
        {
            get { return fPersonnelId; }
            set { SetPropertyValue<int?>("PersonnelId", ref fPersonnelId, value); }
        }
        int? fContactId;
        public int? ContactId
        {
            get { return fContactId; }
            set { SetPropertyValue<int?>("ContactId", ref fContactId, value); }
        }
        int? fProviderId;
        public int? ProviderId
        {
            get { return fProviderId; }
            set { SetPropertyValue<int?>("ProviderId", ref fProviderId, value); }
        }

        int? fSubsidiaryAccountId;
        public int? SubsidiaryAccountId
        {
            get { return fSubsidiaryAccountId; }
            set { SetPropertyValue<int?>("SubsidiaryAccountId", ref fSubsidiaryAccountId, value); }
        }

        int? fClientId;
        public int? ClientId
        {
            get { return fClientId; }
            set { SetPropertyValue<int?>("ClientId", ref fClientId, value); }
        }

        int? fMemberId;
        public int? MemberId
        {
            get { return fMemberId; }
            set { SetPropertyValue<int?>("MemberId", ref fMemberId, value); }
        }

        private bool _IsDelivered;
        public bool IsDelivered
        {
            get
            {
                return _IsDelivered;
            }
            set
            {
                SetPropertyValue("IsDelivered", ref _IsDelivered, value);
            }
        }


        private bool _IsCancelled;

        public bool IsCancelled
        {
            get
            {
                return _IsCancelled;
            }
            set
            {
                SetPropertyValue("IsCancelled", ref _IsCancelled, value);
            }
        }

        int? fHostBranchId;
        public int? HostBranchId
        {
            get { return fHostBranchId; }
            set { SetPropertyValue<int?>("HostBranchId", ref fHostBranchId, value); }
        }

        private bool _IsInTransit;
        public bool IsInTransit
        {
            get
            {
                return _IsInTransit;
            }
            set
            {
                SetPropertyValue("IsInTransit", ref _IsInTransit, value);
            }
        }

        string _Remarks;
        public string Remarks
        {
            get
            {
                return _Remarks;
            }
            set
            {
                SetPropertyValue("Remarks", ref _Remarks, value);
            }
        }

        byte? fStatus;
        public byte? Status
        {
            get { return fStatus; }
            set { SetPropertyValue<byte?>("Status", ref fStatus, value); }
        }

        int? fCostCenterId;
        public int? CostCenterId
        {
            get { return fCostCenterId; }
            set { SetPropertyValue<int?>("CostCenterId", ref fCostCenterId, value); }
        }

        int? fDepartmentId;
        public int? DepartmentId
        {
            get { return fDepartmentId; }
            set { SetPropertyValue<int?>("DepartmentId", ref fDepartmentId, value); }
        }

        int? fDivisionId;
        public int? DivisionId
        {
            get { return fDivisionId; }
            set { SetPropertyValue<int?>("DivisionId", ref fDivisionId, value); }
        }
        int? fSectionId;
        public int? SectionId
        {
            get { return fSectionId; }
            set { SetPropertyValue<int?>("SectionId", ref fSectionId, value); }
        }
        public StockRequest(Session session) : base(session) { }
        public StockRequest() : base(new Session()) { }
        public override void AfterConstruction() { base.AfterConstruction(); }

    }
    public partial class EntityType : XPCustomObject
    {
        char fTypeCode;
        [Key]
        public char TypeCode
        {
            get { return fTypeCode; }
            set { SetPropertyValue<char>("TypeCode", ref fTypeCode, value); }
        }
        string fDescription;
        [Size(30)]
        public string Description
        {
            get { return fDescription; }
            set { SetPropertyValue<string>("Description", ref fDescription, value); }
        }
        public EntityType(Session session) : base(session) { }
        public EntityType() : base(new Session()) { }
        public override void AfterConstruction() { base.AfterConstruction(); }
    }

    public partial class DocumentLog : XPCustomObject
    {
        private string _LastDocReference;
        //   private Nullable<int> _BranchId;
        int fDocumentId;
        [Key(true)]
        public int DocumentId
        {
            get { return fDocumentId; }
            set
            {
                SetPropertyValue<int>("DocumentId", ref fDocumentId, value);

            }
        }

        string fDocCode;
        [Size(10)]
        public string DocCode
        {
            get { return fDocCode; }
            set { SetPropertyValue<string>("DocCode", ref fDocCode, value); }
        }
        DateTime fTransactionDate;
        public DateTime TransactionDate
        {
            get { return fTransactionDate; }
            set { SetPropertyValue<DateTime>("TransactionDate", ref fTransactionDate, value); }
        }
        string fSeriesNumber;
        [Size(10)]
        public string SeriesNumber
        {
            get { return fSeriesNumber; }
            set { SetPropertyValue<string>("SeriesNumber", ref fSeriesNumber, value); }
        }
        string fDocNo;
        [Size(10)]
        public string DocNo
        {
            get { return fDocNo; }
            set { SetPropertyValue<string>("DocNo", ref fDocNo, value); }
        }

        string fBranchDocNo;
        [Size(10)]
        public string BranchDocNo
        {
            get { return fBranchDocNo; }
            set { SetPropertyValue<string>("BranchDocNo", ref fBranchDocNo, value); }
        }

        int fCompanyId;
        public int CompanyId
        {
            get { return fCompanyId; }
            set { SetPropertyValue<int>("CompanyId", ref fCompanyId, value); }
        }
        Nullable<int> fDepartmentId;
        public Nullable<int> DepartmentId
        {
            get { return fDepartmentId; }
            set { SetPropertyValue<Nullable<int>>("DepartmentId", ref fDepartmentId, value); }
        }
        Nullable<int> fDivisionId;
        public Nullable<int> DivisionId
        {
            get { return fDivisionId; }
            set { SetPropertyValue<Nullable<int>>("DivisionId", ref fDivisionId, value); }
        }
        Nullable<int> fSectionId;
        public Nullable<int> SectionId
        {
            get { return fSectionId; }
            set { SetPropertyValue<Nullable<int>>("SectionId", ref fSectionId, value); }
        }


        Nullable<int> fBranchId;
        public Nullable<int> HostBranchId
        {
            get { return fBranchId; }
            set { SetPropertyValue<Nullable<int>>("HostBranchId", ref fBranchId, value); }
        }

        DateTime fCreated;
        public DateTime Created
        {
            get { return fCreated; }
            set { SetPropertyValue<DateTime>("Created", ref fCreated, value); }
        }
        Nullable<int> fCreatedBy;
        public Nullable<int> CreatedBy
        {
            get { return fCreatedBy; }
            set { SetPropertyValue<Nullable<int>>("CreatedBy", ref fCreatedBy, value); }
        }
        bool fIsCancelled;
        public bool IsCancelled
        {
            get { return fIsCancelled; }
            set { SetPropertyValue<bool>("IsCancelled", ref fIsCancelled, value); }
        }

        [Size(15)]
        public string LastDocReference
        {
            get
            {
                return _LastDocReference;
            }
            set
            {
                SetPropertyValue("LastDocReference", ref _LastDocReference, value);
            }
        }

        string fReferenceDoc;
        public string ReferenceDoc
        {
            get { return fReferenceDoc; }
            set { SetPropertyValue<string>("ReferenceDoc", ref fReferenceDoc, value); }
        }
        string fReferenceDoc2;
        public string ReferenceDoc2
        {
            get { return fReferenceDoc2; }
            set { SetPropertyValue<string>("ReferenceDoc2", ref fReferenceDoc2, value); }
        }

        public bool IsAppendOK
        { get; set; }

        protected override void OnChanged(string propertyName, object oldValue, object newValue)
        {
            base.OnChanged(propertyName, oldValue, newValue);
            if (propertyName == "DocumentId")
                IsAppendOK = true;

        }

        bool fIsUndone;
        public bool IsUndone
        {
            get { return fIsUndone; }
            set { SetPropertyValue<bool>("IsUndone", ref fIsUndone, value); }
        }

        string fTransactionIds;
        [Size(255)]
        public string TransactionIds
        {
            get { return fTransactionIds; }
            set { SetPropertyValue<string>("TransactionIds", ref fTransactionIds, value); }
        }

        #region "BIR Compliance"
        private string _BIRControlNumber;
        [Size(20)]
        public string BIRControlNumber
        {
            get { return _BIRControlNumber; }
            set { SetPropertyValue("BIRControlNumber", ref _BIRControlNumber, value); }
        }

        private DateTime? _BIRSubmissionDate;
        public DateTime? BIRSubmissionDate
        {
            get { return _BIRSubmissionDate; }
            set { SetPropertyValue("BIRSubmissionDate", ref _BIRSubmissionDate, value); }
        }

        private string _CancellationReason;
        [Size(255)]
        public string CancellationReason
        {
            get { return _CancellationReason; }
            set { SetPropertyValue("CancellationReason", ref _CancellationReason, value); }
        }

        #endregion "BIR Compliance"

        public DocumentLog(Session session) : base(session) { }
        public DocumentLog() : base(new Session()) { }
        public override void AfterConstruction()
        {
            base.AfterConstruction();

        }


    }


    public partial class DocumentMedia : XPCustomObject
    {
        private string _LastDocReference;
        //   private Nullable<int> _BranchId;
        int fDocumentMediaId;
        [Key(true)]
        public int DocumentMediaId
        {
            get { return fDocumentMediaId; }
            set
            {
                SetPropertyValue<int>("DocumentId", ref fDocumentMediaId, value);

            }
        }
        DateTime fTransactionDate;
        public DateTime TransactionDate
        {
            get { return fTransactionDate; }
            set { SetPropertyValue<DateTime>("TransactionDate", ref fTransactionDate, value); }
        }



        Nullable<int> fCustomerId;
        public Nullable<int> CustomerId
        {
            get { return fCustomerId; }
            set { SetPropertyValue<Nullable<int>>("CustomerId", ref fCustomerId, value); }
        }

        string fSourcePath;
        [Size(255)]
        public string SourcePath
        {
            get { return fSourcePath; }
            set { SetPropertyValue<string>("SourcePath", ref fSourcePath, value); }
        }

        string fFileExtension;
        [Size(10)]
        public string FileExtension
        {
            get { return fFileExtension; }
            set { SetPropertyValue<string>("FileExtension", ref fFileExtension, value); }
        }

        string fContentType;
        [Size(100)]
        public string ContentType
        {
            get { return fContentType; }
            set { SetPropertyValue<string>("ContentType", ref fContentType, value); }
        }



        byte[] fDocumentData;
        [Size(SizeAttribute.Unlimited)]
        [MemberDesignTimeVisibility(true)]
        public byte[] DocumentData
        {
            get { return fDocumentData; }
            set { SetPropertyValue<byte[]>("DocumentData", ref fDocumentData, value); }
        }

        DateTime fCreated;
        public DateTime Created
        {
            get { return fCreated; }
            set { SetPropertyValue<DateTime>("Created", ref fCreated, value); }
        }

        Nullable<int> fCreatedBy;
        public Nullable<int> CreatedBy
        {
            get { return fCreatedBy; }
            set { SetPropertyValue<Nullable<int>>("CreatedBy", ref fCreatedBy, value); }
        }

        Nullable<int> fDocumentId;
        public Nullable<int> DocumentId
        {
            get { return fDocumentId; }
            set { SetPropertyValue<Nullable<int>>("DocumentId", ref fDocumentId, value); }
        }

        Nullable<int> fPersonnelId;
        public Nullable<int> PersonnelId
        {
            get { return fPersonnelId; }
            set { SetPropertyValue<Nullable<int>>("PersonnelId", ref fPersonnelId, value); }
        }

        Nullable<int> fProviderId;
        public Nullable<int> ProviderId
        {
            get { return fProviderId; }
            set { SetPropertyValue<Nullable<int>>("ProviderId", ref fProviderId, value); }
        }

        int? fMemberId;
        public int? MemberId
        {
            get { return fMemberId; }
            set { SetPropertyValue<int?>("MemberId", ref fMemberId, value); }
        }

        int? fCostCenterId;
        public int? CostCenterId
        {
            get { return fCostCenterId; }
            set { SetPropertyValue<int?>("CostCenterId", ref fCostCenterId, value); }
        }

        int? fSubsidiaryAccountId;
        public int? SubsidiaryAccountId
        {
            get { return fSubsidiaryAccountId; }
            set { SetPropertyValue<int?>("SubsidiaryAccountId", ref fSubsidiaryAccountId, value); }
        }

        Nullable<int> fContactId;
        public Nullable<int> ContactId
        {
            get { return fContactId; }
            set { SetPropertyValue<Nullable<int>>("ContactId", ref fContactId, value); }
        }

        Nullable<int> fClientId;
        public Nullable<int> ClientId
        {
            get { return fClientId; }
            set { SetPropertyValue<Nullable<int>>("ClientId", ref fClientId, value); }
        }


        Nullable<int> fBranchId;
        public Nullable<int> BranchId
        {
            get { return fBranchId; }
            set { SetPropertyValue<Nullable<int>>("BranchId", ref fBranchId, value); }
        }


        Nullable<int> fHostBranchId;
        public Nullable<int> HostBranchId
        {
            get { return fHostBranchId; }
            set { SetPropertyValue<Nullable<int>>("HostBranchId", ref fHostBranchId, value); }
        }

        string fReferencedByDocumentIds;

        public string ReferencedByDocumentIds
        {
            get { return fReferencedByDocumentIds; }
            set { SetPropertyValue<string>("ReferencedByDocumentIds", ref fReferencedByDocumentIds, value); }
        }

        string fSourceDatabaseName;

        public string SourceDatabaseName
        {
            get { return fSourceDatabaseName; }
            set { SetPropertyValue<string>("SourceDatabaseName", ref fSourceDatabaseName, value); }
        }


        public DocumentMedia(Session session) : base(session) { }
        public DocumentMedia() : base(new Session()) { }
        public override void AfterConstruction()
        {
            base.AfterConstruction();

        }


    }





    public partial class TypeOfStockIssuance : XPCustomObject
    {
        string fIssuanceType;
        [Key]
        [Size(15)]
        public string IssuanceType
        {
            get { return fIssuanceType; }
            set { SetPropertyValue<string>("IssuanceType", ref fIssuanceType, value); }
        }
        string fDescription;
        [Size(50)]
        public string Description
        {
            get { return fDescription; }
            set { SetPropertyValue<string>("Description", ref fDescription, value); }
        }
        public TypeOfStockIssuance(Session session) : base(session) { }
        public TypeOfStockIssuance() : base(new Session()) { }
        public override void AfterConstruction() { base.AfterConstruction(); }
    }

    public partial class JournalDetailArchive : XPCustomObject
    {
        int fJournalDetailId;
        [Key]
        public int JournalDetailId
        {
            get { return fJournalDetailId; }
            set { SetPropertyValue<int>("JournalDetailId", ref fJournalDetailId, value); }
        }
        JournalHeaderArchive fJournalHeaderId;
        public JournalHeaderArchive JournalHeaderId
        {
            get { return fJournalHeaderId; }
            set { SetPropertyValue<JournalHeaderArchive>("JournalHeaderId", ref fJournalHeaderId, value); }
        }
        int fCompanyId;
        public int CompanyId
        {
            get { return fCompanyId; }
            set { SetPropertyValue<int>("CompanyId", ref fCompanyId, value); }
        }
        int fDepartmentId;
        public int DepartmentId
        {
            get { return fDepartmentId; }
            set { SetPropertyValue<int>("DepartmentId", ref fDepartmentId, value); }
        }
        int fDivisionId;
        public int DivisionId
        {
            get { return fDivisionId; }
            set { SetPropertyValue<int>("DivisionId", ref fDivisionId, value); }
        }
        int fSectionId;
        public int SectionId
        {
            get { return fSectionId; }
            set { SetPropertyValue<int>("SectionId", ref fSectionId, value); }
        }
        int fCustomerId;
        public int CustomerId
        {
            get { return fCustomerId; }
            set { SetPropertyValue<int>("CustomerId", ref fCustomerId, value); }
        }
        int fProviderId;
        public int ProviderId
        {
            get { return fProviderId; }
            set { SetPropertyValue<int>("ProviderId", ref fProviderId, value); }
        }
        int fContactId;
        public int ContactId
        {
            get { return fContactId; }
            set { SetPropertyValue<int>("ContactId", ref fContactId, value); }
        }
        ChartOfAccount fGLAccountId;
        public ChartOfAccount GLAccountId
        {
            get { return fGLAccountId; }
            set { SetPropertyValue<ChartOfAccount>("GLAccountId", ref fGLAccountId, value); }
        }
        int fSLAccountId;
        public int SLAccountId
        {
            get { return fSLAccountId; }
            set { SetPropertyValue<int>("SLAccountId", ref fSLAccountId, value); }
        }
        decimal fDebit;
        public decimal Debit
        {
            get { return fDebit; }
            set { SetPropertyValue<decimal>("Debit", ref fDebit, value); }
        }
        decimal fCredit;
        public decimal Credit
        {
            get { return fCredit; }
            set { SetPropertyValue<decimal>("Credit", ref fCredit, value); }
        }
        bool fIsCancelled;
        public bool IsCancelled
        {
            get { return fIsCancelled; }
            set { SetPropertyValue<bool>("IsCancelled", ref fIsCancelled, value); }
        }
        public JournalDetailArchive(Session session) : base(session) { }
        public JournalDetailArchive() : base(new Session()) { }
        public override void AfterConstruction() { base.AfterConstruction(); }
    }

    public partial class PurchaseReturn : XPCustomObject
    {
        int fPurchaseReturnId;
        [Key(true)]
        public int PurchaseReturnId
        {
            get { return fPurchaseReturnId; }
            set { SetPropertyValue<int>("PurchaseReturnId", ref fPurchaseReturnId, value); }
        }
        int fDocumentId;
        public int DocumentId
        {
            get { return fDocumentId; }
            set { SetPropertyValue<int>("DocumentId", ref fDocumentId, value); }
        }
        DateTime fTransactionDate;
        public DateTime TransactionDate
        {
            get { return fTransactionDate; }
            set { SetPropertyValue<DateTime>("TransactionDate", ref fTransactionDate, value); }
        }

        Nullable<int> fCustomerId;
        public Nullable<int> CustomerId
        {
            get { return fCustomerId; }
            set { SetPropertyValue<Nullable<int>>("CustomerId", ref fCustomerId, value); }
        }
        int? fContactId;
        public int? ContactId
        {
            get { return fContactId; }
            set { SetPropertyValue<int?>("ContactId", ref fContactId, value); }
        }
        int? fPersonnelId;
        public int? PersonnelId
        {
            get { return fPersonnelId; }
            set { SetPropertyValue<int?>("PersonnelId", ref fPersonnelId, value); }
        }

        int? fClientId;
        public int? ClientId
        {
            get { return fClientId; }
            set { SetPropertyValue<int?>("ClientId", ref fClientId, value); }
        }

        int? fProviderId;
        public int? ProviderId
        {
            get { return fProviderId; }
            set { SetPropertyValue<int?>("ProviderId", ref fProviderId, value); }
        }

        int? fMemberId;
        public int? MemberId
        {
            get { return fMemberId; }
            set { SetPropertyValue<int?>("MemberId", ref fMemberId, value); }
        }


        int? fBranchId;
        public int? BranchId
        {
            get { return fBranchId; }
            set { SetPropertyValue<int?>("BranchId", ref fBranchId, value); }
        }
        int? fSubsidiaryAccountId;
        public int? SubsidiaryAccountId
        {
            get { return fSubsidiaryAccountId; }
            set { SetPropertyValue<int?>("SubsidiaryAccountId", ref fSubsidiaryAccountId, value); }
        }      

        string fProviderInvoiceNo;
        [Size(10)]
        public string ProviderInvoiceNo
        {
            get { return fProviderInvoiceNo; }
            set { SetPropertyValue<string>("ProviderInvoiceNo", ref fProviderInvoiceNo, value); }
        }
        int fReturnedBy;
        public int ReturnedBy
        {
            get { return fReturnedBy; }
            set { SetPropertyValue<int>("ReturnedBy", ref fReturnedBy, value); }
        }
        int? fReturnType;
        [Size(2)]
        public int? ReturnType
        {
            get { return fReturnType; }
            set { SetPropertyValue<int?>("ReturnType", ref fReturnType, value); }
        }
        decimal fTotalCost;
        public decimal TotalCost
        {
            get { return fTotalCost; }
            set { SetPropertyValue<decimal>("TotalCost", ref fTotalCost, value); }
        }
        bool fIsCancelled;
        public bool IsCancelled
        {
            get { return fIsCancelled; }
            set { SetPropertyValue<bool>("IsCancelled", ref fIsCancelled, value); }
        }
        int fTransactionId;
        public int TransactionId
        {
            get { return fTransactionId; }
            set { SetPropertyValue<int>("TransactionId", ref fTransactionId, value); }
        }

        byte? fStatus;
        public byte? Status
        {
            get { return fStatus; }
            set { SetPropertyValue<byte?>("Status", ref fStatus, value); }
        }

        int? fCostCenterId;
        public int? CostCenterId
        {
            get { return fCostCenterId; }
            set { SetPropertyValue<int?>("CostCenterId", ref fCostCenterId, value); }
        }

        int? fHostBranchId;
        public int? HostBranchId
        {
            get { return fHostBranchId; }
            set { SetPropertyValue<int?>("HostBranchId", ref fHostBranchId, value); }
        }

        string _Remarks;
        public string Remarks
        {
            get
            {
                return _Remarks;
            }
            set
            {
                SetPropertyValue("Remarks", ref _Remarks, value);
            }
        }


        int? fDepartmentId;
        public int? DepartmentId
        {
            get { return fDepartmentId; }
            set { SetPropertyValue<int?>("DepartmentId", ref fDepartmentId, value); }
        }

        int? fDivisionId;
        public int? DivisionId
        {
            get { return fDivisionId; }
            set { SetPropertyValue<int?>("DivisionId", ref fDivisionId, value); }
        }
        int? fSectionId;
        public int? SectionId
        {
            get { return fSectionId; }
            set { SetPropertyValue<int?>("SectionId", ref fSectionId, value); }
        }
        public PurchaseReturn(Session session) : base(session) { }
        public PurchaseReturn() : base(new Session()) { }
        public override void AfterConstruction() { base.AfterConstruction(); }
    }

    public partial class ClientLedger : XPCustomObject
    {
        private int _AccountId;
        private int _LastClientLedgerId;
        private string _Remarks;
        int fClientLedgerId;
        [Key(true)]
        public int ClientLedgerId
        {
            get { return fClientLedgerId; }
            set { SetPropertyValue<int>("ClientLedgerId", ref fClientLedgerId, value); }
        }
        int fDocumentId;
        public int DocumentId
        {
            get { return fDocumentId; }
            set { SetPropertyValue<int>("DocumentId", ref fDocumentId, value); }
        }
        int fClientId;
        public int ClientId
        {
            get { return fClientId; }
            set { SetPropertyValue<int>("ClientId", ref fClientId, value); }
        }
        DateTime fTransactionDate;
        public DateTime TransactionDate
        {
            get { return fTransactionDate; }
            set { SetPropertyValue<DateTime>("TransactionDate", ref fTransactionDate, value); }
        }


        public int AccountId
        {
            get
            {
                return _AccountId;
            }
            set
            {
                SetPropertyValue("AccountId", ref _AccountId, value);
            }
        }

        decimal fPreviousBalance;
        public decimal PreviousBalance
        {
            get { return fPreviousBalance; }
            set { SetPropertyValue<decimal>("PreviousBalance", ref fPreviousBalance, value); }
        }
        decimal fDebit;
        public decimal Debit
        {
            get { return fDebit; }
            set { SetPropertyValue<decimal>("Debit", ref fDebit, value); }
        }
        decimal fCredit;
        public decimal Credit
        {
            get { return fCredit; }
            set { SetPropertyValue<decimal>("Credit", ref fCredit, value); }
        }
        decimal fCurrentBalance;
        public decimal CurrentBalance
        {
            get { return fCurrentBalance; }
            set { SetPropertyValue<decimal>("CurrentBalance", ref fCurrentBalance, value); }
        }
        string fDocReference;
        [Size(50)]
        public string DocReference
        {
            get { return fDocReference; }
            set { SetPropertyValue<string>("DocReference", ref fDocReference, value); }
        }
        int fPostedBy;
        public int PostedBy
        {
            get { return fPostedBy; }
            set { SetPropertyValue<int>("PostedBy", ref fPostedBy, value); }
        }
        DateTime fPosted;
        public DateTime Posted
        {
            get { return fPosted; }
            set { SetPropertyValue<DateTime>("Posted", ref fPosted, value); }
        }

        [Size(SizeAttribute.Unlimited)]
        public string Remarks
        {
            get
            {
                return _Remarks;
            }
            set
            {
                SetPropertyValue("Remarks", ref _Remarks, value);
            }
        }


        public int LastClientLedgerId
        {
            get
            {
                return _LastClientLedgerId;
            }
            set
            {
                SetPropertyValue("LastClientLedgerId", ref _LastClientLedgerId, value);
            }
        }

        int? fVoucherDetailId;
        public int? VoucherDetailId
        {
            get { return fVoucherDetailId; }
            set { SetPropertyValue<int?>("VoucherDetailId", ref fVoucherDetailId, value); }
        }

        bool fIsArchived;
        public bool IsArchived
        {
            get { return fIsArchived; }
            set { SetPropertyValue<bool>("IsArchived", ref fIsArchived, value); }
        }

        int? fHostBranchId;
        public int? HostBranchId
        {
            get { return fHostBranchId; }
            set { SetPropertyValue<int?>("HostBranchId", ref fHostBranchId, value); }
        }
        public ClientLedger(Session session) : base(session) { }
        public ClientLedger() : base(new Session()) { }
        public override void AfterConstruction() { base.AfterConstruction(); }
    }

    public partial class PersonnelAction : XPCustomObject
    {
        short fPersonnelActionId;
        [Key(true)]
        public short PersonnelActionId
        {
            get { return fPersonnelActionId; }
            set { SetPropertyValue<short>("PersonnelActionId", ref fPersonnelActionId, value); }
        }
        string fActionTaken;
        [Size(50)]
        public string ActionTaken
        {
            get { return fActionTaken; }
            set { SetPropertyValue<string>("ActionTaken", ref fActionTaken, value); }
        }
        public PersonnelAction(Session session) : base(session) { }
        public PersonnelAction() : base(new Session()) { }
        public override void AfterConstruction() { base.AfterConstruction(); }
    }
    public partial class PersonnelSubsidiaryAccount : XPCustomObject
    {
        int fPersonnelSubsidiaryAccountId;
        [Key(true)]
        public int PersonnelSubsidiaryAccountId
        {
            get { return fPersonnelSubsidiaryAccountId; }
            set { SetPropertyValue<int>("PersonnelSubsidiaryAccountId", ref fPersonnelSubsidiaryAccountId, value); }
        }

        int? fAccountId;
        public int? AccountId
        {
            get { return fAccountId; }
            set { SetPropertyValue<int?>("AccountId", ref fAccountId, value); }
        }
        int fPersonnelId;
        public int PersonnelId
        {
            get { return fPersonnelId; }
            set { SetPropertyValue<int>("PersonnelId", ref fPersonnelId, value); }
        }
        int fPersonnelLedgerId;
        public int PersonnelLedgerId
        {
            get { return fPersonnelLedgerId; }
            set { SetPropertyValue<int>("PersonnelLedgerId", ref fPersonnelLedgerId, value); }
        }


        public PersonnelSubsidiaryAccount(Session session) : base(session) { }
        public PersonnelSubsidiaryAccount() : base(new Session()) { }
        public override void AfterConstruction() { base.AfterConstruction(); }
    }

    public partial class CustomerSubsidiaryAccount : XPCustomObject
    {
        int fCustomerSubsidiaryAccountId;
        [Key(true)]
        public int CustomerSubsidiaryAccountId
        {
            get { return fCustomerSubsidiaryAccountId; }
            set { SetPropertyValue<int>("CustomerSubsidiaryAccountId", ref fCustomerSubsidiaryAccountId, value); }
        }

        int? fAccountId;
        public int? AccountId
        {
            get { return fAccountId; }
            set { SetPropertyValue<int?>("AccountId", ref fAccountId, value); }
        }
        int fCustomerId;
        public int CustomerId
        {
            get { return fCustomerId; }
            set { SetPropertyValue<int>("CustomerId", ref fCustomerId, value); }
        }
        int fCustomerLedgerId;
        public int CustomerLedgerId
        {
            get { return fCustomerLedgerId; }
            set { SetPropertyValue<int>("CustomerLedgerId", ref fCustomerLedgerId, value); }
        }


        public CustomerSubsidiaryAccount(Session session) : base(session) { }
        public CustomerSubsidiaryAccount() : base(new Session()) { }
        public override void AfterConstruction() { base.AfterConstruction(); }
    }


    public partial class ClientSubsidiaryAccount : XPCustomObject
    {
        int fClientSubsidiaryAccountId;
        [Key(true)]
        public int ClientSubsidiaryAccountId
        {
            get { return fClientSubsidiaryAccountId; }
            set { SetPropertyValue<int>("ClientSubsidiaryAccountId", ref fClientSubsidiaryAccountId, value); }
        }

        int? fAccountId;
        public int? AccountId
        {
            get { return fAccountId; }
            set { SetPropertyValue<int?>("AccountId", ref fAccountId, value); }
        }
        int fClientId;
        public int ClientId
        {
            get { return fClientId; }
            set { SetPropertyValue<int>("ClientId", ref fClientId, value); }
        }
        int fClientLedgerId;
        public int ClientLedgerId
        {
            get { return fClientLedgerId; }
            set { SetPropertyValue<int>("ClientLedgerId", ref fClientLedgerId, value); }
        }


        public ClientSubsidiaryAccount(Session session) : base(session) { }
        public ClientSubsidiaryAccount() : base(new Session()) { }
        public override void AfterConstruction() { base.AfterConstruction(); }
    }



    public partial class ContactSubsidiaryAccount : XPCustomObject
    {
        int fContactSubsidiaryAccountId;
        [Key(true)]
        public int ContactSubsidiaryAccountId
        {
            get { return fContactSubsidiaryAccountId; }
            set { SetPropertyValue<int>("ContactSubsidiaryAccountId", ref fContactSubsidiaryAccountId, value); }
        }

        int? fAccountId;
        public int? AccountId
        {
            get { return fAccountId; }
            set { SetPropertyValue<int?>("AccountId", ref fAccountId, value); }
        }
        int fContactId;
        public int ContactId
        {
            get { return fContactId; }
            set { SetPropertyValue<int>("ContactId", ref fContactId, value); }
        }
        int fContactLedgerId;
        public int ContactLedgerId
        {
            get { return fContactLedgerId; }
            set { SetPropertyValue<int>("ContactLedgerId", ref fContactLedgerId, value); }
        }


        public ContactSubsidiaryAccount(Session session) : base(session) { }
        public ContactSubsidiaryAccount() : base(new Session()) { }
        public override void AfterConstruction() { base.AfterConstruction(); }
    }

    public partial class ProviderSubsidiaryAccount : XPCustomObject
    {
        int fProviderSubsidiaryAccountId;
        [Key(true)]
        public int ProviderSubsidiaryAccountId
        {
            get { return fProviderSubsidiaryAccountId; }
            set { SetPropertyValue<int>("ProviderSubsidiaryAccountId", ref fProviderSubsidiaryAccountId, value); }
        }

        int? fAccountId;
        public int? AccountId
        {
            get { return fAccountId; }
            set { SetPropertyValue<int?>("AccountId", ref fAccountId, value); }
        }

        int fProviderId;
        public int ProviderId
        {
            get { return fProviderId; }
            set { SetPropertyValue<int>("ProviderId", ref fProviderId, value); }
        }
        int fProviderLedgerId;
        public int ProviderLedgerId
        {
            get { return fProviderLedgerId; }
            set { SetPropertyValue<int>("ProviderLedgerId", ref fProviderLedgerId, value); }
        }


        public ProviderSubsidiaryAccount(Session session) : base(session) { }
        public ProviderSubsidiaryAccount() : base(new Session()) { }
        public override void AfterConstruction() { base.AfterConstruction(); }
    }


    //public partial class JobPosition : XPCustomObject
    // {
    //     string fPositionTitle;
    //     [Size(255)]
    //     public string PositionTitle
    //     {
    //         get { return fPositionTitle; }
    //         set { SetPropertyValue<string>("PositionTitle", ref fPositionTitle, value); }
    //     }

    //     //short fJobPositionId;
    //     //[Key(true)]
    //     //public short JobPositionId
    //     //{
    //     //    get { return fJobPositionId; }
    //     //    set { SetPropertyValue<short>("JobPositionId", ref fJobPositionId, value); }
    //     //}

    //     int fJobPositionCode;
    //     [Key(true)]
    //     public int JobPositionCode
    //     {
    //         get { return fJobPositionCode; }
    //         set { SetPropertyValue<int>("JobPositionCode", ref fJobPositionCode, value); }
    //     }
    //     string fJobPositionDescription;
    //     [Size(50)]
    //     public string JobPositionDescription
    //     {
    //         get { return fJobPositionDescription; }
    //         set { SetPropertyValue<string>("JobPositionDescription", ref fJobPositionDescription, value); }
    //     }
    //     string fGenericPosition;
    //     [Size(50)]
    //     public string GenericPosition
    //     {
    //         get { return fGenericPosition; }
    //         set { SetPropertyValue<string>("GenericPosition", ref fGenericPosition, value); }
    //     }
    //     decimal fDailyRate;
    //     public decimal DailyRate
    //     {
    //         get { return fDailyRate; }
    //         set { SetPropertyValue<decimal>("DailyRate", ref fDailyRate, value); }
    //     }
    //     decimal fMonthlyRate;
    //     public decimal MonthlyRate
    //     {
    //         get { return fMonthlyRate; }
    //         set { SetPropertyValue<decimal>("MonthlyRate", ref fMonthlyRate, value); }
    //     }
    //     decimal fExtraHazardPayRate;
    //     public decimal ExtraHazardPayRate
    //     {
    //         get { return fExtraHazardPayRate; }
    //         set { SetPropertyValue<decimal>("ExtraHazardPayRate", ref fExtraHazardPayRate, value); }
    //     }

    //     public JobPosition(Session session) : base(session) { }
    //     public JobPosition() : base(new Session()) { }
    //     public override void AfterConstruction() { base.AfterConstruction(); }
    // }



    public partial class DepartmentSubsidiaryAccount : XPCustomObject
    {
        int fDepartmentSubsidiaryAccountId;
        [Key(true)]
        public int DepartmentSubsidiaryAccountId
        {
            get { return fDepartmentSubsidiaryAccountId; }
            set { SetPropertyValue<int>("DepartmentSubsidiaryAccountId", ref fDepartmentSubsidiaryAccountId, value); }
        }

        int? fAccountId;
        public int? AccountId
        {
            get { return fAccountId; }
            set { SetPropertyValue<int?>("AccountId", ref fAccountId, value); }
        }
        int fDepartmentId;
        public int DepartmentId
        {
            get { return fDepartmentId; }
            set { SetPropertyValue<int>("DepartmentId", ref fDepartmentId, value); }
        }
        int fDepartmentLedgerId;
        public int DepartmentLedgerId
        {
            get { return fDepartmentLedgerId; }
            set { SetPropertyValue<int>("DepartmentLedgerId", ref fDepartmentLedgerId, value); }
        }


        public DepartmentSubsidiaryAccount(Session session) : base(session) { }
        public DepartmentSubsidiaryAccount() : base(new Session()) { }
        public override void AfterConstruction() { base.AfterConstruction(); }
    }


    public partial class DivisionSubsidiaryAccount : XPCustomObject
    {
        int fDivisionSubsidiaryAccountId;
        [Key(true)]
        public int DivisionSubsidiaryAccountId
        {
            get { return fDivisionSubsidiaryAccountId; }
            set { SetPropertyValue<int>("DivisionSubsidiaryAccountId", ref fDivisionSubsidiaryAccountId, value); }
        }

        int? fAccountId;
        public int? AccountId
        {
            get { return fAccountId; }
            set { SetPropertyValue<int?>("AccountId", ref fAccountId, value); }
        }
        int fDivisionId;
        public int DivisionId
        {
            get { return fDivisionId; }
            set { SetPropertyValue<int>("DivisionId", ref fDivisionId, value); }
        }
        int fDivisionLedgerId;
        public int DivisionLedgerId
        {
            get { return fDivisionLedgerId; }
            set { SetPropertyValue<int>("DivisionLedgerId", ref fDivisionLedgerId, value); }
        }


        public DivisionSubsidiaryAccount(Session session) : base(session) { }
        public DivisionSubsidiaryAccount() : base(new Session()) { }
        public override void AfterConstruction() { base.AfterConstruction(); }
    }


    public partial class SectionSubsidiaryAccount : XPCustomObject
    {
        int fSectionSubsidiaryAccountId;
        [Key(true)]
        public int SectionSubsidiaryAccountId
        {
            get { return fSectionSubsidiaryAccountId; }
            set { SetPropertyValue<int>("SectionSubsidiaryAccountId", ref fSectionSubsidiaryAccountId, value); }
        }

        int? fAccountId;
        public int? AccountId
        {
            get { return fAccountId; }
            set { SetPropertyValue<int?>("AccountId", ref fAccountId, value); }
        }
        int fSectionId;
        public int SectionId
        {
            get { return fSectionId; }
            set { SetPropertyValue<int>("SectionId", ref fSectionId, value); }
        }
        int fSectionLedgerId;
        public int SectionLedgerId
        {
            get { return fSectionLedgerId; }
            set { SetPropertyValue<int>("SectionLedgerId", ref fSectionLedgerId, value); }
        }


        public SectionSubsidiaryAccount(Session session) : base(session) { }
        public SectionSubsidiaryAccount() : base(new Session()) { }
        public override void AfterConstruction() { base.AfterConstruction(); }
    }



    public partial class SalesOrderDetail : XPCustomObject
    {
        int fSalesOrderDetailId;
        [Key(true)]
        public int SalesOrderDetailId
        {
            get { return fSalesOrderDetailId; }
            set { SetPropertyValue<int>("SalesOrderDetailId", ref fSalesOrderDetailId, value); }
        }
        SalesOrder fSalesOrderId;
        public SalesOrder SalesOrderId
        {
            get { return fSalesOrderId; }
            set { SetPropertyValue<SalesOrder>("SalesOrderId", ref fSalesOrderId, value); }
        }
        byte fItemNo;
        public byte ItemNo
        {
            get { return fItemNo; }
            set { SetPropertyValue<byte>("ItemNo", ref fItemNo, value); }
        }
        StockInventory fInventoryId;
        public StockInventory InventoryId
        {
            get { return fInventoryId; }
            set { SetPropertyValue<StockInventory>("InventoryId", ref fInventoryId, value); }
        }
        Stock fStockId;
        public Stock StockId
        {
            get { return fStockId; }
            set { SetPropertyValue<Stock>("StockId", ref fStockId, value); }
        }
        Package fPackageId;
        public Package PackageId
        {
            get { return fPackageId; }
            set { SetPropertyValue<Package>("PackageId", ref fPackageId, value); }
        }

        string fUnitOfMeasure;
        [Size(10)]
        public string UnitOfMeasure
        {
            get { return fUnitOfMeasure; }
            set { SetPropertyValue<string>("UnitOfMeasure", ref fUnitOfMeasure, value); }
        }

        string fStockCode;
        [Size(25)]
        public string StockCode
        {
            get { return fStockCode; }
            set { SetPropertyValue<string>("StockCode", ref fStockCode, value); }
        }

        string fStockDescription;
        [Size(127)]
        public string StockDescription
        {
            get { return fStockDescription; }
            set { SetPropertyValue<string>("StockDescription", ref fStockDescription, value); }
        }

        Nullable<int> fNumberOfBuys;
        public Nullable<int> NumberOfBuys
        {
            get { return fNumberOfBuys; }
            set { SetPropertyValue<Nullable<int>>("NumberOfBuys", ref fNumberOfBuys, value); }
        }

        decimal fQuantity;
        public decimal Quantity
        {
            get { return fQuantity; }
            set { SetPropertyValue<decimal>("Quantity", ref fQuantity, value); }
        }

        string fSerialNumbers;
        [Size(SizeAttribute.Unlimited)]
        public string SerialNumbers
        {
            get { return fSerialNumbers; }
            set { SetPropertyValue<string>("SerialNumbers", ref fSerialNumbers, value); }
        }

        decimal? fRetailPrice;
        public decimal? RetailPrice
        {
            get { return fRetailPrice; }
            set { SetPropertyValue<decimal?>("RetailPrice", ref fRetailPrice, value); }
        }

        decimal? fUnitPriceDiscount;
        public decimal? UnitPriceDiscount
        {
            get { return fUnitPriceDiscount; }
            set { SetPropertyValue<decimal?>("UnitPriceDiscount", ref fUnitPriceDiscount, value); }
        }


        decimal fUnitPrice;
        public decimal UnitPrice
        {
            get { return fUnitPrice; }
            set { SetPropertyValue<decimal>("UnitPrice", ref fUnitPrice, value); }
        }

        decimal fUnitPriceTaxExcluded;
        [ColumnDefaultValue(0)]
        public decimal UnitPriceTaxExcluded
        {
            get { return fUnitPriceTaxExcluded; }
            set { SetPropertyValue<decimal>("UnitPriceTaxExcluded", ref fUnitPriceTaxExcluded, value); }
        }

        decimal fTotalAmount;
        public decimal TotalAmount
        {
            get { return fTotalAmount; }
            set { SetPropertyValue<decimal>("TotalAmount", ref fTotalAmount, value); }
        }
        decimal fSalesTax;
        public decimal SalesTax
        {
            get { return fSalesTax; }
            set { SetPropertyValue<decimal>("SalesTax", ref fSalesTax, value); }
        }

        decimal? fTotalPriceTaxIncluded;
        public decimal? TotalPriceTaxIncluded
        {
            get { return fTotalPriceTaxIncluded; }
            set { SetPropertyValue<decimal?>("TotalPriceTaxIncluded", ref fTotalPriceTaxIncluded, value); }
        }
        decimal? fTotalPriceTaxExcluded;
        public decimal? TotalPriceTaxExcluded
        {
            get { return fTotalPriceTaxExcluded; }
            set { SetPropertyValue<decimal?>("TotalPriceTaxExcluded", ref fTotalPriceTaxExcluded, value); }
        }


        decimal fDiscount;
        public decimal Discount
        {
            get { return fDiscount; }
            set { SetPropertyValue<decimal>("Discount", ref fDiscount, value); }
        }
        bool fItemIsCancelled;
        public bool ItemIsCancelled
        {
            get { return fItemIsCancelled; }
            set { SetPropertyValue<bool>("ItemIsCancelled", ref fItemIsCancelled, value); }
        }
        decimal fUnitCost;
        public decimal UnitCost
        {
            get { return fUnitCost; }
            set { SetPropertyValue<decimal>("UnitCost", ref fUnitCost, value); }
        }
        decimal fTotalCost;
        public decimal TotalCost
        {
            get { return fTotalCost; }
            set { SetPropertyValue<decimal>("TotalCost", ref fTotalCost, value); }
        }
        decimal fMargin;
        public decimal Margin
        {
            get { return fMargin; }
            set { SetPropertyValue<decimal>("Margin", ref fMargin, value); }
        }

        DateTime fTransactionDate;
        public DateTime TransactionDate
        {
            get { return fTransactionDate; }
            set { SetPropertyValue<DateTime>("TransactionDate", ref fTransactionDate, value); }
        }

        int fTime;
        public int Time
        {
            get { return fTime; }
            set { SetPropertyValue<int>("Time", ref fTime, value); }
        }
        string fIP_Address;
        [Size(19)]
        public string IP_Address
        {
            get { return fIP_Address; }
            set { SetPropertyValue<string>("IP_Address", ref fIP_Address, value); }
        }

        string fMachineName;
        [Size(19)]
        public string MachineName
        {
            get { return fMachineName; }
            set { SetPropertyValue<string>("MachineName", ref fMachineName, value); }
        }

        int fReceiptNumber;
        [Size(19)]
        public int ReceiptNumber
        {
            get { return fReceiptNumber; }
            set { SetPropertyValue<int>("ReceiptNumber", ref fReceiptNumber, value); }
        }

        bool fIsProcessedForDerivatives;
        public bool IsProcessedForDerivatives
        {
            get { return fIsProcessedForDerivatives; }
            set { SetPropertyValue<bool>("IsProcessedForDerivatives", ref fIsProcessedForDerivatives, value); }
        }

        bool fIsTakeOut;
        public bool IsTakeOut
        {
            get { return fIsTakeOut; }
            set { SetPropertyValue<bool>("IsTakeOut", ref fIsTakeOut, value); }
        }
        bool fIsServed;
        public bool IsServed
        {
            get { return fIsServed; }
            set { SetPropertyValue<bool>("IsServed", ref fIsServed, value); }
        }
        bool fIsInventoryUpdated;
        public bool IsInventoryUpdated
        {
            get { return fIsInventoryUpdated; }
            set { SetPropertyValue<bool>("IsInventoryUpdated", ref fIsInventoryUpdated, value); }
        }


        decimal? fTotalPriceExcluded;
        public decimal? TotalPriceExcluded
        {
            get { return fTotalPriceExcluded; }
            set { SetPropertyValue<decimal?>("TotalPriceExcluded", ref fTotalPriceExcluded, value); }
        }

        decimal fVAT_OutputAmount;
        public decimal VAT_OutputAmount
        {
            get { return fVAT_OutputAmount; }
            set { SetPropertyValue<decimal>("VAT_OutputAmount", ref fVAT_OutputAmount, value); }
        }

        decimal fQuantityOrdered;
        public decimal QuantityOrdered
        {
            get { return fQuantityOrdered; }
            set { SetPropertyValue<decimal>("QuantityOrdered", ref fQuantityOrdered, value); }
        }
        decimal fQuantityServed;
        public decimal QuantityServed
        {
            get { return fQuantityServed; }
            set { SetPropertyValue<decimal>("QuantityServed", ref fQuantityServed, value); }
        }

        bool fIsTaxIncluded;
        public bool IsTaxIncluded
        {
            get { return fIsTaxIncluded; }
            set { SetPropertyValue<bool>("IsTaxIncluded", ref fIsTaxIncluded, value); }
        }

        bool fUnitCostIsTaxIncluded;
        public bool UnitCostIsTaxIncluded
        {
            get { return fUnitCostIsTaxIncluded; }
            set { SetPropertyValue<bool>("UnitCostIsTaxIncluded", ref fUnitCostIsTaxIncluded, value); }
        }
        bool fUnitPriceIsTaxIncluded;
        public bool UnitPriceIsTaxIncluded
        {
            get { return fUnitPriceIsTaxIncluded; }
            set { SetPropertyValue<bool>("UnitPriceIsTaxIncluded", ref fUnitPriceIsTaxIncluded, value); }
        }


        decimal fUnitCostTax;
        public decimal UnitCostTax
        {
            get { return fUnitCostTax; }
            set { SetPropertyValue<decimal>("UnitCostTax", ref fUnitCostTax, value); }
        }

        decimal fUnitPriceTax;
        public decimal UnitPriceTax
        {
            get { return fUnitPriceTax; }
            set { SetPropertyValue<decimal>("UnitPriceTax", ref fUnitPriceTax, value); }
        }

        bool fIsZeroRate;
        public bool IsZeroRate
        {
            get { return fIsZeroRate; }
            set { SetPropertyValue<bool>("IsZeroRate", ref fIsZeroRate, value); }
        }

        int? fStatusId;
        public int? StatusId
        {
            get { return fStatusId; }
            set { SetPropertyValue<int?>("StatusId", ref fStatusId, value); }
        }

        int? fCostCenterId;
        public int? CostCenterId
        {
            get { return fCostCenterId; }
            set { SetPropertyValue<int?>("CostCenterId", ref fCostCenterId, value); }
        }



        public SalesOrderDetail(Session session) : base(session) { }
        public SalesOrderDetail() : base(new Session()) { }
        public override void AfterConstruction() { base.AfterConstruction(); }
    }

    public partial class CompanyAccountingSetup : XPCustomObject
    {
        private int? _VATAccountId;
        private int? _SalesRefundAccountId;
        private bool _IsPurchasesDirectExpense;
        private int? _OwnersEquityAccountId;

        public struct KeyFieldStruct
        {
            [Persistent("CompanyId")]
            public int CompanyId { get; set; }
            [Persistent("BranchId")]
            public int BranchId { get; set; }
        }
        /// <summary>
        /// Key fields
        /// </summary>
        [Key, Persistent]
        public KeyFieldStruct KeyField;

        //Company fCompanyId;

        //public Company CompanyId
        //{
        //    get { return fCompanyId; }
        //    set { SetPropertyValue<Company>("CompanyId", ref fCompanyId, value); }
        //}
        //int? fBranchId;
        //public int? BranchId
        //{
        //    get { return fBranchId; }
        //    set { SetPropertyValue<int?>("BranchId", ref fBranchId, value); }
        //}

        int fCashOnHandId;
        public int CashOnHandId
        {
            get { return fCashOnHandId; }
            set { SetPropertyValue<int>("CashOnHandId", ref fCashOnHandId, value); }
        }
        int fCashOnBankId;
        public int CashOnBankId
        {
            get { return fCashOnBankId; }
            set { SetPropertyValue<int>("CashOnBankId", ref fCashOnBankId, value); }
        }
        int fPettyCashId;
        public int PettyCashId
        {
            get { return fPettyCashId; }
            set { SetPropertyValue<int>("PettyCashId", ref fPettyCashId, value); }
        }
        int? fMerchandiseInventoryId;
        public int? MerchandiseInventoryId
        {
            get { return fMerchandiseInventoryId; }
            set { SetPropertyValue<int?>("MerchandiseInventoryId", ref fMerchandiseInventoryId, value); }
        }
        int fAccountsPayableId;
        public int AccountsPayableId
        {
            get { return fAccountsPayableId; }
            set { SetPropertyValue<int>("AccountsPayableId", ref fAccountsPayableId, value); }
        }

        int fPostDatedChecksPayableId;
        public int PostDatedChecksPayableId
        {
            get { return fPostDatedChecksPayableId; }
            set { SetPropertyValue<int>("PostDatedChecksPayableId", ref fPostDatedChecksPayableId, value); }
        }

        int fAccountsPayableNonTradeId;
        public int AccountsPayableNonTradeId
        {
            get { return fAccountsPayableNonTradeId; }
            set { SetPropertyValue<int>("AccountsPayableNonTradeId", ref fAccountsPayableNonTradeId, value); }
        }

        int? fAccountsReceivableTradeId;
        public int? AccountsReceivableTradeId
        {
            get { return fAccountsReceivableTradeId; }
            set { SetPropertyValue<int?>("AccountsReceivableTradeId", ref fAccountsReceivableTradeId, value); }
        }

        int? fBranchAccountsReceivableId;
        public int? BranchAccountsReceivableId
        {
            get { return fBranchAccountsReceivableId; }
            set { SetPropertyValue<int?>("BranchAccountsReceivableId", ref fBranchAccountsReceivableId, value); }
        }

        int? fFreightIncomeId;
        public int? FreightIncomeId
        {
            get { return fFreightIncomeId; }
            set { SetPropertyValue<int?>("FreightIncomeId", ref fFreightIncomeId, value); }
        }
        int? fFreightReceivableId;
        public int? FreightReceivableId
        {
            get { return fFreightReceivableId; }
            set { SetPropertyValue<int?>("FreightReceivableId", ref fFreightReceivableId, value); }
        }
        int fAccountsReceivableNonTradeId;
        public int AccountsReceivableNonTradeId
        {
            get { return fAccountsReceivableNonTradeId; }
            set { SetPropertyValue<int>("AccountsReceivableNonTradeId", ref fAccountsReceivableNonTradeId, value); }
        }
        int? fCashPurchasesId;
        public int? CashPurchasesId
        {
            get { return fCashPurchasesId; }
            set { SetPropertyValue<int?>("CashPurchasesId", ref fCashPurchasesId, value); }
        }

        int fPurchasesTradeId;
        public int PurchasesTradeId
        {
            get { return fPurchasesTradeId; }
            set { SetPropertyValue<int>("PurchasesTradeId", ref fPurchasesTradeId, value); }
        }
        int fPurchasesNonTraded;
        public int PurchasesNonTraded
        {
            get { return fPurchasesNonTraded; }
            set { SetPropertyValue<int>("PurchasesNonTraded", ref fPurchasesNonTraded, value); }
        }
        int fPurchaseReturnsAndAllowanceId;
        public int PurchaseReturnsAndAllowanceId
        {
            get { return fPurchaseReturnsAndAllowanceId; }
            set { SetPropertyValue<int>("PurchaseReturnsAndAllowanceId", ref fPurchaseReturnsAndAllowanceId, value); }
        }
        int fPurchaseDiscountsId;
        public int PurchaseDiscountsId
        {
            get { return fPurchaseDiscountsId; }
            set { SetPropertyValue<int>("PurchaseDiscountsId", ref fPurchaseDiscountsId, value); }
        }
        int? fSalesOfStockId;
        public int? SalesOfStockId
        {
            get { return fSalesOfStockId; }
            set { SetPropertyValue<int?>("SalesOfStockId", ref fSalesOfStockId, value); }
        }
        int fSalesOfNonStockId;
        public int SalesOfNonStockId
        {
            get { return fSalesOfNonStockId; }
            set { SetPropertyValue<int>("SalesOfNonStockId", ref fSalesOfNonStockId, value); }
        }
        int fSalesReturnAndAllowanceId;
        public int SalesReturnAndAllowanceId
        {
            get { return fSalesReturnAndAllowanceId; }
            set { SetPropertyValue<int>("SalesReturnAndAllowanceId", ref fSalesReturnAndAllowanceId, value); }
        }
        int fSalesDiscountsId;
        public int SalesDiscountsId
        {
            get { return fSalesDiscountsId; }
            set { SetPropertyValue<int>("SalesDiscountsId", ref fSalesDiscountsId, value); }
        }
        int fSalesPayableTaxId;
        public int SalesPayableTaxId
        {
            get { return fSalesPayableTaxId; }
            set { SetPropertyValue<int>("SalesPayableTaxId", ref fSalesPayableTaxId, value); }
        }
        int? fCostOfGoodsSoldId;
        public int? CostOfGoodsSoldId
        {
            get { return fCostOfGoodsSoldId; }
            set { SetPropertyValue<int?>("CostOfGoodsSoldId", ref fCostOfGoodsSoldId, value); }
        }
        int fTransportationInId;
        public int TransportationInId
        {
            get { return fTransportationInId; }
            set { SetPropertyValue<int>("TransportationInId", ref fTransportationInId, value); }
        }


        public int? OwnersEquityAccountId
        {
            get
            {
                return _OwnersEquityAccountId;
            }
            set
            {
                SetPropertyValue("OwnersEquityAccountId", ref _OwnersEquityAccountId, value);
            }
        }


        public bool IsCreditPurchasesToCV
        {
            get
            {
                return _IsPurchasesDirectExpense;
            }
            set
            {
                SetPropertyValue("IsPurchasesDirectExpense", ref _IsPurchasesDirectExpense, value);
            }
        }


        public int? SalesRefundAccountId
        {
            get
            {
                return _SalesRefundAccountId;
            }
            set
            {
                SetPropertyValue("SalesRefundAccountId", ref _SalesRefundAccountId, value);
            }
        }


        public int? VATAccountId
        {
            get
            {
                return _VATAccountId;
            }
            set
            {
                SetPropertyValue("VATAccountId", ref _VATAccountId, value);
            }
        }

        int? fVAT_OutputId;
        public int? VAT_OutputId
        {
            get { return fVAT_OutputId; }
            set { SetPropertyValue<int?>("VAT_OutputId", ref fVAT_OutputId, value); }
        }
        int? fVAT_InputId;
        [Persistent(@"VAT_InputId")]
        public int? VAT_InputId
        {
            get { return fVAT_InputId; }
            set { SetPropertyValue<int?>("VAT_InputId", ref fVAT_InputId, value); }
        }

        int fNetSurplusId;
        public int NetSurplusId
        {
            get { return fNetSurplusId; }
            set { SetPropertyValue<int>("NetSurplusId", ref fNetSurplusId, value); }
        }

        int? fCustomerId;
        public int? DefaultCustomerId
        {
            get { return fCustomerId; }
            set { SetPropertyValue<int?>("CustomerId", ref fCustomerId, value); }
        }
        int? fAdvancesToSupplierId;
        public int? AdvancesToSupplierId
        {
            get { return fAdvancesToSupplierId; }
            set { SetPropertyValue<int?>("AdvacesToSupplierId", ref fAdvancesToSupplierId, value); }
        }
        int fUndepositedFundsId;
        public int UndepositedFundsId
        {
            get { return fUndepositedFundsId; }
            set { SetPropertyValue<int>("UndepositedFundsId", ref fUndepositedFundsId, value); }
        }

        int fCashShortageOverageId;
        public int CashShortageOverageId
        {
            get { return fCashShortageOverageId; }
            set { SetPropertyValue<int>("CashShortageOverageId", ref fCashShortageOverageId, value); }
        }
        int fCashAdvanceToPersonnelId;
        public int CashAdvanceToPersonnelId
        {
            get { return fCashAdvanceToPersonnelId; }
            set { SetPropertyValue<int>("CashAdvanceToPersonnelId", ref fCashAdvanceToPersonnelId, value); }
        }
        int fPenaltyId;
        public int PenaltyId
        {
            get { return fPenaltyId; }
            set { SetPropertyValue<int>("PenaltyId", ref fPenaltyId, value); }
        }

        int fCashRegisterBalanceId;
        public int CashRegisterBalanceId
        {
            get { return fCashRegisterBalanceId; }
            set { SetPropertyValue<int>("CashRegisterBalanceId", ref fCashRegisterBalanceId, value); }
        }
        int? fFreightHandlingChargesId;
        public int? FreightHandlingChargesId
        {
            get { return fFreightHandlingChargesId; }
            set { SetPropertyValue<int?>("FreightHandlingChargesId", ref fFreightHandlingChargesId, value); }
        }

        int? fFreightHandlingPayableId;
        public int? FreightHandlingPayableId
        {
            get { return fFreightHandlingPayableId; }
            set { SetPropertyValue<int?>("FreightHandlingPayableId", ref fFreightHandlingPayableId, value); }
        }

        int? fSalesOnCostId;
        public int? SalesOnCostId
        {
            get { return fSalesOnCostId; }
            set { SetPropertyValue<int?>("SalesOnCostId", ref fSalesOnCostId, value); }
        }
        decimal fWithHoldingTaxRate;
        public decimal WithHoldingTaxRate
        {
            get { return fWithHoldingTaxRate; }
            set { SetPropertyValue<decimal>("WithHoldingTaxRate", ref fWithHoldingTaxRate, value); }
        }
        public CompanyAccountingSetup(Session session) : base(session) { }
        public CompanyAccountingSetup() : base(new Session()) { }
        public override void AfterConstruction() { base.AfterConstruction(); }
    }

    public partial class BeginningBalance : XPCustomObject
    {

        int? hostBranchId;
        int? branchId;
        int? memberId;
        private Nullable<int> _AccountsPayableNonTradeId;
        private Nullable<int> _AccountsReceivableNonTradeId;
        private Nullable<int> _AccountsPayableId;
        private Nullable<int> _AccountsReceivableId;
        private DateTime _DateLastUpdated;
        private Nullable<int> _PersonnelId;
        int fAccountBalanceId;
        [Key(true)]
        public int AccountBalanceId
        {
            get { return fAccountBalanceId; }
            set { SetPropertyValue<int>("AccountBalanceId", ref fAccountBalanceId, value); }
        }
        int fAccountId;
        public int AccountId
        {
            get { return fAccountId; }
            set { SetPropertyValue<int>("AccountId", ref fAccountId, value); }
        }


        public Nullable<int> PersonnelId
        {
            get
            {
                return _PersonnelId;
            }
            set
            {
                SetPropertyValue<Nullable<int>>("PersonnelId", ref _PersonnelId, value);
            }
        }

        Nullable<int> fContactId;
        public Nullable<int> ContactId
        {
            get { return fContactId; }
            set { SetPropertyValue<Nullable<int>>("ContactId", ref fContactId, value); }
        }
        Nullable<int> fCustomerId;
        public Nullable<int> CustomerId
        {
            get { return fCustomerId; }
            set { SetPropertyValue<Nullable<int>>("CustomerId", ref fCustomerId, value); }
        }
        Nullable<int> fProviderId;
        public Nullable<int> ProviderId
        {
            get { return fProviderId; }
            set { SetPropertyValue<Nullable<int>>("ProviderId", ref fProviderId, value); }
        }

        Nullable<int> fSubsidiaryAccountId;
        public Nullable<int> SubsidiaryAccountId
        {
            get { return fSubsidiaryAccountId; }
            set { SetPropertyValue<Nullable<int>>("SubsidiaryAccountId", ref fSubsidiaryAccountId, value); }
        }
        public int? MemberId
        {
            get => memberId;
            set => SetPropertyValue(nameof(MemberId), ref memberId, value);
        }

        public int? BranchId
        {
            get => branchId;
            set => SetPropertyValue(nameof(BranchId), ref branchId, value);
        }



        int? fClientId;
        public int? ClientId
        {
            get { return fClientId; }
            set { SetPropertyValue<int?>("ClientId", ref fClientId, value); }
        }


        public Nullable<int> AccountsPayableNonTradeId
        {
            get
            {
                return _AccountsPayableNonTradeId;
            }
            set
            {
                SetPropertyValue("AccountsPayableNonTradeId", ref _AccountsPayableNonTradeId, value);
            }
        }

        public Nullable<int> AccountsReceivableNonTradeId
        {
            get
            {
                return _AccountsReceivableNonTradeId;
            }
            set
            {
                SetPropertyValue("AccountsReceivableNonTradeId", ref _AccountsReceivableNonTradeId, value);
            }
        }

        public Nullable<int> AccountsPayableId
        {
            get
            {
                return _AccountsPayableId;
            }
            set
            {
                SetPropertyValue("AccountsPayableId", ref _AccountsPayableId, value);
            }
        }

        public Nullable<int> AccountsReceivableId
        {
            get
            {
                return _AccountsReceivableId;
            }
            set
            {
                SetPropertyValue("AccountsReceivableId", ref _AccountsReceivableId, value);
            }
        }


        int? fAccountsPayableConfigId;
        public int? AccountsPayableConfigId
        {
            get { return fAccountsPayableConfigId; }
            set { SetPropertyValue<int?>("AccountsPayableConfigId", ref fAccountsPayableConfigId, value); }
        }
        int? fAccountsReceivableConfigId;
        public int? AccountsReceivableConfigId
        {
            get { return fAccountsReceivableConfigId; }
            set { SetPropertyValue<int?>("AccountsReceivableConfigId", ref fAccountsReceivableConfigId, value); }
        }

        public int? HostBranchId
        {
            get => hostBranchId;
            set => SetPropertyValue(nameof(HostBranchId), ref hostBranchId, value);
        }

        DateTime fTransactionDate;
        public DateTime TransactionDate
        {
            get { return fTransactionDate; }
            set { SetPropertyValue<DateTime>("TransactionDate", ref fTransactionDate, value); }
        }
        decimal fDebitBalance;
        public decimal DebitBalance
        {
            get { return fDebitBalance; }
            set { SetPropertyValue<decimal>("DebitBalance", ref fDebitBalance, value); }
        }
        decimal fCreditBalance;
        public decimal CreditBalance
        {
            get { return fCreditBalance; }
            set { SetPropertyValue<decimal>("CreditBalance", ref fCreditBalance, value); }
        }
        string fRemarks;
        [Size(50)]
        public string Remarks
        {
            get { return fRemarks; }
            set { SetPropertyValue<string>("Remarks", ref fRemarks, value); }
        }
        string fReference;
        [Size(15)]
        public string Reference
        {
            get { return fReference; }
            set { SetPropertyValue<string>("Reference", ref fReference, value); }
        }
        Nullable<int> fCompanyId;
        public Nullable<int> CompanyId
        {
            get { return fCompanyId; }
            set { SetPropertyValue<Nullable<int>>("CompanyId", ref fCompanyId, value); }
        }
        Nullable<int> fDivisionId;
        public Nullable<int> DivisionId
        {
            get { return fDivisionId; }
            set { SetPropertyValue<Nullable<int>>("DivisionId", ref fDivisionId, value); }
        }
        Nullable<int> fDepartmentId;
        public Nullable<int> DepartmentId
        {
            get { return fDepartmentId; }
            set { SetPropertyValue<Nullable<int>>("DepartmentId", ref fDepartmentId, value); }
        }
        Nullable<int> fSectionId;
        public Nullable<int> SectionId
        {
            get { return fSectionId; }
            set { SetPropertyValue<Nullable<int>>("SectionId", ref fSectionId, value); }
        }
        DateTime fEncoded;
        public DateTime Encoded
        {
            get { return fEncoded; }
            set { SetPropertyValue<DateTime>("Encoded", ref fEncoded, value); }
        }
        int fEncodedBy;
        public int EncodedBy
        {
            get { return fEncodedBy; }
            set { SetPropertyValue<int>("EncodedBy", ref fEncodedBy, value); }
        }


        public DateTime DateLastUpdated
        {
            get
            {
                return _DateLastUpdated;
            }
            set
            {
                SetPropertyValue("DateLastUpdated", ref _DateLastUpdated, value);
            }
        }

        public BeginningBalance(Session session) : base(session) { }
        public BeginningBalance() : base(new Session()) { }
        public override void AfterConstruction() { base.AfterConstruction(); }
    }

    public partial class StockIssuanceDetail : XPCustomObject
    {
        int fStockIssuanceDetailId;
        [Key(true)]
        public int StockIssuanceDetailId
        {
            get { return fStockIssuanceDetailId; }
            set { SetPropertyValue<int>("StockIssuanceDetailId", ref fStockIssuanceDetailId, value); }
        }
        int fStockIssuanceId;
        public int StockIssuanceId
        {
            get { return fStockIssuanceId; }
            set { SetPropertyValue<int>("StockIssuanceId", ref fStockIssuanceId, value); }
        }
        int fInventoryId;
        public int InventoryId
        {
            get { return fInventoryId; }
            set { SetPropertyValue<int>("InventoryId", ref fInventoryId, value); }
        }
        int fStockId;
        public int StockId
        {
            get { return fStockId; }
            set { SetPropertyValue<int>("StockId", ref fStockId, value); }
        }


        int? fStockMovementId;
        public int? StockMovementId
        {
            get { return fStockMovementId; }
            set { SetPropertyValue<int?>("StockMovementId", ref fStockMovementId, value); }
        }


        decimal fQuantity;
        public decimal Quantity
        {
            get { return fQuantity; }
            set { SetPropertyValue<decimal>("Quantity", ref fQuantity, value); }
        }
        string fBaseUnitOfMeasure;
        [Size(10)]
        public string BaseUnitOfMeasure
        {
            get { return fBaseUnitOfMeasure; }
            set { SetPropertyValue<string>("BaseUnitOfMeasure", ref fBaseUnitOfMeasure, value); }
        }
        Nullable<int> fPackageId;
        public Nullable<int> PackageId
        {
            get { return fPackageId; }
            set { SetPropertyValue<Nullable<int>>("PackageId", ref fPackageId, value); }
        }
        decimal fUnitCost;
        public decimal UnitCost
        {
            get { return fUnitCost; }
            set { SetPropertyValue<decimal>("UnitCost", ref fUnitCost, value); }
        }
        decimal fCostPerPack;
        public decimal CostPerPack
        {
            get { return fCostPerPack; }
            set { SetPropertyValue<decimal>("CostPerPack", ref fCostPerPack, value); }
        }
        decimal fTotalCost;
        public decimal TotalCost
        {
            get { return fTotalCost; }
            set { SetPropertyValue<decimal>("TotalCost", ref fTotalCost, value); }
        }
        decimal fUnitPrice;
        public decimal UnitPrice
        {
            get { return fUnitPrice; }
            set { SetPropertyValue<decimal>("UnitPrice", ref fUnitPrice, value); }
        }
        decimal fTotalPrice;
        public decimal TotalPrice
        {
            get { return fTotalPrice; }
            set { SetPropertyValue<decimal>("TotalPrice", ref fTotalPrice, value); }
        }

        bool fIsCancelled;
        public bool IsCancelled
        {
            get { return fIsCancelled; }
            set { SetPropertyValue<bool>("IsCancelled", ref fIsCancelled, value); }
        }

        string fSerialNumbers;
        [Size(SizeAttribute.Unlimited)]
        public string SerialNumbers
        {
            get { return fSerialNumbers; }
            set { SetPropertyValue<string>("SerialNumbers", ref fSerialNumbers, value); }
        }

        DateTime fExpiryDate;
        public DateTime ExpiryDate
        {
            get { return fExpiryDate; }
            set { SetPropertyValue<DateTime>("ExpiryDate", ref fExpiryDate, value); }
        }

        int? fCostCenterId;
        public int? CostCenterId
        {
            get { return fCostCenterId; }
            set { SetPropertyValue<int?>("CostCenterId", ref fCostCenterId, value); }
        }

        public StockIssuanceDetail(Session session) : base(session) { }
        public StockIssuanceDetail() : base(new Session()) { }
        public override void AfterConstruction() { base.AfterConstruction(); }
    }

    public partial class StockAdjustmentDetail : XPCustomObject
    {
        int fStockAdjustmentDetailId;
        [Key(true)]
        public int StockAdjustmentDetailId
        {
            get { return fStockAdjustmentDetailId; }
            set { SetPropertyValue<int>("StockAdjustmentDetailId", ref fStockAdjustmentDetailId, value); }
        }
        int fStockAdjustmentId;
        public int StockAdjustmentId
        {
            get { return fStockAdjustmentId; }
            set { SetPropertyValue<int>("StockAdjustmentId", ref fStockAdjustmentId, value); }
        }
        int fInventoryId;
        public int InventoryId
        {
            get { return fInventoryId; }
            set { SetPropertyValue<int>("InventoryId", ref fInventoryId, value); }
        }
        int fStockId;
        public int StockId
        {
            get { return fStockId; }
            set { SetPropertyValue<int>("StockId", ref fStockId, value); }
        }


        int? fStockMovementId;
        public int? StockMovementId
        {
            get { return fStockMovementId; }
            set { SetPropertyValue<int?>("StockMovementId", ref fStockMovementId, value); }
        }

        string fSerialNumbers;
        [Size(SizeAttribute.Unlimited)]
        public string SerialNumbers
        {
            get { return fSerialNumbers; }
            set { SetPropertyValue<string>("SerialNumbers", ref fSerialNumbers, value); }
        }


        decimal fOnHand;
        public decimal OnHand
        {
            get { return fOnHand; }
            set { SetPropertyValue<decimal>("OnHand", ref fOnHand, value); }
        }

        decimal fActual;
        public decimal Actual
        {
            get { return fActual; }
            set { SetPropertyValue<decimal>("Actual", ref fActual, value); }
        }

        decimal fQuantity;
        public decimal Quantity
        {
            get { return fQuantity; }
            set { SetPropertyValue<decimal>("Quantity", ref fQuantity, value); }
        }
        string fBaseUnitOfMeasure;
        [Size(10)]
        public string BaseUnitOfMeasure
        {
            get { return fBaseUnitOfMeasure; }
            set { SetPropertyValue<string>("BaseUnitOfMeasure", ref fBaseUnitOfMeasure, value); }
        }
        Nullable<int> fPackageId;
        public Nullable<int> PackageId
        {
            get { return fPackageId; }
            set { SetPropertyValue<Nullable<int>>("PackageId", ref fPackageId, value); }
        }
        decimal fUnitCost;
        public decimal UnitCost
        {
            get { return fUnitCost; }
            set { SetPropertyValue<decimal>("UnitCost", ref fUnitCost, value); }
        }
        decimal fCostPerPack;
        public decimal CostPerPack
        {
            get { return fCostPerPack; }
            set { SetPropertyValue<decimal>("CostPerPack", ref fCostPerPack, value); }
        }
        decimal fTotalCost;
        public decimal TotalCost
        {
            get { return fTotalCost; }
            set { SetPropertyValue<decimal>("TotalCost", ref fTotalCost, value); }
        }

        bool fIsItemCancelled;
        public bool IsItemCancelled
        {
            get { return fIsItemCancelled; }
            set { SetPropertyValue<bool>("IsItemCancelled", ref fIsItemCancelled, value); }
        }
        public StockAdjustmentDetail(Session session) : base(session) { }
        public StockAdjustmentDetail() : base(new Session()) { }
        public override void AfterConstruction() { base.AfterConstruction(); }
    }


    public partial class Bank : XPCustomObject
    {
        int fBankId;
        [Key(true)]
        public int BankId
        {
            get { return fBankId; }
            set { SetPropertyValue<int>("BankId", ref fBankId, value); }
        }
        Nullable<int> fProviderId;
        public Nullable<int> ProviderId
        {
            get { return fProviderId; }
            set { SetPropertyValue<Nullable<int>>("ProviderId", ref fProviderId, value); }
        }
        string fBankCode;
        [Size(10)]
        public string BankCode
        {
            get { return fBankCode; }
            set { SetPropertyValue<string>("BankCode", ref fBankCode, value); }
        }
        string fBankName;
        [Size(50)]
        public string BankName
        {
            get { return fBankName; }
            set { SetPropertyValue<string>("BankName", ref fBankName, value); }
        }
        string fBankBranch;
        [Size(50)]
        public string BankBranch
        {
            get { return fBankBranch; }
            set { SetPropertyValue<string>("BankBranch", ref fBankBranch, value); }
        }
        string fAccountNumber;
        [Size(20)]
        public string AccountNumber
        {
            get { return fAccountNumber; }
            set { SetPropertyValue<string>("AccountNumber", ref fAccountNumber, value); }
        }
        string fAccountName;
        [Size(50)]
        public string AccountName
        {
            get { return fAccountName; }
            set { SetPropertyValue<string>("AccountName", ref fAccountName, value); }
        }
        string fCurrencyCode;
        [Size(3)]
        public string CurrencyCode
        {
            get { return fCurrencyCode; }
            set { SetPropertyValue<string>("CurrencyCode", ref fCurrencyCode, value); }
        }
        string fAccountType;
        [Size(15)]
        public string AccountType
        {
            get { return fAccountType; }
            set { SetPropertyValue<string>("AccountType", ref fAccountType, value); }
        }
        int fAccountId;
        public int AccountId
        {
            get { return fAccountId; }
            set { SetPropertyValue<int>("AccountId", ref fAccountId, value); }
        }
        string fLastCheckNumber;
        [Size(15)]
        public string LastCheckNumber
        {
            get { return fLastCheckNumber; }
            set { SetPropertyValue<string>("LastCheckNumber", ref fLastCheckNumber, value); }
        }

        private bool _IsActive;
        public bool IsActive
        {
            get
            {
                return _IsActive;
            }
            set
            {
                SetPropertyValue("IsActive", ref _IsActive, value);
            }
        }

        int? fAccountBalanceId;
        public int? AccountBalanceId
        {
            get { return fAccountBalanceId; }
            set { SetPropertyValue<int?>("AccountBalanceId", ref fAccountBalanceId, value); }
        }

        string fAllowedPersonnelIds;
        [Size(255)]
        public string AllowedPersonnelIds
        {
            get { return fAllowedPersonnelIds; }
            set { SetPropertyValue<string>("AllowedPersonnelIds", ref fAllowedPersonnelIds, value); }
        }

        decimal fMinimumBalance;
        public decimal MinimumBalance
        {
            get { return fMinimumBalance; }
            set { SetPropertyValue<decimal>("MinimumBalance", ref fMinimumBalance, value); }
        }

        public Bank(Session session) : base(session) { }
        public Bank() : base(new Session()) { }
        public override void AfterConstruction() { base.AfterConstruction(); }
    }

    public partial class ChartOfAccount : XPCustomObject
    {
        private string _ReportCode;
        private bool _IsVisible;
        int fAccountId;
        [Key(true)]
        public int AccountId
        {
            get { return fAccountId; }
            set { SetPropertyValue<int>("AccountId", ref fAccountId, value); }
        }
        string fAccountCode;
        [Size(15)]
        public string AccountCode
        {
            get { return fAccountCode; }
            set { SetPropertyValue<string>("AccountCode", ref fAccountCode, value); }
        }
        string fAccountName;
        [Size(128)]
        public string AccountName
        {
            get { return fAccountName; }
            set { SetPropertyValue<string>("AccountName", ref fAccountName, value); }
        }
        string fAccountClassName;
        [Size(50)]
        public string AccountClassName
        {
            get { return fAccountClassName; }
            set { SetPropertyValue<string>("AccountClassName", ref fAccountClassName, value); }
        }
        string fAccountFamilyName;
        [Size(25)]
        public string AccountFamilyName
        {
            get { return fAccountFamilyName; }
            set { SetPropertyValue<string>("AccountFamilyName", ref fAccountFamilyName, value); }
        }
        Nullable<int> fParentAccountId;
        public Nullable<int> ParentAccountId
        {
            get { return fParentAccountId; }
            set { SetPropertyValue<Nullable<int>>("ParentAccountId", ref fParentAccountId, value); }
        }
        string fReportPart;
        [Size(25)]
        public string ReportPart
        {
            get { return fReportPart; }
            set { SetPropertyValue<string>("ReportPart", ref fReportPart, value); }
        }
        bool fHasSubsidiary;
        public bool HasSubsidiary
        {
            get { return fHasSubsidiary; }
            set { SetPropertyValue<bool>("HasSubsidiary", ref fHasSubsidiary, value); }
        }




        bool fIsActive;
        public bool IsActive
        {
            get { return fIsActive; }
            set { SetPropertyValue<bool>("IsActive", ref fIsActive, value); }
        }
        short fSortOrder;
        public short SortOrder
        {
            get { return fSortOrder; }
            set { SetPropertyValue<short>("SortOrder", ref fSortOrder, value); }
        }
        bool fIsGLAccount;
        public bool IsGLAccount
        {
            get { return fIsGLAccount; }
            set { SetPropertyValue<bool>("IsGLAccount", ref fIsGLAccount, value); }
        }
        bool fIsSLAccount;
        public bool IsSLAccount
        {
            get { return fIsSLAccount; }
            set { SetPropertyValue<bool>("IsSLAccount", ref fIsSLAccount, value); }
        }
        bool fIsSLProviders;
        public bool IsSLProviders
        {
            get { return fIsSLProviders; }
            set { SetPropertyValue<bool>("IsSLProviders", ref fIsSLProviders, value); }
        }
        string fProviderSubsidiaryList;
        [Size(255)]
        public string AllowedProviderIdSubsidiaryList
        {
            get { return fProviderSubsidiaryList; }
            set { SetPropertyValue<string>("ProviderSubsidiaryList", ref fProviderSubsidiaryList, value); }
        }

        bool fIsSLCustomers;
        public bool IsSLCustomers
        {
            get { return fIsSLCustomers; }
            set { SetPropertyValue<bool>("IsSLCustomers", ref fIsSLCustomers, value); }
        }

        string fCustomerSubsidiaryList;
        [Size(255)]
        public string AllowedCustomerIdSubsidiaryList
        {
            get { return fCustomerSubsidiaryList; }
            set { SetPropertyValue<string>("CustomerSubsidiaryList", ref fCustomerSubsidiaryList, value); }
        }

        bool fIsSLContacts;
        public bool IsSLContacts
        {
            get { return fIsSLContacts; }
            set { SetPropertyValue<bool>("IsSLContacts", ref fIsSLContacts, value); }
        }

        string fContactSubsidiaryList;
        [Size(255)]
        public string AllowedContactIdSubsidiaryList
        {
            get { return fContactSubsidiaryList; }
            set { SetPropertyValue<string>("ContactSubsidiaryList", ref fContactSubsidiaryList, value); }
        }


        bool fIsSLPersonnel;
        public bool IsSLPersonnel
        {
            get { return fIsSLPersonnel; }
            set { SetPropertyValue<bool>("IsSLPersonnel", ref fIsSLPersonnel, value); }
        }

        string fPersonnelSubsidiaryList;
        [Size(255)]
        public string AllowedPersonnelIdSubsidiaryList
        {
            get { return fPersonnelSubsidiaryList; }
            set { SetPropertyValue<string>("PersonnelSubsidiaryList", ref fPersonnelSubsidiaryList, value); }
        }

        bool fIsSLMembers;
        public bool IsSLMembers
        {
            get { return fIsSLMembers; }
            set { SetPropertyValue<bool>("IsSLMembers", ref fIsSLMembers, value); }
        }

        string fMemberSubsidiaryList;
        [Size(255)]
        public string AllowedMemberIdSubsidiaryList
        {
            get { return fMemberSubsidiaryList; }
            set { SetPropertyValue<string>("MemberSubsidiaryList", ref fMemberSubsidiaryList, value); }
        }

        bool fIsSLBranch;
        public bool IsSLBranch
        {
            get { return fIsSLBranch; }
            set { SetPropertyValue<bool>("IsSLBranch", ref fIsSLBranch, value); }
        }

        bool fIsSLClient;
        public bool IsSLClient
        {
            get { return fIsSLClient; }
            set { SetPropertyValue<bool>("IsSLClient", ref fIsSLClient, value); }
        }

        bool fIsSLDepartment;
        public bool IsSLDepartment
        {
            get { return fIsSLDepartment; }
            set { SetPropertyValue<bool>("IsSLDepartment", ref fIsSLDepartment, value); }
        }

        bool fIsSLDivision;
        public bool IsSLDivision
        {
            get { return fIsSLDivision; }
            set { SetPropertyValue<bool>("IsSLDivision", ref fIsSLDivision, value); }
        }

        bool fIsSLSection;
        public bool IsSLSection
        {
            get { return fIsSLSection; }
            set { SetPropertyValue<bool>("IsSLSection", ref fIsSLSection, value); }
        }

        string fClientSubsidiaryList;
        [Size(255)]
        public string AllowedClientIdSubsidiaryList
        {
            get { return fClientSubsidiaryList; }
            set { SetPropertyValue<string>("ClientSubsidiaryList", ref fClientSubsidiaryList, value); }
        }


        string fDepartmentSubsidiaryList;
        [Size(255)]
        public string AllowedDepartmentIdSubsidiaryList
        {
            get { return fDepartmentSubsidiaryList; }
            set { SetPropertyValue<string>("DepartmentSubsidiaryList", ref fDepartmentSubsidiaryList, value); }
        }

        string fDivisionSubsidiaryList;
        [Size(255)]
        public string AllowedDivisionIdSubsidiaryList
        {
            get { return fDivisionSubsidiaryList; }
            set { SetPropertyValue<string>("DivisionSubsidiaryList", ref fDivisionSubsidiaryList, value); }
        }

        string fSectionSubsidiaryList;
        [Size(255)]
        public string AllowedSectionIdSubsidiaryList
        {
            get { return fSectionSubsidiaryList; }
            set { SetPropertyValue<string>("SectionSubsidiaryList", ref fSectionSubsidiaryList, value); }
        }

        string fBranchSubsidiaryList;
        [Size(255)]
        public string AllowedBranchIdSubsidiaryList
        {
            get { return fBranchSubsidiaryList; }
            set { SetPropertyValue<string>("BranchSubsidiaryList", ref fBranchSubsidiaryList, value); }
        }


        bool fIsSLSubsidiary;
        public bool IsSLSubsidiary
        {
            get { return fIsSLSubsidiary; }
            set { SetPropertyValue<bool>("IsSLSubsidiary", ref fIsSLSubsidiary, value); }
        }

        string fSubsidiaryAccountSubsidiaryList;
        [Size(255)]
        public string AllowedSubsidiaryAccountIdSubsidiaryList
        {
            get { return fSubsidiaryAccountSubsidiaryList; }
            set { SetPropertyValue<string>("SubsidiaryAccountSubsidiaryList", ref fSubsidiaryAccountSubsidiaryList, value); }
        }

        bool fIsCashAccount;
        public bool IsCashAccount
        {
            get { return fIsCashAccount; }
            set { SetPropertyValue<bool>("IsCashAccount", ref fIsCashAccount, value); }
        }

        bool fIsCashReceiptItem;
        public bool IsCashReceiptItem
        {
            get { return fIsCashReceiptItem; }
            set { SetPropertyValue<bool>("IsCashReceiptItem", ref fIsCashReceiptItem, value); }
        }
        [Size(2)]
        public string ReportCode
        {
            get
            {
                return _ReportCode;
            }
            set
            {
                SetPropertyValue("ReportCode", ref _ReportCode, value);
            }
        }
        public bool IsVisible
        {
            get
            {
                return _IsVisible;
            }
            set
            {
                SetPropertyValue("IsVisible", ref _IsVisible, value);
            }
        }


        bool fHasRegister;
        public bool HasRegister
        {
            get { return fHasRegister; }
            set { SetPropertyValue<bool>("HasRegister", ref fHasRegister, value); }
        }



        string fHostBranchIds;
        public string HostBranchIds
        {
            get { return fHostBranchIds; }
            set { SetPropertyValue<string>("HostBranchIds", ref fHostBranchIds, value); }
        }
        public ChartOfAccount(Session session) : base(session) { }
        public ChartOfAccount() : base(new Session()) { }
        public override void AfterConstruction() { base.AfterConstruction(); }
    }


    public partial class Stock : XPCustomObject
    {
        int fStockId;
        [Key(true)]
        public int StockId
        {
            get { return fStockId; }
            set { SetPropertyValue<int>("StockId", ref fStockId, value); }
        }
        string fStockCode;
        [Size(25)]
        public string StockCode
        {
            get { return fStockCode; }
            set { SetPropertyValue<string>("StockCode", ref fStockCode, value); }
        }
        string fParentStockCode;
        [Size(25)]
        public string ParentStockCode
        {
            get { return fParentStockCode; }
            set { SetPropertyValue<string>("ParentStockCode", ref fParentStockCode, value); }
        }
        string fBarcode;
        [Size(15)]
        public string Barcode
        {
            get { return fBarcode; }
            set { SetPropertyValue<string>("Barcode", ref fBarcode, value); }
        }
        Nullable<Int32> fStockFamilyId;
        public Nullable<Int32> StockFamilyId
        {
            get { return fStockFamilyId; }
            set { SetPropertyValue<Nullable<Int32>>("StockFamilyId", ref fStockFamilyId, value); }
        }
        Nullable<Int32> fStockCategoryId;
        public Nullable<Int32> StockCategoryId
        {
            get { return fStockCategoryId; }
            set { SetPropertyValue<Nullable<Int32>>("StockCategoryId", ref fStockCategoryId, value); }
        }
        Nullable<Int32> fStockClassId;
        public Nullable<Int32> StockClassId
        {
            get { return fStockClassId; }
            set { SetPropertyValue<Nullable<Int32>>("StockClassId", ref fStockClassId, value); }
        }

        int? fStockGenericDescriptionId;
        public int? StockGenericDescriptionId
        {
            get { return fStockGenericDescriptionId; }
            set { SetPropertyValue<int?>("StockGenericDescriptionId", ref fStockGenericDescriptionId, value); }
        }

        Nullable<Int32> fStockGenericId;
        public Nullable<Int32> StockGenericId
        {
            get { return fStockGenericId; }
            set { SetPropertyValue<Nullable<Int32>>("StockGenericId", ref fStockGenericId, value); }
        }
        string fStockMakeType;
        [Size(10)]
        public string StockMakeType
        {
            get { return fStockMakeType; }
            set { SetPropertyValue<string>("StockMakeType", ref fStockMakeType, value); }
        }
        Nullable<Int32> fStockBrandId;
        public Nullable<Int32> StockBrandId
        {
            get { return fStockBrandId; }
            set { SetPropertyValue<Nullable<Int32>>("StockBrandId", ref fStockBrandId, value); }
        }
        string fStockModel;
        [Size(25)]
        public string StockModel
        {
            get { return fStockModel; }
            set { SetPropertyValue<string>("StockModel", ref fStockModel, value); }
        }
        string fPartNumber;
        [Size(25)]
        public string PartNumber
        {
            get { return fPartNumber; }
            set { SetPropertyValue<string>("PartNumber", ref fPartNumber, value); }
        }
        string fSpecs;
        [Size(50)]
        public string Specs
        {
            get { return fSpecs; }
            set { SetPropertyValue<string>("Specs", ref fSpecs, value); }
        }
        string fDescription;
        [Size(1000)]
        public string Description
        {
            get { return fDescription; }
            set { SetPropertyValue<string>("Description", ref fDescription, value); }
        }
        string fShortDescription;
        [Size(80)]
        public string ShortDescription
        {
            get { return fShortDescription; }
            set { SetPropertyValue<string>("ShortDescription", ref fShortDescription, value); }
        }
        string fDimension;
        [Size(10)]
        public string Dimension
        {
            get { return fDimension; }
            set { SetPropertyValue<string>("Dimension", ref fDimension, value); }
        }
        float fWeight;
        public float Weight
        {
            get { return fWeight; }
            set { SetPropertyValue<float>("Weight", ref fWeight, value); }
        }
        string fUnitOfMeasure;
        [Size(16)]
        public string UnitOfMeasure
        {
            get { return fUnitOfMeasure; }
            set { SetPropertyValue<string>("UnitOfMeasure", ref fUnitOfMeasure, value); }
        }
        Nullable<int> fPackageId;
        public Nullable<int> PackageId
        {
            get { return fPackageId; }
            set { SetPropertyValue<Nullable<int>>("PackageId", ref fPackageId, value); }
        }
        bool fIsExpiry;
        public bool IsExpiry
        {
            get { return fIsExpiry; }
            set { SetPropertyValue<bool>("IsExpiry", ref fIsExpiry, value); }
        }

        bool fIsDerivedStock;
        public bool IsDerivedStock
        {
            get { return fIsDerivedStock; }
            set { SetPropertyValue<bool>("IsDerivedStock", ref fIsDerivedStock, value); }
        }

        bool fIsForSale;
        public bool IsForSale
        {
            get { return fIsForSale; }
            set { SetPropertyValue<bool>("IsForSale", ref fIsForSale, value); }
        }

        Nullable<int> fPrimaryVendorId;
        public Nullable<int> PrimaryVendorId
        {
            get { return fPrimaryVendorId; }
            set { SetPropertyValue<Nullable<int>>("PrimaryVendorId", ref fPrimaryVendorId, value); }
        }
        Nullable<int> fVendorStockId;
        public Nullable<int> VendorStockId
        {
            get { return fVendorStockId; }
            set { SetPropertyValue<Nullable<int>>("VendorStockId", ref fVendorStockId, value); }
        }
        bool fIsReOrder;
        public bool IsReOrder
        {
            get { return fIsReOrder; }
            set { SetPropertyValue<bool>("IsReOrder", ref fIsReOrder, value); }
        }
        string fHomeCompany;
        [Size(25)]
        public string HomeCompany
        {
            get { return fHomeCompany; }
            set { SetPropertyValue<string>("HomeCompany", ref fHomeCompany, value); }
        }
        string fCostingMethod;
        [Size(15)]
        public string CostingMethod
        {
            get { return fCostingMethod; }
            set { SetPropertyValue<string>("CostingMethod", ref fCostingMethod, value); }
        }
        bool fIsActive;
        public bool IsActive
        {
            get { return fIsActive; }
            set { SetPropertyValue<bool>("IsActive", ref fIsActive, value); }
        }
        Nullable<int> fSalesAccountId;
        public Nullable<int> SalesAccountId
        {
            get { return fSalesAccountId; }
            set { SetPropertyValue<Nullable<int>>("SalesAccountId", ref fSalesAccountId, value); }
        }

        Nullable<int> fARSalesAccountId;
        public Nullable<int> ARSalesAccountId
        {
            get { return fARSalesAccountId; }
            set { SetPropertyValue<Nullable<int>>("ARSalesAccountId", ref fARSalesAccountId, value); }
        }


        Nullable<int> fInventoryAccountId;
        public Nullable<int> InventoryAccountId
        {
            get { return fInventoryAccountId; }
            set { SetPropertyValue<Nullable<int>>("InventoryAccountId", ref fInventoryAccountId, value); }
        }
        Nullable<int> fCostOfSalesAccountId;
        public Nullable<int> CostOfSalesAccountId
        {
            get { return fCostOfSalesAccountId; }
            set { SetPropertyValue<Nullable<int>>("CostOfSalesAccountId", ref fCostOfSalesAccountId, value); }
        }
        byte[] fPhoto;
        public byte[] Photo
        {
            get { return fPhoto; }
            set { SetPropertyValue<byte[]>("Photo", ref fPhoto, value); }
        }

        int? fSortOrder;
        public int? SortOrder
        {
            get { return fSortOrder; }
            set { SetPropertyValue<int?>("SortOrder", ref fSortOrder, value); }
        }

        bool fIsItemTracked;
        public bool IsItemTracked
        {
            get { return fIsItemTracked; }
            set { SetPropertyValue<bool>("IsItemTracked", ref fIsItemTracked, value); }
        }


        byte? fStatus;
        public byte? Status
        {
            get { return fStatus; }
            set { SetPropertyValue<byte?>("Status", ref fStatus, value); }
        }

        int? fCompanyId;
        public int? CompanyId
        {
            get { return fCompanyId; }
            set { SetPropertyValue<int?>("CompanyId", ref fCompanyId, value); }
        }

        int? fBranchId;
        public int? BranchId
        {
            get { return fBranchId; }
            set { SetPropertyValue<int?>("BranchId", ref fBranchId, value); }
        }


        public Stock(Session session) : base(session) { }
        public Stock() : base(new Session()) { }
        public override void AfterConstruction() { base.AfterConstruction(); }
    }


    public partial class VendorDiscount : XPCustomObject
    {
        int fVendorDiscountId;
        [Key(true)]
        public int VendorDiscountId
        {
            get { return fVendorDiscountId; }
            set { SetPropertyValue<int>("VendorDiscountId", ref fVendorDiscountId, value); }
        }

        decimal fPercentDiscount;
        public decimal PercentDiscount
        {
            get { return fPercentDiscount; }
            set { SetPropertyValue<decimal>("PercentDiscount", ref fPercentDiscount, value); }
        }

        int? fBranchId;
        public int? BranchId
        {
            get { return fBranchId; }
            set { SetPropertyValue<int?>("BranchId", ref fBranchId, value); }
        }

        int? fStockId;
        public int? StockId
        {
            get { return fStockId; }
            set { SetPropertyValue<int?>("StockId", ref fStockId, value); }
        }

        Nullable<Int32> fStockFamilyId;
        public Nullable<Int32> StockFamilyId
        {
            get { return fStockFamilyId; }
            set { SetPropertyValue<Nullable<Int32>>("StockFamilyId", ref fStockFamilyId, value); }
        }
        Nullable<Int32> fStockCategoryId;
        public Nullable<Int32> StockCategoryId
        {
            get { return fStockCategoryId; }
            set { SetPropertyValue<Nullable<Int32>>("StockCategoryId", ref fStockCategoryId, value); }
        }
        Nullable<Int32> fStockClassId;
        public Nullable<Int32> StockClassId
        {
            get { return fStockClassId; }
            set { SetPropertyValue<Nullable<Int32>>("StockClassId", ref fStockClassId, value); }
        }



        Nullable<Int32> fStockBrandId;
        public Nullable<Int32> StockBrandId
        {
            get { return fStockBrandId; }
            set { SetPropertyValue<Nullable<Int32>>("StockBrandId", ref fStockBrandId, value); }
        }
        string fPartNumber;
        [Size(25)]
        public string PartNumber
        {
            get { return fPartNumber; }
            set { SetPropertyValue<string>("PartNumber", ref fPartNumber, value); }
        }




        Nullable<int> fPrimaryVendorId;
        public Nullable<int> PrimaryVendorId
        {
            get { return fPrimaryVendorId; }
            set { SetPropertyValue<Nullable<int>>("PrimaryVendorId", ref fPrimaryVendorId, value); }
        }
        Nullable<int> fVendorStockId;
        public Nullable<int> VendorStockId
        {
            get { return fVendorStockId; }
            set { SetPropertyValue<Nullable<int>>("VendorStockId", ref fVendorStockId, value); }
        }

        bool fIsActive;
        public bool IsActive
        {
            get { return fIsActive; }
            set { SetPropertyValue<bool>("IsActive", ref fIsActive, value); }
        }



        public VendorDiscount(Session session) : base(session) { }
        public VendorDiscount() : base(new Session()) { }
        public override void AfterConstruction() { base.AfterConstruction(); }
    }

    ////public partial class EmployeePayrollSetup : XPCustomObject
    ////{
    ////    int fEmployeeId;
    ////    public int EmployeeId
    ////    {
    ////        get { return fEmployeeId; }
    ////        set { SetPropertyValue<int>("EmployeeId", ref fEmployeeId, value); }
    ////    }
    ////    int fEmployeePayrollId;
    ////    [Key]
    ////    public int EmployeePayrollId
    ////    {
    ////        get { return fEmployeePayrollId; }
    ////        set { SetPropertyValue<int>("EmployeePayrollId", ref fEmployeePayrollId, value); }
    ////    }
    ////    string fEmployeeName;
    ////    [Size(30)]
    ////    public string EmployeeName
    ////    {
    ////        get { return fEmployeeName; }
    ////        set { SetPropertyValue<string>("EmployeeName", ref fEmployeeName, value); }
    ////    }
    ////    decimal fMonthlyRate;
    ////    public decimal MonthlyRate
    ////    {
    ////        get { return fMonthlyRate; }
    ////        set { SetPropertyValue<decimal>("MonthlyRate", ref fMonthlyRate, value); }
    ////    }
    ////    decimal fDailyRate;
    ////    public decimal DailyRate
    ////    {
    ////        get { return fDailyRate; }
    ////        set { SetPropertyValue<decimal>("DailyRate", ref fDailyRate, value); }
    ////    }
    ////    string fPayType;
    ////    [Size(15)]
    ////    public string PayType
    ////    {
    ////        get { return fPayType; }
    ////        set { SetPropertyValue<string>("PayType", ref fPayType, value); }
    ////    }
    ////    bool fhasPayroll;
    ////    public bool hasPayroll
    ////    {
    ////        get { return fhasPayroll; }
    ////        set { SetPropertyValue<bool>("hasPayroll", ref fhasPayroll, value); }
    ////    }
    ////    string fBankAcctNumber;
    ////    [Size(15)]
    ////    public string BankAcctNumber
    ////    {
    ////        get { return fBankAcctNumber; }
    ////        set { SetPropertyValue<string>("BankAcctNumber", ref fBankAcctNumber, value); }
    ////    }
    ////    string fTaxExemptionCode;
    ////    [Size(15)]
    ////    public string TaxExemptionCode
    ////    {
    ////        get { return fTaxExemptionCode; }
    ////        set { SetPropertyValue<string>("TaxExemptionCode", ref fTaxExemptionCode, value); }
    ////    }
    ////    string fGroupCode;
    ////    [Size(2)]
    ////    public string GroupCode
    ////    {
    ////        get { return fGroupCode; }
    ////        set { SetPropertyValue<string>("GroupCode", ref fGroupCode, value); }
    ////    }
    ////    Bank fBankId;
    ////    public Bank BankId
    ////    {
    ////        get { return fBankId; }
    ////        set { SetPropertyValue<Bank>("BankId", ref fBankId, value); }
    ////    }
    ////    bool fIsActive;
    ////    public bool IsActive
    ////    {
    ////        get { return fIsActive; }
    ////        set { SetPropertyValue<bool>("IsActive", ref fIsActive, value); }
    ////    }
    ////    bool fhasPagIBIG2;
    ////    public bool hasPagIBIG2
    ////    {
    ////        get { return fhasPagIBIG2; }
    ////        set { SetPropertyValue<bool>("hasPagIBIG2", ref fhasPagIBIG2, value); }
    ////    }
    ////    bool fhasPagIBIG1;
    ////    public bool hasPagIBIG1
    ////    {
    ////        get { return fhasPagIBIG1; }
    ////        set { SetPropertyValue<bool>("hasPagIBIG1", ref fhasPagIBIG1, value); }
    ////    }
    ////    bool fGive13thMonth;
    ////    public bool Give13thMonth
    ////    {
    ////        get { return fGive13thMonth; }
    ////        set { SetPropertyValue<bool>("Give13thMonth", ref fGive13thMonth, value); }
    ////    }
    ////    bool fhasGSISSS;
    ////    public bool hasGSISSS
    ////    {
    ////        get { return fhasGSISSS; }
    ////        set { SetPropertyValue<bool>("hasGSISSS", ref fhasGSISSS, value); }
    ////    }
    ////    bool fhasPHIC;
    ////    public bool hasPHIC
    ////    {
    ////        get { return fhasPHIC; }
    ////        set { SetPropertyValue<bool>("hasPHIC", ref fhasPHIC, value); }
    ////    }
    ////    bool fhasBIR;
    ////    public bool hasBIR
    ////    {
    ////        get { return fhasBIR; }
    ////        set { SetPropertyValue<bool>("hasBIR", ref fhasBIR, value); }
    ////    }
    ////    decimal fNetPayLimit;
    ////    public decimal NetPayLimit
    ////    {
    ////        get { return fNetPayLimit; }
    ////        set { SetPropertyValue<decimal>("NetPayLimit", ref fNetPayLimit, value); }
    ////    }
    ////    public EmployeePayrollSetup(Session session) : base(session) { }
    ////    public EmployeePayrollSetup() : base(new Session()) { }
    ////    public override void AfterConstruction() { base.AfterConstruction(); }
    ////}

    public partial class PurchaseRequestDetail : XPCustomObject
    {
        int fPurchaseRequestDetailId;
        [Key(true)]
        public int PurchaseRequestDetailId
        {
            get { return fPurchaseRequestDetailId; }
            set { SetPropertyValue<int>("PurchaseRequestDetailId", ref fPurchaseRequestDetailId, value); }
        }
        int fPurchaseRequestId;
        public int PurchaseRequestId
        {
            get { return fPurchaseRequestId; }
            set { SetPropertyValue<int>("PurchaseRequestId", ref fPurchaseRequestId, value); }
        }
        int? fServiceId;
        public int? ServiceId
        {
            get { return fServiceId; }
            set { SetPropertyValue<int?>("ServiceId", ref fServiceId, value); }
        }
        int? fStockId;
        public int? StockId
        {
            get { return fStockId; }
            set { SetPropertyValue<int?>("StockId", ref fStockId, value); }
        }
        int? fStockGenericDescriptionId;
        public int? StockGenericDescriptionId
        {
            get { return fStockGenericDescriptionId; }
            set { SetPropertyValue<int?>("StockGenericDescriptionId", ref fStockGenericDescriptionId, value); }
        }

        string fStockDescription;
        [Size(1000)]
        public string StockDescription
        {
            get { return fStockDescription; }
            set { SetPropertyValue<string>("StockDescription", ref fStockDescription, value); }
        }
        decimal fQuantity;
        public decimal Quantity
        {
            get { return fQuantity; }
            set { SetPropertyValue<decimal>("Quantity", ref fQuantity, value); }
        }
        int fPackageId;
        public int PackageId
        {
            get { return fPackageId; }
            set { SetPropertyValue<int>("PackageId", ref fPackageId, value); }
        }
        string fUnitOfMeasure;
        [Size(10)]
        public string UnitOfMeasure
        {
            get { return fUnitOfMeasure; }
            set { SetPropertyValue<string>("UnitOfMeasure", ref fUnitOfMeasure, value); }
        }

        bool fIsTaxIncluded;
        public bool IsTaxIncluded
        {
            get { return fIsTaxIncluded; }
            set { SetPropertyValue<bool>("IsTaxIncluded", ref fIsTaxIncluded, value); }
        }

        bool fUnitCostIsTaxIncluded;
        public bool UnitCostIsTaxIncluded
        {
            get { return fUnitCostIsTaxIncluded; }
            set { SetPropertyValue<bool>("UnitCostIsTaxIncluded", ref fUnitCostIsTaxIncluded, value); }
        }
        bool fUnitPriceIsTaxIncluded;
        public bool UnitPriceIsTaxIncluded
        {
            get { return fUnitPriceIsTaxIncluded; }
            set { SetPropertyValue<bool>("UnitPriceIsTaxIncluded", ref fUnitPriceIsTaxIncluded, value); }
        }
        decimal? fUnitCost;
        public decimal? UnitCost
        {
            get { return fUnitCost; }
            set { SetPropertyValue<decimal?>("UnitCost", ref fUnitCost, value); }
        }
        decimal? fTotalCost;
        public decimal? TotalCost
        {
            get { return fTotalCost; }
            set { SetPropertyValue<decimal?>("TotalCost", ref fTotalCost, value); }
        }
        decimal? fUnitCostTax;
        public decimal? UnitCostTax
        {
            get { return fUnitCostTax; }
            set { SetPropertyValue<decimal?>("UnitCostTax", ref fUnitCostTax, value); }
        }
        bool fIsVAT;
        public bool IsVAT
        {
            get { return fIsVAT; }
            set { SetPropertyValue<bool>("IsVAT", ref fIsVAT, value); }
        }
        decimal? fUnitPrice;
        public decimal? UnitPrice
        {
            get { return fUnitPrice; }
            set { SetPropertyValue<decimal?>("UnitPrice", ref fUnitPrice, value); }
        }
        decimal? fTotalPrice;
        public decimal? TotalPrice
        {
            get { return fTotalPrice; }
            set { SetPropertyValue<decimal?>("TotalPrice", ref fTotalPrice, value); }
        }
        decimal? fMargin;
        public decimal? Margin
        {
            get { return fMargin; }
            set { SetPropertyValue<decimal?>("Margin", ref fMargin, value); }
        }
        int? fCustomerId;
        public int? CustomerId
        {
            get { return fCustomerId; }
            set { SetPropertyValue<int?>("CustomerId", ref fCustomerId, value); }
        }
        string fCustomerReferenceDoc;
        public string CustomerReferenceDoc
        {
            get { return fCustomerReferenceDoc; }
            set { SetPropertyValue<string>("CustomerReferenceDoc", ref fCustomerReferenceDoc, value); }
        }
        DateTime? fCustomerDocReceivedDate;
        public DateTime? CustomerDocReceiptDate
        {
            get { return fCustomerDocReceivedDate; }
            set { SetPropertyValue<DateTime?>("CustomerDocReceivedDate", ref fCustomerDocReceivedDate, value); }
        }
        int? fProviderId;
        public int? ProviderId
        {
            get { return fProviderId; }
            set { SetPropertyValue<int?>("ProviderId", ref fProviderId, value); }
        }
        int? fPurchasePaymentTerms;
        public int? PurchasePaymentTerms
        {
            get { return fPurchasePaymentTerms; }
            set { SetPropertyValue<int?>("PurchasePaymentTerms", ref fPurchasePaymentTerms, value); }
        }
        int? fDeliveryLeadTime;
        public int? DeliveryLeadTime
        {
            get { return fDeliveryLeadTime; }
            set { SetPropertyValue<int?>("DeliveryLeadTime", ref fDeliveryLeadTime, value); }
        }
        string fDeliveryPlace;
        public string DeliveryPlace
        {
            get { return fDeliveryPlace; }
            set { SetPropertyValue<string>("DeliveryPlace", ref fDeliveryPlace, value); }
        }
        decimal fQuantityServed;
        public decimal QuantityServed
        {
            get { return fQuantityServed; }
            set { SetPropertyValue<decimal>("QuantityServed", ref fQuantityServed, value); }
        }

        int? fLastPurchaseDetailForStockId;
        public int? LastPurchaseDetailForStockId
        {
            get { return fLastPurchaseDetailForStockId; }
            set { SetPropertyValue<int?>("LastPurchaseDetailForStockId", ref fLastPurchaseDetailForStockId, value); }
        }

        int? fLastPrepaymentVoucherId;
        public int? LastPrepaymentVoucherId
        {
            get { return fLastPrepaymentVoucherId; }
            set { SetPropertyValue<int?>("LastPrepaymentVoucherId", ref fLastPrepaymentVoucherId, value); }
        }

        string fRemarks;
        public string Remarks
        {
            get { return fRemarks; }
            set { SetPropertyValue<string>("Remarks", ref fRemarks, value); }
        }

        int? fCostCenterId;
        public int? CostCenterId
        {
            get { return fCostCenterId; }
            set { SetPropertyValue<int?>("CostCenterId", ref fCostCenterId, value); }
        }


        public PurchaseRequestDetail(Session session) : base(session) { }
        public PurchaseRequestDetail() : base(new Session()) { }
        public override void AfterConstruction() { base.AfterConstruction(); }
    }

    public partial class ContactLedger : XPCustomObject
    {
        private int _AccountId;
        private int _LastContactLedgerId;
        private string _DocReference;
        private string _Remarks;
        int fContactLedgerId;
        [Key(true)]
        public int ContactLedgerId
        {
            get { return fContactLedgerId; }
            set { SetPropertyValue<int>("ContactLedgerId", ref fContactLedgerId, value); }
        }
        int fDocumentId;
        public int DocumentId
        {
            get { return fDocumentId; }
            set { SetPropertyValue<int>("DocumentId", ref fDocumentId, value); }
        }
        Nullable<int> fContactId;
        public Nullable<int> ContactId
        {
            get { return fContactId; }
            set { SetPropertyValue<Nullable<int>>("ContactId", ref fContactId, value); }
        }

        public int AccountId
        {
            get
            {
                return _AccountId;
            }
            set
            {
                SetPropertyValue("AccountId", ref _AccountId, value);
            }
        }

        DateTime fTransactionDate;
        public DateTime TransactionDate
        {
            get { return fTransactionDate; }
            set { SetPropertyValue<DateTime>("TransactionDate", ref fTransactionDate, value); }
        }
        decimal fPreviousBalance;
        public decimal PreviousBalance
        {
            get { return fPreviousBalance; }
            set { SetPropertyValue<decimal>("PreviousBalance", ref fPreviousBalance, value); }
        }
        decimal fDebit;
        public decimal Debit
        {
            get { return fDebit; }
            set { SetPropertyValue<decimal>("Debit", ref fDebit, value); }
        }
        decimal fCredit;
        public decimal Credit
        {
            get { return fCredit; }
            set { SetPropertyValue<decimal>("Credit", ref fCredit, value); }
        }
        decimal fCurrentBalance;
        public decimal CurrentBalance
        {
            get { return fCurrentBalance; }
            set { SetPropertyValue<decimal>("CurrentBalance", ref fCurrentBalance, value); }
        }
        int fPostedBy;
        public int PostedBy
        {
            get { return fPostedBy; }
            set { SetPropertyValue<int>("PostedBy", ref fPostedBy, value); }
        }
        DateTime fPosted;
        public DateTime Posted
        {
            get { return fPosted; }
            set { SetPropertyValue<DateTime>("Posted", ref fPosted, value); }
        }

        [Size(50)]
        public string DocReference
        {
            get
            {
                return _DocReference;
            }
            set
            {
                SetPropertyValue("DocReference", ref _DocReference, value);
            }
        }

        [Size(SizeAttribute.Unlimited)]
        public string Remarks
        {
            get
            {
                return _Remarks;
            }
            set
            {
                SetPropertyValue("Remarks", ref _Remarks, value);
            }
        }


        public int LastContactLedgerId
        {
            get
            {
                return _LastContactLedgerId;
            }
            set
            {
                SetPropertyValue("LastContactLedgerId", ref _LastContactLedgerId, value);
            }
        }

        int? fVoucherDetailId;
        public int? VoucherDetailId
        {
            get { return fVoucherDetailId; }
            set { SetPropertyValue<int?>("VoucherDetailId", ref fVoucherDetailId, value); }
        }

        bool fIsArchived;
        public bool IsArchived
        {
            get { return fIsArchived; }
            set { SetPropertyValue<bool>("IsArchived", ref fIsArchived, value); }
        }

        int? fHostBranchId;
        public int? HostBranchId
        {
            get { return fHostBranchId; }
            set { SetPropertyValue<int?>("HostBranchId", ref fHostBranchId, value); }
        }
        public ContactLedger(Session session) : base(session) { }
        public ContactLedger() : base(new Session()) { }
        public override void AfterConstruction() { base.AfterConstruction(); }
    }

    public partial class PurchaseOrder : XPCustomObject
    {
        int? hostBranchId;
        int fPurchaseOrderId;
        [Key(true)]
        public int PurchaseOrderId
        {
            get { return fPurchaseOrderId; }
            set { SetPropertyValue<int>("PurchaseOrderId", ref fPurchaseOrderId, value); }
        }

        int fDocumentId;
        public int DocumentId
        {
            get { return fDocumentId; }
            set { SetPropertyValue<int>("DocumentId", ref fDocumentId, value); }
        }
        Nullable<int> fPurchaseRequestId;
        public Nullable<int> PurchaseRequestId
        {
            get { return fPurchaseRequestId; }
            set { SetPropertyValue<Nullable<int>>("PurchaseResquestId", ref fPurchaseRequestId, value); }
        }
        Nullable<int> fPriceQuotationId;
        public Nullable<int> PriceQuotationId
        {
            get { return fPriceQuotationId; }
            set { SetPropertyValue<Nullable<int>>("PriceQuotationId", ref fPriceQuotationId, value); }
        }
        int? fProviderId;
        public int? ProviderId
        {
            get { return fProviderId; }
            set { SetPropertyValue<int?>("ProviderId", ref fProviderId, value); }
        }
        string fProviderContactIds;
        [Size(15)]
        public string ProviderContactIds
        {

            get { return fProviderContactIds; }
            set { SetPropertyValue<string>("ProviderContactIdIds", ref fProviderContactIds, value); }
        }
        int? fFreightHandlerProviderId;
        public int? FreightHandlerProviderId
        {
            get { return fFreightHandlerProviderId; }
            set { SetPropertyValue<int?>("FreightHandlerProviderId", ref fFreightHandlerProviderId, value); }
        }
        DateTime fTransactionDate;
        public DateTime TransactionDate
        {
            get { return fTransactionDate; }
            set { SetPropertyValue<DateTime>("TransactionDate", ref fTransactionDate, value); }
        }
        DateTime fDateAwarded;
        public DateTime DateAwarded
        {
            get { return fDateAwarded; }
            set { SetPropertyValue<DateTime>("DateAwarded", ref fDateAwarded, value); }
        }
        int fTransactionId;
        public int TransactionId
        {
            get { return fTransactionId; }
            set { SetPropertyValue<int>("TransactionId", ref fTransactionId, value); }
        }
        int fOrderedBy;
        public int OrderedBy
        {
            get { return fOrderedBy; }
            set { SetPropertyValue<int>("OrderedBy", ref fOrderedBy, value); }
        }
        decimal fTotalAmount;
        public decimal TotalAmount
        {
            get { return fTotalAmount; }
            set { SetPropertyValue<decimal>("TotalAmount", ref fTotalAmount, value); }
        }

        decimal fTotalTaxAmount;
        public decimal TotalTaxAmount
        {
            get { return fTotalTaxAmount; }
            set { SetPropertyValue<decimal>("TotalTaxAmount", ref fTotalTaxAmount, value); }
        }

        decimal fTotalAmountTaxExcluded;
        public decimal TotalAmountTaxExcluded
        {
            get { return fTotalAmountTaxExcluded; }
            set { SetPropertyValue<decimal>("TotalAmountTaxExcluded", ref fTotalAmountTaxExcluded, value); }
        }

        decimal fTotalAmountTaxIncluded;
        public decimal TotalAmountTaxIncluded
        {
            get { return fTotalAmountTaxIncluded; }
            set { SetPropertyValue<decimal>("TotalAmountTaxIncluded", ref fTotalAmountTaxIncluded, value); }
        }
        int fPaymentTerm;
        public int PaymentTerm
        {
            get { return fPaymentTerm; }
            set { SetPropertyValue<int>("PaymentTerm", ref fPaymentTerm, value); }
        }
        byte fPOStatus;
        public byte POStatus
        {
            get { return fPOStatus; }
            set { SetPropertyValue<byte>("POStatus", ref fPOStatus, value); }
        }
        int? fTransactionStatus;
        public int? TransactionStatus
        {
            get { return fTransactionStatus; }
            set { SetPropertyValue<int?>("TransactionStatus", ref fTransactionStatus, value); }
        }

        decimal fPrepaymentAmount;
        public decimal PrepaymentAmount
        {
            get { return fPrepaymentAmount; }
            set { SetPropertyValue<decimal>("PrepaymentAmount", ref fPrepaymentAmount, value); }
        }


        int? fCheckVoucherDocumentId;
        public int? CheckVoucherDocumentId
        {
            get { return fCheckVoucherDocumentId; }
            set { SetPropertyValue<int?>("CheckVoucherDocumentId", ref fCheckVoucherDocumentId, value); }
        }

        string fCheckVoucherDocumentIds;

        public string CheckVoucherDocumentIds
        {
            get { return fCheckVoucherDocumentIds; }
            set { SetPropertyValue<string>("CheckVoucherDocumentIds", ref fCheckVoucherDocumentIds, value); }
        }

        bool fIsCancelled;
        public bool IsCancelled
        {
            get { return fIsCancelled; }
            set { SetPropertyValue<bool>("IsCancelled", ref fIsCancelled, value); }
        }

        public int? HostBranchId
        {
            get => hostBranchId;
            set => SetPropertyValue(nameof(HostBranchId), ref hostBranchId, value);
        }

        string fRemarks;
        [Size(SizeAttribute.Unlimited)]
        public string Remarks
        {
            get { return fRemarks; }
            set { SetPropertyValue<string>("Remarks", ref fRemarks, value); }
        }

        int? fCostCenterId;
        public int? CostCenterId
        {
            get { return fCostCenterId; }
            set { SetPropertyValue<int?>("CostCenterId", ref fCostCenterId, value); }
        }

        int? fBranchId;
        public int? BranchId
        {
            get { return fBranchId; }
            set { SetPropertyValue<int?>("BranchId", ref fBranchId, value); }
        }


        int? fContactId;
        public int? ContactId
        {
            get { return fContactId; }
            set { SetPropertyValue<int?>("ContactId", ref fContactId, value); }
        }
        int? fCustomerId;
        public int? CustomerId
        {
            get { return fCustomerId; }
            set { SetPropertyValue<int?>("CustomerId", ref fCustomerId, value); }
        }

        int? fClientId;
        public int? ClientId
        {
            get { return fClientId; }
            set { SetPropertyValue<int?>("ClientId", ref fClientId, value); }
        }

        int? fPersonnelId;
        public int? PersonnelId
        {
            get { return fPersonnelId; }
            set { SetPropertyValue<int?>("PersonnelId", ref fPersonnelId, value); }
        }
        int? fMemberId;
        public int? MemberId
        {
            get { return fMemberId; }
            set { SetPropertyValue<int?>("MemberId", ref fMemberId, value); }
        }

        int? fSubsidiaryAccountId;
        public int? SubsidiaryAccountId
        {
            get { return fSubsidiaryAccountId; }
            set { SetPropertyValue<int?>("SubsidiaryAccountId", ref fSubsidiaryAccountId, value); }
        }

        int fVoucherId;
        public int VoucherId
        {
            get { return fVoucherId; }
            set { SetPropertyValue<int>("VoucherId", ref fVoucherId, value); }
        }

        string fAdj_DocumentIds;
        public string Adj_DocumentIds
        {
            get { return fAdj_DocumentIds; }
            set { SetPropertyValue<string>("Adj_DocumentIds", ref fAdj_DocumentIds, value); }
        }

        int? fDepartmentId;
        public int? DepartmentId
        {
            get { return fDepartmentId; }
            set { SetPropertyValue<int?>("DepartmentId", ref fDepartmentId, value); }
        }

        int? fDivisionId;
        public int? DivisionId
        {
            get { return fDivisionId; }
            set { SetPropertyValue<int?>("DivisionId", ref fDivisionId, value); }
        }
        int? fSectionId;
        public int? SectionId
        {
            get { return fSectionId; }
            set { SetPropertyValue<int?>("SectionId", ref fSectionId, value); }
        }
        public PurchaseOrder(Session session) : base(session) { }
        public PurchaseOrder() : base(new Session()) { }
        public override void AfterConstruction() { base.AfterConstruction(); }

    }

    //public partial class EmployeeBenefit : XPCustomObject
    //{
    //    int fEmployeeBenefitId;
    //    [Key(true)]
    //    public int EmployeeBenefitId
    //    {
    //        get { return fEmployeeBenefitId; }
    //        set { SetPropertyValue<int>("EmployeeBenefitId", ref fEmployeeBenefitId, value); }
    //    }
    //    string fPayType;
    //    [Size(10)]
    //    public string PayType
    //    {
    //        get { return fPayType; }
    //        set { SetPropertyValue<string>("PayType", ref fPayType, value); }
    //    }
    //    string fIncomeId;
    //    [Size(40)]
    //    public string IncomeId
    //    {
    //        get { return fIncomeId; }
    //        set { SetPropertyValue<string>("IncomeId", ref fIncomeId, value); }
    //    }
    //    decimal fAmount;
    //    public decimal Amount
    //    {
    //        get { return fAmount; }
    //        set { SetPropertyValue<decimal>("Amount", ref fAmount, value); }
    //    }
    //    string fBenefitType;
    //    [Size(50)]
    //    public string BenefitType
    //    {
    //        get { return fBenefitType; }
    //        set { SetPropertyValue<string>("BenefitType", ref fBenefitType, value); }
    //    }
    //    string fEmploymentStatus;
    //    [Size(50)]
    //    public string EmploymentStatus
    //    {
    //        get { return fEmploymentStatus; }
    //        set { SetPropertyValue<string>("EmploymentStatus", ref fEmploymentStatus, value); }
    //    }
    //    int fEmployeeId;
    //    public int EmployeeId
    //    {
    //        get { return fEmployeeId; }
    //        set { SetPropertyValue<int>("EmployeeId", ref fEmployeeId, value); }
    //    }
    //    public EmployeeBenefit(Session session) : base(session) { }
    //    public EmployeeBenefit() : base(new Session()) { }
    //    public override void AfterConstruction() { base.AfterConstruction(); }
    //}

    //public partial class CollectionTally : XPCustomObject
    //{
    //    int fCollectionTallyId;
    //    [Key(true)]
    //    public int CollectionTallyId
    //    {
    //        get { return fCollectionTallyId; }
    //        set { SetPropertyValue<int>("CollectionTallyId", ref fCollectionTallyId, value); }
    //    }
    //    Collector fCollectorId;
    //    public Collector CollectorId
    //    {
    //        get { return fCollectorId; }
    //        set { SetPropertyValue<Collector>("CollectorId", ref fCollectorId, value); }
    //    }
    //    DateTime fStartDateOfCollection;
    //    public DateTime StartDateOfCollection
    //    {
    //        get { return fStartDateOfCollection; }
    //        set { SetPropertyValue<DateTime>("StartDateOfCollection", ref fStartDateOfCollection, value); }
    //    }
    //    DateTime fEndDateOfCollection;
    //    public DateTime EndDateOfCollection
    //    {
    //        get { return fEndDateOfCollection; }
    //        set { SetPropertyValue<DateTime>("EndDateOfCollection", ref fEndDateOfCollection, value); }
    //    }
    //    DateTime fDateRemitted;
    //    public DateTime DateRemitted
    //    {
    //        get { return fDateRemitted; }
    //        set { SetPropertyValue<DateTime>("DateRemitted", ref fDateRemitted, value); }
    //    }
    //    Cashier fCashierId;
    //    public Cashier CashierId
    //    {
    //        get { return fCashierId; }
    //        set { SetPropertyValue<Cashier>("CashierId", ref fCashierId, value); }
    //    }
    //    public CollectionTally(Session session) : base(session) { }
    //    public CollectionTally() : base(new Session()) { }
    //    public override void AfterConstruction() { base.AfterConstruction(); }
    //}

    public partial class SalesRebate : XPCustomObject
    {
        int fSalesRebateId;
        [Key(true)]
        public int SalesRebateId
        {
            get { return fSalesRebateId; }
            set { SetPropertyValue<int>("SalesRebateId", ref fSalesRebateId, value); }
        }
        Customer fCustomerId;
        public Customer CustomerId
        {
            get { return fCustomerId; }
            set { SetPropertyValue<Customer>("CustomerId", ref fCustomerId, value); }
        }
        DateTime fDateStarted;
        public DateTime DateStarted
        {
            get { return fDateStarted; }
            set { SetPropertyValue<DateTime>("DateStarted", ref fDateStarted, value); }
        }
        DateTime fDateEnded;
        public DateTime DateEnded
        {
            get { return fDateEnded; }
            set { SetPropertyValue<DateTime>("DateEnded", ref fDateEnded, value); }
        }
        decimal fTotalPurchases;
        public decimal TotalPurchases
        {
            get { return fTotalPurchases; }
            set { SetPropertyValue<decimal>("TotalPurchases", ref fTotalPurchases, value); }
        }
        decimal fTotalRebateCredits;
        public decimal TotalRebateCredits
        {
            get { return fTotalRebateCredits; }
            set { SetPropertyValue<decimal>("TotalRebateCredits", ref fTotalRebateCredits, value); }
        }
        decimal fTotalRebatesEarned;
        public decimal TotalRebatesEarned
        {
            get { return fTotalRebatesEarned; }
            set { SetPropertyValue<decimal>("TotalRebatesEarned", ref fTotalRebatesEarned, value); }
        }
        decimal fTotalDirectRebates;
        public decimal TotalDirectRebates
        {
            get { return fTotalDirectRebates; }
            set { SetPropertyValue<decimal>("TotalDirectRebates", ref fTotalDirectRebates, value); }
        }
        decimal fTotalResidualRebates;
        public decimal TotalResidualRebates
        {
            get { return fTotalResidualRebates; }
            set { SetPropertyValue<decimal>("TotalResidualRebates", ref fTotalResidualRebates, value); }
        }
        public SalesRebate(Session session) : base(session) { }
        public SalesRebate() : base(new Session()) { }
        public override void AfterConstruction() { base.AfterConstruction(); }
    }

    public partial class Service : XPCustomObject
    {
        int fServiceId;
        [Key(true)]
        public int ServiceId
        {
            get { return fServiceId; }
            set { SetPropertyValue<int>("ServiceId", ref fServiceId, value); }
        }
        string fServiceDescription;
        [Size(50)]
        public string ServiceDescription
        {
            get { return fServiceDescription; }
            set { SetPropertyValue<string>("ServiceDescription", ref fServiceDescription, value); }
        }
        decimal fServiceRate;
        public decimal ServiceRate
        {
            get { return fServiceRate; }
            set { SetPropertyValue<decimal>("ServiceRate", ref fServiceRate, value); }
        }

        byte? fStatus;
        public byte? Status
        {
            get { return fStatus; }
            set { SetPropertyValue<byte?>("Status", ref fStatus, value); }
        }

        int? fCostCenterId;
        public int? CostCenterId
        {
            get { return fCostCenterId; }
            set { SetPropertyValue<int?>("CostCenterId", ref fCostCenterId, value); }
        }


        public Service(Session session) : base(session) { }
        public Service() : base(new Session()) { }
        public override void AfterConstruction() { base.AfterConstruction(); }
    }
    public partial class AccountsReceivableConfig : XPCustomObject
    {
        private bool _IsTrade;
        private string _CreditAccountName;
        private string _DebitAccountName;
        private int _CreditAccountId;
        private int _DebitAccountId;
        int fAccountsReceivableConfigId;
        [Key(true)]
        public int AccountsReceivableConfigId
        {
            get { return fAccountsReceivableConfigId; }
            set { SetPropertyValue<int>("AccountsReceivableConfigId", ref fAccountsReceivableConfigId, value); }
        }

        int? fBranchId;
        public int? BranchId
        {
            get { return fBranchId; }
            set { SetPropertyValue<int?>("BranchId", ref fBranchId, value); }
        }

        public int DebitAccountId
        {
            get
            {
                return _DebitAccountId;
            }
            set
            {
                SetPropertyValue("DebitAccountId", ref _DebitAccountId, value);
            }
        }

        public string DebitAccountName
        {
            get
            {
                return _DebitAccountName;
            }
            set
            {
                SetPropertyValue("DebitAccountName", ref _DebitAccountName, value);
            }
        }

        public int CreditAccountId
        {
            get
            {
                return _CreditAccountId;
            }
            set
            {
                SetPropertyValue("CreditAccountId", ref _CreditAccountId, value);
            }
        }


        public string CreditAccountName
        {
            get
            {
                return _CreditAccountName;
            }
            set
            {
                SetPropertyValue("CreditAccountName", ref _CreditAccountName, value);
            }
        }

        public bool IsTrade
        {
            get
            {
                return _IsTrade;
            }
            set
            {
                SetPropertyValue("IsTrade", ref _IsTrade, value);
            }
        }

        public AccountsReceivableConfig(Session session) : base(session) { }
        public AccountsReceivableConfig() : base(new Session()) { }
        public override void AfterConstruction() { base.AfterConstruction(); }
    }
    public partial class AccountsPayableConfig : XPCustomObject
    {
        private bool _IsTrade;
        private string _CreditAccountName;
        private string _DebitAccountName;
        private int _CreditAccountId;
        private int _DebitAccountId;
        int fAccountsPayableConfigId;
        [Key(true)]
        public int AccountsPayableConfigId
        {
            get { return fAccountsPayableConfigId; }
            set { SetPropertyValue<int>("AccountsPayableConfigId", ref fAccountsPayableConfigId, value); }
        }

        int? fBranchId;
        public int? BranchId
        {
            get { return fBranchId; }
            set { SetPropertyValue<int?>("BranchId", ref fBranchId, value); }
        }

        public int DebitAccountId
        {
            get
            {
                return _DebitAccountId;
            }
            set
            {
                SetPropertyValue("DebitAccountId", ref _DebitAccountId, value);
            }
        }


        public string DebitAccountName
        {
            get
            {
                return _DebitAccountName;
            }
            set
            {
                SetPropertyValue("DebitAccountName", ref _DebitAccountName, value);
            }
        }
        public int CreditAccountId
        {
            get
            {
                return _CreditAccountId;
            }
            set
            {
                SetPropertyValue("CreditAccountId", ref _CreditAccountId, value);
            }
        }


        public string CreditAccountName
        {
            get
            {
                return _CreditAccountName;
            }
            set
            {
                SetPropertyValue("CreditAccountName", ref _CreditAccountName, value);
            }
        }


        public bool IsTrade
        {
            get
            {
                return _IsTrade;
            }
            set
            {
                SetPropertyValue("IsTrade", ref _IsTrade, value);
            }
        }
        public AccountsPayableConfig(Session session) : base(session) { }
        public AccountsPayableConfig() : base(new Session()) { }
        public override void AfterConstruction() { base.AfterConstruction(); }
    }
    public partial class PersonnelLedger : XPCustomObject
    {
        private int _AccountId;
        private int _LastPersonnelLedgerId;
        private string _Remarks;
        int fPersonnelLedgerId;
        [Key(true)]
        public int PersonnelLedgerId
        {
            get { return fPersonnelLedgerId; }
            set { SetPropertyValue<int>("PersonnelLedgerId", ref fPersonnelLedgerId, value); }
        }
        int fDocumentId;
        public int DocumentId
        {
            get { return fDocumentId; }
            set { SetPropertyValue<int>("DocumentId", ref fDocumentId, value); }
        }
        int fPersonnelId;
        public int PersonnelId
        {
            get { return fPersonnelId; }
            set { SetPropertyValue<int>("PersonnelId", ref fPersonnelId, value); }
        }
        DateTime fTransactionDate;
        public DateTime TransactionDate
        {
            get { return fTransactionDate; }
            set { SetPropertyValue<DateTime>("TransactionDate", ref fTransactionDate, value); }
        }


        public int AccountId
        {
            get
            {
                return _AccountId;
            }
            set
            {
                SetPropertyValue("AccountId", ref _AccountId, value);
            }
        }

        decimal fPreviousBalance;
        public decimal PreviousBalance
        {
            get { return fPreviousBalance; }
            set { SetPropertyValue<decimal>("PreviousBalance", ref fPreviousBalance, value); }
        }
        decimal fDebit;
        public decimal Debit
        {
            get { return fDebit; }
            set { SetPropertyValue<decimal>("Debit", ref fDebit, value); }
        }
        decimal fCredit;
        public decimal Credit
        {
            get { return fCredit; }
            set { SetPropertyValue<decimal>("Credit", ref fCredit, value); }
        }
        decimal fCurrentBalance;
        public decimal CurrentBalance
        {
            get { return fCurrentBalance; }
            set { SetPropertyValue<decimal>("CurrentBalance", ref fCurrentBalance, value); }
        }
        string fDocReference;
        [Size(50)]
        public string DocReference
        {
            get { return fDocReference; }
            set { SetPropertyValue<string>("DocReference", ref fDocReference, value); }
        }
        int fPostedBy;
        public int PostedBy
        {
            get { return fPostedBy; }
            set { SetPropertyValue<int>("PostedBy", ref fPostedBy, value); }
        }
        DateTime fPosted;
        public DateTime Posted
        {
            get { return fPosted; }
            set { SetPropertyValue<DateTime>("Posted", ref fPosted, value); }
        }

        [Size(SizeAttribute.Unlimited)]
        public string Remarks
        {
            get
            {
                return _Remarks;
            }
            set
            {
                SetPropertyValue("Remarks", ref _Remarks, value);
            }
        }


        public int LastPersonnelLedgerId
        {
            get
            {
                return _LastPersonnelLedgerId;
            }
            set
            {
                SetPropertyValue("LastPersonnelLedgerId", ref _LastPersonnelLedgerId, value);
            }
        }

        int? fVoucherDetailId;
        public int? VoucherDetailId
        {
            get { return fVoucherDetailId; }
            set { SetPropertyValue<int?>("VoucherDetailId", ref fVoucherDetailId, value); }
        }

        bool fIsArchived;
        public bool IsArchived
        {
            get { return fIsArchived; }
            set { SetPropertyValue<bool>("IsArchived", ref fIsArchived, value); }
        }

        int? fHostBranchId;
        public int? HostBranchId
        {
            get { return fHostBranchId; }
            set { SetPropertyValue<int?>("HostBranchId", ref fHostBranchId, value); }
        }
        public PersonnelLedger(Session session) : base(session) { }
        public PersonnelLedger() : base(new Session()) { }
        public override void AfterConstruction() { base.AfterConstruction(); }
    }

    public partial class StockIssuanceType : XPCustomObject
    {

        // Fields...
        private string _Description;
        private int _IssuanceTypeId;

        [Key(true)]
        public int IssuanceTypeId
        {
            get
            {
                return _IssuanceTypeId;
            }
            set
            {
                SetPropertyValue<int>("IssuanceTypeId", ref _IssuanceTypeId, value);
            }
        }

        public string Description
        {
            get
            {
                return _Description;
            }
            set
            {
                SetPropertyValue("Description", ref _Description, value);
            }
        }

        int? fAccountId;
        public int? AccountId
        {
            get { return fAccountId; }
            set { SetPropertyValue<int?>("AccountId", ref fAccountId, value); }
        }

        public StockIssuanceType(Session session) : base(session) { }
        public StockIssuanceType() : base(new Session()) { }
        public override void AfterConstruction() { base.AfterConstruction(); }


    }


    public partial class StockConversion : XPCustomObject
    {
        // Fields...
        private bool _IsDoNotUpdateInventory;
        private int _TransactionId;
        private int _DocumentId;
        private string _Remarks;
        private int _TransactedBy;
        private DateTime _TransactionDate;
        private int _StockConversionHeaderId;


        [Key(true)]
        public int StockConversionId
        {
            get
            {
                return _StockConversionHeaderId;
            }
            set
            {
                SetPropertyValue("StockConversionId", ref _StockConversionHeaderId, value);
            }
        }

        Nullable<int> fProviderId;
        public Nullable<int> ProviderId
        {
            get { return fProviderId; }
            set
            {
                SetPropertyValue<Nullable<int>>("ProviderId", ref fProviderId, value);
            }
        }

        int? fBranchId;
        public int? BranchId
        {
            get { return fBranchId; }
            set { SetPropertyValue<int?>("BranchId", ref fBranchId, value); }
        }


        int? fContactId;
        public int? ContactId
        {
            get { return fContactId; }
            set { SetPropertyValue<int?>("ContactId", ref fContactId, value); }
        }
        int? fCustomerId;
        public int? CustomerId
        {
            get { return fCustomerId; }
            set { SetPropertyValue<int?>("CustomerId", ref fCustomerId, value); }
        }

        int? fClientId;
        public int? ClientId
        {
            get { return fClientId; }
            set { SetPropertyValue<int?>("ClientId", ref fClientId, value); }
        }

        int? fPersonnelId;
        public int? PersonnelId
        {
            get { return fPersonnelId; }
            set { SetPropertyValue<int?>("PersonnelId", ref fPersonnelId, value); }
        }
        int? fMemberId;
        public int? MemberId
        {
            get { return fMemberId; }
            set { SetPropertyValue<int?>("MemberId", ref fMemberId, value); }
        }

        int? fSubsidiaryAccountId;
        public int? SubsidiaryAccountId
        {
            get { return fSubsidiaryAccountId; }
            set { SetPropertyValue<int?>("SubsidiaryAccountId", ref fSubsidiaryAccountId, value); }
        }

        int? fDepartmentId;
        public int? DepartmentId
        {
            get { return fDepartmentId; }
            set { SetPropertyValue<int?>("DepartmentId", ref fDepartmentId, value); }
        }

        int? fDivisionId;
        public int? DivisionId
        {
            get { return fDivisionId; }
            set { SetPropertyValue<int?>("DivisionId", ref fDivisionId, value); }
        }
        int? fSectionId;
        public int? SectionId
        {
            get { return fSectionId; }
            set { SetPropertyValue<int?>("SectionId", ref fSectionId, value); }
        }

        public bool IsDoNotUpdateInventory
        {
            get
            {
                return _IsDoNotUpdateInventory;
            }
            set
            {
                SetPropertyValue("IsDoNotUpdateInventory", ref _IsDoNotUpdateInventory, value);
            }
        }

        public DateTime TransactionDate
        {
            get
            {
                return _TransactionDate;
            }
            set
            {
                SetPropertyValue("TransactionDate", ref _TransactionDate, value);
            }
        }

        public int TransactedBy
        {
            get
            {
                return _TransactedBy;
            }
            set
            {
                SetPropertyValue("TransactedBy", ref _TransactedBy, value);
            }
        }


        public int DocumentId
        {
            get
            {
                return _DocumentId;
            }
            set
            {
                SetPropertyValue("DocumentId", ref _DocumentId, value);
            }
        }


        public string Remarks
        {
            get
            {
                return _Remarks;
            }
            set
            {
                SetPropertyValue("Remarks", ref _Remarks, value);
            }
        }


        public int TransactionId
        {
            get
            {
                return _TransactionId;
            }
            set
            {
                SetPropertyValue("TransactionId", ref _TransactionId, value);
            }
        }

        int? hostBranchId;
        public int? HostBranchId
        {
            get => hostBranchId;
            set => SetPropertyValue(nameof(HostBranchId), ref hostBranchId, value);
        }

        private Nullable<int> _IssuanceTypeId;

        public Nullable<int> IssuanceTypeId
        {
            get
            {
                return _IssuanceTypeId;
            }
            set
            {
                SetPropertyValue<Nullable<int>>("IssuanceTypeId", ref _IssuanceTypeId, value);
            }
        }

        bool fIsCancelled;
        public bool IsCancelled
        {
            get { return fIsCancelled; }
            set { SetPropertyValue<bool>("IsCancelled", ref fIsCancelled, value); }
        }



        public static StockConversion GetByStockConversionId(Int32 id, Session session = null)
        {
            if (session == null)
            { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }

            return session.GetObjectByKey(typeof(StockConversion), id, true) as StockConversion;
        }

        public StockConversion(Session session) : base(session) { }
        public StockConversion() : base(new Session()) { }
        public override void AfterConstruction() { base.AfterConstruction(); }
    }


    public partial class StockConversionOutDetail : XPCustomObject
    {
        int fStockConversionOutDetailId;
        [Key(true)]
        public int StockConversionOutDetailId
        {
            get { return fStockConversionOutDetailId; }
            set { SetPropertyValue<int>("StockConversionOutDetailId", ref fStockConversionOutDetailId, value); }
        }
        int fStockConversionId;
        public int StockConversionId
        {
            get { return fStockConversionId; }
            set { SetPropertyValue<int>("StockConversionId", ref fStockConversionId, value); }
        }
        int fInventoryId;
        public int InventoryId
        {
            get { return fInventoryId; }
            set { SetPropertyValue<int>("InventoryId", ref fInventoryId, value); }
        }
        Nullable<int> fPackageId;
        public Nullable<int> PackageId
        {
            get { return fPackageId; }
            set { SetPropertyValue<Nullable<int>>("PackageId", ref fPackageId, value); }
        }
        Nullable<int> fStockId;
        public Nullable<int> StockId
        {
            get { return fStockId; }
            set { SetPropertyValue<Nullable<int>>("StockId", ref fStockId, value); }
        }

        Nullable<int> fJobId;
        public Nullable<int> JobId
        {
            get { return fJobId; }
            set { SetPropertyValue<Nullable<int>>("JobId", ref fJobId, value); }
        }

        int? fStockMovementId;
        public int? StockMovementId
        {
            get { return fStockMovementId; }
            set { SetPropertyValue<int?>("StockMovementId", ref fStockMovementId, value); }
        }

        int? fSalesOrderDetailId;
        public int? SalesOrderDetailId
        {
            get { return fSalesOrderDetailId; }
            set { SetPropertyValue<int?>("SalesOrderDetailId", ref fSalesOrderDetailId, value); }
        }

        int? fJobOrderDetailId;
        public int? JobOrderDetailId
        {
            get { return fJobOrderDetailId; }
            set { SetPropertyValue<int?>("JobOrderDetailId", ref fJobOrderDetailId, value); }
        }
        int? fDeliveryDetailId;
        public int? DeliveryDetailId
        {
            get { return fDeliveryDetailId; }
            set { SetPropertyValue<int?>("DeliveryDetailId", ref fDeliveryDetailId, value); }
        }
        string fUnitOfMeasure;
        [Size(10)]
        public string UnitOfMeasure
        {
            get { return fUnitOfMeasure; }
            set { SetPropertyValue<string>("UnitOfMeasure", ref fUnitOfMeasure, value); }
        }

        string fStockCode;
        [Size(25)]
        public string StockCode
        {
            get { return fStockCode; }
            set { SetPropertyValue<string>("StockCode", ref fStockCode, value); }
        }

        string fStockDescription;
        [Size(127)]
        public string StockDescription
        {
            get { return fStockDescription; }
            set { SetPropertyValue<string>("StockDescription", ref fStockDescription, value); }
        }

        string fSerialNumbers;
        [Size(SizeAttribute.Unlimited)]
        public string SerialNumbers
        {
            get { return fSerialNumbers; }
            set { SetPropertyValue<string>("SerialNumbers", ref fSerialNumbers, value); }
        }

        Nullable<int> fNumberOfBuys;
        public Nullable<int> NumberOfBuys
        {
            get { return fNumberOfBuys; }
            set { SetPropertyValue<Nullable<int>>("NumberOfBuys", ref fNumberOfBuys, value); }
        }

        decimal fQuantity;
        public decimal Quantity
        {
            get { return fQuantity; }
            set { SetPropertyValue<decimal>("Quantity", ref fQuantity, value); }
        }

        decimal? fRetailPrice;
        public decimal? RetailPrice
        {
            get { return fRetailPrice; }
            set { SetPropertyValue<decimal?>("RetailPrice", ref fRetailPrice, value); }
        }

        decimal? fUnitPriceDiscount;
        public decimal? UnitPriceDiscount
        {
            get { return fUnitPriceDiscount; }
            set { SetPropertyValue<decimal?>("UnitPriceDiscount", ref fUnitPriceDiscount, value); }
        }



        decimal fUnitPrice;
        public decimal UnitPrice
        {
            get { return fUnitPrice; }
            set { SetPropertyValue<decimal>("UnitPrice", ref fUnitPrice, value); }
        }

        decimal fUnitPriceTaxExcluded;
        [ColumnDefaultValue(0)]
        public decimal UnitPriceTaxExcluded
        {
            get { return fUnitPriceTaxExcluded; }
            set { SetPropertyValue<decimal>("UnitPriceTaxExcluded", ref fUnitPriceTaxExcluded, value); }
        }


        decimal fTotalAmount;
        public decimal TotalAmount
        {
            get { return fTotalAmount; }
            set { SetPropertyValue<decimal>("TotalAmount", ref fTotalAmount, value); }
        }
        decimal fUnitSalesTax;
        [ColumnDefaultValue(0)]
        public decimal UnitSalesTax
        {
            get { return fUnitSalesTax; }
            set { SetPropertyValue<decimal>("UnitSalesTax", ref fUnitSalesTax, value); }
        }
        decimal fTotalSalesTax;
        public decimal TotalSalesTax
        {
            get { return fTotalSalesTax; }
            set { SetPropertyValue<decimal>("TotalSalesTax", ref fTotalSalesTax, value); }
        }

        decimal fDiscount;
        public decimal Discount
        {
            get { return fDiscount; }
            set { SetPropertyValue<decimal>("Discount", ref fDiscount, value); }
        }
        bool fItemIsCancelled;
        public bool ItemIsCancelled
        {
            get { return fItemIsCancelled; }
            set { SetPropertyValue<bool>("ItemIsCancelled", ref fItemIsCancelled, value); }
        }
        decimal fUnitCost;
        public decimal UnitCost
        {
            get { return fUnitCost; }
            set { SetPropertyValue<decimal>("UnitCost", ref fUnitCost, value); }
        }
        decimal fTotalCost;
        public decimal TotalCost
        {
            get { return fTotalCost; }
            set { SetPropertyValue<decimal>("TotalCost", ref fTotalCost, value); }
        }
        decimal fMargin;
        public decimal Margin
        {
            get { return fMargin; }
            set { SetPropertyValue<decimal>("Margin", ref fMargin, value); }
        }

        DateTime fTransactionDate;
        public DateTime TransactionDate
        {
            get { return fTransactionDate; }
            set { SetPropertyValue<DateTime>("TransactionDate", ref fTransactionDate, value); }
        }

        int fTime;
        public int Time
        {
            get { return fTime; }
            set { SetPropertyValue<int>("Time", ref fTime, value); }
        }
        string fIP_Address;
        [Size(19)]
        public string IP_Address
        {
            get { return fIP_Address; }
            set { SetPropertyValue<string>("IP_Address", ref fIP_Address, value); }
        }

        string fMAC_Address;
        [Size(19)]
        public string MAC_Address
        {
            get { return fMAC_Address; }
            set { SetPropertyValue<string>("MAC_Address", ref fMAC_Address, value); }
        }
        string fMachineName;
        [Size(19)]
        public string MachineName
        {
            get { return fMachineName; }
            set { SetPropertyValue<string>("MachineName", ref fMachineName, value); }
        }

        int fReceiptNumber;
        [Size(19)]
        public int ReceiptNumber
        {
            get { return fReceiptNumber; }
            set { SetPropertyValue<int>("ReceiptNumber", ref fReceiptNumber, value); }
        }

        bool fIsProcessedForDerivatives;
        public bool IsProcessedForDerivatives
        {
            get { return fIsProcessedForDerivatives; }
            set { SetPropertyValue<bool>("IsProcessedForDerivatives", ref fIsProcessedForDerivatives, value); }
        }

        bool? fIsTakeOut;
        public bool? IsTakeOut
        {
            get { return fIsTakeOut; }
            set { SetPropertyValue<bool?>("IsTakeOut", ref fIsTakeOut, value); }
        }
        bool fIsServed;
        public bool IsServed
        {
            get { return fIsServed; }
            set { SetPropertyValue<bool>("IsServed", ref fIsServed, value); }
        }

        bool fIsTaxIncluded;
        public bool IsTaxIncluded
        {
            get { return fIsTaxIncluded; }
            set { SetPropertyValue<bool>("IsTaxIncluded", ref fIsTaxIncluded, value); }
        }
        bool fUnitPriceIsTaxIncluded;
        public bool UnitPriceIsTaxIncluded
        {
            get { return fUnitPriceIsTaxIncluded; }
            set { SetPropertyValue<bool>("UnitPriceIsTaxIncluded", ref fUnitPriceIsTaxIncluded, value); }
        }
        bool fIsZeroRate;
        public bool IsZeroRate
        {
            get { return fIsZeroRate; }
            set { SetPropertyValue<bool>("IsZeroRate", ref fIsZeroRate, value); }
        }
        bool fIsInventoryUpdated;
        public bool IsInventoryUpdated
        {
            get { return fIsInventoryUpdated; }
            set { SetPropertyValue<bool>("IsInventoryUpdated", ref fIsInventoryUpdated, value); }
        }

        decimal? fTotalPriceTaxIncluded;
        public decimal? TotalPriceTaxIncluded
        {
            get { return fTotalPriceTaxIncluded; }
            set { SetPropertyValue<decimal?>("TotalPriceTaxIncluded", ref fTotalPriceTaxIncluded, value); }
        }
        decimal? fTotalPriceTaxExcluded;
        public decimal? TotalPriceTaxExcluded
        {
            get { return fTotalPriceTaxExcluded; }
            set { SetPropertyValue<decimal?>("TotalPriceTaxExcluded", ref fTotalPriceTaxExcluded, value); }
        }

        bool fIsUploaded;
        public bool IsUploaded
        {
            get { return fIsUploaded; }
            set { SetPropertyValue<bool>("IsUploaded", ref fIsUploaded, value); }
        }

        int? fCostCenterId;
        public int? CostCenterId
        {
            get { return fCostCenterId; }
            set { SetPropertyValue<int?>("CostCenterId", ref fCostCenterId, value); }
        }

        bool fIsItemCancelled;
        public bool IsItemCancelled
        {
            get { return fIsItemCancelled; }
            set { SetPropertyValue<bool>("IsItemCancelled", ref fIsItemCancelled, value); }
        }

        public StockConversionOutDetail(Session session) : base(session) { }
        public StockConversionOutDetail() : base(new Session()) { }
        public override void AfterConstruction() { base.AfterConstruction(); }


    }





    public partial class StockConversionInDetail : XPCustomObject
    {
        int fStockConversionInDetailId;
        [Key(true)]
        public int StockConversionInDetailId
        {
            get { return fStockConversionInDetailId; }
            set { SetPropertyValue<int>("StockConversionInDetailId", ref fStockConversionInDetailId, value); }
        }
        Nullable<int> fStockConversionId;
        public Nullable<int> StockConversionId
        {
            get { return fStockConversionId; }
            set { SetPropertyValue<Nullable<int>>("StockConversionId", ref fStockConversionId, value); }
        }
        Nullable<int> fPurchaseOrderStockId;
        public Nullable<int> PurchaseOrderStockId
        {
            get { return fPurchaseOrderStockId; }
            set { SetPropertyValue<Nullable<int>>("PurchaseOrderStockId", ref fPurchaseOrderStockId, value); }
        }
        Nullable<int> fPackageId;
        public Nullable<int> PackageId
        {
            get { return fPackageId; }
            set { SetPropertyValue<Nullable<int>>("PackageId", ref fPackageId, value); }
        }
        Nullable<int> fStockId;
        public Nullable<int> StockId
        {
            get { return fStockId; }
            set { SetPropertyValue<Nullable<int>>("StockId", ref fStockId, value); }
        }

        int? fStockMovementId;
        public int? StockMovementId
        {
            get { return fStockMovementId; }
            set { SetPropertyValue<int?>("StockMovementId", ref fStockMovementId, value); }
        }

        DateTime fConversionDate;
        public DateTime ConversionDate
        {
            get { return fConversionDate; }
            set { SetPropertyValue<DateTime>("ConversionDate", ref fConversionDate, value); }
        }
        decimal fQuantityIn;
        public decimal QuantityIn
        {
            get { return fQuantityIn; }
            set { SetPropertyValue<decimal>("QuantityIn", ref fQuantityIn, value); }
        }
        string fUnitOfMeasure;
        [Size(10)]
        public string UnitOfMeasure
        {
            get { return fUnitOfMeasure; }
            set { SetPropertyValue<string>("UnitOfMeasure", ref fUnitOfMeasure, value); }
        }
        decimal fUnitCost;
        public decimal UnitCost
        {
            get { return fUnitCost; }
            set { SetPropertyValue<decimal>("UnitCost", ref fUnitCost, value); }
        }
        decimal? fUnitCostTaxExcluded;
        public decimal? UnitCostTaxExcluded
        {
            get { return fUnitCostTaxExcluded; }
            set { SetPropertyValue<decimal?>("UnitCostTaxExcluded", ref fUnitCostTaxExcluded, value); }
        }
        decimal? fUnitCostTax;
        public decimal? UnitCostTax
        {
            get { return fUnitCostTax; }
            set { SetPropertyValue<decimal?>("UnitCostTax", ref fUnitCostTax, value); }
        }

        decimal? fUnitCostTaxIncluded;
        public decimal? UnitCostTaxIncluded
        {
            get { return fUnitCostTaxIncluded; }
            set { SetPropertyValue<decimal?>("UnitCostTaxIncluded", ref fUnitCostTaxIncluded, value); }
        }
        decimal? fPackedUnitCostTaxIncluded;
        public decimal? PackedUnitCostTaxIncluded
        {
            get { return fPackedUnitCostTaxIncluded; }
            set
            {
                SetPropertyValue<decimal?>("PackedUnitCostTaxIncluded", ref fPackedUnitCostTaxIncluded, value);
            }
        }

        decimal? fPackedUnitCostTaxExcluded;
        public decimal? PackedUnitCostTaxExcluded
        {
            get { return fPackedUnitCostTaxExcluded; }
            set { SetPropertyValue<decimal?>("PackedUnitCostTaxExcluded", ref fPackedUnitCostTaxExcluded, value); }
        }

        decimal fTotalCost;
        public decimal TotalCost
        {
            get { return fTotalCost; }
            set { SetPropertyValue<decimal>("TotalCost", ref fTotalCost, value); }
        }


        decimal fRetailPrice;
        public decimal RetailPrice
        {
            get { return fRetailPrice; }
            set { SetPropertyValue<decimal>("RetailPrice", ref fRetailPrice, value); }
        }

        decimal? fTotalCostTaxExcluded;
        public decimal? TotalCostTaxExcluded
        {
            get { return fTotalCostTaxExcluded; }
            set { SetPropertyValue<decimal?>("TotalCostTaxExcluded", ref fTotalCostTaxExcluded, value); }
        }

        decimal? fPackedTotalCostTaxExcluded;
        public decimal? PackedTotalCostTaxExcluded
        {
            get { return fPackedTotalCostTaxExcluded; }
            set { SetPropertyValue<decimal?>("PackedTotalCostTaxExcluded", ref fPackedTotalCostTaxExcluded, value); }
        }
        decimal? fVATAmount;
        public decimal? VATAmount
        {
            get { return fVATAmount; }
            set { SetPropertyValue<decimal?>("VATAmount", ref fVATAmount, value); }
        }

        decimal? fTotalCostTaxIncluded;
        public decimal? TotalCostTaxIncluded
        {
            get { return fTotalCostTaxIncluded; }
            set { SetPropertyValue<decimal?>("TotalCostTaxIncluded", ref fTotalCostTaxIncluded, value); }
        }
        decimal? fPackedTotalCostTaxIncluded;
        public decimal? PackedTotalCostTaxIncluded
        {
            get { return fPackedTotalCostTaxIncluded; }
            set { SetPropertyValue<decimal?>("PackedTotalCostTaxIncluded", ref fPackedTotalCostTaxIncluded, value); }
        }

        int? fInventoryId;
        public int? InventoryId
        {
            get { return fInventoryId; }
            set { SetPropertyValue<int?>("InventoryId", ref fInventoryId, value); }
        }

        bool fIsCancelled;
        public bool IsCancelled
        {
            get { return fIsCancelled; }
            set { SetPropertyValue<bool>("IsCancelled", ref fIsCancelled, value); }
        }

        string fSerialNumbers;
        [Size(SizeAttribute.Unlimited)]
        public string SerialNumbers
        {
            get { return fSerialNumbers; }
            set { SetPropertyValue<string>("SerialNumbers", ref fSerialNumbers, value); }
        }

        decimal fFreightCharge;
        //[ColumnDefaultValue(0)]
        public decimal FreightCharge
        {
            get { return fFreightCharge; }
            set { SetPropertyValue<decimal>("FreightCharge", ref fFreightCharge, value); }
        }

        decimal fFreightOutCharge;
        //[ColumnDefaultValue(0)]
        public decimal FreightOutCharge
        {
            get { return fFreightOutCharge; }
            set { SetPropertyValue<decimal>("FreightOutCharge", ref fFreightOutCharge, value); }
        }
        decimal fDiscount;
        //[ColumnDefaultValue(0)]
        public decimal Discount
        {
            get { return fDiscount; }
            set { SetPropertyValue<decimal>("Discount", ref fDiscount, value); }
        }

        string fDeliveryPlace;
        public string DeliveryPlace
        {
            get { return fDeliveryPlace; }
            set { SetPropertyValue<string>("DeliveryPlace", ref fDeliveryPlace, value); }
        }

        string fRemarks;
        public string Remarks
        {
            get { return fRemarks; }
            set { SetPropertyValue<string>("Remarks", ref fRemarks, value); }
        }

        Nullable<int> fFormulationId;
        public Nullable<int> FormulationId
        {
            get { return fFormulationId; }
            set { SetPropertyValue<Nullable<int>>("FormulationId", ref fFormulationId, value); }
        }

        bool fIsUnitCostTaxIncluded;
        public bool IsUnitCostTaxIncluded
        {
            get { return fIsUnitCostTaxIncluded; }
            set { SetPropertyValue<bool>("IsUnitCostTaxIncluded", ref fIsUnitCostTaxIncluded, value); }
        }

        int? fDeliveryDetailId;
        public int? DeliveryDetailId
        {
            get { return fDeliveryDetailId; }
            set { SetPropertyValue<int?>("DeliveryDetailId", ref fDeliveryDetailId, value); }
        }

        int? fPrepaymentVoucherId;
        public int? PrepaymentVoucherId
        {
            get { return fPrepaymentVoucherId; }
            set { SetPropertyValue<int?>("PrepaymentVoucherId", ref fPrepaymentVoucherId, value); }
        }

        int? fLiquidationVoucherId;
        public int? LiquidationVoucherId
        {
            get { return fLiquidationVoucherId; }
            set { SetPropertyValue<int?>("LiquidationVoucherId", ref fLiquidationVoucherId, value); }
        }

        int? fAP_VoucherId;
        public int? AP_VoucherId
        {
            get { return fAP_VoucherId; }
            set { SetPropertyValue<int?>("AP_VoucherId", ref fAP_VoucherId, value); }
        }

        DateTime fExpiryDate;
        public DateTime ExpiryDate
        {
            get { return fExpiryDate; }
            set { SetPropertyValue<DateTime>("ExpiryDate", ref fExpiryDate, value); }
        }

        int? fPurchaseRequestDetailId;
        public int? PurchaseRequestDetailId
        {
            get { return fPurchaseRequestDetailId; }
            set { SetPropertyValue<int?>("PurchaseRequestDetailId", ref fPurchaseRequestDetailId, value); }
        }

        int? fCostCenterId;
        public int? CostCenterId
        {
            get { return fCostCenterId; }
            set { SetPropertyValue<int?>("CostCenterId", ref fCostCenterId, value); }
        }



        public StockConversionInDetail(Session session) : base(session) { }
        public StockConversionInDetail() : base(new Session()) { }
        public override void AfterConstruction() { base.AfterConstruction(); }
    }


    public partial class StockConversionDetail : XPCustomObject
    {
        // Fields...
        private int _TransactionId;
        private decimal _RetailTotalCost;
        private decimal _InUnitCost;
        private Nullable<int> _InPackageId;
        private int? _InInventoryId;
        private int _StockConversionHeaderId;
        private int _StockConversionDetailId;
        private decimal _TotalCost;
        private decimal _OutUnitCost;
        private string _InUnitOfMeasure;
        private string _OutUnitOfMeasure;
        private DateTime _TransactionDate;
        private Nullable<int> _OutPackageId;
        private Nullable<int> _InStockId;
        private decimal _QuantityIn;
        private decimal _QuantityOut;
        private Nullable<int> _OutStockId;
        private int? _OutInventoryId;

        [Key(true)]
        public int StockConversionDetailId
        {
            get
            {
                return _StockConversionDetailId;
            }
            set
            {
                SetPropertyValue("StockConversionDetailId", ref _StockConversionDetailId, value);
            }
        }

        public int TransactionId
        {
            get
            {
                return _TransactionId;
            }
            set
            {
                SetPropertyValue("TransactionId", ref _TransactionId, value);
            }
        }

        public DateTime TransactionDate
        {
            get
            {
                return _TransactionDate;
            }
            set
            {
                SetPropertyValue("TransactionDate", ref _TransactionDate, value);
            }
        }
        public int StockConversionHeaderId
        {
            get
            {
                return _StockConversionHeaderId;
            }
            set
            {
                SetPropertyValue("StockConversionHeaderId", ref _StockConversionHeaderId, value);
            }
        }
        int? fStockMovementId;
        public int? StockMovementId
        {
            get { return fStockMovementId; }
            set { SetPropertyValue<int?>("StockMovementId", ref fStockMovementId, value); }
        }


        public decimal TotalCost
        {
            get
            {
                return _TotalCost;
            }
            set
            {
                SetPropertyValue("TotalCost", ref _TotalCost, value);
            }
        }
        public decimal UnitCost
        {
            get
            {
                return _OutUnitCost;
            }
            set
            {
                SetPropertyValue("UnitCost", ref _OutUnitCost, value);
            }
        }
        public decimal QuantityOut
        {
            get
            {
                return _QuantityOut;
            }
            set
            {
                SetPropertyValue("QuantityOut", ref _QuantityOut, value);
            }
        }

        public Nullable<int> StockId
        {
            get
            {
                return _OutStockId;
            }
            set
            {
                SetPropertyValue("StockId", ref _OutStockId, value);
            }
        }

        public Nullable<int> PackageId
        {
            get
            {
                return _OutPackageId;
            }
            set
            {
                SetPropertyValue("PackageId", ref _OutPackageId, value);
            }
        }
        public int? InventoryId
        {
            get
            {
                return _OutInventoryId;
            }
            set
            {
                SetPropertyValue("InventoryId", ref _OutInventoryId, value);
            }
        }

        public string UnitOfMeasure
        {
            get
            {
                return _OutUnitOfMeasure;
            }
            set
            {
                SetPropertyValue("UnitOfMeasure", ref _OutUnitOfMeasure, value);
            }
        }


        DateTime fExpiryDate;
        public DateTime ExpiryDate
        {
            get { return fExpiryDate; }
            set { SetPropertyValue<DateTime>("ExpiryDate", ref fExpiryDate, value); }
        }

        string fSerialNumbers;
        [Size(SizeAttribute.Unlimited)]
        public string SerialNumbers
        {
            get { return fSerialNumbers; }
            set { SetPropertyValue<string>("SerialNumbers", ref fSerialNumbers, value); }
        }

        bool fIsItemCancelled;
        public bool IsItemCancelled
        {
            get { return fIsItemCancelled; }
            set { SetPropertyValue<bool>("IsItemCancelled", ref fIsItemCancelled, value); }
        }

        public StockConversionDetail(Session session) : base(session) { }
        public StockConversionDetail() : base(new Session()) { }
        public override void AfterConstruction() { base.AfterConstruction(); }
    }

    public partial class StockBeginningBalanceDetail : XPCustomObject
    {
        private int _StockBeginningBalanceHeaderId;
        int fStockBeginningBalanceDetailId;
        [Key(true)]
        public int StockBeginningBalanceDetailId
        {
            get { return fStockBeginningBalanceDetailId; }
            set { SetPropertyValue<int>("StockBeginningBalanceDetailId", ref fStockBeginningBalanceDetailId, value); }
        }
        Nullable<int> fPackageId;


        public int StockBeginningBalanceHeaderId
        {
            get
            {
                return _StockBeginningBalanceHeaderId;
            }
            set
            {
                SetPropertyValue("StockBeginningBalanceHeaderId", ref _StockBeginningBalanceHeaderId, value);
            }
        }

        int? fStockMovementId;
        public int? StockMovementId
        {
            get { return fStockMovementId; }
            set { SetPropertyValue<int?>("StockMovementId", ref fStockMovementId, value); }
        }
        public Nullable<int> PackageId
        {
            get { return fPackageId; }
            set { SetPropertyValue<Nullable<int>>("PackageId", ref fPackageId, value); }
        }
        Nullable<int> fStockId;
        public Nullable<int> StockId
        {
            get { return fStockId; }
            set { SetPropertyValue<Nullable<int>>("StockId", ref fStockId, value); }
        }


        int? fStockMovementLedgerId;
        public int? StockMovementLedgerId
        {
            get { return fStockMovementLedgerId; }
            set { SetPropertyValue<int?>("StockMovementId", ref fStockMovementLedgerId, value); }
        }


        DateTime fReceiptDate;
        public DateTime ReceiptDate
        {
            get { return fReceiptDate; }
            set { SetPropertyValue<DateTime>("ReceiptDate", ref fReceiptDate, value); }
        }
        decimal fQuantityIn;
        public decimal QuantityIn
        {
            get { return fQuantityIn; }
            set { SetPropertyValue<decimal>("QuantityIn", ref fQuantityIn, value); }
        }
        string fUnitOfMeasure;
        [Size(10)]
        public string UnitOfMeasure
        {
            get { return fUnitOfMeasure; }
            set { SetPropertyValue<string>("UnitOfMeasure", ref fUnitOfMeasure, value); }
        }
        decimal fUnitCost;
        public decimal UnitCost
        {
            get { return fUnitCost; }
            set { SetPropertyValue<decimal>("UnitCost", ref fUnitCost, value); }
        }
        decimal fTotalCost;
        public decimal TotalCost
        {
            get { return fTotalCost; }
            set { SetPropertyValue<decimal>("TotalCost", ref fTotalCost, value); }
        }
        int? fInventoryId;
        public int? InventoryId
        {
            get { return fInventoryId; }
            set { SetPropertyValue<int?>("InventoryId", ref fInventoryId, value); }
        }

        int? fPurchaseOrderStockId;     
        public int? PurchaseOrderStockId
        {
            get { return fPurchaseOrderStockId; }
            set { SetPropertyValue<int?>("PurchaseOrderStockId", ref fPurchaseOrderStockId, value); }
        }

        string fSerialNumbers;
        [Size(SizeAttribute.Unlimited)]
        public string SerialNumbers
        {
            get { return fSerialNumbers; }
            set { SetPropertyValue<string>("SerialNumbers", ref fSerialNumbers, value); }
        }

        public StockBeginningBalanceDetail(Session session) : base(session) { }
        public StockBeginningBalanceDetail() : base(new Session()) { }
        public override void AfterConstruction() { base.AfterConstruction(); }
    }

    public partial class StockBeginningBalanceHeader : XPCustomObject
    {

        int fStockBeginningBalanceHeaderId;
        [Key(true)]
        public int StockBeginningBalanceHeaderId
        {
            get { return fStockBeginningBalanceHeaderId; }
            set { SetPropertyValue<int>("StockBeginningBalanceHeaderId", ref fStockBeginningBalanceHeaderId, value); }
        }
        int fDocumentId;
        public int DocumentId
        {
            get { return fDocumentId; }
            set { SetPropertyValue<int>("DocumentId", ref fDocumentId, value); }
        }

        int? fBranchId;
        public int? BranchId
        {
            get { return fBranchId; }
            set { SetPropertyValue<int?>("BranchId", ref fBranchId, value); }
        }

        int? fContactId;
        public int? ContactId
        {
            get { return fContactId; }
            set { SetPropertyValue<int?>("ContactId", ref fContactId, value); }
        }
        int? fCustomerId;
        public int? CustomerId
        {
            get { return fCustomerId; }
            set { SetPropertyValue<int?>("CustomerId", ref fCustomerId, value); }
        }
        int? fPersonnelId;
        public int? PersonnelId
        {
            get { return fPersonnelId; }
            set { SetPropertyValue<int?>("PersonnelId", ref fPersonnelId, value); }
        }
        int? fMemberId;
        public int? MemberId
        {
            get { return fMemberId; }
            set { SetPropertyValue<int?>("MemberId", ref fMemberId, value); }
        }

        int? fSubsidiaryAccountId;
        public int? SubsidiaryAccountId
        {
            get { return fSubsidiaryAccountId; }
            set { SetPropertyValue<int?>("SubsidiaryAccountId", ref fSubsidiaryAccountId, value); }
        }

        int? fDepartmentId;
        public int? DepartmentId
        {
            get { return fDepartmentId; }
            set { SetPropertyValue<int?>("DepartmentId", ref fDepartmentId, value); }
        }

        int? fDivisionId;
        public int? DivisionId
        {
            get { return fDivisionId; }
            set { SetPropertyValue<int?>("DivisionId", ref fDivisionId, value); }
        }
        int? fSectionId;
        public int? SectionId
        {
            get { return fSectionId; }
            set { SetPropertyValue<int?>("SectionId", ref fSectionId, value); }
        }


        string fReferenceDoc;
        [Size(25)]
        public string ReferenceDoc
        {
            get { return fReferenceDoc; }
            set { SetPropertyValue<string>("ReferenceDoc", ref fReferenceDoc, value); }
        }
        DateTime fTransactionDate;
        public DateTime TransactionDate
        {
            get { return fTransactionDate; }
            set { SetPropertyValue<DateTime>("TransactionDate", ref fTransactionDate, value); }
        }


        int? fTransactionId;
        public int? TransactionId
        {
            get { return fTransactionId; }
            set { SetPropertyValue<int?>("TransactionId", ref fTransactionId, value); }
        }


        Nullable<int> fProviderId;
        public Nullable<int> ProviderId
        {
            get { return fProviderId; }
            set { SetPropertyValue<Nullable<int>>("ProviderId", ref fProviderId, value); }
        }

        int fStockReceivedBy;
        public int StockReceivedBy
        {
            get { return fStockReceivedBy; }
            set { SetPropertyValue<int>("StockReceivedBy", ref fStockReceivedBy, value); }
        }
        bool fIsConsignment;
        public bool IsConsignment
        {
            get { return fIsConsignment; }
            set { SetPropertyValue<bool>("IsConsignment", ref fIsConsignment, value); }
        }
        decimal fTotalCost;
        public decimal TotalCost
        {
            get { return fTotalCost; }
            set { SetPropertyValue<decimal>("TotalCost", ref fTotalCost, value); }
        }
        bool fIsCancelled;
        public bool IsCancelled
        {
            get { return fIsCancelled; }
            set { SetPropertyValue<bool>("IsCancelled", ref fIsCancelled, value); }
        }


        int? fHostBranchId;
        public int? HostBranchId
        {
            get { return fHostBranchId; }
            set { SetPropertyValue<int?>("HostBranchId", ref fHostBranchId, value); }
        }
        public StockBeginningBalanceHeader(Session session) : base(session) { }
        public StockBeginningBalanceHeader() : base(new Session()) { }
        public override void AfterConstruction() { base.AfterConstruction(); }
    }

    public partial class Branch : XPCustomObject
    {


        private int _CompanyId;
        public int CompanyId
        {
            get
            {
                return _CompanyId;
            }
            set
            {
                SetPropertyValue("CompanyId", ref _CompanyId, value);
            }
        }
        int fBranchId;
        [Key(true)]
        public int BranchId
        {
            get { return fBranchId; }
            set { SetPropertyValue<int>("BranchId", ref fBranchId, value); }
        }
        string fBranchCode;
        [Size(50)]
        public string BranchCode
        {
            get { return fBranchCode; }
            set { SetPropertyValue<string>("BranchCode", ref fBranchCode, value); }
        }

        string fOfficeCode;
        [Size(10)]
        public string OfficeCode
        {
            get { return fOfficeCode; }
            set { SetPropertyValue<string>("OfficeCode", ref fOfficeCode, value); }
        }

        string fBranchName;
        [Size(100)]
        public string BranchName
        {
            get { return fBranchName; }
            set { SetPropertyValue<string>("BranchName", ref fBranchName, value); }
        }
        string fBranchAddress;
        [Size(255)]
        public string BranchAddress
        {
            get { return fBranchAddress; }
            set { SetPropertyValue<string>("BranchAddress", ref fBranchAddress, value); }
        }
        string fContactPersonName;
        [Size(50)]
        public string ContactPersonName
        {
            get { return fContactPersonName; }
            set { SetPropertyValue<string>("ContactPersonName", ref fContactPersonName, value); }
        }
        string fContactPersonTitle;
        [Size(50)]
        public string ContactPersonTitle
        {
            get { return fContactPersonTitle; }
            set { SetPropertyValue<string>("ContactPersonTitle", ref fContactPersonTitle, value); }
        }
        int fContactInfoId;
        public int ContactInfoId
        {
            get { return fContactInfoId; }
            set { SetPropertyValue<int>("ContactInfoId", ref fContactInfoId, value); }
        }
        int fBranchContactInfoId;
        public int BranchContactInfoId
        {
            get { return fBranchContactInfoId; }
            set { SetPropertyValue<int>("BranchContactInfoId", ref fBranchContactInfoId, value); }
        }


        private int _WarehouseId;
        public int WarehouseId
        {
            get
            {
                return _WarehouseId;
            }
            set
            {
                SetPropertyValue("WarehouseId", ref _WarehouseId, value);
            }
        }


        private int? _CashRegisterId;
        public int? CashRegisterId
        {
            get
            {
                return _CashRegisterId;
            }
            set
            {
                SetPropertyValue("CashRegisterId", ref _CashRegisterId, value);
            }
        }

        int? fDefaultCustomerId;
        public int? DefaultCustomerId
        {
            get { return fDefaultCustomerId; }
            set { SetPropertyValue<int?>("DefaultCustomerId", ref fDefaultCustomerId, value); }
        }



        int fLastBranchLedgerId;

        public int LastBranchLedgerId
        {
            get { return fLastBranchLedgerId; }
            set { SetPropertyValue<int>("LastBranchLedgerId", ref fLastBranchLedgerId, value); }
        }


        bool fIsAllowSpecialPrice;
        public bool IsAllowSpecialPrice
        {
            get { return fIsAllowSpecialPrice; }
            set { SetPropertyValue<bool>("IsAllowSpecialPrice", ref fIsAllowSpecialPrice, value); }
        }

        bool fIsDealer;
        public bool IsDealer
        {
            get { return fIsDealer; }
            set { SetPropertyValue<bool>(nameof(IsDealer), ref fIsDealer, value); }
        }

        string fAllowedPersonnelIds;
        public string AllowedPersonnelIds
        {
            get { return fAllowedPersonnelIds; }
            set { SetPropertyValue<string>("AllowedPersonnelIds", ref fAllowedPersonnelIds, value); }
        }


        int? fBranchHeadPersonnelId;
        public int? BranchHeadPersonnelId
        {
            get { return fBranchHeadPersonnelId; }
            set { SetPropertyValue<int?>("BranchHeadPersonnelId", ref fBranchHeadPersonnelId, value); }
        }

        bool fIsActive;
        public bool IsActive
        {
            get { return fIsActive; }
            set { SetPropertyValue<bool>("IsActive", ref fIsActive, value); }
        }

        public Branch(Session session) : base(session) { }
        public Branch() : base(new Session()) { }
        public override void AfterConstruction() { base.AfterConstruction(); }

    }

    public partial class BranchDocumentCounter : XPCustomObject
    {

        private string _LastDocReference;
        int fBranchDocumenTypeId;
        [Key(true)]
        public int BranchDocumenTypeId
        {
            get { return fBranchDocumenTypeId; }
            set { SetPropertyValue<int>("BranchDocumenTypeId", ref fBranchDocumenTypeId, value); }
        }

        int fBranchId;
        public int BranchId
        {
            get { return fBranchId; }
            set { SetPropertyValue<int>("BranchId", ref fBranchId, value); }
        }


        string fDocCode;
        [Size(10)]
        public string DocCode
        {
            get { return fDocCode; }
            set { SetPropertyValue<string>("DocCode", ref fDocCode, value); }
        }

        string fPrefix;
        [Size(1)]
        public string Prefix
        {
            get { return fPrefix; }
            set { SetPropertyValue<string>("Prefix", ref fPrefix, value); }
        }
        int fLastSeries;
        public int LastSeries
        {
            get { return fLastSeries; }
            set { SetPropertyValue<int>("LastSeries", ref fLastSeries, value); }
        }
        int fStartSeries;
        public int StartSeries
        {
            get { return fStartSeries; }
            set { SetPropertyValue<int>("StartSeries", ref fStartSeries, value); }
        }
        int fEndSeries;
        public int EndSeries
        {
            get { return fEndSeries; }
            set { SetPropertyValue<int>("EndSeries", ref fEndSeries, value); }
        }
        byte fNumDigits;
        public byte NumDigits
        {
            get { return fNumDigits; }
            set { SetPropertyValue<byte>("NumDigits", ref fNumDigits, value); }
        }

        [Size(15)]
        public string LastDocReference
        {
            get
            {
                return _LastDocReference;
            }
            set
            {
                SetPropertyValue("LastDocReference", ref _LastDocReference, value);
            }
        }

        //int fCompanyId;
        //public int CompanyId
        //{
        //    get { return fCompanyId; }
        //    set { SetPropertyValue<int>("CompanyId", ref fCompanyId, value); }
        //}


        // Fields...
        private bool _IsAutoIncrementDocReference;
        public bool IsAutoIncrementDocReference
        {
            get
            {
                return _IsAutoIncrementDocReference;
            }
            set
            {
                SetPropertyValue("IsAutoIncrementDocReference", ref _IsAutoIncrementDocReference, value);
            }
        }



        bool fIsActive;
        public bool IsActive
        {
            get { return fIsActive; }
            set { SetPropertyValue<bool>("IsActive", ref fIsActive, value); }
        }

        string fDocumentTemplateFileName;
        [Size(255)]
        public string DocumentTemplateFileName
        {
            get { return fDocumentTemplateFileName; }
            set { SetPropertyValue<string>("DocumentTemplateFileName", ref fDocumentTemplateFileName, value); }
        }


        public BranchDocumentCounter(Session session) : base(session) { }
        public BranchDocumentCounter() : base(new Session()) { }
        public override void AfterConstruction() { base.AfterConstruction(); }

    }

    public partial class CheckWithNoVoucher : XPCustomObject
    {
        private DateTime _DateCredited;
        private int _BankSeqNo;
        private int _VoucherDetailId;
        int fCheckRegisterId;
        [Key(true)]
        public int CheckRegisterId
        {
            get { return fCheckRegisterId; }
            set { SetPropertyValue<int>("CheckRegisterId", ref fCheckRegisterId, value); }
        }
        int fVoucherId;
        public int VoucherId
        {
            get { return fVoucherId; }
            set { SetPropertyValue<int>("VoucherId", ref fVoucherId, value); }
        }


        public int VoucherDetailId
        {
            get
            {
                return _VoucherDetailId;
            }
            set
            {
                SetPropertyValue("VoucherDetailId", ref _VoucherDetailId, value);
            }
        }

        string fPayingBank;
        [Size(50)]
        public string PayingBank
        {
            get { return fPayingBank; }
            set { SetPropertyValue<string>("PayingBank", ref fPayingBank, value); }
        }
        string fCheckNumber;
        [Size(10)]
        public string CheckNumber
        {
            get { return fCheckNumber; }
            set { SetPropertyValue<string>("CheckNumber", ref fCheckNumber, value); }
        }
        string fVoucherNumber;
        [Size(10)]
        public string VoucherNumber
        {
            get { return fVoucherNumber; }
            set { SetPropertyValue<string>("VoucherNumber", ref fVoucherNumber, value); }
        }
        DateTime fTransactionDate;
        public DateTime TransactionDate
        {
            get { return fTransactionDate; }
            set { SetPropertyValue<DateTime>("TransactionDate", ref fTransactionDate, value); }
        }
        string fPayee;
        [Size(50)]
        public string Payee
        {
            get { return fPayee; }
            set { SetPropertyValue<string>("Payee", ref fPayee, value); }
        }
        DateTime fCheckDate;
        public DateTime CheckDate
        {
            get { return fCheckDate; }
            set { SetPropertyValue<DateTime>("CheckDate", ref fCheckDate, value); }
        }
        decimal fCheckAmount;
        public decimal CheckAmount
        {
            get { return fCheckAmount; }
            set { SetPropertyValue<decimal>("CheckAmount", ref fCheckAmount, value); }
        }
        Nullable<int> fContacId;
        public Nullable<int> ContacId
        {
            get { return fContacId; }
            set { SetPropertyValue<Nullable<int>>("ContacId", ref fContacId, value); }
        }
        Nullable<int> fProviderId;
        public Nullable<int> ProviderId
        {
            get { return fProviderId; }
            set { SetPropertyValue<Nullable<int>>("ProviderId", ref fProviderId, value); }
        }
        Nullable<int> fCustomerId;
        public Nullable<int> CustomerId
        {
            get { return fCustomerId; }
            set { SetPropertyValue<Nullable<int>>("CustomerId", ref fCustomerId, value); }
        }
        Nullable<int> fPersonnelId;
        public Nullable<int> PersonnelId
        {
            get { return fPersonnelId; }
            set { SetPropertyValue<Nullable<int>>("PersonnelId", ref fPersonnelId, value); }
        }
        int fBankId;
        public int BankId
        {
            get { return fBankId; }
            set { SetPropertyValue<int>("BankId", ref fBankId, value); }
        }
        bool fIsPaid;
        public bool IsPaid
        {
            get { return fIsPaid; }
            set { SetPropertyValue<bool>("IsPaid", ref fIsPaid, value); }
        }
        bool fIsCancelled;
        public bool IsCancelled
        {
            get { return fIsCancelled; }
            set { SetPropertyValue<bool>("IsCancelled", ref fIsCancelled, value); }
        }

        public int BankSeqNo
        {
            get
            {
                return _BankSeqNo;
            }
            set
            {
                SetPropertyValue("BankSeqNo", ref _BankSeqNo, value);
            }
        }


        public DateTime DateCredited
        {
            get
            {
                return _DateCredited;
            }
            set
            {
                SetPropertyValue("DateCredited", ref _DateCredited, value);
            }
        }


        public CheckWithNoVoucher(Session session) : base(session) { }
        public CheckWithNoVoucher() : base(new Session()) { }
        public override void AfterConstruction() { base.AfterConstruction(); }




    }

    public partial class CompanyDocument : XPCustomObject
    {
        int fCompanyDocumentId;
        [Key(true)]
        public int CompanyDocumentId
        {
            get { return fCompanyDocumentId; }
            set { SetPropertyValue<int>("CompanyDocumentId", ref fCompanyDocumentId, value); }
        }
        string fDocumentTitle;
        [Size(50)]
        public string DocumentTitle
        {
            get { return fDocumentTitle; }
            set { SetPropertyValue<string>("DocumentTitle", ref fDocumentTitle, value); }
        }
        bool fIsActive;
        public bool IsActive
        {
            get { return fIsActive; }
            set { SetPropertyValue<bool>("IsActive", ref fIsActive, value); }
        }
        int fStartSeries;
        public int StartSeries
        {
            get { return fStartSeries; }
            set { SetPropertyValue<int>("StartSeries", ref fStartSeries, value); }
        }
        int fEndSeries;
        public int EndSeries
        {
            get { return fEndSeries; }
            set { SetPropertyValue<int>("EndSeries", ref fEndSeries, value); }
        }
        byte fNumDigits;
        public byte NumDigits
        {
            get { return fNumDigits; }
            set { SetPropertyValue<byte>("NumDigits", ref fNumDigits, value); }
        }
        //public struct CompoundKey1Struct
        //{
        //    [Persistent("CompanyId")]
        //    public int CompanyId { get; set; }
        //    [Size(10)]
        //    [Persistent("DocCode")]
        //    public string DocCode { get; set; }
        //}
        //[Indexed(Name = @"PK_CompanyDocument", Unique = true)]
        //[Key, Persistent]
        //public CompoundKey1Struct CompoundKey1;

        public CompanyDocument() : base(new Session()) { }
        public CompanyDocument(Session session) : base(session) { }
        public override void AfterConstruction() { base.AfterConstruction(); }


    }

    public partial class Formulation : XPCustomObject
    {

        int fFormulationId;
        [Key(true)]
        public int FormulationId
        {
            get { return fFormulationId; }
            set { SetPropertyValue<int>("FormulationId", ref fFormulationId, value); }
        }
        DateTime fTransactionDate;
        public DateTime TransactionDate
        {
            get { return fTransactionDate; }
            set { SetPropertyValue<DateTime>("TransactionDate", ref fTransactionDate, value); }
        }
        int fTransactedBy;
        public int TransactedBy
        {
            get { return fTransactedBy; }
            set { SetPropertyValue<int>("TransactedBy", ref fTransactedBy, value); }
        }
        int fDocumentId;
        public int DocumentId
        {
            get { return fDocumentId; }
            set { SetPropertyValue<int>("DocumentId", ref fDocumentId, value); }
        }
        string fRemarks;
        public string Remarks
        {
            get { return fRemarks; }
            set { SetPropertyValue<string>("Remarks", ref fRemarks, value); }
        }
        int? fTransactionId;
        public int? TransactionId
        {
            get { return fTransactionId; }
            set { SetPropertyValue<int?>("TransactionId", ref fTransactionId, value); }
        }

        int fStockId;
        public int StockId
        {
            get { return fStockId; }
            set { SetPropertyValue<int>("StockId", ref fStockId, value); }
        }

        bool fIsActive;
        public bool IsActive
        {
            get { return fIsActive; }
            set { SetPropertyValue<bool>("IsActive", ref fIsActive, value); }
        }

        public Formulation() : base(new Session()) { }
        public Formulation(Session session) : base(session) { }
        public override void AfterConstruction() { base.AfterConstruction(); }
    }

    public partial class FormulationDetail : XPCustomObject
    {
        int fFormulationDetailId;
        [Key(true)]
        public int FormulationDetailId
        {
            get { return fFormulationDetailId; }
            set { SetPropertyValue<int>("FormulationDetailId", ref fFormulationDetailId, value); }
        }

        int fStockId;
        public int StockId
        {
            get { return fStockId; }
            set { SetPropertyValue<int>("StockId", ref fStockId, value); }
        }

        int fStockInventoryId;
        public int StockInventoryId
        {
            get { return fStockInventoryId; }
            set { SetPropertyValue<int>("StockInventoryId", ref fStockInventoryId, value); }
        }
        decimal fComposition;
        public decimal Composition
        {
            get { return fComposition; }
            set { SetPropertyValue<decimal>("Composition", ref fComposition, value); }
        }
        bool fIsActive;
        public bool IsActive
        {
            get { return fIsActive; }
            set { SetPropertyValue<bool>("IsActive", ref fIsActive, value); }
        }
        int fFormulationId;
        public int FormulationId
        {
            get { return fFormulationId; }
            set { SetPropertyValue<int>("FormulationId", ref fFormulationId, value); }
        }

        public FormulationDetail() : base(new Session()) { }
        public FormulationDetail(Session session) : base(session) { }
        public override void AfterConstruction() { base.AfterConstruction(); }
    }
    public partial class OrderExInclusion : XPCustomObject
    {
        int fStockId;
        public int StockId
        {
            get { return fStockId; }
            set { SetPropertyValue<int>("StockId", ref fStockId, value); }
        }

        int fStockInventoryId;
        public int StockInventoryId
        {
            get { return fStockInventoryId; }
            set { SetPropertyValue<int>("StockInventoryId", ref fStockInventoryId, value); }
        }
        decimal fQuantity;
        public decimal Quantity
        {
            get { return fQuantity; }
            set { SetPropertyValue<decimal>("Quantity", ref fQuantity, value); }
        }
        decimal fUnitPrice;
        public decimal UnitPrice
        {
            get { return fUnitPrice; }
            set { SetPropertyValue<decimal>("UnitPrice", ref fUnitPrice, value); }
        }
        decimal fTotalPrice;
        public decimal TotalPrice
        {
            get { return fTotalPrice; }
            set { SetPropertyValue<decimal>("TotalPrice", ref fTotalPrice, value); }
        }
        int fSalesHeaderId;
        public int SalesHeaderId
        {
            get { return fSalesHeaderId; }
            set { SetPropertyValue<int>("SalesHeaderId", ref fSalesHeaderId, value); }
        }
        int fSalesOrderId;
        public int SalesOrderId
        {
            get { return fSalesOrderId; }
            set { SetPropertyValue<int>("SalesOrderId", ref fSalesOrderId, value); }
        }
        string fDescription;
        public string Description
        {
            get { return fDescription; }
            set { SetPropertyValue<string>("Description", ref fDescription, value); }
        }
        int fOrderExInclusionId;
        [Key(true)]
        public int OrderExInclusionId
        {
            get { return fOrderExInclusionId; }
            set { SetPropertyValue<int>("OrderExInclusionId", ref fOrderExInclusionId, value); }
        }

        decimal fUnitCost;
        public decimal UnitCost
        {
            get { return fUnitCost; }
            set { SetPropertyValue<decimal>("UnitCost", ref fUnitCost, value); }
        }
        decimal fTotalCost;
        public decimal TotalCost
        {
            get { return fTotalCost; }
            set { SetPropertyValue<decimal>("TotalCost", ref fTotalCost, value); }
        }
        decimal fMargin;
        public decimal Margin
        {
            get { return fMargin; }
            set { SetPropertyValue<decimal>("Margin", ref fMargin, value); }
        }
        bool fItemIsCancelled;
        public bool ItemIsCancelled
        {
            get { return fItemIsCancelled; }
            set { SetPropertyValue<bool>("ItemIsCancelled", ref fItemIsCancelled, value); }
        }
        decimal fDiscount;
        public decimal Discount
        {
            get { return fDiscount; }
            set { SetPropertyValue<decimal>("Discount", ref fDiscount, value); }
        }

        int? fStockMovementId;
        public int? StockMovementId
        {
            get { return fStockMovementId; }
            set { SetPropertyValue<int?>("StockMovementId", ref fStockMovementId, value); }
        }

        public OrderExInclusion() : base(new Session()) { }
        public OrderExInclusion(Session session) : base(session) { }
        public override void AfterConstruction() { base.AfterConstruction(); }

    }


    public partial class ExInclusion : XPCustomObject
    {
        int fExInclusionId;
        [Key(true)]
        public int ExInclusionId
        {
            get { return fExInclusionId; }
            set { SetPropertyValue<int>("ExInclusionId", ref fExInclusionId, value); }
        }
        int? fStockClassId;
        public int? StockClassId
        {
            get { return fStockClassId; }
            set { SetPropertyValue<int?>("StockClassId", ref fStockClassId, value); }
        }
        int? fStockCategoryId;
        public int? StockCategoryId
        {
            get { return fStockCategoryId; }
            set { SetPropertyValue<int?>("StockCategoryId", ref fStockCategoryId, value); }
        }
        int? fStockInventoryId;
        public int? StockInventoryId
        {
            get { return fStockInventoryId; }
            set { SetPropertyValue<int?>("StockInventoryId", ref fStockInventoryId, value); }
        }
        int? fStockId;
        public int? StockId
        {
            get { return fStockId; }
            set { SetPropertyValue<int?>("StockId", ref fStockId, value); }
        }

        public ExInclusion() : base(new Session()) { }
        public ExInclusion(Session session) : base(session) { }
        public override void AfterConstruction() { base.AfterConstruction(); }

    }


    public partial class BranchLedger : XPCustomObject
    {
        int fBranchLedgerId;
        [Key(true)]
        public int BranchLedgerId
        {
            get { return fBranchLedgerId; }
            set { SetPropertyValue<int>("BranchLedgerId", ref fBranchLedgerId, value); }
        }
        int fDocumentId;
        public int DocumentId
        {
            get { return fDocumentId; }
            set { SetPropertyValue<int>("DocumentId", ref fDocumentId, value); }
        }
        int fBranchId;
        public int BranchId
        {
            get { return fBranchId; }
            set { SetPropertyValue<int>("BranchId", ref fBranchId, value); }
        }
        DateTime fTransactionDate;
        public DateTime TransactionDate
        {
            get { return fTransactionDate; }
            set { SetPropertyValue<DateTime>("TransactionDate", ref fTransactionDate, value); }
        }
        decimal fPreviousBalance;
        public decimal PreviousBalance
        {
            get { return fPreviousBalance; }
            set { SetPropertyValue<decimal>("PreviousBalance", ref fPreviousBalance, value); }
        }
        decimal fDebit;
        public decimal Debit
        {
            get { return fDebit; }
            set { SetPropertyValue<decimal>("Debit", ref fDebit, value); }
        }
        decimal fCredit;
        public decimal Credit
        {
            get { return fCredit; }
            set { SetPropertyValue<decimal>("Credit", ref fCredit, value); }
        }
        decimal fCurrentBalance;
        public decimal CurrentBalance
        {
            get { return fCurrentBalance; }
            set { SetPropertyValue<decimal>("CurrentBalance", ref fCurrentBalance, value); }
        }
        string fDocReference;
        public string DocReference
        {
            get { return fDocReference; }
            set { SetPropertyValue<string>("DocReference", ref fDocReference, value); }
        }
        int fPostedBy;
        public int PostedBy
        {
            get { return fPostedBy; }
            set { SetPropertyValue<int>("PostedBy", ref fPostedBy, value); }
        }
        DateTime fPosted;
        public DateTime Posted
        {
            get { return fPosted; }
            set { SetPropertyValue<DateTime>("Posted", ref fPosted, value); }
        }
        string fRemarks;
        [Size(SizeAttribute.Unlimited)]
        public string Remarks
        {
            get { return fRemarks; }
            set { SetPropertyValue<string>("Remarks", ref fRemarks, value); }
        }
        int fLastBranchLedgerId;
        public int LastBranchLedgerId
        {
            get { return fLastBranchLedgerId; }
            set { SetPropertyValue<int>("LastBranchLedgerId", ref fLastBranchLedgerId, value); }
        }
        int fAccountId;
        public int AccountId
        {
            get { return fAccountId; }
            set { SetPropertyValue<int>("AccountId", ref fAccountId, value); }
        }
        int? fVoucherDetailId;
        public int? VoucherDetailId
        {
            get { return fVoucherDetailId; }
            set { SetPropertyValue<int?>("VoucherDetailId", ref fVoucherDetailId, value); }
        }

        bool fIsArchived;
        public bool IsArchived
        {
            get { return fIsArchived; }
            set { SetPropertyValue<bool>("IsArchived", ref fIsArchived, value); }
        }

        int? fHostBranchId;
        public int? HostBranchId
        {
            get { return fHostBranchId; }
            set { SetPropertyValue<int?>("HostBranchId", ref fHostBranchId, value); }
        }

        public BranchLedger() : base(new Session()) { }
        public BranchLedger(Session session) : base(session) { }
        public override void AfterConstruction() { base.AfterConstruction(); }
    }


    public partial class BranchSubsidiaryAccount : XPCustomObject
    {
        int fBranchSubsidiaryAccountId;
        [Key(true)]
        public int BranchSubsidiaryAccountId
        {
            get { return fBranchSubsidiaryAccountId; }
            set { SetPropertyValue<int>("BranchSubsidiaryAccountId", ref fBranchSubsidiaryAccountId, value); }
        }
        int fAccountId;
        public int AccountId
        {
            get { return fAccountId; }
            set { SetPropertyValue<int>("AccountId", ref fAccountId, value); }
        }
        int fBranchId;
        public int BranchId
        {
            get { return fBranchId; }
            set { SetPropertyValue<int>("BranchId", ref fBranchId, value); }
        }
        int fBranchLedgerId;
        public int BranchLedgerId
        {
            get { return fBranchLedgerId; }
            set { SetPropertyValue<int>("BranchLedgerId", ref fBranchLedgerId, value); }
        }




        public BranchSubsidiaryAccount() : base(new Session()) { }
        public BranchSubsidiaryAccount(Session session) : base(session) { }
        public override void AfterConstruction() { base.AfterConstruction(); }

    }
    public partial class Semaphore : XPCustomObject
    {
        int fSemaphoreID;
        [Key(true)]
        public int SemaphoreID
        {
            get { return fSemaphoreID; }
            set { SetPropertyValue<int>("SemaphoreID", ref fSemaphoreID, value); }
        }

        string fDatabase;
        [Size(50)]
        public string Database
        {
            get { return fDatabase; }
            set { SetPropertyValue<string>("Database", ref fDatabase, value); }
        }
        string fIP_Address;
        [Size(15)]
        public string IP_Address
        {
            get { return fIP_Address; }
            set { SetPropertyValue<string>("IP_Address", ref fIP_Address, value); }
        }

        string fMAC_Address;
        [Size(17)]
        public string MAC_Address
        {
            get { return fMAC_Address; }
            set { SetPropertyValue<string>("MAC_Address", ref fMAC_Address, value); }
        }


        string fDescription;
        [Size(30)]
        public string Description
        {
            get { return fDescription; }
            set { SetPropertyValue<string>("Description", ref fDescription, value); }
        }

        string fUsername;
        [Size(50)]
        public string Username
        {
            get { return fUsername; }
            set { SetPropertyValue<string>("Username", ref fUsername, value); }
        }

        DateTime fTimeStarted;
        public DateTime TimeStarted
        {
            get { return fTimeStarted; }
            set { SetPropertyValue<DateTime>("TimeStarted", ref fTimeStarted, value); }
        }

        DateTime fTimeFinished;
        public DateTime TimeFinished
        {
            get { return fTimeFinished; }
            set { SetPropertyValue<DateTime>("TimeFinished", ref fTimeFinished, value); }
        }

        bool fIsFree;
        public bool IsFree
        {
            get { return fIsFree; }
            set { SetPropertyValue<bool>("IsFree", ref fIsFree, value); }
        }

        public Semaphore(Session session) : base(session) { }
        public Semaphore() : base(new Session()) { }
        public override void AfterConstruction() { base.AfterConstruction(); }
    }


    /*
    public class LedgerBase<T> : XPCustomObject
    {
        private int? _AccountId;
         private string _Remarks;
       
        int fDocumentId;
        public int DocumentId
        {
            get { return fDocumentId; }
            set { SetPropertyValue<int>("DocumentId", ref fDocumentId, value); }
        }

     
        DateTime fTransactionDate;
        public DateTime TransactionDate
        {
            get { return fTransactionDate; }
            set { SetPropertyValue<DateTime>("TransactionDate", ref fTransactionDate, value); }
        }

        public int? AccountId
        {
            get { return _AccountId; }
            set { SetPropertyValue("AccountId", ref _AccountId, value); }
        }

        decimal fPreviousBalance;
        public decimal PreviousBalance
        {
            get { return fPreviousBalance; }
            set { SetPropertyValue<decimal>("PreviousBalance", ref fPreviousBalance, value); }
        }

        decimal fDebit;
        public decimal Debit
        {
            get { return fDebit; }
            set { SetPropertyValue<decimal>("Debit", ref fDebit, value); }
        }

        decimal fCredit;
        public decimal Credit
        {
            get { return fCredit; }
            set { SetPropertyValue<decimal>("Credit", ref fCredit, value); }
        }

        decimal fCurrentBalance;
        public decimal CurrentBalance
        {
            get { return fCurrentBalance; }
            set { SetPropertyValue<decimal>("CurrentBalance", ref fCurrentBalance, value); }
        }

        string fDocReference;
        [Size(50)]
        public string DocReference
        {
            get { return fDocReference; }
            set { SetPropertyValue<string>("DocReference", ref fDocReference, value); }
        }

        int fPostedBy;
        public int PostedBy
        {
            get { return fPostedBy; }
            set { SetPropertyValue<int>("PostedBy", ref fPostedBy, value); }
        }

        DateTime fPosted;
        public DateTime Posted
        {
            get { return fPosted; }
            set { SetPropertyValue<DateTime>("Posted", ref fPosted, value); }
        }

        [Size(SizeAttribute.Unlimited)]
        public string Remarks
        {
            get { return _Remarks; }
            set { SetPropertyValue("Remarks", ref _Remarks, value); }
        }

      
        int? fVoucherDetailId;
        public int? VoucherDetailId
        {
            get { return fVoucherDetailId; }
            set { SetPropertyValue<int?>("VoucherDetailId", ref fVoucherDetailId, value); }
        }

        bool fIsArchived;
        public bool IsArchived
        {
            get { return fIsArchived; }
            set { SetPropertyValue<bool>("IsArchived", ref fIsArchived, value); }
        }

        int? fHostBranchId;
        public int? HostBranchId
        {
            get { return fHostBranchId; }
            set { SetPropertyValue<int?>("HostBranchId", ref fHostBranchId, value); }
        }

         }

    */
}

