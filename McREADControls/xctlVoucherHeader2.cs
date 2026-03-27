using System;
using Enterprise.Types.GeneratedTypes.XPO;
using DevExpress.XtraEditors;
using DevExpress.Xpo ;
using System.Xml;
using System.Drawing;
using System.Windows.Forms;
using System.Text;
using DevExpress.XtraGrid.Views.Grid;
using Enterprise.Controls.Helpers;
using McREAD.Utilities;
using Enterprise.Types.Generated.XPO.Coop;
using DevExpress.Utils.Menu;
using Enterprise.Types.Generated.XPO.Database;
using Enterprise.Controls.DerivedClasses;

namespace Enterprise.Controls
{
    public partial class xctlVoucherHeader2 : Enterprise.Controls.DerivedClasses.McControl
    {

        public xctlVoucherHeader2()
        {
            InitializeComponent();
            this.layoutControl.SetLayoutControlDefaultOptions();

        }


        Customer customer;
        Contact contact;
        Personnel personnel;
        Branch branch;
        Enterprise.Types.Generated.XPO.Coop.Member member;
        Provider provider;
        SubsidiaryAccount subsidiaryAccount;



        public int? lastProviderId
        { get; set; }
        public int? lastBranchId
        { get; set; }
        public int? lastPersonnelId
        { get; set; }
        public int? lastCustomerId
        { get; set; }
        public int? lastContactId
        { get; set; }
        public int? lastSubsidiaryAccountId
        { get; set; }
        public int? lastMemberId
        { get; set; }
        public int? lastClientId
        { get; set; }
        public int? SubsidiaryAccountId { get; set; }

        public SubsidiaryAccount SubsidiaryAccount
        {
            get { return subsidiaryAccount; }
            set
            {
                subsidiaryAccount = value;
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

        public Customer Customer
        {
            get { return customer; }
            set
            {
                customer = value;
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


        public Enterprise.Types.Generated.XPO.Coop.Member Member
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

        public Client Client
        {
            get;
            set;
        }


        public bool IsEditMode
        {
            get;
            set;
        }

        public int? BranchId
        {
            get { return _BranchId; }
            set
            {
                _BranchId = value;
            }
        }


        public bool IsAccountInitialization
        {
            get { return _IsAccountInitialization; }
            set
            {
                _IsAccountInitialization = value;
            }
        }

        public int? CreditAccountId
        {
            get; set;
        }

        public VoucherHeader ReferenceVoucherHeader
        {
            get;
            set;
        }
        public DocumentInfoView ReferenceVoucherDocumentInfo
        {
            get;
            set;
        }

        public VoucherHeaderView ReferenceVoucherHeaderInfo
        {
            get;
            set;
        }

        // Declare the delegate (if using non-generic pattern).
        public delegate void OnTransactionDateChangedEventHandler(object sender, EventArgs e);

        // Declare the event.
        public event OnTransactionDateChangedEventHandler OnTransactionDateChangedEvent;

        // Wrap the event in a protected virtual method
        // to enable derived classes to raise the event.
        protected virtual void RaiseOnTransactionDateChangedEvent()
        {
            // Raise the event by using the () operator.
            if (OnTransactionDateChangedEvent != null)
                OnTransactionDateChangedEvent(this, new EventArgs());
        }

        EntitySelectionDialogEventArgs eventArgs = null;
        // Declare the delegate (if using non-generic pattern).
        public delegate void OnCustomerSelectedEventHandler(object sender, EntitySelectionDialogEventArgs e);

        // Declare the event.
        public event OnCustomerSelectedEventHandler OnCustomerSelectedEvent;

        // Wrap the event in a protected virtual method
        // to enable derived classes to raise the event.
        protected virtual void RaiseOnCustomerSelectedEvent()
        {
            // Raise the event by using the () operator.
            if (OnCustomerSelectedEvent != null)
                OnCustomerSelectedEvent(this, eventArgs);
        }
        public delegate void OnContactSelectedEventHandler(object sender, EntitySelectionDialogEventArgs e);

        // Declare the event.
        public event OnContactSelectedEventHandler OnContactSelectedEvent;

        // Wrap the event in a protected virtual method
        // to enable derived classes to raise the event.
        protected virtual void RaiseOnContactSelectedEvent()
        {
            // Raise the event by using the () operator.
            if (OnContactSelectedEvent != null)
                OnContactSelectedEvent(this, eventArgs);
        }
        public delegate void OnPersonnelSelectedEventHandler(object sender, EntitySelectionDialogEventArgs e);

        // Declare the event.
        public event OnPersonnelSelectedEventHandler OnPersonnelSelectedEvent;

        // Wrap the event in a protected virtual method
        // to enable derived classes to raise the event.
        protected virtual void RaiseOnPersonnelSelectedEvent()
        {
            // Raise the event by using the () operator.
            if (OnPersonnelSelectedEvent != null)
                OnPersonnelSelectedEvent(this, eventArgs);
        }
        // Declare the delegate (if using non-generic pattern).
        public delegate void OnProviderSelectedEventHandler(object sender, EntitySelectionDialogEventArgs e);

        // Declare the event.
        public event OnProviderSelectedEventHandler OnProviderSelectedEvent;

        // Wrap the event in a protected virtual method
        // to enable derived classes to raise the event.
        protected virtual void RaiseOnProviderSelectedEvent()
        {
            // Raise the event by using the () operator.
            if (OnProviderSelectedEvent != null)
                OnProviderSelectedEvent(this, eventArgs);
        }
        public delegate void OnClientSelectedEventHandler(object sender, EntitySelectionDialogEventArgs e);

        // Declare the event.
        public event OnClientSelectedEventHandler OnClientSelectedEvent;

        // Wrap the event in a protected virtual method
        // to enable derived classes to raise the event.
        protected virtual void RaiseOnClientSelectedEvent()
        {
            // Raise the event by using the () operator.
            if (OnClientSelectedEvent != null)
                OnClientSelectedEvent(this, eventArgs);
        }


        public delegate void OnMemberSelectedEventHandler(object sender, EntitySelectionDialogEventArgs e);

        // Declare the event.
        public event OnMemberSelectedEventHandler OnMemberSelectedEvent;

        // Wrap the event in a protected virtual method
        // to enable derived classes to raise the event.
        protected virtual void RaiseOnMemberSelectedEvent()
        {
            // Raise the event by using the () operator.
            if (OnMemberSelectedEvent != null)
                OnMemberSelectedEvent(this, eventArgs);
        }
        // Declare the delegate (if using non-generic pattern).
        public delegate void OnBranchSelectedEventHandler(object sender, EntitySelectionDialogEventArgs e);

        // Declare the event.
        public event OnBranchSelectedEventHandler OnBranchSelectedEvent;

        // Wrap the event in a protected virtual method
        // to enable derived classes to raise the event.
        protected virtual void RaiseOnBranchSelectedEvent()
        {
            // Raise the event by using the () operator.
            if (OnBranchSelectedEvent != null)
                OnBranchSelectedEvent(this, eventArgs);
        }

        // Declare the delegate (if using non-generic pattern).
        public delegate void OnSubsidiaryAccountSelectedEventHandler(object sender, EntitySelectionDialogEventArgs e);

        // Declare the event.
        public event OnSubsidiaryAccountSelectedEventHandler OnSubsidiaryAccountSelectedEvent;

        // Wrap the event in a protected virtual method
        // to enable derived classes to raise the event.
        protected virtual void RaiseOnSubsidiaryAccountSelectedEvent()
        {
            // Raise the event by using the () operator.
            if (OnSubsidiaryAccountSelectedEvent != null)
                OnSubsidiaryAccountSelectedEvent(this, eventArgs);
        }


        public delegate void OnVoucherIdSelectedEventHandler(object sender, EventArgs e);

        // Declare the event.
        public event OnVoucherIdSelectedEventHandler OnVoucherIdSelectedEvent;

        // Wrap the event in a protected virtual method
        // to enable derived classes to raise the event.
        protected virtual void RaiseOnVoucherIdSelectedEvent()
        {
            // Raise the event by using the () operator.
            if (OnVoucherIdSelectedEvent != null)
                OnVoucherIdSelectedEvent(this, new EventArgs());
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


        public DocumentType docType
        {
            get;
            set;
        }

        public VoucherHeader VoucherHeader
        {
            get;
            set;
        }
        public JournalHeader JournalHeader
        {
            get;
            set;
        }
        public int? TransactionId
        {
            get;
            set;
        }

        public DateTime TransactionDate
        {
            get;
            set;
        }

        public string DocCode
        {
            get;
            set;
        }

        public int? ContactId
        {
            get { return _ContactId; }
            set
            {
                _ContactId = value;
                if (Convert.ToInt32(lookUpEditContact.EditValue) != Convert.ToInt32(value))
                    lookUpEditContact.EditValue = value;

            }
        }

        public int? CustomerId
        {
            get { return _CustomerId; }
            set
            {
                _CustomerId = value;
                if (Convert.ToInt32(value) != 0)
                    if (Convert.ToInt32(lookUpEditCustomer.EditValue) != Convert.ToInt32(value))
                        lookUpEditCustomer.EditValue = value;

            }
        }

        public int? PersonnelId
        {
            get { return _PersonnelId; }
            set
            {
                _PersonnelId = value;
                if (Convert.ToInt32(lookUpEditPersonnel.EditValue) != Convert.ToInt32(value))
                    lookUpEditPersonnel.EditValue = value;

            }
        }

        public int? ProviderId
        {
            get { return _ProviderId; }
            set
            {
                _ProviderId = value;
                if (Convert.ToInt32(lookUpEditProvider.EditValue) != Convert.ToInt32(value))
                    lookUpEditProvider.EditValue = value;

            }
        }

        public string VoucherHeaderName
        {
            get;
            set;
        }

        public int? VoucherId
        {
            get;
            set;
        }

        // Fields...
        Bank bankSelected;
        private int? _ProviderId;
        private int? _PersonnelId;
        private int? _ContactId;
        private int? _CustomerId;
        private CompanyAccountingSetup _CompanyAccountingSetup;
        private string _DocReference;
        private int? _BranchId;
        private int? _CostCenterId;
        private bool _IsAccountInitialization = false;
        private int? _ClientId;


        public int? ClientId
        {
            get { return _ClientId; }
            set
            {
                _ClientId = value;
            }
        }

        public int? DocumentId
        {
            get;
            set;
        }

        public string DocNo
        {
            get;
            set;
        }


        public string DocReference
        {
            get { return _DocReference; }
            set
            {
                _DocReference = value;
            }
        }

        public Company Company
        {
            get;
            set;
        }


        public CompanyAccountingSetup CompanyAccountingSetup
        {
            get { return _CompanyAccountingSetup; }
            set
            {
                _CompanyAccountingSetup = value;
            }
        }


        //private void buttonEdit1_ButtonClick(object sender, DevExpress.XtraEditors.Controls.ButtonPressedEventArgs e)
        //{
        //    if (e.Button.Kind == DevExpress.XtraEditors.Controls.ButtonPredefines.Plus)
        //    {
        //        if (this.radioGroupNameType.EditValue.ToString() == "Supplier")
        //        {
        //            xfrmProvider xfrm = new xfrmProvider();
        //            xfrm.ShowDialog();

        //        }

        //    }
        //}

        private void radioGroupNameType_EditValueChanged(object sender, EventArgs e)
        {
            this.lookUpEditContact.Enabled = false;
            this.lookUpEditCustomer.Enabled = false;
            this.lookUpEditPersonnel.Enabled = false;
            this.lookUpEditProvider.Enabled = false;

            if (this.radioGroupNameType.EditValue.ToString().ToLower() == "contact")
            {
                this.lookUpEditContact.Enabled = true;
                this.CustomerId = null;
                this.PersonnelId = null;
                this.ProviderId = null;
                this.xctlEntityType1.SetDefaultNameClass("Contact");
                //this.xctEntityType1.SetCustomerId(Convert.ToInt32(SalesHeader.CustomerId));


            }

            if (this.radioGroupNameType.EditValue.ToString().ToLower() == "customer")
            {
                this.lookUpEditCustomer.Enabled = true;
                this.ContactId = null;
                this.PersonnelId = null;
                this.ProviderId = null;
                this.xctlEntityType1.SetDefaultNameClass("Customer");

            }
            if (this.radioGroupNameType.EditValue.ToString().ToLower() == "personnel")
            {
                this.lookUpEditPersonnel.Enabled = true;
                this.ContactId = null;
                this.CustomerId = null;
                this.ProviderId = null;
                this.xctlEntityType1.SetDefaultNameClass("Personnel");

            }
            if (this.radioGroupNameType.EditValue.ToString().ToLower() == "provider" || this.radioGroupNameType.EditValue.ToString().ToLower() == "supplier")
            {
                this.lookUpEditProvider.Enabled = true;
                this.ContactId = null;
                this.PersonnelId = null;
                this.CustomerId = null;
                this.xctlEntityType1.SetDefaultNameClass("Supplier");

            }
            if (this.radioGroupNameType.EditValue.ToString().ToLower() == "provider" || this.radioGroupNameType.EditValue.ToString().ToLower() == "supplier")
            {
                this.lookUpEditProvider.Enabled = true;
                this.ContactId = null;
                this.PersonnelId = null;
                this.CustomerId = null;
                this.xctlEntityType1.SetDefaultNameClass("Supplier");

            }
        }

        private Personnel loggedPersonnel; //=new Personnel();
        public int? HostBranchId
        {
            get;
            set;
        }
        private void xctlVoucherHeader_Load(object sender, EventArgs e)
        {
            if (!this.IsInDesignMode())
            {
                LoadDocInfo();
                this.xpDataViewBranch1.LoadData();
                loggedPersonnel = Enterprise.Controls.Globals.LoggedPersonnel;

                if (HostBranchId == 0 || HostBranchId == null)
                    HostBranchId = Globals.DefaultBranch.BranchId;

                // HostBranchId = Convert.ToInt32(Enterprise.Controls.Globals.DefaultBranch.BranchId);
                this.lookUpEditPreparedBy.Properties.DataSource = Enterprise.Controls.Globals.PersonnelLookUp;
                this.lookUpEditPreparedBy.EditValue = loggedPersonnel.PersonnelId;

                // branchId = Convert.ToInt32(Enterprise.Controls.Globals.DefaultBranch.BranchId);
                //docType = new DocumentType();
                if (Enterprise.Controls.Globals.LoggedPersonnel.AccountIsRoaming)
                {
                    this.xpDataViewCostCenter.WhereClause = "IsActive=1";
                }
                else
                {
                    this.xpDataViewCostCenter.WhereClause = "IsActive=1 AND BranchId=" + HostBranchId;

                }
                LoadCostCenter();
                if (xpDataViewCostCenter.Count == 0)
                {
                    ///this.layoutControlItemCostCenter.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Never;
                   // this.lookUpEditCostCenter.Visible = false;
                }
                else
                {
                    this.layoutControlItemCostCenter.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Always;
                    //if (this.xpDataViewCostCenter.Count == 1)
                    //{
                    //    CostCenterId = Convert.ToInt32(this.xpDataViewCostCenter[0]["CostCenterId"]);
                    //    this.lookUpEditCostCenter.EditValue = CostCenterId;
                    //}

                }
                //    this.xpDataViewProviders1.LoadData();
                //    this.xpDataViewBranch1.LoadData();

                this.lookUpEditBranch.EditValue = HostBranchId;

                string strSQL = "SELECT " + McREAD.Utilities.MoreFunctions.GetFields(this.xpDataViewSourceFund, "SubsidiaryAccount.") + " FROM SubsidiaryAccount INNER JOIN ChartOfAccount ON SubsidiaryAccount.AccountId=ChartOfAccount.AccountId  WHERE ChartOfAccount.IsCashAccount=1";
                this.xpDataViewSourceFund.LoadData(new Session().ExecuteQuery(strSQL));

                // SubsidiaryAccount subsidiary = SubsidiaryAccount.GetBySubsidiaryAccountId(Convert.ToInt32(sndr.EditValue));

                //this.providerTableAdapter.Fill(this.enterpriseDataset.Provider);
                //this.customerTableAdapter.FillByBranchId(this.enterpriseDataset.Customer, branchId);
                //this.personnelViewTableAdapter.Fill(this.enterpriseDataset.PersonnelView);
                //this.contactViewTableAdapter.Fill(this.enterpriseDataset.ContactView);
                //docType.DocCode = this.DocCode;
                // this.dateEditTransactionDate.EditValue = DateTime.Now;
                //  DocumentType docTyp = new DocumentType();
                //  this.lookUpEditDocNo.Properties.NullText = docTyp.GetNextDocNo(this.DocCode);
                // this.lookUpEditDocNo.Properties.NullText = docTyp.GetNextDocNo(this.DocCode);
                GetNextDocNo();
                if (this.DocCode != null)
                {
                    this.documentInfoViewTableAdapter.Connection = Globals.DefaultSqlConnection;
                    this.documentInfoViewTableAdapter.FillByDocCode(this.enterpriseDataset.DocumentInfoView, this.DocCode);
                }
                // this.xpDataViewChartOfAccount1.LoadData();
                // this.lookUpEditSourceFundAccountId.Properties.ReadOnly = true;
            }
        }
        //public void LoadHeaderDocs()
        //{
        //    //this.DocCode = Enterprise.Controls.DocumentTypeCodes.CheckVoucherDocumentCode;
        //    //DocumentType docTyp = new DocumentType();
        //    //this.lookUpEdit1.Properties.NullText = docTyp.GetNextDocNo(this.DocCode);

        //}

        public void LoadDocInfo()
        {
            //this.documentInfoViewTableAdapter.Fill(this.enterpriseDataset.DocumentInfoView);
            if (HostBranchId == 0 || HostBranchId == null)
                HostBranchId = Globals.DefaultBranch.BranchId;

            this.xpDataViewDocumentInfo.WhereClause = $"HostBranchId={HostBranchId}";
            this.xpDataViewDocumentInfo.LoadData();
        }

        public void GetActiveBranchCompanyAccountingSetup()
        {
            CompanyAccountingSetup = Enterprise.Controls.Globals.CompanyAccountSetup;

            //XPCollection companies = new XPCollection(new Session(), typeof(Company));
            //foreach (Company company in companies)
            //{
            //    Company = company;
            //    CompanyAccountingSetup = new CompanyAccountingSetup();
            //    CompanyAccountingSetup = CompanyAccountingSetup.Load(Company.CompanyId);
            //}

            //companies = null;
        }

        public void GetNextDocNo()
        {
            this.docType = new DocumentType();
            DocumentType doctype = new DocumentType();
            BranchDocumentCounter branchDocCounter = new BranchDocumentCounter();
            doctype.DocCode = this.DocCode;
            this.docType.DocCode = this.DocCode;
            if (HostBranchId == 0 || HostBranchId == null)
                HostBranchId = Globals.DefaultBranch.BranchId;
            string assignedDocNo = branchDocCounter.GetNextDocNo(this.DocCode, Convert.ToInt32(HostBranchId));

            string nextDocNo = docType.GetNextDocNo(ref doctype);
            if (lookUpEditDocNo.EditValue == null)
                this.lookUpEditDocNo.Properties.NullText = assignedDocNo;
            else
                this.lookUpEditDocNo.Text = assignedDocNo;
            if (textEditDocNo.EditValue == null)
                this.textEditDocNo.Properties.NullText = assignedDocNo;
            else
                this.textEditDocNo.Text = assignedDocNo;
            this.layoutControlItemCurrentDocNo.Text = this.DocCode + " No:";
            this.layoutControlItemDocNo.Text = this.DocCode + " No:";
            if (!this.IsEditMode)
            {
                this.dateEditTransactionDate.EditValue = DateTime.Now;
                this.textEditDocReference.EditValue = doctype.GetNextDocReference();
            }
        }

        private void lookUpEditSupplier_EditValueChanged(object sender, EventArgs e)
        {
            SearchLookUpEdit lok = sender as SearchLookUpEdit;
            if (lok.EditValue != null)
                if (Convert.ToInt32(lok.EditValue) > 0)
                {
                    this.ProviderId = Convert.ToInt32(lok.EditValue);
                    this.VoucherHeaderName = lok.Text;
                    if (this.VoucherHeaderName == "")
                    {
                        Provider provider = new Provider();
                        provider = provider.Load(Convert.ToInt32(this.ProviderId));
                        this.VoucherHeaderName = provider.ProviderName;
                    }
                    eventArgs = new EntitySelectionDialogEventArgs();
                    eventArgs.ProviderId = this.ProviderId;


                    if (lastProviderId != null)
                    {
                        if (!lastProviderId.Equals(this.ProviderId))
                        {
                            lastProviderId = this.ProviderId;
                            RaiseOnProviderSelectedEvent();
                        }
                    }
                    else
                    {
                        lastProviderId = this.ProviderId;

                        RaiseOnProviderSelectedEvent();
                    }
                }
        }

        private void lookUpEditCustomer_EditValueChanged(object sender, EventArgs e)
        {
            SearchLookUpEdit lok = sender as SearchLookUpEdit;
            if (lok.EditValue != null)
                if (Convert.ToInt32(lok.EditValue) > 0)
                {
                    string lokval = lok.EditValue.ToString();
                    if (lok.EditValue != null)
                        if (char.IsDigit(lokval, 0))
                        {
                            this.CustomerId = Convert.ToInt32(lok.EditValue);

                            this.VoucherHeaderName = lok.Text;

                            if (this.VoucherHeaderName == "")
                            {
                                Customer custo = new Customer();
                                custo = custo.Load(Convert.ToInt32(this.CustomerId));
                                this.VoucherHeaderName = custo.CustomerName;
                                //             
                            }
                            else
                                if (this.VoucherHeaderName.ToString().ToLower().Contains("walk-in"))
                                this.layoutControlItemName.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Always;
                            else
                                this.layoutControlItemName.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Never;

                            eventArgs = new EntitySelectionDialogEventArgs();
                            eventArgs.CustomerId = this.CustomerId;
                            RaiseOnCustomerSelectedEvent();
                        }
                }

        }

        private void lookUpEditContact_EditValueChanged(object sender, EventArgs e)
        {
            SearchLookUpEdit lok = sender as SearchLookUpEdit;
            if (lok.EditValue != null)
                if (Convert.ToInt32(lok.EditValue) > 0)
                {
                    this.ContactId = Convert.ToInt32(lok.EditValue);
                    this.VoucherHeaderName = lok.Text;
                    if (this.VoucherHeaderName == "")
                    {
                        Contact contact = new Contact();
                        contact = contact.Load(Convert.ToInt32(this.ContactId));
                        this.VoucherHeaderName = contact.ContactName;
                    }
                    eventArgs = new EntitySelectionDialogEventArgs();
                    eventArgs.ContactId = this.ContactId;
                    RaiseOnContactSelectedEvent();
                }

        }

        private void lookUpEditPersonnel_EditValueChanged(object sender, EventArgs e)
        {
            SearchLookUpEdit lok = sender as SearchLookUpEdit;
            if (lok.EditValue != null)
                if (Convert.ToInt32(lok.EditValue) > 0)
                {
                    this.PersonnelId = Convert.ToInt32(lok.EditValue);
                    this.VoucherHeaderName = lok.Text;
                    if (this.VoucherHeaderName == "")
                    {
                        Personnel personnel = new Personnel();
                        personnel = personnel.Load(Convert.ToInt32(this.PersonnelId));
                        this.VoucherHeaderName = personnel.PersonName;
                    }
                    eventArgs = new EntitySelectionDialogEventArgs();
                    eventArgs.PersonnelId = this.PersonnelId;
                    RaiseOnPersonnelSelectedEvent();
                }

        }

        public double TotalAmount
        {
            get;
            set;
        }

        public string Particulars
        {
            get;
            set;
        }


        public int? CostCenterId
        {
            get { return _CostCenterId; }
            set
            {
                _CostCenterId = value;
            }
        }



        //public VoucherHeader Save(string actionTaken, bool isValidated, int? transactionId = null, Session session = null)
        //{
        //    if (session == null)
        //        session = new Session();

        //    DocumentLog docLog = new DocumentLog(session);
        //    TransactionLog transLog = new TransactionLog(session);
        //    Personnel pers = Enterprise.Controls.Globals.LoggedPersonnel;

        //    if (branchId == null || branchId == 0)
        //        branchId = Globals.DefaultBranch.BranchId;

        //    if (this.textEditDocReference.EditValue != null)
        //        this.DocumentId = docLog.GetNextDocNo(this.DocCode, Convert.ToInt32(Globals.LoggedPersonnel.PersonnelId), this.TransactionDate, Convert.ToInt32(branchId), session, currentSeries, this.textEditDocReference.EditValue.ToString());
        //    else
        //        this.DocumentId = docLog.GetNextDocNo(this.DocCode, Convert.ToInt32(Globals.LoggedPersonnel.PersonnelId), this.TransactionDate, Convert.ToInt32(branchId), session, currentSeries);

        //    if (transactionId == null || transactionId == 0)
        //    {
        //        transLog.GetTransactionLogId(Convert.ToInt32(Globals.LoggedPersonnel.PersonnelId), this.TransactionDate, Convert.ToString(docLog.DocNo) + "  " + Convert.ToString(this.TotalAmount), actionTaken, hostBranch: Globals.DefaultBranch);
        //        this.TransactionId = transLog.TransactionId;
        //    }
        //    else
        //        this.TransactionId = transactionId;

        //    this.VoucherHeader = new VoucherHeader(session);

        //    if (this.VoucherId > 0)
        //        this.VoucherHeader = VoucherHeader.Load(Convert.ToInt32(this.VoucherId));

        //    this.VoucherHeader.TransactionDate = this.TransactionDate;
        //    VoucherHeader.DatePrepared = DateTime.Now;
        //    VoucherHeader.DocumentId = Convert.ToInt32(this.DocumentId);

        //    if (this.CustomerId > 0)
        //    {
        //        VoucherHeader.CustomerId = this.CustomerId;
        //        if (this.VoucherHeaderName == "")
        //        {
        //            Customer custo = new Customer(session);
        //            custo = custo.Load(Convert.ToInt32(this.CustomerId));
        //            this.VoucherHeaderName = custo.CustomerName;
        //        }
        //    }
        //    if (this.ContactId > 0)
        //    {
        //        VoucherHeader.ContactId = this.ContactId;
        //        if (this.VoucherHeaderName == "")
        //        {
        //            Contact contact = new Contact(session);
        //            contact = contact.Load(Convert.ToInt32(this.ContactId));
        //            this.VoucherHeaderName = contact.ContactName;
        //        }
        //    }
        //    if (this.ProviderId > 0)
        //    {
        //        VoucherHeader.ProviderId = this.ProviderId;
        //        if (this.VoucherHeaderName == "")
        //        {
        //            Provider provider = new Provider(session);
        //            provider = provider.Load(Convert.ToInt32(this.ProviderId));
        //            this.VoucherHeaderName = provider.ProviderName;
        //        }
        //    }
        //    if (this.ClientId > 0)
        //    {
        //        VoucherHeader.MemberId = this.ClientId;
        //        if (this.VoucherHeaderName == "")
        //        {
        //            Client client = new Client(session);
        //            client = client.Load(Convert.ToInt32(this.ClientId));
        //            this.VoucherHeaderName = client.ClientName;
        //        }
        //    }
        //    if (this.PersonnelId > 0)
        //    {
        //        VoucherHeader.PersonnelId = this.PersonnelId;
        //        if (this.VoucherHeaderName == "")
        //        {
        //            Personnel personnel = new Personnel(session);
        //            personnel = personnel.Load(Convert.ToInt32(this.PersonnelId));
        //            this.VoucherHeaderName = personnel.PersonName;
        //        }
        //    }

        //    if (this.Particulars != null)
        //        VoucherHeader.Particulars = this.Particulars;

        //    VoucherHeader.Name = this.VoucherHeaderName;
        //    VoucherHeader.PreparedBy = pers.Username;
        //    VoucherHeader.VoucherNumber = docLog.DocNo;
        //    VoucherHeader.TransactionId = Convert.ToInt32(this.TransactionId);
        //    VoucherHeader.IsValidated = isValidated;
        //    if (isValidated)
        //        VoucherHeader.IsApproved = true;
        //    VoucherHeader.IsCancelled = false;
        //    VoucherHeader.CostCenterId = this.CostCenterId;
        //    VoucherHeader.DocReference = this.DocReference;
        //    VoucherHeader.Save();
        //    this.VoucherId = VoucherHeader.VoucherId;

        //    //if (isValidated)
        //    //{
        //    //    JournalHeader journalHeader = new JournalHeader();
        //    //    journalHeader.DocumentId = voucherHeader.DocumentId;
        //    //    journalHeader.TransactionId = this.TransactionId;
        //    //    journalHeader.TransactionDate = voucherHeader.TransactionDate;
        //    //    journalHeader.VoucherId = voucherHeader.VoucherId;
        //    //    journalHeader.Name = voucherHeader.Name;
        //    //    if (voucherHeader.Particulars != "")
        //    //        journalHeader.Particulars = voucherHeader.Particulars;
        //    //    journalHeader.IsCancelled = false;
        //    //    journalHeader.CostCenterId= voucherHeader.CostCenterId ;
        //    //    journalHeader.Save();

        //    //    this.JournalHeader = journalHeader;

        //    //    voucherHeader.JournalHeaderId = journalHeader.JournalHeaderId;
        //    //    voucherHeader.IsApproved = true;
        //    //    voucherHeader.DateOfApproval = DateTime.Now;
        //    //    voucherHeader.ApprovedBy = pers.PersonnelId;
        //    //    voucherHeader.Save();
        //    //}

        //    // this.VoucherHeader = voucherHeader;
        //    return VoucherHeader;

        //}


        public VoucherHeader Save(string actionTaken, bool isValidated, int? transactionId = null, Session session = null, string forcedDocNo = null)
        {
            if (session == null)
                session = new Session();

            DocumentLog docLog = new DocumentLog(session);
            TransactionLog transLog = new TransactionLog(session);
            Personnel pers = Enterprise.Controls.Globals.LoggedPersonnel;

            if (HostBranchId == null || HostBranchId == 0)
                HostBranchId = Globals.DefaultBranch.BranchId;

            if (this.DocumentId == null || this.DocumentId==0)
            {
                if (this.textEditDocReference.EditValue != null)
                    this.DocumentId = docLog.GetNextDocNo(this.DocCode, Convert.ToInt32(Globals.LoggedPersonnel.PersonnelId), this.TransactionDate, Convert.ToInt32(HostBranchId), session, currentSeries, this.textEditDocReference.EditValue.ToString(), ForcedDocNo: forcedDocNo);
                else
                    this.DocumentId = docLog.GetNextDocNo(this.DocCode, Convert.ToInt32(Globals.LoggedPersonnel.PersonnelId), this.TransactionDate, Convert.ToInt32(HostBranchId), session, currentSeries, ForcedDocNo: forcedDocNo);
            }

            if (transactionId == null || transactionId == 0)
            {
                transLog.GetTransactionLogId(Convert.ToInt32(Globals.LoggedPersonnel.PersonnelId), this.TransactionDate, Convert.ToString(docLog.DocNo) + "  " + Convert.ToString(this.TotalAmount), actionTaken, hostBranch: HostBranchId == Globals.DefaultBranch.BranchId ? Globals.DefaultBranch : Branch.GetByBranchId((int)HostBranchId), MACAddress: Enterprise.Controls.Globals.System_MAC_Address, documentId: this.DocumentId);
                this.TransactionId = transLog.TransactionId;
            }
            else
                this.TransactionId = transactionId;


            if (this.VoucherId != null)
                if (this.VoucherHeader != null)
                    this.VoucherHeader = VoucherHeader.Load(Convert.ToInt32(this.VoucherId));

            if (this.VoucherHeader == null)
                this.VoucherHeader = new VoucherHeader(session);

            this.VoucherHeader.TransactionDate = this.TransactionDate;
            VoucherHeader.DatePrepared = DateTime.Now;
            VoucherHeader.DocumentId = Convert.ToInt32(this.DocumentId);

            this.VoucherHeaderName = this.xctlEntityType1.VoucherHeaderName;
            this.VoucherHeaderName = this.xctlEntityType1.VoucherHeaderName;

            if (this.CustomerId > 0)
            {
                VoucherHeader.CustomerId = this.CustomerId;
                if (string.IsNullOrEmpty(VoucherHeaderName))
                {
                    Customer custo = new Customer(session);
                    custo = custo.Load(Convert.ToInt32(this.CustomerId));
                    this.VoucherHeaderName = custo.CustomerName;
                }
            }
            if (this.ContactId > 0)
            {
                VoucherHeader.ContactId = this.ContactId;
                if (string.IsNullOrEmpty(VoucherHeaderName))
                {
                    Contact contact = new Contact(session);
                    contact = contact.Load(Convert.ToInt32(this.ContactId));
                    this.VoucherHeaderName = contact.ContactName;
                }
            }
            if (this.BranchId > 0)
            {
                VoucherHeader.BranchId = this.BranchId;
                if (string.IsNullOrEmpty(VoucherHeaderName))
                {
                    // Branch Branch = new Branch(session);
                    Branch = Branch.GetByBranchId(Convert.ToInt32(this.BranchId));
                    this.VoucherHeaderName = Branch.BranchName;
                }
            }
            if (this.ProviderId > 0)
            {
                VoucherHeader.ProviderId = this.ProviderId;
                if (string.IsNullOrEmpty(VoucherHeaderName))
                {
                    Provider provider = new Provider(session);
                    provider = provider.Load(Convert.ToInt32(this.ProviderId));
                    this.VoucherHeaderName = provider.ProviderName;
                }
            }

            if (this.ClientId > 0)
            {
                VoucherHeader.ClientId = this.ClientId;
                if (string.IsNullOrEmpty(VoucherHeaderName))
                {
                    Client client = new Client(session);
                    client = client.Load(Convert.ToInt32(this.ClientId));
                    this.VoucherHeaderName = client.ClientName;
                }
            }

            if (this.MemberId > 0)
            {
                VoucherHeader.MemberId = this.MemberId;
                if (string.IsNullOrEmpty(VoucherHeaderName))
                {
                    Member client = Member.GetByMemberId(Convert.ToInt32(this.MemberId));
                    this.VoucherHeaderName = client.MemberName;
                }
            }

            if (this.PersonnelId > 0)
            {
                VoucherHeader.PersonnelId = this.PersonnelId;
                if (string.IsNullOrEmpty(VoucherHeaderName))
                {
                    Personnel personnel = new Personnel(session);
                    personnel = personnel.Load(Convert.ToInt32(this.PersonnelId));
                    this.VoucherHeaderName = personnel.PersonName;
                }
            }

            if (this.SubsidiaryAccountId > 0)
            {
                VoucherHeader.SubsidiaryAccountId = this.SubsidiaryAccountId;
                if (string.IsNullOrEmpty(VoucherHeaderName))
                {
                    SubsidiaryAccount subSidiaryAccount = SubsidiaryAccount.GetBySubsidiaryAccountId(Convert.ToInt32(this.SubsidiaryAccountId), session: session);
                    // personnel = personnel.Load(Convert.ToInt32(this.SubsidiaryAccountId));
                    this.VoucherHeaderName = subSidiaryAccount.AccountName;
                }
            }

            if (this.DepartmentId != null)
            {
                VoucherHeader.DepartmentId = this.DepartmentId;

                var entity = Department.GetByDepartmentId(Convert.ToInt32(this.DepartmentId), session: session);
                this.VoucherHeaderName = entity.DepartmentName;
            }

            if (this.DivisionId != null)
            {
                VoucherHeader.DivisionId = this.DivisionId;

                var entity = Division.GetByDivisionId(Convert.ToInt32(this.DivisionId), session: session);
                this.VoucherHeaderName = entity.DivisionName;
            }

            if (this.SectionId != null)
            {
                VoucherHeader.SectionId = this.SectionId;

                var entity = Section.GetBySectionId(Convert.ToInt32(this.SectionId), session: session);
                this.VoucherHeaderName = entity.SectionName;
            }

            if (this.Particulars != null)
                VoucherHeader.Particulars = this.Particulars;

            VoucherHeader.Name = this.VoucherHeaderName;
            VoucherHeader.PreparedBy = pers.Username;
            VoucherHeader.VoucherNumber = docLog.DocNo;
            VoucherHeader.TransactionId = Convert.ToInt32(this.TransactionId);
            VoucherHeader.IsValidated = isValidated;

            if (isValidated)
            {
                VoucherHeader.IsApproved = true;
                VoucherHeader.StatusId = Convert.ToByte(Enterprise.Types.Enum.DocumentStatusActionTaken.Approved);
            }
            else
                VoucherHeader.StatusId = Convert.ToByte(Enterprise.Types.Enum.DocumentStatusActionTaken.Pending);


            VoucherHeader.IsCancelled = false;
            VoucherHeader.CostCenterId = this.CostCenterId == 0 ? null : this.CostCenterId;
            VoucherHeader.DocReference = this.DocReference;
            VoucherHeader.TotalAmount = Convert.ToDecimal(this.TotalAmount);
            VoucherHeader.HostBranchId = HostBranchId;
            VoucherHeader.IsForLiquidation = this.checkEditIsForLiquidation.Checked;
            if (ReferenceVoucherDocumentInfo != null)
                VoucherHeader.ReferenceDocumentId = ReferenceVoucherDocumentInfo.DocumentId;
            VoucherHeader.Save();
            VoucherHeader.Reload();

            this.VoucherId = VoucherHeader.VoucherId;

            //if (isValidated)
            //{
            //    JournalHeader journalHeader = new JournalHeader();
            //    journalHeader.DocumentId = voucherHeader.DocumentId;
            //    journalHeader.TransactionId = this.TransactionId;
            //    journalHeader.TransactionDate = voucherHeader.TransactionDate;
            //    journalHeader.VoucherId = voucherHeader.VoucherId;
            //    journalHeader.Name = voucherHeader.Name;
            //    if (voucherHeader.Particulars != "")
            //        journalHeader.Particulars = voucherHeader.Particulars;
            //    journalHeader.IsCancelled = false;
            //    journalHeader.CostCenterId= voucherHeader.CostCenterId ;
            //    journalHeader.Save();

            //    this.JournalHeader = journalHeader;

            //    voucherHeader.JournalHeaderId = journalHeader.JournalHeaderId;
            //    voucherHeader.IsApproved = true;
            //    voucherHeader.DateOfApproval = DateTime.Now;
            //    voucherHeader.ApprovedBy = pers.PersonnelId;
            //    voucherHeader.Save();
            //}

            // this.VoucherHeader = voucherHeader;
            return VoucherHeader;

        }

        public VoucherHeader Save(VoucherHeader VoucherHeader, string actionTaken, bool isValidated = false, int? transactionId = null, Session session = null)
        {
            if (session == null)
                session = new Session();

            DocumentLog docLog = new DocumentLog(session);
            docLog = docLog.Load(Convert.ToInt32(this.VoucherHeader.DocumentId));
            if (docLog != null)
            {
                if (Enterprise.Controls.Globals.LoggedPersonnel != null)
                    if (Enterprise.Controls.Globals.LoggedPersonnel.PersonnelId > 0)
                        docLog.CreatedBy = Enterprise.Controls.Globals.LoggedPersonnel.PersonnelId;

                docLog.Save();
                docLog.Reload();
            }
            TransactionLog transLog = new TransactionLog(session);
            Personnel pers = this.Tag as Personnel;
            // this.DocumentId = docLog.GetNextDocNo(this.DocCode, Convert.ToInt32(pers.PersonnelId), this.TransactionDate);
            if (transactionId == null)
            {
                transLog.GetTransactionLogId(Convert.ToInt32(Enterprise.Controls.Globals.LoggedPersonnel.PersonnelId), this.TransactionDate, Convert.ToString(docLog.DocNo) + "  " + Convert.ToString(this.TotalAmount), actionTaken, hostBranch: Branch.GetByBranchId((int)HostBranchId), MACAddress: Enterprise.Controls.Globals.System_MAC_Address, documentId: docLog.DocumentId);
                this.TransactionId = transLog.TransactionId;
            }
            else
            {
                if (this.TransactionId != transactionId)
                    this.TransactionId = transactionId;
            }
            //VoucherHeader VoucherHeader = new VoucherHeader();
            VoucherHeader.TransactionDate = this.TransactionDate;
            VoucherHeader.DatePrepared = DateTime.Now;
            // VoucherHeader.DocumentId = Convert.ToInt32(this.DocumentId);
            if (this.CustomerId > 0)
            {
                VoucherHeader.CustomerId = this.CustomerId;
                if (string.IsNullOrEmpty(VoucherHeaderName))
                {
                    //Customer custo = new Customer(session);
                    //custo = custo.Load(Convert.ToInt32(this.CustomerId));
                    this.VoucherHeaderName = this.xctlEntityType1.VoucherHeaderName;
                }
            }
            if (this.ContactId > 0)
            {
                VoucherHeader.ContactId = this.ContactId;
                if (string.IsNullOrEmpty(VoucherHeaderName))
                {
                    Contact contact = new Contact(session);
                    contact = contact.Load(Convert.ToInt32(this.ContactId));
                    this.VoucherHeaderName = contact.ContactName;
                }
            }
            if (this.ProviderId > 0)
            {
                VoucherHeader.ProviderId = this.ProviderId;
                if (string.IsNullOrEmpty(VoucherHeaderName))
                {
                    Provider provider = new Provider(session);
                    provider = provider.Load(Convert.ToInt32(this.ProviderId));
                    this.VoucherHeaderName = provider.ProviderName;
                }
            }
            if (this.ClientId > 0)
            {
                VoucherHeader.ClientId = this.ClientId;
                if (string.IsNullOrEmpty(VoucherHeaderName))
                {
                    Client client = new Client(session);
                    client = client.Load(Convert.ToInt32(this.ClientId));
                    this.VoucherHeaderName = client.ClientName;
                }
            }
            if (this.MemberId > 0)
            {
                VoucherHeader.MemberId = this.MemberId;
                if (string.IsNullOrEmpty(VoucherHeaderName))
                {
                    Member client = Member.GetByMemberId(Convert.ToInt32(this.MemberId));
                    this.VoucherHeaderName = client.MemberName;
                }
            }
            if (this.PersonnelId > 0)
            {
                VoucherHeader.PersonnelId = this.PersonnelId;
                if (string.IsNullOrEmpty(VoucherHeaderName))
                {
                    Personnel personnel = new Personnel(session);
                    personnel = personnel.Load(Convert.ToInt32(this.PersonnelId));
                    this.VoucherHeaderName = personnel.PersonName;
                }
            }
            if (this.SubsidiaryAccountId > 0)
            {
                VoucherHeader.SubsidiaryAccountId = this.SubsidiaryAccountId;
                if (string.IsNullOrEmpty(VoucherHeaderName))
                {
                    SubsidiaryAccount subSidiaryAccount = SubsidiaryAccount.GetBySubsidiaryAccountId(Convert.ToInt32(this.SubsidiaryAccountId), session: session);
                    // personnel = personnel.Load(Convert.ToInt32(this.SubsidiaryAccountId));
                    this.VoucherHeaderName = subSidiaryAccount.AccountName;
                }
            }

            if (this.BranchId > 0)
            {
                VoucherHeader.BranchId = this.BranchId;
                if (string.IsNullOrEmpty(VoucherHeaderName))
                {
                    // Branch Branch = new Branch(session);
                    Branch = Branch.GetByBranchId(Convert.ToInt32(this.BranchId));
                    this.VoucherHeaderName = Branch.BranchName;
                }
            }


            if (this.DepartmentId != null)
            {
               VoucherHeader.DepartmentId = this.DepartmentId;

                var entity = Department.GetByDepartmentId(Convert.ToInt32(this.DepartmentId), session: session);
               this.VoucherHeaderName = entity.DepartmentName;
            }

            if (this.DivisionId != null)
            {
               VoucherHeader.DivisionId = this.DivisionId;

                var entity = Division.GetByDivisionId(Convert.ToInt32(this.DivisionId), session: session);
               this.VoucherHeaderName = entity.DivisionName;
            }

            if (this.SectionId != null)
            {
               VoucherHeader.SectionId = this.SectionId;

                var entity = Section.GetBySectionId(Convert.ToInt32(this.SectionId), session: session);
                this.VoucherHeaderName = entity.SectionName;
            }

            if (this.Particulars != null)
                VoucherHeader.Particulars = this.Particulars;

            VoucherHeader.Name = this.VoucherHeaderName;
            var preparedBy = Personnel.GetByPersonnelId(Convert.ToInt32(this.lookUpEditPreparedBy.EditValue));
            VoucherHeader.PreparedBy = preparedBy.Username == null ? preparedBy.PersonName : preparedBy.Username;
            VoucherHeader.VoucherNumber = docLog.DocNo;
            VoucherHeader.TransactionId = Convert.ToInt32(this.TransactionId);
            VoucherHeader.IsValidated = isValidated;
            VoucherHeader.IsCancelled = false;
            VoucherHeader.CostCenterId = this.CostCenterId;
            VoucherHeader.DocReference = this.DocReference;
            VoucherHeader.TotalAmount = Convert.ToDecimal(this.TotalAmount);

            if (Convert.ToInt32(VoucherHeader.HostBranchId) == 0)
                VoucherHeader.HostBranchId = Enterprise.Controls.Globals.DefaultBranch.BranchId;
            else
                VoucherHeader.HostBranchId = HostBranchId;
            // VoucherHeader.StatusId = Convert.ToByte(Enterprise.Types.Enum.DocumentStatusActionTaken.Pending);


            if (isValidated)
            {
                VoucherHeader.IsApproved = true;
                VoucherHeader.StatusId = Convert.ToByte(Enterprise.Types.Enum.DocumentStatusActionTaken.Approved);
            }
            else
                VoucherHeader.StatusId = Convert.ToByte(Enterprise.Types.Enum.DocumentStatusActionTaken.Pending);

            VoucherHeader.Save();
            VoucherHeader.Reload();
            this.VoucherId = VoucherHeader.VoucherId;

            //if (isValidated)
            //{
            //    JournalHeader journalHeader = new JournalHeader();
            //    journalHeader.DocumentId = VoucherHeader.DocumentId;
            //    journalHeader.TransactionId = this.TransactionId;
            //    journalHeader.TransactionDate = VoucherHeader.TransactionDate;
            //    journalHeader.VoucherId = VoucherHeader.VoucherId;
            //    journalHeader.Name = VoucherHeader.Name;
            //    if (VoucherHeader.Particulars != "")
            //        journalHeader.Particulars = VoucherHeader.Particulars;
            //    journalHeader.IsCancelled = false;
            //    journalHeader.Save();

            //    this.JournalHeader = journalHeader;

            //    VoucherHeader.JournalHeaderId = journalHeader.JournalHeaderId;
            //    VoucherHeader.Save();
            //}

            //this.VoucherHeader = VoucherHeader;
            return VoucherHeader;

        }


        //public VoucherHeader Save(VoucherHeader VoucherHeader, string actionTaken, bool isValidated = false, int? transactionId = null)
        //{
        //    DocumentLog docLog = new DocumentLog();
        //    docLog = docLog.Load(Convert.ToInt32(this.VoucherHeader.DocumentId));
        //    TransactionLog transLog = new TransactionLog();
        //    Personnel pers = this.Tag as Personnel;
        //    // this.DocumentId = docLog.GetNextDocNo(this.DocCode, Convert.ToInt32(pers.PersonnelId), this.TransactionDate);
        //    if (transactionId == null)
        //    {
        //        transLog.GetTransactionLogId(Convert.ToInt32(pers.PersonnelId), this.TransactionDate, Convert.ToString(docLog.DocNo) + "  " + Convert.ToString(this.TotalAmount), actionTaken, hostBranch: Enterprise.Controls.Globals.DefaultBranch);
        //        this.TransactionId = transLog.TransactionId;
        //    }
        //    else
        //    {
        //        if (this.TransactionId != transactionId)
        //            this.TransactionId = transactionId;
        //    }
        //    //VoucherHeader VoucherHeader = new VoucherHeader();
        //    VoucherHeader.TransactionDate = this.TransactionDate;
        //    VoucherHeader.DatePrepared = DateTime.Now;
        //    // VoucherHeader.DocumentId = Convert.ToInt32(this.DocumentId);
        //    if (this.CustomerId > 0)
        //    {
        //        VoucherHeader.CustomerId = this.CustomerId;
        //        if (this.VoucherHeaderName == "")
        //        {
        //            Customer custo = new Customer();
        //            custo = custo.Load(Convert.ToInt32(this.CustomerId));
        //            this.VoucherHeaderName = custo.CustomerName;
        //        }
        //    }
        //    if (this.ContactId > 0)
        //    {
        //        VoucherHeader.ContactId = this.ContactId;
        //        if (this.VoucherHeaderName == "")
        //        {
        //            Contact contact = new Contact();
        //            contact = contact.Load(Convert.ToInt32(this.ContactId));
        //            this.VoucherHeaderName = contact.ContactName;
        //        }
        //    }
        //    if (this.ProviderId > 0)
        //    {
        //        VoucherHeader.ProviderId = this.ProviderId;
        //        if (this.VoucherHeaderName == "")
        //        {
        //            Provider provider = new Provider();
        //            provider = provider.Load(Convert.ToInt32(this.ProviderId));
        //            this.VoucherHeaderName = provider.ProviderName;
        //        }
        //    }
        //    if (this.ClientId > 0)
        //    {
        //        VoucherHeader.MemberId = this.ClientId;
        //        if (this.VoucherHeaderName == "")
        //        {
        //            Client client = new Client();
        //            client = client.Load(Convert.ToInt32(this.ClientId));
        //            this.VoucherHeaderName = client.ClientName;
        //        }
        //    }
        //    if (this.PersonnelId > 0)
        //    {
        //        VoucherHeader.PersonnelId = this.PersonnelId;
        //        if (this.VoucherHeaderName == "")
        //        {
        //            Personnel personnel = new Personnel();
        //            personnel = personnel.Load(Convert.ToInt32(this.PersonnelId));
        //            this.VoucherHeaderName = personnel.PersonName;
        //        }
        //    }
        //    if (this.Particulars != null)
        //        VoucherHeader.Particulars = this.Particulars;

        //    VoucherHeader.Name = this.VoucherHeaderName;
        //    VoucherHeader.PreparedBy = pers.Username;
        //    VoucherHeader.VoucherNumber = docLog.DocNo;
        //    VoucherHeader.TransactionId = Convert.ToInt32(this.TransactionId);
        //    VoucherHeader.IsValidated = isValidated;
        //    VoucherHeader.IsCancelled = false;
        //    VoucherHeader.CostCenterId = this.CostCenterId;
        //    VoucherHeader.DocReference = this.DocReference;
        //    VoucherHeader.Save();
        //    this.VoucherId = VoucherHeader.VoucherId;

        //    //if (isValidated)
        //    //{
        //    //    JournalHeader journalHeader = new JournalHeader();
        //    //    journalHeader.DocumentId = VoucherHeader.DocumentId;
        //    //    journalHeader.TransactionId = this.TransactionId;
        //    //    journalHeader.TransactionDate = VoucherHeader.TransactionDate;
        //    //    journalHeader.VoucherId = VoucherHeader.VoucherId;
        //    //    journalHeader.Name = VoucherHeader.Name;
        //    //    if (VoucherHeader.Particulars != "")
        //    //        journalHeader.Particulars = VoucherHeader.Particulars;
        //    //    journalHeader.IsCancelled = false;
        //    //    journalHeader.Save();

        //    //    this.JournalHeader = journalHeader;

        //    //    VoucherHeader.JournalHeaderId = journalHeader.JournalHeaderId;
        //    //    VoucherHeader.Save();
        //    //}

        //    //this.VoucherHeader = VoucherHeader;
        //    return VoucherHeader;

        //}

        public void DisplayVoucherHeader()
        {
            if (this.VoucherHeader != null)
            {
                this.ContactId = null;
                this.PersonnelId = null;
                this.ProviderId = null;
                this.BranchId = null;
                this.CustomerId = null;
                this.MemberId = null;
                this.SubsidiaryAccountId = null;
                this.TransactionDate = this.VoucherHeader.TransactionDate;
                //voucherHeader.DatePrepared = DateTime.Now;
                this.DocumentId = this.VoucherHeader.DocumentId;
                this.VoucherHeaderName = VoucherHeader.Name;
                //this.lookUpEditDocNo.EditValue = this.DocumentId;
             
                this.lookUpEditCostCenter.EditValue = VoucherHeader.CostCenterId;
                if (this.VoucherHeader.CustomerId != null)
                {


                    SetDefaultNameClass("Customer");
                    this.CustomerId = Convert.ToInt32(this.VoucherHeader.CustomerId);
                    this.lookUpEditCustomer.EditValue = this.CustomerId;
                    this.radioGroupNameType.EditValue = "Customer";
                    this.lookUpEditCustomer.Enabled = true;
                    this.xctlEntityType1.SetCustomerId(Convert.ToInt32(this.CustomerId));

                    // this.lookUpEditCustomer.EditValue = this.CustomerId;
                    if (this.layoutControlItemNameType.Visible)
                        this.layoutControlItemCustomer.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Always;
                    else
                        this.layoutControlItemCustomer.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Never;

                    this.layoutControlItemSupplier.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Never;
                    this.layoutControlItemPersonnel.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Never;
                    this.layoutControlItemContact.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Never;


                }
                if (this.VoucherHeader.ContactId != null)
                {
                    SetDefaultNameClass("Contact");
                    this.ContactId = Convert.ToInt32(VoucherHeader.ContactId);
                    this.lookUpEditContact.EditValue = this.ContactId;
                    this.radioGroupNameType.EditValue = "Contact";
                    this.lookUpEditContact.Enabled = true;
                    //  this.lookUpEditContact.EditValue = this.ContactId;
                    this.xctlEntityType1.SetContactId(Convert.ToInt32(this.ContactId));

                    if (this.layoutControlItemNameType.Visible)
                        this.layoutControlItemContact.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Always;
                    else
                        this.layoutControlItemContact.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Never;

                    this.layoutControlItemPersonnel.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Never;
                    this.layoutControlItemCustomer.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Never;
                    this.layoutControlItemSupplier.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Never;

                }
                if (this.VoucherHeader.ProviderId != null)
                {
                    SetDefaultNameClass("Provider");
                    this.ProviderId = Convert.ToInt32(VoucherHeader.ProviderId);
                    this.lookUpEditProvider.EditValue = this.ProviderId;
                    this.radioGroupNameType.EditValue = "Supplier";
                    this.lookUpEditProvider.Enabled = true;
                    this.xctlEntityType1.SetProviderId(Convert.ToInt32(this.ProviderId));

                    //  this.lookUpEditProvider.EditValue=this.ProviderId ;
                    if (this.layoutControlItemNameType.Visible)
                        this.layoutControlItemSupplier.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Always;
                    else
                        this.layoutControlItemSupplier.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Never;


                    this.layoutControlItemCustomer.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Never;
                    this.layoutControlItemPersonnel.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Never;
                    this.layoutControlItemContact.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Never;


                }
                if (this.VoucherHeader.MemberId != null)
                {
                    this.MemberId = Convert.ToInt32(VoucherHeader.MemberId);
                    this.xctlEntityType1.SetDefaultNameClass("Member");
                    this.xctlEntityType1.SetMemberId(Convert.ToInt32(this.MemberId));
                }
                if (this.VoucherHeader.PersonnelId != null)
                {
                    SetDefaultNameClass("Personnel");
                    this.PersonnelId = Convert.ToInt32(VoucherHeader.PersonnelId);
                    this.radioGroupNameType.EditValue = "Personnel";
                    this.lookUpEditPersonnel.Enabled = true;
                    this.lookUpEditPersonnel.EditValue = this.PersonnelId;

                    this.xctlEntityType1.SetPersonnelId(Convert.ToInt32(this.PersonnelId));
                    if (this.layoutControlItemNameType.Visible)
                        this.layoutControlItemPersonnel.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Always;
                    else
                        this.layoutControlItemPersonnel.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Never;

                    this.layoutControlItemCustomer.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Never;
                    this.layoutControlItemSupplier.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Never;
                    this.layoutControlItemContact.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Never;

                }

                if (this.VoucherHeader.BranchId != null)
                {
                    this.BranchId = Convert.ToInt32(VoucherHeader.BranchId);
                    this.xctlEntityType1.SetDefaultNameClass("Branch");
                    this.xctlEntityType1.SetBranchId(Convert.ToInt32(this.BranchId));
                }
                if (this.VoucherHeader.SubsidiaryAccountId != null)
                {
                    this.SubsidiaryAccountId = Convert.ToInt32(VoucherHeader.SubsidiaryAccountId);
                    this.xctlEntityType1.SetDefaultNameClass("Subsidiary");
                    this.xctlEntityType1.SetSubsidiaryAccountId(Convert.ToInt32(this.SubsidiaryAccountId));
                }



                this.Particulars = this.VoucherHeader.Particulars;
                this.textEditParticulars.EditValue = this.Particulars;
                this.DocReference = this.VoucherHeader.DocReference;
                this.textEditDocReference.EditValue = this.VoucherHeader.DocReference;
                if (this.VoucherHeader.CostCenterId != null)
                {
                    this.CostCenterId = Convert.ToInt32(this.VoucherHeader.CostCenterId);
                    this.lookUpEditCostCenter.EditValue = this.VoucherHeader.CostCenterId;
                }
             
                this.TransactionDate = this.VoucherHeader.TransactionDate;
                this.dateEditTransactionDate.EditValue = this.TransactionDate;

            }
        }


        public void ClearEntries()
        {
            this.VoucherHeader = null;
            this.TransactionDate = new DateTime();
            //voucherHeader.DatePrepared = DateTime.Now;
            this.DocumentId = 0;
            this.VoucherHeaderName = null;
            this.lookUpEditDocNo.EditValue = null;
            if (this.layoutControlItemCostCenter.Visibility == DevExpress.XtraLayout.Utils.LayoutVisibility.Always)
            {
                this.lookUpEditCostCenter.Text = null;
                this.lookUpEditCostCenter.EditValue = null;
            }

            this.Particulars = null;
            this.textEditParticulars.EditValue = null;
            this.textEditParticulars.Text = null;
            this.DocReference = null;
            this.textEditDocReference.EditValue = null;
            this.textEditDocReference.Text = "";
            this.textEditName.EditValue = null;
            this.TransactionDate = new DateTime();
            this.dateEditTransactionDate.EditValue = DateTime.Now;
            this.ContactId = 0;
            this.CustomerId = 0;
            this.lookUpEditContact.EditValue = null;
            this.lookUpEditProvider.EditValue = null;
            this.lookUpEditPersonnel.EditValue = null;
            this.lookUpEditCustomer.EditValue = null;
            this.PersonnelId = 0;
            this.ProviderId = 0;
            this.lookUpEditContact.Text = null;
            this.lookUpEditProvider.Text = null;
            this.lookUpEditPersonnel.Text = null;
            this.lookUpEditCustomer.Text = null;
            this.lookUpEditContact.EditValue = null;
            this.lookUpEditProvider.EditValue = null;
            this.lookUpEditPersonnel.EditValue = null;
            this.lookUpEditCustomer.EditValue = null;
            this.lookUpEditCostCenter.EditValue = null;
            this.xctlEntityType1.ClearEntries();
        }

        public CashReceipt GetCashReceipHeader(VoucherHeader voucherHeader, Session session)
        {
            CashReceipt cashReceipt = new CashReceipt(session);
            cashReceipt.CashReceivedBy = Convert.ToInt32(voucherHeader.PersonnelId);
            cashReceipt.DocumentId = voucherHeader.DocumentId;
            cashReceipt.TransactionDate = voucherHeader.TransactionDate;
            //cashReceipt.CustomerId = Convert.ToInt32(voucherHeader.CustomerId);
            //cashReceipt.ContactId = Convert.ToInt32(voucherHeader.ContactId);
            cashReceipt.EncodeDate = DateTime.Now;
            cashReceipt.IsCancelled = false;
            cashReceipt.Payor = voucherHeader.Name;
            cashReceipt.VoucherId = voucherHeader.VoucherId;

            if (voucherHeader.ClientId > 0)
                cashReceipt.ClientId = Convert.ToInt32(voucherHeader.ClientId);
            if (voucherHeader.CustomerId > 0)
                cashReceipt.CustomerId = voucherHeader.CustomerId;
            if (voucherHeader.ContactId > 0)
                cashReceipt.ContactId = Convert.ToInt32(voucherHeader.ContactId);
            if (voucherHeader.BranchId > 0)
                cashReceipt.BranchId = Convert.ToInt32(voucherHeader.BranchId);
            if (voucherHeader.MemberId > 0)
                cashReceipt.MemberId = Convert.ToInt32(voucherHeader.MemberId);
            if (voucherHeader.SubsidiaryAccountId > 0)
                cashReceipt.SubsidiaryAccountId = Convert.ToInt32(voucherHeader.SubsidiaryAccountId);
            if (voucherHeader.PersonnelId > 0)
                cashReceipt.PersonnelId = Convert.ToInt32(voucherHeader.PersonnelId);
            if (voucherHeader.ProviderId > 0)
                cashReceipt.ProviderId = Convert.ToInt32(voucherHeader.ProviderId);

            return cashReceipt;

        }

        public AccountsReceivableNonTrade GetARNonTradeHeader(VoucherHeader voucherHeader)
        {
            AccountsReceivableNonTrade ARNonTrade = new AccountsReceivableNonTrade();
            ARNonTrade.TransactionDate = voucherHeader.TransactionDate;
            ARNonTrade.ContactId = voucherHeader.ContactId;
            ARNonTrade.DocumentId = voucherHeader.DocumentId;
            ARNonTrade.IsCancelled = false;

            return ARNonTrade;



        }

        public AccountsReceivableTrade GetARTradeHeader(VoucherHeader voucherHeader)
        {
            AccountsReceivableTrade ARTrade = new AccountsReceivableTrade();
            ARTrade.TransactionDate = voucherHeader.TransactionDate;
            ARTrade.CustomerId = voucherHeader.CustomerId;
            ARTrade.DocumentId = voucherHeader.DocumentId;
            ARTrade.IsCancelled = false;

            return ARTrade;

        }

        public BeginningBalance GetBeginningBalanceHeader(string actionTaken, string docCode)
        {
            DocumentLog docLog = new DocumentLog();
            TransactionLog transLog = new TransactionLog();
            Personnel pers = this.Tag as Personnel;
            this.DocumentId = docLog.GetNextDocNo(docCode, Convert.ToInt32(Globals.LoggedPersonnel.PersonnelId), this.TransactionDate, Globals.DefaultBranch.BranchId, lastDocReference: this.DocReference);

            transLog.GetTransactionLogId(Convert.ToInt32(pers.PersonnelId), this.TransactionDate, Convert.ToString(docLog.DocNo) + "  " + Convert.ToString(this.TotalAmount), actionTaken, hostBranch: Enterprise.Controls.Globals.DefaultBranch, MACAddress: Enterprise.Controls.Globals.System_MAC_Address, documentId: this.DocumentId);
            this.TransactionId = transLog.TransactionId;


            BeginningBalance begBal = new BeginningBalance();
            begBal.DocumentId = Convert.ToInt32(this.DocumentId);
            begBal.TransactionDate = this.TransactionDate;
            //begBal.DatePrepared = DateTime.Now;
            //begBal.DocumentId = this.DocumentId;
            //if (this.CustomerId > 0)
            //    begBal.CustomerId = this.CustomerId;
            //if (this.ContactId > 0)
            //    begBal.ContactId = this.ContactId;
            //if (this.ProviderId > 0)
            //    begBal.ProviderId = this.ProviderId;
            ////if (this.ClientId > 0)
            ////    begBal.ClientId = this.ClientId;
            //if (this.PersonnelId > 0)
            //    begBal.PersonnelId = this.PersonnelId;
            if (this.Particulars != null)
                begBal.Remarks = this.Particulars;

            //begBal..Name = this.begBalName;
            begBal.EncodedBy = pers.PersonnelId;
            begBal.Encoded = DateTime.Now;
            begBal.Reference = docLog.DocNo;
            //begBal.TransactionId = this.TransactionId;
            //begBal.IsValidated = isValidated;
            //begBal.IsCancelled = false;
            //begBal.Save();

            return begBal;

        }

        public VoucherHeader TranslateFromBeginningBalance(BeginningBalance begBal, Personnel pers, DocumentLog docLog)
        {
            VoucherHeader voucherHeader = new VoucherHeader();
            voucherHeader.Name = this.VoucherHeaderName;
            voucherHeader.TransactionDate = begBal.TransactionDate;
            voucherHeader.DatePrepared = DateTime.Now;
            voucherHeader.DocumentId = begBal.DocumentId;
            if (begBal.CustomerId > 0)
                voucherHeader.CustomerId = begBal.CustomerId;
            if (begBal.ContactId > 0)
                voucherHeader.ContactId = begBal.ContactId;
            if (begBal.ProviderId > 0)
                voucherHeader.ProviderId = begBal.ProviderId;
            if (begBal.PersonnelId > 0)
                voucherHeader.PersonnelId = begBal.PersonnelId;
            if (begBal.Remarks != null)
                voucherHeader.Particulars = begBal.Remarks;

            voucherHeader.PreparedBy = pers.Username;
            voucherHeader.VoucherNumber = docLog.DocNo;
            voucherHeader.TransactionId = Convert.ToInt32(this.TransactionId);
            voucherHeader.IsValidated = false;
            voucherHeader.IsCancelled = false;
            voucherHeader.DocReference = this.DocReference;

            return voucherHeader;

        }

        private void dateEditTransactionDate_EditValueChanged(object sender, EventArgs e)
        {
            DateEdit dt = (DateEdit)sender;
            this.TransactionDate = Convert.ToDateTime(dt.EditValue);
            RaiseOnTransactionDateChangedEvent();
        }
        private void radioGroupNameType_SelectedIndexChanged(object sender, EventArgs e)
        {
            RadioGroup radioGroup = sender as RadioGroup;

            if (this.layoutControlItemNameType.Visibility == DevExpress.XtraLayout.Utils.LayoutVisibility.Always)
            {
                switch (radioGroup.SelectedIndex)
                {
                    case 0: // "supplier":
                        this.layoutControlItemSupplier.RestoreFromCustomization();
                        this.layoutControlItemSupplier.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Always;
                        this.layoutControlItemCustomer.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Never;
                        this.layoutControlItemPersonnel.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Never;
                        this.layoutControlItemContact.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Never;
                        Enterprise.Controls.Globals.ProviderClass = "GS";
                        this.lookUpEditProvider.Properties.DataSource = Globals.ProviderLookUp;
                        break;
                    case 1: // "customer":
                        this.layoutControlItemCustomer.RestoreFromCustomization();
                        this.layoutControlItemCustomer.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Always;
                        this.layoutControlItemSupplier.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Never;
                        this.layoutControlItemPersonnel.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Never;
                        this.layoutControlItemContact.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Never;
                        this.lookUpEditCustomer.Properties.DataSource = Globals.CustomerLookUp;
                        break;
                    case 3: // "personnel":
                        this.layoutControlItemPersonnel.RestoreFromCustomization();
                        this.layoutControlItemPersonnel.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Always;
                        this.layoutControlItemCustomer.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Never;
                        this.layoutControlItemSupplier.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Never;
                        this.layoutControlItemContact.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Never;
                        this.lookUpEditPersonnel.Properties.DataSource = Globals.PersonnelLookUp;
                        break;
                    case 2: // "contact":
                        this.layoutControlItemContact.RestoreFromCustomization();
                        this.layoutControlItemContact.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Always;
                        this.layoutControlItemPersonnel.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Never;
                        this.layoutControlItemCustomer.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Never;
                        this.layoutControlItemSupplier.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Never;
                        this.lookUpEditContact.Properties.DataSource = Globals.ContactLookUp;
                        break;
                }
            }
        }

        private void lookUpEditDocNo_EditValueChanged(object sender, EventArgs e)
        {
            LookUpEdit lok = sender as LookUpEdit;
            // this.VoucherId = Convert.ToInt32(lok.EditValue);
            //if (this.VoucherHeader == null)
            //{
            //this.VoucherHeader = new VoucherHeader();
            if (lok.EditValue != null)
            {
                this.VoucherHeader = VoucherHeader.GetByDocumentId(Convert.ToInt32(lok.EditValue));
                if (this.VoucherHeader != null)
                    if (this.VoucherHeader.VoucherId > 0)
                    {
                        this.VoucherId = this.VoucherHeader.VoucherId;
                        DisplayVoucherHeader();

                        RaiseOnVoucherIdSelectedEvent();
                        //this.TransactionDate = this.VoucherHeader.TransactionDate;
                        //this.VoucherHeaderName = this.VoucherHeader.Name;
                        //this.VoucherId = this.VoucherHeader.VoucherId;
                        //this.Particulars = this.VoucherHeader.Particulars;

                        //if (this.VoucherHeader.ContactId > 0)
                        //this.ContactId = Convert.ToInt32(this.VoucherHeader.ContactId);
                        //if (this.VoucherHeader.PersonnelId > 0)
                        //this.PersonnelId = Convert.ToInt32(this.VoucherHeader.PersonnelId);
                        //if (this.VoucherHeader.CustomerId > 0 )
                        //this.CustomerId = Convert.ToInt32(this.VoucherHeader.CustomerId);
                        //if (this.VoucherHeader.ProviderId > 0 )
                        //this.ProviderId = Convert.ToInt32(this.VoucherHeader.ProviderId);

                    }
            }
        }

        private void lookUpEditProvider_DoubleClick(object sender, EventArgs e)
        {
            AddProvider();
        }

        private void AddProvider()
        {

            xfrmProvider xfrm = new xfrmProvider();
            xfrm.Tag = this.Tag;
            xfrm.ShowDialog();
            if (xfrm.DialogResult == System.Windows.Forms.DialogResult.OK)
            {
                if (xfrm.Provider != null)
                {
                    this.lookUpEditProvider.Properties.DataSource = null;
                    this.xpDataViewProviders1.LoadData();
                    this.lookUpEditProvider.Properties.DataSource = this.xpDataViewProviders1;
                    this.lookUpEditProvider.EditValue = Convert.ToInt32(xfrm.Provider.ProviderId);
                }
            }
        }

        private void lookUpEditCustomer_DoubleClick(object sender, EventArgs e)
        {
            AddCustomer();
        }

        private void AddCustomer()
        {
            xfrmCustomer xfrm = new xfrmCustomer();
            xfrm.Tag = this.Tag;
            xfrm.ShowDialog();
            if (xfrm.DialogResult == System.Windows.Forms.DialogResult.OK)
            {
                if (xfrm.Customer != null)
                {
                    this.lookUpEditCustomer.Properties.DataSource = null;
                    this.xpDataViewCustomer1.LoadData();
                    this.lookUpEditCustomer.Properties.DataSource = this.xpDataViewCustomer1;
                    this.lookUpEditCustomer.EditValue = xfrm.Customer.CustomerId;
                }
            }
        }

        private void lookUpEditContact_DoubleClick(object sender, EventArgs e)
        {
            AddContact();
        }

        private void AddContact()
        {
            Enterprise.UI.Dialogs.xfrmContact xfrm = new UI.Dialogs.xfrmContact();
            xfrm.Tag = this.Tag;
            xfrm.ShowDialog();
            if (xfrm.DialogResult == System.Windows.Forms.DialogResult.OK)
            {
                if (xfrm.Contact != null)
                {
                    this.lookUpEditContact.Properties.DataSource = null;
                    this.xpDataViewContact1.LoadData();
                    this.lookUpEditContact.Properties.DataSource = this.xpDataViewContact1;
                    this.lookUpEditContact.EditValue = xfrm.Contact.ContactId;
                }
            }

        }

        private void lookUpEditPersonnel_DoubleClick(object sender, EventArgs e)
        {
            AddPersonnel();
        }

        private void AddPersonnel()
        {
            Enterprise.UI.Dialogs.xfrmPerson xfrm = new UI.Dialogs.xfrmPerson();
            xfrm.Tag = this.Tag;
            xfrm.ShowDialog();
            if (xfrm.DialogResult == System.Windows.Forms.DialogResult.OK)
            {
                if (xfrm.Person != null)
                {
                    this.lookUpEditPersonnel.Properties.DataSource = null;
                    this.xpDataViewPersonnel1.LoadData();
                    this.lookUpEditPersonnel.Properties.DataSource = this.xpDataViewPersonnel1;
                    this.lookUpEditPersonnel.EditValue = xfrm.Person.PersonnelId;
                }
            }
        }
        private void textEditParticulars_EditValueChanged(object sender, EventArgs e)
        {
            TextEdit xtd = sender as TextEdit;
            if (xtd.EditValue != null)
                this.Particulars = xtd.EditValue.ToString();
        }

        public VoucherHeader Validate(ref VoucherHeader voucherHeader, string actionTaken, bool isValidated = false)
        {
            DocumentLog docLog = new DocumentLog();
            docLog = docLog.Load(Convert.ToInt32(this.VoucherHeader.DocumentId));
            TransactionLog transLog = new TransactionLog();
            Personnel pers = this.Tag as Personnel;
            // this.DocumentId = docLog.GetNextDocNo(this.DocCode, Convert.ToInt32(pers.PersonnelId), this.TransactionDate);

            transLog.GetTransactionLogId(Convert.ToInt32(pers.PersonnelId), this.TransactionDate, Convert.ToString(docLog.DocNo) + "  " + Convert.ToString(this.TotalAmount), actionTaken, hostBranch: Enterprise.Controls.Globals.DefaultBranch, MACAddress: Enterprise.Controls.Globals.System_MAC_Address, documentId: docLog.DocumentId);
            this.TransactionId = transLog.TransactionId;

            ////VoucherHeader voucherHeader = new VoucherHeader();
            //voucherHeader.TransactionDate = this.TransactionDate;
            //voucherHeader.DatePrepared = DateTime.Now;
            //voucherHeader.DocumentId = this.DocumentId;
            //if (this.CustomerId > 0)
            //    voucherHeader.CustomerId = this.CustomerId;
            //if (this.ContactId > 0)
            //    voucherHeader.ContactId = this.ContactId;
            //if (this.ProviderId > 0)
            //    voucherHeader.ProviderId = this.ProviderId;
            //if (this.ClientId > 0)
            //    voucherHeader.ClientId = this.ClientId;
            //if (this.PersonnelId > 0)
            //    voucherHeader.PersonnelId = this.PersonnelId;
            //if (this.Particulars != null)
            //    voucherHeader.Particulars = this.Particulars;

            voucherHeader.Name = this.VoucherHeaderName;
            //voucherHeader.PreparedBy = pers.Username;
            //voucherHeader.VoucherNumber = docLog.DocNo;
            //voucherHeader.TransactionId = this.TransactionId;
            voucherHeader.IsValidated = isValidated;
            voucherHeader.IsCancelled = false;
            voucherHeader.DocReference = this.DocReference;
            voucherHeader.Save();
            voucherHeader.Reload();
            this.VoucherId = voucherHeader.VoucherId;

            if (isValidated)
            {
                JournalHeader journalHeader = new JournalHeader();
                journalHeader.DocumentId = voucherHeader.DocumentId;
                journalHeader.TransactionId = this.TransactionId;
                journalHeader.TransactionDate = voucherHeader.TransactionDate;
                journalHeader.VoucherId = voucherHeader.VoucherId;
                journalHeader.Name = voucherHeader.Name;
                if (voucherHeader.Particulars != "")
                    journalHeader.Particulars = voucherHeader.Particulars;
                journalHeader.IsCancelled = false;
                journalHeader.CostCenterId = voucherHeader.CostCenterId;
                journalHeader.Save();
                journalHeader.Reload();

                this.JournalHeader = journalHeader;

                voucherHeader.JournalHeaderId = journalHeader.JournalHeaderId;
                voucherHeader.Save();
                voucherHeader.Reload();
            }

            this.VoucherHeader = voucherHeader;
            return voucherHeader;

        }

        private void lookUpEditCostCenter_ProcessNewValue(object sender, DevExpress.XtraEditors.Controls.ProcessNewValueEventArgs e)
        {
            LookUpEdit lok = sender as LookUpEdit;
            if (e.DisplayValue.ToString() != "")
            {
                if (System.Windows.Forms.MessageBox.Show("About to append to list " + e.DisplayValue, "Append", System.Windows.Forms.MessageBoxButtons.OKCancel) == System.Windows.Forms.DialogResult.OK)
                {
                    CostCenter costcenter = new CostCenter();
                    costcenter.CostCenterName = e.DisplayValue.ToString();
                    costcenter.CompanyId = Enterprise.Controls.Globals.DefaultBranch.CompanyId;
                    costcenter.BranchId = Enterprise.Controls.Globals.DefaultBranch.BranchId;
                    costcenter.IsActive = true;
                    costcenter.Save();
                    costcenter.Reload();
                    this.lookUpEditCostCenter.EditValue = costcenter.CostCenterId;
                    CostCenterId = costcenter.CostCenterId;
                    this.xpDataViewCostCenter.LoadData();
                    e.Handled = true;
                }
            }

            this.lookUpEditCostCenter.Properties.TextEditStyle = DevExpress.XtraEditors.Controls.TextEditStyles.DisableTextEditor;
        }

        private void lookUpEditCostCenter_EditValueChanged(object sender, EventArgs e)
        {
            McSearchLookUpEdit lok = sender as McSearchLookUpEdit;
            if (lok.EditValue != null)
                this.CostCenterId = Convert.ToInt32(lok.EditValue);
        }

        private void lookUpEditCostCenter_DoubleClick(object sender, EventArgs e)
        {
            if (Globals.LoggedPersonnel.PersonnelType == 'M')
                if (this.lookUpEditCostCenter.Properties.TextEditStyle == DevExpress.XtraEditors.Controls.TextEditStyles.Standard)
                {
                    this.lookUpEditCostCenter.Properties.TextEditStyle = DevExpress.XtraEditors.Controls.TextEditStyles.DisableTextEditor;
                }
                else
                    this.lookUpEditCostCenter.Properties.TextEditStyle = DevExpress.XtraEditors.Controls.TextEditStyles.Standard;
        }

        private void fillByBranchIdToolStripButton_Click(object sender, EventArgs e)
        {
            try
            {
                this.xpDataViewBranch1.LoadData();
                // this.customerTableAdapter.FillByBranchId(this.enterpriseDataset.Customer, new System.Nullable<int>(((int)(System.Convert.ChangeType(branchIdToolStripTextBox.Text, typeof(int))))));
            }
            catch (System.Exception ex)
            {
                System.Windows.Forms.MessageBox.Show(ex.Message);
            }

        }

        private void textEditDocReference_EditValueChanged(object sender, EventArgs e)
        {
            TextEdit sndr = sender as TextEdit;
            this.DocReference = Convert.ToString(sndr.EditValue);
        }

        public void SetDocReference(string docReference)
        {
            this.textEditDocReference.EditValue = docReference;
        }

        public void RestoreLayout(XtraForm frm)
        {
            // FormHelper.RestoreChildControlSettings(this);
            base.RestoreLayout(frm.Name);
            this.xctlEntityType1.RestoreLayout(frm);
            this.layoutControlHeader.RestoreLayoutFromXML(frm.Name, HomeFolder: Enterprise.Controls.Globals.SettingsFolder);
            RegistryTools.LoadChildSettings(Application.CompanyName + "\\" + Application.ProductName, this);

        }
        public new void RestoreLayout(string frmName, bool IsRestoreFromCommon = false)
        {
            // FormHelper.RestoreChildControlSettings(this);
            // base.RestoreLayout(frmName);
            this.xctlEntityType1.RestoreLayout(frmName, IsRestoreFromCommon: IsRestoreFromCommon);
            this.layoutControlHeader.RestoreLayoutFromXML(frmName, HomeFolder: Enterprise.Controls.Globals.SettingsFolder, IsRestoreFromCommon: IsRestoreFromCommon);
            McREAD.Utilities.CFunctions.RestoreAppearanceLayoutFromXML(frmName, this.layoutControlHeader, HomeFolder: Enterprise.Controls.Globals.SettingsFolder, IsRestoreFromCommon: IsRestoreFromCommon);
            RegistryTools.LoadChildSettings(Application.CompanyName + "\\" + Application.ProductName, this);

        }
        public new void SaveLayout(string frmName, bool IsSaveToCommon = false)
        {
            // FormHelper.SaveChildControlSettings(this);
            RegistryTools.SaveChildSettings(Application.CompanyName + "\\" + Application.ProductName, this);
            this.xctlEntityType1.SaveLayout(frmName, IsSaveToCommon: IsSaveToCommon);
            //SaveLayout(frmName);
            this.layoutControlHeader.SaveLayoutToXML(frmName, HomeFolder: Enterprise.Controls.Globals.SettingsFolder, IsSaveToCommon: IsSaveToCommon);
            McREAD.Utilities.CFunctions.SaveLayoutToXML(frmName, this.layoutControlHeader, HomeFolder: Enterprise.Controls.Globals.SettingsFolder, IsSaveToCommon: IsSaveToCommon);
            McREAD.Utilities.CFunctions.SaveAppearanceLayoutToXML(frmName, this.layoutControlHeader, HomeFolder: Enterprise.Controls.Globals.SettingsFolder, IsSaveToCommon: IsSaveToCommon);
        }
        public void SaveLayout(XtraForm frm, bool IsSaveToCommon = false)
        {
            // FormHelper.SaveChildControlSettings(this);
            RegistryTools.SaveChildSettings(Application.CompanyName + "\\" + Application.ProductName, this);
            this.xctlEntityType1.SaveLayout(frm, IsSaveToCommon: IsSaveToCommon);
            McREAD.Utilities.CFunctions.SaveLayoutToXML(frm, this.layoutControlHeader, HomeFolder: Enterprise.Controls.Globals.SettingsFolder);
            McREAD.Utilities.CFunctions.SaveAppearanceLayoutToXML(frm.Name, this.layoutControlHeader, HomeFolder: Enterprise.Controls.Globals.SettingsFolder);

        }

        public void SetDefaultNameClass(string classname)
        {
            this.radioGroupNameType.EditValue = classname;
            this.xctlEntityType1.SetDefaultNameClass(classname.ToLower());
            this.xctlEntityType1.Refresh();
        }


        public void SetForLiquidation(bool isForLiquidation)
        {
            this.checkEditIsForLiquidation.Checked = isForLiquidation;
        }

        public void SetVoucherDocumentId(int documentId)
        {
            this.lookUpEditDocNo.EditValue = documentId;
        }
        public object GetDefaultNameClass()
        {
            return this.radioGroupNameType.EditValue;
        }

        public bool IsDefaultNameClassSet
        {
            get;
            set;
        }
        //public void InitComponent()
        //{
        //    this.InitComponent();

        //}

        private void textEditName_EditValueChanged(object sender, EventArgs e)
        {
            if (this.textEditName.EditValue != null)
            {
                this.VoucherHeaderName = this.textEditName.EditValue.ToString();

            }
        }
        private int currentSeries = 0;
        private void lookUpEditDocNo_ProcessNewValue(object sender, DevExpress.XtraEditors.Controls.ProcessNewValueEventArgs e)
        {
            LookUpEdit source = sender as LookUpEdit;
            if (e.DisplayValue.ToString().Length != 0)
                if (char.IsDigit(e.DisplayValue.ToString(), 0))
                {
                    currentSeries = Convert.ToInt32(e.DisplayValue);
                    BranchDocumentCounter docType = new BranchDocumentCounter();
                    string nextDocNo = docType.GetNextDocNo(this.DocCode, Convert.ToInt32(HostBranchId), currentSeries);
                    source.Properties.NullText = nextDocNo;
                    source.ToolTip = "Double Click to enter new series";
                    e.Handled = true;
                    docType = null;
                    // e.DisplayValue = nextDocNo;
                }
        }

        private void lookUpEditDocNo_PropertiesChanged(object sender, EventArgs e)
        {

        }

        private void lookUpEditDocNo_ParseEditValue(object sender, DevExpress.XtraEditors.Controls.ConvertEditValueEventArgs e)
        {

        }

        private void layoutControlHeader_Resize(object sender, EventArgs e)
        {

        }

        public void LabelBiggerOrSmaller(bool IsGrow = true)
        {
            Font currentCaptionFont = this.layoutControlItemDocNo.AppearanceItemCaption.Font;

            float currentCaptionSize = this.layoutControlItemDocNo.AppearanceItemCaption.Font.Size;

            if (IsGrow)
                currentCaptionSize += 1.0F;
            else
                currentCaptionSize -= 1.0F;


            try
            {
                this.layoutControlItemDocNo.AppearanceItemCaption.Font = new Font(currentCaptionFont.Name, currentCaptionSize, currentCaptionFont.Style, currentCaptionFont.Unit);
                this.layoutControlItemPersonnel.AppearanceItemCaption.Font = new Font(currentCaptionFont.Name, currentCaptionSize, currentCaptionFont.Style, currentCaptionFont.Unit);
                this.layoutControlItemSupplier.AppearanceItemCaption.Font = new Font(currentCaptionFont.Name, currentCaptionSize, currentCaptionFont.Style, currentCaptionFont.Unit);
                this.layoutControlItemCustomer.AppearanceItemCaption.Font = new Font(currentCaptionFont.Name, currentCaptionSize, currentCaptionFont.Style, currentCaptionFont.Unit);
                this.layoutControlItemContact.AppearanceItemCaption.Font = new Font(currentCaptionFont.Name, currentCaptionSize, currentCaptionFont.Style, currentCaptionFont.Unit);
                this.layoutControlItemCostCenter.AppearanceItemCaption.Font = new Font(currentCaptionFont.Name, currentCaptionSize, currentCaptionFont.Style, currentCaptionFont.Unit);
                this.layoutControlItemDocReference.AppearanceItemCaption.Font = new Font(currentCaptionFont.Name, currentCaptionSize, currentCaptionFont.Style, currentCaptionFont.Unit);
                this.layoutControlItemParticulars.AppearanceItemCaption.Font = new Font(currentCaptionFont.Name, currentCaptionSize, currentCaptionFont.Style, currentCaptionFont.Unit);
                this.layoutControlItemName.AppearanceItemCaption.Font = new Font(currentCaptionFont.Name, currentCaptionSize, currentCaptionFont.Style, currentCaptionFont.Unit);
                this.layoutControlItemTransactionDate.PaintAppearanceItemCaption.Font = new Font(currentCaptionFont.Name, currentCaptionSize, currentCaptionFont.Style, currentCaptionFont.Unit);
                this.layoutControlItemTransactionDate.AppearanceItemCaption.Font = new Font(currentCaptionFont.Name, currentCaptionSize, currentCaptionFont.Style, currentCaptionFont.Unit);
                this.layoutControlItemNameType.AppearanceItemCaption.Font = new Font(currentCaptionFont.Name, currentCaptionSize, currentCaptionFont.Style, currentCaptionFont.Unit);

            }
            catch (Exception ex)
            {
                XtraMessageBox.Show(ex.Message);
            }
            finally
            {

            }
        }

        public void DataFontBiggerOrSmaller(bool IsBig = true)
        {
            Font currentDataFont = this.lookUpEditDocNo.Properties.Appearance.Font;

            float currentDataFontSize = this.lookUpEditDocNo.Properties.Appearance.Font.Size;

            if (IsBig)
                currentDataFontSize += 1.0F;
            else
                currentDataFontSize -= 1.0F;


            this.lookUpEditDocNo.Properties.Appearance.Font = new Font(currentDataFont.Name, currentDataFontSize, currentDataFont.Style, currentDataFont.Unit);
            this.lookUpEditPersonnel.Properties.Appearance.Font = new Font(currentDataFont.Name, currentDataFontSize, currentDataFont.Style, currentDataFont.Unit);
            this.lookUpEditProvider.Properties.Appearance.Font = new Font(currentDataFont.Name, currentDataFontSize, currentDataFont.Style, currentDataFont.Unit);
            this.lookUpEditCustomer.Properties.Appearance.Font = new Font(currentDataFont.Name, currentDataFontSize, currentDataFont.Style, currentDataFont.Unit);
            this.lookUpEditContact.Properties.Appearance.Font = new Font(currentDataFont.Name, currentDataFontSize, currentDataFont.Style, currentDataFont.Unit);
            this.lookUpEditCostCenter.Properties.Appearance.Font = new Font(currentDataFont.Name, currentDataFontSize, currentDataFont.Style, currentDataFont.Unit);

            this.textEditDocReference.Properties.Appearance.Font = new Font(currentDataFont.Name, currentDataFontSize, currentDataFont.Style, currentDataFont.Unit);
            this.textEditParticulars.Properties.Appearance.Font = new Font(currentDataFont.Name, currentDataFontSize, currentDataFont.Style, currentDataFont.Unit);
            this.textEditName.Properties.Appearance.Font = new Font(currentDataFont.Name, currentDataFontSize, currentDataFont.Style, currentDataFont.Unit);

            this.dateEditTransactionDate.Properties.Appearance.Font = new Font(currentDataFont.Name, currentDataFontSize, currentDataFont.Style, currentDataFont.Unit);
            this.radioGroupNameType.Properties.Appearance.Font = new Font(currentDataFont.Name, currentDataFontSize, currentDataFont.Style, currentDataFont.Unit);
        }

        private void xctlVoucherHeader_DoubleClick(object sender, EventArgs e)
        {
        }

        private void layoutControlHeader_DoubleClick(object sender, EventArgs e)
        {
            LabelBiggerOrSmaller();
            DataFontBiggerOrSmaller();


        }

        public void PutParticulars(string text)
        {
            this.textEditParticulars.EditValue = text;
        }

        public void PutCostCenter(int costCenterId)
        {
            this.lookUpEditCostCenter.EditValue = costCenterId;
        }

        public void PutCustomerId(int customerId)
        {
            this.lookUpEditCustomer.EditValue = customerId;

        }
        public void PutContactId(int contactId)
        {
            this.lookUpEditContact.EditValue = contactId;
            ;
        }
        public void PutProviderId(int providerId)
        {
            this.lookUpEditProvider.EditValue = providerId;

        }
        private void lookUpEditBranch_EditValueChanged(object sender, EventArgs e)
        {
            LookUpEdit sndr = sender as LookUpEdit;
            HostBranchId = Convert.ToInt32(sndr.EditValue);
            var branch = new Session().GetObjectByKey(typeof(Branch),
                Convert.ToInt32(HostBranchId)) as Branch;
            if (branch != null)
                this.Text = branch.BranchCode + " - " + this.DocCode;
            else
                this.Text = this.DocCode;

            var docTyp = new DocumentType();
            GetNextDocNo();
            // this.lookUpEditDocNo.Properties.NullText = docTyp.GetNextDocNo(this.DocCode);

            branch = null;
        }

        public bool IsValid()
        {
            bool retVal = true;
            if (this.CreditAccountId == null)
            {
                this.lookUpEditSourceFundAccountId.BackColor = Color.LightPink;
                this.lookUpEditSourceFundAccountId.Properties.NullText = "please choose one from the drop down";
                retVal = false;
            }
            else
            {
                if (!this.layoutControlItemCostCenter.Visible)
                    this.lookUpEditCostCenter.EditValue = null;

                if (this.lookUpEditCostCenter.EditValue == null && this.layoutControlItemCostCenter.Visible)
                {
                    this.lookUpEditCostCenter.BackColor = Color.LightPink;
                    this.lookUpEditCostCenter.Properties.NullText = "please choose one from the drop down";
                    retVal = false;
                }
                else
                {
                    this.lookUpEditCostCenter.BackColor = Color.LightGreen;
                    if (this.lookUpEditBranch.EditValue == null)
                    {
                        this.lookUpEditBranch.BackColor = Color.LightPink;
                        this.lookUpEditBranch.Properties.NullText = "please choose one from the drop down";
                        retVal = false;
                    }
                    else
                    {
                        this.lookUpEditBranch.BackColor = Color.LightGreen;
                        {
                            if ((string)this.radioGroupNameType.EditValue == "Customer")
                                if (this.lookUpEditCustomer.EditValue == null)
                                {
                                    this.lookUpEditCustomer.BackColor = Color.LightPink;
                                    this.lookUpEditCustomer.Properties.NullText = "please choose one from the drop down";
                                    retVal = false;
                                }
                                else
                                    this.lookUpEditCustomer.BackColor = Color.LightGreen;


                            if ((string)this.radioGroupNameType.EditValue == "Personnel")
                                if (this.lookUpEditPersonnel.EditValue == null)
                                {
                                    this.lookUpEditPersonnel.BackColor = Color.LightPink;
                                    this.lookUpEditPersonnel.Properties.NullText = "please choose one from the drop down";
                                    retVal = false;
                                }
                                else
                                    this.lookUpEditPersonnel.BackColor = Color.LightGreen;

                            if ((string)this.radioGroupNameType.EditValue == "Contact")
                                if (this.lookUpEditContact.EditValue == null)
                                {
                                    this.lookUpEditContact.BackColor = Color.LightPink;
                                    this.lookUpEditContact.Properties.NullText = "please choose one from the drop down";
                                    retVal = false;
                                }
                                else
                                    this.lookUpEditContact.BackColor = Color.LightGreen;

                            if ((string)this.radioGroupNameType.EditValue == "Provider")
                                if (this.lookUpEditProvider.EditValue == null)
                                {
                                    this.lookUpEditProvider.BackColor = Color.LightPink;
                                    this.lookUpEditProvider.Properties.NullText = "please choose one from the drop down";
                                    retVal = false;
                                }
                                else
                                    this.lookUpEditProvider.BackColor = Color.LightGreen;
                        }
                        if (this.textEditParticulars.EditValue == null)
                        {
                            this.textEditParticulars.BackColor = Color.LightPink;
                            this.textEditParticulars.Properties.NullText = "please supply particulars";
                            retVal = false;
                        }
                        else
                            this.textEditParticulars.BackColor = Color.LightGreen;
                    }
                }
            }
            return retVal;
        }

        private void lookUpEditProvider_CloseUp(object sender, DevExpress.XtraEditors.Controls.CloseUpEventArgs e)
        {
            lookUpEditProvider.SaveGridLayout(this.Name);
            //GridView view = (sender as SearchLookUpEdit).Properties.View;
            //McREAD.Utilities.CFunctions.SaveLayoutToXML(this.Name + this.searchLookUpEditProviderView.Name, view);
        }

        private void lookUpEditProvider_Popup(object sender, EventArgs e)
        {
            lookUpEditProvider.RestoreGridLayout(this.Name);
            //GridView view = (sender as SearchLookUpEdit).Properties.View;
            //McREAD.Utilities.CFunctions.RestoreLayoutFromXML(this.Name + this.searchLookUpEditProviderView.Name, view);
        }

        private void lookUpEditCustomer_CloseUp(object sender, DevExpress.XtraEditors.Controls.CloseUpEventArgs e)
        {
            //GridView view = (sender as SearchLookUpEdit).Properties.View;
            //     McREAD.Utilities.CFunctions.SaveLayoutToXML(this.Name + this.gridViewCustomer.Name, view);
            lookUpEditCustomer.SaveGridLayout(this.Name);
        }

        private void lookUpEditCustomer_Popup(object sender, EventArgs e)
        {
            //GridView view = (sender as SearchLookUpEdit).Properties.View;
            //McREAD.Utilities.CFunctions.RestoreLayoutFromXML(this.Name + this.gridViewCustomer.Name, view);
            lookUpEditCustomer.RestoreGridLayout(this.Name);
        }

        private void lookUpEditContact_CloseUp(object sender, DevExpress.XtraEditors.Controls.CloseUpEventArgs e)
        {

            lookUpEditContact.SaveGridLayout(this.Name);
            //GridView view = (sender as SearchLookUpEdit).Properties.View;
            //McREAD.Utilities.CFunctions.SaveLayoutToXML(this.Name + this.gridViewContact.Name, view);

        }

        private void lookUpEditContact_Popup(object sender, EventArgs e)
        {
            lookUpEditContact.RestoreGridLayout(this.Name);
            //GridView view = (sender as SearchLookUpEdit).Properties.View;
            //McREAD.Utilities.CFunctions.RestoreLayoutFromXML(this.Name + this.gridViewContact.Name, view);
        }

        private void lookUpEditPersonnel_CloseUp(object sender, DevExpress.XtraEditors.Controls.CloseUpEventArgs e)
        {
            lookUpEditPersonnel.SaveGridLayout(this.Name);
        }

        private void lookUpEditPersonnel_Popup(object sender, EventArgs e)
        {
            lookUpEditPersonnel.RestoreGridLayout(this.Name);
        }

        private void lookUpEditCustomer_Properties_Popup(object sender, EventArgs e)
        {
            lookUpEditCustomer.RestoreGridLayout(this.Name);
        }


        public Bank BankSelected
        {
            get { return bankSelected; }
            set
            {
                bankSelected = value;
            }
        }

        public int SourceFundSubsidiaryAccountId
        {
            get; set;
        }

        public void SetDefaultCreditAccountId(int? creditAccountId)
        {
            this.lookUpEditSourceFundAccountId.EditValue = (int)creditAccountId;
            this.CreditAccountId = creditAccountId;
        }
        private void lookUpEditSourceFundAccountId_EditValueChanged(object sender, EventArgs e)
        {
            SearchLookUpEdit sndr = sender as SearchLookUpEdit;
            if (sndr.EditValue != null)
            {
                GridView view = sndr.Properties.View;
                DataViewRecord rec = view.GetFocusedRow() as DataViewRecord;
                int val;
                if (rec != null)
                {
                    val = Convert.ToInt32(rec["SubsidiaryAccountId"]);
                    SourceFundSubsidiaryAccountId = Convert.ToInt32(val);
                    SubsidiaryAccount subsidiary = SubsidiaryAccount.GetBySubsidiaryAccountId(Convert.ToInt32(val));
                    this.CreditAccountId = subsidiary.AccountId;
                    BankSelected = Bank.GetBankByAccountId(Convert.ToInt32(this.CreditAccountId));
                    if (BankSelected != null)
                    {
                        if (BankSelected.AccountType != null)
                            if (BankSelected.AccountType.ToUpper() == "CHECKING")
                            {
                                RaiseOnCheckIssuanceEnabledEvent();
                            }
                            else
                            {
                                RaiseOnCheckIssuanceDisabledEvent();
                            }
                    }
                }
            }
        }

        private void lookUpEditSourceFundAccountId_Popup(object sender, EventArgs e)
        {
            lookUpEditSourceFundAccountId.RestoreGridLayout(this.Name);
        }

        private void lookUpEditSourceFundAccountId_CloseUp(object sender, DevExpress.XtraEditors.Controls.CloseUpEventArgs e)
        {
            lookUpEditSourceFundAccountId.SaveGridLayout(this.Name);
        }

        private void searchLookUpEditView_PopupMenuShowing(object sender, PopupMenuShowingEventArgs e)
        {
            GridView view = sender as GridView;
            view.GridView_PopupMenuShowing(sender, e);

        }

        private void xctlNameType1_OnSubsidiarySelectedEvent(object sender, EventArgs e)
        {
            this.Customer = null;
            this.Member = null;
            this.Branch = null;
            this.Contact = null;
            this.Provider = null;
            this.ClientId = null;
            this.PersonnelId = null;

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
                            //textEditAddress.Text = SubsidiaryAccountAddress.Address1 + SubsidiaryAccountAddress.Address2;
                        }
                    }
                    //if (xpCollectionARConfig != null)
                    //    if (xpCollectionARConfig.Count == 1)
                    //    {
                    //        foreach (AccountsReceivableConfig item in xpCollectionARConfig)
                    //        {
                    //            // CurrentARTrade = new AccountsReceivableTrade();
                    //            ARTradeList = AccountsReceivableTrade.GetAccountsReceivableTradeBySubsidiaryAccountIdAndAccountId(SubsidiaryAccount.SubsidiaryAccountId, Convert.ToInt32(item.DebitAccountId));
                    //            arConfig = item;
                    //            lookUpEditARAccountId.Enabled = false;
                    //        }

                    //    }
                    this.VoucherHeaderName = SubsidiaryAccount.AccountName;
                    eventArgs = new EntitySelectionDialogEventArgs();
                    eventArgs.SubsidiaryAccountId = this.SubsidiaryAccountId;

                    if (lastSubsidiaryAccountId != null)
                    {
                        if (!lastSubsidiaryAccountId.Equals(this.SubsidiaryAccountId))
                        {
                            lastSubsidiaryAccountId = this.SubsidiaryAccountId;
                            RaiseOnSubsidiaryAccountSelectedEvent();
                        }
                    }
                    else
                    {
                        lastSubsidiaryAccountId = this.SubsidiaryAccountId;
                        RaiseOnSubsidiaryAccountSelectedEvent();
                    }
                }
            }


        }

        private void lookUpEditDocNo_DoubleClick(object sender, EventArgs e)
        {
            LookUpEdit source = sender as LookUpEdit;
            source.Properties.TextEditStyle = DevExpress.XtraEditors.Controls.TextEditStyles.Standard;
            source.ToolTip = "Please enter new series";
            source.ReadOnly = true;
            source.Properties.AcceptEditorTextAsNewValue = DevExpress.Utils.DefaultBoolean.True;
        }

        private void xctlNameType1_OnBranchSelectedEvent(object sender, EventArgs e)
        {
            this.Customer = null;
            this.Member = null;
            this.Personnel = null;
            this.Contact = null;
            this.Provider = null;
            this.SubsidiaryAccount = null;
            this.ClientId = null;

            ContactInfo BranchAddress;

            if (this.xctlEntityType1.BranchId != null)
            {
                Branch = Branch.GetByBranchId(Convert.ToInt32(this.xctlEntityType1.BranchId));
                if (Branch != null)
                {
                    this.BranchId = Branch.BranchId;

                    if (Branch.ContactInfoId > 0)
                    {
                        BranchAddress = new ContactInfo();
                        if (Branch.BranchContactInfoId > 0)
                        {
                            BranchAddress = ContactInfo.GetByContactInfoId(Convert.ToInt32(Branch.BranchContactInfoId));
                            //  textEditAddress.Text = BranchAddress.Address1 + BranchAddress.Address2;
                        }
                    }
                    //if (xpCollectionARConfig != null)
                    //    if (xpCollectionARConfig.Count == 1)
                    //    {
                    //        foreach (AccountsReceivableConfig item in xpCollectionARConfig)
                    //        {
                    //            // CurrentARTrade = new AccountsReceivableTrade();
                    //            ARTradeList = AccountsReceivableTrade.GetAccountsReceivableTradeByBranchIdAndAccountId(Branch.BranchId, Convert.ToInt32(item.DebitAccountId));
                    //            arConfig = item;
                    //            lookUpEditARAccountId.Enabled = false;
                    //        }

                    //    }

                    this.VoucherHeaderName = Branch.BranchName;
                    eventArgs = new EntitySelectionDialogEventArgs();
                    eventArgs.BranchId = this.BranchId;

                    if (lastBranchId != null)
                    {
                        if (!lastBranchId.Equals(this.BranchId))
                        {
                            lastBranchId = this.BranchId;
                            RaiseOnBranchSelectedEvent();
                        }
                    }
                    else
                    {
                        lastBranchId = this.BranchId;
                        RaiseOnBranchSelectedEvent();
                    }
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
            this.SubsidiaryAccount = null;
            this.ClientId = null;

            ContactInfo ContactAddress;

            if (this.xctlEntityType1.ContactId != null)
            {
                Contact = Contact.GetByContactId(Convert.ToInt32(this.xctlEntityType1.ContactId));
                if (Contact != null)
                {
                    this.ContactId = Contact.ContactId;

                    if (Contact.ContactInfoId > 0)
                    {
                        ContactAddress = new ContactInfo();
                        if (Contact.ContactInfoId > 0)
                        {
                            ContactAddress = ContactInfo.GetByContactInfoId(Convert.ToInt32(Contact.ContactInfoId));
                            // textEditAddress.Text = ContactAddress.Address1 + ContactAddress.Address2;
                        }
                    }
                    //if (xpCollectionARConfig != null)
                    //    if (xpCollectionARConfig.Count == 1)
                    //    {
                    //        foreach (AccountsReceivableConfig item in xpCollectionARConfig)
                    //        {
                    //            // CurrentARTrade = new AccountsReceivableTrade();
                    //            ARTradeList = AccountsReceivableTrade.GetAccountsReceivableTradeByContactIdAndAccountId(Contact.ContactId, Convert.ToInt32(item.DebitAccountId));
                    //            arConfig = item;
                    //            lookUpEditARAccountId.Enabled = false;
                    //        }

                    //    }


                    this.VoucherHeaderName = Contact.ContactName;
                    eventArgs = new EntitySelectionDialogEventArgs();
                    eventArgs.ContactId = this.ContactId;


                    if (lastContactId != null)
                    {
                        if (!lastContactId.Equals(this.ContactId))
                        {
                            lastContactId = this.ContactId;
                            RaiseOnContactSelectedEvent();
                        }
                    }
                    else
                    {
                        lastContactId = this.ContactId;
                        RaiseOnContactSelectedEvent();
                    }
                }
            }



        }

        public virtual void xctlNameType1_OnCustomerSelectedEvent(object sender, EventArgs e)
        {
            this.Member = null;
            this.Branch = null;
            this.Personnel = null;
            this.Contact = null;
            this.Provider = null;
            this.SubsidiaryAccount = null;
            this.ClientId = null;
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
                            // textEditAddress.Text = CustomerAddress.Address1 + CustomerAddress.Address2;
                        }
                    }
                    //if (xpCollectionARConfig != null)
                    //    if (xpCollectionARConfig.Count == 1)
                    //    {
                    //        foreach (AccountsReceivableConfig item in xpCollectionARConfig)
                    //        {
                    //            // CurrentARTrade = new AccountsReceivableTrade();
                    //            ARTradeList = AccountsReceivableTrade.GetAccountsReceivableTradeByCustomerIdAndAccountId(Customer.CustomerId, Convert.ToInt32(item.DebitAccountId));
                    //            arConfig = item;
                    //            lookUpEditARAccountId.Enabled = false;
                    //        }

                    //    }
                    // this.VoucherHeaderName = lok.Text;

                    if (this.VoucherHeaderName == "")
                    {
                        //Customer custo = new Customer();
                        //custo = custo.Load(Convert.ToInt32(this.CustomerId));
                        this.VoucherHeaderName = Customer.CustomerName;
                        //             
                    }
                    else
                    {
                        if (this.VoucherHeaderName.ToString().ToLower().Contains("walk-in"))
                        {
                            this.layoutControlItemName.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Always;
                        }
                    }
                    // else
                    eventArgs = new EntitySelectionDialogEventArgs();
                    eventArgs.CustomerId = this.CustomerId;
                    //VoucherHeaderName = Provider.ProviderName;


                    if (lastCustomerId != null)
                    {
                        if (!lastCustomerId.Equals(this.CustomerId))
                        {
                            lastCustomerId = this.CustomerId;
                            RaiseOnCustomerSelectedEvent();
                        }
                    }
                    else
                    {
                        lastCustomerId = this.CustomerId;
                        RaiseOnCustomerSelectedEvent();
                    }
                }
            }
        }

        public int? MemberId
        {
            get; set;
        }
        private void xctlNameType1_OnMemberSelectedEvent(object sender, EventArgs e)
        {
            this.Customer = null;
            this.Branch = null;
            this.Personnel = null;
            this.Contact = null;
            this.Provider = null;
            this.SubsidiaryAccount = null;
            this.ClientId = null;

            ContactInfo MemberAddress;

            if (this.xctlEntityType1.MemberId != null)
            {
                Member = Member.GetByMemberId(Convert.ToInt32(this.xctlEntityType1.MemberId));
                if (Member != null)
                {
                    this.MemberId = Member.MemberId;
                    if (Member.ContactInfoId > 0)
                    {
                        MemberAddress = new ContactInfo();
                        if (Member.ContactInfoId > 0)
                        {
                            MemberAddress = ContactInfo.GetByContactInfoId(Convert.ToInt32(Member.ContactInfoId));
                            //textEditAddress.Text = MemberAddress.Address1 + MemberAddress.Address2;
                        }
                    }
                    //if (xpCollectionARConfig != null)
                    //    if (xpCollectionARConfig.Count == 1)
                    //    {
                    //        foreach (AccountsReceivableConfig item in xpCollectionARConfig)
                    //        {
                    //            // CurrentARTrade = new AccountsReceivableTrade();
                    //            ARTradeList = AccountsReceivableTrade.GetAccountsReceivableTradeByMemberIdAndAccountId(Member.MemberId, Convert.ToInt32(item.DebitAccountId));
                    //            arConfig = item;
                    //            lookUpEditARAccountId.Enabled = false;
                    //        }

                    //    }


                    //  Member member = Member.GetByMemberId(Convert.ToInt32(this.MemberId));
                    this.VoucherHeaderName = Member.MemberName;
                    eventArgs = new EntitySelectionDialogEventArgs();
                    eventArgs.MemberId = this.MemberId;


                    if (lastMemberId != null)
                    {
                        if (!lastMemberId.Equals(this.MemberId))
                        {
                            lastMemberId = this.MemberId;
                            RaiseOnMemberSelectedEvent();
                        }
                    }
                    else
                    {
                        lastMemberId = this.MemberId;
                        RaiseOnMemberSelectedEvent();
                    }
                }
            }

        }

        private void xctlNameType1_OnPersonnelSelectedEvent(object sender, EventArgs e)
        {
            this.Customer = null;
            this.Member = null;
            this.Branch = null;
            this.Contact = null;
            this.SubsidiaryAccount = null;
            this.Provider = null;
            this.ClientId = null;

            ContactInfo PersonnelAddress;

            if (this.xctlEntityType1.PersonnelId != null)
            {
                Personnel = Personnel.GetByPersonnelId(Convert.ToInt32(this.xctlEntityType1.PersonnelId));
                if (Personnel != null)
                {
                    this.PersonnelId = Personnel.PersonnelId;
                    if (Personnel.ContactInfoId > 0)
                    {
                        PersonnelAddress = new ContactInfo();
                        if (Personnel.ContactInfoId > 0)
                        {
                            PersonnelAddress = ContactInfo.GetByContactInfoId(Convert.ToInt32(Personnel.ContactInfoId));
                            //textEditAddress.Text = PersonnelAddress.Address1 + PersonnelAddress.Address2;
                        }
                    }
                    //if (xpCollectionARConfig != null)
                    //    if (xpCollectionARConfig.Count == 1)
                    //    {
                    //        foreach (AccountsReceivableConfig item in xpCollectionARConfig)
                    //        {
                    //            // CurrentARTrade = new AccountsReceivableTrade();
                    //            ARTradeList = AccountsReceivableTrade.GetAccountsReceivableTradeByPersonnelIdAndAccountId(Personnel.PersonnelId, Convert.ToInt32(item.DebitAccountId));
                    //            arConfig = item;
                    //            lookUpEditARAccountId.Enabled = false;
                    //        }

                    //    }
                    this.VoucherHeaderName = Personnel.PersonName;
                    eventArgs = new EntitySelectionDialogEventArgs();
                    eventArgs.PersonnelId = this.PersonnelId;


                    if (lastPersonnelId != null)
                    {
                        if (!lastPersonnelId.Equals(this.PersonnelId))
                        {
                            lastPersonnelId = this.PersonnelId;
                            RaiseOnPersonnelSelectedEvent();
                        }
                    }
                    else
                    {
                        lastPersonnelId = this.PersonnelId;
                        RaiseOnPersonnelSelectedEvent();
                    }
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
            this.SubsidiaryAccount = null;
            this.ClientId = null;

            ContactInfo ProviderAddress;

            if (this.xctlEntityType1.ProviderId != null)
            {
                Provider = Provider.GetByProviderId(Convert.ToInt32(this.xctlEntityType1.ProviderId));

                if (Provider != null)
                {
                    this.ProviderId = Provider.ProviderId;
                    if (Provider.ContactInfoId > 0)
                    {
                        ProviderAddress = new ContactInfo();
                        if (Provider.ContactInfoId > 0)
                        {
                            ProviderAddress = ContactInfo.GetByContactInfoId(Convert.ToInt32(Provider.ContactInfoId));
                            // textEditAddress.Text = ProviderAddress.Address1 + ProviderAddress.Address2;
                        }
                    }
                    //if (xpCollectionARConfig != null)
                    //    if (xpCollectionARConfig.Count == 1)
                    //    {
                    //        foreach (AccountsReceivableConfig item in xpCollectionARConfig)
                    //        {
                    //            // CurrentARTrade = new AccountsReceivableTrade();
                    //            ARTradeList = AccountsReceivableTrade.GetAccountsReceivableTradeByProviderIdAndAccountId(Provider.ProviderId, Convert.ToInt32(item.DebitAccountId));
                    //            arConfig = item;
                    //            lookUpEditARAccountId.Enabled = false;
                    //        }

                    //    }

                    VoucherHeaderName = Provider.ProviderName;
                    eventArgs = new EntitySelectionDialogEventArgs();
                    eventArgs.ProviderId = this.ProviderId;


                    if (lastProviderId != null)
                    {
                        if (!lastProviderId.Equals(this.ProviderId))
                        {
                            lastProviderId = this.ProviderId;
                            RaiseOnProviderSelectedEvent();
                        }
                    }
                    else
                    {
                        lastProviderId = this.ProviderId;
                        RaiseOnProviderSelectedEvent();
                    }

                }
            }
        }



        private void xctlNameType1_OnClientSelectedEvent(object sender, EventArgs e)
        {
            this.Customer = null;
            this.Member = null;
            this.Branch = null;
            this.Personnel = null;
            this.Contact = null;
            this.SubsidiaryAccount = null;
            this.ClientId = null;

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
                            // textEditAddress.Text = ClientAddress.Address1 + ClientAddress.Address2;
                        }
                    }
                    //if (xpCollectionARConfig != null)
                    //    if (xpCollectionARConfig.Count == 1)
                    //    {
                    //        foreach (AccountsReceivableConfig item in xpCollectionARConfig)
                    //        {
                    //            // CurrentARTrade = new AccountsReceivableTrade();
                    //            ARTradeList = AccountsReceivableTrade.GetAccountsReceivableTradeByClientIdAndAccountId(Client.ClientId, Convert.ToInt32(item.DebitAccountId));
                    //            arConfig = item;
                    //            lookUpEditARAccountId.Enabled = false;
                    //        }

                    //    }

                    VoucherHeaderName = Client.ClientName;
                    eventArgs = new EntitySelectionDialogEventArgs();
                    eventArgs.ClientId = this.ClientId;


                    if (lastClientId != null)
                    {
                        if (!lastClientId.Equals(this.ClientId))
                        {
                            lastClientId = this.ClientId;
                            RaiseOnClientSelectedEvent();
                        }
                    }
                    else
                    {
                        lastClientId = this.ClientId;
                        RaiseOnClientSelectedEvent();
                    }

                }
            }
        }



      

        private void xctlEntityType1_OnSubsidiaryAccountSelectedEvent(object sender, EventArgs e)
        {
            this.Customer = null;
            this.Member = null;
            this.Branch = null;
            this.Contact = null;
            this.Provider = null;
            this.ClientId = null;
            this.PersonnelId = null;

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
                            //textEditAddress.Text = SubsidiaryAccountAddress.Address1 + SubsidiaryAccountAddress.Address2;
                        }
                    }
                    //if (xpCollectionARConfig != null)
                    //    if (xpCollectionARConfig.Count == 1)
                    //    {
                    //        foreach (AccountsReceivableConfig item in xpCollectionARConfig)
                    //        {
                    //            // CurrentARTrade = new AccountsReceivableTrade();
                    //            ARTradeList = AccountsReceivableTrade.GetAccountsReceivableTradeBySubsidiaryAccountIdAndAccountId(SubsidiaryAccount.SubsidiaryAccountId, Convert.ToInt32(item.DebitAccountId));
                    //            arConfig = item;
                    //            lookUpEditARAccountId.Enabled = false;
                    //        }

                    //    }
                    this.VoucherHeaderName = SubsidiaryAccount.AccountName;
                    eventArgs = new EntitySelectionDialogEventArgs();
                    eventArgs.SubsidiaryAccountId = this.SubsidiaryAccountId;
                    
                    if (lastSubsidiaryAccountId != null)
                    {
                        if (!lastSubsidiaryAccountId.Equals(this.SubsidiaryAccountId))
                        {
                            lastSubsidiaryAccountId = this.SubsidiaryAccountId;
                            RaiseOnSubsidiaryAccountSelectedEvent();
                        }
                    }
                    else
                        RaiseOnSubsidiaryAccountSelectedEvent();
                }
            }

        }

        private void xctlEntityType1_OnEntityTypeChangedEvent(object sender, EventArgs e)
        {

        }

        public void ChangeCaption(string DocCode)
        {
            this.layoutControlItemDocNo.Text = DocCode + " No:";
        }

        public void ShowEntities()
        {
            this.xctlEntityType1.ShowDefinedEntity();
        }


        private void textEditDocReference_DoubleClick(object sender, EventArgs e)
        {
            if (this.DocCode == "JV")
            {
                Enterprise.Controls.Dialogs.xdlgVoucherHeader xdlg = new Dialogs.xdlgVoucherHeader();
                //if (this.iBranchesSelection.EditValue != null)
                //    strWhere = " DocCode='" + this.DocCode + "'  AND HostBranchId IN (" + this.iBranchesSelection.EditValue.ToString() + ")";
                //else

                if (HostBranchId == null || HostBranchId == 0)
                    HostBranchId = Globals.DefaultBranch.BranchId;

                xdlg.strWhereClause = " DocCode='" + this.DocCode + "'  AND HostBranchId=" + HostBranchId.ToString();


                xdlg.ShowDialog();
                if (xdlg.DialogResult == DialogResult.OK)
                {
                    this.textEditDocReference.EditValue = xdlg.VoucherDocumentInfo.DocNo + (xdlg.VoucherDocumentInfo.ReferenceDoc != null ? "/" + xdlg.VoucherDocumentInfo.ReferenceDoc : "");

                    this.ReferenceVoucherHeader = xdlg.VoucherHeader;
                    this.ReferenceVoucherDocumentInfo = xdlg.VoucherDocumentInfo;
                    this.ReferenceVoucherHeaderInfo = xdlg.VoucherHeaderInfo;
                }
            }
            else
            {
                Enterprise.Controls.Dialogs.xdlgDocumentInfo xdlg = new Dialogs.xdlgDocumentInfo();
                xdlg.ShowDialog();
                if (xdlg.DialogResult == DialogResult.OK)
                {
                    this.textEditDocReference.EditValue = xdlg.DocumentInfo.DocNo + (xdlg.DocumentInfo.ReferenceDoc != null ? "/" + xdlg.DocumentInfo.ReferenceDoc : "");

                    // this.ReferenceVoucherHeader = xdlg.VoucherHeader;
                    this.ReferenceVoucherDocumentInfo = xdlg.DocumentInfo;
                    // this.ReferenceVoucherHeaderInfo = xdlg.VoucherHeaderInfo;
                }
            }
        }

        private void xctlCashReceiptDocument1_OnDocCodeChangedEvent(object sender, EventArgs e)
        {
            this.DocCode = xctlCashReceiptDocument1.DocCode;
            GetNextDocNo();
        }

        private void lookUpEditCustomer_AddNewValue(object sender, DevExpress.XtraEditors.Controls.AddNewValueEventArgs e)
        {

        }

        public string SelectedHostBranchIds
        {
            get;
            set;
        }
        public int? DepartmentId { get;  set; }
        public int? DivisionId { get;  set; }
        public int? SectionId { get; set; }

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
            this.lookUpEditCostCenter.Properties.DataSource = this.xpDataViewCostCenter;


            this.xpDataViewCostCenter.LoadData();

        }

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            DevExpress.Utils.SuperToolTip superToolTip1 = new DevExpress.Utils.SuperToolTip();
            DevExpress.Utils.ToolTipItem toolTipItem1 = new DevExpress.Utils.ToolTipItem();
            this.layoutControlHeader = new Enterprise.Controls.DerivedClasses.McLayoutControl();
            this.textEditDocNo = new DevExpress.XtraEditors.TextEdit();
            this.lookUpEditPreparedBy = new DevExpress.XtraEditors.LookUpEdit();
            this.xpDataViewPersonnel1 = new Enterprise.Controls.InheritedControls.xpDataViewPersonnel();
            this.xctlCashReceiptDocument1 = new Enterprise.Controls.xctlCashReceiptDocument();
            this.checkEditIsForLiquidation = new DevExpress.XtraEditors.CheckEdit();
            this.xctlEntityType1 = new Enterprise.Controls.xctlEntityType();
            this.lookUpEditBranch = new DevExpress.XtraEditors.LookUpEdit();
            this.xpDataViewBranch1 = new Enterprise.Controls.InheritedControls.xpDataViewBranch();
            this.textEditName = new DevExpress.XtraEditors.TextEdit();
            this.textEditDocReference = new DevExpress.XtraEditors.TextEdit();
            this.textEditParticulars = new DevExpress.XtraEditors.TextEdit();
            this.radioGroupNameType = new DevExpress.XtraEditors.RadioGroup();
            this.dateEditTransactionDate = new DevExpress.XtraEditors.DateEdit();
            this.lookUpEditProvider = new DevExpress.XtraEditors.SearchLookUpEdit();
            this.xpDataViewProviders1 = new Enterprise.Controls.InheritedControls.xpDataViewProvider();
            this.searchLookUpEditProviderView = new DevExpress.XtraGrid.Views.Grid.GridView();
            this.colProviderId = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colProviderName = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colAddress1 = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colContactPerson = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colAddress2 = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colEmail = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colFax = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colPhone = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colShortName = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colContactTitle = new DevExpress.XtraGrid.Columns.GridColumn();
            this.lookUpEditCustomer = new DevExpress.XtraEditors.SearchLookUpEdit();
            this.xpDataViewCustomer1 = new Enterprise.Controls.InheritedControls.xpDataViewCustomer();
            this.gridViewCustomer = new DevExpress.XtraGrid.Views.Grid.GridView();
            this.colCustomerId = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colCustomerName = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colContactPerson1 = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colCustomerType = new DevExpress.XtraGrid.Columns.GridColumn();
            this.lookUpEditPersonnel = new DevExpress.XtraEditors.SearchLookUpEdit();
            this.gridViewPersonnel = new DevExpress.XtraGrid.Views.Grid.GridView();
            this.colPersonName = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colPersonnelId = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colAddress12 = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colAddress21 = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colPhone2 = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colFax2 = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colEmail2 = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colBranchId = new DevExpress.XtraGrid.Columns.GridColumn();
            this.lookUpEditContact = new DevExpress.XtraEditors.SearchLookUpEdit();
            this.xpDataViewContact1 = new Enterprise.Controls.InheritedControls.xpDataViewContact();
            this.gridViewContact = new DevExpress.XtraGrid.Views.Grid.GridView();
            this.colContactName = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colContactId = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colNickName = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colAddress11 = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colEmail1 = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colFax1 = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colPhone1 = new DevExpress.XtraGrid.Columns.GridColumn();
            this.lookUpEditSourceFundAccountId = new DevExpress.XtraEditors.SearchLookUpEdit();
            this.xpDataViewSourceFund = new DevExpress.Xpo.XPDataView(this.components);
            this.searchLookUpEdit1View = new DevExpress.XtraGrid.Views.Grid.GridView();
            this.lookUpEditCostCenter = new Enterprise.Controls.DerivedClasses.McSearchLookUpEdit();
            this.xpDataViewCostCenter = new Enterprise.Controls.InheritedControls.XPDataView();
            this.mcSearchLookUpEditCostCenterView = new Enterprise.Controls.DerivedClasses.McGridView();
            this.colCostCenterName = new Enterprise.Controls.DerivedClasses.McGridColumn();
            this.colCostCenterId = new Enterprise.Controls.DerivedClasses.McGridColumn();
            this.lookUpEditDocNo = new DevExpress.XtraEditors.LookUpEdit();
            this.xpDataViewDocumentInfo = new Enterprise.Controls.InheritedControls.XPDataView();
            this.layoutControlItemIsForLiquidation = new DevExpress.XtraLayout.LayoutControlItem();
            this.layoutControlItemSourceFundAccountId = new DevExpress.XtraLayout.LayoutControlItem();
            this.layoutControlItemSupplier = new DevExpress.XtraLayout.LayoutControlItem();
            this.layoutControlItemContact = new DevExpress.XtraLayout.LayoutControlItem();
            this.layoutControlItemPersonnel = new DevExpress.XtraLayout.LayoutControlItem();
            this.layoutControlItemCustomer = new DevExpress.XtraLayout.LayoutControlItem();
            this.layoutControlItemName = new DevExpress.XtraLayout.LayoutControlItem();
            this.layoutControlItemNameType = new DevExpress.XtraLayout.LayoutControlItem();
            this.layoutControlItemCashReceiptDocument = new DevExpress.XtraLayout.LayoutControlItem();
            this.layoutControlItemDocNo = new DevExpress.XtraLayout.LayoutControlItem();
            this.layoutControlGroup1 = new DevExpress.XtraLayout.LayoutControlGroup();
            this.layoutControlItemDocReference = new DevExpress.XtraLayout.LayoutControlItem();
            this.layoutControlItemParticulars = new DevExpress.XtraLayout.LayoutControlItem();
            this.layoutControlItemPreparedBy = new DevExpress.XtraLayout.LayoutControlItem();
            this.layoutControlItemCostCenter = new DevExpress.XtraLayout.LayoutControlItem();
            this.layoutControlItemEntityType = new DevExpress.XtraLayout.LayoutControlItem();
            this.layoutControlItemBranch = new DevExpress.XtraLayout.LayoutControlItem();
            this.layoutControlItemCurrentDocNo = new DevExpress.XtraLayout.LayoutControlItem();
            this.layoutControlItemTransactionDate = new DevExpress.XtraLayout.LayoutControlItem();
            this.fillByBranchIdToolStrip = new System.Windows.Forms.ToolStrip();
            this.branchIdToolStripLabel = new System.Windows.Forms.ToolStripLabel();
            this.branchIdToolStripTextBox = new System.Windows.Forms.ToolStripTextBox();
            this.fillByBranchIdToolStripButton = new System.Windows.Forms.ToolStripButton();
            this.xpDataViewChartOfAccount1 = new Enterprise.Controls.InheritedControls.xpDataViewChartOfAccount();
            this.xpViewDivision = new DevExpress.Xpo.XPView(this.components);
            this.costCenterBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.enterpriseDataset = new Enterprise.Controls.EnterpriseDataset();
            this.documentInfoViewTableAdapter = new Enterprise.Controls.EnterpriseDatasetTableAdapters.DocumentInfoViewTableAdapter();
            this.documentInfoViewBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.layoutControlItemControlHeader = new DevExpress.XtraLayout.LayoutControlItem();
            ((System.ComponentModel.ISupportInitialize)(this.Root)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControl)).BeginInit();
            this.layoutControl.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlHeader)).BeginInit();
            this.layoutControlHeader.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.textEditDocNo.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lookUpEditPreparedBy.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.xpDataViewPersonnel1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.checkEditIsForLiquidation.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lookUpEditBranch.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.xpDataViewBranch1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.textEditName.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.textEditDocReference.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.textEditParticulars.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.radioGroupNameType.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dateEditTransactionDate.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dateEditTransactionDate.Properties.CalendarTimeProperties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lookUpEditProvider.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.xpDataViewProviders1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.searchLookUpEditProviderView)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lookUpEditCustomer.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.xpDataViewCustomer1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridViewCustomer)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lookUpEditPersonnel.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridViewPersonnel)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lookUpEditContact.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.xpDataViewContact1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridViewContact)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lookUpEditSourceFundAccountId.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.xpDataViewSourceFund)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.searchLookUpEdit1View)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lookUpEditCostCenter.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.xpDataViewCostCenter)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.mcSearchLookUpEditCostCenterView)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lookUpEditDocNo.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.xpDataViewDocumentInfo)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItemIsForLiquidation)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItemSourceFundAccountId)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItemSupplier)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItemContact)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItemPersonnel)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItemCustomer)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItemName)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItemNameType)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItemCashReceiptDocument)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItemDocNo)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlGroup1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItemDocReference)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItemParticulars)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItemPreparedBy)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItemCostCenter)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItemEntityType)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItemBranch)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItemCurrentDocNo)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItemTransactionDate)).BeginInit();
            this.fillByBranchIdToolStrip.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.xpDataViewChartOfAccount1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.xpViewDivision)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.costCenterBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.enterpriseDataset)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.documentInfoViewBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItemControlHeader)).BeginInit();
            this.SuspendLayout();
            // 
            // Root
            // 
            this.Root.Items.AddRange(new DevExpress.XtraLayout.BaseLayoutItem[] {
            this.layoutControlItemControlHeader});
            this.Root.Size = new System.Drawing.Size(1465, 158);
            // 
            // layoutControl
            // 
            this.layoutControl.Controls.Add(this.layoutControlHeader);
            this.layoutControl.Margin = new System.Windows.Forms.Padding(4);
            this.layoutControl.OptionsCustomizationForm.DesignTimeCustomizationFormPositionAndSize = new System.Drawing.Rectangle(243, 47, 650, 400);
            this.layoutControl.OptionsCustomizationForm.ShowPropertyGrid = true;
            this.layoutControl.OptionsSerialization.RestoreAppearanceItemCaption = true;
            this.layoutControl.OptionsSerialization.RestoreAppearanceTabPage = true;
            this.layoutControl.OptionsSerialization.RestoreGroupEnabled = true;
            this.layoutControl.OptionsSerialization.RestoreGroupPadding = true;
            this.layoutControl.OptionsSerialization.RestoreGroupSpacing = true;
            this.layoutControl.OptionsSerialization.RestoreLayoutGroupAppearanceGroup = true;
            this.layoutControl.OptionsSerialization.RestoreLayoutItemEnabled = true;
            this.layoutControl.OptionsSerialization.RestoreLayoutItemPadding = true;
            this.layoutControl.OptionsSerialization.RestoreLayoutItemSpacing = true;
            this.layoutControl.OptionsSerialization.RestoreRootGroupPadding = true;
            this.layoutControl.OptionsSerialization.RestoreRootGroupSpacing = true;
            this.layoutControl.OptionsSerialization.RestoreTabbedGroupPadding = true;
            this.layoutControl.OptionsSerialization.RestoreTabbedGroupSpacing = true;
            this.layoutControl.OptionsSerialization.RestoreTextToControlDistance = true;
            this.layoutControl.OptionsSerialization.StoreAppearance = DevExpress.Utils.DefaultBoolean.True;
            this.layoutControl.OptionsSerialization.StoreEnabledState = DevExpress.Utils.DefaultBoolean.True;
            this.layoutControl.OptionsSerialization.StorePrintOptions = DevExpress.Utils.DefaultBoolean.True;
            this.layoutControl.OptionsSerialization.StoreSpaceOptions = DevExpress.Utils.DefaultBoolean.True;
            this.layoutControl.OptionsSerialization.StoreText = DevExpress.Utils.DefaultBoolean.True;
            this.layoutControl.OptionsView.AllowGlyphSkinning = true;
            this.layoutControl.Size = new System.Drawing.Size(1465, 158);
            this.layoutControl.PopupMenuShowing += new DevExpress.XtraLayout.PopupMenuShowingEventHandler(this.layoutControl_PopupMenuShowing);
            // 
            // layoutControlHeader
            // 
            this.layoutControlHeader.Controls.Add(this.textEditDocNo);
            this.layoutControlHeader.Controls.Add(this.lookUpEditPreparedBy);
            this.layoutControlHeader.Controls.Add(this.xctlCashReceiptDocument1);
            this.layoutControlHeader.Controls.Add(this.checkEditIsForLiquidation);
            this.layoutControlHeader.Controls.Add(this.xctlEntityType1);
            this.layoutControlHeader.Controls.Add(this.lookUpEditBranch);
            this.layoutControlHeader.Controls.Add(this.textEditName);
            this.layoutControlHeader.Controls.Add(this.textEditDocReference);
            this.layoutControlHeader.Controls.Add(this.textEditParticulars);
            this.layoutControlHeader.Controls.Add(this.radioGroupNameType);
            this.layoutControlHeader.Controls.Add(this.dateEditTransactionDate);
            this.layoutControlHeader.Controls.Add(this.lookUpEditProvider);
            this.layoutControlHeader.Controls.Add(this.lookUpEditCustomer);
            this.layoutControlHeader.Controls.Add(this.lookUpEditPersonnel);
            this.layoutControlHeader.Controls.Add(this.lookUpEditContact);
            this.layoutControlHeader.Controls.Add(this.lookUpEditSourceFundAccountId);
            this.layoutControlHeader.Controls.Add(this.lookUpEditCostCenter);
            this.layoutControlHeader.Controls.Add(this.lookUpEditDocNo);
            this.layoutControlHeader.CurrentLayoutControlItem = null;
            this.layoutControlHeader.HiddenItems.AddRange(new DevExpress.XtraLayout.BaseLayoutItem[] {
            this.layoutControlItemIsForLiquidation,
            this.layoutControlItemSourceFundAccountId,
            this.layoutControlItemSupplier,
            this.layoutControlItemContact,
            this.layoutControlItemPersonnel,
            this.layoutControlItemCustomer,
            this.layoutControlItemName,
            this.layoutControlItemNameType,
            this.layoutControlItemCashReceiptDocument,
            this.layoutControlItemDocNo,
            this.layoutControlItemBranch,
            this.layoutControlItemCostCenter});
            this.layoutControlHeader.IsResizing = false;
            this.layoutControlHeader.Location = new System.Drawing.Point(12, 12);
            this.layoutControlHeader.Name = "layoutControlHeader";
            this.layoutControlHeader.OptionsCustomizationForm.DesignTimeCustomizationFormPositionAndSize = new System.Drawing.Rectangle(451, 596, 650, 400);
            this.layoutControlHeader.OptionsCustomizationForm.ShowPropertyGrid = true;
            this.layoutControlHeader.OptionsSerialization.RestoreAppearanceItemCaption = true;
            this.layoutControlHeader.OptionsSerialization.RestoreLayoutItemEnabled = true;
            this.layoutControlHeader.OptionsSerialization.StoreAppearance = DevExpress.Utils.DefaultBoolean.True;
            this.layoutControlHeader.OptionsSerialization.StorePrintOptions = DevExpress.Utils.DefaultBoolean.True;
            this.layoutControlHeader.OptionsSerialization.StoreSpaceOptions = DevExpress.Utils.DefaultBoolean.True;
            this.layoutControlHeader.OptionsSerialization.StoreText = DevExpress.Utils.DefaultBoolean.True;
            this.layoutControlHeader.ParentFormName = null;
            this.layoutControlHeader.Root = this.layoutControlGroup1;
            this.layoutControlHeader.Size = new System.Drawing.Size(1441, 134);
            this.layoutControlHeader.TabIndex = 0;
            this.layoutControlHeader.Text = "layoutControl1";
            this.layoutControlHeader.PopupMenuShowing += new DevExpress.XtraLayout.PopupMenuShowingEventHandler(this.layoutControl_PopupMenuShowing);
            this.layoutControlHeader.DoubleClick += new System.EventHandler(this.layoutControlHeader_DoubleClick);
            // 
            // textEditDocNo
            // 
            this.textEditDocNo.Location = new System.Drawing.Point(120, 4);
            this.textEditDocNo.Name = "textEditDocNo";
            this.textEditDocNo.Properties.Appearance.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textEditDocNo.Properties.Appearance.Options.UseFont = true;
            this.textEditDocNo.Properties.ReadOnly = true;
            this.textEditDocNo.Size = new System.Drawing.Size(418, 26);
            this.textEditDocNo.StyleController = this.layoutControlHeader;
            this.textEditDocNo.TabIndex = 20;
            this.textEditDocNo.EditValueChanged += new System.EventHandler(this.textEditDocNo_EditValueChanged);
            this.textEditDocNo.DoubleClick += new System.EventHandler(this.textEditDocNo_DoubleClick);
            this.textEditDocNo.MouseLeave += new System.EventHandler(this.textEditDocNo_MouseLeave);
            // 
            // lookUpEditPreparedBy
            // 
            this.lookUpEditPreparedBy.Location = new System.Drawing.Point(1193, 34);
            this.lookUpEditPreparedBy.Name = "lookUpEditPreparedBy";
            this.lookUpEditPreparedBy.Properties.Appearance.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lookUpEditPreparedBy.Properties.Appearance.Options.UseFont = true;
            this.lookUpEditPreparedBy.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.lookUpEditPreparedBy.Properties.DataSource = this.xpDataViewPersonnel1;
            this.lookUpEditPreparedBy.Properties.DisplayMember = "PersonName";
            this.lookUpEditPreparedBy.Properties.NullText = "";
            this.lookUpEditPreparedBy.Properties.ValueMember = "PersonnelId";
            this.lookUpEditPreparedBy.Size = new System.Drawing.Size(244, 26);
            this.lookUpEditPreparedBy.StyleController = this.layoutControlHeader;
            this.lookUpEditPreparedBy.TabIndex = 19;
            // 
            // xpDataViewPersonnel1
            // 
            this.xpDataViewPersonnel1.Properties.AddRange(new DevExpress.Xpo.DataViewProperty[] {
            new DevExpress.Xpo.DataViewProperty("PersonName", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("PersonnelId", typeof(int)),
            new DevExpress.Xpo.DataViewProperty("PersonName", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("PersonnelId", typeof(int)),
            new DevExpress.Xpo.DataViewProperty("PersonName", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("PersonnelId", typeof(int)),
            new DevExpress.Xpo.DataViewProperty("PersonName", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("PersonnelId", typeof(int)),
            new DevExpress.Xpo.DataViewProperty("PersonName", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("PersonnelId", typeof(int)),
            new DevExpress.Xpo.DataViewProperty("PersonName", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("PersonnelId", typeof(int)),
            new DevExpress.Xpo.DataViewProperty("PersonName", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("PersonnelId", typeof(int)),
            new DevExpress.Xpo.DataViewProperty("PersonName", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("PersonnelId", typeof(int)),
            new DevExpress.Xpo.DataViewProperty("PersonName", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("PersonnelId", typeof(int)),
            new DevExpress.Xpo.DataViewProperty("PersonName", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("PersonnelId", typeof(int)),
            new DevExpress.Xpo.DataViewProperty("PersonName", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("PersonnelId", typeof(int)),
            new DevExpress.Xpo.DataViewProperty("PersonName", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("PersonnelId", typeof(int)),
            new DevExpress.Xpo.DataViewProperty("PersonName", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("PersonnelId", typeof(int)),
            new DevExpress.Xpo.DataViewProperty("PersonName", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("PersonnelId", typeof(int)),
            new DevExpress.Xpo.DataViewProperty("PersonName", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("PersonnelId", typeof(int)),
            new DevExpress.Xpo.DataViewProperty("PersonName", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("PersonnelId", typeof(int)),
            new DevExpress.Xpo.DataViewProperty("PersonName", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("PersonnelId", typeof(int)),
            new DevExpress.Xpo.DataViewProperty("PersonName", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("PersonnelId", typeof(int)),
            new DevExpress.Xpo.DataViewProperty("PersonName", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("PersonnelId", typeof(int)),
            new DevExpress.Xpo.DataViewProperty("PersonName", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("PersonnelId", typeof(int)),
            new DevExpress.Xpo.DataViewProperty("PersonName", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("PersonnelId", typeof(int)),
            new DevExpress.Xpo.DataViewProperty("PersonName", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("PersonnelId", typeof(int)),
            new DevExpress.Xpo.DataViewProperty("PersonName", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("PersonnelId", typeof(int)),
            new DevExpress.Xpo.DataViewProperty("PersonName", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("PersonnelId", typeof(int)),
            new DevExpress.Xpo.DataViewProperty("PersonName", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("PersonnelId", typeof(int)),
            new DevExpress.Xpo.DataViewProperty("PersonName", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("PersonnelId", typeof(int)),
            new DevExpress.Xpo.DataViewProperty("PersonName", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("PersonnelId", typeof(int)),
            new DevExpress.Xpo.DataViewProperty("PersonName", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("PersonnelId", typeof(int)),
            new DevExpress.Xpo.DataViewProperty("PersonName", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("PersonnelId", typeof(int)),
            new DevExpress.Xpo.DataViewProperty("PersonName", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("PersonnelId", typeof(int)),
            new DevExpress.Xpo.DataViewProperty("PersonName", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("PersonnelId", typeof(int)),
            new DevExpress.Xpo.DataViewProperty("PersonName", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("PersonnelId", typeof(int)),
            new DevExpress.Xpo.DataViewProperty("PersonName", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("PersonnelId", typeof(int)),
            new DevExpress.Xpo.DataViewProperty("PersonName", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("PersonnelId", typeof(int)),
            new DevExpress.Xpo.DataViewProperty("PersonName", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("PersonnelId", typeof(int)),
            new DevExpress.Xpo.DataViewProperty("PersonName", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("PersonnelId", typeof(int)),
            new DevExpress.Xpo.DataViewProperty("PersonName", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("PersonnelId", typeof(int)),
            new DevExpress.Xpo.DataViewProperty("PersonName", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("PersonnelId", typeof(int)),
            new DevExpress.Xpo.DataViewProperty("PersonName", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("PersonnelId", typeof(int)),
            new DevExpress.Xpo.DataViewProperty("PersonName", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("PersonnelId", typeof(int)),
            new DevExpress.Xpo.DataViewProperty("PersonName", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("PersonnelId", typeof(int)),
            new DevExpress.Xpo.DataViewProperty("PersonName", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("PersonnelId", typeof(int)),
            new DevExpress.Xpo.DataViewProperty("PersonName", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("PersonnelId", typeof(int)),
            new DevExpress.Xpo.DataViewProperty("PersonName", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("PersonnelId", typeof(int)),
            new DevExpress.Xpo.DataViewProperty("PersonName", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("PersonnelId", typeof(int)),
            new DevExpress.Xpo.DataViewProperty("PersonName", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("PersonnelId", typeof(int)),
            new DevExpress.Xpo.DataViewProperty("PersonName", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("PersonnelId", typeof(int)),
            new DevExpress.Xpo.DataViewProperty("PersonName", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("PersonnelId", typeof(int)),
            new DevExpress.Xpo.DataViewProperty("PersonName", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("PersonnelId", typeof(int)),
            new DevExpress.Xpo.DataViewProperty("Address1", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("Address2", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("Phone", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("Fax", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("Email", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("BranchId", typeof(int))});
            this.xpDataViewPersonnel1.Sorting.AddRange(new DevExpress.Xpo.SortProperty[] {
            new DevExpress.Xpo.SortProperty("[PersonName]", DevExpress.Xpo.DB.SortingDirection.Ascending)});
            this.xpDataViewPersonnel1.WhereClause = null;
            // 
            // xctlCashReceiptDocument1
            // 
            this.xctlCashReceiptDocument1.BranchIdColumn = null;
            this.xctlCashReceiptDocument1.DateColumn = null;
            this.xctlCashReceiptDocument1.DocCode = null;
            this.xctlCashReceiptDocument1.EndDate = new System.DateTime(((long)(0)));
            this.xctlCashReceiptDocument1.IsInCustomization = false;
            this.xctlCashReceiptDocument1.IsRestoreFromCommon = false;
            this.xctlCashReceiptDocument1.IsSaveToCommon = false;
            this.xctlCashReceiptDocument1.Location = new System.Drawing.Point(841, 94);
            this.xctlCashReceiptDocument1.Margin = new System.Windows.Forms.Padding(2);
            this.xctlCashReceiptDocument1.Name = "xctlCashReceiptDocument1";
            this.xctlCashReceiptDocument1.ParentFormName = null;
            this.xctlCashReceiptDocument1.SelectedHostBranchIds = null;
            this.xctlCashReceiptDocument1.Size = new System.Drawing.Size(596, 57);
            this.xctlCashReceiptDocument1.StartDate = new System.DateTime(((long)(0)));
            this.xctlCashReceiptDocument1.strAND = null;
            this.xctlCashReceiptDocument1.strRange = null;
            this.xctlCashReceiptDocument1.strWhere = null;
            this.xctlCashReceiptDocument1.TabIndex = 18;
            this.xctlCashReceiptDocument1.XML_LayoutPath = null;
            this.xctlCashReceiptDocument1.OnDocCodeChangedEvent += new Enterprise.Controls.xctlCashReceiptDocument.OnDocCodeChangedEventHandler(this.xctlCashReceiptDocument1_OnDocCodeChangedEvent);
            // 
            // checkEditIsForLiquidation
            // 
            this.checkEditIsForLiquidation.Location = new System.Drawing.Point(595, 292);
            this.checkEditIsForLiquidation.Name = "checkEditIsForLiquidation";
            this.checkEditIsForLiquidation.Properties.Appearance.Font = new System.Drawing.Font("Tahoma", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.checkEditIsForLiquidation.Properties.Appearance.Options.UseFont = true;
            this.checkEditIsForLiquidation.Properties.Caption = "For Liquidation";
            this.checkEditIsForLiquidation.Size = new System.Drawing.Size(808, 20);
            this.checkEditIsForLiquidation.StyleController = this.layoutControlHeader;
            this.checkEditIsForLiquidation.TabIndex = 17;
            // 
            // xctlEntityType1
            // 
            this.xctlEntityType1.Appearance.BackColor = System.Drawing.Color.Transparent;
            this.xctlEntityType1.Appearance.Options.UseBackColor = true;
            this.xctlEntityType1.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.xctlEntityType1.BranchId = null;
            this.xctlEntityType1.BranchIdColumn = null;
            this.xctlEntityType1.ClientId = null;
            this.xctlEntityType1.ContactId = null;
            this.xctlEntityType1.CustomerId = null;
            this.xctlEntityType1.CustomerName = null;
            this.xctlEntityType1.DateColumn = null;
            this.xctlEntityType1.EndDate = new System.DateTime(((long)(0)));
            this.xctlEntityType1.IsBranch = false;
            this.xctlEntityType1.IsClient = false;
            this.xctlEntityType1.IsContact = false;
            this.xctlEntityType1.IsCustomer = false;
            this.xctlEntityType1.IsDoNotRestoreLayout = false;
            this.xctlEntityType1.IsInCustomization = false;
            this.xctlEntityType1.IsMember = false;
            this.xctlEntityType1.IsPersonnel = false;
            this.xctlEntityType1.IsProvider = false;
            this.xctlEntityType1.IsRestoreFromCommon = false;
            this.xctlEntityType1.IsSaveToCommon = false;
            this.xctlEntityType1.IsSubsidiary = false;
            this.xctlEntityType1.Location = new System.Drawing.Point(4, 34);
            this.xctlEntityType1.Margin = new System.Windows.Forms.Padding(4);
            this.xctlEntityType1.MemberId = null;
            this.xctlEntityType1.Name = "xctlEntityType1";
            this.xctlEntityType1.ParentFormName = null;
            this.xctlEntityType1.PersonnelId = null;
            this.xctlEntityType1.ProviderId = null;
            this.xctlEntityType1.SelectedHostBranchIds = null;
            this.xctlEntityType1.Size = new System.Drawing.Size(1069, 66);
            this.xctlEntityType1.StartDate = new System.DateTime(((long)(0)));
            this.xctlEntityType1.strAND = null;
            this.xctlEntityType1.strRange = null;
            this.xctlEntityType1.strWhere = null;
            this.xctlEntityType1.SubsidiaryAccountId = null;
            this.xctlEntityType1.TabIndex = 16;
            this.xctlEntityType1.VoucherHeaderName = null;
            this.xctlEntityType1.WhereClause = null;
            this.xctlEntityType1.XML_LayoutPath = null;
            this.xctlEntityType1.OnCustomerSelectedEvent += new Enterprise.Controls.xctlEntityType.OnCustomerSelectedEventHandler(this.xctlNameType1_OnCustomerSelectedEvent);
            this.xctlEntityType1.OnContactSelectedEvent += new Enterprise.Controls.xctlEntityType.OnContactSelectedEventHandler(this.xctlNameType1_OnContactSelectedEvent);
            this.xctlEntityType1.OnPersonnelSelectedEvent += new Enterprise.Controls.xctlEntityType.OnPersonnelSelectedEventHandler(this.xctlNameType1_OnPersonnelSelectedEvent);
            this.xctlEntityType1.OnProviderSelectedEvent += new Enterprise.Controls.xctlEntityType.OnProviderSelectedEventHandler(this.xctlNameType1_OnProviderSelectedEvent);
            this.xctlEntityType1.OnMemberSelectedEvent += new Enterprise.Controls.xctlEntityType.OnMemberSelectedEventHandler(this.xctlNameType1_OnMemberSelectedEvent);
            this.xctlEntityType1.OnBranchSelectedEvent += new Enterprise.Controls.xctlEntityType.OnBranchSelectedEventHandler(this.xctlNameType1_OnBranchSelectedEvent);
            this.xctlEntityType1.OnSubsidiaryAccountSelectedEvent += new Enterprise.Controls.xctlEntityType.OnSubsidiaryAccountSelectedEventHandler(this.xctlEntityType1_OnSubsidiaryAccountSelectedEvent);
            this.xctlEntityType1.OnEntityTypeChangedEvent += new Enterprise.Controls.xctlEntityType.OnEntityTypeChangedEventHandler(this.xctlEntityType1_OnEntityTypeChangedEvent);
            // 
            // lookUpEditBranch
            // 
            this.lookUpEditBranch.Enabled = false;
            this.lookUpEditBranch.Location = new System.Drawing.Point(120, 4);
            this.lookUpEditBranch.Name = "lookUpEditBranch";
            this.lookUpEditBranch.Properties.Appearance.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lookUpEditBranch.Properties.Appearance.Options.UseFont = true;
            this.lookUpEditBranch.Properties.AppearanceDropDown.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lookUpEditBranch.Properties.AppearanceDropDown.Options.UseFont = true;
            this.lookUpEditBranch.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.lookUpEditBranch.Properties.Columns.AddRange(new DevExpress.XtraEditors.Controls.LookUpColumnInfo[] {
            new DevExpress.XtraEditors.Controls.LookUpColumnInfo("BranchId", "Branch Id", 91, DevExpress.Utils.FormatType.Numeric, "", false, DevExpress.Utils.HorzAlignment.Far, DevExpress.Data.ColumnSortOrder.None, DevExpress.Utils.DefaultBoolean.Default),
            new DevExpress.XtraEditors.Controls.LookUpColumnInfo("BranchCode", "Branch Code", 99, DevExpress.Utils.FormatType.None, "", true, DevExpress.Utils.HorzAlignment.Near, DevExpress.Data.ColumnSortOrder.None, DevExpress.Utils.DefaultBoolean.Default)});
            this.lookUpEditBranch.Properties.DataSource = this.xpDataViewBranch1;
            this.lookUpEditBranch.Properties.DisplayMember = "BranchCode";
            this.lookUpEditBranch.Properties.DropDownRows = 4;
            this.lookUpEditBranch.Properties.NullText = "";
            this.lookUpEditBranch.Properties.ValueMember = "BranchId";
            this.lookUpEditBranch.Size = new System.Drawing.Size(590, 26);
            this.lookUpEditBranch.StyleController = this.layoutControlHeader;
            this.lookUpEditBranch.TabIndex = 14;
            this.lookUpEditBranch.EditValueChanged += new System.EventHandler(this.lookUpEditBranch_EditValueChanged);
            // 
            // xpDataViewBranch1
            // 
            this.xpDataViewBranch1.Properties.AddRange(new DevExpress.Xpo.DataViewProperty[] {
            new DevExpress.Xpo.DataViewProperty("BranchCode", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("BranchId", typeof(int)),
            new DevExpress.Xpo.DataViewProperty("BranchCode", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("BranchId", typeof(int)),
            new DevExpress.Xpo.DataViewProperty("BranchCode", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("BranchId", typeof(int)),
            new DevExpress.Xpo.DataViewProperty("BranchCode", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("BranchId", typeof(int)),
            new DevExpress.Xpo.DataViewProperty("BranchCode", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("BranchId", typeof(int)),
            new DevExpress.Xpo.DataViewProperty("BranchCode", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("BranchId", typeof(int)),
            new DevExpress.Xpo.DataViewProperty("BranchCode", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("BranchId", typeof(int)),
            new DevExpress.Xpo.DataViewProperty("BranchCode", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("BranchId", typeof(int)),
            new DevExpress.Xpo.DataViewProperty("BranchCode", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("BranchId", typeof(int)),
            new DevExpress.Xpo.DataViewProperty("BranchCode", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("BranchId", typeof(int)),
            new DevExpress.Xpo.DataViewProperty("BranchCode", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("BranchId", typeof(int)),
            new DevExpress.Xpo.DataViewProperty("BranchCode", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("BranchId", typeof(int)),
            new DevExpress.Xpo.DataViewProperty("BranchCode", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("BranchId", typeof(int)),
            new DevExpress.Xpo.DataViewProperty("BranchCode", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("BranchId", typeof(int)),
            new DevExpress.Xpo.DataViewProperty("BranchCode", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("BranchId", typeof(int)),
            new DevExpress.Xpo.DataViewProperty("BranchCode", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("BranchId", typeof(int)),
            new DevExpress.Xpo.DataViewProperty("BranchCode", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("BranchId", typeof(int)),
            new DevExpress.Xpo.DataViewProperty("BranchCode", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("BranchId", typeof(int)),
            new DevExpress.Xpo.DataViewProperty("BranchCode", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("BranchId", typeof(int)),
            new DevExpress.Xpo.DataViewProperty("BranchCode", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("BranchId", typeof(int)),
            new DevExpress.Xpo.DataViewProperty("BranchCode", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("BranchId", typeof(int)),
            new DevExpress.Xpo.DataViewProperty("BranchCode", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("BranchId", typeof(int)),
            new DevExpress.Xpo.DataViewProperty("BranchCode", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("BranchId", typeof(int)),
            new DevExpress.Xpo.DataViewProperty("BranchCode", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("BranchId", typeof(int)),
            new DevExpress.Xpo.DataViewProperty("BranchCode", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("BranchId", typeof(int)),
            new DevExpress.Xpo.DataViewProperty("BranchCode", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("BranchId", typeof(int)),
            new DevExpress.Xpo.DataViewProperty("BranchCode", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("BranchId", typeof(int)),
            new DevExpress.Xpo.DataViewProperty("BranchCode", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("BranchId", typeof(int)),
            new DevExpress.Xpo.DataViewProperty("BranchCode", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("BranchId", typeof(int)),
            new DevExpress.Xpo.DataViewProperty("BranchCode", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("BranchId", typeof(int)),
            new DevExpress.Xpo.DataViewProperty("BranchCode", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("BranchId", typeof(int)),
            new DevExpress.Xpo.DataViewProperty("BranchCode", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("BranchId", typeof(int)),
            new DevExpress.Xpo.DataViewProperty("BranchCode", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("BranchId", typeof(int)),
            new DevExpress.Xpo.DataViewProperty("BranchCode", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("BranchId", typeof(int)),
            new DevExpress.Xpo.DataViewProperty("BranchCode", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("BranchId", typeof(int)),
            new DevExpress.Xpo.DataViewProperty("BranchCode", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("BranchId", typeof(int)),
            new DevExpress.Xpo.DataViewProperty("BranchCode", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("BranchId", typeof(int)),
            new DevExpress.Xpo.DataViewProperty("BranchCode", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("BranchId", typeof(int)),
            new DevExpress.Xpo.DataViewProperty("BranchCode", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("BranchId", typeof(int)),
            new DevExpress.Xpo.DataViewProperty("BranchCode", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("BranchId", typeof(int)),
            new DevExpress.Xpo.DataViewProperty("BranchCode", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("BranchId", typeof(int)),
            new DevExpress.Xpo.DataViewProperty("BranchCode", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("BranchId", typeof(int)),
            new DevExpress.Xpo.DataViewProperty("BranchCode", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("BranchId", typeof(int)),
            new DevExpress.Xpo.DataViewProperty("BranchCode", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("BranchId", typeof(int)),
            new DevExpress.Xpo.DataViewProperty("BranchCode", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("BranchId", typeof(int)),
            new DevExpress.Xpo.DataViewProperty("BranchCode", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("BranchId", typeof(int)),
            new DevExpress.Xpo.DataViewProperty("BranchCode", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("BranchId", typeof(int)),
            new DevExpress.Xpo.DataViewProperty("BranchCode", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("BranchId", typeof(int)),
            new DevExpress.Xpo.DataViewProperty("BranchCode", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("BranchId", typeof(int))});
            // 
            // textEditName
            // 
            this.textEditName.Location = new System.Drawing.Point(771, 92);
            this.textEditName.Name = "textEditName";
            this.textEditName.Properties.Appearance.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textEditName.Properties.Appearance.Options.UseFont = true;
            this.textEditName.Size = new System.Drawing.Size(632, 26);
            this.textEditName.StyleController = this.layoutControlHeader;
            this.textEditName.TabIndex = 13;
            this.textEditName.EditValueChanged += new System.EventHandler(this.textEditName_EditValueChanged);
            // 
            // textEditDocReference
            // 
            this.textEditDocReference.EnterMoveNextControl = true;
            this.textEditDocReference.Location = new System.Drawing.Point(658, 4);
            this.textEditDocReference.Name = "textEditDocReference";
            this.textEditDocReference.Properties.Appearance.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textEditDocReference.Properties.Appearance.Options.UseFont = true;
            this.textEditDocReference.Size = new System.Drawing.Size(420, 26);
            this.textEditDocReference.StyleController = this.layoutControlHeader;
            toolTipItem1.Text = "Double click to get reference documents for this entry";
            superToolTip1.Items.Add(toolTipItem1);
            this.textEditDocReference.SuperTip = superToolTip1;
            this.textEditDocReference.TabIndex = 2;
            this.textEditDocReference.EditValueChanged += new System.EventHandler(this.textEditDocReference_EditValueChanged);
            this.textEditDocReference.DoubleClick += new System.EventHandler(this.textEditDocReference_DoubleClick);
            // 
            // textEditParticulars
            // 
            this.textEditParticulars.EnterMoveNextControl = true;
            this.textEditParticulars.Location = new System.Drawing.Point(120, 104);
            this.textEditParticulars.Name = "textEditParticulars";
            this.textEditParticulars.Properties.Appearance.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textEditParticulars.Properties.Appearance.Options.UseFont = true;
            this.textEditParticulars.Size = new System.Drawing.Size(1317, 26);
            this.textEditParticulars.StyleController = this.layoutControlHeader;
            this.textEditParticulars.TabIndex = 5;
            this.textEditParticulars.EditValueChanged += new System.EventHandler(this.textEditParticulars_EditValueChanged);
            // 
            // radioGroupNameType
            // 
            this.radioGroupNameType.AutoSizeInLayoutControl = true;
            this.radioGroupNameType.Location = new System.Drawing.Point(479, 81);
            this.radioGroupNameType.Name = "radioGroupNameType";
            this.radioGroupNameType.Properties.Items.AddRange(new DevExpress.XtraEditors.Controls.RadioGroupItem[] {
            new DevExpress.XtraEditors.Controls.RadioGroupItem("Supplier", "Supplier"),
            new DevExpress.XtraEditors.Controls.RadioGroupItem("Customer", "Customer"),
            new DevExpress.XtraEditors.Controls.RadioGroupItem("Contact", "Contact"),
            new DevExpress.XtraEditors.Controls.RadioGroupItem("Personnel", "Employee/Officer")});
            this.radioGroupNameType.Size = new System.Drawing.Size(112, 278);
            this.radioGroupNameType.StyleController = this.layoutControlHeader;
            this.radioGroupNameType.TabIndex = 9;
            this.radioGroupNameType.TabStop = false;
            this.radioGroupNameType.SelectedIndexChanged += new System.EventHandler(this.radioGroupNameType_SelectedIndexChanged);
            this.radioGroupNameType.EditValueChanged += new System.EventHandler(this.radioGroupNameType_EditValueChanged);
            // 
            // dateEditTransactionDate
            // 
            this.dateEditTransactionDate.EditValue = null;
            this.dateEditTransactionDate.EnterMoveNextControl = true;
            this.dateEditTransactionDate.Location = new System.Drawing.Point(1198, 4);
            this.dateEditTransactionDate.Name = "dateEditTransactionDate";
            this.dateEditTransactionDate.Properties.Appearance.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dateEditTransactionDate.Properties.Appearance.Options.UseFont = true;
            this.dateEditTransactionDate.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.dateEditTransactionDate.Properties.CalendarTimeProperties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton()});
            this.dateEditTransactionDate.Size = new System.Drawing.Size(239, 26);
            this.dateEditTransactionDate.StyleController = this.layoutControlHeader;
            this.dateEditTransactionDate.TabIndex = 3;
            this.dateEditTransactionDate.EditValueChanged += new System.EventHandler(this.dateEditTransactionDate_EditValueChanged);
            // 
            // lookUpEditProvider
            // 
            this.lookUpEditProvider.EnterMoveNextControl = true;
            this.lookUpEditProvider.Location = new System.Drawing.Point(779, 92);
            this.lookUpEditProvider.Name = "lookUpEditProvider";
            this.lookUpEditProvider.Properties.Appearance.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lookUpEditProvider.Properties.Appearance.Options.UseFont = true;
            this.lookUpEditProvider.Properties.AppearanceDropDown.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lookUpEditProvider.Properties.AppearanceDropDown.Options.UseFont = true;
            this.lookUpEditProvider.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.lookUpEditProvider.Properties.DataSource = this.xpDataViewProviders1;
            this.lookUpEditProvider.Properties.DisplayMember = "ProviderName";
            this.lookUpEditProvider.Properties.NullText = "";
            this.lookUpEditProvider.Properties.PopupView = this.searchLookUpEditProviderView;
            this.lookUpEditProvider.Properties.ValueMember = "ProviderId";
            this.lookUpEditProvider.Size = new System.Drawing.Size(624, 26);
            this.lookUpEditProvider.StyleController = this.layoutControlHeader;
            this.lookUpEditProvider.TabIndex = 4;
            this.lookUpEditProvider.ToolTip = "Double Click to Add New Supplier";
            this.lookUpEditProvider.ToolTipIconType = DevExpress.Utils.ToolTipIconType.Information;
            this.lookUpEditProvider.Popup += new System.EventHandler(this.lookUpEditProvider_Popup);
            this.lookUpEditProvider.CloseUp += new DevExpress.XtraEditors.Controls.CloseUpEventHandler(this.lookUpEditProvider_CloseUp);
            this.lookUpEditProvider.EditValueChanged += new System.EventHandler(this.lookUpEditSupplier_EditValueChanged);
            this.lookUpEditProvider.DoubleClick += new System.EventHandler(this.lookUpEditProvider_DoubleClick);
            // 
            // xpDataViewProviders1
            // 
            this.xpDataViewProviders1.LoadingEnabled = false;
            this.xpDataViewProviders1.Properties.AddRange(new DevExpress.Xpo.DataViewProperty[] {
            new DevExpress.Xpo.DataViewProperty("ProviderId", typeof(int)),
            new DevExpress.Xpo.DataViewProperty("ProviderName", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("ShortName", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("ContactPerson", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("ContactTitle", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("Address1", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("Address2", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("Phone", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("Fax", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("Email", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("IsActive", typeof(bool)),
            new DevExpress.Xpo.DataViewProperty("LastProviderLedgerId", typeof(int)),
            new DevExpress.Xpo.DataViewProperty("BranchId", typeof(int)),
            new DevExpress.Xpo.DataViewProperty("CompanyId", typeof(int)),
            new DevExpress.Xpo.DataViewProperty("BranchCode", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("AccountIsRoaming", typeof(bool)),
            new DevExpress.Xpo.DataViewProperty("ProviderId", typeof(int)),
            new DevExpress.Xpo.DataViewProperty("ProviderName", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("ShortName", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("ContactPerson", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("ContactTitle", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("Address1", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("Address2", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("Phone", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("Fax", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("Email", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("IsActive", typeof(bool)),
            new DevExpress.Xpo.DataViewProperty("LastProviderLedgerId", typeof(int)),
            new DevExpress.Xpo.DataViewProperty("BranchId", typeof(int)),
            new DevExpress.Xpo.DataViewProperty("CompanyId", typeof(int)),
            new DevExpress.Xpo.DataViewProperty("BranchCode", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("AccountIsRoaming", typeof(bool)),
            new DevExpress.Xpo.DataViewProperty("ProviderId", typeof(int)),
            new DevExpress.Xpo.DataViewProperty("ProviderName", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("ShortName", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("ContactPerson", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("ContactTitle", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("Address1", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("Address2", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("Phone", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("Fax", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("Email", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("IsActive", typeof(bool)),
            new DevExpress.Xpo.DataViewProperty("LastProviderLedgerId", typeof(int)),
            new DevExpress.Xpo.DataViewProperty("BranchId", typeof(int)),
            new DevExpress.Xpo.DataViewProperty("CompanyId", typeof(int)),
            new DevExpress.Xpo.DataViewProperty("BranchCode", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("AccountIsRoaming", typeof(bool)),
            new DevExpress.Xpo.DataViewProperty("ProviderId", typeof(int)),
            new DevExpress.Xpo.DataViewProperty("ProviderName", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("ShortName", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("ContactPerson", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("ContactTitle", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("Address1", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("Address2", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("Phone", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("Fax", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("Email", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("IsActive", typeof(bool)),
            new DevExpress.Xpo.DataViewProperty("LastProviderLedgerId", typeof(int)),
            new DevExpress.Xpo.DataViewProperty("BranchId", typeof(int)),
            new DevExpress.Xpo.DataViewProperty("CompanyId", typeof(int)),
            new DevExpress.Xpo.DataViewProperty("BranchCode", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("AccountIsRoaming", typeof(bool)),
            new DevExpress.Xpo.DataViewProperty("ProviderId", typeof(int)),
            new DevExpress.Xpo.DataViewProperty("ProviderName", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("ShortName", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("ContactPerson", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("ContactTitle", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("Address1", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("Address2", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("Phone", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("Fax", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("Email", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("IsActive", typeof(bool)),
            new DevExpress.Xpo.DataViewProperty("LastProviderLedgerId", typeof(int)),
            new DevExpress.Xpo.DataViewProperty("BranchId", typeof(int)),
            new DevExpress.Xpo.DataViewProperty("CompanyId", typeof(int)),
            new DevExpress.Xpo.DataViewProperty("BranchCode", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("AccountIsRoaming", typeof(bool)),
            new DevExpress.Xpo.DataViewProperty("ProviderId", typeof(int)),
            new DevExpress.Xpo.DataViewProperty("ProviderName", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("ShortName", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("ContactPerson", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("ContactTitle", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("Address1", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("Address2", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("Phone", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("Fax", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("Email", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("IsActive", typeof(bool)),
            new DevExpress.Xpo.DataViewProperty("LastProviderLedgerId", typeof(int)),
            new DevExpress.Xpo.DataViewProperty("BranchId", typeof(int)),
            new DevExpress.Xpo.DataViewProperty("CompanyId", typeof(int)),
            new DevExpress.Xpo.DataViewProperty("BranchCode", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("AccountIsRoaming", typeof(bool)),
            new DevExpress.Xpo.DataViewProperty("ProviderId", typeof(int)),
            new DevExpress.Xpo.DataViewProperty("ProviderName", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("ShortName", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("ContactPerson", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("ContactTitle", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("Address1", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("Address2", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("Phone", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("Fax", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("Email", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("IsActive", typeof(bool)),
            new DevExpress.Xpo.DataViewProperty("LastProviderLedgerId", typeof(int)),
            new DevExpress.Xpo.DataViewProperty("BranchId", typeof(int)),
            new DevExpress.Xpo.DataViewProperty("CompanyId", typeof(int)),
            new DevExpress.Xpo.DataViewProperty("BranchCode", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("AccountIsRoaming", typeof(bool)),
            new DevExpress.Xpo.DataViewProperty("ProviderId", typeof(int)),
            new DevExpress.Xpo.DataViewProperty("ProviderName", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("ShortName", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("ContactPerson", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("ContactTitle", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("Address1", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("Address2", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("Phone", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("Fax", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("Email", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("IsActive", typeof(bool)),
            new DevExpress.Xpo.DataViewProperty("LastProviderLedgerId", typeof(int)),
            new DevExpress.Xpo.DataViewProperty("BranchId", typeof(int)),
            new DevExpress.Xpo.DataViewProperty("CompanyId", typeof(int)),
            new DevExpress.Xpo.DataViewProperty("BranchCode", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("AccountIsRoaming", typeof(bool)),
            new DevExpress.Xpo.DataViewProperty("ProviderId", typeof(int)),
            new DevExpress.Xpo.DataViewProperty("ProviderName", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("ShortName", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("ContactPerson", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("ContactTitle", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("Address1", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("Address2", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("Phone", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("Fax", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("Email", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("IsActive", typeof(bool)),
            new DevExpress.Xpo.DataViewProperty("LastProviderLedgerId", typeof(int)),
            new DevExpress.Xpo.DataViewProperty("BranchId", typeof(int)),
            new DevExpress.Xpo.DataViewProperty("CompanyId", typeof(int)),
            new DevExpress.Xpo.DataViewProperty("BranchCode", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("AccountIsRoaming", typeof(bool)),
            new DevExpress.Xpo.DataViewProperty("ProviderId", typeof(int)),
            new DevExpress.Xpo.DataViewProperty("ProviderName", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("ShortName", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("ContactPerson", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("ContactTitle", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("Address1", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("Address2", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("Phone", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("Fax", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("Email", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("IsActive", typeof(bool)),
            new DevExpress.Xpo.DataViewProperty("LastProviderLedgerId", typeof(int)),
            new DevExpress.Xpo.DataViewProperty("BranchId", typeof(int)),
            new DevExpress.Xpo.DataViewProperty("CompanyId", typeof(int)),
            new DevExpress.Xpo.DataViewProperty("BranchCode", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("AccountIsRoaming", typeof(bool)),
            new DevExpress.Xpo.DataViewProperty("ProviderId", typeof(int)),
            new DevExpress.Xpo.DataViewProperty("ProviderName", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("ShortName", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("ContactPerson", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("ContactTitle", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("Address1", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("Address2", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("Phone", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("Fax", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("Email", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("IsActive", typeof(bool)),
            new DevExpress.Xpo.DataViewProperty("LastProviderLedgerId", typeof(int)),
            new DevExpress.Xpo.DataViewProperty("BranchId", typeof(int)),
            new DevExpress.Xpo.DataViewProperty("CompanyId", typeof(int)),
            new DevExpress.Xpo.DataViewProperty("BranchCode", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("AccountIsRoaming", typeof(bool)),
            new DevExpress.Xpo.DataViewProperty("ProviderId", typeof(int)),
            new DevExpress.Xpo.DataViewProperty("ProviderName", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("ShortName", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("ContactPerson", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("ContactTitle", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("Address1", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("Address2", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("Phone", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("Fax", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("Email", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("IsActive", typeof(bool)),
            new DevExpress.Xpo.DataViewProperty("LastProviderLedgerId", typeof(int)),
            new DevExpress.Xpo.DataViewProperty("BranchId", typeof(int)),
            new DevExpress.Xpo.DataViewProperty("CompanyId", typeof(int)),
            new DevExpress.Xpo.DataViewProperty("BranchCode", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("AccountIsRoaming", typeof(bool)),
            new DevExpress.Xpo.DataViewProperty("ProviderId", typeof(int)),
            new DevExpress.Xpo.DataViewProperty("ProviderName", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("ShortName", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("ContactPerson", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("ContactTitle", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("Address1", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("Address2", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("Phone", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("Fax", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("Email", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("IsActive", typeof(bool)),
            new DevExpress.Xpo.DataViewProperty("LastProviderLedgerId", typeof(int)),
            new DevExpress.Xpo.DataViewProperty("BranchId", typeof(int)),
            new DevExpress.Xpo.DataViewProperty("CompanyId", typeof(int)),
            new DevExpress.Xpo.DataViewProperty("BranchCode", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("AccountIsRoaming", typeof(bool)),
            new DevExpress.Xpo.DataViewProperty("ProviderId", typeof(int)),
            new DevExpress.Xpo.DataViewProperty("ProviderName", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("ShortName", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("ContactPerson", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("ContactTitle", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("Address1", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("Address2", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("Phone", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("Fax", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("Email", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("IsActive", typeof(bool)),
            new DevExpress.Xpo.DataViewProperty("LastProviderLedgerId", typeof(int)),
            new DevExpress.Xpo.DataViewProperty("BranchId", typeof(int)),
            new DevExpress.Xpo.DataViewProperty("CompanyId", typeof(int)),
            new DevExpress.Xpo.DataViewProperty("BranchCode", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("AccountIsRoaming", typeof(bool)),
            new DevExpress.Xpo.DataViewProperty("ProviderId", typeof(int)),
            new DevExpress.Xpo.DataViewProperty("ProviderName", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("ShortName", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("ContactPerson", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("ContactTitle", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("Address1", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("Address2", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("Phone", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("Fax", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("Email", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("IsActive", typeof(bool)),
            new DevExpress.Xpo.DataViewProperty("LastProviderLedgerId", typeof(int)),
            new DevExpress.Xpo.DataViewProperty("BranchId", typeof(int)),
            new DevExpress.Xpo.DataViewProperty("CompanyId", typeof(int)),
            new DevExpress.Xpo.DataViewProperty("BranchCode", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("AccountIsRoaming", typeof(bool)),
            new DevExpress.Xpo.DataViewProperty("ProviderId", typeof(int)),
            new DevExpress.Xpo.DataViewProperty("ProviderName", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("ShortName", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("ContactPerson", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("ContactTitle", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("Address1", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("Address2", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("Phone", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("Fax", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("Email", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("IsActive", typeof(bool)),
            new DevExpress.Xpo.DataViewProperty("LastProviderLedgerId", typeof(int)),
            new DevExpress.Xpo.DataViewProperty("BranchId", typeof(int)),
            new DevExpress.Xpo.DataViewProperty("CompanyId", typeof(int)),
            new DevExpress.Xpo.DataViewProperty("BranchCode", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("AccountIsRoaming", typeof(bool)),
            new DevExpress.Xpo.DataViewProperty("ProviderId", typeof(int)),
            new DevExpress.Xpo.DataViewProperty("ProviderName", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("ShortName", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("ContactPerson", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("ContactTitle", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("Address1", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("Address2", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("Phone", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("Fax", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("Email", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("IsActive", typeof(bool)),
            new DevExpress.Xpo.DataViewProperty("LastProviderLedgerId", typeof(int)),
            new DevExpress.Xpo.DataViewProperty("BranchId", typeof(int)),
            new DevExpress.Xpo.DataViewProperty("CompanyId", typeof(int)),
            new DevExpress.Xpo.DataViewProperty("BranchCode", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("AccountIsRoaming", typeof(bool)),
            new DevExpress.Xpo.DataViewProperty("ProviderId", typeof(int)),
            new DevExpress.Xpo.DataViewProperty("ProviderName", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("ShortName", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("ContactPerson", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("ContactTitle", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("Address1", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("Address2", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("Phone", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("Fax", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("Email", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("IsActive", typeof(bool)),
            new DevExpress.Xpo.DataViewProperty("LastProviderLedgerId", typeof(int)),
            new DevExpress.Xpo.DataViewProperty("BranchId", typeof(int)),
            new DevExpress.Xpo.DataViewProperty("CompanyId", typeof(int)),
            new DevExpress.Xpo.DataViewProperty("BranchCode", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("AccountIsRoaming", typeof(bool)),
            new DevExpress.Xpo.DataViewProperty("ProviderId", typeof(int)),
            new DevExpress.Xpo.DataViewProperty("ProviderName", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("ShortName", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("ContactPerson", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("ContactTitle", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("Address1", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("Address2", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("Phone", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("Fax", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("Email", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("IsActive", typeof(bool)),
            new DevExpress.Xpo.DataViewProperty("LastProviderLedgerId", typeof(int)),
            new DevExpress.Xpo.DataViewProperty("BranchId", typeof(int)),
            new DevExpress.Xpo.DataViewProperty("CompanyId", typeof(int)),
            new DevExpress.Xpo.DataViewProperty("BranchCode", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("AccountIsRoaming", typeof(bool)),
            new DevExpress.Xpo.DataViewProperty("ProviderId", typeof(int)),
            new DevExpress.Xpo.DataViewProperty("ProviderName", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("ShortName", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("ContactPerson", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("ContactTitle", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("Address1", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("Address2", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("Phone", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("Fax", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("Email", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("IsActive", typeof(bool)),
            new DevExpress.Xpo.DataViewProperty("LastProviderLedgerId", typeof(int)),
            new DevExpress.Xpo.DataViewProperty("BranchId", typeof(int)),
            new DevExpress.Xpo.DataViewProperty("CompanyId", typeof(int)),
            new DevExpress.Xpo.DataViewProperty("BranchCode", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("AccountIsRoaming", typeof(bool)),
            new DevExpress.Xpo.DataViewProperty("ProviderId", typeof(int)),
            new DevExpress.Xpo.DataViewProperty("ProviderName", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("ShortName", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("ContactPerson", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("ContactTitle", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("Address1", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("Address2", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("Phone", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("Fax", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("Email", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("IsActive", typeof(bool)),
            new DevExpress.Xpo.DataViewProperty("LastProviderLedgerId", typeof(int)),
            new DevExpress.Xpo.DataViewProperty("BranchId", typeof(int)),
            new DevExpress.Xpo.DataViewProperty("CompanyId", typeof(int)),
            new DevExpress.Xpo.DataViewProperty("BranchCode", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("AccountIsRoaming", typeof(bool)),
            new DevExpress.Xpo.DataViewProperty("ProviderId", typeof(int)),
            new DevExpress.Xpo.DataViewProperty("ProviderName", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("ShortName", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("ContactPerson", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("ContactTitle", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("Address1", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("Address2", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("Phone", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("Fax", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("Email", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("IsActive", typeof(bool)),
            new DevExpress.Xpo.DataViewProperty("LastProviderLedgerId", typeof(int)),
            new DevExpress.Xpo.DataViewProperty("BranchId", typeof(int)),
            new DevExpress.Xpo.DataViewProperty("CompanyId", typeof(int)),
            new DevExpress.Xpo.DataViewProperty("BranchCode", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("AccountIsRoaming", typeof(bool)),
            new DevExpress.Xpo.DataViewProperty("ProviderId", typeof(int)),
            new DevExpress.Xpo.DataViewProperty("ProviderName", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("ShortName", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("ContactPerson", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("ContactTitle", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("Address1", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("Address2", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("Phone", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("Fax", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("Email", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("IsActive", typeof(bool)),
            new DevExpress.Xpo.DataViewProperty("LastProviderLedgerId", typeof(int)),
            new DevExpress.Xpo.DataViewProperty("BranchId", typeof(int)),
            new DevExpress.Xpo.DataViewProperty("CompanyId", typeof(int)),
            new DevExpress.Xpo.DataViewProperty("BranchCode", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("AccountIsRoaming", typeof(bool)),
            new DevExpress.Xpo.DataViewProperty("ProviderId", typeof(int)),
            new DevExpress.Xpo.DataViewProperty("ProviderName", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("ShortName", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("ContactPerson", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("ContactTitle", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("Address1", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("Address2", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("Phone", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("Fax", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("Email", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("IsActive", typeof(bool)),
            new DevExpress.Xpo.DataViewProperty("LastProviderLedgerId", typeof(int)),
            new DevExpress.Xpo.DataViewProperty("BranchId", typeof(int)),
            new DevExpress.Xpo.DataViewProperty("CompanyId", typeof(int)),
            new DevExpress.Xpo.DataViewProperty("BranchCode", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("AccountIsRoaming", typeof(bool)),
            new DevExpress.Xpo.DataViewProperty("ProviderId", typeof(int)),
            new DevExpress.Xpo.DataViewProperty("ProviderName", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("ShortName", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("ContactPerson", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("ContactTitle", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("Address1", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("Address2", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("Phone", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("Fax", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("Email", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("IsActive", typeof(bool)),
            new DevExpress.Xpo.DataViewProperty("LastProviderLedgerId", typeof(int)),
            new DevExpress.Xpo.DataViewProperty("BranchId", typeof(int)),
            new DevExpress.Xpo.DataViewProperty("CompanyId", typeof(int)),
            new DevExpress.Xpo.DataViewProperty("BranchCode", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("AccountIsRoaming", typeof(bool)),
            new DevExpress.Xpo.DataViewProperty("ProviderId", typeof(int)),
            new DevExpress.Xpo.DataViewProperty("ProviderName", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("ShortName", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("ContactPerson", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("ContactTitle", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("Address1", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("Address2", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("Phone", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("Fax", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("Email", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("IsActive", typeof(bool)),
            new DevExpress.Xpo.DataViewProperty("LastProviderLedgerId", typeof(int)),
            new DevExpress.Xpo.DataViewProperty("BranchId", typeof(int)),
            new DevExpress.Xpo.DataViewProperty("CompanyId", typeof(int)),
            new DevExpress.Xpo.DataViewProperty("BranchCode", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("AccountIsRoaming", typeof(bool)),
            new DevExpress.Xpo.DataViewProperty("ProviderId", typeof(int)),
            new DevExpress.Xpo.DataViewProperty("ProviderName", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("ShortName", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("ContactPerson", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("ContactTitle", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("Address1", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("Address2", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("Phone", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("Fax", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("Email", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("IsActive", typeof(bool)),
            new DevExpress.Xpo.DataViewProperty("LastProviderLedgerId", typeof(int)),
            new DevExpress.Xpo.DataViewProperty("BranchId", typeof(int)),
            new DevExpress.Xpo.DataViewProperty("CompanyId", typeof(int)),
            new DevExpress.Xpo.DataViewProperty("BranchCode", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("AccountIsRoaming", typeof(bool)),
            new DevExpress.Xpo.DataViewProperty("ProviderId", typeof(int)),
            new DevExpress.Xpo.DataViewProperty("ProviderName", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("ShortName", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("ContactPerson", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("ContactTitle", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("Address1", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("Address2", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("Phone", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("Fax", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("Email", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("IsActive", typeof(bool)),
            new DevExpress.Xpo.DataViewProperty("LastProviderLedgerId", typeof(int)),
            new DevExpress.Xpo.DataViewProperty("BranchId", typeof(int)),
            new DevExpress.Xpo.DataViewProperty("CompanyId", typeof(int)),
            new DevExpress.Xpo.DataViewProperty("BranchCode", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("AccountIsRoaming", typeof(bool)),
            new DevExpress.Xpo.DataViewProperty("ProviderId", typeof(int)),
            new DevExpress.Xpo.DataViewProperty("ProviderName", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("ShortName", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("ContactPerson", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("ContactTitle", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("Address1", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("Address2", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("Phone", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("Fax", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("Email", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("IsActive", typeof(bool)),
            new DevExpress.Xpo.DataViewProperty("LastProviderLedgerId", typeof(int)),
            new DevExpress.Xpo.DataViewProperty("BranchId", typeof(int)),
            new DevExpress.Xpo.DataViewProperty("CompanyId", typeof(int)),
            new DevExpress.Xpo.DataViewProperty("BranchCode", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("AccountIsRoaming", typeof(bool)),
            new DevExpress.Xpo.DataViewProperty("ProviderId", typeof(int)),
            new DevExpress.Xpo.DataViewProperty("ProviderName", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("ShortName", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("ContactPerson", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("ContactTitle", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("Address1", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("Address2", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("Phone", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("Fax", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("Email", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("IsActive", typeof(bool)),
            new DevExpress.Xpo.DataViewProperty("LastProviderLedgerId", typeof(int)),
            new DevExpress.Xpo.DataViewProperty("BranchId", typeof(int)),
            new DevExpress.Xpo.DataViewProperty("CompanyId", typeof(int)),
            new DevExpress.Xpo.DataViewProperty("BranchCode", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("AccountIsRoaming", typeof(bool)),
            new DevExpress.Xpo.DataViewProperty("ProviderId", typeof(int)),
            new DevExpress.Xpo.DataViewProperty("ProviderName", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("ShortName", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("ContactPerson", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("ContactTitle", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("Address1", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("Address2", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("Phone", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("Fax", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("Email", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("IsActive", typeof(bool)),
            new DevExpress.Xpo.DataViewProperty("LastProviderLedgerId", typeof(int)),
            new DevExpress.Xpo.DataViewProperty("BranchId", typeof(int)),
            new DevExpress.Xpo.DataViewProperty("CompanyId", typeof(int)),
            new DevExpress.Xpo.DataViewProperty("BranchCode", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("AccountIsRoaming", typeof(bool)),
            new DevExpress.Xpo.DataViewProperty("ProviderId", typeof(int)),
            new DevExpress.Xpo.DataViewProperty("ProviderName", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("ShortName", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("ContactPerson", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("ContactTitle", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("Address1", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("Address2", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("Phone", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("Fax", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("Email", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("IsActive", typeof(bool)),
            new DevExpress.Xpo.DataViewProperty("LastProviderLedgerId", typeof(int)),
            new DevExpress.Xpo.DataViewProperty("BranchId", typeof(int)),
            new DevExpress.Xpo.DataViewProperty("CompanyId", typeof(int)),
            new DevExpress.Xpo.DataViewProperty("BranchCode", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("AccountIsRoaming", typeof(bool)),
            new DevExpress.Xpo.DataViewProperty("ProviderId", typeof(int)),
            new DevExpress.Xpo.DataViewProperty("ProviderName", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("ShortName", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("ContactPerson", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("ContactTitle", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("Address1", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("Address2", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("Phone", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("Fax", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("Email", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("IsActive", typeof(bool)),
            new DevExpress.Xpo.DataViewProperty("LastProviderLedgerId", typeof(int)),
            new DevExpress.Xpo.DataViewProperty("BranchId", typeof(int)),
            new DevExpress.Xpo.DataViewProperty("CompanyId", typeof(int)),
            new DevExpress.Xpo.DataViewProperty("BranchCode", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("AccountIsRoaming", typeof(bool)),
            new DevExpress.Xpo.DataViewProperty("ProviderId", typeof(int)),
            new DevExpress.Xpo.DataViewProperty("ProviderName", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("ShortName", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("ContactPerson", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("ContactTitle", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("Address1", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("Address2", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("Phone", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("Fax", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("Email", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("IsActive", typeof(bool)),
            new DevExpress.Xpo.DataViewProperty("LastProviderLedgerId", typeof(int)),
            new DevExpress.Xpo.DataViewProperty("BranchId", typeof(int)),
            new DevExpress.Xpo.DataViewProperty("CompanyId", typeof(int)),
            new DevExpress.Xpo.DataViewProperty("BranchCode", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("AccountIsRoaming", typeof(bool)),
            new DevExpress.Xpo.DataViewProperty("ProviderId", typeof(int)),
            new DevExpress.Xpo.DataViewProperty("ProviderName", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("ShortName", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("ContactPerson", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("ContactTitle", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("Address1", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("Address2", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("Phone", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("Fax", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("Email", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("IsActive", typeof(bool)),
            new DevExpress.Xpo.DataViewProperty("LastProviderLedgerId", typeof(int)),
            new DevExpress.Xpo.DataViewProperty("BranchId", typeof(int)),
            new DevExpress.Xpo.DataViewProperty("CompanyId", typeof(int)),
            new DevExpress.Xpo.DataViewProperty("BranchCode", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("AccountIsRoaming", typeof(bool)),
            new DevExpress.Xpo.DataViewProperty("ProviderId", typeof(int)),
            new DevExpress.Xpo.DataViewProperty("ProviderName", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("ShortName", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("ContactPerson", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("ContactTitle", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("Address1", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("Address2", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("Phone", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("Fax", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("Email", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("IsActive", typeof(bool)),
            new DevExpress.Xpo.DataViewProperty("LastProviderLedgerId", typeof(int)),
            new DevExpress.Xpo.DataViewProperty("BranchId", typeof(int)),
            new DevExpress.Xpo.DataViewProperty("CompanyId", typeof(int)),
            new DevExpress.Xpo.DataViewProperty("BranchCode", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("AccountIsRoaming", typeof(bool)),
            new DevExpress.Xpo.DataViewProperty("ProviderId", typeof(int)),
            new DevExpress.Xpo.DataViewProperty("ProviderName", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("ShortName", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("ContactPerson", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("ContactTitle", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("Address1", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("Address2", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("Phone", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("Fax", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("Email", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("IsActive", typeof(bool)),
            new DevExpress.Xpo.DataViewProperty("LastProviderLedgerId", typeof(int)),
            new DevExpress.Xpo.DataViewProperty("BranchId", typeof(int)),
            new DevExpress.Xpo.DataViewProperty("CompanyId", typeof(int)),
            new DevExpress.Xpo.DataViewProperty("BranchCode", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("AccountIsRoaming", typeof(bool)),
            new DevExpress.Xpo.DataViewProperty("ProviderId", typeof(int)),
            new DevExpress.Xpo.DataViewProperty("ProviderName", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("ShortName", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("ContactPerson", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("ContactTitle", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("Address1", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("Address2", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("Phone", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("Fax", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("Email", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("IsActive", typeof(bool)),
            new DevExpress.Xpo.DataViewProperty("LastProviderLedgerId", typeof(int)),
            new DevExpress.Xpo.DataViewProperty("BranchId", typeof(int)),
            new DevExpress.Xpo.DataViewProperty("CompanyId", typeof(int)),
            new DevExpress.Xpo.DataViewProperty("BranchCode", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("AccountIsRoaming", typeof(bool)),
            new DevExpress.Xpo.DataViewProperty("ProviderId", typeof(int)),
            new DevExpress.Xpo.DataViewProperty("ProviderName", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("ShortName", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("ContactPerson", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("ContactTitle", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("Address1", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("Address2", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("Phone", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("Fax", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("Email", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("IsActive", typeof(bool)),
            new DevExpress.Xpo.DataViewProperty("LastProviderLedgerId", typeof(int)),
            new DevExpress.Xpo.DataViewProperty("BranchId", typeof(int)),
            new DevExpress.Xpo.DataViewProperty("CompanyId", typeof(int)),
            new DevExpress.Xpo.DataViewProperty("BranchCode", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("AccountIsRoaming", typeof(bool)),
            new DevExpress.Xpo.DataViewProperty("ProviderId", typeof(int)),
            new DevExpress.Xpo.DataViewProperty("ProviderName", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("ShortName", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("ContactPerson", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("ContactTitle", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("Address1", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("Address2", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("Phone", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("Fax", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("Email", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("IsActive", typeof(bool)),
            new DevExpress.Xpo.DataViewProperty("LastProviderLedgerId", typeof(int)),
            new DevExpress.Xpo.DataViewProperty("BranchId", typeof(int)),
            new DevExpress.Xpo.DataViewProperty("CompanyId", typeof(int)),
            new DevExpress.Xpo.DataViewProperty("BranchCode", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("AccountIsRoaming", typeof(bool)),
            new DevExpress.Xpo.DataViewProperty("ProviderId", typeof(int)),
            new DevExpress.Xpo.DataViewProperty("ProviderName", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("ProviderId", typeof(int)),
            new DevExpress.Xpo.DataViewProperty("ProviderName", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("ProviderId", typeof(int)),
            new DevExpress.Xpo.DataViewProperty("ProviderName", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("ProviderId", typeof(int)),
            new DevExpress.Xpo.DataViewProperty("ProviderName", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("ProviderId", typeof(int)),
            new DevExpress.Xpo.DataViewProperty("ProviderName", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("ProviderId", typeof(int)),
            new DevExpress.Xpo.DataViewProperty("ProviderName", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("ProviderId", typeof(int)),
            new DevExpress.Xpo.DataViewProperty("ProviderName", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("ProviderId", typeof(int)),
            new DevExpress.Xpo.DataViewProperty("ProviderName", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("ProviderId", typeof(int)),
            new DevExpress.Xpo.DataViewProperty("ProviderName", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("ShortName", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("ContactPerson", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("ContactTitle", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("Address1", typeof(string))});
            this.xpDataViewProviders1.Sorting.AddRange(new DevExpress.Xpo.SortProperty[] {
            new DevExpress.Xpo.SortProperty("[ProviderName]", DevExpress.Xpo.DB.SortingDirection.Ascending)});
            this.xpDataViewProviders1.WhereClause = null;
            // 
            // searchLookUpEditProviderView
            // 
            this.searchLookUpEditProviderView.Appearance.ColumnFilterButton.BackColor = System.Drawing.Color.Orange;
            this.searchLookUpEditProviderView.Appearance.ColumnFilterButton.BorderColor = System.Drawing.Color.Orange;
            this.searchLookUpEditProviderView.Appearance.ColumnFilterButton.Font = new System.Drawing.Font("Tahoma", 12F);
            this.searchLookUpEditProviderView.Appearance.ColumnFilterButton.ForeColor = System.Drawing.Color.DarkOrange;
            this.searchLookUpEditProviderView.Appearance.ColumnFilterButton.Options.UseBackColor = true;
            this.searchLookUpEditProviderView.Appearance.ColumnFilterButton.Options.UseBorderColor = true;
            this.searchLookUpEditProviderView.Appearance.ColumnFilterButton.Options.UseFont = true;
            this.searchLookUpEditProviderView.Appearance.ColumnFilterButton.Options.UseForeColor = true;
            this.searchLookUpEditProviderView.Appearance.ColumnFilterButtonActive.BackColor = System.Drawing.Color.DarkOrange;
            this.searchLookUpEditProviderView.Appearance.ColumnFilterButtonActive.BorderColor = System.Drawing.Color.DarkOrange;
            this.searchLookUpEditProviderView.Appearance.ColumnFilterButtonActive.Font = new System.Drawing.Font("Tahoma", 12F);
            this.searchLookUpEditProviderView.Appearance.ColumnFilterButtonActive.ForeColor = System.Drawing.Color.White;
            this.searchLookUpEditProviderView.Appearance.ColumnFilterButtonActive.Options.UseBackColor = true;
            this.searchLookUpEditProviderView.Appearance.ColumnFilterButtonActive.Options.UseBorderColor = true;
            this.searchLookUpEditProviderView.Appearance.ColumnFilterButtonActive.Options.UseFont = true;
            this.searchLookUpEditProviderView.Appearance.ColumnFilterButtonActive.Options.UseForeColor = true;
            this.searchLookUpEditProviderView.Appearance.CustomizationFormHint.Font = new System.Drawing.Font("Tahoma", 12F);
            this.searchLookUpEditProviderView.Appearance.CustomizationFormHint.Options.UseFont = true;
            this.searchLookUpEditProviderView.Appearance.DetailTip.Font = new System.Drawing.Font("Tahoma", 12F);
            this.searchLookUpEditProviderView.Appearance.DetailTip.Options.UseFont = true;
            this.searchLookUpEditProviderView.Appearance.Empty.BackColor = System.Drawing.Color.LightSkyBlue;
            this.searchLookUpEditProviderView.Appearance.Empty.BackColor2 = System.Drawing.Color.SkyBlue;
            this.searchLookUpEditProviderView.Appearance.Empty.Font = new System.Drawing.Font("Tahoma", 12F);
            this.searchLookUpEditProviderView.Appearance.Empty.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.BackwardDiagonal;
            this.searchLookUpEditProviderView.Appearance.Empty.Options.UseBackColor = true;
            this.searchLookUpEditProviderView.Appearance.Empty.Options.UseFont = true;
            this.searchLookUpEditProviderView.Appearance.EvenRow.BackColor = System.Drawing.Color.Linen;
            this.searchLookUpEditProviderView.Appearance.EvenRow.BackColor2 = System.Drawing.Color.AntiqueWhite;
            this.searchLookUpEditProviderView.Appearance.EvenRow.Font = new System.Drawing.Font("Tahoma", 12F);
            this.searchLookUpEditProviderView.Appearance.EvenRow.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.ForwardDiagonal;
            this.searchLookUpEditProviderView.Appearance.EvenRow.Options.UseBackColor = true;
            this.searchLookUpEditProviderView.Appearance.EvenRow.Options.UseFont = true;
            this.searchLookUpEditProviderView.Appearance.FilterCloseButton.BackColor = System.Drawing.Color.Orange;
            this.searchLookUpEditProviderView.Appearance.FilterCloseButton.BorderColor = System.Drawing.Color.Orange;
            this.searchLookUpEditProviderView.Appearance.FilterCloseButton.Font = new System.Drawing.Font("Tahoma", 12F);
            this.searchLookUpEditProviderView.Appearance.FilterCloseButton.Options.UseBackColor = true;
            this.searchLookUpEditProviderView.Appearance.FilterCloseButton.Options.UseBorderColor = true;
            this.searchLookUpEditProviderView.Appearance.FilterCloseButton.Options.UseFont = true;
            this.searchLookUpEditProviderView.Appearance.FilterPanel.BackColor = System.Drawing.Color.DarkOrange;
            this.searchLookUpEditProviderView.Appearance.FilterPanel.BackColor2 = System.Drawing.Color.Orange;
            this.searchLookUpEditProviderView.Appearance.FilterPanel.Font = new System.Drawing.Font("Tahoma", 12F);
            this.searchLookUpEditProviderView.Appearance.FilterPanel.ForeColor = System.Drawing.Color.Black;
            this.searchLookUpEditProviderView.Appearance.FilterPanel.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.BackwardDiagonal;
            this.searchLookUpEditProviderView.Appearance.FilterPanel.Options.UseBackColor = true;
            this.searchLookUpEditProviderView.Appearance.FilterPanel.Options.UseFont = true;
            this.searchLookUpEditProviderView.Appearance.FilterPanel.Options.UseForeColor = true;
            this.searchLookUpEditProviderView.Appearance.FixedLine.Font = new System.Drawing.Font("Tahoma", 12F);
            this.searchLookUpEditProviderView.Appearance.FixedLine.Options.UseFont = true;
            this.searchLookUpEditProviderView.Appearance.FocusedCell.Font = new System.Drawing.Font("Tahoma", 12F);
            this.searchLookUpEditProviderView.Appearance.FocusedCell.Options.UseFont = true;
            this.searchLookUpEditProviderView.Appearance.FocusedRow.BackColor = System.Drawing.Color.RoyalBlue;
            this.searchLookUpEditProviderView.Appearance.FocusedRow.BackColor2 = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(192)))));
            this.searchLookUpEditProviderView.Appearance.FocusedRow.Font = new System.Drawing.Font("Tahoma", 12F);
            this.searchLookUpEditProviderView.Appearance.FocusedRow.ForeColor = System.Drawing.Color.White;
            this.searchLookUpEditProviderView.Appearance.FocusedRow.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.Vertical;
            this.searchLookUpEditProviderView.Appearance.FocusedRow.Options.UseBackColor = true;
            this.searchLookUpEditProviderView.Appearance.FocusedRow.Options.UseFont = true;
            this.searchLookUpEditProviderView.Appearance.FocusedRow.Options.UseForeColor = true;
            this.searchLookUpEditProviderView.Appearance.FooterPanel.BackColor = System.Drawing.Color.Orange;
            this.searchLookUpEditProviderView.Appearance.FooterPanel.BorderColor = System.Drawing.Color.Orange;
            this.searchLookUpEditProviderView.Appearance.FooterPanel.Font = new System.Drawing.Font("Tahoma", 12F);
            this.searchLookUpEditProviderView.Appearance.FooterPanel.Options.UseBackColor = true;
            this.searchLookUpEditProviderView.Appearance.FooterPanel.Options.UseBorderColor = true;
            this.searchLookUpEditProviderView.Appearance.FooterPanel.Options.UseFont = true;
            this.searchLookUpEditProviderView.Appearance.GroupButton.BackColor = System.Drawing.Color.Wheat;
            this.searchLookUpEditProviderView.Appearance.GroupButton.BorderColor = System.Drawing.Color.Wheat;
            this.searchLookUpEditProviderView.Appearance.GroupButton.Font = new System.Drawing.Font("Tahoma", 12F);
            this.searchLookUpEditProviderView.Appearance.GroupButton.Options.UseBackColor = true;
            this.searchLookUpEditProviderView.Appearance.GroupButton.Options.UseBorderColor = true;
            this.searchLookUpEditProviderView.Appearance.GroupButton.Options.UseFont = true;
            this.searchLookUpEditProviderView.Appearance.GroupFooter.BackColor = System.Drawing.Color.Wheat;
            this.searchLookUpEditProviderView.Appearance.GroupFooter.BorderColor = System.Drawing.Color.Wheat;
            this.searchLookUpEditProviderView.Appearance.GroupFooter.Font = new System.Drawing.Font("Tahoma", 12F);
            this.searchLookUpEditProviderView.Appearance.GroupFooter.Options.UseBackColor = true;
            this.searchLookUpEditProviderView.Appearance.GroupFooter.Options.UseBorderColor = true;
            this.searchLookUpEditProviderView.Appearance.GroupFooter.Options.UseFont = true;
            this.searchLookUpEditProviderView.Appearance.GroupPanel.BackColor = System.Drawing.Color.RoyalBlue;
            this.searchLookUpEditProviderView.Appearance.GroupPanel.Font = new System.Drawing.Font("Tahoma", 12F);
            this.searchLookUpEditProviderView.Appearance.GroupPanel.ForeColor = System.Drawing.Color.White;
            this.searchLookUpEditProviderView.Appearance.GroupPanel.Options.UseBackColor = true;
            this.searchLookUpEditProviderView.Appearance.GroupPanel.Options.UseFont = true;
            this.searchLookUpEditProviderView.Appearance.GroupPanel.Options.UseForeColor = true;
            this.searchLookUpEditProviderView.Appearance.GroupRow.BackColor = System.Drawing.Color.Wheat;
            this.searchLookUpEditProviderView.Appearance.GroupRow.Font = new System.Drawing.Font("Tahoma", 12F);
            this.searchLookUpEditProviderView.Appearance.GroupRow.Options.UseBackColor = true;
            this.searchLookUpEditProviderView.Appearance.GroupRow.Options.UseFont = true;
            this.searchLookUpEditProviderView.Appearance.HeaderPanel.BackColor = System.Drawing.Color.Orange;
            this.searchLookUpEditProviderView.Appearance.HeaderPanel.BorderColor = System.Drawing.Color.Orange;
            this.searchLookUpEditProviderView.Appearance.HeaderPanel.Font = new System.Drawing.Font("Tahoma", 12F);
            this.searchLookUpEditProviderView.Appearance.HeaderPanel.Options.UseBackColor = true;
            this.searchLookUpEditProviderView.Appearance.HeaderPanel.Options.UseBorderColor = true;
            this.searchLookUpEditProviderView.Appearance.HeaderPanel.Options.UseFont = true;
            this.searchLookUpEditProviderView.Appearance.HideSelectionRow.BackColor = System.Drawing.Color.LightSlateGray;
            this.searchLookUpEditProviderView.Appearance.HideSelectionRow.Font = new System.Drawing.Font("Tahoma", 12F);
            this.searchLookUpEditProviderView.Appearance.HideSelectionRow.Options.UseBackColor = true;
            this.searchLookUpEditProviderView.Appearance.HideSelectionRow.Options.UseFont = true;
            this.searchLookUpEditProviderView.Appearance.HorzLine.BackColor = System.Drawing.Color.Tan;
            this.searchLookUpEditProviderView.Appearance.HorzLine.Font = new System.Drawing.Font("Tahoma", 12F);
            this.searchLookUpEditProviderView.Appearance.HorzLine.Options.UseBackColor = true;
            this.searchLookUpEditProviderView.Appearance.HorzLine.Options.UseFont = true;
            this.searchLookUpEditProviderView.Appearance.OddRow.BackColor = System.Drawing.Color.White;
            this.searchLookUpEditProviderView.Appearance.OddRow.Font = new System.Drawing.Font("Tahoma", 12F);
            this.searchLookUpEditProviderView.Appearance.OddRow.Options.UseBackColor = true;
            this.searchLookUpEditProviderView.Appearance.OddRow.Options.UseFont = true;
            this.searchLookUpEditProviderView.Appearance.Preview.BackColor = System.Drawing.Color.Khaki;
            this.searchLookUpEditProviderView.Appearance.Preview.BackColor2 = System.Drawing.Color.Cornsilk;
            this.searchLookUpEditProviderView.Appearance.Preview.Font = new System.Drawing.Font("Tahoma", 12F);
            this.searchLookUpEditProviderView.Appearance.Preview.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.BackwardDiagonal;
            this.searchLookUpEditProviderView.Appearance.Preview.Options.UseBackColor = true;
            this.searchLookUpEditProviderView.Appearance.Preview.Options.UseFont = true;
            this.searchLookUpEditProviderView.Appearance.Row.BackColor = System.Drawing.Color.White;
            this.searchLookUpEditProviderView.Appearance.Row.Font = new System.Drawing.Font("Tahoma", 12F);
            this.searchLookUpEditProviderView.Appearance.Row.Options.UseBackColor = true;
            this.searchLookUpEditProviderView.Appearance.Row.Options.UseFont = true;
            this.searchLookUpEditProviderView.Appearance.RowSeparator.BackColor = System.Drawing.Color.LightSkyBlue;
            this.searchLookUpEditProviderView.Appearance.RowSeparator.Font = new System.Drawing.Font("Tahoma", 12F);
            this.searchLookUpEditProviderView.Appearance.RowSeparator.Options.UseBackColor = true;
            this.searchLookUpEditProviderView.Appearance.RowSeparator.Options.UseFont = true;
            this.searchLookUpEditProviderView.Appearance.SelectedRow.Font = new System.Drawing.Font("Tahoma", 12F);
            this.searchLookUpEditProviderView.Appearance.SelectedRow.Options.UseFont = true;
            this.searchLookUpEditProviderView.Appearance.TopNewRow.Font = new System.Drawing.Font("Tahoma", 12F);
            this.searchLookUpEditProviderView.Appearance.TopNewRow.Options.UseFont = true;
            this.searchLookUpEditProviderView.Appearance.VertLine.BackColor = System.Drawing.Color.Tan;
            this.searchLookUpEditProviderView.Appearance.VertLine.Font = new System.Drawing.Font("Tahoma", 12F);
            this.searchLookUpEditProviderView.Appearance.VertLine.Options.UseBackColor = true;
            this.searchLookUpEditProviderView.Appearance.VertLine.Options.UseFont = true;
            this.searchLookUpEditProviderView.Appearance.ViewCaption.Font = new System.Drawing.Font("Tahoma", 12F);
            this.searchLookUpEditProviderView.Appearance.ViewCaption.Options.UseFont = true;
            this.searchLookUpEditProviderView.Columns.AddRange(new DevExpress.XtraGrid.Columns.GridColumn[] {
            this.colProviderId,
            this.colProviderName,
            this.colAddress1,
            this.colContactPerson,
            this.colAddress2,
            this.colEmail,
            this.colFax,
            this.colPhone,
            this.colShortName,
            this.colContactTitle});
            this.searchLookUpEditProviderView.FocusRectStyle = DevExpress.XtraGrid.Views.Grid.DrawFocusRectStyle.RowFocus;
            this.searchLookUpEditProviderView.Name = "searchLookUpEditProviderView";
            this.searchLookUpEditProviderView.OptionsSelection.EnableAppearanceFocusedCell = false;
            this.searchLookUpEditProviderView.OptionsView.ShowAutoFilterRow = true;
            this.searchLookUpEditProviderView.OptionsView.ShowGroupPanel = false;
            this.searchLookUpEditProviderView.SortInfo.AddRange(new DevExpress.XtraGrid.Columns.GridColumnSortInfo[] {
            new DevExpress.XtraGrid.Columns.GridColumnSortInfo(this.colProviderName, DevExpress.Data.ColumnSortOrder.Ascending)});
            this.searchLookUpEditProviderView.PopupMenuShowing += new DevExpress.XtraGrid.Views.Grid.PopupMenuShowingEventHandler(this.searchLookUpEditView_PopupMenuShowing);
            // 
            // colProviderId
            // 
            this.colProviderId.AppearanceCell.Font = new System.Drawing.Font("Tahoma", 9.75F);
            this.colProviderId.AppearanceCell.Options.UseFont = true;
            this.colProviderId.AppearanceHeader.Font = new System.Drawing.Font("Tahoma", 11.25F);
            this.colProviderId.AppearanceHeader.Options.UseFont = true;
            this.colProviderId.Caption = "ID#";
            this.colProviderId.FieldName = "ProviderId";
            this.colProviderId.MinWidth = 30;
            this.colProviderId.Name = "colProviderId";
            this.colProviderId.OptionsColumn.ReadOnly = true;
            this.colProviderId.Visible = true;
            this.colProviderId.VisibleIndex = 1;
            this.colProviderId.Width = 86;
            // 
            // colProviderName
            // 
            this.colProviderName.AppearanceCell.Font = new System.Drawing.Font("Tahoma", 9.75F);
            this.colProviderName.AppearanceCell.Options.UseFont = true;
            this.colProviderName.AppearanceHeader.Font = new System.Drawing.Font("Tahoma", 11.25F);
            this.colProviderName.AppearanceHeader.Options.UseFont = true;
            this.colProviderName.FieldName = "ProviderName";
            this.colProviderName.Name = "colProviderName";
            this.colProviderName.Visible = true;
            this.colProviderName.VisibleIndex = 0;
            this.colProviderName.Width = 606;
            // 
            // colAddress1
            // 
            this.colAddress1.FieldName = "Address1";
            this.colAddress1.Name = "colAddress1";
            this.colAddress1.Width = 30;
            // 
            // colContactPerson
            // 
            this.colContactPerson.FieldName = "ContactPerson";
            this.colContactPerson.Name = "colContactPerson";
            this.colContactPerson.Width = 30;
            // 
            // colAddress2
            // 
            this.colAddress2.FieldName = "Address2";
            this.colAddress2.Name = "colAddress2";
            this.colAddress2.Width = 30;
            // 
            // colEmail
            // 
            this.colEmail.FieldName = "Email";
            this.colEmail.Name = "colEmail";
            this.colEmail.Width = 30;
            // 
            // colFax
            // 
            this.colFax.FieldName = "Fax";
            this.colFax.Name = "colFax";
            this.colFax.Width = 30;
            // 
            // colPhone
            // 
            this.colPhone.FieldName = "Phone";
            this.colPhone.Name = "colPhone";
            this.colPhone.Width = 30;
            // 
            // colShortName
            // 
            this.colShortName.FieldName = "ShortName";
            this.colShortName.Name = "colShortName";
            this.colShortName.Width = 30;
            // 
            // colContactTitle
            // 
            this.colContactTitle.FieldName = "ContactTitle";
            this.colContactTitle.Name = "colContactTitle";
            this.colContactTitle.Width = 46;
            // 
            // lookUpEditCustomer
            // 
            this.lookUpEditCustomer.EnterMoveNextControl = true;
            this.lookUpEditCustomer.Location = new System.Drawing.Point(771, 92);
            this.lookUpEditCustomer.Name = "lookUpEditCustomer";
            this.lookUpEditCustomer.Properties.Appearance.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lookUpEditCustomer.Properties.Appearance.Options.UseFont = true;
            this.lookUpEditCustomer.Properties.AppearanceDropDown.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lookUpEditCustomer.Properties.AppearanceDropDown.Options.UseFont = true;
            this.lookUpEditCustomer.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.lookUpEditCustomer.Properties.DataSource = this.xpDataViewCustomer1;
            this.lookUpEditCustomer.Properties.DisplayMember = "CustomerName";
            this.lookUpEditCustomer.Properties.NullText = "";
            this.lookUpEditCustomer.Properties.PopupView = this.gridViewCustomer;
            this.lookUpEditCustomer.Properties.ShowAddNewButton = true;
            this.lookUpEditCustomer.Properties.ValueMember = "CustomerId";
            this.lookUpEditCustomer.Properties.Popup += new System.EventHandler(this.lookUpEditCustomer_Properties_Popup);
            this.lookUpEditCustomer.Size = new System.Drawing.Size(155, 26);
            this.lookUpEditCustomer.StyleController = this.layoutControlHeader;
            this.lookUpEditCustomer.TabIndex = 4;
            this.lookUpEditCustomer.ToolTip = "Double Click to Add new Customer";
            this.lookUpEditCustomer.ToolTipIconType = DevExpress.Utils.ToolTipIconType.Information;
            this.lookUpEditCustomer.AddNewValue += new DevExpress.XtraEditors.Controls.AddNewValueEventHandler(this.lookUpEditCustomer_AddNewValue);
            this.lookUpEditCustomer.Popup += new System.EventHandler(this.lookUpEditCustomer_Popup);
            this.lookUpEditCustomer.CloseUp += new DevExpress.XtraEditors.Controls.CloseUpEventHandler(this.lookUpEditCustomer_CloseUp);
            this.lookUpEditCustomer.EditValueChanged += new System.EventHandler(this.lookUpEditCustomer_EditValueChanged);
            this.lookUpEditCustomer.DoubleClick += new System.EventHandler(this.lookUpEditCustomer_DoubleClick);
            // 
            // xpDataViewCustomer1
            // 
            this.xpDataViewCustomer1.Properties.AddRange(new DevExpress.Xpo.DataViewProperty[] {
            new DevExpress.Xpo.DataViewProperty("CustomerId", typeof(int)),
            new DevExpress.Xpo.DataViewProperty("CustomerName", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("Address1", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("Address2", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("Phone", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("Fax", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("Email", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("ContactPerson", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("ContactTitle", typeof(string))});
            this.xpDataViewCustomer1.Sorting.AddRange(new DevExpress.Xpo.SortProperty[] {
            new DevExpress.Xpo.SortProperty("[CustomerName]", DevExpress.Xpo.DB.SortingDirection.Ascending)});
            this.xpDataViewCustomer1.WhereClause = null;
            // 
            // gridViewCustomer
            // 
            this.gridViewCustomer.Appearance.ColumnFilterButton.BackColor = System.Drawing.Color.Orange;
            this.gridViewCustomer.Appearance.ColumnFilterButton.BorderColor = System.Drawing.Color.Orange;
            this.gridViewCustomer.Appearance.ColumnFilterButton.Font = new System.Drawing.Font("Tahoma", 12F);
            this.gridViewCustomer.Appearance.ColumnFilterButton.ForeColor = System.Drawing.Color.DarkOrange;
            this.gridViewCustomer.Appearance.ColumnFilterButton.Options.UseBackColor = true;
            this.gridViewCustomer.Appearance.ColumnFilterButton.Options.UseBorderColor = true;
            this.gridViewCustomer.Appearance.ColumnFilterButton.Options.UseFont = true;
            this.gridViewCustomer.Appearance.ColumnFilterButton.Options.UseForeColor = true;
            this.gridViewCustomer.Appearance.ColumnFilterButtonActive.BackColor = System.Drawing.Color.DarkOrange;
            this.gridViewCustomer.Appearance.ColumnFilterButtonActive.BorderColor = System.Drawing.Color.DarkOrange;
            this.gridViewCustomer.Appearance.ColumnFilterButtonActive.Font = new System.Drawing.Font("Tahoma", 12F);
            this.gridViewCustomer.Appearance.ColumnFilterButtonActive.ForeColor = System.Drawing.Color.White;
            this.gridViewCustomer.Appearance.ColumnFilterButtonActive.Options.UseBackColor = true;
            this.gridViewCustomer.Appearance.ColumnFilterButtonActive.Options.UseBorderColor = true;
            this.gridViewCustomer.Appearance.ColumnFilterButtonActive.Options.UseFont = true;
            this.gridViewCustomer.Appearance.ColumnFilterButtonActive.Options.UseForeColor = true;
            this.gridViewCustomer.Appearance.CustomizationFormHint.Font = new System.Drawing.Font("Tahoma", 12F);
            this.gridViewCustomer.Appearance.CustomizationFormHint.Options.UseFont = true;
            this.gridViewCustomer.Appearance.DetailTip.Font = new System.Drawing.Font("Tahoma", 12F);
            this.gridViewCustomer.Appearance.DetailTip.Options.UseFont = true;
            this.gridViewCustomer.Appearance.Empty.BackColor = System.Drawing.Color.LightSkyBlue;
            this.gridViewCustomer.Appearance.Empty.BackColor2 = System.Drawing.Color.SkyBlue;
            this.gridViewCustomer.Appearance.Empty.Font = new System.Drawing.Font("Tahoma", 12F);
            this.gridViewCustomer.Appearance.Empty.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.BackwardDiagonal;
            this.gridViewCustomer.Appearance.Empty.Options.UseBackColor = true;
            this.gridViewCustomer.Appearance.Empty.Options.UseFont = true;
            this.gridViewCustomer.Appearance.EvenRow.BackColor = System.Drawing.Color.Linen;
            this.gridViewCustomer.Appearance.EvenRow.BackColor2 = System.Drawing.Color.AntiqueWhite;
            this.gridViewCustomer.Appearance.EvenRow.Font = new System.Drawing.Font("Tahoma", 12F);
            this.gridViewCustomer.Appearance.EvenRow.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.ForwardDiagonal;
            this.gridViewCustomer.Appearance.EvenRow.Options.UseBackColor = true;
            this.gridViewCustomer.Appearance.EvenRow.Options.UseFont = true;
            this.gridViewCustomer.Appearance.FilterCloseButton.BackColor = System.Drawing.Color.Orange;
            this.gridViewCustomer.Appearance.FilterCloseButton.BorderColor = System.Drawing.Color.Orange;
            this.gridViewCustomer.Appearance.FilterCloseButton.Font = new System.Drawing.Font("Tahoma", 12F);
            this.gridViewCustomer.Appearance.FilterCloseButton.Options.UseBackColor = true;
            this.gridViewCustomer.Appearance.FilterCloseButton.Options.UseBorderColor = true;
            this.gridViewCustomer.Appearance.FilterCloseButton.Options.UseFont = true;
            this.gridViewCustomer.Appearance.FilterPanel.BackColor = System.Drawing.Color.DarkOrange;
            this.gridViewCustomer.Appearance.FilterPanel.BackColor2 = System.Drawing.Color.Orange;
            this.gridViewCustomer.Appearance.FilterPanel.Font = new System.Drawing.Font("Tahoma", 12F);
            this.gridViewCustomer.Appearance.FilterPanel.ForeColor = System.Drawing.Color.Black;
            this.gridViewCustomer.Appearance.FilterPanel.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.BackwardDiagonal;
            this.gridViewCustomer.Appearance.FilterPanel.Options.UseBackColor = true;
            this.gridViewCustomer.Appearance.FilterPanel.Options.UseFont = true;
            this.gridViewCustomer.Appearance.FilterPanel.Options.UseForeColor = true;
            this.gridViewCustomer.Appearance.FixedLine.Font = new System.Drawing.Font("Tahoma", 12F);
            this.gridViewCustomer.Appearance.FixedLine.Options.UseFont = true;
            this.gridViewCustomer.Appearance.FocusedCell.Font = new System.Drawing.Font("Tahoma", 12F);
            this.gridViewCustomer.Appearance.FocusedCell.Options.UseFont = true;
            this.gridViewCustomer.Appearance.FocusedRow.BackColor = System.Drawing.Color.RoyalBlue;
            this.gridViewCustomer.Appearance.FocusedRow.BackColor2 = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(192)))));
            this.gridViewCustomer.Appearance.FocusedRow.Font = new System.Drawing.Font("Tahoma", 12F);
            this.gridViewCustomer.Appearance.FocusedRow.ForeColor = System.Drawing.Color.White;
            this.gridViewCustomer.Appearance.FocusedRow.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.Vertical;
            this.gridViewCustomer.Appearance.FocusedRow.Options.UseBackColor = true;
            this.gridViewCustomer.Appearance.FocusedRow.Options.UseFont = true;
            this.gridViewCustomer.Appearance.FocusedRow.Options.UseForeColor = true;
            this.gridViewCustomer.Appearance.FooterPanel.BackColor = System.Drawing.Color.Orange;
            this.gridViewCustomer.Appearance.FooterPanel.BorderColor = System.Drawing.Color.Orange;
            this.gridViewCustomer.Appearance.FooterPanel.Font = new System.Drawing.Font("Tahoma", 12F);
            this.gridViewCustomer.Appearance.FooterPanel.Options.UseBackColor = true;
            this.gridViewCustomer.Appearance.FooterPanel.Options.UseBorderColor = true;
            this.gridViewCustomer.Appearance.FooterPanel.Options.UseFont = true;
            this.gridViewCustomer.Appearance.GroupButton.BackColor = System.Drawing.Color.Wheat;
            this.gridViewCustomer.Appearance.GroupButton.BorderColor = System.Drawing.Color.Wheat;
            this.gridViewCustomer.Appearance.GroupButton.Font = new System.Drawing.Font("Tahoma", 12F);
            this.gridViewCustomer.Appearance.GroupButton.Options.UseBackColor = true;
            this.gridViewCustomer.Appearance.GroupButton.Options.UseBorderColor = true;
            this.gridViewCustomer.Appearance.GroupButton.Options.UseFont = true;
            this.gridViewCustomer.Appearance.GroupFooter.BackColor = System.Drawing.Color.Wheat;
            this.gridViewCustomer.Appearance.GroupFooter.BorderColor = System.Drawing.Color.Wheat;
            this.gridViewCustomer.Appearance.GroupFooter.Font = new System.Drawing.Font("Tahoma", 12F);
            this.gridViewCustomer.Appearance.GroupFooter.Options.UseBackColor = true;
            this.gridViewCustomer.Appearance.GroupFooter.Options.UseBorderColor = true;
            this.gridViewCustomer.Appearance.GroupFooter.Options.UseFont = true;
            this.gridViewCustomer.Appearance.GroupPanel.BackColor = System.Drawing.Color.RoyalBlue;
            this.gridViewCustomer.Appearance.GroupPanel.Font = new System.Drawing.Font("Tahoma", 12F);
            this.gridViewCustomer.Appearance.GroupPanel.ForeColor = System.Drawing.Color.White;
            this.gridViewCustomer.Appearance.GroupPanel.Options.UseBackColor = true;
            this.gridViewCustomer.Appearance.GroupPanel.Options.UseFont = true;
            this.gridViewCustomer.Appearance.GroupPanel.Options.UseForeColor = true;
            this.gridViewCustomer.Appearance.GroupRow.BackColor = System.Drawing.Color.Wheat;
            this.gridViewCustomer.Appearance.GroupRow.Font = new System.Drawing.Font("Tahoma", 12F);
            this.gridViewCustomer.Appearance.GroupRow.Options.UseBackColor = true;
            this.gridViewCustomer.Appearance.GroupRow.Options.UseFont = true;
            this.gridViewCustomer.Appearance.HeaderPanel.BackColor = System.Drawing.Color.Orange;
            this.gridViewCustomer.Appearance.HeaderPanel.BorderColor = System.Drawing.Color.Orange;
            this.gridViewCustomer.Appearance.HeaderPanel.Font = new System.Drawing.Font("Tahoma", 12F);
            this.gridViewCustomer.Appearance.HeaderPanel.Options.UseBackColor = true;
            this.gridViewCustomer.Appearance.HeaderPanel.Options.UseBorderColor = true;
            this.gridViewCustomer.Appearance.HeaderPanel.Options.UseFont = true;
            this.gridViewCustomer.Appearance.HideSelectionRow.BackColor = System.Drawing.Color.LightSlateGray;
            this.gridViewCustomer.Appearance.HideSelectionRow.Font = new System.Drawing.Font("Tahoma", 12F);
            this.gridViewCustomer.Appearance.HideSelectionRow.Options.UseBackColor = true;
            this.gridViewCustomer.Appearance.HideSelectionRow.Options.UseFont = true;
            this.gridViewCustomer.Appearance.HorzLine.BackColor = System.Drawing.Color.Tan;
            this.gridViewCustomer.Appearance.HorzLine.Font = new System.Drawing.Font("Tahoma", 12F);
            this.gridViewCustomer.Appearance.HorzLine.Options.UseBackColor = true;
            this.gridViewCustomer.Appearance.HorzLine.Options.UseFont = true;
            this.gridViewCustomer.Appearance.OddRow.BackColor = System.Drawing.Color.White;
            this.gridViewCustomer.Appearance.OddRow.Font = new System.Drawing.Font("Tahoma", 12F);
            this.gridViewCustomer.Appearance.OddRow.Options.UseBackColor = true;
            this.gridViewCustomer.Appearance.OddRow.Options.UseFont = true;
            this.gridViewCustomer.Appearance.Preview.BackColor = System.Drawing.Color.Khaki;
            this.gridViewCustomer.Appearance.Preview.BackColor2 = System.Drawing.Color.Cornsilk;
            this.gridViewCustomer.Appearance.Preview.Font = new System.Drawing.Font("Tahoma", 12F);
            this.gridViewCustomer.Appearance.Preview.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.BackwardDiagonal;
            this.gridViewCustomer.Appearance.Preview.Options.UseBackColor = true;
            this.gridViewCustomer.Appearance.Preview.Options.UseFont = true;
            this.gridViewCustomer.Appearance.Row.BackColor = System.Drawing.Color.White;
            this.gridViewCustomer.Appearance.Row.Font = new System.Drawing.Font("Tahoma", 12F);
            this.gridViewCustomer.Appearance.Row.Options.UseBackColor = true;
            this.gridViewCustomer.Appearance.Row.Options.UseFont = true;
            this.gridViewCustomer.Appearance.RowSeparator.BackColor = System.Drawing.Color.LightSkyBlue;
            this.gridViewCustomer.Appearance.RowSeparator.Font = new System.Drawing.Font("Tahoma", 12F);
            this.gridViewCustomer.Appearance.RowSeparator.Options.UseBackColor = true;
            this.gridViewCustomer.Appearance.RowSeparator.Options.UseFont = true;
            this.gridViewCustomer.Appearance.SelectedRow.Font = new System.Drawing.Font("Tahoma", 12F);
            this.gridViewCustomer.Appearance.SelectedRow.Options.UseFont = true;
            this.gridViewCustomer.Appearance.TopNewRow.Font = new System.Drawing.Font("Tahoma", 12F);
            this.gridViewCustomer.Appearance.TopNewRow.Options.UseFont = true;
            this.gridViewCustomer.Appearance.VertLine.BackColor = System.Drawing.Color.Tan;
            this.gridViewCustomer.Appearance.VertLine.Font = new System.Drawing.Font("Tahoma", 12F);
            this.gridViewCustomer.Appearance.VertLine.Options.UseBackColor = true;
            this.gridViewCustomer.Appearance.VertLine.Options.UseFont = true;
            this.gridViewCustomer.Appearance.ViewCaption.Font = new System.Drawing.Font("Tahoma", 12F);
            this.gridViewCustomer.Appearance.ViewCaption.Options.UseFont = true;
            this.gridViewCustomer.Columns.AddRange(new DevExpress.XtraGrid.Columns.GridColumn[] {
            this.colCustomerId,
            this.colCustomerName,
            this.colContactPerson1,
            this.colCustomerType});
            this.gridViewCustomer.FocusRectStyle = DevExpress.XtraGrid.Views.Grid.DrawFocusRectStyle.RowFocus;
            this.gridViewCustomer.Name = "gridViewCustomer";
            this.gridViewCustomer.OptionsSelection.EnableAppearanceFocusedCell = false;
            this.gridViewCustomer.OptionsView.ShowAutoFilterRow = true;
            this.gridViewCustomer.OptionsView.ShowGroupPanel = false;
            this.gridViewCustomer.SortInfo.AddRange(new DevExpress.XtraGrid.Columns.GridColumnSortInfo[] {
            new DevExpress.XtraGrid.Columns.GridColumnSortInfo(this.colCustomerName, DevExpress.Data.ColumnSortOrder.Ascending)});
            this.gridViewCustomer.PopupMenuShowing += new DevExpress.XtraGrid.Views.Grid.PopupMenuShowingEventHandler(this.searchLookUpEditView_PopupMenuShowing);
            // 
            // colCustomerId
            // 
            this.colCustomerId.AppearanceCell.Font = new System.Drawing.Font("Tahoma", 9.75F);
            this.colCustomerId.AppearanceCell.Options.UseFont = true;
            this.colCustomerId.AppearanceHeader.Font = new System.Drawing.Font("Tahoma", 11.25F);
            this.colCustomerId.AppearanceHeader.Options.UseFont = true;
            this.colCustomerId.Caption = "ID#";
            this.colCustomerId.FieldName = "CustomerId";
            this.colCustomerId.MinWidth = 30;
            this.colCustomerId.Name = "colCustomerId";
            this.colCustomerId.OptionsColumn.ReadOnly = true;
            this.colCustomerId.Visible = true;
            this.colCustomerId.VisibleIndex = 1;
            this.colCustomerId.Width = 80;
            // 
            // colCustomerName
            // 
            this.colCustomerName.AppearanceCell.Font = new System.Drawing.Font("Tahoma", 12F);
            this.colCustomerName.AppearanceCell.Options.UseFont = true;
            this.colCustomerName.AppearanceHeader.Font = new System.Drawing.Font("Tahoma", 11.25F);
            this.colCustomerName.AppearanceHeader.Options.UseFont = true;
            this.colCustomerName.FieldName = "CustomerName";
            this.colCustomerName.Name = "colCustomerName";
            this.colCustomerName.Visible = true;
            this.colCustomerName.VisibleIndex = 0;
            this.colCustomerName.Width = 612;
            // 
            // colContactPerson1
            // 
            this.colContactPerson1.FieldName = "ContactPerson";
            this.colContactPerson1.Name = "colContactPerson1";
            // 
            // colCustomerType
            // 
            this.colCustomerType.FieldName = "CustomerType";
            this.colCustomerType.Name = "colCustomerType";
            // 
            // lookUpEditPersonnel
            // 
            this.lookUpEditPersonnel.EnterMoveNextControl = true;
            this.lookUpEditPersonnel.Location = new System.Drawing.Point(779, 132);
            this.lookUpEditPersonnel.Name = "lookUpEditPersonnel";
            this.lookUpEditPersonnel.Properties.Appearance.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lookUpEditPersonnel.Properties.Appearance.Options.UseFont = true;
            this.lookUpEditPersonnel.Properties.AppearanceDropDown.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lookUpEditPersonnel.Properties.AppearanceDropDown.Options.UseFont = true;
            this.lookUpEditPersonnel.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.lookUpEditPersonnel.Properties.DataSource = this.xpDataViewPersonnel1;
            this.lookUpEditPersonnel.Properties.DisplayMember = "PersonName";
            this.lookUpEditPersonnel.Properties.NullText = "";
            this.lookUpEditPersonnel.Properties.PopupView = this.gridViewPersonnel;
            this.lookUpEditPersonnel.Properties.ValueMember = "PersonnelId";
            this.lookUpEditPersonnel.Size = new System.Drawing.Size(624, 26);
            this.lookUpEditPersonnel.StyleController = this.layoutControlHeader;
            this.lookUpEditPersonnel.TabIndex = 4;
            this.lookUpEditPersonnel.ToolTip = "Double Click to Add new Personnel or Employee";
            this.lookUpEditPersonnel.ToolTipIconType = DevExpress.Utils.ToolTipIconType.Information;
            this.lookUpEditPersonnel.Popup += new System.EventHandler(this.lookUpEditPersonnel_Popup);
            this.lookUpEditPersonnel.CloseUp += new DevExpress.XtraEditors.Controls.CloseUpEventHandler(this.lookUpEditPersonnel_CloseUp);
            this.lookUpEditPersonnel.EditValueChanged += new System.EventHandler(this.lookUpEditPersonnel_EditValueChanged);
            this.lookUpEditPersonnel.DoubleClick += new System.EventHandler(this.lookUpEditPersonnel_DoubleClick);
            // 
            // gridViewPersonnel
            // 
            this.gridViewPersonnel.Appearance.ColumnFilterButton.Font = new System.Drawing.Font("Tahoma", 11.25F);
            this.gridViewPersonnel.Appearance.ColumnFilterButton.Options.UseFont = true;
            this.gridViewPersonnel.Appearance.ColumnFilterButtonActive.Font = new System.Drawing.Font("Tahoma", 11.25F);
            this.gridViewPersonnel.Appearance.ColumnFilterButtonActive.Options.UseFont = true;
            this.gridViewPersonnel.Appearance.CustomizationFormHint.Font = new System.Drawing.Font("Tahoma", 11.25F);
            this.gridViewPersonnel.Appearance.CustomizationFormHint.Options.UseFont = true;
            this.gridViewPersonnel.Appearance.DetailTip.Font = new System.Drawing.Font("Tahoma", 11.25F);
            this.gridViewPersonnel.Appearance.DetailTip.Options.UseFont = true;
            this.gridViewPersonnel.Appearance.Empty.Font = new System.Drawing.Font("Tahoma", 11.25F);
            this.gridViewPersonnel.Appearance.Empty.Options.UseFont = true;
            this.gridViewPersonnel.Appearance.EvenRow.Font = new System.Drawing.Font("Tahoma", 11.25F);
            this.gridViewPersonnel.Appearance.EvenRow.Options.UseFont = true;
            this.gridViewPersonnel.Appearance.FilterCloseButton.Font = new System.Drawing.Font("Tahoma", 11.25F);
            this.gridViewPersonnel.Appearance.FilterCloseButton.Options.UseFont = true;
            this.gridViewPersonnel.Appearance.FilterPanel.Font = new System.Drawing.Font("Tahoma", 11.25F);
            this.gridViewPersonnel.Appearance.FilterPanel.Options.UseFont = true;
            this.gridViewPersonnel.Appearance.FixedLine.Font = new System.Drawing.Font("Tahoma", 11.25F);
            this.gridViewPersonnel.Appearance.FixedLine.Options.UseFont = true;
            this.gridViewPersonnel.Appearance.FocusedCell.Font = new System.Drawing.Font("Tahoma", 11.25F);
            this.gridViewPersonnel.Appearance.FocusedCell.Options.UseFont = true;
            this.gridViewPersonnel.Appearance.FocusedRow.Font = new System.Drawing.Font("Tahoma", 11.25F);
            this.gridViewPersonnel.Appearance.FocusedRow.Options.UseFont = true;
            this.gridViewPersonnel.Appearance.FooterPanel.Font = new System.Drawing.Font("Tahoma", 11.25F);
            this.gridViewPersonnel.Appearance.FooterPanel.Options.UseFont = true;
            this.gridViewPersonnel.Appearance.GroupButton.Font = new System.Drawing.Font("Tahoma", 11.25F);
            this.gridViewPersonnel.Appearance.GroupButton.Options.UseFont = true;
            this.gridViewPersonnel.Appearance.GroupFooter.Font = new System.Drawing.Font("Tahoma", 11.25F);
            this.gridViewPersonnel.Appearance.GroupFooter.Options.UseFont = true;
            this.gridViewPersonnel.Appearance.GroupPanel.Font = new System.Drawing.Font("Tahoma", 11.25F);
            this.gridViewPersonnel.Appearance.GroupPanel.Options.UseFont = true;
            this.gridViewPersonnel.Appearance.GroupRow.Font = new System.Drawing.Font("Tahoma", 11.25F);
            this.gridViewPersonnel.Appearance.GroupRow.Options.UseFont = true;
            this.gridViewPersonnel.Appearance.HeaderPanel.Font = new System.Drawing.Font("Tahoma", 11.25F);
            this.gridViewPersonnel.Appearance.HeaderPanel.Options.UseFont = true;
            this.gridViewPersonnel.Appearance.HideSelectionRow.Font = new System.Drawing.Font("Tahoma", 11.25F);
            this.gridViewPersonnel.Appearance.HideSelectionRow.Options.UseFont = true;
            this.gridViewPersonnel.Appearance.HorzLine.Font = new System.Drawing.Font("Tahoma", 11.25F);
            this.gridViewPersonnel.Appearance.HorzLine.Options.UseFont = true;
            this.gridViewPersonnel.Appearance.OddRow.Font = new System.Drawing.Font("Tahoma", 11.25F);
            this.gridViewPersonnel.Appearance.OddRow.Options.UseFont = true;
            this.gridViewPersonnel.Appearance.Preview.Font = new System.Drawing.Font("Tahoma", 11.25F);
            this.gridViewPersonnel.Appearance.Preview.Options.UseFont = true;
            this.gridViewPersonnel.Appearance.Row.Font = new System.Drawing.Font("Tahoma", 11.25F);
            this.gridViewPersonnel.Appearance.Row.Options.UseFont = true;
            this.gridViewPersonnel.Appearance.RowSeparator.Font = new System.Drawing.Font("Tahoma", 11.25F);
            this.gridViewPersonnel.Appearance.RowSeparator.Options.UseFont = true;
            this.gridViewPersonnel.Appearance.SelectedRow.Font = new System.Drawing.Font("Tahoma", 11.25F);
            this.gridViewPersonnel.Appearance.SelectedRow.Options.UseFont = true;
            this.gridViewPersonnel.Appearance.TopNewRow.Font = new System.Drawing.Font("Tahoma", 11.25F);
            this.gridViewPersonnel.Appearance.TopNewRow.Options.UseFont = true;
            this.gridViewPersonnel.Appearance.VertLine.Font = new System.Drawing.Font("Tahoma", 11.25F);
            this.gridViewPersonnel.Appearance.VertLine.Options.UseFont = true;
            this.gridViewPersonnel.Appearance.ViewCaption.Font = new System.Drawing.Font("Tahoma", 11.25F);
            this.gridViewPersonnel.Appearance.ViewCaption.Options.UseFont = true;
            this.gridViewPersonnel.Columns.AddRange(new DevExpress.XtraGrid.Columns.GridColumn[] {
            this.colPersonName,
            this.colPersonnelId,
            this.colAddress12,
            this.colAddress21,
            this.colPhone2,
            this.colFax2,
            this.colEmail2,
            this.colBranchId});
            this.gridViewPersonnel.FocusRectStyle = DevExpress.XtraGrid.Views.Grid.DrawFocusRectStyle.RowFocus;
            this.gridViewPersonnel.Name = "gridViewPersonnel";
            this.gridViewPersonnel.OptionsSelection.EnableAppearanceFocusedCell = false;
            this.gridViewPersonnel.OptionsView.ShowAutoFilterRow = true;
            this.gridViewPersonnel.OptionsView.ShowGroupPanel = false;
            this.gridViewPersonnel.SortInfo.AddRange(new DevExpress.XtraGrid.Columns.GridColumnSortInfo[] {
            new DevExpress.XtraGrid.Columns.GridColumnSortInfo(this.colPersonName, DevExpress.Data.ColumnSortOrder.Ascending)});
            this.gridViewPersonnel.PopupMenuShowing += new DevExpress.XtraGrid.Views.Grid.PopupMenuShowingEventHandler(this.searchLookUpEditView_PopupMenuShowing);
            // 
            // colPersonName
            // 
            this.colPersonName.FieldName = "PersonName";
            this.colPersonName.Name = "colPersonName";
            this.colPersonName.Visible = true;
            this.colPersonName.VisibleIndex = 0;
            this.colPersonName.Width = 894;
            // 
            // colPersonnelId
            // 
            this.colPersonnelId.FieldName = "PersonnelId";
            this.colPersonnelId.Name = "colPersonnelId";
            this.colPersonnelId.Visible = true;
            this.colPersonnelId.VisibleIndex = 1;
            this.colPersonnelId.Width = 174;
            // 
            // colAddress12
            // 
            this.colAddress12.FieldName = "Address1";
            this.colAddress12.Name = "colAddress12";
            this.colAddress12.Width = 68;
            // 
            // colAddress21
            // 
            this.colAddress21.FieldName = "Address2";
            this.colAddress21.Name = "colAddress21";
            this.colAddress21.Width = 68;
            // 
            // colPhone2
            // 
            this.colPhone2.FieldName = "Phone";
            this.colPhone2.Name = "colPhone2";
            this.colPhone2.Width = 68;
            // 
            // colFax2
            // 
            this.colFax2.FieldName = "Fax";
            this.colFax2.Name = "colFax2";
            this.colFax2.Width = 68;
            // 
            // colEmail2
            // 
            this.colEmail2.FieldName = "Email";
            this.colEmail2.Name = "colEmail2";
            this.colEmail2.Width = 68;
            // 
            // colBranchId
            // 
            this.colBranchId.FieldName = "BranchId";
            this.colBranchId.Name = "colBranchId";
            this.colBranchId.Width = 76;
            // 
            // lookUpEditContact
            // 
            this.lookUpEditContact.EnterMoveNextControl = true;
            this.lookUpEditContact.Location = new System.Drawing.Point(779, 132);
            this.lookUpEditContact.Name = "lookUpEditContact";
            this.lookUpEditContact.Properties.Appearance.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lookUpEditContact.Properties.Appearance.Options.UseFont = true;
            this.lookUpEditContact.Properties.AppearanceDropDown.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lookUpEditContact.Properties.AppearanceDropDown.Options.UseFont = true;
            this.lookUpEditContact.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.lookUpEditContact.Properties.DataSource = this.xpDataViewContact1;
            this.lookUpEditContact.Properties.DisplayMember = "ContactName";
            this.lookUpEditContact.Properties.NullText = "";
            this.lookUpEditContact.Properties.PopupView = this.gridViewContact;
            this.lookUpEditContact.Properties.ValueMember = "ContactId";
            this.lookUpEditContact.Size = new System.Drawing.Size(624, 26);
            this.lookUpEditContact.StyleController = this.layoutControlHeader;
            this.lookUpEditContact.TabIndex = 4;
            this.lookUpEditContact.ToolTip = "Double click to Add new Contact";
            this.lookUpEditContact.ToolTipIconType = DevExpress.Utils.ToolTipIconType.Information;
            this.lookUpEditContact.Popup += new System.EventHandler(this.lookUpEditContact_Popup);
            this.lookUpEditContact.CloseUp += new DevExpress.XtraEditors.Controls.CloseUpEventHandler(this.lookUpEditContact_CloseUp);
            this.lookUpEditContact.EditValueChanged += new System.EventHandler(this.lookUpEditContact_EditValueChanged);
            this.lookUpEditContact.DoubleClick += new System.EventHandler(this.lookUpEditContact_DoubleClick);
            // 
            // xpDataViewContact1
            // 
            this.xpDataViewContact1.Properties.AddRange(new DevExpress.Xpo.DataViewProperty[] {
            new DevExpress.Xpo.DataViewProperty("ContactName", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("ContactId", typeof(int)),
            new DevExpress.Xpo.DataViewProperty("Address1", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("Address2", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("Phone", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("Fax", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("Email", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("CityTownID", typeof(int)),
            new DevExpress.Xpo.DataViewProperty("ProvinceID", typeof(int)),
            new DevExpress.Xpo.DataViewProperty("BarangayID", typeof(int))});
            this.xpDataViewContact1.Sorting.AddRange(new DevExpress.Xpo.SortProperty[] {
            new DevExpress.Xpo.SortProperty("[ContactName]", DevExpress.Xpo.DB.SortingDirection.Ascending)});
            this.xpDataViewContact1.WhereClause = null;
            // 
            // gridViewContact
            // 
            this.gridViewContact.Appearance.ColumnFilterButton.Font = new System.Drawing.Font("Tahoma", 11.25F);
            this.gridViewContact.Appearance.ColumnFilterButton.Options.UseFont = true;
            this.gridViewContact.Appearance.ColumnFilterButtonActive.Font = new System.Drawing.Font("Tahoma", 11.25F);
            this.gridViewContact.Appearance.ColumnFilterButtonActive.Options.UseFont = true;
            this.gridViewContact.Appearance.CustomizationFormHint.Font = new System.Drawing.Font("Tahoma", 11.25F);
            this.gridViewContact.Appearance.CustomizationFormHint.Options.UseFont = true;
            this.gridViewContact.Appearance.DetailTip.Font = new System.Drawing.Font("Tahoma", 11.25F);
            this.gridViewContact.Appearance.DetailTip.Options.UseFont = true;
            this.gridViewContact.Appearance.Empty.Font = new System.Drawing.Font("Tahoma", 11.25F);
            this.gridViewContact.Appearance.Empty.Options.UseFont = true;
            this.gridViewContact.Appearance.EvenRow.Font = new System.Drawing.Font("Tahoma", 11.25F);
            this.gridViewContact.Appearance.EvenRow.Options.UseFont = true;
            this.gridViewContact.Appearance.FilterCloseButton.Font = new System.Drawing.Font("Tahoma", 11.25F);
            this.gridViewContact.Appearance.FilterCloseButton.Options.UseFont = true;
            this.gridViewContact.Appearance.FilterPanel.Font = new System.Drawing.Font("Tahoma", 11.25F);
            this.gridViewContact.Appearance.FilterPanel.Options.UseFont = true;
            this.gridViewContact.Appearance.FixedLine.Font = new System.Drawing.Font("Tahoma", 11.25F);
            this.gridViewContact.Appearance.FixedLine.Options.UseFont = true;
            this.gridViewContact.Appearance.FocusedCell.Font = new System.Drawing.Font("Tahoma", 11.25F);
            this.gridViewContact.Appearance.FocusedCell.Options.UseFont = true;
            this.gridViewContact.Appearance.FocusedRow.Font = new System.Drawing.Font("Tahoma", 11.25F);
            this.gridViewContact.Appearance.FocusedRow.Options.UseFont = true;
            this.gridViewContact.Appearance.FooterPanel.Font = new System.Drawing.Font("Tahoma", 11.25F);
            this.gridViewContact.Appearance.FooterPanel.Options.UseFont = true;
            this.gridViewContact.Appearance.GroupButton.Font = new System.Drawing.Font("Tahoma", 11.25F);
            this.gridViewContact.Appearance.GroupButton.Options.UseFont = true;
            this.gridViewContact.Appearance.GroupFooter.Font = new System.Drawing.Font("Tahoma", 11.25F);
            this.gridViewContact.Appearance.GroupFooter.Options.UseFont = true;
            this.gridViewContact.Appearance.GroupPanel.Font = new System.Drawing.Font("Tahoma", 11.25F);
            this.gridViewContact.Appearance.GroupPanel.Options.UseFont = true;
            this.gridViewContact.Appearance.GroupRow.Font = new System.Drawing.Font("Tahoma", 11.25F);
            this.gridViewContact.Appearance.GroupRow.Options.UseFont = true;
            this.gridViewContact.Appearance.HeaderPanel.Font = new System.Drawing.Font("Tahoma", 11.25F);
            this.gridViewContact.Appearance.HeaderPanel.Options.UseFont = true;
            this.gridViewContact.Appearance.HideSelectionRow.Font = new System.Drawing.Font("Tahoma", 11.25F);
            this.gridViewContact.Appearance.HideSelectionRow.Options.UseFont = true;
            this.gridViewContact.Appearance.HorzLine.Font = new System.Drawing.Font("Tahoma", 11.25F);
            this.gridViewContact.Appearance.HorzLine.Options.UseFont = true;
            this.gridViewContact.Appearance.OddRow.Font = new System.Drawing.Font("Tahoma", 11.25F);
            this.gridViewContact.Appearance.OddRow.Options.UseFont = true;
            this.gridViewContact.Appearance.Preview.Font = new System.Drawing.Font("Tahoma", 11.25F);
            this.gridViewContact.Appearance.Preview.Options.UseFont = true;
            this.gridViewContact.Appearance.Row.Font = new System.Drawing.Font("Tahoma", 11.25F);
            this.gridViewContact.Appearance.Row.Options.UseFont = true;
            this.gridViewContact.Appearance.RowSeparator.Font = new System.Drawing.Font("Tahoma", 11.25F);
            this.gridViewContact.Appearance.RowSeparator.Options.UseFont = true;
            this.gridViewContact.Appearance.SelectedRow.Font = new System.Drawing.Font("Tahoma", 11.25F);
            this.gridViewContact.Appearance.SelectedRow.Options.UseFont = true;
            this.gridViewContact.Appearance.TopNewRow.Font = new System.Drawing.Font("Tahoma", 11.25F);
            this.gridViewContact.Appearance.TopNewRow.Options.UseFont = true;
            this.gridViewContact.Appearance.VertLine.Font = new System.Drawing.Font("Tahoma", 11.25F);
            this.gridViewContact.Appearance.VertLine.Options.UseFont = true;
            this.gridViewContact.Appearance.ViewCaption.Font = new System.Drawing.Font("Tahoma", 11.25F);
            this.gridViewContact.Appearance.ViewCaption.Options.UseFont = true;
            this.gridViewContact.Columns.AddRange(new DevExpress.XtraGrid.Columns.GridColumn[] {
            this.colContactName,
            this.colContactId,
            this.colNickName,
            this.colAddress11,
            this.colEmail1,
            this.colFax1,
            this.colPhone1});
            this.gridViewContact.FocusRectStyle = DevExpress.XtraGrid.Views.Grid.DrawFocusRectStyle.RowFocus;
            this.gridViewContact.Name = "gridViewContact";
            this.gridViewContact.OptionsSelection.EnableAppearanceFocusedCell = false;
            this.gridViewContact.OptionsView.ShowAutoFilterRow = true;
            this.gridViewContact.OptionsView.ShowGroupPanel = false;
            this.gridViewContact.PopupMenuShowing += new DevExpress.XtraGrid.Views.Grid.PopupMenuShowingEventHandler(this.searchLookUpEditView_PopupMenuShowing);
            // 
            // colContactName
            // 
            this.colContactName.AppearanceCell.Font = new System.Drawing.Font("Tahoma", 12F);
            this.colContactName.AppearanceCell.Options.UseFont = true;
            this.colContactName.AppearanceHeader.Font = new System.Drawing.Font("Tahoma", 11.25F);
            this.colContactName.AppearanceHeader.Options.UseFont = true;
            this.colContactName.FieldName = "ContactName";
            this.colContactName.Name = "colContactName";
            this.colContactName.OptionsColumn.ReadOnly = true;
            this.colContactName.Visible = true;
            this.colContactName.VisibleIndex = 0;
            this.colContactName.Width = 981;
            // 
            // colContactId
            // 
            this.colContactId.AppearanceCell.Font = new System.Drawing.Font("Tahoma", 12F);
            this.colContactId.AppearanceCell.Options.UseFont = true;
            this.colContactId.Caption = "ID#";
            this.colContactId.FieldName = "ContactId";
            this.colContactId.MinWidth = 30;
            this.colContactId.Name = "colContactId";
            this.colContactId.Visible = true;
            this.colContactId.VisibleIndex = 1;
            this.colContactId.Width = 87;
            // 
            // colNickName
            // 
            this.colNickName.FieldName = "NickName";
            this.colNickName.Name = "colNickName";
            this.colNickName.Width = 115;
            // 
            // colAddress11
            // 
            this.colAddress11.FieldName = "Address1";
            this.colAddress11.Name = "colAddress11";
            // 
            // colEmail1
            // 
            this.colEmail1.FieldName = "Email";
            this.colEmail1.Name = "colEmail1";
            // 
            // colFax1
            // 
            this.colFax1.FieldName = "Fax";
            this.colFax1.Name = "colFax1";
            // 
            // colPhone1
            // 
            this.colPhone1.FieldName = "Phone";
            this.colPhone1.Name = "colPhone1";
            // 
            // lookUpEditSourceFundAccountId
            // 
            this.lookUpEditSourceFundAccountId.Location = new System.Drawing.Point(1185, 12);
            this.lookUpEditSourceFundAccountId.Name = "lookUpEditSourceFundAccountId";
            this.lookUpEditSourceFundAccountId.Properties.Appearance.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lookUpEditSourceFundAccountId.Properties.Appearance.Options.UseFont = true;
            this.lookUpEditSourceFundAccountId.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.lookUpEditSourceFundAccountId.Properties.DataSource = this.xpDataViewSourceFund;
            this.lookUpEditSourceFundAccountId.Properties.DisplayMember = "AccountName";
            this.lookUpEditSourceFundAccountId.Properties.NullText = "";
            this.lookUpEditSourceFundAccountId.Properties.PopupView = this.searchLookUpEdit1View;
            this.lookUpEditSourceFundAccountId.Properties.ValueMember = "AccountId";
            this.lookUpEditSourceFundAccountId.Size = new System.Drawing.Size(218, 26);
            this.lookUpEditSourceFundAccountId.StyleController = this.layoutControlHeader;
            this.lookUpEditSourceFundAccountId.TabIndex = 15;
            this.lookUpEditSourceFundAccountId.Popup += new System.EventHandler(this.lookUpEditSourceFundAccountId_Popup);
            this.lookUpEditSourceFundAccountId.CloseUp += new DevExpress.XtraEditors.Controls.CloseUpEventHandler(this.lookUpEditSourceFundAccountId_CloseUp);
            this.lookUpEditSourceFundAccountId.EditValueChanged += new System.EventHandler(this.lookUpEditSourceFundAccountId_EditValueChanged);
            // 
            // xpDataViewSourceFund
            // 
            this.xpDataViewSourceFund.Properties.AddRange(new DevExpress.Xpo.DataViewProperty[] {
            new DevExpress.Xpo.DataViewProperty("AccountId", typeof(int)),
            new DevExpress.Xpo.DataViewProperty("AccountName", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("SubsidiaryAccountId", typeof(int))});
            this.xpDataViewSourceFund.Sorting.AddRange(new DevExpress.Xpo.SortProperty[] {
            new DevExpress.Xpo.SortProperty("[AccountName]", DevExpress.Xpo.DB.SortingDirection.Ascending)});
            // 
            // searchLookUpEdit1View
            // 
            this.searchLookUpEdit1View.FocusRectStyle = DevExpress.XtraGrid.Views.Grid.DrawFocusRectStyle.RowFocus;
            this.searchLookUpEdit1View.Name = "searchLookUpEdit1View";
            this.searchLookUpEdit1View.OptionsSelection.EnableAppearanceFocusedCell = false;
            this.searchLookUpEdit1View.OptionsView.ShowGroupPanel = false;
            // 
            // lookUpEditCostCenter
            // 
            this.lookUpEditCostCenter.Location = new System.Drawing.Point(657, 104);
            this.lookUpEditCostCenter.Name = "lookUpEditCostCenter";
            this.lookUpEditCostCenter.Properties.Appearance.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lookUpEditCostCenter.Properties.Appearance.Options.UseFont = true;
            this.lookUpEditCostCenter.Properties.AppearanceDropDown.Font = new System.Drawing.Font("Tahoma", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lookUpEditCostCenter.Properties.AppearanceDropDown.Options.UseFont = true;
            this.lookUpEditCostCenter.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.lookUpEditCostCenter.Properties.DataSource = this.xpDataViewCostCenter;
            this.lookUpEditCostCenter.Properties.DisplayMember = "CostCenterName";
            this.lookUpEditCostCenter.Properties.NullText = "";
            this.lookUpEditCostCenter.Properties.PopupView = this.mcSearchLookUpEditCostCenterView;
            this.lookUpEditCostCenter.Properties.ShowAddNewButton = true;
            this.lookUpEditCostCenter.Properties.ValueMember = "CostCenterId";
            this.lookUpEditCostCenter.Size = new System.Drawing.Size(417, 26);
            this.lookUpEditCostCenter.StyleController = this.layoutControlHeader;
            this.lookUpEditCostCenter.TabIndex = 6;
            this.lookUpEditCostCenter.ToolTip = "Double Click to Add new Cost Center";
            this.lookUpEditCostCenter.AddNewValue += new DevExpress.XtraEditors.Controls.AddNewValueEventHandler(this.lookUpEditCostCenter_AddNewValue);
            this.lookUpEditCostCenter.ProcessNewValue += new DevExpress.XtraEditors.Controls.ProcessNewValueEventHandler(this.lookUpEditCostCenter_ProcessNewValue);
            this.lookUpEditCostCenter.EditValueChanged += new System.EventHandler(this.lookUpEditCostCenter_EditValueChanged);
            this.lookUpEditCostCenter.DoubleClick += new System.EventHandler(this.lookUpEditCostCenter_DoubleClick);
            // 
            // xpDataViewCostCenter
            // 
            this.xpDataViewCostCenter.Properties.AddRange(new DevExpress.Xpo.DataViewProperty[] {
            new DevExpress.Xpo.DataViewProperty("CostCenterName", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("CostCenterId", typeof(int))});
            this.xpDataViewCostCenter.session = null;
            this.xpDataViewCostCenter.ViewName = "CostCenterView";
            this.xpDataViewCostCenter.WhereClause = null;
            // 
            // mcSearchLookUpEditCostCenterView
            // 
            this.mcSearchLookUpEditCostCenterView.Appearance.HeaderPanel.TextOptions.Trimming = DevExpress.Utils.Trimming.Word;
            this.mcSearchLookUpEditCostCenterView.Appearance.HeaderPanel.TextOptions.WordWrap = DevExpress.Utils.WordWrap.Wrap;
            this.mcSearchLookUpEditCostCenterView.AppearancePrint.Row.Options.UseBorderColor = true;
            this.mcSearchLookUpEditCostCenterView.AppearancePrint.Row.TextOptions.WordWrap = DevExpress.Utils.WordWrap.Wrap;
            this.mcSearchLookUpEditCostCenterView.Columns.AddRange(new DevExpress.XtraGrid.Columns.GridColumn[] {
            this.colCostCenterName,
            this.colCostCenterId});
            this.mcSearchLookUpEditCostCenterView.FocusRectStyle = DevExpress.XtraGrid.Views.Grid.DrawFocusRectStyle.RowFocus;
            this.mcSearchLookUpEditCostCenterView.GridViewVisibleWidth = 0;
            this.mcSearchLookUpEditCostCenterView.IsLandscape = false;
            this.mcSearchLookUpEditCostCenterView.IsLayoutChanged = false;
            this.mcSearchLookUpEditCostCenterView.Name = "mcSearchLookUpEditCostCenterView";
            this.mcSearchLookUpEditCostCenterView.OptionsBehavior.AutoExpandAllGroups = true;
            this.mcSearchLookUpEditCostCenterView.OptionsLayout.Columns.StoreAppearance = true;
            this.mcSearchLookUpEditCostCenterView.OptionsLayout.StoreAllOptions = true;
            this.mcSearchLookUpEditCostCenterView.OptionsLayout.StoreAppearance = true;
            this.mcSearchLookUpEditCostCenterView.OptionsLayout.StoreFormatRules = true;
            this.mcSearchLookUpEditCostCenterView.OptionsMenu.EnableGroupRowMenu = true;
            this.mcSearchLookUpEditCostCenterView.OptionsMenu.ShowConditionalFormattingItem = true;
            this.mcSearchLookUpEditCostCenterView.OptionsMenu.ShowFooterItem = true;
            this.mcSearchLookUpEditCostCenterView.OptionsMenu.ShowGroupSummaryEditorItem = true;
            this.mcSearchLookUpEditCostCenterView.OptionsPrint.AutoWidth = false;
            this.mcSearchLookUpEditCostCenterView.OptionsSelection.EnableAppearanceFocusedCell = false;
            this.mcSearchLookUpEditCostCenterView.OptionsView.ColumnAutoWidth = false;
            this.mcSearchLookUpEditCostCenterView.OptionsView.ColumnHeaderAutoHeight = DevExpress.Utils.DefaultBoolean.True;
            this.mcSearchLookUpEditCostCenterView.OptionsView.RowAutoHeight = true;
            this.mcSearchLookUpEditCostCenterView.OptionsView.ShowFooter = true;
            this.mcSearchLookUpEditCostCenterView.OptionsView.ShowGroupedColumns = true;
            this.mcSearchLookUpEditCostCenterView.OptionsView.ShowGroupPanel = false;
            this.mcSearchLookUpEditCostCenterView.ParentFormName = null;
            this.mcSearchLookUpEditCostCenterView.ReportName = null;
            this.mcSearchLookUpEditCostCenterView.session = null;
            this.mcSearchLookUpEditCostCenterView.SourceViewName = null;
            this.mcSearchLookUpEditCostCenterView.ViewSubTitle = null;
            this.mcSearchLookUpEditCostCenterView.ViewTitle = null;
            this.mcSearchLookUpEditCostCenterView.XMLGridLayoutPath = null;
            // 
            // colCostCenterName
            // 
            this.colCostCenterName.AccessRoleIds = null;
            this.colCostCenterName.ColumnWidthRate = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.colCostCenterName.FieldName = "CostCenterName";
            this.colCostCenterName.IsVariableDisplayFormat = false;
            this.colCostCenterName.Name = "colCostCenterName";
            this.colCostCenterName.Visible = true;
            this.colCostCenterName.VisibleIndex = 0;
            this.colCostCenterName.Width = 439;
            // 
            // colCostCenterId
            // 
            this.colCostCenterId.AccessRoleIds = null;
            this.colCostCenterId.ColumnWidthRate = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.colCostCenterId.FieldName = "CostCenterId";
            this.colCostCenterId.IsVariableDisplayFormat = false;
            this.colCostCenterId.Name = "colCostCenterId";
            this.colCostCenterId.Visible = true;
            this.colCostCenterId.VisibleIndex = 1;
            // 
            // lookUpEditDocNo
            // 
            this.lookUpEditDocNo.Location = new System.Drawing.Point(120, 4);
            this.lookUpEditDocNo.Name = "lookUpEditDocNo";
            this.lookUpEditDocNo.Properties.Appearance.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lookUpEditDocNo.Properties.Appearance.Options.UseFont = true;
            this.lookUpEditDocNo.Properties.AppearanceDropDown.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lookUpEditDocNo.Properties.AppearanceDropDown.Options.UseFont = true;
            this.lookUpEditDocNo.Properties.BestFitMode = DevExpress.XtraEditors.Controls.BestFitMode.BestFitResizePopup;
            this.lookUpEditDocNo.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.lookUpEditDocNo.Properties.Columns.AddRange(new DevExpress.XtraEditors.Controls.LookUpColumnInfo[] {
            new DevExpress.XtraEditors.Controls.LookUpColumnInfo("DocNo", "Doc No", 43, DevExpress.Utils.FormatType.None, "", true, DevExpress.Utils.HorzAlignment.Near, DevExpress.Data.ColumnSortOrder.None, DevExpress.Utils.DefaultBoolean.Default),
            new DevExpress.XtraEditors.Controls.LookUpColumnInfo("TransactionDate", "Transaction Date", 91, DevExpress.Utils.FormatType.DateTime, "MM/dd/yyyy", true, DevExpress.Utils.HorzAlignment.Near, DevExpress.Data.ColumnSortOrder.None, DevExpress.Utils.DefaultBoolean.Default),
            new DevExpress.XtraEditors.Controls.LookUpColumnInfo("DocCode", "Doc Code", 55, DevExpress.Utils.FormatType.None, "", true, DevExpress.Utils.HorzAlignment.Near, DevExpress.Data.ColumnSortOrder.None, DevExpress.Utils.DefaultBoolean.Default),
            new DevExpress.XtraEditors.Controls.LookUpColumnInfo("MainDocNO", "Main Doc NO", 70, DevExpress.Utils.FormatType.None, "", true, DevExpress.Utils.HorzAlignment.Near, DevExpress.Data.ColumnSortOrder.None, DevExpress.Utils.DefaultBoolean.Default),
            new DevExpress.XtraEditors.Controls.LookUpColumnInfo("HostBranchId", "Host Branch Id", 80, DevExpress.Utils.FormatType.Numeric, "", true, DevExpress.Utils.HorzAlignment.Far, DevExpress.Data.ColumnSortOrder.None, DevExpress.Utils.DefaultBoolean.Default)});
            this.lookUpEditDocNo.Properties.DataSource = this.xpDataViewDocumentInfo;
            this.lookUpEditDocNo.Properties.DisplayMember = "DocNo";
            this.lookUpEditDocNo.Properties.DropDownRows = 15;
            this.lookUpEditDocNo.Properties.NullText = "";
            this.lookUpEditDocNo.Properties.ValueMember = "DocumentId";
            this.lookUpEditDocNo.Size = new System.Drawing.Size(954, 26);
            this.lookUpEditDocNo.StyleController = this.layoutControlHeader;
            this.lookUpEditDocNo.TabIndex = 1;
            this.lookUpEditDocNo.ToolTip = "Double click to enter new series";
            this.lookUpEditDocNo.ProcessNewValue += new DevExpress.XtraEditors.Controls.ProcessNewValueEventHandler(this.lookUpEditDocNo_ProcessNewValue);
            this.lookUpEditDocNo.PropertiesChanged += new System.EventHandler(this.lookUpEditDocNo_PropertiesChanged);
            this.lookUpEditDocNo.EditValueChanged += new System.EventHandler(this.lookUpEditDocNo_EditValueChanged);
            this.lookUpEditDocNo.ParseEditValue += new DevExpress.XtraEditors.Controls.ConvertEditValueEventHandler(this.lookUpEditDocNo_ParseEditValue);
            this.lookUpEditDocNo.DoubleClick += new System.EventHandler(this.lookUpEditDocNo_DoubleClick);
            // 
            // xpDataViewDocumentInfo
            // 
            this.xpDataViewDocumentInfo.Properties.AddRange(new DevExpress.Xpo.DataViewProperty[] {
            new DevExpress.Xpo.DataViewProperty("DocCode", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("TransactionDate", typeof(System.DateTime)),
            new DevExpress.Xpo.DataViewProperty("DocNo", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("DocumentTitle", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("DocumentId", typeof(int)),
            new DevExpress.Xpo.DataViewProperty("PersonName", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("ReferenceDoc", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("ReferenceDoc2", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("Created", typeof(System.DateTime)),
            new DevExpress.Xpo.DataViewProperty("CompanyAddress2", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("MainDocNO", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("HostBranchId", typeof(int))});
            this.xpDataViewDocumentInfo.session = null;
            this.xpDataViewDocumentInfo.ViewName = "DocumentInfoView";
            this.xpDataViewDocumentInfo.WhereClause = "";
            // 
            // layoutControlItemIsForLiquidation
            // 
            this.layoutControlItemIsForLiquidation.Control = this.checkEditIsForLiquidation;
            this.layoutControlItemIsForLiquidation.CustomizationFormText = "IsForLiquidation";
            this.layoutControlItemIsForLiquidation.Location = new System.Drawing.Point(583, 280);
            this.layoutControlItemIsForLiquidation.Name = "layoutControlItemIsForLiquidation";
            this.layoutControlItemIsForLiquidation.Size = new System.Drawing.Size(812, 71);
            this.layoutControlItemIsForLiquidation.TextVisible = false;
            // 
            // layoutControlItemSourceFundAccountId
            // 
            this.layoutControlItemSourceFundAccountId.AppearanceItemCaption.Font = new System.Drawing.Font("Tahoma", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.layoutControlItemSourceFundAccountId.AppearanceItemCaption.Options.UseFont = true;
            this.layoutControlItemSourceFundAccountId.Control = this.lookUpEditSourceFundAccountId;
            this.layoutControlItemSourceFundAccountId.Location = new System.Drawing.Point(989, 0);
            this.layoutControlItemSourceFundAccountId.Name = "layoutControlItemSourceFundAccountId";
            this.layoutControlItemSourceFundAccountId.Size = new System.Drawing.Size(406, 40);
            this.layoutControlItemSourceFundAccountId.Text = "Source Fund";
            this.layoutControlItemSourceFundAccountId.TextSize = new System.Drawing.Size(179, 24);
            // 
            // layoutControlItemSupplier
            // 
            this.layoutControlItemSupplier.AppearanceItemCaption.Font = new System.Drawing.Font("Tahoma", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.layoutControlItemSupplier.AppearanceItemCaption.Options.UseFont = true;
            this.layoutControlItemSupplier.Control = this.lookUpEditProvider;
            this.layoutControlItemSupplier.CustomizationFormText = "Supplier";
            this.layoutControlItemSupplier.Location = new System.Drawing.Point(583, 80);
            this.layoutControlItemSupplier.Name = "layoutControlItemSupplier";
            this.layoutControlItemSupplier.Size = new System.Drawing.Size(812, 40);
            this.layoutControlItemSupplier.Text = "Supplier";
            this.layoutControlItemSupplier.TextSize = new System.Drawing.Size(179, 24);
            this.layoutControlItemSupplier.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Never;
            // 
            // layoutControlItemContact
            // 
            this.layoutControlItemContact.AppearanceItemCaption.Font = new System.Drawing.Font("Tahoma", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.layoutControlItemContact.AppearanceItemCaption.Options.UseFont = true;
            this.layoutControlItemContact.Control = this.lookUpEditContact;
            this.layoutControlItemContact.CustomizationFormText = "Contact";
            this.layoutControlItemContact.Location = new System.Drawing.Point(583, 120);
            this.layoutControlItemContact.Name = "layoutControlItemContact";
            this.layoutControlItemContact.Size = new System.Drawing.Size(812, 40);
            this.layoutControlItemContact.Text = "Contact";
            this.layoutControlItemContact.TextSize = new System.Drawing.Size(179, 24);
            this.layoutControlItemContact.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Never;
            // 
            // layoutControlItemPersonnel
            // 
            this.layoutControlItemPersonnel.AppearanceItemCaption.Font = new System.Drawing.Font("Tahoma", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.layoutControlItemPersonnel.AppearanceItemCaption.Options.UseFont = true;
            this.layoutControlItemPersonnel.Control = this.lookUpEditPersonnel;
            this.layoutControlItemPersonnel.CustomizationFormText = "Personnel";
            this.layoutControlItemPersonnel.Location = new System.Drawing.Point(583, 120);
            this.layoutControlItemPersonnel.Name = "layoutControlItemPersonnel";
            this.layoutControlItemPersonnel.Size = new System.Drawing.Size(812, 40);
            this.layoutControlItemPersonnel.Text = "Employee/Officer";
            this.layoutControlItemPersonnel.TextSize = new System.Drawing.Size(179, 24);
            this.layoutControlItemPersonnel.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Never;
            // 
            // layoutControlItemCustomer
            // 
            this.layoutControlItemCustomer.AppearanceItemCaption.Font = new System.Drawing.Font("Tahoma", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.layoutControlItemCustomer.AppearanceItemCaption.Options.UseFont = true;
            this.layoutControlItemCustomer.Control = this.lookUpEditCustomer;
            this.layoutControlItemCustomer.CustomizationFormText = "Customer";
            this.layoutControlItemCustomer.Location = new System.Drawing.Point(583, 80);
            this.layoutControlItemCustomer.Name = "layoutControlItemCustomer";
            this.layoutControlItemCustomer.Size = new System.Drawing.Size(335, 40);
            this.layoutControlItemCustomer.Text = "Customer";
            this.layoutControlItemCustomer.TextSize = new System.Drawing.Size(179, 24);
            this.layoutControlItemCustomer.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Never;
            // 
            // layoutControlItemName
            // 
            this.layoutControlItemName.AppearanceItemCaption.Font = new System.Drawing.Font("Tahoma", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.layoutControlItemName.AppearanceItemCaption.Options.UseFont = true;
            this.layoutControlItemName.Control = this.textEditName;
            this.layoutControlItemName.CustomizationFormText = "Name";
            this.layoutControlItemName.Location = new System.Drawing.Point(583, 80);
            this.layoutControlItemName.Name = "layoutControlItemName";
            this.layoutControlItemName.Size = new System.Drawing.Size(812, 40);
            this.layoutControlItemName.Text = "Name";
            this.layoutControlItemName.TextSize = new System.Drawing.Size(179, 24);
            this.layoutControlItemName.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Never;
            // 
            // layoutControlItemNameType
            // 
            this.layoutControlItemNameType.AppearanceItemCaption.Font = new System.Drawing.Font("Tahoma", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.layoutControlItemNameType.AppearanceItemCaption.Options.UseFont = true;
            this.layoutControlItemNameType.Control = this.radioGroupNameType;
            this.layoutControlItemNameType.CustomizationFormText = "Name Class";
            this.layoutControlItemNameType.ImageOptions.AllowGlyphSkinning = DevExpress.Utils.DefaultBoolean.True;
            this.layoutControlItemNameType.Location = new System.Drawing.Point(467, 40);
            this.layoutControlItemNameType.MinSize = new System.Drawing.Size(116, 95);
            this.layoutControlItemNameType.Name = "layoutControlItemNameType";
            this.layoutControlItemNameType.Size = new System.Drawing.Size(116, 311);
            this.layoutControlItemNameType.SizeConstraintsType = DevExpress.XtraLayout.SizeConstraintsType.Custom;
            this.layoutControlItemNameType.Text = "Name Class";
            this.layoutControlItemNameType.TextLocation = DevExpress.Utils.Locations.Top;
            this.layoutControlItemNameType.TextSize = new System.Drawing.Size(179, 24);
            // 
            // layoutControlItemCashReceiptDocument
            // 
            this.layoutControlItemCashReceiptDocument.Control = this.xctlCashReceiptDocument1;
            this.layoutControlItemCashReceiptDocument.CustomizationFormText = "CashReceiptDocument";
            this.layoutControlItemCashReceiptDocument.Location = new System.Drawing.Point(718, 90);
            this.layoutControlItemCashReceiptDocument.Name = "layoutControlItemCashReceiptDocument";
            this.layoutControlItemCashReceiptDocument.Size = new System.Drawing.Size(719, 61);
            this.layoutControlItemCashReceiptDocument.Text = "Cash Receipt Document";
            this.layoutControlItemCashReceiptDocument.TextSize = new System.Drawing.Size(114, 13);
            // 
            // layoutControlItemDocNo
            // 
            this.layoutControlItemDocNo.AppearanceItemCaption.Font = new System.Drawing.Font("Tahoma", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.layoutControlItemDocNo.AppearanceItemCaption.Options.UseFont = true;
            this.layoutControlItemDocNo.Control = this.lookUpEditDocNo;
            this.layoutControlItemDocNo.CustomizationFormText = "Voucher No.";
            this.layoutControlItemDocNo.Location = new System.Drawing.Point(0, 0);
            this.layoutControlItemDocNo.Name = "layoutControlItemDocNo";
            this.layoutControlItemDocNo.Size = new System.Drawing.Size(1074, 30);
            this.layoutControlItemDocNo.Text = "Voucher No.";
            this.layoutControlItemDocNo.TextSize = new System.Drawing.Size(111, 16);
            // 
            // layoutControlGroup1
            // 
            this.layoutControlGroup1.CustomizationFormText = "layoutControlGroup1";
            this.layoutControlGroup1.EnableIndentsWithoutBorders = DevExpress.Utils.DefaultBoolean.True;
            this.layoutControlGroup1.GroupBordersVisible = false;
            this.layoutControlGroup1.Items.AddRange(new DevExpress.XtraLayout.BaseLayoutItem[] {
            this.layoutControlItemEntityType,
            this.layoutControlItemCurrentDocNo,
            this.layoutControlItemTransactionDate,
            this.layoutControlItemParticulars,
            this.layoutControlItemDocReference,
            this.layoutControlItemPreparedBy});
            this.layoutControlGroup1.Name = "Root";
            this.layoutControlGroup1.OptionsItemText.TextToControlDistance = 5;
            this.layoutControlGroup1.Padding = new DevExpress.XtraLayout.Utils.Padding(2, 2, 2, 2);
            this.layoutControlGroup1.Size = new System.Drawing.Size(1441, 134);
            this.layoutControlGroup1.TextVisible = false;
            // 
            // layoutControlItemDocReference
            // 
            this.layoutControlItemDocReference.AppearanceItemCaption.Font = new System.Drawing.Font("Tahoma", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.layoutControlItemDocReference.AppearanceItemCaption.Options.UseFont = true;
            this.layoutControlItemDocReference.Control = this.textEditDocReference;
            this.layoutControlItemDocReference.CustomizationFormText = "Reference Doc:";
            this.layoutControlItemDocReference.Location = new System.Drawing.Point(538, 0);
            this.layoutControlItemDocReference.Name = "layoutControlItemDocReference";
            this.layoutControlItemDocReference.Size = new System.Drawing.Size(540, 30);
            this.layoutControlItemDocReference.Text = "Reference Doc:";
            this.layoutControlItemDocReference.TextSize = new System.Drawing.Size(111, 16);
            // 
            // layoutControlItemParticulars
            // 
            this.layoutControlItemParticulars.AppearanceItemCaption.Font = new System.Drawing.Font("Tahoma", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.layoutControlItemParticulars.AppearanceItemCaption.Options.UseFont = true;
            this.layoutControlItemParticulars.Control = this.textEditParticulars;
            this.layoutControlItemParticulars.CustomizationFormText = "Particulars";
            this.layoutControlItemParticulars.Location = new System.Drawing.Point(0, 100);
            this.layoutControlItemParticulars.Name = "layoutControlItemParticulars";
            this.layoutControlItemParticulars.Size = new System.Drawing.Size(1437, 30);
            this.layoutControlItemParticulars.Text = "Particulars";
            this.layoutControlItemParticulars.TextSize = new System.Drawing.Size(111, 16);
            // 
            // layoutControlItemPreparedBy
            // 
            this.layoutControlItemPreparedBy.AppearanceItemCaption.Font = new System.Drawing.Font("Tahoma", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.layoutControlItemPreparedBy.AppearanceItemCaption.Options.UseFont = true;
            this.layoutControlItemPreparedBy.Control = this.lookUpEditPreparedBy;
            this.layoutControlItemPreparedBy.Location = new System.Drawing.Point(1073, 30);
            this.layoutControlItemPreparedBy.Name = "layoutControlItemPreparedBy";
            this.layoutControlItemPreparedBy.Size = new System.Drawing.Size(364, 70);
            this.layoutControlItemPreparedBy.Text = "Prepared By";
            this.layoutControlItemPreparedBy.TextSize = new System.Drawing.Size(111, 16);
            // 
            // layoutControlItemCostCenter
            // 
            this.layoutControlItemCostCenter.AppearanceItemCaption.Font = new System.Drawing.Font("Tahoma", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.layoutControlItemCostCenter.AppearanceItemCaption.Options.UseFont = true;
            this.layoutControlItemCostCenter.Control = this.lookUpEditCostCenter;
            this.layoutControlItemCostCenter.CustomizationFormText = "Cost Center";
            this.layoutControlItemCostCenter.Location = new System.Drawing.Point(537, 100);
            this.layoutControlItemCostCenter.Name = "layoutControlItemCostCenter";
            this.layoutControlItemCostCenter.Size = new System.Drawing.Size(537, 30);
            this.layoutControlItemCostCenter.Text = "Cost Center";
            this.layoutControlItemCostCenter.TextSize = new System.Drawing.Size(131, 16);
            // 
            // layoutControlItemEntityType
            // 
            this.layoutControlItemEntityType.Control = this.xctlEntityType1;
            this.layoutControlItemEntityType.CustomizationFormText = "EntityType";
            this.layoutControlItemEntityType.Location = new System.Drawing.Point(0, 30);
            this.layoutControlItemEntityType.Name = "layoutControlItemEntityType";
            this.layoutControlItemEntityType.Size = new System.Drawing.Size(1073, 70);
            this.layoutControlItemEntityType.Text = "Entity Type";
            this.layoutControlItemEntityType.TextVisible = false;
            // 
            // layoutControlItemBranch
            // 
            this.layoutControlItemBranch.AppearanceItemCaption.Font = new System.Drawing.Font("Tahoma", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.layoutControlItemBranch.AppearanceItemCaption.Options.UseFont = true;
            this.layoutControlItemBranch.Control = this.lookUpEditBranch;
            this.layoutControlItemBranch.Location = new System.Drawing.Point(0, 0);
            this.layoutControlItemBranch.Name = "layoutControlItemBranch";
            this.layoutControlItemBranch.Size = new System.Drawing.Size(710, 30);
            this.layoutControlItemBranch.Text = "Branch";
            this.layoutControlItemBranch.TextSize = new System.Drawing.Size(131, 16);
            // 
            // layoutControlItemCurrentDocNo
            // 
            this.layoutControlItemCurrentDocNo.AppearanceItemCaption.Font = new System.Drawing.Font("Tahoma", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.layoutControlItemCurrentDocNo.AppearanceItemCaption.Options.UseFont = true;
            this.layoutControlItemCurrentDocNo.Control = this.textEditDocNo;
            this.layoutControlItemCurrentDocNo.Location = new System.Drawing.Point(0, 0);
            this.layoutControlItemCurrentDocNo.Name = "layoutControlItemCurrentDocNo";
            this.layoutControlItemCurrentDocNo.Size = new System.Drawing.Size(538, 30);
            this.layoutControlItemCurrentDocNo.Text = "Doc No";
            this.layoutControlItemCurrentDocNo.TextSize = new System.Drawing.Size(111, 16);
            this.layoutControlItemCurrentDocNo.DoubleClick += new System.EventHandler(this.layoutControlItemCurrentDocNo_DoubleClick);
            // 
            // layoutControlItemTransactionDate
            // 
            this.layoutControlItemTransactionDate.AppearanceItemCaption.Font = new System.Drawing.Font("Tahoma", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.layoutControlItemTransactionDate.AppearanceItemCaption.Options.UseFont = true;
            this.layoutControlItemTransactionDate.Control = this.dateEditTransactionDate;
            this.layoutControlItemTransactionDate.CustomizationFormText = "Transaction Date";
            this.layoutControlItemTransactionDate.Location = new System.Drawing.Point(1078, 0);
            this.layoutControlItemTransactionDate.Name = "layoutControlItemTransactionDate";
            this.layoutControlItemTransactionDate.Size = new System.Drawing.Size(359, 30);
            this.layoutControlItemTransactionDate.Text = "Transaction Date";
            this.layoutControlItemTransactionDate.TextSize = new System.Drawing.Size(111, 16);
            // 
            // fillByBranchIdToolStrip
            // 
            this.fillByBranchIdToolStrip.ImageScalingSize = new System.Drawing.Size(24, 24);
            this.fillByBranchIdToolStrip.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.branchIdToolStripLabel,
            this.branchIdToolStripTextBox,
            this.fillByBranchIdToolStripButton});
            this.fillByBranchIdToolStrip.Location = new System.Drawing.Point(0, 0);
            this.fillByBranchIdToolStrip.Name = "fillByBranchIdToolStrip";
            this.fillByBranchIdToolStrip.Size = new System.Drawing.Size(963, 25);
            this.fillByBranchIdToolStrip.TabIndex = 1;
            this.fillByBranchIdToolStrip.Text = "fillByBranchIdToolStrip";
            this.fillByBranchIdToolStrip.Visible = false;
            // 
            // branchIdToolStripLabel
            // 
            this.branchIdToolStripLabel.Name = "branchIdToolStripLabel";
            this.branchIdToolStripLabel.Size = new System.Drawing.Size(57, 22);
            this.branchIdToolStripLabel.Text = "branchId:";
            // 
            // branchIdToolStripTextBox
            // 
            this.branchIdToolStripTextBox.Name = "branchIdToolStripTextBox";
            this.branchIdToolStripTextBox.Size = new System.Drawing.Size(100, 25);
            // 
            // fillByBranchIdToolStripButton
            // 
            this.fillByBranchIdToolStripButton.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.fillByBranchIdToolStripButton.Name = "fillByBranchIdToolStripButton";
            this.fillByBranchIdToolStripButton.Size = new System.Drawing.Size(86, 22);
            this.fillByBranchIdToolStripButton.Text = "FillByBranchId";
            this.fillByBranchIdToolStripButton.Click += new System.EventHandler(this.fillByBranchIdToolStripButton_Click);
            // 
            // xpDataViewChartOfAccount1
            // 
            this.xpDataViewChartOfAccount1.Properties.AddRange(new DevExpress.Xpo.DataViewProperty[] {
            new DevExpress.Xpo.DataViewProperty("AccountName", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("AccountId", typeof(int)),
            new DevExpress.Xpo.DataViewProperty("AccountClassName", typeof(string))});
            this.xpDataViewChartOfAccount1.session = null;
            this.xpDataViewChartOfAccount1.WhereClause = null;
            // 
            // xpViewDivision
            // 
            this.xpViewDivision.ObjectType = typeof(Enterprise.Types.GeneratedTypes.XPO.Division);
            this.xpViewDivision.Properties.AddRange(new DevExpress.Xpo.ViewProperty[] {
            new DevExpress.Xpo.ViewProperty("DivisionId", DevExpress.Xpo.SortDirection.None, "[DivisionId]", false, true),
            new DevExpress.Xpo.ViewProperty("DivisionName", DevExpress.Xpo.SortDirection.None, "[DivisionName]", false, true),
            new DevExpress.Xpo.ViewProperty("DivisionCode", DevExpress.Xpo.SortDirection.None, "[DivisionCode]", false, true)});
            // 
            // enterpriseDataset
            // 
            this.enterpriseDataset.DataSetName = "EnterpriseDataset";
            this.enterpriseDataset.EnforceConstraints = false;
            this.enterpriseDataset.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // documentInfoViewTableAdapter
            // 
            this.documentInfoViewTableAdapter.ClearBeforeFill = true;
            // 
            // documentInfoViewBindingSource
            // 
            this.documentInfoViewBindingSource.DataMember = "DocumentInfoView";
            this.documentInfoViewBindingSource.DataSource = this.enterpriseDataset;
            // 
            // layoutControlItemControlHeader
            // 
            this.layoutControlItemControlHeader.Control = this.layoutControlHeader;
            this.layoutControlItemControlHeader.CustomizationFormText = "ControlHeader";
            this.layoutControlItemControlHeader.Location = new System.Drawing.Point(0, 0);
            this.layoutControlItemControlHeader.Name = "layoutControlItemControlHeader";
            this.layoutControlItemControlHeader.Size = new System.Drawing.Size(1445, 138);
            this.layoutControlItemControlHeader.TextVisible = false;
            // 
            // xctlVoucherHeader2
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.fillByBranchIdToolStrip);
            this.Margin = new System.Windows.Forms.Padding(4);
            this.Name = "xctlVoucherHeader2";
            this.Size = new System.Drawing.Size(1465, 158);
            this.Load += new System.EventHandler(this.xctlVoucherHeader_Load);
            this.DoubleClick += new System.EventHandler(this.xctlVoucherHeader_DoubleClick);
            this.Controls.SetChildIndex(this.fillByBranchIdToolStrip, 0);
            this.Controls.SetChildIndex(this.layoutControl, 0);
            ((System.ComponentModel.ISupportInitialize)(this.Root)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControl)).EndInit();
            this.layoutControl.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlHeader)).EndInit();
            this.layoutControlHeader.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.textEditDocNo.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lookUpEditPreparedBy.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.xpDataViewPersonnel1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.checkEditIsForLiquidation.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lookUpEditBranch.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.xpDataViewBranch1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.textEditName.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.textEditDocReference.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.textEditParticulars.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.radioGroupNameType.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dateEditTransactionDate.Properties.CalendarTimeProperties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dateEditTransactionDate.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lookUpEditProvider.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.xpDataViewProviders1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.searchLookUpEditProviderView)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lookUpEditCustomer.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.xpDataViewCustomer1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridViewCustomer)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lookUpEditPersonnel.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridViewPersonnel)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lookUpEditContact.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.xpDataViewContact1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridViewContact)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lookUpEditSourceFundAccountId.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.xpDataViewSourceFund)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.searchLookUpEdit1View)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lookUpEditCostCenter.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.xpDataViewCostCenter)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.mcSearchLookUpEditCostCenterView)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lookUpEditDocNo.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.xpDataViewDocumentInfo)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItemIsForLiquidation)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItemSourceFundAccountId)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItemSupplier)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItemContact)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItemPersonnel)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItemCustomer)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItemName)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItemNameType)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItemCashReceiptDocument)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItemDocNo)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlGroup1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItemDocReference)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItemParticulars)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItemPreparedBy)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItemCostCenter)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItemEntityType)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItemBranch)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItemCurrentDocNo)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItemTransactionDate)).EndInit();
            this.fillByBranchIdToolStrip.ResumeLayout(false);
            this.fillByBranchIdToolStrip.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.xpDataViewChartOfAccount1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.xpViewDivision)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.costCenterBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.enterpriseDataset)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.documentInfoViewBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItemControlHeader)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        private void layoutControlItemCurrentDocNo_DoubleClick(object sender, EventArgs e)
        {
            this.textEditDocNo.Properties.ReadOnly = false; // DevExpress.XtraEditors.Controls.TextEditStyles.Standard;
            this.textEditDocNo.ToolTip = "Please enter new series (digit only)";

        }

        private void textEditDocNo_EditValueChanged(object sender, EventArgs e)
        {

        }

        private void textEditDocNo_DoubleClick(object sender, EventArgs e)
        {
            this.textEditDocNo.Properties.ReadOnly = false; // DevExpress.XtraEditors.Controls.TextEditStyles.Standard;
            this.textEditDocNo.ToolTip = "Please enter new series (digit only)";
        }

        private void textEditDocNo_MouseLeave(object sender, EventArgs e)
        {
            TextEdit txt = sender as TextEdit;
            if (txt.EditValue != null)
                if (txt.EditValue.ToString().Length != 0)
                    if (char.IsDigit(txt.EditValue.ToString(), 0))
                        if (currentSeries != Convert.ToInt32(txt.EditValue))
                        {
                            currentSeries = Convert.ToInt32(txt.EditValue);
                            DocumentType docType = new DocumentType();
                            string nextDocNo = docType.GetNextDocNo(this.DocCode, currentSeries);
                            this.textEditDocNo.Text = nextDocNo;
                            this.textEditDocNo.ToolTip = "Double-Click to change series";
                            this.lookUpEditDocNo.Text = nextDocNo;
                            // e.Handled = true;
                            docType = null;
                            //  e.DisplayValue = nextDocNo;
                        }
        }

        private void lookUpEditCostCenter_AddNewValue(object sender, DevExpress.XtraEditors.Controls.AddNewValueEventArgs e)
        {
            Dialogs.xdlgCostCenter xdlg = new Dialogs.xdlgCostCenter();
            if (!string.IsNullOrEmpty(SelectedHostBranchIds))
                xdlg.xctlCostCenter1.SelectedHostBranchIds = this.SelectedHostBranchIds;
            xdlg.ShowDialog();
            if (xdlg.DialogResult == DialogResult.OK)
            {
                e.NewValue = xdlg.xctlCostCenter1.SelectedCostCenter.CostCenterId;
                e.Cancel = false;
                this.LoadCostCenter();
            }

        }
    }
}


