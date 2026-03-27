using DevExpress.Spreadsheet;
using DevExpress.Xpo;
using DevExpress.XtraPrinting;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Configuration;
using Enterprise.Types.GeneratedTypes.XPO;
using System.Collections;
using Enterprise.Types.Generated.XPO.Database;
using Enterprise.Types.Generated.XPO.PersonalData;
using DevExpress.Xpo.DB;

namespace Enterprise.Controls
{
    public partial class Common : Component
    {
        public Common()
        {
            InitializeComponent();
        }

        public Common(IContainer container)
        {
            container.Add(this);

            InitializeComponent();
        }

        public static string GetExcelFile(string documentFile = null, string appSettingsKeyName = null)
        {
            string RRFile = ".\\";
            if (appSettingsKeyName != null)
            {
                if (System.Configuration.ConfigurationManager.AppSettings[appSettingsKeyName] != null)
                {
                    RRFile = Convert.ToString(System.Configuration.ConfigurationManager.AppSettings[appSettingsKeyName]);
                }
            }

            string fileName = RRFile; // "\\" + this.FPDevice.Machine_Id.ToString() + "Log" + DateTime.Now.Ticks.ToString() + ".xml";

            string xlsxFile = null;
            bool IsExist = false;

            if (xlsxFile == null)
                if (RRFile != null)
                    IsExist = System.IO.File.Exists(RRFile.ToString());

            if (IsExist)
                xlsxFile = RRFile.ToString();
            else
            {
                xlsxFile = McREAD.Utilities.VBFunctions.OpenFile("Source Information Sheet", "Excel Files|*.xlsx").FileName;
                if (appSettingsKeyName != null)
                {
                    if (System.Configuration.ConfigurationManager.AppSettings[appSettingsKeyName] == null)
                    {
                        System.Configuration.Configuration Config = ConfigurationManager.OpenExeConfiguration(ConfigurationUserLevel.None);
                        Config.AppSettings.Settings.Add(appSettingsKeyName, xlsxFile);
                        Config.Save(ConfigurationSaveMode.Full);
                        ConfigurationManager.RefreshSection("appSettings");
                    }
                    else
                    {
                        System.Configuration.Configuration Config = ConfigurationManager.OpenExeConfiguration(ConfigurationUserLevel.None);

                        Config.AppSettings.Settings[appSettingsKeyName].Value = xlsxFile;
                        Config.Save();
                        //Config.Save(ConfigurationSaveMode.Full);
                        ConfigurationManager.RefreshSection("appSettings");

                    }
                    // System.Configuration.ConfigurationManager.AppSettings.Save;
                }

            }

            return xlsxFile;
        }

        public void GenerateSWS(string excelFile)
        {
            if (excelFile == string.Empty)
                return;
            Workbook workbook = new Workbook();
            // Load a workbook from the file. 
            workbook.LoadDocument(@excelFile, DevExpress.Spreadsheet.DocumentFormat.Xlsx);
            // Access a worksheet by its index. 
            Worksheet worksheet1 = workbook.Worksheets[0];

            CellRange cellCompanyName = worksheet1.Range["CompanyName"];
            cellCompanyName.SetValue(Globals.DefaultBranch.BranchName);

            CellRange cellAddress1 = worksheet1.Range["Address1"];
            cellAddress1.SetValue(Globals.DefaultBranch.BranchAddress);
            CellRange cellAddress2 = worksheet1.Range["Address2"];

            //Range cellCustomerName = worksheet1.Range["CustomerName"];
            //cellCustomerName.SetValue()
            //Range cellCustomerAddress = worksheet1.Range["CustomerAddress"];

            //string DTRFolder = ".\\";
            //if (System.Configuration.ConfigurationManager.AppSettings["DTRFolder"] != null)
            //{
            //    DTRFolder = Convert.ToString(System.Configuration.ConfigurationManager.AppSettings["DTRFolder"]);
            //}
            //string fileName = DTRFolder + "\\" + "DTR-" + emp.Fullname.Trim() + "-" + period + ".xlsx";


            //using (FileStream stream = new FileStream(fileName,
            //    FileMode.Create, FileAccess.ReadWrite))
            //{
            //    workbook.SaveDocument(stream, DevExpress.Spreadsheet.DocumentFormat.Xlsx);
            //}

            //// Create an object containing printer settings. 
            //PrinterSettings printerSettings = new PrinterSettings();

            //// Define the printer to use. 
            //printerSettings.PrinterName = "Microsoft Print to PDF";
            //printerSettings.PrintToFile = true;
            //printerSettings.PrintFileName = "Documents\\PrintedDocument.pdf";

            //// Specify that the first three pages should be printed. 
            //printerSettings.PrintRange = PrintRange.SomePages;
            //printerSettings.FromPage = 1;
            //printerSettings.ToPage = 3;

            //// Set the number of copies to print. 
            //printerSettings.Copies = 1;
            // Set page orientation to landscape. 
            worksheet1.ActiveView.Orientation = PageOrientation.Portrait;
            // Select paper size. 
            worksheet1.ActiveView.PaperKind = DevExpress.Drawing.Printing.DXPaperKind.Letter;
            worksheet1.ActiveView.Margins.Top = (float)57.0;
            worksheet1.ActiveView.Margins.Bottom = (float)57.0;

            // Access an object that contains print options. 
            WorksheetPrintOptions printOptions = worksheet1.PrintOptions;
            // Do not print gridlines. 
            printOptions.PrintGridlines = false;
            // Scale the worksheet to fit within the width of one page. 
            printOptions.FitToPage = true;
            printOptions.FitToWidth = 1;
            // Print in black and white. 
            printOptions.BlackAndWhite = true;
            // Print a dash instead of a cell error message. 
            printOptions.ErrorsPrintMode = ErrorsPrintMode.Dash;
            // Invoke the Print Preview dialog for the workbook. 

            using (PrintingSystem printingSystem = new PrintingSystem())
            {
                using (PrintableComponentLink link = new PrintableComponentLink(printingSystem))
                {
                    Workbook wb = new Workbook();
                    wb.Worksheets[0].CopyFrom(worksheet1);
                    link.Component = wb;
                    link.CreateDocument();
                    link.ShowPreviewDialog();
                }
            }

        }


        public void GenerateRR(string excelFile, StockReceipt rpt)
        {
            if (excelFile == string.Empty)
                return;

            XPDataView xpdDetail = new XPDataView();
            DevExpress.Xpo.DataViewProperty dataViewProperty1 = new DevExpress.Xpo.DataViewProperty();
            DevExpress.Xpo.DataViewProperty dataViewProperty2 = new DevExpress.Xpo.DataViewProperty();
            DevExpress.Xpo.DataViewProperty dataViewProperty3 = new DevExpress.Xpo.DataViewProperty();
            DevExpress.Xpo.DataViewProperty dataViewProperty4 = new DevExpress.Xpo.DataViewProperty();
            DevExpress.Xpo.DataViewProperty dataViewProperty5 = new DevExpress.Xpo.DataViewProperty();
            DevExpress.Xpo.DataViewProperty dataViewProperty6 = new DevExpress.Xpo.DataViewProperty();
            DevExpress.Xpo.DataViewProperty dataViewProperty7 = new DevExpress.Xpo.DataViewProperty();
            DevExpress.Xpo.DataViewProperty dataViewProperty8 = new DevExpress.Xpo.DataViewProperty();
            DevExpress.Xpo.DataViewProperty dataViewProperty9 = new DevExpress.Xpo.DataViewProperty();
            DevExpress.Xpo.DataViewProperty dataViewProperty10 = new DevExpress.Xpo.DataViewProperty();
            DevExpress.Xpo.DataViewProperty dataViewProperty11 = new DevExpress.Xpo.DataViewProperty();
            DevExpress.Xpo.DataViewProperty dataViewProperty12 = new DevExpress.Xpo.DataViewProperty();
            DevExpress.Xpo.DataViewProperty dataViewProperty13 = new DevExpress.Xpo.DataViewProperty();
            DevExpress.Xpo.DataViewProperty dataViewProperty14 = new DevExpress.Xpo.DataViewProperty();

            // xpDataViewDRDetails
            // 
            dataViewProperty1.Name = "QuantityIn";
            dataViewProperty1.ValueType = typeof(decimal);
            dataViewProperty2.Name = "InventoryId";
            dataViewProperty2.ValueType = typeof(int);
            dataViewProperty3.Name = "Description";
            dataViewProperty3.ValueType = typeof(string);
            dataViewProperty4.Name = "UnitCost";
            dataViewProperty4.ValueType = typeof(decimal);
            dataViewProperty5.Name = "TotalCost";
            dataViewProperty5.ValueType = typeof(decimal);
            dataViewProperty6.Name = "StockId";
            dataViewProperty6.ValueType = typeof(int);
            dataViewProperty7.Name = "ShortDescription";
            dataViewProperty7.ValueType = typeof(string);
            dataViewProperty8.Name = "UnitOfMeasure";
            dataViewProperty8.ValueType = typeof(string);
            dataViewProperty9.Name = "ProviderName";
            dataViewProperty9.ValueType = typeof(string);
            dataViewProperty10.Name = "TransactionDate";
            dataViewProperty10.ValueType = typeof(System.DateTime);
            dataViewProperty11.Name = "DocNo";
            dataViewProperty11.ValueType = typeof(string);
            dataViewProperty12.Name = "DocumentId";
            dataViewProperty12.ValueType = typeof(int);
            dataViewProperty13.Name = "ReferenceDoc";
            dataViewProperty13.ValueType = typeof(string);
            dataViewProperty14.Name = "StockReceiptDetailId";
            dataViewProperty14.ValueType = typeof(int);
            xpdDetail.Properties.AddRange(new DevExpress.Xpo.DataViewProperty[] {
            dataViewProperty1,
            dataViewProperty2,
            dataViewProperty3,
            dataViewProperty4,
            dataViewProperty5,
            dataViewProperty6,
            dataViewProperty7,
            dataViewProperty8,
            dataViewProperty9,
            dataViewProperty10,
            dataViewProperty11,
            dataViewProperty12,
            dataViewProperty13,
            dataViewProperty14});

            string strSQL = "SELECT " + McREAD.Utilities.MoreFunctions.GetFields(xpdDetail) + " FROM StockReceiptDetailView ";

            strSQL += " WHERE StockReceiptId=" + rpt.StockReceiptId;
            xpdDetail.LoadData(new Session().ExecuteQuery(strSQL));


            Workbook workbook = new Workbook();
            // Load a workbook from the file. 
            workbook.LoadDocument(@excelFile, DevExpress.Spreadsheet.DocumentFormat.Xlsx);
            // Access a worksheet by its index. 
            Worksheet worksheet1 = workbook.Worksheets[0];

            CellRange cellCompanyName = worksheet1.Range["CompanyName"];
            cellCompanyName.SetValue(Globals.DefaultBranch.BranchName);
            CellRange cellAddress1 = worksheet1.Range["Address1"];
            cellAddress1.SetValue(Globals.DefaultBranch.BranchAddress);
            CellRange cellAddress2 = worksheet1.Range["Address2"];

            CellRange cellCustomerName = worksheet1.Range["CustomerName"];
            CellRange cellCustomerAddress = worksheet1.Range["CustomerAddress"];

            CellRange cellTransDate = worksheet1.Range["TransactionDate"];
            cellTransDate.SetValue(rpt.TransactionDate);
            Provider cust = Provider.GetByProviderId((int)rpt.ProviderId);
            cellCustomerName.SetValue(cust.ProviderName);
            if (cust.ContactInfoId > 0)
            {
                ContactInfo nt = ContactInfo.GetByContactInfoId((int)cust.ContactInfoId);
                cellCustomerAddress.SetValue(nt.Address1);
            }
            CellRange detail = worksheet1["StockList"];
            if (xpdDetail != null)
            {
                for (int i = 0; i < xpdDetail.Count; i++)
                {
                    Cell cell1 = detail[i, 0];
                    cell1.SetValue(i + 1);

                    Cell cell2 = detail[i, 1];
                    string desc = Convert.ToString(xpdDetail[i]["Description"]).Trim();
                    cell2.SetValue(desc);

                    Cell cell3 = detail[i, 4];
                    string uom = Convert.ToString(xpdDetail[i]["UnitOfMeasure"]).Trim();
                    cell3.SetValue(uom);

                    Cell cell4 = detail[i, 5];
                    cell4.SetValue(Convert.ToDecimal(xpdDetail[i]["QuantityIn"]));
                    Cell cell5 = detail[i, 6];
                    cell5.SetValue(Convert.ToDecimal(xpdDetail[i]["UnitCost"]));
                    Cell cell6 = detail[i, 7];
                    cell6.SetValue(Convert.ToDecimal(xpdDetail[i]["TotalCost"]));
                }
            }

            //string DTRFolder = ".\\";
            //if (System.Configuration.ConfigurationManager.AppSettings["DTRFolder"] != null)
            //{
            //    DTRFolder = Convert.ToString(System.Configuration.ConfigurationManager.AppSettings["DTRFolder"]);
            //}
            //string fileName = DTRFolder + "\\" + "DTR-" + emp.Fullname.Trim() + "-" + period + ".xlsx";


            //using (FileStream stream = new FileStream(fileName,
            //    FileMode.Create, FileAccess.ReadWrite))
            //{
            //    workbook.SaveDocument(stream, DevExpress.Spreadsheet.DocumentFormat.Xlsx);
            //}

            //// Create an object containing printer settings. 
            //PrinterSettings printerSettings = new PrinterSettings();

            //// Define the printer to use. 
            //printerSettings.PrinterName = "Microsoft Print to PDF";
            //printerSettings.PrintToFile = true;
            //printerSettings.PrintFileName = "Documents\\PrintedDocument.pdf";

            //// Specify that the first three pages should be printed. 
            //printerSettings.PrintRange = PrintRange.SomePages;
            //printerSettings.FromPage = 1;
            //printerSettings.ToPage = 3;

            //// Set the number of copies to print. 
            //printerSettings.Copies = 1;
            // Set page orientation to landscape. 
            worksheet1.ActiveView.Orientation = PageOrientation.Portrait;
            // Select paper size. 
            //  worksheet1.ActiveView.PaperKind = DevExpress.Drawing.Printing.DXPaperKind.Letter;
            // worksheet1.ActiveView.Margins.Top = (float)57.0;
            // worksheet1.ActiveView.Margins.Bottom = (float)57.0;

            // Access an object that contains print options. 
            WorksheetPrintOptions printOptions = worksheet1.PrintOptions;
            // Do not print gridlines. 
            printOptions.PrintGridlines = false;
            // Scale the worksheet to fit within the width of one page. 
            //printOptions.FitToPage = false;
            // printOptions.FitToWidth = 1;
            // Print in black and white. 
            printOptions.BlackAndWhite = false;
            // Print a dash instead of a cell error message. 
            printOptions.ErrorsPrintMode = ErrorsPrintMode.Dash;
            // Invoke the Print Preview dialog for the workbook. 

            using (PrintingSystem printingSystem = new PrintingSystem())
            {
                using (PrintableComponentLink link = new PrintableComponentLink(printingSystem))
                {
                    Workbook wb = new Workbook();
                    wb.Worksheets[0].CopyFrom(worksheet1);
                    link.Component = wb;
                    link.CreateDocument();
                    link.ShowPreviewDialog();
                }
            }

        }


        public static void GenerateCashSalesInvoice(string excelFile, int documentId, XPDataView xpDataViewDocumentInfoView, XPDataView xpDataViewSalesHeader, XPDataView xpDataViewSalesViewByStockItem)
        {
            if (excelFile == string.Empty)
                return;

            string strSQL = "SELECT " + McREAD.Utilities.MoreFunctions.GetFields(xpDataViewSalesViewByStockItem) + " FROM SalesViewByStockItem ";
            strSQL += " WHERE DocumentId=" + documentId;
            SelectedData sData;
            if (Enterprise.Controls.Globals.DataSessions != null)
            {
                if (Enterprise.Controls.Globals.DataSessions.SessionCloud != null)
                    sData = Enterprise.Controls.Globals.DataSessions.SessionCloud.ExecuteQuery(strSQL);
                else
                    sData = new Session().ExecuteQuery(strSQL);

                xpDataViewSalesViewByStockItem.LoadData(sData);

            }
            else
                xpDataViewSalesViewByStockItem.LoadData(new Session().ExecuteQuery(strSQL));

            strSQL = "SELECT " + McREAD.Utilities.MoreFunctions.GetFields(xpDataViewDocumentInfoView) + " FROM DocumentInfoView ";
            strSQL += " WHERE DocumentId=" + documentId;


            xpDataViewDocumentInfoView.LoadData(new Session().ExecuteQuery(strSQL));
            DataViewRecord docInfo = null;

            foreach (DataViewRecord dataViewRecord in xpDataViewDocumentInfoView)
            {
                docInfo = dataViewRecord;
                break;
            }
            strSQL = "SELECT " + McREAD.Utilities.MoreFunctions.GetFields(xpDataViewSalesHeader) + " FROM SalesHeaderView ";
            strSQL += " WHERE DocumentId=" + documentId;
            xpDataViewSalesHeader.LoadData(new Session().ExecuteQuery(strSQL));
            DataViewRecord salesHeaderInfo = null;
            foreach (DataViewRecord dataViewRecord in xpDataViewSalesHeader)
            {
                salesHeaderInfo = dataViewRecord;
                break;
            }
            Workbook workbook = new Workbook();
            // Load a workbook from the file. 
            workbook.LoadDocument(@excelFile, DevExpress.Spreadsheet.DocumentFormat.Xlsx);
            // Access a worksheet by its index. 
            Worksheet worksheet1 = workbook.Worksheets["CashSalesInvoice"];

            //Range cellCompanyName = worksheet1.Range["CompanyName"];
            //cellCompanyName.SetValue(Globals.DefaultBranch.BranchName);

            //Range cellAddress1 = worksheet1.Range["Address1"];
            //cellAddress1.SetValue(Globals.DefaultBranch.BranchAddress);
            //CellRange cellAddress2 = worksheet1.Range["Address2"];

            CellRange cellCustomerName = worksheet1.Range["CSI_NameOfBuyer"];
            cellCustomerName.SetValue(Convert.ToString(salesHeaderInfo["NameOfBuyer"]));

            CellRange cellTransactionDate = worksheet1.Range["CSI_TransactionDate"];
            cellTransactionDate.SetValue(Convert.ToString(salesHeaderInfo["TransactionDate"]));

            CellRange cellTotalPriceTaxInclusive = worksheet1.Range["CSI_TotalPriceTaxIncluded"];
            cellTotalPriceTaxInclusive.SetValue(Convert.ToString(salesHeaderInfo["GrossAmount"]));

            decimal totalPriceTaxExcluded = Convert.ToDecimal(salesHeaderInfo["NetOfVAT"]);
            decimal totalPriceTaxIncluded = Convert.ToDecimal(salesHeaderInfo["GrossAmount"]);
            decimal totalSalesTax = Convert.ToDecimal(salesHeaderInfo["TotalSalesTax"]);
            decimal totalDiscount = Convert.ToDecimal(salesHeaderInfo["TotalDiscount"]);
            decimal totalAmountDue = totalPriceTaxExcluded - totalDiscount;
            decimal addVAT = 0;
            // if (totalDiscount > 0)
            addVAT = Math.Round(totalAmountDue * Enterprise.Controls.Globals.VAT_OutputRate, 2);

            decimal netSales = totalAmountDue + addVAT;

            CellRange cellTotalPriceTaxIncluded = worksheet1.Range["CSI_TotalPriceTaxIncluded"];
            cellTotalPriceTaxIncluded.SetValue(totalPriceTaxIncluded);

            CellRange cellTotalSalesTax = worksheet1.Range["CSI_TotalSalesTax"];
            cellTotalSalesTax.SetValue(totalSalesTax);

            CellRange cellNetAmount = worksheet1.Range["CSI_TotalPriceTaxExcluded"];
            cellNetAmount.SetValue(Convert.ToDecimal(totalPriceTaxExcluded));

            CellRange cellTotalDiscount = worksheet1.Range["CSI_Discount"];
            cellTotalDiscount.SetValue(Convert.ToDecimal(salesHeaderInfo["TotalDiscount"]));

            CellRange cellTotalAmountDue = worksheet1.Range["CSI_AmountDue"];
            cellTotalAmountDue.SetValue(Convert.ToDecimal(totalAmountDue));

            CellRange cellAddVAT = worksheet1.Range["CSI_AddVAT"];
            cellAddVAT.SetValue(Convert.ToDecimal(addVAT));

            CellRange cellNetSales = worksheet1.Range["CSI_NetSales"];
            cellNetSales.SetValue(Convert.ToDecimal(netSales));

            CellRange cellVATExemptSales = worksheet1.Range["CSI_VATExemptSales"];
            cellVATExemptSales.SetValue(Convert.ToDecimal(salesHeaderInfo["VATExemptSales"]));

            CellRange cellVATableSales = worksheet1.Range["CSI_VATableSales"];
            cellVATableSales.SetValue(Convert.ToDecimal(salesHeaderInfo["VATableSales"]));

            CellRange cellVATAmount = worksheet1.Range["CSI_VATAmount"];
            cellVATAmount.SetValue(Convert.ToDecimal(salesHeaderInfo["TotalSalesTax"]));

            CellRange detail = worksheet1["CSI_SalesDetail"];

            if (xpDataViewSalesViewByStockItem != null)
            {
                for (int i = 0; i < xpDataViewSalesViewByStockItem.Count; i++)
                {
                    Cell cell1 = detail[i, 0];
                    cell1.SetValue(Convert.ToDecimal(xpDataViewSalesViewByStockItem[i]["Quantity"]));

                    Cell cell2 = detail[i, 1];
                    cell2.SetValue(Convert.ToString(xpDataViewSalesViewByStockItem[i]["UnitOfMeasure"]).Trim());

                    Cell cell3 = detail[i, 2];
                    cell3.SetValue(Convert.ToString(xpDataViewSalesViewByStockItem[i]["StockDescription"]));

                    Cell cell4 = detail[i, 8];
                    var unitPrice = Convert.ToDecimal(xpDataViewSalesViewByStockItem[i]["UnitPrice"]);
                    cell4.SetValue(unitPrice);

                    //Cell cell5 = detail[i, 1];
                    //cell5.SetValue(Convert.ToDecimal(xpDataViewSalesViewByStockItem[i]["VatAmount"]));

                    Cell cell6 = detail[i, 10];
                    var totalPrice = Convert.ToDecimal(xpDataViewSalesViewByStockItem[i]["TotalPriceTaxIncluded"]);
                    cell6.SetValue(totalPrice);
                }
            }

            //cellCustomerName.SetValue();
            //Range cellCustomerAddress = worksheet1.Range["CustomerAddress"];

            //string DTRFolder = ".\\";
            //if (System.Configuration.ConfigurationManager.AppSettings["DTRFolder"] != null)
            //{
            //    DTRFolder = Convert.ToString(System.Configuration.ConfigurationManager.AppSettings["DTRFolder"]);
            //}
            //string fileName = DTRFolder + "\\" + "DTR-" + emp.Fullname.Trim() + "-" + period + ".xlsx";


            //using (FileStream stream = new FileStream(fileName,
            //    FileMode.Create, FileAccess.ReadWrite))
            //{
            //    workbook.SaveDocument(stream, DevExpress.Spreadsheet.DocumentFormat.Xlsx);
            //}

            //// Create an object containing printer settings. 
            //PrinterSettings printerSettings = new PrinterSettings();

            //// Define the printer to use. 
            //printerSettings.PrinterName = "Microsoft Print to PDF";
            //printerSettings.PrintToFile = true;
            //printerSettings.PrintFileName = "Documents\\PrintedDocument.pdf";

            //// Specify that the first three pages should be printed. 
            //printerSettings.PrintRange = PrintRange.SomePages;
            //printerSettings.FromPage = 1;
            //printerSettings.ToPage = 3;

            //// Set the number of copies to print. 
            //printerSettings.Copies = 1;
            // Set page orientation to landscape. 
            worksheet1.ActiveView.Orientation = PageOrientation.Portrait;
            // Select paper size. 
            worksheet1.ActiveView.PaperKind = DevExpress.Drawing.Printing.DXPaperKind.Letter;
            worksheet1.ActiveView.Margins.Top = (float)57.0;
            worksheet1.ActiveView.Margins.Bottom = (float)57.0;

            // Access an object that contains print options. 
            WorksheetPrintOptions printOptions = worksheet1.PrintOptions;
            // Do not print gridlines. 
            printOptions.PrintGridlines = false;
            // Scale the worksheet to fit within the width of one page. 
            printOptions.FitToPage = true;
            printOptions.FitToWidth = 1;
            // Print in black and white. 
            printOptions.BlackAndWhite = true;
            // Print a dash instead of a cell error message. 
            printOptions.ErrorsPrintMode = ErrorsPrintMode.Dash;
            // Invoke the Print Preview dialog for the workbook. 

            using (PrintingSystem printingSystem = new PrintingSystem())
            {
                using (PrintableComponentLink link = new PrintableComponentLink(printingSystem))
                {
                    Workbook wb = new Workbook();
                    wb.Worksheets[0].CopyFrom(worksheet1);
                    link.Component = wb;
                    link.CreateDocument();
                    link.ShowPreviewDialog();
                }
            }

        }


        public void GenerateChargeSalesInvoice(string excelFile, int documentId, XPDataView xpDataViewDocumentInfoView, XPDataView xpDataViewSalesHeader, XPDataView xpDataViewSalesViewByStockItem)
        {
            if (excelFile == string.Empty)
                return;

            string strSQL = "SELECT " + McREAD.Utilities.MoreFunctions.GetFields(xpDataViewSalesViewByStockItem) + " FROM SalesViewByStockItem ";
            strSQL += " WHERE DocumentId=" + documentId;
            SelectedData sData;
            if (Enterprise.Controls.Globals.DataSessions != null)
            {
                if (Enterprise.Controls.Globals.DataSessions.SessionCloud != null)
                    sData = Enterprise.Controls.Globals.DataSessions.SessionCloud.ExecuteQuery(strSQL);
                else
                    sData = new Session().ExecuteQuery(strSQL);

                xpDataViewSalesViewByStockItem.LoadData(sData);

            }
            else
                xpDataViewSalesViewByStockItem.LoadData(new Session().ExecuteQuery(strSQL));

            strSQL = "SELECT " + McREAD.Utilities.MoreFunctions.GetFields(xpDataViewDocumentInfoView) + " FROM DocumentInfoView ";
            strSQL += " WHERE DocumentId=" + documentId;


            xpDataViewDocumentInfoView.LoadData(new Session().ExecuteQuery(strSQL));
            DataViewRecord docInfo = null;

            foreach (DataViewRecord dataViewRecord in xpDataViewDocumentInfoView)
            {
                docInfo = dataViewRecord;
                break;
            }
            strSQL = "SELECT " + McREAD.Utilities.MoreFunctions.GetFields(xpDataViewSalesHeader) + " FROM SalesHeaderView ";
            strSQL += " WHERE DocumentId=" + documentId;
            xpDataViewSalesHeader.LoadData(new Session().ExecuteQuery(strSQL));
            DataViewRecord salesHeaderInfo = null;

            foreach (DataViewRecord dataViewRecord in xpDataViewSalesHeader)
            {
                salesHeaderInfo = dataViewRecord;
                break;
            }

            if (System.IO.File.Exists(@excelFile))
            {
                Workbook workbook = new Workbook();
                // Load a workbook from the file. 
                workbook.LoadDocument(@excelFile, DevExpress.Spreadsheet.DocumentFormat.Xlsx);
                // Access a worksheet by its index. 
                Worksheet worksheet1 = workbook.Worksheets["ChargeSalesInvoice"];
                workbook.Worksheets.ActiveWorksheet = worksheet1;

                //Range cellCompanyName = worksheet1.Range["CompanyName"];
                //cellCompanyName.SetValue(Globals.DefaultBranch.BranchName);

                //Range cellAddress1 = worksheet1.Range["Address1"];
                //cellAddress1.SetValue(Globals.DefaultBranch.BranchAddress);
                //CellRange cellAddress2 = worksheet1.Range["Address2"];

                CellRange cellCustomerName = worksheet1.Range["CHI_NameOfBuyer"];
                cellCustomerName.SetValue(Convert.ToString(salesHeaderInfo["NameOfBuyer"]));

                CellRange cellTerms = worksheet1.Range["CHI_PaymentTerms"];
                cellTerms.SetValue(Convert.ToInt32(salesHeaderInfo["PaymentTerms"]));

                CellRange cellBuyerReferenceDoc = worksheet1.Range["CHI_DocReference"];
                cellBuyerReferenceDoc.SetValue(Convert.ToString(salesHeaderInfo["ReferenceDoc2"]));

                CellRange cellDocReceiptDate = worksheet1.Range["CHI_DocReceiptDate"];
                cellDocReceiptDate.SetValue(Convert.ToString(salesHeaderInfo["DocReceiptDate"]));

                CellRange cellTransactionDate = worksheet1.Range["CHI_TransactionDate"];
                cellTransactionDate.SetValue(Convert.ToDateTime(salesHeaderInfo["TransactionDate"]));

                decimal totalPriceTaxExcluded = Convert.ToDecimal(salesHeaderInfo["NetOfVAT"]);
                decimal totalPriceTaxIncluded = Convert.ToDecimal(salesHeaderInfo["GrossAmount"]);
                decimal totalSalesTax = Convert.ToDecimal(salesHeaderInfo["TotalSalesTax"]);
                decimal totalDiscount = Convert.ToDecimal(salesHeaderInfo["TotalDiscount"]);
                decimal totalAmountDue = totalPriceTaxExcluded - totalDiscount;
                decimal addVAT = 0;
                //  if (totalDiscount > 0)
                addVAT = Math.Round(totalAmountDue * Enterprise.Controls.Globals.VAT_OutputRate, 2);

                decimal netSales = totalAmountDue + addVAT;

                CellRange cellTotalPriceTaxIncluded = worksheet1.Range["CHI_TotalPriceTaxIncluded"];
                cellTotalPriceTaxIncluded.SetValue(totalPriceTaxIncluded);

                CellRange cellTotalSalesTax = worksheet1.Range["CHI_TotalSalesTax"];
                cellTotalSalesTax.SetValue(totalSalesTax);

                CellRange cellNetAmount = worksheet1.Range["CHI_NetOfVAT"];
                cellNetAmount.SetValue(Convert.ToDecimal(totalPriceTaxExcluded));

                CellRange cellTotalDiscount = worksheet1.Range["CHI_Discount"];
                cellTotalDiscount.SetValue(Convert.ToDecimal(salesHeaderInfo["TotalDiscount"]));

                CellRange cellTotalAmountDue = worksheet1.Range["CHI_AmountDue"];
                cellTotalAmountDue.SetValue(Convert.ToDecimal(totalAmountDue));

                CellRange cellAddVAT = worksheet1.Range["CHI_AddVAT"];
                cellAddVAT.SetValue(Convert.ToDecimal(addVAT));

                CellRange cellNetSales = worksheet1.Range["CHI_NetSales"];
                cellNetSales.SetValue(Convert.ToDecimal(netSales));

                CellRange cellVATExemptSales = worksheet1.Range["CHI_VATExemptSales"];
                cellVATExemptSales.SetValue(Convert.ToDecimal(salesHeaderInfo["VATExemptSales"]));

                CellRange cellVATableSales = worksheet1.Range["CHI_VATableSales"];
                cellVATableSales.SetValue(Convert.ToDecimal(salesHeaderInfo["VATableSales"]));

                CellRange detail = worksheet1["CHI_SalesDetail"];

                if (xpDataViewSalesViewByStockItem != null)
                {
                    for (int i = 0; i < xpDataViewSalesViewByStockItem.Count; i++)
                    {
                        Cell cell1 = detail[i, 0];
                        cell1.SetValue(Convert.ToDecimal(xpDataViewSalesViewByStockItem[i]["Quantity"]));

                        Cell cell2 = detail[i, 1];
                        cell2.SetValue(Convert.ToString(xpDataViewSalesViewByStockItem[i]["UnitOfMeasure"]).Trim());

                        Cell cell3 = detail[i, 2];
                        cell3.SetValue(Convert.ToString(xpDataViewSalesViewByStockItem[i]["StockDescription"]));

                        Cell cell4 = detail[i, 8];
                        var unitPrice = Convert.ToDecimal(xpDataViewSalesViewByStockItem[i]["UnitPrice"]);
                        cell4.SetValue(unitPrice);

                        //Cell cell5 = detail[i, 1];
                        //cell5.SetValue(Convert.ToDecimal(xpDataViewSalesViewByStockItem[i]["VatAmount"]));

                        Cell cell6 = detail[i, 10];
                        var totalPrice = Convert.ToDecimal(xpDataViewSalesViewByStockItem[i]["TotalPriceTaxIncluded"]);
                        cell6.SetValue(totalPrice);
                    }
                }

                //cellCustomerName.SetValue();
                //Range cellCustomerAddress = worksheet1.Range["CustomerAddress"];

                //string DTRFolder = ".\\";
                //if (System.Configuration.ConfigurationManager.AppSettings["DTRFolder"] != null)
                //{
                //    DTRFolder = Convert.ToString(System.Configuration.ConfigurationManager.AppSettings["DTRFolder"]);
                //}
                //string fileName = DTRFolder + "\\" + "DTR-" + emp.Fullname.Trim() + "-" + period + ".xlsx";


                //using (FileStream stream = new FileStream(fileName,
                //    FileMode.Create, FileAccess.ReadWrite))
                //{
                //    workbook.SaveDocument(stream, DevExpress.Spreadsheet.DocumentFormat.Xlsx);
                //}

                //// Create an object containing printer settings. 
                //PrinterSettings printerSettings = new PrinterSettings();

                //// Define the printer to use. 
                //printerSettings.PrinterName = "Microsoft Print to PDF";
                //printerSettings.PrintToFile = true;
                //printerSettings.PrintFileName = "Documents\\PrintedDocument.pdf";

                //// Specify that the first three pages should be printed. 
                //printerSettings.PrintRange = PrintRange.SomePages;
                //printerSettings.FromPage = 1;
                //printerSettings.ToPage = 3;

                //// Set the number of copies to print. 
                //printerSettings.Copies = 1;
                // Set page orientation to landscape. 

                worksheet1.ActiveView.Orientation = PageOrientation.Portrait;
                // Select paper size. 
                worksheet1.ActiveView.PaperKind = DevExpress.Drawing.Printing.DXPaperKind.Letter;
                worksheet1.ActiveView.Margins.Top = (float)57.0;
                worksheet1.ActiveView.Margins.Bottom = (float)57.0;

                // Access an object that contains print options. 
                WorksheetPrintOptions printOptions = worksheet1.PrintOptions;
                // Do not print gridlines. 
                printOptions.PrintGridlines = false;
                // Scale the worksheet to fit within the width of one page. 
                printOptions.FitToPage = true;
                printOptions.FitToWidth = 1;
                // Print in black and white. 
                printOptions.BlackAndWhite = true;
                // Print a dash instead of a cell error message. 
                printOptions.ErrorsPrintMode = ErrorsPrintMode.Dash;
                // Invoke the Print Preview dialog for the workbook. 

                using (PrintingSystem printingSystem = new PrintingSystem())
                {
                    Workbook wb = new Workbook();
                    wb.Worksheets[0].CopyFrom(worksheet1);
                    using (PrintableComponentLink link = new PrintableComponentLink(printingSystem))
                    {
                        link.Component = wb;
                        link.CreateDocument();
                        link.ShowPreviewDialog();
                    }
                }
            }


        }



        public static void GenerateWaterBillInvoice(string excelFile, DataViewRecord item)
        {
            CultureInfo ci = new CultureInfo("en-us");

            if (excelFile == string.Empty)
                return;

            Workbook workbook = new Workbook();
            // Load a workbook from the file. 
            workbook.LoadDocument(@excelFile, DevExpress.Spreadsheet.DocumentFormat.Xlsx);
            // Access a worksheet by its index. 
            Worksheet worksheet1 = workbook.Worksheets["WaterBill"];

            CellRange cellCompanyName = worksheet1.Range["WB_CompanyName"];
            if (cellCompanyName != null)
            {
                cellCompanyName.SetValue(Globals.DefaultCompany.CompanyName);

                CellRange cellAddress1 = worksheet1.Range["WB_BranchAddress"];
                cellAddress1.SetValue(Globals.DefaultBranch.BranchAddress);
            }
            CellRange cellBranchName = worksheet1.Range["WB_BranchName"];
            //CellRange cellAddress2 = worksheet1.Range["Address2"];
            cellBranchName.SetValue(Globals.DefaultBranch.BranchName);

            CellRange cellBillMonth = worksheet1.Range["WB_BillMonth"];
            //CellRange cellAddress2 = worksheet1.Range["Address2"];
            cellBillMonth.SetValue(Convert.ToString(item["BillMonth"]).ToUpper());


            CellRange cellCustomerName = worksheet1.Range["WB_SubscriberName"];
            cellCustomerName.SetValue(Convert.ToString(item["SubscriberName"]));

            CellRange cellSubscriberAddress = worksheet1.Range["WB_SubscriberAddress"];
            cellSubscriberAddress.SetValue(Convert.ToString(item["Address"]));

            CellRange cellMeterNumber = worksheet1.Range["WB_MeterNumber"];
            cellMeterNumber.SetValue(Convert.ToString(item["MeterNumber"]));

            CellRange cellReadingDate = worksheet1.Range["WB_CurrentReadingDate"];
            cellReadingDate.SetValue(Convert.ToDateTime(item["ReadingDate"]));

            CellRange cellCurrentReading = worksheet1.Range["WB_CurrentReading"];
            cellCurrentReading.SetValue(Convert.ToDouble(item["CurrentReading"]));

            CellRange cellPreviousReadingDate = worksheet1.Range["WB_PreviousReadingDate"];
            cellPreviousReadingDate.SetValue(Convert.ToDateTime(item["PreviousReadingDate"]));

            CellRange cellTotalConsumption = worksheet1.Range["WB_PreviousReading"];
            cellTotalConsumption.SetValue(Convert.ToDouble(item["PreviousReading"]));

            CellRange cellPreviousReading = worksheet1.Range["WB_TotalConsumption"];
            cellPreviousReading.SetValue(Convert.ToDouble(item["TotalConsumption"]));

            CellRange cellCurrentBill = worksheet1.Range["WB_CurrentBill"];
            var currentBill = Convert.ToDouble(item["CurrentBill"]);
            cellCurrentBill.SetValue(currentBill);

            CellRange cellArrears = worksheet1.Range["WB_Arrears"];
            var arrears = Convert.ToDouble(item["Arrears"]);
            cellArrears.SetValue(arrears);

            CellRange cellSurcharge = worksheet1.Range["WB_Surcharge"];
            var Surcharge = Convert.ToDouble(item["Surcharge"]);
            cellSurcharge.SetValue(Surcharge);

            //CellRange cellTax = worksheet1.Range["WB_Tax"];
            //var tax = Convert.ToDouble(item["Tax"]);
            //cellTax.SetValue(tax);

            CellRange cellOtherCharges = worksheet1.Range["WB_OtherCharges"];
            var otherCharges = Convert.ToDouble(item["OtherCharges"]);
            cellOtherCharges.SetValue(otherCharges);

            CellRange cellDiscount = worksheet1.Range["WB_Discount"];
            cellDiscount.SetValue(Convert.ToDouble(item["Discount"]));

            CellRange cellTotalCharges = worksheet1.Range["WB_TotalCharges"];
            cellTotalCharges.SetValue(Convert.ToDouble(item["TotalCharges"]));

            if (Convert.ToDateTime(item["DueDate"]) != DateTime.MinValue)
            {
                CellRange cellDueDate = worksheet1.Range["WB_DueDate"];
                cellDueDate.SetValue(Convert.ToDateTime(item["DueDate"]));
            }

            CellRange cellRemarks = worksheet1.Range["WB_Remarks"];
            var remarks = Convert.ToString(item["Remarks"]);
            cellRemarks.SetValue(remarks);

            CellRange cellBarcode = worksheet1.Range["WB_Barcode"];
            cellBarcode.SetValue(Convert.ToString(item["MeterReadId"]));
            CellRange cellBlockNo = worksheet1.Range["WB_BlockNo"];
            cellBlockNo.SetValue(Convert.ToString(item["BlockNo"]));

            CellRange cellCopyright = worksheet1.Range["WB_Copyright"];
            cellCopyright.SetValue("Water Billing System by McREAD (edmcread@gmail.com) (c)2024");

            CellRange cellDateTimePrinted = worksheet1.Range["WB_DocInfo"];
            cellDateTimePrinted.SetValue("WB#" + Convert.ToString(item["MeterReadId"]) + ", A/R#" + Convert.ToString(item["ARAccountId"]) + ", Subscriber#" + Convert.ToString(item["SubscriberId"]) + ", Printed:" + DateTime.Now.ToString());

            //BarCode barCode = new BarCode();
            //barCode.Symbology = Symbology.UPCA;
            //barCode.CodeText = "https://www.devexpress.com/";
            //barCode.BackColor = Color.White;
            //barCode.ForeColor = Color.Black;
            //barCode.RotationAngle = 0;
            //barCode.CodeBinaryData = Encoding.Default.GetBytes(barCode.CodeText);
            //barCode.Options.QRCode.CompactionMode = QRCodeCompactionMode.Byte;
            //barCode.Options.QRCode.ErrorLevel = QRCodeErrorLevel.Q;
            //barCode.Options.QRCode.ShowCodeText = false;
            //barCode.DpiX = 72;
            //barCode.DpiY = 72;
            //barCode.Module = 2f;

            //System.Drawing.Image img = new Image();

            //worksheet1.Pictures.AddPicture(img);

            //object missing = System.Reflection.Missing.Value;
            //Excel.Range picPosition = GetPicturePosition(); // retrieve the range for picture insert
            //Excel.Pictures p = yourWorksheet.Pictures(missing) as Excel.Pictures;
            //Excel.Picture pic = null;
            //pic = p.Insert(yourImageFilePath, missing);
            //pic.Left = Convert.ToDouble(picPosition.Left);
            //pic.Top = Convert.ToDouble(picPosition.Top);
            //pic.Placement = // Can be any of Excel.XlPlacement.XYZ value
            //                //cellCustomerName.SetValue();
            //Range cellCustomerAddress = worksheet1.Range["CustomerAddress"];

            //string DTRFolder = ".\\";
            //if (System.Configuration.ConfigurationManager.AppSettings["DTRFolder"] != null)
            //{
            //    DTRFolder = Convert.ToString(System.Configuration.ConfigurationManager.AppSettings["DTRFolder"]);
            //}
            //string fileName = DTRFolder + "\\" + "DTR-" + emp.Fullname.Trim() + "-" + period + ".xlsx";


            //using (FileStream stream = new FileStream(fileName,
            //    FileMode.Create, FileAccess.ReadWrite))
            //{
            //    workbook.SaveDocument(stream, DevExpress.Spreadsheet.DocumentFormat.Xlsx);
            //}

            //// Create an object containing printer settings. 
            //PrinterSettings printerSettings = new PrinterSettings();

            //// Define the printer to use. 
            //printerSettings.PrinterName = "Microsoft Print to PDF";
            //printerSettings.PrintToFile = true;
            //printerSettings.PrintFileName = "Documents\\PrintedDocument.pdf";

            //// Specify that the first three pages should be printed. 
            //printerSettings.PrintRange = PrintRange.SomePages;
            //printerSettings.FromPage = 1;
            //printerSettings.ToPage = 3;

            //// Set the number of copies to print. 
            //printerSettings.Copies = 1;
            // Set page orientation to landscape. 
            worksheet1.ActiveView.Orientation = PageOrientation.Portrait;
            // Select paper size. 
            worksheet1.ActiveView.PaperKind = DevExpress.Drawing.Printing.DXPaperKind.Letter;
            worksheet1.ActiveView.Margins.Top = (float)57.0;
            worksheet1.ActiveView.Margins.Bottom = (float)57.0;

            // Access an object that contains print options. 
            WorksheetPrintOptions printOptions = worksheet1.PrintOptions;
            // Do not print gridlines. 
            printOptions.PrintGridlines = false;
            // Scale the worksheet to fit within the width of one page. 
            printOptions.FitToPage = true;
            printOptions.FitToWidth = 1;
            // Print in black and white. 
            printOptions.BlackAndWhite = false;
            // Print a dash instead of a cell error message. 
            printOptions.ErrorsPrintMode = ErrorsPrintMode.Dash;
            // Invoke the Print Preview dialog for the workbook. 

            // PageSettings pageSettings = new PageSettings();
            // pageSettings.PaperSize = new System.Drawing.Printing.PaperSize("1/3 LongBondPaper", 850, 433);

            using (PrintingSystem printingSystem = new PrintingSystem())
            {
                printingSystem.PageSettings.PageSettings.PaperSize = new System.Drawing.Printing.PaperSize("1/3 LongBondPaper", 850, 433);

                using (PrintableComponentLink link = new PrintableComponentLink(printingSystem))
                {
                    Workbook wb = new Workbook();
                    wb.Worksheets[0].CopyFrom(worksheet1);
                    link.Component = wb;
                    link.CreateDocument();
                   // link.Print();
                    //link.ShowPreview();
                     link.ShowPreviewDialog();
                }
            }
            // workbook.Dispose();
        }




    }
}
