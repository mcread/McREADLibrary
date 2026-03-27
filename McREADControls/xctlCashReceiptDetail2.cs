using System;
using System.Data;
using System.Collections;
using System.Windows.Forms;
using DevExpress.XtraEditors;
using DevExpress.XtraGrid.Views.Grid;
using Enterprise.Types.GeneratedTypes.XPO;
using DevExpress.Xpo;
using System.Drawing;
using Enterprise.Controls.Helpers;
using DevExpress.Utils.Menu;
using Enterprise.Controls.DerivedClasses;

namespace Enterprise.Controls
{
    public partial class xctlCashReceiptDetails : Enterprise.Controls.DerivedClasses.McControl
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

     

        // Declare the delegate (if using non-generic pattern).
        public delegate void OnTotalsChangedEventHandler(object sender, TotalsChangedEventArgs e);

        // Declare the event.
        public event OnTotalsChangedEventHandler OnTotalsChangedEvent;

        // Wrap the event in a protected virtual method
        // to enable derived classes to raise the event.
        private TotalsChangedEventArgs arg2 = null;
        protected virtual void RaiseOnTotalsChangedEvent()
        {
            // Raise the event by using the () operator.
            if (OnTotalsChangedEvent != null)
                OnTotalsChangedEvent(this, arg2);
        }



        // Declare the delegate (if using non-generic pattern).
        public delegate void OnListCountChangedEventHandler(object sender, ListCountChangedEventArgs e);

        // Declare the event.
        public event OnListCountChangedEventHandler OnListCountChangedEvent;

        // Wrap the event in a protected virtual method
        // to enable derived classes to raise the event.
        private ListCountChangedEventArgs list_arg = null;
        protected virtual void RaiseOnListCountChangedEvent()
        {
            // Raise the event by using the () operator.
            if (OnListCountChangedEvent != null)
                OnListCountChangedEvent(this, list_arg);
        }

        public xctlCashReceiptDetails()
        {
            InitializeComponent();
        }

        private int rowHandle;
        private bool IsCheckIssuanceActivated = false;
        private Bank xBank;
        private bool hasSubsidiary;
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
            list_arg = new ListCountChangedEventArgs();
            list_arg.RowCount = enterpriseDataset.AccountTransactionDetail.Rows.Count;
            RaiseOnListCountChangedEvent();
        }
        public void AddPaymentItem(int AccountId, decimal Amount, string additionalInfo = "", string remarks = "", int accountsReceivableId = 0, int accountsReceivableNonTradeId = 0, int customerId = 0, int contactId = 0, int clientId = 0, int personnelId = 0, int providerId = 0, bool IsUseShortName = false, int? AccountsReceivableConfigId = null, int branchId=0, int memberId =0, int subsidiaryAccountId=0, int cashReceiptId=0, int cashReceiptDetailId=0)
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

                    AccountsReceivableTrade art = AccountsReceivableTrade.GetByAccountsReceivableTradeId(accountsReceivableId);
                    if (art != null)
                    {
                        dr["AccountsReceivableConfigId"] = Convert.ToInt32(art.AccountsReceivableConfigId);
                        var vh = VoucherHeader.GetByDocumentId(art.DocumentId);
                        if (vh != null)
                        {
                            dr["VoucherId"] = vh.VoucherId;
                        }
                    }


                    if (AccountsReceivableConfigId != null)
                        dr["AccountsReceivableConfigId"] = Convert.ToInt32(AccountsReceivableConfigId);
                    else
                    {
                          if (art != null)
                        {
                            dr["AccountsReceivableConfigId"] = Convert.ToInt32(art.AccountsReceivableConfigId);
                           
                        }
                    }                  
                }
                if (accountsReceivableNonTradeId > 0)
                {
                    dr["AccountsReceivableNonTradeId"] = accountsReceivableNonTradeId;
                    AccountsReceivableNonTrade art = AccountsReceivableNonTrade.GetByAccountsReceivableNonTradeId(accountsReceivableNonTradeId);
                    var vh = VoucherHeader.GetByDocumentId(art.DocumentId);
                    if (vh != null)
                    {
                        dr["VoucherId"] = vh.VoucherId;
                    }
                    if (AccountsReceivableConfigId != null)
                        dr["AccountsReceivableConfigId"] = Convert.ToInt32(AccountsReceivableConfigId);
                    else
                    {
                        if (art != null)
                        {
                            dr["AccountsReceivableConfigId"] = Convert.ToInt32(art.AccountsReceivableConfigId);
                           
                        }
                    }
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

                if (branchId > 0)
                {
                    dr["BranchId"] = branchId;
                }

                if (memberId > 0)
                {
                    dr["MemberId"] = memberId;
                }

               if (subsidiaryAccountId > 0)
                {
                    dr["SubsidiaryAccountId"] = subsidiaryAccountId;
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

                /// Added June28,2021
                if (cashReceiptId > 0)
                {
                    dr["CashReceiptId"] = cashReceiptId;
                }

                if (cashReceiptDetailId > 0)
                {
                    dr["CashReceiptDetailId"] = cashReceiptDetailId;
                }
                ///
                enterpriseDataset.AccountTransactionDetail.Rows.Add(dr);
                acc = null;

                list_arg = new ListCountChangedEventArgs();
                list_arg.RowCount = enterpriseDataset.AccountTransactionDetail.Rows.Count;
                RaiseOnListCountChangedEvent();
            }
        }

        public void AddAdjustItem(int AccountId, decimal Amount, string additionalInfo = "", string remarks = "", int? accountsPayableId = null, int? accountsPayableNonTradeId = null, int? customerId = null, int? contactId = null, int? clientId = null, int? personnelId = null, int? providerId = null, bool IsUseShortName = false, int? memberId=null, int? subsidiaryAccountId=null, int? branchId = null, bool isCredit=true)

        {
            if (AccountId > 0)
            {
                var dr = enterpriseDataset.AccountTransactionDetail.NewRow();
                var acc = new ChartOfAccount();
                acc = acc.Load(AccountId);
                dr["AccountId"] = AccountId;
                if (isCredit)
                    dr["Credit"] = Amount;
                else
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
                if (clientId != null)
                {
                    dr["ClientId"] = (int)clientId;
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
                this.gridView1.UpdateSummary();
                acc = null;
                list_arg = new ListCountChangedEventArgs();
                list_arg.RowCount = enterpriseDataset.AccountTransactionDetail.Rows.Count;
                RaiseOnListCountChangedEvent();
            }
        }

        public void saveVoucherDetail(VoucherHeader voucherHeader, Decimal debitAmount, int debitAccountId, JournalHeader journalHeader, Session session)
        {
            VoucherDetail voucherDetail = new VoucherDetail(session);
            voucherDetail.VoucherId = voucherHeader.VoucherId;
            voucherDetail.AccountId = debitAccountId;

            if (debitAmount > 0)
                voucherDetail.Debit = debitAmount;
            else
                voucherDetail.Credit = Math.Abs(debitAmount);


            if (voucherHeader.CustomerId != null)
            {
                voucherDetail.CustomerId = voucherHeader.CustomerId;
            }
            if (voucherHeader.ProviderId != null)
            {
                voucherDetail.ProviderId = voucherHeader.ProviderId;
            }
            if (voucherHeader.ContactId != null)
            {
                voucherDetail.ContactId = voucherHeader.ContactId;
            }
            if (voucherHeader.PersonnelId != null)
            {
                voucherDetail.PersonnelId = voucherHeader.PersonnelId;
            }
            if (voucherHeader.MemberId != null)
            {
                voucherDetail.MemberId = voucherHeader.MemberId;
            }
            if (voucherHeader.ClientId != null)
            {
                voucherDetail.ClientId = voucherHeader.ClientId;
            }            //if (!Convert.IsDBNull(voucher)
            if (voucherHeader.BranchId != null)
            {
                voucherDetail.BranchId = voucherHeader.BranchId;
            }            //{
            if (voucherHeader.SubsidiaryAccountId != null)
            {
                voucherDetail.SubsidiaryAccountId = voucherHeader.SubsidiaryAccountId;
            }                    //    voucherDtl.Remarks = Convert.ToString(drv["Remarks"]);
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
                if (!Convert.IsDBNull(drv["MemberId"]))
                {
                    voucherDtl.MemberId = Convert.ToInt32(drv["MemberId"]);
                }
                if (!Convert.IsDBNull(drv["ClientId"]))
                {
                    voucherDtl.ClientId = Convert.ToInt32(drv["ClientId"]);
                }
                if (!Convert.IsDBNull(drv["BranchId"]))
                {
                    voucherDtl.BranchId = Convert.ToInt32(drv["BranchId"]);
                }
                if (!Convert.IsDBNull(drv["SubsidiaryAccountId"]))
                {
                    voucherDtl.SubsidiaryAccountId = Convert.ToInt32(drv["SubsidiaryAccountId"]);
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

                if (!Convert.IsDBNull(drv["AccountsPayableConfigId"]))
                {
                    voucherDtl.AccountsPayableId = Convert.ToInt32(drv["AccountsPayableConfigId"]);
                }

                if (!Convert.IsDBNull(drv["AccountsReceivableConfigId"]))
                {
                    voucherDtl.AccountsReceivableConfigId = Convert.ToInt32(drv["AccountsReceivableConfigId"]);
                }

                voucherDtl.TransactionDate = voucherHeader.TransactionDate;
                voucherDtl.Save();

                #region "JournalDetail"
                //if (journalHeader != null)
                //{
                //    var journalDtl = new JournalDetail();
                //    journalDtl.JournalHeaderId = journalHeader.JournalHeaderId;
                //    journalDtl.AccountId = Convert.ToInt32(drv["AccountId"]);
                //    if (!Convert.IsDBNull(drv["Credit"]))
                //    {
                //        journalDtl.Credit = Convert.ToDecimal(drv["Credit"]);
                //    }
                //    if (!Convert.IsDBNull(drv["Debit"]))
                //    {
                //        journalDtl.Debit = Convert.ToDecimal(drv["Debit"]);
                //    }
                //    if (!Convert.IsDBNull(drv["CustomerId"]))
                //    {
                //        journalDtl.CustomerId = Convert.ToInt32(drv["CustomerId"]);
                //    }
                //    if (!Convert.IsDBNull(drv["ProviderId"]))
                //    {
                //        journalDtl.ProviderId = Convert.ToInt32(drv["ProviderId"]);
                //    }
                //    if (!Convert.IsDBNull(drv["ContactId"]))
                //    {
                //        journalDtl.ContactId = Convert.ToInt32(drv["ContactId"]);
                //    }
                //    if (!Convert.IsDBNull(drv["PersonnelId"]))
                //    {
                //        journalDtl.PersonnelId = Convert.ToInt32(drv["PersonnelId"]);
                //    }
                //    if (!Convert.IsDBNull(drv["ClientId"]))
                //    {
                //        journalDtl.ClientId = Convert.ToInt32(drv["ClientId"]);
                //    }
                //    if (!Convert.IsDBNull(drv["AccountsReceivableId"]))
                //    {
                //        journalDtl.AccountsReceivableId = Convert.ToInt32(drv["AccountsReceivableId"]);
                //    }
                //    if (!Convert.IsDBNull(drv["AccountsReceivableNonTradeId"]))
                //    {
                //        journalDtl.AccountsReceivableNonTradeId = Convert.ToInt32(drv["AccountsReceivableNonTradeId"]);
                //    }
                //    if (!Convert.IsDBNull(drv["AccountsPayableId"]))
                //    {
                //        journalDtl.AccountsPayableId = Convert.ToInt32(drv["AccountsPayableId"]);
                //    }
                //    if (!Convert.IsDBNull(drv["AccountsPayableNonTradeId"]))
                //    {
                //        journalDtl.AccountsPayableNonTradeId = Convert.ToInt32(drv["AccountsPayableNonTradeId"]);
                //    }
                //    journalDtl.Save();
                //}

                #endregion

            }

            RaiseOnVoucherDetailSavedEvent();
        }

 
        public void saveExpensesToVoucherDetails(VoucherHeader voucherHeader, Decimal creditAmount, int creditAccountId, JournalHeader journalHeader, Session session=null)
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


                //if (journalHeader != null)
                //{
                //    var journalDtl = new JournalDetail();
                //    journalDtl.JournalHeaderId = journalHeader.JournalHeaderId;
                //    journalDtl.AccountId = Convert.ToInt32(drv["AccountId"]);
                //    if (!Convert.IsDBNull(drv["Credit"]))
                //    {
                //        journalDtl.Debit = Convert.ToDecimal(drv["Credit"]);
                //    }
                //    if (!Convert.IsDBNull(drv["Debit"]))
                //    {
                //        journalDtl.Debit = Convert.ToDecimal(drv["Debit"]);
                //    }
                //    if (!Convert.IsDBNull(drv["CustomerId"]))
                //    {
                //        journalDtl.CustomerId = Convert.ToInt32(drv["CustomerId"]);
                //    }
                //    if (!Convert.IsDBNull(drv["ProviderId"]))
                //    {
                //        journalDtl.ProviderId = Convert.ToInt32(drv["ProviderId"]);
                //    }
                //    if (!Convert.IsDBNull(drv["ContactId"]))
                //    {
                //        journalDtl.ContactId = Convert.ToInt32(drv["ContactId"]);
                //    }
                //    if (!Convert.IsDBNull(drv["PersonnelId"]))
                //    {
                //        journalDtl.PersonnelId = Convert.ToInt32(drv["PersonnelId"]);
                //    }
                //    if (!Convert.IsDBNull(drv["ClientId"]))
                //    {
                //        journalDtl.ClientId = Convert.ToInt32(drv["ClientId"]);
                //    }
                //    if (!Convert.IsDBNull(drv["AccountsReceivableId"]))
                //    {
                //        journalDtl.AccountsReceivableId = Convert.ToInt32(drv["AccountsReceivableId"]);
                //    }
                //    if (!Convert.IsDBNull(drv["AccountsReceivableNonTradeId"]))
                //    {
                //        journalDtl.AccountsReceivableNonTradeId = Convert.ToInt32(drv["AccountsReceivableNonTradeId"]);
                //    }
                //    if (!Convert.IsDBNull(drv["AccountsPayableId"]))
                //    {
                //        journalDtl.AccountsPayableId = Convert.ToInt32(drv["AccountsPayableId"]);
                //    }
                //    if (!Convert.IsDBNull(drv["AccountsPayableNonTradeId"]))
                //    {
                //        journalDtl.AccountsPayableNonTradeId = Convert.ToInt32(drv["AccountsPayableNonTradeId"]);
                //    }
                //    journalDtl.Save();
                //}
            }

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
                if (Convert.ToDouble(colDebit.SummaryItem.SummaryValue) == Convert.ToDouble(colCredit.SummaryItem.SummaryValue))
                {
                    TotalAmount = Convert.ToDouble(colCredit.SummaryItem.SummaryValue);
                    if (IsCheckIssuanceActivated)
                    {
                        RaiseOnCheckIssuanceEnabledEvent();
                    }
                    RaiseOnBothSidesBalancedUpdatedEvent();
                }
                else
                {
                    RaiseOnAccountUpdatedEvent();
                   // RaiseOnBothSidesNotBalancedUpdatedEvent();
                }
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

                        if (!Convert.IsDBNull(account.IsSLBranch))
                        {
                            if (account.IsSLBranch)
                            {
                                var xDlg = new xdlgBranch();
                                xDlg.BranchIdList = account.AllowedBranchIdSubsidiaryList;
                                xDlg.ShowDialog();
                                if (xDlg.DialogResult == DialogResult.OK)
                                {
                                    view.SetRowCellValue(rowHandle, view.Columns["BranchId"], xDlg.BranchId);
                                    view.SetRowCellValue(rowHandle, view.Columns["AccountName"], account.AccountName + " - " + xDlg.branch.BranchCode);
                                    toolStripStatusLabel1.Text = "Account Name: " + account.AccountName;
                                    toolStripStatusLabel2.Text = "Subsidiary Name:" + xDlg.branch.BranchCode;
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
                var accId = drv["AccountId"];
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
                if (Convert.ToDouble(colDebit.SummaryItem.SummaryValue) == Convert.ToDouble(colCredit.SummaryItem.SummaryValue))
                {
                    TotalAmount = Convert.ToDouble(colCredit.SummaryItem.SummaryValue);
                    if (IsCheckIssuanceActivated)
                    {
                        RaiseOnCheckIssuanceEnabledEvent();
                    }
                    RaiseOnBothSidesBalancedUpdatedEvent();
                }
                else
                {
                    RaiseOnBothSidesNotBalancedUpdatedEvent();
                }
            }
        }

        private void gridView1_InitNewRow(object sender, InitNewRowEventArgs e)
        {
        }
        /*
        public void SaveCashReceiptDetail(int cashReceiptId, int documentId, Session session)
        {
            foreach (DataRowView drv in accountTransactionDetailBindingSource)
            {
                var account = new ChartOfAccount(session);
                account = account.Load(Convert.ToInt32(drv["AccountId"]));


                if (Convert.ToDecimal(drv["Credit"]) > 0)
                {
                    var cashRcptDtl = new CashReceiptDetail(session);
                    cashRcptDtl.CashReceiptId = cashReceiptId;
                    cashRcptDtl.Amount = Convert.ToDecimal(drv["Credit"]);



                    if (!Convert.IsDBNull(drv["Remarks"]))
                    {
                        cashRcptDtl.Remarks = Convert.ToString(drv["Remarks"]);
                    }


                    if (!Convert.IsDBNull(drv["CustomerId"]))

                    {
                        cashRcptDtl.CustomerId = Convert.ToInt32(drv["CustomerId"]);
                    }

                    if (!Convert.IsDBNull(drv["ProviderId"]))
                    {
                        cashRcptDtl.ProviderId = Convert.ToInt32(drv["ProviderId"]);
                    }

                    if (!Convert.IsDBNull(drv["ContactId"]))
                    {
                        cashRcptDtl.ContactId = Convert.ToInt32(drv["ContactId"]);
                    }

                    if (!Convert.IsDBNull(drv["PersonnelId"]))
                    {
                        cashRcptDtl.PersonnelId = Convert.ToInt32(drv["PersonnelId"]);
                    }

                    if (!Convert.IsDBNull(drv["ClientId"]))
                    {
                        cashRcptDtl.ClientId = Convert.ToInt32(drv["ClientId"]);
                    }

                    if (!Convert.IsDBNull(drv["AccountsReceivableId"]))
                    {
                        cashRcptDtl.AccountsReceivableId = Convert.ToInt32(drv["AccountsReceivableId"]);
                    }

                    if (!Convert.IsDBNull(drv["MemberId"]))
                    {
                        cashRcptDtl.MemberId = Convert.ToInt32(drv["MemberId"]);
                    }
                    if (!Convert.IsDBNull(drv["AccountsReceivableNonTradeId"]))
                    {
                        cashRcptDtl.AccountsReceivableNonTradeId = Convert.ToInt32(drv["AccountsReceivableNonTradeId"]);
                    }

                    if (!Convert.IsDBNull(drv["AccountsPayableConfigId"]))
                    {
                        cashRcptDtl.AccountsPayableConfigId = Convert.ToInt32(drv["AccountsPayableConfigId"]);
                    }
                    if (!Convert.IsDBNull(drv["AccountsReceivableConfigId"]))
                    {
                        cashRcptDtl.AccountsPayableConfigId = Convert.ToInt32(drv["AccountsReceivableConfigId"]);
                    }

                    cashRcptDtl.Save();
                }
            }
        }
        */
   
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


        public void SetReceiptIds(int cashReceiptDetailId, int cashReceiptId) 
        {
            // xctlAccDtls.Tag = Tag as Personnel;

            for (int i = 0; i < accountTransactionDetailBindingSource.Count ; i++)
            {
                DataRowView drv = accountTransactionDetailBindingSource[i] as DataRowView;
                if (i == 0)
                    drv["CashReceiptDetailId"] = cashReceiptDetailId;
                drv["CashReceiptId"] = cashReceiptId;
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

                    if (account.AccountFamilyName == "INCOME" && arAccount != null)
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


        public void LoadEntries0(int voucherId)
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
            list_arg = new ListCountChangedEventArgs();
            list_arg.RowCount = enterpriseDataset.AccountTransactionDetail.Rows.Count;
            RaiseOnListCountChangedEvent();
        }

        public void LoadCashReceiptDetailEntries(int voucherId)
        {
            // var CashReceiptDetail = new CashReceiptDetail();
            var xpVdtl = CashReceiptDetail.GetByCashReceiptId(voucherId);
            enterpriseDataset.AccountTransactionDetail.Rows.Clear();

            foreach (CashReceiptDetail vdtl in xpVdtl)
            {
                if (Convert.ToDecimal(vdtl.Amount) > 0)
                {
                    var dr = enterpriseDataset.AccountTransactionDetail.NewAccountTransactionDetailRow();

                    var account = new ChartOfAccount();
                    account = account.Load(Convert.ToInt32(vdtl.AccountId));


                    dr["AccountName"] = account.AccountName;

                    dr["CashReceiptDetailId"] = Convert.ToInt32(vdtl.CashReceiptDetailId);

                    dr["AccountId"] = Convert.ToInt32(vdtl.AccountId);
                    dr["Debit"] = 0;
                    dr["Credit"] = Convert.ToDecimal(vdtl.Amount);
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
                    //if (vdtl.AccountsPayableId != null)
                    //{
                    //    dr["AccountsPayableId"] = vdtl.AccountsPayableId;
                    //}
                    if (vdtl.AccountsReceivableNonTradeId != null)
                    {
                        dr["AccountsReceivableNonTradeId"] = vdtl.AccountsReceivableNonTradeId;
                    }
                    //if (vdtl.AccountsPayableNonTradeId != null)
                    //{
                    //    dr["AccountsPayableNonTradeId"] = vdtl.AccountsPayableNonTradeId;
                    //}
                    if (vdtl.AccountsPayableConfigId != null)
                        dr["AccountsPayableConfigId"] = vdtl.AccountsPayableConfigId;
                    if (vdtl.AccountsReceivableConfigId != null)
                        dr["AccountsReceivableConfigId"] = vdtl.AccountsReceivableConfigId;


                    enterpriseDataset.AccountTransactionDetail.Rows.Add(dr);

                    account = null;
                }
            }
            //CashReceiptDetail = null;
            list_arg = new ListCountChangedEventArgs();
            list_arg.RowCount = enterpriseDataset.AccountTransactionDetail.Rows.Count;
            RaiseOnListCountChangedEvent();
        }


        public void LoadEntries(int voucherId, Session session = null)
        {
            if (session == null)
                session = new Session();

            //var CashReceiptDetail = new CashReceiptDetail();
            var xpVdtl = CashReceiptDetail.GetByCashReceiptId(voucherId, session: session);
            enterpriseDataset.AccountTransactionDetail.Rows.Clear();
            if (xpVdtl.Count > 0)
            {
                foreach (CashReceiptDetail vdtl in xpVdtl)
                {
                    var dr = enterpriseDataset.AccountTransactionDetail.NewAccountTransactionDetailRow();

                    var account = new ChartOfAccount(session);
                    account = account.Load(Convert.ToInt32(vdtl.AccountId));

                    if (account.AccountFamilyName == "ASSET")
                        if (vdtl.Amount > 0)
                        {
                            xBank = Bank.GetBankByAccountId(account.AccountId);
                            if (xBank != null)
                                if (xBank.AccountType == "CHECKING")
                                    bank = xBank;
                        }

                    dr["AccountName"] = account.AccountName;

                    dr["CashReceiptDetailId"] = Convert.ToInt32(vdtl.CashReceiptDetailId);

                    dr["AccountId"] = Convert.ToInt32(vdtl.AccountId);
                    dr["Debit"] = 0; //Convert.ToDecimal(vdtl.Debit);
                    dr["Credit"] = Convert.ToDecimal(vdtl.Amount);

                    //if (vdtl.LedgerId != null)
                    //    if (vdtl.LedgerId > 0)
                    //    {
                    //        dr["PreviousDebit"] = Convert.ToDecimal(vdtl.PreviousDebit);
                    //        dr["PreviousCredit"] = Convert.ToDecimal(vdtl.PreviousCredit);
                    //    }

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

                    if (vdtl.SubsidiaryAccountId > 0)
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
                                var accountName = account.AccountName + " - " + subsidiaryAccount.AccountName;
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
                        var art = AccountsReceivableTrade.GetByAccountsReceivableTradeId(Convert.ToInt32(vdtl.AccountsReceivableId));
                        if (art != null)
                        {

                            var vh = VoucherHeader.GetByDocumentId(art.DocumentId);
                            if (vh != null)
                            {
                                dr["VoucherId"] = vh.VoucherId;
                            }
                        }

                    }

                    //if (vdtl.AccountsPayableId != null)
                    //{
                    //    dr["AccountName"] += AccountsPayableTrade.GetByReferenceByAccountsPayableTradeId((int)vdtl.AccountsPayableId, session: session);
                    //    dr["AccountsPayableId"] = vdtl.AccountsPayableId;
                    //}

                    if (vdtl.AccountsReceivableNonTradeId != null)
                    {
                        dr["AccountName"] += AccountsReceivableNonTrade.GetByReferenceByAccountsReceivableNonTradeId((int)vdtl.AccountsReceivableNonTradeId, session: session);
                        dr["AccountsReceivableNonTradeId"] = vdtl.AccountsReceivableNonTradeId;
                        var art = AccountsReceivableNonTrade.GetByAccountsReceivableNonTradeId(Convert.ToInt32(vdtl.AccountsReceivableNonTradeId));
                        if (art != null)
                        {
                            var vh = VoucherHeader.GetByDocumentId(art.DocumentId);
                            if (vh != null)
                            {
                                dr["VoucherId"] = vh.VoucherId;
                            }
                        }
                    }

                    //if (vdtl.AccountsPayableNonTradeId != null)
                    //{
                    //    dr["AccountName"] += AccountsPayableNonTrade.GetByReferenceByAccountsPayableNonTradeId((int)vdtl.AccountsPayableNonTradeId, session: session);
                    //    dr["AccountsPayableNonTradeId"] = vdtl.AccountsPayableNonTradeId;
                    //}

                    if (vdtl.AccountsPayableConfigId != null)
                        dr["AccountsPayableConfigId"] = vdtl.AccountsPayableConfigId;

                    if (vdtl.AccountsReceivableConfigId != null)
                        dr["AccountsReceivableConfigId"] = vdtl.AccountsReceivableConfigId;

                    if (vdtl.SubsidiaryAccountId > 0)
                        dr["SubsidiaryAccountId"] = vdtl.SubsidiaryAccountId;

                    if (vdtl.Remarks != null)
                        dr["Remarks"] = vdtl.Remarks;

                    enterpriseDataset.AccountTransactionDetail.Rows.Add(dr);
                   // CheckForBankAccounts(account, dr, LookUpSession);

                    account = null;
                }
            }
            else
            {
                xpVdtl = CashReceiptDetail.GetByCashReceiptId(voucherId, session: session);
                foreach (CashReceiptDetail vdtl in xpVdtl)
                {
                    var dr = enterpriseDataset.AccountTransactionDetail.NewAccountTransactionDetailRow();

                    var account = new ChartOfAccount();
                    account = account.Load(Convert.ToInt32(vdtl.AccountId));


                    dr["AccountName"] = account.AccountName;

                    // dr["CashReceiptDetailId"] = Convert.ToInt32(vdtl.CashReceiptDetailId);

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
                        dr["SubsidiaryAccountsId"] = vdtl.SubsidiaryAccountId;
                    //if (vdtl.AccountsPayableNonTradeId != null)
                    //{
                    //    dr["AccountName"] += AccountsPayableNonTrade.GetByReferenceByAccountsPayableNonTradeId((int)vdtl.AccountsPayableNonTradeId);
                    //    dr["AccountsPayableNonTradeId"] = vdtl.AccountsPayableNonTradeId;
                    //}
                    enterpriseDataset.AccountTransactionDetail.Rows.Add(dr);

                    account = null;
                }

            }
            //CashReceiptDetail = null;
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
                list_arg = new ListCountChangedEventArgs();
                list_arg.RowCount = enterpriseDataset.AccountTransactionDetail.Rows.Count;
                RaiseOnListCountChangedEvent();
            }

            arg2 = new TotalsChangedEventArgs();
            arg2.TotalCredit = Convert.ToDecimal(colCredit.SummaryItem.SummaryValue);
            arg2.TotalDebit = Convert.ToDecimal(colDebit.SummaryItem.SummaryValue);

            RaiseOnTotalsChangedEvent();


        }

        private void clearItemsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            enterpriseDataset.AccountTransactionDetail.Rows.Clear();
            enterpriseDataset.AccountTransactionDetail.AcceptChanges();
            list_arg = new ListCountChangedEventArgs();
            list_arg.RowCount = enterpriseDataset.AccountTransactionDetail.Rows.Count;
            RaiseOnListCountChangedEvent();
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


                    arg2 = new TotalsChangedEventArgs();
                    arg2.TotalCredit = Convert.ToDecimal(colCredit.SummaryItem.SummaryValue);
                    arg2.TotalDebit = Convert.ToDecimal(colDebit.SummaryItem.SummaryValue);


                    RaiseOnTotalsChangedEvent();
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

                list_arg = new ListCountChangedEventArgs();
                list_arg.RowCount = enterpriseDataset.AccountTransactionDetail.Rows.Count;
                RaiseOnListCountChangedEvent();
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
                view.SetRowCellValue(rowHandle, view.Columns["AccountId"], account.AccountId);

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
                    }
                }
                if (!Convert.IsDBNull(account.IsSLCustomers))
                {
                    if (account.IsSLCustomers)
                    {
                        var xDlg = new xdlgCustomers();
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
            }
        }

        public void RestoreLayout(string parentForm, bool IsRestoreFromCommon = false)
        {
            McREAD.Utilities.CFunctions.RestoreLayoutFromXML(parentForm + this.Name, this.gridView1, HomeFolder: Enterprise.Controls.Globals.SettingsFolder, IsRestoreFromCommon: IsRestoreFromCommon);
        }
        public void SaveLayout(string parentForm, bool IsSaveToCommon = false)
        {
            McREAD.Utilities.CFunctions.SaveLayoutToXML(parentForm + this.Name, this.gridView1, HomeFolder: Enterprise.Controls.Globals.SettingsFolder, IsSaveToCommon: IsSaveToCommon);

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

        private void accountTransactionDetailBindingSource_ListChanged(object sender, System.ComponentModel.ListChangedEventArgs e)
        {
           
        }

        DataRowView CurrentRowSelected = null;
        private void gridView1_PopupMenuShowing(object sender, PopupMenuShowingEventArgs e)
        {
            McGridView view = (McGridView)sender;
            CurrentRowSelected = this.gridView1.GetFocusedRow() as DataRowView;
            if (e.HitInfo.InDataRow)
            {
                if (CurrentRowSelected != null)
                {
                    if (!Convert.IsDBNull(CurrentRowSelected["VoucherId"]))
                    {
                        if (Convert.ToInt32(CurrentRowSelected["VoucherId"]) > 0)
                        {
                            e.Menu.Items.Add(new DXMenuItem("Preview Source Voucher", previewVoucherToolStripMenuItem_Click));
                        }
                    }
                }

                    e.Menu.Items.Add(new DXMenuItem("Delete Selected Item/s", toolStripDeleteItem_Click));
                e.Menu.Items.Add(new DXMenuItem("Clear Items", clearItemsToolStripMenuItem_Click));
                e.Menu.Items.Add(new DXMenuItem("Reload Chart Of Accounts", reloadChartOfAccountsToolStripMenuItem_Click));
                //if (focusedRow != null)
                //{
                //    if (!Convert.IsDBNull(focusedRow["AccountsReceivableId"]))
                //        e.Menu.Items.Add(new DXMenuItem("Remove From A/R Register", removeFromRegisterToolStripMenuItem_Click));
                //    if (!Convert.IsDBNull(focusedRow["AccountsPayableId"]))
                //        e.Menu.Items.Add(new DXMenuItem("Remove From A/P Register", removeFromRegisterToolStripMenuItem_Click));
                //    if (!Convert.IsDBNull(focusedRow["SubsidiaryAccountId"]))
                //        e.Menu.Items.Add(new DXMenuItem("Remove From Subsidiary Register", removeFromRegisterToolStripMenuItem_Click));
                //}
                //if (this.bank != null)
                //    e.Menu.Items.Add(new DXMenuItem("Show Check Info", showCheckInfoItemsToolStripMenuItem_Click));

                e.Menu.Items.Add(new DXMenuItem("Clear All Except Selected", clearAllExceptThisToolStripMenuItem_Click));
                e.Menu.Items.Add(new DXMenuItem("Clear All Except Marked Selected", clearAllExceptSelected));
                 e.Menu.Items.Add(new DXMenuItem("Enter Total Amount To Be Paid", enterTotalPaymentToolStripMenuItem_Click));
           }
            view.McGridView_PopupMenuShowing(sender, e);
            
        }

        private void previewVoucherToolStripMenuItem_Click(object sender, EventArgs e)
        {
           PreviewVoucher();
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

            arg2 = new TotalsChangedEventArgs();
            arg2.TotalCredit = Convert.ToDecimal(colCredit.SummaryItem.SummaryValue);
            arg2.TotalDebit = Convert.ToDecimal(colDebit.SummaryItem.SummaryValue);

            RaiseOnTotalsChangedEvent();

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

            arg2 = new TotalsChangedEventArgs();
            arg2.TotalCredit = Convert.ToDecimal(colCredit.SummaryItem.SummaryValue);
            arg2.TotalDebit = Convert.ToDecimal(colDebit.SummaryItem.SummaryValue);

            RaiseOnTotalsChangedEvent();

        }


        public  DataRowView currentFocusedRow
        {
            get;
            set;
        }
        private void gridView1_FocusedRowChanged(object sender, DevExpress.XtraGrid.Views.Base.FocusedRowChangedEventArgs e)
        {
            GetFocusedRow();
        }

        private void GetFocusedRow()
        {
            currentFocusedRow = this.gridView1.GetFocusedRow() as DataRowView;
            arg2 = new TotalsChangedEventArgs();
            arg2.TotalCredit = Convert.ToDecimal(colCredit.SummaryItem.SummaryValue);
            arg2.TotalDebit = Convert.ToDecimal(colDebit.SummaryItem.SummaryValue);
          
            RaiseOnTotalsChangedEvent();

        }

        public void SetCreditAmountToFocusedRow(decimal creditAmount)
        {
            GetFocusedRow();
            if (currentFocusedRow!=null)
            {
                currentFocusedRow["Credit"]=creditAmount;
            }
        }

   public void SetDebitAmountToFocusedRow(decimal debitAmount)
        {
            GetFocusedRow();
            if (currentFocusedRow!=null)
            {
                currentFocusedRow["Debit"]=debitAmount;
            }
        }
    }
}
