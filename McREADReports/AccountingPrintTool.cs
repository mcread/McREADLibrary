using DevExpress.CodeParser;
using DevExpress.Data.Utils;
using DevExpress.DataAccess.ConnectionParameters;
using DevExpress.DataAccess.Sql;
using DevExpress.Spreadsheet;
using DevExpress.Spreadsheet.Drawings;
using DevExpress.Xpo;
using DevExpress.XtraBars.Ribbon;
using DevExpress.XtraGrid.Views.Grid;
using DevExpress.XtraGrid.Views.Grid.ViewInfo;
using DevExpress.XtraPrinting;
using DevExpress.XtraPrinting.Preview;
using DevExpress.XtraReports.Configuration;
using DevExpress.XtraReports.UI;
using DevExpress.XtraSpreadsheet.API.Native.Implementation;
using Enterprise.Controls.Helpers;
using Enterprise.Reports.Accounting;
using Enterprise.Types.Generated.XPO.Database;
using Enterprise.Types.Generated.XPO.PersonalData;
using Enterprise.Types.GeneratedTypes.XPO;
using McREAD.GlobalClasses;
using McREAD.Interfaces;
using McREAD.Utilities;
using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net.Mail;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.Window;
using VoucherDetail = Enterprise.Types.GeneratedTypes.XPO.VoucherDetail;
using VoucherHeader = Enterprise.Types.GeneratedTypes.XPO.VoucherHeader;

namespace Enterprise.Reports
{
    public partial class AccountingPrintTool : UserControl, IAccountingReports
    {
        // Class level variable
        private readonly PreviewWindowManager _windowManager = new PreviewWindowManager();
        // Add this class-level variable to track window positions
 
        private Point _nextPreviewWindowLocation;
        private const int CASCADE_OFFSET = 30; // Pixel offset between windows
        private const int MARGIN = 20; // Margin from screen edges

        private void ResetCascadePosition()
        {
            // Start from top-right of working area (minus form width)
            int defaultWidth = 1000; // Approximate width of your preview form
            _nextPreviewWindowLocation = new Point(
                Screen.PrimaryScreen.WorkingArea.Right - defaultWidth - MARGIN,
                Screen.PrimaryScreen.WorkingArea.Top + MARGIN);
        }

        private Point GetNextCascadeLocation()
        {
            var location = _nextPreviewWindowLocation;

            // Update position for next window (move DOWN and LEFT)
            _nextPreviewWindowLocation = new Point(
                location.X - CASCADE_OFFSET,
                location.Y + CASCADE_OFFSET);

            // Reset if we're running out of space (left or bottom edge)
            if (_nextPreviewWindowLocation.X < Screen.PrimaryScreen.WorkingArea.Left + MARGIN ||
                _nextPreviewWindowLocation.Y > Screen.PrimaryScreen.WorkingArea.Bottom - 300) // 300 = estimated form height
            {
                ResetCascadePosition();
            }

            return location;
        }




        public AccountingPrintTool()
        {
            InitializeComponent();
        }



        public static List<Thread> threads = new List<Thread>();



        string strKey = "Software\\" + Application.CompanyName + "\\" + Application.ProductName + "\\reports\\";

        #region IAccountingReports Members
        public int DocumentId
        {
            get;
            set;
        }

        public void PreviewARSummary()
        {
            if (!McREAD.Utilities.MoreFunctions.IsInDesignMode())
            {
                Thread thread = new Thread(() =>
                {
                    this.aRTradeSummaryByCustomerMonthYearAccordingToStatementOfAccountViewTableAdapter.Connection = Enterprise.Controls.Globals.DefaultSqlConnection;
                    this.documentInfoViewTableAdapter.Connection = Enterprise.Controls.Globals.DefaultSqlConnection;

                    this.aRTradeSummaryByCustomerMonthYearAccordingToStatementOfAccountViewTableAdapter.Fill(this.accountingDataset1.ARTradeSummaryByCustomerMonthYearAccordingToStatementOfAccountView, Enterprise.Controls.Globals.DefaultBranch.BranchId);
                    this.documentInfoViewTableAdapter.FillByCompanyId(this.accountingDataset1.DocumentInfoView, Enterprise.Controls.Globals.DefaultCompany.CompanyId);
                  
                    Enterprise.Reports.Accounting.XtraReportARSummaryAccordingToSOA rpt = new  Accounting.XtraReportARSummaryAccordingToSOA();
                    // rpt.RestoreReportLayout(rpt.Name);
                    McREAD.Utilities.CFunctions.RestoreReportLayout(this.Name, rpt, HomeFolder: Enterprise.Controls.Globals.SettingsFolder);

                    rpt.PaperKind = DevExpress.Drawing.Printing.DXPaperKind.Custom;
                    //if (this.inventoryDataset1.StockIssuanceDetailView.Count > 5)
                    rpt.PageSize = new Size(850, 1100);
                    //else
                    // rpt.PageSize = new Size(850, 550);
                    rpt.DataSource = this.accountingDataset1;

                    ReportPrintTool printTool = new ReportPrintTool(rpt);
                    //printTool.Print();
                    printTool.ShowRibbonPreviewDialog();
                    //ReportDesignTool designTool = new ReportDesignTool(rpt);
                    //designTool();
                }
                );
                thread.SetApartmentState(ApartmentState.STA);
                thread.Name = "PreviewARSummaryAccordingToSOA";
                threads.Add(thread);
                thread.Start();
            }
        }

        public void PreviewARSummaryAccordingToSOA(DateTime asOfDate, int? yearmonth = null)
        {
            if (!McREAD.Utilities.MoreFunctions.IsInDesignMode())
            {
                Thread thread = new Thread(() =>
            {
                this.aRTradeSummaryByCustomerMonthYearAccordingToStatementOfAccountViewTableAdapter.Connection = Enterprise.Controls.Globals.DefaultSqlConnection;
                this.documentInfoViewTableAdapter.Connection = Enterprise.Controls.Globals.DefaultSqlConnection;

                if (yearmonth == null)
                    this.aRTradeSummaryByCustomerMonthYearAccordingToStatementOfAccountViewTableAdapter.Fill(this.accountingDataset1.ARTradeSummaryByCustomerMonthYearAccordingToStatementOfAccountView, Enterprise.Controls.Globals.DefaultBranch.BranchId);
                else
                    this.aRTradeSummaryByCustomerMonthYearAccordingToStatementOfAccountViewTableAdapter.FillByCutOffMonthYear(this.accountingDataset1.ARTradeSummaryByCustomerMonthYearAccordingToStatementOfAccountView, yearmonth, Enterprise.Controls.Globals.DefaultBranch.BranchId);
                //this.customerViewTableAdapter.Fill(this.accountingDataset1.CustomerView);
                this.documentInfoViewTableAdapter.FillByCompanyId(this.accountingDataset1.DocumentInfoView, Enterprise.Controls.Globals.DefaultCompany.CompanyId);
                Enterprise.Reports.Accounting.XtraReportARSummaryAccordingToSOA rpt = new  Accounting.XtraReportARSummaryAccordingToSOA();
                // rpt.RestoreReportLayout(rpt.Name);\

                if (asOfDate == DateTime.MinValue)
                    asOfDate = DateTime.Now;
                rpt.AsOfDate = asOfDate;
                rpt.xrLabelAsOfDate.Text = "As of : " + asOfDate.ToString("MMMM dd, yyyy");

                McREAD.Utilities.CFunctions.RestoreReportLayout(this.Name, rpt, HomeFolder: Enterprise.Controls.Globals.SettingsFolder);

                rpt.PaperKind = DevExpress.Drawing.Printing.DXPaperKind.Custom;
                //if (this.inventoryDataset1.StockIssuanceDetailView.Count > 5)
                rpt.PageSize = new Size(850, 1100);
                //else
                // rpt.PageSize = new Size(850, 550);
                rpt.DataSource = this.accountingDataset1;

                ReportPrintTool printTool = new ReportPrintTool(rpt);
                //printTool.Print();
                printTool.ShowRibbonPreviewDialog();
                //ReportDesignTool designTool = new ReportDesignTool(rpt);
                //designTool();

            });
                thread.SetApartmentState(ApartmentState.STA);
                thread.Name = "PreviewARSummaryAccordingToSOA";
                threads.Add(thread);
                thread.Start();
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
                            this.accountingDataset1.Clear();


                            this.documentInfoViewTableAdapter.FillByDocumentId(this.accountingDataset1.DocumentInfoView, Convert.ToInt32(voucherHeader.DocumentId));

                            DocumentInfoView docInfoRow = DocumentInfoView.GetByDocumentId(voucherHeader.DocumentId);

                            this.voucherHeaderViewTableAdapter.FillByVoucherId(this.accountingDataset1.VoucherHeaderView, voucherId);


                            DataRow voucherHeaderView = this.accountingDataset1.VoucherHeaderView.Rows[0] as DataRow;

                            this.accountingDataset1.VoucherDetailView.Rows.Clear();

                            this.voucherDetailViewTableAdapter.FillByVoucherId(this.accountingDataset1.VoucherDetailView, voucherId);

                            if (!isAllowCancelled)
                            {
                                if (!Convert.IsDBNull(voucherHeaderView["IsCancelled"]))
                                {
                                    if (Convert.ToBoolean(voucherHeaderView["IsCancelled"]))
                                    {
                                    }
                                }
                                bool hasDeletedItems = false;

                                foreach (DataRow drR in this.accountingDataset1.VoucherDetailView)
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
                                    this.accountingDataset1.VoucherDetailView.AcceptChanges();
                            }

                            foreach (DataRow dr in this.accountingDataset1.VoucherDetailView)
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



                            Enterprise.Reports.Accounting.xrptVoucher rpt = new Accounting.xrptVoucher();
                            bool IsRptCustomized = McREAD.Utilities.CFunctions.RestoreReportLayout(this.Name + doclog.DocCode, rpt, HomeFolder: Enterprise.Controls.Globals.SettingsFolder);

                            var rrNo = rpt.Report.FindControl("xrBarCodeVoucherNo", true);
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

                            foreach (DataRow row in this.accountingDataset1.VoucherDetailView)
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
                                if (this.accountingDataset1.VoucherDetailView.Rows.Count > 7)
                                {
                                    rpt.PageSize = new Size(850, 1100);
                                    rpt.PaperKind = DevExpress.Drawing.Printing.DXPaperKind.Letter;
                                    rpt.Landscape = false;
                                }

                                if (isCheckPresent && this.accountingDataset1.VoucherDetailView.Rows.Count == 7)
                                {
                                    rpt.PageSize = new Size(850, 1100);
                                    //rpt.PageSize =  
                                    rpt.PaperKind = DevExpress.Drawing.Printing.DXPaperKind.Letter;
                                    rpt.Landscape = false;
                                }

                                if (!isCheckPresent && this.accountingDataset1.VoucherDetailView.Rows.Count < 7)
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


                            rpt.DataSource = (this.accountingDataset1);

                            //if (this.accountingDataset1.VoucherDetailView.Rows.Count <= 4)
                            //{
                            //    // XRControl chkBand = rpt.FindControl("DetailSectionLast", true) as XRControl;
                            //    chkBand.Visible = true;
                            //}
                            //if (this.accountingDataset1.VoucherDetailView.Rows.Count > 4 && this.accountingDataset1.VoucherDetailView.Rows.Count < 8)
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

                                printTool.ShowRibbonPreviewDialog();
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

        /*
        public async Task PrintVoucherAsync(int voucherId, bool IsSuppressedCheckInfo, bool IsPrint = false,
    string reportName = null, bool IsPrintSignature = false, bool IsPreviewPrint = false,
    ArrayList preApprovePersonnelIds = null, int? preparedByPersonnelId = null,
    bool isAllowCancelled = false)
        {
            if (McREAD.Utilities.MoreFunctions.IsInDesignMode())
                return;

            try
            {
                await Task.Run(() =>
                {
                    // Create a new thread STA thread for each preview
                    var tcs = new TaskCompletionSource<bool>();
                    var thread = new Thread(async () =>
                    {
                        try
                        {
                            await PrintVoucherOnThreadAsync(voucherId, IsSuppressedCheckInfo, IsPrint,
                                reportName, IsPrintSignature, IsPreviewPrint, preApprovePersonnelIds,
                                preparedByPersonnelId, isAllowCancelled);
                            tcs.SetResult(true);
                        }
                        catch (Exception err) 
                        { 
                            throw err; 
                        }
                    });

                    thread.SetApartmentState(ApartmentState.STA);
                    thread.Name = voucherId.ToString();
                    threads.Add(thread);
                    thread.Start();
                   
                });
            }
            catch (Exception err)
            {
                Enterprise.Controls.Globals.LogError(err);
                MessageBox.Show(err.Message);
            }
        }
        */

        private void PrintVoucherOnThread(int voucherId, bool IsSuppressedCheckInfo,
    bool IsPrint, string reportName, bool IsPrintSignature, bool IsPreviewPrint,
    ArrayList preApprovePersonnelIds, int? preparedByPersonnelId, bool isAllowCancelled,
    TaskCompletionSource<bool> previewShownTcs)
        {
            try
            {
                // 1. Create a NEW dataset for EACH voucher
                var localDataset = new AccountingDataset();

                //if (Enterprise.Controls.Globals.DefaultSqlConnection.State == ConnectionState.Open)
                //    Enterprise.Controls.Globals.DefaultSqlConnection.Close();

                //this.voucherHeaderViewTableAdapter.Connection = Enterprise.Controls.Globals.DefaultSqlConnection;
                //this.voucherDetailViewTableAdapter.Connection = Enterprise.Controls.Globals.DefaultSqlConnection;
                //this.documentInfoViewTableAdapter.Connection = Enterprise.Controls.Globals.DefaultSqlConnection;

                //if (Enterprise.Controls.Globals.DefaultSqlConnection.State == ConnectionState.Closed)
                //    Enterprise.Controls.Globals.DefaultSqlConnection.Open();


                int actionTakenId = (int)Enterprise.Types.Enum.DocumentStatusActionTaken.Approved;
               

                using (UnitOfWork session = new UnitOfWork())
                {
                    VoucherHeader voucherHeader = VoucherHeader.GetByVoucherId(voucherId, session: session);

                    if (voucherHeader != null)
                    {
                        DocumentLog doclog = DocumentLog.GetByDocumentId(voucherHeader.DocumentId, session: session);

                        XPCollection listOfPersonnelApproved = null;

                        localDataset.Clear();

                        Enterprise.Controls.Globals.CopyToDataSet<AccountingDataset>(viewName: "DocumentInfoView", whereClause: $"DocumentId={voucherHeader.DocumentId}", dataSet: ref localDataset, session: session);

                        Enterprise.Controls.Globals.CopyToDataSet<AccountingDataset>(viewName: "VoucherHeaderView", whereClause: $"VoucherId={voucherHeader.VoucherId}", dataSet: ref localDataset, session: session);

                        Enterprise.Controls.Globals.CopyToDataSet<AccountingDataset>(viewName: "VoucherDetailView", whereClause: $"VoucherId={voucherHeader.VoucherId}", dataSet: ref localDataset, session: session);


                        // Async fill operations
                        //this.documentInfoViewTableAdapter.FillByDocumentId(
                        //    localDataset.DocumentInfoView,
                        //    Convert.ToInt32(voucherHeader.DocumentId));

                        DocumentInfoView docInfoRow = DocumentInfoView.GetByDocumentId(voucherHeader.DocumentId);

                     //   this.voucherHeaderViewTableAdapter.FillByVoucherId(
                       //     localDataset.VoucherHeaderView, voucherId);

                        DataRow voucherHeaderView = localDataset.VoucherHeaderView.Rows[0] as DataRow;

                     //   localDataset.VoucherDetailView.Rows.Clear();

                     //   this.voucherDetailViewTableAdapter.FillByVoucherId(
                      //      localDataset.VoucherDetailView, voucherId);

                   

                        if (!isAllowCancelled)
                        {
                            if (!Convert.IsDBNull(voucherHeaderView["IsCancelled"]))
                            {
                                if (Convert.ToBoolean(voucherHeaderView["IsCancelled"]))
                                {
                                    // Cancelled logic
                                }
                            }

                            bool hasDeletedItems = false;
                            foreach (DataRow drR in localDataset.VoucherDetailView)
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
                                localDataset.VoucherDetailView.AcceptChanges();
                        }

                        foreach (DataRow dr in this.accountingDataset1.VoucherDetailView)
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

                        // Process voucher details asynchronously
                        // ProcessVoucherDetails(voucherHeaderView, session);

                        Enterprise.Reports.Accounting.xrptVoucher rpt = new Accounting.xrptVoucher();
                        bool IsRptCustomized = McREAD.Utilities.CFunctions.RestoreReportLayout(
                            this.Name + doclog.DocCode, rpt,
                            HomeFolder: Enterprise.Controls.Globals.SettingsFolder);

                        rpt.SectionHeader.BeforePrint += new DevExpress.XtraReports.UI.BeforePrintEventHandler(rpt.SectionHeader_BeforePrint);
                        rpt.Text1.SizeChanged += new DevExpress.XtraReports.UI.ChangeEventHandler(rpt.Text1_SizeChanged);
                        rpt.Text1.BeforePrint += new DevExpress.XtraReports.UI.BeforePrintEventHandler(rpt.Text1_BeforePrint);
                        rpt.pageHeaderBand1.BeforePrint += new DevExpress.XtraReports.UI.BeforePrintEventHandler(rpt.pageHeaderBand1_BeforePrint);
                        rpt.Text1.PrintOnPage += new DevExpress.XtraReports.UI.PrintOnPageEventHandler(rpt.Text1_PrintOnPage);


                        // Rest of your report setup code...
                        // Note: UI-related operations should remain on the STA thread

                        if (voucherHeader.IsCancelled)
                            rpt.AddTextWaterMark("CANCELLED");

                        var allControls = rpt.AllControls<XRLabel>();
                        XRLabel particulars = rpt.FindControl("TextParticulars", true) as XRLabel;
                        particulars.Text = voucherHeader.Particulars;

                        SubBand subBand = rpt.FindControl("SubBandRelatedDocs", true) as SubBand;

                        XRLabel refDocs = rpt.FindControl("xrLabel_DocRefs", true) as XRLabel;
                        if (refDocs != null)
                        {
                            refDocs.Text = $"Ref#: {voucherHeader.DocReference}";
                            if (voucherHeader.ReferenceDocumentId != null)
                            {
                                subBand.Visible = true;
                                if (voucherHeader.ReferenceDocumentId > 0)
                                {
                                    string name = string.Empty;
                                    DocumentInfoView refDocInfo = DocumentInfoView.GetByDocumentId(Convert.ToInt32(voucherHeader.ReferenceDocumentId));
                                    if (refDocInfo != null)
                                    {
                                        DocumentType docType = DocumentType.GetByDocCode(refDocInfo.DocCode);
                                        if (docType.IsVoucher)
                                        {
                                            VoucherHeader refVoucherHeader = VoucherHeader.GetByDocumentId(refDocInfo.DocumentId);
                                            if (refVoucherHeader != null)
                                            {
                                                name = refVoucherHeader.GetEntityNameByDocType();
                                                refDocs.Text += $"Ref#: {refDocInfo.DocNo}, Date: {refDocInfo.TransactionDate}, Name: {name}";
                                            }
                                        }
                                        else
                                        {
                                            if (docType.DocCode == Enterprise.Controls.DocumentTypeCodes.PurchaseOrderDocumentCode)
                                            {
                                                PurchaseOrder refPurchaseOrderHeader = PurchaseOrder.GetByDocumentId(Convert.ToInt32(refDocInfo.DocumentId));
                                                if (refPurchaseOrderHeader != null)
                                                {
                                                    name = refPurchaseOrderHeader.GetEntityNameByDocType();
                                                    refDocs.Text += $"Ref#: {refDocInfo.DocNo}, Date: {refDocInfo.TransactionDate}, Name: {name}";
                                                }
                                            }
                                            else if (docType.DocCode == Enterprise.Controls.DocumentTypeCodes.ChargeSalesInvoiceDocumentCode || docType.DocCode == Enterprise.Controls.DocumentTypeCodes.CashSalesInvoiceDocumentCode)
                                            {
                                                SalesHeader refSalesInvoiceHeader = SalesHeader.GetByDocumentId(Convert.ToInt32(refDocInfo.DocumentId));
                                                if (refSalesInvoiceHeader != null)
                                                {
                                                    name = refSalesInvoiceHeader.NameOfBuyer;
                                                    refDocs.Text += $"Ref#: {refDocInfo.DocNo}, Date: {refDocInfo.TransactionDate}, Name: {name}";
                                                }
                                            }

                                            else if (docType.DocCode == Enterprise.Controls.DocumentTypeCodes.DeliveryReceiptDocumentCode)
                                            {
                                                Delivery refDeliveryHeader = Delivery.GetByDocumentId(Convert.ToInt32(refDocInfo.DocumentId));
                                                if (refDeliveryHeader != null)
                                                {
                                                    name = refDeliveryHeader.ConsigneeName;
                                                    refDocs.Text += $"Ref#: {refDocInfo.DocNo}, Date: {refDocInfo.TransactionDate}, Name: {name}";
                                                }
                                            }
                                            else if (docType.DocCode == Enterprise.Controls.DocumentTypeCodes.StockReceivingDocumentCode)
                                            {
                                                StockReceipt refStockReceiptHeader = StockReceipt.GetByDocumentId(Convert.ToInt32(refDocInfo.DocumentId));
                                                if (refStockReceiptHeader != null)
                                                {
                                                    name = refStockReceiptHeader.GetEntityNameByDocType();
                                                    refDocs.Text += $"Ref#: {refDocInfo.DocNo}, Date: {refDocInfo.TransactionDate}, Name: {name}";
                                                }
                                            }


                                        }
                                    }
                                }
                            }
                        }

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





                        ReportPrintTool printTool = new ReportPrintTool(rpt);

                        // Create a local reference to the preview form
                        var previewForm = printTool.PreviewRibbonForm;
                        previewForm.Tag = docInfoRow.DocNo;
                        previewForm.Text = docInfoRow.DocNo;
                        previewForm.FormClosed += PreviewRibbonForm_FormClosed;

                        // Set cascaded position
                        previewForm.StartPosition = FormStartPosition.Manual;
                        previewForm.Location = GetNextCascadeLocation();

                        // Optional: Ensure form fits on screen
                        previewForm.Size = new Size(
                            Math.Min(1000, Screen.PrimaryScreen.WorkingArea.Width - MARGIN * 2),
                            Math.Min(700, Screen.PrimaryScreen.WorkingArea.Height - MARGIN * 2));

                        // Approach 1: Use HandleCreated event as a more reliable alternative
                        previewForm.HandleCreated += (s, e) =>
                        {
                            previewShownTcs?.TrySetResult(true);
                        };

                        // Configure layout mode (set this from your UI)
                        _windowManager.LayoutMode = PreviewLayoutMode.Cascaded; // or SideBySide

                        // Let window manager handle positioning
                        _windowManager.AddForm(previewForm);

                        // Approach 2: Or use a timer to check when the form is shown
                        var checkFormShownTimer = new System.Windows.Forms.Timer();
                        checkFormShownTimer.Interval = 100;
                        checkFormShownTimer.Tick += (s, e) =>
                        {
                            if (previewForm.Visible && previewForm.WindowState != FormWindowState.Minimized)
                            {
                                checkFormShownTimer.Stop();
                                previewShownTcs?.TrySetResult(true);
                            }
                        };
                        checkFormShownTimer.Start();



                        if (!IsRptCustomized)
                        {
                            // Page size configuration...
                        }

                        rpt.DataSource = localDataset;

                        if (IsPrint)
                        {
                            printTool.Print();
                            previewShownTcs?.TrySetResult(true);
                        }
                        else
                        {
                            var commHandler = new Enterprise.Controls.Reports.MyCommandHandler
                            {
                                DocLog = docInfoRow,
                                contactName = string.Empty
                            };

                            printTool.PrintingSystem.AddCommandHandler(commHandler);
                            printTool.ShowRibbonPreviewDialog();
                        }
                    }
                }

            }
            catch (Exception ex)
            {
                throw ex;
                //MessageBox.Show("An error occurred while processing voucher details: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }


        private async Task PrintVoucherOnThreadAsync(int voucherId, bool IsSuppressedCheckInfo,
bool IsPrint, string reportName, bool IsPrintSignature, bool IsPreviewPrint,
ArrayList preApprovePersonnelIds, int? preparedByPersonnelId, bool isAllowCancelled,
TaskCompletionSource<bool> previewShownTcs)
        {
            try
            {
                // 1. Create a NEW dataset for EACH voucher
                var localDataset = new AccountingDataset();

                //if (Enterprise.Controls.Globals.DefaultSqlConnection.State == ConnectionState.Open)
                //    Enterprise.Controls.Globals.DefaultSqlConnection.Close();

                //this.voucherHeaderViewTableAdapter.Connection = Enterprise.Controls.Globals.DefaultSqlConnection;
                //this.voucherDetailViewTableAdapter.Connection = Enterprise.Controls.Globals.DefaultSqlConnection;
                //this.documentInfoViewTableAdapter.Connection = Enterprise.Controls.Globals.DefaultSqlConnection;

                //if (Enterprise.Controls.Globals.DefaultSqlConnection.State == ConnectionState.Closed)
                //    Enterprise.Controls.Globals.DefaultSqlConnection.Open();


                int actionTakenId = (int)Enterprise.Types.Enum.DocumentStatusActionTaken.Approved;


                using (UnitOfWork session = new UnitOfWork())
                {
                    VoucherHeader voucherHeader = VoucherHeader.GetByVoucherId(voucherId, session: session);

                    if (voucherHeader != null)
                    {
                        DocumentLog doclog = DocumentLog.GetByDocumentId(voucherHeader.DocumentId, session: session);

                        XPCollection listOfPersonnelApproved = null;

                        localDataset.Clear();

                        await Enterprise.Controls.Globals.CopyToDataSetAsync<AccountingDataset>(viewName: "DocumentInfoView", whereClause: $"DocumentId={voucherHeader.DocumentId}", dataSet: localDataset, session: session);

                        await  Enterprise.Controls.Globals.CopyToDataSetAsync<AccountingDataset>(viewName: "VoucherHeaderView", whereClause: $"VoucherId={voucherHeader.VoucherId}", dataSet: localDataset, session: session);

                        await Enterprise.Controls.Globals.CopyToDataSetAsync<AccountingDataset>(viewName: "VoucherDetailView", whereClause: $"VoucherId={voucherHeader.VoucherId}", dataSet: localDataset, session: session);


                        // Async fill operations
                        //this.documentInfoViewTableAdapter.FillByDocumentId(
                        //    localDataset.DocumentInfoView,
                        //    Convert.ToInt32(voucherHeader.DocumentId));

                        DocumentInfoView docInfoRow = DocumentInfoView.GetByDocumentId(voucherHeader.DocumentId);

                        //   this.voucherHeaderViewTableAdapter.FillByVoucherId(
                        //     localDataset.VoucherHeaderView, voucherId);

                        DataRow voucherHeaderView = localDataset.VoucherHeaderView.Rows[0] as DataRow;

                        //   localDataset.VoucherDetailView.Rows.Clear();

                        //   this.voucherDetailViewTableAdapter.FillByVoucherId(
                        //      localDataset.VoucherDetailView, voucherId);



                        if (!isAllowCancelled)
                        {
                            if (!Convert.IsDBNull(voucherHeaderView["IsCancelled"]))
                            {
                                if (Convert.ToBoolean(voucherHeaderView["IsCancelled"]))
                                {
                                    // Cancelled logic
                                }
                            }

                            bool hasDeletedItems = false;
                            foreach (DataRow drR in localDataset.VoucherDetailView)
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
                                localDataset.VoucherDetailView.AcceptChanges();
                        }

                        foreach (DataRow dr in localDataset.VoucherDetailView)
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

                        // Process voucher details asynchronously
                        // ProcessVoucherDetails(voucherHeaderView, session);

                        Enterprise.Reports.Accounting.xrptVoucher rpt = new Accounting.xrptVoucher();
                        bool IsRptCustomized = McREAD.Utilities.CFunctions.RestoreReportLayout(
                            this.Name + doclog.DocCode, rpt,
                            HomeFolder: Enterprise.Controls.Globals.SettingsFolder);

                        rpt.SectionHeader.BeforePrint += new DevExpress.XtraReports.UI.BeforePrintEventHandler(rpt.SectionHeader_BeforePrint);
                        rpt.Text1.SizeChanged += new DevExpress.XtraReports.UI.ChangeEventHandler(rpt.Text1_SizeChanged);
                        rpt.Text1.BeforePrint += new DevExpress.XtraReports.UI.BeforePrintEventHandler(rpt.Text1_BeforePrint);
                        rpt.pageHeaderBand1.BeforePrint += new DevExpress.XtraReports.UI.BeforePrintEventHandler(rpt.pageHeaderBand1_BeforePrint);
                        rpt.Text1.PrintOnPage += new DevExpress.XtraReports.UI.PrintOnPageEventHandler(rpt.Text1_PrintOnPage);


                        // Rest of your report setup code...
                        // Note: UI-related operations should remain on the STA thread

                        if (voucherHeader.IsCancelled)
                            rpt.AddTextWaterMark("CANCELLED");

                        var allControls = rpt.AllControls<XRLabel>();
                        XRLabel particulars = rpt.FindControl("TextParticulars", true) as XRLabel;
                        particulars.Text = voucherHeader.Particulars;

                        SubBand subBand = rpt.FindControl("SubBandRelatedDocs", true) as SubBand;

                        XRLabel refDocs = rpt.FindControl("xrLabel_DocRefs", true) as XRLabel;
                        if (refDocs != null)
                        {
                            refDocs.Text = $"Ref#: {voucherHeader.DocReference}";
                            if (voucherHeader.ReferenceDocumentId != null)
                            {
                                subBand.Visible = true;
                                if (voucherHeader.ReferenceDocumentId > 0)
                                {
                                    string name = string.Empty;
                                    DocumentInfoView refDocInfo = DocumentInfoView.GetByDocumentId(Convert.ToInt32(voucherHeader.ReferenceDocumentId));
                                    if (refDocInfo != null)
                                    {
                                        DocumentType docType = DocumentType.GetByDocCode(refDocInfo.DocCode);
                                        if (docType.IsVoucher)
                                        {
                                            VoucherHeader refVoucherHeader = VoucherHeader.GetByDocumentId(refDocInfo.DocumentId);
                                            if (refVoucherHeader != null)
                                            {
                                                name = refVoucherHeader.GetEntityNameByDocType();
                                                refDocs.Text += $"Ref#: {refDocInfo.DocNo}, Date: {refDocInfo.TransactionDate}, Name: {name}";
                                            }
                                        }
                                        else
                                        {
                                            if (docType.DocCode == Enterprise.Controls.DocumentTypeCodes.PurchaseOrderDocumentCode)
                                            {
                                                PurchaseOrder refPurchaseOrderHeader = PurchaseOrder.GetByDocumentId(Convert.ToInt32(refDocInfo.DocumentId));
                                                if (refPurchaseOrderHeader != null)
                                                {
                                                    name = refPurchaseOrderHeader.GetEntityNameByDocType();
                                                    refDocs.Text += $"Ref#: {refDocInfo.DocNo}, Date: {refDocInfo.TransactionDate}, Name: {name}";
                                                }
                                            }
                                            else if (docType.DocCode == Enterprise.Controls.DocumentTypeCodes.ChargeSalesInvoiceDocumentCode || docType.DocCode == Enterprise.Controls.DocumentTypeCodes.CashSalesInvoiceDocumentCode)
                                            {
                                                SalesHeader refSalesInvoiceHeader = SalesHeader.GetByDocumentId(Convert.ToInt32(refDocInfo.DocumentId));
                                                if (refSalesInvoiceHeader != null)
                                                {
                                                    name = refSalesInvoiceHeader.NameOfBuyer;
                                                    refDocs.Text += $"Ref#: {refDocInfo.DocNo}, Date: {refDocInfo.TransactionDate}, Name: {name}";
                                                }
                                            }

                                            else if (docType.DocCode == Enterprise.Controls.DocumentTypeCodes.DeliveryReceiptDocumentCode)
                                            {
                                                Delivery refDeliveryHeader = Delivery.GetByDocumentId(Convert.ToInt32(refDocInfo.DocumentId));
                                                if (refDeliveryHeader != null)
                                                {
                                                    name = refDeliveryHeader.ConsigneeName;
                                                    refDocs.Text += $"Ref#: {refDocInfo.DocNo}, Date: {refDocInfo.TransactionDate}, Name: {name}";
                                                }
                                            }
                                            else if (docType.DocCode == Enterprise.Controls.DocumentTypeCodes.StockReceivingDocumentCode)
                                            {
                                                StockReceipt refStockReceiptHeader = StockReceipt.GetByDocumentId(Convert.ToInt32(refDocInfo.DocumentId));
                                                if (refStockReceiptHeader != null)
                                                {
                                                    name = refStockReceiptHeader.GetEntityNameByDocType();
                                                    refDocs.Text += $"Ref#: {refDocInfo.DocNo}, Date: {refDocInfo.TransactionDate}, Name: {name}";
                                                }
                                            }


                                        }
                                    }
                                }
                            }
                        }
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





                        ReportPrintTool printTool = new ReportPrintTool(rpt);

                        // Create a local reference to the preview form
                        var previewForm = printTool.PreviewRibbonForm;
                        previewForm.Tag = docInfoRow.DocNo;
                        previewForm.Text = docInfoRow.DocNo; 
                        previewForm.FormClosed += PreviewRibbonForm_FormClosed;

                        // Set cascaded position
                        previewForm.StartPosition = FormStartPosition.Manual;
                        previewForm.Location = GetNextCascadeLocation();

                        // Optional: Ensure form fits on screen
                        previewForm.Size = new Size(
                            Math.Min(1000, Screen.PrimaryScreen.WorkingArea.Width - MARGIN * 2),
                            Math.Min(700, Screen.PrimaryScreen.WorkingArea.Height - MARGIN * 2));

                        // Approach 1: Use HandleCreated event as a more reliable alternative
                        previewForm.HandleCreated += (s, e) =>
                        {
                            previewShownTcs?.TrySetResult(true);
                        };

                        // Configure layout mode (set this from your UI)
                        _windowManager.LayoutMode = PreviewLayoutMode.Cascaded; // or SideBySide

                        // Let window manager handle positioning
                        _windowManager.AddForm(previewForm);

                        // Approach 2: Or use a timer to check when the form is shown
                        var checkFormShownTimer = new System.Windows.Forms.Timer();
                        checkFormShownTimer.Interval = 100;
                        checkFormShownTimer.Tick += (s, e) =>
                        {
                            if (previewForm.Visible && previewForm.WindowState != FormWindowState.Minimized)
                            {
                                checkFormShownTimer.Stop();
                                previewShownTcs?.TrySetResult(true);
                            }
                        };
                        checkFormShownTimer.Start();



                        if (!IsRptCustomized)
                        {
                            if (localDataset.VoucherDetailView.Rows.Count > 7)
                            {
                                rpt.PageSize = new Size(850, 1100);
                                rpt.PaperKind = DevExpress.Drawing.Printing.DXPaperKind.Letter;
                                rpt.Landscape = false;
                            }

                            if (isCheckPresent && localDataset.VoucherDetailView.Rows.Count == 7)
                            {
                                rpt.PageSize = new Size(850, 1100);
                                //rpt.PageSize =  
                                rpt.PaperKind = DevExpress.Drawing.Printing.DXPaperKind.Letter;
                                rpt.Landscape = false;
                            }

                            if (!isCheckPresent && localDataset.VoucherDetailView.Rows.Count < 7)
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

                        XRLabel pageFooter = rpt.FindControl("TextPageFooter", true) as XRLabel;
                        if (pageFooter != null)
                        {
                            pageFooter.Text = "Printed: " + DateTime.Now + ", Doc#: " + voucherHeader.DocumentId;
                        }


                        rpt.DataSource = localDataset;

                        if (IsPrint)
                        {
                            printTool.Print();
                            previewShownTcs?.TrySetResult(true);
                        }
                        else
                        {
                            var commHandler = new Enterprise.Controls.Reports.MyCommandHandler
                            {
                                DocLog = docInfoRow,
                                contactName = string.Empty
                            };

                            printTool.PrintingSystem.AddCommandHandler(commHandler);
                            printTool.ShowRibbonPreviewDialog();
                        }
                    }
                }

            }
            catch (Exception ex)
            {
                throw ex;
                //MessageBox.Show("An error occurred while processing voucher details: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }



        private async Task ProcessVoucherDetailsAsync(DataRow voucherHeaderView, Session session)
        {
            await Task.Run(() =>
            {

                foreach (DataRow dr in this.accountingDataset1.VoucherDetailView)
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


            });
        }
       

        public async Task PrintVoucherAsync(int voucherId, bool IsSuppressedCheckInfo, bool IsPrint = false,
    string reportName = null, bool IsPrintSignature = false, bool IsPreviewPrint = false,
    ArrayList preApprovePersonnelIds = null, int? preparedByPersonnelId = null,
    bool isAllowCancelled = false, TaskCompletionSource<bool> previewShownTcs = null)
        {
            await Task.Run(() =>
            {
                var thread = new Thread(() =>
                {
                    try
                    {
                        PrintVoucherOnThread(voucherId, IsSuppressedCheckInfo, IsPrint,
                            reportName, IsPrintSignature, IsPreviewPrint,
                            preApprovePersonnelIds, preparedByPersonnelId,
                            isAllowCancelled, previewShownTcs);
                    }
                    catch (Exception err) 
                    {
                        /* handle error */
                        throw err;
                    }
                });

                thread.SetApartmentState(ApartmentState.STA);
                thread.Start();
            });
        }

        public async Task PrintVoucherAsync(Dictionary<string, object> parameters, TaskCompletionSource<bool> previewShownTcs = null)
        {
            await Task.Run( async () =>
            {
               
                var thread = new Thread( async () =>
                {
                    try
                    {
                        int voucherId = Convert.ToInt32(parameters["VoucherId"]);
                        bool isAllowCancelled = parameters.ContainsKey("isAllowCancelled") ? Convert.ToBoolean(parameters["isAllowCancelled"]) : false;
                        bool IsPrint = parameters.ContainsKey("IsPrint") ? Convert.ToBoolean(parameters["IsPrint"]) : false;
                        bool IsPrintSignature = parameters.ContainsKey("IsPrintSignature") ? Convert.ToBoolean(parameters["IsPrintSignature"]) : false;
                        ArrayList preApprovePersonnelIds = parameters.ContainsKey("preApprovePersonnelIds") ? (ArrayList)parameters["preApprovePersonnelIds"] : null;
                        int? preparedByPersonnelId;
                        if (parameters.ContainsKey("preparedByPersonnelId"))
                        {
                            preparedByPersonnelId = Convert.ToInt32(parameters["preparedByPersonnelId"]);
                        }
                        else
                        {
                            preparedByPersonnelId = null;
                        }

                        bool IsSuppressedCheckInfo = parameters.ContainsKey("IsSuppressedCheckInfo") ? Convert.ToBoolean(parameters["IsSuppressedCheckInfo"]) : false;
                        string reportName = parameters.ContainsKey("ReportName") ? Convert.ToString(parameters["ReportName"]) : null;
                        bool IsPreviewPrint = parameters.ContainsKey("IsPreviewPrint") ? Convert.ToBoolean(parameters["IsPreviewPrint"]) : false;

                        await PrintVoucherOnThreadAsync(voucherId, IsSuppressedCheckInfo, IsPrint,
                            reportName, IsPrintSignature, IsPreviewPrint,
                            preApprovePersonnelIds, preparedByPersonnelId,
                            isAllowCancelled, previewShownTcs);
                    }
                    catch (Exception err)
                    {
                        /* handle error */
                        throw err;
                    }
                });

                thread.SetApartmentState(ApartmentState.STA);
                thread.Start();
            });
        }

        /*
                private void PrintVoucherOnThread(int voucherId, bool IsSuppressedCheckInfo,
            bool IsPrint, string reportName, bool IsPrintSignature, bool IsPreviewPrint,
            ArrayList preApprovePersonnelIds, int? preparedByPersonnelId, bool isAllowCancelled,
            TaskCompletionSource<bool> previewShownTcs)
                {
                    // ... existing setup code ...

                    ReportPrintTool printTool = new ReportPrintTool(rpt);

                    // Hook into the Shown event instead of FormClosed
                    printTool.PreviewForm.Shown += (sender, e) =>
                    {
                        previewShownTcs?.SetResult(true); // Signal that form is shown
                    };

                    if (IsPrint)
                    {
                        printTool.Print();
                        previewShownTcs?.SetResult(true); // For print mode, complete immediately
                    }
                    else
                    {
                        printTool.ShowRibbonPreviewDialog(); // This will trigger Shown event
                    }
                }
        */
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

        private void PreviewRibbonForm_FormClosed(object sender, EventArgs e)
        {
            try
            {
                var tag = ((PrintPreviewRibbonFormEx)sender).Tag;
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

        public void PrintCashReceipt(int documentId, bool IsSuppressedCheckInfo, bool IsPrint = false, string reportName = null, bool IsPrintSignature = false, bool IsPreviewPrint = false, ArrayList preApprovePersonnelIds = null, int? preparedByPersonnelId = null, bool IsDesign = false)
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



                        int actionTakenId = (int)Enterprise.Types.Enum.DocumentStatusActionTaken.Approved;

                        Session session = new Session();
                        // this.ShowWaitForm();
                        // this.SetWaitFormDescription("Generating Print Document...");
                        CashReceipt cashReceipt = null;
                        cashReceipt = CashReceipt.GetByDocumentId(documentId);

                        DocumentInfoView doclog = DocumentInfoView.GetByDocumentId((int)cashReceipt.DocumentId);

                        XPCollection listOfPersonnelApproved = null;

                        this.documentInfoViewTableAdapter.FillByDocumentId(this.accountingDataset1.DocumentInfoView, Convert.ToInt32(cashReceipt.DocumentId));


                        DocumentInfoView docInfoRow = DocumentInfoView.GetByDocumentId((int)cashReceipt.DocumentId);// this.accountingDataset1.DocumentInfoView.Rows[0];


                        // rpt.ReportFooterSectionCheck.SectionFormat.EnableSuppress = IsSuppressedCheckInfo;
                        this.voucherHeaderViewTableAdapter.FillByVoucherId(this.accountingDataset1.VoucherHeaderView, cashReceipt.VoucherId);
                        // this.voucherDetailViewTableAdapter1.FillByVoucherId(this.enterpriseDataset1.VoucherDetailView, voucherId);
                        this.managersViewTableAdapter.Fill(this.accountingDataset1.ManagersView);
                        this.cashReceiptViewTableAdapter.FillByVoucherId(this.accountingDataset1.CashReceiptView, cashReceipt.VoucherId);
                        this.cashReceiptTableAdapter.FillByVoucherId(this.accountingDataset1.CashReceipt, cashReceipt.VoucherId);
                        // this.cashReceiptViewTableAdapter.FillByVoucherId(this.accountingDataset1.CashReceiptView, cashReceipt.VoucherId);

                        this.voucherDetailViewTableAdapter.FillByVoucherId(this.accountingDataset1.VoucherDetailView, cashReceipt.VoucherId);
                        //       if (this.accountingDataset1.CashReceipt.Rows.Count <= 2)
                        //       {
                        //int cashReceiptId = cashReceipt.CashReceiptId; // Convert.ToInt32(this.accountingDataset1.CashReceipt.Rows[0]["CashReceiptId"]);

                        this.cashReceiptDetailTableAdapter.FillByCashReceiptId(this.accountingDataset1.CashReceiptDetail, cashReceipt.CashReceiptId);

                        //     }
                        //  DataRow cashReceiptView = null;
                        DataRow cashReceiptViewRow = null;
                        if (this.accountingDataset1.CashReceiptView.Rows.Count > 0)
                        {
                            cashReceiptViewRow = this.accountingDataset1.CashReceiptView.Rows[0] as DataRow;
                            // cashReceiptView = this.accountingDataset1.CashReceiptView.Rows[0] as DataRow;
                        }


                        foreach (DataRow dr in this.accountingDataset1.VoucherDetailView)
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


                        Enterprise.Reports.Accounting.xrptCashReceipt rpt = new  Accounting.xrptCashReceipt();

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
                            if (this.accountingDataset1.CashReceiptDetail.Rows.Count > 7)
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


                        rpt.DataSource = (this.accountingDataset1);


                        if (IsDesign)
                        {
                            ReportDesignTool designTool = new ReportDesignTool(rpt);
                            designTool.ShowRibbonDesignerDialog();
                            if (MessageBox.Show("Do you want to save the Report Template?", "Save Report Template", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)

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

                                printTool.ShowRibbonPreviewDialog();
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
                        this.cashReceiptDetailViewTableAdapter.Connection = Enterprise.Controls.Globals.DefaultSqlConnection;



                        int actionTakenId = (int)Enterprise.Types.Enum.DocumentStatusActionTaken.Approved;

                        Session session = new Session();
                        // this.ShowWaitForm();
                        // this.SetWaitFormDescription("Generating Print Document...");
                        CashReceipt cashReceipt = null;
                        cashReceipt = CashReceipt.GetByDocumentId(documentId);

                        DocumentInfoView doclog = DocumentInfoView.GetByDocumentId((int)cashReceipt.DocumentId);

                        XPCollection listOfPersonnelApproved = null;

                        this.documentInfoViewTableAdapter.FillByDocumentId(this.accountingDataset1.DocumentInfoView, Convert.ToInt32(cashReceipt.DocumentId));


                        DocumentInfoView docInfoRow = DocumentInfoView.GetByDocumentId((int)cashReceipt.DocumentId);// this.accountingDataset1.DocumentInfoView.Rows[0];


                        // rpt.ReportFooterSectionCheck.SectionFormat.EnableSuppress = IsSuppressedCheckInfo;
                        this.voucherHeaderViewTableAdapter.FillByVoucherId(this.accountingDataset1.VoucherHeaderView, cashReceipt.VoucherId);
                        // this.voucherDetailViewTableAdapter1.FillByVoucherId(this.enterpriseDataset1.VoucherDetailView, voucherId);
                        this.managersViewTableAdapter.Fill(this.accountingDataset1.ManagersView);
                        this.cashReceiptViewTableAdapter.FillByVoucherId(this.accountingDataset1.CashReceiptView, cashReceipt.VoucherId);
                        this.cashReceiptTableAdapter.FillByVoucherId(this.accountingDataset1.CashReceipt, cashReceipt.VoucherId);
                        // this.cashReceiptViewTableAdapter.FillByVoucherId(this.accountingDataset1.CashReceiptView, cashReceipt.VoucherId);

                        this.voucherDetailViewTableAdapter.FillByVoucherId(this.accountingDataset1.VoucherDetailView, cashReceipt.VoucherId);
                        //       if (this.accountingDataset1.CashReceipt.Rows.Count <= 2)
                        //       {
                        //int cashReceiptId = cashReceipt.CashReceiptId; // Convert.ToInt32(this.accountingDataset1.CashReceipt.Rows[0]["CashReceiptId"]);

                        this.cashReceiptDetailTableAdapter.FillByCashReceiptId(this.accountingDataset1.CashReceiptDetail, cashReceipt.CashReceiptId);
                        this.cashReceiptDetailViewTableAdapter.FillByCashReceiptId(this.accountingDataset1.CashReceiptDetailView, cashReceipt.CashReceiptId);


                        //     }
                        //  DataRow cashReceiptView = null;
                        DataRow cashReceiptViewRow = null;
                        if (this.accountingDataset1.CashReceiptView.Rows.Count > 0)
                        {
                            cashReceiptViewRow = this.accountingDataset1.CashReceiptView.Rows[0] as DataRow;
                            // cashReceiptView = this.accountingDataset1.CashReceiptView.Rows[0] as DataRow;
                        }


                        foreach (DataRow dr in this.accountingDataset1.VoucherDetailView)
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


                        Enterprise.Reports.Accounting.xrptCashReceipt0 rpt = new  Accounting.xrptCashReceipt0();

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
                            if (this.accountingDataset1.CashReceiptDetail.Rows.Count > 7)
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


                        rpt.DataSource = (this.accountingDataset1);
                       
                            if (IsDesign)
                            {
                                ReportDesignTool designTool = new ReportDesignTool(rpt);
                                designTool.ShowRibbonDesignerDialog();
                                if (MessageBox.Show("Do you want to save the Report Template?", "Save Report Template", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)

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

                                    printTool.ShowRibbonPreviewDialog();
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

        public byte[] PrintCashReceipt(int documentId, bool IsSuppressedCheckInfo, bool IsPrint = false, string reportName = null, bool IsPrintSignature = false, bool IsPreviewPrint = false, ArrayList preApprovePersonnelIds = null, int? preparedByPersonnelId = null, bool IsDesign = false, bool IsOutputAsByteStream = false, string EmailAddress = null)
        {
            if (!McREAD.Utilities.MoreFunctions.IsInDesignMode())
            {
                try
                {
                    // Run the report generation in a separate task
                    //Task<byte[]> pdfBytes = Task.Run(() =>
                    //{

                    this.voucherHeaderViewTableAdapter.Connection = Enterprise.Controls.Globals.DefaultSqlConnection;
                    this.voucherDetailViewTableAdapter.Connection = Enterprise.Controls.Globals.DefaultSqlConnection;
                    this.documentInfoViewTableAdapter.Connection = Enterprise.Controls.Globals.DefaultSqlConnection;
                    this.managersViewTableAdapter.Connection = Enterprise.Controls.Globals.DefaultSqlConnection;
                    this.cashReceiptViewTableAdapter.Connection = Enterprise.Controls.Globals.DefaultSqlConnection;
                    this.cashReceiptTableAdapter.Connection = Enterprise.Controls.Globals.DefaultSqlConnection;
                    this.cashReceiptDetailViewTableAdapter.Connection = Enterprise.Controls.Globals.DefaultSqlConnection;



                    int actionTakenId = (int)Enterprise.Types.Enum.DocumentStatusActionTaken.Approved;

                    Session session = new Session();
                    // this.ShowWaitForm();
                    // this.SetWaitFormDescription("Generating Print Document...");
                    CashReceipt cashReceipt = null;
                    cashReceipt = CashReceipt.GetByDocumentId(documentId);

                    DocumentInfoView doclog = DocumentInfoView.GetByDocumentId((int)cashReceipt.DocumentId);

                    XPCollection listOfPersonnelApproved = null;

                    this.documentInfoViewTableAdapter.FillByDocumentId(this.accountingDataset1.DocumentInfoView, Convert.ToInt32(cashReceipt.DocumentId));


                    DocumentInfoView docInfoRow = DocumentInfoView.GetByDocumentId((int)cashReceipt.DocumentId);// this.accountingDataset1.DocumentInfoView.Rows[0];


                    // rpt.ReportFooterSectionCheck.SectionFormat.EnableSuppress = IsSuppressedCheckInfo;
                    this.voucherHeaderViewTableAdapter.FillByVoucherId(this.accountingDataset1.VoucherHeaderView, cashReceipt.VoucherId);
                    // this.voucherDetailViewTableAdapter1.FillByVoucherId(this.enterpriseDataset1.VoucherDetailView, voucherId);
                    this.managersViewTableAdapter.Fill(this.accountingDataset1.ManagersView);
                    this.cashReceiptViewTableAdapter.FillByVoucherId(this.accountingDataset1.CashReceiptView, cashReceipt.VoucherId);
                    this.cashReceiptTableAdapter.FillByVoucherId(this.accountingDataset1.CashReceipt, cashReceipt.VoucherId);
                    // this.cashReceiptViewTableAdapter.FillByVoucherId(this.accountingDataset1.CashReceiptView, cashReceipt.VoucherId);

                    this.voucherDetailViewTableAdapter.FillByVoucherId(this.accountingDataset1.VoucherDetailView, cashReceipt.VoucherId);
                    //       if (this.accountingDataset1.CashReceipt.Rows.Count <= 2)
                    //       {
                    //int cashReceiptId = cashReceipt.CashReceiptId; // Convert.ToInt32(this.accountingDataset1.CashReceipt.Rows[0]["CashReceiptId"]);

                    this.cashReceiptDetailTableAdapter.FillByCashReceiptId(this.accountingDataset1.CashReceiptDetail, cashReceipt.CashReceiptId);
                    this.cashReceiptDetailViewTableAdapter.FillByCashReceiptId(this.accountingDataset1.CashReceiptDetailView, cashReceipt.CashReceiptId);


                    //     }
                    //  DataRow cashReceiptView = null;
                    DataRow cashReceiptViewRow = null;
                    if (this.accountingDataset1.CashReceiptView.Rows.Count > 0)
                    {
                        cashReceiptViewRow = this.accountingDataset1.CashReceiptView.Rows[0] as DataRow;
                        // cashReceiptView = this.accountingDataset1.CashReceiptView.Rows[0] as DataRow;
                    }


                    foreach (DataRow dr in this.accountingDataset1.VoucherDetailView)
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


                    Enterprise.Reports.Accounting.xrptCashReceipt0 rpt = new Accounting.xrptCashReceipt0();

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
                    //DocumentLog docLog = DocumentLog.GetByDocumentId(Convert.ToInt32(cashReceipt.DocumentId));
                    Personnel preparedBy = preparedByPersonnel;// Personnel.GetByPersonnelId(Convert.ToInt32(docLog.CreatedBy));
                    rpt.preparedBy = preparedBy;

                    ReportPrintTool printTool = new ReportPrintTool(rpt);
                    printTool.PreviewForm.Tag = docInfoRow.DocNo;
                    printTool.PreviewForm.FormClosed += new FormClosedEventHandler(PreviewForm_FormClosed);


                    //pageSettings.Landscape = true;

                    if (!IsRptCustomized)
                    {
                        if (this.accountingDataset1.CashReceiptDetail.Rows.Count > 7)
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

                    rpt.DataSource = (this.accountingDataset1);

                    if (!IsOutputAsByteStream)
                    {
                        if (IsDesign)
                        {
                            ReportDesignTool designTool = new ReportDesignTool(rpt);
                            designTool.ShowRibbonDesignerDialog();
                            if (MessageBox.Show("Do you want to save the Report Template?", "Save Report Template", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)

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

                                printTool.ShowRibbonPreviewDialog();
                            }
                        }
                    }
                    else
                    {
                        byte[] pdfByte = null;

                        // Export the report to a MemoryStream
                        MemoryStream memoryStream = new MemoryStream();

                        rpt.ExportToPdf(memoryStream);

                        memoryStream.Position = 0; // Reset the stream's position to the beginning

                        if (EmailAddress != null)
                        {
                            Attachment attach = new Attachment(memoryStream, $"{docInfoRow.DocNo}.pdf", "application/pdf");

                            NetUtils.SendMail(inboxEmail: "c2mcreadjr@gmail.com", attachment: attach,
                            inboxPassword: "uxhi lgoo atiy akmt", receiverEmail: EmailAddress,
                            subject: $"{docInfoRow.DocumentTitle}", bodyText: $"{docInfoRow.DocNo} - {cashReceipt.Payor} \nPlease download attachment.");

                        }

                        pdfByte = memoryStream.ToArray(); // Return the PDF as a byte array

                        return pdfByte;
                        //});



                        return null; // Return the PDF bytes
                    }
                }
                catch (Exception err)
                {
                    Enterprise.Controls.Globals.LogError(err);
                    MessageBox.Show(err.Message);
                    // return null; // Return null in case of an error
                }
            }
            return null; // Return null if in design mode
        }


        public byte[] PrintCashReceipt(Dictionary<string, object> parameters)
        {
            if (!McREAD.Utilities.MoreFunctions.IsInDesignMode())
            {
                try
                {
                    int documentId = Convert.ToInt32(parameters["DocumentId"]);
                    int voucherId = Convert.ToInt32(parameters["VoucherId"]);
                    int cashReceiptId = parameters.ContainsKey("CashReceiptId") ? Convert.ToInt32(parameters["CashReceiptId"]) : 0;

                    bool IsOutputAsByteStream = parameters.ContainsKey("IsOutputAsByteStream") ? Convert.ToBoolean(parameters["IsOutputAsByteStream"]) : false;

                    bool IsSuppressedCheckInfo = parameters.ContainsKey("IsSuppressedCheckInfo") ? Convert.ToBoolean(parameters["IsSuppressedCheckInfo"]) : false;
                    bool isAllowCancelled = parameters.ContainsKey("isAllowCancelled") ? Convert.ToBoolean(parameters["isAllowCancelled"]) : false;
                    bool IsPrint = parameters.ContainsKey("IsPrint") ? Convert.ToBoolean(parameters["IsPrint"]) : false;
                    bool IsPrintSignature = parameters.ContainsKey("IsPrintSignature") ? Convert.ToBoolean(parameters["IsPrintSignature"]) : false;

                    ArrayList preApprovePersonnelIds = parameters.ContainsKey("preApprovePersonnelIds") ? (ArrayList)parameters["preApprovePersonnelIds"] : null;

                    int? preparedByPersonnelId;
                    if (parameters.ContainsKey("preparedByPersonnelId"))
                    {
                        preparedByPersonnelId = Convert.ToInt32(parameters["preparedByPersonnelId"]);
                    }
                    else
                    {
                        preparedByPersonnelId = null;
                    }

                    string reportName = parameters.ContainsKey("ReportName") ? Convert.ToString(parameters["ReportName"]) : null;
                    bool IsPreviewPrint = parameters.ContainsKey("IsPreviewPrint") ? Convert.ToBoolean(parameters["IsPreviewPrint"]) : false;
                    bool IsDesign = parameters.ContainsKey("IsDesign") ? Convert.ToBoolean(parameters["IsDesign"]) : false;
                    string EmailAddress = parameters.ContainsKey("EmailAddress") ? Convert.ToString(parameters["EmailAddress"]) : null;


                    // Run the report generation in a separate task
                    Task<byte[]> pdfBytes =  Task.Run(async () =>
                    {
                        // 1. Create a NEW dataset for EACH voucher
                        var localDataset = new AccountingDataset();

                        //this.voucherHeaderViewTableAdapter.Connection = Enterprise.Controls.Globals.DefaultSqlConnection;
                        //this.voucherDetailViewTableAdapter.Connection = Enterprise.Controls.Globals.DefaultSqlConnection;
                        //this.documentInfoViewTableAdapter.Connection = Enterprise.Controls.Globals.DefaultSqlConnection;
                        //this.managersViewTableAdapter.Connection = Enterprise.Controls.Globals.DefaultSqlConnection;
                        //this.cashReceiptViewTableAdapter.Connection = Enterprise.Controls.Globals.DefaultSqlConnection;
                        //this.cashReceiptTableAdapter.Connection = Enterprise.Controls.Globals.DefaultSqlConnection;
                        //this.cashReceiptDetailViewTableAdapter.Connection = Enterprise.Controls.Globals.DefaultSqlConnection;



                        int actionTakenId = (int)Enterprise.Types.Enum.DocumentStatusActionTaken.Approved;

                        //Session session = new Session();
                        // this.ShowWaitForm();
                        // this.SetWaitFormDescription("Generating Print Document...");
                        CashReceipt cashReceipt = null;
                        cashReceipt = CashReceipt.GetByDocumentId(documentId);

                        DocumentInfoView doclog = DocumentInfoView.GetByDocumentId((int)cashReceipt.DocumentId);

                        XPCollection listOfPersonnelApproved = null;

                        // this.documentInfoViewTableAdapter.FillByDocumentId(this.accountingDataset1.DocumentInfoView, Convert.ToInt32(cashReceipt.DocumentId));


                        DocumentInfoView docInfoRow = DocumentInfoView.GetByDocumentId((int)cashReceipt.DocumentId);// this.accountingDataset1.DocumentInfoView.Rows[0];
                        DataRow cashReceiptViewRow = null;

                        using (UnitOfWork session = new UnitOfWork())
                        {
                            await Enterprise.Controls.Globals.CopyToDataSetAsync<AccountingDataset>(viewName: "ManagersView", dataSet: localDataset, session: session);

                            await Enterprise.Controls.Globals.CopyToDataSetAsync<AccountingDataset>(viewName: "DocumentInfoView", whereClause: $"DocumentId={cashReceipt.DocumentId}", dataSet: localDataset, session: session);

                            await Enterprise.Controls.Globals.CopyToDataSetAsync<AccountingDataset>(viewName: "VoucherHeaderView", whereClause: $"VoucherId={cashReceipt.VoucherId}", dataSet: localDataset, session: session);

                            await Enterprise.Controls.Globals.CopyToDataSetAsync<AccountingDataset>(viewName: "VoucherDetailView", whereClause: $"VoucherId={cashReceipt.VoucherId}", dataSet: localDataset, session: session);

                            await Enterprise.Controls.Globals.CopyToDataSetAsync<AccountingDataset>(viewName: "CashReceiptView", whereClause: $"VoucherId={cashReceipt.VoucherId}", dataSet: localDataset, session: session);

                            await Enterprise.Controls.Globals.CopyToDataSetAsync<AccountingDataset>(viewName: "CashReceiptDetailView", whereClause: $"CashReceiptId={cashReceipt.CashReceiptId}", dataSet: localDataset, session: session);



                            //// rpt.ReportFooterSectionCheck.SectionFormat.EnableSuppress = IsSuppressedCheckInfo;
                            //this.voucherHeaderViewTableAdapter.FillByVoucherId(this.accountingDataset1.VoucherHeaderView, cashReceipt.VoucherId);
                            //// this.voucherDetailViewTableAdapter1.FillByVoucherId(this.enterpriseDataset1.VoucherDetailView, voucherId);
                            //this.managersViewTableAdapter.Fill(this.accountingDataset1.ManagersView);
                            //this.cashReceiptViewTableAdapter.FillByVoucherId(this.accountingDataset1.CashReceiptView, cashReceipt.VoucherId);
                            //this.cashReceiptTableAdapter.FillByVoucherId(this.accountingDataset1.CashReceipt, cashReceipt.VoucherId);
                            //// this.cashReceiptViewTableAdapter.FillByVoucherId(this.accountingDataset1.CashReceiptView, cashReceipt.VoucherId);

                            //this.voucherDetailViewTableAdapter.FillByVoucherId(this.accountingDataset1.VoucherDetailView, cashReceipt.VoucherId);
                            ////       if (this.accountingDataset1.CashReceipt.Rows.Count <= 2)
                            ////       {
                            ////int cashReceiptId = cashReceipt.CashReceiptId; // Convert.ToInt32(this.accountingDataset1.CashReceipt.Rows[0]["CashReceiptId"]);

                            //this.cashReceiptDetailTableAdapter.FillByCashReceiptId(this.accountingDataset1.CashReceiptDetail, cashReceipt.CashReceiptId);
                            //this.cashReceiptDetailViewTableAdapter.FillByCashReceiptId(this.accountingDataset1.CashReceiptDetailView, cashReceipt.CashReceiptId);


                            //     }
                            //  DataRow cashReceiptView = null;
                               if (localDataset.CashReceiptView.Rows.Count > 0)
                            {
                                cashReceiptViewRow = localDataset.CashReceiptView.Rows[0] as DataRow;
                                // cashReceiptView = localDataset.CashReceiptView.Rows[0] as DataRow;
                            }


                            foreach (DataRow dr in localDataset.VoucherDetailView)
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

                        }

                        Enterprise.Reports.Accounting.xrptCashReceipt0 rpt = new Accounting.xrptCashReceipt0();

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
                        //DocumentLog docLog = DocumentLog.GetByDocumentId(Convert.ToInt32(cashReceipt.DocumentId));
                        Personnel preparedBy = preparedByPersonnel;// Personnel.GetByPersonnelId(Convert.ToInt32(docLog.CreatedBy));
                        rpt.preparedBy = preparedBy;

                        ReportPrintTool printTool = new ReportPrintTool(rpt);
                        printTool.PreviewForm.Tag = docInfoRow.DocNo;
                        printTool.PreviewForm.FormClosed += new FormClosedEventHandler(PreviewForm_FormClosed);


                        //pageSettings.Landscape = true;

                        if (!IsRptCustomized)
                        {
                            if (localDataset.CashReceiptDetail.Rows.Count > 7)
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

                        rpt.DataSource = (localDataset);

                        byte[] pdfByte = null;


                        if (!IsOutputAsByteStream)
                        {
                            if (IsDesign)
                            {
                                ReportDesignTool designTool = new ReportDesignTool(rpt);
                                designTool.ShowRibbonDesignerDialog();
                                if (MessageBox.Show("Do you want to save the Report Template?", "Save Report Template", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)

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

                                    printTool.ShowRibbonPreviewDialog();
                                }
                            }
                        }
                        else
                        {
                         
                            // Export the report to a MemoryStream
                            MemoryStream memoryStream = new MemoryStream();

                            rpt.ExportToPdf(memoryStream);

                            memoryStream.Position = 0; // Reset the stream's position to the beginning

                            if (EmailAddress != null)
                            {
                                Attachment attach = new Attachment(memoryStream, $"{docInfoRow.DocNo}.pdf", "application/pdf");

                                NetUtils.SendMail(inboxEmail: "c2mcreadjr@gmail.com", attachment: attach,
                                inboxPassword: "uxhi lgoo atiy akmt", receiverEmail: EmailAddress,
                                subject: $"{docInfoRow.DocumentTitle}", bodyText: $"{docInfoRow.DocNo} - {cashReceipt.Payor} \nPlease download attachment.");

                            }

                            pdfByte = memoryStream.ToArray(); // Return the PDF as a byte array

                        
                            //});



                            //return null; // Return the PDF bytes
                        }

                        return pdfByte;

                    });
             
                
                }


                catch (Exception err)
                {
                    Enterprise.Controls.Globals.LogError(err);
                    MessageBox.Show(err.Message);
                    // return null; // Return null in case of an error
                }
            }
            return null; // Return null if in design mode
        }



        public void PrintCashReceipt2(int documentId, bool IsSuppressedCheckInfo, bool IsPrint = false, string reportName = null, bool IsPrintSignature = false, bool IsPreviewPrint = false, ArrayList preApprovePersonnelIds = null, int? preparedByPersonnelId = null)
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


                    int actionTakenId = (int)Enterprise.Types.Enum.DocumentStatusActionTaken.Approved;

                    Session session = new Session();
                    // this.ShowWaitForm();
                    // this.SetWaitFormDescription("Generating Print Document...");
                    CashReceipt cashReceipt = null;
                    cashReceipt = CashReceipt.GetByDocumentId(documentId);

                    DocumentInfoView doclog = DocumentInfoView.GetByDocumentId((int)cashReceipt.DocumentId);

                    XPCollection listOfPersonnelApproved = null;

                    this.documentInfoViewTableAdapter.FillByDocumentId(this.accountingDataset1.DocumentInfoView, Convert.ToInt32(cashReceipt.DocumentId));


                    DocumentInfoView docInfoRow = DocumentInfoView.GetByDocumentId((int)cashReceipt.DocumentId);// this.accountingDataset1.DocumentInfoView.Rows[0];


                    // rpt.ReportFooterSectionCheck.SectionFormat.EnableSuppress = IsSuppressedCheckInfo;
                    this.voucherHeaderViewTableAdapter.FillByVoucherId(this.accountingDataset1.VoucherHeaderView, cashReceipt.VoucherId);
                    // this.voucherDetailViewTableAdapter1.FillByVoucherId(this.enterpriseDataset1.VoucherDetailView, voucherId);
                    this.managersViewTableAdapter.Fill(this.accountingDataset1.ManagersView);
                    this.cashReceiptViewTableAdapter.FillByVoucherId(this.accountingDataset1.CashReceiptView, cashReceipt.VoucherId);
                    this.cashReceiptTableAdapter.FillByVoucherId(this.accountingDataset1.CashReceipt, cashReceipt.VoucherId);
                    // this.cashReceiptViewTableAdapter.FillByVoucherId(this.accountingDataset1.CashReceiptView, cashReceipt.VoucherId);

                    this.voucherDetailViewTableAdapter.FillByVoucherId(this.accountingDataset1.VoucherDetailView, cashReceipt.VoucherId);
                    //       if (this.accountingDataset1.CashReceipt.Rows.Count <= 2)
                    //       {
                    //int cashReceiptId = cashReceipt.CashReceiptId; // Convert.ToInt32(this.accountingDataset1.CashReceipt.Rows[0]["CashReceiptId"]);

                    this.cashReceiptDetailTableAdapter.FillByCashReceiptId(this.accountingDataset1.CashReceiptDetail, cashReceipt.CashReceiptId);

                    //     }
                    //  DataRow cashReceiptView = null;
                    DataRow cashReceiptViewRow = null;
                    if (this.accountingDataset1.CashReceiptView.Rows.Count > 0)
                    {
                        cashReceiptViewRow = this.accountingDataset1.CashReceiptView.Rows[0] as DataRow;
                        // cashReceiptView = this.accountingDataset1.CashReceiptView.Rows[0] as DataRow;
                    }

                    /*
                    //foreach (DataRow dr in this.accountingDataset1.CashReceiptDetail)
                    //{
                    //    //    // VoucherDetail vdtl = VoucherDetail.GetByVoucherDetailId(Convert.ToInt32(dr["VoucherDetailId"]));
                    //    //    int accountId = Convert.ToInt32(dr["AccountId"]);
                    //    //    ChartOfAccount account = ChartOfAccount.GetByAccountId(accountId);
                    //    //    string accname = dr["AccountName"].ToString();
                    //    //    Bank bank = Bank.GetBankByAccountId(accountId);

                    //    //    if (bank != null)
                    //    //    {
                    //    //        if (bank.AccountType != null)
                    //    //        {
                    //    //            if (bank.AccountType.ToLower().Trim() == "checking")
                    //    //            {
                    //    //                if (bank.AccountNumber != null)
                    //    //                    dr["AccountName"] = accname + " - CA#" + bank.AccountNumber;
                    //    //            }
                    //    //            else
                    //    //            {
                    //    //                if (bank.AccountNumber != null)
                    //    //                    dr["AccountName"] = accname + " - SA#" + bank.AccountNumber;
                    //    //            }
                    //    //        }
                    //    //    }

                    //    CashReceiptDetail vdtl = CashReceiptDetail.GetByCashReceiptDetailId(Convert.ToInt32(dr["CashReceiptDetailId"]));
                    //    int accountId = Convert.ToInt32(dr["AccountId"]);
                    //    ChartOfAccount account = ChartOfAccount.GetByAccountId(accountId);
                    //    string accname = dr["Remarks"].ToString();
                    //    if (vdtl != null)
                    //    {
                    //        //if (vdtl.AccountsPayableId != null)
                    //        //{
                    //        //    AccountsPayableTrade apTrade = AccountsPayableTrade.GetByAccountsPayableTradeId(Convert.ToInt32(vdtl.AccountsPayableId));
                    //        //    if (apTrade != null)
                    //        //    {
                    //        //        string providerName = string.Empty;
                    //        //        //Provider provider = Provider.GetByProviderId((int)apTrade.ProviderId);
                    //        //        if (cashReceiptView["Payee"].ToString().ToLower().Trim() != dr["ProviderName"].ToString().ToLower().Trim())
                    //        //            providerName = dr["ProviderName"].ToString().Trim();

                    //        //        dr["Remarks"] = accname + "-" + dr["DocNo"].ToString() + " " + providerName + " - " + apTrade.TransactionDate.ToShortDateString() + " - " + apTrade.Reference;

                    //        //    }
                    //        //}

                    //        if (vdtl.AccountsReceivableId != null)
                    //        {
                    //            AccountsReceivableTrade arTrade = AccountsReceivableTrade.GetByAccountsReceivableTradeId((int)vdtl.AccountsReceivableId);
                    //            if (arTrade != null)
                    //            {
                    //                string customerName = string.Empty;
                    //                //customer customer = customer.GetBycustomerId((int)apTrade.customerId);
                    //                //if (cashReceiptView["Payee"].ToString().ToLower().Trim() != dr["CustomerName"].ToString().ToLower().Trim())
                    //                //    customerName = dr["CustomerName"].ToString().Trim();

                    //                Customer customer = Customer.GetByCustomerId((int)arTrade.CustomerId);
                    //                dr["Remarks"] = accname + dr["Remarks"] + "-" + dr["DocNo"].ToString() + " " + customerName + " - " + arTrade.TransactionDate.ToShortDateString() + " - " + arTrade.Reference;
                    //            }
                    //        }

                    //        if (vdtl.PersonnelId != null)
                    //        {
                    //            dr["PersonnelId"] = vdtl.PersonnelId;
                    //            if (account.HasSubsidiary)
                    //            {
                    //                var person = new Personnel(session);
                    //                person = person.Load(Convert.ToInt32(vdtl.PersonnelId));

                    //                string remarks = string.Empty;
                    //                if (vdtl.Remarks != null)
                    //                    if (vdtl.Remarks != string.Empty)
                    //                        remarks = vdtl.Remarks;
                    //                var accountName = account.AccountName + " - " + person.PersonName;
                    //                accountName += remarks != string.Empty ? " - " + remarks : remarks;


                    //                dr["Remarks"] = accountName;
                    //                //account.AccountName.Trim() + " - " + person.PersonName.Trim();
                    //                person = null;
                    //            }
                    //        }
                    //        if (vdtl.CustomerId != null)
                    //        {
                    //            dr["CustomerId"] = vdtl.CustomerId;
                    //            if (account.HasSubsidiary)
                    //            {
                    //                var customer = new Customer(session);
                    //                customer = customer.Load(Convert.ToInt32(vdtl.CustomerId));
                    //                string remarks = string.Empty;
                    //                if (vdtl.Remarks != null)
                    //                    if (vdtl.Remarks != string.Empty)
                    //                        remarks = vdtl.Remarks;
                    //                var accountName = account.AccountName + " - " + customer.CustomerName;
                    //                accountName += remarks != string.Empty ? " - " + remarks : remarks;


                    //                dr["Remarks"] = accountName;


                    //                //dr["Remarks"] = account.AccountName.Trim() + " - " + customer.CustomerName.Trim();
                    //                customer = null;
                    //            }
                    //        }

                    //        if (vdtl.ProviderId != null)
                    //        {
                    //            dr["ProviderId"] = vdtl.ProviderId;
                    //            if (account.HasSubsidiary)
                    //            {
                    //                var provider = new Provider(session);
                    //                provider = provider.Load(Convert.ToInt32(vdtl.ProviderId));

                    //                string remarks = string.Empty;
                    //                if (vdtl.Remarks != null)
                    //                    if (vdtl.Remarks != string.Empty)
                    //                        remarks = vdtl.Remarks;
                    //                var accountName = account.AccountName + " - " + provider.ProviderName;
                    //                accountName += remarks != string.Empty ? " - " + remarks : remarks;


                    //                dr["Remarks"] = accountName;

                    //                //dr["Remarks"] = account.AccountName.Trim() + " - " + provider.ProviderName.Trim();
                    //                provider = null;
                    //            }
                    //        }

                    //        if (vdtl.ContactId != null)
                    //        {
                    //            dr["ContactId"] = vdtl.ContactId;
                    //            if (account.HasSubsidiary)
                    //            {
                    //                var contact = new Contact(session);
                    //                contact = contact.Load(Convert.ToInt32(vdtl.ContactId));

                    //                string remarks = string.Empty;
                    //                if (vdtl.Remarks != null)
                    //                    if (vdtl.Remarks != string.Empty)
                    //                        remarks = vdtl.Remarks;
                    //                var accountName = account.AccountName + " - " + contact.ContactName;
                    //                accountName += remarks != string.Empty ? " - " + remarks : remarks;


                    //                dr["Remarks"] = accountName; //.AccountName.Trim() + " - " + contact.ContactName.Trim();
                    //                contact = null;
                    //            }
                    //        }

                    //        if (vdtl.MemberId != null)
                    //            if (vdtl.MemberId > 0)
                    //            {
                    //                dr["MemberId"] = vdtl.MemberId;
                    //                if (account.HasSubsidiary)
                    //                {
                    //                    Enterprise.Types.Generated.XPO.Coop.Member member = null;
                    //                    member = Enterprise.Types.Generated.XPO.Coop.Member.GetByMemberId(Convert.ToInt32(vdtl.MemberId), session: session);


                    //                    string remarks = string.Empty;
                    //                    if (vdtl.Remarks != null)
                    //                        if (vdtl.Remarks != string.Empty)
                    //                            remarks = vdtl.Remarks;
                    //                    var accountName = account.AccountName + " - " + member.MemberName;
                    //                    accountName += remarks != string.Empty ? " - " + remarks : remarks;


                    //                    dr["Remarks"] = accountName;
                    //                    // dr["Remarks"] = account.AccountName.Trim() + " - " + member.MemberName.Trim();
                    //                    member = null;
                    //                }
                    //            }

                    //        if (vdtl.BranchId != null)
                    //            if (vdtl.BranchId > 0)
                    //            {
                    //                dr["BranchId"] = vdtl.BranchId;
                    //                if (account.HasSubsidiary)
                    //                {
                    //                    var branch = new Branch(session);
                    //                    branch = Branch.GetByBranchId(Convert.ToInt32(vdtl.BranchId), session: session);


                    //                    string remarks = string.Empty;
                    //                    if (vdtl.Remarks != null)
                    //                        if (vdtl.Remarks != string.Empty)
                    //                            remarks = vdtl.Remarks;
                    //                    var accountName = account.AccountName + " - " + branch.BranchCode;
                    //                    accountName += remarks != string.Empty ? " - " + remarks : remarks;


                    //                    dr["Remarks"] = accountName; //.AccountName.Trim() + " - " + contact.ContactName.Trim();

                    //                    //dr["Remarks"] = account.AccountName.Trim() + " - " + branch.BranchName.Trim();
                    //                    branch = null;
                    //                }
                    //            }

                    //        if (vdtl.SubsidiaryAccountId > 0)
                    //        {
                    //            dr["SubsidiaryAccountId"] = vdtl.SubsidiaryAccountId;
                    //            if (account.HasSubsidiary)
                    //            {
                    //                Enterprise.Types.GeneratedTypes.XPO.SubsidiaryAccount subsidiaryAccount = null;
                    //                subsidiaryAccount = Enterprise.Types.GeneratedTypes.XPO.SubsidiaryAccount.GetBySubsidiaryAccountId(Convert.ToInt32(vdtl.SubsidiaryAccountId), session: session);


                    //                string remarks = string.Empty;
                    //                if (vdtl.Remarks != null)
                    //                    if (vdtl.Remarks != string.Empty)
                    //                        remarks = vdtl.Remarks;
                    //                var accountName = account.AccountName + subsidiaryAccount != null ? " - " + subsidiaryAccount.AccountName : string.Empty;
                    //                accountName += remarks != string.Empty ? " - " + remarks : remarks;


                    //                dr["Remarks"] = accountName;
                    //                // dr["Remarks"] = account.AccountName.Trim() + " - " + subsidiaryAccount.SubsidiaryAccountName.Trim();
                    //                subsidiaryAccount = null;
                    //            }
                    //        }

                    //        if (vdtl.AccountsReceivableId != null)
                    //        {
                    //            dr["Remarks"] += AccountsReceivableTrade.GetByReferenceByAccountsReceivableTradeId((int)vdtl.AccountsReceivableId, session: session);
                    //            dr["AccountsReceivableId"] = vdtl.AccountsReceivableId;
                    //        }



                    //        if (vdtl.AccountsReceivableNonTradeId != null)
                    //        {
                    //            dr["Remarks"] += AccountsReceivableNonTrade.GetByReferenceByAccountsReceivableNonTradeId((int)vdtl.AccountsReceivableNonTradeId, session: session);
                    //            dr["AccountsReceivableNonTradeId"] = vdtl.AccountsReceivableNonTradeId;
                    //        }



                    //        //if (vdtl.Remarks != null)
                    //        //{
                    //        //    dr["Remarks"] += " " + vdtl.Remarks.Trim();
                    //        //    dr["Remarks"] = vdtl.Remarks;
                    //        //}

                    //    }


                    //    // }
                    //}
                    */

                    Enterprise.Reports.Accounting.xrptCashReceipt rpt = new  Accounting.xrptCashReceipt();
                    bool IsRptCustomized = McREAD.Utilities.CFunctions.RestoreReportLayout(this.Name + doclog.DocCode, rpt, HomeFolder: Enterprise.Controls.Globals.SettingsFolder);

                    var rrNo = rpt.Report.FindControl("xrBarCodeVoucherNo", true);
                    if (rrNo != null)
                        rrNo.Text = docInfoRow.DocNo;

                    XRLabel txtDocCode = rpt.FindControl("txtDocCode", true) as XRLabel;
                    if (txtDocCode != null)
                        txtDocCode.Text = doclog.DocCode + ":";


                    if (cashReceipt.IsCancelled)
                        rpt.AddTextWaterMark("CANCELLED");


                    /*

                    frmCrystalViewer crvPrint = new frmCrystalViewer();
                    frmCrystalViewerViewOnly crvView = new frmCrystalViewerViewOnly();
                    ReportDocument rpt = new ReportDocument();
                     string filepath = McREAD.Utilities.VBFunctions.OpenFile("Open Crystal Report", "RPT Files|*.rpt", "rpt").FileName;
                     rpt.Load(filepath);
                    if (reportName != null)
                        rpt.Load(global::Enterprise.Controls.Properties.Settings.Default.ReportPath + reportName);
                    //   rpt.Load(global::Enterprise.Controls.Properties.Settings.Default.ReportPath + "rptVoucher2.rpt");
                    else
                        rpt.Load(global::Enterprise.Controls.Properties.Settings.Default.ReportPath + "rptVoucher2.rpt");

                    var rptClientDoc = rpt.ReportClientDocument;

                    rpt.PrintOptions.DissociatePageSizeAndPrinterPaperSize = false;
                    CrystalDecisions.CrystalReports.Engine.Section Checksection = rpt.ReportDefinition.Sections["ReportFooterSectionCheck"];
                    Checksection.SectionFormat.EnableSuppress = IsSuppressedCheckInfo;
                    CrystalDecisions.CrystalReports.Engine.Section headersection = rpt.ReportDefinition.Sections["SectionHeader"];
                  
                    */

                    var allControls = rpt.AllControls<XRLabel>();
                    XRLabel particulars = rpt.FindControl("TextParticulars", true) as XRLabel;

                    //XRLabel txtChkBy = rpt.FindControl("TextCheckBy", true) as XRLabel;

                    XRLabel txtReceivedByName = rpt.FindControl("TextReceivedByName", true) as XRLabel;
                    if (txtReceivedByName != null)
                    {
                        txtReceivedByName.Text = Personnel.GetByPersonnelId(doclog.CreatedBy).FullNameWithMiddleInitial();
                    }

                    /*
                    if (txtChkBy != null)
                    {
                        if (!cashReceipt.IsChecked)
                        {

                            txtChkBy.Visible = false;
                            txtChkByName.Visible = false;

                        }
                        else
                        {
                            var CheckedByPersonnelList = Enterprise.Types.GeneratedTypes.XPO.DocumentActionLog.GetPersonnelByActionTakenId(cashReceipt.DocumentId, (int)Enterprise.Types.Enum.DocumentStatusActionTaken.Checked);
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

                    */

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
                    //chkBand.Visible = false;

                    // CashMovementRegister cashMovement = null;
                    //XPCollection cmrs = CashMovementRegister.GetByVoucherId(cashReceipt.VoucherId, session);
                    //if (cmrs!=null)
                    //{
                    //    foreach(CashMovementRegister cm in cmrs)
                    //    {
                    //        if (cm.CreditAmount > 0)
                    //            cmr = cm;
                    //    }
                    //}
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
                        //if (chk.Payee.Trim() != cashReceipt.Name.Trim())
                        //{
                        //    chkBandPayee.Visible = true;
                        //    lblCheckPayee.Text = chk.Payee;
                        //    // chkBandPayee.Borders = DevExpress.XtraPrinting.BorderSide.Top;
                        //    // chkBand.Borders = DevExpress.XtraPrinting.BorderSide.Bottom;
                        //    rpt.IsPayee = true;
                        //}
                        // else
                        //     chkBand.Borders = DevExpress.XtraPrinting.BorderSide.All;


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
                            txtCheckDate.Text = chk.CheckDate.ToShortDateString();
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


                    /*


                    else
                    {
                        if (doclog.DocCode == Enterprise.Controls.DocumentTypeCodes.FundTransferDocumentCode)
                            //  {
                            var cmr = CashMovementRegister.GetByVoucherId(cashReceipt.VoucherId);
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

                                    if (lblCheckDetails != null)
                                        lblCheckDetails.Visible = true;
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
                                            txtCheckNumber.Text = cashReceipt.DocReference;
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

                                        txtBank.Text = "Bank: " + cashMovementRegister.PayingBank.ToString();
                                    }
                                    XRLabel txtAmountInWords = rpt.FindControl("TextAmountInWords", true) as XRLabel;
                                    if (txtAmountInWords != null)
                                    {
                                        txtAmountInWords.Text = "Amount in words: *** " + McREAD.Utilities.CFunctions.changeToWords(Math.Round(Convert.ToDecimal(cashMovementRegister.CreditAmount), 2).ToString(), pointString: "& ", endStr: " Centavos") + " Only ***";
                                    }

                                    //if (cashMovementRegister != null)
                                    //    if (cashMovementRegister.Payee.Trim() != cashReceipt.Name.Trim())
                                    //    {
                                    //        lblCheckPayee.Text = cashMovementRegister.Payee;

                                    //        chkBandPayee.Visible = true;
                                    //        // lblCheckPayee.Text = chk.Payee;
                                    //        // chkBandPayee.Borders = DevExpress.XtraPrinting.BorderSide.Top;
                                    //        //  chkBand.Borders = DevExpress.XtraPrinting.BorderSide.Bottom;
                                    //        rpt.IsPayee = true;
                                    //    }
                                    //if (chk != null)
                                    //    if (chk.Payee.Trim() != cashReceipt.Name.Trim())
                                    //    {
                                    //        chkBandPayee.Visible = true;
                                    //        lblCheckPayee.Text = chk.Payee;
                                    //        // chkBandPayee.Borders = DevExpress.XtraPrinting.BorderSide.Top;
                                    //        //  chkBand.Borders = DevExpress.XtraPrinting.BorderSide.Bottom;
                                    //        rpt.IsPayee = true;
                                    //    }
                                    //// else
                                    ////     chkBand.Borders = DevExpress.XtraPrinting.BorderSide.All;

                                }

                            }
                        }
                        else
                        {
                            chkLine.Visible = false;
                            chkBand.Visible = false;
                        }
                        // }
                    }

                    XRLabel txtApprovedBy1 = rpt.FindControl("txtApprovedBy1", true) as XRLabel;
                    XRLabel txtApprovedBy2 = rpt.FindControl("txtApprovedBy2", true) as XRLabel;

                    if (IsPrintSignature)
                    {
                        listOfPersonnelApproved = Enterprise.Types.GeneratedTypes.XPO.DocumentActionLog.GetPersonnelByActionTakenId(cashReceipt.DocumentId, (int)Enterprise.Types.Enum.DocumentStatusActionTaken.Approved);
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

                    */

                    else
                    {

                        /*
                         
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

                        */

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

                    foreach (DataRow row in this.accountingDataset1.VoucherDetailView)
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
                                    if (cashReceiptView["Payee"].ToString().ToLower().Trim() != row["ProviderName"].ToString().ToLower().Trim())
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
                                    if (cashReceiptView["Payee"].ToString().ToLower().Trim() != row["CustomerName"].ToString().ToLower().Trim())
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

                    ReportPrintTool printTool = new ReportPrintTool(rpt);


                    */

                    ReportPrintTool printTool = new ReportPrintTool(rpt);
                    printTool.PreviewForm.Tag = docInfoRow.DocNo;
                    printTool.PreviewForm.FormClosed += new FormClosedEventHandler(PreviewForm_FormClosed);



                    //pageSettings.Landscape = true;

                    if (!IsRptCustomized)
                    {
                        if (this.accountingDataset1.CashReceiptDetail.Rows.Count > 7)
                        {
                            rpt.PageSize = new Size(850, 1100);
                            rpt.PaperKind = DevExpress.Drawing.Printing.DXPaperKind.Letter;
                            rpt.Landscape = false;

                        }

                        /*
                        if (isCheckPresent && this.accountingDataset1.VoucherDetailView.Rows.Count == 7)
                        {
                            rpt.PageSize = new Size(850, 1100);
                            //rpt.PageSize =  
                            rpt.PaperKind = DevExpress.Drawing.Printing.DXPaperKind.Letter;
                            rpt.Landscape = false;
                        }
                        if (!isCheckPresent && this.accountingDataset1.VoucherDetailView.Rows.Count < 7)
                        {
                            rpt.PageSize = new Size(850, 1100);
                            // rpt.PageSize = new Size(550, 850);
                            rpt.PaperKind = DevExpress.Drawing.Printing.DXPaperKind.Letter;
                            rpt.Landscape = false;
                        }

                        */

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


                    rpt.DataSource = (this.accountingDataset1);

                    //if (this.accountingDataset1.VoucherDetailView.Rows.Count <= 4)
                    //{
                    //    // XRControl chkBand = rpt.FindControl("DetailSectionLast", true) as XRControl;
                    //    chkBand.Visible = true;
                    //}
                    //if (this.accountingDataset1.VoucherDetailView.Rows.Count > 4 && this.accountingDataset1.VoucherDetailView.Rows.Count < 8)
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

                        printTool.ShowRibbonPreviewDialog();
                    }

                });
                thread.SetApartmentState(ApartmentState.STA);
                thread.Name = $"PrintCashReceipt2-{documentId}";
                threads.Add(thread);
                thread.Start();

            }
            catch (Exception err)
            {
                Enterprise.Controls.Globals.LogError(err);

                MessageBox.Show(err.Message);
            }

        }

        public void DesignVoucher(int voucherId, bool IsSuppressedCheckInfo, bool IsPrint = false, string reportName = null, bool IsPrintSignature = false, bool IsPreviewPrint = false)
        {
            try
            {

                this.voucherHeaderViewTableAdapter.Connection = Enterprise.Controls.Globals.DefaultSqlConnection;
                this.voucherDetailViewTableAdapter.Connection = Enterprise.Controls.Globals.DefaultSqlConnection;
                this.documentInfoViewTableAdapter.Connection = Enterprise.Controls.Globals.DefaultSqlConnection;
               // this.managersViewTableAdapter.Connection = Enterprise.Controls.Globals.DefaultSqlConnection;
               // this.cashReceiptViewTableAdapter.Connection = Enterprise.Controls.Globals.DefaultSqlConnection;
               // this.cashReceiptTableAdapter.Connection = Enterprise.Controls.Globals.DefaultSqlConnection;


                int actionTakenId = (int)Enterprise.Types.Enum.DocumentStatusActionTaken.Approved;

                // this.ShowWaitForm();
                // this.SetWaitFormDescription("Generating Print Document...");
                VoucherHeader voucherHeader = new VoucherHeader();
                voucherHeader = voucherHeader.Load(voucherId);
                DocumentLog docLog = DocumentLog.GetByDocumentId(voucherHeader.DocumentId);
                XPCollection listOfPersonnelApproved = null;

                this.documentInfoViewTableAdapter.FillByDocumentId(this.accountingDataset1.DocumentInfoView, Convert.ToInt32(voucherHeader.DocumentId));
                this.voucherHeaderViewTableAdapter.FillByVoucherId(this.accountingDataset1.VoucherHeaderView, voucherId);
                DataRow voucherHeaderView = this.accountingDataset1.VoucherHeaderView.Rows[0] as DataRow;
                this.voucherDetailViewTableAdapter.FillByVoucherId(this.accountingDataset1.VoucherDetailView, voucherId);


                Enterprise.Reports.Accounting.xrptVoucher rpt = new Reports.Accounting.xrptVoucher();
                McREAD.Utilities.CFunctions.RestoreReportLayout(this.Name + docLog.DocCode, rpt, HomeFolder: Enterprise.Controls.Globals.SettingsFolder);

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
                        txtChkBy.Visible = true;
                        txtChkByName.Visible = true;
                    }
                }
                XRLabel txtRcvdBy = rpt.FindControl("TextReceiveBy", true) as XRLabel;
                XRLabel txtRcvdByName = rpt.FindControl("TextReceivedByName", true) as XRLabel;

                XRLabel txtApproveBy = rpt.FindControl("TextApprovedBy", true) as XRLabel;

                bool isCheckPresent = false;
                CheckRegister chk = CheckRegister.GetByVoucherId(voucherHeader.VoucherId);
                if (chk != null)
                {
                    isCheckPresent = true;
                    XRLabel txtCheckDetails = rpt.FindControl("TextCheckAmount", true) as XRLabel;
                    if (txtCheckDetails != null)
                    {
                        txtCheckDetails.Text = "Check Amount: " + string.Format("{0:n2}", chk.CheckAmount);
                    }
                    XRLabel txtCheckNumber = rpt.FindControl("TextCheckNumber", true) as XRLabel;
                    if (txtCheckNumber != null)
                    {
                        txtCheckNumber.Text = "Check Number:" + chk.CheckNumber;
                    }
                    XRLabel txtBank = rpt.FindControl("TextBank", true) as XRLabel;
                    if (txtBank != null)
                    {
                        txtBank.Text = "Paying Bank: " + voucherHeaderView["PayingBank"].ToString();
                    }
                    XRLabel txtAmountInWords = rpt.FindControl("TextAmountInWords", true) as XRLabel;
                    if (txtAmountInWords != null)
                    {
                        txtAmountInWords.Text = "Amount in words: " + McREAD.Utilities.CFunctions.changeToWords(Math.Round(Convert.ToDecimal(chk.CheckAmount), 2).ToString(), pointString: "& ", endStr: " Centavos");
                    }
                }
                else
                {
                    XRControl chkBand = rpt.FindControl("ReportFooterSectionCheck", true) as XRControl;
                    if (chkBand != null)
                        chkBand.Visible = false;
                }


                if (IsPrintSignature || voucherHeader.IsApproved)
                {
                    listOfPersonnelApproved = Enterprise.Types.GeneratedTypes.XPO.DocumentActionLog.GetPersonnelByActionTakenId(voucherHeader.DocumentId, actionTakenId);
                    if (listOfPersonnelApproved != null)
                    {

                        XRLabel txtApprovedBy1 = rpt.FindControl("txtApprovedBy1", true) as XRLabel;
                        XRLabel txtApprovedBy2 = rpt.FindControl("txtApprovedBy2", true) as XRLabel;

                        //CrystalDecisions.ReportAppServer.ReportDefModel.PictureObject signature1 =   rpt.ReportDefinition.ReportObjects["PictureSignature1"] as PictureObject;
                        //CrystalDecisions.ReportAppServer.ReportDefModel.PictureObject signature2 = rpt.ReportDefinition.ReportObjects["PictureSignature2"] as PictureObject;
                        int i = 0;
                        foreach (Enterprise.Types.GeneratedTypes.XPO.DocumentActionLog docActionLog in listOfPersonnelApproved)
                        {
                            //String MyfilePath = @"D:\McREAD\Customers\Microtrade\JoelCabreraSignature.png";
                            // PictureObject signature = null;
                            Personnel approvedByPersonnel = Personnel.GetByPersonnelId(docActionLog.PersonnelId);
                            // string pictureName = "Picture" + approvedByPersonnel.PersonnelId.ToString();
                            //foreach (ReportObject reportObject in rpt.ReportDefinition.ReportObjects)
                            //{
                            //    if (reportObject is PictureObject)
                            //    {
                            //        var nm = reportObject.Name.ToString();
                            //        if (nm == pictureName)
                            //        {
                            //            signature = reportObject as PictureObject;
                            //            signature.ObjectFormat.EnableSuppress = false;
                            //        }
                            //    }
                            //}

                            if (i == 0)
                            {
                                txtApprovedBy1.Text = approvedByPersonnel.PersonName;
                                txtApprovedBy1.TextAlignment = DevExpress.XtraPrinting.TextAlignment.BottomLeft;
                                XRPictureBox signature = rpt.FindControl("Picture" + approvedByPersonnel.PersonnelId.ToString(), true) as XRPictureBox;
                                if (signature != null)
                                {
                                    signature.Top = 0;
                                    signature.Left = txtApprovedBy1.Left;
                                    signature.Visible = true;
                                }
                            }
                            if (i == 1)
                            {
                                txtApprovedBy2.Text = approvedByPersonnel.PersonName;
                                txtApprovedBy2.TextAlignment = DevExpress.XtraPrinting.TextAlignment.BottomLeft;
                                XRPictureBox signature = rpt.FindControl("Picture" + approvedByPersonnel.PersonnelId.ToString(), true) as XRPictureBox;
                                if (signature != null)
                                {
                                    signature.Top = 0;
                                    signature.Left = txtApprovedBy2.Left;
                                    signature.Visible = true;
                                }
                            }
                            i++;
                        }

                        // BlobFieldObject signature = rpt.ReportDefinition.ReportObjects["PictureSignature"] as BlobFieldObject;
                        //signature.ObjectFormat.
                        //   signature.ObjectFormat.EnableSuppress = signature.ObjectFormat.EnableSuppress = Enterprise.Controls.Globals.IsSuppressShowingOfVoucherSignature;
                    }


                }
                XRPictureBox sign = rpt.FindControl("xrPictureBoxPreparedBy", true) as XRPictureBox;
                //DocumentLog docLog = DocumentLog.GetByDocumentId(Convert.ToInt32(voucherHeader.DocumentId));
                Personnel preparedBy = Personnel.GetByPersonnelId(Convert.ToInt32(docLog.CreatedBy));
                if (preparedBy != null)
                {
                    if (preparedBy.Signature != null)
                    {
                        if (sign != null)
                        {
                            sign.Image = McREAD.Utilities.CFunctions.ConvertToImage(preparedBy.Signature);
                            sign.Visible = true;
                        }
                    }
                }

                // rpt.ReportFooterSectionCheck.SectionFormat.EnableSuppress = IsSuppressedCheckInfo;

                foreach (DataRow row in this.accountingDataset1.VoucherDetailView)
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
                                if (voucherHeaderView["Payee"].ToString().ToLower().Trim() != row["EntityName"].ToString().ToLower().Trim())
                                    providerName = row["EntityName"].ToString().Trim();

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
                                if (voucherHeaderView["Payee"].ToString().ToLower().Trim() != row["EntityName"].ToString().ToLower().Trim())
                                    customerName = row["EnityName"].ToString().Trim();

                                Customer customer = Customer.GetByCustomerId((int)arTrade.CustomerId);
                                row["AccountName"] = accname + row["AccountName"] + "-" + row["DocNo"].ToString() + " " + customerName + " - " + arTrade.TransactionDate.ToShortDateString() + " - " + arTrade.Reference;
                            }
                        }
                    }
                }
                //  this.cashReceiptViewTableAdapter.FillByVoucherId(this.enterpriseDataset1.CashReceiptView, voucherId);
                //PrinterSettings printerSettings;
                //printerSettings = new PrinterSettings();
                //if (IsPrint)
                //{
                //    if (Enterprise.Controls.Properties.Settings.Default.IsPrintEpsonOnly)

                //        while (true)
                //        {
                //            printerSettings = new PrinterSettings();
                //            if (printerSettings.PrinterName.Contains("EPSON"))
                //            {
                //                if (!printerSettings.IsValid)
                //                {
                //                    MessageBox.Show("Epson Printer Not Yet Ready or Not Set As Default Printer. Please Fix", "Printer Error");
                //                    printerSettings = null;
                //                }
                //                else
                //                    break;
                //            }
                //            else
                //            {
                //                if (MessageBox.Show("No Valid Epson printer installed on this machine. Print to default printer?", "Printer Warning", MessageBoxButtons.YesNo) == System.Windows.Forms.DialogResult.Yes)
                //                    break;
                //                else
                //                    printerSettings = null;

                //            }

                //        }

                //}

                //PageSettings pageSettings = new PageSettings();

                // ReportPrintTool printTool = new ReportPrintTool(rpt);


                //pageSettings.Landscape = true;


                if (this.accountingDataset1.VoucherDetailView.Rows.Count > 7)
                {
                    rpt.PageSize = new Size(850, 1100);
                    rpt.PaperKind = DevExpress.Drawing.Printing.DXPaperKind.Letter;
                    rpt.Landscape = false;

                }
                if (isCheckPresent && this.accountingDataset1.VoucherDetailView.Rows.Count == 7)
                {
                    rpt.PageSize = new Size(850, 1100);
                    rpt.PaperKind = DevExpress.Drawing.Printing.DXPaperKind.Letter;
                    rpt.Landscape = false;
                }
                if (!isCheckPresent && this.accountingDataset1.VoucherDetailView.Rows.Count < 7)
                {
                    rpt.PageSize = new Size(850, 550);
                    rpt.Landscape = true;
                }
                rpt.Margins.Bottom = 20;
                rpt.Margins.Top = 20;
                rpt.Margins.Left = 25;
                rpt.Margins.Right = 25;

                //rpt.PrintOptions.CopyFrom(printerSettings, pageSettings);

                XRLabel pageFooter = rpt.FindControl("TextPageFooter", true) as XRLabel;
                if (pageFooter != null)
                {
                    pageFooter.Text = "Printed: " + DateTime.Now + ", Doc#:" + voucherHeader.DocumentId;
                }


                rpt.DataSource = (this.accountingDataset1);
                if (this.accountingDataset1.VoucherDetailView.Rows.Count <= 4)
                {
                    XRControl chkBand = rpt.FindControl("DetailSectionLast", true) as XRControl;
                    if (chkBand != null)
                        chkBand.Visible = true;
                }
                if (this.accountingDataset1.VoucherDetailView.Rows.Count > 4 && this.accountingDataset1.VoucherDetailView.Rows.Count < 8)
                {
                    XRControl chkBand = rpt.FindControl("DetailSectionLast", true) as XRControl;
                    if (chkBand != null)
                        chkBand.Visible = false;
                }

                ReportDesignTool designTool = new ReportDesignTool(rpt);
                designTool.ShowRibbonDesignerDialog();
                if (MessageBox.Show("Do you want to save the Report Template?", "Save Report Template", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)

                    McREAD.Utilities.CFunctions.SaveReportLayout(this.Name + docLog.DocCode, rpt, HomeFolder: Enterprise.Controls.Globals.SettingsFolder);


            }
            catch (Exception err)
            {
                Enterprise.Controls.Globals.LogError(err);


                MessageBox.Show(err.Message);
            }

        }

        private void AccountingPrintTool_Load(object sender, EventArgs e)
        {
          //this.stockIssuanceDetailViewTableAdapter.Connection = Enterprise.Controls.Globals.DefaultSqlConnection;
           //his.stockIssuanceHeaderViewTableAdapter.Connection = Enterprise.Controls.Globals.DefaultSqlConnection;
          //  this.stockIssuanceTableAdapter.Connection = Enterprise.Controls.Globals.DefaultSqlConnection;
          //  this.stockReceiptDetailViewTableAdapter.Connection = Enterprise.Controls.Globals.DefaultSqlConnection;
          //  this.stockReceiptHeaderViewTableAdapter.Connection = Enterprise.Controls.Globals.DefaultSqlConnection;
          //  this.stockReceiptViewTableAdapter.Connection = Enterprise.Controls.Globals.DefaultSqlConnection;
            this.documentInfoViewTableAdapter.Connection = Enterprise.Controls.Globals.DefaultSqlConnection;
            this.voucherDetailViewTableAdapter.Connection = Enterprise.Controls.Globals.DefaultSqlConnection;
         //   this.dRHeaderEntityViewTableAdapter.Connection = Enterprise.Controls.Globals.DefaultSqlConnection;

          //  this.pOHeaderViewTableAdapter.Connection = Enterprise.Controls.Globals.DefaultSqlConnection;
          //  this.purchaseOrderDetailforStockViewTableAdapter.Connection = Enterprise.Controls.Globals.DefaultSqlConnection;

        }


        public void GetTrialBalanceEntries2(AccountingPeriod accPeriod, bool IsIncomeStatement = true)
        {
            Session session = new Session();

            TrialBalanceHeader tbHead = new TrialBalanceHeader(session);
            TrialBalanceDetailView tbDetail = new TrialBalanceDetailView(session);

            tbHead = tbHead.GetByStartEndDate(accPeriod.StartDate, accPeriod.EndDate);

            ICollection<TrialBalanceDetailView> tbResult = tbDetail.Execsp_GetTrialBalanceDetailIntoObjects(tbHead.Session, tbHead.TrialBalanceId);

            string strSQL = "SELECT " +
McREAD.Utilities.MoreFunctions.GetFields(this.xpDataViewDocumentInfoView) + " FROM DocumentInfoView ";
            // if (WhereClause != null)
            strSQL += " WHERE DocumentId=" + tbHead.DocumentId;

            this.xpDataViewDocumentInfoView.LoadData(new Session().ExecuteQuery(strSQL));
            //documentInfoViewTableAdapter1.FillByDocumentId(this.accountingDataset1.DocumentInfoView, tbHead.DocumentId);
            //gridControl1.DataSource = tbResult;

            this.accountingDataset1.TrialBalanceDetailSummary.Rows.Clear();
            foreach (TrialBalanceDetailView item in tbResult)
            {
                try
                {
                    //if (this.iPrintBS.Visibility == DevExpress.XtraBars.BarItemVisibility.Never)
                    //    if (item.AccountFamilyName == "EXPENSES" || item.AccountFamilyName == "INCOME")
                    //    {
                    //    }
                    //    else
                    //        continue;
                    if (IsIncomeStatement)
                    {
                        if (item.AccountFamilyName == "EXPENSES" || item.AccountFamilyName == "INCOME")
                        {
                        }
                        else
                            continue;
                    }
                    else
                    {
                        if (item.AccountFamilyName == "ASSET" || item.AccountFamilyName == "LIABILITY")
                        {
                        }
                        else
                            continue;
                    }

                    DataRow rw = this.accountingDataset1.TrialBalanceDetailSummary.NewRow();
                    rw["AccountId"] = item.AccountId;
                    rw["AccountCode"] = item.AccountCode;
                    rw["AccountName"] = item.AccountName;
                    rw["DebitTotal"] = item.Debit;
                    rw["CreditTotal"] = item.Credit;
                    rw["AccountClassName"] = item.AccountClassName;
                    rw["AccountFamilyName"] = item.AccountFamilyName;
                    rw["ReportPart"] = item.ReportPart;
                    // rw["SortOrder"] = item.SortOrder;
                    //rw["SortOrder"] = item.SortOrder;
                    // rw["DocumentId"] = item.DocumentId;
                    // rw["CompanyId"] = item.CompanyId;
                    // rw["BranchId"] = item.BranchId;
                    // rw["DivisionId"] = item.DivisionId;
                    // rw["DepartmentId"] = item.DepartmentId;
                    // rw["SectionId"] = item.SectionId;
                    // rw["CostCenterId"] = item.CostCenterId;
                    // rw["CostCenterName"] = item.CostCenterName;
                    // rw["DivisionCode"] = item.DivisionCode;
                    // rw["DivisionName"] = item.DivisionName;
                    // rw["DepartmentCode"] = item.DepartmentCode;
                    // rw["DepartmentName"] = item.DepartmentName;
                    // rw["SectionCode"] = item.SectionCode;
                    // rw["SectionName"] = item.SectionName;
                    // rw["AF_SortOrder"] = item.AF_SortOrder;
                    // rw["AC_SortOrder"] = item.AC_SortOrder;

                    rw["ParentAccountId"] = item.ParentAccountId;
                    //rw["ParentAccount"] = item.ParentAccount;




                    this.accountingDataset1.TrialBalanceDetailSummary.Rows.Add(rw);
                    rw = null;
                }
                catch (Exception err)
                {
                    Enterprise.Controls.Globals.LogError(err);
                    MessageBox.Show(err.Message);
                }
            }
        }


        public void GetTrialBalanceEntries(AccountingPeriod accPeriod, bool IsIncomeStatement = true)
        {
            documentInfoViewTableAdapter2.Connection = Enterprise.Controls.Globals.DefaultSqlConnection;
          
            Session session = new Session();
            TrialBalanceHeader tbHead = new TrialBalanceHeader(session);
            TrialBalanceDetailView tbDetail = new TrialBalanceDetailView(session);

            tbHead = tbHead.GetByStartEndDate(accPeriod.StartDate, accPeriod.EndDate);

            ICollection<TrialBalanceDetailView> tbResult = tbDetail.Execsp_GetTrialBalanceDetailIntoObjects(tbHead.Session, tbHead.TrialBalanceId);
            this.accountingDataset1.EnforceConstraints = false;

            documentInfoViewTableAdapter2.FillByDocumentId(this.accountingDataset1.DocumentInfoView, tbHead.DocumentId);
            //gridControl1.DataSource = tbResult;

            this.accountingDataset1.TrialBalanceDetailSummary.Rows.Clear();
            foreach (TrialBalanceDetailView item in tbResult)
            {
                try
                {
                    if (IsIncomeStatement)
                    {
                        if (item.AccountFamilyName == "EXPENSES" || item.AccountFamilyName == "INCOME")
                        {
                        }
                        else
                            continue;
                    }
                    else
                    {
                        if (item.AccountFamilyName == "ASSET" || item.AccountFamilyName == "LIABILITY")
                        {
                        }
                        else
                            continue;
                    }
                    DataRow rw = this.accountingDataset1.TrialBalanceDetailSummary.NewRow();
                    rw["AccountId"] = item.AccountId;
                    rw["AccountCode"] = item.AccountCode;
                    rw["AccountName"] = item.AccountName;
                    rw["DebitTotal"] = item.Debit;
                    rw["CreditTotal"] = item.Credit;
                    rw["AccountClassName"] = item.AccountClassName;
                    rw["AccountFamilyName"] = item.AccountFamilyName;
                    rw["ReportPart"] = item.ReportPart;
                    // rw["SortOrder"] = item.SortOrder;

                    this.accountingDataset1.TrialBalanceDetailSummary.Rows.Add(rw);
                    rw = null;

                }
                catch (Exception err)
                {
                    throw;
                }
            }
        }

        private AccountingDatasetTableAdapters.DocumentInfoViewTableAdapter documentInfoViewTableAdapter2 = new AccountingDatasetTableAdapters.DocumentInfoViewTableAdapter();
        private AccountingDatasetTableAdapters.TrialBalanceHeaderTableAdapter trialBalanceHeaderTableAdapter2 = new AccountingDatasetTableAdapters.TrialBalanceHeaderTableAdapter();

        public void GetTrialBalanceDetailSummary(TrialBalanceHeader tbHead, bool IsIncomeStatement = true, decimal netSurplus = 0)
        {
            Session session = new Session();
            //   documentInfoViewTableAdapter2 = new Accounting.AccountingDatasetTableAdapters.DocumentInfoViewTableAdapter();
            // Accounting.AccountingDataset.DocumentInfoViewTableAdapter documentInfoViewTableAdapter1;

            //  TrialBalanceHeader tbHead = new TrialBalanceHeader();
            TrialBalanceDetailView tbDetail = new TrialBalanceDetailView(session);

            documentInfoViewTableAdapter2.Connection = Enterprise.Controls.Globals.DefaultSqlConnection;
            trialBalanceHeaderTableAdapter2.Connection = Enterprise.Controls.Globals.DefaultSqlConnection;

            trialBalanceHeaderTableAdapter2.FillByTrialBalanceHeaderId(this.accountingDataset1.TrialBalanceHeader, tbHead.TrialBalanceId);
            // tbHead = tbHead.GetByStartEndDate(accPeriod.StartDate, accPeriod.EndDate);

            ICollection<TrialBalanceDetailView> tbResult = tbDetail.Execsp_GetTrialBalanceDetailIntoObjects(tbHead.Session, tbHead.TrialBalanceId);
            //this.accountingDataset1.EnforceConstraints = false;
            documentInfoViewTableAdapter2.FillByDocumentId(this.accountingDataset1.DocumentInfoView, tbHead.DocumentId);
            this.accountingDataset1.TrialBalanceDetailSummary.Clear();

            foreach (TrialBalanceDetailView item in tbResult)
            {
                try
                {
                    if (IsIncomeStatement)
                    {
                        if (item.AccountFamilyName == "EXPENSES" || item.AccountFamilyName == "INCOME")
                        {
                        }
                        else
                            continue;
                    }
                    else
                    {
                        if (item.AccountFamilyName == "ASSET" || item.AccountFamilyName == "LIABILITY")
                        {
                        }
                        else
                            continue;
                    }

                    DataRow rw = this.accountingDataset1.TrialBalanceDetailSummary.NewRow();
                    rw["AccountId"] = item.AccountId;
                    rw["AccountCode"] = item.AccountCode;
                    rw["AccountName"] = item.AccountName;
                    rw["DebitTotal"] = item.Debit;
                    rw["CreditTotal"] = item.Credit;
                    rw["AccountClassName"] = item.AccountClassName;
                    rw["AccountFamilyName"] = item.AccountFamilyName;
                    rw["ReportPart"] = item.ReportPart;
                    rw["TrialBalanceId"] = item.TrialBalanceId;
                    //rw["DocumentId"] = item.DocumentId;

                    this.accountingDataset1.TrialBalanceDetailSummary.Rows.Add(rw);

                    rw = null;
                }
                catch (Exception err)
                {
                    throw;
                }
            }

            if (netSurplus != 0 && !IsIncomeStatement)
            {
                ChartOfAccount netAcc = ChartOfAccount.GetByAccountId(Enterprise.Controls.Globals.CompanyAccountSetup.NetSurplusId);
                DataRow rw = this.accountingDataset1.TrialBalanceDetailSummary.NewRow();
                rw["AccountId"] = netAcc.AccountId;
                rw["AccountCode"] = netAcc.AccountCode;
                rw["AccountName"] = netAcc.AccountName;
                if (netSurplus < 0)
                {
                    rw["DebitTotal"] = Math.Abs(netSurplus);
                    rw["CreditTotal"] = 0;
                }
                else
                {
                    rw["DebitTotal"] = 0;
                    rw["CreditTotal"] = netSurplus;
                }
                rw["AccountClassName"] = netAcc.AccountClassName;
                rw["AccountFamilyName"] = netAcc.AccountFamilyName;
                rw["ReportPart"] = netAcc.ReportPart;
                rw["SortOrder"] = netAcc.SortOrder;
                rw["DocumentId"] = tbHead.DocumentId;
                rw["TrialBalanceId"] = tbHead.TrialBalanceId;

                this.accountingDataset1.TrialBalanceDetailSummary.Rows.Add(rw);
                rw = null;
            }
            this.accountingDataset1.AcceptChanges();
        }


        public void GetTrialBalanceDetailSummary2(TrialBalanceHeader tbHead, bool IsIncomeStatement = true, decimal netSurplus = 0)
        {
            Session session = new Session();
            //  TrialBalanceHeader tbHead = new TrialBalanceHeader();
            TrialBalanceDetailView tbDetail = new TrialBalanceDetailView(session);
            // tbHead = tbHead.GetByStartEndDate(accPeriod.StartDate, accPeriod.EndDate);
            documentInfoViewTableAdapter2.Connection = Enterprise.Controls.Globals.DefaultSqlConnection;
            trialBalanceHeaderTableAdapter2.Connection = Enterprise.Controls.Globals.DefaultSqlConnection;

            this.trialBalanceHeaderTableAdapter2.FillByTrialBalanceHeaderId(this.accountingDataset1.TrialBalanceHeader, tbHead.TrialBalanceId);
            // tbHead = tbHead.GetByStartEndDate(accPeriod.StartDate, accPeriod.EndDate);

            ICollection<TrialBalanceDetailView> tbResult = tbDetail.Execsp_GetTrialBalanceDetailIntoObjects(tbHead.Session, tbHead.TrialBalanceId);

            documentInfoViewTableAdapter2.FillByDocumentId(this.accountingDataset1.DocumentInfoView, tbHead.DocumentId);
            this.accountingDataset1.TrialBalanceSummaryView.Rows.Clear();
            foreach (TrialBalanceDetailView item in tbResult)
            {
                try
                {
                    if (IsIncomeStatement)
                    {
                        if (item.AccountFamilyName == "EXPENSES" || item.AccountFamilyName == "INCOME")
                        {
                        }
                        else
                            continue;
                    }
                    else
                    {
                        if (item.AccountFamilyName == "ASSET" || item.AccountFamilyName == "LIABILITY")
                        {
                        }
                        else
                            continue;
                    }

                    DataRow rw = this.accountingDataset1.TrialBalanceDetailSummary.NewRow();
                    rw["AccountId"] = item.AccountId;
                    rw["AccountCode"] = item.AccountCode;
                    rw["AccountName"] = item.AccountName;
                    rw["DebitTotal"] = item.Debit;
                    rw["CreditTotal"] = item.Credit;
                    rw["AccountClassName"] = item.AccountClassName;
                    rw["AccountFamilyName"] = item.AccountFamilyName;
                    rw["ReportPart"] = item.ReportPart;
                    // rw["SortOrder"] = item.SortOrder;
                    // rw["DocumentId"] = item.DocumentId;

                    this.accountingDataset1.TrialBalanceDetailSummary.Rows.Add(rw);

                    rw = null;
                }
                catch (Exception err)
                {
                    throw;
                }
            }
            if (netSurplus != 0 && !IsIncomeStatement)
            {
                ChartOfAccount netAcc = ChartOfAccount.GetByAccountId(Enterprise.Controls.Globals.CompanyAccountSetup.NetSurplusId);
                DataRow rw = this.accountingDataset1.TrialBalanceDetailSummary.NewRow();
                rw["AccountId"] = netAcc.AccountId;
                rw["AccountCode"] = netAcc.AccountCode;
                rw["AccountName"] = netAcc.AccountName;
                if (netSurplus < 0)
                {
                    rw["DebitTotal"] = Math.Abs(netSurplus);
                    rw["CreditTotal"] = 0;
                }
                else
                {
                    rw["DebitTotal"] = 0;
                    rw["CreditTotal"] = netSurplus;
                }
                rw["AccountClassName"] = netAcc.AccountClassName;
                rw["AccountFamilyName"] = netAcc.AccountFamilyName;
                rw["ReportPart"] = netAcc.ReportPart;
                rw["SortOrder"] = netAcc.SortOrder;
                rw["DocumentId"] = tbHead.DocumentId;

                this.accountingDataset1.TrialBalanceDetailSummary.Rows.Add(rw);
                rw = null;
            }
            this.accountingDataset1.AcceptChanges();
        }

        private decimal expensesTotal = 0;
        private decimal incomeTotal = 0;
        private decimal netIncomeOrLoss = 0;
        public void ComputeDebitCreditTotal()
        {
            foreach (DataRow drg in accountingDataset1.TrialBalanceDetailSummary.Rows)
            {
                string familyName = drg["AccountFamilyName"].ToString();
                if (familyName == "ASSET")
                {
                    drg["DebitBalance"] = Convert.ToDecimal(drg["DebitTotal"]) - Convert.ToDecimal(drg["CreditTotal"]);
                    drg["EndingBalance"] = drg["DebitBalance"];
                }
                else if (familyName == "LIABILITY")
                {
                    drg["CreditBalance"] = Convert.ToDecimal(drg["CreditTotal"]) - Convert.ToDecimal(drg["DebitTotal"]);
                    drg["EndingBalance"] = drg["CreditBalance"];
                }
                else if (familyName == "EXPENSES")
                {
                    drg["DebitBalance"] = Convert.ToDecimal(drg["DebitTotal"]) - Convert.ToDecimal(drg["CreditTotal"]);
                    expensesTotal += Convert.ToDecimal(drg["DebitBalance"]);
                    drg["EndingBalance"] = drg["DebitBalance"];
                }
                else
                {
                    drg["CreditBalance"] = Convert.ToDecimal(drg["CreditTotal"]) - Convert.ToDecimal(drg["DebitTotal"]);
                    incomeTotal += Convert.ToDecimal(drg["CreditBalance"]);
                    drg["EndingBalance"] = drg["CreditBalance"];
                }
            }

            netIncomeOrLoss = incomeTotal - expensesTotal;
        }



        public void PrintIncomeStatement(TrialBalanceHeader tbHeader = null)
        {

            if (tbHeader != null)
            {
                GetTrialBalanceDetailSummary(tbHeader, true);
                ComputeDebitCreditTotal();
            }
            Enterprise.Reports.Accounting.xrptIncomeStatement rpt = new  Accounting.xrptIncomeStatement();

            XRLabel txtChkBy = rpt.FindControl("TextCheckBy", true) as XRLabel;
            XRLabel txtChkByName = rpt.FindControl("TextCheckedByName", true) as XRLabel;
            var CheckedByPersonnelList = Enterprise.Types.GeneratedTypes.XPO.DocumentActionLog.GetPersonnelByActionTakenId(tbHeader.DocumentId, (int)Enterprise.Types.Enum.DocumentStatusActionTaken.Checked);
            if (txtChkBy != null)
            {
                if (CheckedByPersonnelList == null)
                {

                    txtChkBy.Visible = false;
                    txtChkByName.Visible = false;

                }
                else
                {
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


            XRLabel lblPeriod = rpt.FindControl("TextPeriod", true) as XRLabel;
            if (lblPeriod != null)
            {
                lblPeriod.Text = "Period: " + tbHeader.StartDate.ToShortDateString() + " - " + tbHeader.EndDate.ToShortDateString();
            }

            XRLabel lblNetIncome = rpt.FindControl("xrLabelNetIncome", true) as XRLabel;

            XRLabel lblNetLossOrIncome = rpt.FindControl("TextNetIncomeOrLoss", true) as XRLabel;
            if (netIncomeOrLoss < 0)
            {

                //lblNetIncome.Text = Math.Abs(netIncomeOrLoss).ToString("N2");
                rpt.NetIncome = Math.Abs(netIncomeOrLoss);
                lblNetLossOrIncome.Text = " Net Loss";
            }
            else
            {
                // lblNetIncome.Text = netIncomeOrLoss.ToString("N2");
                lblNetLossOrIncome.Text = " Net Income";
                rpt.NetIncome = netIncomeOrLoss;
            }



            rpt.DataSource = (this.accountingDataset1);

            rpt.PaperKind = DevExpress.Drawing.Printing.DXPaperKind.Letter;
            //if (this.inventoryDataset1.StockIssuanceDetailView.Count > 5)
            //  rpt.PageSize = new Size(850, 1100);
            //else
            // rpt.PageSize = new Size(850, 550);
            rpt.DataSource = this.accountingDataset1;

            ReportPrintTool printTool = new ReportPrintTool(rpt);
            //printTool.Print();
            printTool.ShowRibbonPreviewDialog();
        }


        public void PrintBalanceSheet(TrialBalanceHeader tbHeader = null)
        {
            if (tbHeader != null)
            {
                GetTrialBalanceDetailSummary(tbHeader, false);
                ComputeDebitCreditTotal();
            }
            Enterprise.Reports.Accounting.xrptBalanceSheet rpt = new  Accounting.xrptBalanceSheet();

            rpt.DataSource = (this.accountingDataset1);

            rpt.PaperKind = DevExpress.Drawing.Printing.DXPaperKind.Letter;
            //if (this.inventoryDataset1.StockIssuanceDetailView.Count > 5)
            //  rpt.PageSize = new Size(850, 1100);
            //else
            // rpt.PageSize = new Size(850, 550);
            rpt.DataSource = this.accountingDataset1;

            ReportPrintTool printTool = new ReportPrintTool(rpt);
            //printTool.Print();
            printTool.ShowRibbonPreviewDialog();
        }


        public void GenerateBIR_2307(string excelFile, int? providerId, int? authorizedSignaturePersonnelId, DateTime startDate, DateTime endDate, List<DataViewRecord> items = null, Session session = null, bool IsPrint = false, bool IsExportToPDF = false, bool IsSaveAsExcel = false)
        {

            if (session == null)
                session = new Session();

            ContactInfo companyContactInfo = null;
            string companyAddress = "";
            if (Enterprise.Controls.Globals.DefaultCompany.CompanyContactInfoId > 0)
            {
                companyContactInfo = ContactInfo.GetByContactInfoId(Enterprise.Controls.Globals.DefaultCompany.CompanyContactInfoId);
                if (companyContactInfo != null)
                    if (companyContactInfo.Address1 != null)
                        companyAddress = companyContactInfo.Address2;
            }

            string companyTIN1 = "";
            string companyTIN2 = "";
            string companyTIN3 = "";
            string companyTIN4 = "";

            if (Enterprise.Controls.Globals.DefaultCompany.TIN != null)
            {
                companyTIN1 = Enterprise.Controls.Globals.DefaultCompany.TIN.Substring(0, 3);
                companyTIN2 = Enterprise.Controls.Globals.DefaultCompany.TIN.Substring(4, 3);
                companyTIN3 = Enterprise.Controls.Globals.DefaultCompany.TIN.Substring(8, 3);
                companyTIN4 = Enterprise.Controls.Globals.DefaultCompany.TIN.Substring(12, 3);
            }


            Provider supplier = Provider.GetByProviderId((int)providerId, session);
            ContactInfo supplierContact = null;
            string supplierTIN1 = "";
            string supplierTIN2 = "";
            string supplierTIN3 = "";
            string supplierTIN4 = "";
            if (supplier.TIN != null)
            {
                supplierTIN1 = supplier.TIN.Substring(0, 3);
                supplierTIN2 = supplier.TIN.Substring(4, 3);
                supplierTIN3 = supplier.TIN.Substring(8, 3);
                if (supplier.TIN.Trim().Length == 15)
                    supplierTIN4 = supplier.TIN.Substring(12, 3);
            }

            string fileName = "BIR2307 - " + supplier.ProviderName.Trim().Replace('.', ' ') + " " + startDate.ToShortDateString().Replace('/', '-') + " - " + endDate.ToShortDateString().Replace('/', '-');


            if (supplier.ContactInfoId != null)
            {
                supplierContact = ContactInfo.GetByContactInfoId((int)supplier.ContactInfoId, session);

            }

            Biodata personnelInfo = null;
            Personnel authorizedPersonnel = Personnel.GetByPersonnelId((int)authorizedSignaturePersonnelId, session);
            if (authorizedPersonnel.ResumeId != null)
                personnelInfo = Biodata.GetByBiodataId((int)authorizedPersonnel.ResumeId, session);

            CultureInfo ci = new CultureInfo("en-us");

            if (excelFile == string.Empty)
                return;

            Workbook workbook = new Workbook();
            // Load a workbook from the file. 
            workbook.LoadDocument(@excelFile, DevExpress.Spreadsheet.DocumentFormat.Xlsx);
            // Access a worksheet by its index. 
            Worksheet worksheet1 = workbook.Worksheets["Page1"];
            Worksheet worksheet2 = workbook.Worksheets["Page2"];

            //CellRange cellCompanyName = worksheet1.Range["WB_CompanyName"];
            //if (cellCompanyName != null)
            //{
            //    cellCompanyName.SetValue(Globals.DefaultCompany.CompanyName);

            //    CellRange cellAddress1 = worksheet1.Range["WB_BranchAddress"];
            //    cellAddress1.SetValue(Globals.DefaultBranch.BranchAddress);
            //}
            //CellRange cellBranchName = worksheet1.Range["WB_BranchName"];
            ////CellRange cellAddress2 = worksheet1.Range["Address2"];
            //cellBranchName.SetValue(Globals.DefaultBranch.BranchName);

            //CellRange cellBillMonth = worksheet1.Range["WB_BillMonth"];
            ////CellRange cellAddress2 = worksheet1.Range["Address2"];
            //cellBillMonth.SetValue(Convert.ToString(item["BillMonth"]).ToUpper());
            //Shape sh = worksheet1.Shapes.Item("Rectangle 528");

            foreach (Shape shape in worksheet1.Shapes)
            {
                ShapeText shape1 = shape.ShapeText;
                // Create a text range.
                if (shape1 != null)
                {
                    ShapeTextRange range = shape1.Characters();
                    switch (shape.Name)
                    {
                        case "Rectangle 138":
                            range.Text = startDate.Month.ToString().PadLeft(2, '0');
                            break;
                        case "Rectangle 543":
                            range.Text = startDate.Day.ToString().PadLeft(2, '0');
                            break;
                        case "Rectangle 19":
                            range.Text = (startDate.Year - 2000).ToString();
                            break;
                        case "Rectangle 292":
                            range.Text = endDate.Month.ToString().PadLeft(2, '0');
                            break;
                        case "Rectangle 541":
                            range.Text = endDate.Day.ToString().PadLeft(2, '0');
                            break;
                        case "Rectangle 287":
                            range.Text = (endDate.Year - 2000).ToString();
                            break;
                        case "Rectangle 27":
                            range.Text = supplierTIN1;
                            break;
                        case "Rectangle 25":
                            range.Text = supplierTIN2;
                            break;
                        case "Rectangle 24":
                            range.Text = supplierTIN3;
                            break;
                        case "Rectangle 22":
                            range.Text = supplierTIN4;
                            break;
                        case "Rectangle 526":
                            range.Text = supplier.ProviderName.ToUpper();
                            break;
                        case "Rectangle 528":
                            range.Text = supplierContact != null ? supplierContact.Address1 : "";
                            break;
                        case "Rectangle 540":
                            range.Text = Enterprise.Controls.Globals.DefaultCompany.CompanyName.ToUpper();
                            break;
                        case "Rectangle 496":
                            range.Text = companyTIN1;
                            break;
                        case "Rectangle 494":
                            range.Text = companyTIN2;
                            break;
                        case "Rectangle 493":
                            range.Text = companyTIN3;
                            break;
                        case "Rectangle 491":
                            range.Text = companyTIN4;
                            break;
                        case "Rectangle 447":
                            range.Text = companyAddress;
                            break;
                    }
                }

            }
            if (items != null)
            {
                if (items.Count > 0)
                {
                    int cellRowStart = 33;
                    decimal totalAmount = 0;
                    decimal totalVAT = 0;

                    for (int i = 0; i <= items.Count - 1; i++)
                    {
                        Cell cellColumnTotal = worksheet1.Cells["AF" + (cellRowStart + i).ToString()];
                        cellColumnTotal.SetValue(Convert.ToDecimal(items[i]["TotalAmount"]));
                        Cell cellColumnVAT = worksheet1.Cells["AK" + (cellRowStart + i).ToString()];
                        cellColumnVAT.SetValue(Convert.ToDecimal(items[i]["VAT_Amount"]));
                        totalAmount += Convert.ToDecimal(items[i]["TotalAmount"]);
                        totalVAT += Convert.ToDecimal(items[i]["VAT_Amount"]);
                    }

                    Cell cellColumnGrandTotal = worksheet1.Cells["AF46"];
                    cellColumnGrandTotal.SetValue(Convert.ToDecimal(totalAmount));
                    Cell cellColumnTotalVAT = worksheet1.Cells["AK46"];
                    cellColumnTotalVAT.SetValue(Convert.ToDecimal(totalVAT));
                }
            }


            if (authorizedPersonnel != null)
            {
                Cell cellAutorizedSignatureName = worksheet1.Cells["B68"];
                cellAutorizedSignatureName.SetValue(authorizedPersonnel.FullNameWithMiddleInitial().ToUpper());

                if (personnelInfo != null)
                {
                    if (personnelInfo.TIN != null)
                    {
                        Cell cellAutorizedSignatureNameTIN = worksheet1.Cells["W68"];
                        cellAutorizedSignatureNameTIN.SetValue(personnelInfo.TIN);
                    }
                    if (personnelInfo.Designation != null)
                    {
                        Cell cellAutorizedSignatureTitle = worksheet1.Cells["AG68"];
                        cellAutorizedSignatureTitle.SetValue(personnelInfo.Designation);
                    }
                }

            }

            worksheet1.ActiveView.Orientation = PageOrientation.Portrait;
            // Select paper size. 
            worksheet1.ActiveView.PaperKind = DevExpress.Drawing.Printing.DXPaperKind.Folio;
            worksheet1.ActiveView.Margins.Top = (float)57.0;
            worksheet1.ActiveView.Margins.Bottom = (float)57.0;

            worksheet2.ActiveView.Orientation = PageOrientation.Portrait;
            // Select paper size. 
            worksheet2.ActiveView.PaperKind = DevExpress.Drawing.Printing.DXPaperKind.Folio;
            worksheet2.ActiveView.Margins.Top = (float)57.0;
            worksheet2.ActiveView.Margins.Bottom = (float)57.0;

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
                printingSystem.PageSettings.PageSettings.PaperSize = new System.Drawing.Printing.PaperSize("Folio", 850, 1300);

                using (PrintableComponentLink link = new PrintableComponentLink(printingSystem))
                {
                    Workbook wb = new Workbook();
                    wb.Worksheets[0].CopyFrom(worksheet1);
                    wb.Worksheets.Add();
                    wb.Worksheets[1].CopyFrom(worksheet2);

                    link.Component = wb;
                    link.CreateDocument();
                    if (IsExportToPDF && !IsPrint)
                    {

                        PdfExportOptions pdfExportOption = new PdfExportOptions();
                        pdfExportOption.DocumentOptions.Author = "(McREAD) Edwin Dahino Macabasa (edmcread@gmail.com)";
                        pdfExportOption.DocumentOptions.Title = "Certificate of Creditable Tax Withheld At Source";
                        pdfExportOption.DocumentOptions.Subject = supplier.ProviderName;
                        SaveFileDialog CSVfile;
                        CSVfile = McREAD.Utilities.VBFunctions.SaveFile("Export BIR Form 2307", fileName + ".pdf", "PDF | *.pdf", "*.pdf");
                        if (CSVfile != null)
                            link.ExportToPdf(CSVfile.FileName, pdfExportOption);
                    }
                    if (IsSaveAsExcel && !IsPrint)
                    {
                        XlsxExportOptions xlsxfExportOption = new XlsxExportOptions();
                        xlsxfExportOption.DocumentOptions.Author = "(McREAD) Edwin Dahino Macabasa (edmcread@gmail.com)";
                        xlsxfExportOption.DocumentOptions.Title = "Certificate of Creditable Tax Withheld At Source";
                        xlsxfExportOption.DocumentOptions.Subject = supplier.ProviderName;
                        xlsxfExportOption.ExportMode = XlsxExportMode.SingleFile;
                        xlsxfExportOption.FitToPrintedPageHeight = true;
                        SaveFileDialog CSVfile;
                        CSVfile = McREAD.Utilities.VBFunctions.SaveFile("Export BIR Form 2307", fileName + ".xlsx", "xlsx | *.xlsx", "*.xlsx");
                        if (CSVfile != null)
                            link.ExportToXlsx(CSVfile.FileName, xlsxfExportOption);
                    }
                    if (IsPrint)
                        link.Print();
                    else
                    {
                        if (!IsSaveAsExcel && !IsExportToPDF)
                        {
                            // Override the Send Pdf command.
                            var commHandler = new Enterprise.Controls.Reports.MyCommandHandler();
                            commHandler.FileName = fileName;
                            commHandler.contactName = string.Empty;
                            commHandler.DocumentTitle = "Certificate of Creditable Tax Withheld At Source";
                            link.PrintingSystem.AddCommandHandler(commHandler);

                            //printTool.ShowPreviewDialog();
                            link.ShowPreviewDialog();
                        }
                    }
                }
            }
            // workbook.Dispose();
        }
        
        public void PrintCheck(int voucherId, bool IsPrint = false, string reportName = null, bool IsDesign = false)
        {

            //Thread thread = new Thread(() =>
            //{
            //    this.checkRegisterTableAdapter.Connection = Enterprise.Controls.Globals.DefaultSqlConnection;
            //    this.checkRegisterTableAdapter.FillByVoucherId(this.accountingDataset1.CheckRegister, Convert.ToInt32(voucherId));
            //    //var rpt = new object();
            //    Enterprise.Reports.Accounting.xrptCheck rpt = new xrptCheck();
            //    // rpt.RestoreReportLayout(rpt.Name);
            //    McREAD.Utilities.CFunctions.RestoreReportLayout(this.Name, rpt, HomeFolder: Enterprise.Controls.Globals.SettingsFolder);

            //    // rpt.PaperKind = DevExpress.Drawing.Printing.DXPaperKind.Custom;
            //    //if (this.inventoryDataset1.StockIssuanceDetailView.Count > 5)
            //    // rpt.PageSize = new Size(850, 1100);
            //    //else
            //    // rpt.PageSize = new Size(850, 550);

            //    rpt.DataSource = this.accountingDataset1;

            //    ReportPrintTool printTool = new ReportPrintTool(rpt);
            //    //printTool.Print();
            //    printTool.ShowPreviewDialog();
            //    //ReportDesignTool designTool = new ReportDesignTool(rpt);
            //    //designTool();
            //}
            //);
            //thread.SetApartmentState(ApartmentState.STA);
            //thread.Name = "PreviewARSummaryAccordingToSOA";
            ////Program.threads.Add(thread);
            //thread.Start();

        }


        #endregion AccountingPrintTool

        #region "GenerateReport"

        public async void GenerateReportDocument(McREAD.Interfaces.ReportData reportData)
        {
            if (!McREAD.Utilities.MoreFunctions.IsInDesignMode())
            {
                try
                {

                    if (reportData.DocumentType.IsVoucher)
                    {
                        // Create a TaskCompletionSource to wait for the form to be shown
                        var shownTcs = new TaskCompletionSource<bool>();

                        await PrintVoucherAsync(reportData.Parameters, previewShownTcs: shownTcs);

                        // Wait only for the form to be shown, not closed
                        await shownTcs.Task;
                    }
                    else
                    {
                        if (reportData.DocumentType.DocCode == Enterprise.Controls.DocumentTypeCodes.CashSalesInvoiceDocumentCode.ToUpper())
                        {
                            GenerateCashReceipt(reportData.Parameters);
                        }
                    }
                }
                catch (Exception err)
                {
                    Enterprise.Controls.Globals.LogError(err);
                    MessageBox.Show(err.Message);
                }
            }
        }


        public async Task GenerateReportDocumentAsync(McREAD.Interfaces.ReportData reportData, TaskCompletionSource<bool> previewShownTcs = null)
        {
            if (!McREAD.Utilities.MoreFunctions.IsInDesignMode())
            {
                try
                {
                    // Create a TaskCompletionSource to wait for the form to be shown
                    var shownTcs = new TaskCompletionSource<bool>();

                    if (reportData.DocumentType.IsVoucher)
                    {
                        await this.GenerateVoucherAsync(reportData.Parameters, previewShownTcs: shownTcs);
                        // Wait only for the form to be shown, not closed
                        await shownTcs.Task;
                    }
                    else
                    {
                        bool IsGenerateVoucher = reportData.Parameters.ContainsKey("IsGenerateVoucher") ? Convert.ToBoolean(reportData.Parameters["IsGenerateVoucher"]) : false;
                        if (IsGenerateVoucher)
                        {
                            await this.GenerateVoucherAsync(reportData.Parameters, previewShownTcs: shownTcs);
                        }
                        else 
                        {
                            int cashReceiptId = reportData.Parameters.ContainsKey("CashReceiptId") ? Convert.ToInt32(reportData.Parameters["CashReceiptId"]) : 0;

                            if (cashReceiptId > 0)
                            {
                                PrintCashReceipt(reportData.Parameters);
                            }
                        }
                    }
                }
                catch (Exception err)
                {
                    Enterprise.Controls.Globals.LogError(err);
                    MessageBox.Show(err.Message);
                }
            }
        }


        public void GenerateVoucher(Dictionary<string, object> parameters) //,int voucherId, bool IsSuppressedCheckInfo, bool IsPrint = false, string reportName = null, bool IsPrintSignature = false, bool IsPreviewPrint = false, ArrayList preApprovePersonnelIds = null, int? preparedByPersonnelId = null, bool isAllowCancelled = false)
        {
            if (!McREAD.Utilities.MoreFunctions.IsInDesignMode())
            {
                try
                {
                    int voucherId = Convert.ToInt32(parameters["VoucherId"]);
                    bool isAllowCancelled = parameters.ContainsKey("isAllowCancelled") ? Convert.ToBoolean(parameters["isAllowCancelled"]) : false;
                    bool IsPrint = parameters.ContainsKey("IsPrint") ? Convert.ToBoolean(parameters["IsPrint"]) : false;
                    bool IsPrintSignature = parameters.ContainsKey("IsPrintSignature") ? Convert.ToBoolean(parameters["IsPrintSignature"]) : false;
                    ArrayList preApprovePersonnelIds = parameters.ContainsKey("preApprovePersonnelIds") ? (ArrayList)parameters["preApprovePersonnelIds"] : null;
                    int? preparedByPersonnelId;
                    if (parameters.ContainsKey("preparedByPersonnelId"))
                    {
                        preparedByPersonnelId = Convert.ToInt32(parameters["preparedByPersonnelId"]);
                    }
                    else
                    {
                        preparedByPersonnelId = null;
                    }

                    bool IsSuppressedCheckInfo = parameters.ContainsKey("IsSuppressedCheckInfo") ? Convert.ToBoolean(parameters["IsSuppressedCheckInfo"]) : false;
                    string reportName = parameters.ContainsKey("ReportName") ? Convert.ToString(parameters["ReportName"]) : null;
                    bool IsPreviewPrint = parameters.ContainsKey("IsPreviewPrint") ? Convert.ToBoolean(parameters["IsPreviewPrint"]) : false;

                    Thread thread = new Thread(() =>
                    {
                        this.voucherHeaderViewTableAdapter.Connection = Enterprise.Controls.Globals.DefaultSqlConnection;
                        this.voucherDetailViewTableAdapter.Connection = Enterprise.Controls.Globals.DefaultSqlConnection;
                        this.documentInfoViewTableAdapter.Connection = Enterprise.Controls.Globals.DefaultSqlConnection;


                        int actionTakenId = (int)Enterprise.Types.Enum.DocumentStatusActionTaken.Approved;


                        Session session = new Session();
                        // this.ShowWaitForm();
                        // this.SetWaitFormDescription("Generating Print Document...");
                        VoucherHeader voucherHeader = new VoucherHeader();
                        voucherHeader = voucherHeader.Load(Convert.ToInt32(voucherId));
                        if (voucherHeader != null)
                        {
                            DocumentLog doclog = DocumentLog.GetByDocumentId(voucherHeader.DocumentId);

                            XPCollection listOfPersonnelApproved = null;
                            this.accountingDataset1.Clear();


                            this.documentInfoViewTableAdapter.FillByDocumentId(this.accountingDataset1.DocumentInfoView, Convert.ToInt32(voucherHeader.DocumentId));

                            DocumentInfoView docInfoRow = DocumentInfoView.GetByDocumentId(voucherHeader.DocumentId);

                            this.voucherHeaderViewTableAdapter.FillByVoucherId(this.accountingDataset1.VoucherHeaderView, voucherId);


                            DataRow voucherHeaderView = this.accountingDataset1.VoucherHeaderView.Rows[0] as DataRow;

                            this.accountingDataset1.VoucherDetailView.Rows.Clear();

                            this.voucherDetailViewTableAdapter.FillByVoucherId(this.accountingDataset1.VoucherDetailView, voucherId);

                            if (!isAllowCancelled)
                            {
                                if (!Convert.IsDBNull(voucherHeaderView["IsCancelled"]))
                                {
                                    if (Convert.ToBoolean(voucherHeaderView["IsCancelled"]))
                                    {
                                    }
                                }
                                bool hasDeletedItems = false;

                                foreach (DataRow drR in this.accountingDataset1.VoucherDetailView)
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
                                    this.accountingDataset1.VoucherDetailView.AcceptChanges();
                            }

                            foreach (DataRow dr in this.accountingDataset1.VoucherDetailView)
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



                            Enterprise.Reports.Accounting.xrptVoucher rpt = new Accounting.xrptVoucher();
                            bool IsRptCustomized = McREAD.Utilities.CFunctions.RestoreReportLayout(this.Name + doclog.DocCode, rpt, HomeFolder: Enterprise.Controls.Globals.SettingsFolder);

                            var rrNo = rpt.Report.FindControl("xrBarCodeVoucherNo", true);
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

                            foreach (DataRow row in this.accountingDataset1.VoucherDetailView)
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
                                if (this.accountingDataset1.VoucherDetailView.Rows.Count > 7)
                                {
                                    rpt.PageSize = new Size(850, 1100);
                                    rpt.PaperKind = DevExpress.Drawing.Printing.DXPaperKind.Letter;
                                    rpt.Landscape = false;
                                }

                                if (isCheckPresent && this.accountingDataset1.VoucherDetailView.Rows.Count == 7)
                                {
                                    rpt.PageSize = new Size(850, 1100);
                                    //rpt.PageSize =  
                                    rpt.PaperKind = DevExpress.Drawing.Printing.DXPaperKind.Letter;
                                    rpt.Landscape = false;
                                }

                                if (!isCheckPresent && this.accountingDataset1.VoucherDetailView.Rows.Count < 7)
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


                            rpt.DataSource = (this.accountingDataset1);

                            //if (this.accountingDataset1.VoucherDetailView.Rows.Count <= 4)
                            //{
                            //    // XRControl chkBand = rpt.FindControl("DetailSectionLast", true) as XRControl;
                            //    chkBand.Visible = true;
                            //}
                            //if (this.accountingDataset1.VoucherDetailView.Rows.Count > 4 && this.accountingDataset1.VoucherDetailView.Rows.Count < 8)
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

                                printTool.ShowRibbonPreviewDialog();
                            }



                        }
                    });
                    thread.SetApartmentState(ApartmentState.STA);
                    thread.Name = Convert.ToInt32(voucherId).ToString();
                    //Program.threads.Add(thread);
                    thread.Start();
                }
                catch (Exception err)
                {
                    Enterprise.Controls.Globals.LogError(err);


                    MessageBox.Show(err.Message);
                }
            }


        }


        public async Task GenerateVoucherAsync(Dictionary<string, object> parameters, TaskCompletionSource<bool> previewShownTcs = null) //,int voucherId, bool IsSuppressedCheckInfo, bool IsPrint = false, string reportName = null, bool IsPrintSignature = false, bool IsPreviewPrint = false, ArrayList preApprovePersonnelIds = null, int? preparedByPersonnelId = null, bool isAllowCancelled = false)
        {
            if (!McREAD.Utilities.MoreFunctions.IsInDesignMode())
            {
                try
                {
                    int voucherId = Convert.ToInt32(parameters["VoucherId"]);
                    bool isAllowCancelled = parameters.ContainsKey("isAllowCancelled") ? Convert.ToBoolean(parameters["isAllowCancelled"]) : false;
                    bool IsPrint = parameters.ContainsKey("IsPrint") ? Convert.ToBoolean(parameters["IsPrint"]) : false;
                    bool IsPrintSignature = parameters.ContainsKey("IsPrintSignature") ? Convert.ToBoolean(parameters["IsPrintSignature"]) : false;
                    ArrayList preApprovePersonnelIds = parameters.ContainsKey("preApprovePersonnelIds") ? (ArrayList)parameters["preApprovePersonnelIds"] : null;
                    int? preparedByPersonnelId;
                    if (parameters.ContainsKey("preparedByPersonnelId"))
                    {
                        preparedByPersonnelId = Convert.ToInt32(parameters["preparedByPersonnelId"]);
                    }
                    else
                    {
                        preparedByPersonnelId = null;
                    }

                    bool IsSuppressedCheckInfo = parameters.ContainsKey("IsSuppressedCheckInfo") ? Convert.ToBoolean(parameters["IsSuppressedCheckInfo"]) : false;
                    string reportName = parameters.ContainsKey("ReportName") ? Convert.ToString(parameters["ReportName"]) : null;
                    bool IsPreviewPrint = parameters.ContainsKey("IsPreviewPrint") ? Convert.ToBoolean(parameters["IsPreviewPrint"]) : false;

                    await Task.Run(() =>
                    {
                        var thread = new Thread(async () =>
                        {
                            try
                            {
                                await PrintVoucherOnThreadAsync(voucherId, IsSuppressedCheckInfo, IsPrint,
                                    reportName, IsPrintSignature, IsPreviewPrint,
                                    preApprovePersonnelIds, preparedByPersonnelId,
                                    isAllowCancelled, previewShownTcs);
                            }
                            catch (Exception err)
                            {
                                /* handle error */
                                throw err;
                            }
                        });

                        thread.SetApartmentState(ApartmentState.STA);
                        thread.Start();
                    });
                }
                catch (Exception err)
                {
                    Enterprise.Controls.Globals.LogError(err);


                    MessageBox.Show(err.Message);
                }
            }


        }


        public void GenerateCashReceipt(Dictionary<string, object> parameters) //int DocumentId, bool IsSuppressedCheckInfo, bool IsPrint = false, string reportName = null, bool IsPrintSignature = false, bool IsPreviewPrint = false, ArrayList preApprovePersonnelIds = null, int? preparedByPersonnelId = null, bool IsDesign = false)
        {
            if (!McREAD.Utilities.MoreFunctions.IsInDesignMode())
            {
                try
                {
                    int voucherId = Convert.ToInt32(parameters["VoucherId"]);
                    int cashReceiptId= parameters.ContainsKey("CashReceiptId") ? Convert.ToInt32(parameters["CashReceiptId"]) : 0;


                    bool IsSuppressedCheckInfo = parameters.ContainsKey("IsSuppressedCheckInfo") ? Convert.ToBoolean(parameters["IsSuppressedCheckInfo"]) : false;
                    bool isAllowCancelled = parameters.ContainsKey("isAllowCancelled") ? Convert.ToBoolean(parameters["isAllowCancelled"]) : false;
                    bool IsPrint = parameters.ContainsKey("IsPrint") ? Convert.ToBoolean(parameters["IsPrint"]) : false;
                    bool IsPrintSignature = parameters.ContainsKey("IsPrintSignature") ? Convert.ToBoolean(parameters["IsPrintSignature"]) : false;

                    ArrayList preApprovePersonnelIds = parameters.ContainsKey("preApprovePersonnelIds") ? (ArrayList)parameters["preApprovePersonnelIds"] : null;

                    int? preparedByPersonnelId;
                    if (parameters.ContainsKey("preparedByPersonnelId"))
                    {
                        preparedByPersonnelId = Convert.ToInt32(parameters["preparedByPersonnelId"]);
                    }
                    else
                    {
                        preparedByPersonnelId = null;
                    }

                    string reportName = parameters.ContainsKey("ReportName") ? Convert.ToString(parameters["ReportName"]) : null;
                    bool IsPreviewPrint = parameters.ContainsKey("IsPreviewPrint") ? Convert.ToBoolean(parameters["IsPreviewPrint"]) : false;
                    bool IsDesign = parameters.ContainsKey("IsDesign") ? Convert.ToBoolean(parameters["IsDesign"]) : false;



                    Thread thread = new Thread(async () =>
                    {
                        var localDataset = new AccountingDataset();
                        //this.voucherHeaderViewTableAdapt mer.Connection = Enterprise.Controls.Globals.DefaultSqlConnection;
                        //this.voucherDetailViewTableAdapter.Connection = Enterprise.Controls.Globals.DefaultSqlConnection;
                        //this.documentInfoViewTableAdapter.Connection = Enterprise.Controls.Globals.DefaultSqlConnection;
                        //this.managersViewTableAdapter.Connection = Enterprise.Controls.Globals.DefaultSqlConnection;
                        //this.cashReceiptViewTableAdapter.Connection = Enterprise.Controls.Globals.DefaultSqlConnection;
                        //this.cashReceiptTableAdapter.Connection = Enterprise.Controls.Globals.DefaultSqlConnection;
                        //this.cashReceiptDetailViewTableAdapter.Connection = Enterprise.Controls.Globals.DefaultSqlConnection;

                     

                            int actionTakenId = (int)Enterprise.Types.Enum.DocumentStatusActionTaken.Approved;

                        //Session session = new Session();
                        // this.ShowWaitForm();
                        // this.SetWaitFormDescription("Generating Print Document...");
                        CashReceipt cashReceipt = null;
                        if (DocumentId > 0)
                        cashReceipt = CashReceipt.GetByDocumentId(DocumentId);
                        if (cashReceiptId == 0)
                        {
                            MessageBox.Show("Cash Receipt not found for Document ID: " + DocumentId, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            return;
                        }
                        else
                        {
                            cashReceipt = CashReceipt.GetByCashReceiptId(cashReceiptId, session: null);

                        }
                        DocumentInfoView doclog = DocumentInfoView.GetByDocumentId((int)cashReceipt.DocumentId);

                        XPCollection listOfPersonnelApproved = null;

                       // this.documentInfoViewTableAdapter.FillByDocumentId(this.accountingDataset1.DocumentInfoView, Convert.ToInt32(cashReceipt.DocumentId));


                        DocumentInfoView docInfoRow = DocumentInfoView.GetByDocumentId((int)cashReceipt.DocumentId);// this.accountingDataset1.DocumentInfoView.Rows[0];


                        // rpt.ReportFooterSectionCheck.SectionFormat.EnableSuppress = IsSuppressedCheckInfo;
                        //this.voucherHeaderViewTableAdapter.FillByVoucherId(this.accountingDataset1.VoucherHeaderView, cashReceipt.VoucherId);
                        // this.voucherDetailViewTableAdapter1.FillByVoucherId(this.enterpriseDataset1.VoucherDetailView, voucherId);
                        //this.managersViewTableAdapter.Fill(this.accountingDataset1.ManagersView);
                        //this.cashReceiptViewTableAdapter.FillByVoucherId(this.accountingDataset1.CashReceiptView, cashReceipt.VoucherId);
                        //this.cashReceiptTableAdapter.FillByVoucherId(this.accountingDataset1.CashReceipt, cashReceipt.VoucherId);
                        // this.cashReceiptViewTableAdapter.FillByVoucherId(this.accountingDataset1.CashReceiptView, cashReceipt.VoucherId);

                        //this.voucherDetailViewTableAdapter.FillByVoucherId(this.accountingDataset1.VoucherDetailView, cashReceipt.VoucherId);
                        //       if (this.accountingDataset1.CashReceipt.Rows.Count <= 2)
                        //       {
                        //int cashReceiptId = cashReceipt.CashReceiptId; // Convert.ToInt32(this.accountingDataset1.CashReceipt.Rows[0]["CashReceiptId"]);

                        //this.cashReceiptDetailTableAdapter.FillByCashReceiptId(this.accountingDataset1.CashReceiptDetail, cashReceipt.CashReceiptId);
                        //this.cashReceiptDetailViewTableAdapter.FillByCashReceiptId(this.accountingDataset1., cashReceipt.CashReceiptId);



                        //     }
                        //  DataRow cashReceiptView = null;

                        using (UnitOfWork session = new UnitOfWork())
                        {
                            await Enterprise.Controls.Globals.CopyToDataSetAsync<AccountingDataset>(viewName: "ManagersView", dataSet: localDataset, session: session);

                            await Enterprise.Controls.Globals.CopyToDataSetAsync<AccountingDataset>(viewName: "DocumentInfoView", whereClause: $"DocumentId={cashReceipt.DocumentId}", dataSet: localDataset, session: session);

                            await Enterprise.Controls.Globals.CopyToDataSetAsync<AccountingDataset>(viewName: "VoucherHeaderView", whereClause: $"VoucherId={cashReceipt.VoucherId}", dataSet: localDataset, session: session);

                            await Enterprise.Controls.Globals.CopyToDataSetAsync<AccountingDataset>(viewName: "VoucherDetailView", whereClause: $"VoucherId={cashReceipt.VoucherId}", dataSet: localDataset, session: session);

                            await Enterprise.Controls.Globals.CopyToDataSetAsync<AccountingDataset>(viewName: "CashReceiptView", whereClause: $"VoucherId={cashReceipt.VoucherId}", dataSet: localDataset, session: session);

                            await Enterprise.Controls.Globals.CopyToDataSetAsync<AccountingDataset>(viewName: "CashReceiptDetailView", whereClause: $"CashReceiptId={cashReceipt.CashReceiptId}", dataSet: localDataset, session: session);


                            DataRow cashReceiptViewRow = null;
                            if (this.accountingDataset1.CashReceiptView.Rows.Count > 0)
                            {
                                cashReceiptViewRow = this.accountingDataset1.CashReceiptView.Rows[0] as DataRow;
                                // cashReceiptView = this.accountingDataset1.CashReceiptView.Rows[0] as DataRow;
                            }


                            foreach (DataRow dr in this.accountingDataset1.VoucherDetailView)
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


                            Enterprise.Reports.Accounting.xrptCashReceipt0 rpt = new Accounting.xrptCashReceipt0();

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
                                if (this.accountingDataset1.CashReceiptDetail.Rows.Count > 7)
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


                            rpt.DataSource = (this.accountingDataset1);


                            if (IsDesign)
                            {
                                ReportDesignTool designTool = new ReportDesignTool(rpt);
                                designTool.ShowRibbonDesignerDialog();
                                if (MessageBox.Show("Do you want to save the Report Template?", "Save Report Template", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)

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

                                    printTool.ShowRibbonPreviewDialog();
                                }
                            }
                        }
                    });
                    thread.SetApartmentState(ApartmentState.STA);
                    thread.Name = $"PrintCashReceipt-{DocumentId.ToString()}";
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


        public void InitReportFactory()
        {
           // throw new NotImplementedException();
        }



        #endregion "GenerateReport"
    }
}
