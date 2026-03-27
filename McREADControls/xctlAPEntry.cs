using DevExpress.CodeParser;
using DevExpress.DataProcessing;
using DevExpress.Map.Native;
using DevExpress.Web.Internal.XmlProcessor;
using DevExpress.Xpo;
using DevExpress.XtraEditors;
using DevExpress.XtraRichEdit.Commands.Internal;
using Enterprise.Controls.Helpers;
using Enterprise.Types.Generated.XPO.Coop;
using Enterprise.Types.Generated.XPO.Database;
using Enterprise.Types.GeneratedTypes.XPO;
using McREAD.GlobalClasses;
using McREAD.Utilities;
using McREAD.Utilities.Helpers;
using System;
using System.Collections.Generic;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.ListView;
using VoucherDetail = Enterprise.Types.GeneratedTypes.XPO.VoucherDetail;
using VoucherHeader = Enterprise.Types.GeneratedTypes.XPO.VoucherHeader;

namespace Enterprise.Controls
{
    public partial class xctlAPEntry : DevExpress.XtraEditors.XtraUserControl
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
        Personnel loggedPersonnel;
        Contact contact;
        Branch branch;
        Types.Generated.XPO.Coop.Member member;
        Provider provider;
        XPCollection APTradeList = null;
        public AccountsPayableConfig apConfig;
        private ContactInfo ProviderAddress;
        private AccountsPayableTrade currentAPTrade;
        public DateTime DueDate { get; set; }
        public string ReferenceDoc { get; set; }

        //private bool _SalesIsCash = true;
        //public bool SalesIsCash
        //{
        //    get
        //    {
        //        return _SalesIsCash;
        //    }
        //    set
        //    {
        //        _SalesIsCash = value;
        //    }
        //}
        public Personnel personnel { get; set; }

        public int ProviderId { get; set; }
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


        public Types.Generated.XPO.Coop.Member Member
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

        SubsidiaryAccount subsidiaryAccount;
        public SubsidiaryAccount SubsidiaryAccount
        {
            get { return subsidiaryAccount; }
            set
            {
                subsidiaryAccount = value;
            }
        }

        Client client;
        public Client Client
        {
            get { return client; }
            set
            {
                client = value;
            }
        }

        public Department Department { get; set; }

        public Division Division {get; set;}

        public Section Section { get; set; }



        //public delegate void OnProviderSelectedEventHandler(object sender, EventArgs e);

        //public event OnProviderSelectedEventHandler OnProviderSelectedEvent;

        //protected virtual void RaiseOnProviderSelectedEvent()
        //{
        //    if (OnProviderSelectedEvent != null)
        //    {
        //        OnProviderSelectedEvent(this, new EventArgs());
        //    }
        //}

        public xctlAPEntry()
        {
            InitializeComponent();
            this.xpDataViewProvider1.LoadingEnabled = true;
            this.layoutControlAPEntry.SetLayoutControlDefaultOptions();

        }

        private void lookUpEdit1_EditValueChanged(object sender, EventArgs e)
        {
            var lok = sender as SearchLookUpEdit;
            if (lok.EditValue != null)
            {
                Provider = null;
                Provider = new Provider();
                ProviderId = Convert.ToInt32(lok.EditValue);

                Provider = Provider.Load(Convert.ToInt32(lok.EditValue));
                if (Provider.ContactInfoId != null)
                {
                    ProviderAddress = new ContactInfo();
                    ProviderAddress = ProviderAddress.Load(Convert.ToInt32(Provider.ContactInfoId));
                    if (ProviderAddress != null)
                    {
                        textEditAddress.Text = ProviderAddress.Address1 + ProviderAddress.Address2;
                    }
                }
                if (this.xpDataViewAPConfig1.Count == 1)
                {
                    if (currentAPTrade == null)
                        currentAPTrade = new AccountsPayableTrade();
                }
                else
                {

                }
               // if (currentAPTrade != null)
               //     currentAPTrade = AccountsPayableTrade.GetUnPaidAccountsPayablesTradeByProviderIdAndAccountId(Provider.ProviderId, Convert.ToInt32(apConfig.DebitAccountId));

                lookUpEditAPAccountId.Enabled = true;
                RaiseOnProviderSelectedEvent();
            }
        }

        public VoucherHeader SaveAPTradeEntry1(out int? liquidationVoucherId, APParameter app = null, bool isNotify = true, bool IsEdit = false, Session session = null)
        {
            if (session == null)
                session = new Session();

            liquidationVoucherId = null;

            if (app == null)
            {
                app = new APParameter();
                if (lookUpEditProvider.EditValue != null)
                    app.ProviderId = Convert.ToInt32(lookUpEditProvider.EditValue);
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

                if (this.SubsidiaryAccount != null)
                    app.SubsidiaryAccountId = this.SubsidiaryAccount.SubsidiaryAccountId;
                if (this.Client != null)
                    app.ClientId = this.Client.ClientId;
                if (this.Department != null)
                    app.DepartmentId = this.Department.DepartmentId;
                if (this.Division != null)
                    app.DivisionId = this.Division.DivisionId;
                if (this.Section != null)
                    app.SectionId = this.Section.SectionId;

                app.TransactionDate = Convert.ToDateTime(dateEditTransactionDate.EditValue);
                app.TotalAmount = Convert.ToDouble(textEditAmount.EditValue);
                if (app.Particulars!=null)
                    if (!app.Particulars.Contains(textEditParticulars.Text.Trim()))
                        app.Particulars = textEditParticulars.Text;
                
                app.DueDate = Convert.ToDateTime(dateEditDueDate.EditValue);

                if (textEditReferenceDoc.EditValue != null)
                    app.ReferenceDoc = textEditReferenceDoc.EditValue.ToString();

                app.APAccountId = Convert.ToInt32(lookUpEditAPAccountId.EditValue);
                app.APConfig = apConfig;
                app.SessionUser = Enterprise.Controls.Globals.LoggedPersonnel;

                if (mcSearchLookUpEditCostCenter.EditValue != null)
                    if (!string.IsNullOrEmpty(mcSearchLookUpEditCostCenter.EditValue.ToString()))
                        app.CostCenterId = Convert.ToInt32(mcSearchLookUpEditCostCenter.EditValue);
               
                if (app.CostCenterId == 0)
                    app.CostCenterId = null;

                //app.Provider = Provider;
                // apConfig = 
            }


            if (app.DocumentId != null)
                IsEdit = true;

            XPCollection apTrades = null;
            if (!app.IsDoNotCheckForDuplicates)
                if (AccountsPayableTrade.IsExist(app.ReferenceDoc, out apTrades, hostBranchId: (app.HostBranchId == null ? Enterprise.Controls.Globals.DefaultBranch.BranchId : (int)app.HostBranchId), session: session, providerId: app.ProviderId, customerId: app.CustomerId, contactId: app.ContactId, personnelId: app.PersonnelId, memberId: app.MemberId, branchId: app.BranchId, subsidiaryAccountId: app.SubsidiaryAccountId, clientId: app.ClientId, costCenterId: app.CostCenterId))
                {
                    if (!IsEdit)
                    {
                        if (isNotify)
                        {
                            string msg = "";
                            foreach (AccountsPayableTrade ap in apTrades)
                            {
                                string entityName = string.Empty;
                                if (app.ProviderId != null)
                                {
                                    entityName = Provider.GetByProviderId((int)app.ProviderId, session: session).ProviderName;
                                }
                                if (app.SubsidiaryAccountId != null)
                                {
                                    entityName = SubsidiaryAccount.GetBySubsidiaryAccountId((int)app.SubsidiaryAccountId, session: session).AccountName;
                                }
                                if (app.CustomerId != null)
                                {
                                    entityName = Customer.GetByCustomerId((int)app.CustomerId, session: session).CustomerName;
                                }
                                if (app.ContactId != null)
                                {
                                    entityName = Contact.GetByContactId((int)app.ContactId, session: session).ContactName;
                                }
                                if (app.PersonnelId != null)
                                {
                                    entityName = Personnel.GetByPersonnelId((int)app.PersonnelId, session: session).PersonName;
                                }
                                if (app.BranchId != null)
                                {
                                    entityName = Branch.GetByBranchId((int)app.BranchId, session: session).BranchName;
                                }
                                if (app.MemberId != null)
                                {
                                    entityName = Types.Generated.XPO.Coop.Member.GetByMemberId((int)app.MemberId, session: session).MemberName;
                                }

                                // var docNo = DocumentLog.GetByDocumentId((int)ap.DocumentId, session: session);
                                msg += "Ref: " + ap.Reference.Trim();
                                msg += ", Amount: " + string.Format("{0:n2}", ap.Amount);
                                msg += " Supplier: " + entityName.ToString().Trim();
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
                VoucherHeader voucherHeader = null;
                ctlVoucherHeader1.DocCode = Enterprise.Controls.DocumentTypeCodes.AccountsPayableDocumentCode;
                ctlVoucherHeader1.hostBranchId = app.HostBranchId == null ? Enterprise.Controls.Globals.DefaultBranch.BranchId : (int)app.HostBranchId;

                if (app.CostCenterId != null)
                    ctlVoucherHeader1.CostCenterId = app.CostCenterId;

                if (app.ProviderId > 0)
                {
                    ctlVoucherHeader1.ProviderId = app.ProviderId;

                    var entity = Provider.GetByProviderId((int)app.ProviderId);
                    ctlVoucherHeader1.VoucherHeaderName = entity.ProviderName;
                }
                if (app.CustomerId != null)
                {
                    ctlVoucherHeader1.CustomerId = app.CustomerId;

                    var entity = Customer.GetByCustomerId(Convert.ToInt32(app.CustomerId), session: session);
                    ctlVoucherHeader1.VoucherHeaderName = entity.CustomerName;
                }
                if (app.ContactId != null)
                {
                    ctlVoucherHeader1.ContactId = app.ContactId;

                    var entity = Contact.GetByContactId(Convert.ToInt32(app.ContactId), session: session);
                    ctlVoucherHeader1.VoucherHeaderName = entity.ContactName;
                }
                if (app.PersonnelId != null)
                {
                    ctlVoucherHeader1.PersonnelId = app.PersonnelId;

                    var entity = Personnel.GetByPersonnelId(Convert.ToInt32(app.PersonnelId), session: session);
                    ctlVoucherHeader1.VoucherHeaderName = entity.PersonName;
                }
                if (app.MemberId != null)
                {
                    ctlVoucherHeader1.MemberId = app.MemberId;

                    var entity = Enterprise.Types.Generated.XPO.Coop.Member.GetByMemberId(Convert.ToInt32(app.MemberId), session: session);
                    ctlVoucherHeader1.VoucherHeaderName = entity.MemberName;
                }

                if (app.BranchId != null)
                {
                    ctlVoucherHeader1.BranchId = app.BranchId;

                    var entity = Branch.GetByBranchId(Convert.ToInt32(app.BranchId), session: session);
                    ctlVoucherHeader1.VoucherHeaderName = entity.BranchName;
                }
                if (app.SubsidiaryAccountId != null)
                {
                    ctlVoucherHeader1.SubsidiaryAccountId = (int)app.SubsidiaryAccountId;

                    var entity = SubsidiaryAccount.GetBySubsidiaryAccountId(Convert.ToInt32(app.SubsidiaryAccountId), session: session);
                    ctlVoucherHeader1.VoucherHeaderName = entity.AccountName;
                }

                if (app.DepartmentId != null)
                {
                    ctlVoucherHeader1.DepartmentId = app.DepartmentId;

                    var entity = Department.GetByDepartmentId(Convert.ToInt32(app.DepartmentId), session: session);
                    ctlVoucherHeader1.VoucherHeaderName = entity.DepartmentName;
                }

                if (app.DivisionId != null)
                {
                    ctlVoucherHeader1.DivisionId = app.DivisionId;

                    var entity = Division.GetByDivisionId(Convert.ToInt32(app.DivisionId), session: session);
                    ctlVoucherHeader1.VoucherHeaderName = entity.DivisionName;
                }

                if (app.SectionId != null)
                {
                    ctlVoucherHeader1.SectionId = app.SectionId;

                    var entity = Section.GetBySectionId(Convert.ToInt32(app.SectionId), session: session);
                    ctlVoucherHeader1.VoucherHeaderName = entity.SectionName;
                }

                ctlVoucherHeader1.TransactionDate = app.TransactionDate;
                ctlVoucherHeader1.TotalAmount = app.TotalAmount + Convert.ToDouble(app.VATInputAmount);
                ctlVoucherHeader1.Tag = app.SessionUser;
                ctlVoucherHeader1.Particulars = app.Particulars;
                ctlVoucherHeader1.DocReference = app.ReferenceDoc;

                AccountsPayableTrade APTrade = null;
                AccountsPayableTradeLedger APTradeLedger = null;

                //Accounts Payable Document exists
                if (app.DocumentId != null)
                {
                    ctlVoucherHeader1.VoucherHeader = VoucherHeader.GetByDocumentId((int)app.DocumentId, session: session);

                    //Modify A/P voucher
                    if (ctlVoucherHeader1.VoucherHeader != null)
                    {
                        if (app.TotalAmount == 0)
                        {
                            if (!ctlVoucherHeader1.VoucherHeader.IsCancelled)
                            {
                                Enterprise.Controls.xfrmVoucher.CancelVoucher(ctlVoucherHeader1.VoucherHeader, "A/P amount reduced to zero");
                                ctlVoucherHeader1.VoucherHeader.Reload();
                            }

                            return ctlVoucherHeader1.VoucherHeader;
                        }
                        else
                        {
                            DocumentInfoView docLog = DocumentInfoView.GetByDocumentId((int)app.DocumentId, session: session);
                            ctlVoucherHeader1.VoucherHeader = ctlVoucherHeader1.Save(VoucherHeader.GetByDocumentId((int)app.DocumentId), "Edit " + docLog.DocNo, isValidated: true, transactionId: app.RRTransactionId, session: session);
                            APTrade = AccountsPayableTrade.GetByDocumentId((int)app.DocumentId, session: session);
                            if (APTrade == null)
                            {
                                voucherHeader = ctlVoucherHeader1.Save("A/P Trade Entry", true, app.RRTransactionId, session: session);
                                APTrade = new AccountsPayableTrade(session);
                                APTrade.DocumentId = voucherHeader.DocumentId;
                            }
                            voucherHeader = ctlVoucherHeader1.VoucherHeader;
                        }
                    }
                    //create new A/P Voucher
                    else
                    {
                        voucherHeader = ctlVoucherHeader1.Save("A/P Trade Entry", true, app.RRTransactionId, session: session, ReferenceDoc1: app.ReferenceDoc, referenceDoc2: app.ReferenceDoc2);
                        APTrade = new AccountsPayableTrade(session);
                        APTrade.DocumentId = voucherHeader.DocumentId;
                    }

                }
                //create new A/P voucher
                else
                {

                    voucherHeader = ctlVoucherHeader1.Save("A/P Trade Entry", true, app.RRTransactionId, session: session);
                    APTrade = new AccountsPayableTrade(session);
                    APTrade.DocumentId = voucherHeader.DocumentId;

                }

                //  if (apConfig != null)
                //     APTrade.AccountsPayableConfigId = apConfig.AccountsPayableConfigId;
                if (voucherHeader != null)
                {
                    APTrade.TransactionDate = voucherHeader.TransactionDate;

                    if (voucherHeader.ProviderId != null)
                        APTrade.ProviderId = voucherHeader.ProviderId;
                    if (voucherHeader.CustomerId != null)
                        APTrade.CustomerId = voucherHeader.CustomerId;
                    if (voucherHeader.PersonnelId != null)
                        APTrade.PersonnelId = voucherHeader.PersonnelId;
                    if (voucherHeader.ContactId != null)
                        APTrade.ContactId = voucherHeader.ContactId;
                    if (voucherHeader.MemberId != null)
                        APTrade.MemberId = voucherHeader.MemberId;
                    if (voucherHeader.BranchId != null)
                        APTrade.BranchId = voucherHeader.BranchId;
                    if (voucherHeader.ClientId != null)
                        APTrade.ClientId = voucherHeader.ClientId;
                    if (voucherHeader.SubsidiaryAccountId != null)
                        APTrade.SubsidiaryAccountId = voucherHeader.SubsidiaryAccountId;
                    if (voucherHeader.DepartmentId != null)
                        APTrade.DepartmentId = voucherHeader.DepartmentId;
                    if (voucherHeader.DivisionId != null)
                        APTrade.DivisionId = voucherHeader.DivisionId;
                    if (voucherHeader.SectionId != null)
                        APTrade.SectionId = voucherHeader.SectionId;


                    APTrade.IsCancelled = false;
                    APTrade.AccountsPayableConfigId = Convert.ToInt32(app.APConfig.AccountsPayableConfigId);
                    APTrade.AccountId = Convert.ToInt32(app.APConfig.DebitAccountId);

                    if (app.LiquidationAccountDetails != null)
                    {
                        if (app.LiquidationAccountDetails.APAccount != null)
                            APTrade.Amount = Convert.ToDecimal(app.LiquidationAccountDetails.APAccount.Balance);
                        else
                            APTrade.Amount = Convert.ToDecimal(app.TotalAmount) + Convert.ToDecimal(app.VATInputAmount);

                    }
                    else
                        APTrade.Amount = Convert.ToDecimal(app.TotalAmount) + Convert.ToDecimal(app.VATInputAmount);

                    APTrade.Balance = APTrade.Amount;
                    APTrade.DueDate = app.DueDate;

                    if (app.ReferenceDoc != null)
                    {
                        APTrade.Reference = app.ReferenceDoc;
                    }
                    APTrade.HostBranchId = app.HostBranchId == null ? Enterprise.Controls.Globals.DefaultBranch.BranchId : (int)app.HostBranchId;


                    APTrade.Save();
                    APTrade.Reload();


                    //if A/P document exists, get the PayablesLedger
                    if (app.DocumentId != null)
                    {
                        APTradeLedger = AccountsPayableTradeLedger.GetByDocumentId((int)app.DocumentId, session: session);

                        if (APTradeLedger == null)
                        {
                            APTradeLedger = new AccountsPayableTradeLedger(session);
                            APTradeLedger.AccountPayableId = APTrade.AccountsPayableId;
                            APTradeLedger.DocumentId = APTrade.DocumentId;
                        }
                    }
                    // create new A/P Ledger
                    else
                    {
                        APTradeLedger = new AccountsPayableTradeLedger(session);
                        APTradeLedger.AccountPayableId = APTrade.AccountsPayableId;
                        APTradeLedger.DocumentId = APTrade.DocumentId;
                    }


                    if (voucherHeader.ProviderId != null)
                        APTradeLedger.ProviderId = voucherHeader.ProviderId;
                    if (voucherHeader.CustomerId != null)
                        APTradeLedger.CustomerId = voucherHeader.CustomerId;
                    if (voucherHeader.ContactId != null)
                        APTradeLedger.ContactId = voucherHeader.ContactId;
                    if (voucherHeader.PersonnelId != null)
                        APTradeLedger.PersonnelId = voucherHeader.PersonnelId;
                    if (voucherHeader.MemberId != null)
                        APTradeLedger.MemberId = voucherHeader.MemberId;
                    if (voucherHeader.BranchId != null)
                        APTradeLedger.BranchId = voucherHeader.BranchId;
                    if (voucherHeader.SubsidiaryAccountId != null)
                        APTradeLedger.SubsidiaryAccountId = voucherHeader.SubsidiaryAccountId;
                    if (voucherHeader.ClientId != null)
                        APTradeLedger.ClientId = voucherHeader.ClientId;
                    if (voucherHeader.DepartmentId != null)
                        APTradeLedger.DepartmentId = voucherHeader.DepartmentId;
                    if (voucherHeader.DivisionId != null)
                        APTradeLedger.DivisionId = voucherHeader.DivisionId;
                    if (voucherHeader.SectionId != null)
                        APTradeLedger.SectionId = voucherHeader.SectionId;

                    APTradeLedger.TransactionDate = voucherHeader.TransactionDate;
                    APTradeLedger.AccountId = APTrade.AccountId;
                    APTradeLedger.VoucherId = voucherHeader.VoucherId;

                    if (app.LiquidationAccountDetails != null)
                    {
                        if (app.LiquidationAccountDetails.APAccount != null)
                            APTradeLedger.Credit = Convert.ToDecimal(app.LiquidationAccountDetails.APAccount.Balance);
                        else
                            APTradeLedger.Credit = Convert.ToDecimal(app.TotalAmount) + Convert.ToDecimal(app.VATInputAmount);


                    }
                    else
                        APTradeLedger.Credit = Convert.ToDecimal(app.TotalAmount) + Convert.ToDecimal(app.VATInputAmount);

                    APTradeLedger.AccountId = app.APAccountId;
                    if (app.ReferenceDoc != null)
                    {
                        int docReferenceLength = (int)McREAD.Utilities.Database.CFunctions.GetMaxColumnLength("AccountsPayableTradeLedger", "ReferenceDoc", sqlConn: Enterprise.Controls.Globals.DefaultSqlConnection) / 2;

                        APTradeLedger.ReferenceDoc = APTrade.Reference.Trim().Substring(0, Math.Min(APTrade.Reference.Trim().Length, docReferenceLength) - 1);

                        //  APTradeLedger.ReferenceDoc = APTrade.Reference.Trim();

                    }
                    if (app.Particulars != null)
                    {
                        int remarksLength = (int)McREAD.Utilities.Database.CFunctions.GetMaxColumnLength("AccountsPayableTradeLedger", "Remarks", sqlConn: Enterprise.Controls.Globals.DefaultSqlConnection) / 2;
                        if (app.Particulars.Length > 0)
                            APTradeLedger.Remarks = app.Particulars.Substring(0, Math.Min(app.Particulars.Length, remarksLength) - 1);

                    }
                    APTradeLedger.VoucherDetailId = null;
                    APTradeLedger.Save();
                    APTradeLedger.Reload();

                    //if document already exists, modify accounts affected
                    if (app.DocumentId != null)
                    {
                        bool IsDiscountPresent = false;
                        bool IsVATpresent = false;
                        var voucherDetails = VoucherDetail.GetByVoucherId(voucherHeader.VoucherId, session: session);



                        foreach (VoucherDetail vDetail in voucherDetails)
                        {
                            //if (vDetail.Debit > 0)
                            //{
                            if (app.VATInputAccountId != null)
                            {
                                if (vDetail.AccountId == (int)app.VATInputAccountId)
                                {
                                    IsVATpresent = true;
                                    vDetail.VoucherId = voucherHeader.VoucherId;
                                    vDetail.TransactionDate = voucherHeader.TransactionDate;
                                    vDetail.IsCancelled = false;
                                    vDetail.Debit = Convert.ToDecimal(app.VATInputAmount);
                                    vDetail.Credit = 0;
                                    // vDetail.AccountId = app.APConfig.DebitAccountId;
                                    if (app.AP_Remarks != null)
                                        vDetail.Remarks = app.AP_Remarks;
                                    vDetail.Save();
                                    vDetail.Reload();
                                }
                            }

                            if (vDetail.AccountId == app.APConfig.DebitAccountId)
                            {
                                vDetail.VoucherId = voucherHeader.VoucherId;
                                vDetail.TransactionDate = voucherHeader.TransactionDate;
                                vDetail.IsCancelled = false;
                                vDetail.Debit = Convert.ToDecimal(app.TotalAmount);
                                vDetail.Credit = 0;
                                vDetail.AccountId = app.APConfig.DebitAccountId;
                                if (app.AP_Remarks != null)
                                    vDetail.Remarks = app.AP_Remarks;
                                vDetail.Save();
                                vDetail.Reload();
                                continue;
                            }
                            // }
                            // if (vDetail.Credit > 0)
                            //{
                            if (vDetail.AccountId == app.DiscountAccountId)
                            {
                                IsDiscountPresent = true;
                                app.TotalAmount -= Convert.ToDouble(app.Discount);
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
                                if (voucherHeader.SubsidiaryAccountId != null)
                                    vDetail.SubsidiaryAccountId = voucherHeader.SubsidiaryAccountId;
                                if (voucherHeader.ClientId != null)
                                    vDetail.ClientId = voucherHeader.ClientId;
                                vDetail.Credit = Convert.ToDecimal(app.Discount);

                                // vDetail.AccountId = app.APConfig.CreditAccountId;
                                // vDetail.AccountsPayableConfigId = app.APConfig.AccountsPayableConfigId;
                                // vDetail.AccountsPayableId = APTrade.AccountsPayableId;

                                vDetail.Save();

                                vDetail.Reload();

                                Enterprise.Controls.xctlAccountDetails.UpdateOtherLedgers(ref voucherHeader, vDetail, app.ReferenceDoc, app.Particulars, session: session);
                                continue;
                            }

                            //A/P account
                            if (vDetail.AccountId == app.APConfig.CreditAccountId)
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
                                if (voucherHeader.ClientId != null)
                                    vDetail.ClientId = voucherHeader.ClientId;
                                if (voucherHeader.SubsidiaryAccountId != null)
                                    vDetail.SubsidiaryAccountId = voucherHeader.SubsidiaryAccountId;


                                decimal creditAmount = 0;
                                if (app.LiquidationAccountDetails != null)
                                {
                                    if (app.LiquidationAccountDetails.APAccount != null)
                                    {
                                        if (app.LiquidationAccountDetails.APAccount.Balance > 0)
                                        {
                                            if ((Convert.ToDecimal(app.TotalAmount) + Convert.ToDecimal(app.VATInputAmount) > app.LiquidationAccountDetails.ToBeLiquidatedAmount))
                                                creditAmount = Convert.ToDecimal(app.TotalAmount) + Convert.ToDecimal(app.VATInputAmount) - app.LiquidationAccountDetails.ToBeLiquidatedAmount;
                                            else
                                                creditAmount = Convert.ToDecimal(app.TotalAmount) + Convert.ToDecimal(app.VATInputAmount);
                                        }
                                    }
                                }
                                else
                                    creditAmount = Convert.ToDecimal(app.TotalAmount) + Convert.ToDecimal(app.VATInputAmount);

                                vDetail.Credit = creditAmount;
                                // }
                                // vDetail.AccountId = app.APConfig.CreditAccountId;
                                vDetail.AccountsPayableConfigId = app.APConfig.AccountsPayableConfigId;
                                vDetail.AccountsPayableId = APTrade.AccountsPayableId;
                                if (app.AP_Remarks != null)
                                    vDetail.Remarks = app.AP_Remarks;
                                vDetail.Save();

                                vDetail.Reload();

                                Enterprise.Controls.xctlAccountDetails.UpdateOtherLedgers(ref voucherHeader, vDetail, app.ReferenceDoc, app.Particulars, session: session);
                                continue;
                            }

                            if (app.LiquidationAccountDetails != null)
                            {
                                if (app.LiquidationAccountDetails.AccountToBeLiquidated != null)
                                    if (vDetail.AccountId == app.LiquidationAccountDetails.AccountToBeLiquidated.AccountId)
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
                                        if (voucherHeader.ClientId != null)
                                            vDetail.ClientId = voucherHeader.ClientId;
                                        if (voucherHeader.SubsidiaryAccountId != null)
                                            vDetail.SubsidiaryAccountId = voucherHeader.SubsidiaryAccountId;

                                        vDetail.Credit = app.LiquidationAccountDetails.ToBeLiquidatedAmount;
                                       // vDetail.Credit = Convert.ToDecimal(app.TotalAmount) + Convert.ToDecimal(app.VATInputAmount);
                                        // vDetail.AccountId = app.APConfig.CreditAccountId;
                                        //vDetail.AccountsPayableConfigId = app.APConfig.AccountsPayableConfigId;
                                        //vDetail.AccountsPayableId = APTrade.AccountsPayableId;
                                        if (app.AP_Remarks != null)
                                            vDetail.Remarks = app.AP_Remarks;
                                        vDetail.Save();

                                        vDetail.Reload();

                                        Enterprise.Controls.xctlAccountDetails.UpdateOtherLedgers(ref voucherHeader, vDetail, app.ReferenceDoc, app.Particulars, session: session);

                                        APTrade = APTrade.UpdateLiquidationVoucherDetailIds(vDetail.VoucherDetailId);
                                        APTradeLedger.VoucherDetailId = vDetail.VoucherDetailId;
                                        APTradeLedger.Save();
                                        APTradeLedger.Reload();
                                        continue;
                                    }
               
                                if (vDetail.AccountId == app.APConfig.CreditAccountId)
                                {

                                }
                            
                            }

                        }

                        //foreach (VoucherDetail vDetail in voucherDetails)
                        //    if (vDetail.AccountId == Globals.CompanyAccountSetup.VAT_InputId && app.VATInputAmount == 0)
                        //    {
                        //        vDetail.Delete();
                        //        vDetail.Session.PurgeDeletedObjects();
                        //    }

                        if (!IsVATpresent && app.VATInputAmount > 0)
                        {
                            var voucherDetail = new VoucherDetail();
                            voucherDetail.VoucherId = voucherHeader.VoucherId;
                            voucherDetail.AccountId = (int)app.VATInputAccountId;
                            voucherDetail.Debit = Convert.ToDecimal(app.VATInputAmount);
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
                            if (app.VAT_InputRemarks != null)
                                voucherDetail.Remarks = app.VAT_InputRemarks;
                            voucherDetail.Save();
                            voucherDetail.Reload();
                           
                        }


                        if (!IsDiscountPresent && app.Discount > 0)
                        {
                            var voucherDetail = new VoucherDetail();
                            voucherDetail.VoucherId = voucherHeader.VoucherId;
                            voucherDetail.AccountId = (int)app.DiscountAccountId;
                            voucherDetail.Credit = Convert.ToDecimal(app.Discount);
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
                            //if (app.VAT_InputRemarks != null)
                            //    voucherDetail.Remarks = app.VAT_InputRemarks;
                            voucherDetail.Save();
                            voucherDetail.Reload();
                           
                        }
                    }
                    //if new A/P document, create the account details
                    else
                    {
                        var voucherDetail = new VoucherDetail();
                        voucherDetail.VoucherId = voucherHeader.VoucherId;
                        voucherDetail.AccountId = app.APConfig.DebitAccountId;
                        voucherDetail.Debit = Convert.ToDecimal(app.TotalAmount);
                        //voucherDetail.ProviderId = APTrade.ProviderId;
                        voucherDetail.TransactionDate = voucherHeader.TransactionDate;
                        voucherDetail.Save();
                        voucherDetail.Reload();

                        //if there is VAT
                        if (app.VATInputAmount > 0)
                        {
                            voucherDetail = new VoucherDetail();
                            voucherDetail.VoucherId = voucherHeader.VoucherId;
                            voucherDetail.AccountId = (int)app.VATInputAccountId;
                            voucherDetail.Debit = Convert.ToDecimal(app.VATInputAmount);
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

                            if (app.VAT_InputRemarks != null)
                                voucherDetail.Remarks = app.VAT_InputRemarks;
                            voucherDetail.Save();
                            voucherDetail.Reload();
                        }
                    
                        voucherDetail = null;

                        //if there is discount
                        if (app.Discount > 0)
                        {
                            app.TotalAmount -= Convert.ToDouble(app.Discount);
                            voucherDetail = new VoucherDetail();
                            voucherDetail.VoucherId = voucherHeader.VoucherId;
                            voucherDetail.AccountId = (int)app.DiscountAccountId;
                            voucherDetail.Credit = Convert.ToDecimal(app.Discount);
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
                            if (voucherHeader.ClientId != null)
                                voucherDetail.ClientId = voucherHeader.ClientId;
                            if (voucherHeader.BranchId != null)
                                voucherDetail.BranchId = voucherHeader.BranchId;
                            if (voucherHeader.SubsidiaryAccountId != null)
                                voucherDetail.SubsidiaryAccountId = voucherHeader.SubsidiaryAccountId;
                            voucherDetail.TransactionDate = voucherHeader.TransactionDate;


                            if (app.AP_Remarks != null)
                                voucherDetail.Remarks = app.AP_Remarks;

                            voucherDetail.Save();
                            voucherDetail.Reload();
                        }

                        //if normal A/P
                        if (app.LiquidationAccountDetails == null)
                        {
                            //create the A/P account
                            voucherDetail = new VoucherDetail();
                            voucherDetail.VoucherId = voucherHeader.VoucherId;
                            voucherDetail.AccountId = app.APConfig.CreditAccountId;
                            voucherDetail.Credit = Convert.ToDecimal(app.TotalAmount) + app.VATInputAmount;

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
                            if (voucherHeader.ClientId != null)
                                voucherDetail.ClientId = voucherHeader.ClientId;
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
                            voucherDetail.AccountsPayableId = APTrade.AccountsPayableId;
                            voucherDetail.AccountsPayableConfigId = app.APConfig.AccountsPayableConfigId;

                            if (app.AP_Remarks != null)
                                voucherDetail.Remarks = app.AP_Remarks;

                            voucherDetail.Save();
                            voucherDetail.Reload();

                            if (voucherHeader.ProviderId != null)
                                Enterprise.Controls.xctlAccountDetails.UpdateProviderLedger(ref voucherHeader, voucherDetail, app.ReferenceDoc, app.Particulars, session: session);
                            if (voucherHeader.CustomerId != null)
                                Enterprise.Controls.xctlAccountDetails.UpdateCustomerLedger(ref voucherHeader, voucherDetail, app.ReferenceDoc, app.Particulars, session: session);
                            if (voucherHeader.ContactId != null)
                                Enterprise.Controls.xctlAccountDetails.UpdateContactLedger(ref voucherHeader, voucherDetail, app.ReferenceDoc, app.Particulars, session: session);
                            if (voucherHeader.PersonnelId != null)
                                Enterprise.Controls.xctlAccountDetails.UpdatePersonnelLedger(ref voucherHeader, voucherDetail, app.ReferenceDoc, app.Particulars, session: session);
                            if (voucherHeader.MemberId != null)
                                Enterprise.Controls.xctlAccountDetails.UpdateMemberLedger(ref voucherHeader, voucherDetail, app.ReferenceDoc, app.Particulars, session: session);
                            if (voucherHeader.BranchId != null)
                                Enterprise.Controls.xctlAccountDetails.UpdateBranchLedger(ref voucherHeader, voucherDetail, app.ReferenceDoc, app.Particulars, session: session);
                            if (voucherHeader.SubsidiaryAccountId != null)
                                Enterprise.Controls.xctlAccountDetails.UpdateSubsidiaryAccountLedger(ref voucherHeader, voucherDetail, app.ReferenceDoc, app.Particulars, session: session);
                            if (voucherHeader.ClientId != null)
                                Enterprise.Controls.xctlAccountDetails.UpdateClientLedger(ref voucherHeader, voucherDetail, app.ReferenceDoc, app.Particulars, session: session);
                            if (voucherHeader.DepartmentId != null)
                                Enterprise.Controls.xctlAccountDetails.UpdateDepartmentLedger(ref voucherHeader, voucherDetail, app.ReferenceDoc, app.Particulars, session: session);
                            if (voucherHeader.DivisionId != null)
                                Enterprise.Controls.xctlAccountDetails.UpdateDivisionLedger(ref voucherHeader, voucherDetail, app.ReferenceDoc, app.Particulars, session: session);
                            if (voucherHeader.SectionId != null)
                                Enterprise.Controls.xctlAccountDetails.UpdateSectionLedger(ref voucherHeader, voucherDetail, app.ReferenceDoc, app.Particulars, session: session);

                        }

                        //if there is liquidation or adjustment
                        else
                        {
                            //create the liquidation account
                            #region "liquidation side"
                            if (app.LiquidationAccountDetails.AccountToBeLiquidated != null)
                            {
                                liquidationVoucherId = voucherHeader.VoucherId;

                                voucherDetail = new VoucherDetail();
                                voucherDetail.VoucherId = voucherHeader.VoucherId;
                                voucherDetail.AccountId = app.LiquidationAccountDetails.AccountToBeLiquidated.AccountId;
                                voucherDetail.Credit = Convert.ToDecimal(app.LiquidationAccountDetails.ToBeLiquidatedAmount);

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
                                if (voucherHeader.ClientId != null)
                                    voucherDetail.ClientId = voucherHeader.ClientId;
                                if (voucherHeader.BranchId != null)
                                    voucherDetail.BranchId = voucherHeader.BranchId;

                                if (voucherHeader.SubsidiaryAccountId != null)
                                    voucherDetail.SubsidiaryAccountId = voucherHeader.SubsidiaryAccountId;

                                voucherDetail.TransactionDate = voucherHeader.TransactionDate;

                                voucherDetail.AccountsReceivableId = app.LiquidationAccountDetails.AccountToBeLiquidated.AccountsReceivableId;

                                voucherDetail.AccountsReceivableConfigId = app.LiquidationAccountDetails.AccountToBeLiquidated.AccountsReceivableConfigId;

                                voucherDetail.Remarks = app.LiquidationAccountDetails.LiquidationRemarks;

                                voucherDetail.Save();
                                voucherDetail.Reload();

                                if (voucherHeader.ProviderId != null)
                                    Enterprise.Controls.xctlAccountDetails.UpdateProviderLedger(ref voucherHeader, voucherDetail, app.ReferenceDoc, app.Particulars, session: session);
                                if (voucherHeader.CustomerId != null)
                                    Enterprise.Controls.xctlAccountDetails.UpdateCustomerLedger(ref voucherHeader, voucherDetail, app.ReferenceDoc, app.Particulars, session: session);
                                if (voucherHeader.ContactId != null)
                                    Enterprise.Controls.xctlAccountDetails.UpdateContactLedger(ref voucherHeader, voucherDetail, app.ReferenceDoc, app.Particulars, session: session);
                                if (voucherHeader.PersonnelId != null)
                                    Enterprise.Controls.xctlAccountDetails.UpdatePersonnelLedger(ref voucherHeader, voucherDetail, app.ReferenceDoc, app.Particulars, session: session);
                                if (voucherHeader.MemberId != null)
                                    Enterprise.Controls.xctlAccountDetails.UpdateMemberLedger(ref voucherHeader, voucherDetail, app.ReferenceDoc, app.Particulars, session: session);
                                if (voucherHeader.BranchId != null)
                                    Enterprise.Controls.xctlAccountDetails.UpdateBranchLedger(ref voucherHeader, voucherDetail, app.ReferenceDoc, app.Particulars, session: session);
                                if (voucherHeader.SubsidiaryAccountId != null)
                                    Enterprise.Controls.xctlAccountDetails.UpdateSubsidiaryAccountLedger(ref voucherHeader, voucherDetail, app.ReferenceDoc, app.Particulars, session: session);
                                if (voucherHeader.ClientId != null)
                                    Enterprise.Controls.xctlAccountDetails.UpdateClientLedger(ref voucherHeader, voucherDetail, app.ReferenceDoc, app.Particulars, session: session);

                                //Save JVLiquadation
                                var jvLiquidation = new JV_Liquidation(session);
                                jvLiquidation.ReferenceDocumentId = app.ReferenceDocumentId; //PO that contains the voucher number of supplier advance
                                jvLiquidation.ReferenceServiceDocumentId = app.ServiceDocumentId;
                                jvLiquidation.Mother_VoucherId = app.LiquidationAccountDetails.AccountToBeLiquidated.VoucherId;
                                jvLiquidation.Liquidation_VoucherId = voucherHeader.VoucherId; //liquidation voucher

                                //  if (currentLiquidation != null)
                                //      jvLiquidation.ReferenceServiceDetailIds = currentLiquidation.StockReceiptDetailIds;

                                jvLiquidation.Save();
                                jvLiquidation.Reload();
                            }

                            #endregion "liquidation side"

                            //create the A/P account with unpaid balance
                            if (app.LiquidationAccountDetails.APAccount != null)
                                if (app.LiquidationAccountDetails.APAccount.Balance > 0)
                                {
                                    #region "A/P for Advances  to Supplier Payable Balance"

                                    voucherDetail = new VoucherDetail();

                                    voucherDetail.VoucherId = voucherHeader.VoucherId;
                                    voucherDetail.AccountId = app.APConfig.CreditAccountId;

                                    voucherDetail.Credit = Convert.ToDecimal(app.LiquidationAccountDetails.APAccount.Balance);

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
                                    if (voucherHeader.ClientId != null)
                                        voucherDetail.ClientId = voucherHeader.ClientId;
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
                                    voucherDetail.AccountsPayableId = APTrade.AccountsPayableId;
                                    voucherDetail.AccountsPayableConfigId = APTrade.AccountsPayableConfigId;

                                    if (app.AP_Remarks != null)
                                        voucherDetail.Remarks = app.AP_Remarks;

                                    voucherDetail.Save();
                                    voucherDetail.Reload();

                                    if (voucherHeader.ProviderId != null)
                                        Enterprise.Controls.xctlAccountDetails.UpdateProviderLedger(ref voucherHeader, voucherDetail, app.ReferenceDoc, app.Particulars, session: session);
                                    if (voucherHeader.CustomerId != null)
                                        Enterprise.Controls.xctlAccountDetails.UpdateCustomerLedger(ref voucherHeader, voucherDetail, app.ReferenceDoc, app.Particulars, session: session);
                                    if (voucherHeader.ContactId != null)
                                        Enterprise.Controls.xctlAccountDetails.UpdateContactLedger(ref voucherHeader, voucherDetail, app.ReferenceDoc, app.Particulars, session: session);
                                    if (voucherHeader.PersonnelId != null)
                                        Enterprise.Controls.xctlAccountDetails.UpdatePersonnelLedger(ref voucherHeader, voucherDetail, app.ReferenceDoc, app.Particulars, session: session);
                                    if (voucherHeader.MemberId != null)
                                        Enterprise.Controls.xctlAccountDetails.UpdateMemberLedger(ref voucherHeader, voucherDetail, app.ReferenceDoc, app.Particulars, session: session);
                                    if (voucherHeader.BranchId != null)
                                        Enterprise.Controls.xctlAccountDetails.UpdateBranchLedger(ref voucherHeader, voucherDetail, app.ReferenceDoc, app.Particulars, session: session);
                                    if (voucherHeader.SubsidiaryAccountId != null)
                                        Enterprise.Controls.xctlAccountDetails.UpdateSubsidiaryAccountLedger(ref voucherHeader, voucherDetail, app.ReferenceDoc, app.Particulars, session: session);
                                    if (voucherHeader.ClientId != null)
                                        Enterprise.Controls.xctlAccountDetails.UpdateClientLedger(ref voucherHeader, voucherDetail, app.ReferenceDoc, app.Particulars, session: session);
                                    if (voucherHeader.DepartmentId != null)
                                        Enterprise.Controls.xctlAccountDetails.UpdateDepartmentLedger(ref voucherHeader, voucherDetail, app.ReferenceDoc, app.Particulars, session: session);
                                    if (voucherHeader.DivisionId != null)
                                        Enterprise.Controls.xctlAccountDetails.UpdateDivisionLedger(ref voucherHeader, voucherDetail, app.ReferenceDoc, app.Particulars, session: session);
                                    if (voucherHeader.SectionId != null)
                                        Enterprise.Controls.xctlAccountDetails.UpdateSectionLedger(ref voucherHeader, voucherDetail, app.ReferenceDoc, app.Particulars, session: session);

                                    #endregion "A/P for Advances  to Supplier Payable Balance"

                                }
                                //create the A/P account     with total amount + VAT input amount                      
                                else
                                {

                                    //create the A/P account
                                    #region "New A/P"
                                    voucherDetail = new VoucherDetail();

                                    voucherDetail.VoucherId = voucherHeader.VoucherId;
                                    voucherDetail.AccountId = app.APConfig.CreditAccountId;
                                    voucherDetail.Credit = Convert.ToDecimal(app.TotalAmount) + app.VATInputAmount;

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
                                    if (voucherHeader.ClientId != null)
                                        voucherDetail.ClientId = voucherHeader.ClientId;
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
                                    voucherDetail.AccountsPayableId = APTrade.AccountsPayableId;
                                    voucherDetail.AccountsPayableConfigId = app.APConfig.AccountsPayableConfigId;

                                    if (app.AP_Remarks != null)
                                        voucherDetail.Remarks = app.AP_Remarks;

                                    voucherDetail.Save();
                                    voucherDetail.Reload();

                                    if (voucherHeader.ProviderId != null)
                                        Enterprise.Controls.xctlAccountDetails.UpdateProviderLedger(ref voucherHeader, voucherDetail, app.ReferenceDoc, app.Particulars, session: session);
                                    if (voucherHeader.CustomerId != null)
                                        Enterprise.Controls.xctlAccountDetails.UpdateCustomerLedger(ref voucherHeader, voucherDetail, app.ReferenceDoc, app.Particulars, session: session);
                                    if (voucherHeader.ContactId != null)
                                        Enterprise.Controls.xctlAccountDetails.UpdateContactLedger(ref voucherHeader, voucherDetail, app.ReferenceDoc, app.Particulars, session: session);
                                    if (voucherHeader.PersonnelId != null)
                                        Enterprise.Controls.xctlAccountDetails.UpdatePersonnelLedger(ref voucherHeader, voucherDetail, app.ReferenceDoc, app.Particulars, session: session);
                                    if (voucherHeader.MemberId != null)
                                        Enterprise.Controls.xctlAccountDetails.UpdateMemberLedger(ref voucherHeader, voucherDetail, app.ReferenceDoc, app.Particulars, session: session);
                                    if (voucherHeader.BranchId != null)
                                        Enterprise.Controls.xctlAccountDetails.UpdateBranchLedger(ref voucherHeader, voucherDetail, app.ReferenceDoc, app.Particulars, session: session);
                                    if (voucherHeader.SubsidiaryAccountId != null)
                                        Enterprise.Controls.xctlAccountDetails.UpdateSubsidiaryAccountLedger(ref voucherHeader, voucherDetail, app.ReferenceDoc, app.Particulars, session: session);
                                    if (voucherHeader.ClientId != null)
                                        Enterprise.Controls.xctlAccountDetails.UpdateClientLedger(ref voucherHeader, voucherDetail, app.ReferenceDoc, app.Particulars, session: session);
                                    if (voucherHeader.DepartmentId != null)
                                        Enterprise.Controls.xctlAccountDetails.UpdateDepartmentLedger(ref voucherHeader, voucherDetail, app.ReferenceDoc, app.Particulars, session: session);
                                    if (voucherHeader.DivisionId != null)
                                        Enterprise.Controls.xctlAccountDetails.UpdateDivisionLedger(ref voucherHeader, voucherDetail, app.ReferenceDoc, app.Particulars, session: session);
                                    if (voucherHeader.SectionId != null)
                                        Enterprise.Controls.xctlAccountDetails.UpdateSectionLedger(ref voucherHeader, voucherDetail, app.ReferenceDoc, app.Particulars, session: session);

                                    #endregion
                                }


                            //Create Closing Account for Unpaid Supplier Cash Advance
                            #region "Close Unpaid Account"
                            if (app.LiquidationAccountDetails.APAccount != null)
                            {
                                var voucher = new McREAD.GlobalClasses.cVoucher();

                                voucher.DocCode = Enterprise.Controls.DocumentTypeCodes.GeneralJournalDocumentCode;

                                voucher.HostBranchId = (int)VoucherHeader.GetByDocumentId(app.LiquidationAccountDetails.APAccount.DocumentId, session: session).HostBranchId;

                                voucher.ReferenceDocumentId = app.ReferenceDocumentId;
                                voucher.ServiceDocumentId = app.ServiceDocumentId;
                                voucher.VoucherIdToBeLiquidated = app.LiquidationAccountDetails.AccountToBeLiquidated.VoucherId;
                                voucher.VoucherDetailIdToBeLiquidated = app.LiquidationAccountDetails.AccountToBeLiquidated.VoucherDetailId;

                                DocumentInfoView refDocInfo = null;
                                DocumentInfoView serviceDocInfo = null;

                                DocumentInfoView apDocInfo = null;
                                DocumentInfoView arDocInfo = null;
                                VoucherHeader arVoucher = null;

                                apDocInfo = DocumentInfoView.GetByDocumentId(app.LiquidationAccountDetails.APAccount.DocumentId, session: session);

                                arVoucher = VoucherHeader.GetByVoucherId(app.LiquidationAccountDetails.AccountToBeLiquidated.VoucherId, session: session);

                                arDocInfo = DocumentInfoView.GetByDocumentId(arVoucher.DocumentId, session: session);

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
                                voucher.TotalAmount = app.TotalAmount + Convert.ToDouble(app.VATInputAmount);
                                // voucher.Tag = app.SessionUser;
                                voucher.Particulars = $"To clear account for {apDocInfo.DocNo} Reference Doc:{refDocInfo.DocNo} {(serviceDocInfo != null ? $"Service Doc:{serviceDocInfo.DocNo}" : string.Empty)}";

                                voucher.DocReference = app.ReferenceDoc;

                                voucher.IsValidate = true;

                                voucher.Detail = new List<McREAD.GlobalClasses.cVoucherDetail>();

                                McREAD.GlobalClasses.cVoucherDetail debitDtl = new McREAD.GlobalClasses.cVoucherDetail();

                                debitDtl.AccountId = app.LiquidationAccountDetails.APConfig.CreditAccountId;
                                debitDtl.Debit = Convert.ToDecimal(app.LiquidationAccountDetails.APAccount.Balance);

                                debitDtl.Remarks = $"{apDocInfo.DocNo} - {apDocInfo.TransactionDate}";


                                if (voucherHeader.ProviderId != null)
                                    debitDtl.ProviderId = voucherHeader.ProviderId;
                                if (voucherHeader.CustomerId != null)
                                    debitDtl.CustomerId = voucherHeader.CustomerId;
                                if (voucherHeader.ContactId != null)
                                    debitDtl.ContactId = voucherHeader.ContactId;
                                if (voucherHeader.PersonnelId != null)
                                    debitDtl.PersonnelId = voucherHeader.PersonnelId;
                                if (voucherHeader.MemberId != null)
                                    debitDtl.MemberId = voucherHeader.MemberId;
                                if (voucherHeader.ClientId != null)
                                    debitDtl.ClientId = voucherHeader.ClientId;
                                if (voucherHeader.BranchId != null)
                                    debitDtl.BranchId = voucherHeader.BranchId;
                                if (voucherHeader.SubsidiaryAccountId != null)
                                    debitDtl.SubsidiaryAccountId = voucherHeader.SubsidiaryAccountId;
                                if (voucherHeader.DepartmentId != null)
                                    debitDtl.DepartmentId = voucherHeader.DepartmentId;
                                if (voucherHeader.DivisionId != null)
                                    debitDtl.DivisionId = voucherHeader.DivisionId;
                                if (voucherHeader.SectionId != null)
                                    debitDtl.SectionId = voucherHeader.SectionId;



                                debitDtl.TransactionDate = voucherHeader.TransactionDate;
                                debitDtl.AccountsPayableId = app.LiquidationAccountDetails.APAccount.AccountsPayableId;
                                debitDtl.AccountsPayableConfigId = app.LiquidationAccountDetails.APAccount.AccountsPayableConfigId;

                                if (app.AP_Remarks != null)
                                    debitDtl.Remarks = app.AP_Remarks;

                                voucher.Detail.Add(debitDtl);


                                //create credit side
                                McREAD.GlobalClasses.cVoucherDetail creditDtl = new McREAD.GlobalClasses.cVoucherDetail();

                                creditDtl.AccountId = app.LiquidationAccountDetails.APConfig.DebitAccountId;
                                creditDtl.Credit = Convert.ToDecimal(app.LiquidationAccountDetails.APAccount.Balance);
                                debitDtl.Remarks = $"{arDocInfo.DocNo} - {arDocInfo.TransactionDate} - {(refDocInfo != null ? $" - {refDocInfo.DocNo}" : string.Empty)}";


                                if (voucherHeader.ProviderId != null)
                                    creditDtl.ProviderId = voucherHeader.ProviderId;
                                if (voucherHeader.CustomerId != null)
                                    creditDtl.CustomerId = voucherHeader.CustomerId;
                                if (voucherHeader.ContactId != null)
                                    creditDtl.ContactId = voucherHeader.ContactId;
                                if (voucherHeader.PersonnelId != null)
                                    creditDtl.PersonnelId = voucherHeader.PersonnelId;
                                if (voucherHeader.MemberId != null)
                                    creditDtl.MemberId = voucherHeader.MemberId;
                                if (voucherHeader.ClientId != null)
                                    creditDtl.ClientId = voucherHeader.ClientId;
                                if (voucherHeader.BranchId != null)
                                    creditDtl.BranchId = voucherHeader.BranchId;
                                if (voucherHeader.SubsidiaryAccountId != null)
                                    creditDtl.SubsidiaryAccountId = voucherHeader.SubsidiaryAccountId;
                                if (voucherHeader.DepartmentId != null)
                                    creditDtl.DepartmentId = voucherHeader.DepartmentId;
                                if (voucherHeader.DivisionId != null)
                                    creditDtl.DivisionId = voucherHeader.DivisionId;
                                if (voucherHeader.SectionId != null)
                                    creditDtl.SectionId = voucherHeader.SectionId;



                                creditDtl.TransactionDate = voucherHeader.TransactionDate;
                                creditDtl.AccountsReceivableId = app.LiquidationAccountDetails.AccountToBeLiquidated.AccountsReceivableId;
                                creditDtl.AccountsReceivableConfigId = app.LiquidationAccountDetails.AccountToBeLiquidated.AccountsReceivableConfigId;

                                if (app.AP_Remarks != null)
                                    creditDtl.Remarks = app.AP_Remarks;

                                voucher.Detail.Add(creditDtl);

                                Globals.GenerateVoucher(voucher, session: session);
                            }
                            #endregion "Close Unpaid Account"

                        }
                    }
                }

                return ctlVoucherHeader1.VoucherHeader;
            }

            //}
            //catch (Exception err)
            //{
            //    Enterprise.Controls.Globals.LogError(err);
            //    MessageBox.Show(err.Message);
            //}

            return null;
        }


        public VoucherHeader SaveAPTradeEntry(out int? liquidationVoucherId, APParameter app = null, bool isNotify = true, bool IsEdit = false, Session session = null)
        {
            if (session == null)
                session = new Session();

            liquidationVoucherId = null;

            if (app == null)
            {
                app = new APParameter();
                if (lookUpEditProvider.EditValue != null)
                    app.ProviderId = Convert.ToInt32(lookUpEditProvider.EditValue);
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

                if (this.SubsidiaryAccount != null)
                    app.SubsidiaryAccountId = this.SubsidiaryAccount.SubsidiaryAccountId;
                if (this.Client != null)
                    app.ClientId = this.Client.ClientId;
                if (this.Department != null)
                    app.DepartmentId = this.Department.DepartmentId;
                if (this.Division != null)
                    app.DivisionId = this.Division.DivisionId;
                if (this.Section != null)
                    app.SectionId = this.Section.SectionId;

                app.TransactionDate = Convert.ToDateTime(dateEditTransactionDate.EditValue);
                app.TotalAmount = Convert.ToDouble(textEditAmount.EditValue);
                if (app.Particulars != null)
                    if (!app.Particulars.Contains(textEditParticulars.Text.Trim()))
                        app.Particulars = textEditParticulars.Text;

                app.DueDate = Convert.ToDateTime(dateEditDueDate.EditValue);

                if (textEditReferenceDoc.EditValue != null)
                    app.ReferenceDoc = textEditReferenceDoc.EditValue.ToString();

                app.APAccountId = Convert.ToInt32(lookUpEditAPAccountId.EditValue);
                app.APConfig = apConfig;
                app.SessionUser = Enterprise.Controls.Globals.LoggedPersonnel;

                if (mcSearchLookUpEditCostCenter.EditValue != null)
                    if (!string.IsNullOrEmpty(mcSearchLookUpEditCostCenter.EditValue.ToString()))
                        app.CostCenterId = Convert.ToInt32(mcSearchLookUpEditCostCenter.EditValue);

                if (app.CostCenterId == 0)
                    app.CostCenterId = null;

                //app.Provider = Provider;
                // apConfig = 
            }

            VoucherHeader voucherHeader = null;

            var voucher = new McREAD.GlobalClasses.cVoucher();

            voucher.DocCode = Enterprise.Controls.DocumentTypeCodes.AccountsPayableDocumentCode;
            voucher.HostBranchId= app.HostBranchId == null ? Enterprise.Controls.Globals.DefaultBranch.BranchId : (int)app.HostBranchId;
            if (app.DocumentId != null)
            {
                IsEdit = true;
                voucherHeader = VoucherHeader.GetByDocumentId((int)app.DocumentId, session: session);
                voucher = XpoMapper<VoucherHeader, McREAD.GlobalClasses.cVoucher>.Map(source: voucherHeader);
                //voucher.HostBranchId = Convert.ToInt32(voucherHeader.HostBranchId);
                //voucher.VoucherId = voucherHeader.VoucherId;
            }

            XPCollection apTrades = null;

            if (!app.IsDoNotCheckForDuplicates)
                if (AccountsPayableTrade.IsExist(app.ReferenceDoc, out apTrades, hostBranchId: (app.HostBranchId == null ? Enterprise.Controls.Globals.DefaultBranch.BranchId : (int)app.HostBranchId), session: session, providerId: app.ProviderId, customerId: app.CustomerId, contactId: app.ContactId, personnelId: app.PersonnelId, memberId: app.MemberId, branchId: app.BranchId, subsidiaryAccountId: app.SubsidiaryAccountId, clientId: app.ClientId, costCenterId: app.CostCenterId))
                {
                    if (!IsEdit)
                    {
                        if (isNotify)
                        {
                            string msg = "";
                            foreach (AccountsPayableTrade ap in apTrades)
                            {
                                string entityName = string.Empty;
                                if (app.ProviderId != null)
                                {
                                    entityName = Provider.GetByProviderId((int)app.ProviderId, session: session).ProviderName;
                                }
                                if (app.SubsidiaryAccountId != null)
                                {
                                    entityName = SubsidiaryAccount.GetBySubsidiaryAccountId((int)app.SubsidiaryAccountId, session: session).AccountName;
                                }
                                if (app.CustomerId != null)
                                {
                                    entityName = Customer.GetByCustomerId((int)app.CustomerId, session: session).CustomerName;
                                }
                                if (app.ContactId != null)
                                {
                                    entityName = Contact.GetByContactId((int)app.ContactId, session: session).ContactName;
                                }
                                if (app.PersonnelId != null)
                                {
                                    entityName = Personnel.GetByPersonnelId((int)app.PersonnelId, session: session).PersonName;
                                }
                                if (app.BranchId != null)
                                {
                                    entityName = Branch.GetByBranchId((int)app.BranchId, session: session).BranchName;
                                }
                                if (app.MemberId != null)
                                {
                                    entityName = Types.Generated.XPO.Coop.Member.GetByMemberId((int)app.MemberId, session: session).MemberName;
                                }

                                // var docNo = DocumentLog.GetByDocumentId((int)ap.DocumentId, session: session);
                                msg += "Ref: " + ap.Reference.Trim();
                                msg += ", Amount: " + string.Format("{0:n2}", ap.Amount);
                                msg += " Supplier: " + entityName.ToString().Trim();
                                msg += " TransDate: " + ap.TransactionDate.ToShortDateString() + "\n";
                            }

                            // System.Windows.Forms.MessageBox.Show("Duplicate entry exist. Saving ABORTED", "Duplicate Detected", System.Windows.Forms.MessageBoxButtons.OK);
                            var dialogResult = System.Windows.Forms.MessageBox.Show(msg + "\n ABORT transaction?", "Duplicate Detected", System.Windows.Forms.MessageBoxButtons.YesNo);
                            if (dialogResult == System.Windows.Forms.DialogResult.Yes)
                                return null;

                        }
                    }
                }


            /*
            
            #region "Voucher Header Setup"            
            {
                
                xctlVoucherHeader ctlVoucherHeader1 = new xctlVoucherHeader();
                //VoucherHeader voucherHeader = null;
                ctlVoucherHeader1.DocCode = Enterprise.Controls.DocumentTypeCodes.AccountsPayableDocumentCode;
                ctlVoucherHeader1.hostBranchId = app.HostBranchId == null ? Enterprise.Controls.Globals.DefaultBranch.BranchId : (int)app.HostBranchId;

                if (app.CostCenterId != null)
                    ctlVoucherHeader1.CostCenterId = app.CostCenterId;

                if (app.ProviderId > 0)
                {
                    ctlVoucherHeader1.ProviderId = app.ProviderId;

                    var entity = Provider.GetByProviderId((int)app.ProviderId);
                    ctlVoucherHeader1.VoucherHeaderName = entity.ProviderName;
                }
                if (app.CustomerId != null)
                {
                    ctlVoucherHeader1.CustomerId = app.CustomerId;

                    var entity = Customer.GetByCustomerId(Convert.ToInt32(app.CustomerId), session: session);
                    ctlVoucherHeader1.VoucherHeaderName = entity.CustomerName;
                }
                if (app.ContactId != null)
                {
                    ctlVoucherHeader1.ContactId = app.ContactId;

                    var entity = Contact.GetByContactId(Convert.ToInt32(app.ContactId), session: session);
                    ctlVoucherHeader1.VoucherHeaderName = entity.ContactName;
                }
                if (app.PersonnelId != null)
                {
                    ctlVoucherHeader1.PersonnelId = app.PersonnelId;

                    var entity = Personnel.GetByPersonnelId(Convert.ToInt32(app.PersonnelId), session: session);
                    ctlVoucherHeader1.VoucherHeaderName = entity.PersonName;
                }
                if (app.MemberId != null)
                {
                    ctlVoucherHeader1.MemberId = app.MemberId;

                    var entity = Enterprise.Types.Generated.XPO.Coop.Member.GetByMemberId(Convert.ToInt32(app.MemberId), session: session);
                    ctlVoucherHeader1.VoucherHeaderName = entity.MemberName;
                }

                if (app.BranchId != null)
                {
                    ctlVoucherHeader1.BranchId = app.BranchId;

                    var entity = Branch.GetByBranchId(Convert.ToInt32(app.BranchId), session: session);
                    ctlVoucherHeader1.VoucherHeaderName = entity.BranchName;
                }
                if (app.SubsidiaryAccountId != null)
                {
                    ctlVoucherHeader1.SubsidiaryAccountId = (int)app.SubsidiaryAccountId;

                    var entity = SubsidiaryAccount.GetBySubsidiaryAccountId(Convert.ToInt32(app.SubsidiaryAccountId), session: session);
                    ctlVoucherHeader1.VoucherHeaderName = entity.AccountName;
                }

                if (app.DepartmentId != null)
                {
                    ctlVoucherHeader1.DepartmentId = app.DepartmentId;

                    var entity = Department.GetByDepartmentId(Convert.ToInt32(app.DepartmentId), session: session);
                    ctlVoucherHeader1.VoucherHeaderName = entity.DepartmentName;
                }

                if (app.DivisionId != null)
                {
                    ctlVoucherHeader1.DivisionId = app.DivisionId;

                    var entity = Division.GetByDivisionId(Convert.ToInt32(app.DivisionId), session: session);
                    ctlVoucherHeader1.VoucherHeaderName = entity.DivisionName;
                }

                if (app.SectionId != null)
                {
                    ctlVoucherHeader1.SectionId = app.SectionId;

                    var entity = Section.GetBySectionId(Convert.ToInt32(app.SectionId), session: session);
                    ctlVoucherHeader1.VoucherHeaderName = entity.SectionName;
                }

                ctlVoucherHeader1.TransactionDate = app.TransactionDate;
                ctlVoucherHeader1.TotalAmount = app.TotalAmount + Convert.ToDouble(app.VATInputAmount);
                ctlVoucherHeader1.Tag = app.SessionUser;
                ctlVoucherHeader1.Particulars = app.Particulars;
                ctlVoucherHeader1.DocReference = app.ReferenceDoc;

                AccountsPayableTrade APTrade = null;
                AccountsPayableTradeLedger APTradeLedger = null;
                
      
                //Accounts Payable Document exists
             
                if (app.DocumentId != null)
                {
                    ctlVoucherHeader1.VoucherHeader = VoucherHeader.GetByDocumentId((int)app.DocumentId, session: session);

                    //Modify A/P voucher
                    if (ctlVoucherHeader1.VoucherHeader != null)
                    {
                        if (app.TotalAmount == 0)
                        {
                            if (!ctlVoucherHeader1.VoucherHeader.IsCancelled)
                            {
                                Enterprise.Controls.xfrmVoucher.CancelVoucher(ctlVoucherHeader1.VoucherHeader, "A/P amount reduced to zero");
                                ctlVoucherHeader1.VoucherHeader.Reload();
                            }

                            return ctlVoucherHeader1.VoucherHeader;
                        }
                        else
                        {
                            DocumentInfoView docLog = DocumentInfoView.GetByDocumentId((int)app.DocumentId, session: session);
                            ctlVoucherHeader1.VoucherHeader = ctlVoucherHeader1.Save(VoucherHeader.GetByDocumentId((int)app.DocumentId), "Edit " + docLog.DocNo, isValidated: true, transactionId: app.RRTransactionId, session: session);
                            APTrade = AccountsPayableTrade.GetByDocumentId((int)app.DocumentId, session: session);
                            if (APTrade == null)
                            {
                                voucherHeader = ctlVoucherHeader1.Save("A/P Trade Entry", true, app.RRTransactionId, session: session);
                                APTrade = new AccountsPayableTrade(session);
                                APTrade.DocumentId = voucherHeader.DocumentId;
                            }
                            voucherHeader = ctlVoucherHeader1.VoucherHeader;
                        }
                    }
                    //create new A/P Voucher
                    else
                    {
                        voucherHeader = ctlVoucherHeader1.Save("A/P Trade Entry", true, app.RRTransactionId, session: session, ReferenceDoc1: app.ReferenceDoc, referenceDoc2: app.ReferenceDoc2);
                        APTrade = new AccountsPayableTrade(session);
                        APTrade.DocumentId = voucherHeader.DocumentId;
                    }

                }
                //create new A/P voucher
                else
                {

                    voucherHeader = ctlVoucherHeader1.Save("A/P Trade Entry", true, app.RRTransactionId, session: session);
                    APTrade = new AccountsPayableTrade(session);
                    APTrade.DocumentId = voucherHeader.DocumentId;

                }

                //  if (apConfig != null)
                //     APTrade.AccountsPayableConfigId = apConfig.AccountsPayableConfigId;
                if (voucherHeader != null)
                {
                    APTrade.TransactionDate = voucherHeader.TransactionDate;

                    if (voucherHeader.ProviderId != null)
                        APTrade.ProviderId = voucherHeader.ProviderId;
                    if (voucherHeader.CustomerId != null)
                        APTrade.CustomerId = voucherHeader.CustomerId;
                    if (voucherHeader.PersonnelId != null)
                        APTrade.PersonnelId = voucherHeader.PersonnelId;
                    if (voucherHeader.ContactId != null)
                        APTrade.ContactId = voucherHeader.ContactId;
                    if (voucherHeader.MemberId != null)
                        APTrade.MemberId = voucherHeader.MemberId;
                    if (voucherHeader.BranchId != null)
                        APTrade.BranchId = voucherHeader.BranchId;
                    if (voucherHeader.ClientId != null)
                        APTrade.ClientId = voucherHeader.ClientId;
                    if (voucherHeader.SubsidiaryAccountId != null)
                        APTrade.SubsidiaryAccountId = voucherHeader.SubsidiaryAccountId;
                    if (voucherHeader.DepartmentId != null)
                        APTrade.DepartmentId = voucherHeader.DepartmentId;
                    if (voucherHeader.DivisionId != null)
                        APTrade.DivisionId = voucherHeader.DivisionId;
                    if (voucherHeader.SectionId != null)
                        APTrade.SectionId = voucherHeader.SectionId;


                    APTrade.IsCancelled = false;
                    APTrade.AccountsPayableConfigId = Convert.ToInt32(app.APConfig.AccountsPayableConfigId);
                    APTrade.AccountId = Convert.ToInt32(app.APConfig.DebitAccountId);

                    if (app.LiquidationAccountDetails != null)
                    {
                        if (app.LiquidationAccountDetails.APAccount != null)
                            APTrade.Amount = Convert.ToDecimal(app.LiquidationAccountDetails.APAccount.Balance);
                        else
                            APTrade.Amount = Convert.ToDecimal(app.TotalAmount) + Convert.ToDecimal(app.VATInputAmount);

                    }
                    else
                        APTrade.Amount = Convert.ToDecimal(app.TotalAmount) + Convert.ToDecimal(app.VATInputAmount);

                    APTrade.Balance = APTrade.Amount;
                    APTrade.DueDate = app.DueDate;

                    if (app.ReferenceDoc != null)
                    {
                        APTrade.Reference = app.ReferenceDoc;
                    }
                    APTrade.HostBranchId = app.HostBranchId == null ? Enterprise.Controls.Globals.DefaultBranch.BranchId : (int)app.HostBranchId;


                    APTrade.Save();
                    APTrade.Reload();


                    //if A/P document exists, get the PayablesLedger
                    if (app.DocumentId != null)
                    {
                        APTradeLedger = AccountsPayableTradeLedger.GetByDocumentId((int)app.DocumentId, session: session);

                        if (APTradeLedger == null)
                        {
                            APTradeLedger = new AccountsPayableTradeLedger(session);
                            APTradeLedger.AccountPayableId = APTrade.AccountsPayableId;
                            APTradeLedger.DocumentId = APTrade.DocumentId;
                        }
                    }
                    // create new A/P Ledger
                    else
                    {
                        APTradeLedger = new AccountsPayableTradeLedger(session);
                        APTradeLedger.AccountPayableId = APTrade.AccountsPayableId;
                        APTradeLedger.DocumentId = APTrade.DocumentId;
                    }


                    if (voucherHeader.ProviderId != null)
                        APTradeLedger.ProviderId = voucherHeader.ProviderId;
                    if (voucherHeader.CustomerId != null)
                        APTradeLedger.CustomerId = voucherHeader.CustomerId;
                    if (voucherHeader.ContactId != null)
                        APTradeLedger.ContactId = voucherHeader.ContactId;
                    if (voucherHeader.PersonnelId != null)
                        APTradeLedger.PersonnelId = voucherHeader.PersonnelId;
                    if (voucherHeader.MemberId != null)
                        APTradeLedger.MemberId = voucherHeader.MemberId;
                    if (voucherHeader.BranchId != null)
                        APTradeLedger.BranchId = voucherHeader.BranchId;
                    if (voucherHeader.SubsidiaryAccountId != null)
                        APTradeLedger.SubsidiaryAccountId = voucherHeader.SubsidiaryAccountId;
                    if (voucherHeader.ClientId != null)
                        APTradeLedger.ClientId = voucherHeader.ClientId;
                    if (voucherHeader.DepartmentId != null)
                        APTradeLedger.DepartmentId = voucherHeader.DepartmentId;
                    if (voucherHeader.DivisionId != null)
                        APTradeLedger.DivisionId = voucherHeader.DivisionId;
                    if (voucherHeader.SectionId != null)
                        APTradeLedger.SectionId = voucherHeader.SectionId;

                    APTradeLedger.TransactionDate = voucherHeader.TransactionDate;
                    APTradeLedger.AccountId = APTrade.AccountId;
                    APTradeLedger.VoucherId = voucherHeader.VoucherId;

                    if (app.LiquidationAccountDetails != null)
                    {
                        if (app.LiquidationAccountDetails.APAccount != null)
                            APTradeLedger.Credit = Convert.ToDecimal(app.LiquidationAccountDetails.APAccount.Balance);
                        else
                            APTradeLedger.Credit = Convert.ToDecimal(app.TotalAmount) + Convert.ToDecimal(app.VATInputAmount);


                    }
                    else
                        APTradeLedger.Credit = Convert.ToDecimal(app.TotalAmount) + Convert.ToDecimal(app.VATInputAmount);

                    APTradeLedger.AccountId = app.APAccountId;
                    if (app.ReferenceDoc != null)
                    {
                        int docReferenceLength = (int)McREAD.Utilities.Database.CFunctions.GetMaxColumnLength("AccountsPayableTradeLedger", "ReferenceDoc", sqlConn: Enterprise.Controls.Globals.DefaultSqlConnection) / 2;

                        APTradeLedger.ReferenceDoc = APTrade.Reference.Trim().Substring(0, Math.Min(APTrade.Reference.Trim().Length, docReferenceLength) - 1);

                        //  APTradeLedger.ReferenceDoc = APTrade.Reference.Trim();

                    }
                    if (app.Particulars != null)
                    {
                        int remarksLength = (int)McREAD.Utilities.Database.CFunctions.GetMaxColumnLength("AccountsPayableTradeLedger", "Remarks", sqlConn: Enterprise.Controls.Globals.DefaultSqlConnection) / 2;
                        if (app.Particulars.Length > 0)
                            APTradeLedger.Remarks = app.Particulars.Substring(0, Math.Min(app.Particulars.Length, remarksLength) - 1);

                    }
                    APTradeLedger.VoucherDetailId = null;
                    APTradeLedger.Save();
                    APTradeLedger.Reload();

                

                //if document already exists, modify accounts affected
                if (app.DocumentId != null)
                {
                    bool IsDiscountPresent = false;
                    bool IsVATpresent = false;
                    var voucherDetails = VoucherDetail.GetByVoucherId(voucherHeader.VoucherId, session: session);

                    foreach (VoucherDetail vDetail in voucherDetails)
                    {
                        //if (vDetail.Debit > 0)
                        //{
                        if (app.VATInputAccountId != null)
                        {
                            if (vDetail.AccountId == (int)app.VATInputAccountId)
                            {
                                IsVATpresent = true;
                                vDetail.VoucherId = voucherHeader.VoucherId;
                                vDetail.TransactionDate = voucherHeader.TransactionDate;
                                vDetail.IsCancelled = false;
                                vDetail.Debit = Convert.ToDecimal(app.VATInputAmount);
                                vDetail.Credit = 0;
                                // vDetail.AccountId = app.APConfig.DebitAccountId;
                                if (app.AP_Remarks != null)
                                    vDetail.Remarks = app.AP_Remarks;
                                vDetail.Save();
                                vDetail.Reload();
                            }
                        }

                        if (vDetail.AccountId == app.APConfig.DebitAccountId)
                        {
                            vDetail.VoucherId = voucherHeader.VoucherId;
                            vDetail.TransactionDate = voucherHeader.TransactionDate;
                            vDetail.IsCancelled = false;
                            vDetail.Debit = Convert.ToDecimal(app.TotalAmount);
                            vDetail.Credit = 0;
                            vDetail.AccountId = app.APConfig.DebitAccountId;
                            if (app.AP_Remarks != null)
                                vDetail.Remarks = app.AP_Remarks;
                            vDetail.Save();
                            vDetail.Reload();
                            continue;
                        }
                        // }
                        // if (vDetail.Credit > 0)
                        //{
                        if (vDetail.AccountId == app.DiscountAccountId)
                        {
                            IsDiscountPresent = true;
                            app.TotalAmount -= Convert.ToDouble(app.Discount);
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
                            if (voucherHeader.SubsidiaryAccountId != null)
                                vDetail.SubsidiaryAccountId = voucherHeader.SubsidiaryAccountId;
                            if (voucherHeader.ClientId != null)
                                vDetail.ClientId = voucherHeader.ClientId;
                            vDetail.Credit = Convert.ToDecimal(app.Discount);

                            // vDetail.AccountId = app.APConfig.CreditAccountId;
                            // vDetail.AccountsPayableConfigId = app.APConfig.AccountsPayableConfigId;
                            // vDetail.AccountsPayableId = APTrade.AccountsPayableId;

                            vDetail.Save();

                            vDetail.Reload();

                            Enterprise.Controls.xctlAccountDetails.UpdateOtherLedgers(ref voucherHeader, vDetail, app.ReferenceDoc, app.Particulars, session: session);
                            continue;
                        }

                        //A/P account
                        if (vDetail.AccountId == app.APConfig.CreditAccountId)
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
                            if (voucherHeader.ClientId != null)
                                vDetail.ClientId = voucherHeader.ClientId;
                            if (voucherHeader.SubsidiaryAccountId != null)
                                vDetail.SubsidiaryAccountId = voucherHeader.SubsidiaryAccountId;


                            decimal creditAmount = 0;
                            if (app.LiquidationAccountDetails != null)
                            {
                                if (app.LiquidationAccountDetails.APAccount != null)
                                {
                                    if (app.LiquidationAccountDetails.APAccount.Balance > 0)
                                    {
                                        if ((Convert.ToDecimal(app.TotalAmount) + Convert.ToDecimal(app.VATInputAmount) > app.LiquidationAccountDetails.ToBeLiquidatedAmount))
                                            creditAmount = Convert.ToDecimal(app.TotalAmount) + Convert.ToDecimal(app.VATInputAmount) - app.LiquidationAccountDetails.ToBeLiquidatedAmount;
                                        else
                                            creditAmount = Convert.ToDecimal(app.TotalAmount) + Convert.ToDecimal(app.VATInputAmount);
                                    }
                                }
                            }
                            else
                                creditAmount = Convert.ToDecimal(app.TotalAmount) + Convert.ToDecimal(app.VATInputAmount);

                            vDetail.Credit = creditAmount;
                            // }
                            // vDetail.AccountId = app.APConfig.CreditAccountId;
                            vDetail.AccountsPayableConfigId = app.APConfig.AccountsPayableConfigId;
                            vDetail.AccountsPayableId = vDetail.AccountsPayableId;
                            if (app.AP_Remarks != null)
                                vDetail.Remarks = app.AP_Remarks;
                            vDetail.Save();

                            vDetail.Reload();

                            Enterprise.Controls.xctlAccountDetails.UpdateOtherLedgers(ref voucherHeader, vDetail, app.ReferenceDoc, app.Particulars, session: session);
                            continue;
                        }

                        if (app.LiquidationAccountDetails != null)
                        {
                            if (app.LiquidationAccountDetails.AccountToBeLiquidated != null)
                                if (vDetail.AccountId == app.LiquidationAccountDetails.AccountToBeLiquidated.AccountId)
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
                                    if (voucherHeader.ClientId != null)
                                        vDetail.ClientId = voucherHeader.ClientId;
                                    if (voucherHeader.SubsidiaryAccountId != null)
                                        vDetail.SubsidiaryAccountId = voucherHeader.SubsidiaryAccountId;

                                    vDetail.Credit = app.LiquidationAccountDetails.ToBeLiquidatedAmount;
                                    // vDetail.Credit = Convert.ToDecimal(app.TotalAmount) + Convert.ToDecimal(app.VATInputAmount);
                                    // vDetail.AccountId = app.APConfig.CreditAccountId;
                                    //vDetail.AccountsPayableConfigId = app.APConfig.AccountsPayableConfigId;
                                    //vDetail.AccountsPayableId = APTrade.AccountsPayableId;
                                    if (app.AP_Remarks != null)
                                        vDetail.Remarks = app.AP_Remarks;
                                    vDetail.Save();

                                    vDetail.Reload();

                                    Enterprise.Controls.xctlAccountDetails.UpdateOtherLedgers(ref voucherHeader, vDetail, app.ReferenceDoc, app.Particulars, session: session);

                                    APTrade = APTrade.UpdateLiquidationVoucherDetailIds(vDetail.VoucherDetailId);
                                    APTradeLedger.VoucherDetailId = vDetail.VoucherDetailId;
                                    APTradeLedger.Save();
                                    APTradeLedger.Reload();
                                    continue;
                                }

                            if (vDetail.AccountId == app.APConfig.CreditAccountId)
                            {

                            }

                        }

                    }

                    //foreach (VoucherDetail vDetail in voucherDetails)
                    //    if (vDetail.AccountId == Globals.CompanyAccountSetup.VAT_InputId && app.VATInputAmount == 0)
                    //    {
                    //        vDetail.Delete();
                    //        vDetail.Session.PurgeDeletedObjects();
                    //    }

                    if (!IsVATpresent && app.VATInputAmount > 0)
                    {
                        var voucherDetail = new VoucherDetail();
                        voucherDetail.VoucherId = voucherHeader.VoucherId;
                        voucherDetail.AccountId = (int)app.VATInputAccountId;
                        voucherDetail.Debit = Convert.ToDecimal(app.VATInputAmount);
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
                        if (app.VAT_InputRemarks != null)
                            voucherDetail.Remarks = app.VAT_InputRemarks;
                        voucherDetail.Save();
                        voucherDetail.Reload();

                    }

                    if (!IsDiscountPresent && app.Discount > 0)
                    {
                        var voucherDetail = new VoucherDetail();
                        voucherDetail.VoucherId = voucherHeader.VoucherId;
                        voucherDetail.AccountId = (int)app.DiscountAccountId;
                        voucherDetail.Credit = Convert.ToDecimal(app.Discount);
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
                        //if (app.VAT_InputRemarks != null)
                        //    voucherDetail.Remarks = app.VAT_InputRemarks;
                        voucherDetail.Save();
                        voucherDetail.Reload();

                    }

                }

                //if new A/P document, create the account details
                else
                {
                    var voucherDetail = new VoucherDetail();
                    voucherDetail.VoucherId = voucherHeader.VoucherId;
                    voucherDetail.AccountId = app.APConfig.DebitAccountId;
                    voucherDetail.Debit = Convert.ToDecimal(app.TotalAmount);
                    //voucherDetail.ProviderId = APTrade.ProviderId;
                    voucherDetail.TransactionDate = voucherHeader.TransactionDate;
                    voucherDetail.Save();
                    voucherDetail.Reload();

                    //if there is VAT
                    if (app.VATInputAmount > 0)
                    {
                        voucherDetail = new VoucherDetail();
                        voucherDetail.VoucherId = voucherHeader.VoucherId;
                        voucherDetail.AccountId = (int)app.VATInputAccountId;
                        voucherDetail.Debit = Convert.ToDecimal(app.VATInputAmount);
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

                        if (app.VAT_InputRemarks != null)
                            voucherDetail.Remarks = app.VAT_InputRemarks;
                        voucherDetail.Save();
                        voucherDetail.Reload();
                    }
                    voucherDetail = null;

                    //if there is discount
                    if (app.Discount > 0)
                    {
                        app.TotalAmount -= Convert.ToDouble(app.Discount);
                        voucherDetail = new VoucherDetail();
                        voucherDetail.VoucherId = voucherHeader.VoucherId;
                        voucherDetail.AccountId = (int)app.DiscountAccountId;
                        voucherDetail.Credit = Convert.ToDecimal(app.Discount);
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
                        if (voucherHeader.ClientId != null)
                            voucherDetail.ClientId = voucherHeader.ClientId;
                        if (voucherHeader.BranchId != null)
                            voucherDetail.BranchId = voucherHeader.BranchId;
                        if (voucherHeader.SubsidiaryAccountId != null)
                            voucherDetail.SubsidiaryAccountId = voucherHeader.SubsidiaryAccountId;
                        voucherDetail.TransactionDate = voucherHeader.TransactionDate;


                        if (app.AP_Remarks != null)
                            voucherDetail.Remarks = app.AP_Remarks;

                        voucherDetail.Save();
                        voucherDetail.Reload();
                    }

                    //if normal A/P
                    if (app.LiquidationAccountDetails == null)
                    {
                        //create the A/P account
                        voucherDetail = new VoucherDetail();
                        voucherDetail.VoucherId = voucherHeader.VoucherId;
                        voucherDetail.AccountId = app.APConfig.CreditAccountId;
                        voucherDetail.Credit = Convert.ToDecimal(app.TotalAmount) + app.VATInputAmount;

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
                        if (voucherHeader.ClientId != null)
                            voucherDetail.ClientId = voucherHeader.ClientId;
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
                        voucherDetail.AccountsPayableId = APTrade.AccountsPayableId;
                        voucherDetail.AccountsPayableConfigId = app.APConfig.AccountsPayableConfigId;

                        if (app.AP_Remarks != null)
                            voucherDetail.Remarks = app.AP_Remarks;

                        voucherDetail.Save();
                        voucherDetail.Reload();

                        if (voucherHeader.ProviderId != null)
                            Enterprise.Controls.xctlAccountDetails.UpdateProviderLedger(ref voucherHeader, voucherDetail, app.ReferenceDoc, app.Particulars, session: session);
                        if (voucherHeader.CustomerId != null)
                            Enterprise.Controls.xctlAccountDetails.UpdateCustomerLedger(ref voucherHeader, voucherDetail, app.ReferenceDoc, app.Particulars, session: session);
                        if (voucherHeader.ContactId != null)
                            Enterprise.Controls.xctlAccountDetails.UpdateContactLedger(ref voucherHeader, voucherDetail, app.ReferenceDoc, app.Particulars, session: session);
                        if (voucherHeader.PersonnelId != null)
                            Enterprise.Controls.xctlAccountDetails.UpdatePersonnelLedger(ref voucherHeader, voucherDetail, app.ReferenceDoc, app.Particulars, session: session);
                        if (voucherHeader.MemberId != null)
                            Enterprise.Controls.xctlAccountDetails.UpdateMemberLedger(ref voucherHeader, voucherDetail, app.ReferenceDoc, app.Particulars, session: session);
                        if (voucherHeader.BranchId != null)
                            Enterprise.Controls.xctlAccountDetails.UpdateBranchLedger(ref voucherHeader, voucherDetail, app.ReferenceDoc, app.Particulars, session: session);
                        if (voucherHeader.SubsidiaryAccountId != null)
                            Enterprise.Controls.xctlAccountDetails.UpdateSubsidiaryAccountLedger(ref voucherHeader, voucherDetail, app.ReferenceDoc, app.Particulars, session: session);
                        if (voucherHeader.ClientId != null)
                            Enterprise.Controls.xctlAccountDetails.UpdateClientLedger(ref voucherHeader, voucherDetail, app.ReferenceDoc, app.Particulars, session: session);
                        if (voucherHeader.DepartmentId != null)
                            Enterprise.Controls.xctlAccountDetails.UpdateDepartmentLedger(ref voucherHeader, voucherDetail, app.ReferenceDoc, app.Particulars, session: session);
                        if (voucherHeader.DivisionId != null)
                            Enterprise.Controls.xctlAccountDetails.UpdateDivisionLedger(ref voucherHeader, voucherDetail, app.ReferenceDoc, app.Particulars, session: session);
                        if (voucherHeader.SectionId != null)
                            Enterprise.Controls.xctlAccountDetails.UpdateSectionLedger(ref voucherHeader, voucherDetail, app.ReferenceDoc, app.Particulars, session: session);

                    }

                    //if there is liquidation or adjustment
                    else
                    {
                        //create the liquidation account
                        #region "liquidation side"
                        if (app.LiquidationAccountDetails.AccountToBeLiquidated != null)
                        {
                            liquidationVoucherId = voucherHeader.VoucherId;

                            voucherDetail = new VoucherDetail();
                            voucherDetail.VoucherId = voucherHeader.VoucherId;
                            voucherDetail.AccountId = app.LiquidationAccountDetails.AccountToBeLiquidated.AccountId;
                            voucherDetail.Credit = Convert.ToDecimal(app.LiquidationAccountDetails.ToBeLiquidatedAmount);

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
                            if (voucherHeader.ClientId != null)
                                voucherDetail.ClientId = voucherHeader.ClientId;
                            if (voucherHeader.BranchId != null)
                                voucherDetail.BranchId = voucherHeader.BranchId;

                            if (voucherHeader.SubsidiaryAccountId != null)
                                voucherDetail.SubsidiaryAccountId = voucherHeader.SubsidiaryAccountId;

                            voucherDetail.TransactionDate = voucherHeader.TransactionDate;

                            voucherDetail.AccountsReceivableId = app.LiquidationAccountDetails.AccountToBeLiquidated.AccountsReceivableId;

                            voucherDetail.AccountsReceivableConfigId = app.LiquidationAccountDetails.AccountToBeLiquidated.AccountsReceivableConfigId;

                            voucherDetail.Remarks = app.LiquidationAccountDetails.LiquidationRemarks;

                            voucherDetail.Save();
                            voucherDetail.Reload();

                            if (voucherHeader.ProviderId != null)
                                Enterprise.Controls.xctlAccountDetails.UpdateProviderLedger(ref voucherHeader, voucherDetail, app.ReferenceDoc, app.Particulars, session: session);
                            if (voucherHeader.CustomerId != null)
                                Enterprise.Controls.xctlAccountDetails.UpdateCustomerLedger(ref voucherHeader, voucherDetail, app.ReferenceDoc, app.Particulars, session: session);
                            if (voucherHeader.ContactId != null)
                                Enterprise.Controls.xctlAccountDetails.UpdateContactLedger(ref voucherHeader, voucherDetail, app.ReferenceDoc, app.Particulars, session: session);
                            if (voucherHeader.PersonnelId != null)
                                Enterprise.Controls.xctlAccountDetails.UpdatePersonnelLedger(ref voucherHeader, voucherDetail, app.ReferenceDoc, app.Particulars, session: session);
                            if (voucherHeader.MemberId != null)
                                Enterprise.Controls.xctlAccountDetails.UpdateMemberLedger(ref voucherHeader, voucherDetail, app.ReferenceDoc, app.Particulars, session: session);
                            if (voucherHeader.BranchId != null)
                                Enterprise.Controls.xctlAccountDetails.UpdateBranchLedger(ref voucherHeader, voucherDetail, app.ReferenceDoc, app.Particulars, session: session);
                            if (voucherHeader.SubsidiaryAccountId != null)
                                Enterprise.Controls.xctlAccountDetails.UpdateSubsidiaryAccountLedger(ref voucherHeader, voucherDetail, app.ReferenceDoc, app.Particulars, session: session);
                            if (voucherHeader.ClientId != null)
                                Enterprise.Controls.xctlAccountDetails.UpdateClientLedger(ref voucherHeader, voucherDetail, app.ReferenceDoc, app.Particulars, session: session);

                            //Save JVLiquadation
                            var jvLiquidation = new JV_Liquidation(session);
                            jvLiquidation.ReferenceDocumentId = app.ReferenceDocumentId; //PO that contains the voucher number of supplier advance
                            jvLiquidation.ReferenceServiceDocumentId = app.ServiceDocumentId;
                            jvLiquidation.Mother_VoucherId = app.LiquidationAccountDetails.AccountToBeLiquidated.VoucherId;
                            jvLiquidation.Liquidation_VoucherId = voucherHeader.VoucherId; //liquidation voucher

                            //  if (currentLiquidation != null)
                            //      jvLiquidation.ReferenceServiceDetailIds = currentLiquidation.StockReceiptDetailIds;

                            jvLiquidation.Save();
                            jvLiquidation.Reload();
                        }

                        #endregion "liquidation side"

                        //create the A/P account with unpaid balance
                        if (app.LiquidationAccountDetails.APAccount != null)
                            if (app.LiquidationAccountDetails.APAccount.Balance > 0)
                            {
                                #region "A/P for Advances  to Supplier Payable Balance"

                                voucherDetail = new VoucherDetail();

                                voucherDetail.VoucherId = voucherHeader.VoucherId;
                                voucherDetail.AccountId = app.APConfig.CreditAccountId;

                                voucherDetail.Credit = Convert.ToDecimal(app.LiquidationAccountDetails.APAccount.Balance);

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
                                if (voucherHeader.ClientId != null)
                                    voucherDetail.ClientId = voucherHeader.ClientId;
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
                                voucherDetail.AccountsPayableId = APTrade.AccountsPayableId;
                                voucherDetail.AccountsPayableConfigId = APTrade.AccountsPayableConfigId;

                                if (app.AP_Remarks != null)
                                    voucherDetail.Remarks = app.AP_Remarks;

                                voucherDetail.Save();
                                voucherDetail.Reload();

                                if (voucherHeader.ProviderId != null)
                                    Enterprise.Controls.xctlAccountDetails.UpdateProviderLedger(ref voucherHeader, voucherDetail, app.ReferenceDoc, app.Particulars, session: session);
                                if (voucherHeader.CustomerId != null)
                                    Enterprise.Controls.xctlAccountDetails.UpdateCustomerLedger(ref voucherHeader, voucherDetail, app.ReferenceDoc, app.Particulars, session: session);
                                if (voucherHeader.ContactId != null)
                                    Enterprise.Controls.xctlAccountDetails.UpdateContactLedger(ref voucherHeader, voucherDetail, app.ReferenceDoc, app.Particulars, session: session);
                                if (voucherHeader.PersonnelId != null)
                                    Enterprise.Controls.xctlAccountDetails.UpdatePersonnelLedger(ref voucherHeader, voucherDetail, app.ReferenceDoc, app.Particulars, session: session);
                                if (voucherHeader.MemberId != null)
                                    Enterprise.Controls.xctlAccountDetails.UpdateMemberLedger(ref voucherHeader, voucherDetail, app.ReferenceDoc, app.Particulars, session: session);
                                if (voucherHeader.BranchId != null)
                                    Enterprise.Controls.xctlAccountDetails.UpdateBranchLedger(ref voucherHeader, voucherDetail, app.ReferenceDoc, app.Particulars, session: session);
                                if (voucherHeader.SubsidiaryAccountId != null)
                                    Enterprise.Controls.xctlAccountDetails.UpdateSubsidiaryAccountLedger(ref voucherHeader, voucherDetail, app.ReferenceDoc, app.Particulars, session: session);
                                if (voucherHeader.ClientId != null)
                                    Enterprise.Controls.xctlAccountDetails.UpdateClientLedger(ref voucherHeader, voucherDetail, app.ReferenceDoc, app.Particulars, session: session);
                                if (voucherHeader.DepartmentId != null)
                                    Enterprise.Controls.xctlAccountDetails.UpdateDepartmentLedger(ref voucherHeader, voucherDetail, app.ReferenceDoc, app.Particulars, session: session);
                                if (voucherHeader.DivisionId != null)
                                    Enterprise.Controls.xctlAccountDetails.UpdateDivisionLedger(ref voucherHeader, voucherDetail, app.ReferenceDoc, app.Particulars, session: session);
                                if (voucherHeader.SectionId != null)
                                    Enterprise.Controls.xctlAccountDetails.UpdateSectionLedger(ref voucherHeader, voucherDetail, app.ReferenceDoc, app.Particulars, session: session);

                                #endregion "A/P for Advances  to Supplier Payable Balance"

                            }
                            //create the A/P account     with total amount + VAT input amount                      
                            else
                            {

                                //create the A/P account
                                #region "New A/P"
                                voucherDetail = new VoucherDetail();

                                voucherDetail.VoucherId = voucherHeader.VoucherId;
                                voucherDetail.AccountId = app.APConfig.CreditAccountId;
                                voucherDetail.Credit = Convert.ToDecimal(app.TotalAmount) + app.VATInputAmount;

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
                                if (voucherHeader.ClientId != null)
                                    voucherDetail.ClientId = voucherHeader.ClientId;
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
                                voucherDetail.AccountsPayableId = APTrade.AccountsPayableId;
                                voucherDetail.AccountsPayableConfigId = app.APConfig.AccountsPayableConfigId;

                                if (app.AP_Remarks != null)
                                    voucherDetail.Remarks = app.AP_Remarks;

                                voucherDetail.Save();
                                voucherDetail.Reload();

                                if (voucherHeader.ProviderId != null)
                                    Enterprise.Controls.xctlAccountDetails.UpdateProviderLedger(ref voucherHeader, voucherDetail, app.ReferenceDoc, app.Particulars, session: session);
                                if (voucherHeader.CustomerId != null)
                                    Enterprise.Controls.xctlAccountDetails.UpdateCustomerLedger(ref voucherHeader, voucherDetail, app.ReferenceDoc, app.Particulars, session: session);
                                if (voucherHeader.ContactId != null)
                                    Enterprise.Controls.xctlAccountDetails.UpdateContactLedger(ref voucherHeader, voucherDetail, app.ReferenceDoc, app.Particulars, session: session);
                                if (voucherHeader.PersonnelId != null)
                                    Enterprise.Controls.xctlAccountDetails.UpdatePersonnelLedger(ref voucherHeader, voucherDetail, app.ReferenceDoc, app.Particulars, session: session);
                                if (voucherHeader.MemberId != null)
                                    Enterprise.Controls.xctlAccountDetails.UpdateMemberLedger(ref voucherHeader, voucherDetail, app.ReferenceDoc, app.Particulars, session: session);
                                if (voucherHeader.BranchId != null)
                                    Enterprise.Controls.xctlAccountDetails.UpdateBranchLedger(ref voucherHeader, voucherDetail, app.ReferenceDoc, app.Particulars, session: session);
                                if (voucherHeader.SubsidiaryAccountId != null)
                                    Enterprise.Controls.xctlAccountDetails.UpdateSubsidiaryAccountLedger(ref voucherHeader, voucherDetail, app.ReferenceDoc, app.Particulars, session: session);
                                if (voucherHeader.ClientId != null)
                                    Enterprise.Controls.xctlAccountDetails.UpdateClientLedger(ref voucherHeader, voucherDetail, app.ReferenceDoc, app.Particulars, session: session);
                                if (voucherHeader.DepartmentId != null)
                                    Enterprise.Controls.xctlAccountDetails.UpdateDepartmentLedger(ref voucherHeader, voucherDetail, app.ReferenceDoc, app.Particulars, session: session);
                                if (voucherHeader.DivisionId != null)
                                    Enterprise.Controls.xctlAccountDetails.UpdateDivisionLedger(ref voucherHeader, voucherDetail, app.ReferenceDoc, app.Particulars, session: session);
                                if (voucherHeader.SectionId != null)
                                    Enterprise.Controls.xctlAccountDetails.UpdateSectionLedger(ref voucherHeader, voucherDetail, app.ReferenceDoc, app.Particulars, session: session);

                                #endregion
                            }


                        //Create Closing Account for Unpaid Supplier Cash Advance
                        #region "Close Unpaid Account"
                        if (app.LiquidationAccountDetails.APAccount != null)
                        {
                            var voucher = new McREAD.GlobalClasses.Voucher();

                            voucher.DocCode = Enterprise.Controls.DocumentTypeCodes.GeneralJournalDocumentCode;

                            voucher.HostBranchId = (int)VoucherHeader.GetByDocumentId(app.LiquidationAccountDetails.APAccount.DocumentId, session: session).HostBranchId;

                            voucher.ReferenceDocumentId = app.ReferenceDocumentId;
                            voucher.ServiceDocumentId = app.ServiceDocumentId;
                            voucher.VoucherIdToBeLiquidated = app.LiquidationAccountDetails.AccountToBeLiquidated.VoucherId;

                            DocumentInfoView refDocInfo = null;
                            DocumentInfoView serviceDocInfo = null;

                            DocumentInfoView apDocInfo = null;
                            DocumentInfoView arDocInfo = null;
                            VoucherHeader arVoucher = null;

                            apDocInfo = DocumentInfoView.GetByDocumentId(app.LiquidationAccountDetails.APAccount.DocumentId, session: session);

                            arVoucher = VoucherHeader.GetByVoucherId(app.LiquidationAccountDetails.AccountToBeLiquidated.VoucherId, session: session);

                            arDocInfo = DocumentInfoView.GetByDocumentId(arVoucher.DocumentId, session: session);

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
                            voucher.TotalAmount = app.TotalAmount + Convert.ToDouble(app.VATInputAmount);
                            // voucher.Tag = app.SessionUser;
                            voucher.Particulars = $"To clear account for {apDocInfo.DocNo} Reference Doc:{refDocInfo.DocNo} {(serviceDocInfo != null ? $"Service Doc:{serviceDocInfo.DocNo}" : string.Empty)}";

                            voucher.DocReference = app.ReferenceDoc;

                            voucher.IsValidate = true;

                            voucher.Detail = new List<McREAD.GlobalClasses.VoucherDetail>();

                            McREAD.GlobalClasses.VoucherDetail debitDtl = new McREAD.GlobalClasses.VoucherDetail();

                            debitDtl.AccountId = app.LiquidationAccountDetails.APConfig.CreditAccountId;
                            debitDtl.Debit = Convert.ToDecimal(app.LiquidationAccountDetails.APAccount.Balance);

                            debitDtl.Remarks = $"{apDocInfo.DocNo} - {apDocInfo.TransactionDate}";


                            if (voucherHeader.ProviderId != null)
                                debitDtl.ProviderId = voucherHeader.ProviderId;
                            if (voucherHeader.CustomerId != null)
                                debitDtl.CustomerId = voucherHeader.CustomerId;
                            if (voucherHeader.ContactId != null)
                                debitDtl.ContactId = voucherHeader.ContactId;
                            if (voucherHeader.PersonnelId != null)
                                debitDtl.PersonnelId = voucherHeader.PersonnelId;
                            if (voucherHeader.MemberId != null)
                                debitDtl.MemberId = voucherHeader.MemberId;
                            if (voucherHeader.ClientId != null)
                                debitDtl.ClientId = voucherHeader.ClientId;
                            if (voucherHeader.BranchId != null)
                                debitDtl.BranchId = voucherHeader.BranchId;
                            if (voucherHeader.SubsidiaryAccountId != null)
                                debitDtl.SubsidiaryAccountId = voucherHeader.SubsidiaryAccountId;
                            if (voucherHeader.DepartmentId != null)
                                debitDtl.DepartmentId = voucherHeader.DepartmentId;
                            if (voucherHeader.DivisionId != null)
                                debitDtl.DivisionId = voucherHeader.DivisionId;
                            if (voucherHeader.SectionId != null)
                                debitDtl.SectionId = voucherHeader.SectionId;



                            debitDtl.TransactionDate = voucherHeader.TransactionDate;
                            debitDtl.AccountsPayableId = app.LiquidationAccountDetails.APAccount.AccountsPayableId;
                            debitDtl.AccountsPayableConfigId = app.LiquidationAccountDetails.APAccount.AccountsPayableConfigId;

                            if (app.AP_Remarks != null)
                                debitDtl.Remarks = app.AP_Remarks;

                            voucher.Detail.Add(debitDtl);


                            //create credit side
                            McREAD.GlobalClasses.VoucherDetail creditDtl = new McREAD.GlobalClasses.VoucherDetail();

                            creditDtl.AccountId = app.LiquidationAccountDetails.APConfig.DebitAccountId;
                            creditDtl.Credit = Convert.ToDecimal(app.LiquidationAccountDetails.APAccount.Balance);
                            debitDtl.Remarks = $"{arDocInfo.DocNo} - {arDocInfo.TransactionDate} - {(refDocInfo != null ? $" - {refDocInfo.DocNo}" : string.Empty)}";


                            if (voucherHeader.ProviderId != null)
                                creditDtl.ProviderId = voucherHeader.ProviderId;
                            if (voucherHeader.CustomerId != null)
                                creditDtl.CustomerId = voucherHeader.CustomerId;
                            if (voucherHeader.ContactId != null)
                                creditDtl.ContactId = voucherHeader.ContactId;
                            if (voucherHeader.PersonnelId != null)
                                creditDtl.PersonnelId = voucherHeader.PersonnelId;
                            if (voucherHeader.MemberId != null)
                                creditDtl.MemberId = voucherHeader.MemberId;
                            if (voucherHeader.ClientId != null)
                                creditDtl.ClientId = voucherHeader.ClientId;
                            if (voucherHeader.BranchId != null)
                                creditDtl.BranchId = voucherHeader.BranchId;
                            if (voucherHeader.SubsidiaryAccountId != null)
                                creditDtl.SubsidiaryAccountId = voucherHeader.SubsidiaryAccountId;
                            if (voucherHeader.DepartmentId != null)
                                creditDtl.DepartmentId = voucherHeader.DepartmentId;
                            if (voucherHeader.DivisionId != null)
                                creditDtl.DivisionId = voucherHeader.DivisionId;
                            if (voucherHeader.SectionId != null)
                                creditDtl.SectionId = voucherHeader.SectionId;



                            creditDtl.TransactionDate = voucherHeader.TransactionDate;
                            creditDtl.AccountsReceivableId = app.LiquidationAccountDetails.AccountToBeLiquidated.AccountsReceivableId;
                            creditDtl.AccountsReceivableConfigId = app.LiquidationAccountDetails.AccountToBeLiquidated.AccountsReceivableConfigId;

                            if (app.AP_Remarks != null)
                                creditDtl.Remarks = app.AP_Remarks;

                            voucher.Detail.Add(creditDtl);

                            Globals.GenerateVoucher(voucher, session: session);
                        }
                        #endregion "Close Unpaid Account"

                    }
                }


            }

            //return ctlVoucherHeader1.VoucherHeader;

            #endregion  "Voucher Header Setup"
            
          */
            
         
            
            //}
            //catch (Exception err)
            //{
            //    Enterprise.Controls.Globals.LogError(err);
            //    MessageBox.Show(err.Message);
            //}

            //Debit Side

            voucher.Detail = new List<McREAD.GlobalClasses.cVoucherDetail>();


            McREAD.GlobalClasses.cVoucherDetail debitDtl;
            McREAD.GlobalClasses.cVoucherDetail vDetailPoco;
           // McREAD.GlobalClasses.cVoucherDetail vDetailPoco;


            bool isInserted = false;  //identifier
            bool isSameAccount = false;

            voucher.DocCode = Enterprise.Controls.DocumentTypeCodes.AccountsPayableDocumentCode;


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

            voucher.TotalAmount = Convert.ToDouble(app.TotalAmount);


            if (app.Particulars != null)
                voucher.Particulars = app.Particulars.Trim();

            voucher.DocReference = app.ReferenceDoc;

            voucher.IsValidate = true;


            //if document exist
            if (app.DocumentId != null)
            {
                var voucherDetails = VoucherDetail.GetByVoucherId(voucherHeader.VoucherId, session: session);

                bool isVATInputAccountExist = false;
                bool isAPDebitAccountExist = false;
                bool isAPAccountExist = false;
                bool isDiscountAccountExist = false;
                bool isAPCreditAccountExist = false;
                bool isRetainFreight = false;
                bool isRetainVAT = false;
                bool isFreightInAccountExist = false;
                bool isFreightInAccountAPExist = false;

                List<cVoucherDetail> pocoVoucherDetailsList = new List<cVoucherDetail>();

                if (voucherDetails != null)
                {
                    foreach (VoucherDetail vDetail in voucherDetails)
                    {
                        pocoVoucherDetailsList.Add(XpoMapper<VoucherDetail, cVoucherDetail>.Map(source: vDetail));

                        if (app.VATInputAccountId != null)
                        {
                            if (vDetail.AccountId == (int)app.VATInputAccountId)
                            {
                                isVATInputAccountExist = true;
                                continue;
                            }
                        }

                        if (app.APConfig != null)
                        {
                            if (vDetail.AccountId == app.APConfig.DebitAccountId)
                            {
                                isAPDebitAccountExist = true;

                                if (Enterprise.Controls.Globals.CompanyAccountSetup.FreightHandlingChargesId == app.APConfig.DebitAccountId)
                                {
                                    isFreightInAccountExist = true;
                                }

                                continue;
                            }

                            if (vDetail.AccountId == app.APConfig.CreditAccountId)
                            {
                                isAPCreditAccountExist = true;

                                if (Enterprise.Controls.Globals.CompanyAccountSetup.FreightHandlingPayableId == app.APConfig.CreditAccountId)
                                    isFreightInAccountAPExist = true;

                                continue;

                            }
                        }

                        if (app.DiscountAccountId != null)
                        {
                            if (vDetail.AccountId == app.DiscountAccountId)
                            {
                                isDiscountAccountExist = true;
                                continue;
                            }
                        }
                         

                        if (Enterprise.Controls.Globals.CompanyAccountSetup.FreightHandlingPayableId != null)
                        {
                            if (vDetail.AccountId == Enterprise.Controls.Globals.CompanyAccountSetup.FreightHandlingPayableId)
                            {
                                isFreightInAccountAPExist = true;
                                continue;
                            }
                        }

                        if (Enterprise.Controls.Globals.CompanyAccountSetup.FreightHandlingChargesId != null)
                        {
                            if (vDetail.AccountId == Enterprise.Controls.Globals.CompanyAccountSetup.FreightHandlingChargesId)
                            {
                                isFreightInAccountExist = true;
                                continue;
                            }
                        }
                    }

                    foreach (VoucherDetail vDetail in voucherDetails)
                    {
                        /*
                        if (!VATInputAccountExist)
                        {
                            debitDtl = new McREAD.GlobalClasses.VoucherDetail();

                            debitDtl.VoucherId = vDetail.VoucherId;
                            //debitDtl.VoucherDetailId = vDetail.VoucherDetailId;

                            if (voucher.ProviderId != null)
                                debitDtl.ProviderId = voucher.ProviderId;
                            if (voucher.CustomerId != null)
                                debitDtl.CustomerId = voucher.CustomerId;
                            if (voucher.ClientId != null)
                                debitDtl.ClientId = voucher.ClientId;
                            if (voucher.ContactId != null)
                                debitDtl.ContactId = voucher.ContactId;
                            if (voucher.PersonnelId != null)
                                debitDtl.PersonnelId = voucher.PersonnelId;
                            if (voucher.MemberId != null)
                                debitDtl.MemberId = voucher.MemberId;
                            if (voucher.BranchId != null)
                                debitDtl.BranchId = voucher.BranchId;
                            if (voucher.SubsidiaryAccountId != null)
                                debitDtl.SubsidiaryAccountId = voucher.SubsidiaryAccountId;
                            if (voucher.DepartmentId != null)
                                debitDtl.DepartmentId = voucher.DepartmentId;
                            if (voucher.DivisionId != null)
                                debitDtl.DivisionId = voucher.DivisionId;
                            if (voucher.SectionId != null)
                                debitDtl.SectionId = voucher.SectionId;
                            debitDtl.PreviousDebit = 0;
                            debitDtl.Debit = Convert.ToDecimal(app.TotalAmount);
                            debitDtl.Credit = 0;
                            debitDtl.AccountId = Convert.ToInt32(app.VATInputAccountId);

                            //debitDtl.AccountsReceivableId = vDetail.AccountsReceivableId;
                            voucher.Detail.Add(debitDtl);
                            VATInputAccountExist = true;
                        }
                        */

                        //if (vDetail.Debit > 0)
                        //{

                        //vDetailPoco = new McREAD.GlobalClasses.cVoucherDetail();
                        vDetailPoco = XpoMapper<VoucherDetail, McREAD.GlobalClasses.cVoucherDetail>.Map(source: vDetail);

                        if (Enterprise.Controls.Globals.CompanyAccountSetup.FreightHandlingChargesId != null)
                        {
                            if (vDetail.AccountId == Enterprise.Controls.Globals.CompanyAccountSetup.FreightHandlingChargesId)
                            {
                                //vDetailPoco.VoucherId = voucherHeader.VoucherId;

                                #region "Entity Assignments"
                                if (voucher.ProviderId != null)
                                    if (voucher.ProviderId > 0)
                                    {
                                        vDetailPoco.ProviderId = voucher.ProviderId;

                                    }
                                if (voucher.CustomerId != null)
                                    if (voucher.CustomerId > 0)
                                    {
                                        vDetailPoco.CustomerId = voucher.CustomerId;
                                    }
                                if (voucher.ContactId != null)
                                    if (voucher.ContactId > 0)
                                    {
                                        vDetailPoco.ContactId = voucher.ContactId;

                                    }
                                if (voucher.ClientId != null)
                                    if (voucher.ContactId > 0)
                                    {
                                        vDetailPoco.ClientId = voucher.ClientId;
                                    }

                                if (voucher.PersonnelId != null)
                                    if (voucher.PersonnelId > 0)
                                    {
                                        vDetailPoco.PersonnelId = voucher.PersonnelId;
                                    }

                                if (voucher.MemberId != null)
                                    if (voucher.MemberId > 0)
                                    {
                                        vDetailPoco.MemberId = voucher.MemberId;
                                    }

                                if (voucher.BranchId != null)
                                    if (voucher.BranchId > 0)
                                    {
                                        vDetailPoco.BranchId = voucher.BranchId;

                                    }
                                if (voucher.SubsidiaryAccountId != null)
                                    if (voucher.SubsidiaryAccountId > 0)
                                    {
                                        vDetailPoco.SubsidiaryAccountId = (int)voucher.SubsidiaryAccountId;
                                    }

                                if (voucher.DepartmentId != null)
                                    if (voucher.DepartmentId > 0)
                                    {
                                        vDetailPoco.DepartmentId = voucher.DepartmentId;
                                    }

                                if (voucher.DivisionId != null)
                                    if (voucher.DivisionId > 0)
                                    {
                                        vDetailPoco.DivisionId = voucher.DivisionId;
                                    }
                                if (voucher.SectionId != null)
                                    if (voucher.SectionId > 0)
                                    {
                                        vDetailPoco.SectionId = voucher.SectionId;
                                    }
                                #endregion "Entity Assignments"

                                vDetailPoco.PreviousCredit = 0;
                                vDetailPoco.Credit = 0;
                                vDetailPoco.PreviousDebit = vDetail.Debit;
                                vDetailPoco.Debit = Convert.ToDecimal(app.FreightInAmount);

                                if (vDetailPoco.PreviousDebit != vDetailPoco.Debit && vDetailPoco.PreviousDebit > 0)
                                {
                                    vDetail.Remarks += $"VD#{vDetailPoco.VoucherDetailId} : (Adjusted Freight In from {vDetailPoco.PreviousDebit.ToString("N2")} to {vDetailPoco.Debit.ToString("N2")})";
                                }
                                voucher.Detail.Add(vDetailPoco);
                                continue;
                            }
                        }

                        if (app.VATInputAccountId != null)
                        {
                            if (vDetail.AccountId == (int)app.VATInputAccountId && isVATInputAccountExist)
                            {

                                #region "Entity Assignments"
                                if (voucher.ProviderId != null)
                                    if (voucher.ProviderId > 0)
                                    {
                                        vDetailPoco.ProviderId = voucher.ProviderId;

                                    }
                                if (voucher.CustomerId != null)
                                    if (voucher.CustomerId > 0)
                                    {
                                        vDetailPoco.CustomerId = voucher.CustomerId;
                                    }
                                if (voucher.ContactId != null)
                                    if (voucher.ContactId > 0)
                                    {
                                        vDetailPoco.ContactId = voucher.ContactId;

                                    }
                                if (voucher.ClientId != null)
                                    if (voucher.ContactId > 0)
                                    {
                                        vDetailPoco.ClientId = voucher.ClientId;
                                    }

                                if (voucher.PersonnelId != null)
                                    if (voucher.PersonnelId > 0)
                                    {
                                        vDetailPoco.PersonnelId = voucher.PersonnelId;
                                    }

                                if (voucher.MemberId != null)
                                    if (voucher.MemberId > 0)
                                    {
                                        vDetailPoco.MemberId = voucher.MemberId;
                                    }

                                if (voucher.BranchId != null)
                                    if (voucher.BranchId > 0)
                                    {
                                        vDetailPoco.BranchId = voucher.BranchId;

                                    }
                                if (voucher.SubsidiaryAccountId != null)
                                    if (voucher.SubsidiaryAccountId > 0)
                                    {
                                        vDetailPoco.SubsidiaryAccountId = (int)voucher.SubsidiaryAccountId;
                                    }

                                if (voucher.DepartmentId != null)
                                    if (voucher.DepartmentId > 0)
                                    {
                                        vDetailPoco.DepartmentId = voucher.DepartmentId;
                                    }

                                if (voucher.DivisionId != null)
                                    if (voucher.DivisionId > 0)
                                    {
                                        vDetailPoco.DivisionId = voucher.DivisionId;
                                    }
                                if (voucher.SectionId != null)
                                    if (voucher.SectionId > 0)
                                    {
                                        vDetailPoco.SectionId = voucher.SectionId;
                                    }
                                #endregion "Entity Assignments"


                                vDetailPoco.TransactionDate = voucherHeader.TransactionDate;
                                vDetailPoco.IsCancelled = false;

                                vDetailPoco.PreviousDebit = 0;// vDetail.Debit;
                                vDetailPoco.PreviousCredit = 0; // vDetail.Credit;
                                vDetailPoco.Debit = 0;
                                vDetailPoco.Credit = 0;
                                vDetailPoco.Debit = Convert.ToDecimal(app.VATInputAmount);

                                //vDetailPoco.AccountId = (int)app.VATInputAccountId;

                                if (app.AP_Remarks != null)
                                    vDetailPoco.Remarks = app.AP_Remarks;

                                if (vDetailPoco.PreviousCredit != vDetailPoco.Credit)
                                {
                                    vDetail.Remarks += $"VD#{vDetailPoco.VoucherDetailId} : (Adjusted VAT Input from {vDetailPoco.PreviousCredit.ToString("N2")} to {vDetailPoco.Credit.ToString("N2")})";
                                }

                                voucher.Detail.Add(vDetailPoco);
                                //voucher.Detail.TryAddWithoutDuplicates(creditDtl);

                                continue;

                            }
                        }

                        if (app.APConfig != null)
                        {
                            if ((vDetail.AccountId == app.APConfig.DebitAccountId && (isAPDebitAccountExist || isFreightInAccountExist)))
                            {
                                isAPAccountExist = true;

                                vDetailPoco.Debit = 0;

                                #region "Entity Assignments"
                                if (voucher.ProviderId != null)
                                    if (voucher.ProviderId > 0)
                                    {
                                        vDetailPoco.ProviderId = voucher.ProviderId;

                                    }
                                if (voucher.CustomerId != null)
                                    if (voucher.CustomerId > 0)
                                    {
                                        vDetailPoco.CustomerId = voucher.CustomerId;
                                    }
                                if (voucher.ContactId != null)
                                    if (voucher.ContactId > 0)
                                    {
                                        vDetailPoco.ContactId = voucher.ContactId;

                                    }
                                if (voucher.ClientId != null)
                                    if (voucher.ContactId > 0)
                                    {
                                        vDetailPoco.ClientId = voucher.ClientId;
                                    }

                                if (voucher.PersonnelId != null)
                                    if (voucher.PersonnelId > 0)
                                    {
                                        vDetailPoco.PersonnelId = voucher.PersonnelId;
                                    }

                                if (voucher.MemberId != null)
                                    if (voucher.MemberId > 0)
                                    {
                                        vDetailPoco.MemberId = voucher.MemberId;
                                    }

                                if (voucher.BranchId != null)
                                    if (voucher.BranchId > 0)
                                    {
                                        vDetailPoco.BranchId = voucher.BranchId;

                                    }
                                if (voucher.SubsidiaryAccountId != null)
                                    if (voucher.SubsidiaryAccountId > 0)
                                    {
                                        vDetailPoco.SubsidiaryAccountId = (int)voucher.SubsidiaryAccountId;
                                    }

                                if (voucher.DepartmentId != null)
                                    if (voucher.DepartmentId > 0)
                                    {
                                        vDetailPoco.DepartmentId = voucher.DepartmentId;
                                    }

                                if (voucher.DivisionId != null)
                                    if (voucher.DivisionId > 0)
                                    {
                                        vDetailPoco.DivisionId = voucher.DivisionId;
                                    }
                                if (voucher.SectionId != null)
                                    if (voucher.SectionId > 0)
                                    {
                                        vDetailPoco.SectionId = voucher.SectionId;
                                    }
                                #endregion "Entity Assignments"

                                vDetailPoco.TransactionDate = voucherHeader.TransactionDate;
                                vDetailPoco.IsCancelled = false;
                                vDetailPoco.PreviousDebit = vDetail.Debit;
                                vDetailPoco.PreviousCredit = vDetail.Credit;

                               
                                vDetailPoco.Debit = Convert.ToDecimal(app.TotalAmount) - (app.IsFreightOnly ? 0 : app.VATInputAmount);
                                vDetailPoco.Credit = 0;

                                if (vDetailPoco.PreviousDebit != vDetailPoco.Debit && vDetailPoco.PreviousDebit > 0)
                                {
                                    vDetail.Remarks += $"VD#{vDetailPoco.VoucherDetailId} : (Adjusted AP Debit from {vDetailPoco.PreviousDebit.ToString("N2")} to {vDetailPoco.Debit.ToString("N2")})";
                                }

                                voucher.Detail.Add(vDetailPoco);

                                continue;
                            }
                        }

                        if (Math.Abs(vDetail.Credit) > 0)
                        {

                            if (app.DiscountAccountId != null)
                            {
                                if (vDetail.AccountId == app.DiscountAccountId && isDiscountAccountExist)
                                {
                                    vDetailPoco.Debit = 0;

                                    app.TotalAmount -= Convert.ToDouble(app.Discount);

                                    #region "Entity Assignments"
                                    if (voucher.ProviderId != null)
                                        if (voucher.ProviderId > 0)
                                        {
                                            vDetailPoco.ProviderId = voucher.ProviderId;

                                        }
                                    if (voucher.CustomerId != null)
                                        if (voucher.CustomerId > 0)
                                        {
                                            vDetailPoco.CustomerId = voucher.CustomerId;
                                        }
                                    if (voucher.ContactId != null)
                                        if (voucher.ContactId > 0)
                                        {
                                            vDetailPoco.ContactId = voucher.ContactId;

                                        }
                                    if (voucher.ClientId != null)
                                        if (voucher.ContactId > 0)
                                        {
                                            vDetailPoco.ClientId = voucher.ClientId;
                                        }

                                    if (voucher.PersonnelId != null)
                                        if (voucher.PersonnelId > 0)
                                        {
                                            vDetailPoco.PersonnelId = voucher.PersonnelId;
                                        }

                                    if (voucher.MemberId != null)
                                        if (voucher.MemberId > 0)
                                        {
                                            vDetailPoco.MemberId = voucher.MemberId;
                                        }

                                    if (voucher.BranchId != null)
                                        if (voucher.BranchId > 0)
                                        {
                                            vDetailPoco.BranchId = voucher.BranchId;

                                        }
                                    if (voucher.SubsidiaryAccountId != null)
                                        if (voucher.SubsidiaryAccountId > 0)
                                        {
                                            vDetailPoco.SubsidiaryAccountId = (int)voucher.SubsidiaryAccountId;
                                        }

                                    if (voucher.DepartmentId != null)
                                        if (voucher.DepartmentId > 0)
                                        {
                                            vDetailPoco.DepartmentId = voucher.DepartmentId;
                                        }

                                    if (voucher.DivisionId != null)
                                        if (voucher.DivisionId > 0)
                                        {
                                            vDetailPoco.DivisionId = voucher.DivisionId;
                                        }
                                    if (voucher.SectionId != null)
                                        if (voucher.SectionId > 0)
                                        {
                                            vDetailPoco.SectionId = voucher.SectionId;
                                        }
                                    #endregion "Entity Assignments"


                                    vDetailPoco.PreviousCredit = vDetail.Credit;
                                    vDetailPoco.Credit = Convert.ToDecimal(app.Discount);

                                    if (vDetailPoco.PreviousCredit != vDetailPoco.Credit && vDetailPoco.PreviousCredit > 0)
                                    {
                                        vDetail.Remarks += $"VD#{vDetailPoco.VoucherDetailId} : (Adjusted Discount from {vDetailPoco.PreviousCredit.ToString("N2")} to {vDetailPoco.Credit.ToString("N2")})";
                                    }

                                    voucher.Detail.Add(vDetailPoco);

                                    continue;
                                }
                            }

                            if (app.APConfig != null)
                            {
                                if (vDetail.AccountId == app.APConfig.CreditAccountId)
                                {
                                    // vDetailPoco = XpoMapper<VoucherDetail, McREAD.GlobalClasses.cVoucherDetail>.Map(source: vDetail);

                                    // creditDtl2.VoucherId = vDetail.VoucherId;
                                    //creditDtl2.VoucherDetailId = vDetail.VoucherDetailId;

                                    vDetailPoco.Debit = 0;

                                    #region "Entity Assignments"
                                    if (voucher.ProviderId != null)
                                        if (voucher.ProviderId > 0)
                                        {
                                            vDetailPoco.ProviderId = voucher.ProviderId;

                                        }
                                    if (voucher.CustomerId != null)
                                        if (voucher.CustomerId > 0)
                                        {
                                            vDetailPoco.CustomerId = voucher.CustomerId;
                                        }
                                    if (voucher.ContactId != null)
                                        if (voucher.ContactId > 0)
                                        {
                                            vDetailPoco.ContactId = voucher.ContactId;

                                        }
                                    if (voucher.ClientId != null)
                                        if (voucher.ContactId > 0)
                                        {
                                            vDetailPoco.ClientId = voucher.ClientId;
                                        }

                                    if (voucher.PersonnelId != null)
                                        if (voucher.PersonnelId > 0)
                                        {
                                            vDetailPoco.PersonnelId = voucher.PersonnelId;
                                        }

                                    if (voucher.MemberId != null)
                                        if (voucher.MemberId > 0)
                                        {
                                            vDetailPoco.MemberId = voucher.MemberId;
                                        }

                                    if (voucher.BranchId != null)
                                        if (voucher.BranchId > 0)
                                        {
                                            vDetailPoco.BranchId = voucher.BranchId;

                                        }
                                    if (voucher.SubsidiaryAccountId != null)
                                        if (voucher.SubsidiaryAccountId > 0)
                                        {
                                            vDetailPoco.SubsidiaryAccountId = (int)voucher.SubsidiaryAccountId;
                                        }

                                    if (voucher.DepartmentId != null)
                                        if (voucher.DepartmentId > 0)
                                        {
                                            vDetailPoco.DepartmentId = voucher.DepartmentId;
                                        }

                                    if (voucher.DivisionId != null)
                                        if (voucher.DivisionId > 0)
                                        {
                                            vDetailPoco.DivisionId = voucher.DivisionId;
                                        }
                                    if (voucher.SectionId != null)
                                        if (voucher.SectionId > 0)
                                        {
                                            vDetailPoco.SectionId = voucher.SectionId;
                                        }
                                    #endregion "Entity Assignments"


                                    vDetailPoco.TransactionDate = voucherHeader.TransactionDate;

                                    //creditDtl2.VoucherId = vDetail.VoucherId;
                                    //creditDtl2.VoucherDetailId = vDetail.VoucherDetailId;
                                    //creditDtl2.TransactionDate = voucherHeader.TransactionDate;

                                    vDetailPoco.IsCancelled = false;
                                    vDetailPoco.PreviousDebit = vDetail.Debit;
                                    vDetailPoco.PreviousCredit = vDetail.Credit;

                                    vDetailPoco.Credit = Convert.ToDecimal(app.TotalAmount);// - app.VATInputAmount;
                                    //creditDtl2.AccountId = vDetail.AccountId;

                                    if (vDetail.AccountsPayableConfigId != null)
                                        vDetailPoco.AccountsPayableConfigId = vDetail.AccountsPayableConfigId;
                                    else
                                        vDetailPoco.AccountsPayableConfigId = app.APConfig.AccountsPayableConfigId;

                                    if (vDetailPoco.PreviousCredit != vDetailPoco.Credit && vDetailPoco.PreviousCredit > 0)
                                    {
                                        vDetail.Remarks += $"VD#{vDetailPoco.VoucherDetailId} : (Adjusted AP Credit from {vDetailPoco.PreviousCredit.ToString("N2")} to {vDetailPoco.Credit.ToString("N2")})";
                                    }
                                    voucher.Detail.Add(vDetailPoco);
                                    //voucher.Detail.TryAddWithoutDuplicates(creditDtl2);

                                    continue;
                                }
                            }

                            if (app.FreightInHandlingPayableAccountId != null)
                            {
                                if (vDetail.AccountId == app.FreightInHandlingPayableAccountId && isFreightInAccountAPExist)
                                {
                                    vDetailPoco.Debit = 0;

                                    #region "Entity Assignments"
                                    if (voucher.ProviderId != null)
                                        if (voucher.ProviderId > 0)
                                        {
                                            vDetailPoco.ProviderId = voucher.ProviderId;

                                        }
                                    if (voucher.CustomerId != null)
                                        if (voucher.CustomerId > 0)
                                        {
                                            vDetailPoco.CustomerId = voucher.CustomerId;
                                        }
                                    if (voucher.ContactId != null)
                                        if (voucher.ContactId > 0)
                                        {
                                            vDetailPoco.ContactId = voucher.ContactId;

                                        }
                                    if (voucher.ClientId != null)
                                        if (voucher.ContactId > 0)
                                        {
                                            vDetailPoco.ClientId = voucher.ClientId;
                                        }

                                    if (voucher.PersonnelId != null)
                                        if (voucher.PersonnelId > 0)
                                        {
                                            vDetailPoco.PersonnelId = voucher.PersonnelId;
                                        }

                                    if (voucher.MemberId != null)
                                        if (voucher.MemberId > 0)
                                        {
                                            vDetailPoco.MemberId = voucher.MemberId;
                                        }

                                    if (voucher.BranchId != null)
                                        if (voucher.BranchId > 0)
                                        {
                                            vDetailPoco.BranchId = voucher.BranchId;

                                        }
                                    if (voucher.SubsidiaryAccountId != null)
                                        if (voucher.SubsidiaryAccountId > 0)
                                        {
                                            vDetailPoco.SubsidiaryAccountId = (int)voucher.SubsidiaryAccountId;
                                        }

                                    if (voucher.DepartmentId != null)
                                        if (voucher.DepartmentId > 0)
                                        {
                                            vDetailPoco.DepartmentId = voucher.DepartmentId;
                                        }

                                    if (voucher.DivisionId != null)
                                        if (voucher.DivisionId > 0)
                                        {
                                            vDetailPoco.DivisionId = voucher.DivisionId;
                                        }
                                    if (voucher.SectionId != null)
                                        if (voucher.SectionId > 0)
                                        {
                                            vDetailPoco.SectionId = voucher.SectionId;
                                        }
                                    #endregion "Entity Assignments"


                                    vDetailPoco.TransactionDate = voucherHeader.TransactionDate;

                                    vDetailPoco.IsCancelled = false;
                                    vDetailPoco.PreviousDebit = vDetail.Debit;
                                    vDetailPoco.PreviousCredit = vDetail.Credit;

                                    vDetailPoco.Credit = Convert.ToDecimal(app.FreightInAmount);

                                    if (vDetailPoco.PreviousCredit != vDetailPoco.Credit && vDetailPoco.PreviousCredit > 0)
                                    {
                                        vDetail.Remarks += $"VD#{vDetailPoco.VoucherDetailId} : (Adjusted Freight In AP from {vDetailPoco.PreviousCredit.ToString("N2")} to {vDetailPoco.Credit.ToString("N2")})";
                                    }

                                    voucher.Detail.Add(vDetailPoco);
                                    //voucher.Detail.TryAddWithoutDuplicates(creditDtl2);

                                    continue;

                                }
                            }

                            if (app.FreightInAccountId > 0)
                            {
                                if (vDetail.AccountId == app.FreightInAccountId)
                                {
                                    vDetailPoco.Debit = 0;

                                    #region "Entity Assignments"
                                    if (voucher.ProviderId != null)
                                        if (voucher.ProviderId > 0)
                                        {
                                            vDetailPoco.ProviderId = voucher.ProviderId;

                                        }
                                    if (voucher.CustomerId != null)
                                        if (voucher.CustomerId > 0)
                                        {
                                            vDetailPoco.CustomerId = voucher.CustomerId;
                                        }
                                    if (voucher.ContactId != null)
                                        if (voucher.ContactId > 0)
                                        {
                                            vDetailPoco.ContactId = voucher.ContactId;

                                        }
                                    if (voucher.ClientId != null)
                                        if (voucher.ContactId > 0)
                                        {
                                            vDetailPoco.ClientId = voucher.ClientId;
                                        }

                                    if (voucher.PersonnelId != null)
                                        if (voucher.PersonnelId > 0)
                                        {
                                            vDetailPoco.PersonnelId = voucher.PersonnelId;
                                        }

                                    if (voucher.MemberId != null)
                                        if (voucher.MemberId > 0)
                                        {
                                            vDetailPoco.MemberId = voucher.MemberId;
                                        }

                                    if (voucher.BranchId != null)
                                        if (voucher.BranchId > 0)
                                        {
                                            vDetailPoco.BranchId = voucher.BranchId;

                                        }
                                    if (voucher.SubsidiaryAccountId != null)
                                        if (voucher.SubsidiaryAccountId > 0)
                                        {
                                            vDetailPoco.SubsidiaryAccountId = (int)voucher.SubsidiaryAccountId;
                                        }

                                    if (voucher.DepartmentId != null)
                                        if (voucher.DepartmentId > 0)
                                        {
                                            vDetailPoco.DepartmentId = voucher.DepartmentId;
                                        }

                                    if (voucher.DivisionId != null)
                                        if (voucher.DivisionId > 0)
                                        {
                                            vDetailPoco.DivisionId = voucher.DivisionId;
                                        }
                                    if (voucher.SectionId != null)
                                        if (voucher.SectionId > 0)
                                        {
                                            vDetailPoco.SectionId = voucher.SectionId;
                                        }
                                    #endregion "Entity Assignments"

                  
                                    vDetailPoco.TransactionDate = voucherHeader.TransactionDate;
                                    vDetailPoco.IsCancelled = false;
                                    vDetailPoco.PreviousDebit = vDetail.Debit;
                                    vDetailPoco.PreviousCredit = vDetail.Credit;

                                    vDetailPoco.PreviousCredit = vDetail.Credit;
                                    vDetailPoco.Credit = Convert.ToDecimal(app.FreightInAmount);

                                    if (vDetailPoco.PreviousCredit != vDetailPoco.Credit && vDetailPoco.PreviousCredit > 0)
                                    {
                                        vDetail.Remarks  += $"VD#{vDetailPoco.VoucherDetailId} : (Adjusted Freight In from {vDetailPoco.PreviousCredit.ToString("N2")} to {vDetailPoco.Credit.ToString("N2")})";
                                    }

                                    voucher.Detail.Add(vDetailPoco);
                                    //voucher.Detail.TryAddWithoutDuplicates(creditDtl2);

                                    continue;

                                }
                            }

                        }


                    }

                    if (app.APConfig != null)
                    {
                        // Add Accounts Payable Debit Entries if not exist
                        if (isAPAccountExist && !isAPDebitAccountExist)
                        {
                            vDetailPoco = new McREAD.GlobalClasses.cVoucherDetail();

                            vDetailPoco.VoucherId = voucherHeader.VoucherId;
                            vDetailPoco.Debit = 0;

                            #region "Entity Assignments"
                            if (voucher.ProviderId != null)
                                if (voucher.ProviderId > 0)
                                {
                                    vDetailPoco.ProviderId = voucher.ProviderId;

                                }
                            if (voucher.CustomerId != null)
                                if (voucher.CustomerId > 0)
                                {
                                    vDetailPoco.CustomerId = voucher.CustomerId;
                                }
                            if (voucher.ContactId != null)
                                if (voucher.ContactId > 0)
                                {
                                    vDetailPoco.ContactId = voucher.ContactId;

                                }
                            if (voucher.ClientId != null)
                                if (voucher.ContactId > 0)
                                {
                                    vDetailPoco.ClientId = voucher.ClientId;
                                }

                            if (voucher.PersonnelId != null)
                                if (voucher.PersonnelId > 0)
                                {
                                    vDetailPoco.PersonnelId = voucher.PersonnelId;
                                }

                            if (voucher.MemberId != null)
                                if (voucher.MemberId > 0)
                                {
                                    vDetailPoco.MemberId = voucher.MemberId;
                                }

                            if (voucher.BranchId != null)
                                if (voucher.BranchId > 0)
                                {
                                    vDetailPoco.BranchId = voucher.BranchId;

                                }
                            if (voucher.SubsidiaryAccountId != null)
                                if (voucher.SubsidiaryAccountId > 0)
                                {
                                    vDetailPoco.SubsidiaryAccountId = (int)voucher.SubsidiaryAccountId;
                                }

                            if (voucher.DepartmentId != null)
                                if (voucher.DepartmentId > 0)
                                {
                                    vDetailPoco.DepartmentId = voucher.DepartmentId;
                                }

                            if (voucher.DivisionId != null)
                                if (voucher.DivisionId > 0)
                                {
                                    vDetailPoco.DivisionId = voucher.DivisionId;
                                }
                            if (voucher.SectionId != null)
                                if (voucher.SectionId > 0)
                                {
                                    vDetailPoco.SectionId = voucher.SectionId;
                                }
                            #endregion "Entity Assignments"


                            vDetailPoco.PreviousDebit = 0;
                            vDetailPoco.Debit = Convert.ToDecimal(app.TotalAmount);
                            vDetailPoco.Credit = 0;

                            vDetailPoco.AccountId = Convert.ToInt32(app.APConfig.DebitAccountId);

                            
                            //voucher.Detail.Add(creditDtl);
                            voucher.Detail.TryAddWithoutDuplicates(vDetailPoco);

                            isAPDebitAccountExist = true;

                        }

                        // Add Accounts Payable Credit Entry if not exist
                        if (isAPAccountExist && !isAPCreditAccountExist)
                        {
                            vDetailPoco = new McREAD.GlobalClasses.cVoucherDetail();

                            vDetailPoco.VoucherId = voucherHeader.VoucherId;
                            vDetailPoco.Debit = 0;

                            #region "Entity Assignments"
                            if (voucher.ProviderId != null)
                                if (voucher.ProviderId > 0)
                                {
                                    vDetailPoco.ProviderId = voucher.ProviderId;

                                }
                            if (voucher.CustomerId != null)
                                if (voucher.CustomerId > 0)
                                {
                                    vDetailPoco.CustomerId = voucher.CustomerId;
                                }
                            if (voucher.ContactId != null)
                                if (voucher.ContactId > 0)
                                {
                                    vDetailPoco.ContactId = voucher.ContactId;

                                }
                            if (voucher.ClientId != null)
                                if (voucher.ContactId > 0)
                                {
                                    vDetailPoco.ClientId = voucher.ClientId;
                                }

                            if (voucher.PersonnelId != null)
                                if (voucher.PersonnelId > 0)
                                {
                                    vDetailPoco.PersonnelId = voucher.PersonnelId;
                                }

                            if (voucher.MemberId != null)
                                if (voucher.MemberId > 0)
                                {
                                    vDetailPoco.MemberId = voucher.MemberId;
                                }

                            if (voucher.BranchId != null)
                                if (voucher.BranchId > 0)
                                {
                                    vDetailPoco.BranchId = voucher.BranchId;

                                }
                            if (voucher.SubsidiaryAccountId != null)
                                if (voucher.SubsidiaryAccountId > 0)
                                {
                                    vDetailPoco.SubsidiaryAccountId = (int)voucher.SubsidiaryAccountId;
                                }

                            if (voucher.DepartmentId != null)
                                if (voucher.DepartmentId > 0)
                                {
                                    vDetailPoco.DepartmentId = voucher.DepartmentId;
                                }

                            if (voucher.DivisionId != null)
                                if (voucher.DivisionId > 0)
                                {
                                    vDetailPoco.DivisionId = voucher.DivisionId;
                                }
                            if (voucher.SectionId != null)
                                if (voucher.SectionId > 0)
                                {
                                    vDetailPoco.SectionId = voucher.SectionId;
                                }
                            #endregion "Entity Assignments"

                            vDetailPoco.PreviousDebit = 0;
                            vDetailPoco.Credit = Convert.ToDecimal(app.TotalAmount);
                            vDetailPoco.Debit = 0;

                            vDetailPoco.AccountId = Convert.ToInt32(app.APConfig.CreditAccountId);
                            vDetailPoco.AccountsPayableConfigId = app.APConfig.AccountsPayableConfigId;

                            //voucher.Detail.Add(creditDtl);
                            voucher.Detail.TryAddWithoutDuplicates(vDetailPoco);

                            isAPCreditAccountExist = true;

                        }

                    }

                    //add Discount entry, if not exist
                    if (app.DiscountAccountId != null)
                    {
                        if (app.Discount > 0 && !isDiscountAccountExist)
                        {
                            vDetailPoco = new McREAD.GlobalClasses.cVoucherDetail();

                            vDetailPoco.VoucherId = voucherHeader.VoucherId;

                            #region "Entity Assignments"
                            if (voucher.ProviderId != null)
                                if (voucher.ProviderId > 0)
                                {
                                    vDetailPoco.ProviderId = voucher.ProviderId;

                                }
                            if (voucher.CustomerId != null)
                                if (voucher.CustomerId > 0)
                                {
                                    vDetailPoco.CustomerId = voucher.CustomerId;
                                }
                            if (voucher.ContactId != null)
                                if (voucher.ContactId > 0)
                                {
                                    vDetailPoco.ContactId = voucher.ContactId;

                                }
                            if (voucher.ClientId != null)
                                if (voucher.ContactId > 0)
                                {
                                    vDetailPoco.ClientId = voucher.ClientId;
                                }

                            if (voucher.PersonnelId != null)
                                if (voucher.PersonnelId > 0)
                                {
                                    vDetailPoco.PersonnelId = voucher.PersonnelId;
                                }

                            if (voucher.MemberId != null)
                                if (voucher.MemberId > 0)
                                {
                                    vDetailPoco.MemberId = voucher.MemberId;
                                }

                            if (voucher.BranchId != null)
                                if (voucher.BranchId > 0)
                                {
                                    vDetailPoco.BranchId = voucher.BranchId;

                                }
                            if (voucher.SubsidiaryAccountId != null)
                                if (voucher.SubsidiaryAccountId > 0)
                                {
                                    vDetailPoco.SubsidiaryAccountId = (int)voucher.SubsidiaryAccountId;
                                }

                            if (voucher.DepartmentId != null)
                                if (voucher.DepartmentId > 0)
                                {
                                    vDetailPoco.DepartmentId = voucher.DepartmentId;
                                }

                            if (voucher.DivisionId != null)
                                if (voucher.DivisionId > 0)
                                {
                                    vDetailPoco.DivisionId = voucher.DivisionId;
                                }
                            if (voucher.SectionId != null)
                                if (voucher.SectionId > 0)
                                {
                                    vDetailPoco.SectionId = voucher.SectionId;
                                }
                            #endregion "Entity Assignments"

                            vDetailPoco.PreviousCredit = 0;

                            vDetailPoco.Debit = 0;

                            vDetailPoco.Credit = Convert.ToDecimal(app.Discount);

                            vDetailPoco.AccountId = (int)app.DiscountAccountId;

                            //voucher.Detail.Add(creditDtl2);
                            voucher.Detail.TryAddWithoutDuplicates(vDetailPoco);


                        }
                    }

                    //add Freight Handling Charges entry, if not exist
                    if (Enterprise.Controls.Globals.CompanyAccountSetup.FreightHandlingChargesId != null)
                    {
                        if (app.FreightInAmount > 0 && !isFreightInAccountExist)
                        {
                            vDetailPoco = new McREAD.GlobalClasses.cVoucherDetail();

                            vDetailPoco.VoucherId = voucherHeader.VoucherId;

                            #region "Entity Assignments"
                            if (voucher.ProviderId != null)
                                if (voucher.ProviderId > 0)
                                {
                                    vDetailPoco.ProviderId = voucher.ProviderId;

                                }
                            if (voucher.CustomerId != null)
                                if (voucher.CustomerId > 0)
                                {
                                    vDetailPoco.CustomerId = voucher.CustomerId;
                                }
                            if (voucher.ContactId != null)
                                if (voucher.ContactId > 0)
                                {
                                    vDetailPoco.ContactId = voucher.ContactId;

                                }
                            if (voucher.ClientId != null)
                                if (voucher.ContactId > 0)
                                {
                                    vDetailPoco.ClientId = voucher.ClientId;
                                }

                            if (voucher.PersonnelId != null)
                                if (voucher.PersonnelId > 0)
                                {
                                    vDetailPoco.PersonnelId = voucher.PersonnelId;
                                }

                            if (voucher.MemberId != null)
                                if (voucher.MemberId > 0)
                                {
                                    vDetailPoco.MemberId = voucher.MemberId;
                                }

                            if (voucher.BranchId != null)
                                if (voucher.BranchId > 0)
                                {
                                    vDetailPoco.BranchId = voucher.BranchId;

                                }
                            if (voucher.SubsidiaryAccountId != null)
                                if (voucher.SubsidiaryAccountId > 0)
                                {
                                    vDetailPoco.SubsidiaryAccountId = (int)voucher.SubsidiaryAccountId;
                                }

                            if (voucher.DepartmentId != null)
                                if (voucher.DepartmentId > 0)
                                {
                                    vDetailPoco.DepartmentId = voucher.DepartmentId;
                                }

                            if (voucher.DivisionId != null)
                                if (voucher.DivisionId > 0)
                                {
                                    vDetailPoco.DivisionId = voucher.DivisionId;
                                }
                            if (voucher.SectionId != null)
                                if (voucher.SectionId > 0)
                                {
                                    vDetailPoco.SectionId = voucher.SectionId;
                                }
                            #endregion "Entity Assignments"

                            vDetailPoco.PreviousCredit = 0;
                            vDetailPoco.Credit = 0;
                            vDetailPoco.Debit = Convert.ToDecimal(app.FreightInAmount);

                            vDetailPoco.AccountId = (int)Enterprise.Controls.Globals.CompanyAccountSetup.FreightHandlingChargesId;

                            voucher.Detail.TryAddWithoutDuplicates(vDetailPoco);

                        }
                    }

                    //add Freight Handling Payable entry, if not exist
                    if (Enterprise.Controls.Globals.CompanyAccountSetup.FreightHandlingPayableId != null)
                    {
                        if (app.FreightInAmount > 0 && !isFreightInAccountAPExist)
                        {
                            vDetailPoco = new McREAD.GlobalClasses.cVoucherDetail();

                            vDetailPoco.VoucherId = voucherHeader.VoucherId;

                            vDetailPoco.Debit = 0;

                            #region "Entity Assignments"
                            if (voucher.ProviderId != null)
                                if (voucher.ProviderId > 0)
                                {
                                    vDetailPoco.ProviderId = voucher.ProviderId;

                                }
                            if (voucher.CustomerId != null)
                                if (voucher.CustomerId > 0)
                                {
                                    vDetailPoco.CustomerId = voucher.CustomerId;
                                }
                            if (voucher.ContactId != null)
                                if (voucher.ContactId > 0)
                                {
                                    vDetailPoco.ContactId = voucher.ContactId;

                                }
                            if (voucher.ClientId != null)
                                if (voucher.ContactId > 0)
                                {
                                    vDetailPoco.ClientId = voucher.ClientId;
                                }

                            if (voucher.PersonnelId != null)
                                if (voucher.PersonnelId > 0)
                                {
                                    vDetailPoco.PersonnelId = voucher.PersonnelId;
                                }

                            if (voucher.MemberId != null)
                                if (voucher.MemberId > 0)
                                {
                                    vDetailPoco.MemberId = voucher.MemberId;
                                }

                            if (voucher.BranchId != null)
                                if (voucher.BranchId > 0)
                                {
                                    vDetailPoco.BranchId = voucher.BranchId;

                                }
                            if (voucher.SubsidiaryAccountId != null)
                                if (voucher.SubsidiaryAccountId > 0)
                                {
                                    vDetailPoco.SubsidiaryAccountId = (int)voucher.SubsidiaryAccountId;
                                }

                            if (voucher.DepartmentId != null)
                                if (voucher.DepartmentId > 0)
                                {
                                    vDetailPoco.DepartmentId = voucher.DepartmentId;
                                }

                            if (voucher.DivisionId != null)
                                if (voucher.DivisionId > 0)
                                {
                                    vDetailPoco.DivisionId = voucher.DivisionId;
                                }
                            if (voucher.SectionId != null)
                                if (voucher.SectionId > 0)
                                {
                                    vDetailPoco.SectionId = voucher.SectionId;
                                }
                            #endregion "Entity Assignments"

                            vDetailPoco.PreviousCredit = 0;

                            vDetailPoco.Credit = Convert.ToDecimal(app.FreightInAmount);

                            vDetailPoco.AccountId = (int)Enterprise.Controls.Globals.CompanyAccountSetup.FreightHandlingPayableId;

                            voucher.Detail.TryAddWithoutDuplicates(vDetailPoco);

                        }
                    }

                }
            
            }

            //if new document
            else
            {
                if (app.APAccountId > 0)
                {
                    debitDtl = new McREAD.GlobalClasses.cVoucherDetail();

                    #region "Entity Assignments"
                    if (app.ProviderId != null)
                        if (app.ProviderId > 0)
                        {
                            debitDtl.ProviderId = app.ProviderId;

                        }
                    if (app.CustomerId != null)
                        if (app.CustomerId > 0)
                        {
                            debitDtl.CustomerId = app.CustomerId;
                        }
                    if (app.ContactId != null)
                        if (app.ContactId > 0)
                        {
                            debitDtl.ContactId = app.ContactId;

                        }
                    if (app.ClientId != null)
                        if (app.ContactId > 0)
                        {
                            debitDtl.ClientId = app.ClientId;
                        }

                    if (app.PersonnelId != null)
                        if (app.PersonnelId > 0)
                        {
                            debitDtl.PersonnelId = app.PersonnelId;
                        }

                    if (app.MemberId != null)
                        if (app.MemberId > 0)
                        {
                            debitDtl.MemberId = app.MemberId;
                        }

                    if (app.BranchId != null)
                        if (app.BranchId > 0)
                        {
                            debitDtl.BranchId = app.BranchId;

                        }
                    if (app.SubsidiaryAccountId != null)
                        if (app.SubsidiaryAccountId > 0)
                        {
                            debitDtl.SubsidiaryAccountId = (int)app.SubsidiaryAccountId;
                        }

                    if (app.DepartmentId != null)
                        if (app.DepartmentId > 0)
                        {
                            debitDtl.DepartmentId = app.DepartmentId;
                        }

                    if (app.DivisionId != null)
                        if (app.DivisionId > 0)
                        {
                            debitDtl.DivisionId = app.DivisionId;
                        }
                    if (app.SectionId != null)
                        if (app.SectionId > 0)
                        {
                            debitDtl.SectionId = app.SectionId;
                        }
                    #endregion "Entity Assignments"
 
                    //debitDtl.VoucherId = app.VoucherId;
                    debitDtl.AccountId = (int)app.APAccountId;
                    debitDtl.Debit = Convert.ToDecimal(app.TotalAmount) + (app.IsFreightOnly ? 0 : app.VATInputAmount);
                                                                        //    debitDtl.Debit = app.FreightInAmount;

                    //debitDtl.AccountsReceivableId = ARTrade.AccountsReceivableId;
                    //debitDtl.AccountsPayableConfigId = app.APConfig.AccountsPayableConfigId;

                    debitDtl.TransactionDate = app.TransactionDate;

                    //voucher.Detail.Add(debitDtl);
                    voucher.Detail.TryAddWithoutDuplicates(debitDtl);


                }

                if (app.VATInputAmount > 0)
                {
                    vDetailPoco = new McREAD.GlobalClasses.cVoucherDetail();

                    #region "Entity Assignments"
                    if (app.ProviderId != null)
                        if (app.ProviderId > 0)
                        {
                            vDetailPoco.ProviderId = app.ProviderId;

                        }
                    if (app.CustomerId != null)
                        if (app.CustomerId > 0)
                        {
                            vDetailPoco.CustomerId = app.CustomerId;
                        }
                    if (app.ContactId != null)
                        if (app.ContactId > 0)
                        {
                            vDetailPoco.ContactId = app.ContactId;

                        }
                    if (app.ClientId != null)
                        if (app.ContactId > 0)
                        {
                            vDetailPoco.ClientId = app.ClientId;
                        }

                    if (app.PersonnelId != null)
                        if (app.PersonnelId > 0)
                        {
                            vDetailPoco.PersonnelId = app.PersonnelId;
                        }

                    if (app.MemberId != null)
                        if (app.MemberId > 0)
                        {
                            vDetailPoco.MemberId = app.MemberId;
                        }

                    if (app.BranchId != null)
                        if (app.BranchId > 0)
                        {
                            vDetailPoco.BranchId = app.BranchId;

                        }
                    if (app.SubsidiaryAccountId != null)
                        if (app.SubsidiaryAccountId > 0)
                        {
                            vDetailPoco.SubsidiaryAccountId = (int)app.SubsidiaryAccountId;
                        }

                    if (app.DepartmentId != null)
                        if (app.DepartmentId > 0)
                        {
                            vDetailPoco.DepartmentId = app.DepartmentId;
                        }

                    if (app.DivisionId != null)
                        if (app.DivisionId > 0)
                        {
                            vDetailPoco.DivisionId = app.DivisionId;
                        }
                    if (app.SectionId != null)
                        if (app.SectionId > 0)
                        {
                            vDetailPoco.SectionId = app.SectionId;
                        }
                    #endregion "Entity Assignments"


                    //creditDtl.VoucherId = app.VoucherId;
                    vDetailPoco.AccountId = (int)app.VATInputAccountId;
                    vDetailPoco.Credit = Convert.ToDecimal(app.VATInputAmount);
                    if (app.VAT_InputRemarks != null)
                        vDetailPoco.Remarks = app.VAT_InputRemarks;
                    //  creditDtl.AccountsReceivableId = ARTrade.AccountsReceivableId;
                    //creditDtl.AccountsReceivableConfigId = app.APConfig.AccountsReceivableConfigId;

                    vDetailPoco.TransactionDate = app.TransactionDate;

                    //voucher.Detail.Add(creditDtl2);
                    voucher.Detail.TryAddWithoutDuplicates(vDetailPoco);

                }

                if (app.FreightInAmount > 0)
                {
                    if (app.APAccountId != app.FreightInAccountId)
                    {
                        debitDtl = new McREAD.GlobalClasses.cVoucherDetail();

                        #region "Entity Assignments"
                        if (app.ProviderId != null)
                            if (app.ProviderId > 0)
                            {
                                debitDtl.ProviderId = app.ProviderId;

                            }
                        if (app.CustomerId != null)
                            if (app.CustomerId > 0)
                            {
                                debitDtl.CustomerId = app.CustomerId;
                            }
                        if (app.ContactId != null)
                            if (app.ContactId > 0)
                            {
                                debitDtl.ContactId = app.ContactId;

                            }
                        if (app.ClientId != null)
                            if (app.ContactId > 0)
                            {
                                debitDtl.ClientId = app.ClientId;
                            }

                        if (app.PersonnelId != null)
                            if (app.PersonnelId > 0)
                            {
                                debitDtl.PersonnelId = app.PersonnelId;
                            }

                        if (app.MemberId != null)
                            if (app.MemberId > 0)
                            {
                                debitDtl.MemberId = app.MemberId;
                            }

                        if (app.BranchId != null)
                            if (app.BranchId > 0)
                            {
                                debitDtl.BranchId = app.BranchId;

                            }
                        if (app.SubsidiaryAccountId != null)
                            if (app.SubsidiaryAccountId > 0)
                            {
                                debitDtl.SubsidiaryAccountId = (int)app.SubsidiaryAccountId;
                            }

                        if (app.DepartmentId != null)
                            if (app.DepartmentId > 0)
                            {
                                debitDtl.DepartmentId = app.DepartmentId;
                            }

                        if (app.DivisionId != null)
                            if (app.DivisionId > 0)
                            {
                                debitDtl.DivisionId = app.DivisionId;
                            }
                        if (app.SectionId != null)
                            if (app.SectionId > 0)
                            {
                                debitDtl.SectionId = app.SectionId;
                            }
                        #endregion "Entity Assignments"

                        debitDtl.AccountId = (int)Enterprise.Controls.Globals.CompanyAccountSetup.FreightHandlingChargesId;
                        debitDtl.Debit = Convert.ToDecimal(app.FreightInAmount);

                        debitDtl.TransactionDate = app.TransactionDate;

                        //voucher.Detail.Add(debitDtl);
                        voucher.Detail.TryAddWithoutDuplicates(debitDtl);

                    }

                    vDetailPoco = new McREAD.GlobalClasses.cVoucherDetail();

                    //creditDtl.VoucherId = app.VoucherId;
                    vDetailPoco.AccountId = (int)(int)Enterprise.Controls.Globals.CompanyAccountSetup.FreightHandlingPayableId;
                    vDetailPoco.Credit = Convert.ToDecimal(app.FreightInAmount);

                    #region "Entity Assignments"
                    if (app.ProviderId != null)
                        if (app.ProviderId > 0)
                        {
                            vDetailPoco.ProviderId = app.ProviderId;

                        }
                    if (app.CustomerId != null)
                        if (app.CustomerId > 0)
                        {
                            vDetailPoco.CustomerId = app.CustomerId;
                        }
                    if (app.ContactId != null)
                        if (app.ContactId > 0)
                        {
                            vDetailPoco.ContactId = app.ContactId;

                        }
                    if (app.ClientId != null)
                        if (app.ContactId > 0)
                        {
                            vDetailPoco.ClientId = app.ClientId;
                        }

                    if (app.PersonnelId != null)
                        if (app.PersonnelId > 0)
                        {
                            vDetailPoco.PersonnelId = app.PersonnelId;
                        }

                    if (app.MemberId != null)
                        if (app.MemberId > 0)
                        {
                            vDetailPoco.MemberId = app.MemberId;
                        }

                    if (app.BranchId != null)
                        if (app.BranchId > 0)
                        {
                            vDetailPoco.BranchId = app.BranchId;

                        }
                    if (app.SubsidiaryAccountId != null)
                        if (app.SubsidiaryAccountId > 0)
                        {
                            vDetailPoco.SubsidiaryAccountId = (int)app.SubsidiaryAccountId;
                        }

                    if (app.DepartmentId != null)
                        if (app.DepartmentId > 0)
                        {
                            vDetailPoco.DepartmentId = app.DepartmentId;
                        }

                    if (app.DivisionId != null)
                        if (app.DivisionId > 0)
                        {
                            vDetailPoco.DivisionId = app.DivisionId;
                        }
                    if (app.SectionId != null)
                        if (app.SectionId > 0)
                        {
                            vDetailPoco.SectionId = app.SectionId;
                        }
                    #endregion "Entity Assignments"
      
                    vDetailPoco.TransactionDate = app.TransactionDate;

                    //if (app.VAT_InputRemarks != null)
                    //    creditDtl.Remarks = app.VAT_InputRemarks;

                    //creditDtl.AccountsReceivableId = ARTrade.AccountsReceivableId;
                    //creditDtl.AccountsReceivableConfigId = app.ARConfig.AccountsReceivableConfigId;

                    //voucher.Detail.Add(creditDtl);
                    voucher.Detail.TryAddWithoutDuplicates(vDetailPoco);


                }

                if (!app.IsFreightOnly)
                {
                    if (app.APConfig != null)
                    {
                        vDetailPoco = new McREAD.GlobalClasses.cVoucherDetail();

                        //creditDtl.VoucherId = app.VoucherId;
                        vDetailPoco.AccountId = app.APConfig.CreditAccountId;
                        vDetailPoco.Credit = Convert.ToDecimal(app.TotalAmount);// + Convert.ToDecimal(app.VATInputAmount);

                        #region "Entity Assignments"
                        if (app.ProviderId != null)
                            if (app.ProviderId > 0)
                            {
                                vDetailPoco.ProviderId = app.ProviderId;

                            }
                        if (app.CustomerId != null)
                            if (app.CustomerId > 0)
                            {
                                vDetailPoco.CustomerId = app.CustomerId;
                            }
                        if (app.ContactId != null)
                            if (app.ContactId > 0)
                            {
                                vDetailPoco.ContactId = app.ContactId;

                            }
                        if (app.ClientId != null)
                            if (app.ContactId > 0)
                            {
                                vDetailPoco.ClientId = app.ClientId;
                            }

                        if (app.PersonnelId != null)
                            if (app.PersonnelId > 0)
                            {
                                vDetailPoco.PersonnelId = app.PersonnelId;
                            }

                        if (app.MemberId != null)
                            if (app.MemberId > 0)
                            {
                                vDetailPoco.MemberId = app.MemberId;
                            }

                        if (app.BranchId != null)
                            if (app.BranchId > 0)
                            {
                                vDetailPoco.BranchId = app.BranchId;

                            }
                        if (app.SubsidiaryAccountId != null)
                            if (app.SubsidiaryAccountId > 0)
                            {
                                vDetailPoco.SubsidiaryAccountId = (int)app.SubsidiaryAccountId;
                            }

                        if (app.DepartmentId != null)
                            if (app.DepartmentId > 0)
                            {
                                vDetailPoco.DepartmentId = app.DepartmentId;
                            }

                        if (app.DivisionId != null)
                            if (app.DivisionId > 0)
                            {
                                vDetailPoco.DivisionId = app.DivisionId;
                            }
                        if (app.SectionId != null)
                            if (app.SectionId > 0)
                            {
                                vDetailPoco.SectionId = app.SectionId;
                            }
                        #endregion "Entity Assignments"

                        vDetailPoco.TransactionDate = app.TransactionDate;

                        //creditDtl.AccountsReceivableId = ARTrade.AccountsReceivableId;
                        //creditDtl.AccountsReceivableConfigId = app.ARConfig.AccountsReceivableConfigId;

                        if (app.AP_Remarks != null)
                            vDetailPoco.Remarks = app.AP_Remarks;

                        //voucher.Detail.Add(creditDtl);
                        voucher.Detail.TryAddWithoutDuplicates(vDetailPoco);

                    }
                }


            }

            voucherHeader = Globals.GenerateVoucher(voucher, session: session);

            return voucherHeader;
        }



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
            this.xpDataViewProvider1.LoadData();
            this.xpDataViewPersonnel1.LoadData();
            this.xpDataViewAPConfig1.LoadData();
            this.DocCode = Enterprise.Controls.DocumentTypeCodes.AccountsPayableDocumentCode;
            // providerTableAdapter.Fill(enterpriseDataset.Provider);
            // accountsPayableConfigTableAdapter.Fill(enterpriseDataset.AccountsPayableConfig);

            if (xpDataViewAPConfig1.Count == 1)
            {
                currentAPTrade = new AccountsPayableTrade();
                apConfig = new AccountsPayableConfig();
                apConfig = apConfig.Load(Convert.ToInt32(this.xpDataViewAPConfig1[0]["AccountsPayableConfigId"]));
                this.lookUpEditAPAccountId.EditValue = apConfig.DebitAccountId;
                if (Provider != null)
                {
                    //  currentAPTrade = currentAPTrade.GetUnPaidAccountsPayableTradeByProviderIdAndAccountId(Provider.ProviderId, Convert.ToInt32(apConfig.CreditAccountId));
                    this.layoutControlItemAPAccountName.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Never;
                }
            }
            else
            {
                this.layoutControlItemAPAccountName.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Always;
                this.layoutControlItemAPAccountName.Enabled = true;
            }

            dateEditTransactionDate.EditValue = DateTime.Now;
        }

        private void xctlAREntry_Load(object sender, EventArgs e)
        {
            this.xctlNameType1.SetDefaultNameClass("supplier");
            LoadRef();
        }

        private void lookUpEditAPAccountId_EditValueChanged(object sender, EventArgs e)
        {
            var lok = sender as LookUpEdit;
            currentAPTrade = new AccountsPayableTrade();
            apConfig = new AccountsPayableConfig();
            apConfig = AccountsPayableConfig.GetByDebitAccountId(Convert.ToInt32(lok.EditValue));
            if (Provider!=null)
                currentAPTrade = AccountsPayableTrade.GetUnPaidByProviderIdAndAccountId(Provider.ProviderId, Convert.ToInt32(apConfig.DebitAccountId), hostBranchId: Enterprise.Controls.Globals.DefaultBranch.BranchId);
        }


        public bool IsValid()
        {
            if (textEditReferenceDoc.Text == string.Empty)
            {
                MessageBox.Show("Please supply Reference#");
                return false;
            }
            if (lookUpEditAPAccountId.EditValue == null)
            {
                MessageBox.Show("No Account Selected");
                return false;
            }
            if (lookUpEditProvider.EditValue == null && !this.xctlNameType1.IsEntitySelected)
            {
                  MessageBox.Show("No Supplier Selected");
              
                return false;
            }
            if (textEditAmount.EditValue == null)
            {
                MessageBox.Show("No Amount");
                return false;
            }
            if (Convert.ToDateTime(dateEditTransactionDate.EditValue) == DateTime.MinValue )
            {
                MessageBox.Show("No Transaction Date supplied");
                return false;
            }
            return true;
        }

        public bool ClearEntries()
        {
            textEditReferenceDoc.EditValue =null;

          //  lookUpEditProvider.EditValue = null;

            //lookUpEditAPAccountId.EditValue == null)

            textEditAmount.EditValue = null;

            dateEditTransactionDate.EditValue = DateTime.MinValue;

            return true;
        }
        public void RestoreLayout(XtraForm frm, bool IsRestoreFromCommon = false)
        {
            McREAD.Utilities.CFunctions.RestoreLayoutFromXML(frm, ref this.layoutControlAPEntry, HomeFolder: Enterprise.Controls.Globals.SettingsFolder, IsRestoreFromCommon: IsRestoreFromCommon);

        }
        public void RestoreLayout(string frmName, bool IsRestoreFromCommon = false)
        {
            McREAD.Utilities.CFunctions.RestoreLayoutFromXML(frmName, ref this.layoutControlAPEntry, HomeFolder: Enterprise.Controls.Globals.SettingsFolder, IsRestoreFromCommon: IsRestoreFromCommon);
               
            this.xctlNameType1.RestoreLayout(frmName, IsRestoreFromCommon: IsRestoreFromCommon);
        }
        public void SaveLayout(string frmName, bool IsSaveToCommon = false)
        {
            McREAD.Utilities.CFunctions.SaveLayoutToXML(frmName, this.layoutControlAPEntry, HomeFolder: Enterprise.Controls.Globals.SettingsFolder, IsSaveToCommon: IsSaveToCommon);
            this.xctlNameType1.SaveLayout(frmName, IsSaveToCommon: IsSaveToCommon);
        }

        public void SaveLayout(XtraForm frm, bool IsSaveToCommon = false)
        {
            McREAD.Utilities.CFunctions.SaveLayoutToXML(frm, this.layoutControlAPEntry, HomeFolder: Enterprise.Controls.Globals.SettingsFolder, IsSaveToCommon: IsSaveToCommon);

        }
    
    public void LoadAPTrade(int apTradeId)
        {
            AccountsPayableTrade apTrade = AccountsPayableTrade.GetByAccountsPayableTradeId(apTradeId);

            lookUpEditProvider.EditValue = apTrade.ProviderId;
            dateEditTransactionDate.EditValue = apTrade.TransactionDate;
            textEditAmount.EditValue = apTrade.Amount;
            //textEditParticulars.EditValue=apTrade.r
            dateEditDueDate.EditValue = apTrade.DueDate;
            textEditReferenceDoc.EditValue = apTrade.Reference;
           // lookUpEditAPAccountId.EditValue = apTrade.AccountId;
          
        }

        private void xctlNameType1_OnBranchSelectedEvent(object sender, EventArgs e)
        {
            this.Customer = null;
            this.Member = null;
            this.Personnel = null;
            this.Contact = null;
            this.Provider = null;

            ContactInfo BranchAddress;

            if (this.xctlNameType1.BranchId != null)
            {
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
                    if (xpCollectionAPConfig != null)
                        if (xpCollectionAPConfig.Count == 1)
                        {
                            foreach (AccountsPayableConfig item in xpCollectionAPConfig)
                            {
                                // CurrentAPTrade = new AccountsPayableTrade();
                                APTradeList = AccountsPayableTrade.GetByBranchIdAndAccountId(Branch.BranchId, Convert.ToInt32(item.CreditAccountId), hostBranchId: Enterprise.Controls.Globals.DefaultBranch.BranchId);
                                apConfig = item;
                                lookUpEditAPAccountId.Enabled = false;
                            }

                        }

                    RaiseOnBranchSelectedEvent();
                }
            }

        }

        private void xctlNameType1_OnContactSelectedEvent(object sender, EventArgs e)
        {

            this.Customer = null;
            this.Member = null;
            this.Branch = null;
            this.Personnel = null;
            this.Provider = null;

            ContactInfo ContactAddress;

            if (this.xctlNameType1.ContactId != null)
            {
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
                    if (xpCollectionAPConfig != null)
                        if (xpCollectionAPConfig.Count == 1)
                        {
                            foreach (AccountsPayableConfig item in xpCollectionAPConfig)
                            {
                                // CurrentAPTrade = new AccountsPayableTrade();
                                APTradeList = AccountsPayableTrade.GetByContactIdAndAccountId(Contact.ContactId, Convert.ToInt32(item.CreditAccountId));
                                apConfig = item;
                                lookUpEditAPAccountId.Enabled = false;
                            }

                        }

                    RaiseOnContactSelectedEvent();
                }
            }

        }

        private void xctlNameType1_OnCustomerSelectedEvent(object sender, EventArgs e)
        {
            this.Member = null;
            this.Branch = null;
            this.Personnel = null;
            this.Contact = null;
            this.Provider = null;


            ContactInfo CustomerAddress;

            if (this.xctlNameType1.CustomerId != null)
            {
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
                    if (xpCollectionAPConfig != null)
                        if (xpCollectionAPConfig.Count == 1)
                        {
                            foreach (AccountsPayableConfig item in xpCollectionAPConfig)
                            {
                                // CurrentAPTrade = new AccountsPayableTrade();
                                APTradeList = AccountsPayableTrade.GetAccountsPayablesTradeByCustomerIdAndAccountId(Customer.CustomerId, Convert.ToInt32(item.CreditAccountId), hostBranchId: Enterprise.Controls.Globals.DefaultBranch.BranchId);
                                apConfig = item;
                                lookUpEditAPAccountId.Enabled = false;
                            }

                        }

                    RaiseOnCustomerSelectedEvent();
                }
            }

        }

        private void xctlNameType1_OnMemberSelectedEvent(object sender, EventArgs e)
        {
            this.Customer = null;
            this.Branch = null;
            this.Personnel = null;
            this.Contact = null;
            this.Provider = null;

            ContactInfo MemberAddress;

            if (this.xctlNameType1.MemberId != null)
            {
                Member = Types.Generated.XPO.Coop.Member.GetByMemberId(Convert.ToInt32(this.xctlNameType1.MemberId));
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
                    if (xpCollectionAPConfig != null)
                        if (xpCollectionAPConfig.Count == 1)
                        {
                            foreach (AccountsPayableConfig item in xpCollectionAPConfig)
                            {
                                // CurrentAPTrade = new AccountsPayableTrade();
                                APTradeList = AccountsPayableTrade.GetByMemberIdAndAccountId(Member.MemberId, Convert.ToInt32(item.CreditAccountId));
                                apConfig = item;
                                lookUpEditAPAccountId.Enabled = false;
                            }

                        }

                    RaiseOnMemberSelectedEvent();
                }
            }

        }

        private void xctlNameType1_OnPersonnelSelectedEvent(object sender, EventArgs e)
        {
            this.Customer = null;
            this.Member = null;
            this.Branch = null;
            this.Contact = null;
            this.Provider = null;

            ContactInfo PersonnelAddress;

            if (this.xctlNameType1.PersonnelId != null)
            {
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
                    if (xpCollectionAPConfig != null)
                        if (xpCollectionAPConfig.Count == 1)
                        {
                            foreach (AccountsPayableConfig item in xpCollectionAPConfig)
                            {
                                // CurrentAPTrade = new AccountsPayableTrade();
                                APTradeList = AccountsPayableTrade.GetByPersonnelIdAndAccountId(Personnel.PersonnelId, Convert.ToInt32(item.CreditAccountId));
                                apConfig = item;
                                lookUpEditAPAccountId.Enabled = false;
                            }

                        }

                    RaiseOnPersonnelSelectedEvent();
                }
            }

        }

        private void xctlNameType1_OnProviderSelectedEvent(object sender, EventArgs e)
        {
            this.Customer = null;
            this.Member = null;
            this.Branch = null;
            this.Personnel = null;
            this.Contact = null;

            ContactInfo ProviderAddress;

            if (this.xctlNameType1.ProviderId != null)
            {
                Provider = Provider.GetByProviderId(Convert.ToInt32(this.xctlNameType1.ProviderId));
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
                                // CurrentAPTrade = new AccountsPayableTrade();
                                APTradeList = AccountsPayableTrade.GetByProviderIdAndAccountId(Provider.ProviderId, Convert.ToInt32(item.CreditAccountId), hostBranchId: Enterprise.Controls.Globals.DefaultBranch.BranchId);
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
            this.xctlNameType1.SetDefaultNameClass(classname.ToLower());
        }

        private void textEditReferenceDoc_Validating(object sender, System.ComponentModel.CancelEventArgs e)
        {
            e.Cancel = false;
            TextEdit txt = sender as TextEdit;
            if (txt.EditValue != null )
            {
                ICollection<VoucherHeaderView> docLog = VoucherHeaderView.GetByDocCodeAndReferenceDoc(this.DocCode,txt.EditValue.ToString(), IsIncludeCancelled: false);
                if (docLog != null)
                    if (docLog.Count > 0)
                    {
                        string rem = "";
                        foreach (VoucherHeaderView vw in docLog)
                        {
                            if (!vw.IsCancelled)
                                rem += (rem != string.Empty ? ", " : "") + vw.DocNo + " ";
                        }
                        if (rem != string.Empty)
                        {
                            e.Cancel = true;
                            MessageBox.Show("Reference indicated already used by " + rem);
                        }
                        else
                            e.Cancel = false;
                    }
            }
        }
    }
}
