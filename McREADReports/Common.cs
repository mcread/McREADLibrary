using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DevExpress.Xpo.DB;
using Enterprise.Types.GeneratedTypes.XPO;

namespace Enterprise.Reports
{
    public static class Globals
    {
        // Fields...
        //private static bool _IsCustomerChecked;


        static Enterprise.Types.Generated.XPO.Timekeeping.TimekeepingSession activeTimekeepingSession;
        static bool isAutoUpdateBiometricUserUponTimeDataDownlo;
        static bool isFrontEndForFood;
        static decimal vAT_OutputRate;
        static decimal vAT_InputRate;
        static bool isUseContact;
        static bool isUseBranch;
        static bool isUseMember;
        static bool isUseSubsidiary;
        static string pO_Filename;
        static string cV_Filename;
        private static bool isApprovalByAmountAllowed;
        private static int numberOfApprovalForCV;
        private static int _CustomerIdSelected;
        private static bool _IsPrintEpsonOnly;
        private static bool _IsAdmin;
        private static Branch _DefaultBranch;
        private static Company _DefaultCompany;
        private static CompanyAccountingSetup _CompanyAccountSetup;
        private static Personnel _LoggedPersonnel;



        #region "DatabaseSettings"

        static IDataStore DataStore; // = XpoDefault.GetConnectionProvider(sqlLocalConnection, AutoCreateOption.DatabaseAndSchema);
        static IObjectLayer ObjectLayer;

        public static string ServerName
        {
            get;
            set;
        }

        public static string DatabaseName
        {
            get;
            set;
        }

        public static string DBUserName
        {
            get;
            set;
        }
        public static string DBPassword
        {
            get;
            set;
        }

        public static bool IsTrustServerCertificate
        {
            get;
            set;
        }

        public static bool IsEncryptConnection
        {
            get;
            set;
        }

        public static int DatabaseConnectionTimeout
        {
            get;
            set;
        }

        public static bool IsEmailError
        {
            get;
            set;
        }

        public static string ReportSourceFolder
        {
            get;
            set;
        }
        public static string ReportOutputFolder
        {
            get;
            set;
        }

        public static string EmailSaveFolder
        {
            get;
            set;
        }


        public static string PMSUpdatesFolder
        {
            get;
            set;
        }


        public static string DefaultLayoutConfigFolder
        {
            get;
            set;
        }


        public static string PMSInboxEmailAddress
        {
            get;
            set;
        }
        public static string PersonnelPhotoURL
        {
            get;
            set;
        }

        public static string BackgroundImagePath
        {
            get;
            set;
        }

        public static Configuration Config
        {
            get;
            set;
        }

        public static string DefaultSkinName
        {
            get;
            set;
        }

        public static int? DefaultStockIssuanceTypeId
        {
            get;
            set;
        }
        public static int? DefaultDeliveryIssuanceTypeId
        {
            get;
            set;
        }


        public static string DefaultStockReceiptMode
        {
            get;
            set;
        }

        public static string StockNamingConventionPrefix
        {
            get;
            set;
        }

        public static int VoucherHeaderParticularsLength
        {
            get;
            set;
        }
        public static string RegularShiftCode
        {
            get;
            set;
        }


        public static void AddColumn(ref EnterpriseDataset enterpriseDataset, string columnName, Type dataType)
        {
            if (!enterpriseDataset.StockTransactionDetail.Columns.Contains(columnName))
            {
                DataColumn column = new DataColumn();
                column.Caption = columnName;
                column.ColumnName = columnName;
                column.DataType = dataType;
                //column.DefaultValue = true;

                enterpriseDataset.StockTransactionDetail.Columns.Add(column);
                column = null;
                //IsPrimaryKeyInserted = true;
            }
            //if (!enterpriseDataset.StockTransactionDetail1.Columns.Contains("IsModified"))
            //{
            //    DataColumn column = new DataColumn();
            //    column.Caption = "IsModified";
            //    column.ColumnName = "IsModified";
            //    column.DataType = typeof(Boolean);
            //    column.DefaultValue = true;

            //    this.enterpriseDataset.StockTransactionDetail1.Columns.Add(column);
            //    column = null;
            //    //IsPrimaryKeyInserted = true;
            //}   



        }

        public static void AddColumnToAccountDetails(ref EnterpriseDataset enterpriseDataset, string columnName, Type dataType)
        {
            if (!enterpriseDataset.AccountTransactionDetail.Columns.Contains(columnName))
            {
                DataColumn column = new DataColumn();
                column.Caption = columnName;
                column.ColumnName = columnName;
                column.DataType = dataType;
                //column.DefaultValue = true;

                enterpriseDataset.AccountTransactionDetail.Columns.Add(column);
                column = null;
                //IsPrimaryKeyInserted = true;
            }
            //if (!enterpriseDataset.StockTransactionDetail1.Columns.Contains("IsModified"))
            //{
            //    DataColumn column = new DataColumn();
            //    column.Caption = "IsModified";
            //    column.ColumnName = "IsModified";
            //    column.DataType = typeof(Boolean);
            //    column.DefaultValue = true;

            //    this.enterpriseDataset.StockTransactionDetail1.Columns.Add(column);
            //    column = null;
            //    //IsPrimaryKeyInserted = true;
            //}   



        }


        //public static string DefaultLayoutConfigFolder
        //{
        //    get;
        //    set;
        //}
        /// <summary>
        /// Usage : Initialize external variables from AppSettings
        /// </summary>
        public static bool OpenDataStore()
        {
            bool IsTrustServerCertificate = false;
            //Config = ConfigurationManager.OpenExeConfiguration(Application.ExecutablePath);

            //  McREAD.Utilities.CFunctions.LocalProfileFolder = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData);
            //  McREAD.Utilities.CFunctions.CommonProfileFolder = Environment.GetFolderPath(Environment.SpecialFolder.CommonDocuments);

            ReadConfiguration();

            /*
            if (ConfigurationManager.AppSettings["SettingsFolder"] != null)
            {
                string settingsFolder = Convert.ToString(ConfigurationManager.AppSettings["SettingsFolder"]);

                Enterprise.Controls.Globals.SettingsFolder = settingsFolder;
            }

            if (ConfigurationManager.AppSettings["ServerName"] != null)
            {
                ServerName = Convert.ToString(ConfigurationManager.AppSettings["ServerName"]);
            }

            if (ConfigurationManager.AppSettings["DatabaseName"] != null)
            {
                DatabaseName = Convert.ToString(ConfigurationManager.AppSettings["DatabaseName"]);
                Enterprise.Controls.Globals.LocalDatabaseName = DatabaseName;
            }

            if (ConfigurationManager.AppSettings["DBUserName"] != null)
            {
                DBUserName = Convert.ToString(ConfigurationManager.AppSettings["DBUserName"]);
            }


            if (ConfigurationManager.AppSettings["DBPassword"] != null)
            {
                DBPassword = Convert.ToString(ConfigurationManager.AppSettings["DBPassword"]);
            }
            if (ConfigurationManager.AppSettings["DatabaseConnectionTimeout"] != null)
            {
                DatabaseConnectionTimeout = Convert.ToInt32(ConfigurationManager.AppSettings["DatabaseConnectionTimeout"]);
            }
            if (ConfigurationManager.AppSettings["PersonnelPhotoURL"] != null)
            {
                PersonnelPhotoURL = Convert.ToString(ConfigurationManager.AppSettings["PersonnelPhotoURL"]);
                if (System.IO.Directory.Exists(PersonnelPhotoURL))
                    Enterprise.Controls.Globals.PersonnelPhotoURL = PersonnelPhotoURL;
            }

            if (ConfigurationManager.AppSettings["ReportOutputFolder"] != null)
            {
                ReportOutputFolder = Convert.ToString(ConfigurationManager.AppSettings["ReportOutputFolder"]);
            }
            if (ConfigurationManager.AppSettings["ReportSourceFolder"] != null)
            {
                ReportSourceFolder = Convert.ToString(ConfigurationManager.AppSettings["ReportSourceFolder"]);
            }
            if (ConfigurationManager.AppSettings["BackgroundImagePath"] != null)
            {
                BackgroundImagePath = Convert.ToString(ConfigurationManager.AppSettings["BackgroundImagePath"]);
            }

            if (ConfigurationManager.AppSettings["DefaultSkinName"] != null)
            {
                DefaultSkinName = Convert.ToString(ConfigurationManager.AppSettings["DefaultSkinName"]);
            }

            if (ConfigurationManager.AppSettings["IsDoNotChangeTransactionDateWhenApprovingVouchers"] != null)
            {
                Enterprise.Controls.Globals.IsDoNotChangeTransactionDate = Convert.ToBoolean(ConfigurationManager.AppSettings["IsDoNotChangeTransactionDateWhenApprovingVouchers"]);
            }
            else
                Enterprise.Controls.Globals.IsDoNotChangeTransactionDate = true;

            if (ConfigurationManager.AppSettings["IsSuppressShowingOfVoucherSignature"] != null)
            {
                Enterprise.Controls.Globals.IsSuppressShowingOfVoucherSignature = Convert.ToBoolean(ConfigurationManager.AppSettings["IsSuppressShowingOfVoucherSignature"]);
            }
            if (ConfigurationManager.AppSettings["IsUpdateSubsidiaryLedgersUponChecked"] != null)
            {
                Enterprise.Controls.Globals.IsUpdateSubsidiaryLedgersUponChecked = Convert.ToBoolean(ConfigurationManager.AppSettings["IsUpdateSubsidiaryLedgersUponChecked"]);
            }
            if (ConfigurationManager.AppSettings["IsUpdateSubsidiaryLedgersUponApproval"] != null)
            {
                Enterprise.Controls.Globals.IsUpdateSubsidiaryLedgersUponApproval = Convert.ToBoolean(ConfigurationManager.AppSettings["IsUpdateSubsidiaryLedgersUponApproval"]);
            }
            if (ConfigurationManager.AppSettings["IsDoNotUpdateSubsidiaryLedgers"] != null)
            {
                Enterprise.Controls.Globals.IsDoNotUpdateSubsidiaryLedgers = Convert.ToBoolean(ConfigurationManager.AppSettings["IsDoNotUpdateSubsidiaryLedgers"]);
            }
            if (ConfigurationManager.AppSettings["DefaultStockIssuanceTypeId"] != null)
            {
                DefaultStockIssuanceTypeId = Convert.ToInt32(ConfigurationManager.AppSettings["DefaultStockIssuanceTypeId"]);
            }
            if (ConfigurationManager.AppSettings["DefaultDeliveryIssuanceTypeId"] != null)
            {
                DefaultDeliveryIssuanceTypeId = Convert.ToInt32(ConfigurationManager.AppSettings["DefaultDeliveryIssuanceTypeId"]);
            }
            if (ConfigurationManager.AppSettings["DefaultStockReceiptMode"] != null)
            {
                DefaultStockReceiptMode = Convert.ToString(ConfigurationManager.AppSettings["DefaultStockReceiptMode"]);
            }
            if (ConfigurationManager.AppSettings["StockNamingConventionPrefix"] != null)
            {
                StockNamingConventionPrefix = Convert.ToString(ConfigurationManager.AppSettings["StockNamingConventionPrefix"]);
            }

            if (ConfigurationManager.AppSettings["CV_Filename"] != null)
            {
                string CV_Filename = Convert.ToString(ConfigurationManager.AppSettings["CV_Filename"]);
                Enterprise.Controls.Globals.CV_Filename = CV_Filename;
            }

            if (ConfigurationManager.AppSettings["PO_Filename"] != null)
            {
                string PO_Filename = Convert.ToString(ConfigurationManager.AppSettings["PO_Filename"]);
                Enterprise.Controls.Globals.PO_Filename = PO_Filename;
            }


            if (ConfigurationManager.AppSettings["IsUseMember"] != null)
            {
                Enterprise.Controls.Globals.IsUseMember = Convert.ToBoolean(ConfigurationManager.AppSettings["IsUseMember"]);
            }
            if (ConfigurationManager.AppSettings["IsUseClient"] != null)
            {
                Enterprise.Controls.Globals.IsUseClient = Convert.ToBoolean(ConfigurationManager.AppSettings["IsUseClient"]);
            }
            if (ConfigurationManager.AppSettings["IsUseProvider"] != null)
            {
                Enterprise.Controls.Globals.IsUseProvider = Convert.ToBoolean(ConfigurationManager.AppSettings["IsUseProvider"]);
            }
            if (ConfigurationManager.AppSettings["IsUseContact"] != null)
            {
                Enterprise.Controls.Globals.IsUseContact = Convert.ToBoolean(ConfigurationManager.AppSettings["IsUseContact"]);
            }

            if (ConfigurationManager.AppSettings["IsUsePersonnel"] != null)
            {
                Enterprise.Controls.Globals.IsUsePersonnel = Convert.ToBoolean(ConfigurationManager.AppSettings["IsUsePersonnel"]);
            }
            if (ConfigurationManager.AppSettings["IsUseCustomer"] != null)
            {
                Enterprise.Controls.Globals.IsUseCustomer = Convert.ToBoolean(ConfigurationManager.AppSettings["IsUseCustomer"]);
            }

            if (ConfigurationManager.AppSettings["IsUseBranch"] != null)
            {
                Enterprise.Controls.Globals.IsUseBranch = Convert.ToBoolean(ConfigurationManager.AppSettings["IsUseBranch"]);
            }
            if (ConfigurationManager.AppSettings["IsUseSubsidiary"] != null)
            {
                Enterprise.Controls.Globals.IsUseSubsidiary = Convert.ToBoolean(ConfigurationManager.AppSettings["IsUseSubsidiary"]);
            }

            if (ConfigurationManager.AppSettings["IsUseVAT"] != null)
            {
                Enterprise.Controls.Globals.IsUseVAT = Convert.ToBoolean(ConfigurationManager.AppSettings["IsUseVAT"]);
            }

            if (ConfigurationManager.AppSettings["IsAllowNegativeInventory"] != null)
            {
                Enterprise.Controls.Globals.IsAllowNegativeInventory = Convert.ToBoolean(ConfigurationManager.AppSettings["IsAllowNegativeInventory"]);
            }

            if (ConfigurationManager.AppSettings["BackTrackDaysAllowedForNonRecordedSerializedItemWithdrawal"] != null)
            {
                Enterprise.Controls.Globals.BackTrackDaysAllowedForNonRecordedSerializedItemWithdrawal = Convert.ToInt32(ConfigurationManager.AppSettings["BackTrackDaysAllowedForNonRecordedSerializedItemWithdrawal"]);
            }
            else
                Enterprise.Controls.Globals.BackTrackDaysAllowedForNonRecordedSerializedItemWithdrawal = 30;


            if (ConfigurationManager.AppSettings["VAT_InputRate"] != null)
            {
                Enterprise.Controls.Globals.VAT_InputRate = Convert.ToDecimal(ConfigurationManager.AppSettings["VAT_InputRate"]) / 100;
            }
            if (ConfigurationManager.AppSettings["VAT_OutputRate"] != null)
            {
                Enterprise.Controls.Globals.VAT_OutputRate = Convert.ToDecimal(ConfigurationManager.AppSettings["VAT_OutputRate"]) / 100;
            }

            if (ConfigurationManager.AppSettings["SeniorCitizenDiscount"] != null)
            {
                Enterprise.Controls.Globals.IsGiveSeniorCitizenPWDDiscount = Convert.ToBoolean(ConfigurationManager.AppSettings["SeniorCitizenDiscount"]);
            }

            if (ConfigurationManager.AppSettings["DiscountRate"] != null)
            {
                Enterprise.Controls.Globals.DiscountRate = Convert.ToDecimal(ConfigurationManager.AppSettings["DiscountRate"]) / 100;
            }

            if (ConfigurationManager.AppSettings["IsMenuFood"] != null)
            {
                Enterprise.Controls.Globals.IsFrontEndForFood = Convert.ToBoolean(ConfigurationManager.AppSettings["IsMenuFood"]);
            }

            //false if stock withdrawal will update inventory
            if (ConfigurationManager.AppSettings["IsUpdateInventoryOnSales"] != null)
            {
                Enterprise.Controls.Globals.IsUpdateInventoryOnSales = Convert.ToBoolean(ConfigurationManager.AppSettings["IsUpdateInventoryOnSales"]);
            }


            if (ConfigurationManager.AppSettings["IsEnableAccounting"] != null)
            {
                Enterprise.Controls.Globals.IsEnableAccounting = Convert.ToBoolean(ConfigurationManager.AppSettings["IsEnableAccounting"]);
            }


            if (ConfigurationManager.AppSettings["IsAutoUpdateBiometricUserUponTimeDataDownload"] != null)
            {
                Enterprise.Controls.Globals.IsAutoUpdateBiometricUserUponTimeDataDownload = Convert.ToBoolean(ConfigurationManager.AppSettings["IsAutoUpdateBiometricUserUponTimeDataDownload"]);
            }
            if (ConfigurationManager.AppSettings["ChargeSalesInvoiceDocumentCode"] != null)
            {
                string ChargeSalesInvoiceDocumentCode = Convert.ToString(ConfigurationManager.AppSettings["ChargeSalesInvoiceDocumentCode"]);
                Enterprise.Controls.DocumentTypeCodes.ChargeSalesInvoiceDocumentCode = ChargeSalesInvoiceDocumentCode;
            }
            else
                Enterprise.Controls.DocumentTypeCodes.ChargeSalesInvoiceDocumentCode = "ChI";

            if (ConfigurationManager.AppSettings["AcknowledgementReceiptDocumentCode"] != null)
            {
                string AcknowledgementReceiptDocumentCode = Convert.ToString(ConfigurationManager.AppSettings["AcknowledgementReceiptDocumentCode"]);
                Enterprise.Controls.DocumentTypeCodes.AcknowledgementReceiptDocumentCode = AcknowledgementReceiptDocumentCode;
            }
            else
                Enterprise.Controls.DocumentTypeCodes.AcknowledgementReceiptDocumentCode = "CR";

            if (ConfigurationManager.AppSettings["CashSalesInvoiceDocumentCode"] != null)
            {
                string CashSalesInvoiceDocumentCode = Convert.ToString(ConfigurationManager.AppSettings["CashSalesInvoiceDocumentCode"]);
                Enterprise.Controls.DocumentTypeCodes.CashSalesInvoiceDocumentCode = CashSalesInvoiceDocumentCode;
            }
            else
                Enterprise.Controls.DocumentTypeCodes.CashSalesInvoiceDocumentCode = "CI";

            if (ConfigurationManager.AppSettings["DeliveryReceiptDocumentCode"] != null)
            {
                string DeliveryReceiptDocumentCode = Convert.ToString(ConfigurationManager.AppSettings["DeliveryReceiptDocumentCode"]);
                Enterprise.Controls.DocumentTypeCodes.DeliveryReceiptDocumentCode = DeliveryReceiptDocumentCode;
            }
            else
                Enterprise.Controls.DocumentTypeCodes.DeliveryReceiptDocumentCode = "DR";


            if (ConfigurationManager.AppSettings["SalesOrderDocumentCode"] != null)
            {
                string SalesOrderDocumentCode = Convert.ToString(ConfigurationManager.AppSettings["SalesOrderDocumentCode"]);
                Enterprise.Controls.DocumentTypeCodes.SalesOrderDocumentCode = SalesOrderDocumentCode;
            }
            else
                Enterprise.Controls.DocumentTypeCodes.SalesOrderDocumentCode = "SO";

            if (ConfigurationManager.AppSettings["CheckVoucherDocumentCode"] != null)
            {
                string CheckVoucherDocumentCode = Convert.ToString(ConfigurationManager.AppSettings["CheckVoucherDocumentCode"]);
                Enterprise.Controls.DocumentTypeCodes.CheckVoucherDocumentCode = CheckVoucherDocumentCode;
            }
            else
                Enterprise.Controls.DocumentTypeCodes.CheckVoucherDocumentCode = "CV";

            if (ConfigurationManager.AppSettings["DailyCashPositionDocumentCode"] != null)
            {
                string DailyCashPositionDocumentCode = Convert.ToString(ConfigurationManager.AppSettings["DailyCashPositionDocumentCode"]);
                Enterprise.Controls.DocumentTypeCodes.DailyCashPositionDocumentCode = DailyCashPositionDocumentCode;
            }
            else
                Enterprise.Controls.DocumentTypeCodes.DailyCashPositionDocumentCode = "DCPR";


            if (ConfigurationManager.AppSettings["PettyCashVoucherDocumentCode"] != null)
            {
                string PettyCashVoucherDocumentCode = Convert.ToString(ConfigurationManager.AppSettings["PettyCashVoucherDocumentCode"]);
                Enterprise.Controls.DocumentTypeCodes.PettyCashVoucherDocumentCode = PettyCashVoucherDocumentCode;
            }
            else
                Enterprise.Controls.DocumentTypeCodes.PettyCashVoucherDocumentCode = "PCV";
            if (ConfigurationManager.AppSettings["CashVoucherDocumentCode"] != null)
            {
                string CashVoucherDocumentCode = Convert.ToString(ConfigurationManager.AppSettings["CashVoucherDocumentCode"]);
                Enterprise.Controls.DocumentTypeCodes.CashVoucherDocumentCode = CashVoucherDocumentCode;
            }
            else
                Enterprise.Controls.DocumentTypeCodes.CashVoucherDocumentCode = "CAV";

            if (ConfigurationManager.AppSettings["WithdrawalSlipDocumentCode"] != null)
            {
                string WithdrawalSlipDocumentCode = Convert.ToString(ConfigurationManager.AppSettings["WithdrawalSlipDocumentCode"]);
                Enterprise.Controls.DocumentTypeCodes.WithdrawalSlipDocumentCode = WithdrawalSlipDocumentCode;
            }
            else
                Enterprise.Controls.DocumentTypeCodes.WithdrawalSlipDocumentCode = "WS";

            if (ConfigurationManager.AppSettings["FundTransferDocumentCode"] != null)
            {
                string FundTransferDocumentCode = Convert.ToString(ConfigurationManager.AppSettings["FundTransferDocumentCode"]);
                Enterprise.Controls.DocumentTypeCodes.FundTransferDocumentCode = FundTransferDocumentCode;
            }
            else
                Enterprise.Controls.DocumentTypeCodes.FundTransferDocumentCode = "FT";

            if (ConfigurationManager.AppSettings["AccountsPayableDocumentCode"] != null)
            {
                string AccountsPayableDocumentCode = Convert.ToString(ConfigurationManager.AppSettings["AccountsPayableDocumentCode"]);
                Enterprise.Controls.DocumentTypeCodes.AccountsPayableDocumentCode = AccountsPayableDocumentCode;
            }
            else
                Enterprise.Controls.DocumentTypeCodes.AccountsPayableDocumentCode = "APV";

            if (ConfigurationManager.AppSettings["AccountsReceivableDocumentCode"] != null)
            {
                string AccountsReceivableDocumentCode = Convert.ToString(ConfigurationManager.AppSettings["AccountsReceivableDocumentCode"]);
                Enterprise.Controls.DocumentTypeCodes.AccountsReceivableDocumentCode = AccountsReceivableDocumentCode;
            }
            else
                Enterprise.Controls.DocumentTypeCodes.AccountsReceivableDocumentCode = "ARV";

            if (ConfigurationManager.AppSettings["DebitMemoDocumentCode"] != null)
            {
                string DebitMemoDocumentCode = Convert.ToString(ConfigurationManager.AppSettings["DebitMemoDocumentCode"]);
                Enterprise.Controls.DocumentTypeCodes.DebitMemoDocumentCode = DebitMemoDocumentCode;
            }
            else
                Enterprise.Controls.DocumentTypeCodes.DebitMemoDocumentCode = "DM";

            if (ConfigurationManager.AppSettings["CreditMemoDocumentCode"] != null)
            {
                string CreditMemoDocumentCode = Convert.ToString(ConfigurationManager.AppSettings["CreditMemoDocumentCode"]);
                Enterprise.Controls.DocumentTypeCodes.CreditMemoDocumentCode = CreditMemoDocumentCode;
            }
            else
                Enterprise.Controls.DocumentTypeCodes.CreditMemoDocumentCode = "CM";

            if (ConfigurationManager.AppSettings["CommercialDeliveryReceiptDocumentCode"] != null)
            {
                string CommercialDeliveryReceiptDocumentCode = Convert.ToString(ConfigurationManager.AppSettings["CommercialDeliveryReceiptDocumentCode"]);
                Enterprise.Controls.DocumentTypeCodes.CommercialDeliveryReceiptDocumentCode = CommercialDeliveryReceiptDocumentCode;
            }
            else
                Enterprise.Controls.DocumentTypeCodes.CommercialDeliveryReceiptDocumentCode = "CDR";

            if (ConfigurationManager.AppSettings["OfficialReceiptDocumentCode"] != null)
            {
                string OfficialReceiptDocumentCode = Convert.ToString(ConfigurationManager.AppSettings["OfficialReceiptDocumentCode"]);
                Enterprise.Controls.DocumentTypeCodes.OfficialReceiptDocumentCode = OfficialReceiptDocumentCode;
            }
            else
                Enterprise.Controls.DocumentTypeCodes.OfficialReceiptDocumentCode = "OR";


            if (ConfigurationManager.AppSettings["CollectionReceiptDocumentCode"] != null)
            {
                string CollectionReceiptDocumentCode = Convert.ToString(ConfigurationManager.AppSettings["CollectionReceiptDocumentCode"]);
                Enterprise.Controls.DocumentTypeCodes.CollectionReceiptDocumentCode = CollectionReceiptDocumentCode;
            }
            else
                Enterprise.Controls.DocumentTypeCodes.CollectionReceiptDocumentCode = "CR";


            // Enterprise.Controls.Globals.SMSClient = new Controls.ServiceReferenceSMS.GSMSMServiceClient("NetTcpBinding_IGSMSMService");
            //    Enterprise.Controls.Globals.SMSClient = new Controls.ServiceReferenceSMS.GSMSMServiceClient("BasicHttpBinding_IGSMSMService");
            //var res =   Enterprise.Controls.Globals.SMSClient.SendSMS("This is a test from BMIS App", "09453205299");

            //if (ConfigurationManager.AppSettings["DefaultLayoutConfigFolder"] != null)
            //{
            //    DefaultLayoutConfigFolder = Convert.ToString(ConfigurationManager.AppSettings["DefaultLayoutConfigFolder"]);
            //}

            //if (ConfigurationManager.AppSettings["PMSUpdatesFolder"] != null)
            //{
            //    PMSUpdatesFolder = Convert.ToString(ConfigurationManager.AppSettings["PMSUpdatesFolder"]);
            //}
            //if (ConfigurationManager.AppSettings["EmailSaveFolder"] != null)
            //{
            //    EmailSaveFolder = Convert.ToString(ConfigurationManager.AppSettings["EmailSaveFolder"]);
            //}
            //if (ConfigurationManager.AppSettings["PMSInboxEmailAddress"] != null)
            //{
            //    PMSInboxEmailAddress = Convert.ToString(ConfigurationManager.AppSettings["PMSInboxEmailAddress"]);
            //}

            */

            //  SplashScreenManager.Default.SetWaitFormDescription("Trying to contact server at " + Enterprise.UI.Properties.Settings.Default.ServerName.Trim() + "... ");

            if (McREAD.Utilities.NetUtils.PingTest(@ServerName.ToString()))
            {
                bool isWCF = false;
                object DatabaseConnectionProviderDummyObject = null;

                try
                {
                    if (isWCF)
                    {
                        try
                        {
                            ISerializableObjectLayer serializableObjectLayer =
                               new SerializableObjectLayerServiceClient("BasicHttpBinding_ObjectLayer");

                            // serializableObjectLayer.CanLoadCollectionObjects.ToString();

                            XpoDefault.DataLayer = XpoDefault.GetDataLayer("http://26.96.166.119/wcf1/Service2.svc", AutoCreateOption.SchemaAlreadyExists);

                            // XpoDefault.DataLayer = null;
                            XpoDefault.Session = null;
                            ObjectLayer = new SerializableObjectLayerClient(serializableObjectLayer);

                        }
                        catch (Exception excptn)
                        {
                            ObjectLayer = null;
                        }
                    }
                    //else
                    {
                        // SplashScreenManager.Default.SetWaitFormDescription("Connecting server at " + Enterprise.UI.Properties.Settings.Default.ServerName.Trim() + "... ");
                        var dictionary = new DevExpress.Xpo.Metadata.ReflectionDictionary();

                        var types = Enterprise.Types.GeneratedTypes.XPO.ConnectionHelper.GetPersistentTypes();
                        var nontypes = Enterprise.Types.Generated.XPO.Enterprise.ConnectionHelper.GetNonPersistentTypes();
                        //  types = Enterprise.Types.Generated.XPO.Enterprise.ConnectionHelper.AddPersistentTypes(types);
                        //   types = Enterprise.Types.GeneratedTypes.XPO.Billing.ConnectionHelper.AddPersistentTypes(types);

                        types = Enterprise.Types.TypesHelper.AddXPOTypes(types, Enterprise.Types.Generated.XPO.Enterprise.ConnectionHelper.GetPersistentTypes());
                        types = Enterprise.Types.TypesHelper.AddXPOTypes(types, Enterprise.Types.GeneratedTypes.XPO.Billing.ConnectionHelper.GetPersistentTypes());
                        //types = Enterprise.Types.TypesHelper.AddXPOTypes(types, Enterprise.Types.Generated.XPO.Payroll.ConnectionHelper.GetPersistentTypes());
                        types = Enterprise.Types.TypesHelper.AddXPOTypes(types, Enterprise.Types.Generated.XPO.PersonalData.ConnectionHelper.GetPersistentTypes());
                        types = Enterprise.Types.TypesHelper.AddXPOTypes(types, Enterprise.Types.Generated.XPO.Timekeeping.ConnectionHelper.GetPersistentTypes());
                        types = Enterprise.Types.TypesHelper.AddXPOTypes(types, Enterprise.Types.Generated.XPO.SMSMessaging.ConnectionHelper.GetPersistentTypes());
                        types = Enterprise.Types.TypesHelper.AddXPOTypes(types, Enterprise.Types.Generated.XPO.EmailMessaging.ConnectionHelper.GetPersistentTypes());
                        //types = Enterprise.Types.Generated.XPO.Timekeeping.ConnectionHelper.GetPersistentTypes();
                        // types = Enterprise.Types.GeneratedTypes.XPO.ConnectionHelper.AddPersistentTypes(types);

                        // nontypes = Enterprise.Types.Generated.XPO.Database.ConnectionHelper.AddPersistentTypes(nontypes);
                        nontypes = Enterprise.Types.TypesHelper.AddXPOTypes(nontypes, Enterprise.Types.Generated.XPO.Database.ConnectionHelper.GetNonPersistentTypes());
                        nontypes = Enterprise.Types.TypesHelper.AddXPOTypes(nontypes, Enterprise.Types.Generated.XPO.Payroll.ConnectionHelper.GetNonPersistentTypes());

                        dictionary.GetDataStoreSchema(types);
                        dictionary.CollectClassInfos(nontypes);

                        McREAD.Utilities.Database.CFunctions.SetDataLayer(serverName: ServerName, dbName: DatabaseName, dbUserName: DBUserName, dbPassword: DBPassword, out DatabaseConnectionProviderDummyObject, Timeout: DatabaseConnectionTimeout, IsSafeThreadLayer: true, xpDictionary: dictionary, IsTrustServerCertificate: IsTrustServerCertificate);                    //Enterprise.Controls.Globals.DefaultDatabaseConnectionProvider

                        if (DatabaseConnectionProviderDummyObject != null)
                            if (DatabaseConnectionProviderDummyObject is MSSqlConnectionProvider)
                                Enterprise.Controls.Globals.DefaultDatabaseConnectionProvider = DatabaseConnectionProviderDummyObject as MSSqlConnectionProvider;

                        //Enterprise.Types.Generated.XPO.Enterprise.ItemTrackingLedger itmld = new Types.Generated.XPO.Enterprise.ItemTrackingLedger();
                        //Enterprise.Types.Generated.XPO.Enterprise.ItemTracking itm = new Types.Generated.XPO.Enterprise.ItemTracking();
                        // Enterprise.Types.Generated.XPO.Enterprise.ItemTrackingStatus itm = new Types.Generated.XPO.Enterprise.ItemTrackingStatus();
                        // itm.Save();

                        //XpoDefault.DataLayer.UpdateSchema(false,itm.ClassInfo,itmld.ClassInfo);

                        Enterprise.Controls.Globals.DataSessions = new Enterprise.Controls.DataSources();
                        DevExpress.Xpo.XPCollection dataSources = Enterprise.Types.GeneratedTypes.XPO.DataSource.GetDataSources();
                        // Enterprise.Types.Generated.XPO.Enterprise.DataSource dataSource1 = Enterprise.Types.Generated.XPO.Enterprise.DataSource.GetByDataSourceId(2);


                        if (dataSources != null)
                            if (dataSources.Count > 0)
                            {
                                Enterprise.Controls.Globals.DataSessions.DataSourceList = new System.Collections.ArrayList();

                                for (int i = 0; i < dataSources.Count; i++)
                                {
                                    var dataSource = dataSources[i] as Enterprise.Types.GeneratedTypes.XPO.DataSource;
                                    if (dataSource != null)
                                    {
                                        if (dataSource.IsActive)
                                        {
                                            if (dataSource.DBEngine == "MSSQL")
                                            {
                                                if (McREAD.Utilities.NetUtils.PingTest(@dataSource.ServerName.ToString()))
                                                {
                                                    //  Task<Session> tsk = McREAD.Utilities.Database.CFunctions.SetDataLayer(@dataSource.ServerName.Trim(), @dataSource.DatabaseName.Trim(), @dataSource.DBUsername.Trim(), @dataSource.DBPassword.Trim(), dataSource.DBEngine, dataSource.IsDefault);
                                                    //   dataSource.Session = McREAD.Utilities.Database.CFunctions.SetDataLayer(servername: @dataSource.ServerName.Trim(), DatabaseName: @dataSource.DatabaseName.Trim(), DBUserName: @dataSource.DBUsername.Trim(), DBPassword: @dataSource.DBPassword.Trim(),DB_Engine: dataSource.DBEngine, isDefault: dataSource.IsDefault);
                                                    //   dataSource.Session = McREAD.Utilities.Database.CFunctions.SetDataLayer(servername: @dataSource.ServerName.Trim(), DatabaseName: @dataSource.DatabaseName.Trim(), DBUserName: @dataSource.DBUsername.Trim(), DBPassword: @dataSource.DBPassword.Trim(),DB_Engine: dataSource.DBEngine, isDefault: dataSource.IsDefault);
                                                    dataSource.Session = McREAD.Utilities.Database.CFunctions.SetDataLayer(serverName: @dataSource.ServerName, dbName: @dataSource.DatabaseName, dbUserName: @dataSource.DBUsername, dbPassword: @dataSource.DBPassword, out DatabaseConnectionProviderDummyObject, Timeout: DatabaseConnectionTimeout, IsSafeThreadLayer: true, xpDictionary: dictionary, IsTrustServerCertificate: dataSource.IsTrustServerCertificate);                    //Enterprise.Controls.Globals.DefaultDatabaseConnectionProviderdata

                                                    // dataSource.Session = await tsk;

                                                    if (DatabaseConnectionProviderDummyObject != null)
                                                        if (DatabaseConnectionProviderDummyObject is MSSqlConnectionProvider)
                                                            dataSource.DefaultDatabaseConnectionProvider = DatabaseConnectionProviderDummyObject as MSSqlConnectionProvider;

                                                    if (dataSource.Session != null)
                                                        Enterprise.Controls.Globals.DataSessions.DataSourceList.Add(dataSource);
                                                }
                                            }
                                            else
                                            {
                                                if (dataSource.ServerName != null)
                                                {
                                                    if (McREAD.Utilities.NetUtils.PingTest(@ServerName.ToString()))
                                                    {
                                                        DatabaseConnectionProviderDummyObject = null;
                                                        dataSource.Session = McREAD.Utilities.Database.CFunctions.SetDataLayer(serverName: @dataSource.ServerName.Trim(), dbName: @dataSource.DatabaseName.Trim(), dbUserName: @dataSource.DBUsername.Trim(), dbPassword: @dataSource.DBPassword.Trim(), out DatabaseConnectionProviderDummyObject, DB_Engine: dataSource.DBEngine, IsDefault: dataSource.IsDefault);

                                                        if (DatabaseConnectionProviderDummyObject != null)
                                                            if (DatabaseConnectionProviderDummyObject is MSSqlConnectionProvider)
                                                                dataSource.DefaultDatabaseConnectionProvider = DatabaseConnectionProviderDummyObject as MSSqlConnectionProvider;

                                                        if (dataSource.Session != null)
                                                            Enterprise.Controls.Globals.DataSessions.DataSourceList.Add(dataSource);
                                                    }
                                                }
                                            }
                                        }
                                    }
                                }

                                if (Enterprise.Controls.Globals.DataSessions != null)
                                {
                                    foreach (Enterprise.Types.GeneratedTypes.XPO.DataSource source in Enterprise.Controls.Globals.DataSessions.DataSourceList)
                                    {
                                        if (source.Alias.ToUpper().Trim() == "HRIS")
                                        {
                                            if (!source.Session.IsConnected)
                                            {
                                                if (McREAD.Utilities.NetUtils.PingTest(source.ServerName.ToString(), source.DatabaseIsLocal))
                                                    source.Session.Connect();

                                                Enterprise.Controls.Globals.DataSessions.SessionHRIS = source.Session;

                                            }
                                        }
                                        if (source.Alias.ToUpper().Trim() == "AMS")
                                        {
                                            if (!source.Session.IsConnected)
                                                if (McREAD.Utilities.NetUtils.PingTest(source.ServerName.ToString(), source.DatabaseIsLocal))
                                                    source.Session.Connect();

                                            Enterprise.Controls.Globals.DataSessions.SessionAMS = source.Session;

                                        }
                                        if (source.Alias.ToUpper().Trim() == "PMS")
                                        {
                                            if (!source.Session.IsConnected)
                                                if (McREAD.Utilities.NetUtils.PingTest(source.ServerName.ToString(), source.DatabaseIsLocal))

                                                    source.Session.Connect();
                                            Enterprise.Controls.Globals.DataSessions.SessionPMS = source.Session;

                                        }
                                        if (source.Alias.ToLower().Trim() == "local")
                                        {
                                            if (!source.Session.IsConnected)
                                                if (McREAD.Utilities.NetUtils.PingTest(source.ServerName.ToString(), source.DatabaseIsLocal))
                                                    source.Session.Connect();

                                            Enterprise.Controls.Globals.DataSessions.SessionLocal = source.Session;
                                        }
                                        if (source.Alias.ToLower().Trim() == "cloud")
                                        {
                                            if (!source.Session.IsConnected)
                                                if (McREAD.Utilities.NetUtils.PingTest(source.ServerName.ToString(), source.DatabaseIsLocal))
                                                    source.Session.Connect();

                                            Enterprise.Controls.Globals.DataSessions.SessionCloud = source.Session;

                                        }
                                        if (source.Alias.ToLower().Trim() == "main")
                                        {
                                            if (!source.Session.IsConnected)
                                                if (McREAD.Utilities.NetUtils.PingTest(source.ServerName.ToString(), source.DatabaseIsLocal))
                                                    source.Session.Connect();

                                            Enterprise.Controls.Globals.DataSessions.SessionMain = source.Session;

                                        }
                                    }
                                }

                                DatabaseConnectionProviderDummyObject = null;
                                var dataLayer = McREAD.Utilities.Database.CFunctions.GetDataLayer(serverName: ServerName, dbName: DatabaseName, dbUserName: DBUserName, dbPassword: DBPassword, out DatabaseConnectionProviderDummyObject, Timeout: DatabaseConnectionTimeout, xpDictionary: dictionary);
                                if (DatabaseConnectionProviderDummyObject != null)
                                    if (DatabaseConnectionProviderDummyObject is MSSqlConnectionProvider)
                                        Enterprise.Controls.Globals.DefaultDatabaseConnectionProvider = DatabaseConnectionProviderDummyObject as MSSqlConnectionProvider;

                                if (Enterprise.Controls.Globals.DataSessions == null)
                                    Enterprise.Controls.Globals.DataSessions = new Enterprise.Controls.DataSources();

                                Enterprise.Controls.Globals.DataSessions.SessionSafeThreading = new Session(dataLayer);

                                //Enterprise.Types.GeneratedTypes.XPO.TransactionLog trLog = new Types.GeneratedTypes.XPO.TransactionLog(Enterprise.Controls.Globals.DataSessions.SessionSafeThreading);


                            }
                            else
                            {
                                if (XpoDefault.DataLayer == null)
                                {
                                    DatabaseConnectionProviderDummyObject = null;
                                    McREAD.Utilities.Database.CFunctions.SetDataLayer(serverName: ServerName, dbName: DatabaseName, dbUserName: DBUserName, dbPassword: DBPassword, out DatabaseConnectionProviderDummyObject, Timeout: DatabaseConnectionTimeout);
                                    if (DatabaseConnectionProviderDummyObject != null)
                                        if (DatabaseConnectionProviderDummyObject is MSSqlConnectionProvider)
                                            Enterprise.Controls.Globals.DefaultDatabaseConnectionProvider = DatabaseConnectionProviderDummyObject as MSSqlConnectionProvider;

                                }
                            }

                    }

                    Enterprise.Controls.Globals.DefaultSqlConnection = McREAD.Utilities.Database.CFunctions.GetSqlConnection(ServerName, DatabaseName, DBUserName, DBPassword, Timeout: DatabaseConnectionTimeout, IsTrustServerCertificate: IsTrustServerCertificate, IsEncrypt: IsEncryptConnection);



                    //}

                    //else

                    //  XpoDefault.DataLayer = XpoDefault.GetDataLayer("http://26.96.166.119/wcf1/Service2.svc", AutoCreateOption.DatabaseAndSchema);

                    // Enterprise.Types.GeneratedTypes.XPO.DocumentLog.InitDocInfoView(Enterprise.Controls.Globals.DefaultSqlConnection);

                    Enterprise.Types.Generated.XPO.Database.DocumentInfoView.InitDocInfoView(new Session());
                    // Enterprise.Types.Generated.XPO.Enterprise.Payroll.Leave test;


                    Enterprise.Controls.Globals.DefaultCompany = Enterprise.Types.GeneratedTypes.XPO.Company.GetCompany();


                    return true;
                }
                catch (Exception err)
                {
                    if (err.InnerException != null)
                    {
                        //eventLog.WrBox.Show(err.InnerException.Message);
                    }
                    else
                    {
                        //MessageBox.Show(err.Message);
                    }
                }

                return false;


            }
            else
            {

                //XpoDefault.DataLayer = XpoDefault.GetDataLayer("http://localhost:64466/Service1.svc", AutoCreateOption.DatabaseAndSchema);
                //if (XpoDefault.DataLayer != null)
                //    return true;
                return false;
            }
            //if (dataSource != null)
            //{
            //    if (McREAD.Utilities.NetUtils.PingTest(@dataSource.ServerName.ToString()))
            //        {
            //        Enterprise.Controls.Globals.ExternalDataSession = new DevExpress.Xpo.Session();
            //        Enterprise.Controls.Globals.ExternalDataSession.ConnectionString = DevExpress.Xpo.DB.MSSqlConnectionProvider.GetConnectionString(@dataSource.ServerName, @dataSource.DBUsername, @dataSource.DBPassword, @dataSource.DatabaseName);
            //        Enterprise.Controls.Globals.ExternalDataSession.Connect();
            //    }
            //}

        }


        public static string AcquireSemaphore(int semaphoreID, string username, string description, string ip_address, string mac_address, Session session = null)
        {
            string semaphoreMsg = string.Empty;

            Enterprise.Controls.Globals.DefaultDatabaseConnectionProvider.ExplicitBeginTransaction();
            Enterprise.Controls.Globals.ExplicitTransactionIsInProgress = true;
            try
            {

                semaphoreMsg = Enterprise.Types.GeneratedTypes.XPO.Semaphore.AcquireSemaphore(semaphoreID: 1, description: description, username: Enterprise.Controls.Globals.LoggedPersonnel.Username, ip_address: Enterprise.Controls.Globals.System_IP_Address, mac_address: Enterprise.Controls.Globals.System_MAC_Address, session: session);

                Enterprise.Controls.Globals.DefaultDatabaseConnectionProvider.ExplicitCommitTransaction();
                Enterprise.Controls.Globals.ExplicitTransactionIsInProgress = false;
            }
            catch (Exception err)
            {
                Enterprise.Controls.Globals.DefaultDatabaseConnectionProvider.ExplicitRollbackTransaction();
                Enterprise.Controls.Globals.ExplicitTransactionIsInProgress = false;
                Enterprise.Controls.Globals.LogError(err);

                if (err is System.Data.SqlClient.SqlException)
                {
                    var ex = (System.Data.SqlClient.SqlException)err;
                    // if (ex.Number == 1205)
                    // ..     MessageBox.Show("TRANSACTION ABORTED: " +ex.Message);
                }
                // MessageBox.Show("TRANSACTION ABORTED: " +err.Message);
            }
            finally
            {

            }

            return semaphoreMsg;

        }

        public static string GetFields(this InheritedControls.XPDataView xpDataView, string prefix = null, DataTable sourceTableOrView = null)
        {
            string strFields = "";
            string strAbsentColumns = "";

            ArrayList itemsToRemove = new ArrayList();

            if (sourceTableOrView != null)
            {
                foreach (DataViewProperty item in xpDataView.Properties)
                {

                    var selectedRows = from info in sourceTableOrView.AsEnumerable()
                                       where info.Field<string>("COLUMN_NAME") == item.Name
                                       select new
                                       {
                                           TableCatalog = info["TABLE_CATALOG"],
                                           TableSchema = info["TABLE_SCHEMA"],
                                           TableName = info["TABLE_NAME"],
                                           ColumnName = info["COLUMN_NAME"],
                                           DataType = info["DATA_TYPE"]
                                       };

                    if (selectedRows.ToList().Count > 0)
                    { }
                    else
                    {
                        itemsToRemove.Add(item.Name);
                        strAbsentColumns += (itemsToRemove.Count > 0 ? "" : ", ") + item.Name;

                    }

                }

            }

            if (itemsToRemove.Count > 0)
            {
                var props = xpDataView.Properties;

                InheritedControls.XPDataView newDataView = new InheritedControls.XPDataView();

                foreach (DataViewProperty property in props)
                {
                    if (!itemsToRemove.Contains(property.Name))
                    {
                        newDataView.Properties.Add(property);
                    }

                }

                xpDataView = newDataView;

            }

            foreach (DataViewProperty item in xpDataView.Properties)
            {

                if (strFields == "")
                {
                    if (prefix != null && !item.Name.ToString().Contains("."))
                        strFields += prefix + item.Name.ToString();
                    else
                        strFields += item.Name.ToString();
                }
                else
                {
                    if (prefix != null && !item.Name.ToString().Contains("."))
                        strFields += ", " + prefix + item.Name.ToString();
                    else
                        strFields += ", " + item.Name.ToString();
                }

            }


            return strFields;

        }




        #endregion




        #region "System Defaults"

        //public static Controls.SMSServiceReference.GSMSMSServiceClient SMSClient
        //{
        //    get;
        //    set;
        //}


        //Declare the GSMSMS object
        public static lcgsmSMSLib.GSMSMS objSMS;
        public static bool IsModemPresent
        {
            get;
            set;
        }




        public static object SMSClient
        {
            get;
            set;
        }

        public static bool IsUpdateInventoryOnSales
        {
            get;
            set;
        }

        public static bool IsUpdateSubsidiaryLedgersUponChecked
        {
            get;
            set;
        }
        //public object dataServiceClient
        //{ 
        //    get;
        //    set;

        //}
        public static MSSqlConnectionProvider DefaultDatabaseConnectionProvider
        {
            get;
            set;
        }

        public static bool ExplicitTransactionIsInProgress
        {
            get; set;
        }

        public static bool IsDoNotLoadLayout
        {
            get;
            set;
        }

        public static System.Data.SqlClient.SqlConnection DefaultSqlConnection
        {
            get; set;
        }


        private static string _settingsFolder = "";


        public static int HostBranchId
        {
            get;
            set;
        }

        public static string SettingsFolder
        {
            get { return _settingsFolder; }
            set { _settingsFolder = value; }
        }

        public static Enterprise.Types.Generated.XPO.Payroll.User LoggedUser
        {
            get;
            set;
        }
        public static bool IsConfigure
        {
            get { return _IsAdmin; }
            set
            {
                _IsAdmin = value;
            }
        }

        public static bool IsDoNotHideNotAllowedItems
        {
            get;
            set;
        }

        public static bool IsPrintEpsonOnly
        {
            get { return _IsPrintEpsonOnly; }
            set
            {
                _IsPrintEpsonOnly = value;
            }
        }

        public static bool IsFrontEndForFood
        {
            get { return isFrontEndForFood; }
            set
            {
                isFrontEndForFood = value;
            }
        }

        public static bool IsUseVAT
        {
            get; set;
        }

        public static decimal VAT_InputRate
        {
            get { return vAT_InputRate; }
            set
            {
                vAT_InputRate = value;
            }
        }


        public static decimal VAT_OutputRate
        {
            get { return vAT_OutputRate; }
            set
            {
                vAT_OutputRate = value;
            }
        }

        public static bool IsGiveSeniorCitizenPWDDiscount
        {
            get;
            set;
        }

        public static decimal DiscountRate
        {
            get;
            set;
        }

        public static bool IsUseBranch
        {
            get { return isUseBranch; }
            set
            {
                isUseBranch = value;
            }
        }


        public static bool IsUseMember
        {
            get { return isUseMember; }
            set
            {
                isUseMember = value;
            }
        }


        public static bool IsUseSubsidiary
        {
            get { return isUseSubsidiary; }
            set
            {
                isUseSubsidiary = value;
            }
        }

        public static string CV_Filename
        {
            get { return cV_Filename; }
            set
            {
                cV_Filename = value;
            }
        }


        public static string PO_Filename
        {
            get { return pO_Filename; }
            set
            {
                pO_Filename = value;
            }
        }



        public static string DefaultUserName
        {
            get;
            set;
        }
        public static string DefaultPassword
        {
            get;
            set;
        }

        public static bool IsKeepUsernamePassword
        {
            get;
            set;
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

        public static string LocalServerName
        {
            get;
            set;
        }

        public static string LocalDatabaseName
        {
            get;
            set;
        }


        public static string LocalUserName
        {
            get;
            set;
        }

        public static string LocalPassword
        {
            get;
            set;
        }

        public static Session LocalSession
        {
            get;
            set;
        }

        public static SecurityLog SecurityLog
        {
            get;
            set;
        }

        public static Personnel LoggedPersonnel
        {
            get { return _LoggedPersonnel; }
            set
            {
                _LoggedPersonnel = value;
            }
        }

        public static int DefaultPageWidth
        {
            get;
            set;
        }

        public static Company DefaultCompany
        {
            get { return _DefaultCompany; }
            set
            {
                _DefaultCompany = value;
            }
        }
        public static ContactInfo CompanyContactInfo
        {
            get; set;
        }
        public static ContactInfo BranchContactInfo
        {
            get; set;
        }
        public static Branch DefaultBranch
        {
            get { return _DefaultBranch; }
            set
            {
                _DefaultBranch = value;
            }
        }

        public static DateTime StartDate
        {
            get;
            set;
        }

        public static DateTime EndDate
        {
            get;
            set;
        }

        #region "Payroll Settings"



        public static int PayslipDoubleWidth
        {
            get;
            set;
        }

        public static int PayslipDoubleHeight
        {
            get;
            set;
        }

        public static int PayslipDoubleLeftMargin
        {
            get;
            set;
        }

        public static int PayslipDoubleRightMargin
        {
            get;
            set;
        }


        public static int PayslipDoubleTopMargin
        {
            get;
            set;
        }

        public static int PayslipDoubleBottomMargin
        {
            get;
            set;
        }



        public static int PayslipSingleWidth
        {
            get;
            set;
        }

        public static int PayslipSingleHeight
        {
            get;
            set;
        }


        public static int PayslipSingleLeftMargin
        {
            get;
            set;
        }

        public static int PayslipSingleRightMargin
        {
            get;
            set;
        }


        public static int PayslipSingleTopMargin
        {
            get;
            set;
        }

        public static int PayslipSingleBottomMargin
        {
            get;
            set;
        }



        #endregion "Payroll Settings"


        //public static string PersonnelPhotoURL
        //{
        //    get;
        //    set;
        //}



        #endregion "System Defaults"

        #region "Accounting"


        public static decimal CreditableTaxWithheld_2307_Rate { get; set; }
        public static decimal FinalTaxWithheld_2306_Rate { get; set; }

        public static int CreditableTaxWithheld_2307_AccountId { get; set; }
        public static int FinalTaxWithheld_2306_AccountId { get; set; }



        public static bool IsDoNotUpdateSubsidiaryLedgers
        {
            get;
            set;
        }

        public static int? DefaultAccountsReceivableNonTradeConfigId
        {
            get;
            set;
        }
        public static int? DefaultAccountsReceivableTradeConfigId
        {
            get;
            set;
        }

        public static bool IsDoNotChangeTransactionDate
        {
            get;
            set;
        }

        public static bool IsSuppressShowingOfVoucherSignature
        {
            get;
            set;
        }


        public static Enterprise.Types.GeneratedTypes.XPO.CompanyAccountingSetup CompanyAccountSetup
        {
            get { return _CompanyAccountSetup; }
            set
            {
                _CompanyAccountSetup = value;
            }
        }

        public static Cashier LoggedCashier
        { get; set; }

        public static SelectedData GetVoucherHeaderView(string WhereClause = "")
        {
            string strSQL = "SELECT VoucherHeader.DocumentId, VoucherHeader.VoucherId, VoucherHeader.VoucherNumber, VoucherHeader.Name, VoucherHeader.TransactionDate, " +
                            "VoucherHeader.Particulars, VoucherHeader.PreparedBy, VoucherHeader.JournalHeaderId, VoucherHeader.TransactionId, VoucherHeader.IsCancelled, VoucherHeader.IsValidated," +
            " VoucherHeader.ContactId, VoucherHeader.ClientId, VoucherHeader.ProviderId, VoucherHeader.CustomerId, VoucherHeader.UserName, VoucherHeader.DatePrepared, " +
             " DocumentType.DocumentTitle, DocumentLog.BranchDocNo AS DocNo, CheckRegister.PayingBank, CheckRegister.CheckNumber, CheckRegister.Payee, CheckRegister.CheckDate, " +
              "CheckRegister.CheckAmount, Personnel.LastName, Personnel.FirstName, Personnel.NameSuffix, Personnel.MiddleName, DocumentType.DocCode, CheckRegister.BankId, " +
              "VoucherHeader.IsApproved, VoucherHeader.IsHold, VoucherHeader.IsPaid, Personnel.Signature, VoucherHeader.ApprovedBy, CheckRegister.IsCheckPrinted, " +
              "CostCenter.CostCenterName, DocumentLog.BranchId, DocumentLog.CompanyId, Branch.BranchAddress AS CompanyAddress, Branch.BranchName AS CompanyName, IsChecked, CheckedTimeStamp, CheckedBy" +
              " FROM VoucherHeader INNER JOIN " +
              "  DocumentLog ON VoucherHeader.DocumentId = DocumentLog.DocumentId INNER JOIN " +
              " DocumentType ON DocumentLog.DocCode = DocumentType.DocCode INNER JOIN " +
              " Personnel ON DocumentLog.CreatedBy = Personnel.PersonnelId INNER JOIN" +
              " Branch ON DocumentLog.BranchId = Branch.BranchId LEFT OUTER JOIN " +
              " CostCenter ON VoucherHeader.CostCenterId = CostCenter.CostCenterId LEFT OUTER JOIN " +
              " CheckRegister ON VoucherHeader.VoucherId = CheckRegister.VoucherId " +

            //string strSQL = "SELECT " + McREAD.Utilities.MoreFunctions.GetFields(this.xpDataViewSourceFund, "SubsidiaryAccount.") + " FROM SubsidiaryAccount INNER JOIN ChartOfAccount ON SubsidiaryAccount.AccountId=ChartOfAccount.AccountId  WHERE ChartOfAccount.IsCashAccount=1";

            " WHERE " + WhereClause +
            " ORDER BY VoucherHeader.VoucherId DESC";
            return new Session().ExecuteQuery(strSQL);
        }


        public static SelectedData GetVoucherHeaderView2(string strSQL, string WhereClause = "", Session session = null)
        {
            if (session == null)
                session = new Session();
            //string strSQL = "SELECT VoucherHeader.DocumentId, VoucherHeader.VoucherId, VoucherHeader.VoucherNumber, VoucherHeader.Name, VoucherHeader.TransactionDate, " +
            //                "VoucherHeader.Particulars, VoucherHeader.PreparedBy, VoucherHeader.JournalHeaderId, VoucherHeader.TransactionId, VoucherHeader.IsCancelled, VoucherHeader.IsValidated," +
            //" VoucherHeader.ContactId, VoucherHeader.ClientId, VoucherHeader.ProviderId, VoucherHeader.CustomerId, VoucherHeader.UserName, VoucherHeader.DatePrepared, " +
            // " DocumentType.DocumentTitle, DocumentLog.BranchDocNo AS DocNo, CheckRegister.PayingBank, CheckRegister.CheckNumber, CheckRegister.Payee, CheckRegister.CheckDate, " +
            //  "CheckRegister.CheckAmount, Personnel.LastName, Personnel.FirstName, Personnel.NameSuffix, Personnel.MiddleName, DocumentType.DocCode, CheckRegister.BankId, " +
            //  "VoucherHeader.IsApproved, VoucherHeader.IsHold, VoucherHeader.IsPaid, Personnel.Signature, VoucherHeader.ApprovedBy, CheckRegister.IsCheckPrinted, " +
            //  "CostCenter.CostCenterName, DocumentLog.BranchId, DocumentLog.CompanyId, Branch.BranchAddress AS CompanyAddress, Branch.BranchName AS CompanyName" +
            //  " FROM VoucherHeader INNER JOIN " +
            //  "  DocumentLog ON VoucherHeader.DocumentId = DocumentLog.DocumentId INNER JOIN " +
            //  " DocumentType ON DocumentLog.DocCode = DocumentType.DocCode INNER JOIN " +
            //  " Personnel ON DocumentLog.CreatedBy = Personnel.PersonnelId INNER JOIN" +
            //  " Branch ON DocumentLog.BranchId = Branch.BranchId LEFT OUTER JOIN " +
            //  " CostCenter ON VoucherHeader.CostCenterId = CostCenter.CostCenterId LEFT OUTER JOIN " +
            //  " CheckRegister ON VoucherHeader.VoucherId = CheckRegister.VoucherId " +
            strSQL += " WHERE " + WhereClause +
             " ORDER BY VoucherId DESC";
            return session.ExecuteQuery(strSQL);
        }


        public static bool IsApprovalByAmountAllowed
        {
            get { return isApprovalByAmountAllowed; }
            set
            {
                isApprovalByAmountAllowed = value;
            }
        }


        public static int CustomerIdSelected
        {
            get { return _CustomerIdSelected; }
            set
            {
                _CustomerIdSelected = value;
            }
        }

        public static bool IsCustomerChecked
        {
            get { return _IsAdmin; }
            set
            {
                _IsAdmin = value;
            }
        }

        public static CashRegisterTransactionDetail CashRegisterCashIN(int cashRegisterId, decimal CashInAmount, VoucherHeader voucherHeader, Session session = null, int? voucherDetailId = null, int? documentId = null, bool isModify = false)
        {
            if (session == null)
            { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }

            CashRegisterTransactionDetail lastCashTrans = null;

            CashRegister cashReg = CashRegister.GetByCashRegisterId(Convert.ToInt32(Enterprise.Controls.Globals.DefaultBranch.CashRegisterId));

            if (cashReg.IsOpen)
            {
                if (!isModify)
                    cashReg.CashIN(Enterprise.Controls.Globals.LoggedCashier.CashRegisterId, cashInAmount: CashInAmount);

                decimal previousCashINentry = 0;
                CashRegisterTransactionDetail cashTrans = null;
                if (voucherDetailId != null && isModify)
                {
                    cashTrans = CashRegisterTransactionDetail.GetByVoucherDetailId((int)voucherDetailId);
                    if (cashTrans == null)
                        return null;
                }
                if (cashTrans == null && !isModify)
                    cashTrans = new CashRegisterTransactionDetail();
                else
                {
                    previousCashINentry = cashTrans.CashIN;

                    if (!isModify)
                        return cashTrans;
                    else
                    {
                        if (previousCashINentry == CashInAmount) //do not modify if same amount
                            return cashTrans;
                        if (cashReg.TransactionLogId != cashTrans.TransactionLogId)
                        {
                            MessageBox.Show("Cash Register NOT UPDATED. This sales transaction belongs to previous cash register session.");
                        }
                    }
                }
                if (cashReg.LastCashRegisterTransactionDetailId != null)
                {
                    if (isModify)
                        lastCashTrans = CashRegisterTransactionDetail.GetByCashRegisterTransactionDetailId((int)cashTrans.LastCashRegisterTransactionEntryId);
                    else
                        lastCashTrans = CashRegisterTransactionDetail.GetByCashRegisterTransactionDetailId((int)cashReg.LastCashRegisterTransactionDetailId);
                }
                //cashTrans.AmountTendered = Convert.ToDecimal(this.xctlSalesFooter1.TenderedAmount);
                cashTrans.CashType = "cash"; // this.RadioGroupPaymentForm.EditValue.ToString();                                         //cashTrans.Change = Convert.ToDecimal(this.xctlSalesFooter1.ChangeAmount);
                                             //cashTrans.NetSalesAmount = Convert.ToDecimal(this.xctlSalesFooter1.NetSales);
                                             //cashTrans.SalesHeaderId = salesHeader.SalesHeaderId;
                cashTrans.CashRegisterId = cashReg.CashRegisterId;
                cashTrans.CashierId = Enterprise.Controls.Globals.LoggedCashier.CashierId;
                cashTrans.DocumentId = voucherHeader.DocumentId;
                cashTrans.CashIN = Convert.ToDecimal(CashInAmount);

                if (lastCashTrans != null)
                {
                    cashTrans.PreviousCashBalance = lastCashTrans.NewCashBalance;
                    cashTrans.CommulativeCashIN = lastCashTrans.CommulativeCashIN + cashTrans.CashIN;
                    cashTrans.CommulativeCashOUT = lastCashTrans.CommulativeCashOUT;
                }
                else
                {
                    cashTrans.PreviousCashBalance = 0;
                    cashTrans.CommulativeCashIN = 0;
                    cashTrans.CommulativeCashOUT = 0;
                }
                cashTrans.NewCashBalance = cashTrans.PreviousCashBalance + cashTrans.CashIN;
                cashTrans.TransactionLogId = cashReg.TransactionLogId;
                cashTrans.VoucherDetailId = Convert.ToInt32(voucherDetailId);
                if (!isModify)
                    if (lastCashTrans != null)
                        cashTrans.LastCashRegisterTransactionEntryId = lastCashTrans.CashRegisterTransactionEntryID;
                cashTrans.Save();
                cashTrans.Reload();

                if (isModify)
                {
                    if (cashReg.TransactionLogId == cashTrans.TransactionLogId) //same cashregister session
                    {
                        cashReg.CashIN(Enterprise.Controls.Globals.LoggedCashier.CashRegisterId, cashInAmount: CashInAmount - previousCashINentry);
                    }
                }
                else
                {
                    cashReg.LastCashRegisterTransactionDetailId = cashTrans.CashRegisterTransactionEntryID; ;
                    cashReg.Save();
                    cashReg.Reload();
                }

                voucherHeader.CashRegisterTransactionEntryID = cashTrans.CashRegisterTransactionEntryID;
                voucherHeader.Save();
                voucherHeader.Reload();

                return cashTrans;
            }
            else
                return null;
        }

        public static CashRegisterTransactionDetail CashRegisterCashOUT(int cashRegisterId, decimal CashOutAmount, VoucherHeader voucherHeader, Session session = null, int? voucherDetailId = null)
        {
            if (session == null)
            { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }

            CashRegisterTransactionDetail lastCashTrans = null;
            bool isNew = true;

            CashRegister cashReg = CashRegister.GetByCashRegisterId(Convert.ToInt32(Enterprise.Controls.Globals.DefaultBranch.CashRegisterId));

            if (cashReg.IsOpen)
            {
                cashReg.CashOUT(Enterprise.Controls.Globals.LoggedCashier.CashRegisterId, cashOutAmount: CashOutAmount);

                if (cashReg.LastCashRegisterTransactionDetailId != null)
                    lastCashTrans = CashRegisterTransactionDetail.GetByCashRegisterTransactionDetailId((int)cashReg.LastCashRegisterTransactionDetailId);
                //CashRegisterTransactionDetail cashTrans = new CashRegisterTransactionDetail();

                CashRegisterTransactionDetail cashTrans = null;
                if (voucherDetailId != null)
                {
                    cashTrans = CashRegisterTransactionDetail.GetByVoucherDetailId((int)voucherDetailId);
                }
                if (cashTrans == null)
                    cashTrans = new CashRegisterTransactionDetail();
                else
                {
                    isNew = false;
                    return cashTrans;
                }

                //cashTrans.AmountTendered = Convert.ToDecimal(this.xctlSalesFooter1.TenderedAmount);
                cashTrans.CashType = "cash"; // this.RadioGroupPaymentForm.EditValue.ToString();                                         //cashTrans.Change = Convert.ToDecimal(this.xctlSalesFooter1.ChangeAmount);
                                             //cashTrans.NetSalesAmount = Convert.ToDecimal(this.xctlSalesFooter1.NetSales);
                                             //cashTrans.SalesHeaderId = salesHeader.SalesHeaderId;
                cashTrans.CashRegisterId = cashReg.CashRegisterId;
                cashTrans.CashierId = Enterprise.Controls.Globals.LoggedCashier.CashierId;
                cashTrans.DocumentId = voucherHeader.DocumentId;
                cashTrans.CashOUT = Convert.ToDecimal(CashOutAmount);
                if (lastCashTrans != null && isNew)
                {
                    cashTrans.PreviousCashBalance = lastCashTrans.NewCashBalance;
                    cashTrans.CommulativeCashIN = lastCashTrans.CommulativeCashIN;
                    cashTrans.CommulativeCashOUT = lastCashTrans.CommulativeCashOUT + cashTrans.CashOUT; ;
                }
                else
                {
                    cashTrans.PreviousCashBalance = 0;
                    cashTrans.CommulativeCashIN = 0;
                    cashTrans.CommulativeCashOUT = 0;
                }
                cashTrans.NewCashBalance = cashTrans.PreviousCashBalance - cashTrans.CashOUT;
                cashTrans.TransactionLogId = cashReg.TransactionLogId;
                cashTrans.VoucherDetailId = Convert.ToInt32(voucherDetailId);
                if (lastCashTrans != null)
                    if (lastCashTrans != null)
                        cashTrans.LastCashRegisterTransactionEntryId = Convert.ToInt32(lastCashTrans.CashRegisterTransactionEntryID);
                cashTrans.Save();
                cashTrans.Reload();


                cashReg.LastCashRegisterTransactionDetailId = cashTrans.CashRegisterTransactionEntryID; ;
                cashReg.Save();
                cashReg.Reload();

                voucherHeader.CashRegisterTransactionEntryID = cashTrans.CashRegisterTransactionEntryID;
                voucherHeader.Save();
                voucherHeader.Reload();

                return cashTrans;
            }
            else
                return null;
        }


        public static List<Globals.StockReceivingCostingInfoByPO> GetTotalByPurchaseOrder(this EnterpriseDataset enterpriseDataset)
        {
            var count = enterpriseDataset.StockTransactionDetail.Rows.Count;
            foreach (DataRow row in enterpriseDataset.StockTransactionDetail.Rows)
            {
                if (Convert.IsDBNull(row["IsSelected"]))
                    row["IsSelected"] = false;

                if (Convert.IsDBNull(row["VoucherId"]))
                {
                    row["VoucherId"] = 0;
                }
                else
                {
                    var vHeader = VoucherHeader.GetByVoucherId(Convert.ToInt32(row["VoucherId"]));
                    if (vHeader != null)
                        if (vHeader.IsCancelled)
                        {
                            row["VoucherId"] = 0;
                        }
                }

                if (Convert.IsDBNull(row["PurchaseOrderId"]))
                {
                    row["PurchaseOrderId"] = 0;
                }
                if (Convert.IsDBNull(row["PurchaseRequestBranchId"]))
                {
                    row["PurchaseRequestBranchId"] = 0;
                }
                if (Convert.IsDBNull(row["LiquidationVoucherId"]))
                {
                    row["LiquidationVoucherId"] = 0;
                }
                else
                {
                    var vHeader = VoucherHeader.GetByVoucherId(Convert.ToInt32(row["LiquidationVoucherId"]));
                    if (vHeader != null)
                        if (vHeader.IsCancelled)
                        {
                            row["LiquidationVoucherId"] = 0;
                        }
                }
                if (Convert.IsDBNull(row["Quantity"]))
                {
                    row["Quantity"] = 0;
                }
                if (Convert.IsDBNull(row["VAT_InputAmount"]))
                {
                    row["VAT_InputAmount"] = 0;
                }
                if (Convert.IsDBNull(row["Discount"]))
                {
                    row["Discount"] = 0;
                }
                if (Convert.IsDBNull(row["FreightIn"]))
                {
                    row["FreightIn"] = 0;
                }
                if (Convert.IsDBNull(row["StockReceiptDetailId"]))
                {
                    row["StockReceiptDetailId"] = 0;
                }
                if (Convert.IsDBNull(row["CostCenterId"]))
                {
                    row["CostCenterId"] = 0;
                }
            }

            //linQ to group by requesting branch Id
            var query0 = from StockTransactionDetail in enterpriseDataset.StockTransactionDetail.AsEnumerable()
                         where StockTransactionDetail.Field<Decimal>("Quantity") > 0 && StockTransactionDetail.Field<int>("PurchaseOrderId") > 0
                         group StockTransactionDetail by new
                         {
                             StockTransactionDetail.PurchaseOrderId,
                             StockTransactionDetail.PurchaseRequestBranchId,
                             StockTransactionDetail.CostCenterId,
                             StockTransactionDetail.VoucherId
                         };

            //LINQ to combine items with the same requesting branch
            var query1 = query0.Select(c => new
            {
                PurchaseOrderId = c.Key.PurchaseOrderId,
                PurchaseRequestBranchId = c.Key.PurchaseRequestBranchId,
                CostCenterId = c.Key.CostCenterId,
                VoucherId = c.Key.VoucherId,
                PurchaseOrderStockIds = string.Join(", ", c.Select(x => string.Format("{0:00000000}", x.Field<int>("PurchaseOrderStockId")) + ":" + string.Format("{0:#########}", x.Field<int>("VoucherId")))), //No uses yet for field VoucherId
                StockReceiptDetailIds = string.Join(", ", c.Select(x => string.Format("{0:00000000}", x.Field<int>("StockReceiptDetailId")))),
                LiquidationVoucherIds = string.Join(", ", c.Select(x => string.Format("{0:00000000}", x.Field<int>("LiquidationVoucherId")))),
                Description2 = string.Join(", ", c.Select(x => "PO Item ID" +
                "#" + string.Format("{0:######}", x.Field<int>("PurchaseOrderStockId")) + " Desc: (" + x.Field<decimal>("Quantity").ToString("###,### ") + x.Field<string>("UnitOfMeasure").Trim() + ") " + x.Field<string>("Description").ToString().Trim() + " Cost: " + string.Format("{0:n2}", x.Field<decimal>("TotalCostTaxIncluded"))))
            });

            var prQuery = from StockTransactionDetail in enterpriseDataset.StockTransactionDetail.AsEnumerable()
                          join itemDescription in query1 on new { StockTransactionDetail.PurchaseOrderId, StockTransactionDetail.PurchaseRequestBranchId, StockTransactionDetail.CostCenterId, StockTransactionDetail.VoucherId } equals new { itemDescription.PurchaseOrderId, itemDescription.PurchaseRequestBranchId, itemDescription.CostCenterId, itemDescription.VoucherId }
                          where StockTransactionDetail.Field<Decimal>("Quantity") > 0// && StockTransactionDetail.Field<int>("PurchaseOrderId") > 0
                          group StockTransactionDetail by new
                          {
                              StockTransactionDetail.PurchaseOrderId,
                              StockTransactionDetail.PurchaseRequestBranchId,
                              StockTransactionDetail.CostCenterId,
                              itemDescription.VoucherId,
                              itemDescription.PurchaseOrderStockIds,
                              itemDescription.Description2,
                              itemDescription.StockReceiptDetailIds,
                              itemDescription.LiquidationVoucherIds
                          }
                          into g
                          select new
                          {
                              PurchasePrderId = g.Key.PurchaseOrderId,
                              PurchaseRequestBranchId = g.Key.PurchaseRequestBranchId,
                              CostCenterId = g.Key.CostCenterId,
                              VoucherId = g.Key.VoucherId,
                              PurchaseOrderStockIdAndPrepaymentVoucherId = g.Key.PurchaseOrderStockIds,
                              StockReceiptDetailIds = g.Key.StockReceiptDetailIds,
                              LiquidationVoucherIds = g.Key.LiquidationVoucherIds,
                              ItemDescription = g.Key.Description2,
                              TotalCost = g.Sum(order => order.Field<decimal>("TotalCost")),
                              TotalCostTaxExcluded = g.Sum(order => order.Field<decimal>("TotalCostTaxExcluded")),
                              TotalCostTaxIncluded = g.Sum(order => order.Field<decimal>("TotalCostTaxIncluded")),
                              VAT_InputAmount = g.Sum(order => order.Field<decimal>("VAT_InputAmount")),
                              Discount = g.Sum(order => order.Field<decimal>("Discount")),
                              FreightIn = g.Sum(order => order.Field<decimal>("FreightIn"))
                          };

            var costingInfo = new List<Globals.StockReceivingCostingInfo>();
            bool IsPresent = false;

            int prCount = 0;
            foreach (var rrItem in prQuery)
            {
                var costingItemInfo = new Globals.StockReceivingCostingInfo();
                IsPresent = true;
                costingItemInfo.PurchaseOrderId = rrItem.PurchasePrderId;
                costingItemInfo.PurchaseRequestBranchId = rrItem.PurchaseRequestBranchId;
                costingItemInfo.PurchaseOrderStockIdAndPrepaymentVoucherId = rrItem.PurchaseOrderStockIdAndPrepaymentVoucherId;
                costingItemInfo.StockReceiptDetailIds = rrItem.StockReceiptDetailIds;
                costingItemInfo.LiquidationVoucherIds = rrItem.LiquidationVoucherIds;
                costingItemInfo.ItemDescription = rrItem.ItemDescription;
                costingItemInfo.TotalCost = rrItem.TotalCost;
                costingItemInfo.TotalCostTaxExcluded = rrItem.TotalCostTaxExcluded;
                costingItemInfo.TotalCostTaxIncluded = rrItem.TotalCostTaxIncluded;
                costingItemInfo.VAT_InputAmount = rrItem.VAT_InputAmount;
                costingItemInfo.Discount = rrItem.Discount;
                costingItemInfo.FreightIn = rrItem.FreightIn;
                costingItemInfo.CostCenterId = rrItem.CostCenterId;
                costingItemInfo.VoucherId = rrItem.VoucherId;
                costingInfo.Add(costingItemInfo);
                prCount++;
            }

            var rrPOQuery = from costingPOItemInfo in costingInfo
                            group costingPOItemInfo by new
                            {
                                costingPOItemInfo.PurchaseOrderId,
                                costingPOItemInfo.PurchaseRequestBranchId,
                                costingPOItemInfo.CostCenterId,
                                costingPOItemInfo.VoucherId
                            }
                            into h
                            select new
                            {
                                PurchaseOrderId = h.Key.PurchaseOrderId,
                                PurchaseRequestBranchId = h.Key.PurchaseRequestBranchId,
                                CostCenterId = h.Key.CostCenterId,
                                VoucherId = h.Key.VoucherId,
                                TotalCost = h.Sum(order => order.TotalCost),
                                TotalCostTaxExcluded = h.Sum(order => order.TotalCostTaxExcluded),
                                TotalCostTaxIncluded = h.Sum(order => order.TotalCostTaxIncluded),
                                VAT_InputAmount = h.Sum(order => order.VAT_InputAmount),
                                Discount = h.Sum(order => order.Discount),
                                FreightIn = h.Sum(order => order.FreightIn)
                            };

            var costingPOInfoList = new List<Globals.StockReceivingCostingInfoByPO>();

            foreach (var rrPOitem in rrPOQuery)
            {
                var costingPOInfo = new Globals.StockReceivingCostingInfoByPO();
                costingPOInfo.PurchaseOrderId = rrPOitem.PurchaseOrderId;
                costingPOInfo.PurchaseRequestBranchId = rrPOitem.PurchaseRequestBranchId;

                costingPOInfo.TotalCost = rrPOitem.TotalCost;
                costingPOInfo.TotalCostTaxExcluded = rrPOitem.TotalCostTaxExcluded;
                costingPOInfo.TotalCostTaxIncluded = rrPOitem.TotalCostTaxIncluded;
                costingPOInfo.VAT_InputAmount = rrPOitem.VAT_InputAmount;
                costingPOInfo.Discount = rrPOitem.Discount;
                costingPOInfo.FreightIn = rrPOitem.FreightIn;
                costingPOInfo.CostCenterId = rrPOitem.CostCenterId;
                costingPOInfo.VoucherId = rrPOitem.VoucherId;

                var costingInfo2 = new List<Globals.StockReceivingCostingInfo>();
                //bool IsPresent = false;

                foreach (var rrItem in costingInfo)
                {
                    if (rrItem.PurchaseOrderId == rrPOitem.PurchaseOrderId && rrItem.PurchaseRequestBranchId == rrPOitem.PurchaseRequestBranchId && rrItem.CostCenterId == rrPOitem.CostCenterId && rrItem.VoucherId == rrPOitem.VoucherId)
                    {
                        var costingItemInfo = new Globals.StockReceivingCostingInfo();
                        IsPresent = true;
                        costingItemInfo.PurchaseOrderId = rrItem.PurchaseOrderId;
                        costingItemInfo.PurchaseRequestBranchId = rrItem.PurchaseRequestBranchId;
                        costingItemInfo.PurchaseOrderStockIdAndPrepaymentVoucherId = rrItem.PurchaseOrderStockIdAndPrepaymentVoucherId;
                        costingItemInfo.StockReceiptDetailIds = rrItem.StockReceiptDetailIds;
                        costingItemInfo.LiquidationVoucherIds = rrItem.LiquidationVoucherIds;
                        costingItemInfo.ItemDescription = rrItem.ItemDescription;
                        costingItemInfo.TotalCost = rrItem.TotalCost;
                        costingItemInfo.TotalCostTaxExcluded = rrItem.TotalCostTaxExcluded;
                        costingItemInfo.TotalCostTaxIncluded = rrItem.TotalCostTaxIncluded;
                        costingItemInfo.VAT_InputAmount = rrItem.VAT_InputAmount;
                        costingItemInfo.Discount = rrItem.Discount;
                        costingItemInfo.FreightIn = rrItem.FreightIn;
                        costingItemInfo.VoucherId = rrItem.VoucherId;
                        costingItemInfo.CostCenterId = rrItem.CostCenterId;

                        costingInfo2.Add(costingItemInfo);
                    }
                }

                costingPOInfo.StockPOItems = costingInfo2;
                costingPOInfoList.Add(costingPOInfo);
            }

            return IsPresent ? costingPOInfoList : null;
        }



        public static List<Globals.StockReceivingCostingInfoBySalesInvoice> GetTotalBySalesInvoice(this EnterpriseDataset enterpriseDataset)
        {
            var count = enterpriseDataset.StockTransactionDetail.Rows.Count;
            foreach (DataRow row in enterpriseDataset.StockTransactionDetail.Rows)
            {
                if (Convert.IsDBNull(row["IsSelected"]))
                    row["IsSelected"] = false;

                if (Convert.IsDBNull(row["VoucherId"]))
                {
                    row["VoucherId"] = 0;
                }
                else
                {
                    var vHeader = VoucherHeader.GetByVoucherId(Convert.ToInt32(row["VoucherId"]));
                    if (vHeader != null)
                        if (vHeader.IsCancelled)
                        {
                            row["VoucherId"] = 0;
                        }
                }

                if (Convert.IsDBNull(row["SalesHeaderId"]))
                {
                    row["SalesHeaderId"] = 0;
                }
                if (Convert.IsDBNull(row["PurchaseRequestBranchId"]))
                {
                    row["PurchaseRequestBranchId"] = 0;
                }


                if (Convert.IsDBNull(row["AdjustmentVoucherId"]))
                {
                    row["AdjustmentVoucherId"] = 0;
                }
                else
                {
                    var vHeader = VoucherHeader.GetByVoucherId(Convert.ToInt32(row["AdjustmentVoucherId"]));
                    if (vHeader != null)
                        if (vHeader.IsCancelled)
                        {
                            row["AdjustmentVoucherId"] = 0;
                        }
                }



                if (Convert.IsDBNull(row["Quantity"]))
                {
                    row["Quantity"] = 0;
                }

                if (Convert.IsDBNull(row["VAT_InputAmount"]))
                {
                    row["VAT_InputAmount"] = 0;
                }

                if (Convert.IsDBNull(row["VAT_OutputAmount"]))
                {
                    row["VAT_OutputAmount"] = 0;
                }

                if (Convert.IsDBNull(row["Discount"]))
                {
                    row["Discount"] = 0;
                }

                if (Convert.IsDBNull(row["FreightIn"]))
                {
                    row["FreightIn"] = 0;
                }

                if (Convert.IsDBNull(row["FreightOut"]))
                {
                    row["FreightOut"] = 0;
                }

                if (Convert.IsDBNull(row["StockReceiptDetailId"]))
                {
                    row["StockReceiptDetailId"] = 0;
                }

                if (Convert.IsDBNull(row["SalesReturnDetailId"]))
                {
                    row["SalesReturnDetailId"] = 0;
                }

                if (Convert.IsDBNull(row["SalesDetailId"]))
                {
                    row["SalesDetailId"] = 0;
                }


                if (Convert.IsDBNull(row["CostCenterId"]))
                {
                    row["CostCenterId"] = 0;
                }
            }

            //linQ to group by requesting branch Id
            var query0 = from StockTransactionDetail in enterpriseDataset.StockTransactionDetail.AsEnumerable()
                         where StockTransactionDetail.Field<Decimal>("Quantity") > 0 && StockTransactionDetail.Field<int>("SalesHeaderId") > 0
                         group StockTransactionDetail by new
                         {
                             StockTransactionDetail.SalesHeaderId,
                             //StockTransactionDetail.SalesReturnDetailId,
                             StockTransactionDetail.CostCenterId,
                             StockTransactionDetail.VoucherId
                         };

            //LINQ to combine items with the same requesting branch
            var query1 = query0.Select(c => new
            {
                SalesHeaderId = c.Key.SalesHeaderId,
                // PurchaseRequestBranchId = c.Key.PurchaseRequestBranchId,
                CostCenterId = c.Key.CostCenterId,
                VoucherId = c.Key.VoucherId,
                SalesDetailIds = string.Join(", ", c.Select(x => string.Format("{0:00000000}", x.Field<int>("SalesDetailId")) + ":" + string.Format("{0:#########}", x.Field<int>("VoucherId")))), //No uses yet for field VoucherId
                SalesReturnDetailIds = string.Join(", ", c.Select(x => string.Format("{0:00000000}", x.Field<int>("SalesReturnDetailId")))),
                SalesVoucherIds = string.Join(", ", c.Select(x => string.Format("{0:00000000}", x.Field<int>("VoucherId")))),
                AdjustmentVoucherIds = string.Join(", ", c.Select(x => string.Format("{0:00000000}", x.Field<int>("AdjustmentVoucherId")))),
                Description2 = string.Join(", ", c.Select(x => "Sales Item ID" +
                "#" + string.Format("{0:######}", x.Field<int>("SalesDetailId")) + " Desc: (" + x.Field<decimal>("Quantity").ToString("###,### ") + x.Field<string>("UnitOfMeasure").Trim() + ") " + x.Field<string>("Description").ToString().Trim() + " Cost: " + string.Format("{0:n2}", x.Field<decimal>("TotalCostTaxIncluded")) + " Total Price: " + string.Format("{0:n2}", x.Field<decimal>("TotalPriceTaxIncluded"))))
            });

            var srQuery = from StockTransactionDetail in enterpriseDataset.StockTransactionDetail.AsEnumerable()
                          join itemDescription in query1 on new { StockTransactionDetail.SalesHeaderId, StockTransactionDetail.CostCenterId, StockTransactionDetail.VoucherId } equals new { itemDescription.SalesHeaderId, itemDescription.CostCenterId, itemDescription.VoucherId }
                          where StockTransactionDetail.Field<Decimal>("Quantity") > 0// && StockTransactionDetail.Field<int>("PurchaseOrderId") > 0
                          group StockTransactionDetail by new
                          {
                              StockTransactionDetail.SalesHeaderId,
                              StockTransactionDetail.CostCenterId,
                              itemDescription.VoucherId,
                              itemDescription.SalesDetailIds,
                              itemDescription.Description2,
                              itemDescription.SalesReturnDetailIds,
                              itemDescription.SalesVoucherIds,
                              itemDescription.AdjustmentVoucherIds,

                          }
                          into g
                          select new
                          {
                              SalesHeaderId = g.Key.SalesHeaderId,
                              SalesReturnDetailIds = g.Key.SalesReturnDetailIds,
                              CostCenterId = g.Key.CostCenterId,
                              VoucherId = g.Key.VoucherId,
                              SalesDetailIds = g.Key.SalesDetailIds,
                              AdjustmentVoucherIds = g.Key.AdjustmentVoucherIds,
                              ItemDescription = g.Key.Description2,
                              TotalCost = g.Sum(order => order.Field<decimal>("TotalCost")),
                              TotalCostTaxExcluded = g.Sum(order => order.Field<decimal>("TotalCostTaxExcluded")),
                              TotalCostTaxIncluded = g.Sum(order => order.Field<decimal>("TotalCostTaxIncluded")),
                              TotalPrice = g.Sum(order => order.Field<decimal>("TotalPrice")),
                              TotalPriceTaxExcluded = g.Sum(order => order.Field<decimal>("TotalPriceTaxExcluded")),
                              TotalPriceTaxIncluded = g.Sum(order => order.Field<decimal>("TotalPriceTaxIncluded")),
                              VAT_OutputAmount = g.Sum(order => order.Field<decimal>("VAT_OutputAmount")),
                              Discount = g.Sum(order => order.Field<decimal>("Discount")),
                              FreightOut = g.Sum(order => order.Field<decimal>("FreightOut"))
                          };

            var costingInfo = new List<Globals.StockReceivingCostingInfo>();
            bool IsPresent = false;

            int prCount = 0;
            foreach (var srItem in srQuery)
            {
                var costingItemInfo = new Globals.StockReceivingCostingInfo();
                IsPresent = true;
                costingItemInfo.SalesHeaderId = srItem.SalesHeaderId;
                costingItemInfo.SalesReturnDetailIds = srItem.SalesReturnDetailIds;
                //costingItemInfo.AR_VoucherIds = rrItem.AR_VoucherIds;
                costingItemInfo.SalesDetailIds = srItem.SalesDetailIds;
                costingItemInfo.AdjustmentVoucherIds = srItem.AdjustmentVoucherIds;
                costingItemInfo.ItemDescription = srItem.ItemDescription;
                costingItemInfo.TotalCost = srItem.TotalCost;
                costingItemInfo.TotalCostTaxExcluded = srItem.TotalCostTaxExcluded;
                costingItemInfo.TotalCostTaxIncluded = srItem.TotalCostTaxIncluded;
                costingItemInfo.TotalPrice = srItem.TotalPrice;
                costingItemInfo.TotalPriceTaxExcluded = srItem.TotalPriceTaxExcluded;
                costingItemInfo.TotalPriceTaxIncluded = srItem.TotalPriceTaxIncluded;
                costingItemInfo.VAT_OutputAmount = srItem.VAT_OutputAmount;
                costingItemInfo.Discount = srItem.Discount;
                costingItemInfo.FreightOut = srItem.FreightOut;
                costingItemInfo.CostCenterId = srItem.CostCenterId;
                costingItemInfo.VoucherId = srItem.VoucherId;
                costingInfo.Add(costingItemInfo);
                prCount++;
            }

            var rrSalesReturnQuery = from costingSalesItemInfo in costingInfo
                                     group costingSalesItemInfo by new
                                     {
                                         costingSalesItemInfo.SalesHeaderId,
                                         // costingSalesItemInfo,.PurchaseRequestBranchId,
                                         costingSalesItemInfo.CostCenterId,
                                         costingSalesItemInfo.VoucherId
                                     }
                            into h
                                     select new
                                     {
                                         SalesHeaderId = h.Key.SalesHeaderId,
                                         //PurchaseRequestBranchId = h.Key.PurchaseRequestBranchId,
                                         CostCenterId = h.Key.CostCenterId,
                                         VoucherId = h.Key.VoucherId,
                                         TotalCost = h.Sum(order => order.TotalCost),
                                         TotalCostTaxExcluded = h.Sum(order => order.TotalCostTaxExcluded),
                                         TotalCostTaxIncluded = h.Sum(order => order.TotalCostTaxIncluded),
                                         TotalPrice = h.Sum(order => order.TotalPrice),
                                         TotalPriceTaxExcluded = h.Sum(order => order.TotalPriceTaxExcluded),
                                         TotalPriceTaxIncluded = h.Sum(order => order.TotalPriceTaxIncluded),
                                         VAT_OutputAmount = h.Sum(order => order.VAT_OutputAmount),
                                         Discount = h.Sum(order => order.Discount),
                                         FreightOut = h.Sum(order => order.FreightOut)
                                     };

            var costingSalesInfoList = new List<Globals.StockReceivingCostingInfoBySalesInvoice>();

            foreach (var srSalesItem in rrSalesReturnQuery)
            {
                var costingSalesInfo = new Globals.StockReceivingCostingInfoBySalesInvoice();
                costingSalesInfo.SalesHeaderId = srSalesItem.SalesHeaderId;
                //costingSalesInfo.PurchaseRequestBranchId = srSalesItem.PurchaseRequestBranchId;

                costingSalesInfo.TotalCost = srSalesItem.TotalCost;
                costingSalesInfo.TotalCostTaxExcluded = srSalesItem.TotalCostTaxExcluded;
                costingSalesInfo.TotalCostTaxIncluded = srSalesItem.TotalCostTaxIncluded;
                costingSalesInfo.TotalPrice = srSalesItem.TotalPrice;
                costingSalesInfo.TotalPriceTaxExcluded = srSalesItem.TotalPriceTaxExcluded;
                costingSalesInfo.TotalPriceTaxIncluded = srSalesItem.TotalPriceTaxIncluded;
                costingSalesInfo.VAT_OutputAmount = srSalesItem.VAT_OutputAmount;
                costingSalesInfo.Discount = srSalesItem.Discount;
                costingSalesInfo.FreightOut = srSalesItem.FreightOut;
                costingSalesInfo.CostCenterId = srSalesItem.CostCenterId;
                costingSalesInfo.VoucherId = srSalesItem.VoucherId;

                var costingInfo2 = new List<Globals.StockReceivingCostingInfo>();
                //bool IsPresent = false;

                foreach (var srItem in costingInfo)
                {
                    if (srItem.SalesHeaderId == srSalesItem.SalesHeaderId && srItem.CostCenterId == srSalesItem.CostCenterId && srItem.VoucherId == srSalesItem.VoucherId)
                    {
                        var costingItemInfo = new Globals.StockReceivingCostingInfo();
                        IsPresent = true;
                        costingItemInfo.SalesHeaderId = srItem.SalesHeaderId;
                        //costingItemInfo.PurchaseRequestBranchId = srItem.PurchaseRequestBranchId;
                        //costingItemInfo.PurchaseOrderStockIdAndPrepaymentVoucherId = srItem.PurchaseOrderStockIdAndPrepaymentVoucherId;
                        costingItemInfo.SalesDetailIds = srItem.SalesDetailIds;
                        costingItemInfo.CreditMemoVoucherIds = srItem.CreditMemoVoucherIds;
                        costingItemInfo.ItemDescription = srItem.ItemDescription;
                        costingItemInfo.TotalCost = srItem.TotalCost;
                        costingItemInfo.TotalCostTaxExcluded = srItem.TotalCostTaxExcluded;
                        costingItemInfo.TotalCostTaxIncluded = srItem.TotalCostTaxIncluded;
                        costingItemInfo.TotalPrice = srItem.TotalPrice;
                        costingItemInfo.TotalPriceTaxExcluded = srItem.TotalPriceTaxExcluded;
                        costingItemInfo.TotalPriceTaxIncluded = srItem.TotalPriceTaxIncluded;
                        costingItemInfo.VAT_OutputAmount = srItem.VAT_OutputAmount;
                        costingItemInfo.Discount = srItem.Discount;
                        costingItemInfo.FreightOut = srItem.FreightOut;
                        costingItemInfo.VoucherId = srItem.VoucherId;
                        costingItemInfo.CostCenterId = srItem.CostCenterId;

                        costingInfo2.Add(costingItemInfo);
                    }
                }

                costingSalesInfo.StockSalesItems = costingInfo2;
                costingSalesInfoList.Add(costingSalesInfo);
            }

            return IsPresent ? costingSalesInfoList : null;
        }


        public class StockReceivingCostingInfoByPO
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

            public System.Collections.Generic.List<Globals.StockReceivingCostingInfo> StockPOItems
            {
                get;
                set;
            }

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

            public System.Collections.Generic.List<Globals.StockReceivingCostingInfo> StockSalesItems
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

            public int PurchaseOrderId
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
            public decimal TotalPrice { get; set; }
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



        public static void UpdateSubsidiaryLedgers(int VoucherId, Personnel loggedPersonnel, bool IsForced = false)
        {
            VoucherHeader voucherHeader = new VoucherHeader();
            voucherHeader = voucherHeader.Load(VoucherId);
            if ((voucherHeader.IsChecked || voucherHeader.IsValidated || voucherHeader.IsPaid || voucherHeader.IsApproved) && (!voucherHeader.IsCancelled || IsForced))
            {
                using (Enterprise.Controls.xctlAccountDetails xdtls = new Controls.xctlAccountDetails() { Tag = loggedPersonnel })
                {
                    if (voucherHeader.IsCancelled)
                    {
                        xdtls.ReverseEntries(VoucherId);
                        if (voucherHeader.Particulars != null)
                        {
                            if (!voucherHeader.Particulars.Trim().ToUpper().Contains("CANCELLED"))
                                voucherHeader.Particulars = " **CANCELLED** " + voucherHeader.Particulars.Trim();

                        }
                        else
                            voucherHeader.Particulars = " **CANCELLED** ";
                        voucherHeader.Save();
                        voucherHeader.Reload();
                    }
                    else
                        xdtls.LoadEntries(VoucherId);

                    List<Object> returnObjects = xdtls.UpdateSubsidiaryLedgers(ref voucherHeader, IsForce: IsForced);
                    if (returnObjects != null)
                        if (returnObjects.Count > 0)
                        {

                            string AppUsage = System.Configuration.ConfigurationManager.AppSettings["AppUsage"];
                            if (AppUsage != null)
                            {
                                if (AppUsage == "WaterBilling")
                                {
                                    foreach (var item in returnObjects)
                                    {
                                        if (item is AccountsReceivableTrade)
                                        {
                                            AccountsReceivableTrade ar = (AccountsReceivableTrade)item;
                                            ar.IsSurcharged = true;
                                            ar.Save();
                                            ar.Reload();
                                            ar = null;
                                        }
                                    }

                                }
                            }

                        }
                    returnObjects = null;
                }
            }
            voucherHeader = null;


        }

        public static void UpdateSubsidiaryLedgers(int VoucherId, Personnel loggedPersonnel = null)
        {

            VoucherHeader voucherHeader = new VoucherHeader();
            voucherHeader = voucherHeader.Load(VoucherId);

            if (loggedPersonnel == null)
                loggedPersonnel = Globals.LoggedPersonnel;

            if ((voucherHeader.IsApproved && Enterprise.Controls.Globals.IsUpdateSubsidiaryLedgersUponApproval) || (voucherHeader.IsChecked && Enterprise.Controls.Globals.IsUpdateSubsidiaryLedgersUponChecked) || voucherHeader.IsCancelled || voucherHeader.IsPaid || voucherHeader.IsValidated)
            {
                using (Enterprise.Controls.xctlAccountDetails xdtls = new Controls.xctlAccountDetails() { Tag = loggedPersonnel })
                {
                    System.Collections.Generic.List<Object> returnObjects = null;
                    if (voucherHeader.IsCancelled)
                    {

                        xdtls.LoadEntries(VoucherId);
                        //xdtls.ReverseEntries(VoucherId);

                        xdtls.ReverseEntries2();
                        // returnObjects = xdtls.UpdateSubsidiaryLedgers(ref voucherHeader);

                        voucherHeader.Particulars = "**Entries Reversed** " + voucherHeader.Particulars;

                    }
                    else
                        xdtls.LoadEntries(VoucherId);

                    returnObjects = xdtls.UpdateSubsidiaryLedgers(ref voucherHeader);

                    if (returnObjects != null)
                        if (returnObjects.Count > 0)
                        {

                            string AppUsage = System.Configuration.ConfigurationManager.AppSettings["AppUsage"];
                            if (AppUsage != null)
                            {
                                if (AppUsage == "WaterBilling")
                                {
                                    foreach (var item in returnObjects)
                                    {
                                        if (item is AccountsReceivableTrade)
                                        {
                                            AccountsReceivableTrade ar = (AccountsReceivableTrade)item;

                                            if (voucherHeader.IsCancelled)
                                                ar.IsSurcharged = false;
                                            else
                                                ar.IsSurcharged = true;

                                            ar.Save();
                                            ar = null;
                                        }
                                    }

                                }
                            }

                        }
                    returnObjects = null;
                }
                voucherHeader.IsLedgerPosted = true;
                voucherHeader.Save();
                voucherHeader.Reload();
            }
            voucherHeader = null;


        }

        /// <summary>
        /// Fixed not balance debit side. This module will balance the deit side to make it balance
        /// </summary>
        /// <param name="voucherId"></param>

        public static decimal FixVoucherDebitSide(int voucherId)
        {

            XPCollection vDetails = VoucherDetail.GetByVoucherId(voucherId);

            decimal debitTotal = 0;
            decimal creditTotal = 0;
            decimal diff = 0;
            int itemCount = 0;
            int debitItemCount = 0;
            int creditItemCount = 0;

            foreach (VoucherDetail vdtl in vDetails)
            {
                if (vdtl.Debit > 0)
                {
                    debitTotal += vdtl.Debit;
                    debitItemCount++;
                }

                if (vdtl.Credit > 0)
                {
                    creditTotal += vdtl.Credit;
                    creditItemCount++;
                }
                itemCount++;
            }

            diff = debitTotal - creditTotal;

            if (diff < 0 && debitItemCount == 1)
            {
                foreach (VoucherDetail vdtl in vDetails)
                {
                    if (vdtl.Debit > 0)
                    {
                        vdtl.Debit -= diff;
                        vdtl.Save();
                        vdtl.Reload();
                        break;
                    }
                }

            }

            return diff;

        }

        public static bool IsSameAccountInfo(this McREAD.GlobalClasses.VoucherDetail voucherDetail, VoucherDetail accountToCompare, bool hasDebitValue = false, bool hasCreditValue = false)
        {
            bool isSameAccountInfo = false;
            bool isProceed = true;
            //if (voucherDetail.CompanyId == accountToCompare.CompanyId)
            //  if (voucherDetail.HostBranchId == accountToCompare.HostBranchId)

            if (hasDebitValue && voucherDetail.Debit == 0)
                isProceed = false;

            if (hasCreditValue && voucherDetail.Credit == 0)
                isProceed = false;

            if (isProceed)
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
                                                                            if (voucherDetail.CostCenterId == accountToCompare.CostCenterId)
                                                                                if (voucherDetail.SectionId == accountToCompare.SectionId)
                                                                                {
                                                                                    isSameAccountInfo = true;
                                                                                }
            return isSameAccountInfo;
        }

        public static McREAD.GlobalClasses.VoucherDetail GetVoucherDetail(this List<McREAD.GlobalClasses.VoucherDetail> voucherDetailList, VoucherDetail accountToCompare, bool hasDebitValue = false, bool hasCreditValue = false, bool isAppend = false)
        {
            McREAD.GlobalClasses.VoucherDetail outVoucherDetail = null;

            bool isSameAccount = false;
            foreach (McREAD.GlobalClasses.VoucherDetail voucherDetail in voucherDetailList)
            {
                isSameAccount = voucherDetail.IsSameAccountInfo(accountToCompare, hasDebitValue: hasDebitValue, hasCreditValue: hasCreditValue);
                if (isSameAccount)
                {
                    outVoucherDetail = voucherDetail;
                    break;
                }
            }

            if (isSameAccount)
            {
                voucherDetailList.Remove(outVoucherDetail);
            }

            if (!isSameAccount)
            {
                outVoucherDetail = new McREAD.GlobalClasses.VoucherDetail();
            }


            return outVoucherDetail;
        }


        public static VoucherHeader AdjustSalesEntry(VoucherParameter app, bool isNotify = true, bool IsEdit = false, Session session = null)
        {
            if (session == null)
                session = new Session();

            VoucherHeader voucherHeader = null;

            XPCollection ARTrades = null;
            if (AccountsReceivableTrade.IsExist(app.ReferenceDoc, out ARTrades, hostBranchId: Enterprise.Controls.Globals.DefaultBranch.BranchId, session: session, providerId: app.ProviderId, customerId: app.CustomerId, contactId: app.ContactId, personnelId: app.PersonnelId, memberId: app.MemberId, branchId: app.BranchId, subsidiaryAccountId: app.SubsidiaryAccountId))
            {
                if (!IsEdit)
                {
                    if (isNotify)
                    {
                        string msg = "";
                        foreach (AccountsReceivableTrade ap in ARTrades)
                        {
                            string entityName = string.Empty;
                            if (app.ProviderId != null)
                                if (app.ProviderId > 0)
                                {
                                    entityName = Provider.GetByProviderId((int)app.ProviderId, session: session).ProviderName;
                                }
                            if (app.SubsidiaryAccountId != null)
                                if (app.SubsidiaryAccountId > 0)
                                {
                                    entityName = SubsidiaryAccount.GetBySubsidiaryAccountId((int)app.SubsidiaryAccountId, session: session).AccountName;
                                }
                            if (app.CustomerId != null)
                                if (app.CustomerId > 0)
                                {
                                    entityName = Customer.GetByCustomerId((int)app.CustomerId, session: session).CustomerName;
                                }
                            if (app.ClientId != null)
                                if (app.ClientId > 0)
                                {
                                    entityName = Client.GetByClientId((int)app.ClientId, session: session).ClientName;
                                }
                            if (app.ContactId != null)
                                if (app.ContactId > 0)
                                {
                                    entityName = Contact.GetByContactId((int)app.ContactId, session: session).ContactName;
                                }
                            if (app.PersonnelId != null)
                                if (app.PersonnelId > 0)
                                {
                                    entityName = Personnel.GetByPersonnelId((int)app.PersonnelId, session: session).PersonName;
                                }
                            if (app.BranchId != null)
                                if (app.BranchId > 0)
                                {
                                    entityName = Branch.GetByBranchId((int)app.BranchId, session: session).BranchName;
                                }
                            if (app.MemberId != null)
                                if (app.MemberId > 0)
                                {
                                    entityName = Member.GetByMemberId((int)app.MemberId, session: session).MemberName;
                                }


                            // var docNo = DocumentLog.GetByDocumentId((int)ap.DocumentId, session: session);
                            msg += "Ref: " + ap.Reference.Trim();
                            msg += ", Amount: " + string.Format("{0:n2}", ap.Amount);
                            msg += " Customer: " + entityName.ToString().Trim();
                            msg += " TransDate: " + ap.TransactionDate.ToShortDateString() + "\n";
                        }

                        // System.Windows.Forms.MessageBox.Show("Duplicate entry exist. Saving ABORTED", "Duplicate Detected", System.Windows.Forms.MessageBoxButtons.OK);
                        var dialogResult = System.Windows.Forms.MessageBox.Show(msg + "\n ABORT transaction?", "Duplicate Detected", System.Windows.Forms.MessageBoxButtons.YesNo);
                        if (dialogResult == System.Windows.Forms.DialogResult.Yes)
                            return null;

                    }
                }
            }

            {
                xctlVoucherHeader ctlVoucherHeader1 = new xctlVoucherHeader();

                ctlVoucherHeader1.DocCode = "CM";

                if (app.ProviderId > 0)
                {
                    ctlVoucherHeader1.ProviderId = app.ProviderId;

                    var entity = Provider.GetByProviderId((int)app.ProviderId);
                    ctlVoucherHeader1.VoucherHeaderName = entity.ProviderName;
                }

                if (app.CustomerId != null)
                    if (app.CustomerId > 0)
                    {
                        ctlVoucherHeader1.CustomerId = app.CustomerId;

                        var entity = Customer.GetByCustomerId(Convert.ToInt32(app.CustomerId), session: session);
                        ctlVoucherHeader1.VoucherHeaderName = entity.CustomerName;
                    }
                if (app.ClientId != null)
                    if (app.ClientId > 0)
                    {
                        ctlVoucherHeader1.ClientId = app.ClientId;

                        var entity = Client.GetByClientId(Convert.ToInt32(app.ClientId), session: session);
                        ctlVoucherHeader1.VoucherHeaderName = entity.ClientName;
                    }
                if (app.ContactId != null)
                    if (app.ContactId > 0)
                    {
                        ctlVoucherHeader1.ContactId = app.ContactId;

                        var entity = Contact.GetByContactId(Convert.ToInt32(app.ContactId), session: session);
                        ctlVoucherHeader1.VoucherHeaderName = entity.ContactName;
                    }
                if (app.PersonnelId != null)
                    if (app.PersonnelId > 0)
                    {
                        ctlVoucherHeader1.PersonnelId = app.PersonnelId;

                        var entity = Personnel.GetByPersonnelId(Convert.ToInt32(app.PersonnelId), session: session);
                        ctlVoucherHeader1.VoucherHeaderName = entity.PersonName;
                    }
                if (app.MemberId != null)
                    if (app.MemberId > 0)
                    {
                        ctlVoucherHeader1.MemberId = app.MemberId;

                        var entity = Member.GetByMemberId(Convert.ToInt32(app.MemberId), session: session);
                        ctlVoucherHeader1.VoucherHeaderName = entity.MemberName;
                    }

                if (app.BranchId != null)
                    if (app.BranchId > 0)
                    {
                        ctlVoucherHeader1.BranchId = app.BranchId;

                        var entity = Branch.GetByBranchId(Convert.ToInt32(app.BranchId), session: session);
                        ctlVoucherHeader1.VoucherHeaderName = entity.BranchName;
                    }

                if (app.SubsidiaryAccountId != null)
                    if (app.SubsidiaryAccountId > 0)
                    {
                        ctlVoucherHeader1.SubsidiaryAccountId = (int)app.SubsidiaryAccountId;

                        var entity = SubsidiaryAccount.GetBySubsidiaryAccountId(Convert.ToInt32(app.SubsidiaryAccountId), session: session);
                        ctlVoucherHeader1.VoucherHeaderName = entity.AccountName;
                    }

                ctlVoucherHeader1.TransactionDate = app.TransactionDate;

                //if (app.IsFreightOnly)
                //    ctlVoucherHeader1.TotalAmount = Convert.ToDouble(app.FreightInAmount);
                //else
                ctlVoucherHeader1.TotalAmount = Convert.ToDouble(app.TotalAmount);

                ctlVoucherHeader1.Tag = app.SessionUser;

                ctlVoucherHeader1.Particulars = app.Particulars;
                ctlVoucherHeader1.DocReference = app.ReferenceDoc;

                AccountsReceivableTrade ARTrade = null;
                AccountsReceivableTradeLedger ARTradeLedger = null;

                if (app.DocumentId != null)
                {
                    ctlVoucherHeader1.VoucherHeader = VoucherHeader.GetByDocumentId((int)app.DocumentId, session: session);
                    if (ctlVoucherHeader1.VoucherHeader != null)
                    {
                        DocumentLog docLog = DocumentLog.GetByDocumentId((int)app.DocumentId, session: session);
                        //ctlVoucherHeader1.VoucherHeader = ctlVoucherHeader1.Save(VoucherHeader.GetByDocumentId((int)app.DocumentId), "Edit " + docLog.BranchDocNo, isValidated: true, transactionId: app.DRTransactionId, session: session, ReferenceDoc1: app.ReferenceDoc, referenceDoc2: app.ReferenceDoc2);

                        ARTrade = AccountsReceivableTrade.GetByDocumentId((int)app.DocumentId, session: session);
                        if (ARTrade == null)
                        {
                            //voucherHeader = ctlVoucherHeader1.Save("A/R Trade Entry", true, app.DRTransactionId, session: session, ReferenceDoc1: app.ReferenceDoc, referenceDoc2: app.ReferenceDoc2);
                            //ARTrade = new AccountsReceivableTrade(session);
                            //ARTrade.DocumentId = voucherHeader.DocumentId;
                            //ARTrade.Reference = ((DocumentInfoView)DocumentInfoView.GetByDocumentId((int)voucherHeader.DocumentId)).DocNo;
                        }
                        //voucherHeader = ctlVoucherHeader1.VoucherHeader;
                    }
                    else
                    {
                        //voucherHeader = ctlVoucherHeader1.Save("A/R Trade Entry", true, app.DRTransactionId, session: session, ReferenceDoc1: app.ReferenceDoc, referenceDoc2: app.ReferenceDoc2);
                        //ARTrade = new AccountsReceivableTrade(session);
                        //ARTrade.DocumentId = voucherHeader.DocumentId;
                        //ARTrade.Reference = ((DocumentInfoView)DocumentInfoView.GetByDocumentId((int)voucherHeader.DocumentId)).DocNo;

                    }
                }
                else
                {
                    //voucherHeader = ctlVoucherHeader1.Save("A/R Trade Entry", true, app.DRTransactionId, session: session, ReferenceDoc1: app.ReferenceDoc, referenceDoc2: app.ReferenceDoc2);
                    //ARTrade = new AccountsReceivableTrade(session);
                    //ARTrade.DocumentId = voucherHeader.DocumentId;
                    //ARTrade.Reference = ((DocumentInfoView)DocumentInfoView.GetByDocumentId((int)voucherHeader.DocumentId)).DocNo;

                }

                //  if (apConfig != null)
                //     ARTrade.AccountsReceivableConfigId = apConfig.AccountsReceivableConfigId;

                //ARTrade.TransactionDate = voucherHeader.TransactionDate;

                //if (voucherHeader.ProviderId != null)
                //    ARTrade.ProviderId = voucherHeader.ProviderId;
                //if (voucherHeader.CustomerId != null)
                //    ARTrade.CustomerId = voucherHeader.CustomerId;
                //if (voucherHeader.ClientId != null)
                //    ARTrade.ClientId = voucherHeader.ClientId;
                //if (voucherHeader.PersonnelId != null)
                //    ARTrade.PersonnelId = voucherHeader.PersonnelId;
                //if (voucherHeader.ContactId != null)
                //    ARTrade.ContactId = voucherHeader.ContactId;
                //if (voucherHeader.MemberId != null)
                //    ARTrade.MemberId = voucherHeader.MemberId;
                //if (voucherHeader.BranchId != null)
                //    ARTrade.BranchId = voucherHeader.BranchId;
                //if (voucherHeader.SubsidiaryAccountId != null)
                //    ARTrade.SubsidiaryAccountId = voucherHeader.SubsidiaryAccountId;

                //ARTrade.IsCancelled = false;

                //if (app.ARConfig != null)
                //{
                //    ARTrade.AccountsReceivableConfigId = Convert.ToInt32(app.ARConfig.AccountsReceivableConfigId);
                //    ARTrade.AccountId = Convert.ToInt32(app.ARConfig.CreditAccountId);
                //}
                //if (app.IsFreightOnly)
                //{
                //    ARTrade.Amount = app.FreightInAmount;
                //    ARTrade.AccountId = Convert.ToInt32(app.FreightIncomeAccountId);
                //}
                //else
                ARTrade.AdjustmentAmount += Convert.ToDecimal(app.TotalAmount); // + app.FreightInAmount;

                ARTrade.Balance = Convert.ToDecimal(ARTrade.Amount) - Convert.ToDecimal(ARTrade.AdjustmentAmount) - Convert.ToDecimal(ARTrade.AmountPaid);

                //  ARTrade.DueDate = app.DueDate;

                //if (app.ReferenceDoc != null)
                //{
                //    ARTrade.Reference = app.ReferenceDoc;
                //}
                //if (app.ReferenceDoc2 != null)
                //{
                //    ARTrade.CustomerReference = app.ReferenceDoc2;
                //}

                //if (app.SalesHeaderId > 0)
                //    ARTrade.SalesHeaderId = app.SalesHeaderId;

                //ARTrade.HostBranchId = Enterprise.Controls.Globals.DefaultBranch.BranchId;
                ARTrade.Save();
                ARTrade.Reload();

                if (app.DocumentId != null)
                {
                    ARTradeLedger = AccountsReceivableTradeLedger.GetByDocumentId((int)app.DocumentId, session: session);
                    if (ARTradeLedger == null)
                    {
                        ARTradeLedger = new AccountsReceivableTradeLedger(session);
                        ARTradeLedger.AccountReceivableId = ARTrade.AccountsReceivableId;
                        ARTradeLedger.DocumentId = ARTrade.DocumentId;
                    }
                }
                else
                {
                    ARTradeLedger = new AccountsReceivableTradeLedger(session);
                    ARTradeLedger.AccountReceivableId = ARTrade.AccountsReceivableId;
                    ARTradeLedger.DocumentId = ARTrade.DocumentId;
                }


                if (voucherHeader.ProviderId != null)
                    ARTradeLedger.ProviderId = voucherHeader.ProviderId;
                if (voucherHeader.CustomerId != null)
                    ARTradeLedger.CustomerId = voucherHeader.CustomerId;
                if (voucherHeader.ClientId != null)
                    ARTradeLedger.ClientId = voucherHeader.ClientId;
                if (voucherHeader.ContactId != null)
                    ARTradeLedger.ContactId = voucherHeader.ContactId;
                if (voucherHeader.PersonnelId != null)
                    ARTradeLedger.PersonnelId = voucherHeader.PersonnelId;
                if (voucherHeader.MemberId != null)
                    ARTradeLedger.MemberId = voucherHeader.MemberId;
                if (voucherHeader.BranchId != null)
                    ARTradeLedger.BranchId = voucherHeader.BranchId;

                ARTradeLedger.TransactionDate = voucherHeader.TransactionDate;
                ARTradeLedger.AccountId = ARTrade.AccountId;
                ARTradeLedger.VoucherId = voucherHeader.VoucherId;
                ARTradeLedger.Debit = Convert.ToDecimal(app.TotalAmount);// + app.FreightInAmount;
                //if (app.IsFreightOnly)
                //    ARTradeLedger.Debit = app.FreightInAmount;

                ARTradeLedger.AccountId = app.ARAccountId;
                if (app.ReferenceDoc != null)
                    ARTradeLedger.ReferenceDoc = ARTrade.Reference.Trim();
                if (app.Particulars != null)
                    ARTradeLedger.Remarks = app.Particulars;
                ARTradeLedger.Save();
                ARTradeLedger.Reload();

                if (app.DocumentId != null)
                {
                    var voucherDetails = VoucherDetail.GetByVoucherId(voucherHeader.VoucherId, session: session);
                    foreach (VoucherDetail vDetail in voucherDetails)
                    {
                        if (vDetail.Debit > 0)
                        {
                            if (voucherHeader.ProviderId != null)
                                vDetail.ProviderId = voucherHeader.ProviderId;
                            if (voucherHeader.CustomerId != null)
                                vDetail.CustomerId = voucherHeader.CustomerId;
                            if (voucherHeader.ClientId != null)
                                vDetail.ClientId = voucherHeader.ClientId;
                            if (voucherHeader.ContactId != null)
                                vDetail.ContactId = voucherHeader.ContactId;
                            if (voucherHeader.PersonnelId != null)
                                vDetail.PersonnelId = voucherHeader.PersonnelId;
                            if (voucherHeader.MemberId != null)
                                vDetail.MemberId = voucherHeader.MemberId;
                            if (voucherHeader.BranchId != null)
                                vDetail.BranchId = voucherHeader.BranchId;
                            if (voucherHeader.SubsidiaryAccountId != null)
                                vDetail.SubsidiaryAccountId = voucherHeader.SubsidiaryAccountId;

                            vDetail.VoucherId = voucherHeader.VoucherId;
                            vDetail.TransactionDate = voucherHeader.TransactionDate;
                            vDetail.IsCancelled = false;
                            vDetail.Debit = Convert.ToDecimal(ARTrade.Amount);
                            vDetail.Credit = 0;
                            vDetail.AccountId = app.ARConfig.DebitAccountId;
                            if (app.Remarks != null)
                                vDetail.Remarks = app.Remarks;
                            vDetail.Save();
                            vDetail.Reload();
                            Enterprise.Controls.xctlAccountDetails.UpdateOtherLedgers(ref voucherHeader, vDetail, app.ReferenceDoc, app.Particulars, session: session);

                        }
                        if (vDetail.Credit > 0)
                        {
                            if (vDetail.AccountId == app.VATOutputAccountId)
                            {
                                vDetail.Debit = 0;
                                if (voucherHeader.ProviderId != null)
                                    vDetail.ProviderId = voucherHeader.ProviderId;
                                if (voucherHeader.CustomerId != null)
                                    vDetail.CustomerId = voucherHeader.CustomerId;
                                if (voucherHeader.ClientId != null)
                                    vDetail.ClientId = voucherHeader.ClientId;
                                if (voucherHeader.ContactId != null)
                                    vDetail.ContactId = voucherHeader.ContactId;
                                if (voucherHeader.PersonnelId != null)
                                    vDetail.PersonnelId = voucherHeader.PersonnelId;
                                if (voucherHeader.MemberId != null)
                                    vDetail.MemberId = voucherHeader.MemberId;
                                if (voucherHeader.BranchId != null)
                                    vDetail.BranchId = voucherHeader.BranchId;
                                if (voucherHeader.SubsidiaryAccountId != null)
                                    vDetail.SubsidiaryAccountId = voucherHeader.SubsidiaryAccountId;

                                vDetail.Credit = Convert.ToDecimal(app.VATOutputAmount);

                                // vDetail.AccountId = (int) app.VAT_OutputAccountId;
                                // vDetail.AccountsReceivableConfigId = app.ARConfig.AccountsReceivableConfigId;
                                // vDetail.AccountsReceivableId = ARTrade.AccountsReceivableId;

                                vDetail.Save();
                                vDetail.Reload();
                                Enterprise.Controls.xctlAccountDetails.UpdateOtherLedgers(ref voucherHeader, vDetail, app.ReferenceDoc, app.Particulars, session: session);
                            }
                            if (vDetail.AccountId == app.ARConfig.CreditAccountId)
                            {
                                vDetail.Debit = 0;
                                if (voucherHeader.ProviderId != null)
                                    vDetail.ProviderId = voucherHeader.ProviderId;
                                if (voucherHeader.CustomerId != null)
                                    vDetail.CustomerId = voucherHeader.CustomerId;
                                if (voucherHeader.ClientId != null)
                                    vDetail.ClientId = voucherHeader.ClientId;
                                if (voucherHeader.ContactId != null)
                                    vDetail.ContactId = voucherHeader.ContactId;
                                if (voucherHeader.PersonnelId != null)
                                    vDetail.PersonnelId = voucherHeader.PersonnelId;
                                if (voucherHeader.MemberId != null)
                                    vDetail.MemberId = voucherHeader.MemberId;
                                if (voucherHeader.BranchId != null)
                                    vDetail.BranchId = voucherHeader.BranchId;
                                if (voucherHeader.SubsidiaryAccountId != null)
                                    vDetail.SubsidiaryAccountId = voucherHeader.SubsidiaryAccountId;

                                vDetail.Credit = Convert.ToDecimal(ARTrade.Amount - app.VATOutputAmount);
                                //vDetail.AccountId = app.ARConfig.CreditAccountId;
                                vDetail.AccountsReceivableConfigId = app.ARConfig.AccountsReceivableConfigId;
                                vDetail.AccountsReceivableId = ARTrade.AccountsReceivableId;
                                vDetail.Save();
                                vDetail.Reload();
                                Enterprise.Controls.xctlAccountDetails.UpdateOtherLedgers(ref voucherHeader, vDetail, app.ReferenceDoc, app.Particulars, session: session);
                            }

                        }
                    }

                }
                else
                {
                    VoucherDetail voucherDetail = null;

                    voucherDetail = new VoucherDetail();
                    if (voucherHeader.ProviderId != null)
                        voucherDetail.ProviderId = voucherHeader.ProviderId;
                    if (voucherHeader.CustomerId != null)
                        voucherDetail.CustomerId = voucherHeader.CustomerId;
                    if (voucherHeader.ClientId != null)
                        voucherDetail.ClientId = voucherHeader.ClientId;
                    if (voucherHeader.ContactId != null)
                        voucherDetail.ContactId = voucherHeader.ContactId;
                    if (voucherHeader.PersonnelId != null)
                        voucherDetail.PersonnelId = voucherHeader.PersonnelId;
                    if (voucherHeader.MemberId != null)
                        voucherDetail.MemberId = voucherHeader.MemberId;
                    if (voucherHeader.BranchId != null)
                        voucherDetail.BranchId = voucherHeader.BranchId;
                    if (voucherHeader.SubsidiaryAccountId != null)
                        voucherDetail.SubsidiaryAccountId = voucherHeader.SubsidiaryAccountId;
                    voucherDetail.VoucherId = voucherHeader.VoucherId;
                    voucherDetail.AccountId = app.ARConfig.DebitAccountId;
                    voucherDetail.Debit = Convert.ToDecimal(app.TotalAmount) + app.FreightInAmount;
                    if (app.IsFreightOnly)
                        voucherDetail.Debit = app.FreightInAmount;

                    voucherDetail.AccountsReceivableId = ARTrade.AccountsReceivableId;
                    voucherDetail.AccountsReceivableConfigId = app.ARConfig.AccountsReceivableConfigId;

                    voucherDetail.TransactionDate = voucherHeader.TransactionDate;
                    voucherDetail.Save();
                    voucherDetail.Reload();

                    Enterprise.Controls.xctlAccountDetails.UpdateOtherLedgers(ref voucherHeader, voucherDetail, app.ReferenceDoc, app.Particulars, session: session);

                    if (app.VATOutputAmount > 0)
                    {
                        voucherDetail = new VoucherDetail();
                        if (voucherHeader.ProviderId != null)
                            voucherDetail.ProviderId = voucherHeader.ProviderId;
                        if (voucherHeader.CustomerId != null)
                            voucherDetail.CustomerId = voucherHeader.CustomerId;
                        if (voucherHeader.ClientId != null)
                            voucherDetail.ClientId = voucherHeader.ClientId;
                        if (voucherHeader.ContactId != null)
                            voucherDetail.ContactId = voucherHeader.ContactId;
                        if (voucherHeader.PersonnelId != null)
                            voucherDetail.PersonnelId = voucherHeader.PersonnelId;
                        if (voucherHeader.MemberId != null)
                            voucherDetail.MemberId = voucherHeader.MemberId;
                        if (voucherHeader.BranchId != null)
                            voucherDetail.BranchId = voucherHeader.BranchId;
                        if (voucherHeader.SubsidiaryAccountId != null)
                            voucherDetail.SubsidiaryAccountId = voucherHeader.SubsidiaryAccountId;
                        voucherDetail.VoucherId = voucherHeader.VoucherId;
                        voucherDetail.AccountId = (int)app.VATOutputAccountId;
                        voucherDetail.Credit = Convert.ToDecimal(app.VATOutputAmount);
                        if (app.VAT_Remarks != null)
                            voucherDetail.Remarks = app.VAT_Remarks;
                        //  voucherDetail.AccountsReceivableId = ARTrade.AccountsReceivableId;
                        voucherDetail.AccountsReceivableConfigId = app.ARConfig.AccountsReceivableConfigId;

                        voucherDetail.TransactionDate = voucherHeader.TransactionDate;
                        voucherDetail.Save();
                        voucherDetail.Reload();
                        Enterprise.Controls.xctlAccountDetails.UpdateOtherLedgers(ref voucherHeader, voucherDetail, app.ReferenceDoc, app.Particulars, session: session);


                    }

                    if (app.FreightInAmount > 0)
                    {
                        voucherDetail = new VoucherDetail();
                        voucherDetail.VoucherId = voucherHeader.VoucherId;
                        voucherDetail.AccountId = (int)app.FreightIncomeAccountId;
                        voucherDetail.Credit = Convert.ToDecimal(app.FreightInAmount);
                        if (voucherHeader.ProviderId != null)
                            voucherDetail.ProviderId = voucherHeader.ProviderId;
                        if (voucherHeader.CustomerId != null)
                            voucherDetail.CustomerId = voucherHeader.CustomerId;
                        if (voucherHeader.ClientId != null)
                            voucherDetail.ClientId = voucherHeader.ClientId;
                        if (voucherHeader.ContactId != null)
                            voucherDetail.ContactId = voucherHeader.ContactId;
                        if (voucherHeader.PersonnelId != null)
                            voucherDetail.PersonnelId = voucherHeader.PersonnelId;
                        if (voucherHeader.MemberId != null)
                            voucherDetail.MemberId = voucherHeader.MemberId;
                        if (voucherHeader.BranchId != null)
                            voucherDetail.BranchId = voucherHeader.BranchId;
                        if (voucherHeader.SubsidiaryAccountId != null)
                            voucherDetail.SubsidiaryAccountId = voucherHeader.SubsidiaryAccountId;

                        voucherDetail.TransactionDate = voucherHeader.TransactionDate;
                        if (app.VAT_Remarks != null)
                            voucherDetail.Remarks = app.VAT_Remarks;
                        voucherDetail.AccountsReceivableId = ARTrade.AccountsReceivableId;
                        voucherDetail.AccountsReceivableConfigId = app.ARConfig.AccountsReceivableConfigId;

                        voucherDetail.Save();
                        voucherDetail.Reload();
                        Enterprise.Controls.xctlAccountDetails.UpdateOtherLedgers(ref voucherHeader, voucherDetail, app.ReferenceDoc, app.Particulars, session: session);


                    }

                    if (!app.IsFreightOnly)
                    {
                        voucherDetail = null;

                        voucherDetail = new VoucherDetail();
                        voucherDetail.VoucherId = voucherHeader.VoucherId;
                        voucherDetail.AccountId = app.ARConfig.CreditAccountId;
                        voucherDetail.Credit = Convert.ToDecimal(app.TotalAmount) - Convert.ToDecimal(app.VATOutputAmount);

                        if (voucherHeader.ProviderId != null)
                            voucherDetail.ProviderId = voucherHeader.ProviderId;
                        if (voucherHeader.CustomerId != null)
                            voucherDetail.CustomerId = voucherHeader.CustomerId;
                        if (voucherHeader.ClientId != null)
                            voucherDetail.ClientId = voucherHeader.ClientId;
                        if (voucherHeader.ContactId != null)
                            voucherDetail.ContactId = voucherHeader.ContactId;
                        if (voucherHeader.PersonnelId != null)
                            voucherDetail.PersonnelId = voucherHeader.PersonnelId;
                        if (voucherHeader.MemberId != null)
                            voucherDetail.MemberId = voucherHeader.MemberId;
                        if (voucherHeader.BranchId != null)
                            voucherDetail.BranchId = voucherHeader.BranchId;
                        if (voucherHeader.SubsidiaryAccountId != null)
                            voucherDetail.SubsidiaryAccountId = voucherHeader.SubsidiaryAccountId;

                        voucherDetail.TransactionDate = voucherHeader.TransactionDate;

                        voucherDetail.AccountsReceivableId = ARTrade.AccountsReceivableId;
                        voucherDetail.AccountsReceivableConfigId = app.ARConfig.AccountsReceivableConfigId;

                        if (app.Remarks != null)
                            voucherDetail.Remarks = app.Remarks;

                        voucherDetail.Save();
                        voucherDetail.Reload();
                        Enterprise.Controls.xctlAccountDetails.UpdateOtherLedgers(ref voucherHeader, voucherDetail, app.ReferenceDoc, app.Particulars, session: session);

                    }

                }


                //ProviderLedger lastEntry = new ProviderLedger();

                //// int subCount = ProviderSubsidiaryAccount.CountProviderSubsidiaryAccountByProviderId((int)ARTrade.ProviderId, app.ARTradeConfig.CreditAccountId);
                //ProviderSubsidiaryAccount ProviderSubAccount = null;
                //// if (subCount >= 1)
                //// // {
                //// if (apConfig!=null)
                ////        ProviderSubAccount = ProviderSubsidiaryAccount.GetProviderSubsidiaryAccountByProviderIdAndAccountId((int)ARTrade.ProviderId, apConfig.CreditAccountId);
                ////    if (app.ARTradeConfig!=null)
                //ProviderSubAccount = ProviderSubsidiaryAccount.GetProviderSubsidiaryAccountByProviderIdAndAccountId((int)ARTrade.ProviderId, app.ARTradeConfig.CreditAccountId);

                //if (ProviderSubAccount.ProviderLedgerId > 0)
                //{
                //    lastEntry = lastEntry.Load(Convert.ToInt32(ProviderSubAccount.ProviderLedgerId));
                //}
                //else
                //{
                //    if (provider.LastProviderLedgerId != null)
                //        lastEntry = lastEntry.Load(Convert.ToInt32(provider.LastProviderLedgerId));
                //    else
                //        lastEntry = null;
                //}
                ////  }

                ////else
                ////{
                ////    if (provider.LastProviderLedgerId > 0)
                ////    {
                ////        lastEntry = lastEntry.Load(Convert.ToInt32(provider.LastProviderLedgerId));
                ////    }
                ////}

                ////if (app.Provider.LastProviderLedgerId != null)
                ////{
                ////    lastEntry = lastEntry.Load(Convert.ToInt32(app.Provider.LastProviderLedgerId));
                ////}
                //ProviderLedger providerLedger = null;
                //if (app.DocumentId != null)
                //{
                //    lastEntry = null;
                //    providerLedger = ProviderLedger.GetByDocumentId((int)app.DocumentId);
                //    if (providerLedger != null)
                //        if (providerLedger.LastProviderLedgerId > 0)
                //            lastEntry = lastEntry.Load(Convert.ToInt32(providerLedger.LastProviderLedgerId));


                //}
                //else
                //{
                //    providerLedger = new ProviderLedger();
                //    providerLedger.DocumentId = voucherHeader.DocumentId;
                //}

                //providerLedger.ProviderId = app.ProviderId;
                //providerLedger.TransactionDate = voucherHeader.TransactionDate;
                //providerLedger.DocReference = ARTrade.Reference;
                //if (app.Particulars != null)
                //    providerLedger.Remarks += app.Particulars;

                //if (lastEntry != null)
                //{
                //    providerLedger.PreviousBalance = lastEntry.CurrentBalance;
                //}
                //providerLedger.AccountId = app.ARTradeConfig.CreditAccountId;
                //providerLedger.Credit = ARTrade.Amount;
                //providerLedger.CurrentBalance = providerLedger.PreviousBalance + providerLedger.Credit;
                //providerLedger.Posted = DateTime.Now;
                //providerLedger.PostedBy = app.SessionUser.PersonnelId;

                //if (lastEntry != null)
                //{
                //    // if (providerLedger.LastProviderLedgerId != 0)
                //    providerLedger.LastProviderLedgerId = lastEntry.ProviderLedgerId;
                //}
                //providerLedger.Save();

                //if (app.DocumentId != null)
                //{
                //    //Update Ledger downwards
                //    ProviderLedger.UpdateProviderLedgerBalance(providerLedger);
                //}
                //else
                //{
                //    if (ProviderSubAccount != null)
                //    {
                //        ProviderSubAccount.ProviderLedgerId = providerLedger.ProviderLedgerId;

                //        ProviderSubAccount.Save();
                //    }

                //    ProviderSubAccount = null;

                //    app.Provider.LastProviderLedgerId = providerLedger.ProviderLedgerId;
                //    app.Provider.Save();
                //}

                ctlVoucherHeader1.Dispose();

            }


            return voucherHeader;

            //}
            //catch (Exception err)
            //{
            //    Enterprise.Controls.Globals.LogError(err);
            //    MessageBox.Show(err.Message + " Transaction Aborted");
            //}
        }

        public static void CancelSpecialSubsidiary(VoucherHeader voucherHeader)
        {
            var xpVdtl = VoucherDetail.GetByVoucherId(voucherHeader.VoucherId);
            //bool IsPaymentsMade = false;
            foreach (VoucherDetail vdtl in xpVdtl)
            {
                if (vdtl.AccountsReceivableId != null)
                {
                    var ar = AccountsReceivableTrade.GetByAccountsReceivableTradeId((int)vdtl.AccountsReceivableId);
                    if (ar != null)
                    {
                        if (vdtl.Debit > 0)
                        {
                            ar.IsCancelled = true;
                            ar.Save();
                            ar.Reload();
                        }
                    }
                }

                if (vdtl.AccountsReceivableNonTradeId != null)
                {
                    var arnt = AccountsReceivableNonTrade.GetByAccountsReceivableNonTradeId((int)vdtl.AccountsReceivableNonTradeId);
                    if (arnt != null)
                    {
                        arnt.IsCancelled = true;
                        arnt.Save();
                        arnt.Reload();
                    }
                }
                if (vdtl.AccountsPayableId != null)
                {
                    var ap = AccountsPayableTrade.GetByAccountsPayableTradeId((int)vdtl.AccountsPayableId);
                    if (ap != null)
                    {
                        ap.IsCancelled = true;
                        ap.Save();
                        ap.Reload();
                    }
                }
                if (vdtl.AccountsPayableNonTradeId != null)
                {
                    var ap = AccountsPayableNonTrade.GetByAccountsPayableNonTradeId((int)vdtl.AccountsPayableNonTradeId);
                    if (ap != null)
                    {
                        ap.IsCancelled = true;
                        ap.Save();
                        ap.Reload();
                    }
                }
            }

            xpVdtl.Dispose();
            xpVdtl = null;
        }

        public static bool CancelVoucher(int DocumentId, string Reason, bool IsNotify = false, bool IsTransactionOpen = false, Session session = null)
        {

            if (session == null)
                session = new Session();
            bool retVal = false;

            var voucherHeader = VoucherHeader.GetByDocumentId(DocumentId, session: session);
            var docLog = DocumentInfoView.GetByDocumentId(DocumentId, session);

            if (!IsTransactionOpen)
            {
                Enterprise.Controls.Globals.DefaultDatabaseConnectionProvider.ExplicitBeginTransaction();
                Enterprise.Controls.Globals.ExplicitTransactionIsInProgress = true;
            }
            var xxfrm = new McREAD.Utilities.xtraForm();

            try
            {
                xxfrm.ShowWaitForm();
                xxfrm.SetWaitFormCaption($"Cancelling {docLog.DocNo} ...");
                xxfrm.SetWaitFormDescription($"Cancelling {Convert.ToString(docLog.DocNo)} entry...");

                //VoucherHead.DisApprove(this.Tag as Personnel);
                DocumentInfoView voucherDocInfo = DocumentInfoView.GetByDocumentId(voucherHeader.DocumentId, session);
                voucherHeader.Particulars = "*** CANCELLED: Reason:" + Reason + "..." + voucherHeader.Particulars;

                voucherHeader.CancelEntry(Enterprise.Controls.Globals.LoggedPersonnel);

                CheckRegister check = CheckRegister.GetByVoucherId(voucherHeader.VoucherId);

                if (check != null)
                {
                    check.UpdateCheckVoucherIds(voucherHeader.VoucherId, isRemove: true);
                }

                UpdateSubsidiaryLedgers(voucherHeader.VoucherId, Enterprise.Controls.Globals.LoggedPersonnel, IsForced: true);

                CancelSpecialSubsidiary(voucherHeader);
                //voucherHeader.Save();
                TransactionLog transLog = new TransactionLog();

                transLog.GetTransactionLogId(Convert.ToInt32(Enterprise.Controls.Globals.LoggedPersonnel.PersonnelId), DateTime.Now, Convert.ToString(Convert.ToString(voucherHeader.VoucherNumber)) + "  " + Convert.ToString(voucherHeader.Name), "Cancelled " + voucherDocInfo.DocNo, hostBranch: Enterprise.Controls.Globals.DefaultBranch, MACAddress: Enterprise.Controls.Globals.System_MAC_Address, documentId: voucherHeader.DocumentId);

                //check if voucher cancelled is prepayment
                var po = PurchaseOrder.GetByPrepaymentCheckVoucherDocumentId(voucherHeader.DocumentId, session);

                if (po != null)
                {
                    DocumentInfoView poDocInfo = DocumentInfoView.GetByDocumentId(po.DocumentId, session);
                    po.PrepaymentAmount = 0;
                    po.CheckVoucherDocumentId = null;
                    po.UpdateCheckVoucherDocumentIds(voucherDocInfo.DocumentId, isRemove: true);
                    po.Save();
                    po.Reload();
                    transLog.GetTransactionLogId(Convert.ToInt32(Enterprise.Controls.Globals.LoggedPersonnel.PersonnelId), DateTime.Now, "Remove prepayment CV from " + Convert.ToString(poDocInfo.DocNo) + "  Re:" + Convert.ToString(voucherDocInfo.DocNo), "Cancelled " + voucherDocInfo.DocNo, hostBranch: Enterprise.Controls.Globals.DefaultBranch, MACAddress: Enterprise.Controls.Globals.System_MAC_Address, documentId: po.DocumentId);
                }

                retVal = true;

                if (!IsTransactionOpen)
                {
                    Enterprise.Controls.Globals.DefaultDatabaseConnectionProvider.ExplicitCommitTransaction();
                    Enterprise.Controls.Globals.ExplicitTransactionIsInProgress = false;
                }

                xxfrm.CloseWaitForm();
                if (IsNotify)
                    MessageBox.Show("Cancel Operation Completed Succesfully.");
                xxfrm.Dispose();
                xxfrm = null;

                return retVal;
            }
            catch (Exception err)
            {
                if (!IsTransactionOpen)
                {
                    Enterprise.Controls.Globals.DefaultDatabaseConnectionProvider.ExplicitRollbackTransaction();
                    Enterprise.Controls.Globals.ExplicitTransactionIsInProgress = false;

                    Enterprise.Controls.Globals.LogError(err);


                    MessageBox.Show("TRANSACTION ABORTED:" + err.Message);
                }
                else
                    throw err;
            }
            finally
            {
                // xxfrm.CloseWaitForm();

            }
            // this.enterpriseReportsDataset.VoucherHeaderView.AcceptChanges();

            return retVal;
        }

        public static AccountTransactionDetails GetBalanceAmount(this VoucherHeader voucherHeader, Session session, decimal adjustmentAmount = 0)
        {

            var accountTransactionDetail = new AccountTransactionDetails();

            accountTransactionDetail.VoucherHeader = voucherHeader;

            accountTransactionDetail.VoucherDocInfo = DocumentInfoView.GetByDocumentId(voucherHeader.DocumentId, session: session);

            XPCollection entries = VoucherDetail.GetByVoucherId(voucherHeader.VoucherId, session: session);

            foreach (VoucherDetail vdtl in entries)
            {
                var account = ChartOfAccount.GetByAccountId(vdtl.AccountId, session: session);
                AccountsPayableConfig apConfig = null;
                AccountsReceivableConfig arConfig = null;

                if (!vdtl.IsCancelled)
                {
                    if (vdtl.Debit > 0)
                    {
                        accountTransactionDetail.AccountToBeLiquidated = vdtl;

                        if (account.AccountFamilyName == "ASSET")
                        {
                            if (Convert.ToInt32(vdtl.AccountsReceivableConfigId) == 0)
                                arConfig = AccountsReceivableConfig.GetByDebitAccountId(Convert.ToInt32(account.AccountId), session: session);
                            else
                                arConfig = AccountsReceivableConfig.GetByAccountsReceivableConfigId(Convert.ToInt32(vdtl.AccountsReceivableConfigId), session: session);

                            if (arConfig != null)
                            {
                                accountTransactionDetail.ARConfig = arConfig;
                            }

                            if (vdtl.AccountsReceivableId != null)
                            {
                                var arTrade = AccountsReceivableTrade.GetByAccountsReceivableTradeId(Convert.ToInt32(vdtl.AccountsReceivableId), session: session);
                                if (arTrade != null)
                                {
                                    accountTransactionDetail.ARBalanceAmount = arTrade.Balance;

                                    accountTransactionDetail.ARAccount = arTrade;

                                    accountTransactionDetail.AR_DocInfo = DocumentInfoView.GetByDocumentId(arTrade.DocumentId, session: session);

                                    accountTransactionDetail.AR_Voucher = VoucherHeader.GetByDocumentId(arTrade.DocumentId, session: session);


                                    //Add to list if liquidationVoucherDetails is not empty
                                    if (arTrade.LiquidationVoucherDetailIds != null)
                                    {
                                        if (!string.IsNullOrEmpty(arTrade.LiquidationVoucherDetailIds))
                                        {
                                            if (accountTransactionDetail.LiquidationVoucherDetails == null)
                                                accountTransactionDetail.LiquidationVoucherDetails = new List<VoucherDetail>();

                                            string[] liquidationVoucherDetails = arTrade.LiquidationVoucherDetailIds.Split(',');
                                            foreach (string vDetailId in liquidationVoucherDetails)
                                            {
                                                accountTransactionDetail.LiquidationVoucherDetails.Add(VoucherDetail.GetByVoucherDetailId(Convert.ToInt32(vDetailId), session: session));
                                            }
                                        }
                                    }
                                }
                            }
                        }
                    }

                    if (vdtl.Credit > 0)
                    {
                        if (account.AccountFamilyName == "LIABILITY")
                        {
                            if (Convert.ToInt32(vdtl.AccountsPayableConfigId) == 0)
                                apConfig = AccountsPayableConfig.GetByCreditAccountId(Convert.ToInt32(account.AccountId), session: session);
                            else
                                apConfig = AccountsPayableConfig.GetByAccountsPayableConfigId(Convert.ToInt32(vdtl.AccountsPayableConfigId), session: session);

                            if (apConfig != null)
                            {
                                accountTransactionDetail.APConfig = apConfig;
                            }

                            if (vdtl.AccountsPayableId != null)
                            {
                                var apTrade = AccountsPayableTrade.GetByAccountsPayableTradeId(Convert.ToInt32(vdtl.AccountsPayableId), session: session);
                                if (apTrade != null)
                                {
                                    accountTransactionDetail.APBalanceAmount = apTrade.Balance;

                                    accountTransactionDetail.APAccount = apTrade;

                                    accountTransactionDetail.AP_DocInfo = DocumentInfoView.GetByDocumentId(apTrade.DocumentId, session: session);

                                    accountTransactionDetail.AP_Voucher = VoucherHeader.GetByDocumentId(apTrade.DocumentId, session: session);

                                    //Add to list if liquidationVoucherDetails is not empty
                                    if (apTrade.LiquidationVoucherDetailIds != null)
                                    {
                                        if (!string.IsNullOrEmpty(apTrade.LiquidationVoucherDetailIds))
                                        {
                                            if (accountTransactionDetail.PaymentVoucherDetails == null)
                                                accountTransactionDetail.PaymentVoucherDetails = new List<VoucherDetail>();

                                            string[] liquidationVoucherDetails = apTrade.LiquidationVoucherDetailIds.Split(',');
                                            foreach (string vDetailId in liquidationVoucherDetails)
                                            {
                                                accountTransactionDetail.PaymentVoucherDetails.Add(VoucherDetail.GetByVoucherDetailId(Convert.ToInt32(vDetailId), session: session));
                                            }
                                        }
                                    }

                                }
                            }
                        }
                    }
                }
            }

            string paymentRemarks = "";

            string liquidationRemarks = "";

            //Get liquidation details
            if (accountTransactionDetail.LiquidationVoucherDetails != null)
            {

                //iterate liquation voucherdetail in supplier A/P to get payment details
                foreach (VoucherDetail ppDetail in accountTransactionDetail.LiquidationVoucherDetails)
                {
                    if (ppDetail != null)
                    {
                        var liquidationVoucher = VoucherHeader.GetByVoucherId((int)ppDetail.VoucherId, session: session);

                        var liquidationDocInfo = DocumentInfoView.GetByDocumentId(liquidationVoucher.DocumentId, session: session);


                        var chk = CheckRegister.GetByVoucherId(ppDetail.VoucherId, session: session);

                        if (chk != null)
                        {
                            liquidationRemarks += (liquidationRemarks == "" ? "" : "\\ ") + $"Doc:{liquidationDocInfo.DocNo}, Check Amount:{chk.CheckAmount}, CN:{chk.CheckNumber}, CD:{chk.CheckDate}";
                        }
                        else
                        {
                            liquidationRemarks += (liquidationRemarks == "" ? "" : "\\ ") + $"Doc:{liquidationDocInfo.DocNo}, Amount:{ppDetail.Credit}, Ledger#:{ppDetail.LedgerId}";
                        }
                    }
                }

                accountTransactionDetail.LiquidationRemarks = liquidationRemarks;

            }

            //get payment details for advances that were paid not in full
            if (accountTransactionDetail.PaymentVoucherDetails != null)
            {
                //iterate liquation voucherdetail in supplier A/P to get payment details
                foreach (VoucherDetail ppDetail in accountTransactionDetail.PaymentVoucherDetails)
                {
                    if (ppDetail != null)
                    {
                        var checkVoucher = VoucherHeader.GetByVoucherId((int)ppDetail.VoucherId, session: session);
                        var cvdocInfo = DocumentInfoView.GetByDocumentId(checkVoucher.DocumentId, session: session);


                        var chk = CheckRegister.GetByVoucherId(ppDetail.VoucherId, session: session);

                        if (chk != null)
                        {
                            paymentRemarks += (paymentRemarks == "" ? "" : "\\ ") + $"Doc:{cvdocInfo.DocNo}, Check Amount:{chk.CheckAmount}, CN:{chk.CheckNumber}, CD:{chk.CheckDate}";
                        }
                        else
                        {
                            paymentRemarks += (paymentRemarks == "" ? "" : "\\ ") + $"Doc:{cvdocInfo.DocNo}, Amount:{ppDetail.Credit}, Ledger#:{ppDetail.LedgerId}";
                        }
                    }
                }

                accountTransactionDetail.PaymentRemarks = paymentRemarks;

            }


            return accountTransactionDetail;
        }

        public static decimal GetBalanceAmount(string[] documentIds, bool isPayable, Session session)
        {
            Decimal unLiquidateAmount = 0;

            foreach (string documentId in documentIds)
            {
                var vHeader = VoucherHeader.GetByDocumentId(Convert.ToInt32(documentId), session: session);
                if (vHeader != null)
                    unLiquidateAmount += (vHeader.GetBalanceAmount(session: session)).APAccount.Balance;
            }

            return unLiquidateAmount;
        }

        /*
        public static bool AddCreditMemo<THeader>(THeader stockReceipt, DocumentInfoView rrDocLog, DocumentInfoView poDocLog, decimal netCost, decimal VATInputAmount, decimal DiscountAmount, int hostBranchId, ref int? CM_VoucherId, string poReferenceNumbers = null, string cmRemarks = null, string vAT_InputRemarks = null, string apDetails = null, int? costCenterId = null, Session session = null)
        {
            CompanyAccountingSetup accSetup = CompanyAccountingSetup.GetByBranchId(hostBranchId);


            Enterprise.Controls.VoucherParameter app = new  VoucherParameter    ();
            app.HostBranchId = hostBranchId;
            app.APAccountId = accSetup.PurchasesTradeId;
            app.CostCenterId = costCenterId;



            if (CM_VoucherId != null)
                app.DocumentId = VoucherHeader.GetByVoucherId(Convert.ToInt32(CM_VoucherId)).DocumentId;
            else
            {
                if (stockReceipt.AP_VoucherIds != null)
                {
                    int[] nums = Array.ConvertAll(stockReceipt.AP_VoucherIds.Split(','), int.Parse);
                    if (nums.Length > 0)
                    {
                        foreach (int n in nums)
                        {
                            var vHead = VoucherHeader.GetByVoucherId(Convert.ToInt32(n));
                            if (vHead != null)
                            {
                                if (!vHead.IsCancelled)
                                    if (vHead.HostBranchId == app.HostBranchId && vHead.CostCenterId == app.CostCenterId)
                                    {
                                        if (vHead.ProviderId == app.ProviderId)
                                            app.DocumentId = vHead.DocumentId;
                                        else
                                        {
                                            //  Enterprise.Controls.Globals.DefaultDatabaseConnectionProvider.ExplicitBeginTransaction();
                                            //  Enterprise.Controls.Globals.ExplicitTransactionIsInProgress = true;
                                            var xxfrm = new McREAD.Utilities.xtraForm();

                                            xxfrm.ShowWaitForm();
                                            xxfrm.SetWaitFormCaption("Cancelling " + vHead.VoucherNumber + "...");
                                            xxfrm.SetWaitFormDescription("Cancelling " + Convert.ToString(vHead.VoucherNumber) + " entry...");

                                            //VoucherHead.DisApprove(this.Tag as Personnel);
                                            DocumentInfoView voucherDocInfo = DocumentInfoView.GetByDocumentId(vHead.DocumentId, session);
                                            vHead.Particulars = "*** CANCELLED: Reason: supplier was changed to " + app.SourceEntityName + "..." + vHead.Particulars;
                                            vHead.CancelEntry(Enterprise.Controls.Globals.LoggedPersonnel);
                                            Globals.UpdateSubsidiaryLedgers(vHead.VoucherId);


                                            //UpdateSubsidiaryLedgers(vHead.VoucherId, Enterprise.Controls.Globals.LoggedPersonnel);
                                            // CancelSpecialSubsidiary(vHead);
                                            //vHead.Save();

                                            TransactionLog transLog = new TransactionLog();
                                            transLog.GetTransactionLogId(Convert.ToInt32(Enterprise.Controls.Globals.LoggedPersonnel.PersonnelId), DateTime.Now, Convert.ToString(Convert.ToString(vHead.VoucherNumber)) + "  " + Convert.ToString(vHead.Name), "Cancelled " + voucherDocInfo.DocNo, hostBranch: Enterprise.Controls.Globals.DefaultBranch, MACAddress: Enterprise.Controls.Globals.System_MAC_Address, documentId: vHead.DocumentId);

                                            //check if voucher cancelled is prepayment
                                            var po = PurchaseOrder.GetByPrepaymentCheckVoucherDocumentId(vHead.DocumentId, session);
                                            if (po != null)
                                            {
                                                DocumentInfoView poDocInfo = DocumentInfoView.GetByDocumentId(po.DocumentId, session);
                                                po.PrepaymentAmount = 0;
                                                po.CheckVoucherDocumentId = null;
                                                po.UpdateCheckVoucherDocumentIds(voucherDocInfo.DocumentId, isRemove: true);
                                                po.Save();
                                                transLog.GetTransactionLogId(Convert.ToInt32(Enterprise.Controls.Globals.LoggedPersonnel.PersonnelId), DateTime.Now, "Remove prepayment CV from " + Convert.ToString(poDocInfo.DocNo) + "  Re:" + Convert.ToString(voucherDocInfo.DocNo), "Cancelled " + voucherDocInfo.DocNo, hostBranch: Enterprise.Controls.Globals.DefaultBranch, MACAddress: Enterprise.Controls.Globals.System_MAC_Address, documentId: po.DocumentId);
                                            }
                                            // retval = true;
                                            //   Enterprise.Controls.Globals.DefaultDatabaseConnectionProvider.ExplicitCommitTransaction();
                                            //   Enterprise.Controls.Globals.ExplicitTransactionIsInProgress = false;

                                            xxfrm.CloseWaitForm();
                                            //  MessageBox.Show("Cancel Operation Completed Succesfully.");
                                            xxfrm.Dispose();
                                            xxfrm = null;
                                            app.DocumentId = null;
                                            app.IsDoNotCheckForDuplicates = true;
                                        }





                                    }
                            }
                        }
                    }
                }

            }

            if (cmRemarks != string.Empty)
                app.Remarks = cmRemarks;

            if (vAT_InputRemarks != string.Empty)
                app.VAT_InputRemarks = vAT_InputRemarks;

          
            if (VATInputAmount > 0)
            {
                app.VATInputAmount = VATInputAmount;
                app.VATInputAccountId = (int)accSetup.VAT_InputId;
            }

            if (DiscountAmount > 0)
            {
                app.Discount = DiscountAmount;
                app.DiscountAccountId = (int)accSetup.PurchaseDiscountsId;
            }

            //if (this.POHeader != null)
            //{
            //    if (this.POHeader.CheckVoucherDocumentId != null)
            //    {
            //        app.PrePaymentVoucherId = prePaymentVoucher.VoucherId;
            //        app.PrePaymentAmount = this.POHeader.PrepaymentAmount;
            //        app.PrepaymentAccountId = accSetup.AdvancesToSupplierId;
            //    }
            //}
            //app.Provider = this.xctlSupplierHeader1.provider;
            app.IsBeginningBalance = false;

            //if (this.ReferenceDoc != null)
            //{
            //    app.ReferenceDoc = Convert.ToString(this.ReferenceDoc).Trim();
            //    app.ReferenceDoc += " / " +rrDocLog.DocNo;
            //}
            //else

            app.ReferenceDoc = rrDocLog.DocNo; // + ( poDocLog!=null ? ", " + poDocLog.DocNo: string.Empty);

            if (poReferenceNumbers != null)
                app.ReferenceDoc += ", " + poReferenceNumbers;

            if (poDocLog != null)
            {
                app.ReferenceDoc2 = poDocLog.DocNo;
            }

            //  if (poReferenceNumbers != string.Empty)
            app.Particulars = "Stock Receipt: " + app.ReferenceDoc;
            //  else
            //     app.Particulars = "Stock Receipt " + app.ReferenceDoc + (poDocLog != null ? ", " + poDocLog.DocNo : string.Empty);

            app.Particulars += (apDetails != null ? ", Details: " + apDetails : string.Empty);

            app.TotalAmount = Convert.ToDouble(netCost) - Convert.ToDouble(app.VATInputAmount);
            app.DueDate = app.DueDate;
            app.TransactionDate = stockReceipt.TransactionDate;
            app.SessionUser = Enterprise.Controls.Globals.LoggedPersonnel;
            app.APConfig = AccountsPayableConfig.GetByDebitAccountId(Convert.ToInt32(app.APAccountId), session: session);
            app.RRTransactionId = app.TransactionId;
            //  app.APTradeConfig = app.APTradeConfig.GetByDebitAccountId(Convert.ToInt32(app.APAccountId));

           // Enterprise.Controls.xctlAPEntry apt = new Enterprise.Controls.xctlAPEntry();

            VoucherHeader apvHeader = SaveCreditMemo(app);
            apt = null;
           
            //iSave.Enabled = false;
            if (apvHeader != null)
            {
                stockReceipt.AP_VoucherId = null;
                stockReceipt.UpdateAP_VoucherIds(apvHeader.VoucherId);
                CM_VoucherId = apvHeader.VoucherId;

                // stockReceipt.Save();
                // stockReceipt.Reload();
            }
            return true;
        }

        public static VoucherHeader SaveCreditMemo(VoucherParameter app = null, bool isNotify = true, bool IsEdit = false, Session session = null)
        {
            if (session == null)
                session = new Session();


            if (app.DocumentId != null)
                IsEdit = true;

            XPCollection apTrades = null;
            if (!app.IsDoNotCheckForDuplicates)
                if (CreditMemo.IsExist(app.ReferenceDoc, out apTrades, hostBranchId: (app.HostBranchId == null ? Enterprise.Controls.Globals.DefaultBranch.BranchId : (int)app.HostBranchId), session: session, providerId: app.ProviderId, customerId: app.CustomerId, contactId: app.ContactId, personnelId: app.PersonnelId, memberId: app.MemberId, branchId: app.BranchId, subsidiaryAccountId: app.SubsidiaryAccountId, clientId: app.ClientId, costCenterId: app.CostCenterId))
                {
                    if (!IsEdit)
                    {
                        if (isNotify)
                        {
                            string msg = "";
                            foreach (AccountsPayableTrade ap in apTrades)
                            {
                                string entityName = string.Empty;
                                if (app.ProviderId != null)
                                {
                                    entityName = Provider.GetByProviderId((int)app.ProviderId, session: session).ProviderName;
                                }
                                if (app.SubsidiaryAccountId != null)
                                {
                                    entityName = SubsidiaryAccount.GetBySubsidiaryAccountId((int)app.SubsidiaryAccountId, session: session).AccountName;
                                }
                                if (app.CustomerId != null)
                                {
                                    entityName = Customer.GetByCustomerId((int)app.CustomerId, session: session).CustomerName;
                                }
                                if (app.ContactId != null)
                                {
                                    entityName = Contact.GetByContactId((int)app.ContactId, session: session).ContactName;
                                }
                                if (app.PersonnelId != null)
                                {
                                    entityName = Personnel.GetByPersonnelId((int)app.PersonnelId, session: session).PersonName;
                                }
                                if (app.BranchId != null)
                                {
                                    entityName = Branch.GetByBranchId((int)app.BranchId, session: session).BranchName;
                                }
                                if (app.MemberId != null)
                                {
                                    entityName = Member.GetByMemberId((int)app.MemberId, session: session).MemberName;
                                }

                                // var docNo = DocumentLog.GetByDocumentId((int)ap.DocumentId, session: session);
                                msg += "Ref: " + ap.Reference.Trim();
                                msg += ", Amount: " + string.Format("{0:n2}", ap.Amount);
                                msg += " Supplier: " + entityName.ToString().Trim();
                                msg += " TransDate: " + ap.TransactionDate.ToShortDateString() + "\n";
                            }

                            // System.Windows.Forms.MessageBox.Show("Duplicate entry exist. Saving ABORTED", "Duplicate Detected", System.Windows.Forms.MessageBoxButtons.OK);
                            var dialogResult = System.Windows.Forms.MessageBox.Show(msg + "\n ABORT transaction?", "Duplicate Detected", System.Windows.Forms.MessageBoxButtons.YesNo);
                            if (dialogResult == System.Windows.Forms.DialogResult.Yes)
                                return null;

                        }
                    }
                }
            {
                xctlVoucherHeader ctlVoucherHeader1 = new xctlVoucherHeader();
                VoucherHeader voucherHeader = null;
                ctlVoucherHeader1.DocCode = Enterprise.Controls.DocumentTypeCodes.AccountsPayableDocumentCode;
                ctlVoucherHeader1.hostBranchId = app.HostBranchId == null ? Enterprise.Controls.Globals.DefaultBranch.BranchId : (int)app.HostBranchId;

                if (app.CostCenterId != null)
                    ctlVoucherHeader1.CostCenterId = app.CostCenterId;

                if (app.ProviderId > 0)
                {
                    ctlVoucherHeader1.ProviderId = app.ProviderId;

                    var entity = Provider.GetByProviderId((int)app.ProviderId);
                    ctlVoucherHeader1.VoucherHeaderName = entity.ProviderName;
                }

                if (app.CustomerId != null)
                {
                    ctlVoucherHeader1.CustomerId = app.CustomerId;

                    var entity = Customer.GetByCustomerId(Convert.ToInt32(app.CustomerId), session: session);
                    ctlVoucherHeader1.VoucherHeaderName = entity.CustomerName;
                }

                if (app.ContactId != null)
                {
                    ctlVoucherHeader1.ContactId = app.ContactId;

                    var entity = Contact.GetByContactId(Convert.ToInt32(app.ContactId), session: session);
                    ctlVoucherHeader1.VoucherHeaderName = entity.ContactName;
                }
                if (app.PersonnelId != null)
                {
                    ctlVoucherHeader1.PersonnelId = app.PersonnelId;

                    var entity = Personnel.GetByPersonnelId(Convert.ToInt32(app.PersonnelId), session: session);
                    ctlVoucherHeader1.VoucherHeaderName = entity.PersonName;
                }

                if (app.MemberId != null)
                {
                    ctlVoucherHeader1.MemberId = app.MemberId;

                    var entity = Member.GetByMemberId(Convert.ToInt32(app.MemberId), session: session);
                    ctlVoucherHeader1.VoucherHeaderName = entity.MemberName;
                }

                if (app.BranchId != null)
                {
                    ctlVoucherHeader1.BranchId = app.BranchId;

                    var entity = Branch.GetByBranchId(Convert.ToInt32(app.BranchId), session: session);
                    ctlVoucherHeader1.VoucherHeaderName = entity.BranchName;
                }

                if (app.SubsidiaryAccountId != null)
                {
                    ctlVoucherHeader1.SubsidiaryAccountId = (int)app.SubsidiaryAccountId;

                    var entity = SubsidiaryAccount.GetBySubsidiaryAccountId(Convert.ToInt32(app.SubsidiaryAccountId), session: session);
                    ctlVoucherHeader1.VoucherHeaderName = entity.AccountName;
                }

                ctlVoucherHeader1.TransactionDate = app.TransactionDate;
                ctlVoucherHeader1.TotalAmount = app.TotalAmount + Convert.ToDouble(app.VATInputAmount);
                ctlVoucherHeader1.Tag = app.SessionUser;
                ctlVoucherHeader1.Particulars = app.Particulars;
                ctlVoucherHeader1.DocReference = app.ReferenceDoc;

                // AccountsPayableTrade APTrade = null;
                // AccountsPayableTradeLedger APTradeLedger = null;

                if (app.DocumentId != null)
                {
                    ctlVoucherHeader1.VoucherHeader = VoucherHeader.GetByDocumentId((int)app.DocumentId, session: session);
                    if (ctlVoucherHeader1.VoucherHeader != null)
                    {
                        if (app.TotalAmount == 0)
                        {
                            if (!ctlVoucherHeader1.VoucherHeader.IsCancelled)
                            {
                                Enterprise.Controls.xfrmVoucher.CancelVoucher(ctlVoucherHeader1.VoucherHeader, "A/P amount reduced to zero");
                                ctlVoucherHeader1.VoucherHeader.Reload();
                            }

                            return ctlVoucherHeader1.VoucherHeader;
                        }
                        else
                        {
                            DocumentInfoView docLog = DocumentInfoView.GetByDocumentId((int)app.DocumentId, session: session);
                            ctlVoucherHeader1.VoucherHeader = ctlVoucherHeader1.Save(VoucherHeader.GetByDocumentId((int)app.DocumentId), "Edit " + docLog.DocNo, isValidated: true, transactionId: app.RRTransactionId, session: session);
                            //APTrade = AccountsPayableTrade.GetByDocumentId((int)app.DocumentId, session: session);
                            //if (APTrade == null)
                            //{
                            //    voucherHeader = ctlVoucherHeader1.Save("A/P Trade Entry", true, app.RRTransactionId, session: session);
                            //    APTrade = new AccountsPayableTrade(session);
                            //    APTrade.DocumentId = voucherHeader.DocumentId;
                            //}
                            voucherHeader = ctlVoucherHeader1.VoucherHeader;
                        }
                    }
                    else
                    {
                        voucherHeader = ctlVoucherHeader1.Save("A/P Trade Entry", true, app.RRTransactionId, session: session, ReferenceDoc1: app.ReferenceDoc, referenceDoc2: app.ReferenceDoc2);
                        //APTrade = new AccountsPayableTrade(session);
                        //APTrade.DocumentId = voucherHeader.DocumentId;
                    }

                }
                else
                {

                    voucherHeader = ctlVoucherHeader1.Save("A/P Trade Entry", true, app.RRTransactionId, session: session);
                    //APTrade = new AccountsPayableTrade(session);
                    //APTrade.DocumentId = voucherHeader.DocumentId;

                }

                //  if (apConfig != null)
                //     APTrade.AccountsPayableConfigId = apConfig.AccountsPayableConfigId;
                if (voucherHeader != null)
                {
                    //APTrade.TransactionDate = voucherHeader.TransactionDate;

                    //if (voucherHeader.ProviderId != null)
                    //    APTrade.ProviderId = voucherHeader.ProviderId;
                    //if (voucherHeader.CustomerId != null)
                    //    APTrade.CustomerId = voucherHeader.CustomerId;
                    //if (voucherHeader.PersonnelId != null)
                    //    APTrade.PersonnelId = voucherHeader.PersonnelId;
                    //if (voucherHeader.ContactId != null)
                    //    APTrade.ContactId = voucherHeader.ContactId;
                    //if (voucherHeader.MemberId != null)
                    //    APTrade.MemberId = voucherHeader.MemberId;
                    //if (voucherHeader.BranchId != null)
                    //    APTrade.BranchId = voucherHeader.BranchId;
                    //if (voucherHeader.SubsidiaryAccountId != null)
                    //    APTrade.SubsidiaryAccountId = voucherHeader.SubsidiaryAccountId;

                    //APTrade.IsCancelled = false;
                    //APTrade.AccountsPayableConfigId = Convert.ToInt32(app.APConfig.AccountsPayableConfigId);
                    //APTrade.AccountId = Convert.ToInt32(app.APConfig.DebitAccountId);
                    //APTrade.Amount = Convert.ToDecimal(app.TotalAmount) + Convert.ToDecimal(app.VATInputAmount);
                    //APTrade.Balance = APTrade.Amount;
                    //APTrade.DueDate = app.DueDate;

                    //if (app.ReferenceDoc != null)
                    //{
                    //    APTrade.Reference = app.ReferenceDoc;
                    //}
                    //APTrade.HostBranchId = app.HostBranchId == null ? Enterprise.Controls.Globals.DefaultBranch.BranchId : (int)app.HostBranchId;
                    //APTrade.Save();
                    //APTrade.Reload();

                    //if (app.DocumentId != null)
                    //{
                    //    APTradeLedger = AccountsPayableTradeLedger.GetByDocumentId((int)app.DocumentId, session: session);
                    //    if (APTradeLedger == null)
                    //    {
                    //        APTradeLedger = new AccountsPayableTradeLedger(session);
                    //        APTradeLedger.AccountPayableId = APTrade.AccountsPayableId;
                    //        APTradeLedger.DocumentId = APTrade.DocumentId;
                    //    }
                    //}
                    //else
                    //{
                    //    APTradeLedger = new AccountsPayableTradeLedger(session);
                    //    APTradeLedger.AccountPayableId = APTrade.AccountsPayableId;
                    //    APTradeLedger.DocumentId = APTrade.DocumentId;
                    //}


                    //if (voucherHeader.ProviderId != null)
                    //    APTradeLedger.ProviderId = voucherHeader.ProviderId;
                    //if (voucherHeader.CustomerId != null)
                    //    APTradeLedger.CustomerId = voucherHeader.CustomerId;
                    //if (voucherHeader.ContactId != null)
                    //    APTradeLedger.ContactId = voucherHeader.ContactId;
                    //if (voucherHeader.PersonnelId != null)
                    //    APTradeLedger.PersonnelId = voucherHeader.PersonnelId;
                    //if (voucherHeader.MemberId != null)
                    //    APTradeLedger.MemberId = voucherHeader.MemberId;
                    //if (voucherHeader.BranchId != null)
                    //    APTradeLedger.BranchId = voucherHeader.BranchId;
                    //if (voucherHeader.SubsidiaryAccountId != null)
                    //    APTradeLedger.SubsidiaryAccountId = voucherHeader.SubsidiaryAccountId;
                    //if (voucherHeader.ClientId != null)
                    //    APTradeLedger.ClientId = voucherHeader.ClientId;



                    //APTradeLedger.TransactionDate = voucherHeader.TransactionDate;
                    //APTradeLedger.AccountId = APTrade.AccountId;
                    //APTradeLedger.VoucherId = voucherHeader.VoucherId;
                    //APTradeLedger.Credit = Convert.ToDecimal(app.TotalAmount) + Convert.ToDecimal(app.VATInputAmount); ;
                    //APTradeLedger.AccountId = app.APAccountId;
                    //if (app.ReferenceDoc != null)
                    //{
                    //    int docReferenceLength = (int)McREAD.Utilities.Database.CFunctions.GetMaxColumnLength("AccountsPayableTradeLedger", "ReferenceDoc", sqlConn: Enterprise.Controls.Globals.DefaultSqlConnection) / 2;

                    //    APTradeLedger.ReferenceDoc = APTrade.Reference.Trim().Substring(0, Math.Min(APTrade.Reference.Trim().Length, docReferenceLength) - 1);

                    //    //  APTradeLedger.ReferenceDoc = APTrade.Reference.Trim();

                    //}
                    //if (app.Particulars != null)
                    //{
                    //    int remarksLength = (int)McREAD.Utilities.Database.CFunctions.GetMaxColumnLength("AccountsPayableTradeLedger", "Remarks", sqlConn: Enterprise.Controls.Globals.DefaultSqlConnection) / 2;
                    //    if (app.Particulars.Length > 0)
                    //        APTradeLedger.Remarks = app.Particulars.Substring(0, Math.Min(app.Particulars.Length, remarksLength) - 1);

                    //}
                    //APTradeLedger.Save();
                    //APTradeLedger.Reload();

                    if (app.DocumentId != null)
                    {
                        bool IsDiscountPresent = false;
                        bool IsVATpresent = false;
                        var voucherDetails = VoucherDetail.GetByVoucherId(voucherHeader.VoucherId, session: session);
                        foreach (VoucherDetail vDetail in voucherDetails)
                        {
                            //if (vDetail.Debit > 0)
                            //{
                            if (app.VATInputAccountId != null)
                            {
                                if (vDetail.AccountId == (int)app.VATInputAccountId)
                                {
                                    IsVATpresent = true;
                                    vDetail.VoucherId = voucherHeader.VoucherId;
                                    vDetail.TransactionDate = voucherHeader.TransactionDate;
                                    vDetail.IsCancelled = false;
                                    vDetail.Debit = Convert.ToDecimal(app.VATInputAmount);
                                    vDetail.Credit = 0;
                                    // vDetail.AccountId = app.APConfig.DebitAccountId;
                                    if (app.AP_Remarks != null)
                                        vDetail.Remarks = app.AP_Remarks;
                                    vDetail.Save();
                                    vDetail.Reload();
                                }
                            }

                            if (vDetail.AccountId == app.APConfig.DebitAccountId)
                            {
                                vDetail.VoucherId = voucherHeader.VoucherId;
                                vDetail.TransactionDate = voucherHeader.TransactionDate;
                                vDetail.IsCancelled = false;
                                vDetail.Debit = Convert.ToDecimal(app.TotalAmount);
                                vDetail.Credit = 0;
                                vDetail.AccountId = app.APConfig.DebitAccountId;
                                if (app.AP_Remarks != null)
                                    vDetail.Remarks = app.AP_Remarks;
                                vDetail.Save();
                                vDetail.Reload();
                            }
                            // }
                            // if (vDetail.Credit > 0)
                            //{
                            if (vDetail.AccountId == app.DiscountAccountId)
                            {
                                IsDiscountPresent = true;
                                app.TotalAmount -= Convert.ToDouble(app.Discount);
                                vDetail.Debit = 0;
                                if (voucherHeader.ProviderId != null)
                                    vDetail.ProviderId = voucherHeader.ProviderId;
                                if (voucherHeader.CustomerId != null)
                                    vDetail.CustomerId = voucherHeader.CustomerId;
                                if (voucherHeader.ContactId != null)
                                    vDetail.ContactId = voucherHeader.ContactId;
                                if (voucherHeader.PersonnelId != null)
                                    vDetail.PersonnelId = voucherHeader.PersonnelId;
                                if (voucherHeader.MemberId != null)
                                    vDetail.MemberId = voucherHeader.MemberId;
                                if (voucherHeader.BranchId != null)
                                    vDetail.BranchId = voucherHeader.BranchId;
                                if (voucherHeader.SubsidiaryAccountId != null)
                                    vDetail.SubsidiaryAccountId = voucherHeader.SubsidiaryAccountId;
                                if (voucherHeader.ClientId != null)
                                    vDetail.ClientId = voucherHeader.ClientId;
                                vDetail.Credit = Convert.ToDecimal(app.Discount);

                                // vDetail.AccountId = app.APConfig.CreditAccountId;
                                // vDetail.AccountsPayableConfigId = app.APConfig.AccountsPayableConfigId;
                                // vDetail.AccountsPayableId = APTrade.AccountsPayableId;

                                vDetail.Save();

                                vDetail.Reload();

                                Enterprise.Controls.xctlAccountDetails.UpdateOtherLedgers(ref voucherHeader, vDetail, app.ReferenceDoc, app.Particulars, session: session);
                            }

                            if (vDetail.AccountId == app.APConfig.CreditAccountId)
                            {
                                vDetail.Debit = 0;
                                if (voucherHeader.ProviderId != null)
                                    vDetail.ProviderId = voucherHeader.ProviderId;
                                if (voucherHeader.CustomerId != null)
                                    vDetail.CustomerId = voucherHeader.CustomerId;
                                if (voucherHeader.ContactId != null)
                                    vDetail.ContactId = voucherHeader.ContactId;
                                if (voucherHeader.PersonnelId != null)
                                    vDetail.PersonnelId = voucherHeader.PersonnelId;
                                if (voucherHeader.MemberId != null)
                                    vDetail.MemberId = voucherHeader.MemberId;
                                if (voucherHeader.BranchId != null)
                                    vDetail.BranchId = voucherHeader.BranchId;
                                vDetail.Credit = Convert.ToDecimal(app.TotalAmount) + Convert.ToDecimal(app.VATInputAmount);
                                // vDetail.AccountId = app.APConfig.CreditAccountId;
                                vDetail.AccountsPayableConfigId = app.APConfig.AccountsPayableConfigId;
                                vDetail.AccountsPayableId = APTrade.AccountsPayableId;
                                if (app.AP_Remarks != null)
                                    vDetail.Remarks = app.AP_Remarks;
                                vDetail.Save();

                                vDetail.Reload();

                                Enterprise.Controls.xctlAccountDetails.UpdateOtherLedgers(ref voucherHeader, vDetail, app.ReferenceDoc, app.Particulars, session: session);
                            }
                            //}

                        }

                        //foreach (VoucherDetail vDetail in voucherDetails)
                        //    if (vDetail.AccountId == Globals.CompanyAccountSetup.VAT_InputId && app.VATInputAmount == 0)
                        //    {
                        //        vDetail.Delete();
                        //        vDetail.Session.PurgeDeletedObjects();
                        //    }

                        if (!IsVATpresent && app.VATInputAmount > 0)
                        {
                            var voucherDetail = new VoucherDetail();
                            voucherDetail.VoucherId = voucherHeader.VoucherId;
                            voucherDetail.AccountId = (int)app.VATInputAccountId;
                            voucherDetail.Debit = Convert.ToDecimal(app.VATInputAmount);
                            if (voucherHeader.ProviderId != null)
                                voucherDetail.ProviderId = voucherHeader.ProviderId;
                            if (voucherHeader.CustomerId != null)
                                voucherDetail.CustomerId = voucherHeader.CustomerId;
                            if (voucherHeader.ContactId != null)
                                voucherDetail.ContactId = voucherHeader.ContactId;
                            if (voucherHeader.PersonnelId != null)
                                voucherDetail.PersonnelId = voucherHeader.PersonnelId;
                            if (voucherHeader.MemberId != null)
                                voucherDetail.MemberId = voucherHeader.MemberId;
                            if (voucherHeader.BranchId != null)
                                voucherDetail.BranchId = voucherHeader.BranchId;
                            voucherDetail.TransactionDate = voucherHeader.TransactionDate;
                            if (app.VAT_InputRemarks != null)
                                voucherDetail.Remarks = app.VAT_InputRemarks;
                            voucherDetail.Save();
                            voucherDetail.Reload();

                        }


                        if (!IsDiscountPresent && app.Discount > 0)
                        {
                            var voucherDetail = new VoucherDetail();
                            voucherDetail.VoucherId = voucherHeader.VoucherId;
                            voucherDetail.AccountId = (int)app.DiscountAccountId;
                            voucherDetail.Credit = Convert.ToDecimal(app.Discount);
                            if (voucherHeader.ProviderId != null)
                                voucherDetail.ProviderId = voucherHeader.ProviderId;
                            if (voucherHeader.CustomerId != null)
                                voucherDetail.CustomerId = voucherHeader.CustomerId;
                            if (voucherHeader.ContactId != null)
                                voucherDetail.ContactId = voucherHeader.ContactId;
                            if (voucherHeader.PersonnelId != null)
                                voucherDetail.PersonnelId = voucherHeader.PersonnelId;
                            if (voucherHeader.MemberId != null)
                                voucherDetail.MemberId = voucherHeader.MemberId;
                            if (voucherHeader.BranchId != null)
                                voucherDetail.BranchId = voucherHeader.BranchId;
                            voucherDetail.TransactionDate = voucherHeader.TransactionDate;
                            //if (app.VAT_InputRemarks != null)
                            //    voucherDetail.Remarks = app.VAT_InputRemarks;
                            voucherDetail.Save();
                            voucherDetail.Reload();
                        }
                    }
                    else
                    {
                        var voucherDetail = new VoucherDetail();
                        voucherDetail.VoucherId = voucherHeader.VoucherId;
                        voucherDetail.AccountId = app.APConfig.DebitAccountId;
                        voucherDetail.Debit = Convert.ToDecimal(app.TotalAmount);
                        //voucherDetail.ProviderId = APTrade.ProviderId;
                        voucherDetail.TransactionDate = voucherHeader.TransactionDate;
                        voucherDetail.Save();
                        voucherDetail.Reload();
                        if (app.VATInputAmount > 0)
                        {
                            voucherDetail = new VoucherDetail();
                            voucherDetail.VoucherId = voucherHeader.VoucherId;
                            voucherDetail.AccountId = (int)app.VATInputAccountId;
                            voucherDetail.Debit = Convert.ToDecimal(app.VATInputAmount);
                            if (voucherHeader.ProviderId != null)
                                voucherDetail.ProviderId = voucherHeader.ProviderId;
                            if (voucherHeader.CustomerId != null)
                                voucherDetail.CustomerId = voucherHeader.CustomerId;
                            if (voucherHeader.ContactId != null)
                                voucherDetail.ContactId = voucherHeader.ContactId;
                            if (voucherHeader.PersonnelId != null)
                                voucherDetail.PersonnelId = voucherHeader.PersonnelId;
                            if (voucherHeader.MemberId != null)
                                voucherDetail.MemberId = voucherHeader.MemberId;
                            if (voucherHeader.BranchId != null)
                                voucherDetail.BranchId = voucherHeader.BranchId;
                            voucherDetail.TransactionDate = voucherHeader.TransactionDate;
                            if (app.VAT_InputRemarks != null)
                                voucherDetail.Remarks = app.VAT_InputRemarks;
                            voucherDetail.Save();
                            voucherDetail.Reload();
                        }
                        voucherDetail = null;


                        if (app.Discount > 0)
                        {
                            app.TotalAmount -= Convert.ToDouble(app.Discount);
                            voucherDetail = new VoucherDetail();
                            voucherDetail.VoucherId = voucherHeader.VoucherId;
                            voucherDetail.AccountId = (int)app.DiscountAccountId;
                            voucherDetail.Credit = Convert.ToDecimal(app.Discount);
                            if (voucherHeader.ProviderId != null)
                                voucherDetail.ProviderId = voucherHeader.ProviderId;
                            if (voucherHeader.CustomerId != null)
                                voucherDetail.CustomerId = voucherHeader.CustomerId;
                            if (voucherHeader.ContactId != null)
                                voucherDetail.ContactId = voucherHeader.ContactId;
                            if (voucherHeader.PersonnelId != null)
                                voucherDetail.PersonnelId = voucherHeader.PersonnelId;
                            if (voucherHeader.MemberId != null)
                                voucherDetail.MemberId = voucherHeader.MemberId;
                            if (voucherHeader.BranchId != null)
                                voucherDetail.BranchId = voucherHeader.BranchId;
                            if (voucherHeader.SubsidiaryAccountId != null)
                                voucherDetail.SubsidiaryAccountId = voucherHeader.SubsidiaryAccountId;
                            voucherDetail.TransactionDate = voucherHeader.TransactionDate;


                            if (app.AP_Remarks != null)
                                voucherDetail.Remarks = app.AP_Remarks;

                            voucherDetail.Save();
                            voucherDetail.Reload();
                        }

                        voucherDetail = new VoucherDetail();
                        voucherDetail.VoucherId = voucherHeader.VoucherId;
                        voucherDetail.AccountId = app.APConfig.CreditAccountId;
                        voucherDetail.Credit = Convert.ToDecimal(app.TotalAmount) + app.VATInputAmount;
                        if (voucherHeader.ProviderId != null)
                            voucherDetail.ProviderId = voucherHeader.ProviderId;
                        if (voucherHeader.CustomerId != null)
                            voucherDetail.CustomerId = voucherHeader.CustomerId;
                        if (voucherHeader.ContactId != null)
                            voucherDetail.ContactId = voucherHeader.ContactId;
                        if (voucherHeader.PersonnelId != null)
                            voucherDetail.PersonnelId = voucherHeader.PersonnelId;
                        if (voucherHeader.MemberId != null)
                            voucherDetail.MemberId = voucherHeader.MemberId;
                        if (voucherHeader.BranchId != null)
                            voucherDetail.BranchId = voucherHeader.BranchId;
                        if (voucherHeader.SubsidiaryAccountId != null)
                            voucherDetail.SubsidiaryAccountId = voucherHeader.SubsidiaryAccountId;
                        voucherDetail.TransactionDate = voucherHeader.TransactionDate;
                        //voucherDetail.AccountsPayableId = APTrade.AccountsPayableId;
                        //voucherDetail.AccountsPayableConfigId = app.APConfig.AccountsPayableConfigId;

                        if (app.AP_Remarks != null)
                            voucherDetail.Remarks = app.AP_Remarks;

                        voucherDetail.Save();
                        voucherDetail.Reload();

                        if (voucherHeader.ProviderId != null)
                            Enterprise.Controls.xctlAccountDetails.UpdateProviderLedger(ref voucherHeader, voucherDetail, app.ReferenceDoc, app.Particulars, session: session);
                        if (voucherHeader.CustomerId != null)
                            Enterprise.Controls.xctlAccountDetails.UpdateCustomerLedger(ref voucherHeader, voucherDetail, app.ReferenceDoc, app.Particulars, session: session);
                        if (voucherHeader.ContactId != null)
                            Enterprise.Controls.xctlAccountDetails.UpdateContactLedger(ref voucherHeader, voucherDetail, app.ReferenceDoc, app.Particulars, session: session);
                        if (voucherHeader.PersonnelId != null)
                            Enterprise.Controls.xctlAccountDetails.UpdatePersonnelLedger(ref voucherHeader, voucherDetail, app.ReferenceDoc, app.Particulars, session: session);
                        if (voucherHeader.MemberId != null)
                            Enterprise.Controls.xctlAccountDetails.UpdateMemberLedger(ref voucherHeader, voucherDetail, app.ReferenceDoc, app.Particulars, session: session);
                        if (voucherHeader.BranchId != null)
                            Enterprise.Controls.xctlAccountDetails.UpdateBranchLedger(ref voucherHeader, voucherDetail, app.ReferenceDoc, app.Particulars, session: session);
                        if (voucherHeader.SubsidiaryAccountId != null)
                            Enterprise.Controls.xctlAccountDetails.UpdateSubsidiaryAccountLedger(ref voucherHeader, voucherDetail, app.ReferenceDoc, app.Particulars, session: session);
                    }
                }

                return ctlVoucherHeader1.VoucherHeader;
            }

            //}
            //catch (Exception err)
            //{
            //    Enterprise.Controls.Globals.LogError(err);
            //    MessageBox.Show(err.Message);
            //}

            return null;
        }

        */

        public static VoucherHeader GenerateVoucher(McREAD.GlobalClasses.Voucher voucherStruct, Session session = null)
        {
            decimal totalLiquidation = 0;
            decimal totalVAT_input = 0;
            CheckRegister check = null;

            if (voucherStruct.VoucherIdToBeLiquidated != null)
            {

                var voucherToBeLiquidated = VoucherHeader.GetByVoucherId((int)voucherStruct.VoucherIdToBeLiquidated, session: session);

                AccountTransactionDetails accDtls = voucherToBeLiquidated.GetBalanceAmount(session: session);

                var voucherToBeLiquidatedDocInfo = DocumentInfoView.GetByDocumentId(voucherToBeLiquidated.DocumentId, session: session);
                //get the list of previous liquidations, if there are any
                XPCollection jvLiquidationList = JV_Liquidation.GetByMotherVoucherId((int)voucherStruct.VoucherIdToBeLiquidated);

                totalLiquidation = 0;
                //if there are previous liquidations, cancel those liquidation if the this current prepayment voucher is cancelled, if not get the total liquidation
                if (jvLiquidationList.Count > 0)
                {
                    foreach (JV_Liquidation JVLiquidation in jvLiquidationList)
                    {
                        VoucherHeader jvHeader = VoucherHeader.GetByVoucherId((int)JVLiquidation.Liquidation_VoucherId, session);
                        if (jvHeader != null)
                        {
                            //if prepayment voucher is cancelled, cancel the liquidation
                            if (voucherToBeLiquidated.IsCancelled)
                            {
                                Enterprise.Controls.xfrmVoucher.CancelVoucher(jvHeader, $"{voucherToBeLiquidatedDocInfo.DocNo} was cancelled");
                                jvHeader.Reload();
                            }
                            //get the total liquidation amount 
                            else
                            {

                                if (!jvHeader.IsCancelled)
                                {
                                    XPCollection jvDetails = VoucherDetail.GetByVoucherId((int)jvHeader.VoucherId, session);
                                    if (jvDetails.Count > 0)
                                        foreach (VoucherDetail jvDetail in jvDetails)
                                        {
                                            //if account is cash advance to supplier
                                            if (jvDetail.AccountId == Globals.CompanyAccountSetup.AdvancesToSupplierId)
                                            {
                                                totalLiquidation += jvDetail.Credit;
                                            }
                                            //if accounts is VAT input account
                                            if (jvDetail.AccountId == Globals.CompanyAccountSetup.VAT_InputId)
                                            {
                                                totalVAT_input += jvDetail.Debit;
                                            }
                                            //if accounts is  Purchases Trade account
                                            if (jvDetail.AccountId == Globals.CompanyAccountSetup.PurchasesTradeId)
                                            {

                                                //check if check amount is less than total purchases amount                                                
                                                if (check != null)
                                                {
                                                    var totalPayment = check.CheckAmount + (voucherToBeLiquidated.TotalAmount - (accDtls.APBalanceAmount + check.CheckAmount));
                                                    if (totalPayment < jvDetail.Debit)
                                                    {
                                                        //set the liquidation amount to the check amount, if the check amount was changed
                                                        jvDetail.Debit = totalPayment;
                                                        jvDetail.Save();
                                                        jvDetail.Reload();
                                                    }
                                                }
                                            }
                                        }

                                    jvDetails.Dispose();
                                    jvDetails = null;
                                    jvHeader = null;

                                }
                            }
                        }
                    }
                }

            }


            Enterprise.Controls.xctlVoucherHeader2 xctlVoucherHeader1 = new Enterprise.Controls.xctlVoucherHeader2();


            xctlVoucherHeader1.HostBranchId = voucherStruct.HostBranchId;
            xctlVoucherHeader1.DocCode = voucherStruct.DocCode;
            xctlVoucherHeader1.PersonnelId = voucherStruct.PersonnelId;
            xctlVoucherHeader1.Name = voucherStruct.Header.Name;
            xctlVoucherHeader1.TransactionDate = voucherStruct.TransactionDate;

            if (voucherStruct.DocReference != null)
                xctlVoucherHeader1.SetDocReference(voucherStruct.DocReference);

            if (voucherStruct.CostCenterId != null)
                xctlVoucherHeader1.CostCenterId = voucherStruct.CostCenterId;

            if (voucherStruct.ProviderId != null)
                if (Convert.ToInt32(voucherStruct.ProviderId) > 0)
                {
                    xctlVoucherHeader1.ProviderId = voucherStruct.ProviderId;

                    var entity = Provider.GetByProviderId((int)voucherStruct.ProviderId);
                    xctlVoucherHeader1.VoucherHeaderName = entity.ProviderName;

                }
            if (voucherStruct.CustomerId != null)
                if (Convert.ToInt32(voucherStruct.CustomerId) > 0)
                {
                    xctlVoucherHeader1.CustomerId = voucherStruct.CustomerId;

                    var entity = Customer.GetByCustomerId(Convert.ToInt32(voucherStruct.CustomerId), session: session);
                    xctlVoucherHeader1.VoucherHeaderName = entity.CustomerName;
                }
            if (voucherStruct.ContactId != null)
                if (Convert.ToInt32(voucherStruct.ContactId) > 0)
                {
                    xctlVoucherHeader1.ContactId = voucherStruct.ContactId;

                    var entity = Contact.GetByContactId(Convert.ToInt32(voucherStruct.ContactId), session: session);
                    xctlVoucherHeader1.VoucherHeaderName = entity.ContactName;
                }
            if (voucherStruct.ClientId != null)
                if (Convert.ToInt32(voucherStruct.ClientId) > 0)
                {
                    xctlVoucherHeader1.ClientId = voucherStruct.ClientId;

                    var entity = Client.GetByClientId(Convert.ToInt32(voucherStruct.ClientId), session: session);
                    xctlVoucherHeader1.VoucherHeaderName = entity.ClientName;
                }

            if (voucherStruct.PersonnelId != null)
                if (Convert.ToInt32(voucherStruct.PersonnelId) > 0)
                {
                    xctlVoucherHeader1.PersonnelId = voucherStruct.PersonnelId;

                    var entity = Personnel.GetByPersonnelId(Convert.ToInt32(voucherStruct.PersonnelId), session: session);
                    xctlVoucherHeader1.VoucherHeaderName = entity.PersonName;
                }
            if (voucherStruct.MemberId != null)
                if (Convert.ToInt32(voucherStruct.MemberId) > 0)
                {
                    xctlVoucherHeader1.MemberId = voucherStruct.MemberId;

                    var entity = Enterprise.Types.Generated.XPO.Coop.Member.GetByMemberId(Convert.ToInt32(voucherStruct.MemberId), session: session);
                    xctlVoucherHeader1.VoucherHeaderName = entity.MemberName;
                }

            if (voucherStruct.BranchId != null)
                if (Convert.ToInt32(voucherStruct.BranchId) > 0)
                {
                    xctlVoucherHeader1.BranchId = voucherStruct.BranchId;

                    var entity = Branch.GetByBranchId(Convert.ToInt32(voucherStruct.BranchId), session: session);
                    xctlVoucherHeader1.VoucherHeaderName = entity.BranchName;
                }
            if (voucherStruct.SubsidiaryAccountId != null)
                if (Convert.ToInt32(voucherStruct.SubsidiaryAccountId) > 0)
                {
                    xctlVoucherHeader1.SubsidiaryAccountId = (int)voucherStruct.SubsidiaryAccountId;

                    var entity = SubsidiaryAccount.GetBySubsidiaryAccountId(Convert.ToInt32(voucherStruct.SubsidiaryAccountId), session: session);
                    xctlVoucherHeader1.VoucherHeaderName = entity.AccountName;
                }

            if (voucherStruct.DepartmentId != null)
                if (Convert.ToInt32(voucherStruct.DepartmentId) > 0)
                {
                    xctlVoucherHeader1.DepartmentId = voucherStruct.DepartmentId;

                    var entity = Department.GetByDepartmentId(Convert.ToInt32(voucherStruct.DepartmentId), session: session);
                    xctlVoucherHeader1.VoucherHeaderName = entity.DepartmentName;
                }

            if (voucherStruct.DivisionId != null)
                if (Convert.ToInt32(voucherStruct.DivisionId) > 0)
                {
                    xctlVoucherHeader1.DivisionId = voucherStruct.DivisionId;

                    var entity = Division.GetByDivisionId(Convert.ToInt32(voucherStruct.DivisionId), session: session);
                    xctlVoucherHeader1.VoucherHeaderName = entity.DivisionName;
                }

            if (voucherStruct.SectionId != null)
                if (Convert.ToInt32(voucherStruct.SectionId) > 0)
                {
                    xctlVoucherHeader1.SectionId = voucherStruct.SectionId;

                    var entity = Section.GetBySectionId(Convert.ToInt32(voucherStruct.SectionId), session: session);
                    xctlVoucherHeader1.VoucherHeaderName = entity.SectionName;
                }

            if (voucherStruct.ReferenceDocumentId != null)
            {
                xctlVoucherHeader1.ReferenceVoucherDocumentInfo = DocumentInfoView.GetByDocumentId((int)voucherStruct.ReferenceDocumentId, session: session);
            }

            xctlVoucherHeader1.SetForLiquidation(voucherStruct.IsForLiquidation);

            xctlVoucherHeader1.Tag = Enterprise.Controls.Globals.LoggedPersonnel;
            if (xctlVoucherHeader1.TransactionDate != null)
                xctlVoucherHeader1.TransactionDate = voucherStruct.TransactionDate;

            xctlVoucherHeader1.GetActiveBranchCompanyAccountingSetup();
            xctlVoucherHeader1.Particulars = voucherStruct.Particulars;

            xctlVoucherHeader1.TotalAmount = voucherStruct.TotalAmount;
            xctlVoucherHeader1.Tag = LoggedPersonnel;
            xctlVoucherHeader1.DocReference = voucherStruct.ReferenceDoc;
            xctlVoucherHeader1.CostCenterId = voucherStruct.CostCenterId;
            var voucherHeader = xctlVoucherHeader1.Save(xctlVoucherHeader1.DocCode + " Entry", voucherStruct.IsValidate);

            var docInfo = DocumentInfoView.GetByDocumentId(voucherHeader.DocumentId);
            voucherHeader.Particulars = docInfo.DocNo + ", " + voucherHeader.Particulars;
            voucherHeader.Save();
            voucherHeader.Reload();

            Enterprise.Controls.xctlAccountDetails xctlAccountDetails = new Enterprise.Controls.xctlAccountDetails();

            foreach (var dtl in voucherStruct.Detail)
            {
                if (dtl.Debit > 0)
                    xctlAccountDetails.AddDebitItem(AccountId: (int)dtl.AccountId,
                        Amount: dtl.Debit,
                        contactId: dtl.ContactId,
                        customerId: dtl.CustomerId,
                        providerId: dtl.ProviderId,
                        personnelId: dtl.PersonnelId,
                        clientId: dtl.ClientId,
                        branchId: dtl.BranchId,
                        subsidiaryAccountId: dtl.SubsidiaryAccountId,
                        memberId: dtl.MemberId,
                        accountsReceivableConfigId: dtl.AccountsReceivableConfigId,
                        accountsReceivableId: dtl.AccountsReceivableId,
                        accountsReceivableNonTradeId: dtl.AccountsReceivableNonTradeId,
                        accountsPayableConfigId: dtl.AccountsPayableConfigId,
                        accountsPayableId: dtl.AccountsPayableId,
                        accountsPayableNonTradeId: dtl.AccountsPayableNonTradeId,
                        costCenterId: dtl.CostCenterId,
                        departmentId: dtl.DepartmentId,
                        divisionId: dtl.DivisionId,
                        sectionId: dtl.SectionId,
                        remarks: dtl.Remarks,
                        additionalInfo: dtl.AdditionalInfo);

                if (dtl.Credit > 0)
                    xctlAccountDetails.AddCreditItem(
                        AccountId: (int)dtl.AccountId,
                        Amount: dtl.Credit,
                        contactId: dtl.ContactId,
                        customerId: dtl.CustomerId,
                        providerId: dtl.ProviderId,
                        personnelId: dtl.PersonnelId,
                        clientId: dtl.ClientId,
                        branchId: dtl.BranchId,
                        subsidiaryAccountId: dtl.SubsidiaryAccountId,
                        memberId: dtl.MemberId,

                        accountsReceivableConfigId: dtl.AccountsReceivableConfigId,
                        accountsReceivableId: dtl.AccountsReceivableId,
                        accountsReceivableNonTradeId: dtl.AccountsReceivableNonTradeId,
                        accountsPayableConfigId: dtl.AccountsPayableConfigId,
                        accountsPayableId: dtl.AccountsPayableId,
                        accountsPayableNonTradeId: dtl.AccountsPayableNonTradeId,

                        costCenterId: dtl.CostCenterId,
                        departmentId: dtl.DepartmentId,
                        divisionId: dtl.DivisionId,
                        sectionId: dtl.SectionId,


                        remarks: dtl.Remarks,
                        additionalInfo: dtl.AdditionalInfo);


            }

            xctlAccountDetails.saveVoucherDetail(voucherHeader, journalHeader: null, session: session);

            xctlAccountDetails.UpdateSubsidiaryLedgers(ref voucherHeader, session: session);


            //Add liquidation to list of JV liquidation

            if (voucherStruct.VoucherIdToBeLiquidated != null)
            {
                //Save JVLiquadation
                var jvLiquidation = new JV_Liquidation(session);
                jvLiquidation.ReferenceDocumentId = voucherStruct.ReferenceDocumentId; //PO that contains the voucher number of supplier advance
                jvLiquidation.ReferenceServiceDocumentId = voucherStruct.ServiceDocumentId;
                jvLiquidation.Mother_VoucherId = voucherStruct.VoucherIdToBeLiquidated;
                jvLiquidation.Liquidation_VoucherId = voucherHeader.VoucherId; //liquidation voucher

                //  if (currentLiquidation != null)
                //      jvLiquidation.ReferenceServiceDetailIds = currentLiquidation.StockReceiptDetailIds;

                jvLiquidation.Save();
                jvLiquidation.Reload();
            }

            return voucherHeader;
        }



        #endregion "Accounting"

        #region "Timekeeping"


        public static Enterprise.Types.Generated.XPO.Timekeeping.TimekeepingSession ActiveTimekeepingSession
        {
            get { return activeTimekeepingSession; }
            set
            {
                activeTimekeepingSession = value;
            }
        }

        public static bool IsAutoUpdateBiometricUserUponTimeDataDownload
        {
            get { return isAutoUpdateBiometricUserUponTimeDataDownlo; }
            set
            {
                isAutoUpdateBiometricUserUponTimeDataDownlo = value;
            }
        }


        public static Enterprise.Types.Generated.XPO.Timekeeping.ShiftSchedule RegularShift
        {
            get;
            set;
        }
        public static string[] RestDays
        {
            get;
            set;
        }
        private static int _minimumOT = 1;
        public static int MinimumOverTime
        {
            get
            { return _minimumOT; }
            set
            {
                _minimumOT = value;
            }
        }

        #endregion "Timekeeping"

        #region "Inventory"

        public static bool IsEnableInventory
        {
            get;
            set;
        }

        /// <summary>
        /// Used for sales entry 
        /// signifies that costing in inventory is not used or ignored
        /// </summary>
        public static bool IsIgnoreCosting
        {
            get;
            set;
        }

        public static bool IsAllowNegativeInventory
        {
            get;
            set;
        }

        public static string QuantityDisplayFormatString
        {
            get; set;
        }

        public static bool IsMergeConsignmentsOfTheSameProvider
        {
            get;
            set;
        }

        private static int? _warehouseCount;
        public static int? WarehouseCount
        {
            get
            {
                if (_warehouseCount == null)
                    _warehouseCount = Warehouse.GetRowCount();

                return _warehouseCount;
            }
            set
            {
                _warehouseCount = value;
            }
        }


        /// <summary>
        /// Used in printing of PO
        /// </summary>
        //public static string StockNamingConventionPrefix
        //{
        //    get;
        //    set;
        //}

        private static XPCollection _ButtonAssignments;
        public static XPCollection ButtonAssignments
        {
            get
            {
                if (_ButtonAssignments == null)
                    _ButtonAssignments = ButtonAssignment.GetAllButtonAssignments(Enterprise.Controls.Globals.DefaultBranch.BranchId);
                else
                {
                    if (_ButtonAssignments.Count == 0)
                        _ButtonAssignments = ButtonAssignment.GetAllButtonAssignments(Enterprise.Controls.Globals.DefaultBranch.BranchId);
                }
                return _ButtonAssignments;
            }
            set
            {
                _ButtonAssignments = value;
            }
        }
        public static void ButtonAssignmentsRefresh(Session session = null)
        {

            if (session == null)
            { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }

            _ButtonAssignments = ButtonAssignment.GetAllButtonAssignments(Enterprise.Controls.Globals.DefaultBranch.BranchId, session: session);
        }

        public static int CurrentStockClassId;
        public static int CurrentWarehouseId;

        #region "StockQuery"

        public static Stock GetStockByStockId(int stockId, Session session = null)
        {
            Stock stock = (Stock)Globals.StockList.Lookup(Convert.ToInt32(stockId));

            if (stock == null)
            {
                stock = Stock.GetByStockId(stockId, session);
            }
            return stock;
        }


        //public static void ShowStockClass(int warehouseID,string strInnerJoin = null, string strWhere = null)
        //{
        //    Enterprise.Controls.Dialogs.xdlgStockClass dlg = new Controls.Dialogs.xdlgStockClass();
        //    dlg.strInnerJoin = strInnerJoin;
        //    dlg.strWhere = strWhere;
        //    dlg.LoadData();
        //    dlg.ShowDialog();
        //    if (dlg.DialogResult == DialogResult.OK)
        //    {
        //        if (!IsShowStockInventory)
        //        {
        //            Enterprise.Controls.Dialogs.xdlgStockByDescription xdlg = new Controls.Dialogs.xdlgStockByDescription();
        //            xdlg.LoadData(dlg.StockClassId);
        //            xdlg.ShowDialog();
        //            if (xdlg.DialogResult == DialogResult.OK)
        //                this.zctlStockTransactionDetails1.AppendStock(xdlg.StockIdSelected);
        //        }
        //        else
        //        {
        //            Enterprise.Controls.Dialogs.xdlgStockInventoryView xdlg = new Controls.Dialogs.xdlgStockInventoryView();
        //            xdlg.WhereClause = " WarehouseId=" + warehouseID;
        //            xdlg.LoadData(dlg.StockClassId);
        //            xdlg.ShowDialog();
        //            if (xdlg.DialogResult == DialogResult.OK)
        //                this.zctlStockTransactionDetails1.AppendStock(stockId: xdlg.StockIdSelected, stockInventoryId: (int)xdlg.StockInventoryIdSelected);
        //        }
        //    }

        //}


        #endregion "StockQuery"

        //public static void ComputeCost(Enterprise.Controls.DerivedClasses.McGridView gridView1, DevExpress.XtraGrid.Views.Base.CellValueChangedEventArgs e)
        //{
        //    Boolean IsNullQty = Convert.IsDBNull(gridView1.GetRowCellValue(e.RowHandle, gridView1.Columns["Quantity"]));
        //    Boolean IsNullUnitCost = Convert.IsDBNull(gridView1.GetRowCellValue(e.RowHandle, gridView1.Columns["UnitCost"]));

        //    Boolean IsNullPackedQty = Convert.IsDBNull(gridView1.GetRowCellValue(e.RowHandle, gridView1.Columns["PackedQty"]));
        //    Boolean IsNullPackedUnitCost = Convert.IsDBNull(gridView1.GetRowCellValue(e.RowHandle, gridView1.Columns["PackedUnitCost"]));

        //    bool IsTaxIncluded = false;

        //    if (!Convert.IsDBNull(gridView1.GetRowCellValue(e.RowHandle, gridView1.Columns["IsTaxIncluded"])))
        //        IsTaxIncluded = Convert.ToBoolean(gridView1.GetRowCellValue(e.RowHandle, gridView1.Columns["IsTaxIncluded"]));

        //    bool unitCostIsTaxIncluded = Convert.ToBoolean(gridView1.GetRowCellValue(e.RowHandle, gridView1.Columns["UnitCostIsTaxIncluded"]));

        //    if (!IsNullQty && !IsNullUnitCost)
        //    {
        //        var unitCost = Convert.ToDecimal(gridView1.GetRowCellValue(e.RowHandle, gridView1.Columns["UnitCost"]));
        //        var qty = Convert.ToDecimal(gridView1.GetRowCellValue(e.RowHandle, gridView1.Columns["Quantity"]));

        //        decimal unitCostTaxExcluded = 0;
        //        decimal unitCostTax = 0;
        //        decimal unitCostTaxIncluded = 0;
        //        decimal VAT_InputAmount = 0;
        //        decimal TotalSalesTaxAmount = 0;

        //        if (unitCost > 0 && qty > 0)
        //        {
        //            if (!unitCostIsTaxIncluded)
        //            {
        //                VAT_InputAmount = Math.Round((decimal)unitCost * (decimal)Enterprise.Controls.Globals.VAT_InputRate, 2);
        //                unitCostTaxExcluded = (decimal)unitCost;
        //                unitCostTaxIncluded = Math.Round((decimal)unitCost + (decimal)VAT_InputAmount, 2);
        //            }
        //            else
        //            {
        //                unitCostTaxExcluded = ((decimal)unitCost / (1 + ((decimal)Enterprise.Controls.Globals.VAT_InputRate)));

        //                unitCostTax = (decimal)unitCost - ((decimal)unitCost / (1 + ((decimal)Enterprise.Controls.Globals.VAT_InputRate)));

        //                VAT_InputAmount = Math.Round((decimal)unitCost - unitCostTaxExcluded, 2);
        //                unitCostTaxIncluded = Math.Round((decimal)unitCost, 2);

        //            }

        //            TotalSalesTaxAmount = Math.Round(VAT_InputAmount * qty, 2);

        //            var TotalCostTaxExcluded = Math.Round((decimal)qty * (decimal)unitCostTaxExcluded, 2);
        //            var TotalCostTaxIncluded = Math.Round((decimal)qty * (decimal)unitCostTaxIncluded, 2);

        //            gridView1.SetRowCellValue(e.RowHandle, gridView1.Columns["UnitCostTax"], Convert.ToDecimal(unitCostTax));

        //            gridView1.SetRowCellValue(e.RowHandle, gridView1.Columns["TotalCost"], Convert.ToDecimal(Convert.ToDecimal(TotalCostTaxExcluded)));

        //            gridView1.SetRowCellValue(e.RowHandle, gridView1.Columns["UnitCostTaxExcluded"], Convert.ToDecimal(Convert.ToDecimal(unitCostTaxExcluded)));
        //            gridView1.SetRowCellValue(e.RowHandle, gridView1.Columns["TotalCostTaxExcluded"], Convert.ToDecimal(Convert.ToDecimal(TotalCostTaxExcluded)));

        //            gridView1.SetRowCellValue(e.RowHandle, gridView1.Columns["UnitCostTaxIncluded"], Convert.ToDecimal(Convert.ToDecimal(unitCostTaxIncluded)));
        //            gridView1.SetRowCellValue(e.RowHandle, gridView1.Columns["TotalCostTaxIncluded"], Convert.ToDecimal(Convert.ToDecimal(TotalCostTaxIncluded)));

        //            gridView1.SetRowCellValue(e.RowHandle, gridView1.Columns["VAT_InputAmount"], Convert.ToDecimal(Convert.ToDecimal(TotalSalesTaxAmount)));

        //            var lineTotalCost = Convert.ToDecimal(gridView1.GetRowCellValue(e.RowHandle, gridView1.Columns["TotalCost"]));
        //            // var lineTotalCost = Convert.ToDecimal(gridView1.GetRowCellValue(e.RowHandle, gridView1.Columns["TotalCost"]));

        //            // gridView1.SetRowCellValue(e.RowHandle, gridView1.Columns["Margin"], Convert.ToDecimal(lineTotalCost) - Convert.ToDecimal(lineTotalCost));


        //        }


        //    }

        //    if (!IsNullPackedQty && !IsNullPackedUnitCost)
        //    {
        //        var unitCost = Convert.ToDecimal(gridView1.GetRowCellValue(e.RowHandle, gridView1.Columns["PackedUnitCost"]));
        //        var qty = Convert.ToDecimal(gridView1.GetRowCellValue(e.RowHandle, gridView1.Columns["PackedQty"]));

        //        decimal unitCostTaxExcluded = 0;
        //        decimal unitCostTax = 0;
        //        decimal unitCostTaxIncluded = 0;
        //        decimal VAT_InputAmount = 0;
        //        decimal TotalSalesTaxAmount = 0;

        //        if (unitCost > 0 && qty > 0)
        //        {
        //            if (!unitCostIsTaxIncluded)
        //            {
        //                VAT_InputAmount = Math.Round((decimal)unitCost * (decimal)Enterprise.Controls.Globals.VAT_InputRate, 2);
        //                unitCostTaxExcluded = (decimal)unitCost;
        //                unitCostTaxIncluded = Math.Round((decimal)unitCost + (decimal)VAT_InputAmount, 2);
        //            }
        //            else
        //            {

        //                unitCostTaxExcluded = ((decimal)unitCost / (1 + ((decimal)Enterprise.Controls.Globals.VAT_InputRate)));

        //                unitCostTax = (decimal)unitCost - ((decimal)unitCost / (1 + ((decimal)Enterprise.Controls.Globals.VAT_InputRate)));

        //                VAT_InputAmount = Math.Round((decimal)unitCost - unitCostTaxExcluded, 2);
        //            }

        //            TotalSalesTaxAmount = Math.Round(VAT_InputAmount * qty, 2);

        //            var TotalCostTaxExcluded = Math.Round((decimal)qty * (decimal)unitCostTaxExcluded, 2);
        //            var TotalCostTaxIncluded = Math.Round((decimal)qty * (decimal)unitCostTaxIncluded, 2);

        //            gridView1.SetRowCellValue(e.RowHandle, gridView1.Columns["PackedUnitCostTax"], Convert.ToDecimal(unitCostTax));

        //            gridView1.SetRowCellValue(e.RowHandle, gridView1.Columns["PackedUnitCostTaxExcluded"], Convert.ToDecimal(Convert.ToDecimal(TotalCostTaxExcluded)));

        //            gridView1.SetRowCellValue(e.RowHandle, gridView1.Columns["PackedUnitCostTaxExcluded"], Convert.ToDecimal(Convert.ToDecimal(unitCostTaxExcluded)));
        //            gridView1.SetRowCellValue(e.RowHandle, gridView1.Columns["PackedTotalCostTaxExcluded"], Convert.ToDecimal(Convert.ToDecimal(TotalCostTaxExcluded)));

        //            gridView1.SetRowCellValue(e.RowHandle, gridView1.Columns["PackedUnitCostTaxIncluded"], Convert.ToDecimal(Convert.ToDecimal(unitCostTaxIncluded)));
        //            gridView1.SetRowCellValue(e.RowHandle, gridView1.Columns["PackedTotalCostTaxIncluded"], Convert.ToDecimal(Convert.ToDecimal(TotalCostTaxIncluded)));


        //            gridView1.SetRowCellValue(e.RowHandle, gridView1.Columns["VAT_InputAmount"], Convert.ToDecimal(Convert.ToDecimal(TotalSalesTaxAmount)));

        //            var lineTotalCost = Convert.ToDecimal(gridView1.GetRowCellValue(e.RowHandle, gridView1.Columns["PackeddTotalCost"]));
        //            // var lineTotalCost = Convert.ToDecimal(gridView1.GetRowCellValue(e.RowHandle, gridView1.Columns["TotalCost"]));

        //            // gridView1.SetRowCellValue(e.RowHandle, gridView1.Columns["Margin"], Convert.ToDecimal(lineTotalCost) - Convert.ToDecimal(lineTotalCost));


        //        }


        //    }

        //}

        public static void ComputeCost(DevExpress.XtraGrid.Views.Grid.GridView gridView1, DevExpress.XtraGrid.Views.Base.CellValueChangedEventArgs e)
        {
            Boolean IsNullQty = Convert.IsDBNull(gridView1.GetRowCellValue(e.RowHandle, gridView1.Columns["Quantity"]));
            Boolean IsNullUnitCost = Convert.IsDBNull(gridView1.GetRowCellValue(e.RowHandle, gridView1.Columns["UnitCost"]));

            Boolean IsNullPackedQty = Convert.IsDBNull(gridView1.GetRowCellValue(e.RowHandle, gridView1.Columns["PackedQty"]));
            Boolean IsNullPackedUnitCost = Convert.IsDBNull(gridView1.GetRowCellValue(e.RowHandle, gridView1.Columns["PackedUnitCost"]));

            bool IsTaxIncluded = false;
            bool unitCostIsTaxIncluded = false;
            if (!Convert.IsDBNull(gridView1.GetRowCellValue(e.RowHandle, gridView1.Columns["IsTaxIncluded"])))
                IsTaxIncluded = Convert.ToBoolean(gridView1.GetRowCellValue(e.RowHandle, gridView1.Columns["IsTaxIncluded"]));

            if (e.Column.FieldName == "UnitCostIsTaxIncluded")
            {
                unitCostIsTaxIncluded = Convert.ToBoolean(e.Value);
            }
            else
                unitCostIsTaxIncluded = Convert.ToBoolean(gridView1.GetRowCellValue(e.RowHandle, gridView1.Columns["UnitCostIsTaxIncluded"]));

            if (!IsNullQty && !IsNullUnitCost)
            {
                var unitCost = Convert.ToDecimal(gridView1.GetRowCellValue(e.RowHandle, gridView1.Columns["UnitCost"]));
                var qty = Convert.ToDecimal(gridView1.GetRowCellValue(e.RowHandle, gridView1.Columns["Quantity"]));

                decimal unitCostTaxExcluded = 0;
                decimal unitCostTax = 0;
                decimal unitCostTaxIncluded = 0;
                decimal VAT_InputAmount = 0;
                decimal TotalSalesTaxAmount = 0;

                if (unitCost > 0 && qty > 0)
                {
                    if (!unitCostIsTaxIncluded)
                    {
                        VAT_InputAmount = Math.Round((decimal)unitCost * (decimal)Enterprise.Controls.Globals.VAT_InputRate, 2);
                        unitCostTax = Math.Round((decimal)unitCost * (decimal)Enterprise.Controls.Globals.VAT_InputRate, 2);
                        unitCostTaxExcluded = (decimal)unitCost;
                        unitCostTaxIncluded = Math.Round((decimal)unitCost + (decimal)VAT_InputAmount, 2);
                    }
                    else
                    {
                        unitCostTaxExcluded = ((decimal)unitCost / (1 + ((decimal)Enterprise.Controls.Globals.VAT_InputRate)));

                        unitCostTax = (decimal)unitCost - ((decimal)unitCost / (1 + ((decimal)Enterprise.Controls.Globals.VAT_InputRate)));

                        VAT_InputAmount = Math.Round((decimal)unitCost - unitCostTaxExcluded, 2);
                        unitCostTaxIncluded = Math.Round((decimal)unitCost, 2);
                    }

                    TotalSalesTaxAmount = Math.Round(VAT_InputAmount * qty, 2);

                    var TotalCostTaxExcluded = Math.Round((decimal)qty * (decimal)unitCostTaxExcluded, 2);
                    var TotalCostTaxIncluded = Math.Round((decimal)qty * (decimal)unitCostTaxIncluded, 2);

                    gridView1.SetRowCellValue(e.RowHandle, gridView1.Columns["UnitCostTax"], Convert.ToDecimal(unitCostTax));

                    gridView1.SetRowCellValue(e.RowHandle, gridView1.Columns["TotalCost"], Convert.ToDecimal(TotalCostTaxExcluded));

                    gridView1.SetRowCellValue(e.RowHandle, gridView1.Columns["UnitCostTaxExcluded"], Convert.ToDecimal(unitCostTaxExcluded));
                    gridView1.SetRowCellValue(e.RowHandle, gridView1.Columns["TotalCostTaxExcluded"], Convert.ToDecimal(TotalCostTaxExcluded));

                    gridView1.SetRowCellValue(e.RowHandle, gridView1.Columns["UnitCostTaxIncluded"], Convert.ToDecimal(unitCostTaxIncluded));
                    gridView1.SetRowCellValue(e.RowHandle, gridView1.Columns["TotalCostTaxIncluded"], Convert.ToDecimal(TotalCostTaxIncluded));

                    gridView1.SetRowCellValue(e.RowHandle, gridView1.Columns["VAT_InputAmount"], Convert.ToDecimal(TotalSalesTaxAmount));

                    var lineTotalCost = Convert.ToDecimal(gridView1.GetRowCellValue(e.RowHandle, gridView1.Columns["TotalCost"]));
                    // var lineTotalCost = Convert.ToDecimal(gridView1.GetRowCellValue(e.RowHandle, gridView1.Columns["TotalCost"]));

                    // gridView1.SetRowCellValue(e.RowHandle, gridView1.Columns["Margin"], Convert.ToDecimal(lineTotalCost) - Convert.ToDecimal(lineTotalCost));

                }


            }

            if (!IsNullPackedQty && !IsNullPackedUnitCost)
            {
                var unitCost = Convert.ToDecimal(gridView1.GetRowCellValue(e.RowHandle, gridView1.Columns["PackedUnitCost"]));
                var qty = Convert.ToDecimal(gridView1.GetRowCellValue(e.RowHandle, gridView1.Columns["PackedQty"]));

                decimal unitCostTaxExcluded = 0;
                decimal unitCostTax = 0;
                decimal unitCostTaxIncluded = 0;
                decimal VAT_InputAmount = 0;
                decimal TotalSalesTaxAmount = 0;

                if (unitCost > 0 && qty > 0)
                {
                    if (!unitCostIsTaxIncluded)
                    {
                        VAT_InputAmount = Math.Round((decimal)unitCost * (decimal)Enterprise.Controls.Globals.VAT_InputRate, 2);
                        unitCostTaxExcluded = (decimal)unitCost;
                        unitCostTaxIncluded = Math.Round((decimal)unitCost + (decimal)VAT_InputAmount, 2);
                    }
                    else
                    {

                        unitCostTaxExcluded = ((decimal)unitCost / (1 + ((decimal)Enterprise.Controls.Globals.VAT_InputRate)));

                        unitCostTax = (decimal)unitCost - ((decimal)unitCost / (1 + ((decimal)Enterprise.Controls.Globals.VAT_InputRate)));

                        VAT_InputAmount = Math.Round((decimal)unitCost - unitCostTaxExcluded, 2);
                    }

                    TotalSalesTaxAmount = Math.Round(VAT_InputAmount * qty, 2);

                    var TotalCostTaxExcluded = Math.Round((decimal)qty * (decimal)unitCostTaxExcluded, 2);
                    var TotalCostTaxIncluded = Math.Round((decimal)qty * (decimal)unitCostTaxIncluded, 2);

                    gridView1.SetRowCellValue(e.RowHandle, gridView1.Columns["PackedUnitCostTax"], Convert.ToDecimal(unitCostTax));

                    gridView1.SetRowCellValue(e.RowHandle, gridView1.Columns["PackedUnitCostTaxExcluded"], Convert.ToDecimal(Convert.ToDecimal(TotalCostTaxExcluded)));

                    gridView1.SetRowCellValue(e.RowHandle, gridView1.Columns["PackedUnitCostTaxExcluded"], Convert.ToDecimal(Convert.ToDecimal(unitCostTaxExcluded)));
                    gridView1.SetRowCellValue(e.RowHandle, gridView1.Columns["PackedTotalCostTaxExcluded"], Convert.ToDecimal(Convert.ToDecimal(TotalCostTaxExcluded)));

                    gridView1.SetRowCellValue(e.RowHandle, gridView1.Columns["PackedUnitCostTaxIncluded"], Convert.ToDecimal(Convert.ToDecimal(unitCostTaxIncluded)));
                    gridView1.SetRowCellValue(e.RowHandle, gridView1.Columns["PackedTotalCostTaxIncluded"], Convert.ToDecimal(Convert.ToDecimal(TotalCostTaxIncluded)));


                    gridView1.SetRowCellValue(e.RowHandle, gridView1.Columns["VAT_InputAmount"], Convert.ToDecimal(Convert.ToDecimal(TotalSalesTaxAmount)));

                    var lineTotalCost = Convert.ToDecimal(gridView1.GetRowCellValue(e.RowHandle, gridView1.Columns["PackeddTotalCost"]));
                    // var lineTotalCost = Convert.ToDecimal(gridView1.GetRowCellValue(e.RowHandle, gridView1.Columns["TotalCost"]));

                    // gridView1.SetRowCellValue(e.RowHandle, gridView1.Columns["Margin"], Convert.ToDecimal(lineTotalCost) - Convert.ToDecimal(lineTotalCost));


                }


            }

            var tCost = Convert.ToDecimal(gridView1.GetRowCellValue(e.RowHandle, gridView1.Columns["TotalCost"]));
            if (tCost > 0)
            {
                //decimal tCost = Convert.ToDecimal(Columns["TotalCost"]);
                if (tCost > 0)
                {
                    decimal tPrice = Convert.ToDecimal(gridView1.GetRowCellValue(e.RowHandle, gridView1.Columns["TotalPrice"]));
                    if (tPrice > 0)
                    {
                        var tMargin = tPrice - tCost;
                        gridView1.SetRowCellValue(e.RowHandle, gridView1.Columns["Magin"], tMargin);
                    }
                }
            }

        }

        public static void ComputeCost(DevExpress.XtraGrid.Views.Grid.GridView gridView1, DevExpress.XtraGrid.Views.Grid.CustomRowCellEditEventArgs e)
        {
            Boolean IsNullQty = Convert.IsDBNull(gridView1.GetRowCellValue(e.RowHandle, gridView1.Columns["Quantity"]));
            Boolean IsNullUnitCost = Convert.IsDBNull(gridView1.GetRowCellValue(e.RowHandle, gridView1.Columns["UnitCost"]));

            Boolean IsNullPackedQty = Convert.IsDBNull(gridView1.GetRowCellValue(e.RowHandle, gridView1.Columns["PackedQty"]));
            Boolean IsNullPackedUnitCost = Convert.IsDBNull(gridView1.GetRowCellValue(e.RowHandle, gridView1.Columns["PackedUnitCost"]));

            bool IsTaxIncluded = false;
            bool unitCostIsTaxIncluded = false;
            if (!Convert.IsDBNull(gridView1.GetRowCellValue(e.RowHandle, gridView1.Columns["IsTaxIncluded"])))
                IsTaxIncluded = Convert.ToBoolean(gridView1.GetRowCellValue(e.RowHandle, gridView1.Columns["IsTaxIncluded"]));

            //if (e.Column.FieldName == "UnitCostIsTaxIncluded")
            //{
            //    unitCostIsTaxIncluded = Convert.ToBoolean(e.Value);
            //}
            //else
            unitCostIsTaxIncluded = Convert.ToBoolean(gridView1.GetRowCellValue(e.RowHandle, gridView1.Columns["UnitCostIsTaxIncluded"]));

            if (!IsNullQty && !IsNullUnitCost)
            {
                var unitCost = Convert.ToDecimal(gridView1.GetRowCellValue(e.RowHandle, gridView1.Columns["UnitCost"]));
                var qty = Convert.ToDecimal(gridView1.GetRowCellValue(e.RowHandle, gridView1.Columns["Quantity"]));

                decimal unitCostTaxExcluded = 0;
                decimal unitCostTax = 0;
                decimal unitCostTaxIncluded = 0;
                decimal VAT_InputAmount = 0;
                decimal TotalSalesTaxAmount = 0;

                if (unitCost > 0 && qty > 0)
                {
                    if (!unitCostIsTaxIncluded)
                    {
                        VAT_InputAmount = Math.Round((decimal)unitCost * (decimal)Enterprise.Controls.Globals.VAT_InputRate, 2);
                        unitCostTax = Math.Round((decimal)unitCost * (decimal)Enterprise.Controls.Globals.VAT_InputRate, 2);

                        unitCostTaxExcluded = (decimal)unitCost;
                        unitCostTaxIncluded = Math.Round((decimal)unitCost + (decimal)VAT_InputAmount, 2);
                    }
                    else
                    {
                        unitCostTaxExcluded = ((decimal)unitCost / (1 + ((decimal)Enterprise.Controls.Globals.VAT_InputRate)));

                        unitCostTax = (decimal)unitCost - ((decimal)unitCost / (1 + ((decimal)Enterprise.Controls.Globals.VAT_InputRate)));

                        VAT_InputAmount = Math.Round((decimal)unitCost - unitCostTaxExcluded, 2);
                        unitCostTaxIncluded = Math.Round((decimal)unitCost, 2);
                    }

                    TotalSalesTaxAmount = Math.Round(VAT_InputAmount * qty, 2);

                    var TotalCostTaxExcluded = Math.Round((decimal)qty * (decimal)unitCostTaxExcluded, 2);
                    var TotalCostTaxIncluded = Math.Round((decimal)qty * (decimal)unitCostTaxIncluded, 2);

                    gridView1.SetRowCellValue(e.RowHandle, gridView1.Columns["UnitCostTax"], Convert.ToDecimal(unitCostTax));

                    gridView1.SetRowCellValue(e.RowHandle, gridView1.Columns["TotalCost"], Convert.ToDecimal(TotalCostTaxExcluded));

                    gridView1.SetRowCellValue(e.RowHandle, gridView1.Columns["UnitCostTaxExcluded"], Convert.ToDecimal(unitCostTaxExcluded));
                    gridView1.SetRowCellValue(e.RowHandle, gridView1.Columns["TotalCostTaxExcluded"], Convert.ToDecimal(TotalCostTaxExcluded));

                    gridView1.SetRowCellValue(e.RowHandle, gridView1.Columns["UnitCostTaxIncluded"], Convert.ToDecimal(unitCostTaxIncluded));
                    gridView1.SetRowCellValue(e.RowHandle, gridView1.Columns["TotalCostTaxIncluded"], Convert.ToDecimal(TotalCostTaxIncluded));

                    gridView1.SetRowCellValue(e.RowHandle, gridView1.Columns["VAT_InputAmount"], Convert.ToDecimal(TotalSalesTaxAmount));

                    var lineTotalCost = Convert.ToDecimal(gridView1.GetRowCellValue(e.RowHandle, gridView1.Columns["TotalCost"]));
                    // var lineTotalCost = Convert.ToDecimal(gridView1.GetRowCellValue(e.RowHandle, gridView1.Columns["TotalCost"]));

                    // gridView1.SetRowCellValue(e.RowHandle, gridView1.Columns["Margin"], Convert.ToDecimal(lineTotalCost) - Convert.ToDecimal(lineTotalCost));

                }


            }

            if (!IsNullPackedQty && !IsNullPackedUnitCost)
            {
                var unitCost = Convert.ToDecimal(gridView1.GetRowCellValue(e.RowHandle, gridView1.Columns["PackedUnitCost"]));
                var qty = Convert.ToDecimal(gridView1.GetRowCellValue(e.RowHandle, gridView1.Columns["PackedQty"]));

                decimal unitCostTaxExcluded = 0;
                decimal unitCostTax = 0;
                decimal unitCostTaxIncluded = 0;
                decimal VAT_InputAmount = 0;
                decimal TotalSalesTaxAmount = 0;

                if (unitCost > 0 && qty > 0)
                {
                    if (!unitCostIsTaxIncluded)
                    {
                        VAT_InputAmount = Math.Round((decimal)unitCost * (decimal)Enterprise.Controls.Globals.VAT_InputRate, 2);
                        unitCostTaxExcluded = (decimal)unitCost;
                        unitCostTaxIncluded = Math.Round((decimal)unitCost + (decimal)VAT_InputAmount, 2);
                    }
                    else
                    {

                        unitCostTaxExcluded = ((decimal)unitCost / (1 + ((decimal)Enterprise.Controls.Globals.VAT_InputRate)));

                        unitCostTax = (decimal)unitCost - ((decimal)unitCost / (1 + ((decimal)Enterprise.Controls.Globals.VAT_InputRate)));

                        VAT_InputAmount = Math.Round((decimal)unitCost - unitCostTaxExcluded, 2);
                    }

                    TotalSalesTaxAmount = Math.Round(VAT_InputAmount * qty, 2);

                    var TotalCostTaxExcluded = Math.Round((decimal)qty * (decimal)unitCostTaxExcluded, 2);
                    var TotalCostTaxIncluded = Math.Round((decimal)qty * (decimal)unitCostTaxIncluded, 2);

                    gridView1.SetRowCellValue(e.RowHandle, gridView1.Columns["PackedUnitCostTax"], Convert.ToDecimal(unitCostTax));

                    gridView1.SetRowCellValue(e.RowHandle, gridView1.Columns["PackedUnitCostTaxExcluded"], Convert.ToDecimal(Convert.ToDecimal(TotalCostTaxExcluded)));

                    gridView1.SetRowCellValue(e.RowHandle, gridView1.Columns["PackedUnitCostTaxExcluded"], Convert.ToDecimal(Convert.ToDecimal(unitCostTaxExcluded)));
                    gridView1.SetRowCellValue(e.RowHandle, gridView1.Columns["PackedTotalCostTaxExcluded"], Convert.ToDecimal(Convert.ToDecimal(TotalCostTaxExcluded)));

                    gridView1.SetRowCellValue(e.RowHandle, gridView1.Columns["PackedUnitCostTaxIncluded"], Convert.ToDecimal(Convert.ToDecimal(unitCostTaxIncluded)));
                    gridView1.SetRowCellValue(e.RowHandle, gridView1.Columns["PackedTotalCostTaxIncluded"], Convert.ToDecimal(Convert.ToDecimal(TotalCostTaxIncluded)));


                    gridView1.SetRowCellValue(e.RowHandle, gridView1.Columns["VAT_InputAmount"], Convert.ToDecimal(Convert.ToDecimal(TotalSalesTaxAmount)));

                    var lineTotalCost = Convert.ToDecimal(gridView1.GetRowCellValue(e.RowHandle, gridView1.Columns["PackeddTotalCost"]));
                    // var lineTotalCost = Convert.ToDecimal(gridView1.GetRowCellValue(e.RowHandle, gridView1.Columns["TotalCost"]));

                    // gridView1.SetRowCellValue(e.RowHandle, gridView1.Columns["Margin"], Convert.ToDecimal(lineTotalCost) - Convert.ToDecimal(lineTotalCost));


                }


            }

            var tCost = Convert.ToDecimal(gridView1.GetRowCellValue(e.RowHandle, gridView1.Columns["TotalCost"]));
            if (tCost > 0)
            {
                //decimal tCost = Convert.ToDecimal(Columns["TotalCost"]);
                if (tCost > 0)
                {
                    decimal tPrice = Convert.ToDecimal(gridView1.GetRowCellValue(e.RowHandle, gridView1.Columns["TotalPrice"]));
                    if (tPrice > 0)
                    {
                        var tMargin = tPrice - tCost;
                        gridView1.SetRowCellValue(e.RowHandle, gridView1.Columns["Magin"], tMargin);
                    }
                }
            }

        }

        public static void ComputePrice(DevExpress.XtraGrid.Views.Grid.GridView gridView1, DevExpress.XtraGrid.Views.Base.CellValueChangedEventArgs e)
        {
            Boolean IsNullQty = Convert.IsDBNull(gridView1.GetRowCellValue(e.RowHandle, gridView1.Columns["Quantity"]));
            Boolean IsNullUnitPrice = Convert.IsDBNull(gridView1.GetRowCellValue(e.RowHandle, gridView1.Columns["UnitPrice"]));

            Boolean IsNullPackedQty = Convert.IsDBNull(gridView1.GetRowCellValue(e.RowHandle, gridView1.Columns["PackedQty"]));
            Boolean IsNullPackedUnitPrice = Convert.IsDBNull(gridView1.GetRowCellValue(e.RowHandle, gridView1.Columns["PackedUnitPrice"]));

            bool IsTaxIncluded = false;

            if (!Convert.IsDBNull(gridView1.GetRowCellValue(e.RowHandle, gridView1.Columns["IsTaxIncluded"])))
                IsTaxIncluded = Convert.ToBoolean(gridView1.GetRowCellValue(e.RowHandle, gridView1.Columns["IsTaxIncluded"]));

            bool unitPriceIsTaxIncluded = Convert.ToBoolean(gridView1.GetRowCellValue(e.RowHandle, gridView1.Columns["UnitPriceIsTaxIncluded"]));

            bool IsZeroRated = false;
            if (!Convert.IsDBNull(gridView1.GetRowCellValue(e.RowHandle, gridView1.Columns["IsZeroRated"])))
                IsZeroRated = Convert.ToBoolean(gridView1.GetRowCellValue(e.RowHandle, gridView1.Columns["IsZeroRated"]));

            if (IsZeroRated)
            {
                IsTaxIncluded = false;
                unitPriceIsTaxIncluded = false;
            }

            if (!IsNullQty && !IsNullUnitPrice)
            {
                var unitPrice = Convert.ToDecimal(gridView1.GetRowCellValue(e.RowHandle, gridView1.Columns["UnitPrice"]));
                var qty = Convert.ToDecimal(gridView1.GetRowCellValue(e.RowHandle, gridView1.Columns["Quantity"]));

                decimal unitPriceTaxExcluded = 0;
                decimal unitPriceTax = 0;
                decimal unitPriceTaxIncluded = 0;
                decimal VAT_OutputAmount = 0;
                decimal TotalSalesTaxAmount = 0;

                //  if (unitPrice > 0 && qty > 0)
                {
                    if (!unitPriceIsTaxIncluded)
                    {
                        VAT_OutputAmount = Math.Round((decimal)unitPrice * (decimal)Enterprise.Controls.Globals.VAT_OutputRate, 2);
                        unitPriceTaxExcluded = (decimal)unitPrice;
                        unitPriceTaxIncluded = Math.Round((decimal)unitPrice + (decimal)VAT_OutputAmount, 2);
                    }
                    else
                    {
                        unitPriceTaxExcluded = ((decimal)unitPrice / (1 + ((decimal)Enterprise.Controls.Globals.VAT_OutputRate)));

                        unitPriceTax = (decimal)unitPrice - ((decimal)unitPrice / (1 + ((decimal)Enterprise.Controls.Globals.VAT_OutputRate)));

                        VAT_OutputAmount = Math.Round((decimal)unitPrice - unitPriceTaxExcluded, 2);
                        unitPriceTaxIncluded = Math.Round((decimal)unitPrice, 2);

                    }

                    TotalSalesTaxAmount = Math.Round(VAT_OutputAmount * qty, 2);

                    var TotalPriceTaxExcluded = Math.Round((decimal)qty * (decimal)unitPriceTaxExcluded, 2);
                    var TotalPriceTaxIncluded = Math.Round((decimal)qty * (decimal)unitPriceTaxIncluded, 2);

                    gridView1.SetRowCellValue(e.RowHandle, gridView1.Columns["UnitPriceTax"], Convert.ToDecimal(unitPriceTax));

                    gridView1.SetRowCellValue(e.RowHandle, gridView1.Columns["TotalPrice"], Convert.ToDecimal(Convert.ToDecimal(TotalPriceTaxExcluded)));

                    gridView1.SetRowCellValue(e.RowHandle, gridView1.Columns["UnitPriceTaxExcluded"], Convert.ToDecimal(Convert.ToDecimal(unitPriceTaxExcluded)));
                    gridView1.SetRowCellValue(e.RowHandle, gridView1.Columns["TotalPriceTaxExcluded"], Convert.ToDecimal(Convert.ToDecimal(TotalPriceTaxExcluded)));

                    gridView1.SetRowCellValue(e.RowHandle, gridView1.Columns["UnitPriceTaxIncluded"], Convert.ToDecimal(Convert.ToDecimal(unitPriceTaxIncluded)));
                    gridView1.SetRowCellValue(e.RowHandle, gridView1.Columns["TotalPriceTaxIncluded"], Convert.ToDecimal(Convert.ToDecimal(TotalPriceTaxIncluded)));

                    gridView1.SetRowCellValue(e.RowHandle, gridView1.Columns["VAT_OutputAmount"], Convert.ToDecimal(Convert.ToDecimal(TotalSalesTaxAmount)));

                    var lineTotalPrice = Convert.ToDecimal(gridView1.GetRowCellValue(e.RowHandle, gridView1.Columns["TotalPrice"]));
                    // var lineTotalPrice = Convert.ToDecimal(gridView1.GetRowCellValue(e.RowHandle, gridView1.Columns["TotalPrice"]));

                    // gridView1.SetRowCellValue(e.RowHandle, gridView1.Columns["Margin"], Convert.ToDecimal(lineTotalPrice) - Convert.ToDecimal(lineTotalPrice));


                }


            }

            if (!IsNullPackedQty && !IsNullPackedUnitPrice)
            {
                var unitPrice = Convert.ToDecimal(gridView1.GetRowCellValue(e.RowHandle, gridView1.Columns["PackedUnitPrice"]));
                var qty = Convert.ToDecimal(gridView1.GetRowCellValue(e.RowHandle, gridView1.Columns["PackedQty"]));

                decimal unitPriceTaxExcluded = 0;
                decimal unitPriceTax = 0;
                decimal unitPriceTaxIncluded = 0;
                decimal VAT_OutputAmount = 0;
                decimal TotalSalesTaxAmount = 0;

                //  if (unitPrice > 0 && qty > 0)
                {
                    if (!unitPriceIsTaxIncluded)
                    {
                        VAT_OutputAmount = Math.Round((decimal)unitPrice * (decimal)Enterprise.Controls.Globals.VAT_OutputRate, 2);
                        unitPriceTaxExcluded = (decimal)unitPrice;
                        unitPriceTaxIncluded = Math.Round((decimal)unitPrice + (decimal)VAT_OutputAmount, 2);
                    }
                    else
                    {
                        unitPriceTaxExcluded = ((decimal)unitPrice / (1 + ((decimal)Enterprise.Controls.Globals.VAT_OutputRate)));

                        unitPriceTax = (decimal)unitPrice - ((decimal)unitPrice / (1 + ((decimal)Enterprise.Controls.Globals.VAT_OutputRate)));

                        VAT_OutputAmount = Math.Round((decimal)unitPrice - unitPriceTaxExcluded, 2);
                    }

                    TotalSalesTaxAmount = Math.Round(VAT_OutputAmount * qty, 2);

                    var TotalPriceTaxExcluded = Math.Round((decimal)qty * (decimal)unitPriceTaxExcluded, 2);
                    var TotalPriceTaxIncluded = Math.Round((decimal)qty * (decimal)unitPriceTaxIncluded, 2);

                    gridView1.SetRowCellValue(e.RowHandle, gridView1.Columns["PackedUnitPriceTax"], Convert.ToDecimal(unitPriceTax));

                    gridView1.SetRowCellValue(e.RowHandle, gridView1.Columns["PackedUnitPriceTaxExcluded"], Convert.ToDecimal(Convert.ToDecimal(TotalPriceTaxExcluded)));

                    gridView1.SetRowCellValue(e.RowHandle, gridView1.Columns["PackedUnitPriceTaxExcluded"], Convert.ToDecimal(Convert.ToDecimal(unitPriceTaxExcluded)));
                    gridView1.SetRowCellValue(e.RowHandle, gridView1.Columns["PackedTotalPriceTaxExcluded"], Convert.ToDecimal(Convert.ToDecimal(TotalPriceTaxExcluded)));

                    gridView1.SetRowCellValue(e.RowHandle, gridView1.Columns["PackedUnitPriceTaxIncluded"], Convert.ToDecimal(Convert.ToDecimal(unitPriceTaxIncluded)));
                    gridView1.SetRowCellValue(e.RowHandle, gridView1.Columns["PackedTotalPriceTaxIncluded"], Convert.ToDecimal(Convert.ToDecimal(TotalPriceTaxIncluded)));


                    gridView1.SetRowCellValue(e.RowHandle, gridView1.Columns["VAT_OutputAmount"], Convert.ToDecimal(Convert.ToDecimal(TotalSalesTaxAmount)));

                    var lineTotalPrice = Convert.ToDecimal(gridView1.GetRowCellValue(e.RowHandle, gridView1.Columns["PackedTotalPrice"]));
                    // var lineTotalPrice = Convert.ToDecimal(gridView1.GetRowCellValue(e.RowHandle, gridView1.Columns["TotalPrice"]));

                    // gridView1.SetRowCellValue(e.RowHandle, gridView1.Columns["Margin"], Convert.ToDecimal(lineTotalPrice) - Convert.ToDecimal(lineTotalPrice));


                }


            }

            // var tPrice = Convert.ToDecimal(gridView1.GetRowCellValue(e.RowHandle, gridView1.Columns["TotalPrice"]));

            var tCost = Convert.ToDecimal(gridView1.GetRowCellValue(e.RowHandle, gridView1.Columns["TotalCost"]));
            if (tCost > 0)
            {
                //decimal tCost = Convert.ToDecimal(Columns["TotalCost"]);
                if (tCost > 0)
                {
                    decimal tPrice = Convert.ToDecimal(gridView1.GetRowCellValue(e.RowHandle, gridView1.Columns["TotalPrice"]));
                    if (tPrice > 0)
                    {
                        var tMargin = tPrice - tCost;
                        gridView1.SetRowCellValue(e.RowHandle, gridView1.Columns["Magin"], tMargin);
                    }
                }
            }

        }


        public static void ComputeCost(ref DataRowView Columns, bool IsBundleMode = false)
        {
            Boolean IsNullQty = Convert.IsDBNull(Columns["Quantity"]);
            Boolean IsNullUnitCost = Convert.IsDBNull(Columns["UnitCost"]);

            Boolean IsNullPackedQty = Convert.IsDBNull(Columns["PackedQty"]);
            Boolean IsNullPackedUnitCost = Convert.IsDBNull(Columns["PackedUnitCost"]);

            bool IsTaxIncluded = false;

            if (!Convert.IsDBNull(Columns["IsTaxIncluded"]))
                IsTaxIncluded = Convert.ToBoolean(Columns["IsTaxIncluded"]);

            bool unitCostIsTaxIncluded = Convert.ToBoolean(Columns["UnitCostIsTaxIncluded"]);

            if (!IsNullQty && !IsNullUnitCost)
            {
                var unitCost = Convert.ToDecimal(Columns["UnitCost"]);
                var qty = Convert.ToDecimal(Columns["Quantity"]);
                if (IsBundleMode)
                {
                    if (!IsNullPackedQty && !IsNullPackedUnitCost)
                    {
                        var punitCost = Convert.ToDecimal(Columns["PackedUnitCost"]);
                        var pqty = Convert.ToDecimal(Columns["PackedQty"]);

                        if (qty > 0)
                            unitCost = (punitCost * pqty) / qty;
                    }
                }


                decimal unitCostTaxExcluded = 0;
                decimal unitCostTax = 0;
                decimal unitCostTaxIncluded = 0;
                decimal VAT_InputAmount = 0;
                decimal TotalSalesTaxAmount = 0;

                //  if (unitCost > 0 && qty > 0)
                {
                    if (IsTaxIncluded)
                    {
                        if (!unitCostIsTaxIncluded)
                        {
                            VAT_InputAmount = (decimal)unitCost * (decimal)Enterprise.Controls.Globals.VAT_InputRate;

                            unitCostTax = (decimal)unitCost * (decimal)Enterprise.Controls.Globals.VAT_InputRate;
                            unitCostTaxExcluded = (decimal)unitCost;
                            unitCostTaxIncluded = (decimal)unitCost + (decimal)VAT_InputAmount;
                        }
                        else
                        {
                            unitCostTaxExcluded = ((decimal)unitCost / (1 + ((decimal)Enterprise.Controls.Globals.VAT_InputRate)));

                            unitCostTax = (decimal)unitCost - ((decimal)unitCost / (1 + ((decimal)Enterprise.Controls.Globals.VAT_InputRate)));

                            VAT_InputAmount = (decimal)unitCost - unitCostTaxExcluded;
                            unitCostTaxIncluded = (decimal)unitCost;

                        }

                        TotalSalesTaxAmount = VAT_InputAmount * qty;

                        var TotalCostTaxExcluded = (decimal)qty * (decimal)unitCostTaxExcluded;
                        var TotalCostTaxIncluded = (decimal)qty * (decimal)unitCostTaxIncluded;

                        Columns["UnitCostTax"] = Convert.ToDecimal(unitCostTax);

                        Columns["TotalCost"] = (decimal)qty * (decimal)unitCost;

                        Columns["UnitCostTaxExcluded"] = Convert.ToDecimal(unitCostTaxExcluded);
                        Columns["TotalCostTaxExcluded"] = Convert.ToDecimal(TotalCostTaxExcluded);

                        Columns["UnitCostTaxIncluded"] = Convert.ToDecimal(unitCostTaxIncluded);
                        Columns["TotalCostTaxIncluded"] = Convert.ToDecimal(TotalCostTaxIncluded);

                        Columns["VAT_InputAmount"] = Convert.ToDecimal(TotalSalesTaxAmount);
                    }
                    else
                    {

                        Columns["UnitCostTaxExcluded"] = Convert.ToDecimal(Columns["UnitCost"]);
                        Columns["UnitCostTaxIncluded"] = Convert.ToDecimal(Columns["UnitCost"]);

                        unitCostTaxExcluded = Convert.ToDecimal(Columns["UnitCostTaxExcluded"]);
                        unitCostTaxIncluded = Convert.ToDecimal(Columns["UnitCostTaxIncluded"]);

                        var TotalCostTaxExcluded = (decimal)qty * (decimal)unitCostTaxExcluded;
                        var TotalCostTaxIncluded = (decimal)qty * (decimal)unitCostTaxIncluded;

                        Columns["UnitCostTax"] = 0;// Convert.ToDecimal(unitCostTax);

                        Columns["TotalCost"] = (decimal)qty * (decimal)unitCost;

                        // Columns["UnitCostTaxExcluded"] = 0;// Convert.ToDecimal(Convert.ToDecimal(TotalCostTaxExcluded));

                        //  Columns["UnitCostTaxIncluded"] = 0;// Convert.ToDecimal(Convert.ToDecimal(unitCostTaxIncluded));
                        Columns["TotalCostTaxExcluded"] = Convert.ToDecimal(TotalCostTaxExcluded);
                        Columns["TotalCostTaxIncluded"] = Convert.ToDecimal(TotalCostTaxIncluded);

                        Columns["VAT_InputAmount"] = 0;// Convert.ToDecimal(Convert.ToDecimal(TotalSalesTaxAmount));

                    }
                    var lineTotalCost = Convert.ToDecimal(Columns["TotalCost"]);
                    // var lineTotalCost = Convert.ToDecimal(Columns["TotalCost"]));

                    //Columns["Margin"], Convert.ToDecimal(lineTotalCost) - Convert.ToDecimal(lineTotalCost));


                }

            }

            if (!IsNullPackedQty && !IsNullPackedUnitCost)
            {
                var unitCost = Convert.ToDecimal(Columns["PackedUnitCost"]);
                var qty = Convert.ToDecimal(Columns["PackedQty"]);

                decimal unitCostTaxExcluded = 0;
                decimal unitCostTax = 0;
                decimal unitCostTaxIncluded = 0;
                decimal VAT_InputAmount = 0;
                decimal TotalSalesTaxAmount = 0;

                //     if (unitCost > 0 && qty > 0)
                {
                    //if (!unitCostIsTaxIncluded)
                    //{
                    //    VAT_InputAmount = Math.Round((decimal)unitCost * (decimal)Enterprise.Controls.Globals.VAT_InputRate, 2);
                    //    unitCostTaxExcluded = (decimal)unitCost;
                    //    unitCostTaxIncluded = Math.Round((decimal)unitCost + (decimal)VAT_InputAmount, 2);
                    //}
                    //else
                    //{
                    //    unitCostTaxExcluded = ((decimal)unitCost / (1 + ((decimal)Enterprise.Controls.Globals.VAT_InputRate)));
                    //    VAT_InputAmount = Math.Round((decimal)unitCost - unitCostTaxExcluded, 2);
                    //    unitCostTaxIncluded = Math.Round((decimal)unitCost - (decimal)VAT_InputAmount, 2);

                    //    unitCostTax = (decimal)unitCost - ((decimal)unitCost / (1 + ((decimal)Enterprise.Controls.Globals.VAT_InputRate)));

                    //}
                    if (IsTaxIncluded)
                    {
                        if (!unitCostIsTaxIncluded)
                        {
                            VAT_InputAmount = (decimal)unitCost * (decimal)Enterprise.Controls.Globals.VAT_InputRate;

                            unitCostTax = (decimal)unitCost * (decimal)Enterprise.Controls.Globals.VAT_InputRate;
                            unitCostTaxExcluded = (decimal)unitCost;
                            unitCostTaxIncluded = (decimal)unitCost + (decimal)VAT_InputAmount;
                        }
                        else
                        {
                            unitCostTaxExcluded = ((decimal)unitCost / (1 + ((decimal)Enterprise.Controls.Globals.VAT_InputRate)));

                            unitCostTax = (decimal)unitCost - ((decimal)unitCost / (1 + ((decimal)Enterprise.Controls.Globals.VAT_InputRate)));

                            VAT_InputAmount = (decimal)unitCost - unitCostTaxExcluded;
                            unitCostTaxIncluded = (decimal)unitCost;

                        }

                        TotalSalesTaxAmount = VAT_InputAmount * qty;

                        var TotalCostTaxExcluded = (decimal)qty * (decimal)unitCostTaxExcluded;
                        var TotalCostTaxIncluded = (decimal)qty * (decimal)unitCostTaxIncluded;

                        Columns["PackedUnitCostTax"] = Convert.ToDecimal(unitCostTax);

                        // Columns["PackedTotalCost"] = Convert.ToDecimal(TotalCostTaxIncluded);
                        Columns["PackedTotalCost"] = (decimal)qty * (decimal)unitCost;

                        // Columns["PackedUnitCostTaxExcluded"] = Convert.ToDecimal(Convert.ToDecimal(TotalCostTaxExcluded));

                        Columns["PackedUnitCostTaxExcluded"] = Convert.ToDecimal(unitCostTaxExcluded);
                        Columns["PackedTotalCostTaxExcluded"] = Convert.ToDecimal(TotalCostTaxExcluded);

                        Columns["PackedUnitCostTaxIncluded"] = Convert.ToDecimal(unitCostTaxIncluded);
                        Columns["PackedTotalCostTaxIncluded"] = Convert.ToDecimal(TotalCostTaxIncluded);


                        Columns["VAT_InputAmount"] = Convert.ToDecimal(TotalSalesTaxAmount);

                        var lineTotalCost = Convert.ToDecimal(Columns["PackedTotalCost"]);
                        // var lineTotalCost = Convert.ToDecimal(Columns["TotalCost"]));

                        //Columns["Margin"], Convert.ToDecimal(lineTotalCost) - Convert.ToDecimal(lineTotalCost));
                    }
                    else
                    {
                        Columns["PackedUnitCostTaxExcluded"] = Convert.ToDecimal(Columns["PackedUnitCost"]);
                        Columns["PackedUnitCostTaxIncluded"] = Convert.ToDecimal(Columns["PackedUnitCost"]);

                        unitCostTaxExcluded = Convert.ToDecimal(Columns["PackedUnitCostTaxExcluded"]);
                        unitCostTaxIncluded = Convert.ToDecimal(Columns["PackedUnitCostTaxIncluded"]);

                        var TotalCostTaxExcluded = (decimal)qty * (decimal)unitCostTaxExcluded;
                        var TotalCostTaxIncluded = (decimal)qty * (decimal)unitCostTaxIncluded;

                        Columns["PackedUnitCostTax"] = 0;// Convert.ToDecimal(unitCostTax);

                        Columns["TotalCost"] = (decimal)qty * (decimal)unitCost;
                        Columns["PackedTotalCost"] = (decimal)qty * (decimal)unitCost;


                        // Columns["UnitCostTaxExcluded"] = 0;// Convert.ToDecimal(Convert.ToDecimal(TotalCostTaxExcluded));

                        //  Columns["UnitCostTaxIncluded"] = 0;// Convert.ToDecimal(Convert.ToDecimal(unitCostTaxIncluded));
                        Columns["PackedTotalCostTaxExcluded"] = Convert.ToDecimal(TotalCostTaxExcluded);
                        Columns["PackedTotalCostTaxIncluded"] = Convert.ToDecimal(TotalCostTaxIncluded);

                        Columns["VAT_InputAmount"] = 0;// Convert.ToDecimal(Convert.ToDecimal(TotalSalesTaxAmount));

                    }

                }

            }
            if (!Convert.IsDBNull(Columns["TotalCost"]))
            {
                decimal tCost = Convert.ToDecimal(Columns["TotalCost"]);
                if (tCost > 0)
                {
                    if (!Convert.IsDBNull(Columns["TotalPrice"]))
                    {
                        decimal tPrice = Convert.ToDecimal(Columns["TotalPrice"]);
                        if (tPrice > 0)
                        {
                            Columns["Margin"] = Convert.ToDecimal(Columns["TotalPrice"]) - tCost;
                        }
                    }
                }
            }
        }

        public static void ComputePrice(ref DataRowView Columns)
        {
            Boolean IsNullQty = Convert.IsDBNull(Columns["Quantity"]);
            Boolean IsNullUnitPrice = Convert.IsDBNull(Columns["UnitPrice"]);

            Boolean IsNullPackedQty = Convert.IsDBNull(Columns["PackedQty"]);
            Boolean IsNullPackedUnitPrice = true;// Convert.IsDBNull(Columns["PackedUnitPrice"]);

            bool IsTaxIncluded = false;

            if (!Convert.IsDBNull(Columns["IsTaxIncluded"]))
                IsTaxIncluded = Convert.ToBoolean(Columns["IsTaxIncluded"]);

            bool unitPriceIsTaxIncluded = Convert.ToBoolean(Columns["UnitPriceIsTaxIncluded"]);


            bool IsZeroRated = false;
            if (!Convert.IsDBNull(Columns["IsZeroRated"]))
                IsZeroRated = Convert.ToBoolean(Columns["IsZeroRated"]);

            if (IsZeroRated)
            {
                IsTaxIncluded = false;
                unitPriceIsTaxIncluded = false;
            }

            if (!IsNullQty && !IsNullUnitPrice)
            {
                var unitPrice = Convert.ToDecimal(Columns["UnitPrice"]);
                var qty = Convert.ToDecimal(Columns["Quantity"]);

                decimal unitPriceTaxExcluded = 0;
                decimal unitPriceTax = 0;
                decimal unitPriceTaxIncluded = 0;
                decimal VAT_OutputAmount = 0;
                decimal TotalSalesTaxAmount = 0;

                // if (unitPrice > 0 && qty > 0)
                {
                    if (!unitPriceIsTaxIncluded && IsTaxIncluded)
                    {
                        VAT_OutputAmount = (decimal)unitPrice * (decimal)Enterprise.Controls.Globals.VAT_OutputRate;
                        unitPriceTaxExcluded = (decimal)unitPrice;
                        unitPriceTaxIncluded = (decimal)unitPrice + (decimal)VAT_OutputAmount;
                    }
                    else if (unitPriceIsTaxIncluded && IsTaxIncluded)
                    {
                        unitPriceTaxExcluded = ((decimal)unitPrice / (1 + ((decimal)Enterprise.Controls.Globals.VAT_OutputRate)));

                        unitPriceTax = (decimal)unitPrice - ((decimal)unitPrice / (1 + ((decimal)Enterprise.Controls.Globals.VAT_OutputRate)));

                        VAT_OutputAmount = (decimal)unitPrice - unitPriceTaxExcluded;
                        unitPriceTaxIncluded = (decimal)unitPrice;

                    }

                    if (!IsTaxIncluded)
                    {
                        unitPriceTax = 0;
                        unitPriceTaxExcluded = (decimal)unitPrice;
                        unitPriceTaxIncluded = (decimal)unitPrice; // + (decimal)VAT_OutputAmount;
                        VAT_OutputAmount = 0;
                    }

                    TotalSalesTaxAmount = Math.Round(VAT_OutputAmount * qty, 2);

                    var TotalPriceTaxExcluded = Math.Round((decimal)qty * (decimal)unitPriceTaxExcluded, 2);
                    var TotalPriceTaxIncluded = Math.Round((decimal)qty * (decimal)unitPriceTaxIncluded, 2);

                    Columns["UnitPriceTax"] = Convert.ToDecimal(unitPriceTax);

                    Columns["TotalPrice"] = Convert.ToDecimal(TotalPriceTaxIncluded);

                    Columns["UnitPriceTaxExcluded"] = Convert.ToDecimal(unitPriceTaxExcluded);
                    Columns["TotalPriceTaxExcluded"] = Convert.ToDecimal(TotalPriceTaxExcluded);

                    Columns["UnitPriceTaxIncluded"] = Convert.ToDecimal(unitPriceTaxIncluded);
                    Columns["TotalPriceTaxIncluded"] = Convert.ToDecimal(TotalPriceTaxIncluded);

                    Columns["VAT_OutputAmount"] = Convert.ToDecimal(TotalSalesTaxAmount);

                    var lineTotalPrice = Convert.ToDecimal(Columns["TotalPrice"]);
                    // var lineTotalPrice = Convert.ToDecimal(gridView1.GetRowCellValue(e.RowHandle, gridView1.Columns["TotalPrice"]));

                    // gridView1.SetRowCellValue(e.RowHandle, gridView1.Columns["Margin"], Convert.ToDecimal(lineTotalPrice) - Convert.ToDecimal(lineTotalPrice));


                }


            }

            if (!IsNullPackedQty && !IsNullPackedUnitPrice)
            {
                var unitPrice = Convert.ToDecimal(Columns["PackedUnitPrice"]);
                var qty = Convert.ToDecimal(Columns["PackedQty"]);

                decimal unitPriceTaxExcluded = 0;
                decimal unitPriceTax = 0;
                decimal unitPriceTaxIncluded = 0;
                decimal VAT_OutputAmount = 0;
                decimal TotalSalesTaxAmount = 0;

                //if (unitPrice > 0 && qty > 0)
                {
                    unitPriceTaxExcluded = (decimal)unitPrice;
                    unitPriceTaxIncluded = (decimal)unitPrice; // + (decimal)VAT_OutputAmount;

                    //  if (IsTaxIncluded)
                    //  {
                    if (!unitPriceIsTaxIncluded && IsTaxIncluded)
                    {
                        VAT_OutputAmount = (decimal)unitPrice * (decimal)Enterprise.Controls.Globals.VAT_OutputRate;
                        unitPriceTaxExcluded = (decimal)unitPrice;
                        unitPriceTaxIncluded = (decimal)unitPrice + (decimal)VAT_OutputAmount;
                    }
                    else if (unitPriceIsTaxIncluded && IsTaxIncluded)
                    {

                        unitPriceTaxExcluded = ((decimal)unitPrice / (1 + ((decimal)Enterprise.Controls.Globals.VAT_OutputRate)));

                        unitPriceTax = (decimal)unitPrice - ((decimal)unitPrice / (1 + ((decimal)Enterprise.Controls.Globals.VAT_OutputRate)));

                        VAT_OutputAmount = (decimal)unitPrice - unitPriceTaxExcluded;
                    }

                    if (!IsTaxIncluded)
                    {
                        unitPriceTax = 0;
                        unitPriceTaxExcluded = (decimal)unitPrice;
                        unitPriceTaxIncluded = (decimal)unitPrice; // + (decimal)VAT_OutputAmount;
                        VAT_OutputAmount = 0;
                    }

                    TotalSalesTaxAmount = Math.Round(VAT_OutputAmount * qty, 2);
                    // }
                    var TotalPriceTaxExcluded = Math.Round((decimal)qty * (decimal)unitPriceTaxExcluded, 2);
                    var TotalPriceTaxIncluded = Math.Round((decimal)qty * (decimal)unitPriceTaxIncluded, 2);

                    Columns["PackedUnitPriceTax"] = Convert.ToDecimal(unitPriceTax);

                    Columns["PackedUnitPriceTaxExcluded"] = Convert.ToDecimal(TotalPriceTaxExcluded);

                    Columns["PackedUnitPriceTaxExcluded"] = Convert.ToDecimal(unitPriceTaxExcluded);
                    Columns["PackedTotalPriceTaxExcluded"] = Convert.ToDecimal(TotalPriceTaxExcluded);

                    Columns["PackedUnitPriceTaxIncluded"] = Convert.ToDecimal(unitPriceTaxIncluded);
                    Columns["PackedTotalPriceTaxIncluded"] = Convert.ToDecimal(TotalPriceTaxIncluded);


                    Columns["VAT_OutputAmount"] = Convert.ToDecimal(TotalSalesTaxAmount);

                    var lineTotalPrice = Convert.ToDecimal(Columns["PackedTotalPrice"]);
                    // var lineTotalPrice = Convert.ToDecimal(Columns["TotalPrice"]));

                    // gridView1.SetRowCellValue(e.RowHandle, gridView1.Columns["Margin"], Convert.ToDecimal(lineTotalPrice) - Convert.ToDecimal(lineTotalPrice));


                }


            }

            if (!Convert.IsDBNull(Columns["TotalCost"]))
            {
                decimal tCost = Convert.ToDecimal(Columns["TotalCost"]);
                if (tCost > 0)
                {
                    if (!Convert.IsDBNull(Columns["TotalPrice"]))
                    {
                        decimal tPrice = Convert.ToDecimal(Columns["TotalPrice"]);
                        if (tPrice > 0)
                        {
                            Columns["Margin"] = Convert.ToDecimal(Columns["TotalPrice"]) - tCost;
                        }
                    }
                }
            }

        }

        public static void ComputePrice(ref DataRow Columns)
        {
            Boolean IsNullQty = Convert.IsDBNull(Columns["Quantity"]);
            Boolean IsNullUnitPrice = Convert.IsDBNull(Columns["UnitPrice"]);

            Boolean IsNullPackedQty = Convert.IsDBNull(Columns["PackedQty"]);
            Boolean IsNullPackedUnitPrice = true;// Convert.IsDBNull(Columns["PackedUnitPrice"]);

            bool IsTaxIncluded = false;

            if (!Convert.IsDBNull(Columns["IsTaxIncluded"]))
                IsTaxIncluded = Convert.ToBoolean(Columns["IsTaxIncluded"]);

            bool unitPriceIsTaxIncluded = Convert.ToBoolean(Columns["UnitPriceIsTaxIncluded"]);


            bool IsZeroRated = false;
            if (!Convert.IsDBNull(Columns["IsZeroRated"]))
                IsZeroRated = Convert.ToBoolean(Columns["IsZeroRated"]);

            if (IsZeroRated)
            {
                IsTaxIncluded = false;
                unitPriceIsTaxIncluded = false;
            }

            if (!IsNullQty && !IsNullUnitPrice)
            {
                var unitPrice = Convert.ToDecimal(Columns["UnitPrice"]);
                var qty = Convert.ToDecimal(Columns["Quantity"]);

                decimal unitPriceTaxExcluded = 0;
                decimal unitPriceTax = 0;
                decimal unitPriceTaxIncluded = 0;
                decimal VAT_OutputAmount = 0;
                decimal TotalSalesTaxAmount = 0;

                // if (unitPrice > 0 && qty > 0)
                {
                    if (!unitPriceIsTaxIncluded && IsTaxIncluded)
                    {
                        VAT_OutputAmount = (decimal)unitPrice * (decimal)Enterprise.Controls.Globals.VAT_OutputRate;
                        unitPriceTaxExcluded = (decimal)unitPrice;
                        unitPriceTaxIncluded = (decimal)unitPrice + (decimal)VAT_OutputAmount;
                    }
                    else if (unitPriceIsTaxIncluded && IsTaxIncluded)
                    {
                        unitPriceTaxExcluded = ((decimal)unitPrice / (1 + ((decimal)Enterprise.Controls.Globals.VAT_OutputRate)));

                        unitPriceTax = (decimal)unitPrice - ((decimal)unitPrice / (1 + ((decimal)Enterprise.Controls.Globals.VAT_OutputRate)));

                        VAT_OutputAmount = (decimal)unitPrice - unitPriceTaxExcluded;
                        unitPriceTaxIncluded = (decimal)unitPrice;

                    }

                    if (!IsTaxIncluded)
                    {
                        unitPriceTax = 0;
                        unitPriceTaxExcluded = (decimal)unitPrice;
                        unitPriceTaxIncluded = (decimal)unitPrice; // + (decimal)VAT_OutputAmount;
                        VAT_OutputAmount = 0;
                    }

                    TotalSalesTaxAmount = Math.Round(VAT_OutputAmount * qty, 2);

                    var TotalPriceTaxExcluded = Math.Round((decimal)qty * (decimal)unitPriceTaxExcluded, 2);
                    var TotalPriceTaxIncluded = Math.Round((decimal)qty * (decimal)unitPriceTaxIncluded, 2);

                    Columns["UnitPriceTax"] = Convert.ToDecimal(unitPriceTax);

                    Columns["TotalPrice"] = Convert.ToDecimal(TotalPriceTaxIncluded);

                    Columns["UnitPriceTaxExcluded"] = Convert.ToDecimal(unitPriceTaxExcluded);
                    Columns["TotalPriceTaxExcluded"] = Convert.ToDecimal(TotalPriceTaxExcluded);

                    Columns["UnitPriceTaxIncluded"] = Convert.ToDecimal(unitPriceTaxIncluded);
                    Columns["TotalPriceTaxIncluded"] = Convert.ToDecimal(TotalPriceTaxIncluded);

                    Columns["VAT_OutputAmount"] = Convert.ToDecimal(TotalSalesTaxAmount);

                    var lineTotalPrice = Convert.ToDecimal(Columns["TotalPrice"]);
                    // var lineTotalPrice = Convert.ToDecimal(gridView1.GetRowCellValue(e.RowHandle, gridView1.Columns["TotalPrice"]));

                    // gridView1.SetRowCellValue(e.RowHandle, gridView1.Columns["Margin"], Convert.ToDecimal(lineTotalPrice) - Convert.ToDecimal(lineTotalPrice));


                }


            }

            if (!IsNullPackedQty && !IsNullPackedUnitPrice)
            {
                var unitPrice = Convert.ToDecimal(Columns["PackedUnitPrice"]);
                var qty = Convert.ToDecimal(Columns["PackedQty"]);

                decimal unitPriceTaxExcluded = 0;
                decimal unitPriceTax = 0;
                decimal unitPriceTaxIncluded = 0;
                decimal VAT_OutputAmount = 0;
                decimal TotalSalesTaxAmount = 0;

                //if (unitPrice > 0 && qty > 0)
                {
                    unitPriceTaxExcluded = (decimal)unitPrice;
                    unitPriceTaxIncluded = (decimal)unitPrice; // + (decimal)VAT_OutputAmount;

                    //  if (IsTaxIncluded)
                    //  {
                    if (!unitPriceIsTaxIncluded && IsTaxIncluded)
                    {
                        VAT_OutputAmount = (decimal)unitPrice * (decimal)Enterprise.Controls.Globals.VAT_OutputRate;
                        unitPriceTaxExcluded = (decimal)unitPrice;
                        unitPriceTaxIncluded = (decimal)unitPrice + (decimal)VAT_OutputAmount;
                    }
                    else if (unitPriceIsTaxIncluded && IsTaxIncluded)
                    {

                        unitPriceTaxExcluded = ((decimal)unitPrice / (1 + ((decimal)Enterprise.Controls.Globals.VAT_OutputRate)));

                        unitPriceTax = (decimal)unitPrice - ((decimal)unitPrice / (1 + ((decimal)Enterprise.Controls.Globals.VAT_OutputRate)));

                        VAT_OutputAmount = (decimal)unitPrice - unitPriceTaxExcluded;
                    }

                    if (!IsTaxIncluded)
                    {
                        unitPriceTax = 0;
                        unitPriceTaxExcluded = (decimal)unitPrice;
                        unitPriceTaxIncluded = (decimal)unitPrice; // + (decimal)VAT_OutputAmount;
                        VAT_OutputAmount = 0;
                    }

                    TotalSalesTaxAmount = Math.Round(VAT_OutputAmount * qty, 2);
                    // }
                    var TotalPriceTaxExcluded = Math.Round((decimal)qty * (decimal)unitPriceTaxExcluded, 2);
                    var TotalPriceTaxIncluded = Math.Round((decimal)qty * (decimal)unitPriceTaxIncluded, 2);

                    Columns["PackedUnitPriceTax"] = Convert.ToDecimal(unitPriceTax);

                    Columns["PackedUnitPriceTaxExcluded"] = Convert.ToDecimal(TotalPriceTaxExcluded);

                    Columns["PackedUnitPriceTaxExcluded"] = Convert.ToDecimal(unitPriceTaxExcluded);
                    Columns["PackedTotalPriceTaxExcluded"] = Convert.ToDecimal(TotalPriceTaxExcluded);

                    Columns["PackedUnitPriceTaxIncluded"] = Convert.ToDecimal(unitPriceTaxIncluded);
                    Columns["PackedTotalPriceTaxIncluded"] = Convert.ToDecimal(TotalPriceTaxIncluded);


                    Columns["VAT_OutputAmount"] = Convert.ToDecimal(TotalSalesTaxAmount);

                    var lineTotalPrice = Convert.ToDecimal(Columns["PackedTotalPrice"]);
                    // var lineTotalPrice = Convert.ToDecimal(Columns["TotalPrice"]));

                    // gridView1.SetRowCellValue(e.RowHandle, gridView1.Columns["Margin"], Convert.ToDecimal(lineTotalPrice) - Convert.ToDecimal(lineTotalPrice));


                }


            }

            if (!Convert.IsDBNull(Columns["TotalCost"]))
            {
                decimal tCost = Convert.ToDecimal(Columns["TotalCost"]);
                if (tCost > 0)
                {
                    if (!Convert.IsDBNull(Columns["TotalPrice"]))
                    {
                        decimal tPrice = Convert.ToDecimal(Columns["TotalPrice"]);
                        if (tPrice > 0)
                        {
                            Columns["Margin"] = Convert.ToDecimal(Columns["TotalPrice"]) - tCost;
                        }
                    }
                }
            }

        }

        public static void ComputeCost(ref DataRow Columns, bool IsBundleMode = false)
        {
            Boolean IsNullQty = Convert.IsDBNull(Columns["Quantity"]);
            Boolean IsNullUnitCost = Convert.IsDBNull(Columns["UnitCost"]);

            Boolean IsNullPackedQty = Convert.IsDBNull(Columns["PackedQty"]);
            Boolean IsNullPackedUnitCost = Convert.IsDBNull(Columns["PackedUnitCost"]);

            bool IsTaxIncluded = false;

            if (!Convert.IsDBNull(Columns["IsTaxIncluded"]))
                IsTaxIncluded = Convert.ToBoolean(Columns["IsTaxIncluded"]);

            bool unitCostIsTaxIncluded = Convert.ToBoolean(Columns["UnitCostIsTaxIncluded"]);

            if (!IsNullQty && !IsNullUnitCost)
            {
                var unitCost = Convert.ToDecimal(Columns["UnitCost"]);
                var qty = Convert.ToDecimal(Columns["Quantity"]);
                if (IsBundleMode)
                {
                    if (!IsNullPackedQty && !IsNullPackedUnitCost)
                    {
                        var punitCost = Convert.ToDecimal(Columns["PackedUnitCost"]);
                        var pqty = Convert.ToDecimal(Columns["PackedQty"]);

                        if (qty > 0)
                            unitCost = (punitCost * pqty) / qty;
                    }
                }
                decimal unitCostTaxExcluded = 0;
                decimal unitCostTax = 0;
                decimal unitCostTaxIncluded = 0;
                decimal VAT_InputAmount = 0;
                decimal TotalSalesTaxAmount = 0;

                //if (unitCost > 0 && qty > 0)
                {
                    if (IsTaxIncluded)
                    {
                        if (!unitCostIsTaxIncluded)
                        {
                            VAT_InputAmount = (decimal)unitCost * (decimal)Enterprise.Controls.Globals.VAT_InputRate;
                            unitCostTax = (decimal)unitCost * (decimal)Enterprise.Controls.Globals.VAT_InputRate;

                            unitCostTaxExcluded = (decimal)unitCost;
                            unitCostTaxIncluded = (decimal)unitCost + (decimal)VAT_InputAmount;
                        }
                        else
                        {
                            unitCostTaxExcluded = ((decimal)unitCost / (1 + ((decimal)Enterprise.Controls.Globals.VAT_InputRate)));

                            unitCostTax = (decimal)unitCost - ((decimal)unitCost / (1 + ((decimal)Enterprise.Controls.Globals.VAT_InputRate)));

                            VAT_InputAmount = (decimal)unitCost - unitCostTaxExcluded;
                            unitCostTaxIncluded = (decimal)unitCost;

                        }

                        TotalSalesTaxAmount = Math.Round(VAT_InputAmount * qty, 2);

                        var TotalCostTaxExcluded = Math.Round((decimal)qty * (decimal)unitCostTaxExcluded, 2);
                        var TotalCostTaxIncluded = Math.Round((decimal)qty * (decimal)unitCostTaxIncluded, 2);

                        Columns["UnitCostTax"] = Convert.ToDecimal(unitCostTax);

                        Columns["TotalCost"] = Convert.ToDecimal(Convert.ToDecimal(TotalCostTaxExcluded));

                        Columns["UnitCostTaxExcluded"] = Convert.ToDecimal(Convert.ToDecimal(unitCostTaxExcluded));
                        Columns["TotalCostTaxExcluded"] = Convert.ToDecimal(Convert.ToDecimal(TotalCostTaxExcluded));

                        Columns["UnitCostTaxIncluded"] = Convert.ToDecimal(Convert.ToDecimal(unitCostTaxIncluded));
                        Columns["TotalCostTaxIncluded"] = Convert.ToDecimal(Convert.ToDecimal(TotalCostTaxIncluded));

                        Columns["VAT_InputAmount"] = Convert.ToDecimal(Convert.ToDecimal(TotalSalesTaxAmount));

                    }
                    else
                    {
                        Columns["UnitCostTaxExcluded"] = Convert.ToDecimal(Columns["UnitCost"]);
                        Columns["UnitCostTaxIncluded"] = Convert.ToDecimal(Columns["UnitCost"]);

                        unitCostTaxExcluded = Convert.ToDecimal(Columns["UnitCostTaxExcluded"]);
                        unitCostTaxIncluded = Convert.ToDecimal(Columns["UnitCostTaxIncluded"]);

                        var TotalCostTaxExcluded = Math.Round((decimal)qty * (decimal)unitCostTaxExcluded, 2);
                        var TotalCostTaxIncluded = Math.Round((decimal)qty * (decimal)unitCostTaxIncluded, 2);

                        Columns["UnitCostTax"] = 0;// Convert.ToDecimal(unitCostTax);

                        // Columns["TotalCost"] = 0;// Convert.ToDecimal(Convert.ToDecimal(TotalCostTaxExcluded));

                        //Columns["UnitCostTaxExcluded"] = 0;// Convert.ToDecimal(Convert.ToDecimal(TotalCostTaxExcluded));

                        // Columns["UnitCostTaxIncluded"] = 0;// Convert.ToDecimal(Convert.ToDecimal(unitCostTaxIncluded));
                        //Columns["TotalCostTaxIncluded"] = Convert.ToDecimal(TotalCostTaxIncluded);
                        Columns["TotalCostTaxExcluded"] = Convert.ToDecimal(TotalCostTaxExcluded);
                        Columns["TotalCostTaxIncluded"] = Convert.ToDecimal(TotalCostTaxIncluded);

                        Columns["VAT_InputAmount"] = 0;// Convert.ToDecimal(Convert.ToDecimal(TotalSalesTaxAmount));



                    }
                    var lineTotalCost = Convert.ToDecimal(Columns["TotalCost"]);



                    // var lineTotalCost = Convert.ToDecimal(Columns["TotalCost"]));

                    //Columns["Margin"], Convert.ToDecimal(lineTotalCost) - Convert.ToDecimal(lineTotalCost));


                }


            }

            if (!IsNullPackedQty && !IsNullPackedUnitCost)
            {
                var unitCost = Convert.ToDecimal(Columns["PackedUnitCost"]);
                var qty = Convert.ToDecimal(Columns["PackedQty"]);

                decimal unitCostTaxExcluded = 0;
                decimal unitCostTax = 0;
                decimal unitCostTaxIncluded = 0;
                decimal VAT_InputAmount = 0;
                decimal TotalSalesTaxAmount = 0;

                // if (unitCost > 0 && qty > 0)
                {
                    if (IsTaxIncluded)
                    {
                        if (!unitCostIsTaxIncluded)
                        {
                            VAT_InputAmount = (decimal)unitCost * (decimal)Enterprise.Controls.Globals.VAT_InputRate;
                            unitCostTaxExcluded = (decimal)unitCost;
                            unitCostTaxIncluded = (decimal)unitCost + (decimal)VAT_InputAmount;
                        }
                        else
                        {

                            unitCostTaxExcluded = ((decimal)unitCost / (1 + ((decimal)Enterprise.Controls.Globals.VAT_InputRate)));

                            unitCostTax = (decimal)unitCost - ((decimal)unitCost / (1 + ((decimal)Enterprise.Controls.Globals.VAT_InputRate)));

                            VAT_InputAmount = (decimal)unitCost - unitCostTaxExcluded;
                        }

                        TotalSalesTaxAmount = Math.Round(VAT_InputAmount * qty, 2);

                        var TotalCostTaxExcluded = Math.Round((decimal)qty * (decimal)unitCostTaxExcluded, 2);
                        var TotalCostTaxIncluded = Math.Round((decimal)qty * (decimal)unitCostTaxIncluded, 2);

                        Columns["PackedUnitCostTax"] = Convert.ToDecimal(unitCostTax);

                        Columns["PackedUnitCostTaxExcluded"] = Convert.ToDecimal(TotalCostTaxExcluded);

                        Columns["PackedUnitCostTaxExcluded"] = Convert.ToDecimal(unitCostTaxExcluded);
                        Columns["PackedTotalCostTaxExcluded"] = Convert.ToDecimal(TotalCostTaxExcluded);

                        Columns["PackedUnitCostTaxIncluded"] = Convert.ToDecimal(unitCostTaxIncluded);
                        Columns["PackedTotalCostTaxIncluded"] = Convert.ToDecimal(TotalCostTaxIncluded);


                        Columns["VAT_InputAmount"] = Convert.ToDecimal(TotalSalesTaxAmount);

                    }
                    var lineTotalCost = Convert.ToDecimal(Columns["PackedTotalCost"]);
                    // var lineTotalCost = Convert.ToDecimal(Columns["TotalCost"]));

                    //Columns["Margin"], Convert.ToDecimal(lineTotalCost) - Convert.ToDecimal(lineTotalCost));


                }


            }

            if (!Convert.IsDBNull(Columns["TotalCost"]))
            {
                decimal tCost = Convert.ToDecimal(Columns["TotalCost"]);
                if (tCost > 0)
                {
                    if (!Convert.IsDBNull(Columns["TotalPrice"]))
                    {
                        decimal tPrice = Convert.ToDecimal(Columns["TotalPrice"]);
                        if (tPrice > 0)
                        {
                            Columns["Margin"] = Convert.ToDecimal(Columns["TotalPrice"]) - tCost;
                        }
                    }
                }
            }

        }

        public static void ComputePrice(DataRow Columns)
        {
            if (Columns != null)
            {
                Boolean IsNullQty = Convert.IsDBNull(Columns["Quantity"]);
                Boolean IsNullUnitPrice = Convert.IsDBNull(Columns["UnitPrice"]);

                Boolean IsNullPackedQty = Convert.IsDBNull(Columns["PackedQty"]);
                Boolean IsNullPackedUnitPrice = Convert.IsDBNull(Columns["PackedUnitPrice"]);

                bool IsTaxIncluded = false;
                bool IsZeroRated = false;

                if (!Convert.IsDBNull(Columns["IsTaxIncluded"]))
                    IsTaxIncluded = Convert.ToBoolean(Columns["IsTaxIncluded"]);


                bool unitPriceIsTaxIncluded = Convert.ToBoolean(Columns["UnitPriceIsTaxIncluded"]);

                if (!Convert.IsDBNull(Columns["IsZeroRated"]))
                    IsZeroRated = Convert.ToBoolean(Columns["IsZeroRated"]);

                if (IsZeroRated)
                {
                    IsTaxIncluded = false;
                    unitPriceIsTaxIncluded = false;
                }

                if (!IsNullQty && !IsNullUnitPrice)
                {
                    var unitPrice = Convert.ToDecimal(Columns["UnitPrice"]);
                    var qty = Convert.ToDecimal(Columns["Quantity"]);

                    decimal unitPriceTaxExcluded = 0;
                    decimal unitPriceTax = 0;
                    decimal unitPriceTaxIncluded = 0;
                    decimal VAT_OutputAmount = 0;
                    decimal TotalSalesTaxAmount = 0;

                    // if (unitPrice > 0 && qty > 0)
                    {
                        unitPriceTaxExcluded = (decimal)unitPrice;
                        unitPriceTaxIncluded = (decimal)unitPrice; // + (decimal)VAT_OutputAmount;

                        if (IsTaxIncluded)
                        {
                            if (!unitPriceIsTaxIncluded)
                            {
                                VAT_OutputAmount = (decimal)unitPrice * (decimal)Enterprise.Controls.Globals.VAT_OutputRate;
                                unitPriceTaxExcluded = (decimal)unitPrice;
                                unitPriceTaxIncluded = (decimal)unitPrice + (decimal)VAT_OutputAmount;
                            }
                            else
                            {
                                unitPriceTaxExcluded = ((decimal)unitPrice / (1 + ((decimal)Enterprise.Controls.Globals.VAT_OutputRate)));

                                unitPriceTax = (decimal)unitPrice - ((decimal)unitPrice / (1 + ((decimal)Enterprise.Controls.Globals.VAT_OutputRate)));

                                VAT_OutputAmount = (decimal)unitPrice - unitPriceTaxExcluded;
                                unitPriceTaxIncluded = (decimal)unitPrice;

                            }

                            TotalSalesTaxAmount = Math.Round(VAT_OutputAmount * qty, 2);
                        }

                        var TotalPriceTaxExcluded = Math.Round((decimal)qty * (decimal)unitPriceTaxExcluded, 2);
                        var TotalPriceTaxIncluded = Math.Round((decimal)qty * (decimal)unitPriceTaxIncluded, 2);

                        Columns["UnitPriceTax"] = Convert.ToDecimal(unitPriceTax);
                        if (!IsTaxIncluded)
                            Columns["TotalPrice"] = Convert.ToDecimal(TotalPriceTaxExcluded);
                        else
                            Columns["TotalPrice"] = Convert.ToDecimal(TotalPriceTaxIncluded);


                        Columns["UnitPriceTaxExcluded"] = Convert.ToDecimal(unitPriceTaxExcluded);
                        Columns["TotalPriceTaxExcluded"] = Convert.ToDecimal(TotalPriceTaxExcluded);

                        Columns["UnitPriceTaxIncluded"] = Convert.ToDecimal(unitPriceTaxIncluded);
                        Columns["TotalPriceTaxIncluded"] = Convert.ToDecimal(TotalPriceTaxIncluded);

                        Columns["VAT_OutputAmount"] = Convert.ToDecimal(TotalSalesTaxAmount);

                        var lineTotalPrice = Convert.ToDecimal(Columns["TotalPrice"]);
                        // var lineTotalPrice = Convert.ToDecimal(gridView1.GetRowCellValue(e.RowHandle, gridView1.Columns["TotalPrice"]));

                        // gridView1.SetRowCellValue(e.RowHandle, gridView1.Columns["Margin"], Convert.ToDecimal(lineTotalPrice) - Convert.ToDecimal(lineTotalPrice));


                    }


                }

                if (!IsNullPackedQty && !IsNullPackedUnitPrice)
                {
                    var unitPrice = Convert.ToDecimal(Columns["PackedUnitPrice"]);
                    var qty = Convert.ToDecimal(Columns["PackedQty"]);

                    decimal unitPriceTaxExcluded = 0;
                    decimal unitPriceTax = 0;
                    decimal unitPriceTaxIncluded = 0;
                    decimal VAT_OutputAmount = 0;
                    decimal TotalSalesTaxAmount = 0;

                    // if (unitPrice > 0 && qty > 0)
                    {
                        if (!unitPriceIsTaxIncluded)
                        {
                            VAT_OutputAmount = (decimal)unitPrice * (decimal)Enterprise.Controls.Globals.VAT_OutputRate;
                            unitPriceTaxExcluded = (decimal)unitPrice;
                            unitPriceTaxIncluded = (decimal)unitPrice + (decimal)VAT_OutputAmount;
                        }
                        else
                        {

                            unitPriceTaxExcluded = ((decimal)unitPrice / (1 + ((decimal)Enterprise.Controls.Globals.VAT_OutputRate)));

                            unitPriceTax = (decimal)unitPrice - ((decimal)unitPrice / (1 + ((decimal)Enterprise.Controls.Globals.VAT_OutputRate)));

                            VAT_OutputAmount = (decimal)unitPrice - unitPriceTaxExcluded;
                        }

                        TotalSalesTaxAmount = Math.Round(VAT_OutputAmount * qty, 2);

                        var TotalPriceTaxExcluded = Math.Round((decimal)qty * (decimal)unitPriceTaxExcluded, 2);
                        var TotalPriceTaxIncluded = Math.Round((decimal)qty * (decimal)unitPriceTaxIncluded, 2);

                        Columns["PackedUnitPriceTax"] = Convert.ToDecimal(unitPriceTax);

                        Columns["PackedUnitPriceTaxExcluded"] = Convert.ToDecimal(TotalPriceTaxExcluded);

                        Columns["PackedUnitPriceTaxExcluded"] = Convert.ToDecimal(unitPriceTaxExcluded);
                        Columns["PackedTotalPriceTaxExcluded"] = Convert.ToDecimal(TotalPriceTaxExcluded);

                        Columns["PackedUnitPriceTaxIncluded"] = Convert.ToDecimal(unitPriceTaxIncluded);
                        Columns["PackedTotalPriceTaxIncluded"] = Convert.ToDecimal(TotalPriceTaxIncluded);

                        Columns["VAT_OutputAmount"] = Convert.ToDecimal(TotalSalesTaxAmount);

                        var lineTotalPrice = Convert.ToDecimal(Columns["PackedTotalPrice"]);
                        // var lineTotalPrice = Convert.ToDecimal(Columns["TotalPrice"]));

                        // gridView1.SetRowCellValue(e.RowHandle, gridView1.Columns["Margin"], Convert.ToDecimal(lineTotalPrice) - Convert.ToDecimal(lineTotalPrice));


                    }


                }

                if (!Convert.IsDBNull(Columns["TotalCost"]))
                {
                    decimal tCost = Convert.ToDecimal(Columns["TotalCost"]);
                    if (tCost > 0)
                    {
                        if (!Convert.IsDBNull(Columns["TotalPrice"]))
                        {
                            decimal tPrice = Convert.ToDecimal(Columns["TotalPrice"]);
                            if (tPrice > 0)
                            {
                                Columns["Margin"] = Convert.ToDecimal(Columns["TotalPrice"]) - tCost;
                            }
                        }
                    }
                }
            }
        }

        public static void ApplyCost(int stockReceiptDetailId)
        {
            StockReceiptDetail rcptDtl = StockReceiptDetail.GetByStockReceiptDetailId(stockReceiptDetailId);
            if (rcptDtl != null)
            {

                if (rcptDtl.StockMovementId != null)
                {

                }


            }


        }


        public enum ItemStatus
        {
            ForSale = 1,
            Sold = 2,
            InTransit = 3,
            NotForSale = 4,
            OnWarranty = 5,
            WarrantyExpired = 6,
            ExpiredItem = 7,
            Reserved = 8,
            ReturnedByBuyer = 9,
            ReturnedToSupplier = 10,
            Transferred = 11,
            Donated = 12,
            IssuedToPersonnel = 13,
            Liquidated = 14,
            Removed = 15,
            Delivered = 16,
            MergedInto = 17,
            ExtractedFrom = 18,
            Returned = 19
        }

        public enum StockIssuanceType
        {
            CashSale = 100,
            CreditSale = 101,
            WarehouseTransfer = 102,
            PurchaseReturn = 103,
            Donate = 104,
            Accountability = 105,
            BadOrder = 106,
            Adjustment = 107,
            SalesReturn = 108,
            StockReturn = 109,
            InterBranchSales = 110,
            ServiceUnit = 111
        }


        public static int BackTrackDaysAllowedForNonRecordedSerializedItemWithdrawal
        {
            get;
            set;
        }

        #region "Item Tracking"

        public static string GetInsideComponents(int stockId, string serialNumber, Session session = null)
        {
            if (session == null)
                session = new Session();


            string itemSpecs = "";


            var item = ItemTracking.GetByStockIdAndSerialNumber(stockId: stockId, serialNumber: serialNumber, session: session);
            if (item != null)
            {
                if (item.StockConversionInDetailId != null)
                {
                    var inDetailStock = StockConversionInDetail.GetByStockConversionInDetailId(Convert.ToInt32(item.StockConversionInDetailId), session: session);
                    if (inDetailStock != null)
                    {
                        itemSpecs = StockConversionOutDetail.GetItemsAsString(Convert.ToInt32(inDetailStock.StockConversionId), session: session);
                        return itemSpecs;
                    }

                }
                if (item.PurchaseOrderDetailId != null)
                {
                    var purchaseOrderDetailForStock = PurchaseOrderDetailForStock.GetByPurchaseOrderStockId(Convert.ToInt32(item.PurchaseOrderDetailId), session: session);
                }
                if (item.StockReceiptDetailId != null)
                {
                    var stockReceiptDetail = StockReceiptDetail.GetByStockReceiptDetailId(Convert.ToInt32(item.StockReceiptDetailId), session: session);
                    if (stockReceiptDetail != null)
                    {
                        itemSpecs = StockReceiptDetail.GetItemAsString(stockReceiptDetail.StockReceiptDetailId, session: session, serialNumber: serialNumber);



                    }
                }

            }
            else
            {

            }

            return itemSpecs;
        }

        public static VoucherHeader GetAccountsByStockAndSerialNumber(int stockId, string serialNumber, out int voucherId, out decimal unitCost, out decimal unitPrice, out decimal unitCostTax, out bool isSold, out int referenceDocumentId, out int sourceDocumentId, Session session = null, int? customerId = null, int? providerId = null)
        {
            if (session == null)
                session = new Session();
            VoucherHeader voucherHeader = null;

            string itemSpecs = "";
            voucherId = 0;
            unitCost = 0;
            unitPrice = 0;
            unitCostTax = 0;
            isSold = false;
            sourceDocumentId = 0;
            referenceDocumentId = 0;

            var item = ItemTracking.GetByStockIdAndSerialNumber(stockId: stockId, serialNumber: serialNumber, session: session);
            if (item != null)
            {
                ItemTrackingLedger itemTrackingLedger = null;

                int itemTrackingLedgerId = item.LastItemTrackingLedgerId;

                if (itemTrackingLedgerId > 0)
                    itemTrackingLedger = ItemTrackingLedger.GetByItemTrackingLedgerId(itemTrackingLedgerId, session: session);

                if (itemTrackingLedger != null)
                {
                    int documentId = itemTrackingLedger.DocumentId; //source document Id
                    DocumentInfoView docInfo = DocumentInfoView.GetByDocumentId(id: documentId, session: session);

                    referenceDocumentId = documentId;

                    if (docInfo.DocCode == Enterprise.Controls.DocumentTypeCodes.StockReceivingDocumentCode)
                    {
                        StockReceipt stockReceipt = StockReceipt.GetByDocumentId(documentId: docInfo.DocumentId, session: session);

                        if (stockReceipt != null)
                        {

                            if (stockReceipt.DeliveryId != null)
                            {
                                sourceDocumentId = (int)stockReceipt.DeliveryId;
                            }

                            XPCollection stockReceiptItems = StockReceiptDetail.GetByStockReceiptId(StockReceiptId: stockReceipt.StockReceiptId, session: session);

                            foreach (StockReceiptDetail rrItem in stockReceiptItems)
                            {
                                if (rrItem.SerialNumbers != null)
                                {
                                    if (rrItem.SerialNumbers.Trim().Contains(serialNumber))
                                    {
                                        if (rrItem.AP_VoucherId != null)
                                        {
                                            voucherId = (int)rrItem.AP_VoucherId;
                                            voucherHeader = VoucherHeader.GetByVoucherId(VoucherHeaderId: Convert.ToInt32(rrItem.AP_VoucherId), session: session);
                                        }

                                        unitCost = Convert.ToDecimal(rrItem.UnitCostTaxExcluded);
                                        unitPrice = rrItem.UnitCost;
                                        unitCostTax = Convert.ToDecimal(rrItem.UnitCostTax);
                                        isSold = false;
                                    }
                                }
                            }
                        }


                    }

                    if (docInfo.DocCode == Enterprise.Controls.DocumentTypeCodes.DeliveryReceiptDocumentCode)
                    {
                        Delivery deliveryReceipt = Delivery.GetByDocumentId(documentId: docInfo.DocumentId, session: session);

                        if (deliveryReceipt != null)
                        {
                            if (deliveryReceipt.AR_VoucherId != null)
                            {
                                voucherId = (int)deliveryReceipt.AR_VoucherId;
                                voucherHeader = VoucherHeader.GetByVoucherId(VoucherHeaderId: Convert.ToInt32(deliveryReceipt.AR_VoucherId), session: session);
                            }

                            XPCollection stockReceiptItems = DeliveryDetail.GetByDeliveryId(deliveryId: deliveryReceipt.DeliveryId, session: session);

                            foreach (DeliveryDetail drItem in stockReceiptItems)
                            {
                                if (drItem.SerialNumbers != null)
                                    if (drItem.SerialNumbers.Trim().Contains(serialNumber))
                                    {
                                        unitCost = Convert.ToDecimal(drItem.UnitCostTaxExcluded);
                                        unitPrice = Convert.ToDecimal(drItem.UnitPriceTaxIncluded);
                                        unitCostTax = Convert.ToDecimal(drItem.TotalCostTaxIncluded) - Convert.ToDecimal(drItem.UnitCostTaxExcluded);
                                        isSold = false;
                                    }
                            }
                        }
                    }

                    if (docInfo.DocCode == Enterprise.Controls.DocumentTypeCodes.CashSalesInvoiceDocumentCode || docInfo.DocCode == Enterprise.Controls.DocumentTypeCodes.ChargeSalesInvoiceDocumentCode)
                    {
                        SalesHeader salesHeader = SalesHeader.GetByDocumentId(documentId: docInfo.DocumentId, session: session);

                        if (salesHeader != null)
                        {
                            if (salesHeader.VoucherId > 0)
                            {
                                voucherId = salesHeader.VoucherId;
                                voucherHeader = VoucherHeader.GetByVoucherId(VoucherHeaderId: Convert.ToInt32(salesHeader.VoucherId), session: session);
                            }

                            XPCollection salesItems = SalesDetail.GetBySalesHeaderId(salesHeaderId: salesHeader.SalesHeaderId, session: session);

                            foreach (SalesDetail salesItem in salesItems)
                            {
                                if (salesItem.SerialNumbers != null)
                                    if (salesItem.SerialNumbers.Trim().Contains(serialNumber))
                                    {
                                        unitCost = salesItem.UnitCost;
                                        unitPrice = salesItem.UnitPriceTaxExcluded;
                                        unitCostTax = salesItem.UnitSalesTax;
                                        isSold = true;
                                    }
                            }
                        }
                    }

                    /*
                    if (docInfo.DocCode == Enterprise.Controls.DocumentTypeCodes.SalesReturnDocumentCode)
                    {
                        StockReceipt stockReceipt = StockReceipt.GetByDocumentId(documentId: docInfo.DocumentId, session: session);

                        if (stockReceipt != null)
                        {

                            if (stockReceipt.DeliveryId != null)
                            {
                                var sourceDR = Delivery.GetByDeliveryId(Convert.ToInt32(stockReceipt.DeliveryId));
                                if (sourceDR != null)
                                {
                                    sourceDocInfo = DocumentInfoView.GetByDocumentId(sourceDR.DocumentId);
                                }
                            }

                            XPCollection stockReceiptItems = StockReceiptDetail.GetByStockReceiptId(StockReceiptId: stockReceipt.StockReceiptId, session: session);

                            foreach (StockReceiptDetail rrItem in stockReceiptItems)
                            {
                                if (rrItem.SerialNumbers != null)
                                {
                                    if (rrItem.SerialNumbers.Trim().Contains(serialNumber))
                                    {
                                        if (rrItem.AP_VoucherId != null)
                                        {
                                            voucherId = rrItem.AP_VoucherId;
                                            voucherHeader = VoucherHeader.GetByVoucherId(VoucherHeaderId: Convert.ToInt32(rrItem.AP_VoucherId), session: session);
                                        }

                                        unitCost = Convert.ToDecimal(rrItem.UnitCostTaxExcluded);
                                        unitPrice = rrItem.UnitCost;
                                        unitCostTax = Convert.ToDecimal(rrItem.UnitCostTax);
                                        isSold = false;
                                    }
                                }
                            }
                        }
                    }
                    */
                }

                /*
                if (item.StockConversionInDetailId != null)
                {
                    var inDetailStock = StockConversionInDetail.GetByStockConversionInDetailId(Convert.ToInt32(item.StockConversionInDetailId), session: session);
                    if (inDetailStock != null)
                    {
                       // itemSpecs = StockConversionOutDetail.GetItemsAsString(Convert.ToInt32(inDetailStock.StockConversionId), session: session);
                       // return itemSpecs;
                    }

                }
                if (item.PurchaseOrderDetailId != null)
                {
                    var purchaseOrderDetailForStock = PurchaseOrderDetailForStock.GetByPurchaseOrderStockId(Convert.ToInt32(item.PurchaseOrderDetailId), session: session);
                }
                if (item.StockReceiptDetailId != null)
                {
                    var stockReceiptDetail = StockReceiptDetail.GetByStockReceiptDetailId(Convert.ToInt32(item.StockReceiptDetailId), session: session);
                    if (stockReceiptDetail != null)
                    {
                        itemSpecs = StockReceiptDetail.GetItemAsString(stockReceiptDetail.StockReceiptDetailId, session: session, serialNumber: serialNumber);
                    }
                }

                if (item.DeliveryDetailId != null)
                {
                    DeliveryDetail deliveryItem = DeliveryDetail.GetByDeliveryDetailId(Convert.ToInt32(item.DeliveryDetailId), session: session);
                    if (deliveryItem != null)
                    {
                        unitCost = deliveryItem.UnitCost;
                        unitPrice = deliveryItem.UnitPrice;

                        Delivery delivery = Delivery.GetByDeliveryId(Convert.ToInt32(deliveryItem.DeliveryId), session: session);
                        if (delivery != null)
                        {
                            if (delivery.AR_VoucherId != null)
                            {
                                voucherId = delivery.AR_VoucherId;
                            }

                        }
                    }

                }

                if (item.SalesDetailId != null)
                {
                    SalesDetail salesDetail = SalesDetail.GetBySalesDetailId(Convert.ToInt32(item.SalesDetailId), session: session);
                    if (salesDetail != null)
                    {
                        unitCost = salesDetail.UnitCost;
                        unitPrice = salesDetail.UnitPrice;
                        isSold = true;
                    }

                }
                */
            }


            return voucherHeader;
        }



        /*
        public static void SaveToItemTracking(Stock stock, StockInventory stockInventory, string serialNumbers, StockReceipt stockReceipt, StockReceiptDetail stockReceiptDetail, Session session, bool IsEdit)
        {
            if (session == null)
                session = new Session();

            Warehouse wareHouse = Warehouse.GetByWarehouseId((int)stockInventory.WarehouseId, session);
            DocumentInfoView docInfo = DocumentInfoView.GetByDocumentId(stockReceipt.DocumentId, session);


            var items = ItemTracking.GetByStockReceiptDetailId(stockReceiptDetail.StockReceiptDetailId, session);
            bool hasItemsToRemove = false;
            string itemsToRemove = "";
            if (items.Count > 0)
                foreach (ItemTracking itm in items)
                {
                    var isExist = serialNumbers.Contains(itm.SerialNumber);

                    if (!isExist)
                    {
                        // itm.Delete();
                        itemsToRemove += (itemsToRemove != string.Empty ? "," : "") + itm.SerialNumber;
                        hasItemsToRemove = true;
                    }
                }


            if (hasItemsToRemove)
            {
                var deletedSerialNumber = itemsToRemove.Split(',');
                if (deletedSerialNumber.Length > 0)
                {
                    for (int i = 0; i < deletedSerialNumber.Length; i++)
                    {
                        Enterprise.Types.GeneratedTypes.XPO.ItemTracking itm = Types.GeneratedTypes.XPO.ItemTracking.GetByStockIdAndSerialNumber(stock.StockId, deletedSerialNumber[i].ToString().Trim(), session);
                        //itm.Delete();                   
                        if (itm != null)
                        {
                            Branch sourceBranch = null;
                            if (itm.HostBranchId != null)
                                sourceBranch = Branch.GetByBranchId((int)itm.HostBranchId, session) as Branch;

                            Provider provider = null;
                            if (itm.ProviderId != null)
                                provider = Provider.GetByProviderId((int)itm.ProviderId, session);

                            //Warehouse wareHouse = Warehouse.GetByWarehouseId((int)stockInventory.WarehouseId, session);
                            //DocumentInfoView doc = DocumentInfoView.GetByDocumentId(stockReceipt.DocumentId, session);

                            Enterprise.Types.GeneratedTypes.XPO.ItemTrackingLedger itmLedger = null;


                            if (itm.LastItemTrackingLedgerId > 0)
                                itmLedger = Types.GeneratedTypes.XPO.ItemTrackingLedger.GetByItemTrackingLedgerId(itm.LastItemTrackingLedgerId, session: session);

                            if (itmLedger == null)
                                itmLedger = new Types.GeneratedTypes.XPO.ItemTrackingLedger(session);

                            //itmLedger.ItemTrackingId.ItemTrackingId = itm.ItemTrackingId;
                            itmLedger.ItemTrackingId = itm;
                            itmLedger.TransactionDate = stockReceipt.TransactionDate;
                            itmLedger.DocumentId = stockReceipt.DocumentId;
                            itmLedger.TransactionLogId = (int)stockReceipt.TransactionId; // Enterprise.Types.Generated.XPO.Enterprise.TransactionLog.GetByTransactionLogId((int)stockReceipt.TransactionId);

                            if (provider != null && !stockReceipt.IsCancelled)
                                itmLedger.ItemTransactionDescription = $"Removed during edit of {docInfo.DocNo} at {wareHouse.Location.Trim()}, {stockReceipt.TransactionDate.ToLongDateString()} {stockReceipt.TransactionDate.ToShortTimeString()} from {provider.ProviderName.Trim()}";
                            if (provider != null && stockReceipt.IsCancelled)
                                itmLedger.ItemTransactionDescription = $"Pulled out during cancellation of {docInfo.DocNo} at {wareHouse.Location.Trim()}, {stockReceipt.TransactionDate.ToLongDateString()} {stockReceipt.TransactionDate.ToShortTimeString()} from {provider.ProviderName.Trim()}";


                            if (sourceBranch != null && !stockReceipt.IsCancelled)
                                itmLedger.ItemTransactionDescription = $"Removed during edit of {docInfo.DocNo} at {wareHouse.Location.Trim()}, {stockReceipt.TransactionDate.ToLongDateString()} {stockReceipt.TransactionDate.ToShortTimeString()} from {sourceBranch.BranchCode.Trim()}";
                            if (sourceBranch != null && stockReceipt.IsCancelled)
                                itmLedger.ItemTransactionDescription = $"Pulled out during cancellation of {docInfo.DocNo} at {wareHouse.Location.Trim()}, {stockReceipt.TransactionDate.ToLongDateString()} {stockReceipt.TransactionDate.ToShortTimeString()} from {sourceBranch.BranchCode.Trim()} ";

                            itmLedger.HostBranchId = stockReceipt.HostBranchId;
                            itmLedger.StockInventoryId = stockInventory.StockInventoryId;
                            itmLedger.ItemLocation = wareHouse.Location;
                            itmLedger.Save();
                            //Save TrackingLedgerId to item track
                            itm.LastItemTrackingLedgerId = itmLedger.ItemTrackingLedgerId;
                            itm.ItemStatusId = ItemTrackingStatus.GetByStatusId(Convert.ToInt32(Enterprise.Controls.Globals.ItemStatus.Removed), session);

                            itm.Save();


                        }
                    }

                    // session.PurgeDeletedObjects();
                }
            }


            if (serialNumbers != null)
            {
                string[] serialNumber;
                if (serialNumbers != string.Empty)
                {
                    serialNumber = serialNumbers.Split(',');
                    if (serialNumber.Length > 0)
                    {
                        for (int i = 0; i < serialNumber.Length; i++)
                        {
                            bool IsNew;

                            Enterprise.Types.GeneratedTypes.XPO.ItemTracking itm = Types.GeneratedTypes.XPO.ItemTracking.GetByStockIdAndSerialNumber(stock.StockId, serialNumber[i].ToString().Trim(), session);

                            if (itm == null)
                            {
                                itm = new Types.GeneratedTypes.XPO.ItemTracking(session);

                                IsNew = true;
                                itm.StockId = (int)stock.StockId;
                                itm.SerialNumber = serialNumber[i].ToString().Trim();
                                itm.ItemDescription = stock.Description;
                                itm.ProviderId = stockReceipt.ProviderId;
                                itm.HostBranchId = stockReceipt.HostBranchId;

                                if (stockReceiptDetail.PurchaseOrderStockId != null)
                                {
                                    itm.PurchaseOrderDetailId = stockReceiptDetail.PurchaseOrderStockId;
                                }

                                itm.StockReceiptDetailId = stockReceiptDetail.StockReceiptDetailId;

                                if (stockInventory != null)
                                {
                                    itm.StockInventoryId = stockInventory;
                                    itm.WarehouseId = stockInventory.WarehouseId;
                                }
                            }
                            else
                            {
                                IsNew = false;

                            }
                            //if Same item
                            if (itm.StockReceiptDetailId == stockReceiptDetail.StockReceiptDetailId)
                            {
                                if (stockInventory != null)
                                {
                                    itm.StockInventoryId = stockInventory;
                                    itm.WarehouseId = stockInventory.WarehouseId;
                                }

                                itm.UnitCost = stockReceiptDetail.UnitCost;

                                itm.StockMovementLedgerId = stockInventory.LastStockMovementId;
                                itm.LoggedPersonnelId = Enterprise.Controls.Globals.LoggedPersonnel.PersonnelId;
                                itm.ItemStatusId = ItemTrackingStatus.GetByStatusId(Convert.ToInt32(Enterprise.Controls.Globals.ItemStatus.ForSale), session);

                                itm.Save();
                                itm.Reload();

                                Branch sourceBranch = null;
                                if (itm.HostBranchId != null)
                                    sourceBranch = Branch.GetByBranchId((int)itm.HostBranchId, session) as Branch;

                                Provider provider = null;
                                if (itm.ProviderId != null)
                                    provider = Provider.GetByProviderId((int)itm.ProviderId, session);

                                //Warehouse wareHouse = Warehouse.GetByWarehouseId((int)stockInventory.WarehouseId, session);
                                //DocumentInfoView doc = DocumentInfoView.GetByDocumentId(stockReceipt.DocumentId, session);

                                Enterprise.Types.GeneratedTypes.XPO.ItemTrackingLedger itmLedger = null;


                                if (itm.LastItemTrackingLedgerId > 0)
                                    itmLedger = Types.GeneratedTypes.XPO.ItemTrackingLedger.GetByItemTrackingLedgerId(itm.LastItemTrackingLedgerId, session: session);

                                if (itmLedger == null)
                                    itmLedger = new Types.GeneratedTypes.XPO.ItemTrackingLedger(session);

                                //itmLedger.ItemTrackingId.ItemTrackingId = itm.ItemTrackingId;
                                itmLedger.ItemTrackingId = itm;
                                itmLedger.TransactionDate = stockReceipt.TransactionDate;
                                itmLedger.DocumentId = stockReceipt.DocumentId;
                                itmLedger.TransactionLogId = (int)stockReceipt.TransactionId; // Enterprise.Types.Generated.XPO.Enterprise.TransactionLog.GetByTransactionLogId((int)stockReceipt.TransactionId);

                                if (provider != null)
                                    itmLedger.ItemTransactionDescription = "Received at " + wareHouse.Location.Trim() + ", " + stockReceipt.TransactionDate.ToLongDateString() + " " + stockReceipt.TransactionDate.ToShortTimeString() + " from " + provider.ProviderName.Trim() + " " + docInfo.DocNo;
                                if (sourceBranch != null)
                                    itmLedger.ItemTransactionDescription = "Received at " + wareHouse.Location.Trim() + ", " + stockReceipt.TransactionDate.ToLongDateString() + " " + stockReceipt.TransactionDate.ToShortTimeString() + " from " + sourceBranch.BranchCode.Trim() + " " + docInfo.DocNo;

                                itmLedger.HostBranchId = stockReceipt.HostBranchId;
                                itmLedger.StockInventoryId = stockInventory.StockInventoryId;
                                itmLedger.ItemLocation = wareHouse.Location;
                                itmLedger.Save();
                                itmLedger.Reload();
                                //Save TrackingLedgerId to item track
                                itm.LastItemTrackingLedgerId = itmLedger.ItemTrackingLedgerId;
                                itm.Save();
                                itm.Reload();

                            }
                            else //Log to itemledger as received from branch
                            {
                                Branch sourceBranch = null;
                                if (itm.HostBranchId != null)
                                    sourceBranch = Branch.GetByBranchId((int)itm.HostBranchId, session) as Branch;

                                Provider provider = null;
                                if (itm.ProviderId != null)
                                    provider = Provider.GetByProviderId((int)itm.ProviderId, session);

                                //Warehouse wareHouse = Warehouse.GetByWarehouseId((int)stockInventory.WarehouseId, session);
                                //DocumentInfoView doc = DocumentInfoView.GetByDocumentId(stockReceipt.DocumentId, session);

                                Enterprise.Types.GeneratedTypes.XPO.ItemTrackingLedger itmLedger = null;

                                //if (itm.LastItemTrackingLedgerId > 0)
                                //    itmLedger = Types.GeneratedTypes.XPO.ItemTrackingLedger.GetByItemTrackingLedgerId(itm.LastItemTrackingLedgerId, session: session);

                                //if (itmLedger == null)
                                itmLedger = new Types.GeneratedTypes.XPO.ItemTrackingLedger(session);

                                //itmLedger.ItemTrackingId.ItemTrackingId = itm.ItemTrackingId;
                                itmLedger.ItemTrackingId = itm;
                                itmLedger.TransactionDate = stockReceipt.TransactionDate;
                                itmLedger.DocumentId = stockReceipt.DocumentId;
                                itmLedger.TransactionLogId = (int)stockReceipt.TransactionId; // Enterprise.Types.Generated.XPO.Enterprise.TransactionLog.GetByTransactionLogId((int)stockReceipt.TransactionId);

                                if (provider != null)
                                    itmLedger.ItemTransactionDescription = "Received at " + wareHouse.Location.Trim() + ", " + stockReceipt.TransactionDate.ToLongDateString() + " " + stockReceipt.TransactionDate.ToShortTimeString() + " from " + provider.ProviderName.Trim() + " " + docInfo.DocNo;
                                if (sourceBranch != null)
                                    itmLedger.ItemTransactionDescription = "Received at " + wareHouse.Location.Trim() + ", " + stockReceipt.TransactionDate.ToLongDateString() + " " + stockReceipt.TransactionDate.ToShortTimeString() + " from " + sourceBranch.BranchCode.Trim() + " " + docInfo.DocNo;

                                itmLedger.HostBranchId = stockReceipt.HostBranchId;
                                itmLedger.StockInventoryId = stockInventory.StockInventoryId;
                                itmLedger.ItemLocation = wareHouse.Location;
                                itmLedger.Save();
                                itmLedger.Reload();
                                //Save TrackingLedgerId to item track
                                itm.LastItemTrackingLedgerId = itmLedger.ItemTrackingLedgerId;
                                itm.ItemStatusId = ItemTrackingStatus.GetByStatusId(Convert.ToInt32(Enterprise.Controls.Globals.ItemStatus.ForSale), session);

                                itm.Save();
                                itm.Reload();
                            }
                        }
                    }
                }
            }


        }

        */

        public static void SaveToItemTracking<TStock, TStockInventory, TStockHeader, TStockDetail>(TStock stock, TStockInventory stockInventory, string serialNumbers, TStockHeader stockHeader, TStockDetail stockDetail, Session session, bool IsEdit)
        where TStock : Stock
        where TStockInventory : StockInventory
        where TStockHeader : XPCustomObject, new()
        where TStockDetail : XPCustomObject, new()
        {
            if (session == null)
                session = new Session();

            int documentId = 0;
            int entityId = 0;
            int entityDetailId = 0;
            int transactionId = 0;
            bool isCancelled = false;
            int? hostBranchId = 0;
            int? providerId = null;
            int? customerId = null;
            int? branchId = null;
            int? clientId = null;
            int? personnelId = null;
            int? memberId = null;
            int? subsidiaryAccountId = null;
            int? contactId = null;
            decimal? unitCost = null;
            bool isSameItem = false;
            int? purchaseOrderStockId = null;
            int? salesDetailId = null;
            DateTime transactionDate = DateTime.MinValue;
            string sourceName = string.Empty;


            if (stockHeader is StockReceipt)
            {
                StockReceipt header = stockHeader as StockReceipt;
                documentId = header.DocumentId;
                entityId = header.StockReceiptId;
                transactionId = Convert.ToInt32(header.TransactionId);
                isCancelled = header.IsCancelled;
                hostBranchId = header.HostBranchId;
                providerId = header.ProviderId;
                customerId = header.CustomerId;
                branchId = header.BranchId;
                personnelId = header.PersonnelId;
                memberId = header.MemberId;
                subsidiaryAccountId = header.SubsidiaryAccountId;
                contactId = header.ContactId;
                transactionDate = header.TransactionDate;

                StockReceiptDetail entityDetail = stockDetail as StockReceiptDetail;
                entityDetailId = entityDetail.StockReceiptDetailId;
                unitCost = entityDetail.UnitCost;
                purchaseOrderStockId = entityDetail.PurchaseOrderStockId;

            }

            if (stockHeader is SalesReturn)
            {
                SalesReturn header = stockHeader as SalesReturn;
                documentId = header.DocumentId;
                entityId = header.SalesReturnId;
                transactionId = Convert.ToInt32(header.TransactionId);
                isCancelled = header.IsCancelled;
                hostBranchId = header.HostBranchId;
                providerId = header.ProviderId;
                customerId = header.CustomerId;
                branchId = header.BranchId;
                personnelId = header.PersonnelId;
                memberId = header.MemberId;
                subsidiaryAccountId = header.SubsidiaryAccountId;
                contactId = header.ContactId;
                transactionDate = header.TransactionDate;

                SalesReturnDetail entityDetail = stockDetail as SalesReturnDetail;
                entityDetailId = entityDetail.SalesReturnDetailId;
                unitCost = entityDetail.UnitCost;
                purchaseOrderStockId = entityDetail.PurchaseOrderStockId;
                salesDetailId = entityDetail.SalesDetailId;


            }

            if (stockHeader is StockConversion)
            {
                StockConversion header = stockHeader as StockConversion;
                documentId = header.DocumentId;
                entityId = header.StockConversionId;
                transactionId = Convert.ToInt32(header.TransactionId);
                isCancelled = header.IsCancelled;
                hostBranchId = header.HostBranchId;
                providerId = header.ProviderId;
                customerId = header.CustomerId;
                branchId = header.BranchId;
                personnelId = header.PersonnelId;
                memberId = header.MemberId;
                subsidiaryAccountId = header.SubsidiaryAccountId;
                contactId = header.ContactId;
                transactionDate = header.TransactionDate;

                StockConversionInDetail entityDetail = (stockDetail as StockConversionInDetail);
                entityDetailId = entityDetail.StockConversionInDetailId;
                unitCost = entityDetail.UnitCost;
                purchaseOrderStockId = entityDetail.PurchaseOrderStockId;


            }

            if (stockHeader is StockBeginningBalanceHeader)
            {
                StockBeginningBalanceHeader header = stockHeader as StockBeginningBalanceHeader;
                documentId = header.DocumentId;
                entityId = header.StockBeginningBalanceHeaderId;
                transactionId = Convert.ToInt32(header.TransactionId);
                isCancelled = header.IsCancelled;
                hostBranchId = header.HostBranchId;
                providerId = header.ProviderId;
                customerId = header.CustomerId;
                branchId = header.BranchId;
                personnelId = header.PersonnelId;
                memberId = header.MemberId;
                subsidiaryAccountId = header.SubsidiaryAccountId;
                contactId = header.ContactId;
                transactionDate = header.TransactionDate;

                StockBeginningBalanceDetail entityDetail = (stockDetail as StockBeginningBalanceDetail);
                entityDetailId = entityDetail.StockBeginningBalanceDetailId;
                unitCost = entityDetail.UnitCost;
                purchaseOrderStockId = entityDetail.PurchaseOrderStockId;


            }


            if (stockHeader is StockAdjustment)
            {
                StockAdjustment header = stockHeader as StockAdjustment;
                documentId = header.DocumentId;
                entityId = header.StockAdjustmentId;
                transactionId = Convert.ToInt32(header.TransactionId);
                isCancelled = header.IsCancelled;
                hostBranchId = header.HostBranchId;
                providerId = header.ProviderId;
                customerId = header.CustomerId;
                branchId = header.BranchId;
                personnelId = header.PersonnelId;
                memberId = header.MemberId;
                subsidiaryAccountId = header.SubsidiaryAccountId;
                contactId = header.ContactId;
                transactionDate = header.TransactionDate;

                StockAdjustmentDetail entityDetail = stockDetail as StockAdjustmentDetail;
                entityDetailId = entityDetail.StockAdjustmentDetailId;
                unitCost = entityDetail.UnitCost;
                //purchaseOrderStockId = entityDetail.PurchaseOrderStockId;

            }


            if (providerId != null)
            {
                var entity = Provider.GetByProviderId((int)providerId, session);
                if (entity != null)
                    sourceName = entity.ProviderName;
            }

            if (customerId != null)
            {
                var entity = Customer.GetByCustomerId((int)customerId, session);
                if (entity != null)
                    sourceName = entity.CustomerName;
            }

            if (branchId != null)
            {
                var entity = Branch.GetByBranchId((int)branchId, session);
                if (entity != null)
                    sourceName = entity.BranchCode;
            }

            if (contactId != null)
            {
                var entity = Contact.GetByContactId((int)contactId, session);
                if (entity != null)
                    sourceName = entity.ContactName;
            }

            if (personnelId != null)
            {
                var entity = Personnel.GetByPersonnelId((int)personnelId, session);
                if (entity != null)
                    sourceName = entity.PersonName;
            }

            if (clientId != null)
            {
                var entity = Client.GetByClientId((int)clientId, session);
                if (entity != null)
                    sourceName = entity.ClientName;
            }

            if (memberId != null)
            {
                var entity = Member.GetByMemberId((int)memberId, session);
                if (entity != null)
                    sourceName = entity.MemberName;
            }

            if (subsidiaryAccountId != null)
            {
                var entity = SubsidiaryAccount.GetBySubsidiaryAccountId((int)subsidiaryAccountId, session);
                if (entity != null)
                    sourceName = entity.AccountName;
            }

            Warehouse wareHouse = Warehouse.GetByWarehouseId((int)stockInventory.WarehouseId, session);
            DocumentInfoView docInfo = DocumentInfoView.GetByDocumentId(documentId, session);

            XPCollection items = null;

            if (stockDetail is StockReceiptDetail)
                items = ItemTracking.GetByStockReceiptDetailId(entityDetailId, session);

            if (stockDetail is StockConversionInDetail)
                items = ItemTracking.GetByStockConversionInDetailId(entityDetailId, session);

            if (stockDetail is StockBeginningBalanceDetail)
                items = ItemTracking.GetByStockBeginningBalanceDetailId(entityDetailId, session);

            if (stockDetail is SalesReturnDetail)
                items = ItemTracking.GetBySalesReturnDetailId(entityDetailId, session);

            bool hasItemsToRemove = false;
            string itemsToRemove = "";

            if (items.Count > 0)
            {
                foreach (ItemTracking itm in items)
                {
                    var isExist = serialNumbers.Contains(itm.SerialNumber);

                    if (!isExist)
                    {
                        itemsToRemove += (itemsToRemove != string.Empty ? "," : "") + itm.SerialNumber;
                        hasItemsToRemove = true;
                    }
                }
            }


            if (hasItemsToRemove)
            {
                var deletedSerialNumber = itemsToRemove.Split(',');
                if (deletedSerialNumber.Length > 0)
                {
                    for (int i = 0; i < deletedSerialNumber.Length; i++)
                    {
                        Enterprise.Types.GeneratedTypes.XPO.ItemTracking itm = Types.GeneratedTypes.XPO.ItemTracking.GetByStockIdAndSerialNumber(stock.StockId, deletedSerialNumber[i].ToString().Trim(), session);

                        //itm.Delete();                   
                        if (itm != null)
                        {

                            Enterprise.Types.GeneratedTypes.XPO.ItemTrackingLedger itmLedger = null;


                            if (itm.LastItemTrackingLedgerId > 0)
                                itmLedger = Types.GeneratedTypes.XPO.ItemTrackingLedger.GetByItemTrackingLedgerId(itm.LastItemTrackingLedgerId, session: session);

                            if (itmLedger == null)
                                itmLedger = new Types.GeneratedTypes.XPO.ItemTrackingLedger(session);

                            //itmLedger.ItemTrackingId.ItemTrackingId = itm.ItemTrackingId;

                            itmLedger.ItemTrackingId = itm;
                            itmLedger.TransactionDate = transactionDate;
                            itmLedger.DocumentId = documentId;
                            itmLedger.TransactionLogId = transactionId; // Enterprise.Types.Generated.XPO.Enterprise.TransactionLog.GetByTransactionLogId((int)stockReceipt.TransactionId);

                            if (sourceName != null && !isCancelled)
                                itmLedger.ItemTransactionDescription = $"Removed during edit of {docInfo.DocNo} at {wareHouse.Location.Trim()}, {transactionDate.ToLongDateString()} {transactionDate.ToShortTimeString()} from {sourceName.Trim()}";
                            if (sourceName != null && isCancelled)
                                itmLedger.ItemTransactionDescription = $"Pulled out during cancellation of {docInfo.DocNo} at {wareHouse.Location.Trim()}, {transactionDate.ToLongDateString()} {transactionDate.ToShortTimeString()} from {sourceName.Trim()}";

                            itmLedger.HostBranchId = hostBranchId;
                            itmLedger.StockInventoryId = stockInventory.StockInventoryId;
                            itmLedger.ItemLocation = wareHouse.Location;
                            itmLedger.Save();

                            //Save TrackingLedgerId to item track
                            itm.LastItemTrackingLedgerId = itmLedger.ItemTrackingLedgerId;
                            itm.ItemStatusId = ItemTrackingStatus.GetByStatusId(Convert.ToInt32(Enterprise.Controls.Globals.ItemStatus.Removed), session);

                            itm.Save();
                            itm.Reload();

                        }
                    }

                    // session.PurgeDeletedObjects();
                }
            }


            if (serialNumbers != null)
            {
                string[] serialNumber;
                if (serialNumbers != string.Empty)
                {
                    serialNumber = serialNumbers.Split(',');
                    if (serialNumber.Length > 0)
                    {
                        for (int i = 0; i < serialNumber.Length; i++)
                        {
                            bool IsNew;

                            Enterprise.Types.GeneratedTypes.XPO.ItemTracking itm = Types.GeneratedTypes.XPO.ItemTracking.GetByStockIdAndSerialNumber(stock.StockId, serialNumber[i].ToString().Trim(), session);

                            if (itm == null)
                            {
                                itm = new Types.GeneratedTypes.XPO.ItemTracking(session);

                                IsNew = true;
                                itm.StockId = (int)stock.StockId;
                                itm.SerialNumber = serialNumber[i].ToString().Trim();
                                itm.ItemDescription = stock.Description;
                                itm.ProviderId = providerId;
                                itm.BranchId = branchId;
                                itm.CustomerId = customerId;
                                itm.PersonnelId = personnelId;
                                itm.ClientId = clientId;
                                itm.MemberId = memberId;
                                itm.ContactId = contactId;
                                itm.SubsidiaryAccountId = subsidiaryAccountId;
                                itm.HostBranchId = hostBranchId;

                                if (stockDetail is StockReceiptDetail)
                                {

                                    if (purchaseOrderStockId != null)
                                    {
                                        itm.PurchaseOrderDetailId = purchaseOrderStockId;
                                    }

                                    itm.StockReceiptDetailId = entityDetailId;

                                    itm.ItemStatusId = ItemTrackingStatus.GetByStatusId(Convert.ToInt32(Enterprise.Controls.Globals.ItemStatus.ForSale), session);


                                }

                                if (stockDetail is SalesReturnDetail)
                                {

                                    //if (salesDetailId != null)
                                    //{
                                    //    itm.SalesDetailId = salesDetailId;

                                    //}

                                    itm.SalesReturnDetailId = entityDetailId;

                                    itm.ItemStatusId = ItemTrackingStatus.GetByStatusId(Convert.ToInt32(Enterprise.Controls.Globals.ItemStatus.ReturnedByBuyer), session);

                                }

                                if (stockDetail is StockConversionInDetail)
                                {

                                    if (purchaseOrderStockId != null)
                                    {
                                        itm.PurchaseOrderDetailId = purchaseOrderStockId;
                                    }

                                    itm.StockConversionInDetailId = entityDetailId;
                                }

                                if (stockDetail is StockBeginningBalanceDetail)
                                {
                                    if (purchaseOrderStockId != null)
                                    {
                                        itm.PurchaseOrderDetailId = purchaseOrderStockId;
                                    }

                                    itm.StockConversionInDetailId = entityDetailId;
                                }

                                if (stockInventory != null)
                                {
                                    itm.StockInventoryId = stockInventory;
                                    itm.WarehouseId = stockInventory.WarehouseId;
                                }
                            }
                            else
                            {
                                IsNew = false;

                            }

                            if (stockDetail is StockReceiptDetail)
                                isSameItem = itm.StockReceiptDetailId == entityDetailId;

                            if (stockDetail is StockConversionInDetail)
                                isSameItem = itm.StockConversionInDetailId == entityDetailId; ;

                            if (stockDetail is StockBeginningBalanceDetail)
                                isSameItem = itm.StockBeginningBalanceDetailId == entityDetailId;

                            //if Same item
                            if (isSameItem)
                            {
                                if (stockInventory != null)
                                {
                                    itm.StockInventoryId = stockInventory;
                                    itm.WarehouseId = stockInventory.WarehouseId;
                                }

                                itm.UnitCost = unitCost;

                                itm.StockMovementLedgerId = stockInventory.LastStockMovementId;
                                itm.LoggedPersonnelId = Enterprise.Controls.Globals.LoggedPersonnel.PersonnelId;
                                // itm.ItemStatusId = ItemTrackingStatus.GetByStatusId(Convert.ToInt32(Enterprise.Controls.Globals.ItemStatus.ForSale), session);

                                itm.Save();
                                itm.Reload();
                            }

                            //Branch sourceBranch = null;
                            //if (itm.BranchId != null)
                            //    sourceBranch = Branch.GetByBranchId((int)itm.BranchId, session) as Branch;

                            //Provider provider = null;
                            //if (itm.ProviderId != null)
                            //    provider = Provider.GetByProviderId((int)itm.ProviderId, session);

                            Enterprise.Types.GeneratedTypes.XPO.ItemTrackingLedger itmLedger = null;

                            if (itm.LastItemTrackingLedgerId > 0 && IsEdit)
                                itmLedger = Types.GeneratedTypes.XPO.ItemTrackingLedger.GetByItemTrackingLedgerId(itm.LastItemTrackingLedgerId, session: session);

                            if (itmLedger == null)
                                itmLedger = new Types.GeneratedTypes.XPO.ItemTrackingLedger(session);

                            //itmLedger.ItemTrackingId.ItemTrackingId = itm.ItemTrackingId;
                            itmLedger.ItemTrackingId = itm;
                            itmLedger.TransactionDate = transactionDate;
                            itmLedger.DocumentId = documentId;
                            itmLedger.TransactionLogId = transactionId; // Enterprise.Types.Generated.XPO.Enterprise.TransactionLog.GetByTransactionLogId((int)stockReceipt.TransactionId);

                            if (sourceName != null)
                            {
                                itmLedger.ItemTransactionDescription = "Received at " + wareHouse.Location.Trim() + ", " + transactionDate.ToLongDateString() + " " + transactionDate.ToShortTimeString() + " from " + sourceName.Trim() + " " + docInfo.DocNo;
                                if (stockDetail is StockConversionInDetail)
                                    itmLedger.ItemTransactionDescription = "Received as new assembled item at " + wareHouse.Location.Trim() + ", " + transactionDate.ToLongDateString() + " " + transactionDate.ToShortTimeString() + " from " + sourceName.Trim() + " " + docInfo.DocNo;
                            }

                            //if (sourceBranch != null)
                            //    itmLedger.ItemTransactionDescription = "Received at " + wareHouse.Location.Trim() + ", " + transactionDate.ToLongDateString() + " " + transactionDate.ToShortTimeString() + " from " + sourceBranch.BranchCode.Trim() + " " + docInfo.DocNo;

                            itmLedger.HostBranchId = hostBranchId;
                            itmLedger.StockInventoryId = stockInventory.StockInventoryId;
                            itmLedger.ItemLocation = wareHouse.Location;
                            itmLedger.Save();
                            itmLedger.Reload();
                            //Save TrackingLedgerId to item track
                            itm.LastItemTrackingLedgerId = itmLedger.ItemTrackingLedgerId;
                            itm.ItemStatusId = ItemTrackingStatus.GetByStatusId(Convert.ToInt32(Enterprise.Controls.Globals.ItemStatus.ForSale), session);

                            itm.Save();
                            itm.Reload();

                            /*
                        }

                        else //Log to itemledger as received from branch
                        {
                            Branch sourceBranch = null;
                            if (itm.HostBranchId != null)
                                sourceBranch = Branch.GetByBranchId((int)itm.HostBranchId, session) as Branch;

                            Provider provider = null;
                            if (itm.ProviderId != null)
                                provider = Provider.GetByProviderId((int)itm.ProviderId, session);

                            //Warehouse wareHouse = Warehouse.GetByWarehouseId((int)stockInventory.WarehouseId, session);
                            //DocumentInfoView doc = DocumentInfoView.GetByDocumentId(stockReceipt.DocumentId, session);

                            Enterprise.Types.GeneratedTypes.XPO.ItemTrackingLedger itmLedger = null;

                            //if (itm.LastItemTrackingLedgerId > 0)
                            //    itmLedger = Types.GeneratedTypes.XPO.ItemTrackingLedger.GetByItemTrackingLedgerId(itm.LastItemTrackingLedgerId, session: session);

                            //if (itmLedger == null)
                            itmLedger = new Types.GeneratedTypes.XPO.ItemTrackingLedger(session);

                            //itmLedger.ItemTrackingId.ItemTrackingId = itm.ItemTrackingId;
                            itmLedger.ItemTrackingId = itm;
                            itmLedger.TransactionDate = transactionDate;
                            itmLedger.DocumentId = documentId;
                            itmLedger.TransactionLogId =transactionId; // Enterprise.Types.Generated.XPO.Enterprise.TransactionLog.GetByTransactionLogId((int)stockReceipt.TransactionId);

                            if (provider != null)
                                itmLedger.ItemTransactionDescription = "Received at " + wareHouse.Location.Trim() + ", " + transactionDate.ToLongDateString() + " " + transactionDate.ToShortTimeString() + " from " + provider.ProviderName.Trim() + " " + docInfo.DocNo;
                            if (sourceBranch != null)
                                itmLedger.ItemTransactionDescription = "Received at " + wareHouse.Location.Trim() + ", " + transactionDate.ToLongDateString() + " " + transactionDate.ToShortTimeString() + " from " + sourceBranch.BranchCode.Trim() + " " + docInfo.DocNo;

                            itmLedger.HostBranchId = hostBranchId;
                            itmLedger.StockInventoryId = stockInventory.StockInventoryId;
                            itmLedger.ItemLocation = wareHouse.Location;
                            itmLedger.Save();
                            itmLedger.Reload();
                            //Save TrackingLedgerId to item track
                            itm.LastItemTrackingLedgerId = itmLedger.ItemTrackingLedgerId;
                            itm.ItemStatusId = ItemTrackingStatus.GetByStatusId(Convert.ToInt32(Enterprise.Controls.Globals.ItemStatus.ForSale), session);

                            itm.Save();
                            itm.Reload();
                        }
                      */
                        }
                    }
                }
            }




        }

        //Stock Conversion
        /*
        public static void SaveToItemTracking(Stock stock, StockInventory stockInventory, string serialNumbers, StockConversion StockConversion, StockConversionInDetail StockConversionInDetail, Session session, bool IsEdit)
        {
            if (session == null)
                session = new Session();


            Warehouse wareHouse = Warehouse.GetByWarehouseId((int)stockInventory.WarehouseId, session);
            DocumentInfoView docInfo = DocumentInfoView.GetByDocumentId(StockConversion.DocumentId, session);


            var items = ItemTracking.GetByStockConversionInDetailId(StockConversionInDetail.StockConversionInDetailId, session);
            bool hasItemsToRemove = false;
            string itemsToRemove = "";
            if (items.Count > 0)
                foreach (ItemTracking itm in items)
                {
                    var isExist = serialNumbers.Contains(itm.SerialNumber);

                    if (!isExist)
                    {
                        // itm.Delete();
                        itemsToRemove += (itemsToRemove != string.Empty ? "," : "") + itm.SerialNumber;
                        hasItemsToRemove = true;
                    }
                }


            if (hasItemsToRemove)
            {
                var deletedSerialNumber = itemsToRemove.Split(',');
                if (deletedSerialNumber.Length > 0)
                {
                    for (int i = 0; i < deletedSerialNumber.Length; i++)
                    {
                        Enterprise.Types.GeneratedTypes.XPO.ItemTracking itm = Types.GeneratedTypes.XPO.ItemTracking.GetByStockIdAndSerialNumber(stock.StockId, deletedSerialNumber[i].ToString().Trim(), session);
                        //itm.Delete();                   
                        if (itm != null)
                        {
                            Branch sourceBranch = null;
                            if (itm.HostBranchId != null)
                                sourceBranch = Branch.GetByBranchId((int)itm.HostBranchId, session) as Branch;

                            Provider provider = null;
                            if (itm.ProviderId != null)
                                provider = Provider.GetByProviderId((int)itm.ProviderId, session);


                            Enterprise.Types.GeneratedTypes.XPO.ItemTrackingLedger itmLedger = null;


                            if (itm.LastItemTrackingLedgerId > 0)
                                itmLedger = Types.GeneratedTypes.XPO.ItemTrackingLedger.GetByItemTrackingLedgerId(itm.LastItemTrackingLedgerId, session: session);

                            if (itmLedger == null)
                                itmLedger = new Types.GeneratedTypes.XPO.ItemTrackingLedger(session);

                            //itmLedger.ItemTrackingId.ItemTrackingId = itm.ItemTrackingId;
                            itmLedger.ItemTrackingId = itm;
                            itmLedger.TransactionDate = StockConversion.TransactionDate;
                            itmLedger.DocumentId = StockConversion.DocumentId;
                            itmLedger.TransactionLogId = (int)StockConversion.TransactionId; // Enterprise.Types.Generated.XPO.Enterprise.TransactionLog.GetByTransactionLogId((int)StockConversion.TransactionId);


                            if (provider != null)
                                itmLedger.ItemTransactionDescription = "Removed during stock conversion edit at " + wareHouse.Location.Trim() + ", " + StockConversion.TransactionDate.ToLongDateString() + " " + StockConversion.TransactionDate.ToShortTimeString() + " from " + provider.ProviderName.Trim() + " " + docInfo.DocNo;
                            if (sourceBranch != null)
                                itmLedger.ItemTransactionDescription = "Removed during stock conversion edit at " + wareHouse.Location.Trim() + ", " + StockConversion.TransactionDate.ToLongDateString() + " " + StockConversion.TransactionDate.ToShortTimeString() + " from " + sourceBranch.BranchCode.Trim() + " " + docInfo.DocNo;

                            itmLedger.HostBranchId = StockConversion.HostBranchId;
                            itmLedger.StockInventoryId = stockInventory.StockInventoryId;
                            itmLedger.ItemLocation = wareHouse.Location;
                            itmLedger.Save();
                            itmLedger.Reload();
                            //Save TrackingLedgerId to item track
                            itm.LastItemTrackingLedgerId = itmLedger.ItemTrackingLedgerId;
                            itm.ItemStatusId = ItemTrackingStatus.GetByStatusId(Convert.ToInt32(Enterprise.Controls.Globals.ItemStatus.Removed), session);

                            itm.Save();
                            itm.Reload();


                        }
                    }

                    // session.PurgeDeletedObjects();
                }
            }


            if (serialNumbers != null)
            {
                string[] serialNumber;
                if (serialNumbers != string.Empty)
                {
                    serialNumber = serialNumbers.Split(',');
                    if (serialNumber.Length > 0)
                    {
                        for (int i = 0; i < serialNumber.Length; i++)
                        {
                            bool IsNew;

                            Enterprise.Types.GeneratedTypes.XPO.ItemTracking itm = Types.GeneratedTypes.XPO.ItemTracking.GetByStockIdAndSerialNumber(stock.StockId, serialNumber[i].ToString().Trim(), session);

                            if (itm == null)
                            {
                                itm = new Types.GeneratedTypes.XPO.ItemTracking(session);

                                IsNew = true;
                                itm.StockId = (int)stock.StockId;
                                itm.SerialNumber = serialNumber[i].ToString().Trim();
                                itm.ItemDescription = stock.Description;
                                itm.HostBranchId = Globals.DefaultBranch.BranchId;
                                // itm.ProviderId = StockConversion.ProviderId;

                                if (StockConversionInDetail.PurchaseOrderStockId != null)
                                {
                                    itm.PurchaseOrderDetailId = StockConversionInDetail.PurchaseOrderStockId;
                                }

                                itm.StockConversionInDetailId = StockConversionInDetail.StockConversionInDetailId;

                                if (stockInventory != null)
                                {
                                    itm.StockInventoryId = stockInventory;
                                    itm.WarehouseId = stockInventory.WarehouseId;
                                }
                            }
                            else
                            {
                                IsNew = false;

                            }
                            //if Same item
                            if (itm.StockConversionInDetailId == StockConversionInDetail.StockConversionInDetailId)
                            {
                                if (stockInventory != null)
                                {
                                    itm.StockInventoryId = stockInventory;
                                    itm.WarehouseId = stockInventory.WarehouseId;
                                }

                                itm.UnitCost = StockConversionInDetail.UnitCost;

                                itm.StockMovementLedgerId = stockInventory.LastStockMovementId;
                                itm.LoggedPersonnelId = Enterprise.Controls.Globals.LoggedPersonnel.PersonnelId;
                                itm.ItemStatusId = ItemTrackingStatus.GetByStatusId(Convert.ToInt32(Enterprise.Controls.Globals.ItemStatus.ForSale), session);

                                itm.Save();
                                itm.Reload();

                                Branch sourceBranch = null;
                                if (itm.HostBranchId != null)
                                    sourceBranch = Branch.GetByBranchId((int)itm.HostBranchId, session) as Branch;

                                Provider provider = null;
                                if (itm.ProviderId != null)
                                    provider = Provider.GetByProviderId((int)itm.ProviderId, session);

                                //Warehouse wareHouse = Warehouse.GetByWarehouseId((int)stockInventory.WarehouseId, session);
                                //DocumentInfoView doc = DocumentInfoView.GetByDocumentId(StockConversion.DocumentId, session);

                                Enterprise.Types.GeneratedTypes.XPO.ItemTrackingLedger itmLedger = null;


                                if (itm.LastItemTrackingLedgerId > 0)
                                    itmLedger = Types.GeneratedTypes.XPO.ItemTrackingLedger.GetByItemTrackingLedgerId(itm.LastItemTrackingLedgerId, session: session);

                                if (itmLedger == null)
                                    itmLedger = new Types.GeneratedTypes.XPO.ItemTrackingLedger(session);

                                //itmLedger.ItemTrackingId.ItemTrackingId = itm.ItemTrackingId;
                                itmLedger.ItemTrackingId = itm;
                                itmLedger.TransactionDate = StockConversion.TransactionDate;
                                itmLedger.DocumentId = StockConversion.DocumentId;
                                itmLedger.TransactionLogId = (int)StockConversion.TransactionId; // Enterprise.Types.Generated.XPO.Enterprise.TransactionLog.GetByTransactionLogId((int)StockConversion.TransactionId);

                                // if (provider != null)
                                //    itmLedger.ItemTransactionDescription = "Received as new assembled item at " + wareHouse.Location.Trim() + ", " + StockConversion.TransactionDate.ToLongDateString() + " " + StockConversion.TransactionDate.ToShortTimeString() + " from " + provider.ProviderName.Trim() + " " + doc.DocNo;
                                if (sourceBranch != null)
                                    itmLedger.ItemTransactionDescription = "Received as new assembled item at " + wareHouse.Location.Trim() + ", " + StockConversion.TransactionDate.ToLongDateString() + " " + StockConversion.TransactionDate.ToShortTimeString() + " from " + sourceBranch.BranchCode.Trim() + " " + docInfo.DocNo;

                                itmLedger.HostBranchId = StockConversion.HostBranchId;
                                itmLedger.StockInventoryId = stockInventory.StockInventoryId;
                                itmLedger.ItemLocation = wareHouse.Location;
                                itmLedger.Save();
                                itmLedger.Reload();
                                //Save TrackingLedgerId to item track
                                itm.LastItemTrackingLedgerId = itmLedger.ItemTrackingLedgerId;
                                itm.Save();
                                itm.Reload();

                            }
                            else //Log to itemledger as received from branch
                            {
                                Branch sourceBranch = null;
                                if (itm.HostBranchId != null)
                                    sourceBranch = Branch.GetByBranchId((int)itm.HostBranchId, session) as Branch;

                                Provider provider = null;
                                if (itm.ProviderId != null)
                                    provider = Provider.GetByProviderId((int)itm.ProviderId, session);

                                //Warehouse wareHouse = Warehouse.GetByWarehouseId((int)stockInventory.WarehouseId, session);
                                //DocumentInfoView doc = DocumentInfoView.GetByDocumentId(StockConversion.DocumentId, session);

                                Enterprise.Types.GeneratedTypes.XPO.ItemTrackingLedger itmLedger = null;

                                //if (itm.LastItemTrackingLedgerId > 0)
                                //    itmLedger = Types.GeneratedTypes.XPO.ItemTrackingLedger.GetByItemTrackingLedgerId(itm.LastItemTrackingLedgerId, session: session);

                                //if (itmLedger == null)
                                itmLedger = new Types.GeneratedTypes.XPO.ItemTrackingLedger(session);

                                //itmLedger.ItemTrackingId.ItemTrackingId = itm.ItemTrackingId;
                                itmLedger.ItemTrackingId = itm;
                                itmLedger.TransactionDate = StockConversion.TransactionDate;
                                itmLedger.DocumentId = StockConversion.DocumentId;
                                itmLedger.TransactionLogId = (int)StockConversion.TransactionId; // Enterprise.Types.Generated.XPO.Enterprise.TransactionLog.GetByTransactionLogId((int)StockConversion.TransactionId);

                                if (provider != null)
                                    itmLedger.ItemTransactionDescription = "Received at " + wareHouse.Location.Trim() + ", " + StockConversion.TransactionDate.ToLongDateString() + " " + StockConversion.TransactionDate.ToShortTimeString() + " from " + provider.ProviderName.Trim() + " " + docInfo.DocNo;
                                if (sourceBranch != null)
                                    itmLedger.ItemTransactionDescription = "Received at " + wareHouse.Location.Trim() + ", " + StockConversion.TransactionDate.ToLongDateString() + " " + StockConversion.TransactionDate.ToShortTimeString() + " from " + sourceBranch.BranchCode.Trim() + " " + docInfo.DocNo;

                                itmLedger.HostBranchId = StockConversion.HostBranchId;
                                itmLedger.StockInventoryId = stockInventory.StockInventoryId;
                                itmLedger.ItemLocation = wareHouse.Location;
                                itmLedger.Save();
                                itmLedger.Reload();
                                //Save TrackingLedgerId to item track
                                itm.LastItemTrackingLedgerId = itmLedger.ItemTrackingLedgerId;
                                itm.ItemStatusId = ItemTrackingStatus.GetByStatusId(Convert.ToInt32(Enterprise.Controls.Globals.ItemStatus.ForSale), session);

                                itm.Save();
                                itm.Reload();
                            }
                        }
                    }
                }
            }
        }

    */

        /*
                public static void SaveToItemTracking(Stock stock, StockInventory stockInventory, string serialNumbers, StockConversion StockConversion, StockConversionDetail StockConversionDetail, Session session, bool IsEdit)
                {
                    if (session == null)
                        session = new Session();

                    session= stockInventory.Session;

                    var items = ItemTracking.GetByStockConversionDetailId(StockConversionDetail.StockConversionInDetailId, session);
                    bool hasItemsToRemove = false;
                    string itemsToRemove = "";
                    if (items.Count > 0)
                        foreach (ItemTracking itm in items)
                        {
                            var isExist = serialNumbers.Contains(itm.SerialNumber);

                            if (!isExist)
                            {
                                // itm.Delete();
                                itemsToRemove += (itemsToRemove != string.Empty ? "," : "") + itm.SerialNumber;
                                hasItemsToRemove = true;
                            }
                        }


                    if (hasItemsToRemove)
                    {
                        var deletedSerialNumber = itemsToRemove.Split(',');
                        if (deletedSerialNumber.Length > 0)
                        {
                            for (int i = 0; i < deletedSerialNumber.Length; i++)
                            {
                                Enterprise.Types.GeneratedTypes.XPO.ItemTracking itm = Types.GeneratedTypes.XPO.ItemTracking.GetByStockIdAndSerialNumber(stock.StockId, deletedSerialNumber[i].ToString().Trim(), session);
                                //itm.Delete();                   
                                if (itm != null)
                                {
                                    Branch sourceBranch = null;
                                    if (itm.HostBranchId != null)
                                        sourceBranch = Branch.GetByBranchId((int)itm.HostBranchId, session) as Branch;

                                    Provider provider = null;
                                    if (itm.ProviderId != null)
                                        provider = Provider.GetByProviderId((int)itm.ProviderId, session);

                                    Warehouse wareHouse = Warehouse.GetByWarehouseId((int)stockInventory.WarehouseId, session);
                                    DocumentInfoView doc = DocumentInfoView.GetByDocumentId(StockConversion.DocumentId, session);

                                    Enterprise.Types.GeneratedTypes.XPO.ItemTrackingLedger itmLedger = null;


                                    if (itm.LastItemTrackingLedgerId > 0)
                                        itmLedger = Types.GeneratedTypes.XPO.ItemTrackingLedger.GetByItemTrackingLedgerId(itm.LastItemTrackingLedgerId, session: session);

                                    if (itmLedger == null)
                                        itmLedger = new Types.GeneratedTypes.XPO.ItemTrackingLedger(session);

                                    //itmLedger.ItemTrackingId.ItemTrackingId = itm.ItemTrackingId;
                                    itmLedger.ItemTrackingId = itm;
                                    itmLedger.TransactionDate = StockConversion.TransactionDate;
                                    itmLedger.DocumentId = StockConversion.DocumentId;
                                    itmLedger.TransactionLogId = (int)StockConversion.TransactionId; // Enterprise.Types.Generated.XPO.Enterprise.TransactionLog.GetByTransactionLogId((int)StockConversion.TransactionId);

                                    if (provider != null)
                                        itmLedger.ItemTransactionDescription = "Removed during edit at " + wareHouse.Location.Trim() + ", " + StockConversion.TransactionDate.ToLongDateString() + " " + StockConversion.TransactionDate.ToShortTimeString() + " from " + provider.ProviderName.Trim() + " " + doc.DocNo;
                                    if (sourceBranch != null)
                                        itmLedger.ItemTransactionDescription = "Removed during edit at " + wareHouse.Location.Trim() + ", " + StockConversion.TransactionDate.ToLongDateString() + " " + StockConversion.TransactionDate.ToShortTimeString() + " from " + sourceBranch.BranchCode.Trim() + " " + doc.DocNo;

                                    itmLedger.HostBranchId = StockConversion.HostBranchId;
                                    itmLedger.StockInventoryId = stockInventory.StockInventoryId;
                                    itmLedger.ItemLocation = wareHouse.Location;
                                    itmLedger.Save();
                                    //Save TrackingLedgerId to item track
                                    itm.LastItemTrackingLedgerId = itmLedger.ItemTrackingLedgerId;
                                    itm.ItemStatusId = ItemTrackingStatus.GetByStatusId(Convert.ToInt32(Enterprise.Controls.Globals.ItemStatus.Removed), session);

                                    itm.Save();


                                }
                            }

                            // session.PurgeDeletedObjects();
                        }
                    }


                    if (serialNumbers != null)
                    {
                        string[] serialNumber;
                        if (serialNumbers != string.Empty)
                        {
                            serialNumber = serialNumbers.Split(',');
                            if (serialNumber.Length > 0)
                            {
                                for (int i = 0; i < serialNumber.Length; i++)
                                {
                                    bool IsNew;

                                    Enterprise.Types.GeneratedTypes.XPO.ItemTracking itm = Types.GeneratedTypes.XPO.ItemTracking.GetByStockIdAndSerialNumber(stock.StockId, serialNumber[i].ToString().Trim(), session: stockInventory.Session);

                                    if (itm == null)
                                    {
                                        itm = new Types.GeneratedTypes.XPO.ItemTracking(session: stockInventory.Session);

                                        IsNew = true;
                                        itm.StockId = (int)stock.StockId;
                                        itm.SerialNumber = serialNumber[i].ToString().Trim();
                                        itm.ItemDescription = stock.Description;
                                       // itm.ProviderId = StockConversion.ProviderId;

                                        //if (StockConversionDetail.PurchaseOrderStockId != null)
                                        //{
                                        //    itm.PurchaseOrderDetailId = StockConversionDetail.PurchaseOrderStockId;
                                        //}

                                        itm.StockConversionInDetailId = StockConversionDetail.StockConversionInDetailId;

                                        if (stockInventory != null)
                                        {
                                            itm.StockInventoryId = stockInventory;
                                            itm.WarehouseId = stockInventory.WarehouseId;
                                        }
                                    }
                                    else
                                    {
                                        IsNew = false;

                                    }
                                    //if Same item
                                    if (itm.StockConversionInDetailId == StockConversionDetail.StockConversionInDetailId)
                                    {
                                        if (stockInventory != null)
                                        {
                                            itm.StockInventoryId = stockInventory;
                                            itm.WarehouseId = stockInventory.WarehouseId;
                                        }

                                        itm.UnitCost = StockConversionDetail.InUnitCost;

                                        itm.StockMovementLedgerId = stockInventory.LastStockMovementId;
                                        itm.LoggedPersonnelId = Enterprise.Controls.Globals.LoggedPersonnel.PersonnelId;
                                        itm.ItemStatusId = ItemTrackingStatus.GetByStatusId(Convert.ToInt32(Enterprise.Controls.Globals.ItemStatus.ForSale), session: itm.Session);

                                        itm.Save();

                                        Branch sourceBranch = null;
                                        if (itm.HostBranchId != null)
                                            sourceBranch = Branch.GetByBranchId((int)itm.HostBranchId, session: itm.Session) as Branch;

                                        Provider provider = null;
                                        if (itm.ProviderId != null)
                                            provider = Provider.GetByProviderId((int)itm.ProviderId, session: itm.Session);

                                        Warehouse wareHouse = null;
                                        if (stockInventory.WarehouseId != null)
                                            wareHouse = Warehouse.GetByWarehouseId((int)stockInventory.WarehouseId, session: itm.Session);
                                        else
                                            throw new Exception("No warehouse id specified.");

                                        DocumentInfoView doc = DocumentInfoView.GetByDocumentId(StockConversion.DocumentId, session: itm.Session);

                                        Enterprise.Types.GeneratedTypes.XPO.ItemTrackingLedger itmLedger = null;


                                        if (itm.LastItemTrackingLedgerId > 0)
                                            itmLedger = Types.GeneratedTypes.XPO.ItemTrackingLedger.GetByItemTrackingLedgerId(itm.LastItemTrackingLedgerId, session: itm.Session);

                                        if (itmLedger == null)
                                            itmLedger = new Types.GeneratedTypes.XPO.ItemTrackingLedger(session: itm.Session);

                                        //itmLedger.ItemTrackingId.ItemTrackingId = itm.ItemTrackingId;
                                        itmLedger.ItemTrackingId = itm;
                                        itmLedger.TransactionDate = StockConversion.TransactionDate;
                                        itmLedger.DocumentId = StockConversion.DocumentId;
                                        itmLedger.TransactionLogId = (int)StockConversion.TransactionId; // Enterprise.Types.Generated.XPO.Enterprise.TransactionLog.GetByTransactionLogId((int)StockConversion.TransactionId);

                                        if (provider != null)
                                            itmLedger.ItemTransactionDescription = "Received at " + wareHouse.Location.Trim() + ", " + StockConversion.TransactionDate.ToLongDateString() + " " + StockConversion.TransactionDate.ToShortTimeString() + " from " + provider.ProviderName.Trim() + " " + doc.DocNo;
                                        if (sourceBranch != null)
                                            itmLedger.ItemTransactionDescription = "Received at " + wareHouse.Location.Trim() + ", " + StockConversion.TransactionDate.ToLongDateString() + " " + StockConversion.TransactionDate.ToShortTimeString() + " from " + sourceBranch.BranchCode.Trim() + " " + doc.DocNo;

                                        itmLedger.HostBranchId = StockConversion.HostBranchId;
                                        itmLedger.StockInventoryId = stockInventory.StockInventoryId;
                                        itmLedger.ItemLocation = wareHouse.Location;
                                        itmLedger.Save();
                                        //Save TrackingLedgerId to item track
                                        itm.LastItemTrackingLedgerId = itmLedger.ItemTrackingLedgerId;
                                        itm.Save();

                                    }
                                    else //Log to itemledger as received from branch
                                    {
                                        Branch sourceBranch = null;
                                        if (itm.HostBranchId != null)
                                            sourceBranch = Branch.GetByBranchId((int)itm.HostBranchId, session: itm.Session) as Branch;

                                        Provider provider = null;
                                        if (itm.ProviderId != null)
                                            provider = Provider.GetByProviderId((int)itm.ProviderId, session);

                                        Warehouse wareHouse = Warehouse.GetByWarehouseId((int)stockInventory.WarehouseId, session);
                                        DocumentInfoView doc = DocumentInfoView.GetByDocumentId(StockConversion.DocumentId, session);

                                        Enterprise.Types.GeneratedTypes.XPO.ItemTrackingLedger itmLedger = null;

                                        //if (itm.LastItemTrackingLedgerId > 0)
                                        //    itmLedger = Types.GeneratedTypes.XPO.ItemTrackingLedger.GetByItemTrackingLedgerId(itm.LastItemTrackingLedgerId, session: session);

                                        //if (itmLedger == null)
                                        itmLedger = new Types.GeneratedTypes.XPO.ItemTrackingLedger(session);

                                        //itmLedger.ItemTrackingId.ItemTrackingId = itm.ItemTrackingId;
                                        itmLedger.ItemTrackingId = itm;
                                        itmLedger.TransactionDate = StockConversion.TransactionDate;
                                        itmLedger.DocumentId = StockConversion.DocumentId;
                                        itmLedger.TransactionLogId = (int)StockConversion.TransactionId; // Enterprise.Types.Generated.XPO.Enterprise.TransactionLog.GetByTransactionLogId((int)StockConversion.TransactionId);

                                        if (provider != null)
                                            itmLedger.ItemTransactionDescription = "Received at " + wareHouse.Location.Trim() + ", " + StockConversion.TransactionDate.ToLongDateString() + " " + StockConversion.TransactionDate.ToShortTimeString() + " from " + provider.ProviderName.Trim() + " " + doc.DocNo;
                                        if (sourceBranch != null)
                                            itmLedger.ItemTransactionDescription = "Received at " + wareHouse.Location.Trim() + ", " + StockConversion.TransactionDate.ToLongDateString() + " " + StockConversion.TransactionDate.ToShortTimeString() + " from " + sourceBranch.BranchCode.Trim() + " " + doc.DocNo;

                                        itmLedger.HostBranchId = StockConversion.HostBranchId;
                                        itmLedger.StockInventoryId = stockInventory.StockInventoryId;
                                        itmLedger.ItemLocation = wareHouse.Location;
                                        itmLedger.Save();
                                        //Save TrackingLedgerId to item track
                                        itm.LastItemTrackingLedgerId = itmLedger.ItemTrackingLedgerId;
                                        itm.ItemStatusId = ItemTrackingStatus.GetByStatusId(Convert.ToInt32(Enterprise.Controls.Globals.ItemStatus.ForSale), session);

                                        itm.Save();
                                    }
                                }
                            }
                        }
                    }
                }
        */

        public static string GetInsideComponentsDescription(int stockConversionHeaderId)
        {
            string desc = "";
            XPDataView xpDataViewStockConversionDetail = null;

            foreach (DataViewRecord row in xpDataViewStockConversionDetail)
            {
                //if (!Convert.IsDBNull(row["PackageId"]))
                //    if (!Convert.ToInt32(row["PackageId"]).Equals(lastPackageId))
                //        aliasUoM = PackageAlias.GetByPackageIdAndHostBranchId(Convert.ToInt32(row["PackageId"]), Convert.ToInt32(row["HostBranchId"]));
                // row.BeginEdit();
                desc = row["Description"].ToString();

                if (Convert.ToInt32(row["InventoryId"]) == 0)
                {
                    var stock = Stock.GetByStockId(Convert.ToInt32(row["StockId"]));
                    //row["Description"] = stock.Description;
                    //row["PackageId"] = stock.PackageId;
                    //row["UnitOfMeasure"] = stock.UnitOfMeasure;
                    desc = stock.Description;
                }
                // desc = desc.Replace("¾", " 3/4");
                // desc = desc.Replace("¼", " 1/4");
                desc = desc.Replace("½", " 1/2");
                if (Convert.ToString(row["SerialNumbers"]) != string.Empty)
                    desc = row["Description"].ToString() + " SN: " + row["SerialNumbers"].ToString();
                //if (aliasUoM != null)
                //{
                //    row["UnitOfMeasure"] = aliasUoM.UnitOfMeasure.Trim();
                //}
                // row.EndEdit();
                // if (!Convert.IsDBNull(row["PackageId"]))
                //   lastPackageId = Convert.ToInt32(row["PackageId"]);
            }

            return desc;
        }

        //Stock Beginning Balance
        /*
        public static void SaveToItemTracking(Stock stock, StockInventory stockInventory, string serialNumbers, StockBeginningBalanceHeader stockReceipt, StockBeginningBalanceDetail stockReceiptDetail, Session session, bool IsEdit)
        {
            if (session == null)
                session = new Session();

            var items = ItemTracking.GetByStockBeginningBalanceDetailId(stockReceiptDetail.StockBeginningBalanceDetailId, session);

            bool hasItemsToRemove = false;
            string itemsToRemove = "";
            if (items.Count > 0)
                foreach (ItemTracking itm in items)
                {
                    var isExist = serialNumbers.Contains(itm.SerialNumber);

                    if (!isExist)
                    {
                        // itm.Delete();
                        itemsToRemove += (itemsToRemove != string.Empty ? "," : "") + itm.SerialNumber;
                        hasItemsToRemove = true;
                    }
                }


            if (hasItemsToRemove)
            {
                var deletedSerialNumber = itemsToRemove.Split(',');
                if (deletedSerialNumber.Length > 0)
                {
                    for (int i = 0; i < deletedSerialNumber.Length; i++)
                    {
                        Enterprise.Types.GeneratedTypes.XPO.ItemTracking itm = Types.GeneratedTypes.XPO.ItemTracking.GetByStockIdAndSerialNumber(stock.StockId, deletedSerialNumber[i].ToString().Trim(), session);
                        //itm.Delete();                   
                        if (itm != null)
                        {
                            Branch sourceBranch = null;
                            if (itm.HostBranchId != null)
                                sourceBranch = Branch.GetByBranchId((int)itm.HostBranchId, session) as Branch;

                            Provider provider = null;
                            if (itm.ProviderId != null)
                                provider = Provider.GetByProviderId((int)itm.ProviderId, session);

                            Warehouse wareHouse = Warehouse.GetByWarehouseId((int)stockInventory.WarehouseId, session);
                            DocumentInfoView doc = DocumentInfoView.GetByDocumentId(stockReceipt.DocumentId, session);

                            Enterprise.Types.GeneratedTypes.XPO.ItemTrackingLedger itmLedger = null;


                            if (itm.LastItemTrackingLedgerId > 0)
                                itmLedger = Types.GeneratedTypes.XPO.ItemTrackingLedger.GetByItemTrackingLedgerId(itm.LastItemTrackingLedgerId, session: session);

                            if (itmLedger == null)
                                itmLedger = new Types.GeneratedTypes.XPO.ItemTrackingLedger(session);

                            //itmLedger.ItemTrackingId.ItemTrackingId = itm.ItemTrackingId;
                            itmLedger.ItemTrackingId = itm;
                            itmLedger.TransactionDate = stockReceipt.TransactionDate;
                            itmLedger.DocumentId = stockReceipt.DocumentId;
                            itmLedger.TransactionLogId = (int)stockReceipt.TransactionId; // Enterprise.Types.Generated.XPO.Enterprise.TransactionLog.GetByTransactionLogId((int)stockReceipt.TransactionId);

                            if (provider != null)
                                itmLedger.ItemTransactionDescription = "Removed during edit at " + wareHouse.Location.Trim() + ", " + stockReceipt.TransactionDate.ToLongDateString() + " " + stockReceipt.TransactionDate.ToShortTimeString() + " from " + provider.ProviderName.Trim() + " " + doc.DocNo;
                            if (sourceBranch != null)
                                itmLedger.ItemTransactionDescription = "Removed during edit at " + wareHouse.Location.Trim() + ", " + stockReceipt.TransactionDate.ToLongDateString() + " " + stockReceipt.TransactionDate.ToShortTimeString() + " from " + sourceBranch.BranchCode.Trim() + " " + doc.DocNo;

                            itmLedger.HostBranchId = stockReceipt.HostBranchId;
                            itmLedger.StockInventoryId = stockInventory.StockInventoryId;
                            itmLedger.ItemLocation = wareHouse.Location;
                            itmLedger.Save();
                            //Save TrackingLedgerId to item track
                            itm.LastItemTrackingLedgerId = itmLedger.ItemTrackingLedgerId;
                            itm.ItemStatusId = ItemTrackingStatus.GetByStatusId(Convert.ToInt32(Enterprise.Controls.Globals.ItemStatus.Removed), session);

                            itm.Save();


                        }
                    }

                    // session.PurgeDeletedObjects();
                }
            }


            if (serialNumbers != null)
            {
                string[] serialNumber;
                if (serialNumbers != string.Empty)
                {
                    serialNumber = serialNumbers.Split(',');
                    if (serialNumber.Length > 0)
                    {
                        for (int i = 0; i < serialNumber.Length; i++)
                        {
                            bool IsNew;

                            Enterprise.Types.GeneratedTypes.XPO.ItemTracking itm = Types.GeneratedTypes.XPO.ItemTracking.GetByStockIdAndSerialNumber(stock.StockId, serialNumber[i].ToString().Trim(), session);

                            if (itm == null)
                            {
                                itm = new Types.GeneratedTypes.XPO.ItemTracking(session);

                                IsNew = true;
                                itm.StockId = (int)stock.StockId;
                                itm.SerialNumber = serialNumber[i].ToString().Trim();
                                itm.ItemDescription = stock.Description;
                                itm.ProviderId = stockReceipt.ProviderId;
                                itm.HostBranchId = Enterprise.Controls.Globals.DefaultBranch.BranchId;
                                //if (stockReceiptDetail.PurchaseOrderStockId != null)
                                //{
                                //    itm.PurchaseOrderDetailId = stockReceiptDetail.PurchaseOrderStockId;
                                //}

                                itm.StockBeginningBalanceDetailId = stockReceiptDetail.StockBeginningBalanceDetailId;

                                if (stockInventory != null)
                                {
                                    itm.StockInventoryId = stockInventory;
                                    itm.WarehouseId = stockInventory.WarehouseId;
                                }
                            }
                            else
                            {
                                IsNew = false;

                            }
                            //if Same item
                            if (itm.StockBeginningBalanceDetailId == stockReceiptDetail.StockBeginningBalanceDetailId)
                            {
                                if (stockInventory != null)
                                {
                                    itm.StockInventoryId = stockInventory;
                                    itm.WarehouseId = stockInventory.WarehouseId;
                                }

                                itm.UnitCost = stockReceiptDetail.UnitCost;

                                itm.StockMovementLedgerId = stockInventory.LastStockMovementId;
                                itm.LoggedPersonnelId = Enterprise.Controls.Globals.LoggedPersonnel.PersonnelId;
                                itm.ItemStatusId = ItemTrackingStatus.GetByStatusId(Convert.ToInt32(Enterprise.Controls.Globals.ItemStatus.ForSale), session);

                                itm.Save();

                                Branch sourceBranch = null;
                                if (itm.HostBranchId != null)
                                    sourceBranch = Branch.GetByBranchId((int)itm.HostBranchId, session) as Branch;

                                Provider provider = null;
                                if (itm.ProviderId != null)
                                    provider = Provider.GetByProviderId((int)itm.ProviderId, session);

                                Warehouse wareHouse = Warehouse.GetByWarehouseId((int)stockInventory.WarehouseId, session);
                                DocumentInfoView doc = DocumentInfoView.GetByDocumentId(stockReceipt.DocumentId, session);

                                Enterprise.Types.GeneratedTypes.XPO.ItemTrackingLedger itmLedger = null;


                                if (itm.LastItemTrackingLedgerId > 0)
                                    itmLedger = Types.GeneratedTypes.XPO.ItemTrackingLedger.GetByItemTrackingLedgerId(itm.LastItemTrackingLedgerId, session: session);

                                if (itmLedger == null)
                                    itmLedger = new Types.GeneratedTypes.XPO.ItemTrackingLedger(session);

                                //itmLedger.ItemTrackingId.ItemTrackingId = itm.ItemTrackingId;
                                itmLedger.ItemTrackingId = itm;
                                itmLedger.TransactionDate = stockReceipt.TransactionDate;
                                itmLedger.DocumentId = stockReceipt.DocumentId;
                                itmLedger.TransactionLogId = (int)stockReceipt.TransactionId; // Enterprise.Types.Generated.XPO.Enterprise.TransactionLog.GetByTransactionLogId((int)stockReceipt.TransactionId);

                                if (provider != null)
                                    itmLedger.ItemTransactionDescription = "Received at " + wareHouse.Location.Trim() + ", " + stockReceipt.TransactionDate.ToLongDateString() + " " + stockReceipt.TransactionDate.ToShortTimeString() + " from " + provider.ProviderName.Trim() + " " + doc.DocNo;
                                if (sourceBranch != null)
                                    itmLedger.ItemTransactionDescription = "Received at " + wareHouse.Location.Trim() + ", " + stockReceipt.TransactionDate.ToLongDateString() + " " + stockReceipt.TransactionDate.ToShortTimeString() + " from " + sourceBranch.BranchCode.Trim() + " " + doc.DocNo;
                                if (sourceBranch == null && provider == null)
                                    itmLedger.ItemTransactionDescription = "Received at " + wareHouse.Location.Trim() + ", " + stockReceipt.TransactionDate.ToLongDateString() + " " + stockReceipt.TransactionDate.ToShortTimeString() + " as Beginning balance " + " " + doc.DocNo;

                                itmLedger.HostBranchId = stockReceipt.HostBranchId;
                                itmLedger.StockInventoryId = stockInventory.StockInventoryId;
                                itmLedger.ItemLocation = wareHouse.Location;
                                itmLedger.Save();
                                //Save TrackingLedgerId to item track
                                itm.LastItemTrackingLedgerId = itmLedger.ItemTrackingLedgerId;
                                itm.Save();

                            }
                            else //Log to itemledger as received from branch
                            {
                                Branch sourceBranch = null;
                                if (itm.HostBranchId != null)
                                    sourceBranch = Branch.GetByBranchId((int)itm.HostBranchId, session) as Branch;

                                Provider provider = null;
                                if (itm.ProviderId != null)
                                    provider = Provider.GetByProviderId((int)itm.ProviderId, session);

                                Warehouse wareHouse = Warehouse.GetByWarehouseId((int)stockInventory.WarehouseId, session);
                                DocumentInfoView doc = DocumentInfoView.GetByDocumentId(stockReceipt.DocumentId, session);

                                Enterprise.Types.GeneratedTypes.XPO.ItemTrackingLedger itmLedger = null;

                                //if (itm.LastItemTrackingLedgerId > 0)
                                //    itmLedger = Types.GeneratedTypes.XPO.ItemTrackingLedger.GetByItemTrackingLedgerId(itm.LastItemTrackingLedgerId, session: session);

                                //if (itmLedger == null)
                                itmLedger = new Types.GeneratedTypes.XPO.ItemTrackingLedger(session);

                                //itmLedger.ItemTrackingId.ItemTrackingId = itm.ItemTrackingId;
                                itmLedger.ItemTrackingId = itm;
                                itmLedger.TransactionDate = stockReceipt.TransactionDate;
                                itmLedger.DocumentId = stockReceipt.DocumentId;
                                itmLedger.TransactionLogId = (int)stockReceipt.TransactionId; // Enterprise.Types.Generated.XPO.Enterprise.TransactionLog.GetByTransactionLogId((int)stockReceipt.TransactionId);

                                if (provider != null)
                                    itmLedger.ItemTransactionDescription = "Received at " + wareHouse.Location.Trim() + ", " + stockReceipt.TransactionDate.ToLongDateString() + " " + stockReceipt.TransactionDate.ToShortTimeString() + " from " + provider.ProviderName.Trim() + " " + doc.DocNo;

                                if (sourceBranch != null)
                                    itmLedger.ItemTransactionDescription = "Received at " + wareHouse.Location.Trim() + ", " + stockReceipt.TransactionDate.ToLongDateString() + " " + stockReceipt.TransactionDate.ToShortTimeString() + " from " + sourceBranch.BranchCode.Trim() + " " + doc.DocNo;

                                if (sourceBranch == null && provider == null)
                                    itmLedger.ItemTransactionDescription = "Received at " + wareHouse.Location.Trim() + ", " + stockReceipt.TransactionDate.ToLongDateString() + " " + stockReceipt.TransactionDate.ToShortTimeString() + " as Beginning balance " + " " + doc.DocNo;

                                itmLedger.HostBranchId = stockReceipt.HostBranchId;
                                itmLedger.StockInventoryId = stockInventory.StockInventoryId;
                                itmLedger.ItemLocation = wareHouse.Location;
                                itmLedger.Save();
                                //Save TrackingLedgerId to item track
                                itm.LastItemTrackingLedgerId = itmLedger.ItemTrackingLedgerId;
                                itm.ItemStatusId = ItemTrackingStatus.GetByStatusId(Convert.ToInt32(Enterprise.Controls.Globals.ItemStatus.ForSale), session);

                                itm.Save();
                            }
                        }
                    }
                }
            }
        }

        */

        //public static void SaveToItemTracking(Stock stock, StockInventory stockInventory, string serialNumbers, StockBeginningBalanceHeader stockReceipt, StockBeginningBalanceDetail stockReceiptDetail, Session session)
        //{
        //    if (session == null)
        //        session = new Session();

        //    if (serialNumbers != null)
        //    {
        //        string[] serialNumber;
        //        if (serialNumbers != string.Empty)
        //        {
        //            serialNumber = serialNumbers.Split(',');
        //            if (serialNumber.Length > 0)
        //            {
        //                for (int i = 0; i < serialNumber.Length; i++)
        //                {
        //                    bool IsNew;

        //                    Enterprise.Types.GeneratedTypes.XPO.ItemTracking itm = Types.GeneratedTypes.XPO.ItemTracking.GetByStockIdAndSerialNumber(stock.StockId, serialNumber[i].ToString().Trim(), session);

        //                    if (itm == null)
        //                    {
        //                        itm = new Types.GeneratedTypes.XPO.ItemTracking(session);

        //                        IsNew = true;
        //                        itm.StockId = (int)stock.StockId;
        //                        itm.SerialNumber = serialNumber[i].ToString().Trim();
        //                        itm.ItemDescription = stock.Description;
        //                        itm.ProviderId = stockReceipt.ProviderId;
        //                        itm.StockBeginningBalanceDetailId = stockReceiptDetail.StockBeginningBalanceDetailId;
        //                        if (stockInventory != null)
        //                        {
        //                            itm.StockInventoryId = stockInventory;
        //                            itm.StockInventoryId.ExInclusionId = stockInventory.StockInventoryId;
        //                            itm.WarehouseId = stockInventory.WarehouseId;
        //                        }

        //                    }
        //                    else
        //                    {
        //                        IsNew = false;
        //                        if (stockInventory != null)
        //                        {
        //                            itm.StockInventoryId.ExInclusionId = stockInventory.StockInventoryId;
        //                            itm.WarehouseId = stockInventory.WarehouseId;
        //                        }
        //                    }

        //                    itm.UnitCost = stockReceiptDetail.UnitCost;

        //                    itm.StockMovementLedgerId = stockInventory.LastStockMovementId;
        //                    itm.LoggedPersonnelId = Enterprise.Controls.Globals.LoggedPersonnel.PersonnelId;
        //                    // if (itm.ItemStatusId == null)
        //                    itm.ItemStatusId = ItemTrackingStatus.GetByStatusId(Convert.ToInt32(Enterprise.Controls.Globals.ItemStatus.ForSale), session);
        //                    // itm.ItemStatusId.ItemStatusId = Convert.ToInt32(Enterprise.Controls.Globals.ItemStatus.ForSale);

        //                    itm.Save();
        //                    Branch sourceBranch = null;
        //                    if (itm.HostBranchId != null)
        //                        sourceBranch = Branch.GetByBranchId((int)itm.HostBranchId, session: session) as Branch;

        //                    Provider provider = null;
        //                    if (itm.ProviderId != null)
        //                        provider = Provider.GetByProviderId((int)itm.ProviderId, session);
        //                    Warehouse wareHouse = Warehouse.GetByWarehouseId((int)stockInventory.WarehouseId, session);
        //                    DocumentInfoView doc = DocumentInfoView.GetByDocumentId(stockReceipt.DocumentId, session);

        //                    Enterprise.Types.GeneratedTypes.XPO.ItemTrackingLedger itmLedger = new Types.GeneratedTypes.XPO.ItemTrackingLedger(session);

        //                    itmLedger.ItemTrackingId = itm;
        //                    itmLedger.TransactionDate = stockReceipt.TransactionDate;
        //                    itmLedger.DocumentId = stockReceipt.DocumentId;
        //                    itmLedger.TransactionLogId = (int)stockReceipt.TransactionId; // Enterprise.Types.Generated.XPO.Enterprise.TransactionLog.GetByTransactionLogId((int)stockReceipt.TransactionId);

        //                    if (provider != null)
        //                        itmLedger.ItemTransactionDescription = "Received at " + wareHouse.Location.Trim() + ", " + stockReceipt.TransactionDate.ToLongDateString() + " " + stockReceipt.TransactionDate.ToShortTimeString() + " from " + provider.ProviderName.Trim() + " " + doc.DocNo;
        //                    if (sourceBranch != null)
        //                        itmLedger.ItemTransactionDescription = "Received at " + wareHouse.Location.Trim() + ", " + stockReceipt.TransactionDate.ToLongDateString() + " " + stockReceipt.TransactionDate.ToShortTimeString() + " from " + sourceBranch.BranchCode.Trim() + " " + doc.DocNo;
        //                   if (sourceBranch == null && provider == null)
        //                        itmLedger.ItemTransactionDescription = "Recorded at " + wareHouse.Location.Trim() + ", " + stockReceipt.TransactionDate.ToLongDateString() + " " + stockReceipt.TransactionDate.ToShortTimeString() + " as Beginning balance "  + " " + doc.DocNo;

        //                    itmLedger.HostBranchId = stockReceipt.BranchId;
        //                    itmLedger.StockInventoryId = stockInventory.StockInventoryId;
        //                    itmLedger.ItemLocation = wareHouse.Location;
        //                    itmLedger.Save();
        //                    //Save TrackingLedgerId to item track
        //                    itm.LastItemTrackingLedgerId = itmLedger.ItemTrackingLedgerId;
        //                    itm.Save();
        //                }
        //            }
        //        }
        //    }
        //}


        public static void ShowItemTrackingStatusByStockReceiptDetailId(int? StockInventoryId, int? StockReceiptDetailId, Session session, bool IsLoadProvider = true)
        {
            StockInventory invStock = StockInventory.GetByInventoryId((int)StockInventoryId);
            if (invStock != null)
            {
                Enterprise.Controls.Dialogs.xfrmItemTracking xdlg = new Enterprise.Controls.Dialogs.xfrmItemTracking();
                Stock stock = Stock.GetByStockId(invStock.StockId);
                xdlg.StockId = invStock.StockId;



                xdlg.WhereClause = "StockReceiptDetailId=" + StockReceiptDetailId; // +" AND ItemStatusId<>" + Convert.ToInt32(Globals.ItemStatus.Removed);

                xdlg.LoadStockDescription(stock.Description, stock.UnitOfMeasure);
                xdlg.LoadItemTrackingStatus();
                xdlg.ShowDialog();
            }
        }

        public static void ShowItemTrackingStatusBySalesReturnDetailId(int? StockInventoryId, int? SalesReturnDetailId, Session session, bool IsLoadProvider = true)
        {
            StockInventory invStock = StockInventory.GetByInventoryId((int)StockInventoryId);
            if (invStock != null)
            {
                Enterprise.Controls.Dialogs.xfrmItemTracking xdlg = new Enterprise.Controls.Dialogs.xfrmItemTracking();
                Stock stock = Stock.GetByStockId(invStock.StockId);
                xdlg.StockId = invStock.StockId;

                xdlg.WhereClause = "SalesReturnDetailId=" + SalesReturnDetailId; // +" AND ItemStatusId<>" + Convert.ToInt32(Globals.ItemStatus.Removed);

                xdlg.LoadStockDescription(stock.Description, stock.UnitOfMeasure);
                xdlg.LoadItemTrackingStatus();
                xdlg.ShowDialog();
            }
        }




        public static void ShowItemTrackingStatusByStockInventoryId(int? StockInventoryId)
        {
            Enterprise.Controls.Dialogs.xfrmItemTracking xdlg = new Enterprise.Controls.Dialogs.xfrmItemTracking();
            StockInventory invStock = StockInventory.GetByInventoryId((int)StockInventoryId);
            Stock stock = Stock.GetByStockId(invStock.StockId);
            xdlg.WhereClause = $"StockInventoryId={StockInventoryId} AND ItemStatusId<>{Convert.ToInt32(Globals.ItemStatus.Removed)}";
            xdlg.LoadStockDescription(stock.Description, stock.UnitOfMeasure);
            xdlg.LoadItemTrackingStatus();
            xdlg.ShowDialog();
        }

        public static void ShowItemTrackingStatusByStockMovementId(int? StockInventoryId, int StockMovementLedgerId, Session session)
        {
            Enterprise.Controls.Dialogs.xfrmItemTracking xdlg = new Enterprise.Controls.Dialogs.xfrmItemTracking();
            StockInventory invStock = StockInventory.GetByInventoryId((int)StockInventoryId, session);
            Stock stock = Stock.GetByStockId(invStock.StockId, session);
            xdlg.StockId = stock.StockId;
            xdlg.WhereClause = "StockMovementLedgerId=" + StockMovementLedgerId;
            xdlg.LoadStockDescription(stock.Description, stock.UnitOfMeasure);
            xdlg.LoadItemTrackingStatus();
            xdlg.ShowDialog();
        }

        public static void ShowItemTrackingStatusBySerialNumbers(int? StockInventoryId, string serialNumbers, string position = "M")
        {
            string[] sn = null;
            if (serialNumbers != null)
            {
                sn = serialNumbers.Split(',');

                Enterprise.Controls.Dialogs.xfrmItemTracking xfrm = null;
                bool isLoaded = false;
                foreach (Form frm in Application.OpenForms)
                {
                    xfrm = frm as Enterprise.Controls.Dialogs.xfrmItemTracking;
                    if (xfrm != null)
                    {
                        isLoaded = true;
                        xfrm.Invoke(new Action(delegate
                        {
                            xfrm.Activate();
                        }));
                    }
                }
                if (!isLoaded)
                {
                    try
                    {
                        Thread thread = new Thread(() =>
                        {
                            xfrm = new Enterprise.Controls.Dialogs.xfrmItemTracking();
                            // xfrm.Tag = this.Tag;

                            //  xfrm.WindowState = FormWindowState.Maximized;
                            // Enterprise.Controls.Dialogs.xfrmItemTracking xfrm = new Enterprise.Controls.Dialogs.xfrmItemTracking();
                            if (StockInventoryId != null)
                            {
                                StockInventory invStock = StockInventory.GetByInventoryId((int)StockInventoryId);
                                Stock stock = Stock.GetByStockId(invStock.StockId);

                                xfrm.StockId = stock.StockId;

                                xfrm.LoadStockDescription(stock.Description, stock.UnitOfMeasure);
                                xfrm.ShowHeader(IsShow: true);
                            }
                            else
                                xfrm.ShowHeader();
                            if (sn.Length > 1)
                            {
                                string sns = "";
                                for (int i = 0; i < sn.Length; i++)
                                {
                                    if (i == 0)
                                        sns += "'" + sn[i].Trim() + "'";
                                    else
                                        sns += ",'" + sn[i].Trim() + "'";
                                }
                                xfrm.WhereClause = " SerialNumber IN (" + sns + ")";
                            }
                            else
                            {
                                if (!serialNumbers.Contains("%"))
                                {
                                    if (position == "S")
                                        xfrm.WhereClause = " SerialNumber LIKE '%" + serialNumbers + "'";
                                    if (position == "M")
                                        xfrm.WhereClause = " SerialNumber LIKE '%" + serialNumbers + "%'";
                                    if (position == "E")
                                        xfrm.WhereClause = " SerialNumber LIKE '" + serialNumbers + "%'";
                                }
                                else
                                    xfrm.WhereClause = " SerialNumber LIKE '" + serialNumbers + "'";
                            }
                            xfrm.LoadItemTrackingStatus();
                            xfrm.ShowDialog();

                            // xfrm.ShowDialog();
                        });
                        thread.SetApartmentState(ApartmentState.STA);
                        thread.Name = "SerialNumberQuery";
                        // Program.threads.Add(thread);

                        thread.Start();

                    }
                    catch (Exception err)
                    {

                        MessageBox.Show(err.Message);
                    }

                }

            }
        }
        public static string GetSerialNumbers(Stock stock, string serialNumbers, int itemQty, out int itemCount, bool IsEdit = true, int? StockReceiptDetailId = null)
        {
            string value = "";
            itemCount = 0;
            Dialogs.xfrmSerialNumbers xdlg = new Dialogs.xfrmSerialNumbers(true);
            xdlg.IsEdit = IsEdit;
            xdlg.LoadItemCount(itemQty);
            xdlg.LoadStockDescription(stock.Description, stock.UnitOfMeasure);
            xdlg.LoadSerialNumbers(serialNumbers);
            xdlg.EnableFocus(IsEdit);
            xdlg.ShowDialog();
            if (xdlg.DialogResult == System.Windows.Forms.DialogResult.OK)
            {
                itemCount = xdlg.ItemCount;
                value = xdlg.SerialNumbers;
            }
            else
            {
                if (serialNumbers != null)
                    value = serialNumbers;
            }
            return value;
        }

        public static string GetSerialNumbersFromItemTracking(Stock stock, int StockInventoryId, string serialNumbers, out int itemCount, out decimal unitPrice, out decimal unitCost, out decimal freightCost, int? deliveryDetailId = null, int? stockIssuanceDetailId = null, int? stockReceiptDetailId = null, int? stockBeginningBalanceDetailId = null, int? salesDetailId = null, int? purchaseOrderDetailId = null, int? purchaseReturnDetailId = null, int? salesReturnDetailId = null, bool IsBegBal = false, bool IsEdit = false)
        {
            itemCount = 0;
            unitCost = 0;
            freightCost = 0;
            unitPrice = 0;

            Enterprise.Controls.Dialogs.xfrmItemTracking xdlg = new Enterprise.Controls.Dialogs.xfrmItemTracking(IsShowOKButton: true, IsEditMode: IsEdit);
            //xdlg.IsEdit = IsEdit;
            StockInventory invStock = StockInventory.GetByInventoryId((int)StockInventoryId);

            if (stock == null)
                stock = Stock.GetByStockId(invStock.StockId);

            if (invStock != null)
                unitPrice = invStock.RetailPrice;
            // Stock stock = Stock.GetByStockId(invStock.StockId);

            string strWhere2 = "";
            string strDRWhere = "";
            string strRRWhere = "";
            string strISWhere = "";
            string strSDWhere = "";


            if (deliveryDetailId == null && stockIssuanceDetailId == null && stockIssuanceDetailId == null && stockIssuanceDetailId == null && salesDetailId == null)
                strWhere2 = " AND DeliveryDetailId Is NULL AND SalesDetailId Is NULL";

            if (deliveryDetailId != null)
                strDRWhere = " AND DeliveryDetailId=" + deliveryDetailId.ToString();

            if (!IsBegBal)
            {
                if (stockReceiptDetailId != null)
                {
                    strRRWhere = " AND StockReceiptDetailId=" + stockReceiptDetailId.ToString();

                    strDRWhere = "";
                    string sns1 = null;
                    //if (row != null)
                    {
                        StockReceiptDetail stockReceiptDetail = StockReceiptDetail.GetByStockReceiptDetailId(Convert.ToInt32(stockReceiptDetailId));
                        if (stockReceiptDetail != null)
                            if (stockReceiptDetail.SerialNumbers != null)
                                sns1 = stockReceiptDetail.SerialNumbers.Trim();

                        if (sns1 != null)
                        {
                            string[] sn = null;
                            if (sns1 != null)
                            {
                                sn = sns1.Split(',');

                                if (sn.Length > 1)
                                {
                                    string sns = "";
                                    for (int i = 0; i < sn.Length; i++)
                                    {
                                        if (i == 0)
                                            sns += "'" + sn[i].Trim() + "'";
                                        else
                                            sns += ",'" + sn[i].Trim() + "'";
                                    }

                                    if (IsEdit)
                                        strRRWhere = " HostBranchId=" + Enterprise.Controls.Globals.DefaultBranch.BranchId.ToString() + " AND SerialNumber IN (" + sns + ")  ";
                                    else
                                        strRRWhere = " HostBranchId=" + Enterprise.Controls.Globals.DefaultBranch.BranchId.ToString() + " AND SerialNumber IN (" + sns + ")  AND ItemStatusId=" + Convert.ToInt32(Enterprise.Controls.Globals.ItemStatus.ForSale);

                                }
                                else
                                {
                                    if (IsEdit)
                                        strRRWhere = " HostBranchId = " + Enterprise.Controls.Globals.DefaultBranch.BranchId.ToString() + " AND SerialNumber LIKE '" + sns1 + "%' ";
                                    else
                                        strRRWhere = " HostBranchId = " + Enterprise.Controls.Globals.DefaultBranch.BranchId.ToString() + " AND SerialNumber LIKE '" + sns1 + "%' AND ItemStatusId=" + Convert.ToInt32(Enterprise.Controls.Globals.ItemStatus.ForSale);

                                }


                            }

                            // Enterprise.Controls.Globals.ShowItemTrackingStatusBySerialNumbers(StockInventoryId, sn);
                        }
                    }
                }
                else
                {
                    if (stockBeginningBalanceDetailId != null)
                    {
                        strRRWhere = " AND StockBeginningBalanceDetailId=" + stockBeginningBalanceDetailId.ToString();
                        strDRWhere = "";

                    }
                }
            }
            if (stockIssuanceDetailId != null)
                strISWhere = " AND StockIssuanceDetailId=" + stockIssuanceDetailId.ToString();

            if (salesDetailId != null)
            {
                strSDWhere = " AND SalesDetailId=" + salesDetailId.ToString();
                strDRWhere = "";
                strWhere2 = "";
            }

            if (purchaseOrderDetailId != null)
            {
                strWhere2 = $" AND PurchaseOrderDetailId={purchaseOrderDetailId}";
            }

            if (purchaseReturnDetailId != null)
            {
                strWhere2 = $" AND PurchaseReturnDetailId={purchaseReturnDetailId}";
            }

            if (salesReturnDetailId != null)
            {
                strWhere2 = $" AND SalesReturnDetailId={salesReturnDetailId}";
            }

            if (strRRWhere != string.Empty)
                xdlg.WhereClause = strRRWhere;
            else
                xdlg.WhereClause = "StockInventoryId=" + StockInventoryId + strWhere2 + strRRWhere + strDRWhere + strISWhere + strSDWhere;
            xdlg.LoadStockDescription(stock.Description, stock.UnitOfMeasure);
            xdlg.LoadItemTrackingStatus();
            xdlg.ShowDialog();

            if (xdlg.DialogResult == System.Windows.Forms.DialogResult.OK)
            {
                serialNumbers = xdlg.SerialNumbers;
                unitCost = xdlg.UnitCost > 0 ? xdlg.UnitCost : xdlg.AverageCost;
                itemCount = xdlg.ItemCount;
                freightCost = xdlg.FreightCost;
            }

            return serialNumbers;


        }


        public static string GetSerialNumbersFromStockReceipts(Stock stock, int StockInventoryId, string serialNumbers, out int itemCount, out decimal unitPrice, out decimal unitCost, out decimal freightCost, int? deliveryDetailId = null, int? stockIssuanceDetailId = null, int? stockReceiptDetailId = null, int? stockBeginningBalanceDetailId = null, bool IsBegBal = false)
        {
            itemCount = 0;
            unitCost = 0;
            freightCost = 0;
            unitPrice = 0;
            Enterprise.Controls.Dialogs.xfrmItemTracking xdlg = new Enterprise.Controls.Dialogs.xfrmItemTracking();
            StockInventory invStock = StockInventory.GetByInventoryId((int)StockInventoryId);
            if (stock == null)
                stock = Stock.GetByStockId(invStock.StockId);
            if (invStock != null)
                unitPrice = invStock.RetailPrice;
            // Stock stock = Stock.GetByStockId(invStock.StockId);
            string strWhere2 = "";
            string strDRWhere = "";
            string strRRWhere = "";
            string strISWhere = "";
            if (deliveryDetailId == null && stockIssuanceDetailId == null && stockIssuanceDetailId == null && stockIssuanceDetailId == null)
                strWhere2 = " AND DeliveryDetailId Is NULL ";

            if (deliveryDetailId != null)
                strDRWhere = " AND DeliveryDetailId=" + deliveryDetailId.ToString();
            if (!IsBegBal)
            {
                if (stockReceiptDetailId != null)
                {
                    strRRWhere = " AND StockReceiptDetailId=" + stockReceiptDetailId.ToString();
                    strDRWhere = "";
                }
            }
            else
            {
                if (stockBeginningBalanceDetailId != null)
                {
                    strRRWhere = " AND StockBeginningBalanceDetailId=" + stockBeginningBalanceDetailId.ToString();
                    strDRWhere = "";
                }
            }

            if (stockIssuanceDetailId != null)
                strISWhere = " AND StockIssuanceDetailId=" + stockIssuanceDetailId.ToString();

            xdlg.WhereClause = "StockInventoryId=" + StockInventoryId + strWhere2 + strRRWhere + strDRWhere + strISWhere;
            xdlg.LoadStockDescription(stock.Description, stock.UnitOfMeasure);
            xdlg.LoadItemTrackingStatus();
            xdlg.ShowDialog();

            if (xdlg.DialogResult == System.Windows.Forms.DialogResult.OK)
            {
                serialNumbers = xdlg.SerialNumbers;
                unitCost = xdlg.AverageCost;
                itemCount = xdlg.ItemCount;
                freightCost = xdlg.FreightCost;
            }

            return serialNumbers;


        }



        //Updte Tracking old code
        /*
  

        public static void UpdateItemTracking(Stock stock, StockInventory stockInventory, string serialNumbers, SalesHeader salesHeader, SalesDetail salesDetail, ItemStatus itemStatus, Session session = null, int? stockMovementLedgerId = null)
        {
            if (session == null)
                session = new Session();

            var items = ItemTracking.GetBySalesDetailId(salesDetail.SalesDetailId, session);
            bool hasItemsToRemove = false;
            string itemsToRemove = "";
            if (items.Count > 0)
                foreach (ItemTracking itm in items)
                {
                    var isExist = serialNumbers.Contains(itm.SerialNumber);

                    if (!isExist)
                    {
                        // itm.Delete();
                        itemsToRemove += (itemsToRemove != string.Empty ? "," : "") + itm.SerialNumber;
                        hasItemsToRemove = true;
                    }
                }


            if (hasItemsToRemove)
            {
                var deletedSerialNumber = itemsToRemove.Split(',');
                if (deletedSerialNumber.Length > 0)
                {
                    for (int i = 0; i < deletedSerialNumber.Length; i++)
                    {
                        Enterprise.Types.GeneratedTypes.XPO.ItemTracking itm = Types.GeneratedTypes.XPO.ItemTracking.GetByStockIdAndSerialNumber(stock.StockId, deletedSerialNumber[i].ToString().Trim(), session);

                        Branch sourceBranch = null;
                        if (itm.HostBranchId != null)
                            sourceBranch = Branch.GetByBranchId((int)itm.HostBranchId, session) as Branch;

                        Provider provider = null;
                        if (itm.ProviderId != null)
                            provider = Provider.GetByProviderId((int)itm.ProviderId, session);

                        Warehouse wareHouse = Warehouse.GetByWarehouseId((int)stockInventory.WarehouseId, session);
                        DocumentInfoView doc = DocumentInfoView.GetByDocumentId(salesHeader.DocumentId, session);

                        Enterprise.Types.GeneratedTypes.XPO.ItemTrackingLedger itmLedger = null;


                        if (itm.LastItemTrackingLedgerId > 0)
                            itmLedger = Types.GeneratedTypes.XPO.ItemTrackingLedger.GetByItemTrackingLedgerId(itm.LastItemTrackingLedgerId, session: session);

                        if (itmLedger == null)
                            itmLedger = new Types.GeneratedTypes.XPO.ItemTrackingLedger(session);

                        //itmLedger.ItemTrackingId.ItemTrackingId = itm.ItemTrackingId;
                        itmLedger.ItemTrackingId = itm;
                        itmLedger.TransactionDate = salesHeader.TransactionDate;
                        itmLedger.DocumentId = salesHeader.DocumentId;
                        itmLedger.TransactionLogId = (int)salesHeader.TransactionId; // Enterprise.Types.Generated.XPO.Enterprise.TransactionLog.GetByTransactionLogId((int)stockReceipt.TransactionId);

                        if (provider != null)
                            itmLedger.ItemTransactionDescription = "Removed during edit at " + wareHouse.Location.Trim() + ", " + salesHeader.TransactionDate.ToLongDateString() + " " + salesHeader.TransactionDate.ToShortTimeString() + " from " + provider.ProviderName.Trim() + " " + doc.DocNo;
                        if (sourceBranch != null)
                            itmLedger.ItemTransactionDescription = "Removed during edit at " + wareHouse.Location.Trim() + ", " + salesHeader.TransactionDate.ToLongDateString() + " " + salesHeader.TransactionDate.ToShortTimeString() + " from " + sourceBranch.BranchCode.Trim() + " " + doc.DocNo;
                        itmLedger.StockInventoryId = stockInventory.StockInventoryId;
                        itmLedger.ItemLocation = wareHouse.Location;
                        itmLedger.HostBranchId = salesHeader.HostBranchId;
                        itmLedger.Save();
                        //Save TrackingLedgerId to item track
                        itm.LastItemTrackingLedgerId = itmLedger.ItemTrackingLedgerId;
                        itm.ItemStatusId = ItemTrackingStatus.GetByStatusId(Convert.ToInt32(Enterprise.Controls.Globals.ItemStatus.ForSale), session);

                        itm.Save();

                        //   itm.Delete();


                    }
                }
            }

            if (serialNumbers != null)
            {
                string[] serialNumber;
                if (serialNumbers != string.Empty)
                {
                    serialNumber = serialNumbers.Split(',');
                    if (serialNumber.Length > 0)
                    {
                        for (int i = 0; i < serialNumber.Length; i++)
                        {
                            Enterprise.Types.GeneratedTypes.XPO.ItemTracking itm = Types.GeneratedTypes.XPO.ItemTracking.GetByStockIdAndSerialNumber(stockInventory.StockId, serialNumber[i].ToString().Trim(), session);

                            if (itm != null)
                            {
                                itm.SalesDetailId = salesDetail.SalesDetailId;
                                itm.CustomerId = salesHeader.CustomerId;
                                itm.UnitPrice = salesDetail.UnitPrice;
                                itm.ItemStatusId = ItemTrackingStatus.GetByStatusId(Convert.ToInt32(Enterprise.Controls.Globals.ItemStatus.Sold), session);
                 
                                if (stockMovementLedgerId != null)
                                    itm.StockMovementLedgerId = stockMovementLedgerId;
                                else
                                    itm.StockMovementLedgerId = stockInventory.LastStockMovementId;

                                itm.LoggedPersonnelId = Enterprise.Controls.Globals.LoggedPersonnel.PersonnelId;
                                itm.Save();

                                Customer customer = Customer.GetByCustomerId((int)itm.CustomerId, session);
                                Warehouse wareHouse = Warehouse.GetByWarehouseId((int)stockInventory.WarehouseId, session);

                                Enterprise.Types.GeneratedTypes.XPO.ItemTrackingLedger itmLedger = new Types.GeneratedTypes.XPO.ItemTrackingLedger(session);

                                itmLedger.ItemTrackingId = itm;
                                itmLedger.TransactionDate = salesHeader.TransactionDate;
                                itmLedger.DocumentId = salesHeader.DocumentId;
                                itmLedger.HostBranchId = salesHeader.HostBranchId;
                                var doc = DocumentInfoView.GetByDocumentId(salesHeader.DocumentId);
                                itmLedger.TransactionLogId = (int)salesHeader.TransactionId; // Enterprise.Types.Generated.XPO.Enterprise.TransactionLog.GetByTransactionLogId((int)stockReceipt.TransactionId);
                                itmLedger.ItemTransactionDescription = "Sold to " + customer.CustomerName.Trim() + ", " + salesHeader.TransactionDate.ToLongDateString() + " " + salesHeader.TransactionDate.ToShortTimeString() + " sold by " + Branch.GetByBranchId((int)salesHeader.HostBranchId).BranchCode + " " + doc.DocNo;
                                itmLedger.StockInventoryId = stockInventory.StockInventoryId;
                                itmLedger.ItemLocation = customer.CustomerName;
                                itmLedger.Save();
                                itmLedger.Reload();
                                //Save TrackingLedgerId to item track
                                itm.LastItemTrackingLedgerId = itmLedger.ItemTrackingLedgerId;
                                itm.Save();
                                itm.Reload();
                            }
                        }
                    }
                }
            }

        }
        */


        /*
        public static void UpdateItemTracking(Stock stock, StockInventory stockInventory, string serialNumbers, StockConversion StockConversion, StockConversionOutDetail StockConversionOutDetail, ItemStatus itemStatus, DataRowView MergeIntoStockRow, Session session = null, int? stockMovementLedgerId = null)
        {
            if (session == null)
                session = new Session();

            var items = ItemTracking.GetByStockConversionOutDetailId(StockConversionOutDetail.StockConversionOutDetailId, session);
            bool hasItemsToRemove = false;
            string itemsToRemove = "";
            if (items.Count > 0)
                foreach (ItemTracking itm in items)
                {
                    var isExist = serialNumbers.Contains(itm.SerialNumber);

                    if (!isExist)
                    {
                        // itm.Delete();
                        itemsToRemove += (itemsToRemove != string.Empty ? "," : "") + itm.SerialNumber;
                        hasItemsToRemove = true;
                    }
                }


            if (hasItemsToRemove)
            {
                var deletedSerialNumber = itemsToRemove.Split(',');
                if (deletedSerialNumber.Length > 0)
                {
                    for (int i = 0; i < deletedSerialNumber.Length; i++)
                    {
                        Enterprise.Types.GeneratedTypes.XPO.ItemTracking itm = Types.GeneratedTypes.XPO.ItemTracking.GetByStockIdAndSerialNumber(stock.StockId, deletedSerialNumber[i].ToString().Trim(), session);

                        Branch sourceBranch = null;
                        if (itm.HostBranchId != null)
                            sourceBranch = Branch.GetByBranchId((int)itm.HostBranchId, session) as Branch;

                        Provider provider = null;
                        if (itm.ProviderId != null)
                            provider = Provider.GetByProviderId((int)itm.ProviderId, session);

                        Warehouse wareHouse = Warehouse.GetByWarehouseId((int)stockInventory.WarehouseId, session);
                        DocumentInfoView doc = DocumentInfoView.GetByDocumentId(StockConversion.DocumentId, session);

                        Enterprise.Types.GeneratedTypes.XPO.ItemTrackingLedger itmLedger = null;


                        if (itm.LastItemTrackingLedgerId > 0)
                            itmLedger = Types.GeneratedTypes.XPO.ItemTrackingLedger.GetByItemTrackingLedgerId(itm.LastItemTrackingLedgerId, session: session);

                        if (itmLedger == null)
                            itmLedger = new Types.GeneratedTypes.XPO.ItemTrackingLedger(session);

                        //itmLedger.ItemTrackingId.ItemTrackingId = itm.ItemTrackingId;
                        itmLedger.ItemTrackingId = itm;
                        itmLedger.TransactionDate = StockConversion.TransactionDate;
                        itmLedger.DocumentId = StockConversion.DocumentId;
                        itmLedger.TransactionLogId = (int)StockConversion.TransactionId; // Enterprise.Types.Generated.XPO.Enterprise.TransactionLog.GetByTransactionLogId((int)stockReceipt.TransactionId);

                        if (provider != null)
                            itmLedger.ItemTransactionDescription = "Removed during stock conversion edit at " + wareHouse.Location.Trim() + ", " + StockConversion.TransactionDate.ToLongDateString() + " " + StockConversion.TransactionDate.ToShortTimeString() + " from " + provider.ProviderName.Trim() + " " + doc.DocNo;
                        if (sourceBranch != null)
                            itmLedger.ItemTransactionDescription = "Removed during stock conversion edit at " + wareHouse.Location.Trim() + ", " + StockConversion.TransactionDate.ToLongDateString() + " " + StockConversion.TransactionDate.ToShortTimeString() + " from " + sourceBranch.BranchCode.Trim() + " " + doc.DocNo;
                        itmLedger.StockInventoryId = stockInventory.StockInventoryId;
                        itmLedger.ItemLocation = wareHouse.Location;
                        itmLedger.HostBranchId = StockConversion.HostBranchId;
                        itmLedger.Save();
                        //Save TrackingLedgerId to item track
                        itm.LastItemTrackingLedgerId = itmLedger.ItemTrackingLedgerId;
                        itm.ItemStatusId = ItemTrackingStatus.GetByStatusId(Convert.ToInt32(Enterprise.Controls.Globals.ItemStatus.ExtractedFrom), session);

                        itm.Save();

                        //   itm.Delete();


                    }
                }
            }

            if (serialNumbers != null)
            {
                string[] serialNumber;
                if (serialNumbers != string.Empty)
                {
                    serialNumber = serialNumbers.Split(',');
                    if (serialNumber.Length > 0)
                    {
                        for (int i = 0; i < serialNumber.Length; i++)
                        {
                            Enterprise.Types.GeneratedTypes.XPO.ItemTracking itm = Types.GeneratedTypes.XPO.ItemTracking.GetByStockIdAndSerialNumber(stockInventory.StockId, serialNumber[i].ToString().Trim(), session);

                            if (itm != null)
                            {
                                itm.StockConversionOutDetailId = StockConversionOutDetail.StockConversionOutDetailId;
                                // itm.CustomerId = StockConversion.CustomerId;
                                itm.UnitPrice = StockConversionOutDetail.UnitPrice;
                                itm.ItemStatusId = ItemTrackingStatus.GetByStatusId(Convert.ToInt32(Enterprise.Controls.Globals.ItemStatus.MergedInto), session);
                                if (stockMovementLedgerId != null)
                                    itm.StockMovementLedgerId = stockMovementLedgerId;
                                else
                                    itm.StockMovementLedgerId = stockInventory.LastStockMovementId;

                                itm.LoggedPersonnelId = Enterprise.Controls.Globals.LoggedPersonnel.PersonnelId;
                                itm.Save();
                                Customer customer = null;
                                if (itm.CustomerId != null)
                                    customer = Customer.GetByCustomerId((int)itm.CustomerId, session);
                                Warehouse wareHouse = Warehouse.GetByWarehouseId((int)stockInventory.WarehouseId, session);

                                Stock mergeStock = Stock.GetByStockId(Convert.ToInt32(MergeIntoStockRow["StockId"]), session: session);
                                string mergeSN = string.Empty;
                                if (!Convert.IsDBNull(MergeIntoStockRow["SerialNumbers"]))
                                    mergeSN = Convert.ToString(MergeIntoStockRow["SerialNumbers"]);

                                Enterprise.Types.GeneratedTypes.XPO.ItemTrackingLedger itmLedger = new Types.GeneratedTypes.XPO.ItemTrackingLedger(session);

                                itmLedger.ItemTrackingId = itm;
                                itmLedger.TransactionDate = StockConversion.TransactionDate;
                                itmLedger.DocumentId = StockConversion.DocumentId;
                                itmLedger.HostBranchId = StockConversion.HostBranchId;
                                var doc = DocumentInfoView.GetByDocumentId(StockConversion.DocumentId);
                                itmLedger.TransactionLogId = (int)StockConversion.TransactionId; // Enterprise.Types.Generated.XPO.Enterprise.TransactionLog.GetByTransactionLogId((int)stockReceipt.TransactionId);
                                itmLedger.ItemTransactionDescription = "Merged Into Inventory#: " + Convert.ToString(stockInventory.StockInventoryId) + ", " + mergeStock.Description.Trim() + (!string.IsNullOrEmpty(mergeSN) ? "SN: " + mergeSN : "") + ", " + StockConversion.TransactionDate.ToLongDateString() + " " + StockConversion.TransactionDate.ToShortTimeString() + " by " + Branch.GetByBranchId((int)StockConversion.HostBranchId).BranchCode + " " + doc.DocNo;
                                itmLedger.StockInventoryId = stockInventory.StockInventoryId;
                                itmLedger.ItemLocation = "Inventoy#: " + Convert.ToString(stockInventory.StockInventoryId) + ", " + mergeStock.Description.Trim() + (!string.IsNullOrEmpty(mergeSN) ? "SN: " + mergeSN : "");
                                itmLedger.Save();
                                itmLedger.Reload();
                                //Save TrackingLedgerId to item track
                                itm.LastItemTrackingLedgerId = itmLedger.ItemTrackingLedgerId;
                                itm.Save();
                                itm.Reload();
                            }
                        }
                    }
                }
            }
        }

     

        public static void UpdateItemTracking(Stock stock, StockInventory stockInventory, string serialNumbers, JobOrder jobOrder, JobOrderDetail jobOrderDetail, ItemStatus itemStatus, Session session = null, int? stockMovementLedgerId = null)
        {
            if (session == null)
                session = new Session();

            var items = ItemTracking.GetBySalesDetailId(jobOrderDetail.JobOrderDetailId, session);
            bool hasItemsToRemove = false;
            string itemsToRemove = "";
            if (items.Count > 0)
                foreach (ItemTracking itm in items)
                {
                    var isExist = serialNumbers.Contains(itm.SerialNumber);

                    if (!isExist)
                    {
                        // itm.Delete();
                        itemsToRemove += (itemsToRemove != string.Empty ? "," : "") + itm.SerialNumber;
                        hasItemsToRemove = true;
                    }
                }


            if (hasItemsToRemove)
            {
                var deletedSerialNumber = itemsToRemove.Split(',');
                if (deletedSerialNumber.Length > 0)
                {
                    for (int i = 0; i < deletedSerialNumber.Length; i++)
                    {
                        Enterprise.Types.GeneratedTypes.XPO.ItemTracking itm = Types.GeneratedTypes.XPO.ItemTracking.GetByStockIdAndSerialNumber(stock.StockId, deletedSerialNumber[i].ToString().Trim(), session);

                        Branch sourceBranch = null;
                        if (itm.HostBranchId != null)
                            sourceBranch = Branch.GetByBranchId((int)itm.HostBranchId, session) as Branch;

                        Provider provider = null;
                        if (itm.ProviderId != null)
                            provider = Provider.GetByProviderId((int)itm.ProviderId, session);

                        Warehouse wareHouse = Warehouse.GetByWarehouseId((int)stockInventory.WarehouseId, session);
                        DocumentInfoView doc = DocumentInfoView.GetByDocumentId(jobOrder.DocumentId, session);

                        Enterprise.Types.GeneratedTypes.XPO.ItemTrackingLedger itmLedger = null;


                        if (itm.LastItemTrackingLedgerId > 0)
                            itmLedger = Types.GeneratedTypes.XPO.ItemTrackingLedger.GetByItemTrackingLedgerId(itm.LastItemTrackingLedgerId, session: session);

                        if (itmLedger == null)
                            itmLedger = new Types.GeneratedTypes.XPO.ItemTrackingLedger(session);

                        //itmLedger.ItemTrackingId.ItemTrackingId = itm.ItemTrackingId;
                        itmLedger.ItemTrackingId = itm;
                        itmLedger.TransactionDate = jobOrder.TransactionDate;
                        itmLedger.DocumentId = jobOrder.DocumentId;
                        itmLedger.TransactionLogId = (int)jobOrder.TransactionId; // Enterprise.Types.Generated.XPO.Enterprise.TransactionLog.GetByTransactionLogId((int)stockReceipt.TransactionId);

                        if (provider != null)
                            itmLedger.ItemTransactionDescription = "Removed during edit at " + wareHouse.Location.Trim() + ", " + jobOrder.TransactionDate.ToLongDateString() + " " + jobOrder.TransactionDate.ToShortTimeString() + " from " + provider.ProviderName.Trim() + " " + doc.DocNo;
                        if (sourceBranch != null)
                            itmLedger.ItemTransactionDescription = "Removed during edit at " + wareHouse.Location.Trim() + ", " + jobOrder.TransactionDate.ToLongDateString() + " " + jobOrder.TransactionDate.ToShortTimeString() + " from " + sourceBranch.BranchCode.Trim() + " " + doc.DocNo;
                        itmLedger.StockInventoryId = stockInventory.StockInventoryId;
                        itmLedger.ItemLocation = wareHouse.Location;
                        itmLedger.HostBranchId = jobOrder.HostBranchId;
                        itmLedger.Save();
                        //Save TrackingLedgerId to item track
                        itm.LastItemTrackingLedgerId = itmLedger.ItemTrackingLedgerId;
                        itm.ItemStatusId = ItemTrackingStatus.GetByStatusId(Convert.ToInt32(Enterprise.Controls.Globals.ItemStatus.ForSale), session);

                        itm.Save();

                        //   itm.Delete();


                    }
                }
            }

            if (serialNumbers != null)
            {
                string[] serialNumber;
                if (serialNumbers != string.Empty)
                {
                    serialNumber = serialNumbers.Split(',');
                    if (serialNumber.Length > 0)
                    {
                        for (int i = 0; i < serialNumber.Length; i++)
                        {
                            Enterprise.Types.GeneratedTypes.XPO.ItemTracking itm = Types.GeneratedTypes.XPO.ItemTracking.GetByStockIdAndSerialNumber(stockInventory.StockId, serialNumber[i].ToString().Trim(), session);

                            if (itm != null)
                            {
                                itm.JobOrderDetailId = jobOrderDetail.JobOrderDetailId;
                                itm.CustomerId = jobOrder.CustomerId;
                                itm.UnitPrice = jobOrderDetail.UnitPrice;
                                itm.ItemStatusId = ItemTrackingStatus.GetByStatusId(Convert.ToInt32(Enterprise.Controls.Globals.ItemStatus.Sold), session);
                                if (stockMovementLedgerId != null)
                                    itm.StockMovementLedgerId = stockMovementLedgerId;
                                else
                                    itm.StockMovementLedgerId = stockInventory.LastStockMovementId;

                                itm.LoggedPersonnelId = Enterprise.Controls.Globals.LoggedPersonnel.PersonnelId;
                                itm.Save();

                                Customer customer = Customer.GetByCustomerId((int)itm.CustomerId, session);
                                Warehouse wareHouse = Warehouse.GetByWarehouseId((int)stockInventory.WarehouseId, session);

                                Enterprise.Types.GeneratedTypes.XPO.ItemTrackingLedger itmLedger = new Types.GeneratedTypes.XPO.ItemTrackingLedger(session);

                                itmLedger.ItemTrackingId = itm;
                                itmLedger.TransactionDate = jobOrder.TransactionDate;
                                itmLedger.DocumentId = jobOrder.DocumentId;
                                itmLedger.HostBranchId = jobOrder.HostBranchId;
                                var doc = DocumentInfoView.GetByDocumentId(jobOrder.DocumentId);
                                itmLedger.TransactionLogId = (int)jobOrder.TransactionId; // Enterprise.Types.Generated.XPO.Enterprise.TransactionLog.GetByTransactionLogId((int)stockReceipt.TransactionId);
                                itmLedger.ItemTransactionDescription = "Sold to " + customer.CustomerName.Trim() + ", " + jobOrder.TransactionDate.ToLongDateString() + " " + jobOrder.TransactionDate.ToShortTimeString() + " sold by " + Branch.GetByBranchId((int)jobOrder.HostBranchId).BranchCode + " " + doc.DocNo;
                                itmLedger.StockInventoryId = stockInventory.StockInventoryId;
                                itmLedger.ItemLocation = customer.CustomerName;
                                itmLedger.Save();
                                itmLedger.Reload();
                                //Save TrackingLedgerId to item track
                                itm.LastItemTrackingLedgerId = itmLedger.ItemTrackingLedgerId;
                                itm.Save();
                                itm.Reload();
                            }
                        }
                    }
                }
            }

        }

        public static void UpdateItemTracking(Stock stock, StockInventory stockInventory, string serialNumbers, Delivery deliveryHeader, DeliveryDetail deliveryDetail, ItemStatus itemStatus, Session session = null, bool IsEdit = false)
        {
            if (session == null)
                session = new Session();

            var items = ItemTracking.GetByDeliveryDetailId(deliveryDetail.DeliveryDetailId, session);

            bool hasItemsToRemove = false;
            string itemsToRemove = "";

            if (items.Count > 0)
                foreach (ItemTracking itm in items)
                {
                    var isExist = serialNumbers.Contains(itm.SerialNumber);

                    if (!isExist)
                    {
                        // itm.Delete();
                        itemsToRemove += (itemsToRemove != string.Empty ? "," : "") + itm.SerialNumber;
                        hasItemsToRemove = true;
                    }
                }

            if (hasItemsToRemove)
            {
                var deletedSerialNumber = itemsToRemove.Split(',');
                if (deletedSerialNumber.Length > 0)
                {
                    for (int i = 0; i < deletedSerialNumber.Length; i++)
                    {

                        Enterprise.Types.GeneratedTypes.XPO.ItemTracking itm = Types.GeneratedTypes.XPO.ItemTracking.GetByStockIdAndSerialNumber(stock.StockId, deletedSerialNumber[i].ToString().Trim(), session);

                        Branch sourceBranch = null;
                        if (itm.HostBranchId != null)
                            sourceBranch = Branch.GetByBranchId((int)itm.HostBranchId, session) as Branch;

                        Provider provider = null;
                        if (itm.ProviderId != null)
                            provider = Provider.GetByProviderId((int)itm.ProviderId, session);

                        Warehouse wareHouse = Warehouse.GetByWarehouseId((int)stockInventory.WarehouseId, session);
                        DocumentInfoView doc = DocumentInfoView.GetByDocumentId(deliveryHeader.DocumentId, session);

                        Enterprise.Types.GeneratedTypes.XPO.ItemTrackingLedger itmLedger = null;


                        if (itm.LastItemTrackingLedgerId > 0)
                            itmLedger = Types.GeneratedTypes.XPO.ItemTrackingLedger.GetByItemTrackingLedgerId(itm.LastItemTrackingLedgerId, session: session);

                        if (itmLedger == null)
                            itmLedger = new Types.GeneratedTypes.XPO.ItemTrackingLedger(session);

                        //itmLedger.ItemTrackingId.ItemTrackingId = itm.ItemTrackingId;
                        itmLedger.ItemTrackingId = itm;
                        itmLedger.TransactionDate = deliveryHeader.DeliveryDate;
                        itmLedger.DocumentId = deliveryHeader.DocumentId;
                        itmLedger.TransactionLogId = (int)deliveryHeader.TransactionId; // Enterprise.Types.Generated.XPO.Enterprise.TransactionLog.GetByTransactionLogId((int)stockReceipt.TransactionId);

                        if (provider != null)
                            itmLedger.ItemTransactionDescription = "Removed during edit at " + wareHouse.Location.Trim() + ", " + deliveryHeader.DeliveryDate.ToLongDateString() + " " + deliveryHeader.DeliveryDate.ToShortTimeString() + " from " + provider.ProviderName.Trim() + " " + doc.DocNo;
                        if (sourceBranch != null)
                            itmLedger.ItemTransactionDescription = "Removed during edit at " + wareHouse.Location.Trim() + ", " + deliveryHeader.DeliveryDate.ToLongDateString() + " " + deliveryHeader.DeliveryDate.ToShortTimeString() + " from " + sourceBranch.BranchCode.Trim() + " " + doc.DocNo;

                        itmLedger.HostBranchId = deliveryHeader.HostBranchId;
                        itmLedger.StockInventoryId = stockInventory.StockInventoryId;
                        itmLedger.DeliveryDetailId = deliveryDetail.DeliveryDetailId;
                        itmLedger.Save();
                        //Save TrackingLedgerId to item track
                        itm.LastItemTrackingLedgerId = itmLedger.ItemTrackingLedgerId;
                        itm.ItemStatusId = ItemTrackingStatus.GetByStatusId(Convert.ToInt32(Enterprise.Controls.Globals.ItemStatus.ForSale), session);

                        itm.Save();

                        //   itm.Delete();


                    }

                    // session.PurgeDeletedObjects();
                }
            }

            if (serialNumbers != null)
            {
                string[] serialNumber;
                string itemLocation = "";
                if (serialNumbers != string.Empty)
                {
                    serialNumber = serialNumbers.Split(',');
                    if (serialNumber.Length > 0)
                    {
                        for (int i = 0; i < serialNumber.Length; i++)
                        {
                            Enterprise.Types.GeneratedTypes.XPO.ItemTracking itm = Types.GeneratedTypes.XPO.ItemTracking.GetByStockIdAndSerialNumber(stockInventory.StockId, serialNumber[i].ToString().Trim(), session);
                            if (itm != null)
                            {
                                string Desc = "";
                                if (!deliveryDetail.IsItemCancelled)
                                {
                                    itm.DeliveryDetailId = deliveryDetail.DeliveryDetailId;
                                    itm.CustomerId = deliveryHeader.CustomerId;
                                    itm.ProviderId = deliveryHeader.ProviderId;
                                    itm.SubsidiaryAccountId = deliveryHeader.SubsidiaryAccountId;
                                    itm.HostBranchId = Enterprise.Controls.Globals.DefaultBranch.BranchId;
                                    itm.BranchId = deliveryHeader.BranchId;
                                    itm.ClientId = deliveryHeader.ClientId;
                                    itm.MemberId = deliveryHeader.MemberId;
                                    itm.ContactId = deliveryHeader.ContactId;
                                    itm.PersonnelId = deliveryHeader.PersonnelId;

                                    itm.UnitPrice = deliveryDetail.UnitPrice;
                                    itm.ItemStatusId = ItemTrackingStatus.GetByStatusId((int)itemStatus, itm.Session);
                                    itm.StockMovementLedgerId = stockInventory.LastStockMovementId;
                                    itm.LoggedPersonnelId = Enterprise.Controls.Globals.LoggedPersonnel.PersonnelId;
                                    Desc = "";
                                    var doc = DocumentInfoView.GetByDocumentId(deliveryHeader.DocumentId);
                                    Customer customer;

                                    if (itm.CustomerId != null)
                                        if (itm.CustomerId > 0)
                                        {
                                            customer = Customer.GetByCustomerId((int)itm.CustomerId, session);
                                            //itm.ItemStatusId.ItemStatusId = (int)Enterprise.Controls.Globals.ItemStatus.Sold;
                                            Desc = "Delivered to " + customer.CustomerName.Trim() + ", " + deliveryHeader.DeliveryDate.ToLongDateString() + " " + deliveryHeader.DeliveryDate.ToShortTimeString() + " by " + doc.DocNo;
                                            itm.EntityName = customer.CustomerName;
                                            itemLocation = "Customer";
                                        }

                                    Branch branch;
                                    if (itm.BranchId != null)
                                        if (itm.BranchId > 0)
                                        {
                                            branch = Branch.GetByBranchId((int)itm.BranchId);
                                            //itm.ItemStatusId.ItemStatusId = (int)Enterprise.Controls.Globals.ItemStatus.Transferred;
                                            Desc = "Delivered to " + branch.BranchCode.Trim() + ", " + deliveryHeader.DeliveryDate.ToLongDateString() + " " + deliveryHeader.DeliveryDate.ToShortTimeString() + " by " + doc.DocNo;
                                            itm.EntityName = branch.BranchCode;
                                            itemLocation = "In-Transit";
                                        }

                                    Personnel personnel;
                                    if (itm.PersonnelId != null)
                                        if (itm.PersonnelId > 0)
                                        {
                                            personnel = Personnel.GetByPersonnelId((int)itm.PersonnelId);
                                            //itm.ItemStatusId.ItemStatusId = (int)Enterprise.Controls.Globals.ItemStatus.IssuedToPersonnel;
                                            Desc = "Issued/Assigned/Sold to " + personnel.FullNameWithLastNameFirstFullMiddle().Trim() + ", " + deliveryHeader.DeliveryDate.ToLongDateString() + " " + deliveryHeader.DeliveryDate.ToShortTimeString() + " by " + doc.DocNo;
                                            itm.EntityName = personnel.FullNameWithMiddleInitial();
                                            itemLocation = "Personnel";
                                        }

                                    Contact Contact;
                                    if (itm.ContactId != null)
                                        if (itm.ContactId > 0)
                                        {
                                            Contact = Contact.GetByContactId((int)itm.ContactId);
                                            // itm.ItemStatusId.ItemStatusId = (int)Enterprise.Controls.Globals.ItemStatus.Sold;
                                            Desc = "Issued/Sold to " + Contact.FullNameWithLastNameFirstFullMiddle().Trim() + ", " + deliveryHeader.DeliveryDate.ToLongDateString() + " " + deliveryHeader.DeliveryDate.ToShortTimeString() + " by " + doc.DocNo;
                                            itm.EntityName = Contact.ContactName;
                                            itemLocation = itm.EntityName;
                                        }
                                    Client Client;
                                    if (itm.ClientId != null)
                                        if (itm.ClientId > 0)
                                        {
                                            Client = Client.GetByClientId((int)itm.ClientId);
                                            // itm.ItemStatusId.ItemStatusId = (int)Enterprise.Controls.Globals.ItemStatus.Sold;
                                            Desc = "Issued/Sold to " + Client.FullNameWithLastNameFirstFullMiddle().Trim() + ", " + deliveryHeader.DeliveryDate.ToLongDateString() + " " + deliveryHeader.DeliveryDate.ToShortTimeString() + " by " + doc.DocNo;
                                            itm.EntityName = Client.ClientName;
                                            itemLocation = itm.EntityName;
                                        }

                                    Member Member;
                                    if (itm.MemberId != null)
                                        if (itm.MemberId > 0)
                                        {
                                            Member = Member.GetByMemberId((int)itm.MemberId);
                                            // itm.ItemStatusId.ItemStatusId = (int)Enterprise.Controls.Globals.ItemStatus.Sold;
                                            Desc = "Issued/Sold to " + Member.FullNameWithLastNameFirstFullMiddle().Trim() + ", " + deliveryHeader.DeliveryDate.ToLongDateString() + " " + deliveryHeader.DeliveryDate.ToShortTimeString() + " by " + doc.DocNo;
                                            itm.EntityName = Member.MemberName;
                                            itemLocation = itm.EntityName;
                                        }

                                    Provider Provider;
                                    if (itm.ProviderId != null)
                                        if (itm.ProviderId > 0)
                                        {
                                            Provider = Provider.GetByProviderId((int)itm.ProviderId);
                                            //itm.ItemStatusId.ItemStatusId = (int)Enterprise.Controls.Globals.ItemStatus.ReturnedToSupplier;
                                            Desc = "Delivered/Returned to " + Provider.ProviderName.Trim() + ", " + deliveryHeader.DeliveryDate.ToLongDateString() + " " + deliveryHeader.DeliveryDate.ToShortTimeString() + " by " + doc.DocNo;
                                            itm.EntityName = Provider.ProviderName;
                                            itemLocation = "Supplier";
                                        }

                                    SubsidiaryAccount subsidiary;
                                    if (itm.SubsidiaryAccountId != null)
                                        if (itm.SubsidiaryAccountId > 0)
                                        {
                                            subsidiary = SubsidiaryAccount.GetBySubsidiaryAccountId((int)itm.SubsidiaryAccountId, session);
                                            //itm.ItemStatusId.ItemStatusId = (int)Enterprise.Controls.Globals.ItemStatus.Sold;
                                            Desc = "Delivered to " + subsidiary.AccountName.Trim() + ", " + deliveryHeader.DeliveryDate.ToLongDateString() + " " + deliveryHeader.DeliveryDate.ToShortTimeString() + " by " + doc.DocNo;
                                            itm.EntityName = subsidiary.AccountName;
                                            itemLocation = "Subsidiary";
                                        }

                                    itm.Save();
                                }
                                else
                                {
                                    itm.DeliveryDetailId = null;
                                    itm.CustomerId = deliveryHeader.CustomerId;
                                    itm.ProviderId = deliveryHeader.ProviderId;
                                    itm.HostBranchId = Enterprise.Controls.Globals.DefaultBranch.BranchId;
                                    itm.BranchId = deliveryHeader.BranchId;
                                    itm.ClientId = deliveryHeader.ClientId;
                                    itm.MemberId = deliveryHeader.MemberId;
                                    itm.ContactId = deliveryHeader.ContactId;
                                    itm.PersonnelId = deliveryHeader.PersonnelId;
                                    itm.SubsidiaryAccountId = deliveryHeader.SubsidiaryAccountId;


                                    itm.UnitPrice = deliveryDetail.UnitPrice;
                                    itm.ItemStatusId = ItemTrackingStatus.GetByStatusId((int)itemStatus, itm.Session);
                                    itm.StockMovementLedgerId = stockInventory.LastStockMovementId;
                                    itm.LoggedPersonnelId = Enterprise.Controls.Globals.LoggedPersonnel.PersonnelId;
                                    Desc = "";
                                    var doc = DocumentInfoView.GetByDocumentId(deliveryHeader.DocumentId);
                                    Customer customer;

                                    if (itm.CustomerId != null)
                                        if (itm.CustomerId > 0)
                                        {
                                            customer = Customer.GetByCustomerId((int)itm.CustomerId, session);
                                            //itm.ItemStatusId.ItemStatusId = (int)Enterprise.Controls.Globals.ItemStatus.ForSale;
                                            Desc = "Cancel Delivery to " + customer.CustomerName.Trim() + ", " + deliveryHeader.DeliveryDate.ToLongDateString() + " " + deliveryHeader.DeliveryDate.ToShortTimeString() + " by " + doc.DocNo;
                                        }

                                    Branch branch;
                                    if (itm.BranchId != null)
                                        if (itm.BranchId > 0)
                                        {
                                            branch = Branch.GetByBranchId((int)itm.BranchId);
                                            //itm.ItemStatusId.ItemStatusId = (int)Enterprise.Controls.Globals.ItemStatus.ForSale;
                                            Desc = "Cancel Delivery to " + branch.BranchCode.Trim() + ", " + deliveryHeader.DeliveryDate.ToLongDateString() + " " + deliveryHeader.DeliveryDate.ToShortTimeString() + " by " + doc.DocNo;
                                        }

                                    Personnel personnel;
                                    if (itm.PersonnelId != null)
                                        if (itm.PersonnelId > 0)
                                        {
                                            personnel = Personnel.GetByPersonnelId((int)itm.PersonnelId);
                                            //itm.ItemStatusId.ItemStatusId = (int)Enterprise.Controls.Globals.ItemStatus.IssuedToPersonnel;
                                            Desc = " Cancel Issue/Assign/Sale to " + personnel.FullNameWithLastNameFirstFullMiddle().Trim() + ", " + deliveryHeader.DeliveryDate.ToLongDateString() + " " + deliveryHeader.DeliveryDate.ToShortTimeString() + " by " + doc.DocNo;
                                            itm.EntityName = personnel.FullNameWithMiddleInitial();
                                            //itemLocation = "Personnel";
                                        }

                                    Contact Contact;
                                    if (itm.ContactId != null)
                                        if (itm.ContactId > 0)
                                        {
                                            Contact = Contact.GetByContactId((int)itm.ContactId);
                                            // itm.ItemStatusId.ItemStatusId = (int)Enterprise.Controls.Globals.ItemStatus.Sold;
                                            Desc = "Cancel Issue/Sale to " + Contact.FullNameWithLastNameFirstFullMiddle().Trim() + ", " + deliveryHeader.DeliveryDate.ToLongDateString() + " " + deliveryHeader.DeliveryDate.ToShortTimeString() + " by " + doc.DocNo;
                                            itm.EntityName = Contact.ContactName;
                                            //itemLocation = itm.EntityName;
                                        }
                                    Client Client;
                                    if (itm.ClientId != null)
                                        if (itm.ClientId > 0)
                                        {
                                            Client = Client.GetByClientId((int)itm.ClientId);
                                            // itm.ItemStatusId.ItemStatusId = (int)Enterprise.Controls.Globals.ItemStatus.Sold;
                                            Desc = "Cancel Issue/Sale to " + Client.FullNameWithLastNameFirstFullMiddle().Trim() + ", " + deliveryHeader.DeliveryDate.ToLongDateString() + " " + deliveryHeader.DeliveryDate.ToShortTimeString() + " by " + doc.DocNo;
                                            itm.EntityName = Client.ClientName;
                                            //itemLocation = itm.EntityName;
                                        }

                                    Member Member;
                                    if (itm.MemberId != null)
                                        if (itm.MemberId > 0)
                                        {
                                            Member = Member.GetByMemberId((int)itm.MemberId);
                                            // itm.ItemStatusId.ItemStatusId = (int)Enterprise.Controls.Globals.ItemStatus.Sold;
                                            Desc = "Cancel Issue/Sale to " + Member.FullNameWithLastNameFirstFullMiddle().Trim() + ", " + deliveryHeader.DeliveryDate.ToLongDateString() + " " + deliveryHeader.DeliveryDate.ToShortTimeString() + " by " + doc.DocNo;
                                            itm.EntityName = Member.MemberName;
                                            //itemLocation = itm.EntityName;
                                        }

                                    Provider Provider;
                                    if (itm.ProviderId != null)
                                        if (itm.ProviderId > 0)
                                        {
                                            Provider = Provider.GetByProviderId((int)itm.ProviderId);
                                            //itm.ItemStatusId.ItemStatusId = (int)Enterprise.Controls.Globals.ItemStatus.ReturnedToSupplier;
                                            Desc = "Cancel Delivery/Return to " + Provider.ProviderName.Trim() + ", " + deliveryHeader.DeliveryDate.ToLongDateString() + " " + deliveryHeader.DeliveryDate.ToShortTimeString() + " by " + doc.DocNo;
                                            itm.EntityName = Provider.ProviderName;
                                            //itemLocation = "Supplier";
                                        }

                                    SubsidiaryAccount subsidiary;
                                    if (itm.SubsidiaryAccountId != null)
                                        if (itm.SubsidiaryAccountId > 0)
                                        {
                                            subsidiary = SubsidiaryAccount.GetBySubsidiaryAccountId((int)itm.SubsidiaryAccountId, session);
                                            //itm.ItemStatusId.ItemStatusId = (int)Enterprise.Controls.Globals.ItemStatus.Sold;
                                            Desc = "Cancel Delivery to " + subsidiary.AccountName.Trim() + ", " + deliveryHeader.DeliveryDate.ToLongDateString() + " " + deliveryHeader.DeliveryDate.ToShortTimeString() + " by " + doc.DocNo;
                                            itm.EntityName = subsidiary.AccountName;
                                            //itemLocation = "Subsidiary";
                                        }

                                    itm.Save();

                                }

                                Warehouse wareHouse = Warehouse.GetByWarehouseId((int)stockInventory.WarehouseId, session);
                                bool isEditDR = false;
                                Enterprise.Types.GeneratedTypes.XPO.ItemTrackingLedger itmLedger = null;
                                itmLedger = Enterprise.Types.GeneratedTypes.XPO.ItemTrackingLedger.GetByItemTrackingIdAndDeliveryDetailId(itm.ItemTrackingId, deliveryDetail.DeliveryDetailId, session);
                                if (itmLedger == null)
                                    itmLedger = new Types.GeneratedTypes.XPO.ItemTrackingLedger(session);
                                else
                                    isEditDR = true;

                                // itmLedger.ItemTrackingId.ItemStatusId.ItemStatusId = itm.ItemTrackingId;
                                if (!isEditDR)
                                    itmLedger.ItemTrackingId = Types.GeneratedTypes.XPO.ItemTracking.GetByItemTrackingId(itm.ItemTrackingId, session: session);

                                itmLedger.TransactionDate = deliveryHeader.DeliveryDate;
                                itmLedger.DocumentId = deliveryHeader.DocumentId;
                                itmLedger.TransactionLogId = (int)deliveryHeader.TransactionId; // Enterprise.Types.Generated.XPO.Enterprise.TransactionLog.GetByTransactionLogId((int)stockReceipt.TransactionId);
                                itmLedger.ItemTransactionDescription = Desc;
                                itmLedger.HostBranchId = deliveryHeader.HostBranchId;
                                itmLedger.StockInventoryId = stockInventory.StockInventoryId;
                                itmLedger.DeliveryDetailId = deliveryDetail.DeliveryDetailId;
                                itmLedger.ItemLocation = itemLocation;
                                itmLedger.Save();
                                //Save TrackingLedgerId to item track
                                if (!isEditDR)
                                {
                                    itm.LastItemTrackingLedgerId = itmLedger.ItemTrackingLedgerId;
                                    itm.Save();
                                }
                            }

                        }
                    }
                }

            }

        }


        public static void UpdateItemTracking(Stock stock, StockInventory stockInventory, string serialNumbers, Delivery deliveryHeader, StockReceiptDetail stockReceiptDetail, ItemStatus itemStatus, Session session = null)
        {
            if (session == null)
                session = new Session();
            var items = ItemTracking.GetByDeliveryDetailId(Convert.ToInt32(stockReceiptDetail.DeliveryDetailId), session);

            bool hasItemsToRemove = false;
            string itemsToRemove = "";

            if (items.Count > 0)
                foreach (ItemTracking itm in items)
                {
                    var isExist = serialNumbers.Contains(itm.SerialNumber);

                    if (!isExist)
                    {
                        // itm.Delete();
                        itemsToRemove += (itemsToRemove != string.Empty ? "," : "") + itm.SerialNumber;
                        hasItemsToRemove = true;
                    }
                }

            if (hasItemsToRemove)
            {
                var deletedSerialNumber = itemsToRemove.Split(',');
                if (deletedSerialNumber.Length > 0)
                {
                    for (int i = 0; i < deletedSerialNumber.Length; i++)
                    {

                        Enterprise.Types.GeneratedTypes.XPO.ItemTracking itm = Types.GeneratedTypes.XPO.ItemTracking.GetByStockIdAndSerialNumber(stock.StockId, deletedSerialNumber[i].ToString().Trim(), session);

                        Branch sourceBranch = null;
                        if (itm.HostBranchId != null)
                            sourceBranch = Branch.GetByBranchId((int)itm.HostBranchId, session) as Branch;

                        Provider provider = null;
                        if (itm.ProviderId != null)
                            provider = Provider.GetByProviderId((int)itm.ProviderId, session);

                        Warehouse wareHouse = Warehouse.GetByWarehouseId((int)stockInventory.WarehouseId, session);
                        DocumentInfoView doc = DocumentInfoView.GetByDocumentId(deliveryHeader.DocumentId, session);

                        Enterprise.Types.GeneratedTypes.XPO.ItemTrackingLedger itmLedger = null;


                        if (itm.LastItemTrackingLedgerId > 0)
                            itmLedger = Types.GeneratedTypes.XPO.ItemTrackingLedger.GetByItemTrackingLedgerId(itm.LastItemTrackingLedgerId, session: session);

                        if (itmLedger == null)
                            itmLedger = new Types.GeneratedTypes.XPO.ItemTrackingLedger(session);

                        //itmLedger.ItemTrackingId.ItemTrackingId = itm.ItemTrackingId;
                        itmLedger.ItemTrackingId = itm;
                        itmLedger.TransactionDate = deliveryHeader.DeliveryDate;
                        itmLedger.DocumentId = deliveryHeader.DocumentId;
                        itmLedger.TransactionLogId = (int)deliveryHeader.TransactionId; // Enterprise.Types.Generated.XPO.Enterprise.TransactionLog.GetByTransactionLogId((int)stockReceipt.TransactionId);

                        if (provider != null)
                            itmLedger.ItemTransactionDescription = "Removed during edit at " + wareHouse.Location.Trim() + ", " + deliveryHeader.DeliveryDate.ToLongDateString() + " " + deliveryHeader.DeliveryDate.ToShortTimeString() + " from " + provider.ProviderName.Trim() + " " + doc.DocNo;
                        if (sourceBranch != null)
                            itmLedger.ItemTransactionDescription = "Removed during edit at " + wareHouse.Location.Trim() + ", " + deliveryHeader.DeliveryDate.ToLongDateString() + " " + deliveryHeader.DeliveryDate.ToShortTimeString() + " from " + sourceBranch.BranchCode.Trim() + " " + doc.DocNo;

                        itmLedger.HostBranchId = deliveryHeader.HostBranchId;
                        itmLedger.StockInventoryId = stockInventory.StockInventoryId;
                        itmLedger.ItemLocation = wareHouse.Location;
                        itmLedger.Save();
                        //Save TrackingLedgerId to item track
                        itm.LastItemTrackingLedgerId = itmLedger.ItemTrackingLedgerId;
                        itm.ItemStatusId = ItemTrackingStatus.GetByStatusId(Convert.ToInt32(Enterprise.Controls.Globals.ItemStatus.Removed), session);

                        itm.Save();

                        //   itm.Delete();


                    }

                    // session.PurgeDeletedObjects();
                }
            }

            if (serialNumbers != null)
            {
                string[] serialNumber;
                if (serialNumbers != string.Empty)
                {
                    serialNumber = serialNumbers.Split(',');
                    if (serialNumber.Length > 0)
                    {
                        for (int i = 0; i < serialNumber.Length; i++)
                        {
                            Enterprise.Types.GeneratedTypes.XPO.ItemTracking itm = Types.GeneratedTypes.XPO.ItemTracking.GetByStockIdAndSerialNumber(stockInventory.StockId, serialNumber[i].ToString().Trim(), session);
                            if (itm != null)
                            {
                                string Desc = "";
                                if (!stockReceiptDetail.IsCancelled)
                                {
                                    itm.DeliveryDetailId = stockReceiptDetail.DeliveryDetailId;
                                    itm.CustomerId = deliveryHeader.CustomerId;
                                    itm.ProviderId = deliveryHeader.ProviderId;
                                    itm.ProviderId = deliveryHeader.ProviderId;
                                    itm.SubsidiaryAccountId = deliveryHeader.SubsidiaryAccountId;
                                    itm.HostBranchId = Enterprise.Controls.Globals.DefaultBranch.BranchId;
                                    itm.BranchId = deliveryHeader.BranchId;


                                    // itm.UnitPrice = stockReceiptDetail.UnitPrice;
                                    itm.ItemStatusId = ItemTrackingStatus.GetByStatusId((int)itemStatus, itm.Session);
                                    itm.StockMovementLedgerId = stockInventory.LastStockMovementId;
                                    itm.LoggedPersonnelId = Enterprise.Controls.Globals.LoggedPersonnel.PersonnelId;
                                    Desc = "";
                                    var doc = DocumentInfoView.GetByDocumentId(deliveryHeader.DocumentId);
                                    Customer customer;

                                    if (itm.CustomerId != null)
                                        if (itm.CustomerId > 0)
                                        {
                                            customer = Customer.GetByCustomerId((int)itm.CustomerId, session);
                                            //itm.ItemStatusId.ItemStatusId = (int)Enterprise.Controls.Globals.ItemStatus.Sold;
                                            Desc = "Sold to " + customer.CustomerName.Trim() + ", " + deliveryHeader.DeliveryDate.ToLongDateString() + " " + deliveryHeader.DeliveryDate.ToShortTimeString() + " by " + doc.DocNo;
                                            itm.EntityName = customer.CustomerName;
                                        }

                                    Branch branch;
                                    if (itm.BranchId != null)
                                        if (itm.BranchId > 0)
                                        {
                                            branch = Branch.GetByBranchId((int)itm.BranchId);
                                            //itm.ItemStatusId.ItemStatusId = (int)Enterprise.Controls.Globals.ItemStatus.Transferred;
                                            Desc = "Delivered to " + branch.BranchCode.Trim() + ", " + deliveryHeader.DeliveryDate.ToLongDateString() + " " + deliveryHeader.DeliveryDate.ToShortTimeString() + " by " + doc.DocNo;
                                            itm.EntityName = branch.BranchCode;
                                        }

                                    Personnel personnel;
                                    if (itm.PersonnelId != null)
                                        if (itm.PersonnelId > 0)
                                        {
                                            personnel = Personnel.GetByPersonnelId((int)itm.PersonnelId);
                                            //itm.ItemStatusId.ItemStatusId = (int)Enterprise.Controls.Globals.ItemStatus.IssuedToPersonnel;
                                            Desc = "Issued/Assign/Sold to " + personnel.FullNameWithLastNameFirstFullMiddle().Trim() + ", " + deliveryHeader.DeliveryDate.ToLongDateString() + " " + deliveryHeader.DeliveryDate.ToShortTimeString() + " by " + doc.DocNo;
                                            itm.EntityName = personnel.FullNameWithMiddleInitial();
                                        }

                                    Contact Contact;
                                    if (itm.ContactId != null)
                                        if (itm.ContactId > 0)
                                        {
                                            Contact = Contact.GetByContactId((int)itm.ContactId);
                                            // itm.ItemStatusId.ItemStatusId = (int)Enterprise.Controls.Globals.ItemStatus.Sold;
                                            Desc = "Issued/Sold to " + Contact.FullNameWithLastNameFirstFullMiddle().Trim() + ", " + deliveryHeader.DeliveryDate.ToLongDateString() + " " + deliveryHeader.DeliveryDate.ToShortTimeString() + " by " + doc.DocNo;
                                            itm.EntityName = Contact.ContactName;
                                        }

                                    Provider Provider;
                                    if (itm.ProviderId != null)
                                        if (itm.ProviderId > 0)
                                        {
                                            Provider = Provider.GetByProviderId((int)itm.ProviderId);
                                            //itm.ItemStatusId.ItemStatusId = (int)Enterprise.Controls.Globals.ItemStatus.ReturnedToSupplier;
                                            Desc = "Delivered/Returned to " + Provider.ProviderName.Trim() + ", " + deliveryHeader.DeliveryDate.ToLongDateString() + " " + deliveryHeader.DeliveryDate.ToShortTimeString() + " by " + doc.DocNo;
                                            itm.EntityName = Provider.ProviderName;
                                        }

                                    itm.Save();
                                }
                                else
                                {
                                    itm.DeliveryDetailId = null;
                                    itm.CustomerId = deliveryHeader.CustomerId;
                                    itm.ProviderId = deliveryHeader.ProviderId;
                                    itm.HostBranchId = Enterprise.Controls.Globals.DefaultBranch.BranchId;
                                    itm.BranchId = deliveryHeader.BranchId;

                                    // itm.UnitPrice = stockReceiptDetail.UnitPrice;
                                    itm.ItemStatusId = ItemTrackingStatus.GetByStatusId((int)itemStatus, itm.Session);
                                    itm.StockMovementLedgerId = stockInventory.LastStockMovementId;
                                    itm.LoggedPersonnelId = Enterprise.Controls.Globals.LoggedPersonnel.PersonnelId;
                                    Desc = "";
                                    var doc = DocumentInfoView.GetByDocumentId(deliveryHeader.DocumentId);
                                    Customer customer;

                                    if (itm.CustomerId != null)
                                        if (itm.CustomerId > 0)
                                        {
                                            customer = Customer.GetByCustomerId((int)itm.CustomerId, session);
                                            //itm.ItemStatusId.ItemStatusId = (int)Enterprise.Controls.Globals.ItemStatus.ForSale;
                                            Desc = "Cancell Sales to " + customer.CustomerName.Trim() + ", " + deliveryHeader.DeliveryDate.ToLongDateString() + " " + deliveryHeader.DeliveryDate.ToShortTimeString() + " by " + doc.DocNo;
                                        }

                                    Branch branch;
                                    if (itm.BranchId != null)
                                        if (itm.BranchId > 0)
                                        {
                                            branch = Branch.GetByBranchId((int)itm.BranchId);
                                            //itm.ItemStatusId.ItemStatusId = (int)Enterprise.Controls.Globals.ItemStatus.ForSale;
                                            Desc = "Cancell Delivery to " + branch.BranchCode.Trim() + ", " + deliveryHeader.DeliveryDate.ToLongDateString() + " " + deliveryHeader.DeliveryDate.ToShortTimeString() + " by " + doc.DocNo;
                                        }
                                    itm.Save();

                                }

                                Warehouse wareHouse = Warehouse.GetByWarehouseId((int)stockInventory.WarehouseId, session);

                                Enterprise.Types.GeneratedTypes.XPO.ItemTrackingLedger itmLedger = new Types.GeneratedTypes.XPO.ItemTrackingLedger(session);

                                // itmLedger.ItemTrackingId.ItemStatusId.ItemStatusId = itm.ItemTrackingId;
                                itmLedger.ItemTrackingId = Types.GeneratedTypes.XPO.ItemTracking.GetByItemTrackingId(itm.ItemTrackingId, session: session);
                                itmLedger.TransactionDate = deliveryHeader.DeliveryDate;
                                itmLedger.DocumentId = deliveryHeader.DocumentId;
                                itmLedger.TransactionLogId = (int)deliveryHeader.TransactionId; // Enterprise.Types.Generated.XPO.Enterprise.TransactionLog.GetByTransactionLogId((int)stockReceipt.TransactionId);
                                itmLedger.ItemTransactionDescription = Desc;
                                itmLedger.HostBranchId = deliveryHeader.HostBranchId;
                                itmLedger.Save();
                                //Save TrackingLedgerId to item track
                                itm.LastItemTrackingLedgerId = itmLedger.ItemTrackingLedgerId;
                                itm.Save();
                            }

                        }
                    }
                }

            }

        }
    public static void UpdateItemTracking(Stock stock, StockInventory stockInventory, string serialNumbers, StockIssuance issueHeader, StockIssuanceDetail issueDetail, ItemStatus itemStatus, Session session = null)
        {
            if (session == null)
                session = new Session();

            var items = ItemTracking.GetByStockIssuanceDetailId(issueDetail.StockIssuanceDetailId, session);
            bool hasItemsToRemove = false;
            string itemsToRemove = "";
            if (items.Count > 0)
                foreach (ItemTracking itm in items)
                {
                    var isExist = serialNumbers.Contains(itm.SerialNumber);

                    if (!isExist)
                    {
                        // itm.Delete();
                        itemsToRemove += (itemsToRemove != string.Empty ? "," : "") + itm.SerialNumber;
                        hasItemsToRemove = true;
                    }
                }


            if (hasItemsToRemove)
            {
                var deletedSerialNumber = itemsToRemove.Split(',');
                if (deletedSerialNumber.Length > 0)
                {
                    for (int i = 0; i < deletedSerialNumber.Length; i++)
                    {
                        Enterprise.Types.GeneratedTypes.XPO.ItemTracking itm = Types.GeneratedTypes.XPO.ItemTracking.GetByStockIdAndSerialNumber(stock.StockId, deletedSerialNumber[i].ToString().Trim(), session);

                        Branch sourceBranch = null;
                        if (itm.HostBranchId != null)
                            sourceBranch = Branch.GetByBranchId((int)itm.HostBranchId, session) as Branch;

                        Provider provider = null;
                        if (itm.ProviderId != null)
                            provider = Provider.GetByProviderId((int)itm.ProviderId, session);

                        Warehouse wareHouse = Warehouse.GetByWarehouseId((int)stockInventory.WarehouseId, session);
                        DocumentInfoView doc = DocumentInfoView.GetByDocumentId(issueHeader.DocumentId, session);

                        Enterprise.Types.GeneratedTypes.XPO.ItemTrackingLedger itmLedger = null;


                        if (itm.LastItemTrackingLedgerId > 0)
                            itmLedger = Types.GeneratedTypes.XPO.ItemTrackingLedger.GetByItemTrackingLedgerId(itm.LastItemTrackingLedgerId, session: session);

                        if (itmLedger == null)
                            itmLedger = new Types.GeneratedTypes.XPO.ItemTrackingLedger(session);

                        //itmLedger.ItemTrackingId.ItemTrackingId = itm.ItemTrackingId;
                        itmLedger.ItemTrackingId = itm;
                        itmLedger.TransactionDate = issueHeader.TransactionDate;
                        itmLedger.DocumentId = issueHeader.DocumentId;
                        itmLedger.TransactionLogId = (int)issueHeader.TransactionId; // Enterprise.Types.Generated.XPO.Enterprise.TransactionLog.GetByTransactionLogId((int)stockReceipt.TransactionId);

                        if (provider != null)
                            itmLedger.ItemTransactionDescription = "Removed during edit at " + wareHouse.Location.Trim() + ", " + issueHeader.TransactionDate.ToLongDateString() + " " + issueHeader.TransactionDate.ToShortTimeString() + " from " + provider.ProviderName.Trim() + " " + doc.DocNo;
                        if (sourceBranch != null)
                            itmLedger.ItemTransactionDescription = "Removed during edit at " + wareHouse.Location.Trim() + ", " + issueHeader.TransactionDate.ToLongDateString() + " " + issueHeader.TransactionDate.ToShortTimeString() + " from " + sourceBranch.BranchCode.Trim() + " " + doc.DocNo;
                        itmLedger.StockInventoryId = stockInventory.StockInventoryId;
                        itmLedger.ItemLocation = wareHouse.Location;
                        itmLedger.HostBranchId = issueHeader.HostBranchId;
                        itmLedger.Save();
                        //Save TrackingLedgerId to item track
                        itm.LastItemTrackingLedgerId = itmLedger.ItemTrackingLedgerId;
                        itm.ItemStatusId = ItemTrackingStatus.GetByStatusId(Convert.ToInt32(Enterprise.Controls.Globals.ItemStatus.Removed), session);

                        itm.Save();

                        //   itm.Delete();


                    }
                }
            }



            if (serialNumbers != null)
            {
                string[] serialNumber;
                if (serialNumbers != string.Empty)
                {
                    serialNumber = serialNumbers.Split(',');
                    if (serialNumber.Length > 0)
                    {
                        for (int i = 0; i < serialNumber.Length; i++)
                        {
                            Enterprise.Types.GeneratedTypes.XPO.ItemTracking itm = Types.GeneratedTypes.XPO.ItemTracking.GetByStockIdAndSerialNumber(stockInventory.StockId, serialNumber[i].ToString().Trim(), session);

                            // var stockId = Stock.GetByStockId(stock.StockId,session);
                            //  itm.StockId = (int)stock.StockId;
                            //  if (stockInventory != null)
                            //      itm.StockInventoryId = stockInventory.StockInventoryId;
                            //  itm.SerialNumber = serialNumber[i].ToString().Trim();
                            if (itm != null)
                            {
                                itm.StockIssuanceDetailId = issueDetail.StockIssuanceDetailId;
                                //  itm.WarehouseId = stockInventory.WarehouseId;
                                itm.CustomerId = issueHeader.CustomerId;
                                itm.UnitPrice = issueDetail.UnitPrice;
                                //  itm.ItemDescription = stock.Description;
                                itm.ItemStatusId.ItemStatusId = (int)itemStatus;
                                itm.StockMovementLedgerId = stockInventory.LastStockMovementId;
                                itm.LoggedPersonnelId = Enterprise.Controls.Globals.LoggedPersonnel.PersonnelId;
                                itm.Save();

                                Customer customer = Customer.GetByCustomerId((int)itm.CustomerId, session);
                                Warehouse wareHouse = Warehouse.GetByWarehouseId((int)stockInventory.WarehouseId, session);
                                Enterprise.Types.GeneratedTypes.XPO.ItemTrackingLedger itmLedger = new Types.GeneratedTypes.XPO.ItemTrackingLedger(session);

                                itmLedger.ItemTrackingId.ItemStatusId.ItemStatusId = itm.ItemTrackingId;
                                itmLedger.TransactionDate = issueHeader.TransactionDate;
                                itmLedger.DocumentId = issueHeader.DocumentId;
                                itmLedger.HostBranchId = issueHeader.HostBranchId;
                                var doc = DocumentInfoView.GetByDocumentId(issueHeader.DocumentId);
                                itmLedger.TransactionLogId = (int)issueHeader.TransactionId; // Enterprise.Types.Generated.XPO.Enterprise.TransactionLog.GetByTransactionLogId((int)stockReceipt.TransactionId);
                                itmLedger.ItemTransactionDescription = "Issued to " + customer.CustomerName.Trim() + ", " + issueHeader.TransactionDate.ToLongDateString() + " " + issueHeader.TransactionDate.ToShortTimeString() + " sold by " + Branch.GetByBranchId((int)issueHeader.BranchId).BranchCode + " " + doc.DocNo;
                                itmLedger.StockInventoryId = stockInventory.StockInventoryId;
                                itmLedger.ItemLocation = wareHouse.Location;
                                itmLedger.Save();
                                //Save TrackingLedgerId to item track
                                itm.LastItemTrackingLedgerId = itmLedger.ItemTrackingLedgerId;
                                itm.Save();
                            }
                        }
                    }
                }
            }
        }

        */

        public static void DeleteFromItemTracking(Stock stock, StockInventory stockInventory, Delivery deliveryHeader, DeliveryDetail deliveryDetail, ItemStatus itemStatus, Session session = null)
        {
            if (session == null)
                session = new Session();
            var items = ItemTracking.GetByDeliveryDetailId(deliveryDetail.DeliveryDetailId, session);
            bool hasItemsToRemove = false;
            string itemsToRemove = deliveryDetail.SerialNumbers;
            hasItemsToRemove = true;


            if (hasItemsToRemove)
            {
                var deletedSerialNumber = itemsToRemove.Split(',');
                if (deletedSerialNumber.Length > 0)
                {
                    for (int i = 0; i < deletedSerialNumber.Length; i++)
                    {

                        Enterprise.Types.GeneratedTypes.XPO.ItemTracking itm = Types.GeneratedTypes.XPO.ItemTracking.GetByStockIdAndSerialNumber(stock.StockId, deletedSerialNumber[i].ToString().Trim(), session);

                        Branch sourceBranch = null;
                        if (itm.HostBranchId != null)
                            sourceBranch = Branch.GetByBranchId((int)itm.HostBranchId, session) as Branch;

                        Provider provider = null;
                        if (itm.ProviderId != null)
                            provider = Provider.GetByProviderId((int)itm.ProviderId, session);

                        Warehouse wareHouse = Warehouse.GetByWarehouseId((int)stockInventory.WarehouseId, session);
                        DocumentInfoView doc = DocumentInfoView.GetByDocumentId(deliveryHeader.DocumentId, session);

                        Enterprise.Types.GeneratedTypes.XPO.ItemTrackingLedger itmLedger = null;


                        if (itm.LastItemTrackingLedgerId > 0)
                            itmLedger = Types.GeneratedTypes.XPO.ItemTrackingLedger.GetByItemTrackingLedgerId(itm.LastItemTrackingLedgerId, session: session);

                        if (itmLedger == null)
                            itmLedger = new Types.GeneratedTypes.XPO.ItemTrackingLedger(session);

                        //itmLedger.ItemTrackingId.ItemTrackingId = itm.ItemTrackingId;
                        itmLedger.ItemTrackingId = itm;
                        itmLedger.TransactionDate = deliveryHeader.DeliveryDate;
                        itmLedger.DocumentId = deliveryHeader.DocumentId;
                        itmLedger.TransactionLogId = (int)deliveryHeader.TransactionId; // Enterprise.Types.Generated.XPO.Enterprise.TransactionLog.GetByTransactionLogId((int)stockReceipt.TransactionId);

                        if (provider != null)
                            itmLedger.ItemTransactionDescription = "Removed during edit at " + wareHouse.Location.Trim() + ", " + deliveryHeader.DeliveryDate.ToLongDateString() + " " + deliveryHeader.DeliveryDate.ToShortTimeString() + " from " + provider.ProviderName.Trim() + " " + doc.DocNo;
                        if (sourceBranch != null)
                            itmLedger.ItemTransactionDescription = "Removed during edit at " + wareHouse.Location.Trim() + ", " + deliveryHeader.DeliveryDate.ToLongDateString() + " " + deliveryHeader.DeliveryDate.ToShortTimeString() + " from " + sourceBranch.BranchCode.Trim() + " " + doc.DocNo;
                        itmLedger.StockInventoryId = stockInventory.StockInventoryId;
                        itmLedger.DeliveryDetailId = deliveryDetail.DeliveryDetailId;
                        itmLedger.HostBranchId = deliveryHeader.HostBranchId;
                        itmLedger.ItemLocation = wareHouse.Location;
                        itmLedger.Save();
                        //Save TrackingLedgerId to item track
                        itm.LastItemTrackingLedgerId = itmLedger.ItemTrackingLedgerId;
                        itm.ItemStatusId = ItemTrackingStatus.GetByStatusId(Convert.ToInt32(Enterprise.Controls.Globals.ItemStatus.Removed), session);

                        itm.Save();

                        //   itm.Delete();


                    }

                    // session.PurgeDeletedObjects();
                }
            }
            /*
                        if (serialNumbers != null)
                        {
                            string[] serialNumber;
                            if (serialNumbers != string.Empty)
                            {
                                serialNumber = serialNumbers.Split(',');
                                if (serialNumber.Length > 0)
                                {
                                    for (int i = 0; i < serialNumber.Length; i++)
                                    {
                                        Enterprise.Types.GeneratedTypes.XPO.ItemTracking itm = Types.GeneratedTypes.XPO.ItemTracking.GetByStockInventoryIdAndSerialNumber(stockInventory.StockInventoryId, serialNumber[i].ToString().Trim(), session);
                                        if (itm != null)
                                        {
                                            string Desc = "";
                                            if (!deliveryDetail.IsItemCancelled)
                                            {
                                                itm.DeliveryDetailId = deliveryDetail.DeliveryDetailId;
                                                itm.CustomerId = deliveryHeader.CustomerId;
                                                itm.ProviderId = deliveryHeader.ProviderId;
                                                itm.SubsidiaryAccountId = deliveryHeader.SubsidiaryAccountId;
                                                itm.HostBranchId = Enterprise.Controls.Globals.DefaultBranch.BranchId;
                                                itm.BranchId = deliveryHeader.BranchId;

                                                itm.UnitPrice = deliveryDetail.UnitPrice;
                                                itm.ItemStatusId = ItemTrackingStatus.GetByStatusId((int)itemStatus,itm.Session);
                                                itm.StockMovementLedgerId = stockInventory.LastStockMovementId;
                                                itm.LoggedPersonnelId = Enterprise.Controls.Globals.LoggedPersonnel.PersonnelId;
                                                Desc = "";
                                                var doc = DocumentInfoView.GetByDocumentId(deliveryHeader.DocumentId);
                                                Customer customer;

                                                if (itm.CustomerId != null)
                                                    if (itm.CustomerId > 0)
                                                    {
                                                        customer = Customer.GetByCustomerId((int)itm.CustomerId, session);
                                                        //itm.ItemStatusId.ItemStatusId = (int)Enterprise.Controls.Globals.ItemStatus.Sold;
                                                        Desc = "Sold to " + customer.CustomerName.Trim() + ", " + deliveryHeader.DeliveryDate.ToLongDateString() + " " + deliveryHeader.DeliveryDate.ToShortTimeString() + " by " + doc.DocNo;
                                                        itm.EntityName = customer.CustomerName;
                                                    }

                                                Branch branch;
                                                if (itm.BranchId != null)
                                                    if (itm.BranchId > 0)
                                                    {
                                                        branch = Branch.GetByBranchId((int)itm.BranchId);
                                                        //itm.ItemStatusId.ItemStatusId = (int)Enterprise.Controls.Globals.ItemStatus.Transferred;
                                                        Desc = "Delivered to " + branch.BranchCode.Trim() + ", " + deliveryHeader.DeliveryDate.ToLongDateString() + " " + deliveryHeader.DeliveryDate.ToShortTimeString() + " by " + doc.DocNo;
                                                        itm.EntityName = branch.BranchCode;
                                                    }

                                                Personnel personnel;
                                                if (itm.PersonnelId != null)
                                                    if (itm.PersonnelId > 0)
                                                    {
                                                        personnel = Personnel.GetByPersonnelId((int)itm.PersonnelId);
                                                        //itm.ItemStatusId.ItemStatusId = (int)Enterprise.Controls.Globals.ItemStatus.IssuedToPersonnel;
                                                        Desc = "Issued/Assign/Sold to " + personnel.FullNameWithLastNameFirstFullMiddle().Trim() + ", " + deliveryHeader.DeliveryDate.ToLongDateString() + " " + deliveryHeader.DeliveryDate.ToShortTimeString() + " by " +  doc.DocNo;
                                                        itm.EntityName = personnel.FullNameWithMiddleInitial();
                                                    }

                                                Contact Contact;
                                                if (itm.ContactId != null)
                                                    if (itm.ContactId > 0)
                                                    {
                                                        Contact = Contact.GetByContactId((int)itm.ContactId);
                                                        // itm.ItemStatusId.ItemStatusId = (int)Enterprise.Controls.Globals.ItemStatus.Sold;
                                                        Desc = "Issued/Sold to " + Contact.FullNameWithLastNameFirstFullMiddle().Trim() + ", " + deliveryHeader.DeliveryDate.ToLongDateString() + " " + deliveryHeader.DeliveryDate.ToShortTimeString() + " by "  + doc.DocNo;
                                                        itm.EntityName = Contact.ContactName;
                                                    }

                                                Provider Provider;
                                                if (itm.ProviderId != null)
                                                    if (itm.ProviderId > 0)
                                                    {
                                                        Provider = Provider.GetByProviderId((int)itm.ProviderId);
                                                        //itm.ItemStatusId.ItemStatusId = (int)Enterprise.Controls.Globals.ItemStatus.ReturnedToSupplier;
                                                        Desc = "Delivered/Returned to " + Provider.ProviderName.Trim() + ", " + deliveryHeader.DeliveryDate.ToLongDateString() + " " + deliveryHeader.DeliveryDate.ToShortTimeString() + " by "  + doc.DocNo;
                                                        itm.EntityName = Provider.ProviderName;
                                                    }

                                                itm.Save();

                                            }
                                            else
                                            {
                                                itm.DeliveryDetailId = null;
                                                itm.CustomerId = deliveryHeader.CustomerId;
                                                itm.ProviderId = deliveryHeader.ProviderId;
                                                itm.HostBranchId = Enterprise.Controls.Globals.DefaultBranch.BranchId;
                                                itm.BranchId = deliveryHeader.BranchId;

                                                itm.UnitPrice = deliveryDetail.UnitPrice;
                                                itm.ItemStatusId = ItemTrackingStatus.GetByStatusId((int)itemStatus, itm.Session);
                                                itm.StockMovementLedgerId = stockInventory.LastStockMovementId;
                                                itm.LoggedPersonnelId = Enterprise.Controls.Globals.LoggedPersonnel.PersonnelId;
                                                Desc = "";
                                                var doc = DocumentInfoView.GetByDocumentId(deliveryHeader.DocumentId);
                                                Customer customer;

                                                if (itm.CustomerId != null)
                                                    if (itm.CustomerId > 0)
                                                    {
                                                        customer = Customer.GetByCustomerId((int)itm.CustomerId, session);
                                                        //itm.ItemStatusId.ItemStatusId = (int)Enterprise.Controls.Globals.ItemStatus.ForSale;
                                                        Desc = "Cancel Sales to " + customer.CustomerName.Trim() + ", " + deliveryHeader.DeliveryDate.ToLongDateString() + " " + deliveryHeader.DeliveryDate.ToShortTimeString() + " by " + doc.DocNo;
                                                    }

                                                Branch branch;
                                                if (itm.BranchId != null)
                                                    if (itm.BranchId > 0)
                                                    {
                                                        branch = Branch.GetByBranchId((int)itm.BranchId);
                                                        //itm.ItemStatusId.ItemStatusId = (int)Enterprise.Controls.Globals.ItemStatus.ForSale;
                                                        Desc = "Cancel Delivery to " + branch.BranchCode.Trim() + ", " + deliveryHeader.DeliveryDate.ToLongDateString() + " " + deliveryHeader.DeliveryDate.ToShortTimeString() + " by "  + doc.DocNo;
                                                    }
                                                itm.Save();

                                            }

                                            Warehouse wareHouse = Warehouse.GetByWarehouseId((int)stockInventory.WarehouseId, session);

                                            Enterprise.Types.GeneratedTypes.XPO.ItemTrackingLedger itmLedger = new Types.GeneratedTypes.XPO.ItemTrackingLedger(session);

                                            // itmLedger.ItemTrackingId.ItemStatusId.ItemStatusId = itm.ItemTrackingId;
                                            itmLedger.ItemTrackingId = Types.GeneratedTypes.XPO.ItemTracking.GetByItemTrackingId(itm.ItemTrackingId, session: session);
                                            itmLedger.TransactionDate = deliveryHeader.DeliveryDate;
                                            itmLedger.DocumentId = deliveryHeader.DocumentId;
                                            itmLedger.TransactionLogId = (int)deliveryHeader.TransactionId; // Enterprise.Types.Generated.XPO.Enterprise.TransactionLog.GetByTransactionLogId((int)stockReceipt.TransactionId);
                                            itmLedger.ItemTransactionDescription = Desc;
                                            itmLedger.HostBranchId = deliveryHeader.HostBranchId;
                                            itmLedger.Save();
                                            //Save TrackingLedgerId to item track
                                            itm.LastItemTrackingLedgerId = itmLedger.ItemTrackingLedgerId;
                                            itm.Save();
                                        }

                                    }
                                }
                            }
                        }

            */
        }

        /// <summary>
        /// This is a generic method to accomodate different class that has common property signatures
        /// </summary>
        /// <typeparam name="TStock"></typeparam>
        /// <typeparam name="TStockInventory"></typeparam>
        /// <typeparam name="TDelivery"></typeparam>
        /// <typeparam name="TDeliveryDetail"></typeparam>
        /// <typeparam name="TItemStatus"></typeparam>
        /// <param name="stock"></param>
        /// <param name="stockInventory"></param>
        /// <param name="serialNumbers"></param>
        /// <param name="stockHeader"></param>
        /// <param name="stockDetail"></param>
        /// <param name="itemStatus"></param>
        /// <param name="session"></param>
        /// <param name="IsEdit"></param>
        public static void UpdateItemTracking<TStock, TStockInventory, TDelivery, TDeliveryDetail>(TStock stock, TStockInventory stockInventory, string serialNumbers,
     TDelivery stockHeader, TDeliveryDetail stockDetail, ItemStatus itemStatus, int? stockMovementLedgerId = null,
     Session session = null, bool IsEdit = false, DataRowView MergeIntoStockRow = null)
             where TStock : Stock
        where TStockInventory : StockInventory
        where TDelivery : XPCustomObject, new()
        where TDeliveryDetail : XPCustomObject, new()
            // where TItemStatus : Enum
        {
            if (session == null)
                session = new Session();

            int documentId = 0;
            int entityId = 0;
            int entityDetailId = 0;
            int transactionId = 0;
            bool isCancelled = false;
            bool isItemCancelled = false;
            int? hostBranchId = 0;
            int? providerId = null;
            int? customerId = null;
            int? branchId = null;
            int? clientId = null;
            int? personnelId = null;
            int? memberId = null;
            int? subsidiaryAccountId = null;
            int? contactId = null;
            int? departmentId = null;
            int? divisionId = null;
            int? sectionId = null;
            decimal? unitCost = null;
            decimal? unitPrice = null;
            bool isSameItem = false;
            int? purchaseOrderStockId = null;
            bool isSalesReturn = false;
            bool isPurchaseReturn = false;
            bool isStockReturn = false;

            DateTime transactionDate = DateTime.MinValue;
            string sourceName = string.Empty;

            if (stockHeader is Delivery)
            {
                Delivery header = stockHeader as Delivery;
                documentId = header.DocumentId;
                entityId = header.DeliveryId;
                transactionId = Convert.ToInt32(header.TransactionId);
                isCancelled = header.IsCancelled;
                hostBranchId = header.HostBranchId;
                providerId = header.ProviderId;
                customerId = header.CustomerId;
                branchId = header.BranchId;
                personnelId = header.PersonnelId;
                memberId = header.MemberId;
                subsidiaryAccountId = header.SubsidiaryAccountId;
                contactId = header.ContactId;
                departmentId = header.DepartmentId;
                divisionId = header.DivisionId;
                sectionId = header.SectionId;
                transactionDate = header.DeliveryDate;

                DeliveryDetail entityDetail = stockDetail as DeliveryDetail;
                entityDetailId = entityDetail.DeliveryDetailId;
                unitCost = entityDetail.UnitCost;
                unitPrice = entityDetail.UnitPrice;
                isItemCancelled = entityDetail.IsItemCancelled;
                // purchaseOrderStockId = entityDetail..PurchaseOrderStockId;

                if (header.IssuanceTypeId == Convert.ToInt32(Enterprise.Controls.Globals.StockIssuanceType.SalesReturn))
                    isStockReturn = true;
                if (header.IssuanceTypeId == Convert.ToInt32(Enterprise.Controls.Globals.StockIssuanceType.PurchaseReturn))
                    isPurchaseReturn = true;


            }


            if (stockHeader is PurchaseReturn)
            {
                PurchaseReturn header = stockHeader as PurchaseReturn;
                documentId = header.DocumentId;
                entityId = header.PurchaseReturnId;
                transactionId = Convert.ToInt32(header.TransactionId);
                isCancelled = header.IsCancelled;
                hostBranchId = header.HostBranchId;
                providerId = header.ProviderId;
                customerId = header.CustomerId;
                branchId = header.BranchId;
                personnelId = header.PersonnelId;
                memberId = header.MemberId;
                subsidiaryAccountId = header.SubsidiaryAccountId;
                contactId = header.ContactId;
                departmentId = header.DepartmentId;
                divisionId = header.DivisionId;
                sectionId = header.SectionId;
                transactionDate = header.TransactionDate;

                PurchaseReturnDetail entityDetail = stockDetail as PurchaseReturnDetail;
                entityDetailId = entityDetail.PurchaseReturnDetailId;
                unitCost = entityDetail.UnitCost;
                unitPrice = entityDetail.UnitPrice;
                isItemCancelled = entityDetail.IsItemCancelled;
                // purchaseOrderStockId = entityDetail..PurchaseOrderStockId;

                isPurchaseReturn = true;
            }


            if (stockHeader is StockIssuance)
            {
                StockIssuance header = stockHeader as StockIssuance;
                documentId = header.DocumentId;
                entityId = header.StockIssuanceId;
                transactionId = Convert.ToInt32(header.TransactionId);
                isCancelled = header.IsCancelled;
                hostBranchId = header.HostBranchId;
                providerId = header.ProviderId;
                customerId = header.CustomerId;
                branchId = header.BranchId;
                personnelId = header.PersonnelId;
                memberId = header.MemberId;
                subsidiaryAccountId = header.SubsidiaryAccountId;
                contactId = header.ContactId;
                departmentId = header.DepartmentId;
                divisionId = header.DivisionId;
                sectionId = header.SectionId; transactionDate = header.TransactionDate;

                StockIssuanceDetail entityDetail = (stockDetail as StockIssuanceDetail);
                entityDetailId = entityDetail.StockIssuanceDetailId;
                unitCost = entityDetail.UnitCost;
                unitPrice = entityDetail.UnitPrice;
                isItemCancelled = entityDetail.IsCancelled;
                //purchaseOrderStockId = entityDetail.PurchaseOrderStockId;


            }


            if (stockHeader is SalesHeader)
            {
                SalesHeader header = stockHeader as SalesHeader;
                documentId = header.DocumentId;
                entityId = header.SalesHeaderId;
                transactionId = Convert.ToInt32(header.TransactionId);
                isCancelled = header.IsCancelled;
                hostBranchId = header.HostBranchId;
                providerId = header.ProviderId;
                customerId = header.CustomerId;
                branchId = header.BranchId;
                personnelId = header.PersonnelId;
                memberId = header.MemberId;
                subsidiaryAccountId = header.SubsidiaryAccountId;
                contactId = header.ContactId;
                departmentId = header.DepartmentId;
                divisionId = header.DivisionId;
                sectionId = header.SectionId;
                transactionDate = header.TransactionDate;

                SalesDetail entityDetail = (stockDetail as SalesDetail);
                entityDetailId = entityDetail.SalesDetailId;
                unitCost = entityDetail.UnitCost;
                unitPrice = entityDetail.UnitPrice;
                isItemCancelled = entityDetail.ItemIsCancelled;

            }


            if (stockHeader is SalesReturn)
            {
                SalesReturn header = stockHeader as SalesReturn;
                documentId = header.DocumentId;
                entityId = header.SalesReturnId;
                transactionId = Convert.ToInt32(header.TransactionId);
                isCancelled = header.IsCancelled;
                hostBranchId = header.HostBranchId;
                providerId = header.ProviderId;
                customerId = header.CustomerId;
                branchId = header.BranchId;
                personnelId = header.PersonnelId;
                memberId = header.MemberId;
                subsidiaryAccountId = header.SubsidiaryAccountId;
                contactId = header.ContactId;
                departmentId = header.DepartmentId;
                divisionId = header.DivisionId;
                sectionId = header.SectionId;
                transactionDate = header.TransactionDate;

                SalesReturnDetail entityDetail = (stockDetail as SalesReturnDetail);
                entityDetailId = entityDetail.SalesReturnDetailId;
                unitCost = entityDetail.UnitCost;
                unitPrice = entityDetail.UnitPrice;
                isItemCancelled = entityDetail.IsCancelled;

                isSalesReturn = true;
            }


            if (stockHeader is JobOrder)
            {
                JobOrder header = stockHeader as JobOrder;
                documentId = header.DocumentId;
                entityId = header.JobOrderId;
                transactionId = Convert.ToInt32(header.TransactionId);
                isCancelled = header.IsCancelled;
                hostBranchId = header.HostBranchId;
                providerId = header.ProviderId;
                customerId = header.CustomerId;
                branchId = header.BranchId;
                personnelId = header.PersonnelId;
                memberId = header.MemberId;
                subsidiaryAccountId = header.SubsidiaryAccountId;
                contactId = header.ContactId;
                departmentId = header.DepartmentId;
                divisionId = header.DivisionId;
                sectionId = header.SectionId;
                transactionDate = header.TransactionDate;

                JobOrderDetail entityDetail = (stockDetail as JobOrderDetail);
                entityDetailId = entityDetail.JobOrderDetailId;
                unitCost = entityDetail.UnitCost;
                unitPrice = entityDetail.UnitPrice;
                isItemCancelled = entityDetail.ItemIsCancelled;

            }

            if (stockHeader is StockAdjustment)
            {
                StockAdjustment header = stockHeader as StockAdjustment;
                documentId = header.DocumentId;
                entityId = header.StockAdjustmentId;
                transactionId = Convert.ToInt32(header.TransactionId);
                isCancelled = header.IsCancelled;
                hostBranchId = header.HostBranchId;
                providerId = header.ProviderId;
                customerId = header.CustomerId;
                branchId = header.BranchId;
                personnelId = header.PersonnelId;
                memberId = header.MemberId;
                subsidiaryAccountId = header.SubsidiaryAccountId;
                contactId = header.ContactId;
                departmentId = header.DepartmentId;
                divisionId = header.DivisionId;
                sectionId = header.SectionId;
                transactionDate = header.TransactionDate;

                StockAdjustmentDetail entityDetail = (stockDetail as StockAdjustmentDetail);
                entityDetailId = entityDetail.StockAdjustmentDetailId;
                unitCost = entityDetail.UnitCost;
                unitPrice = 0;
                isItemCancelled = entityDetail.IsItemCancelled;


            }

            if (stockHeader is StockConversion)
            {
                StockConversion header = stockHeader as StockConversion;
                documentId = header.DocumentId;
                entityId = header.StockConversionId;
                transactionId = Convert.ToInt32(header.TransactionId);
                isCancelled = header.IsCancelled;
                hostBranchId = header.HostBranchId;
                providerId = header.ProviderId;
                customerId = header.CustomerId;
                branchId = header.BranchId;
                personnelId = header.PersonnelId;
                memberId = header.MemberId;
                subsidiaryAccountId = header.SubsidiaryAccountId;
                contactId = header.ContactId;
                departmentId = header.DepartmentId;
                divisionId = header.DivisionId;
                sectionId = header.SectionId;
                transactionDate = header.TransactionDate;

                StockConversionOutDetail entityDetail = (stockDetail as StockConversionOutDetail);
                entityDetailId = entityDetail.StockConversionOutDetailId;
                unitCost = entityDetail.UnitCost;
                unitPrice = entityDetail.UnitPrice;
                isItemCancelled = entityDetail.IsItemCancelled;
                //purchaseOrderStockId = entityDetail.PurchaseOrderStockId;


            }

            Warehouse wareHouse = Warehouse.GetByWarehouseId((int)stockInventory.WarehouseId, session);
            DocumentInfoView docInfo = DocumentInfoView.GetByDocumentId(documentId, session);


            XPCollection items = null;

            if (stockDetail is DeliveryDetail)
                items = ItemTracking.GetByDeliveryDetailId(entityDetailId, session);

            if (stockDetail is StockIssuanceDetail)
                items = ItemTracking.GetByStockIssuanceDetailId(entityDetailId, session);

            if (stockDetail is JobOrderDetail)
                items = ItemTracking.GetByJobOrderDetailId(entityDetailId, session);

            if (stockDetail is SalesDetail)
                items = ItemTracking.GetBySalesDetailId(entityDetailId, session);

            if (stockDetail is StockAdjustmentDetail)
                items = ItemTracking.GetByStockAdjustmentDetailId(entityDetailId, session);


            if (stockDetail is StockConversionOutDetail)
                items = ItemTracking.GetByStockConversionOutDetailId(entityDetailId, session);

            if (stockDetail is StockConversionInDetail)
                items = ItemTracking.GetByStockConversionInDetailId(entityDetailId, session);


            if (stockDetail is PurchaseReturnDetail)
                items = ItemTracking.GetByPurchaseReturnDetailId(entityDetailId, session);


            if (stockDetail is SalesReturnDetail)
                items = ItemTracking.GetBySalesReturnDetailId(entityDetailId, session);



            bool hasItemsToRemove = false;
            string itemsToRemove = "";

            if (items.Count > 0)
                //check if there are items to remove
                foreach (ItemTracking itm in items)
                {
                    var isExist = serialNumbers.Contains(itm.SerialNumber);

                    if (!isExist)
                    {
                        // itm.Delete();
                        itemsToRemove += (itemsToRemove != string.Empty ? "," : "") + itm.SerialNumber;
                        hasItemsToRemove = true;
                    }
                }

            if (hasItemsToRemove)
            {
                var deletedSerialNumber = itemsToRemove.Split(',');
                if (deletedSerialNumber.Length > 0)
                {
                    for (int i = 0; i < deletedSerialNumber.Length; i++)
                    {
                        Enterprise.Types.GeneratedTypes.XPO.ItemTracking itm = Types.GeneratedTypes.XPO.ItemTracking.GetByStockIdAndSerialNumber(stock.StockId, deletedSerialNumber[i].ToString().Trim(), session);

                        Branch sourceBranch = null;
                        if (itm.HostBranchId != null)
                            sourceBranch = Branch.GetByBranchId((int)itm.HostBranchId, session) as Branch;

                        Provider provider = null;
                        if (itm.ProviderId != null)
                            provider = Provider.GetByProviderId((int)itm.ProviderId, session);

                        Enterprise.Types.GeneratedTypes.XPO.ItemTrackingLedger itmLedger = null;

                        if (itm.LastItemTrackingLedgerId > 0)
                            itmLedger = Types.GeneratedTypes.XPO.ItemTrackingLedger.GetByItemTrackingLedgerId(itm.LastItemTrackingLedgerId, session: session);

                        if (itmLedger == null)
                            itmLedger = new Types.GeneratedTypes.XPO.ItemTrackingLedger(session);

                        //itmLedger.ItemTrackingId.ItemTrackingId = itm.ItemTrackingId;
                        itmLedger.ItemTrackingId = itm;

                        if (stockHeader is Delivery)
                        {
                            itmLedger.TransactionDate = transactionDate;
                            itmLedger.DeliveryDetailId = entityDetailId;
                        }

                        if (stockHeader is StockIssuance)
                        {
                            itmLedger.TransactionDate = (stockHeader as StockIssuance).TransactionDate;
                            itmLedger.StockIssuanceDetailId = entityDetailId;
                        }

                        if (stockHeader is JobOrder)
                        {
                            itmLedger.TransactionDate = (stockHeader as JobOrder).TransactionDate;
                            itmLedger.JobOrderDetailId = entityDetailId;
                        }

                        if (stockHeader is SalesHeader)
                        {
                            itmLedger.TransactionDate = (stockHeader as SalesHeader).TransactionDate;
                            itmLedger.SalesDetailId = entityDetailId;
                        }

                        if (stockHeader is StockAdjustment)
                        {
                            itmLedger.TransactionDate = transactionDate;
                            itmLedger.StockAdjustmentDetailId = entityDetailId;
                        }

                        if (stockHeader is StockConversion)
                        {
                            itmLedger.TransactionDate = transactionDate;
                            itmLedger.StockConversionOutDetailId = entityDetailId;
                        }

                        if (stockHeader is PurchaseReturn)
                        {
                            itmLedger.TransactionDate = (stockHeader as PurchaseReturn).TransactionDate;
                            itmLedger.PurchaseReturnDetailId = entityDetailId;
                        }

                        if (stockHeader is SalesReturn)
                        {
                            itmLedger.TransactionDate = (stockHeader as SalesReturn).TransactionDate;
                            itmLedger.SalesReturnDetailId = entityDetailId;
                        }

                        itmLedger.DocumentId = documentId;
                        itmLedger.TransactionLogId = (int)transactionId; // Enterprise.Types.Generated.XPO.Enterprise.TransactionLog.GetByTransactionLogId((int)stockReceipt.TransactionId);

                        if (provider != null)
                            itmLedger.ItemTransactionDescription = "Removed during edit at " + wareHouse.Location.Trim() + ", " + transactionDate.ToLongDateString() + " " + transactionDate.ToShortTimeString() + " from " + sourceName.Trim() + " " + docInfo.DocNo;
                        if (sourceBranch != null)
                            itmLedger.ItemTransactionDescription = "Removed during edit at " + wareHouse.Location.Trim() + ", " + transactionDate.ToLongDateString() + " " + transactionDate.ToShortTimeString() + " from " + sourceBranch.BranchCode.Trim() + " " + docInfo.DocNo;

                        itmLedger.HostBranchId = hostBranchId;
                        itmLedger.StockInventoryId = stockInventory.StockInventoryId;

                        itmLedger.Save();
                        itmLedger.Reload();

                        //Save TrackingLedgerId to item track
                        itm.LastItemTrackingLedgerId = itmLedger.ItemTrackingLedgerId;
                        itm.ItemStatusId = ItemTrackingStatus.GetByStatusId(Convert.ToInt32(Enterprise.Controls.Globals.ItemStatus.ForSale), session);

                        itm.Save();
                        itm.Reload();

                        //   itm.Delete();


                    }

                    // session.PurgeDeletedObjects();
                }
            }

            if (serialNumbers != null)
            {
                string[] serialNumber;
                string itemLocation = "";
                if (serialNumbers != string.Empty)
                {
                    serialNumber = serialNumbers.Split(',');
                    if (serialNumber.Length > 0)
                    {
                        for (int i = 0; i < serialNumber.Length; i++)
                        {
                            Enterprise.Types.GeneratedTypes.XPO.ItemTracking itm = Types.GeneratedTypes.XPO.ItemTracking.GetByStockIdAndSerialNumber(stockInventory.StockId, serialNumber[i].ToString().Trim(), session);
                            if (itm != null)
                            {
                                string Desc = "";
                                //item is not cancelled
                                if (!isItemCancelled)
                                {

                                    if (stockDetail is DeliveryDetail)
                                        itm.DeliveryDetailId = entityDetailId;

                                    if (stockDetail is StockIssuanceDetail)
                                        itm.StockIssuanceDetailId = entityDetailId;

                                    if (stockDetail is JobOrderDetail)
                                        itm.JobOrderDetailId = entityDetailId;

                                    if (stockDetail is SalesDetail)
                                        itm.SalesDetailId = entityDetailId;

                                    if (stockDetail is StockAdjustmentDetail)
                                        itm.StockAdjustmentDetailId = entityDetailId;

                                    if (stockDetail is StockConversionOutDetail)
                                        itm.StockConversionOutDetailId = entityDetailId;

                                    if (stockDetail is SalesReturnDetail)
                                        itm.SalesReturnDetailId = entityDetailId;

                                    if (stockDetail is PurchaseReturnDetail)
                                        itm.PurchaseReturnDetailId = entityDetailId;


                                    itm.CustomerId = customerId;
                                    itm.ProviderId = providerId;
                                    itm.SubsidiaryAccountId = subsidiaryAccountId;
                                    itm.HostBranchId = Enterprise.Controls.Globals.DefaultBranch.BranchId;
                                    itm.BranchId = branchId;
                                    itm.ClientId = clientId;
                                    itm.MemberId = memberId;
                                    itm.ContactId = contactId;
                                    itm.PersonnelId = personnelId;
                                    itm.DepartmentId = departmentId;
                                    itm.DivisionId = divisionId;
                                    itm.SectionId = sectionId;

                                    itm.UnitPrice = Convert.ToDecimal(unitPrice);
                                    itm.ItemStatusId = ItemTrackingStatus.GetByStatusId(id: Convert.ToInt32(itemStatus), itm.Session);
                                    itm.LoggedPersonnelId = Enterprise.Controls.Globals.LoggedPersonnel.PersonnelId;

                                    if (stockMovementLedgerId != null)
                                        itm.StockMovementLedgerId = stockMovementLedgerId;
                                    else
                                        itm.StockMovementLedgerId = stockInventory.LastStockMovementId;

                                    Desc = "";

                                    if (MergeIntoStockRow != null)
                                    {
                                        Stock mergeStock = Stock.GetByStockId(Convert.ToInt32(MergeIntoStockRow["StockId"]), session: session);
                                        string mergeSN = string.Empty;

                                        if (!Convert.IsDBNull(MergeIntoStockRow["SerialNumbers"]))
                                            mergeSN = Convert.ToString(MergeIntoStockRow["SerialNumbers"]);

                                        Desc = "Merged Into Inventory#: " + Convert.ToString(stockInventory.StockInventoryId) + ", " + mergeStock.Description.Trim() + (!string.IsNullOrEmpty(mergeSN) ? "SN: " + mergeSN : "") + ", " + transactionDate.ToLongDateString() + " " + transactionDate.ToShortTimeString() + " by " + Branch.GetByBranchId((int)hostBranchId).BranchCode + " " + docInfo.DocNo;

                                        itemLocation = "Inventory#: " + Convert.ToString(stockInventory.StockInventoryId) + ", " + mergeStock.Description.Trim() + (!string.IsNullOrEmpty(mergeSN) ? "SN: " + mergeSN : "");
                                    }


                                    // var doc = DocumentInfoView.GetByDocumentId(deliveryHeader.DocumentId);
                                    Customer customer;

                                    string itemAction = string.Empty;
                                    if (stockHeader is SalesHeader)
                                        itemAction = "Sold to ";
                                    if (stockHeader is Delivery)
                                        itemAction = "Delivered to ";

                                    if (isSalesReturn || isPurchaseReturn || isStockReturn)
                                    {
                                        itemAction = "Returned ";
                                    }



                                    if (itm.CustomerId != null)
                                        if (itm.CustomerId > 0)
                                        {
                                            customer = Customer.GetByCustomerId((int)itm.CustomerId, session);
                                            //itm.ItemStatusId.ItemStatusId = (int)Enterprise.Controls.Globals.ItemStatus.Sold;
                                            Desc = $"{itemAction} " + customer.CustomerName.Trim() + ", " + transactionDate.ToLongDateString() + " " + transactionDate.ToShortTimeString() + " by " + docInfo.DocNo;
                                            itm.EntityName = customer.CustomerName;
                                            itemLocation = "Customer";
                                        }

                                    Branch branch;
                                    if (itm.BranchId != null)
                                        if (itm.BranchId > 0)
                                        {
                                            branch = Branch.GetByBranchId((int)itm.BranchId);
                                            //itm.ItemStatusId.ItemStatusId = (int)Enterprise.Controls.Globals.ItemStatus.Transferred;
                                            Desc = $"{itemAction} " + branch.BranchCode.Trim() + ", " + transactionDate.ToLongDateString() + " " + transactionDate.ToShortTimeString() + " by " + docInfo.DocNo;
                                            itm.EntityName = branch.BranchCode;
                                            itemLocation = "In-Transit";
                                        }

                                    Personnel personnel;
                                    if (itm.PersonnelId != null)
                                        if (itm.PersonnelId > 0)
                                        {
                                            personnel = Personnel.GetByPersonnelId((int)itm.PersonnelId);
                                            //itm.ItemStatusId.ItemStatusId = (int)Enterprise.Controls.Globals.ItemStatus.IssuedToPersonnel;
                                            Desc = "Issued/Assigned/Sold to " + personnel.FullNameWithLastNameFirstFullMiddle().Trim() + ", " + transactionDate.ToLongDateString() + " " + transactionDate.ToShortTimeString() + " by " + docInfo.DocNo;
                                            itm.EntityName = personnel.FullNameWithMiddleInitial();
                                            itemLocation = "Personnel";
                                        }

                                    Contact Contact;
                                    if (itm.ContactId != null)
                                        if (itm.ContactId > 0)
                                        {
                                            Contact = Contact.GetByContactId((int)itm.ContactId);
                                            // itm.ItemStatusId.ItemStatusId = (int)Enterprise.Controls.Globals.ItemStatus.Sold;

                                            Desc = $"{itemAction} " + Contact.FullNameWithLastNameFirstFullMiddle().Trim() + ", " + transactionDate.ToLongDateString() + " " + transactionDate.ToShortTimeString() + " by " + docInfo.DocNo;
                                            itm.EntityName = Contact.ContactName;
                                            itemLocation = itm.EntityName;
                                        }
                                    Client Client;
                                    if (itm.ClientId != null)
                                        if (itm.ClientId > 0)
                                        {
                                            Client = Client.GetByClientId((int)itm.ClientId);
                                            // itm.ItemStatusId.ItemStatusId = (int)Enterprise.Controls.Globals.ItemStatus.Sold;
                                            Desc = $"{itemAction} " + Client.FullNameWithLastNameFirstFullMiddle().Trim() + ", " + transactionDate.ToLongDateString() + " " + transactionDate.ToShortTimeString() + " by " + docInfo.DocNo;
                                            itm.EntityName = Client.ClientName;
                                            itemLocation = itm.EntityName;
                                        }

                                    Member Member;
                                    if (itm.MemberId != null)
                                        if (itm.MemberId > 0)
                                        {
                                            Member = Member.GetByMemberId((int)itm.MemberId);
                                            // itm.ItemStatusId.ItemStatusId = (int)Enterprise.Controls.Globals.ItemStatus.Sold;
                                            Desc = $"{itemAction} " + Member.FullNameWithLastNameFirstFullMiddle().Trim() + ", " + transactionDate.ToLongDateString() + " " + transactionDate.ToShortTimeString() + " by " + docInfo.DocNo;
                                            itm.EntityName = Member.MemberName;
                                            itemLocation = itm.EntityName;
                                        }

                                    Provider Provider;
                                    if (itm.ProviderId != null)
                                        if (itm.ProviderId > 0)
                                        {
                                            Provider = Provider.GetByProviderId((int)itm.ProviderId);
                                            //itm.ItemStatusId.ItemStatusId = (int)Enterprise.Controls.Globals.ItemStatus.ReturnedToSupplier;
                                            Desc = $"{itemAction} " + Provider.ProviderName.Trim() + ", " + transactionDate.ToLongDateString() + " " + transactionDate.ToShortTimeString() + " by " + docInfo.DocNo;
                                            itm.EntityName = Provider.ProviderName;
                                            itemLocation = "Supplier";
                                        }

                                    SubsidiaryAccount subsidiary;
                                    if (itm.SubsidiaryAccountId != null)
                                        if (itm.SubsidiaryAccountId > 0)
                                        {
                                            subsidiary = SubsidiaryAccount.GetBySubsidiaryAccountId((int)itm.SubsidiaryAccountId, session);
                                            //itm.ItemStatusId.ItemStatusId = (int)Enterprise.Controls.Globals.ItemStatus.Sold;
                                            Desc = $"{itemAction} " + subsidiary.AccountName.Trim() + ", " + transactionDate.ToLongDateString() + " " + transactionDate.ToShortTimeString() + " by " + docInfo.DocNo;
                                            itm.EntityName = subsidiary.AccountName;
                                            itemLocation = "Subsidiary";
                                        }

                                        //if stock return 
                                        else if (isSalesReturn || isStockReturn)
                                        {
                                            itemLocation = Enterprise.Controls.Globals.DefaultBranch.BranchCode;
                                            itm.EntityName = Enterprise.Controls.Globals.DefaultBranch.BranchCode;

                                        }


                                    itm.Save();
                                    itm.Reload();
                                }

                                //item is cancelled
                                else
                                {
                                    itm.DeliveryDetailId = null;
                                    itm.CustomerId = customerId;
                                    itm.ProviderId = providerId;
                                    itm.HostBranchId = Enterprise.Controls.Globals.DefaultBranch.BranchId;
                                    itm.BranchId = branchId;
                                    itm.ClientId = clientId;
                                    itm.MemberId = memberId;
                                    itm.ContactId = contactId;
                                    itm.PersonnelId = personnelId;
                                    itm.SubsidiaryAccountId = subsidiaryAccountId;


                                    itm.UnitPrice = Convert.ToDecimal(unitPrice);
                                    itm.ItemStatusId = ItemTrackingStatus.GetByStatusId(Convert.ToInt32(itemStatus), itm.Session);

                                    if (stockMovementLedgerId != null)
                                        itm.StockMovementLedgerId = stockMovementLedgerId;
                                    else
                                        itm.StockMovementLedgerId = stockInventory.LastStockMovementId;

                                    itm.LoggedPersonnelId = Enterprise.Controls.Globals.LoggedPersonnel.PersonnelId;
                                    Desc = "";

                                    //var doc = DocumentInfoView.GetByDocumentId(deliveryHeader.DocumentId);
                                    Customer customer;

                                    string itemAction = string.Empty;
                                    if (stockHeader is SalesHeader)
                                        itemAction = "Sales Transaction Cancelled";
                                    if (stockHeader is Delivery)
                                        itemAction = "Cancelled";
                                    if (stockHeader is SalesReturn)
                                        itemAction = "Sales Return Cancelled";
                                    if (stockHeader is PurchaseReturn)
                                        itemAction = "Purchase Return Cancelled";

                                    if (itm.CustomerId != null)
                                        if (itm.CustomerId > 0)
                                        {
                                            customer = Customer.GetByCustomerId((int)itm.CustomerId, session);
                                            //itm.ItemStatusId.ItemStatusId = (int)Enterprise.Controls.Globals.ItemStatus.Sold;
                                            Desc = $"{itemAction}, " + customer.CustomerName.Trim() + ", " + transactionDate.ToLongDateString() + " " + transactionDate.ToShortTimeString() + " by " + docInfo.DocNo;
                                            itm.EntityName = customer.CustomerName;
                                            itemLocation = Enterprise.Controls.Globals.DefaultBranch.BranchCode;

                                        }



                                    Provider provider;
                                    if (itm.ProviderId != null)
                                        if (itm.ProviderId > 0)
                                        {
                                            provider = Enterprise.Types.GeneratedTypes.XPO.Provider.GetByProviderId((int)itm.ProviderId, session);
                                            //itm.ItemStatusId.ItemStatusId = (int)Enterprise.Controls.Globals.ItemStatus.Sold;
                                            Desc = $"{itemAction}, " + provider.ProviderName.Trim() + ", " + transactionDate.ToLongDateString() + " " + transactionDate.ToShortTimeString() + " by " + docInfo.DocNo;
                                            itm.EntityName = provider.ProviderName;

                                        }

                                    Branch branch;
                                    if (itm.BranchId != null)
                                        if (itm.BranchId > 0)
                                        {
                                            branch = Branch.GetByBranchId((int)itm.BranchId);
                                            //itm.ItemStatusId.ItemStatusId = (int)Enterprise.Controls.Globals.ItemStatus.Transferred;
                                            itm.EntityName = branch.BranchCode;
                                            if (stockHeader is Delivery)
                                            {
                                                Desc = $"{itemAction}, " + branch.BranchCode.Trim() + ", " + transactionDate.ToLongDateString() + " " + transactionDate.ToShortTimeString() + " by " + docInfo.DocNo;
                                                // itemLocation = "In-Transit";
                                            }
                                        }


                                    Personnel personnel;
                                    if (itm.PersonnelId != null)
                                        if (itm.PersonnelId > 0)
                                        {
                                            personnel = Personnel.GetByPersonnelId((int)itm.PersonnelId);
                                            //itm.ItemStatusId.ItemStatusId = (int)Enterprise.Controls.Globals.ItemStatus.IssuedToPersonnel;
                                            Desc = $"{itemAction}, " + personnel.FullNameWithLastNameFirstFullMiddle().Trim() + ", " + transactionDate.ToLongDateString() + " " + transactionDate.ToShortTimeString() + " by " + docInfo.DocNo;
                                            itm.EntityName = personnel.FullNameWithMiddleInitial();
                                            //itemLocation = "Personnel";
                                        }

                                    Contact Contact;
                                    if (itm.ContactId != null)
                                        if (itm.ContactId > 0)
                                        {
                                            Contact = Contact.GetByContactId((int)itm.ContactId);
                                            // itm.ItemStatusId.ItemStatusId = (int)Enterprise.Controls.Globals.ItemStatus.Sold;

                                            Desc = $"{itemAction}, " + Contact.FullNameWithLastNameFirstFullMiddle().Trim() + ", " + transactionDate.ToLongDateString() + " " + transactionDate.ToShortTimeString() + " by " + docInfo.DocNo;
                                            itm.EntityName = Contact.ContactName;
                                            //itemLocation = itm.EntityName;
                                        }
                                    Client Client;
                                    if (itm.ClientId != null)
                                        if (itm.ClientId > 0)
                                        {
                                            Client = Client.GetByClientId((int)itm.ClientId);
                                            // itm.ItemStatusId.ItemStatusId = (int)Enterprise.Controls.Globals.ItemStatus.Sold;
                                            Desc = $"{itemAction}, " + Client.FullNameWithLastNameFirstFullMiddle().Trim() + ", " + transactionDate.ToLongDateString() + " " + transactionDate.ToShortTimeString() + " by " + docInfo.DocNo;
                                            itm.EntityName = Client.ClientName;
                                            //itemLocation = itm.EntityName;
                                        }

                                    Member Member;
                                    if (itm.MemberId != null)
                                        if (itm.MemberId > 0)
                                        {
                                            Member = Member.GetByMemberId((int)itm.MemberId);
                                            // itm.ItemStatusId.ItemStatusId = (int)Enterprise.Controls.Globals.ItemStatus.Sold;
                                            Desc = $"{itemAction}, " + Member.FullNameWithLastNameFirstFullMiddle().Trim() + ", " + transactionDate.ToLongDateString() + " " + transactionDate.ToShortTimeString() + " by " + docInfo.DocNo;
                                            itm.EntityName = Member.MemberName;
                                            //itemLocation = itm.EntityName;
                                        }

                                    Provider Provider;
                                    if (itm.ProviderId != null)
                                        if (itm.ProviderId > 0)
                                        {
                                            Provider = Provider.GetByProviderId((int)itm.ProviderId);
                                            //itm.ItemStatusId.ItemStatusId = (int)Enterprise.Controls.Globals.ItemStatus.ReturnedToSupplier;
                                            Desc = $"{itemAction}, " + Provider.ProviderName.Trim() + ", " + transactionDate.ToLongDateString() + " " + transactionDate.ToShortTimeString() + " by " + docInfo.DocNo;
                                            itm.EntityName = Provider.ProviderName;
                                            //itemLocation = "Supplier";
                                        }

                                    SubsidiaryAccount subsidiary;
                                    if (itm.SubsidiaryAccountId != null)
                                        if (itm.SubsidiaryAccountId > 0)
                                        {
                                            subsidiary = SubsidiaryAccount.GetBySubsidiaryAccountId((int)itm.SubsidiaryAccountId, session);
                                            //itm.ItemStatusId.ItemStatusId = (int)Enterprise.Controls.Globals.ItemStatus.Sold;
                                            Desc = $"{itemAction}, " + subsidiary.AccountName.Trim() + ", " + transactionDate.ToLongDateString() + " " + transactionDate.ToShortTimeString() + " by " + docInfo.DocNo;
                                            itm.EntityName = subsidiary.AccountName;
                                            //itemLocation = "Subsidiary";
                                        }

                                    Department Department;
                                    if (itm.DepartmentId != null)
                                        if (itm.DepartmentId > 0)
                                        {
                                            Department = Department.GetByDepartmentId((int)itm.DepartmentId);
                                            // itm.ItemStatusId.ItemStatusId = (int)Enterprise.Controls.Globals.ItemStatus.Sold;
                                            Desc = $"{itemAction}, {Department.DepartmentName}, {transactionDate.ToLongDateString()}, {transactionDate.ToShortTimeString()} by {docInfo.DocNo}";
                                            itm.EntityName = Department.DepartmentName;
                                            //itemLocation = itm.EntityName;
                                        }

                                    Division Division;
                                    if (itm.DivisionId != null)
                                        if (itm.DivisionId > 0)
                                        {
                                            Division = Division.GetByDivisionId((int)itm.DivisionId);
                                            // itm.ItemStatusId.ItemStatusId = (int)Enterprise.Controls.Globals.ItemStatus.Sold;
                                            Desc = $"{itemAction}, {Division.DivisionName}, {transactionDate.ToLongDateString()}, {transactionDate.ToShortTimeString()} by {docInfo.DocNo}";
                                            itm.EntityName = Division.DivisionName;
                                            //itemLocation = itm.EntityName;
                                        }

                                    Section Section;
                                    if (itm.SectionId != null)
                                        if (itm.SectionId > 0)
                                        {
                                            Section = Section.GetBySectionId((int)itm.SectionId);
                                            // itm.ItemStatusId.ItemStatusId = (int)Enterprise.Controls.Globals.ItemStatus.Sold;
                                            Desc = $"{itemAction}, {Section.SectionName}, {transactionDate.ToLongDateString()}, {transactionDate.ToShortTimeString()} by {docInfo.DocNo}";
                                            itm.EntityName = Section.SectionName;
                                            //itemLocation = itm.EntityName;
                                        }

                                    itemLocation = Enterprise.Controls.Globals.DefaultBranch.BranchCode;


                                    itm.Save();
                                    itm.Reload();
                                }


                                //Warehouse wareHouse = Warehouse.GetByWarehouseId((int)stockInventory.WarehouseId, session);

                                bool isEditDR = false;
                                Enterprise.Types.GeneratedTypes.XPO.ItemTrackingLedger itmLedger = null;
                                itmLedger = Enterprise.Types.GeneratedTypes.XPO.ItemTrackingLedger.GetByItemTrackingIdAndDeliveryDetailId(itm.ItemTrackingId, entityDetailId, session);
                                if (itmLedger == null)
                                    itmLedger = new Types.GeneratedTypes.XPO.ItemTrackingLedger(session);
                                else
                                    isEditDR = true; //used to save Last tracking ledger Id

                                // itmLedger.ItemTrackingId.ItemStatusId.ItemStatusId = itm.ItemTrackingId;
                                if (!isEditDR)
                                    itmLedger.ItemTrackingId = Types.GeneratedTypes.XPO.ItemTracking.GetByItemTrackingId(itm.ItemTrackingId, session: session);

                                itmLedger.TransactionDate = transactionDate;
                                itmLedger.DocumentId = documentId;
                                itmLedger.TransactionLogId = (int)transactionId; // Enterprise.Types.Generated.XPO.Enterprise.TransactionLog.GetByTransactionLogId((int)stockReceipt.TransactionId);
                                itmLedger.ItemTransactionDescription = Desc;
                                itmLedger.HostBranchId = hostBranchId;
                                itmLedger.StockInventoryId = stockInventory.StockInventoryId;

                                if (stockDetail is DeliveryDetail)
                                    itmLedger.DeliveryDetailId = entityDetailId;
                                if (stockDetail is StockIssuanceDetail)
                                    itmLedger.StockIssuanceDetailId = entityDetailId;

                                if (stockDetail is JobOrderDetail)
                                    itmLedger.JobOrderDetailId = entityDetailId;

                                if (stockDetail is SalesDetail)
                                    itmLedger.SalesDetailId = entityDetailId;

                                if (stockDetail is StockAdjustmentDetail)
                                    itmLedger.StockAdjustmentDetailId = entityDetailId;

                                if (stockDetail is StockConversionOutDetail)
                                    itmLedger.StockConversionOutDetailId = entityDetailId;

                                if (stockDetail is SalesReturnDetail)
                                    itmLedger.SalesReturnDetailId = entityDetailId;

                                if (stockDetail is PurchaseReturnDetail)
                                    itmLedger.PurchaseReturnDetailId = entityDetailId;

                                itmLedger.ItemLocation = itemLocation;

                                itmLedger.Save();
                                itmLedger.Reload();
                                //Save TrackingLedgerId to item track
                                if (!isEditDR)
                                {
                                    itm.LastItemTrackingLedgerId = itmLedger.ItemTrackingLedgerId;
                                    itm.Save();
                                    itm.Reload();
                                }
                            }
                        }
                    }
                }
            }

        }




        /*
        public static void UpdateItemTracking(Stock stock, StockInventory stockInventory, string serialNumbers, StockConversion issueHeader, StockConversionDetail issueDetail, ItemStatus itemStatus, Session session = null)
        {
            if (session == null)
                session = new Session();

            var items = ItemTracking.GetByStockConversionInDetailId(issueDetail.StockConversionInDetailId, session);
            bool hasItemsToRemove = false;
            string itemsToRemove = "";
            if (items.Count > 0)
                foreach (ItemTracking itm in items)
                {
                    var isExist = serialNumbers.Contains(itm.SerialNumber);

                    if (!isExist)
                    {
                        // itm.Delete();
                        itemsToRemove += (itemsToRemove != string.Empty ? "," : "") + itm.SerialNumber;
                        hasItemsToRemove = true;
                    }
                }


            if (hasItemsToRemove)
            {
                var deletedSerialNumber = itemsToRemove.Split(',');
                if (deletedSerialNumber.Length > 0)
                {
                    for (int i = 0; i < deletedSerialNumber.Length; i++)
                    {
                        Enterprise.Types.GeneratedTypes.XPO.ItemTracking itm = Types.GeneratedTypes.XPO.ItemTracking.GetByStockIdAndSerialNumber(stock.StockId, deletedSerialNumber[i].ToString().Trim(), session);

                        Branch sourceBranch = null;
                        if (itm.HostBranchId != null)
                            sourceBranch = Branch.GetByBranchId((int)itm.HostBranchId, session) as Branch;

                        Provider provider = null;
                        if (itm.ProviderId != null)
                            provider = Provider.GetByProviderId((int)itm.ProviderId, session);

                        Warehouse wareHouse = Warehouse.GetByWarehouseId((int)stockInventory.WarehouseId, session);
                        DocumentInfoView doc = DocumentInfoView.GetByDocumentId(issueHeader.DocumentId, session);

                        Enterprise.Types.GeneratedTypes.XPO.ItemTrackingLedger itmLedger = null;


                        if (itm.LastItemTrackingLedgerId > 0)
                            itmLedger = Types.GeneratedTypes.XPO.ItemTrackingLedger.GetByItemTrackingLedgerId(itm.LastItemTrackingLedgerId, session: session);

                        if (itmLedger == null)
                            itmLedger = new Types.GeneratedTypes.XPO.ItemTrackingLedger(session);

                        //itmLedger.ItemTrackingId.ItemTrackingId = itm.ItemTrackingId;
                        itmLedger.ItemTrackingId = itm;
                        itmLedger.TransactionDate = issueHeader.TransactionDate;
                        itmLedger.DocumentId = issueHeader.DocumentId;
                        itmLedger.TransactionLogId = (int)issueHeader.TransactionId; // Enterprise.Types.Generated.XPO.Enterprise.TransactionLog.GetByTransactionLogId((int)stockReceipt.TransactionId);

                        if (provider != null)
                            itmLedger.ItemTransactionDescription = "Removed during edit at " + wareHouse.Location.Trim() + ", " + issueHeader.TransactionDate.ToLongDateString() + " " + issueHeader.TransactionDate.ToShortTimeString() + " from " + provider.ProviderName.Trim() + " " + doc.DocNo;
                        if (sourceBranch != null)
                            itmLedger.ItemTransactionDescription = "Removed during edit at " + wareHouse.Location.Trim() + ", " + issueHeader.TransactionDate.ToLongDateString() + " " + issueHeader.TransactionDate.ToShortTimeString() + " from " + sourceBranch.BranchCode.Trim() + " " + doc.DocNo;
                        itmLedger.StockInventoryId = stockInventory.StockInventoryId;
                        itmLedger.ItemLocation = wareHouse.Location;
                        itmLedger.HostBranchId = issueHeader.HostBranchId;
                        itmLedger.Save();
                        //Save TrackingLedgerId to item track
                        itm.LastItemTrackingLedgerId = itmLedger.ItemTrackingLedgerId;
                        itm.ItemStatusId = ItemTrackingStatus.GetByStatusId(Convert.ToInt32(Enterprise.Controls.Globals.ItemStatus.Removed), session);

                        itm.Save();

                        //   itm.Delete();


                    }
                }
            }



            if (serialNumbers != null)
            {
                string[] serialNumber;
                if (serialNumbers != string.Empty)
                {
                    serialNumber = serialNumbers.Split(',');
                    if (serialNumber.Length > 0)
                    {
                        for (int i = 0; i < serialNumber.Length; i++)
                        {
                            Enterprise.Types.GeneratedTypes.XPO.ItemTracking itm = Types.GeneratedTypes.XPO.ItemTracking.GetByStockIdAndSerialNumber(stockInventory.StockId, serialNumber[i].ToString().Trim(), session);

                            // var stockId = Stock.GetByStockId(stock.StockId,session);
                            //  itm.StockId = (int)stock.StockId;
                            //  if (stockInventory != null)
                            //      itm.StockInventoryId = stockInventory.StockInventoryId;
                            //  itm.SerialNumber = serialNumber[i].ToString().Trim();

                            if (itm != null)
                            {
                                itm.StockConversionInDetailId = issueDetail.StockConversionInDetailId;
                                //  itm.WarehouseId = stockInventory.WarehouseId;
                                //  itm.CustomerId = issueHeader.CustomerId;
                                //   itm.UnitPrice = issueDetail.UnitPrice;
                                //  itm.ItemDescription = stock.Description;
                                // itm.ItemStatusId.ItemStatusId = (int)itemStatus;
                                itm.StockMovementLedgerId = stockInventory.LastStockMovementId;
                                itm.LoggedPersonnelId = Enterprise.Controls.Globals.LoggedPersonnel.PersonnelId;
                                itm.Save();
                                itm.Reload();

                                Customer customer = null;
                                if (itm.CustomerId != null)
                                    customer = Customer.GetByCustomerId((int)itm.CustomerId, session);
                                Warehouse wareHouse = Warehouse.GetByWarehouseId((int)stockInventory.WarehouseId, session);
                                Enterprise.Types.GeneratedTypes.XPO.ItemTrackingLedger itmLedger = new Types.GeneratedTypes.XPO.ItemTrackingLedger(session);
                                itmLedger.ItemTrackingId = itm;
                                itmLedger.ItemTrackingId.ItemStatusId.ItemStatusId = itm.ItemTrackingId;
                                itmLedger.TransactionDate = issueHeader.TransactionDate;
                                itmLedger.DocumentId = issueHeader.DocumentId;
                                itmLedger.HostBranchId = issueHeader.HostBranchId;
                                var doc = DocumentInfoView.GetByDocumentId(issueHeader.DocumentId);
                                itmLedger.TransactionLogId = (int)issueHeader.TransactionId; // Enterprise.Types.Generated.XPO.Enterprise.TransactionLog.GetByTransactionLogId((int)stockReceipt.TransactionId);
                                                                                             // itmLedger.ItemTransactionDescription = "Issued to " + customer.CustomerName.Trim() + ", " + issueHeader.TransactionDate.ToLongDateString() + " " + issueHeader.TransactionDate.ToShortTimeString() + " sold by " + Branch.GetByBranchId((int)issueHeader.HostBranchId).BranchCode + " " + doc.DocNo;
                                itmLedger.ItemTransactionDescription = "Stock Conversion " + ", " + issueHeader.TransactionDate.ToLongDateString() + " " + issueHeader.TransactionDate.ToShortTimeString() + " by " + Branch.GetByBranchId((int)issueHeader.HostBranchId).BranchCode + " " + doc.DocNo;
                                itmLedger.StockInventoryId = stockInventory.StockInventoryId;
                                itmLedger.ItemLocation = wareHouse.Location;
                                itmLedger.Save();
                                itmLedger.Reload();
                                //Save TrackingLedgerId to item track
                                itm.LastItemTrackingLedgerId = itmLedger.ItemTrackingLedgerId;
                                itm.Save();
                                itm.Reload();
                            }
                        }
                    }
                }
            }
        }

*/


        #endregion "Item Tracking"



        #region "Undo"

        public static bool IsUndoable(StockReceipt stockReceipt)
        {
            bool IsUndoable = true;
            XPCollection rrEntries = StockReceiptDetail.GetByStockReceiptId(stockReceipt.StockReceiptId);
            if (rrEntries.Count > 0)
            {
                //foreach (StockReceiptDetail rrEntry in rrEntries)
                //{
                //    StockInventory inv = StockInventory.GetByInventoryId(Convert.ToInt32(rrEntry.InventoryId));
                //    if (inv != null)
                //        if (inv.LastStockMovementId == rrEntry.StockMovementId)
                //        { }
                //        else
                //        {
                //            IsUndoable = false;
                //            return IsUndoable;
                //            //  break;
                //        }
                //}

                if (IsUndoable)
                {
                    XPCollection jvLiquidationList = JV_Liquidation.GetByReferenceServiceDocumentId(stockReceipt.DocumentId);
                    if (jvLiquidationList.Count > 0)
                    {
                        foreach (JV_Liquidation jvLiquidation in jvLiquidationList)
                        {
                            VoucherHeader jv = VoucherHeader.GetByVoucherId((int)jvLiquidation.Liquidation_VoucherId);
                            if (jv != null)
                            {
                                if (!jv.IsCancelled)
                                {
                                    if (Globals.IsUndoable(VoucherHeader.GetByVoucherId(Convert.ToInt32(jv.VoucherId))))
                                    {
                                    }
                                    else
                                    {
                                        IsUndoable = false;
                                        return IsUndoable;
                                        // break;
                                    }
                                }
                                else
                                {
                                    IsUndoable = false;
                                    return IsUndoable;
                                    // break;
                                }
                            }
                        }
                    }


                    if (stockReceipt.AP_VoucherId != null)
                    {
                        if (Globals.IsUndoable(VoucherHeader.GetByVoucherId(Convert.ToInt32(stockReceipt.AP_VoucherId))))
                        { }
                        else
                        {
                            IsUndoable = false;
                            return IsUndoable;
                        }
                    }
                    if (stockReceipt.Freight_VoucherId != null)
                    {
                        if (Globals.IsUndoable(VoucherHeader.GetByVoucherId(Convert.ToInt32(stockReceipt.Freight_VoucherId))))
                        { }
                        else
                        {
                            IsUndoable = false;
                            return IsUndoable;
                        }
                    }
                    if (stockReceipt.AP_VoucherIds != null)
                    {
                        int[] APVouchers = Array.ConvertAll(stockReceipt.AP_VoucherIds.Split(','), int.Parse);
                        foreach (int voucherId in APVouchers)
                        {
                            if (Globals.IsUndoable(VoucherHeader.GetByVoucherId(Convert.ToInt32(voucherId))))
                            { }
                            else
                            {
                                IsUndoable = false;
                                return IsUndoable;
                                //break;
                            }
                        }
                    }


                }
            }

            return IsUndoable;
        }
        public static bool IsUndoable(Delivery deliveryReceipt)
        {
            bool IsUndoable = true;

            int salesHeaderId = SalesHeader.GetSalesHeaderIdByDeliveryId(deliveryReceipt);
            if (salesHeaderId > 0)
            {
                var salesHeader = SalesHeader.GetBySalesHeaderId(salesHeaderId);
                DocumentInfoView docInfo = null;
                if (salesHeader != null)
                {
                    docInfo = DocumentInfoView.GetByDocumentId(salesHeader.DocumentId);
                    MessageBox.Show("DR already taken by " + docInfo.DocNo);
                }
                IsUndoable = false;
                return IsUndoable;
            }

            XPCollection drEntries = DeliveryDetail.GetByDeliveryId(deliveryReceipt.DeliveryId);
            if (drEntries.Count > 0)
            {
                foreach (DeliveryDetail drEntry in drEntries)
                {
                    StockInventory inv = StockInventory.GetByInventoryId(Convert.ToInt32(drEntry.InventoryId));
                    if (inv != null)
                        if (inv.LastStockMovementId == drEntry.StockMovementId)
                        { }
                        else
                        {
                            IsUndoable = false;
                            return IsUndoable;
                            // break;
                        }
                }

                if (IsUndoable)
                {
                    if (Globals.IsUndoable(VoucherHeader.GetByVoucherId(Convert.ToInt32(deliveryReceipt.AR_VoucherId))))
                    { }
                    else
                    {
                        IsUndoable = false;
                        return IsUndoable;
                    }
                }
            }

            return IsUndoable;
        }
        public static bool IsUndoable(SalesHeader salesHeader)
        {
            bool IsUndoable = true;

            XPCollection salesEntries = SalesDetail.GetBySalesHeaderId(salesHeader.SalesHeaderId);
            if (salesEntries.Count > 0)
            {
                foreach (SalesDetail salesItemEntry in salesEntries)
                {
                    StockInventory inv = StockInventory.GetByInventoryId(Convert.ToInt32(salesItemEntry.InventoryId));
                    if (inv != null)
                        if (salesItemEntry.DeliveryDetailId == null)
                        {
                            if (inv.LastStockMovementId == salesItemEntry.StockMovementId)
                            { }
                            else
                            {
                                IsUndoable = false;
                                return IsUndoable;
                                // break;
                            }
                        }
                }
            }
            if (IsUndoable)
            {
                if (!salesHeader.SaleIsCash)
                {
                    var arTrade = AccountsReceivableTrade.GetBySalesHeaderId(salesHeader.SalesHeaderId);
                    if (arTrade != null)
                    {
                        VoucherHeader vHeader = VoucherHeader.GetByDocumentId(arTrade.DocumentId);
                        if (vHeader != null)
                        {
                            if (Globals.IsUndoable(VoucherHeader.GetByVoucherId(Convert.ToInt32(vHeader.VoucherId))))
                            { }
                            else
                            {
                                IsUndoable = false;
                                return IsUndoable;
                            }
                        }
                    }
                }
                else
                {


                }
            }


            return IsUndoable;
        }
        public static bool IsUndoable(VoucherHeader voucherHeader)
        {
            bool IsUndoable = true;
            if (voucherHeader != null)
            {
                XPCollection voucherDetailEntries = VoucherDetail.GetByVoucherId(voucherHeader.VoucherId);
                if (voucherDetailEntries.Count > 0)
                {
                    foreach (VoucherDetail voucherDetailEntry in voucherDetailEntries)
                    {
                        if (voucherDetailEntry.LedgerId != null)
                        {
                            if (voucherDetailEntry.CustomerId != null)
                            {
                                if (voucherDetailEntry.CustomerId > 0)
                                {
                                    var subCust = CustomerSubsidiaryAccount.GetByCustomerIdAndAccountId((int)voucherHeader.CustomerId, (int)voucherDetailEntry.AccountId);

                                    if (subCust != null)
                                        if (subCust.CustomerLedgerId == voucherDetailEntry.LedgerId)
                                        {

                                        }
                                        else
                                        {
                                            //if (subCust.CustomerLedgerId != 0)
                                            //{
                                            //    IsUndoable = false;
                                            //    var entity = Customer.GetByCustomerId((int)voucherDetailEntry.CustomerId);
                                            //    MessageBox.Show(entity.CustomerName + "'s target Ledger entry is not the last entry");
                                            //    return IsUndoable;
                                            //    //break;
                                            //}
                                        }

                                }
                            }

                            if (voucherDetailEntry.ContactId != null)
                            {
                                if (voucherDetailEntry.ContactId > 0)
                                {
                                    var subCust = ContactSubsidiaryAccount.GetByContactIdAndAccountId((int)voucherHeader.ContactId, (int)voucherDetailEntry.AccountId);

                                    if (subCust != null)
                                        if (subCust.ContactLedgerId == voucherDetailEntry.LedgerId)
                                        {

                                        }
                                        else
                                        {
                                            //if (subCust.ContactLedgerId != 0)
                                            //{
                                            //    IsUndoable = false;
                                            //    var entity = Contact.GetByContactId((int)voucherDetailEntry.ContactId);
                                            //    MessageBox.Show(entity.ContactName + "'s target Ledger entry is not the last entry");

                                            //    return IsUndoable;
                                            //    //break;
                                            //}
                                        }

                                }
                            }

                            if (voucherDetailEntry.PersonnelId != null)
                            {
                                if (voucherDetailEntry.PersonnelId > 0)
                                {
                                    var subCust = PersonnelSubsidiaryAccount.GetByPersonnelIdAndAccountId((int)voucherHeader.PersonnelId, (int)voucherDetailEntry.AccountId);

                                    if (subCust != null)
                                        if (subCust.PersonnelLedgerId == voucherDetailEntry.LedgerId)
                                        {

                                        }
                                        else
                                        {
                                            //if (subCust.PersonnelLedgerId != 0)
                                            //{
                                            //    IsUndoable = false;
                                            //    var entity = Personnel.GetByPersonnelId((int)voucherDetailEntry.PersonnelId);
                                            //    MessageBox.Show(entity.PersonName + "'s target Ledger entry is not the last entry");

                                            //    return IsUndoable;
                                            //    //break;
                                            //}
                                        }

                                }
                            }

                            if (voucherDetailEntry.ProviderId != null)
                            {
                                if (voucherDetailEntry.ProviderId > 0)
                                {
                                    var subCust = ProviderSubsidiaryAccount.GetByProviderIdAndAccountId((int)voucherHeader.ProviderId, (int)voucherDetailEntry.AccountId);

                                    if (subCust != null)
                                        if (subCust.ProviderLedgerId == voucherDetailEntry.LedgerId)
                                        {

                                        }
                                        else
                                        {
                                            //if (subCust.ProviderLedgerId != 0)
                                            //{
                                            //    IsUndoable = false;
                                            //    var entity = Provider.GetByProviderId((int)voucherDetailEntry.ProviderId);
                                            //    MessageBox.Show(entity.ProviderName + "'s target Ledger entry is not the last entry");

                                            //    return IsUndoable;
                                            //    //break;
                                            //}
                                        }

                                }
                            }

                            if (voucherDetailEntry.BranchId != null)
                            {
                                if (voucherDetailEntry.BranchId > 0)
                                {
                                    var subCust = BranchSubsidiaryAccount.GetByBranchIdAndAccountId((int)voucherHeader.BranchId, (int)voucherDetailEntry.AccountId);

                                    if (subCust != null)
                                        if (subCust.BranchLedgerId == voucherDetailEntry.LedgerId)
                                        {

                                        }
                                        else
                                        {
                                            //if (subCust.BranchLedgerId != 0)
                                            //{
                                            //    IsUndoable = false;
                                            //    var entity = Branch.GetByBranchId((int)voucherDetailEntry.BranchId);
                                            //    MessageBox.Show(entity.BranchName + "'s target Ledger entry is not the last entry");

                                            //    return IsUndoable;
                                            //}
                                            //break;
                                        }

                                }
                            }

                            if (voucherDetailEntry.MemberId != null)
                            {
                                if (voucherDetailEntry.MemberId > 0)
                                {
                                    var subCust = MemberSubsidiaryAccount.GetByMemberIdAndAccountId((int)voucherHeader.MemberId, (int)voucherDetailEntry.AccountId);

                                    if (subCust != null)
                                        if (subCust.MemberLedgerId == voucherDetailEntry.LedgerId)
                                        {

                                        }
                                        else
                                        {
                                            //if (subCust.MemberLedgerId != 0)
                                            //{
                                            //    IsUndoable = false;
                                            //    var entity = Member.GetByMemberId((int)voucherDetailEntry.MemberId);
                                            //    MessageBox.Show(entity.MemberName + "'s target Ledger entry is not the last entry");

                                            //    return IsUndoable;
                                            //    //break;
                                            //}
                                        }

                                }
                            }

                            if (voucherDetailEntry.SubsidiaryAccountId != null)
                            {
                                if (voucherDetailEntry.SubsidiaryAccountId > 0)
                                {
                                    var subCust = SubsidiaryAccount.GetBySubsidiaryAccountIdAndAccountId((int)voucherHeader.SubsidiaryAccountId, (int)voucherDetailEntry.AccountId);

                                    if (subCust != null)
                                        if (subCust.LastSubsidiaryAccountLedgerId == voucherDetailEntry.LedgerId)
                                        {

                                        }
                                        else
                                        {
                                            //if (subCust.LastSubsidiaryAccountLedgerId != 0)
                                            //{
                                            //    IsUndoable = false;
                                            //    var entity = SubsidiaryAccount.GetBySubsidiaryAccountId((int)voucherDetailEntry.SubsidiaryAccountId);
                                            //    MessageBox.Show(entity.AccountName + "'s target Ledger entry is not the last entry");

                                            //    return IsUndoable;
                                            //    //break;
                                            //}
                                        }

                                }
                            }

                            if (voucherDetailEntry.ClientId != null)
                            {
                                if (voucherDetailEntry.ClientId > 0)
                                {
                                    var subCust = ClientSubsidiaryAccount.GetByClientIdAndAccountId((int)voucherHeader.ClientId, (int)voucherDetailEntry.AccountId);

                                    if (subCust != null)
                                        if (subCust.ClientLedgerId == voucherDetailEntry.LedgerId)
                                        {

                                        }
                                        else
                                        {
                                            //if (subCust.ClientLedgerId != 0)
                                            //{
                                            //    IsUndoable = false;
                                            //    var entity = Client.GetByClientId((int)voucherDetailEntry.ClientId);
                                            //    MessageBox.Show(entity.ClientName + "'s target Ledger entry is not the last entry");

                                            //    return IsUndoable;
                                            //    //break;
                                            //}
                                        }
                                }
                            }

                            if (voucherDetailEntry.AccountsReceivableId != null)
                            {
                                if (voucherDetailEntry.AccountsReceivableId > 0)
                                {
                                    var arTrade = AccountsReceivableTrade.GetByAccountsReceivableTradeId((int)voucherDetailEntry.AccountsReceivableId);
                                    if (arTrade != null)
                                    {
                                        if (arTrade.Amount == voucherDetailEntry.Debit && arTrade.Balance == arTrade.Amount && arTrade.DocumentId == voucherHeader.DocumentId)
                                        {

                                        }
                                        else
                                        {
                                            IsUndoable = false;
                                            var docInfo = DocumentInfoView.GetByDocumentId(arTrade.DocumentId);
                                            //       var entity = Contact.GetByContactId((int)voucherDetailEntry.ContactId);
                                            MessageBox.Show(docInfo.DocNo + "'s target Ledger entry is not the last entry");

                                            return IsUndoable;
                                            //break;
                                        }
                                    }
                                }
                            }

                            if (voucherDetailEntry.AccountsReceivableNonTradeId != null)
                            {
                                if (voucherDetailEntry.AccountsReceivableNonTradeId > 0)
                                {
                                    var arNonTrade = AccountsReceivableNonTrade.GetByAccountsReceivableNonTradeId((int)voucherDetailEntry.AccountsReceivableNonTradeId);
                                    if (arNonTrade != null)
                                    {
                                        if (arNonTrade.Amount == voucherDetailEntry.Debit && arNonTrade.Balance == arNonTrade.Amount && arNonTrade.DocumentId == voucherHeader.DocumentId)
                                        {

                                        }
                                        else
                                        {
                                            IsUndoable = false;
                                            var docInfo = DocumentInfoView.GetByDocumentId(arNonTrade.DocumentId);
                                            //       var entity = Contact.GetByContactId((int)voucherDetailEntry.ContactId);
                                            MessageBox.Show(docInfo.DocNo + "'s target Ledger entry is not the last entry");

                                            return IsUndoable;
                                            //break;
                                        }
                                    }
                                }
                            }

                            if (voucherDetailEntry.AccountsPayableId != null)
                            {
                                if (voucherDetailEntry.AccountsPayableId > 0)
                                {
                                    var apTrade = AccountsPayableTrade.GetByAccountsPayableTradeId((int)voucherDetailEntry.AccountsPayableId);
                                    if (apTrade != null)
                                    {
                                        if (apTrade.Amount == voucherDetailEntry.Credit && apTrade.Balance == apTrade.Amount && apTrade.DocumentId == voucherHeader.DocumentId)
                                        {

                                        }
                                        else
                                        {
                                            IsUndoable = false;
                                            var docInfo = DocumentInfoView.GetByDocumentId(apTrade.DocumentId);
                                            //       var entity = Contact.GetByContactId((int)voucherDetailEntry.ContactId);
                                            MessageBox.Show(docInfo.DocNo + "'s target Ledger entry is not the last entry");

                                            return IsUndoable;
                                            //break;
                                        }
                                    }
                                }
                            }

                            if (voucherDetailEntry.AccountsPayableNonTradeId != null)
                            {
                                if (voucherDetailEntry.AccountsPayableNonTradeId > 0)
                                {
                                    var apNonTrade = AccountsPayableNonTrade.GetByAccountsPayableNonTradeId((int)voucherDetailEntry.AccountsPayableNonTradeId);
                                    if (apNonTrade != null)
                                    {
                                        if (apNonTrade.Amount == voucherDetailEntry.Credit & apNonTrade.Balance == apNonTrade.Amount && apNonTrade.DocumentId == voucherHeader.DocumentId)
                                        {

                                        }
                                        else
                                        {
                                            IsUndoable = false;
                                            var docInfo = DocumentInfoView.GetByDocumentId(apNonTrade.DocumentId);
                                            //       var entity = Contact.GetByContactId((int)voucherDetailEntry.ContactId);
                                            MessageBox.Show(docInfo.DocNo + "'s target Ledger entry is not the last entry");

                                            return IsUndoable;
                                            //break;
                                        }

                                    }
                                }
                            }
                        }
                    }
                }
            }
            return IsUndoable;
        }

        public static void UndoItemTracking<TStockDetail>(TStockDetail stockDetail, Session session = null) where TStockDetail : XPCustomObject, new()
        {
            if (session == null)
                session = new Session();

            string[] deletedSerialNumber = null;

            int? stockId = 0;

            if (stockDetail is StockReceiptDetail)
            {
                StockReceiptDetail entityDetail = (stockDetail as StockReceiptDetail);
                deletedSerialNumber = entityDetail.SerialNumbers.Split(',');
                stockId = entityDetail.StockId;
            }

            if (stockDetail is DeliveryDetail)
            {
                DeliveryDetail entityDetail = (stockDetail as DeliveryDetail);
                deletedSerialNumber = entityDetail.SerialNumbers.Split(',');
                stockId = entityDetail.StockId;
            }

            if (stockDetail is StockIssuanceDetail)
            {
                StockIssuanceDetail entityDetail = (stockDetail as StockIssuanceDetail);
                deletedSerialNumber = entityDetail.SerialNumbers.Split(',');
                stockId = entityDetail.StockId;
            }

            if (stockDetail is StockBeginningBalanceDetail)
            {
                StockBeginningBalanceDetail entityDetail = (stockDetail as StockBeginningBalanceDetail);
                deletedSerialNumber = entityDetail.SerialNumbers.Split(',');
                stockId = entityDetail.StockId;
            }

            if (stockDetail is StockConversionInDetail)
            {
                StockConversionInDetail entityDetail = (stockDetail as StockConversionInDetail);
                deletedSerialNumber = entityDetail.SerialNumbers.Split(',');
                stockId = entityDetail.StockId;
            }

            if (stockDetail is StockConversionOutDetail)
            {
                StockConversionOutDetail entityDetail = (stockDetail as StockConversionOutDetail);
                deletedSerialNumber = entityDetail.SerialNumbers.Split(',');
                stockId = entityDetail.StockId;
            }

            if (stockDetail is StockAdjustmentDetail)
            {
                StockAdjustmentDetail entityDetail = (stockDetail as StockAdjustmentDetail);
                deletedSerialNumber = entityDetail.SerialNumbers.Split(',');
                stockId = entityDetail.StockId;
            }

            if (deletedSerialNumber.Length > 0)
            {
                Globals.UndoTracking(deletedSerialNumber, (int)stockId, session);
            }
        }

        public static bool UndoTracking(string[] deletedSerialNumber, int stockId, Session session = null)
        {
            if (session == null)
                session = new Session();

            List<int> tobeDeletedItems = new List<int>();
            for (int i = 0; i < deletedSerialNumber.Length; i++)
            {
                Enterprise.Types.GeneratedTypes.XPO.ItemTracking itm = Types.GeneratedTypes.XPO.ItemTracking.GetByStockIdAndSerialNumber((int)stockId, deletedSerialNumber[i].ToString().Trim(), session);

                //itm.Delete();                   
                if (itm != null)
                {
                    XPCollection itmLedgerEntries = Types.GeneratedTypes.XPO.ItemTrackingLedger.GetByItemTrackingId(itm.ItemTrackingId, session: session);
                    int lastItemLedgerId = 0;
                    if (itmLedgerEntries.Count > 0)
                    {
                        foreach (ItemTrackingLedger itmLdgr in itmLedgerEntries)
                        {
                            if (itmLdgr.ItemTrackingLedgerId.Equals(itm.LastItemTrackingLedgerId))
                            {
                                tobeDeletedItems.Add(itmLdgr.ItemTrackingLedgerId);
                                //  itmLdgr.Delete();
                                //  itmLedgerEntries.Remove(itmLdgr);
                                var lastItemTrackingLedger = ItemTrackingLedger.GetByItemTrackingLedgerId(lastItemLedgerId);
                                itm.LastItemTrackingLedgerId = lastItemLedgerId;

                                if (itm.DeliveryDetailId != null)
                                    itm.ItemStatusId = ItemTrackingStatus.GetByStatusId(Convert.ToInt32(Enterprise.Controls.Globals.ItemStatus.InTransit), session);

                                itm.Save();
                                itm.Reload();
                                lastItemLedgerId = 0;
                            }
                            else
                            {
                                lastItemLedgerId = itmLdgr.ItemTrackingLedgerId;
                            }
                        }


                    }
                }
                // session.PurgeDeletedObjects();


            }

            if (tobeDeletedItems.Count > 0)
            {
                foreach (int itmLdgrId in tobeDeletedItems)
                {
                    ItemTrackingLedger itmLdgr = ItemTrackingLedger.GetByItemTrackingLedgerId(itmLdgrId);
                    if (itmLdgr != null)
                        itmLdgr.Delete();
                }
            }

            return true;

        }




        /*
         
        
        public static void UndoItemTracking(StockReceiptDetail stockReceiptDetail, Session session = null)
        {
            if (session == null)
                session = new Session();

            var deletedSerialNumber = stockReceiptDetail.SerialNumbers.Split(',');
            if (deletedSerialNumber.Length > 0)
            {
                Globals.UndoTracking(deletedSerialNumber, (int)stockReceiptDetail.StockId, session);
            }
        }
          
        public static void UndoTrackingFromDeliveryDetail(DeliveryDetail deliveryDetail, Session session = null)
        {
            if (session == null)
                session = new Session();

            var deletedSerialNumber = deliveryDetail.SerialNumbers.Split(',');
            if (deletedSerialNumber.Length > 0)
            {
                Globals.UndoTracking(deletedSerialNumber, (int)deliveryDetail.StockId, session);
            }
        }

        public static void UndoTrackingFromStockBeginningBalanceDetail(StockBeginningBalanceDetail stockReceiptDetail, Session session = null)
        {
            if (session == null)
                session = new Session();

            var deletedSerialNumber = stockReceiptDetail.SerialNumbers.Split(',');
            if (deletedSerialNumber.Length > 0)
            {
                Globals.UndoTracking(deletedSerialNumber, (int)stockReceiptDetail.StockId, session);
            }
        }

        public static void UndoTrackingFromSalesDetail(SalesDetail salesDetail, Session session = null)
        {
            if (session == null)
                session = new Session();

            var deletedSerialNumber = salesDetail.SerialNumbers.Split(',');
            if (deletedSerialNumber.Length > 0)
            {
                Globals.UndoTracking(deletedSerialNumber, (int)salesDetail.StockId, session);
            }
        }
        
        */

        public static void UndoSalesDetail(SalesDetail salesDetail, Session session = null)
        {
            if (session == null)
                session = new Session();

            var deletedSerialNumber = salesDetail.SerialNumbers.Split(',');

            if (deletedSerialNumber.Length > 0)
            {
                Globals.UndoTracking(deletedSerialNumber, (int)salesDetail.StockId, session);
            }
        }

        public static void UndoStockReceipt(StockReceipt stockReceipt, Personnel grantedByPersonnel, Session session = null)
        {
            if (session == null)
                session = new Session();

            zctlStockTransactionDetails rrDtls = new zctlStockTransactionDetails();
            rrDtls.AddIsModifiedColumn();

            TransactionLog transLog = new TransactionLog(session);
            DocumentLog docLog = DocumentLog.GetByDocumentId(stockReceipt.DocumentId, session);
            string xtra = "";
            if (grantedByPersonnel != null)
                xtra = " Authorized by " + grantedByPersonnel.FullNameWithMiddleInitial();

            int transId = transLog.GetTransactionLogId(Convert.ToInt32(Enterprise.Controls.Globals.LoggedPersonnel.PersonnelId), DateTime.Now, Convert.ToString(Convert.ToString(docLog.DocNo)) + xtra, "Undo stock Receipt", hostBranch: Enterprise.Controls.Globals.DefaultBranch, MACAddress: Enterprise.Controls.Globals.System_MAC_Address, documentId: docLog.DocumentId);

            // int transId = transLog.GetTransactionLogId(Convert.ToInt32(Enterprise.Controls.Globals.LoggedPersonnel.PersonnelId), DateTime.Now, Convert.ToString(Convert.ToString(docLog.DocNo)), "Undo RR", hostBranch: Enterprise.Controls.Globals.DefaultBranch, MACAddress: Enterprise.Controls.Globals.System_MAC_Address, documentId: docLog.DocumentId);

            rrDtls.LoadRRStockItems(stockReceipt.StockReceiptId);
            Globals.UndoRREntries(stockReceipt.StockReceiptId, transId, isUndoOperation: true);

            XPCollection jvLiquidationList = JV_Liquidation.GetByReferenceServiceDocumentId(stockReceipt.DocumentId);
            if (jvLiquidationList.Count > 0)
            {

                List<int> tobeDeleted_JV_Liquidation = new List<int>();


                foreach (JV_Liquidation jvLiquidation in jvLiquidationList)
                {
                    VoucherHeader jv = VoucherHeader.GetByVoucherId((int)jvLiquidation.Liquidation_VoucherId);
                    if (jv != null)
                    {
                        if (!jv.IsCancelled)
                        {
                            Globals.UndoVoucher(jv, grantedByPersonnel: grantedByPersonnel);
                            tobeDeleted_JV_Liquidation.Add((int)jvLiquidation.JV_LiquidationId);
                        }
                    }
                }

                for (int i = 0; i < tobeDeleted_JV_Liquidation.Count; i++)
                {
                    JV_Liquidation jv_Liquidation = JV_Liquidation.GetByJV_LiquidatioId(tobeDeleted_JV_Liquidation[i]);
                    jv_Liquidation.Delete();
                }
            }

            List<Enterprise.Controls.Globals.StockReceivingCostingInfoByPO> po_rrItems = rrDtls.GetTotalByPurchaseOrder();
            if (po_rrItems != null)
            {
                if (po_rrItems.Count > 0)
                {
                    foreach (Enterprise.Controls.Globals.StockReceivingCostingInfoByPO poItem in po_rrItems)
                    {
                        PurchaseOrder po = PurchaseOrder.GetByPurchaseOrderId(poItem.PurchaseOrderId);
                        po.UpdatePOStatus();
                    }
                    po_rrItems = null;
                }

            }

            if (stockReceipt.AP_VoucherIds != null)
            {
                if (!string.IsNullOrEmpty(stockReceipt.AP_VoucherIds))
                {
                    int[] apVoucherIds = Array.ConvertAll(stockReceipt.AP_VoucherIds.Split(','), int.Parse);
                    foreach (int apVoucherId in apVoucherIds)
                    {
                        VoucherHeader apVoucher = VoucherHeader.GetByVoucherId((int)apVoucherId);
                        if (apVoucher != null)
                        {
                            if (!apVoucher.IsCancelled)
                            {
                                Globals.UndoVoucher(apVoucher, grantedByPersonnel: grantedByPersonnel);
                            }
                        }
                    }
                }
            }

            if (stockReceipt.AP_VoucherId != null)
            {
                if (stockReceipt.AP_VoucherId != null)
                {
                    VoucherHeader apVoucher = VoucherHeader.GetByVoucherId((int)stockReceipt.AP_VoucherId);
                    if (apVoucher != null)
                    {
                        if (!apVoucher.IsCancelled)
                        {
                            Globals.UndoVoucher(apVoucher, grantedByPersonnel: grantedByPersonnel);
                        }
                    }
                }
            }

            if (stockReceipt.Freight_VoucherId != null)
            {
                var freightVoucher = VoucherHeader.GetByVoucherId((int)stockReceipt.Freight_VoucherId);
                if (freightVoucher != null)
                {
                    if (!freightVoucher.IsCancelled)
                    {
                        Globals.UndoVoucher(freightVoucher, grantedByPersonnel: grantedByPersonnel);
                    }

                    //freightVoucher.Particulars = " Reason:" + strReason + "..." + freightVoucher.Particulars;

                    //freightVoucher.CancelEntry(Enterprise.Controls.Globals.LoggedPersonnel);
                    //Enterprise.Controls.xfrmVoucherEntry.UpdateSubsidiaryLedgers(freightVoucher.VoucherId, Enterprise.Controls.Globals.LoggedPersonnel);
                    //Enterprise.Controls.xfrmVoucherEntry.CancelSpecialSubsidiary(freightVoucher);
                    //transLog = new TransactionLog(session);
                    //transLog.GetTransactionLogId(Convert.ToInt32(Enterprise.Controls.Globals.LoggedPersonnel.PersonnelId), DateTime.Now, Convert.ToString(Convert.ToString(freightVoucher.VoucherNumber)) + "  " + Convert.ToString(freightVoucher.Name), "Cancelled " + freightVoucher.VoucherNumber, hostBranch: Enterprise.Controls.Globals.DefaultBranch, MACAddress: Enterprise.Controls.Globals.System_MAC_Address, documentId: freightVoucher.DocumentId);

                    //freightVoucher = null;
                }
            }

            //update DR
            if (stockReceipt.DeliveryId != null)
            {
                var sourceDR = Enterprise.Types.GeneratedTypes.XPO.Delivery.GetByDeliveryId((int)stockReceipt.DeliveryId);
                if (sourceDR != null)
                {
                    sourceDR.IsDelivered = false;
                    sourceDR.IsInTransit = true;
                    sourceDR.Status = Convert.ToByte(Enterprise.Controls.Globals.ItemStatus.InTransit);
                    sourceDR.Save();
                    sourceDR.Reload();
                }
                //stockReceipt.DeliveryId = null;

                if (Globals.DataSessions.SessionMain != null)
                {
                    sourceDR = Enterprise.Types.GeneratedTypes.XPO.Delivery.GetByDeliveryId((int)stockReceipt.DeliveryId, session: Globals.DataSessions.SessionMain);
                    if (sourceDR != null)
                    {
                        sourceDR.IsDelivered = false;
                        sourceDR.IsInTransit = true;
                        sourceDR.Status = Convert.ToByte(Enterprise.Controls.Globals.ItemStatus.InTransit);
                        sourceDR.Save();
                        sourceDR.Reload();
                    }
                    stockReceipt.DeliveryId = null;
                }
            }

            stockReceipt.Delete();

            Globals.UndoDocumentLog(docLog, session);

            docLog.IsUndone = true;
            docLog.Save();
            docLog.Reload();

            rrDtls.Dispose();
            rrDtls = null;
        }

        public static void UndoStockBeginningBalanceHeader(StockBeginningBalanceHeader stockBeginningBalanceHeader, Personnel grantedByPersonnel, Session session = null)
        {
            if (session == null)
                session = new Session();

            zctlStockTransactionDetails rrDtls = new zctlStockTransactionDetails();
            rrDtls.AddIsModifiedColumn();

            TransactionLog transLog = new TransactionLog(session);
            DocumentLog docLog = DocumentLog.GetByDocumentId(stockBeginningBalanceHeader.DocumentId, session);
            string xtra = "";
            if (grantedByPersonnel != null)
                xtra = " Authorized by " + grantedByPersonnel.FullNameWithMiddleInitial();

            int transId = transLog.GetTransactionLogId(Convert.ToInt32(Enterprise.Controls.Globals.LoggedPersonnel.PersonnelId), DateTime.Now, Convert.ToString(Convert.ToString(docLog.DocNo)) + xtra, "Undo BegBal", hostBranch: Enterprise.Controls.Globals.DefaultBranch, MACAddress: Enterprise.Controls.Globals.System_MAC_Address, documentId: docLog.DocumentId);

            // int transId = transLog.GetTransactionLogId(Convert.ToInt32(Enterprise.Controls.Globals.LoggedPersonnel.PersonnelId), DateTime.Now, Convert.ToString(Convert.ToString(docLog.DocNo)), "Undo RR", hostBranch: Enterprise.Controls.Globals.DefaultBranch, MACAddress: Enterprise.Controls.Globals.System_MAC_Address, documentId: docLog.DocumentId);

            // rrDtls.LoadRRStockItems(stockReceipt.StockBeginningBalanceHeaderId);
            Globals.UndoStockBeginningBalanceDetailEntries(stockBeginningBalanceHeader.StockBeginningBalanceHeaderId, transId, isUndoOperation: true);



            stockBeginningBalanceHeader.Delete();

            Globals.UndoDocumentLog(docLog, session);

            docLog.IsUndone = true;
            docLog.Save();
            docLog.Reload();

            rrDtls.Dispose();
            rrDtls = null;
        }

        private static void UndoDocumentLog(DocumentLog docLog, Session session = null)
        {

            if (session == null)
                session = new Session();

            var docType = DocumentType.GetByDocCode(docLog.DocCode, session);

            BranchDocumentCounter branchDocCounter = new BranchDocumentCounter();

            BranchDocumentCounter branchDocType = branchDocCounter.GetByDocCodeAndBranchId(docLog.DocCode, (int)docLog.HostBranchId);

            int pos = docLog.BranchDocNo.IndexOf(docType.Prefix);

            string docNo = docLog.BranchDocNo.ToString().Substring(pos + 1);

            if (branchDocType.LastSeries == Convert.ToInt32(docNo))
            {
                branchDocType.LastSeries--;
                branchDocType.Save();
                branchDocType.Reload();
            }
        }

        public static void UndoSalesHeader(SalesHeader salesHeader, Personnel grantedByPersonnel, Session session = null)
        {
            if (session == null)
                session = new Session();

            //  xctlIssueDetail rrDtls = new  xctlIssueDetail();
            // rrDtls.AddIsModifiedColumn();

            TransactionLog transLog = new TransactionLog(session);
            DocumentLog docLog = DocumentLog.GetByDocumentId(salesHeader.DocumentId, session);
            string xtra = "";
            if (grantedByPersonnel != null)
                xtra = " Authorized by " + grantedByPersonnel.FullNameWithMiddleInitial();

            int transId = transLog.GetTransactionLogId(Convert.ToInt32(Enterprise.Controls.Globals.LoggedPersonnel.PersonnelId), DateTime.Now, Convert.ToString(Convert.ToString(docLog.DocNo)) + xtra, "Undo Sales Entry", hostBranch: Enterprise.Controls.Globals.DefaultBranch, MACAddress: Enterprise.Controls.Globals.System_MAC_Address, documentId: docLog.DocumentId);

            //            int transId = transLog.GetTransactionLogId(Convert.ToInt32(Enterprise.Controls.Globals.LoggedPersonnel.PersonnelId), DateTime.Now, Convert.ToString(Convert.ToString(docLog.DocNo)), "Undo RR", hostBranch: Enterprise.Controls.Globals.DefaultBranch, MACAddress: Enterprise.Controls.Globals.System_MAC_Address, documentId: docLog.DocumentId);

            Globals.UndoSalesEntries(salesHeader, transId, isUndoOperation: true);

            if (salesHeader.SaleIsCash)
            {
                //DocumentId for sales and voucher are the same for cash sales
                var vHeader = VoucherHeader.GetByDocumentId(salesHeader.DocumentId, session);
                if (vHeader != null)
                {
                    Globals.UndoVoucher(vHeader, grantedByPersonnel: grantedByPersonnel, session: session);
                }
            }
            else
            {
                //DocumentId for credit sales are taken from AccountsReceivable voucher "ARV"
                var arTrade = AccountsReceivableTrade.GetBySalesHeaderId(salesHeader.SalesHeaderId, session);
                var vHeader = VoucherHeader.GetByDocumentId(arTrade.DocumentId, session);
                if (vHeader != null)
                {
                    Globals.UndoVoucher(vHeader, grantedByPersonnel: grantedByPersonnel, session: session);
                }

            }
            XPCollection jvLiquidationList = JV_Liquidation.GetByReferenceServiceDocumentId(salesHeader.DocumentId);
            if (jvLiquidationList.Count > 0)
            {
                foreach (JV_Liquidation jvLiquidation in jvLiquidationList)
                {
                    VoucherHeader jv = VoucherHeader.GetByVoucherId((int)jvLiquidation.Liquidation_VoucherId);
                    if (jv != null)
                    {
                        if (!jv.IsCancelled)
                        {
                            Globals.UndoVoucher(jv, grantedByPersonnel: grantedByPersonnel);
                        }
                    }
                }
            }


            //update DR
            if (salesHeader.DeliveryId != null)
            {
                var sourceDR = Enterprise.Types.GeneratedTypes.XPO.SalesHeader.GetBySalesHeaderId((int)salesHeader.SalesHeaderId);
                if (sourceDR != null)
                {
                    // sourceDR.IsDelivered = false;
                    //  sourceDR.IsInTransit = true;
                    sourceDR.Status = Convert.ToByte(Enterprise.Controls.Globals.ItemStatus.InTransit);
                    sourceDR.Save();
                    sourceDR.Reload();
                }
                salesHeader.Reload();
                // deliveryReceipt.SalesHeaderId = null;
            }

            Globals.UndoDocumentLog(docLog, session);

            salesHeader.Delete();

            docLog.Reload();
            docLog.IsUndone = true;
            docLog.Save();
            docLog.Reload();

            // rrDtls.Dispose();
            //  rrDtls = null;

        }

        public static void UndoARTrade(AccountsReceivableTrade arTrade, Personnel grantedByPersonnel, bool IsDoNotRemoveCashReceipts = false, bool IsDoNotUpdateLedgers = false, Session session = null)
        {
            if (session == null)
                session = new Session();

            //  xctlIssueDetail rrDtls = new  xctlIssueDetail();
            // rrDtls.AddIsModifiedColumn();

            TransactionLog transLog = new TransactionLog(session);
            DocumentLog docLog = DocumentLog.GetByDocumentId(arTrade.DocumentId, session);
            string xtra = "";
            if (grantedByPersonnel != null)
                xtra = " Authorized by " + grantedByPersonnel.FullNameWithMiddleInitial();
            int transId = transLog.GetTransactionLogId(Convert.ToInt32(Enterprise.Controls.Globals.LoggedPersonnel.PersonnelId), DateTime.Now, Convert.ToString(Convert.ToString(docLog.DocNo)) + xtra, "Undo A/R", hostBranch: Enterprise.Controls.Globals.DefaultBranch, MACAddress: Enterprise.Controls.Globals.System_MAC_Address, documentId: docLog.DocumentId);

            // Globals.UndoSalesEntries(arTrade, transId, isUndoOperation: true);


            //DocumentId for credit sales are taken from AccountsReceivable voucher "ARV"
            //var arTrade = AccountsReceivableTrade.GetByAccountsReceivableTradeId(arTrade.AccountsReceivableTradeId, session);
            var vHeader = VoucherHeader.GetByDocumentId(arTrade.DocumentId, session);
            if (vHeader != null)
            {
                Globals.UndoVoucher(vHeader, grantedByPersonnel: grantedByPersonnel, IsDoNotRemoveCashReceipts: IsDoNotRemoveCashReceipts, IsDoNotUpdateLedger: IsDoNotUpdateLedgers, session: session);
            }


            XPCollection jvLiquidationList = JV_Liquidation.GetByReferenceServiceDocumentId(arTrade.DocumentId);
            if (jvLiquidationList.Count > 0)
            {
                foreach (JV_Liquidation jvLiquidation in jvLiquidationList)
                {
                    VoucherHeader jv = VoucherHeader.GetByVoucherId((int)jvLiquidation.Liquidation_VoucherId);
                    if (jv != null)
                    {
                        if (!jv.IsCancelled)
                        {
                            Globals.UndoVoucher(jv, grantedByPersonnel: grantedByPersonnel);
                        }
                    }
                }
            }

            Globals.UndoDocumentLog(docLog, session);

            arTrade.Reload();
            if (!arTrade.IsDeleted)
                arTrade.Delete();

            docLog.Reload();
            docLog.IsUndone = true;
            docLog.Save();
            docLog.Reload();

            // rrDtls.Dispose();
            //  rrDtls = null;

        }

        public static void UndoAPTrade(AccountsPayableTrade apTrade, Personnel grantedByPersonnel, Session session = null)
        {
            if (session == null)
                session = new Session();

            //  xctlIssueDetail rrDtls = new  xctlIssueDetail();
            // rrDtls.AddIsModifiedColumn();

            TransactionLog transLog = new TransactionLog(session);
            DocumentLog docLog = DocumentLog.GetByDocumentId(apTrade.DocumentId, session);
            string xtra = "";
            if (grantedByPersonnel != null)
                xtra = " Authorized by " + grantedByPersonnel.FullNameWithMiddleInitial();
            int transId = transLog.GetTransactionLogId(Convert.ToInt32(Enterprise.Controls.Globals.LoggedPersonnel.PersonnelId), DateTime.Now, Convert.ToString(Convert.ToString(docLog.DocNo)) + xtra, "Undo A/P", hostBranch: Enterprise.Controls.Globals.DefaultBranch, MACAddress: Enterprise.Controls.Globals.System_MAC_Address, documentId: docLog.DocumentId);

            // Globals.UndoSalesEntries(arTrade, transId, isUndoOperation: true);


            //DocumentId for credit sales are taken from AccountsReceivable voucher "ARV"
            //var arTrade = AccountsPayableTrade.GetByAccountsPayableTradeId(arTrade.AccountsPayableTradeId, session);
            var vHeader = VoucherHeader.GetByDocumentId(apTrade.DocumentId, session);
            if (vHeader != null)
            {
                Globals.UndoVoucher(vHeader, grantedByPersonnel: grantedByPersonnel, session: session);
            }

            XPCollection jvLiquidationList = JV_Liquidation.GetByReferenceServiceDocumentId(apTrade.DocumentId);

            if (jvLiquidationList.Count > 0)
            {
                foreach (JV_Liquidation jvLiquidation in jvLiquidationList)
                {
                    VoucherHeader jv = VoucherHeader.GetByVoucherId((int)jvLiquidation.Liquidation_VoucherId);
                    if (jv != null)
                    {
                        if (!jv.IsCancelled)
                        {
                            Globals.UndoVoucher(jv, grantedByPersonnel: grantedByPersonnel);
                        }
                    }
                }
            }

            Globals.UndoDocumentLog(docLog, session);

            apTrade.Reload();
            if (!apTrade.IsDeleted)
                apTrade.Delete();

            docLog.Reload();
            docLog.IsUndone = true;
            docLog.Save();
            docLog.Reload();

            // rrDtls.Dispose();
            //  rrDtls = null;

        }

        public static void UndoCashReceipt(CashReceipt cashReceipt, Personnel grantedByPersonnel, Session session = null)
        {
            if (session == null)
                session = new Session();

            //  xctlIssueDetail rrDtls = new  xctlIssueDetail();
            // rrDtls.AddIsModifiedColumn();

            TransactionLog transLog = new TransactionLog(session);
            DocumentLog docLog = DocumentLog.GetByDocumentId((int)cashReceipt.DocumentId, session);
            string xtra = "";
            if (grantedByPersonnel != null)
                xtra = " Authorized by " + grantedByPersonnel.FullNameWithMiddleInitial();

            int transId = transLog.GetTransactionLogId(Convert.ToInt32(Enterprise.Controls.Globals.LoggedPersonnel.PersonnelId), DateTime.Now, Convert.ToString(Convert.ToString(docLog.DocNo)) + xtra, "Undo Cash Receipt", hostBranch: Enterprise.Controls.Globals.DefaultBranch, MACAddress: Enterprise.Controls.Globals.System_MAC_Address, documentId: docLog.DocumentId);

            CheckReceipt.UndoCheckReceipt(cashReceipt.CashReceiptId, session);
            BankDeposit.UndoBankDeposit(cashReceipt.CashReceiptId, session);

            Globals.UndoCashReceiptDetails(cashReceipt.CashReceiptId, transId, isUndoOperation: true);


            Globals.UndoDocumentLog(docLog, session);

            cashReceipt.Delete();

            // docLog.IsUndone = true;
            //  docLog.Save();
            //  docLog.Reload();

            // rrDtls.Dispose();
            //  rrDtls = null;

        }
        public static bool UndoCashReceiptDetails(int cashReceiptId, int transactionId, bool isUndoOperation = false)
        {
            XPCollection cashReceiptDetailEntries = CashReceiptDetail.GetByCashReceiptId(cashReceiptId);

            List<int> tobeDeleted = new List<int>();

            foreach (CashReceiptDetail fd in cashReceiptDetailEntries)
            {
                tobeDeleted.Add(fd.CashReceiptDetailId);
            }

            for (int i = 0; i < tobeDeleted.Count; i++)
            {
                var rcptDtl = CashReceiptDetail.GetByCashReceiptDetailId(tobeDeleted[i]);
                if (rcptDtl != null)
                    rcptDtl.Delete();
            }
            return true;
        }

        public static void UndoDelivery(Delivery deliveryReceipt, Personnel grantedByPersonnel, Session session = null)
        {
            if (session == null)
                session = new Session();

            //  xctlIssueDetail rrDtls = new  xctlIssueDetail();
            // rrDtls.AddIsModifiedColumn();

            TransactionLog transLog = new TransactionLog(session);
            DocumentLog docLog = DocumentLog.GetByDocumentId(deliveryReceipt.DocumentId, session);
            string xtra = "";
            if (grantedByPersonnel != null)
                xtra = " Authorized by " + grantedByPersonnel.FullNameWithMiddleInitial();

            int transId = transLog.GetTransactionLogId(Convert.ToInt32(Enterprise.Controls.Globals.LoggedPersonnel.PersonnelId), DateTime.Now, Convert.ToString(Convert.ToString(docLog.DocNo)) + xtra, "Undo Delivery", hostBranch: Enterprise.Controls.Globals.DefaultBranch, MACAddress: Enterprise.Controls.Globals.System_MAC_Address, documentId: docLog.DocumentId);

            //            int transId = transLog.GetTransactionLogId(Convert.ToInt32(Enterprise.Controls.Globals.LoggedPersonnel.PersonnelId), DateTime.Now, Convert.ToString(Convert.ToString(docLog.DocNo)), "Undo RR", hostBranch: Enterprise.Controls.Globals.DefaultBranch, MACAddress: Enterprise.Controls.Globals.System_MAC_Address, documentId: docLog.DocumentId);

            Globals.UndoDREntries(deliveryReceipt.DeliveryId, transId, isUndoOperation: true);

            XPCollection jvLiquidationList = JV_Liquidation.GetByReferenceServiceDocumentId(deliveryReceipt.DocumentId);
            if (jvLiquidationList.Count > 0)
            {
                foreach (JV_Liquidation jvLiquidation in jvLiquidationList)
                {
                    VoucherHeader jv = VoucherHeader.GetByVoucherId((int)jvLiquidation.Liquidation_VoucherId);
                    if (jv != null)
                    {
                        if (!jv.IsCancelled)
                        {
                            Globals.UndoVoucher(jv, grantedByPersonnel: grantedByPersonnel);
                        }
                    }
                }
            }

            //List<Enterprise.Controls.Globals.StockReceivingCostingInfoByPO> po_rrItems = rrDtls.GetTotalByPurchaseOrder();
            //if (po_rrItems != null)
            //{
            //    if (po_rrItems.Count > 0)
            //    {
            //        foreach (Enterprise.Controls.Globals.StockReceivingCostingInfoByPO poItem in po_rrItems)
            //        {
            //            PurchaseOrder po = PurchaseOrder.GetByPurchaseOrderId(poItem.PurchaseOrderId);
            //            po.UpdatePOStatus();
            //        }
            //        po_rrItems = null;
            //    }

            //}

            //if (deliveryReceipt.AP_VoucherIds != null)
            //{
            //    if (!string.IsNullOrEmpty(deliveryReceipt.AP_VoucherIds))
            //    {
            //        int[] apVoucherIds = Array.ConvertAll(deliveryReceipt.AP_VoucherIds.Split(','), int.Parse);
            //        foreach (int apVoucherId in apVoucherIds)
            //        {
            //            VoucherHeader apVoucher = VoucherHeader.GetByVoucherId((int)apVoucherId);
            //            if (apVoucher != null)
            //            {
            //                if (!apVoucher.IsCancelled)
            //                {
            //                    Globals.UndoVoucher(apVoucher);
            //                }
            //            }
            //        }
            //    }
            //}

            if (deliveryReceipt.AR_VoucherId != null)
            {
                if (deliveryReceipt.AR_VoucherId != null)
                {
                    VoucherHeader apVoucher = VoucherHeader.GetByVoucherId((int)deliveryReceipt.AR_VoucherId);
                    if (apVoucher != null)
                    {
                        if (!apVoucher.IsCancelled)
                        {
                            Globals.UndoVoucher(apVoucher, grantedByPersonnel: grantedByPersonnel);
                        }
                    }
                }
            }

            //if (deliveryReceipt.Freight_VoucherId != null)
            //{
            //    var freightVoucher = VoucherHeader.GetByVoucherId((int)deliveryReceipt.Freight_VoucherId);
            //    if (freightVoucher != null)
            //    {
            //        if (!freightVoucher.IsCancelled)
            //        {
            //            Globals.UndoVoucher(freightVoucher);
            //        }

            //        //freightVoucher.Particulars = " Reason:" + strReason + "..." + freightVoucher.Particulars;

            //        //freightVoucher.CancelEntry(Enterprise.Controls.Globals.LoggedPersonnel);
            //        //Enterprise.Controls.xfrmVoucherEntry.UpdateSubsidiaryLedgers(freightVoucher.VoucherId, Enterprise.Controls.Globals.LoggedPersonnel);
            //        //Enterprise.Controls.xfrmVoucherEntry.CancelSpecialSubsidiary(freightVoucher);
            //        //transLog = new TransactionLog(session);
            //        //transLog.GetTransactionLogId(Convert.ToInt32(Enterprise.Controls.Globals.LoggedPersonnel.PersonnelId), DateTime.Now, Convert.ToString(Convert.ToString(freightVoucher.VoucherNumber)) + "  " + Convert.ToString(freightVoucher.Name), "Cancelled " + freightVoucher.VoucherNumber, hostBranch: Enterprise.Controls.Globals.DefaultBranch, MACAddress: Enterprise.Controls.Globals.System_MAC_Address, documentId: freightVoucher.DocumentId);

            //        //freightVoucher = null;
            //    }
            //}

            //update DR
            if (deliveryReceipt.DeliveryId > 0)
            {
                var sourceDR = Enterprise.Types.GeneratedTypes.XPO.Delivery.GetByDeliveryId((int)deliveryReceipt.DeliveryId);
                if (sourceDR != null)
                {
                    sourceDR.IsDelivered = false;
                    sourceDR.IsInTransit = true;
                    sourceDR.Status = Convert.ToByte(Enterprise.Controls.Globals.ItemStatus.InTransit);
                    sourceDR.Save();
                    sourceDR.Reload();
                }

                deliveryReceipt.Reload();

            }

            Globals.UndoDocumentLog(docLog, session);

            deliveryReceipt.Delete();

            docLog.Reload();
            docLog.IsUndone = true;
            docLog.Save();
            docLog.Reload();

            // rrDtls.Dispose();
            //  rrDtls = null;

        }

        public static bool UndoDREntries(int deliveryId, int transactionId, bool isUndoOperation = false)
        {
            XPCollection drEntries = DeliveryDetail.GetByDeliveryId(deliveryId);

            List<int> tobeDeleted = new List<int>();

            foreach (DeliveryDetail fd in drEntries)
            {
                StockInventory stockInventory = null;

                var invId = fd.InventoryId;
                Stock stock = Stock.GetByStockId(Convert.ToInt32(fd.StockId));

                if (fd.InventoryId > 0)
                {
                    stockInventory = StockInventory.GetByInventoryId((int)fd.InventoryId);
                    if (stockInventory != null)
                    {
                        if (stockInventory.LastStockMovementId == fd.StockMovementId)
                        {
                            stockInventory.UndoEntry(fd, Stock.GetByStockId((int)fd.StockId), Delivery.GetByDeliveryId(Convert.ToInt32(fd.DeliveryId)), null, transactionId);
                            stockInventory.Reload();

                        }
                        else
                        {
                            var ledgerEntry = StockMovementLedger.GetByStockMovementId((int)fd.StockMovementId);
                            StockMovementLedger previousLedger = null;
                            if (ledgerEntry != null)
                            {
                                if (ledgerEntry.LastStockMovementId > 0)
                                    previousLedger = StockMovementLedger.GetByStockMovementId((int)ledgerEntry.LastStockMovementId);

                                ledgerEntry.Delete();

                                if (previousLedger != null)
                                {
                                    var refStockLedger = previousLedger.UpdateStockMovementBalancesRestDownward(previousLedger);
                                    stockInventory.Reload();
                                    refStockLedger = null;
                                }

                            }
                        }
                    }

                    if (stock.IsItemTracked)
                    {
                        if (isUndoOperation)
                            Enterprise.Controls.Globals.UndoItemTracking(fd);
                    }

                    if (stockInventory.LastStockMovementId == null || stockInventory.LastStockMovementId == 0)
                        stockInventory.Delete();

                }

                tobeDeleted.Add(fd.DeliveryDetailId);

            }

            for (int i = 0; i < tobeDeleted.Count; i++)
            {
                var rcptDtl = DeliveryDetail.GetByDeliveryDetailId(tobeDeleted[i]);
                rcptDtl.Delete();
            }

            return true;
        }

        public static bool UndoSalesEntries(SalesHeader salesHeader, int transactionId, bool isUndoOperation = false)
        {
            XPCollection salesEntries = SalesDetail.GetBySalesHeaderId(salesHeader.SalesHeaderId);

            List<int> tobeDeleted = new List<int>();

            foreach (SalesDetail fd in salesEntries)
            {
                StockInventory stockInventory = null;

                var invId = fd.InventoryId;
                Stock stock = Stock.GetByStockId(Convert.ToInt32(fd.StockId));

                if (fd.InventoryId > 0)
                {
                    stockInventory = StockInventory.GetByInventoryId((int)fd.InventoryId);
                    if (stockInventory != null)
                    {
                        if (stockInventory.LastStockMovementId == fd.StockMovementId)
                        {
                            stockInventory.UndoEntry(fd, Stock.GetByStockId((int)fd.StockId), salesHeader, null, transactionId);
                            stockInventory.Reload();
                        }
                        else
                        {
                            if (fd.DeliveryDetailId == null)
                            {
                                var ledgerEntry = StockMovementLedger.GetByStockMovementId((int)fd.StockMovementId);
                                StockMovementLedger previousLedger = null;
                                if (ledgerEntry != null)
                                {
                                    if (ledgerEntry.LastStockMovementId > 0)
                                        previousLedger = StockMovementLedger.GetByStockMovementId((int)ledgerEntry.LastStockMovementId);

                                    ledgerEntry.Delete();

                                    if (previousLedger != null)
                                    {
                                        var refStockLedger = previousLedger.UpdateStockMovementBalancesRestDownward(previousLedger);
                                        stockInventory.Reload();
                                        refStockLedger = null;
                                    }

                                }
                            }
                        }
                    }

                    if (stock.IsItemTracked)
                    {
                        if (isUndoOperation)
                            Enterprise.Controls.Globals.UndoItemTracking(fd);
                    }

                    if (stockInventory.LastStockMovementId == null || stockInventory.LastStockMovementId == 0)
                        stockInventory.Delete();

                }

                tobeDeleted.Add(fd.SalesDetailId); ;

            }

            for (int i = 0; i < tobeDeleted.Count; i++)
            {
                var rcptDtl = SalesDetail.GetBySalesDetailId(tobeDeleted[i]);
                rcptDtl.Delete();
            }

            return true;
        }

        public static bool UndoRREntries(int stockReceiptId, int transactionId, bool isUndoOperation = false)
        {
            XPCollection stockReceiptItems = StockReceiptDetail.GetByStockReceiptId(stockReceiptId);

            List<int> tobeDeleted = new List<int>();

            foreach (StockReceiptDetail stockReceiptItem in stockReceiptItems)
            {
                if (stockReceiptItem.PurchaseOrderStockId != null)
                {
                    PurchaseOrderDetailForStock poItem = PurchaseOrderDetailForStock.UpdateQuantityServed((int)stockReceiptItem.PurchaseOrderStockId, -stockReceiptItem.QuantityIn);
                }

                StockInventory stockInventory = null;

                var invId = stockReceiptItem.InventoryId;
                Stock stock = Stock.GetByStockId(Convert.ToInt32(stockReceiptItem.StockId));

                if (stockReceiptItem.InventoryId > 0)
                {
                    stockInventory = StockInventory.GetByInventoryId((int)stockReceiptItem.InventoryId);
                    if (stockInventory != null)
                    {
                        if (stockInventory.LastStockMovementId == stockReceiptItem.StockMovementId)
                        {
                            stockInventory.UndoEntry(stockReceiptItem, Stock.GetByStockId((int)stockReceiptItem.StockId), StockReceipt.GetByStockReceiptId(Convert.ToInt32(stockReceiptItem.StockReceiptId)), null, transactionId);
                            stockInventory.Reload();
                        }
                        else
                        {

                            var ledgerEntry = StockMovementLedger.GetByStockMovementId((int)stockReceiptItem.StockMovementId);
                            StockMovementLedger previousLedger = null;
                            if (ledgerEntry != null)
                            {
                                if (ledgerEntry.LastStockMovementId > 0)
                                    previousLedger = StockMovementLedger.GetByStockMovementId((int)ledgerEntry.LastStockMovementId);
                                if (!stockReceiptItem.IsCancelled)
                                {
                                    ledgerEntry.Delete();

                                    if (previousLedger != null)
                                    {
                                        var refStockLedger = previousLedger.UpdateStockMovementBalancesRestDownward(previousLedger);
                                        stockInventory.Reload();
                                        refStockLedger = null;
                                    }
                                }
                                else
                                {
                                    List<int> ledgerToBeDeleted = new List<int>();
                                    XPCollection MovementLedgerList = StockMovementLedger.GetByInventoryIdAndDocumentId(ledgerEntry.StockInventoryId, ledgerEntry.DocumentId);
                                    foreach (StockMovementLedger ledger in MovementLedgerList)
                                    {
                                        ledgerToBeDeleted.Add(ledger.StockMovementId);
                                    }
                                    for (int i = 0; i < ledgerToBeDeleted.Count; i++)
                                    {
                                        StockMovementLedger stockLedger = StockMovementLedger.GetByStockMovementId(ledgerToBeDeleted[i]);
                                        stockLedger.Delete();
                                    }
                                    if (previousLedger != null)
                                    {
                                        var refStockLedger = previousLedger.UpdateStockMovementBalancesRestDownward(previousLedger);
                                        stockInventory.Reload();
                                        refStockLedger = null;
                                    }
                                }
                            }

                        }

                    }

                    if (stock.IsItemTracked)
                    {
                        if (isUndoOperation)
                            Enterprise.Controls.Globals.UndoItemTracking(stockReceiptItem);
                    }


                    if (stockInventory.LastStockMovementId == null || stockInventory.LastStockMovementId == 0)
                        stockInventory.Delete();

                }

                tobeDeleted.Add(stockReceiptItem.StockReceiptDetailId);

            }

            for (int i = 0; i < tobeDeleted.Count; i++)
            {
                StockReceiptDetail rcptDtl = StockReceiptDetail.GetByStockReceiptDetailId(tobeDeleted[i]);
                rcptDtl.Delete();
            }

            return true;
        }

        public static bool UndoStockBeginningBalanceDetailEntries(int stockReceiptId, int transactionId, bool isUndoOperation = false)
        {
            XPCollection rrEntries = StockBeginningBalanceDetail.GetByStockBegBalanceHeaderId(stockReceiptId);

            List<int> tobeDeleted = new List<int>();

            foreach (StockBeginningBalanceDetail fd in rrEntries)
            {
                StockInventory stockInventory = null;

                var invId = fd.InventoryId;
                Stock stock = Stock.GetByStockId(Convert.ToInt32(fd.StockId));

                if (fd.InventoryId > 0)
                {
                    stockInventory = StockInventory.GetByInventoryId((int)fd.InventoryId);
                    if (stockInventory != null)
                    {
                        if (stockInventory.LastStockMovementId == fd.StockMovementId)
                        {
                            stockInventory.UndoEntry(fd, Stock.GetByStockId((int)fd.StockId), StockBeginningBalanceHeader.GetByStockBeginningBalanceHeaderId(Convert.ToInt32(fd.StockBeginningBalanceHeaderId)), null, transactionId);
                            stockInventory.Reload();
                        }
                        else
                        {
                            var ledgerEntry = StockMovementLedger.GetByStockMovementId((int)fd.StockMovementId);
                            StockMovementLedger previousLedger = null;
                            if (ledgerEntry != null)
                            {
                                if (ledgerEntry.LastStockMovementId > 0)
                                    previousLedger = StockMovementLedger.GetByStockMovementId((int)ledgerEntry.LastStockMovementId);

                                ledgerEntry.Delete();

                                if (previousLedger != null)
                                {
                                    var refStockLedger = previousLedger.UpdateStockMovementBalancesRestDownward(previousLedger);
                                    stockInventory.Reload();
                                    refStockLedger = null;
                                }

                            }
                        }

                    }

                    if (stock.IsItemTracked)
                    {
                        if (isUndoOperation)
                            Enterprise.Controls.Globals.UndoItemTracking(fd);
                    }

                    if (stockInventory.LastStockMovementId == null || stockInventory.LastStockMovementId == 0)
                        stockInventory.Delete();

                }

                tobeDeleted.Add(fd.StockBeginningBalanceDetailId);

            }

            for (int i = 0; i < tobeDeleted.Count; i++)
            {
                StockBeginningBalanceDetail rcptDtl = StockBeginningBalanceDetail.GetByStockBeginningBalanceDetailId(tobeDeleted[i]);
                rcptDtl.Delete();
            }

            return true;
        }

        public static bool UndoVoucher(VoucherHeader voucherHeader, Personnel grantedByPersonnel, bool IsDoNotRemoveCashReceipts = false, bool IsDoNotUpdateLedger = false, Session session = null)
        {
            if (voucherHeader != null)
            {
                if (session == null)
                    session = new Session();

                if (voucherHeader.CashRegisterTransactionEntryID != null)
                {
                    var cashEntry = CashRegisterTransactionDetail.GetByCashRegisterTransactionDetailId(Convert.ToInt32(voucherHeader.CashRegisterTransactionEntryID));
                    if (cashEntry != null)
                    {
                        cashEntry.UndoEntry(ref voucherHeader);
                        CashRegisterTransactionDetail.UpdateCashRegisterSessionBalances(cashEntry.TransactionLogId, session);
                    }
                }

                var cashReceipt = CashReceipt.GetByVoucherId(voucherHeader.VoucherId, session);
                if (cashReceipt != null)
                {
                    if (!IsDoNotRemoveCashReceipts)
                        Globals.UndoCashReceipt(cashReceipt, grantedByPersonnel: grantedByPersonnel, session: session);
                }

                XPCollection voucherDetailEntries = VoucherDetail.GetByVoucherId(voucherHeader.VoucherId);

                if (voucherDetailEntries.Count > 0)
                {
                    List<int> voucherDetailIds = new List<int>();

                    foreach (VoucherDetail voucherDetailEntry in voucherDetailEntries)
                    {
                        if (voucherDetailEntry.LedgerId != null)
                        {
                            if (voucherDetailEntry.AccountsReceivableId != null)
                            {
                                if (voucherDetailEntry.AccountsReceivableId > 0)
                                {
                                    var arTrade = AccountsReceivableTrade.GetByAccountsReceivableTradeId((int)voucherDetailEntry.AccountsReceivableId);
                                    if (arTrade != null)
                                    {
                                        if (arTrade.Amount == voucherDetailEntry.Debit && arTrade.Balance == arTrade.Amount && arTrade.DocumentId == voucherHeader.DocumentId)
                                        {
                                            arTrade.Delete();
                                        }
                                    }
                                }
                            }

                            if (voucherDetailEntry.AccountsReceivableNonTradeId != null)
                            {
                                if (voucherDetailEntry.AccountsReceivableNonTradeId > 0)
                                {
                                    var arNonTrade = AccountsReceivableNonTrade.GetByAccountsReceivableNonTradeId((int)voucherDetailEntry.AccountsReceivableNonTradeId);
                                    if (arNonTrade != null)
                                    {
                                        if (arNonTrade.Amount == voucherDetailEntry.Debit && arNonTrade.Balance == arNonTrade.Amount && arNonTrade.DocumentId == voucherHeader.DocumentId)
                                        {
                                            arNonTrade.Delete();
                                        }
                                    }
                                }
                            }

                            if (voucherDetailEntry.AccountsPayableId != null)
                            {
                                if (voucherDetailEntry.AccountsPayableId > 0)
                                {
                                    var apTrade = AccountsPayableTrade.GetByAccountsPayableTradeId((int)voucherDetailEntry.AccountsPayableId);
                                    if (apTrade != null)
                                    {
                                        if (apTrade.Amount == voucherDetailEntry.Credit && apTrade.Balance == apTrade.Amount && apTrade.DocumentId == voucherHeader.DocumentId)
                                        {
                                            apTrade.Delete();
                                        }
                                    }
                                }
                            }

                            if (voucherDetailEntry.AccountsPayableNonTradeId != null)
                            {
                                if (voucherDetailEntry.AccountsPayableNonTradeId > 0)
                                {
                                    var apNonTrade = AccountsPayableNonTrade.GetByAccountsPayableNonTradeId((int)voucherDetailEntry.AccountsPayableNonTradeId);
                                    if (apNonTrade != null)
                                    {
                                        if (apNonTrade.Amount == voucherDetailEntry.Credit & apNonTrade.Balance == apNonTrade.Amount && apNonTrade.DocumentId == voucherHeader.DocumentId)
                                        {
                                            apNonTrade.Delete();
                                        }
                                    }
                                }
                            }

                            if (voucherDetailEntry.CustomerId != null)
                            {
                                if (voucherDetailEntry.CustomerId > 0)
                                {

                                    var customerLedger = CustomerLedger.GetByCustomerLedgerId((int)voucherDetailEntry.LedgerId);
                                    if (customerLedger != null)
                                        customerLedger.Delete();
                                    if (!IsDoNotUpdateLedger)
                                        CustomerLedger.UpdateCustomerLedgerBalance(customerId: (int)voucherDetailEntry.CustomerId, accountId: voucherDetailEntry.AccountId, hostBranchId: Enterprise.Controls.Globals.DefaultBranch.BranchId);


                                    //var subCustomer = CustomerSubsidiaryAccount.GetByCustomerIdAndAccountId((int)voucherDetailEntry.CustomerId, (int)voucherDetailEntry.AccountId);

                                    //if (subCustomer != null)
                                    //    if (subCustomer.CustomerLedgerId == voucherDetailEntry.LedgerId)
                                    //    {
                                    //        var customerLedger = CustomerLedger.GetByCustomerLedgerId((int)voucherDetailEntry.LedgerId);
                                    //        var customer = Customer.GetByCustomerId((int)voucherDetailEntry.CustomerId);
                                    //        if (customerLedger != null && customer != null)
                                    //        {
                                    //            customer.LastCustomerLedgerId = customerLedger.LastCustomerLedgerId;
                                    //            customer.Save();
                                    //            customer.Reload();

                                    //            subCustomer.CustomerLedgerId = customerLedger.LastCustomerLedgerId;
                                    //            subCustomer.Save();
                                    //            subCustomer.Reload();

                                    //            customerLedger.Delete();

                                    //        }
                                    //    }
                                    //    else
                                    //    {

                                    //        var ledgerEntry = CustomerLedger.GetByCustomerLedgerId((int)voucherDetailEntry.LedgerId);
                                    //        CustomerLedger previousLedger = null;
                                    //        if (ledgerEntry != null)
                                    //        {
                                    //            if (ledgerEntry.LastCustomerLedgerId > 0)
                                    //                previousLedger = CustomerLedger.GetByCustomerLedgerId((int)ledgerEntry.LastCustomerLedgerId);

                                    //            ledgerEntry.Delete();

                                    //            if (previousLedger != null)
                                    //                if (!IsDoNotUpdateLedger)
                                    //                    CustomerLedger.UpdateCustomerLedgerBalance(previousLedger);

                                    //        }


                                    //    }


                                }
                            }

                            if (voucherDetailEntry.ContactId != null)
                            {
                                if (voucherDetailEntry.ContactId > 0)
                                {


                                    var contactLedger = ContactLedger.GetByContactLedgerId((int)voucherDetailEntry.LedgerId);
                                    if (contactLedger != null)
                                        contactLedger.Delete();

                                    if (!IsDoNotUpdateLedger)
                                        ContactLedger.UpdateContactLedgerBalance(contactId: (int)voucherDetailEntry.ContactId, accountId: voucherDetailEntry.AccountId, hostBranchId: Enterprise.Controls.Globals.DefaultBranch.BranchId);



                                    //var subContact = ContactSubsidiaryAccount.GetByContactIdIdAndAccountId((int)voucherDetailEntry.ContactId, (int)voucherDetailEntry.AccountId);

                                    //if (subContact != null)
                                    //    if (subContact.ContactLedgerId == voucherDetailEntry.LedgerId)
                                    //    {
                                    //        var contactLedger = ContactLedger.GetByContactLedgerId((int)voucherDetailEntry.LedgerId);
                                    //        var contact = Contact.GetByContactId((int)voucherDetailEntry.ContactId);
                                    //        if (contactLedger != null && contact != null)
                                    //        {
                                    //            contact.LastContactLedgerId = contactLedger.LastContactLedgerId;
                                    //            contact.Save();
                                    //            contact.Reload();

                                    //            subContact.ContactLedgerId = contactLedger.LastContactLedgerId;
                                    //            subContact.Save();
                                    //            subContact.Reload();


                                    //            contactLedger.Delete();

                                    //            // contact.AccountsReceivableTradeId
                                    //        }
                                    //    }
                                    //    else
                                    //    {
                                    //        var ledgerEntry = PersonnelLedger.GetByPersonnelLedgerId((int)voucherDetailEntry.LedgerId);
                                    //        PersonnelLedger previousLedger = null;
                                    //        if (ledgerEntry != null)
                                    //        {
                                    //            if (ledgerEntry.LastPersonnelLedgerId > 0)
                                    //                previousLedger = PersonnelLedger.GetByPersonnelLedgerId((int)ledgerEntry.LastPersonnelLedgerId);

                                    //            ledgerEntry.Delete();

                                    //            if (previousLedger != null)
                                    //                if (!IsDoNotUpdateLedger)
                                    //                    PersonnelLedger.UpdatePersonnelLedgerBalance(previousLedger);
                                    //        }
                                    //    }
                                }
                            }

                            if (voucherDetailEntry.PersonnelId != null)
                            {
                                if (voucherDetailEntry.PersonnelId > 0)
                                {


                                    var personnelLedger = PersonnelLedger.GetByPersonnelLedgerId((int)voucherDetailEntry.LedgerId);
                                    if (personnelLedger != null)
                                        personnelLedger.Delete();

                                    if (!IsDoNotUpdateLedger)
                                        PersonnelLedger.UpdatePersonnelLedgerBalance(personnelId: (int)voucherDetailEntry.PersonnelId, accountId: voucherDetailEntry.AccountId, hostBranchId: Enterprise.Controls.Globals.DefaultBranch.BranchId);



                                    //var subPersonnel = PersonnelSubsidiaryAccount.GetByPersonnelIdIdAndAccountId((int)voucherDetailEntry.PersonnelId, (int)voucherDetailEntry.AccountId);

                                    //if (subPersonnel != null)
                                    //    if (subPersonnel.PersonnelLedgerId == voucherDetailEntry.LedgerId)
                                    //    {
                                    //        var personnelLedger = PersonnelLedger.GetByPersonnelLedgerId((int)voucherDetailEntry.LedgerId);
                                    //        var personnel = Personnel.GetByPersonnelId((int)voucherDetailEntry.PersonnelId);
                                    //        if (personnelLedger != null && personnel != null)
                                    //        {
                                    //            personnel.LastPersonnelLedgerId = personnelLedger.LastPersonnelLedgerId;
                                    //            personnel.Save();
                                    //            personnel.Reload();

                                    //            subPersonnel.PersonnelLedgerId = personnelLedger.LastPersonnelLedgerId;
                                    //            subPersonnel.Save();
                                    //            subPersonnel.Reload();

                                    //            personnelLedger.Delete();

                                    //        }
                                    //    }
                                    //    else
                                    //    {

                                    //        var ledgerEntry = PersonnelLedger.GetByPersonnelLedgerId((int)voucherDetailEntry.LedgerId);
                                    //        PersonnelLedger previousLedger = null;
                                    //        if (ledgerEntry != null)
                                    //        {
                                    //            if (ledgerEntry.LastPersonnelLedgerId > 0)
                                    //                previousLedger = PersonnelLedger.GetByPersonnelLedgerId((int)ledgerEntry.LastPersonnelLedgerId);

                                    //            ledgerEntry.Delete();

                                    //            if (previousLedger != null)
                                    //                if (!IsDoNotUpdateLedger)
                                    //                    PersonnelLedger.UpdatePersonnelLedgerBalance(previousLedger);

                                    //        }

                                    //    }

                                }
                            }

                            if (voucherDetailEntry.ProviderId != null)
                            {
                                if (voucherDetailEntry.ProviderId > 0)
                                {
                                    var providerLedger = ProviderLedger.GetByProviderLedgerId((int)voucherDetailEntry.LedgerId);
                                    if (providerLedger != null)
                                        providerLedger.Delete();

                                    if (!IsDoNotUpdateLedger)
                                        ProviderLedger.UpdateProviderLedgerBalance(providerId: (int)voucherDetailEntry.ProviderId, accountId: voucherDetailEntry.AccountId, hostBranchId: Enterprise.Controls.Globals.DefaultBranch.BranchId);


                                    //var subProvider = ProviderSubsidiaryAccount.GetByProviderIdAndAccountId((int)voucherDetailEntry.ProviderId, (int)voucherDetailEntry.AccountId);

                                    //if (subProvider != null)
                                    //    if (subProvider.ProviderLedgerId == voucherDetailEntry.LedgerId)
                                    //    {
                                    //        var providerLedger = ProviderLedger.GetByProviderLedgerId((int)voucherDetailEntry.LedgerId);
                                    //        var provider = Provider.GetByProviderId((int)voucherDetailEntry.ProviderId);
                                    //        if (providerLedger != null && provider != null)
                                    //        {
                                    //            provider.LastProviderLedgerId = providerLedger.LastProviderLedgerId;
                                    //            provider.Save();
                                    //            provider.Reload();

                                    //            subProvider.ProviderLedgerId = providerLedger.LastProviderLedgerId;
                                    //            subProvider.Save();
                                    //            subProvider.Reload();

                                    //            providerLedger.Delete();

                                    //        }
                                    //    }
                                    //    else
                                    //    {
                                    //        var ledgerEntry = ProviderLedger.GetByProviderLedgerId((int)voucherDetailEntry.LedgerId);
                                    //        ProviderLedger previousLedger = null;
                                    //        if (ledgerEntry != null)
                                    //        {
                                    //            if (ledgerEntry.LastProviderLedgerId > 0)
                                    //                previousLedger = ProviderLedger.GetByProviderLedgerId((int)ledgerEntry.LastProviderLedgerId);

                                    //            ledgerEntry.Delete();

                                    //            if (previousLedger != null)
                                    //                if (!IsDoNotUpdateLedger)
                                    //                    ProviderLedger.UpdateProviderLedgerBalance(previousLedger);

                                    //        }
                                    //    }


                                }
                            }

                            if (voucherDetailEntry.BranchId != null)
                            {
                                if (voucherDetailEntry.BranchId > 0)
                                {
                                    var branchLedger = BranchLedger.GetByBranchLedgerId((int)voucherDetailEntry.LedgerId);
                                    if (branchLedger != null)
                                        branchLedger.Delete();

                                    if (!IsDoNotUpdateLedger)
                                        BranchLedger.UpdateBranchLedgerBalance(branchId: (int)voucherDetailEntry.BranchId, accountId: voucherDetailEntry.AccountId, hostBranchId: Enterprise.Controls.Globals.DefaultBranch.BranchId);


                                    //var subBranch = BranchSubsidiaryAccount.GetByBranchIdAndAccountId((int)voucherDetailEntry.BranchId, (int)voucherDetailEntry.AccountId);

                                    //if (subBranch != null)
                                    //    if (subBranch.BranchLedgerId == voucherDetailEntry.LedgerId)
                                    //    {
                                    //        var branchLedger = BranchLedger.GetByBranchLedgerId((int)voucherDetailEntry.LedgerId);
                                    //        var branch = Branch.GetByBranchId((int)voucherDetailEntry.BranchId);
                                    //        if (branchLedger != null && branch != null)
                                    //        {
                                    //            branch.LastBranchLedgerId = branchLedger.LastBranchLedgerId;
                                    //            branch.Save();
                                    //            branch.Reload();

                                    //            subBranch.BranchLedgerId = branchLedger.LastBranchLedgerId;
                                    //            subBranch.Save();
                                    //            subBranch.Reload();

                                    //            branchLedger.Delete();

                                    //        }
                                    //    }
                                    //    else
                                    //    {
                                    //        var ledgerEntry = BranchLedger.GetByBranchLedgerId((int)voucherDetailEntry.LedgerId);
                                    //        BranchLedger previousLedger = null;
                                    //        if (ledgerEntry != null)
                                    //        {
                                    //            if (ledgerEntry.LastBranchLedgerId > 0)
                                    //                previousLedger = BranchLedger.GetByBranchLedgerId((int)ledgerEntry.LastBranchLedgerId);

                                    //            ledgerEntry.Delete();

                                    //            if (previousLedger != null)
                                    //                if (!IsDoNotUpdateLedger)
                                    //                    BranchLedger.UpdateBranchLedgerBalance(previousLedger);

                                    //        }
                                    //    }

                                }
                            }

                            if (voucherDetailEntry.MemberId != null)
                            {
                                if (voucherDetailEntry.MemberId > 0)
                                {
                                    var memberLedger = MemberLedger.GetByMemberLedgerId((int)voucherDetailEntry.LedgerId);
                                    if (memberLedger != null)
                                        memberLedger.Delete();

                                    if (!IsDoNotUpdateLedger)
                                        MemberLedger.UpdateMemberLedgerBalance(memberId: (int)voucherDetailEntry.ProviderId, accountId: voucherDetailEntry.AccountId, hostBranchId: Enterprise.Controls.Globals.DefaultBranch.BranchId);


                                    //var subMember = MemberSubsidiaryAccount.GetByMemberIdAndAccountId((int)voucherDetailEntry.MemberId, (int)voucherDetailEntry.AccountId);

                                    //if (subMember != null)
                                    //    if (subMember.MemberLedgerId == voucherDetailEntry.LedgerId)
                                    //    {
                                    //        var memberLedger = MemberLedger.GetByMemberLedgerId((int)voucherDetailEntry.LedgerId);
                                    //        var member = Member.GetByMemberId((int)voucherDetailEntry.MemberId);
                                    //        if (memberLedger != null && member != null)
                                    //        {
                                    //            member.LastMemberLedgerId = memberLedger.LastMemberLedgerId;
                                    //            member.Save();
                                    //            member.Reload();

                                    //            subMember.MemberLedgerId = memberLedger.LastMemberLedgerId;
                                    //            subMember.Save();
                                    //            subMember.Reload();

                                    //            memberLedger.Delete();
                                    //        }
                                    //    }
                                    //    else
                                    //    {
                                    //        var ledgerEntry = MemberLedger.GetByMemberLedgerId((int)voucherDetailEntry.LedgerId);
                                    //        MemberLedger previousLedger = null;
                                    //        if (ledgerEntry != null)
                                    //        {
                                    //            if (ledgerEntry.LastMemberLedgerId > 0)
                                    //                previousLedger = MemberLedger.GetByMemberLedgerId((int)ledgerEntry.LastMemberLedgerId);

                                    //            ledgerEntry.Delete();

                                    //            if (previousLedger != null)
                                    //                if (!IsDoNotUpdateLedger)
                                    //                    MemberLedger.UpdateMemberLedgerBalance(previousLedger);

                                    //        }
                                    //    }


                                }
                            }

                            if (voucherDetailEntry.SubsidiaryAccountId != null)
                            {
                                if (voucherDetailEntry.SubsidiaryAccountId > 0)
                                {


                                    var subsidiaryAccountLedger = SubsidiaryAccountLedger.GetBySubsidiaryAccountLedgerId((int)voucherDetailEntry.LedgerId);
                                    if (subsidiaryAccountLedger != null)
                                        subsidiaryAccountLedger.Delete();

                                    if (!IsDoNotUpdateLedger)
                                        SubsidiaryAccountLedger.UpdateSubsidiaryAccountLedgerBalance(subsidiaryAccountId: (int)voucherDetailEntry.SubsidiaryAccountId, accountId: voucherDetailEntry.AccountId, hostBranchId: Enterprise.Controls.Globals.DefaultBranch.BranchId);


                                    //// var subSubsidiary = SubsidiaryAccount.GetBySubsidiaryAccountIdAndAccountId((int)voucherDetailEntry.SubsidiaryAccountId, (int)voucherDetailEntry.AccountId);
                                    //var subsidiaryAccount = SubsidiaryAccount.GetBySubsidiaryAccountId((int)voucherDetailEntry.SubsidiaryAccountId);

                                    //if (subsidiaryAccount != null)
                                    //    if (subsidiaryAccount.LastSubsidiaryAccountLedgerId == voucherDetailEntry.LedgerId)
                                    //    {
                                    //        var subsidiaryAccountLedger = SubsidiaryAccountLedger.GetBySubsidiaryAccountLedgerId((int)voucherDetailEntry.LedgerId);
                                    //        if (subsidiaryAccountLedger != null && subsidiaryAccount != null)
                                    //        {
                                    //            subsidiaryAccount.LastSubsidiaryAccountLedgerId = subsidiaryAccountLedger.LastSubsidiaryAccountLedgerId;
                                    //            subsidiaryAccount.Save();
                                    //            subsidiaryAccount.Reload();

                                    //            subsidiaryAccountLedger.Delete();

                                    //        }
                                    //    }
                                    //    else
                                    //    {
                                    //        var ledgerEntry = SubsidiaryAccountLedger.GetBySubsidiaryAccountLedgerId((int)voucherDetailEntry.LedgerId);
                                    //        SubsidiaryAccountLedger previousLedger = null;
                                    //        if (ledgerEntry != null)
                                    //        {
                                    //            if (ledgerEntry.LastSubsidiaryAccountLedgerId > 0)
                                    //                previousLedger = SubsidiaryAccountLedger.GetBySubsidiaryAccountLedgerId((int)ledgerEntry.LastSubsidiaryAccountLedgerId);

                                    //            ledgerEntry.Delete();

                                    //            if (previousLedger != null)
                                    //                if (!IsDoNotUpdateLedger)
                                    //                    SubsidiaryAccountLedger.UpdateSubsidiaryAccountLedgerBalance(previousLedger);

                                    //        }
                                    //    }

                                }
                            }

                            if (voucherDetailEntry.ClientId != null)
                            {
                                if (voucherDetailEntry.ClientId > 0)
                                {


                                    var clientLedger = ClientLedger.GetByClientLedgerId((int)voucherDetailEntry.LedgerId);
                                    if (clientLedger != null)
                                        clientLedger.Delete();

                                    if (!IsDoNotUpdateLedger)
                                        ClientLedger.UpdateClientLedgerBalance(clientId: (int)voucherDetailEntry.ClientId, accountId: voucherDetailEntry.AccountId, hostBranchId: Enterprise.Controls.Globals.DefaultBranch.BranchId);



                                    //var subClient = ClientSubsidiaryAccount.GetByClientIdAndAccountId((int)voucherDetailEntry.ClientId, (int)voucherDetailEntry.AccountId);

                                    //if (subClient != null)
                                    //    if (subClient.ClientLedgerId == voucherDetailEntry.LedgerId)
                                    //    {
                                    //        var clientLedger = ClientLedger.GetByClientLedgerId((int)voucherDetailEntry.LedgerId);
                                    //        var client = Client.GetByClientId((int)voucherDetailEntry.ClientId);
                                    //        if (clientLedger != null && client != null)
                                    //        {
                                    //            client.LastClientLedgerId = clientLedger.LastClientLedgerId;
                                    //            client.Save();
                                    //            client.Reload();

                                    //            subClient.ClientLedgerId = clientLedger.LastClientLedgerId;
                                    //            subClient.Save();
                                    //            subClient.Reload();

                                    //            clientLedger.Delete();

                                    //        }
                                    //    }
                                    //    else
                                    //    {
                                    //        var ledgerEntry = ClientLedger.GetByClientLedgerId((int)voucherDetailEntry.LedgerId);
                                    //        ClientLedger previousLedger = null;
                                    //        if (ledgerEntry != null)
                                    //        {
                                    //            if (ledgerEntry.LastClientLedgerId > 0)
                                    //                previousLedger = ClientLedger.GetByClientLedgerId((int)ledgerEntry.LastClientLedgerId);

                                    //            ledgerEntry.Delete();

                                    //            if (previousLedger != null)
                                    //                if (!IsDoNotUpdateLedger)
                                    //                    ClientLedger.UpdateClientLedgerBalance(previousLedger);

                                    //        }
                                    //    }

                                }
                            }



                        }

                        voucherDetailIds.Add(voucherDetailEntry.VoucherDetailId);
                    }

                    for (int i = 0; i < voucherDetailIds.Count - 1; i++)
                    {
                        VoucherDetail vDtl = VoucherDetail.GetByVoucherDetailId(voucherDetailIds[i]);
                        vDtl.Delete();
                    }
                }

                DocumentLog docLog = DocumentLog.GetByDocumentId(voucherHeader.DocumentId);

                voucherHeader.Delete();

                Globals.UndoDocumentLog(docLog, session);

                docLog.Reload();
                docLog.IsUndone = true;
                docLog.Save();
                docLog.Reload();
            }
            return true;
        }

        #endregion "Undo"

        public static void RemoveLedgerEntry(VoucherHeader voucherHeader, bool IsDoNotUpdateLedger = false)
        {

            XPCollection voucherDetailEntries = VoucherDetail.GetByVoucherId(voucherHeader.VoucherId);

            if (voucherDetailEntries.Count > 0)
            {
                List<int> voucherDetailIds = new List<int>();

                foreach (VoucherDetail voucherDetailEntry in voucherDetailEntries)
                {
                    if (voucherDetailEntry.LedgerId != null)
                    {

                        if (voucherDetailEntry.AccountsReceivableId != null)
                        {
                            if (voucherDetailEntry.AccountsReceivableId > 0)
                            {
                                var arTrade = AccountsReceivableTrade.GetByAccountsReceivableTradeId((int)voucherDetailEntry.AccountsReceivableId);
                                if (arTrade != null)
                                {
                                    if (arTrade.Amount == voucherDetailEntry.Debit && arTrade.Balance == arTrade.Amount && arTrade.DocumentId == voucherHeader.DocumentId)
                                    {
                                        arTrade.Delete();
                                    }
                                }
                            }
                        }

                        if (voucherDetailEntry.AccountsReceivableNonTradeId != null)
                        {
                            if (voucherDetailEntry.AccountsReceivableNonTradeId > 0)
                            {
                                var arNonTrade = AccountsReceivableNonTrade.GetByAccountsReceivableNonTradeId((int)voucherDetailEntry.AccountsReceivableNonTradeId);
                                if (arNonTrade != null)
                                {
                                    if (arNonTrade.Amount == voucherDetailEntry.Debit && arNonTrade.Balance == arNonTrade.Amount && arNonTrade.DocumentId == voucherHeader.DocumentId)
                                    {
                                        arNonTrade.Delete();
                                    }
                                }
                            }
                        }

                        if (voucherDetailEntry.AccountsPayableId != null)
                        {
                            if (voucherDetailEntry.AccountsPayableId > 0)
                            {
                                var apTrade = AccountsPayableTrade.GetByAccountsPayableTradeId((int)voucherDetailEntry.AccountsPayableId);
                                if (apTrade != null)
                                {
                                    if (apTrade.Amount == voucherDetailEntry.Credit && apTrade.Balance == apTrade.Amount && apTrade.DocumentId == voucherHeader.DocumentId)
                                    {
                                        apTrade.Delete();
                                    }
                                }
                            }
                        }

                        if (voucherDetailEntry.AccountsPayableNonTradeId != null)
                        {
                            if (voucherDetailEntry.AccountsPayableNonTradeId > 0)
                            {
                                var apNonTrade = AccountsPayableNonTrade.GetByAccountsPayableNonTradeId((int)voucherDetailEntry.AccountsPayableNonTradeId);
                                if (apNonTrade != null)
                                {
                                    if (apNonTrade.Amount == voucherDetailEntry.Credit & apNonTrade.Balance == apNonTrade.Amount && apNonTrade.DocumentId == voucherHeader.DocumentId)
                                    {
                                        apNonTrade.Delete();
                                    }
                                }
                            }
                        }

                        if (voucherDetailEntry.CustomerId != null)
                        {
                            if (voucherDetailEntry.CustomerId > 0)
                            {

                                var customerLedger = CustomerLedger.GetByCustomerLedgerId((int)voucherDetailEntry.LedgerId);
                                if (customerLedger != null)
                                    customerLedger.Delete();
                                if (!IsDoNotUpdateLedger)
                                    CustomerLedger.UpdateCustomerLedgerBalance(customerId: (int)voucherDetailEntry.CustomerId, accountId: voucherDetailEntry.AccountId, hostBranchId: Enterprise.Controls.Globals.DefaultBranch.BranchId);
                            }
                        }

                        if (voucherDetailEntry.ContactId != null)
                        {
                            if (voucherDetailEntry.ContactId > 0)
                            {


                                var contactLedger = ContactLedger.GetByContactLedgerId((int)voucherDetailEntry.LedgerId);
                                if (contactLedger != null)
                                    contactLedger.Delete();

                                if (!IsDoNotUpdateLedger)
                                    ContactLedger.UpdateContactLedgerBalance(contactId: (int)voucherDetailEntry.ContactId, accountId: voucherDetailEntry.AccountId, hostBranchId: Enterprise.Controls.Globals.DefaultBranch.BranchId);
                            }
                        }

                        if (voucherDetailEntry.PersonnelId != null)
                        {
                            if (voucherDetailEntry.PersonnelId > 0)
                            {


                                var personnelLedger = PersonnelLedger.GetByPersonnelLedgerId((int)voucherDetailEntry.LedgerId);
                                if (personnelLedger != null)
                                    personnelLedger.Delete();

                                if (!IsDoNotUpdateLedger)
                                    PersonnelLedger.UpdatePersonnelLedgerBalance(personnelId: (int)voucherDetailEntry.PersonnelId, accountId: voucherDetailEntry.AccountId, hostBranchId: Enterprise.Controls.Globals.DefaultBranch.BranchId);

                            }
                        }

                        if (voucherDetailEntry.ProviderId != null)
                        {
                            if (voucherDetailEntry.ProviderId > 0)
                            {
                                var providerLedger = ProviderLedger.GetByProviderLedgerId((int)voucherDetailEntry.LedgerId);
                                if (providerLedger != null)
                                    providerLedger.Delete();

                                if (!IsDoNotUpdateLedger)
                                    ProviderLedger.UpdateProviderLedgerBalance(providerId: (int)voucherDetailEntry.ProviderId, accountId: voucherDetailEntry.AccountId, hostBranchId: Enterprise.Controls.Globals.DefaultBranch.BranchId);

                            }
                        }

                        if (voucherDetailEntry.BranchId != null)
                        {
                            if (voucherDetailEntry.BranchId > 0)
                            {
                                var branchLedger = BranchLedger.GetByBranchLedgerId((int)voucherDetailEntry.LedgerId);
                                if (branchLedger != null)
                                    branchLedger.Delete();

                                if (!IsDoNotUpdateLedger)
                                    BranchLedger.UpdateBranchLedgerBalance(branchId: (int)voucherDetailEntry.BranchId, accountId: voucherDetailEntry.AccountId, hostBranchId: Enterprise.Controls.Globals.DefaultBranch.BranchId);


                            }
                        }

                        if (voucherDetailEntry.MemberId != null)
                        {
                            if (voucherDetailEntry.MemberId > 0)
                            {
                                var memberLedger = MemberLedger.GetByMemberLedgerId((int)voucherDetailEntry.LedgerId);
                                if (memberLedger != null)
                                    memberLedger.Delete();

                                if (!IsDoNotUpdateLedger)
                                    MemberLedger.UpdateMemberLedgerBalance(memberId: (int)voucherDetailEntry.ProviderId, accountId: voucherDetailEntry.AccountId, hostBranchId: Enterprise.Controls.Globals.DefaultBranch.BranchId);
                            }
                        }

                        if (voucherDetailEntry.SubsidiaryAccountId != null)
                        {
                            if (voucherDetailEntry.SubsidiaryAccountId > 0)
                            {


                                var subsidiaryAccountLedger = SubsidiaryAccountLedger.GetBySubsidiaryAccountLedgerId((int)voucherDetailEntry.LedgerId);
                                if (subsidiaryAccountLedger != null)
                                    subsidiaryAccountLedger.Delete();

                                if (!IsDoNotUpdateLedger)
                                    SubsidiaryAccountLedger.UpdateSubsidiaryAccountLedgerBalance(subsidiaryAccountId: (int)voucherDetailEntry.SubsidiaryAccountId, accountId: voucherDetailEntry.AccountId, hostBranchId: Enterprise.Controls.Globals.DefaultBranch.BranchId);


                            }
                        }

                        if (voucherDetailEntry.ClientId != null)
                        {
                            if (voucherDetailEntry.ClientId > 0)
                            {


                                var clientLedger = ClientLedger.GetByClientLedgerId((int)voucherDetailEntry.LedgerId);
                                if (clientLedger != null)
                                    clientLedger.Delete();

                                if (!IsDoNotUpdateLedger)
                                    ClientLedger.UpdateClientLedgerBalance(clientId: (int)voucherDetailEntry.ClientId, accountId: voucherDetailEntry.AccountId, hostBranchId: Enterprise.Controls.Globals.DefaultBranch.BranchId);

                            }
                        }

                    }

                    voucherDetailIds.Add(voucherDetailEntry.VoucherDetailId);

                }

                for (int i = 0; i < voucherDetailIds.Count - 1; i++)
                {
                    VoucherDetail vDtl = VoucherDetail.GetByVoucherDetailId(voucherDetailIds[i]);
                    vDtl.Delete();
                }

            }

        }




        public static void GetQtyOrWeight(ref StockOutItem stockOutItem)
        {
            decimal sellingPrice = 0;
            if (stockOutItem.stock != null)
            {
                xDlgCount dlg = new xDlgCount();
                dlg.Text += " - " + stockOutItem.stock.Description;
                dlg.StockInventoryId = stockOutItem.stockInventory.StockInventoryId;
                dlg.StockClassId = stockOutItem.stock.StockClassId;
                dlg.UnitCost = stockOutItem.UnitCost;
                dlg.SerialNumbers = stockOutItem.SerialNumbers;
                dlg.SetStockOnHand(stockOutItem.OnHand);
                dlg.SetDescription(stockOutItem.stock.Description.Trim() + (stockOutItem.stock.IsItemTracked ? " SN: " + stockOutItem.SerialNumbers : ""));

                if (stockOutItem.stock.IsItemTracked)
                    if (stockOutItem.SerialNumbers != null)
                    {
                        dlg.QtyOrWeight = stockOutItem.Quantity;
                        dlg.calcEditQty.EditValue = dlg.QtyOrWeight; ;
                        dlg.calcEditQty.Properties.ReadOnly = true;
                        dlg.calcEditQty.Enabled = false;
                        dlg.IsDoNotGetQuantity = true;
                    }

                BuyerDiscount buyerDiscount = null;

                buyerDiscount = BuyerDiscount.GetByStockClassIdAndBranchId(Convert.ToInt32(stockOutItem.stock.StockClassId), Enterprise.Controls.Globals.DefaultBranch.BranchId);

                if (buyerDiscount == null)
                {
                    buyerDiscount = BuyerDiscount.GetByBuyerIsDealerAndBranchId(Convert.ToBoolean(stockOutItem.IsDealer), Enterprise.Controls.Globals.DefaultBranch.BranchId);
                    if (buyerDiscount != null)
                    {
                        stockOutItem.PercentDiscount = buyerDiscount.DiscountRate;
                        var unitPriceDiscount = (Convert.ToDecimal(stockOutItem.stockInventory.RetailPrice) * buyerDiscount.DiscountRate);
                        // gridView1.SetRowCellValue(gridView1.FocusedRowHandle, gridView1.Columns["UnitPrice"], Convert.ToDecimal(retailPrice) - unitPriceDiscount);
                        // drs["Discount"] = BuyerDiscount.PercentDiscount * 100;
                        // gridView1.SetRowCellValue(gridView1.FocusedRowHandle, gridView1.Columns["UnitPriceDiscount"], unitPriceDiscount);
                    }

                }
                if (stockOutItem.IsDealer)
                {
                    dlg.UnitPrice = stockOutItem.stockInventory.WholesalePrice;
                }
                else
                    dlg.UnitPrice = stockOutItem.stockInventory.RetailPrice;


                if (stockOutItem.UnitCost > 0)
                {
                    dlg.SetUnitCost(stockOutItem.UnitCost);
                }
                if (stockOutItem.PercentDiscount > 0)
                    dlg.SetPercentDiscount(stockOutItem.PercentDiscount * 100);
                if (stockOutItem.stockInventory.RetailPrice > 0)
                    dlg.SetRetailPrice(stockOutItem.stockInventory.RetailPrice);
                dlg.SetUnitPrice();

                if ((stockOutItem.stockInventory.RetailPrice == 0 && !stockOutItem.IsDealer) || !Enterprise.Controls.Globals.IsFrontEndForFood)
                    dlg.IsGetUnitPrice = true;

                if (stockOutItem.stockInventory.StockInventoryId > 0 && !stockOutItem.IsDealer)
                {
                    if (stockOutItem.CustomerId != null)
                        sellingPrice = SellingPrice.GetByCustomerIdAndStockInventory((int)stockOutItem.CustomerId, stockOutItem.stockInventory);
                    if (stockOutItem.MemberId != null)
                        sellingPrice = SellingPrice.GetByMemberIdAndStockInventory((int)stockOutItem.MemberId, stockOutItem.stockInventory);
                    if (stockOutItem.BranchId != null)
                        sellingPrice = SellingPrice.GetByBranchIdAndStockInventory((int)stockOutItem.BranchId, stockOutItem.stockInventory);
                    if (stockOutItem.PersonnelId != null)
                        sellingPrice = SellingPrice.GetByPersonnelIdAndStockInventory((int)stockOutItem.PersonnelId, stockOutItem.stockInventory);
                    if (stockOutItem.ContactId != null)
                        sellingPrice = SellingPrice.GetByContactIdAndStockInventory((int)stockOutItem.ContactId, stockOutItem.stockInventory);
                    if (stockOutItem.ClientId != null)
                        sellingPrice = SellingPrice.GetByClientIdAndStockInventory((int)stockOutItem.ClientId, stockOutItem.stockInventory);
                    if (stockOutItem.ProviderId != null)
                        sellingPrice = SellingPrice.GetByProviderIdAndStockInventory((int)stockOutItem.ProviderId, stockOutItem.stockInventory);
                    if (stockOutItem.SubsidiaryAccountId != null)
                        sellingPrice = SellingPrice.GetBySubsidiaryAccountIdAndStockInventory((int)stockOutItem.ContactId, stockOutItem.stockInventory);




                    if (sellingPrice != 0)
                        dlg.SetSellingPrice(sellingPrice);
                }

                dlg.ShowDialog();

                if (dlg.DialogResult == DialogResult.OK)
                {
                    stockOutItem.IsTakeOut = dlg.IsTakeOUT;
                    stockOutItem.Quantity = (decimal)dlg.QtyOrWeight;
                    if (dlg.IsGetUnitPrice)
                    {
                        stockOutItem.UnitPrice = (decimal)dlg.UnitPrice;
                        //this.ActiveButton.StockInventory.RetailPrice = Convert.ToDecimal(dlg.UnitPrice);
                    }
                    stockOutItem.DiscountAmount = dlg.DiscountAmount;
                    stockOutItem.PercentDiscount = dlg.DiscountPercentage;
                    stockOutItem.UnitCost = Convert.ToDecimal(dlg.UnitCost);
                    stockOutItem.IsIgnoreCost = dlg.IsIgnoreCost;
                    //RaiseOnStockConfirmedUpdatedEvent();
                }
                else
                    stockOutItem.IsAborted = true;
                //if (ActiveButton.IsOther)
                //{
                //    ActiveButton.IsOther = false;
                //    ActiveButton.StockInventoryId = 0;
                //    ActiveButton.StockInventory = null;
                //    ActiveButton.Stock = null;
                //}
                //if (dlg.DialogResult == DialogResult.Cancel)
                //    RaiseOnStockEntryAbortedEvent();


            }
        }

        public static void GetQtyOrWeight<TStockTransactionDetail>(StockInventory inv, ref TStockTransactionDetail xctlStockTransactionDetail, ref xctlPOS xctlPOS1)
        {
            SellingPrice sellingPrice = null;
            Stock stock = null;
            if (inv != null)
                stock = Stock.GetByStockId(inv.StockId);
            Package package = Package.GetByPackageId(Convert.ToInt32(inv.PackageId));
            if (stock != null)
            {
                xDlgCount dlg = new xDlgCount();
                dlg.Text += " - " + stock.Description;
                dlg.SetDescription(stock.Description);
                dlg.StockInventoryId = inv.StockInventoryId;
                dlg.StockClassId = stock.StockClassId;
                dlg.SetStockOnHand(inv.OnHand);

                //if (this.tscrnStockDialog1.IsDealer)
                //    dlg.UnitPrice = inv.WholesalePrice;
                //else
                dlg.SetUnitCost(Convert.ToDecimal(inv.AverageCost) > 0 ? Convert.ToDecimal(inv.AverageCost) : Convert.ToDecimal(inv.UnitCost));

                dlg.UnitPrice = inv.RetailPrice;
                dlg.SetUnitPrice();

                if (inv.RetailPrice == 0 || !Enterprise.Controls.Globals.IsFrontEndForFood)
                    dlg.IsGetUnitPrice = true;

                if (inv.StockInventoryId > 0)
                {

                    //if (this.xctlDRHeader1.CustomerId != 0)
                    //    sellingPrice = SellingPrice.GetByCustomerIdAndInventoryId((int)this.xctlDRHeader1.CustomerId, (int)inv.StockInventoryId);
                    //if (this.xctlDRHeader1.Member != null)
                    //    sellingPrice = SellingPrice.GetByMemberIdAndInventoryId((int)this.xctlDRHeader1.Member.MemberId, (int)inv.StockInventoryId);
                    //if (this.xctlDRHeader1.Branch != null)
                    //    sellingPrice = SellingPrice.GetByBranchIdAndInventoryId((int)this.xctlDRHeader1.Branch.BranchId, (int)inv.StockInventoryId);
                    //if (this.xctlDRHeader1.Personnel != null)
                    //    sellingPrice = SellingPrice.GetByPersonnelIdAndInventoryId((int)this.xctlDRHeader1.Personnel.PersonnelId, (int)inv.StockInventoryId);
                    //if (this.xctlDRHeader1.Contact != null)
                    //    sellingPrice = SellingPrice.GetByContactIdAndInventoryId((int)this.xctlDRHeader1.Contact.ContactId, (int)inv.StockInventoryId);
                    //if (this.xctlDRHeader1.Provider != null)
                    //    sellingPrice = SellingPrice.GetByProviderIdAndInventoryId((int)this.xctlDRHeader1.Provider.ProviderId, (int)inv.StockInventoryId);

                    if (sellingPrice != null)
                        dlg.SetSellingPrice(sellingPrice);

                    dlg.ShowDialog();

                    if (dlg.DialogResult == DialogResult.OK)
                    {
                        if (xctlStockTransactionDetail is xctlSalesDetail)
                            (xctlStockTransactionDetail as xctlSalesDetail).AddSaleItem(stockInv: inv, sellingPrice != null ? sellingPrice.UnitPrice : Convert.ToDecimal(dlg.UnitPrice), IsTakeOUT: true, qty: dlg.QtyOrWeight, uom: package != null ? package.StockPackageType : inv.GetUoM(), IsNotVATable: inv.IsRetailPriceVATExclusive, IsIgnoreCost: dlg.IsIgnoreCost, serialNumbers: dlg.SerialNumbers);

                        if (xctlStockTransactionDetail is xctlIssueDetail)
                            (xctlStockTransactionDetail as xctlIssueDetail).AddSaleItem(stockInv: inv, sellingPrice != null ? sellingPrice.UnitPrice : Convert.ToDecimal(dlg.UnitPrice), IsTakeOUT: true, qty: dlg.QtyOrWeight, uom: package != null ? package.StockPackageType : inv.GetUoM(), IsNotVATable: inv.IsRetailPriceVATExclusive, IsIgnoreCost: dlg.IsIgnoreCost);

                        if (xctlPOS1 != null)
                        {
                            xctlPOS1.ClearCommandText();
                            xctlPOS1.FocusMe();
                        }
                        // this.xctlSalesDetail1.AddSaleItem(inv, sellingPrice != null ? sellingPrice.UnitPrice : Convert.ToDecimal(dlg.UnitPrice), IsTakeOUT: dlg.IsTakeOUT, qty: dlg.QtyOrWeight, uom: package.StockPackageType, IsNotVATable: false);
                    }

                    //if (ActiveButton.IsOther)
                    //{
                    //    ActiveButton.IsOther = false;
                    //    inv.StockInventoryId = 0;
                    //    ActiveButton.StockInventory = null;
                    //    ActiveButton.Stock = null;
                    //}

                }

            }
        }



        public static void ProcessKeyboardInput<TStockTransactionDetail>(string keyboardBufferValue, ref TStockTransactionDetail stockTransactionDetails, xctlPOS xctlPOS1 = null)
        {
            bool IsEditMode = false;
            if (stockTransactionDetails is xctlIssueDetail)
            {
                IsEditMode = (stockTransactionDetails as xctlIssueDetail).IsEditMode;

            }
            if (stockTransactionDetails is xctlSalesDetail)
            {
                IsEditMode = (stockTransactionDetails as xctlSalesDetail).IsEditMode;

            }

            bool IsProcessed = false;

            if (string.IsNullOrEmpty(keyboardBufferValue))
                return;

            if (keyboardBufferValue.Length >= 6)
            {

                if (keyboardBufferValue.Length == 6)
                {
                    string poItemId = keyboardBufferValue; //.Substring(0);
                    if (poItemId.Substring(0, 1) == "3")
                    {
                        PurchaseOrderDetailForStock poStock = PurchaseOrderDetailForStock.GetByPurchaseOrderStockId(Convert.ToInt32(keyboardBufferValue));

                        if (poStock != null)
                        {
                            XPCollection invList = StockInventory.GetByStockIdAndWarehouseIdAndPackageId(poStock.StockId, Enterprise.Controls.Globals.DefaultBranch.WarehouseId, poStock.PackageId);
                            if (invList.Count == 1)
                            {
                                GetQtyOrWeight(invList[0] as StockInventory, ref stockTransactionDetails, ref xctlPOS1);
                                if (xctlPOS1 != null)
                                {
                                    xctlPOS1.ClearCommandText();
                                    xctlPOS1.FocusMe();
                                }
                                IsProcessed = true;
                            }
                        }

                    }
                    if (poItemId.Substring(0, 1) == "5")
                    {
                        StockReceiptDetail rrStock = StockReceiptDetail.GetByStockReceiptDetailId(Convert.ToInt32(poItemId));

                        if (rrStock != null)
                        {
                            XPCollection invList = StockInventory.GetByStockIdAndWarehouseIdAndPackageId(Convert.ToInt32(rrStock.StockId), Enterprise.Controls.Globals.DefaultBranch.WarehouseId, Convert.ToInt32(rrStock.PackageId));
                            if (invList.Count == 1)
                            {
                                if (rrStock.SerialNumbers != null)
                                {
                                    ProcessStockReceiptItem(keyboardBufferValue, rrStock, ref stockTransactionDetails, xctlPOS1, IsEditMode: IsEditMode);

                                }
                                else
                                {
                                    GetQtyOrWeight(invList[0] as StockInventory, ref stockTransactionDetails, ref xctlPOS1);
                                }

                                IsProcessed = true;
                            }
                            else
                                if (invList.Count > 1)
                            {
                                MessageBox.Show($"This item has {invList.Count} inventory entries.");
                                if (rrStock.SerialNumbers != null)
                                {
                                    ProcessStockReceiptItem(keyboardBufferValue, rrStock, ref stockTransactionDetails, xctlPOS1, IsEditMode: IsEditMode);

                                }

                            }

                        }
                    }
                }
                else
                {


                }


            }

            if (!IsProcessed)
            {
                StockOutItem stockOut;
                stockOut = new StockOutItem();
                ItemTracking item = ItemTracking.GetBySerialNumber(keyboardBufferValue.Trim());
                if (item != null)
                {
                    //get stockInventoryId of home branch by geeting the assigned inventory Id upon stock receipt
                    ItemTrackingLedger itemTrackingLedger = ItemTrackingLedger.GetByItemTrackingLedgerId(item.LastItemTrackingLedgerId);

                    //var inv = StockInventory.GetByInventoryId((int)item.StockInventoryId.);
                    stockOut.stockInventory = StockInventory.GetByInventoryId(itemTrackingLedger.StockInventoryId);

                    stockOut.SerialNumbers = item.SerialNumber;
                    stockOut.Quantity = 1;
                    if (stockOut.stockInventory != null)
                        stockOut.UnitCost = Convert.ToDecimal(item.UnitCost);
                }
                else
                {
                    stockOut.stockInventory = StockInventory.GetByBarCodeAndWarehouseId(id: keyboardBufferValue.Trim(), Enterprise.Controls.Globals.DefaultBranch.WarehouseId);
                    if (stockOut.stockInventory != null)
                    {
                        stockOut.UnitCost = Convert.ToDecimal(stockOut.stockInventory.AverageCost);
                        stockOut.UnitPrice = Convert.ToDecimal(stockOut.stockInventory.RetailPrice);
                    }
                }

                if (stockOut.stockInventory != null)
                {
                    stockOut.stock = Stock.GetByStockId(stockOut.stockInventory.StockId);

                    Enterprise.Controls.Globals.GetQtyOrWeight(ref stockOut);
                    if (!stockOut.IsAborted)
                    {
                        if (stockTransactionDetails is xctlIssueDetail)
                        {
                            (stockTransactionDetails as xctlIssueDetail).IsEditMode = true;
                            (stockTransactionDetails as xctlIssueDetail).AddItemIssued(stockOut);
                        }
                        if (stockTransactionDetails is xctlSalesDetail)
                        {

                            (stockTransactionDetails as xctlSalesDetail).IsEditMode = true;
                            (stockTransactionDetails as xctlSalesDetail).AddSaleItem(stockOut.stockInventory, unitPrice: stockOut.UnitPrice, IsTakeOUT: stockOut.IsTakeOut, qty: stockOut.Quantity, uom: stockOut.stockInventory.GetUoM(), IsNotVATable: false);

                        }
                    }
                }
                else
                    MessageBox.Show("Keyboard Input Not Processed");

                if (xctlPOS1 != null)
                {
                    xctlPOS1.ClearCommandText();
                    xctlPOS1.FocusMe();
                }
            }



        }

        public static void ProcessStockReceiptItem<TStockTransactionDetail>(string keyboardBufferValue, StockReceiptDetail rrStock, ref TStockTransactionDetail stockTransactionDetails, xctlPOS xctlPOS1 = null, bool IsEditMode = false)
        {
            string[] sn = rrStock.SerialNumbers.Split(',');
            if (sn.Length == 1)
            {
                ItemTracking item = ItemTracking.GetBySerialNumber(keyboardBufferValue.Trim());
                if (item != null)
                {
                    if (item.ItemStatusId.ItemStatusId == Convert.ToInt32(Enterprise.Controls.Globals.ItemStatus.ForSale))
                    {
                        //get stockInventoryId of home branch by getting the assigned inventory Id upon stock receipt
                        ItemTrackingLedger itemTrackingLedger = ItemTrackingLedger.GetByItemTrackingLedgerId(item.LastItemTrackingLedgerId);

                        //var inv = StockInventory.GetByInventoryId((int)item.StockInventoryId.);
                        StockOutItem stockOut = new StockOutItem();
                        stockOut.stockInventory = StockInventory.GetByInventoryId(itemTrackingLedger.StockInventoryId);
                        stockOut.stock = Stock.GetByStockId(stockOut.stockInventory.StockId);
                        stockOut.SerialNumbers = item.SerialNumber;
                        stockOut.Quantity = 1;
                        stockOut.UnitCost = Convert.ToDecimal(item.UnitCost);

                        Enterprise.Controls.Globals.GetQtyOrWeight(ref stockOut);
                        if (!stockOut.IsAborted)
                        {
                            if (stockTransactionDetails is xctlIssueDetail)
                            {
                                (stockTransactionDetails as xctlIssueDetail).IsEditMode = true;
                                (stockTransactionDetails as xctlIssueDetail).AddItemIssued(stockOut);
                            }
                            if (stockTransactionDetails is xctlSalesDetail)
                            {
                                (stockTransactionDetails as xctlSalesDetail).IsEditMode = true;
                                (stockTransactionDetails as xctlSalesDetail).AddSaleItem(stockOut.stockInventory, unitPrice: stockOut.UnitPrice, IsTakeOUT: stockOut.IsTakeOut, qty: stockOut.Quantity, uom: stockOut.stockInventory.GetUoM(), IsNotVATable: false);

                            }
                        }

                    }
                }

            }

            else
            {
                bool isAvailable = false;
                decimal unitPrice = 0;
                decimal unitCost = 0;
                decimal freightCost = 0;
                string serialNumbers = "";
                int itemCount = 0;
                int? StockIssuanceDetailId = null;
                int? deliveryDetailId = null;

                foreach (string serialNumber in sn)
                {
                    ItemTracking item = ItemTracking.GetBySerialNumber(serialNumber.Trim());
                    if (item != null)
                    {
                        if (item.ItemStatusId.ItemStatusId == Convert.ToInt32(Enterprise.Controls.Globals.ItemStatus.ForSale))
                        {
                            isAvailable = true; break;
                        }
                    }
                }
                if (isAvailable)
                {

                    StockInventory inv = StockInventory.GetByInventoryId(Convert.ToInt32(rrStock.InventoryId));
                    serialNumbers = Enterprise.Controls.Globals.GetSerialNumbersFromItemTracking(stock: Stock.GetByStockId(inv.StockId), StockInventoryId: inv.StockInventoryId, serialNumbers, out itemCount, out unitPrice, out unitCost, out freightCost, deliveryDetailId: deliveryDetailId, stockIssuanceDetailId: StockIssuanceDetailId, stockReceiptDetailId: rrStock.StockReceiptDetailId, IsEdit: IsEditMode);

                    //get stockInventoryId of home branch by geeting the assigned inventory Id upon stock receipt
                    // ItemTrackingLedger itemTrackingLedger = ItemTrackingLedger.GetByItemTrackingLedgerId(item.LastItemTrackingLedgerId);

                    //var inv = StockInventory.GetByInventoryId((int)item.StockInventoryId.);
                    StockOutItem stockOut = new StockOutItem();
                    stockOut.stockInventory = inv;// StockInventory.GetByInventoryId(itemTrackingLedger.StockInventoryId);
                    stockOut.stock = Stock.GetByStockId(stockOut.stockInventory.StockId);
                    stockOut.SerialNumbers = serialNumbers;
                    stockOut.Quantity = itemCount;
                    stockOut.UnitCost = Convert.ToDecimal(unitCost);

                    Enterprise.Controls.Globals.GetQtyOrWeight(ref stockOut);
                    if (!stockOut.IsAborted)
                    {
                        if (stockTransactionDetails is xctlIssueDetail)
                        {
                            (stockTransactionDetails as xctlIssueDetail).IsEditMode = true;
                            (stockTransactionDetails as xctlIssueDetail).AddItemIssued(stockOut);
                        }
                        if (stockTransactionDetails is xctlSalesDetail)
                        {
                            (stockTransactionDetails as xctlSalesDetail).IsEditMode = true;
                            (stockTransactionDetails as xctlSalesDetail).AddSaleItem(stockOut.stockInventory, unitPrice: stockOut.UnitPrice, IsTakeOUT: stockOut.IsTakeOut, qty: stockOut.Quantity, uom: stockOut.stockInventory.GetUoM(), IsNotVATable: false);

                        }
                    }
                }


            }

        }

        public static void GetStockBySerialNumber<TStockTransactionDetail>(ref TStockTransactionDetail stockTransactionDetails)
        {
            Enterprise.Controls.Dialogs.xfrmItemTrackingSearch xfrm = new Controls.Dialogs.xfrmItemTrackingSearch();

            //if (StockInventoryId != null)
            //{
            //    StockInventory invStock = StockInventory.GetByInventoryId((int)StockInventoryId);
            //    Stock stock = Stock.GetByStockId(invStock.StockId);

            //    xfrm.StockId = stock.StockId;

            //    xfrm.LoadStockDescription(stock.Description, stock.UnitOfMeasure);
            //    xfrm.ShowHeader(IsShow: true);
            //}
            //else

            xfrm.ShowHeader();

            xfrm.ShowDialog();
            if (xfrm.DialogResult == DialogResult.OK)
            {

                GetStockOutDetails(Convert.ToInt32(xfrm.FocusedRow["StockInventoryId"]), ref stockTransactionDetails);
            }


            //this.xctlIssueDetail1.AddItemIssued(Convert.ToInt32(xfrm.FocusedRow["StockInventoryId"]), xpdvRow: xfrm.FocusedRow, serialNumber: xfrm.SerialNumbers);

        }



        public static void ShowStockClass<TStockTransactionDetail>(ref TStockTransactionDetail stockTransactionDetails, string strInnerJoin = null, string strWhere = null)
        {
            //strWhere += strWhere != null ? " AND " : " WHERE " + " IsActive=1";            strWhere += strWhere!=null ? " AND  StockClass.IsActive=1": " WHERE StockClass.IsActive=1";
            strWhere += strWhere != null ? " AND  StockClass.IsActive=1" : " WHERE StockClass.IsActive=1";

            Enterprise.Controls.Dialogs.xdlgStockClass dlg = new Controls.Dialogs.xdlgStockClass();
            dlg.strInnerJoin = strInnerJoin;
            dlg.strWhere = strWhere;
            dlg.LoadData();
            dlg.ShowDialog();
            if (dlg.DialogResult == DialogResult.OK)
            {
                Enterprise.Controls.Dialogs.xdlgStockInventoryView xdlg = new Controls.Dialogs.xdlgStockInventoryView();
                xdlg.WhereClause = " WarehouseId=" + Enterprise.Controls.Globals.DefaultBranch.WarehouseId;
                xdlg.LoadData(dlg.StockClassId);
                xdlg.ShowDialog();
                if (xdlg.DialogResult == DialogResult.OK)
                {
                    Enterprise.Controls.Globals.GetStockOutDetails(Convert.ToInt32(xdlg.StockInventoryIdSelected), ref stockTransactionDetails);
                }
            }

        }

        public static void ShowStockInventory<TStockTransactionDetail>(ref TStockTransactionDetail stockTransactionDetails, int stockClassId = 0, int warehouseId = 0, int hostBranchId = 0)
        {
            Enterprise.Controls.Dialogs.xdlgStockInventoryView xdlg = new Controls.Dialogs.xdlgStockInventoryView();

            xdlg.LoadData(stockClassId: stockClassId, wareHouseId: warehouseId == 0 ? Globals.DefaultBranch.WarehouseId : warehouseId, hostBranchId: hostBranchId == 0 ? Globals.DefaultBranch.BranchId : hostBranchId);

            xdlg.ShowDialog();

            if (xdlg.DialogResult == DialogResult.OK)
            {
                GetStockOutDetails(Convert.ToInt32(xdlg.StockInventoryIdSelected), ref stockTransactionDetails);
            }

        }

        public static void GetStockOutDetails<TStockTransactionDetail>(int stockInventoryId, ref TStockTransactionDetail stockTransactionDetails)
        {
            decimal unitPrice = 0;
            decimal unitCost = 0;
            // decimal quantity = 0;
            var stockInv = StockInventory.GetByInventoryId(stockInventoryId);
            // decimal unitCost = 0;
            var stock = Stock.GetByStockId(stockInv.StockId);
            Enterprise.Types.GeneratedTypes.XPO.StockOutItem stockOut = new StockOutItem()
            {
                stock = stock,
                stockInventory = stockInv
            };

            if (stock != null)
                if (stock.IsItemTracked)
                {
                    int itemCount = 0;
                    var serialNumbers = ""; // gridView1.GetRowCellValue(gridView1.FocusedRowHandle, gridView1.Columns["SerialNumbers"]) as string;
                    decimal freightCost = 0;

                    stockOut.SerialNumbers = Enterprise.Controls.Globals.GetSerialNumbersFromItemTracking(stock, stockInv.StockInventoryId, serialNumbers, out itemCount, out unitPrice, out unitCost, out freightCost);

                    //gridView1.SetRowCellValue(gridView1.FocusedRowHandle, gridView1.Columns["SerialNumbers"], serialNumbers);
                    stockOut.Quantity = itemCount;
                    stockOut.UnitCost = unitCost;
                    stockOut.UnitPrice = unitPrice;
                    stockOut.FreightCost = freightCost;
                    // ActiveButton.UnitPrice = unitPrice;
                    // ActiveButton.UnitCost = unitCost;
                    //gridView1.SetRowCellValue(gridView1.FocusedRowHandle, gridView1.Columns["Quantity"], itemCount);
                    //gridView1.SetRowCellValue(gridView1.FocusedRowHandle, gridView1.Columns["UnitPrice"], unitPrice);
                    //if (this.currentBranch != null)
                    //gridView1.SetRowCellValue(gridView1.FocusedRowHandle, gridView1.Columns["UnitCost"], unitCost);
                }

            stockOut.OnHand = stockInv.OnHand;
            Enterprise.Controls.Globals.GetQtyOrWeight(ref stockOut);
            if (!stockOut.IsAborted)
                if (stockTransactionDetails is xctlIssueDetail)
                {
                    (stockTransactionDetails as xctlIssueDetail).IsEditMode = true;
                    (stockTransactionDetails as xctlIssueDetail).AddItemIssued(stockOut);
                }
            if (stockTransactionDetails is xctlSalesDetail)
            {
                (stockTransactionDetails as xctlSalesDetail).IsEditMode = true;
                (stockTransactionDetails as xctlSalesDetail).AddSaleItem(stockOut.stockInventory, unitPrice: stockOut.UnitPrice, IsTakeOUT: stockOut.IsTakeOut, qty: stockOut.Quantity, uom: stockOut.stockInventory.GetUoM(), IsNotVATable: false);

            }
        }

        public static List<VoucherAdjustDetail> GetAdjustmentByVoucherId(Stock stock, decimal qty, string serialNumbers, List<VoucherAdjustDetail> AdjustItems,
            int voucherId,
            decimal unitPrice,
            decimal unitCost,
            decimal unitTaxAmount,
            bool isSold = false,
            int referenceDocumentId = 0,
            int sourceDocumentId = 0)
        {
            DocumentInfoView sourceDocInfo = null;
            string[] SNs = serialNumbers.Split(',');
            string localRemarks = string.Empty;
            string sourceDocRemarks = "";

            string remarks = "";

            if (sourceDocumentId > 0)
            {
                sourceDocInfo = DocumentInfoView.GetByDocumentId(sourceDocumentId);
            }


            // Enterprise.Controls.Globals.GetAccountsByStockAndSerialNumber(stockId: stock.StockId, serialNumber: sn, voucherId: out arVoucherId, unitCost: out unitCost, unitPrice: out unitPrice, isSold: out isSold, unitCostTax: out unitTaxAmount, referenceDocumentId: out referenceDocumentId, sourceDocInfo: out sourceDocInfo);

            //insideComponentsDescription += Enterprise.Controls.Globals.GetInsideComponents(stockId: stock.StockId, serialNumber: sn, session: session);

            if (voucherId > 0)
            {
                if (AdjustItems == null)
                    AdjustItems = new List<VoucherAdjustDetail>();

                bool isExist = false;

                if (referenceDocumentId > 0)
                {
                    var referenceDocInfo = DocumentInfoView.GetByDocumentId(referenceDocumentId);
                    if (!remarks.Contains(referenceDocInfo.DocNo))
                    {
                        if (remarks != "")
                            remarks += $", {referenceDocInfo.DocNo}";
                        else
                            remarks = $" RefDoc: {referenceDocInfo.DocNo}";
                    }
                }

                if (sourceDocumentId > 0)
                {
                    sourceDocInfo = DocumentInfoView.GetByDocumentId(sourceDocumentId);
                    if (sourceDocInfo != null)
                        if (!sourceDocRemarks.Contains(sourceDocInfo.DocNo))
                        {
                            if (sourceDocRemarks != "")
                                sourceDocRemarks += $", {sourceDocInfo.DocNo}";
                            else
                                sourceDocRemarks = $" Source Doc#:{sourceDocInfo.DocumentId} Ref:{sourceDocInfo.DocNo}";
                        }
                }


                for (int i = 0; i < AdjustItems.Count; i++)
                {
                    var voucherAdjustItem = AdjustItems[i];
                    isExist = voucherAdjustItem.VoucherId == voucherId;

                    if (isExist)
                    {
                        VoucherHeader arVoucher = VoucherHeader.GetByVoucherId((int)voucherAdjustItem.VoucherId);
                        if (arVoucher != null)
                        {
                            DocumentInfoView arDocInfo = DocumentInfoView.GetByDocumentId((int)arVoucher.DocumentId);
                            if (arDocInfo != null)
                            {
                                localRemarks = $" Target Voucher Doc#:{arVoucher.DocumentId} Ref:{arDocInfo.DocNo}";
                            }
                        }
                        voucherAdjustItem.AmountToAdjust += unitCost;
                        voucherAdjustItem.TaxAmountToAdjust += unitTaxAmount;
                        if (SNs.Length > 0 && !string.IsNullOrEmpty(serialNumbers))
                            voucherAdjustItem.Remarks = $"({SNs.Length} {stock.UnitOfMeasure.Trim()}) {stock.Description.Trim()} U/C:{string.Format("{0:n2}", unitCost)} SN/s: {serialNumbers}{remarks}{sourceDocRemarks}{localRemarks}";
                        else
                        {
                            if (qty > 0)
                                voucherAdjustItem.Remarks = $"({qty} {stock.UnitOfMeasure.Trim()}) {stock.Description.Trim()} U/C:{string.Format("{0:n2}", unitCost)} {remarks}{sourceDocRemarks}{localRemarks}";
                            else
                                voucherAdjustItem.Remarks = $"({stock.Description.Trim()} U/C:{string.Format("{0:n2}", unitCost)} {remarks}{sourceDocRemarks}{localRemarks}";
                        }
                        break;
                    }
                }

                if (!isExist)
                {
                    localRemarks = string.Empty;
                    var vdtl = new VoucherAdjustDetail();
                    vdtl.VoucherId = voucherId;

                    VoucherHeader arVoucher = VoucherHeader.GetByVoucherId((int)vdtl.VoucherId);
                    if (arVoucher != null)
                    {
                        DocumentInfoView arDocInfo = DocumentInfoView.GetByDocumentId((int)arVoucher.DocumentId);
                        if (arDocInfo != null)
                        {
                            localRemarks = $" Target Voucher Doc#:{arVoucher.DocumentId} Ref:{arDocInfo.DocNo}";
                        }
                    }

                    vdtl.AmountToAdjust = unitCost;
                    vdtl.TaxAmountToAdjust = unitTaxAmount;
                    //vdtl.Remarks = $"({serials.Length} {stock.UnitOfMeasure.Trim()}) {stock.Description.Trim()} SN/s: {serialNumbers} {remarks} {sourceDocRemarks} {localRemarks}";
                    if (SNs.Length > 0 && !string.IsNullOrEmpty(serialNumbers))
                        vdtl.Remarks = $"({SNs.Length} {stock.UnitOfMeasure.Trim()} {stock.Description.Trim()} U/C:{string.Format("{0:n2}", unitCost)} SN/s: {serialNumbers}{remarks}{sourceDocRemarks}{localRemarks}";
                    else
                    {
                        if (qty > 0)
                            vdtl.Remarks = $"({qty} {stock.UnitOfMeasure.Trim()}) {stock.Description.Trim()} U/C:{string.Format("{0:n2}", unitCost)} {remarks}{sourceDocRemarks}{localRemarks}";
                        else
                            vdtl.Remarks = $"({stock.Description.Trim()} U/C:{string.Format("{0:n2}", unitCost)} {remarks}{sourceDocRemarks}{localRemarks}";
                    }
                    AdjustItems.Add(vdtl);
                }

            }


            return AdjustItems;

        }


        #endregion "Inventory"

        #region "Lookup Tables"


        #region "Common Lookup XPCollection"

        public static XPCollection AccessPermissions
        {
            get; set;
        }

        public static XPCollection PermissionDetails
        {
            get; set;
        }

        public static XPCollection Custoners
        {
            get; set;
        }

        public static XPCollection Contacts
        {
            get; set;
        }

        public static XPCollection Persons
        {
            get; set;
        }

        public static XPCollection Providers
        {
            get; set;
        }

        public static XPCollection ChartOfAccounts
        {
            get; set;
        }

        public static XPCollection Stocks
        {
            get; set;
        }

        public static XPCollection StockInventories
        {
            get; set;
        }


        public static StockReceivingCostingInfo GetCurrentARAdjustment(this EnterpriseDataset enterpriseDataset, int salesVoucherId)
        {
            foreach (DataRow row in enterpriseDataset.StockTransactionDetail.Rows)
            {
                if (Convert.IsDBNull(row["IsSelected"]))
                    row["IsSelected"] = false;

                if (Convert.IsDBNull(row["VoucherId"]))
                    row["VoucherId"] = 0;

                if (Convert.IsDBNull(row["StockReceiptDetailId"]))
                    row["StockReceiptDetailId"] = 0;

                if (Convert.IsDBNull(row["SalesReturnDetailId"]))
                    row["SalesReturnDetailId"] = 0;

                if (Convert.IsDBNull(row["AdjustmentVoucherId"]))
                    row["AdjustmentVoucherId"] = 0;

                if (Convert.IsDBNull(row["Quantity"]))
                {
                    row["Quantity"] = 0;
                }

            }

            //linQ to group by requesting branch Id
            var query0 = from StockTransactionDetail in enterpriseDataset.StockTransactionDetail.AsEnumerable()
                         where StockTransactionDetail.Field<Decimal>("Quantity") > 0 && StockTransactionDetail.Field<int>("VoucherId") > 0
                         group StockTransactionDetail by new
                         {
                             StockTransactionDetail.SalesHeaderId,
                             StockTransactionDetail.SalesReturnDetailId,
                             StockTransactionDetail.CostCenterId,
                             StockTransactionDetail.VoucherId,
                         };

            //LINQ to combine items with the same requesting branch
            var query1 = query0.Select(c => new
            {
                SalesHeaderId = c.Key.SalesHeaderId,
                //PurchaseRequestBranchId = c.Key.PurchaseRequestBranchId,
                CostCenterId = c.Key.CostCenterId,
                VoucherId = c.Key.VoucherId,
                SalesDetailIds = string.Join(", ", c.Select(x => string.Format("{0:0000000}", x.Field<int>("SalesDetailId")) + ":" + string.Format("{0:0000000}", x.Field<int>("VoucherId")))), //No uses yet for field VoucherId
                SalesReturnDetailIds = string.Join(", ", c.Select(x => string.Format("{0:#######}", x.Field<int>("SalesReturnDetailId")))),
                AdjustmentVoucherIds = string.Join(", ", c.Select(x => string.Format("{0:0000000}", x.Field<int>("AdjustmentVoucherId")))),
                Description2 = string.Join(", ", c.Select(x => "Sales Item ID" +
                "#" + string.Format("{0:0000000}", x.Field<int>("SalesDetailId")) + " Desc: (" + x.Field<decimal>("Quantity").ToString("###,### ") + x.Field<string>("UnitOfMeasure").Trim() + ") " + x.Field<string>("Description").ToString().Trim() + " Cost: " + string.Format("{0:n2}", x.Field<decimal>("TotalCostTaxIncluded"))))
            });

            var srQuery = from StockTransactionDetail in enterpriseDataset.StockTransactionDetail.AsEnumerable()
                          join itemDescription in query1 on new { StockTransactionDetail.SalesHeaderId, StockTransactionDetail.CostCenterId, StockTransactionDetail.VoucherId } equals new { itemDescription.SalesHeaderId, itemDescription.CostCenterId, itemDescription.VoucherId }
                          where StockTransactionDetail.Field<Decimal>("Quantity") > 0 && StockTransactionDetail.Field<int>("VoucherId") == salesVoucherId
                          group StockTransactionDetail by new
                          {
                              itemDescription.SalesHeaderId,
                              //itemDescription.PurchaseRequestBranchId,
                              StockTransactionDetail.CostCenterId,
                              StockTransactionDetail.VoucherId,
                              itemDescription.Description2,
                              itemDescription.SalesReturnDetailIds,
                              itemDescription.AdjustmentVoucherIds
                          }
                          into g
                          select new
                          {
                              SalesHeaderId = g.Key.SalesHeaderId,
                              //PurchaseRequestBranchId = g.Key.PurchaseRequestBranchId,
                              CostCenterId = g.Key.CostCenterId,
                              SalesVoucherId = g.Key.VoucherId,
                              ItemDescription = g.Key.Description2,
                              SalesReturnDetailIds = g.Key.SalesReturnDetailIds,
                              AdjustmentVoucherIds = g.Key.AdjustmentVoucherIds,
                              TotalPriceTaxIncluded = g.Sum(order => order.Field<decimal>("TotalPriceTaxIncluded")),
                              TotalPriceTaxExcluded = g.Sum(order => order.Field<decimal>("TotalPriceTaxExcluded")),
                              VAT_OutputAmount = g.Sum(order => order.Field<decimal>("VAT_OutputAmount"))
                          };

            var returnItem = new Globals.StockReceivingCostingInfo();
            bool IsPresent = false;
            foreach (var srItem in srQuery)
            {
                IsPresent = true;
                returnItem.SalesHeaderId = srItem.SalesHeaderId;
                //liq.PurchaseRequestBranchId = rrItem.PurchaseRequestBranchId;
                returnItem.CostCenterId = srItem.CostCenterId;
                returnItem.VoucherId = srItem.SalesVoucherId;
                returnItem.ItemDescription = srItem.ItemDescription;
                returnItem.TotalPriceTaxIncluded = srItem.TotalPriceTaxIncluded;
                returnItem.TotalPriceTaxExcluded = srItem.TotalPriceTaxExcluded;
                returnItem.VAT_OutputAmount = srItem.VAT_OutputAmount;
                returnItem.SalesReturnDetailIds = srItem.SalesReturnDetailIds;
                returnItem.AdjustmentVoucherIds = srItem.AdjustmentVoucherIds;
                break;
            }

            return IsPresent ? returnItem : null;

        }


        public static StockReceivingCostingInfo GetCurrentAPAdjustment(this EnterpriseDataset enterpriseDataset, int apVoucherId)
        {
            foreach (DataRow row in enterpriseDataset.StockTransactionDetail.Rows)
            {
                if (Convert.IsDBNull(row["IsSelected"]))
                    row["IsSelected"] = false;

                if (Convert.IsDBNull(row["VoucherId"]))
                    row["VoucherId"] = 0;

                if (Convert.IsDBNull(row["DeliveryId"]))
                    row["DeliveryId"] = 0;

                if (Convert.IsDBNull(row["DeliveryDetailId"]))
                    row["DeliveryDetailId"] = 0;

                if (Convert.IsDBNull(row["PurchaseReturnDetailId"]))
                    row["PurchaseReturnDetailId"] = 0;

                if (Convert.IsDBNull(row["AdjustmentVoucherId"]))
                    row["AdjustmentVoucherId"] = 0;

                if (Convert.IsDBNull(row["Quantity"]))
                {
                    row["Quantity"] = 0;
                }

            }

            //linQ to group by requesting branch Id
            var query0 = from StockTransactionDetail in enterpriseDataset.StockTransactionDetail.AsEnumerable()
                         where StockTransactionDetail.Field<Decimal>("Quantity") > 0 && StockTransactionDetail.Field<int>("VoucherId") > 0
                         group StockTransactionDetail by new
                         {
                             StockTransactionDetail.DeliveryId,
                             StockTransactionDetail.PurchaseReturnDetailId,
                             StockTransactionDetail.CostCenterId,
                             StockTransactionDetail.VoucherId,
                         };

            //LINQ to combine items with the same requesting branch
            var query1 = query0.Select(c => new
            {
                DeliveryId = c.Key.DeliveryId,
                PurchaseReturnDetaild = c.Key.PurchaseReturnDetailId,
                CostCenterId = c.Key.CostCenterId,
                VoucherId = c.Key.VoucherId,
                DeliveryDetailIds = string.Join(", ", c.Select(x => string.Format("{0:0000000}", x.Field<int>("DeliveryDetailId")) + ":" + string.Format("{0:0000000}", x.Field<int>("VoucherId")))), //No uses yet for field VoucherId
                PurchaseReturnDetailIds = string.Join(", ", c.Select(x => string.Format("{0:#######}", x.Field<int>("PurchaseReturnDetailId")))),
                AdjustmentVoucherIds = string.Join(", ", c.Select(x => string.Format("{0:0000000}", x.Field<int>("AdjustmentVoucherId")))),
                Description2 = string.Join(", ", c.Select(x => "Delivery Item ID" +
                "#" + string.Format("{0:0000000}", x.Field<int>("DeliveryDetailId")) + " Desc: (" + x.Field<decimal>("Quantity").ToString("###,### ") + x.Field<string>("UnitOfMeasure").Trim() + ") " + x.Field<string>("Description").ToString().Trim() + " Cost: " + string.Format("{0:n2}", x.Field<decimal>("TotalCostTaxIncluded"))))
            });

            var srQuery = from StockTransactionDetail in enterpriseDataset.StockTransactionDetail.AsEnumerable()
                          join itemDescription in query1 on new { StockTransactionDetail.DeliveryId, StockTransactionDetail.CostCenterId, StockTransactionDetail.VoucherId } equals new { itemDescription.DeliveryId, itemDescription.CostCenterId, itemDescription.VoucherId }
                          where StockTransactionDetail.Field<Decimal>("Quantity") > 0 && StockTransactionDetail.Field<int>("VoucherId") == apVoucherId
                          group StockTransactionDetail by new
                          {
                              itemDescription.DeliveryId,
                              //itemDescription.PurchaseRequestBranchId,
                              StockTransactionDetail.CostCenterId,
                              StockTransactionDetail.VoucherId,
                              itemDescription.Description2,
                              itemDescription.PurchaseReturnDetailIds,
                              itemDescription.AdjustmentVoucherIds
                          }
                          into g
                          select new
                          {
                              DeliveryId = g.Key.DeliveryId,
                              //PurchaseRequestBranchId = g.Key.PurchaseRequestBranchId,
                              CostCenterId = g.Key.CostCenterId,
                              DeliveryVoucherId = g.Key.VoucherId,
                              ItemDescription = g.Key.Description2,
                              PurchaseReturnDetailIds = g.Key.PurchaseReturnDetailIds,
                              AdjustmentVoucherIds = g.Key.AdjustmentVoucherIds,
                              TotalCostTaxIncluded = g.Sum(order => order.Field<decimal>("TotalCostTaxIncluded")),
                              TotalCostTaxExcluded = g.Sum(order => order.Field<decimal>("TotalCostTaxExcluded")),
                              TotalPriceTaxIncluded = g.Sum(order => order.Field<decimal>("TotalPriceTaxIncluded")),
                              TotalPriceTaxExcluded = g.Sum(order => order.Field<decimal>("TotalPriceTaxExcluded")),
                              VAT_OutputAmount = g.Sum(order => order.Field<decimal>("VAT_OutputAmount"))
                          };

            var returnItem = new Globals.StockReceivingCostingInfo();
            bool IsPresent = false;
            foreach (var srItem in srQuery)
            {
                IsPresent = true;
                returnItem.DeliveryId = srItem.DeliveryId;
                //liq.PurchaseRequestBranchId = rrItem.PurchaseRequestBranchId;
                returnItem.CostCenterId = srItem.CostCenterId;
                returnItem.VoucherId = srItem.DeliveryVoucherId;
                returnItem.ItemDescription = srItem.ItemDescription;
                returnItem.TotalCostTaxIncluded = srItem.TotalCostTaxIncluded;
                returnItem.TotalCostTaxExcluded = srItem.TotalCostTaxExcluded;
                returnItem.TotalPriceTaxIncluded = srItem.TotalPriceTaxIncluded;
                returnItem.TotalPriceTaxExcluded = srItem.TotalPriceTaxExcluded;
                returnItem.VAT_OutputAmount = srItem.VAT_OutputAmount;
                returnItem.PurchaseReturnDetailIds = srItem.PurchaseReturnDetailIds;
                returnItem.AdjustmentVoucherIds = srItem.AdjustmentVoucherIds;
                break;
            }

            return IsPresent ? returnItem : null;

        }



        #endregion



        private static ICollection _StockInventoryList;
        public static ICollection StockInventoryList
        {
            get
            {
                if (_StockInventoryList == null)
                    _StockInventoryList = StockInventory.GetByStockClassIdAndWarehouseId(CurrentStockClassId, CurrentWarehouseId);
                else
                {
                    if (_StockInventoryList.Count == 0)
                        StockInventoryListRefresh();
                    // _StockInventoryList = StockInventory.GetByStockClassIdAndWarehouseId(CurrentStockClassId, CurrentWarehouseId);
                }
                return _StockInventoryList;
            }
            set
            {
                _StockInventoryList = value;
            }
        }


        public static void StockInventoryListRefresh()
        {
            StockInventoryList = StockInventory.GetByAllByWarehouseId(CurrentWarehouseId);
        }

        private static XPCollection _StockList;
        public static XPCollection StockList
        {
            get
            {
                if (_StockList == null)
                {
                    ICollection list;
                    list = Stock.GetByStockClassId(CurrentStockClassId);
                    _StockList = new XPCollection(new Session(), typeof(Stock), true);
                    // _StockList.AddRange(list);
                }

                return _StockList;
            }
            set
            {
                _StockList = value;
            }
        }
        public static void StockListRefresh()
        {
            Session session = null;
            if (Enterprise.Controls.Globals.DataSessions.SessionLocal != null)
                session = Enterprise.Controls.Globals.DataSessions.SessionLocal;

            StockList = Stock.GetByAll(session);

        }

        private static XPDataView _CustomerLookUp;

        private static XPDataView _ClientLookUp;
        public static XPDataView CustomerLookUp
        {
            get
            {
                if (!IsInDesignMode())
                {
                    if (_CustomerLookUp == null)
                        _CustomerLookUp = Customer.GetCustomerLookupByCompanyIdAndBranchId(CompanyId: DefaultBranch.CompanyId, BranchId: DefaultBranch.BranchId);
                    else
                    {
                        if (_CustomerLookUp.Count == 0)
                            _CustomerLookUp = Customer.GetCustomerLookupByCompanyIdAndBranchId(CompanyId: DefaultBranch.CompanyId, BranchId: DefaultBranch.BranchId);

                    }
                }
                return _CustomerLookUp;
            }
            set
            {
                _CustomerLookUp = value;
            }
        }

        public static XPDataView ClientLookUp
        {
            get
            {
                if (!IsInDesignMode())
                {
                    if (_ClientLookUp == null)
                        _ClientLookUp = Client.GetClientLookupByCompanyIdAndBranchId(DefaultBranch.CompanyId, DefaultBranch.BranchId);
                    else
                    {
                        if (_ClientLookUp.Count == 0)
                            _ClientLookUp = Client.GetClientLookupByCompanyIdAndBranchId(DefaultBranch.CompanyId, DefaultBranch.BranchId);

                    }
                }
                return _ClientLookUp;
            }
            set
            {
                _ClientLookUp = value;
            }
        }

        public static XPDataView CustomerLookUpRefresh()
        {
            Session session = null;
            if (Enterprise.Controls.Globals.DataSessions.SessionLocal != null)
                session = Enterprise.Controls.Globals.DataSessions.SessionLocal;
            else
                session = new Session();

            return _CustomerLookUp = Customer.GetCustomerLookupByCompanyIdAndBranchId(CompanyId: DefaultBranch.CompanyId, BranchId: DefaultBranch.BranchId, IsRefresh: true, session: session);

        }

        public static XPDataView ItemTrackingStatusLookup
        {
            get;
            set;
        }

        private static XPDataView _ContactLookUp;
        public static XPDataView ContactLookUp
        {
            get
            {
                if (!IsInDesignMode())
                {
                    if (_ContactLookUp == null)

                        _ContactLookUp = Contact.GetContactLookupByCompanyId(Globals.DefaultCompany.CompanyId);
                    else
                        if (_ContactLookUp.Count == 0)
                        _ContactLookUp = Contact.GetContactLookupByCompanyId(Globals.DefaultCompany.CompanyId);
                }
                return _ContactLookUp;

            }
            set
            {
                _ContactLookUp = value;
            }
        }

        public static void ContactLookUpRefresh()
        {
            Session session = null;
            //  if (Enterprise.Controls.Globals.DataSessions.SessionLocal != null)
            //      session = Enterprise.Controls.Globals.DataSessions.SessionLocal;
            //  else
            session = new Session();

            _ContactLookUp = Contact.GetContactLookupByCompanyId(Globals.DefaultCompany.CompanyId, session: session);
        }

        private static XPDataView _SectionLookUp;
        public static XPDataView SectionLookUp
        {
            get
            {
                if (!IsInDesignMode())
                {
                    if (_SectionLookUp == null)

                        _SectionLookUp = Section.GetSectionLookupByCompanyId(Globals.DefaultCompany.CompanyId);
                    else
                        if (_SectionLookUp.Count == 0)
                        _SectionLookUp = Section.GetSectionLookupByCompanyId(Globals.DefaultCompany.CompanyId);
                }
                return _SectionLookUp;

            }
            set
            {
                _SectionLookUp = value;
            }
        }

        public static void SectionLookUpRefresh()
        {
            Session session = null;
            //  if (Enterprise.Controls.Globals.DataSessions.SessionLocal != null)
            //      session = Enterprise.Controls.Globals.DataSessions.SessionLocal;
            //  else
            session = new Session();

            _SectionLookUp = Section.GetSectionLookupByCompanyId(Globals.DefaultCompany.CompanyId, session: session);
        }




        private static XPDataView _DivisionLookUp;
        public static XPDataView DivisionLookUp
        {
            get
            {
                if (!IsInDesignMode())
                {
                    if (_DivisionLookUp == null)

                        _DivisionLookUp = Division.GetDivisionLookupByCompanyId(Globals.DefaultCompany.CompanyId);
                    else
                        if (_DivisionLookUp.Count == 0)
                        _DivisionLookUp = Division.GetDivisionLookupByCompanyId(Globals.DefaultCompany.CompanyId);
                }
                return _DivisionLookUp;

            }
            set
            {
                _DivisionLookUp = value;
            }
        }

        public static void DivisionLookUpRefresh()
        {
            Session session = null;
            //  if (Enterprise.Controls.Globals.DataSessions.SessionLocal != null)
            //      session = Enterprise.Controls.Globals.DataSessions.SessionLocal;
            //  else
            session = new Session();

            _DivisionLookUp = Division.GetDivisionLookupByCompanyId(Globals.DefaultCompany.CompanyId, session: session);
        }


        private static XPDataView _DepartmentLookUp;
        public static XPDataView DepartmentLookUp
        {
            get
            {
                if (!IsInDesignMode())
                {
                    if (_DepartmentLookUp == null)

                        _DepartmentLookUp = Department.GetDepartmentLookupByCompanyId(Globals.DefaultCompany.CompanyId);
                    else
                        if (_DepartmentLookUp.Count == 0)
                        _DepartmentLookUp = Department.GetDepartmentLookupByCompanyId(Globals.DefaultCompany.CompanyId);
                }
                return _DepartmentLookUp;

            }
            set
            {
                _DepartmentLookUp = value;
            }
        }

        public static void DepartmentLookUpRefresh()
        {
            Session session = null;
            //  if (Enterprise.Controls.Globals.DataSessions.SessionLocal != null)
            //      session = Enterprise.Controls.Globals.DataSessions.SessionLocal;
            //  else
            session = new Session();

            _DepartmentLookUp = Department.GetDepartmentLookupByCompanyId(Globals.DefaultCompany.CompanyId, session: session);
        }



        private static XPDataView _JobPositionLookUp;
        public static XPDataView JobPositionLookUp
        {
            get
            {
                if (!IsInDesignMode())
                {
                    if (_JobPositionLookUp == null)

                        _JobPositionLookUp = JobPosition.GetJobPositionLookup();
                    else
                        if (_JobPositionLookUp.Count == 0)
                        _JobPositionLookUp = JobPosition.GetJobPositionLookup();
                }
                return _JobPositionLookUp;

            }
            set
            {
                _JobPositionLookUp = value;
            }
        }

        public static void JobPositionLookUpRefresh()
        {
            Session session = null;
            //  if (Enterprise.Controls.Globals.DataSessions.SessionLocal != null)
            //      session = Enterprise.Controls.Globals.DataSessions.SessionLocal;
            //  else
            session = new Session();

            _JobPositionLookUp = JobPosition.GetJobPositionLookup(session: session);
        }




        public static string ProviderClass
        {
            get;
            set;
        }

        private static XPDataView _ProviderLookUp;
        public static XPDataView ProviderLookUp
        {
            get
            {
                if (_ProviderLookUp != null)
                {
                    if (_ProviderLookUp.Count == 0)
                        _ProviderLookUp = Provider.GetProviderLookupByBranchIdAndProviderClass(DefaultBranch.BranchId, ProviderClass);
                }
                else
                {
                    _ProviderLookUp = Provider.GetProviderLookupByBranchIdAndProviderClass(DefaultBranch.BranchId, ProviderClass);
                }
                return _ProviderLookUp;
            }
            set
            {
                _ProviderLookUp = value;
            }
        }


        public static void MemberLookUpRefresh()
        {
            Session session = null;
            if (Enterprise.Controls.Globals.DataSessions.SessionLocal != null)
                session = Enterprise.Controls.Globals.DataSessions.SessionLocal;
            _MemberLookUp = Enterprise.Types.Generated.XPO.Coop.Member.GetMemberLookupByBranchId(DefaultBranch.BranchId, session: session);

        }

        private static XPDataView _MemberLookUp;
        public static XPDataView MemberLookUp
        {
            get
            {
                if (_MemberLookUp != null)
                {
                    if (_MemberLookUp.Count == 0)
                        _MemberLookUp = Enterprise.Types.Generated.XPO.Coop.Member.GetMemberLookupByBranchId(DefaultBranch.BranchId);
                }
                else
                {
                    _MemberLookUp = Enterprise.Types.Generated.XPO.Coop.Member.GetMemberLookupByBranchId(DefaultBranch.BranchId);
                }
                return _MemberLookUp;
            }
            set
            {
                _MemberLookUp = value;
            }
        }

        private static XPCollection<MeasurementUnit> _UoMs;
        public static XPCollection<MeasurementUnit> UnitofMeasures
        {
            get
            {
                return _UoMs;
            }
            set
            {
                _UoMs = new XPCollection<MeasurementUnit>();
            }
        }
        public static XPDataView ProviderLookUpRefresh(string providerClass = "GS")
        {
            Session session = null;
            if (Enterprise.Controls.Globals.DataSessions.SessionLocal != null)
                session = Enterprise.Controls.Globals.DataSessions.SessionLocal;
            _ProviderLookUp = Provider.GetProviderLookupByBranchIdAndProviderClass(DefaultBranch.BranchId, providerClass, session: session);
            // _ProviderLookUp = Provider.GetProviderLookupByBranchIdAndProviderClass(DefaultBranch.BranchId, ProviderClass);
            return _ProviderLookUp;
        }

        private static XPDataView _PersonnelLookUp;
        public static XPDataView PersonnelLookUp
        {
            get
            {
                if (_PersonnelLookUp == null)
                    _PersonnelLookUp = Personnel.GetPersonnelLookUpByCompanyId(DefaultCompany.CompanyId, Globals.DefaultBranch.BranchId, Globals.LoggedPersonnel);
                return _PersonnelLookUp;
            }
            set
            {
                _PersonnelLookUp = value;
            }
        }
        public static void PersonnelLookUpRefresh()
        {
            _PersonnelLookUp = Personnel.GetPersonnelLookUpByCompanyId(DefaultCompany.CompanyId, Globals.DefaultBranch.BranchId, Globals.LoggedPersonnel);
        }

        private static XPDataView _ProvinceLookUp;
        public static XPDataView ProvinceLookUp
        {
            get
            {
                if (_ProvinceLookUp == null)
                    _ProvinceLookUp = Province.GetProvincesLookUp();
                else
                    if (_ProvinceLookUp.Count == 0)
                    _ProvinceLookUp = Province.GetProvincesLookUp();

                return _ProvinceLookUp;
            }
            set
            {
                _ProvinceLookUp = value;
            }
        }

        private static XPDataView _BranchLookUp;
        public static XPDataView BranchLookUp
        {
            get
            {
                if (_BranchLookUp == null)
                    _BranchLookUp = Branch.GetLookUpOfficeBranches();
                else
                    if (_BranchLookUp.Count == 0)
                    _BranchLookUp = Branch.GetLookUpOfficeBranches();

                return _BranchLookUp;
            }
            set
            {
                _BranchLookUp = value;
            }
        }

        public static void SubsidiaryAccountLookUpRefresh()
        {
            Session session = null;
            if (Enterprise.Controls.Globals.DataSessions.SessionLocal != null)
                session = Enterprise.Controls.Globals.DataSessions.SessionLocal;
            _SubsidiaryLookUp = new InheritedControls.xpDataViewSubsidiary();
            // _SubsidiaryLookUp.LoadProperties();
            // _SubsidiaryLookUp.LoadData();
        }
        private static Enterprise.Controls.InheritedControls.xpDataViewSubsidiary _SubsidiaryLookUp;
        public static Enterprise.Controls.InheritedControls.xpDataViewSubsidiary SubsidiaryLookUp
        {
            get
            {
                if (_SubsidiaryLookUp == null)
                {
                    _SubsidiaryLookUp = new InheritedControls.xpDataViewSubsidiary();
                    _SubsidiaryLookUp.LoadData();
                }
                else
                    if (_SubsidiaryLookUp.Count == 0)
                    _SubsidiaryLookUp.LoadData();

                return _SubsidiaryLookUp;
            }
            set
            {
                _SubsidiaryLookUp = value;
            }
        }

        private static XPDataView _ChartOfAccountLookUp;
        public static XPDataView ChartOfAccountLookUp
        {
            get
            {
                if (_ChartOfAccountLookUp == null)
                    _ChartOfAccountLookUp = ChartOfAccount.GetChartOfAccountLookup();
                else
                    if (_ChartOfAccountLookUp.Count == 0)
                    _ChartOfAccountLookUp = ChartOfAccount.GetChartOfAccountLookup();

                return _ChartOfAccountLookUp;
            }
            set
            {
                _ChartOfAccountLookUp = value;
            }
        }

        public static void ChartOfAccountLookUpRefresh()
        {
            Session session = null;
            if (Enterprise.Controls.Globals.DataSessions.SessionLocal != null)
                session = Enterprise.Controls.Globals.DataSessions.SessionLocal;

            _ChartOfAccountLookUp = ChartOfAccount.GetChartOfAccountLookup(session: session);

        }

        private static XPDataView _BankCodeLookUp;
        public static XPDataView BankCodeLookUp
        {
            get
            {
                if (_BankCodeLookUp == null)
                    _BankCodeLookUp = BankCodes.GetBankCodeLookup();
                else
                    if (_BankCodeLookUp.Count == 0)
                    _BankCodeLookUp = BankCodes.GetBankCodeLookup();

                return _BankCodeLookUp;
            }
            set
            {
                _BankCodeLookUp = value;
            }
        }

        public static void BankCodeLookUpRefresh()
        {
            Session session = null;
            if (Enterprise.Controls.Globals.DataSessions.SessionLocal != null)
                session = Enterprise.Controls.Globals.DataSessions.SessionLocal;
            else
                session = new Session();

            _BankCodeLookUp = BankCodes.GetBankCodeLookup(session: session);
        }



        #endregion "Lookup Tables"


        #region "User Permissions"

        public static bool GrantAuthority(Personnel askingPersonnel, string action, out Personnel grantingPersonnel)
        {
            bool isAllowed = false;

            Enterprise.Controls.Dialogs.xdlgOverRide dlg = new Controls.Dialogs.xdlgOverRide();
            dlg.Remarks = action;
            dlg.askingPersonnel = Enterprise.Controls.Globals.LoggedPersonnel;
            //  dlg.AssignUsername(dlg.Personnel.Username);
            //  dlg.AssignPassword(dlg.Personnel.Password);
            dlg.ChangeLoginCaption("Authorize");
            dlg.ChangeUsernameCaption("Granting Authority Username");
            dlg.ChangeCaption("Grant Access for Protected Operation to " + dlg.askingPersonnel.FullNameWithMiddleInitial());
            //  dlg.UsernameFlagReadOnly(false)
            dlg.ShowDialog();
            if (dlg.DialogResult == DialogResult.OK)
                isAllowed = true;
            grantingPersonnel = dlg.Personnel;
            return isAllowed;
        }
        public static Enterprise.Types.GeneratedTypes.XPO.UserPermission UserPermission
        {
            get;

            set;
        }

        public static bool CanApproveCR()
        {
            bool retVal = false;
            if (Enterprise.Controls.Globals.LoggedPersonnel.PersonnelType == 'M' || Enterprise.Controls.Globals.UserPermission.CanApproveCR || Enterprise.Controls.Globals.LoggedPersonnel.AccessRoleId.Contains(Convert.ToInt32(Enterprise.Controls.AccessRole.Cashier).ToString()))
                retVal = true;
            return retVal;
        }

        public static bool CanApproveCV()
        {
            bool retVal = false;
            if (Enterprise.Controls.Globals.LoggedPersonnel.PersonnelType == 'M' || Enterprise.Controls.Globals.UserPermission.CanApproveCV)
                retVal = true;
            return retVal;
        }
        public static bool CanEnterCR()
        {
            bool retVal = false;
            if (Enterprise.Controls.Globals.LoggedPersonnel.PersonnelType == 'M' || Enterprise.Controls.Globals.UserPermission.CanEnterCR)
                retVal = true;
            return retVal;
        }

        public static bool CanEnterCustomer()
        {
            bool retVal = false;
            if (Enterprise.Controls.Globals.LoggedPersonnel.PersonnelType == 'M' || Enterprise.Controls.Globals.UserPermission.CanEnterCustomer)
                retVal = true;
            return retVal;
        }

        public static bool CanEnterCT()
        {
            bool retVal = false;
            if (Enterprise.Controls.Globals.LoggedPersonnel.PersonnelType == 'M' || Enterprise.Controls.Globals.UserPermission.CanEnterCT)
                retVal = true;
            return retVal;
        }

        public static bool CanEnterJV()
        {
            bool retVal = false;
            if (Enterprise.Controls.Globals.LoggedPersonnel.PersonnelType == 'M' || Enterprise.Controls.Globals.UserPermission.CanEnterJV)
                retVal = true;
            return retVal;
        }

        public static bool CanEnterRR()
        {
            bool retVal = false;
            if (Enterprise.Controls.Globals.LoggedPersonnel.PersonnelType == 'M' || Enterprise.Controls.Globals.UserPermission.CanEnterRR)
                retVal = true;
            return retVal;
        }

        public static bool CanEnterPRet()
        {
            bool retVal = false;
            if (Enterprise.Controls.Globals.LoggedPersonnel.PersonnelType == 'M' || Enterprise.Controls.Globals.UserPermission.CanEnterPRet)
                retVal = true;
            return retVal;
        }
        public static bool CanEnterPO()
        {
            bool retVal = false;
            if (Enterprise.Controls.Globals.LoggedPersonnel.PersonnelType == 'M' || Enterprise.Controls.Globals.UserPermission.CanEnterPO)
                retVal = true;
            return retVal;
        }

        public static bool CanEnterPQ()
        {
            bool retVal = false;
            if (Enterprise.Controls.Globals.LoggedPersonnel.PersonnelType == 'M' || Enterprise.Controls.Globals.UserPermission.CanEnterPQ)
                retVal = true;
            return retVal;
        }

        public static bool CanEnterPR()
        {
            bool retVal = false;
            if (Enterprise.Controls.Globals.LoggedPersonnel.PersonnelType == 'M' || Enterprise.Controls.Globals.UserPermission.CanEnterPR)
                retVal = true;
            return retVal;
        }
        public static bool CanEnterCV()
        {
            bool retVal = false;
            if (Enterprise.Controls.Globals.LoggedPersonnel.PersonnelType == 'M' || Enterprise.Controls.Globals.UserPermission.CanEnterCV)
                retVal = true;
            return retVal;
        }

        public static bool CanGenerateSalesContract()
        {
            bool retVal = false;
            if (Enterprise.Controls.Globals.LoggedPersonnel.PersonnelType == 'M' || Enterprise.Controls.Globals.UserPermission.CanGenerateSalesContract)
                retVal = true;
            return retVal;
        }
        public static bool CanGenerateReservationContract()
        {
            bool retVal = false;
            if (Enterprise.Controls.Globals.LoggedPersonnel.PersonnelType == 'M' || Enterprise.Controls.Globals.UserPermission.CanGenerateReservationContract)
                retVal = true;
            return retVal;
        }
        public static bool CanGenerateInfoSheet()
        {
            bool retVal = false;
            if (Enterprise.Controls.Globals.LoggedPersonnel.PersonnelType == 'M' || Enterprise.Controls.Globals.UserPermission.CanEnterInfoSheet)
                retVal = true;
            return retVal;
        }

        #endregion "User Permissions"  


        #region "System"
        public static void LogError(Exception error, string userName = null, Session session = null)
        {
            if (session == null)
                session = new Session();

            //   Enterprise.Controls.Globals.DefaultDatabaseConnectionProvider.ExplicitBeginTransaction();
            //    Enterprise.Controls.Globals.ExplicitTransactionIsInProgress = true;
            try
            {

                Enterprise.Types.GeneratedTypes.XPO.ErrorInfo err = new Types.GeneratedTypes.XPO.ErrorInfo(session);
                err.ErrorMessage = error.Message;
                err.StackTrace = error.StackTrace;
                err.Source = error.Source;

                // Call the SetText method of the Clipboard class to copy the text
                Clipboard.SetText(error.StackTrace);

                if (userName == null)
                {
                    if (Enterprise.Controls.Globals.LoggedPersonnel != null)
                        err.UserName = Enterprise.Controls.Globals.LoggedPersonnel.Username;
                    else
                        err.UserName = "NoName";
                }
                else
                    err.UserName = userName;
                err.DateTimeStamp = DateTime.Now;
                err.Save();
                err.Reload();
                err = null;

                string user = "no Name";

                if (Globals.LoggedPersonnel != null)
                    user = Globals.LoggedPersonnel.Username;

                if (IsEmailError)
                {
                    NetUtils.SendMail(inboxEmail: "edmcread@programmer.net",
                    inboxPassword: "CyberGene123##", receiverEmail: "edmcread@hotmail.com",
                    subject: $"Program Error, Catched by: {user}", bodyText: "Error Message: " + error.Message + ", \n Stack Trace:" + error.StackTrace);
                }
                //, attachment: MailAttachment, carbonCopy: textEditCarbonCopy.EditValue);
                // Enterprise.Controls.Globals.DefaultDatabaseConnectionProvider.ExplicitCommitTransaction();
                //  Enterprise.Controls.Globals.ExplicitTransactionIsInProgress = false;

            }
            catch (Exception err2)
            {
                //  Enterprise.Controls.Globals.DefaultDatabaseConnectionProvider.ExplicitRollbackTransaction();
                //  Enterprise.Controls.Globals.ExplicitTransactionIsInProgress = false;
                Enterprise.Controls.Globals.LogError(err2);

                MessageBox.Show("TRANSACTION ABORTED: " + err2.Message);
            }


        }


        public static bool IsInDesignMode(this DevExpress.XtraEditors.XtraUserControl control)
        {
            return IsInDesignMode();
        }
        public static bool IsInDesignMode(this DevExpress.Xpo.XPDataView control)
        {
            return IsInDesignMode();

        }
        public static bool IsInDesignMode()
        {
            bool isInDesignMode = System.ComponentModel.LicenseManager.UsageMode == System.ComponentModel.LicenseUsageMode.Designtime && System.Diagnostics.Debugger.IsAttached == false;

            if (!isInDesignMode)
            {
                using (var process = System.Diagnostics.Process.GetCurrentProcess())
                {
                    return process.ProcessName.ToLowerInvariant().Contains("devenv");
                }
            }

            return isInDesignMode;

        }



        public static Enterprise.Controls.DataSources DataSessions
        {
            get;

            set;
        }

        public static void RecordLogin(Personnel pers)
        {
            Enterprise.Controls.Globals.SecurityLog = new SecurityLog();
            Enterprise.Controls.Globals.SecurityLog.LoginId = pers.Username;
            Enterprise.Controls.Globals.SecurityLog.Login = DateTime.Now;
            Enterprise.Controls.Globals.SecurityLog.Save();
            Enterprise.Controls.Globals.SecurityLog.Reload();
        }

        public static void DoLogOff()
        {
            if (SecurityLog != null)
            {
                SecurityLog.Logout = DateTime.Now;
                SecurityLog.Save();
            }
        }


        /*
        public static void InitAppSettings()
        {
            Config = ConfigurationManager.OpenExeConfiguration(Application.ExecutablePath);


            #region "AppSettings"
            //  McREAD.Utilities.CFunctions.LocalProfileFolder = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData);
            //  McREAD.Utilities.CFunctions.CommonProfileFolder = Environment.GetFolderPath(Environment.SpecialFolder.CommonDocuments);

            if (ConfigurationManager.AppSettings["GlobalAppSettingsNetworkFolder"] != null)
            {
                NetworkFolder= Convert.ToString(ConfigurationManager.AppSettings["GlobalAppSettingsNetworkFolder"]);
            }

            if (ConfigurationManager.AppSettings["SettingsFolder"] != null)
            {
                string settingsFolder = Convert.ToString(ConfigurationManager.AppSettings["SettingsFolder"]);

                Enterprise.Controls.Globals.SettingsFolder = settingsFolder;
            }

            if (ConfigurationManager.AppSettings["ServerName"] != null)
            {
                ServerName = Convert.ToString(ConfigurationManager.AppSettings["ServerName"]);
            }

            if (ConfigurationManager.AppSettings["DatabaseName"] != null)
            {
                DatabaseName = Convert.ToString(ConfigurationManager.AppSettings["DatabaseName"]);
                Enterprise.Controls.Globals.LocalDatabaseName = DatabaseName;
            }

            if (ConfigurationManager.AppSettings["DBUserName"] != null)
            {
                DBUserName = Convert.ToString(ConfigurationManager.AppSettings["DBUserName"]);
            }


            if (ConfigurationManager.AppSettings["DBPassword"] != null)
            {
                DBPassword = Convert.ToString(ConfigurationManager.AppSettings["DBPassword"]);
            }
            if (ConfigurationManager.AppSettings["DatabaseConnectionTimeout"] != null)
            {
                DatabaseConnectionTimeout = Convert.ToInt32(ConfigurationManager.AppSettings["DatabaseConnectionTimeout"]);
            }
            if (ConfigurationManager.AppSettings["PersonnelPhotoURL"] != null)
            {
                PersonnelPhotoURL = Convert.ToString(ConfigurationManager.AppSettings["PersonnelPhotoURL"]);
                if (System.IO.Directory.Exists(PersonnelPhotoURL))
                    Enterprise.Controls.Globals.PersonnelPhotoURL = PersonnelPhotoURL;
            }

            if (ConfigurationManager.AppSettings["ReportOutputFolder"] != null)
            {
                ReportOutputFolder = Convert.ToString(ConfigurationManager.AppSettings["ReportOutputFolder"]);
            }
            if (ConfigurationManager.AppSettings["ReportSourceFolder"] != null)
            {
                ReportSourceFolder = Convert.ToString(ConfigurationManager.AppSettings["ReportSourceFolder"]);
            }
            if (ConfigurationManager.AppSettings["BackgroundImagePath"] != null)
            {
                BackgroundImagePath = Convert.ToString(ConfigurationManager.AppSettings["BackgroundImagePath"]);
            }

            if (ConfigurationManager.AppSettings["DefaultSkinName"] != null)
            {
                DefaultSkinName = Convert.ToString(ConfigurationManager.AppSettings["DefaultSkinName"]);
            }

            if (ConfigurationManager.AppSettings["IsDoNotChangeTransactionDateWhenApprovingVouchers"] != null)
            {
                Enterprise.Controls.Globals.IsDoNotChangeTransactionDate = Convert.ToBoolean(ConfigurationManager.AppSettings["IsDoNotChangeTransactionDateWhenApprovingVouchers"]);
            }
            else
                Enterprise.Controls.Globals.IsDoNotChangeTransactionDate = true;

            if (ConfigurationManager.AppSettings["IsSuppressShowingOfVoucherSignature"] != null)
            {
                Enterprise.Controls.Globals.IsSuppressShowingOfVoucherSignature = Convert.ToBoolean(ConfigurationManager.AppSettings["IsSuppressShowingOfVoucherSignature"]);
            }
            if (ConfigurationManager.AppSettings["IsDoNotUpdateSubsidiaryLedgers"] != null)
            {
                Enterprise.Controls.Globals.IsDoNotUpdateSubsidiaryLedgers = Convert.ToBoolean(ConfigurationManager.AppSettings["IsDoNotUpdateSubsidiaryLedgers"]);
            }
            if (ConfigurationManager.AppSettings["DefaultStockIssuanceTypeId"] != null)
            {
                DefaultStockIssuanceTypeId = Convert.ToInt32(ConfigurationManager.AppSettings["DefaultStockIssuanceTypeId"]);
            }
            if (ConfigurationManager.AppSettings["DefaultDeliveryIssuanceTypeId"] != null)
            {
                DefaultDeliveryIssuanceTypeId = Convert.ToInt32(ConfigurationManager.AppSettings["DefaultDeliveryIssuanceTypeId"]);
            }
            if (ConfigurationManager.AppSettings["DefaultStockReceiptMode"] != null)
            {
                DefaultStockReceiptMode = Convert.ToString(ConfigurationManager.AppSettings["DefaultStockReceiptMode"]);
            }
            if (ConfigurationManager.AppSettings["StockNamingConventionPrefix"] != null)
            {
                StockNamingConventionPrefix = Convert.ToString(ConfigurationManager.AppSettings["StockNamingConventionPrefix"]);
            }

            if (ConfigurationManager.AppSettings["CV_Filename"] != null)
            {
                string CV_Filename = Convert.ToString(ConfigurationManager.AppSettings["CV_Filename"]);
                Enterprise.Controls.Globals.CV_Filename = CV_Filename;
            }

            if (ConfigurationManager.AppSettings["PO_Filename"] != null)
            {
                string PO_Filename = Convert.ToString(ConfigurationManager.AppSettings["PO_Filename"]);
                Enterprise.Controls.Globals.PO_Filename = PO_Filename;
            }


            if (ConfigurationManager.AppSettings["IsUseMember"] != null)
            {
                Enterprise.Controls.Globals.IsUseMember = Convert.ToBoolean(ConfigurationManager.AppSettings["IsUseMember"]);
            }
            if (ConfigurationManager.AppSettings["IsUseClient"] != null)
            {
                Enterprise.Controls.Globals.IsUseClient = Convert.ToBoolean(ConfigurationManager.AppSettings["IsUseClient"]);
            }
            if (ConfigurationManager.AppSettings["IsUseProvider"] != null)
            {
                Enterprise.Controls.Globals.IsUseProvider = Convert.ToBoolean(ConfigurationManager.AppSettings["IsUseProvider"]);
            }
            if (ConfigurationManager.AppSettings["IsUseContact"] != null)
            {
                Enterprise.Controls.Globals.IsUseContact = Convert.ToBoolean(ConfigurationManager.AppSettings["IsUseContact"]);
            }

            if (ConfigurationManager.AppSettings["IsUsePersonnel"] != null)
            {
                Enterprise.Controls.Globals.IsUsePersonnel = Convert.ToBoolean(ConfigurationManager.AppSettings["IsUsePersonnel"]);
            }
            if (ConfigurationManager.AppSettings["IsUseCustomer"] != null)
            {
                Enterprise.Controls.Globals.IsUseCustomer = Convert.ToBoolean(ConfigurationManager.AppSettings["IsUseCustomer"]);
            }

            if (ConfigurationManager.AppSettings["IsUseBranch"] != null)
            {
                Enterprise.Controls.Globals.IsUseBranch = Convert.ToBoolean(ConfigurationManager.AppSettings["IsUseBranch"]);
            }
            if (ConfigurationManager.AppSettings["IsUseSubsidiary"] != null)
            {
                Enterprise.Controls.Globals.IsUseSubsidiary = Convert.ToBoolean(ConfigurationManager.AppSettings["IsUseSubsidiary"]);
            }

            if (ConfigurationManager.AppSettings["IsUseVAT"] != null)
            {
                Enterprise.Controls.Globals.IsUseVAT = Convert.ToBoolean(ConfigurationManager.AppSettings["IsUseVAT"]);
            }

            if (ConfigurationManager.AppSettings["IsDoNotHideNotAllowedItemsT"] != null)
            {
                Enterprise.Controls.Globals.IsDoNotHideNotAllowedItems = Convert.ToBoolean(ConfigurationManager.AppSettings["IsDoNotHideNotAllowedItems"]);
            }
            if (ConfigurationManager.AppSettings["IsAllowNegativeInventory"] != null)
            {
                Enterprise.Controls.Globals.IsAllowNegativeInventory = Convert.ToBoolean(ConfigurationManager.AppSettings["IsAllowNegativeInventory"]);
            }

            if (ConfigurationManager.AppSettings["VAT_InputRate"] != null)
            {
                Enterprise.Controls.Globals.VAT_InputRate = Convert.ToDecimal(ConfigurationManager.AppSettings["VAT_InputRate"]) / 100;
            }
            if (ConfigurationManager.AppSettings["VAT_OutputRate"] != null)
            {
                Enterprise.Controls.Globals.VAT_OutputRate = Convert.ToDecimal(ConfigurationManager.AppSettings["VAT_OutputRate"]) / 100;
            }

            if (ConfigurationManager.AppSettings["SeniorCitizenDiscount"] != null)
            {
                Enterprise.Controls.Globals.IsGiveSeniorCitizenPWDDiscount = Convert.ToBoolean(ConfigurationManager.AppSettings["SeniorCitizenDiscount"]);
            }

            if (ConfigurationManager.AppSettings["DiscountRate"] != null)
            {
                Enterprise.Controls.Globals.DiscountRate = Convert.ToDecimal(ConfigurationManager.AppSettings["DiscountRate"]) / 100;
            }

            if (ConfigurationManager.AppSettings["IsMenuFood"] != null)
            {
                Enterprise.Controls.Globals.IsFrontEndForFood = Convert.ToBoolean(ConfigurationManager.AppSettings["IsMenuFood"]);
            }

            if (ConfigurationManager.AppSettings["IsUpdateInventoryOnSales"] != null)
            {
                Enterprise.Controls.Globals.IsUpdateInventoryOnSales = Convert.ToBoolean(ConfigurationManager.AppSettings["IsUpdateInventoryOnSales"]);
            }


            if (ConfigurationManager.AppSettings["IsEnableAccounting"] != null)
            {
                Enterprise.Controls.Globals.IsEnableAccounting = Convert.ToBoolean(ConfigurationManager.AppSettings["IsEnableAccounting"]);
            }

            if (ConfigurationManager.AppSettings["IsAutoUpdateBiometricUserUponTimeDataDownload"] != null)
            {
                Enterprise.Controls.Globals.IsAutoUpdateBiometricUserUponTimeDataDownload = Convert.ToBoolean(ConfigurationManager.AppSettings["IsAutoUpdateBiometricUserUponTimeDataDownload"]);
            }
            if (ConfigurationManager.AppSettings["ChargeSalesInvoiceDocumentCode"] != null)
            {
                string ChargeSalesInvoiceDocumentCode = Convert.ToString(ConfigurationManager.AppSettings["ChargeSalesInvoiceDocumentCode"]);
                Enterprise.Controls.DocumentTypeCodes.ChargeSalesInvoiceDocumentCode = ChargeSalesInvoiceDocumentCode;
            }
            else
                Enterprise.Controls.DocumentTypeCodes.ChargeSalesInvoiceDocumentCode = "ChI";

            if (ConfigurationManager.AppSettings["AcknowledgementReceiptDocumentCode"] != null)
            {
                string AcknowledgementReceiptDocumentCode = Convert.ToString(ConfigurationManager.AppSettings["AcknowledgementReceiptDocumentCode"]);
                Enterprise.Controls.DocumentTypeCodes.AcknowledgementReceiptDocumentCode = AcknowledgementReceiptDocumentCode;
            }
            else
                Enterprise.Controls.DocumentTypeCodes.AcknowledgementReceiptDocumentCode = "CR";

            if (ConfigurationManager.AppSettings["CashSalesInvoiceDocumentCode"] != null)
            {
                string CashSalesInvoiceDocumentCode = Convert.ToString(ConfigurationManager.AppSettings["CashSalesInvoiceDocumentCode"]);
                Enterprise.Controls.DocumentTypeCodes.CashSalesInvoiceDocumentCode = CashSalesInvoiceDocumentCode;
            }
            else
                Enterprise.Controls.DocumentTypeCodes.CashSalesInvoiceDocumentCode = "CI";

            if (ConfigurationManager.AppSettings["DeliveryReceiptDocumentCode"] != null)
            {
                string DeliveryReceiptDocumentCode = Convert.ToString(ConfigurationManager.AppSettings["DeliveryReceiptDocumentCode"]);
                Enterprise.Controls.DocumentTypeCodes.DeliveryReceiptDocumentCode = DeliveryReceiptDocumentCode;
            }
            else
                Enterprise.Controls.DocumentTypeCodes.DeliveryReceiptDocumentCode = "DR";


            if (ConfigurationManager.AppSettings["SalesOrderDocumentCode"] != null)
            {
                string SalesOrderDocumentCode = Convert.ToString(ConfigurationManager.AppSettings["SalesOrderDocumentCode"]);
                Enterprise.Controls.DocumentTypeCodes.SalesOrderDocumentCode = SalesOrderDocumentCode;
            }
            else
                Enterprise.Controls.DocumentTypeCodes.SalesOrderDocumentCode = "SO";


            if (ConfigurationManager.AppSettings["CheckVoucherDocumentCode"] != null)
            {
                string CheckVoucherDocumentCode = Convert.ToString(ConfigurationManager.AppSettings["CheckVoucherDocumentCode"]);
                Enterprise.Controls.DocumentTypeCodes.CheckVoucherDocumentCode = CheckVoucherDocumentCode;
            }
            else
                Enterprise.Controls.DocumentTypeCodes.CheckVoucherDocumentCode = "CV";

            if (ConfigurationManager.AppSettings["DailyCashPositionDocumentCode"] != null)
            {
                string DailyCashPositionDocumentCode = Convert.ToString(ConfigurationManager.AppSettings["DailyCashPositionDocumentCode"]);
                Enterprise.Controls.DocumentTypeCodes.DailyCashPositionDocumentCode = DailyCashPositionDocumentCode;
            }
            else
                Enterprise.Controls.DocumentTypeCodes.DailyCashPositionDocumentCode = "DCPR";


            if (ConfigurationManager.AppSettings["PettyCashVoucherDocumentCode"] != null)
            {
                string PettyCashVoucherDocumentCode = Convert.ToString(ConfigurationManager.AppSettings["PettyCashVoucherDocumentCode"]);
                Enterprise.Controls.DocumentTypeCodes.PettyCashVoucherDocumentCode = PettyCashVoucherDocumentCode;
            }
            else
                Enterprise.Controls.DocumentTypeCodes.PettyCashVoucherDocumentCode = "PCV";
            if (ConfigurationManager.AppSettings["CashVoucherDocumentCode"] != null)
            {
                string CashVoucherDocumentCode = Convert.ToString(ConfigurationManager.AppSettings["CashVoucherDocumentCode"]);
                Enterprise.Controls.DocumentTypeCodes.CashVoucherDocumentCode = CashVoucherDocumentCode;
            }
            else
                Enterprise.Controls.DocumentTypeCodes.CashVoucherDocumentCode = "CAV";

            if (ConfigurationManager.AppSettings["WithdrawalSlipDocumentCode"] != null)
            {
                string WithdrawalSlipDocumentCode = Convert.ToString(ConfigurationManager.AppSettings["WithdrawalSlipDocumentCode"]);
                Enterprise.Controls.DocumentTypeCodes.WithdrawalSlipDocumentCode = WithdrawalSlipDocumentCode;
            }
            else
                Enterprise.Controls.DocumentTypeCodes.WithdrawalSlipDocumentCode = "WS";

            if (ConfigurationManager.AppSettings["FundTransferDocumentCode"] != null)
            {
                string FundTransferDocumentCode = Convert.ToString(ConfigurationManager.AppSettings["FundTransferDocumentCode"]);
                Enterprise.Controls.DocumentTypeCodes.FundTransferDocumentCode = FundTransferDocumentCode;
            }
            else
                Enterprise.Controls.DocumentTypeCodes.FundTransferDocumentCode = "FT";

            if (ConfigurationManager.AppSettings["AccountsPayableDocumentCode"] != null)
            {
                string AccountsPayableDocumentCode = Convert.ToString(ConfigurationManager.AppSettings["AccountsPayableDocumentCode"]);
                Enterprise.Controls.DocumentTypeCodes.AccountsPayableDocumentCode = AccountsPayableDocumentCode;
            }
            else
                Enterprise.Controls.DocumentTypeCodes.AccountsPayableDocumentCode = "APV";

            if (ConfigurationManager.AppSettings["AccountsReceivableDocumentCode"] != null)
            {
                string AccountsReceivableDocumentCode = Convert.ToString(ConfigurationManager.AppSettings["AccountsReceivableDocumentCode"]);
                Enterprise.Controls.DocumentTypeCodes.AccountsReceivableDocumentCode = AccountsReceivableDocumentCode;
            }
            else
                Enterprise.Controls.DocumentTypeCodes.AccountsReceivableDocumentCode = "ARV";

            if (ConfigurationManager.AppSettings["DebitMemoDocumentCode"] != null)
            {
                string DebitMemoDocumentCode = Convert.ToString(ConfigurationManager.AppSettings["DebitMemoDocumentCode"]);
                Enterprise.Controls.DocumentTypeCodes.DebitMemoDocumentCode = DebitMemoDocumentCode;
            }
            else
                Enterprise.Controls.DocumentTypeCodes.DebitMemoDocumentCode = "DM";

            if (ConfigurationManager.AppSettings["CreditMemoDocumentCode"] != null)
            {
                string CreditMemoDocumentCode = Convert.ToString(ConfigurationManager.AppSettings["CreditMemoDocumentCode"]);
                Enterprise.Controls.DocumentTypeCodes.CreditMemoDocumentCode = CreditMemoDocumentCode;
            }
            else
                Enterprise.Controls.DocumentTypeCodes.CreditMemoDocumentCode = "CM";

            if (ConfigurationManager.AppSettings["CommercialDeliveryReceiptDocumentCode"] != null)
            {
                string CommercialDeliveryReceiptDocumentCode = Convert.ToString(ConfigurationManager.AppSettings["CommercialDeliveryReceiptDocumentCode"]);
                Enterprise.Controls.DocumentTypeCodes.CommercialDeliveryReceiptDocumentCode = CommercialDeliveryReceiptDocumentCode;
            }
            else
                Enterprise.Controls.DocumentTypeCodes.CommercialDeliveryReceiptDocumentCode = "CDR";

            if (ConfigurationManager.AppSettings["OfficialReceiptDocumentCode"] != null)
            {
                string OfficialReceiptDocumentCode = Convert.ToString(ConfigurationManager.AppSettings["OfficialReceiptDocumentCode"]);
                Enterprise.Controls.DocumentTypeCodes.OfficialReceiptDocumentCode = OfficialReceiptDocumentCode;
            }
            else
                Enterprise.Controls.DocumentTypeCodes.OfficialReceiptDocumentCode = "OR";


            if (ConfigurationManager.AppSettings["CollectionReceiptDocumentCode"] != null)
            {
                string CollectionReceiptDocumentCode = Convert.ToString(ConfigurationManager.AppSettings["CollectionReceiptDocumentCode"]);
                Enterprise.Controls.DocumentTypeCodes.CollectionReceiptDocumentCode = CollectionReceiptDocumentCode;
            }
            else
                Enterprise.Controls.DocumentTypeCodes.CollectionReceiptDocumentCode = "CR";

            if (ConfigurationManager.AppSettings["BackTrackDaysAllowedForNonRecordedSerializedItemWithdrawal"] != null)
            {
                Enterprise.Controls.Globals.BackTrackDaysAllowedForNonRecordedSerializedItemWithdrawal = Convert.ToInt32(ConfigurationManager.AppSettings["BackTrackDaysAllowedForNonRecordedSerializedItemWithdrawal"]);
            }
            else
                Enterprise.Controls.Globals.BackTrackDaysAllowedForNonRecordedSerializedItemWithdrawal = 30;



            if (ConfigurationManager.AppSettings["DefaultLayoutConfigFolder"] != null)
            {
                //DefaultLayoutConfigFolder = Convert.ToString(ConfigurationManager.AppSettings["DefaultLayoutConfigFolder"]);
            }

            if (ConfigurationManager.AppSettings["PMSUpdatesFolder"] != null)
            {
                PMSUpdatesFolder = Convert.ToString(ConfigurationManager.AppSettings["PMSUpdatesFolder"]);
            }
            if (ConfigurationManager.AppSettings["EmailSaveFolder"] != null)
            {
                EmailSaveFolder = Convert.ToString(ConfigurationManager.AppSettings["EmailSaveFolder"]);
            }
            if (ConfigurationManager.AppSettings["PMSInboxEmailAddress"] != null)
            {
                PMSInboxEmailAddress = Convert.ToString(ConfigurationManager.AppSettings["PMSInboxEmailAddress"]);
            }

            #endregion "appSettings"

            #region "Payroll Settings

            if (ConfigurationManager.AppSettings["PayslipDoubleWidth"] != null)
            {
                PayslipDoubleWidth = Convert.ToInt32(ConfigurationManager.AppSettings["PayslipDoubleWidth"]);
            }
            else
                PayslipDoubleWidth = 850;



            if (ConfigurationManager.AppSettings["PayslipDoubleHeight"] != null)
            {
                PayslipDoubleHeight = Convert.ToInt32(ConfigurationManager.AppSettings["PayslipDoubleHeight"]);
            }
            else
                PayslipDoubleHeight = 1100;


            if (ConfigurationManager.AppSettings["PayslipDoubleLeftMargin"] != null)
            {
                PayslipDoubleLeftMargin = Convert.ToInt32(ConfigurationManager.AppSettings["PayslipDoubleLeftMargin"]);
            }
            else
                PayslipDoubleLeftMargin = 50;

            if (ConfigurationManager.AppSettings["PayslipDoubleRightMargin"] != null)
            {
                PayslipDoubleRightMargin = Convert.ToInt32(ConfigurationManager.AppSettings["PayslipDoubleRightMargin"]);
            }
            else
                PayslipDoubleRightMargin = 25;

            if (ConfigurationManager.AppSettings["PayslipDoubleTopMargin"] != null)
            {
                PayslipDoubleTopMargin = Convert.ToInt32(ConfigurationManager.AppSettings["PayslipDoubleTopMargin"]);
            }
            else
                PayslipDoubleTopMargin = 50;

            if (ConfigurationManager.AppSettings["PayslipDoubleBottomMargin"] != null)
            {
                PayslipDoubleBottomMargin = Convert.ToInt32(ConfigurationManager.AppSettings["PayslipDoubleBottomMargin"]);
            }
            else
                PayslipDoubleBottomMargin = 50;

            if (ConfigurationManager.AppSettings["PayslipSingleWidth"] != null)
            {
                PayslipSingleWidth = Convert.ToInt32(ConfigurationManager.AppSettings["PayslipSingleWidth"]);
            }
            else
                PayslipSingleWidth = 425;



            if (ConfigurationManager.AppSettings["PayslipSingleHeight"] != null)
            {
                PayslipSingleHeight = Convert.ToInt32(ConfigurationManager.AppSettings["PayslipSingleHeight"]);
            }
            else
                PayslipSingleHeight = 1100;


            if (ConfigurationManager.AppSettings["PayslipSingleLeftMargin"] != null)
            {
                PayslipSingleLeftMargin = Convert.ToInt32(ConfigurationManager.AppSettings["PayslipSingleLeftMargin"]);
            }
            else
                PayslipSingleLeftMargin = 37;

            if (ConfigurationManager.AppSettings["PayslipSingleRightMargin"] != null)
            {
                PayslipSingleRightMargin = Convert.ToInt32(ConfigurationManager.AppSettings["PayslipSingleRightMargin"]);
            }
            else
                PayslipSingleRightMargin = 25;

            if (ConfigurationManager.AppSettings["PayslipSingleTopMargin"] != null)
            {
                PayslipSingleTopMargin = Convert.ToInt32(ConfigurationManager.AppSettings["PayslipSingleTopMargin"]);
            }
            else
                PayslipSingleTopMargin = 50;

            if (ConfigurationManager.AppSettings["PayslipSingleBottomMargin"] != null)
            {
                PayslipSingleBottomMargin = Convert.ToInt32(ConfigurationManager.AppSettings["PayslipSingleBottomMargin"]);
            }
            else
                PayslipSingleBottomMargin = 50;


            #endregion "Payroll Settings"
      
        }
        */


        public static void ReadConfiguration()
        {

            #region "Config Settings"

            Config = ConfigurationManager.OpenExeConfiguration(Application.ExecutablePath);

            //  McREAD.Utilities.CFunctions.LocalProfileFolder = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData);
            //  McREAD.Utilities.CFunctions.CommonProfileFolder = Environment.GetFolderPath(Environment.SpecialFolder.CommonDocuments);

            if (ConfigurationManager.AppSettings["GlobalAppSettingsNetworkFolder"] != null)
            {
                Enterprise.Controls.Globals.NetworkFolder = Convert.ToString(ConfigurationManager.AppSettings["GlobalAppSettingsNetworkFolder"]);
                McREAD.Utilities.CFunctions.ConnectToNetworkDrive(Enterprise.Controls.Globals.NetworkFolder);
            }

            if (ConfigurationManager.AppSettings["SettingsFolder"] != null)
            {
                string settingsFolder = Convert.ToString(ConfigurationManager.AppSettings["SettingsFolder"]);

                Enterprise.Controls.Globals.SettingsFolder = settingsFolder;
            }

            if (ConfigurationManager.AppSettings["HostBranchId"] != null)
            {
                Enterprise.Controls.Globals.HostBranchId = Convert.ToInt32(ConfigurationManager.AppSettings["HostBranchId"]);

                if (Enterprise.Controls.Globals.HostBranchId == 0)
                    Enterprise.Controls.Globals.HostBranchId = Enterprise.Controls.Globals.DefaultBranch.BranchId;
            }


            if (ConfigurationManager.AppSettings["ServerName"] != null)
            {
                ServerName = Convert.ToString(ConfigurationManager.AppSettings["ServerName"]);
            }

            if (ConfigurationManager.AppSettings["DatabaseName"] != null)
            {
                DatabaseName = Convert.ToString(ConfigurationManager.AppSettings["DatabaseName"]);
                Enterprise.Controls.Globals.LocalDatabaseName = DatabaseName;
            }

            if (ConfigurationManager.AppSettings["DBUserName"] != null)
            {
                DBUserName = Convert.ToString(ConfigurationManager.AppSettings["DBUserName"]);
            }


            if (ConfigurationManager.AppSettings["DBPassword"] != null)
            {
                DBPassword = Convert.ToString(ConfigurationManager.AppSettings["DBPassword"]);
            }
            if (ConfigurationManager.AppSettings["DatabaseConnectionTimeout"] != null)
            {
                DatabaseConnectionTimeout = Convert.ToInt32(ConfigurationManager.AppSettings["DatabaseConnectionTimeout"]);
            }

            if (ConfigurationManager.AppSettings["IsTrustServerCertificate"] != null)
            {
                IsTrustServerCertificate = Convert.ToBoolean(ConfigurationManager.AppSettings["IsTrustServerCertificate"]);
            }


            if (ConfigurationManager.AppSettings["IsEncryptConnection"] != null)
            {
                IsEncryptConnection = Convert.ToBoolean(ConfigurationManager.AppSettings["IsEncryptCoonection"]);
            }

            if (ConfigurationManager.AppSettings["IsEmailError"] != null)
            {
                IsEmailError = Convert.ToBoolean(ConfigurationManager.AppSettings["IsEmailError"]);
            }

            if (ConfigurationManager.AppSettings["PersonnelPhotoURL"] != null)
            {
                PersonnelPhotoURL = Convert.ToString(ConfigurationManager.AppSettings["PersonnelPhotoURL"]);
                if (System.IO.Directory.Exists(PersonnelPhotoURL))
                    Enterprise.Controls.Globals.PersonnelPhotoURL = PersonnelPhotoURL;
            }

            if (ConfigurationManager.AppSettings["ReportOutputFolder"] != null)
            {
                ReportOutputFolder = Convert.ToString(ConfigurationManager.AppSettings["ReportOutputFolder"]);
            }
            if (ConfigurationManager.AppSettings["ReportSourceFolder"] != null)
            {
                ReportSourceFolder = Convert.ToString(ConfigurationManager.AppSettings["ReportSourceFolder"]);
            }
            if (ConfigurationManager.AppSettings["BackgroundImagePath"] != null)
            {
                BackgroundImagePath = Convert.ToString(ConfigurationManager.AppSettings["BackgroundImagePath"]);
            }

            if (ConfigurationManager.AppSettings["DefaultSkinName"] != null)
            {
                DefaultSkinName = Convert.ToString(ConfigurationManager.AppSettings["DefaultSkinName"]);
            }

            if (ConfigurationManager.AppSettings["IsDoNotChangeTransactionDateWhenApprovingVouchers"] != null)
            {
                Enterprise.Controls.Globals.IsDoNotChangeTransactionDate = Convert.ToBoolean(ConfigurationManager.AppSettings["IsDoNotChangeTransactionDateWhenApprovingVouchers"]);
            }
            else
                Enterprise.Controls.Globals.IsDoNotChangeTransactionDate = true;

            if (ConfigurationManager.AppSettings["IsSuppressShowingOfVoucherSignature"] != null)
            {
                Enterprise.Controls.Globals.IsSuppressShowingOfVoucherSignature = Convert.ToBoolean(ConfigurationManager.AppSettings["IsSuppressShowingOfVoucherSignature"]);
            }
            if (ConfigurationManager.AppSettings["IsDoNotUpdateSubsidiaryLedgers"] != null)
            {
                Enterprise.Controls.Globals.IsDoNotUpdateSubsidiaryLedgers = Convert.ToBoolean(ConfigurationManager.AppSettings["IsDoNotUpdateSubsidiaryLedgers"]);
            }
            if (ConfigurationManager.AppSettings["DefaultStockIssuanceTypeId"] != null)
            {
                DefaultStockIssuanceTypeId = Convert.ToInt32(ConfigurationManager.AppSettings["DefaultStockIssuanceTypeId"]);
            }
            if (ConfigurationManager.AppSettings["DefaultDeliveryIssuanceTypeId"] != null)
            {
                DefaultDeliveryIssuanceTypeId = Convert.ToInt32(ConfigurationManager.AppSettings["DefaultDeliveryIssuanceTypeId"]);
            }
            if (ConfigurationManager.AppSettings["DefaultStockReceiptMode"] != null)
            {
                DefaultStockReceiptMode = Convert.ToString(ConfigurationManager.AppSettings["DefaultStockReceiptMode"]);
            }
            if (ConfigurationManager.AppSettings["StockNamingConventionPrefix"] != null)
            {
                StockNamingConventionPrefix = Convert.ToString(ConfigurationManager.AppSettings["StockNamingConventionPrefix"]);
            }

            if (ConfigurationManager.AppSettings["CV_Filename"] != null)
            {
                string CV_Filename = Convert.ToString(ConfigurationManager.AppSettings["CV_Filename"]);
                Enterprise.Controls.Globals.CV_Filename = CV_Filename;
            }

            if (ConfigurationManager.AppSettings["PO_Filename"] != null)
            {
                string PO_Filename = Convert.ToString(ConfigurationManager.AppSettings["PO_Filename"]);
                Enterprise.Controls.Globals.PO_Filename = PO_Filename;
            }


            if (ConfigurationManager.AppSettings["IsUseMember"] != null)
            {
                Enterprise.Controls.Globals.IsUseMember = Convert.ToBoolean(ConfigurationManager.AppSettings["IsUseMember"]);
            }
            if (ConfigurationManager.AppSettings["IsUseClient"] != null)
            {
                Enterprise.Controls.Globals.IsUseClient = Convert.ToBoolean(ConfigurationManager.AppSettings["IsUseClient"]);
            }
            if (ConfigurationManager.AppSettings["IsUseProvider"] != null)
            {
                Enterprise.Controls.Globals.IsUseProvider = Convert.ToBoolean(ConfigurationManager.AppSettings["IsUseProvider"]);
            }
            if (ConfigurationManager.AppSettings["IsUseContact"] != null)
            {
                Enterprise.Controls.Globals.IsUseContact = Convert.ToBoolean(ConfigurationManager.AppSettings["IsUseContact"]);
            }

            if (ConfigurationManager.AppSettings["IsUsePersonnel"] != null)
            {
                Enterprise.Controls.Globals.IsUsePersonnel = Convert.ToBoolean(ConfigurationManager.AppSettings["IsUsePersonnel"]);
            }
            if (ConfigurationManager.AppSettings["IsUseCustomer"] != null)
            {
                Enterprise.Controls.Globals.IsUseCustomer = Convert.ToBoolean(ConfigurationManager.AppSettings["IsUseCustomer"]);
            }

            if (ConfigurationManager.AppSettings["IsUseBranch"] != null)
            {
                Enterprise.Controls.Globals.IsUseBranch = Convert.ToBoolean(ConfigurationManager.AppSettings["IsUseBranch"]);
            }
            if (ConfigurationManager.AppSettings["IsUseSubsidiary"] != null)
            {
                Enterprise.Controls.Globals.IsUseSubsidiary = Convert.ToBoolean(ConfigurationManager.AppSettings["IsUseSubsidiary"]);
            }

            if (ConfigurationManager.AppSettings["IsUseVAT"] != null)
            {
                Enterprise.Controls.Globals.IsUseVAT = Convert.ToBoolean(ConfigurationManager.AppSettings["IsUseVAT"]);
            }

            if (ConfigurationManager.AppSettings["IsDoNotHideNotAllowedItemsT"] != null)
            {
                Enterprise.Controls.Globals.IsDoNotHideNotAllowedItems = Convert.ToBoolean(ConfigurationManager.AppSettings["IsDoNotHideNotAllowedItems"]);
            }
            if (ConfigurationManager.AppSettings["IsAllowNegativeInventory"] != null)
            {
                Enterprise.Controls.Globals.IsAllowNegativeInventory = Convert.ToBoolean(ConfigurationManager.AppSettings["IsAllowNegativeInventory"]);
            }

            if (ConfigurationManager.AppSettings["VAT_InputRate"] != null)
            {
                Enterprise.Controls.Globals.VAT_InputRate = Convert.ToDecimal(ConfigurationManager.AppSettings["VAT_InputRate"]) / 100;
            }
            if (ConfigurationManager.AppSettings["VAT_OutputRate"] != null)
            {
                Enterprise.Controls.Globals.VAT_OutputRate = Convert.ToDecimal(ConfigurationManager.AppSettings["VAT_OutputRate"]) / 100;
            }

            if (ConfigurationManager.AppSettings["2307_CreditableTaxWithheld_Percentage"] != null)
            {
                Enterprise.Controls.Globals.CreditableTaxWithheld_2307_Rate = Convert.ToDecimal(ConfigurationManager.AppSettings["2307_CreditableTaxWithheld_Percentage"]) / 100;
                Enterprise.Controls.Globals.CreditableTaxWithheld_2307_AccountId = Convert.ToInt32(ConfigurationManager.AppSettings["2307_CreditableTaxWithheld_AccountId"]);
            }

            if (ConfigurationManager.AppSettings["2306_FinalTaxWithheld_Percentage"] != null)
            {
                Enterprise.Controls.Globals.FinalTaxWithheld_2306_Rate = Convert.ToDecimal(ConfigurationManager.AppSettings["2306_FinalTaxWithheld_Percentage"]) / 100;
                Enterprise.Controls.Globals.FinalTaxWithheld_2306_AccountId = Convert.ToInt32(ConfigurationManager.AppSettings["2306_FinalTaxWithheld_AccountId"]);
            }

            if (ConfigurationManager.AppSettings["SeniorCitizenDiscount"] != null)
            {
                Enterprise.Controls.Globals.IsGiveSeniorCitizenPWDDiscount = Convert.ToBoolean(ConfigurationManager.AppSettings["SeniorCitizenDiscount"]);
            }

            if (ConfigurationManager.AppSettings["DiscountRate"] != null)
            {
                Enterprise.Controls.Globals.DiscountRate = Convert.ToDecimal(ConfigurationManager.AppSettings["DiscountRate"]) / 100;
            }

            if (ConfigurationManager.AppSettings["IsMenuFood"] != null)
            {
                Enterprise.Controls.Globals.IsFrontEndForFood = Convert.ToBoolean(ConfigurationManager.AppSettings["IsMenuFood"]);
            }

            //false if stock withdrawal will update inventory
            if (ConfigurationManager.AppSettings["IsUpdateInventoryOnSales"] != null)
            {
                Enterprise.Controls.Globals.IsUpdateInventoryOnSales = Convert.ToBoolean(ConfigurationManager.AppSettings["IsUpdateInventoryOnSales"]);
            }


            if (ConfigurationManager.AppSettings["IsEnableAccounting"] != null)
            {
                Enterprise.Controls.Globals.IsEnableAccounting = Convert.ToBoolean(ConfigurationManager.AppSettings["IsEnableAccounting"]);
            }

            if (ConfigurationManager.AppSettings["IsAutoUpdateBiometricUserUponTimeDataDownload"] != null)
            {
                Enterprise.Controls.Globals.IsAutoUpdateBiometricUserUponTimeDataDownload = Convert.ToBoolean(ConfigurationManager.AppSettings["IsAutoUpdateBiometricUserUponTimeDataDownload"]);
            }
            if (ConfigurationManager.AppSettings["ChargeSalesInvoiceDocumentCode"] != null)
            {
                string ChargeSalesInvoiceDocumentCode = Convert.ToString(ConfigurationManager.AppSettings["ChargeSalesInvoiceDocumentCode"]);
                Enterprise.Controls.DocumentTypeCodes.ChargeSalesInvoiceDocumentCode = ChargeSalesInvoiceDocumentCode;
            }
            else
                Enterprise.Controls.DocumentTypeCodes.ChargeSalesInvoiceDocumentCode = "ChI";

            if (ConfigurationManager.AppSettings["AcknowledgementReceiptDocumentCode"] != null)
            {
                string AcknowledgementReceiptDocumentCode = Convert.ToString(ConfigurationManager.AppSettings["AcknowledgementReceiptDocumentCode"]);
                Enterprise.Controls.DocumentTypeCodes.AcknowledgementReceiptDocumentCode = AcknowledgementReceiptDocumentCode;
            }
            else
                Enterprise.Controls.DocumentTypeCodes.AcknowledgementReceiptDocumentCode = "CR";

            if (ConfigurationManager.AppSettings["CashSalesInvoiceDocumentCode"] != null)
            {
                string CashSalesInvoiceDocumentCode = Convert.ToString(ConfigurationManager.AppSettings["CashSalesInvoiceDocumentCode"]);
                Enterprise.Controls.DocumentTypeCodes.CashSalesInvoiceDocumentCode = CashSalesInvoiceDocumentCode;
            }
            else
                Enterprise.Controls.DocumentTypeCodes.CashSalesInvoiceDocumentCode = "CI";

            if (ConfigurationManager.AppSettings["DeliveryReceiptDocumentCode"] != null)
            {
                string DeliveryReceiptDocumentCode = Convert.ToString(ConfigurationManager.AppSettings["DeliveryReceiptDocumentCode"]);
                Enterprise.Controls.DocumentTypeCodes.DeliveryReceiptDocumentCode = DeliveryReceiptDocumentCode;
            }
            else
                Enterprise.Controls.DocumentTypeCodes.DeliveryReceiptDocumentCode = "DR";


            if (ConfigurationManager.AppSettings["SalesOrderDocumentCode"] != null)
            {
                string SalesOrderDocumentCode = Convert.ToString(ConfigurationManager.AppSettings["SalesOrderDocumentCode"]);
                Enterprise.Controls.DocumentTypeCodes.SalesOrderDocumentCode = SalesOrderDocumentCode;
            }
            else
                Enterprise.Controls.DocumentTypeCodes.SalesOrderDocumentCode = "SO";



            if (ConfigurationManager.AppSettings["PurchaseOrderDocumentCode"] != null)
            {
                string PurchaseOrderDocumentCode = Convert.ToString(ConfigurationManager.AppSettings["PurchaseOrderDocumentCode"]);
                Enterprise.Controls.DocumentTypeCodes.PurchaseOrderDocumentCode = PurchaseOrderDocumentCode;
            }
            else
                Enterprise.Controls.DocumentTypeCodes.PurchaseOrderDocumentCode = "PO";



            if (ConfigurationManager.AppSettings["PurchaseReturnDocumentCode"] != null)
            {
                string PurchaseReturnDocumentCode = Convert.ToString(ConfigurationManager.AppSettings["PurchaseReturnDocumentCode"]);
                Enterprise.Controls.DocumentTypeCodes.PurchaseReturnDocumentCode = PurchaseReturnDocumentCode;
            }
            else
                Enterprise.Controls.DocumentTypeCodes.PurchaseReturnDocumentCode = "SPR";



            if (ConfigurationManager.AppSettings["SalesReturnDocumentCode"] != null)
            {
                string SalesReturnDocumentCode = Convert.ToString(ConfigurationManager.AppSettings["SalesReturnDocumentCode"]);
                Enterprise.Controls.DocumentTypeCodes.SalesReturnDocumentCode = SalesReturnDocumentCode;
            }
            else
                Enterprise.Controls.DocumentTypeCodes.SalesReturnDocumentCode = "SSR";


            if (ConfigurationManager.AppSettings["StockReturnDocumentCode"] != null)
            {
                string StockReturnDocumentCode = Convert.ToString(ConfigurationManager.AppSettings["StockReturnDocumentCode"]);
                Enterprise.Controls.DocumentTypeCodes.StockReturnDocumentCode = StockReturnDocumentCode;
            }
            else
                Enterprise.Controls.DocumentTypeCodes.StockReturnDocumentCode = "SR";


            if (ConfigurationManager.AppSettings["PurchaseRequestDocumentCode"] != null)
            {
                string PurchaseRequestDocumentCode = Convert.ToString(ConfigurationManager.AppSettings["PurchaseRequestDocumentCode"]);
                Enterprise.Controls.DocumentTypeCodes.PurchaseRequestDocumentCode = PurchaseRequestDocumentCode;
            }
            else
                Enterprise.Controls.DocumentTypeCodes.PurchaseRequestDocumentCode = "PR";


            if (ConfigurationManager.AppSettings["CheckVoucherDocumentCode"] != null)
            {
                string CheckVoucherDocumentCode = Convert.ToString(ConfigurationManager.AppSettings["CheckVoucherDocumentCode"]);
                Enterprise.Controls.DocumentTypeCodes.CheckVoucherDocumentCode = CheckVoucherDocumentCode;
            }
            else
                Enterprise.Controls.DocumentTypeCodes.CheckVoucherDocumentCode = "CV";

            if (ConfigurationManager.AppSettings["DailyCashPositionDocumentCode"] != null)
            {
                string DailyCashPositionDocumentCode = Convert.ToString(ConfigurationManager.AppSettings["DailyCashPositionDocumentCode"]);
                Enterprise.Controls.DocumentTypeCodes.DailyCashPositionDocumentCode = DailyCashPositionDocumentCode;
            }
            else
                Enterprise.Controls.DocumentTypeCodes.DailyCashPositionDocumentCode = "DCPR";


            if (ConfigurationManager.AppSettings["PettyCashVoucherDocumentCode"] != null)
            {
                string PettyCashVoucherDocumentCode = Convert.ToString(ConfigurationManager.AppSettings["PettyCashVoucherDocumentCode"]);
                Enterprise.Controls.DocumentTypeCodes.PettyCashVoucherDocumentCode = PettyCashVoucherDocumentCode;
            }
            else
                Enterprise.Controls.DocumentTypeCodes.PettyCashVoucherDocumentCode = "PCV";
            if (ConfigurationManager.AppSettings["CashVoucherDocumentCode"] != null)
            {
                string CashVoucherDocumentCode = Convert.ToString(ConfigurationManager.AppSettings["CashVoucherDocumentCode"]);
                Enterprise.Controls.DocumentTypeCodes.CashVoucherDocumentCode = CashVoucherDocumentCode;
            }
            else
                Enterprise.Controls.DocumentTypeCodes.CashVoucherDocumentCode = "CAV";

            if (ConfigurationManager.AppSettings["WithdrawalSlipDocumentCode"] != null)
            {
                string WithdrawalSlipDocumentCode = Convert.ToString(ConfigurationManager.AppSettings["WithdrawalSlipDocumentCode"]);
                Enterprise.Controls.DocumentTypeCodes.WithdrawalSlipDocumentCode = WithdrawalSlipDocumentCode;
            }
            else
                Enterprise.Controls.DocumentTypeCodes.WithdrawalSlipDocumentCode = "WS";

            if (ConfigurationManager.AppSettings["FundTransferDocumentCode"] != null)
            {
                string FundTransferDocumentCode = Convert.ToString(ConfigurationManager.AppSettings["FundTransferDocumentCode"]);
                Enterprise.Controls.DocumentTypeCodes.FundTransferDocumentCode = FundTransferDocumentCode;
            }
            else
                Enterprise.Controls.DocumentTypeCodes.FundTransferDocumentCode = "FT";

            if (ConfigurationManager.AppSettings["AccountsPayableDocumentCode"] != null)
            {
                string AccountsPayableDocumentCode = Convert.ToString(ConfigurationManager.AppSettings["AccountsPayableDocumentCode"]);
                Enterprise.Controls.DocumentTypeCodes.AccountsPayableDocumentCode = AccountsPayableDocumentCode;
            }
            else
                Enterprise.Controls.DocumentTypeCodes.AccountsPayableDocumentCode = "APV";

            if (ConfigurationManager.AppSettings["AccountsReceivableDocumentCode"] != null)
            {
                string AccountsReceivableDocumentCode = Convert.ToString(ConfigurationManager.AppSettings["AccountsReceivableDocumentCode"]);
                Enterprise.Controls.DocumentTypeCodes.AccountsReceivableDocumentCode = AccountsReceivableDocumentCode;
            }
            else
                Enterprise.Controls.DocumentTypeCodes.AccountsReceivableDocumentCode = "ARV";

            if (ConfigurationManager.AppSettings["DebitMemoDocumentCode"] != null)
            {
                string DebitMemoDocumentCode = Convert.ToString(ConfigurationManager.AppSettings["DebitMemoDocumentCode"]);
                Enterprise.Controls.DocumentTypeCodes.DebitMemoDocumentCode = DebitMemoDocumentCode;
            }
            else
                Enterprise.Controls.DocumentTypeCodes.DebitMemoDocumentCode = "DM";

            if (ConfigurationManager.AppSettings["CreditMemoDocumentCode"] != null)
            {
                string CreditMemoDocumentCode = Convert.ToString(ConfigurationManager.AppSettings["CreditMemoDocumentCode"]);
                Enterprise.Controls.DocumentTypeCodes.CreditMemoDocumentCode = CreditMemoDocumentCode;
            }
            else
                Enterprise.Controls.DocumentTypeCodes.CreditMemoDocumentCode = "CM";

            if (ConfigurationManager.AppSettings["CommercialDeliveryReceiptDocumentCode"] != null)
            {
                string CommercialDeliveryReceiptDocumentCode = Convert.ToString(ConfigurationManager.AppSettings["CommercialDeliveryReceiptDocumentCode"]);
                Enterprise.Controls.DocumentTypeCodes.CommercialDeliveryReceiptDocumentCode = CommercialDeliveryReceiptDocumentCode;
            }
            else
                Enterprise.Controls.DocumentTypeCodes.CommercialDeliveryReceiptDocumentCode = "CDR";

            if (ConfigurationManager.AppSettings["OfficialReceiptDocumentCode"] != null)
            {
                string OfficialReceiptDocumentCode = Convert.ToString(ConfigurationManager.AppSettings["OfficialReceiptDocumentCode"]);
                Enterprise.Controls.DocumentTypeCodes.OfficialReceiptDocumentCode = OfficialReceiptDocumentCode;
            }
            else
                Enterprise.Controls.DocumentTypeCodes.OfficialReceiptDocumentCode = "OR";


            if (ConfigurationManager.AppSettings["CollectionReceiptDocumentCode"] != null)
            {
                string CollectionReceiptDocumentCode = Convert.ToString(ConfigurationManager.AppSettings["CollectionReceiptDocumentCode"]);
                Enterprise.Controls.DocumentTypeCodes.CollectionReceiptDocumentCode = CollectionReceiptDocumentCode;
            }
            else
                Enterprise.Controls.DocumentTypeCodes.CollectionReceiptDocumentCode = "CR";

            if (ConfigurationManager.AppSettings["GeneralJournalDocumentCode"] != null)
            {
                string GeneralJournalDocumentCode = Convert.ToString(ConfigurationManager.AppSettings["GeneralJournalDocumentCode"]);
                Enterprise.Controls.DocumentTypeCodes.GeneralJournalDocumentCode = GeneralJournalDocumentCode;
            }
            else
                Enterprise.Controls.DocumentTypeCodes.GeneralJournalDocumentCode = "JV";

            if (ConfigurationManager.AppSettings["StockReceivingDocumentCode"] != null)
            {
                string StockReceivingDocumentCode = Convert.ToString(ConfigurationManager.AppSettings["StockReceivingDocumentCode"]);
                Enterprise.Controls.DocumentTypeCodes.StockReceivingDocumentCode = StockReceivingDocumentCode;
            }
            else
                Enterprise.Controls.DocumentTypeCodes.StockReceivingDocumentCode = "RR";





            if (ConfigurationManager.AppSettings["BackTrackDaysAllowedForNonRecordedSerializedItemWithdrawal"] != null)
            {
                Enterprise.Controls.Globals.BackTrackDaysAllowedForNonRecordedSerializedItemWithdrawal = Convert.ToInt32(ConfigurationManager.AppSettings["BackTrackDaysAllowedForNonRecordedSerializedItemWithdrawal"]);
            }
            else
                Enterprise.Controls.Globals.BackTrackDaysAllowedForNonRecordedSerializedItemWithdrawal = 30;

            if (ConfigurationManager.AppSettings["IsUpdateSubsidiaryLedgersUponChecked"] != null)
            {
                Enterprise.Controls.Globals.IsUpdateSubsidiaryLedgersUponChecked = Convert.ToBoolean(ConfigurationManager.AppSettings["IsUpdateSubsidiaryLedgersUponChecked"]);
            }

            if (ConfigurationManager.AppSettings["IsUpdateSubsidiaryLedgersUponApproval"] != null)
            {
                Enterprise.Controls.Globals.IsUpdateSubsidiaryLedgersUponApproval = Convert.ToBoolean(ConfigurationManager.AppSettings["IsUpdateSubsidiaryLedgersUponApproval"]);
            }

            if (ConfigurationManager.AppSettings["IsDoNotUpdateSubsidiaryLedgers"] != null)
            {
                Enterprise.Controls.Globals.IsDoNotUpdateSubsidiaryLedgers = Convert.ToBoolean(ConfigurationManager.AppSettings["IsDoNotUpdateSubsidiaryLedgers"]);
            }

            if (ConfigurationManager.AppSettings["DefaultLayoutConfigFolder"] != null)
            {
                Enterprise.Controls.Globals.DefaultLayoutConfigFolder = Convert.ToString(ConfigurationManager.AppSettings["DefaultLayoutConfigFolder"]);
            }

            if (ConfigurationManager.AppSettings["PMSUpdatesFolder"] != null)
            {
                Enterprise.Controls.Globals.PMSUpdatesFolder = Convert.ToString(ConfigurationManager.AppSettings["PMSUpdatesFolder"]);
            }
            if (ConfigurationManager.AppSettings["EmailSaveFolder"] != null)
            {
                Enterprise.Controls.Globals.EmailSaveFolder = Convert.ToString(ConfigurationManager.AppSettings["EmailSaveFolder"]);
            }
            if (ConfigurationManager.AppSettings["PMSInboxEmailAddress"] != null)
            {
                Enterprise.Controls.Globals.PMSInboxEmailAddress = Convert.ToString(ConfigurationManager.AppSettings["PMSInboxEmailAddress"]);
            }

            #endregion "Config Settings"


        }

        public static bool InitAppSettings(string[] args = null)
        {


            bool RetValue = false;

            bool isLocalOnly = false;
            if (args != null)
                if (args.Length == 0)
                {
                    // DialogResult res= MessageBox.Show("Connect to MAIN SERVER?", "Run Mode", MessageBoxButtons.YesNo);
                    //if (res== DialogResult.No)
                    //   isLocalOnly = true;
                    // Console.WriteLine("No arguments provided.");
                    //  return;
                }
                else
                {
                    // Process each argument
                    foreach (string arg in args)
                    {
                        // Check for specific arguments and perform appropriate actions
                        if (arg.Equals("LocalOnly"))
                        {
                            isLocalOnly = true;
                            // Handle long-named arguments
                            //  string argumentName = arg.Substring(2); // Remove the leading "--"
                            // HandleLongArgument(argumentName);
                        }
                        else if (arg.Equals("TrustServerCertificate"))
                        {
                            IsTrustServerCertificate = true;
                            // Handle long-named arguments
                            //  string argumentName = arg.Substring(2); // Remove the leading "--"
                            // HandleLongArgument(argumentName);
                        }
                        else if (arg.StartsWith("-"))
                        {
                            // Handle short-named arguments
                            //  string argumentName = arg.Substring(1); // Remove the leading "-"
                            //  HandleShortArgument(argumentName);
                        }
                        else
                        {
                            // Handle non-flag arguments
                            //  HandleNonFlagArgument(arg);
                        }
                    }

                }


            SplashScreenManager.ShowForm(typeof(Enterprise.Controls.Forms.WaitForm1));
            SplashScreenManager.Default.SendCommand(Enterprise.Controls.Forms.WaitForm1.WaitFormCommand.SetTypeToLine, null);

            SplashScreenManager.Default.SetWaitFormCaption("Establishing database connection... ");

            Enterprise.Controls.Globals.IsModemPresent = Enterprise.Controls.Globals.DetectModem();

            ReadConfiguration();

            // Enterprise.Controls.Globals.SMSClient = new Controls.ServiceReferenceSMS.GSMSMServiceClient("NetTcpBinding_IGSMSMService");
            //    Enterprise.Controls.Globals.SMSClient = new Controls.ServiceReferenceSMS.GSMSMServiceClient("BasicHttpBinding_IGSMSMService");
            //var res =   Enterprise.Controls.Globals.SMSClient.SendSMS("This is a test from BMIS App", "09453205299");

            //  SplashScreenManager.Default.SetWaitFormDescription("Trying to contact server at " + Enterprise.UI.Properties.Settings.Default.ServerName.Trim() + "... ");

            if (McREAD.Utilities.NetUtils.PingTest(@ServerName.ToString()))
            {
                bool isWCF = false;
                object DatabaseConnectionProviderDummyObject = null;

                try
                {
                    if (isWCF)
                    {
                        try
                        {
                            ISerializableObjectLayer serializableObjectLayer =
                               new SerializableObjectLayerServiceClient("BasicHttpBinding_ObjectLayer");

                            // serializableObjectLayer.CanLoadCollectionObjects.ToString();

                            XpoDefault.DataLayer = XpoDefault.GetDataLayer("http://26.96.166.119/wcf1/Service2.svc", AutoCreateOption.SchemaAlreadyExists);

                            // XpoDefault.DataLayer = null;
                            XpoDefault.Session = null;
                            ObjectLayer = new SerializableObjectLayerClient(serializableObjectLayer);

                        }
                        catch (Exception excptn)
                        {
                            ObjectLayer = null;
                            throw excptn;
                        }
                    }
                    //else
                    {
                        // SplashScreenManager.Default.SetWaitFormDescription("Connecting server at " + Enterprise.UI.Properties.Settings.Default.ServerName.Trim() + "... ");
                        var dictionary = new DevExpress.Xpo.Metadata.ReflectionDictionary();

                        var types = Enterprise.Types.GeneratedTypes.XPO.ConnectionHelper.GetPersistentTypes();
                        var nontypes = Enterprise.Types.Generated.XPO.Enterprise.ConnectionHelper.GetNonPersistentTypes();
                        //  types = Enterprise.Types.Generated.XPO.Enterprise.ConnectionHelper.AddPersistentTypes(types);
                        //   types = Enterprise.Types.GeneratedTypes.XPO.Billing.ConnectionHelper.AddPersistentTypes(types);

                        types = Enterprise.Types.TypesHelper.AddXPOTypes(types, Enterprise.Types.Generated.XPO.Enterprise.ConnectionHelper.GetPersistentTypes());
                        types = Enterprise.Types.TypesHelper.AddXPOTypes(types, Enterprise.Types.GeneratedTypes.XPO.Billing.ConnectionHelper.GetPersistentTypes());
                        //types = Enterprise.Types.TypesHelper.AddXPOTypes(types, Enterprise.Types.Generated.XPO.Payroll.ConnectionHelper.GetPersistentTypes());
                        types = Enterprise.Types.TypesHelper.AddXPOTypes(types, Enterprise.Types.Generated.XPO.PersonalData.ConnectionHelper.GetPersistentTypes());
                        types = Enterprise.Types.TypesHelper.AddXPOTypes(types, Enterprise.Types.Generated.XPO.Timekeeping.ConnectionHelper.GetPersistentTypes());
                        types = Enterprise.Types.TypesHelper.AddXPOTypes(types, Enterprise.Types.Generated.XPO.SMSMessaging.ConnectionHelper.GetPersistentTypes());
                        //types = Enterprise.Types.Generated.XPO.Timekeeping.ConnectionHelper.GetPersistentTypes();
                        // types = Enterprise.Types.GeneratedTypes.XPO.ConnectionHelper.AddPersistentTypes(types);

                        // nontypes = Enterprise.Types.Generated.XPO.Database.ConnectionHelper.AddPersistentTypes(nontypes);
                        nontypes = Enterprise.Types.TypesHelper.AddXPOTypes(nontypes, Enterprise.Types.Generated.XPO.Database.ConnectionHelper.GetNonPersistentTypes());
                        nontypes = Enterprise.Types.TypesHelper.AddXPOTypes(nontypes, Enterprise.Types.Generated.XPO.Payroll.ConnectionHelper.GetNonPersistentTypes());

                        dictionary.GetDataStoreSchema(types);
                        dictionary.CollectClassInfos(nontypes);

                        McREAD.Utilities.Database.CFunctions.SetDataLayer(serverName: ServerName, dbName: DatabaseName, dbUserName: DBUserName, dbPassword: DBPassword, out DatabaseConnectionProviderDummyObject, Timeout: DatabaseConnectionTimeout, IsSafeThreadLayer: true, xpDictionary: dictionary, IsTrustServerCertificate: IsTrustServerCertificate, IsEncrypt: IsEncryptConnection);                    //Enterprise.Controls.Globals.DefaultDatabaseConnectionProvider

                        if (DatabaseConnectionProviderDummyObject != null)
                            if (DatabaseConnectionProviderDummyObject is MSSqlConnectionProvider)
                                Controls.Globals.DefaultDatabaseConnectionProvider = DatabaseConnectionProviderDummyObject as MSSqlConnectionProvider;

                        //Enterprise.Types.Generated.XPO.Enterprise.ItemTrackingLedger itmld = new Types.Generated.XPO.Enterprise.ItemTrackingLedger();
                        //Enterprise.Types.Generated.XPO.Enterprise.ItemTracking itm = new Types.Generated.XPO.Enterprise.ItemTracking();
                        // Enterprise.Types.Generated.XPO.Enterprise.ItemTrackingStatus itm = new Types.Generated.XPO.Enterprise.ItemTrackingStatus();
                        // itm.Save();

                        //XpoDefault.DataLayer.UpdateSchema(false,itm.ClassInfo,itmld.ClassInfo);

                        Enterprise.Controls.Globals.DataSessions = new Enterprise.Controls.DataSources();
                        DevExpress.Xpo.XPCollection dataSources = Enterprise.Types.GeneratedTypes.XPO.DataSource.GetDataSources();
                        // Enterprise.Types.Generated.XPO.Enterprise.DataSource dataSource1 = Enterprise.Types.Generated.XPO.Enterprise.DataSource.GetByDataSourceId(2);
                        Enterprise.Controls.Globals.DefaultSqlConnection = McREAD.Utilities.Database.CFunctions.GetSqlConnection(ServerName, DatabaseName, DBUserName, DBPassword, Timeout: DatabaseConnectionTimeout, IsTrustServerCertificate: IsTrustServerCertificate, IsEncrypt: IsEncryptConnection);

                        DatabaseConnectionProviderDummyObject = null;

                        if (dataSources != null)
                            if (dataSources.Count > 0)
                            {
                                Enterprise.Controls.Globals.DataSessions.DataSourceList = new System.Collections.ArrayList();

                                for (int i = 0; i < dataSources.Count; i++)
                                {
                                    var dataSource = dataSources[i] as Enterprise.Types.GeneratedTypes.XPO.DataSource;
                                    if (dataSource != null)
                                    {
                                        if (dataSource.IsActive)
                                        {
                                            if (dataSource.DBEngine == "MSSQL")
                                            {
                                                if (McREAD.Utilities.NetUtils.PingTest(@dataSource.ServerName.ToString()))
                                                {
                                                    //  Task<Session> tsk = McREAD.Utilities.Database.CFunctions.SetDataLayer(@dataSource.ServerName.Trim(), @dataSource.DatabaseName.Trim(), @dataSource.DBUsername.Trim(), @dataSource.DBPassword.Trim(), dataSource.DBEngine, dataSource.IsDefault);
                                                    //   dataSource.Session = McREAD.Utilities.Database.CFunctions.SetDataLayer(servername: @dataSource.ServerName.Trim(), DatabaseName: @dataSource.DatabaseName.Trim(), DBUserName: @dataSource.DBUsername.Trim(), DBPassword: @dataSource.DBPassword.Trim(),DB_Engine: dataSource.DBEngine, isDefault: dataSource.IsDefault);
                                                    //   dataSource.Session = McREAD.Utilities.Database.CFunctions.SetDataLayer(servername: @dataSource.ServerName.Trim(), DatabaseName: @dataSource.DatabaseName.Trim(), DBUserName: @dataSource.DBUsername.Trim(), DBPassword: @dataSource.DBPassword.Trim(),DB_Engine: dataSource.DBEngine, isDefault: dataSource.IsDefault);
                                                    // dataSource.Session = McREAD.Utilities.Database.CFunctions.SetDataLayer(serverName: @dataSource.ServerName, dbName: @dataSource.DatabaseName, dbUserName: @dataSource.DBUsername, dbPassword: @dataSource.DBPassword, out DatabaseConnectionProviderDummyObject, Timeout: DatabaseConnectionTimeout, IsSafeThreadLayer: true, xpDictionary: dictionary);    
                                                    //Enterprise.Controls.Globals.DefaultDatabaseConnectionProvider
                                                    //  var dataLayer = McREAD.Utilities.Database.CFunctions.GetDataLayer(serverName: @dataSource.ServerName, dbName: @dataSource.DatabaseName, dbUserName: @dataSource.DBUsername, dbPassword: @dataSource.DBPassword, out DatabaseConnectionProviderDummyObject, Timeout: DatabaseConnectionTimeout,  xpDictionary: dictionary);
                                                    // dataSource.Session = new Session(dataLayer);
                                                    dataSource.Session = new Session();
                                                    dataSource.Session.Connection = McREAD.Utilities.Database.CFunctions.GetSqlConnection(serverName: @dataSource.ServerName, dbName: @dataSource.DatabaseName, dbUserName: @dataSource.DBUsername, dbPassword: @dataSource.DBPassword, Timeout: DatabaseConnectionTimeout, IsTrustServerCertificate: dataSource.IsTrustServerCertificate, IsEncrypt: dataSource.IsEncryptConnection);

                                                    if (DatabaseConnectionProviderDummyObject != null)
                                                        if (DatabaseConnectionProviderDummyObject is MSSqlConnectionProvider)
                                                            dataSource.DefaultDatabaseConnectionProvider = DatabaseConnectionProviderDummyObject as MSSqlConnectionProvider;

                                                    if (dataSource.Session != null)
                                                        Enterprise.Controls.Globals.DataSessions.DataSourceList.Add(dataSource);
                                                }
                                            }
                                            else
                                            {
                                                if (dataSource.ServerName != null)
                                                {
                                                    if (McREAD.Utilities.NetUtils.PingTest(@ServerName.ToString()))
                                                    {
                                                        DatabaseConnectionProviderDummyObject = null;
                                                        dataSource.Session = McREAD.Utilities.Database.CFunctions.SetDataLayer(serverName: @dataSource.ServerName.Trim(), dbName: @dataSource.DatabaseName.Trim(), dbUserName: @dataSource.DBUsername.Trim(), dbPassword: @dataSource.DBPassword.Trim(), out DatabaseConnectionProviderDummyObject, DB_Engine: dataSource.DBEngine, IsDefault: dataSource.IsDefault);

                                                        if (DatabaseConnectionProviderDummyObject != null)
                                                            if (DatabaseConnectionProviderDummyObject is MSSqlConnectionProvider)
                                                                dataSource.DefaultDatabaseConnectionProvider = DatabaseConnectionProviderDummyObject as MSSqlConnectionProvider;

                                                        if (dataSource.Session != null)
                                                            Enterprise.Controls.Globals.DataSessions.DataSourceList.Add(dataSource);
                                                    }
                                                }
                                            }
                                        }
                                    }
                                }

                                if (Enterprise.Controls.Globals.DataSessions != null)
                                {
                                    foreach (Enterprise.Types.GeneratedTypes.XPO.DataSource source in Enterprise.Controls.Globals.DataSessions.DataSourceList)
                                    {
                                        switch (source.Alias.ToUpper().Trim())
                                        {
                                            case "HRIS":
                                                {
                                                    if (!source.Session.IsConnected)
                                                    {
                                                        if (McREAD.Utilities.NetUtils.PingTest(source.ServerName.ToString(), source.DatabaseIsLocal))
                                                            source.Session.Connect();

                                                        Enterprise.Controls.Globals.DataSessions.SessionHRIS = source.Session;

                                                    }
                                                    break;
                                                }
                                            case "AMS":
                                                {
                                                    if (!source.Session.IsConnected)
                                                        if (McREAD.Utilities.NetUtils.PingTest(source.ServerName.ToString(), source.DatabaseIsLocal))
                                                            source.Session.Connect();

                                                    Enterprise.Controls.Globals.DataSessions.SessionAMS = source.Session;

                                                    break;
                                                }
                                            case "PMS":
                                                {
                                                    if (!source.Session.IsConnected)
                                                        if (McREAD.Utilities.NetUtils.PingTest(source.ServerName.ToString(), source.DatabaseIsLocal))

                                                            source.Session.Connect();
                                                    Enterprise.Controls.Globals.DataSessions.SessionPMS = source.Session;

                                                    break;
                                                }

                                            case "lOCAL":
                                                {
                                                    if (!source.Session.IsConnected)
                                                        if (McREAD.Utilities.NetUtils.PingTest(source.ServerName.ToString(), source.DatabaseIsLocal))
                                                            source.Session.Connect();

                                                    Enterprise.Controls.Globals.DataSessions.SessionLocal = source.Session;


                                                    break;
                                                }

                                            case "CLOUD":
                                                {

                                                    if (!source.Session.IsConnected)
                                                        if (McREAD.Utilities.NetUtils.PingTest(source.ServerName.ToString(), source.DatabaseIsLocal))
                                                            source.Session.Connect();

                                                    Enterprise.Controls.Globals.DataSessions.SessionCloud = source.Session;

                                                    break;
                                                }
                                            case "MAIN":
                                                {
                                                    if (McREAD.Utilities.Database.CFunctions.IsLinkServer(sqlConn: Enterprise.Controls.Globals.DefaultSqlConnection))
                                                    {
                                                        DialogResult res = MessageBox.Show("Connect to MAIN SERVER?", "Run Mode", MessageBoxButtons.YesNo);
                                                        if (res == DialogResult.Yes)
                                                        {
                                                            if (!source.Session.IsConnected)
                                                            {
                                                                source.Session.Connection = McREAD.Utilities.Database.CFunctions.GetSqlConnection(serverName: @source.ServerName, dbName: @source.DatabaseName, dbUserName: @source.DBUsername, dbPassword: @source.DBPassword, Timeout: DatabaseConnectionTimeout, IsTrustServerCertificate: source.IsTrustServerCertificate, IsEncrypt: source.IsEncryptConnection);

                                                                if (McREAD.Utilities.NetUtils.PingTest(source.ServerName.ToString(), source.DatabaseIsLocal))
                                                                    source.Session.Connect();
                                                            }

                                                            Enterprise.Controls.Globals.DataSessions.SessionMain = source.Session;
                                                            Enterprise.Controls.Globals.DataSessions.MainDataSource = source;

                                                        }
                                                    }

                                                    break;
                                                }
                                            case "DOCS":
                                                {
                                                    if (!source.Session.IsConnected)
                                                        if (McREAD.Utilities.NetUtils.PingTest(source.ServerName.ToString(), source.DatabaseIsLocal))
                                                            source.Session.Connect();

                                                    Enterprise.Controls.Globals.DataSessions.SessionDocs = source.Session;

                                                    break;
                                                }
                                            default:
                                                {
                                                    if (McREAD.Utilities.Database.CFunctions.IsLinkServer(source.ServerName, sqlConn: Enterprise.Controls.Globals.DefaultSqlConnection))
                                                    {
                                                        DialogResult res = MessageBox.Show($"Connect to {source.ServerName}?", "Run Mode", MessageBoxButtons.YesNo);
                                                        if (res == DialogResult.Yes)
                                                        {
                                                            if (!source.Session.IsConnected)
                                                            {
                                                                source.Session.Connection = McREAD.Utilities.Database.CFunctions.GetSqlConnection(serverName: @source.ServerName, dbName: @source.DatabaseName, dbUserName: @source.DBUsername, dbPassword: @source.DBPassword, Timeout: DatabaseConnectionTimeout, IsTrustServerCertificate: source.IsTrustServerCertificate, IsEncrypt: source.IsEncryptConnection);
                                                                if (McREAD.Utilities.NetUtils.PingTest(source.ServerName.ToString(), source.DatabaseIsLocal))
                                                                    source.Session.Connect();
                                                            }

                                                            Enterprise.Controls.Globals.DataSessions.SessionCloud = source.Session;

                                                        }

                                                    }
                                                    break;
                                                }
                                        }

                                    }
                                }


                                //var dataLayer = McREAD.Utilities.Database.CFunctions.GetDataLayer(serverName: Program.ServerName, dbName: Program.DatabaseName, dbUserName: Program.DBUserName, dbPassword: Program.DBPassword, out DatabaseConnectionProviderDummyObject, Timeout: DatabaseConnectionTimeout, xpDictionary: dictionary);
                                //if (Enterprise.Controls.Globals.DataSessions == null)
                                //    Enterprise.Controls.Globals.DataSessions = new Controls.DataSources();

                                //Enterprise.Controls.Globals.DataSessions.SessionSafeThreading = new Session(dataLayer);




                                //Enterprise.Types.GeneratedTypes.XPO.TransactionLog trLog = new Types.GeneratedTypes.XPO.TransactionLog(Enterprise.Controls.Globals.DataSessions.SessionSafeThreading);


                            }
                        //else
                        //{
                        //    if (XpoDefault.DataLayer == null)
                        //    {
                        //        DatabaseConnectionProviderDummyObject = null;
                        //        McREAD.Utilities.Database.CFunctions.SetDataLayer(serverName: Program.ServerName, dbName: Program.DatabaseName, dbUserName: Program.DBUserName, dbPassword: Program.DBPassword, out DatabaseConnectionProviderDummyObject, Timeout: DatabaseConnectionTimeout);
                        //        if (DatabaseConnectionProviderDummyObject != null)
                        //            if (DatabaseConnectionProviderDummyObject is MSSqlConnectionProvider)
                        //                Enterprise.Controls.Globals.DefaultDatabaseConnectionProvider = DatabaseConnectionProviderDummyObject as MSSqlConnectionProvider;

                        //    }
                        //}
                        RetValue = true;
                    }



                    //}

                    //else

                    //  XpoDefault.DataLayer = XpoDefault.GetDataLayer("http://26.96.166.119/wcf1/Service2.svc", AutoCreateOption.DatabaseAndSchema);

                    // Enterprise.Types.GeneratedTypes.XPO.DocumentLog.InitDocInfoView(Enterprise.Controls.Globals.DefaultSqlConnection);
                    if (RetValue)
                    {

                        Enterprise.Types.Generated.XPO.Database.DocumentInfoView.InitDocInfoView(new Session());
                        // Enterprise.Types.Generated.XPO.Enterprise.Payroll.Leave test;

                        if (Enterprise.Types.GeneratedTypes.XPO.Company.GetCompany() == null)
                        {
                            SplashScreenManager.CloseForm(false);
                            Enterprise.Controls.xfrmCompany xfrm = new Controls.xfrmCompany();
                            xfrm.ShowDialog();
                        }

                        Enterprise.Controls.Globals.DefaultCompany = Enterprise.Types.GeneratedTypes.XPO.Company.GetCompany();
                    }

                    return RetValue;
                }
                catch (Exception err)
                {
                    SplashScreenManager.CloseForm(false);
                    if (SplashScreenManager.Default != null)
                        SplashScreenManager.Default.CloseWaitForm();

                    if (err.InnerException != null)
                    {
                        MessageBox.Show(err.InnerException.Message);
                        new SetClipboardHelper(DataFormats.Text, err.InnerException.StackTrace).Go();
                    }
                    else
                    {
                        MessageBox.Show(err.Message);
                        new SetClipboardHelper(DataFormats.Text, err.StackTrace).Go();
                    }
                }

                return false;


            }
            else
            {

                //XpoDefault.DataLayer = XpoDefault.GetDataLayer("http://localhost:64466/Service1.svc", AutoCreateOption.DatabaseAndSchema);
                //if (XpoDefault.DataLayer != null)
                //    return true;

            }
            //if (dataSource != null)
            //{
            //    if (McREAD.Utilities.NetUtils.PingTest(@dataSource.ServerName.ToString()))
            //        {
            //        Enterprise.Controls.Globals.ExternalDataSession = new DevExpress.Xpo.Session();
            //        Enterprise.Controls.Globals.ExternalDataSession.ConnectionString = DevExpress.Xpo.DB.MSSqlConnectionProvider.GetConnectionString(@dataSource.ServerName, @dataSource.DBUsername, @dataSource.DBPassword, @dataSource.DatabaseName);
            //        Enterprise.Controls.Globals.ExternalDataSession.Connect();
            //    }
            //}

            if (SplashScreenManager.Default != null)
                SplashScreenManager.Default.CloseWaitForm();
            SplashScreenManager.CloseForm(false);

            return RetValue;
        }



        public static string NetworkFolder
        {
            get;
            set;
        }

        public static string System_MAC_Address
        {
            get;
            set;
        }

        public static string System_IP_Address
        {
            get;
            set;
        }
        public static bool IsUseClient { get; set; }
        public static bool IsUseProvider { get; set; }
        public static bool IsUseContact { get; set; }
        public static bool IsUsePersonnel { get; set; }
        public static bool IsUseCustomer { get; set; }
        public static bool IsEnableAccounting { get; set; }
        public static bool IsUpdateSubsidiaryLedgersUponApproval
        {
            get;
            set;
        }

        public static void SetSettingsFolder()
        {
            if (Branch.GetRowCount() > 1)
            {
                if (Enterprise.Controls.Globals.DefaultBranch != null)
                {
                    if (Enterprise.Controls.Globals.DefaultBranch.BranchCode != null)
                        Enterprise.Controls.Globals.SettingsFolder = Enterprise.Controls.Globals.DefaultBranch.BranchCode;
                    else if (Enterprise.Controls.Globals.DefaultBranch.OfficeCode != null)
                        Enterprise.Controls.Globals.SettingsFolder = Enterprise.Controls.Globals.DefaultBranch.OfficeCode;
                }
            }

        }

        public static string SendSMS(string txtMessage = null, string phoneNo = null)
        {

            string result = "";


            if (SMSClient != null)
            {
                if (txtMessage == null || phoneNo == null)
                {
                    FormHelper.InputBox("Enter message to send", "Text Message", ref txtMessage);
                    FormHelper.InputBox("Enter target phone number", "Phone Number", ref phoneNo);
                }

                //if (SMSClient.IsOpenSMSGateway())
                //{
                //    result = (String)SMSClient.SendSMS(txtMessage.Trim(), phoneNo.Trim());

                //    if (result == string.Empty)
                //        MessageBox.Show("SMS Message sent successfully");
                //    else
                //        MessageBox.Show(result);
                //}
                //else
                //    MessageBox.Show("SMS Message NOT sent");


            }
            else
                MessageBox.Show("SMS Message Gateway is NOT AVAILABLE");

            return result;
        }

        public static void ChangePassword()
        {
            Enterprise.Controls.Forms.xfrmUserCredential dlg = new Controls.Forms.xfrmUserCredential("ChangePassword");
            dlg.Personnel = Enterprise.Controls.Globals.LoggedPersonnel;
            dlg.AssignUsername(dlg.Personnel.Username);
            dlg.AssignPassword(dlg.Personnel.Password);
            dlg.ChangeCaption("Change Password for " + dlg.Personnel.FullNameWithMiddleInitial());
            dlg.UsernameFlagReadOnly(true);
            dlg.ShowDialog();
        }

        //public static bool SendTwilioSMS(string txtMessage = null, string phoneNo = null)
        //{
        //    string result = "";


        //    if (txtMessage == null || phoneNo == null)
        //    {
        //        FormHelper.InputBox("Enter message to send", "Text Message", ref txtMessage);
        //        FormHelper.InputBox("Enter target phone number", "Phone Number", ref phoneNo);
        //    }
        //    var res = SDKLib.TwilioUtils.SendSMS(txtMessage.Trim(), phoneNo.Trim());
        //    //if (result)
        //    //             {

        //    //                 if (result == string.Empty)
        //    //                     MessageBox.Show("SMS Message sent successfully");
        //    //                 else
        //    //                     MessageBox.Show(result);
        //    //             }
        //    //             else
        //    //                 MessageBox.Show("SMS Message NOT sent");


        //    //         }
        //    //         else
        //    //             MessageBox.Show("SMS Message Gateway is NOT AVAILABLE");

        //    return res;

        //}



        public static bool DetectModem()
        {
            objSMS = new lcgsmSMSLib.GSMSMS();

            //------------------------------------------------------------------------
            //If you have purchased LC SMS license, then pass the license information
            //to the below license method

            string strLicName;
            string strLicKey;
            string strLicType;

            strLicName = "McREAD";
            strLicKey = "4429334030433";
            strLicType = "ADVANCED-DISTRIBUTION";

            objSMS.License(strLicName, strLicKey, strLicType);


            string strDetectedModem = "";
            int i = 0;
            int Count = 1;
            bool blnfound = false;

            string[] strPorts = objSMS.GetAvailableCOMPorts();

            // btnAutoDetectModem.Text = "Scanned " + Count + " out of " + (strPorts.GetUpperBound(0)) + " ports";

            for (i = 1; i <= strPorts.GetUpperBound(0); i++)
            {
                // this.Text = "Detecting modem on  " + strPorts[i];
                Application.DoEvents();

                strDetectedModem = objSMS.DetectModem(strPorts[i], 500);
                if (!string.IsNullOrEmpty(strDetectedModem))
                {
                    blnfound = true;
                    //  if (MessageBox.Show("Modem found at " + strDetectedModem + ". " + "Is this the modem you intend to use?" + "  " + "Click No to continue searching for another modem.", "LC SMS CS DEMO", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == System.Windows.Forms.DialogResult.Yes)
                    //   {
                    //       cboPort.SelectedItem = strPorts[i];
                    break;
                    //   }

                }
                Count = Count + 1;
                // btnAutoDetectModem.Text = "Scanned " + Count + " out of " + (strPorts.GetUpperBound(0)) + " ports";
            }

            return blnfound;
        }

        #endregion "System"
    }


}
