using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Drawing;
using System.Data;
using DevExpress.XtraGrid.Views.Grid.ViewInfo;
using DevExpress.XtraGrid.Views.Grid;
using DevExpress.DataAccess.ConnectionParameters;
using DevExpress.DataAccess.Sql;
using DevExpress.XtraReports.UI;
using DevExpress.XtraReports.Configuration;
using McREAD.Utilities;
using DevExpress.Xpo;
using Enterprise.Types.GeneratedTypes.XPO;
using Enterprise.Types.Generated.XPO.Database;
using Enterprise.Types.Generated.XPO.PersonalData;
using DevExpress.XtraPrinting.Preview;
using System.Globalization;
using DevExpress.Spreadsheet;
using DevExpress.Spreadsheet.Drawings;
using DevExpress.XtraPrinting;
using DevExpress.XtraSpreadsheet.API.Native.Implementation;
using ReportDesignExternalTool;
using System.Drawing.Printing;

namespace Enterprise.Controls.Tools
{
    public partial class ReportTool : Enterprise.Controls.DerivedClasses.McControl
    {


        public static List<Thread> threads = new List<Thread>();


        public ReportTool()
        {
            InitializeComponent();

        }

        public void PrintPO(int purchaseOrderId, bool IsViewOnly = true, bool IsDesign =false)
        {
            Stock stock = null;
            PurchaseOrder po = new PurchaseOrder();
            DocumentInfoView poDocInfo = DocumentInfoView.GetByDocumentId(po.DocumentId);
            po = po.Load(purchaseOrderId);
            this.documentInfoViewTableAdapter.Connection = Enterprise.Controls.Globals.DefaultSqlConnection;
            this.pOHeaderViewTableAdapter.Connection = Enterprise.Controls.Globals.DefaultSqlConnection;
            this.purchaseOrderDetailforStockViewTableAdapter.Connection = Enterprise.Controls.Globals.DefaultSqlConnection;
            this.documentInfoViewTableAdapter.FillByDocumentId(this.enterpriseDataset.DocumentInfoView, Convert.ToInt32(po.DocumentId));
            this.pOHeaderViewTableAdapter.FillByPurchaseOrderId(this.enterpriseDataset.POHeaderView, purchaseOrderId);
            this.purchaseOrderDetailforStockViewTableAdapter.FillByPurchaseOrderId(this.enterpriseDataset.PurchaseOrderDetailforStockView, purchaseOrderId);
            foreach (DataRow drv in this.enterpriseDataset.PurchaseOrderDetailforStockView.Rows)
            {
                if (!Convert.IsDBNull(drv["StockId"]))
                {
                    stock = Stock.GetByStockId((int)drv["StockId"]);
                    if (stock != null)
                    {
                        drv["Description"] = stock.Description;
                        drv["Specs"] = stock.Specs;
                    }
                }
                if (!Convert.IsDBNull(drv["StockGenericDescriptionId"]))
                {
                    if ((int)drv["StockGenericDescriptionId"] > 0)
                    {
                        if (Enterprise.Controls.Globals.StockNamingConventionPrefix != null)
                        {

                            var description = Convert.ToString(drv["StockGenericDescriptionBy" + Enterprise.Controls.Globals.StockNamingConventionPrefix.Trim()]);
                            drv["Description"] = description;

                        }
                        else
                        {
                            if (Convert.IsDBNull(drv["Description"]))
                                drv["Description"] = drv["StockGenericDescription"];
                        }
                    }
                }
                if (!Convert.IsDBNull(drv["PackedQty"]))
                {
                    if (Convert.ToDecimal(drv["PackedQty"]) > 0)
                    {
                        // drv["NumberOfItems"] = drv["PackedQty"];
                        //  drv["ItemType"] = drv["StockPackageType"];
                        if (drv["UnitOfMeasure"].ToString().Trim().ToLower() != drv["ItemType"].ToString().Trim().ToLower())
                            drv["Description"] += " (" + drv["NumberOfContents"] + " " + drv["UnitOfMeasure"].ToString().Trim().ToLower() + "/" + drv["ItemType"].ToString().Trim() + ")";
                        drv["UnitCost"] = drv["PackedUnitCost"];
                        drv["TotalCost"] = drv["PackedTotalCost"];
                        // drv["TotalCostTaxExcluded"] = drv["PackedTotalCost"];
                        // drv["TotalCostTaxIncluded"] = drv["PackedTotalCost"];
                    }
                }
                else
                {
                    var qty = drv["Quantity"];
                    drv["NumberOfItems"] = drv["Quantity"];
                    var mqty = drv["NumberOfItems"];

                    drv["ItemType"] = drv["UnitOfMeasure"];
                    // drv["UnitCost"] = drv["UnitCost"];
                    // drv["TotalCost"] = drv["TotalCost"];

                }

            }


            Reports.XtraReport_PurchaseOrder rpt = new Reports.XtraReport_PurchaseOrder();

            bool IsRptCustomized = McREAD.Utilities.CFunctions.RestoreReportLayout(rpt.Name + poDocInfo.HostBranchId.ToString() , rpt, HomeFolder: Enterprise.Controls.Globals.SettingsFolder);

            ReportPrintTool printTool = new ReportPrintTool(rpt);
            printTool.PreviewForm.Tag = poDocInfo.DocNo;
            printTool.PreviewForm.FormClosed += new FormClosedEventHandler(PreviewForm_FormClosed);


            //pageSettings.Landscape = true;

            if (!IsRptCustomized)
            {
                if (this.enterpriseDataset.CashReceiptDetail.Rows.Count > 7)
                {
                    rpt.PageSize = new Size(850, 1100);
                    rpt.PaperKind = DevExpress.Drawing.Printing.DXPaperKind.Letter;
                    rpt.Landscape = false;

                }
                else
                {

                    // rpt.PageSize = new Size(550, 850);
                    rpt.PaperKind = DevExpress.Drawing.Printing.DXPaperKind.Custom;
                    rpt.PageSize = new Size(850, 550);
                    rpt.Landscape = false;
                }
                rpt.Margins.Bottom = 20;
                rpt.Margins.Top = 20;
                rpt.Margins.Left = 25;
                rpt.Margins.Right = 25;
            }
            else
            {

            }
            //rpt.PrintOptions.CopyFrom(printerSettings, pageSettings);

            XRLabel pageFooter = rpt.FindControl("TextPageFooter", true) as XRLabel;
            if (pageFooter != null)
            {
                pageFooter.Text = "Printed: " + DateTime.Now + ", Doc#: " + po.DocumentId;
            }


            rpt.DataSource = (this.enterpriseDataset);


            if (IsDesign)
            {
                ReportDesignTool designTool = new ReportDesignTool(rpt);
                designTool.ShowDesignerDialog();
                McREAD.Utilities.CFunctions.SaveReportLayout(rpt.Name + poDocInfo.HostBranchId.ToString(), rpt, HomeFolder: Enterprise.Controls.Globals.SettingsFolder);
            }
            else
            {
                if (!IsViewOnly)
                    printTool.Print();
                else
                {
                    // Override the Send Pdf command.
                    var commHandler = new Enterprise.Controls.Reports.MyCommandHandler();
                    commHandler.DocLog = poDocInfo;
                    commHandler.contactName = string.Empty;
                    printTool.PrintingSystem.AddCommandHandler(commHandler);

                    printTool.ShowPreviewDialog();
                }
            }


            //frmCrystalViewer crv = new frmCrystalViewer();
            //frmCrystalViewerViewOnly crvView = new frmCrystalViewerViewOnly();
            ////ReportDocument rpt = new ReportDocument();
            //Enterprise.UI.Purchasing.crPurchaseOrderMicrotrade rpt = new Purchasing.crPurchaseOrderMicrotrade();

            ////string filepath = McREAD.Utilities.VBFunctions.OpenFile("Open Crystal Report", "RPT Files|*.rpt", "rpt").FileName;
            ////rpt.Load(global::Enterprise.UI.Properties.Settings.Default.ReportPath + "crPurchaseOrderMicrotrade.rpt");
            //PrinterSettings printerSettings;

            //while (true)
            //{
            //    printerSettings = new PrinterSettings();
            //    //if (printerSettings.PrinterName.Contains("EPSON"))
            //    //{
            //    if (!printerSettings.IsValid)
            //    {
            //        MessageBox.Show("Printer Not Yet Ready. Please Fix", "Printer Error");
            //        printerSettings = null;
            //    }
            //    else
            //        break;
            //    //}
            //    //else
            //    //{
            //    //    MessageBox.Show("Epson Printer Not Yet Ready. Please Fix", "Printer Error");
            //    //  printerSettings = null;

            //    //}

            //}
            //PageSettings pageSettings = new PageSettings();
            //pageSettings.PaperSize = new System.Drawing.Printing.PaperSize("ShortBondPaper", 850, 1100);
            //pageSettings.Landscape = false;

            //if (this.inventoryDataset.PurchaseOrderDetailforStockView.Rows.Count > 7)
            //{
            //}
            //else
            //    // pageSettings.PaperSize = new System.Drawing.Printing.PaperSize("1/2 BondPaper", 850, 550);

            //    pageSettings.Margins.Bottom = 20;
            //pageSettings.Margins.Top = 20;
            //pageSettings.Margins.Left = 25;
            //pageSettings.Margins.Right = 25;
            ////   rpt.SetDataSource(this.ar);
            //if (this.inventoryDataset.PurchaseOrderDetailforStockView.Rows.Count <= 3)
            //{
            //    CrystalDecisions.CrystalReports.Engine.Section Detailsection = rpt.ReportDefinition.Sections["DetailSection1"];
            //    Detailsection.SectionFormat.EnableSuppress = false;
            //}
            //else if (this.inventoryDataset.PurchaseOrderDetailforStockView.Rows.Count > 7)
            //{


            //}
            //// rpt.PrintOptions.DissociatePageSizeAndPrinterPaperSize = true;
            //rpt.PrintOptions.CopyFrom(printerSettings, pageSettings); // false);

            //rpt.SetDataSource(inventoryDataset);
            //crv.ReportSource = rpt;
            //crvView.ReportSource = rpt;
            //if (!IsViewOnly)
            //    rpt.PrintToPrinter(printerSettings, pageSettings, false);
            //else
            //    crvView.ViewReport();
            ////fileLocation = null;
            ////op = null;
            //rpt = null;
            //crv = null;
            //crvView = null;
        }

        public void PrintCashReceipt0(int documentId, bool IsSuppressedCheckInfo, bool IsPrint = false, string reportName = null, bool IsPrintSignature = false, bool IsPreviewPrint = false, ArrayList preApprovePersonnelIds = null, int? preparedByPersonnelId = null, bool IsDesign = false)
        {

            if (!McREAD.Utilities.MoreFunctions.IsInDesignMode())
            {
                try
                {
                    Thread thread = new Thread(() =>
                    {

                        this.voucherHeaderViewTableAdapter.Connection = Enterprise.Controls.Globals.DefaultSqlConnection;
                        this.voucherDetailViewTableAdapter.Connection = Enterprise.Controls.Globals.DefaultSqlConnection;
                        this.documentInfoViewTableAdapter.Connection = Enterprise.Controls.Globals.DefaultSqlConnection;
                        this.managersViewTableAdapter.Connection = Enterprise.Controls.Globals.DefaultSqlConnection;
                        this.cashReceiptViewTableAdapter.Connection = Enterprise.Controls.Globals.DefaultSqlConnection;
                        this.cashReceiptTableAdapter.Connection = Enterprise.Controls.Globals.DefaultSqlConnection;
                        //this.cashReceiptDetailViewTableAdapter.Connection = Enterprise.Controls.Globals.DefaultSqlConnection;



                        int actionTakenId = (int)Enterprise.Types.Enum.DocumentStatusActionTaken.Approved;

                        Session session = new Session();
                        // this.ShowWaitForm();
                        // this.SetWaitFormDescription("Generating Print Document...");
                        CashReceipt cashReceipt = null;
                        cashReceipt = CashReceipt.GetByDocumentId(documentId);

                        DocumentInfoView doclog = DocumentInfoView.GetByDocumentId((int)cashReceipt.DocumentId);

                        XPCollection listOfPersonnelApproved = null;

                        this.documentInfoViewTableAdapter.FillByDocumentId(this.enterpriseDataset.DocumentInfoView, Convert.ToInt32(cashReceipt.DocumentId));

                        DocumentInfoView docInfoRow = DocumentInfoView.GetByDocumentId((int)cashReceipt.DocumentId);// this.enterpriseDataset.DocumentInfoView.Rows[0];

                        // rpt.ReportFooterSectionCheck.SectionFormat.EnableSuppress = IsSuppressedCheckInfo;
                        this.voucherHeaderViewTableAdapter.FillByVoucherId(this.enterpriseDataset.VoucherHeaderView, cashReceipt.VoucherId);
                        // this.voucherDetailViewTableAdapter1.FillByVoucherId(this.enterpriseDataset1.VoucherDetailView, voucherId);
                        this.managersViewTableAdapter.Fill(this.enterpriseDataset.ManagersView);
                        this.cashReceiptViewTableAdapter.FillByVoucherId(this.enterpriseDataset.CashReceiptView, cashReceipt.VoucherId);
                        this.cashReceiptTableAdapter.FillByVoucherId(this.enterpriseDataset.CashReceipt, cashReceipt.VoucherId);
                        // this.cashReceiptViewTableAdapter.FillByVoucherId(this.enterpriseDataset.CashReceiptView, cashReceipt.VoucherId);

                        this.voucherDetailViewTableAdapter.FillByVoucherId(this.enterpriseDataset.VoucherDetailView, cashReceipt.VoucherId);
                        //       if (this.enterpriseDataset.CashReceipt.Rows.Count <= 2)
                        //       {
                        //int cashReceiptId = cashReceipt.CashReceiptId; // Convert.ToInt32(this.enterpriseDataset.CashReceipt.Rows[0]["CashReceiptId"]);

                        this.cashReceiptDetailTableAdapter.FillByCashReceiptId(this.enterpriseDataset.CashReceiptDetail, cashReceipt.CashReceiptId);
                       // this.cashReceiptDetailViewTableAdapter.FillByCashReceiptId(this.enterpriseDataset.CashReceiptDetailView, cashReceipt.CashReceiptId);


                        //     }
                        //  DataRow cashReceiptView = null;
                        DataRow cashReceiptViewRow = null;
                        if (this.enterpriseDataset.CashReceiptView.Rows.Count > 0)
                        {
                            cashReceiptViewRow = this.enterpriseDataset.CashReceiptView.Rows[0] as DataRow;
                            // cashReceiptView = this.enterpriseDataset.CashReceiptView.Rows[0] as DataRow;
                        }


                        foreach (DataRow dr in this.enterpriseDataset.VoucherDetailView)
                        {
                            // VoucherDetail vdtl = VoucherDetail.GetByVoucherDetailId(Convert.ToInt32(dr["VoucherDetailId"]));
                            int accountId = Convert.ToInt32(dr["AccountId"]);
                            ChartOfAccount account = ChartOfAccount.GetByAccountId(accountId);
                            string accname = dr["AccountName"].ToString();
                            Bank bank = Bank.GetBankByAccountId(accountId);

                            if (bank != null)
                            {
                                if (bank.AccountType != null)
                                {
                                    if (bank.AccountType.ToLower().Trim() == "checking")
                                    {
                                        if (bank.AccountNumber != null)
                                            dr["AccountName"] = accname + " - CA#" + bank.AccountNumber;
                                    }
                                    else
                                    {
                                        if (bank.AccountNumber != null)
                                            dr["AccountName"] = accname + " - SA#" + bank.AccountNumber;
                                    }
                                }
                            }

                            VoucherDetail vdtl = VoucherDetail.GetByVoucherDetailId(Convert.ToInt32(dr["VoucherDetailId"]));
                            if (vdtl != null)
                            {
                                //if (vdtl.AccountsPayableId != null)
                                //{
                                //    AccountsPayableTrade apTrade = AccountsPayableTrade.GetByAccountsPayableTradeId(Convert.ToInt32(vdtl.AccountsPayableId));
                                //    if (apTrade != null)
                                //    {
                                //        string providerName = string.Empty;
                                //        //Provider provider = Provider.GetByProviderId((int)apTrade.ProviderId);
                                //        if (voucherHeaderView["Payee"].ToString().ToLower().Trim() != dr["ProviderName"].ToString().ToLower().Trim())
                                //            providerName = dr["ProviderName"].ToString().Trim();

                                //        dr["AccountName"] = accname + "-" + dr["DocNo"].ToString() + " " + providerName + " - " + apTrade.TransactionDate.ToShortDateString() + " - " + apTrade.Reference;

                                //    }
                                //}
                                //if (vdtl.AccountsReceivableId != null)
                                //{
                                //    AccountsReceivableTrade arTrade = AccountsReceivableTrade.GetByAccountsReceivableTradeId((int)vdtl.AccountsReceivableId);
                                //    if (arTrade != null)
                                //    {
                                //        string customerName = string.Empty;
                                //        //customer customer = customer.GetBycustomerId((int)apTrade.customerId);
                                //        if (voucherHeaderView["Payee"].ToString().ToLower().Trim() != dr["CustomerName"].ToString().ToLower().Trim())
                                //            customerName = dr["CustomerName"].ToString().Trim();

                                //        Customer customer = Customer.GetByCustomerId((int)arTrade.CustomerId);
                                //        dr["AccountName"] = accname + dr["AccountName"] + "-" + dr["DocNo"].ToString() + " " + customerName + " - " + arTrade.TransactionDate.ToShortDateString() + " - " + arTrade.Reference;
                                //    }
                                //}

                                if (vdtl.PersonnelId != null)
                                {
                                    dr["PersonnelId"] = vdtl.PersonnelId;
                                    if (account.HasSubsidiary)
                                    {
                                        var person = new Personnel(session);
                                        person = person.Load(Convert.ToInt32(vdtl.PersonnelId));

                                        string remarks = string.Empty;
                                        if (vdtl.Remarks != null)
                                            if (vdtl.Remarks != string.Empty)
                                                remarks = vdtl.Remarks;
                                        var accountName = account.AccountName + " - " + person.PersonName;
                                        accountName += remarks != string.Empty ? " - " + remarks : remarks;


                                        dr["AccountName"] = accountName;
                                        //account.AccountName.Trim() + " - " + person.PersonName.Trim();
                                        person = null;
                                    }
                                }
                                if (vdtl.CustomerId != null)
                                {
                                    dr["CustomerId"] = vdtl.CustomerId;
                                    if (account.HasSubsidiary)
                                    {
                                        var customer = new Customer(session);
                                        customer = customer.Load(Convert.ToInt32(vdtl.CustomerId));
                                        string remarks = string.Empty;
                                        if (vdtl.Remarks != null)
                                            if (vdtl.Remarks != string.Empty)
                                                remarks = vdtl.Remarks;
                                        var accountName = account.AccountName + " - " + customer.CustomerName;
                                        accountName += remarks != string.Empty ? " - " + remarks : remarks;


                                        dr["AccountName"] = accountName;


                                        //dr["AccountName"] = account.AccountName.Trim() + " - " + customer.CustomerName.Trim();
                                        customer = null;
                                    }
                                }

                                if (vdtl.ProviderId != null)
                                {
                                    dr["ProviderId"] = vdtl.ProviderId;
                                    if (account.HasSubsidiary)
                                    {
                                        var provider = new Provider(session);
                                        provider = provider.Load(Convert.ToInt32(vdtl.ProviderId));

                                        string remarks = string.Empty;
                                        if (vdtl.Remarks != null)
                                            if (vdtl.Remarks != string.Empty)
                                                remarks = vdtl.Remarks;
                                        var accountName = account.AccountName + " - " + provider.ProviderName;
                                        accountName += remarks != string.Empty ? " - " + remarks : remarks;


                                        dr["AccountName"] = accountName;

                                        //dr["AccountName"] = account.AccountName.Trim() + " - " + provider.ProviderName.Trim();
                                        provider = null;
                                    }
                                }

                                if (vdtl.ContactId != null)
                                {
                                    dr["ContactId"] = vdtl.ContactId;
                                    if (account.HasSubsidiary)
                                    {
                                        var contact = new Contact(session);
                                        contact = contact.Load(Convert.ToInt32(vdtl.ContactId));

                                        string remarks = string.Empty;
                                        if (vdtl.Remarks != null)
                                            if (vdtl.Remarks != string.Empty)
                                                remarks = vdtl.Remarks;
                                        var accountName = account.AccountName + " - " + contact.ContactName;
                                        accountName += remarks != string.Empty ? " - " + remarks : remarks;


                                        dr["AccountName"] = accountName; //.AccountName.Trim() + " - " + contact.ContactName.Trim();
                                        contact = null;
                                    }
                                }

                                if (vdtl.MemberId != null)
                                    if (vdtl.MemberId > 0)
                                    {
                                        dr["MemberId"] = vdtl.MemberId;
                                        if (account.HasSubsidiary)
                                        {
                                            Enterprise.Types.Generated.XPO.Coop.Member member = null;
                                            member = Enterprise.Types.Generated.XPO.Coop.Member.GetByMemberId(Convert.ToInt32(vdtl.MemberId), session: session);


                                            string remarks = string.Empty;
                                            if (vdtl.Remarks != null)
                                                if (vdtl.Remarks != string.Empty)
                                                    remarks = vdtl.Remarks;
                                            var accountName = account.AccountName + " - " + member.MemberName;
                                            accountName += remarks != string.Empty ? " - " + remarks : remarks;


                                            dr["AccountName"] = accountName;
                                            // dr["AccountName"] = account.AccountName.Trim() + " - " + member.MemberName.Trim();
                                            member = null;
                                        }
                                    }

                                if (vdtl.BranchId != null)
                                    if (vdtl.BranchId > 0)
                                    {
                                        dr["BranchId"] = vdtl.BranchId;
                                        if (account.HasSubsidiary)
                                        {
                                            var branch = new Branch(session);
                                            branch = Branch.GetByBranchId(Convert.ToInt32(vdtl.BranchId), session: session);


                                            string remarks = string.Empty;
                                            if (vdtl.Remarks != null)
                                                if (vdtl.Remarks != string.Empty)
                                                    remarks = vdtl.Remarks;
                                            var accountName = account.AccountName + " - " + branch.BranchCode;
                                            accountName += remarks != string.Empty ? " - " + remarks : remarks;


                                            dr["AccountName"] = accountName; //.AccountName.Trim() + " - " + contact.ContactName.Trim();

                                            //dr["AccountName"] = account.AccountName.Trim() + " - " + branch.BranchName.Trim();
                                            branch = null;
                                        }
                                    }

                                if (vdtl.SubsidiaryAccountId != null)
                                    if (vdtl.SubsidiaryAccountId > 0)
                                    {
                                        dr["SubsidiaryAccountId"] = vdtl.SubsidiaryAccountId;
                                        if (account.HasSubsidiary)
                                        {
                                            Enterprise.Types.GeneratedTypes.XPO.SubsidiaryAccount subsidiaryAccount = null;
                                            subsidiaryAccount = Enterprise.Types.GeneratedTypes.XPO.SubsidiaryAccount.GetBySubsidiaryAccountId(Convert.ToInt32(vdtl.SubsidiaryAccountId), session: session);


                                            string remarks = string.Empty;
                                            if (vdtl.Remarks != null)
                                                if (vdtl.Remarks != string.Empty)
                                                    remarks = vdtl.Remarks;
                                            string accountName = string.Empty;

                                            if (account.AccountName.Contains(subsidiaryAccount.AccountName))
                                                accountName = account.AccountName;
                                            else
                                                accountName = account.AccountName + (subsidiaryAccount != null ? " - " + subsidiaryAccount.AccountName : string.Empty);

                                            accountName += remarks != string.Empty ? " - " + remarks : remarks;


                                            dr["AccountName"] = accountName;
                                            // dr["AccountName"] = account.AccountName.Trim() + " - " + subsidiaryAccount.SubsidiaryAccountName.Trim();
                                            subsidiaryAccount = null;
                                        }
                                    }

                                if (vdtl.AccountsReceivableId != null)
                                {
                                    dr["AccountName"] += AccountsReceivableTrade.GetByReferenceByAccountsReceivableTradeId((int)vdtl.AccountsReceivableId, session: session);
                                    dr["AccountsReceivableId"] = vdtl.AccountsReceivableId;
                                }

                                if (vdtl.AccountsPayableId != null)
                                {
                                    dr["AccountName"] += AccountsPayableTrade.GetByReferenceByAccountsPayableTradeId((int)vdtl.AccountsPayableId, session: session);
                                    dr["AccountsPayableId"] = vdtl.AccountsPayableId;
                                }

                                if (vdtl.AccountsReceivableNonTradeId != null)
                                {
                                    dr["AccountName"] += AccountsReceivableNonTrade.GetByReferenceByAccountsReceivableNonTradeId((int)vdtl.AccountsReceivableNonTradeId, session: session);
                                    dr["AccountsReceivableNonTradeId"] = vdtl.AccountsReceivableNonTradeId;
                                }

                                if (vdtl.AccountsPayableNonTradeId != null)
                                {
                                    dr["AccountName"] += AccountsPayableNonTrade.GetByReferenceByAccountsPayableNonTradeId((int)vdtl.AccountsPayableNonTradeId, session: session);
                                    dr["AccountsPayableNonTradeId"] = vdtl.AccountsPayableNonTradeId;
                                }

                                if (vdtl.Remarks != null)
                                {
                                    if (!dr["AccountName"].ToString().ToLower().Contains(vdtl.Remarks.Trim().ToLower()))
                                    {
                                        dr["AccountName"] += " " + vdtl.Remarks.Trim();
                                        dr["Remarks"] = vdtl.Remarks;
                                    }
                                }

                            }


                        }


                        Reports.XtraReportCashReceipt rpt = new  Reports.XtraReportCashReceipt();

                        bool IsRptCustomized = McREAD.Utilities.CFunctions.RestoreReportLayout(this.Name + doclog.DocCode, rpt, HomeFolder: Enterprise.Controls.Globals.SettingsFolder);

                        var rrNo = rpt.Report.FindControl("xrBarCodeVoucherNo", true);
                        if (rrNo != null)
                            rrNo.Text = docInfoRow.DocNo;

                        XRLabel txtDocCode = rpt.FindControl("txtDocCode", true) as XRLabel;
                        if (txtDocCode != null)
                            txtDocCode.Text = doclog.DocCode + ":";


                        if (cashReceipt.IsCancelled)
                            rpt.AddTextWaterMark("CANCELLED");


                        var allControls = rpt.AllControls<XRLabel>();
                        XRLabel particulars = rpt.FindControl("TextParticulars", true) as XRLabel;

                        //XRLabel txtChkBy = rpt.FindControl("TextCheckBy", true) as XRLabel;

                        XRLabel txtReceivedByName = rpt.FindControl("TextReceivedByName", true) as XRLabel;
                        if (txtReceivedByName != null)
                        {
                            txtReceivedByName.Text = Personnel.GetByPersonnelId(doclog.CreatedBy).FullNameWithMiddleInitial();
                        }

                        //bool isCheckPresent = false;
                        XRLabel txtCheckDetails = rpt.FindControl("TextCheckAmount", true) as XRLabel;
                        XRLabel lblCheckDetails = rpt.FindControl("xrLabelCheckAmount", true) as XRLabel;
                        XRLabel lblCheckNumber = rpt.FindControl("xrLabelCheckNumber", true) as XRLabel;
                        XRLabel lblCheckDate = rpt.FindControl("xrLabelCheckDate", true) as XRLabel;
                        XRCrossBandBox box1 = rpt.FindControl("Box1", true) as XRCrossBandBox;
                        XRLabel lblCheckPayee = rpt.FindControl("xrLabelPayee", true) as XRLabel;
                        // box1.Visible = false;
                        XRControl chkBandTitle = rpt.FindControl("ReportFooterSectionCheck", true) as XRControl;
                        // chkBandTitle.Visible = false;
                        //XRControl chkBandPayee = rpt.FindControl("ReportFooterSectionBank", true) as XRControl;
                        XRControl chkBand = rpt.FindControl("ReportFooterSectionBank", true) as XRControl;
                        XRLine chkLine = rpt.FindControl("xrLineLast", true) as XRLine;
                        if (cashReceiptViewRow != null)
                        {
                            if (!Convert.IsDBNull(cashReceiptViewRow["CheckReceiptId"]))
                                chkBandTitle.Visible = true;
                            else
                                chkBandTitle.Visible = false;
                            if (!Convert.IsDBNull(cashReceiptViewRow["BankDepositId"]))
                                chkBand.Visible = true;
                            else
                                chkBand.Visible = false;
                        }

                        if (lblCheckDetails != null)
                            lblCheckDetails.Visible = false;
                        if (lblCheckNumber != null)
                            lblCheckNumber.Visible = false;
                        if (lblCheckDate != null)
                            lblCheckDate.Visible = false;

                        if (doclog.DocCode == Enterprise.Controls.DocumentTypeCodes.FundTransferDocumentCode)
                        {
                            if (lblCheckDetails != null)
                                lblCheckDetails.Text = "Amount:";
                            if (lblCheckNumber != null)
                                lblCheckNumber.Text = "Ref#:";
                            if (lblCheckDate != null)
                                lblCheckDate.Text = "Date:";
                        }

                        CheckRegister chk = CheckRegister.GetByVoucherId(cashReceipt.VoucherId);

                        if (doclog.DocCode == Enterprise.Controls.DocumentTypeCodes.FundTransferDocumentCode)
                        {
                            chk = null;
                            chkLine.Visible = false;
                            chkBand.Visible = false;
                        }
                        if (chk != null)
                        {
                            box1.Visible = true;
                            chkBandTitle.Visible = true;
                            if (lblCheckDetails != null)
                                lblCheckDetails.Visible = true;
                            if (lblCheckNumber != null)
                                lblCheckNumber.Visible = true;
                            if (lblCheckDate != null)
                                lblCheckDate.Visible = true;


                            chkBand.Visible = true;

                            //isCheckPresent = true;

                            if (txtCheckDetails != null)
                            {
                                txtCheckDetails.Text = string.Format("{0:n2}", chk.CheckAmount);
                            }
                            XRLabel txtCheckNumber = rpt.FindControl("TextCheckNumber", true) as XRLabel;
                            if (txtCheckNumber != null)
                            {
                                txtCheckNumber.Text = chk.CheckNumber;
                            }
                            XRLabel txtCheckDate = rpt.FindControl("TextCheckDate", true) as XRLabel;
                            if (txtCheckDate != null)
                            {
                                txtCheckDate.Text = chk.CheckDate.ToString("MM/dd/yyyy");
                            }
                            XRLabel txtBank = rpt.FindControl("TextBank", true) as XRLabel;
                            if (cashReceiptViewRow != null)
                                if (txtBank != null)
                                {
                                    txtBank.Text = "Bank: " + cashReceiptViewRow["PayingBank"].ToString();
                                }

                        }
                        XRLabel txtAmountInWords = rpt.FindControl("TextAmountInWords", true) as XRLabel;
                        if (txtAmountInWords != null)
                        {
                            txtAmountInWords.Text = "Amount in words: *** " + McREAD.Utilities.CFunctions.changeToWords(Math.Round(Convert.ToDecimal(cashReceipt.Amount), 2).ToString(), pointString: "& ", endStr: " Centavos") + " Only ***";
                        }

                        Personnel preparedByPersonnel = Personnel.GetByPersonnelId(doclog.CreatedBy);


                        if (preparedByPersonnelId != null)
                            preparedByPersonnel = Personnel.GetByPersonnelId(Convert.ToInt32(preparedByPersonnelId));
                        else
                            preparedByPersonnel = Personnel.GetByPersonnelId(Convert.ToInt32(Enterprise.Controls.Globals.LoggedPersonnel.PersonnelId));


                        XRLabel txtPreparedBy = rpt.FindControl("TextReceivedByName", true) as XRLabel;
                        if (txtPreparedBy != null)
                            txtPreparedBy.Text = preparedByPersonnel.FullNameWithMiddleInitial();

                        XRPictureBox sign = rpt.FindControl("PrepareBySign", true) as XRPictureBox;
                        //  DocumentLog docLog = DocumentLog.GetByDocumentId(Convert.ToInt32(cashReceipt.DocumentId));
                        Personnel preparedBy = preparedByPersonnel;// Personnel.GetByPersonnelId(Convert.ToInt32(docLog.CreatedBy));
                        rpt.preparedBy = preparedBy;

                        ReportPrintTool printTool = new ReportPrintTool(rpt);
                        printTool.PreviewForm.Tag = docInfoRow.DocNo;
                        printTool.PreviewForm.FormClosed += new FormClosedEventHandler(PreviewForm_FormClosed);


                        //pageSettings.Landscape = true;

                        if (!IsRptCustomized)
                        {
                            if (this.enterpriseDataset.CashReceiptDetail.Rows.Count > 7)
                            {
                                rpt.PageSize = new Size(850, 1100);
                                rpt.PaperKind = DevExpress.Drawing.Printing.DXPaperKind.Letter;
                                rpt.Landscape = false;

                            }
                            else
                            {

                                // rpt.PageSize = new Size(550, 850);
                                rpt.PaperKind = DevExpress.Drawing.Printing.DXPaperKind.Custom;
                                rpt.PageSize = new Size(850, 550);
                                rpt.Landscape = false;
                            }
                            rpt.Margins.Bottom = 20;
                            rpt.Margins.Top = 20;
                            rpt.Margins.Left = 25;
                            rpt.Margins.Right = 25;
                        }
                        else
                        {

                        }
                        //rpt.PrintOptions.CopyFrom(printerSettings, pageSettings);

                        XRLabel pageFooter = rpt.FindControl("TextPageFooter", true) as XRLabel;
                        if (pageFooter != null)
                        {
                            pageFooter.Text = "Printed: " + DateTime.Now + ", Doc#: " + cashReceipt.DocumentId;
                        }


                        rpt.DataSource = (this.enterpriseDataset);


                        if (IsDesign)
                        {
                            ReportDesignTool designTool = new ReportDesignTool(rpt);
                            designTool.ShowDesignerDialog();
                            McREAD.Utilities.CFunctions.SaveReportLayout(this.Name + docInfoRow.DocCode, rpt, HomeFolder: Enterprise.Controls.Globals.SettingsFolder);
                        }
                        else
                        {
                            if (IsPrint)
                                printTool.Print();
                            else
                            {
                                // Override the Send Pdf command.
                                var commHandler = new Enterprise.Controls.Reports.MyCommandHandler();
                                commHandler.DocLog = docInfoRow;
                                commHandler.contactName = string.Empty;
                                printTool.PrintingSystem.AddCommandHandler(commHandler);

                                printTool.ShowPreviewDialog();
                            }
                        }

                    });
                    thread.SetApartmentState(ApartmentState.STA);
                    thread.Name = $"PrintCashReceipt-{documentId.ToString()}";
                    threads.Add(thread);
                    thread.Start();

                }
                catch (Exception err)
                {
                    Enterprise.Controls.Globals.LogError(err);


                    MessageBox.Show(err.Message);
                }

            }
        }

        public void PrintVoucher(int voucherId, bool IsSuppressedCheckInfo, bool IsPrint = false, string reportName = null, bool IsPrintSignature = false, bool IsPreviewPrint = false, ArrayList preApprovePersonnelIds = null, int? preparedByPersonnelId = null, bool isAllowCancelled = false)
        {
            if (!McREAD.Utilities.MoreFunctions.IsInDesignMode())
            {
                try
                {
                    Thread thread = new Thread(() =>
                    {

                        //Enterprise.Controls.Datasets.AccountingDataSet.DocumentInfoViewDataTable docTable =
                        this.voucherHeaderViewTableAdapter.Connection = Enterprise.Controls.Globals.DefaultSqlConnection;
                        this.voucherDetailViewTableAdapter.Connection = Enterprise.Controls.Globals.DefaultSqlConnection;
                        this.documentInfoViewTableAdapter.Connection = Enterprise.Controls.Globals.DefaultSqlConnection;


                        int actionTakenId = (int)Enterprise.Types.Enum.DocumentStatusActionTaken.Approved;

                        Session session = new Session();
                        // this.ShowWaitForm();
                        // this.SetWaitFormDescription("Generating Print Document...");

                        VoucherHeader voucherHeader = new VoucherHeader();
                        voucherHeader = voucherHeader.Load(voucherId);

                        if (voucherHeader != null)
                        {
                            DocumentLog doclog = DocumentLog.GetByDocumentId(voucherHeader.DocumentId);

                            XPCollection listOfPersonnelApproved = null;
                            this.enterpriseDataset.Clear();


                            this.documentInfoViewTableAdapter.FillByDocumentId(this.enterpriseDataset.DocumentInfoView, Convert.ToInt32(voucherHeader.DocumentId));

                            DocumentInfoView docInfoRow = DocumentInfoView.GetByDocumentId(voucherHeader.DocumentId);

                            this.voucherHeaderViewTableAdapter.FillByVoucherId(this.enterpriseDataset.VoucherHeaderView, voucherId);


                            DataRow voucherHeaderView = this.enterpriseDataset.VoucherHeaderView.Rows[0] as DataRow;

                            this.enterpriseDataset.VoucherDetailView.Rows.Clear();

                            this.voucherDetailViewTableAdapter.FillByVoucherId(this.enterpriseDataset.VoucherDetailView, voucherId);

                            if (!isAllowCancelled)
                            {
                                if (!Convert.IsDBNull(voucherHeaderView["IsCancelled"]))
                                {
                                    if (Convert.ToBoolean(voucherHeaderView["IsCancelled"]))
                                    {
                                    }
                                }
                                bool hasDeletedItems = false;

                                foreach (DataRow drR in this.enterpriseDataset.VoucherDetailView)
                                {
                                    if (!Convert.IsDBNull(drR["IsCancelled"]))
                                    {
                                        if (Convert.ToBoolean(drR["IsCancelled"]))
                                        {
                                            drR.Delete();
                                            hasDeletedItems = true;
                                        }
                                    }
                                }
                                if (hasDeletedItems)
                                    this.enterpriseDataset.VoucherDetailView.AcceptChanges();
                            }

                            foreach (DataRow dr in this.enterpriseDataset.VoucherDetailView)
                            {
                                // VoucherDetail vdtl = VoucherDetail.GetByVoucherDetailId(Convert.ToInt32(dr["VoucherDetailId"]));
                                int accountId = Convert.ToInt32(dr["AccountId"]);
                                ChartOfAccount account = ChartOfAccount.GetByAccountId(accountId);
                                string accname = dr["AccountName"].ToString();
                                Bank bank = Bank.GetBankByAccountId(accountId);

                                if (bank != null)
                                {
                                    if (bank.AccountType != null)
                                    {
                                        if (bank.AccountType.ToLower().Trim() == "checking")
                                        {
                                            if (bank.AccountNumber != null)
                                                dr["AccountName"] = accname + " - CA#" + bank.AccountNumber;
                                        }
                                        else
                                        {
                                            if (bank.AccountNumber != null)
                                                dr["AccountName"] = accname + " - SA#" + bank.AccountNumber;
                                        }
                                    }
                                }

                                VoucherDetail vdtl = VoucherDetail.GetByVoucherDetailId(Convert.ToInt32(dr["VoucherDetailId"]));
                                if (vdtl != null)
                                {
                                    /*
                                    if (vdtl.AccountsPayableId != null)
                                    {
                                        AccountsPayableTrade apTrade = AccountsPayableTrade.GetByAccountsPayableTradeId(Convert.ToInt32(vdtl.AccountsPayableId));
                                        if (apTrade != null)
                                        {
                                            string providerName = string.Empty;
                                            //Provider provider = Provider.GetByProviderId((int)apTrade.ProviderId);
                                            if (voucherHeaderView["Payee"].ToString().ToLower().Trim() != dr["ProviderName"].ToString().ToLower().Trim())
                                                providerName = dr["ProviderName"].ToString().Trim();

                                            dr["AccountName"] = accname + "-" + dr["DocNo"].ToString() + " " + providerName + " - " + apTrade.TransactionDate.ToShortDateString() + " - " + apTrade.Reference;

                                        }
                                    }
                                    if (vdtl.AccountsReceivableId != null)
                                    {
                                        AccountsReceivableTrade arTrade = AccountsReceivableTrade.GetByAccountsReceivableTradeId((int)vdtl.AccountsReceivableId);
                                        if (arTrade != null)
                                        {
                                            string customerName = string.Empty;
                                            //customer customer = customer.GetBycustomerId((int)apTrade.customerId);
                                            if (voucherHeaderView["Payee"].ToString().ToLower().Trim() != dr["CustomerName"].ToString().ToLower().Trim())
                                                customerName = dr["CustomerName"].ToString().Trim();

                                            Customer customer = Customer.GetByCustomerId((int)arTrade.CustomerId);
                                            dr["AccountName"] = accname + dr["AccountName"] + "-" + dr["DocNo"].ToString() + " " + customerName + " - " + arTrade.TransactionDate.ToShortDateString() + " - " + arTrade.Reference;
                                        }
                                    }
                                    */

                                    if (vdtl.PersonnelId != null)
                                    {
                                        dr["PersonnelId"] = vdtl.PersonnelId;
                                        if (account.HasSubsidiary)
                                        {
                                            var person = new Personnel(session);
                                            person = person.Load(Convert.ToInt32(vdtl.PersonnelId));

                                            string remarks = string.Empty;
                                            if (vdtl.Remarks != null)
                                                if (vdtl.Remarks != string.Empty)
                                                    remarks = vdtl.Remarks;
                                            var accountName = account.AccountName + " - " + person.PersonName;
                                            accountName += remarks != string.Empty ? " - " + remarks : remarks;


                                            dr["AccountName"] = accountName;
                                            //account.AccountName.Trim() + " - " + person.PersonName.Trim();
                                            person = null;
                                        }
                                    }
                                    if (vdtl.CustomerId != null)
                                    {
                                        dr["CustomerId"] = vdtl.CustomerId;
                                        if (account.HasSubsidiary)
                                        {
                                            var customer = new Customer(session);
                                            customer = customer.Load(Convert.ToInt32(vdtl.CustomerId));
                                            string remarks = string.Empty;
                                            if (vdtl.Remarks != null)
                                                if (vdtl.Remarks != string.Empty)
                                                    remarks = vdtl.Remarks;
                                            var accountName = account.AccountName + " - " + customer.CustomerName;
                                            accountName += remarks != string.Empty ? " - " + remarks : remarks;


                                            dr["AccountName"] = accountName;


                                            //dr["AccountName"] = account.AccountName.Trim() + " - " + customer.CustomerName.Trim();
                                            customer = null;
                                        }
                                    }

                                    if (vdtl.ProviderId != null)
                                    {
                                        dr["ProviderId"] = vdtl.ProviderId;
                                        if (account.HasSubsidiary)
                                        {
                                            var provider = new Provider(session);
                                            provider = provider.Load(Convert.ToInt32(vdtl.ProviderId));

                                            string remarks = string.Empty;
                                            if (vdtl.Remarks != null)
                                                if (vdtl.Remarks != string.Empty)
                                                    remarks = vdtl.Remarks;
                                            var accountName = account.AccountName + " - " + provider.ProviderName;
                                            accountName += remarks != string.Empty ? " - " + remarks : remarks;


                                            dr["AccountName"] = accountName;

                                            //dr["AccountName"] = account.AccountName.Trim() + " - " + provider.ProviderName.Trim();
                                            provider = null;
                                        }
                                    }

                                    if (vdtl.ContactId != null)
                                    {
                                        dr["ContactId"] = vdtl.ContactId;
                                        if (account.HasSubsidiary)
                                        {
                                            var contact = new Contact(session);
                                            contact = contact.Load(Convert.ToInt32(vdtl.ContactId));

                                            string remarks = string.Empty;
                                            if (vdtl.Remarks != null)
                                                if (vdtl.Remarks != string.Empty)
                                                    remarks = vdtl.Remarks;
                                            var accountName = account.AccountName + " - " + contact.ContactName;
                                            accountName += remarks != string.Empty ? " - " + remarks : remarks;


                                            dr["AccountName"] = accountName; //.AccountName.Trim() + " - " + contact.ContactName.Trim();
                                            contact = null;
                                        }
                                    }

                                    if (vdtl.MemberId != null)
                                        if (vdtl.MemberId > 0)
                                        {
                                            dr["MemberId"] = vdtl.MemberId;
                                            if (account.HasSubsidiary)
                                            {
                                                Enterprise.Types.Generated.XPO.Coop.Member member = null;
                                                member = Enterprise.Types.Generated.XPO.Coop.Member.GetByMemberId(Convert.ToInt32(vdtl.MemberId), session: session);


                                                string remarks = string.Empty;
                                                if (vdtl.Remarks != null)
                                                    if (vdtl.Remarks != string.Empty)
                                                        remarks = vdtl.Remarks;
                                                var accountName = account.AccountName + " - " + member.MemberName;
                                                accountName += remarks != string.Empty ? " - " + remarks : remarks;


                                                dr["AccountName"] = accountName;
                                                // dr["AccountName"] = account.AccountName.Trim() + " - " + member.MemberName.Trim();
                                                member = null;
                                            }
                                        }

                                    if (vdtl.BranchId != null)
                                        if (vdtl.BranchId > 0)
                                        {
                                            dr["BranchId"] = vdtl.BranchId;
                                            if (account.HasSubsidiary)
                                            {
                                                var branch = new Branch(session);
                                                branch = Branch.GetByBranchId(Convert.ToInt32(vdtl.BranchId), session: session);


                                                string remarks = string.Empty;
                                                if (vdtl.Remarks != null)
                                                    if (vdtl.Remarks != string.Empty)
                                                        remarks = vdtl.Remarks;
                                                var accountName = account.AccountName + " - " + branch.BranchCode;
                                                accountName += remarks != string.Empty ? " - " + remarks : remarks;


                                                dr["AccountName"] = accountName; //.AccountName.Trim() + " - " + contact.ContactName.Trim();

                                                //dr["AccountName"] = account.AccountName.Trim() + " - " + branch.BranchName.Trim();
                                                branch = null;
                                            }
                                        }

                                    if (vdtl.SubsidiaryAccountId != null)
                                        if (vdtl.SubsidiaryAccountId > 0)
                                        {
                                            dr["SubsidiaryAccountId"] = vdtl.SubsidiaryAccountId;
                                            if (account.HasSubsidiary)
                                            {
                                                Enterprise.Types.GeneratedTypes.XPO.SubsidiaryAccount subsidiaryAccount = null;
                                                subsidiaryAccount = Enterprise.Types.GeneratedTypes.XPO.SubsidiaryAccount.GetBySubsidiaryAccountId(Convert.ToInt32(vdtl.SubsidiaryAccountId), session: session);


                                                string remarks = string.Empty;
                                                if (vdtl.Remarks != null)
                                                    if (vdtl.Remarks != string.Empty)
                                                        remarks = vdtl.Remarks;
                                                string accountName = string.Empty;

                                                if (account.AccountName.Contains(subsidiaryAccount.AccountName))
                                                    accountName = account.AccountName;
                                                else
                                                    accountName = account.AccountName + (subsidiaryAccount != null ? " - " + subsidiaryAccount.AccountName : string.Empty);

                                                accountName += remarks != string.Empty ? " - " + remarks : remarks;


                                                dr["AccountName"] = accountName;
                                                // dr["AccountName"] = account.AccountName.Trim() + " - " + subsidiaryAccount.SubsidiaryAccountName.Trim();
                                                subsidiaryAccount = null;
                                            }
                                        }

                                    if (vdtl.AccountsReceivableId != null)
                                    {
                                        dr["AccountName"] += AccountsReceivableTrade.GetByReferenceByAccountsReceivableTradeId((int)vdtl.AccountsReceivableId, session: session);
                                        dr["AccountsReceivableId"] = vdtl.AccountsReceivableId;
                                    }

                                    if (vdtl.AccountsPayableId != null)
                                    {
                                        dr["AccountName"] += AccountsPayableTrade.GetByReferenceByAccountsPayableTradeId((int)vdtl.AccountsPayableId, session: session);
                                        dr["AccountsPayableId"] = vdtl.AccountsPayableId;
                                    }

                                    if (vdtl.AccountsReceivableNonTradeId != null)
                                    {
                                        dr["AccountName"] += AccountsReceivableNonTrade.GetByReferenceByAccountsReceivableNonTradeId((int)vdtl.AccountsReceivableNonTradeId, session: session);
                                        dr["AccountsReceivableNonTradeId"] = vdtl.AccountsReceivableNonTradeId;
                                    }

                                    if (vdtl.AccountsPayableNonTradeId != null)
                                    {
                                        dr["AccountName"] += AccountsPayableNonTrade.GetByReferenceByAccountsPayableNonTradeId((int)vdtl.AccountsPayableNonTradeId, session: session);
                                        dr["AccountsPayableNonTradeId"] = vdtl.AccountsPayableNonTradeId;
                                    }

                                    if (vdtl.Remarks != null)
                                    {
                                        if (!dr["AccountName"].ToString().ToLower().Contains(vdtl.Remarks.Trim().ToLower()))
                                        {
                                            dr["AccountName"] += " " + vdtl.Remarks.Trim();
                                            dr["Remarks"] = vdtl.Remarks;
                                        }
                                    }

                                }


                            }



                            Reports.XtraReportVoucher rpt = new Reports.XtraReportVoucher();

                            bool IsRptCustomized = McREAD.Utilities.CFunctions.RestoreReportLayout(this.Name + doclog.DocCode, rpt, HomeFolder: Enterprise.Controls.Globals.SettingsFolder);

                            var rrNo = rpt.FindControl("xrBarCodeVoucherNo", true);
                            if (rrNo != null)
                                rrNo.Text = docInfoRow.DocNo;

                            XRLabel txtDocCode = rpt.FindControl("txtDocCode", true) as XRLabel;
                            txtDocCode.Text = doclog.DocCode + ":";

                            if (voucherHeader.IsCancelled)
                                rpt.AddTextWaterMark("CANCELLED");

                            //frmCrystalViewer crvPrint = new frmCrystalViewer();
                            //frmCrystalViewerViewOnly crvView = new frmCrystalViewerViewOnly();
                            //ReportDocument rpt = new ReportDocument();
                            // string filepath = McREAD.Utilities.VBFunctions.OpenFile("Open Crystal Report", "RPT Files|*.rpt", "rpt").FileName;
                            // rpt.Load(filepath);
                            //if (reportName != null)
                            //    rpt.Load(global::Enterprise.Controls.Properties.Settings.Default.ReportPath + reportName);
                            ////   rpt.Load(global::Enterprise.Controls.Properties.Settings.Default.ReportPath + "rptVoucher2.rpt");
                            //else
                            //    rpt.Load(global::Enterprise.Controls.Properties.Settings.Default.ReportPath + "rptVoucher2.rpt");

                            //var rptClientDoc = rpt.ReportClientDocument;

                            //rpt.PrintOptions.DissociatePageSizeAndPrinterPaperSize = false;
                            //CrystalDecisions.CrystalReports.Engine.Section Checksection = rpt.ReportDefinition.Sections["ReportFooterSectionCheck"];
                            //Checksection.SectionFormat.EnableSuppress = IsSuppressedCheckInfo;
                            //CrystalDecisions.CrystalReports.Engine.Section headersection = rpt.ReportDefinition.Sections["SectionHeader"];
                            var allControls = rpt.AllControls<XRLabel>();
                            XRLabel particulars = rpt.FindControl("TextParticulars", true) as XRLabel;
                            particulars.Text = voucherHeader.Particulars;


                            XRLabel txtChkBy = rpt.FindControl("TextCheckBy", true) as XRLabel;
                            XRLabel txtChkByName = rpt.FindControl("TextCheckedByName", true) as XRLabel;
                            if (txtChkBy != null)
                            {
                                if (!voucherHeader.IsChecked)
                                {

                                    txtChkBy.Visible = false;
                                    txtChkByName.Visible = false;

                                }
                                else
                                {
                                    var CheckedByPersonnelList = Enterprise.Types.GeneratedTypes.XPO.DocumentActionLog.GetPersonnelByActionTakenId(voucherHeader.DocumentId, (int)Enterprise.Types.Enum.DocumentStatusActionTaken.Checked);
                                    if (CheckedByPersonnelList != null)
                                    {
                                        foreach (Enterprise.Types.GeneratedTypes.XPO.DocumentActionLog docActionLog in CheckedByPersonnelList)
                                        {
                                            Personnel CheckedByPersonnel = Personnel.GetByPersonnelId(docActionLog.PersonnelId);
                                            rpt.checkedBy = CheckedByPersonnel;
                                            txtChkByName.Text = CheckedByPersonnel.FullNameWithMiddleInitial();
                                        }
                                    }
                                    txtChkBy.Visible = true;
                                    txtChkByName.Visible = true;
                                }
                            }
                            XRLabel txtRcvdBy = rpt.FindControl("TextReceiveBy", true) as XRLabel;
                            XRLabel txtRcvdByName = rpt.FindControl("TextReceivedByName", true) as XRLabel;

                            XRLabel txtApproveBy = rpt.FindControl("TextApprovedBy", true) as XRLabel;

                            bool isCheckPresent = false;
                            XRLabel txtCheckDetails = rpt.FindControl("TextCheckAmount", true) as XRLabel;
                            XRLabel lblCheckAmount = rpt.FindControl("xrLabelCheckAmount", true) as XRLabel;
                            XRLabel lblCheckNumber = rpt.FindControl("xrLabelCheckNumber", true) as XRLabel;
                            XRLabel lblCheckDate = rpt.FindControl("xrLabelCheckDate", true) as XRLabel;
                            XRCrossBandBox box1 = rpt.FindControl("Box1", true) as XRCrossBandBox;
                            XRLabel lblCheckPayee = rpt.FindControl("xrLabelPayee", true) as XRLabel;
                            box1.Visible = false;
                            XRControl chkBandTitle = rpt.FindControl("ReportFooterSectionCheck1", true) as XRControl;
                            if (chkBandTitle != null)
                                chkBandTitle.Visible = false;
                            XRControl chkBandPayee = rpt.FindControl("ReportFooterSectionCheck2", true) as XRControl;
                            XRControl chkBand = rpt.FindControl("ReportFooterSectionCheck3", true) as XRControl;
                            XRLine chkLine = rpt.FindControl("xrLineLast", true) as XRLine;
                            //chkBand.Visible = false;

                            // CashMovementRegister cashMovement = null;
                            //XPCollection cmrs = CashMovementRegister.GetByVoucherId(voucherHeader.VoucherId, session);
                            //if (cmrs!=null)
                            //{
                            //    foreach(CashMovementRegister cm in cmrs)
                            //    {
                            //        if (cm.CreditAmount > 0)
                            //            cmr = cm;
                            //    }
                            //}
                            if (lblCheckAmount != null)
                                lblCheckAmount.Visible = false;
                            if (lblCheckNumber != null)
                                lblCheckNumber.Visible = false;
                            if (lblCheckDate != null)
                                lblCheckDate.Visible = false;

                            if (doclog.DocCode == Enterprise.Controls.DocumentTypeCodes.FundTransferDocumentCode || doclog.DocCode == Enterprise.Controls.DocumentTypeCodes.PettyCashVoucherDocumentCode)
                            {
                                if (lblCheckAmount != null)
                                    lblCheckAmount.Text = "Amount:";
                                if (lblCheckNumber != null)
                                    lblCheckNumber.Text = "Ref#:";
                                if (lblCheckDate != null)
                                    lblCheckDate.Text = "Date:";
                            }

                            CheckRegister chk = CheckRegister.GetByVoucherId(voucherHeader.VoucherId);

                            if (doclog.DocCode == Enterprise.Controls.DocumentTypeCodes.FundTransferDocumentCode)
                            {
                                chk = null;
                                chkLine.Visible = false;
                                if (chkBand != null)
                                    chkBand.Visible = false;
                            }
                            if (chk != null)
                            {
                                box1.Visible = true;
                                chkBandTitle.Visible = true;
                                if (lblCheckAmount != null)
                                    lblCheckAmount.Visible = true;
                                if (lblCheckNumber != null)
                                    lblCheckNumber.Visible = true;
                                if (lblCheckDate != null)
                                    lblCheckDate.Visible = true;
                                if (chk.Payee.Trim() != voucherHeader.Name.Trim())
                                {
                                    chkBandPayee.Visible = true;
                                    lblCheckPayee.Text = chk.Payee;
                                    // chkBandPayee.Borders = DevExpress.XtraPrinting.BorderSide.Top;
                                    // chkBand.Borders = DevExpress.XtraPrinting.BorderSide.Bottom;
                                    rpt.IsPayee = true;
                                }
                                // else
                                //     chkBand.Borders = DevExpress.XtraPrinting.BorderSide.All;


                                chkBand.Visible = true;

                                isCheckPresent = true;

                                if (txtCheckDetails != null)
                                {
                                    txtCheckDetails.Text = string.Format("{0:n2}", chk.CheckAmount);
                                }
                                XRLabel txtCheckNumber = rpt.FindControl("TextCheckNumber", true) as XRLabel;
                                if (txtCheckNumber != null)
                                {
                                    txtCheckNumber.Text = chk.CheckNumber;
                                }
                                XRLabel txtCheckDate = rpt.FindControl("TextCheckDate", true) as XRLabel;
                                if (txtCheckDate != null)
                                {
                                    txtCheckDate.Text = chk.CheckDate.ToShortDateString();
                                }
                                XRLabel txtBank = rpt.FindControl("TextBank", true) as XRLabel;
                                if (txtBank != null)
                                {
                                    if (doclog.DocCode == Enterprise.Controls.DocumentTypeCodes.PettyCashVoucherDocumentCode)
                                        txtBank.Text = "Source Fund: ";
                                    else
                                        txtBank.Text = "Bank: " + voucherHeaderView["PayingBank"].ToString();
                                }
                                XRLabel txtAmountInWords = rpt.FindControl("TextAmountInWords", true) as XRLabel;
                                if (txtAmountInWords != null)
                                {
                                    txtAmountInWords.Text = "Amount in words: *** " + McREAD.Utilities.CFunctions.changeToWords(Math.Round(Convert.ToDecimal(chk.CheckAmount), 2).ToString(), pointString: "& ", endStr: " Centavos") + " Only ***";
                                }
                            }
                            else
                            {
                                if (chkBand != null)
                                    if (chkBand.Visible)
                                    {
                                        //  if (doclog.DocCode == Enterprise.Controls.DocumentTypeCodes.FundTransferDocumentCode)
                                        //  {
                                        var cmr = CashMovementRegister.GetByVoucherId(voucherHeader.VoucherId);
                                        if (cmr != null)
                                        {
                                            chkBand.Visible = false;
                                            foreach (CashMovementRegister cashMovementRegister in cmr)
                                            {
                                                if (cashMovementRegister.CreditAmount > 0)
                                                {
                                                    chkBandTitle.Visible = true;
                                                    box1.Visible = true;
                                                    chkBand.Visible = true;

                                                    if (lblCheckAmount != null)
                                                        lblCheckAmount.Visible = true;
                                                    if (lblCheckNumber != null)
                                                        lblCheckNumber.Visible = true;
                                                    if (lblCheckDate != null)
                                                        lblCheckDate.Visible = true;

                                                    //var cmrDocLog = DocumentLog.GetByDocumentId(cashMovementRegister.Doc)
                                                    if (txtCheckDetails != null)
                                                    {
                                                        txtCheckDetails.Text = string.Format("{0:n2}", cashMovementRegister.CreditAmount);
                                                    }
                                                    XRLabel txtCheckNumber = rpt.FindControl("TextCheckNumber", true) as XRLabel;
                                                    if (txtCheckNumber != null)
                                                    {
                                                        if (cashMovementRegister.CheckNumber == null)
                                                            txtCheckNumber.Text = voucherHeader.DocReference;
                                                        else
                                                            txtCheckNumber.Text = cashMovementRegister.CheckNumber;

                                                    }
                                                    XRLabel txtCheckDate = rpt.FindControl("TextCheckDate", true) as XRLabel;
                                                    if (txtCheckDate != null)
                                                    {
                                                        txtCheckDate.Text = cashMovementRegister.CashMovementDate.ToShortDateString();
                                                    }
                                                    XRLabel txtBank = rpt.FindControl("TextBank", true) as XRLabel;
                                                    if (txtBank != null)
                                                    {

                                                        txtBank.Text = "Source Fund: " + cashMovementRegister.PayingBank.ToString();
                                                    }
                                                    XRLabel txtAmountInWords = rpt.FindControl("TextAmountInWords", true) as XRLabel;
                                                    if (txtAmountInWords != null)
                                                    {
                                                        txtAmountInWords.Text = "Amount in words: *** " + McREAD.Utilities.CFunctions.changeToWords(Math.Round(Convert.ToDecimal(cashMovementRegister.CreditAmount), 2).ToString(), pointString: "& ", endStr: " Centavos") + " Only ***";
                                                    }

                                                    if (cashMovementRegister != null)
                                                        if (cashMovementRegister.Payee != null)
                                                            if (cashMovementRegister.Payee.Trim() != voucherHeader.Name.Trim())
                                                            {
                                                                lblCheckPayee.Text = cashMovementRegister.Payee;

                                                                chkBandPayee.Visible = true;
                                                                // lblCheckPayee.Text = chk.Payee;
                                                                // chkBandPayee.Borders = DevExpress.XtraPrinting.BorderSide.Top;
                                                                //  chkBand.Borders = DevExpress.XtraPrinting.BorderSide.Bottom;
                                                                rpt.IsPayee = true;
                                                            }
                                                    if (chk != null)
                                                        if (chk.Payee.Trim() != voucherHeader.Name.Trim())
                                                        {
                                                            chkBandPayee.Visible = true;
                                                            lblCheckPayee.Text = chk.Payee;
                                                            // chkBandPayee.Borders = DevExpress.XtraPrinting.BorderSide.Top;
                                                            //  chkBand.Borders = DevExpress.XtraPrinting.BorderSide.Bottom;
                                                            rpt.IsPayee = true;
                                                        }
                                                    // else
                                                    //     chkBand.Borders = DevExpress.XtraPrinting.BorderSide.All;

                                                }

                                            }
                                        }
                                        else
                                        {
                                            chkLine.Visible = false;
                                            chkBand.Visible = false;
                                        }
                                    }
                            }

                            XRLabel txtApprovedBy1 = rpt.FindControl("txtApprovedBy1", true) as XRLabel;
                            XRLabel txtApprovedBy2 = rpt.FindControl("txtApprovedBy2", true) as XRLabel;

                            if (IsPrintSignature || voucherHeader.IsApproved)
                            {
                                listOfPersonnelApproved = Enterprise.Types.GeneratedTypes.XPO.DocumentActionLog.GetPersonnelByActionTakenId(voucherHeader.DocumentId, (int)Enterprise.Types.Enum.DocumentStatusActionTaken.Approved);
                                if (listOfPersonnelApproved != null)
                                {
                                    // XRPictureBox txtApprovedBy1 = rpt.FindControl("xrPictureApprovedBy1", true) as XRPictureBox;
                                    // XRPictureBox txtApprovedBy2 = rpt.FindControl("xrPictureApprovedBy2", true) as XRPictureBox;
                                    int i = 0;
                                    foreach (Enterprise.Types.GeneratedTypes.XPO.DocumentActionLog docActionLog in listOfPersonnelApproved)
                                    {
                                        Personnel approvedByPersonnel = Personnel.GetByPersonnelId(docActionLog.PersonnelId);

                                        if (i == 0)
                                        {
                                            rpt.approvedBy1 = approvedByPersonnel;
                                            // txtApproveBy1.Text = approvedByPersonnel.FullNameWithMiddleInitial();     
                                            if (approvedByPersonnel != null)
                                                if (txtApprovedBy1 != null)
                                                {
                                                    txtApprovedBy1.Text = approvedByPersonnel.FullNameWithMiddleInitial();
                                                    //  txtApprovedBy1.Top = 0;
                                                    // txtApprovedBy1.Left = txtApproveBy1.Left;
                                                }
                                        }
                                        if (i == 1)
                                        {
                                            rpt.approvedBy2 = approvedByPersonnel;
                                            txtApprovedBy2.Text = approvedByPersonnel.FullNameWithMiddleInitial();
                                            if (txtApprovedBy2 != null)
                                            {
                                                // txtApprovedBy2.Top = 0;
                                                //txtApprovedBy2.Left = txtApproveBy2.Left;
                                            }
                                        }
                                        i++;
                                    }

                                    // BlobFieldObject signature = rpt.ReportDefinition.ReportObjects["PictureSignature"] as BlobFieldObject;
                                    //signature.ObjectFormat.
                                    //   signature.ObjectFormat.EnableSuppress = signature.ObjectFormat.EnableSuppress = Enterprise.Controls.Globals.IsSuppressShowingOfVoucherSignature;
                                }

                            }


                            else
                            {
                                if (preApprovePersonnelIds != null)
                                    if (preApprovePersonnelIds.Count > 0)
                                    {
                                        if (preApprovePersonnelIds.Count == 1)
                                        {
                                            Personnel approverPersonnel = Personnel.GetByPersonnelId(Convert.ToInt32(preApprovePersonnelIds[0]));

                                            //XRLabel txtApproveBy1 = rpt.FindControl("txtApprovedBy1", true) as XRLabel;
                                            txtApprovedBy1.Text = approverPersonnel.FullNameWithMiddleInitial();
                                        }
                                        if (preApprovePersonnelIds.Count >= 2)
                                        {
                                            Personnel approverPersonnel = Personnel.GetByPersonnelId(Convert.ToInt32(preApprovePersonnelIds[0]));
                                            Personnel approverPersonnel2 = Personnel.GetByPersonnelId(Convert.ToInt32(preApprovePersonnelIds[1]));

                                            // XRLabel txtApproveBy1 = rpt.FindControl("txtApproveBy1", true) as XRLabel;
                                            if (approverPersonnel != null)
                                                txtApprovedBy1.Text = approverPersonnel.FullNameWithMiddleInitial();

                                            // XRLabel txtApproveBy2 = rpt.FindControl("TextAprovedBy2", true) as XRLabel;
                                            if (approverPersonnel2 != null)
                                                txtApprovedBy2.Text = approverPersonnel2.FullNameWithMiddleInitial();
                                        }
                                    }

                            }

                            Personnel preparedByPersonnel = null;

                            if (preparedByPersonnelId != null)
                                preparedByPersonnel = Personnel.GetByPersonnelId(Convert.ToInt32(preparedByPersonnelId));
                            else
                                preparedByPersonnel = Personnel.GetByPersonnelId(Convert.ToInt32(Enterprise.Controls.Globals.LoggedPersonnel.PersonnelId));


                            XRLabel txtPreparedBy = rpt.FindControl("txtPreparedBy", true) as XRLabel;
                            txtPreparedBy.Text = preparedByPersonnel.FullNameWithMiddleInitial();

                            XRPictureBox sign = rpt.FindControl("PrepareBySign", true) as XRPictureBox;
                            DocumentLog docLog = DocumentLog.GetByDocumentId(Convert.ToInt32(voucherHeader.DocumentId));
                            Personnel preparedBy = preparedByPersonnel;// Personnel.GetByPersonnelId(Convert.ToInt32(docLog.CreatedBy));
                            rpt.preparedBy = preparedBy;


                            /*

                            if (preparedBy != null)
                            {
                                if (preparedBy.Signature != null)
                                {
                                    sign.Image = McREAD.Utilities.CFunctions.ConvertToImage(preparedBy.Signature);
                                    sign.Visible = true;
                                }
                            }

                            rpt.ReportFooterSectionCheck.SectionFormat.EnableSuppress = IsSuppressedCheckInfo;

                            foreach (DataRow row in this.enterpriseDataset.VoucherDetailView)
                            {
                                int accountId = Convert.ToInt32(row["AccountId"]);
                                string accname = row["AccountName"].ToString();
                                Bank bank = Bank.GetBankByAccountId(accountId);

                                if (bank != null)
                                {
                                    if (bank.AccountType != null)
                                    {
                                        if (bank.AccountType.ToLower().Trim() == "checking")
                                        {
                                            if (bank.AccountNumber != null)
                                                row["AccountName"] = accname + " - CA#" + bank.AccountNumber;
                                        }
                                        else
                                        {
                                            if (bank.AccountNumber != null)
                                                row["AccountName"] = accname + " - SA#" + bank.AccountNumber;
                                        }
                                    }
                                }

                                VoucherDetail voucherDetail = VoucherDetail.GetByVoucherDetailId(Convert.ToInt32(row["VoucherDetailId"]));
                                if (voucherDetail != null)
                                {
                                    if (voucherDetail.AccountsPayableId != null)
                                    {
                                        AccountsPayableTrade apTrade = AccountsPayableTrade.GetByAccountsPayableTradeId(Convert.ToInt32(voucherDetail.AccountsPayableId));
                                        if (apTrade != null)
                                        {
                                            string providerName = string.Empty;
                                            //Provider provider = Provider.GetByProviderId((int)apTrade.ProviderId);
                                            if (voucherHeaderView["Payee"].ToString().ToLower().Trim() != row["ProviderName"].ToString().ToLower().Trim())
                                                providerName = row["ProviderName"].ToString().Trim();

                                            row["AccountName"] = accname + "-" + row["DocNo"].ToString() + " " + providerName + " - " + apTrade.TransactionDate.ToShortDateString() + " - " + apTrade.Reference;

                                        }
                                    }
                                    if (voucherDetail.AccountsReceivableId != null)
                                    {
                                        AccountsReceivableTrade arTrade = AccountsReceivableTrade.GetByAccountsReceivableTradeId((int)voucherDetail.AccountsReceivableId);
                                        if (arTrade != null)
                                        {
                                            string customerName = string.Empty;
                                            //customer customer = customer.GetBycustomerId((int)apTrade.customerId);
                                            if (voucherHeaderView["Payee"].ToString().ToLower().Trim() != row["CustomerName"].ToString().ToLower().Trim())
                                                customerName = row["CustomerName"].ToString().Trim();

                                            Customer customer = Customer.GetByCustomerId((int)arTrade.CustomerId);
                                            row["AccountName"] = accname + row["AccountName"] + "-" + row["DocNo"].ToString() + " " + customerName + " - " + arTrade.TransactionDate.ToShortDateString() + " - " + arTrade.Reference;
                                        }
                                    }
                                }
                            }

                            this.cashReceiptViewTableAdapter.FillByVoucherId(this.enterpriseDataset1.CashReceiptView, voucherId);
                            PrinterSettings printerSettings;
                            printerSettings = new PrinterSettings();
                            if (IsPrint)
                            {
                                if (Enterprise.Controls.Properties.Settings.Default.IsPrintEpsonOnly)

                                    while (true)
                                    {
                                        printerSettings = new PrinterSettings();
                                        if (printerSettings.PrinterName.Contains("EPSON"))
                                        {
                                            if (!printerSettings.IsValid)
                                            {
                                                MessageBox.Show("Epson Printer Not Yet Ready or Not Set As Default Printer. Please Fix", "Printer Error");
                                                printerSettings = null;
                                            }
                                            else
                                                break;
                                        }
                                        else
                                        {
                                            if (MessageBox.Show("No Valid Epson printer installed on this machine. Print to default printer?", "Printer Warning", MessageBoxButtons.YesNo) == System.Windows.Forms.DialogResult.Yes)
                                                break;
                                            else
                                                printerSettings = null;

                                        }

                                    }

                            }

                            PageSettings pageSettings = new PageSettings();

                            */

                            ReportPrintTool printTool = new ReportPrintTool(rpt);
                            printTool.PreviewForm.Tag = docInfoRow.DocNo;
                            printTool.PreviewForm.FormClosed += new FormClosedEventHandler(PreviewForm_FormClosed);

                            // ReportPrintTool printTool = new ReportPrintTool(rpt);

                            //pageSettings.Landscape = true;

                            if (!IsRptCustomized)
                            {
                                if (this.enterpriseDataset.VoucherDetailView.Rows.Count > 7)
                                {
                                    rpt.PageSize = new Size(850, 1100);
                                    rpt.PaperKind = DevExpress.Drawing.Printing.DXPaperKind.Letter;
                                    rpt.Landscape = false;
                                }

                                if (isCheckPresent && this.enterpriseDataset.VoucherDetailView.Rows.Count == 7)
                                {
                                    rpt.PageSize = new Size(850, 1100);
                                    //rpt.PageSize =  
                                    rpt.PaperKind = DevExpress.Drawing.Printing.DXPaperKind.Letter;
                                    rpt.Landscape = false;
                                }

                                if (!isCheckPresent && this.enterpriseDataset.VoucherDetailView.Rows.Count < 7)
                                {
                                    rpt.PageSize = new Size(850, 1100);
                                    // rpt.PageSize = new Size(550, 850);
                                    rpt.PaperKind = DevExpress.Drawing.Printing.DXPaperKind.Letter;
                                    rpt.Landscape = false;
                                }
                                else
                                {
                                    rpt.PageSize = new Size(850, 1100);
                                    // rpt.PageSize = new Size(550, 850);
                                    rpt.PaperKind = DevExpress.Drawing.Printing.DXPaperKind.Letter;
                                    rpt.Landscape = false;
                                }

                                rpt.Margins.Bottom = 20;
                                rpt.Margins.Top = 20;
                                rpt.Margins.Left = 25;
                                rpt.Margins.Right = 25;

                            }

                            //rpt.PrintOptions.CopyFrom(printerSettings, pageSettings);

                            XRLabel pageFooter = rpt.FindControl("TextPageFooter", true) as XRLabel;
                            if (pageFooter != null)
                            {
                                pageFooter.Text = "Printed: " + DateTime.Now + ", Doc#: " + voucherHeader.DocumentId;
                            }


                            rpt.DataSource = (this.enterpriseDataset);

                            //if (this.enterpriseDataset.VoucherDetailView.Rows.Count <= 4)
                            //{
                            //    // XRControl chkBand = rpt.FindControl("DetailSectionLast", true) as XRControl;
                            //    chkBand.Visible = true;
                            //}
                            //if (this.enterpriseDataset.VoucherDetailView.Rows.Count > 4 && this.enterpriseDataset.VoucherDetailView.Rows.Count < 8)
                            //{
                            //    // XRControl chkBand = rpt.FindControl("DetailSectionLast", true) as XRControl;
                            //    chkBand.Visible = false;
                            //}

                            if (IsPrint)
                                printTool.Print();
                            else
                            {
                                // Override the Send Pdf command.
                                var commHandler = new Enterprise.Controls.Reports.MyCommandHandler();
                                commHandler.DocLog = docInfoRow;
                                commHandler.contactName = string.Empty;
                                printTool.PrintingSystem.AddCommandHandler(commHandler);

                                printTool.ShowPreviewDialog();
                            }

                        }
                    });
                    thread.SetApartmentState(ApartmentState.STA);
                    thread.Name = Convert.ToInt32(voucherId).ToString();
                    threads.Add(thread);
                    thread.Start();
                }
                catch (Exception err)
                {
                    Enterprise.Controls.Globals.LogError(err);


                    MessageBox.Show(err.Message);
                }
            }

        }

        private void PreviewForm_FormClosed(object sender, EventArgs e)
        {
            try
            {
                var tag = ((PrintPreviewFormEx)sender).Tag;
                foreach (Thread thread in threads)
                {
                    if (thread.Name != null)
                        if (thread.Name.Contains(tag.ToString()))
                        {
                            threads.Remove(thread);
                            thread.Interrupt();
                            break;
                        }
                }
            }
            catch (ThreadInterruptedException exception)
            {



            }
        }





    }
}
