using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using Enterprise.Types.GeneratedTypes.XPO;
//using CrystalDecisions.CrystalReports.Engine;
using DevExpress.LookAndFeel;
using DevExpress.XtraGrid.Views.Grid;
using System.Drawing.Printing;
using DevExpress.Xpo;
using  DevExpress.Xpo.DB;
//using McREAD.Forms;
using DevExpress.XtraEditors ;
using DevExpress.XtraSplashScreen;
using Enterprise.Controls.Helpers;
using DevExpress.Spreadsheet;
using System.IO;
using DevExpress.XtraPrinting;
using DevExpress.Utils.Menu;
using Enterprise.Types.Generated.XPO.Database;
using Enterprise.Controls.Tools;

namespace Enterprise.Controls
{
    public partial class xfrmVoucher : Forms.xfrmBaseForm
    {
        ReportTool reportTool = new ReportTool();
        public xfrmVoucher()
        {
            this.SetFormSkin(this.GetType().Name);
            InitializeComponent();

            if (Globals.LoggedPersonnel.AccountIsRoaming)
            {
                this.iBranchSelection.Visibility = DevExpress.XtraBars.BarItemVisibility.Always;
                this.ribbonPageGroupBranchSelection.Visible = true;
            }
            //this.layoutControlGroupCVFooter.Expanded = false;
            //this.LookAndFeel.SkinName = global::Enterprise.UI.Properties.Settings.Default.DefaultSkin;

        }
        // Declare the delegate (if using non-generic pattern).
        public delegate void OnVoucherSavedEventHandler(object sender, EventArgs e);

        // Declare the event.
        public event OnVoucherSavedEventHandler OnVoucherSavedEvent;

        // Wrap the event in a protected virtual method
        // to enable derived classes to raise the event.
        protected virtual void RaiseOnVoucherSavedEvent()
        {
            // Raise the event by using the () operator.
            if (OnVoucherSavedEvent != null)
                OnVoucherSavedEvent(this, new EventArgs());
        }
        public delegate void OnCheckSavedEventHandler(object sender, EventArgs e);

        // Declare the event.
        public event OnCheckSavedEventHandler OnCheckSavedEvent;

        // Wrap the event in a protected virtual method
        // to enable derived classes to raise the event.
        protected virtual void RaiseOnCheckSavedEvent()
        {
            // Raise the event by using the () operator.
            if (OnCheckSavedEvent != null)
                OnCheckSavedEvent(this, new EventArgs());
        }

        public bool IsBalance
        {
            get;
            set;
        }

        private void xctlAccountDetails21_OnBothSidesBalancedUpdatedEvent(object sender, EventArgs e)
        {
            IsBalance = true;
            this.xctlVoucherHeader1.TotalAmount = this.xctlAccountDetails1.TotalAmount;
        }

        private void xctlAccountDetails21_OnBothSidesNotBalancedUpdatedEvent(object sender, EventArgs e)
        {
            IsBalance = false;
        }

        public void SaveVoucher(bool IsValidate = false, bool noPrompt = false)
        {
            if (!noPrompt)
            {
                if (MessageBox.Show("About to save " + this.xctlVoucherHeader1.DocCode, "Save " + this.xctlVoucherHeader1.DocCode, MessageBoxButtons.OKCancel) == System.Windows.Forms.DialogResult.OK)
                {
                    Session session = null;
                    if (Enterprise.Controls.Globals.DataSessions.SessionCloud != null)
                        session = Enterprise.Controls.Globals.DataSessions.SessionCloud;
                    else
                        session = new Session();

                    this.ShowWaitForm();
                    this.SetWaitFormDescription("Saving " + this.xctlVoucherHeader1.DocCode + " ....");

                    this.xctlVoucherHeader1.Tag = this.Tag;
                    this.xctlAccountDetails1.Tag = this.Tag;
                    this.xctlVoucherHeader1.GetActiveBranchCompanyAccountingSetup();
                    VoucherHeader voucherHeader = null;

                    if (this.xctlVoucherHeader1.VoucherHeader == null)
                        this.xctlVoucherHeader1.VoucherHeader = this.xctlVoucherHeader1.Save(this.xctlVoucherHeader1.DocCode + " Entry", IsValidate, session: session);
                    else
                    {
                        // voucherHeader = this.xctlVoucherHeader1.VoucherHeader as VoucherHeader;
                        this.xctlVoucherHeader1.VoucherHeader = this.xctlVoucherHeader1.Save(this.xctlVoucherHeader1.VoucherHeader, "Edit " + xctlVoucherHeader1.VoucherHeader.VoucherNumber, isValidated: false, session: session);
                    }

                    this.xctlAccountDetails1.saveVoucherDetail(this.xctlVoucherHeader1.VoucherHeader, this.xctlVoucherHeader1.JournalHeader, session: session);
                    if (xctlCVFooter1.BankId > 0)
                    {
                        //this.xctlCVFooter1.Check = new CheckRegister();
                        this.xctlCVFooter1.Check = CheckRegister.GetByVoucherId(this.xctlVoucherHeader1.VoucherHeader.VoucherId, session: session);
                        this.xctlCVFooter1.SaveCheckPayment(this.xctlVoucherHeader1.VoucherHeader, this.xctlCVFooter1.Check, session: session);
                        RaiseOnCheckSavedEvent();
                    }

                    // session.CommitChanges();

                    this.CloseWaitForm();
                    RaiseOnVoucherSavedEvent();
                    // return this.xctlVoucherHeader1.VoucherHeader.VoucherId;
                }
            }
            else
            {
                this.ShowWaitForm();
                this.SetWaitFormDescription("Saving " + this.xctlVoucherHeader1.DocCode + " ....");

                this.xctlVoucherHeader1.Tag = this.Tag;
                this.xctlAccountDetails1.Tag = this.Tag;
                this.xctlVoucherHeader1.GetActiveBranchCompanyAccountingSetup();
                // VoucherHeader voucherHeader = null;
                if (this.xctlVoucherHeader1.VoucherHeader == null)
                    this.xctlVoucherHeader1.VoucherHeader = this.xctlVoucherHeader1.Save(this.xctlVoucherHeader1.DocCode + " Entry", IsValidate,transactionId: this.xctlVoucherHeader1.TransactionId, ReferenceDoc1: this.xctlVoucherHeader1.DocReference);
                else
                {
                    // voucherHeader = this.xctlVoucherHeader1.VoucherHeader as VoucherHeader;
                    this.xctlVoucherHeader1.VoucherHeader = this.xctlVoucherHeader1.Save(this.xctlVoucherHeader1.VoucherHeader, "Edit " + xctlVoucherHeader1.VoucherHeader.VoucherNumber, false);
                }
                this.xctlAccountDetails1.saveVoucherDetail(this.xctlVoucherHeader1.VoucherHeader, this.xctlVoucherHeader1.JournalHeader);
                if (xctlCVFooter1.BankId > 0)
                {
                    this.xctlCVFooter1.Check = CheckRegister.GetByVoucherId(this.xctlVoucherHeader1.VoucherHeader.VoucherId);
                    this.xctlCVFooter1.SaveCheckPayment(this.xctlVoucherHeader1.VoucherHeader, this.xctlCVFooter1.Check);
                    RaiseOnCheckSavedEvent();
                }
                this.CloseWaitForm();
                RaiseOnVoucherSavedEvent();
                // return this.xctlVoucherHeader1.VoucherHeader.VoucherId;
            }

        }


        public void SaveBegBalance()
        {
            if (xctlVoucherHeader1.IsAccountInitialization)
            {
                BeginningBalance begBal = this.xctlVoucherHeader1.GetBeginningBalanceHeader("Initialize Account", "BB");
                this.xctlAccountDetails1.saveVoucherDetail(ref begBal);

            }

        }

        public void CloseCV()
        {
            // this.xctlVoucherHeader1.SaveLayout(this.Name.ToString());
            this.Dispose();

            this.Close();
        }

        private void xctlAccountDetails21_OnCheckIssuanceEnabledEvent(object sender, EventArgs e)
        {
            //this.layoutControlGroupCVFooter.Expanded = true;
            ShowCheckInfo();
        }

        public void ShowCheckInfo()
        {

            if (this.xctlAccountDetails1.bank != null)
                if (this.xctlAccountDetails1.bank.AccountType == "CHECKING" && (this.xctlVoucherHeader1.DocCode == Enterprise.Controls.DocumentTypeCodes.CheckVoucherDocumentCode || this.xctlVoucherHeader1.DocCode == "FT"))
                {
                    this.splitContainerControl2.PanelVisibility = DevExpress.XtraEditors.SplitPanelVisibility.Both;
                    if (this.xctlVoucherHeader1.VoucherHeader != null)
                    {
                        CheckRegister check = CheckRegister.GetByVoucherId(this.xctlVoucherHeader1.VoucherHeader.VoucherId);
                        if (check != null)
                        {
                            this.xctlCVFooter1.Bank = this.xctlAccountDetails1.bank;
                            this.xctlCVFooter1.CheckAmount = this.xctlAccountDetails1.CheckAmount;
                            this.xctlCVFooter1.Payee = this.xctlVoucherHeader1.VoucherHeaderName;
                            this.xctlCVFooter1.CheckNo = check.CheckNumber;// this.xctlCVFooter1.Bank.LastCheckNumber;
                            this.xctlCVFooter1.CheckDate = check.CheckDate;
                            this.xctlCVFooter1.BankId = this.xctlCVFooter1.Bank.BankId;
                        }
                        else
                        {
                            this.xctlCVFooter1.Bank = this.xctlAccountDetails1.bank;
                            this.xctlCVFooter1.CheckAmount = this.xctlAccountDetails1.CheckAmount;
                            this.xctlCVFooter1.Payee = this.xctlVoucherHeader1.VoucherHeaderName;
                            this.xctlCVFooter1.CheckNo = "";// this.xctlCVFooter1.Bank.LastCheckNumber;
                            this.xctlCVFooter1.CheckDate = this.xctlVoucherHeader1.TransactionDate;
                            this.xctlCVFooter1.BankId = this.xctlCVFooter1.Bank.BankId;
                        }

                    }
                    else
                    {
                        this.xctlCVFooter1.Bank = this.xctlAccountDetails1.bank;
                        this.xctlCVFooter1.CheckAmount = this.xctlAccountDetails1.CheckAmount;
                        this.xctlCVFooter1.Payee = this.xctlVoucherHeader1.VoucherHeaderName;
                        this.xctlCVFooter1.CheckNo = this.xctlCVFooter1.Bank.LastCheckNumber.GetStringPart() + (this.xctlCVFooter1.Bank.LastCheckNumber.GetNumberPart() + 1).ToString().PadLeft(this.xctlCVFooter1.Bank.NumberOfCheckDigits - this.xctlCVFooter1.Bank.LastCheckNumber.GetStringPart().Length, '0');
                        this.xctlCVFooter1.CheckDate = this.xctlVoucherHeader1.TransactionDate;
                        this.xctlCVFooter1.BankId = this.xctlCVFooter1.Bank.BankId;
                    }
                    this.xctlCVFooter1.Display();
                }

        }

        private void xctlAccountDetails21_OnCheckIssuanceDisabledEvent(object sender, EventArgs e)
        {
            // this.layoutControlGroupCVFooter.Expanded = false;
            this.splitContainerControl2.PanelVisibility = DevExpress.XtraEditors.SplitPanelVisibility.Panel1;
        }

        private void xctlAccountDetails21_OnVoucherDetailSavedEvent(object sender, EventArgs e)
        {
            VoucherDetailsSavedEventHandler(e);
        }

        private void xctlCVFooter1_OnCheckSavedEvent(object sender, EventArgs e)
        {

        }


        private void xfrmVoucher_Load(object sender, EventArgs e)
        {
            if (!Enterprise.Controls.Globals.IsInDesignMode())
            {
                this.ShowWaitForm();
                // TODO: This line of code loads data into the 'enterpriseDataset1.ManagersView' table. You can move, or remove it, as needed.
                this.managersViewTableAdapter.Fill(this.enterpriseDataset1.ManagersView);
                // TODO: This line of code loads data into the 'enterpriseDataset1.CashReceiptDetail' table. You can move, or remove it, as needed.
                // this.cashReceiptDetailTableAdapter.Fill(this.enterpriseDataset1.CashReceiptDetail);
                // TODO: This line of code loads data into the 'enterpriseDataset1.CashReceipt' table. You can move, or remove it, as needed.
                // this.cashReceiptTableAdapter.Fill(this.enterpriseDataset1.CashReceipt);
                // TODO: This line of code loads data into the 'enterpriseDataset1.CashReceiptView' table. You can move, or remove it, as needed.
                //  this.cashReceiptViewTableAdapter.Fill(this.enterpriseDataset1.CashReceiptView);
                this.splitContainerControl2.PanelVisibility = DevExpress.XtraEditors.SplitPanelVisibility.Panel1;
                this.xctlVoucherHeader1.Tag = this.Tag as Personnel;
                this.xctlAccountDetails1.Tag = this.Tag as Personnel;
                if (this.xctlAccountDetails1.DocCode == Enterprise.Controls.DocumentTypeCodes.FundTransferDocumentCode)
                    this.xctlAccountDetails1.IsFundTransfer = true;

                // this.xctlVoucherHeader1.RestoreLayout(this.Name.ToString());
                this.CloseWaitForm();
            }
        }
        
        /*
        public void PrintCashReceipt(int voucherId, bool IsSuppressedCheckInfo, bool IsPrint = false, string reportName = null, bool IsPrintSignature = false, bool IsPreviewPrint = false)
        {
            try
            {
                frmCrystalViewer crvPrint = new frmCrystalViewer();
                frmCrystalViewerViewOnly crvView = new frmCrystalViewerViewOnly();
                ReportDocument rpt = new ReportDocument();
                // string filepath = McREAD.Utilities.VBFunctions.OpenFile("Open Crystal Report", "RPT Files|*.rpt", "rpt").FileName;
                // rpt.Load(filepath);
                if (reportName != null)
                    rpt.Load(global::Enterprise.Controls.Properties.Settings.Default.ReportPath + reportName);
                //   rpt.Load(global::Enterprise.Controls.Properties.Settings.Default.ReportPath + "rptVoucher2.rpt");

                else
                    rpt.Load(global::Enterprise.Controls.Properties.Settings.Default.ReportPath + "rptVoucher2.rpt");

                rpt.PrintOptions.DissociatePageSizeAndPrinterPaperSize = false;
                CrystalDecisions.CrystalReports.Engine.Section Checksection = rpt.ReportDefinition.Sections["ReportFooterSectionCheck"];
                Checksection.SectionFormat.EnableSuppress = IsSuppressedCheckInfo;
                CrystalDecisions.CrystalReports.Engine.Section headersection = rpt.ReportDefinition.Sections["SectionHeader"];
                //  TextObject particulars = rpt.ReportDefinition.ReportObjects["TextParticulars"] as TextObject;
                if (IsPrintSignature)
                {
                    PictureObject signature = rpt.ReportDefinition.ReportObjects["PictureSignature"] as PictureObject;
                    // BlobFieldObject signature = rpt.ReportDefinition.ReportObjects["PictureSignature"] as BlobFieldObject;
                    signature.ObjectFormat.EnableSuppress = false;
                }
                this.voucherHeaderViewTableAdapter1.Connection = Enterprise.Controls.Globals.DefaultSqlConnection;
                this.managersViewTableAdapter.Connection = Enterprise.Controls.Globals.DefaultSqlConnection;
                this.cashReceiptViewTableAdapter.Connection = Enterprise.Controls.Globals.DefaultSqlConnection;
                this.cashReceiptTableAdapter.Connection = Enterprise.Controls.Globals.DefaultSqlConnection;

                // rpt.ReportFooterSectionCheck.SectionFormat.EnableSuppress = IsSuppressedCheckInfo;
                this.voucherHeaderViewTableAdapter1.FillByVoucherId(this.enterpriseDataset1.VoucherHeaderView, voucherId);
                // this.voucherDetailViewTableAdapter1.FillByVoucherId(this.enterpriseDataset1.VoucherDetailView, voucherId);
                this.managersViewTableAdapter.Fill(this.enterpriseDataset1.ManagersView);
                this.cashReceiptViewTableAdapter.FillByVoucherId(this.enterpriseDataset1.CashReceiptView, voucherId);
                this.cashReceiptTableAdapter.FillByVoucherId(this.enterpriseDataset1.CashReceipt, voucherId);
                if (this.enterpriseDataset1.CashReceipt.Rows.Count <= 2)
                {
                    int cashReceiptId = Convert.ToInt32(this.enterpriseDataset1.CashReceipt.Rows[0]["CashReceiptId"]);

                    this.cashReceiptDetailTableAdapter.FillByCashReceiptId(this.enterpriseDataset1.CashReceiptDetail, cashReceiptId);

                }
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
                                MessageBox.Show("Epson Printer Not Yet Ready or Not Set As Default Printer. Please Fix", "Printer Error");
                                printerSettings = null;

                            }

                        }
                }

                PageSettings pageSettings = new PageSettings();

                rpt.PrintOptions.PaperOrientation = CrystalDecisions.Shared.PaperOrientation.Portrait;
                rpt.PrintOptions.PaperSize = CrystalDecisions.Shared.PaperSize.PaperLetterSmall;
                pageSettings.Landscape = false;


                if (this.enterpriseDataset1.CashReceiptDetail.Rows.Count > 3)
                {

                    // rpt.PrintOptions.PaperSize = CrystalDecisions.Shared.PaperSize.PaperLetter;
                    pageSettings.PaperSize = new System.Drawing.Printing.PaperSize("ShortBondPaper", 850, Convert.ToInt32(global::Enterprise.Controls.Properties.Settings.Default.PageLengthAR) * 2);
                    CrystalDecisions.CrystalReports.Engine.Section Detailsection = rpt.ReportDefinition.Sections["DetailSection2"];
                    CrystalDecisions.CrystalReports.Engine.Section Detailsection1 = rpt.ReportDefinition.Sections["DetailSection1"];
                    Detailsection.SectionFormat.EnableSuppress = false;
                    Detailsection1.SectionFormat.EnableSuppress = false;
                }
                else
                    pageSettings.PaperSize = new System.Drawing.Printing.PaperSize("CustomPage", 850, Convert.ToInt32(global::Enterprise.Controls.Properties.Settings.Default.PageLengthAR));

                pageSettings.Margins.Bottom = 20;
                pageSettings.Margins.Top = 20;
                pageSettings.Margins.Left = 25;
                pageSettings.Margins.Right = 25;
                rpt.PrintOptions.CopyFrom(printerSettings, pageSettings);

                rpt.SetDataSource(this.enterpriseDataset1);
                if (this.enterpriseDataset1.CashReceiptDetail.Rows.Count <= 3 || this.enterpriseDataset1.CashReceiptDetail.Rows.Count > 8)
                {
                    CrystalDecisions.CrystalReports.Engine.Section Detailsection = rpt.ReportDefinition.Sections["DetailSection2"];
                    CrystalDecisions.CrystalReports.Engine.Section Detailsection1 = rpt.ReportDefinition.Sections["DetailSection1"];
                    Detailsection.SectionFormat.EnableSuppress = false;
                    Detailsection1.SectionFormat.EnableSuppress = false;
                }



                crvPrint.ReportSource = rpt;
                crvView.ReportSource = rpt;



                if (IsPrint)


                    rpt.PrintToPrinter(printerSettings, pageSettings, false);

                else
                    if (IsPreviewPrint)
                    crvPrint.ViewReport();
                else
                    crvView.ViewReport();

            }


            catch (Exception err)
            {

                MessageBox.Show(err.Message);
            }



        }
        */
        public static void PersonnelSelectedEventHandler(ref xctlVoucherHeader xctlVoucherHeader1, ref xctlAccountDetails xctlAccountDetails1, Session session = null)
        {
            if (session == null)
                session = new Session();

            AccountsReceivableNonTrade ARNonTrade = new AccountsReceivableNonTrade(session);
            XPCollection pendingARNTs = ARNonTrade.GetUnPaidReceivablesByPersonnelId(Convert.ToInt32(xctlVoucherHeader1.PersonnelId), session);
            if (pendingARNTs.Count > 0)
            {
                Personnel pers = new Personnel();
                pers = pers.Load(Convert.ToInt32(xctlVoucherHeader1.PersonnelId));
                // this.ClearPaymentItems();
                foreach (AccountsReceivableNonTrade art in pendingARNTs)
                {
                    AccountsReceivableNonTrade arNTHeader = new AccountsReceivableNonTrade(session);
                    arNTHeader = arNTHeader.Load(art.AccountsReceivableNonTradeId);
                    string refDoc = "";
                    if (arNTHeader.Reference != null)
                        refDoc = arNTHeader.Reference;
                    ChartOfAccount acc = ChartOfAccount.GetByAccountId(art.AccountId, session);
                    if (acc != null)
                    {
                        AccountsReceivableConfig arConfig = AccountsReceivableConfig.GetByCreditAccountId(art.AccountId, session);
                        if (arConfig == null)
                        {
                            if (MessageBox.Show("No A/R Config found for Account:" + acc.AccountName + ". Create A/R config?", "A/P Config Not Found", MessageBoxButtons.OKCancel) == DialogResult.OK)
                            {
                                arConfig = Enterprise.Controls.Utils.SetupARConfig(acc, false);
                            }

                        }
                        if (arConfig != null)
                            xctlAccountDetails1.AddCreditItem(arConfig.DebitAccountId, art.Balance, pers.PersonName + " - " + arNTHeader.TransactionDate.ToShortDateString() + " - " + refDoc, accountsReceivableNonTradeId: art.AccountsReceivableNonTradeId, personnelId: Convert.ToInt32(xctlVoucherHeader1.PersonnelId), accountsReceivableConfigId: arConfig.AccountsReceivableConfigId);

                    }
                    arNTHeader = null;
                }

            }
        }


        public static void PersonnelSelectedEventHandler(ref xctlVoucherHeader2 xctlVoucherHeader1, ref xctlAccountDetails xctlAccountDetails1, Session session = null)
        {
            if (session == null)
                session = new Session();

            AccountsReceivableNonTrade ARNonTrade = new AccountsReceivableNonTrade(session);
            XPCollection pendingARNTs = ARNonTrade.GetUnPaidReceivablesByPersonnelId(Convert.ToInt32(xctlVoucherHeader1.PersonnelId), session);
            if (pendingARNTs.Count > 0)
            {
                Personnel pers = new Personnel();
                pers = pers.Load(Convert.ToInt32(xctlVoucherHeader1.PersonnelId));
                // this.ClearPaymentItems();
                foreach (AccountsReceivableNonTrade art in pendingARNTs)
                {
                    AccountsReceivableNonTrade arNTHeader = new AccountsReceivableNonTrade(session);
                    arNTHeader = arNTHeader.Load(art.AccountsReceivableNonTradeId);
                    string refDoc = "";
                    if (arNTHeader.Reference != null)
                        refDoc = arNTHeader.Reference;
                    ChartOfAccount acc = ChartOfAccount.GetByAccountId(art.AccountId, session);

                    if (acc != null)
                    {
                        AccountsReceivableConfig arConfig = AccountsReceivableConfig.GetByCreditAccountId(art.AccountId, session);
                        if (arConfig == null)
                        {
                            if (MessageBox.Show("No A/R Config found for Account:" + acc.AccountName + ". Create A/R config?", "A/P Config Not Found", MessageBoxButtons.OKCancel) == DialogResult.OK)
                            {
                                arConfig = Enterprise.Controls.Utils.SetupARConfig(acc, false);
                            }
                        }

                        if (arConfig != null)
                            xctlAccountDetails1.AddCreditItem(arConfig.DebitAccountId, art.Balance, pers.PersonName + " - " + arNTHeader.TransactionDate.ToShortDateString() + " - " + refDoc, accountsReceivableNonTradeId: art.AccountsReceivableNonTradeId, personnelId: Convert.ToInt32(xctlVoucherHeader1.PersonnelId), accountsReceivableConfigId: arConfig.AccountsReceivableConfigId);
                    }
                    arNTHeader = null;
                }

            }
        }

        public static void ContactSelectedEventHandler(ref xctlVoucherHeader xctlVoucherHeader1, ref xctlAccountDetails xctlAccountDetails1, Session session = null)
        {
            if (session == null)
                session = new Session();

            AccountsPayableNonTrade ARNonTrade = new AccountsPayableNonTrade(session);
            XPCollection pendingARNTs = ARNonTrade.GetUnPaidPayablesByContactId(Convert.ToInt32(xctlVoucherHeader1.ContactId), session);
            if (pendingARNTs.Count > 0)
            {
                Contact contact = new Contact();
                contact = contact.Load(Convert.ToInt32(xctlVoucherHeader1.ContactId));
                xctlAccountDetails1.ClearItems();  // this.ClearPaymentItems();
                foreach (AccountsPayableNonTrade art in pendingARNTs)
                {
                    AccountsPayableNonTrade arNTHeader = new AccountsPayableNonTrade(session);
                    arNTHeader = arNTHeader.Load(art.AccountsPayableNonTradeId);
                    string refDoc = "";
                    if (arNTHeader.Reference != null)
                        refDoc = arNTHeader.Reference;
                    AccountsPayableConfig apConfig = AccountsPayableConfig.GetByDebitAccountId(art.AccountId, session);
                    xctlAccountDetails1.AddDebitItem(apConfig.CreditAccountId, art.Balance, contact.ContactName.Trim() + " - " + arNTHeader.TransactionDate.ToShortDateString() + " - " + refDoc, accountsPayableNonTradeId: art.AccountsPayableNonTradeId, contactId: Convert.ToInt32(xctlVoucherHeader1.ContactId), accountsPayableConfigId: art.AccountsPayableConfigId);
                    arNTHeader = null;
                }

            }
        }


        public static void ContactSelectedEventHandler(ref xctlVoucherHeader2 xctlVoucherHeader1, ref xctlAccountDetails xctlAccountDetails1, Session session = null)
        {
            if (session == null)
                session = new Session();


            AccountsPayableNonTrade ARNonTrade = new AccountsPayableNonTrade(session);
            XPCollection pendingARNTs = ARNonTrade.GetUnPaidPayablesByContactId(Convert.ToInt32(xctlVoucherHeader1.ContactId), session);
            if (pendingARNTs.Count > 0)
            {
                Contact contact = new Contact();
                contact = contact.Load(Convert.ToInt32(xctlVoucherHeader1.ContactId));
                xctlAccountDetails1.ClearItems(); // this.ClearPaymentItems();
                foreach (AccountsPayableNonTrade art in pendingARNTs)
                {
                    AccountsPayableNonTrade arNTHeader = new AccountsPayableNonTrade(session);
                    arNTHeader = arNTHeader.Load(art.AccountsPayableNonTradeId);
                    string refDoc = "";
                    if (arNTHeader.Reference != null)
                        refDoc = arNTHeader.Reference;
                    AccountsPayableConfig apConfig = AccountsPayableConfig.GetByDebitAccountId(art.AccountId, session);
                    xctlAccountDetails1.AddDebitItem(apConfig.CreditAccountId, art.Balance, contact.ContactName.Trim() + " - " + arNTHeader.TransactionDate.ToShortDateString() + " - " + refDoc, accountsPayableNonTradeId: art.AccountsPayableNonTradeId, contactId: Convert.ToInt32(xctlVoucherHeader1.ContactId), accountsPayableConfigId: art.AccountsPayableConfigId);
                    arNTHeader = null;
                }

            }
        }

        /*
        public void PrintVoucher2(int voucherId, bool IsSuppressedCheckInfo, bool IsPrint = false, string reportName = null, bool IsPrintSignature = false, bool IsPreviewPrint = false)
        {
            try
            {
                VoucherHeader voucherHeader = new VoucherHeader();
                voucherHeader = voucherHeader.Load(voucherId);
                frmCrystalViewer crvPrint = new frmCrystalViewer();
                frmCrystalViewerViewOnly crvView = new frmCrystalViewerViewOnly();
                ReportDocument rpt = new ReportDocument();
                // string filepath = McREAD.Utilities.VBFunctions.OpenFile("Open Crystal Report", "RPT Files|*.rpt", "rpt").FileName;
                // rpt.Load(filepath);
                if (reportName != null)
                    rpt.Load(global::Enterprise.Controls.Properties.Settings.Default.ReportPath + reportName);
                //   rpt.Load(global::Enterprise.Controls.Properties.Settings.Default.ReportPath + "rptVoucher2.rpt");

                else
                    rpt.Load(global::Enterprise.Controls.Properties.Settings.Default.ReportPath + "rptVoucher2.rpt");

                rpt.PrintOptions.DissociatePageSizeAndPrinterPaperSize = false;
                CrystalDecisions.CrystalReports.Engine.Section Checksection = rpt.ReportDefinition.Sections["ReportFooterSectionCheck"];
                Checksection.SectionFormat.EnableSuppress = IsSuppressedCheckInfo;
                //CrystalDecisions.CrystalReports.Engine.Section headersection = rpt.ReportDefinition.Sections["SectionHeader"];
                TextObject particulars = rpt.ReportDefinition.ReportObjects["TextParticulars"] as TextObject;
                if (IsPrintSignature || voucherHeader.IsApproved)
                {
                    PictureObject signature = rpt.ReportDefinition.ReportObjects["PictureSignature"] as PictureObject;
                    // BlobFieldObject signature = rpt.ReportDefinition.ReportObjects["PictureSignature"] as BlobFieldObject;
                    signature.ObjectFormat.EnableSuppress = Enterprise.Controls.Globals.IsSuppressShowingOfVoucherSignature;
                }
                // rpt.ReportFooterSectionCheck.SectionFormat.EnableSuppress = IsSuppressedCheckInfo;
                this.voucherHeaderViewTableAdapter1.FillByVoucherId(this.enterpriseDataset1.VoucherHeaderView, voucherId);
                this.voucherDetailViewTableAdapter1.FillByVoucherId(this.enterpriseDataset1.VoucherDetailView, voucherId);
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

                rpt.PrintOptions.PaperOrientation = CrystalDecisions.Shared.PaperOrientation.Portrait;
                rpt.PrintOptions.PaperSize = CrystalDecisions.Shared.PaperSize.PaperLetterSmall;
                pageSettings.Landscape = true;


                if (this.enterpriseDataset1.VoucherDetailView.Rows.Count > 7)
                {

                    // rpt.PrintOptions.PaperSize = CrystalDecisions.Shared.PaperSize.PaperLetter;
                    pageSettings.PaperSize = new System.Drawing.Printing.PaperSize("ShorthBondPaper", 850, 1100);

                }
                else
                    pageSettings.PaperSize = new System.Drawing.Printing.PaperSize("1/2 BondPaper", 850, 550);

                pageSettings.Margins.Bottom = 20;
                pageSettings.Margins.Top = 20;
                pageSettings.Margins.Left = 25;
                pageSettings.Margins.Right = 25;
                rpt.PrintOptions.CopyFrom(printerSettings, pageSettings);

                rpt.SetDataSource(this.enterpriseDataset1);
                if (this.enterpriseDataset1.VoucherDetailView.Rows.Count <= 3 || this.enterpriseDataset1.VoucherDetailView.Rows.Count > 8)
                {
                    CrystalDecisions.CrystalReports.Engine.Section Detailsection = rpt.ReportDefinition.Sections["DetailSection1"];
                    Detailsection.SectionFormat.EnableSuppress = false;
                }



                crvPrint.ReportSource = rpt;
                crvView.ReportSource = rpt;



                if (IsPrint)


                    rpt.PrintToPrinter(printerSettings, pageSettings, false);

                else
                    if (IsPreviewPrint)
                    crvPrint.ViewReport();
                else
                    crvView.ViewReport();

            }


            catch (Exception err)
            {

                MessageBox.Show(err.Message);
            }
        }
        */

        /*
        public void PrintVoucher(int voucherId, bool IsSuppressedCheckInfo, bool IsPrint = false, string reportName = null, bool IsPrintSignature = false, bool IsPreviewPrint = false)
        {
            try
            {
                int actionTakenId = (int)Enterprise.Types.Enum.DocumentStatusActionTaken.Approved;

                this.ShowWaitForm();
                this.SetWaitFormDescription("Generating Print Document...");
                VoucherHeader voucherHeader = new VoucherHeader();
                voucherHeader = voucherHeader.Load(voucherId);
                XPCollection listOfPersonnelApproved = null;

                frmCrystalViewer crvPrint = new frmCrystalViewer();
                frmCrystalViewerViewOnly crvView = new frmCrystalViewerViewOnly();
                ReportDocument rpt = new ReportDocument();
                // string filepath = McREAD.Utilities.VBFunctions.OpenFile("Open Crystal Report", "RPT Files|*.rpt", "rpt").FileName;
                // rpt.Load(filepath);
                if (reportName != null)
                    rpt.Load(global::Enterprise.Controls.Properties.Settings.Default.ReportPath + reportName);
                //   rpt.Load(global::Enterprise.Controls.Properties.Settings.Default.ReportPath + "rptVoucher2.rpt");
                else
                    rpt.Load(global::Enterprise.Controls.Properties.Settings.Default.ReportPath + "rptVoucher2.rpt");

                var rptClientDoc = rpt.ReportClientDocument;

                rpt.PrintOptions.DissociatePageSizeAndPrinterPaperSize = false;
                CrystalDecisions.CrystalReports.Engine.Section Checksection = rpt.ReportDefinition.Sections["ReportFooterSectionCheck"];
                Checksection.SectionFormat.EnableSuppress = IsSuppressedCheckInfo;
                //CrystalDecisions.CrystalReports.Engine.Section headersection = rpt.ReportDefinition.Sections["SectionHeader"];
                TextObject particulars = rpt.ReportDefinition.ReportObjects["TextParticulars"] as TextObject;

                TextObject txtChkBy = rpt.ReportDefinition.ReportObjects["TextCheckBy"] as TextObject;
                TextObject txtChkByName = rpt.ReportDefinition.ReportObjects["TextCheckedByName"] as TextObject;
                if (!voucherHeader.IsChecked)
                {
                    txtChkBy.ObjectFormat.EnableSuppress = true;
                    txtChkByName.ObjectFormat.EnableSuppress = true;
                }
                else
                {
                    txtChkBy.ObjectFormat.EnableSuppress = false;
                    txtChkByName.ObjectFormat.EnableSuppress = false;
                }

                TextObject txtRcvdBy = rpt.ReportDefinition.ReportObjects["TextReceiveBy"] as TextObject;
                TextObject txtRcvdByName = rpt.ReportDefinition.ReportObjects["TextReceivedByName"] as TextObject;

                TextObject txtApproveBy = rpt.ReportDefinition.ReportObjects["TextApprovedBy"] as TextObject;



                if (IsPrintSignature || voucherHeader.IsApproved)
                {
                    listOfPersonnelApproved = Enterprise.Types.GeneratedTypes.XPO.DocumentActionLog.GetPersonnelByActionTakenId(voucherHeader.DocumentId, actionTakenId);
                    if (listOfPersonnelApproved != null)
                    {

                        TextObject txtApprovedBy1 = rpt.ReportDefinition.ReportObjects["txtApprovedBy1"] as TextObject;
                        TextObject txtApprovedBy2 = rpt.ReportDefinition.ReportObjects["txtApprovedBy2"] as TextObject;

                        //CrystalDecisions.ReportAppServer.ReportDefModel.PictureObject signature1 =   rpt.ReportDefinition.ReportObjects["PictureSignature1"] as PictureObject;
                        //CrystalDecisions.ReportAppServer.ReportDefModel.PictureObject signature2 = rpt.ReportDefinition.ReportObjects["PictureSignature2"] as PictureObject;
                        int i = 0;
                        foreach (Enterprise.Types.GeneratedTypes.XPO.DocumentActionLog docActionLog in listOfPersonnelApproved)
                        {
                            //String MyfilePath = @"D:\McREAD\Customers\Microtrade\JoelCabreraSignature.png";
                            PictureObject signature = null;
                            Personnel approvedByPersonnel = Personnel.GetByPersonnelId(docActionLog.PersonnelId);
                            string pictureName = "Picture" + approvedByPersonnel.PersonnelId.ToString();
                            foreach (ReportObject reportObject in rpt.ReportDefinition.ReportObjects)
                            {
                                if (reportObject is PictureObject)
                                {
                                    var nm = reportObject.Name.ToString();
                                    if (nm == pictureName)
                                    {
                                        signature = reportObject as PictureObject;
                                        signature.ObjectFormat.EnableSuppress = false;
                                    }
                                }
                            }
                            if (i == 0)
                            {
                                txtApprovedBy1.Text = approvedByPersonnel.PersonName;
                                if (signature != null)
                                {
                                    signature.Top = 0;
                                    signature.Left = txtApprovedBy1.Left;
                                }
                            }
                            if (i == 1)
                            {
                                txtApprovedBy2.Text = approvedByPersonnel.PersonName;
                                if (signature != null)
                                {
                                    signature.Top = 0;
                                    signature.Left = txtApprovedBy2.Left;
                                }
                            }
                            i++;
                        }

                        // BlobFieldObject signature = rpt.ReportDefinition.ReportObjects["PictureSignature"] as BlobFieldObject;
                        //signature.ObjectFormat.
                        //   signature.ObjectFormat.EnableSuppress = signature.ObjectFormat.EnableSuppress = Enterprise.Controls.Globals.IsSuppressShowingOfVoucherSignature;
                    }

                }
                // rpt.ReportFooterSectionCheck.SectionFormat.EnableSuppress = IsSuppressedCheckInfo;
                this.voucherHeaderViewTableAdapter1.FillByVoucherId(this.enterpriseDataset1.VoucherHeaderView, voucherId);
                DataRow voucherHeaderView = this.enterpriseDataset1.VoucherHeaderView.Rows[0] as DataRow;
                this.voucherDetailViewTableAdapter1.FillByVoucherId(this.enterpriseDataset1.VoucherDetailView, voucherId);
                foreach (DataRow row in this.enterpriseDataset1.VoucherDetailView)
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

                rpt.PrintOptions.PaperOrientation = CrystalDecisions.Shared.PaperOrientation.Portrait;
                rpt.PrintOptions.PaperSize = CrystalDecisions.Shared.PaperSize.PaperLetterSmall;
                pageSettings.Landscape = true;


                if (this.enterpriseDataset1.VoucherDetailView.Rows.Count > 7)
                {
                    // rpt.PrintOptions.PaperSize = CrystalDecisions.Shared.PaperSize.PaperLetter;
                    pageSettings.PaperSize = new System.Drawing.Printing.PaperSize("ShorthBondPaper", 850, 1100);
                }
                else
                    pageSettings.PaperSize = new System.Drawing.Printing.PaperSize("1/2 BondPaper", 850, 550);

                pageSettings.Margins.Bottom = 20;
                pageSettings.Margins.Top = 20;
                pageSettings.Margins.Left = 25;
                pageSettings.Margins.Right = 25;
                rpt.PrintOptions.CopyFrom(printerSettings, pageSettings);

                rpt.SetDataSource(this.enterpriseDataset1);
                if (this.enterpriseDataset1.VoucherDetailView.Rows.Count <= 3 || this.enterpriseDataset1.VoucherDetailView.Rows.Count > 8)
                {
                    CrystalDecisions.CrystalReports.Engine.Section Detailsection = rpt.ReportDefinition.Sections["DetailSection1"];
                    Detailsection.SectionFormat.EnableSuppress = false;
                }



                crvPrint.ReportSource = rpt;
                crvView.ReportSource = rpt;



                if (IsPrint)


                    rpt.PrintToPrinter(printerSettings, pageSettings, false);

                else
                    if (IsPreviewPrint)
                    crvPrint.ViewReport();
                else
                    crvView.ViewReport();
                this.CloseWaitForm();

            }
            catch (Exception err)
            {

                this.CloseWaitForm();
                MessageBox.Show(err.Message);
            }


        }
        */


        public void PrintVoucher(int voucherId, bool IsSuppressedCheckInfo, bool IsPrint = false, string reportName = null, bool IsPrintSignature = false, bool IsPreviewPrint = false)
        {
            reportTool.PrintVoucher(voucherId, IsSuppressedCheckInfo, IsPrint: IsPrint, reportName: reportName, IsPrintSignature: IsPrintSignature, IsPreviewPrint: IsPreviewPrint);
        }
            private void layoutControlGroup4_Hiding(object sender, EventArgs e)
        {
            this.xctlCVFooter1.BankId = 0;
        }

        private void layoutControlGroupCheckDetails_Showing(object sender, EventArgs e)
        {
            this.xctlCVFooter1.Bank = this.xctlAccountDetails1.bank;
            this.xctlCVFooter1.CheckAmount = this.xctlAccountDetails1.CheckAmount;
            this.xctlCVFooter1.Payee = this.xctlVoucherHeader1.VoucherHeaderName;
            this.xctlCVFooter1.CheckNo = this.xctlCVFooter1.Bank.LastCheckNumber;
            this.xctlCVFooter1.CheckDate = this.xctlVoucherHeader1.TransactionDate;
            this.xctlCVFooter1.BankId = this.xctlCVFooter1.Bank.BankId;
            this.xctlCVFooter1.Display();
        }

        private void xctlAccountDetails21_OnVoucherDetailSavedEvent(object sender, SaveVoucherDetailsEventArgs e)
        {
            VoucherDetailsSavedEventHandler(e as EventArgs);
        }



        public static bool CancelVoucher(int? documentId = null, int? voucherId = null, decimal testAmount = 0, bool IsTransactionOpen=false)
        {
            Session session = new Session();
            bool retval = false;
            VoucherHeader voucherHeader = null;
            // if documentId
            if (documentId != null)
                voucherHeader = VoucherHeader.GetByDocumentId(Convert.ToInt32(documentId), session: session);
            //if voucvherId
            if (voucherId != null)
                voucherHeader = VoucherHeader.GetByVoucherId(Convert.ToInt32(voucherId), session: session);


            if (voucherHeader != null)
            {
                //check first if no previous transactions
                //VoucherHeader voucherHeader = VoucherHeader.GetByDocumentId(Convert.ToInt32(documentId));
                var xpVdtl = VoucherDetail.GetByVoucherId(voucherHeader.VoucherId, session: session);
                bool IsPaymentsMade = false;
                decimal paymentAmount = 0;
                decimal voucherAmount = 0;
                bool isSalesTrade = false;
                bool isPurhasesTrade = false;
                foreach (VoucherDetail vdtl in xpVdtl)
                {
                    if ((isSalesTrade && vdtl.AccountsReceivableId == null) || (isPurhasesTrade && vdtl.AccountsPayableConfigId == null))
                    {
                        voucherAmount = vdtl.Debit + vdtl.Credit;
                    }

                    if (vdtl.AccountsReceivableId != null)
                    {
                        isSalesTrade = true;
                        var ar = AccountsReceivableTrade.GetByAccountsReceivableTradeId((int)vdtl.AccountsReceivableId);
                        if (ar.AmountPaid > 0)
                        {
                            IsPaymentsMade = true;
                            paymentAmount = ar.AmountPaid;
                        }
                    }

                    if (vdtl.AccountsReceivableNonTradeId != null)
                    {
                        var arnt = AccountsReceivableNonTrade.GetByAccountsReceivableNonTradeId((int)vdtl.AccountsReceivableNonTradeId, session: session);
                        if (arnt.AmountPaid > 0)
                        {
                            IsPaymentsMade = true;
                            paymentAmount = arnt.AmountPaid;
                        }
                    }
                    if (vdtl.AccountsPayableId != null)
                    {
                        isPurhasesTrade = true;
                        var ap = AccountsPayableTrade.GetByAccountsPayableTradeId((int)vdtl.AccountsPayableId, session: session);
                        if (ap != null)
                            if (ap.AmountPaid > 0)
                            {
                                IsPaymentsMade = true;
                                paymentAmount = ap.AmountPaid;
                            }
                    }
                    if (vdtl.AccountsPayableNonTradeId != null)
                    {
                        var apnt = AccountsPayableNonTrade.GetByAccountsPayableNonTradeId((int)vdtl.AccountsPayableNonTradeId, session: session);
                        if (apnt != null)
                            if (apnt.AmountPaid > 0)
                            {
                                IsPaymentsMade = true;
                                paymentAmount = apnt.AmountPaid;
                            }
                    }
                }

                xpVdtl.Dispose();
                xpVdtl = null;

                if (paymentAmount == voucherAmount)
                    IsPaymentsMade = false;

                if (IsPaymentsMade)
                {
                    MessageBox.Show(voucherHeader.VoucherNumber + " has payment transaction/s already. Requested Cancel Operation cannot continue.", "Cancel Dialog", MessageBoxButtons.OK);
                    retval = false;
                }
                else
                    retval = true;
                if (testAmount > 0)
                {
                    if (VoucherDetail.IsCancellable(voucherHeader.VoucherId, testAmount: testAmount, session))
                    {
                        retval = true;
                    }
                    else
                    {
                        MessageBox.Show(voucherHeader.VoucherNumber + " is not cancellable. Requested Cancel Operation cannot continue.", "Cancel Dialog", MessageBoxButtons.OK);
                        retval = false;
                    }
                }

                if (retval)
                {
                    // var docLog = DocumentLog.GetByDocumentId(voucherHeader.DocumentId);
                    var docLog = DocumentInfoView.GetByDocumentId(voucherHeader.DocumentId);


                    if (MessageBox.Show("About to CANCEL " + docLog.DocNo, "CANCEL " + Convert.ToString(docLog.DocNo), MessageBoxButtons.OKCancel) == System.Windows.Forms.DialogResult.OK)
                    {
                        string strReason = "";

                        var result = FormHelper.InputBox("Reason for cancellation", "Cancel " + docLog.DocNo, ref strReason);

                        if (result == DialogResult.OK)
                        {
                            if (strReason != string.Empty)
                                retval = true;
                            else
                                retval = false;
                        }
                        else
                        {
                            retval = false;
                        }
                        if (retval)
                        {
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
                                voucherHeader.Particulars = "*** CANCELLED: Reason:" + strReason + "..." + voucherHeader.Particulars;
                                
                                voucherHeader.CancelEntry(Enterprise.Controls.Globals.LoggedPersonnel);
                                
                                CheckRegister check = CheckRegister.GetByVoucherId(voucherHeader.VoucherId);
                              
                                if (check!=null)
                                {
                                    check.UpdateCheckVoucherIds(voucherHeader.VoucherId, isRemove: true);
                                }
                              
                                Globals.UpdateSubsidiaryLedgers(voucherHeader.VoucherId, Enterprise.Controls.Globals.LoggedPersonnel, IsForced: true);
                                
                               Globals.CancelSpecialSubsidiary(voucherHeader);



                                //voucherHeader.Save();
                                TransactionLog transLog = new TransactionLog();

                                transLog.GetTransactionLogId(Convert.ToInt32(Enterprise.Controls.Globals.LoggedPersonnel.PersonnelId), DateTime.Now, Convert.ToString(Convert.ToString(voucherHeader.VoucherNumber)) + "  " + Convert.ToString(voucherHeader.Name), "Cancelled " + voucherDocInfo.DocNo, hostBranch: Enterprise.Controls.Globals.DefaultBranch, MACAddress: Enterprise.Controls.Globals.System_MAC_Address, documentId:voucherHeader.DocumentId);

                                //check if voucher cancelled is prepayment
                                var po = PurchaseOrder.  GetByPrepaymentCheckVoucherDocumentId(voucherHeader.DocumentId, session);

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

                                retval = true;

                                if (!IsTransactionOpen)
                                {
                                    Enterprise.Controls.Globals.DefaultDatabaseConnectionProvider.ExplicitCommitTransaction();
                                    Enterprise.Controls.Globals.ExplicitTransactionIsInProgress = false;
                                }

                                xxfrm.CloseWaitForm();
                                MessageBox.Show("Cancel Operation Completed Succesfully.");
                                xxfrm.Dispose();
                                xxfrm = null;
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
                      
                        
                        }
                        else
                        {
                            MessageBox.Show("No reason for cancellation specified. " + docLog.DocNo + " is not cancelled.");
                        }
                    }
                }
            }
            return retval;
        }


        public static bool CancelPayment(int? documentId = null, int? voucherId = null, decimal testAmount = 0)
        {
            Session session = new Session();
            bool retval = false;
            VoucherHeader voucherHeader = null;
            // if documentId
            if (documentId != null)
                voucherHeader = VoucherHeader.GetByDocumentId(Convert.ToInt32(documentId), session: session);
            //if voucvherId
            if (voucherId != null)
                voucherHeader = VoucherHeader.GetByVoucherId(Convert.ToInt32(voucherId), session: session);


            if (voucherHeader != null)
            {
                //check first if no previous transactions
                //VoucherHeader voucherHeader = VoucherHeader.GetByDocumentId(Convert.ToInt32(documentId));
                var xpVdtl = VoucherDetail.GetByVoucherId(voucherHeader.VoucherId, session: session);
                bool IsPaymentsMade = false;
                decimal paymentAmount = 0;
                decimal voucherAmount = 0;
                bool isSalesTrade = false;
                bool isPurhasesTrade = false;
                
                //foreach (VoucherDetail vdtl in xpVdtl)
                //{
                //    if ((isSalesTrade && vdtl.AccountsReceivableId == null) || (isPurhasesTrade && vdtl.AccountsPayableConfigId == null))
                //    {
                //        voucherAmount = vdtl.Debit + vdtl.Credit;
                //    }
                //    if (vdtl.AccountsReceivableId != null)
                //    {
                //        isSalesTrade = true;
                //        var ar = AccountsReceivableTrade.GetByAccountsReceivableTradeId((int)vdtl.AccountsReceivableId);
                //        if (ar.AmountPaid > 0)
                //        {
                //            IsPaymentsMade = true;
                //            paymentAmount = ar.AmountPaid;
                //        }
                //    }

                //    if (vdtl.AccountsReceivableNonTradeId != null)
                //    {
                //        var arnt = AccountsReceivableNonTrade.GetByAccountsReceivableNonTradeId((int)vdtl.AccountsReceivableNonTradeId, session: session);
                //        if (arnt.AmountPaid > 0)
                //        {
                //            IsPaymentsMade = true;
                //            paymentAmount = arnt.AmountPaid;
                //        }
                //    }
                //    if (vdtl.AccountsPayableId != null)
                //    {
                //        isPurhasesTrade = true;
                //        var ap = AccountsPayableTrade.GetByAccountsPayableTradeId((int)vdtl.AccountsPayableId, session: session);
                //        if (ap != null)
                //            if (ap.AmountPaid > 0)
                //            {
                //                IsPaymentsMade = true;
                //                paymentAmount = ap.AmountPaid;
                //            }
                //    }
                //    if (vdtl.AccountsPayableNonTradeId != null)
                //    {
                //        var apnt = AccountsPayableNonTrade.GetByAccountsPayableNonTradeId((int)vdtl.AccountsPayableNonTradeId, session: session);
                //        if (apnt != null)
                //            if (apnt.AmountPaid > 0)
                //            {
                //                IsPaymentsMade = true;
                //                paymentAmount = apnt.AmountPaid;
                //            }
                //    }
                //}

                xpVdtl.Dispose();
                xpVdtl = null;

                if (paymentAmount == voucherAmount)
                    IsPaymentsMade = false;

                if (IsPaymentsMade)
                {
                    MessageBox.Show(voucherHeader.VoucherNumber + " has payment transaction/s already. Requested Cancel Operation cannot continue.", "Cancel Dialog", MessageBoxButtons.OK);
                    retval = false;
                }
                else
                    retval = true;
                if (testAmount > 0)
                {
                    if (VoucherDetail.IsCancellable(voucherHeader.VoucherId, testAmount: testAmount, session))
                    {
                        retval = true;
                    }
                    else
                    {
                        MessageBox.Show(voucherHeader.VoucherNumber + " is not cancellable. Requested Cancel Operation cannot continue.", "Cancel Dialog", MessageBoxButtons.OK);
                        retval = false;
                    }
                }

                if (retval)
                {
                    // var docLog = DocumentLog.GetByDocumentId(voucherHeader.DocumentId);
                    var docLog = DocumentInfoView.GetByDocumentId(voucherHeader.DocumentId);


                    if (MessageBox.Show("About to CANCEL " + docLog.DocNo, "CANCEL " + Convert.ToString(docLog.DocNo), MessageBoxButtons.OKCancel) == System.Windows.Forms.DialogResult.OK)
                    {
                        string strReason = "";

                        var result = FormHelper.InputBox("Reason for cancellation", "Cancel " + docLog.DocNo, ref strReason);

                        if (result == DialogResult.OK)
                        {
                            if (strReason != string.Empty)
                                retval = true;
                            else
                                retval = false;
                        }
                        else
                        {
                            retval = false;
                        }
                        if (retval)
                        {
                            Enterprise.Controls.Globals.DefaultDatabaseConnectionProvider.ExplicitBeginTransaction();
                            Enterprise.Controls.Globals.ExplicitTransactionIsInProgress = true;
                            var xxfrm = new McREAD.Utilities.xtraForm();

                            try
                            {
                                xxfrm.ShowWaitForm();
                                xxfrm.SetWaitFormCaption("Cancelling " + voucherHeader.VoucherNumber + "...");
                                xxfrm.SetWaitFormDescription("Cancelling " + Convert.ToString(voucherHeader.VoucherNumber) + " entry...");

                                //VoucherHead.DisApprove(this.Tag as Personnel);
                                voucherHeader.Particulars = "*** CANCELLED: Reason:" + strReason + "..." + voucherHeader.Particulars;
                                voucherHeader.CancelEntry(Enterprise.Controls.Globals.LoggedPersonnel);

                                Globals.UpdateSubsidiaryLedgers(voucherHeader.VoucherId, Enterprise.Controls.Globals.LoggedPersonnel);
                                Globals.CancelSpecialSubsidiary(voucherHeader);
                                //voucherHeader.Save();
                                TransactionLog transLog = new TransactionLog();
                                transLog.GetTransactionLogId(Convert.ToInt32(Enterprise.Controls.Globals.LoggedPersonnel.PersonnelId), DateTime.Now, Convert.ToString(Convert.ToString(voucherHeader.VoucherNumber)) + "  " + Convert.ToString(voucherHeader.Name), "Cancelled " + voucherHeader.VoucherNumber, hostBranch: Enterprise.Controls.Globals.DefaultBranch, MACAddress: Enterprise.Controls.Globals.System_MAC_Address, documentId:voucherHeader.DocumentId);
                                retval = true;
                                Enterprise.Controls.Globals.DefaultDatabaseConnectionProvider.ExplicitCommitTransaction();
                                Enterprise.Controls.Globals.ExplicitTransactionIsInProgress = false;

                                xxfrm.CloseWaitForm();
                                MessageBox.Show("Cancel Operation Completed Succesfully.");
                                xxfrm.Dispose();
                                xxfrm = null;
                            }
                            catch (Exception err)
                            {
                                Enterprise.Controls.Globals.DefaultDatabaseConnectionProvider.ExplicitRollbackTransaction();
                                Enterprise.Controls.Globals.ExplicitTransactionIsInProgress = false;
                                Enterprise.Controls.Globals.LogError(err);

                                MessageBox.Show("TRANSACTION ABORTED:" + err.Message);
                            }
                            finally
                            {
                                // xxfrm.CloseWaitForm();

                            }
                            // this.enterpriseReportsDataset.VoucherHeaderView.AcceptChanges();
                        }
                        else
                        {
                            MessageBox.Show("No reason for cancellation specified. " + docLog.DocNo + " is not cancelled.");
                        }
                    }
                }
            }
            return retval;
        }


        public static bool CancelVoucher(VoucherHeader voucherHeader, string strReason, decimal testAmount = 0)
        {
            Session session = voucherHeader.Session;
            bool retval = false;

            //VoucherHeader voucherHeader = null;
            // if documentId
            //if (documentId != null)
            //    voucherHeader = VoucherHeader.GetByDocumentId(Convert.ToInt32(documentId), session: session);
            //if voucvherId
            //if (voucherId != null)
            //    voucherHeader = VoucherHeader.GetByVoucherId(Convert.ToInt32(voucherId), session: session);

            if (voucherHeader != null)
            {
                //check first if no previous transactions
                //VoucherHeader voucherHeader = VoucherHeader.GetByDocumentId(Convert.ToInt32(documentId));
                var xpVdtl = VoucherDetail.GetByVoucherId(voucherHeader.VoucherId, session: session);
                bool IsPaymentsMade = false;
                decimal paymentAmount = 0;
                decimal voucherAmount = 0;
                bool isSalesTrade = false;
                bool isPurhasesTrade = false;
                foreach (VoucherDetail vdtl in xpVdtl)
                {
                    if ((isSalesTrade && vdtl.AccountsReceivableId == null) || (isPurhasesTrade && vdtl.AccountsPayableConfigId == null))
                    {
                        voucherAmount = vdtl.Debit + vdtl.Credit;
                    }
                    if (vdtl.AccountsReceivableId != null)
                    {
                        isSalesTrade = true;
                        var ar = AccountsReceivableTrade.GetByAccountsReceivableTradeId((int)vdtl.AccountsReceivableId);
                        if (ar.AmountPaid > 0)
                        {
                            IsPaymentsMade = true;
                            paymentAmount = ar.AmountPaid;
                        }
                    }

                    if (vdtl.AccountsReceivableNonTradeId != null)
                    {
                        var arnt = AccountsReceivableNonTrade.GetByAccountsReceivableNonTradeId((int)vdtl.AccountsReceivableNonTradeId, session: session);
                        if (arnt.AmountPaid > 0)
                        {
                            IsPaymentsMade = true;
                            paymentAmount = arnt.AmountPaid;
                        }
                    }
                    if (vdtl.AccountsPayableId != null)
                    {
                        isPurhasesTrade = true;
                        var ap = AccountsPayableTrade.GetByAccountsPayableTradeId((int)vdtl.AccountsPayableId, session: session);
                        if (ap.AmountPaid > 0)
                        {
                            IsPaymentsMade = true;
                            paymentAmount = ap.AmountPaid;
                        }
                    }
                    if (vdtl.AccountsPayableNonTradeId != null)
                    {
                        var apnt = AccountsPayableNonTrade.GetByAccountsPayableNonTradeId((int)vdtl.AccountsPayableNonTradeId, session: session);
                        if (apnt.AmountPaid > 0)
                        {
                            IsPaymentsMade = true;
                            paymentAmount = apnt.AmountPaid;
                        }
                    }
                }

                xpVdtl.Dispose();
                xpVdtl = null;

                if (paymentAmount == voucherAmount)
                    IsPaymentsMade = false;

                if (IsPaymentsMade)
                {
                    // MessageBox.Show(voucherHeader.VoucherNumber + " has payment transaction/s already. Requested Cancel Operation cannot continue.", "Cancel Dialog", MessageBoxButtons.OK);
                    retval = false;
                }
                else
                    retval = true;
                if (testAmount > 0)
                {
                    if (VoucherDetail.IsCancellable(voucherHeader.VoucherId, testAmount: testAmount, session))
                    {
                        retval = true;
                    }
                    else
                    {
                        // MessageBox.Show(voucherHeader.VoucherNumber + " is not cancellable. Requested Cancel Operation cannot continue.", "Cancel Dialog", MessageBoxButtons.OK);
                        retval = false;
                    }
                }

                if (retval)
                {
                    // var docLog = DocumentLog.GetByDocumentId(voucherHeader.DocumentId);
                    var docLog = DocumentInfoView.GetByDocumentId(voucherHeader.DocumentId);


                    //if (MessageBox.Show("About to CANCEL " + docLog.DocNo, "CANCEL " + Convert.ToString(docLog.DocNo), MessageBoxButtons.OKCancel) == System.Windows.Forms.DialogResult.OK)
                    //{
                    // string strReason = "";

                    //  var result = FormHelper.InputBox("Reason for cancellation", "Cancel " + docLog.DocNo, ref strReason);

                    //if (result == DialogResult.OK)
                    //{
                    //    if (strReason != string.Empty)
                    //        retval = true;
                    //    else
                    //        retval = false;
                    //}
                    //else
                    //{
                    //    retval = false;
                    //}
                    //if (retval)
                    //{
                    //if (!Enterprise.Controls.Globals.ExplicitTransactionIsInProgress)
                    //{
                    //    Enterprise.Controls.Globals.DefaultDatabaseConnectionProvider.ExplicitBeginTransaction();
                    //    Enterprise.Controls.Globals.ExplicitTransactionIsInProgress = true;
                    //}

                    var xxfrm = new McREAD.Utilities.xtraForm();

                    xxfrm.ShowWaitForm();
                    xxfrm.SetWaitFormCaption("Cancelling " + voucherHeader.VoucherNumber + "...");
                    xxfrm.SetWaitFormDescription("Cancelling " + Convert.ToString(voucherHeader.VoucherNumber) + " entry...");

                    //VoucherHead.DisApprove(this.Tag as Personnel);
                    voucherHeader.Particulars = "*** CANCELLED: Reason:" + strReason + "..." + voucherHeader.Particulars;
                    voucherHeader.CancelEntry(Enterprise.Controls.Globals.LoggedPersonnel);


                    Globals.UpdateSubsidiaryLedgers(voucherHeader.VoucherId, Enterprise.Controls.Globals.LoggedPersonnel, IsForced:true);
                    Globals.CancelSpecialSubsidiary(voucherHeader);
                    //voucherHeader.Save();
                    TransactionLog transLog = new TransactionLog();
                    transLog.GetTransactionLogId(Convert.ToInt32(Enterprise.Controls.Globals.LoggedPersonnel.PersonnelId), DateTime.Now, Convert.ToString(Convert.ToString(voucherHeader.VoucherNumber)) + "  " + Convert.ToString(voucherHeader.Name), "Cancelled " + voucherHeader.VoucherNumber, hostBranch: Enterprise.Controls.Globals.DefaultBranch, MACAddress: Enterprise.Controls.Globals.System_MAC_Address, documentId: voucherHeader.DocumentId, session: session );
                    DocumentLog.CancelDocument(voucherHeader.DocumentId, session: session);
                    retval = true;
                    //if (!Enterprise.Controls.Globals.ExplicitTransactionIsInProgress)
                    //{
                    //    Enterprise.Controls.Globals.DefaultDatabaseConnectionProvider.ExplicitCommitTransaction();
                    //    Enterprise.Controls.Globals.ExplicitTransactionIsInProgress = false;
                    //}
                    xxfrm.CloseWaitForm();
                    // MessageBox.Show("Cancel Operation Completed Succesfully.");
                    xxfrm.Dispose();
                    xxfrm = null;

                    //catch (Exception err)
                    //{
                    //    if (!Enterprise.Controls.Globals.ExplicitTransactionIsInProgress)
                    //    {
                    //        Enterprise.Controls.Globals.DefaultDatabaseConnectionProvider.ExplicitRollbackTransaction();
                    //        Enterprise.Controls.Globals.ExplicitTransactionIsInProgress = false;
                    //        Enterprise.Controls.Globals.LogError(err);

                    //        MessageBox.Show("TRANSACTION ABORTED:" + err.Message);
                    //    }
                    //}
                    //finally
                    //{
                    //    // xxfrm.CloseWaitForm();

                    //}
                    // this.enterpriseReportsDataset.VoucherHeaderView.AcceptChanges();
                    //  }
                    //else
                    //{
                    //    MessageBox.Show("No reason for cancellation specified. " + docLog.DocNo + " is not cancelled.");
                    //}
                    // }
                }
            }
            return retval;

        }



        public static void CustomerSelectedEventHandler(ref xctlVoucherHeader xctlVoucherHeader1, ref xctlAccountDetails xctlAccountDetails1, bool IsShowAllAccounts = false, Session session = null)
        {
            if (session == null)
                if (XpoDefault.Session == null)
                    session = new Session();
            else
                session = new Session();

            AccountsReceivableTrade ARTrade = new AccountsReceivableTrade(session);
            XPCollection pendingARs = ARTrade.GetUnPaidReceivablesByCustomerId(Convert.ToInt32(xctlVoucherHeader1.CustomerId), IsShowAllAccounts);
            // XPCollection pendingARs = ARTrade.GetUnPaidReceivablesByCustomerId(Convert.ToInt32(this.xctlVoucherHeader1.CustomerId));

            if (pendingARs.Count > 0)
            {
                Customer cust = new Customer(session);
                cust = cust.Load(Convert.ToInt32(xctlVoucherHeader1.CustomerId));
                //this.xctlAccountDetails1;
                xctlAccountDetails1.ClearItems();
                foreach (AccountsReceivableTrade art in pendingARs)
                {
                    AccountsReceivableTrade arHeader = AccountsReceivableTrade.GetById(art.AccountsReceivableId);
                    string refDoc = "";
                    if (arHeader.Reference != null)
                        refDoc = arHeader.Reference;
                    ChartOfAccount acc = ChartOfAccount.GetByAccountId(art.AccountId);
                    if (acc != null)
                    {
                        AccountsReceivableConfig arConfig = AccountsReceivableConfig.GetByCreditAccountId(art.AccountId);
                        if (arConfig == null)
                        {
                            if (MessageBox.Show("No A/R Config found for Account:" + acc.AccountName + ". Create A/R config?", "A/P Config Not Found", MessageBoxButtons.OKCancel) == DialogResult.OK)
                            {
                                arConfig = Enterprise.Controls.Utils.SetupARConfig(acc, true);
                            }

                        }
                        if (arConfig != null)
                            xctlAccountDetails1.AddCreditItem(arConfig.DebitAccountId, art.Balance, cust.CustomerName.Trim() + " - " + arHeader.TransactionDate.ToShortDateString() + " - " + refDoc, art.AccountsReceivableId, 0, 0, 0, Convert.ToInt32(xctlVoucherHeader1.CustomerId));
                    }
                    arHeader = null;
                }

            }
            AccountsReceivableNonTrade ARNonTrade = new AccountsReceivableNonTrade(session);
            XPCollection pendingARNTs = ARNonTrade.GetUnPaidReceivablesByCustomerId(Convert.ToInt32(xctlVoucherHeader1.CustomerId));
            if (pendingARNTs.Count > 0)
            {
                Customer cust = new Customer(session);
                cust = cust.Load(Convert.ToInt32(xctlVoucherHeader1.CustomerId));
                // this.ClearPaymentItems();
                foreach (AccountsReceivableNonTrade art in pendingARNTs)
                {
                    AccountsReceivableNonTrade arNTHeader = new AccountsReceivableNonTrade(session);
                    arNTHeader = arNTHeader.Load(art.AccountsReceivableNonTradeId);
                    string refDoc = "";
                    if (arNTHeader.Reference != null)
                        refDoc = arNTHeader.Reference;
                    ChartOfAccount acc = ChartOfAccount.GetByAccountId(art.AccountId);
                    if (acc != null)
                    {
                        AccountsReceivableConfig arConfig = AccountsReceivableConfig.GetByCreditAccountId(art.AccountId);
                        if (arConfig == null)
                        {
                            if (MessageBox.Show("No A/R Config found for Account:" + acc.AccountName + ". Create A/R config?", "A/P Config Not Found", MessageBoxButtons.OKCancel) == DialogResult.OK)
                            {
                                arConfig = Enterprise.Controls.Utils.SetupARConfig(acc, false);
                            }

                        }
                        if (arConfig != null)
                            xctlAccountDetails1.AddCreditItem(arConfig.DebitAccountId, art.Balance, cust.CustomerName + " - " + arNTHeader.TransactionDate.ToShortDateString() + " - " + refDoc, accountsReceivableNonTradeId: art.AccountsReceivableNonTradeId, customerId: Convert.ToInt32(xctlVoucherHeader1.CustomerId), accountsReceivableConfigId: arConfig.AccountsReceivableConfigId);
                    }
                    arNTHeader = null;
                }

            }

        }

        public static void CustomerSelectedEventHandler(ref xctlVoucherHeader2 xctlVoucherHeader1, ref xctlAccountDetails xctlAccountDetails1, bool IsShowAllAccounts = false, Session session = null)
        {
            if (session == null)
                session = new Session();

            AccountsReceivableTrade ARTrade = new AccountsReceivableTrade(session);
            XPCollection pendingARs = ARTrade.GetUnPaidReceivablesByCustomerId(Convert.ToInt32(xctlVoucherHeader1.CustomerId), IsShowAllAccounts);
            // XPCollection pendingARs = ARTrade.GetUnPaidReceivablesByCustomerId(Convert.ToInt32(this.xctlVoucherHeader1.CustomerId));

            if (pendingARs.Count > 0)
            {
                Customer cust = new Customer(session);
                cust = cust.Load(Convert.ToInt32(xctlVoucherHeader1.CustomerId));
                xctlAccountDetails1.ClearItems();      //this.xctlAccountDetails1;
                foreach (AccountsReceivableTrade art in pendingARs)
                {
                    AccountsReceivableTrade arHeader = AccountsReceivableTrade.GetById(art.AccountsReceivableId);
                    string refDoc = "";
                    if (arHeader.Reference != null)
                        refDoc = arHeader.Reference;
                    ChartOfAccount acc = ChartOfAccount.GetByAccountId(art.AccountId);
                    if (acc != null)
                    {
                        AccountsReceivableConfig arConfig = AccountsReceivableConfig.GetByCreditAccountId(art.AccountId);
                        if (arConfig == null)
                        {
                            if (MessageBox.Show("No A/R Config found for Account:" + acc.AccountName + ". Create A/R config?", "A/P Config Not Found", MessageBoxButtons.OKCancel) == DialogResult.OK)
                            {
                                arConfig = Enterprise.Controls.Utils.SetupARConfig(acc, true);
                            }

                        }
                        if (arConfig != null)
                            xctlAccountDetails1.AddCreditItem(arConfig.DebitAccountId, art.Balance, cust.CustomerName.Trim() + " - " + arHeader.TransactionDate.ToShortDateString() + " - " + refDoc, art.AccountsReceivableId, 0, 0, 0, Convert.ToInt32(xctlVoucherHeader1.CustomerId));
                    }
                    arHeader = null;
                }

            }
            AccountsReceivableNonTrade ARNonTrade = new AccountsReceivableNonTrade(session);
            XPCollection pendingARNTs = ARNonTrade.GetUnPaidReceivablesByCustomerId(Convert.ToInt32(xctlVoucherHeader1.CustomerId));
            if (pendingARNTs.Count > 0)
            {
                Customer cust = new Customer(session);
                cust = cust.Load(Convert.ToInt32(xctlVoucherHeader1.CustomerId));
                // this.ClearPaymentItems();
                foreach (AccountsReceivableNonTrade art in pendingARNTs)
                {
                    AccountsReceivableNonTrade arNTHeader = new AccountsReceivableNonTrade(session);
                    arNTHeader = arNTHeader.Load(art.AccountsReceivableNonTradeId);
                    string refDoc = "";
                    if (arNTHeader.Reference != null)
                        refDoc = arNTHeader.Reference;
                    ChartOfAccount acc = ChartOfAccount.GetByAccountId(art.AccountId);
                    if (acc != null)
                    {
                        AccountsReceivableConfig arConfig = AccountsReceivableConfig.GetByCreditAccountId(art.AccountId);
                        if (arConfig == null)
                        {
                            if (MessageBox.Show("No A/R Config found for Account:" + acc.AccountName + ". Create A/R config?", "A/P Config Not Found", MessageBoxButtons.OKCancel) == DialogResult.OK)
                            {
                                arConfig = Enterprise.Controls.Utils.SetupARConfig(acc, false);
                            }

                        }
                        if (arConfig != null)
                            xctlAccountDetails1.AddCreditItem(arConfig.DebitAccountId, art.Balance, cust.CustomerName + " - " + arNTHeader.TransactionDate.ToShortDateString() + " - " + refDoc, accountsReceivableNonTradeId: art.AccountsReceivableNonTradeId, customerId: Convert.ToInt32(xctlVoucherHeader1.CustomerId), accountsReceivableConfigId: arConfig.AccountsReceivableConfigId);
                    }
                    arNTHeader = null;
                }

            }

        }


        public static void ProviderSelecteEventHandler(ref xctlVoucherHeader xctlVoucherHeader1, ref xctlAccountDetails xctlAccountDetails1, bool IsShowAllAccounts = false, Session session = null, string strWhere = null)
        {
            if (session == null)
                session = new Session();

            AccountsPayableTrade APTrade = new AccountsPayableTrade(session);
            XPCollection pendingAPs = null;
            if (string.IsNullOrEmpty(strWhere))
                pendingAPs = APTrade.GetUnPaidPayablesByProviderId(Convert.ToInt32(xctlVoucherHeader1.ProviderId), hostBranchId: Enterprise.Controls.Globals.DefaultBranch.BranchId, session);
            else
                pendingAPs = APTrade.GetUnPaidPayablesByProviderId(Convert.ToInt32(xctlVoucherHeader1.ProviderId), strWhere: strWhere, session);

            if (pendingAPs.Count > 0)
            {
                Provider provider = null;
                provider = Provider.GetByProviderId(Convert.ToInt32(xctlVoucherHeader1.ProviderId), session);
                //this.xctlAccountDetails1;
                foreach (AccountsPayableTrade art in pendingAPs)
                {
                    AccountsPayableTrade apHeader = new AccountsPayableTrade(session);
                    apHeader = apHeader.Load(art.AccountsPayableId);
                    string refDoc = "";
                    if (apHeader.Reference != null)
                        refDoc = apHeader.Reference;

                    ChartOfAccount acc = ChartOfAccount.GetByAccountId(art.AccountId, session);
                    if (art.AccountsPayableConfigId != null)
                    {
                        AccountsPayableConfig apConfig = AccountsPayableConfig.GetByAccountsPayableConfigId(Convert.ToInt32(art.AccountsPayableConfigId), session);
                        if (apConfig == null)
                        {
                            if (MessageBox.Show("No A/P Config found for Account:" + acc.AccountName + ". Create A/P config?", "A/P Config Not Found", MessageBoxButtons.OKCancel) == DialogResult.OK)
                            {
                                //  apConfig = Enterprise.Controls.Utils.SetupAPConfig(acc, true);
                            }

                        }
                        if (apConfig != null)
                            xctlAccountDetails1.AddDebitItem(apConfig.CreditAccountId, art.Balance, provider.ProviderName.Trim() + " - " + apHeader.TransactionDate.ToShortDateString() + " - " + refDoc, accountsPayableId: art.AccountsPayableId, providerId: Convert.ToInt32(xctlVoucherHeader1.ProviderId), accountsPayableConfigId: apConfig.AccountsPayableConfigId);
                    }
                    apHeader = null;
                }

            }


            AccountsPayableNonTrade APNonTrade = new AccountsPayableNonTrade(session);
            XPCollection pendingAPNTs = APNonTrade.GetUnPaidPayablesByProviderId(Convert.ToInt32(xctlVoucherHeader1.ProviderId), IsGreaterZeroOnly: true, session: session);
            if (pendingAPNTs.Count > 0)
            {
                Provider provider = null;
                provider = Provider.GetByProviderId(Convert.ToInt32(xctlVoucherHeader1.ProviderId), session);
                //this.xctlAccountDetails1;
                foreach (AccountsPayableNonTrade art in pendingAPNTs)
                {
                    AccountsPayableNonTrade apHeader = new AccountsPayableNonTrade(session);
                    apHeader = apHeader.Load(art.AccountsPayableNonTradeId);
                    string refDoc = "";
                    if (apHeader.Reference != null)
                        refDoc = apHeader.Reference;

                    ChartOfAccount acc = ChartOfAccount.GetByAccountId(art.AccountId, session);
                    if (art.AccountsPayableConfigId != null)
                    {
                        AccountsPayableConfig apConfig = AccountsPayableConfig.GetByAccountsPayableConfigId(Convert.ToInt32(art.AccountsPayableConfigId), session);
                        if (apConfig == null)
                        {
                            if (MessageBox.Show("No A/P Config found for Account:" + acc.AccountName + ". Create A/P config?", "A/P Config Not Found", MessageBoxButtons.OKCancel) == DialogResult.OK)
                            {
                                //  apConfig = Enterprise.Controls.Utils.SetupAPConfig(acc, true);
                            }

                        }
                        if (apConfig != null)
                            xctlAccountDetails1.AddDebitItem(apConfig.CreditAccountId, art.Balance, provider.ProviderName.Trim() + " - " + apHeader.TransactionDate.ToShortDateString() + " - " + refDoc, accountsPayableNonTradeId: art.AccountsPayableNonTradeId, providerId: Convert.ToInt32(xctlVoucherHeader1.ProviderId), accountsPayableConfigId: apConfig.AccountsPayableConfigId);
                    }
                    apHeader = null;
                }

            }




        }

        public static void ProviderSelecteEventHandler(ref xctlVoucherHeader2 xctlVoucherHeader1, ref xctlAccountDetails xctlAccountDetails1, bool IsShowAllAccounts = false, Session session = null)
        {
            if (session == null)
                session = new Session();

            AccountsPayableTrade APTrade = new AccountsPayableTrade(session);
            XPCollection pendingAPs = APTrade.GetUnPaidPayablesByProviderId(Convert.ToInt32(xctlVoucherHeader1.ProviderId), hostBranchId: Enterprise.Controls.Globals.DefaultBranch.BranchId, session);
            if (pendingAPs.Count > 0)
            {
                Provider provider = null;
                provider = Provider.GetByProviderId(Convert.ToInt32(xctlVoucherHeader1.ProviderId), session);
                //this.xctlAccountDetails1;
                foreach (AccountsPayableTrade art in pendingAPs)
                {
                    AccountsPayableTrade apHeader = new AccountsPayableTrade(session);
                    apHeader = apHeader.Load(art.AccountsPayableId);
                    string refDoc = "";
                    if (apHeader.Reference != null)
                        refDoc = apHeader.Reference;

                    ChartOfAccount acc = ChartOfAccount.GetByAccountId(art.AccountId, session);
                    if (art.AccountsPayableConfigId != null)
                    {
                        AccountsPayableConfig apConfig = AccountsPayableConfig.GetByAccountsPayableConfigId(Convert.ToInt32(art.AccountsPayableConfigId), session);
                        if (apConfig == null)
                        {
                            if (MessageBox.Show("No A/P Config found for Account:" + acc.AccountName + ". Create A/P config?", "A/P Config Not Found", MessageBoxButtons.OKCancel) == DialogResult.OK)
                            {
                                //  apConfig = Enterprise.Controls.Utils.SetupAPConfig(acc, true);
                            }

                        }
                        if (apConfig != null)
                            xctlAccountDetails1.AddDebitItem(apConfig.CreditAccountId, art.Balance, provider.ProviderName.Trim() + " - " + apHeader.TransactionDate.ToShortDateString() + " - " + refDoc, accountsPayableId: art.AccountsPayableId, providerId: Convert.ToInt32(xctlVoucherHeader1.ProviderId), accountsPayableConfigId: apConfig.AccountsPayableConfigId);
                    }
                    apHeader = null;
                }

            }

            AccountsPayableNonTrade APNonTrade = new AccountsPayableNonTrade(session);
            XPCollection pendingAPNTs = APNonTrade.GetUnPaidPayablesByProviderId(Convert.ToInt32(xctlVoucherHeader1.ProviderId), IsGreaterZeroOnly: true, session: session);
            if (pendingAPNTs.Count > 0)
            {
                Provider provider = null;
                provider = Provider.GetByProviderId(Convert.ToInt32(xctlVoucherHeader1.ProviderId), session);
                //this.xctlAccountDetails1;
                foreach (AccountsPayableNonTrade art in pendingAPs)
                {
                    AccountsPayableNonTrade apHeader = new AccountsPayableNonTrade(session);
                    apHeader = apHeader.Load(art.AccountsPayableNonTradeId);
                    string refDoc = "";
                    if (apHeader.Reference != null)
                        refDoc = apHeader.Reference;

                    ChartOfAccount acc = ChartOfAccount.GetByAccountId(art.AccountId, session);
                    if (art.AccountsPayableConfigId != null)
                    {
                        AccountsPayableConfig apConfig = AccountsPayableConfig.GetByAccountsPayableConfigId(Convert.ToInt32(art.AccountsPayableConfigId), session);
                        if (apConfig == null)
                        {
                            if (MessageBox.Show("No A/P Config found for Account:" + acc.AccountName + ". Create A/P config?", "A/P Config Not Found", MessageBoxButtons.OKCancel) == DialogResult.OK)
                            {
                                //  apConfig = Enterprise.Controls.Utils.SetupAPConfig(acc, true);
                            }

                        }
                        if (apConfig != null)
                            xctlAccountDetails1.AddDebitItem(apConfig.CreditAccountId, art.Balance, provider.ProviderName.Trim() + " - " + apHeader.TransactionDate.ToShortDateString() + " - " + refDoc, accountsPayableNonTradeId: art.AccountsPayableNonTradeId, providerId: Convert.ToInt32(xctlVoucherHeader1.ProviderId), accountsPayableConfigId: apConfig.AccountsPayableConfigId);
                    }
                    apHeader = null;
                }

            }



        }

        public static void VoucherDetailsSavedEventHandler(EventArgs e, Session session = null)
        {
            if (session == null)
                session = new Session();

            if (e is Enterprise.Controls.SaveVoucherDetailsEventArgs)
            {
                Enterprise.Controls.SaveVoucherDetailsEventArgs arg = (Enterprise.Controls.SaveVoucherDetailsEventArgs)e;
                if (arg != null)
                {
                    if (arg.CRB_Credit > 0 || arg.CRB_Debit > 0)
                    {
                        CashRegisterTransactionDetail cashTrans = CashRegisterTransactionDetail.GetByDocumentId(arg.DocumentId, session);
                        if (cashTrans != null)
                        {
                            CashRegister cashReg = CashRegister.GetByTransactionLogId(cashTrans.TransactionLogId, session);
                            // cashTrans.NetSalesAmount += (salesDetail.TotalAmount - oldAmount);\
                            if (arg.CRB_Debit > 0 && !cashTrans.IsBeginCashTrans)
                            {
                                decimal cashDifference = arg.CRB_Debit - cashTrans.CashIN;
                                cashTrans.CashIN = arg.CRB_Debit;
                                cashTrans.Save();
                                cashTrans.Reload();
                                if (cashReg != null)
                                {
                                    cashReg.TotalCashIN += cashDifference;
                                    cashReg.EndingCashBalance = (decimal)cashReg.OpeningCashBalance + (decimal)cashReg.TotalCashIN - (decimal)cashReg.TotalCashOUT;
                                    cashReg.Save();
                                    cashReg.Reload();
                                }
                            }
                            else if (arg.CRB_Debit > 0 && cashTrans.IsBeginCashTrans)
                            {
                                cashTrans.PreviousCashBalance = arg.CRB_Debit;
                                cashTrans.NewCashBalance = arg.CRB_Debit;
                                cashTrans.Save();
                                cashTrans.Reload();
                                if (cashReg != null)
                                {
                                    cashReg.OpeningCashBalance = arg.CRB_Debit;
                                    cashReg.EndingCashBalance = (decimal)cashReg.OpeningCashBalance + (decimal)cashReg.TotalCashIN - (decimal)cashReg.TotalCashOUT;
                                    cashReg.Save();
                                    cashReg.Reload();
                                }

                            }
                            if (arg.CRB_Credit > 0)
                            {
                                decimal cashDifference = arg.CRB_Credit - cashTrans.CashOUT;
                                cashTrans.CashOUT = arg.CRB_Credit;

                                cashTrans.Save();
                                cashTrans.Reload();
                                if (cashReg != null)
                                {
                                    cashReg.TotalCashOUT += cashDifference;
                                    cashReg.EndingCashBalance = (decimal)cashReg.OpeningCashBalance + (decimal)cashReg.TotalCashIN - (decimal)cashReg.TotalCashOUT;
                                    cashReg.Save();
                                    cashReg.Reload();
                                }

                            }
                            CashRegisterTransactionDetail.UpdateCashRegisterSessionBalances(cashTrans.TransactionLogId, session);
                            // SyncCashRegisterBalances(cashTrans.TransactionLogId);
                            cashTrans = null;
                        }
                    }

                }
            }

        }

        public void SaveLayout(string formName)
        {
            McREAD.Utilities.RegistryTools.SaveAllSettings(Application.CompanyName + "\\" + Application.ProductName + "\\"  + this.Name, this);
            this.xctlVoucherHeader1.SaveLayout(formName);
            this.xctlAccountDetails1.SaveLayout(formName);
            this.xctlCVFooter1.SaveLayout(formName);
        }
        public void RestoreLayout(string formName)
        {

            this.xctlVoucherHeader1.RestoreLayout(formName);
            this.xctlAccountDetails1.RestoreLayout(formName);
            this.xctlCVFooter1.RestoreLayout(formName);
             McREAD.Utilities.RegistryTools.LoadAllSettings(Application.CompanyName + "\\" + Application.ProductName + "\\"  + this.Name, this);
       }


        public void GetAllUnpaidAPTrade(Session session = null)
        {
            if (session == null)
                session = new Session();

            AccountsPayableTrade APTrade = new AccountsPayableTrade(session);
            XPCollection pendingAPs = APTrade.GetAllUnPaidPayables(hostBranchId: Enterprise.Controls.Globals.DefaultBranch.BranchId,session);
            if (pendingAPs.Count > 0)
            {
                Provider provider = null;
                provider = Provider.GetByProviderId(Convert.ToInt32(xctlVoucherHeader1.ProviderId), session);
                //this.xctlAccountDetails1;
                foreach (AccountsPayableTrade art in pendingAPs)
                {
                    AccountsPayableTrade apHeader = new AccountsPayableTrade(session);
                    apHeader = apHeader.Load(art.AccountsPayableId);
                    string refDoc = "";
                    if (apHeader.Reference != null)
                        refDoc = apHeader.Reference;

                    ChartOfAccount acc = ChartOfAccount.GetByAccountId(art.AccountId, session);
                    if (art.AccountsPayableConfigId != null)
                    {
                        AccountsPayableConfig apConfig = AccountsPayableConfig.GetByAccountsPayableConfigId(Convert.ToInt32(art.AccountsPayableConfigId), session);
                        if (apConfig == null)
                        {
                            if (MessageBox.Show("No A/P Config found for Account:" + acc.AccountName + ". Create A/P config?", "A/P Config Not Found", MessageBoxButtons.OKCancel) == DialogResult.OK)
                            {
                                //  apConfig = Enterprise.Controls.Utils.SetupAPConfig(acc, true);
                            }

                        }
                        provider = Provider.GetByProviderId(Convert.ToInt32(art.ProviderId));

                        if (apConfig != null)
                            xctlAccountDetails1.AddDebitItem(apConfig.CreditAccountId, art.Balance, provider.ProviderName.Trim() + " - " + apHeader.TransactionDate.ToShortDateString() + " - " + refDoc, accountsPayableId: art.AccountsPayableId, providerId: Convert.ToInt32(xctlVoucherHeader1.ProviderId), accountsPayableConfigId: apConfig.AccountsPayableConfigId);
                    }
                    apHeader = null;
                }

            }
        }

        public void PrintCVOnExcel(VoucherHeader voucherHeader)
        {
            string CSIFile = ".\\";
            if (System.Configuration.ConfigurationManager.AppSettings["CSIFile"] != null)
            {
                CSIFile = Convert.ToString(System.Configuration.ConfigurationManager.AppSettings["CSIFile"]);
            }
            string fileName = CSIFile; // "\\" + this.FPDevice.Machine_Id.ToString() + "Log" + DateTime.Now.Ticks.ToString() + ".xml";


            string xlsxFile = null;
            bool IsExist = false;
            if (xlsxFile == null)
                if (CSIFile != null)
                    IsExist = System.IO.File.Exists(CSIFile.ToString());
            if (IsExist)
                xlsxFile = CSIFile.ToString();
            else
            {
                xlsxFile = McREAD.Utilities.VBFunctions.OpenFile("Source Information Sheet", "Excel Files|*.xlsx").FileName;

            }


            Workbook workbook = new Workbook();

            // Load a workbook from the file. 
            workbook.LoadDocument("", DevExpress.Spreadsheet.DocumentFormat.Xlsx);
            //Determine how many copies by inspectring in the file name
            //sample filename "DTR2Copies" means two copies
            // Access a worksheet by its index. 
            int copies = 1;
            Worksheet worksheet1 = workbook.Worksheets[0];
            for (int ii = 0; ii < copies; ii++)
            {


               CellRange cellVoucherName = worksheet1.Range["PayeeName" + ii.ToString()];
                cellVoucherName.SetValue(voucherHeader.Name);

               CellRange cellTransactionDate = worksheet1.Range["PayeeName" + ii.ToString()];
                cellTransactionDate.SetValue(voucherHeader.Name);



            }
        }

        private void xfrmVoucher_Shown(object sender, EventArgs e)
        {
            this.xctlVoucherHeader1.ShowEntities();
        }



        //public void PrintVoucherToExcel(int voucherId, bool IsSuppressedCheckInfo, bool IsPrint = false, string reportName = null, bool IsPrintSignature = false, bool IsPreviewPrint = false)
        //{
        //    try
        //    {
        //        int actionTakenId = 100;

        //        this.ShowWaitForm();
        //        this.SetWaitFormDescription("Generating Print Document...");
        //        VoucherHeader voucherHeader = VoucherHeader.GetByVoucherId(voucherId);

        //        XPCollection listOfPersonnelApproved = null;

        //        string CSIFile = ".\\";
        //        if (System.Configuration.ConfigurationManager.AppSettings["CSIFile"] != null)
        //        {
        //            CSIFile = Convert.ToString(System.Configuration.ConfigurationManager.AppSettings["CSIFile"]);
        //        }
        //        string fileName = CSIFile; // "\\" + this.FPDevice.Machine_Id.ToString() + "Log" + DateTime.Now.Ticks.ToString() + ".xml";


        //        string xlsxFile = null;
        //        bool IsExist = false;
        //        if (xlsxFile == null)
        //            if (CSIFile != null)
        //                IsExist = System.IO.File.Exists(CSIFile.ToString());
        //        if (IsExist)
        //            xlsxFile = CSIFile.ToString();
        //        else
        //        {
        //            xlsxFile = McREAD.Utilities.VBFunctions.OpenFile("Source Information Sheet", "Excel Files|*.xlsx").FileName;

        //        }


        //        Workbook workbook = new Workbook();

        //        // Load a workbook from the file. 
        //        workbook.LoadDocument("", DevExpress.Spreadsheet.DocumentFormat.Xlsx);
        //        //Determine how many copies by inspectring in the file name
        //        //sample filename "DTR2Copies" means two copies
        //        // Access a worksheet by its index. 
        //        int copies = 1;
        //        Worksheet worksheet1 = workbook.Worksheets[0];

        //        if (IsPrintSignature || voucherHeader.IsApproved)
        //        {
        //            listOfPersonnelApproved = Enterprise.Types.Generated.XPO.Enterprise.DocumentActionLog.GetPersonnelByActionTakenId(voucherHeader.DocumentId, actionTakenId);
        //            if (listOfPersonnelApproved != null)
        //            {

        //                //TextObject txtApprovedBy1 = rpt.ReportDefinition.ReportObjects["txtApprovedBy1"] as TextObject;
        //               // TextObject txtApprovedBy2 = rpt.ReportDefinition.ReportObjects["txtApprovedBy2"] as TextObject;

        //                //CrystalDecisions.ReportAppServer.ReportDefModel.PictureObject signature1 =   rpt.ReportDefinition.ReportObjects["PictureSignature1"] as PictureObject;
        //                //CrystalDecisions.ReportAppServer.ReportDefModel.PictureObject signature2 = rpt.ReportDefinition.ReportObjects["PictureSignature2"] as PictureObject;
        //                //int i = 0;
        //                //foreach (Enterprise.Types.Generated.XPO.Enterprise.DocumentActionLog docActionLog in listOfPersonnelApproved)
        //                //{
        //                //    //String MyfilePath = @"D:\McREAD\Customers\Microtrade\JoelCabreraSignature.png";
        //                //    PictureObject signature = null;
        //                //    Personnel approvedByPersonnel = Personnel.GetByPersonnelId(docActionLog.PersonnelId);
        //                //    string pictureName = "Picture" + approvedByPersonnel.PersonnelId.ToString();
        //                //    foreach (ReportObject reportObject in rpt.ReportDefinition.ReportObjects)
        //                //    {
        //                //        if (reportObject is PictureObject)
        //                //        {
        //                //            var nm = reportObject.Name.ToString();
        //                //            if (nm == pictureName)
        //                //            {
        //                //                signature = reportObject as PictureObject;
        //                //                signature.ObjectFormat.EnableSuppress = false;
        //                //            }
        //                //        }
        //                //    }
        //                //    if (i == 0)
        //                //    {
        //                //        txtApprovedBy1.Text = approvedByPersonnel.PersonName;
        //                //        if (signature != null)
        //                //        {
        //                //            signature.Top = 0;
        //                //            signature.Left = txtApprovedBy1.Left;
        //                //        }
        //                //    }
        //                //    if (i == 1)
        //                //    {
        //                //        txtApprovedBy2.Text = approvedByPersonnel.PersonName;
        //                //        if (signature != null)
        //                //        {
        //                //            signature.Top = 0;
        //                //            signature.Left = txtApprovedBy2.Left;
        //                //        }
        //                //    }
        //                //    i++;
        //                //}

        //                // BlobFieldObject signature = rpt.ReportDefinition.ReportObjects["PictureSignature"] as BlobFieldObject;
        //                //signature.ObjectFormat.
        //                //   signature.ObjectFormat.EnableSuppress = signature.ObjectFormat.EnableSuppress = Enterprise.Controls.Globals.IsSuppressShowingOfVoucherSignature;
        //            }

        //        }
        //        // rpt.ReportFooterSectionCheck.SectionFormat.EnableSuppress = IsSuppressedCheckInfo;



        //        this.voucherHeaderViewTableAdapter1.FillByVoucherId(this.enterpriseDataset1.VoucherHeaderView, voucherId);
        //        DataRow voucherHeaderView = this.enterpriseDataset1.VoucherHeaderView.Rows[0] as DataRow;
        //        this.voucherDetailViewTableAdapter1.FillByVoucherId(this.enterpriseDataset1.VoucherDetailView, voucherId);
        //        foreach (DataRow row in this.enterpriseDataset1.VoucherDetailView)
        //        {
        //            int accountId = Convert.ToInt32(row["AccountId"]);
        //            string accname = row["AccountName"].ToString();
        //            Bank bank = Bank.GetBankByAccountId(accountId);

        //            if (bank != null)
        //            {
        //                if (bank.AccountType != null)
        //                {
        //                    if (bank.AccountType.ToLower().Trim() == "checking")
        //                    {
        //                        if (bank.AccountNumber != null)
        //                            row["AccountName"] = accname + " - CA#" + bank.AccountNumber;
        //                    }
        //                    else
        //                    {
        //                        if (bank.AccountNumber != null)
        //                            row["AccountName"] = accname + " - SA#" + bank.AccountNumber;
        //                    }
        //                }
        //            }

        //            VoucherDetail voucherDetail = VoucherDetail.GetByVoucherDetailId(Convert.ToInt32(row["VoucherDetailId"]));
        //            if (voucherDetail != null)
        //            {
        //                if (voucherDetail.AccountsPayableId != null)
        //                {
        //                    AccountsPayableTrade apTrade = AccountsPayableTrade.GetByAccountsPayableTradeId(Convert.ToInt32(voucherDetail.AccountsPayableId));
        //                    if (apTrade != null)
        //                    {
        //                        string providerName = string.Empty;
        //                        //Provider provider = Provider.GetByProviderId((int)apTrade.ProviderId);
        //                        if (voucherHeaderView["Payee"].ToString().ToLower().Trim() != row["ProviderName"].ToString().ToLower().Trim())
        //                            providerName = row["ProviderName"].ToString().Trim();

        //                        row["AccountName"] = accname + "-" + row["DocNo"].ToString() + " " + providerName + " - " + apTrade.TransactionDate.ToShortDateString() + " - " + apTrade.Reference;

        //                    }
        //                }
        //                if (voucherDetail.AccountsReceivableId != null)
        //                {
        //                    AccountsReceivableTrade arTrade = AccountsReceivableTrade.GetByAccountsReceivableTradeId((int)voucherDetail.AccountsReceivableId);
        //                    if (arTrade != null)
        //                    {
        //                        string customerName = string.Empty;
        //                        //customer customer = customer.GetBycustomerId((int)apTrade.customerId);
        //                        if (voucherHeaderView["Payee"].ToString().ToLower().Trim() != row["CustomerName"].ToString().ToLower().Trim())
        //                            customerName = row["CustomerName"].ToString().Trim();

        //                        Customer customer = Customer.GetByCustomerId((int)arTrade.CustomerId);
        //                        row["AccountName"] = accname + row["AccountName"] + "-" + row["DocNo"].ToString() + " " + customerName + " - " + arTrade.TransactionDate.ToShortDateString() + " - " + arTrade.Reference;
        //                    }
        //                }
        //            }
        //        }


        //        this.cashReceiptViewTableAdapter.FillByVoucherId(this.enterpriseDataset1.CashReceiptView, voucherId);
        //        PrinterSettings printerSettings;
        //        printerSettings = new PrinterSettings();
        //        if (IsPrint)
        //        {
        //            if (Enterprise.Controls.Properties.Settings.Default.IsPrintEpsonOnly)

        //                while (true)
        //                {
        //                    printerSettings = new PrinterSettings();
        //                    if (printerSettings.PrinterName.Contains("EPSON"))
        //                    {
        //                        if (!printerSettings.IsValid)
        //                        {
        //                            MessageBox.Show("Epson Printer Not Yet Ready or Not Set As Default Printer. Please Fix", "Printer Error");
        //                            printerSettings = null;
        //                        }
        //                        else
        //                            break;
        //                    }
        //                    else
        //                    {
        //                        if (MessageBox.Show("No Valid Epson printer installed on this machine. Print to default printer?", "Printer Warning", MessageBoxButtons.YesNo) == System.Windows.Forms.DialogResult.Yes)
        //                            break;
        //                        else
        //                            printerSettings = null;

        //                    }

        //                }

        //        }

        //        PageSettings pageSettings = new PageSettings();

        //      //  rpt.PrintOptions.PaperOrientation = CrystalDecisions.Shared.PaperOrientation.Portrait;
        //       // rpt.PrintOptions.PaperSize = CrystalDecisions.Shared.PaperSize.PaperLetterSmall;
        //        pageSettings.Landscape = true;


        //        if (this.enterpriseDataset1.VoucherDetailView.Rows.Count > 7)
        //        {
        //            // rpt.PrintOptions.PaperSize = CrystalDecisions.Shared.PaperSize.PaperLetter;
        //            pageSettings.PaperSize = new System.Drawing.Printing.PaperSize("ShorthBondPaper", 850, 1100);
        //        }
        //        else
        //            pageSettings.PaperSize = new System.Drawing.Printing.PaperSize("1/2 BondPaper", 850, 550);

        //        pageSettings.Margins.Bottom = 20;
        //        pageSettings.Margins.Top = 20;
        //        pageSettings.Margins.Left = 25;
        //        pageSettings.Margins.Right = 25;
        //        rpt.PrintOptions.CopyFrom(printerSettings, pageSettings);

        //        rpt.SetDataSource(this.enterpriseDataset1);
        //        if (this.enterpriseDataset1.VoucherDetailView.Rows.Count <= 3 || this.enterpriseDataset1.VoucherDetailView.Rows.Count > 8)
        //        {
        //            CrystalDecisions.CrystalReports.Engine.Section Detailsection = rpt.ReportDefinition.Sections["DetailSection1"];
        //            Detailsection.SectionFormat.EnableSuppress = false;
        //        }



        //        crvPrint.ReportSource = rpt;
        //        crvView.ReportSource = rpt;



        //        if (IsPrint)


        //            rpt.PrintToPrinter(printerSettings, pageSettings, false);

        //        else
        //            if (IsPreviewPrint)
        //            crvPrint.ViewReport();
        //        else
        //            crvView.ViewReport();
        //        this.CloseWaitForm();

        //    }
        //    catch (Exception err)
        //    {

        //        this.CloseWaitForm();
        //        MessageBox.Show(err.Message);
        //    }


        //}



    }
}
