using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Linq;
using System.Text;
using DevExpress.Xpo;
using DevExpress.Xpo.DB;
using Enterprise.Types.GeneratedTypes.XPO;
using Enterprise.Types.Generated.XPO.Coop;
using McREAD.Utilities;
using System.Windows.Forms;
using DevExpress.XtraSplashScreen;
using Enterprise.Controls.Helpers;
using DevExpress.BarCodes;
using DevExpress.Spreadsheet;

namespace Enterprise.Controls
{
    public partial class DataImportControl : UserControl
    {
        public delegate void OnProgressBarRequestInitEventHandler(object sender, ProgressBarEventArgs e);

        public event OnProgressBarRequestInitEventHandler OnProgressBarRequestInitEvent;

        private ProgressBarEventArgs arg = null;
        protected virtual void RaiseOnProgressBarRequestInitEvent()
        {
            if (OnProgressBarRequestInitEvent != null)
            {
                OnProgressBarRequestInitEvent(this, arg);
            }
        }


        public delegate void OnProgressBarRequestUpdateEventHandler(object sender, EventArgs e);

        public event OnProgressBarRequestUpdateEventHandler OnProgressBarRequestUpdateEvent;


        protected virtual void RaiseOnProgressBarRequestUpdateEvent()
        {
            if (OnProgressBarRequestUpdateEvent != null)
            {
                OnProgressBarRequestUpdateEvent(this, arg);
            }
        }


        public delegate void OnProgressBarRequestCloseEventHandler(object sender, EventArgs e);

        public event OnProgressBarRequestCloseEventHandler OnProgressBarRequestCloseEvent;


        protected virtual void RaiseOnProgressBarRequestCloseEvent()
        {
            if (OnProgressBarRequestCloseEvent != null)
            {
                OnProgressBarRequestCloseEvent(this, arg);
            }
        }


        public DataImportControl()
        {
            InitializeComponent();
        }

        public void ImportChartOfAccountList()
        {
            OpenFileDialog CSVFileDialog = McREAD.Utilities.VBFunctions.OpenFile("Import from Excel file", "Excel Files|*.xls?");
            string sheetName = "Sheet1";
            //ExcelQueryFactory excelFile;
            if (CSVFileDialog.FileName != "")
            {
                string pathToExcelFile = @CSVFileDialog.FileName;
                var excelData = new ExcelData(pathToExcelFile);
                DataRow fieldName = null;
                var ChartOfAccounts = excelData.getData(out fieldName, sheet: sheetName, firstRowIsColumnNames: true);

                var items = from a in ChartOfAccounts select a;
                int itemCount = items.ToList().Count;
                ChartOfAccount ChartOfAccount = null;
                // Enterprise.Types.Generated.XPO.Enterprise.AccountFamily family = null;
                //Enterprise.Types.Generated.XPO.Enterprise.AccountClass accountClass = null;
                //Province province = null;
                //Enterprise.Types.Generated.XPO.Enterprise.PoliticalRegion region = null;
                //XPCollection warehouses = Warehouse.GetAllWarehouses();

                SplashScreenManager.ShowForm(typeof(Enterprise.Controls.Forms.WaitForm1));
                SplashScreenManager.Default.SendCommand(Enterprise.Controls.Forms.WaitForm1.WaitFormCommand.SetTypeToLine, null);
                SplashScreenManager.Default.SetWaitFormCaption("Importing ChartOfAccount list.. ");

                foreach (var item in items)
                {
                    try
                    {
                        //test if row 0 is fieldname
                        if (Convert.ToString(fieldName[0]) != Convert.ToString(item[0]))
                        {
                            ChartOfAccount = new ChartOfAccount();

                            for (int i = 0; i < fieldName.ItemArray.Length; i++)
                            {
                                string fieldname = Convert.ToString(fieldName[i]);
                                var value = item[i];
                                switch (fieldname.ToLower())
                                {
                                    case "accountname":
                                        if (!Convert.IsDBNull(value))
                                        {
                                            ChartOfAccount.AccountName = Convert.ToString(value);
                                        }
                                        break;

                                    case "accountfamilyname":
                                        if (!Convert.IsDBNull(value))
                                        {
                                            ChartOfAccount.AccountFamilyName = Enterprise.Types.GeneratedTypes.XPO.AccountFamily.AddIfNotExist(Convert.ToString(value)).AccountFamilyName;

                                            //if (family != null)
                                            //{
                                            //    family..ProvinceID = province.ProvinceID;
                                            //    family.Save();
                                            //}
                                        }
                                        break;
                                    case "accountclassname":
                                        if (!Convert.IsDBNull(value))
                                        {
                                            ChartOfAccount.AccountClassName = Enterprise.Types.GeneratedTypes.XPO.AccountClass.AddIfNotExist(Convert.ToString(value)).AccountClassName;
                                            //if (province != null)
                                            //{
                                            //    province.RegionID = region.RegionID;
                                            //    province.Save();
                                            //}
                                        }
                                        break;
                                        //case "name":
                                        //    if (!Convert.IsDBNull(value))
                                        //    {

                                        //        ChartOfAccount.ChartOfAccountName = Convert.ToString(value);
                                        //        SplashScreenManager.Default.SetWaitFormDescription(i.ToString() +" - "+ ChartOfAccount.ChartOfAccountName);

                                        //    }
                                        //    break;
                                        //case "urban_rural":
                                        //    if (!Convert.IsDBNull(value))
                                        //        ChartOfAccount.ChartOfAccountClassification = Convert.ToString(value);
                                        //    break;
                                }

                            }

                            ChartOfAccount.Save();


                            Application.DoEvents();

                        }
                    }
                    catch (Exception err)
                    {
                        Enterprise.Controls.Globals.LogError(err);
                        // MessageBox.Show(err.Message);
                        // SplashScreenManager.CloseForm(false);
                        continue;
                    }
                }
                SplashScreenManager.CloseForm(false);

            }
        }

        public void ImportMembers()
        {
            OpenFileDialog CSVFileDialog = McREAD.Utilities.VBFunctions.OpenFile("Import from Excel file", "Excel Files|*.xls?");
            string sheetName = "Sheet1";
            //ExcelQueryFactory excelFile;
            if (CSVFileDialog.FileName != "")
            {
                string pathToExcelFile = @CSVFileDialog.FileName;
                var excelData = new ExcelData(pathToExcelFile);
                DataRow fieldName = null;
                var membersList = excelData.getData(out fieldName, sheet: sheetName, firstRowIsColumnNames: true);
                int remarksLength = (int)McREAD.Utilities.Database.CFunctions.GetMaxColumnLength("Member", "Remarks", sqlConn: Globals.DefaultSqlConnection);
                int address1Length = (int)McREAD.Utilities.Database.CFunctions.GetMaxColumnLength("ContactInfo", "Address1", sqlConn: Globals.DefaultSqlConnection);
                var items = from a in membersList select a;
                int itemCount = items.ToList().Count;
                InitProgressBar(itemCount);

                Member member = null;
                ContactInfo contactInfo = null;

                //this.progressBarControl1.InitProgressBarControl((int)ite
                //     ms.Count)
                SplashScreenManager.ShowForm(typeof(Enterprise.Controls.Forms.WaitForm1));
                SplashScreenManager.Default.SendCommand(Enterprise.Controls.Forms.WaitForm1.WaitFormCommand.SetTypeToLine, null);
                SplashScreenManager.Default.SetWaitFormCaption("Importing suppliers... ");
                //SplashScreenManager.Default.SetWaitFormDescription("Transferring enrollment template ...");
                foreach (var item in items)
                {
                    //test if row 0 is fieldname
                    if (Convert.ToString(fieldName[0]) != Convert.ToString(item[0]))
                    {

                        member = new Member();

                        for (int i = 0; i < fieldName.ItemArray.Length; i++)
                        {
                            string fieldname = Convert.ToString(fieldName[i]);
                            var value = item[i];
                            switch (fieldname.ToLower())
                            {
                                case "membername":
                                    if (!Convert.IsDBNull(value))
                                    {
                                        member.MemberName = Convert.ToString(value);
                                        SplashScreenManager.Default.SetWaitFormDescription(member.MemberName);
                                        RaiseOnProgressBarRequestUpdateEvent();

                                    }
                                    break;
                                case "shortname":
                                    if (!Convert.IsDBNull(value))
                                    {
                                        member.ShortName = Convert.ToString(value);
                                    }
                                    break;
                                case "membercode":
                                    if (!Convert.IsDBNull(value))
                                    {
                                        member.MemberCode = Convert.ToString(value);
                                    }
                                    break;
                                case "contactperson":
                                    if (!Convert.IsDBNull(value))
                                    {
                                        member.ContactPerson = Convert.ToString(value);
                                    }
                                    break;
                                case "contactpersonpositiontitle":
                                    if (!Convert.IsDBNull(value))
                                    {
                                        member.ContactTitle = Convert.ToString(value);
                                    }
                                    break;
                                case "address1":
                                    if (!Convert.IsDBNull(value))
                                    {
                                        if (contactInfo == null)
                                            contactInfo = new ContactInfo();

                                        contactInfo.Address1 = Convert.ToString(value);
                                    }
                                    break;
                                case "address2":
                                    if (!Convert.IsDBNull(value))
                                    {
                                        if (contactInfo == null)
                                            contactInfo = new ContactInfo();

                                        contactInfo.Address2 = Convert.ToString(value);
                                    }
                                    break;

                                case "phone":
                                    if (!Convert.IsDBNull(value))
                                    {
                                        if (contactInfo == null)
                                            contactInfo = new ContactInfo();

                                        contactInfo.Phone = Convert.ToString(value).Trim();
                                    }
                                    break;
                                case "fax":
                                    if (!Convert.IsDBNull(value))
                                    {
                                        if (contactInfo == null)
                                            contactInfo = new ContactInfo();

                                        contactInfo.Fax = Convert.ToString(value);
                                    }
                                    break;
                                case "emailaddress":
                                    if (!Convert.IsDBNull(value))
                                    {
                                        if (contactInfo == null)
                                            contactInfo = new ContactInfo();

                                        contactInfo.Email = Convert.ToString(value);
                                    }
                                    break;
                                case "remarks":
                                    if (!Convert.IsDBNull(value))
                                    {
                                        var remarks = Convert.ToString(value).Trim();
                                        member.Remarks = remarks.Substring(0, (Math.Min(remarks.Length, remarksLength)));

                                    }
                                    break;

                                case "tin":
                                    if (!Convert.IsDBNull(value))
                                    {
                                        member.TIN = Convert.ToString(value);
                                    }
                                    break;
                                case "class":
                                    if (!Convert.IsDBNull(value))
                                    {
                                        member.MemberClass = Convert.ToString(value);
                                    }
                                    break;
                                case "type":
                                    if (!Convert.IsDBNull(value))
                                    {
                                        member.MemberType = Convert.ToChar(value);
                                    }
                                    break;
                            }
                        }
                        if (member.MemberName != null)
                            if (!Member.HasDuplicate(member.MemberName))
                            {
                                if (contactInfo != null)
                                {
                                    contactInfo.Save();
                                    member.ContactInfoId = contactInfo.ContactInfoId;
                                }
                                member.CompanyId = Globals.DefaultCompany.CompanyId;
                                member.BranchId = Globals.DefaultBranch.BranchId;
                                member.IsActive = true;
                                member.Save();
                                if (contactInfo != null)
                                {
                                    contactInfo.MemberId = member.MemberId;
                                    contactInfo.Save();

                                }
                            }
                        contactInfo = null;
                        member = null;
                    }
                }
                SplashScreenManager.CloseForm(false);
                RaiseOnProgressBarRequestCloseEvent();

            }

        }

        public void ImportStockDataDefinition()
        {
            OpenFileDialog CSVFileDialog = McREAD.Utilities.VBFunctions.OpenFile("Import from Excel file", "Excel Files|*.xls?");
            string sheetName = "Sheet1";
            //ExcelQueryFactory excelFile;

            Session session = new Session();
            if (CSVFileDialog.FileName != "")
            {
                string pathToExcelFile = @CSVFileDialog.FileName;
                var excelData = new ExcelData(pathToExcelFile);
                DataRow fieldName = null;
                var stockItems = excelData.getData(out fieldName, sheet: sheetName, firstRowIsColumnNames: true);

                var items = from a in stockItems select a;
                var itemsA = from a in stockItems select a;
                int itemCount = items.ToList().Count;
                InitProgressBar(itemCount);
                Stock stockItem = null;
                XPCollection warehouses = Warehouse.GetAllWarehouses();

                SplashScreenManager.ShowForm(typeof(Enterprise.Controls.Forms.WaitForm1));
                SplashScreenManager.Default.SendCommand(Enterprise.Controls.Forms.WaitForm1.WaitFormCommand.SetTypeToLine, null);
                SplashScreenManager.Default.SetWaitFormCaption("Importing Stock Definition.. ");

                Enterprise.Controls.Globals.DefaultDatabaseConnectionProvider.ExplicitBeginTransaction();
                Enterprise.Controls.Globals.ExplicitTransactionIsInProgress = true;
                try
                {

                    foreach (var item in items)
                    {
                        //try
                        //{
                        stockItem = null;
                        bool IsAlreadyInDB = false;
                        if (Convert.ToString(fieldName[0]) != Convert.ToString(item[0]))
                        {
                            for (int i = 0; i < fieldName.ItemArray.Length; i++)
                            {
                                string fieldname = Convert.ToString(fieldName[i]);
                                var value = item[i];
                                switch (fieldname.ToLower())
                                {
                                    //case "stockid":
                                    //    stockItem = Stock.GetByStockId(Convert.ToInt32(value));
                                    //    if (stockItem != null)
                                    //        IsAlreadyInDB = true;
                                    //    break;
                                    case "partnumber":
                                        stockItem = Stock.GetByPartNumber(Convert.ToString(value));
                                        if (stockItem != null)
                                            IsAlreadyInDB = true;
                                        break;
                                }
                            }
                        }

                        if (stockItem == null)
                            stockItem = new Stock(session);

                        decimal retailPrice = 0;
                        bool hasDuplicate = false;
                        Stock stock = null;
                        decimal unitCost = 0;
                        decimal onHand = 0;
                        decimal? lastPurchaseCost = null;
                        decimal? averageCost = null;

                        //test if row 0 is fieldname
                        if (Convert.ToString(fieldName[0]) != Convert.ToString(item[0]))
                        {
                            string itemcode = "";
                            for (int i = 0; i < fieldName.ItemArray.Length; i++)
                            {
                                string fieldname = Convert.ToString(fieldName[i]);
                                var value = item[i];
                                switch (fieldname.ToLower())
                                {
                                    case "familyname":
                                        if (!Convert.IsDBNull(value))
                                            stockItem.StockFamilyId = StockFamily.AddIfNotExist(Convert.ToString(value).Trim(), session).StockFamilyID;
                                        break;
                                    case "classname":
                                        if (!Convert.IsDBNull(value))
                                        {
                                            StockClass cls = new StockClass(session);
                                            stockItem.StockClassId = cls.AddIfNotExist(Convert.ToString(value).Trim()).StockClassId;
                                        }
                                        break;
                                    case "categoryname":
                                        if (!Convert.IsDBNull(value))
                                        {
                                            StockCategory cat = new StockCategory(session);
                                            stockItem.StockCategoryId = cat.AddIfNotExist(Convert.ToString(value).Trim()).StockCategoryId;
                                        }
                                        break;
                                    case "brandname":
                                        if (!Convert.IsDBNull(value))
                                            stockItem.StockBrandId = Brand.AddIfNotExist(Convert.ToString(value).Trim()).BrandId;
                                        break;
                                    case "unitofmeasure":
                                        if (!Convert.IsDBNull(value))
                                        {
                                            MeasurementUnit UoM = MeasurementUnit.AddIfNotExist(Convert.ToString(value).Trim());
                                            stockItem.UnitOfMeasure = UoM.UnitOfMeasure;
                                            stockItem.PackageId = UoM.PackageId;
                                        }

                                        // stockItem.UnitOfMeasure = MeasurementUnit.AddIfNotExist(Convert.ToString(value).Trim()).UnitOfMeasure;
                                        break;
                                    case "uom":
                                        if (!Convert.IsDBNull(value))
                                        {
                                            MeasurementUnit UoM = MeasurementUnit.AddIfNotExist(Convert.ToString(value).Trim());
                                            stockItem.UnitOfMeasure = UoM.UnitOfMeasure;
                                            stockItem.PackageId = UoM.PackageId;
                                        }
                                        break;
                                    case "specs":
                                        if (!Convert.IsDBNull(value))
                                            stockItem.Specs = Convert.ToString(value).Trim();
                                        break;
                                    case "description":
                                        stockItem.Description = Convert.ToString(value).Trim();
                                        SplashScreenManager.Default.SetWaitFormDescription(stockItem.Description);
                                        RaiseOnProgressBarRequestUpdateEvent();
                                        break;
                                    case "shortdescription":
                                        stockItem.ShortDescription = Convert.ToString(value).Trim();
                                        //SplashScreenManager.Default.SetWaitFormDescription(stockItem.Description);
                                        break;
                                    case "unitprice":
                                        if (!Convert.IsDBNull(value))
                                            retailPrice = Convert.ToDecimal(value);
                                        break;
                                    case "unitcost":
                                        if (!Convert.IsDBNull(value))
                                            unitCost = Convert.ToDecimal(value);
                                        break;
                                    case "averagecost":
                                        if (!Convert.IsDBNull(value))
                                            averageCost = Convert.ToDecimal(value);
                                        break;
                                    case "lastpurchasecost":
                                        if (!Convert.IsDBNull(value))
                                            lastPurchaseCost = Convert.ToDecimal(value);
                                        break;
                                    case "qtyonhand":
                                        if (!Convert.IsDBNull(value))
                                            onHand = Convert.ToDecimal(value);
                                        break;
                                    case "stockcode":
                                        if (!Convert.IsDBNull(value))
                                        {
                                            stock = Stock.GetByStockCode(Convert.ToString(value).Trim());
                                            if (stock == null)
                                                stockItem.StockCode = Convert.ToString(value);
                                            else
                                                hasDuplicate = true;
                                        }
                                        break;

                                    case "barcode":
                                        if (!Convert.IsDBNull(value))
                                        {
                                            string barcode = Convert.ToString(value.ToString().Trim().GetNumberPart());

                                            stock = Stock.GetByBarCode(Convert.ToString(barcode));

                                            if (stock == null)
                                                stockItem.Barcode = Convert.ToString(value.ToString().Trim().GetNumberPart());
                                            else
                                                hasDuplicate = true;
                                        }
                                        break;
                                    case "partnumber":
                                        if (!Convert.IsDBNull(value))
                                            stockItem.PartNumber = Convert.ToString(value).Trim();
                                        break;
                                    case "itemcode":
                                        if (!Convert.IsDBNull(value))
                                        {
                                            char chr = Convert.ToChar(value.ToString().Trim().Substring(0, 1));
                                            if (char.IsDigit(chr))
                                                itemcode = Convert.ToString(value).Trim();
                                        }
                                        break;
                                    case "isserialized":
                                        if (!Convert.IsDBNull(value))
                                            stockItem.IsItemTracked = Convert.ToBoolean(value);
                                        break;
                                }
                            }
                            if (Globals.CompanyAccountSetup != null)
                            {
                                stockItem.ARSalesAccountId = Globals.CompanyAccountSetup.AccountsReceivableTradeId;
                                stockItem.CostOfSalesAccountId = Globals.CompanyAccountSetup.CostOfGoodsSoldId;
                                stockItem.SalesAccountId = Globals.CompanyAccountSetup.SalesOfStockId;
                                stockItem.InventoryAccountId = Globals.CompanyAccountSetup.MerchandiseInventoryId;
                            }
                            stockItem.CostingMethod = "Average";
                            if (stockItem.UnitOfMeasure != null && stockItem.Description != null && stockItem.PartNumber == null)
                            {
                                int? stockId = null;
                                if (IsAlreadyInDB || (!hasDuplicate && !Stock.HasDuplicate(stockItem.Description, stockItem.UnitOfMeasure, out stockId)))
                                {
                                    stockItem.IsActive = true;
                                    stockItem.IsForSale = true;
                                    stockItem.Save();

                                    foreach (Warehouse warehouse in warehouses)
                                    {
                                        InitInventory(stockItem, warehouse.WarehouseID, retailPrice: retailPrice, unitCost: unitCost, OnHand: onHand, itemCode: stockItem.StockCode, averageCost: averageCost, lastPurchaseCost: lastPurchaseCost, barcode: stockItem.Barcode, session: session);
                                    }
                                }
                                else
                                {
                                    if (hasDuplicate && stock != null)
                                        stockId = stock.StockId;

                                    if (stockId != null)
                                    {
                                        stockItem = Stock.GetByStockId((int)stockId);
                                        if (stockItem != null)
                                        {
                                            // stockItem.IsActive = true;
                                            //  stockItem.IsForSale = true;
                                            //  stockItem.Save();

                                            foreach (Warehouse warehouse in warehouses)
                                            {
                                                InitInventory(stockItem, warehouse.WarehouseID, retailPrice: retailPrice, unitCost: unitCost, OnHand: onHand, itemCode: stockItem.StockCode, barcode: stockItem.Barcode, averageCost: averageCost, lastPurchaseCost: lastPurchaseCost);
                                            }
                                        }
                                    }
                                }
                            }
                            if (stockItem.UnitOfMeasure != null && stockItem.Description != null && stockItem.PartNumber != null)
                            {
                                int? stockId = null;
                                if (IsAlreadyInDB || (!hasDuplicate && !Stock.HasDuplicate("PartNumber", stockItem.PartNumber.ToString(), stockItem.UnitOfMeasure, out stockId)))
                                {
                                    stockItem.IsActive = true;
                                    stockItem.IsForSale = true;
                                    stockItem.Save();

                                    foreach (Warehouse warehouse in warehouses)
                                    {
                                        InitInventory(stockItem, warehouse.WarehouseID, retailPrice: retailPrice, unitCost: unitCost, OnHand: onHand, itemCode: stockItem.StockCode, averageCost: averageCost, lastPurchaseCost: lastPurchaseCost, barcode: stockItem.Barcode, session: session);
                                    }
                                }
                                else
                                {
                                    if (hasDuplicate && stock != null)
                                        stockId = stock.StockId;

                                    if (stockId != null)
                                    {
                                        stockItem = Stock.GetByStockId((int)stockId);
                                        if (stockItem != null)
                                        {
                                            // stockItem.IsActive = true;
                                            //  stockItem.IsForSale = true;
                                            //  stockItem.Save();

                                            foreach (Warehouse warehouse in warehouses)
                                            {
                                                InitInventory(stockItem, warehouse.WarehouseID, retailPrice: retailPrice, unitCost: unitCost, OnHand: onHand, itemCode: stockItem.StockCode, barcode: stockItem.Barcode, averageCost: averageCost, lastPurchaseCost: lastPurchaseCost);
                                            }
                                        }
                                    }
                                }
                            }

                        }
                        //}
                        //catch (Exception err)
                        //{
                        //    Enterprise.Controls.Globals.LogError(err);
                        //    MessageBox.Show(err.Message);
                        //    // SplashScreenManager.CloseForm(false);
                        //    continue;
                        //}
                        Application.DoEvents();
                    }


                    Enterprise.Controls.Globals.DefaultDatabaseConnectionProvider.ExplicitCommitTransaction();
                    Enterprise.Controls.Globals.ExplicitTransactionIsInProgress = false;
                }
                catch (Exception err)
                {
                    Enterprise.Controls.Globals.DefaultDatabaseConnectionProvider.ExplicitRollbackTransaction();
                    Enterprise.Controls.Globals.ExplicitTransactionIsInProgress = false;
                    Enterprise.Controls.Globals.LogError(err);

                    MessageBox.Show(err.Message);
                }
                finally
                {
                    SplashScreenManager.CloseForm(false);
                    RaiseOnProgressBarRequestCloseEvent();

                }

            }

        }

        public void ImportStockDefinition(int startRow = 1, int endRow = 0)
        {
            Stock stockItem = null;
            XPCollection warehouses = Warehouse.GetAllWarehouses();
            Session session = new Session();

            OpenFileDialog CSVFileDialog = McREAD.Utilities.VBFunctions.OpenFile("Import from Excel file", "Excel Files|*.xls?");
            string sheetName = "Sheet1";
            //ExcelQueryFactory excelFile;
            if (CSVFileDialog.FileName != "")
            {
                string pathToExcelFile = @CSVFileDialog.FileName;
                var excelData = new ExcelData(pathToExcelFile);
                Row fieldName = null;
                int rowCount = 0;
                int columnCount = 0;
                DevExpress.Spreadsheet.Worksheet items = excelData.GetData(out fieldName, sheet: sheetName);
                fieldName = items.Rows[0];
                //items.Rows[0].Delete();
                CellRange range = items.GetUsedRange();
                rowCount = range.RowCount;
                columnCount = range.ColumnCount;
                // var items = from a in StockList select a;
                //int itemCount = 

                if (endRow > 0)
                    rowCount = endRow - startRow;
                else
                    endRow = rowCount;
                InitProgressBar(rowCount);

                Stock Stock = null;
               // ContactInfo contactInfo = null;
                //double begBal = 0;
                //Controls.xctlAREntry xctlAREntry1 = new xctlAREntry();
                //xctlAREntry1.LoadRef();

                SplashScreenManager.ShowForm(typeof(Enterprise.Controls.Forms.WaitForm1));
                SplashScreenManager.Default.SendCommand(Enterprise.Controls.Forms.WaitForm1.WaitFormCommand.SetTypeToLine, null);
                SplashScreenManager.Default.SetWaitFormCaption("Importing Stocks... ");

                Enterprise.Controls.Globals.DefaultDatabaseConnectionProvider.ExplicitBeginTransaction();
                Enterprise.Controls.Globals.ExplicitTransactionIsInProgress = true;
                try
                {
                    for (int i = startRow; i < endRow; i++)
                    {
                        bool isRowEmpty = true;
                        stockItem = null;
                        bool IsAlreadyInDB = false;
                        Row item = items.Rows[i];

                        if (!item.Equals(fieldName))
                        {
                            Stock = new Stock();

                            if (stockItem == null)
                                stockItem = new Stock(session);

                            decimal retailPrice = 0;
                            bool hasDuplicate = false;
                            Stock stock = null;
                            decimal unitCost = 0;
                            decimal onHand = 0;
                            decimal? lastPurchaseCost = null;
                            decimal? averageCost = null;
                            string itemcode = "";

                            for (int x = 0; x < columnCount; x++)
                            {
                                string fieldname = Convert.ToString(((Cell)fieldName[x]).Value);
                                var value = ((Cell)item[x]).Value;
                                switch (fieldname.ToLower())
                                {
                                    case "familyname":
                                        if (!Convert.IsDBNull(value))
                                            stockItem.StockFamilyId = StockFamily.AddIfNotExist(Convert.ToString(value).Trim(), session).StockFamilyID;
                                        break;
                                    case "classname":
                                        if (!Convert.IsDBNull(value))
                                        {
                                            StockClass cls = new StockClass(session);
                                            stockItem.StockClassId = cls.AddIfNotExist(Convert.ToString(value).Trim()).StockClassId;
                                        }
                                        break;
                                    case "categoryname":
                                        if (!Convert.IsDBNull(value))
                                        {
                                            StockCategory cat = new StockCategory(session);
                                            stockItem.StockCategoryId = cat.AddIfNotExist(Convert.ToString(value).Trim()).StockCategoryId;
                                        }
                                        break;
                                    case "brandname":
                                        if (!Convert.IsDBNull(value))
                                            stockItem.StockBrandId = Brand.AddIfNotExist(Convert.ToString(value).Trim()).BrandId;
                                        break;
                                    case "unitofmeasure":
                                        if (!Convert.IsDBNull(value))
                                        {
                                            MeasurementUnit UoM = MeasurementUnit.AddIfNotExist(Convert.ToString(value).Trim());
                                            stockItem.UnitOfMeasure = UoM.UnitOfMeasure;
                                            stockItem.PackageId = UoM.PackageId;
                                        }

                                        // stockItem.UnitOfMeasure = MeasurementUnit.AddIfNotExist(Convert.ToString(value).Trim()).UnitOfMeasure;
                                        break;
                                    case "uom":
                                        if (!Convert.IsDBNull(value))
                                        {
                                            MeasurementUnit UoM = MeasurementUnit.AddIfNotExist(Convert.ToString(value).Trim());
                                            stockItem.UnitOfMeasure = UoM.UnitOfMeasure;
                                            stockItem.PackageId = UoM.PackageId;
                                        }
                                        break;
                                    case "specs":
                                        if (!Convert.IsDBNull(value))
                                            stockItem.Specs = Convert.ToString(value).Trim();
                                        break;
                                    case "description":
                                        stockItem.Description = Convert.ToString(value).Trim();
                                        SplashScreenManager.Default.SetWaitFormDescription(stockItem.Description);
                                        RaiseOnProgressBarRequestUpdateEvent();
                                        break;
                                    case "shortdescription":
                                        stockItem.ShortDescription = Convert.ToString(value).Trim();
                                        //SplashScreenManager.Default.SetWaitFormDescription(stockItem.Description);
                                        break;
                                    case "unitprice":
                                        if (!Convert.IsDBNull(value))
                                            retailPrice = Convert.ToDecimal(value.ToObject());
                                        break;
                                    case "unitcost":
                                        if (!Convert.IsDBNull(value))
                                            unitCost = Convert.ToDecimal(value.ToObject());
                                        break;
                                    case "averagecost":
                                        if (!Convert.IsDBNull(value))
                                            averageCost = Convert.ToDecimal(value);
                                        break;
                                    case "lastpurchasecost":
                                        if (!Convert.IsDBNull(value))
                                            lastPurchaseCost = Convert.ToDecimal(value);
                                        break;
                                    case "qtyonhand":
                                        if (!Convert.IsDBNull(value))
                                            onHand = Convert.ToDecimal(value);
                                        break;
                                    case "stockcode":
                                        if (!Convert.IsDBNull(value))
                                        {
                                            stock = Stock.GetByStockCode(Convert.ToString(value.ToObject()).Trim());
                                            if (stock == null)
                                                stockItem.StockCode = Convert.ToString(value.ToObject());
                                            else
                                                hasDuplicate = true;
                                        }
                                        break;

                                    case "barcode":
                                        if (!Convert.IsDBNull(value))
                                        {
                                            string barcode = Convert.ToString(value.ToString().Trim().GetNumberPart());

                                            stock = Stock.GetByBarCode(Convert.ToString(barcode));

                                            if (stock == null)
                                                stockItem.Barcode = Convert.ToString(value.ToObject().ToString().Trim().GetNumberPart());
                                            else
                                                hasDuplicate = true;
                                        }
                                        break;
                                    case "partnumber":
                                        {
                                            if (!Convert.IsDBNull(value))
                                            {
                                                stockItem.PartNumber = Convert.ToString(value.ToObject()).Trim();
                                                stock = Stock.GetByPartNumber(stockItem.PartNumber);
                                                if (stock != null)
                                                    hasDuplicate = true;
                                            }
                                        }
                                        break;
                                    case "itemcode":
                                        if (!Convert.IsDBNull(value))
                                        {
                                            char chr = Convert.ToChar(value.ToString().Trim().Substring(0, 1));
                                            if (char.IsDigit(chr))
                                                itemcode = Convert.ToString(value.ToObject()).Trim();
                                        }
                                        break;
                                    case "isserialized":
                                        if (!Convert.IsDBNull(value))
                                            stockItem.IsItemTracked = Convert.ToBoolean(value);
                                        break;
                                }


                            }

                            if (Globals.CompanyAccountSetup != null)
                            {
                                stockItem.ARSalesAccountId = Globals.CompanyAccountSetup.AccountsReceivableTradeId;
                                stockItem.CostOfSalesAccountId = Globals.CompanyAccountSetup.CostOfGoodsSoldId;
                                stockItem.SalesAccountId = Globals.CompanyAccountSetup.SalesOfStockId;
                                stockItem.InventoryAccountId = Globals.CompanyAccountSetup.MerchandiseInventoryId;
                            }
                            stockItem.CostingMethod = "Average";
                            if (stockItem.UnitOfMeasure != null && stockItem.Description != null && stockItem.PartNumber==null)
                            {
                                int? stockId = null;
                                if (IsAlreadyInDB || (!hasDuplicate && !Stock.HasDuplicate(stockItem.Description, stockItem.UnitOfMeasure, out stockId)))
                                {
                                    stockItem.IsActive = true;
                                    stockItem.IsForSale = true;
                                    stockItem.Save();

                                    foreach (Warehouse warehouse in warehouses)
                                    {
                                        InitInventory(stockItem, warehouse.WarehouseID, retailPrice: retailPrice, unitCost: unitCost, OnHand: onHand, itemCode: stockItem.StockCode, averageCost: averageCost, lastPurchaseCost: lastPurchaseCost, barcode: stockItem.Barcode, session: session);
                                    }
                                }
                                else
                                {
                                    if (hasDuplicate && stock != null)
                                        stockId = stock.StockId;

                                    if (stockId != null)
                                    {
                                        stockItem = Stock.GetByStockId((int)stockId);
                                        if (stockItem != null)
                                        {
                                            // stockItem.IsActive = true;
                                            //  stockItem.IsForSale = true;
                                            //  stockItem.Save();

                                            foreach (Warehouse warehouse in warehouses)
                                            {
                                                InitInventory(stockItem, warehouse.WarehouseID, retailPrice: retailPrice, unitCost: unitCost, OnHand: onHand, itemCode: stockItem.StockCode, barcode: stockItem.Barcode, averageCost: averageCost, lastPurchaseCost: lastPurchaseCost);
                                            }
                                        }
                                    }
                                }
                            }
                            if (stockItem.UnitOfMeasure != null && stockItem.Description != null && stockItem.PartNumber != null)
                            {
                                int? stockId = null;
                                if (IsAlreadyInDB || (!hasDuplicate && !Stock.HasDuplicate("PartNumber", stockItem.PartNumber.ToString(), stockItem.UnitOfMeasure, out stockId)))
                                {
                                    stockItem.IsActive = true;
                                    stockItem.IsForSale = true;
                                    stockItem.Save();

                                    foreach (Warehouse warehouse in warehouses)
                                    {
                                        InitInventory(stockItem, warehouse.WarehouseID, retailPrice: retailPrice, unitCost: unitCost, OnHand: onHand, itemCode: stockItem.StockCode, averageCost: averageCost, lastPurchaseCost: lastPurchaseCost, barcode: stockItem.Barcode, session: session);
                                    }
                                }
                                else
                                {
                                    if (hasDuplicate && stock != null)
                                        stockId = stock.StockId;

                                    if (stockId != null)
                                    {
                                        stockItem = Stock.GetByStockId((int)stockId);
                                        if (stockItem != null)
                                        {
                                            // stockItem.IsActive = true;
                                            //  stockItem.IsForSale = true;
                                            //  stockItem.Save();

                                            foreach (Warehouse warehouse in warehouses)
                                            {
                                                InitInventory(stockItem, warehouse.WarehouseID, retailPrice: retailPrice, unitCost: unitCost, OnHand: onHand, itemCode: stockItem.StockCode, barcode: stockItem.Barcode, averageCost: averageCost, lastPurchaseCost: lastPurchaseCost);
                                            }
                                        }
                                    }
                                }
                            }




                        }

                        RaiseOnProgressBarRequestUpdateEvent();

                    }

                    Enterprise.Controls.Globals.DefaultDatabaseConnectionProvider.ExplicitCommitTransaction();
                    Enterprise.Controls.Globals.ExplicitTransactionIsInProgress = false;
                }
                catch (Exception err)
                {
                    Enterprise.Controls.Globals.DefaultDatabaseConnectionProvider.ExplicitRollbackTransaction();
                    Enterprise.Controls.Globals.ExplicitTransactionIsInProgress = false;
                    Enterprise.Controls.Globals.LogError(err);

                    MessageBox.Show("TRANSACTION ABORTED: " + err.Message);
                }





                SplashScreenManager.CloseForm(false);
                RaiseOnProgressBarRequestCloseEvent();



            }


        }


        public void ImportStockDataDefinitionFromView()
        {
            //OpenFileDialog CSVFileDialog = McREAD.Utilities.VBFunctions.OpenFile("Import from Excel file", "Excel Files|*.xls?");
            //string sheetName = "Sheet1";
            //ExcelQueryFactory excelFile;
            XPDataView productsView = new XPDataView();
            Session session = new Session();
            McREAD.Utilities.Database.CFunctions.PopulateProperties(productsView, McREAD.Utilities.Database.CFunctions.GetViewSchema("KIS_ProductsView", sqlConn: Enterprise.Controls.Globals.DefaultSqlConnection));
            string strSQL = "SELECT " + McREAD.Utilities.MoreFunctions.GetFields(productsView) + " FROM KIS_ProductsView ORDER by stockcode ";
            //if (WhereClause != null)
            //    strSQL += " WHERE " + WhereClause;

            productsView.LoadData(new Session().ExecuteQuery(strSQL));

            //if (CSVFileDialog.FileName != "")
            //{
            //    string pathToExcelFile = @CSVFileDialog.FileName;
            //    var excelData = new ExcelData(pathToExcelFile);
            // DataRow fieldName = null;
            //  var stockItems = excelData.getData(out fieldName, sheet: sheetName, firstRowIsColumnNames: true);

            // var items = from a in stockItems select a;
            int itemCount = productsView.Count;
            InitProgressBar(itemCount);
            Stock stockItem = null;
            XPCollection warehouses = Warehouse.GetAllWarehouses();

            SplashScreenManager.ShowForm(typeof(Enterprise.Controls.Forms.WaitForm1));
            SplashScreenManager.Default.SendCommand(Enterprise.Controls.Forms.WaitForm1.WaitFormCommand.SetTypeToLine, null);
            SplashScreenManager.Default.SetWaitFormCaption("Importing Stock Definition.. ");

            foreach (DataViewRecord item in productsView)
            {
                try
                {
                    stockItem = new Stock(session);
                    decimal retailPrice = 0;
                    bool hasDuplicate = false;
                    Stock stock = null;
                    decimal unitCost = 0;
                    decimal onHand = 0;
                    decimal? lastPurchaseCost = null;
                    decimal? averageCost = null;

                    if (!Convert.IsDBNull(item["familyname"]))
                        stockItem.StockFamilyId = StockFamily.AddIfNotExist(Convert.ToString(item["familyname"]).Trim(), session).StockFamilyID;
                    if (!Convert.IsDBNull(item["classname"]))
                    {
                        StockClass cls = new StockClass(session);
                        stockItem.StockClassId = cls.AddIfNotExist(Convert.ToString(item["classname"]).Trim()).StockClassId;
                    }
                    if (!Convert.IsDBNull(item["unitofmeasure"]))
                    {
                        MeasurementUnit UoM = MeasurementUnit.AddIfNotExist(Convert.ToString(item["unitofmeasure"]).Trim());
                        stockItem.UnitOfMeasure = UoM.UnitOfMeasure;
                        stockItem.PackageId = UoM.PackageId;
                    }
                    if (!Convert.IsDBNull(item["description"]))
                    {
                        stockItem.Description = Convert.ToString(item["description"]).Trim();
                        stockItem.ShortDescription = stockItem.Description;
                        SplashScreenManager.Default.SetWaitFormDescription(stockItem.Description);
                        RaiseOnProgressBarRequestUpdateEvent();
                    }
                    if (!Convert.IsDBNull(item["stockcode"]))
                    {
                        stock = Stock.GetByStockCode(Convert.ToString(item["stockcode"]).Trim());
                        if (stock == null)
                            stockItem.StockCode = Convert.ToString(item["stockcode"]);
                        else
                            hasDuplicate = true;
                    }


                    if (Globals.CompanyAccountSetup != null)
                    {
                        stockItem.ARSalesAccountId = Globals.CompanyAccountSetup.AccountsReceivableTradeId;
                        stockItem.CostOfSalesAccountId = Globals.CompanyAccountSetup.CostOfGoodsSoldId;
                        stockItem.SalesAccountId = Globals.CompanyAccountSetup.SalesOfStockId;
                        stockItem.InventoryAccountId = Globals.CompanyAccountSetup.MerchandiseInventoryId;
                    }
                    stockItem.CostingMethod = "Average";
                    if (stockItem.UnitOfMeasure != null && stockItem.Description != null)
                    {
                        int? stockId = null;
                        if (!hasDuplicate && !Stock.HasDuplicate(stockItem.Description, stockItem.UnitOfMeasure, out stockId))
                        {
                            stockItem.IsActive = true;
                            stockItem.IsForSale = true;
                            stockItem.Save();

                            foreach (Warehouse warehouse in warehouses)
                            {
                                InitInventory(stockItem, warehouse.WarehouseID, retailPrice: retailPrice, unitCost: unitCost, OnHand: onHand, itemCode: stockItem.StockCode, averageCost: averageCost, lastPurchaseCost: lastPurchaseCost, barcode: stockItem.Barcode, session: session);
                            }
                        }
                        else
                        {
                            if (hasDuplicate && stock != null)
                                stockId = stock.StockId;

                            if (stockId != null)
                            {
                                stockItem = Stock.GetByStockId((int)stockId);
                                if (stockItem != null)
                                {
                                    // stockItem.IsActive = true;
                                    //  stockItem.IsForSale = true;
                                    //  stockItem.Save();

                                    foreach (Warehouse warehouse in warehouses)
                                    {
                                        InitInventory(stockItem, warehouse.WarehouseID, retailPrice: retailPrice, unitCost: unitCost, OnHand: onHand, itemCode: stockItem.StockCode, averageCost: averageCost, lastPurchaseCost: lastPurchaseCost);
                                    }
                                }
                            }
                        }
                    }

                    //   }

                }
                catch (Exception err)
                {
                    Enterprise.Controls.Globals.LogError(err);
                    MessageBox.Show(err.Message);
                    // SplashScreenManager.CloseForm(false);
                    continue;
                }
            }
            SplashScreenManager.CloseForm(false);
            RaiseOnProgressBarRequestCloseEvent();

            // }

        }

        public void ImportProviders()
        {
            OpenFileDialog CSVFileDialog = McREAD.Utilities.VBFunctions.OpenFile("Import from Excel file", "Excel Files|*.xls?");
            string sheetName = "Sheet1";
            //ExcelQueryFactory excelFile;
            if (CSVFileDialog.FileName != "")
            {
                string pathToExcelFile = @CSVFileDialog.FileName;
                var excelData = new ExcelData(pathToExcelFile);
                DataRow fieldName = null;
                var membersList = excelData.getData(out fieldName, sheet: sheetName, firstRowIsColumnNames: true);
                int remarksLength = (int)McREAD.Utilities.Database.CFunctions.GetMaxColumnLength("Provider", "Remarks", sqlConn: Globals.DefaultSqlConnection);
                int address1Length = (int)McREAD.Utilities.Database.CFunctions.GetMaxColumnLength("ContactInfo", "Address1", sqlConn: Globals.DefaultSqlConnection);
                var items = from a in membersList select a;
                int itemCount = items.ToList().Count;
                InitProgressBar(itemCount);

                Provider provider = null;
                ContactInfo contactInfo = null;

                //this.progressBarControl1.InitProgressBarControl((int)ite
                //     ms.Count)
                SplashScreenManager.ShowForm(typeof(Enterprise.Controls.Forms.WaitForm1));
                SplashScreenManager.Default.SendCommand(Enterprise.Controls.Forms.WaitForm1.WaitFormCommand.SetTypeToLine, null);
                SplashScreenManager.Default.SetWaitFormCaption("Importing suppliers... ");
                //SplashScreenManager.Default.SetWaitFormDescription("Transferring enrollment template ...");
                foreach (var item in items)
                {
                    //test if row 0 is fieldname
                    if (Convert.ToString(fieldName[0]) != Convert.ToString(item[0]))
                    {
                        provider = new Provider();

                        for (int i = 0; i < fieldName.ItemArray.Length; i++)
                        {
                            string fieldname = Convert.ToString(fieldName[i]);
                            var value = item[i];
                            switch (fieldname.ToLower())
                            {
                                case "suppliername":
                                    if (!Convert.IsDBNull(value))
                                    {
                                        provider.ProviderName = Convert.ToString(value).Trim();
                                        SplashScreenManager.Default.SetWaitFormDescription(provider.ProviderName);
                                        RaiseOnProgressBarRequestUpdateEvent();
                                    }
                                    break;
                                case "shortname":
                                    if (!Convert.IsDBNull(value))
                                    {
                                        provider.ShortName = Convert.ToString(value).Trim();
                                    }
                                    break;
                                case "suppliercode":
                                    if (!Convert.IsDBNull(value))
                                    {
                                        provider.ProviderCode = Convert.ToString(value).Trim();
                                    }
                                    break;
                                case "contactperson":
                                    if (!Convert.IsDBNull(value))
                                    {
                                        provider.ContactPerson = Convert.ToString(value).Trim();
                                    }
                                    break;
                                case "contactpersonpositiontitle":
                                    if (!Convert.IsDBNull(value))
                                    {
                                        provider.ContactTitle = Convert.ToString(value).Trim();
                                    }
                                    break;
                                case "address1":
                                    if (!Convert.IsDBNull(value))
                                    {
                                        if (contactInfo == null)
                                            contactInfo = new ContactInfo();

                                        contactInfo.Address1 = Convert.ToString(value).Trim();
                                    }
                                    break;
                                case "address2":
                                    if (!Convert.IsDBNull(value))
                                    {
                                        if (contactInfo == null)
                                            contactInfo = new ContactInfo();

                                        contactInfo.Address2 = Convert.ToString(value).Trim();
                                    }
                                    break;

                                case "phone":
                                    if (!Convert.IsDBNull(value))
                                    {
                                        if (contactInfo == null)
                                            contactInfo = new ContactInfo();

                                        contactInfo.Phone = Convert.ToString(value).Trim();
                                    }
                                    break;
                                case "fax":
                                    if (!Convert.IsDBNull(value))
                                    {
                                        if (contactInfo == null)
                                            contactInfo = new ContactInfo();

                                        contactInfo.Fax = Convert.ToString(value).Trim();
                                    }
                                    break;
                                case "emailaddress":
                                    if (!Convert.IsDBNull(value))
                                    {
                                        if (contactInfo == null)
                                            contactInfo = new ContactInfo();

                                        contactInfo.Email = Convert.ToString(value).Trim();
                                    }
                                    break;
                                case "remarks":
                                    if (!Convert.IsDBNull(value))
                                    {
                                        var remarks = Convert.ToString(value).Trim();
                                        provider.Remarks = remarks.Substring(0, (Math.Min(remarks.Length, remarksLength)));

                                    }
                                    break;
                                case "term":
                                    if (!Convert.IsDBNull(value))
                                    {
                                        provider.Term = Convert.ToInt32(value);
                                    }
                                    break;
                                case "tin":
                                    if (!Convert.IsDBNull(value))
                                    {
                                        provider.TIN = Convert.ToString(value).Trim();
                                    }
                                    break;
                                case "class":
                                    if (!Convert.IsDBNull(value))
                                    {
                                        provider.ProviderClass = Convert.ToString(value).Trim();
                                    }
                                    break;
                                case "type":
                                    if (!Convert.IsDBNull(value))
                                    {
                                        provider.ProviderType = Convert.ToString(value).Trim();
                                    }
                                    break;
                            }
                        }
                        if (provider.ProviderName != null)
                            if (!Provider.HasDuplicate(provider.ProviderName))
                            {
                                if (contactInfo != null)
                                {
                                    contactInfo.Save();
                                    provider.ContactInfoId = contactInfo.ContactInfoId;
                                }
                                provider.CompanyId = Globals.DefaultCompany.CompanyId;
                                provider.BranchId = Globals.DefaultBranch.BranchId;
                                provider.IsActive = true;
                                provider.Save();
                                if (contactInfo != null)
                                {
                                    contactInfo.ProviderId = provider.ProviderId;
                                    contactInfo.Save();
                                }
                            }
                        contactInfo = null;
                        provider = null;
                    }
                }
                SplashScreenManager.CloseForm(false);
                RaiseOnProgressBarRequestCloseEvent();

            }
        }

        public void ImportCustomers(int startRow=1,int endRow=0)
        {
        
            OpenFileDialog CSVFileDialog = McREAD.Utilities.VBFunctions.OpenFile("Import from Excel file", "Excel Files|*.xls?");
            string sheetName = "Sheet1";
            //ExcelQueryFactory excelFile;
            if (CSVFileDialog.FileName != "")
            {
                string pathToExcelFile = @CSVFileDialog.FileName;
                var excelData = new ExcelData(pathToExcelFile);
                Row fieldName = null;
                int rowCount = 0;
                int columnCount = 0;
                DevExpress.Spreadsheet.Worksheet items = excelData.GetData(out fieldName, sheet: sheetName);
                fieldName = items.Rows[0];
                //items.Rows[0].Delete();
                CellRange range = items.GetUsedRange();
                rowCount = range.RowCount;
                columnCount = range.ColumnCount;
                // var items = from a in customerList select a;
                //int itemCount = 

                if (endRow > 0)
                    rowCount = endRow - startRow;
                else
                    endRow = rowCount;
                InitProgressBar(rowCount);

                Customer customer = null;
                ContactInfo contactInfo = null;
                //double begBal = 0;
                //Controls.xctlAREntry xctlAREntry1 = new xctlAREntry();
                //xctlAREntry1.LoadRef();

                SplashScreenManager.ShowForm(typeof(Enterprise.Controls.Forms.WaitForm1));
                SplashScreenManager.Default.SendCommand(Enterprise.Controls.Forms.WaitForm1.WaitFormCommand.SetTypeToLine, null);
                SplashScreenManager.Default.SetWaitFormCaption("Importing customers... ");

                Enterprise.Controls.Globals.DefaultDatabaseConnectionProvider.ExplicitBeginTransaction();
                Enterprise.Controls.Globals.ExplicitTransactionIsInProgress = true;
                try
                {
                    for (int i = startRow; i < endRow ; i++)
                    {
                        bool isRowEmpty = true;

                        Row item = items.Rows[i];

                        if (!item.Equals(fieldName))
                        {
                            customer = new Customer();

                            for (int x = 0; x < columnCount; x++)
                            {
                                string fieldname = Convert.ToString(((Cell)fieldName[x]).Value);
                                var value = ((Cell)item[x]).Value;

                                switch (fieldname.ToLower())
                                {
                                    case "customername":
                                        if (!Convert.IsDBNull(value))
                                        {
                                            customer.CustomerName = Convert.ToString(value);
                                            SplashScreenManager.Default.SetWaitFormDescription(customer.CustomerName);

                                        }
                                        break;
                                    case "shortname":
                                        if (!Convert.IsDBNull(value))
                                        {
                                            customer.ShortName = Convert.ToString(value);
                                        }
                                        break;
                                    case "contactperson":
                                        if (!Convert.IsDBNull(value))
                                        {
                                            var isNum = ((Cell)item[x]).Value.IsNumeric;
                                            var nm = value.ToString().GetStringPart();
                                            var mm = value.ToString().GetNumberPart();
                                            if (nm != string.Empty)
                                                customer.ContactPerson = Convert.ToString(value);
                                            if (mm > 0)
                                            {
                                                if (contactInfo == null)
                                                    contactInfo = new ContactInfo();

                                                contactInfo.Phone = Convert.ToString(value);
                                            }
                                        }
                                        break;
                                    case "contactpersonpositiontitle":
                                        if (!Convert.IsDBNull(value))
                                        {
                                            customer.ContactTitle = Convert.ToString(value);
                                        }
                                        break;
                                    case "address1":
                                        if (!Convert.IsDBNull(value))
                                        {
                                            if (contactInfo == null)
                                                contactInfo = new ContactInfo();

                                            contactInfo.Address1 = Convert.ToString(value);
                                        }
                                        break;
                                    case "address2":
                                        if (!Convert.IsDBNull(value))
                                        {
                                            if (contactInfo == null)
                                                contactInfo = new ContactInfo();

                                            contactInfo.Address2 = Convert.ToString(value);
                                        }
                                        break;
                                    case "phone":
                                        if (!Convert.IsDBNull(value))
                                        {
                                            if (contactInfo == null)
                                                contactInfo = new ContactInfo();

                                            contactInfo.Phone = Convert.ToString(value);
                                        }
                                        break;
                                    case "fax":
                                        if (!Convert.IsDBNull(value))
                                        {
                                            if (contactInfo == null)
                                                contactInfo = new ContactInfo();

                                            contactInfo.Fax = Convert.ToString(value);
                                        }
                                        break;
                                    case "emailaddress":
                                        if (!Convert.IsDBNull(value))
                                        {
                                            if (contactInfo == null)
                                                contactInfo = new ContactInfo();

                                            contactInfo.Email = Convert.ToString(value);
                                        }
                                        break;
                                    case "balance":
                                        if (!Convert.IsDBNull(value))
                                        {

                                            //begBal = Convert.ToDouble(value);
                                        }
                                        break;
                                }
                            }
                            if (customer.CustomerName != null)
                            {
                                int customerId = 0;
                                if (!Customer.HasDuplicate(customer.CustomerName, out customerId))
                                {
                                    if (contactInfo != null)
                                    {
                                        contactInfo.Save();
                                        customer.ContactInfoId = contactInfo.ContactInfoId;
                                    }
                                    customer.CompanyId = Globals.DefaultCompany.CompanyId;
                                    customer.BranchId = Globals.DefaultBranch.BranchId;
                                    customer.IsActive = true;
                                    customer.AccountIsRoaming = true;
                                    customer.Save();
                                    if (contactInfo != null)
                                    {
                                        contactInfo.CustomerId = customer.CustomerId;
                                        contactInfo.Save();
                                    }

                                    //if (begBal > 0)
                                    //{
                                    //    ARParameter ar = new ARParameter();
                                    //    ar.CustomerId = customer.CustomerId;
                                    //    ar.ARAccountId = Convert.ToInt32(Enterprise.Controls.Globals.CompanyAccountSetup.AccountsReceivableTradeId);
                                    //    //.DueDate = Convert.ToDateTime(dateEditDueDate.EditValue);
                                    //    ar.TransactionDate = Convert.ToDateTime(DateTime.Now);
                                    //    ar.ReferenceDoc = null;
                                    //    ar.SessionUser = Enterprise.Controls.Globals.LoggedPersonnel;
                                    //    ar.TotalAmount = Convert.ToDouble(begBal);
                                    //    ar.IsBeginningBalance = true;

                                    //    ar.Remarks = "Beginning Balance";

                                    //    xctlAREntry1.SaveARTradeEntry(ar, false);
                                    //}
                                }
                                else
                                {
                                    if (customerId > 0)
                                        customer.CustomerId = customerId;
                                }
                            }
                            if (customer.CustomerId > 0)
                            {
                                for (int j = 0; j < columnCount; j++)
                                {
                                    //string fieldname = Convert.ToString(fieldName[j]);
                                    // var value = item[j];
                                    SplashScreenManager.Default.SetWaitFormCaption(customer.CustomerName);

                                    string fieldname = Convert.ToString(((Cell)fieldName[j]).Value);
                                    var value = ((Cell)item[j]).Value;

                                    switch (fieldname.ToLower())
                                    {
                                        case "type":
                                            if (!Convert.IsDBNull(value))
                                            {
                                                if (Convert.ToString(value) == "SJ")
                                                {

                                                    parseSJ(customer, item, columnCount, fieldName);
                                                }
                                                if (Convert.ToString(value) == "CRJ")
                                                {
                                                    parseCRJ(customer, item, columnCount, fieldName);

                                                    // parseCRJ(customer, item);
                                                }
                                            }
                                            break;


                                    }
                                }
                            }


                            contactInfo = null;
                            customer = null;

                            //for (int j = 0; j < columnCount; j++)
                            //{
                            //    Cell currentCell = items[i, j];
                            //    if (!currentCell.Value.IsEmpty)
                            //    {
                            //        isRowEmpty = false;
                            //        // numeric values  
                            //        if (currentCell.Value.IsNumeric && !currentCell.Value.IsDateTime)
                            //        {
                            //            double numericValue = currentCell.Value.NumericValue;
                            //        }
                            //        // date time values  
                            //        else if (currentCell.Value.IsDateTime)
                            //        {
                            //            DateTime dtValue = currentCell.Value.DateTimeValue;
                            //        }
                            //        // date time values  
                            //        else
                            //        {
                            //            string textValue = currentCell.Value.TextValue;
                            //        }
                            //    }
                            //}
                            //if (isRowEmpty) break;
                        }

                        RaiseOnProgressBarRequestUpdateEvent();

                    }

                    Enterprise.Controls.Globals.DefaultDatabaseConnectionProvider.ExplicitCommitTransaction();
                    Enterprise.Controls.Globals.ExplicitTransactionIsInProgress = false;
                }
                catch (Exception err)
                {
                    Enterprise.Controls.Globals.DefaultDatabaseConnectionProvider.ExplicitRollbackTransaction();
                    Enterprise.Controls.Globals.ExplicitTransactionIsInProgress = false;
                    Enterprise.Controls.Globals.LogError(err);

                    MessageBox.Show("TRANSACTION ABORTED: " + err.Message);
                }





                SplashScreenManager.CloseForm(false);
                RaiseOnProgressBarRequestCloseEvent();



            }
     
        
        }

        private void parseSJ(Customer customer, Row dataRow, int columnCount, Row fieldName)
        {
            Enterprise.Controls.ARParameter arp = new Enterprise.Controls.ARParameter();
            arp.CustomerId = customer.CustomerId;
            decimal debitAmount = 0;
            decimal creditAmount = 0;


            for (int j = 0; j < columnCount; j++)
            {
                //string fieldname = Convert.ToString(fieldName[j]);
                // var value = item[j];
                string fieldname = Convert.ToString(((Cell)fieldName[j]).Value);
                var value = ((Cell)dataRow[j]).Value;

                switch (fieldname.ToLower())
                {
                    case "transdate":
                        if (!value.IsEmpty)
                        {
                            if (value.IsDateTime)
                            {
                                var dt = value.ToObject();
                                arp.TransactionDate = Convert.ToDateTime(dt);
                            }
                        }
                        break;
                    case "debitamount":
                        if (!value.IsEmpty)
                        {
                            debitAmount = Convert.ToDecimal(value.ToObject());
                            arp.TotalAmount = Convert.ToDouble(value.ToObject());
                        }
                        break;
                    case "creditamount":
                        if (!value.IsEmpty)
                        {
                            creditAmount = Convert.ToDecimal(value.ToObject());

                            //arp.TotalAmount = Convert.ToDouble(value.ToObject());
                        }
                        break;
                    case "reference":
                        if (!value.IsEmpty)
                        {
                            arp.ReferenceDoc = Convert.ToString(value);
                            SplashScreenManager.Default.SetWaitFormDescription(arp.ReferenceDoc);

                        }
                        break;
                    case "duedate":
                        if (!value.IsEmpty)
                        {
                            arp.DueDate = Convert.ToDateTime(value.ToObject());
                        }
                        break;
                }

            }

            int RecordCount = 0;
            string transDetail = "";
            XPCollection unpaidAR = AccountsReceivableTrade.GetUnpaidByCustomerId(customerId: (int)arp.CustomerId);
            bool isExist = false;

            if (unpaidAR.Count > 0)
            {
                foreach (AccountsReceivableTrade ar in unpaidAR)
                {
                    if (ar.Reference.Trim() == arp.ReferenceDoc.Trim())
                    {
                        isExist = true;
                        break;
                    }
                }
            }

            if (isExist)
            {
                arp.TotalAmount = 0;
            }
            if (debitAmount == creditAmount)
                arp.TotalAmount = 0;


            //arp.BranchId = this.xctlDRHeader1.BranchId;
            //arp.MemberId = this.xctlDRHeader1.MemberId;
            //arp.PersonnelId = this.xctlDRHeader1.PersonnelId;
            //arp.ContactId = this.xctlDRHeader1.ContactId;
            //arp.SubsidiaryAccountId = this.xctlDRHeader1.SubsidiaryAccountId;
            //arp.ProviderId = this.xctlDRHeader1.ProviderId;
            // arp.ReferenceDoc = Convert.ToString(dataRow["ref"]);
            //arp.ReferenceDoc2 = this.xctlDRHeader1.Document.ReferenceDoc;
            arp.ARAccountId = Convert.ToInt32(Enterprise.Controls.Globals.CompanyAccountSetup.AccountsReceivableTradeId);

            //if (this.xctlDRHeader1.Delivery.AR_VoucherId != null)
            //{
            //    var vHeadr = VoucherHeader.GetByVoucherId(Convert.ToInt32(this.xctlDRHeader1.Delivery.AR_VoucherId));
            //    if (vHeadr != null)
            //        arp.DocumentId = vHeadr.DocumentId;
            //}

            //if (this.xctlIssueDetail1.TotalFreightInCost > 0)
            //{
            //    arp.FreightInAmount = Convert.ToDecimal(this.xctlIssueDetail1.TotalFreightInCost);
            //    arp.FreightIncomeAccountId = Enterprise.Controls.Globals.CompanyAccountSetup.FreightIncomeId;
            //    arp.FreightReceivableAccountId = Enterprise.Controls.Globals.CompanyAccountSetup.FreightReceivableId;
            //}

            //arp.DueDate = this.xctlDRHeader1.DueDate;
            // arp.TransactionDate = Convert.ToDateTime(dataRow["TrsDate"]); // this.xctlDRHeader1.Delivery.DeliveryDate;
            //arp.ReferenceDoc = this.xctlDRHeader1.ReferenceDoc;

            arp.SessionUser = Enterprise.Controls.Globals.LoggedPersonnel as Personnel;
            //if (this.xctlDRHeader1.checkEditIsFreightChargeOnly.Checked)
            //{
            //    arp.TotalAmount = Convert.ToDouble(arp.FreightInAmount);
            //    arp.IsFreightOnly = true;
            //}
            //else
            // arp.TotalAmount = Convert.ToDouble(dataRow["Debit_Amt"]);// this.xctlDRHeader1.Delivery.TotalAmount);
            // arp.DeliveryId = xctlDRHeader1.Delivery.DeliveryId;
            arp.Remarks = "";// xctlDRHeader1.Delivery.Remarks;
            arp.Particulars = "Sales Journal copied from Peachtree Customer Ledger";

            Enterprise.Controls.xctlAREntry arx = new Controls.xctlAREntry();
            arx.arConfig = AccountsReceivableConfig.GetByAccountsReceivableConfigId((int)Enterprise.Controls.Globals.DefaultAccountsReceivableTradeConfigId);
            arp.ARConfig = arx.arConfig;
            ////if (arp.BranchId != null || arp.PersonnelId != null)
            ////    if (arp.BranchId > 0 || arp.PersonnelId > 0)
            ////    {
            ////        arp.ARConfig = AccountsReceivableConfig.GetByCreditAccountId((int)Enterprise.Controls.Globals.CompanyAccountSetup.SalesOnCostId);
            ////        arx.arConfig = arp.ARConfig;
            ////    }
            //if (arp.IsFreightOnly)
            //{
            //    arp.ARConfig = AccountsReceivableConfig.GetByDebitAndCreditAccountId((int)arp.FreightReceivableAccountId, (int)arp.FreightIncomeAccountId);
            //    arx.arConfig = arp.ARConfig;
            //}
            if (arp.TotalAmount > 0)
            {
                var vHeader = arx.SaveARTradeEntry2(arp, IsEdit: false, isNotify: false);
               // var vHeader = arx.SaveARTradeEntry2(arp, IsEdit: this.IsEdit);

            }
            arp = null;
            arx.Dispose();
        }

        private void parseCRJ(Customer customer, Row dataRow, int columnCount, Row fieldName)
        {
            Enterprise.Controls.CRParameter arp = new Enterprise.Controls.CRParameter();
            arp.CustomerId = customer.CustomerId;
            decimal debitAmount = 0;
            decimal creditAmount = 0;

            for (int j = 0; j < columnCount; j++)
            {
                //string fieldname = Convert.ToString(fieldName[j]);
                // var value = item[j];
                string fieldname = Convert.ToString(((Cell)fieldName[j]).Value);
                var value = ((Cell)dataRow[j]).Value;

                switch (fieldname.ToLower())
                {
                    case "transdate":
                        if (!value.IsEmpty)
                        {
                            if (value.IsDateTime)
                            {
                                var dt = value.ToObject();
                                arp.TransactionDate = Convert.ToDateTime(dt);
                            }
                        }
                        break;
                    case "creditamount":
                        if (!value.IsEmpty)
                        {
                            creditAmount = Convert.ToDecimal(value.ToObject());
                            arp.TotalAmount = Convert.ToDouble(value.ToObject());
                            arp.ARTrade = AccountsReceivableTrade.GetByCustomerIdAndAmount((int)arp.CustomerId, (decimal)arp.TotalAmount);                      
                               
                        }
                        break;
                    case "debitamount":
                        if (!value.IsEmpty)
                        {
                            debitAmount = Convert.ToDecimal(value.ToObject());
                            //arp.TotalAmount = Convert.ToDouble(value.ToObject());
                        }
                        break;
                    case "reference":
                        if (!value.IsEmpty)
                        {
                            arp.ReferenceDoc = Convert.ToString(value);
                            SplashScreenManager.Default.SetWaitFormDescription(arp.ReferenceDoc);
                        }
                        break;
                    //case "duedate":
                    //    if (!value.IsEmpty)
                    //    {
                    //        arp.DueDate = Convert.ToDateTime(value.ToObject());
                    //    }
                    //    break;
                }

            }


            XPCollection paidAR = CashReceipt.GetPaidByCustomerIdAnddReferenceDoc(customerId: (int)arp.CustomerId, Convert.ToString(arp.ReferenceDoc.Trim().GetNumberPart()));
            bool isExist = false;

            if (paidAR.Count > 0)
            {
                foreach (CashReceipt ar in paidAR)
                {
                    if (ar.DocReference.Trim() == arp.ReferenceDoc.Trim())
                    {
                        isExist = true;
                        break;
                    }
                }
            }

            if (isExist)
            {
              //  arp.TotalAmount = 0;
            }

            if (debitAmount == creditAmount)
                arp.TotalAmount = 0;

            //arp.BranchId = this.xctlDRHeader1.BranchId;
            //arp.MemberId = this.xctlDRHeader1.MemberId;
            //arp.PersonnelId = this.xctlDRHeader1.PersonnelId;
            //arp.ContactId = this.xctlDRHeader1.ContactId;
            //arp.SubsidiaryAccountId = this.xctlDRHeader1.SubsidiaryAccountId;
            //arp.ProviderId = this.xctlDRHeader1.ProviderId;
            // arp.ReferenceDoc = Convert.ToString(dataRow["ref"]);
            //arp.ReferenceDoc2 = this.xctlDRHeader1.Document.ReferenceDoc;
            // arp.ARAccountId = Convert.ToInt32(Enterprise.Controls.Globals.CompanyAccountSetup.AccountsReceivableTradeId);

            //if (this.xctlDRHeader1.Delivery.AR_VoucherId != null)
            //{
            //    var vHeadr = VoucherHeader.GetByVoucherId(Convert.ToInt32(this.xctlDRHeader1.Delivery.AR_VoucherId));
            //    if (vHeadr != null)
            //        arp.DocumentId = vHeadr.DocumentId;
            //}

            //if (this.xctlIssueDetail1.TotalFreightInCost > 0)
            //{
            //    arp.FreightInAmount = Convert.ToDecimal(this.xctlIssueDetail1.TotalFreightInCost);
            //    arp.FreightIncomeAccountId = Enterprise.Controls.Globals.CompanyAccountSetup.FreightIncomeId;
            //    arp.FreightReceivableAccountId = Enterprise.Controls.Globals.CompanyAccountSetup.FreightReceivableId;
            //}

            //arp.DueDate = this.xctlDRHeader1.DueDate;
            // arp.TransactionDate = Convert.ToDateTime(dataRow["TrsDate"]); // this.xctlDRHeader1.Delivery.DeliveryDate;
            //arp.ReferenceDoc = this.xctlDRHeader1.ReferenceDoc;

            arp.SessionUser = Enterprise.Controls.Globals.LoggedPersonnel as Personnel;
            //if (this.xctlDRHeader1.checkEditIsFreightChargeOnly.Checked)
            //{
            //    arp.TotalAmount = Convert.ToDouble(arp.FreightInAmount);
            //    arp.IsFreightOnly = true;
            //}
            //else
            //arp.TotalAmount = Convert.ToDouble(dataRow["Debit_Amt"]);// this.xctlDRHeader1.Delivery.TotalAmount);
            // arp.DeliveryId = xctlDRHeader1.Delivery.DeliveryId;
            arp.Remarks = "";// xctlDRHeader1.Delivery.Remarks;
            arp.Particulars = "Payment Journal copied from Peachtree Customer Ledger";

            Enterprise.Controls.xctlAREntry arx = new Controls.xctlAREntry();
            arx.arConfig = AccountsReceivableConfig.GetByAccountsReceivableConfigId((int)Enterprise.Controls.Globals.DefaultAccountsReceivableTradeConfigId);
            arp.ARConfig = arx.arConfig;
            ////if (arp.BranchId != null || arp.PersonnelId != null)
            ////    if (arp.BranchId > 0 || arp.PersonnelId > 0)
            ////    {
            ////        arp.ARConfig = AccountsReceivableConfig.GetByCreditAccountId((int)Enterprise.Controls.Globals.CompanyAccountSetup.SalesOnCostId);
            ////        arx.arConfig = arp.ARConfig;
            ////    }
            //if (arp.IsFreightOnly)
            //{
            //    arp.ARConfig = AccountsReceivableConfig.GetByDebitAndCreditAccountId((int)arp.FreightReceivableAccountId, (int)arp.FreightIncomeAccountId);
            //    arx.arConfig = arp.ARConfig;
            //}
            if (arp.TotalAmount > 0)
            {
                var vHeader = arx.SaveCREntry(arp, IsEdit: false, isNotify:false);
            }
            arp = null;
            arx.Dispose();
        }
        public void ImportPersonnel(Session session = null)
        {
            if (session == null)
            { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }

            OpenFileDialog CSVFileDialog = McREAD.Utilities.VBFunctions.OpenFile("Import from Excel file", "Excel Files|*.xls?");
            string sheetName = "Sheet1";
            //ExcelQueryFactory excelFile;
            if (CSVFileDialog.FileName != "")
            {
                string pathToExcelFile = @CSVFileDialog.FileName;
                var excelData = new ExcelData(pathToExcelFile);
                DataRow fieldName = null;
                var personnelList = excelData.getData(out fieldName, sheet: sheetName, firstRowIsColumnNames: true);

                var items = from a in personnelList select a;
                int itemCount = items.ToList().Count;
                InitProgressBar(itemCount);
                Personnel personnel = null;
                ContactInfo contactInfo = null;

                SplashScreenManager.ShowForm(typeof(Enterprise.Controls.Forms.WaitForm1));
                SplashScreenManager.Default.SendCommand(Enterprise.Controls.Forms.WaitForm1.WaitFormCommand.SetTypeToLine, null);
                SplashScreenManager.Default.SetWaitFormCaption("Importing Personnel.. ");

                foreach (var item in items)
                {
                    //test if row 0 is fieldname
                    if (Convert.ToString(fieldName[0]) != Convert.ToString(item[0]))
                    {
                        personnel = new Personnel();

                        for (int i = 0; i < fieldName.ItemArray.Length; i++)
                        {
                            string fieldname = Convert.ToString(fieldName[i]);
                            var value = item[i];
                            switch (fieldname.ToLower())
                            {
                                case "lastname":
                                    if (!Convert.IsDBNull(value))
                                        personnel.LastName = Convert.ToString(value).Trim();
                                    break;
                                case "firstname":
                                    if (!Convert.IsDBNull(value))
                                        personnel.FirstName = Convert.ToString(value).Trim();
                                    break;
                                case "middlename":
                                    if (!Convert.IsDBNull(value))
                                        personnel.MiddleName = Convert.ToString(value).Trim();
                                    break;
                                case "suffix":
                                    if (!Convert.IsDBNull(value))
                                        personnel.NameSuffix = Convert.ToString(value).Trim();
                                    break;
                                case "nickname":
                                    if (!Convert.IsDBNull(value))
                                    {
                                        personnel.NickName = Convert.ToString(value).Trim();
                                    }
                                    break;
                                case "position":
                                    if (!Convert.IsDBNull(value))
                                    {
                                        Types.Generated.XPO.Payroll.JobPosition jobPos = new Types.Generated.XPO.Payroll.JobPosition(session);
                                        personnel.JobPositionCode = jobPos.AddIfNotExist(Convert.ToString(value).Trim()).JobPositionCode;

                                        personnel.Title = Convert.ToString(value);
                                    }
                                    break;

                                case "address1":
                                    if (!Convert.IsDBNull(value))
                                    {
                                        if (contactInfo == null)
                                            contactInfo = new ContactInfo();

                                        contactInfo.Address1 = Convert.ToString(value).Trim();
                                    }
                                    break;
                                case "address2":
                                    if (!Convert.IsDBNull(value))
                                    {
                                        if (contactInfo == null)
                                            contactInfo = new ContactInfo();

                                        contactInfo.Address2 = Convert.ToString(value).Trim();
                                    }
                                    break;
                                case "phone":
                                    if (!Convert.IsDBNull(value))
                                    {
                                        if (contactInfo == null)
                                            contactInfo = new ContactInfo();

                                        contactInfo.Phone = Convert.ToString(value).Trim();
                                    }
                                    break;
                                case "fax":
                                    if (!Convert.IsDBNull(value))
                                    {
                                        if (contactInfo == null)
                                            contactInfo = new ContactInfo();

                                        contactInfo.Fax = Convert.ToString(value).Trim();
                                    }
                                    break;
                                case "emailaddress":
                                    if (!Convert.IsDBNull(value))
                                    {
                                        if (contactInfo == null)
                                            contactInfo = new ContactInfo();

                                        contactInfo.Email = Convert.ToString(value).Trim();
                                    }
                                    break;
                                case "branchid":
                                    if (!Convert.IsDBNull(value))
                                    {
                                        personnel.BranchId = Convert.ToInt32(value);
                                    }
                                    break;
                            }
                        }

                        if (personnel.LastName != null && personnel.FirstName != null)
                        {
                            personnel.PersonName = personnel.FullNameWithMiddleInitial();
                            SplashScreenManager.Default.SetWaitFormDescription(personnel.PersonName);
                            RaiseOnProgressBarRequestUpdateEvent();

                            int? personnelId = null;
                            if (!Personnel.HasDuplicate(personnel.LastName, personnel.FirstName, out personnelId))
                            {
                                if (contactInfo != null)
                                {
                                    contactInfo.Save();
                                    personnel.ContactInfoId = contactInfo.ContactInfoId;
                                }
                                personnel.CompanyId = Globals.DefaultCompany.CompanyId;
                                if (personnel.BranchId == null)
                                    personnel.BranchId = Globals.DefaultBranch.BranchId;
                                personnel.IsActive = true;
                                personnel.Save();
                                if (contactInfo != null)
                                {
                                    contactInfo.PersonnelId = personnel.PersonnelId;
                                    contactInfo.Save();
                                }
                            }
                            else
                            {
                                personnel = Personnel.GetByPersonnelId((int)personnelId);
                            }
                        }
                        contactInfo = null;
                        personnel = null;
                    }
                }

                SplashScreenManager.CloseForm(false);
                RaiseOnProgressBarRequestCloseEvent();

            }
        }

        public void ImportAccountsPayable()
        {
            OpenFileDialog CSVFileDialog = McREAD.Utilities.VBFunctions.OpenFile("Import from Excel file", "Excel Files|*.xls?");
            string sheetName = "Sheet1";
            //ExcelQueryFactory excelFile;
            if (CSVFileDialog.FileName != "")
            {
                string pathToExcelFile = @CSVFileDialog.FileName;
                var excelData = new ExcelData(pathToExcelFile);
                DataRow fieldName = null;
                var payableList = excelData.getData(out fieldName, sheet: sheetName, firstRowIsColumnNames: true);
                //int remarksLength = (int)McREAD.Utilities.Database.CFunctions.GetMaxColumnLength("Provider", "Remarks");
                //int address1Length = (int)McREAD.Utilities.Database.CFunctions.GetMaxColumnLength("ContactInfo", "Address1");
                var items = from a in payableList select a;
                int itemCount = items.ToList().Count;
                InitProgressBar(itemCount);

                Provider provider = null;
                APParameter app = null;

                xctlAPEntry apCtl = new xctlAPEntry();
                // ContactInfo contactInfo = null;

                //this.progressBarControl1.InitProgressBarControl((int)ite
                //     ms.Count)
                SplashScreenManager.ShowForm(typeof(Enterprise.Controls.Forms.WaitForm1));
                SplashScreenManager.Default.SendCommand(Enterprise.Controls.Forms.WaitForm1.WaitFormCommand.SetTypeToLine, null);
                SplashScreenManager.Default.SetWaitFormCaption("Importing Payables to suppliers... ");
                //SplashScreenManager.Default.SetWaitFormDescription("Transferring enrollment template ...");
                foreach (var item in items)
                {
                    //test if row 0 is fieldname
                    if (Convert.ToString(fieldName[0]) != Convert.ToString(item[0]))
                    {

                        provider = new Provider();
                        app = new APParameter();

                        for (int i = 0; i < fieldName.ItemArray.Length; i++)
                        {
                            string fieldname = Convert.ToString(fieldName[i]);
                            var value = item[i];
                            switch (fieldname.ToLower())
                            {
                                case "providercode":
                                    if (!Convert.IsDBNull(value))
                                    {
                                        provider = Provider.GetByProviderCode(value.ToString());
                                        if (provider != null)
                                        {
                                            app.ProviderId = provider.ProviderId;

                                            SplashScreenManager.Default.SetWaitFormDescription(provider.ProviderName);
                                        }
                                        RaiseOnProgressBarRequestUpdateEvent();

                                    }
                                    break;
                                case "transdate":
                                    if (!Convert.IsDBNull(value))
                                    {
                                        app.TransactionDate = Convert.ToDateTime(value);
                                    }
                                    break;
                                case "invoiceno":
                                    if (!Convert.IsDBNull(value))
                                    {
                                        app.ReferenceDoc = Convert.ToString(value).Trim();
                                    }
                                    break;
                                case "reference":
                                    if (!Convert.IsDBNull(value))
                                    {
                                        app.ReferenceDoc += " / " + Convert.ToString(value);
                                    }
                                    break;
                                case "amount":
                                    if (!Convert.IsDBNull(value))
                                    {
                                        app.TotalAmount = Convert.ToDouble(value);
                                    }
                                    break;


                                case "remarks":
                                    if (!Convert.IsDBNull(value))
                                    {
                                        app.Particulars = Convert.ToString(value);

                                    }
                                    break;

                            }
                        }
                        if (provider != null)
                        {
                            app.IsBeginningBalance = false;
                            app.APAccountId = Enterprise.Controls.Globals.CompanyAccountSetup.PurchasesTradeId;
                            app.APConfig = AccountsPayableConfig.GetByDebitAccountId(Convert.ToInt32(app.APAccountId));
                            int? liquidationVoucherId;
                            apCtl.SaveAPTradeEntry(liquidationVoucherId: out liquidationVoucherId,app: app);
                        }
                    }
                }
                SplashScreenManager.CloseForm(false);
                RaiseOnProgressBarRequestCloseEvent();

            }


        }

        public void InitInventory(Stock stock, int warehouseId, decimal retailPrice = 0, decimal unitCost = 0, decimal OnHand = 0, string itemCode = null, decimal? averageCost = null, decimal? lastPurchaseCost = null, string barcode = null, Session session = null)
        {
            if (session == null)
                session = new Session();
            //init iNVENTORY
            Package pack = new Package();
            StockInventory stockInventory; // = new xp.StockInventory();
            XPCollection stockInventoryList = null;
            pack = pack.GetByUnitOfMeasureAndContents(stock.UnitOfMeasure, 1, true);
            if (itemCode != null || barcode != null)
            {
                stockInventory = null;
                if (barcode != null)
                    stockInventory = StockInventory.GetByBarcodeAndWarehouseId(barcode, warehouseId);
            
                if (stockInventory == null)
                {
                    stockInventory = new StockInventory();
                    stockInventory.IsForSale = true;// this.checkEditIsForSale.Checked;
                    stockInventory.IsActive = true; // this.IsActiveCheckEdit.Checked;

                    if (itemCode != null)
                        stockInventory.ItemCode = itemCode;

                    if (barcode != null)
                        stockInventory.Barcode = barcode;
                    XPCollection invList = null;
                    stockInventory = stockInventory.InitInventoryItem(stock: stock, inventoryList: invList, warehouseId: warehouseId, storeAsPacked: true, retailPrice: retailPrice, UnitCost: unitCost, OnHand: OnHand, averageCost: averageCost, lastPurchaseCost: lastPurchaseCost);
                }
                else
                {
                    stockInventory.RetailPrice = retailPrice;
                    stockInventory.UnitCost = unitCost;
                    stockInventory.OnHand = OnHand;
                    stockInventory.AverageCost = averageCost;
                    stockInventory.LastPurchaseCost = lastPurchaseCost;
                    stockInventory.IsForSale = true;// this.checkEditIsForSale.Checked;
                    stockInventory.IsActive = true; // this.IsActiveCheckEdit.Checked;
                    stockInventory.Save();

                }

            }
            else
            {
                stockInventoryList = StockInventory.GetByStockIdAndWarehouseIdAndPackageId(stock.StockId, warehouseId, pack.PackageId, session);
                if (stockInventoryList.Count == 0)
                {
                    stockInventory = new StockInventory();
                    stockInventory.IsForSale = true;// this.checkEditIsForSale.Checked;
                    stockInventory.IsActive = true; // this.IsActiveCheckEdit.Checked;
                    stockInventory = stockInventory.InitInventoryItem(stock: stock, warehouseId: warehouseId, inventoryList: stockInventoryList, retailPrice: retailPrice, UnitCost: unitCost, OnHand: OnHand, averageCost: averageCost, lastPurchaseCost: lastPurchaseCost);
                }
            }

            pack = null;
            stockInventory = null;
            stockInventoryList = null;
            //
        }


        public void ImportPurchaseOrders(string PONo = null)
        {

            Session session = new Session();

            var xpDataViewPOHeader = new XPDataView();

            var xpDataViewPropertyProviderId = new DataViewProperty();
            xpDataViewPropertyProviderId.Name = "ProviderId";
            xpDataViewPropertyProviderId.ValueType = typeof(int);

            var xpDataViewPropertyTransactionDate = new DataViewProperty();
            xpDataViewPropertyTransactionDate.Name = "TransactionDate";
            xpDataViewPropertyTransactionDate.ValueType = typeof(DateTime);

            var xpDataViewPropertyTerm = new DataViewProperty();
            xpDataViewPropertyTerm.Name = "Term";
            xpDataViewPropertyTerm.ValueType = typeof(int);

            var xpDataViewPropertyStatus = new DataViewProperty();
            xpDataViewPropertyStatus.Name = "Status";
            xpDataViewPropertyStatus.ValueType = typeof(int);

            var xpDataViewPropertyPONo = new DataViewProperty();
            xpDataViewPropertyPONo.Name = "PONo";
            xpDataViewPropertyPONo.ValueType = typeof(string);

            var xpDataViewPropertyTotalCost = new DataViewProperty();
            xpDataViewPropertyTotalCost.Name = "TotalCostTaxExcluded";
            xpDataViewPropertyTotalCost.ValueType = typeof(decimal);

            var xpDataViewPropertyTotalTax = new DataViewProperty();
            xpDataViewPropertyTotalTax.Name = "TotalTaxAmount";
            xpDataViewPropertyTotalTax.ValueType = typeof(decimal);

            var xpDataViewPropertyTotalCostTaxIncluded = new DataViewProperty();
            xpDataViewPropertyTotalCostTaxIncluded.Name = "TotalCostTaxIncluded";
            xpDataViewPropertyTotalCostTaxIncluded.ValueType = typeof(decimal);

            var xpDataViewPropertyRemarks = new DataViewProperty();
            xpDataViewPropertyRemarks.Name = "Remarks";
            xpDataViewPropertyRemarks.ValueType = typeof(string);



            xpDataViewPOHeader.Properties.AddRange(new DevExpress.Xpo.DataViewProperty[] { xpDataViewPropertyPONo, xpDataViewPropertyProviderId, xpDataViewPropertyTransactionDate, xpDataViewPropertyTerm, xpDataViewPropertyTotalCost, xpDataViewPropertyTotalTax, xpDataViewPropertyTotalCostTaxIncluded, xpDataViewPropertyRemarks, xpDataViewPropertyStatus });


            var xpDataViewPOItems = new XPDataView();

            var xpDataViewPropertyPurchaseOrderId = new DataViewProperty();
            xpDataViewPropertyPurchaseOrderId.Name = "PurchaseOrderId";
            xpDataViewPropertyPurchaseOrderId.ValueType = typeof(int);

            var xpDataViewPropertyStockId = new DataViewProperty();
            xpDataViewPropertyStockId.Name = "StockId";
            xpDataViewPropertyStockId.ValueType = typeof(int);

            var xpDataViewPropertyPackageId = new DataViewProperty();
            xpDataViewPropertyPackageId.Name = "PackageId";
            xpDataViewPropertyPackageId.ValueType = typeof(int);

            var xpDataViewPropertyUnitOfMeasure = new DataViewProperty();
            xpDataViewPropertyUnitOfMeasure.Name = "UoM";
            xpDataViewPropertyUnitOfMeasure.ValueType = typeof(string);

            var xpDataViewPropertyQuantity = new DataViewProperty();
            xpDataViewPropertyQuantity.Name = "Quantity";
            xpDataViewPropertyQuantity.ValueType = typeof(decimal);

            var xpDataViewPropertyUnitCost = new DataViewProperty();
            xpDataViewPropertyUnitCost.Name = "UnitCost";
            xpDataViewPropertyUnitCost.ValueType = typeof(decimal);

            var xpDataViewPropertyTotalTaxAmount = new DataViewProperty();
            xpDataViewPropertyTotalTaxAmount.Name = "TotalTax";
            xpDataViewPropertyTotalTaxAmount.ValueType = typeof(decimal);

            xpDataViewPropertyTotalCost = new DataViewProperty();
            xpDataViewPropertyTotalCost.Name = "TotalCost";
            xpDataViewPropertyTotalCost.ValueType = typeof(decimal);

            xpDataViewPropertyStatus = new DataViewProperty();
            xpDataViewPropertyStatus.Name = "StatusId";
            xpDataViewPropertyStatus.ValueType = typeof(int);


            xpDataViewPOItems.Properties.AddRange(new DevExpress.Xpo.DataViewProperty[] { xpDataViewPropertyPONo, xpDataViewPropertyStockId, xpDataViewPropertyUnitOfMeasure, xpDataViewPropertyPackageId, xpDataViewPropertyQuantity, xpDataViewPropertyUnitCost, xpDataViewPropertyTotalCost, xpDataViewPropertyTotalTaxAmount, xpDataViewPropertyTotalCostTaxIncluded, xpDataViewPropertyStatus });

            string strSQL = string.Empty;
            if (PONo == null)
            {
                strSQL = "SELECT " +
                 McREAD.Utilities.MoreFunctions.GetFields(xpDataViewPOHeader) + " FROM View_POHeader Order By PONo";
            }
            else
            {
                strSQL = "SELECT " +
                McREAD.Utilities.MoreFunctions.GetFields(xpDataViewPOHeader) + " FROM View_POHeader WHERE PONo=" + PONo;

            }
            SelectedData resultSet = session.ExecuteQuery(strSQL);

            xpDataViewPOHeader.LoadData(resultSet);

            SplashScreenManager.ShowForm(typeof(Enterprise.Controls.Forms.WaitForm1));
            SplashScreenManager.Default.SendCommand(Enterprise.Controls.Forms.WaitForm1.WaitFormCommand.SetTypeToLine, null);
            SplashScreenManager.Default.SetWaitFormCaption("Importing Purchase Orders... ");


            xctlPOHeader poHeader = new xctlPOHeader();
            poHeader.DocCode = "PO";
            xctlPOStockDetail poDtl = new xctlPOStockDetail();

            Enterprise.Types.GeneratedTypes.XPO.PurchaseOrder PO;

            foreach (DataViewRecord record in xpDataViewPOHeader)
            {
                SplashScreenManager.Default.SetWaitFormDescription(record["PONo"].ToString());

                RaiseOnProgressBarRequestUpdateEvent();

                PurchaseOrder po_Header = PurchaseOrder.GetByPONo(Convert.ToString(record["PONo"]));

                if (po_Header == null)
                {
                    PO = poHeader.SavePOHeader(record, session, IsSaveSeries: false);

                    strSQL = "SELECT " +
                        McREAD.Utilities.MoreFunctions.GetFields(xpDataViewPOItems) + " FROM View_PODetail WHERE PONo='" + record["PONo"].ToString() + "'";
                    resultSet = session.ExecuteQuery(strSQL);

                    xpDataViewPOItems.LoadData(resultSet);

                    poDtl.ImportPODetailsforStock(PO.PurchaseOrderId, xpDataViewPOItems, session);

                }
                Application.DoEvents();
            }

            SplashScreenManager.CloseForm(false);
            RaiseOnProgressBarRequestCloseEvent();

        }



        private void InitProgressBar(int MaxCount)
        {
            arg = new ProgressBarEventArgs();
            arg.MaximumCount = MaxCount;
            arg.MinimumCount = 0;
            arg.Increment = 1;
            RaiseOnProgressBarRequestInitEvent();
        }

    }
}
