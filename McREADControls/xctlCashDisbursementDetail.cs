using System;
using System.Data;
using System.Collections;
using System.Windows.Forms;
using DevExpress.XtraEditors;
using DevExpress.XtraGrid.Views.Grid;
using Enterprise.Types.GeneratedTypes.XPO;
using DevExpress.Xpo;
using System.Drawing;

namespace Enterprise.Controls
{
    public partial class xctlCashDisbursementDetail : DevExpress.XtraEditors.XtraUserControl
    {
    

        // Declare the delegate (if using non-generic pattern).
        public delegate void OnAccountUpdatedEventHandler(object sender, AccountUpdatedEventArgs e);

        // Declare the event.
        public event OnAccountUpdatedEventHandler OnAccountUpdatedEvent;

        // Wrap the event in a protected virtual method
        // to enable derived classes to raise the event.
        private AccountUpdatedEventArgs arg = null;
   protected virtual void RaiseOnAccountUpdatedEvent()
        {          
            // Raise the event by using the () operator.
            if (OnAccountUpdatedEvent != null)
                OnAccountUpdatedEvent(this, arg);
        }
        public xctlCashDisbursementDetail()
        {
            InitializeComponent();
            //this..layoutControl1.SetLayoutControlDefaultOptions();

        }

        private int rowHandle;
        private bool IsCheckIssuanceActivated = false;
        private Bank xBank;
        private bool hasSubsidiary = false;
        private Enterprise.Controls.xctlAccountDetails xctlAccDtls = new xctlAccountDetails();
        private bool Flipflop = false;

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
        public CompanyAccountingSetup AccountingSetup
        {
            get;
            set;
        }


        public delegate void OnVoucherDetailSavedEventHandler(object sender, EventArgs e);

        public event OnVoucherDetailSavedEventHandler OnVoucherDetailSavedEvent;

        protected virtual void RaiseOnVoucherDetailSavedEvent()
        {
            if (OnVoucherDetailSavedEvent != null)
            {
                OnVoucherDetailSavedEvent(this, new EventArgs());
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
            OnCheckIssuanceEnabledEvent(this, new EventArgs());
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



        private void xctlAccountDetails_Load(object sender, EventArgs e)
        {
            if (!Enterprise.Controls.Globals.IsInDesignMode())
            {
                this.xpDataViewChartOfAccount1.LoadData();
              //  chartOfAccountTableAdapter.FillByCashReceiptItemOnly(enterpriseDataset.ChartOfAccount);
                xctlAccDtls.Tag = Tag as Personnel;
            }
        }

        public void SetChartOfAccountFilter(string criteria)
        {
           this.xpDataViewChartOfAccount1.FilterString = criteria;
        }

        public void ClearPaymentItems()
        {
            enterpriseDataset.AccountTransactionDetail.Rows.Clear();
        }
        public void AddPaymentItem(int AccountId, decimal Amount, string additionalInfo = "", string remarks = "", int accountsReceivableId = 0, int accountsReceivableNonTradeId = 0, int customerId = 0, int contactId = 0, int memberId = 0, int personnelId = 0, int providerId = 0, bool IsUseShortName = false, int? AccountsReceivableConfigId = null, int branchId = 0, int? SubsidiaryAccountId = null)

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
                    if (AccountsReceivableConfigId != null)
                        dr["AccountsReceivableConfigId"] = Convert.ToInt32(AccountsReceivableConfigId);
                    else
                    {
                        AccountsReceivableTrade art = AccountsReceivableTrade.GetByAccountsReceivableTradeId(accountsReceivableId);
                        if (art != null)
                            dr["AccountsReceivableConfigId"] = Convert.ToInt32(art.AccountsReceivableConfigId);
                    }
                }
                if (accountsReceivableNonTradeId > 0)
                {
                    dr["AccountsReceivableNonTradeId"] = accountsReceivableNonTradeId;
                    if (AccountsReceivableConfigId != null)
                        dr["AccountsReceivableConfigId"] = Convert.ToInt32(AccountsReceivableConfigId);
                    else
                    {
                        AccountsReceivableNonTrade art = AccountsReceivableNonTrade.GetByAccountsReceivableNonTradeId(accountsReceivableNonTradeId);
                        if (art != null)
                            dr["AccountsReceivableConfigId"] = Convert.ToInt32(art.AccountsReceivableConfigId);
                    }
                }
                if (customerId > 0)
                {
                    dr["CustomerId"] = customerId;
                }
                if (memberId > 0)
                {
                    dr["MemberId"] = memberId;
                }
                if (branchId > 0)
                {
                    dr["BranchId"] = branchId;
                }
                if (contactId > 0)
                {
                    dr["ContactId"] = contactId;
                }
                if (personnelId > 0)
                {
                    dr["PersonnelId"] = personnelId;
                }
                if (SubsidiaryAccountId != null)
                {
                    dr["SubsidiaryAccountId"] = SubsidiaryAccountId;
                }
                if (providerId > 0)
                {
                    dr["ProviderId"] = providerId;
                }
                if (!IsUseShortName)
                    dr["AccountName"] = acc.AccountName;
                else
                    if (acc.AccountShortName != null)
                    dr["AccountName"] = acc.AccountShortName;

                if (additionalInfo != string.Empty)
                {
                    if (dr["AccountName"].ToString() != "")
                        dr["AccountName"] += " - " + additionalInfo;
                    else
                        dr["AccountName"] = additionalInfo;
                }

                if (remarks != "")
                    dr["Remarks"] = remarks;
                enterpriseDataset.AccountTransactionDetail.Rows.Add(dr);
                acc = null;
            }
        }

        public void AddExpenseItem(int AccountId, decimal Amount, string additionalInfo = "", string remarks = "", int? accountsPayableId = null, int? accountsPayableNonTradeId = null, int? customerId = null, int? contactId = null, int? memberId = null, int? personnelId = null, int? providerId = null, bool IsUseShortName = false, int? branchId = null, int? subsidiaryAccountId = null)
        {
            if (AccountId > 0)
            {
                var dr = enterpriseDataset.AccountTransactionDetail.NewRow();
                var acc = new ChartOfAccount();
                acc = acc.Load(AccountId);
                dr["AccountId"] = AccountId;
                dr["Debit"] = Amount;
                if (accountsPayableId != null)
                {
                    dr["AccountsPayableId"] = (int)accountsPayableId;
                }
                if (accountsPayableNonTradeId != null)
                {
                    dr["AccountsPayableNonTradeId"] = (int)accountsPayableNonTradeId;
                }
                if (customerId != null)
                {
                    dr["CustomerId"] = (int)customerId;
                }
                if (memberId != null)
                {
                    dr["ClientId"] = (int)memberId;
                }
                if (contactId != null)
                {
                    dr["ContactId"] = (int)contactId;
                }
                if (personnelId != null)
                {
                    dr["PersonnelId"] = (int)personnelId;
                }
                if (providerId != null)
                {
                    dr["ProviderId"] = (int)providerId;
                }
                if (branchId != null)
                {
                    dr["ProviderId"] = (int)branchId;
                }

                if (!IsUseShortName)
                    dr["AccountName"] = acc.AccountName;
                else
                    if (acc.AccountShortName != null)
                    dr["AccountName"] = acc.AccountShortName;

                if (additionalInfo != string.Empty)
                {
                    if (dr["AccountName"].ToString() != "")
                        dr["AccountName"] += " - " + additionalInfo;
                    else
                        dr["AccountName"] = additionalInfo;
                }

                if (remarks != "")
                    dr["Remarks"] = remarks;
                enterpriseDataset.AccountTransactionDetail.Rows.Add(dr);
                acc = null;
            }
        }

        public void saveVoucherDetail(VoucherHeader voucherHeader, Decimal debitAmount, int debitAccountId, JournalHeader journalHeader)
        {
            var voucherDetail = new VoucherDetail();
            voucherDetail.VoucherId = voucherHeader.VoucherId;
            voucherDetail.AccountId = debitAccountId;

            if (debitAmount > 0)
                voucherDetail.Debit = debitAmount;

            else
                voucherDetail.Credit = Math.Abs(debitAmount);


            if (!Convert.IsDBNull(voucherHeader.CustomerId))
            {
                voucherDetail.CustomerId = voucherHeader.CustomerId;
            }
            if (!Convert.IsDBNull(voucherHeader.ProviderId))
            {
                voucherDetail.ProviderId = voucherHeader.ProviderId;
            }
            if (!Convert.IsDBNull(voucherHeader.ContactId))
            {
                voucherDetail.ContactId = voucherHeader.ContactId;
            }
            if (!Convert.IsDBNull(voucherHeader.PersonnelId))
            {
                voucherDetail.PersonnelId = voucherHeader.PersonnelId;
            }
            if (!Convert.IsDBNull(voucherHeader.MemberId))
            {
                voucherDetail.MemberId = voucherHeader.MemberId;
            }
            if (!Convert.IsDBNull(voucherHeader.BranchId))
            {
                voucherDetail.BranchId = voucherHeader.BranchId;
            }
            if (!Convert.IsDBNull(voucherHeader.SubsidiaryAccountId))
            {
                voucherDetail.SubsidiaryAccountId = voucherHeader.SubsidiaryAccountId;
            }
            //if (!Convert.IsDBNull(voucher)
            //{
            //    voucherDtl.Remarks = Convert.ToString(drv["Remarks"]);
            //}

            voucherDetail.TransactionDate = voucherHeader.TransactionDate;
            voucherDetail.Save();
            voucherDetail = null;

            //if (journalHeader != null)
            //{
            //    var journalDetail = new JournalDetail();
            //    journalDetail.JournalHeaderId = journalHeader.JournalHeaderId;
            //    journalDetail.AccountId = debitAccountId;

            //    journalDetail.Debit = debitAmount;
            //    if (!Convert.IsDBNull(journalHeader.CustomerId))
            //    {
            //        journalDetail.CustomerId = journalHeader.CustomerId;
            //    }
            //    if (!Convert.IsDBNull(journalHeader.ProviderId))
            //    {
            //        journalDetail.ProviderId = journalHeader.ProviderId;
            //    }
            //    if (!Convert.IsDBNull(journalHeader.ContactId))
            //    {
            //        journalDetail.ContactId = journalHeader.ContactId;
            //    }
            //    if (!Convert.IsDBNull(journalHeader.PersonnelId))
            //    {
            //        journalDetail.PersonnelId = journalHeader.PersonnelId;
            //    }
            //    if (!Convert.IsDBNull(journalHeader.ClientId))
            //    {
            //        journalDetail.ClientId = journalHeader.ClientId;
            //    }
            //if (!Convert.IsDBNull(drv["AccountsReceivableId"]))
            //{
            //    voucherDetail.AccountsReceivableId = Convert.ToInt32(drv["AccountsReceivableId"]);
            //}
            //if (!Convert.IsDBNull(drv["AccountsReceivableNonTradeId"]))
            //{
            //    voucherDetail.AccountsReceivableNonTradeId = Convert.ToInt32(drv["AccountsReceivableNonTradeId"]);
            //}
            //if (!Convert.IsDBNull(drv["AccountsPayableId"]))
            //{
            //    voucherDetail.AccountsPayableId = Convert.ToInt32(drv["AccountsPayableId"]);
            //}
            //if (!Convert.IsDBNull(drv["AccountsPayableNonTradeId"]))
            //{
            //    voucherDetail.AccountsPayableNonTradeId = Convert.ToInt32(drv["AccountsPayableNonTradeId"]);
            //}
            //journalDetail.Save();
            //journalDetail = null;
            //}

            foreach (DataRowView drv in accountTransactionDetailBindingSource)
            {
                var voucherDtl = new VoucherDetail();
                voucherDtl.VoucherId = voucherHeader.VoucherId;
                voucherDtl.AccountId = Convert.ToInt32(drv["AccountId"]);
                if (!Convert.IsDBNull(drv["Credit"]))
                {
                    voucherDtl.Credit = Convert.ToDecimal(drv["Credit"]);
                }
                if (!Convert.IsDBNull(drv["Debit"]))
                {
                    voucherDtl.Debit = Convert.ToDecimal(drv["Debit"]);
                }
                if (!Convert.IsDBNull(drv["CustomerId"]))
                {
                    voucherDtl.CustomerId = Convert.ToInt32(drv["CustomerId"]);
                }
                if (!Convert.IsDBNull(drv["ProviderId"]))
                {
                    voucherDtl.ProviderId = Convert.ToInt32(drv["ProviderId"]);
                }
                if (!Convert.IsDBNull(drv["ContactId"]))
                {
                    voucherDtl.ContactId = Convert.ToInt32(drv["ContactId"]);
                }
                if (!Convert.IsDBNull(drv["PersonnelId"]))
                {
                    voucherDtl.PersonnelId = Convert.ToInt32(drv["PersonnelId"]);
                }
                if (!Convert.IsDBNull(drv["ClientId"]))
                {
                    voucherDtl.MemberId = Convert.ToInt32(drv["ClientId"]);
                }
                if (!Convert.IsDBNull(drv["SubsidiaryAccountId"]))
                {
                    voucherDtl.SubsidiaryAccountId = Convert.ToInt32(drv["SubsidiaryAccountId"]);
                }
                if (!Convert.IsDBNull(drv["MemberId"]))
                {
                    voucherDtl.MemberId = Convert.ToInt32(drv["MemberId"]);
                }

                if (!Convert.IsDBNull(drv["BranchId"]))
                {
                    voucherDtl.BranchId = Convert.ToInt32(drv["BranchId"]);
                }
                if
                    (!Convert.IsDBNull(drv["AccountsReceivableId"]))
                {
                    voucherDtl.AccountsReceivableId = Convert.ToInt32(drv["AccountsReceivableId"]);
                }
                if (!Convert.IsDBNull(drv["AccountsReceivableNonTradeId"]))
                {
                    voucherDtl.AccountsReceivableNonTradeId = Convert.ToInt32(drv["AccountsReceivableNonTradeId"]);
                }
                if (!Convert.IsDBNull(drv["AccountsPayableId"]))
                {
                    voucherDtl.AccountsPayableId = Convert.ToInt32(drv["AccountsPayableId"]);
                }
                if (!Convert.IsDBNull(drv["AccountsPayableNonTradeId"]))
                {
                    voucherDtl.AccountsPayableNonTradeId = Convert.ToInt32(drv["AccountsPayableNonTradeId"]);
                }
                if (!Convert.IsDBNull(drv["AccountsPayableConfigId"]))
                {
                    voucherDtl.AccountsPayableId = Convert.ToInt32(drv["AccountsPayableConfigId"]);
                }
                if (!Convert.IsDBNull(drv["AccountsReceivableConfigId"]))
                {
                    voucherDtl.AccountsPayableNonTradeId = Convert.ToInt32(drv["AccountsReceivableConfigId"]);
                }
                voucherDtl.TransactionDate = voucherHeader.TransactionDate;
                voucherDtl.Save();


                if (journalHeader != null)
                {
                    var journalDtl = new JournalDetail();
                    journalDtl.JournalHeaderId = journalHeader.JournalHeaderId;
                    journalDtl.AccountId = Convert.ToInt32(drv["AccountId"]);
                    if (!Convert.IsDBNull(drv["Credit"]))
                    {
                        journalDtl.Credit = Convert.ToDecimal(drv["Credit"]);
                    }
                    if (!Convert.IsDBNull(drv["Debit"]))
                    {
                        journalDtl.Debit = Convert.ToDecimal(drv["Debit"]);
                    }
                    if (!Convert.IsDBNull(drv["CustomerId"]))
                    {
                        journalDtl.CustomerId = Convert.ToInt32(drv["CustomerId"]);
                    }
                    if (!Convert.IsDBNull(drv["ProviderId"]))
                    {
                        journalDtl.ProviderId = Convert.ToInt32(drv["ProviderId"]);
                    }
                    if (!Convert.IsDBNull(drv["ContactId"]))
                    {
                        journalDtl.ContactId = Convert.ToInt32(drv["ContactId"]);
                    }
                    if (!Convert.IsDBNull(drv["PersonnelId"]))
                    {
                        journalDtl.PersonnelId = Convert.ToInt32(drv["PersonnelId"]);
                    }
                    if (!Convert.IsDBNull(drv["ClientId"]))
                    {
                        journalDtl.ClientId = Convert.ToInt32(drv["ClientId"]);
                    }
                    if (!Convert.IsDBNull(drv["AccountsReceivableId"]))
                    {
                        journalDtl.AccountsReceivableId = Convert.ToInt32(drv["AccountsReceivableId"]);
                    }
                    if (!Convert.IsDBNull(drv["AccountsReceivableNonTradeId"]))
                    {
                        journalDtl.AccountsReceivableNonTradeId = Convert.ToInt32(drv["AccountsReceivableNonTradeId"]);
                    }
                    if (!Convert.IsDBNull(drv["AccountsPayableId"]))
                    {
                        journalDtl.AccountsPayableId = Convert.ToInt32(drv["AccountsPayableId"]);
                    }
                    if (!Convert.IsDBNull(drv["AccountsPayableNonTradeId"]))
                    {
                        journalDtl.AccountsPayableNonTradeId = Convert.ToInt32(drv["AccountsPayableNonTradeId"]);
                    }
                    journalDtl.Save();
                }
            }

            RaiseOnVoucherDetailSavedEvent();
        }

 
        public void saveExpensesToVoucherDetails(VoucherHeader voucherHeader, Decimal creditAmount, int creditAccountId, int SourceFundSubsidiaryAccountId, JournalHeader journalHeader, Session session=null)
        {

            if (session == null)
                session = new Session();

            //if (journalHeader != null)
            //{
            //    var journalDetail = new JournalDetail();
            //    journalDetail.JournalHeaderId = journalHeader.JournalHeaderId;
            //    journalDetail.AccountId = debitAccountId;

            //    journalDetail.Debit = debitAmount;
            //    if (!Convert.IsDBNull(journalHeader.CustomerId))
            //    {
            //        journalDetail.CustomerId = journalHeader.CustomerId;
            //    }
            //    if (!Convert.IsDBNull(journalHeader.ProviderId))
            //    {
            //        journalDetail.ProviderId = journalHeader.ProviderId;
            //    }
            //    if (!Convert.IsDBNull(journalHeader.ContactId))
            //    {
            //        journalDetail.ContactId = journalHeader.ContactId;
            //    }
            //    if (!Convert.IsDBNull(journalHeader.PersonnelId))
            //    {
            //        journalDetail.PersonnelId = journalHeader.PersonnelId;
            //    }
            //    if (!Convert.IsDBNull(journalHeader.ClientId))
            //    {
            //        journalDetail.ClientId = journalHeader.ClientId;
            //    }
                //if (!Convert.IsDBNull(drv["AccountsReceivableId"]))
                //{
                //    voucherDetail.AccountsReceivableId = Convert.ToInt32(drv["AccountsReceivableId"]);
                //}
                //if (!Convert.IsDBNull(drv["AccountsReceivableNonTradeId"]))
                //{
                //    voucherDetail.AccountsReceivableNonTradeId = Convert.ToInt32(drv["AccountsReceivableNonTradeId"]);
                //}
                //if (!Convert.IsDBNull(drv["AccountsPayableId"]))
                //{
                //    voucherDetail.AccountsPayableId = Convert.ToInt32(drv["AccountsPayableId"]);
                //}
                //if (!Convert.IsDBNull(drv["AccountsPayableNonTradeId"]))
                //{
                //    voucherDetail.AccountsPayableNonTradeId = Convert.ToInt32(drv["AccountsPayableNonTradeId"]);
                //}
                //journalDetail.Save();
                //journalDetail = null;
            //}

            foreach (DataRowView drv in accountTransactionDetailBindingSource)
            {
                var voucherDtl = new VoucherDetail(session);
                voucherDtl.VoucherId = voucherHeader.VoucherId;
                voucherDtl.AccountId = Convert.ToInt32(drv["AccountId"]);
                if (!Convert.IsDBNull(drv["Credit"]))
                {
                    voucherDtl.Credit = Convert.ToDecimal(drv["Credit"]);
                }
                if (!Convert.IsDBNull(drv["Debit"]))
                {
                    voucherDtl.Debit = Convert.ToDecimal(drv["Debit"]);
                }
                if (!Convert.IsDBNull(drv["CustomerId"]))
                {
                    voucherDtl.CustomerId = Convert.ToInt32(drv["CustomerId"]);
                }
                if (!Convert.IsDBNull(drv["ProviderId"]))
                {
                    voucherDtl.ProviderId = Convert.ToInt32(drv["ProviderId"]);
                }
                if (!Convert.IsDBNull(drv["ContactId"]))
                {
                    voucherDtl.ContactId = Convert.ToInt32(drv["ContactId"]);
                }
                if (!Convert.IsDBNull(drv["PersonnelId"]))
                {
                    voucherDtl.PersonnelId = Convert.ToInt32(drv["PersonnelId"]);
                }
                if (!Convert.IsDBNull(drv["ClientId"]))
                {
                    voucherDtl.MemberId = Convert.ToInt32(drv["ClientId"]);
                }
                if (!Convert.IsDBNull(drv["SubsidiaryAccountId"]))
                {
                    voucherDtl.SubsidiaryAccountId = Convert.ToInt32(drv["SubsidiaryAccountId"]);
                }
                if (!Convert.IsDBNull(drv["MemberId"]))
                {
                    voucherDtl.MemberId = Convert.ToInt32(drv["MemberId"]);
                }

                if (!Convert.IsDBNull(drv["BranchId"]))
                {
                    voucherDtl.BranchId = Convert.ToInt32(drv["BranchId"]);
                }
                if (!Convert.IsDBNull(drv["AccountsReceivableId"]))
                {
                    voucherDtl.AccountsReceivableId = Convert.ToInt32(drv["AccountsReceivableId"]);
                }
                if (!Convert.IsDBNull(drv["AccountsReceivableNonTradeId"]))
                {
                    voucherDtl.AccountsReceivableNonTradeId = Convert.ToInt32(drv["AccountsReceivableNonTradeId"]);
                }
                if (!Convert.IsDBNull(drv["AccountsPayableId"]))
                {
                    voucherDtl.AccountsPayableId = Convert.ToInt32(drv["AccountsPayableId"]);
                }
                if (!Convert.IsDBNull(drv["AccountsPayableNonTradeId"]))
                {
                    voucherDtl.AccountsPayableNonTradeId = Convert.ToInt32(drv["AccountsPayableNonTradeId"]);
                }
                if (!Convert.IsDBNull(drv["Remarks"]))
                {
                    voucherDtl.Remarks = Convert.ToString(drv["Remarks"]);
                }
                voucherDtl.TransactionDate = voucherHeader.TransactionDate;
                voucherDtl.Save();

                /*
                if (journalHeader != null)
                {
                    var journalDtl = new JournalDetail();
                    journalDtl.JournalHeaderId = journalHeader.JournalHeaderId;
                    journalDtl.AccountId = Convert.ToInt32(drv["AccountId"]);
                    if (!Convert.IsDBNull(drv["Credit"]))
                    {
                        journalDtl.Debit = Convert.ToDecimal(drv["Credit"]);
                    }
                    if (!Convert.IsDBNull(drv["Debit"]))
                    {
                        journalDtl.Debit = Convert.ToDecimal(drv["Debit"]);
                    }
                    if (!Convert.IsDBNull(drv["CustomerId"]))
                    {
                        journalDtl.CustomerId = Convert.ToInt32(drv["CustomerId"]);
                    }
                    if (!Convert.IsDBNull(drv["ProviderId"]))
                    {
                        journalDtl.ProviderId = Convert.ToInt32(drv["ProviderId"]);
                    }
                    if (!Convert.IsDBNull(drv["ContactId"]))
                    {
                        journalDtl.ContactId = Convert.ToInt32(drv["ContactId"]);
                    }
                    if (!Convert.IsDBNull(drv["PersonnelId"]))
                    {
                        journalDtl.PersonnelId = Convert.ToInt32(drv["PersonnelId"]);
                    }
                    if (!Convert.IsDBNull(drv["ClientId"]))
                    {
                        journalDtl.ClientId = Convert.ToInt32(drv["ClientId"]);
                    }
                    if (!Convert.IsDBNull(drv["AccountsReceivableId"]))
                    {
                        journalDtl.AccountsReceivableId = Convert.ToInt32(drv["AccountsReceivableId"]);
                    }
                    if (!Convert.IsDBNull(drv["AccountsReceivableNonTradeId"]))
                    {
                        journalDtl.AccountsReceivableNonTradeId = Convert.ToInt32(drv["AccountsReceivableNonTradeId"]);
                    }
                    if (!Convert.IsDBNull(drv["AccountsPayableId"]))
                    {
                        journalDtl.AccountsPayableId = Convert.ToInt32(drv["AccountsPayableId"]);
                    }
                    if (!Convert.IsDBNull(drv["AccountsPayableNonTradeId"]))
                    {
                        journalDtl.AccountsPayableNonTradeId = Convert.ToInt32(drv["AccountsPayableNonTradeId"]);
                    }
                    journalDtl.Save();
                }
                */
            }

            //Save the credit side source fund


            var voucherDetail = new VoucherDetail(session);
            voucherDetail.VoucherId = voucherHeader.VoucherId;
            voucherDetail.AccountId = creditAccountId;

            voucherDetail.Credit = creditAmount;

            if (!Convert.IsDBNull(voucherHeader.CustomerId))
            {
                voucherDetail.CustomerId = voucherHeader.CustomerId;
            }
            if (!Convert.IsDBNull(voucherHeader.ProviderId))
            {
                voucherDetail.ProviderId = voucherHeader.ProviderId;
            }
            if (!Convert.IsDBNull(voucherHeader.ContactId))
            {
                voucherDetail.ContactId = voucherHeader.ContactId;
            }
            if (!Convert.IsDBNull(voucherHeader.PersonnelId))
            {
                voucherDetail.PersonnelId = voucherHeader.PersonnelId;
            }
            if (!Convert.IsDBNull(voucherHeader.MemberId))
            {
                voucherDetail.MemberId = voucherHeader.MemberId;
            }
            if (!Convert.IsDBNull(voucherHeader.SubsidiaryAccountId))
            {
                voucherDetail.SubsidiaryAccountId = Convert.ToInt32(voucherHeader.SubsidiaryAccountId);
            }
           if (SourceFundSubsidiaryAccountId > 0)
            {
                voucherDetail.SubsidiaryAccountId = Convert.ToInt32(SourceFundSubsidiaryAccountId);
            }  

            if (!Convert.IsDBNull(voucherHeader.BranchId))
            {
                voucherDetail.BranchId = Convert.ToInt32(voucherHeader.BranchId);
            }
            if (voucherHeader.Particulars!=null)
            {
                voucherDetail.Remarks = voucherHeader.Particulars;
            }
            voucherDetail.TransactionDate = voucherHeader.TransactionDate;
            voucherDetail.Save();
            voucherDetail = null;

            RaiseOnVoucherDetailSavedEvent();
        }

       private void gridView1_RowUpdated(object sender, DevExpress.XtraGrid.Views.Base.RowObjectEventArgs e)
        {
            if (Convert.ToDouble(colDebit.SummaryItem.SummaryValue) > 0 || Convert.ToDouble(colCredit.SummaryItem.SummaryValue) > 0)
            {
                     TotalAmount = Convert.ToDouble(colCredit.SummaryItem.SummaryValue);     
            }
        }

        private void repositoryItemLookUpEditAccountId_EditValueChanged(object sender, EventArgs e)
        {
            var lok = sender as LookUpEdit;
            var view = gridView1;
            view.GetRowCellDisplayText(rowHandle, view.Columns["AccountId"]);
            var account = new ChartOfAccount();
            account = account.Session.GetObjectByKey(account.ClassInfo, Convert.ToInt32(lok.EditValue)) as ChartOfAccount;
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
                        if (!Convert.IsDBNull(account.IsSLContacts))
                        {
                            if (account.IsSLContacts)
                            {
                                var xDlg = new xdlgContacts();
                                xDlg.ContactIdList = account.AllowedContactIdSubsidiaryList;
                                xDlg.ShowDialog();
                                if (xDlg.DialogResult == DialogResult.OK)
                                {
                                    view.SetRowCellValue(rowHandle, view.Columns["ContactId"], xDlg.ContactId);
                                    view.SetRowCellValue(rowHandle, view.Columns["AccountName"], account.AccountName + " - " + xDlg.ContactName);
                                    toolStripStatusLabel1.Text = "Account Name: " + account.AccountName;
                                    toolStripStatusLabel2.Text = "Subsidiary Name:" + xDlg.ContactName;
                                }
                            }
                        }

                        if (!Convert.IsDBNull(account.IsSLCustomers))
                        {
                            if (account.IsSLCustomers)
                            {
                                var xDlg = new xdlgCustomers();
                                xDlg.CustomerIdList = account.AllowedCustomerIdSubsidiaryList;
                                xDlg.ShowDialog();
                                if (xDlg.DialogResult == DialogResult.OK)
                                {
                                    view.SetRowCellValue(rowHandle, view.Columns["CustomerId"], xDlg.CustomerId);
                                    view.SetRowCellValue(rowHandle, view.Columns["AccountName"], account.AccountName + " - " + xDlg.CustomerName);
                                    toolStripStatusLabel1.Text = "Account Name: " + account.AccountName;
                                    toolStripStatusLabel2.Text = "Subsidiary Name:" + xDlg.CustomerName;
                                }
                            }
                        }
                        if (!Convert.IsDBNull(account.IsSLProviders))
                        {
                            if (account.IsSLProviders)
                            {
                                var xDlg = new xdlgProviders();
                                xDlg.ProviderIdList = account.AllowedProviderIdSubsidiaryList;

                                xDlg.ShowDialog();
                                if (xDlg.DialogResult == DialogResult.OK)
                                {
                                    view.SetRowCellValue(rowHandle, view.Columns["ProviderId"], xDlg.ProviderId);
                                    view.SetRowCellValue(rowHandle, view.Columns["AccountName"], account.AccountName + " - " + xDlg.ProviderName);
                                    Convert.ToInt32(view.GetRowCellValue(rowHandle, view.Columns["ProviderId"]));
                                    toolStripStatusLabel1.Text = "Account Name: " + account.AccountName + " - " + xDlg.ProviderName;
                                    toolStripStatusLabel2.Text = "Subsidiary Name:" + xDlg.ProviderName;
                                }
                            }
                        }
                        if (!Convert.IsDBNull(account.IsSLPersonnel))
                        {
                            if (account.IsSLPersonnel)
                            {
                                var xDlg = new xDlgPersonnel();
                                xDlg.PersonnelIdList = account.AllowedPersonnelIdSubsidiaryList;
                                xDlg.ShowDialog();
                                if (xDlg.DialogResult == DialogResult.OK)
                                {
                                    view.SetRowCellValue(rowHandle, view.Columns["PersonnelId"], xDlg.PersonnelId);
                                    view.SetRowCellValue(rowHandle, view.Columns["AccountName"], account.AccountName + " - " + xDlg.PersonName);
                                    toolStripStatusLabel1.Text = "Account Name: " + account.AccountName;
                                    toolStripStatusLabel2.Text = "Subsidiary Name:" + xDlg.PersonName;
                                }
                            }
                        }

                        if (!Convert.IsDBNull(account.IsSLBranch))
                        {
                            if (account.IsSLBranch)
                            {
                                var xDlg = new xdlgBranches();
                                xDlg.BranchIdList = account.AllowedBranchIdSubsidiaryList;
                                xDlg.ShowDialog();
                                if (xDlg.DialogResult == DialogResult.OK)
                                {
                                    view.SetRowCellValue(rowHandle, view.Columns["BranchId"], xDlg.BranchId);
                                    view.SetRowCellValue(rowHandle, view.Columns["AccountName"], account.AccountName + " - " + xDlg.BranchName);
                                    toolStripStatusLabel1.Text = "Account Name: " + account.AccountName;
                                    toolStripStatusLabel2.Text = "Subsidiary Name:" + xDlg.BranchName;
                                }
                            }
                        }

                        if (!Convert.IsDBNull(account.IsSLMembers))
                        {
                            if (account.IsSLMembers)
                            {
                                var xDlg = new xdlgMembers();
                                xDlg.MemberIdList = account.AllowedMemberIdSubsidiaryList;
                                xDlg.ShowDialog();
                                if (xDlg.DialogResult == DialogResult.OK)
                                {
                                    view.SetRowCellValue(rowHandle, view.Columns["MemberId"], xDlg.MemberId);
                                    view.SetRowCellValue(rowHandle, view.Columns["AccountName"], account.AccountName + " - " + xDlg.MemberName);
                                    toolStripStatusLabel1.Text = "Account Name: " + account.AccountName;
                                    toolStripStatusLabel2.Text = "Subsidiary Name:" + xDlg.MemberName;
                                }
                            }
                        }

                        if (!Convert.IsDBNull(account.IsSLSubsidiary))
                        {
                            if (account.IsSLSubsidiary)
                            {
                                var xDlg = new xdlgSubsidiary();
                                xDlg.SubsidiaryAccountIdList = account.AllowedSubsidiaryAccountIdSubsidiaryList;
                                xDlg.ShowDialog();
                                if (xDlg.DialogResult == DialogResult.OK)
                                {
                                    view.SetRowCellValue(rowHandle, view.Columns["SubsidiaryAccountId"], xDlg.SubsidiaryAccountId);
                                    view.SetRowCellValue(rowHandle, view.Columns["AccountName"], account.AccountName + " - " + xDlg.SubsidiaryAccountName);
                                    toolStripStatusLabel1.Text = "Account Name: " + account.AccountName;
                                    toolStripStatusLabel2.Text = "Subsidiary Name:" + xDlg.SubsidiaryAccountName;
                                }
                            }
                        }


                    }
                }
            }
        }

        private void gridView1_CellValueChanged(object sender, DevExpress.XtraGrid.Views.Base.CellValueChangedEventArgs e)
        {
        }

        private void gridView1_CellValueChanging(object sender, DevExpress.XtraGrid.Views.Base.CellValueChangedEventArgs e)
        {
            rowHandle = e.RowHandle;
        }

        private void gridView1_ValidateRow(object sender, DevExpress.XtraGrid.Views.Base.ValidateRowEventArgs e)
        {
            var drv = e.Row as DataRowView;
            xBank = new Bank();
            if (!Convert.IsDBNull(drv["AccountId"]))
            {
                xBank = Bank.GetBankByAccountId(Convert.ToInt32(drv["AccountId"]));
                if (xBank != null)
                    if (xBank.BankId > 0)
                    {
                        if (!Convert.IsDBNull(drv["Debit"]))
                        {
                            if (Convert.ToDecimal(drv["Debit"]) > 0)
                            {
                                bank = xBank;
                                CheckAmount = Convert.ToDecimal(drv["Debit"]);
                                IsCheckIssuanceActivated = true;
                            }
                        }
                    }
            }
            if (Convert.ToDouble(colDebit.SummaryItem.SummaryValue) > 0 || Convert.ToDouble(colCredit.SummaryItem.SummaryValue) > 0)
            {
                    TotalAmount = Convert.ToDouble(colDebit.SummaryItem.SummaryValue);

                //if (Convert.ToDouble(colDebit.SummaryItem.SummaryValue) == Convert.ToDouble(colCredit.SummaryItem.SummaryValue))
                //{
                //    if (IsCheckIssuanceActivated)
                //    {
                //        RaiseOnCheckIssuanceEnabledEvent();
                //    }
                //    RaiseOnBothSidesBalancedUpdatedEvent();
                //}
                //else
                //{
                //    RaiseOnBothSidesNotBalancedUpdatedEvent();
                //}

                RaiseOnAccountUpdatedEvent();
            }
        }

        private void gridView1_InitNewRow(object sender, InitNewRowEventArgs e)
        {
        }

        public void SaveCashReceiptDetail(int cashReceiptId, int documentId)
        {
            foreach (DataRowView drv in accountTransactionDetailBindingSource)
            {
                var account = new ChartOfAccount();
                account = account.Load(Convert.ToInt32(drv["AccountId"]));


                if (Convert.ToDecimal(drv["Credit"]) > 0)
                {
                    var voucherDtl = new CashReceiptDetail();
                    voucherDtl.CashReceiptId = cashReceiptId;
                    voucherDtl.Amount = Convert.ToDecimal(drv["Credit"]);



                    if (!Convert.IsDBNull(drv["Remarks"]))
                    {
                        voucherDtl.Remarks = Convert.ToString(drv["Remarks"]);
                    }


                    if (!Convert.IsDBNull(drv["CustomerId"]))

                    {
                        voucherDtl.CustomerId = Convert.ToInt32(drv["CustomerId"]);
                    }

                    if (!Convert.IsDBNull(drv["ProviderId"]))
                    {
                        voucherDtl.ProviderId = Convert.ToInt32(drv["ProviderId"]);
                    }

                    if (!Convert.IsDBNull(drv["ContactId"]))
                    {
                        voucherDtl.ContactId = Convert.ToInt32(drv["ContactId"]);
                    }

                    if (!Convert.IsDBNull(drv["PersonnelId"]))
                    {
                        voucherDtl.PersonnelId = Convert.ToInt32(drv["PersonnelId"]);
                    }

                    if (!Convert.IsDBNull(drv["ClientId"]))
                    {
                        voucherDtl.ClientId = Convert.ToInt32(drv["ClientId"]);
                    }

                    if (!Convert.IsDBNull(drv["AccountsReceivableId"]))
                    {
                        voucherDtl.AccountsReceivableId = Convert.ToInt32(drv["AccountsReceivableId"]);
                    }

                    if (!Convert.IsDBNull(drv["MemberId"]))
                    {
                        voucherDtl.MemberId = Convert.ToInt32(drv["MemberId"]);
                    }
                    if (!Convert.IsDBNull(drv["AccountsReceivableNonTradeId"]))
                    {
                        voucherDtl.AccountsReceivableNonTradeId = Convert.ToInt32(drv["AccountsReceivableNonTradeId"]);
                    }

                    if (!Convert.IsDBNull(drv["AccountsPayableConfigId"]))
                    {
                        voucherDtl.AccountsPayableConfigId = Convert.ToInt32(drv["AccountsPayableConfigId"]);
                    }
                    if (!Convert.IsDBNull(drv["AccountsReceivableConfigId"]))
                    {
                        voucherDtl.AccountsPayableConfigId = Convert.ToInt32(drv["AccountsReceivableConfigId"]);
                    }

                    voucherDtl.Save();
                }
            }
        }

        public void SaveCashReceiptDetail(int cashReceiptId, VoucherHeader receiptHeader)
        {
            xctlAccDtls.Tag = Tag as Personnel;
            foreach (DataRowView drv in accountTransactionDetailBindingSource)
            {
                // if (Convert.ToDecimal(drv["Credit"]) > 0)
                // {

                var account = new ChartOfAccount();

                account = account.Load(Convert.ToInt32(drv["AccountId"]));

                if (account.HasSubsidiary)
                {
                    hasSubsidiary = true;
                }

                var cashReceiptDetail = new CashReceiptDetail();
                cashReceiptDetail.AccountId = account.AccountId;
                cashReceiptDetail.CashReceiptId = cashReceiptId;
                cashReceiptDetail.Amount = Convert.ToDecimal(drv["Credit"]);
                if (!Convert.IsDBNull(drv["AccountName"]))
                    cashReceiptDetail.Remarks = Convert.ToString(drv["AccountName"]);

                if (!Convert.IsDBNull(drv["CustomerId"]))

                {
                    cashReceiptDetail.CustomerId = Convert.ToInt32(drv["CustomerId"]);
                }

                if (!Convert.IsDBNull(drv["ProviderId"]))
                {
                    cashReceiptDetail.ProviderId = Convert.ToInt32(drv["ProviderId"]);
                }

                if (!Convert.IsDBNull(drv["ContactId"]))
                {
                    cashReceiptDetail.ContactId = Convert.ToInt32(drv["ContactId"]);
                }

                if (!Convert.IsDBNull(drv["PersonnelId"]))
                {
                    cashReceiptDetail.PersonnelId = Convert.ToInt32(drv["PersonnelId"]);
                }

                if (!Convert.IsDBNull(drv["ClientId"]))
                {
                    cashReceiptDetail.ClientId = Convert.ToInt32(drv["ClientId"]);
                }

                if (!Convert.IsDBNull(drv["AccountsReceivableId"]))
                {
                    cashReceiptDetail.AccountsReceivableId = Convert.ToInt32(drv["AccountsReceivableId"]);
                }

                if (!Convert.IsDBNull(drv["MemberId"]))
                {
                    cashReceiptDetail.MemberId = Convert.ToInt32(drv["MemberId"]);
                }

                if (!Convert.IsDBNull(drv["BranchId"]))
                {
                    cashReceiptDetail.BranchId = Convert.ToInt32(drv["BranchId"]);
                }

                if (!Convert.IsDBNull(drv["SubsidiaryAccountId"]))
                {
                    cashReceiptDetail.SubsidiaryAccountId = Convert.ToInt32(drv["SubsidiaryAccountId"]);
                }
                if (!Convert.IsDBNull(drv["AccountsReceivableId"]))
                {
                    cashReceiptDetail.AccountsReceivableId = Convert.ToInt32(drv["AccountsReceivableId"]);
                }

                if (!Convert.IsDBNull(drv["AccountsReceivableNonTradeId"]))
                {
                    cashReceiptDetail.AccountsReceivableNonTradeId = Convert.ToInt32(drv["AccountsReceivableNonTradeId"]);
                }




                if (!Convert.IsDBNull(drv["Remarks"]))
                {
                    cashReceiptDetail.Remarks = Convert.ToString(drv["Remarks"]);
                }

                DataRowView dr = drv;
                cashReceiptDetail.Save();
                cashReceiptDetail.Reload();
                Object returnObject = null;

                xctlAccDtls.UpdateSubsidiaryLedger(ref receiptHeader, ref account, ref dr, receiptHeader.DocReference, receiptHeader.Particulars + cashReceiptDetail.Remarks!=null? cashReceiptDetail.Remarks: string.Empty, new DateTime(), out returnObject); // Convert.ToDateTime(drv["DateLastUpdated"]));

                xctlAccDtls.UpdateOtherLedgers(ref receiptHeader, ref account, ref dr, receiptHeader.DocReference, receiptHeader.Particulars + cashReceiptDetail.Remarks != null ? cashReceiptDetail.Remarks : string.Empty);
                //}
            }
        }

        public void SaveCashReceiptDetail(int cashReceiptId, VoucherHeader receiptHeader, Session session, bool IsUpdateLedger = true)
        {
            bool isLedgerUpdated = false;
            xctlAccDtls.Tag = Tag as Personnel;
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
                            hasSubsidiary = true;
                        }
                    }

                    CashReceiptDetail cashRecptDtl = null;
                    if (!Convert.IsDBNull(drv["CashReceiptDetailId"]))
                        cashRecptDtl = CashReceiptDetail.GetByCashReceiptDetailId(Convert.ToInt32(drv["CashReceiptDetailId"]), session);
                    if (cashRecptDtl == null)
                        cashRecptDtl = new CashReceiptDetail(session);

                    cashRecptDtl.AccountId = account.AccountId;
                    cashRecptDtl.CashReceiptId = cashReceiptId;
                    cashRecptDtl.Amount = Convert.ToDecimal(drv["Credit"]);

                    if (!Convert.IsDBNull(drv["AccountName"]))
                        cashRecptDtl.Remarks = Convert.ToString(drv["AccountName"]);

                    if (!Convert.IsDBNull(drv["CustomerId"]))
                    {
                        cashRecptDtl.CustomerId = Convert.ToInt32(drv["CustomerId"]);
                    }

                    if (!Convert.IsDBNull(drv["ProviderId"]))
                    {
                        cashRecptDtl.ProviderId = Convert.ToInt32(drv["ProviderId"]);
                    }

                    if (!Convert.IsDBNull(drv["ContactId"]))
                    {
                        cashRecptDtl.ContactId = Convert.ToInt32(drv["ContactId"]);
                    }

                    if (!Convert.IsDBNull(drv["PersonnelId"]))
                    {
                        cashRecptDtl.PersonnelId = Convert.ToInt32(drv["PersonnelId"]);
                    }

                    if (!Convert.IsDBNull(drv["ClientId"]))
                    {
                        cashRecptDtl.ClientId = Convert.ToInt32(drv["ClientId"]);
                    }

                    if (!Convert.IsDBNull(drv["AccountsReceivableId"]))
                    {
                        cashRecptDtl.AccountsReceivableId = Convert.ToInt32(drv["AccountsReceivableId"]);
                    }

                    if (!Convert.IsDBNull(drv["MemberId"]))
                    {
                        cashRecptDtl.MemberId = Convert.ToInt32(drv["MemberId"]);
                    }
                    if (!Convert.IsDBNull(drv["BranchId"]))
                    {
                        cashRecptDtl.BranchId = Convert.ToInt32(drv["BranchId"]);
                    }
                    if (!Convert.IsDBNull(drv["SubsidiaryAccountId"]))
                    {
                        cashRecptDtl.SubsidiaryAccountId = Convert.ToInt32(drv["SubsidiaryAccountId"]);
                    }

                    //if (!Convert.IsDBNull(drv["AccountsPayableId"]))
                    //{
                    //    voucherDtl.AccountsPayableId = Convert.ToInt32(drv["AccountsPayableId"]);
                    //}

                    //if (!Convert.IsDBNull(drv["AccountsPayableNonTradeId"]))
                    //{
                    //    voucherDtl.AccountsPayableNonTradeId = Convert.ToInt32(drv["AccountsPayableNonTradeId"]);
                    //}

                    //if (!Convert.IsDBNull(drv["Remarks"]))
                    //{
                    //    cashRecptDtl.Remarks = Convert.ToString(drv["Remarks"]);
                    //}

                    cashRecptDtl.Save();
                    cashRecptDtl.Reload();
                    //dr["NewVoucherDetailId"] = cashRecptDtl.CashReceiptDetailId;
                    Object returnObject = null;
                    if (IsUpdateLedger)
                    {
                        xctlAccDtls.UpdateSubsidiaryLedger(ref receiptHeader, ref account, ref dr, receiptHeader.DocReference, receiptHeader.Particulars, new DateTime(), out returnObject); // Convert.ToDateTime(drv["DateLastUpdated"]));

                        //if (IsUpdateLedger)
                        isLedgerUpdated = xctlAccDtls.UpdateOtherLedgers(ref receiptHeader, ref account, ref dr, receiptHeader.DocReference, receiptHeader.Particulars);
                    }
                }
            }

            if (isLedgerUpdated)
            {
                receiptHeader.IsLedgerPosted = true;
                receiptHeader.Save();
                receiptHeader.Reload();
            }
        }



        public void UpdateSubsidiaryLedgers(int cashReceiptId, VoucherHeader receiptHeader, ref Customer customer)
        {

            //the ledger of the customer must updated
            // no target subledger yet
            xctlAccDtls.Tag = Tag as Personnel;
            foreach (DataRowView drv in accountTransactionDetailBindingSource)
            {
                ChartOfAccount arAccount = null;

                int voucherDetailId = Convert.ToInt32(drv["VoucherDetailId"]);

                VoucherDetail voucherDtl = VoucherDetail.GetByVoucherDetailId(voucherDetailId);

                // if (Convert.ToDecimal(drv["Credit"]) > 0)
                {
                    if (customer.AccountsReceivableNonTradeId != null)
                    {
                        drv["AccountsReceivableNonTradeId"] = customer.AccountsReceivableNonTradeId;
                        AccountsReceivableNonTrade arNonTrade = AccountsReceivableNonTrade.GetByAccountsReceivableNonTradeId(Convert.ToInt32(customer.AccountsReceivableNonTradeId));
                        arAccount = ChartOfAccount.GetByAccountId(arNonTrade.AccountId);
                        voucherDtl.AccountsReceivableNonTradeId = arNonTrade.AccountsReceivableNonTradeId;
                        voucherDtl.Save();
                    }
                    if (customer.AccountsReceivableTradeId != null)
                    {
                        drv["AccountsReceivableTradeId"] = customer.AccountsReceivableTradeId;
                        AccountsReceivableTrade arTrade = AccountsReceivableTrade.GetByAccountsReceivableTradeId(Convert.ToInt32(customer.AccountsReceivableTradeId));
                        arAccount = ChartOfAccount.GetByAccountId(arTrade.AccountId);
                        voucherDtl.AccountsReceivableNonTradeId = arTrade.AccountsReceivableId;
                        voucherDtl.Save();
                    }
                    var dr = drv;
                    var account = new ChartOfAccount();
                    account = account.Load(Convert.ToInt32(drv["AccountId"]));

                    if (account.AccountFamilyName == "INCOME" && arAccount!=null)
                        account = arAccount;
                    if (!Convert.IsDBNull(account.HasSubsidiary))
                    {
                        if (account.HasSubsidiary)
                        {
                            //  hasSubsidiary = true;
                        }
                    }
                    //voucherDtl.CashReceiptId = cashReceiptId;
                    // voucherDtl.Amount = Convert.ToDecimal(drv["Credit"]);
                    //if (!Convert.IsDBNull(drv["AccountName"]))
                    //    voucherDtl.Remarks = Convert.ToString(drv["AccountName"]);
                    //if (!Convert.IsDBNull(drv["Remarks"]))
                    //{ah
                    //    voucherDtl.Remarks = Convert.ToString(drv["Remarks"]);
                    //}

                    //voucherDtl.Save();
                    Object returnObject = null;
                    
                    xctlAccDtls.UpdateSubsidiaryLedger(ref receiptHeader, ref account, ref dr, receiptHeader.DocReference, receiptHeader.Particulars, new DateTime(), out returnObject); // Convert.ToDateTime(drv["DateLastUpdated"]));

                    xctlAccDtls.UpdateOtherLedgers(ref receiptHeader, ref account, ref dr, receiptHeader.DocReference, receiptHeader.Particulars);
                    xctlAccDtls.Dispose();
                    voucherDtl = null;
                    account = null;
                }
            }
        }

        private string filterString = "";
        private void repositoryItemLookUpEditAccountId_DoubleClick(object sender, EventArgs e)
        {
            if (!Flipflop)
            {
                filterString = xpDataViewChartOfAccount1.FilterString;
                xpDataViewChartOfAccount1.FilterString = null;
            }
            else
            {
                xpDataViewChartOfAccount1.FilterString = filterString;
            }
            Flipflop = !Flipflop;
        }


        public void LoadEntries(int voucherId)
        {
           // var voucherDetail = new VoucherDetail();
            var xpVdtl = VoucherDetail.GetByVoucherId(voucherId);
            enterpriseDataset.AccountTransactionDetail.Rows.Clear();

            foreach (VoucherDetail vdtl in xpVdtl)
            {
                if (Convert.ToDecimal(vdtl.Credit) > 0)
                {
                    var dr = enterpriseDataset.AccountTransactionDetail.NewAccountTransactionDetailRow();

                    var account = new ChartOfAccount();
                    account = account.Load(Convert.ToInt32(vdtl.AccountId));


                    dr["AccountName"] = account.AccountName;

                    dr["VoucherDetailId"] = Convert.ToInt32(vdtl.VoucherDetailId);

                    dr["AccountId"] = Convert.ToInt32(vdtl.AccountId);
                    dr["Debit"] = Convert.ToDecimal(vdtl.Debit);
                    dr["Credit"] = Convert.ToDecimal(vdtl.Credit);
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
                        dr["AccountsReceivableId"] = vdtl.AccountsReceivableId;
                    }
                    if (vdtl.AccountsPayableId != null)
                    {
                        dr["AccountsPayableId"] = vdtl.AccountsPayableId;
                    }
                    if (vdtl.AccountsReceivableNonTradeId != null)
                    {
                        dr["AccountsReceivableNonTradeId"] = vdtl.AccountsReceivableNonTradeId;
                    }
                    if (vdtl.AccountsPayableNonTradeId != null)
                    {
                        dr["AccountsPayableNonTradeId"] = vdtl.AccountsPayableNonTradeId;
                    }
                    if (vdtl.AccountsPayableConfigId != null)
                        dr["AccountsPayableConfigId"] = vdtl.AccountsPayableConfigId;
                    if (vdtl.AccountsReceivableConfigId != null)
                        dr["AccountsReceivableConfigId"] = vdtl.AccountsReceivableConfigId;


                    enterpriseDataset.AccountTransactionDetail.Rows.Add(dr);

                    account = null;
                }
            }
            //voucherDetail = null;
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

        private void clearItemsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            enterpriseDataset.AccountTransactionDetail.Rows.Clear();
            enterpriseDataset.AccountTransactionDetail.AcceptChanges();

        }

        private void reloadChartOfAccountsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            enterpriseDataset.ChartOfAccountLookUpView.Rows.Clear();
            chartOfAccountTableAdapter.FillByCashReceiptItemOnly(enterpriseDataset.ChartOfAccount);

        }

        public void ChangeCaption(string caption = null)
        {
            if (caption == null)
                this.colAccountName.Caption = "Account Name";
            this.colAccountName.Caption = caption;

        }


        public void SaveAdjustment(int cashReceiptId, VoucherHeader receiptHeader)
        {
            xctlAccDtls.Tag = Tag as Personnel;
            foreach (DataRowView drv in accountTransactionDetailBindingSource)
            {
                if (Convert.ToDecimal(drv["Credit"]) > 0)
                {
                    var dr = drv;
                    var account = new ChartOfAccount();
                    account = account.Load(Convert.ToInt32(drv["AccountId"]));
                    if (!Convert.IsDBNull(account.HasSubsidiary))
                    {
                        if (account.HasSubsidiary)
                        {
                            hasSubsidiary = true;
                        }
                    }
                    //var voucherDtl = new CashReceiptDetail();
                    //voucherDtl.CashReceiptId = cashReceiptId;
                    //voucherDtl.Amount = Convert.ToDecimal(drv["Credit"]);
                    //voucherDtl.Save();
                    Object returnObject = null;
                    xctlAccDtls.UpdateSubsidiaryLedger(ref receiptHeader, ref account, ref dr, receiptHeader.DocReference, receiptHeader.Particulars, new DateTime(), out returnObject); // Convert.ToDateTime(drv["DateLastUpdated"]));

                    xctlAccDtls.UpdateOtherLedgers(ref receiptHeader, ref  account, ref dr, receiptHeader.DocReference, receiptHeader.Particulars);
                }
            }
        }

        public void DeductItems(Decimal percentage)
        {
            xctlAccDtls.Tag = Tag as Personnel;
            foreach (DataRow drv in this.enterpriseDataset.AccountTransactionDetail.Rows)
            {
                if (Convert.ToDecimal(drv["Credit"]) > 0)
                {
                    var nAmount= Convert.ToDecimal(drv["Credit"]) * percentage /100;

                    drv["Credit"] = Convert.ToDecimal(drv["Credit"]) - nAmount;
               
                }
            }

        }
          
        public void DeductItems(DataRowCollection rows)
        {
            int i = 0;
            foreach (DataRow drv in this.enterpriseDataset.AccountTransactionDetail.Rows)
            {
                if (Convert.ToDecimal(drv["Credit"]) > 0)
                {
                    var nAmount = Convert.ToDecimal(rows[i]["Credit"]);

                    drv["Credit"] = Convert.ToDecimal(drv["Credit"]) - nAmount;

                }
                i++;
            }
        }

        public void ChangeGridViewEmptyBackColor(Color color, Color color2 )
        {
            this.gridView1.Appearance.Empty.BackColor = color;
            if (color2 != Color.Empty)
                this.gridView1.Appearance.Empty.BackColor2 = color2;
        }
        private void enterTotalPaymentToolStripMenuItem_Click(object sender, EventArgs e)
        {
            xdlgPayment xdlg = new xdlgPayment();
            xdlg.ShowDialog();
            if (xdlg.DialogResult == DialogResult.OK)
            {
                if (this.enterpriseDataset.AccountTransactionDetail.Rows.Count > 0)
                {
                    double totalPayable = 0;
                    for (int i = 0; i < this.enterpriseDataset.AccountTransactionDetail.Rows.Count; i++)
                    {
                        DataRow dr = this.enterpriseDataset.AccountTransactionDetail.Rows[i];
                        totalPayable += Convert.ToDouble(dr["Credit"]);
                    }
                    for (int i = this.enterpriseDataset.AccountTransactionDetail.Rows.Count - 1;  i >=0;  i--)
                    {
                        DataRow dr = this.enterpriseDataset.AccountTransactionDetail.Rows[i];
                        var creditAmount = Convert.ToDouble(dr["Credit"]);
                        if (totalPayable - creditAmount > Convert.ToDouble(xdlg.calcEditPayment.EditValue))
                        {
                            totalPayable -= Convert.ToDouble(dr["Credit"]);
                            dr["Credit"] = 0;
                            dr.Delete();
                        }
                        else
                        {
                            double payment = Convert.ToDouble(dr["Credit"]);
                            dr["Credit"] = Convert.ToDouble(dr["Credit"]) - (Convert.ToDouble(totalPayable) - Convert.ToDouble(xdlg.calcEditPayment.EditValue));
                            break;
                        }
                    }
                    this.enterpriseDataset.AccountTransactionDetail.AcceptChanges();

                }
            
            }

        }

        public void ShowColumnHeaders(bool IsShown)
        {
            this.gridView1.OptionsView.ShowColumnHeaders = IsShown;
        }

        private void removeItemFromListToolStripMenuItem_Click(object sender, EventArgs e)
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

        private void repositoryItemSearchLookUpEditAccountId_EditValueChanged(object sender, EventArgs e)
        {
            var lok = sender as SearchLookUpEdit;
            var view = gridView1;
            view.GetRowCellDisplayText(rowHandle, view.Columns["AccountId"]);
            var account = new ChartOfAccount();
            account = account.Session.GetObjectByKey(account.ClassInfo, Convert.ToInt32(lok.EditValue)) as ChartOfAccount;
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
                        if (!Convert.IsDBNull(account.IsSLContacts))
                        {
                            if (account.IsSLContacts)
                            {
                                var xDlg = new xdlgContacts();
                                xDlg.ContactIdList = account.AllowedContactIdSubsidiaryList;
                                xDlg.ShowDialog();
                                if (xDlg.DialogResult == DialogResult.OK)
                                {
                                    view.SetRowCellValue(rowHandle, view.Columns["ContactId"], xDlg.ContactId);
                                    view.SetRowCellValue(rowHandle, view.Columns["AccountName"], account.AccountName + " - " + xDlg.ContactName);
                                    toolStripStatusLabel1.Text = "Account Name: " + account.AccountName;
                                    toolStripStatusLabel2.Text = "Subsidiary Name:" + xDlg.ContactName;
                                }
                            }
                        }

                        if (!Convert.IsDBNull(account.IsSLCustomers))
                        {
                            if (account.IsSLCustomers)
                            {
                                var xDlg = new xdlgCustomers();
                                xDlg.CustomerIdList = account.AllowedCustomerIdSubsidiaryList;
                                xDlg.ShowDialog();
                                if (xDlg.DialogResult == DialogResult.OK)
                                {
                                    view.SetRowCellValue(rowHandle, view.Columns["CustomerId"], xDlg.CustomerId);
                                    view.SetRowCellValue(rowHandle, view.Columns["AccountName"], account.AccountName + " - " + xDlg.CustomerName);
                                    toolStripStatusLabel1.Text = "Account Name: " + account.AccountName;
                                    toolStripStatusLabel2.Text = "Subsidiary Name:" + xDlg.CustomerName;
                                }
                            }
                        }
                        if (!Convert.IsDBNull(account.IsSLProviders))
                        {
                            if (account.IsSLProviders)
                            {
                                var xDlg = new xdlgProviders();
                                xDlg.ProviderIdList = account.AllowedProviderIdSubsidiaryList;

                                xDlg.ShowDialog();
                                if (xDlg.DialogResult == DialogResult.OK)
                                {
                                    view.SetRowCellValue(rowHandle, view.Columns["ProviderId"], xDlg.ProviderId);
                                    view.SetRowCellValue(rowHandle, view.Columns["AccountName"], account.AccountName + " - " + xDlg.ProviderName);
                                    Convert.ToInt32(view.GetRowCellValue(rowHandle, view.Columns["ProviderId"]));
                                    toolStripStatusLabel1.Text = "Account Name: " + account.AccountName + " - " + xDlg.ProviderName;
                                    toolStripStatusLabel2.Text = "Subsidiary Name:" + xDlg.ProviderName;
                                }
                            }
                        }
                        if (!Convert.IsDBNull(account.IsSLPersonnel))
                        {
                            if (account.IsSLPersonnel)
                            {
                                var xDlg = new xDlgPersonnel();
                                xDlg.PersonnelIdList = account.AllowedPersonnelIdSubsidiaryList;
                                xDlg.ShowDialog();
                                if (xDlg.DialogResult == DialogResult.OK)
                                {
                                    view.SetRowCellValue(rowHandle, view.Columns["PersonnelId"], xDlg.PersonnelId);
                                    view.SetRowCellValue(rowHandle, view.Columns["AccountName"], account.AccountName + " - " + xDlg.PersonName);
                                    toolStripStatusLabel1.Text = "Account Name: " + account.AccountName;
                                    toolStripStatusLabel2.Text = "Subsidiary Name:" + xDlg.PersonName;
                                }
                            }
                        }


                        if (!Convert.IsDBNull(account.IsSLBranch))
                        {
                            if (account.IsSLBranch)
                            {
                                var xDlg = new xdlgBranches();
                                xDlg.BranchIdList = account.AllowedBranchIdSubsidiaryList;
                                xDlg.ShowDialog();
                                if (xDlg.DialogResult == DialogResult.OK)
                                {
                                    view.SetRowCellValue(rowHandle, view.Columns["BranchId"], xDlg.BranchId);
                                    view.SetRowCellValue(rowHandle, view.Columns["AccountName"], account.AccountName + " - " + xDlg.BranchName);
                                    toolStripStatusLabel1.Text = "Account Name: " + account.AccountName;
                                    toolStripStatusLabel2.Text = "Subsidiary Name:" + xDlg.BranchName;
                                }
                            }
                        }

                        if (!Convert.IsDBNull(account.IsSLMembers))
                        {
                            if (account.IsSLMembers)
                            {
                                var xDlg = new xdlgMembers();
                                xDlg.MemberIdList = account.AllowedMemberIdSubsidiaryList;
                                xDlg.ShowDialog();
                                if (xDlg.DialogResult == DialogResult.OK)
                                {
                                    view.SetRowCellValue(rowHandle, view.Columns["MemberId"], xDlg.MemberId);
                                    view.SetRowCellValue(rowHandle, view.Columns["AccountName"], account.AccountName + " - " + xDlg.MemberName);
                                    toolStripStatusLabel1.Text = "Account Name: " + account.AccountName;
                                    toolStripStatusLabel2.Text = "Subsidiary Name:" + xDlg.MemberName;
                                }
                            }
                        }

                        if (!Convert.IsDBNull(account.IsSLSubsidiary))
                        {
                            if (account.IsSLSubsidiary)
                            {
                                var xDlg = new xdlgSubsidiary();
                                xDlg.SubsidiaryAccountIdList = account.AllowedSubsidiaryAccountIdSubsidiaryList;
                                xDlg.ShowDialog();
                                if (xDlg.DialogResult == DialogResult.OK)
                                {
                                    view.SetRowCellValue(rowHandle, view.Columns["SubsidiaryAccountId"], xDlg.SubsidiaryAccountId);
                                    view.SetRowCellValue(rowHandle, view.Columns["AccountName"], account.AccountName + " - " + xDlg.SubsidiaryAccountName);
                                    toolStripStatusLabel1.Text = "Account Name: " + account.AccountName;
                                    toolStripStatusLabel2.Text = "Subsidiary Name:" + xDlg.SubsidiaryAccountName;
                                }
                            }
                        }

                    }
                }

            }
        }

        public void RestoreLayout(string parentForm)
        {
            McREAD.Utilities.CFunctions.RestoreLayoutFromXML(parentForm + this.Name, this.gridView1);
        }
        public void SaveLayout(string parentForm)
        {
            McREAD.Utilities.CFunctions.SaveLayoutToXML(parentForm + this.Name, this.gridView1);

        }

    }
}
