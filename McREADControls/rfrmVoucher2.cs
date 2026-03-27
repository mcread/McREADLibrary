using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using Enterprise.Types.GeneratedTypes.XPO;
using DevExpress.Xpo;

namespace Enterprise.Controls
{
    public partial class rfrmVoucher : McREAD.Utilities.rfrmGridBaseForm
    {
        public rfrmVoucher()
        {
            InitializeComponent();
        }
        public delegate void OnVoucherSavedEventHandler(object sender, EventArgs e);

        public event OnVoucherSavedEventHandler OnVoucherSavedEvent;

        protected virtual void RaiseOnVoucherSavedEvent()
        {
            if (OnVoucherSavedEvent != null)
            {
                OnVoucherSavedEvent(this, new EventArgs());
            }
        }
        public delegate void OnCheckSavedEventHandler(object sender, EventArgs e);

        public event OnCheckSavedEventHandler OnCheckSavedEvent;

        protected virtual void RaiseOnCheckSavedEvent()
        {
            if (OnCheckSavedEvent != null)
            {
                OnCheckSavedEvent(this, new EventArgs());
            }
        }

        public bool IsBalance { get;
            set; }
        private void xctlAccountDetails21_OnBothSidesBalancedUpdatedEvent(object sender, EventArgs e)
        {
            IsBalance  = true;
        }

        private void xctlAccountDetails21_OnBothSidesNotBalancedUpdatedEvent(object sender, EventArgs e)
        {
            IsBalance = false;
        }

        public void SaveVoucher(bool IsValidate = false)
        {
            if (MessageBox.Show("About to save " + xctlVoucherHeader1.DocCode, "Save " + xctlVoucherHeader1.DocCode, MessageBoxButtons.OKCancel) == System.Windows.Forms.DialogResult.OK)
            {
                xctlVoucherHeader1.Tag = Tag;
                xctlAccountDetails1.Tag = Tag;
                xctlVoucherHeader1.GetActiveBranchCompanyAccountingSetup();
                var voucherHeader = xctlVoucherHeader1.Save(xctlVoucherHeader1.DocCode + " Entry", IsValidate);
                xctlAccountDetails1.saveVoucherDetail(xctlVoucherHeader1.VoucherHeader, xctlVoucherHeader1.JournalHeader);
                if (xctlCVFooter1.BankId > 0)
                {
                   // xctlCVFooter1.Check = new CheckRegister();
                    xctlCVFooter1.Check = CheckRegister.GetByVoucherId(voucherHeader.VoucherId);
                    CheckRegister check;
                    check =   xctlCVFooter1.SaveCheckPayment(voucherHeader, xctlCVFooter1.Check );
                    var voucherDetail = new VoucherDetail();
                    voucherDetail = voucherDetail.GetByVoucherHeaderIdAndAccountId(xctlVoucherHeader1.VoucherHeader.VoucherId, xctlCVFooter1.AccountId);
                    check.VoucherDetailId = voucherDetail.VoucherDetailId;
                    RaiseOnCheckSavedEvent();
                }
                RaiseOnVoucherSavedEvent();
            }
        }

        public void CloseCV()
        {
            Dispose();
            Close();
        }

        private void xctlAccountDetails21_OnCheckIssuanceEnabledEvent(object sender, EventArgs e)
        {
            splitContainerControl2.PanelVisibility = DevExpress.XtraEditors.SplitPanelVisibility.Both;
        }

        private void xctlAccountDetails21_OnCheckIssuanceDisabledEvent(object sender, EventArgs e)
        {
            splitContainerControl2.PanelVisibility = DevExpress.XtraEditors.SplitPanelVisibility.Panel1;
        }

        private void xctlAccountDetails21_OnVoucherDetailSavedEvent(object sender, EventArgs e)
        {
        }

        private void xctlCVFooter1_OnCheckSavedEvent(object sender, EventArgs e)
        {
        }

        private void xctlVoucherHeader1_Load(object sender, EventArgs e)
        {
        }

        private void xfrmVoucher_Load(object sender, EventArgs e)
        {
            xctlVoucherHeader1.Tag = Tag;
            xctlAccountDetails1.Tag = Tag;
            splitContainerControl2.PanelVisibility = DevExpress.XtraEditors.SplitPanelVisibility.Panel1;
        }

        private void iPrint_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
        }

        private void layoutControlGroupCheckInfo_Hiding(object sender, EventArgs e)
        {
            xctlCVFooter1.Bank = null;
            xctlCVFooter1.CheckAmount = 0;
            xctlCVFooter1.Payee = null;
            xctlCVFooter1.CheckNo = null;
            xctlCVFooter1.BankId = 0;
        }

        private void layoutControlGroupCheckInfo_Showing(object sender, EventArgs e)
        {
            xctlCVFooter1.Bank = xctlAccountDetails1.bank;
            xctlCVFooter1.CheckAmount = xctlAccountDetails1.CheckAmount;
            xctlCVFooter1.Payee = xctlVoucherHeader1.VoucherHeaderName;
            xctlCVFooter1.CheckNo = xctlCVFooter1.Bank.LastCheckNumber;
            xctlCVFooter1.CheckDate = xctlVoucherHeader1.TransactionDate;
            xctlCVFooter1.BankId = xctlCVFooter1.Bank.BankId;
            xctlCVFooter1.Display();
        }

        private void xctlVoucherHeader1_OnVoucherIdSelectedEvent(object sender, EventArgs e)
        {
            xctlAccountDetails1.LoadEntries(Convert.ToInt32(xctlVoucherHeader1.VoucherId));

            if (xctlCVFooter1.LoadCheck(Convert.ToInt32(xctlVoucherHeader1.VoucherId)) != null)
            {
                splitContainerControl2.PanelVisibility = DevExpress.XtraEditors.SplitPanelVisibility.Both;
                xctlCVFooter1.Display();
            }
        }

        private void xctlVoucherHeader1_OnContactSelectedEvent(object sender, EventArgs e)
        {
            if (Enterprise.Controls.Globals.CompanyAccountSetup.AccountsPayableNonTradeId > 0)
            {
                var ARNonTrade = new AccountsPayableNonTrade();
                XPCollection pendingARNTs = AccountsPayableNonTrade.GetUnPaidContactIdAndAccountId(Convert.ToInt32(xctlVoucherHeader1.ContactId),Convert.ToInt32(Enterprise.Controls.Globals.CompanyAccountSetup.AccountsPayableNonTradeId));
                if (pendingARNTs.Count > 0)
                {
                    var cust = new Contact();
                    cust = cust.Load(Convert.ToInt32(xctlVoucherHeader1.ContactId));
                    foreach (AccountsPayableNonTrade art in pendingARNTs)
                    {
                        var arNTHeader = new AccountsPayableNonTrade();
                        arNTHeader = arNTHeader.Load(art.AccountsPayableNonTradeId);
                        var refDoc = string.Empty;
                        if (arNTHeader.Reference != null)
                        {
                            refDoc = arNTHeader.Reference;
                        }
                        xctlAccountDetails1.AddDebitItem(art.AccountId, art.Balance, cust.ContactName + " - " + arNTHeader.TransactionDate.ToShortDateString() + " - " + refDoc, accountsPayableNonTradeId: art.AccountsPayableNonTradeId, contactId: Convert.ToInt32(xctlVoucherHeader1.ContactId), accountsPayableConfigId: art.AccountsPayableConfigId);
                        arNTHeader = null;
                    }
                }
            }
        }


        public bool IsGetUnpaidAR
        { get; set; }

        public bool IsGetUnpaidAP
        { get; set; }
        public virtual void xctlVoucherHeader1_OnCustomerSelectedEvent(object sender, EventArgs e)
        {
            if (IsGetUnpaidAR)
                GetAllUnpaidAR();
        }

        private void GetAllUnpaidAR(Session session = null)
        {
            var ARTrade = new AccountsReceivableTrade();
            var pendingARs = ARTrade.GetUnPaidReceivablesByCustomerId(Convert.ToInt32(xctlVoucherHeader1.CustomerId));
            if (pendingARs.Count > 0)
            {
                var cust = new Customer();
                cust = cust.Load(Convert.ToInt32(xctlVoucherHeader1.CustomerId));
                foreach (AccountsReceivableTrade art in pendingARs)
                {
                    var arHeader = AccountsReceivableTrade.GetById(art.AccountsReceivableId);

                    var refDoc = string.Empty;
                    if (arHeader.Reference != null)
                    {
                        refDoc = arHeader.Reference;
                    }

                    xctlAccountDetails1.AddCreditItem(art.AccountId, art.Balance, cust.CustomerName.Trim() + " - " + arHeader.TransactionDate.ToShortDateString() + " - " + refDoc, accountsReceivableId: art.AccountsReceivableId, customerId: Convert.ToInt32(xctlVoucherHeader1.CustomerId), accountsReceivableConfigId: art.AccountsReceivableConfigId);
                    arHeader = null;
                }
            }
            var ARNonTrade = new AccountsReceivableNonTrade();
            var pendingARNTs = ARNonTrade.GetUnPaidReceivablesByCustomerId(Convert.ToInt32(xctlVoucherHeader1.CustomerId));
            if (pendingARNTs.Count > 0)
            {
                var cust = new Customer();
                cust = cust.Load(Convert.ToInt32(xctlVoucherHeader1.CustomerId));
                foreach (AccountsReceivableNonTrade art in pendingARNTs)
                {
                    var arNTHeader = new AccountsReceivableNonTrade();
                    arNTHeader = arNTHeader.Load(art.AccountsReceivableNonTradeId);
                    var refDoc = string.Empty;
                    if (arNTHeader.Reference != null)
                    {
                        refDoc = arNTHeader.Reference;
                    }
                    xctlAccountDetails1.AddCreditItem(art.AccountId, art.Balance, cust.CustomerName.Trim() + " - " + arNTHeader.TransactionDate.ToShortDateString() + " - " + refDoc, accountsReceivableNonTradeId: art.AccountsReceivableNonTradeId, customerId: Convert.ToInt32(xctlVoucherHeader1.CustomerId), accountsReceivableConfigId: art.AccountsReceivableConfigId);
                    arNTHeader = null;
                }
            }

        }

        private void xctlVoucherHeader1_OnPersonnelSelectedEvent(object sender, EventArgs e)
        {
        }

        private void xctlVoucherHeader1_OnProviderSelectedEvent(object sender, EventArgs e)
        {
            if (Enterprise.Controls.Globals.CompanyAccountSetup.AccountsPayableId > 0)
            {
                var ARTrade = new AccountsPayableTrade();
                var pendingAPs = AccountsPayableTrade.GetUnPaidAccountsPayablesTradeByProviderIdAndAccountId(Convert.ToInt32(xctlVoucherHeader1.ProviderId), Convert.ToInt32(Enterprise.Controls.Globals.CompanyAccountSetup.AccountsPayableId), hostBranchId: Enterprise.Controls.Globals.DefaultBranch.BranchId);
                if (pendingAPs.Count > 0)
                {
                    var cust = new Provider();
                    cust = cust.Load(Convert.ToInt32(xctlVoucherHeader1.ProviderId));
                    foreach (AccountsPayableTrade art in pendingAPs)
                    {
                        var arHeader = new AccountsPayableTrade();
                        arHeader = arHeader.Load(art.AccountsPayableId);
                        var refDoc = string.Empty;
                        if (arHeader.Reference != null)
                        {
                            refDoc = arHeader.Reference;
                        }
                        xctlAccountDetails1.AddDebitItem(art.AccountId, art.Balance, cust.ProviderName + " - " + arHeader.TransactionDate.ToShortDateString() + " - " + refDoc, accountsPayableId: art.AccountsPayableId, providerId: Convert.ToInt32(xctlVoucherHeader1.ProviderId), accountsPayableConfigId: art.AccountsPayableConfigId);
                        arHeader = null;
                    }
                }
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



        private void xctlVoucherHeader1_OnClientSelectedEvent(object sender, EventArgs e)
        {
        }

        private void rfrmVoucher_OnSaveActivatedEvent(object sender, EventArgs e)
        {
        }

        public void SaveLayout(string formName)
        {
            this.xctlVoucherHeader1.SaveLayout(formName);
            this.xctlAccountDetails1.SaveLayout(formName);
            this.xctlCVFooter1.SaveLayout(formName);
        }
        public void RestoreLayout(string formName)
        {
            this.xctlVoucherHeader1.RestoreLayout(formName);
            this.xctlAccountDetails1.RestoreLayout(formName);
            this.xctlCVFooter1.RestoreLayout(formName);
        }

    }
}
