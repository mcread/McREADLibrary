using DevExpress.CodeParser;
//using CrystalDecisions.CrystalReports.Engine;
using DevExpress.LookAndFeel;
using DevExpress.Spreadsheet;
using DevExpress.Utils.Menu;
using DevExpress.Xpo;
using  DevExpress.Xpo.DB;
//using McREAD.Forms;
using DevExpress.XtraEditors ;
using DevExpress.XtraGrid.Views.Grid;
using DevExpress.XtraPrinting;
using DevExpress.XtraScheduler;
using DevExpress.XtraSplashScreen;
using Enterprise.Controls.Helpers;
using Enterprise.Controls.Tools;
using Enterprise.Types.Generated.XPO.Coop;
using Enterprise.Types.Generated.XPO.Database;
using Enterprise.Types.Generated.XPO.Enterprise;
using Enterprise.Types.GeneratedTypes.XPO;
using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Drawing.Printing;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using Member = Enterprise.Types.Generated.XPO.Coop.Member;
//using DevExpress.XtraSpreadsheet.Model;

namespace Enterprise.Controls
{
    public partial class xfrmVoucherEntry : Forms.xfrmBaseForm
    {
        public ReportTool reportTool = new ReportTool();

        public string formName
        {
            get;
            set;
        }

        public PersonnelApprovalRestriction PersonnelApprovalRestriction
        {
            get;
            set;
        }
        public xfrmVoucherEntry()
        {
            this.SetFormSkin(this.GetType().Name);

            InitializeComponent();
            if (!Enterprise.Controls.Globals.IsInDesignMode())
            {
                this.ShowCommonLayoutButton(true);

                if (this.xctlAccountDetails1.DocCode == Enterprise.Controls.DocumentTypeCodes.FundTransferDocumentCode)
                    this.xctlAccountDetails1.IsFundTransfer = true;

                if (Enterprise.Controls.Globals.DataSessions.SessionLocal != null)
                    this.xctlAccountDetails1.LookUpSession = Enterprise.Controls.Globals.DataSessions.SessionLocal;

                if (Globals.LoggedPersonnel.UserAccountIsRoaming)
                {
                    this.ribbonPageGroupBranchSelection.Visible = true;
                    this.iBranchSelection.Visibility = DevExpress.XtraBars.BarItemVisibility.Always;
                }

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
            this.tscrnAccountDialog1.TotalDebitAmount = Convert.ToDecimal(this.xctlAccountDetails1.colDebit.SummaryItem.SummaryValue);
            this.tscrnAccountDialog1.TotalCreditAmount = Convert.ToDecimal(this.xctlAccountDetails1.colCredit.SummaryItem.SummaryValue);
        }

        public bool SaveVoucher(bool IsValidate = false, bool noPrompt = false)
        {
            bool retVal = true;

            if (!noPrompt)
            {

                // Attempt to save the object
                if (MessageBox.Show("About to SAVE " + (IsValidate ? " and VALIDATE " : "") + this.xctlVoucherHeader1.DocCode, "Save " + this.xctlVoucherHeader1.DocCode, MessageBoxButtons.OKCancel) == System.Windows.Forms.DialogResult.OK)
                {
                    // Number of retries
                    int maxRetries = 3;

                    // Retry loop
                    int attempt = 0;
                    for (attempt = 1; attempt <= maxRetries; attempt++)
                    {
                        //try
                        //{
                        Session session = null;
                        if (Enterprise.Controls.Globals.DataSessions.SessionCloud != null)
                            session = Enterprise.Controls.Globals.DataSessions.SessionCloud;
                        else
                            session = new Session();

                        this.ShowWaitForm();
                        this.SetWaitFormDescription("Saving " + this.xctlVoucherHeader1.DocCode + " ....");

                        string semaphoreMsg = string.Empty;

                        bool isFree = true; // false;

                        while (!isFree)
                        {
                            semaphoreMsg =Enterprise.Controls.Globals.AcquireSemaphore(semaphoreID: 1, description:" save voucher entry transaction ", ip_address: Enterprise.Controls.Globals.System_IP_Address, mac_address: Enterprise.Controls.Globals.System_MAC_Address, session: session);
                           
                            if (semaphoreMsg == string.Empty)
                                isFree = true;
                            else
                                MessageBox.Show(semaphoreMsg);
                        }

                        if (semaphoreMsg == string.Empty)
                        {
                            Enterprise.Controls.Globals.DefaultDatabaseConnectionProvider.ExplicitBeginTransaction();
                            Enterprise.Controls.Globals.ExplicitTransactionIsInProgress = true;
                            try
                            {
                                this.xctlVoucherHeader1.Tag = this.Tag;
                                this.xctlAccountDetails1.Tag = this.Tag;
                                this.xctlVoucherHeader1.GetActiveBranchCompanyAccountingSetup();
                                VoucherHeader voucherHeader = null;
                                if (this.xctlVoucherHeader1.VoucherHeader == null)
                                    this.xctlVoucherHeader1.VoucherHeader = this.xctlVoucherHeader1.Save(actionTaken: this.xctlVoucherHeader1.DocCode + " Entry", isValidated: IsValidate, session: session);
                                else
                                {
                                    // voucherHeader = this.xctlVoucherHeader1.VoucherHeader as VoucherHeader;
                                    this.xctlVoucherHeader1.VoucherHeader = this.xctlVoucherHeader1.Save(VoucherHeader: this.xctlVoucherHeader1.VoucherHeader, actionTaken: this.xctlVoucherHeader1.DocCode + "Edit " + xctlVoucherHeader1.VoucherHeader.VoucherNumber, isValidated: IsValidate, session: session);
                                }

                                var reportData = new McREAD.Interfaces.ReportData();
                                reportData.Parameters = new System.Collections.Generic.Dictionary<string, object>();
            
                                reportData.Parameters.Add("VoucherHeader", this.xctlVoucherHeader1.VoucherHeader);

                                this.xctlAccountDetails1.saveVoucherDetail(reportData.Parameters);
                                  


                               // this.xctlAccountDetails1.saveVoucherDetail(this.xctlVoucherHeader1.VoucherHeader, this.xctlVoucherHeader1.JournalHeader, session: session);
                                if (xctlCVFooter1.BankId > 0 && this.xctlAccountDetails1.IsCheckIssuanceActivated || (this.xctlCVFooter1.IsEditMode && this.xctlVoucherHeader1.DocCode == DocumentTypeCodes.CheckVoucherDocumentCode))
                                {
                                    //  this.xctlCVFooter1.VoucherDetailIdCheck = new CheckRegister();
                                    this.xctlCVFooter1.Check = CheckRegister.GetByVoucherId(this.xctlVoucherHeader1.VoucherHeader.VoucherId, session: session);
                                    this.xctlCVFooter1.SaveCheckPayment(this.xctlVoucherHeader1.VoucherHeader, this.xctlCVFooter1.Check, session: session);
                                    RaiseOnCheckSavedEvent();
                                }

                                ////if (this.xctlAccountDetails1.IsCashIssuanceActivated)
                                {
                                    var cash = CashMovementRegister.GetByVoucherId(this.xctlVoucherHeader1.VoucherHeader.VoucherId);

                                    foreach (CashMovementRegister ca in cash)
                                        if (ca.CreditAmount > 0)
                                        {
                                            if (this.xctlCVFooter1.Payee != null)
                                                if (this.xctlCVFooter1.Payee != this.xctlVoucherHeader1.VoucherHeader.Name.Trim())
                                                {
                                                    ca.Payee = this.xctlCVFooter1.Payee;
                                                }
                                            if (this.xctlCVFooter1.textEditCheckNo.EditValue != null)
                                                ca.CheckNumber = this.xctlCVFooter1.textEditCheckNo.EditValue.ToString();
                                            ca.CashMovementDate = Convert.ToDateTime(this.xctlCVFooter1.dateEditCheckDate.EditValue);
                                            ca.Save();
                                            ca.Reload();
                                        }
                                }

                                if (this.xctlVoucherHeader1.DocCode == "JV")
                                {
                                    if (this.xctlVoucherHeader1.ReferenceVoucherHeader != null)
                                    {
                                        //Save JVLiquadation
                                        var jvLiquidation = new JV_Liquidation(session);
                                        jvLiquidation.ReferenceDocumentId = this.xctlVoucherHeader1.ReferenceVoucherHeader.DocumentId;
                                        jvLiquidation.ReferenceServiceDocumentId = this.xctlVoucherHeader1.VoucherHeader.DocumentId;
                                        jvLiquidation.Mother_VoucherId = this.xctlVoucherHeader1.ReferenceVoucherHeader.VoucherId; //supplier advance voucher
                                        jvLiquidation.Liquidation_VoucherId = this.xctlVoucherHeader1.VoucherHeader.VoucherId; //liquidation voucher
                                        jvLiquidation.Save();
                                        jvLiquidation.Reload();
                                    }
                                }


                                if (IsValidate)
                                {
                                    // UpdateSubsidiaryLedgers(voucherId, Enterprise.Controls.Globals.LoggedPersonnel);

                                    UpdateSubsidiaryLedgers(this.xctlVoucherHeader1.VoucherHeader.VoucherId, Enterprise.Controls.Globals.LoggedPersonnel);
                                    this.xctlVoucherHeader1.VoucherHeader.Reload();
                                    this.xctlVoucherHeader1.VoucherHeader.UpdateStatus(Types.Enum.DocumentStatusActionTaken.Validated);


                                }
                                // session.CommitChanges();


                                if (xDlgDocumentAttachment != null)
                                    if (xDlgDocumentAttachment.DocumentAttacmentFileDetails != null)
                                    {
                                        if (xDlgDocumentAttachment.DocumentId == 0)
                                            xDlgDocumentAttachment.DocumentId = this.xctlVoucherHeader1.VoucherHeader.DocumentId;
                                        xDlgDocumentAttachment.SaveAttachments(session);
                                    }


                                Enterprise.Controls.Globals.DefaultDatabaseConnectionProvider.ExplicitCommitTransaction();
                                Enterprise.Controls.Globals.ExplicitTransactionIsInProgress = false;
                                //   this.CloseWaitForm();

                                retVal = true;

                                Semaphore.ReleaseSemaphore(semaphoreID: 1, session: session);

                                RaiseOnVoucherSavedEvent();
                                break;

                            }
                            catch (SqlException ex) when (McREAD.Utilities.Database.CFunctions.IsTimeoutException(ex) && attempt < maxRetries)
                            {
                                retVal = false;

                                Enterprise.Controls.Globals.DefaultDatabaseConnectionProvider.ExplicitRollbackTransaction();
                                Enterprise.Controls.Globals.ExplicitTransactionIsInProgress = false;
                                Enterprise.Controls.Globals.LogError(ex);

                                Semaphore.ReleaseSemaphore(semaphoreID: 1, session: session);


                                // Log the timeout exception or take appropriate action
                                // Console.WriteLine($"Attempt {attempt}: Timeout Exception. Retrying...");

                                if (MessageBox.Show($"Attempt {attempt}: Timeout Exception. Retry Operation?", "Save Operation", MessageBoxButtons.OKCancel) == DialogResult.Cancel)
                                {
                                    break;
                                }

                                // Optional: You can introduce a delay before retrying (e.g., exponential backoff)
                                // Thread.Sleep(1000 * attempt);

                            }
                            catch (Exception err)
                            {
                                retVal = false;

                                Enterprise.Controls.Globals.DefaultDatabaseConnectionProvider.ExplicitRollbackTransaction();
                                Enterprise.Controls.Globals.ExplicitTransactionIsInProgress = false;
                                Enterprise.Controls.Globals.LogError(err);

                                Semaphore.ReleaseSemaphore(semaphoreID: 1, session: session);

                                MessageBox.Show("TRANSACTION ABORTED: " + err.Message);

                            }
                            finally
                            {

                                Semaphore.ReleaseSemaphore(semaphoreID: 1, session: session);

                                this.CloseWaitForm();
                            }
                    

                            // If the save is successful, break out of the loop
                            break;
                            //}

                            //catch (Exception ex)
                            //{
                            //    // Handle other exceptions here
                            //    Console.WriteLine($"Error: {ex.Message}");
                            //    break; // Exit the loop for non-retryable exceptions
                            //}
                        }
                      
                        else
                            MessageBox.Show(semaphoreMsg);

                        // }
                    }

                }
            }
            else
            {
                this.ShowWaitForm();
                this.SetWaitFormDescription("Saving " + this.xctlVoucherHeader1.DocCode + " ....");
                Enterprise.Controls.Globals.DefaultDatabaseConnectionProvider.ExplicitBeginTransaction();
                Enterprise.Controls.Globals.ExplicitTransactionIsInProgress = true;
                try
                {

                    this.xctlVoucherHeader1.Tag = this.Tag;
                    this.xctlAccountDetails1.Tag = this.Tag;
                    this.xctlVoucherHeader1.GetActiveBranchCompanyAccountingSetup();
                    // VoucherHeader voucherHeader = null;
                    if (this.xctlVoucherHeader1.VoucherHeader == null)
                        this.xctlVoucherHeader1.VoucherHeader = this.xctlVoucherHeader1.Save(this.xctlVoucherHeader1.DocCode + " Entry", IsValidate);
                    else
                    {
                        // voucherHeader = this.xctlVoucherHeader1.VoucherHeader as VoucherHeader;
                        this.xctlVoucherHeader1.VoucherHeader = this.xctlVoucherHeader1.Save(this.xctlVoucherHeader1.VoucherHeader, "Edit " + xctlVoucherHeader1.VoucherHeader.VoucherNumber, false);
                    }
                    this.xctlAccountDetails1.saveVoucherDetail(this.xctlVoucherHeader1.VoucherHeader, this.xctlVoucherHeader1.JournalHeader);
                    if (xctlCVFooter1.BankId > 0 && this.xctlAccountDetails1.IsCheckIssuanceActivated)
                    {
                        this.xctlCVFooter1.Check = CheckRegister.GetByVoucherId(this.xctlVoucherHeader1.VoucherHeader.VoucherId);
                        this.xctlCVFooter1.SaveCheckPayment(this.xctlVoucherHeader1.VoucherHeader, this.xctlCVFooter1.Check);
                        RaiseOnCheckSavedEvent();
                    }
                    if (this.xctlAccountDetails1.IsCashIssuanceActivated)
                    {
                        var cash = CashMovementRegister.GetByVoucherId(this.xctlVoucherHeader1.VoucherHeader.VoucherId);
                        foreach (CashMovementRegister ca in cash)
                            if (ca.CreditAmount > 0)
                            {
                                if (this.xctlCVFooter1.Payee != this.xctlVoucherHeader1.VoucherHeader.Name.Trim())
                                {
                                    ca.Payee = this.xctlCVFooter1.Payee;
                                    ca.Save();
                                }
                            }
                    }

                    if (IsValidate)
                    {
                        UpdateSubsidiaryLedgers(this.xctlVoucherHeader1.VoucherHeader.VoucherId, Enterprise.Controls.Globals.LoggedPersonnel);
                        this.xctlVoucherHeader1.VoucherHeader.Reload();
                    }
                    Enterprise.Controls.Globals.DefaultDatabaseConnectionProvider.ExplicitCommitTransaction();
                    Enterprise.Controls.Globals.ExplicitTransactionIsInProgress = false;

                    // this.CloseWaitForm();

                    retVal = true;

                    RaiseOnVoucherSavedEvent();
                }
                catch (Exception err)
                {
                    retVal = false;

                    Enterprise.Controls.Globals.DefaultDatabaseConnectionProvider.ExplicitRollbackTransaction();
                    Enterprise.Controls.Globals.ExplicitTransactionIsInProgress = false;
                    Enterprise.Controls.Globals.LogError(err);

                    MessageBox.Show(err.Message);
                }
                finally
                {
                    this.CloseWaitForm();
                }
                // return this.xctlVoucherHeader1.VoucherHeader.VoucherId;
            }

            return retVal;
        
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
            if (this.xctlAccountDetails1.bank.AccountType == "CHECKING") // && (this.xctlVoucherHeader1.DocCode == Enterprise.Controls.DocumentTypeCodes.CheckVoucherDocumentCode || this.xctlVoucherHeader1.DocCode == "FT"))
            {
                this.splitContainerControlAccountDetails.PanelVisibility = DevExpress.XtraEditors.SplitPanelVisibility.Both;
                if (this.xctlVoucherHeader1.VoucherHeader != null)
                {
                    if (this.xctlAccountDetails1.DocCode == Enterprise.Controls.DocumentTypeCodes.CheckVoucherDocumentCode)
                    {
                        CheckRegister check = CheckRegister.GetByVoucherId(this.xctlVoucherHeader1.VoucherHeader.VoucherId);
                        if (check != null)
                        {
                            this.xctlCVFooter1.Bank = this.xctlAccountDetails1.bank;
                            this.xctlCVFooter1.CheckAmount = check == null ? this.xctlAccountDetails1.CheckAmount : (check.CheckAmount != this.xctlAccountDetails1.CheckAmount ? this.xctlAccountDetails1.CheckAmount: check.CheckAmount)  ;
                            this.xctlCVFooter1.Payee = check == null ? this.xctlVoucherHeader1.VoucherHeaderName : check.Payee;
                            this.xctlCVFooter1.CheckNo = check.CheckNumber;// this.xctlCVFooter1.Bank.LastCheckNumber;
                            this.xctlCVFooter1.CheckDate = check.CheckDate;
                            this.xctlCVFooter1.BankId = check == null ? this.xctlCVFooter1.Bank.BankId : check.BankId;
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
                        XPCollection check = CashMovementRegister.GetByVoucherId(this.xctlVoucherHeader1.VoucherHeader.VoucherId);
                        if (this.xctlAccountDetails1.DocCode == Enterprise.Controls.DocumentTypeCodes.FundTransferDocumentCode)
                        {
                            this.xctlCVFooter1.Enabled = true;
                            this.xctlCVFooter1.CheckNo = string.Empty;
                            this.xctlCVFooter1.layoutControlItemPayee.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Always;
                            this.xctlCVFooter1.layoutControlItemBankCode.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Always;
                            this.xctlCVFooter1.layoutControlItemBank.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Always;
                            this.xctlCVFooter1.layoutControlItemDate.Text = "Fund Transfer Date";
                            this.xctlCVFooter1.layoutControlItemBank.Text = "Paying Bank";
                            //                this.xctlCVFooter1.lay.layoutControlItemBank.Text = "Destination Bank";          this.xctlCVFooter1.layoutControlItemDate.Text = "Deposit Date";
                            this.xctlCVFooter1.layoutControlItemNumber.Text = "Reference Transaction Number";
                            this.xctlCVFooter1.layoutControlItemAmount.Text = " Transfer Amount";
                        }

                    }
                    this.xctlCVFooter1.Display();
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

                if (this.xctlAccountDetails1.DocCode == Enterprise.Controls.DocumentTypeCodes.FundTransferDocumentCode)
                {
                    this.xctlCVFooter1.Enabled = true;
                    this.xctlCVFooter1.CheckNo = string.Empty;
                    this.xctlCVFooter1.layoutControlItemPayee.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Always;
                    //this.xctlCVFooter1.layoutControlItemBankCode.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Always;
                    this.xctlCVFooter1.layoutControlItemBank.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Always;
                    this.xctlCVFooter1.layoutControlItemDate.Text = "Fund Transfer Date";
                    this.xctlCVFooter1.layoutControlItemBank.Text = "Paying Bank";
                    //                this.xctlCVFooter1.lay.layoutControlItemBank.Text = "Destination Bank";          this.xctlCVFooter1.layoutControlItemDate.Text = "Deposit Date";
                    this.xctlCVFooter1.layoutControlItemNumber.Text = "Reference Transaction Number";
                    this.xctlCVFooter1.layoutControlItemAmount.Text = " Transfer Amount";
                }


                this.xctlCVFooter1.Display();
            }
            else
            // if (this.xctlAccountDetails1.bank.AccountType == "CHECKING") // && (this.xctlVoucherHeader1.DocCode == Enterprise.Controls.DocumentTypeCodes.CheckVoucherDocumentCode || this.xctlVoucherHeader1.DocCode == "FT"))
            {
                this.splitContainerControlAccountDetails.PanelVisibility = DevExpress.XtraEditors.SplitPanelVisibility.Both;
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
                   // this.xctlCVFooter1.CheckNo = this.xctlCVFooter1.Bank.LastCheckNumber.GetStringPart() + (this.xctlCVFooter1.Bank.LastCheckNumber.GetNumberPart() + 1).ToString().PadLeft(this.xctlCVFooter1.Bank.NumberOfCheckDigits - this.xctlCVFooter1.Bank.LastCheckNumber.GetStringPart().Length, '0');
                    this.xctlCVFooter1.CheckDate = this.xctlVoucherHeader1.TransactionDate;
                    this.xctlCVFooter1.BankId = this.xctlCVFooter1.Bank.BankId;
                }

                if (this.xctlAccountDetails1.DocCode == Enterprise.Controls.DocumentTypeCodes.FundTransferDocumentCode)
                {
                    this.xctlCVFooter1.Enabled = true;
                   // this.xctlCVFooter1.CheckNo = this.xctlCVFooter1.Bank.LastCheckNumber.GetStringPart() + (this.xctlCVFooter1.Bank.LastCheckNumber.GetNumberPart() + 1).ToString().PadLeft(this.xctlCVFooter1.Bank.NumberOfCheckDigits - this.xctlCVFooter1.Bank.LastCheckNumber.GetStringPart().Length, '0');

                    this.xctlCVFooter1.layoutControlItemPayee.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Always;
                    this.xctlCVFooter1.layoutControlItemBankCode.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Never;
                    this.xctlCVFooter1.layoutControlItemBank.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Always;
                    this.xctlCVFooter1.layoutControlItemDate.Text = "Fund Transfer Date";
                    this.xctlCVFooter1.layoutControlItemBank.Text = "Paying Bank";
                    //                this.xctlCVFooter1.lay.layoutControlItemBank.Text = "Destination Bank";          this.xctlCVFooter1.layoutControlItemDate.Text = "Deposit Date";
                    this.xctlCVFooter1.layoutControlItemNumber.Text = "Reference Transaction Number";
                    this.xctlCVFooter1.layoutControlItemAmount.Text = " Transfer Amount";
                }


                this.xctlCVFooter1.Display();
            }


        }

        private void xctlAccountDetails21_OnCheckIssuanceDisabledEvent(object sender, EventArgs e)
        {
            // this.layoutControlGroupCVFooter.Expanded = false;
            this.splitContainerControl2.PanelVisibility = DevExpress.XtraEditors.SplitPanelVisibility.Panel1;
        }


        private void xctlAccountDetails21_OnCashIssuanceEnabledEvent(object sender, EventArgs e)
        {
            //this.layoutControlGroupCVFooter.Expanded = true;
            //if (this.xctlAccountDetails1.bank.AccountType == "CHECKING") // && (this.xctlVoucherHeader1.DocCode == Enterprise.Controls.DocumentTypeCodes.CheckVoucherDocumentCode || this.xctlVoucherHeader1.DocCode == "FT"))
            //{
            //    this.splitContainerControlAccountDetails.PanelVisibility = DevExpress.XtraEditors.SplitPanelVisibility.Both;
            //    if (this.xctlVoucherHeader1.VoucherHeader != null)
            //    {
            //        if (this.xctlAccountDetails1.DocCode == Enterprise.Controls.DocumentTypeCodes.CheckVoucherDocumentCode)
            //        {
            //            CheckRegister check = CheckRegister.GetByVoucherId(this.xctlVoucherHeader1.VoucherHeader.VoucherId);
            //            if (check != null)
            //            {
            //                this.xctlCVFooter1.Bank = this.xctlAccountDetails1.bank;
            //                this.xctlCVFooter1.CheckAmount = check == null ? this.xctlAccountDetails1.CheckAmount : check.CheckAmount;
            //                this.xctlCVFooter1.Payee = check == null ? this.xctlVoucherHeader1.VoucherHeaderName : check.Payee;
            //                this.xctlCVFooter1.CheckNo = check.CheckNumber;// this.xctlCVFooter1.Bank.LastCheckNumber;
            //                this.xctlCVFooter1.CheckDate = check.CheckDate;
            //                this.xctlCVFooter1.BankId = check == null ? this.xctlCVFooter1.Bank.BankId : check.BankId;
            //            }
            //            else
            //            {
            //                this.xctlCVFooter1.Bank = this.xctlAccountDetails1.bank;
            //                this.xctlCVFooter1.CheckAmount = this.xctlAccountDetails1.CheckAmount;
            //                this.xctlCVFooter1.Payee = this.xctlVoucherHeader1.VoucherHeaderName;
            //                this.xctlCVFooter1.CheckNo = "";// this.xctlCVFooter1.Bank.LastCheckNumber;
            //                this.xctlCVFooter1.CheckDate = this.xctlVoucherHeader1.TransactionDate;
            //                this.xctlCVFooter1.BankId = this.xctlCVFooter1.Bank.BankId;
            //            }
            //        }
            //        else
            //        {
            //            XPCollection check = CashMovementRegister.GetByVoucherId(this.xctlVoucherHeader1.VoucherHeader.VoucherId);
            //            if (this.xctlAccountDetails1.DocCode == Enterprise.Controls.DocumentTypeCodes.FundTransferDocumentCode)
            //            {
            //                this.xctlCVFooter1.Enabled = true;
            //                this.xctlCVFooter1.CheckNo = string.Empty;
            //                this.xctlCVFooter1.layoutControlItemPayee.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Always;
            //                this.xctlCVFooter1.layoutControlItemBankCode.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Always;
            //                this.xctlCVFooter1.layoutControlItemBank.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Always;
            //                this.xctlCVFooter1.layoutControlItemDate.Text = "Fund Transfer Date";
            //                this.xctlCVFooter1.layoutControlItemBank.Text = "Paying Bank";
            //                //                this.xctlCVFooter1.lay.layoutControlItemBank.Text = "Destination Bank";          this.xctlCVFooter1.layoutControlItemDate.Text = "Deposit Date";
            //                this.xctlCVFooter1.layoutControlItemNumber.Text = "Reference Transaction Number";
            //                this.xctlCVFooter1.layoutControlItemAmount.Text = " Transfer Amount";
            //            }

            //        }

            //    }
            //    else
            //    {
            //        this.xctlCVFooter1.Bank = this.xctlAccountDetails1.bank;
            //        this.xctlCVFooter1.CheckAmount = this.xctlAccountDetails1.CheckAmount;
            //        this.xctlCVFooter1.Payee = this.xctlVoucherHeader1.VoucherHeaderName;
            //        this.xctlCVFooter1.CheckNo = this.xctlCVFooter1.Bank.LastCheckNumber.GetStringPart() + (this.xctlCVFooter1.Bank.LastCheckNumber.GetNumberPart() + 1).ToString().PadLeft(this.xctlCVFooter1.Bank.NumberOfCheckDigits - this.xctlCVFooter1.Bank.LastCheckNumber.GetStringPart().Length, '0');
            //        this.xctlCVFooter1.CheckDate = this.xctlVoucherHeader1.TransactionDate;
            //        this.xctlCVFooter1.BankId = this.xctlCVFooter1.Bank.BankId;
            //    }

            //    if (this.xctlAccountDetails1.DocCode == Enterprise.Controls.DocumentTypeCodes.FundTransferDocumentCode)
            //    {
            //        this.xctlCVFooter1.Enabled = true;
            //        this.xctlCVFooter1.CheckNo = string.Empty;
            //        this.xctlCVFooter1.layoutControlItemPayee.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Always;
            //        //this.xctlCVFooter1.layoutControlItemBankCode.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Always;
            //        this.xctlCVFooter1.layoutControlItemBank.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Always;
            //        this.xctlCVFooter1.layoutControlItemDate.Text = "Fund Transfer Date";
            //        this.xctlCVFooter1.layoutControlItemBank.Text = "Paying Bank";
            //        //                this.xctlCVFooter1.lay.layoutControlItemBank.Text = "Destination Bank";          this.xctlCVFooter1.layoutControlItemDate.Text = "Deposit Date";
            //        this.xctlCVFooter1.layoutControlItemNumber.Text = "Reference Transaction Number";
            //        this.xctlCVFooter1.layoutControlItemAmount.Text = " Transfer Amount";
            //    }


            //    this.xctlCVFooter1.Display();
            //}
            //else
            // if (this.xctlAccountDetails1.bank.AccountType == "CHECKING") // && (this.xctlVoucherHeader1.DocCode == Enterprise.Controls.DocumentTypeCodes.CheckVoucherDocumentCode || this.xctlVoucherHeader1.DocCode == "FT"))
            {
                this.splitContainerControlAccountDetails.PanelVisibility = DevExpress.XtraEditors.SplitPanelVisibility.Both;
                if (this.xctlVoucherHeader1.VoucherHeader != null)
                {
                    XPCollection check = CashMovementRegister.GetByVoucherId(this.xctlVoucherHeader1.VoucherHeader.VoucherId);
                    if (check.Count > 0)                   
                    {
                        foreach (CashMovementRegister cashMovement in check)
                        {
                            if (cashMovement.CreditAmount > 0)
                            {
                                this.xctlCVFooter1.Bank = this.xctlAccountDetails1.bank;
                                this.xctlCVFooter1.CheckAmount = this.xctlAccountDetails1.CashAmount;
                                this.xctlCVFooter1.Payee = this.xctlVoucherHeader1.VoucherHeaderName;
                                this.xctlCVFooter1.CheckNo = cashMovement.CheckNumber;// this.xctlCVFooter1.Bank.LastCheckNumber;
                                this.xctlCVFooter1.CheckDate = cashMovement.CashMovementDate;
                                if (this.xctlCVFooter1.Bank != null)
                                    this.xctlCVFooter1.BankId = this.xctlCVFooter1.Bank.BankId;
                            }
                        }
                    }
                    else
                    {
                        this.xctlCVFooter1.Bank = this.xctlAccountDetails1.bank;
                        this.xctlCVFooter1.CheckAmount = this.xctlAccountDetails1.CashAmount;
                        this.xctlCVFooter1.Payee = this.xctlVoucherHeader1.VoucherHeaderName;
                        this.xctlCVFooter1.CheckNo = "";// this.xctlCVFooter1.Bank.LastCheckNumber;
                        this.xctlCVFooter1.CheckDate = this.xctlVoucherHeader1.TransactionDate;
                        this.xctlCVFooter1.BankId = this.xctlCVFooter1.Bank.BankId;
                    }

                }
                else
                {
                    //this.xctlCVFooter1.Bank = this.xctlAccountDetails1.bank;
                    this.xctlCVFooter1.CheckAmount = this.xctlAccountDetails1.CashAmount;
                    this.xctlCVFooter1.Payee = this.xctlVoucherHeader1.VoucherHeaderName;
                    // this.xctlCVFooter1.CheckNo = this.xctlCVFooter1.Bank.LastCheckNumber.GetStringPart() + (this.xctlCVFooter1.Bank.LastCheckNumber.GetNumberPart() + 1).ToString().PadLeft(this.xctlCVFooter1.Bank.NumberOfCheckDigits - this.xctlCVFooter1.Bank.LastCheckNumber.GetStringPart().Length, '0');
                    this.xctlCVFooter1.CheckDate = this.xctlVoucherHeader1.TransactionDate;
                    //this.xctlCVFooter1.BankId = this.xctlCVFooter1.Bank.BankId;
                }
                if (this.xctlAccountDetails1.DocCode == Enterprise.Controls.DocumentTypeCodes.FundTransferDocumentCode)
                {
                    this.xctlCVFooter1.Enabled = true;
                    // this.xctlCVFooter1.CheckNo = this.xctlCVFooter1.Bank.LastCheckNumber.GetStringPart() + (this.xctlCVFooter1.Bank.LastCheckNumber.GetNumberPart() + 1).ToString().PadLeft(this.xctlCVFooter1.Bank.NumberOfCheckDigits - this.xctlCVFooter1.Bank.LastCheckNumber.GetStringPart().Length, '0');

                    this.xctlCVFooter1.layoutControlItemPayee.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Always;
                    this.xctlCVFooter1.layoutControlItemBankCode.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Never;
                    this.xctlCVFooter1.layoutControlItemBank.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Always;
                    this.xctlCVFooter1.layoutControlItemDate.Text = "Fund Transfer Date";
                    this.xctlCVFooter1.layoutControlItemBank.Text = "Paying Bank";
                    //                this.xctlCVFooter1.lay.layoutControlItemBank.Text = "Destination Bank";          this.xctlCVFooter1.layoutControlItemDate.Text = "Deposit Date";
                    this.xctlCVFooter1.layoutControlItemNumber.Text = "Reference Transaction Number";
                    this.xctlCVFooter1.layoutControlItemAmount.Text = " Transfer Amount";
                }
                if (this.xctlAccountDetails1.DocCode == Enterprise.Controls.DocumentTypeCodes.CashVoucherDocumentCode || this.xctlAccountDetails1.DocCode == Enterprise.Controls.DocumentTypeCodes.PettyCashVoucherDocumentCode)
                {
                    this.xctlCVFooter1.Enabled = true;
                    // this.xctlCVFooter1.CheckNo = this.xctlCVFooter1.Bank.LastCheckNumber.GetStringPart() + (this.xctlCVFooter1.Bank.LastCheckNumber.GetNumberPart() + 1).ToString().PadLeft(this.xctlCVFooter1.Bank.NumberOfCheckDigits - this.xctlCVFooter1.Bank.LastCheckNumber.GetStringPart().Length, '0');

                    this.xctlCVFooter1.layoutControlItemPayee.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Always;
                    this.xctlCVFooter1.layoutControlItemBankCode.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Never;
                    this.xctlCVFooter1.layoutControlItemBank.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Always;
                    this.xctlCVFooter1.layoutControlItemDate.Text = "Release Date";
                    this.xctlCVFooter1.layoutControlItemBank.Text = "Paying Bank";
                    //                this.xctlCVFooter1.lay.layoutControlItemBank.Text = "Destination Bank";          this.xctlCVFooter1.layoutControlItemDate.Text = "Deposit Date";
                    this.xctlCVFooter1.layoutControlItemNumber.Text = "Reference";
                    this.xctlCVFooter1.layoutControlItemAmount.Text = "Amount";
                }

                this.xctlCVFooter1.Display();
            }


        }

        private void xctlAccountDetails21_OnCashIssuanceDisabledEvent(object sender, EventArgs e)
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
                this.managersViewTableAdapter.Connection = Globals.DefaultSqlConnection;
                this.managersViewTableAdapter.Fill(this.enterpriseDataset1.ManagersView);
                // TODO: This line of code loads data into the 'enterpriseDataset1.CashReceiptDetail' table. You can move, or remove it, as needed.
                // this.cashReceiptDetailTableAdapter.Fill(this.enterpriseDataset1.CashReceiptDetail);
                // TODO: This line of code loads data into the 'enterpriseDataset1.CashReceipt' table. You can move, or remove it, as needed.
                // this.cashReceiptTableAdapter.Fill(this.enterpriseDataset1.CashReceipt);
                // TODO: This line of code loads data into the 'enterpriseDataset1.CashReceiptView' table. You can move, or remove it, as needed.
                //  this.cashReceiptViewTableAdapter.Fill(this.enterpriseDataset1.CashReceiptView);
                this.splitContainerControlAccountDetails.PanelVisibility = DevExpress.XtraEditors.SplitPanelVisibility.Panel1;
                this.xctlVoucherHeader1.Tag = Enterprise.Controls.Globals.LoggedPersonnel;
                this.xctlAccountDetails1.Tag = Enterprise.Controls.Globals.LoggedPersonnel;
                this.tscrnAccountDialog1.LoadRef(this.tscrnAccountDialog1.InstanceName);

                if (this.xctlAccountDetails1.DocCode == Enterprise.Controls.DocumentTypeCodes.FundTransferDocumentCode)
                    this.xctlAccountDetails1.IsFundTransfer = true;
                //this.xctlVoucherHeader1.SetDefaultNameClass("Supplier");
                // this.xctlVoucherHeader1.RestoreLayout(this.Name.ToString());
                this.PersonnelApprovalRestriction = PersonnelApprovalRestriction.GetByPersonnelIdDocCodeBranchId(Enterprise.Controls.Globals.LoggedPersonnel.PersonnelId, this.xctlVoucherHeader1.DocCode, this.xctlVoucherHeader1.BranchId == null ? Enterprise.Controls.Globals.DefaultBranch.BranchId : (int)this.xctlVoucherHeader1.BranchId);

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

        public static void PersonnelSelectedEventHandler(ref xctlVoucherHeader xctlVoucherHeader1, ref xctlAccountDetails xctlAccountDetails1, Session session = null, string strWhere = null)
        {
            if (session == null)
                session = new Session();

            AccountsReceivableNonTrade ARNonTrade = new AccountsReceivableNonTrade(session);
            XPCollection pendingARNTs = null;
            if ( strWhere ==null)
              pendingARNTs = ARNonTrade.GetUnPaidReceivablesByPersonnelId(Convert.ToInt32(xctlVoucherHeader1.PersonnelId), session);
            else
              pendingARNTs = ARNonTrade.GetUnPaidReceivablesByPersonnelId(Convert.ToInt32(xctlVoucherHeader1.PersonnelId), session: session, strWhere:strWhere);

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
        */

        public static void PersonnelSelectedEventHandler(ref xctlVoucherHeader2 xctlVoucherHeader1, ref xctlAccountDetails xctlAccountDetails1, Session session = null, string strWhere = null)
        {
            if (session == null)
                session = new Session();

            AccountsReceivableNonTrade ARNonTrade = new AccountsReceivableNonTrade(session);
            XPCollection pendingARNTs = null;
            if ( strWhere==null)
             pendingARNTs = ARNonTrade.GetUnPaidReceivablesByPersonnelId(Convert.ToInt32(xctlVoucherHeader1.PersonnelId), session);
            else
             pendingARNTs = ARNonTrade.GetUnPaidReceivablesByPersonnelId(Convert.ToInt32(xctlVoucherHeader1.PersonnelId), session: session, strWhere : strWhere);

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

        public static void ContactSelectedEventHandler(ref xctlVoucherHeader xctlVoucherHeader1, ref xctlAccountDetails xctlAccountDetails1, Session session = null, string strWhere = null)
        {
            if (session == null)
                session = new Session();

            AccountsPayableNonTrade ARNonTrade = new AccountsPayableNonTrade(session);
            XPCollection pendingARNTs = null;
            if (strWhere == null)
             pendingARNTs = ARNonTrade.GetUnPaidPayablesByContactId(Convert.ToInt32(xctlVoucherHeader1.ContactId), session);
            else
             pendingARNTs = ARNonTrade.GetUnPaidPayablesByContactId(Convert.ToInt32(xctlVoucherHeader1.ContactId), session: session, strWhere: strWhere);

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


        public static void ContactSelectedEventHandler(ref xctlVoucherHeader2 xctlVoucherHeader1, ref xctlAccountDetails xctlAccountDetails1, Session session = null, string strWhere = null)
        {
            if (session == null)
                session = new Session();


            AccountsPayableNonTrade ARNonTrade = new AccountsPayableNonTrade(session);
            XPCollection pendingARNTs = null;
            if (strWhere == null)
                pendingARNTs = ARNonTrade.GetUnPaidPayablesByContactId(Convert.ToInt32(xctlVoucherHeader1.ContactId), session);
            else
                pendingARNTs = ARNonTrade.GetUnPaidPayablesByContactId(Convert.ToInt32(xctlVoucherHeader1.ContactId), session: session, strWhere: strWhere);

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
                int actionTakenId = (int) Enterprise.Types.Enum.DocumentStatusActionTaken.Approved;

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


        public static void UpdateSubsidiaryLedgers(int VoucherId, Personnel loggedPersonnel)
        {
            VoucherHeader voucherHeader = new VoucherHeader();
            voucherHeader = voucherHeader.Load(VoucherId);
            if (voucherHeader.IsApproved || voucherHeader.IsCancelled || voucherHeader.IsChecked || voucherHeader.IsValidated)
            {
                using (Enterprise.Controls.xctlAccountDetails xdtls = new Controls.xctlAccountDetails() { Tag = loggedPersonnel })
                {
                    if (voucherHeader.IsCancelled)
                    {
                        xdtls.ReverseEntries(VoucherId);
                        if (voucherHeader.Particulars != null)
                            voucherHeader.Particulars = " **CANCELLED** " + voucherHeader.Particulars.Trim();
                        else
                            voucherHeader.Particulars = " **CANCELLED** ";
                        voucherHeader.Save();
                        voucherHeader.Reload();
                    }
                    else
                        xdtls.LoadEntries(VoucherId);
                    List<Object> returnObjects = xdtls.UpdateSubsidiaryLedgers(ref voucherHeader);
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



        public static bool CancelVoucher(int? documentId = null, int? voucherId = null)
        {
            bool retval = false;
            VoucherHeader voucherHeader = null;
            // if documentId
            if (documentId != null)
                voucherHeader = VoucherHeader.GetByDocumentId(Convert.ToInt32(documentId));
            //if voucvherId
            if (voucherId != null)
                voucherHeader = VoucherHeader.GetByVoucherId(Convert.ToInt32(voucherId));


            if (voucherHeader != null)
            {
                //check first if no previous transactions
                //VoucherHeader voucherHeader = VoucherHeader.GetByDocumentId(Convert.ToInt32(documentId));
                var xpVdtl = VoucherDetail.GetByVoucherId(voucherHeader.VoucherId);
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
                        var arnt = AccountsReceivableNonTrade.GetByAccountsReceivableNonTradeId((int)vdtl.AccountsReceivableNonTradeId);
                        if (arnt.AmountPaid > 0)
                        {
                            IsPaymentsMade = true;
                            paymentAmount = arnt.AmountPaid;
                        }
                    }
                    if (vdtl.AccountsPayableId != null)
                    {
                        isPurhasesTrade = true;
                        var ap = AccountsPayableTrade.GetByAccountsPayableTradeId((int)vdtl.AccountsPayableId);
                        if (ap.AmountPaid > 0)
                        {
                            IsPaymentsMade = true;
                            paymentAmount = ap.AmountPaid;
                        }
                    }
                    if (vdtl.AccountsPayableNonTradeId != null)
                    {
                        var apnt = AccountsPayableNonTrade.GetByAccountsPayableNonTradeId((int)vdtl.AccountsPayableNonTradeId);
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
                    MessageBox.Show(voucherHeader.VoucherNumber + " has payment transaction/s already. Requested Cancel Operation cannot continue.", "Check Payment Dialog", MessageBoxButtons.OK);
                    retval = false;
                }
                else
                {

                    if (MessageBox.Show("About to CANCEL " + Convert.ToString(voucherHeader.VoucherNumber), "CANCEL " + Convert.ToString(voucherHeader.VoucherNumber), MessageBoxButtons.OKCancel) == System.Windows.Forms.DialogResult.OK)
                    {
                        Enterprise.Controls.Globals.DefaultDatabaseConnectionProvider.ExplicitBeginTransaction();
                        Enterprise.Controls.Globals.ExplicitTransactionIsInProgress = true;
                        try
                        {

                            var xxfrm = new McREAD.Utilities.xtraForm();
                            xxfrm.ShowWaitForm();
                            xxfrm.SetWaitFormCaption("Cancelling " + voucherHeader.VoucherNumber + "...");
                            xxfrm.SetWaitFormDescription("Cancelling " + Convert.ToString(voucherHeader.VoucherNumber) + " entry...");

                            //VoucherHead.DisApprove(Enterprise.Controls.Globals.LoggedPersonnel);
                            voucherHeader.CancelEntry(Enterprise.Controls.Globals.LoggedPersonnel);
                            UpdateSubsidiaryLedgers(voucherHeader.VoucherId, Enterprise.Controls.Globals.LoggedPersonnel);
                            voucherHeader.Reload();
                            CancelSpecialSubsidiary(voucherHeader);
                            TransactionLog transLog = new TransactionLog();
                            transLog.GetTransactionLogId(Convert.ToInt32(Enterprise.Controls.Globals.LoggedPersonnel.PersonnelId), DateTime.Now, Convert.ToString(Convert.ToString(voucherHeader.VoucherNumber)) + "  " + Convert.ToString(voucherHeader.Name), "Cancelled " + voucherHeader.VoucherNumber, hostBranch: Enterprise.Controls.Globals.DefaultBranch, MACAddress: Enterprise.Controls.Globals.System_MAC_Address,documentId:voucherHeader.DocumentId);
                            retval = true;
                            xxfrm.CloseWaitForm();
                            Enterprise.Controls.Globals.DefaultDatabaseConnectionProvider.ExplicitCommitTransaction();
                            Enterprise.Controls.Globals.ExplicitTransactionIsInProgress = false;
                            MessageBox.Show("Cancel Operation Completed Succesfully.");
                            xxfrm.Dispose();
                            xxfrm = null;
                        }
                        catch (Exception err)
                        {
                            Enterprise.Controls.Globals.DefaultDatabaseConnectionProvider.ExplicitRollbackTransaction();
                            Enterprise.Controls.Globals.ExplicitTransactionIsInProgress = false;
                            Enterprise.Controls.Globals.LogError(err);

                            MessageBox.Show("TRANSACTION ABORTED: " + err.Message);
                        }
                        // this.enterpriseReportsDataset.VoucherHeaderView.AcceptChanges();

                    }
                }
            }
            return retval;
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
                    ar.IsCancelled = true;
                    ar.Save();
                    ar.Reload();
                }

                if (vdtl.AccountsReceivableNonTradeId != null)
                {
                    var arnt = AccountsReceivableNonTrade.GetByAccountsReceivableNonTradeId((int)vdtl.AccountsReceivableNonTradeId);
                    arnt.IsCancelled = true;
                    arnt.Save();
                    arnt.Reload();
                }
                if (vdtl.AccountsPayableId != null)
                {
                    var ap = AccountsPayableTrade.GetByAccountsPayableTradeId((int)vdtl.AccountsPayableId);
                    ap.IsCancelled = true;
                    ap.Save();
                    ap.Reload();
                }
                if (vdtl.AccountsPayableNonTradeId != null)
                {
                    var ap = AccountsPayableNonTrade.GetByAccountsPayableNonTradeId((int)vdtl.AccountsPayableNonTradeId);
                    ap.IsCancelled = true;
                    ap.Save();
                    ap.Reload();
                }
            }

            xpVdtl.Dispose();
            xpVdtl = null;
        }

        public static void CustomerSelectedEventHandler(ref xctlVoucherHeader xctlVoucherHeader1, ref xctlAccountDetails xctlAccountDetails1, bool IsShowAllAccounts = false, Session session = null, string strWhere =null)
        {
            if (session == null)
                if (XpoDefault.Session == null)
                    session = new Session();
            else
                session = new Session();
            XPCollection pendingARs = null;
            AccountsReceivableTrade ARTrade = new AccountsReceivableTrade(session);
            if ( strWhere == null)
             pendingARs = ARTrade.GetUnPaidReceivablesByCustomerId(Convert.ToInt32(xctlVoucherHeader1.CustomerId), IsShowAllAccounts);
            else
             pendingARs = ARTrade.GetUnPaidReceivablesByCustomerId(Convert.ToInt32(xctlVoucherHeader1.CustomerId), IsShowAllAccounts, strWhere : strWhere);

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

        public static void CustomerSelectedEventHandler(ref xctlVoucherHeader2 xctlVoucherHeader1, ref xctlAccountDetails xctlAccountDetails1, bool IsShowAllAccounts = false, Session session = null, string strWhere = null)
        {
            if (session == null)
                session = new Session();

            AccountsReceivableTrade ARTrade = new AccountsReceivableTrade(session);
            XPCollection pendingARs = null;
            if (strWhere == null)
                pendingARs = ARTrade.GetUnPaidReceivablesByCustomerId(Convert.ToInt32(xctlVoucherHeader1.CustomerId), IsShowAllAccounts);
            else
                pendingARs = ARTrade.GetUnPaidReceivablesByCustomerId(Convert.ToInt32(xctlVoucherHeader1.CustomerId), IsGreaterZeroOnly: IsShowAllAccounts, strWhere: strWhere);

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
                        AccountsReceivableConfig arConfig = null;
                        if (art.AccountsReceivableConfigId > 0)
                            arConfig = AccountsReceivableConfig.GetByAccountsReceivableConfigId(art.AccountsReceivableConfigId);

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
                        AccountsReceivableConfig arConfig = null;
                        if (art.AccountsReceivableConfigId > 0)
                            arConfig = AccountsReceivableConfig.GetByAccountsReceivableConfigId(art.AccountsReceivableConfigId);
                        // arConfig = AccountsReceivableConfig.GetByCreditAccountId(art.AccountId);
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
            if (strWhere == null)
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

        public static void ProviderSelecteEventHandler(ref xctlVoucherHeader2 xctlVoucherHeader1, ref xctlAccountDetails xctlAccountDetails1, bool IsShowAllAccounts = false, Session session = null, string strWhere = null)
        {
            if (session == null)
                session = new Session();

            AccountsPayableTrade APTrade = new AccountsPayableTrade(session);
            ICollection pendingAPs = null;
            if (strWhere == null)
            {
                pendingAPs = APTrade.GetUnPaidByProviderIdAndHostBranchId(Convert.ToInt32(xctlVoucherHeader1.ProviderId), hostBranchId: Enterprise.Controls.Globals.DefaultBranch.BranchId);
                //pendingAPs = APTrade.GetUnPaidPayablesByProviderId(Convert.ToInt32(xctlVoucherHeader1.ProviderId), hostBranchId: Enterprise.Controls.Globals.DefaultBranch.BranchId, session);
            }
            else
            {
                // pendingAPs = APTrade.GetUnPaidPayablesByProviderId(Convert.ToInt32(xctlVoucherHeader1.ProviderId), strWhere: strWhere, session);

                pendingAPs = APTrade.GetUnpaidByProviderIdAndWhereCondition(Convert.ToInt32(xctlVoucherHeader1.ProviderId), strWhere: strWhere);
            }

            if (pendingAPs.Count > 0)
            {
                Provider provider = null;
                provider = Provider.GetByProviderId(Convert.ToInt32(xctlVoucherHeader1.ProviderId), session);
                //this.xctlAccountDetails1;
                foreach (AccountsPayableTrade apt in pendingAPs)
                {
                    AccountsPayableTrade apHeader = new AccountsPayableTrade(session);
                    apHeader = apHeader.Load(apt.AccountsPayableId);
                    var vh = DocumentInfoView.GetByDocumentId(apHeader.DocumentId);
                    string refDoc = "";
                    if (apHeader.Reference != null)
                        refDoc = vh.DocNo + "-" + apHeader.Reference;

                    ChartOfAccount acc = ChartOfAccount.GetByAccountId(apt.AccountId, session);
                    if (apt.AccountsPayableConfigId != null)
                    {
                        AccountsPayableConfig apConfig = AccountsPayableConfig.GetByAccountsPayableConfigId(Convert.ToInt32(apt.AccountsPayableConfigId), session);
                        if (apConfig == null)
                        {
                            if (MessageBox.Show("No A/P Config found for Account:" + acc.AccountName + ". Create A/P config?", "A/P Config Not Found", MessageBoxButtons.OKCancel) == DialogResult.OK)
                            {
                                //  apConfig = Enterprise.Controls.Utils.SetupAPConfig(acc, true);
                            }

                        }
                        if (apConfig != null)
                            xctlAccountDetails1.AddDebitItem(apConfig.CreditAccountId, apt.Balance, provider.ProviderName.Trim() + " - " + apHeader.TransactionDate.ToShortDateString() + " - " + refDoc, accountsPayableId: apt.AccountsPayableId, providerId: Convert.ToInt32(xctlVoucherHeader1.ProviderId), accountsPayableConfigId: apConfig.AccountsPayableConfigId);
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


        public static void MemberSelecteEventHandler(ref xctlVoucherHeader2 xctlVoucherHeader1, ref xctlAccountDetails xctlAccountDetails1, bool IsShowAllAccounts = false, Session session = null, string strWhere=null)
        {
            if (session == null)
                session = new Session();

            AccountsPayableTrade APTrade = new AccountsPayableTrade(session);
            XPCollection pendingAPs = null;

            if (strWhere == null)
             pendingAPs = APTrade.GetUnPaidPayablesByMemberId(Convert.ToInt32(xctlVoucherHeader1.MemberId), hostBranchId: Enterprise.Controls.Globals.DefaultBranch.BranchId, session);
            else
             pendingAPs = APTrade.GetUnPaidPayablesByMemberId(Convert.ToInt32(xctlVoucherHeader1.MemberId), strWhere : strWhere, session);


            
            if (pendingAPs.Count > 0)
            {
                Member member = null;
                member = Member.GetByMemberId(Convert.ToInt32(xctlVoucherHeader1.MemberId), session);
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
                            xctlAccountDetails1.AddDebitItem(apConfig.CreditAccountId, art.Balance, member.MemberName.Trim() + " - " + apHeader.TransactionDate.ToShortDateString() + " - " + refDoc, accountsPayableId: art.AccountsPayableId, memberId: Convert.ToInt32(xctlVoucherHeader1.MemberId), accountsPayableConfigId: apConfig.AccountsPayableConfigId);
                    }
                    apHeader = null;
                }

            }

            AccountsPayableNonTrade APNonTrade = new AccountsPayableNonTrade(session);
            XPCollection pendingAPNTs = APNonTrade.GetUnPaidPayablesByMemberId(Convert.ToInt32(xctlVoucherHeader1.MemberId), IsGreaterZeroOnly: true, session: session);
            if (pendingAPNTs.Count > 0)
            {
                Member member = null;
                member = Member.GetByMemberId(Convert.ToInt32(xctlVoucherHeader1.MemberId), session);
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
                            xctlAccountDetails1.AddDebitItem(apConfig.CreditAccountId, art.Balance, member.MemberName.Trim() + " - " + apHeader.TransactionDate.ToShortDateString() + " - " + refDoc, accountsPayableNonTradeId: art.AccountsPayableNonTradeId, memberId: Convert.ToInt32(xctlVoucherHeader1.MemberId), accountsPayableConfigId: apConfig.AccountsPayableConfigId);
                    }
                    apHeader = null;
                }

            }



        }


        public static void ClientSelecteEventHandler(ref xctlVoucherHeader2 xctlVoucherHeader1, ref xctlAccountDetails xctlAccountDetails1, bool IsShowAllAccounts = false, Session session = null, string strWhere = null)
        {
            if (session == null)
                session = new Session();

            AccountsPayableTrade APTrade = new AccountsPayableTrade(session);
            XPCollection pendingAPs = null;

            if (strWhere == null)
                pendingAPs = APTrade.GetUnPaidPayablesByClientId(Convert.ToInt32(xctlVoucherHeader1.ClientId), hostBranchId: Enterprise.Controls.Globals.DefaultBranch.BranchId, session);
            else
                pendingAPs = APTrade.GetUnPaidPayablesByClientId(Convert.ToInt32(xctlVoucherHeader1.ClientId), strWhere: strWhere, session);



            if (pendingAPs.Count > 0)
            {
                Client member = null;
                member = Client.GetByClientId(Convert.ToInt32(xctlVoucherHeader1.ClientId), session);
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
                            xctlAccountDetails1.AddDebitItem(apConfig.CreditAccountId, art.Balance, member.ClientName.Trim() + " - " + apHeader.TransactionDate.ToShortDateString() + " - " + refDoc, accountsPayableId: art.AccountsPayableId, memberId: Convert.ToInt32(xctlVoucherHeader1.ClientId), accountsPayableConfigId: apConfig.AccountsPayableConfigId);
                    }
                    apHeader = null;
                }

            }

            AccountsPayableNonTrade APNonTrade = new AccountsPayableNonTrade(session);
            XPCollection pendingAPNTs = APNonTrade.GetUnPaidPayablesByClientId(Convert.ToInt32(xctlVoucherHeader1.ClientId), IsGreaterZeroOnly: true, session: session);
            if (pendingAPNTs.Count > 0)
            {
                Client member = null;
                member = Client.GetByClientId(Convert.ToInt32(xctlVoucherHeader1.ClientId), session);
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
                            xctlAccountDetails1.AddDebitItem(apConfig.CreditAccountId, art.Balance, member.ClientName.Trim() + " - " + apHeader.TransactionDate.ToShortDateString() + " - " + refDoc, accountsPayableNonTradeId: art.AccountsPayableNonTradeId, memberId: Convert.ToInt32(xctlVoucherHeader1.ClientId), accountsPayableConfigId: apConfig.AccountsPayableConfigId);
                    }
                    apHeader = null;
                }

            }



        }


        public static void SubsidiaryAccountSelecteEventHandler(ref xctlVoucherHeader2 xctlVoucherHeader1, ref xctlAccountDetails xctlAccountDetails1, bool IsShowAllAccounts = false, Session session = null, string strWhere = null)
        {
            if (session == null)
                session = new Session();

            AccountsPayableTrade APTrade = new AccountsPayableTrade(session);
            XPCollection pendingAPs = null;
            if (strWhere == null)
             pendingAPs = APTrade.GetUnPaidPayablesBySubsidiaryAccountId(Convert.ToInt32(xctlVoucherHeader1.SubsidiaryAccountId), hostBranchId: Enterprise.Controls.Globals.DefaultBranch.BranchId, session);
            else
             pendingAPs = APTrade.GetUnPaidPayablesBySubsidiaryAccountId(Convert.ToInt32(xctlVoucherHeader1.SubsidiaryAccountId), strWhere : strWhere , session);

            
            if (pendingAPs.Count > 0)
            {
                SubsidiaryAccount subsidiaryAccount = null;
                subsidiaryAccount = SubsidiaryAccount.GetBySubsidiaryAccountId(Convert.ToInt32(xctlVoucherHeader1.SubsidiaryAccountId), session);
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
                            xctlAccountDetails1.AddDebitItem(apConfig.CreditAccountId, art.Balance, subsidiaryAccount.AccountName.Trim() + " - " + apHeader.TransactionDate.ToShortDateString() + " - " + refDoc, accountsPayableId: art.AccountsPayableId, subsidiaryAccountId: Convert.ToInt32(xctlVoucherHeader1.SubsidiaryAccountId), accountsPayableConfigId: apConfig.AccountsPayableConfigId);
                    }
                    apHeader = null;
                }

            }

            AccountsPayableNonTrade APNonTrade = new AccountsPayableNonTrade(session);
            XPCollection pendingAPNTs = APNonTrade.GetUnPaidPayablesBySubsidiaryAccountId(Convert.ToInt32(xctlVoucherHeader1.SubsidiaryAccountId), IsGreaterZeroOnly: true, session: session);
            if (pendingAPNTs.Count > 0)
            {
                SubsidiaryAccount subsidiaryAccount = null;
                subsidiaryAccount = SubsidiaryAccount.GetBySubsidiaryAccountId(Convert.ToInt32(xctlVoucherHeader1.SubsidiaryAccountId), session);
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
                            xctlAccountDetails1.AddDebitItem(apConfig.CreditAccountId, art.Balance, subsidiaryAccount.AccountName.Trim() + " - " + apHeader.TransactionDate.ToShortDateString() + " - " + refDoc, accountsPayableNonTradeId: art.AccountsPayableNonTradeId, subsidiaryAccountId: Convert.ToInt32(xctlVoucherHeader1.SubsidiaryAccountId), accountsPayableConfigId: apConfig.AccountsPayableConfigId);
                    }
                    apHeader = null;
                }

            }



        }


        public static void BranchSelectedEventHandler(ref xctlVoucherHeader2 xctlVoucherHeader1, ref xctlAccountDetails xctlAccountDetails1, bool IsShowAllAccounts = false, Session session = null, string strWhere = null)
        {
            if (session == null)
                session = new Session();

            AccountsPayableTrade APTrade = new AccountsPayableTrade(session);
            XPCollection pendingAPs = null;
            if (strWhere == null)
                pendingAPs = APTrade.GetUnPaidPayablesByBranchId(Convert.ToInt32(xctlVoucherHeader1.BranchId), hostBranchId: Enterprise.Controls.Globals.DefaultBranch.BranchId, session);
            else
                pendingAPs = APTrade.GetUnPaidPayablesByBranchId(Convert.ToInt32(xctlVoucherHeader1.BranchId), strWhere: strWhere, session);

            if (pendingAPs.Count > 0)
            {
                Branch branch = null;
                branch = Branch.GetByBranchId(Convert.ToInt32(xctlVoucherHeader1.BranchId), session);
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
                            xctlAccountDetails1.AddDebitItem(apConfig.CreditAccountId, art.Balance, branch.BranchName.Trim() + " - " + apHeader.TransactionDate.ToShortDateString() + " - " + refDoc, accountsPayableId: art.AccountsPayableId, branchId: Convert.ToInt32(xctlVoucherHeader1.BranchId), accountsPayableConfigId: apConfig.AccountsPayableConfigId);
                    }
                    apHeader = null;
                }

            }

            AccountsPayableNonTrade APNonTrade = new AccountsPayableNonTrade(session);
            XPCollection pendingAPNTs = APNonTrade.GetUnPaidPayablesByBranchId(Convert.ToInt32(xctlVoucherHeader1.BranchId), IsGreaterZeroOnly: true, session: session);
            if (pendingAPNTs.Count > 0)
            {
                Branch branch = null;
                branch = Branch.GetByBranchId(Convert.ToInt32(xctlVoucherHeader1.BranchId), session);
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
                            xctlAccountDetails1.AddDebitItem(apConfig.CreditAccountId, art.Balance, branch.BranchName.Trim() + " - " + apHeader.TransactionDate.ToShortDateString() + " - " + refDoc, accountsPayableNonTradeId: art.AccountsPayableNonTradeId, branchId: Convert.ToInt32(xctlVoucherHeader1.BranchId), accountsPayableConfigId: apConfig.AccountsPayableConfigId);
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
                                if (cashReg != null)
                                {
                                    cashReg.TotalCashIN += cashDifference;
                                    cashReg.EndingCashBalance = (decimal)cashReg.OpeningCashBalance + (decimal)cashReg.TotalCashIN - (decimal)cashReg.TotalCashOUT;
                                    cashReg.Save();
                                }
                            }
                            else if (arg.CRB_Debit > 0 && cashTrans.IsBeginCashTrans)
                            {
                                cashTrans.PreviousCashBalance = arg.CRB_Debit;
                                cashTrans.NewCashBalance = arg.CRB_Debit;
                                cashTrans.Save();
                                if (cashReg != null)
                                {
                                    cashReg.OpeningCashBalance = arg.CRB_Debit;
                                    cashReg.EndingCashBalance = (decimal)cashReg.OpeningCashBalance + (decimal)cashReg.TotalCashIN - (decimal)cashReg.TotalCashOUT;
                                    cashReg.Save();
                                }

                            }
                            if (arg.CRB_Credit > 0)
                            {
                                decimal cashDifference = arg.CRB_Credit - cashTrans.CashOUT;
                                cashTrans.CashOUT = arg.CRB_Credit;

                                cashTrans.Save();
                                if (cashReg != null)
                                {
                                    cashReg.TotalCashOUT += cashDifference;
                                    cashReg.EndingCashBalance = (decimal)cashReg.OpeningCashBalance + (decimal)cashReg.TotalCashIN - (decimal)cashReg.TotalCashOUT;
                                    cashReg.Save();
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

        public void SaveLayout(string formName, bool IsSaveToCommon = false)
        {
            //McREAD.Utilities.CFunctions.SaveLayoutToXML(formName, this.layoutControlVoucher, HomeFolder: Enterprise.Controls.Globals.SettingsFolder);
            McREAD.Utilities.RegistryTools.SaveAllSettings(Application.CompanyName + "\\" + Application.ProductName + "\\"  + this.Name, this);
            this.xctlVoucherHeader1.SaveLayout(formName, IsSaveToCommon: IsSaveToCommon);
            this.xctlAccountDetails1.SaveLayout(formName, IsSaveToCommon: IsSaveToCommon);
            this.tscrnAccountDialog1.SaveLayout(formName, IsSaveToCommon: IsSaveToCommon);
            this.xctlCVFooter1.SaveLayout(formName, IsSaveToCommon: IsSaveToCommon);
        }
        public void RestoreLayout(string formName, bool IsRestoreFromCommon = false)
        {
            if (!Enterprise.Controls.Globals.IsDoNotLoadLayout)
            {
                // McREAD.Utilities.CFunctions.RestoreLayoutFromXML(formName, ref this.layoutControlVoucher, HomeFolder: Enterprise.Controls.Globals.SettingsFolder);
                McREAD.Utilities.RegistryTools.LoadAllSettings(Application.CompanyName + "\\" + Application.ProductName + "\\" + this.Name, this);
                this.xctlVoucherHeader1.RestoreLayout(formName, IsRestoreFromCommon: IsRestoreFromCommon);
                this.xctlAccountDetails1.RestoreLayout(formName, IsRestoreFromCommon: IsRestoreFromCommon);
                this.tscrnAccountDialog1.RestoreLayout(formName, IsRestoreFromCommon: IsRestoreFromCommon);
                this.xctlCVFooter1.RestoreLayout(formName, IsRestoreFromCommon: IsRestoreFromCommon);
            }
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

        private void tscrnAccountDialog1_OnAccountConfirmedUpdatedEvent(object sender, AccountDialogEventArgs e)
        {
            if (this.tscrnAccountDialog1.ActiveButton.AccountId > 0)
            {
                if (!this.tscrnAccountDialog1.ActiveButton.IsCredit)
                    this.xctlAccountDetails1.AddDebitItem(AccountId: (int)this.tscrnAccountDialog1.ActiveButton.AccountId, Amount: this.tscrnAccountDialog1.ActiveButton.Amount, contactId: e.ContactId, customerId: e.CustomerId, providerId: e.ProviderId, personnelId: e.PersonnelId, memberId: e.MemberId, branchId: e.BranchId, additionalInfo: e.SubsidiaryName, remarks: e.Remarks, subsidiaryAccountId: e.SubsidiaryAccountId);
                else
                    this.xctlAccountDetails1.AddCreditItem(AccountId: (int)this.tscrnAccountDialog1.ActiveButton.AccountId, Amount: this.tscrnAccountDialog1.ActiveButton.Amount, contactId: e.ContactId, customerId: e.CustomerId, providerId: e.ProviderId, personnelId: e.PersonnelId, memberId: e.MemberId, branchId: e.BranchId, additionalInfo: e.SubsidiaryName, remarks: e.Remarks, subsidiaryAccountId: e.SubsidiaryAccountId);

                this.tscrnAccountDialog1.TotalDebitAmount = Convert.ToDecimal(this.xctlAccountDetails1.colDebit.SummaryItem.SummaryValue);
                this.tscrnAccountDialog1.TotalCreditAmount = Convert.ToDecimal(this.xctlAccountDetails1.colCredit.SummaryItem.SummaryValue);

                if (e.Remarks != "")
                    if (this.xctlVoucherHeader1.Particulars != null)
                        this.xctlVoucherHeader1.PutParticulars(this.xctlVoucherHeader1.Particulars.Trim() + ", " + e.Remarks);
                    else
                        this.xctlVoucherHeader1.PutParticulars(e.Remarks);
            }
     
        }

        public void SetDefaults(string docCode, string caption, string defaultNameClass, int? defaultSourceFundAccountId = null)
        {
            this.xctlVoucherHeader1.DocCode = docCode; // Enterprise.Controls.DocumentTypeCodes.PettyCashVoucherDocumentCode;
            this.Text = "[" + caption + "] - " + Enterprise.Controls.Globals.DefaultBranch.BranchCode;
            this.DefaultNameClass = defaultNameClass;
           // this.xctlVoucherHeader1.SetDefaultNameClass(defaultNameClass);
            if (defaultSourceFundAccountId != null)
                this.xctlVoucherHeader1.SetDefaultCreditAccountId(defaultSourceFundAccountId);

            this.xctlVoucherHeader1.ChangeCaption(docCode);
                
        }

        public void SetOKButtonVisibility(DevExpress.XtraBars.BarItemVisibility  visibility, string caption=null)
        {
              if (caption != null)
                this.iOK.Caption = caption; 
            this.iOK.Visibility = visibility;
        
        }
  public void SetPrintPreviewButtonVisibility(DevExpress.XtraBars.BarItemVisibility  visibility, string caption=null)
        {
            this.iPrintPreview.Visibility = visibility;
            if (caption != null)
                this.iPrintPreview.Caption = caption;
        }
 public void SetPrintButtonVisibility(DevExpress.XtraBars.BarItemVisibility  visibility)
        {
            this.iPrint.Visibility = visibility;
        }

 public void SetRefreshButtonVisibility(DevExpress.XtraBars.BarItemVisibility  visibility)
        {
            this.iRefresh.Visibility = visibility;
        }
        public string DefaultNameClass
        {
            get
            {
                return Convert.ToString(this.xctlVoucherHeader1.GetDefaultNameClass());
            }
            set
            {
                this.xctlVoucherHeader1.SetDefaultNameClass(value);
            }
        }

        private void xfrmVoucherEntry_OnSaveLayoutActivatedEvent(object sender, EventArgs e)
        {
            this.SaveLayout(this.formName);
        }

        private void xfrmVoucherEntry_Shown(object sender, EventArgs e)
        {

        }

        private void xfrmVoucherEntry_OnRestoreLayoutFromCommonEvent(object sender, EventArgs e)
        {
            this.RestoreLayout(this.formName, IsRestoreFromCommon: true);
        }

        private void xfrmVoucherEntry_OnSaveLayoutToCommonEvent(object sender, EventArgs e)
        {
            this.SaveLayout(this.formName, IsSaveToCommon: true);
        }

        public Enterprise.Controls.Dialogs.xdlgDocumentMedia xDlgDocumentAttachment;
        private void iAttachDocuments_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            if (xDlgDocumentAttachment == null)
                xDlgDocumentAttachment = new Enterprise.Controls.Dialogs.xdlgDocumentMedia();

            if (this.xctlVoucherHeader1.VoucherHeader != null)
            {
                xDlgDocumentAttachment.DocumentId = (int)this.xctlVoucherHeader1.VoucherHeader.DocumentId;

                if (this.xctlVoucherHeader1.VoucherHeader.ProviderId != null)
                    xDlgDocumentAttachment.ProviderId = (int)this.xctlVoucherHeader1.VoucherHeader.ProviderId;
                if (this.xctlVoucherHeader1.VoucherHeader.ClientId != null)
                    xDlgDocumentAttachment.ClientId = (int)this.xctlVoucherHeader1.VoucherHeader.ClientId;
                if (this.xctlVoucherHeader1.VoucherHeader.CustomerId != null)
                    xDlgDocumentAttachment.CustomerId = (int)this.xctlVoucherHeader1.VoucherHeader.CustomerId;
                if (this.xctlVoucherHeader1.VoucherHeader.PersonnelId != null)
                    xDlgDocumentAttachment.PersonnelId = (int)this.xctlVoucherHeader1.VoucherHeader.PersonnelId;
                if (this.xctlVoucherHeader1.VoucherHeader.MemberId != null)
                    xDlgDocumentAttachment.MemberId = (int)this.xctlVoucherHeader1.VoucherHeader.MemberId;
                if (this.xctlVoucherHeader1.VoucherHeader.ContactId != null)
                    xDlgDocumentAttachment.ContactId = (int)this.xctlVoucherHeader1.VoucherHeader.ContactId;
                if (this.xctlVoucherHeader1.VoucherHeader.BranchId != null)
                    xDlgDocumentAttachment.BranchId = (int)this.xctlVoucherHeader1.VoucherHeader.BranchId;
                if (this.xctlVoucherHeader1.VoucherHeader.SubsidiaryAccountId != null)
                    xDlgDocumentAttachment.SubsidiaryAccountId = (int)this.xctlVoucherHeader1.VoucherHeader.SubsidiaryAccountId;
            }
            xDlgDocumentAttachment.Show();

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
        //            listOfPersonnelApproved = Enterprise.Types.GeneratedTypes.XPO.DocumentActionLog.GetPersonnelByActionTakenId(voucherHeader.DocumentId, actionTakenId);
        //            if (listOfPersonnelApproved != null)
        //            {

        //                //TextObject txtApprovedBy1 = rpt.ReportDefinition.ReportObjects["txtApprovedBy1"] as TextObject;
        //                // TextObject txtApprovedBy2 = rpt.ReportDefinition.ReportObjects["txtApprovedBy2"] as TextObject;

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

        //        //  rpt.PrintOptions.PaperOrientation = CrystalDecisions.Shared.PaperOrientation.Portrait;
        //        // rpt.PrintOptions.PaperSize = CrystalDecisions.Shared.PaperSize.PaperLetterSmall;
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
