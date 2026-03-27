using DevExpress.Utils.Menu;
using DevExpress.Xpo;
using DevExpress.Xpo.DB;
using DevExpress.XtraBars.Docking2010.Views.Widget;
using DevExpress.XtraEditors;
using DevExpress.XtraGrid.Views.Grid;
using Enterprise.Controls.DerivedClasses;
using Enterprise.Controls.Helpers;
using Enterprise.Types.Generated.XPO.Coop;
using Enterprise.Types.Generated.XPO.Database;
using Enterprise.Types.GeneratedTypes.XPO;
using McREAD.Utilities;
using Microsoft.Office.Interop.Excel;
using Microsoft.Office.Interop.Outlook;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Runtime.InteropServices.WindowsRuntime;
using System.Threading.Tasks;
using System.Windows.Forms;
using Exception = System.Exception;
//
namespace Enterprise.Controls
{
    public partial class xctlAccountDetails : DevExpress.XtraEditors.XtraUserControl, McREAD.Interfaces.IxctlAccountDetails
    {

        #region "Progress Bar EventHandler"
        public delegate void OnProgressBarRequestInitEventHandler(object sender, ProgressBarEventArgs e);

        public event OnProgressBarRequestInitEventHandler OnProgressBarRequestInitEvent;

        private ProgressBarEventArgs progressBarEventArgs = null;
        protected virtual void RaiseOnProgressBarRequestInitEvent()
        {
            if (OnProgressBarRequestInitEvent != null)
            {
                OnProgressBarRequestInitEvent(this, progressBarEventArgs);
            }
        }


        public delegate void OnProgressBarRequestUpdateEventHandler(object sender, EventArgs e);

        public event OnProgressBarRequestUpdateEventHandler OnProgressBarRequestUpdateEvent;


        protected virtual void RaiseOnProgressBarRequestUpdateEvent()
        {
            if (OnProgressBarRequestUpdateEvent != null)
            {
                OnProgressBarRequestUpdateEvent(this, progressBarEventArgs);
            }
        }


        public delegate void OnProgressBarRequestCloseEventHandler(object sender, EventArgs e);

        public event OnProgressBarRequestCloseEventHandler OnProgressBarRequestCloseEvent;


        protected virtual void RaiseOnProgressBarRequestCloseEvent()
        {
            if (OnProgressBarRequestCloseEvent != null)
            {
                OnProgressBarRequestCloseEvent(this, progressBarEventArgs);
            }
        }

        public void InitProgressBar(int MaxCount)
        {
            progressBarEventArgs = new ProgressBarEventArgs();
            progressBarEventArgs.MaximumCount = MaxCount;
            progressBarEventArgs.MinimumCount = 0;
            progressBarEventArgs.Increment = 1;
            RaiseOnProgressBarRequestInitEvent();
        }

        #endregion 
        public Session LookUpSession
        {
            get;
            set;
        }

        public xctlAccountDetails()
        {
            InitializeComponent();
            AddDecimalDataColumn("PreviousDebit");
            AddDecimalDataColumn("PreviousCredit");
        }
        private bool _LastAccountIsExpense = false;
        private int rowHandle;
        public bool IsCheckIssuanceActivated = false;
        public bool IsCashIssuanceActivated = false;
        private Bank xBank;
        private Personnel person;

        private DataRowView CurrentRowSelected;

        public bool IsFundTransfer
        {
            get;
            set;
        }
        public string DocCode { get; set; }

        public AccountsReceivableConfig arConfig
        {
            get; set;
        }
        public AccountsPayableConfig apConfig
        {
            get; set;
        }
        public Bank bank
        {
            get;
            set;
        }

        public Decimal CheckAmount
        {
            get;
            set;
        }
        public Decimal CashAmount
        {
            get;
            set;
        }
        public CompanyAccountingSetup AccountingSetup
        {
            get;
            set;
        }

        public bool LastAccountIsExpense
        {
            get
            {
                return _LastAccountIsExpense;
            }
            set
            {
                _LastAccountIsExpense = value;
            }
        }

        public delegate void OnVoucherDetailSavedEventHandler(object sender, SaveVoucherDetailsEventArgs e);

        public event OnVoucherDetailSavedEventHandler OnVoucherDetailSavedEvent;

        private SaveVoucherDetailsEventArgs arg = null;
        protected virtual void RaiseOnVoucherDetailSavedEvent()
        {
            if (OnVoucherDetailSavedEvent != null)
            {
                OnVoucherDetailSavedEvent(this, arg);
            }
        }

        public delegate void OnCheckIssuanceDisabledEventHandler(object sender, EventArgs e);

        public event OnCheckIssuanceDisabledEventHandler OnCheckIssuanceDisabledEvent;

        protected virtual void RaiseOnCheckIssuanceDisabledEvent()
        {
            if (OnCheckIssuanceDisabledEvent != null)
            {
                OnCheckIssuanceDisabledEvent(this, new EventArgs());
            }
        }
        public delegate void OnCheckIssuanceEnabledEventHandler(object sender, EventArgs e);

        public event OnCheckIssuanceEnabledEventHandler OnCheckIssuanceEnabledEvent;

        protected virtual void RaiseOnCheckIssuanceEnabledEvent()
        {
            if (OnCheckIssuanceEnabledEvent != null)
            {
                OnCheckIssuanceEnabledEvent(this, new EventArgs());
            }
        }


        public delegate void OnCashIssuanceDisabledEventHandler(object sender, EventArgs e);

        public event OnCashIssuanceDisabledEventHandler OnCashIssuanceDisabledEvent;

        protected virtual void RaiseOnCashIssuanceDisabledEvent()
        {
            if (OnCashIssuanceDisabledEvent != null)
            {
                OnCashIssuanceDisabledEvent(this, new EventArgs());
            }
        }
        public delegate void OnCashIssuanceEnabledEventHandler(object sender, EventArgs e);

        public event OnCashIssuanceEnabledEventHandler OnCashIssuanceEnabledEvent;

        protected virtual void RaiseOnCashIssuanceEnabledEvent()
        {
            if (OnCashIssuanceEnabledEvent != null)
            {
                OnCashIssuanceEnabledEvent(this, new EventArgs());
            }
        }


        public delegate void OnBothSidesBalancedUpdatedEventHandler(object sender, EventArgs e);

        public event OnBothSidesBalancedUpdatedEventHandler OnBothSidesBalancedUpdatedEvent;

        protected virtual void RaiseOnBothSidesBalancedUpdatedEvent()
        {
            if (OnBothSidesBalancedUpdatedEvent != null)
            {
                OnBothSidesBalancedUpdatedEvent(this, new EventArgs());
            }
        }

        public delegate void OnBothSidesNotBalancedUpdatedEventHandler(object sender, EventArgs e);

        public event OnBothSidesNotBalancedUpdatedEventHandler OnBothSidesNotBalancedUpdatedEvent;

        protected virtual void RaiseOnBothSidesNotBalancedUpdatedEvent()
        {
            if (OnBothSidesNotBalancedUpdatedEvent != null)
            {
                OnBothSidesNotBalancedUpdatedEvent(this, new EventArgs());
            }
        }

        public double TotalAmount
        {
            get;
            set;
        }

        public bool IsByPassCashRegister
        {
            get;
            set;
        }

        public bool IsCheckTransaction
        {
            get;
            set;
        }
        private void xctlAccountDetails_Load(object sender, EventArgs e)
        {
            if (!Enterprise.Controls.Globals.IsInDesignMode())
            {
                chartOfAccountLookUpViewTableAdapter.Connection = Globals.DefaultSqlConnection;
                this.progressBarControl1.Visible = false;

                if (this.DocCode == Enterprise.Controls.DocumentTypeCodes.FundTransferDocumentCode)
                    IsFundTransfer = true;
                chartOfAccountLookUpViewTableAdapter.Fill(enterpriseDataset.ChartOfAccountLookUpView);
            }
        }
        public void saveVoucherDetail(VoucherHeader voucherHeader, JournalHeader journalHeader, bool IsAccountInitialization = false, Session session = null)
        {
            //try
            //{
            if (session == null)
                session = new Session();




            progressBarControl1.Visible = true;
            progressBarControl1.Reset();
            progressBarControl1.Properties.Step = 1;
            progressBarControl1.Properties.PercentView = true;
            progressBarControl1.Properties.Maximum = this.accountTransactionDetailBindingSource.Count;
            progressBarControl1.Properties.Minimum = 0;


            arg = new Enterprise.Controls.SaveVoucherDetailsEventArgs();
            arg.VoucherId = voucherHeader.VoucherId;
            arg.DocumentId = voucherHeader.DocumentId;

            DocumentInfoView docInfo = DocumentInfoView.GetByDocumentId(voucherHeader.DocumentId, session);


            person = Tag as Personnel;

            /*
            var atdQuery = from accTransDetail in enterpriseDataset.AccountTransactionDetail.AsEnumerable()
                          orderby accTransDetail.Debit descending
                          select new
                          {
                              accTransDetail.AccountCode,
                              accTransDetail.AccountId,
                              accTransDetail.AccountName,
                              accTransDetail.AccountsPayableConfigId,
                              accTransDetail.AccountsPayableId,
                              accTransDetail.AccountsPayableNonTradeId,
                              accTransDetail.AccountsReceivableConfigId,
                              accTransDetail.AccountsReceivableId,
                              accTransDetail.AccountsReceivableNonTradeId,
                              accTransDetail.BranchId,
                              accTransDetail.CashReceiptDetailId,
                              accTransDetail.CashReceiptId,
                              accTransDetail.ClientId,
                              accTransDetail.ContactId,
                              accTransDetail.CostCenterId,
                              accTransDetail.Credit,
                              accTransDetail.CustomerId,
                              accTransDetail.DateLastUpdated,
                              accTransDetail.Debit,
                              accTransDetail.DepartmentId,
                              accTransDetail.DivisionId,
                              accTransDetail.HasErrors,
                              accTransDetail.HasPending,
                              accTransDetail.IsSelected,
                              accTransDetail.LedgerId,
                              accTransDetail.MemberId,
                              accTransDetail.NewVoucherDetailId,
                              accTransDetail.PersonnelId,
                              accTransDetail.PreviousCredit,
                              accTransDetail.PreviousDebit,
                              accTransDetail.ProviderId,
                              accTransDetail.PurchaseRequestId,
                              accTransDetail.RecordId,
                              accTransDetail.Remarks,
                              accTransDetail.SectionId,
                              accTransDetail.SeqNo,
                              accTransDetail.SubsidiaryAccountId,
                              accTransDetail.VoucherDetailId
                          };

            foreach (var itemRow in atdQuery)
            {
                var account = ChartOfAccount.GetByAccountId(itemRow.AccountId);

                VoucherDetail voucherDetail = null;

                if (!Convert.IsDBNull(itemRow.VoucherDetailId))
                {
                    voucherDetail = VoucherDetail.GetByVoucherDetailId(Convert.ToInt32(itemRow.VoucherDetailId), session: session);
                }
                else if (!Convert.IsDBNull(itemRow.NewVoucherDetailId))
                {
                    voucherDetail = VoucherDetail.GetByVoucherDetailId(Convert.ToInt32(itemRow.NewVoucherDetailId), session: session);
                }

                if (voucherDetail == null)
                    voucherDetail = new VoucherDetail(session);

                voucherDetail.VoucherId = voucherHeader.VoucherId;

                voucherDetail.AccountId = Convert.ToInt32(itemRow.AccountId);


                if (!Convert.IsDBNull(itemRow.Credit))
                {
                    if (voucherDetail.LedgerId != null)
                        if (voucherDetail.LedgerId > 0)
                            voucherDetail.PreviousCredit = voucherDetail.Credit;
                    voucherDetail.Credit = Convert.ToDecimal(itemRow.Credit);
                }

                if (!Convert.IsDBNull(itemRow.Debit))
                {
                    if (voucherDetail.LedgerId != null)
                        if (voucherDetail.LedgerId > 0)
                            voucherDetail.PreviousDebit = voucherDetail.Debit;
                    voucherDetail.Debit = Convert.ToDecimal(itemRow.Debit);
                }

                if (voucherDetail.CustomerId != null && Convert.IsDBNull(itemRow.CustomerId))
                    voucherDetail.CustomerId = null;
                if (!Convert.IsDBNull(itemRow.CustomerId))
                {
                    voucherDetail.CustomerId = Convert.ToInt32(itemRow.CustomerId);
                }

                if (voucherDetail.ProviderId != null && Convert.IsDBNull(itemRow.ProviderId))
                    voucherDetail.ProviderId = null;

                if (!Convert.IsDBNull(itemRow.ProviderId))
                {
                    voucherDetail.ProviderId = Convert.ToInt32(itemRow.ProviderId);
                }


                if (voucherDetail.ContactId != null && Convert.IsDBNull(itemRow.ContactId))
                    voucherDetail.ContactId = null;

                if (!Convert.IsDBNull(itemRow.ContactId))
                {
                    voucherDetail.ContactId = Convert.ToInt32(itemRow.ContactId);
                }

                if (voucherDetail.PersonnelId != null && Convert.IsDBNull(itemRow.PersonnelId))
                    voucherDetail.PersonnelId = null;

                if (!Convert.IsDBNull(itemRow.PersonnelId))
                {
                    voucherDetail.PersonnelId = Convert.ToInt32(itemRow.PersonnelId);
                }

                if (voucherDetail.ClientId != null && Convert.IsDBNull(itemRow.ClientId))
                    voucherDetail.ClientId = null;

                if (!Convert.IsDBNull(itemRow.ClientId))
                {
                    voucherDetail.ClientId = Convert.ToInt32(itemRow.ClientId);
                }

                if (voucherDetail.MemberId != null && Convert.IsDBNull(itemRow.MemberId))
                    voucherDetail.MemberId = null;

                if (!Convert.IsDBNull(itemRow.MemberId))
                {
                    voucherDetail.MemberId = Convert.ToInt32(itemRow.MemberId);
                }

                if (voucherDetail.BranchId != null && Convert.IsDBNull(itemRow.BranchId))
                    voucherDetail.BranchId = null;

                if (!Convert.IsDBNull(itemRow.BranchId))
                {
                    voucherDetail.BranchId = Convert.ToInt32(itemRow.BranchId);
                }
                if (!Convert.IsDBNull(itemRow.AccountsReceivableId))
                {
                    voucherDetail.AccountsReceivableId = Convert.ToInt32(itemRow.AccountsReceivableId);
                }

                if (!Convert.IsDBNull(itemRow.AccountsReceivableNonTradeId))
                {
                    voucherDetail.AccountsReceivableNonTradeId = Convert.ToInt32(itemRow.AccountsReceivableNonTradeId);
                }

                if (!Convert.IsDBNull(itemRow.AccountsPayableId))
                {
                    voucherDetail.AccountsPayableId = Convert.ToInt32(itemRow.AccountsPayableId);
                }

                if (!Convert.IsDBNull(itemRow.AccountsPayableNonTradeId))
                {
                    voucherDetail.AccountsPayableNonTradeId = Convert.ToInt32(itemRow.AccountsPayableNonTradeId);
                }

                if (!Convert.IsDBNull(itemRow.AccountsPayableConfigId))
                {
                    voucherDetail.AccountsPayableConfigId = Convert.ToInt32(itemRow.AccountsPayableConfigId);
                }

                if (!Convert.IsDBNull(itemRow.AccountsReceivableConfigId))
                {
                    voucherDetail.AccountsReceivableConfigId = Convert.ToInt32(itemRow.AccountsReceivableConfigId);
                }

                if (voucherDetail.SubsidiaryAccountId != null && Convert.IsDBNull(itemRow.SubsidiaryAccountId))
                    voucherDetail.SubsidiaryAccountId = null;


                if (!Convert.IsDBNull(itemRow.SubsidiaryAccountId))
                {
                    voucherDetail.SubsidiaryAccountId = Convert.ToInt32(itemRow.SubsidiaryAccountId);
                }

                if (!Convert.IsDBNull(itemRow.CostCenterId))
                {
                    voucherDetail.CostCenterId = Convert.ToInt32(itemRow.CostCenterId);
                }

                if (!Convert.IsDBNull(itemRow.PurchaseRequestId))
                {
                    voucherDetail.PurchaseRequestId = Convert.ToInt32(itemRow.PurchaseRequestId);
                }

                if (!Convert.IsDBNull(itemRow.DepartmentId))
                {
                    voucherDetail.DepartmentId = Convert.ToInt32(itemRow.DepartmentId);
                }

                if (!Convert.IsDBNull(itemRow.DivisionId))
                {
                    voucherDetail.DivisionId = Convert.ToInt32(itemRow.DivisionId);
                }
                if (!Convert.IsDBNull(itemRow.SectionId))
                {
                    voucherDetail.SectionId = Convert.ToInt32(itemRow.SectionId);
                }

                if (!Convert.IsDBNull(itemRow.Remarks))
                {
                    voucherDetail.Remarks = Convert.ToString(itemRow.Remarks);
                }

                voucherDetail.TransactionDate = voucherHeader.TransactionDate;

                voucherDetail.Save();
                voucherDetail.Reload();


                if (!Convert.IsDBNull(itemRow.AccountsPayableId))
                {
                    voucherDetail.AccountsPayableId = Convert.ToInt32(itemRow.AccountsPayableId);
                    AccountsPayableTrade apt = AccountsPayableTrade.GetByAccountsPayableTradeId((int)voucherDetail.AccountsPayableId);
                    if (apt != null)
                    {
                        if (apt.LiquidationVoucherDetailIds != null)
                        {
                            if (apt.LiquidationVoucherDetailIds.ToString() != string.Empty)
                            {
                                bool IsExist = false;
                                int[] nums = Array.ConvertAll(apt.LiquidationVoucherDetailIds.ToString().Split(','), int.Parse);
                                //  int[] num2 = Array.ConvertAll(accessRoleId.Split(','), int.Parse);
                                foreach (int n in nums)
                                {
                                    if (n == voucherDetail.VoucherDetailId)
                                    {
                                        IsExist = true;
                                        break;
                                    }
                                }
                                if (!IsExist)
                                    apt.LiquidationVoucherDetailIds += "," + voucherDetail.VoucherDetailId.ToString();
                            }
                            else
                                apt.LiquidationVoucherDetailIds = voucherDetail.VoucherDetailId.ToString();
                        }
                        else
                            apt.LiquidationVoucherDetailIds = voucherDetail.VoucherDetailId.ToString();

                        if (apt.Amount != voucherDetail.Credit && voucherDetail.Credit > 0) //chamge AP amount
                        {
                            decimal oldValue = apt.Amount;
                            apt.Amount = voucherDetail.Credit;
                            apt.Balance = apt.Amount - apt.AmountPaid;
                            TransactionLog transLog = new TransactionLog(session);
                            transLog.GetTransactionLogId(Convert.ToInt32(Globals.LoggedPersonnel.PersonnelId), voucherHeader.TransactionDate, Convert.ToString(voucherHeader.Name) + ", " + apt.Reference.Trim() + "  from " + Convert.ToString(oldValue) + " to " + Convert.ToString(apt.Amount) + " A/P ID#:" + apt.AccountsPayableId.ToString(), "Change Amount", hostBranch: Branch.GetByBranchId((int)voucherHeader.HostBranchId), MACAddress: Enterprise.Controls.Globals.System_MAC_Address, documentId: voucherHeader.DocumentId);
                        }

                        apt.Save();
                        apt.Reload();
                    }
                }

                if (!Convert.IsDBNull(itemRow.AccountsReceivableId))
                {
                    voucherDetail.AccountsReceivableId = Convert.ToInt32(itemRow.AccountsReceivableId);
                    AccountsReceivableTrade art = AccountsReceivableTrade.GetByAccountsReceivableTradeId((int)voucherDetail.AccountsReceivableId);
                    if (art != null)
                    {
                      
                        if (art.Amount != voucherDetail.Debit && voucherDetail.Debit > 0) // change AR amount
                        {
                            decimal oldValue = art.Amount;
                            art.Amount = voucherDetail.Debit;
                            art.Balance = art.Amount - art.AmountPaid;
                            TransactionLog transLog = new TransactionLog(session);
                            transLog.GetTransactionLogId(Convert.ToInt32(Globals.LoggedPersonnel.PersonnelId), voucherHeader.TransactionDate, Convert.ToString(voucherHeader.Name) + ", " + art.Reference.Trim() + "  from " + Convert.ToString(oldValue) + " to " + Convert.ToString(art.Amount) + " A/R ID#:" + art.AccountsReceivableId.ToString(), "Change Amount", hostBranch: Branch.GetByBranchId((int)voucherHeader.HostBranchId), MACAddress: Enterprise.Controls.Globals.System_MAC_Address, documentId: voucherHeader.DocumentId);
                        }

                        art.Save();
                        art.Reload();
                    }
                }


                //store newly set VoucherDetailId
                if (Convert.IsDBNull(itemRow.NewVoucherDetailId))
                {
                  //  itemRow.NewVoucherDetailId = (int)voucherDetail.VoucherDetailId;
                }


                if (account.IsCashAccount)
                {
                    CashMovementRegister cashMovementRegister = CashMovementRegister.GetByVoucherDetailId(voucherDetail.VoucherDetailId, session);
                    if (cashMovementRegister == null)
                    {
                        cashMovementRegister = new CashMovementRegister(session);
                        cashMovementRegister.VoucherDetailId = voucherDetail.VoucherDetailId;
                    }

                    cashMovementRegister.VoucherId = voucherDetail.VoucherId;
                    cashMovementRegister.TransactionDate = voucherHeader.TransactionDate;
                    cashMovementRegister.CashMovementDate = voucherHeader.TransactionDate;
                    cashMovementRegister.AccountId = voucherDetail.AccountId;
                    cashMovementRegister.DebitAmount = voucherDetail.Debit;
                    cashMovementRegister.CreditAmount = voucherDetail.Credit;
                    cashMovementRegister.DocCode = this.DocCode;
                    cashMovementRegister.VoucherNumber = voucherHeader.VoucherNumber;

                    cashMovementRegister.PayingBank = account.AccountName;
                    cashMovementRegister.Payee = voucherHeader.Name;
                    if (cashMovementRegister.CreditAmount > 0)
                        cashMovementRegister.AmountInWords = cashMovementRegister.CreditAmount.ToString().ToWords(pointString: "& ");
                    if (cashMovementRegister.DebitAmount > 0)
                        cashMovementRegister.AmountInWords = cashMovementRegister.DebitAmount.ToString().ToWords(pointString: "& ");



                    if (!Convert.IsDBNull(itemRow.CustomerId))
                    {
                        cashMovementRegister.CustomerId = Convert.ToInt32(itemRow.CustomerId);
                    }

                    if (!Convert.IsDBNull(itemRow.ProviderId))
                    {
                        cashMovementRegister.ProviderId = Convert.ToInt32(itemRow.ProviderId);
                    }

                    if (!Convert.IsDBNull(itemRow.ContactId))
                    {
                        cashMovementRegister.ContactId = Convert.ToInt32(itemRow.ContactId);
                    }

                    if (!Convert.IsDBNull(itemRow.PersonnelId))
                    {
                        cashMovementRegister.PersonnelId = Convert.ToInt32(itemRow.PersonnelId);
                    }

                    if (!Convert.IsDBNull(itemRow.ClientId))
                    {
                        cashMovementRegister.ClientId = Convert.ToInt32(itemRow.ClientId);
                    }

                    if (!Convert.IsDBNull(itemRow.MemberId))
                    {
                        cashMovementRegister.MemberId = Convert.ToInt32(itemRow.MemberId);
                    }
                    if (!Convert.IsDBNull(itemRow.BranchId))
                    {
                        cashMovementRegister.BranchId = Convert.ToInt32(itemRow.BranchId);
                    }

                    if (!Convert.IsDBNull(itemRow.SubsidiaryAccountId))
                    {
                        cashMovementRegister.SubsidiaryAccountId = Convert.ToInt32(itemRow.SubsidiaryAccountId);
                    }
                    cashMovementRegister.Save();
                    cashMovementRegister.Reload();

                    //delete entry from check register if already encoded
                    if (voucherDetail.Credit > 0)
                    {
                        var bank = Bank.GetBankByAccountId(account.AccountId);
                        if (bank == null)
                        {
                            var chkRegister = CheckRegister.GetByVoucherId(voucherDetail.VoucherId);
                            if (chkRegister != null)
                            {
                                chkRegister.IsCancelled = true;

                                chkRegister.Delete();
                                chkRegister.Session.PurgeDeletedObjects();
                            }
                        }
                    }

                }


                if (voucherHeader.IsValidated || voucherHeader.IsApproved || voucherHeader.IsChecked)
                {
                    if (Globals.CompanyAccountSetup != null)
                        if (Globals.CompanyAccountSetup.CashRegisterBalanceId > 0)
                        {
                            if (account.AccountId == Globals.CompanyAccountSetup.CashRegisterBalanceId)
                            {
                                arg.CRB_Credit = voucherDetail.Credit;
                                arg.CRB_Debit = voucherDetail.Debit;
                                arg.VoucherDetailId = voucherDetail.VoucherDetailId;

                                if (!IsByPassCashRegister)
                                    if (Enterprise.Controls.Globals.LoggedCashier != null)
                                    {
                                        //CashRegister cashRegister = CashRegister.GetByCashRegisterId(Convert.ToInt32(Enterprise.Controls.Globals.DefaultBranch.CashRegisterId), session: session);
                                        //if (cashRegister.IsOpen)
                                        //{
                                        CashRegisterTransactionDetail cashTransDetail = new Types.GeneratedTypes.XPO.CashRegisterTransactionDetail(session);
                                        if (arg.CRB_Credit > 0)
                                            Globals.CashRegisterCashOUT(cashRegisterId: (int)Enterprise.Controls.Globals.DefaultBranch.CashRegisterId, CashOutAmount: Convert.ToDecimal(arg.CRB_Credit), voucherHeader: voucherHeader, session: session, voucherDetailId: voucherDetail.VoucherDetailId);

                                        //cashTransDetail.DeductCash(Enterprise.Controls.Globals.LoggedCashier.CashierId, Convert.ToDecimal(arg.CRB_Credit), ref cashRegister, voucherHeader, session: session);
                                        if (arg.CRB_Debit > 0)
                                            //cashTransDetail.AddCash(Enterprise.Controls.Globals.LoggedCashier.CashierId, Convert.ToDecimal(arg.CRB_Debit), ref cashRegister, voucherHeader, session: session);
                                            Globals.CashRegisterCashIN(cashRegisterId: (int)Enterprise.Controls.Globals.DefaultBranch.CashRegisterId, CashInAmount: Convert.ToDecimal(arg.CRB_Debit), voucherHeader: voucherHeader, session: session, voucherDetailId: voucherDetail.VoucherDetailId);

                                        // }
                                    }
                            }



                        }

                    if (account.AccountId == Globals.CompanyAccountSetup.CashOnHandId)
                    {
                        arg.COH_Credit = voucherDetail.Credit;
                        arg.COH_Debit = voucherDetail.Debit;
                    }

                    if (account.AccountId == Globals.CompanyAccountSetup.CashOnBankId)
                    {
                        arg.COB_Credit = voucherDetail.Credit;
                        arg.COB_Debit = voucherDetail.Debit;
                    }

                    if (journalHeader != null)
                    {
                        var journalDetail = new JournalDetail(session);

                        journalDetail.JournalHeaderId = journalHeader.JournalHeaderId;

                        if (!Convert.IsDBNull(itemRow.CustomerId))
                        {
                            journalDetail.CustomerId = Convert.ToInt32(itemRow.CustomerId);
                        }

                        if (!Convert.IsDBNull(itemRow.ProviderId))
                        {
                            journalDetail.ProviderId = Convert.ToInt32(itemRow.ProviderId);
                        }

                        if (!Convert.IsDBNull(itemRow.ContactId))
                        {
                            journalDetail.ContactId = Convert.ToInt32(itemRow.ContactId);
                        }

                        if (!Convert.IsDBNull(itemRow.PersonnelId))
                        {
                            journalDetail.PersonnelId = Convert.ToInt32(itemRow.PersonnelId);
                        }

                        if (!Convert.IsDBNull(itemRow.ClientId))
                        {
                            journalDetail.ClientId = Convert.ToInt32(itemRow.ClientId);
                        }
                        if (!Convert.IsDBNull(itemRow.MemberId))
                        {
                            journalDetail.MemberId = Convert.ToInt32(itemRow.MemberId);
                        }

                        if (!Convert.IsDBNull(itemRow.BranchId))
                        {
                            journalDetail.BranchId = Convert.ToInt32(itemRow.BranchId);
                        }

                        if (!Convert.IsDBNull(itemRow.SubsidiaryAccountId))
                        {
                            journalDetail.SubsidiaryAccountId = Convert.ToInt32(itemRow.SubsidiaryAccountId);
                        }

                        if (!Convert.IsDBNull(itemRow.Debit))
                        {
                            journalDetail.Debit = Convert.ToDecimal(itemRow.Debit);
                        }

                        if (!Convert.IsDBNull(itemRow.Credit))
                        {
                            journalDetail.Credit = Convert.ToDecimal(itemRow.Credit);
                        }

                        if (!Convert.IsDBNull(itemRow.Remarks))
                        {
                            journalDetail.Remarks = Convert.ToString(itemRow.Remarks);
                        }

                        journalDetail.AccountId = Convert.ToInt32(itemRow.AccountId);
                        journalDetail.IsCancelled = false;
                        journalDetail.Save();
                        journalDetail.Reload();

                    }

                }

                progressBarControl1.PerformStep();
                progressBarControl1.Update();
            }
            */



            foreach (DataRowView drv in accountTransactionDetailBindingSource)
            {
                var account = new ChartOfAccount(session);

                account = account.Load(Convert.ToInt32(drv["AccountId"]));

                VoucherDetail voucherDetail = null;

                if (!Convert.IsDBNull(drv["VoucherDetailId"]))
                {
                    voucherDetail = VoucherDetail.GetByVoucherDetailId(Convert.ToInt32(drv["VoucherDetailId"]), session: session);
                }
                else if (!Convert.IsDBNull(drv["NewVoucherDetailId"]))
                {
                    voucherDetail = VoucherDetail.GetByVoucherDetailId(Convert.ToInt32(drv["NewVoucherDetailId"]), session: session);
                }

                if (voucherDetail == null)
                    voucherDetail = new VoucherDetail(session);

                voucherDetail.VoucherId = voucherHeader.VoucherId;

                voucherDetail.AccountId = Convert.ToInt32(drv["AccountId"]);


                if (!Convert.IsDBNull(drv["Credit"]))
                {
                    if (voucherDetail.LedgerId != null)
                        if (voucherDetail.LedgerId > 0)
                            voucherDetail.PreviousCredit = voucherDetail.Credit;
                    voucherDetail.Credit = Convert.ToDecimal(drv["Credit"]);
                }

                if (!Convert.IsDBNull(drv["Debit"]))
                {
                    if (voucherDetail.LedgerId != null)
                        if (voucherDetail.LedgerId > 0)
                            voucherDetail.PreviousDebit = voucherDetail.Debit;
                    voucherDetail.Debit = Convert.ToDecimal(drv["Debit"]);
                }

                if (voucherDetail.CustomerId != null && Convert.IsDBNull(drv["CustomerId"]))
                    voucherDetail.CustomerId = null;
                if (!Convert.IsDBNull(drv["CustomerId"]))
                {
                    voucherDetail.CustomerId = Convert.ToInt32(drv["CustomerId"]);
                }

                if (voucherDetail.ProviderId != null && Convert.IsDBNull(drv["ProviderId"]))
                    voucherDetail.ProviderId = null;

                if (!Convert.IsDBNull(drv["ProviderId"]))
                {
                    voucherDetail.ProviderId = Convert.ToInt32(drv["ProviderId"]);
                }


                if (voucherDetail.ContactId != null && Convert.IsDBNull(drv["ContactId"]))
                    voucherDetail.ContactId = null;

                if (!Convert.IsDBNull(drv["ContactId"]))
                {
                    voucherDetail.ContactId = Convert.ToInt32(drv["ContactId"]);
                }

                if (voucherDetail.PersonnelId != null && Convert.IsDBNull(drv["PersonnelId"]))
                    voucherDetail.PersonnelId = null;

                if (!Convert.IsDBNull(drv["PersonnelId"]))
                {
                    voucherDetail.PersonnelId = Convert.ToInt32(drv["PersonnelId"]);
                }

                if (voucherDetail.ClientId != null && Convert.IsDBNull(drv["ClientId"]))
                    voucherDetail.ClientId = null;

                if (!Convert.IsDBNull(drv["ClientId"]))
                {
                    voucherDetail.ClientId = Convert.ToInt32(drv["ClientId"]);
                }

                if (voucherDetail.MemberId != null && Convert.IsDBNull(drv["MemberId"]))
                    voucherDetail.MemberId = null;

                if (!Convert.IsDBNull(drv["MemberId"]))
                {
                    voucherDetail.MemberId = Convert.ToInt32(drv["MemberId"]);
                }

                if (voucherDetail.BranchId != null && Convert.IsDBNull(drv["BranchId"]))
                    voucherDetail.BranchId = null;

                if (!Convert.IsDBNull(drv["BranchId"]))
                {
                    voucherDetail.BranchId = Convert.ToInt32(drv["BranchId"]);
                }

                if (!Convert.IsDBNull(drv["AccountsReceivableId"]))
                {
                    voucherDetail.AccountsReceivableId = Convert.ToInt32(drv["AccountsReceivableId"]);
                }

                if (!Convert.IsDBNull(drv["AccountsReceivableNonTradeId"]))
                {
                    voucherDetail.AccountsReceivableNonTradeId = Convert.ToInt32(drv["AccountsReceivableNonTradeId"]);
                }

                if (!Convert.IsDBNull(drv["AccountsPayableId"]))
                {
                    voucherDetail.AccountsPayableId = Convert.ToInt32(drv["AccountsPayableId"]);
                }

                if (!Convert.IsDBNull(drv["AccountsPayableNonTradeId"]))
                {
                    voucherDetail.AccountsPayableNonTradeId = Convert.ToInt32(drv["AccountsPayableNonTradeId"]);
                }

                if (!Convert.IsDBNull(drv["AccountsPayableConfigId"]))
                {
                    voucherDetail.AccountsPayableConfigId = Convert.ToInt32(drv["AccountsPayableConfigId"]);
                }

                if (!Convert.IsDBNull(drv["AccountsReceivableConfigId"]))
                {
                    voucherDetail.AccountsReceivableConfigId = Convert.ToInt32(drv["AccountsReceivableConfigId"]);
                }

                if (voucherDetail.SubsidiaryAccountId != null && Convert.IsDBNull(drv["SubsidiaryAccountId"]))
                    voucherDetail.SubsidiaryAccountId = null;


                if (!Convert.IsDBNull(drv["SubsidiaryAccountId"]))
                {
                    voucherDetail.SubsidiaryAccountId = Convert.ToInt32(drv["SubsidiaryAccountId"]);
                }

                if (!Convert.IsDBNull(drv["CostCenterId"]))
                {
                    voucherDetail.CostCenterId = Convert.ToInt32(drv["CostCenterId"]);
                }

                if (!Convert.IsDBNull(drv["PurchaseRequestId"]))
                {
                    voucherDetail.PurchaseRequestId = Convert.ToInt32(drv["PurchaseRequestId"]);
                }

                if (!Convert.IsDBNull(drv["DepartmentId"]))
                {
                    voucherDetail.DepartmentId = Convert.ToInt32(drv["DepartmentId"]);
                }

                if (!Convert.IsDBNull(drv["DivisionId"]))
                {
                    voucherDetail.DivisionId = Convert.ToInt32(drv["DivisionId"]);
                }
                if (!Convert.IsDBNull(drv["SectionId"]))
                {
                    voucherDetail.SectionId = Convert.ToInt32(drv["SectionId"]);
                }

                if (!Convert.IsDBNull(drv["Remarks"]))
                {
                    voucherDetail.Remarks = Convert.ToString(drv["Remarks"]);
                }

                voucherDetail.TransactionDate = voucherHeader.TransactionDate;

                voucherDetail.Save();
                voucherDetail.Reload();

                //update payables register
                if (!Convert.IsDBNull(drv["AccountsPayableId"]))
                {
                    voucherDetail.AccountsPayableId = Convert.ToInt32(drv["AccountsPayableId"]);
                    AccountsPayableTrade apt = AccountsPayableTrade.GetByAccountsPayableTradeId((int)voucherDetail.AccountsPayableId);
                    if (apt != null)
                    {
                        apt.UpdateLiquidationVoucherDetailIds(voucherDetail.VoucherDetailId);

                        if (apt.Amount != voucherDetail.Credit && voucherDetail.Credit > 0) //change AP amount
                        {
                            decimal oldValue = apt.Amount;
                            apt.Amount = voucherDetail.Credit;
                            apt.Balance = apt.Amount - apt.AmountPaid;
                            TransactionLog transLog = new TransactionLog(session);
                            transLog.GetTransactionLogId(Convert.ToInt32(Globals.LoggedPersonnel.PersonnelId), voucherHeader.TransactionDate, Convert.ToString(voucherHeader.Name) + ", " + apt.Reference.Trim() + "  from " + Convert.ToString(oldValue) + " to " + Convert.ToString(apt.Amount) + " A/P ID#:" + apt.AccountsPayableId.ToString(), "Change Amount", hostBranch: Branch.GetByBranchId((int)voucherHeader.HostBranchId), MACAddress: Enterprise.Controls.Globals.System_MAC_Address, documentId: voucherHeader.DocumentId);
                        }

                        apt.Save();
                        apt.Reload();
                    }
                }
                //update receivable register
                if (!Convert.IsDBNull(drv["AccountsReceivableId"]))
                {
                    voucherDetail.AccountsReceivableId = Convert.ToInt32(drv["AccountsReceivableId"]);
                    AccountsReceivableTrade art = AccountsReceivableTrade.GetByAccountsReceivableTradeId((int)voucherDetail.AccountsReceivableId);
                    if (art != null)
                    {
                        art.UpdateLiquidationVoucherDetailIds(voucherDetail.VoucherDetailId);

                        if (art.Amount != voucherDetail.Debit && voucherDetail.Debit > 0) // change AR amount
                        {
                            decimal oldValue = art.Amount;
                            art.Amount = voucherDetail.Debit;
                            art.Balance = art.Amount - art.AmountPaid;
                            TransactionLog transLog = new TransactionLog(session);
                            transLog.GetTransactionLogId(Convert.ToInt32(Globals.LoggedPersonnel.PersonnelId), voucherHeader.TransactionDate, Convert.ToString(voucherHeader.Name) + ", " + art.Reference.Trim() + "  from " + Convert.ToString(oldValue) + " to " + Convert.ToString(art.Amount) + " A/R ID#:" + art.AccountsReceivableId.ToString(), "Change Amount", hostBranch: Branch.GetByBranchId((int)voucherHeader.HostBranchId), MACAddress: Enterprise.Controls.Globals.System_MAC_Address, documentId: voucherHeader.DocumentId);
                        }

                        art.Save();
                        art.Reload();
                    }
                }


                //store newly set VoucherDetailId
                if (Convert.IsDBNull(drv["NewVoucherDetailId"]))
                {
                    drv["NewVoucherDetailId"] = voucherDetail.VoucherDetailId;
                }


                if (account.IsCashAccount)
                {
                    CashMovementRegister cashMovementRegister = CashMovementRegister.GetByVoucherDetailId(voucherDetail.VoucherDetailId, session);
                    if (cashMovementRegister == null)
                    {
                        cashMovementRegister = new CashMovementRegister(session);
                        cashMovementRegister.VoucherDetailId = voucherDetail.VoucherDetailId;
                    }

                    cashMovementRegister.VoucherId = voucherDetail.VoucherId;
                    cashMovementRegister.TransactionDate = voucherHeader.TransactionDate;
                    cashMovementRegister.CashMovementDate = voucherHeader.TransactionDate;
                    cashMovementRegister.AccountId = voucherDetail.AccountId;
                    cashMovementRegister.DebitAmount = voucherDetail.Debit;
                    cashMovementRegister.CreditAmount = voucherDetail.Credit;

                    cashMovementRegister.DocCode = docInfo.DocCode;

                    cashMovementRegister.VoucherNumber = voucherHeader.VoucherNumber;

                    cashMovementRegister.PayingBank = account.AccountName;
                    cashMovementRegister.Payee = voucherHeader.Name;
                    if (cashMovementRegister.CreditAmount > 0)
                        cashMovementRegister.AmountInWords = cashMovementRegister.CreditAmount.ToString().ToWords(pointString: "& ");
                    if (cashMovementRegister.DebitAmount > 0)
                        cashMovementRegister.AmountInWords = cashMovementRegister.DebitAmount.ToString().ToWords(pointString: "& ");

                    if (!Convert.IsDBNull(drv["CustomerId"]))
                    {
                        cashMovementRegister.CustomerId = Convert.ToInt32(drv["CustomerId"]);
                    }

                    if (!Convert.IsDBNull(drv["ProviderId"]))
                    {
                        cashMovementRegister.ProviderId = Convert.ToInt32(drv["ProviderId"]);
                    }

                    if (!Convert.IsDBNull(drv["ContactId"]))
                    {
                        cashMovementRegister.ContactId = Convert.ToInt32(drv["ContactId"]);
                    }

                    if (!Convert.IsDBNull(drv["PersonnelId"]))
                    {
                        cashMovementRegister.PersonnelId = Convert.ToInt32(drv["PersonnelId"]);
                    }

                    if (!Convert.IsDBNull(drv["ClientId"]))
                    {
                        cashMovementRegister.ClientId = Convert.ToInt32(drv["ClientId"]);
                    }

                    if (!Convert.IsDBNull(drv["MemberId"]))
                    {
                        cashMovementRegister.MemberId = Convert.ToInt32(drv["MemberId"]);
                    }
                    if (!Convert.IsDBNull(drv["BranchId"]))
                    {
                        cashMovementRegister.BranchId = Convert.ToInt32(drv["BranchId"]);
                    }

                    if (!Convert.IsDBNull(drv["SubsidiaryAccountId"]))
                    {
                        cashMovementRegister.SubsidiaryAccountId = Convert.ToInt32(drv["SubsidiaryAccountId"]);
                    }
                    cashMovementRegister.Save();
                    cashMovementRegister.Reload();

                    if (voucherDetail.Credit > 0)
                    {
                        var bank = Bank.GetBankByAccountId(account.AccountId);
                        //delete entry from check register if already encoded
                        if (bank == null)
                        {
                            var chkRegister = CheckRegister.GetByVoucherId(voucherDetail.VoucherId);
                            if (chkRegister != null)
                            {
                                chkRegister.IsCancelled = true;

                                chkRegister.Delete();
                                chkRegister.Session.PurgeDeletedObjects();
                            }
                        }
                        //add entry to check register if not yet encoded
                        else
                        {
                            if (bank.AccountType == "CHECKING")
                            {
                                CheckRegister chkRegister = CheckRegister.GetByVoucherId(voucherDetail.VoucherId);
                                if (chkRegister == null)
                                {
                                    chkRegister = new CheckRegister(session);
                                }

                                chkRegister.BankId = bank.BankId;
                                chkRegister.VoucherId = voucherDetail.VoucherId;
                                chkRegister.VoucherDetailId = voucherDetail.VoucherDetailId;
                                chkRegister.TransactionDate = voucherHeader.TransactionDate;
                                chkRegister.CheckNumber = string.Empty;
                                chkRegister.CheckDate = DateTime.Now.Date;
                                chkRegister.CheckAmount = voucherDetail.Credit;
                                chkRegister.Payee = voucherHeader.Name;
                                chkRegister.PayingBank = bank.BankName;
                                chkRegister.UpdateCheckVoucherIds(voucherDetail.VoucherId);
                                chkRegister.Save();
                                chkRegister.Reload();
                            }
                        }


                    }
                }

            


                if (voucherHeader.IsValidated || voucherHeader.IsApproved || voucherHeader.IsChecked)
                {
                    if (Globals.CompanyAccountSetup != null)
                        if (Globals.CompanyAccountSetup.CashRegisterBalanceId > 0)
                        {
                            if (account.AccountId == Globals.CompanyAccountSetup.CashRegisterBalanceId)
                            {
                                arg.CRB_Credit = voucherDetail.Credit;
                                arg.CRB_Debit = voucherDetail.Debit;
                                arg.VoucherDetailId = voucherDetail.VoucherDetailId;

                                if (!IsByPassCashRegister)
                                    if (Enterprise.Controls.Globals.LoggedCashier != null)
                                    {
                                        //CashRegister cashRegister = CashRegister.GetByCashRegisterId(Convert.ToInt32(Enterprise.Controls.Globals.DefaultBranch.CashRegisterId), session: session);
                                        //if (cashRegister.IsOpen)
                                        //{
                                        CashRegisterTransactionDetail cashTransDetail = new Types.GeneratedTypes.XPO.CashRegisterTransactionDetail(session);
                                        if (arg.CRB_Credit > 0)
                                            Globals.CashRegisterCashOUT(cashRegisterId: (int)Enterprise.Controls.Globals.DefaultBranch.CashRegisterId, CashOutAmount: Convert.ToDecimal(arg.CRB_Credit), voucherHeader: voucherHeader, session: session, voucherDetailId: voucherDetail.VoucherDetailId);

                                        //cashTransDetail.DeductCash(Enterprise.Controls.Globals.LoggedCashier.CashierId, Convert.ToDecimal(arg.CRB_Credit), ref cashRegister, voucherHeader, session: session);
                                        if (arg.CRB_Debit > 0)
                                            //cashTransDetail.AddCash(Enterprise.Controls.Globals.LoggedCashier.CashierId, Convert.ToDecimal(arg.CRB_Debit), ref cashRegister, voucherHeader, session: session);
                                            Globals.CashRegisterCashIN(cashRegisterId: (int)Enterprise.Controls.Globals.DefaultBranch.CashRegisterId, CashInAmount: Convert.ToDecimal(arg.CRB_Debit), voucherHeader: voucherHeader, session: session, voucherDetailId: voucherDetail.VoucherDetailId);

                                        // }
                                    }
                            }



                        }

                    if (account.AccountId == Globals.CompanyAccountSetup.CashOnHandId)
                    {
                        arg.COH_Credit = voucherDetail.Credit;
                        arg.COH_Debit = voucherDetail.Debit;
                    }

                    if (account.AccountId == Globals.CompanyAccountSetup.CashOnBankId)
                    {
                        arg.COB_Credit = voucherDetail.Credit;
                        arg.COB_Debit = voucherDetail.Debit;
                    }

                    if (journalHeader != null)
                    {
                        var journalDetail = new JournalDetail(session);

                        journalDetail.JournalHeaderId = journalHeader.JournalHeaderId;

                        if (!Convert.IsDBNull(drv["CustomerId"]))
                        {
                            journalDetail.CustomerId = Convert.ToInt32(drv["CustomerId"]);
                        }

                        if (!Convert.IsDBNull(drv["ProviderId"]))
                        {
                            journalDetail.ProviderId = Convert.ToInt32(drv["ProviderId"]);
                        }

                        if (!Convert.IsDBNull(drv["ContactId"]))
                        {
                            journalDetail.ContactId = Convert.ToInt32(drv["ContactId"]);
                        }

                        if (!Convert.IsDBNull(drv["PersonnelId"]))
                        {
                            journalDetail.PersonnelId = Convert.ToInt32(drv["PersonnelId"]);
                        }

                        if (!Convert.IsDBNull(drv["ClientId"]))
                        {
                            journalDetail.ClientId = Convert.ToInt32(drv["ClientId"]);
                        }
                        if (!Convert.IsDBNull(drv["MemberId"]))
                        {
                            journalDetail.MemberId = Convert.ToInt32(drv["MemberId"]);
                        }

                        if (!Convert.IsDBNull(drv["BranchId"]))
                        {
                            journalDetail.BranchId = Convert.ToInt32(drv["BranchId"]);
                        }

                        if (!Convert.IsDBNull(drv["SubsidiaryAccountId"]))
                        {
                            journalDetail.SubsidiaryAccountId = Convert.ToInt32(drv["SubsidiaryAccountId"]);
                        }

                        if (!Convert.IsDBNull(drv["Debit"]))
                        {
                            journalDetail.Debit = Convert.ToDecimal(drv["Debit"]);
                        }

                        if (!Convert.IsDBNull(drv["Credit"]))
                        {
                            journalDetail.Credit = Convert.ToDecimal(drv["Credit"]);
                        }

                        if (!Convert.IsDBNull(drv["Remarks"]))
                        {
                            journalDetail.Remarks = Convert.ToString(drv["Remarks"]);
                        }

                        journalDetail.AccountId = Convert.ToInt32(drv["AccountId"]);
                        journalDetail.IsCancelled = false;
                        journalDetail.Save();
                        journalDetail.Reload();

                    }

                }




                progressBarControl1.PerformStep();
                progressBarControl1.Update();

            }
            
            progressBarControl1.Visible = false; 
            //catch (Exception err)
            //{
            //    Enterprise.Controls.Globals.LogError(err);
            //    MessageBox.Show(err.Message);
            //}
        }

        public void saveVoucherDetail(Dictionary<string, object> parameters, TaskCompletionSource<bool> previewShownTcs = null)
        {
            //try
            //{



          //  VoucherHeader voucherHeader, JournalHeader journalHeader, bool IsAccountInitialization = false, Session session = null
          //
          //
          //
            VoucherHeader voucherHeader = parameters.ContainsKey("VoucherHeader") ? (VoucherHeader)(parameters["VoucherHeader"]) : null;
            JournalHeader journalHeader = parameters.ContainsKey("JournalHeader") ? (JournalHeader)(parameters["Journal;Header"]) : null;
            Session session = parameters.ContainsKey("Session") ? (Session)(parameters["Session"]) : null;
            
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



            if (session == null)
                session = new Session();

            progressBarControl1.Visible = true;
            progressBarControl1.Reset();
            progressBarControl1.Properties.Step = 1;
            progressBarControl1.Properties.PercentView = true;
            progressBarControl1.Properties.Maximum = this.accountTransactionDetailBindingSource.Count;
            progressBarControl1.Properties.Minimum = 0;


            arg = new Enterprise.Controls.SaveVoucherDetailsEventArgs();
            arg.VoucherId = voucherHeader.VoucherId;
            arg.DocumentId = voucherHeader.DocumentId;


            person = Tag as Personnel;


            foreach (DataRowView drv in accountTransactionDetailBindingSource)
            {
                //var account = new ChartOfAccount(session);

                ChartOfAccount account = ChartOfAccount.GetByAccountId(Convert.ToInt32(drv["AccountId"]), session: session);

                VoucherDetail voucherDetail = null;

                if (!Convert.IsDBNull(drv["VoucherDetailId"]))
                {
                    voucherDetail = VoucherDetail.GetByVoucherDetailId(Convert.ToInt32(drv["VoucherDetailId"]), session: session);
                }
                else if (!Convert.IsDBNull(drv["NewVoucherDetailId"]))
                {
                    voucherDetail = VoucherDetail.GetByVoucherDetailId(Convert.ToInt32(drv["NewVoucherDetailId"]), session: session);
                }

                if (voucherDetail == null)
                    voucherDetail = new VoucherDetail(session);

                voucherDetail.VoucherId = voucherHeader.VoucherId;

                voucherDetail.AccountId = Convert.ToInt32(drv["AccountId"]);


                if (!Convert.IsDBNull(drv["Credit"]))
                {
                    if (voucherDetail.LedgerId != null)
                        // if already posted to a ledger
                        if (voucherDetail.LedgerId > 0)
                            //store previous value
                            voucherDetail.PreviousCredit = voucherDetail.Credit;

                        voucherDetail.Credit = Convert.ToDecimal(drv["Credit"]);


                }

                if (!Convert.IsDBNull(drv["Debit"]))
                {
                    if (voucherDetail.LedgerId != null)
                        if (voucherDetail.LedgerId > 0)
                            voucherDetail.PreviousDebit = voucherDetail.Debit;

                        voucherDetail.Debit = Convert.ToDecimal(drv["Debit"]);
                }

                if (voucherDetail.CustomerId != null && Convert.IsDBNull(drv["CustomerId"]))
                    voucherDetail.CustomerId = null;
                if (!Convert.IsDBNull(drv["CustomerId"]))
                {
                    voucherDetail.CustomerId = Convert.ToInt32(drv["CustomerId"]);
                }

                if (voucherDetail.ProviderId != null && Convert.IsDBNull(drv["ProviderId"]))
                    voucherDetail.ProviderId = null;

                if (!Convert.IsDBNull(drv["ProviderId"]))
                {
                    voucherDetail.ProviderId = Convert.ToInt32(drv["ProviderId"]);
                }


                if (voucherDetail.ContactId != null && Convert.IsDBNull(drv["ContactId"]))
                    voucherDetail.ContactId = null;

                if (!Convert.IsDBNull(drv["ContactId"]))
                {
                    voucherDetail.ContactId = Convert.ToInt32(drv["ContactId"]);
                }

                if (voucherDetail.PersonnelId != null && Convert.IsDBNull(drv["PersonnelId"]))
                    voucherDetail.PersonnelId = null;

                if (!Convert.IsDBNull(drv["PersonnelId"]))
                {
                    voucherDetail.PersonnelId = Convert.ToInt32(drv["PersonnelId"]);
                }

                if (voucherDetail.ClientId != null && Convert.IsDBNull(drv["ClientId"]))
                    voucherDetail.ClientId = null;

                if (!Convert.IsDBNull(drv["ClientId"]))
                {
                    voucherDetail.ClientId = Convert.ToInt32(drv["ClientId"]);
                }

                if (voucherDetail.MemberId != null && Convert.IsDBNull(drv["MemberId"]))
                    voucherDetail.MemberId = null;

                if (!Convert.IsDBNull(drv["MemberId"]))
                {
                    voucherDetail.MemberId = Convert.ToInt32(drv["MemberId"]);
                }

                if (voucherDetail.BranchId != null && Convert.IsDBNull(drv["BranchId"]))
                    voucherDetail.BranchId = null;

                if (!Convert.IsDBNull(drv["BranchId"]))
                {
                    voucherDetail.BranchId = Convert.ToInt32(drv["BranchId"]);
                }

                if (!Convert.IsDBNull(drv["AccountsReceivableId"]))
                {
                    voucherDetail.AccountsReceivableId = Convert.ToInt32(drv["AccountsReceivableId"]);
                }

                if (!Convert.IsDBNull(drv["AccountsReceivableNonTradeId"]))
                {
                    voucherDetail.AccountsReceivableNonTradeId = Convert.ToInt32(drv["AccountsReceivableNonTradeId"]);
                }

                if (!Convert.IsDBNull(drv["AccountsPayableId"]))
                {
                    voucherDetail.AccountsPayableId = Convert.ToInt32(drv["AccountsPayableId"]);
                }

                if (!Convert.IsDBNull(drv["AccountsPayableNonTradeId"]))
                {
                    voucherDetail.AccountsPayableNonTradeId = Convert.ToInt32(drv["AccountsPayableNonTradeId"]);
                }

                if (!Convert.IsDBNull(drv["AccountsPayableConfigId"]))
                {
                    voucherDetail.AccountsPayableConfigId = Convert.ToInt32(drv["AccountsPayableConfigId"]);
                }

                if (!Convert.IsDBNull(drv["AccountsReceivableConfigId"]))
                {
                    voucherDetail.AccountsReceivableConfigId = Convert.ToInt32(drv["AccountsReceivableConfigId"]);
                }

                if (voucherDetail.SubsidiaryAccountId != null && Convert.IsDBNull(drv["SubsidiaryAccountId"]))
                    voucherDetail.SubsidiaryAccountId = null;


                if (!Convert.IsDBNull(drv["SubsidiaryAccountId"]))
                {
                    voucherDetail.SubsidiaryAccountId = Convert.ToInt32(drv["SubsidiaryAccountId"]);
                }

                if (!Convert.IsDBNull(drv["CostCenterId"]))
                {
                    voucherDetail.CostCenterId = Convert.ToInt32(drv["CostCenterId"]);
                }

                if (!Convert.IsDBNull(drv["PurchaseRequestId"]))
                {
                    voucherDetail.PurchaseRequestId = Convert.ToInt32(drv["PurchaseRequestId"]);
                }

                if (!Convert.IsDBNull(drv["DepartmentId"]))
                {
                    voucherDetail.DepartmentId = Convert.ToInt32(drv["DepartmentId"]);
                }

                if (!Convert.IsDBNull(drv["DivisionId"]))
                {
                    voucherDetail.DivisionId = Convert.ToInt32(drv["DivisionId"]);
                }
                if (!Convert.IsDBNull(drv["SectionId"]))
                {
                    voucherDetail.SectionId = Convert.ToInt32(drv["SectionId"]);
                }

                if (!Convert.IsDBNull(drv["Remarks"]))
                {
                    voucherDetail.Remarks = Convert.ToString(drv["Remarks"]);
                }

                voucherDetail.TransactionDate = voucherHeader.TransactionDate;

                voucherDetail.IsCancelled = Convert.ToBoolean(drv["IsToBeCancelled"]);
                voucherDetail.Save();
                voucherDetail.Reload();

                if ((voucherDetail.PreviousCredit > 0 && voucherDetail.PreviousCredit != voucherDetail.Credit) || (voucherDetail.PreviousDebit > 0 && voucherDetail.PreviousDebit != voucherDetail.Debit))
                {

                    var VoucherDocInfo = DocumentInfoView.GetByDocumentId(voucherHeader.DocumentId, session);
                    var transLog = new TransactionLog(session);

                    string description = string.Empty;

                    if (voucherDetail.PreviousCredit > 0 && voucherDetail.PreviousCredit != voucherDetail.Credit)
                        description = $"Doc:{VoucherDocInfo.DocNo}, Doc#:{voucherHeader.DocumentId}, Voucher#:{voucherHeader.VoucherId}, VDetail#:{voucherDetail.VoucherDetailId},  Credit Old Value: {voucherDetail.PreviousCredit} New Value: {voucherDetail.Credit}";
                    if (voucherDetail.PreviousDebit > 0 && voucherDetail.PreviousDebit != voucherDetail.Debit)
                        description = $"Doc:{VoucherDocInfo.DocNo}, Doc#:{voucherHeader.DocumentId}, Voucher#:{voucherHeader.VoucherId}, VDetail#:{voucherDetail.VoucherDetailId},  Debit Old Value: {voucherDetail.PreviousDebit} New Value: {voucherDetail.Debit}";

                    Task<int> task = transLog.GetTransLogId(personnelId:Convert.ToInt32(Enterprise.Controls.Globals.LoggedPersonnel.PersonnelId),transactionDate: Convert.ToDateTime(DateTime.Now), description: description, action: "Voucher-Edit", hostBranch: Globals.DefaultBranch, MACAddress: Enterprise.Controls.Globals.System_MAC_Address, documentId: voucherHeader.DocumentId);

                }


                //update payables register
                if (!Convert.IsDBNull(drv["AccountsPayableId"]))
                {
                    voucherDetail.AccountsPayableId = Convert.ToInt32(drv["AccountsPayableId"]);
                    AccountsPayableTrade apt = AccountsPayableTrade.GetByAccountsPayableTradeId((int)voucherDetail.AccountsPayableId);
                    if (apt != null)
                    {
                        apt.UpdateLiquidationVoucherDetailIds(voucherDetail.VoucherDetailId);

                        if (apt.Amount != voucherDetail.Credit && voucherDetail.Credit > 0) //change AP amount
                        {
                            decimal oldValue = apt.Amount;
                            apt.Amount = voucherDetail.Credit;
                            apt.Balance = apt.Amount - apt.AmountPaid;
                            TransactionLog transLog = new TransactionLog(session);
                            transLog.GetTransactionLogId(Convert.ToInt32(Globals.LoggedPersonnel.PersonnelId), voucherHeader.TransactionDate, Convert.ToString(voucherHeader.Name) + ", " + apt.Reference.Trim() + "  from " + Convert.ToString(oldValue) + " to " + Convert.ToString(apt.Amount) + " A/P ID#:" + apt.AccountsPayableId.ToString(), "Change Amount", hostBranch: Branch.GetByBranchId((int)voucherHeader.HostBranchId), MACAddress: Enterprise.Controls.Globals.System_MAC_Address, documentId: voucherHeader.DocumentId);
                        }

                        apt.Save();
                        apt.Reload();
                    }
                }
                //update receivable register
                if (!Convert.IsDBNull(drv["AccountsReceivableId"]))
                {
                    voucherDetail.AccountsReceivableId = Convert.ToInt32(drv["AccountsReceivableId"]);
                    AccountsReceivableTrade art = AccountsReceivableTrade.GetByAccountsReceivableTradeId((int)voucherDetail.AccountsReceivableId);
                    if (art != null)
                    {
                        art.UpdateLiquidationVoucherDetailIds(voucherDetail.VoucherDetailId);

                        if (art.Amount != voucherDetail.Debit && voucherDetail.Debit > 0) // change AR amount
                        {
                            decimal oldValue = art.Amount;
                            art.Amount = voucherDetail.Debit;
                            art.Balance = art.Amount - art.AmountPaid;
                            TransactionLog transLog = new TransactionLog(session);
                            transLog.GetTransactionLogId(Convert.ToInt32(Globals.LoggedPersonnel.PersonnelId), voucherHeader.TransactionDate, Convert.ToString(voucherHeader.Name) + ", " + art.Reference.Trim() + "  from " + Convert.ToString(oldValue) + " to " + Convert.ToString(art.Amount) + " A/R ID#:" + art.AccountsReceivableId.ToString(), "Change Amount", hostBranch: Branch.GetByBranchId((int)voucherHeader.HostBranchId), MACAddress: Enterprise.Controls.Globals.System_MAC_Address, documentId: voucherHeader.DocumentId);
                        }

                        art.Save();
                        art.Reload();
                    }
                }


                //store newly set VoucherDetailId
                if (Convert.IsDBNull(drv["NewVoucherDetailId"]))
                {
                    drv["NewVoucherDetailId"] = voucherDetail.VoucherDetailId;
                }

                if (account.IsCashAccount)
                {
                    CashMovementRegister cashMovementRegister = CashMovementRegister.GetByVoucherDetailId(voucherDetail.VoucherDetailId, session);
                    if (cashMovementRegister == null)
                    {
                        cashMovementRegister = new CashMovementRegister(session);
                        cashMovementRegister.VoucherDetailId = voucherDetail.VoucherDetailId;
                    }

                    cashMovementRegister.VoucherId = voucherDetail.VoucherId;
                    cashMovementRegister.TransactionDate = voucherHeader.TransactionDate;
                    cashMovementRegister.CashMovementDate = voucherHeader.TransactionDate;
                    cashMovementRegister.AccountId = voucherDetail.AccountId;
                    cashMovementRegister.DebitAmount = voucherDetail.Debit;
                    cashMovementRegister.CreditAmount = voucherDetail.Credit;
                    cashMovementRegister.DocCode = this.DocCode;
                    cashMovementRegister.VoucherNumber = voucherHeader.VoucherNumber;

                    cashMovementRegister.PayingBank = account.AccountName;
                    cashMovementRegister.Payee = voucherHeader.Name;
                    if (cashMovementRegister.CreditAmount > 0)
                        cashMovementRegister.AmountInWords = cashMovementRegister.CreditAmount.ToString().ToWords(pointString: "& ");
                    if (cashMovementRegister.DebitAmount > 0)
                        cashMovementRegister.AmountInWords = cashMovementRegister.DebitAmount.ToString().ToWords(pointString: "& ");



                    if (!Convert.IsDBNull(drv["CustomerId"]))
                    {
                        cashMovementRegister.CustomerId = Convert.ToInt32(drv["CustomerId"]);
                    }

                    if (!Convert.IsDBNull(drv["ProviderId"]))
                    {
                        cashMovementRegister.ProviderId = Convert.ToInt32(drv["ProviderId"]);
                    }

                    if (!Convert.IsDBNull(drv["ContactId"]))
                    {
                        cashMovementRegister.ContactId = Convert.ToInt32(drv["ContactId"]);
                    }

                    if (!Convert.IsDBNull(drv["PersonnelId"]))
                    {
                        cashMovementRegister.PersonnelId = Convert.ToInt32(drv["PersonnelId"]);
                    }

                    if (!Convert.IsDBNull(drv["ClientId"]))
                    {
                        cashMovementRegister.ClientId = Convert.ToInt32(drv["ClientId"]);
                    }

                    if (!Convert.IsDBNull(drv["MemberId"]))
                    {
                        cashMovementRegister.MemberId = Convert.ToInt32(drv["MemberId"]);
                    }
                    if (!Convert.IsDBNull(drv["BranchId"]))
                    {
                        cashMovementRegister.BranchId = Convert.ToInt32(drv["BranchId"]);
                    }

                    if (!Convert.IsDBNull(drv["SubsidiaryAccountId"]))
                    {
                        cashMovementRegister.SubsidiaryAccountId = Convert.ToInt32(drv["SubsidiaryAccountId"]);
                    }
                    cashMovementRegister.Save();
                    cashMovementRegister.Reload();

                    if (voucherDetail.Credit > 0)
                    {
                        var bank = Bank.GetBankByAccountId(account.AccountId);
                        //delete entry from check register if already encoded
                        if (bank == null)
                        {
                            var chkRegister = CheckRegister.GetByVoucherId(voucherDetail.VoucherId);
                            if (chkRegister != null)
                            {
                                chkRegister.IsCancelled = true;

                                chkRegister.Delete();
                                chkRegister.Session.PurgeDeletedObjects();
                            }
                        }
                        //add entry to check register if not yet encoded
                        else
                        {
                            if (bank.AccountType == "CHECKING")
                            {
                                CheckRegister chkRegister = CheckRegister.GetByVoucherId(voucherDetail.VoucherId);
                                if (chkRegister == null)
                                {
                                    chkRegister = new CheckRegister(session);
                                }

                                chkRegister.BankId = bank.BankId;
                                chkRegister.VoucherId = voucherDetail.VoucherId;
                                chkRegister.VoucherDetailId = voucherDetail.VoucherDetailId;
                                chkRegister.TransactionDate = voucherHeader.TransactionDate;
                                chkRegister.CheckNumber = string.Empty;
                                chkRegister.CheckDate = DateTime.MinValue;
                                chkRegister.CheckAmount = voucherDetail.Credit;
                                chkRegister.Payee = voucherHeader.Name;
                                chkRegister.PayingBank = bank.BankName;
                                chkRegister.UpdateCheckVoucherIds(voucherDetail.VoucherId);
                                chkRegister.Save();
                                chkRegister.Reload();
                            }
                        }


                    }
                }

                if (voucherHeader.IsValidated || voucherHeader.IsApproved || voucherHeader.IsChecked)
                {
                    if (Globals.CompanyAccountSetup != null)
                        if (Globals.CompanyAccountSetup.CashRegisterBalanceId > 0)
                        {
                            if (account.AccountId == Globals.CompanyAccountSetup.CashRegisterBalanceId)
                            {
                                arg.CRB_Credit = voucherDetail.Credit;
                                arg.CRB_Debit = voucherDetail.Debit;
                                arg.VoucherDetailId = voucherDetail.VoucherDetailId;

                                if (!IsByPassCashRegister)
                                    if (Enterprise.Controls.Globals.LoggedCashier != null)
                                    {
                                        //CashRegister cashRegister = CashRegister.GetByCashRegisterId(Convert.ToInt32(Enterprise.Controls.Globals.DefaultBranch.CashRegisterId), session: session);
                                        //if (cashRegister.IsOpen)
                                        //{
                                        CashRegisterTransactionDetail cashTransDetail = new Types.GeneratedTypes.XPO.CashRegisterTransactionDetail(session);
                                        if (arg.CRB_Credit > 0)
                                            Globals.CashRegisterCashOUT(cashRegisterId: (int)Enterprise.Controls.Globals.DefaultBranch.CashRegisterId, CashOutAmount: Convert.ToDecimal(arg.CRB_Credit), voucherHeader: voucherHeader, session: session, voucherDetailId: voucherDetail.VoucherDetailId);

                                        //cashTransDetail.DeductCash(Enterprise.Controls.Globals.LoggedCashier.CashierId, Convert.ToDecimal(arg.CRB_Credit), ref cashRegister, voucherHeader, session: session);
                                        if (arg.CRB_Debit > 0)
                                            //cashTransDetail.AddCash(Enterprise.Controls.Globals.LoggedCashier.CashierId, Convert.ToDecimal(arg.CRB_Debit), ref cashRegister, voucherHeader, session: session);
                                            Globals.CashRegisterCashIN(cashRegisterId: (int)Enterprise.Controls.Globals.DefaultBranch.CashRegisterId, CashInAmount: Convert.ToDecimal(arg.CRB_Debit), voucherHeader: voucherHeader, session: session, voucherDetailId: voucherDetail.VoucherDetailId);

                                        // }
                                    }
                            }



                        }

                    if (account.AccountId == Globals.CompanyAccountSetup.CashOnHandId)
                    {
                        arg.COH_Credit = voucherDetail.Credit;
                        arg.COH_Debit = voucherDetail.Debit;
                    }

                    if (account.AccountId == Globals.CompanyAccountSetup.CashOnBankId)
                    {
                        arg.COB_Credit = voucherDetail.Credit;
                        arg.COB_Debit = voucherDetail.Debit;
                    }

                    if (journalHeader != null)
                    {
                        var journalDetail = new JournalDetail(session);

                        journalDetail.JournalHeaderId = journalHeader.JournalHeaderId;

                        if (!Convert.IsDBNull(drv["CustomerId"]))
                        {
                            journalDetail.CustomerId = Convert.ToInt32(drv["CustomerId"]);
                        }

                        if (!Convert.IsDBNull(drv["ProviderId"]))
                        {
                            journalDetail.ProviderId = Convert.ToInt32(drv["ProviderId"]);
                        }

                        if (!Convert.IsDBNull(drv["ContactId"]))
                        {
                            journalDetail.ContactId = Convert.ToInt32(drv["ContactId"]);
                        }

                        if (!Convert.IsDBNull(drv["PersonnelId"]))
                        {
                            journalDetail.PersonnelId = Convert.ToInt32(drv["PersonnelId"]);
                        }

                        if (!Convert.IsDBNull(drv["ClientId"]))
                        {
                            journalDetail.ClientId = Convert.ToInt32(drv["ClientId"]);
                        }
                        if (!Convert.IsDBNull(drv["MemberId"]))
                        {
                            journalDetail.MemberId = Convert.ToInt32(drv["MemberId"]);
                        }

                        if (!Convert.IsDBNull(drv["BranchId"]))
                        {
                            journalDetail.BranchId = Convert.ToInt32(drv["BranchId"]);
                        }

                        if (!Convert.IsDBNull(drv["SubsidiaryAccountId"]))
                        {
                            journalDetail.SubsidiaryAccountId = Convert.ToInt32(drv["SubsidiaryAccountId"]);
                        }

                        if (!Convert.IsDBNull(drv["Debit"]))
                        {
                            journalDetail.Debit = Convert.ToDecimal(drv["Debit"]);
                        }

                        if (!Convert.IsDBNull(drv["Credit"]))
                        {
                            journalDetail.Credit = Convert.ToDecimal(drv["Credit"]);
                        }

                        if (!Convert.IsDBNull(drv["Remarks"]))
                        {
                            journalDetail.Remarks = Convert.ToString(drv["Remarks"]);
                        }

                        journalDetail.AccountId = Convert.ToInt32(drv["AccountId"]);
                        journalDetail.IsCancelled = false;
                        journalDetail.Save();
                        journalDetail.Reload();

                    }

                }

                enterpriseDataset.AccountTransactionDetail.AcceptChanges();
               // drv.AcceptChanges();
                progressBarControl1.PerformStep();
                progressBarControl1.Update();

            }

            progressBarControl1.Visible = false;
 
            //catch (Exception err)
            //{
            //    Enterprise.Controls.Globals.LogError(err);
            //    MessageBox.Show(err.Message);
            //}
        }



        public bool IsValid()
        {
            bool returnValue = false;
            foreach (DataRowView drv in accountTransactionDetailBindingSource)
            {
                int accountId = Convert.ToInt32(drv["AccountId"]);
                var account = ChartOfAccount.GetByAccountId(accountId);
                var creditAmount = Convert.ToDecimal(drv["Credit"]);

                if (Globals.CompanyAccountSetup != null)
                {
                    if (Globals.CompanyAccountSetup.CashRegisterBalanceId > 0)
                    {
                        if (account.AccountId == Globals.CompanyAccountSetup.CashRegisterBalanceId)
                        {
                            //arg.CRB_Credit = voucherDetail.Credit;
                            // arg.CRB_Debit = voucherDetail.Debit;

                            VoucherDetail voucherDetail = null;

                            if (!Convert.IsDBNull(drv["VoucherDetailId"]))
                            {
                                voucherDetail = VoucherDetail.GetByVoucherDetailId(Convert.ToInt32(drv["VoucherDetailId"]));
                            }
                            if (voucherDetail == null)
                            {
                                if (!IsByPassCashRegister)
                                    if (Enterprise.Controls.Globals.LoggedCashier != null)
                                    {
                                        CashRegister cashRegister = CashRegister.GetByCashRegisterId(Convert.ToInt32(Enterprise.Controls.Globals.DefaultBranch.CashRegisterId));
                                        if (cashRegister.IsOpen)
                                        {
                                            if (creditAmount > cashRegister.EndingCashBalance)
                                            {
                                                returnValue = false;
                                                MessageBox.Show("Cash cash balance not enough. Available Cash Balance is  " + string.Format("{0:n2}", cashRegister.EndingCashBalance));
                                            }
                                            else
                                                returnValue = true;
                                        }
                                        else
                                        {
                                            returnValue = false;
                                            MessageBox.Show("Cash Transaction Is Closed Cannot continue. Pls Open Cash Transaction.");
                                        }
                                    }
                                    else
                                    {
                                        returnValue = false;
                                        MessageBox.Show("You are not authorized to disburse cash online. Only personnel with cashering functions are allowed. Cannot continue.");
                                    }
                            }
                            else
                                returnValue = true;
                        }
                    }
                    else
                        returnValue = true;
                    if (account.IsCashAccount && creditAmount > 0)
                    {
                        if (Globals.LoggedCashier == null)
                        {
                            returnValue = false;
                            MessageBox.Show("You are not authorized to disburse cash online. Only personnel with cashering functions are allowed. Cannot continue.");

                        }
                        else
                            returnValue = true;
                    }
                    else
                        returnValue=true;

                }
            }
            return returnValue;
        }

        public void saveVoucherDetail(ref BeginningBalance begBal)
        {
            Session session = new Session();
            try
            {

                progressBarControl1.Visible = true;
                progressBarControl1.Reset();
                progressBarControl1.Properties.Step = 1;
                progressBarControl1.Properties.PercentView = true;
                progressBarControl1.Properties.Maximum = this.accountTransactionDetailBindingSource.Count;
                progressBarControl1.Properties.Minimum = 0;


                person = Enterprise.Controls.Globals.LoggedPersonnel;


                foreach (DataRowView drv in accountTransactionDetailBindingSource)
                {
                    var account = new ChartOfAccount(session);
                    account = account.Load(Convert.ToInt32(drv["AccountId"]));

                    var begBalance = new BeginningBalance(session);
                    begBalance.TransactionDate = begBal.TransactionDate;
                    begBalance.Remarks = begBal.Remarks;
                    begBalance.Reference = Convert.ToString(drv["Reference"]);
                    begBalance.EncodedBy = begBal.EncodedBy;
                    begBalance.Remarks = Convert.ToString(drv["Remarks"]);
                    begBalance.Encoded = begBal.Encoded;
                    begBalance.DocumentId = begBal.DocumentId;

                    begBalance.AccountId = Convert.ToInt32(drv["AccountId"]);

                    if (!Convert.IsDBNull(drv["CustomerId"]))
                    {
                        begBalance.CustomerId = Convert.ToInt32(drv["CustomerId"]);
                    }

                    if (!Convert.IsDBNull(drv["ProviderId"]))
                    {
                        begBalance.ProviderId = Convert.ToInt32(drv["ProviderId"]);
                    }

                    if (!Convert.IsDBNull(drv["ContactId"]))
                    {
                        begBalance.ContactId = Convert.ToInt32(drv["ContactId"]);
                    }

                    if (!Convert.IsDBNull(drv["PersonnelId"]))
                    {
                        begBalance.PersonnelId = Convert.ToInt32(drv["PersonnelId"]);
                    }

                    if (!Convert.IsDBNull(drv["ClientId"]))
                    {
                        begBalance.ClientId = Convert.ToInt32(drv["ClientId"]);
                    }

                    if (!Convert.IsDBNull(drv["MemberId"]))
                    {
                        begBalance.MemberId = Convert.ToInt32(drv["MemberId"]);
                    }
                    if (!Convert.IsDBNull(drv["BranchId"]))
                    {
                        begBalance.BranchId = Convert.ToInt32(drv["BranchId"]);
                    }
                    if (!Convert.IsDBNull(drv["AccountsReceivableId"]))
                    {
                        begBalance.AccountsReceivableId = Convert.ToInt32(drv["AccountsReceivableId"]);
                    }

                    if (!Convert.IsDBNull(drv["AccountsReceivableNonTradeId"]))
                    {
                        begBalance.AccountsReceivableNonTradeId = Convert.ToInt32(drv["AccountsReceivableNonTradeId"]);
                    }

                    if (!Convert.IsDBNull(drv["AccountsPayableId"]))
                    {
                        begBalance.AccountsPayableId = Convert.ToInt32(drv["AccountsPayableId"]);
                    }

                    if (!Convert.IsDBNull(drv["AccountsPayableNonTradeId"]))
                    {
                        begBalance.AccountsPayableNonTradeId = Convert.ToInt32(drv["AccountsPayableNonTradeId"]);
                    }

                    if (!Convert.IsDBNull(drv["AccountsPayableConfigId"]))
                    {
                        begBalance.AccountsPayableConfigId = Convert.ToInt32(drv["AccountsPayableConfigId"]);
                    }

                    if (!Convert.IsDBNull(drv["AccountsReceivableConfigId"]))
                    {
                        begBalance.AccountsReceivableConfigId = Convert.ToInt32(drv["AccountsReceivableConfigId"]);
                    }

                    if (!Convert.IsDBNull(drv["SubsidiaryAccountId"]))
                    {
                        begBalance.SubsidiaryAccountId = Convert.ToInt32(drv["SubsidiaryAccountId"]);
                    }


                    if (!Convert.IsDBNull(drv["Credit"]))
                    {
                        begBalance.CreditBalance = Convert.ToDecimal(drv["Credit"]);
                    }

                    if (!Convert.IsDBNull(drv["Debit"]))
                    {
                        begBalance.DebitBalance = Convert.ToDecimal(drv["Debit"]);
                    }

                    if (!Convert.IsDBNull(drv["DateLastUpdated"]))
                        begBalance.DateLastUpdated = Convert.ToDateTime(drv["DateLastUpdated"]);

                    //if (!Convert.IsDBNull(drv["AccountsPayableConfigId"]))
                    //{
                    //    voucherDetail.AccountsPayableConfigId = Convert.ToInt32(drv["AccountsPayableConfigId"]);
                    //}
                    //if (!Convert.IsDBNull(drv["AccountsReceivableConfigId"]))
                    //{
                    //    voucherDetail.AccountsPayableConfigId = Convert.ToInt32(drv["AccountsReceivableConfigId"]);
                    //}

                    begBalance.HostBranchId = Enterprise.Controls.Globals.DefaultBranch.BranchId;
                    begBalance.Save();
                    begBalance.Reload();

                    var vh = TranslateFromBeginningBalance(begBalance, person);

                    var dr = drv;

                    Object returnObject = null;

                    UpdateSubsidiaryLedger(ref vh, ref account, ref dr, begBalance.Reference, begBalance.Remarks, begBalance.DateLastUpdated, out returnObject, arConfig: arConfig, apConfig: apConfig);

                    if (account.HasSubsidiary)
                        UpdateOtherLedgers(ref vh, ref account, ref dr, begBalance.Reference, begBal.Remarks, session: session);

                    progressBarControl1.PerformStep();
                    progressBarControl1.Update();

                }

                progressBarControl1.Visible = false;

            }
            catch (Exception err)
            {
                Enterprise.Controls.Globals.LogError(err);
                MessageBox.Show(err.Message);
            }
        }

        public VoucherHeader TranslateFromBeginningBalance(BeginningBalance begBal, Personnel pers)
        {
            var voucherHeader = new VoucherHeader();
            voucherHeader.TransactionDate = begBal.TransactionDate;
            voucherHeader.DatePrepared = DateTime.Now;
            voucherHeader.DocumentId = begBal.DocumentId;
            if (begBal.CustomerId > 0)
            {
                voucherHeader.CustomerId = begBal.CustomerId;
            }
            if (begBal.ContactId > 0)
            {
                voucherHeader.ContactId = begBal.ContactId;
            }
            if (begBal.ProviderId > 0)
            {
                voucherHeader.ProviderId = begBal.ProviderId;
            }
            if (begBal.PersonnelId > 0)
            {
                voucherHeader.PersonnelId = begBal.PersonnelId;
            }
            if (begBal.BranchId > 0)
            {
                voucherHeader.BranchId = begBal.BranchId;
            }
            if (begBal.MemberId > 0)
            {
                voucherHeader.MemberId = begBal.MemberId;
            }
            if (begBal.Remarks != null)
            {
                voucherHeader.Particulars = begBal.Remarks;
            }
            voucherHeader.PreparedBy = pers.Username;
            voucherHeader.IsValidated = false;
            voucherHeader.IsCancelled = false;

            return voucherHeader;
        }


        public void UpdateSubsidiaryLedger(ref VoucherHeader voucherHeader, ref ChartOfAccount account, ref DataRowView drv, string reference, string remarks, DateTime DateLastUpdated, out Object returnObject, AccountsReceivableConfig arConfig = null, AccountsPayableConfig apConfig = null, bool IsBeginningBalance = false, bool IsForce=false)
        {
            returnObject = null;
            //try
            //{
            person = Globals.LoggedPersonnel;

            int? nProviderId = null;
            if (!Convert.IsDBNull(drv["ProviderId"]))
            {

                nProviderId = Convert.ToInt32(drv["ProviderId"]);

                if (voucherHeader.ProviderId > 0 && Convert.IsDBNull(drv["ProviderId"]))

                    nProviderId = Convert.ToInt32(voucherHeader.ProviderId);

                // apTrade = AccountsPayableTrade.GetUnPaidByProviderIdAndAccountId(accountId: account.AccountId, ProviderId: (int)nProviderId, hostBranchId: Enterprise.Controls.Globals.DefaultBranch.BranchId);
            }

            int? nBranchId = null;
            if (!Convert.IsDBNull(drv["BranchId"]))
            {

                nBranchId = Convert.ToInt32(drv["BranchId"]);

                if (voucherHeader.BranchId > 0 && Convert.IsDBNull(drv["BranchId"]))

                    nBranchId = Convert.ToInt32(voucherHeader.BranchId);

                // apTrade = AccountsPayableTrade.GetUnPaidByBranchIdAndAccountId(accountId: account.AccountId, BranchId: (int)nBranchId, hostBranchId: Enterprise.Controls.Globals.DefaultBranch.BranchId);
            }

            int? nPersonnelId = null;
            if (!Convert.IsDBNull(drv["PersonnelId"]))
            {

                nPersonnelId = Convert.ToInt32(drv["PersonnelId"]);

                if (voucherHeader.PersonnelId > 0 && Convert.IsDBNull(drv["PersonnelId"]))

                    nPersonnelId = Convert.ToInt32(voucherHeader.PersonnelId);

                //apTrade = AccountsPayableTrade.GetUnPaidByPersonnelIdAndAccountId(accountId: account.AccountId, PersonnelId: (int)nPersonnelId, hostBranchId: Enterprise.Controls.Globals.DefaultBranch.BranchId);
            }

            int? nContactId = null;
            if (!Convert.IsDBNull(drv["ContactId"]))
            {

                nContactId = Convert.ToInt32(drv["ContactId"]);

                if (voucherHeader.ContactId > 0 && Convert.IsDBNull(drv["ContactId"]))

                    nContactId = Convert.ToInt32(voucherHeader.ContactId);

                //apTrade = AccountsPayableTrade.GetUnPaidByContactIdAndAccountId(accountId: account.AccountId, ContactId: (int)nContactId, hostBranchId: Enterprise.Controls.Globals.DefaultBranch.BranchId);
            }

            int? nCustomerId = null;
            if (!Convert.IsDBNull(drv["CustomerId"]))
            {

                nCustomerId = Convert.ToInt32(drv["CustomerId"]);

                if (voucherHeader.CustomerId > 0 && Convert.IsDBNull(drv["CustomerId"]))

                    nCustomerId = Convert.ToInt32(voucherHeader.CustomerId);

                //apTrade = AccountsPayableTrade.GetUnPaidByCustomerIdAndAccountId(accountId: account.AccountId, CustomerId: (int)nCustomerId, hostBranchId: Enterprise.Controls.Globals.DefaultBranch.BranchId);
            }

            int? nClientId = null;
            if (!Convert.IsDBNull(drv["ClientId"]))
            {

                nClientId = Convert.ToInt32(drv["ClientId"]);

                if (voucherHeader.ClientId > 0 && Convert.IsDBNull(drv["ClientId"]))

                    nClientId = Convert.ToInt32(voucherHeader.ClientId);

                //apTrade = AccountsPayableTrade.GetUnPaidByClientIdAndAccountId(accountId: account.AccountId, ClientId: (int)nClientId, hostBranchId: Enterprise.Controls.Globals.DefaultBranch.BranchId);
            }

            int? nMemberId = null;
            if (!Convert.IsDBNull(drv["MemberId"]))
            {

                nMemberId = Convert.ToInt32(drv["MemberId"]);

                if (voucherHeader.MemberId > 0 && Convert.IsDBNull(drv["MemberId"]))

                    nMemberId = Convert.ToInt32(voucherHeader.MemberId);

                //apTrade = AccountsPayableTrade.GetUnPaidByMemberIdAndAccountId(accountId: account.AccountId, MemberId: (int)nMemberId, hostBranchId: Enterprise.Controls.Globals.DefaultBranch.BranchId);
            }

            int? nSubsidiaryAccountId = null;
            if (!Convert.IsDBNull(drv["SubsidiaryAccountId"]))
            {

                nSubsidiaryAccountId = Convert.ToInt32(drv["SubsidiaryAccountId"]);

                if (voucherHeader.SubsidiaryAccountId > 0 && Convert.IsDBNull(drv["SubsidiaryAccountId"]))

                    nSubsidiaryAccountId = Convert.ToInt32(voucherHeader.SubsidiaryAccountId);

                // apTrade = AccountsPayableTrade.GetUnPaidBySubsidiaryAccountIdAndAccountId(accountId: account.AccountId, SubsidiaryAccountId: (int)nSubsidiaryAccountId, hostBranchId: Enterprise.Controls.Globals.DefaultBranch.BranchId);
            }

            int? nDepartmentId = null;
            if (!Convert.IsDBNull(drv["DepartmentId"]))
            {

                nDepartmentId = Convert.ToInt32(drv["DepartmentId"]);

                if (voucherHeader.DepartmentId > 0 && Convert.IsDBNull(drv["DepartmentId"]))

                    nDepartmentId = Convert.ToInt32(voucherHeader.DepartmentId);

                //apTrade = AccountsPayableTrade.GetUnPaidByDepartmentIdAndAccountId(accountId: account.AccountId, DepartmentId: (int)nDepartmentId, hostBranchId: Enterprise.Controls.Globals.DefaultBranch.BranchId);
            }

            int? nDivisionId = null;
            if (!Convert.IsDBNull(drv["DivisionId"]))
            {

                nDivisionId = Convert.ToInt32(drv["DivisionId"]);

                if (voucherHeader.DivisionId > 0 && Convert.IsDBNull(drv["DivisionId"]))

                    nDivisionId = Convert.ToInt32(voucherHeader.DivisionId);

                //apTrade = AccountsPayableTrade.GetUnPaidByDivisionIdAndAccountId(accountId: account.AccountId, DivisionId: (int)nDivisionId, hostBranchId: Enterprise.Controls.Globals.DefaultBranch.BranchId);
            }

            int? nSectionId = null;
            if (!Convert.IsDBNull(drv["SectionId"]))
            {

                nSectionId = Convert.ToInt32(drv["SectionId"]);

                if (voucherHeader.SectionId > 0 && Convert.IsDBNull(drv["SectionId"]))

                    nSectionId = Convert.ToInt32(voucherHeader.SectionId);

                //apTrade = AccountsPayableTrade.GetUnPaidBySectionIdAndAccountId(accountId: account.AccountId, SectionId: (int)nSectionId, hostBranchId: Enterprise.Controls.Globals.DefaultBranch.BranchId);
            }





            if (!voucherHeader.IsCancelled || IsForce)
            {

                if (apConfig == null)
                    if (!Convert.IsDBNull(drv["AccountsPayableConfigId"]))
                        apConfig = AccountsPayableConfig.GetByAccountsPayableConfigId(Convert.ToInt32(drv["AccountsPayableConfigId"]));

                if (arConfig == null)
                    if (!Convert.IsDBNull(drv["AccountsReceivableConfigId"]))
                        arConfig = AccountsReceivableConfig.GetByAccountsReceivableConfigId(Convert.ToInt32(drv["AccountsReceivableConfigId"]));

                // apConfig = apConfig.GetByCreditAccountId(account.AccountId);
                //arConfig = arConfig.GetByDebitAccountId(account.AccountId);

                //if arconfig not null
                if (arConfig != null)
                {

                    if (arConfig.IsTrade)
                    {
                        var arTrade = new AccountsReceivableTrade();

                        if (arConfig != null)
                            arTrade.AccountsReceivableConfigId = arConfig.AccountsReceivableConfigId;

                        //if new A/R Trade
                        if (Convert.IsDBNull(drv["AccountsReceivableId"]))
                        {



                            arTrade.DocumentId = voucherHeader.DocumentId;
                            arTrade.Reference = voucherHeader.VoucherNumber;
                            arTrade.TransactionDate = voucherHeader.TransactionDate;
                            arTrade.HostBranchId = Enterprise.Controls.Globals.DefaultBranch.BranchId;

                            if (IsBeginningBalance)
                                arTrade.IsSurcharged = true; //used for water billing

                            if (arTrade != null)
                            {
                                if (arTrade.AccountsReceivableId > 0)
                                    drv["AccountsReceivableId"] = arTrade.AccountsReceivableId;
                                drv["AccountsReceivableId"] =  UpdateARTrade(arTrade: ref arTrade, drv: drv, voucherHeader: voucherHeader, DateLastUpdated: DateLastUpdated, remarks: remarks, reference: reference, IsForced: IsForce, ProviderId: nProviderId, BranchId: nBranchId, CustomerId: nCustomerId, ClientId: nClientId, ContactId: nContactId, MemberId: nMemberId, PersonnelId: nPersonnelId, SubsidiaryAccountId: nSubsidiaryAccountId, DepartmentId: nDepartmentId, DivisionId: nDivisionId, SectionId: nSectionId);
                            }
                            else
                                drv["AccountsReceivableId"] =  UpdateARTrade(arTrade: ref arTrade, drv: drv, voucherHeader: voucherHeader, DateLastUpdated: DateLastUpdated, remarks: remarks, reference: reference, IsForced: IsForce, ProviderId: nProviderId, BranchId: nBranchId, CustomerId:  nCustomerId, ClientId: nClientId, ContactId: nContactId, MemberId: nMemberId, PersonnelId: nPersonnelId, SubsidiaryAccountId: nSubsidiaryAccountId, DepartmentId: nDepartmentId, DivisionId: nDivisionId, SectionId: nSectionId);


                            int voucherDetailId = 0;

                            if (!Convert.IsDBNull(drv["VoucherDetailId"]))
                                voucherDetailId = Convert.ToInt32(drv["VoucherDetailId"]);
                            else
                            {
                                if (!Convert.IsDBNull(drv["NewVoucherDetailId"]))
                                    voucherDetailId = Convert.ToInt32(drv["NewVoucherDetailId"]);
                            }
                         
                            if (!Convert.IsDBNull(drv["AccountsReceivableId"]))
                            {
                                var vDtl = VoucherDetail.GetByVoucherDetailId(voucherDetailId);
                                if (vDtl != null)
                                {
                                    vDtl.AccountsReceivableId = Convert.ToInt32(drv["AccountsReceivableId"]);
                                    vDtl.Save();
                                    vDtl.Reload();
                                }
                            }

                            returnObject = arTrade;

                        }
                        //if existing A/R Trade
                        else
                        {
                            arTrade = AccountsReceivableTrade.GetById(Convert.ToInt32(drv["AccountsReceivableId"]));

                            UpdateARTrade(ref arTrade, drv, voucherHeader, DateLastUpdated, remarks, reference: reference, IsForced: IsForce, ProviderId: nProviderId, BranchId: nBranchId, CustomerId: nCustomerId, ClientId: nClientId, ContactId: nContactId, MemberId: nMemberId, PersonnelId: nPersonnelId, SubsidiaryAccountId: nSubsidiaryAccountId, DepartmentId: nDepartmentId, DivisionId: nDivisionId, SectionId: nSectionId);
                        
                            returnObject = arTrade;
                        }

                    }
                    else
                    {
                        var arNTrade = new AccountsReceivableNonTrade();

                        if (Convert.IsDBNull(drv["AccountsReceivableNonTradeId"]))
                        {
                            arNTrade = arNTrade.GetUnPaidAccountsReceivableNonTradeByCustomerIdAndAccountId(customerId: nCustomerId, account.AccountId);

                            if (arNTrade != null)
                            {
                                drv["AccountsReceivableNonTradeId"] = arNTrade.AccountsReceivableNonTradeId;

                            }

                            UpdateARNonTrade(ref arNTrade, drv, voucherHeader, remarks, reference, DateLastUpdated, IsForced: IsForce, ProviderId: nProviderId, BranchId: nBranchId, CustomerId: nCustomerId, ClientId: nClientId, ContactId: nContactId, MemberId: nMemberId, PersonnelId: nPersonnelId, SubsidiaryAccountId: nSubsidiaryAccountId, DepartmentId: nDepartmentId, DivisionId: nDivisionId, SectionId: nSectionId);
                         
                            returnObject = arNTrade;

                        }
                        else
                        {
                            arNTrade = arNTrade.Load(Convert.ToInt32(drv["AccountsReceivableNonTradeId"]));
                            UpdateARNonTrade(ref arNTrade, drv, voucherHeader, remarks, reference, DateLastUpdated, IsForced: IsForce, ProviderId: nProviderId, BranchId: nBranchId, CustomerId: nCustomerId, ClientId: nClientId, ContactId: nContactId, MemberId: nMemberId, PersonnelId: nPersonnelId, SubsidiaryAccountId: nSubsidiaryAccountId, DepartmentId: nDepartmentId, DivisionId: nDivisionId, SectionId: nSectionId);

                            returnObject = arNTrade;

                        }
                    }

                }
                //if arconfig is null
                else
                {
                    if (!Convert.IsDBNull(drv["AccountsReceivableId"]))
                    {
                        var arTrade = AccountsReceivableTrade.GetById(Convert.ToInt32(drv["AccountsReceivableId"]));

                        UpdateARTrade(ref arTrade, drv, voucherHeader, DateLastUpdated, remarks, reference: reference, IsForced: IsForce, ProviderId: nProviderId, BranchId: nBranchId, CustomerId: nCustomerId, ClientId: nClientId, ContactId: nContactId, MemberId: nMemberId, PersonnelId: nPersonnelId, SubsidiaryAccountId: nSubsidiaryAccountId, DepartmentId: nDepartmentId, DivisionId: nDivisionId, SectionId: nSectionId);
                        returnObject = arTrade;
                    }

                    if (!Convert.IsDBNull(drv["AccountsReceivableNonTradeId"]))
                    {
                        var arNTrade = AccountsReceivableNonTrade.GetByAccountsReceivableNonTradeId(Convert.ToInt32(drv["AccountsReceivableNonTradeId"]));
                        UpdateARNonTrade(ref arNTrade, drv, voucherHeader, remarks, reference, DateLastUpdated, IsForced: IsForce, ProviderId: nProviderId, BranchId: nBranchId, CustomerId: nCustomerId, ClientId: nClientId, ContactId: nContactId, MemberId: nMemberId, PersonnelId: nPersonnelId, SubsidiaryAccountId: nSubsidiaryAccountId, DepartmentId: nDepartmentId, DivisionId: nDivisionId, SectionId: nSectionId);

                        returnObject = arNTrade;

                    }


                }

                //if config not null
                if (apConfig != null)
                {
                    //if trade
                    if (apConfig.IsTrade)
                    {
                        AccountsPayableTrade apTrade = null;

                        if (Convert.IsDBNull(drv["AccountsPayableId"]))
                        {

                            // if (apTrade != null)
                            // {
                            //     drv["AccountsPayableId"] = apTrade.AccountsPayableId;
                            //    UpdateAPTrade(apTrade: apTrade, drv: drv, voucherHeader: voucherHeader, remarks: remarks, reference: reference, DateLastUpdated: DateLastUpdated, IsForced: IsForce, apConfig: apConfig);

                            // }

                            // else
                            // {

                            bool isAccountsPayableIdExist = Convert.IsDBNull(drv["AccountsPayableId"]);
                            int voucherDetailId = 0;

                            if (!Convert.IsDBNull(drv["VoucherDetailId"]))
                                voucherDetailId = Convert.ToInt32(drv["VoucherDetailId"]);
                            else
                            {
                                if (!Convert.IsDBNull(drv["NewVoucherDetailId"]))
                                    voucherDetailId = Convert.ToInt32(drv["NewVoucherDetailId"]);
                            }

                            drv["AccountsPayableId"] = UpdateAPTrade(apTrade: apTrade, drv: drv, voucherHeader: voucherHeader, remarks: remarks, reference: reference, DateLastUpdated: DateLastUpdated, ProviderId: nProviderId, BranchId: nBranchId, CustomerId: nCustomerId, ClientId: nClientId, ContactId: nContactId, MemberId: nMemberId, PersonnelId: nPersonnelId, SubsidiaryAccountId: nSubsidiaryAccountId, DepartmentId: nDepartmentId, DivisionId: nDivisionId, SectionId: nSectionId, IsForced: IsForce, apConfig: apConfig);

                            if (!Convert.IsDBNull(drv["AccountsPayableId"]))
                            {
                                var vDtl = VoucherDetail.GetByVoucherDetailId(voucherDetailId);
                                if (vDtl != null)
                                {
                                    vDtl.AccountsPayableId = Convert.ToInt32(drv["AccountsPayableId"]);
                                    vDtl.Save();
                                    vDtl.Reload();
                                }
                            }
                            //  }
                        }

                        else
                        {
                            if (!Convert.IsDBNull(drv["AccountsPayableId"]))
                                if (Convert.ToInt32(drv["AccountsPayableId"]) > 0)
                                    apTrade = AccountsPayableTrade.GetByAccountsPayableTradeId(Convert.ToInt32(drv["AccountsPayableId"]));

                            UpdateAPTrade(apTrade: apTrade, drv: drv, voucherHeader: voucherHeader, remarks: remarks, reference: reference, DateLastUpdated: DateLastUpdated, IsForced: IsForce, ProviderId: nProviderId, BranchId: nBranchId, CustomerId: nCustomerId, ClientId: nClientId, ContactId: nContactId, MemberId: nMemberId, PersonnelId: nPersonnelId, SubsidiaryAccountId: nSubsidiaryAccountId, DepartmentId: nDepartmentId, DivisionId: nDivisionId, SectionId: nSectionId);
                        }
                    }
                    //if non trade
                    else
                    {
                        var apNTrade = new AccountsPayableNonTrade();
                        if (Convert.IsDBNull(drv["AccountsPayableNonTradeId"]))
                        {                           
                            apNTrade = apNTrade.GetAccountsPayableTradeByContactIdAndAccountId(accountId:account.AccountId, ContactId: nContactId);

                            if (apNTrade != null)
                            {
                                drv["AccountsPayableNonTradeId"] = apNTrade.AccountsPayableNonTradeId;
//                                UpdateAPNonTrade(apNTrade: apNTrade, drv: drv, voucherHeader: voucherHeader, remarks: remarks, reference: reference, DateLastUpdated: DateLastUpdated, IsForced: IsForce, ProviderId: nProviderId, BranchId: nBranchId, CustomerId: nCustomerId, ClientId: nClientId, ContactId: nContactId, MemberId: nMemberId, PersonnelId: nPersonnelId, SubsidiaryAccountId: nSubsidiaryAccountId, DepartmentId: nDepartmentId, DivisionId: nDivisionId, SectionId: nSectionId);

                            }
                            //else
                                UpdateAPNonTrade(apNTrade: apNTrade, drv: drv, voucherHeader: voucherHeader, remarks: remarks, reference: reference, DateLastUpdated: DateLastUpdated, IsForced: IsForce, ProviderId: nProviderId, BranchId: nBranchId, CustomerId: nCustomerId, ClientId: nClientId, ContactId: nContactId, MemberId: nMemberId, PersonnelId: nPersonnelId, SubsidiaryAccountId: nSubsidiaryAccountId, DepartmentId: nDepartmentId, DivisionId: nDivisionId, SectionId: nSectionId);
                        }

                        else
                        {
                            UpdateAPNonTrade(apNTrade, drv, voucherHeader, remarks, reference, DateLastUpdated, IsForced: IsForce, ProviderId: nProviderId, BranchId: nBranchId, CustomerId: nCustomerId, ClientId: nClientId, ContactId: nContactId, MemberId: nMemberId, PersonnelId: nPersonnelId, SubsidiaryAccountId: nSubsidiaryAccountId, DepartmentId: nDepartmentId, DivisionId: nDivisionId, SectionId: nSectionId);
                
                                    
                        }
                    }
                }
                // if ap config is null
                else
                {

                    if (!Convert.IsDBNull(drv["AccountsPayableId"]))
                    {
                        var apTrade = AccountsPayableTrade.GetByAccountsPayableTradeId(Convert.ToInt32(drv["AccountsPayableId"]));
                        UpdateAPTrade(apTrade: apTrade,drv: drv, voucherHeader: voucherHeader, remarks: remarks, reference: reference, DateLastUpdated: DateLastUpdated, IsForced: IsForce, ProviderId: nProviderId, BranchId: nBranchId, CustomerId: nCustomerId, ClientId: nClientId, ContactId: nContactId, MemberId: nMemberId, PersonnelId: nPersonnelId, SubsidiaryAccountId: nSubsidiaryAccountId, DepartmentId: nDepartmentId, DivisionId: nDivisionId, SectionId: nSectionId);

                    }

                  
                    if (!Convert.IsDBNull(drv["AccountsPayableNonTradeId"]))
                    {
                       var apNTrade = AccountsPayableNonTrade.GetByAccountsPayableNonTradeId(Convert.ToInt32(drv["AccountsPayableNonTradeId"]));
                        UpdateAPNonTrade(apNTrade, drv, voucherHeader, remarks, reference, DateLastUpdated, IsForced: IsForce,ProviderId: nProviderId, BranchId: nBranchId, CustomerId: nCustomerId, ClientId: nClientId, ContactId: nContactId, MemberId: nMemberId, PersonnelId: nPersonnelId, SubsidiaryAccountId: nSubsidiaryAccountId, DepartmentId: nDepartmentId, DivisionId: nDivisionId, SectionId: nSectionId);

                    }


                }

            }
            else
            {
                int? artId = drv["AccountsReceivableId"] as int?;
                int? aptId = drv["AccountsPayableId"] as int?;
                int? arntId = drv["AccountsReceivableNonTradeId"] as int?;
                int? apntId = drv["AccountsPayableNonTradeId"] as int?;


                if (artId != null)
                {
                    var art = AccountsReceivableTrade.GetByAccountsReceivableTradeId((int)artId);
                    UpdateARTrade(ref art, drv, voucherHeader, DateLastUpdated, remarks, reference: reference, IsForced: IsForce, ProviderId: nProviderId, BranchId: nBranchId, CustomerId: nCustomerId, ClientId: nClientId, ContactId: nContactId, MemberId: nMemberId, PersonnelId: nPersonnelId, SubsidiaryAccountId: nSubsidiaryAccountId, DepartmentId: nDepartmentId, DivisionId: nDivisionId, SectionId: nSectionId);

                    //  art.AmountPaid -= Convert.ToDecimal(drv["Debit"]);
                    //  art.Balance = art.Amount - art.AmountPaid;
                    //  art.IsCancelled = false;
                    //   art.Save();



                }
                //if (vdtl.AccountsPayableId != null)
                //{
                //    dr["AccountsPayableId"] = vdtl.AccountsPayableId;
                //    int id = Convert.ToInt32(vdtl.AccountsPayableId);
                //    var ap = AccountsPayableTrade.GetByAccountsPayableTradeId(id);
                //    ap.AmountPaid -= Convert.ToDecimal(vdtl.Debit);
                //    ap.Balance = ap.Amount - ap.AmountPaid;
                //    ap.IsCancelled = false;
                //    ap.Save();

                //}
                //if (vdtl.AccountsReceivableNonTradeId != null)
                //{
                //    dr["AccountsReceivableNonTradeId"] = vdtl.AccountsReceivableNonTradeId;
                //    int id = Convert.ToInt32(vdtl.AccountsReceivableNonTradeId);
                //    var arnt = AccountsReceivableNonTrade.GetByAccountsReceivableNonTradeId(id);
                //    arnt.AmountPaid -= Convert.ToDecimal(vdtl.Credit);
                //    arnt.Balance = arnt.Amount - arnt.AmountPaid;
                //    arnt.IsCancelled = false;
                //    arnt.Save();

                //}
                //if (vdtl.AccountsPayableNonTradeId != null)
                //{
                //    dr["AccountsPayableNonTradeId"] = vdtl.AccountsPayableNonTradeId;
                //    int id = Convert.ToInt32(vdtl.AccountsPayableNonTradeId);
                //    var apnt = AccountsPayableNonTrade.GetByAccountsPayableNonTradeId(id);
                //    apnt.AmountPaid -= Convert.ToDecimal(vdtl.Debit);
                //    apnt.Balance = apnt.Amount - apnt.AmountPaid;
                //    apnt.IsCancelled = false;
                //    apnt.Save();


                //}




            }
            //}
            //catch (Exception err)
            //{
            //    Enterprise.Controls.Globals.LogError(err);
            //    MessageBox.Show(err.Message);
            //}


        }

        public bool UpdateOtherLedgers(ref VoucherHeader voucherHeader, ref ChartOfAccount account, ref DataRowView drv, string reference, string remarks, VoucherDetail voucherDetail = null, Session session = null, bool IsForce=false)
        {
            if (session == null)
                session = new Session();

            person = Tag as Personnel;


            bool IsLedgerUpdated=false;
            //if (!Convert.IsDBNull(account.HasSubsidiary))
            //{
            if (account.HasSubsidiary)
            {
                //if (!Convert.IsDBNull(account.IsSLContacts))
                //{
                if (account.IsSLContacts)
                {
                    if (!Convert.IsDBNull(drv["ContactId"]))
                    {
                        UpdateContactLedger(voucherHeader: ref voucherHeader, account: ref account, drv: ref drv, reference: reference, remarks: remarks,IsForce: IsForce, session: session);
                        IsLedgerUpdated = true;
                    }
                }
                // }
                //if (!Convert.IsDBNull(account.IsSLPersonnel))
                //{
                if (account.IsSLPersonnel)
                {
                    if (!Convert.IsDBNull(drv["PersonnelId"]))
                    {
                        UpdatePersonnelLedger(voucherHeader: ref voucherHeader, account: ref account, drv: ref drv, reference: reference, remarks: remarks, IsForce:IsForce, session: session);
                        IsLedgerUpdated = true;
                    }
                }
                //}
                //if (!Convert.IsDBNull(account.IsSLCustomers))
                //{
                if (account.IsSLCustomers)
                {
                    if (!Convert.IsDBNull(drv["CustomerId"]))
                    {
                        UpdateCustomerLedger(voucherHeader: ref voucherHeader, account: ref account, drv: ref drv, reference: reference, remarks: remarks, IsForce:IsForce, session: session);
                        IsLedgerUpdated = true;
                    }
                }
                //}
                //if (!Convert.IsDBNull(account.IsSLProviders))
                //{
                if (account.IsSLProviders)
                    if (!Convert.IsDBNull(drv["ProviderId"]))
                    {
                        UpdateProviderLedger(voucherHeader: ref voucherHeader, account: ref account, drv: ref drv, reference:reference, remarks: remarks, IsForce:IsForce, session: session);
                        IsLedgerUpdated = true;
                    }
                //}
                //if (!Convert.IsDBNull(account.IsSLMembers))
                //{
                if (account.IsSLMembers)
                    if (!Convert.IsDBNull(drv["MemberId"]))
                    {
                        UpdateMemberLedger(voucherHeader: ref voucherHeader, account: ref account, drv: ref drv, reference: reference, remarks: remarks, IsForce: IsForce, session: session);
                        IsLedgerUpdated = true;
                    }
                // }

                if (account.IsSLSubsidiary)
                {
                    if (!Convert.IsDBNull(drv["SubsidiaryAccountId"]))
                    {
                        if (voucherDetail != null)
                            UpdateSubsidiaryAccountLedger(voucherHeader: ref voucherHeader,drv: voucherDetail, reference: reference, remarks: remarks, account: account, session: session);
                        else
                            UpdateSubsidiaryAccountLedger(voucherHeader:ref voucherHeader, account: ref account, drv: ref drv, reference:reference, remarks: remarks, IsForce:IsForce, session: session);
                        IsLedgerUpdated = true;
                    }
                }

                //if (!Convert.IsDBNull(account.IsSLBranch))
                //{
                if (account.IsSLBranch)
                    if (!Convert.IsDBNull(drv["BranchId"]))
                    {
                        UpdateBranchLedger(voucherHeader:ref voucherHeader,account: ref account, drv:ref drv, reference: reference, remarks:remarks, IsForce:IsForce, session: session);
                        IsLedgerUpdated = true;
                    }
                //}

                // }

                if (account.IsSLClient)
                    if (!Convert.IsDBNull(drv["ClientId"]))
                    {
                        UpdateClientLedger(voucherHeader:ref voucherHeader,account: ref account,drv: ref drv, reference:reference, remarks: remarks,IsForce:IsForce, session: session);
                        IsLedgerUpdated = true;
                    }

                if (account.IsSLDepartment)
                {
                    if (!Convert.IsDBNull(drv["DepartmentId"]))
                    {
                        UpdateDepartmentLedger(voucherHeader: ref voucherHeader, account: ref account, drv: ref drv, reference: reference, remarks: remarks, IsForce: IsForce, session: session);
                        IsLedgerUpdated = true;
                    }
                }

                if (account.IsSLDivision)
                {
                    if (!Convert.IsDBNull(drv["DivisionId"]))
                    {
                        UpdateDivisionLedger(voucherHeader: ref voucherHeader, account: ref account, drv: ref drv, reference: reference, remarks: remarks, IsForce: IsForce, session: session);
                        IsLedgerUpdated = true;
                    }
                }

                if (account.IsSLSection)
                {
                    if (!Convert.IsDBNull(drv["SectionId"]))
                    {
                        UpdateSectionLedger(voucherHeader: ref voucherHeader, account: ref account, drv: ref drv, reference: reference, remarks: remarks, IsForce: IsForce, session: session);
                        IsLedgerUpdated = true;
                    }
                }
            }

            return IsLedgerUpdated;

        }
        private void gridView1_RowUpdated(object sender, DevExpress.XtraGrid.Views.Base.RowObjectEventArgs e)
        {

        }
        public void CheckForSubsidiary()
        {
            foreach (DataRowView drv in accountTransactionDetailBindingSource)
            {
                // if (Convert.ToDecimal(drv["Credit"]) > 0)
                {
                    var dr = drv;
                    var account = new ChartOfAccount();
                    account = account.Load(Convert.ToInt32(drv["AccountId"]));

                    if (!Convert.IsDBNull(account.HasSubsidiary))
                    {
                        if (account.HasSubsidiary)
                        {
                            //  hasSubsidiary = true;
                        }
                    }

                }
            }
        }
        private void repositoryItemLookUpEditAccountId_EditValueChanged(object sender, EventArgs e)
        {
            var lok = sender as SearchLookUpEdit;

            var view = gridView1;
            view.GetRowCellDisplayText(rowHandle, view.Columns["AccountId"]);

            var account = new ChartOfAccount();
            account = account.Load(Convert.ToInt32(lok.EditValue));

            view.SetRowCellValue(rowHandle, view.Columns["AccountId"], account.AccountId);

            if (account.AccountFamilyName.Contains("EXPENSE"))
            {
                LastAccountIsExpense = true;
            }

            if (account != null)
            {
                if (account.AccountCode != null)
                {
                    view.SetRowCellValue(rowHandle, view.Columns["AccountCode"], account.AccountCode);
                }
                view.SetRowCellValue(rowHandle, view.Columns["AccountName"], account.AccountName);

                if (!Convert.IsDBNull(account.HasSubsidiary))
                {
                    if (account.HasSubsidiary)
                    {
                        if (account.IsSLContacts)
                        {
                            var xDlg = new xdlgContacts();
                            xDlg.ContactIdList = account.AllowedContactIdSubsidiaryList;
                            xDlg.ShowDialog();

                            if (xDlg.DialogResult == DialogResult.OK)
                            {
                                string remarks = string.Empty;
                                if (xDlg.Remarks != null)
                                    if (xDlg.Remarks != string.Empty)
                                        remarks = xDlg.Remarks;
                                var accountName = account.AccountName + " - " + xDlg.ContactName;
                                accountName += remarks != string.Empty ? " - " + remarks : remarks;

                                view.SetRowCellValue(rowHandle, view.Columns["ContactId"], xDlg.ContactId);
                                view.SetRowCellValue(rowHandle, view.Columns["BranchId"], DBNull.Value);
                                view.SetRowCellValue(rowHandle, view.Columns["PersonnelId"], DBNull.Value);
                                view.SetRowCellValue(rowHandle, view.Columns["ProviderId"], DBNull.Value);
                                view.SetRowCellValue(rowHandle, view.Columns["CustomerId"], DBNull.Value);
                                view.SetRowCellValue(rowHandle, view.Columns["MemberId"], DBNull.Value);
                                view.SetRowCellValue(rowHandle, view.Columns["ClientId"], DBNull.Value);
                                view.SetRowCellValue(rowHandle, view.Columns["SubsidiaryAccountId"], DBNull.Value);

                                view.SetRowCellValue(rowHandle, view.Columns["AccountName"], accountName);
                                view.SetRowCellValue(rowHandle, view.Columns["Remarks"], xDlg.Remarks);

                                toolStripStatusLabel1.Text = "Account Name: " + account.AccountName;
                                toolStripStatusLabel2.Text = "Subsidiary Name:" + xDlg.ContactName;
                            }
                        }

                        if (account.IsSLCustomers)
                        {
                            var xDlg = new xdlgCustomers();
                            xDlg.CustomerIdList = account.AllowedCustomerIdSubsidiaryList;
                            xDlg.ShowDialog();
                            if (xDlg.DialogResult == DialogResult.OK)
                            {
                                string remarks = string.Empty;
                                if (xDlg.Remarks != null)
                                    if (xDlg.Remarks != string.Empty)
                                        remarks = xDlg.Remarks;
                                var accountName = account.AccountName + " - " + xDlg.CustomerName;
                                accountName += remarks != string.Empty ? " - " + remarks : remarks;
                                view.SetRowCellValue(rowHandle, view.Columns["CustomerId"], xDlg.CustomerId);
                                view.SetRowCellValue(rowHandle, view.Columns["BranchId"], DBNull.Value);
                                view.SetRowCellValue(rowHandle, view.Columns["PersonnelId"], DBNull.Value);
                                view.SetRowCellValue(rowHandle, view.Columns["ProviderId"], DBNull.Value);
                                view.SetRowCellValue(rowHandle, view.Columns["ContactId"], DBNull.Value);
                                view.SetRowCellValue(rowHandle, view.Columns["MemberId"], DBNull.Value);
                                view.SetRowCellValue(rowHandle, view.Columns["ClientId"], DBNull.Value);
                                view.SetRowCellValue(rowHandle, view.Columns["SubsidiaryAccountId"], DBNull.Value);

                                view.SetRowCellValue(rowHandle, view.Columns["AccountName"], accountName);
                                view.SetRowCellValue(rowHandle, view.Columns["Remarks"], xDlg.Remarks);

                                toolStripStatusLabel1.Text = "Account Name: " + account.AccountName;
                                toolStripStatusLabel2.Text = "Subsidiary Name:" + xDlg.CustomerName;
                            }
                        }

                        if (account.IsSLProviders)
                        {
                            var xDlg = new xdlgProviders();
                            xDlg.ProviderIdList = account.AllowedProviderIdSubsidiaryList;
                            xDlg.ShowDialog();

                            if (xDlg.DialogResult == DialogResult.OK)
                            {
                                string remarks = string.Empty;
                                if (xDlg.Remarks != null)
                                    if (xDlg.Remarks != string.Empty)
                                        remarks = xDlg.Remarks;
                                var accountName = account.AccountName + " - " + xDlg.ProviderName;
                                accountName += remarks != string.Empty ? " - " + remarks : remarks;

                                view.SetRowCellValue(rowHandle, view.Columns["ProviderId"], xDlg.ProviderId);
                                view.SetRowCellValue(rowHandle, view.Columns["BranchId"], DBNull.Value);
                                view.SetRowCellValue(rowHandle, view.Columns["PersonnelId"], DBNull.Value);
                                view.SetRowCellValue(rowHandle, view.Columns["ContactId"], DBNull.Value);
                                view.SetRowCellValue(rowHandle, view.Columns["CustomerId"], DBNull.Value);
                                view.SetRowCellValue(rowHandle, view.Columns["MemberId"], DBNull.Value);
                                view.SetRowCellValue(rowHandle, view.Columns["ClientId"], DBNull.Value);
                                view.SetRowCellValue(rowHandle, view.Columns["SubsidiaryAccountId"], DBNull.Value);

                                Convert.ToInt32(view.GetRowCellValue(rowHandle, view.Columns["ProviderId"]));
                                view.SetRowCellValue(rowHandle, view.Columns["AccountName"], accountName);
                                view.SetRowCellValue(rowHandle, view.Columns["Remarks"], xDlg.Remarks);

                                toolStripStatusLabel1.Text = "Account Name: " + account.AccountName + " - " + xDlg.ProviderName;
                                toolStripStatusLabel2.Text = "Subsidiary Name:" + xDlg.ProviderName;
                            }
                        }

                        if (account.IsSLPersonnel)
                        {
                            var xDlg = new xDlgPersonnel();
                            xDlg.PersonnelIdList = account.AllowedPersonnelIdSubsidiaryList;
                            xDlg.ShowDialog();
                            if (xDlg.DialogResult == DialogResult.OK)
                            {
                                string remarks = string.Empty;
                                if (xDlg.Remarks != null)
                                    if (xDlg.Remarks != string.Empty)
                                        remarks = xDlg.Remarks;
                                var accountName = account.AccountName + " - " + xDlg.PersonName;
                                accountName += remarks != string.Empty ? " - " + remarks : remarks;

                                view.SetRowCellValue(rowHandle, view.Columns["PersonnelId"], xDlg.PersonnelId);
                                view.SetRowCellValue(rowHandle, view.Columns["BranchId"], DBNull.Value);
                                view.SetRowCellValue(rowHandle, view.Columns["ContactId"], DBNull.Value);
                                view.SetRowCellValue(rowHandle, view.Columns["ProviderId"], DBNull.Value);
                                view.SetRowCellValue(rowHandle, view.Columns["CustomerId"], DBNull.Value);
                                view.SetRowCellValue(rowHandle, view.Columns["MemberId"], DBNull.Value);
                                view.SetRowCellValue(rowHandle, view.Columns["ClientId"], DBNull.Value);
                                view.SetRowCellValue(rowHandle, view.Columns["SubsidiaryAccountId"], DBNull.Value);

                                view.SetRowCellValue(rowHandle, view.Columns["AccountName"], accountName);
                                view.SetRowCellValue(rowHandle, view.Columns["Remarks"], xDlg.Remarks);

                                toolStripStatusLabel1.Text = "Account Name: " + account.AccountName;
                                toolStripStatusLabel2.Text = "Subsidiary Name:" + xDlg.PersonName;
                            }
                        }

                        if (account.IsSLMembers)
                        {
                            var xDlg = new xdlgMembers();
                            xDlg.MemberIdList = account.AllowedMemberIdSubsidiaryList;

                            xDlg.ShowDialog();
                            if (xDlg.DialogResult == DialogResult.OK)
                            {
                                string remarks = string.Empty;
                                if (xDlg.Remarks != null)
                                    if (xDlg.Remarks != string.Empty)
                                        remarks = xDlg.Remarks;
                                var accountName = account.AccountName + " - " + xDlg.MemberName;
                                accountName += remarks != string.Empty ? " - " + remarks : remarks;

                                view.SetRowCellValue(rowHandle, view.Columns["MemberId"], xDlg.MemberId);
                                view.SetRowCellValue(rowHandle, view.Columns["BranchId"], DBNull.Value);
                                view.SetRowCellValue(rowHandle, view.Columns["PersonnelId"], DBNull.Value);
                                view.SetRowCellValue(rowHandle, view.Columns["ProviderId"], DBNull.Value);
                                view.SetRowCellValue(rowHandle, view.Columns["CustomerId"], DBNull.Value);
                                view.SetRowCellValue(rowHandle, view.Columns["ContactId"], DBNull.Value);
                                view.SetRowCellValue(rowHandle, view.Columns["ClientId"], DBNull.Value);
                                view.SetRowCellValue(rowHandle, view.Columns["SubsidiaryAccountId"], DBNull.Value);

                                view.SetRowCellValue(rowHandle, view.Columns["AccountName"], accountName);
                                view.SetRowCellValue(rowHandle, view.Columns["Remarks"], xDlg.Remarks);

                                toolStripStatusLabel1.Text = "Account Name: " + account.AccountName;
                                toolStripStatusLabel2.Text = "Subsidiary Name:" + xDlg.MemberName;
                            }
                        }

                        if (account.IsSLBranch)
                        {
                            var xDlg = new xdlgBranch();
                            xDlg.BranchIdList = account.AllowedBranchIdSubsidiaryList;
                            xDlg.ShowDialog();
                            if (xDlg.DialogResult == DialogResult.OK)
                            {
                                string remarks = string.Empty;
                                if (xDlg.Remarks != null)
                                    if (xDlg.Remarks != string.Empty)
                                        remarks = xDlg.Remarks;
                                var accountName = account.AccountName + " - " + xDlg.BranchCode;
                                accountName += remarks != string.Empty ? " - " + remarks : remarks;

                                view.SetRowCellValue(rowHandle, view.Columns["BranchId"], xDlg.BranchId);
                                view.SetRowCellValue(rowHandle, view.Columns["ContactId"], DBNull.Value);
                                view.SetRowCellValue(rowHandle, view.Columns["PersonnelId"], DBNull.Value);
                                view.SetRowCellValue(rowHandle, view.Columns["ProviderId"], DBNull.Value);
                                view.SetRowCellValue(rowHandle, view.Columns["CustomerId"], DBNull.Value);
                                view.SetRowCellValue(rowHandle, view.Columns["MemberId"], DBNull.Value);
                                view.SetRowCellValue(rowHandle, view.Columns["ClientId"], DBNull.Value);
                                view.SetRowCellValue(rowHandle, view.Columns["SubsidiaryAccountId"], DBNull.Value);

                                view.SetRowCellValue(rowHandle, view.Columns["AccountName"], accountName);
                                view.SetRowCellValue(rowHandle, view.Columns["Remarks"], xDlg.Remarks);

                                toolStripStatusLabel1.Text = "Account Name: " + account.AccountName;
                                toolStripStatusLabel2.Text = "Subsidiary Name:" + xDlg.BranchCode;
                            }
                        }

                        if (account.IsSLSubsidiary)
                        {
                            bool IsPopSubsidiary = true;

                            SubsidiarySetup subs = SubsidiarySetup.GetByAccountId(account.AccountId);
                            if (subs != null)
                            {
                                if (subs.IsFromChartOfAccount)
                                {
                                    IsPopSubsidiary = false;
                                    var subsidiaryAccount = SubsidiaryAccount.GetByAccountId(account.AccountId);
                                    view.SetRowCellValue(rowHandle, view.Columns["SubsidiaryAccountId"], subsidiaryAccount.SubsidiaryAccountId);
                                    view.SetRowCellValue(rowHandle, view.Columns["BranchId"], DBNull.Value);
                                    view.SetRowCellValue(rowHandle, view.Columns["PersonnelId"], DBNull.Value);
                                    view.SetRowCellValue(rowHandle, view.Columns["ProviderId"], DBNull.Value);
                                    view.SetRowCellValue(rowHandle, view.Columns["CustomerId"], DBNull.Value);
                                    view.SetRowCellValue(rowHandle, view.Columns["MemberId"], DBNull.Value);
                                    view.SetRowCellValue(rowHandle, view.Columns["ClientId"], DBNull.Value);
                                    view.SetRowCellValue(rowHandle, view.Columns["ContactId"], DBNull.Value);

                                    view.SetRowCellValue(rowHandle, view.Columns["AccountName"], account.AccountName);
                                    //view.SetRowCellValue(rowHandle, view.Columns["Remarks"], xDlg.Remarks);

                                    toolStripStatusLabel1.Text = "Account Name: " + account.AccountName;
                                    toolStripStatusLabel2.Text = "Subsidiary Name:" + subsidiaryAccount.AccountName;

                                }
                            }
                            if (IsPopSubsidiary)
                            {
                                var xDlg = new xdlgSubsidiary();
                                xDlg.SubsidiaryAccountIdList = account.AllowedSubsidiaryAccountIdSubsidiaryList;
                                xDlg.ShowDialog();

                                if (xDlg.DialogResult == DialogResult.OK)
                                {
                                    string remarks = string.Empty;
                                    if (xDlg.Remarks != null)
                                        if (xDlg.Remarks != string.Empty)
                                            remarks = xDlg.Remarks;
                                    var accountName = account.AccountName + " - " + xDlg.SubsidiaryAccountName;
                                    accountName += remarks != string.Empty ? " - " + remarks : remarks;

                                    view.SetRowCellValue(rowHandle, view.Columns["SubsidiaryAccountId"], xDlg.SubsidiaryAccountId);
                                    view.SetRowCellValue(rowHandle, view.Columns["BranchId"], DBNull.Value);
                                    view.SetRowCellValue(rowHandle, view.Columns["PersonnelId"], DBNull.Value);
                                    view.SetRowCellValue(rowHandle, view.Columns["ProviderId"], DBNull.Value);
                                    view.SetRowCellValue(rowHandle, view.Columns["CustomerId"], DBNull.Value);
                                    view.SetRowCellValue(rowHandle, view.Columns["MemberId"], DBNull.Value);
                                    view.SetRowCellValue(rowHandle, view.Columns["ClientId"], DBNull.Value);
                                    view.SetRowCellValue(rowHandle, view.Columns["ContactId"], DBNull.Value);

                                    view.SetRowCellValue(rowHandle, view.Columns["AccountName"], accountName);
                                    view.SetRowCellValue(rowHandle, view.Columns["Remarks"], xDlg.Remarks);

                                    toolStripStatusLabel1.Text = "Account Name: " + account.AccountName;
                                    toolStripStatusLabel2.Text = "Subsidiary Name:" + xDlg.SubsidiaryAccountName;
                                }
                            }
                        }

                        //if (account.IsSLCustomers)
                        //{
                        //    var xDlg = new xdlgCustomers();
                        //    xDlg.ShowDialog();
                        //    if (xDlg.DialogResult == DialogResult.OK)
                        //    {
                        //        view.SetRowCellValue(rowHandle, view.Columns["CustomerId"], xDlg.CustomerId);
                        //        view.SetRowCellValue(rowHandle, view.Columns["AccountName"], account.AccountName + " - " + xDlg.CustomerName);
                        //        toolStripStatusLabel1.Text = "Account Name: " + account.AccountName;
                        //        toolStripStatusLabel2.Text = "Subsidiary Name:" + xDlg.CustomerName;
                        //    }
                        //}

                    }
                    else
                    {
                        var apConfig = AccountsPayableConfig.GetByCreditAccountId(account.AccountId);
                        var arConfig = AccountsReceivableConfig.GetByDebitAccountId(account.AccountId);
                        //apConfig = apConfig.GetByCreditAccountId(account.AccountId);
                        // arConfig = arConfig.GetByDebitAccountId(account.AccountId);
                    }
                }
            }
        }

        private void gridView1_CellValueChanging(object sender, DevExpress.XtraGrid.Views.Base.CellValueChangedEventArgs e)
        {
            rowHandle = e.RowHandle;
        }

        private void gridView1_ValidateRow(object sender, DevExpress.XtraGrid.Views.Base.ValidateRowEventArgs e)
        {
            
            var drv = e.Row as DataRowView;
            // xBank = new Bank();
            var accId = Convert.ToInt32(drv["AccountId"]);
            decimal debitAmount = 0;
            decimal creditAmount = 0;

            if (!Convert.IsDBNull(drv["Debit"]))
                debitAmount = Convert.ToDecimal(drv["Debit"]);
            if (!Convert.IsDBNull(drv["Credit"]))
                creditAmount = Convert.ToDecimal(drv["Credit"]);


            if ((debitAmount > 0 && creditAmount == 0) || (creditAmount > 0 && debitAmount == 0) || (debitAmount + creditAmount == 0))
            {
                var account = ChartOfAccount.GetByAccountId(accId);

                if (debitAmount > 0)
                {
                    AccountsReceivableConfig arConfig = null;
                    if (account.AccountFamilyName == "ASSET")
                    {
                        arConfig = AccountsReceivableConfig.GetByDebitAccountId(account.AccountId);
                        if (arConfig != null)
                        {
                            drv["AccountsReceivableConfigId"] = arConfig.AccountsReceivableConfigId;
                        }
                        else
                        {
                            arConfig = AccountsReceivableConfig.GetByCreditAccountId(account.AccountId);
                            if (arConfig != null)
                            {
                                drv["AccountsReceivableConfigId"] = arConfig.AccountsReceivableConfigId;
                            }
                        }
                    }
                }



                if (creditAmount > 0)
                {
                    AccountsPayableConfig apConfig = null;
                    if (account.AccountFamilyName == "LIABILITY")
                    {
                        apConfig = AccountsPayableConfig.GetByDebitAccountId(account.AccountId);
                        if (apConfig != null)
                        {
                            drv["AccountsPayableConfigId"] = apConfig.AccountsPayableConfigId;
                        }
                        else
                        {
                            apConfig = AccountsPayableConfig.GetByCreditAccountId(account.AccountId);
                            if (apConfig != null)
                            {
                                drv["AccountsPayableConfigId"] = apConfig.AccountsPayableConfigId;
                            }
                        }
                    }
                }

                if (!Convert.IsDBNull(drv["SubsidiaryAccountId"]))
                {
                    if (creditAmount > 0)
                    {


                        if (account.IsCashAccount)
                        {
                            var subsidiarySetup = SubsidiarySetup.GetByAccountId(Convert.ToInt32(drv["AccountId"]));
                            if (subsidiarySetup.IsFromChartOfAccount)
                            {
                                decimal balanceAvailable = 0;
                                if (SubsidiaryAccount.IsEnoughBalance(Convert.ToInt32(drv["SubsidiaryAccountId"]), account: account, testAmount: debitAmount + creditAmount, out balanceAvailable))
                                {
                                    e.Valid = true;
                                }
                                else
                                {
                                    e.Valid = false;
                                    MessageBox.Show("Not enough balance. Cannot accept value. Balance Available: " + string.Format("{0:n2}", balanceAvailable));
                                }
                            }
                            else
                            {
                                CheckForBankAccounts(accId, drv, LookUpSession);

                                e.Valid = true;
                            }
                        }
                        else
                        {
                            CheckForBankAccounts(accId, drv, LookUpSession);

                            e.Valid = true;
                        }
                    }
                    else
                    {
                        CheckForBankAccounts(accId, drv, LookUpSession);

                        e.Valid = true;
                    }
                }
                else
                {
                    CheckForBankAccounts(accId, drv, LookUpSession);
                    e.Valid = true;
                }
            }
            else
            {
                e.Valid = false;
                MessageBox.Show("Cannot accept value from both debit and credit. Choose only one");
            }
        }

        private void CheckForBankAccounts(int accId, DataRowView drv, Session session = null)
        {
            xBank = Bank.GetBankByAccountId(accId, session);
            if (xBank != null)
                if (xBank.BankId > 0)
                {
                    if (xBank.AccountType == "CHECKING")
                    {
                        if (!Convert.IsDBNull(drv["Credit"]))
                        {
                            if (Convert.ToDecimal(drv["Credit"]) > 0)
                            {
                                bank = xBank;
                                CheckAmount = Convert.ToDecimal(drv["Credit"]);
                                if (this.DocCode == Enterprise.Controls.DocumentTypeCodes.CheckVoucherDocumentCode)
                                    IsCheckIssuanceActivated = true;
                            }
                        }
                    }

                    if (IsFundTransfer)
                    {
                        if (Convert.ToDecimal(drv["Credit"]) > 0)
                        {
                            bank = xBank;
                            CheckAmount = Convert.ToDecimal(drv["Credit"]);
                            if (this.DocCode == Enterprise.Controls.DocumentTypeCodes.CheckVoucherDocumentCode)
                                IsCheckIssuanceActivated = true;
                            else
                                IsCashIssuanceActivated = true;
                        }
                    }

                }

        }


        private void CheckForBankAccounts(ChartOfAccount acc, DataRow drv, Session session = null)
        {
            int accId = acc.AccountId;
            xBank = Bank.GetBankByAccountId(accId, session);
            if (xBank != null)
            {
                if (xBank.BankId > 0)
                {
                    if (xBank.AccountType == "CHECKING")
                    {
                        if (!Convert.IsDBNull(drv["Credit"]))
                        {
                            if (Convert.ToDecimal(drv["Credit"]) > 0)
                            {
                                bank = xBank;
                                CheckAmount = Convert.ToDecimal(drv["Credit"]);
                                if (this.DocCode == Enterprise.Controls.DocumentTypeCodes.CheckVoucherDocumentCode)
                                {
                                    IsCheckIssuanceActivated = true;
                                    RaiseOnCheckIssuanceEnabledEvent();
                                }
                            }
                        }
                    }

                    if (this.DocCode == Enterprise.Controls.DocumentTypeCodes.FundTransferDocumentCode)
                        IsFundTransfer = true;
                    if (!Convert.IsDBNull(drv["Credit"]))
                    {
                        if (Convert.ToDecimal(drv["Credit"]) > 0)
                        {
                            bank = xBank;
                            if (this.DocCode == Enterprise.Controls.DocumentTypeCodes.CheckVoucherDocumentCode)
                            {
                                CheckAmount = Convert.ToDecimal(drv["Credit"]);
                                IsCheckIssuanceActivated = true;
                                RaiseOnCheckIssuanceEnabledEvent();
                            }
                            else
                            {
                                CashAmount = Convert.ToDecimal(drv["Credit"]);
                                IsCashIssuanceActivated = true;
                                RaiseOnCashIssuanceEnabledEvent();
                            }
                        }
                    }
                }
            }
            else
            {
                if (acc.IsCashAccount)
                    if (!Convert.IsDBNull(drv["Credit"]))
                    {
                        if (Convert.ToDecimal(drv["Credit"]) > 0)
                        {
                            CashAmount = Convert.ToDecimal(drv["Credit"]);
                            IsCashIssuanceActivated = true;
                            RaiseOnCashIssuanceEnabledEvent();
                        }
                    }
            }
        }


        private void gridView1_InitNewRow(object sender, InitNewRowEventArgs e)
        {
        }

        private void gridView1_Layout(object sender, EventArgs e)
        {
        }

        private void gridView1_CustomColumnDisplayText(object sender, DevExpress.XtraGrid.Views.Base.CustomColumnDisplayTextEventArgs e)
        {
            if (e.Value != null)
                if (e.Value.GetType() == typeof(Decimal))
                {
                    if (e.Column.FieldName == "Debit" || e.Column.FieldName == "Credit")
                    {
                        if (Convert.ToDecimal(e.Value) == 0)
                        {
                            e.DisplayText = "-";
                        }
                    }
                }
        }

        private void repositoryItemLookUpEditAccountId_KeyPress(object sender, KeyPressEventArgs e)
        {
            e.Handled = true;
        }

        private void repositoryItemCalcEdit1_DoubleClick(object sender, EventArgs e)
        {
            Decimal nValue = 0;
            if (gridView1.FocusedColumn.FieldName == "Credit")
            {
                if (Convert.ToDecimal(colDebit.SummaryItem.SummaryValue) > Convert.ToDecimal(colCredit.SummaryItem.SummaryValue))
                {
                    nValue = Convert.ToDecimal(colDebit.SummaryItem.SummaryValue) - Convert.ToDecimal(colCredit.SummaryItem.SummaryValue);
                }
            }
            else
            {
                if (Convert.ToDecimal(colDebit.SummaryItem.SummaryValue) < Convert.ToDecimal(colCredit.SummaryItem.SummaryValue))
                {
                    nValue = Convert.ToDecimal(colCredit.SummaryItem.SummaryValue) - Convert.ToDecimal(colDebit.SummaryItem.SummaryValue);
                }
            }
            gridView1.SetRowCellValue(gridView1.FocusedRowHandle, gridView1.FocusedColumn, nValue);
        }

        private void repositoryItemLookUpEditAccountId_Click(object sender, EventArgs e)
        {
            if (Convert.ToDecimal(gridView1.GetRowCellValue(gridView1.FocusedRowHandle, "Debit")) > 0)
            {
            }
        }


        public void ImportBegBalance()
        {
            var reader = McREAD.Utilities.VBFunctions.GetCSVFile();
            if (reader != null)
            {
                var fields = reader.ReadFields();


                while (!reader.EndOfData)
                {
                    var row = reader.ReadFields();

                    var dr = enterpriseDataset.AccountTransactionDetail.NewAccountTransactionDetailRow();



                    dr[fields[0]] = Convert.ToInt32(row[0]);

                    if (Convert.ToString(row[1]) != string.Empty)
                    {
                        dr[fields[1]] = Convert.ToInt32(row[1]);
                    }
                    if (Convert.ToString(row[2]) != string.Empty)
                    {
                        dr[fields[2]] = Convert.ToDecimal(row[2]);
                    }
                    if (Convert.ToString(row[3]) != string.Empty)
                    {
                        dr[fields[3]] = Convert.ToDecimal(row[3]);
                    }
                    if (Convert.ToString(row[4]) != string.Empty)
                    {
                        dr[fields[4]] = Convert.ToInt32(row[4]);
                    }
                    if (Convert.ToString(row[5]) != string.Empty)
                    {
                        dr[fields[5]] = Convert.ToInt32(row[5]);
                    }
                    if (Convert.ToString(row[6]) != string.Empty)
                    {
                        dr[fields[6]] = Convert.ToInt32(row[6]);
                    }
                    if (Convert.ToString(row[9]) != string.Empty)
                    {
                        dr[fields[9]] = Convert.ToDateTime(row[9]);
                    }
                    if (Convert.ToString(row[10]) != string.Empty)
                    {
                        dr[fields[10]] = Convert.ToString(row[10]);
                    }

                    enterpriseDataset.AccountTransactionDetail.Rows.Add(dr);
                }

                enterpriseDataset.AccountTransactionDetail.AcceptChanges();

                MessageBox.Show("Data Import Finished");
            }
        }

        public void LoadEntries(int voucherId, Session session = null)
        {
            if (session == null)
                session = new Session();

            //var voucherDetail = new VoucherDetail();
            var xpVdtl = VoucherDetail.GetByVoucherId(voucherId, session: session);
            var xpvHeader = VoucherHeaderView.GetByVoucherId(id: voucherId, session: session);
            enterpriseDataset.AccountTransactionDetail.Rows.Clear();
            if (xpVdtl.Count > 0)
            {
                foreach (VoucherDetail vdtl in xpVdtl)
                {
                    var dr = enterpriseDataset.AccountTransactionDetail.NewAccountTransactionDetailRow();

                    var account = new ChartOfAccount(session);
                    account = account.Load(Convert.ToInt32(vdtl.AccountId));

                    if (account.AccountFamilyName == "ASSET")
                        if (vdtl.Credit > 0)
                        {
                            xBank = Bank.GetBankByAccountId(account.AccountId);
                            if (xBank != null)
                                if (xBank.AccountType == "CHECKING")
                                    bank = xBank;
                        }

                    dr["AccountName"] = account.AccountName;

                    dr["VoucherDetailId"] = Convert.ToInt32(vdtl.VoucherDetailId);

                    dr["AccountId"] = Convert.ToInt32(vdtl.AccountId);
                    dr["Debit"] = Convert.ToDecimal(vdtl.Debit);
                    dr["Credit"] = Convert.ToDecimal(vdtl.Credit);

                    if (vdtl.LedgerId != null)
                        if (vdtl.LedgerId > 0)
                        {
                            dr["LedgerId"] = Convert.ToInt32(vdtl.LedgerId);
                            dr["PreviousDebit"] = Convert.ToDecimal(vdtl.PreviousDebit);
                            dr["PreviousCredit"] = Convert.ToDecimal(vdtl.PreviousCredit);
                        }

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

                    if (vdtl.ClientId != null)
                    {
                        dr["ClientId"] = vdtl.ClientId;
                        if (account.HasSubsidiary)
                        {
                            var Client = new Client(session);
                            Client = Client.Load(Convert.ToInt32(vdtl.ClientId));

                            string remarks = string.Empty;
                            if (vdtl.Remarks != null)
                                if (vdtl.Remarks != string.Empty)
                                    remarks = vdtl.Remarks;
                            var accountName = account.AccountName + " - " + Client.ClientName;
                            accountName += remarks != string.Empty ? " - " + remarks : remarks;


                            dr["AccountName"] = accountName; //.AccountName.Trim() + " - " + Client.ClientName.Trim();
                            Client = null;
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

                                string accountName = "";
                                if (subsidiaryAccount != null)
                                    accountName = account.AccountName + " - " + subsidiaryAccount.AccountName;
                                else

                                    accountName = account.AccountName;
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

                    if (vdtl.AccountsPayableConfigId != null)
                        dr["AccountsPayableConfigId"] = vdtl.AccountsPayableConfigId;

                    if (vdtl.AccountsReceivableConfigId != null)
                        dr["AccountsReceivableConfigId"] = vdtl.AccountsReceivableConfigId;

                    if (vdtl.SubsidiaryAccountId != null)
                        dr["SubsidiaryAccountId"] = vdtl.SubsidiaryAccountId;


                    if (vdtl.CostCenterId != null)
                        dr["CostCenterId"] = vdtl.CostCenterId;


                    if (vdtl.Remarks != null)
                        dr["Remarks"] = vdtl.Remarks;

                    if (xpvHeader != null)
                        if (xpvHeader.CostCenterName != null)
                            dr["AccountName"] += " - " + xpvHeader.CostCenterName.Trim();


                    enterpriseDataset.AccountTransactionDetail.Rows.Add(dr);
                    CheckForBankAccounts(account, dr, LookUpSession);

                    account = null;
                }
            }
            else
            {
                xpVdtl = CashReceiptDetail.GetByVoucherId(voucherId, session: session);
                if (xpVdtl != null)
                    foreach (CashReceiptDetail vdtl in xpVdtl)
                    {
                        if (vdtl.AccountId != null)
                        {
                            var dr = enterpriseDataset.AccountTransactionDetail.NewAccountTransactionDetailRow();

                            var account = new ChartOfAccount();
                            account = account.Load(Convert.ToInt32(vdtl.AccountId));


                            dr["AccountName"] = account.AccountName;

                            // dr["VoucherDetailId"] = Convert.ToInt32(vdtl.VoucherDetailId);

                            dr["AccountId"] = Convert.ToInt32(vdtl.AccountId);
                            // dr["Debit"] = Convert.ToDecimal(vdtl.Debit);
                            dr["Credit"] = Convert.ToDecimal(vdtl.Amount);

                            // dr["PreviousDebit"] = Convert.ToDecimal(vdtl.PreviousDebit);
                            dr["PreviousCredit"] = Convert.ToDecimal(vdtl.PreviousAmount);


                            if (vdtl.PersonnelId != null)
                            {
                                dr["PersonnelId"] = vdtl.PersonnelId;
                                if (account.HasSubsidiary)
                                {
                                    var person = new Personnel();
                                    person = person.Load(Convert.ToInt32(vdtl.PersonnelId));
                                    dr["AccountName"] = account.AccountName.Trim() + " - " + person.PersonName.Trim();
                                    person = null;
                                }
                            }
                            if (vdtl.CustomerId != null)
                            {
                                dr["CustomerId"] = vdtl.CustomerId;
                                if (account.HasSubsidiary)
                                {
                                    var customer = new Customer();
                                    customer = customer.Load(Convert.ToInt32(vdtl.CustomerId));
                                    dr["AccountName"] = account.AccountName.Trim() + " - " + customer.CustomerName.Trim();
                                    customer = null;
                                }
                            }
                            if (vdtl.ProviderId != null)
                            {
                                dr["ProviderId"] = vdtl.ProviderId;
                                if (account.HasSubsidiary)
                                {
                                    var provider = new Provider();
                                    provider = provider.Load(Convert.ToInt32(vdtl.ProviderId));
                                    dr["AccountName"] = account.AccountName.Trim() + " - " + provider.ProviderName.Trim();
                                    provider = null;
                                }
                            }
                            if (vdtl.ContactId != null)
                            {
                                dr["ContactId"] = vdtl.ContactId;
                                if (account.HasSubsidiary)
                                {
                                    var contact = new Contact();
                                    contact = contact.Load(Convert.ToInt32(vdtl.ContactId));
                                    dr["AccountName"] = account.AccountName.Trim() + " - " + contact.ContactName.Trim();
                                    contact = null;
                                }
                            }
                            if (vdtl.AccountsReceivableId != null)
                            {
                                dr["AccountName"] += AccountsReceivableTrade.GetByReferenceByAccountsReceivableTradeId((int)vdtl.AccountsReceivableId);
                                dr["AccountsReceivableId"] = vdtl.AccountsReceivableId;
                            }
                            //if (vdtl.AccountsPayableId != null)
                            //{
                            //    dr["AccountName"] += AccountsPayableTrade.GetByReferenceByAccountsPayableTradeId((int)vdtl.AccountsPayableId);
                            //    dr["AccountsPayableId"] = vdtl.AccountsPayableId;
                            //}

                            if (vdtl.AccountsReceivableNonTradeId != null)
                            {
                                dr["AccountName"] += AccountsReceivableNonTrade.GetByReferenceByAccountsReceivableNonTradeId((int)vdtl.AccountsReceivableNonTradeId);
                                dr["AccountsReceivableNonTradeId"] = vdtl.AccountsReceivableNonTradeId;
                            }

                            if (vdtl.SubsidiaryAccountId > 0)
                                dr["SubsidiaryAccountId"] = vdtl.SubsidiaryAccountId;
                            //if (vdtl.AccountsPayableNonTradeId != null)
                            //{
                            //    dr["AccountName"] += AccountsPayableNonTrade.GetByReferenceByAccountsPayableNonTradeId((int)vdtl.AccountsPayableNonTradeId);
                            //    dr["AccountsPayableNonTradeId"] = vdtl.AccountsPayableNonTradeId;
                            //}

                            if (xpvHeader.CostCenterName != null)
                                dr["AccountName"] += " - " + xpvHeader.CostCenterName.Trim();

                            enterpriseDataset.AccountTransactionDetail.Rows.Add(dr);

                            account = null;
                        }
                    }

            }
            //voucherDetail = null;
        }



        /*
        public void AddCreditItem(int AccountId, decimal Amount, string additionalInfo = "", int accountsReceivableId = 0, int accountsReceivableNonTradeId = 0, int accountsPayableId = 0, int accountsPayableNonTradeId = 0, int? customerId = null, int? contactId = null, int? clientId = null, int? personnelId = null, int? providerId = null, string remarks = null, int? accountsPayableConfigId = null, int? accountsReceivableConfigId = null, int? memberId = null, int? branchId = null, int? subsidiaryAccountId = null, int? costCenterId=null, int? departmentId=null, int? divisionId= null, int? sectionId=null)
        {
            if (AccountId > 0)
            {
                var dr = enterpriseDataset.AccountTransactionDetail.NewRow();
                var acc = new ChartOfAccount();
                acc = acc.Load(AccountId);
                dr["AccountId"] = AccountId;
                dr["Credit"] = Amount;
                if (accountsReceivableId > 0)
                {
                    dr["AccountsReceivableId"] = accountsReceivableId;
                }
                if (accountsReceivableNonTradeId > 0)
                {
                    dr["AccountsReceivableNonTradeId"] = accountsReceivableNonTradeId;
                }
                if (accountsPayableId > 0)
                {
                    dr["AccountsPayableId"] = accountsPayableId;
                }
                if (accountsPayableNonTradeId > 0)
                {
                    dr["AccountsPayableNonTradeId"] = accountsPayableNonTradeId;
                }
                if (customerId > 0)
                {
                    dr["CustomerId"] = customerId;
                }
                if (clientId > 0)
                {
                    dr["ClientId"] = clientId;
                }
                if (contactId > 0)
                {
                    dr["ContactId"] = contactId;
                }
                if (personnelId > 0)
                {
                    dr["PersonnelId"] = personnelId;
                }

                if (providerId > 0)
                {
                    dr["ProviderId"] = providerId;
                }

                if (memberId > 0)
                {
                    dr["MemberId"] = memberId;
                }

                if (branchId > 0)
                {
                    dr["BranchId"] = branchId;
                }

                if (subsidiaryAccountId > 0)
                {
                    dr["SubsidiaryAccountId"] = subsidiaryAccountId;
                }


                if (costCenterId != null)
                    dr["CostCenterId"] = (int)costCenterId;

                if (departmentId != null)
                    dr["DepartmentId"] = (int)departmentId;

                if (divisionId != null)
                    dr["DivisionId"] = (int)divisionId;

                if (sectionId != null)
                    dr["SectionId"] = (int)sectionId;

                dr["AccountName"] = acc.AccountName;

                if (additionalInfo != null)
                {
                    if (additionalInfo != string.Empty)
                        if (!Convert.ToString(dr["AccountName"]).ToLower().Contains(additionalInfo.Trim().ToLower()))
                            dr["AccountName"] += " - " + additionalInfo;
                }

                if (remarks != null)
                {
                    dr["Remarks"] = remarks;
                }

                if (accountsPayableConfigId != null)
                    dr["AccountsPayableConfigId"] = Convert.ToInt32(accountsPayableConfigId);
                if (accountsReceivableConfigId != null)
                    dr["AccountsReceivableConfigId"] = Convert.ToInt32(accountsReceivableConfigId);

                if (subsidiaryAccountId > 0)
                {
                    if (xctlAccountDetails.IsBalanceEnough(AccountId, Convert.ToInt32(subsidiaryAccountId), debitAmount: 0, creditAmount: Amount))
                    {
                        enterpriseDataset.AccountTransactionDetail.Rows.Add(dr);
                    }
                }
                else
                {
                    enterpriseDataset.AccountTransactionDetail.Rows.Add(dr);
                    CheckForBankAccounts(acc, dr, LookUpSession);
                }
                acc = null;

            }
        }
        */
        public void AddDebitItem(int AccountId, decimal Amount, string additionalInfo = "", int? accountsReceivableId = null, int? accountsReceivableNonTradeId = null, int? accountsPayableId = null, int? accountsPayableNonTradeId = null, int? customerId = null, int? contactId = null, int? clientId = null, int? personnelId = null, int? providerId = null, string remarks = null, int? accountsPayableConfigId = null, int? accountsReceivableConfigId = null, int? memberId = null, int? branchId = null, int? subsidiaryAccountId = null, int? costCenterId = null, int? departmentId = null, int? divisionId = null, int? sectionId = null, int? voucherDetailId = null, bool isCancelled = false)
        {
            if (AccountId > 0)
            {
                var dr = enterpriseDataset.AccountTransactionDetail.NewRow();
                var acc = new ChartOfAccount();
                bool hasVoucher = false;
                acc = acc.Load(AccountId);
                dr["AccountId"] = AccountId;
                dr["Debit"] = Amount;

                if (voucherDetailId != null)
                    if (Convert.ToInt32(voucherDetailId) > 0)
                    {
                        dr["VoucherDetailId"] = Convert.ToInt32(voucherDetailId);

                        var vdtl = VoucherDetail.GetByVoucherDetailId(Convert.ToInt32(voucherDetailId));
                        if (vdtl != null)
                        {
                            dr["VoucherId"] = vdtl.VoucherId;
                            dr["IsToBeCancelled"] = isCancelled;
                            if (isCancelled)
                            {

                                if (vdtl.IsCancelled)
                                    dr["IsCancelled"] = true;
                                else
                                    dr["IsCancelled"] = false;
                            }
                        }

                        vdtl = null;

                    }

                if (accountsReceivableId != null)
                    if (Convert.ToInt32(accountsReceivableId) > 0)
                    {
                        dr["AccountsReceivableId"] = Convert.ToInt32(accountsReceivableId);
                        var art = AccountsReceivableTrade.GetByAccountsReceivableTradeId(Convert.ToInt32(accountsReceivableId));
                        if (art!=null)
                        {                          

                            var vh = VoucherHeader.GetByDocumentId(art.DocumentId);
                            if (vh!= null)
                            {
                                dr["VoucherId"] = vh.VoucherId;
                            }
                        }
                    }
                if (accountsReceivableNonTradeId != null)
                    if (Convert.ToInt32(accountsReceivableNonTradeId) > 0)
                    {
                        dr["AccountsReceivableNonTradeId"] = Convert.ToInt32(accountsReceivableNonTradeId);
                        var art = AccountsReceivableNonTrade.GetByAccountsReceivableNonTradeId(Convert.ToInt32(accountsReceivableNonTradeId));
                        if (art != null)
                        {                         
                            var vh = VoucherHeader.GetByDocumentId(art.DocumentId);
                            if (vh != null)
                            {
                                dr["VoucherId"] = vh.VoucherId;
                            }
                        }
                    }

                if (accountsPayableId != null)
                    if (Convert.ToInt32(accountsPayableId) > 0)
                    {
                        SelectedData hasPending = VoucherDetail.GetByAccountsPayableId(Convert.ToInt32(accountsPayableId), this.DocCode);

                        var apt = AccountsPayableTrade.GetByAccountsPayableTradeId(Convert.ToInt32(accountsPayableId));

                        if (apt.HasVoucher())
                            hasVoucher = true;

                        if (hasVoucher)
                            //if (hasPending.ResultSet.Length > 0)
                            dr["HasPending"] = true;
                        else
                            dr["HasPending"] = false;

                        dr["AccountsPayableId"] = Convert.ToInt32(accountsPayableId);

                        if (apt != null)
                        {
                            var vh = VoucherHeader.GetByDocumentId(apt.DocumentId);
                            if (vh != null)
                            {
                                dr["VoucherId"] = vh.VoucherId;
                            }
                        }
                    }

                if (accountsPayableNonTradeId != null)
                    if (Convert.ToInt32(accountsPayableNonTradeId) > 0)
                    {
                        dr["AccountsPayableNonTradeId"] = Convert.ToInt32(accountsPayableNonTradeId);
                        var apt = AccountsPayableNonTrade.GetByAccountsPayableNonTradeId(Convert.ToInt32(accountsPayableNonTradeId));
                        if (apt != null)
                        {
                            var vh = VoucherHeader.GetByDocumentId(apt.DocumentId);
                            if (vh != null)
                            {
                                dr["VoucherId"] = vh.VoucherId;
                            }
                        }
                    }

                if (customerId != null)
                    if (Convert.ToInt32(customerId) > 0)
                    {
                        dr["CustomerId"] = Convert.ToInt32(customerId);
                    }
                if (clientId != null)
                    if (Convert.ToInt32(clientId) > 0)
                    {
                        dr["ClientId"] = Convert.ToInt32(clientId);
                    }
                if (contactId > 0)
                    if (Convert.ToInt32(contactId) > 0)
                    {
                        dr["ContactId"] = Convert.ToInt32(contactId);
                    }
                if (personnelId > 0)
                    if (Convert.ToInt32(personnelId) > 0)
                    {
                        dr["PersonnelId"] = Convert.ToInt32(personnelId);
                    }
                if (providerId > 0)
                    if (Convert.ToInt32(providerId) > 0)
                    {
                        dr["ProviderId"] = Convert.ToInt32(providerId);
                    }

                if (memberId > 0)
                    if (Convert.ToInt32(memberId) > 0)
                    {
                        dr["MemberId"] = Convert.ToInt32(memberId);
                    }

                if (branchId > 0)
                    if (Convert.ToInt32(branchId) > 0)
                    {
                        dr["BranchId"] = Convert.ToInt32(branchId);
                    }

                if (subsidiaryAccountId > 0)
                    if (Convert.ToInt32(subsidiaryAccountId) > 0)
                    {
                        dr["SubsidiaryAccountId"] = Convert.ToInt32(subsidiaryAccountId);
                    }

                dr["AccountName"] = acc.AccountName;
                if (additionalInfo != string.Empty)
                {
                    dr["AccountName"] += " - " + additionalInfo;
                }
                if (remarks != null)
                {
                    dr["Remarks"] = remarks;
                }

                if (accountsPayableConfigId != null)
                {
                    if (Convert.ToInt32(accountsPayableConfigId) > 0)
                        dr["AccountsPayableConfigId"] = Convert.ToInt32(accountsPayableConfigId);
                }
                else
                {
                    var apConfig = AccountsPayableConfig.GetByCreditAccountId(acc.AccountId);
                    //var arConfig = AccountsReceivableConfig.GetByDebitAccountId(acc.AccountId);
                    if (apConfig != null)
                        dr["AccountsPayableConfigId"] = apConfig.AccountsPayableConfigId;
                }


                if (accountsReceivableConfigId != null)
                {
                    if (Convert.ToInt32(accountsReceivableConfigId) > 0)
                        dr["AccountsReceivableConfigId"] = Convert.ToInt32(accountsReceivableConfigId);
                }
                else
                {                     //var apConfig = AccountsPayableConfig.GetByCreditAccountId(acc.AccountId);
                    var arConfig = AccountsReceivableConfig.GetByDebitAccountId(acc.AccountId);
                    if (arConfig != null)
                        dr["AccountsReceivableConfigId"] = arConfig.AccountsReceivableConfigId;
                }


                //if (accountsPayableConfigId != null)
                //    if (Convert.ToInt32(accountsPayableConfigId) > 0)
                //        dr["AccountsPayableConfigId"] = Convert.ToInt32(accountsPayableConfigId);
                //if (accountsReceivableConfigId != null)
                //    if (Convert.ToInt32(accountsReceivableConfigId) > 0)
                //        dr["AccountsReceivableConfigId"] = Convert.ToInt32(accountsReceivableConfigId);

                if (costCenterId != null)
                    if (Convert.ToInt32(costCenterId) > 0)
                        dr["CostCenterId"] = Convert.ToInt32(costCenterId);

                if (departmentId != null)
                    if (Convert.ToInt32(departmentId) > 0)
                        dr["DepartmentId"] = Convert.ToInt32(departmentId);

                if (divisionId != null)
                    if (Convert.ToInt32(divisionId) > 0)
                        dr["DivisionId"] = Convert.ToInt32(divisionId);

                if (sectionId != null)
                    if (Convert.ToInt32(sectionId) > 0)
                        dr["SectionId"] = Convert.ToInt32(sectionId);

                enterpriseDataset.AccountTransactionDetail.Rows.Add(dr);
                enterpriseDataset.AccountTransactionDetail.AcceptChanges();
                dr.AcceptChanges();
                CheckForBankAccounts(acc, dr, LookUpSession);

                acc = null;
            }
        }




        public void AddCreditItem(int AccountId, decimal Amount, string additionalInfo = "", int? accountsReceivableId = null, int? accountsReceivableNonTradeId = null, int? accountsPayableId = null, int? accountsPayableNonTradeId = null, int? customerId = null, int? contactId = null, int? clientId = null, int? personnelId = null, int? providerId = null, string remarks = null, int? accountsPayableConfigId = null, int? accountsReceivableConfigId = null, int? memberId = null, int? branchId = null, int? subsidiaryAccountId = null, int? costCenterId = null, int? departmentId = null, int? divisionId = null, int? sectionId = null, int? voucherDetailId = null, bool isCancelled = false)
        {
            if (AccountId > 0)
            {
                var dr = enterpriseDataset.AccountTransactionDetail.NewRow();
                var acc = new ChartOfAccount();
                bool hasVoucher = false;
                acc = acc.Load(AccountId);
                dr["AccountId"] = AccountId;
                dr["Credit"] = Amount;

                if (voucherDetailId != null)
                    if (Convert.ToInt32(voucherDetailId) > 0)
                    {
                        dr["VoucherDetailId"] = Convert.ToInt32(voucherDetailId);
                        var vdtl = VoucherDetail.GetByVoucherDetailId(Convert.ToInt32(voucherDetailId));
                        if (vdtl != null)
                        {
                            dr["VoucherId"] = vdtl.VoucherId;
                            dr["IsToBeCancelled"] = isCancelled;

                            if (isCancelled)
                            {
                                if (vdtl.IsCancelled)
                                    dr["IsCancelled"] = true;
                                else
                                    dr["IsCancelled"] = false;
                            }
                        }

                        vdtl = null;
                    }

                if (accountsReceivableId != null)
                    if (Convert.ToInt32(accountsReceivableId) > 0)
                    {
                        dr["AccountsReceivableId"] = Convert.ToInt32(accountsReceivableId);
                        var art = AccountsReceivableTrade.GetByAccountsReceivableTradeId(Convert.ToInt32(accountsReceivableId));
                        if (art != null)
                        {

                            var vh = VoucherHeader.GetByDocumentId(art.DocumentId);
                            if (vh != null)
                            {
                                dr["VoucherId"] = vh.VoucherId;
                            }
                        }
                    }
           
                
                
                //if (accountsReceivableNonTradeId != null)
                //    if (Convert.ToInt32(accountsReceivableNonTradeId) > 0)
                //    {
                //        dr["AccountsReceivableNonTradeId"] = Convert.ToInt32(accountsReceivableNonTradeId);
                //    }

                //if (accountsPayableId != null)
                //    if (Convert.ToInt32(accountsPayableId) > 0)
                //    {
                //        SelectedData hasPending = VoucherDetail.GetByAccountsPayableId(Convert.ToInt32(accountsPayableId), this.DocCode);

                //        var apt = AccountsPayableTrade.GetByAccountsPayableTradeId(Convert.ToInt32(accountsPayableId));

                //        if (apt.HasVoucher())
                //            hasVoucher = true;

                //        if (hasVoucher)
                //            //if (hasPending.ResultSet.Length > 0)
                //            dr["HasPending"] = true;
                //        else
                //            dr["HasPending"] = false;

                //        dr["AccountsPayableId"] = Convert.ToInt32(accountsPayableId);
                //    }

                //if (accountsPayableNonTradeId != null)
                //    if (Convert.ToInt32(accountsPayableNonTradeId) > 0)
                //    {
                //        dr["AccountsPayableNonTradeId"] = Convert.ToInt32(accountsPayableNonTradeId);
                //    }

                if (accountsReceivableNonTradeId != null)
                    if (Convert.ToInt32(accountsReceivableNonTradeId) > 0)
                    {
                        dr["AccountsReceivableNonTradeId"] = Convert.ToInt32(accountsReceivableNonTradeId);
                        var art = AccountsReceivableNonTrade.GetByAccountsReceivableNonTradeId(Convert.ToInt32(accountsReceivableNonTradeId));
                        if (art != null)
                        {
                            var vh = VoucherHeader.GetByDocumentId(art.DocumentId);
                            if (vh != null)
                            {
                                dr["VoucherId"] = vh.VoucherId;
                            }
                        }
                    }

                if (accountsPayableId != null)
                    if (Convert.ToInt32(accountsPayableId) > 0)
                    {
                        SelectedData hasPending = VoucherDetail.GetByAccountsPayableId(Convert.ToInt32(accountsPayableId), this.DocCode);

                        var apt = AccountsPayableTrade.GetByAccountsPayableTradeId(Convert.ToInt32(accountsPayableId));

                        if (apt.HasVoucher())
                            hasVoucher = true;

                        if (hasVoucher)
                            //if (hasPending.ResultSet.Length > 0)
                            dr["HasPending"] = true;
                        else
                            dr["HasPending"] = false;

                        dr["AccountsPayableId"] = Convert.ToInt32(accountsPayableId);

                        if (apt != null)
                        {
                            var vh = VoucherHeader.GetByDocumentId(apt.DocumentId);
                            if (vh != null)
                            {
                                dr["VoucherId"] = vh.VoucherId;
                            }
                        }
                    }

                if (accountsPayableNonTradeId != null)
                    if (Convert.ToInt32(accountsPayableNonTradeId) > 0)
                    {
                        dr["AccountsPayableNonTradeId"] = Convert.ToInt32(accountsPayableNonTradeId);
                        var apt = AccountsPayableNonTrade.GetByAccountsPayableNonTradeId(Convert.ToInt32(accountsPayableNonTradeId));
                        if (apt != null)
                        {
                            var vh = VoucherHeader.GetByDocumentId(apt.DocumentId);
                            if (vh != null)
                            {
                                dr["VoucherId"] = vh.VoucherId;
                            }
                        }
                    }





                if (customerId != null)
                    if (Convert.ToInt32(customerId) > 0)
                    {
                        dr["CustomerId"] = Convert.ToInt32(customerId);
                    }
                if (clientId != null)
                    if (Convert.ToInt32(clientId) > 0)
                    {
                        dr["ClientId"] = Convert.ToInt32(clientId);
                    }
                if (contactId > 0)
                    if (Convert.ToInt32(contactId) > 0)
                    {
                        dr["ContactId"] = Convert.ToInt32(contactId);
                    }
                if (personnelId > 0)
                    if (Convert.ToInt32(personnelId) > 0)
                    {
                        dr["PersonnelId"] = Convert.ToInt32(personnelId);
                    }
                if (providerId > 0)
                    if (Convert.ToInt32(providerId) > 0)
                    {
                        dr["ProviderId"] = Convert.ToInt32(providerId);
                    }

                if (memberId > 0)
                    if (Convert.ToInt32(memberId) > 0)
                    {
                        dr["MemberId"] = Convert.ToInt32(memberId);
                    }

                if (branchId > 0)
                    if (Convert.ToInt32(branchId) > 0)
                    {
                        dr["BranchId"] = Convert.ToInt32(branchId);
                    }

                if (subsidiaryAccountId > 0)
                    if (Convert.ToInt32(subsidiaryAccountId) > 0)
                    {
                        dr["SubsidiaryAccountId"] = Convert.ToInt32(subsidiaryAccountId);
                    }

                dr["AccountName"] = acc.AccountName;
                if (additionalInfo != string.Empty)
                {
                    dr["AccountName"] += " - " + additionalInfo;
                }
                if (remarks != null)
                {
                    dr["Remarks"] = remarks;
                }

                if (accountsPayableConfigId != null)
                {
                    if (Convert.ToInt32(accountsPayableConfigId) > 0)
                        dr["AccountsPayableConfigId"] = Convert.ToInt32(accountsPayableConfigId);
                }
                else
                {
                    var apConfig = AccountsPayableConfig.GetByCreditAccountId(acc.AccountId);
                    //var arConfig = AccountsReceivableConfig.GetByDebitAccountId(acc.AccountId);
                    if (apConfig != null)
                        dr["AccountsPayableConfigId"] = apConfig.AccountsPayableConfigId;
                }


                if (accountsReceivableConfigId != null)
                {
                    if (Convert.ToInt32(accountsReceivableConfigId) > 0)
                        dr["AccountsReceivableConfigId"] = Convert.ToInt32(accountsReceivableConfigId);
                }
                else 
                {                     //var apConfig = AccountsPayableConfig.GetByCreditAccountId(acc.AccountId);
                    var arConfig = AccountsReceivableConfig.GetByDebitAccountId(acc.AccountId);
                    if (arConfig != null)
                        dr["AccountsReceivableConfigId"] = arConfig.AccountsReceivableConfigId;
                }

                if (costCenterId != null)
                    if (Convert.ToInt32(costCenterId) > 0)
                        dr["CostCenterId"] = Convert.ToInt32(costCenterId);

                if (departmentId != null)
                    if (Convert.ToInt32(departmentId) > 0)
                        dr["DepartmentId"] = Convert.ToInt32(departmentId);

                if (divisionId != null)
                    if (Convert.ToInt32(divisionId) > 0)
                        dr["DivisionId"] = Convert.ToInt32(divisionId);

                if (sectionId != null)
                    if (Convert.ToInt32(sectionId) > 0)
                        dr["SectionId"] = Convert.ToInt32(sectionId);

                enterpriseDataset.AccountTransactionDetail.Rows.Add(dr);
                enterpriseDataset.AccountTransactionDetail.AcceptChanges();
                dr.AcceptChanges();
                CheckForBankAccounts(acc, dr, LookUpSession);

                acc = null;
            }
        }

        public void ClearItems()
        {
            enterpriseDataset.AccountTransactionDetail.Rows.Clear();
        }

        private void toolStripDeleteItem_Click(object sender, EventArgs e)
        {
            if (gridView1.SelectedRowsCount > 0)
            {
                var selectedRows = gridView1.GetSelectedRows();

                var drs = new ArrayList();


                for (var i = 0; i < selectedRows.Length; i++)
                {
                    var drv = gridView1.GetDataRow(selectedRows[i]);
                    drs.Add(drv);
                }

                for (var i = 0; i < selectedRows.Length; i++)
                {
                    var dr = drs[i] as DataRow;
                    if (!Convert.IsDBNull(dr["VoucherDetailId"]))
                    {
                        var vdtl = new VoucherDetail();
                        vdtl = vdtl.Load(Convert.ToInt32(dr["VoucherDetailId"]));
                        vdtl.IsCancelled = true;
                        vdtl.Save();
                        vdtl.Reload();
                        //vdtl.Session.PurgeDeletedObjects();
                    }
                    dr.Delete();
                }
                enterpriseDataset.AccountTransactionDetail.AcceptChanges();
                drs = null;
                selectedRows = null;
            }
        }

        private void clearItemsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            enterpriseDataset.AccountTransactionDetail.Rows.Clear();
            enterpriseDataset.AccountTransactionDetail.AcceptChanges();
        }

        private void gridView1_FocusedRowChanged(object sender, DevExpress.XtraGrid.Views.Base.FocusedRowChangedEventArgs e)
        {
            if (Convert.ToDouble(colDebit.SummaryItem.SummaryValue) > 0 || Convert.ToDouble(colCredit.SummaryItem.SummaryValue) > 0)
            {
                if (Convert.ToDouble(colDebit.SummaryItem.SummaryValue) == Convert.ToDouble(colCredit.SummaryItem.SummaryValue))
                {
                    TotalAmount = Convert.ToDouble(colCredit.SummaryItem.SummaryValue);
                    if (IsCheckIssuanceActivated)
                    {
                        RaiseOnCheckIssuanceEnabledEvent();
                    }
                    if (IsCashIssuanceActivated)
                    {
                        RaiseOnCashIssuanceEnabledEvent();
                    }
                    RaiseOnBothSidesBalancedUpdatedEvent();
                }
                else
                {
                    RaiseOnBothSidesNotBalancedUpdatedEvent();
                }
            }
            CurrentRowSelected = gridView1.GetFocusedRow() as DataRowView;
        }

        public void PreviewVoucher()
        {
       
            if (CurrentRowSelected != null)
            {
                if (!Convert.IsDBNull(CurrentRowSelected["VoucherId"]))
                {
                    if (Convert.ToInt32(CurrentRowSelected["VoucherId"]) > 0)
                    {

                        VoucherHeader voucherHeader = VoucherHeader.GetByVoucherId(Convert.ToInt32(CurrentRowSelected["VoucherId"]));
                        if (voucherHeader != null)
                        {
                            DocumentLog docLog = DocumentLog.GetByDocumentId(Convert.ToInt32(voucherHeader.DocumentId));
                            if (docLog != null)
                            {
                                var reportData = new McREAD.Interfaces.ReportData();
                                reportData.Parameters = new System.Collections.Generic.Dictionary<string, object>();

                                reportData = new McREAD.Interfaces.ReportData();
                                reportData.Parameters = new System.Collections.Generic.Dictionary<string, object>();
                                reportData.DocumentType = DocumentType.GetByDocCode(docLog.DocCode);
                                reportData.Parameters.Add("VoucherId", Convert.ToInt32(CurrentRowSelected["VoucherId"]));
                                reportData.Parameters.Add("IsSuppressedCheckInfo", true);
                                reportData.Parameters.Add("IsPrint", false);
                                reportData.Parameters.Add("ReportName", Enterprise.Controls.Globals.CV_Filename);
                                reportData.Parameters.Add("IsPrintSignature", false);
                                Enterprise.Controls.Tools.ReportService.GenerateAccountingReportsAsync(reportData);
                            }
                        }
                    }
                }
            }
        }


        public System.Collections.Generic.List<Object> UpdateSubsidiaryLedgers(ref VoucherHeader voucherHeader, Session session = null, bool IsForce=false)
        {
            if (Enterprise.Controls.Globals.IsEnableAccounting)
                if (!Enterprise.Controls.Globals.IsDoNotUpdateSubsidiaryLedgers)
                {
                    if (session == null)
                        session = new Session();

                    System.Collections.Generic.List<Object> objs = new System.Collections.Generic.List<Object>();

                    if (!voucherHeader.IsApproved && !voucherHeader.IsValidated && !voucherHeader.IsChecked && !voucherHeader.IsPaid)
                        return null;

                    //if (voucherHeader.IsChecked || voucherHeader.IsApproved || voucherHeader.IsValidated)
                    //    return null;


                    var docInfoView = DocumentInfoView.GetByDocumentId(Convert.ToInt32(voucherHeader.DocumentId));

                    string reference = docInfoView.DocNo;

                    if (docInfoView.ReferenceDoc != null)
                        reference += "/" + docInfoView.ReferenceDoc;
                    if (docInfoView.ReferenceDoc2 != null)
                        reference += "/" + docInfoView.ReferenceDoc2;

                    decimal creditAmount = 0;
                    decimal debitAmount = 0;
                    person = Tag as Personnel;

                    arg = new Enterprise.Controls.SaveVoucherDetailsEventArgs();
                    arg.VoucherId = voucherHeader.VoucherId;
                    arg.DocumentId = voucherHeader.DocumentId;

                    bool IsLedgerUpdated = false;
                    foreach (DataRowView drv in accountTransactionDetailBindingSource)
                    {
                        var account = new ChartOfAccount();
                        account = account.Load(Convert.ToInt32(drv["AccountId"]));
                        var dr = drv;
                        Object returnObject = null;

                        debitAmount = Convert.ToDecimal(dr["Debit"]);
                        creditAmount = Convert.ToDecimal(dr["Credit"]);


                        if (Globals.CompanyAccountSetup != null)
                            if (Globals.CompanyAccountSetup.CashRegisterBalanceId > 0)
                            {
                                if (account.AccountId == Globals.CompanyAccountSetup.CashRegisterBalanceId)
                                    if (voucherHeader.CashRegisterTransactionEntryID == null)
                                    {

                                        arg.CRB_Credit = creditAmount;
                                        arg.CRB_Debit = debitAmount;
                                        arg.VoucherDetailId = Convert.ToInt32(drv["VoucherDetailId"]);

                                        if (!IsByPassCashRegister)
                                            if (Enterprise.Controls.Globals.LoggedCashier != null)
                                            {
                                                //CashRegister cashRegister = CashRegister.GetByCashRegisterId(Convert.ToInt32(Enterprise.Controls.Globals.DefaultBranch.CashRegisterId), session: session);
                                                //if (cashRegister.IsOpen)
                                                //{
                                                CashRegisterTransactionDetail cashTransDetail = new Types.GeneratedTypes.XPO.CashRegisterTransactionDetail(session);
                                                if (arg.CRB_Credit > 0)
                                                {
                                                    if (!Convert.IsDBNull(drv["VoucherDetailId"]))
                                                        Globals.CashRegisterCashOUT(cashRegisterId: (int)Enterprise.Controls.Globals.DefaultBranch.CashRegisterId, CashOutAmount: Convert.ToDecimal(arg.CRB_Credit), voucherHeader: voucherHeader, session: session, voucherDetailId: Convert.ToInt32(drv["VoucherDetailId"]));
                                                    else
                                                        Globals.CashRegisterCashOUT(cashRegisterId: (int)Enterprise.Controls.Globals.DefaultBranch.CashRegisterId, CashOutAmount: Convert.ToDecimal(arg.CRB_Credit), voucherHeader: voucherHeader, session: session);

                                                }

                                                //cashTransDetail.DeductCash(Enterprise.Controls.Globals.LoggedCashier.CashierId, Convert.ToDecimal(arg.CRB_Credit), ref cashRegister, voucherHeader, session: session);
                                                if (arg.CRB_Debit > 0)
                                                {
                                                    //cashTransDetail.AddCash(Enterprise.Controls.Globals.LoggedCashier.CashierId, Convert.ToDecimal(arg.CRB_Debit), ref cashRegister, voucherHeader, session: session);
                                                    if (!Convert.IsDBNull(drv["VoucherDetailId"]))
                                                        Globals.CashRegisterCashIN(cashRegisterId: (int)Enterprise.Controls.Globals.DefaultBranch.CashRegisterId, CashInAmount: Convert.ToDecimal(arg.CRB_Debit), voucherHeader: voucherHeader, session: session, voucherDetailId: Convert.ToInt32(drv["VoucherDetailId"]));
                                                    else
                                                        Globals.CashRegisterCashIN(cashRegisterId: (int)Enterprise.Controls.Globals.DefaultBranch.CashRegisterId, CashInAmount: Convert.ToDecimal(arg.CRB_Debit), voucherHeader: voucherHeader, session: session, voucherDetailId: null);

                                                }
                                                // }
                                            }
                                    }



                            }

                        if (account.AccountId == Globals.CompanyAccountSetup.CashOnHandId)
                        {
                            arg.COH_Credit = creditAmount;
                            arg.COH_Debit = debitAmount;
                        }

                        if (account.AccountId == Globals.CompanyAccountSetup.CashOnBankId)
                        {
                            arg.COB_Credit = creditAmount;
                            arg.COB_Debit = debitAmount;
                        }
              
                        /*
                        if (journalHeader != null)
                        {
                            var journalDetail = new JournalDetail(session);

                            journalDetail.JournalHeaderId = journalHeader.JournalHeaderId;

                            if (!Convert.IsDBNull(drv["CustomerId"]))
                            {
                                journalDetail.CustomerId = Convert.ToInt32(drv["CustomerId"]);
                            }

                            if (!Convert.IsDBNull(drv["ProviderId"]))
                            {
                                journalDetail.ProviderId = Convert.ToInt32(drv["ProviderId"]);
                            }

                            if (!Convert.IsDBNull(drv["ContactId"]))
                            {
                                journalDetail.ContactId = Convert.ToInt32(drv["ContactId"]);
                            }

                            if (!Convert.IsDBNull(drv["PersonnelId"]))
                            {
                                journalDetail.PersonnelId = Convert.ToInt32(drv["PersonnelId"]);
                            }

                            if (!Convert.IsDBNull(drv["ClientId"]))
                            {
                                journalDetail.ClientId = Convert.ToInt32(drv["ClientId"]);
                            }
                            if (!Convert.IsDBNull(drv["MemberId"]))
                            {
                                journalDetail.MemberId = Convert.ToInt32(drv["MemberId"]);
                            }

                            if (!Convert.IsDBNull(drv["BranchId"]))
                            {
                                journalDetail.BranchId = Convert.ToInt32(drv["BranchId"]);
                            }

                            if (!Convert.IsDBNull(drv["SubsidiaryAccountId"]))
                            {
                                journalDetail.SubsidiaryAccountId = Convert.ToInt32(drv["SubsidiaryAccountId"]);
                            }

                            if (!Convert.IsDBNull(drv["Debit"]))
                            {
                                journalDetail.Debit = Convert.ToDecimal(drv["Debit"]);
                            }

                            if (!Convert.IsDBNull(drv["Credit"]))
                            {
                                journalDetail.Credit = Convert.ToDecimal(drv["Credit"]);
                            }

                            if (!Convert.IsDBNull(drv["Remarks"]))
                            {
                                journalDetail.Remarks = Convert.ToString(drv["Remarks"]);
                            }

                            journalDetail.AccountId = Convert.ToInt32(drv["AccountId"]);
                            journalDetail.IsCancelled = false;
                            journalDetail.Save();



                        }
                        */
              
                        progressBarControl1.PerformStep();

                        bool hasSubsidiary = false;
                        if (account.AccountFamilyName.Contains("ASSET"))
                        {
                            var testConfig = AccountsReceivableConfig.GetByDebitAccountId(debitAccountId: account.AccountId);
                            if (testConfig != null)
                            {
                                hasSubsidiary = true;
                                if (Convert.IsDBNull(drv["AccountsReceivableConfigId"]))
                                    drv["AccountsReceivableConfigId"] = testConfig.AccountsReceivableConfigId;

                            }
                        }
                         if (account.AccountFamilyName.Contains("LIABILITY"))
                        {
                            var testConfig = AccountsPayableConfig.GetByCreditAccountId(CreditAccountId: account.AccountId);
                            if (testConfig != null)
                            {
                                hasSubsidiary = true;
                                if (Convert.IsDBNull(drv["AccountsPayableConfigId"]))
                                    drv["AccountsPayableConfigId"] = testConfig.AccountsPayableConfigId;
                            }

                        }

                        if (hasSubsidiary)
                        {
                            if (!Convert.IsDBNull(drv["DateLastUpdated"]))
                            {
                                UpdateSubsidiaryLedger(ref voucherHeader, ref account, ref dr, reference, voucherHeader.Particulars, Convert.ToDateTime(drv["DateLastUpdated"]), out returnObject, IsForce: IsForce);
                            }
                            else
                            {
                                UpdateSubsidiaryLedger(ref voucherHeader, ref account, ref dr, reference, voucherHeader.Particulars, new DateTime(), out returnObject, IsForce: IsForce);//, Convert.ToDateTime(drv["DateLastUpdated"]));
                            }
                        }


                        if (returnObject != null)
                            objs.Add(returnObject);

                        bool isLedgerPosted = false;

                        if (account.HasSubsidiary)
                            isLedgerPosted = UpdateOtherLedgers(ref voucherHeader, ref account, ref dr, reference, voucherHeader.Particulars, session: session, IsForce: IsForce);

                        if (isLedgerPosted)
                            IsLedgerUpdated = true;

                    }


                    voucherHeader.IsLedgerPosted = IsLedgerUpdated;
                    voucherHeader.Save();
                    voucherHeader.Reload();

                    return objs;
                }
     
            return null;
    
        }

        private void repositoryItemSearchLookUpEditAccountId_DoubleClick(object sender, EventArgs e)
        {

            enterpriseDataset.ChartOfAccountLookUpView.Rows.Clear();
            chartOfAccountLookUpViewTableAdapter.Fill(enterpriseDataset.ChartOfAccountLookUpView);
        }

        private void reloadChartOfAccountsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            //refresh accounts
            enterpriseDataset.ChartOfAccountLookUpView.Rows.Clear();
            chartOfAccountLookUpViewTableAdapter.Fill(enterpriseDataset.ChartOfAccountLookUpView);
        }
        /// <summary>
        /// The function of this method is to reverse only the debit and credit entries and no saving is done
        /// </summary>
        /// <param name="voucherId"></param>
        public void ReverseEntries(int voucherId, Session session = null)
        {
            if (session == null)
                session = new Session();

            //var voucherDetail = new VoucherDetail();
            var voucherHeader = VoucherHeader.GetByVoucherId(voucherId, session);
            var xpVdtl = VoucherDetail.GetByVoucherId(voucherId, session);


            if ((!voucherHeader.IsApproved || !voucherHeader.IsValidated || !voucherHeader.IsChecked) && !voucherHeader.IsCancelled)
                return;

            enterpriseDataset.AccountTransactionDetail.Rows.Clear();

            foreach (VoucherDetail vdtl in xpVdtl)
            {
                var dr = enterpriseDataset.AccountTransactionDetail.NewAccountTransactionDetailRow();

                var account = new ChartOfAccount(session);
                account = account.Load(Convert.ToInt32(vdtl.AccountId));


                dr["AccountName"] = account.AccountName;

                //dr["VoucherDetailId"] = Convert.ToInt32(vdtl.VoucherDetailId);
                dr["Credit"] = 0;
                dr["Debit"] = 0;
                dr["AccountId"] = Convert.ToInt32(vdtl.AccountId);

                if (Convert.ToDecimal(vdtl.Debit) > 0)
                {
                    dr["Credit"] = Convert.ToDecimal(vdtl.Debit);
                    dr["Debit"] = 0;
                }
                else
                {
                    dr["Debit"] = Convert.ToDecimal(vdtl.Credit);
                    dr["Credit"] = 0;
                }

                if (vdtl.PersonnelId != null)
                {
                    dr["PersonnelId"] = vdtl.PersonnelId;
                    if (account.HasSubsidiary)
                        if (account.IsSLPersonnel)
                        {
                            var person = new Personnel(session);
                            person = person.Load(Convert.ToInt32(vdtl.PersonnelId));
                            dr["AccountName"] = account.AccountName.Trim() + " - " + person.PersonName.Trim();
                            person = null;
                        }
                }
                if (vdtl.CustomerId != null)
                {
                    dr["CustomerId"] = vdtl.CustomerId;
                    if (account.HasSubsidiary)
                        if (account.IsSLCustomers)
                        {
                            var customer = new Customer(session);
                            customer = customer.Load(Convert.ToInt32(vdtl.CustomerId));
                            dr["AccountName"] = account.AccountName.Trim() + " - " + customer.CustomerName.Trim();
                            customer = null;
                        }
                }
                if (vdtl.ProviderId != null)
                {
                    dr["ProviderId"] = vdtl.ProviderId;
                    if (account.HasSubsidiary)
                        if (account.IsSLProviders)
                        {
                            var provider = new Provider(session);
                            provider = provider.Load(Convert.ToInt32(vdtl.ProviderId));
                            dr["AccountName"] = account.AccountName.Trim() + " - " + provider.ProviderName.Trim();
                            provider = null;
                        }
                }
                if (vdtl.ContactId != null)
                {
                    dr["ContactId"] = vdtl.ContactId;
                    if (account.HasSubsidiary)
                        if (account.IsSLContacts)
                        {
                            var contact = new Contact(session);
                            contact = contact.Load(Convert.ToInt32(vdtl.ContactId));
                            dr["AccountName"] = account.AccountName.Trim() + " - " + contact.ContactName.Trim();
                            contact = null;
                        }
                }

                if (vdtl.MemberId != null)
                {
                    dr["MemberId"] = vdtl.MemberId;
                    if (account.HasSubsidiary)
                        if (account.IsSLMembers)
                        {
                            var member = new Member(session);
                            member = Member.GetByMemberId(Convert.ToInt32(vdtl.MemberId), session);
                            dr["AccountName"] = account.AccountName.Trim() + " - " + member.MemberName.Trim();
                            member = null;
                        }
                }

                if (vdtl.BranchId != null)
                {
                    dr["BranchId"] = vdtl.BranchId;
                    if (account.HasSubsidiary)
                        if (account.IsSLBranch)
                        {
                            var branch = new Branch(session);
                            branch = Branch.GetByBranchId(Convert.ToInt32(vdtl.BranchId), session);
                            dr["AccountName"] = account.AccountName.Trim() + " - " + branch.BranchCode.Trim();
                            branch = null;
                        }
                }

                if (vdtl.SubsidiaryAccountId != null)
                {
                    dr["SubsidiaryAccountId"] = vdtl.SubsidiaryAccountId;
                    if (account.HasSubsidiary)
                        if (account.IsSLSubsidiary)
                        {
                            var subsidiaryAccount = new SubsidiaryAccount(session);
                            subsidiaryAccount = SubsidiaryAccount.GetBySubsidiaryAccountId(Convert.ToInt32(vdtl.SubsidiaryAccountId), session);
                            dr["AccountName"] = account.AccountName.Trim() + " - " + subsidiaryAccount.AccountName.Trim();
                            subsidiaryAccount = null;
                        }
                }


                if (vdtl.AccountsReceivableId != null)
                {
                    if (vdtl.AccountsReceivableId > 0)
                    {
                        dr["AccountsReceivableId"] = vdtl.AccountsReceivableId;
                        //int id = Convert.ToInt32(vdtl.AccountsReceivableId);
                        //var art = AccountsReceivableTrade.GetByAccountsReceivableTradeId(id);
                        //if (art != null)
                        //{
                        //    if (Convert.ToDecimal(vdtl.Credit) > 0)
                        //        art.AmountPaid -= Convert.ToDecimal(vdtl.Credit);
                        //    if (Convert.ToDecimal(vdtl.Debit) > 0)
                        //        art.Amount += Convert.ToDecimal(vdtl.Debit);

                        //    art.Balance = art.Amount - art.AmountPaid;
                        //    art.IsCancelled = !voucherHeader.IsCancelled;
                        //    art.Save();
                        //}
                    }

                }
                if (vdtl.AccountsPayableId != null)
                {
                    if (vdtl.AccountsPayableId > 0)
                    {
                        dr["AccountsPayableId"] = vdtl.AccountsPayableId;
                        //int id = Convert.ToInt32(vdtl.AccountsPayableId);
                        //var ap = AccountsPayableTrade.GetByAccountsPayableTradeId(id);
                        //if (ap != null)
                        //{
                        //    if (Convert.ToDecimal(vdtl.Debit) > 0)
                        //        ap.AmountPaid -= Convert.ToDecimal(vdtl.Debit);
                        //    if (Convert.ToDecimal(vdtl.Credit) > 0)
                        //        ap.Amount += Convert.ToDecimal(vdtl.Credit);
                        //    ap.Balance = ap.Amount - ap.AmountPaid;
                        //    ap.IsCancelled = !voucherHeader.IsCancelled;
                        //    ap.Save();
                        //}
                    }

                }
                if (vdtl.AccountsReceivableNonTradeId != null)
                {
                    if (vdtl.AccountsReceivableNonTradeId > 0)
                    {
                        dr["AccountsReceivableNonTradeId"] = vdtl.AccountsReceivableNonTradeId;
                        //int id = Convert.ToInt32(vdtl.AccountsReceivableNonTradeId);
                        //var arnt = AccountsReceivableNonTrade.GetByAccountsReceivableNonTradeId(id);
                        //if (arnt != null)
                        //{
                        //    if (Convert.ToDecimal(vdtl.Credit) > 0)
                        //        arnt.AmountPaid -= Convert.ToDecimal(vdtl.Credit);
                        //    if (Convert.ToDecimal(vdtl.Debit) > 0)
                        //        arnt.Amount += Convert.ToDecimal(vdtl.Debit);
                        //    arnt.Balance = arnt.Amount - arnt.AmountPaid;
                        //    arnt.IsCancelled = !voucherHeader.IsCancelled;
                        //    arnt.Save();
                        //}
                    }
                }
                if (vdtl.AccountsPayableNonTradeId != null)
                {
                    if (vdtl.AccountsPayableNonTradeId > 0)
                    {
                        dr["AccountsPayableNonTradeId"] = vdtl.AccountsPayableNonTradeId;
                        //int id = Convert.ToInt32(vdtl.AccountsPayableNonTradeId);
                        //var apnt = AccountsPayableNonTrade.GetByAccountsPayableNonTradeId(id);
                        //if (apnt != null)
                        //{
                        //    if (Convert.ToDecimal(vdtl.Debit) > 0)
                        //        apnt.AmountPaid -= Convert.ToDecimal(vdtl.Debit);
                        //    if (Convert.ToDecimal(vdtl.Credit) > 0)
                        //        apnt.Amount += Convert.ToDecimal(vdtl.Credit);
                        //    apnt.Balance = apnt.Amount - apnt.AmountPaid;
                        //    apnt.IsCancelled = !voucherHeader.IsCancelled;
                        //    apnt.Save();
                        //}
                    }
                }


                enterpriseDataset.AccountTransactionDetail.Rows.Add(dr);

                account = null;
            }
            //voucherDetail = null;

        }
        public void ReverseEntries2()
        {
            if (enterpriseDataset.AccountTransactionDetail.Rows.Count > 0)
            {
                foreach (DataRow dr in enterpriseDataset.AccountTransactionDetail.Rows)
                {
                    var oldValue = dr["Debit"];
                    dr["Debit"] = dr["Credit"];
                    dr["Credit"] = oldValue;
                }
            }
        }

        public static bool IsBalanceEnough(int accountId, int subSidiaryAccountId, decimal debitAmount, decimal creditAmount)
        {
            bool returnValue = false;
            var subsidiarySetup = SubsidiarySetup.GetByAccountId(accountId);
            if (subsidiarySetup.IsFromChartOfAccount)
            {
                var account = ChartOfAccount.GetByAccountId(subsidiarySetup.AccountId);
                decimal balanceAvailable = 0;
                if (SubsidiaryAccount.IsEnoughBalance(subSidiaryAccountId, account: account, testAmount: debitAmount + creditAmount, out balanceAvailable))
                {
                    returnValue = true;
                }
                else
                {
                    returnValue = false;
                    MessageBox.Show("Not enough balance. Cannot accept value. Balance Available: " + string.Format("{0:n2}", balanceAvailable));
                }
            }
            return returnValue;
        }

        public int UpdateARTrade(ref AccountsReceivableTrade arTrade, DataRowView drv, VoucherHeader voucherHeader, DateTime DateLastUpdated, string remarks = "", int? CustomerId = null, string reference = "", bool IsAdjustAmount = false, bool IsAdjustPaidAmount = false, bool IsForced = false, int? ProviderId = null, int? MemberId = null, int? BranchId = null, int? SubsidiaryAccountId = null, int? DepartmentId = null, int? DivisionId = null, int? SectionId = null, int? PersonnelId = null, int? ContactId = null, int? ClientId = null)
        {
            // if ((!voucherHeader.IsCancelled || IsForced) && (voucherHeader.IsApproved || voucherHeader.IsValidated || voucherHeader.IsChecked || voucherHeader.IsPaid))

            if (voucherHeader.IsCancelled)
                IsForced = true;

            if ((IsForced) || (voucherHeader.IsApproved || voucherHeader.IsValidated || voucherHeader.IsChecked || voucherHeader.IsPaid))
            {
                DocumentInfoView voucherDocInfo = DocumentInfoView.GetByDocumentId(voucherHeader.DocumentId);
                decimal difference = 0;
                bool IsEdit = false;

                // AccountsReceivableTrade arTrade = new AccountsReceivableTrade();

                if (arTrade == null)
                {
                    arTrade = new AccountsReceivableTrade();
                    arTrade.DocumentId = voucherHeader.DocumentId;


             
                }

       #region "entity info assignment"                 

                    if (ProviderId != null)
                    {
                        if (Convert.ToInt32(ProviderId) > 0)
                        {
                            arTrade.ProviderId = ProviderId;
                        }
                        else
                        {
                            if (voucherHeader.ProviderId != null)
                                arTrade.ProviderId = voucherHeader.ProviderId;
                        }
                    }
                    else
                    {
                        if (voucherHeader.ProviderId != null)
                            arTrade.ProviderId = voucherHeader.ProviderId;
                    }

                    if (BranchId != null)
                    {
                        if (Convert.ToInt32(BranchId) > 0)
                        {
                            arTrade.BranchId = BranchId;
                        }
                        else
                        {
                            if (voucherHeader.BranchId != null)
                                arTrade.BranchId = voucherHeader.BranchId;
                        }
                    }
                    else
                    {
                        if (voucherHeader.BranchId != null)
                            arTrade.BranchId = voucherHeader.BranchId;
                    }

                    if (PersonnelId != null)
                    {
                        if (Convert.ToInt32(PersonnelId) > 0)
                        {
                            arTrade.PersonnelId = PersonnelId;
                        }
                        else
                        {
                            if (voucherHeader.PersonnelId != null)
                                arTrade.PersonnelId = voucherHeader.PersonnelId;
                        }
                    }
                    else
                    {
                        if (voucherHeader.PersonnelId != null)
                            arTrade.PersonnelId = voucherHeader.PersonnelId;
                    }

                    if (ContactId != null)
                    {
                        if (Convert.ToInt32(ContactId) > 0)
                        {
                            arTrade.ContactId = ContactId;
                        }
                        else
                        {
                            if (voucherHeader.ContactId != null)
                                arTrade.ContactId = voucherHeader.ContactId;
                        }
                    }
                    else
                    {
                        if (voucherHeader.ContactId != null)
                            arTrade.ContactId = voucherHeader.ContactId;
                    }

                    if (CustomerId != null)
                    {
                        if (Convert.ToInt32(CustomerId) > 0)
                        {
                            arTrade.CustomerId = CustomerId;
                        }
                        else
                        {
                            if (voucherHeader.CustomerId != null)
                                arTrade.CustomerId = voucherHeader.CustomerId;
                        }
                    }
                    else
                    {
                        if (voucherHeader.CustomerId != null)
                            arTrade.CustomerId = voucherHeader.CustomerId;
                    }

                    if (MemberId != null)
                    {
                        if (Convert.ToInt32(MemberId) > 0)
                        {
                            arTrade.MemberId = MemberId;
                        }
                        else
                        {
                            if (voucherHeader.MemberId != null)
                                arTrade.MemberId = voucherHeader.MemberId;
                        }
                    }
                    else
                    {
                        if (voucherHeader.MemberId != null)
                            arTrade.MemberId = voucherHeader.MemberId;
                    }

                    if (ClientId != null)
                    {
                        if (Convert.ToInt32(ClientId) > 0)
                        {
                            arTrade.ClientId = ClientId;
                        }
                        else
                        {
                            if (voucherHeader.ClientId != null)
                                arTrade.ClientId = voucherHeader.ClientId;
                        }
                    }
                    else
                    {
                        if (voucherHeader.ClientId != null)
                            arTrade.ClientId = voucherHeader.ClientId;
                    }

                    if (SubsidiaryAccountId != null)
                    {
                        if (Convert.ToInt32(SubsidiaryAccountId) > 0)
                        {
                            arTrade.SubsidiaryAccountId = SubsidiaryAccountId;
                        }
                        else
                        {
                            if (voucherHeader.SubsidiaryAccountId != null)
                                arTrade.SubsidiaryAccountId = voucherHeader.SubsidiaryAccountId;
                        }
                    }
                    else
                    {
                        if (voucherHeader.SubsidiaryAccountId != null)
                            arTrade.SubsidiaryAccountId = voucherHeader.SubsidiaryAccountId;
                    }

                    if (DepartmentId != null)
                    {
                        if (Convert.ToInt32(DepartmentId) > 0)
                        {
                            arTrade.DepartmentId = DepartmentId;
                        }
                        else
                        {
                            if (voucherHeader.DepartmentId != null)
                                arTrade.DepartmentId = voucherHeader.DepartmentId;
                        }
                    }
                    else
                    {
                        if (voucherHeader.DepartmentId != null)
                            arTrade.DepartmentId = voucherHeader.DepartmentId;
                    }

                    if (DivisionId != null)
                    {
                        if (Convert.ToInt32(DivisionId) > 0)
                        {
                            arTrade.DivisionId = DivisionId;
                        }
                        else
                        {
                            if (voucherHeader.DivisionId != null)
                                arTrade.DivisionId = voucherHeader.DivisionId;
                        }
                    }
                    else
                    {
                        if (voucherHeader.DivisionId != null)
                            arTrade.DivisionId = voucherHeader.DivisionId;
                    }

                    if (SectionId != null)
                    {
                        if (Convert.ToInt32(SectionId) > 0)
                        {
                            arTrade.SectionId = SectionId;
                        }
                        else
                        {
                            if (voucherHeader.SectionId != null)
                                arTrade.SectionId = voucherHeader.SectionId;
                        }
                    }
                    else
                    {
                        if (voucherHeader.SectionId != null)
                            arTrade.SectionId = voucherHeader.SectionId;
                    }

                    #endregion "entity info assignment"




                if (!Convert.IsDBNull(drv["AccountId"]))
                    arTrade.AccountId = Convert.ToInt32(drv["AccountId"]);

                if (!Convert.IsDBNull(drv["LedgerId"]))
                {
                    if (!Convert.IsDBNull(drv["Debit"]))
                    {
                        drv["PreviousDebit"] = Convert.ToDecimal(drv["Debit"]);
                    }
                    if (!Convert.IsDBNull(drv["Credit"]))
                    {
                        drv["PreviousCredit"] = Convert.ToDecimal(drv["Credit"]);
                    }
                }

                //if (arTrade.TransactionDate!=voucherHeader.TransactionDate )
                //    arTrade.TransactionDate = voucherHeader.TransactionDate;

                //arTrade = arTrade.Load(Convert.ToInt32(drv["AccountsReceivableId"]));

                if (!Convert.IsDBNull(drv["Debit"]))
                {
                    if (voucherHeader.IsCancelled)
                    {
                        if (Convert.ToDecimal(drv["Debit"]) > 0)
                            arTrade.AmountPaid -= Convert.ToDecimal(drv["Debit"]);
                    }
                    else
                    {
                        if (!Convert.IsDBNull(drv["PreviousDebit"]))
                        {
                            if (Convert.ToDecimal(drv["PreviousDebit"]) > 0)
                            {
                                IsEdit = true;
                                difference = Convert.ToDecimal(drv["Debit"]) - Convert.ToDecimal(drv["PreviousDebit"]);
                                arTrade.Amount += Convert.ToDecimal(difference);
                            }
                            else
                                arTrade.Amount += Convert.ToDecimal(drv["Debit"]);
                        }
                        else
                        {
                            // if (IsAdjustAmount && !IsAdjustPaidAmount)
                            arTrade.Amount += Convert.ToDecimal(drv["Debit"]);
                            //if (!IsAdjustAmount && IsAdjustPaidAmount)
                            //    arTrade.AmountPaid -= Convert.ToDecimal(drv["Debit"]);

                        }
                    }
                }

                if (!Convert.IsDBNull(drv["Credit"]))
                {
                    if (voucherHeader.IsCancelled)
                    {
                        if (Convert.ToDecimal(drv["Credit"]) > 0)
                            arTrade.Amount -= Convert.ToDecimal(drv["Credit"]);
                    }
                    else
                    {
                        if (!Convert.IsDBNull(drv["PreviousCredit"]))
                        {
                            if (Convert.ToDecimal(drv["PreviousCredit"]) > 0)
                            {
                                IsEdit = true;
                                difference = Convert.ToDecimal(drv["Credit"]) - Convert.ToDecimal(drv["PreviousCredit"]);
                                arTrade.AmountPaid += Convert.ToDecimal(difference);
                            }
                            else
                                arTrade.AmountPaid += Convert.ToDecimal(drv["Credit"]);
                        }
                        else
                        {

                            //  if (!IsAdjustPaidAmount && !IsAdjustAmount)

                            arTrade.AmountPaid += Convert.ToDecimal(drv["Credit"]);

                            //  if (IsAdjustPaidAmount && !IsAdjustAmount)
                            //      arTrade.AmountPaid += Convert.ToDecimal(drv["Credit"]);

                            //   if (!IsAdjustPaidAmount && IsAdjustAmount)
                            //       arTrade.Amount -= Convert.ToDecimal(drv["Credit"]);

                        }
                    }
                }

                arTrade.Balance = arTrade.Amount - arTrade.AmountPaid;// + Convert.ToDecimal(arTrade.AdjustmentAmount);
                arTrade.DateLastPaid = voucherHeader.TransactionDate;

                if (DateLastUpdated != DateTime.MinValue)
                    arTrade.DateLastPaid = DateLastUpdated;
                else
                    arTrade.DateLastPaid = voucherHeader.TransactionDate;

                if (!Convert.IsDBNull(drv["VoucherDetailId"]))
                {
                    if (voucherDocInfo.DocCode == Enterprise.Controls.DocumentTypeCodes.GeneralJournalDocumentCode ||
                        voucherDocInfo.DocCode == Enterprise.Controls.DocumentTypeCodes.CreditMemoDocumentCode)
                    {
                        arTrade.UpdateAdjustmentVoucherDetailIds(Convert.ToInt32(drv["VoucherDetailId"]));
                    }
                    else
                        arTrade.UpdateLiquidationVoucherDetailIds(Convert.ToInt32(drv["VoucherDetailId"]));
                }
                else
                {
                    if (!Convert.IsDBNull(drv["NewVoucherDetailId"]))
                    {
                        if (voucherDocInfo.DocCode == Enterprise.Controls.DocumentTypeCodes.GeneralJournalDocumentCode ||
                      voucherDocInfo.DocCode == Enterprise.Controls.DocumentTypeCodes.CreditMemoDocumentCode)
                        {
                            arTrade.UpdateAdjustmentVoucherDetailIds(Convert.ToInt32(drv["NewVoucherDetailId"]));
                        }
                        else
                            arTrade.UpdateLiquidationVoucherDetailIds(Convert.ToInt32(drv["NewVoucherDetailId"]));
                    }
                }

                arTrade.Save();
                arTrade.Reload();

                if (!IsEdit || (IsEdit && difference > 0))
                {
                    var arTLedger = new AccountsReceivableTradeLedger();

                    if (!Convert.IsDBNull(drv["AccountId"]))
                        arTLedger.AccountId = Convert.ToInt32(drv["AccountId"]);

                    arTLedger.TransactionDate = voucherHeader.TransactionDate;
                    arTLedger.AccountReceivableId = arTrade.AccountsReceivableId;
                    arTLedger.DocumentId = voucherHeader.DocumentId;
                    arTLedger.VoucherId = voucherHeader.VoucherId;
                    //decimal difference = 0;

                    if (!Convert.IsDBNull(drv["VoucherDetailId"]))
                    {
                        arTLedger.VoucherDetailId = Convert.ToInt32(drv["VoucherDetailId"]);
                    }
                    else
                    {
                        if (!Convert.IsDBNull(drv["NewVoucherDetailId"]))
                        {
                            arTLedger.VoucherDetailId = Convert.ToInt32(drv["NewVoucherDetailId"]);
                        }
                    }

                    if (!Convert.IsDBNull(drv["Credit"]))
                    {
                        if (Convert.ToDecimal(drv["Credit"]) > 0)
                        {
                            //decimal difference = 0;
                            if (!Convert.IsDBNull(drv["VoucherDetailId"]))
                            {
                                if (!Convert.IsDBNull(drv["PreviousCredit"]))
                                    difference = Convert.ToDecimal(drv["Credit"]) - Convert.ToDecimal(drv["PreviousCredit"]);
                                else
                                    difference = Convert.ToDecimal(drv["Credit"]);
                                if (difference < 0)
                                    arTLedger.Debit = Math.Abs(difference);
                                else
                                    arTLedger.Credit = Convert.ToDecimal(difference);
                            }
                            else
                                arTLedger.Credit = Convert.ToDecimal(drv["Credit"]);
                        }
                    }

                    if (!Convert.IsDBNull(drv["Debit"]))
                    {
                        if (Convert.ToDecimal(drv["Debit"]) > 0)
                        {
                            //decimal difference = 0;
                            if (!Convert.IsDBNull(drv["VoucherDetailId"]))
                            {
                                if (!Convert.IsDBNull(drv["PreviousDebit"]))
                                    difference = Convert.ToDecimal(drv["Debit"]) - Convert.ToDecimal(drv["PreviousDebit"]);
                                else
                                    difference = Convert.ToDecimal(drv["Debit"]);
                                if (difference < 0)
                                    arTLedger.Credit = Math.Abs(difference);
                                else
                                    arTLedger.Debit = Convert.ToDecimal(difference);
                            }
                            else
                                arTLedger.Debit = Convert.ToDecimal(drv["Debit"]);

                        }
                    }

                    if (reference != null)
                        arTLedger.Remarks = reference.Trim();
                    if (remarks != null)
                        //if (remarks.Length > 40)
                        //    if (reference == null)
                        //        arTLedger.Remarks = voucherHeader.VoucherNumber + "/" + remarks.Substring(0, 40);
                        //    else
                        //        arTLedger.Remarks = voucherHeader.VoucherNumber + "/" + reference.Trim() + " - " + remarks.Substring(0, 40);

                        //else

                        arTLedger.Remarks = remarks;
                    else
                        if (reference != null)
                        arTLedger.Remarks = voucherDocInfo.DocNo + "/" + reference.Trim() + " - " + remarks;
                    else
                        arTLedger.Remarks = remarks;

                    if (!Convert.IsDBNull(drv["Remarks"]))
                        if (Convert.ToString(drv["Remarks"]) != "")
                            if (arTLedger.Remarks.Trim().Length + Convert.ToString(drv["Remarks"]).Length > 40)
                                arTLedger.Remarks = voucherDocInfo.DocNo + "/" + (arTLedger.Remarks.Trim() + " - " + Convert.ToString(drv["Remarks"]).Trim()).Substring(0, 40);
                            else
                                arTLedger.Remarks = voucherDocInfo.DocNo + "/" + arTLedger.Remarks.Trim() + " - " + Convert.ToString(drv["Remarks"]).Trim();

                    if (voucherHeader.IsCancelled)
                    {
                        //   arTLedger.Remarks = "CANCELLED -" + voucherDocInfo.DocNo + "/" + voucherHeader.DocReference;
                    }


                    arTLedger.Save();
                    arTLedger.Reload();
                    arTLedger = null;
                }

                if (arTrade.CustomerId != null && Convert.IsDBNull(drv["CustomerId"]))
                    drv["CustomerId"] = arTrade.CustomerId;

            }
            return arTrade.AccountsReceivableId;

        }
        public void UpdateARNonTrade(ref AccountsReceivableNonTrade arNonTrade, DataRowView drv, VoucherHeader voucherHeader, string remarks, string reference, DateTime DateLastUpdated, bool IsForced = false, int? ProviderId = null, int? CustomerId = null, int? MemberId = null, int? BranchId = null, int? SubsidiaryAccountId = null, int? DepartmentId = null, int? DivisionId = null, int? SectionId = null, int? PersonnelId = null, int? ContactId = null, int? ClientId = null)
        {
            if ( IsForced || (voucherHeader.IsApproved || voucherHeader.IsValidated || voucherHeader.IsChecked || voucherHeader.IsPaid))
            {
                DocumentInfoView voucherDocInfo = DocumentInfoView.GetByDocumentId(voucherHeader.DocumentId);
                decimal difference = 0;
                bool IsEdit = false;
                // AccountsReceivableTrade arTrade = new AccountsReceivableTrade();
                if (arNonTrade == null)
                {
                    arNonTrade = new AccountsReceivableNonTrade();
                    arNonTrade.DocumentId = voucherHeader.DocumentId;

                    if (CustomerId > 0)
                    {
                        arNonTrade.CustomerId = CustomerId;
                    }
                    else
                        if (voucherHeader.CustomerId != null)
                        arNonTrade.CustomerId = voucherHeader.CustomerId;

                    if (!Convert.IsDBNull(drv["AccountId"]))
                        arNonTrade.AccountId = Convert.ToInt32(drv["AccountId"]);
                }

                arNonTrade.TransactionDate = voucherHeader.TransactionDate;

                //arTrade = arTrade.Load(Convert.ToInt32(drv["AccountsReceivableId"]));


                if (!Convert.IsDBNull(drv["Debit"]))
                {
                    if (voucherHeader.IsCancelled)
                    {
                        if (Convert.ToDecimal(drv["Debit"]) > 0)
                            arNonTrade.AmountPaid -= Convert.ToDecimal(drv["Debit"]);
                    }
                    else
                    {
                        if (!Convert.IsDBNull(drv["PreviousDebit"]))
                        {
                            if (Convert.ToDecimal(drv["PreviousDebit"]) > 0)
                            {
                                IsEdit = true;
                                difference = Convert.ToDecimal(drv["Debit"]) - Convert.ToDecimal(drv["PreviousDebit"]);
                                arNonTrade.Amount += Convert.ToDecimal(difference);
                            }
                            else
                                arNonTrade.Amount += Convert.ToDecimal(drv["Debit"]);
                        }
                        else
                            arNonTrade.Amount += Convert.ToDecimal(drv["Debit"]);
                    }
                }

                if (!Convert.IsDBNull(drv["Credit"]))
                {
                    if (voucherHeader.IsCancelled)
                    {
                        if (Convert.ToDecimal(drv["Credit"]) > 0)
                            arNonTrade.Amount -= Convert.ToDecimal(drv["Credit"]);
                    }
                    else
                    {
                        if (!Convert.IsDBNull(drv["PreviousCredit"]))
                        {
                            if (Convert.ToDecimal(drv["PreviousCredit"]) > 0)
                            {
                                IsEdit = true;
                                difference = Convert.ToDecimal(drv["Credit"]) - Convert.ToDecimal(drv["PreviousCredit"]);
                                arNonTrade.AmountPaid += Convert.ToDecimal(difference);
                            }
                            else
                                arNonTrade.AmountPaid += Convert.ToDecimal(drv["Credit"]);
                        }
                        else
                            arNonTrade.AmountPaid += Convert.ToDecimal(drv["Credit"]);
                    }
                }
                arNonTrade.Balance = arNonTrade.Amount - arNonTrade.AmountPaid;
                arNonTrade.DateLastPaid = voucherHeader.TransactionDate;

                if (DateLastUpdated != null)
                    arNonTrade.DateLastPaid = DateLastUpdated;
                else
                    arNonTrade.DateLastPaid = voucherHeader.TransactionDate;


                if (!Convert.IsDBNull(drv["VoucherDetailId"]))
                {
                    if (voucherDocInfo.DocCode == Enterprise.Controls.DocumentTypeCodes.GeneralJournalDocumentCode ||
                       voucherDocInfo.DocCode == Enterprise.Controls.DocumentTypeCodes.CreditMemoDocumentCode)
                       
                    {
                        arNonTrade.UpdateAdjustmentVoucherDetailIds(Convert.ToInt32(drv["VoucherDetailId"]));
                    }
                    else
                        arNonTrade.UpdateLiquidationVoucherDetailIds(Convert.ToInt32(drv["VoucherDetailId"]));

                }
                else
                {
                    if (!Convert.IsDBNull(drv["NewVoucherDetailId"]))
                    {
                        if (voucherDocInfo.DocCode == Enterprise.Controls.DocumentTypeCodes.GeneralJournalDocumentCode ||
                       voucherDocInfo.DocCode == Enterprise.Controls.DocumentTypeCodes.CreditMemoDocumentCode)
                        {
                            arNonTrade.UpdateAdjustmentVoucherDetailIds(Convert.ToInt32(drv["NewVoucherDetailId"]));
                        }
                        else
                            arNonTrade.UpdateLiquidationVoucherDetailIds(Convert.ToInt32(drv["NewVoucherDetailId"]));
                    }
                }


                arNonTrade.Save();
                arNonTrade.Reload();

                if (!IsEdit || (IsEdit && difference > 0))
                {
                    var arNTLedger = new AccountsReceivableNonTradeLedger();
                    if (!Convert.IsDBNull(drv["AccountId"]))
                        arNTLedger.AccountId = Convert.ToInt32(drv["AccountId"]);
                    arNTLedger.TransactionDate = voucherHeader.TransactionDate;
                    arNTLedger.AccountsReceivableNonTradeId = arNonTrade.AccountsReceivableNonTradeId;
                    arNTLedger.DocumentId = voucherHeader.DocumentId;
                    arNTLedger.VoucherId = voucherHeader.VoucherId;
                    if (!Convert.IsDBNull(drv["Credit"]))
                    {
                        if (Convert.ToDecimal(drv["Credit"]) > 0)
                        {
                            //decimal difference = 0;
                            if (!Convert.IsDBNull(drv["VoucherDetailId"]))
                            {
                                if (!Convert.IsDBNull(drv["PreviousCredit"]))
                                    difference = Convert.ToDecimal(drv["Credit"]) - Convert.ToDecimal(drv["PreviousCredit"]);
                                else
                                    difference = Convert.ToDecimal(drv["Credit"]);
                                if (difference < 0)
                                    arNTLedger.Debit = Math.Abs(difference);
                                else
                                    arNTLedger.Credit = Convert.ToDecimal(difference);
                            }
                            else
                                arNTLedger.Credit = Convert.ToDecimal(drv["Credit"]);
                        }
                    }
                    if (!Convert.IsDBNull(drv["Debit"]))
                    {
                        if (Convert.ToDecimal(drv["Debit"]) > 0)
                        {
                            //decimal difference = 0;
                            if (!Convert.IsDBNull(drv["VoucherDetailId"]))
                            {
                                if (!Convert.IsDBNull(drv["PreviousDebit"]))
                                    difference = Convert.ToDecimal(drv["Debit"]) - Convert.ToDecimal(drv["PreviousDebit"]);
                                else
                                    difference = Convert.ToDecimal(drv["Debit"]);
                                if (difference < 0)
                                    arNTLedger.Credit = Math.Abs(difference);
                                else
                                    arNTLedger.Debit = Convert.ToDecimal(difference);
                            }
                            else
                                arNTLedger.Debit = Convert.ToDecimal(drv["Debit"]);

                        }
                    }
                    if (reference != null)
                        arNTLedger.Remarks = reference.Trim();
                    if (remarks != null)
                        //if (remarks.Length > 40)
                        //    if (reference != null)
                        //        arNTLedger.Remarks = voucherHeader.VoucherNumber + "/" + reference.Trim() + " - " + remarks.Substring(0, 40);
                        //    else
                        //        arNTLedger.Remarks = voucherHeader.VoucherNumber + "/" + remarks.Substring(0, 40);

                        //else
                            arNTLedger.Remarks = remarks;
                    else
                        if (reference != null)
                        arNTLedger.Remarks = voucherDocInfo.DocNo + "/" + reference.Trim() + " - " + remarks;
                    else
                        arNTLedger.Remarks = voucherDocInfo.DocNo + "/" + remarks;

                    if (!Convert.IsDBNull(drv["Remarks"]))
                        if (Convert.ToString(drv["Remarks"]) != "")
                            if (arNTLedger.Remarks.Trim().Length + Convert.ToString(drv["Remarks"]).Length > 40)
                                arNTLedger.Remarks = voucherDocInfo.DocNo + "/" + (arNTLedger.Remarks.Trim() + " - " + Convert.ToString(drv["Remarks"]).Trim()).Substring(0, 40);
                            else
                                arNTLedger.Remarks = voucherDocInfo.DocNo + "/" + arNTLedger.Remarks.Trim() + " - " + Convert.ToString(drv["Remarks"]);

                    if (voucherHeader.IsCancelled)
                        arNTLedger.Remarks = "CANCELLED -" + voucherDocInfo.DocNo + "/" + voucherHeader.DocReference;
                    arNTLedger.Save();
                    arNTLedger.Reload();
                    arNTLedger = null;

                }

                if (arNonTrade.CustomerId != null && Convert.IsDBNull(drv["CustomerId"]))
                    drv["CustomerId"] = arNonTrade.CustomerId;


                //arNonTrade = null;
            }
        }

        public int UpdateAPTrade(AccountsPayableTrade apTrade, DataRowView drv, VoucherHeader voucherHeader, string remarks, string reference, DateTime DateLastUpdated, int? ProviderId = null, int? CustomerId = null, int? MemberId = null, int? BranchId = null, int? SubsidiaryAccountId = null, int? DepartmentId = null, int? DivisionId = null, int? SectionId = null, int? PersonnelId = null, int? ContactId = null, int? ClientId = null, AccountsPayableConfig apConfig = null, bool IsForced = false)
        {
            if (IsForced || (voucherHeader.IsApproved || voucherHeader.IsValidated || voucherHeader.IsChecked || voucherHeader.IsPaid))
            {
                decimal difference = 0;
                bool IsNewAPT = false;
                bool IsEdit = false;
                VoucherHeader apvoucherHeader = null;

                DocumentInfoView voucherDocInfo = DocumentInfoView.GetByDocumentId(voucherHeader.DocumentId);
                // AccountsReceivableTrade arTrade = new AccountsReceivableTrade();
                if (apTrade == null)
                {
                    IsNewAPT = true;
                    //Provider supplier = Provider.GetByProviderId(ProviderId);
                    //xctlVoucherHeader ctlVoucherHeader = new xctlVoucherHeader();
                    //ctlVoucherHeader.DocCode = "APV";
                    //ctlVoucherHeader.VoucherHeaderName = supplier.ProviderName;
                    //ctlVoucherHeader.ProviderId = Convert.ToInt32(supplier.ProviderId);
                    //if (voucherHeader.TransactionDate != DateTime.MinValue)
                    //    ctlVoucherHeader.TransactionDate = Convert.ToDateTime(voucherHeader.TransactionDate);
                    //else
                    //    ctlVoucherHeader.TransactionDate = DateTime.Now; // Convert.ToDateTime(voucherHeader.TransactionDate);

                    //// ctlVoucherHeader.TotalAmount = Convert.ToDouble(this.textEditAmount.EditValue);
                    //ctlVoucherHeader.Tag = Enterprise.Controls.Globals.LoggedPersonnel;
                    //ctlVoucherHeader.Particulars = remarks;

                    //apvoucherHeader = ctlVoucherHeader.Save("A/P Trade Entry", true);


                    apTrade = new AccountsPayableTrade();

                    apTrade.DocumentId = voucherHeader.DocumentId;
                    apTrade.TransactionDate = voucherHeader.TransactionDate;
                    apTrade.HostBranchId = voucherHeader.HostBranchId;
                    apTrade.AccountsPayableConfigId = apConfig.AccountsPayableConfigId;

                    // var voucherDocInfo = DocumentInfoView.GetByDocumentId(voucherHeader.DocumentId);

                    apTrade.Reference = voucherDocInfo.DocNo;


                    #region "entity info assignment"                 

                    if (ProviderId != null)
                    {
                        if (Convert.ToInt32(ProviderId) > 0)
                        {
                            apTrade.ProviderId = ProviderId;
                        }
                        else
                        {
                            if (voucherHeader.ProviderId != null)
                                apTrade.ProviderId = voucherHeader.ProviderId;
                        }
                    }
                    else
                    {
                        if (voucherHeader.ProviderId != null)
                            apTrade.ProviderId = voucherHeader.ProviderId;
                    }

                    if (BranchId != null)
                    {
                        if (Convert.ToInt32(BranchId) > 0)
                        {
                            apTrade.BranchId = BranchId;
                        }
                        else
                        {
                            if (voucherHeader.BranchId != null)
                                apTrade.BranchId = voucherHeader.BranchId;
                        }
                    }
                    else
                    {
                        if (voucherHeader.BranchId != null)
                            apTrade.BranchId = voucherHeader.BranchId;
                    }

                    if (PersonnelId != null)
                    {
                        if (Convert.ToInt32(PersonnelId) > 0)
                        {
                            apTrade.PersonnelId = PersonnelId;
                        }
                        else
                        {
                            if (voucherHeader.PersonnelId != null)
                                apTrade.PersonnelId = voucherHeader.PersonnelId;
                        }
                    }
                    else
                    {
                        if (voucherHeader.PersonnelId != null)
                            apTrade.PersonnelId = voucherHeader.PersonnelId;
                    }

                    if (ContactId != null)
                    {
                        if (Convert.ToInt32(ContactId) > 0)
                        {
                            apTrade.ContactId = ContactId;
                        }
                        else
                        {
                            if (voucherHeader.ContactId != null)
                                apTrade.ContactId = voucherHeader.ContactId;
                        }
                    }
                    else
                    {
                        if (voucherHeader.ContactId != null)
                            apTrade.ContactId = voucherHeader.ContactId;
                    }

                    if (CustomerId != null)
                    {
                        if (Convert.ToInt32(CustomerId) > 0)
                        {
                            apTrade.CustomerId = CustomerId;
                        }
                        else
                        {
                            if (voucherHeader.CustomerId != null)
                                apTrade.CustomerId = voucherHeader.CustomerId;
                        }
                    }
                    else
                    {
                        if (voucherHeader.CustomerId != null)
                            apTrade.CustomerId = voucherHeader.CustomerId;
                    }

                    if (MemberId != null)
                    {
                        if (Convert.ToInt32(MemberId) > 0)
                        {
                            apTrade.MemberId = MemberId;
                        }
                        else
                        {
                            if (voucherHeader.MemberId != null)
                                apTrade.MemberId = voucherHeader.MemberId;
                        }
                    }
                    else
                    {
                        if (voucherHeader.MemberId != null)
                            apTrade.MemberId = voucherHeader.MemberId;
                    }

                    if (ClientId != null)
                    {
                        if (Convert.ToInt32(ClientId) > 0)
                        {
                            apTrade.ClientId = ClientId;
                        }
                        else
                        {
                            if (voucherHeader.ClientId != null)
                                apTrade.ClientId = voucherHeader.ClientId;
                        }
                    }
                    else
                    {
                        if (voucherHeader.ClientId != null)
                            apTrade.ClientId = voucherHeader.ClientId;
                    }

                    if (SubsidiaryAccountId != null)
                    {
                        if (Convert.ToInt32(SubsidiaryAccountId) > 0)
                        {
                            apTrade.SubsidiaryAccountId = SubsidiaryAccountId;
                        }
                        else
                        {
                            if (voucherHeader.SubsidiaryAccountId != null)
                                apTrade.SubsidiaryAccountId = voucherHeader.SubsidiaryAccountId;
                        }
                    }
                    else
                    {
                        if (voucherHeader.SubsidiaryAccountId != null)
                            apTrade.SubsidiaryAccountId = voucherHeader.SubsidiaryAccountId;
                    }

                    if (DepartmentId != null)
                    {
                        if (Convert.ToInt32(DepartmentId) > 0)
                        {
                            apTrade.DepartmentId = DepartmentId;
                        }
                        else
                        {
                            if (voucherHeader.DepartmentId != null)
                                apTrade.DepartmentId = voucherHeader.DepartmentId;
                        }
                    }
                    else
                    {
                        if (voucherHeader.DepartmentId != null)
                            apTrade.DepartmentId = voucherHeader.DepartmentId;
                    }

                    if (DivisionId != null)
                    {
                        if (Convert.ToInt32(DivisionId) > 0)
                        {
                            apTrade.DivisionId = DivisionId;
                        }
                        else
                        {
                            if (voucherHeader.DivisionId != null)
                                apTrade.DivisionId = voucherHeader.DivisionId;
                        }
                    }
                    else
                    {
                        if (voucherHeader.DivisionId != null)
                            apTrade.DivisionId = voucherHeader.DivisionId;
                    }

                    if (SectionId != null)
                    {
                        if (Convert.ToInt32(SectionId) > 0)
                        {
                            apTrade.SectionId = SectionId;
                        }
                        else
                        {
                            if (voucherHeader.SectionId != null)
                                apTrade.SectionId = voucherHeader.SectionId;
                        }
                    }
                    else
                    {
                        if (voucherHeader.SectionId != null)
                            apTrade.SectionId = voucherHeader.SectionId;
                    }

                    #endregion "entity info assignment"

                    if (apConfig != null)
                        apTrade.AccountId = Convert.ToInt32(apConfig.CreditAccountId);
                    else
                    {
                        if (!Convert.IsDBNull(drv["AccountId"]))
                            apTrade.AccountId = Convert.ToInt32(drv["AccountId"]);
                    }
                }

                {
                    if (!Convert.IsDBNull(drv["Credit"]))
                    {
                        if (voucherHeader.IsCancelled)
                        {
                            if (Convert.ToDecimal(drv["Credit"]) > 0)
                                apTrade.AmountPaid -= Convert.ToDecimal(drv["Credit"]);
                        }
                        else
                        {
                            //if (!Convert.IsDBNull(drv["PreviousCredit"]))
                            //{
                            //    if (Convert.ToDecimal(drv["PreviousCredit"]) > 0)
                            //    {
                            //        IsEdit = true;
                            //        difference = Convert.ToDecimal(drv["Credit"]) - Convert.ToDecimal(drv["PreviousCredit"]);
                            //        apTrade.Amount += Convert.ToDecimal(difference);
                            //    }
                            //    else
                            //        apTrade.Amount += Convert.ToDecimal(drv["Credit"]);
                            //}
                            //else
                            //apTrade.Amount += Convert.ToDecimal(drv["Credit"]);
                            if (Convert.ToDecimal(drv["Credit"]) > 0)
                                apTrade.Amount = Convert.ToDecimal(drv["Credit"]);
                        }
                    }

                    if (!Convert.IsDBNull(drv["Debit"]))
                    {
                        if (voucherHeader.IsCancelled)
                        {
                            if (Convert.ToDecimal(drv["Debit"]) > 0)
                                apTrade.Amount -= Convert.ToDecimal(drv["Debit"]);
                        }
                        else
                        {
                            //if (!Convert.IsDBNull(drv["PreviousDebit"]))
                            //{
                            //    if (Convert.ToDecimal(drv["PreviousDebit"]) > 0)
                            //    {
                            //        IsEdit = true;
                            //        difference = Convert.ToDecimal(drv["Debit"]) - Convert.ToDecimal(drv["PreviousDebit"]);
                            //        apTrade.AmountPaid += Convert.ToDecimal(difference);
                            //    }
                            //    else
                            //        apTrade.AmountPaid += Convert.ToDecimal(drv["Debit"]);
                            //}
                            //else
                            //    apTrade.AmountPaid += Convert.ToDecimal(drv["Debit"]);

                            apTrade.AmountPaid += Convert.ToDecimal(drv["Debit"]);

                        }
                    }
                }

                apTrade.Balance = apTrade.Amount - apTrade.AmountPaid;
                apTrade.DateLastPaid = voucherHeader.TransactionDate;

                if (DateLastUpdated != null)
                    apTrade.DateLastPaid = DateLastUpdated;
                else
                    apTrade.DateLastPaid = voucherHeader.TransactionDate;

                if (!Convert.IsDBNull(drv["VoucherDetailId"]))
                {
                    if (voucherDocInfo.DocCode == Enterprise.Controls.DocumentTypeCodes.GeneralJournalDocumentCode ||
                       voucherDocInfo.DocCode == Enterprise.Controls.DocumentTypeCodes.DebitMemoDocumentCode)
                    {
                        apTrade.UpdateAdjustmentVoucherDetailIds(Convert.ToInt32(drv["VoucherDetailId"]));
                    }
                    else
                        apTrade.UpdateLiquidationVoucherDetailIds(Convert.ToInt32(drv["VoucherDetailId"]));
                }
                else
                {
                    if (!Convert.IsDBNull(drv["NewVoucherDetailId"]))
                    {
                        if (voucherDocInfo.DocCode == Enterprise.Controls.DocumentTypeCodes.GeneralJournalDocumentCode ||
                       voucherDocInfo.DocCode == Enterprise.Controls.DocumentTypeCodes.DebitMemoDocumentCode)
                        {
                            apTrade.UpdateAdjustmentVoucherDetailIds(Convert.ToInt32(drv["NewVoucherDetailId"]));
                        }
                        else
                            apTrade.UpdateLiquidationVoucherDetailIds(Convert.ToInt32(drv["NewVoucherDetailId"]));
                    }
                }

                apTrade.Save();
                apTrade.Reload();

                if (IsNewAPT)
                {
                    drv["AccountsPayableId"] = apTrade.AccountsPayableId;
                    // voucherHeader = apvoucherHeader;
                }

                if (!IsEdit || (IsEdit && difference > 0))
                {
                    var apTLedger = new AccountsPayableTradeLedger();
                    if (!Convert.IsDBNull(drv["AccountId"]))
                        apTLedger.AccountId = Convert.ToInt32(drv["AccountId"]);
                    apTLedger.TransactionDate = voucherHeader.TransactionDate;
                    apTLedger.AccountPayableId = apTrade.AccountsPayableId;
                    apTLedger.DocumentId = voucherHeader.DocumentId;
                    apTLedger.VoucherId = voucherHeader.VoucherId;

                    if (!Convert.IsDBNull(drv["VoucherDetailId"]))
                    {
                        apTLedger.VoucherDetailId = Convert.ToInt32(drv["VoucherDetailId"]);
                    }
                    else
                    {
                        if (!Convert.IsDBNull(drv["NewVoucherDetailId"]))
                        {
                            apTLedger.VoucherDetailId = Convert.ToInt32(drv["NewVoucherDetailId"]);
                        }
                    }

                    if (!Convert.IsDBNull(drv["Credit"]))
                    {
                        if (Convert.ToDecimal(drv["Credit"]) > 0)
                        {
                            //decimal difference = 0;
                            if (!Convert.IsDBNull(drv["VoucherDetailId"]))
                            {
                                if (!Convert.IsDBNull(drv["PreviousCredit"]))
                                    difference = Convert.ToDecimal(drv["Credit"]) - Convert.ToDecimal(drv["PreviousCredit"]);
                                else
                                    difference = Convert.ToDecimal(drv["Credit"]);
                                if (difference < 0)
                                    apTLedger.Debit = Math.Abs(difference);
                                else
                                    apTLedger.Credit = Convert.ToDecimal(difference);
                            }
                            else
                                apTLedger.Credit = Convert.ToDecimal(drv["Credit"]);


                        }
                    }
                    if (!Convert.IsDBNull(drv["Debit"]))
                    {
                        if (Convert.ToDecimal(drv["Debit"]) > 0)
                        {
                            //decimal difference = 0;
                            if (!Convert.IsDBNull(drv["VoucherDetailId"]))
                            {
                                if (!Convert.IsDBNull(drv["PreviousDebit"]))
                                    difference = Convert.ToDecimal(drv["Debit"]) - Convert.ToDecimal(drv["PreviousDebit"]);
                                else
                                    difference = Convert.ToDecimal(drv["Debit"]);
                                if (difference < 0)
                                    apTLedger.Credit = Math.Abs(difference);
                                else
                                    apTLedger.Debit = Convert.ToDecimal(difference);
                            }
                            else
                                apTLedger.Debit = Convert.ToDecimal(drv["Debit"]);

                        }
                    }
                    if (reference != null)
                    {
                        if (!reference.Trim().Contains(voucherDocInfo.DocNo))
                            apTLedger.Remarks = $"{voucherDocInfo.DocNo}/{reference.Trim()}";
                    }
                    if (remarks != null)
                    {
                        if (remarks.Contains(voucherDocInfo.DocNo))
                            apTLedger.Remarks = voucherDocInfo.DocNo + "/" + remarks;
                    }
                    else
                    {
                        if (reference != null)
                        {
                            if (!reference.Trim().Contains(voucherDocInfo.DocNo))
                                apTLedger.Remarks = voucherDocInfo.DocNo + "/" + reference.Trim();
                            
                            if (apTLedger.Remarks != null)
                                if (!apTLedger.Remarks.Contains(remarks))
                                {
                                    apTLedger.Remarks += " - " + remarks;
                                }
                        }
                        else
                        {
                            if (remarks.Contains(voucherDocInfo.DocNo))
                                apTLedger.Remarks = voucherDocInfo.DocNo + "/" + remarks;
                        }
                        
                    }
                    if (!Convert.IsDBNull(drv["Remarks"]))
                        if (Convert.ToString(drv["Remarks"]) != "")
                            if (apTLedger.Remarks.Trim().Length + Convert.ToString(drv["Remarks"]).Length > 40)
                                apTLedger.Remarks = voucherDocInfo.DocNo + "/" + (apTLedger.Remarks.Trim() + " - " + Convert.ToString(drv["Remarks"]).Trim()).Substring(0, 40);
                            else
                                apTLedger.Remarks = voucherDocInfo.DocNo + "/" + apTLedger.Remarks.Trim() + " - " + Convert.ToString(drv["Remarks"]);

                    if (voucherHeader.IsCancelled)
                        apTLedger.Remarks = "CANCELLED - " + voucherDocInfo.DocNo + "/" + voucherHeader.DocReference;
                    apTLedger.Save();
                    apTLedger.Reload();
                    apTLedger = null;
                }

                #region "update datarowview info"

                if (apTrade.ProviderId != null && Convert.IsDBNull(drv["ProviderId"]))
                    drv["ProviderId"] = apTrade.ProviderId;
                if (apTrade.CustomerId != null && Convert.IsDBNull(drv["CustomerId"]))
                    drv["CustomerId"] = apTrade.CustomerId;
                if (apTrade.ContactId != null && Convert.IsDBNull(drv["ContactId"]))
                    drv["ContactId"] = apTrade.ContactId;
                if (apTrade.ClientId != null && Convert.IsDBNull(drv["ClientId"]))
                    drv["ClientId"] = apTrade.ClientId;
                if (apTrade.PersonnelId != null && Convert.IsDBNull(drv["PersonnelId"]))
                    drv["PersonnelId"] = apTrade.PersonnelId;
                if (apTrade.MemberId != null && Convert.IsDBNull(drv["MemberId"]))
                    drv["MemberId"] = apTrade.MemberId;
                if (apTrade.SubsidiaryAccountId != null && Convert.IsDBNull(drv["SubsidiaryAccountId"]))
                    drv["SubsidiaryAccountId"] = apTrade.SubsidiaryAccountId;
                if (apTrade.DepartmentId != null && Convert.IsDBNull(drv["DepartmentId"]))
                    drv["DepartmentId"] = apTrade.DepartmentId;
                if (apTrade.DivisionId != null && Convert.IsDBNull(drv["DivisionId"]))
                    drv["DivisionId"] = apTrade.DivisionId;
                if (apTrade.SectionId != null && Convert.IsDBNull(drv["SectionId"]))
                    drv["SectionId"] = apTrade.SectionId;
                if (apTrade.BranchId != null && Convert.IsDBNull(drv["BranchId"]))
                    drv["BranchId"] = apTrade.BranchId;

                #endregion "update datarowview info"
            }

            return apTrade.AccountsPayableId;

        }

        public void UpdateAPNonTrade(AccountsPayableNonTrade apNTrade, DataRowView drv, VoucherHeader voucherHeader, string remarks, string reference, DateTime DateLastUpdated, bool IsForced=false, int? ProviderId = null, int? CustomerId = null, int? MemberId = null, int? BranchId = null, int? SubsidiaryAccountId = null, int? DepartmentId = null, int? DivisionId = null, int? SectionId = null, int? PersonnelId = null, int? ContactId = null, int? ClientId = null)
        {

            if ( IsForced || (voucherHeader.IsApproved || voucherHeader.IsValidated || voucherHeader.IsChecked || voucherHeader.IsPaid))
            {
                DocumentInfoView voucherDocInfo = DocumentInfoView.GetByDocumentId(voucherHeader.DocumentId);
                decimal difference = 0;
                bool IsEdit = false;
                // AccountsReceivableTrade arTrade = new AccountsReceivableTrade();
                if (apNTrade == null)
                {
                    apNTrade = new AccountsPayableNonTrade();
                    apNTrade.TransactionDate = voucherHeader.TransactionDate;
                    apNTrade.Reference = voucherHeader.DocReference;
                    apNTrade.DocumentId = voucherHeader.DocumentId;
                    apNTrade.Amount = Convert.ToDecimal(drv["Credit"]);

                    if (ContactId > 0)
                    {
                        apNTrade.ContactId = ContactId;
                    }
                    else
                        if (voucherHeader.ContactId != null)
                        apNTrade.ContactId = voucherHeader.ContactId;

                    if (!Convert.IsDBNull(drv["AccountId"]))
                        apNTrade.AccountId = Convert.ToInt32(drv["AccountId"]);
                }
                else
                {
                    if (!Convert.IsDBNull(drv["Credit"]))
                    {
                        if (voucherHeader.IsCancelled)
                        {
                            if (Convert.ToDecimal(drv["Credit"]) > 0)
                                apNTrade.AmountPaid -= Convert.ToDecimal(drv["Credit"]);
                        }
                        else
                        {
                            if (!Convert.IsDBNull(drv["PreviousCredit"]))
                            {
                                if (Convert.ToDecimal(drv["PreviousCredit"]) > 0)
                                {
                                    IsEdit = true;
                                    difference = Convert.ToDecimal(drv["Credit"]) - Convert.ToDecimal(drv["PreviousCredit"]);
                                    apNTrade.Amount += Convert.ToDecimal(difference);
                                }
                                else
                                    apNTrade.Amount += Convert.ToDecimal(drv["Credit"]);
                            }
                            else
                                apNTrade.Amount += Convert.ToDecimal(drv["Credit"]);
                        }
                    }

                    if (!Convert.IsDBNull(drv["Debit"]))
                    {
                        if (voucherHeader.IsCancelled)
                        {
                            if (Convert.ToDecimal(drv["Debit"]) > 0)
                                apNTrade.Amount -= Convert.ToDecimal(drv["Debit"]);
                        }
                        else
                        {
                            if (!Convert.IsDBNull(drv["PreviousDebit"]))
                            {
                                if (Convert.ToDecimal(drv["PreviousDebit"]) > 0)
                                {
                                    IsEdit = true;
                                    difference = Convert.ToDecimal(drv["Debit"]) - Convert.ToDecimal(drv["PreviousDebit"]);
                                    apNTrade.AmountPaid += Convert.ToDecimal(difference);
                                }
                                else
                                    apNTrade.AmountPaid += Convert.ToDecimal(drv["Debit"]);
                            }
                            else
                                apNTrade.AmountPaid += Convert.ToDecimal(drv["Debit"]);
                        }
                    }
                }
                apNTrade.Balance = apNTrade.Amount - apNTrade.AmountPaid;
                apNTrade.DateLastPaid = voucherHeader.TransactionDate;

                if (DateLastUpdated != null)
                    apNTrade.DateLastPaid = DateLastUpdated;
                else
                    apNTrade.DateLastPaid = voucherHeader.TransactionDate;

                if (!Convert.IsDBNull(drv["VoucherDetailId"]))
                {
                    if (voucherDocInfo.DocCode == Enterprise.Controls.DocumentTypeCodes.GeneralJournalDocumentCode ||
                       voucherDocInfo.DocCode == Enterprise.Controls.DocumentTypeCodes.DebitMemoDocumentCode)
                    {
                        apNTrade.UpdateAdjustmentVoucherDetailIds(Convert.ToInt32(drv["VoucherDetailId"]));
                    }
                    else
                        apNTrade.UpdateLiquidationVoucherDetailIds(Convert.ToInt32(drv["VoucherDetailId"]));
                }
                else
                {
                    if (!Convert.IsDBNull(drv["NewVoucherDetailId"]))
                    {
                        if (voucherDocInfo.DocCode == Enterprise.Controls.DocumentTypeCodes.GeneralJournalDocumentCode ||
                       voucherDocInfo.DocCode == Enterprise.Controls.DocumentTypeCodes.DebitMemoDocumentCode)
                        {
                            apNTrade.UpdateAdjustmentVoucherDetailIds(Convert.ToInt32(drv["NewVoucherDetailId"]));
                        }
                        else
                            apNTrade.UpdateLiquidationVoucherDetailIds(Convert.ToInt32(drv["NewVoucherDetailId"]));
                    }
                }

                apNTrade.Save();
                apNTrade.Reload();

                if (!IsEdit || (IsEdit && difference > 0))
                {
                    var apNTLedger = new AccountsPayableNonTradeLedger();
                    if (!Convert.IsDBNull(drv["AccountId"]))
                        apNTLedger.AccountId = Convert.ToInt32(drv["AccountId"]);
                    apNTLedger.TransactionDate = voucherHeader.TransactionDate;
                    apNTLedger.AccountsPayableNonTradeId = apNTrade.AccountsPayableNonTradeId;
                    apNTLedger.DocumentId = voucherHeader.DocumentId;
                    apNTLedger.VoucherId = voucherHeader.VoucherId;
                    if (!Convert.IsDBNull(drv["Credit"]))
                    {
                        if (Convert.ToDecimal(drv["Credit"]) > 0)
                        {
                            //decimal difference = 0;
                            if (!Convert.IsDBNull(drv["VoucherDetailId"]))
                            {
                                if (!Convert.IsDBNull(drv["PreviousCredit"]))
                                    difference = Convert.ToDecimal(drv["Credit"]) - Convert.ToDecimal(drv["PreviousCredit"]);
                                else
                                    difference = Convert.ToDecimal(drv["Credit"]);
                                if (difference < 0)
                                    apNTLedger.Debit = Math.Abs(difference);
                                else
                                    apNTLedger.Credit = Convert.ToDecimal(difference);
                            }
                            else
                                apNTLedger.Credit = Convert.ToDecimal(drv["Credit"]);


                        }
                    }
                    if (!Convert.IsDBNull(drv["Debit"]))
                    {
                        if (Convert.ToDecimal(drv["Debit"]) > 0)
                        {
                            //decimal difference = 0;
                            if (!Convert.IsDBNull(drv["VoucherDetailId"]))
                            {
                                if (!Convert.IsDBNull(drv["PreviousDebit"]))
                                    difference = Convert.ToDecimal(drv["Debit"]) - Convert.ToDecimal(drv["PreviousDebit"]);
                                else
                                    difference = Convert.ToDecimal(drv["Debit"]);
                                if (difference < 0)
                                    apNTLedger.Credit = Math.Abs(difference);
                                else
                                    apNTLedger.Debit = Convert.ToDecimal(difference);
                            }
                            else
                                apNTLedger.Debit = Convert.ToDecimal(drv["Debit"]);
                        }
                    }
                    if (reference != null)
                        apNTLedger.Remarks = voucherDocInfo.DocNo + "/" + reference.Trim();
                    if (remarks != null)
                        //if (remarks.Length > 40)
                        //    apNTLedger.Remarks = voucherDocInfo.DocNo + "/" + reference.Trim() + " - " + remarks;
                        //else
                            apNTLedger.Remarks = voucherDocInfo.DocNo + "/" + remarks;
                    else
                        if (reference != null)
                        apNTLedger.Remarks = voucherDocInfo.DocNo + "/" + reference.Trim() + " - " + remarks;
                    else
                        apNTLedger.Remarks = voucherDocInfo.DocNo + "/" + remarks;

                    if (!Convert.IsDBNull(drv["Remarks"]))
                        if (Convert.ToString(drv["Remarks"]) != "")
                            if (apNTLedger.Remarks.Trim().Length + Convert.ToString(drv["Remarks"]).Length > 40)
                                apNTLedger.Remarks = voucherDocInfo.DocNo + "/" + (apNTLedger.Remarks.Trim() + " - " + Convert.ToString(drv["Remarks"]).Trim()).Substring(0, 40);
                            else
                                apNTLedger.Remarks = voucherDocInfo.DocNo + "/" + apNTLedger.Remarks.Trim() + " - " + Convert.ToString(drv["Remarks"]);

                    if (voucherHeader.IsCancelled)
                        apNTLedger.Remarks = "CANCELLED -" + voucherDocInfo.DocNo + "/" + voucherHeader.DocReference;
                    apNTLedger.Save();
                    apNTLedger.Reload();
                    apNTLedger = null;
                }
                if (apNTrade.ContactId != null && Convert.IsDBNull(drv["ContactId"]))
                    drv["ContactId"] = apNTrade.ContactId;


                apNTrade = null;
            }
        }

        /*
        public int UpdateAPTrade<TAccountsPayable> (TAccountsPayable apTrade, DataRowView drv, VoucherHeader voucherHeader, string remarks, string reference, DateTime DateLastUpdated, int SupplierId = 0, AccountsPayableConfig apConfig = null, bool IsForced = false)
        {
            if ((!voucherHeader.IsCancelled || IsForced) && (voucherHeader.IsApproved || voucherHeader.IsValidated || voucherHeader.IsChecked || voucherHeader.IsPaid))
            {
                decimal difference = 0;
                bool IsNewAPT = false;
                bool IsEdit = false;
                VoucherHeader apvoucherHeader = null;

                DocumentInfoView voucherDocInfo = DocumentInfoView.GetByDocumentId(voucherHeader.DocumentId);
                // AccountsReceivableTrade arTrade = new AccountsReceivableTrade();
                if (apTrade == null)
                {
                    IsNewAPT = true;
                    Provider supplier = Provider.GetByProviderId(SupplierId);
                    //xctlVoucherHeader ctlVoucherHeader = new xctlVoucherHeader();
                    //ctlVoucherHeader.DocCode = "APV";
                    //ctlVoucherHeader.VoucherHeaderName = supplier.ProviderName;
                    //ctlVoucherHeader.ProviderId = Convert.ToInt32(supplier.ProviderId);
                    //if (voucherHeader.TransactionDate != DateTime.MinValue)
                    //    ctlVoucherHeader.TransactionDate = Convert.ToDateTime(voucherHeader.TransactionDate);
                    //else
                    //    ctlVoucherHeader.TransactionDate = DateTime.Now; // Convert.ToDateTime(voucherHeader.TransactionDate);

                    //// ctlVoucherHeader.TotalAmount = Convert.ToDouble(this.textEditAmount.EditValue);
                    //ctlVoucherHeader.Tag = Enterprise.Controls.Globals.LoggedPersonnel;
                    //ctlVoucherHeader.Particulars = remarks;

                    //apvoucherHeader = ctlVoucherHeader.Save("A/P Trade Entry", true);


                    if (apTrade is AccountsPayableTrade)
                    apTrade = new AccountsPayableTrade();

                    apTrade.DocumentId = voucherHeader.DocumentId;
                    apTrade.TransactionDate = voucherHeader.TransactionDate;
                    apTrade.HostBranchId = voucherHeader.HostBranchId;
                    apTrade.AccountsPayableConfigId = apConfig.AccountsPayableConfigId;

                    // var voucherDocInfo = DocumentInfoView.GetByDocumentId(voucherHeader.DocumentId);

                    apTrade.Reference = voucherDocInfo.DocNo;

                    if (SupplierId > 0)
                    {
                        apTrade.ProviderId = SupplierId;
                    }
                    else
                        if (voucherHeader.ProviderId != null)
                        apTrade.ProviderId = voucherHeader.ProviderId;

                    if (apConfig != null)
                        apTrade.AccountId = Convert.ToInt32(apConfig.CreditAccountId);
                    else
                    {
                        if (!Convert.IsDBNull(drv["AccountId"]))
                            apTrade.AccountId = Convert.ToInt32(drv["AccountId"]);
                    }
                }

                {
                    if (!Convert.IsDBNull(drv["Credit"]))
                    {
                        if (voucherHeader.IsCancelled)
                        {
                            if (Convert.ToDecimal(drv["Credit"]) > 0)
                                apTrade.AmountPaid -= Convert.ToDecimal(drv["Credit"]);
                        }
                        else
                        {
                            //if (!Convert.IsDBNull(drv["PreviousCredit"]))
                            //{
                            //    if (Convert.ToDecimal(drv["PreviousCredit"]) > 0)
                            //    {
                            //        IsEdit = true;
                            //        difference = Convert.ToDecimal(drv["Credit"]) - Convert.ToDecimal(drv["PreviousCredit"]);
                            //        apTrade.Amount += Convert.ToDecimal(difference);
                            //    }
                            //    else
                            //        apTrade.Amount += Convert.ToDecimal(drv["Credit"]);
                            //}
                            //else
                            //apTrade.Amount += Convert.ToDecimal(drv["Credit"]);
                            if (Convert.ToDecimal(drv["Credit"]) > 0)
                                apTrade.Amount = Convert.ToDecimal(drv["Credit"]);
                        }
                    }

                    if (!Convert.IsDBNull(drv["Debit"]))
                    {
                        if (voucherHeader.IsCancelled)
                        {
                            if (Convert.ToDecimal(drv["Debit"]) > 0)
                                apTrade.Amount -= Convert.ToDecimal(drv["Debit"]);
                        }
                        else
                        {
                            //if (!Convert.IsDBNull(drv["PreviousDebit"]))
                            //{
                            //    if (Convert.ToDecimal(drv["PreviousDebit"]) > 0)
                            //    {
                            //        IsEdit = true;
                            //        difference = Convert.ToDecimal(drv["Debit"]) - Convert.ToDecimal(drv["PreviousDebit"]);
                            //        apTrade.AmountPaid += Convert.ToDecimal(difference);
                            //    }
                            //    else
                            //        apTrade.AmountPaid += Convert.ToDecimal(drv["Debit"]);
                            //}
                            //else
                            //    apTrade.AmountPaid += Convert.ToDecimal(drv["Debit"]);

                            apTrade.AmountPaid += Convert.ToDecimal(drv["Debit"]);

                        }
                    }
                }

                apTrade.Balance = apTrade.Amount - apTrade.AmountPaid;
                apTrade.DateLastPaid = voucherHeader.TransactionDate;

                if (DateLastUpdated != null)
                    apTrade.DateLastPaid = DateLastUpdated;
                else
                    apTrade.DateLastPaid = voucherHeader.TransactionDate;

                if (!Convert.IsDBNull(drv["VoucherDetailId"]))
                {
                    apTrade.UpdateLiquidationVoucherDetailIds(Convert.ToInt32(drv["VoucherDetailId"]));
                }
                else
                {
                    if (!Convert.IsDBNull(drv["NewVoucherDetailId"]))
                    {
                        apTrade.UpdateLiquidationVoucherDetailIds(Convert.ToInt32(drv["NewVoucherDetailId"]));
                    }
                }

                apTrade.Save();
                apTrade.Reload();
                if (IsNewAPT)
                {
                    drv["AccountsPayableId"] = apTrade.AccountsPayableId;
                    // voucherHeader = apvoucherHeader;
                }

                if (!IsEdit || (IsEdit && difference > 0))
                {
                    var apTLedger = new AccountsPayableTradeLedger();
                    if (!Convert.IsDBNull(drv["AccountId"]))
                        apTLedger.AccountId = Convert.ToInt32(drv["AccountId"]);
                    apTLedger.TransactionDate = voucherHeader.TransactionDate;
                    apTLedger.AccountPayableId = apTrade.AccountsPayableId;
                    apTLedger.DocumentId = voucherHeader.DocumentId;
                    apTLedger.VoucherId = voucherHeader.VoucherId;

                    if (!Convert.IsDBNull(drv["VoucherDetailId"]))
                    {
                        apTLedger.VoucherDetailId = Convert.ToInt32(drv["VoucherDetailId"]);
                    }
                    else
                    {
                        if (!Convert.IsDBNull(drv["NewVoucherDetailId"]))
                        {
                            apTLedger.VoucherDetailId = Convert.ToInt32(drv["NewVoucherDetailId"]);
                        }
                    }

                    if (!Convert.IsDBNull(drv["Credit"]))
                    {
                        if (Convert.ToDecimal(drv["Credit"]) > 0)
                        {
                            //decimal difference = 0;
                            if (!Convert.IsDBNull(drv["VoucherDetailId"]))
                            {
                                if (!Convert.IsDBNull(drv["PreviousCredit"]))
                                    difference = Convert.ToDecimal(drv["Credit"]) - Convert.ToDecimal(drv["PreviousCredit"]);
                                else
                                    difference = Convert.ToDecimal(drv["Credit"]);
                                if (difference < 0)
                                    apTLedger.Debit = Math.Abs(difference);
                                else
                                    apTLedger.Credit = Convert.ToDecimal(difference);
                            }
                            else
                                apTLedger.Credit = Convert.ToDecimal(drv["Credit"]);


                        }
                    }
                    if (!Convert.IsDBNull(drv["Debit"]))
                    {
                        if (Convert.ToDecimal(drv["Debit"]) > 0)
                        {
                            //decimal difference = 0;
                            if (!Convert.IsDBNull(drv["VoucherDetailId"]))
                            {
                                if (!Convert.IsDBNull(drv["PreviousDebit"]))
                                    difference = Convert.ToDecimal(drv["Debit"]) - Convert.ToDecimal(drv["PreviousDebit"]);
                                else
                                    difference = Convert.ToDecimal(drv["Debit"]);
                                if (difference < 0)
                                    apTLedger.Credit = Math.Abs(difference);
                                else
                                    apTLedger.Debit = Convert.ToDecimal(difference);
                            }
                            else
                                apTLedger.Debit = Convert.ToDecimal(drv["Debit"]);

                        }
                    }
                    if (reference != null)
                        apTLedger.Remarks = voucherDocInfo.DocNo + "/" + reference.Trim();
                    if (remarks != null)
                        //if (remarks.Length > 40)
                        //    apTLedger.Remarks = voucherHeader.VoucherNumber + "/" + reference.Trim() + " - " + remarks.Substring(0, 40);
                        //else
                        apTLedger.Remarks = voucherDocInfo.DocNo + "/" + remarks;
                    else
                        if (reference != null)
                        apTLedger.Remarks = voucherDocInfo.DocNo + "/" + reference.Trim() + " - " + remarks;
                    else
                        apTLedger.Remarks = voucherDocInfo.DocNo + "/" + remarks;

                    if (!Convert.IsDBNull(drv["Remarks"]))
                        if (Convert.ToString(drv["Remarks"]) != "")
                            if (apTLedger.Remarks.Trim().Length + Convert.ToString(drv["Remarks"]).Length > 40)
                                apTLedger.Remarks = voucherDocInfo.DocNo + "/" + (apTLedger.Remarks.Trim() + " - " + Convert.ToString(drv["Remarks"]).Trim()).Substring(0, 40);
                            else
                                apTLedger.Remarks = voucherDocInfo.DocNo + "/" + apTLedger.Remarks.Trim() + " - " + Convert.ToString(drv["Remarks"]);

                    if (voucherHeader.IsCancelled)
                        apTLedger.Remarks = "CANCELLED -" + voucherDocInfo.DocNo + "/" + voucherHeader.DocReference;
                    apTLedger.Save();
                    apTLedger.Reload();
                    apTLedger = null;
                }
                if (apTrade.ProviderId != null && Convert.IsDBNull(drv["ProviderId"]))
                    drv["ProviderId"] = apTrade.ProviderId;


            }

            return apTrade.AccountsPayableId;

        }
        */



        #region "NonStatic Update Ledger"

        public void UpdateContactLedger(ref VoucherHeader voucherHeader, ref ChartOfAccount account, ref DataRowView drv, string reference, string remarks,Session session, bool IsForce=false)
        {
            if ((!voucherHeader.IsCancelled || IsForce) && (voucherHeader.IsApproved || voucherHeader.IsValidated || voucherHeader.IsChecked || voucherHeader.IsPaid))
            {
                DocumentInfoView voucherDocInfo = DocumentInfoView.GetByDocumentId(voucherHeader.DocumentId);
                decimal debitcredit = 0;
                if (!Convert.IsDBNull(drv["Credit"]))
                {
                    debitcredit += Convert.ToDecimal(drv["Credit"]);
                }
                if (!Convert.IsDBNull(drv["Debit"]))
                {
                    debitcredit += Convert.ToDecimal(drv["Debit"]);
                }

                if (debitcredit > 0)
                {
                    bool IsEdit = false;
                    var contact = new Contact(session);
                    contact = contact.Load(Convert.ToInt32(drv["ContactId"]));
                    var lastEntry = new ContactLedger(session);
                    //int subCount = ContactSubsidiaryAccount.CountContactSubsidiaryAccountByContactId(contact.ContactId, account.AccountId);
                    ContactSubsidiaryAccount ContactSubAccount = null;
                    //if (subCount >= 1)
                    //{
                    ContactSubAccount = ContactSubsidiaryAccount.GetByContactIdAndAccountId(contact.ContactId, account.AccountId, session: session);
                    if (ContactSubAccount.ContactLedgerId > 0)
                    {
                        lastEntry = lastEntry.Load(Convert.ToInt32(ContactSubAccount.ContactLedgerId));
                    }
                    //else
                    //{
                    //    if (contact.LastContactLedgerId > 0)
                    //    {
                    //        lastEntry = lastEntry.Load(Convert.ToInt32(contact.LastContactLedgerId));
                    //    }
                    //}
                    //}
                    //else
                    //{
                    //    if (contact.LastContactLedgerId > 0)
                    //    {
                    //        lastEntry = lastEntry.Load(Convert.ToInt32(contact.LastContactLedgerId));
                    //    }
                    //}

                    ContactLedger ContactLedger = null;

                    if (!Convert.IsDBNull(drv["VoucherDetailId"]))
                    {
                        ContactLedger = ContactLedger.GetByVoucherDetailId(Convert.ToInt32(drv["VoucherDetailId"]));
                        if (ContactLedger != null)
                        {
                            IsEdit = true;
                            lastEntry = ContactLedger.GetByContactLedgerId(ContactLedger.LastContactLedgerId, session);
                        }
                    }

                    if (ContactLedger == null)
                    {
                        ContactLedger = new ContactLedger(session);
                        ContactLedger.VoucherDetailId = Convert.ToInt32(drv["VoucherDetailId"]);
                    }

                    if (!Convert.IsDBNull(drv["NewVoucherDetailId"]))
                    {
                        ContactLedger.VoucherDetailId = Convert.ToInt32(drv["NewVoucherDetailId"]);
                    }

                    ContactLedger.AccountId = account.AccountId;
                    ContactLedger.ContactId = Convert.ToInt32(drv["ContactId"]);
                    ContactLedger.TransactionDate = voucherHeader.TransactionDate;
                    ContactLedger.DocumentId = voucherHeader.DocumentId;
                    ContactLedger.DocReference = reference;


                    if (remarks != null)
                        //if (remarks.Length > 50)
                        //    ContactLedger.Remarks = remarks.Substring(0, 50);
                        //else
                            ContactLedger.Remarks = remarks;

                    if (!Convert.IsDBNull(drv["Remarks"]))
                        if (Convert.ToString(drv["Remarks"]) != "")
                            ContactLedger.Remarks = voucherDocInfo.DocNo + " - " + (ContactLedger.Remarks.Trim().Contains(Convert.ToString(drv["Remarks"])) ? ContactLedger.Remarks.Trim() : Convert.ToString(drv["Remarks"]));

                    if (lastEntry != null)
                    {
                        ContactLedger.PreviousBalance = lastEntry.CurrentBalance;
                    }
                    if (!Convert.IsDBNull(drv["Credit"]))
                    {
                        if (Convert.ToDecimal(drv["Credit"]) > 0)
                        {
                            //decimal difference = 0;
                            //if (!Convert.IsDBNull(drv["VoucherDetailId"]))
                            //{
                            //    if (!Convert.IsDBNull(drv["PreviousCredit"]))
                            //        difference = Convert.ToDecimal(drv["Credit"]) - Convert.ToDecimal(drv["PreviousCredit"]);
                            //    else
                            //        difference = Convert.ToDecimal(drv["Credit"]);
                            //    if (difference < 0)
                            //        contactLedger.Debit = Math.Abs(difference);
                            //    else
                            //        contactLedger.Credit = Convert.ToDecimal(difference);
                            //}
                            //else
                            ContactLedger.Credit = Convert.ToDecimal(drv["Credit"]);

                            if (account.AccountFamilyName == "LIABILITY")
                            {
                                ContactLedger.CurrentBalance = ContactLedger.PreviousBalance + ContactLedger.Credit - ContactLedger.Debit;
                            }
                            else
                            {
                                ContactLedger.CurrentBalance = ContactLedger.PreviousBalance - ContactLedger.Credit + ContactLedger.Debit;
                            }
                        }
                    }
                    if (!Convert.IsDBNull(drv["Debit"]))
                    {
                        if (Convert.ToDecimal(drv["Debit"]) > 0)
                        {
                            //decimal difference = 0;
                            //if (!Convert.IsDBNull(drv["VoucherDetailId"]))
                            //{
                            //    if (!Convert.IsDBNull(drv["PreviousDebit"]))
                            //        difference = Convert.ToDecimal(drv["Debit"]) - Convert.ToDecimal(drv["PreviousDebit"]);
                            //    else
                            //        difference = Convert.ToDecimal(drv["Debit"]);
                            //    if (difference < 0)
                            //        contactLedger.Credit = Math.Abs(difference);
                            //    else
                            //        contactLedger.Debit = Convert.ToDecimal(difference);
                            //}
                            //else
                            ContactLedger.Debit = Convert.ToDecimal(drv["Debit"]);
                            if (account.AccountFamilyName == "LIABILITY")
                            {
                                ContactLedger.CurrentBalance = ContactLedger.PreviousBalance - ContactLedger.Debit + ContactLedger.Credit;
                            }
                            else
                            {
                                ContactLedger.CurrentBalance = ContactLedger.PreviousBalance + ContactLedger.Debit - ContactLedger.Credit;
                            }
                        }
                    }
                    ContactLedger.Posted = DateTime.Now;
                    ContactLedger.PostedBy = person.PersonnelId;
                    ContactLedger.HostBranchId = Enterprise.Controls.Globals.DefaultBranch.BranchId;
                    if (lastEntry != null)
                        ContactLedger.LastContactLedgerId = lastEntry.ContactLedgerId;
                    ContactLedger.Save();
                    ContactLedger.Reload();

                    if (IsEdit)
                        ContactLedger.UpdateContactLedgerBalance(ContactLedger);

                    contact.LastContactLedgerId = ContactLedger.ContactLedgerId;
                    contact.Save();
                    contact.Reload();

                    if (ContactLedger.VoucherDetailId != null)
                    {
                        VoucherDetail vDetail = VoucherDetail.GetByVoucherDetailId((int)ContactLedger.VoucherDetailId);
                        vDetail.LedgerId = ContactLedger.ContactLedgerId;
                        vDetail.Save();
                        vDetail.Reload();
                    }

                    if (ContactSubAccount != null)
                    {
                        if (IsEdit)
                            ContactSubAccount.Reload();
                        ContactSubAccount.ContactLedgerId = ContactLedger.ContactLedgerId;
                        ContactSubAccount.Save();
                        ContactSubAccount.Reload();
                    }
                    ContactSubAccount = null;

                    contact = null;
                    ContactLedger = null;
                }
                else
                {
                    if (!Convert.IsDBNull(drv["VoucherDetailId"]))
                    {
                        bool IsModified = false;
                        var contactLedger = ContactLedger.GetByVoucherDetailId(Convert.ToInt32(drv["VoucherDetailId"]), session: session);
                        if (contactLedger.TransactionDate.Date != voucherHeader.TransactionDate.Date)
                        {
                            IsModified = true;
                            contactLedger.TransactionDate = voucherHeader.TransactionDate;
                        }
                        if (contactLedger.DocReference != voucherHeader.DocReference)
                        {
                            IsModified = true;
                            contactLedger.DocReference = voucherHeader.DocReference;
                        }
                        if (contactLedger.Remarks != remarks)
                        {
                            IsModified = true;
                            contactLedger.Remarks = remarks;
                        }
                        if (contactLedger.AccountId != account.AccountId)
                        {
                            IsModified = true;
                            contactLedger.AccountId = account.AccountId;
                        }

                        if (IsModified)
                        {
                            contactLedger.Save();
                            contactLedger.Reload();
                        }

                        contactLedger = null;
                    }
                }
            }
        }

        public void UpdatePersonnelLedger(ref VoucherHeader voucherHeader, ref ChartOfAccount account, ref DataRowView drv, string reference, string remarks, Session session, bool IsForce=false)
        {
            if ((!voucherHeader.IsCancelled  || IsForce ) && (voucherHeader.IsApproved || voucherHeader.IsValidated || voucherHeader.IsChecked || voucherHeader.IsPaid))
            {
                DocumentInfoView voucherDocInfo = DocumentInfoView.GetByDocumentId(voucherHeader.DocumentId);
                bool IsEdit = false;
                decimal debitcredit = 0;
                if (!Convert.IsDBNull(drv["Credit"]))
                {
                    debitcredit += Convert.ToDecimal(drv["Credit"]);
                }
                if (!Convert.IsDBNull(drv["Debit"]))
                {
                    debitcredit += Convert.ToDecimal(drv["Debit"]);
                }

                if (debitcredit > 0)
                {
                    var personnel = new Personnel();
                    personnel = personnel.Load(Convert.ToInt32(drv["PersonnelId"]));

                    var lastEntry = new PersonnelLedger();

                    //    int subCount = PersonnelSubsidiaryAccount.CountPersonnelSubsidiaryAccountByPersonnelId(personnel.PersonnelId,account.AccountId);

                    PersonnelSubsidiaryAccount PersonnelSubAccount = null;

                    //if (subCount >= 1)
                    //{
                    PersonnelSubAccount = PersonnelSubsidiaryAccount.GetPersonnelSubsidiaryAccountByPersonnelIdIdAndAccountId(personnel, account.AccountId);
                    if (PersonnelSubAccount.PersonnelLedgerId > 0)
                    {
                        lastEntry = lastEntry.Load(Convert.ToInt32(PersonnelSubAccount.PersonnelLedgerId));
                    }
                    //else
                    //{
                    //    if (personnel.LastPersonnelLedgerId > 0)
                    //    {
                    //        lastEntry = lastEntry.Load(Convert.ToInt32(personnel.LastPersonnelLedgerId));
                    //    }
                    //}
                    //}
                    //else
                    //{
                    //    if (personnel.LastPersonnelLedgerId > 0)
                    //    {
                    //        lastEntry = lastEntry.Load(Convert.ToInt32(personnel.LastPersonnelLedgerId));
                    //    }
                    //}
                    //PersonnelSubsidiaryAccount PersonnelSubAccount = PersonnelSubsidiaryAccount.GetPersonnelSubsidiaryAccountByPersonnelIdIdAndAccountId(personnel.PersonnelId, account.AccountId);
                    //if (PersonnelSubAccount.PersonnelLedgerId > 0)
                    //{
                    //    lastEntry = lastEntry.Load(Convert.ToInt32(PersonnelSubAccount.PersonnelLedgerId));
                    //}
                    //else
                    //{
                    //    if (personnel.LastPersonnelLedgerId > 0)
                    //    {
                    //        lastEntry = lastEntry.Load(Convert.ToInt32(personnel.LastPersonnelLedgerId));
                    //    }
                    //}

                    PersonnelLedger PersonnelLedger = null;

                    if (!Convert.IsDBNull(drv["VoucherDetailId"]))
                    {
                        PersonnelLedger = PersonnelLedger.GetByVoucherDetailId(Convert.ToInt32(drv["VoucherDetailId"]));
                        if (PersonnelLedger != null)
                        {
                            IsEdit = true;
                            lastEntry = PersonnelLedger.GetByPersonnelLedgerId(PersonnelLedger.LastPersonnelLedgerId, session);
                        }
                    }

                    if (PersonnelLedger == null)
                    {
                        PersonnelLedger = new PersonnelLedger(session);
                        PersonnelLedger.VoucherDetailId = Convert.ToInt32(drv["VoucherDetailId"]);
                    }

                    if (!Convert.IsDBNull(drv["NewVoucherDetailId"]))
                    {
                        PersonnelLedger.VoucherDetailId = Convert.ToInt32(drv["NewVoucherDetailId"]);
                    }

                    PersonnelLedger.AccountId = account.AccountId;
                    PersonnelLedger.PersonnelId = Convert.ToInt32(drv["PersonnelId"]);
                    PersonnelLedger.TransactionDate = voucherHeader.TransactionDate;
                    PersonnelLedger.DocumentId = voucherHeader.DocumentId;
                    PersonnelLedger.DocReference = reference;

                    if (remarks != null)
                        //if (remarks.Length > 50)
                        //    PersonnelLedger.Remarks = voucherDocInfo.DocNo + "/" + remarks.Substring(0, 50);
                        //else
                            PersonnelLedger.Remarks = voucherDocInfo.DocNo + "/" + remarks;

                    if (!Convert.IsDBNull(drv["Remarks"]))
                        if (Convert.ToString(drv["Remarks"]) != "")
                            PersonnelLedger.Remarks = voucherDocInfo.DocNo + " - " + (PersonnelLedger.Remarks.Trim().Contains(Convert.ToString(drv["Remarks"])) ? PersonnelLedger.Remarks.Trim() : Convert.ToString(drv["Remarks"]));

                    if (lastEntry != null)
                    {
                        PersonnelLedger.PreviousBalance = lastEntry.CurrentBalance;
                    }
                    if (!Convert.IsDBNull(drv["Credit"]))
                    {
                        if (Convert.ToDecimal(drv["Credit"]) > 0)
                        {
                            //decimal difference = 0;
                            //if (!Convert.IsDBNull(drv["VoucherDetailId"]))
                            //{
                            //    if (!Convert.IsDBNull(drv["PreviousCredit"]))
                            //        difference = Convert.ToDecimal(drv["Credit"]) - Convert.ToDecimal(drv["PreviousCredit"]);
                            //    else
                            //        difference = Convert.ToDecimal(drv["Credit"]);
                            //    if (difference < 0)
                            //        personnelLedger.Debit = Math.Abs(difference);
                            //    else
                            //        personnelLedger.Credit = Convert.ToDecimal(difference);
                            //}
                            //else
                            //    personnelLedger.Credit = Convert.ToDecimal(drv["Credit"]);

                            if (account.AccountFamilyName == "LIABILITY")
                            {
                                PersonnelLedger.CurrentBalance = PersonnelLedger.PreviousBalance + PersonnelLedger.Credit - PersonnelLedger.Debit;
                            }
                            else
                            {
                                PersonnelLedger.CurrentBalance = PersonnelLedger.PreviousBalance - PersonnelLedger.Credit + PersonnelLedger.Debit;
                            }
                        }
                    }
                    if (!Convert.IsDBNull(drv["Debit"]))
                    {
                        if (Convert.ToDecimal(drv["Debit"]) > 0)
                        {
                            //decimal difference = 0;
                            //if (!Convert.IsDBNull(drv["VoucherDetailId"]))
                            //{
                            //    if (!Convert.IsDBNull(drv["PreviousDebit"]))
                            //        difference = Convert.ToDecimal(drv["Debit"]) - Convert.ToDecimal(drv["PreviousDebit"]);
                            //    else
                            //        difference = Convert.ToDecimal(drv["Debit"]);
                            //    if (difference < 0)
                            //        personnelLedger.Credit = Math.Abs(difference);
                            //    else
                            //        personnelLedger.Debit = Convert.ToDecimal(difference);
                            //}
                            //else
                            PersonnelLedger.Debit = Convert.ToDecimal(drv["Debit"]);
                            if (account.AccountFamilyName == "LIABILITY")
                            {
                                PersonnelLedger.CurrentBalance = PersonnelLedger.PreviousBalance - PersonnelLedger.Debit + PersonnelLedger.Credit;
                            }
                            else
                            {
                                PersonnelLedger.CurrentBalance = PersonnelLedger.PreviousBalance + PersonnelLedger.Debit - PersonnelLedger.Credit;
                            }
                        }
                    }
                    PersonnelLedger.Posted = DateTime.Now;
                    PersonnelLedger.PostedBy = person.PersonnelId;
                    if (lastEntry != null)
                        PersonnelLedger.LastPersonnelLedgerId = lastEntry.PersonnelLedgerId;
                    PersonnelLedger.HostBranchId = Enterprise.Controls.Globals.DefaultBranch.BranchId;
                    PersonnelLedger.Save();
                    PersonnelLedger.Reload();

                    if (IsEdit)
                        PersonnelLedger.UpdatePersonnelLedgerBalance(PersonnelLedger);

                    personnel.LastPersonnelLedgerId = PersonnelLedger.PersonnelLedgerId;
                    personnel.Save();
                    personnel.Reload();

                    if (PersonnelLedger.VoucherDetailId != null)
                    {
                        VoucherDetail vDetail = VoucherDetail.GetByVoucherDetailId((int)PersonnelLedger.VoucherDetailId);
                        vDetail.LedgerId = PersonnelLedger.PersonnelLedgerId;
                        vDetail.Save();
                        vDetail.Reload();
                    }


                    if (PersonnelSubAccount != null)
                    {
                        if (IsEdit)
                            PersonnelSubAccount.Reload();
                        PersonnelSubAccount.PersonnelLedgerId = PersonnelLedger.PersonnelLedgerId;
                        PersonnelSubAccount.Save();
                        PersonnelSubAccount.Reload();
                    }

                    PersonnelSubAccount = null;
                    personnel = null;
                    PersonnelLedger = null;
                }
                else
                {
                    if (!Convert.IsDBNull(drv["VoucherDetailId"]))
                    {
                        bool IsModified = false;
                        var personnelLedger = PersonnelLedger.GetByVoucherDetailId(Convert.ToInt32(drv["VoucherDetailId"]));
                        if (personnelLedger.TransactionDate.Date != voucherHeader.TransactionDate.Date)
                        {
                            IsModified = true;
                            personnelLedger.TransactionDate = voucherHeader.TransactionDate;
                        }
                        if (personnelLedger.DocReference != voucherHeader.DocReference)
                        {
                            IsModified = true;
                            personnelLedger.DocReference = voucherHeader.DocReference;
                        }
                        if (personnelLedger.Remarks != remarks)
                        {
                            IsModified = true;
                            personnelLedger.Remarks = remarks;
                        }
                        if (personnelLedger.AccountId != account.AccountId)
                        {
                            IsModified = true;
                            personnelLedger.AccountId = account.AccountId;
                        }

                        if (IsModified)
                        {
                            personnelLedger.Save();
                            personnelLedger.Reload();
                        }

                        personnelLedger = null;
                    }
                }
            }
        }

        public void UpdateCustomerLedger(ref VoucherHeader voucherHeader, ref ChartOfAccount account, ref DataRowView drv, string reference, string remarks,Session session, bool IsForce=false)
        {
            if ((!voucherHeader.IsCancelled || IsForce) && (voucherHeader.IsApproved || voucherHeader.IsValidated || voucherHeader.IsChecked || voucherHeader.IsPaid))
            {
                DocumentInfoView voucherDocInfo = DocumentInfoView.GetByDocumentId(voucherHeader.DocumentId);

                decimal debitDifference = 0;
                decimal creditDifference = 0;

                if (!Convert.IsDBNull(drv["Debit"]))
                {

                    debitDifference = Convert.ToDecimal(drv["Debit"]);

                    if (!Convert.IsDBNull(drv["VoucherDetailId"]))
                        if (!Convert.IsDBNull(drv["PreviousDebit"]))
                            debitDifference = Convert.ToDecimal(drv["Debit"]) - Convert.ToDecimal(drv["PreviousDebit"]);

                }

                if (!Convert.IsDBNull(drv["Credit"]))
                {
                    creditDifference = Convert.ToDecimal(drv["Credit"]);

                    if (!Convert.IsDBNull(drv["VoucherDetailId"]))
                        if (!Convert.IsDBNull(drv["PreviousCredit"]))
                            creditDifference = Convert.ToDecimal(drv["Credit"]) - Convert.ToDecimal(drv["PreviousCredit"]);
                }


                if (debitDifference + creditDifference > 0)
                {
                    bool IsEdit = false;
                    var customer = new Customer();
                    customer = customer.Load(Convert.ToInt32(drv["CustomerId"]));
                    var lastEntry = new CustomerLedger();
                    // int subCount = CustomerSubsidiaryAccount.CountCustomerSubsidiaryAccountByCustomerId(customer.CustomerId,account.AccountId);
                    CustomerSubsidiaryAccount CustomerSubAccount = null;

                    CustomerSubAccount = CustomerSubsidiaryAccount.GetByCustomerIdAndAccountId(customer.CustomerId, account.AccountId);

                    if (CustomerSubAccount.CustomerLedgerId > 0)
                    {
                        lastEntry = lastEntry.Load(Convert.ToInt32(CustomerSubAccount.CustomerLedgerId));
                    }

                    CustomerLedger CustomerLedger = null;

                    if (!Convert.IsDBNull(drv["VoucherDetailId"]))
                    {
                        CustomerLedger = CustomerLedger.GetByVoucherDetailId(Convert.ToInt32(drv["VoucherDetailId"]));
                        if (CustomerLedger != null)
                        {
                            IsEdit = true;
                            lastEntry = CustomerLedger.GetByCustomerLedgerId(CustomerLedger.LastCustomerLedgerId, session);
                        }
                    }

                    if (CustomerLedger == null)
                    {
                        CustomerLedger = new CustomerLedger(session);
                        if (!Convert.IsDBNull(drv["VoucherDetailId"]))
                            CustomerLedger.VoucherDetailId = Convert.ToInt32(drv["VoucherDetailId"]);
                    }

                    if (!Convert.IsDBNull(drv["NewVoucherDetailId"]))
                    {
                        CustomerLedger.VoucherDetailId = Convert.ToInt32(drv["NewVoucherDetailId"]);
                    }

                    CustomerLedger.AccountId = account.AccountId;

                    CustomerLedger.CustomerId = Convert.ToInt32(drv["CustomerId"]);
                    CustomerLedger.TransactionDate = voucherHeader.TransactionDate;
                    CustomerLedger.DocumentId = voucherHeader.DocumentId;
                    CustomerLedger.DocReference = reference;

                    if (remarks != null)
                        //if (remarks.Length > 50)
                        //    CustomerLedger.Remarks = remarks.Substring(0, 50);
                        //else
                            CustomerLedger.Remarks = remarks;

                    if (!Convert.IsDBNull(drv["Remarks"]))
                        CustomerLedger.Remarks = voucherDocInfo.DocNo + " - " + (CustomerLedger.Remarks.Trim().Contains(Convert.ToString(drv["Remarks"])) ? CustomerLedger.Remarks.Trim() : Convert.ToString(drv["Remarks"]));

                    if (lastEntry != null)
                    {
                        CustomerLedger.PreviousBalance = lastEntry.CurrentBalance;
                    }

                    if (!Convert.IsDBNull(drv["Credit"]))
                    {
                        if (Convert.ToDecimal(drv["Credit"]) > 0)
                        {
                            //decimal difference = 0;
                            //if (!Convert.IsDBNull(drv["VoucherDetailId"]))
                            //{
                            //    if (!Convert.IsDBNull(drv["PreviousCredit"]))
                            //        difference = Convert.ToDecimal(drv["Credit"]) - Convert.ToDecimal(drv["PreviousCredit"]);
                            //    else
                            //        difference = Convert.ToDecimal(drv["Credit"]);
                            //    if (difference < 0)
                            //        customerLedger.Debit = Math.Abs(difference);
                            //    else
                            //        customerLedger.Credit = Convert.ToDecimal(difference);
                            //}
                            //else
                            CustomerLedger.Credit = Convert.ToDecimal(drv["Credit"]);

                            if (account.AccountFamilyName == "LIABILITY")
                            {
                                CustomerLedger.CurrentBalance = CustomerLedger.PreviousBalance + CustomerLedger.Credit - CustomerLedger.Debit;
                            }
                            else
                            {
                                CustomerLedger.CurrentBalance = CustomerLedger.PreviousBalance - CustomerLedger.Credit + CustomerLedger.Debit;
                            }
                        }
                    }
                    if (!Convert.IsDBNull(drv["Debit"]))
                    {
                        if (Convert.ToDecimal(drv["Debit"]) > 0)
                        {
                            //decimal difference = 0;
                            //if (!Convert.IsDBNull(drv["VoucherDetailId"]))
                            //{
                            //    if (!Convert.IsDBNull(drv["PreviousDebit"]))
                            //        difference = Convert.ToDecimal(drv["Debit"]) - Convert.ToDecimal(drv["PreviousDebit"]);
                            //    else
                            //        difference = Convert.ToDecimal(drv["Debit"]);
                            //    if (difference < 0)
                            //        customerLedger.Credit = Math.Abs(difference);
                            //    else
                            //        customerLedger.Debit = Convert.ToDecimal(difference);
                            //}
                            //else
                            CustomerLedger.Debit = Convert.ToDecimal(drv["Debit"]);
                            if (account.AccountFamilyName == "LIABILITY")
                            {
                                CustomerLedger.CurrentBalance = CustomerLedger.PreviousBalance - CustomerLedger.Debit + CustomerLedger.Credit;
                            }
                            else
                            {
                                CustomerLedger.CurrentBalance = CustomerLedger.PreviousBalance + CustomerLedger.Debit - CustomerLedger.Credit;
                            }
                        }
                    }
                    CustomerLedger.Posted = DateTime.Now;
                    CustomerLedger.PostedBy = Globals.LoggedPersonnel.PersonnelId;
                    if (lastEntry != null)
                        CustomerLedger.LastCustomerLedgerId = lastEntry.CustomerLedgerId;
                    CustomerLedger.HostBranchId = Enterprise.Controls.Globals.DefaultBranch.BranchId;
                    CustomerLedger.Save();
                    CustomerLedger.Reload();
                    if (IsEdit)
                        CustomerLedger.UpdateCustomerLedgerBalance(CustomerLedger, session);

                    customer.LastCustomerLedgerId = CustomerLedger.CustomerLedgerId;
                    customer.Save();
                    if (CustomerLedger.VoucherDetailId != null)
                    {
                        VoucherDetail vDetail = VoucherDetail.GetByVoucherDetailId((int)CustomerLedger.VoucherDetailId);
                        vDetail.LedgerId = CustomerLedger.CustomerLedgerId;
                        vDetail.Save();
                        vDetail.Reload();
                    }
                    if (CustomerSubAccount != null)
                    {
                        if (IsEdit)
                            CustomerSubAccount.Reload();

                        CustomerSubAccount.CustomerLedgerId = CustomerLedger.CustomerLedgerId;
                        CustomerSubAccount.Save();
                        CustomerSubAccount.Reload();
                    }

                    CustomerSubAccount = null;
                    customer = null;
                    CustomerLedger = null;
                }
                else
                {
                    if (!Convert.IsDBNull(drv["VoucherDetailId"]))
                    {
                        bool IsModified = false;
                        var customerLedger = CustomerLedger.GetByVoucherDetailId(Convert.ToInt32(drv["VoucherDetailId"]));
                        if (customerLedger != null)
                        {
                            if (customerLedger.TransactionDate.Date != voucherHeader.TransactionDate.Date)
                            {
                                IsModified = true;
                                customerLedger.TransactionDate = voucherHeader.TransactionDate;
                            }
                            if (customerLedger.DocReference != voucherHeader.DocReference)
                            {
                                IsModified = true;
                                customerLedger.DocReference = voucherHeader.DocReference;
                            }
                            if (customerLedger.Remarks != remarks)
                            {
                                IsModified = true;
                                customerLedger.Remarks = remarks;
                            }
                            if (customerLedger.AccountId != account.AccountId)
                            {
                                IsModified = true;
                                customerLedger.AccountId = account.AccountId;
                            }

                            if (IsModified)
                            {
                                customerLedger.Save();
                                customerLedger.Reload();
                            }
                        }
                        customerLedger = null;
                    }
                }
            }
        }

        public void UpdateProviderLedger(ref VoucherHeader voucherHeader, ref ChartOfAccount account, ref DataRowView drv, string reference, string remarks, bool IsForce=false, Session session = null)
        {
            if ((!voucherHeader.IsCancelled || IsForce) && (voucherHeader.IsApproved || voucherHeader.IsValidated || voucherHeader.IsChecked || voucherHeader.IsPaid))
            {
                if (session == null)
                    session = new Session();

                DocumentInfoView voucherDocInfo = DocumentInfoView.GetByDocumentId(voucherHeader.DocumentId);

                decimal debitcredit = 0;
                if (!Convert.IsDBNull(drv["Credit"]))
                {
                    debitcredit += Convert.ToDecimal(drv["Credit"]);
                }
                if (!Convert.IsDBNull(drv["Debit"]))
                {
                    debitcredit += Convert.ToDecimal(drv["Debit"]);
                }

                if (debitcredit > 0)
                {
                    bool IsEdit = false;
                    var provider = new Provider(session);
                    provider = provider.Load(Convert.ToInt32(drv["ProviderId"]));

                    var lastEntry = new ProviderLedger();
                    ProviderSubsidiaryAccount ProviderSubAccount = null;
                    ProviderSubAccount = ProviderSubsidiaryAccount.GetByProviderIdAndAccountId(provider.ProviderId, account.AccountId, session);

                    if (ProviderSubAccount.ProviderLedgerId > 0)
                    {
                        lastEntry = ProviderLedger.GetByProviderLedgerId(Convert.ToInt32(ProviderSubAccount.ProviderLedgerId));
                    }

                    ProviderLedger providerLedger = null;

                    if (!Convert.IsDBNull(drv["VoucherDetailId"]) && !Convert.ToBoolean(drv["IsToBeCancelled"]))
                    {
                        providerLedger = ProviderLedger.GetByVoucherDetailId(Convert.ToInt32(drv["VoucherDetailId"]));
                        if (providerLedger != null)
                        {
                            IsEdit = true;
                            lastEntry = ProviderLedger.GetByProviderLedgerId(providerLedger.LastProviderLedgerId, session);
                        }
                    }

                    if (providerLedger == null)
                    {
                        providerLedger = new ProviderLedger();

                        if (!Convert.IsDBNull(drv["VoucherDetailId"]))
                            providerLedger.VoucherDetailId = Convert.ToInt32(drv["VoucherDetailId"]);
                    
                    }

                    if (!Convert.IsDBNull(drv["NewVoucherDetailId"]))
                    {
                        providerLedger.VoucherDetailId = Convert.ToInt32(drv["NewVoucherDetailId"]);
                    }

                    providerLedger.AccountId = account.AccountId;
                    providerLedger.ProviderId = Convert.ToInt32(drv["ProviderId"]);
                    providerLedger.TransactionDate = voucherHeader.TransactionDate;
                    providerLedger.DocumentId = voucherHeader.DocumentId;
                    providerLedger.DocReference = reference;

                    if (remarks != null)
                        //if (remarks.Length > 50)
                        //    ProviderLedger.Remarks = remarks.Substring(0, 50);
                        //else
                            providerLedger.Remarks = remarks;

                    if (!Convert.IsDBNull(drv["Remarks"]))
                        if (Convert.ToString(drv["Remarks"]) != "")
                            providerLedger.Remarks = voucherDocInfo.DocNo + " - " + (providerLedger.Remarks.Trim().Contains(Convert.ToString(drv["Remarks"])) ? providerLedger.Remarks.Trim() : Convert.ToString(drv["Remarks"]));

                    if (lastEntry != null)
                    {
                        providerLedger.PreviousBalance = lastEntry.CurrentBalance;
                    }
                    if (!Convert.IsDBNull(drv["Credit"]))
                    {
                        if (Convert.ToDecimal(drv["Credit"]) > 0)
                        {
                            //decimal difference = 0;
                            //if (!Convert.IsDBNull(drv["VoucherDetailId"]))
                            //{
                            //    if (!Convert.IsDBNull(drv["PreviousCredit"]))
                            //        difference = Convert.ToDecimal(drv["Credit"]) - Convert.ToDecimal(drv["PreviousCredit"]);
                            //    else
                            //        difference = Convert.ToDecimal(drv["Credit"]);
                            //    if (difference < 0)
                            //        providerLedger.Debit = Math.Abs(difference);
                            //    else
                            //        providerLedger.Credit = Convert.ToDecimal(difference);
                            //}
                            //else

                            if (!Convert.ToBoolean(drv["IsToBeCancelled"]))// && !Convert.ToBoolean(drv["IsCancelled"]))
                            {
                                providerLedger.Credit = Convert.ToDecimal(drv["Credit"]);
                            }
                            else if (Convert.ToBoolean(drv["IsToBeCancelled"]))// && Convert.ToBoolean(drv["IsCancelled"]))
                            {
                                providerLedger.Debit = Convert.ToDecimal(drv["Credit"]);
                            }
                           
                            if (account.AccountFamilyName == "LIABILITY")
                            {
                                providerLedger.CurrentBalance = providerLedger.PreviousBalance + providerLedger.Credit - providerLedger.Debit;
                            }
                            else
                            {
                                providerLedger.CurrentBalance = providerLedger.PreviousBalance - providerLedger.Credit + providerLedger.Debit;
                            }
                        }
                    }
     
                    if (!Convert.IsDBNull(drv["Debit"]))
                    {
                        if (Convert.ToDecimal(drv["Debit"]) > 0)
                        {
                            //decimal difference = 0;
                            //if (!Convert.IsDBNull(drv["VoucherDetailId"]))
                            //{
                            //    if (!Convert.IsDBNull(drv["PreviousDebit"]))
                            //        difference = Convert.ToDecimal(drv["Debit"]) - Convert.ToDecimal(drv["PreviousDebit"]);
                            //    else
                            //        difference = Convert.ToDecimal(drv["Debit"]);
                            //    if (difference < 0)
                            //        providerLedger.Credit = Math.Abs(difference);
                            //    else
                            //        providerLedger.Debit = Convert.ToDecimal(difference);
                            //}
                            //else
                             if (!Convert.ToBoolean(drv["IsToBeCancelled"]))// && !Convert.ToBoolean(drv["IsCancelled"]))
                            {
                                providerLedger.Debit = Convert.ToDecimal(drv["Debit"]);                               
                            }
                            else if (Convert.ToBoolean(drv["IsToBeCancelled"])) // && Convert.ToBoolean(drv["IsCancelled"]))
                            {
                                providerLedger.Credit = Convert.ToDecimal(drv["Debit"]);
                            }


                            if (account.AccountFamilyName == "LIABILITY")
                            {
                                providerLedger.CurrentBalance = providerLedger.PreviousBalance - providerLedger.Debit + providerLedger.Credit;
                            }
                            else
                            {
                                providerLedger.CurrentBalance = providerLedger.PreviousBalance + providerLedger.Debit - providerLedger.Credit;
                            }
                        }
                    }
                 
                    providerLedger.Posted = DateTime.Now;
                    providerLedger.PostedBy = Enterprise.Controls.Globals.LoggedPersonnel.PersonnelId;
                    if (lastEntry != null)
                        providerLedger.LastProviderLedgerId = lastEntry.ProviderLedgerId;
                    providerLedger.HostBranchId = Enterprise.Controls.Globals.DefaultBranch.BranchId;
                    providerLedger.Save();

                    providerLedger.Reload();
                    if (IsEdit)
                        ProviderLedger.UpdateProviderLedgerBalance(providerLedger);

                    provider.LastProviderLedgerId = providerLedger.ProviderLedgerId;
                    provider.Save();
                    provider.Reload();

                    if (providerLedger.VoucherDetailId != null)
                    {
                        VoucherDetail vDetail = VoucherDetail.GetByVoucherDetailId((int)providerLedger.VoucherDetailId);
                        vDetail.LedgerId = providerLedger.ProviderLedgerId;
                        vDetail.Save();
                        vDetail.Reload();
                    }

                    if (ProviderSubAccount != null)
                    {
                        if (IsEdit)
                            ProviderSubAccount.Reload();

                        ProviderSubAccount.ProviderLedgerId = providerLedger.ProviderLedgerId;
                        ProviderSubAccount.Save();
                        ProviderSubAccount.Reload();
                    }
                    ProviderSubAccount = null;
                    provider = null;
                    providerLedger = null;
                }
                else
                {
                    if (!Convert.IsDBNull(drv["VoucherDetailId"]))
                    {
                        bool IsModified = false;
                        var providerLedger = ProviderLedger.GetByVoucherDetailId(Convert.ToInt32(drv["VoucherDetailId"]));
                        if (providerLedger != null)
                        {
                            if (providerLedger.TransactionDate.Date != voucherHeader.TransactionDate.Date)
                            {
                                IsModified = true;
                                providerLedger.TransactionDate = voucherHeader.TransactionDate;
                            }
                            if (providerLedger.DocReference != voucherHeader.DocReference)
                            {
                                IsModified = true;
                                providerLedger.DocReference = voucherHeader.DocReference;
                            }
                            if (providerLedger.Remarks != remarks)
                            {
                                IsModified = true;
                                providerLedger.Remarks = remarks;
                            }
                            if (providerLedger.AccountId != account.AccountId)
                            {
                                IsModified = true;
                                providerLedger.AccountId = account.AccountId;
                            }

                            if (IsModified)
                            {
                                providerLedger.Save();
                                providerLedger.Reload();
                            }

                            providerLedger = null;
                        }
                    }
                }

            }

        
        }

        public void UpdateMemberLedger(ref VoucherHeader voucherHeader, ref ChartOfAccount account, ref DataRowView drv, string reference, string remarks, Session session, bool IsForce=false)
        {
            if ((!voucherHeader.IsCancelled || IsForce) && (voucherHeader.IsApproved || voucherHeader.IsValidated || voucherHeader.IsChecked || voucherHeader.IsPaid))
            {
                DocumentInfoView voucherDocInfo = DocumentInfoView.GetByDocumentId(voucherHeader.DocumentId);

                decimal debitcredit = 0;
                if (!Convert.IsDBNull(drv["Credit"]))
                {
                    debitcredit += Convert.ToDecimal(drv["Credit"]);
                }
                if (!Convert.IsDBNull(drv["Debit"]))
                {
                    debitcredit += Convert.ToDecimal(drv["Debit"]);
                }

                if (debitcredit > 0)
                {
                    bool IsEdit = false;
                    Member member = Member.GetByMemberId(Convert.ToInt32(drv["MemberId"]));

                    var lastEntry = new MemberLedger();
                    MemberSubsidiaryAccount MemberSubAccount = null;
                    MemberSubAccount = MemberSubsidiaryAccount.GetByMemberIdAndAccountId(member.MemberId, account.AccountId);

                    if (MemberSubAccount.MemberLedgerId > 0)
                    {
                        lastEntry = Types.Generated.XPO.Coop.MemberLedger.GetByMemberLedgerId(Convert.ToInt32(MemberSubAccount.MemberLedgerId));
                    }

                    MemberLedger MemberLedger = null;

                    if (!Convert.IsDBNull(drv["VoucherDetailId"]))
                    {
                        MemberLedger = MemberLedger.GetByVoucherDetailId(Convert.ToInt32(drv["VoucherDetailId"]));
                        if (MemberLedger != null)
                        {
                            IsEdit = true;
                            lastEntry = MemberLedger.GetByMemberLedgerId(MemberLedger.LastMemberLedgerId, session);
                        }
                    }

                    if (MemberLedger == null)
                    {
                        MemberLedger = new MemberLedger(session);
                        MemberLedger.VoucherDetailId = Convert.ToInt32(drv["VoucherDetailId"]);
                    }

                    if (!Convert.IsDBNull(drv["NewVoucherDetailId"]))
                    {
                        MemberLedger.VoucherDetailId = Convert.ToInt32(drv["NewVoucherDetailId"]);
                    }

                    MemberLedger.AccountId = account.AccountId;
                    MemberLedger.MemberId = Convert.ToInt32(drv["MemberId"]);
                    MemberLedger.TransactionDate = voucherHeader.TransactionDate;
                    MemberLedger.DocumentId = voucherHeader.DocumentId;
                    MemberLedger.DocReference = reference;


                    if (remarks != null)
                        //if (remarks.Length > 50)
                        //    MemberLedger.Remarks = remarks.Substring(0, 50);
                        //else
                            MemberLedger.Remarks = remarks;

                    if (!Convert.IsDBNull(drv["Remarks"]))
                        if (Convert.ToString(drv["Remarks"]) != "")
                            MemberLedger.Remarks = voucherDocInfo.DocNo + " - " + (MemberLedger.Remarks.Trim().Contains(Convert.ToString(drv["Remarks"])) ? MemberLedger.Remarks.Trim() : Convert.ToString(drv["Remarks"]));

                    if (lastEntry != null)
                    {
                        MemberLedger.PreviousBalance = lastEntry.CurrentBalance;
                    }
                    if (!Convert.IsDBNull(drv["Credit"]))
                    {
                        if (Convert.ToDecimal(drv["Credit"]) > 0)
                        {
                            //decimal difference = 0;
                            //if (!Convert.IsDBNull(drv["VoucherDetailId"]))
                            //{
                            //    if (!Convert.IsDBNull(drv["PreviousCredit"]))
                            //        difference = Convert.ToDecimal(drv["Credit"]) - Convert.ToDecimal(drv["PreviousCredit"]);
                            //    else
                            //        difference = Convert.ToDecimal(drv["Credit"]);
                            //    if (difference < 0)
                            //        memberLedger.Debit = Math.Abs(difference);
                            //    else
                            //        memberLedger.Credit = Convert.ToDecimal(difference);
                            //}
                            //else
                            MemberLedger.Credit = Convert.ToDecimal(drv["Credit"]);

                            if (account.AccountFamilyName == "LIABILITY")
                            {
                                MemberLedger.CurrentBalance = MemberLedger.PreviousBalance + MemberLedger.Credit - MemberLedger.Debit;
                            }
                            else
                            {
                                MemberLedger.CurrentBalance = MemberLedger.PreviousBalance - MemberLedger.Credit + MemberLedger.Debit;
                            }
                        }
                    }
                    if (!Convert.IsDBNull(drv["Debit"]))
                    {
                        if (Convert.ToDecimal(drv["Debit"]) > 0)
                        {
                            //decimal difference = 0;
                            //if (!Convert.IsDBNull(drv["VoucherDetailId"]))
                            //{
                            //    if (!Convert.IsDBNull(drv["PreviousDebit"]))
                            //        difference = Convert.ToDecimal(drv["Debit"]) - Convert.ToDecimal(drv["PreviousDebit"]);
                            //    else
                            //        difference = Convert.ToDecimal(drv["Debit"]);
                            //    if (difference < 0)
                            //        memberLedger.Credit = Math.Abs(difference);
                            //    else
                            //        memberLedger.Debit = Convert.ToDecimal(difference);
                            //}
                            //else
                            MemberLedger.Debit = Convert.ToDecimal(drv["Debit"]);
                            if (account.AccountFamilyName == "LIABILITY")
                            {
                                MemberLedger.CurrentBalance = MemberLedger.PreviousBalance - MemberLedger.Debit + MemberLedger.Credit;
                            }
                            else
                            {
                                MemberLedger.CurrentBalance = MemberLedger.PreviousBalance + MemberLedger.Debit - MemberLedger.Credit;
                            }
                        }
                    }
                    MemberLedger.Posted = DateTime.Now;
                    MemberLedger.PostedBy = person.PersonnelId;
                    if (lastEntry != null)
                        MemberLedger.LastMemberLedgerId = lastEntry.MemberLedgerId;
                    MemberLedger.HostBranchId = Enterprise.Controls.Globals.DefaultBranch.BranchId;
                    MemberLedger.Save();
                    MemberLedger.Reload();

                    if (IsEdit)
                        MemberLedger.UpdateMemberLedgerBalance(MemberLedger);

                    member.LastMemberLedgerId = MemberLedger.MemberLedgerId;
                    member.Save();

                    if (MemberLedger.VoucherDetailId > 0)
                    {
                        VoucherDetail vDetail = VoucherDetail.GetByVoucherDetailId((int)MemberLedger.VoucherDetailId);
                        vDetail.LedgerId = MemberLedger.MemberLedgerId;
                        vDetail.Save();
                        vDetail.Reload();
                    }

                    if (MemberSubAccount != null)
                    {
                        if (IsEdit)
                        {
                            MemberSubAccount.Reload();
                            MemberSubAccount.MemberLedgerId = MemberLedger.MemberLedgerId;
                            MemberSubAccount.Save();
                            MemberSubAccount.Reload();
                        }
                           
                    }
                    MemberSubAccount = null;
                    member = null;
                    MemberLedger = null;
                }
                else
                {
                    if (!Convert.IsDBNull(drv["VoucherDetailId"]))
                    {
                        bool IsModified = false;
                        var memberLedger = MemberLedger.GetByVoucherDetailId(Convert.ToInt32(drv["VoucherDetailId"]));
                        if (memberLedger.TransactionDate.Date != voucherHeader.TransactionDate.Date)
                        {
                            IsModified = true;
                            memberLedger.TransactionDate = voucherHeader.TransactionDate;
                        }
                        if (memberLedger.DocReference != voucherHeader.DocReference)
                        {
                            IsModified = true;
                            memberLedger.DocReference = voucherHeader.DocReference;
                        }
                        if (memberLedger.Remarks != remarks)
                        {
                            IsModified = true;
                            memberLedger.Remarks = remarks;
                        }
                        if (memberLedger.AccountId != account.AccountId)
                        {
                            IsModified = true;
                            memberLedger.AccountId = account.AccountId;
                        }

                        if (IsModified)
                        {
                            memberLedger.Save();
                            memberLedger.Reload();
                        }

                        memberLedger = null;
                    }
                }
            }
        }

        public void UpdateClientLedger(ref VoucherHeader voucherHeader, ref ChartOfAccount account, ref DataRowView drv, string reference, string remarks, Session session,bool IsForce=false)
        {
            if ((!voucherHeader.IsCancelled || IsForce) && (voucherHeader.IsApproved || voucherHeader.IsValidated || voucherHeader.IsChecked || voucherHeader.IsPaid))
            {
                DocumentInfoView voucherDocInfo = DocumentInfoView.GetByDocumentId(voucherHeader.DocumentId);

                decimal debitcredit = 0;
                if (!Convert.IsDBNull(drv["Credit"]))
                {
                    debitcredit += Convert.ToDecimal(drv["Credit"]);
                }
                if (!Convert.IsDBNull(drv["Debit"]))
                {
                    debitcredit += Convert.ToDecimal(drv["Debit"]);
                }

                if (debitcredit > 0)
                {
                    bool IsEdit = false;
                    Client client = Client.GetByClientId(Convert.ToInt32(drv["ClientId"]));

                    var lastEntry = new ClientLedger();
                    ClientSubsidiaryAccount ClientSubAccount = null;
                    ClientSubAccount = ClientSubsidiaryAccount.GetByClientIdAndAccountId(client.ClientId, account.AccountId);

                    if (ClientSubAccount.ClientLedgerId > 0)
                    {
                        lastEntry = Types.GeneratedTypes.XPO.ClientLedger.GetByClientLedgerId(Convert.ToInt32(ClientSubAccount.ClientLedgerId));
                    }

                    ClientLedger clientLedger = null;

                    if (!Convert.IsDBNull(drv["VoucherDetailId"]))
                    {
                        clientLedger = ClientLedger.GetByVoucherDetailId(Convert.ToInt32(drv["VoucherDetailId"]));
                        if (clientLedger != null)
                        {
                            IsEdit = true;
                            lastEntry = ClientLedger.GetByClientLedgerId(clientLedger.LastClientLedgerId, session);
                        }
                    }

                    if (clientLedger == null)
                    {
                        clientLedger = new ClientLedger(session);
                        clientLedger.VoucherDetailId = Convert.ToInt32(drv["VoucherDetailId"]);
                    }

                    if (!Convert.IsDBNull(drv["NewVoucherDetailId"]))
                    {
                        clientLedger.VoucherDetailId = Convert.ToInt32(drv["NewVoucherDetailId"]);
                    }

                    clientLedger.AccountId = account.AccountId;
                    clientLedger.ClientId = Convert.ToInt32(drv["ClientId"]);
                    clientLedger.TransactionDate = voucherHeader.TransactionDate;
                    clientLedger.DocumentId = voucherHeader.DocumentId;
                    clientLedger.DocReference = reference;


                    if (remarks != null)
                        //if (remarks.Length > 50)
                        //    clientLedger.Remarks = remarks.Substring(0, 50);
                        //else
                            clientLedger.Remarks = remarks;

                    if (!Convert.IsDBNull(drv["Remarks"]))
                        if (Convert.ToString(drv["Remarks"]) != "")
                            clientLedger.Remarks = voucherDocInfo.DocNo + " - " + (clientLedger.Remarks.Trim().Contains(Convert.ToString(drv["Remarks"])) ? clientLedger.Remarks.Trim() : Convert.ToString(drv["Remarks"]));

                    if (lastEntry != null)
                    {
                        clientLedger.PreviousBalance = lastEntry.CurrentBalance;
                    }
                    if (!Convert.IsDBNull(drv["Credit"]))
                    {
                        if (Convert.ToDecimal(drv["Credit"]) > 0)
                        {
                            //decimal difference = 0;
                            //if (!Convert.IsDBNull(drv["VoucherDetailId"]))
                            //{
                            //    if (!Convert.IsDBNull(drv["PreviousCredit"]))
                            //        difference = Convert.ToDecimal(drv["Credit"]) - Convert.ToDecimal(drv["PreviousCredit"]);
                            //    else
                            //        difference = Convert.ToDecimal(drv["Credit"]);
                            //    if (difference < 0)
                            //        ClientLedger.Debit = Math.Abs(difference);
                            //    else
                            //        ClientLedger.Credit = Convert.ToDecimal(difference);
                            //}
                            //else
                            clientLedger.Credit = Convert.ToDecimal(drv["Credit"]);

                            if (account.AccountFamilyName == "LIABILITY")
                            {
                                clientLedger.CurrentBalance = clientLedger.PreviousBalance + clientLedger.Credit - clientLedger.Debit;
                            }
                            else
                            {
                                clientLedger.CurrentBalance = clientLedger.PreviousBalance - clientLedger.Credit + clientLedger.Debit;
                            }
                        }
                    }
                    if (!Convert.IsDBNull(drv["Debit"]))
                    {
                        if (Convert.ToDecimal(drv["Debit"]) > 0)
                        {
                            //decimal difference = 0;
                            //if (!Convert.IsDBNull(drv["VoucherDetailId"]))
                            //{
                            //    if (!Convert.IsDBNull(drv["PreviousDebit"]))
                            //        difference = Convert.ToDecimal(drv["Debit"]) - Convert.ToDecimal(drv["PreviousDebit"]);
                            //    else
                            //        difference = Convert.ToDecimal(drv["Debit"]);
                            //    if (difference < 0)
                            //        ClientLedger.Credit = Math.Abs(difference);
                            //    else
                            //        ClientLedger.Debit = Convert.ToDecimal(difference);
                            //}
                            //else
                            clientLedger.Debit = Convert.ToDecimal(drv["Debit"]);
                            if (account.AccountFamilyName == "LIABILITY")
                            {
                                clientLedger.CurrentBalance = clientLedger.PreviousBalance - clientLedger.Debit + clientLedger.Credit;
                            }
                            else
                            {
                                clientLedger.CurrentBalance = clientLedger.PreviousBalance + clientLedger.Debit - clientLedger.Credit;
                            }
                        }
                    }
                    clientLedger.Posted = DateTime.Now;
                    clientLedger.PostedBy = person.PersonnelId;
                    if (lastEntry != null)
                        clientLedger.LastClientLedgerId = lastEntry.ClientLedgerId;
                    clientLedger.HostBranchId = Enterprise.Controls.Globals.DefaultBranch.BranchId;
                    clientLedger.Save();
                    clientLedger.Reload();

                    if (IsEdit)
                        ClientLedger.UpdateClientLedgerBalance(clientLedger, session);

                    client.LastClientLedgerId = clientLedger.ClientLedgerId;
                    client.Save();
                    client.Reload();

                    if (clientLedger.VoucherDetailId > 0)
                    {
                        VoucherDetail vDetail = VoucherDetail.GetByVoucherDetailId((int)clientLedger.VoucherDetailId);
                        vDetail.LedgerId = clientLedger.ClientLedgerId;
                        vDetail.Save();
                        vDetail.Reload();
                    }

                    if (ClientSubAccount != null)
                    {
                        if (IsEdit)
                            ClientSubAccount.Reload();
                        ClientSubAccount.ClientLedgerId = clientLedger.ClientLedgerId;
                        ClientSubAccount.Save();
                        ClientSubAccount.Reload();
                    }
                    ClientSubAccount = null;
                    client = null;
                    clientLedger = null;
                }
                else
                {
                    if (!Convert.IsDBNull(drv["VoucherDetailId"]))
                    {
                        bool IsModified = false;
                        var clientLedger = ClientLedger.GetByVoucherDetailId(Convert.ToInt32(drv["VoucherDetailId"]));
                        if (clientLedger.TransactionDate.Date != voucherHeader.TransactionDate.Date)
                        {
                            IsModified = true;
                            clientLedger.TransactionDate = voucherHeader.TransactionDate;
                        }
                        if (clientLedger.DocReference != voucherHeader.DocReference)
                        {
                            IsModified = true;
                            clientLedger.DocReference = voucherHeader.DocReference;
                        }
                        if (clientLedger.Remarks != remarks)
                        {
                            IsModified = true;
                            clientLedger.Remarks = remarks;
                        }
                        if (clientLedger.AccountId != account.AccountId)
                        {
                            IsModified = true;
                            clientLedger.AccountId = account.AccountId;
                        }

                        if (IsModified)
                        {
                            clientLedger.Save();
                            clientLedger.Reload();
                        }

                        clientLedger = null;
                    }
                }
            }
        }

        public void UpdateSubsidiaryAccountLedger(ref VoucherHeader voucherHeader, ref ChartOfAccount account, ref DataRowView drv, string reference, string remarks, Session session, bool IsForce=false)
        {
            if ((!voucherHeader.IsCancelled || IsForce) && (voucherHeader.IsApproved || voucherHeader.IsValidated || voucherHeader.IsChecked || voucherHeader.IsPaid))
            {
                DocumentInfoView voucherDocInfo = DocumentInfoView.GetByDocumentId(voucherHeader.DocumentId);

                decimal debitcredit = 0;
                if (!Convert.IsDBNull(drv["Credit"]))
                {
                    debitcredit += Convert.ToDecimal(drv["Credit"]);
                }
                if (!Convert.IsDBNull(drv["Debit"]))
                {
                    debitcredit += Convert.ToDecimal(drv["Debit"]);
                }

                if (debitcredit > 0)
                {
                    bool IsEdit = false;
                    var subAccId = Convert.ToInt32(drv["SubsidiaryAccountId"]);

                    SubsidiaryAccount subsidiaryAccount = SubsidiaryAccount.GetBySubsidiaryAccountId(subAccId, session: session);

                    var lastEntry = new SubsidiaryAccountLedger(session);
                    // SubsidiaryAccountSubsidiaryAccount SubsidiaryAccountSubAccount = null;
                    //SubsidiaryAccountSubAccount = SubsidiaryAccountSubsidiaryAccount.GetBySubsidiaryAccountIdAndAccountId(SubsidiaryAccount.SubsidiaryAccountId, account.AccountId);

                    if (subsidiaryAccount.LastSubsidiaryAccountLedgerId > 0)
                    {
                        lastEntry = Types.GeneratedTypes.XPO.SubsidiaryAccountLedger.GetBySubsidiaryAccountLedgerId(Convert.ToInt32(subsidiaryAccount.LastSubsidiaryAccountLedgerId), session: session);
                    }

                    SubsidiaryAccountLedger SubsidiaryAccountLedger = null;

                    if (!Convert.IsDBNull(drv["VoucherDetailId"]))
                    {
                        SubsidiaryAccountLedger = SubsidiaryAccountLedger.GetByVoucherDetailId(Convert.ToInt32(drv["VoucherDetailId"]));
                        if (SubsidiaryAccountLedger != null)
                        {
                            IsEdit = true;
                            lastEntry = SubsidiaryAccountLedger.GetBySubsidiaryAccountLedgerId(SubsidiaryAccountLedger.LastSubsidiaryAccountLedgerId, session);
                        }
                    }

                    if (SubsidiaryAccountLedger == null)
                    {
                        SubsidiaryAccountLedger = new SubsidiaryAccountLedger(session);
                        if (!Convert.IsDBNull(drv["VoucherDetailId"]))
                            SubsidiaryAccountLedger.VoucherDetailId = Convert.ToInt32(drv["VoucherDetailId"]);
                    }

                    if (!Convert.IsDBNull(drv["NewVoucherDetailId"]))
                    {
                        SubsidiaryAccountLedger.VoucherDetailId = Convert.ToInt32(drv["NewVoucherDetailId"]);
                    }
                    SubsidiaryAccountLedger.AccountId = account.AccountId;
                    SubsidiaryAccountLedger.SubsidiaryAccountId = Convert.ToInt32(drv["SubsidiaryAccountId"]);
                    SubsidiaryAccountLedger.TransactionDate = voucherHeader.TransactionDate;
                    SubsidiaryAccountLedger.DocumentId = voucherHeader.DocumentId;
                    SubsidiaryAccountLedger.DocReference = reference;


                    if (remarks != null)
                        //if (remarks.Length > 50)
                        //    SubsidiaryAccountLedger.Remarks = remarks.Substring(0, 50);
                        //else
                            SubsidiaryAccountLedger.Remarks = remarks;

                    if (!Convert.IsDBNull(drv["Remarks"]))
                        if (Convert.ToString(drv["Remarks"]) != "")
                        {
                            if (voucherDocInfo.DocNo != null)
                                if (!SubsidiaryAccountLedger.Remarks.Contains(voucherDocInfo.DocNo))
                                    SubsidiaryAccountLedger.Remarks = voucherDocInfo.DocNo + " - " + (SubsidiaryAccountLedger.Remarks.Trim().Contains(Convert.ToString(drv["Remarks"])) ? SubsidiaryAccountLedger.Remarks.Trim() : Convert.ToString(drv["Remarks"]));
                        }

                    if (lastEntry != null)
                    {
                        SubsidiaryAccountLedger.PreviousBalance = lastEntry.CurrentBalance;
                    }
                    if (!Convert.IsDBNull(drv["Credit"]))
                    {
                        if (Convert.ToDecimal(drv["Credit"]) > 0)
                        {
                            //decimal difference = 0;
                            //if (!Convert.IsDBNull(drv["VoucherDetailId"]))
                            //{
                            //    if (!Convert.IsDBNull(drv["PreviousCredit"]))
                            //        difference = Convert.ToDecimal(drv["Credit"]) - Convert.ToDecimal(drv["PreviousCredit"]);
                            //    else
                            //        difference = Convert.ToDecimal(drv["Credit"]);
                            //    if (difference < 0)
                            //        subsidiaryAccountLedger.Debit = Math.Abs(difference);
                            //    else
                            //        subsidiaryAccountLedger.Credit = Convert.ToDecimal(difference);
                            //}
                            //else
                            SubsidiaryAccountLedger.Credit = Convert.ToDecimal(drv["Credit"]);

                            if (account.AccountFamilyName == "LIABILITY")
                            {
                                SubsidiaryAccountLedger.CurrentBalance = SubsidiaryAccountLedger.PreviousBalance + SubsidiaryAccountLedger.Credit - SubsidiaryAccountLedger.Debit;
                            }
                            else
                            {
                                SubsidiaryAccountLedger.CurrentBalance = SubsidiaryAccountLedger.PreviousBalance - SubsidiaryAccountLedger.Credit + SubsidiaryAccountLedger.Debit;
                            }
                        }
                    }
                    if (!Convert.IsDBNull(drv["Debit"]))
                    {
                        if (Convert.ToDecimal(drv["Debit"]) > 0)
                        {
                            //decimal difference = 0;
                            //if (!Convert.IsDBNull(drv["VoucherDetailId"]))
                            //{
                            //    if (!Convert.IsDBNull(drv["PreviousDebit"]))
                            //        difference = Convert.ToDecimal(drv["Debit"]) - Convert.ToDecimal(drv["PreviousDebit"]);
                            //    else
                            //        difference = Convert.ToDecimal(drv["Debit"]);
                            //    if (difference < 0)
                            //        subsidiaryAccountLedger.Credit = Math.Abs(difference);
                            //    else
                            //        subsidiaryAccountLedger.Debit = Convert.ToDecimal(difference);
                            //}
                            //else
                            SubsidiaryAccountLedger.Debit = Convert.ToDecimal(drv["Debit"]);
                            if (account.AccountFamilyName == "LIABILITY")
                            {
                                SubsidiaryAccountLedger.CurrentBalance = SubsidiaryAccountLedger.PreviousBalance - SubsidiaryAccountLedger.Debit + SubsidiaryAccountLedger.Credit;
                            }
                            else
                            {
                                SubsidiaryAccountLedger.CurrentBalance = SubsidiaryAccountLedger.PreviousBalance + SubsidiaryAccountLedger.Debit - SubsidiaryAccountLedger.Credit;
                            }
                        }
                    }

                    SubsidiaryAccountLedger.Posted = DateTime.Now;
                    SubsidiaryAccountLedger.PostedBy = Enterprise.Controls.Globals.LoggedPersonnel.PersonnelId;
                    if (lastEntry != null)
                        SubsidiaryAccountLedger.LastSubsidiaryAccountLedgerId = lastEntry.SubsidiaryAccountLedgerId;

                    SubsidiaryAccountLedger.HostBranchId = Enterprise.Controls.Globals.DefaultBranch.BranchId;
                    SubsidiaryAccountLedger.Save();
                    SubsidiaryAccountLedger.Reload();
                    if (IsEdit)
                        SubsidiaryAccountLedger.UpdateSubsidiaryAccountLedgerBalance(SubsidiaryAccountLedger, session);

                    if (SubsidiaryAccountLedger.VoucherDetailId != null)
                    {
                        VoucherDetail vDetail = VoucherDetail.GetByVoucherDetailId((int)SubsidiaryAccountLedger.VoucherDetailId);
                        vDetail.LedgerId = SubsidiaryAccountLedger.SubsidiaryAccountLedgerId;
                        vDetail.Save();
                        vDetail.Reload();
                    }

                    subsidiaryAccount.Reload();
                    if (account.AccountFamilyName == "LIABILITY")
                    {
                        subsidiaryAccount.CreditBalance = SubsidiaryAccountLedger.CurrentBalance;
                    }
                    else
                    {
                        subsidiaryAccount.DebitBalance = SubsidiaryAccountLedger.CurrentBalance;
                    }

                    subsidiaryAccount.LastSubsidiaryAccountLedgerId = SubsidiaryAccountLedger.SubsidiaryAccountLedgerId;
                    subsidiaryAccount.Save();
                    subsidiaryAccount.Reload();


                    //SubsidiaryAccountSubAccount = null;
                    subsidiaryAccount = null;
                    SubsidiaryAccountLedger = null;
                }
                else
                {
                    if (!Convert.IsDBNull(drv["VoucherDetailId"]))
                    {
                        bool IsModified = false;
                        var subsidiaryAccountLedger = SubsidiaryAccountLedger.GetByVoucherDetailId(Convert.ToInt32(drv["VoucherDetailId"]), session: session);
                        if (subsidiaryAccountLedger.TransactionDate.Date != voucherHeader.TransactionDate.Date)
                        {
                            IsModified = true;
                            subsidiaryAccountLedger.TransactionDate = voucherHeader.TransactionDate;
                        }
                        if (subsidiaryAccountLedger.DocReference != voucherHeader.DocReference)
                        {
                            IsModified = true;
                            subsidiaryAccountLedger.DocReference = voucherHeader.DocReference;
                        }
                        if (subsidiaryAccountLedger.Remarks != remarks)
                        {
                            IsModified = true;
                            subsidiaryAccountLedger.Remarks = remarks;
                        }
                        if (subsidiaryAccountLedger.AccountId != account.AccountId)
                        {
                            IsModified = true;
                            subsidiaryAccountLedger.AccountId = account.AccountId;
                        }

                        if (IsModified)
                        {
                            subsidiaryAccountLedger.Save();
                            subsidiaryAccountLedger.Reload();
                        }

                        subsidiaryAccountLedger = null;
                    }
                }
            }
        }

        public void UpdateBranchLedger(ref VoucherHeader voucherHeader, ref ChartOfAccount account, ref DataRowView drv, string reference, string remarks, Session session, bool IsForce=false)
        {
            if ((!voucherHeader.IsCancelled || IsForce) && (voucherHeader.IsApproved || voucherHeader.IsValidated || voucherHeader.IsChecked || voucherHeader.IsPaid))
            {
                DocumentInfoView voucherDocInfo = DocumentInfoView.GetByDocumentId(voucherHeader.DocumentId);

                decimal debitcredit = 0;
                if (!Convert.IsDBNull(drv["Credit"]))
                {
                    debitcredit += Convert.ToDecimal(drv["Credit"]);
                }
                if (!Convert.IsDBNull(drv["Debit"]))
                {
                    debitcredit += Convert.ToDecimal(drv["Debit"]);
                }

                if (debitcredit > 0)
                {
                    bool IsEdit = false;
                    var branch = new Branch(session);
                    branch = Branch.GetByBranchId(Convert.ToInt32(drv["BranchId"]), session: session);

                    var lastEntry = new Enterprise.Types.GeneratedTypes.XPO.BranchLedger(session);
                    Enterprise.Types.GeneratedTypes.XPO.BranchSubsidiaryAccount BranchSubAccount = null;
                    BranchSubAccount = Enterprise.Types.GeneratedTypes.XPO.BranchSubsidiaryAccount.GetBranchSubsidiaryAccountByBranchIdAndAccountId(branch.BranchId, account.AccountId, session: session);

                    if (BranchSubAccount.BranchLedgerId > 0)
                    {
                        lastEntry = Enterprise.Types.GeneratedTypes.XPO.BranchLedger.GetByBranchLedgerId(Convert.ToInt32(BranchSubAccount.BranchLedgerId), session: session);
                    }

                    BranchLedger BranchLedger = null;

                    if (!Convert.IsDBNull(drv["VoucherDetailId"]))
                    {
                        BranchLedger = BranchLedger.GetByVoucherDetailId(Convert.ToInt32(drv["VoucherDetailId"]));
                        if (BranchLedger != null)
                        {
                            IsEdit = true;
                            lastEntry = BranchLedger.GetByBranchLedgerId(BranchLedger.LastBranchLedgerId, session);
                        }
                    }

                    if (BranchLedger == null)
                    {
                        BranchLedger = new BranchLedger(session);
                        if (!Convert.IsDBNull(drv["VoucherDetailId"]))
                            BranchLedger.VoucherDetailId = Convert.ToInt32(drv["VoucherDetailId"]);
                    }

                    if (!Convert.IsDBNull(drv["NewVoucherDetailId"]))
                    {
                        BranchLedger.VoucherDetailId = Convert.ToInt32(drv["NewVoucherDetailId"]);
                    }
                    BranchLedger.AccountId = account.AccountId;
                    BranchLedger.BranchId = Convert.ToInt32(drv["BranchId"]);
                    BranchLedger.TransactionDate = voucherHeader.TransactionDate;
                    BranchLedger.DocumentId = voucherHeader.DocumentId;
                    BranchLedger.DocReference = reference;


                    if (remarks != null)
                        //if (remarks.Length > 50)
                        //    BranchLedger.Remarks = remarks.Substring(0, 50);
                        //else
                            BranchLedger.Remarks = remarks;

                    if (!Convert.IsDBNull(drv["Remarks"]))
                        if (Convert.ToString(drv["Remarks"]) != "")
                            BranchLedger.Remarks = voucherDocInfo.DocNo + " - " + (BranchLedger.Remarks.Trim().Contains(Convert.ToString(drv["Remarks"])) ? BranchLedger.Remarks.Trim() : Convert.ToString(drv["Remarks"]));

                    if (lastEntry != null)
                    {
                        BranchLedger.PreviousBalance = lastEntry.CurrentBalance;
                    }

                    if (!Convert.IsDBNull(drv["Credit"]))
                    {
                        if (Convert.ToDecimal(drv["Credit"]) > 0)
                        {
                            //decimal difference = 0;
                            //if (!Convert.IsDBNull(drv["VoucherDetailId"]))
                            //{
                            //    if (!Convert.IsDBNull(drv["PreviousCredit"]))
                            //        difference = Convert.ToDecimal(drv["Credit"]) - Convert.ToDecimal(drv["PreviousCredit"]);
                            //    else
                            //        difference = Convert.ToDecimal(drv["Credit"]);
                            //    if (difference < 0)
                            //        branchLedger.Debit = Math.Abs(difference);
                            //    else
                            //        branchLedger.Credit = Convert.ToDecimal(difference);
                            //}
                            //else
                            BranchLedger.Credit = Convert.ToDecimal(drv["Credit"]);

                            if (account.AccountFamilyName == "LIABILITY")
                            {
                                BranchLedger.CurrentBalance = BranchLedger.PreviousBalance + BranchLedger.Credit - BranchLedger.Debit;
                            }
                            else
                            {
                                BranchLedger.CurrentBalance = BranchLedger.PreviousBalance - BranchLedger.Credit + BranchLedger.Debit;
                            }
                        }
                    }
                    if (!Convert.IsDBNull(drv["Debit"]))
                    {
                        if (Convert.ToDecimal(drv["Debit"]) > 0)
                        {
                            //decimal difference = 0;
                            //if (!Convert.IsDBNull(drv["VoucherDetailId"]))
                            //{
                            //    if (!Convert.IsDBNull(drv["PreviousDebit"]))
                            //        difference = Convert.ToDecimal(drv["Debit"]) - Convert.ToDecimal(drv["PreviousDebit"]);
                            //    else
                            //        difference = Convert.ToDecimal(drv["Debit"]);
                            //    if (difference < 0)
                            //        branchLedger.Credit = Math.Abs(difference);
                            //    else
                            //        branchLedger.Debit = Convert.ToDecimal(difference);
                            //}
                            //else
                            BranchLedger.Debit = Convert.ToDecimal(drv["Debit"]);
                            if (account.AccountFamilyName == "LIABILITY")
                            {
                                BranchLedger.CurrentBalance = BranchLedger.PreviousBalance - BranchLedger.Debit + BranchLedger.Credit;
                            }
                            else
                            {
                                BranchLedger.CurrentBalance = BranchLedger.PreviousBalance + BranchLedger.Debit - BranchLedger.Credit;
                            }
                        }
                    }
                    BranchLedger.Posted = DateTime.Now;
                    BranchLedger.PostedBy = Enterprise.Controls.Globals.LoggedPersonnel.PersonnelId;
                    BranchLedger.HostBranchId = Enterprise.Controls.Globals.DefaultBranch.BranchId;
                    if (lastEntry != null)
                        BranchLedger.LastBranchLedgerId = lastEntry.BranchLedgerId;
                    BranchLedger.Save();
                    BranchLedger.Reload();
                    if (IsEdit)
                        BranchLedger.UpdateBranchLedgerBalance(BranchLedger);

                    branch.LastBranchLedgerId = BranchLedger.BranchLedgerId;
                    branch.Save();
                    branch.Reload();

                    if (BranchLedger.VoucherDetailId != null)
                    {
                        VoucherDetail vDetail = VoucherDetail.GetByVoucherDetailId((int)BranchLedger.VoucherDetailId);
                        vDetail.LedgerId = BranchLedger.BranchLedgerId;
                        vDetail.Save();
                        vDetail.Reload();
                    }
                    if (BranchSubAccount != null)
                    {
                        if (IsEdit)
                            BranchSubAccount.Reload();
                        BranchSubAccount.BranchLedgerId = BranchLedger.BranchLedgerId;
                        BranchSubAccount.Save();
                        BranchSubAccount.Reload();  
                    }
                    BranchSubAccount = null;
                    branch = null;
                    BranchLedger = null;
                }
                else
                {
                    if (!Convert.IsDBNull(drv["VoucherDetailId"]))
                    {
                        bool IsModified = false;
                        var branchLedger = BranchLedger.GetByVoucherDetailId(Convert.ToInt32(drv["VoucherDetailId"]), session: session);
                        if (branchLedger.TransactionDate.Date != voucherHeader.TransactionDate.Date)
                        {
                            IsModified = true;
                            branchLedger.TransactionDate = voucherHeader.TransactionDate;
                        }
                        if (branchLedger.DocReference != voucherHeader.DocReference)
                        {
                            IsModified = true;
                            branchLedger.DocReference = voucherHeader.DocReference;
                        }
                        if (branchLedger.Remarks != remarks)
                        {
                            IsModified = true;
                            branchLedger.Remarks = remarks;
                        }
                        if (branchLedger.AccountId != account.AccountId)
                        {
                            IsModified = true;
                            branchLedger.AccountId = account.AccountId;
                        }

                        if (IsModified)
                        {
                            branchLedger.Save();
                            branchLedger.Reload();
                        }

                        branchLedger = null;
                    }
                }

            }
        }


        public void UpdateDepartmentLedger(ref VoucherHeader voucherHeader, ref ChartOfAccount account, ref DataRowView drv, string reference, string remarks, Session session, bool IsForce = false)
        {
            if ((!voucherHeader.IsCancelled || IsForce) && (voucherHeader.IsApproved || voucherHeader.IsValidated || voucherHeader.IsChecked || voucherHeader.IsPaid))
            {
                DocumentInfoView voucherDocInfo = DocumentInfoView.GetByDocumentId(voucherHeader.DocumentId);

                decimal debitDifference = 0;
                decimal creditDifference = 0;

                if (!Convert.IsDBNull(drv["Debit"]))
                {

                    debitDifference = Convert.ToDecimal(drv["Debit"]);

                    if (!Convert.IsDBNull(drv["VoucherDetailId"]))
                        if (!Convert.IsDBNull(drv["PreviousDebit"]))
                            debitDifference = Convert.ToDecimal(drv["Debit"]) - Convert.ToDecimal(drv["PreviousDebit"]);

                }

                if (!Convert.IsDBNull(drv["Credit"]))
                {
                    creditDifference = Convert.ToDecimal(drv["Credit"]);

                    if (!Convert.IsDBNull(drv["VoucherDetailId"]))
                        if (!Convert.IsDBNull(drv["PreviousCredit"]))
                            creditDifference = Convert.ToDecimal(drv["Credit"]) - Convert.ToDecimal(drv["PreviousCredit"]);
                }


                if (debitDifference + creditDifference > 0)
                {
                    bool IsEdit = false;
                    Department department = Department.GetByDepartmentId(Convert.ToInt32(drv["DepartmentId"]),session:session);
                    var lastEntry = new DepartmentLedger();
                    // int subCount = DepartmentSubsidiaryAccount.CountDepartmentSubsidiaryAccountByDepartmentId(department.DepartmentId,account.AccountId);
                    DepartmentSubsidiaryAccount DepartmentSubAccount = null;

                    DepartmentSubAccount = DepartmentSubsidiaryAccount.GetByDepartmentIdAndAccountId(department.DepartmentId, account.AccountId);

                    if (DepartmentSubAccount.DepartmentLedgerId > 0)
                    {
                        lastEntry = lastEntry.Load(Convert.ToInt32(DepartmentSubAccount.DepartmentLedgerId));
                    }

                    DepartmentLedger DepartmentLedger = null;

                    if (!Convert.IsDBNull(drv["VoucherDetailId"]))
                    {
                        DepartmentLedger = DepartmentLedger.GetByVoucherDetailId(Convert.ToInt32(drv["VoucherDetailId"]));
                        if (DepartmentLedger != null)
                        {
                            IsEdit = true;
                            lastEntry = DepartmentLedger.GetByDepartmentLedgerId(DepartmentLedger.LastDepartmentLedgerId, session);
                        }
                    }

                    if (DepartmentLedger == null)
                    {
                        DepartmentLedger = new DepartmentLedger(session);
                        if (!Convert.IsDBNull(drv["VoucherDetailId"]))
                            DepartmentLedger.VoucherDetailId = Convert.ToInt32(drv["VoucherDetailId"]);
                    }

                    if (!Convert.IsDBNull(drv["NewVoucherDetailId"]))
                    {
                        DepartmentLedger.VoucherDetailId = Convert.ToInt32(drv["NewVoucherDetailId"]);
                    }

                    DepartmentLedger.AccountId = account.AccountId;

                    DepartmentLedger.DepartmentId = Convert.ToInt32(drv["DepartmentId"]);
                    DepartmentLedger.TransactionDate = voucherHeader.TransactionDate;
                    DepartmentLedger.DocumentId = voucherHeader.DocumentId;
                    DepartmentLedger.DocReference = reference;

                    if (remarks != null)
                        //if (remarks.Length > 50)
                        //    DepartmentLedger.Remarks = remarks.Substring(0, 50);
                        //else
                        DepartmentLedger.Remarks = remarks;

                    if (!Convert.IsDBNull(drv["Remarks"]))
                        DepartmentLedger.Remarks = voucherDocInfo.DocNo + " - " + (DepartmentLedger.Remarks.Trim().Contains(Convert.ToString(drv["Remarks"])) ? DepartmentLedger.Remarks.Trim() : Convert.ToString(drv["Remarks"]));

                    if (lastEntry != null)
                    {
                        DepartmentLedger.PreviousBalance = lastEntry.CurrentBalance;
                    }

                    if (!Convert.IsDBNull(drv["Credit"]))
                    {
                        if (Convert.ToDecimal(drv["Credit"]) > 0)
                        {
                            //decimal difference = 0;
                            //if (!Convert.IsDBNull(drv["VoucherDetailId"]))
                            //{
                            //    if (!Convert.IsDBNull(drv["PreviousCredit"]))
                            //        difference = Convert.ToDecimal(drv["Credit"]) - Convert.ToDecimal(drv["PreviousCredit"]);
                            //    else
                            //        difference = Convert.ToDecimal(drv["Credit"]);
                            //    if (difference < 0)
                            //        departmentLedger.Debit = Math.Abs(difference);
                            //    else
                            //        departmentLedger.Credit = Convert.ToDecimal(difference);
                            //}
                            //else
                            DepartmentLedger.Credit = Convert.ToDecimal(drv["Credit"]);

                            if (account.AccountFamilyName == "LIABILITY")
                            {
                                DepartmentLedger.CurrentBalance = DepartmentLedger.PreviousBalance + DepartmentLedger.Credit - DepartmentLedger.Debit;
                            }
                            else
                            {
                                DepartmentLedger.CurrentBalance = DepartmentLedger.PreviousBalance - DepartmentLedger.Credit + DepartmentLedger.Debit;
                            }
                        }
                    }
                    if (!Convert.IsDBNull(drv["Debit"]))
                    {
                        if (Convert.ToDecimal(drv["Debit"]) > 0)
                        {
                            //decimal difference = 0;
                            //if (!Convert.IsDBNull(drv["VoucherDetailId"]))
                            //{
                            //    if (!Convert.IsDBNull(drv["PreviousDebit"]))
                            //        difference = Convert.ToDecimal(drv["Debit"]) - Convert.ToDecimal(drv["PreviousDebit"]);
                            //    else
                            //        difference = Convert.ToDecimal(drv["Debit"]);
                            //    if (difference < 0)
                            //        departmentLedger.Credit = Math.Abs(difference);
                            //    else
                            //        departmentLedger.Debit = Convert.ToDecimal(difference);
                            //}
                            //else
                            DepartmentLedger.Debit = Convert.ToDecimal(drv["Debit"]);
                            if (account.AccountFamilyName == "LIABILITY")
                            {
                                DepartmentLedger.CurrentBalance = DepartmentLedger.PreviousBalance - DepartmentLedger.Debit + DepartmentLedger.Credit;
                            }
                            else
                            {
                                DepartmentLedger.CurrentBalance = DepartmentLedger.PreviousBalance + DepartmentLedger.Debit - DepartmentLedger.Credit;
                            }
                        }
                    }
                    DepartmentLedger.Posted = DateTime.Now;
                    DepartmentLedger.PostedBy = Globals.LoggedPersonnel.PersonnelId;
                    if (lastEntry != null)
                        DepartmentLedger.LastDepartmentLedgerId = lastEntry.DepartmentLedgerId;
                    DepartmentLedger.HostBranchId = Enterprise.Controls.Globals.DefaultBranch.BranchId;
                    DepartmentLedger.Save();
                    DepartmentLedger.Reload();
                    if (IsEdit)
                        DepartmentLedger.UpdateDepartmentLedgerBalance(DepartmentLedger, session);

                    department.LastDepartmentLedgerId = DepartmentLedger.DepartmentLedgerId;
                    department.Save();
                    if (DepartmentLedger.VoucherDetailId != null)
                    {
                        VoucherDetail vDetail = VoucherDetail.GetByVoucherDetailId((int)DepartmentLedger.VoucherDetailId);
                        vDetail.LedgerId = DepartmentLedger.DepartmentLedgerId;
                        vDetail.Save();
                        vDetail.Reload();
                    }
                    if (DepartmentSubAccount != null)
                    {
                        if (IsEdit)
                            DepartmentSubAccount.Reload();

                        DepartmentSubAccount.DepartmentLedgerId = DepartmentLedger.DepartmentLedgerId;
                        DepartmentSubAccount.Save();
                        DepartmentSubAccount.Reload();
                    }

                    DepartmentSubAccount = null;
                    department = null;
                    DepartmentLedger = null;
                }
                else
                {
                    if (!Convert.IsDBNull(drv["VoucherDetailId"]))
                    {
                        bool IsModified = false;
                        var departmentLedger = DepartmentLedger.GetByVoucherDetailId(Convert.ToInt32(drv["VoucherDetailId"]));
                        if (departmentLedger != null)
                        {
                            if (departmentLedger.TransactionDate.Date != voucherHeader.TransactionDate.Date)
                            {
                                IsModified = true;
                                departmentLedger.TransactionDate = voucherHeader.TransactionDate;
                            }
                            if (departmentLedger.DocReference != voucherHeader.DocReference)
                            {
                                IsModified = true;
                                departmentLedger.DocReference = voucherHeader.DocReference;
                            }
                            if (departmentLedger.Remarks != remarks)
                            {
                                IsModified = true;
                                departmentLedger.Remarks = remarks;
                            }
                            if (departmentLedger.AccountId != account.AccountId)
                            {
                                IsModified = true;
                                departmentLedger.AccountId = account.AccountId;
                            }

                            if (IsModified)
                            {
                                departmentLedger.Save();
                                departmentLedger.Reload();
                            }
                        }
                        departmentLedger = null;
                    }
                }
            }
        }


        public void UpdateDivisionLedger(ref VoucherHeader voucherHeader, ref ChartOfAccount account, ref DataRowView drv, string reference, string remarks, Session session, bool IsForce = false)
        {
            if ((!voucherHeader.IsCancelled || IsForce) && (voucherHeader.IsApproved || voucherHeader.IsValidated || voucherHeader.IsChecked || voucherHeader.IsPaid))
            {
                DocumentInfoView voucherDocInfo = DocumentInfoView.GetByDocumentId(voucherHeader.DocumentId);

                decimal debitDifference = 0;
                decimal creditDifference = 0;

                if (!Convert.IsDBNull(drv["Debit"]))
                {

                    debitDifference = Convert.ToDecimal(drv["Debit"]);

                    if (!Convert.IsDBNull(drv["VoucherDetailId"]))
                        if (!Convert.IsDBNull(drv["PreviousDebit"]))
                            debitDifference = Convert.ToDecimal(drv["Debit"]) - Convert.ToDecimal(drv["PreviousDebit"]);

                }

                if (!Convert.IsDBNull(drv["Credit"]))
                {
                    creditDifference = Convert.ToDecimal(drv["Credit"]);

                    if (!Convert.IsDBNull(drv["VoucherDetailId"]))
                        if (!Convert.IsDBNull(drv["PreviousCredit"]))
                            creditDifference = Convert.ToDecimal(drv["Credit"]) - Convert.ToDecimal(drv["PreviousCredit"]);
                }


                if (debitDifference + creditDifference > 0)
                {
                    bool IsEdit = false;
                    Division division = Division.GetByDivisionId(Convert.ToInt32(drv["DivisionId"]), session: session);
                    var lastEntry = new DivisionLedger();
                    // int subCount = DivisionSubsidiaryAccount.CountDivisionSubsidiaryAccountByDivisionId(division.DivisionId,account.AccountId);
                    DivisionSubsidiaryAccount DivisionSubAccount = null;

                    DivisionSubAccount = DivisionSubsidiaryAccount.GetByDivisionIdAndAccountId(division.DivisionId, account.AccountId);

                    if (DivisionSubAccount.DivisionLedgerId > 0)
                    {
                        lastEntry = lastEntry.Load(Convert.ToInt32(DivisionSubAccount.DivisionLedgerId));
                    }

                    DivisionLedger DivisionLedger = null;

                    if (!Convert.IsDBNull(drv["VoucherDetailId"]))
                    {
                        DivisionLedger = DivisionLedger.GetByVoucherDetailId(Convert.ToInt32(drv["VoucherDetailId"]));
                        if (DivisionLedger != null)
                        {
                            IsEdit = true;
                            lastEntry = DivisionLedger.GetByDivisionLedgerId(DivisionLedger.LastDivisionLedgerId, session);
                        }
                    }

                    if (DivisionLedger == null)
                    {
                        DivisionLedger = new DivisionLedger(session);
                        if (!Convert.IsDBNull(drv["VoucherDetailId"]))
                            DivisionLedger.VoucherDetailId = Convert.ToInt32(drv["VoucherDetailId"]);
                    }

                    if (!Convert.IsDBNull(drv["NewVoucherDetailId"]))
                    {
                        DivisionLedger.VoucherDetailId = Convert.ToInt32(drv["NewVoucherDetailId"]);
                    }

                    DivisionLedger.AccountId = account.AccountId;

                    DivisionLedger.DivisionId = Convert.ToInt32(drv["DivisionId"]);
                    DivisionLedger.TransactionDate = voucherHeader.TransactionDate;
                    DivisionLedger.DocumentId = voucherHeader.DocumentId;
                    DivisionLedger.DocReference = reference;

                    if (remarks != null)
                        //if (remarks.Length > 50)
                        //    DivisionLedger.Remarks = remarks.Substring(0, 50);
                        //else
                        DivisionLedger.Remarks = remarks;

                    if (!Convert.IsDBNull(drv["Remarks"]))
                        DivisionLedger.Remarks = voucherDocInfo.DocNo + " - " + (DivisionLedger.Remarks.Trim().Contains(Convert.ToString(drv["Remarks"])) ? DivisionLedger.Remarks.Trim() : Convert.ToString(drv["Remarks"]));

                    if (lastEntry != null)
                    {
                        DivisionLedger.PreviousBalance = lastEntry.CurrentBalance;
                    }

                    if (!Convert.IsDBNull(drv["Credit"]))
                    {
                        if (Convert.ToDecimal(drv["Credit"]) > 0)
                        {
                            //decimal difference = 0;
                            //if (!Convert.IsDBNull(drv["VoucherDetailId"]))
                            //{
                            //    if (!Convert.IsDBNull(drv["PreviousCredit"]))
                            //        difference = Convert.ToDecimal(drv["Credit"]) - Convert.ToDecimal(drv["PreviousCredit"]);
                            //    else
                            //        difference = Convert.ToDecimal(drv["Credit"]);
                            //    if (difference < 0)
                            //        divisionLedger.Debit = Math.Abs(difference);
                            //    else
                            //        divisionLedger.Credit = Convert.ToDecimal(difference);
                            //}
                            //else
                            DivisionLedger.Credit = Convert.ToDecimal(drv["Credit"]);

                            if (account.AccountFamilyName == "LIABILITY")
                            {
                                DivisionLedger.CurrentBalance = DivisionLedger.PreviousBalance + DivisionLedger.Credit - DivisionLedger.Debit;
                            }
                            else
                            {
                                DivisionLedger.CurrentBalance = DivisionLedger.PreviousBalance - DivisionLedger.Credit + DivisionLedger.Debit;
                            }
                        }
                    }
                    if (!Convert.IsDBNull(drv["Debit"]))
                    {
                        if (Convert.ToDecimal(drv["Debit"]) > 0)
                        {
                            //decimal difference = 0;
                            //if (!Convert.IsDBNull(drv["VoucherDetailId"]))
                            //{
                            //    if (!Convert.IsDBNull(drv["PreviousDebit"]))
                            //        difference = Convert.ToDecimal(drv["Debit"]) - Convert.ToDecimal(drv["PreviousDebit"]);
                            //    else
                            //        difference = Convert.ToDecimal(drv["Debit"]);
                            //    if (difference < 0)
                            //        divisionLedger.Credit = Math.Abs(difference);
                            //    else
                            //        divisionLedger.Debit = Convert.ToDecimal(difference);
                            //}
                            //else
                            DivisionLedger.Debit = Convert.ToDecimal(drv["Debit"]);
                            if (account.AccountFamilyName == "LIABILITY")
                            {
                                DivisionLedger.CurrentBalance = DivisionLedger.PreviousBalance - DivisionLedger.Debit + DivisionLedger.Credit;
                            }
                            else
                            {
                                DivisionLedger.CurrentBalance = DivisionLedger.PreviousBalance + DivisionLedger.Debit - DivisionLedger.Credit;
                            }
                        }
                    }
                    DivisionLedger.Posted = DateTime.Now;
                    DivisionLedger.PostedBy = Globals.LoggedPersonnel.PersonnelId;
                    if (lastEntry != null)
                        DivisionLedger.LastDivisionLedgerId = lastEntry.DivisionLedgerId;
                    DivisionLedger.HostBranchId = Enterprise.Controls.Globals.DefaultBranch.BranchId;
                    DivisionLedger.Save();
                    DivisionLedger.Reload();
                    if (IsEdit)
                        DivisionLedger.UpdateDivisionLedgerBalance(DivisionLedger, session);

                    division.LastDivisionLedgerId = DivisionLedger.DivisionLedgerId;
                    division.Save();
                    if (DivisionLedger.VoucherDetailId != null)
                    {
                        VoucherDetail vDetail = VoucherDetail.GetByVoucherDetailId((int)DivisionLedger.VoucherDetailId);
                        vDetail.LedgerId = DivisionLedger.DivisionLedgerId;
                        vDetail.Save();
                        vDetail.Reload();
                    }
                    if (DivisionSubAccount != null)
                    {
                        if (IsEdit)
                            DivisionSubAccount.Reload();

                        DivisionSubAccount.DivisionLedgerId = DivisionLedger.DivisionLedgerId;
                        DivisionSubAccount.Save();
                        DivisionSubAccount.Reload();
                    }

                    DivisionSubAccount = null;
                    division = null;
                    DivisionLedger = null;
                }
                else
                {
                    if (!Convert.IsDBNull(drv["VoucherDetailId"]))
                    {
                        bool IsModified = false;
                        var divisionLedger = DivisionLedger.GetByVoucherDetailId(Convert.ToInt32(drv["VoucherDetailId"]));
                        if (divisionLedger != null)
                        {
                            if (divisionLedger.TransactionDate.Date != voucherHeader.TransactionDate.Date)
                            {
                                IsModified = true;
                                divisionLedger.TransactionDate = voucherHeader.TransactionDate;
                            }
                            if (divisionLedger.DocReference != voucherHeader.DocReference)
                            {
                                IsModified = true;
                                divisionLedger.DocReference = voucherHeader.DocReference;
                            }
                            if (divisionLedger.Remarks != remarks)
                            {
                                IsModified = true;
                                divisionLedger.Remarks = remarks;
                            }
                            if (divisionLedger.AccountId != account.AccountId)
                            {
                                IsModified = true;
                                divisionLedger.AccountId = account.AccountId;
                            }

                            if (IsModified)
                            {
                                divisionLedger.Save();
                                divisionLedger.Reload();
                            }
                        }
                        divisionLedger = null;
                    }
                }
            }
        }


        public void UpdateSectionLedger(ref VoucherHeader voucherHeader, ref ChartOfAccount account, ref DataRowView drv, string reference, string remarks, Session session, bool IsForce = false)
        {
            if ((!voucherHeader.IsCancelled || IsForce) && (voucherHeader.IsApproved || voucherHeader.IsValidated || voucherHeader.IsChecked || voucherHeader.IsPaid))
            {
                DocumentInfoView voucherDocInfo = DocumentInfoView.GetByDocumentId(voucherHeader.DocumentId);

                decimal debitDifference = 0;
                decimal creditDifference = 0;

                if (!Convert.IsDBNull(drv["Debit"]))
                {

                    debitDifference = Convert.ToDecimal(drv["Debit"]);

                    if (!Convert.IsDBNull(drv["VoucherDetailId"]))
                        if (!Convert.IsDBNull(drv["PreviousDebit"]))
                            debitDifference = Convert.ToDecimal(drv["Debit"]) - Convert.ToDecimal(drv["PreviousDebit"]);

                }

                if (!Convert.IsDBNull(drv["Credit"]))
                {
                    creditDifference = Convert.ToDecimal(drv["Credit"]);

                    if (!Convert.IsDBNull(drv["VoucherDetailId"]))
                        if (!Convert.IsDBNull(drv["PreviousCredit"]))
                            creditDifference = Convert.ToDecimal(drv["Credit"]) - Convert.ToDecimal(drv["PreviousCredit"]);
                }


                if (debitDifference + creditDifference > 0)
                {
                    bool IsEdit = false;
                    Section section = Section.GetBySectionId(Convert.ToInt32(drv["SectionId"]), session: session);
                    var lastEntry = new SectionLedger();
                    // int subCount = SectionSubsidiaryAccount.CountSectionSubsidiaryAccountBySectionId(section.SectionId,account.AccountId);
                    SectionSubsidiaryAccount SectionSubAccount = null;

                    SectionSubAccount = SectionSubsidiaryAccount.GetBySectionIdAndAccountId(section.SectionId, account.AccountId);

                    if (SectionSubAccount.SectionLedgerId > 0)
                    {
                        lastEntry = lastEntry.Load(Convert.ToInt32(SectionSubAccount.SectionLedgerId));
                    }

                    SectionLedger SectionLedger = null;

                    if (!Convert.IsDBNull(drv["VoucherDetailId"]))
                    {
                        SectionLedger = SectionLedger.GetByVoucherDetailId(Convert.ToInt32(drv["VoucherDetailId"]));
                        if (SectionLedger != null)
                        {
                            IsEdit = true;
                            lastEntry = SectionLedger.GetBySectionLedgerId(SectionLedger.LastSectionLedgerId, session);
                        }
                    }

                    if (SectionLedger == null)
                    {
                        SectionLedger = new SectionLedger(session);
                        if (!Convert.IsDBNull(drv["VoucherDetailId"]))
                            SectionLedger.VoucherDetailId = Convert.ToInt32(drv["VoucherDetailId"]);
                    }

                    if (!Convert.IsDBNull(drv["NewVoucherDetailId"]))
                    {
                        SectionLedger.VoucherDetailId = Convert.ToInt32(drv["NewVoucherDetailId"]);
                    }

                    SectionLedger.AccountId = account.AccountId;

                    SectionLedger.SectionId = Convert.ToInt32(drv["SectionId"]);
                    SectionLedger.TransactionDate = voucherHeader.TransactionDate;
                    SectionLedger.DocumentId = voucherHeader.DocumentId;
                    SectionLedger.DocReference = reference;

                    if (remarks != null)
                        //if (remarks.Length > 50)
                        //    SectionLedger.Remarks = remarks.Substring(0, 50);
                        //else
                        SectionLedger.Remarks = remarks;

                    if (!Convert.IsDBNull(drv["Remarks"]))
                        SectionLedger.Remarks = voucherDocInfo.DocNo + " - " + (SectionLedger.Remarks.Trim().Contains(Convert.ToString(drv["Remarks"])) ? SectionLedger.Remarks.Trim() : Convert.ToString(drv["Remarks"]));

                    if (lastEntry != null)
                    {
                        SectionLedger.PreviousBalance = lastEntry.CurrentBalance;
                    }

                    if (!Convert.IsDBNull(drv["Credit"]))
                    {
                        if (Convert.ToDecimal(drv["Credit"]) > 0)
                        {
                            //decimal difference = 0;
                            //if (!Convert.IsDBNull(drv["VoucherDetailId"]))
                            //{
                            //    if (!Convert.IsDBNull(drv["PreviousCredit"]))
                            //        difference = Convert.ToDecimal(drv["Credit"]) - Convert.ToDecimal(drv["PreviousCredit"]);
                            //    else
                            //        difference = Convert.ToDecimal(drv["Credit"]);
                            //    if (difference < 0)
                            //        sectionLedger.Debit = Math.Abs(difference);
                            //    else
                            //        sectionLedger.Credit = Convert.ToDecimal(difference);
                            //}
                            //else
                            SectionLedger.Credit = Convert.ToDecimal(drv["Credit"]);

                            if (account.AccountFamilyName == "LIABILITY")
                            {
                                SectionLedger.CurrentBalance = SectionLedger.PreviousBalance + SectionLedger.Credit - SectionLedger.Debit;
                            }
                            else
                            {
                                SectionLedger.CurrentBalance = SectionLedger.PreviousBalance - SectionLedger.Credit + SectionLedger.Debit;
                            }
                        }
                    }
                    if (!Convert.IsDBNull(drv["Debit"]))
                    {
                        if (Convert.ToDecimal(drv["Debit"]) > 0)
                        {
                            //decimal difference = 0;
                            //if (!Convert.IsDBNull(drv["VoucherDetailId"]))
                            //{
                            //    if (!Convert.IsDBNull(drv["PreviousDebit"]))
                            //        difference = Convert.ToDecimal(drv["Debit"]) - Convert.ToDecimal(drv["PreviousDebit"]);
                            //    else
                            //        difference = Convert.ToDecimal(drv["Debit"]);
                            //    if (difference < 0)
                            //        sectionLedger.Credit = Math.Abs(difference);
                            //    else
                            //        sectionLedger.Debit = Convert.ToDecimal(difference);
                            //}
                            //else
                            SectionLedger.Debit = Convert.ToDecimal(drv["Debit"]);
                            if (account.AccountFamilyName == "LIABILITY")
                            {
                                SectionLedger.CurrentBalance = SectionLedger.PreviousBalance - SectionLedger.Debit + SectionLedger.Credit;
                            }
                            else
                            {
                                SectionLedger.CurrentBalance = SectionLedger.PreviousBalance + SectionLedger.Debit - SectionLedger.Credit;
                            }
                        }
                    }
                    SectionLedger.Posted = DateTime.Now;
                    SectionLedger.PostedBy = Globals.LoggedPersonnel.PersonnelId;
                    if (lastEntry != null)
                        SectionLedger.LastSectionLedgerId = lastEntry.SectionLedgerId;
                    SectionLedger.HostBranchId = Enterprise.Controls.Globals.DefaultBranch.BranchId;
                    SectionLedger.Save();
                    SectionLedger.Reload();
                    if (IsEdit)
                        SectionLedger.UpdateSectionLedgerBalance(SectionLedger, session);

                    section.LastSectionLedgerId = SectionLedger.SectionLedgerId;
                    section.Save();
                    if (SectionLedger.VoucherDetailId != null)
                    {
                        VoucherDetail vDetail = VoucherDetail.GetByVoucherDetailId((int)SectionLedger.VoucherDetailId);
                        vDetail.LedgerId = SectionLedger.SectionLedgerId;
                        vDetail.Save();
                        vDetail.Reload();
                    }
                    if (SectionSubAccount != null)
                    {
                        if (IsEdit)
                            SectionSubAccount.Reload();

                        SectionSubAccount.SectionLedgerId = SectionLedger.SectionLedgerId;
                        SectionSubAccount.Save();
                        SectionSubAccount.Reload();
                    }

                    SectionSubAccount = null;
                    section = null;
                    SectionLedger = null;
                }
                else
                {
                    if (!Convert.IsDBNull(drv["VoucherDetailId"]))
                    {
                        bool IsModified = false;
                        var sectionLedger = SectionLedger.GetByVoucherDetailId(Convert.ToInt32(drv["VoucherDetailId"]));
                        if (sectionLedger != null)
                        {
                            if (sectionLedger.TransactionDate.Date != voucherHeader.TransactionDate.Date)
                            {
                                IsModified = true;
                                sectionLedger.TransactionDate = voucherHeader.TransactionDate;
                            }
                            if (sectionLedger.DocReference != voucherHeader.DocReference)
                            {
                                IsModified = true;
                                sectionLedger.DocReference = voucherHeader.DocReference;
                            }
                            if (sectionLedger.Remarks != remarks)
                            {
                                IsModified = true;
                                sectionLedger.Remarks = remarks;
                            }
                            if (sectionLedger.AccountId != account.AccountId)
                            {
                                IsModified = true;
                                sectionLedger.AccountId = account.AccountId;
                            }

                            if (IsModified)
                            {
                                sectionLedger.Save();
                                sectionLedger.Reload();
                            }
                        }
                        sectionLedger = null;
                    }
                }
            }
        }



        public void UpdateLedger<TVoucherHeader, TChartOfAccount>(
    ref TVoucherHeader voucherHeader,
    ref TChartOfAccount account,
    ref DataRowView drv,
    string reference,
    string remarks,
    bool isForce = false,
    Session session = null)
    where TVoucherHeader : VoucherHeader
    where TChartOfAccount : ChartOfAccount
        {
            if ((!voucherHeader.IsCancelled || isForce) &&
                (voucherHeader.IsApproved || voucherHeader.IsValidated || voucherHeader.IsChecked || voucherHeader.IsPaid))
            {
                if (session == null)
                    session = new Session();

                decimal debitcredit = 0;

                if (!Convert.IsDBNull(drv["Credit"]))
                    debitcredit += Convert.ToDecimal(drv["Credit"]);

                if (!Convert.IsDBNull(drv["Debit"]))
                    debitcredit += Convert.ToDecimal(drv["Debit"]);

                if (debitcredit > 0)
                {
                    bool isEdit = false;

                    var provider = new Provider(session);
                    provider = provider.Load(Convert.ToInt32(drv["ProviderId"]));

                    ProviderLedger lastEntry = new ProviderLedger();
                    ProviderSubsidiaryAccount providerSubAccount = null;
                    providerSubAccount = ProviderSubsidiaryAccount.GetByProviderIdAndAccountId(provider.ProviderId, account.AccountId, session);

                    if (providerSubAccount.ProviderLedgerId > 0)
                        lastEntry = lastEntry.Load(Convert.ToInt32(providerSubAccount.ProviderLedgerId));

                    ProviderLedger providerLedger = null;

                    if (!Convert.IsDBNull(drv["VoucherDetailId"]))
                    {
                        providerLedger = ProviderLedger.GetByVoucherDetailId(Convert.ToInt32(drv["VoucherDetailId"]));

                        if (providerLedger != null)
                        {
                            isEdit = true;
                            lastEntry = ProviderLedger.GetByProviderLedgerId(providerLedger.LastProviderLedgerId, session);
                        }
                    }

                    if (providerLedger == null)
                    {
                        providerLedger = new ProviderLedger();

                        if (!Convert.IsDBNull(drv["VoucherDetailId"]))
                            providerLedger.VoucherDetailId = Convert.ToInt32(drv["VoucherDetailId"]);
                    }

                    // ... (rest of the code, adapting for generic types)

                    providerLedger.HostBranchId = Enterprise.Controls.Globals.DefaultBranch.BranchId;
                    providerLedger.Save();

                    providerLedger.Reload();

                   // if (isEdit)
                       //  providerLedger.UpdateProviderLedgerBalance(providerLedger);
                        //providerLedger.UpdateLedgerBalance<ProviderLedger, ChartOfAccount>(providerLedger, beginningBalance: null, isDownwards: true);
     
                    provider.LastProviderLedgerId = providerLedger.ProviderLedgerId;
                    provider.Save();

                    provider.Reload();

                    if (providerLedger.VoucherDetailId != null)
                    {
                        VoucherDetail vDetail = VoucherDetail.GetByVoucherDetailId((int)providerLedger.VoucherDetailId);
                        vDetail.LedgerId = providerLedger.ProviderLedgerId;
                        vDetail.Save();
                        vDetail.Reload();
                    }

                    if (providerSubAccount != null)
                    {
                        if (isEdit)
                            providerSubAccount.Reload();

                        providerSubAccount.ProviderLedgerId = providerLedger.ProviderLedgerId;
                        providerSubAccount.Save();
                        providerSubAccount.Reload();
                    }

                    providerSubAccount = null;
                    provider = null;
                    providerLedger = null;
                }
                else
                {
                    if (!Convert.IsDBNull(drv["VoucherDetailId"]))
                    {
                        bool isModified = false;
                        var ledger = ProviderLedger.GetByVoucherDetailId(Convert.ToInt32(drv["VoucherDetailId"]));

                        if (ledger != null)
                        {
                            // ... (update ledger properties if needed)

                            if (isModified)
                            {
                                ledger.Save();
                                ledger.Reload();
                            }

                            ledger = null;
                        }
                    }
                }
            }
        }



        /*
        public void UpdateContactLedger(ref VoucherHeader voucherHeader, ref ChartOfAccount account, ref DataRowView drv, string reference, string remarks, Session session)
        {
            if (voucherHeader.IsApproved || voucherHeader.IsValidated || voucherHeader.IsChecked)
            {

                decimal debitcredit = 0;
                if (!Convert.IsDBNull(drv["Credit"]))
                {
                    debitcredit += Convert.ToDecimal(drv["Credit"]);
                }
                if (!Convert.IsDBNull(drv["Debit"]))
                {
                    debitcredit += Convert.ToDecimal(drv["Debit"]);
                }

                if (debitcredit > 0)
                {
                    // bool IsEdit = false;
                    var contact = new Contact(session);
                    contact = contact.Load(Convert.ToInt32(drv["ContactId"]));
                    var lastEntry = new ContactLedger(session);
                    //int subCount = ContactSubsidiaryAccount.CountContactSubsidiaryAccountByContactId(contact.ContactId, account.AccountId);
                    ContactSubsidiaryAccount ContactSubAccount = null;
                    //if (subCount >= 1)
                    //{
                    ContactSubAccount = ContactSubsidiaryAccount.GetByContactIdIdAndAccountId(contact.ContactId, account.AccountId, session: session);
                    if (ContactSubAccount.ContactLedgerId > 0)
                    {
                        lastEntry = lastEntry.Load(Convert.ToInt32(ContactSubAccount.ContactLedgerId));
                    }
                    //else
                    //{
                    //    if (contact.LastContactLedgerId > 0)
                    //    {
                    //        lastEntry = lastEntry.Load(Convert.ToInt32(contact.LastContactLedgerId));
                    //    }
                    //}
                    //}
                    //else
                    //{
                    //    if (contact.LastContactLedgerId > 0)
                    //    {
                    //        lastEntry = lastEntry.Load(Convert.ToInt32(contact.LastContactLedgerId));
                    //    }
                    //}

                    var contactLedger = new ContactLedger(session);
                    contactLedger.AccountId = account.AccountId;
                    contactLedger.ContactId = Convert.ToInt32(drv["ContactId"]);
                    contactLedger.TransactionDate = voucherHeader.TransactionDate;
                    contactLedger.DocumentId = voucherHeader.DocumentId;
                    contactLedger.DocReference = reference;

                    if (!Convert.IsDBNull(drv["NewVoucherDetailId"]))
                    {
                        contactLedger.VoucherDetailId = Convert.ToInt32(drv["NewVoucherDetailId"]);
                    }

                    if (!Convert.IsDBNull(drv["VoucherDetailId"]))
                    {
                        contactLedger.VoucherDetailId = Convert.ToInt32(drv["VoucherDetailId"]);
                    }


                    if (remarks != null)
                        if (remarks.Length > 50)
                            contactLedger.Remarks = remarks.Substring(0, 50);
                        else
                            contactLedger.Remarks = remarks;

                    if (!Convert.IsDBNull(drv["Remarks"]))
                        if (Convert.ToString(drv["Remarks"]) != "")
                            contactLedger.Remarks = voucherHeader.VoucherNumber + " - " + (contactLedger.Remarks.Trim().Contains(Convert.ToString(drv["Remarks"])) ? contactLedger.Remarks.Trim() : Convert.ToString(drv["Remarks"]));

                    if (lastEntry != null)
                    {
                        contactLedger.PreviousBalance = lastEntry.CurrentBalance;
                    }
                    if (!Convert.IsDBNull(drv["Credit"]))
                    {
                        if (Convert.ToDecimal(drv["Credit"]) > 0)
                        {
                            decimal difference = 0;
                            if (!Convert.IsDBNull(drv["VoucherDetailId"]))
                            {
                                if (!Convert.IsDBNull(drv["PreviousCredit"]))
                                    difference = Convert.ToDecimal(drv["Credit"]) - Convert.ToDecimal(drv["PreviousCredit"]);
                                else
                                    difference = Convert.ToDecimal(drv["Credit"]);
                                if (difference < 0)
                                    contactLedger.Debit = Math.Abs(difference);
                                else
                                    contactLedger.Credit = Convert.ToDecimal(difference);
                            }
                            else
                                contactLedger.Credit = Convert.ToDecimal(drv["Credit"]);

                            if (account.AccountFamilyName == "LIABILITY")
                            {
                                contactLedger.CurrentBalance = contactLedger.PreviousBalance + contactLedger.Credit - contactLedger.Debit;
                            }
                            else
                            {
                                contactLedger.CurrentBalance = contactLedger.PreviousBalance - contactLedger.Credit + contactLedger.Debit;
                            }
                        }
                    }
                    if (!Convert.IsDBNull(drv["Debit"]))
                    {
                        if (Convert.ToDecimal(drv["Debit"]) > 0)
                        {
                            decimal difference = 0;
                            if (!Convert.IsDBNull(drv["VoucherDetailId"]))
                            {
                                if (!Convert.IsDBNull(drv["PreviousDebit"]))
                                    difference = Convert.ToDecimal(drv["Debit"]) - Convert.ToDecimal(drv["PreviousDebit"]);
                                else
                                    difference = Convert.ToDecimal(drv["Debit"]);
                                if (difference < 0)
                                    contactLedger.Credit = Math.Abs(difference);
                                else
                                    contactLedger.Debit = Convert.ToDecimal(difference);
                            }
                            else
                                contactLedger.Debit = Convert.ToDecimal(drv["Debit"]);
                            if (account.AccountFamilyName == "LIABILITY")
                            {
                                contactLedger.CurrentBalance = contactLedger.PreviousBalance - contactLedger.Debit + contactLedger.Credit;
                            }
                            else
                            {
                                contactLedger.CurrentBalance = contactLedger.PreviousBalance + contactLedger.Debit - contactLedger.Credit;
                            }
                        }
                    }
                    contactLedger.Posted = DateTime.Now;
                    contactLedger.PostedBy = person.PersonnelId;
                    contactLedger.HostBranchId = Enterprise.Controls.Globals.DefaultBranch.BranchId;
                    if (lastEntry != null)
                        contactLedger.LastContactLedgerId = lastEntry.ContactLedgerId;
                    contactLedger.Save();
                    contact.LastContactLedgerId = contactLedger.ContactLedgerId;
                    contact.Save();

                    if (contactLedger.VoucherDetailId != null)
                    {
                        VoucherDetail vDetail = VoucherDetail.GetByVoucherDetailId((int)contactLedger.VoucherDetailId);
                        vDetail.LedgerId = contactLedger.ContactLedgerId;
                        vDetail.Save();
                    }

                    if (ContactSubAccount != null)
                    {
                        ContactSubAccount.ContactLedgerId = contactLedger.ContactLedgerId;
                        ContactSubAccount.Save();
                    }
                    ContactSubAccount = null;

                    contact = null;
                    contactLedger = null;
                }
                else
                {
                    if (!Convert.IsDBNull(drv["VoucherDetailId"]))
                    {
                        bool IsModified = false;
                        var contactLedger = ContactLedger.GetByVoucherDetailId(Convert.ToInt32(drv["VoucherDetailId"]), session: session);
                        if (contactLedger.TransactionDate.Date != voucherHeader.TransactionDate.Date)
                        {
                            IsModified = true;
                            contactLedger.TransactionDate = voucherHeader.TransactionDate;
                        }
                        if (contactLedger.DocReference != voucherHeader.DocReference)
                        {
                            IsModified = true;
                            contactLedger.DocReference = voucherHeader.DocReference;
                        }
                        if (contactLedger.Remarks != remarks)
                        {
                            IsModified = true;
                            contactLedger.Remarks = remarks;
                        }
                        if (contactLedger.AccountId != account.AccountId)
                        {
                            IsModified = true;
                            contactLedger.AccountId = account.AccountId;
                        }

                        if (IsModified)
                            contactLedger.Save();

                        contactLedger = null;
                    }
                }
            }
        }

        public void UpdatePersonnelLedger(ref VoucherHeader voucherHeader, ref ChartOfAccount account, ref DataRowView drv, string reference, string remarks, Session session)
        {
            if (voucherHeader.IsApproved || voucherHeader.IsValidated || voucherHeader.IsChecked)
            {

                decimal debitcredit = 0;
                if (!Convert.IsDBNull(drv["Credit"]))
                {
                    debitcredit += Convert.ToDecimal(drv["Credit"]);
                }
                if (!Convert.IsDBNull(drv["Debit"]))
                {
                    debitcredit += Convert.ToDecimal(drv["Debit"]);
                }

                if (debitcredit > 0)
                {
                    var personnel = new Personnel();
                    personnel = personnel.Load(Convert.ToInt32(drv["PersonnelId"]));

                    var lastEntry = new PersonnelLedger();

                    //    int subCount = PersonnelSubsidiaryAccount.CountPersonnelSubsidiaryAccountByPersonnelId(personnel.PersonnelId,account.AccountId);

                    PersonnelSubsidiaryAccount PersonnelSubAccount = null;

                    //if (subCount >= 1)
                    //{
                    PersonnelSubAccount = PersonnelSubsidiaryAccount.GetPersonnelSubsidiaryAccountByPersonnelIdIdAndAccountId(personnel, account.AccountId);
                    if (PersonnelSubAccount.PersonnelLedgerId > 0)
                    {
                        lastEntry = lastEntry.Load(Convert.ToInt32(PersonnelSubAccount.PersonnelLedgerId));
                    }
                    //else
                    //{
                    //    if (personnel.LastPersonnelLedgerId > 0)
                    //    {
                    //        lastEntry = lastEntry.Load(Convert.ToInt32(personnel.LastPersonnelLedgerId));
                    //    }
                    //}
                    //}
                    //else
                    //{
                    //    if (personnel.LastPersonnelLedgerId > 0)
                    //    {
                    //        lastEntry = lastEntry.Load(Convert.ToInt32(personnel.LastPersonnelLedgerId));
                    //    }
                    //}
                    //PersonnelSubsidiaryAccount PersonnelSubAccount = PersonnelSubsidiaryAccount.GetPersonnelSubsidiaryAccountByPersonnelIdIdAndAccountId(personnel.PersonnelId, account.AccountId);
                    //if (PersonnelSubAccount.PersonnelLedgerId > 0)
                    //{
                    //    lastEntry = lastEntry.Load(Convert.ToInt32(PersonnelSubAccount.PersonnelLedgerId));
                    //}
                    //else
                    //{
                    //    if (personnel.LastPersonnelLedgerId > 0)
                    //    {
                    //        lastEntry = lastEntry.Load(Convert.ToInt32(personnel.LastPersonnelLedgerId));
                    //    }
                    //}

                    var personnelLedger = new PersonnelLedger();
                    personnelLedger.AccountId = account.AccountId;
                    personnelLedger.PersonnelId = Convert.ToInt32(drv["PersonnelId"]);
                    personnelLedger.TransactionDate = voucherHeader.TransactionDate;
                    personnelLedger.DocumentId = voucherHeader.DocumentId;
                    personnelLedger.DocReference = reference;

                    if (!Convert.IsDBNull(drv["NewVoucherDetailId"]))
                    {
                        personnelLedger.VoucherDetailId = Convert.ToInt32(drv["NewVoucherDetailId"]);
                    }

                    if (!Convert.IsDBNull(drv["VoucherDetailId"]))
                    {
                        personnelLedger.VoucherDetailId = Convert.ToInt32(drv["VoucherDetailId"]);
                    }

                    if (remarks != null)
                        if (remarks.Length > 50)
                            personnelLedger.Remarks = voucherHeader.VoucherNumber + "/" + remarks.Substring(0, 50);
                        else
                            personnelLedger.Remarks = voucherHeader.VoucherNumber + "/" + remarks;

                    if (!Convert.IsDBNull(drv["Remarks"]))
                        if (Convert.ToString(drv["Remarks"]) != "")
                            personnelLedger.Remarks = voucherHeader.VoucherNumber + " - " + (personnelLedger.Remarks.Trim().Contains(Convert.ToString(drv["Remarks"])) ? personnelLedger.Remarks.Trim() : Convert.ToString(drv["Remarks"]));

                    if (lastEntry != null)
                    {
                        personnelLedger.PreviousBalance = lastEntry.CurrentBalance;
                    }
                    if (!Convert.IsDBNull(drv["Credit"]))
                    {
                        if (Convert.ToDecimal(drv["Credit"]) > 0)
                        {
                            decimal difference = 0;
                            if (!Convert.IsDBNull(drv["VoucherDetailId"]))
                            {
                                if (!Convert.IsDBNull(drv["PreviousCredit"]))
                                    difference = Convert.ToDecimal(drv["Credit"]) - Convert.ToDecimal(drv["PreviousCredit"]);
                                else
                                    difference = Convert.ToDecimal(drv["Credit"]);
                                if (difference < 0)
                                    personnelLedger.Debit = Math.Abs(difference);
                                else
                                    personnelLedger.Credit = Convert.ToDecimal(difference);
                            }
                            else
                                personnelLedger.Credit = Convert.ToDecimal(drv["Credit"]);

                            if (account.AccountFamilyName == "LIABILITY")
                            {
                                personnelLedger.CurrentBalance = personnelLedger.PreviousBalance + personnelLedger.Credit - personnelLedger.Debit;
                            }
                            else
                            {
                                personnelLedger.CurrentBalance = personnelLedger.PreviousBalance - personnelLedger.Credit + personnelLedger.Debit;
                            }
                        }
                    }
                    if (!Convert.IsDBNull(drv["Debit"]))
                    {
                        if (Convert.ToDecimal(drv["Debit"]) > 0)
                        {
                            decimal difference = 0;
                            if (!Convert.IsDBNull(drv["VoucherDetailId"]))
                            {
                                if (!Convert.IsDBNull(drv["PreviousDebit"]))
                                    difference = Convert.ToDecimal(drv["Debit"]) - Convert.ToDecimal(drv["PreviousDebit"]);
                                else
                                    difference = Convert.ToDecimal(drv["Debit"]);
                                if (difference < 0)
                                    personnelLedger.Credit = Math.Abs(difference);
                                else
                                    personnelLedger.Debit = Convert.ToDecimal(difference);
                            }
                            else
                                personnelLedger.Debit = Convert.ToDecimal(drv["Debit"]);
                            if (account.AccountFamilyName == "LIABILITY")
                            {
                                personnelLedger.CurrentBalance = personnelLedger.PreviousBalance - personnelLedger.Debit + personnelLedger.Credit;
                            }
                            else
                            {
                                personnelLedger.CurrentBalance = personnelLedger.PreviousBalance + personnelLedger.Debit - personnelLedger.Credit;
                            }
                        }
                    }
                    personnelLedger.Posted = DateTime.Now;
                    personnelLedger.PostedBy = person.PersonnelId;
                    if (lastEntry != null)
                        personnelLedger.LastPersonnelLedgerId = lastEntry.PersonnelLedgerId;
                    personnelLedger.HostBranchId = Enterprise.Controls.Globals.DefaultBranch.BranchId;
                    personnelLedger.Save();
                    personnel.LastPersonnelLedgerId = personnelLedger.PersonnelLedgerId;
                    personnel.Save();

                    if (personnelLedger.VoucherDetailId != null)
                    {
                        VoucherDetail vDetail = VoucherDetail.GetByVoucherDetailId((int)personnelLedger.VoucherDetailId);
                        vDetail.LedgerId = personnelLedger.PersonnelLedgerId;
                        vDetail.Save();
                    }


                    if (PersonnelSubAccount != null)
                    {
                        PersonnelSubAccount.PersonnelLedgerId = personnelLedger.PersonnelLedgerId;
                        PersonnelSubAccount.Save();
                    }

                    PersonnelSubAccount = null;
                    personnel = null;
                    personnelLedger = null;
                }
                else
                {
                    if (!Convert.IsDBNull(drv["VoucherDetailId"]))
                    {
                        bool IsModified = false;
                        var personnelLedger = PersonnelLedger.GetByVoucherDetailId(Convert.ToInt32(drv["VoucherDetailId"]));
                        if (personnelLedger.TransactionDate.Date != voucherHeader.TransactionDate.Date)
                        {
                            IsModified = true;
                            personnelLedger.TransactionDate = voucherHeader.TransactionDate;
                        }
                        if (personnelLedger.DocReference != voucherHeader.DocReference)
                        {
                            IsModified = true;
                            personnelLedger.DocReference = voucherHeader.DocReference;
                        }
                        if (personnelLedger.Remarks != remarks)
                        {
                            IsModified = true;
                            personnelLedger.Remarks = remarks;
                        }
                        if (personnelLedger.AccountId != account.AccountId)
                        {
                            IsModified = true;
                            personnelLedger.AccountId = account.AccountId;
                        }

                        if (IsModified)
                            personnelLedger.Save();

                        personnelLedger = null;
                    }
                }
            }
        }

        public void UpdateCustomerLedger(ref VoucherHeader voucherHeader, ref ChartOfAccount account, ref DataRowView drv, string reference, string remarks, Session session)
        {
            if (voucherHeader.IsApproved || voucherHeader.IsValidated || voucherHeader.IsChecked)
            {

                decimal debitDifference = 0;
                decimal creditDifference = 0;

                if (!Convert.IsDBNull(drv["Debit"]))
                {

                    debitDifference = Convert.ToDecimal(drv["Debit"]);

                    if (!Convert.IsDBNull(drv["VoucherDetailId"]))
                        if (!Convert.IsDBNull(drv["PreviousDebit"]))
                            debitDifference = Convert.ToDecimal(drv["Debit"]) - Convert.ToDecimal(drv["PreviousDebit"]);

                }

                if (!Convert.IsDBNull(drv["Credit"]))
                {
                    creditDifference = Convert.ToDecimal(drv["Credit"]);

                    if (!Convert.IsDBNull(drv["VoucherDetailId"]))
                        if (!Convert.IsDBNull(drv["PreviousCredit"]))
                            creditDifference = Convert.ToDecimal(drv["Credit"]) - Convert.ToDecimal(drv["PreviousCredit"]);
                }


                if (debitDifference + creditDifference > 0)
                {
                    var customer = new Customer();
                    customer = customer.Load(Convert.ToInt32(drv["CustomerId"]));
                    var lastEntry = new CustomerLedger();
                    // int subCount = CustomerSubsidiaryAccount.CountCustomerSubsidiaryAccountByCustomerId(customer.CustomerId,account.AccountId);
                    CustomerSubsidiaryAccount CustomerSubAccount = null;

                    CustomerSubAccount = CustomerSubsidiaryAccount.GetByCustomerIdAndAccountId(customer.CustomerId, account.AccountId);

                    if (CustomerSubAccount.CustomerLedgerId > 0)
                    {
                        lastEntry = lastEntry.Load(Convert.ToInt32(CustomerSubAccount.CustomerLedgerId));
                    }

                    var customerLedger = new CustomerLedger();
                    customerLedger.AccountId = account.AccountId;

                    customerLedger.CustomerId = Convert.ToInt32(drv["CustomerId"]);
                    customerLedger.TransactionDate = voucherHeader.TransactionDate;
                    customerLedger.DocumentId = voucherHeader.DocumentId;
                    customerLedger.DocReference = reference;

                    if (!Convert.IsDBNull(drv["NewVoucherDetailId"]) && Convert.IsDBNull(drv["NewVoucherDetailId"]))
                    {
                        customerLedger.VoucherDetailId = Convert.ToInt32(drv["NewVoucherDetailId"]);
                    }
                    if (!Convert.IsDBNull(drv["VoucherDetailId"]))
                    {
                        customerLedger.VoucherDetailId = Convert.ToInt32(drv["VoucherDetailId"]);
                    }
                    if (remarks != null)
                        if (remarks.Length > 50)
                            customerLedger.Remarks = remarks.Substring(0, 50);
                        else
                            customerLedger.Remarks = remarks;

                    if (!Convert.IsDBNull(drv["Remarks"]))
                        customerLedger.Remarks = voucherHeader.VoucherNumber + " - " + (customerLedger.Remarks.Trim().Contains(Convert.ToString(drv["Remarks"])) ? customerLedger.Remarks.Trim() : Convert.ToString(drv["Remarks"]));

                    if (lastEntry != null)
                    {
                        customerLedger.PreviousBalance = lastEntry.CurrentBalance;
                    }

                    if (!Convert.IsDBNull(drv["Credit"]))
                    {
                        if (Convert.ToDecimal(drv["Credit"]) > 0)
                        {
                            decimal difference = 0;
                            if (!Convert.IsDBNull(drv["VoucherDetailId"]))
                            {
                                if (!Convert.IsDBNull(drv["PreviousCredit"]))
                                    difference = Convert.ToDecimal(drv["Credit"]) - Convert.ToDecimal(drv["PreviousCredit"]);
                                else
                                    difference = Convert.ToDecimal(drv["Credit"]);
                                if (difference < 0)
                                    customerLedger.Debit = Math.Abs(difference);
                                else
                                    customerLedger.Credit = Convert.ToDecimal(difference);
                            }
                            else
                                customerLedger.Credit = Convert.ToDecimal(drv["Credit"]);

                            if (account.AccountFamilyName == "LIABILITY")
                            {
                                customerLedger.CurrentBalance = customerLedger.PreviousBalance + customerLedger.Credit - customerLedger.Debit;
                            }
                            else
                            {
                                customerLedger.CurrentBalance = customerLedger.PreviousBalance - customerLedger.Credit + customerLedger.Debit;
                            }
                        }
                    }
                    if (!Convert.IsDBNull(drv["Debit"]))
                    {
                        if (Convert.ToDecimal(drv["Debit"]) > 0)
                        {
                            decimal difference = 0;
                            if (!Convert.IsDBNull(drv["VoucherDetailId"]))
                            {
                                if (!Convert.IsDBNull(drv["PreviousDebit"]))
                                    difference = Convert.ToDecimal(drv["Debit"]) - Convert.ToDecimal(drv["PreviousDebit"]);
                                else
                                    difference = Convert.ToDecimal(drv["Debit"]);
                                if (difference < 0)
                                    customerLedger.Credit = Math.Abs(difference);
                                else
                                    customerLedger.Debit = Convert.ToDecimal(difference);
                            }
                            else
                                customerLedger.Debit = Convert.ToDecimal(drv["Debit"]);
                            if (account.AccountFamilyName == "LIABILITY")
                            {
                                customerLedger.CurrentBalance = customerLedger.PreviousBalance - customerLedger.Debit + customerLedger.Credit;
                            }
                            else
                            {
                                customerLedger.CurrentBalance = customerLedger.PreviousBalance + customerLedger.Debit - customerLedger.Credit;
                            }
                        }
                    }
                    customerLedger.Posted = DateTime.Now;
                    customerLedger.PostedBy = Globals.LoggedPersonnel.PersonnelId;
                    if (lastEntry != null)
                        customerLedger.LastCustomerLedgerId = lastEntry.CustomerLedgerId;
                    customerLedger.HostBranchId = Enterprise.Controls.Globals.DefaultBranch.BranchId;
                    customerLedger.Save();
                    customer.LastCustomerLedgerId = customerLedger.CustomerLedgerId;
                    customer.Save();
                    if (customerLedger.VoucherDetailId != null)
                    {
                        VoucherDetail vDetail = VoucherDetail.GetByVoucherDetailId((int)customerLedger.VoucherDetailId);
                        vDetail.LedgerId = customerLedger.CustomerLedgerId;
                        vDetail.Save();
                    }
                    if (CustomerSubAccount != null)
                    {
                        CustomerSubAccount.CustomerLedgerId = customerLedger.CustomerLedgerId;
                        CustomerSubAccount.Save();
                    }

                    CustomerSubAccount = null;
                    customer = null;
                    customerLedger = null;
                }
                else
                {
                    if (!Convert.IsDBNull(drv["VoucherDetailId"]))
                    {
                        bool IsModified = false;
                        var customerLedger = CustomerLedger.GetByVoucherDetailId(Convert.ToInt32(drv["VoucherDetailId"]));
                        if (customerLedger.TransactionDate.Date != voucherHeader.TransactionDate.Date)
                        {
                            IsModified = true;
                            customerLedger.TransactionDate = voucherHeader.TransactionDate;
                        }
                        if (customerLedger.DocReference != voucherHeader.DocReference)
                        {
                            IsModified = true;
                            customerLedger.DocReference = voucherHeader.DocReference;
                        }
                        if (customerLedger.Remarks != remarks)
                        {
                            IsModified = true;
                            customerLedger.Remarks = remarks;
                        }
                        if (customerLedger.AccountId != account.AccountId)
                        {
                            IsModified = true;
                            customerLedger.AccountId = account.AccountId;
                        }

                        if (IsModified)
                            customerLedger.Save();

                        customerLedger = null;
                    }
                }
            }
        }

        public void UpdateProviderLedger(ref VoucherHeader voucherHeader, ref ChartOfAccount account, ref DataRowView drv, string reference, string remarks, Session session = null)
        {
            if (voucherHeader.IsApproved || voucherHeader.IsValidated || voucherHeader.IsChecked)
            {

                if (session == null)
                    session = new Session();

                decimal debitcredit = 0;
                if (!Convert.IsDBNull(drv["Credit"]))
                {
                    debitcredit += Convert.ToDecimal(drv["Credit"]);
                }
                if (!Convert.IsDBNull(drv["Debit"]))
                {
                    debitcredit += Convert.ToDecimal(drv["Debit"]);
                }

                if (debitcredit > 0)
                {
                    var provider = new Provider(session);
                    provider = provider.Load(Convert.ToInt32(drv["ProviderId"]));

                    var lastEntry = new ProviderLedger(session);
                    ProviderSubsidiaryAccount ProviderSubAccount = null;
                    ProviderSubAccount = ProviderSubsidiaryAccount.GetProviderSubsidiaryAccountByProviderIdAndAccountId(provider.ProviderId, account.AccountId, session);

                    if (ProviderSubAccount.ProviderLedgerId > 0)
                    {
                        lastEntry = lastEntry.Load(Convert.ToInt32(ProviderSubAccount.ProviderLedgerId));
                    }
                    ProviderLedger providerLedger = null;// new ProviderLedger();

                    if (!Convert.IsDBNull(drv["NewVoucherDetailId"]))
                    {
                        providerLedger = ProviderLedger.GetByVoucherDetailId(Convert.ToInt32(drv["NewVoucherDetailId"]), session);
                    }

                    if (!Convert.IsDBNull(drv["VoucherDetailId"]))
                    {
                        // providerLedger.VoucherDetailId = Convert.ToInt32(drv["VoucherDetailId"]);
                        providerLedger = ProviderLedger.GetByVoucherDetailId(Convert.ToInt32(drv["VoucherDetailId"]), session);
                    }
                    if (providerLedger == null)
                        providerLedger = new ProviderLedger(session);

                    providerLedger.AccountId = account.AccountId;
                    providerLedger.ProviderId = Convert.ToInt32(drv["ProviderId"]);
                    providerLedger.TransactionDate = voucherHeader.TransactionDate;
                    providerLedger.DocumentId = voucherHeader.DocumentId;
                    providerLedger.DocReference = reference;

                    if (!Convert.IsDBNull(drv["NewVoucherDetailId"]))
                    {
                        providerLedger.VoucherDetailId = Convert.ToInt32(drv["NewVoucherDetailId"]);
                    }

                    if (!Convert.IsDBNull(drv["VoucherDetailId"]))
                    {
                        providerLedger.VoucherDetailId = Convert.ToInt32(drv["VoucherDetailId"]);
                    }

                    if (remarks != null)
                        if (remarks.Length > 50)
                            providerLedger.Remarks = remarks.Substring(0, 50);
                        else
                            providerLedger.Remarks = remarks;

                    if (!Convert.IsDBNull(drv["Remarks"]))
                        if (Convert.ToString(drv["Remarks"]) != "")
                            providerLedger.Remarks = voucherHeader.VoucherNumber + " - " + (providerLedger.Remarks.Trim().Contains(Convert.ToString(drv["Remarks"])) ? providerLedger.Remarks.Trim() : Convert.ToString(drv["Remarks"]));

                    if (lastEntry != null)
                    {
                        providerLedger.PreviousBalance = lastEntry.CurrentBalance;
                    }
                    if (!Convert.IsDBNull(drv["Credit"]))
                    {
                        if (Convert.ToDecimal(drv["Credit"]) > 0)
                        {
                            decimal difference = 0;
                            if (!Convert.IsDBNull(drv["VoucherDetailId"]))
                            {
                                if (!Convert.IsDBNull(drv["PreviousCredit"]))
                                    difference = Convert.ToDecimal(drv["Credit"]) - Convert.ToDecimal(drv["PreviousCredit"]);
                                else
                                    difference = Convert.ToDecimal(drv["Credit"]);
                                if (difference < 0)
                                    providerLedger.Debit = Math.Abs(difference);
                                else
                                    providerLedger.Credit = Convert.ToDecimal(difference);
                            }
                            else
                                providerLedger.Credit = Convert.ToDecimal(drv["Credit"]);

                            if (account.AccountFamilyName == "LIABILITY")
                            {
                                providerLedger.CurrentBalance = providerLedger.PreviousBalance + providerLedger.Credit - providerLedger.Debit;
                            }
                            else
                            {
                                providerLedger.CurrentBalance = providerLedger.PreviousBalance - providerLedger.Credit + providerLedger.Debit;
                            }
                        }
                    }
                    if (!Convert.IsDBNull(drv["Debit"]))
                    {
                        if (Convert.ToDecimal(drv["Debit"]) > 0)
                        {
                            decimal difference = 0;
                            if (!Convert.IsDBNull(drv["VoucherDetailId"]))
                            {
                                if (!Convert.IsDBNull(drv["PreviousDebit"]))
                                    difference = Convert.ToDecimal(drv["Debit"]) - Convert.ToDecimal(drv["PreviousDebit"]);
                                else
                                    difference = Convert.ToDecimal(drv["Debit"]);
                                if (difference < 0)
                                    providerLedger.Credit = Math.Abs(difference);
                                else
                                    providerLedger.Debit = Convert.ToDecimal(difference);
                            }
                            else
                                providerLedger.Debit = Convert.ToDecimal(drv["Debit"]);
                            if (account.AccountFamilyName == "LIABILITY")
                            {
                                providerLedger.CurrentBalance = providerLedger.PreviousBalance - providerLedger.Debit + providerLedger.Credit;
                            }
                            else
                            {
                                providerLedger.CurrentBalance = providerLedger.PreviousBalance + providerLedger.Debit - providerLedger.Credit;
                            }
                        }
                    }
                    providerLedger.Posted = DateTime.Now;
                    providerLedger.PostedBy = Enterprise.Controls.Globals.LoggedPersonnel.PersonnelId;
                    if (lastEntry != null)
                        providerLedger.LastProviderLedgerId = lastEntry.ProviderLedgerId;
                    providerLedger.HostBranchId = Enterprise.Controls.Globals.DefaultBranch.BranchId;
                    providerLedger.Save();
                    provider.LastProviderLedgerId = providerLedger.ProviderLedgerId;
                    provider.Save();

                    if (providerLedger.VoucherDetailId != null)
                    {
                        VoucherDetail vDetail = VoucherDetail.GetByVoucherDetailId((int)providerLedger.VoucherDetailId);
                        vDetail.LedgerId = providerLedger.ProviderLedgerId;
                        vDetail.Save();
                    }

                    if (ProviderSubAccount != null)
                    {
                        ProviderSubAccount.ProviderLedgerId = providerLedger.ProviderLedgerId;
                        ProviderSubAccount.Save();
                    }
                    ProviderSubAccount = null;
                    provider = null;
                    providerLedger = null;
                }
                else
                {
                    if (!Convert.IsDBNull(drv["VoucherDetailId"]))
                    {
                        bool IsModified = false;
                        var providerLedger = ProviderLedger.GetByVoucherDetailId(Convert.ToInt32(drv["VoucherDetailId"]));
                        if (providerLedger.TransactionDate.Date != voucherHeader.TransactionDate.Date)
                        {
                            IsModified = true;
                            providerLedger.TransactionDate = voucherHeader.TransactionDate;
                        }
                        if (providerLedger.DocReference != voucherHeader.DocReference)
                        {
                            IsModified = true;
                            providerLedger.DocReference = voucherHeader.DocReference;
                        }
                        if (providerLedger.Remarks != remarks)
                        {
                            IsModified = true;
                            providerLedger.Remarks = remarks;
                        }
                        if (providerLedger.AccountId != account.AccountId)
                        {
                            IsModified = true;
                            providerLedger.AccountId = account.AccountId;
                        }

                        if (IsModified)
                            providerLedger.Save();

                        providerLedger = null;
                    }
                }

            }
        }

        public void UpdateMemberLedger(ref VoucherHeader voucherHeader, ref ChartOfAccount account, ref DataRowView drv, string reference, string remarks, Session session)
        {
            if (voucherHeader.IsApproved || voucherHeader.IsValidated || voucherHeader.IsChecked)
            {

                decimal debitcredit = 0;
                if (!Convert.IsDBNull(drv["Credit"]))
                {
                    debitcredit += Convert.ToDecimal(drv["Credit"]);
                }
                if (!Convert.IsDBNull(drv["Debit"]))
                {
                    debitcredit += Convert.ToDecimal(drv["Debit"]);
                }

                if (debitcredit > 0)
                {

                    Member member = Member.GetByMemberId(Convert.ToInt32(drv["MemberId"]));

                    var lastEntry = new MemberLedger();
                    MemberSubsidiaryAccount MemberSubAccount = null;
                    MemberSubAccount = MemberSubsidiaryAccount.GetByMemberIdAndAccountId(member.MemberId, account.AccountId);

                    if (MemberSubAccount.MemberLedgerId > 0)
                    {
                        lastEntry = MemberLedger.GetByMemberLedgerId(Convert.ToInt32(MemberSubAccount.MemberLedgerId));
                    }

                    var memberLedger = new MemberLedger();
                    memberLedger.AccountId = account.AccountId;
                    memberLedger.MemberId = Convert.ToInt32(drv["MemberId"]);
                    memberLedger.TransactionDate = voucherHeader.TransactionDate;
                    memberLedger.DocumentId = voucherHeader.DocumentId;
                    memberLedger.DocReference = reference;


                    if (!Convert.IsDBNull(drv["NewVoucherDetailId"]))
                    {
                        memberLedger.VoucherDetailId = Convert.ToInt32(drv["NewVoucherDetailId"]);
                    }
                    if (!Convert.IsDBNull(drv["VoucherDetailId"]))
                    {
                        memberLedger.VoucherDetailId = Convert.ToInt32(drv["VoucherDetailId"]);
                    }

                    if (remarks != null)
                        if (remarks.Length > 50)
                            memberLedger.Remarks = remarks.Substring(0, 50);
                        else
                            memberLedger.Remarks = remarks;

                    if (!Convert.IsDBNull(drv["Remarks"]))
                        if (Convert.ToString(drv["Remarks"]) != "")
                            memberLedger.Remarks = voucherHeader.VoucherNumber + " - " + (memberLedger.Remarks.Trim().Contains(Convert.ToString(drv["Remarks"])) ? memberLedger.Remarks.Trim() : Convert.ToString(drv["Remarks"]));

                    if (lastEntry != null)
                    {
                        memberLedger.PreviousBalance = lastEntry.CurrentBalance;
                    }
                    if (!Convert.IsDBNull(drv["Credit"]))
                    {
                        if (Convert.ToDecimal(drv["Credit"]) > 0)
                        {
                            decimal difference = 0;
                            if (!Convert.IsDBNull(drv["VoucherDetailId"]))
                            {
                                if (!Convert.IsDBNull(drv["PreviousCredit"]))
                                    difference = Convert.ToDecimal(drv["Credit"]) - Convert.ToDecimal(drv["PreviousCredit"]);
                                else
                                    difference = Convert.ToDecimal(drv["Credit"]);
                                if (difference < 0)
                                    memberLedger.Debit = Math.Abs(difference);
                                else
                                    memberLedger.Credit = Convert.ToDecimal(difference);
                            }
                            else
                                memberLedger.Credit = Convert.ToDecimal(drv["Credit"]);

                            if (account.AccountFamilyName == "LIABILITY")
                            {
                                memberLedger.CurrentBalance = memberLedger.PreviousBalance + memberLedger.Credit - memberLedger.Debit;
                            }
                            else
                            {
                                memberLedger.CurrentBalance = memberLedger.PreviousBalance - memberLedger.Credit + memberLedger.Debit;
                            }
                        }
                    }
                    if (!Convert.IsDBNull(drv["Debit"]))
                    {
                        if (Convert.ToDecimal(drv["Debit"]) > 0)
                        {
                            decimal difference = 0;
                            if (!Convert.IsDBNull(drv["VoucherDetailId"]))
                            {
                                if (!Convert.IsDBNull(drv["PreviousDebit"]))
                                    difference = Convert.ToDecimal(drv["Debit"]) - Convert.ToDecimal(drv["PreviousDebit"]);
                                else
                                    difference = Convert.ToDecimal(drv["Debit"]);
                                if (difference < 0)
                                    memberLedger.Credit = Math.Abs(difference);
                                else
                                    memberLedger.Debit = Convert.ToDecimal(difference);
                            }
                            else
                                memberLedger.Debit = Convert.ToDecimal(drv["Debit"]);
                            if (account.AccountFamilyName == "LIABILITY")
                            {
                                memberLedger.CurrentBalance = memberLedger.PreviousBalance - memberLedger.Debit + memberLedger.Credit;
                            }
                            else
                            {
                                memberLedger.CurrentBalance = memberLedger.PreviousBalance + memberLedger.Debit - memberLedger.Credit;
                            }
                        }
                    }
                    memberLedger.Posted = DateTime.Now;
                    memberLedger.PostedBy = person.PersonnelId;
                    if (lastEntry != null)
                        memberLedger.LastMemberLedgerId = lastEntry.MemberLedgerId;
                    memberLedger.HostBranchId = Enterprise.Controls.Globals.DefaultBranch.BranchId;
                    memberLedger.Save();
                    member.LastMemberLedgerId = memberLedger.MemberLedgerId;
                    member.Save();

                    if (memberLedger.VoucherDetailId > 0)
                    {
                        VoucherDetail vDetail = VoucherDetail.GetByVoucherDetailId((int)memberLedger.VoucherDetailId);
                        vDetail.LedgerId = memberLedger.MemberLedgerId;
                        vDetail.Save();
                    }

                    if (MemberSubAccount != null)
                    {
                        MemberSubAccount.MemberLedgerId = memberLedger.MemberLedgerId;
                        MemberSubAccount.Save();
                    }
                    MemberSubAccount = null;
                    member = null;
                    memberLedger = null;
                }
                else
                {
                    if (!Convert.IsDBNull(drv["VoucherDetailId"]))
                    {
                        bool IsModified = false;
                        var memberLedger = MemberLedger.GetByVoucherDetailId(Convert.ToInt32(drv["VoucherDetailId"]));
                        if (memberLedger.TransactionDate.Date != voucherHeader.TransactionDate.Date)
                        {
                            IsModified = true;
                            memberLedger.TransactionDate = voucherHeader.TransactionDate;
                        }
                        if (memberLedger.DocReference != voucherHeader.DocReference)
                        {
                            IsModified = true;
                            memberLedger.DocReference = voucherHeader.DocReference;
                        }
                        if (memberLedger.Remarks != remarks)
                        {
                            IsModified = true;
                            memberLedger.Remarks = remarks;
                        }
                        if (memberLedger.AccountId != account.AccountId)
                        {
                            IsModified = true;
                            memberLedger.AccountId = account.AccountId;
                        }

                        if (IsModified)
                            memberLedger.Save();

                        memberLedger = null;
                    }
                }
            }
        }

        public void UpdateSubsidiaryAccountLedger(ref VoucherHeader voucherHeader, ref ChartOfAccount account, ref DataRowView drv, string reference, string remarks, Session session)
        {
            if (voucherHeader.IsApproved || voucherHeader.IsValidated || voucherHeader.IsChecked)
            {

                decimal debitcredit = 0;
                if (!Convert.IsDBNull(drv["Credit"]))
                {
                    debitcredit += Convert.ToDecimal(drv["Credit"]);
                }
                if (!Convert.IsDBNull(drv["Debit"]))
                {
                    debitcredit += Convert.ToDecimal(drv["Debit"]);
                }

                if (debitcredit > 0)
                {

                    var subAccId = Convert.ToInt32(drv["SubsidiaryAccountId"]);
                    SubsidiaryAccount subsidiaryAccount = SubsidiaryAccount.GetBySubsidiaryAccountId(subAccId, session: session);

                    var lastEntry = new SubsidiaryAccountLedger(session);
                    // SubsidiaryAccountSubsidiaryAccount SubsidiaryAccountSubAccount = null;
                    //SubsidiaryAccountSubAccount = SubsidiaryAccountSubsidiaryAccount.GetBySubsidiaryAccountIdAndAccountId(SubsidiaryAccount.SubsidiaryAccountId, account.AccountId);

                    if (subsidiaryAccount.LastSubsidiaryAccountLedgerId > 0)
                    {
                        lastEntry = SubsidiaryAccountLedger.GetBySubsidiaryAccountLedgerId(Convert.ToInt32(subsidiaryAccount.LastSubsidiaryAccountLedgerId), session: session);
                    }

                    var subsidiaryAccountLedger = new SubsidiaryAccountLedger(session);
                    subsidiaryAccountLedger.AccountId = account.AccountId;
                    subsidiaryAccountLedger.SubsidiaryAccountId = Convert.ToInt32(drv["SubsidiaryAccountId"]);
                    subsidiaryAccountLedger.TransactionDate = voucherHeader.TransactionDate;
                    subsidiaryAccountLedger.DocumentId = voucherHeader.DocumentId;
                    subsidiaryAccountLedger.DocReference = reference;
                    if (!Convert.IsDBNull(drv["NewVoucherDetailId"]))
                        subsidiaryAccountLedger.VoucherDetailId = Convert.ToInt32(drv["NewVoucherDetailId"]);

                    if (!Convert.IsDBNull(drv["VoucherDetailId"]))
                    {
                        subsidiaryAccountLedger.VoucherDetailId = Convert.ToInt32(drv["VoucherDetailId"]);
                    }



                    if (remarks != null)
                        if (remarks.Length > 50)
                            subsidiaryAccountLedger.Remarks = remarks.Substring(0, 50);
                        else
                            subsidiaryAccountLedger.Remarks = remarks;

                    if (!Convert.IsDBNull(drv["Remarks"]))
                        if (Convert.ToString(drv["Remarks"]) != "")
                        {
                            if (!subsidiaryAccountLedger.Remarks.Contains(voucherHeader.VoucherNumber))
                                subsidiaryAccountLedger.Remarks = voucherHeader.VoucherNumber + " - " + (subsidiaryAccountLedger.Remarks.Trim().Contains(Convert.ToString(drv["Remarks"])) ? subsidiaryAccountLedger.Remarks.Trim() : Convert.ToString(drv["Remarks"]));
                        }

                    if (lastEntry != null)
                    {
                        subsidiaryAccountLedger.PreviousBalance = lastEntry.CurrentBalance;
                    }
                    if (!Convert.IsDBNull(drv["Credit"]))
                    {
                        if (Convert.ToDecimal(drv["Credit"]) > 0)
                        {
                            decimal difference = 0;
                            if (!Convert.IsDBNull(drv["VoucherDetailId"]))
                            {
                                if (!Convert.IsDBNull(drv["PreviousCredit"]))
                                    difference = Convert.ToDecimal(drv["Credit"]) - Convert.ToDecimal(drv["PreviousCredit"]);
                                else
                                    difference = Convert.ToDecimal(drv["Credit"]);
                                if (difference < 0)
                                    subsidiaryAccountLedger.Debit = Math.Abs(difference);
                                else
                                    subsidiaryAccountLedger.Credit = Convert.ToDecimal(difference);
                            }
                            else
                                subsidiaryAccountLedger.Credit = Convert.ToDecimal(drv["Credit"]);

                            if (account.AccountFamilyName == "LIABILITY")
                            {
                                subsidiaryAccountLedger.CurrentBalance = subsidiaryAccountLedger.PreviousBalance + subsidiaryAccountLedger.Credit - subsidiaryAccountLedger.Debit;
                            }
                            else
                            {
                                subsidiaryAccountLedger.CurrentBalance = subsidiaryAccountLedger.PreviousBalance - subsidiaryAccountLedger.Credit + subsidiaryAccountLedger.Debit;
                            }
                        }
                    }
                    if (!Convert.IsDBNull(drv["Debit"]))
                    {
                        if (Convert.ToDecimal(drv["Debit"]) > 0)
                        {
                            decimal difference = 0;
                            if (!Convert.IsDBNull(drv["VoucherDetailId"]))
                            {
                                if (!Convert.IsDBNull(drv["PreviousDebit"]))
                                    difference = Convert.ToDecimal(drv["Debit"]) - Convert.ToDecimal(drv["PreviousDebit"]);
                                else
                                    difference = Convert.ToDecimal(drv["Debit"]);
                                if (difference < 0)
                                    subsidiaryAccountLedger.Credit = Math.Abs(difference);
                                else
                                    subsidiaryAccountLedger.Debit = Convert.ToDecimal(difference);
                            }
                            else
                                subsidiaryAccountLedger.Debit = Convert.ToDecimal(drv["Debit"]);
                            if (account.AccountFamilyName == "LIABILITY")
                            {
                                subsidiaryAccountLedger.CurrentBalance = subsidiaryAccountLedger.PreviousBalance - subsidiaryAccountLedger.Debit + subsidiaryAccountLedger.Credit;
                            }
                            else
                            {
                                subsidiaryAccountLedger.CurrentBalance = subsidiaryAccountLedger.PreviousBalance + subsidiaryAccountLedger.Debit - subsidiaryAccountLedger.Credit;
                            }
                        }
                    }

                    subsidiaryAccountLedger.Posted = DateTime.Now;
                    subsidiaryAccountLedger.PostedBy = Enterprise.Controls.Globals.LoggedPersonnel.PersonnelId;
                    if (lastEntry != null)
                        subsidiaryAccountLedger.LastSubsidiaryAccountLedgerId = lastEntry.SubsidiaryAccountLedgerId;

                    subsidiaryAccountLedger.HostBranchId = Enterprise.Controls.Globals.DefaultBranch.BranchId;
                    subsidiaryAccountLedger.Save();

                    if (subsidiaryAccountLedger.VoucherDetailId != null)
                    {
                        VoucherDetail vDetail = VoucherDetail.GetByVoucherDetailId((int)subsidiaryAccountLedger.VoucherDetailId);
                        vDetail.LedgerId = subsidiaryAccountLedger.SubsidiaryAccountLedgerId;
                        vDetail.Save();
                    }

                    subsidiaryAccount.LastSubsidiaryAccountLedgerId = subsidiaryAccountLedger.SubsidiaryAccountLedgerId;
                    subsidiaryAccount.Save();


                    //SubsidiaryAccountSubAccount = null;
                    subsidiaryAccount = null;
                    subsidiaryAccountLedger = null;
                }
                else
                {
                    if (!Convert.IsDBNull(drv["VoucherDetailId"]))
                    {
                        bool IsModified = false;
                        var subsidiaryAccountLedger = SubsidiaryAccountLedger.GetByVoucherDetailId(Convert.ToInt32(drv["VoucherDetailId"]), session: session);
                        if (subsidiaryAccountLedger.TransactionDate.Date != voucherHeader.TransactionDate.Date)
                        {
                            IsModified = true;
                            subsidiaryAccountLedger.TransactionDate = voucherHeader.TransactionDate;
                        }
                        if (subsidiaryAccountLedger.DocReference != voucherHeader.DocReference)
                        {
                            IsModified = true;
                            subsidiaryAccountLedger.DocReference = voucherHeader.DocReference;
                        }
                        if (subsidiaryAccountLedger.Remarks != remarks)
                        {
                            IsModified = true;
                            subsidiaryAccountLedger.Remarks = remarks;
                        }
                        if (subsidiaryAccountLedger.AccountId != account.AccountId)
                        {
                            IsModified = true;
                            subsidiaryAccountLedger.AccountId = account.AccountId;
                        }

                        if (IsModified)
                            subsidiaryAccountLedger.Save();

                        subsidiaryAccountLedger = null;
                    }
                }
            }
        }

        public void UpdateBranchLedger(ref VoucherHeader voucherHeader, ref ChartOfAccount account, ref DataRowView drv, string reference, string remarks, Session session)
        {
            if (voucherHeader.IsApproved || voucherHeader.IsValidated || voucherHeader.IsChecked)
            {
                decimal debitcredit = 0;
                if (!Convert.IsDBNull(drv["Credit"]))
                {
                    debitcredit += Convert.ToDecimal(drv["Credit"]);
                }
                if (!Convert.IsDBNull(drv["Debit"]))
                {
                    debitcredit += Convert.ToDecimal(drv["Debit"]);
                }

                if (debitcredit > 0)
                {
                    var branch = new Branch(session);
                    branch = Branch.GetByBranchId(Convert.ToInt32(drv["BranchId"]), session: session);

                    var lastEntry = new Enterprise.Types.GeneratedTypes.XPO.BranchLedger(session);
                    Enterprise.Types.GeneratedTypes.XPO.BranchSubsidiaryAccount BranchSubAccount = null;
                    BranchSubAccount = Enterprise.Types.GeneratedTypes.XPO.BranchSubsidiaryAccount.GetBranchSubsidiaryAccountByBranchIdAndAccountId(branch.BranchId, account.AccountId, session: session);

                    if (BranchSubAccount.BranchLedgerId > 0)
                    {
                        lastEntry = Enterprise.Types.GeneratedTypes.XPO.BranchLedger.GetByBranchLedgerId(Convert.ToInt32(BranchSubAccount.BranchLedgerId), session: session);
                    }

                    var branchLedger = new Enterprise.Types.GeneratedTypes.XPO.BranchLedger(session);
                    branchLedger.AccountId = account.AccountId;
                    branchLedger.BranchId = Convert.ToInt32(drv["BranchId"]);
                    branchLedger.TransactionDate = voucherHeader.TransactionDate;
                    branchLedger.DocumentId = voucherHeader.DocumentId;
                    branchLedger.DocReference = reference;

                    if (!Convert.IsDBNull(drv["NewVoucherDetailId"]))
                    {
                        branchLedger.VoucherDetailId = Convert.ToInt32(drv["NewVoucherDetailId"]);
                    }
                    if (!Convert.IsDBNull(drv["VoucherDetailId"]))
                    {
                        branchLedger.VoucherDetailId = Convert.ToInt32(drv["VoucherDetailId"]);
                    }

                    if (remarks != null)
                        if (remarks.Length > 50)
                            branchLedger.Remarks = remarks.Substring(0, 50);
                        else
                            branchLedger.Remarks = remarks;

                    if (!Convert.IsDBNull(drv["Remarks"]))
                        if (Convert.ToString(drv["Remarks"]) != "")
                            branchLedger.Remarks = voucherHeader.VoucherNumber + " - " + (branchLedger.Remarks.Trim().Contains(Convert.ToString(drv["Remarks"])) ? branchLedger.Remarks.Trim() : Convert.ToString(drv["Remarks"]));

                    if (lastEntry != null)
                    {
                        branchLedger.PreviousBalance = lastEntry.CurrentBalance;
                    }

                    if (!Convert.IsDBNull(drv["Credit"]))
                    {
                        if (Convert.ToDecimal(drv["Credit"]) > 0)
                        {
                            decimal difference = 0;
                            if (!Convert.IsDBNull(drv["VoucherDetailId"]))
                            {
                                if (!Convert.IsDBNull(drv["PreviousCredit"]))
                                    difference = Convert.ToDecimal(drv["Credit"]) - Convert.ToDecimal(drv["PreviousCredit"]);
                                else
                                    difference = Convert.ToDecimal(drv["Credit"]);
                                if (difference < 0)
                                    branchLedger.Debit = Math.Abs(difference);
                                else
                                    branchLedger.Credit = Convert.ToDecimal(difference);
                            }
                            else
                                branchLedger.Credit = Convert.ToDecimal(drv["Credit"]);

                            if (account.AccountFamilyName == "LIABILITY")
                            {
                                branchLedger.CurrentBalance = branchLedger.PreviousBalance + branchLedger.Credit - branchLedger.Debit;
                            }
                            else
                            {
                                branchLedger.CurrentBalance = branchLedger.PreviousBalance - branchLedger.Credit + branchLedger.Debit;
                            }
                        }
                    }
                    if (!Convert.IsDBNull(drv["Debit"]))
                    {
                        if (Convert.ToDecimal(drv["Debit"]) > 0)
                        {
                            decimal difference = 0;
                            if (!Convert.IsDBNull(drv["VoucherDetailId"]))
                            {
                                if (!Convert.IsDBNull(drv["PreviousDebit"]))
                                    difference = Convert.ToDecimal(drv["Debit"]) - Convert.ToDecimal(drv["PreviousDebit"]);
                                else
                                    difference = Convert.ToDecimal(drv["Debit"]);
                                if (difference < 0)
                                    branchLedger.Credit = Math.Abs(difference);
                                else
                                    branchLedger.Debit = Convert.ToDecimal(difference);
                            }
                            else
                                branchLedger.Debit = Convert.ToDecimal(drv["Debit"]);
                            if (account.AccountFamilyName == "LIABILITY")
                            {
                                branchLedger.CurrentBalance = branchLedger.PreviousBalance - branchLedger.Debit + branchLedger.Credit;
                            }
                            else
                            {
                                branchLedger.CurrentBalance = branchLedger.PreviousBalance + branchLedger.Debit - branchLedger.Credit;
                            }
                        }
                    }
                    branchLedger.Posted = DateTime.Now;
                    branchLedger.PostedBy = person.PersonnelId;
                    branchLedger.HostBranchId = Enterprise.Controls.Globals.DefaultBranch.BranchId;
                    if (lastEntry != null)
                        branchLedger.LastBranchLedgerId = lastEntry.BranchLedgerId;
                    branchLedger.Save();
                    branch.LastBranchLedgerId = branchLedger.BranchLedgerId;
                    branch.Save();

                    if (branchLedger.VoucherDetailId != null)
                    {
                        VoucherDetail vDetail = VoucherDetail.GetByVoucherDetailId((int)branchLedger.VoucherDetailId);
                        vDetail.LedgerId = branchLedger.BranchLedgerId;
                        vDetail.Save();
                    }
                    if (BranchSubAccount != null)
                    {
                        BranchSubAccount.BranchLedgerId = branchLedger.BranchLedgerId;
                        BranchSubAccount.Save();
                    }
                    BranchSubAccount = null;
                    branch = null;
                    branchLedger = null;
                }
                else
                {
                    if (!Convert.IsDBNull(drv["VoucherDetailId"]))
                    {
                        bool IsModified = false;
                        var branchLedger = BranchLedger.GetByVoucherDetailId(Convert.ToInt32(drv["VoucherDetailId"]), session: session);
                        if (branchLedger.TransactionDate.Date != voucherHeader.TransactionDate.Date)
                        {
                            IsModified = true;
                            branchLedger.TransactionDate = voucherHeader.TransactionDate;
                        }
                        if (branchLedger.DocReference != voucherHeader.DocReference)
                        {
                            IsModified = true;
                            branchLedger.DocReference = voucherHeader.DocReference;
                        }
                        if (branchLedger.Remarks != remarks)
                        {
                            IsModified = true;
                            branchLedger.Remarks = remarks;
                        }
                        if (branchLedger.AccountId != account.AccountId)
                        {
                            IsModified = true;
                            branchLedger.AccountId = account.AccountId;
                        }

                        if (IsModified)
                            branchLedger.Save();

                        branchLedger = null;
                    }
                }

            }
        }

        */

        #endregion

     
        
        #region "static Ledger Update Methods"


        public static void UpdateOtherLedgers(ref VoucherHeader voucherHeader, VoucherDetail drv, string reference, string remarks, Session session = null)
        {
            if (voucherHeader.IsApproved || voucherHeader.IsValidated || voucherHeader.IsChecked || voucherHeader.IsPaid)
            {

                if (session == null)
                    session = new Session();

                // person = Tag as Personnel;
                var account = ChartOfAccount.GetByAccountId(drv.AccountId, session: session);
                if (account != null)
                    if (account.HasSubsidiary)
                    {
                        if (account.IsSLContacts)
                        {
                            if (drv.ContactId != null)
                            {
                                Enterprise.Controls.xctlAccountDetails.UpdateContactLedger(ref voucherHeader, drv, reference, remarks, account: account, session: session);
                            }
                        }

                        if (account.IsSLPersonnel)
                        {
                            if (drv.PersonnelId != null)
                            {
                                Enterprise.Controls.xctlAccountDetails.UpdatePersonnelLedger(ref voucherHeader, drv, reference, remarks, account: account, session: session);
                            }
                        }

                        if (account.IsSLCustomers)
                        {
                            if (drv.CustomerId != null)
                            {
                                Enterprise.Controls.xctlAccountDetails.UpdateCustomerLedger(ref voucherHeader, drv, reference, remarks, account: account, session: session);
                            }
                        }

                        if (account.IsSLProviders)
                            if (drv.ProviderId != null)
                            {
                                Enterprise.Controls.xctlAccountDetails.UpdateProviderLedger(ref voucherHeader, drv, reference, remarks, account: account, session: session);
                            }

                        if (account.IsSLMembers)
                            if (drv.MemberId != null)
                            {
                                Enterprise.Controls.xctlAccountDetails.UpdateMemberLedger(ref voucherHeader, drv, reference, remarks, account: account, session: session);
                            }

                        if (account.IsSLBranch)
                            if (drv.BranchId != null)
                            {
                                Enterprise.Controls.xctlAccountDetails.UpdateBranchLedger(ref voucherHeader, drv, reference, remarks, account: account, session: session);
                            }

                        if (drv.SubsidiaryAccountId != null)
                        {
                            Enterprise.Controls.xctlAccountDetails.UpdateSubsidiaryAccountLedger(ref voucherHeader, drv, reference, remarks, account: account, session: session);
                        }

                    }
            }
        }

        public static void UpdateProviderLedger(ref VoucherHeader voucherHeader, VoucherDetail drv, string reference, string remarks, Session session = null, ChartOfAccount account = null)
        {
            if (voucherHeader.IsApproved || voucherHeader.IsValidated || voucherHeader.IsChecked || voucherHeader.IsPaid)
            {
                if (session == null)
                    session = new Session();

                DocumentInfoView voucherDocInfo = DocumentInfoView.GetByDocumentId(voucherHeader.DocumentId);

                if (account == null)
                    account = ChartOfAccount.GetByAccountId(drv.AccountId);

                decimal debitcredit = 0;
                if (drv.Credit > 0)
                {
                    debitcredit += Convert.ToDecimal(drv.Credit);
                }
                if (drv.Debit > 0)
                {
                    debitcredit += Convert.ToDecimal(drv.Debit);
                }

                if (debitcredit > 0)
                {
                    bool IsEdit = false;
                    var provider = new Provider();
                    provider = provider.Load(Convert.ToInt32(drv.ProviderId));
                    if (provider != null)
                    {
                        var lastEntry = new ProviderLedger();
                        ProviderSubsidiaryAccount ProviderSubAccount = null;
                        ProviderSubAccount = ProviderSubsidiaryAccount.GetByProviderIdAndAccountId(provider.ProviderId, account.AccountId);

                        if (ProviderSubAccount.ProviderLedgerId > 0)
                        {
                            lastEntry = lastEntry.Load(Convert.ToInt32(ProviderSubAccount.ProviderLedgerId));
                        }

                        ProviderLedger providerLedger = null;
                        if (drv.VoucherDetailId > 0)
                        {
                            providerLedger = ProviderLedger.GetByVoucherDetailId(drv.VoucherDetailId, session);
                            if (providerLedger != null)
                            {
                                IsEdit = true;
                                lastEntry = lastEntry.Load(Convert.ToInt32(providerLedger.LastProviderLedgerId));
                            }
                        }
                        if (providerLedger == null)
                        {
                            providerLedger = new ProviderLedger();
                            providerLedger.VoucherDetailId = drv.VoucherDetailId;
                        }

                        providerLedger.AccountId = account.AccountId;
                        providerLedger.ProviderId = Convert.ToInt32(drv.ProviderId);
                        providerLedger.TransactionDate = voucherHeader.TransactionDate;
                        providerLedger.DocumentId = voucherHeader.DocumentId;
                        providerLedger.DocReference = reference;

                        providerLedger.VoucherDetailId = Convert.ToInt32(drv.VoucherDetailId);

                        if (remarks != null)
                            //if (remarks.Length > 50)
                            //    providerLedger.Remarks = remarks.Substring(0, 50);
                            //else
                                providerLedger.Remarks = remarks;

                        if (drv.Remarks != string.Empty)
                            if (Convert.ToString(drv.Remarks) != null)
                                providerLedger.Remarks = voucherDocInfo.DocNo + "/" + providerLedger.Remarks != null ? providerLedger.Remarks.Trim() : "" + drv.Remarks != null ? " - " + Convert.ToString(drv.Remarks) : "";

                        if (lastEntry != null)
                        {
                            providerLedger.PreviousBalance = lastEntry.CurrentBalance;
                        }
                        if (drv.Credit > 0)
                        {
                            if (Convert.ToDecimal(drv.Credit) > 0)
                            {
                                //decimal difference = 0;
                                //if (!Convert.IsDBNull(drv.VoucherDetailId))
                                //{
                                //    if (!Convert.IsDBNull(drv.PreviousCredit))
                                //        difference = Convert.ToDecimal(drv.Credit) - Convert.ToDecimal(drv.PreviousCredit);
                                //    else
                                //        difference = Convert.ToDecimal(drv.Credit);
                                //    if (difference < 0)
                                //        providerLedger.Debit = Math.Abs(difference);
                                //    else
                                //        providerLedger.Credit = Convert.ToDecimal(difference);
                                //}
                                //else
                                providerLedger.Credit = Convert.ToDecimal(drv.Credit);

                                if (account.AccountFamilyName == "LIABILITY")
                                {
                                    providerLedger.CurrentBalance = providerLedger.PreviousBalance + providerLedger.Credit - providerLedger.Debit;
                                }
                                else
                                {
                                    providerLedger.CurrentBalance = providerLedger.PreviousBalance - providerLedger.Credit + providerLedger.Debit;
                                }
                            }
                        }
                        if (drv.Debit > 0)
                        {
                            if (Convert.ToDecimal(drv.Debit) > 0)
                            {
                                //decimal difference = 0;
                                //if (!Convert.IsDBNull(drv.VoucherDetailId))
                                //{
                                //    if (!Convert.IsDBNull(drv.PreviousDebit))
                                //        difference = Convert.ToDecimal(drv.Debit) - Convert.ToDecimal(drv.PreviousDebit);
                                //    else
                                //        difference = Convert.ToDecimal(drv.Debit);
                                //    if (difference < 0)
                                //        providerLedger.Credit = Math.Abs(difference);
                                //    else
                                //        providerLedger.Debit = Convert.ToDecimal(difference);
                                //}
                                //else
                                providerLedger.Debit = Convert.ToDecimal(drv.Debit);
                                if (account.AccountFamilyName == "LIABILITY")
                                {
                                    providerLedger.CurrentBalance = providerLedger.PreviousBalance - providerLedger.Debit + providerLedger.Credit;
                                }
                                else
                                {
                                    providerLedger.CurrentBalance = providerLedger.PreviousBalance + providerLedger.Debit - providerLedger.Credit;
                                }
                            }
                        }
                        providerLedger.Posted = DateTime.Now;
                        providerLedger.PostedBy = Enterprise.Controls.Globals.LoggedPersonnel.PersonnelId;
                        if (lastEntry != null)
                            providerLedger.LastProviderLedgerId = lastEntry.ProviderLedgerId;

                        providerLedger.HostBranchId = voucherHeader.HostBranchId; // Enterprise.Controls.Globals.DefaultBranch.BranchId;
                        providerLedger.Save();
                        providerLedger.Reload();
                        if (IsEdit)
                            ProviderLedger.UpdateProviderLedgerBalance(providerLedger);
                        provider.LastProviderLedgerId = providerLedger.ProviderLedgerId;
                        provider.Save();
                        provider.Reload();

                        if (providerLedger.VoucherDetailId != null)
                        {
                            VoucherDetail vDetail = VoucherDetail.GetByVoucherDetailId((int)providerLedger.VoucherDetailId);
                            vDetail.LedgerId = providerLedger.ProviderLedgerId;
                            vDetail.Save();
                            vDetail.Reload();
                        }

                        if (ProviderSubAccount != null)
                        {
                            if (IsEdit)
                                ProviderSubAccount.Reload();
                            ProviderSubAccount.ProviderLedgerId = providerLedger.ProviderLedgerId;
                            ProviderSubAccount.Save();
                            ProviderSubAccount.Reload();
                        }
                        ProviderSubAccount = null;
                        provider = null;
                        providerLedger = null;
                    }
                }
                else
                {
                    if (drv.VoucherDetailId > 0)
                    {
                        bool IsModified = false;
                        var providerLedger = ProviderLedger.GetByVoucherDetailId(Convert.ToInt32(drv.VoucherDetailId));
                        if (providerLedger != null)
                        {
                            if (providerLedger.TransactionDate.Date != voucherHeader.TransactionDate.Date)
                            {
                                IsModified = true;
                                providerLedger.TransactionDate = voucherHeader.TransactionDate;
                            }
                            if (providerLedger.DocReference != voucherHeader.DocReference)
                            {
                                IsModified = true;
                                providerLedger.DocReference = voucherHeader.DocReference;
                            }
                            if (providerLedger.Remarks != remarks)
                            {
                                IsModified = true;
                                providerLedger.Remarks = remarks;
                            }
                            if (providerLedger.AccountId != account.AccountId)
                            {
                                IsModified = true;
                                providerLedger.AccountId = account.AccountId;
                            }

                            if (IsModified)
                            {
                                providerLedger.Save();
                                providerLedger.Reload();
                            }

                            providerLedger = null;
                        }
                    }
                }
            }
        }
        public static void UpdateCustomerLedger(ref VoucherHeader voucherHeader, VoucherDetail drv, string reference, string remarks, Session session, ChartOfAccount account = null)
        {
            if (voucherHeader.IsApproved || voucherHeader.IsValidated || voucherHeader.IsChecked || voucherHeader.IsPaid)
            {
                DocumentInfoView voucherDocInfo = DocumentInfoView.GetByDocumentId(voucherHeader.DocumentId);

                if (account == null)
                    account = ChartOfAccount.GetByAccountId(drv.AccountId);

                decimal debitcredit = 0;
                if (drv.Credit > 0)
                {
                    debitcredit += Convert.ToDecimal(drv.Credit);
                }
                if (drv.Debit > 0)
                {
                    debitcredit += Convert.ToDecimal(drv.Debit);
                }

                if (debitcredit > 0)
                {
                    bool IsEdit = false;
                    var customer = new Customer();
                    customer = Customer.GetByCustomerId(Convert.ToInt32(drv.CustomerId));

                    var lastEntry = new CustomerLedger();
                    CustomerSubsidiaryAccount CustomerSubAccount = null;
                    CustomerSubAccount = CustomerSubsidiaryAccount.GetByCustomerIdAndAccountId(customer.CustomerId, account.AccountId);

                    if (CustomerSubAccount.CustomerLedgerId > 0)
                    {
                        lastEntry = CustomerLedger.GetByCustomerLedgerId(Convert.ToInt32(CustomerSubAccount.CustomerLedgerId));
                    }
                    CustomerLedger customerLedger = null;
                    if (drv.VoucherDetailId > 0)
                    {
                        customerLedger = CustomerLedger.GetByVoucherDetailId(drv.VoucherDetailId, session);
                        if (customerLedger != null)
                        {
                            IsEdit = true;
                            lastEntry = CustomerLedger.GetByCustomerLedgerId(Convert.ToInt32(customerLedger.LastCustomerLedgerId));
                        }
                    }

                    if (customerLedger == null)
                    {
                        customerLedger = new CustomerLedger(session);
                        customerLedger.VoucherDetailId = drv.VoucherDetailId;
                    }

                    customerLedger.AccountId = drv.AccountId;
                    customerLedger.CustomerId = Convert.ToInt32(drv.CustomerId);
                    customerLedger.TransactionDate = voucherHeader.TransactionDate;
                    customerLedger.DocumentId = voucherHeader.DocumentId;
                    customerLedger.DocReference = reference;

                    customerLedger.VoucherDetailId = Convert.ToInt32(drv.VoucherDetailId);

                    if (remarks != null)
                        //if (remarks.Length > 50)
                        //    customerLedger.Remarks = remarks.Substring(0, 50);
                        //else
                            customerLedger.Remarks = remarks;

                    if (drv.Remarks != string.Empty)
                        if (Convert.ToString(drv.Remarks) != null)
                            customerLedger.Remarks = voucherDocInfo.DocNo + customerLedger.Remarks != null ? "/" + customerLedger.Remarks.Trim() : "" + drv.Remarks != string.Empty ? " - " + Convert.ToString(drv.Remarks) : "";
                        else
                        {
                            string txt = "";
                            if (customerLedger.Remarks != null)
                                txt = "/" + customerLedger.Remarks.Trim();

                            customerLedger.Remarks = voucherDocInfo.DocNo + txt;
                        }
                    if (lastEntry != null)
                    {
                        customerLedger.PreviousBalance = lastEntry.CurrentBalance;
                    }

                    if (drv.Credit > 0)
                    {
                        if (Convert.ToDecimal(drv.Credit) > 0)
                        {
                            //decimal difference = 0;
                            //if (!Convert.IsDBNull(drv.VoucherDetailId))
                            //{
                            //    if (!Convert.IsDBNull(drv.PreviousCredit))
                            //        difference = Convert.ToDecimal(drv.Credit) - Convert.ToDecimal(drv.PreviousCredit);
                            //    else
                            //        difference = Convert.ToDecimal(drv.Credit);
                            //    if (difference < 0)
                            //        customerLedger.Debit = Math.Abs(difference);
                            //    else
                            //        customerLedger.Credit = Convert.ToDecimal(difference);
                            //}
                            //else
                            customerLedger.Credit = Convert.ToDecimal(drv.Credit);

                            if (account.AccountFamilyName == "LIABILITY")
                            {
                                customerLedger.CurrentBalance = customerLedger.PreviousBalance + customerLedger.Credit - customerLedger.Debit;
                            }
                            else
                            {
                                customerLedger.CurrentBalance = customerLedger.PreviousBalance - customerLedger.Credit + customerLedger.Debit;
                            }
                        }
                    }
                    if (drv.Debit > 0)
                    {
                        if (Convert.ToDecimal(drv.Debit) > 0)
                        {
                            //decimal difference = 0;
                            //if (!Convert.IsDBNull(drv.VoucherDetailId))
                            //{
                            //    if (!Convert.IsDBNull(drv.PreviousDebit))
                            //        difference = Convert.ToDecimal(drv.Debit) - Convert.ToDecimal(drv.PreviousDebit);
                            //    else
                            //        difference = Convert.ToDecimal(drv.Debit);
                            //    if (difference < 0)
                            //        customerLedger.Credit = Math.Abs(difference);
                            //    else
                            //        customerLedger.Debit = Convert.ToDecimal(difference);
                            //}
                            //else
                            customerLedger.Debit = Convert.ToDecimal(drv.Debit);
                            if (account.AccountFamilyName == "LIABILITY")
                            {
                                customerLedger.CurrentBalance = customerLedger.PreviousBalance - customerLedger.Debit + customerLedger.Credit;
                            }
                            else
                            {
                                customerLedger.CurrentBalance = customerLedger.PreviousBalance + customerLedger.Debit - customerLedger.Credit;
                            }
                        }
                    }
                    customerLedger.Posted = DateTime.Now;
                    customerLedger.PostedBy = Enterprise.Controls.Globals.LoggedPersonnel.PersonnelId;
                    if (lastEntry != null)
                        customerLedger.LastCustomerLedgerId = lastEntry.CustomerLedgerId;

                    customerLedger.HostBranchId = voucherHeader.HostBranchId; // Enterprise.Controls.Globals.DefaultBranch.BranchId;
                    customerLedger.Save();
                    customerLedger.Reload();

                    if (IsEdit)
                        CustomerLedger.UpdateCustomerLedgerBalance(customerLedger, session);

                    customer.LastCustomerLedgerId = customerLedger.CustomerLedgerId;
                    customer.Save();
                    customer.Reload();

                    if (customerLedger.VoucherDetailId != null)
                    {
                        VoucherDetail vDetail = VoucherDetail.GetByVoucherDetailId((int)customerLedger.VoucherDetailId);
                        vDetail.LedgerId = customerLedger.CustomerLedgerId;
                        vDetail.Save();
                        vDetail.Reload();
                    }

                    if (CustomerSubAccount != null)
                    {
                        if (IsEdit)
                            CustomerSubAccount.Reload();
                        CustomerSubAccount.CustomerLedgerId = customerLedger.CustomerLedgerId;
                        CustomerSubAccount.Save();
                        CustomerSubAccount.Reload();
                    }
                    CustomerSubAccount = null;
                    customer = null;
                    customerLedger = null;
                }
                else
                {
                    if (drv.VoucherDetailId > 0)
                    {
                        bool IsModified = false;
                        var customerLedger = CustomerLedger.GetByVoucherDetailId(Convert.ToInt32(drv.VoucherDetailId));
                        if (customerLedger != null)
                        {
                            if (customerLedger.TransactionDate.Date != voucherHeader.TransactionDate.Date)
                            {
                                IsModified = true;
                                customerLedger.TransactionDate = voucherHeader.TransactionDate;
                            }
                            if (customerLedger.DocReference != voucherHeader.DocReference)
                            {
                                IsModified = true;
                                customerLedger.DocReference = voucherHeader.DocReference;
                            }
                            if (customerLedger.Remarks != remarks)
                            {
                                IsModified = true;
                                customerLedger.Remarks = remarks;
                            }
                            if (customerLedger.AccountId != account.AccountId)
                            {
                                IsModified = true;
                                customerLedger.AccountId = account.AccountId;
                            }

                            if (IsModified)
                            {
                                customerLedger.Save();
                                customerLedger.Reload();
                            }

                            customerLedger = null;
                        }
                    }
                }
            }
        }
        public static void UpdateContactLedger(ref VoucherHeader voucherHeader, VoucherDetail drv, string reference, string remarks, Session session, ChartOfAccount account = null)
        {
            if (voucherHeader.IsApproved || voucherHeader.IsValidated || voucherHeader.IsChecked || voucherHeader.IsPaid)
            {
                DocumentInfoView voucherDocInfo = DocumentInfoView.GetByDocumentId(voucherHeader.DocumentId);

                if (account == null)
                    account = ChartOfAccount.GetByAccountId(drv.AccountId);
                decimal debitcredit = 0;
                if (drv.Credit > 0)
                {
                    debitcredit += Convert.ToDecimal(drv.Credit);
                }
                if (drv.Debit > 0)
                {
                    debitcredit += Convert.ToDecimal(drv.Debit);
                }

                if (debitcredit > 0)
                {
                    bool IsEdit = false;
                    var contact = new Contact();
                    contact = Contact.GetByContactId(Convert.ToInt32(drv.ContactId), session: session);

                    var lastEntry = new ContactLedger(session);
                    ContactSubsidiaryAccount ContactSubAccount = null;
                    ContactSubAccount = ContactSubsidiaryAccount.GetByContactIdAndAccountId(contact.ContactId, account.AccountId, session: session);

                    if (ContactSubAccount.ContactLedgerId > 0)
                    {
                        lastEntry = lastEntry.Load(Convert.ToInt32(ContactSubAccount.ContactLedgerId));
                    }

                    ContactLedger contactLedger = null;
                    if (drv.VoucherDetailId > 0)
                    {
                        contactLedger = ContactLedger.GetByVoucherDetailId(drv.VoucherDetailId, session);
                        if (contactLedger != null)
                        {
                            IsEdit = true;
                            lastEntry = lastEntry.Load(Convert.ToInt32(contactLedger.LastContactLedgerId));
                        }
                    }
                    if (contactLedger == null)
                    {
                        contactLedger = new ContactLedger(session);
                        contactLedger.VoucherDetailId = drv.VoucherDetailId;
                    }

                    contactLedger.AccountId = drv.AccountId;
                    contactLedger.ContactId = Convert.ToInt32(drv.ContactId);
                    contactLedger.TransactionDate = voucherHeader.TransactionDate;
                    contactLedger.DocumentId = voucherHeader.DocumentId;
                    contactLedger.DocReference = reference;

                    contactLedger.VoucherDetailId = Convert.ToInt32(drv.VoucherDetailId);

                    if (remarks != null)
                        //if (remarks.Length > 50)
                        //    contactLedger.Remarks = remarks.Substring(0, 50);
                        //else
                            contactLedger.Remarks = remarks;

                    if (drv.Remarks != string.Empty)
                        if (Convert.ToString(drv.Remarks) != null)
                            contactLedger.Remarks = voucherDocInfo.DocNo + contactLedger.Remarks != null ? "/" + contactLedger.Remarks.Trim() : "" + drv.Remarks != string.Empty ? " - " + Convert.ToString(drv.Remarks) : "";
                        else
                        {
                            string txt = "";
                            if (contactLedger.Remarks != null)
                                txt = "/" + contactLedger.Remarks.Trim();

                            contactLedger.Remarks = voucherDocInfo.DocNo + txt;
                        }
                    if (lastEntry != null)
                    {
                        contactLedger.PreviousBalance = lastEntry.CurrentBalance;
                    }

                    if (drv.Credit > 0)
                    {
                        if (Convert.ToDecimal(drv.Credit) > 0)
                        {
                            //decimal difference = 0;
                            //if (!Convert.IsDBNull(drv.VoucherDetailId))
                            //{
                            //    if (!Convert.IsDBNull(drv.PreviousCredit))
                            //        difference = Convert.ToDecimal(drv.Credit) - Convert.ToDecimal(drv.PreviousCredit);
                            //    else
                            //        difference = Convert.ToDecimal(drv.Credit);
                            //    if (difference < 0)
                            //        contactLedger.Debit = Math.Abs(difference);
                            //    else
                            //        contactLedger.Credit = Convert.ToDecimal(difference);
                            //}
                            //else
                            contactLedger.Credit = Convert.ToDecimal(drv.Credit);

                            if (account.AccountFamilyName == "LIABILITY")
                            {
                                contactLedger.CurrentBalance = contactLedger.PreviousBalance + contactLedger.Credit - contactLedger.Debit;
                            }
                            else
                            {
                                contactLedger.CurrentBalance = contactLedger.PreviousBalance - contactLedger.Credit + contactLedger.Debit;
                            }
                        }
                    }
                    if (drv.Debit > 0)
                    {
                        if (Convert.ToDecimal(drv.Debit) > 0)
                        {
                            //decimal difference = 0;
                            //if (!Convert.IsDBNull(drv.VoucherDetailId))
                            //{
                            //    if (!Convert.IsDBNull(drv.PreviousDebit))
                            //        difference = Convert.ToDecimal(drv.Debit) - Convert.ToDecimal(drv.PreviousDebit);
                            //    else
                            //        difference = Convert.ToDecimal(drv.Debit);
                            //    if (difference < 0)
                            //        contactLedger.Credit = Math.Abs(difference);
                            //    else
                            //        contactLedger.Debit = Convert.ToDecimal(difference);
                            //}
                            //else
                            contactLedger.Debit = Convert.ToDecimal(drv.Debit);
                            if (account.AccountFamilyName == "LIABILITY")
                            {
                                contactLedger.CurrentBalance = contactLedger.PreviousBalance - contactLedger.Debit + contactLedger.Credit;
                            }
                            else
                            {
                                contactLedger.CurrentBalance = contactLedger.PreviousBalance + contactLedger.Debit - contactLedger.Credit;
                            }
                        }
                    }
                    contactLedger.Posted = DateTime.Now;
                    contactLedger.PostedBy = Enterprise.Controls.Globals.LoggedPersonnel.PersonnelId;
                    if (lastEntry != null)
                        contactLedger.LastContactLedgerId = lastEntry.ContactLedgerId;
                    contactLedger.HostBranchId = voucherHeader.HostBranchId; // Enterprise.Controls.Globals.DefaultBranch.BranchId;
                    contactLedger.Save();
                    contactLedger.Reload();
                    if (IsEdit)
                        ContactLedger.UpdateContactLedgerBalance(contactLedger);

                    contact.LastContactLedgerId = contactLedger.ContactLedgerId;
                    contact.Save();
                    contact.Reload();

                    if (contactLedger.VoucherDetailId != null)
                    {
                        VoucherDetail vDetail = VoucherDetail.GetByVoucherDetailId((int)contactLedger.VoucherDetailId);
                        vDetail.LedgerId = contactLedger.ContactLedgerId;
                        vDetail.Save();
                        vDetail.Reload();
                    }
                    if (ContactSubAccount != null)
                    {
                        if (IsEdit)
                            ContactSubAccount.Reload();
                        ContactSubAccount.ContactLedgerId = contactLedger.ContactLedgerId;
                        ContactSubAccount.Save();
                        ContactSubAccount.Reload();
                    }
                    ContactSubAccount = null;
                    contact = null;
                    contactLedger = null;
                }
                else
                {
                    if (drv.VoucherDetailId > 0)
                    {
                        bool IsModified = false;
                        var contactLedger = ContactLedger.GetByVoucherDetailId(Convert.ToInt32(drv.VoucherDetailId), session: session);
                        if (contactLedger.TransactionDate.Date != voucherHeader.TransactionDate.Date)
                        {
                            IsModified = true;
                            contactLedger.TransactionDate = voucherHeader.TransactionDate;
                        }
                        if (contactLedger.DocReference != voucherHeader.DocReference)
                        {
                            IsModified = true;
                            contactLedger.DocReference = voucherHeader.DocReference;
                        }
                        if (contactLedger.Remarks != remarks)
                        {
                            IsModified = true;
                            contactLedger.Remarks = remarks;
                        }
                        if (contactLedger.AccountId != account.AccountId)
                        {
                            IsModified = true;
                            contactLedger.AccountId = account.AccountId;
                        }

                        if (IsModified)
                        {
                            contactLedger.Save();
                            contactLedger.Reload();
                        }

                        contactLedger = null;
                    }
                }
            }
        }
        public static void UpdatePersonnelLedger(ref VoucherHeader voucherHeader, VoucherDetail drv, string reference, string remarks, Session session, ChartOfAccount account = null)
        {
            if (voucherHeader.IsApproved || voucherHeader.IsValidated || voucherHeader.IsChecked || voucherHeader.IsPaid)
            {
                DocumentInfoView voucherDocInfo = DocumentInfoView.GetByDocumentId(voucherHeader.DocumentId);

                if (account == null)
                    account = ChartOfAccount.GetByAccountId(drv.AccountId);
                decimal debitcredit = 0;
                if (drv.Credit > 0)
                {
                    debitcredit += Convert.ToDecimal(drv.Credit);
                }
                if (drv.Debit > 0)
                {
                    debitcredit += Convert.ToDecimal(drv.Debit);
                }

                if (debitcredit > 0)
                {
                    bool IsEdit = false;
                    var personnel = new Personnel(session);
                    personnel = Personnel.GetByPersonnelId(Convert.ToInt32(drv.PersonnelId));

                    var lastEntry = new PersonnelLedger(session);
                    PersonnelSubsidiaryAccount PersonnelSubAccount = null;
                    PersonnelSubAccount = PersonnelSubsidiaryAccount.GetByPersonnelIdAndAccountId(personnel.PersonnelId, account.AccountId, session: session);

                    if (PersonnelSubAccount.PersonnelLedgerId > 0)
                    {
                        lastEntry = PersonnelLedger.GetByPersonnelLedgerId(Convert.ToInt32(PersonnelSubAccount.PersonnelLedgerId));
                    }

                    PersonnelLedger personnelLedger = null;
                    if (drv.VoucherDetailId > 0)
                    {
                        personnelLedger = PersonnelLedger.GetByVoucherDetailId(drv.VoucherDetailId, session);
                        if (personnelLedger != null)
                        {
                            IsEdit = true;
                            lastEntry = PersonnelLedger.GetByPersonnelLedgerId(Convert.ToInt32(personnelLedger.LastPersonnelLedgerId));
                        }
                    }
                    if (personnelLedger == null)
                    {
                        personnelLedger = new PersonnelLedger(session);
                        personnelLedger.VoucherDetailId = drv.VoucherDetailId;
                    }

                    personnelLedger.AccountId = drv.AccountId;
                    personnelLedger.PersonnelId = Convert.ToInt32(drv.PersonnelId);
                    personnelLedger.TransactionDate = voucherHeader.TransactionDate;
                    personnelLedger.DocumentId = voucherHeader.DocumentId;
                    personnelLedger.DocReference = reference;

                    personnelLedger.VoucherDetailId = Convert.ToInt32(drv.VoucherDetailId);

                    if (remarks != null)
                        //if (remarks.Length > 50)
                        //    personnelLedger.Remarks = remarks.Substring(0, 50);
                        //else
                            personnelLedger.Remarks = remarks;

                    if (drv.Remarks != string.Empty)
                        if (Convert.ToString(drv.Remarks) != null)
                            personnelLedger.Remarks = voucherDocInfo.DocNo + personnelLedger.Remarks != null ? "/" + personnelLedger.Remarks.Trim() : "" + drv.Remarks != string.Empty ? " - " + Convert.ToString(drv.Remarks) : "";
                        else
                        {
                            string txt = "";
                            if (personnelLedger.Remarks != null)
                                txt = "/" + personnelLedger.Remarks.Trim();

                            personnelLedger.Remarks = voucherDocInfo.DocNo + txt;
                        }
                    if (lastEntry != null)
                    {
                        personnelLedger.PreviousBalance = lastEntry.CurrentBalance;
                    }

                    if (drv.Credit > 0)
                    {
                        if (Convert.ToDecimal(drv.Credit) > 0)
                        {
                            //decimal difference = 0;
                            //if (!Convert.IsDBNull(drv.VoucherDetailId))
                            //{
                            //    if (!Convert.IsDBNull(drv.PreviousCredit))
                            //        difference = Convert.ToDecimal(drv.Credit) - Convert.ToDecimal(drv.PreviousCredit);
                            //    else
                            //        difference = Convert.ToDecimal(drv.Credit);
                            //    if (difference < 0)
                            //        personnelLedger.Debit = Math.Abs(difference);
                            //    else
                            //        personnelLedger.Credit = Convert.ToDecimal(difference);
                            //}
                            //else
                            personnelLedger.Credit = Convert.ToDecimal(drv.Credit);

                            if (account.AccountFamilyName == "LIABILITY")
                            {
                                personnelLedger.CurrentBalance = personnelLedger.PreviousBalance + personnelLedger.Credit - personnelLedger.Debit;
                            }
                            else
                            {
                                personnelLedger.CurrentBalance = personnelLedger.PreviousBalance - personnelLedger.Credit + personnelLedger.Debit;
                            }
                        }
                    }
                    if (drv.Debit > 0)
                    {
                        if (Convert.ToDecimal(drv.Debit) > 0)
                        {
                            //decimal difference = 0;
                            //if (!Convert.IsDBNull(drv.VoucherDetailId))
                            //{
                            //    if (!Convert.IsDBNull(drv.PreviousDebit))
                            //        difference = Convert.ToDecimal(drv.Debit) - Convert.ToDecimal(drv.PreviousDebit);
                            //    else
                            //        difference = Convert.ToDecimal(drv.Debit);
                            //    if (difference < 0)
                            //        personnelLedger.Credit = Math.Abs(difference);
                            //    else
                            //        personnelLedger.Debit = Convert.ToDecimal(difference);
                            //}
                            //else
                            personnelLedger.Debit = Convert.ToDecimal(drv.Debit);
                            if (account.AccountFamilyName == "LIABILITY")
                            {
                                personnelLedger.CurrentBalance = personnelLedger.PreviousBalance - personnelLedger.Debit + personnelLedger.Credit;
                            }
                            else
                            {
                                personnelLedger.CurrentBalance = personnelLedger.PreviousBalance + personnelLedger.Debit - personnelLedger.Credit;
                            }
                        }
                    }
                    personnelLedger.Posted = DateTime.Now;
                    personnelLedger.PostedBy = Enterprise.Controls.Globals.LoggedPersonnel.PersonnelId;
                    if (lastEntry != null)
                        personnelLedger.LastPersonnelLedgerId = lastEntry.PersonnelLedgerId;

                    personnelLedger.HostBranchId = voucherHeader.HostBranchId; // Enterprise.Controls.Globals.DefaultBranch.BranchId;
                    personnelLedger.Save();
                    personnelLedger.Reload();
                    if (IsEdit)
                        PersonnelLedger.UpdatePersonnelLedgerBalance(personnelLedger);
                    personnel.LastPersonnelLedgerId = personnelLedger.PersonnelLedgerId;
                    personnel.Save();
                    personnel.Reload();

                    if (personnelLedger.VoucherDetailId != null)
                    {
                        VoucherDetail vDetail = VoucherDetail.GetByVoucherDetailId((int)personnelLedger.VoucherDetailId);
                        vDetail.LedgerId = personnelLedger.PersonnelLedgerId;
                        vDetail.Save();
                        vDetail.Reload();
                    }

                    if (PersonnelSubAccount != null)
                    {
                        if (IsEdit)
                            PersonnelSubAccount.Reload();
                        PersonnelSubAccount.PersonnelLedgerId = personnelLedger.PersonnelLedgerId;
                        PersonnelSubAccount.Save();
                        PersonnelSubAccount.Reload();
                    }
                    PersonnelSubAccount = null;
                    personnel = null;
                    personnelLedger = null;
                }
                else
                {
                    if (drv.VoucherDetailId > 0)
                    {
                        bool IsModified = false;
                        var personnelLedger = PersonnelLedger.GetByVoucherDetailId(Convert.ToInt32(drv.VoucherDetailId), session: session);
                        if (personnelLedger.TransactionDate.Date != voucherHeader.TransactionDate.Date)
                        {
                            IsModified = true;
                            personnelLedger.TransactionDate = voucherHeader.TransactionDate;
                        }
                        if (personnelLedger.DocReference != voucherHeader.DocReference)
                        {
                            IsModified = true;
                            personnelLedger.DocReference = voucherHeader.DocReference;
                        }
                        if (personnelLedger.Remarks != remarks)
                        {
                            IsModified = true;
                            personnelLedger.Remarks = remarks;
                        }
                        if (personnelLedger.AccountId != account.AccountId)
                        {
                            IsModified = true;
                            personnelLedger.AccountId = account.AccountId;
                        }

                        if (IsModified)
                        {
                            personnelLedger.Save();
                            personnelLedger.Reload();
                        }

                        personnelLedger = null;
                    }
                }
            }
        }
        public static void UpdateMemberLedger(ref VoucherHeader voucherHeader, VoucherDetail drv, string reference, string remarks, Session session, ChartOfAccount account = null)
        {
            if (voucherHeader.IsApproved || voucherHeader.IsValidated || voucherHeader.IsChecked || voucherHeader.IsPaid)
            {
                DocumentInfoView voucherDocInfo = DocumentInfoView.GetByDocumentId(voucherHeader.DocumentId);

                if (account == null)
                    account = ChartOfAccount.GetByAccountId(drv.AccountId);
                decimal debitcredit = 0;
                if (drv.Credit > 0)
                {
                    debitcredit += Convert.ToDecimal(drv.Credit);
                }
                if (drv.Debit > 0)
                {
                    debitcredit += Convert.ToDecimal(drv.Debit);
                }

                if (debitcredit > 0)
                {
                    bool IsEdit = false;
                    var member = new Member();
                    member = Member.GetByMemberId(Convert.ToInt32(drv.MemberId), session: session);

                    var lastEntry = new MemberLedger(session);
                    MemberSubsidiaryAccount MemberSubAccount = null;
                    MemberSubAccount = MemberSubsidiaryAccount.GetByMemberIdAndAccountId(member.MemberId, account.AccountId, session: session);

                    if (MemberSubAccount.MemberLedgerId > 0)
                    {
                        lastEntry = MemberLedger.GetByMemberLedgerId(Convert.ToInt32(MemberSubAccount.MemberLedgerId), session: session);
                    }

                    MemberLedger memberLedger = null;
                    if (drv.VoucherDetailId > 0)
                    {
                        memberLedger = MemberLedger.GetByVoucherDetailId(drv.VoucherDetailId, session);
                        if (memberLedger != null)
                        {
                            IsEdit = true;
                            lastEntry = MemberLedger.GetByMemberLedgerId(Convert.ToInt32(memberLedger.LastMemberLedgerId), session: session);
                        }
                    }
                    if (memberLedger == null)
                    {
                        memberLedger = new MemberLedger(session);
                        memberLedger.VoucherDetailId = drv.VoucherDetailId;
                    }
                    memberLedger.AccountId = drv.AccountId;
                    memberLedger.MemberId = Convert.ToInt32(drv.MemberId);
                    memberLedger.TransactionDate = voucherHeader.TransactionDate;
                    memberLedger.DocumentId = voucherHeader.DocumentId;
                    memberLedger.DocReference = reference;

                    memberLedger.VoucherDetailId = Convert.ToInt32(drv.VoucherDetailId);

                    if (remarks != null)
                        //if (remarks.Length > 50)
                        //    memberLedger.Remarks = remarks.Substring(0, 50);
                        //else
                            memberLedger.Remarks = remarks;

                    if (drv.Remarks != string.Empty)
                        if (Convert.ToString(drv.Remarks) != null)
                            memberLedger.Remarks = voucherDocInfo.DocNo + memberLedger.Remarks != null ? "/" + memberLedger.Remarks.Trim() : "" + drv.Remarks != string.Empty ? " - " + Convert.ToString(drv.Remarks) : "";
                        else
                        {
                            string txt = "";
                            if (memberLedger.Remarks != null)
                                txt = "/" + memberLedger.Remarks.Trim();

                            memberLedger.Remarks = voucherDocInfo.DocNo + txt;
                        }
                    if (lastEntry != null)
                    {
                        memberLedger.PreviousBalance = lastEntry.CurrentBalance;
                    }

                    if (drv.Credit > 0)
                    {
                        if (Convert.ToDecimal(drv.Credit) > 0)
                        {
                            //decimal difference = 0;
                            //if (!Convert.IsDBNull(drv.VoucherDetailId))
                            //{
                            //    if (!Convert.IsDBNull(drv.PreviousCredit))
                            //        difference = Convert.ToDecimal(drv.Credit) - Convert.ToDecimal(drv.PreviousCredit);
                            //    else
                            //        difference = Convert.ToDecimal(drv.Credit);
                            //    if (difference < 0)
                            //        memberLedger.Debit = Math.Abs(difference);
                            //    else
                            //        memberLedger.Credit = Convert.ToDecimal(difference);
                            //}
                            //else
                            memberLedger.Credit = Convert.ToDecimal(drv.Credit);

                            if (account.AccountFamilyName == "LIABILITY")
                            {
                                memberLedger.CurrentBalance = memberLedger.PreviousBalance + memberLedger.Credit - memberLedger.Debit;
                            }
                            else
                            {
                                memberLedger.CurrentBalance = memberLedger.PreviousBalance - memberLedger.Credit + memberLedger.Debit;
                            }
                        }
                    }
                    if (drv.Debit > 0)
                    {
                        if (Convert.ToDecimal(drv.Debit) > 0)
                        {
                            //decimal difference = 0;
                            //if (!Convert.IsDBNull(drv.VoucherDetailId))
                            //{
                            //    if (!Convert.IsDBNull(drv.PreviousDebit))
                            //        difference = Convert.ToDecimal(drv.Debit) - Convert.ToDecimal(drv.PreviousDebit);
                            //    else
                            //        difference = Convert.ToDecimal(drv.Debit);
                            //    if (difference < 0)
                            //        memberLedger.Credit = Math.Abs(difference);
                            //    else
                            //        memberLedger.Debit = Convert.ToDecimal(difference);
                            //}
                            //else
                            memberLedger.Debit = Convert.ToDecimal(drv.Debit);
                            if (account.AccountFamilyName == "LIABILITY")
                            {
                                memberLedger.CurrentBalance = memberLedger.PreviousBalance - memberLedger.Debit + memberLedger.Credit;
                            }
                            else
                            {
                                memberLedger.CurrentBalance = memberLedger.PreviousBalance + memberLedger.Debit - memberLedger.Credit;
                            }
                        }
                    }
                    memberLedger.Posted = DateTime.Now;
                    memberLedger.PostedBy = Enterprise.Controls.Globals.LoggedPersonnel.PersonnelId;
                    if (lastEntry != null)
                        memberLedger.LastMemberLedgerId = lastEntry.MemberLedgerId;
                    memberLedger.HostBranchId = Convert.ToInt32(voucherHeader.HostBranchId); // Enterprise.Controls.Globals.DefaultBranch.BranchId;
                    memberLedger.Save();
                    memberLedger.Reload();
                    if (IsEdit)
                        MemberLedger.UpdateMemberLedgerBalance(memberLedger);

                    member.LastMemberLedgerId = memberLedger.MemberLedgerId;
                    member.Save();
                    member.Reload();


                    if (memberLedger.VoucherDetailId > 0)
                    {
                        VoucherDetail vDetail = VoucherDetail.GetByVoucherDetailId((int)memberLedger.VoucherDetailId);
                        vDetail.LedgerId = memberLedger.MemberLedgerId;
                        vDetail.Save();
                        vDetail.Reload();
                    }

                    if (MemberSubAccount != null)
                    {
                        if (IsEdit)
                            MemberSubAccount.Reload();
                        MemberSubAccount.MemberLedgerId = memberLedger.MemberLedgerId;
                        MemberSubAccount.Save();
                        MemberSubAccount.Reload();
                    }
                    MemberSubAccount = null;
                    member = null;
                    memberLedger = null;
                }
                else
                {
                    if (drv.VoucherDetailId > 0)
                    {
                        bool IsModified = false;
                        var memberLedger = MemberLedger.GetByVoucherDetailId(Convert.ToInt32(drv.VoucherDetailId), session: session);
                        if (memberLedger.TransactionDate.Date != voucherHeader.TransactionDate.Date)
                        {
                            IsModified = true;
                            memberLedger.TransactionDate = voucherHeader.TransactionDate;
                        }
                        if (memberLedger.DocReference != voucherHeader.DocReference)
                        {
                            IsModified = true;
                            memberLedger.DocReference = voucherHeader.DocReference;
                        }
                        if (memberLedger.Remarks != remarks)
                        {
                            IsModified = true;
                            memberLedger.Remarks = remarks;
                        }
                        if (memberLedger.AccountId != account.AccountId)
                        {
                            IsModified = true;
                            memberLedger.AccountId = account.AccountId;
                        }

                        if (IsModified)
                        {
                            memberLedger.Save();
                            memberLedger.Reload();
                        }

                        memberLedger = null;
                    }
                }
            }
        }
        public static void UpdateClientLedger(ref VoucherHeader voucherHeader, VoucherDetail drv, string reference, string remarks, Session session, ChartOfAccount account = null)
        {
            if (voucherHeader.IsApproved || voucherHeader.IsValidated || voucherHeader.IsChecked || voucherHeader.IsPaid)
            {
                DocumentInfoView voucherDocInfo = DocumentInfoView.GetByDocumentId(voucherHeader.DocumentId);

                if (account == null)
                    account = ChartOfAccount.GetByAccountId(drv.AccountId);
                decimal debitcredit = 0;
                if (drv.Credit > 0)
                {
                    debitcredit += Convert.ToDecimal(drv.Credit);
                }
                if (drv.Debit > 0)
                {
                    debitcredit += Convert.ToDecimal(drv.Debit);
                }

                if (debitcredit > 0)
                {
                    bool IsEdit = false;
                    var client = new Client();
                    client = Client.GetByClientId(Convert.ToInt32(drv.ClientId), session: session);

                    var lastEntry = new ClientLedger(session);
                    ClientSubsidiaryAccount clientSubAccount = null;
                    clientSubAccount = ClientSubsidiaryAccount.GetByClientIdAndAccountId(client.ClientId, account.AccountId, session: session);

                    if (clientSubAccount.ClientLedgerId > 0)
                    {
                        lastEntry = ClientLedger.GetByClientLedgerId(Convert.ToInt32(clientSubAccount.ClientLedgerId), session: session);
                    }

                    ClientLedger clientLedger = null;
                    if (drv.VoucherDetailId > 0)
                    {
                        clientLedger = ClientLedger.GetByVoucherDetailId(drv.VoucherDetailId, session);
                        if (clientLedger != null)
                        {
                            IsEdit = true;
                            lastEntry = ClientLedger.GetByClientLedgerId(Convert.ToInt32(clientLedger.LastClientLedgerId), session: session);
                        }
                    }
                    if (clientLedger == null)
                    {
                        clientLedger = new ClientLedger(session);
                        clientLedger.VoucherDetailId = drv.VoucherDetailId;
                    }
                    clientLedger.AccountId = drv.AccountId;
                    clientLedger.ClientId = Convert.ToInt32(drv.ClientId);
                    clientLedger.TransactionDate = voucherHeader.TransactionDate;
                    clientLedger.DocumentId = voucherHeader.DocumentId;
                    clientLedger.DocReference = reference;

                    clientLedger.VoucherDetailId = Convert.ToInt32(drv.VoucherDetailId);

                    if (remarks != null)
                        //if (remarks.Length > 50)
                        //    clientLedger.Remarks = remarks.Substring(0, 50);
                        //else
                            clientLedger.Remarks = remarks;

                    if (drv.Remarks != string.Empty)
                        if (Convert.ToString(drv.Remarks) != null)
                            clientLedger.Remarks = voucherDocInfo.DocNo + clientLedger.Remarks != null ? "/" + clientLedger.Remarks.Trim() : "" + drv.Remarks != string.Empty ? " - " + Convert.ToString(drv.Remarks) : "";
                        else
                        {
                            string txt = "";
                            if (clientLedger.Remarks != null)
                                txt = "/" + clientLedger.Remarks.Trim();

                            clientLedger.Remarks = voucherDocInfo.DocNo + txt;
                        }
                    if (lastEntry != null)
                    {
                        clientLedger.PreviousBalance = lastEntry.CurrentBalance;
                    }

                    if (drv.Credit > 0)
                    {
                        if (Convert.ToDecimal(drv.Credit) > 0)
                        {
                            //decimal difference = 0;
                            //if (!Convert.IsDBNull(drv.VoucherDetailId))
                            //{
                            //    if (!Convert.IsDBNull(drv.PreviousCredit))
                            //        difference = Convert.ToDecimal(drv.Credit) - Convert.ToDecimal(drv.PreviousCredit);
                            //    else
                            //        difference = Convert.ToDecimal(drv.Credit);
                            //    if (difference < 0)
                            //        ClientLedger.Debit = Math.Abs(difference);
                            //    else
                            //        ClientLedger.Credit = Convert.ToDecimal(difference);
                            //}
                            //else
                            clientLedger.Credit = Convert.ToDecimal(drv.Credit);

                            if (account.AccountFamilyName == "LIABILITY")
                            {
                                clientLedger.CurrentBalance = clientLedger.PreviousBalance + clientLedger.Credit - clientLedger.Debit;
                            }
                            else
                            {
                                clientLedger.CurrentBalance = clientLedger.PreviousBalance - clientLedger.Credit + clientLedger.Debit;
                            }
                        }
                    }
                    if (drv.Debit > 0)
                    {
                        if (Convert.ToDecimal(drv.Debit) > 0)
                        {
                            //decimal difference = 0;
                            //if (!Convert.IsDBNull(drv.VoucherDetailId))
                            //{
                            //    if (!Convert.IsDBNull(drv.PreviousDebit))
                            //        difference = Convert.ToDecimal(drv.Debit) - Convert.ToDecimal(drv.PreviousDebit);
                            //    else
                            //        difference = Convert.ToDecimal(drv.Debit);
                            //    if (difference < 0)
                            //        ClientLedger.Credit = Math.Abs(difference);
                            //    else
                            //        ClientLedger.Debit = Convert.ToDecimal(difference);
                            //}
                            //else
                            clientLedger.Debit = Convert.ToDecimal(drv.Debit);
                            if (account.AccountFamilyName == "LIABILITY")
                            {
                                clientLedger.CurrentBalance = clientLedger.PreviousBalance - clientLedger.Debit + clientLedger.Credit;
                            }
                            else
                            {
                                clientLedger.CurrentBalance = clientLedger.PreviousBalance + clientLedger.Debit - clientLedger.Credit;
                            }
                        }
                    }
                    clientLedger.Posted = DateTime.Now;
                    clientLedger.PostedBy = Enterprise.Controls.Globals.LoggedPersonnel.PersonnelId;
                    if (lastEntry != null)
                        clientLedger.LastClientLedgerId = lastEntry.ClientLedgerId;
                    clientLedger.HostBranchId = voucherHeader.HostBranchId; // Enterprise.Controls.Globals.DefaultBranch.BranchId;
                    clientLedger.Save();
                    clientLedger.Reload();
                    if (IsEdit)
                        ClientLedger.UpdateClientLedgerBalance(clientLedger, session);

                    client.LastClientLedgerId = clientLedger.ClientLedgerId;
                    client.Save();
                    client.Reload();

                    if (clientLedger.VoucherDetailId > 0)
                    {
                        VoucherDetail vDetail = VoucherDetail.GetByVoucherDetailId((int)clientLedger.VoucherDetailId);
                        vDetail.LedgerId = clientLedger.ClientLedgerId;
                        vDetail.Save();
                        vDetail.Reload();
                    }

                    if (clientSubAccount != null)
                    {
                        if (IsEdit)
                            clientSubAccount.Reload();
                        clientSubAccount.ClientLedgerId = clientLedger.ClientLedgerId;
                        clientSubAccount.Save();
                        clientSubAccount.Reload();
                    }
                    clientSubAccount = null;
                    client = null;
                    clientLedger = null;
                }
                else
                {
                    if (drv.VoucherDetailId > 0)
                    {
                        bool IsModified = false;
                        var clientLedger = ClientLedger.GetByVoucherDetailId(Convert.ToInt32(drv.VoucherDetailId), session: session);
                        if (clientLedger.TransactionDate.Date != voucherHeader.TransactionDate.Date)
                        {
                            IsModified = true;
                            clientLedger.TransactionDate = voucherHeader.TransactionDate;
                        }
                        if (clientLedger.DocReference != voucherHeader.DocReference)
                        {
                            IsModified = true;
                            clientLedger.DocReference = voucherHeader.DocReference;
                        }
                        if (clientLedger.Remarks != remarks)
                        {
                            IsModified = true;
                            clientLedger.Remarks = remarks;
                        }
                        if (clientLedger.AccountId != account.AccountId)
                        {
                            IsModified = true;
                            clientLedger.AccountId = account.AccountId;
                        }

                        if (IsModified)
                        {
                            clientLedger.Save();
                            clientLedger.Reload();
                        }

                        clientLedger = null;
                    }
                }
            }
        }

        public static void UpdateBranchLedger(ref VoucherHeader voucherHeader, VoucherDetail drv, string reference, string remarks, Session session, ChartOfAccount account = null)
        {
            if (voucherHeader.IsApproved || voucherHeader.IsValidated || voucherHeader.IsChecked || voucherHeader.IsPaid)
            {
                DocumentInfoView voucherDocInfo = DocumentInfoView.GetByDocumentId(voucherHeader.DocumentId);

                if (account == null)
                    account = ChartOfAccount.GetByAccountId(drv.AccountId, session: session);
                decimal debitcredit = 0;
                if (drv.Credit > 0)
                {
                    debitcredit += Convert.ToDecimal(drv.Credit);
                }
                if (drv.Debit > 0)
                {
                    debitcredit += Convert.ToDecimal(drv.Debit);
                }

                if (debitcredit > 0)
                {
                    bool IsEdit = false;
                    var branch = new Branch();
                    branch = Branch.GetByBranchId(Convert.ToInt32(drv.BranchId), session: session);

                    var lastEntry = new BranchLedger(session);
                    BranchSubsidiaryAccount BranchSubAccount = null;
                    BranchSubAccount = BranchSubsidiaryAccount.GetByBranchIdAndAccountId(branch.BranchId, account.AccountId, session: session);

                    if (BranchSubAccount.BranchLedgerId > 0)
                    {
                        lastEntry = BranchLedger.GetByBranchLedgerId(Convert.ToInt32(BranchSubAccount.BranchLedgerId), session: session);
                    }
                    BranchLedger branchLedger = null;
                    if (drv.VoucherDetailId > 0)
                    {
                        branchLedger = BranchLedger.GetByVoucherDetailId(drv.VoucherDetailId, session);
                        if (branchLedger != null)
                        {
                            IsEdit = true;
                            lastEntry = BranchLedger.GetByBranchLedgerId(Convert.ToInt32(branchLedger.LastBranchLedgerId), session: session);
                        }
                    }
                    if (branchLedger == null)
                    {
                        branchLedger = new BranchLedger(session);
                        branchLedger.VoucherDetailId = drv.VoucherDetailId;
                    }
                    branchLedger.AccountId = drv.AccountId;
                    branchLedger.BranchId = Convert.ToInt32(drv.BranchId);
                    branchLedger.TransactionDate = voucherHeader.TransactionDate;
                    branchLedger.DocumentId = voucherHeader.DocumentId;
                    branchLedger.DocReference = reference;

                    branchLedger.VoucherDetailId = Convert.ToInt32(drv.VoucherDetailId);

                    if (remarks != null)
                        //if (remarks.Length > 50)
                        //    branchLedger.Remarks = remarks.Substring(0, 50);
                        //else
                            branchLedger.Remarks = remarks;

                    if (drv.Remarks != string.Empty)
                        if (Convert.ToString(drv.Remarks) != null)
                            branchLedger.Remarks = voucherDocInfo.DocNo + branchLedger.Remarks != null ? "/" + branchLedger.Remarks.Trim() : "" + drv.Remarks != string.Empty ? " - " + Convert.ToString(drv.Remarks) : "";
                        else
                        {
                            string txt = "";
                            if (branchLedger.Remarks != null)
                                txt = "/" + branchLedger.Remarks.Trim();

                            branchLedger.Remarks = voucherDocInfo.DocNo + txt;
                        }
                    if (lastEntry != null)
                    {
                        branchLedger.PreviousBalance = lastEntry.CurrentBalance;
                    }

                    if (drv.Credit > 0)
                    {
                        if (Convert.ToDecimal(drv.Credit) > 0)
                        {
                            //decimal difference = 0;
                            //if (!Convert.IsDBNull(drv.VoucherDetailId))
                            //{
                            //    if (!Convert.IsDBNull(drv.PreviousCredit))
                            //        difference = Convert.ToDecimal(drv.Credit) - Convert.ToDecimal(drv.PreviousCredit);
                            //    else
                            //        difference = Convert.ToDecimal(drv.Credit);
                            //    if (difference < 0)
                            //        branchLedger.Debit = Math.Abs(difference);
                            //    else
                            //        branchLedger.Credit = Convert.ToDecimal(difference);
                            //}
                            //else
                            branchLedger.Credit = Convert.ToDecimal(drv.Credit);

                            if (account.AccountFamilyName == "LIABILITY")
                            {
                                branchLedger.CurrentBalance = branchLedger.PreviousBalance + branchLedger.Credit - branchLedger.Debit;
                            }
                            else
                            {
                                branchLedger.CurrentBalance = branchLedger.PreviousBalance - branchLedger.Credit + branchLedger.Debit;
                            }
                        }
                    }
                    if (drv.Debit > 0)
                    {
                        if (Convert.ToDecimal(drv.Debit) > 0)
                        {
                            //decimal difference = 0;
                            //if (!Convert.IsDBNull(drv.VoucherDetailId))
                            //{
                            //    if (!Convert.IsDBNull(drv.PreviousDebit))
                            //        difference = Convert.ToDecimal(drv.Debit) - Convert.ToDecimal(drv.PreviousDebit);
                            //    else
                            //        difference = Convert.ToDecimal(drv.Debit);
                            //    if (difference < 0)
                            //        branchLedger.Credit = Math.Abs(difference);
                            //    else
                            //        branchLedger.Debit = Convert.ToDecimal(difference);
                            //}
                            //else
                            branchLedger.Debit = Convert.ToDecimal(drv.Debit);
                            if (account.AccountFamilyName == "LIABILITY")
                            {
                                branchLedger.CurrentBalance = branchLedger.PreviousBalance - branchLedger.Debit + branchLedger.Credit;
                            }
                            else
                            {
                                branchLedger.CurrentBalance = branchLedger.PreviousBalance + branchLedger.Debit - branchLedger.Credit;
                            }
                        }
                    }
                    branchLedger.Posted = DateTime.Now;
                    branchLedger.PostedBy = Enterprise.Controls.Globals.LoggedPersonnel.PersonnelId;
                    if (lastEntry != null)
                        branchLedger.LastBranchLedgerId = lastEntry.BranchLedgerId;
                    branchLedger.HostBranchId = voucherHeader.HostBranchId; // Enterprise.Controls.Globals.DefaultBranch.BranchId;
                    branchLedger.Save();
                    branchLedger.Reload();
                    if (IsEdit)
                        BranchLedger.UpdateBranchLedgerBalance(branchLedger);

                    branch.LastBranchLedgerId = branchLedger.BranchLedgerId;
                    branch.Save();
                    branch.Reload();

                    if (branchLedger.VoucherDetailId != null)
                    {
                        VoucherDetail vDetail = VoucherDetail.GetByVoucherDetailId((int)branchLedger.VoucherDetailId);
                        vDetail.LedgerId = branchLedger.BranchLedgerId;
                        vDetail.Save();
                        vDetail.Reload();
                    }

                    if (BranchSubAccount != null)
                    {
                        if (IsEdit)
                            BranchSubAccount.Reload();
                        BranchSubAccount.BranchLedgerId = branchLedger.BranchLedgerId;
                        BranchSubAccount.Save();
                        BranchSubAccount.Reload();
                    }
                    BranchSubAccount = null;
                    branch = null;
                    branchLedger = null;
                }
                else
                {
                    if (drv.VoucherDetailId > 0)
                    {
                        bool IsModified = false;
                        var branchLedger = BranchLedger.GetByVoucherDetailId(Convert.ToInt32(drv.VoucherDetailId), session: session);
                        if (branchLedger != null)
                        {
                            if (branchLedger.TransactionDate.Date != voucherHeader.TransactionDate.Date)
                            {
                                IsModified = true;
                                branchLedger.TransactionDate = voucherHeader.TransactionDate;
                            }
                            if (branchLedger.DocReference != voucherHeader.DocReference)
                            {
                                IsModified = true;
                                branchLedger.DocReference = voucherHeader.DocReference;
                            }
                            if (branchLedger.Remarks != remarks)
                            {
                                IsModified = true;
                                branchLedger.Remarks = remarks;
                            }
                            if (branchLedger.AccountId != account.AccountId)
                            {
                                IsModified = true;
                                branchLedger.AccountId = account.AccountId;
                            }

                            if (IsModified)
                            {
                                branchLedger.Save();
                                branchLedger.Reload();
                            }
                        }
                        branchLedger = null;
                    }
                }
            }
        }

        public static void UpdateSubsidiaryAccountLedger(ref VoucherHeader voucherHeader, VoucherDetail drv, string reference, string remarks, Session session, ChartOfAccount account = null, bool IsForce=false)
        {

            if (voucherHeader.IsApproved || voucherHeader.IsValidated || voucherHeader.IsChecked || voucherHeader.IsPaid )
            {
                DocumentInfoView voucherDocInfo = DocumentInfoView.GetByDocumentId(voucherHeader.DocumentId);

                if (account == null)
                    account = ChartOfAccount.GetByAccountId(drv.AccountId, session: session);

                decimal debitcredit = 0;
                if (drv.Credit > 0)
                {
                    debitcredit += Convert.ToDecimal(drv.Credit);
                }
                if (drv.Debit > 0)
                {
                    debitcredit += Convert.ToDecimal(drv.Debit);
                }

                if (debitcredit > 0)
                {
                    bool IsEdit = false;
                    // var SubsidiaryAccount = new SubsidiaryAccount();
                    SubsidiaryAccount subsidiaryAccount = SubsidiaryAccount.GetBySubsidiaryAccountId(Convert.ToInt32(drv.SubsidiaryAccountId), session: session);

                    SubsidiaryAccountLedger lastEntry = new SubsidiaryAccountLedger(session);

                    if (subsidiaryAccount.LastSubsidiaryAccountLedgerId > 0)
                    {
                        lastEntry = SubsidiaryAccountLedger.GetBySubsidiaryAccountLedgerId(Convert.ToInt32(subsidiaryAccount.LastSubsidiaryAccountLedgerId), session: session);
                    }
                    SubsidiaryAccountLedger subsidiaryAccountLedger = null;
                    if (drv.VoucherDetailId > 0)
                    {
                        subsidiaryAccountLedger = SubsidiaryAccountLedger.GetByVoucherDetailId(drv.VoucherDetailId, session);
                        if (subsidiaryAccountLedger != null)
                        {
                            IsEdit = true;
                            lastEntry = SubsidiaryAccountLedger.GetBySubsidiaryAccountLedgerId(Convert.ToInt32(subsidiaryAccountLedger.LastSubsidiaryAccountLedgerId), session: session);
                        }
                    }
                    if (subsidiaryAccountLedger == null)
                    {
                        subsidiaryAccountLedger = new SubsidiaryAccountLedger(session);
                        subsidiaryAccountLedger.VoucherDetailId = drv.VoucherDetailId;
                    }
                    subsidiaryAccountLedger.AccountId = drv.AccountId;
                    subsidiaryAccountLedger.SubsidiaryAccountId = Convert.ToInt32(drv.SubsidiaryAccountId);
                    subsidiaryAccountLedger.TransactionDate = voucherHeader.TransactionDate;
                    subsidiaryAccountLedger.DocumentId = voucherHeader.DocumentId;
                    subsidiaryAccountLedger.DocReference = reference;

                    subsidiaryAccountLedger.VoucherDetailId = Convert.ToInt32(drv.VoucherDetailId);

                    if (remarks != null)
                        //if (remarks.Length > 50)
                        //    subsidiaryAccountLedger.Remarks = remarks.Substring(0, 50);
                        //else
                            subsidiaryAccountLedger.Remarks = remarks;

                    if (drv.Remarks != string.Empty)
                        if (Convert.ToString(drv.Remarks) != null)
                            subsidiaryAccountLedger.Remarks = voucherDocInfo.DocNo + subsidiaryAccountLedger.Remarks != null ? "/" + subsidiaryAccountLedger.Remarks.Trim() : "" + drv.Remarks != string.Empty ? " - " + Convert.ToString(drv.Remarks) : "";
                        else
                        {
                            string txt = "";
                            if (subsidiaryAccountLedger.Remarks != null)
                                txt = "/" + subsidiaryAccountLedger.Remarks.Trim();

                            subsidiaryAccountLedger.Remarks = voucherDocInfo.DocNo + txt;
                        }
                    if (lastEntry != null)
                    {
                        subsidiaryAccountLedger.PreviousBalance = lastEntry.CurrentBalance;
                    }

                    if (drv.Credit > 0)
                    {
                        if (Convert.ToDecimal(drv.Credit) > 0)
                        {
                            decimal difference = 0;
                            if (!Convert.IsDBNull(drv.VoucherDetailId))
                            {
                                if (!Convert.IsDBNull(drv.PreviousCredit))
                                    difference = Convert.ToDecimal(drv.Credit) - Convert.ToDecimal(drv.PreviousCredit);
                                else
                                    difference = Convert.ToDecimal(drv.Credit);
                                if (difference < 0)
                                    subsidiaryAccountLedger.Debit = Math.Abs(difference);
                                else
                                    subsidiaryAccountLedger.Credit = Convert.ToDecimal(difference);
                            }
                            else
                                subsidiaryAccountLedger.Credit = Convert.ToDecimal(drv.Credit);

                            if (account.AccountFamilyName == "LIABILITY")
                            {
                                subsidiaryAccountLedger.CurrentBalance = subsidiaryAccountLedger.PreviousBalance + subsidiaryAccountLedger.Credit - subsidiaryAccountLedger.Debit;
                            }
                            else
                            {
                                subsidiaryAccountLedger.CurrentBalance = subsidiaryAccountLedger.PreviousBalance - subsidiaryAccountLedger.Credit + subsidiaryAccountLedger.Debit;
                            }
                        }
                    }
                    if (drv.Debit > 0)
                    {
                        if (Convert.ToDecimal(drv.Debit) > 0)
                        {
                            decimal difference = 0;
                            if (!Convert.IsDBNull(drv.VoucherDetailId))
                            {
                                if (!Convert.IsDBNull(drv.PreviousDebit))
                                    difference = Convert.ToDecimal(drv.Debit) - Convert.ToDecimal(drv.PreviousDebit);
                                else
                                    difference = Convert.ToDecimal(drv.Debit);
                                if (difference < 0)
                                    subsidiaryAccountLedger.Credit = Math.Abs(difference);
                                else
                                    subsidiaryAccountLedger.Debit = Convert.ToDecimal(difference);
                            }
                            else
                                subsidiaryAccountLedger.Debit = Convert.ToDecimal(drv.Debit);
                            if (account.AccountFamilyName == "LIABILITY")
                            {
                                subsidiaryAccountLedger.CurrentBalance = subsidiaryAccountLedger.PreviousBalance - subsidiaryAccountLedger.Debit + subsidiaryAccountLedger.Credit;
                            }
                            else
                            {
                                subsidiaryAccountLedger.CurrentBalance = subsidiaryAccountLedger.PreviousBalance + subsidiaryAccountLedger.Debit - subsidiaryAccountLedger.Credit;
                            }
                        }
                    }

                    subsidiaryAccountLedger.Posted = DateTime.Now;
                    subsidiaryAccountLedger.PostedBy = Enterprise.Controls.Globals.LoggedPersonnel.PersonnelId;

                    if (lastEntry != null)
                        subsidiaryAccountLedger.LastSubsidiaryAccountLedgerId = lastEntry.SubsidiaryAccountLedgerId;

                    subsidiaryAccountLedger.HostBranchId = voucherHeader.HostBranchId; // Enterprise.Controls.Globals.DefaultBranch.BranchId;
                    subsidiaryAccountLedger.Save();
                    subsidiaryAccountLedger.Reload();
                    if (IsEdit)
                        SubsidiaryAccountLedger.UpdateSubsidiaryAccountLedgerBalance(subsidiaryAccountLedger, session);

                    subsidiaryAccount.Reload();

                    if (account.AccountFamilyName == "LIABILITY")
                    {
                        subsidiaryAccount.CreditBalance = subsidiaryAccountLedger.CurrentBalance;
                    }
                    else
                    {
                        subsidiaryAccount.DebitBalance = subsidiaryAccountLedger.CurrentBalance;
                    }

                    subsidiaryAccount.LastSubsidiaryAccountLedgerId = subsidiaryAccountLedger.SubsidiaryAccountLedgerId;
                    subsidiaryAccount.Save();
                    subsidiaryAccount.Reload();

                    if (subsidiaryAccountLedger.VoucherDetailId != null)
                    {
                        VoucherDetail vDetail = VoucherDetail.GetByVoucherDetailId((int)subsidiaryAccountLedger.VoucherDetailId);
                        vDetail.LedgerId = subsidiaryAccountLedger.SubsidiaryAccountLedgerId;
                        vDetail.Save();
                        vDetail.Reload();
                    }

                    subsidiaryAccount = null;
                    subsidiaryAccountLedger = null;
                }
                else
                {
                    if (drv.VoucherDetailId > 0)
                    {
                        bool IsModified = false;
                        var subsidiaryAccountLedger = SubsidiaryAccountLedger.GetByVoucherDetailId(Convert.ToInt32(drv.VoucherDetailId), session: session);
                        if (subsidiaryAccountLedger.TransactionDate.Date != voucherHeader.TransactionDate.Date)
                        {
                            IsModified = true;
                            subsidiaryAccountLedger.TransactionDate = voucherHeader.TransactionDate;
                        }
                        if (subsidiaryAccountLedger.DocReference != voucherHeader.DocReference)
                        {
                            IsModified = true;
                            subsidiaryAccountLedger.DocReference = voucherHeader.DocReference;
                        }
                        if (subsidiaryAccountLedger.Remarks != remarks)
                        {
                            IsModified = true;
                            subsidiaryAccountLedger.Remarks = remarks;
                        }
                        if (subsidiaryAccountLedger.AccountId != account.AccountId)
                        {
                            IsModified = true;
                            subsidiaryAccountLedger.AccountId = account.AccountId;
                        }

                        if (IsModified)
                        {
                            subsidiaryAccountLedger.Save();
                            subsidiaryAccountLedger.Reload();
                        }

                        subsidiaryAccountLedger = null;
                    }
                }
            }
        }

        public static void UpdateDepartmentLedger(ref VoucherHeader voucherHeader, VoucherDetail drv, string reference, string remarks, Session session = null, ChartOfAccount account = null)
        {
            if (voucherHeader.IsApproved || voucherHeader.IsValidated || voucherHeader.IsChecked || voucherHeader.IsPaid)
            {
                if (session == null)
                    session = new Session();

                DocumentInfoView voucherDocInfo = DocumentInfoView.GetByDocumentId(voucherHeader.DocumentId);

                if (account == null)
                    account = ChartOfAccount.GetByAccountId(drv.AccountId);

                decimal debitcredit = 0;
                if (drv.Credit > 0)
                {
                    debitcredit += Convert.ToDecimal(drv.Credit);
                }
                if (drv.Debit > 0)
                {
                    debitcredit += Convert.ToDecimal(drv.Debit);
                }

                if (debitcredit > 0)
                {
                    bool IsEdit = false;
                    var department = new Department();
                    department = Department.GetByDepartmentId(Convert.ToInt32(drv.DepartmentId));
                    if (department != null)
                    {
                        var lastEntry = new DepartmentLedger();
                        DepartmentSubsidiaryAccount departmentSubAccount = null;
                        departmentSubAccount = DepartmentSubsidiaryAccount.GetByDepartmentIdAndAccountId(department.DepartmentId, account.AccountId);

                        if (departmentSubAccount.DepartmentLedgerId > 0)
                        {
                            lastEntry = lastEntry.Load(Convert.ToInt32(departmentSubAccount.DepartmentLedgerId));
                        }

                        DepartmentLedger departmentLedger = null;
                        if (drv.VoucherDetailId > 0)
                        {
                            departmentLedger = DepartmentLedger.GetByVoucherDetailId(drv.VoucherDetailId, session);
                            if (departmentLedger != null)
                            {
                                IsEdit = true;
                                lastEntry = lastEntry.Load(Convert.ToInt32(departmentLedger.LastDepartmentLedgerId));
                            }
                        }
                        if (departmentLedger == null)
                        {
                            departmentLedger = new DepartmentLedger();
                            departmentLedger.VoucherDetailId = drv.VoucherDetailId;
                        }

                        departmentLedger.AccountId = account.AccountId;
                        departmentLedger.DepartmentId = Convert.ToInt32(drv.DepartmentId);
                        departmentLedger.TransactionDate = voucherHeader.TransactionDate;
                        departmentLedger.DocumentId = voucherHeader.DocumentId;
                        departmentLedger.DocReference = reference;

                        departmentLedger.VoucherDetailId = Convert.ToInt32(drv.VoucherDetailId);

                        if (remarks != null)
                            //if (remarks.Length > 50)
                            //    departmentLedger.Remarks = remarks.Substring(0, 50);
                            //else
                            departmentLedger.Remarks = remarks;

                        if (drv.Remarks != string.Empty)
                            if (Convert.ToString(drv.Remarks) != null)
                                departmentLedger.Remarks = voucherDocInfo.DocNo + "/" + departmentLedger.Remarks != null ? departmentLedger.Remarks.Trim() : "" + drv.Remarks != null ? " - " + Convert.ToString(drv.Remarks) : "";

                        if (lastEntry != null)
                        {
                            departmentLedger.PreviousBalance = lastEntry.CurrentBalance;
                        }
                        if (drv.Credit > 0)
                        {
                            if (Convert.ToDecimal(drv.Credit) > 0)
                            {
                                //decimal difference = 0;
                                //if (!Convert.IsDBNull(drv.VoucherDetailId))
                                //{
                                //    if (!Convert.IsDBNull(drv.PreviousCredit))
                                //        difference = Convert.ToDecimal(drv.Credit) - Convert.ToDecimal(drv.PreviousCredit);
                                //    else
                                //        difference = Convert.ToDecimal(drv.Credit);
                                //    if (difference < 0)
                                //        departmentLedger.Debit = Math.Abs(difference);
                                //    else
                                //        departmentLedger.Credit = Convert.ToDecimal(difference);
                                //}
                                //else
                                departmentLedger.Credit = Convert.ToDecimal(drv.Credit);

                                if (account.AccountFamilyName == "LIABILITY")
                                {
                                    departmentLedger.CurrentBalance = departmentLedger.PreviousBalance + departmentLedger.Credit - departmentLedger.Debit;
                                }
                                else
                                {
                                    departmentLedger.CurrentBalance = departmentLedger.PreviousBalance - departmentLedger.Credit + departmentLedger.Debit;
                                }
                            }
                        }
                        if (drv.Debit > 0)
                        {
                            if (Convert.ToDecimal(drv.Debit) > 0)
                            {
                                //decimal difference = 0;
                                //if (!Convert.IsDBNull(drv.VoucherDetailId))
                                //{
                                //    if (!Convert.IsDBNull(drv.PreviousDebit))
                                //        difference = Convert.ToDecimal(drv.Debit) - Convert.ToDecimal(drv.PreviousDebit);
                                //    else
                                //        difference = Convert.ToDecimal(drv.Debit);
                                //    if (difference < 0)
                                //        departmentLedger.Credit = Math.Abs(difference);
                                //    else
                                //        departmentLedger.Debit = Convert.ToDecimal(difference);
                                //}
                                //else
                                departmentLedger.Debit = Convert.ToDecimal(drv.Debit);
                                if (account.AccountFamilyName == "LIABILITY")
                                {
                                    departmentLedger.CurrentBalance = departmentLedger.PreviousBalance - departmentLedger.Debit + departmentLedger.Credit;
                                }
                                else
                                {
                                    departmentLedger.CurrentBalance = departmentLedger.PreviousBalance + departmentLedger.Debit - departmentLedger.Credit;
                                }
                            }
                        }
                        departmentLedger.Posted = DateTime.Now;
                        departmentLedger.PostedBy = Enterprise.Controls.Globals.LoggedPersonnel.PersonnelId;
                        if (lastEntry != null)
                            departmentLedger.LastDepartmentLedgerId = lastEntry.DepartmentLedgerId;

                        departmentLedger.HostBranchId = voucherHeader.HostBranchId; // Enterprise.Controls.Globals.DefaultBranch.BranchId;
                        departmentLedger.Save();
                        departmentLedger.Reload();
                        if (IsEdit)
                            DepartmentLedger.UpdateDepartmentLedgerBalance(departmentLedger);
                        department.LastDepartmentLedgerId = departmentLedger.DepartmentLedgerId;
                        department.Save();
                        department.Reload();

                        if (departmentLedger.VoucherDetailId != null)
                        {
                            VoucherDetail vDetail = VoucherDetail.GetByVoucherDetailId((int)departmentLedger.VoucherDetailId);
                            vDetail.LedgerId = departmentLedger.DepartmentLedgerId;
                            vDetail.Save();
                            vDetail.Reload();
                        }

                        if (departmentSubAccount != null)
                        {
                            if (IsEdit)
                                departmentSubAccount.Reload();
                            departmentSubAccount.DepartmentLedgerId = departmentLedger.DepartmentLedgerId;
                            departmentSubAccount.Save();
                            departmentSubAccount.Reload();
                        }
                        departmentSubAccount = null;
                        department = null;
                        departmentLedger = null;
                    }
                }
                else
                {
                    if (drv.VoucherDetailId > 0)
                    {
                        bool IsModified = false;
                        var departmentLedger = DepartmentLedger.GetByVoucherDetailId(Convert.ToInt32(drv.VoucherDetailId));
                        if (departmentLedger != null)
                        {
                            if (departmentLedger.TransactionDate.Date != voucherHeader.TransactionDate.Date)
                            {
                                IsModified = true;
                                departmentLedger.TransactionDate = voucherHeader.TransactionDate;
                            }
                            if (departmentLedger.DocReference != voucherHeader.DocReference)
                            {
                                IsModified = true;
                                departmentLedger.DocReference = voucherHeader.DocReference;
                            }
                            if (departmentLedger.Remarks != remarks)
                            {
                                IsModified = true;
                                departmentLedger.Remarks = remarks;
                            }
                            if (departmentLedger.AccountId != account.AccountId)
                            {
                                IsModified = true;
                                departmentLedger.AccountId = account.AccountId;
                            }

                            if (IsModified)
                            {
                                departmentLedger.Save();
                                departmentLedger.Reload();
                            }

                            departmentLedger = null;
                        }
                    }
                }
            }
        }


        public static void UpdateDivisionLedger(ref VoucherHeader voucherHeader, VoucherDetail drv, string reference, string remarks, Session session = null, ChartOfAccount account = null)
        {
            if (voucherHeader.IsApproved || voucherHeader.IsValidated || voucherHeader.IsChecked || voucherHeader.IsPaid)
            {
                if (session == null)
                    session = new Session();

                DocumentInfoView voucherDocInfo = DocumentInfoView.GetByDocumentId(voucherHeader.DocumentId);

                if (account == null)
                    account = ChartOfAccount.GetByAccountId(drv.AccountId);

                decimal debitcredit = 0;
                if (drv.Credit > 0)
                {
                    debitcredit += Convert.ToDecimal(drv.Credit);
                }
                if (drv.Debit > 0)
                {
                    debitcredit += Convert.ToDecimal(drv.Debit);
                }

                if (debitcredit > 0)
                {
                    bool IsEdit = false;
                    var division = new Division();
                    division = Division.GetByDivisionId(Convert.ToInt32(drv.DivisionId));
                    if (division != null)
                    {
                        var lastEntry = new DivisionLedger();
                        DivisionSubsidiaryAccount divisionSubAccount = null;
                        divisionSubAccount = DivisionSubsidiaryAccount.GetByDivisionIdAndAccountId(division.DivisionId, account.AccountId);

                        if (divisionSubAccount.DivisionLedgerId > 0)
                        {
                            lastEntry = lastEntry.Load(Convert.ToInt32(divisionSubAccount.DivisionLedgerId));
                        }

                        DivisionLedger divisionLedger = null;
                        if (drv.VoucherDetailId > 0)
                        {
                            divisionLedger = DivisionLedger.GetByVoucherDetailId(drv.VoucherDetailId, session);
                            if (divisionLedger != null)
                            {
                                IsEdit = true;
                                lastEntry = lastEntry.Load(Convert.ToInt32(divisionLedger.LastDivisionLedgerId));
                            }
                        }
                        if (divisionLedger == null)
                        {
                            divisionLedger = new DivisionLedger();
                            divisionLedger.VoucherDetailId = drv.VoucherDetailId;
                        }

                        divisionLedger.AccountId = account.AccountId;
                        divisionLedger.DivisionId = Convert.ToInt32(drv.DivisionId);
                        divisionLedger.TransactionDate = voucherHeader.TransactionDate;
                        divisionLedger.DocumentId = voucherHeader.DocumentId;
                        divisionLedger.DocReference = reference;

                        divisionLedger.VoucherDetailId = Convert.ToInt32(drv.VoucherDetailId);

                        if (remarks != null)
                            //if (remarks.Length > 50)
                            //    divisionLedger.Remarks = remarks.Substring(0, 50);
                            //else
                            divisionLedger.Remarks = remarks;

                        if (drv.Remarks != string.Empty)
                            if (Convert.ToString(drv.Remarks) != null)
                                divisionLedger.Remarks = voucherDocInfo.DocNo + "/" + divisionLedger.Remarks != null ? divisionLedger.Remarks.Trim() : "" + drv.Remarks != null ? " - " + Convert.ToString(drv.Remarks) : "";

                        if (lastEntry != null)
                        {
                            divisionLedger.PreviousBalance = lastEntry.CurrentBalance;
                        }
                        if (drv.Credit > 0)
                        {
                            if (Convert.ToDecimal(drv.Credit) > 0)
                            {
                                //decimal difference = 0;
                                //if (!Convert.IsDBNull(drv.VoucherDetailId))
                                //{
                                //    if (!Convert.IsDBNull(drv.PreviousCredit))
                                //        difference = Convert.ToDecimal(drv.Credit) - Convert.ToDecimal(drv.PreviousCredit);
                                //    else
                                //        difference = Convert.ToDecimal(drv.Credit);
                                //    if (difference < 0)
                                //        divisionLedger.Debit = Math.Abs(difference);
                                //    else
                                //        divisionLedger.Credit = Convert.ToDecimal(difference);
                                //}
                                //else
                                divisionLedger.Credit = Convert.ToDecimal(drv.Credit);

                                if (account.AccountFamilyName == "LIABILITY")
                                {
                                    divisionLedger.CurrentBalance = divisionLedger.PreviousBalance + divisionLedger.Credit - divisionLedger.Debit;
                                }
                                else
                                {
                                    divisionLedger.CurrentBalance = divisionLedger.PreviousBalance - divisionLedger.Credit + divisionLedger.Debit;
                                }
                            }
                        }
                        if (drv.Debit > 0)
                        {
                            if (Convert.ToDecimal(drv.Debit) > 0)
                            {
                                //decimal difference = 0;
                                //if (!Convert.IsDBNull(drv.VoucherDetailId))
                                //{
                                //    if (!Convert.IsDBNull(drv.PreviousDebit))
                                //        difference = Convert.ToDecimal(drv.Debit) - Convert.ToDecimal(drv.PreviousDebit);
                                //    else
                                //        difference = Convert.ToDecimal(drv.Debit);
                                //    if (difference < 0)
                                //        divisionLedger.Credit = Math.Abs(difference);
                                //    else
                                //        divisionLedger.Debit = Convert.ToDecimal(difference);
                                //}
                                //else
                                divisionLedger.Debit = Convert.ToDecimal(drv.Debit);
                                if (account.AccountFamilyName == "LIABILITY")
                                {
                                    divisionLedger.CurrentBalance = divisionLedger.PreviousBalance - divisionLedger.Debit + divisionLedger.Credit;
                                }
                                else
                                {
                                    divisionLedger.CurrentBalance = divisionLedger.PreviousBalance + divisionLedger.Debit - divisionLedger.Credit;
                                }
                            }
                        }
                        divisionLedger.Posted = DateTime.Now;
                        divisionLedger.PostedBy = Enterprise.Controls.Globals.LoggedPersonnel.PersonnelId;
                        if (lastEntry != null)
                            divisionLedger.LastDivisionLedgerId = lastEntry.DivisionLedgerId;

                        divisionLedger.HostBranchId = voucherHeader.HostBranchId; // Enterprise.Controls.Globals.DefaultBranch.BranchId;
                        divisionLedger.Save();
                        divisionLedger.Reload();
                        if (IsEdit)
                            DivisionLedger.UpdateDivisionLedgerBalance(divisionLedger);
                        division.LastDivisionLedgerId = divisionLedger.DivisionLedgerId;
                        division.Save();
                        division.Reload();

                        if (divisionLedger.VoucherDetailId != null)
                        {
                            VoucherDetail vDetail = VoucherDetail.GetByVoucherDetailId((int)divisionLedger.VoucherDetailId);
                            vDetail.LedgerId = divisionLedger.DivisionLedgerId;
                            vDetail.Save();
                            vDetail.Reload();
                        }

                        if (divisionSubAccount != null)
                        {
                            if (IsEdit)
                                divisionSubAccount.Reload();
                            divisionSubAccount.DivisionLedgerId = divisionLedger.DivisionLedgerId;
                            divisionSubAccount.Save();
                            divisionSubAccount.Reload();
                        }
                        divisionSubAccount = null;
                        division = null;
                        divisionLedger = null;
                    }
                }
                else
                {
                    if (drv.VoucherDetailId > 0)
                    {
                        bool IsModified = false;
                        var divisionLedger = DivisionLedger.GetByVoucherDetailId(Convert.ToInt32(drv.VoucherDetailId));
                        if (divisionLedger != null)
                        {
                            if (divisionLedger.TransactionDate.Date != voucherHeader.TransactionDate.Date)
                            {
                                IsModified = true;
                                divisionLedger.TransactionDate = voucherHeader.TransactionDate;
                            }
                            if (divisionLedger.DocReference != voucherHeader.DocReference)
                            {
                                IsModified = true;
                                divisionLedger.DocReference = voucherHeader.DocReference;
                            }
                            if (divisionLedger.Remarks != remarks)
                            {
                                IsModified = true;
                                divisionLedger.Remarks = remarks;
                            }
                            if (divisionLedger.AccountId != account.AccountId)
                            {
                                IsModified = true;
                                divisionLedger.AccountId = account.AccountId;
                            }

                            if (IsModified)
                            {
                                divisionLedger.Save();
                                divisionLedger.Reload();
                            }

                            divisionLedger = null;
                        }
                    }
                }
            }
        }


        public static void UpdateSectionLedger(ref VoucherHeader voucherHeader, VoucherDetail drv, string reference, string remarks, Session session = null, ChartOfAccount account = null)
        {
            if (voucherHeader.IsApproved || voucherHeader.IsValidated || voucherHeader.IsChecked || voucherHeader.IsPaid)
            {
                if (session == null)
                    session = new Session();

                DocumentInfoView voucherDocInfo = DocumentInfoView.GetByDocumentId(voucherHeader.DocumentId);

                if (account == null)
                    account = ChartOfAccount.GetByAccountId(drv.AccountId);

                decimal debitcredit = 0;
                if (drv.Credit > 0)
                {
                    debitcredit += Convert.ToDecimal(drv.Credit);
                }
                if (drv.Debit > 0)
                {
                    debitcredit += Convert.ToDecimal(drv.Debit);
                }

                if (debitcredit > 0)
                {
                    bool IsEdit = false;
                    var section = new Section();
                    section = Section.GetBySectionId(Convert.ToInt32(drv.SectionId));
                    if (section != null)
                    {
                        var lastEntry = new SectionLedger();
                        SectionSubsidiaryAccount sectionSubAccount = null;
                        sectionSubAccount = SectionSubsidiaryAccount.GetBySectionIdAndAccountId(section.SectionId, account.AccountId);

                        if (sectionSubAccount.SectionLedgerId > 0)
                        {
                            lastEntry = lastEntry.Load(Convert.ToInt32(sectionSubAccount.SectionLedgerId));
                        }

                        SectionLedger sectionLedger = null;
                        if (drv.VoucherDetailId > 0)
                        {
                            sectionLedger = SectionLedger.GetByVoucherDetailId(drv.VoucherDetailId, session);
                            if (sectionLedger != null)
                            {
                                IsEdit = true;
                                lastEntry = lastEntry.Load(Convert.ToInt32(sectionLedger.LastSectionLedgerId));
                            }
                        }
                        if (sectionLedger == null)
                        {
                            sectionLedger = new SectionLedger();
                            sectionLedger.VoucherDetailId = drv.VoucherDetailId;
                        }

                        sectionLedger.AccountId = account.AccountId;
                        sectionLedger.SectionId = Convert.ToInt32(drv.SectionId);
                        sectionLedger.TransactionDate = voucherHeader.TransactionDate;
                        sectionLedger.DocumentId = voucherHeader.DocumentId;
                        sectionLedger.DocReference = reference;

                        sectionLedger.VoucherDetailId = Convert.ToInt32(drv.VoucherDetailId);

                        if (remarks != null)
                            //if (remarks.Length > 50)
                            //    sectionLedger.Remarks = remarks.Substring(0, 50);
                            //else
                            sectionLedger.Remarks = remarks;

                        if (drv.Remarks != string.Empty)
                            if (Convert.ToString(drv.Remarks) != null)
                                sectionLedger.Remarks = voucherDocInfo.DocNo + "/" + sectionLedger.Remarks != null ? sectionLedger.Remarks.Trim() : "" + drv.Remarks != null ? " - " + Convert.ToString(drv.Remarks) : "";

                        if (lastEntry != null)
                        {
                            sectionLedger.PreviousBalance = lastEntry.CurrentBalance;
                        }
                        if (drv.Credit > 0)
                        {
                            if (Convert.ToDecimal(drv.Credit) > 0)
                            {
                                //decimal difference = 0;
                                //if (!Convert.IsDBNull(drv.VoucherDetailId))
                                //{
                                //    if (!Convert.IsDBNull(drv.PreviousCredit))
                                //        difference = Convert.ToDecimal(drv.Credit) - Convert.ToDecimal(drv.PreviousCredit);
                                //    else
                                //        difference = Convert.ToDecimal(drv.Credit);
                                //    if (difference < 0)
                                //        sectionLedger.Debit = Math.Abs(difference);
                                //    else
                                //        sectionLedger.Credit = Convert.ToDecimal(difference);
                                //}
                                //else
                                sectionLedger.Credit = Convert.ToDecimal(drv.Credit);

                                if (account.AccountFamilyName == "LIABILITY")
                                {
                                    sectionLedger.CurrentBalance = sectionLedger.PreviousBalance + sectionLedger.Credit - sectionLedger.Debit;
                                }
                                else
                                {
                                    sectionLedger.CurrentBalance = sectionLedger.PreviousBalance - sectionLedger.Credit + sectionLedger.Debit;
                                }
                            }
                        }
                        if (drv.Debit > 0)
                        {
                            if (Convert.ToDecimal(drv.Debit) > 0)
                            {
                                //decimal difference = 0;
                                //if (!Convert.IsDBNull(drv.VoucherDetailId))
                                //{
                                //    if (!Convert.IsDBNull(drv.PreviousDebit))
                                //        difference = Convert.ToDecimal(drv.Debit) - Convert.ToDecimal(drv.PreviousDebit);
                                //    else
                                //        difference = Convert.ToDecimal(drv.Debit);
                                //    if (difference < 0)
                                //        sectionLedger.Credit = Math.Abs(difference);
                                //    else
                                //        sectionLedger.Debit = Convert.ToDecimal(difference);
                                //}
                                //else
                                sectionLedger.Debit = Convert.ToDecimal(drv.Debit);
                                if (account.AccountFamilyName == "LIABILITY")
                                {
                                    sectionLedger.CurrentBalance = sectionLedger.PreviousBalance - sectionLedger.Debit + sectionLedger.Credit;
                                }
                                else
                                {
                                    sectionLedger.CurrentBalance = sectionLedger.PreviousBalance + sectionLedger.Debit - sectionLedger.Credit;
                                }
                            }
                        }
                        sectionLedger.Posted = DateTime.Now;
                        sectionLedger.PostedBy = Enterprise.Controls.Globals.LoggedPersonnel.PersonnelId;
                        if (lastEntry != null)
                            sectionLedger.LastSectionLedgerId = lastEntry.SectionLedgerId;

                        sectionLedger.HostBranchId = voucherHeader.HostBranchId; // Enterprise.Controls.Globals.DefaultBranch.BranchId;
                        sectionLedger.Save();
                        sectionLedger.Reload();
                        if (IsEdit)
                            SectionLedger.UpdateSectionLedgerBalance(sectionLedger);
                        section.LastSectionLedgerId = sectionLedger.SectionLedgerId;
                        section.Save();
                        section.Reload();

                        if (sectionLedger.VoucherDetailId != null)
                        {
                            VoucherDetail vDetail = VoucherDetail.GetByVoucherDetailId((int)sectionLedger.VoucherDetailId);
                            vDetail.LedgerId = sectionLedger.SectionLedgerId;
                            vDetail.Save();
                            vDetail.Reload();
                        }

                        if (sectionSubAccount != null)
                        {
                            if (IsEdit)
                                sectionSubAccount.Reload();
                            sectionSubAccount.SectionLedgerId = sectionLedger.SectionLedgerId;
                            sectionSubAccount.Save();
                            sectionSubAccount.Reload();
                        }
                        sectionSubAccount = null;
                        section = null;
                        sectionLedger = null;
                    }
                }
                else
                {
                    if (drv.VoucherDetailId > 0)
                    {
                        bool IsModified = false;
                        var sectionLedger = SectionLedger.GetByVoucherDetailId(Convert.ToInt32(drv.VoucherDetailId));
                        if (sectionLedger != null)
                        {
                            if (sectionLedger.TransactionDate.Date != voucherHeader.TransactionDate.Date)
                            {
                                IsModified = true;
                                sectionLedger.TransactionDate = voucherHeader.TransactionDate;
                            }
                            if (sectionLedger.DocReference != voucherHeader.DocReference)
                            {
                                IsModified = true;
                                sectionLedger.DocReference = voucherHeader.DocReference;
                            }
                            if (sectionLedger.Remarks != remarks)
                            {
                                IsModified = true;
                                sectionLedger.Remarks = remarks;
                            }
                            if (sectionLedger.AccountId != account.AccountId)
                            {
                                IsModified = true;
                                sectionLedger.AccountId = account.AccountId;
                            }

                            if (IsModified)
                            {
                                sectionLedger.Save();
                                sectionLedger.Reload();
                            }

                            sectionLedger = null;
                        }
                    }
                }
            }
        }




        #endregion

        private void removeFromRegisterToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (gridView1.SelectedRowsCount > 0)
            {
                var selectedRows = gridView1.GetSelectedRows();

                var drs = new ArrayList();


                for (var i = 0; i < selectedRows.Length; i++)
                {
                    var drv = gridView1.GetDataRow(selectedRows[i]);
                    drs.Add(drv);
                }

                for (var i = 0; i < selectedRows.Length; i++)
                {
                    var dr = drs[i] as DataRow;
                    if (!Convert.IsDBNull(dr["AccountsReceivableId"]))
                    {
                        var ar = AccountsReceivableTrade.GetById(Convert.ToInt32(dr["AccountsReceivableId"]));
                        ar.IsCancelled = true;
                        ar.Save();
                        ar.Reload();
                        ar = null;
                    }
                    if (!Convert.IsDBNull(dr["AccountsPayableId"]))
                    {
                        var ar = AccountsPayableTrade.GetByAccountsPayableTradeId(Convert.ToInt32(dr["AccountsPayableId"]));
                        ar.IsCancelled = true;
                        ar.Save();
                        ar.Reload();
                        ar = null;
                    }
                    if (!Convert.IsDBNull(dr["AccountsPayableNonTradeId"]))
                    {
                        var ar = AccountsPayableNonTrade.GetByAccountsPayableNonTradeId(Convert.ToInt32(dr["AccountsPayableNonTradeId"]));
                        ar.IsCancelled = true;
                        ar.Save();
                        ar = null;
                    }
                    if (!Convert.IsDBNull(dr["AccountsReceivableNonTradeId"]))
                    {
                        var ar = AccountsReceivableNonTrade.GetByAccountsReceivableNonTradeId(Convert.ToInt32(dr["AccountsReceivableNonTradeId"]));
                        ar.IsCancelled = true;
                        ar.Save();
                        ar.Reload();
                        ar = null;
                    }
                    if (!Convert.IsDBNull(dr["VoucherDetailId"]))
                    {
                        var vdtl = new VoucherDetail();
                        vdtl = vdtl.Load(Convert.ToInt32(dr["VoucherDetailId"]));
                        vdtl.Delete();
                        vdtl.Session.PurgeDeletedObjects();
                    }
                    dr.Delete();
                }
                enterpriseDataset.AccountTransactionDetail.AcceptChanges();
                drs = null;
                selectedRows = null;
            }
        }

        public void ClearReceivables(XPView customers)
        {

            foreach (ViewRecord item in customers)
            {
                ChkCustomerReceivables(Convert.ToInt32(item["CustomerId"]), false, false);
            }

        }

        /// <summary>
        /// Check Customer Receivables and list them in the grid
        /// </summary>
        /// <param name="customerId"></param>
        /// <param name="IsNotify"></param>
        /// <param name="IsClearItems"></param>
        public void ChkCustomerReceivables(int customerId, bool IsNotify = true, bool IsClearItems = true)
        {

            if (IsClearItems)
            {
                this.ClearItems();

            }
            // subscriber = Subscriber.GetByCustomerId(customerId);

            if (customerId > 0)
            {
                Customer cust = Customer.GetByCustomerId(customerId);

                AccountsReceivableTrade ARTrade = new AccountsReceivableTrade();
                XPCollection pendingARs = ARTrade.GetUnPaidReceivablesByCustomerId(customerId, false);
                // XPCollection pendingARs = ARTrade.GetPaidReceivablesByCustomerId(customerId); //, false);

                if (pendingARs.Count > 0)
                {
                    // cust = new Customer();
                    if (IsClearItems)
                    {
                        ClearItems();
                    }
                    foreach (AccountsReceivableTrade art in pendingARs)
                    {
                        AccountsReceivableTrade arHeader = AccountsReceivableTrade.GetById(art.AccountsReceivableId);
                        string refDoc = "";
                        if (arHeader.Reference != null)
                        {
                            //refDoc = arHeader.Reference;
                            if (arHeader.Remarks != null)
                                refDoc += arHeader.Remarks;
                        }
                        else
                            if (arHeader.Remarks != null)
                            refDoc = arHeader.Remarks;

                        refDoc += " - " + cust.CustomerName.Trim();
                        //if (this.xctlVoucherHeader1.TransactionDate.Date <= art.DueDate)
                        //{
                        //    xctlCashReceiptDetails1.AddPaymentItem(art.AccountId, art.Balance - Convert.ToDecimal(billRate.DiscountRate * Convert.ToDecimal(art.Balance) / 100), refDoc, refDoc, art.AccountsReceivableId, 0, Convert.ToInt32(customerId), 0, 0, 0, 0, true);

                        //    xctlCashReceiptDetails2.AddPaymentItem(art.AccountId, art.Balance, refDoc, refDoc, art.AccountsReceivableId, 0, Convert.ToInt32(customerId), 0, 0, 0, 0, true);

                        //    this.radioGroupAdjust.EditValue = this.radioGroupAdjust.Properties.Items[0].Value;
                        //    this.layoutControlItemAdjust.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Always;
                        //    this.checkEditAdjustment.Checked =False;

                        //}
                        //else
                        {
                            this.AddCreditItem(art.AccountId, art.Balance, refDoc, accountsReceivableId: art.AccountsReceivableId, customerId: Convert.ToInt32(customerId), accountsReceivableConfigId: art.AccountsReceivableConfigId);
                            //xctlCashReceiptDetails2.AddPaymentItem(art.AccountId, art.Balance, refDoc, refDoc, art.AccountsReceivableId, 0, Convert.ToInt32(customerId), 0, 0, 0, 0, true);
                            //xctlCashReceiptDetails1.AddPaymentItem(art.AccountId, art.Balance, cust.CustomerName + " - " + arHeader.TransactionDate.ToShortDateString() + " - " + refDoc, refDoc, art.AccountsReceivableId, 0, Convert.ToInt32(customerId));
                            //                  xctlCashReceiptDetails2.AddPaymentItem(art.AccountId, art.Balance, cust.CustomerName + " - " + arHeader.TransactionDate.ToShortDateString() + " - " + refDoc, refDoc, art.AccountsReceivableId, 0, Convert.ToInt32(customerId));                      arHeader = null;
                        }


                    }

                    foreach (AccountsReceivableTrade art in pendingARs)
                    {
                        AccountsReceivableTrade arHeader = AccountsReceivableTrade.GetById(art.AccountsReceivableId);
                        string refDoc = "";
                        if (arHeader.Reference != null)
                        {
                            //refDoc = arHeader.Reference;
                            if (arHeader.Remarks != null)
                                refDoc += arHeader.Remarks;
                        }
                        else
                            if (arHeader.Remarks != null)
                            refDoc = arHeader.Remarks;

                    }
                }
                AccountsReceivableNonTrade ARNonTrade = new AccountsReceivableNonTrade();
                XPCollection pendingARNTs = ARNonTrade.GetUnPaidReceivablesByCustomerId(customerId);
                if (pendingARNTs.Count > 0)
                {
                    // Customer cust = new Customer();
                    //  cust = cust.Load(customerId);
                    if (IsClearItems)
                        ClearItems();
                    foreach (AccountsReceivableNonTrade art in pendingARNTs)
                    {
                        AccountsReceivableNonTrade arNTHeader = new AccountsReceivableNonTrade();
                        arNTHeader = arNTHeader.Load(art.AccountsReceivableNonTradeId);
                        string refDoc = "";
                        if (arNTHeader.Reference != null)
                        {
                            refDoc = arNTHeader.Reference;
                            if (arNTHeader.Remarks != null)
                                refDoc += " - " + arNTHeader.Remarks;
                        }
                        else
                            if (arNTHeader.Remarks != null)
                            refDoc = arNTHeader.Remarks;

                        this.AddCreditItem(art.AccountId, art.Balance, cust.CustomerName + " - " + arNTHeader.TransactionDate.ToShortDateString() + " - " + refDoc, accountsReceivableNonTradeId: art.AccountsReceivableNonTradeId, customerId: Convert.ToInt32(customerId), accountsReceivableConfigId: art.AccountsReceivableConfigId);
                        arNTHeader = null;
                    }

                }
                if (IsNotify)
                    MessageBox.Show(cust.CustomerName + " has NO OUTSTANDING BALANCE", "A/R Notice", MessageBoxButtons.OK);

            }
        }

        /// <summary>
        /// Clears customerledger entries by adjustting entries back to zero
        /// </summary>
        /// <param name="customers"></param>
        /// <param name="accountId"></param>
        /// <param name="refDoc"></param>
        private void ClearCustomerLedger(XPView customers, int accountId, string refDoc = "")
        {

            foreach (ViewRecord item in customers)
            {
                Customer customer = Customer.GetByCustomerId(Convert.ToInt32(item["CustomerId"]));
                CustomerLedger custLedger = null;
                if (customer != null)
                {
                    custLedger = CustomerLedger.GetByCustomerLedgerId(Convert.ToInt32(customer.LastCustomerLedgerId));
                    if (custLedger != null)
                    {
                        if (custLedger.CurrentBalance < 0)
                            this.AddDebitItem(accountId, Math.Abs(custLedger.CurrentBalance), refDoc, customerId: Convert.ToInt32(customer.CustomerId));
                        if (custLedger.CurrentBalance > 0)
                            this.AddCreditItem(accountId, Math.Abs(custLedger.CurrentBalance), refDoc, customerId: Convert.ToInt32(customer.CustomerId));
                    }
                    //  ChkCustomer(Convert.ToInt32(item["CustomerId"]), false, false);
                }
            }

        }

        public void AddDecimalDataColumn(string columnName)
        {
            if (!enterpriseDataset.AccountTransactionDetail.Columns.Contains(columnName))
            {
                DataColumn column = new DataColumn();
                column.Caption = columnName;
                column.ColumnName = columnName;
                column.DataType = typeof(decimal);

                this.enterpriseDataset.AccountTransactionDetail.Columns.Add(column);
                column = null;
            }
        }

        private void clearAllExceptThisToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (gridView1.SelectedRowsCount > 0)
            {
                var preSelectedRows = gridView1.GetSelectedRows();
                DataRowView selectedRow = gridView1.GetFocusedRow() as DataRowView;

                gridView1.SelectAll();
                var selectedRows = gridView1.GetSelectedRows();

                var drs = new ArrayList();

                for (var i = 0; i < preSelectedRows.Length; i++)
                {
                    DataRowView drv = gridView1.GetRow(preSelectedRows[i]) as DataRowView;
                    drs.Add(drv);
                }

                //Delete from Source
                for (var i = 0; i < selectedRows.Length; i++)
                {
                    DataRowView dr = gridView1.GetRow(selectedRows[i]) as DataRowView;

                    // var dr = drs[i] as DataRowView;
                    if (dr != null)
                    {
                        bool IsSelected = false;
                        foreach (DataRowView dt in drs)
                        {
                            if (dr.Equals(dt))
                            {
                                dr["IsSelected"] = true;
                                IsSelected = true;
                                break;
                            }
                        }
                    }
                }

                bool IsAllClear = false;

                while (!IsAllClear)
                {
                    IsAllClear = true;
                    this.gridView1.SelectAll();
                    selectedRows = gridView1.GetSelectedRows();
                    for (var i = 0; i < selectedRows.Length; i++)
                    {
                        DataRowView dr = gridView1.GetRow(selectedRows[i]) as DataRowView;

                        // var dr = drs[i] as DataRowView;
                        if (dr != null)
                        {
                            if (!Convert.ToBoolean(dr["IsSelected"]))
                            {
                                if (!Convert.IsDBNull(dr["VoucherDetailId"]))
                                {
                                    var vdtl = new VoucherDetail();
                                    vdtl = vdtl.Load(Convert.ToInt32(dr["VoucherDetailId"]));
                                    vdtl.Delete();
                                    vdtl.Session.PurgeDeletedObjects();
                                }
                                //   int a = Convert.ToInt32(dr["SeqNo"]);
                                //   int b = Convert.ToInt32(selectedRow["SeqNo"]);
                                //   if (a != b )
                                dr.Delete();
                                IsAllClear = false;
                            }
                        }
                    }


                }
                this.gridView1.SelectAll();
                selectedRows = gridView1.GetSelectedRows();
                for (var i = 0; i < selectedRows.Length; i++)
                {
                    DataRowView dr = gridView1.GetRow(selectedRows[i]) as DataRowView;

                    // var dr = drs[i] as DataRowView;
                    if (dr != null)
                    {
                        dr["IsSelected"] = false;
                    }
                }
                enterpriseDataset.AccountTransactionDetail.AcceptChanges();

                drs = null;
                selectedRows = null;
            }


        }

        private void clearAllExceptSelected(object sender, EventArgs e)
        {
            var selectedRows = gridView1.GetSelectedRows();
            var drs = new ArrayList();

            //if (gridView1.SelectedRowsCount > 0)
            //{
            //    var preSelectedRows = gridView1.GetSelectedRows();
            //    DataRowView selectedRow = gridView1.GetFocusedRow() as DataRowView;

            //    gridView1.SelectAll();


            //    for (var i = 0; i < preSelectedRows.Length; i++)
            //    {
            //        DataRowView drv = gridView1.GetRow(preSelectedRows[i]) as DataRowView;
            //        drs.Add(drv);
            //    }

            //    //Delete from Source
            //    for (var i = 0; i < selectedRows.Length; i++)
            //    {
            //        DataRowView dr = gridView1.GetRow(selectedRows[i]) as DataRowView;

            //        // var dr = drs[i] as DataRowView;
            //        if (dr != null)
            //        {
            //            bool IsSelected = false;
            //            foreach (DataRowView dt in drs)
            //            {
            //                if (dr.Equals(dt))
            //                {
            //                    dr["IsSelected"] = true;
            //                    IsSelected = true;
            //                    break;
            //                }
            //            }
            //        }
            //    }
            //}

            bool IsAllClear = false;

            while (!IsAllClear)
            {
                IsAllClear = true;
                this.gridView1.SelectAll();
                selectedRows = gridView1.GetSelectedRows();
                for (var i = 0; i < selectedRows.Length; i++)
                {
                    DataRowView dr = gridView1.GetRow(selectedRows[i]) as DataRowView;

                    // var dr = drs[i] as DataRowView;
                    if (dr != null)
                    {
                        if (!Convert.ToBoolean(dr["IsSelected"]))
                        {
                            if (!Convert.IsDBNull(dr["VoucherDetailId"]))
                            {
                                var vdtl = new VoucherDetail();
                                vdtl = vdtl.Load(Convert.ToInt32(dr["VoucherDetailId"]));
                                vdtl.Delete();
                                vdtl.Session.PurgeDeletedObjects();
                            }
                            //   int a = Convert.ToInt32(dr["SeqNo"]);
                            //   int b = Convert.ToInt32(selectedRow["SeqNo"]);
                            //   if (a != b )
                            dr.Delete();
                            IsAllClear = false;
                        }
                    }
                }


            }

            this.gridView1.SelectAll();
            selectedRows = gridView1.GetSelectedRows();
            for (var i = 0; i < selectedRows.Length; i++)
            {
                DataRowView dr = gridView1.GetRow(selectedRows[i]) as DataRowView;

                // var dr = drs[i] as DataRowView;
                if (dr != null)
                {
                    dr["IsSelected"] = false;
                }
            }
            enterpriseDataset.AccountTransactionDetail.AcceptChanges();

            drs = null;
            selectedRows = null;
        }


    


        public void SaveLayout(string name, bool IsSaveToCommon = false)
        {
            McREAD.Utilities.CFunctions.SaveLayoutToXML(name, this.gridView1, HomeFolder: Enterprise.Controls.Globals.SettingsFolder, IsSaveToCommon: IsSaveToCommon);

        }
        public void RestoreLayout(string name, bool IsRestoreFromCommon = false)
        {
            McREAD.Utilities.CFunctions.RestoreLayoutFromXML(name, this.gridView1, HomeFolder: Enterprise.Controls.Globals.SettingsFolder, IsRestoreFromCommon: IsRestoreFromCommon);
        }

        private void gridView1_PopupMenuShowing(object sender, PopupMenuShowingEventArgs e)
        {
            if (e.HitInfo.InDataRow)
            {
                e.Menu.Items.Add(new DXMenuItem("Delete Selected Item/s", toolStripDeleteItem_Click));
                e.Menu.Items.Add(new DXMenuItem("Clear Items", clearItemsToolStripMenuItem_Click));
                e.Menu.Items.Add(new DXMenuItem("Reload Chart Of Accounts", reloadChartOfAccountsToolStripMenuItem_Click));
                if (CurrentRowSelected != null)
                {
                    if (!Convert.IsDBNull(CurrentRowSelected["VoucherId"]))
                    {
                        if (Convert.ToInt32(CurrentRowSelected["VoucherId"]) > 0)
                        {
                            e.Menu.Items.Add(new DXMenuItem("Preview Source Voucher", previewVoucherToolStripMenuItem_Click));
                        }
                    }

                    if (!Convert.IsDBNull(CurrentRowSelected["AccountsReceivableId"]))
                    {
                        e.Menu.Items.Add(new DXMenuItem("Remove From A/R Register", removeFromRegisterToolStripMenuItem_Click));
                    }
                    if (!Convert.IsDBNull(CurrentRowSelected["AccountsPayableId"]))
                    {     
                        e.Menu.Items.Add(new DXMenuItem("Remove From A/P Register", removeFromRegisterToolStripMenuItem_Click));
                    }
                    if (!Convert.IsDBNull(CurrentRowSelected["SubsidiaryAccountId"]))
                        e.Menu.Items.Add(new DXMenuItem("Remove From Subsidiary Register", removeFromRegisterToolStripMenuItem_Click));
                }
                if (this.bank != null)
                    e.Menu.Items.Add(new DXMenuItem("Show Check Info", showCheckInfoItemsToolStripMenuItem_Click));

                e.Menu.Items.Add(new DXMenuItem("Clear All Except Selected", clearAllExceptThisToolStripMenuItem_Click));
                e.Menu.Items.Add(new DXMenuItem("Clear All Except Marked Selected", clearAllExceptSelected));
            }
        }

        private void previewVoucherToolStripMenuItem_Click(object sender, EventArgs e)
        {
            PreviewVoucher();
        }

        private void showCheckInfoItemsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            RaiseOnCheckIssuanceEnabledEvent();
        }

        private void repositoryItemSearchLookUpEditAccountId_CloseUp(object sender, DevExpress.XtraEditors.Controls.CloseUpEventArgs e)
        {
            SearchLookUpEdit searchLookUp = (sender as SearchLookUpEdit);
            searchLookUp.SaveGridLayout(this.Name);
        }

        private void repositoryItemSearchLookUpEditAccountId_Popup(object sender, EventArgs e)
        {
            SearchLookUpEdit searchLookUp = (sender as SearchLookUpEdit);
            searchLookUp.RestoreGridLayout(this.Name);
        }

        private void repositoryItemSearchLookUpEdit1View_PopupMenuShowing(object sender, PopupMenuShowingEventArgs e)
        {
            GridView view = sender as GridView;
            view.GridView_PopupMenuShowing(sender, e);
        }

        private void clearNotSelectedToolStripMenuItem_Click(object sender, EventArgs e)
        {


            if (gridView1.SelectedRowsCount > 0)
            {
                var preSelectedRows = gridView1.GetSelectedRows();
                DataRowView selectedRow = gridView1.GetFocusedRow() as DataRowView;
                gridView1.SelectAll();
                var selectedRows = gridView1.GetSelectedRows();

                var drs = new ArrayList();

                for (var i = 0; i < preSelectedRows.Length; i++)
                {
                    DataRowView drv = gridView1.GetRow(preSelectedRows[i]) as DataRowView;
                    drs.Add(drv);
                }

                //Delete from Source
                for (var i = 0; i < selectedRows.Length; i++)
                {
                    DataRowView dr = gridView1.GetRow(selectedRows[i]) as DataRowView;

                    // var dr = drs[i] as DataRowView;
                    if (dr != null)
                    {
                        bool IsSelected = false;
                        foreach (DataRowView dt in drs)
                        {
                            if (dr.Equals(dt))
                            {
                                dr["IsSelected"] = true;
                                IsSelected = true;
                                break;
                            }
                        }
                    }
                }

                bool IsAllClear = false;

                while (!IsAllClear)
                {
                    IsAllClear = true;
                    this.gridView1.SelectAll();
                    selectedRows = gridView1.GetSelectedRows();
                    for (var i = 0; i < selectedRows.Length; i++)
                    {
                        DataRowView dr = gridView1.GetRow(selectedRows[i]) as DataRowView;

                        // var dr = drs[i] as DataRowView;
                        if (dr != null)
                        {
                            if (!Convert.ToBoolean(dr["IsSelected"]))
                            {
                                if (!Convert.IsDBNull(dr["VoucherDetailId"]))
                                {
                                    var vdtl = new VoucherDetail();
                                    vdtl = vdtl.Load(Convert.ToInt32(dr["VoucherDetailId"]));
                                    vdtl.Delete();
                                    vdtl.Session.PurgeDeletedObjects();
                                }
                                //   int a = Convert.ToInt32(dr["SeqNo"]);
                                //   int b = Convert.ToInt32(selectedRow["SeqNo"]);
                                //   if (a != b )
                                dr.Delete();
                                IsAllClear = false;
                            }
                        }
                    }


                }
                this.gridView1.SelectAll();
                selectedRows = gridView1.GetSelectedRows();
                for (var i = 0; i < selectedRows.Length; i++)
                {
                    DataRowView dr = gridView1.GetRow(selectedRows[i]) as DataRowView;

                    // var dr = drs[i] as DataRowView;
                    if (dr != null)
                    {
                        dr["IsSelected"] = false;
                    }
                }
                enterpriseDataset.AccountTransactionDetail.AcceptChanges();

                drs = null;
                selectedRows = null;
            }


        }


        public bool IsSummaryBalanced()
        {
            decimal totalDebit = 0;
            decimal totalCredit = 0;

            foreach (DataRowView dr in this.accountTransactionDetailBindingSource)
            {
                if (!Convert.IsDBNull(dr["Debit"]))
                {
                    totalDebit += Convert.ToDecimal(dr["Debit"]);
                }
                if (!Convert.IsDBNull(dr["Credit"]))
                {
                    totalCredit += Convert.ToDecimal(dr["Credit"]);
                }

            }

            return totalDebit == totalCredit;
        }

        private void gridView1_RowStyle(object sender, RowStyleEventArgs e)
        {

        }
    }
}
