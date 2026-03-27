using DevExpress.CodeParser.Diagnostics;
using DevExpress.Data;
using DevExpress.ExpressApp.Security;
using DevExpress.Utils.Behaviors.Common;
using DevExpress.Utils.Menu;
using DevExpress.Xpo;
using DevExpress.XtraEditors;
using Enterprise.Controls.DerivedClasses;
using Enterprise.Controls.Helpers;
using Enterprise.Types.Generated.XPO.Coop;
using Enterprise.Types.Generated.XPO.Database;
using Enterprise.Types.Generated.XPO.HelperClasses;
using Enterprise.Types.GeneratedTypes.XPO;
using McREAD.Interfaces;
using McREAD.Utilities;
using System;
using System.Collections.Generic;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.ListView;

namespace Enterprise.Controls
{
    public partial class xctlAREntry : DevExpress.XtraEditors.XtraUserControl, IxctlAREntry
    {
        string parentName;
        Customer customer;
        Personnel loggedPersonnel;
        Contact contact;
        Personnel personnel;
        Branch branch;
        Member member;
        Provider provider;
        private ContactInfo customerAddress;
        public AccountsReceivableTrade CurrentARTrade
        {
            get;
            set;
        }
        public AccountsReceivableNonTrade CurrentARNonTrade
        {
            get;
            set;
        }

        public XPCollection ARTradeList
        { get; set; }

        public XPCollection ARNonTradeList
        { get; set; }

        public bool IsInEditMode
        { get; set; }

        public AccountsReceivableConfig arConfig
        {
            get;set;
        }

        public decimal AR_Amount
        {
            get;set;
        }

        public DateTime DueDate { get; set; }

        public string ReferenceDoc { get; set; }

        public string CustomerReference { get; set; }

        public string Remarks
        {
            get;set;
        }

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
        public delegate void OnSubsidiarySelectedEventHandler(object sender, EventArgs e);

        // Declare the event.
        public event OnSubsidiarySelectedEventHandler OnSubsidiarySelectedEvent;

        // Wrap the event in a protected virtual method
        // to enable derived classes to raise the event.
        protected virtual void RaiseOnSubsidiarySelectedEvent()
        {
            // Raise the event by using the () operator.
            if (OnSubsidiarySelectedEvent != null)
                OnSubsidiarySelectedEvent(this, new EventArgs());
        }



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


        public delegate void OnDepartmentSelectedEventHandler(object sender, EventArgs e);

        // Declare the event.
        public event OnDepartmentSelectedEventHandler OnDepartmentSelectedEvent;

        // Wrap the event in a protected virtual method
        // to enable derived classes to raise the event.
        protected virtual void RaiseOnDepartmentSelectedEvent()
        {
            // Raise the event by using the () operator.
            if (OnDepartmentSelectedEvent != null)
                OnDepartmentSelectedEvent(this, new EventArgs());
        }


        public delegate void OnDivisionSelectedEventHandler(object sender, EventArgs e);

        // Declare the event.
        public event OnDivisionSelectedEventHandler OnDivisionSelectedEvent;

        // Wrap the event in a protected virtual method
        // to enable derived classes to raise the event.
        protected virtual void RaiseOnDivisionSelectedEvent()
        {
            // Raise the event by using the () operator.
            if (OnDivisionSelectedEvent != null)
                OnDivisionSelectedEvent(this, new EventArgs());
        }


        public delegate void OnSectionSelectedEventHandler(object sender, EventArgs e);

        // Declare the event.
        public event OnSectionSelectedEventHandler OnSectionSelectedEvent;

        // Wrap the event in a protected virtual method
        // to enable derived classes to raise the event.
        protected virtual void RaiseOnSectionSelectedEvent()
        {
            // Raise the event by using the () operator.
            if (OnSectionSelectedEvent != null)
                OnSectionSelectedEvent(this, new EventArgs());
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

        #region "Properties"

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



        public Customer Customer
        {
            get { return customer; }
            set
            {
                customer = value;
            }
        }


        private int? _CustomerId;
        public int? CustomerId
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

        
        public string ParentName
        {
            get { return parentName; }
            set
            {
                parentName = value;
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

        public SubsidiaryAccount SubsidiaryAccount
        {
            get;
            set;
        }

        public Client Client
        {
            get;set;
        }

        public Department Department
        {
            get;
            set;
        }

        public Division Division
        {
            get;
            set;
        }

        public Section Section
        {
            get;
            set;
        }

        public int TransactionId { get; set; }
        public Decimal TotalPrice { get; set; }
        public Decimal TotalCost { get; set; }
        public Int32 DocumentId { get; set; }
        public String DocCode { get; set; }
        public int? BranchId { get; set; }
        public int? ProviderId { get; set; }
        public int? PersonnelId { get; set; }
        public int? MemberId { get; set; }
        public int? ContactId { get; set; }

        public int? DepartmentId { get; set; }

        public int? DivisionId { get; set; }

        public int? SectionId { get; set; }

        public int? ClientId { get; set; }

        public int? SubsidiaryAccountId { get; set; }

        public AccountsReceivableTrade ARTrade = null;

        #endregion "Properties"

        public xctlAREntry()
        {
            InitializeComponent();
            if (!Enterprise.Controls.Globals.IsInDesignMode())
            {
                this.layoutControlAREntry.SetLayoutControlDefaultOptions();
                this.xctlNameType1.WhereClause = " HostBranchId=" + Enterprise.Controls.Globals.DefaultBranch.BranchId;
            }
            // This line of code is generated by Data Source Configuration Wizard
            // customerViewTableAdapter1.Fill(enterpriseDataset1.CustomerView);
        }
        //private void lookUpEdit1_EditValueChanged(object sender, EventArgs e)
        //{
        //    var lok = sender as LookUpEdit;
        //    if (lok.EditValue != null)
        //    {
        //        customer = null;
        //        customer = new Customer();
        //        CustomerId = Convert.ToInt32(lok.EditValue);

        //        customer = customer.Load(Convert.ToInt32(lok.EditValue));
        //        if (customer.ContactInfoId != null)
        //        {
        //            customerAddress = new ContactInfo();
        //            if (customer.CustomerContactInfoId > 0)
        //            {
        //                customerAddress = customerAddress.Load(Convert.ToInt32(customer.CustomerContactInfoId));
        //                textEditAddress.Text = customerAddress.Address1 + customerAddress.Address2;
        //            }
        //        }
        //        if (this.xpDataViewARConfig1.Count == 1)
        //            CurrentARTrade = CurrentARTrade.GetUnPaidAccountsReceivableTradeByCustomerIdAndAccountId(customer.CustomerId, Convert.ToInt32(arConfig.DebitAccountId));

        //        lookUpEditARAccountId.Enabled = true;
        //        RaiseOnCustomerSelectedEvent();
        //    }
        //}


        public AccountsReceivableTrade SaveARTradeEntry(ARParameter ar = null, bool isNotify = true, VoucherHeader voucherHeader = null, Session session = null)
        {
            if (session == null)
                session = new Session();

            if (arConfig == null)
            {
                arConfig = new AccountsReceivableConfig();
                if (Enterprise.Controls.Globals.DefaultAccountsReceivableTradeConfigId != null)
                    arConfig = arConfig.Load(Convert.ToInt32(Enterprise.Controls.Globals.DefaultAccountsReceivableTradeConfigId));
                else
                    arConfig = AccountsReceivableConfig.GetByCreditAccountId((int)Enterprise.Controls.Globals.CompanyAccountSetup.SalesOfStockId);
            }

            if (ar == null)
            {
                ar = new ARParameter();
                if (Customer != null)
                    ar.CustomerId = Customer.CustomerId;
                if (Member != null)
                    ar.MemberId = Member.MemberId;
                if (Branch != null)
                    ar.BranchId = Branch.BranchId;
                if (Contact != null)
                    ar.ContactId = Contact.ContactId;
                if (Personnel != null)
                    ar.PersonnelId = Personnel.PersonnelId;
                if (Provider != null)
                    ar.ProviderId = Provider.ProviderId;
                if (SubsidiaryAccount != null)
                    ar.SubsidiaryAccountId = SubsidiaryAccount.SubsidiaryAccountId;
           
                if (Client != null)
                    ar.ClientId = Client.ClientId;

                ar.ARConfig = arConfig;
                ar.ARAccountId = Convert.ToInt32(arConfig.DebitAccountId);
                ar.DueDate = Convert.ToDateTime(dateEditDueDate.EditValue);
                ar.TransactionDate = Convert.ToDateTime(dateEditTransactionDate.EditValue);

                if (textEditReferenceDoc.EditValue != null)
                    ar.ReferenceDoc = textEditReferenceDoc.EditValue.ToString();

                if (textEditCustomerReference.EditValue != null)
                    ar.CustomerReference = textEditCustomerReference.EditValue.ToString();

                ar.SessionUser = Tag as Personnel;
                ar.TotalAmount = Convert.ToDouble(calcEditAmount.EditValue);
                ar.IsBeginningBalance = Convert.ToBoolean(checkEditIsBeginningBalance.EditValue);

                if (this.textEditParticulars.EditValue != null)
                    ar.Remarks = this.textEditParticulars.EditValue.ToString();
            }
            else
            {
                if (ar.ARConfig == null)
                {
                    ar.ARConfig = arConfig;
                    ar.DebitAccountId = arConfig.DebitAccountId;
                    ar.CreditAccountId = arConfig.CreditAccountId;
                }

            }

            bool IsNoDuplicateEntry = true;
            if (ar.ReferenceDoc != null)
            {
                int RecordCount = 0;
                string transDetail = "";
                if (AccountsReceivableTrade.IsExist(reference: ar.ReferenceDoc.Trim(), recordCount: out RecordCount, TransactionDetail: out transDetail))
                {
                    IsNoDuplicateEntry = false;
                    if (isNotify)
                    {

                        var dialogResult = System.Windows.Forms.MessageBox.Show(RecordCount.ToString() + " Duplicate record/s exist.  \n" + transDetail + "\n Allow this transaction?", "Duplicate Detected", System.Windows.Forms.MessageBoxButtons.OKCancel);
                        if (dialogResult == System.Windows.Forms.DialogResult.OK)
                            IsNoDuplicateEntry = true;
                    }
                }
            }

            AccountsReceivableTrade ARTrade = null;

            if (IsNoDuplicateEntry)
            {
       
                xctlVoucherHeader ctlVoucherHeader = null;
                if (voucherHeader == null)
                {
                    ctlVoucherHeader = new xctlVoucherHeader();
                    ctlVoucherHeader.DocCode = "ARV";
                }
                var begBal = new BeginningBalance();
                //VoucherHeader voucherHeader;

                AccountsReceivableTradeLedger ARTradeLedger;
                // CustomerLedger customerLedger;
                VoucherDetail voucherDetail;                

                //if (ar.CustomerId != null)
                // {
                //var thisCustomer = new Customer();
                //thisCustomer = Customer.GetByCustomerId(Convert.ToInt32(ar.CustomerId));
                if (voucherHeader == null)
                {
                    ctlVoucherHeader.CustomerId = ar.CustomerId;
                    ctlVoucherHeader.ContactId = ar.ContactId;
                    ctlVoucherHeader.PersonnelId = ar.PersonnelId;
                    ctlVoucherHeader.ProviderId = ar.ProviderId;
                    ctlVoucherHeader.MemberId = ar.MemberId;
                    ctlVoucherHeader.BranchId = ar.BranchId;
                    ctlVoucherHeader.SubsidiaryAccountId = ar.SubsidiaryAccountId;

                    ctlVoucherHeader.TransactionDate = Convert.ToDateTime(ar.TransactionDate);
                    ctlVoucherHeader.TotalAmount = Convert.ToDouble(ar.TotalAmount) + Convert.ToDouble(ar.FreightInAmount);
                    ctlVoucherHeader.Tag = ar.SessionUser;

                    if (this.textEditParticulars.EditValue != null)
                        ctlVoucherHeader.Particulars = this.textEditParticulars.EditValue.ToString();

                    voucherHeader = ctlVoucherHeader.Save("AR Trade Entry", true);
                }

                if (ar.IsBeginningBalance)
                {
                    if (ar.DebitAccountId > 0)
                        begBal.AccountId = ar.DebitAccountId;
                    else
                        begBal.AccountId = ar.ARAccountId;
                    begBal.CustomerId = voucherHeader.CustomerId;
                    begBal.ContactId = voucherHeader.ContactId;
                    begBal.PersonnelId = voucherHeader.PersonnelId;
                    begBal.ProviderId = voucherHeader.ProviderId;
                    begBal.MemberId = voucherHeader.MemberId;
                    begBal.BranchId = voucherHeader.BranchId;
                    begBal.SubsidiaryAccountId = voucherHeader.SubsidiaryAccountId;

                    begBal.DebitBalance = Convert.ToDecimal(ctlVoucherHeader.TotalAmount);
                    begBal.Encoded = DateTime.Now;
                    begBal.EncodedBy = Convert.ToInt32(voucherHeader.PersonnelId);
                    begBal.DocumentId = Convert.ToInt32(voucherHeader.DocumentId);
                    begBal.Save();
                    begBal.Reload();
                }

                ARTrade = new AccountsReceivableTrade();
                ARTrade.AccountsReceivableConfigId = ar.ARConfig.AccountsReceivableConfigId;
                ARTrade.TransactionDate = voucherHeader.TransactionDate;

                if (voucherHeader.ProviderId != null)
                    ARTrade.ProviderId = voucherHeader.ProviderId;
                if (voucherHeader.CustomerId != null)
                    ARTrade.CustomerId = voucherHeader.CustomerId;
                if (voucherHeader.PersonnelId != null)
                    ARTrade.PersonnelId = voucherHeader.PersonnelId;
                if (voucherHeader.ContactId != null)
                    ARTrade.ContactId = voucherHeader.ContactId;
                if (voucherHeader.MemberId != null)
                    ARTrade.MemberId = voucherHeader.MemberId;
                if (voucherHeader.BranchId != null)
                    ARTrade.BranchId = voucherHeader.BranchId;
                if (voucherHeader.ClientId != null)
                    ARTrade.ClientId = voucherHeader.ClientId;

                if (voucherHeader.SubsidiaryAccountId != null)
                    ARTrade.SubsidiaryAccountId = voucherHeader.SubsidiaryAccountId;

                ARTrade.DocumentId = voucherHeader.DocumentId;
                ARTrade.IsCancelled = false;

                if (ar.DebitAccountId > 0)
                    ARTrade.AccountId = ar.DebitAccountId;
                else
                    ARTrade.AccountId = ar.ARAccountId;

                ARTrade.Amount = Convert.ToDecimal(ar.TotalAmount);
                ARTrade.Balance = ARTrade.Amount;
                ARTrade.DueDate = Convert.ToDateTime(ar.DueDate);

                if (ar.ReferenceDoc != null)
                {
                    if (ar.ReferenceDoc != string.Empty)
                    {
                        ARTrade.Reference = ar.ReferenceDoc;
                    }
                }
                if (ar.CustomerReference != null)
                {
                    if (ar.CustomerReference != string.Empty)
                    {
                        ARTrade.CustomerReference = ar.CustomerReference;
                    }
                }
                if (ar.SalesHeaderId > 0)
                {

                    ARTrade.SalesHeaderId = ar.SalesHeaderId;
                    if (ar.SalesHeader == null)
                    {
                        ar.SalesHeader = SalesHeader.GetBySalesHeaderId(ar.SalesHeaderId);
                    }
                    ar.SalesHeader.VoucherId = voucherHeader.VoucherId;
                    ar.SalesHeader.Save();
                    ar.SalesHeader.Reload();

                }

                ARTrade.Remarks = ar.Remarks;
                ARTrade.HostBranchId = Enterprise.Controls.Globals.DefaultBranch.BranchId;
                ARTrade.Save();
                ARTrade.Reload();

                CurrentARTrade = ARTrade;

                ARTradeLedger = new AccountsReceivableTradeLedger();
                ARTradeLedger.TransactionDate = voucherHeader.TransactionDate;
                ARTradeLedger.AccountId = ARTrade.AccountId;
                ARTradeLedger.AccountReceivableId = ARTrade.AccountsReceivableId;
                ARTradeLedger.Debit = ARTrade.Amount;
                ARTradeLedger.Credit = 0;
                //  ARTradeLedger.AccountId = ar.ARAccountId;
                if (ARTrade.Reference != null)
                    ARTradeLedger.ReferenceDoc = ARTrade.Reference.Trim();
                if (ar.Remarks != null)
                    ARTradeLedger.Remarks = ar.Remarks;
                ARTradeLedger.Save();
                ARTradeLedger.Reload();

                voucherDetail = new VoucherDetail();
                voucherDetail.VoucherId = voucherHeader.VoucherId;
                voucherDetail.AccountId = ar.ARConfig.DebitAccountId;
                voucherDetail.Debit = ARTrade.Amount;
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
                if (voucherHeader.ClientId != null)
                    voucherDetail.ClientId = voucherHeader.ClientId;
                if (voucherHeader.SubsidiaryAccountId != null)
                    voucherDetail.SubsidiaryAccountId = voucherHeader.SubsidiaryAccountId;
                voucherDetail.TransactionDate = voucherHeader.TransactionDate;
                voucherDetail.AccountsReceivableId = ARTrade.AccountsReceivableId;
                voucherDetail.AccountsReceivableConfigId = arConfig.AccountsReceivableConfigId;
                voucherDetail.Save();
                voucherDetail.Reload();

                int newVoucherDetailId = voucherDetail.VoucherDetailId;

                if (voucherDetail.CustomerId != null)
                {
                    Enterprise.Controls.xctlAccountDetails.UpdateCustomerLedger(ref voucherHeader, voucherDetail, ar.ReferenceDoc, ar.Remarks, session: session);
                }

                if (voucherDetail.ContactId != null)
                {
                    Enterprise.Controls.xctlAccountDetails.UpdateContactLedger(ref voucherHeader, voucherDetail, ar.ReferenceDoc, ar.Remarks, session: session);
                }

                if (voucherDetail.PersonnelId != null)
                {
                    Enterprise.Controls.xctlAccountDetails.UpdatePersonnelLedger(ref voucherHeader, voucherDetail, ar.ReferenceDoc, ar.Remarks, session: session);
                }

                if (voucherDetail.ProviderId != null)
                {
                    Enterprise.Controls.xctlAccountDetails.UpdateProviderLedger(ref voucherHeader, voucherDetail, ar.ReferenceDoc, ar.Remarks, session: session);
                }

                if (voucherDetail.MemberId != null)
                {
                    Enterprise.Controls.xctlAccountDetails.UpdateMemberLedger(ref voucherHeader, voucherDetail, ar.ReferenceDoc, ar.Remarks, session: session);
                }

                if (voucherDetail.BranchId != null)
                {
                    Enterprise.Controls.xctlAccountDetails.UpdateBranchLedger(ref voucherHeader, voucherDetail, ar.ReferenceDoc, ar.Remarks, session: session);
                }

  if (voucherDetail.ClientId != null)
                {
                    Enterprise.Controls.xctlAccountDetails.UpdateClientLedger(ref voucherHeader, voucherDetail, ar.ReferenceDoc, ar.Remarks, session: session);
                }
                if (voucherDetail.SubsidiaryAccountId != null)
                {
                    Enterprise.Controls.xctlAccountDetails.UpdateSubsidiaryAccountLedger(ref voucherHeader, voucherDetail, ar.ReferenceDoc, ar.Remarks, session: session);
                }



                voucherDetail = null;

                // var ARConfig = AccountsReceivableConfig.GetByDebitAccountId(ARTrade.AccountId);
                // ARConfig = ARConfig.GetByDebitAccountId(ARTrade.AccountId);

                voucherDetail = new VoucherDetail();
                voucherDetail.VoucherId = voucherHeader.VoucherId;
                //if (ar.CreditAccountId > 0)
                voucherDetail.AccountId = ar.ARConfig.CreditAccountId;
                // else
                //    voucherDetail.AccountId = ARConfig.CreditAccountId;
                voucherDetail.Credit = Convert.ToDecimal(ARTrade.Amount);
                voucherDetail.CustomerId = ARTrade.CustomerId;
                voucherDetail.TransactionDate = voucherHeader.TransactionDate;
                //voucherDetail.SubsidiaryAccountId = ar.SubsidiaryAccountId;
                voucherDetail.Save();
                voucherDetail.Reload();


            }

            return ARTrade;
        }


        public VoucherHeader SaveARTradeEntry22(ARParameter app = null, bool isNotify = true, bool IsEdit = false, Session session = null)
        {
            if (session == null)
                session = new Session();

            VoucherHeader voucherHeader = null;

            //  try
            //  {

            if (app == null)
            {
                app = new ARParameter();
                // if (this.lookUpEditProvider.EditValue != null)
                //    app.ProviderId = Convert.ToInt32(lookUpEditProvider.EditValue);
                if (this.Provider != null)
                    app.ProviderId = Provider.ProviderId;
                if (this.Customer != null)
                    app.CustomerId = this.Customer.CustomerId;
                if (this.Client != null)
                    app.ClientId = this.Client.ClientId;
                if (this.Contact != null)
                    app.ContactId = this.Contact.ContactId;
                if (this.Personnel != null)
                    app.PersonnelId = this.Personnel.PersonnelId;
                if (this.Member != null)
                    app.MemberId = this.Member.MemberId;
                if (this.Branch != null)
                    app.BranchId = this.Branch.BranchId;

                app.TransactionDate = Convert.ToDateTime(dateEditTransactionDate.EditValue);
                app.TotalAmount = Convert.ToDouble(this.calcEditAmount.EditValue);
                app.Particulars = textEditParticulars.Text;
                app.DueDate = Convert.ToDateTime(dateEditDueDate.EditValue);
                if (textEditReferenceDoc.EditValue != null)
                    app.ReferenceDoc2 = textEditReferenceDoc.EditValue.ToString();
                app.ARAccountId = Convert.ToInt32(lookUpEditARAccountId.EditValue);
                app.ARConfig = arConfig;
                app.SessionUser = Enterprise.Controls.Globals.LoggedPersonnel;
            

                //app.Provider = Provider;
                // apConfig = 
            }


            XPCollection ARTrades = null;
            if (AccountsReceivableTrade.IsExist(app.ReferenceDoc, out ARTrades, hostBranchId: Enterprise.Controls.Globals.DefaultBranch.BranchId, session: session, providerId: app.ProviderId, customerId: app.CustomerId, contactId: app.ContactId, personnelId: app.PersonnelId, memberId: app.MemberId, branchId: app.BranchId, subsidiaryAccountId: app.SubsidiaryAccountId))
            {
                if (!IsEdit)
                {
                    if (isNotify)
                    {
                        string msg = "";
                        foreach (AccountsReceivableTrade ap in ARTrades)
                        {
                            string entityName = string.Empty;
                            if (app.ProviderId != null)
                                if (app.ProviderId > 0)
                                {
                                    entityName = Provider.GetByProviderId((int)app.ProviderId, session: session).ProviderName;
                                }
                            if (app.SubsidiaryAccountId != null)
                                if (app.SubsidiaryAccountId > 0)
                                {
                                    entityName = SubsidiaryAccount.GetBySubsidiaryAccountId((int)app.SubsidiaryAccountId, session: session).AccountName;
                                }
                            if (app.CustomerId != null)
                                if (app.CustomerId > 0)
                                {
                                    entityName = Customer.GetByCustomerId((int)app.CustomerId, session: session).CustomerName;
                                }
                            if (app.ClientId != null)
                                if (app.ClientId > 0)
                                {
                                    entityName = Client.GetByClientId((int)app.ClientId, session: session).ClientName;
                                }
                            if (app.ContactId != null)
                                if (app.ContactId > 0)
                                {
                                    entityName = Contact.GetByContactId((int)app.ContactId, session: session).ContactName;
                                }
                            if (app.PersonnelId != null)
                                if (app.PersonnelId > 0)
                                {
                                    entityName = Personnel.GetByPersonnelId((int)app.PersonnelId, session: session).PersonName;
                                }
                            if (app.BranchId != null)
                                if (app.BranchId > 0)
                                {
                                    entityName = Branch.GetByBranchId((int)app.BranchId, session: session).BranchName;
                                }
                            if (app.MemberId != null)
                                if (app.MemberId > 0)
                                {
                                    entityName = Member.GetByMemberId((int)app.MemberId, session: session).MemberName;
                                }
           

                            // var docNo = DocumentLog.GetByDocumentId((int)ap.DocumentId, session: session);
                            msg += "Ref: " + ap.Reference.Trim();
                            msg += ", Amount: " + string.Format("{0:n2}", ap.Amount);
                            msg += " Customer: " + entityName.ToString().Trim();
                            msg += " TransDate: " + ap.TransactionDate.ToShortDateString() + "\n";
                        }

                        // System.Windows.Forms.MessageBox.Show("Duplicate entry exist. Saving ABORTED", "Duplicate Detected", System.Windows.Forms.MessageBoxButtons.OK);
                        var dialogResult = System.Windows.Forms.MessageBox.Show(msg + "\n ABORT transaction?", "Duplicate Detected", System.Windows.Forms.MessageBoxButtons.YesNo);
                        if (dialogResult == System.Windows.Forms.DialogResult.Yes)
                            return null;

                    }
                }
            }
            
            {
                xctlVoucherHeader ctlVoucherHeader1 = new xctlVoucherHeader();

                ctlVoucherHeader1.DocCode = "ARV";
                //if (app.DocumentId != null)
                //{
                //    ctlVoucherHeader1.VoucherHeader = VoucherHeader.GetByDocumentId((int)app.DocumentId, session: session);

                //    if (ctlVoucherHeader1.VoucherHeader != null)
                //    {
                //        DocumentLog docLog = DocumentLog.GetByDocumentId((int)app.DocumentId, session: session);
                //        ctlVoucherHeader1.VoucherHeader = ctlVoucherHeader1.Save(VoucherHeader.GetByDocumentId((int)app.DocumentId), "Edit " + docLog.BranchDocNo, isValidated: true, transactionId: app.RRTransactionId, session: session);
                //        ARTrade = AccountsPayableTrade.GetByDocumentId((int)app.DocumentId, session: session);
                //        if (ARTrade == null)
                //        {
                //            voucherHeader = ctlVoucherHeader1.Save("A/P Trade Entry", true, app.RRTransactionId, session: session);
                //            ARTrade = new AccountsPayableTrade(session);
                //            ARTrade.DocumentId = voucherHeader.DocumentId;
                //        }
                //        voucherHeader = ctlVoucherHeader1.VoucherHeader;
                //    }
                //    else
                //    {
                //        voucherHeader = ctlVoucherHeader1.Save("A/P Trade Entry", true, app.RRTransactionId, session: session, ReferenceDoc1: app.ReferenceDoc, referenceDoc2: app.ReferenceDoc2);
                //        ARTrade = new AccountsPayableTrade(session);
                //        ARTrade.DocumentId = voucherHeader.DocumentId;
                //    }

                //}
                if (app.ProviderId > 0)
                {
                    ctlVoucherHeader1.ProviderId = app.ProviderId;

                    var entity = Provider.GetByProviderId((int)app.ProviderId);
                    ctlVoucherHeader1.VoucherHeaderName = entity.ProviderName;
                }
                if (app.CustomerId != null)
                    if (app.CustomerId > 0)
                    {
                        ctlVoucherHeader1.CustomerId = app.CustomerId;

                        var entity = Customer.GetByCustomerId(Convert.ToInt32(app.CustomerId), session: session);
                        ctlVoucherHeader1.VoucherHeaderName = entity.CustomerName;
                    }
                if (app.ClientId != null)
                    if (app.ClientId > 0)
                    {
                        ctlVoucherHeader1.ClientId = app.ClientId;

                        var entity = Client.GetByClientId(Convert.ToInt32(app.ClientId), session: session);
                        ctlVoucherHeader1.VoucherHeaderName = entity.ClientName;
                    }
                if (app.ContactId != null)
                    if (app.ContactId > 0)
                    {
                        ctlVoucherHeader1.ContactId = app.ContactId;

                        var entity = Contact.GetByContactId(Convert.ToInt32(app.ContactId), session: session);
                        ctlVoucherHeader1.VoucherHeaderName = entity.ContactName;
                    }
                if (app.PersonnelId != null)
                    if (app.PersonnelId > 0)
                    {
                        ctlVoucherHeader1.PersonnelId = app.PersonnelId;

                        var entity = Personnel.GetByPersonnelId(Convert.ToInt32(app.PersonnelId), session: session);
                        ctlVoucherHeader1.VoucherHeaderName = entity.PersonName;
                    }
                if (app.MemberId != null)
                    if (app.MemberId > 0)
                    {
                        ctlVoucherHeader1.MemberId = app.MemberId;

                        var entity = Member.GetByMemberId(Convert.ToInt32(app.MemberId), session: session);
                        ctlVoucherHeader1.VoucherHeaderName = entity.MemberName;
                    }

                if (app.BranchId != null)
                    if (app.BranchId > 0)
                    {
                        ctlVoucherHeader1.BranchId = app.BranchId;

                        var entity = Branch.GetByBranchId(Convert.ToInt32(app.BranchId), session: session);
                        ctlVoucherHeader1.VoucherHeaderName = entity.BranchName;
                    }

                if (app.SubsidiaryAccountId != null)
                    if (app.SubsidiaryAccountId > 0)
                    {
                        ctlVoucherHeader1.SubsidiaryAccountId = (int)app.SubsidiaryAccountId;

                        var entity = SubsidiaryAccount.GetBySubsidiaryAccountId(Convert.ToInt32(app.SubsidiaryAccountId), session: session);
                        ctlVoucherHeader1.VoucherHeaderName = entity.AccountName;
                    }

                if (app.DepartmentId != null)
                    if (app.DepartmentId > 0)
                    {
                        ctlVoucherHeader1.DepartmentId = app.DepartmentId;

                        var entity = Department.GetByDepartmentId(Convert.ToInt32(app.DepartmentId), session: session);
                        ctlVoucherHeader1.VoucherHeaderName = entity.DepartmentName;
                    }

                if (app.DivisionId != null)
                    if (app.DivisionId > 0)
                    {
                        ctlVoucherHeader1.DivisionId = app.DivisionId;

                        var entity = Division.GetByDivisionId(Convert.ToInt32(app.DivisionId), session: session);
                        ctlVoucherHeader1.VoucherHeaderName = entity.DivisionName;
                    }

                if (app.SectionId != null)
                    if (app.SectionId > 0)
                    {
                        ctlVoucherHeader1.SectionId = app.SectionId;

                        var entity = Section.GetBySectionId(Convert.ToInt32(app.SectionId), session: session);
                        ctlVoucherHeader1.VoucherHeaderName = entity.SectionName;
                    }

                ctlVoucherHeader1.TransactionDate = app.TransactionDate;

                if (app.IsFreightOnly)
                    ctlVoucherHeader1.TotalAmount = Convert.ToDouble(app.FreightInAmount);
                else
                    ctlVoucherHeader1.TotalAmount = Convert.ToDouble(app.TotalAmount);

                ctlVoucherHeader1.Tag = app.SessionUser;

                ctlVoucherHeader1.Particulars = app.Particulars;
                ctlVoucherHeader1.DocReference = app.ReferenceDoc;

                AccountsReceivableTrade ARTrade = null;
                AccountsReceivableTradeLedger ARTradeLedger = null;

                if (app.DocumentId != null)
                {
                    ctlVoucherHeader1.VoucherHeader = VoucherHeader.GetByDocumentId((int)app.DocumentId, session: session);
                    if (ctlVoucherHeader1.VoucherHeader != null)
                    {
                        DocumentLog docLog = DocumentLog.GetByDocumentId((int)app.DocumentId, session: session);
                        ctlVoucherHeader1.VoucherHeader = ctlVoucherHeader1.Save(VoucherHeader.GetByDocumentId((int)app.DocumentId), "Edit " + docLog.BranchDocNo, isValidated: true, transactionId: app.DRTransactionId, session: session, ReferenceDoc1: app.ReferenceDoc, referenceDoc2: app.ReferenceDoc2);
                       
                        ARTrade = AccountsReceivableTrade.GetByDocumentId((int)app.DocumentId, session: session);
                        if (ARTrade == null)
                        {
                            voucherHeader = ctlVoucherHeader1.Save("A/R Trade Entry", true, app.DRTransactionId, session: session, ReferenceDoc1: app.ReferenceDoc, referenceDoc2: app.ReferenceDoc2);
                            ARTrade = new AccountsReceivableTrade(session);
                            ARTrade.DocumentId = voucherHeader.DocumentId;
                            ARTrade.Reference = ((DocumentInfoView)DocumentInfoView.GetByDocumentId((int)voucherHeader.DocumentId)).DocNo;
                        }
                        voucherHeader = ctlVoucherHeader1.VoucherHeader;
                    }
                    else
                    {
                        voucherHeader = ctlVoucherHeader1.Save("A/R Trade Entry", true, app.DRTransactionId, session: session, ReferenceDoc1: app.ReferenceDoc, referenceDoc2: app.ReferenceDoc2);
                        ARTrade = new AccountsReceivableTrade(session);
                        ARTrade.DocumentId = voucherHeader.DocumentId;
                        ARTrade.Reference = ((DocumentInfoView)DocumentInfoView.GetByDocumentId((int)voucherHeader.DocumentId)).DocNo;

                    }
                }
                else
                {
                    voucherHeader = ctlVoucherHeader1.Save("A/R Trade Entry", true, app.DRTransactionId, session: session, ReferenceDoc1: app.ReferenceDoc, referenceDoc2: app.ReferenceDoc2);
                    ARTrade = new AccountsReceivableTrade(session);
                    ARTrade.DocumentId = voucherHeader.DocumentId;
                    ARTrade.Reference = ((DocumentInfoView)DocumentInfoView.GetByDocumentId((int)voucherHeader.DocumentId)).DocNo;

                }

                //  if (apConfig != null)
                //     ARTrade.AccountsReceivableConfigId = apConfig.AccountsReceivableConfigId;
         
                ARTrade.TransactionDate = voucherHeader.TransactionDate;

                if (voucherHeader.ProviderId != null)
                    ARTrade.ProviderId = voucherHeader.ProviderId;
                if (voucherHeader.CustomerId != null)
                    ARTrade.CustomerId = voucherHeader.CustomerId;
                if (voucherHeader.ClientId != null)
                    ARTrade.ClientId = voucherHeader.ClientId;
                if (voucherHeader.PersonnelId != null)
                    ARTrade.PersonnelId = voucherHeader.PersonnelId;
                if (voucherHeader.ContactId != null)
                    ARTrade.ContactId = voucherHeader.ContactId;
                if (voucherHeader.MemberId != null)
                    ARTrade.MemberId = voucherHeader.MemberId;
                if (voucherHeader.BranchId != null)
                    ARTrade.BranchId = voucherHeader.BranchId;
                if (voucherHeader.SubsidiaryAccountId != null)
                    ARTrade.SubsidiaryAccountId = voucherHeader.SubsidiaryAccountId;

                ARTrade.IsCancelled = false;

                if (app.ARConfig != null)
                {
                    ARTrade.AccountsReceivableConfigId = Convert.ToInt32(app.ARConfig.AccountsReceivableConfigId);
                    ARTrade.AccountId = Convert.ToInt32(app.ARConfig.CreditAccountId);
                }
                if (app.IsFreightOnly)
                {
                    ARTrade.Amount = app.FreightInAmount;
                    ARTrade.AccountId = Convert.ToInt32(app.FreightIncomeAccountId);
                }
                else
                    ARTrade.Amount = Convert.ToDecimal(app.TotalAmount) + app.FreightInAmount;

                ARTrade.Balance = ARTrade.Amount;

                ARTrade.DueDate = app.DueDate;

                if (app.ReferenceDoc != null)
                {
                    ARTrade.Reference = app.ReferenceDoc;
                }
                if (app.ReferenceDoc2 != null)
                {
                    ARTrade.CustomerReference = app.ReferenceDoc2;
                }

                if (app.SalesHeaderId > 0)
                {
                    ARTrade.SalesHeaderId = app.SalesHeaderId;
                    if (app.SalesHeader == null)
                    {
                        app.SalesHeader = SalesHeader.GetBySalesHeaderId(app.SalesHeaderId);
                    }
                    app.SalesHeader.VoucherId = voucherHeader.VoucherId;
                    app.SalesHeader.Save();
                    app.SalesHeader.Reload();

                }

                ARTrade.HostBranchId = Enterprise.Controls.Globals.DefaultBranch.BranchId;
                ARTrade.Save();
                ARTrade.Reload();

                //Create A/R Ledger
                if (app.DocumentId != null)
                {
                    ARTradeLedger = AccountsReceivableTradeLedger.GetByDocumentId((int)app.DocumentId, session: session);
                    if (ARTradeLedger == null)
                    {
                        ARTradeLedger = new AccountsReceivableTradeLedger(session);
                        ARTradeLedger.AccountReceivableId = ARTrade.AccountsReceivableId;
                        ARTradeLedger.DocumentId = ARTrade.DocumentId;
                    }
                }
                else
                {
                    ARTradeLedger = new AccountsReceivableTradeLedger(session);
                    ARTradeLedger.AccountReceivableId = ARTrade.AccountsReceivableId;
                    ARTradeLedger.DocumentId = ARTrade.DocumentId;
                }


                if (voucherHeader.ProviderId != null)
                    ARTradeLedger.ProviderId = voucherHeader.ProviderId;
                if (voucherHeader.CustomerId != null)
                    ARTradeLedger.CustomerId = voucherHeader.CustomerId;
                if (voucherHeader.ClientId != null)
                    ARTradeLedger.ClientId = voucherHeader.ClientId;
                if (voucherHeader.ContactId != null)
                    ARTradeLedger.ContactId = voucherHeader.ContactId;
                if (voucherHeader.PersonnelId != null)
                    ARTradeLedger.PersonnelId = voucherHeader.PersonnelId;
                if (voucherHeader.MemberId != null)
                    ARTradeLedger.MemberId = voucherHeader.MemberId;
                if (voucherHeader.BranchId != null)
                    ARTradeLedger.BranchId = voucherHeader.BranchId;
                if (voucherHeader.DepartmentId != null)
                    ARTradeLedger.DepartmentId = voucherHeader.DepartmentId;
                if (voucherHeader.DivisionId != null)
                    ARTradeLedger.DivisionId = voucherHeader.DivisionId;
                if (voucherHeader.SectionId != null)
                    ARTradeLedger.SectionId = voucherHeader.SectionId;

                ARTradeLedger.TransactionDate = voucherHeader.TransactionDate;
                ARTradeLedger.AccountId = ARTrade.AccountId;
                ARTradeLedger.VoucherId = voucherHeader.VoucherId;
                ARTradeLedger.Debit = Convert.ToDecimal(app.TotalAmount) + app.FreightInAmount;
                if (app.IsFreightOnly)
                    ARTradeLedger.Debit = app.FreightInAmount;

                ARTradeLedger.AccountId = app.ARAccountId;
                if (app.ReferenceDoc != null)
                    ARTradeLedger.ReferenceDoc = ARTrade.Reference.Trim();
                if (app.Particulars != null)
                    ARTradeLedger.Remarks = app.Particulars;
                ARTradeLedger.Save();
                ARTradeLedger.Reload();

                //if document exist
                if (app.DocumentId != null)
                {
                    var voucherDetails = VoucherDetail.GetByVoucherId(voucherHeader.VoucherId, session: session);
                    foreach (VoucherDetail vDetail in voucherDetails)
                    {
                        if (vDetail.Debit > 0)
                        {
                            if (voucherHeader.ProviderId != null)
                                vDetail.ProviderId = voucherHeader.ProviderId;
                            if (voucherHeader.CustomerId != null)
                                vDetail.CustomerId = voucherHeader.CustomerId;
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
                            if (voucherHeader.SubsidiaryAccountId != null)
                                vDetail.SubsidiaryAccountId = voucherHeader.SubsidiaryAccountId;
                            if (voucherHeader.DepartmentId != null)
                                vDetail.DepartmentId = voucherHeader.DepartmentId;
                            if (voucherHeader.DivisionId != null)
                                vDetail.DivisionId = voucherHeader.DivisionId;
                            if (voucherHeader.SectionId != null)
                                vDetail.SectionId = voucherHeader.SectionId;

                            vDetail.VoucherId = voucherHeader.VoucherId;
                            vDetail.TransactionDate = voucherHeader.TransactionDate;
                            vDetail.IsCancelled = false;
                            vDetail.Debit = Convert.ToDecimal(ARTrade.Amount);
                            vDetail.Credit = 0;
                            vDetail.AccountId = app.ARConfig.DebitAccountId;
                            if (app.AR_Remarks != null)
                                vDetail.Remarks = app.AR_Remarks;
                            vDetail.Save();
                            vDetail.Reload();
                            Enterprise.Controls.xctlAccountDetails.UpdateOtherLedgers(ref voucherHeader, vDetail, app.ReferenceDoc, app.Particulars, session: session);

                        }
                        if (Math.Abs(vDetail.Credit) > 0)
                        {
                            if (vDetail.AccountId == app.VAT_OutputAccountId)
                            {
                                vDetail.Debit = 0;
                                if (voucherHeader.ProviderId != null)
                                    vDetail.ProviderId = voucherHeader.ProviderId;
                                if (voucherHeader.CustomerId != null)
                                    vDetail.CustomerId = voucherHeader.CustomerId;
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
                                if (voucherHeader.SubsidiaryAccountId != null)
                                    vDetail.SubsidiaryAccountId = voucherHeader.SubsidiaryAccountId;
                                if (voucherHeader.DepartmentId != null)
                                    vDetail.DepartmentId = voucherHeader.DepartmentId;
                                if (voucherHeader.DivisionId != null)
                                    vDetail.DivisionId = voucherHeader.DivisionId;
                                if (voucherHeader.SectionId != null)
                                    vDetail.SectionId = voucherHeader.SectionId;

                                vDetail.Credit = Convert.ToDecimal(app.VAT_OutputAmount);

                                // vDetail.AccountId = (int) app.VAT_OutputAccountId;
                                // vDetail.AccountsReceivableConfigId = app.ARConfig.AccountsReceivableConfigId;
                                // vDetail.AccountsReceivableId = ARTrade.AccountsReceivableId;

                                vDetail.Save();
                                vDetail.Reload();
                                Enterprise.Controls.xctlAccountDetails.UpdateOtherLedgers(ref voucherHeader, vDetail, app.ReferenceDoc, app.Particulars, session: session);
                            }
                            if (vDetail.AccountId == app.ARConfig.CreditAccountId)
                            {
                                vDetail.Debit = 0;
                                if (voucherHeader.ProviderId != null)
                                    vDetail.ProviderId = voucherHeader.ProviderId;
                                if (voucherHeader.CustomerId != null)
                                    vDetail.CustomerId = voucherHeader.CustomerId;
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
                                if (voucherHeader.SubsidiaryAccountId != null)
                                    vDetail.SubsidiaryAccountId = voucherHeader.SubsidiaryAccountId;
                                if (voucherHeader.DepartmentId != null)
                                    vDetail.DepartmentId = voucherHeader.DepartmentId;
                                if (voucherHeader.DivisionId != null)
                                    vDetail.DivisionId = voucherHeader.DivisionId;
                                if (voucherHeader.SectionId != null)
                                    vDetail.SectionId = voucherHeader.SectionId;

                                vDetail.Credit = Convert.ToDecimal(ARTrade.Amount - app.VAT_OutputAmount);
                                //vDetail.AccountId = app.ARConfig.CreditAccountId;
                                vDetail.AccountsReceivableConfigId = app.ARConfig.AccountsReceivableConfigId;
                                vDetail.AccountsReceivableId = ARTrade.AccountsReceivableId;
                                vDetail.Save();
                                vDetail.Reload();
                                Enterprise.Controls.xctlAccountDetails.UpdateOtherLedgers(ref voucherHeader, vDetail, app.ReferenceDoc, app.Particulars, session: session);
                            }

                        }
                    }

                }
                //if new document
                else
                {
                    VoucherDetail voucherDetail = null;
                
                    voucherDetail = new VoucherDetail();
                    if (voucherHeader.ProviderId != null)
                        voucherDetail.ProviderId = voucherHeader.ProviderId;
                    if (voucherHeader.CustomerId != null)
                        voucherDetail.CustomerId = voucherHeader.CustomerId;
                    if (voucherHeader.ClientId != null)
                        voucherDetail.ClientId = voucherHeader.ClientId;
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
                    if (voucherHeader.DepartmentId != null)
                        voucherDetail.DepartmentId = voucherHeader.DepartmentId;
                    if (voucherHeader.DivisionId != null)
                        voucherDetail.DivisionId = voucherHeader.DivisionId;
                    if (voucherHeader.SectionId != null)
                        voucherDetail.SectionId = voucherHeader.SectionId;

                    voucherDetail.VoucherId = voucherHeader.VoucherId;
                    voucherDetail.AccountId = app.ARConfig.DebitAccountId;
                    voucherDetail.Debit = Convert.ToDecimal(app.TotalAmount) + app.FreightInAmount;
                    if (app.IsFreightOnly)
                        voucherDetail.Debit = app.FreightInAmount;

                    voucherDetail.AccountsReceivableId = ARTrade.AccountsReceivableId;
                    voucherDetail.AccountsReceivableConfigId = app.ARConfig.AccountsReceivableConfigId;

                    voucherDetail.TransactionDate = voucherHeader.TransactionDate;
                    voucherDetail.Save();
                    voucherDetail.Reload();

                    Enterprise.Controls.xctlAccountDetails.UpdateOtherLedgers(ref voucherHeader, voucherDetail, app.ReferenceDoc, app.Particulars, session: session);

                    if (app.VAT_OutputAmount > 0)
                    {
                        voucherDetail = new VoucherDetail();
                        if (voucherHeader.ProviderId != null)
                            voucherDetail.ProviderId = voucherHeader.ProviderId;
                        if (voucherHeader.CustomerId != null)
                            voucherDetail.CustomerId = voucherHeader.CustomerId;
                        if (voucherHeader.ClientId != null)
                            voucherDetail.ClientId = voucherHeader.ClientId;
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
                        if (voucherHeader.DepartmentId != null)
                            voucherDetail.DepartmentId = voucherHeader.DepartmentId;
                        if (voucherHeader.DivisionId != null)
                            voucherDetail.DivisionId = voucherHeader.DivisionId;
                        if (voucherHeader.SectionId != null)
                            voucherDetail.SectionId = voucherHeader.SectionId;
                        voucherDetail.VoucherId = voucherHeader.VoucherId;
                        voucherDetail.AccountId = (int)app.VAT_OutputAccountId;
                        voucherDetail.Credit = Convert.ToDecimal(app.VAT_OutputAmount);
                        if (app.VAT_OutputRemarks != null)
                            voucherDetail.Remarks = app.VAT_OutputRemarks;
                        //  voucherDetail.AccountsReceivableId = ARTrade.AccountsReceivableId;
                        voucherDetail.AccountsReceivableConfigId = app.ARConfig.AccountsReceivableConfigId;

                        voucherDetail.TransactionDate = voucherHeader.TransactionDate;
                        voucherDetail.Save();
                        voucherDetail.Reload();
                        Enterprise.Controls.xctlAccountDetails.UpdateOtherLedgers(ref voucherHeader, voucherDetail, app.ReferenceDoc, app.Particulars, session: session);


                    }

                    if (app.FreightInAmount > 0)
                    {
                        voucherDetail = new VoucherDetail();
                        voucherDetail.VoucherId = voucherHeader.VoucherId;
                        voucherDetail.AccountId = (int)app.FreightIncomeAccountId;
                        voucherDetail.Credit = Convert.ToDecimal(app.FreightInAmount);
                        if (voucherHeader.ProviderId != null)
                            voucherDetail.ProviderId = voucherHeader.ProviderId;
                        if (voucherHeader.CustomerId != null)
                            voucherDetail.CustomerId = voucherHeader.CustomerId;
                        if (voucherHeader.ClientId != null)
                            voucherDetail.ClientId = voucherHeader.ClientId;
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
                        if (voucherHeader.DepartmentId != null)
                            voucherDetail.DepartmentId = voucherHeader.DepartmentId;
                        if (voucherHeader.DivisionId != null)
                            voucherDetail.DivisionId = voucherHeader.DivisionId;
                        if (voucherHeader.SectionId != null)
                            voucherDetail.SectionId = voucherHeader.SectionId;

                        voucherDetail.TransactionDate = voucherHeader.TransactionDate;
                        if (app.VAT_OutputRemarks != null)
                            voucherDetail.Remarks = app.VAT_OutputRemarks;
                        voucherDetail.AccountsReceivableId = ARTrade.AccountsReceivableId;
                        voucherDetail.AccountsReceivableConfigId = app.ARConfig.AccountsReceivableConfigId;

                        voucherDetail.Save();
                        voucherDetail.Reload();
                        Enterprise.Controls.xctlAccountDetails.UpdateOtherLedgers(ref voucherHeader, voucherDetail, app.ReferenceDoc, app.Particulars, session: session);


                    }

                    if (!app.IsFreightOnly)
                    {
                        voucherDetail = null;

                        voucherDetail = new VoucherDetail();
                        voucherDetail.VoucherId = voucherHeader.VoucherId;
                        voucherDetail.AccountId = app.ARConfig.CreditAccountId;
                        voucherDetail.Credit = Convert.ToDecimal(app.TotalAmount)-Convert.ToDecimal(app.VAT_OutputAmount);

                        if (voucherHeader.ProviderId != null)
                            voucherDetail.ProviderId = voucherHeader.ProviderId;
                        if (voucherHeader.CustomerId != null)
                            voucherDetail.CustomerId = voucherHeader.CustomerId;
                        if (voucherHeader.ClientId != null)
                            voucherDetail.ClientId = voucherHeader.ClientId;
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
                        if (voucherHeader.DepartmentId != null)
                            voucherDetail.DepartmentId = voucherHeader.DepartmentId;
                        if (voucherHeader.DivisionId != null)
                            voucherDetail.DivisionId = voucherHeader.DivisionId;
                        if (voucherHeader.SectionId != null)
                            voucherDetail.SectionId = voucherHeader.SectionId;

                        voucherDetail.TransactionDate = voucherHeader.TransactionDate;

                        voucherDetail.AccountsReceivableId = ARTrade.AccountsReceivableId;
                        voucherDetail.AccountsReceivableConfigId = app.ARConfig.AccountsReceivableConfigId;

                        if (app.AR_Remarks != null)
                            voucherDetail.Remarks = app.AR_Remarks;

                        voucherDetail.Save();
                        voucherDetail.Reload();
                        Enterprise.Controls.xctlAccountDetails.UpdateOtherLedgers(ref voucherHeader, voucherDetail, app.ReferenceDoc, app.Particulars, session: session);

                    }

                }


                /*

                ProviderLedger lastEntry = new ProviderLedger();

                // int subCount = ProviderSubsidiaryAccount.CountProviderSubsidiaryAccountByProviderId((int)ARTrade.ProviderId, app.ARTradeConfig.CreditAccountId);
                ProviderSubsidiaryAccount ProviderSubAccount = null;
                // if (subCount >= 1)
                // // {
                // if (apConfig!=null)
                //        ProviderSubAccount = ProviderSubsidiaryAccount.GetProviderSubsidiaryAccountByProviderIdAndAccountId((int)ARTrade.ProviderId, apConfig.CreditAccountId);
                //    if (app.ARTradeConfig!=null)
                ProviderSubAccount = ProviderSubsidiaryAccount.GetProviderSubsidiaryAccountByProviderIdAndAccountId((int)ARTrade.ProviderId, app.ARTradeConfig.CreditAccountId);

                if (ProviderSubAccount.ProviderLedgerId > 0)
                {
                    lastEntry = lastEntry.Load(Convert.ToInt32(ProviderSubAccount.ProviderLedgerId));
                }
                else
                {
                    if (provider.LastProviderLedgerId != null)
                        lastEntry = lastEntry.Load(Convert.ToInt32(provider.LastProviderLedgerId));
                    else
                        lastEntry = null;
                }
                //  }

                //else
                //{
                //    if (provider.LastProviderLedgerId > 0)
                //    {
                //        lastEntry = lastEntry.Load(Convert.ToInt32(provider.LastProviderLedgerId));
                //    }
                //}

                //if (app.Provider.LastProviderLedgerId != null)
                //{
                //    lastEntry = lastEntry.Load(Convert.ToInt32(app.Provider.LastProviderLedgerId));
                //}
                ProviderLedger providerLedger = null;
                if (app.DocumentId != null)
                {
                    lastEntry = null;
                    providerLedger = ProviderLedger.GetByDocumentId((int)app.DocumentId);
                    if (providerLedger != null)
                        if (providerLedger.LastProviderLedgerId > 0)
                            lastEntry = lastEntry.Load(Convert.ToInt32(providerLedger.LastProviderLedgerId));


                }
                else
                {
                    providerLedger = new ProviderLedger();
                    providerLedger.DocumentId = voucherHeader.DocumentId;
                }

                providerLedger.ProviderId = app.ProviderId;
                providerLedger.TransactionDate = voucherHeader.TransactionDate;
                providerLedger.DocReference = ARTrade.Reference;
                if (app.Particulars != null)
                    providerLedger.Remarks += app.Particulars;

                if (lastEntry != null)
                {
                    providerLedger.PreviousBalance = lastEntry.CurrentBalance;
                }
                providerLedger.AccountId = app.ARTradeConfig.CreditAccountId;
                providerLedger.Credit = ARTrade.Amount;
                providerLedger.CurrentBalance = providerLedger.PreviousBalance + providerLedger.Credit;
                providerLedger.Posted = DateTime.Now;
                providerLedger.PostedBy = app.SessionUser.PersonnelId;

                if (lastEntry != null)
                {
                    // if (providerLedger.LastProviderLedgerId != 0)
                    providerLedger.LastProviderLedgerId = lastEntry.ProviderLedgerId;
                }
                providerLedger.Save();

                if (app.DocumentId != null)
                {
                    //Update Ledger downwards
                    ProviderLedger.UpdateProviderLedgerBalance(providerLedger);
                }
                else
                {
                    if (ProviderSubAccount != null)
                    {
                        ProviderSubAccount.ProviderLedgerId = providerLedger.ProviderLedgerId;

                        ProviderSubAccount.Save();
                    }

                    ProviderSubAccount = null;

                    app.Provider.LastProviderLedgerId = providerLedger.ProviderLedgerId;
                    app.Provider.Save();
                }


                */ 
       
                ctlVoucherHeader1.Dispose();

            }


            return voucherHeader;

            //}
            //catch (Exception err)
            //{
            //    Enterprise.Controls.Globals.LogError(err);
            //    MessageBox.Show(err.Message + " Transaction Aborted");
            //}
        }



        public VoucherHeader SaveARTradeEntry2(ARParameter app = null, bool isNotify = true, bool IsEdit = false, Session session = null)
        {
            if (session == null)
                session = new Session();

            VoucherHeader voucherHeader = null;

            //  try
            //  {

            if (app == null)
            {
                app = new ARParameter();
                // if (this.lookUpEditProvider.EditValue != null)
                //    app.ProviderId = Convert.ToInt32(lookUpEditProvider.EditValue);
                if (this.Provider != null)
                    app.ProviderId = Provider.ProviderId;
                if (this.Customer != null)
                    app.CustomerId = this.Customer.CustomerId;
                if (this.Client != null)
                    app.ClientId = this.Client.ClientId;
                if (this.Contact != null)
                    app.ContactId = this.Contact.ContactId;
                if (this.Personnel != null)
                    app.PersonnelId = this.Personnel.PersonnelId;
                if (this.Member != null)
                    app.MemberId = this.Member.MemberId;
                if (this.Branch != null)
                    app.BranchId = this.Branch.BranchId;


                #region "Set Entity Assignment Info"
                if (this.CustomerId != null)
                    if (this.CustomerId > 0)
                    {
                        app.CustomerId = this.CustomerId;
                        app.ReferenceDoc += "-" + this.Customer.CustomerName + this.ReferenceDoc != null ? (" " + this.ReferenceDoc) : "";
                    }
                if (this.ContactId != null)
                    if (this.ContactId > 0)
                    {
                        app.ContactId = this.ContactId;
                        app.ReferenceDoc += "-" + this.Contact.ContactName + this.ReferenceDoc != null ? (" " + this.ReferenceDoc) : "";
                    }
                if (this.PersonnelId != null)
                    if (this.PersonnelId > 0)
                    {
                        app.PersonnelId = this.PersonnelId;
                        app.ReferenceDoc += "-" + this.Personnel.PersonName + this.ReferenceDoc != null ? (" " + this.ReferenceDoc) : "";
                    }
                if (this.MemberId != null)
                    if (this.MemberId > 0)
                    {
                        app.MemberId = this.MemberId;
                        app.ReferenceDoc += "-" + this.Member.MemberName + this.ReferenceDoc != null ? (" " + this.ReferenceDoc) : "";
                    }
                if (this.BranchId != null)
                    if (this.BranchId > 0)
                    {
                        app.BranchId = this.BranchId;
                        app.ReferenceDoc += "-" + this.Branch.BranchCode + this.ReferenceDoc != null ? (" " + this.ReferenceDoc) : "";
                    }
                if (this.ClientId != null)
                    if (this.ClientId > 0)
                    {
                        app.ClientId = this.ClientId;
                        app.ReferenceDoc += "-" + this.Client.ClientName + this.ReferenceDoc != null ? (" " + this.ReferenceDoc) : "";
                    }
                if (this.SubsidiaryAccountId != null)
                    if (this.SubsidiaryAccountId > 0)
                    {
                        app.SubsidiaryAccountId = this.SubsidiaryAccountId;
                        app.ReferenceDoc += "-" + this.SubsidiaryAccount.AccountName + this.ReferenceDoc != null ? (" " + this.ReferenceDoc) : "";
                    }

                if (this.DepartmentId != null)
                    if (this.DepartmentId > 0)
                    {
                        app.DepartmentId = this.DepartmentId;
                        app.ReferenceDoc += "-" + this.Department.DepartmentName + this.ReferenceDoc != null ? (" " + this.ReferenceDoc) : "";
                    }

                if (this.DivisionId != null)
                    if (this.DivisionId > 0)
                    {
                        app.DivisionId = this.DivisionId;
                        app.ReferenceDoc += "-" + this.Division.DivisionName + this.ReferenceDoc != null ? (" " + this.ReferenceDoc) : "";
                    }

                if (this.SectionId != null)
                    if (this.SectionId > 0)
                    {
                        app.SectionId = this.SectionId;
                        app.ReferenceDoc += "-" + this.Section.SectionName + this.ReferenceDoc != null ? (" " + this.ReferenceDoc) : "";
                    }
                #endregion "Set Entity Assignment Based on RR Header Info"


                app.TransactionDate = Convert.ToDateTime(dateEditTransactionDate.EditValue);
                app.TotalAmount = Convert.ToDouble(this.calcEditAmount.EditValue);
                app.Particulars = textEditParticulars.Text;
                app.DueDate = Convert.ToDateTime(dateEditDueDate.EditValue);
                if (textEditReferenceDoc.EditValue != null)
                    app.ReferenceDoc2 = textEditReferenceDoc.EditValue.ToString();
                app.ARAccountId = Convert.ToInt32(lookUpEditARAccountId.EditValue);
                app.ARConfig = arConfig;
                app.SessionUser = Enterprise.Controls.Globals.LoggedPersonnel;
                app.VAT_OutputAccountId = Enterprise.Controls.Globals.CompanyAccountSetup.VAT_OutputId;


                //app.Provider = Provider;
                // apConfig = 
            }

            /*
            XPCollection ARTrades = null;
            if (AccountsReceivableTrade.IsExist(app.ReferenceDoc, out ARTrades, hostBranchId: Enterprise.Controls.Globals.DefaultBranch.BranchId, session: session, providerId: app.ProviderId, customerId: app.CustomerId, contactId: app.ContactId, personnelId: app.PersonnelId, memberId: app.MemberId, branchId: app.BranchId, subsidiaryAccountId: app.SubsidiaryAccountId))
            {
                if (!IsEdit)
                {
                    if (isNotify)
                    {
                        string msg = "";
                        foreach (AccountsReceivableTrade ap in ARTrades)
                        {
                            string entityName = string.Empty;
                            if (app.ProviderId != null)
                                if (app.ProviderId > 0)
                                {
                                    entityName = Provider.GetByProviderId((int)app.ProviderId, session: session).ProviderName;
                                }
                            if (app.SubsidiaryAccountId != null)
                                if (app.SubsidiaryAccountId > 0)
                                {
                                    entityName = SubsidiaryAccount.GetBySubsidiaryAccountId((int)app.SubsidiaryAccountId, session: session).AccountName;
                                }
                            if (app.CustomerId != null)
                                if (app.CustomerId > 0)
                                {
                                    entityName = Customer.GetByCustomerId((int)app.CustomerId, session: session).CustomerName;
                                }
                            if (app.ClientId != null)
                                if (app.ClientId > 0)
                                {
                                    entityName = Client.GetByClientId((int)app.ClientId, session: session).ClientName;
                                }
                            if (app.ContactId != null)
                                if (app.ContactId > 0)
                                {
                                    entityName = Contact.GetByContactId((int)app.ContactId, session: session).ContactName;
                                }
                            if (app.PersonnelId != null)
                                if (app.PersonnelId > 0)
                                {
                                    entityName = Personnel.GetByPersonnelId((int)app.PersonnelId, session: session).PersonName;
                                }
                            if (app.BranchId != null)
                                if (app.BranchId > 0)
                                {
                                    entityName = Branch.GetByBranchId((int)app.BranchId, session: session).BranchName;
                                }
                            if (app.MemberId != null)
                                if (app.MemberId > 0)
                                {
                                    entityName = Member.GetByMemberId((int)app.MemberId, session: session).MemberName;
                                }


                            // var docNo = DocumentLog.GetByDocumentId((int)ap.DocumentId, session: session);
                            msg += "Ref: " + ap.Reference.Trim();
                            msg += ", Amount: " + string.Format("{0:n2}", ap.Amount);
                            msg += " Customer: " + entityName.ToString().Trim();
                            msg += " TransDate: " + ap.TransactionDate.ToShortDateString() + "\n";
                        }

                        // System.Windows.Forms.MessageBox.Show("Duplicate entry exist. Saving ABORTED", "Duplicate Detected", System.Windows.Forms.MessageBoxButtons.OK);
                        var dialogResult = System.Windows.Forms.MessageBox.Show(msg + "\n ABORT transaction?", "Duplicate Detected", System.Windows.Forms.MessageBoxButtons.YesNo);
                        if (dialogResult == System.Windows.Forms.DialogResult.Yes)
                            return null;

                    }
                }
            }

            {
                xctlVoucherHeader ctlVoucherHeader1 = new xctlVoucherHeader();

                ctlVoucherHeader1.DocCode = "ARV";
                //if (app.DocumentId != null)
                //{
                //    ctlVoucherHeader1.VoucherHeader = VoucherHeader.GetByDocumentId((int)app.DocumentId, session: session);

                //    if (ctlVoucherHeader1.VoucherHeader != null)
                //    {
                //        DocumentLog docLog = DocumentLog.GetByDocumentId((int)app.DocumentId, session: session);
                //        ctlVoucherHeader1.VoucherHeader = ctlVoucherHeader1.Save(VoucherHeader.GetByDocumentId((int)app.DocumentId), "Edit " + docLog.BranchDocNo, isValidated: true, transactionId: app.RRTransactionId, session: session);
                //        ARTrade = AccountsPayableTrade.GetByDocumentId((int)app.DocumentId, session: session);
                //        if (ARTrade == null)
                //        {
                //            voucherHeader = ctlVoucherHeader1.Save("A/P Trade Entry", true, app.RRTransactionId, session: session);
                //            ARTrade = new AccountsPayableTrade(session);
                //            ARTrade.DocumentId = voucherHeader.DocumentId;
                //        }
                //        voucherHeader = ctlVoucherHeader1.VoucherHeader;
                //    }
                //    else
                //    {
                //        voucherHeader = ctlVoucherHeader1.Save("A/P Trade Entry", true, app.RRTransactionId, session: session, ReferenceDoc1: app.ReferenceDoc, referenceDoc2: app.ReferenceDoc2);
                //        ARTrade = new AccountsPayableTrade(session);
                //        ARTrade.DocumentId = voucherHeader.DocumentId;
                //    }

                //}
                if (app.ProviderId > 0)
                {
                    ctlVoucherHeader1.ProviderId = app.ProviderId;

                    var entity = Provider.GetByProviderId((int)app.ProviderId);
                    ctlVoucherHeader1.VoucherHeaderName = entity.ProviderName;
                }
                if (app.CustomerId != null)
                    if (app.CustomerId > 0)
                    {
                        ctlVoucherHeader1.CustomerId = app.CustomerId;

                        var entity = Customer.GetByCustomerId(Convert.ToInt32(app.CustomerId), session: session);
                        ctlVoucherHeader1.VoucherHeaderName = entity.CustomerName;
                    }
                if (app.ClientId != null)
                    if (app.ClientId > 0)
                    {
                        ctlVoucherHeader1.ClientId = app.ClientId;

                        var entity = Client.GetByClientId(Convert.ToInt32(app.ClientId), session: session);
                        ctlVoucherHeader1.VoucherHeaderName = entity.ClientName;
                    }
                if (app.ContactId != null)
                    if (app.ContactId > 0)
                    {
                        ctlVoucherHeader1.ContactId = app.ContactId;

                        var entity = Contact.GetByContactId(Convert.ToInt32(app.ContactId), session: session);
                        ctlVoucherHeader1.VoucherHeaderName = entity.ContactName;
                    }
                if (app.PersonnelId != null)
                    if (app.PersonnelId > 0)
                    {
                        ctlVoucherHeader1.PersonnelId = app.PersonnelId;

                        var entity = Personnel.GetByPersonnelId(Convert.ToInt32(app.PersonnelId), session: session);
                        ctlVoucherHeader1.VoucherHeaderName = entity.PersonName;
                    }
                if (app.MemberId != null)
                    if (app.MemberId > 0)
                    {
                        ctlVoucherHeader1.MemberId = app.MemberId;

                        var entity = Member.GetByMemberId(Convert.ToInt32(app.MemberId), session: session);
                        ctlVoucherHeader1.VoucherHeaderName = entity.MemberName;
                    }

                if (app.BranchId != null)
                    if (app.BranchId > 0)
                    {
                        ctlVoucherHeader1.BranchId = app.BranchId;

                        var entity = Branch.GetByBranchId(Convert.ToInt32(app.BranchId), session: session);
                        ctlVoucherHeader1.VoucherHeaderName = entity.BranchName;
                    }

                if (app.SubsidiaryAccountId != null)
                    if (app.SubsidiaryAccountId > 0)
                    {
                        ctlVoucherHeader1.SubsidiaryAccountId = (int)app.SubsidiaryAccountId;

                        var entity = SubsidiaryAccount.GetBySubsidiaryAccountId(Convert.ToInt32(app.SubsidiaryAccountId), session: session);
                        ctlVoucherHeader1.VoucherHeaderName = entity.AccountName;
                    }

                if (app.DepartmentId != null)
                    if (app.DepartmentId > 0)
                    {
                        ctlVoucherHeader1.DepartmentId = app.DepartmentId;

                        var entity = Department.GetByDepartmentId(Convert.ToInt32(app.DepartmentId), session: session);
                        ctlVoucherHeader1.VoucherHeaderName = entity.DepartmentName;
                    }

                if (app.DivisionId != null)
                    if (app.DivisionId > 0)
                    {
                        ctlVoucherHeader1.DivisionId = app.DivisionId;

                        var entity = Division.GetByDivisionId(Convert.ToInt32(app.DivisionId), session: session);
                        ctlVoucherHeader1.VoucherHeaderName = entity.DivisionName;
                    }

                if (app.SectionId != null)
                    if (app.SectionId > 0)
                    {
                        ctlVoucherHeader1.SectionId = app.SectionId;

                        var entity = Section.GetBySectionId(Convert.ToInt32(app.SectionId), session: session);
                        ctlVoucherHeader1.VoucherHeaderName = entity.SectionName;
                    }

                ctlVoucherHeader1.TransactionDate = app.TransactionDate;

                if (app.IsFreightOnly)
                    ctlVoucherHeader1.TotalAmount = Convert.ToDouble(app.FreightInAmount);
                else
                    ctlVoucherHeader1.TotalAmount = Convert.ToDouble(app.TotalAmount);

                ctlVoucherHeader1.Tag = app.SessionUser;

                ctlVoucherHeader1.Particulars = app.Particulars;
                ctlVoucherHeader1.DocReference = app.ReferenceDoc;

                AccountsReceivableTrade ARTrade = null;
                AccountsReceivableTradeLedger ARTradeLedger = null;

                if (app.DocumentId != null)
                {
                    ctlVoucherHeader1.VoucherHeader = VoucherHeader.GetByDocumentId((int)app.DocumentId, session: session);
                    if (ctlVoucherHeader1.VoucherHeader != null)
                    {
                        DocumentLog docLog = DocumentLog.GetByDocumentId((int)app.DocumentId, session: session);
                        ctlVoucherHeader1.VoucherHeader = ctlVoucherHeader1.Save(VoucherHeader.GetByDocumentId((int)app.DocumentId), "Edit " + docLog.BranchDocNo, isValidated: true, transactionId: app.DRTransactionId, session: session, ReferenceDoc1: app.ReferenceDoc, referenceDoc2: app.ReferenceDoc2);

                        ARTrade = AccountsReceivableTrade.GetByDocumentId((int)app.DocumentId, session: session);
                        if (ARTrade == null)
                        {
                            voucherHeader = ctlVoucherHeader1.Save("A/R Trade Entry", true, app.DRTransactionId, session: session, ReferenceDoc1: app.ReferenceDoc, referenceDoc2: app.ReferenceDoc2);
                            ARTrade = new AccountsReceivableTrade(session);
                            ARTrade.DocumentId = voucherHeader.DocumentId;
                            ARTrade.Reference = ((DocumentInfoView)DocumentInfoView.GetByDocumentId((int)voucherHeader.DocumentId)).DocNo;
                        }
                        voucherHeader = ctlVoucherHeader1.VoucherHeader;
                    }
                    else
                    {
                        voucherHeader = ctlVoucherHeader1.Save("A/R Trade Entry", true, app.DRTransactionId, session: session, ReferenceDoc1: app.ReferenceDoc, referenceDoc2: app.ReferenceDoc2);
                        ARTrade = new AccountsReceivableTrade(session);
                        ARTrade.DocumentId = voucherHeader.DocumentId;
                        ARTrade.Reference = ((DocumentInfoView)DocumentInfoView.GetByDocumentId((int)voucherHeader.DocumentId)).DocNo;

                    }
                }
                else
                {
                    voucherHeader = ctlVoucherHeader1.Save("A/R Trade Entry", true, app.DRTransactionId, session: session, ReferenceDoc1: app.ReferenceDoc, referenceDoc2: app.ReferenceDoc2);
                    ARTrade = new AccountsReceivableTrade(session);
                    ARTrade.DocumentId = voucherHeader.DocumentId;
                    ARTrade.Reference = ((DocumentInfoView)DocumentInfoView.GetByDocumentId((int)voucherHeader.DocumentId)).DocNo;

                }

                //  if (apConfig != null)
                //     ARTrade.AccountsReceivableConfigId = apConfig.AccountsReceivableConfigId;

                ARTrade.TransactionDate = voucherHeader.TransactionDate;

                if (voucherHeader.ProviderId != null)
                    ARTrade.ProviderId = voucherHeader.ProviderId;
                if (voucherHeader.CustomerId != null)
                    ARTrade.CustomerId = voucherHeader.CustomerId;
                if (voucherHeader.ClientId != null)
                    ARTrade.ClientId = voucherHeader.ClientId;
                if (voucherHeader.PersonnelId != null)
                    ARTrade.PersonnelId = voucherHeader.PersonnelId;
                if (voucherHeader.ContactId != null)
                    ARTrade.ContactId = voucherHeader.ContactId;
                if (voucherHeader.MemberId != null)
                    ARTrade.MemberId = voucherHeader.MemberId;
                if (voucherHeader.BranchId != null)
                    ARTrade.BranchId = voucherHeader.BranchId;
                if (voucherHeader.SubsidiaryAccountId != null)
                    ARTrade.SubsidiaryAccountId = voucherHeader.SubsidiaryAccountId;

                ARTrade.IsCancelled = false;

                if (app.ARConfig != null)
                {
                    ARTrade.AccountsReceivableConfigId = Convert.ToInt32(app.ARConfig.AccountsReceivableConfigId);
                    ARTrade.AccountId = Convert.ToInt32(app.ARConfig.CreditAccountId);
                }
                if (app.IsFreightOnly)
                {
                    ARTrade.Amount = app.FreightInAmount;
                    ARTrade.AccountId = Convert.ToInt32(app.FreightIncomeAccountId);
                }
                else
                    ARTrade.Amount = Convert.ToDecimal(app.TotalAmount) + app.FreightInAmount;

                ARTrade.Balance = ARTrade.Amount;

                ARTrade.DueDate = app.DueDate;

                if (app.ReferenceDoc != null)
                {
                    ARTrade.Reference = app.ReferenceDoc;
                }
                if (app.ReferenceDoc2 != null)
                {
                    ARTrade.CustomerReference = app.ReferenceDoc2;
                }

                if (app.SalesHeaderId > 0)
                {
                    ARTrade.SalesHeaderId = app.SalesHeaderId;
                    if (app.SalesHeader == null)
                    {
                        app.SalesHeader = SalesHeader.GetBySalesHeaderId(app.SalesHeaderId);
                    }
                    app.SalesHeader.VoucherId = voucherHeader.VoucherId;
                    app.SalesHeader.Save();
                    app.SalesHeader.Reload();

                }

                ARTrade.HostBranchId = Enterprise.Controls.Globals.DefaultBranch.BranchId;
                ARTrade.Save();
                ARTrade.Reload();

                //Create A/R Ledger
                if (app.DocumentId != null)
                {
                    ARTradeLedger = AccountsReceivableTradeLedger.GetByDocumentId((int)app.DocumentId, session: session);
                    if (ARTradeLedger == null)
                    {
                        ARTradeLedger = new AccountsReceivableTradeLedger(session);
                        ARTradeLedger.AccountReceivableId = ARTrade.AccountsReceivableId;
                        ARTradeLedger.DocumentId = ARTrade.DocumentId;
                    }
                }
                else
                {
                    ARTradeLedger = new AccountsReceivableTradeLedger(session);
                    ARTradeLedger.AccountReceivableId = ARTrade.AccountsReceivableId;
                    ARTradeLedger.DocumentId = ARTrade.DocumentId;
                }


                if (voucherHeader.ProviderId != null)
                    ARTradeLedger.ProviderId = voucherHeader.ProviderId;
                if (voucherHeader.CustomerId != null)
                    ARTradeLedger.CustomerId = voucherHeader.CustomerId;
                if (voucherHeader.ClientId != null)
                    ARTradeLedger.ClientId = voucherHeader.ClientId;
                if (voucherHeader.ContactId != null)
                    ARTradeLedger.ContactId = voucherHeader.ContactId;
                if (voucherHeader.PersonnelId != null)
                    ARTradeLedger.PersonnelId = voucherHeader.PersonnelId;
                if (voucherHeader.MemberId != null)
                    ARTradeLedger.MemberId = voucherHeader.MemberId;
                if (voucherHeader.BranchId != null)
                    ARTradeLedger.BranchId = voucherHeader.BranchId;
                if (voucherHeader.DepartmentId != null)
                    ARTradeLedger.DepartmentId = voucherHeader.DepartmentId;
                if (voucherHeader.DivisionId != null)
                    ARTradeLedger.DivisionId = voucherHeader.DivisionId;
                if (voucherHeader.SectionId != null)
                    ARTradeLedger.SectionId = voucherHeader.SectionId;

                ARTradeLedger.TransactionDate = voucherHeader.TransactionDate;
                ARTradeLedger.AccountId = ARTrade.AccountId;
                ARTradeLedger.VoucherId = voucherHeader.VoucherId;
                ARTradeLedger.Debit = Convert.ToDecimal(app.TotalAmount) + app.FreightInAmount;
                if (app.IsFreightOnly)
                    ARTradeLedger.Debit = app.FreightInAmount;

                ARTradeLedger.AccountId = app.ARAccountId;
                if (app.ReferenceDoc != null)
                    ARTradeLedger.ReferenceDoc = ARTrade.Reference.Trim();
                if (app.Particulars != null)
                    ARTradeLedger.Remarks = app.Particulars;
                ARTradeLedger.Save();
                ARTradeLedger.Reload();

                //if document exist
                if (app.DocumentId != null)
                {
                    var voucherDetails = VoucherDetail.GetByVoucherId(voucherHeader.VoucherId, session: session);
                    foreach (VoucherDetail vDetail in voucherDetails)
                    {
                        if (vDetail.Debit > 0)
                        {
                            if (voucherHeader.ProviderId != null)
                                vDetail.ProviderId = voucherHeader.ProviderId;
                            if (voucherHeader.CustomerId != null)
                                vDetail.CustomerId = voucherHeader.CustomerId;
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
                            if (voucherHeader.SubsidiaryAccountId != null)
                                vDetail.SubsidiaryAccountId = voucherHeader.SubsidiaryAccountId;
                            if (voucherHeader.DepartmentId != null)
                                vDetail.DepartmentId = voucherHeader.DepartmentId;
                            if (voucherHeader.DivisionId != null)
                                vDetail.DivisionId = voucherHeader.DivisionId;
                            if (voucherHeader.SectionId != null)
                                vDetail.SectionId = voucherHeader.SectionId;

                            vDetail.VoucherId = voucherHeader.VoucherId;
                            vDetail.TransactionDate = voucherHeader.TransactionDate;
                            vDetail.IsCancelled = false;
                            vDetail.Debit = Convert.ToDecimal(ARTrade.Amount);
                            vDetail.Credit = 0;
                            vDetail.AccountId = app.ARConfig.DebitAccountId;
                            if (app.AR_Remarks != null)
                                vDetail.Remarks = app.AR_Remarks;
                            vDetail.Save();
                            vDetail.Reload();
                            Enterprise.Controls.xctlAccountDetails.UpdateOtherLedgers(ref voucherHeader, vDetail, app.ReferenceDoc, app.Particulars, session: session);

                        }
                        if (Math.Abs(vDetail.Credit) > 0)
                        {
                            if (vDetail.AccountId == app.VAT_OutputAccountId)
                            {
                                vDetail.Debit = 0;
                                if (voucherHeader.ProviderId != null)
                                    vDetail.ProviderId = voucherHeader.ProviderId;
                                if (voucherHeader.CustomerId != null)
                                    vDetail.CustomerId = voucherHeader.CustomerId;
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
                                if (voucherHeader.SubsidiaryAccountId != null)
                                    vDetail.SubsidiaryAccountId = voucherHeader.SubsidiaryAccountId;
                                if (voucherHeader.DepartmentId != null)
                                    vDetail.DepartmentId = voucherHeader.DepartmentId;
                                if (voucherHeader.DivisionId != null)
                                    vDetail.DivisionId = voucherHeader.DivisionId;
                                if (voucherHeader.SectionId != null)
                                    vDetail.SectionId = voucherHeader.SectionId;

                                vDetail.Credit = Convert.ToDecimal(app.VAT_OutputAmount);

                                // vDetail.AccountId = (int) app.VAT_OutputAccountId;
                                // vDetail.AccountsReceivableConfigId = app.ARConfig.AccountsReceivableConfigId;
                                // vDetail.AccountsReceivableId = ARTrade.AccountsReceivableId;

                                vDetail.Save();
                                vDetail.Reload();
                                Enterprise.Controls.xctlAccountDetails.UpdateOtherLedgers(ref voucherHeader, vDetail, app.ReferenceDoc, app.Particulars, session: session);
                            }
                            if (vDetail.AccountId == app.ARConfig.CreditAccountId)
                            {
                                vDetail.Debit = 0;
                                if (voucherHeader.ProviderId != null)
                                    vDetail.ProviderId = voucherHeader.ProviderId;
                                if (voucherHeader.CustomerId != null)
                                    vDetail.CustomerId = voucherHeader.CustomerId;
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
                                if (voucherHeader.SubsidiaryAccountId != null)
                                    vDetail.SubsidiaryAccountId = voucherHeader.SubsidiaryAccountId;
                                if (voucherHeader.DepartmentId != null)
                                    vDetail.DepartmentId = voucherHeader.DepartmentId;
                                if (voucherHeader.DivisionId != null)
                                    vDetail.DivisionId = voucherHeader.DivisionId;
                                if (voucherHeader.SectionId != null)
                                    vDetail.SectionId = voucherHeader.SectionId;

                                vDetail.Credit = Convert.ToDecimal(ARTrade.Amount - app.VAT_OutputAmount);
                                //vDetail.AccountId = app.ARConfig.CreditAccountId;
                                vDetail.AccountsReceivableConfigId = app.ARConfig.AccountsReceivableConfigId;
                                vDetail.AccountsReceivableId = ARTrade.AccountsReceivableId;
                                vDetail.Save();
                                vDetail.Reload();
                                Enterprise.Controls.xctlAccountDetails.UpdateOtherLedgers(ref voucherHeader, vDetail, app.ReferenceDoc, app.Particulars, session: session);
                            }

                        }
                    }

                }
                //if new document
                else
                {
                    VoucherDetail voucherDetail = null;

                    voucherDetail = new VoucherDetail();
                    if (voucherHeader.ProviderId != null)
                        voucherDetail.ProviderId = voucherHeader.ProviderId;
                    if (voucherHeader.CustomerId != null)
                        voucherDetail.CustomerId = voucherHeader.CustomerId;
                    if (voucherHeader.ClientId != null)
                        voucherDetail.ClientId = voucherHeader.ClientId;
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
                    if (voucherHeader.DepartmentId != null)
                        voucherDetail.DepartmentId = voucherHeader.DepartmentId;
                    if (voucherHeader.DivisionId != null)
                        voucherDetail.DivisionId = voucherHeader.DivisionId;
                    if (voucherHeader.SectionId != null)
                        voucherDetail.SectionId = voucherHeader.SectionId;

                    voucherDetail.VoucherId = voucherHeader.VoucherId;
                    voucherDetail.AccountId = app.ARConfig.DebitAccountId;
                    voucherDetail.Debit = Convert.ToDecimal(app.TotalAmount) + app.FreightInAmount;
                    if (app.IsFreightOnly)
                        voucherDetail.Debit = app.FreightInAmount;

                    voucherDetail.AccountsReceivableId = ARTrade.AccountsReceivableId;
                    voucherDetail.AccountsReceivableConfigId = app.ARConfig.AccountsReceivableConfigId;

                    voucherDetail.TransactionDate = voucherHeader.TransactionDate;
                    voucherDetail.Save();
                    voucherDetail.Reload();

                    Enterprise.Controls.xctlAccountDetails.UpdateOtherLedgers(ref voucherHeader, voucherDetail, app.ReferenceDoc, app.Particulars, session: session);

                    if (app.VAT_OutputAmount > 0)
                    {
                        voucherDetail = new VoucherDetail();
                        if (voucherHeader.ProviderId != null)
                            voucherDetail.ProviderId = voucherHeader.ProviderId;
                        if (voucherHeader.CustomerId != null)
                            voucherDetail.CustomerId = voucherHeader.CustomerId;
                        if (voucherHeader.ClientId != null)
                            voucherDetail.ClientId = voucherHeader.ClientId;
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
                        if (voucherHeader.DepartmentId != null)
                            voucherDetail.DepartmentId = voucherHeader.DepartmentId;
                        if (voucherHeader.DivisionId != null)
                            voucherDetail.DivisionId = voucherHeader.DivisionId;
                        if (voucherHeader.SectionId != null)
                            voucherDetail.SectionId = voucherHeader.SectionId;
                        voucherDetail.VoucherId = voucherHeader.VoucherId;
                        voucherDetail.AccountId = (int)app.VAT_OutputAccountId;
                        voucherDetail.Credit = Convert.ToDecimal(app.VAT_OutputAmount);
                        if (app.VAT_OutputRemarks != null)
                            voucherDetail.Remarks = app.VAT_OutputRemarks;
                        //  voucherDetail.AccountsReceivableId = ARTrade.AccountsReceivableId;
                        voucherDetail.AccountsReceivableConfigId = app.ARConfig.AccountsReceivableConfigId;

                        voucherDetail.TransactionDate = voucherHeader.TransactionDate;
                        voucherDetail.Save();
                        voucherDetail.Reload();
                        Enterprise.Controls.xctlAccountDetails.UpdateOtherLedgers(ref voucherHeader, voucherDetail, app.ReferenceDoc, app.Particulars, session: session);


                    }

                    if (app.FreightInAmount > 0)
                    {
                        voucherDetail = new VoucherDetail();
                        voucherDetail.VoucherId = voucherHeader.VoucherId;
                        voucherDetail.AccountId = (int)app.FreightIncomeAccountId;
                        voucherDetail.Credit = Convert.ToDecimal(app.FreightInAmount);
                        if (voucherHeader.ProviderId != null)
                            voucherDetail.ProviderId = voucherHeader.ProviderId;
                        if (voucherHeader.CustomerId != null)
                            voucherDetail.CustomerId = voucherHeader.CustomerId;
                        if (voucherHeader.ClientId != null)
                            voucherDetail.ClientId = voucherHeader.ClientId;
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
                        if (voucherHeader.DepartmentId != null)
                            voucherDetail.DepartmentId = voucherHeader.DepartmentId;
                        if (voucherHeader.DivisionId != null)
                            voucherDetail.DivisionId = voucherHeader.DivisionId;
                        if (voucherHeader.SectionId != null)
                            voucherDetail.SectionId = voucherHeader.SectionId;

                        voucherDetail.TransactionDate = voucherHeader.TransactionDate;
                        if (app.VAT_OutputRemarks != null)
                            voucherDetail.Remarks = app.VAT_OutputRemarks;
                        voucherDetail.AccountsReceivableId = ARTrade.AccountsReceivableId;
                        voucherDetail.AccountsReceivableConfigId = app.ARConfig.AccountsReceivableConfigId;

                        voucherDetail.Save();
                        voucherDetail.Reload();
                        Enterprise.Controls.xctlAccountDetails.UpdateOtherLedgers(ref voucherHeader, voucherDetail, app.ReferenceDoc, app.Particulars, session: session);


                    }

                    if (!app.IsFreightOnly)
                    {
                        voucherDetail = null;

                        voucherDetail = new VoucherDetail();
                        voucherDetail.VoucherId = voucherHeader.VoucherId;
                        voucherDetail.AccountId = app.ARConfig.CreditAccountId;
                        voucherDetail.Credit = Convert.ToDecimal(app.TotalAmount) - Convert.ToDecimal(app.VAT_OutputAmount);

                        if (voucherHeader.ProviderId != null)
                            voucherDetail.ProviderId = voucherHeader.ProviderId;
                        if (voucherHeader.CustomerId != null)
                            voucherDetail.CustomerId = voucherHeader.CustomerId;
                        if (voucherHeader.ClientId != null)
                            voucherDetail.ClientId = voucherHeader.ClientId;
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
                        if (voucherHeader.DepartmentId != null)
                            voucherDetail.DepartmentId = voucherHeader.DepartmentId;
                        if (voucherHeader.DivisionId != null)
                            voucherDetail.DivisionId = voucherHeader.DivisionId;
                        if (voucherHeader.SectionId != null)
                            voucherDetail.SectionId = voucherHeader.SectionId;

                        voucherDetail.TransactionDate = voucherHeader.TransactionDate;

                        voucherDetail.AccountsReceivableId = ARTrade.AccountsReceivableId;
                        voucherDetail.AccountsReceivableConfigId = app.ARConfig.AccountsReceivableConfigId;

                        if (app.AR_Remarks != null)
                            voucherDetail.Remarks = app.AR_Remarks;

                        voucherDetail.Save();
                        voucherDetail.Reload();
                        Enterprise.Controls.xctlAccountDetails.UpdateOtherLedgers(ref voucherHeader, voucherDetail, app.ReferenceDoc, app.Particulars, session: session);

                    }

                }


              

                ProviderLedger lastEntry = new ProviderLedger();

                // int subCount = ProviderSubsidiaryAccount.CountProviderSubsidiaryAccountByProviderId((int)ARTrade.ProviderId, app.ARTradeConfig.CreditAccountId);
                ProviderSubsidiaryAccount ProviderSubAccount = null;
                // if (subCount >= 1)
                // // {
                // if (apConfig!=null)
                //        ProviderSubAccount = ProviderSubsidiaryAccount.GetProviderSubsidiaryAccountByProviderIdAndAccountId((int)ARTrade.ProviderId, apConfig.CreditAccountId);
                //    if (app.ARTradeConfig!=null)
                ProviderSubAccount = ProviderSubsidiaryAccount.GetProviderSubsidiaryAccountByProviderIdAndAccountId((int)ARTrade.ProviderId, app.ARTradeConfig.CreditAccountId);

                if (ProviderSubAccount.ProviderLedgerId > 0)
                {
                    lastEntry = lastEntry.Load(Convert.ToInt32(ProviderSubAccount.ProviderLedgerId));
                }
                else
                {
                    if (provider.LastProviderLedgerId != null)
                        lastEntry = lastEntry.Load(Convert.ToInt32(provider.LastProviderLedgerId));
                    else
                        lastEntry = null;
                }
                //  }

                //else
                //{
                //    if (provider.LastProviderLedgerId > 0)
                //    {
                //        lastEntry = lastEntry.Load(Convert.ToInt32(provider.LastProviderLedgerId));
                //    }
                //}

                //if (app.Provider.LastProviderLedgerId != null)
                //{
                //    lastEntry = lastEntry.Load(Convert.ToInt32(app.Provider.LastProviderLedgerId));
                //}
                ProviderLedger providerLedger = null;
                if (app.DocumentId != null)
                {
                    lastEntry = null;
                    providerLedger = ProviderLedger.GetByDocumentId((int)app.DocumentId);
                    if (providerLedger != null)
                        if (providerLedger.LastProviderLedgerId > 0)
                            lastEntry = lastEntry.Load(Convert.ToInt32(providerLedger.LastProviderLedgerId));


                }
                else
                {
                    providerLedger = new ProviderLedger();
                    providerLedger.DocumentId = voucherHeader.DocumentId;
                }

                providerLedger.ProviderId = app.ProviderId;
                providerLedger.TransactionDate = voucherHeader.TransactionDate;
                providerLedger.DocReference = ARTrade.Reference;
                if (app.Particulars != null)
                    providerLedger.Remarks += app.Particulars;

                if (lastEntry != null)
                {
                    providerLedger.PreviousBalance = lastEntry.CurrentBalance;
                }
                providerLedger.AccountId = app.ARTradeConfig.CreditAccountId;
                providerLedger.Credit = ARTrade.Amount;
                providerLedger.CurrentBalance = providerLedger.PreviousBalance + providerLedger.Credit;
                providerLedger.Posted = DateTime.Now;
                providerLedger.PostedBy = app.SessionUser.PersonnelId;

                if (lastEntry != null)
                {
                    // if (providerLedger.LastProviderLedgerId != 0)
                    providerLedger.LastProviderLedgerId = lastEntry.ProviderLedgerId;
                }
                providerLedger.Save();

                if (app.DocumentId != null)
                {
                    //Update Ledger downwards
                    ProviderLedger.UpdateProviderLedgerBalance(providerLedger);
                }
                else
                {
                    if (ProviderSubAccount != null)
                    {
                        ProviderSubAccount.ProviderLedgerId = providerLedger.ProviderLedgerId;

                        ProviderSubAccount.Save();
                    }

                    ProviderSubAccount = null;

                    app.Provider.LastProviderLedgerId = providerLedger.ProviderLedgerId;
                    app.Provider.Save();
                }


               

                ctlVoucherHeader1.Dispose();

            }
           

            */

            #region "Credit/Edit ARV"

            var voucher = new McREAD.GlobalClasses.cVoucher();

            voucher.DocCode = Enterprise.Controls.DocumentTypeCodes.AccountsReceivableDocumentCode;

            if (app.DocumentId != null)
            {
                voucherHeader = VoucherHeader.GetByDocumentId((int)app.DocumentId, session: session);
                voucher.HostBranchId = Convert.ToInt32(voucherHeader.HostBranchId);
                voucher.VoucherId = voucherHeader.VoucherId;
            }
            voucher.ReferenceDocumentId = app.ReferenceDocumentId;
            voucher.ServiceDocumentId = app.ServiceDocumentId;

            // voucher.VoucherIdToBeLiquidated = app.LiquidationAccountDetails.AccountToBeLiquidated.VoucherId;

            DocumentInfoView refDocInfo = null;
            DocumentInfoView serviceDocInfo = null;

            //DocumentInfoView apDocInfo = null;
            //DocumentInfoView arDocInfo = null;
            // VoucherHeader voucher = null;

            //apDocInfo = DocumentInfoView.GetByDocumentId(app.LiquidationAccountDetails.APAccount.DocumentId, session: session);

            //arVoucher = VoucherHeader.GetByVoucherId(app.LiquidationAccountDetails.AccountToBeLiquidated.VoucherId, session: session);

            //arDocInfo = DocumentInfoView.GetByDocumentId(arVoucher.DocumentId, session: session);

            if (voucher.ReferenceDocumentId != null)
                refDocInfo = DocumentInfoView.GetByDocumentId((int)voucher.ReferenceDocumentId, session: session);

            if (voucher.ServiceDocumentId != null)
                serviceDocInfo = DocumentInfoView.GetByDocumentId((int)voucher.ServiceDocumentId, session: session);

            if (app.CostCenterId != null)
                voucher.CostCenterId = app.CostCenterId;

            #region "Entity Assignments"
            if (app.ProviderId != null)
                if (app.ProviderId > 0)
                {
                    voucher.ProviderId = app.ProviderId;

                }
            if (app.CustomerId != null)
                if (app.CustomerId > 0)
                {
                    voucher.CustomerId = app.CustomerId;
                }
            if (app.ContactId != null)
                if (app.ContactId > 0)
                {
                    voucher.ContactId = app.ContactId;

                }
            if (app.ClientId != null)
                if (app.ContactId > 0)
                {
                    voucher.ClientId = app.ClientId;
                }

            if (app.PersonnelId != null)
                if (app.PersonnelId > 0)
                {
                    voucher.PersonnelId = app.PersonnelId;
                }

            if (app.MemberId != null)
                if (app.MemberId > 0)
                {
                    voucher.MemberId = app.MemberId;
                }

            if (app.BranchId != null)
                if (app.BranchId > 0)
                {
                    voucher.BranchId = app.BranchId;

                }
            if (app.SubsidiaryAccountId != null)
                if (app.SubsidiaryAccountId > 0)
                {
                    voucher.SubsidiaryAccountId = (int)app.SubsidiaryAccountId;
                }

            if (app.DepartmentId != null)
                if (app.DepartmentId > 0)
                {
                    voucher.DepartmentId = app.DepartmentId;
                }

            if (app.DivisionId != null)
                if (app.DivisionId > 0)
                {
                    voucher.DivisionId = app.DivisionId;
                }
            if (app.SectionId != null)
                if (app.SectionId > 0)
                {
                    voucher.SectionId = app.SectionId;
                }
            #endregion "Entity Assignments"


            voucher.TransactionDate = app.TransactionDate;

            //double totalAdjustAmount = 0;
            //foreach(VoucherAdjustDetail dtl in app.VoucherAdjustDetails)
            //{
            //    totalAdjustAmount += Convert.ToDouble(dtl.AmountToAdjust);
            //}

            if (app.IsFreightOnly)
                voucher.TotalAmount = Convert.ToDouble(app.FreightInAmount);
            else
                voucher.TotalAmount = Convert.ToDouble(app.TotalAmount);

            //voucher.TotalAmount = app.TotalAmount; // totalAdjustAmount;  //app.TotalAmount + Convert.ToDouble(app.VATInputAmount);

            // voucher.Tag = app.SessionUser;

            if (app.Particulars != null)
                voucher.Particulars = app.Particulars.Trim();

            voucher.DocReference = app.ReferenceDoc;

            voucher.IsValidate = true;

            //Debit Side

            voucher.Detail = new List<McREAD.GlobalClasses.cVoucherDetail>();

            McREAD.GlobalClasses.cVoucherDetail debitDtl;
            McREAD.GlobalClasses.cVoucherDetail creditDtl;

            bool isInserted = false;  //identifier
            bool isSameAccount = false;

            voucher.DocCode = Enterprise.Controls.DocumentTypeCodes.AccountsReceivableDocumentCode;

            //if document exist
            if (app.DocumentId != null)
            {
                var voucherDetails = VoucherDetail.GetByVoucherId(voucherHeader.VoucherId, session: session);

                bool isARDebitAccountExist = false;
                bool isARCreditAccountExist = false;
                bool isFreightReceivableExist = false;
                bool isARAccountExist = false;
                bool isFreightIncomeExist = false;
                bool isVATOutputExist = false;
                bool? isRetainFreight = false;
                bool? isRetainVAT = false;

                if (voucherDetails != null)
                {
                    foreach (VoucherDetail vDetail in voucherDetails)
                    {
                        if (vDetail.Debit > 0)
                        {

                            if (vDetail.AccountId == app.ARConfig.DebitAccountId)
                            {
                                isARDebitAccountExist = true;
                                if (vDetail.AccountId == app.FreightReceivableAccountId)
                                    isFreightReceivableExist = true;
                                continue;
                            }

                            if (vDetail.AccountId == app.FreightReceivableAccountId)
                            {
                                isFreightReceivableExist = true;
                                continue;
                            }
                        }

                        if (Math.Abs(vDetail.Credit) > 0)
                        {
                            if (vDetail.AccountId == app.ARConfig.CreditAccountId)
                            {
                                isARCreditAccountExist = true;
                                if (vDetail.AccountId == app.FreightIncomeAccountId)
                                    isFreightIncomeExist = true;
                                continue;

                            }

                            if (vDetail.AccountId == app.FreightIncomeAccountId)
                            {
                                isFreightIncomeExist = true;
                                if (app.FreightInAmount > 0)
                                {
                                    isRetainFreight = true;
                                }
                                continue;
                            }


                            if (vDetail.AccountId == app.VAT_OutputAccountId)
                            {
                                isVATOutputExist = true;
                                if (app.VAT_OutputAmount > 0)
                                {
                                    isRetainVAT = true;
                                    continue;
                                }
                            }

                        }
                    }

                    foreach (VoucherDetail vDetail in voucherDetails)
                    {
                        if (!isARDebitAccountExist)
                        {
                            debitDtl = new McREAD.GlobalClasses.cVoucherDetail();

                            debitDtl.VoucherId = vDetail.VoucherId;
                            //debitDtl.VoucherDetailId = vDetail.VoucherDetailId;


                            #region "Entity Assignments"
                            if (voucher.ProviderId != null)
                                if (voucher.ProviderId > 0)
                                {
                                    debitDtl.ProviderId = voucher.ProviderId;

                                }
                            if (voucher.CustomerId != null)
                                if (voucher.CustomerId > 0)
                                {
                                    debitDtl.CustomerId = voucher.CustomerId;
                                }
                            if (voucher.ContactId != null)
                                if (voucher.ContactId > 0)
                                {
                                    debitDtl.ContactId = voucher.ContactId;

                                }
                            if (voucher.ClientId != null)
                                if (voucher.ContactId > 0)
                                {
                                    debitDtl.ClientId = voucher.ClientId;
                                }

                            if (voucher.PersonnelId != null)
                                if (voucher.PersonnelId > 0)
                                {
                                    debitDtl.PersonnelId = voucher.PersonnelId;
                                }

                            if (voucher.MemberId != null)
                                if (voucher.MemberId > 0)
                                {
                                    debitDtl.MemberId = voucher.MemberId;
                                }

                            if (voucher.BranchId != null)
                                if (voucher.BranchId > 0)
                                {
                                    debitDtl.BranchId = voucher.BranchId;

                                }
                            if (voucher.SubsidiaryAccountId != null)
                                if (voucher.SubsidiaryAccountId > 0)
                                {
                                    debitDtl.SubsidiaryAccountId = (int)voucher.SubsidiaryAccountId;
                                }

                            if (voucher.DepartmentId != null)
                                if (voucher.DepartmentId > 0)
                                {
                                    debitDtl.DepartmentId = voucher.DepartmentId;
                                }

                            if (voucher.DivisionId != null)
                                if (voucher.DivisionId > 0)
                                {
                                    debitDtl.DivisionId = voucher.DivisionId;
                                }
                            if (voucher.SectionId != null)
                                if (voucher.SectionId > 0)
                                {
                                    debitDtl.SectionId = voucher.SectionId;
                                }
                            #endregion "Entity Assignments"


                            debitDtl.AccountsPayableConfigId = vDetail.AccountsPayableConfigId;
                            debitDtl.AccountsPayableId = vDetail.AccountsPayableId;
                            debitDtl.AccountsPayableNonTradeId = vDetail.AccountsPayableNonTradeId;

                            debitDtl.AccountsReceivableConfigId = vDetail.AccountsReceivableConfigId;
                            debitDtl.AccountsReceivableId = vDetail.AccountsReceivableId;
                            debitDtl.AccountsReceivableNonTradeId = vDetail.AccountsReceivableNonTradeId;

                            //debitDtl.AdditionalInfo = vDetail.Remarks;
                            debitDtl.CostCenterId = vDetail.CostCenterId;
                            debitDtl.LedgerId = vDetail.LedgerId;
                            debitDtl.PurchaseRequestId = vDetail.PurchaseRequestId;
                            debitDtl.TransactionDate = voucherHeader.TransactionDate;

                            debitDtl.VoucherId = vDetail.VoucherId;
                            debitDtl.VoucherDetailId = vDetail.VoucherDetailId;
                            debitDtl.TransactionDate = voucherHeader.TransactionDate;
                            debitDtl.IsCancelled = false;
                            debitDtl.PreviousDebit = vDetail.Debit;
                            debitDtl.PreviousCredit = vDetail.Credit;

                            debitDtl.PreviousDebit = 0;
                            debitDtl.Debit = Convert.ToDecimal(app.TotalAmount);
                            debitDtl.Credit = 0;
                            debitDtl.AccountId = Convert.ToInt32(app.ARConfig.DebitAccountId);

                            debitDtl.AccountsReceivableConfigId = app.ARConfig.AccountsReceivableConfigId;
                            voucher.Detail.Add(debitDtl);
                            isARDebitAccountExist = true;

                        }

                        if (vDetail.Debit > 0)
                        {
                            debitDtl = new McREAD.GlobalClasses.cVoucherDetail();

                            if (vDetail.AccountId == app.ARConfig.DebitAccountId && isARDebitAccountExist)
                            {
                                isARAccountExist = true;
                                debitDtl.Debit = 0;
             
                                #region "Entity Assignments"
                                if (voucher.ProviderId != null)
                                    if (voucher.ProviderId > 0)
                                    {
                                        debitDtl.ProviderId = voucher.ProviderId;

                                    }
                                if (voucher.CustomerId != null)
                                    if (voucher.CustomerId > 0)
                                    {
                                        debitDtl.CustomerId = voucher.CustomerId;
                                    }
                                if (voucher.ContactId != null)
                                    if (voucher.ContactId > 0)
                                    {
                                        debitDtl.ContactId = voucher.ContactId;

                                    }
                                if (voucher.ClientId != null)
                                    if (voucher.ContactId > 0)
                                    {
                                        debitDtl.ClientId = voucher.ClientId;
                                    }

                                if (voucher.PersonnelId != null)
                                    if (voucher.PersonnelId > 0)
                                    {
                                        debitDtl.PersonnelId = voucher.PersonnelId;
                                    }

                                if (voucher.MemberId != null)
                                    if (voucher.MemberId > 0)
                                    {
                                        debitDtl.MemberId = voucher.MemberId;
                                    }

                                if (voucher.BranchId != null)
                                    if (voucher.BranchId > 0)
                                    {
                                        debitDtl.BranchId = voucher.BranchId;

                                    }
                                if (voucher.SubsidiaryAccountId != null)
                                    if (voucher.SubsidiaryAccountId > 0)
                                    {
                                        debitDtl.SubsidiaryAccountId = (int)voucher.SubsidiaryAccountId;
                                    }

                                if (voucher.DepartmentId != null)
                                    if (voucher.DepartmentId > 0)
                                    {
                                        debitDtl.DepartmentId = voucher.DepartmentId;
                                    }

                                if (voucher.DivisionId != null)
                                    if (voucher.DivisionId > 0)
                                    {
                                        debitDtl.DivisionId = voucher.DivisionId;
                                    }
                                if (voucher.SectionId != null)
                                    if (voucher.SectionId > 0)
                                    {
                                        debitDtl.SectionId = voucher.SectionId;
                                    }
                                #endregion "Entity Assignments"


                                debitDtl.AccountsPayableConfigId = vDetail.AccountsPayableConfigId;
                                debitDtl.AccountsPayableId = vDetail.AccountsPayableId;
                                debitDtl.AccountsPayableNonTradeId = vDetail.AccountsPayableNonTradeId;

                                debitDtl.AccountsReceivableConfigId = vDetail.AccountsReceivableConfigId;
                                debitDtl.AccountsReceivableId = vDetail.AccountsReceivableId;
                                debitDtl.AccountsReceivableNonTradeId = vDetail.AccountsReceivableNonTradeId;

                                //debitDtl.AdditionalInfo = vDetail.Remarks;
                                debitDtl.CostCenterId = vDetail.CostCenterId;
                                debitDtl.LedgerId = vDetail.LedgerId;
                                debitDtl.PurchaseRequestId = vDetail.PurchaseRequestId;
                                debitDtl.TransactionDate = voucherHeader.TransactionDate;

                                debitDtl.VoucherId = vDetail.VoucherId;
                                debitDtl.VoucherDetailId = vDetail.VoucherDetailId;
                                debitDtl.TransactionDate = voucherHeader.TransactionDate;
                                debitDtl.IsCancelled = false;
                                debitDtl.PreviousDebit = vDetail.Debit;
                                debitDtl.PreviousCredit = vDetail.Credit;

                                debitDtl.VoucherId = vDetail.VoucherId;
                                debitDtl.VoucherDetailId = vDetail.VoucherDetailId;
                                debitDtl.TransactionDate = voucherHeader.TransactionDate;
                                debitDtl.IsCancelled = false;
                                debitDtl.PreviousDebit = vDetail.Debit;
                                debitDtl.Debit = Convert.ToDecimal(app.TotalAmount);
                                debitDtl.Credit = 0;
                                debitDtl.AccountId = app.ARConfig.DebitAccountId;

                                if (app.AR_Remarks != null)
                                    debitDtl.Remarks = app.AR_Remarks;

                                debitDtl.AccountsReceivableId = vDetail.AccountsReceivableId;
                                debitDtl.AccountsReceivableConfigId = app.ARConfig.AccountsReceivableConfigId;

                                voucher.Detail.Add(debitDtl);
                                continue;
                            }

                            if ((vDetail.AccountId == app.FreightReceivableAccountId && isFreightReceivableExist))
                            {
                                debitDtl = new McREAD.GlobalClasses.cVoucherDetail();
                                debitDtl.VoucherId = vDetail.VoucherId;
                                debitDtl.VoucherDetailId = vDetail.VoucherDetailId;
                                debitDtl.Debit = 0;

                                #region "Entity Assignments"
                                if (voucher.ProviderId != null)
                                    if (voucher.ProviderId > 0)
                                    {
                                        debitDtl.ProviderId = voucher.ProviderId;

                                    }
                                if (voucher.CustomerId != null)
                                    if (voucher.CustomerId > 0)
                                    {
                                        debitDtl.CustomerId = voucher.CustomerId;
                                    }
                                if (voucher.ContactId != null)
                                    if (voucher.ContactId > 0)
                                    {
                                        debitDtl.ContactId = voucher.ContactId;

                                    }
                                if (voucher.ClientId != null)
                                    if (voucher.ContactId > 0)
                                    {
                                        debitDtl.ClientId = voucher.ClientId;
                                    }

                                if (voucher.PersonnelId != null)
                                    if (voucher.PersonnelId > 0)
                                    {
                                        debitDtl.PersonnelId = voucher.PersonnelId;
                                    }

                                if (voucher.MemberId != null)
                                    if (voucher.MemberId > 0)
                                    {
                                        debitDtl.MemberId = voucher.MemberId;
                                    }

                                if (voucher.BranchId != null)
                                    if (voucher.BranchId > 0)
                                    {
                                        debitDtl.BranchId = voucher.BranchId;

                                    }
                                if (voucher.SubsidiaryAccountId != null)
                                    if (voucher.SubsidiaryAccountId > 0)
                                    {
                                        debitDtl.SubsidiaryAccountId = (int)voucher.SubsidiaryAccountId;
                                    }

                                if (voucher.DepartmentId != null)
                                    if (voucher.DepartmentId > 0)
                                    {
                                        debitDtl.DepartmentId = voucher.DepartmentId;
                                    }

                                if (voucher.DivisionId != null)
                                    if (voucher.DivisionId > 0)
                                    {
                                        debitDtl.DivisionId = voucher.DivisionId;
                                    }
                                if (voucher.SectionId != null)
                                    if (voucher.SectionId > 0)
                                    {
                                        debitDtl.SectionId = voucher.SectionId;
                                    }
                                #endregion "Entity Assignments"


                                debitDtl.AccountsPayableConfigId = vDetail.AccountsPayableConfigId;
                                debitDtl.AccountsPayableId = vDetail.AccountsPayableId;
                                debitDtl.AccountsPayableNonTradeId = vDetail.AccountsPayableNonTradeId;

                                debitDtl.AccountsReceivableConfigId = vDetail.AccountsReceivableConfigId;
                                debitDtl.AccountsReceivableId = vDetail.AccountsReceivableId;
                                debitDtl.AccountsReceivableNonTradeId = vDetail.AccountsReceivableNonTradeId;

                                //debitDtl.AdditionalInfo = vDetail.Remarks;
                                debitDtl.CostCenterId = vDetail.CostCenterId;
                                debitDtl.LedgerId = vDetail.LedgerId;
                                debitDtl.PurchaseRequestId = vDetail.PurchaseRequestId;
                                debitDtl.TransactionDate = voucherHeader.TransactionDate;

                                debitDtl.VoucherId = vDetail.VoucherId;
                                debitDtl.VoucherDetailId = vDetail.VoucherDetailId;
                                debitDtl.TransactionDate = voucherHeader.TransactionDate;
                                debitDtl.IsCancelled = false;
                                debitDtl.PreviousDebit = vDetail.Debit;
                                debitDtl.PreviousCredit = vDetail.Credit;

                                debitDtl.PreviousDebit = vDetail.Debit;
                                debitDtl.Debit = Convert.ToDecimal(app.FreightInAmount);
                                debitDtl.Credit = 0;
                                debitDtl.AccountId = Convert.ToInt32(app.FreightReceivableAccountId);

                                debitDtl.AccountsReceivableId = vDetail.AccountsReceivableId;
                                voucher.Detail.Add(debitDtl);
                                continue;
                            }
                        }

                        if (isARAccountExist && !isFreightReceivableExist && (bool)isRetainVAT)
                        {
                            debitDtl = new McREAD.GlobalClasses.cVoucherDetail();
                            debitDtl.VoucherId = vDetail.VoucherId;
                            //debitDtl.VoucherDetailId = vDetail.VoucherDetailId;
                            debitDtl.Debit = 0;

                            #region "Entity Assignments"
                            if (voucher.ProviderId != null)
                                if (voucher.ProviderId > 0)
                                {
                                    debitDtl.ProviderId = voucher.ProviderId;

                                }
                            if (voucher.CustomerId != null)
                                if (voucher.CustomerId > 0)
                                {
                                    debitDtl.CustomerId = voucher.CustomerId;
                                }
                            if (voucher.ContactId != null)
                                if (voucher.ContactId > 0)
                                {
                                    debitDtl.ContactId = voucher.ContactId;

                                }
                            if (voucher.ClientId != null)
                                if (voucher.ContactId > 0)
                                {
                                    debitDtl.ClientId = voucher.ClientId;
                                }

                            if (voucher.PersonnelId != null)
                                if (voucher.PersonnelId > 0)
                                {
                                    debitDtl.PersonnelId = voucher.PersonnelId;
                                }

                            if (voucher.MemberId != null)
                                if (voucher.MemberId > 0)
                                {
                                    debitDtl.MemberId = voucher.MemberId;
                                }

                            if (voucher.BranchId != null)
                                if (voucher.BranchId > 0)
                                {
                                    debitDtl.BranchId = voucher.BranchId;

                                }
                            if (voucher.SubsidiaryAccountId != null)
                                if (voucher.SubsidiaryAccountId > 0)
                                {
                                    debitDtl.SubsidiaryAccountId = (int)voucher.SubsidiaryAccountId;
                                }

                            if (voucher.DepartmentId != null)
                                if (voucher.DepartmentId > 0)
                                {
                                    debitDtl.DepartmentId = voucher.DepartmentId;
                                }

                            if (voucher.DivisionId != null)
                                if (voucher.DivisionId > 0)
                                {
                                    debitDtl.DivisionId = voucher.DivisionId;
                                }
                            if (voucher.SectionId != null)
                                if (voucher.SectionId > 0)
                                {
                                    debitDtl.SectionId = voucher.SectionId;
                                }
                            #endregion "Entity Assignments"


                            debitDtl.AccountsPayableConfigId = vDetail.AccountsPayableConfigId;
                            debitDtl.AccountsPayableId = vDetail.AccountsPayableId;
                            debitDtl.AccountsPayableNonTradeId = vDetail.AccountsPayableNonTradeId;

                            debitDtl.AccountsReceivableConfigId = vDetail.AccountsReceivableConfigId;
                            debitDtl.AccountsReceivableId = vDetail.AccountsReceivableId;
                            debitDtl.AccountsReceivableNonTradeId = vDetail.AccountsReceivableNonTradeId;

                            //debitDtl.AdditionalInfo = vDetail.Remarks;
                            debitDtl.CostCenterId = vDetail.CostCenterId;
                            debitDtl.LedgerId = vDetail.LedgerId;
                            debitDtl.PurchaseRequestId = vDetail.PurchaseRequestId;
                            debitDtl.TransactionDate = voucherHeader.TransactionDate;

                            debitDtl.VoucherId = vDetail.VoucherId;
                            debitDtl.VoucherDetailId = vDetail.VoucherDetailId;
                            debitDtl.TransactionDate = voucherHeader.TransactionDate;
                            debitDtl.IsCancelled = false;
                            debitDtl.PreviousDebit = vDetail.Debit;
                            debitDtl.PreviousCredit = vDetail.Credit;


                            debitDtl.PreviousDebit = 0;
                            debitDtl.Debit = Convert.ToDecimal(app.FreightInAmount);
                            debitDtl.Credit = 0;
                            debitDtl.AccountId = Convert.ToInt32(app.FreightReceivableAccountId);

                            //debitDtl.AccountsReceivableId = vDetail.AccountsReceivableId;
                            voucher.Detail.Add(debitDtl);
                            isFreightReceivableExist = true;
                        }

                        if (Math.Abs(vDetail.Credit) > 0)
                        {
                            creditDtl = new McREAD.GlobalClasses.cVoucherDetail();
                            creditDtl.VoucherId = vDetail.VoucherId;
                            creditDtl.VoucherDetailId = vDetail.VoucherDetailId;

                            if (vDetail.AccountId == app.VAT_OutputAccountId)
                            {
                                creditDtl.Debit = 0;
                                #region "Entity Assignments"
                                if (voucher.ProviderId != null)
                                    if (voucher.ProviderId > 0)
                                    {
                                        creditDtl.ProviderId = voucher.ProviderId;

                                    }
                                if (voucher.CustomerId != null)
                                    if (voucher.CustomerId > 0)
                                    {
                                        creditDtl.CustomerId = voucher.CustomerId;
                                    }
                                if (voucher.ContactId != null)
                                    if (voucher.ContactId > 0)
                                    {
                                        creditDtl.ContactId = voucher.ContactId;

                                    }
                                if (voucher.ClientId != null)
                                    if (voucher.ContactId > 0)
                                    {
                                        creditDtl.ClientId = voucher.ClientId;
                                    }

                                if (voucher.PersonnelId != null)
                                    if (voucher.PersonnelId > 0)
                                    {
                                        creditDtl.PersonnelId = voucher.PersonnelId;
                                    }

                                if (voucher.MemberId != null)
                                    if (voucher.MemberId > 0)
                                    {
                                        creditDtl.MemberId = voucher.MemberId;
                                    }

                                if (voucher.BranchId != null)
                                    if (voucher.BranchId > 0)
                                    {
                                        creditDtl.BranchId = voucher.BranchId;

                                    }
                                if (voucher.SubsidiaryAccountId != null)
                                    if (voucher.SubsidiaryAccountId > 0)
                                    {
                                        creditDtl.SubsidiaryAccountId = (int)voucher.SubsidiaryAccountId;
                                    }

                                if (voucher.DepartmentId != null)
                                    if (voucher.DepartmentId > 0)
                                    {
                                        creditDtl.DepartmentId = voucher.DepartmentId;
                                    }

                                if (voucher.DivisionId != null)
                                    if (voucher.DivisionId > 0)
                                    {
                                        creditDtl.DivisionId = voucher.DivisionId;
                                    }
                                if (voucher.SectionId != null)
                                    if (voucher.SectionId > 0)
                                    {
                                        creditDtl.SectionId = voucher.SectionId;
                                    }
                                #endregion "Entity Assignments"


                                creditDtl.AccountsPayableConfigId = vDetail.AccountsPayableConfigId;
                                creditDtl.AccountsPayableId = vDetail.AccountsPayableId;
                                creditDtl.AccountsPayableNonTradeId = vDetail.AccountsPayableNonTradeId;

                                creditDtl.AccountsReceivableConfigId = vDetail.AccountsReceivableConfigId;
                                creditDtl.AccountsReceivableId = vDetail.AccountsReceivableId;
                                creditDtl.AccountsReceivableNonTradeId = vDetail.AccountsReceivableNonTradeId;

                                //creditDtl.AdditionalInfo = vDetail.Remarks;
                                creditDtl.CostCenterId = vDetail.CostCenterId;
                                creditDtl.LedgerId = vDetail.LedgerId;
                                creditDtl.PurchaseRequestId = vDetail.PurchaseRequestId;
                                creditDtl.TransactionDate = voucherHeader.TransactionDate;

                                creditDtl.VoucherId = vDetail.VoucherId;
                                creditDtl.VoucherDetailId = vDetail.VoucherDetailId;
                                creditDtl.TransactionDate = voucherHeader.TransactionDate;
                                creditDtl.IsCancelled = false;
                                creditDtl.PreviousDebit = vDetail.Debit;
                                creditDtl.PreviousCredit = vDetail.Credit;

                                creditDtl.Credit = Convert.ToDecimal(app.VAT_OutputAmount);

                                creditDtl.AccountId = (int)app.VAT_OutputAccountId;
                                creditDtl.AccountsReceivableConfigId = app.ARConfig.AccountsReceivableConfigId;
                                creditDtl.AccountsReceivableId = vDetail.AccountsReceivableId;

                                voucher.Detail.Add(creditDtl);
                                continue;

                            }

                            if (vDetail.AccountId == app.ARConfig.CreditAccountId && isARCreditAccountExist)
                            {
                                creditDtl = new McREAD.GlobalClasses.cVoucherDetail();
                                creditDtl.VoucherId = vDetail.VoucherId;
                                creditDtl.VoucherDetailId = vDetail.VoucherDetailId;

                                creditDtl.Debit = 0;

                                #region "Entity Assignments"
                                if (voucher.ProviderId != null)
                                    if (voucher.ProviderId > 0)
                                    {
                                        creditDtl.ProviderId = voucher.ProviderId;

                                    }
                                if (voucher.CustomerId != null)
                                    if (voucher.CustomerId > 0)
                                    {
                                        creditDtl.CustomerId = voucher.CustomerId;
                                    }
                                if (voucher.ContactId != null)
                                    if (voucher.ContactId > 0)
                                    {
                                        creditDtl.ContactId = voucher.ContactId;

                                    }
                                if (voucher.ClientId != null)
                                    if (voucher.ContactId > 0)
                                    {
                                        creditDtl.ClientId = voucher.ClientId;
                                    }

                                if (voucher.PersonnelId != null)
                                    if (voucher.PersonnelId > 0)
                                    {
                                        creditDtl.PersonnelId = voucher.PersonnelId;
                                    }

                                if (voucher.MemberId != null)
                                    if (voucher.MemberId > 0)
                                    {
                                        creditDtl.MemberId = voucher.MemberId;
                                    }

                                if (voucher.BranchId != null)
                                    if (voucher.BranchId > 0)
                                    {
                                        creditDtl.BranchId = voucher.BranchId;

                                    }
                                if (voucher.SubsidiaryAccountId != null)
                                    if (voucher.SubsidiaryAccountId > 0)
                                    {
                                        creditDtl.SubsidiaryAccountId = (int)voucher.SubsidiaryAccountId;
                                    }

                                if (voucher.DepartmentId != null)
                                    if (voucher.DepartmentId > 0)
                                    {
                                        creditDtl.DepartmentId = voucher.DepartmentId;
                                    }

                                if (voucher.DivisionId != null)
                                    if (voucher.DivisionId > 0)
                                    {
                                        creditDtl.DivisionId = voucher.DivisionId;
                                    }
                                if (voucher.SectionId != null)
                                    if (voucher.SectionId > 0)
                                    {
                                        creditDtl.SectionId = voucher.SectionId;
                                    }
                                #endregion "Entity Assignments"


                                creditDtl.AccountsPayableConfigId = vDetail.AccountsPayableConfigId;
                                creditDtl.AccountsPayableId = vDetail.AccountsPayableId;
                                creditDtl.AccountsPayableNonTradeId = vDetail.AccountsPayableNonTradeId;

                                creditDtl.AccountsReceivableConfigId = vDetail.AccountsReceivableConfigId;
                                creditDtl.AccountsReceivableId = vDetail.AccountsReceivableId;
                                creditDtl.AccountsReceivableNonTradeId = vDetail.AccountsReceivableNonTradeId;

                                //creditDtl.AdditionalInfo = vDetail.Remarks;
                                creditDtl.CostCenterId = vDetail.CostCenterId;
                                creditDtl.LedgerId = vDetail.LedgerId;
                                creditDtl.PurchaseRequestId = vDetail.PurchaseRequestId;
                                creditDtl.TransactionDate = voucherHeader.TransactionDate;

                                creditDtl.VoucherId = vDetail.VoucherId;
                                creditDtl.VoucherDetailId = vDetail.VoucherDetailId;
                                creditDtl.TransactionDate = voucherHeader.TransactionDate;
                                creditDtl.IsCancelled = false;
                                creditDtl.PreviousDebit = vDetail.Debit;
                                creditDtl.PreviousCredit = vDetail.Credit;

                                creditDtl.Credit = Convert.ToDecimal(app.TotalAmount) - app.VAT_OutputAmount;
                                creditDtl.AccountId = vDetail.AccountId;
                                creditDtl.AccountsReceivableConfigId = vDetail.AccountsReceivableConfigId;
                                creditDtl.AccountsReceivableId = vDetail.AccountsReceivableId;

                                voucher.Detail.Add(creditDtl);
                                continue;
                            }

                            if (vDetail.AccountId == app.FreightIncomeAccountId && isFreightIncomeExist)
                            {
                                creditDtl.Debit = 0;

                                #region "Entity Assignments"
                                if (voucher.ProviderId != null)
                                    if (voucher.ProviderId > 0)
                                    {
                                        creditDtl.ProviderId = voucher.ProviderId;

                                    }
                                if (voucher.CustomerId != null)
                                    if (voucher.CustomerId > 0)
                                    {
                                        creditDtl.CustomerId = voucher.CustomerId;
                                    }
                                if (voucher.ContactId != null)
                                    if (voucher.ContactId > 0)
                                    {
                                        creditDtl.ContactId = voucher.ContactId;

                                    }
                                if (voucher.ClientId != null)
                                    if (voucher.ContactId > 0)
                                    {
                                        creditDtl.ClientId = voucher.ClientId;
                                    }

                                if (voucher.PersonnelId != null)
                                    if (voucher.PersonnelId > 0)
                                    {
                                        creditDtl.PersonnelId = voucher.PersonnelId;
                                    }

                                if (voucher.MemberId != null)
                                    if (voucher.MemberId > 0)
                                    {
                                        creditDtl.MemberId = voucher.MemberId;
                                    }

                                if (voucher.BranchId != null)
                                    if (voucher.BranchId > 0)
                                    {
                                        creditDtl.BranchId = voucher.BranchId;

                                    }
                                if (voucher.SubsidiaryAccountId != null)
                                    if (voucher.SubsidiaryAccountId > 0)
                                    {
                                        creditDtl.SubsidiaryAccountId = (int)voucher.SubsidiaryAccountId;
                                    }

                                if (voucher.DepartmentId != null)
                                    if (voucher.DepartmentId > 0)
                                    {
                                        creditDtl.DepartmentId = voucher.DepartmentId;
                                    }

                                if (voucher.DivisionId != null)
                                    if (voucher.DivisionId > 0)
                                    {
                                        creditDtl.DivisionId = voucher.DivisionId;
                                    }
                                if (voucher.SectionId != null)
                                    if (voucher.SectionId > 0)
                                    {
                                        creditDtl.SectionId = voucher.SectionId;
                                    }
                                #endregion "Entity Assignments"


                                creditDtl.AccountsPayableConfigId = vDetail.AccountsPayableConfigId;
                                creditDtl.AccountsPayableId = vDetail.AccountsPayableId;
                                creditDtl.AccountsPayableNonTradeId = vDetail.AccountsPayableNonTradeId;

                                creditDtl.AccountsReceivableConfigId = vDetail.AccountsReceivableConfigId;
                                creditDtl.AccountsReceivableId = vDetail.AccountsReceivableId;
                                creditDtl.AccountsReceivableNonTradeId = vDetail.AccountsReceivableNonTradeId;

                                //creditDtl.AdditionalInfo = vDetail.Remarks;
                                creditDtl.CostCenterId = vDetail.CostCenterId;
                                creditDtl.LedgerId = vDetail.LedgerId;
                                creditDtl.PurchaseRequestId = vDetail.PurchaseRequestId;
                                creditDtl.TransactionDate = voucherHeader.TransactionDate;

                                creditDtl.VoucherId = vDetail.VoucherId;
                                creditDtl.VoucherDetailId = vDetail.VoucherDetailId;
                                creditDtl.IsCancelled = false;
                                creditDtl.PreviousDebit = vDetail.Debit;
                                creditDtl.PreviousCredit = vDetail.Credit;

                                creditDtl.PreviousCredit = vDetail.Credit;
                                creditDtl.Credit = Convert.ToDecimal(app.FreightInAmount);

                                creditDtl.AccountId = (int)app.FreightIncomeAccountId;
                                creditDtl.AccountsReceivableConfigId = app.ARConfig.AccountsReceivableConfigId;
                                creditDtl.AccountsReceivableId = vDetail.AccountsReceivableId;


                                voucher.Detail.Add(creditDtl);
                                continue;

                            }

                        }
                    }


                    if (app.FreightInAmount > 0 && !isFreightReceivableExist)
                    {
                        creditDtl = new McREAD.GlobalClasses.cVoucherDetail();
                        creditDtl.VoucherId = voucherHeader.VoucherId;

                        creditDtl.Debit = 0;
                        #region "Entity Assignments"
                        if (voucher.ProviderId != null)
                            if (voucher.ProviderId > 0)
                            {
                                creditDtl.ProviderId = voucher.ProviderId;

                            }
                        if (voucher.CustomerId != null)
                            if (voucher.CustomerId > 0)
                            {
                                creditDtl.CustomerId = voucher.CustomerId;
                            }
                        if (voucher.ContactId != null)
                            if (voucher.ContactId > 0)
                            {
                                creditDtl.ContactId = voucher.ContactId;

                            }
                        if (voucher.ClientId != null)
                            if (voucher.ContactId > 0)
                            {
                                creditDtl.ClientId = voucher.ClientId;
                            }

                        if (voucher.PersonnelId != null)
                            if (voucher.PersonnelId > 0)
                            {
                                creditDtl.PersonnelId = voucher.PersonnelId;
                            }

                        if (voucher.MemberId != null)
                            if (voucher.MemberId > 0)
                            {
                                creditDtl.MemberId = voucher.MemberId;
                            }

                        if (voucher.BranchId != null)
                            if (voucher.BranchId > 0)
                            {
                                creditDtl.BranchId = voucher.BranchId;

                            }
                        if (voucher.SubsidiaryAccountId != null)
                            if (voucher.SubsidiaryAccountId > 0)
                            {
                                creditDtl.SubsidiaryAccountId = (int)voucher.SubsidiaryAccountId;
                            }

                        if (voucher.DepartmentId != null)
                            if (voucher.DepartmentId > 0)
                            {
                                creditDtl.DepartmentId = voucher.DepartmentId;
                            }

                        if (voucher.DivisionId != null)
                            if (voucher.DivisionId > 0)
                            {
                                creditDtl.DivisionId = voucher.DivisionId;
                            }
                        if (voucher.SectionId != null)
                            if (voucher.SectionId > 0)
                            {
                                creditDtl.SectionId = voucher.SectionId;
                            }
                        #endregion "Entity Assignments"


                        creditDtl.PreviousCredit = 0;
                        creditDtl.Debit = Convert.ToDecimal(app.FreightInAmount);

                        creditDtl.AccountId = (int)app.FreightReceivableAccountId;

                        voucher.Detail.Add(creditDtl);

                    }



                    if (app.FreightInAmount > 0 && !isFreightIncomeExist)
                    {
                        creditDtl = new McREAD.GlobalClasses.cVoucherDetail();
                        creditDtl.VoucherId = voucherHeader.VoucherId;

                        creditDtl.Debit = 0;
                        #region "Entity Assignments"
                        if (voucher.ProviderId != null)
                            if (voucher.ProviderId > 0)
                            {
                                creditDtl.ProviderId = voucher.ProviderId;

                            }
                        if (voucher.CustomerId != null)
                            if (voucher.CustomerId > 0)
                            {
                                creditDtl.CustomerId = voucher.CustomerId;
                            }
                        if (voucher.ContactId != null)
                            if (voucher.ContactId > 0)
                            {
                                creditDtl.ContactId = voucher.ContactId;

                            }
                        if (voucher.ClientId != null)
                            if (voucher.ContactId > 0)
                            {
                                creditDtl.ClientId = voucher.ClientId;
                            }

                        if (voucher.PersonnelId != null)
                            if (voucher.PersonnelId > 0)
                            {
                                creditDtl.PersonnelId = voucher.PersonnelId;
                            }

                        if (voucher.MemberId != null)
                            if (voucher.MemberId > 0)
                            {
                                creditDtl.MemberId = voucher.MemberId;
                            }

                        if (voucher.BranchId != null)
                            if (voucher.BranchId > 0)
                            {
                                creditDtl.BranchId = voucher.BranchId;

                            }
                        if (voucher.SubsidiaryAccountId != null)
                            if (voucher.SubsidiaryAccountId > 0)
                            {
                                creditDtl.SubsidiaryAccountId = (int)voucher.SubsidiaryAccountId;
                            }

                        if (voucher.DepartmentId != null)
                            if (voucher.DepartmentId > 0)
                            {
                                creditDtl.DepartmentId = voucher.DepartmentId;
                            }

                        if (voucher.DivisionId != null)
                            if (voucher.DivisionId > 0)
                            {
                                creditDtl.DivisionId = voucher.DivisionId;
                            }
                        if (voucher.SectionId != null)
                            if (voucher.SectionId > 0)
                            {
                                creditDtl.SectionId = voucher.SectionId;
                            }
                        #endregion "Entity Assignments"


                        creditDtl.PreviousCredit = 0;
                        creditDtl.Credit = Convert.ToDecimal(app.FreightInAmount);

                        creditDtl.AccountId = (int)app.FreightIncomeAccountId;

                        voucher.Detail.Add(creditDtl);

                    }

                    if (!isVATOutputExist && Convert.ToDecimal(app.VAT_OutputAmount) > 0)
                    {
                        creditDtl = new McREAD.GlobalClasses.cVoucherDetail();
                        creditDtl.VoucherId = voucherHeader.VoucherId;

                        creditDtl.Debit = 0;

                        #region "Entity Assignments"
                        if (voucher.ProviderId != null)
                            if (voucher.ProviderId > 0)
                            {
                                creditDtl.ProviderId = voucher.ProviderId;

                            }
                        if (voucher.CustomerId != null)
                            if (voucher.CustomerId > 0)
                            {
                                creditDtl.CustomerId = voucher.CustomerId;
                            }
                        if (voucher.ContactId != null)
                            if (voucher.ContactId > 0)
                            {
                                creditDtl.ContactId = voucher.ContactId;

                            }
                        if (voucher.ClientId != null)
                            if (voucher.ContactId > 0)
                            {
                                creditDtl.ClientId = voucher.ClientId;
                            }

                        if (voucher.PersonnelId != null)
                            if (voucher.PersonnelId > 0)
                            {
                                creditDtl.PersonnelId = voucher.PersonnelId;
                            }

                        if (voucher.MemberId != null)
                            if (voucher.MemberId > 0)
                            {
                                creditDtl.MemberId = voucher.MemberId;
                            }

                        if (voucher.BranchId != null)
                            if (voucher.BranchId > 0)
                            {
                                creditDtl.BranchId = voucher.BranchId;

                            }
                        if (voucher.SubsidiaryAccountId != null)
                            if (voucher.SubsidiaryAccountId > 0)
                            {
                                creditDtl.SubsidiaryAccountId = (int)voucher.SubsidiaryAccountId;
                            }

                        if (voucher.DepartmentId != null)
                            if (voucher.DepartmentId > 0)
                            {
                                creditDtl.DepartmentId = voucher.DepartmentId;
                            }

                        if (voucher.DivisionId != null)
                            if (voucher.DivisionId > 0)
                            {
                                creditDtl.DivisionId = voucher.DivisionId;
                            }
                        if (voucher.SectionId != null)
                            if (voucher.SectionId > 0)
                            {
                                creditDtl.SectionId = voucher.SectionId;
                            }
                        #endregion "Entity Assignments"

                        creditDtl.PreviousCredit = 0;
                        creditDtl.Credit = Convert.ToDecimal(app.VAT_OutputAmount);

                        creditDtl.AccountId = (int)app.VAT_OutputAccountId;

                        if (app.VAT_OutputRemarks != null)
                            creditDtl.Remarks = app.VAT_OutputRemarks;

                        voucher.Detail.Add(creditDtl);
                    }



                }
      
            }
            //if new document
            else
            {
                if (!app.IsFreightOnly)
                {
                    debitDtl = new McREAD.GlobalClasses.cVoucherDetail();

                    if (app.ProviderId != null)
                        debitDtl.ProviderId = app.ProviderId;
                    if (app.CustomerId != null)
                        debitDtl.CustomerId = app.CustomerId;
                    if (app.ClientId != null)
                        debitDtl.ClientId = app.ClientId;
                    if (app.ContactId != null)
                        debitDtl.ContactId = app.ContactId;
                    if (app.PersonnelId != null)
                        debitDtl.PersonnelId = app.PersonnelId;
                    if (app.MemberId != null)
                        debitDtl.MemberId = app.MemberId;
                    if (app.BranchId != null)
                        debitDtl.BranchId = app.BranchId;
                    if (app.SubsidiaryAccountId != null)
                        debitDtl.SubsidiaryAccountId = app.SubsidiaryAccountId;
                    if (app.DepartmentId != null)
                        debitDtl.DepartmentId = app.DepartmentId;
                    if (app.DivisionId != null)
                        debitDtl.DivisionId = app.DivisionId;
                    if (app.SectionId != null)
                        debitDtl.SectionId = app.SectionId;

                    //debitDtl.VoucherId = app.VoucherId;
                    debitDtl.AccountId = app.ARConfig.DebitAccountId;

                    debitDtl.Debit = Convert.ToDecimal(app.TotalAmount);

                    if (app.IsFreightOnly)
                        debitDtl.Debit = app.FreightInAmount;
                    if (ARTrade != null)
                        debitDtl.AccountsReceivableId = ARTrade.AccountsReceivableId;

                    debitDtl.AccountsReceivableConfigId = app.ARConfig.AccountsReceivableConfigId;

                    debitDtl.TransactionDate = app.TransactionDate;

                    voucher.Detail.Add(debitDtl);
                }

                if (app.VAT_OutputAmount > 0)
                {
                    creditDtl = new McREAD.GlobalClasses.cVoucherDetail();

                    if (app.ProviderId != null)
                        creditDtl.ProviderId = app.ProviderId;
                    if (app.CustomerId != null)
                        creditDtl.CustomerId = app.CustomerId;
                    if (app.ClientId != null)
                        creditDtl.ClientId = app.ClientId;
                    if (app.ContactId != null)
                        creditDtl.ContactId = app.ContactId;
                    if (app.PersonnelId != null)
                        creditDtl.PersonnelId = app.PersonnelId;
                    if (app.MemberId != null)
                        creditDtl.MemberId = app.MemberId;
                    if (app.BranchId != null)
                        creditDtl.BranchId = app.BranchId;
                    if (app.SubsidiaryAccountId != null)
                        creditDtl.SubsidiaryAccountId = app.SubsidiaryAccountId;
                    if (app.DepartmentId != null)
                        creditDtl.DepartmentId = app.DepartmentId;
                    if (app.DivisionId != null)
                        creditDtl.DivisionId = app.DivisionId;
                    if (app.SectionId != null)
                        creditDtl.SectionId = app.SectionId;
                    //creditDtl.VoucherId = app.VoucherId;
                    creditDtl.AccountId = (int)app.VAT_OutputAccountId;
                    creditDtl.Credit = Convert.ToDecimal(app.VAT_OutputAmount);
                    if (app.VAT_OutputRemarks != null)
                        creditDtl.Remarks = app.VAT_OutputRemarks;
                    //  creditDtl.AccountsReceivableId = ARTrade.AccountsReceivableId;
                    creditDtl.AccountsReceivableConfigId = app.ARConfig.AccountsReceivableConfigId;

                    creditDtl.TransactionDate = app.TransactionDate;

                    voucher.Detail.Add(creditDtl);
                }

                if (app.FreightInAmount > 0 || (app.FreightInAmount > 0 && app.IsFreightOnly))
                {
                    var ARFreightConfig = AccountsReceivableConfig.GetByDebitAccountId((int)app.FreightReceivableAccountId);

                    debitDtl = new McREAD.GlobalClasses.cVoucherDetail();

                    if (app.ProviderId != null)
                        debitDtl.ProviderId = app.ProviderId;
                    if (app.CustomerId != null)
                        debitDtl.CustomerId = app.CustomerId;
                    if (app.ClientId != null)
                        debitDtl.ClientId = app.ClientId;
                    if (app.ContactId != null)
                        debitDtl.ContactId = app.ContactId;
                    if (app.PersonnelId != null)
                        debitDtl.PersonnelId = app.PersonnelId;
                    if (app.MemberId != null)
                        debitDtl.MemberId = app.MemberId;
                    if (app.BranchId != null)
                        debitDtl.BranchId = app.BranchId;
                    if (app.SubsidiaryAccountId != null)
                        debitDtl.SubsidiaryAccountId = app.SubsidiaryAccountId;
                    if (app.DepartmentId != null)
                        debitDtl.DepartmentId = app.DepartmentId;
                    if (app.DivisionId != null)
                        debitDtl.DivisionId = app.DivisionId;
                    if (app.SectionId != null)
                        debitDtl.SectionId = app.SectionId;

                    //debitDtl.VoucherId = app.VoucherId;
                    debitDtl.AccountId = (int)app.FreightReceivableAccountId;

                    debitDtl.Debit = app.FreightInAmount;

                    debitDtl.AccountsReceivableConfigId = ARFreightConfig.AccountsReceivableConfigId;

                    debitDtl.TransactionDate = app.TransactionDate;

                    voucher.Detail.Add(debitDtl);



                    creditDtl = new McREAD.GlobalClasses.cVoucherDetail();

                    //creditDtl.VoucherId = app.VoucherId;
                    creditDtl.AccountId = (int)app.FreightIncomeAccountId;

                    creditDtl.Credit = Convert.ToDecimal(app.FreightInAmount);

                    if (app.ProviderId != null)
                        creditDtl.ProviderId = app.ProviderId;
                    if (app.CustomerId != null)
                        creditDtl.CustomerId = app.CustomerId;
                    if (app.ClientId != null)
                        creditDtl.ClientId = app.ClientId;
                    if (app.ContactId != null)
                        creditDtl.ContactId = app.ContactId;
                    if (app.PersonnelId != null)
                        creditDtl.PersonnelId = app.PersonnelId;
                    if (app.MemberId != null)
                        creditDtl.MemberId = app.MemberId;
                    if (app.BranchId != null)
                        creditDtl.BranchId = app.BranchId;
                    if (app.SubsidiaryAccountId != null)
                        creditDtl.SubsidiaryAccountId = app.SubsidiaryAccountId;
                    if (app.DepartmentId != null)
                        creditDtl.DepartmentId = app.DepartmentId;
                    if (app.DivisionId != null)
                        creditDtl.DivisionId = app.DivisionId;
                    if (app.SectionId != null)
                        creditDtl.SectionId = app.SectionId;

                    creditDtl.TransactionDate = app.TransactionDate;
                    if (app.VAT_OutputRemarks != null)
                        creditDtl.Remarks = app.Remarks;
                    //creditDtl.AccountsReceivableId = ARTrade.AccountsReceivableId;
                    //creditDtl.AccountsReceivableConfigId = app.ARConfig.AccountsReceivableConfigId;

                    voucher.Detail.Add(creditDtl);


                }

                if (!app.IsFreightOnly)
                {
                    creditDtl = new McREAD.GlobalClasses.cVoucherDetail();

                    //creditDtl.VoucherId = app.VoucherId;
                    creditDtl.AccountId = app.ARConfig.CreditAccountId;
                    creditDtl.Credit = Convert.ToDecimal(app.TotalAmount) - Convert.ToDecimal(app.VAT_OutputAmount);

                    if (app.ProviderId != null)
                        creditDtl.ProviderId = app.ProviderId;
                    if (app.CustomerId != null)
                        creditDtl.CustomerId = app.CustomerId;
                    if (app.ClientId != null)
                        creditDtl.ClientId = app.ClientId;
                    if (app.ContactId != null)
                        creditDtl.ContactId = app.ContactId;
                    if (app.PersonnelId != null)
                        creditDtl.PersonnelId = app.PersonnelId;
                    if (app.MemberId != null)
                        creditDtl.MemberId = app.MemberId;
                    if (app.BranchId != null)
                        creditDtl.BranchId = app.BranchId;
                    if (app.SubsidiaryAccountId != null)
                        creditDtl.SubsidiaryAccountId = app.SubsidiaryAccountId;
                    if (app.DepartmentId != null)
                        creditDtl.DepartmentId = app.DepartmentId;
                    if (app.DivisionId != null)
                        creditDtl.DivisionId = app.DivisionId;
                    if (app.SectionId != null)
                        creditDtl.SectionId = app.SectionId;

                    creditDtl.TransactionDate = app.TransactionDate;

                    // creditDtl.AccountsReceivableId = ARTrade.AccountsReceivableId;
                    creditDtl.AccountsReceivableConfigId = app.ARConfig.AccountsReceivableConfigId;

                    if (app.AR_Remarks != null)
                        creditDtl.Remarks = app.AR_Remarks;

                    voucher.Detail.Add(creditDtl);

                }


            }



            voucherHeader = Globals.GenerateVoucher(voucher, session: session);

            return voucherHeader;
        }

 
            #endregion "Close Unpaid Account"



        



        public VoucherHeader AdjustARTradeEntry(ARParameter app = null, bool isNotify = true, bool IsEdit = false, Session session = null)
        {
            if (session == null)
                session = new Session();

            VoucherHeader voucherHeader = null;

            /*

            VoucherHeader voucherHeader = null;

            //  try
            //  {

            if (app == null)
            {
                app = new ARParameter();
                // if (this.lookUpEditProvider.EditValue != null)
                //    app.ProviderId = Convert.ToInt32(lookUpEditProvider.EditValue);
                if (this.Provider != null)
                    app.ProviderId = Provider.ProviderId;
                if (this.Customer != null)
                    app.CustomerId = this.Customer.CustomerId;
                if (this.Client != null)
                    app.ClientId = this.Client.ClientId;
                if (this.Contact != null)
                    app.ContactId = this.Contact.ContactId;
                if (this.Personnel != null)
                    app.PersonnelId = this.Personnel.PersonnelId;
                if (this.Member != null)
                    app.MemberId = this.Member.MemberId;
                if (this.Branch != null)
                    app.BranchId = this.Branch.BranchId;

                app.TransactionDate = Convert.ToDateTime(dateEditTransactionDate.EditValue);
                app.TotalAmount = Convert.ToDouble(this.calcEditAmount.EditValue);
                app.Particulars = textEditParticulars.Text;
                app.DueDate = Convert.ToDateTime(dateEditDueDate.EditValue);
                if (textEditReferenceDoc.EditValue != null)
                    app.ReferenceDoc2 = textEditReferenceDoc.EditValue.ToString();
                app.ARAccountId = Convert.ToInt32(lookUpEditARAccountId.EditValue);
                app.ARConfig = arConfig;
                app.SessionUser = Enterprise.Controls.Globals.LoggedPersonnel;


                //app.Provider = Provider;
                // apConfig = 
            }


            XPCollection ARTrades = null;
            if (AccountsReceivableTrade.IsExist(app.ReferenceDoc, out ARTrades, hostBranchId: Enterprise.Controls.Globals.DefaultBranch.BranchId, session: session, providerId: app.ProviderId, customerId: app.CustomerId, contactId: app.ContactId, personnelId: app.PersonnelId, memberId: app.MemberId, branchId: app.BranchId, subsidiaryAccountId: app.SubsidiaryAccountId))
            {
                if (!IsEdit)
                {
                    if (isNotify)
                    {
                        string msg = "";
                        foreach (AccountsReceivableTrade ap in ARTrades)
                        {
                            string entityName = string.Empty;
                            if (app.ProviderId != null)
                                if (app.ProviderId > 0)
                                {
                                    entityName = Provider.GetByProviderId((int)app.ProviderId, session: session).ProviderName;
                                }
                            if (app.SubsidiaryAccountId != null)
                                if (app.SubsidiaryAccountId > 0)
                                {
                                    entityName = SubsidiaryAccount.GetBySubsidiaryAccountId((int)app.SubsidiaryAccountId, session: session).AccountName;
                                }
                            if (app.CustomerId != null)
                                if (app.CustomerId > 0)
                                {
                                    entityName = Customer.GetByCustomerId((int)app.CustomerId, session: session).CustomerName;
                                }
                            if (app.ClientId != null)
                                if (app.ClientId > 0)
                                {
                                    entityName = Client.GetByClientId((int)app.ClientId, session: session).ClientName;
                                }
                            if (app.ContactId != null)
                                if (app.ContactId > 0)
                                {
                                    entityName = Contact.GetByContactId((int)app.ContactId, session: session).ContactName;
                                }
                            if (app.PersonnelId != null)
                                if (app.PersonnelId > 0)
                                {
                                    entityName = Personnel.GetByPersonnelId((int)app.PersonnelId, session: session).PersonName;
                                }
                            if (app.BranchId != null)
                                if (app.BranchId > 0)
                                {
                                    entityName = Branch.GetByBranchId((int)app.BranchId, session: session).BranchName;
                                }
                            if (app.MemberId != null)
                                if (app.MemberId > 0)
                                {
                                    entityName = Member.GetByMemberId((int)app.MemberId, session: session).MemberName;
                                }


                            // var docNo = DocumentLog.GetByDocumentId((int)ap.DocumentId, session: session);
                            msg += "Ref: " + ap.Reference.Trim();
                            msg += ", Amount: " + string.Format("{0:n2}", ap.Amount);
                            msg += " Customer: " + entityName.ToString().Trim();
                            msg += " TransDate: " + ap.TransactionDate.ToShortDateString() + "\n";
                        }

                        // System.Windows.Forms.MessageBox.Show("Duplicate entry exist. Saving ABORTED", "Duplicate Detected", System.Windows.Forms.MessageBoxButtons.OK);
                        var dialogResult = System.Windows.Forms.MessageBox.Show(msg + "\n ABORT transaction?", "Duplicate Detected", System.Windows.Forms.MessageBoxButtons.YesNo);
                        if (dialogResult == System.Windows.Forms.DialogResult.Yes)
                            return null;

                    }
                }
            }
            
                        {
                            xctlVoucherHeader ctlVoucherHeader1 = new xctlVoucherHeader();

                            ctlVoucherHeader1.DocCode = "ARV";
                            //if (app.DocumentId != null)
                            //{
                            //    ctlVoucherHeader1.VoucherHeader = VoucherHeader.GetByDocumentId((int)app.DocumentId, session: session);

                            //    if (ctlVoucherHeader1.VoucherHeader != null)
                            //    {
                            //        DocumentLog docLog = DocumentLog.GetByDocumentId((int)app.DocumentId, session: session);
                            //        ctlVoucherHeader1.VoucherHeader = ctlVoucherHeader1.Save(VoucherHeader.GetByDocumentId((int)app.DocumentId), "Edit " + docLog.BranchDocNo, isValidated: true, transactionId: app.RRTransactionId, session: session);
                            //        ARTrade = AccountsPayableTrade.GetByDocumentId((int)app.DocumentId, session: session);
                            //        if (ARTrade == null)
                            //        {
                            //            voucherHeader = ctlVoucherHeader1.Save("A/P Trade Entry", true, app.RRTransactionId, session: session);
                            //            ARTrade = new AccountsPayableTrade(session);
                            //            ARTrade.DocumentId = voucherHeader.DocumentId;
                            //        }
                            //        voucherHeader = ctlVoucherHeader1.VoucherHeader;
                            //    }
                            //    else
                            //    {
                            //        voucherHeader = ctlVoucherHeader1.Save("A/P Trade Entry", true, app.RRTransactionId, session: session, ReferenceDoc1: app.ReferenceDoc, referenceDoc2: app.ReferenceDoc2);
                            //        ARTrade = new AccountsPayableTrade(session);
                            //        ARTrade.DocumentId = voucherHeader.DocumentId;
                            //    }

                            //}
                            if (app.ProviderId > 0)
                            {
                                ctlVoucherHeader1.ProviderId = app.ProviderId;

                                var entity = Provider.GetByProviderId((int)app.ProviderId);
                                ctlVoucherHeader1.VoucherHeaderName = entity.ProviderName;
                            }
                            if (app.CustomerId != null)
                                if (app.CustomerId > 0)
                                {
                                    ctlVoucherHeader1.CustomerId = app.CustomerId;

                                    var entity = Customer.GetByCustomerId(Convert.ToInt32(app.CustomerId), session: session);
                                    ctlVoucherHeader1.VoucherHeaderName = entity.CustomerName;
                                }
                            if (app.ClientId != null)
                                if (app.ClientId > 0)
                                {
                                    ctlVoucherHeader1.ClientId = app.ClientId;

                                    var entity = Client.GetByClientId(Convert.ToInt32(app.ClientId), session: session);
                                    ctlVoucherHeader1.VoucherHeaderName = entity.ClientName;
                                }
                            if (app.ContactId != null)
                                if (app.ContactId > 0)
                                {
                                    ctlVoucherHeader1.ContactId = app.ContactId;

                                    var entity = Contact.GetByContactId(Convert.ToInt32(app.ContactId), session: session);
                                    ctlVoucherHeader1.VoucherHeaderName = entity.ContactName;
                                }
                            if (app.PersonnelId != null)
                                if (app.PersonnelId > 0)
                                {
                                    ctlVoucherHeader1.PersonnelId = app.PersonnelId;

                                    var entity = Personnel.GetByPersonnelId(Convert.ToInt32(app.PersonnelId), session: session);
                                    ctlVoucherHeader1.VoucherHeaderName = entity.PersonName;
                                }
                            if (app.MemberId != null)
                                if (app.MemberId > 0)
                                {
                                    ctlVoucherHeader1.MemberId = app.MemberId;

                                    var entity = Member.GetByMemberId(Convert.ToInt32(app.MemberId), session: session);
                                    ctlVoucherHeader1.VoucherHeaderName = entity.MemberName;
                                }

                            if (app.BranchId != null)
                                if (app.BranchId > 0)
                                {
                                    ctlVoucherHeader1.BranchId = app.BranchId;

                                    var entity = Branch.GetByBranchId(Convert.ToInt32(app.BranchId), session: session);
                                    ctlVoucherHeader1.VoucherHeaderName = entity.BranchName;
                                }

                            if (app.SubsidiaryAccountId != null)
                                if (app.SubsidiaryAccountId > 0)
                                {
                                    ctlVoucherHeader1.SubsidiaryAccountId = (int)app.SubsidiaryAccountId;

                                    var entity = SubsidiaryAccount.GetBySubsidiaryAccountId(Convert.ToInt32(app.SubsidiaryAccountId), session: session);
                                    ctlVoucherHeader1.VoucherHeaderName = entity.AccountName;
                                }

                            if (app.DepartmentId != null)
                                if (app.DepartmentId > 0)
                                {
                                    ctlVoucherHeader1.DepartmentId = app.DepartmentId;

                                    var entity = Department.GetByDepartmentId(Convert.ToInt32(app.DepartmentId), session: session);
                                    ctlVoucherHeader1.VoucherHeaderName = entity.DepartmentName;
                                }

                            if (app.DivisionId != null)
                                if (app.DivisionId > 0)
                                {
                                    ctlVoucherHeader1.DivisionId = app.DivisionId;

                                    var entity = Division.GetByDivisionId(Convert.ToInt32(app.DivisionId), session: session);
                                    ctlVoucherHeader1.VoucherHeaderName = entity.DivisionName;
                                }

                            if (app.SectionId != null)
                                if (app.SectionId > 0)
                                {
                                    ctlVoucherHeader1.SectionId = app.SectionId;

                                    var entity = Section.GetBySectionId(Convert.ToInt32(app.SectionId), session: session);
                                    ctlVoucherHeader1.VoucherHeaderName = entity.SectionName;
                                }

                            ctlVoucherHeader1.TransactionDate = app.TransactionDate;

                            if (app.IsFreightOnly)
                                ctlVoucherHeader1.TotalAmount = Convert.ToDouble(app.FreightInAmount);
                            else
                                ctlVoucherHeader1.TotalAmount = Convert.ToDouble(app.TotalAmount);

                            ctlVoucherHeader1.Tag = app.SessionUser;

                            ctlVoucherHeader1.Particulars = app.Particulars;
                            ctlVoucherHeader1.DocReference = app.ReferenceDoc;

                            AccountsReceivableTrade ARTrade = null;
                            AccountsReceivableTradeLedger ARTradeLedger = null;

                            if (app.DocumentId != null)
                            {
                                ctlVoucherHeader1.VoucherHeader = VoucherHeader.GetByDocumentId((int)app.DocumentId, session: session);
                                if (ctlVoucherHeader1.VoucherHeader != null)
                                {
                                    DocumentLog docLog = DocumentLog.GetByDocumentId((int)app.DocumentId, session: session);
                                    ctlVoucherHeader1.VoucherHeader = ctlVoucherHeader1.Save(VoucherHeader.GetByDocumentId((int)app.DocumentId), "Edit " + docLog.BranchDocNo, isValidated: true, transactionId: app.DRTransactionId, session: session, ReferenceDoc1: app.ReferenceDoc, referenceDoc2: app.ReferenceDoc2);

                                    ARTrade = AccountsReceivableTrade.GetByDocumentId((int)app.DocumentId, session: session);
                                    if (ARTrade == null)
                                    {
                                        voucherHeader = ctlVoucherHeader1.Save("A/R Trade Entry", true, app.DRTransactionId, session: session, ReferenceDoc1: app.ReferenceDoc, referenceDoc2: app.ReferenceDoc2);
                                        ARTrade = new AccountsReceivableTrade(session);
                                        ARTrade.DocumentId = voucherHeader.DocumentId;
                                        ARTrade.Reference = ((DocumentInfoView)DocumentInfoView.GetByDocumentId((int)voucherHeader.DocumentId)).DocNo;
                                    }
                                    voucherHeader = ctlVoucherHeader1.VoucherHeader;
                                }
                                else
                                {
                                    voucherHeader = ctlVoucherHeader1.Save("A/R Trade Entry", true, app.DRTransactionId, session: session, ReferenceDoc1: app.ReferenceDoc, referenceDoc2: app.ReferenceDoc2);
                                    ARTrade = new AccountsReceivableTrade(session);
                                    ARTrade.DocumentId = voucherHeader.DocumentId;
                                    ARTrade.Reference = ((DocumentInfoView)DocumentInfoView.GetByDocumentId((int)voucherHeader.DocumentId)).DocNo;

                                }
                            }
                            else
                            {
                                voucherHeader = ctlVoucherHeader1.Save("A/R Trade Entry", true, app.DRTransactionId, session: session, ReferenceDoc1: app.ReferenceDoc, referenceDoc2: app.ReferenceDoc2);
                                ARTrade = new AccountsReceivableTrade(session);
                                ARTrade.DocumentId = voucherHeader.DocumentId;
                                ARTrade.Reference = ((DocumentInfoView)DocumentInfoView.GetByDocumentId((int)voucherHeader.DocumentId)).DocNo;

                            }

                            //  if (apConfig != null)
                            //     ARTrade.AccountsReceivableConfigId = apConfig.AccountsReceivableConfigId;

                            ARTrade.TransactionDate = voucherHeader.TransactionDate;

                            if (voucherHeader.ProviderId != null)
                                ARTrade.ProviderId = voucherHeader.ProviderId;
                            if (voucherHeader.CustomerId != null)
                                ARTrade.CustomerId = voucherHeader.CustomerId;
                            if (voucherHeader.ClientId != null)
                                ARTrade.ClientId = voucherHeader.ClientId;
                            if (voucherHeader.PersonnelId != null)
                                ARTrade.PersonnelId = voucherHeader.PersonnelId;
                            if (voucherHeader.ContactId != null)
                                ARTrade.ContactId = voucherHeader.ContactId;
                            if (voucherHeader.MemberId != null)
                                ARTrade.MemberId = voucherHeader.MemberId;
                            if (voucherHeader.BranchId != null)
                                ARTrade.BranchId = voucherHeader.BranchId;
                            if (voucherHeader.SubsidiaryAccountId != null)
                                ARTrade.SubsidiaryAccountId = voucherHeader.SubsidiaryAccountId;

                            ARTrade.IsCancelled = false;

                            if (app.ARConfig != null)
                            {
                                ARTrade.AccountsReceivableConfigId = Convert.ToInt32(app.ARConfig.AccountsReceivableConfigId);
                                ARTrade.AccountId = Convert.ToInt32(app.ARConfig.CreditAccountId);
                            }
                            if (app.IsFreightOnly)
                            {
                                ARTrade.Amount = app.FreightInAmount;
                                ARTrade.AccountId = Convert.ToInt32(app.FreightIncomeAccountId);
                            }
                            else
                                ARTrade.Amount = Convert.ToDecimal(app.TotalAmount) + app.FreightInAmount;

                            ARTrade.Balance = ARTrade.Amount;

                            ARTrade.DueDate = app.DueDate;

                            if (app.ReferenceDoc != null)
                            {
                                ARTrade.Reference = app.ReferenceDoc;
                            }
                            if (app.ReferenceDoc2 != null)
                            {
                                ARTrade.CustomerReference = app.ReferenceDoc2;
                            }

                            if (app.SalesHeaderId > 0)
                            {
                                ARTrade.SalesHeaderId = app.SalesHeaderId;
                                if (app.SalesHeader == null)
                                {
                                    app.SalesHeader = SalesHeader.GetBySalesHeaderId(app.SalesHeaderId);
                                }
                                app.SalesHeader.VoucherId = voucherHeader.VoucherId;
                                app.SalesHeader.Save();
                                app.SalesHeader.Reload();

                            }

                            ARTrade.HostBranchId = Enterprise.Controls.Globals.DefaultBranch.BranchId;
                            ARTrade.Save();
                            ARTrade.Reload();

                            //Create A/R Ledger
                            if (app.DocumentId != null)
                            {
                                ARTradeLedger = AccountsReceivableTradeLedger.GetByDocumentId((int)app.DocumentId, session: session);
                                if (ARTradeLedger == null)
                                {
                                    ARTradeLedger = new AccountsReceivableTradeLedger(session);
                                    ARTradeLedger.AccountReceivableId = ARTrade.AccountsReceivableId;
                                    ARTradeLedger.DocumentId = ARTrade.DocumentId;
                                }
                            }
                            else
                            {
                                ARTradeLedger = new AccountsReceivableTradeLedger(session);
                                ARTradeLedger.AccountReceivableId = ARTrade.AccountsReceivableId;
                                ARTradeLedger.DocumentId = ARTrade.DocumentId;
                            }


                            if (voucherHeader.ProviderId != null)
                                ARTradeLedger.ProviderId = voucherHeader.ProviderId;
                            if (voucherHeader.CustomerId != null)
                                ARTradeLedger.CustomerId = voucherHeader.CustomerId;
                            if (voucherHeader.ClientId != null)
                                ARTradeLedger.ClientId = voucherHeader.ClientId;
                            if (voucherHeader.ContactId != null)
                                ARTradeLedger.ContactId = voucherHeader.ContactId;
                            if (voucherHeader.PersonnelId != null)
                                ARTradeLedger.PersonnelId = voucherHeader.PersonnelId;
                            if (voucherHeader.MemberId != null)
                                ARTradeLedger.MemberId = voucherHeader.MemberId;
                            if (voucherHeader.BranchId != null)
                                ARTradeLedger.BranchId = voucherHeader.BranchId;
                            if (voucherHeader.DepartmentId != null)
                                ARTradeLedger.DepartmentId = voucherHeader.DepartmentId;
                            if (voucherHeader.DivisionId != null)
                                ARTradeLedger.DivisionId = voucherHeader.DivisionId;
                            if (voucherHeader.SectionId != null)
                                ARTradeLedger.SectionId = voucherHeader.SectionId;



                            ARTradeLedger.TransactionDate = voucherHeader.TransactionDate;
                            ARTradeLedger.AccountId = ARTrade.AccountId;
                            ARTradeLedger.VoucherId = voucherHeader.VoucherId;
                            ARTradeLedger.Debit = Convert.ToDecimal(app.TotalAmount) + app.FreightInAmount;
                            if (app.IsFreightOnly)
                                ARTradeLedger.Debit = app.FreightInAmount;

                            ARTradeLedger.AccountId = app.ARAccountId;
                            if (app.ReferenceDoc != null)
                                ARTradeLedger.ReferenceDoc = ARTrade.Reference.Trim();
                            if (app.Particulars != null)
                                ARTradeLedger.Remarks = app.Particulars;
                            ARTradeLedger.Save();
                            ARTradeLedger.Reload();

                            //if document exist
                            if (app.DocumentId != null)
                            {
                                var voucherDetails = VoucherDetail.GetByVoucherId(voucherHeader.VoucherId, session: session);
                                foreach (VoucherDetail vDetail in voucherDetails)
                                {
                                    if (vDetail.Debit > 0)
                                    {
                                        if (voucherHeader.ProviderId != null)
                                            vDetail.ProviderId = voucherHeader.ProviderId;
                                        if (voucherHeader.CustomerId != null)
                                            vDetail.CustomerId = voucherHeader.CustomerId;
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
                                        if (voucherHeader.SubsidiaryAccountId != null)
                                            vDetail.SubsidiaryAccountId = voucherHeader.SubsidiaryAccountId;
                                        if (voucherHeader.DepartmentId != null)
                                            vDetail.DepartmentId = voucherHeader.DepartmentId;
                                        if (voucherHeader.DivisionId != null)
                                            vDetail.DivisionId = voucherHeader.DivisionId;
                                        if (voucherHeader.SectionId != null)
                                            vDetail.SectionId = voucherHeader.SectionId;

                                        vDetail.VoucherId = voucherHeader.VoucherId;
                                        vDetail.TransactionDate = voucherHeader.TransactionDate;
                                        vDetail.IsCancelled = false;
                                        vDetail.Debit = Convert.ToDecimal(ARTrade.Amount);
                                        vDetail.Credit = 0;
                                        vDetail.AccountId = app.ARConfig.DebitAccountId;
                                        if (app.AR_Remarks != null)
                                            vDetail.Remarks = app.AR_Remarks;
                                        vDetail.Save();
                                        vDetail.Reload();
                                        Enterprise.Controls.xctlAccountDetails.UpdateOtherLedgers(ref voucherHeader, vDetail, app.ReferenceDoc, app.Particulars, session: session);

                                    }
                                    if (vDetail.Credit > 0)
                                    {
                                        if (vDetail.AccountId == app.VAT_OutputAccountId)
                                        {
                                            vDetail.Debit = 0;
                                            if (voucherHeader.ProviderId != null)
                                                vDetail.ProviderId = voucherHeader.ProviderId;
                                            if (voucherHeader.CustomerId != null)
                                                vDetail.CustomerId = voucherHeader.CustomerId;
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
                                            if (voucherHeader.SubsidiaryAccountId != null)
                                                vDetail.SubsidiaryAccountId = voucherHeader.SubsidiaryAccountId;
                                            if (voucherHeader.DepartmentId != null)
                                                vDetail.DepartmentId = voucherHeader.DepartmentId;
                                            if (voucherHeader.DivisionId != null)
                                                vDetail.DivisionId = voucherHeader.DivisionId;
                                            if (voucherHeader.SectionId != null)
                                                vDetail.SectionId = voucherHeader.SectionId;

                                            vDetail.Credit = Convert.ToDecimal(app.VAT_OutputAmount);

                                            // vDetail.AccountId = (int) app.VAT_OutputAccountId;
                                            // vDetail.AccountsReceivableConfigId = app.ARConfig.AccountsReceivableConfigId;
                                            // vDetail.AccountsReceivableId = ARTrade.AccountsReceivableId;

                                            vDetail.Save();
                                            vDetail.Reload();
                                            Enterprise.Controls.xctlAccountDetails.UpdateOtherLedgers(ref voucherHeader, vDetail, app.ReferenceDoc, app.Particulars, session: session);
                                        }
                                        if (vDetail.AccountId == app.ARConfig.CreditAccountId)
                                        {
                                            vDetail.Debit = 0;
                                            if (voucherHeader.ProviderId != null)
                                                vDetail.ProviderId = voucherHeader.ProviderId;
                                            if (voucherHeader.CustomerId != null)
                                                vDetail.CustomerId = voucherHeader.CustomerId;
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
                                            if (voucherHeader.SubsidiaryAccountId != null)
                                                vDetail.SubsidiaryAccountId = voucherHeader.SubsidiaryAccountId;
                                            if (voucherHeader.DepartmentId != null)
                                                vDetail.DepartmentId = voucherHeader.DepartmentId;
                                            if (voucherHeader.DivisionId != null)
                                                vDetail.DivisionId = voucherHeader.DivisionId;
                                            if (voucherHeader.SectionId != null)
                                                vDetail.SectionId = voucherHeader.SectionId;

                                            vDetail.Credit = Convert.ToDecimal(ARTrade.Amount - app.VAT_OutputAmount);
                                            //vDetail.AccountId = app.ARConfig.CreditAccountId;
                                            vDetail.AccountsReceivableConfigId = app.ARConfig.AccountsReceivableConfigId;
                                            vDetail.AccountsReceivableId = ARTrade.AccountsReceivableId;
                                            vDetail.Save();
                                            vDetail.Reload();
                                            Enterprise.Controls.xctlAccountDetails.UpdateOtherLedgers(ref voucherHeader, vDetail, app.ReferenceDoc, app.Particulars, session: session);
                                        }

                                    }
                                }

                            }
                            //if new document
                            else
                            {
                                VoucherDetail voucherDetail = null;

                                voucherDetail = new VoucherDetail();
                                if (voucherHeader.ProviderId != null)
                                    voucherDetail.ProviderId = voucherHeader.ProviderId;
                                if (voucherHeader.CustomerId != null)
                                    voucherDetail.CustomerId = voucherHeader.CustomerId;
                                if (voucherHeader.ClientId != null)
                                    voucherDetail.ClientId = voucherHeader.ClientId;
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
                                if (voucherHeader.DepartmentId != null)
                                    voucherDetail.DepartmentId = voucherHeader.DepartmentId;
                                if (voucherHeader.DivisionId != null)
                                    voucherDetail.DivisionId = voucherHeader.DivisionId;
                                if (voucherHeader.SectionId != null)
                                    voucherDetail.SectionId = voucherHeader.SectionId;

                                voucherDetail.VoucherId = voucherHeader.VoucherId;
                                voucherDetail.AccountId = app.ARConfig.DebitAccountId;
                                voucherDetail.Debit = Convert.ToDecimal(app.TotalAmount) + app.FreightInAmount;
                                if (app.IsFreightOnly)
                                    voucherDetail.Debit = app.FreightInAmount;

                                voucherDetail.AccountsReceivableId = ARTrade.AccountsReceivableId;
                                voucherDetail.AccountsReceivableConfigId = app.ARConfig.AccountsReceivableConfigId;

                                voucherDetail.TransactionDate = voucherHeader.TransactionDate;
                                voucherDetail.Save();
                                voucherDetail.Reload();

                                Enterprise.Controls.xctlAccountDetails.UpdateOtherLedgers(ref voucherHeader, voucherDetail, app.ReferenceDoc, app.Particulars, session: session);

                                if (app.VAT_OutputAmount > 0)
                                {
                                    voucherDetail = new VoucherDetail();
                                    if (voucherHeader.ProviderId != null)
                                        voucherDetail.ProviderId = voucherHeader.ProviderId;
                                    if (voucherHeader.CustomerId != null)
                                        voucherDetail.CustomerId = voucherHeader.CustomerId;
                                    if (voucherHeader.ClientId != null)
                                        voucherDetail.ClientId = voucherHeader.ClientId;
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
                                    if (voucherHeader.DepartmentId != null)
                                        voucherDetail.DepartmentId = voucherHeader.DepartmentId;
                                    if (voucherHeader.DivisionId != null)
                                        voucherDetail.DivisionId = voucherHeader.DivisionId;
                                    if (voucherHeader.SectionId != null)
                                        voucherDetail.SectionId = voucherHeader.SectionId;
                                    voucherDetail.VoucherId = voucherHeader.VoucherId;
                                    voucherDetail.AccountId = (int)app.VAT_OutputAccountId;
                                    voucherDetail.Credit = Convert.ToDecimal(app.VAT_OutputAmount);
                                    if (app.VAT_OutputRemarks != null)
                                        voucherDetail.Remarks = app.VAT_OutputRemarks;
                                    //  voucherDetail.AccountsReceivableId = ARTrade.AccountsReceivableId;
                                    voucherDetail.AccountsReceivableConfigId = app.ARConfig.AccountsReceivableConfigId;

                                    voucherDetail.TransactionDate = voucherHeader.TransactionDate;
                                    voucherDetail.Save();
                                    voucherDetail.Reload();
                                    Enterprise.Controls.xctlAccountDetails.UpdateOtherLedgers(ref voucherHeader, voucherDetail, app.ReferenceDoc, app.Particulars, session: session);


                                }

                                if (app.FreightInAmount > 0)
                                {
                                    voucherDetail = new VoucherDetail();
                                    voucherDetail.VoucherId = voucherHeader.VoucherId;
                                    voucherDetail.AccountId = (int)app.FreightIncomeAccountId;
                                    voucherDetail.Credit = Convert.ToDecimal(app.FreightInAmount);
                                    if (voucherHeader.ProviderId != null)
                                        voucherDetail.ProviderId = voucherHeader.ProviderId;
                                    if (voucherHeader.CustomerId != null)
                                        voucherDetail.CustomerId = voucherHeader.CustomerId;
                                    if (voucherHeader.ClientId != null)
                                        voucherDetail.ClientId = voucherHeader.ClientId;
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
                                    if (voucherHeader.DepartmentId != null)
                                        voucherDetail.DepartmentId = voucherHeader.DepartmentId;
                                    if (voucherHeader.DivisionId != null)
                                        voucherDetail.DivisionId = voucherHeader.DivisionId;
                                    if (voucherHeader.SectionId != null)
                                        voucherDetail.SectionId = voucherHeader.SectionId;

                                    voucherDetail.TransactionDate = voucherHeader.TransactionDate;
                                    if (app.VAT_OutputRemarks != null)
                                        voucherDetail.Remarks = app.VAT_OutputRemarks;
                                    voucherDetail.AccountsReceivableId = ARTrade.AccountsReceivableId;
                                    voucherDetail.AccountsReceivableConfigId = app.ARConfig.AccountsReceivableConfigId;

                                    voucherDetail.Save();
                                    voucherDetail.Reload();
                                    Enterprise.Controls.xctlAccountDetails.UpdateOtherLedgers(ref voucherHeader, voucherDetail, app.ReferenceDoc, app.Particulars, session: session);


                                }

                                if (!app.IsFreightOnly)
                                {
                                    voucherDetail = null;

                                    voucherDetail = new VoucherDetail();
                                    voucherDetail.VoucherId = voucherHeader.VoucherId;
                                    voucherDetail.AccountId = app.ARConfig.CreditAccountId;
                                    voucherDetail.Credit = Convert.ToDecimal(app.TotalAmount) - Convert.ToDecimal(app.VAT_OutputAmount);

                                    if (voucherHeader.ProviderId != null)
                                        voucherDetail.ProviderId = voucherHeader.ProviderId;
                                    if (voucherHeader.CustomerId != null)
                                        voucherDetail.CustomerId = voucherHeader.CustomerId;
                                    if (voucherHeader.ClientId != null)
                                        voucherDetail.ClientId = voucherHeader.ClientId;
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
                                    if (voucherHeader.DepartmentId != null)
                                        voucherDetail.DepartmentId = voucherHeader.DepartmentId;
                                    if (voucherHeader.DivisionId != null)
                                        voucherDetail.DivisionId = voucherHeader.DivisionId;
                                    if (voucherHeader.SectionId != null)
                                        voucherDetail.SectionId = voucherHeader.SectionId;

                                    voucherDetail.TransactionDate = voucherHeader.TransactionDate;

                                    voucherDetail.AccountsReceivableId = ARTrade.AccountsReceivableId;
                                    voucherDetail.AccountsReceivableConfigId = app.ARConfig.AccountsReceivableConfigId;

                                    if (app.AR_Remarks != null)
                                        voucherDetail.Remarks = app.AR_Remarks;

                                    voucherDetail.Save();
                                    voucherDetail.Reload();
                                    Enterprise.Controls.xctlAccountDetails.UpdateOtherLedgers(ref voucherHeader, voucherDetail, app.ReferenceDoc, app.Particulars, session: session);

                                }

                            }


                            /*

                            ProviderLedger lastEntry = new ProviderLedger();

                            // int subCount = ProviderSubsidiaryAccount.CountProviderSubsidiaryAccountByProviderId((int)ARTrade.ProviderId, app.ARTradeConfig.CreditAccountId);
                            ProviderSubsidiaryAccount ProviderSubAccount = null;
                            // if (subCount >= 1)
                            // // {
                            // if (apConfig!=null)
                            //        ProviderSubAccount = ProviderSubsidiaryAccount.GetProviderSubsidiaryAccountByProviderIdAndAccountId((int)ARTrade.ProviderId, apConfig.CreditAccountId);
                            //    if (app.ARTradeConfig!=null)
                            ProviderSubAccount = ProviderSubsidiaryAccount.GetProviderSubsidiaryAccountByProviderIdAndAccountId((int)ARTrade.ProviderId, app.ARTradeConfig.CreditAccountId);

                            if (ProviderSubAccount.ProviderLedgerId > 0)
                            {
                                lastEntry = lastEntry.Load(Convert.ToInt32(ProviderSubAccount.ProviderLedgerId));
                            }
                            else
                            {
                                if (provider.LastProviderLedgerId != null)
                                    lastEntry = lastEntry.Load(Convert.ToInt32(provider.LastProviderLedgerId));
                                else
                                    lastEntry = null;
                            }
                            //  }

                            //else
                            //{
                            //    if (provider.LastProviderLedgerId > 0)
                            //    {
                            //        lastEntry = lastEntry.Load(Convert.ToInt32(provider.LastProviderLedgerId));
                            //    }
                            //}

                            //if (app.Provider.LastProviderLedgerId != null)
                            //{
                            //    lastEntry = lastEntry.Load(Convert.ToInt32(app.Provider.LastProviderLedgerId));
                            //}
                            ProviderLedger providerLedger = null;
                            if (app.DocumentId != null)
                            {
                                lastEntry = null;
                                providerLedger = ProviderLedger.GetByDocumentId((int)app.DocumentId);
                                if (providerLedger != null)
                                    if (providerLedger.LastProviderLedgerId > 0)
                                        lastEntry = lastEntry.Load(Convert.ToInt32(providerLedger.LastProviderLedgerId));


                            }
                            else
                            {
                                providerLedger = new ProviderLedger();
                                providerLedger.DocumentId = voucherHeader.DocumentId;
                            }

                            providerLedger.ProviderId = app.ProviderId;
                            providerLedger.TransactionDate = voucherHeader.TransactionDate;
                            providerLedger.DocReference = ARTrade.Reference;
                            if (app.Particulars != null)
                                providerLedger.Remarks += app.Particulars;

                            if (lastEntry != null)
                            {
                                providerLedger.PreviousBalance = lastEntry.CurrentBalance;
                            }
                            providerLedger.AccountId = app.ARTradeConfig.CreditAccountId;
                            providerLedger.Credit = ARTrade.Amount;
                            providerLedger.CurrentBalance = providerLedger.PreviousBalance + providerLedger.Credit;
                            providerLedger.Posted = DateTime.Now;
                            providerLedger.PostedBy = app.SessionUser.PersonnelId;

                            if (lastEntry != null)
                            {
                                // if (providerLedger.LastProviderLedgerId != 0)
                                providerLedger.LastProviderLedgerId = lastEntry.ProviderLedgerId;
                            }
                            providerLedger.Save();

                            if (app.DocumentId != null)
                            {
                                //Update Ledger downwards
                                ProviderLedger.UpdateProviderLedgerBalance(providerLedger);
                            }
                            else
                            {
                                if (ProviderSubAccount != null)
                                {
                                    ProviderSubAccount.ProviderLedgerId = providerLedger.ProviderLedgerId;

                                    ProviderSubAccount.Save();
                                }

                                ProviderSubAccount = null;

                                app.Provider.LastProviderLedgerId = providerLedger.ProviderLedgerId;
                                app.Provider.Save();
                            }


                            */

            if (app.LiquidationAccountDetails != null)
            {

                #region "Adjust A/R Entry with Credit memo"

                var voucher = new McREAD.GlobalClasses.cVoucher();

                voucher.DocCode = Enterprise.Controls.DocumentTypeCodes.GeneralJournalDocumentCode;

                if (app.DocumentId != null)
                    voucher.HostBranchId = (int)VoucherHeader.GetByDocumentId(Convert.ToInt32(app.DocumentId), session: session).HostBranchId;

                voucher.ReferenceDocumentId = app.ReferenceDocumentId;
                voucher.ServiceDocumentId = app.ServiceDocumentId;

                // voucher.VoucherIdToBeLiquidated = app.LiquidationAccountDetails.AccountToBeLiquidated.VoucherId;

                DocumentInfoView refDocInfo = null;
                DocumentInfoView serviceDocInfo = null;

                //DocumentInfoView apDocInfo = null;
                //DocumentInfoView arDocInfo = null;
                // VoucherHeader voucher = null;

                //apDocInfo = DocumentInfoView.GetByDocumentId(app.LiquidationAccountDetails.APAccount.DocumentId, session: session);

                //arVoucher = VoucherHeader.GetByVoucherId(app.LiquidationAccountDetails.AccountToBeLiquidated.VoucherId, session: session);

                //arDocInfo = DocumentInfoView.GetByDocumentId(arVoucher.DocumentId, session: session);

                if (voucher.ReferenceDocumentId != null)
                    refDocInfo = DocumentInfoView.GetByDocumentId((int)voucher.ReferenceDocumentId, session: session);

                if (voucher.ServiceDocumentId != null)
                    serviceDocInfo = DocumentInfoView.GetByDocumentId((int)voucher.ServiceDocumentId, session: session);

                if (app.CostCenterId != null)
                    voucher.CostCenterId = app.CostCenterId;

                if (app.ProviderId > 0)
                {
                    voucher.ProviderId = app.ProviderId;

                }
                if (app.CustomerId != null)
                {
                    voucher.CustomerId = app.CustomerId;
                }
                if (app.ContactId != null)
                {
                    voucher.ContactId = app.ContactId;

                }
                if (app.ClientId != null)
                {
                    voucher.ClientId = app.ClientId;
                }

                if (app.PersonnelId != null)
                {
                    voucher.PersonnelId = app.PersonnelId;
                }

                if (app.MemberId != null)
                {
                    voucher.MemberId = app.MemberId;
                }

                if (app.BranchId != null)
                {
                    voucher.BranchId = app.BranchId;

                }
                if (app.SubsidiaryAccountId != null)
                {
                    voucher.SubsidiaryAccountId = (int)app.SubsidiaryAccountId;
                }

                if (app.DepartmentId != null)
                {
                    voucher.DepartmentId = app.DepartmentId;
                }

                if (app.DivisionId != null)
                {
                    voucher.DivisionId = app.DivisionId;
                }
                if (app.SectionId != null)
                {
                    voucher.SectionId = app.SectionId;
                }

                voucher.TransactionDate = app.TransactionDate;

                //double totalAdjustAmount = 0;
                //foreach(VoucherAdjustDetail dtl in app.VoucherAdjustDetails)
                //{
                //    totalAdjustAmount += Convert.ToDouble(dtl.AmountToAdjust);
                //}

                voucher.TotalAmount = app.TotalAmount; // totalAdjustAmount;  //app.TotalAmount + Convert.ToDouble(app.VATInputAmount);

                // voucher.Tag = app.SessionUser;

                voucher.Particulars = app.Particulars.Trim();

                voucher.DocReference = app.ReferenceDoc;

                voucher.IsValidate = true;

                //Debit Side

                voucher.Detail = new List<McREAD.GlobalClasses.cVoucherDetail>();
           
                McREAD.GlobalClasses.cVoucherDetail debitDtl;
                
                foreach (AccountTransactionDetails acc in app.LiquidationAccountDetails)
                {
                    if (acc.AR_Voucher != null)
                    {
                        bool isInserted = false;  //identifier
                        bool isSameAccount = false;

                        voucher.DocCode = Enterprise.Controls.DocumentTypeCodes.CreditMemoDocumentCode;

                        var ar_Accounts = VoucherDetail.GetByVoucherId(acc.AR_Voucher.VoucherId); ;

                        foreach (VoucherDetail accDtl in ar_Accounts)
                        {
                            debitDtl = voucher.Detail.GetVoucherDetail(accDtl, hasDebitValue: true);

                            if (!accDtl.IsCancelled)
                            {
                                if (accDtl.Credit > 0)
                                {
                                    if (accDtl.AccountId == Convert.ToInt32(Enterprise.Controls.Globals.CompanyAccountSetup.VAT_OutputId))
                                    {
                                        if (acc.AR_TaxAmount > 0)
                                        {
                                            debitDtl.AccountId = Convert.ToInt32(accDtl.AccountId);
                                            debitDtl.Debit += Convert.ToDecimal(acc.AR_TaxAmount);
                                        }
                                    }
                                    else //(accDtl.AccountId == Convert.ToInt32(Enterprise.Controls.Globals.CompanyAccountSetup.SalesOfStockId))
                                    {
                                        if (acc.AR_Amount > 0)
                                        {
                                            debitDtl.AccountId = Convert.ToInt32(accDtl.AccountId);
                                            debitDtl.Debit += Convert.ToDecimal(acc.AR_Amount);
                                        }
                                    }
                                }

                                if (accDtl.ProviderId != null)
                                    debitDtl.ProviderId = accDtl.ProviderId;
                                if (accDtl.CustomerId != null)
                                    debitDtl.CustomerId = accDtl.CustomerId;
                                if (accDtl.ContactId != null)
                                    debitDtl.ContactId = accDtl.ContactId;
                                if (accDtl.PersonnelId != null)
                                    debitDtl.PersonnelId = accDtl.PersonnelId;
                                if (accDtl.MemberId != null)
                                    debitDtl.MemberId = accDtl.MemberId;
                                if (accDtl.ClientId != null)
                                    debitDtl.ClientId = accDtl.ClientId;
                                if (accDtl.BranchId != null)
                                    debitDtl.BranchId = accDtl.BranchId;
                                if (accDtl.SubsidiaryAccountId != null)
                                    debitDtl.SubsidiaryAccountId = accDtl.SubsidiaryAccountId;
                                if (accDtl.DepartmentId != null)
                                    debitDtl.DepartmentId = accDtl.DepartmentId;
                                if (accDtl.DivisionId != null)
                                    debitDtl.DivisionId = accDtl.DivisionId;
                                if (accDtl.SectionId != null)
                                    debitDtl.SectionId = accDtl.SectionId;

                                debitDtl.TransactionDate = voucher.TransactionDate;

                                debitDtl.Remarks = acc.Remarks;

                            }

                            if (debitDtl.Debit + debitDtl.Credit > 0)
                            {
                                voucher.Detail.Add(debitDtl);
                            }

                        }

                        //debitDtl.AccountsPayableId = acc.ARAccount.AccountsPayableId;
                        //debitDtl.AccountsPayableConfigId = acc.ARAccount.AccountsPayableConfigId;
                    }

                    if (acc.AP_Voucher != null)
                    {                      
                        voucher.DocCode = Enterprise.Controls.DocumentTypeCodes.DebitMemoDocumentCode;

                        var ap_Accounts = VoucherDetail.GetByVoucherId(acc.AP_Voucher.VoucherId); ;
                       
                        foreach (VoucherDetail accDtl in ap_Accounts)
                        {   
                            debitDtl = new McREAD.GlobalClasses.cVoucherDetail();

                            if (!accDtl.IsCancelled)
                            {
                                if (accDtl.Credit > 0)
                                {
                                    if (accDtl.AccountId == Convert.ToInt32(Enterprise.Controls.Globals.CompanyAccountSetup.VAT_InputId))
                                    {
                                        if (acc.AR_TaxAmount > 0)
                                        {
                                            debitDtl.AccountId = Convert.ToInt32(accDtl.AccountId);
                                            debitDtl.Debit = Convert.ToDecimal(acc.AP_TaxAmount);
                                        }
                                    }
                                    else //(accDtl.AccountId == Convert.ToInt32(Enterprise.Controls.Globals.CompanyAccountSetup.SalesOfStockId))
                                    {
                                        if (acc.AP_Amount > 0)
                                        {
                                            debitDtl.AccountId = Convert.ToInt32(accDtl.AccountId);
                                            debitDtl.AccountsPayableId = acc.APAccount.AccountsPayableId;
                                            debitDtl.AccountsPayableConfigId = acc.APAccount.AccountsPayableConfigId;
                                            debitDtl.Debit = Convert.ToDecimal(acc.AP_Amount);
                                        }
                                    }
                                }

                                if (accDtl.ProviderId != null)
                                    debitDtl.ProviderId = accDtl.ProviderId;
                                if (accDtl.CustomerId != null)
                                    debitDtl.CustomerId = accDtl.CustomerId;
                                if (accDtl.ContactId != null)
                                    debitDtl.ContactId = accDtl.ContactId;
                                if (accDtl.PersonnelId != null)
                                    debitDtl.PersonnelId = accDtl.PersonnelId;
                                if (accDtl.MemberId != null)
                                    debitDtl.MemberId = accDtl.MemberId;
                                if (accDtl.ClientId != null)
                                    debitDtl.ClientId = accDtl.ClientId;
                                if (accDtl.BranchId != null)
                                    debitDtl.BranchId = accDtl.BranchId;
                                if (accDtl.SubsidiaryAccountId != null)
                                    debitDtl.SubsidiaryAccountId = accDtl.SubsidiaryAccountId;
                                if (accDtl.DepartmentId != null)
                                    debitDtl.DepartmentId = accDtl.DepartmentId;
                                if (accDtl.DivisionId != null)
                                    debitDtl.DivisionId = accDtl.DivisionId;
                                if (accDtl.SectionId != null)
                                    debitDtl.SectionId = accDtl.SectionId;

                                debitDtl.TransactionDate = voucher.TransactionDate;
                                
                                debitDtl.Remarks = acc.Remarks;

                           
                            }

                            if (debitDtl.Debit + debitDtl.Credit > 0)
                                voucher.Detail.Add(debitDtl);
                        }

                    }


                    // if (app.AP_Remarks != null)
                    //     debitDtl.Remarks = app.AP_Remarks;

                    
                }


                //create credit side
                McREAD.GlobalClasses.cVoucherDetail creditDtl;
          
                foreach (AccountTransactionDetails acc in app.LiquidationAccountDetails)
                {
                    if (acc.AR_Voucher != null)
                    {                     
                        var ar_Accounts = VoucherDetail.GetByVoucherId(acc.AR_Voucher.VoucherId); ;
                 
                        foreach (VoucherDetail accDtl in ar_Accounts)
                        {
                            creditDtl = new McREAD.GlobalClasses.cVoucherDetail();

                            if (!accDtl.IsCancelled)
                            {
                                if (accDtl.Debit > 0)
                                {
                                    if (accDtl.AccountId == Convert.ToInt32(Enterprise.Controls.Globals.CompanyAccountSetup.VAT_OutputId))
                                    {
                                        if (acc.AR_TaxAmount > 0)
                                        {
                                            creditDtl.AccountId = Convert.ToInt32(accDtl.AccountId);
                                            creditDtl.Credit = Convert.ToDecimal(acc.AR_TaxAmount);
                                        }
                                    }
                                    else //(accDtl.AccountId == Convert.ToInt32(Enterprise.Controls.Globals.CompanyAccountSetup.SalesOfStockId))
                                    {
                                        if (acc.AR_Amount > 0)
                                        {
                                            creditDtl.AccountId = Convert.ToInt32(accDtl.AccountId);
                                            creditDtl.AccountsReceivableId = Convert.ToInt32(accDtl.AccountsReceivableId);
                                            creditDtl.AccountsReceivableConfigId = Convert.ToInt32(accDtl.AccountsReceivableConfigId);
                                            creditDtl.Credit = Convert.ToDecimal(acc.AR_Amount);
                                        }
                                    }

                                }

                                if (accDtl.ProviderId != null)
                                    creditDtl.ProviderId = accDtl.ProviderId;
                                if (accDtl.CustomerId != null)
                                    creditDtl.CustomerId = accDtl.CustomerId;
                                if (accDtl.ContactId != null)
                                    creditDtl.ContactId = accDtl.ContactId;
                                if (accDtl.PersonnelId != null)
                                    creditDtl.PersonnelId = accDtl.PersonnelId;
                                if (accDtl.MemberId != null)
                                    creditDtl.MemberId = accDtl.MemberId;
                                if (accDtl.ClientId != null)
                                    creditDtl.ClientId = accDtl.ClientId;
                                if (accDtl.BranchId != null)
                                    creditDtl.BranchId = accDtl.BranchId;
                                if (accDtl.SubsidiaryAccountId != null)
                                    creditDtl.SubsidiaryAccountId = accDtl.SubsidiaryAccountId;
                                if (accDtl.DepartmentId != null)
                                    creditDtl.DepartmentId = accDtl.DepartmentId;
                                if (accDtl.DivisionId != null)
                                    creditDtl.DivisionId = accDtl.DivisionId;
                                if (accDtl.SectionId != null)
                                    creditDtl.SectionId = accDtl.SectionId;

                                creditDtl.TransactionDate = voucher.TransactionDate;
                                creditDtl.Remarks = acc.Remarks;

                            }

                            if (creditDtl.Debit + creditDtl.Credit > 0)
                                voucher.Detail.Add(creditDtl);

                        }


                        //creditDtl.AccountsPayableId = acc.ARAccount.AccountsPayableId;
                        //creditDtl.AccountsPayableConfigId = acc.ARAccount.AccountsPayableConfigId;
                    }

                    if (acc.AP_Voucher != null)
                    {
                        bool isInserted = false;  //identifier
                        bool isSameAccount = false;
                        
                        var ap_Accounts = VoucherDetail.GetByVoucherId(acc.AP_Voucher.VoucherId);
                        
                        foreach (VoucherDetail accDtl in ap_Accounts)
                        {
                            creditDtl = voucher.Detail.GetVoucherDetail(accDtl, hasCreditValue: true);

                            if (!accDtl.IsCancelled)
                            {
                                if (accDtl.Debit > 0)
                                {
                                    //if (accDtl.AccountId == Convert.ToInt32(Enterprise.Controls.Globals.CompanyAccountSetup.VAT_InputId))
                                    //{
                                    //    if (acc.AP_TaxAmount > 0)
                                    //    {
                                    //        creditDtl.AccountId = Convert.ToInt32(accDtl.AccountId);
                                    //        creditDtl.Credit = Convert.ToDecimal(acc.AP_TaxAmount);
                                    //    }
                                    //}
                                    //else //(accDtl.AccountId == Convert.ToInt32(Enterprise.Controls.Globals.CompanyAccountSetup.SalesOfStockId))
                                    //{
                                    if (acc.AP_Amount > 0)
                                    {
                                        creditDtl.AccountId = Convert.ToInt32(accDtl.AccountId);
                                        creditDtl.Credit += Convert.ToDecimal(acc.AP_Amount);
                                    }
                                    //}
                                }

                                if (accDtl.ProviderId != null)
                                    creditDtl.ProviderId = accDtl.ProviderId;
                                if (accDtl.CustomerId != null)
                                    creditDtl.CustomerId = accDtl.CustomerId;
                                if (accDtl.ContactId != null)
                                    creditDtl.ContactId = accDtl.ContactId;
                                if (accDtl.PersonnelId != null)
                                    creditDtl.PersonnelId = accDtl.PersonnelId;
                                if (accDtl.MemberId != null)
                                    creditDtl.MemberId = accDtl.MemberId;
                                if (accDtl.ClientId != null)
                                    creditDtl.ClientId = accDtl.ClientId;
                                if (accDtl.BranchId != null)
                                    creditDtl.BranchId = accDtl.BranchId;
                                if (accDtl.SubsidiaryAccountId != null)
                                    creditDtl.SubsidiaryAccountId = accDtl.SubsidiaryAccountId;
                                if (accDtl.DepartmentId != null)
                                    creditDtl.DepartmentId = accDtl.DepartmentId;
                                if (accDtl.DivisionId != null)
                                    creditDtl.DivisionId = accDtl.DivisionId;
                                if (accDtl.SectionId != null)
                                    creditDtl.SectionId = accDtl.SectionId;

                                creditDtl.Remarks = acc.Remarks;

                            }

                            if (creditDtl.Debit + creditDtl.Credit > 0)
                            {                            
                                voucher.Detail.Add(creditDtl);
                            }
                        }
                    }

                }


                /*
                foreach (Globals.AccountTransactionDetails vdtl in app.LiquidationAccountDetails)
                {
                   // voucher = VoucherHeader.GetByVoucherId(vdtl.VoucherId);
                    if (vdtl.AR_Voucher != null)
                    {
                        var accDetails = vdtl.AR_Voucher.GetBalanceAmount(session: session);

                        var arTrade = AccountsReceivableTrade.GetByDocumentId(voucher.DocumentId);
                        if (arTrade != null)
                        {

                            McREAD.GlobalClasses.VoucherDetail creditDtl = new McREAD.GlobalClasses.VoucherDetail();

                            creditDtl.AccountId = accDetails.ARConfig.DebitAccountId;
                            creditDtl.Credit = Convert.ToDecimal(vdtl.AmountToAdjust); // app.LiquidationAccountDetails.ARAccount.Balance);
                                                                                       // debitDtl.Remarks = $"{arDocInfo.DocNo} - {arDocInfo.TransactionDate} - {(refDocInfo != null ? $" - {refDocInfo.DocNo}" : string.Empty)}";

                            if (voucher.ProviderId != null)
                                creditDtl.ProviderId = voucher.ProviderId;
                            if (voucher.CustomerId != null)
                                creditDtl.CustomerId = voucher.CustomerId;
                            if (voucher.ContactId != null)
                                creditDtl.ContactId = voucher.ContactId;
                            if (voucher.PersonnelId != null)
                                creditDtl.PersonnelId = voucher.PersonnelId;
                            if (voucher.MemberId != null)
                                creditDtl.MemberId = voucher.MemberId;
                            if (voucher.ClientId != null)
                                creditDtl.ClientId = voucher.ClientId;
                            if (voucher.BranchId != null)
                                creditDtl.BranchId = voucher.BranchId;
                            if (voucher.SubsidiaryAccountId != null)
                                creditDtl.SubsidiaryAccountId = voucher.SubsidiaryAccountId;
                            if (voucher.DepartmentId != null)
                                creditDtl.DepartmentId = voucher.DepartmentId;
                            if (voucher.DivisionId != null)
                                creditDtl.DivisionId = voucher.DivisionId;
                            if (voucher.SectionId != null)
                                creditDtl.SectionId = voucher.SectionId;



                            creditDtl.TransactionDate = voucher.TransactionDate;
                            creditDtl.AccountsReceivableId = accDetails.ARAccount.AccountsReceivableId; //app.LiquidationAccountDetails.AccountToBeLiquidated.AccountsReceivableId;
                            creditDtl.AccountsReceivableConfigId = accDetails.AccountToBeLiquidated.AccountsReceivableConfigId;

                            //if (app.AP_Remarks != null)
                            //    creditDtl.Remarks = app.AP_Remarks;

                            voucher.Detail.Add(creditDtl);
                        }
                    }
                }
                */

                voucherHeader = Globals.GenerateVoucher(voucher, session: session);

            }
 
            #endregion "Close Unpaid Account"


            //ctlVoucherHeader1.Dispose();




            return voucherHeader;

            //}
            //catch (Exception err)
            //{
            //    Enterprise.Controls.Globals.LogError(err);
            //    MessageBox.Show(err.Message + " Transaction Aborted");
            //}
        }



        public VoucherHeader SaveCREntry(CRParameter crParameter = null, bool isNotify = true, bool IsEdit = false, Session session = null)
        {
            if (session == null)
                session = new Session();

            VoucherHeader voucherHeader = null;
            var xdtl = new Enterprise.Controls.xctlAccountDetails();
            //  try
            //  {

            if (crParameter == null)
            {
                crParameter = new CRParameter();
                // if (this.lookUpEditProvider.EditValue != null)
                //    app.ProviderId = Convert.ToInt32(lookUpEditProvider.EditValue);
                if (this.Provider != null)
                    crParameter.ProviderId = Provider.ProviderId;
                if (this.Customer != null)
                    crParameter.CustomerId = this.Customer.CustomerId;
                if (this.Contact != null)
                    crParameter.ContactId = this.Contact.ContactId;
                if (this.Personnel != null)
                    crParameter.PersonnelId = this.Personnel.PersonnelId;
                if (this.Member != null)
                    crParameter.MemberId = this.Member.MemberId;
                if (this.Branch != null)
                    crParameter.BranchId = this.Branch.BranchId;
                if (this.SubsidiaryAccount != null)
                    crParameter.SubsidiaryAccountId = this.SubsidiaryAccount.SubsidiaryAccountId;
                if (this.Client != null)
                    crParameter.ClientId = this.Client.ClientId;
                if (this.Department != null)
                    crParameter.DepartmentId = this.Department.DepartmentId;
                if (this.Division != null)
                    crParameter.DivisionId = this.Division.DivisionId;
                if (this.Section != null)
                    crParameter.SectionId = this.Section.SectionId;


                crParameter.TransactionDate = Convert.ToDateTime(dateEditTransactionDate.EditValue);
                crParameter.TotalAmount = Convert.ToDouble(this.calcEditAmount.EditValue);
                crParameter.Particulars = textEditParticulars.Text;
                crParameter.DueDate = Convert.ToDateTime(dateEditDueDate.EditValue);
                if (textEditReferenceDoc.EditValue != null)
                    crParameter.ReferenceDoc = textEditReferenceDoc.EditValue.ToString();
                crParameter.ARAccountId = Convert.ToInt32(lookUpEditARAccountId.EditValue);
                crParameter.ARConfig = arConfig;
                crParameter.SessionUser = Enterprise.Controls.Globals.LoggedPersonnel;

                //app.Provider = Provider;
                // apConfig = 
            }

            {
                xctlVoucherHeader ctlVoucherHeader1 = new xctlVoucherHeader();
         
                ctlVoucherHeader1.DocCode = DocumentTypeCodes.CollectionReceiptDocumentCode;

                if (crParameter.ReferenceDoc.Contains(DocumentTypeCodes.CashSalesInvoiceDocumentCode))
                    ctlVoucherHeader1.DocCode = DocumentTypeCodes.CashSalesInvoiceDocumentCode;
                if (crParameter.ReferenceDoc.Contains(DocumentTypeCodes.CollectionReceiptDocumentCode))
                    ctlVoucherHeader1.DocCode = DocumentTypeCodes.CollectionReceiptDocumentCode;
                if (crParameter.ReferenceDoc.Contains(DocumentTypeCodes.OfficialReceiptDocumentCode))
                    ctlVoucherHeader1.DocCode = DocumentTypeCodes.OfficialReceiptDocumentCode;
                if (crParameter.ReferenceDoc.Contains(DocumentTypeCodes.AccountsPayableDocumentCode))
                    ctlVoucherHeader1.DocCode = DocumentTypeCodes.AcknowledgementReceiptDocumentCode;


                //if (app.DocumentId != null)
                //{
                //    ctlVoucherHeader1.VoucherHeader = VoucherHeader.GetByDocumentId((int)app.DocumentId, session: session);

                //    if (ctlVoucherHeader1.VoucherHeader != null)
                //    {
                //        DocumentLog docLog = DocumentLog.GetByDocumentId((int)app.DocumentId, session: session);
                //        ctlVoucherHeader1.VoucherHeader = ctlVoucherHeader1.Save(VoucherHeader.GetByDocumentId((int)app.DocumentId), "Edit " + docLog.BranchDocNo, isValidated: true, transactionId: app.RRTransactionId, session: session);
                //        ARTrade = AccountsPayableTrade.GetByDocumentId((int)app.DocumentId, session: session);
                //        if (ARTrade == null)
                //        {
                //            voucherHeader = ctlVoucherHeader1.Save("A/P Trade Entry", true, app.RRTransactionId, session: session);
                //            ARTrade = new AccountsPayableTrade(session);
                //            ARTrade.DocumentId = voucherHeader.DocumentId;
                //        }
                //        voucherHeader = ctlVoucherHeader1.VoucherHeader;
                //    }
                //    else
                //    {
                //        voucherHeader = ctlVoucherHeader1.Save("A/P Trade Entry", true, app.RRTransactionId, session: session, ReferenceDoc1: app.ReferenceDoc, referenceDoc2: app.ReferenceDoc2);
                //        ARTrade = new AccountsPayableTrade(session);
                //        ARTrade.DocumentId = voucherHeader.DocumentId;
                //    }

                //}

                if (crParameter.ProviderId > 0)
                {
                    ctlVoucherHeader1.ProviderId = crParameter.ProviderId;

                    var entity = Provider.GetByProviderId((int)crParameter.ProviderId);
                    ctlVoucherHeader1.VoucherHeaderName = entity.ProviderName;
                }

                if (crParameter.CustomerId != null)
                    if (crParameter.CustomerId > 0)
                    {
                        ctlVoucherHeader1.CustomerId = crParameter.CustomerId;

                        var entity = Customer.GetByCustomerId(Convert.ToInt32(crParameter.CustomerId), session: session);
                        ctlVoucherHeader1.VoucherHeaderName = entity.CustomerName;
                    }

                if (crParameter.ContactId != null)
                    if (crParameter.ContactId > 0)
                    {
                        ctlVoucherHeader1.ContactId = crParameter.ContactId;

                        var entity = Contact.GetByContactId(Convert.ToInt32(crParameter.ContactId), session: session);
                        ctlVoucherHeader1.VoucherHeaderName = entity.ContactName;
                    }

                if (crParameter.PersonnelId != null)
                    if (crParameter.PersonnelId > 0)
                    {
                        ctlVoucherHeader1.PersonnelId = crParameter.PersonnelId;

                        var entity = Personnel.GetByPersonnelId(Convert.ToInt32(crParameter.PersonnelId), session: session);
                        ctlVoucherHeader1.VoucherHeaderName = entity.PersonName;
                    }

                if (crParameter.MemberId != null)
                    if (crParameter.MemberId > 0)
                    {
                        ctlVoucherHeader1.MemberId = crParameter.MemberId;

                        var entity = Member.GetByMemberId(Convert.ToInt32(crParameter.MemberId), session: session);
                        ctlVoucherHeader1.VoucherHeaderName = entity.MemberName;
                    }

                if (crParameter.BranchId != null)
                    if (crParameter.BranchId > 0)
                    {
                        ctlVoucherHeader1.BranchId = crParameter.BranchId;

                        var entity = Branch.GetByBranchId(Convert.ToInt32(crParameter.BranchId), session: session);
                        ctlVoucherHeader1.VoucherHeaderName = entity.BranchName;
                    }

                if (crParameter.SubsidiaryAccountId != null)
                    if (crParameter.SubsidiaryAccountId > 0)
                    {
                        ctlVoucherHeader1.SubsidiaryAccountId = (int)crParameter.SubsidiaryAccountId;

                        var entity = SubsidiaryAccount.GetBySubsidiaryAccountId(Convert.ToInt32(crParameter.SubsidiaryAccountId), session: session);
                        ctlVoucherHeader1.VoucherHeaderName = entity.AccountName;
                    }

                ctlVoucherHeader1.TransactionDate = crParameter.TransactionDate;

                if (crParameter.IsFreightOnly)
                    ctlVoucherHeader1.TotalAmount = Convert.ToDouble(crParameter.FreightInAmount);
                else
                    ctlVoucherHeader1.Tag = crParameter.SessionUser;

                ctlVoucherHeader1.Particulars = crParameter.Particulars;
                ctlVoucherHeader1.DocReference = crParameter.ReferenceDoc;


                if (crParameter.DocumentId != null)
                {
                    ctlVoucherHeader1.VoucherHeader = VoucherHeader.GetByDocumentId((int)crParameter.DocumentId, session: session);
                    if (ctlVoucherHeader1.VoucherHeader != null)
                    {
                        DocumentLog docLog = DocumentLog.GetByDocumentId((int)crParameter.DocumentId, session: session);
                        ctlVoucherHeader1.VoucherHeader = ctlVoucherHeader1.Save(VoucherHeader.GetByDocumentId((int)crParameter.DocumentId), "Edit " + docLog.BranchDocNo, isValidated: true, transactionId: crParameter.DRTransactionId, session: session, ReferenceDoc1: crParameter.ReferenceDoc, referenceDoc2: crParameter.ReferenceDoc2);
                        ARTrade = AccountsReceivableTrade.GetByDocumentId((int)crParameter.DocumentId, session: session);
                        if (ARTrade == null)
                        {
                            voucherHeader = ctlVoucherHeader1.Save("A/R Trade Entry", true, crParameter.DRTransactionId, session: session, ReferenceDoc1: crParameter.ReferenceDoc, referenceDoc2: crParameter.ReferenceDoc2);
                            ARTrade = new AccountsReceivableTrade(session);
                            ARTrade.DocumentId = voucherHeader.DocumentId;
                        }
                        voucherHeader = ctlVoucherHeader1.VoucherHeader;
                    }
                    else
                    {
                        voucherHeader = ctlVoucherHeader1.Save("A/R Trade Entry", true, crParameter.DRTransactionId, session: session, ReferenceDoc1: crParameter.ReferenceDoc, referenceDoc2: crParameter.ReferenceDoc2);
                        ARTrade = new AccountsReceivableTrade(session);
                        ARTrade.DocumentId = voucherHeader.DocumentId;
                    }
                }
                else
                {
                 
                    voucherHeader = ctlVoucherHeader1.Save("A/R Cash Receipt Entry", isValidated: true, crParameter.DRTransactionId, session: session, ReferenceDoc1: crParameter.ReferenceDoc, referenceDoc2: crParameter.ReferenceDoc2, forcedDocNo: crParameter.ReferenceDoc);
                    // ARTrade = new AccountsReceivableTrade(session);
                    // ARTrade.DocumentId = voucherHeader.DocumentId;
                }
                Enterprise.Controls.xctlCashReceiptDetails xctlCashReceiptDetails1 = new xctlCashReceiptDetails();
              
                xctlCashReceiptDetails1.AddPaymentItem(arConfig.DebitAccountId, Convert.ToDecimal(crParameter.TotalAmount), ctlVoucherHeader1.VoucherHeaderName + (crParameter.ARTrade != null ? " - " + crParameter.ARTrade.TransactionDate.ToShortDateString() : "") + " - " + crParameter.ReferenceDoc, crParameter.ReferenceDoc, accountsReceivableId: crParameter.ARTrade != null ? crParameter.ARTrade.AccountsReceivableId : 0, accountsReceivableNonTradeId: 0, customerId: Convert.ToInt32(crParameter.CustomerId), AccountsReceivableConfigId: crParameter.ARConfig.AccountsReceivableConfigId);


                int debitAccountId = Globals.CompanyAccountSetup.CashRegisterBalanceId;
                if (Globals.CompanyAccountSetup.CashRegisterBalanceId == 0)
                    debitAccountId = Globals.CompanyAccountSetup.UndepositedFundsId;

                //decimal totalDebitAdjust = Convert.ToDecimal(this.xctlCashReceiptDe//tails2.colCredit.SummaryItem.SummaryValue);

                xdtl.AddDebitItem(AccountId: debitAccountId, Amount: Convert.ToDecimal(crParameter.TotalAmount));

                xdtl.AddCreditItem(AccountId: Convert.ToInt32(arConfig.DebitAccountId), Amount: Convert.ToDecimal(crParameter.TotalAmount), contactId: null, customerId: crParameter.CustomerId, accountsReceivableId: crParameter.ARTrade != null ? crParameter.ARTrade.AccountsReceivableId : 0, accountsReceivableNonTradeId:0, accountsReceivableConfigId: crParameter.ARConfig.AccountsReceivableConfigId,remarks: crParameter.Remarks);

                //xdtl.AddCreditItem(arConfig.DebitAccountId, Convert.ToDecimal(crParameter.TotalAmount), ctlVoucherHeader1.VoucherHeaderName + (crParameter.ARTrade != null ? " - " + crParameter.ARTrade.TransactionDate.ToShortDateString() : "") + " - " + crParameter.ReferenceDoc, crParameter.ReferenceDoc, accountsReceivableId: crParameter.ARTrade != null ? crParameter.ARTrade.AccountsReceivableId : 0, accountsReceivableNonTradeId: 0, customerId: Convert.ToInt32(crParameter.CustomerId), AccountsReceivableConfigId: crParameter.ARConfig.AccountsReceivableConfigId);

                CashReceipt cashReceipt = ctlVoucherHeader1.GetCashReceipHeader(voucherHeader, session: session);
                cashReceipt.Amount = Convert.ToDecimal(crParameter.TotalAmount);
                cashReceipt.AmountTendered = Convert.ToDecimal(crParameter.TotalAmount);
                cashReceipt.ChangeAmount = 0;
                cashReceipt.CashType = "cash";
                cashReceipt.DocReference = crParameter.ReferenceDoc;
                cashReceipt.Save();
                cashReceipt.Reload();

                xctlCashReceiptDetails1.SaveCashReceiptDetail(cashReceipt.CashReceiptId, voucherHeader, session: session);
              
                xdtl.saveVoucherDetail(voucherHeader,  ctlVoucherHeader1.JournalHeader, session: session);

                xdtl.UpdateSubsidiaryLedgers(ref voucherHeader, session: session);

                //  if (apConfig != null)
                //     ARTrade.AccountsReceivableConfigId = apConfig.AccountsReceivableConfigId;

                //  xctlAccountDetails xctl = new xctlAccountDetails();
                //   xctl.AddDebitItem(AccountId: Enterprise.Controls.Globals.CompanyAccountSetup.CashOnHandId, Amount: Convert.ToDecimal(app.TotalAmount), additionalInfo: "", accountsReceivableId: app.ARTrade!=null?app.ARTrade.AccountsReceivableId : 0, accountsReceivableNonTradeId: 0, accountsPayableId: 0, accountsPayableNonTradeId: 0, customerId: app.CustomerId, contactId: null, clientId: null, personnelId: null, providerId: null, remarks: null, accountsPayableConfigId: null, accountsReceivableConfigId: null, memberId: null, branchId: null, subsidiaryAccountId: null);
                //   xctl.AddCreditItem(AccountId:(int) Enterprise.Controls.Globals.CompanyAccountSetup.AccountsReceivableTradeId, Amount: Convert.ToDecimal(app.TotalAmount), additionalInfo: "", accountsReceivableId: 0, accountsReceivableNonTradeId: 0, accountsPayableId: 0, accountsPayableNonTradeId: 0, customerId: app.CustomerId, contactId: null, clientId: null, personnelId: null, providerId: null, remarks: null, accountsPayableConfigId: null, accountsReceivableConfigId: null, memberId: null, branchId: null, subsidiaryAccountId: null);
                //    xctl.saveVoucherDetail(voucherHeader, ctlVoucherHeader1.JournalHeader);


                //{
                //    ;
                //    var voucherDetail = new VoucherDetail();
                //    if (voucherHeader.ProviderId != null)
                //        voucherDetail.ProviderId = voucherHeader.ProviderId;
                //    if (voucherHeader.CustomerId != null)
                //        voucherDetail.CustomerId = voucherHeader.CustomerId;
                //    if (voucherHeader.ContactId != null)
                //        voucherDetail.ContactId = voucherHeader.ContactId;
                //    if (voucherHeader.PersonnelId != null)
                //        voucherDetail.PersonnelId = voucherHeader.PersonnelId;
                //    if (voucherHeader.MemberId != null)
                //        voucherDetail.MemberId = voucherHeader.MemberId;
                //    if (voucherHeader.BranchId != null)
                //        voucherDetail.BranchId = voucherHeader.BranchId;
                //    if (voucherHeader.SubsidiaryAccountId != null)
                //        voucherDetail.SubsidiaryAccountId = voucherHeader.SubsidiaryAccountId;
                //    voucherDetail.VoucherId = voucherHeader.VoucherId;
                //    voucherDetail.AccountId = app.ARConfig.DebitAccountId;
                //    voucherDetail.Debit = Convert.ToDecimal(app.TotalAmount) + app.FreightInAmount;
                //    if (app.IsFreightOnly)
                //        voucherDetail.Debit = app.FreightInAmount;

                //    //voucherDetail.ProviderId = ARTrade.ProviderId;
                //    voucherDetail.TransactionDate = voucherHeader.TransactionDate;
                //    voucherDetail.Save();
                //    Enterprise.Controls.xctlAccountDetails.UpdateOtherLedgers(ref voucherHeader, voucherDetail, app.ReferenceDoc, app.Particulars, session: session);

                //}

            }


            return voucherHeader;

            //}
            //catch (Exception err)
            //{
            //    Enterprise.Controls.Globals.LogError(err);
            //    MessageBox.Show(err.Message + " Transaction Aborted");
            //}
        }



        public VoucherHeader SaveCREntry2(CRParameter crParameter = null, bool isNotify = true, bool IsEdit = false, Session session = null)
        {
            if (session == null)
                session = new Session();

            VoucherHeader voucherHeader = null;
            var xdtl = new Enterprise.Controls.xctlAccountDetails();

            if (crParameter == null)
            {
                crParameter = new CRParameter();

                if (this.Provider != null)
                    crParameter.ProviderId = Provider.ProviderId;
                if (this.Customer != null)
                    crParameter.CustomerId = this.Customer.CustomerId;
                if (this.Contact != null)
                    crParameter.ContactId = this.Contact.ContactId;
                if (this.Personnel != null)
                    crParameter.PersonnelId = this.Personnel.PersonnelId;
                if (this.Member != null)
                    crParameter.MemberId = this.Member.MemberId;
                if (this.Branch != null)
                    crParameter.BranchId = this.Branch.BranchId;
                if (this.SubsidiaryAccount != null)
                    crParameter.SubsidiaryAccountId = this.SubsidiaryAccount.SubsidiaryAccountId;
                if (this.Client != null)
                    crParameter.ClientId = this.Client.ClientId;
                if (this.Department != null)
                    crParameter.DepartmentId = this.Department.DepartmentId;
                if (this.Division != null)
                    crParameter.DivisionId = this.Division.DivisionId;
                if (this.Section != null)
                    crParameter.SectionId = this.Section.SectionId;


                crParameter.TransactionDate = Convert.ToDateTime(dateEditTransactionDate.EditValue);
                crParameter.TotalAmount = Convert.ToDouble(this.calcEditAmount.EditValue);
                crParameter.Particulars = textEditParticulars.Text;
                crParameter.DueDate = Convert.ToDateTime(dateEditDueDate.EditValue);
                if (textEditReferenceDoc.EditValue != null)
                    crParameter.ReferenceDoc = textEditReferenceDoc.EditValue.ToString();
                crParameter.ARAccountId = Convert.ToInt32(lookUpEditARAccountId.EditValue);
                crParameter.ARConfig = arConfig;
                crParameter.SessionUser = Enterprise.Controls.Globals.LoggedPersonnel;

                //app.Provider = Provider;
                // apConfig = 
            }

            {
                xctlVoucherHeader ctlVoucherHeader1 = new xctlVoucherHeader();

                ctlVoucherHeader1.DocCode = DocumentTypeCodes.CollectionReceiptDocumentCode;

                if (crParameter.ReferenceDoc.Contains(DocumentTypeCodes.CashSalesInvoiceDocumentCode))
                    ctlVoucherHeader1.DocCode = DocumentTypeCodes.CashSalesInvoiceDocumentCode;
                if (crParameter.ReferenceDoc.Contains(DocumentTypeCodes.CollectionReceiptDocumentCode))
                    ctlVoucherHeader1.DocCode = DocumentTypeCodes.CollectionReceiptDocumentCode;
                if (crParameter.ReferenceDoc.Contains(DocumentTypeCodes.OfficialReceiptDocumentCode))
                    ctlVoucherHeader1.DocCode = DocumentTypeCodes.OfficialReceiptDocumentCode;
                if (crParameter.ReferenceDoc.Contains(DocumentTypeCodes.AccountsPayableDocumentCode))
                    ctlVoucherHeader1.DocCode = DocumentTypeCodes.AcknowledgementReceiptDocumentCode;

                if (crParameter.ProviderId > 0)
                {
                    ctlVoucherHeader1.ProviderId = crParameter.ProviderId;

                    var entity = Provider.GetByProviderId((int)crParameter.ProviderId);
                    ctlVoucherHeader1.VoucherHeaderName = entity.ProviderName;
                }

                if (crParameter.CustomerId != null)
                    if (crParameter.CustomerId > 0)
                    {
                        ctlVoucherHeader1.CustomerId = crParameter.CustomerId;

                        var entity = Customer.GetByCustomerId(Convert.ToInt32(crParameter.CustomerId), session: session);
                        ctlVoucherHeader1.VoucherHeaderName = entity.CustomerName;
                    }

                if (crParameter.ContactId != null)
                    if (crParameter.ContactId > 0)
                    {
                        ctlVoucherHeader1.ContactId = crParameter.ContactId;

                        var entity = Contact.GetByContactId(Convert.ToInt32(crParameter.ContactId), session: session);
                        ctlVoucherHeader1.VoucherHeaderName = entity.ContactName;
                    }

                if (crParameter.PersonnelId != null)
                    if (crParameter.PersonnelId > 0)
                    {
                        ctlVoucherHeader1.PersonnelId = crParameter.PersonnelId;

                        var entity = Personnel.GetByPersonnelId(Convert.ToInt32(crParameter.PersonnelId), session: session);
                        ctlVoucherHeader1.VoucherHeaderName = entity.PersonName;
                    }

                if (crParameter.MemberId != null)
                    if (crParameter.MemberId > 0)
                    {
                        ctlVoucherHeader1.MemberId = crParameter.MemberId;

                        var entity = Member.GetByMemberId(Convert.ToInt32(crParameter.MemberId), session: session);
                        ctlVoucherHeader1.VoucherHeaderName = entity.MemberName;
                    }

                if (crParameter.BranchId != null)
                    if (crParameter.BranchId > 0)
                    {
                        ctlVoucherHeader1.BranchId = crParameter.BranchId;

                        var entity = Branch.GetByBranchId(Convert.ToInt32(crParameter.BranchId), session: session);
                        ctlVoucherHeader1.VoucherHeaderName = entity.BranchName;
                    }

                if (crParameter.SubsidiaryAccountId != null)
                    if (crParameter.SubsidiaryAccountId > 0)
                    {
                        ctlVoucherHeader1.SubsidiaryAccountId = (int)crParameter.SubsidiaryAccountId;

                        var entity = SubsidiaryAccount.GetBySubsidiaryAccountId(Convert.ToInt32(crParameter.SubsidiaryAccountId), session: session);
                        ctlVoucherHeader1.VoucherHeaderName = entity.AccountName;
                    }

                ctlVoucherHeader1.TransactionDate = crParameter.TransactionDate;

                if (crParameter.IsFreightOnly)
                    ctlVoucherHeader1.TotalAmount = Convert.ToDouble(crParameter.FreightInAmount);
                else
                    ctlVoucherHeader1.Tag = crParameter.SessionUser;

                ctlVoucherHeader1.Particulars = crParameter.Particulars;
                ctlVoucherHeader1.DocReference = crParameter.ReferenceDoc;


                if (crParameter.DocumentId != null)
                {
                    //ctlVoucherHeader1.VoucherHeader = VoucherHeader.GetByDocumentId((int)crParameter.DocumentId, session: session);
                    //if (ctlVoucherHeader1.VoucherHeader != null)
                    //{
                    //    DocumentLog docLog = DocumentLog.GetByDocumentId((int)crParameter.DocumentId, session: session);
                    //    ctlVoucherHeader1.VoucherHeader = ctlVoucherHeader1.Save(VoucherHeader.GetByDocumentId((int)crParameter.DocumentId), "Edit " + docLog.BranchDocNo, isValidated: true, transactionId: crParameter.DRTransactionId, session: session, ReferenceDoc1: crParameter.ReferenceDoc, referenceDoc2: crParameter.ReferenceDoc2);
                    //    ARTrade = AccountsReceivableTrade.GetByDocumentId((int)crParameter.DocumentId, session: session);
                    //    if (ARTrade == null)
                    //    {
                    //        voucherHeader = ctlVoucherHeader1.Save("A/R Trade Entry", true, crParameter.DRTransactionId, session: session, ReferenceDoc1: crParameter.ReferenceDoc, referenceDoc2: crParameter.ReferenceDoc2);
                    //        ARTrade = new AccountsReceivableTrade(session);
                    //        ARTrade.DocumentId = voucherHeader.DocumentId;
                    //    }
                    //    voucherHeader = ctlVoucherHeader1.VoucherHeader;
                    //}
                    //else
                    //{
                    //    voucherHeader = ctlVoucherHeader1.Save("A/R Trade Entry", true, crParameter.DRTransactionId, session: session, ReferenceDoc1: crParameter.ReferenceDoc, referenceDoc2: crParameter.ReferenceDoc2);
                    //    ARTrade = new AccountsReceivableTrade(session);
                    //    ARTrade.DocumentId = voucherHeader.DocumentId;
                    //}
                }
                else
                {

                    voucherHeader = ctlVoucherHeader1.Save("A/R Cash Receipt Entry", isValidated: true, ReferenceDoc1: crParameter.ReferenceDoc, referenceDoc2: crParameter.ReferenceDoc2, forcedDocNo: crParameter.ReferenceDoc);

                    // ARTrade = new AccountsReceivableTrade(session);
                    // ARTrade.DocumentId = voucherHeader.DocumentId;

                }

                Enterprise.Controls.xctlCashReceiptDetails xctlCashReceiptDetails1 = new xctlCashReceiptDetails();

                //xctlCashReceiptDetails1.AddPaymentItem(arConfig.DebitAccountId, Convert.ToDecimal(crParameter.TotalAmount),additionalInfo: ctlVoucherHeader1.VoucherHeaderName + (crParameter.ARTrade != null ? " - " + crParameter.ARTrade.TransactionDate.ToShortDateString() : "") + " - " + crParameter.ReferenceDoc, crParameter.ReferenceDoc, accountsReceivableId: crParameter.ARTrade != null ? crParameter.ARTrade.AccountsReceivableId : 0, accountsReceivableNonTradeId: 0, customerId: Convert.ToInt32(crParameter.CustomerId), AccountsReceivableConfigId: crPar);


                int debitAccountId = Globals.CompanyAccountSetup.CashRegisterBalanceId;

                if (Globals.CompanyAccountSetup.CashRegisterBalanceId == 0)
                    debitAccountId = Globals.CompanyAccountSetup.UndepositedFundsId;

                //decimal totalDebitAdjust = Convert.ToDecimal(this.xctlCashReceiptDe//tails2.colCredit.SummaryItem.SummaryValue);

                xdtl.AddDebitItem(AccountId: debitAccountId, Amount: Convert.ToDecimal(crParameter.TotalAmount));

                xdtl.AddCreditItem(AccountId: crParameter.CreditAccountId, Amount: Convert.ToDecimal(crParameter.TotalAmount), customerId: crParameter.CustomerId,  remarks: crParameter.Remarks);

                CashReceipt cashReceipt = ctlVoucherHeader1.GetCashReceipHeader(voucherHeader, session: session);
                cashReceipt.Amount = Convert.ToDecimal(crParameter.TotalAmount);
                cashReceipt.AmountTendered = Convert.ToDecimal(crParameter.TotalAmount);
                cashReceipt.ChangeAmount = 0;
                cashReceipt.CashType = "cash";
                cashReceipt.DocReference = crParameter.ReferenceDoc;
                cashReceipt.Save();
                cashReceipt.Reload();

                xctlCashReceiptDetails1.SaveCashReceiptDetail(cashReceipt.CashReceiptId, voucherHeader, session: session);

                xdtl.saveVoucherDetail(voucherHeader, ctlVoucherHeader1.JournalHeader, session: session);

                xdtl.UpdateSubsidiaryLedgers(ref voucherHeader, session: session);

              

            }


            return voucherHeader;

            //}
            //catch (Exception err)
            //{
            //    Enterprise.Controls.Globals.LogError(err);
            //    MessageBox.Show(err.Message + " Transaction Aborted");
            //}
        }




        private void textEditReferenceDoc_ParseEditValue(object sender, DevExpress.XtraEditors.Controls.ConvertEditValueEventArgs e)
        {
            if (e.Value != null)
            {
                ReferenceDoc = Convert.ToString(e.Value);
            }
        }

        private void textEditCustomerReference_ParseEditValue(object sender, DevExpress.XtraEditors.Controls.ConvertEditValueEventArgs e)
        {
            if (e.Value != null)
            {
                CustomerReference = Convert.ToString(e.Value);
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
                this.xctlNameType1.RefreshSubsidiaryLookup();
                //currentARTrade = new AccountsReceivableTrade();

                //this.xpCollectionARConfig = null;
                //his.xpCollectionARConfig = new XPCollection(new Session(), typeof(AccountsReceivableConfig));
                this.xpDataViewARConfig1.PopulateProperties();
                if (this.xpDataViewARConfig1.Count > 0)
                {
                    arConfig = new AccountsReceivableConfig();
                    arConfig = arConfig.Load(Convert.ToInt32(this.xpDataViewARConfig1[0]["AccountsReceivableConfigId"]));
                    this.lookUpEditARAccountId.EditValue = arConfig.AccountsReceivableConfigId;

                    this.searchLookUpEditCustomer.Properties.DataSource = null;
                    // XPDataView xpDataCustomers = Customer.GetCustomerLookupByCompanyId
                    //(global::Enterprise.Controls.Properties.Settings.Default.DefaultCompanyId);
                    XPDataView xpDataCustomers = Enterprise.Controls.Globals.CustomerLookUp;  //.GetCustomerLookupByCompanyIdAndBranchId
                                                                                              //(Enterprise.Controls.Globals.DefaultBranch.CompanyId, Enterprise.Controls.Globals.DefaultBranch.BranchId);
                    System.Windows.Forms.BindingSource source = new System.Windows.Forms.BindingSource();
                    source.DataSource = xpDataCustomers;
                    if (xpDataCustomers != null)
                        if (xpDataCustomers.Count > 0)
                        {
                            this.searchLookUpEditCustomer.Properties.DataSource = source;
                            this.searchLookUpEditCustomer.Properties.DisplayMember = "CustomerName";
                            this.searchLookUpEditCustomer.Properties.ValueMember = "CustomerId";
                        }
                    dateEditTransactionDate.EditValue = DateTime.Now;
                }
                else
                {
                    System.Windows.Forms.MessageBox.Show("A/R Default Configuration not yet setup.");
                }
            }
        }

        private void xctlAREntry_Load(object sender, EventArgs e)
        {
            if (!Globals.IsInDesignMode())
            {
                LoadRef();
                this.xctlNameType1.SetDefaultNameClass("customer");
                if (xpDataViewARConfig1 != null)
                    if (xpDataViewARConfig1.Count == 1)
                    {
                        this.layoutControlItemARAccount.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Never;
                    }
                    else
                        this.layoutControlItemARAccount.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Always;

                LoadCostCenter();
            }
        }

        private void lookUpEditARAccountId_EditValueChanged(object sender, EventArgs e)
        {
            var lok = sender as LookUpEdit;
            arConfig = new AccountsReceivableConfig();
            arConfig = arConfig.Load(Convert.ToInt32(lok.EditValue));
            if (arConfig != null && Customer!=null)
            {
                //CurrentARTrade = new AccountsReceivableTrade();
                ARTradeList = AccountsReceivableTrade.GetAccountsReceivableTradeByCustomerIdAndAccountId(Customer.CustomerId, Convert.ToInt32(arConfig.DebitAccountId));
            }
        }


        public void SaveARNonTradeEntry(ARParameter ar = null)
        {
            if (ar == null)
            {
                ar = new ARParameter();

                if (Customer != null)
                    ar.CustomerId = Customer.CustomerId;
                if (Member != null)
                    ar.MemberId = Member.MemberId;
                if (Branch != null)
                    ar.BranchId = Branch.BranchId;
                if (Contact != null)
                    ar.ContactId = Contact.ContactId;
                if (Personnel != null)
                    ar.PersonnelId = Personnel.PersonnelId;
                if (Provider != null)
                    ar.ProviderId = Provider.ProviderId;


                ar.ARAccountId = Convert.ToInt32(arConfig.DebitAccountId);
                ar.DueDate = Convert.ToDateTime(dateEditDueDate.EditValue);
                ar.TransactionDate = Convert.ToDateTime(dateEditTransactionDate.EditValue);
                ar.ReferenceDoc = textEditReferenceDoc.EditValue.ToString();
                ar.SessionUser = this.Tag as Personnel;
                ar.TotalAmount = Convert.ToDouble(calcEditAmount.EditValue);
                ar.IsBeginningBalance = Convert.ToBoolean(checkEditIsBeginningBalance.EditValue);
            }


            var ctlVoucherHeader = new xctlVoucherHeader();
            var begBal = new BeginningBalance();
            var thisCustomer = new Customer();
            thisCustomer = Customer.GetByCustomerId(Convert.ToInt32(CustomerId));

            ctlVoucherHeader.DocCode = "ARV";
            ctlVoucherHeader.CustomerId = ar.CustomerId;
            ctlVoucherHeader.TransactionDate = Convert.ToDateTime(ar.TransactionDate);
            ctlVoucherHeader.TotalAmount = Convert.ToDouble(ar.TotalAmount);
            ctlVoucherHeader.Tag = ar.SessionUser;

            var voucherHeader = ctlVoucherHeader.Save("AR Non Trade Entry", true);

            if (ar.IsBeginningBalance)
            {
                if (ar.DebitAccountId > 0)
                    begBal.AccountId = ar.DebitAccountId;
                else
                    begBal.AccountId = ar.ARAccountId;
                begBal.CustomerId = Convert.ToInt32(voucherHeader.CustomerId);
                begBal.DebitBalance = Convert.ToDecimal(ctlVoucherHeader.TotalAmount);
                begBal.Encoded = DateTime.Now;
                begBal.EncodedBy = Convert.ToInt32(voucherHeader.PersonnelId);
                begBal.Save();
                begBal.Reload();
            }

            var ARTrade = new AccountsReceivableNonTrade();
            if (arConfig == null)
            {
                arConfig = new AccountsReceivableConfig();
                arConfig = arConfig.Load(Convert.ToInt32( Enterprise.Controls.Globals.DefaultAccountsReceivableNonTradeConfigId));
            }

            if (arConfig!=null)
            {
                ARTrade.AccountsReceivableConfigId = arConfig.AccountsReceivableConfigId;
                ARTrade.TransactionDate = voucherHeader.TransactionDate;
                ARTrade.CustomerId = voucherHeader.CustomerId;
                ARTrade.DocumentId = voucherHeader.DocumentId;
                ARTrade.IsCancelled = false;
                if (ar.DebitAccountId > 0)
                    ARTrade.AccountId = ar.DebitAccountId;
                else
                    ARTrade.AccountId = ar.ARAccountId;
                ARTrade.Amount = Convert.ToDecimal(ar.TotalAmount);
                ARTrade.Balance = ARTrade.Amount;
                ARTrade.DueDate = Convert.ToDateTime(ar.DueDate);
                if (ar.ReferenceDoc != null)
                {
                    if (ar.ReferenceDoc != string.Empty)
                    {
                        //    ARTrade.Reference = ar.ReferenceDoc;
                    }
                }
                ARTrade.HostBranchId = Enterprise.Controls.Globals.DefaultBranch.BranchId;
                ARTrade.Save();
                ARTrade.Reload();

                thisCustomer.AccountsReceivableNonTradeId = ARTrade.AccountsReceivableNonTradeId;

                CurrentARNonTrade = ARTrade;

                var ARTradeLedger = new AccountsReceivableNonTradeLedger();
                ARTradeLedger.TransactionDate = voucherHeader.TransactionDate;

                ARTradeLedger.AccountId = ARTrade.AccountId;
                ARTradeLedger.AccountsReceivableNonTradeId = ARTrade.AccountsReceivableNonTradeId;
                ARTradeLedger.Debit = ARTrade.Amount;
                ARTradeLedger.Credit = 0;
                ARTradeLedger.AccountId = ar.ARAccountId;
                ARTradeLedger.Remarks = ARTrade.Reference;
                ARTradeLedger.Save();
                ARTradeLedger.Reload();

                var voucherDetail = new VoucherDetail();
                voucherDetail.VoucherId = voucherHeader.VoucherId;
                voucherDetail.AccountId = ARTrade.AccountId;
                voucherDetail.Debit = ARTrade.Amount;
                voucherDetail.CustomerId = ARTrade.CustomerId;
                voucherDetail.TransactionDate = voucherHeader.TransactionDate;
                voucherDetail.Save();
                voucherDetail.Reload();
                voucherDetail = null;

                var ARConfig =  AccountsReceivableConfig.GetByDebitAccountId(ARTrade.AccountId);
                //ARConfig = ARConfig.GetByDebitAccountId(ARTrade.AccountId);
                voucherDetail = new VoucherDetail();
                voucherDetail.VoucherId = voucherHeader.VoucherId;
                if (ar.CreditAccountId > 0)
                    voucherDetail.AccountId = ar.CreditAccountId;
                else
                    voucherDetail.AccountId = ARConfig.CreditAccountId;
                voucherDetail.Credit = Convert.ToDecimal(ARTrade.Amount);
                voucherDetail.CustomerId = ARTrade.CustomerId;
                voucherDetail.TransactionDate = voucherHeader.TransactionDate;
                voucherDetail.Save();
                voucherDetail.Reload();

                var lastEntry = new CustomerLedger();
                //if (thisCustomer.LastCustomerLedgerId != null)
                //{
                //    lastEntry = lastEntry.Load(Convert.ToInt32(thisCustomer.LastCustomerLedgerId));
                //}


                CustomerSubsidiaryAccount CustomerSubAccount = CustomerSubsidiaryAccount.GetByCustomerIdAndAccountId(thisCustomer.CustomerId, ar.ARAccountId);

                if (CustomerSubAccount.CustomerLedgerId > 0)
                {
                    lastEntry = lastEntry.Load(Convert.ToInt32(CustomerSubAccount.CustomerLedgerId));
                }
                else
                {
                    if (thisCustomer.LastCustomerLedgerId > 0)
                    {
                        lastEntry = lastEntry.Load(Convert.ToInt32(thisCustomer.LastCustomerLedgerId));
                    }
                }

                var customerLedger = new CustomerLedger();
                customerLedger.AccountId = ARTrade.AccountId;
                customerLedger.CustomerId = Convert.ToInt32(voucherHeader.CustomerId);
                customerLedger.TransactionDate = voucherHeader.TransactionDate;
                customerLedger.DocumentId = voucherHeader.DocumentId;
                customerLedger.DocReference = ARTrade.Reference;
                if (lastEntry != null)
                {
                    customerLedger.PreviousBalance = lastEntry.CurrentBalance;
                }
                customerLedger.Debit = ARTrade.Amount;
                customerLedger.CurrentBalance = customerLedger.PreviousBalance + customerLedger.Debit;
                customerLedger.Posted = DateTime.Now;
                customerLedger.PostedBy = ar.SessionUser.PersonnelId;
                if (lastEntry != null)
                {
                    customerLedger.LastCustomerLedgerId = lastEntry.CustomerLedgerId;
                }
                customerLedger.Save();
                customerLedger.Reload();

                thisCustomer.LastCustomerLedgerId = customerLedger.CustomerLedgerId;
                thisCustomer.Save();

                thisCustomer.Reload();
                CustomerSubAccount.CustomerLedgerId = customerLedger.CustomerLedgerId;
                CustomerSubAccount.Save();
                CustomerSubAccount.Reload();
            }
        }

        public void RestoreLayout(XtraForm frm)
        {
            this.xctlNameType1.RestoreLayout(frm);
            this.layoutControlAREntry.RestoreLayout(frm.Name, settingsFolder: Enterprise.Controls.Globals.SettingsFolder);

        }
        public void RestoreLayout(string frmName, bool IsRestoreFromCommon = false)
        {
            this.xctlNameType1.RestoreLayout(frmName, IsRestoreFromCommon: IsRestoreFromCommon);
            this.layoutControlAREntry.RestoreLayout(frmName, settingsFolder: Enterprise.Controls.Globals.SettingsFolder);
        }

        public void RestoreDefaultLayout(string frmName)
        {
            // this.xctlNameType1.RestoreLayout(frmName);
            this.layoutControlAREntry.RestoreLayout(frmName, IsRestoreDefault: true, settingsFolder: Enterprise.Controls.Globals.SettingsFolder);
        }

        public void SaveLayout(string frmName)
        {
            this.xctlNameType1.SaveLayout(frmName);

            this.layoutControlAREntry.SaveLayout(frmName, settingsFolder: Enterprise.Controls.Globals.SettingsFolder);

        }

        public void SaveLayout(XtraForm frm, bool IsSaveToCommon = false)
        {
            this.xctlNameType1.SaveLayout(frm, IsSaveToCommon: IsSaveToCommon);
            McREAD.Utilities.CFunctions.SaveLayoutToXML(frm, this.layoutControlAREntry, HomeFolder: Enterprise.Controls.Globals.SettingsFolder);

        }

        public void setCustomerId(int customerId)
        {
            //this.xctlNameType1.SetCustomerId(customerId);
            this.searchLookUpEditCustomer.EditValue = customerId;
         //   if (xctlNameType1.CustomerName != null)
            //    this.searchLookUpEditCustomer.Text = this.xctlNameType1.CustomerName;
        }
        private void searchLookUpEditCustomer_EditValueChanged(object sender, EventArgs e) 
        {
            var lok = sender as SearchLookUpEdit;
            if (lok.EditValue != null)
            {
                Customer = Customer.GetByCustomerId(Convert.ToInt32(lok.EditValue));
                if (Customer != null)
                    this.CustomerId = Customer.CustomerId;
                if (Customer.ContactInfoId != null)
                {
                    customerAddress = new ContactInfo();
                    if (Customer.CustomerContactInfoId > 0)
                    {
                        customerAddress = customerAddress.Load(Convert.ToInt32(Customer.CustomerContactInfoId));
                        textEditAddress.Text = customerAddress.Address1 + customerAddress.Address2;
                    }
                }
                if (xpCollectionARConfig != null)
                    if (xpCollectionARConfig.Count == 1)
                    {
                        foreach (AccountsReceivableConfig item in xpCollectionARConfig)
                        {
                           // CurrentARTrade = new AccountsReceivableTrade();
                            ARTradeList = AccountsReceivableTrade.GetAccountsReceivableTradeByCustomerIdAndAccountId(Customer.CustomerId, Convert.ToInt32(item.DebitAccountId));
                            arConfig = item;
                            lookUpEditARAccountId.Enabled = false;
                        }

                    }

                RaiseOnCustomerSelectedEvent();
            }
        }

        private void calcEditAmount_EditValueChanged(object sender, EventArgs e)
        {
            CalcEdit calc = sender as CalcEdit;
            this.AR_Amount = Convert.ToDecimal(calc.EditValue);
        }


        public void ClearEntries()
        {

           // this.searchLookUpEditCustomer.EditValue = null;
            this.textEditParticulars.EditValue = null;
            this.calcEditAmount.EditValue = 0;
            if (this.textEditReferenceDoc.EditValue != null)
                this.textEditReferenceDoc.EditValue = null;
            if (this.textEditCustomerReference.EditValue != null)
                this.textEditCustomerReference.EditValue = null;
            if (this.dateEditDueDate.EditValue != null)
                this.dateEditDueDate.EditValue = null;
            //if (this.lookUpEditARAccountId != null)
            //    this.lookUpEditARAccountId.EditValue = null;
            if (this.checkEditIsBeginningBalance.EditValue != null)
                this.checkEditIsBeginningBalance.EditValue = false;

        }

        public void LoadEntries(AccountsReceivableTrade arTrade)
        {

            // this.searchLookUpEditCustomer.EditValue = null;

            this.dateEditTransactionDate.EditValue = arTrade.TransactionDate;
            this.textEditParticulars.EditValue = null;
            this.calcEditAmount.EditValue = arTrade.Amount;
            this.textEditParticulars.EditValue = arTrade.Remarks;
            this.textEditReferenceDoc.EditValue = arTrade.Reference;

            // if (this.textEditCustomerReference.EditValue != null)

            this.textEditCustomerReference.EditValue = arTrade.CustomerReference;

            if (arTrade.DueDate != DateTime.MinValue)
                this.dateEditDueDate.EditValue = arTrade.DueDate;

            //if (this.lookUpEditARAccountId != null)

            this.lookUpEditARAccountId.EditValue = arTrade.AccountId;

            //  if (this.checkEditIsBeginningBalance.EditValue != null)
            //  this.checkEditIsBeginningBalance.EditValue = arTrade.

            this.searchLookUpEditCustomer.EditValue = arTrade.CustomerId;

            EnableEditing();

        }

        public void EnableEditing(bool IsEdit=false)
        {
            // this.searchLookUpEditCustomer.EditValue = null;
            this.dateEditTransactionDate.Enabled = IsEdit;
            this.textEditParticulars.Enabled = IsEdit;
            this.calcEditAmount.Enabled = IsEdit;
            // if (this.textEditReferenceDoc.EditValue != null)
            this.textEditReferenceDoc.Enabled = IsEdit;
            this.textEditParticulars.Enabled = IsEdit;
            // if (this.textEditCustomerReference.EditValue != null)
            this.textEditCustomerReference.Enabled = IsEdit;
            // if (this.dateEditDueDate.EditValue != null)
            this.dateEditDueDate.Enabled = IsEdit;
            //if (this.lookUpEditARAccountId != null)
            this.lookUpEditARAccountId.Enabled = IsEdit;
            //  if (this.checkEditIsBeginningBalance.EditValue != null)
            //  this.checkEditIsBeginningBalance.EditValue = arTrade.
            this.searchLookUpEditCustomer.Enabled = IsEdit;
            this.checkEditIsBeginningBalance.Enabled = IsEdit;
        }
       private void searchLookUpEditCustomer_DoubleClick(object sender, EventArgs e)
        {
            xfrmCustomer xfrm = new xfrmCustomer();
            xfrm.Tag = this.Tag;
            xfrm.ShowDialog();
            if (xfrm.Customer != null)
            {
                this.xpDataViewCustomer1.LoadData(); // xpViewCustomers.Reload();
                //this.customerTableAdapter.Fill(this.enterpriseDataset.Customer);
            }
        }

        public void EnableAmountEditing(bool IsEdit=false)
        {
            this.calcEditAmount.Enabled = IsEdit;
        }

        public void ModifyARTradeEntry(ARParameter ar = null, bool isNotify = true)
        {
            Session session = new Session();

            decimal oldAmount = 0;
            if (ar == null)
            {
                ar = new ARParameter();
                // ar.CustomerId = Customer.CustomerId;
                if (Customer != null)
                    ar.CustomerId = Customer.CustomerId;
                if (Member != null)
                    ar.MemberId = Member.MemberId;
                if (Branch != null)
                    ar.BranchId = Branch.BranchId;
                if (Contact != null)
                    ar.ContactId = Contact.ContactId;
                if (Personnel != null)
                    ar.PersonnelId = Personnel.PersonnelId;
                if (Provider != null)
                    ar.ProviderId = Provider.ProviderId;

                if (SubsidiaryAccount != null)
                    ar.SubsidiaryAccountId = SubsidiaryAccount.SubsidiaryAccountId;


                // ar.ARAccountId = Convert.ToInt32(arConfig.DebitAccountId);
                ar.DueDate = Convert.ToDateTime(dateEditDueDate.EditValue);
                ar.TransactionDate = Convert.ToDateTime(dateEditTransactionDate.EditValue);
                if (textEditReferenceDoc.EditValue != null)
                    ar.ReferenceDoc = textEditReferenceDoc.EditValue.ToString();

                if (textEditCustomerReference.EditValue != null)
                    ar.CustomerReference = textEditCustomerReference.EditValue.ToString();
                ar.SessionUser = Tag as Personnel;
                ar.TotalAmount = Convert.ToDouble(calcEditAmount.EditValue);
                ar.IsBeginningBalance = Convert.ToBoolean(checkEditIsBeginningBalance.EditValue);
                if (this.textEditParticulars.EditValue != null)
                    ar.Remarks = this.textEditParticulars.EditValue.ToString();
            }

            // var CurrentARTrade = new AccountsReceivableTrade();
            //  CurrentARTrade.AccountsReceivableConfigId = arConfig.AccountsReceivableConfigId;
 
            CurrentARTrade.TransactionDate = ar.TransactionDate;
  
            // voucherHeader.TransactionDate;
            //   CurrentARTrade.CustomerId = voucherHeader.CustomerId;
            //   CurrentARTrade.DocumentId = voucherHeader.DocumentId;
 
            CurrentARTrade.IsCancelled = false;
 
            //if (ar.DebitAccountId > 0)
            //    CurrentARTrade.AccountId = ar.DebitAccountId;
            //else
            //    CurrentARTrade.AccountId = ar.ARAccountId;

            oldAmount = CurrentARTrade.Amount; //store old value
            CurrentARTrade.Amount = Convert.ToDecimal(ar.TotalAmount);
            CurrentARTrade.Balance = CurrentARTrade.Amount - CurrentARTrade.AmountPaid;
            CurrentARTrade.DueDate = Convert.ToDateTime(ar.DueDate);
 
            if (ar.ReferenceDoc != null)
            {
                if (ar.ReferenceDoc != string.Empty)
                {
                    CurrentARTrade.Reference = ar.ReferenceDoc;
                }
            }
  
            if (ar.CustomerReference != null)
            {
                if (ar.CustomerReference != string.Empty)
                {
                    CurrentARTrade.CustomerReference = ar.CustomerReference;
                }
            }
        
            if (ar.SalesHeaderId > 0)
            {
                CurrentARTrade.SalesHeaderId = ar.SalesHeaderId;
            }
      
            CurrentARTrade.Remarks = ar.Remarks;

            CurrentARTrade.Save();
            CurrentARTrade.Reload();

            XPCollection ARTradeLedgerList = AccountsReceivableTradeLedger.GetByAccountsReceivableId(Convert.ToInt32(CurrentARTrade.AccountsReceivableId), session: session);
            // int ledgerCount = 0;
     
            foreach (AccountsReceivableTradeLedger ledger in ARTradeLedgerList)
            {
                //modify entry
                if (ledger.Debit == oldAmount)
                {
                    ledger.TransactionDate = CurrentARTrade.TransactionDate;
                    ledger.AccountId = CurrentARTrade.AccountId;
                    //ledger.AccountReceivableId = CurrentARTrade.AccountsReceivableId;
                    ledger.Debit = CurrentARTrade.Amount;
                    ledger.Credit = 0;
                    // ledger.AccountId = Convert.ToInt32(this.xctlSalesDetail2.ARSalesAccountId);
                    // ledger.Remarks = ARTrade.Reference;
                    //ledger.AccountId = CurrentARTrade.AccountId;
                    if (ARTrade != null)
                    {
                        if (ARTrade.Reference != null)
                            ledger.ReferenceDoc = ARTrade.Reference.Trim();
                    }
                    if (ar.Remarks != null)
                        ledger.Remarks = ar.Remarks;
                    // ARTradeLedger.Save();
                    ledger.Save();
                    ledger.Reload();
                }

            }

            VoucherHeader voucherHeader = VoucherHeader.GetByDocumentId(CurrentARTrade.DocumentId, session: session);
     
            if (voucherHeader != null)
            {
                if (voucherHeader.DocReference != ar.ReferenceDoc)
                    voucherHeader.DocReference = ar.ReferenceDoc;

                if (voucherHeader.Particulars != ar.Remarks)
                    voucherHeader.Particulars = ar.Remarks;

                //  if (voucherHeader.TransactionDate != ar.TransactionDate)
                //  {
                voucherHeader.TransactionDate = ar.TransactionDate;
                var vdtls = VoucherDetail.GetByVoucherId(voucherHeader.VoucherId, session: session);
              
                foreach (VoucherDetail vdtl in vdtls )
                {                   
                   
                    if (vdtl.SubsidiaryAccountId != null)
                    {
                        vdtl.TransactionDate = ar.TransactionDate;
                        if (vdtl.Debit > 0)
                            vdtl.Debit = CurrentARTrade.Amount;
                        if (vdtl.Credit > 0)
                            vdtl.Credit = CurrentARTrade.Amount;

                        vdtl.Save();
                        vdtl.Reload();

                        SubsidiaryAccountLedger subsidiaryAccountLedger = SubsidiaryAccountLedger.GetByDocumentId(Convert.ToInt32(CurrentARTrade.DocumentId), session: session);

                        if (subsidiaryAccountLedger.Credit > 0)
                            subsidiaryAccountLedger.Credit = CurrentARTrade.Amount;
                        if (subsidiaryAccountLedger.Debit > 0)
                            subsidiaryAccountLedger.Debit = CurrentARTrade.Amount;
                        subsidiaryAccountLedger.CurrentBalance = subsidiaryAccountLedger.PreviousBalance + subsidiaryAccountLedger.Debit - subsidiaryAccountLedger.Credit;
                        subsidiaryAccountLedger.DocReference = ar.ReferenceDoc;
                        subsidiaryAccountLedger.Remarks = ar.Remarks;
                        subsidiaryAccountLedger.TransactionDate = ar.TransactionDate;
                        subsidiaryAccountLedger.Save();
                        subsidiaryAccountLedger.Reload();

                       //update customer ledger balances downward
                       SubsidiaryAccountLedger.UpdateSubsidiaryAccountLedgerBalance(subsidiaryAccountLedger, session: session);
                        // Enterprise.Controls.xctlAccountDetails.UpdateSubsidiaryAccountLedger(ref voucherHeader, vdtl, ar.ReferenceDoc, ar.Remarks);
                    }
                }
                // }

                voucherHeader.Save();
                voucherHeader.Reload();
            }

            if (CurrentARTrade.CustomerId != null)
            {

                CustomerLedger customerLedger = CustomerLedger.GetByCustomerIdAndDocumentId(Convert.ToInt32(CurrentARTrade.CustomerId), Convert.ToInt32(CurrentARTrade.DocumentId));

                if (customerLedger.Credit > 0)
                    customerLedger.Credit = CurrentARTrade.Amount;
                if (customerLedger.Debit > 0)
                    customerLedger.Debit = CurrentARTrade.Amount;

                customerLedger.CurrentBalance = customerLedger.PreviousBalance + customerLedger.Debit - customerLedger.Credit;
                customerLedger.DocReference = ar.ReferenceDoc;
                customerLedger.Remarks = ar.Remarks;
                customerLedger.TransactionDate = ar.TransactionDate;
                customerLedger.Save();
                customerLedger.Reload();

                //update customer ledger balances downward
                CustomerLedger.UpdateCustomerLedgerBalance(customerLedger, session: session);
            }

            if (CurrentARTrade.ContactId != null)
            {
                ContactLedger ContactLedger = ContactLedger.GetByContactIdAndDocumentId(Convert.ToInt32(CurrentARTrade.ContactId), Convert.ToInt32(CurrentARTrade.DocumentId));

                if (ContactLedger.Credit > 0)
                    ContactLedger.Credit = CurrentARTrade.Amount;
                if (ContactLedger.Debit > 0)
                    ContactLedger.Debit = CurrentARTrade.Amount;
                ContactLedger.CurrentBalance = ContactLedger.PreviousBalance + ContactLedger.Debit - ContactLedger.Credit;
                ContactLedger.DocReference = ar.ReferenceDoc;
                ContactLedger.Remarks = ar.Remarks;
                ContactLedger.TransactionDate = ar.TransactionDate;
                ContactLedger.Save();
                ContactLedger.Reload();

                //update Contact ledger balances downward
                ContactLedger.UpdateContactLedgerBalance(ContactLedger);
            }

            if (CurrentARTrade.PersonnelId != null)
            {
                PersonnelLedger PersonnelLedger = PersonnelLedger.GetByPersonnelIdAndDocumentId(Convert.ToInt32(CurrentARTrade.PersonnelId), Convert.ToInt32(CurrentARTrade.DocumentId));

                if (PersonnelLedger.Credit > 0)
                    PersonnelLedger.Credit = CurrentARTrade.Amount;
                if (PersonnelLedger.Debit > 0)
                    PersonnelLedger.Debit = CurrentARTrade.Amount;
                PersonnelLedger.CurrentBalance = PersonnelLedger.PreviousBalance + PersonnelLedger.Debit - PersonnelLedger.Credit;
                PersonnelLedger.DocReference = ar.ReferenceDoc;
                PersonnelLedger.Remarks = ar.Remarks;
                PersonnelLedger.TransactionDate = ar.TransactionDate;
                PersonnelLedger.Save();
                PersonnelLedger.Reload();

                //update Personnel ledger balances downward
                PersonnelLedger.UpdatePersonnelLedgerBalance(PersonnelLedger);
            }

            if (CurrentARTrade.ProviderId != null)
            {
                ProviderLedger ProviderLedger = ProviderLedger.GetByProviderIdAndDocumentId(Convert.ToInt32(CurrentARTrade.ProviderId), Convert.ToInt32(CurrentARTrade.DocumentId));

                if (ProviderLedger.Credit > 0)
                    ProviderLedger.Credit = CurrentARTrade.Amount;
                if (ProviderLedger.Debit > 0)
                    ProviderLedger.Debit = CurrentARTrade.Amount;
                ProviderLedger.CurrentBalance = ProviderLedger.PreviousBalance + ProviderLedger.Debit - ProviderLedger.Credit;
                ProviderLedger.DocReference = ar.ReferenceDoc;
                ProviderLedger.Remarks = ar.Remarks;
                ProviderLedger.TransactionDate = ar.TransactionDate;
                ProviderLedger.Save();
                ProviderLedger.Reload();

                //update Provider ledger balances downward
                ProviderLedger.UpdateProviderLedgerBalance(ProviderLedger);
            }

            if (CurrentARTrade.MemberId != null)
            {
                MemberLedger MemberLedger = MemberLedger.GetByMemberIdAndDocumentId(Convert.ToInt32(CurrentARTrade.MemberId), Convert.ToInt32(CurrentARTrade.DocumentId));

                if (MemberLedger.Credit > 0)
                    MemberLedger.Credit = CurrentARTrade.Amount;
                if (MemberLedger.Debit > 0)
                    MemberLedger.Debit = CurrentARTrade.Amount;
                MemberLedger.CurrentBalance = MemberLedger.PreviousBalance + MemberLedger.Debit - MemberLedger.Credit;
                MemberLedger.DocReference = ar.ReferenceDoc;
                MemberLedger.Remarks = ar.Remarks;
                MemberLedger.TransactionDate = ar.TransactionDate;
                MemberLedger.Save();
                MemberLedger.Reload();

                //update Member ledger balances downward
                MemberLedger.UpdateMemberLedgerBalance(MemberLedger);
            }

            if (CurrentARTrade.BranchId != null)
            {
                BranchLedger BranchLedger = BranchLedger.GetByBranchIdAndDocumentId(Convert.ToInt32(CurrentARTrade.BranchId), Convert.ToInt32(CurrentARTrade.DocumentId));

                if (BranchLedger.Credit > 0)
                    BranchLedger.Credit = CurrentARTrade.Amount;
                if (BranchLedger.Debit > 0)
                    BranchLedger.Debit = CurrentARTrade.Amount;
                BranchLedger.CurrentBalance = BranchLedger.PreviousBalance + BranchLedger.Debit - BranchLedger.Credit;
                BranchLedger.DocReference = ar.ReferenceDoc;
                BranchLedger.Remarks = ar.Remarks;
                BranchLedger.TransactionDate = ar.TransactionDate;
                BranchLedger.Save();
                BranchLedger.Reload();

                //update Branch ledger balances downward
                BranchLedger.UpdateBranchLedgerBalance(BranchLedger);
            }
     
            if (CurrentARTrade.SubsidiaryAccountId != null)
            {

                SubsidiaryAccountLedger SubsidiaryAccountLedger = SubsidiaryAccountLedger.GetBySubsidiaryAccountIdAndDocumentId(Convert.ToInt32(CurrentARTrade.SubsidiaryAccountId), Convert.ToInt32(CurrentARTrade.DocumentId));
                if (SubsidiaryAccountLedger != null)
                {
                    if (SubsidiaryAccountLedger.Credit > 0)
                        SubsidiaryAccountLedger.Credit = CurrentARTrade.Amount;
                    if (SubsidiaryAccountLedger.Debit > 0)
                        SubsidiaryAccountLedger.Debit = CurrentARTrade.Amount;

                    SubsidiaryAccountLedger.CurrentBalance = SubsidiaryAccountLedger.PreviousBalance + SubsidiaryAccountLedger.Debit - SubsidiaryAccountLedger.Credit;
                    SubsidiaryAccountLedger.DocReference = ar.ReferenceDoc;
                    SubsidiaryAccountLedger.Remarks = ar.Remarks;
                    SubsidiaryAccountLedger.TransactionDate = ar.TransactionDate;
                    SubsidiaryAccountLedger.Save();
                    SubsidiaryAccountLedger.Reload();

                    //update SubsidiaryAccount ledger balances downward
                    SubsidiaryAccountLedger.UpdateSubsidiaryAccountLedgerBalance(SubsidiaryAccountLedger, session: session);
                }
            }
 
        }

        private void textEditReferenceDoc_Leave(object sender, EventArgs e)
        {
            TextEdit txt = sender as TextEdit;
            if (txt.EditValue != null)
            {
                int RecordCount = 0;
                string transDetail = "";
                if (AccountsReceivableTrade.IsExist(reference: txt.EditValue.ToString(), recordCount: out RecordCount, TransactionDetail: out transDetail, CustomerId: null))
                {
                    //  IsNoDuplicateEntry = false;
                    //  if (isNotify)
                    System.Windows.Forms.MessageBox.Show(RecordCount.ToString() + " Record/s already exist. \n" + transDetail, "Duplicate Record Detected", System.Windows.Forms.MessageBoxButtons.OK);
                }
            }
        }

        #region "Events for NameType Control Selection"

        private void xctlNameType1_OnBranchSelectedEvent(object sender, EventArgs e)
        {
            this.Branch = null;
            this.Client = null;
            this.Customer = null;
            this.Member = null;
            this.Personnel = null;
            this.Contact = null;
            this.Provider = null;
            this.SubsidiaryAccount = null;
            this.Department = null;
            this.Division = null;
            this.Section = null;

            this.BranchId = null;
            this.CustomerId = null;
            this.ClientId = null;
            this.ContactId = null;
            this.PersonnelId = null;
            this.MemberId = null;
            this.ProviderId = null; 
            this.SubsidiaryAccount = null;  
            this.DepartmentId = null;   
            this.DivisionId = null; 
            this.SectionId = null;  


            ContactInfo BranchAddress;

            if (this.xctlNameType1.BranchId != null)
            {
                BranchId = Convert.ToInt32(this.xctlNameType1.BranchId);
                Branch = Branch.GetByBranchId(Convert.ToInt32(this.xctlNameType1.BranchId));
                if (Branch != null)
                {
                    if (Branch.ContactInfoId > 0)
                    {
                        BranchAddress = new ContactInfo();
                        if (Branch.BranchContactInfoId > 0)
                        {
                            BranchAddress = ContactInfo.GetByContactInfoId(Convert.ToInt32(Branch.BranchContactInfoId));
                            textEditAddress.Text = BranchAddress.Address1 + BranchAddress.Address2;
                        }
                    }
                    if (xpCollectionARConfig != null)
                        if (xpCollectionARConfig.Count == 1)
                        {
                            foreach (AccountsReceivableConfig item in xpCollectionARConfig)
                            {
                                // CurrentARTrade = new AccountsReceivableTrade();
                                ARTradeList = AccountsReceivableTrade.GetAccountsReceivableTradeByBranchIdAndAccountId(Branch.BranchId, Convert.ToInt32(item.DebitAccountId));
                                arConfig = item;
                                lookUpEditARAccountId.Enabled = false;
                            }

                        }

                    RaiseOnBranchSelectedEvent();
                }
            }

        }


        private void xctlNameType1_OnClientSelectedEvent(object sender, EventArgs e)
        {
            this.Branch = null;
            this.Client = null;
            this.Customer = null;
            this.Member = null;
            this.Personnel = null;
            this.Contact = null;
            this.Provider = null;
            this.SubsidiaryAccount = null;
            this.Department = null;
            this.Division = null;
            this.Section = null;

            this.BranchId = null;
            this.CustomerId = null;
            this.ClientId = null;
            this.ContactId = null;
            this.PersonnelId = null;
            this.MemberId = null;
            this.ProviderId = null;
            this.SubsidiaryAccount = null;
            this.DepartmentId = null;
            this.DivisionId = null;
            this.SectionId = null;


            ContactInfo ClientAddress;

            if (this.xctlNameType1.ClientId != null)
            {
                ClientId = Convert.ToInt32(this.xctlNameType1.ClientId);
                Client = Client.GetByClientId(Convert.ToInt32(this.xctlNameType1.ClientId));
                if (Client != null)
                {
                    this.ClientId = Client.ClientId;
                    if (Client.ClientContactInfoId > 0)
                    {
                        ClientAddress = new ContactInfo();
                        if (Client.ClientContactInfoId > 0)
                        {
                            ClientAddress = ContactInfo.GetByContactInfoId(Convert.ToInt32(Client.ClientContactInfoId));
                            textEditAddress.Text = ClientAddress.Address1 + ClientAddress.Address2;
                        }
                    }
                    if (xpCollectionARConfig != null)
                        if (xpCollectionARConfig.Count == 1)
                        {
                            foreach (AccountsReceivableConfig item in xpCollectionARConfig)
                            {
                                // CurrentARTrade = new AccountsReceivableTrade();
                                ARTradeList = AccountsReceivableTrade.GetAccountsReceivableTradeByClientIdAndAccountId(Client.ClientId, Convert.ToInt32(item.DebitAccountId));
                                arConfig = item;
                                lookUpEditARAccountId.Enabled = false;
                            }

                        }

                    RaiseOnClientSelectedEvent();
                }
            }


        }


        private void xctlNameType1_OnContactSelectedEvent(object sender, EventArgs e)
        {
            this.Branch = null;
            this.Client = null;
            this.Customer = null;
            this.Member = null;
            this.Personnel = null;
            this.Contact = null;
            this.Provider = null;
            this.SubsidiaryAccount = null;
            this.Department = null;
            this.Division = null;
            this.Section = null;

            this.BranchId = null;
            this.CustomerId = null;
            this.ClientId = null;
            this.ContactId = null;
            this.PersonnelId = null;
            this.MemberId = null;
            this.ProviderId = null;
            this.SubsidiaryAccount = null;
            this.DepartmentId = null;
            this.DivisionId = null;
            this.SectionId = null;

            ContactInfo ContactAddress;

            if (this.xctlNameType1.ContactId != null)
            {
                ContactId = Convert.ToInt32(this.xctlNameType1.ContactId);
                Contact = Contact.GetByContactId(Convert.ToInt32(this.xctlNameType1.ContactId));
                if (Contact != null)
                {
                    if (Contact.ContactInfoId > 0)
                    {
                        ContactAddress = new ContactInfo();
                        if (Contact.ContactInfoId > 0)
                        {
                            ContactAddress = ContactInfo.GetByContactInfoId(Convert.ToInt32(Contact.ContactInfoId));
                            textEditAddress.Text = ContactAddress.Address1 + ContactAddress.Address2;
                        }
                    }
                    if (xpCollectionARConfig != null)
                        if (xpCollectionARConfig.Count == 1)
                        {
                            foreach (AccountsReceivableConfig item in xpCollectionARConfig)
                            {
                                // CurrentARTrade = new AccountsReceivableTrade();
                                ARTradeList = AccountsReceivableTrade.GetAccountsReceivableTradeByContactIdAndAccountId(Contact.ContactId, Convert.ToInt32(item.DebitAccountId));
                                arConfig = item;
                                lookUpEditARAccountId.Enabled = false;
                            }

                        }

                    RaiseOnContactSelectedEvent();
                }
            }

        }

        private void xctlNameType1_OnCustomerSelectedEvent(object sender, EventArgs e)
        {
            this.Branch = null;
            this.Client = null;
            this.Customer = null;
            this.Member = null;
            this.Personnel = null;
            this.Contact = null;
            this.Provider = null;
            this.SubsidiaryAccount = null;
            this.Department = null;
            this.Division = null;
            this.Section = null;

            this.BranchId = null;
            this.CustomerId = null;
            this.ClientId = null;
            this.ContactId = null;
            this.PersonnelId = null;
            this.MemberId = null;
            this.ProviderId = null;
            this.SubsidiaryAccount = null;
            this.DepartmentId = null;
            this.DivisionId = null;
            this.SectionId = null;


            ContactInfo CustomerAddress;

            if (this.xctlNameType1.CustomerId != null)
            {
                CustomerId = Convert.ToInt32(this.xctlNameType1.CustomerId);
                Customer = Customer.GetByCustomerId(Convert.ToInt32(this.xctlNameType1.CustomerId));
                if (Customer != null)
                {
                    this.CustomerId = Customer.CustomerId;
                    if (Customer.ContactInfoId > 0)
                    {
                        CustomerAddress = new ContactInfo();
                        if (Customer.CustomerContactInfoId > 0)
                        {
                            CustomerAddress = ContactInfo.GetByContactInfoId(Convert.ToInt32(Customer.CustomerContactInfoId));
                            textEditAddress.Text = CustomerAddress.Address1 + CustomerAddress.Address2;
                        }
                    }
                    if (xpCollectionARConfig != null)
                        if (xpCollectionARConfig.Count == 1)
                        {
                            foreach (AccountsReceivableConfig item in xpCollectionARConfig)
                            {
                                // CurrentARTrade = new AccountsReceivableTrade();
                                ARTradeList = AccountsReceivableTrade.GetAccountsReceivableTradeByCustomerIdAndAccountId(Customer.CustomerId, Convert.ToInt32(item.DebitAccountId));
                                arConfig = item;
                                lookUpEditARAccountId.Enabled = false;
                            }

                        }

                    RaiseOnCustomerSelectedEvent();
                }
            }

        }

        private void xctlNameType1_OnMemberSelectedEvent(object sender, EventArgs e)
        {
            this.Branch = null;
            this.Client = null;
            this.Customer = null;
            this.Member = null;
            this.Personnel = null;
            this.Contact = null;
            this.Provider = null;
            this.SubsidiaryAccount = null;
            this.Department = null;
            this.Division = null;
            this.Section = null;

            this.BranchId = null;
            this.CustomerId = null;
            this.ClientId = null;
            this.ContactId = null;
            this.PersonnelId = null;
            this.MemberId = null;
            this.ProviderId = null;
            this.SubsidiaryAccount = null;
            this.DepartmentId = null;
            this.DivisionId = null;
            this.SectionId = null;

            ContactInfo MemberAddress;

            if (this.xctlNameType1.MemberId != null)
            {
                MemberId = Convert.ToInt32(this.xctlNameType1.MemberId);
                Member = Member.GetByMemberId(Convert.ToInt32(this.xctlNameType1.MemberId));
                if (Member != null)
                {
                    if (Member.ContactInfoId > 0)
                    {
                        MemberAddress = new ContactInfo();
                        if (Member.ContactInfoId > 0)
                        {
                            MemberAddress = ContactInfo.GetByContactInfoId(Convert.ToInt32(Member.ContactInfoId));
                            textEditAddress.Text = MemberAddress.Address1 + MemberAddress.Address2;
                        }
                    }
                    if (xpCollectionARConfig != null)
                        if (xpCollectionARConfig.Count == 1)
                        {
                            foreach (AccountsReceivableConfig item in xpCollectionARConfig)
                            {
                                // CurrentARTrade = new AccountsReceivableTrade();
                                ARTradeList = AccountsReceivableTrade.GetAccountsReceivableTradeByMemberIdAndAccountId(Member.MemberId, Convert.ToInt32(item.DebitAccountId));
                                arConfig = item;
                                lookUpEditARAccountId.Enabled = false;
                            }

                        }

                    RaiseOnMemberSelectedEvent();
                }
            }

        }

        private void xctlNameType1_OnPersonnelSelectedEvent(object sender, EventArgs e)
        {
            this.Branch = null;
            this.Client = null;
            this.Customer = null;
            this.Member = null;
            this.Personnel = null;
            this.Contact = null;
            this.Provider = null;
            this.SubsidiaryAccount = null;
            this.Department = null;
            this.Division = null;
            this.Section = null;

            this.BranchId = null;
            this.CustomerId = null;
            this.ClientId = null;
            this.ContactId = null;
            this.PersonnelId = null;
            this.MemberId = null;
            this.ProviderId = null;
            this.SubsidiaryAccount = null;
            this.DepartmentId = null;
            this.DivisionId = null;
            this.SectionId = null;

            ContactInfo PersonnelAddress;

            if (this.xctlNameType1.PersonnelId != null)
            {
                PersonnelId = Convert.ToInt32(this.xctlNameType1.PersonnelId);
                Personnel = Personnel.GetByPersonnelId(Convert.ToInt32(this.xctlNameType1.PersonnelId));
                if (Personnel != null)
                {
                    if (Personnel.ContactInfoId > 0)
                    {
                        PersonnelAddress = new ContactInfo();
                        if (Personnel.ContactInfoId > 0)
                        {
                            PersonnelAddress = ContactInfo.GetByContactInfoId(Convert.ToInt32(Personnel.ContactInfoId));
                            textEditAddress.Text = PersonnelAddress.Address1 + PersonnelAddress.Address2;
                        }
                    }
                    if (xpCollectionARConfig != null)
                        if (xpCollectionARConfig.Count == 1)
                        {
                            foreach (AccountsReceivableConfig item in xpCollectionARConfig)
                            {
                                // CurrentARTrade = new AccountsReceivableTrade();
                                ARTradeList = AccountsReceivableTrade.GetAccountsReceivableTradeByPersonnelIdAndAccountId(Personnel.PersonnelId, Convert.ToInt32(item.DebitAccountId));
                                arConfig = item;
                                lookUpEditARAccountId.Enabled = false;
                            }

                        }

                    RaiseOnPersonnelSelectedEvent();
                }
            }

        }

        private void xctlNameType1_OnProviderSelectedEvent(object sender, EventArgs e)
        {
            this.Branch = null;
            this.Client = null;
            this.Customer = null;
            this.Member = null;
            this.Personnel = null;
            this.Contact = null;
            this.Provider = null;
            this.SubsidiaryAccount = null;
            this.Department = null;
            this.Division = null;
            this.Section = null;

            this.BranchId = null;
            this.CustomerId = null;
            this.ClientId = null;
            this.ContactId = null;
            this.PersonnelId = null;
            this.MemberId = null;
            this.ProviderId = null;
            this.SubsidiaryAccount = null;
            this.DepartmentId = null;
            this.DivisionId = null;
            this.SectionId = null;

            ContactInfo ProviderAddress;

            if (this.xctlNameType1.ProviderId != null)
            {
                ProviderId = Convert.ToInt32(this.xctlNameType1.ProviderId);
                Provider = Provider.GetByProviderId(Convert.ToInt32(this.xctlNameType1.ProviderId));
                if (Provider != null)
                {
                    if (Provider.ContactInfoId > 0)
                    {
                        ProviderAddress = new ContactInfo();
                        if (Provider.ContactInfoId > 0)
                        {
                            ProviderAddress = ContactInfo.GetByContactInfoId(Convert.ToInt32(Provider.ContactInfoId));
                            textEditAddress.Text = ProviderAddress.Address1 + ProviderAddress.Address2;
                        }
                    }
                    if (xpCollectionARConfig != null)
                        if (xpCollectionARConfig.Count == 1)
                        {
                            foreach (AccountsReceivableConfig item in xpCollectionARConfig)
                            {
                                // CurrentARTrade = new AccountsReceivableTrade();
                                ARTradeList = AccountsReceivableTrade.GetAccountsReceivableTradeByProviderIdAndAccountId(Provider.ProviderId, Convert.ToInt32(item.DebitAccountId));
                                arConfig = item;
                                lookUpEditARAccountId.Enabled = false;
                            }

                        }

                    RaiseOnProviderSelectedEvent();
                }
            }

        }

        private void xctlNameType1_OnSubsidiaryAccountSelectedEvent(object sender, EventArgs e)
        {
            this.Branch = null;
            this.Client = null;
            this.Customer = null;
            this.Member = null;
            this.Personnel = null;
            this.Contact = null;
            this.Provider = null;
            this.SubsidiaryAccount = null;
            this.Department = null;
            this.Division = null;
            this.Section = null;

            this.BranchId = null;
            this.CustomerId = null;
            this.ClientId = null;
            this.ContactId = null;
            this.PersonnelId = null;
            this.MemberId = null;
            this.ProviderId = null;
            this.SubsidiaryAccount = null;
            this.DepartmentId = null;
            this.DivisionId = null;
            this.SectionId = null;

            ContactInfo SubsidiaryAccountAddress;

            if (this.xctlNameType1.SubsidiaryAccountId != null)
            {
                SubsidiaryAccountId = Convert.ToInt32(this.xctlNameType1.SubsidiaryAccountId);
                SubsidiaryAccount = SubsidiaryAccount.GetBySubsidiaryAccountId(Convert.ToInt32(this.xctlNameType1.SubsidiaryAccountId));
                if (SubsidiaryAccount != null)
                {
                    if (SubsidiaryAccount.ContactInfoId > 0)
                    {
                        SubsidiaryAccountAddress = new ContactInfo();
                        if (SubsidiaryAccount.ContactInfoId != null)
                        {
                            SubsidiaryAccountAddress = ContactInfo.GetByContactInfoId(Convert.ToInt32(SubsidiaryAccount.ContactInfoId));
                            textEditAddress.Text = SubsidiaryAccountAddress.Address1 + SubsidiaryAccountAddress.Address2;
                        }
                    }
                    if (xpCollectionARConfig != null)
                        if (xpCollectionARConfig.Count == 1)
                        {
                            foreach (AccountsReceivableConfig item in xpCollectionARConfig)
                            {
                                // CurrentARTrade = new AccountsReceivableTrade();
                                ARTradeList = AccountsReceivableTrade.GetAccountsReceivableTradeBySubsidiaryAccountId(SubsidiaryAccount.SubsidiaryAccountId);
                                arConfig = item;
                                lookUpEditARAccountId.Enabled = false;
                            }

                        }

                    RaiseOnSubsidiarySelectedEvent();
                }
            }
        }


        private void xctlNameType1_OnDepartmentSelectedEvent(object sender, EventArgs e)
        {
            this.Branch = null;
            this.Client = null;
            this.Customer = null;
            this.Member = null;
            this.Personnel = null;
            this.Contact = null;
            this.Provider = null;
            this.SubsidiaryAccount = null;
            this.Department = null;
            this.Division = null;
            this.Section = null;

            this.BranchId = null;
            this.CustomerId = null;
            this.ClientId = null;
            this.ContactId = null;
            this.PersonnelId = null;
            this.MemberId = null;
            this.ProviderId = null;
            this.SubsidiaryAccount = null;
            this.DepartmentId = null;
            this.DivisionId = null;
            this.SectionId = null;


            ContactInfo DepartmentAddress;

            if (this.xctlNameType1.DepartmentId != null)
            {
                DepartmentId = Convert.ToInt32(this.xctlNameType1.DepartmentId);
                Department = Department.GetByDepartmentId(Convert.ToInt32(this.xctlNameType1.DepartmentId));
                if (Department != null)
                {
                    if (Department.ContactInfoId > 0)
                    {
                        DepartmentAddress = new ContactInfo();
                        if (Department.ContactInfoId > 0)
                        {
                            DepartmentAddress = ContactInfo.GetByContactInfoId(Convert.ToInt32(Department.ContactInfoId));
                            textEditAddress.Text = DepartmentAddress.Address1 + DepartmentAddress.Address2;
                        }
                    }
                    if (xpCollectionARConfig != null)
                        if (xpCollectionARConfig.Count == 1)
                        {
                            foreach (AccountsReceivableConfig item in xpCollectionARConfig)
                            {
                                // CurrentARTrade = new AccountsReceivableTrade();
                                ARTradeList = AccountsReceivableTrade.GetAccountsReceivableTradeByDepartmentIdAndAccountId(Department.DepartmentId, Convert.ToInt32(item.DebitAccountId));
                                arConfig = item;
                                lookUpEditARAccountId.Enabled = false;
                            }

                        }

                    RaiseOnDepartmentSelectedEvent();
                }
            }


        }

        private void xctlNameType1_OnDivisionSelectedEvent(object sender, EventArgs e)
        {
            this.Branch = null;
            this.Client = null;
            this.Customer = null;
            this.Member = null;
            this.Personnel = null;
            this.Contact = null;
            this.Provider = null;
            this.SubsidiaryAccount = null;
            this.Department = null;
            this.Division = null;
            this.Section = null;

            this.BranchId = null;
            this.CustomerId = null;
            this.ClientId = null;
            this.ContactId = null;
            this.PersonnelId = null;
            this.MemberId = null;
            this.ProviderId = null;
            this.SubsidiaryAccount = null;
            this.DepartmentId = null;
            this.DivisionId = null;
            this.SectionId = null;


            ContactInfo DivisionAddress;

            if (this.xctlNameType1.DivisionId != null)
            {
                DivisionId = Convert.ToInt32(this.xctlNameType1.DivisionId);
                Division = Division.GetByDivisionId(Convert.ToInt32(this.xctlNameType1.DivisionId));
                if (Division != null)
                {
                    if (Division.ContactInfoId > 0)
                    {
                        DivisionAddress = new ContactInfo();
                        if (Division.ContactInfoId > 0)
                        {
                            DivisionAddress = ContactInfo.GetByContactInfoId(Convert.ToInt32(Division.ContactInfoId));
                            textEditAddress.Text = DivisionAddress.Address1 + DivisionAddress.Address2;
                        }
                    }
                    if (xpCollectionARConfig != null)
                        if (xpCollectionARConfig.Count == 1)
                        {
                            foreach (AccountsReceivableConfig item in xpCollectionARConfig)
                            {
                                // CurrentARTrade = new AccountsReceivableTrade();
                                ARTradeList = AccountsReceivableTrade.GetAccountsReceivableTradeByDivisionIdAndAccountId(Division.DivisionId, Convert.ToInt32(item.DebitAccountId));
                                arConfig = item;
                                lookUpEditARAccountId.Enabled = false;
                            }

                        }

                    RaiseOnDivisionSelectedEvent();
                }
            }


        }

        private void xctlNameType1_OnSectionSelectedEvent(object sender, EventArgs e)
        {
            this.Branch = null;
            this.Client = null;
            this.Customer = null;
            this.Member = null;
            this.Personnel = null;
            this.Contact = null;
            this.Provider = null;
            this.SubsidiaryAccount = null;
            this.Department = null;
            this.Division = null;
            this.Section = null;

            this.BranchId = null;
            this.CustomerId = null;
            this.ClientId = null;
            this.ContactId = null;
            this.PersonnelId = null;
            this.MemberId = null;
            this.ProviderId = null;
            this.SubsidiaryAccount = null;
            this.DepartmentId = null;
            this.DivisionId = null;
            this.SectionId = null;


            ContactInfo SectionAddress;

            if (this.xctlNameType1.SectionId != null)
            {
                SectionId = Convert.ToInt32(this.xctlNameType1.SectionId);
                Section = Section.GetBySectionId(Convert.ToInt32(this.xctlNameType1.SectionId));
                if (Section != null)
                {
                    if (Section.ContactInfoId > 0)
                    {
                        SectionAddress = new ContactInfo();
                        if (Section.ContactInfoId > 0)
                        {
                            SectionAddress = ContactInfo.GetByContactInfoId(Convert.ToInt32(Section.ContactInfoId));
                            textEditAddress.Text = SectionAddress.Address1 + SectionAddress.Address2;
                        }
                    }
                    if (xpCollectionARConfig != null)
                        if (xpCollectionARConfig.Count == 1)
                        {
                            foreach (AccountsReceivableConfig item in xpCollectionARConfig)
                            {
                                // CurrentARTrade = new AccountsReceivableTrade();
                                ARTradeList = AccountsReceivableTrade.GetAccountsReceivableTradeBySectionIdAndAccountId(Section.SectionId, Convert.ToInt32(item.DebitAccountId));
                                arConfig = item;
                                lookUpEditARAccountId.Enabled = false;
                            }

                        }

                    RaiseOnSectionSelectedEvent();
                }
            }


        }

        #endregion  "Events for NameType Control Selection"

        private void layoutControlAREntry_PopupMenuShowing(object sender, DevExpress.XtraLayout.PopupMenuShowingEventArgs e)
        {
            McLayoutControl layoutControl = (McLayoutControl)sender;
            layoutControl.McLayoutControl_PopupMenuShowing(sender, e);

        }

        public void SetDefaultNameClass(string classname)
        {
            this.xctlNameType1.SetDefaultNameClass(classname.ToLower());
        }

            private void textEditParticulars_EditValueChanged(object sender, EventArgs e)
        {
            TextEdit txt = sender as TextEdit;
            Remarks = Convert.ToString(txt.EditValue);
        }

        private void xctlAREntry_ControlRemoved(object sender, ControlEventArgs e)
        {
            this.Dispose();
        }

        public string SelectedHostBranchIds
        { get; set; }
        public void LoadCostCenter()
        {
            if (string.IsNullOrEmpty(SelectedHostBranchIds))
            {
                this.xpDataViewCostCenter.WhereClause = "IsActive=1 AND HostBranchId=" + Globals.DefaultBranch.BranchId;
            }
            else
            {
                this.xpDataViewCostCenter.WhereClause = "IsActive = 1 AND HostBranchId IN (" + SelectedHostBranchIds + ")";
            }


            this.xpDataViewCostCenter.LoadData();
            // this.repositoryItemMcSearchLookUpEditCostCenter.DataSource = this.xpDataViewCostCenter;


        }

     public VoucherHeader SaveCREntry3(McREAD.Interfaces.ParameterClasses.CRParameter crParameter, bool isNotify = true, bool IsEdit = false, Session session = null)
        {
            if (session == null)
                session = new Session();

            VoucherHeader voucherHeader = null;
            var xdtl = new Enterprise.Controls.xctlAccountDetails();

            if (crParameter == null)
            {
                crParameter = new McREAD.Interfaces.ParameterClasses.CRParameter();

                if (this.Provider != null)
                    crParameter.ProviderId = Provider.ProviderId;
                if (this.Customer != null)
                    crParameter.CustomerId = this.Customer.CustomerId;
                if (this.Contact != null)
                    crParameter.ContactId = this.Contact.ContactId;
                if (this.Personnel != null)
                    crParameter.PersonnelId = this.Personnel.PersonnelId;
                if (this.Member != null)
                    crParameter.MemberId = this.Member.MemberId;
                if (this.Branch != null)
                    crParameter.BranchId = this.Branch.BranchId;
                if (this.SubsidiaryAccount != null)
                    crParameter.SubsidiaryAccountId = this.SubsidiaryAccount.SubsidiaryAccountId;
                if (this.Client != null)
                    crParameter.ClientId = this.Client.ClientId;
                if (this.Department != null)
                    crParameter.DepartmentId = this.Department.DepartmentId;
                if (this.Division != null)
                    crParameter.DivisionId = this.Division.DivisionId;
                if (this.Section != null)
                    crParameter.SectionId = this.Section.SectionId;


                crParameter.TransactionDate = Convert.ToDateTime(dateEditTransactionDate.EditValue);
                crParameter.TotalAmount = Convert.ToDouble(this.calcEditAmount.EditValue);
                crParameter.Particulars = textEditParticulars.Text;
                crParameter.DueDate = Convert.ToDateTime(dateEditDueDate.EditValue);
                if (textEditReferenceDoc.EditValue != null)
                    crParameter.ReferenceDoc = textEditReferenceDoc.EditValue.ToString();
                crParameter.ARAccountId = Convert.ToInt32(lookUpEditARAccountId.EditValue);
                crParameter.ARConfig = arConfig;
                crParameter.SessionUser = Enterprise.Controls.Globals.LoggedPersonnel;

                //app.Provider = Provider;
                // apConfig = 
            }

            {
                xctlVoucherHeader ctlVoucherHeader1 = new xctlVoucherHeader();

                ctlVoucherHeader1.DocCode = DocumentTypeCodes.OfficialReceiptDocumentCode;

                if (crParameter.ReferenceDoc != null)
                {
                    if (crParameter.ReferenceDoc.Contains(DocumentTypeCodes.CashSalesInvoiceDocumentCode))
                        ctlVoucherHeader1.DocCode = DocumentTypeCodes.CashSalesInvoiceDocumentCode;
                    if (crParameter.ReferenceDoc.Contains(DocumentTypeCodes.CollectionReceiptDocumentCode))
                        ctlVoucherHeader1.DocCode = DocumentTypeCodes.CollectionReceiptDocumentCode;
                    if (crParameter.ReferenceDoc.Contains(DocumentTypeCodes.OfficialReceiptDocumentCode))
                        ctlVoucherHeader1.DocCode = DocumentTypeCodes.OfficialReceiptDocumentCode;
                    if (crParameter.ReferenceDoc.Contains(DocumentTypeCodes.AccountsPayableDocumentCode))
                        ctlVoucherHeader1.DocCode = DocumentTypeCodes.AcknowledgementReceiptDocumentCode;
                }

                if (crParameter.ProviderId > 0)
                {
                    ctlVoucherHeader1.ProviderId = crParameter.ProviderId;

                    var entity = Provider.GetByProviderId((int)crParameter.ProviderId);
                    ctlVoucherHeader1.VoucherHeaderName = entity.ProviderName;
                }

                if (crParameter.CustomerId != null)
                    if (crParameter.CustomerId > 0)
                    {
                        ctlVoucherHeader1.CustomerId = crParameter.CustomerId;

                        var entity = Customer.GetByCustomerId(Convert.ToInt32(crParameter.CustomerId), session: session);
                        ctlVoucherHeader1.VoucherHeaderName = entity.CustomerName;
                    }

                if (crParameter.ContactId != null)
                    if (crParameter.ContactId > 0)
                    {
                        ctlVoucherHeader1.ContactId = crParameter.ContactId;

                        var entity = Contact.GetByContactId(Convert.ToInt32(crParameter.ContactId), session: session);
                        ctlVoucherHeader1.VoucherHeaderName = entity.ContactName;
                    }

                if (crParameter.PersonnelId != null)
                    if (crParameter.PersonnelId > 0)
                    {
                        ctlVoucherHeader1.PersonnelId = crParameter.PersonnelId;

                        var entity = Personnel.GetByPersonnelId(Convert.ToInt32(crParameter.PersonnelId), session: session);
                        ctlVoucherHeader1.VoucherHeaderName = entity.PersonName;
                    }

                if (crParameter.MemberId != null)
                    if (crParameter.MemberId > 0)
                    {
                        ctlVoucherHeader1.MemberId = crParameter.MemberId;

                        var entity = Member.GetByMemberId(Convert.ToInt32(crParameter.MemberId), session: session);
                        ctlVoucherHeader1.VoucherHeaderName = entity.MemberName;
                    }

                if (crParameter.BranchId != null)
                    if (crParameter.BranchId > 0)
                    {
                        ctlVoucherHeader1.BranchId = crParameter.BranchId;

                        var entity = Branch.GetByBranchId(Convert.ToInt32(crParameter.BranchId), session: session);
                        ctlVoucherHeader1.VoucherHeaderName = entity.BranchName;
                    }

                if (crParameter.SubsidiaryAccountId != null)
                    if (crParameter.SubsidiaryAccountId > 0)
                    {
                        ctlVoucherHeader1.SubsidiaryAccountId = (int)crParameter.SubsidiaryAccountId;

                        var entity = SubsidiaryAccount.GetBySubsidiaryAccountId(Convert.ToInt32(crParameter.SubsidiaryAccountId), session: session);
                        ctlVoucherHeader1.VoucherHeaderName = entity.AccountName;
                    }

                ctlVoucherHeader1.TransactionDate = crParameter.TransactionDate;

                if (crParameter.IsFreightOnly)
                    ctlVoucherHeader1.TotalAmount = Convert.ToDouble(crParameter.FreightInAmount);
                else
                    ctlVoucherHeader1.Tag = crParameter.SessionUser;

                ctlVoucherHeader1.Particulars = crParameter.Particulars;
                ctlVoucherHeader1.DocReference = crParameter.ReferenceDoc;


                if (crParameter.DocumentId != null)
                {
                    //ctlVoucherHeader1.VoucherHeader = VoucherHeader.GetByDocumentId((int)crParameter.DocumentId, session: session);
                    //if (ctlVoucherHeader1.VoucherHeader != null)
                    //{
                    //    DocumentLog docLog = DocumentLog.GetByDocumentId((int)crParameter.DocumentId, session: session);
                    //    ctlVoucherHeader1.VoucherHeader = ctlVoucherHeader1.Save(VoucherHeader.GetByDocumentId((int)crParameter.DocumentId), "Edit " + docLog.BranchDocNo, isValidated: true, transactionId: crParameter.DRTransactionId, session: session, ReferenceDoc1: crParameter.ReferenceDoc, referenceDoc2: crParameter.ReferenceDoc2);
                    //    ARTrade = AccountsReceivableTrade.GetByDocumentId((int)crParameter.DocumentId, session: session);
                    //    if (ARTrade == null)
                    //    {
                    //        voucherHeader = ctlVoucherHeader1.Save("A/R Trade Entry", true, crParameter.DRTransactionId, session: session, ReferenceDoc1: crParameter.ReferenceDoc, referenceDoc2: crParameter.ReferenceDoc2);
                    //        ARTrade = new AccountsReceivableTrade(session);
                    //        ARTrade.DocumentId = voucherHeader.DocumentId;
                    //    }
                    //    voucherHeader = ctlVoucherHeader1.VoucherHeader;
                    //}
                    //else
                    //{
                    //    voucherHeader = ctlVoucherHeader1.Save("A/R Trade Entry", true, crParameter.DRTransactionId, session: session, ReferenceDoc1: crParameter.ReferenceDoc, referenceDoc2: crParameter.ReferenceDoc2);
                    //    ARTrade = new AccountsReceivableTrade(session);
                    //    ARTrade.DocumentId = voucherHeader.DocumentId;
                    //}
                }
                else
                {

                    voucherHeader = ctlVoucherHeader1.Save("A/R Cash Receipt Entry", isValidated: true, ReferenceDoc1: crParameter.ReferenceDoc, referenceDoc2: crParameter.ReferenceDoc2, forcedDocNo: crParameter.ReferenceDoc);

                    // ARTrade = new AccountsReceivableTrade(session);
                    // ARTrade.DocumentId = voucherHeader.DocumentId;

                }

                Enterprise.Controls.xctlCashReceiptDetails xctlCashReceiptDetails1 = new xctlCashReceiptDetails();

                xctlCashReceiptDetails1.AddPaymentItem(Globals.CompanyAccountSetup.SalesOfNonStockId, Amount: Convert.ToDecimal(crParameter.TotalAmount),additionalInfo: ctlVoucherHeader1.VoucherHeaderName + (crParameter.ARTrade != null ? " - " + crParameter.ARTrade.TransactionDate.ToShortDateString() : "") + " - " + crParameter.ReferenceDoc,remarks: crParameter.ReferenceDoc, accountsReceivableId: crParameter.ARTrade != null ? crParameter.ARTrade.AccountsReceivableId : 0, accountsReceivableNonTradeId: 0, customerId: Convert.ToInt32(crParameter.CustomerId), AccountsReceivableConfigId: null);


                int debitAccountId = Globals.CompanyAccountSetup.CashRegisterBalanceId;

                if (Globals.CompanyAccountSetup.CashRegisterBalanceId == 0)
                    debitAccountId = Globals.CompanyAccountSetup.UndepositedFundsId;

                //decimal totalDebitAdjust = Convert.ToDecimal(this.xctlCashReceiptDe//tails2.colCredit.SummaryItem.SummaryValue);

                xdtl.AddDebitItem(AccountId: debitAccountId, Amount: Convert.ToDecimal(crParameter.TotalAmount));

                if (crParameter.Discount > 0)
                {
                    xdtl.AddDebitItem(AccountId: crParameter.DiscountAccountId, Amount: Convert.ToDecimal(crParameter.Discount));



                }

                xdtl.AddCreditItem(AccountId: crParameter.CreditAccountId, Amount: Convert.ToDecimal(crParameter.TotalAmount), customerId: crParameter.CustomerId, remarks: crParameter.Remarks);

                CashReceipt cashReceipt = ctlVoucherHeader1.GetCashReceipHeader(voucherHeader, session: session);
                cashReceipt.Amount = Convert.ToDecimal(crParameter.TotalAmount);
                cashReceipt.AmountTendered = Convert.ToDecimal(crParameter.TotalAmount);
                cashReceipt.ChangeAmount = 0;
                cashReceipt.CashType = "cash";
                cashReceipt.DocReference = crParameter.ReferenceDoc;
                cashReceipt.Save();
                cashReceipt.Reload();

                xctlCashReceiptDetails1.SaveCashReceiptDetail(cashReceipt.CashReceiptId, voucherHeader, session: session);

                xdtl.saveVoucherDetail(voucherHeader, ctlVoucherHeader1.JournalHeader, session: session);

                xdtl.UpdateSubsidiaryLedgers(ref voucherHeader, session: session);



            }


            return voucherHeader;

            //}
            //catch (Exception err)
            //{
            //    Enterprise.Controls.Globals.LogError(err);
            //    MessageBox.Show(err.Message + " Transaction Aborted");
            //}
        }

    }
}

