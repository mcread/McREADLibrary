using System;
using System.Collections.Generic;
using System.Windows.Forms;
using DevExpress.Xpo;
using DevExpress.XtraEditors;
using Enterprise.Types.GeneratedTypes.XPO;
using Enterprise.Types.Generated.XPO.Coop;
using Enterprise.Controls.Helpers;

namespace Enterprise.Controls
{
    public partial class xctlAPNonTradeEntry : DevExpress.XtraEditors.XtraUserControl
    {



        #region "eventHandlers"
        // Declare the delegate (if using non-generic pattern).
        public delegate void OnCustomerSelectedEventHandler(object sender, EventArgs e);

        // Declare the event.
        public event OnCustomerSelectedEventHandler OnCustomerSelectedEvent;

        // Wrap the event in a protected virtual method
        // to enable derived classes to raise the event.
        protected virtual void RaiseOnCustomerSelectedEvent()
        {
            // Raise the event by using the () operator.
            if (OnCustomerSelectedEvent != null)
                OnCustomerSelectedEvent(this, new EventArgs());
        }

        // Declare the delegate (if using non-generic pattern).
        public delegate void OnSubsidiaryAccountSelectedEventHandler(object sender, EventArgs e);

        // Declare the event.
        public event OnSubsidiaryAccountSelectedEventHandler OnSubsidiaryAccountSelectedEvent;

        // Wrap the event in a protected virtual method
        // to enable derived classes to raise the event.
        protected virtual void RaiseOnSubsidiaryAccountSelectedEvent()
        {
            // Raise the event by using the () operator.
            if (OnSubsidiaryAccountSelectedEvent != null)
                OnSubsidiaryAccountSelectedEvent(this, new EventArgs());
        }

    // Declare the delegate (if using non-generic pattern).
        public delegate void OnClientSelectedEventHandler(object sender, EventArgs e);

        // Declare the event.
        public event OnClientSelectedEventHandler OnClientSelectedEvent;

        // Wrap the event in a protected virtual method
        // to enable derived classes to raise the event.
        protected virtual void RaiseOnClientSelectedEvent()
        {
            // Raise the event by using the () operator.
            if (OnClientSelectedEvent != null)
                OnClientSelectedEvent(this, new EventArgs());
        }

      public delegate void OnContactSelectedEventHandler(object sender, EventArgs e);

        // Declare the event.
        public event OnContactSelectedEventHandler OnContactSelectedEvent;

        // Wrap the event in a protected virtual method
        // to enable derived classes to raise the event.
        protected virtual void RaiseOnContactSelectedEvent()
        {
            // Raise the event by using the () operator.
            if (OnContactSelectedEvent != null)
                OnContactSelectedEvent(this, new EventArgs());
        }
        public delegate void OnPersonnelSelectedEventHandler(object sender, EventArgs e);

        // Declare the event.
        public event OnPersonnelSelectedEventHandler OnPersonnelSelectedEvent;

        // Wrap the event in a protected virtual method
        // to enable derived classes to raise the event.
        protected virtual void RaiseOnPersonnelSelectedEvent()
        {
            // Raise the event by using the () operator.
            if (OnPersonnelSelectedEvent != null)
                OnPersonnelSelectedEvent(this, new EventArgs());
        }
        // Declare the delegate (if using non-generic pattern).
        public delegate void OnProviderSelectedEventHandler(object sender, EventArgs e);

        // Declare the event.
        public event OnProviderSelectedEventHandler OnProviderSelectedEvent;

        // Wrap the event in a protected virtual method
        // to enable derived classes to raise the event.
        protected virtual void RaiseOnProviderSelectedEvent()
        {
            // Raise the event by using the () operator.
            if (OnProviderSelectedEvent != null)
                OnProviderSelectedEvent(this, new EventArgs());
        }

        public delegate void OnMemberSelectedEventHandler(object sender, EventArgs e);

        // Declare the event.
        public event OnMemberSelectedEventHandler OnMemberSelectedEvent;

        // Wrap the event in a protected virtual method
        // to enable derived classes to raise the event.
        protected virtual void RaiseOnMemberSelectedEvent()
        {
            // Raise the event by using the () operator.
            if (OnMemberSelectedEvent != null)
                OnMemberSelectedEvent(this, new EventArgs());
        }

        // Declare the delegate (if using non-generic pattern).
        public delegate void OnBranchSelectedEventHandler(object sender, EventArgs e);

        // Declare the event.
        public event OnBranchSelectedEventHandler OnBranchSelectedEvent;

        // Wrap the event in a protected virtual method
        // to enable derived classes to raise the event.
        protected virtual void RaiseOnBranchSelectedEvent()
        {
            // Raise the event by using the () operator.
            if (OnBranchSelectedEvent != null)
                OnBranchSelectedEvent(this, new EventArgs());
        }



        // Declare the delegate (if using non-generic pattern).
        public delegate void OnClearEntryEventHandler(object sender, EventArgs e);

        // Declare the event.
        public event OnClearEntryEventHandler OnClearEntryEvent;

        // Wrap the event in a protected virtual method
        // to enable derived classes to raise the event.
        protected virtual void RaiseOnClearEntryEvent()
        {
            // Raise the event by using the () operator.
            if (OnClearEntryEvent != null)
                OnClearEntryEvent(this, new EventArgs());
        }
        private bool _SalesIsCash = true;

        #endregion




        
        Customer customer;
        Personnel personnel;
        Contact contact;
        Branch branch;
        Member member;
        Provider provider;
        XPCollection APNonTradeList = null;

        private AccountsPayableConfig apConfig;
        private ContactInfo ContactAddress;

        private AccountsPayableNonTrade currentAPNTrade;
        public DateTime DueDate { get; set; }
        public string ReferenceDoc { get; set; }


        public VoucherHeader APVoucherHeader
        {
            get;set;
        }
        //private bool _SalesIsCash = true;
        public bool SalesIsCash
        {
            get
            {
                return _SalesIsCash;
            }
            set
            {
                _SalesIsCash = value;
            }
        }
        // public Personnel personnel { get; set; }

        // public Contact Contact;
        public int ContactId { get; set; }
        public int TransactionId { get; set; }
        public Decimal TotalPrice { get; set; }
        public Decimal TotalCost { get; set; }
        public Int32 DocumentId { get; set; }
        public String DocCode { get; set; }

        public Customer Customer
        {
            get { return customer; }
            set
            {
                customer = value;
            }
        }

        public Client Client
        {
            get;
            set;
        }

        public int? ClientId
        {
            get;
            set;
        }

        public SubsidiaryAccount SubsidiaryAccount
        {
            get;
            set;
        }

        public int? SubsidiaryAccountId
        {
            get;
            set;

        }


        private int _CustomerId;
        public int CustomerId
        {
            get { return _CustomerId; }
            set
            {
                _CustomerId = value;
            }
        }


        public Branch Branch
        {
            get { return branch; }
            set
            {
                branch = value;
            }
        }


        public Contact Contact
        {
            get { return contact; }
            set
            {
                contact = value;
            }
        }


        public Member Member
        {
            get { return member; }
            set
            {
                member = value;
            }
        }

        public Personnel Personnel
        {
            get { return personnel; }
            set
            {
                personnel = value;
            }
        }

        public Provider Provider
        {
            get { return provider; }
            set
            {
                provider = value;
            }
        }


        public xctlAPNonTradeEntry()
        {
            InitializeComponent();
            this.layoutControlAPNTEntry.SetLayoutControlDefaultOptions();

        }
        private void lookUpEdit1_EditValueChanged(object sender, EventArgs e)
        {
            var lok = sender as SearchLookUpEdit;
            if (lok.EditValue != null)
            {
                Contact = null;
                Contact = new Contact();
                ContactId = Convert.ToInt32(lok.EditValue);

                Contact = Contact.Load(Convert.ToInt32(lok.EditValue));
                if (Contact.ContactInfoId != null)
                {
                    ContactAddress = new ContactInfo();
                    ContactAddress = ContactAddress.Load(Convert.ToInt32(Contact.ContactInfoId));
                    if (ContactAddress != null)
                    {
                        textEditAddress.Text = ContactAddress.Address1 + ContactAddress.Address2;
                    }
                }
                lookUpEditAPAccountId.Enabled = true;
                RaiseOnContactSelectedEvent();
            }
        }


        public bool IsValid()
        {
            if (textEditReferenceDoc.Text == string.Empty)
            {
                return false;
            }
            if (lookUpEditAPAccountId.EditValue == null)
            {
                return false;
            }
            if (textEditAmount.EditValue == null)
            {
                return false;
            }
            if (dateEditTransactionDate.EditValue == null)
            {
                return false;
            }
            return true;
        }
               
        public void ClearEntries()
        {
            textEditReferenceDoc.EditValue = null;

            lookUpEditAPAccountId.EditValue = null;

            textEditAmount.EditValue = 0;

            dateEditTransactionDate.EditValue = DateTime.Now;
            textEditParticulars.EditValue = null;
            this.Member = null;
            this.Branch = null;
            this.Personnel = null;
            this.Contact = null;
            this.Provider = null;
            this.Customer = null;
            this.Client = null;
            this.SubsidiaryAccount = null;
        }

        public void SaveAPNNonTradeEntry(APParameter app = null, bool isNotify = true, bool IsEdit = false)
        {
            try
            {

                if (app == null)
                {
                    app = new APParameter();
                    //        if (lookUpEditProvider.EditValue != null)
                    //           app.ProviderId = Convert.ToInt32(lookUpEditProvider.EditValue);

                    if (this.Provider != null)
                        app.ProviderId = Provider.ProviderId;
                    if (this.Customer != null)
                        app.CustomerId = this.Customer.CustomerId;
                    if (this.Contact != null)
                        app.ContactId = this.Contact.ContactId;
                    if (this.Personnel != null)
                        app.PersonnelId = this.Personnel.PersonnelId;
                    if (this.Member != null)
                        app.MemberId = this.Member.MemberId;
                    if (this.Branch != null)
                        app.BranchId = this.Branch.BranchId;

                    app.TransactionDate = Convert.ToDateTime(dateEditTransactionDate.EditValue);
                    app.TotalAmount = Convert.ToDouble(textEditAmount.EditValue);
                    app.Particulars = textEditParticulars.Text;
                    app.DueDate = Convert.ToDateTime(dateEditDueDate.EditValue);
                    if (textEditReferenceDoc.EditValue != null)
                        app.ReferenceDoc = textEditReferenceDoc.EditValue.ToString();
                    app.APAccountId = Convert.ToInt32(lookUpEditAPAccountId.EditValue);
                    app.APConfig = apConfig;
                    app.SessionUser = Tag as Personnel;
                    //app.Provider = Provider;
                    // apConfig = 
                }


                XPCollection apNonTrades = null;
                if (AccountsPayableNonTrade.IsExist((int)app.ProviderId, app.ReferenceDoc, out apNonTrades))
                {
                    if (!IsEdit)
                    {
                        if (isNotify)
                        {
                            string msg = "";
                            foreach (AccountsPayableNonTrade ap in apNonTrades)
                            {
                                var provider = Provider.GetByProviderId((int)ap.ProviderId);
                                var docNo = DocumentLog.GetByDocumentId((int)ap.DocumentId);
                                msg += "Ref: " + ap.Reference.Trim();
                                msg += ", Amount: " + string.Format("{0:n2}", ap.Amount);
                                msg += " Supplier: " + provider.ProviderName.ToString().Trim();
                                msg += " TransDate: " + ap.TransactionDate.ToShortDateString() + "\n";

                            }

                            // System.Windows.Forms.MessageBox.Show("Duplicate entry exist. Saving ABORTED", "Duplicate Detected", System.Windows.Forms.MessageBoxButtons.OK);
                            var dialogResult = System.Windows.Forms.MessageBox.Show(msg + "\n ABORT transaction?", "Duplicate Detected", System.Windows.Forms.MessageBoxButtons.YesNo);
                            if (dialogResult == System.Windows.Forms.DialogResult.Yes)
                                return;

                        }
                    }
                }

                {
                    xctlVoucherHeader ctlVoucherHeader1 = new xctlVoucherHeader();
                    VoucherHeader voucherHeader = null;
                    ctlVoucherHeader1.DocCode = "APV";
                    if (app.ProviderId > 0)
                    {
                        ctlVoucherHeader1.ProviderId = app.ProviderId;

                        var entity = Provider.GetByProviderId((int)app.ProviderId);
                        ctlVoucherHeader1.Name = entity.ProviderName;
                    }
                    if (app.CustomerId != null)
                    {
                        ctlVoucherHeader1.CustomerId = app.CustomerId;

                        var entity = Customer.GetByCustomerId(Convert.ToInt32(app.CustomerId));
                        ctlVoucherHeader1.Name = entity.CustomerName;
                    }
                    if (app.ContactId != null)
                    {
                        ctlVoucherHeader1.ContactId = app.ContactId;

                        var entity = Contact.GetByContactId(Convert.ToInt32(app.ContactId));
                        ctlVoucherHeader1.Name = entity.ContactName;
                    }
                    if (app.PersonnelId != null)
                    {
                        ctlVoucherHeader1.PersonnelId = app.PersonnelId;

                        var entity = Personnel.GetByPersonnelId(Convert.ToInt32(app.PersonnelId));
                        ctlVoucherHeader1.Name = entity.PersonName;
                    }
                    if (app.MemberId != null)
                    {
                        ctlVoucherHeader1.MemberId = app.MemberId;

                        var entity = Member.GetByMemberId(Convert.ToInt32(app.MemberId));
                        ctlVoucherHeader1.Name = entity.MemberName;
                    }

                    if (app.BranchId != null)
                    {
                        ctlVoucherHeader1.BranchId = app.BranchId;

                        var entity = Branch.GetByBranchId(Convert.ToInt32(app.BranchId));
                        ctlVoucherHeader1.Name = entity.BranchName;
                    }

                    ctlVoucherHeader1.TransactionDate = app.TransactionDate;
                    ctlVoucherHeader1.TotalAmount = app.TotalAmount;
                    ctlVoucherHeader1.Tag = app.SessionUser;
                    ctlVoucherHeader1.Particulars = app.Particulars;
                    ctlVoucherHeader1.DocReference = app.ReferenceDoc;

                    AccountsPayableNonTrade APNonTrade = null;
                    AccountsPayableNonTradeLedger APNonTradeLedger = null;

                    if (app.DocumentId != null)
                    {
                        ctlVoucherHeader1.VoucherHeader = VoucherHeader.GetByDocumentId((int)app.DocumentId);
                        if (ctlVoucherHeader1.VoucherHeader != null)
                        {
                            DocumentLog docLog = DocumentLog.GetByDocumentId((int)app.DocumentId);
                            ctlVoucherHeader1.VoucherHeader = ctlVoucherHeader1.Save(VoucherHeader.GetByDocumentId((int)app.DocumentId), "Edit " + docLog.BranchDocNo, isValidated: true, transactionId: app.RRTransactionId);
                            APNonTrade = AccountsPayableNonTrade.GetByDocumentId((int)app.DocumentId);
                            if (APNonTrade == null)
                            {
                                voucherHeader = ctlVoucherHeader1.Save("A/P NonTrade Entry", true, app.RRTransactionId);
                                APNonTrade = new AccountsPayableNonTrade();
                                APNonTrade.DocumentId = voucherHeader.DocumentId;
                            }
                            voucherHeader = ctlVoucherHeader1.VoucherHeader;
                        }
                        else
                        {
                            voucherHeader = ctlVoucherHeader1.Save("A/P NonTrade Entry", true, app.RRTransactionId);
                            APNonTrade = new AccountsPayableNonTrade();
                            APNonTrade.DocumentId = voucherHeader.DocumentId;
                        }
                    }
                    else
                    {
                        voucherHeader = ctlVoucherHeader1.Save("A/P NonTrade Entry", true, app.RRTransactionId);
                        APNonTrade = new AccountsPayableNonTrade();
                        APNonTrade.DocumentId = voucherHeader.DocumentId;
                    }

                    //  if (apConfig != null)
                    //     APNonTrade.AccountsPayableConfigId = apConfig.AccountsPayableConfigId;
                    APNonTrade.TransactionDate = voucherHeader.TransactionDate;

                    if (voucherHeader.ProviderId != null)
                        APNonTrade.ProviderId = voucherHeader.ProviderId;
                    if (voucherHeader.CustomerId != null)
                        APNonTrade.CustomerId = voucherHeader.CustomerId;
                    if (voucherHeader.PersonnelId != null)
                        APNonTrade.PersonnelId = voucherHeader.PersonnelId;
                    if (voucherHeader.ContactId != null)
                        APNonTrade.ContactId = voucherHeader.ContactId;
                    if (voucherHeader.MemberId != null)
                        APNonTrade.MemberId = voucherHeader.MemberId;
                    if (voucherHeader.BranchId != null)
                        APNonTrade.BranchId = voucherHeader.BranchId;

                    APNonTrade.IsCancelled = false;
                    APNonTrade.AccountsPayableConfigId = Convert.ToInt32(app.APConfig.AccountsPayableConfigId);
                    APNonTrade.AccountId = Convert.ToInt32(app.APConfig.DebitAccountId);
                    APNonTrade.Amount = Convert.ToDecimal(app.TotalAmount);
                    APNonTrade.Balance = APNonTrade.Amount;
                    APNonTrade.DueDate = app.DueDate;

                    if (app.ReferenceDoc != null)
                    {
                        APNonTrade.Reference = app.ReferenceDoc;
                    }
                    APNonTrade.HostBranchId = Enterprise.Controls.Globals.DefaultBranch.BranchId;
                    APNonTrade.Save();

                    if (app.DocumentId != null)
                    {
                        APNonTradeLedger = AccountsPayableNonTradeLedger.GetByDocumentId((int)app.DocumentId);
                        if (APNonTradeLedger == null)
                        {
                            APNonTradeLedger = new AccountsPayableNonTradeLedger();
                            APNonTradeLedger.AccountsPayableNonTradeId = APNonTrade.AccountsPayableNonTradeId;
                            APNonTradeLedger.DocumentId = APNonTrade.DocumentId;
                        }
                    }
                    else
                    {
                        APNonTradeLedger = new AccountsPayableNonTradeLedger();
                        APNonTradeLedger.AccountsPayableNonTradeId = APNonTrade.AccountsPayableNonTradeId;
                        APNonTradeLedger.DocumentId = APNonTrade.DocumentId;
                    }


                    if (voucherHeader.ProviderId != null)
                        APNonTradeLedger.ProviderId = voucherHeader.ProviderId;
                    if (voucherHeader.CustomerId != null)
                        APNonTradeLedger.CustomerId = voucherHeader.CustomerId;
                    if (voucherHeader.ContactId != null)
                        APNonTradeLedger.ContactId = voucherHeader.ContactId;
                    if (voucherHeader.PersonnelId != null)
                        APNonTradeLedger.PersonnelId = voucherHeader.PersonnelId;
                    if (voucherHeader.MemberId != null)
                        APNonTradeLedger.MemberId = voucherHeader.MemberId;
                    if (voucherHeader.BranchId != null)
                        APNonTradeLedger.BranchId = voucherHeader.BranchId;

                    APNonTradeLedger.TransactionDate = voucherHeader.TransactionDate;
                    APNonTradeLedger.AccountId = APNonTrade.AccountId;
                    APNonTradeLedger.VoucherId = voucherHeader.VoucherId;
                    APNonTradeLedger.Credit = Convert.ToDecimal(app.TotalAmount);
                    APNonTradeLedger.AccountId = app.APAccountId;
                    if (app.ReferenceDoc != null)
                        APNonTradeLedger.ReferenceDoc = APNonTrade.Reference.Trim();
                    if (app.Particulars != null)
                        APNonTradeLedger.Remarks = app.Particulars;
                    APNonTradeLedger.Save();

                    if (app.DocumentId != null)
                    {
                        var voucherDetails = VoucherDetail.GetByVoucherId(voucherHeader.VoucherId);
                        foreach (VoucherDetail vDetail in voucherDetails)
                        {
                            if (vDetail.Debit > 0)
                            {
                                vDetail.VoucherId = voucherHeader.VoucherId;
                                vDetail.TransactionDate = voucherHeader.TransactionDate;
                                vDetail.IsCancelled = false;
                                vDetail.Debit = Convert.ToDecimal(APNonTrade.Amount);
                                vDetail.Credit = 0;
                                vDetail.AccountId = app.APConfig.DebitAccountId;
                                vDetail.Save();
                            }
                            if (vDetail.Credit > 0)
                            {
                                vDetail.Debit = 0;
                                if (voucherHeader.ProviderId != null)
                                    vDetail.ProviderId = voucherHeader.ProviderId;
                                if (voucherHeader.CustomerId != null)
                                    vDetail.CustomerId = voucherHeader.CustomerId;
                                if (voucherHeader.ContactId != null)
                                    vDetail.ContactId = voucherHeader.ContactId;
                                if (voucherHeader.PersonnelId != null)
                                    vDetail.PersonnelId = voucherHeader.PersonnelId;
                                if (voucherHeader.MemberId != null)
                                    vDetail.MemberId = voucherHeader.MemberId;
                                if (voucherHeader.BranchId != null)
                                    vDetail.BranchId = voucherHeader.BranchId;
                                vDetail.Credit = Convert.ToDecimal(APNonTrade.Amount);
                                vDetail.AccountId = app.APConfig.CreditAccountId;
                                vDetail.AccountsPayableConfigId = app.APConfig.AccountsPayableConfigId;
                                vDetail.AccountsPayableNonTradeId = APNonTrade.AccountsPayableNonTradeId;
                                vDetail.Save();
                                Enterprise.Controls.xctlAccountDetails.UpdateOtherLedgers(ref voucherHeader, vDetail, app.ReferenceDoc, app.Particulars);
                            }
                        }

                    }
                    else
                    {
                        var voucherDetail = new VoucherDetail();
                        voucherDetail.VoucherId = voucherHeader.VoucherId;
                        voucherDetail.AccountId = app.APConfig.DebitAccountId;
                        voucherDetail.Debit = Convert.ToDecimal(app.TotalAmount);
                        //voucherDetail.ProviderId = APNonTrade.ProviderId;
                        voucherDetail.TransactionDate = voucherHeader.TransactionDate;
                        voucherDetail.Save();

                        voucherDetail = null;

                        voucherDetail = new VoucherDetail();
                        voucherDetail.VoucherId = voucherHeader.VoucherId;
                        voucherDetail.AccountId = app.APConfig.CreditAccountId;
                        voucherDetail.Credit = Convert.ToDecimal(app.TotalAmount);
                        if (voucherHeader.ProviderId != null)
                            voucherDetail.ProviderId = voucherHeader.ProviderId;
                        if (voucherHeader.CustomerId != null)
                            voucherDetail.CustomerId = voucherHeader.CustomerId;
                        if (voucherHeader.ContactId != null)
                            voucherDetail.ContactId = voucherHeader.ContactId;
                        if (voucherHeader.PersonnelId != null)
                            voucherDetail.PersonnelId = voucherHeader.PersonnelId;
                        if (voucherHeader.MemberId != null)
                            voucherDetail.MemberId = voucherHeader.MemberId;
                        if (voucherHeader.BranchId != null)
                            voucherDetail.BranchId = voucherHeader.BranchId;
                        voucherDetail.TransactionDate = voucherHeader.TransactionDate;
                        voucherDetail.AccountsPayableNonTradeId = APNonTrade.AccountsPayableNonTradeId;
                        voucherDetail.AccountsPayableConfigId = app.APConfig.AccountsPayableConfigId;
                        voucherDetail.Save();
                        Enterprise.Controls.xctlAccountDetails.UpdateProviderLedger(ref voucherHeader, voucherDetail, app.ReferenceDoc, app.Particulars);

                    }


                }

            }
            catch (Exception err)
            {
                Enterprise.Controls.Globals.LogError(err);
                MessageBox.Show(err.Message);
            }
        }


        public void SaveAPNonTradeEntryX()
        {

            var APConfig = new AccountsPayableConfig();
            APConfig = APConfig.Load(Convert.ToInt32(lookUpEditAPAccountId.EditValue));
            var sessionUser = Tag as Personnel;
            var ctlVoucherHeader = new xctlVoucherHeader();
            ctlVoucherHeader.DocCode = "APV";
            ctlVoucherHeader.VoucherHeaderName = Contact.ContactName;
            ctlVoucherHeader.ContactId = Convert.ToInt32(lookUpEditContact.EditValue);
            ctlVoucherHeader.TransactionDate = Convert.ToDateTime(dateEditTransactionDate.EditValue);
            ctlVoucherHeader.TotalAmount = Convert.ToDouble(textEditAmount.EditValue);
            ctlVoucherHeader.Tag = sessionUser;
            ctlVoucherHeader.Particulars = textEditParticulars.Text;

            var voucherHeader = ctlVoucherHeader.Save("A/P Non Trade Entry", true);
            var APTrade = new AccountsPayableNonTrade();
            APTrade.TransactionDate = voucherHeader.TransactionDate;
            APTrade.ContactId = voucherHeader.ContactId;
            APTrade.DocumentId = voucherHeader.DocumentId;
            APTrade.IsCancelled = false;
            APTrade.AmountPaid = 0;
            APTrade.AccountId = APConfig.DebitAccountId;
            APTrade.Amount = Convert.ToDecimal(textEditAmount.EditValue);
            APTrade.Balance = APTrade.Amount;
            APTrade.DueDate = Convert.ToDateTime(dateEditDueDate.EditValue);
            APTrade.Reference = textEditReferenceDoc.EditValue.ToString();
            APTrade.HostBranchId = Enterprise.Controls.Globals.DefaultBranch.BranchId;
            APTrade.Save();

            var APTradeLedger = new AccountsPayableNonTradeLedger();
            APTradeLedger.TransactionDate = voucherHeader.TransactionDate;
            APTradeLedger.AccountId = APTrade.AccountId;
            APTradeLedger.AccountsPayableNonTradeId = APTrade.AccountsPayableNonTradeId;
            APTradeLedger.Credit = Convert.ToDecimal(textEditAmount.EditValue);
            APTradeLedger.AccountId = Convert.ToInt32(lookUpEditAPAccountId.EditValue);
            APTradeLedger.ReferenceDoc = APTrade.Reference;

            APTradeLedger.Remarks = textEditParticulars.Text;

            APTradeLedger.Save();

            var voucherDetail = new VoucherDetail();
            voucherDetail.VoucherId = voucherHeader.VoucherId;
            voucherDetail.AccountId = APConfig.DebitAccountId;
            voucherDetail.Debit = Convert.ToDecimal(APTrade.Amount);
            voucherDetail.ContactId = APTrade.ContactId;
            voucherDetail.TransactionDate = voucherHeader.TransactionDate;
            voucherDetail.Save();
            voucherDetail = null;
            voucherDetail = new VoucherDetail();
            voucherDetail.VoucherId = voucherHeader.VoucherId;
            voucherDetail.AccountId = APConfig.CreditAccountId;
            voucherDetail.Credit = Convert.ToDecimal(APTrade.Amount);
            voucherDetail.ContactId = APTrade.ContactId;
            voucherDetail.TransactionDate = voucherHeader.TransactionDate;
            voucherDetail.Save();
        }

        public void SaveAPNonTradeEntry2(APParameter app)
        {
            var ctlVoucherHeader = new xctlVoucherHeader();

            ctlVoucherHeader.DocCode = "APV";
            ctlVoucherHeader.ContactId = app.ContactId;
            var contact = new Contact();
            contact = Contact.GetByContactId(Convert.ToInt32(app.ContactId));
            ctlVoucherHeader.Name = contact.ContactName;
            ctlVoucherHeader.TransactionDate = app.TransactionDate;
            ctlVoucherHeader.TotalAmount = app.TotalAmount;
            ctlVoucherHeader.Tag = app.SessionUser;
            ctlVoucherHeader.Particulars = app.Particulars;

            var voucherHeader = ctlVoucherHeader.Save("A/P Entry", true);
            var APTrade = new AccountsPayableNonTrade();

            APTrade.TransactionDate = voucherHeader.TransactionDate;
            APTrade.ContactId = voucherHeader.ContactId;
            APTrade.DocumentId = voucherHeader.DocumentId;
            APTrade.IsCancelled = false;
            APTrade.AccountId = Convert.ToInt32(app.DebitAccountId);
            APTrade.Amount = Convert.ToDecimal(app.TotalAmount);
            APTrade.Balance = APTrade.Amount;
            APTrade.DueDate = app.DueDate;
            if (app.ReferenceDoc != null)
            {
                APTrade.Reference = app.ReferenceDoc;
            }
            APTrade.Save();

            var APTradeLedger = new AccountsPayableNonTradeLedger();
            APTradeLedger.TransactionDate = voucherHeader.TransactionDate;
            APTradeLedger.AccountId = APTrade.AccountId;
            APTradeLedger.AccountsPayableNonTradeId = APTrade.AccountsPayableNonTradeId;
            APTradeLedger.Credit = Convert.ToDecimal(app.TotalAmount);
            //  APTradeLedger.AccountId = app.APAccountId;
            if (app.ReferenceDoc != null)
                APTradeLedger.ReferenceDoc = APTrade.Reference.Trim();
            if (app.Particulars != null)
                APTradeLedger.Remarks = app.Particulars;
            APTradeLedger.Save();


            var voucherDetail = new VoucherDetail();
            voucherDetail.VoucherId = voucherHeader.VoucherId;
            voucherDetail.AccountId = app.DebitAccountId;
            voucherDetail.Debit = Convert.ToDecimal(app.TotalAmount);
            voucherDetail.ContactId = APTrade.ContactId;
            voucherDetail.TransactionDate = voucherHeader.TransactionDate;
            voucherDetail.Save();

            voucherDetail = null;

            voucherDetail = new VoucherDetail();
            voucherDetail.VoucherId = voucherHeader.VoucherId;
            voucherDetail.AccountId = app.CreditAccountId;
            voucherDetail.Credit = Convert.ToDecimal(app.TotalAmount);
            voucherDetail.ContactId = APTrade.ContactId;
            voucherDetail.TransactionDate = voucherHeader.TransactionDate;
            voucherDetail.AccountsPayableNonTradeId = APTrade.AccountsPayableNonTradeId;
            voucherDetail.Save();

            var lastEntry = new ContactLedger();
            //if (contact.LastContactLedgerId != null)
            //{
            //    lastEntry = lastEntry.Load(Convert.ToInt32(contact.LastContactLedgerId));
            //}

            ContactSubsidiaryAccount ContactSubAccount = ContactSubsidiaryAccount.GetByContactIdAndAccountId(contact.ContactId, APTrade.AccountId);
            if (ContactSubAccount.ContactLedgerId > 0)
            {
                lastEntry = lastEntry.Load(Convert.ToInt32(ContactSubAccount.ContactLedgerId));
            }
            else
            {
                if (contact.LastContactLedgerId > 0)
                {
                    lastEntry = lastEntry.Load(Convert.ToInt32(contact.LastContactLedgerId));
                }
            }

            var ContactLedger = new ContactLedger();
            ContactLedger.ContactId = app.ContactId;
            ContactLedger.TransactionDate = voucherHeader.TransactionDate;
            ContactLedger.DocumentId = voucherHeader.DocumentId;
            ContactLedger.DocReference = APTrade.Reference;
            if (app.Particulars != null)
                ContactLedger.Remarks += app.Particulars;

            if (lastEntry != null)
            {
                ContactLedger.PreviousBalance = lastEntry.CurrentBalance;
            }
            ContactLedger.Credit = APTrade.Amount;
            ContactLedger.CurrentBalance = ContactLedger.PreviousBalance + ContactLedger.Credit;
            ContactLedger.Posted = DateTime.Now;
            ContactLedger.PostedBy = app.SessionUser.PersonnelId;
            if (lastEntry != null)
            {
                ContactLedger.LastContactLedgerId = lastEntry.LastContactLedgerId;
            }
            ContactLedger.Save();
            if (ContactLedger.ContactLedgerId > 0)
                contact.LastContactLedgerId = ContactLedger.ContactLedgerId;
            contact.Save();

            ContactSubAccount.ContactLedgerId = ContactLedger.ContactLedgerId;
            ContactSubAccount.Save();

            ContactSubAccount = null;
        }


        public void SaveAPNonTradeEntry(APParameter app = null, bool isNotify = true, bool IsEdit = false)
        {
            try
            {
                if (app == null)
                {
                    app = new APParameter();
                  //  if (lookUpEditProvider.EditValue != null)
                 //       app.ProviderId = Convert.ToInt32(lookUpEditProvider.EditValue);
                    if (this.Provider != null)
                        app.ProviderId = Provider.ProviderId;
                    if (this.Customer != null)
                        app.CustomerId = this.Customer.CustomerId;
                    if (this.SubsidiaryAccount != null)
                        app.SubsidiaryAccountId = this.SubsidiaryAccount.SubsidiaryAccountId;
                    if (this.Contact != null)
                        app.ContactId = this.Contact.ContactId;
                    if (this.Personnel != null)
                        app.PersonnelId = this.Personnel.PersonnelId;
                    if (this.Member != null)
                        app.MemberId = this.Member.MemberId;
                    if (this.Branch != null)
                        app.BranchId = this.Branch.BranchId;
                    if (this.Client != null)
                        app.ClientId = this.Client.ClientId;

                    app.TransactionDate = Convert.ToDateTime(dateEditTransactionDate.EditValue);
                    app.TotalAmount = Convert.ToDouble(textEditAmount.EditValue);
                    app.Particulars = textEditParticulars.Text;
                    app.DueDate = Convert.ToDateTime(dateEditDueDate.EditValue);
                    if (textEditReferenceDoc.EditValue != null)
                        app.ReferenceDoc = textEditReferenceDoc.EditValue.ToString();
                    app.APAccountId = Convert.ToInt32(lookUpEditAPAccountId.EditValue);
                    app.APConfig = apConfig;
                    app.SessionUser = Enterprise.Controls.Globals.LoggedPersonnel;

                    //app.Provider = Provider;
                    // apConfig = 
                }


                XPCollection apNonTrades = null;
                if (AccountsPayableNonTrade.IsExist((int)app.ProviderId, app.ReferenceDoc, out apNonTrades))
                {
                    if (!IsEdit)
                    {
                        if (isNotify)
                        {
                            string msg = "";
                            foreach (AccountsPayableNonTrade ap in apNonTrades)
                            {
                                var provider = Provider.GetByProviderId((int)ap.ProviderId);
                                var docNo = DocumentLog.GetByDocumentId((int)ap.DocumentId);
                                msg += "Ref: " + ap.Reference.Trim();
                                msg += ", Amount: " + string.Format("{0:n2}", ap.Amount);
                                msg += " Supplier: " + provider.ProviderName.ToString().Trim();
                                msg += " TransDate: " + ap.TransactionDate.ToShortDateString() + "\n";

                            }

                            // System.Windows.Forms.MessageBox.Show("Duplicate entry exist. Saving ABORTED", "Duplicate Detected", System.Windows.Forms.MessageBoxButtons.OK);
                            var dialogResult = System.Windows.Forms.MessageBox.Show(msg + "\n ABORT transaction?", "Duplicate Detected", System.Windows.Forms.MessageBoxButtons.YesNo);
                            if (dialogResult == System.Windows.Forms.DialogResult.Yes)
                                return;

                        }
                    }
                }

                {
                    xctlVoucherHeader ctlVoucherHeader1 = new xctlVoucherHeader();
                    VoucherHeader voucherHeader = null;
                    ctlVoucherHeader1.DocCode = "APV";
                    if (app.ProviderId > 0)
                    {
                        ctlVoucherHeader1.ProviderId = app.ProviderId;

                        var entity = Provider.GetByProviderId((int)app.ProviderId);
                        ctlVoucherHeader1.Name = entity.ProviderName;
                    }
                    if (app.CustomerId != null)
                    {
                        ctlVoucherHeader1.CustomerId = app.CustomerId;

                        var entity = Customer.GetByCustomerId(Convert.ToInt32(app.CustomerId));
                        ctlVoucherHeader1.Name = entity.CustomerName;
                    }
                  if (app.ClientId != null)
                    {
                        ctlVoucherHeader1.ClientId = app.ClientId;

                        var entity = Client.GetByClientId(Convert.ToInt32(app.ClientId));
                        ctlVoucherHeader1.Name = entity.ClientName;
                    }
                    if (app.ContactId != null)
                    {
                        ctlVoucherHeader1.ContactId = app.ContactId;

                        var entity = Contact.GetByContactId(Convert.ToInt32(app.ContactId));
                        ctlVoucherHeader1.Name = entity.ContactName;
                    }
                    if (app.PersonnelId != null)
                    {
                        ctlVoucherHeader1.PersonnelId = app.PersonnelId;

                        var entity = Personnel.GetByPersonnelId(Convert.ToInt32(app.PersonnelId));
                        ctlVoucherHeader1.Name = entity.PersonName;
                    }
                    if (app.MemberId != null)
                    {
                        ctlVoucherHeader1.MemberId = app.MemberId;

                        var entity = Member.GetByMemberId(Convert.ToInt32(app.MemberId));
                        ctlVoucherHeader1.Name = entity.MemberName;
                    }

                    if (app.BranchId != null)
                    {
                        ctlVoucherHeader1.BranchId = app.BranchId;

                        var entity = Branch.GetByBranchId(Convert.ToInt32(app.BranchId));
                        ctlVoucherHeader1.Name = entity.BranchName;
                    }

                    if (app.SubsidiaryAccountId != null)
                    {
                        ctlVoucherHeader1.SubsidiaryAccountId = app.SubsidiaryAccountId;

                        var entity = SubsidiaryAccount.GetBySubsidiaryAccountId(Convert.ToInt32(app.SubsidiaryAccountId));
                        ctlVoucherHeader1.Name = entity.AccountName;
                    }

                    ctlVoucherHeader1.TransactionDate = app.TransactionDate;
                    ctlVoucherHeader1.TotalAmount = app.TotalAmount;
                    ctlVoucherHeader1.Tag = app.SessionUser;
                    ctlVoucherHeader1.Particulars = app.Particulars;
                    ctlVoucherHeader1.DocReference = app.ReferenceDoc;

                    AccountsPayableNonTrade APNonTrade = null;
                    AccountsPayableNonTradeLedger APNonTradeLedger = null;

                    if (app.DocumentId != null)
                    {
                        ctlVoucherHeader1.VoucherHeader = VoucherHeader.GetByDocumentId((int)app.DocumentId);
                        if (ctlVoucherHeader1.VoucherHeader != null)
                        {
                            DocumentLog docLog = DocumentLog.GetByDocumentId((int)app.DocumentId);
                            ctlVoucherHeader1.VoucherHeader = ctlVoucherHeader1.Save(VoucherHeader.GetByDocumentId((int)app.DocumentId), "Edit " + docLog.BranchDocNo, isValidated: true, transactionId: app.RRTransactionId);
                            APNonTrade = AccountsPayableNonTrade.GetByDocumentId((int)app.DocumentId);
                            if (APNonTrade == null)
                            {
                                voucherHeader = ctlVoucherHeader1.Save("A/P Entry", true, app.RRTransactionId);
                                APNonTrade = new AccountsPayableNonTrade();
                                APNonTrade.DocumentId = voucherHeader.DocumentId;
                            }
                            voucherHeader = ctlVoucherHeader1.VoucherHeader;
                            APVoucherHeader = voucherHeader;
                        }
                        else
                        {
                            voucherHeader = ctlVoucherHeader1.Save("A/P Entry", true, app.RRTransactionId);
                            APNonTrade = new AccountsPayableNonTrade();
                            APNonTrade.DocumentId = voucherHeader.DocumentId;
                            APVoucherHeader = voucherHeader;
                        }
                    }
                    else
                    {
                        voucherHeader = ctlVoucherHeader1.Save("A/P Entry", true, app.RRTransactionId);
                        APNonTrade = new AccountsPayableNonTrade();
                        APNonTrade.DocumentId = voucherHeader.DocumentId;
                        APVoucherHeader = voucherHeader;

                    }

                    //  if (apConfig != null)
                    //     APNonTrade.AccountsPayableConfigId = apConfig.AccountsPayableConfigId;

                    APNonTrade.TransactionDate = voucherHeader.TransactionDate;

                    if (voucherHeader.ProviderId != null)
                        APNonTrade.ProviderId = voucherHeader.ProviderId;
                    if (voucherHeader.CustomerId != null)
                        APNonTrade.CustomerId = voucherHeader.CustomerId;
                    if (voucherHeader.SubsidiaryAccountId != null)
                        APNonTrade.SubsidiaryAccountId = voucherHeader.SubsidiaryAccountId;
                    if (voucherHeader.ClientId != null)
                        APNonTrade.ClientId = voucherHeader.ClientId;
                    if (voucherHeader.PersonnelId != null)
                        APNonTrade.PersonnelId = voucherHeader.PersonnelId;
                    if (voucherHeader.ContactId != null)
                        APNonTrade.ContactId = voucherHeader.ContactId;
                    if (voucherHeader.MemberId != null)
                        APNonTrade.MemberId = voucherHeader.MemberId;
                    if (voucherHeader.BranchId != null)
                        APNonTrade.BranchId = voucherHeader.BranchId;

                    APNonTrade.IsCancelled = false;
                    APNonTrade.AccountsPayableConfigId = Convert.ToInt32(app.APConfig.AccountsPayableConfigId);
                    APNonTrade.AccountId = Convert.ToInt32(app.APConfig.DebitAccountId);
                    APNonTrade.Amount = Convert.ToDecimal(app.TotalAmount);
                    APNonTrade.Balance = APNonTrade.Amount;
                    APNonTrade.DueDate = app.DueDate;

                    if (app.ReferenceDoc != null)
                    {
                        APNonTrade.Reference = app.ReferenceDoc;
                    }
                    APNonTrade.HostBranchId = Enterprise.Controls.Globals.DefaultBranch.BranchId;
                    APNonTrade.Save();

                    if (app.DocumentId != null)
                    {
                        APNonTradeLedger = AccountsPayableNonTradeLedger.GetByDocumentId((int)app.DocumentId);
                        if (APNonTradeLedger == null)
                        {
                            APNonTradeLedger = new AccountsPayableNonTradeLedger();
                            APNonTradeLedger.AccountsPayableNonTradeId = APNonTrade.AccountsPayableNonTradeId;
                            APNonTradeLedger.DocumentId = APNonTrade.DocumentId;
                        }
                    }
                    else
                    {
                        APNonTradeLedger = new AccountsPayableNonTradeLedger();
                        APNonTradeLedger.AccountsPayableNonTradeId = APNonTrade.AccountsPayableNonTradeId;
                        APNonTradeLedger.DocumentId = APNonTrade.DocumentId;
                    }

                    if (voucherHeader.ProviderId != null)
                        APNonTradeLedger.ProviderId = voucherHeader.ProviderId;
                    if (voucherHeader.CustomerId != null)
                        APNonTradeLedger.CustomerId = voucherHeader.CustomerId;
                    if (voucherHeader.ClientId != null)
                        APNonTradeLedger.ClientId = voucherHeader.ClientId;
                    if (voucherHeader.ContactId != null)
                        APNonTradeLedger.ContactId = voucherHeader.ContactId;
                    if (voucherHeader.PersonnelId != null)
                        APNonTradeLedger.PersonnelId = voucherHeader.PersonnelId;
                    if (voucherHeader.MemberId != null)
                        APNonTradeLedger.MemberId = voucherHeader.MemberId;
                    if (voucherHeader.BranchId != null)
                        APNonTradeLedger.BranchId = voucherHeader.BranchId;
                    if (voucherHeader.SubsidiaryAccountId != null)
                        APNonTradeLedger.SubsidiaryAccountId = voucherHeader.SubsidiaryAccountId;

                    APNonTradeLedger.TransactionDate = voucherHeader.TransactionDate;
                    APNonTradeLedger.AccountId = APNonTrade.AccountId;
                    APNonTradeLedger.VoucherId = voucherHeader.VoucherId;
                    APNonTradeLedger.Credit = Convert.ToDecimal(app.TotalAmount);
                    APNonTradeLedger.AccountId = app.APAccountId;
                    if (app.ReferenceDoc != null)
                        APNonTradeLedger.ReferenceDoc = APNonTrade.Reference.Trim();
                    if (app.Particulars != null)
                        APNonTradeLedger.Remarks = app.Particulars;
                    APNonTradeLedger.Save();

                    if (app.DocumentId != null)
                    {
                        var voucherDetails = VoucherDetail.GetByVoucherId(voucherHeader.VoucherId);
                        foreach (VoucherDetail vDetail in voucherDetails)
                        {
                            if (vDetail.Debit > 0)
                            {
                                vDetail.VoucherId = voucherHeader.VoucherId;
                                vDetail.TransactionDate = voucherHeader.TransactionDate;
                                vDetail.IsCancelled = false;
                                vDetail.Debit = Convert.ToDecimal(APNonTrade.Amount);
                                vDetail.Credit = 0;
                                vDetail.AccountId = app.APConfig.DebitAccountId;
                                vDetail.Save();
                            }
                            if (vDetail.Credit > 0)
                            {
                                vDetail.Debit = 0;
                                if (voucherHeader.ProviderId != null)
                                    vDetail.ProviderId = voucherHeader.ProviderId;
                                if (voucherHeader.CustomerId != null)
                                    vDetail.CustomerId = voucherHeader.CustomerId;
                                if (voucherHeader.SubsidiaryAccountId != null)
                                    vDetail.SubsidiaryAccountId = voucherHeader.SubsidiaryAccountId;
                                if (voucherHeader.ClientId != null)
                                    vDetail.ClientId = voucherHeader.ClientId;
                                if (voucherHeader.ContactId != null)
                                    vDetail.ContactId = voucherHeader.ContactId;
                                if (voucherHeader.PersonnelId != null)
                                    vDetail.PersonnelId = voucherHeader.PersonnelId;
                                if (voucherHeader.MemberId != null)
                                    vDetail.MemberId = voucherHeader.MemberId;
                                if (voucherHeader.BranchId != null)
                                    vDetail.BranchId = voucherHeader.BranchId;
                                vDetail.Credit = Convert.ToDecimal(APNonTrade.Amount);
                                vDetail.AccountId = app.APConfig.CreditAccountId;
                                vDetail.AccountsPayableConfigId = app.APConfig.AccountsPayableConfigId;
                                vDetail.AccountsPayableNonTradeId = APNonTrade.AccountsPayableNonTradeId;
                                vDetail.Save();
                                Enterprise.Controls.xctlAccountDetails.UpdateOtherLedgers(ref voucherHeader, vDetail, app.ReferenceDoc, app.Particulars);
                            }
                        }

                    }
                    else
                    {
                        var voucherDetail = new VoucherDetail();
                        voucherDetail.VoucherId = voucherHeader.VoucherId;
                        voucherDetail.AccountId = app.APConfig.DebitAccountId;
                        voucherDetail.Debit = Convert.ToDecimal(app.TotalAmount);
                        //voucherDetail.ProviderId = APNonTrade.ProviderId;
                        voucherDetail.TransactionDate = voucherHeader.TransactionDate;
                        voucherDetail.Save();

                        voucherDetail = null;

                        voucherDetail = new VoucherDetail();
                        voucherDetail.VoucherId = voucherHeader.VoucherId;
                        voucherDetail.AccountId = app.APConfig.CreditAccountId;
                        voucherDetail.Credit = Convert.ToDecimal(app.TotalAmount);
                        if (voucherHeader.ProviderId != null)
                            voucherDetail.ProviderId = voucherHeader.ProviderId;
                        if (voucherHeader.CustomerId != null)
                            voucherDetail.CustomerId = voucherHeader.CustomerId;
                        if (voucherHeader.ContactId != null)
                            voucherDetail.ContactId = voucherHeader.ContactId;
                        if (voucherHeader.PersonnelId != null)
                            voucherDetail.PersonnelId = voucherHeader.PersonnelId;
                        if (voucherHeader.MemberId != null)
                            voucherDetail.MemberId = voucherHeader.MemberId;
                        if (voucherHeader.BranchId != null)
                            voucherDetail.BranchId = voucherHeader.BranchId;
                        if (voucherHeader.SubsidiaryAccountId != null)
                            voucherDetail.SubsidiaryAccountId = voucherHeader.SubsidiaryAccountId;
                        if (voucherHeader.ClientId != null)
                            voucherDetail.ClientId = voucherHeader.ClientId;

                        voucherDetail.TransactionDate = voucherHeader.TransactionDate;
                        voucherDetail.AccountsPayableNonTradeId = APNonTrade.AccountsPayableNonTradeId;
                        voucherDetail.AccountsPayableConfigId = app.APConfig.AccountsPayableConfigId;
                        voucherDetail.Save();
                        Enterprise.Controls.xctlAccountDetails.UpdateProviderLedger(ref voucherHeader, voucherDetail, app.ReferenceDoc, app.Particulars);

                    }

            
                }

            }
            catch (Exception err)
            {
                Enterprise.Controls.Globals.LogError(err);
                MessageBox.Show(err.Message);
            }
        }




        //public void SaveAPNonTradeEntry3(APParameter app)
        //    {
        //     //   var ctlVoucherHeader = new xctlVoucherHeader();

        //       // ctlVoucherHeader.DocCode = "APV";
        //        //ctlVoucherHeader.ContactId = app.ContactId;
        //        //var contact = new Contact();
        //        //contact = contact.Load(app.ContactId);

        //    //    xfrmVoucher xfrm = new xfrmVoucher();
        //    //    xfrm.xctlVoucherHeader1.DocCode = "APV";    
        //    //xfrm.xctlVoucherHeader1.PutContactId(contact.ContactId);
        //    //    xfrm.xctlVoucherHeader1.PutParticulars(app.Particulars);
        //    //    xfrm.xctlVoucherHeader1.TransactionDate = app.TransactionDate;

        //    //    xfrm.xctlAccountDetails1.AddDebitItem(AccountId: Convert.ToInt32(app.DebitAccountId), Amount: Convert.ToDecimal(app.TotalAmount), contactId: Convert.ToInt32(contact.ContactId));
        //    //   xfrm.xctlAccountDetails1.AddCreditItem(AccountId: Convert.ToInt32(app.CreditAccountId), Amount: Convert.ToDecimal(app.TotalAmount), contactId: Convert.ToInt32(contact.ContactId));
        //    //   xfrm.SaveVoucher(IsValidate: true, noPrompt: true);
        //        //xfrm.EnableDetails();






        //        var APTrade = new AccountsPayableNonTrade();

        //        APTrade.TransactionDate = app.TransactionDate;
        //        APTrade.ContactId = app.ContactId;
        //        APTrade.DocumentId = xfrm.xctlVoucherHeader1.DocumentId;
        //        APTrade.IsCancelled = false;
        //        APTrade.AccountId = Convert.ToInt32(app.CreditAccountId);
        //        APTrade.Amount = Convert.ToDecimal(app.TotalAmount);
        //        APTrade.Balance = APTrade.Amount;
        //        APTrade.DueDate = app.DueDate;
        //        if (app.ReferenceDoc != null)
        //        {
        //            APTrade.Reference = app.ReferenceDoc;
        //        }
        //        APTrade.Save();

        //        var APTradeLedger = new AccountsPayableNonTradeLedger();
        //        APTradeLedger.TransactionDate = app.TransactionDate;
        //        APTradeLedger.AccountId = APTrade.AccountId;
        //        APTradeLedger.AccountsPayableNonTradeId = APTrade.AccountsPayableNonTradeId;
        //        APTradeLedger.Credit = Convert.ToDecimal(app.TotalAmount);
        //        APTradeLedger.AccountId = app.APAccountId;
        //        if (app.ReferenceDoc != null)
        //            APTradeLedger.ReferenceDoc = APTrade.Reference.Trim();
        //        if (app.Particulars != null)
        //            APTradeLedger.Remarks = app.Particulars;
        //        APTradeLedger.Save();

        //        //var lastEntry = new ContactLedger();
        //        //if (contact.LastContactLedgerId != null)
        //        //{
        //        //    lastEntry = lastEntry.Load(Convert.ToInt32(contact.LastContactLedgerId));
        //        //}
        //        //var ContactLedger = new ContactLedger();
        //        //ContactLedger.ContactId = app.ContactId;
        //        //ContactLedger.TransactionDate = voucherHeader.TransactionDate;
        //        //ContactLedger.DocumentId = voucherHeader.DocumentId;
        //        //ContactLedger.DocReference = APTrade.Reference;
        //        //if (app.Particulars != null)
        //        //    ContactLedger.Remarks += app.Particulars;

        //        //if (lastEntry != null)
        //        //{
        //        //    ContactLedger.PreviousBalance = lastEntry.CurrentBalance;
        //        //}
        //        //ContactLedger.Credit = APTrade.Amount;
        //        //ContactLedger.CurrentBalance = ContactLedger.PreviousBalance + ContactLedger.Credit;
        //        //ContactLedger.Posted = DateTime.Now;
        //        //ContactLedger.PostedBy = app.SessionUser.PersonnelId;
        //        //if (lastEntry != null)
        //        //{
        //        //    ContactLedger.LastContactLedgerId = lastEntry.LastContactLedgerId;
        //        //}
        //        //ContactLedger.Save();
        //        //if (ContactLedger.ContactLedgerId != null)
        //        //    contact.LastContactLedgerId = ContactLedger.ContactLedgerId;
        //        //contact.Save();
        //    }


        private void textEditReferenceDoc_ParseEditValue(object sender, DevExpress.XtraEditors.Controls.ConvertEditValueEventArgs e)
        {
            if (e.Value != null)
            {
                ReferenceDoc = Convert.ToString(e.Value);
            }
        }

        private void dateEditDueDate_ParseEditValue(object sender, DevExpress.XtraEditors.Controls.ConvertEditValueEventArgs e)
        {
            if (e.Value != null)
            {
                DueDate = Convert.ToDateTime(e.Value);
            }
        }

        public void LoadRef()
        {
            if (!Enterprise.Controls.Globals.IsInDesignMode())
            {
                this.xpDataViewAPConfig1.LoadData();

                // contactViewTableAdapter.Fill(enterpriseDataset.ContactView);
                // accountsPayableConfigTableAdapter.Fill(enterpriseDataset.AccountsPayableConfig);
                dateEditTransactionDate.EditValue = DateTime.Now;
                if (xpDataViewAPConfig1.Count == 1)
                {
                    currentAPNTrade = new AccountsPayableNonTrade();
                    apConfig = new AccountsPayableConfig();
                    apConfig = apConfig.Load(Convert.ToInt32(this.xpDataViewAPConfig1[0]["AccountsPayableConfigId"]));
                    this.lookUpEditAPAccountId.EditValue = apConfig.DebitAccountId;
                    //if (Provider != null)
                    //{
                    //    //  currentAPTrade = currentAPTrade.GetUnPaidAccountsPayableTradeByProviderIdAndAccountId(Provider.ProviderId, Convert.ToInt32(apConfig.CreditAccountId));
                    //    this.layoutControlItemAPAccountName.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Never;
                    //}
                }
            }
        }

        private void xctlAREntry_Load(object sender, EventArgs e)
        {
            LoadRef();
        }

        private void lookUpEditAPAccountId_EditValueChanged(object sender, EventArgs e)
        {
            var lok = sender as LookUpEdit;
           // currentAPNTrade = new AccountsPayableNonTrade();
           // currentAPNTrade = currentAPNTrade.GetAccountsPayableTradeByContactIdAndAccountId(Contact.ContactId, Convert.ToInt32(lok.EditValue));
            apConfig = AccountsPayableConfig.GetByAccountsPayableConfigId(Convert.ToInt32(lok.EditValue));
        }

        public void RestoreLayout(XtraForm frm, bool IsRestoreFromCommon = false)
        {
            McREAD.Utilities.CFunctions.RestoreLayoutFromXML(frm, ref this.layoutControlAPNTEntry, HomeFolder: Enterprise.Controls.Globals.SettingsFolder, IsRestoreFromCommon: IsRestoreFromCommon);

        }
        public void RestoreLayout(string frmName, bool IsRestoreFromCommon = false)
        {
            McREAD.Utilities.CFunctions.RestoreLayoutFromXML(frmName, ref this.layoutControlAPNTEntry, HomeFolder: Enterprise.Controls.Globals.SettingsFolder, IsRestoreFromCommon: IsRestoreFromCommon);
            this.xctlEntityType1.RestoreLayout(frmName);
        }
        public void SaveLayout(string frmName)
        {
            McREAD.Utilities.CFunctions.SaveLayoutToXML(frmName, this.layoutControlAPNTEntry, HomeFolder: Enterprise.Controls.Globals.SettingsFolder);
            this.xctlEntityType1.SaveLayout(frmName);
        }

        public void SaveLayout(XtraForm frm)
        {
            McREAD.Utilities.CFunctions.SaveLayoutToXML(frm, this.layoutControlAPNTEntry, HomeFolder: Enterprise.Controls.Globals.SettingsFolder);

        }


        private void xctlEntityType1_OnBranchSelectedEvent(object sender, EventArgs e)
        {
            this.Customer = null;
            this.Member = null;
            this.Personnel = null;
            this.Contact = null;
            this.Provider = null;

            ContactInfo BranchAddress;

            if (this.xctlEntityType1.BranchId != null)
            {
                Branch = Branch.GetByBranchId(Convert.ToInt32(this.xctlEntityType1.BranchId));
                if (Branch != null)
                {
                    if (Branch.ContactInfoId > 0)
                    {
                        BranchAddress = new ContactInfo();
                        if (Branch.BranchContactInfoId > 0)
                        {
                            BranchAddress = ContactInfo.GetByContactInfoId(Convert.ToInt32(Branch.BranchContactInfoId));
                            if (BranchAddress != null)
                                textEditAddress.Text = BranchAddress.Address1 + BranchAddress.Address2;
                        }
                    }
                    if (xpCollectionAPConfig != null)
                        if (xpCollectionAPConfig.Count == 1)
                        {
                            foreach (AccountsPayableConfig item in xpCollectionAPConfig)
                            {
                                // CurrentAPTrade = new AccountsPayableNonTrade();
                                APNonTradeList = AccountsPayableNonTrade.GetByBranchIdAndAccountId(Branch.BranchId, Convert.ToInt32(item.CreditAccountId));
                                apConfig = item;
                                lookUpEditAPAccountId.Enabled = false;
                            }

                        }

                    RaiseOnBranchSelectedEvent();
                }
            }

        }

        private void xctlEntityType1_OnContactSelectedEvent(object sender, EventArgs e)
        {

            this.Customer = null;
            this.Member = null;
            this.Branch = null;
            this.Personnel = null;
            this.Provider = null;

            ContactInfo ContactAddress;

            if (this.xctlEntityType1.ContactId != null)
            {
                Contact = Contact.GetByContactId(Convert.ToInt32(this.xctlEntityType1.ContactId));
                if (Contact != null)
                {
                    if (Contact.ContactInfoId > 0)
                    {
                        ContactAddress = new ContactInfo();
                        if (Contact.ContactInfoId > 0)
                        {
                            ContactAddress = ContactInfo.GetByContactInfoId(Convert.ToInt32(Contact.ContactInfoId));
                            if (ContactAddress != null)
                                textEditAddress.Text = ContactAddress.Address1 + ContactAddress.Address2;
                        }
                    }
                    if (xpCollectionAPConfig != null)
                        if (xpCollectionAPConfig.Count == 1)
                        {
                            foreach (AccountsPayableConfig item in xpCollectionAPConfig)
                            {
                                // CurrentAPTrade = new AccountsPayableNonTrade();
                                APNonTradeList = AccountsPayableNonTrade.GetByContactIdAndAccountId(Contact.ContactId, Convert.ToInt32(item.CreditAccountId));
                                apConfig = item;
                                lookUpEditAPAccountId.Enabled = false;
                            }

                        }

                    RaiseOnContactSelectedEvent();
                }
            }

        }

        private void xctlEntityType1_OnCustomerSelectedEvent(object sender, EventArgs e)
        {
            this.Member = null;
            this.Branch = null;
            this.Personnel = null;
            this.Contact = null;
            this.Provider = null;


            ContactInfo CustomerAddress;

            if (this.xctlEntityType1.CustomerId != null)
            {
                Customer = Customer.GetByCustomerId(Convert.ToInt32(this.xctlEntityType1.CustomerId));
                if (Customer != null)
                {
                    this.CustomerId = Customer.CustomerId;
                    if (Customer.ContactInfoId > 0)
                    {
                        CustomerAddress = new ContactInfo();
                        if (Customer.CustomerContactInfoId > 0)
                        {
                            CustomerAddress = ContactInfo.GetByContactInfoId(Convert.ToInt32(Customer.CustomerContactInfoId));
                            if (CustomerAddress!=null)
                                textEditAddress.Text = CustomerAddress.Address1 + CustomerAddress.Address2;
                        }
                    }
                    if (xpCollectionAPConfig != null)
                        if (xpCollectionAPConfig.Count == 1)
                        {
                            foreach (AccountsPayableConfig item in xpCollectionAPConfig)
                            {
                                // CurrentAPTrade = new AccountsPayableNonTrade();
                                APNonTradeList = AccountsPayableNonTrade.GetAccountsPayablesTradeByCustomerIdAndAccountId(Customer.CustomerId, Convert.ToInt32(item.CreditAccountId));
                                apConfig = item;
                                lookUpEditAPAccountId.Enabled = false;
                            }

                        }

                    RaiseOnCustomerSelectedEvent();
                }
            }

        }

  

        private void xctlEntityType1_OnSubsidiaryAccountSelectedEvent(object sender, EventArgs e)
        {
            this.Member = null;
            this.Branch = null;
            this.Personnel = null;
            this.Contact = null;
            this.Provider = null;


            ContactInfo SubsidiaryAccountAddress;

            if (this.xctlEntityType1.SubsidiaryAccountId != null)
            {
                SubsidiaryAccount = SubsidiaryAccount.GetBySubsidiaryAccountId(Convert.ToInt32(this.xctlEntityType1.SubsidiaryAccountId));
                if (SubsidiaryAccount != null)
                {
                    this.SubsidiaryAccountId = SubsidiaryAccount.SubsidiaryAccountId;
                    if (SubsidiaryAccount.ContactInfoId > 0)
                    {
                        SubsidiaryAccountAddress = new ContactInfo();
                        if (SubsidiaryAccount.ContactInfoId > 0)
                        {
                            SubsidiaryAccountAddress = ContactInfo.GetByContactInfoId(Convert.ToInt32(SubsidiaryAccount.ContactInfoId));
                            if (SubsidiaryAccountAddress!=null)
                                textEditAddress.Text = SubsidiaryAccountAddress.Address1 + SubsidiaryAccountAddress.Address2;
                        }
                    }
                    if (xpCollectionAPConfig != null)
                        if (xpCollectionAPConfig.Count == 1)
                        {
                            foreach (AccountsPayableConfig item in xpCollectionAPConfig)
                            {
                                // CurrentAPTrade = new AccountsPayableNonTrade();
                                APNonTradeList = AccountsPayableNonTrade.GetAccountsPayablesTradeBySubsidiaryAccountIdAndAccountId(SubsidiaryAccount.SubsidiaryAccountId, Convert.ToInt32(item.CreditAccountId));
                                apConfig = item;
                                lookUpEditAPAccountId.Enabled = false;
                            }

                        }

                    RaiseOnSubsidiaryAccountSelectedEvent();
                }
            }

        }

  
        private void xctlEntityType1_OnClientSelectedEvent(object sender, EventArgs e)
        {
            this.Member = null;
            this.Branch = null;
            this.Personnel = null;
            this.Contact = null;
            this.Provider = null;


            ContactInfo ClientAddress;

            if (this.xctlEntityType1.ClientId != null)
            {
                Client = Client.GetByClientId(Convert.ToInt32(this.xctlEntityType1.ClientId));
                if (Client != null)
                {
                    this.ClientId = Client.ClientId;
                    if (Client.ClientContactInfoId > 0)
                    {
                        ClientAddress = new ContactInfo();
                        if (Client.ClientContactInfoId > 0)
                        {
                            ClientAddress = ContactInfo.GetByContactInfoId(Convert.ToInt32(Client.ClientContactInfoId));
                            if (ClientAddress!=null)
                                textEditAddress.Text = ClientAddress.Address1 + ClientAddress.Address2;
                        }
                    }
                    if (xpCollectionAPConfig != null)
                        if (xpCollectionAPConfig.Count == 1)
                        {
                            foreach (AccountsPayableConfig item in xpCollectionAPConfig)
                            {
                                // CurrentAPTrade = new AccountsPayableNonTrade();
                                APNonTradeList = AccountsPayableNonTrade.GetAccountsPayablesTradeByClientIdAndAccountId(Client.ClientId, Convert.ToInt32(item.CreditAccountId));
                                apConfig = item;
                                lookUpEditAPAccountId.Enabled = false;
                            }

                        }

                    RaiseOnClientSelectedEvent();
                }
            }
             
        }


      private void xctlEntityType1_OnMemberSelectedEvent(object sender, EventArgs e)
        {
            this.Customer = null;
            this.Branch = null;
            this.Personnel = null;
            this.Contact = null;
            this.Provider = null;

            ContactInfo MemberAddress;

            if (this.xctlEntityType1.MemberId != null)
            {
                Member = Member.GetByMemberId(Convert.ToInt32(this.xctlEntityType1.MemberId));
                if (Member != null)
                {
                    if (Member.ContactInfoId > 0)
                    {
                        MemberAddress = new ContactInfo();
                        if (Member.ContactInfoId > 0)
                        {
                            MemberAddress = ContactInfo.GetByContactInfoId(Convert.ToInt32(Member.ContactInfoId));
                            if (MemberAddress != null)
                                textEditAddress.Text = MemberAddress.Address1 + MemberAddress.Address2;
                        }
                    }
                    if (xpCollectionAPConfig != null)
                        if (xpCollectionAPConfig.Count == 1)
                        {
                            foreach (AccountsPayableConfig item in xpCollectionAPConfig)
                            {
                                // CurrentAPTrade = new AccountsPayableNonTrade();
                                APNonTradeList = AccountsPayableNonTrade.GetByMemberIdAndAccountId(Member.MemberId, Convert.ToInt32(item.CreditAccountId));
                                apConfig = item;
                                lookUpEditAPAccountId.Enabled = false;
                            }

                        }

                    RaiseOnMemberSelectedEvent();
                }
            }

        }

        private void xctlEntityType1_OnPersonnelSelectedEvent(object sender, EventArgs e)
        {
            this.Customer = null;
            this.Member = null;
            this.Branch = null;
            this.Contact = null;
            this.Provider = null;

            ContactInfo PersonnelAddress;

            if (this.xctlEntityType1.PersonnelId != null)
            {
                Personnel = Personnel.GetByPersonnelId(Convert.ToInt32(this.xctlEntityType1.PersonnelId));
                if (Personnel != null)
                {
                    if (Personnel.ContactInfoId > 0)
                    {
                        PersonnelAddress = new ContactInfo();
                        if (Personnel.ContactInfoId > 0)
                        {
                            PersonnelAddress = ContactInfo.GetByContactInfoId(Convert.ToInt32(Personnel.ContactInfoId));
                            if (PersonnelAddress != null)
                                textEditAddress.Text = PersonnelAddress.Address1 + PersonnelAddress.Address2;
                        }
                    }
                    if (xpCollectionAPConfig != null)
                        if (xpCollectionAPConfig.Count == 1)
                        {
                            foreach (AccountsPayableConfig item in xpCollectionAPConfig)
                            {
                                // CurrentAPTrade = new AccountsPayableNonTrade();
                                APNonTradeList = AccountsPayableNonTrade.GetByPersonnelIdAndAccountId(Personnel.PersonnelId, Convert.ToInt32(item.CreditAccountId));
                                apConfig = item;
                                lookUpEditAPAccountId.Enabled = false;
                            }

                        }

                    RaiseOnPersonnelSelectedEvent();
                }
            }

        }

        private void xctlEntityType1_OnProviderSelectedEvent(object sender, EventArgs e)
        {
            this.Customer = null;
            this.Member = null;
            this.Branch = null;
            this.Personnel = null;
            this.Contact = null;

            ContactInfo ProviderAddress;

            if (this.xctlEntityType1.ProviderId != null)
            {
                Provider = Provider.GetByProviderId(Convert.ToInt32(this.xctlEntityType1.ProviderId));
                if (Provider != null)
                {
                    if (Provider.ContactInfoId > 0)
                    {
                        ProviderAddress = new ContactInfo();
                        if (Provider.ContactInfoId > 0)
                        {
                            ProviderAddress = ContactInfo.GetByContactInfoId(Convert.ToInt32(Provider.ContactInfoId));
                            if (ProviderAddress != null)
                                textEditAddress.Text = ProviderAddress.Address1 + ProviderAddress.Address2;
                        }
                    }
                    if (xpCollectionAPConfig != null)
                        if (xpCollectionAPConfig.Count == 1)
                        {
                            foreach (AccountsPayableConfig item in xpCollectionAPConfig)
                            {
                                // CurrentAPTrade = new AccountsPayableNonTrade();
                                APNonTradeList = AccountsPayableNonTrade.GetByProviderIdAndAccountId(Provider.ProviderId, Convert.ToInt32(item.CreditAccountId));
                                apConfig = item;
                                lookUpEditAPAccountId.Enabled = false;
                            }

                        }

                    RaiseOnProviderSelectedEvent();
                }
            }

        }

        public void SetDefaultNameClass(string classname)
        {          
            this.xctlEntityType1.SetDefaultNameClass(classname.ToLower());
        }
    }
}
