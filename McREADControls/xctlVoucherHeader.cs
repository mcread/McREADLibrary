using System;
using Enterprise.Types.GeneratedTypes.XPO;
using Enterprise.Types.Generated.XPO.Coop;
using DevExpress.XtraEditors;
using DevExpress.Xpo ;
using System.Xml;
using System.Drawing;
using System.Windows.Forms;
using System.Text;
using DevExpress.Utils.Menu;
using DevExpress.XtraGrid.Views.Grid;
using Enterprise.Controls.Helpers;
using McREAD.Utilities;
using Enterprise.Controls.DerivedClasses;
using Enterprise.Controls.EnterpriseDatasetTableAdapters;

namespace Enterprise.Controls
{
    public partial class xctlVoucherHeader : Enterprise.Controls.DerivedClasses.McControl
    {

        Customer customer;
        Personnel loggedPersonnel;
        Contact contact;
        Personnel personnel;
        Branch branch;
        Member member;
        Provider provider;
        SubsidiaryAccount subsidiaryAccount;

        private ContactInfo customerAddress;

        public xctlVoucherHeader()
        {
            InitializeComponent();
           // this.layoutControl00.SetLayoutControlDefaultOptions();
           if (!this.IsInDesignMode())
            hostBranchId = Convert.ToInt32(Enterprise.Controls.Globals.DefaultBranch.BranchId);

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
  public SubsidiaryAccount SubsidiaryAccount
        {
            get { return subsidiaryAccount; }
            set
            {
                subsidiaryAccount = value;
            }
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

        public void MakeCaptionsSmaller()
        {
            this.SetFontSmaller();
        }

        public void MakeCaptionsBigger()
        {
            this.SetFontBigger();
        }

        public void SetCaptionFont()
        {
            this.SetLayoutControlFont();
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
                    if (Convert.ToInt32(lookUpEditCustomer.EditValue) == Convert.ToInt32(value))
                    { }
                    else
                        lookUpEditCustomer.EditValue = value;

            }
        }
    public int? ClientId
        {
            get { return _ClientId; }
            set
            {
                _ClientId = value;
                if (Convert.ToInt32(value) != 0)
                    if (Convert.ToInt32(lookUpEditClient.EditValue) == Convert.ToInt32(value))
                    { }
                    else
                        lookUpEditClient.EditValue = value;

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

    public int? MemberId
        {
            get { return _MemberId; }
            set
            {
                _MemberId = value;
                if (lookUpEditMember.EditValue != null)
                    if (lookUpEditMember.EditValue.ToString() == "")
                    { }
                    else
                    if (Convert.ToInt32(lookUpEditMember.EditValue) != Convert.ToInt32(value))
                        lookUpEditMember.EditValue = value;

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
        private int? _ProviderId;
        private int? _PersonnelId;
        private int? _ContactId;
        private int? _CustomerId;
        private int? _MemberId;

        private CompanyAccountingSetup _CompanyAccountingSetup;
        private string _DocReference;
        private int? _BranchId;
        private int? _CostCenterId;
        private bool _IsAccountInitialization = false;
        private int? _ClientId;


        //public int? MemberId
        //{
        //    get { return _ClientId; }
        //    set
        //    {
        //        _ClientId = value;
        //    }
        //}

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
            this.lookUpEditMember.Enabled = false;

            if (this.radioGroupNameType.EditValue.ToString() == "Contact")
            {
                this.lookUpEditContact.Enabled = true;
                this.CustomerId = null;
                this.PersonnelId = null;
                this.ProviderId = null;
                this.MemberId = null;

            }

            if (this.radioGroupNameType.EditValue.ToString() == "Customer")
            {
                this.lookUpEditCustomer.Enabled = true;
                this.ContactId = null;
                this.PersonnelId = null;
                this.ProviderId = null;
                this.MemberId = null;
            }
            if (this.radioGroupNameType.EditValue.ToString() == "Personnel")
            {
                this.lookUpEditPersonnel.Enabled = true;
                this.ContactId = null;
                this.CustomerId = null;
                this.ProviderId = null;
                this.MemberId = null;
            }
            if (this.radioGroupNameType.EditValue.ToString() == "Supplier")
            {
                this.lookUpEditProvider.Enabled = true;
                this.ContactId = null;
                this.PersonnelId = null;
                this.CustomerId = null;
                this.MemberId = null;
            }
            if (this.radioGroupNameType.EditValue.ToString() == "Member")
            {
                this.lookUpEditMember.Enabled = true;
                this.ContactId = null;
                this.PersonnelId = null;
                this.CustomerId = null;
                this.ProviderId = null;
            }
        }

       // private Personnel loggedPersonnel; //=new Personnel();
        public int? hostBranchId
        {
            get;
            set;
        }
        private void xctlVoucherHeader_Load(object sender, EventArgs e)
        {
            if (!this.IsInDesignMode())
            {

                this.documentInfoViewTableAdapter.Connection = Enterprise.Controls.Globals.DefaultSqlConnection;
              
                this.xpDataViewBranch1.LoadData();
                loggedPersonnel = Enterprise.Controls.Globals.LoggedPersonnel;
             //  if (loggedPersonnel != null)
                    hostBranchId = Convert.ToInt32(Enterprise.Controls.Globals.DefaultBranch.BranchId);
                //docType = new DocumentType();
                if (Enterprise.Controls.Globals.LoggedPersonnel.AccountIsRoaming)
                {
                    this.xpDataViewCostCenter1.WhereClause = "IsActive=1";
                }
                else
                {
                    this.xpDataViewCostCenter1.WhereClause = "IsActive=1 AND BranchId=" + hostBranchId;
                }
                this.xpDataViewCostCenter1.LoadData();
                //if (xpDataViewCostCenter1.Count == 0)
                //{
                //    this.layoutControlItemCostCenter.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Always;
                //   // this.lookUpEditCostCenter.Visible = false;
                //}
                //else
                //{
                //    this.layoutControlItemCostCenter.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Always;
                //    //if (this.xpDataViewCostCenter1.Count == 1)
                //    //{
                //    //    CostCenterId = Convert.ToInt32(this.xpDataViewCostCenter1[0]["CostCenterId"]);
                //    //    this.lookUpEditCostCenter.EditValue = CostCenterId;
                //    //}

                //}
                //    this.xpDataViewProviders1.LoadData();
                //    this.xpDataViewBranch1.LoadData();

                this.lookUpEditBranch.EditValue = hostBranchId;
                this.lookUpEditClient.Properties.DataSource = Globals.CustomerLookUp;
                //this.providerTableAdapter.Fill(this.enterpriseDataset.Provider);
                //this.customerTableAdapter.FillByBranchId(this.enterpriseDataset.Customer, branchId);
                //this.personnelViewTableAdapter.Fill(this.enterpriseDataset.PersonnelView);
                //this.contactViewTableAdapter.Fill(this.enterpriseDataset.ContactView);
                //docType.DocCode = this.DocCode;
                // this.dateEditTransactionDate.EditValue = DateTime.Now;
                DocumentType docTyp = new DocumentType();
                this.lookUpEditDocNo.Properties.NullText = docTyp.GetNextDocNo(this.DocCode);
                if (this.DocCode != null)
                    this.documentInfoViewTableAdapter.FillByDocCode(this.enterpriseDataset.DocumentInfoView, this.DocCode);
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
            this.documentInfoViewTableAdapter.Fill(this.enterpriseDataset.DocumentInfoView);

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
            doctype.DocCode = this.DocCode;
            BranchDocumentCounter branchDocCounter = new BranchDocumentCounter();

            BranchDocumentCounter branchDoctype = branchDocCounter.GetByDocCodeAndBranchId(this.DocCode, Enterprise.Controls.Globals.DefaultBranch.BranchId);

            this.docType.DocCode = this.DocCode;

            if (hostBranchId == 0 || hostBranchId == null)
                hostBranchId = Globals.DefaultBranch.BranchId;

            string assignedDocNo = branchDocCounter.GetNextDocNo(this.DocCode, Convert.ToInt32(hostBranchId));

            string nextDocNo = docType.GetNextDocNo(ref doctype);
            this.lookUpEditDocNo.Properties.NullText = assignedDocNo;
            this.layoutControlItemDocNo.Text = this.DocCode + " No:";
            this.dateEditTransactionDate.EditValue = DateTime.Now;
            this.textEditDocReference.EditValue = branchDoctype.GetNextDocReference();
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

                    RaiseOnProviderSelectedEvent();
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

        public int? SubsidiaryAccountId { get; set; }

        public VoucherHeader Save(string actionTaken, bool isValidated, int? transactionId = null, Session session = null, string forcedDocNo = null, string ReferenceDoc1 = null, string referenceDoc2 = null)
        {
            if (session == null)
                session = new Session();


            DocumentLog docLog = new DocumentLog(session);
            TransactionLog transLog = new TransactionLog(session);
            Personnel pers = Enterprise.Controls.Globals.LoggedPersonnel;

            // if (branchId == null || branchId == 0)
            //     branchId = Globals.DefaultBranch.BranchId;

            if (this.textEditDocReference.EditValue != null)
                this.DocumentId = docLog.GetNextDocNo(this.DocCode, Convert.ToInt32(Globals.LoggedPersonnel.PersonnelId), this.TransactionDate, branchId: Convert.ToInt32(hostBranchId) == 0 || hostBranchId == null ? Convert.ToInt32(Enterprise.Controls.Globals.DefaultBranch.BranchId) : Convert.ToInt32(hostBranchId), session, currentSeries, this.textEditDocReference.EditValue.ToString(), ForcedDocNo: forcedDocNo);
            else
            {
                int currentSeries = 0;
                if (forcedDocNo != null)
                    currentSeries = Convert.ToInt32(forcedDocNo.GetNumberPart());
                this.DocumentId = docLog.GetNextDocNo(this.DocCode, Convert.ToInt32(Globals.LoggedPersonnel.PersonnelId), this.TransactionDate, branchId: Convert.ToInt32(hostBranchId) == 0 || hostBranchId == null ? Convert.ToInt32(Enterprise.Controls.Globals.DefaultBranch.BranchId) : Convert.ToInt32(hostBranchId), session, currentSeries: currentSeries, ForcedDocNo: forcedDocNo, lastDocReference: ReferenceDoc1, DocReference2: referenceDoc2);
            }
            if (transactionId == null || transactionId == 0)
            {
                transLog.GetTransactionLogId(Convert.ToInt32(Globals.LoggedPersonnel.PersonnelId), this.TransactionDate, Convert.ToString(docLog.DocNo) + "  " + Convert.ToString(this.TotalAmount), actionTaken, hostBranch: hostBranchId == Globals.DefaultBranch.BranchId ? Globals.DefaultBranch : Branch.GetByBranchId((int)hostBranchId), MACAddress: Enterprise.Controls.Globals.System_MAC_Address, documentId: this.DocumentId);
                this.TransactionId = transLog.TransactionId;
            }
            else
                this.TransactionId = transactionId;

            this.VoucherHeader = new VoucherHeader(session);

            if (this.VoucherId > 0)
                this.VoucherHeader = VoucherHeader.Load(Convert.ToInt32(this.VoucherId));

            this.VoucherHeader.TransactionDate = this.TransactionDate;
            VoucherHeader.DatePrepared = DateTime.Now;
            VoucherHeader.DocumentId = Convert.ToInt32(this.DocumentId);

            if (this.CustomerId > 0)
            {
                VoucherHeader.CustomerId = this.CustomerId;
                if (this.VoucherHeaderName == "")
                {
                    Customer custo = new Customer(session);
                    custo = custo.Load(Convert.ToInt32(this.CustomerId));
                    this.VoucherHeaderName = custo.CustomerName;
                }
            }
            if (this.ContactId > 0)
            {
                VoucherHeader.ContactId = this.ContactId;
                if (this.VoucherHeaderName == "")
                {
                    Contact contact = new Contact(session);
                    contact = contact.Load(Convert.ToInt32(this.ContactId));
                    this.VoucherHeaderName = contact.ContactName;
                }
            }
            if (this.BranchId > 0)
            {
                VoucherHeader.BranchId = this.BranchId;
                if (this.VoucherHeaderName == "")
                {
                    Branch branch = new Branch(session);
                    branch = Branch.GetByBranchId(Convert.ToInt32(this.BranchId));
                    this.VoucherHeaderName = branch.BranchName;
                }
            }
            if (this.ProviderId > 0)
            {
                VoucherHeader.ProviderId = this.ProviderId;
                if (this.VoucherHeaderName == "")
                {
                    Provider provider = new Provider(session);
                    provider = provider.Load(Convert.ToInt32(this.ProviderId));
                    this.VoucherHeaderName = provider.ProviderName;
                }
            }
            if (this.MemberId > 0)
            {
                VoucherHeader.MemberId = this.MemberId;
                if (this.VoucherHeaderName == "")
                {
                    Client client = new Client(session);
                    client = client.Load(Convert.ToInt32(this.MemberId));
                    this.VoucherHeaderName = client.ClientName;
                }
            }
            if (this.PersonnelId > 0)
            {
                VoucherHeader.PersonnelId = this.PersonnelId;
                if (this.VoucherHeaderName == "")
                {
                    Personnel personnel = new Personnel(session);
                    personnel = personnel.Load(Convert.ToInt32(this.PersonnelId));
                    this.VoucherHeaderName = personnel.PersonName;
                }
            }

            if (this.SubsidiaryAccountId > 0)
            {
                VoucherHeader.SubsidiaryAccountId = this.SubsidiaryAccountId;
                if (this.VoucherHeaderName == "")
                {
                    SubsidiaryAccount subSidiaryAccount = SubsidiaryAccount.GetBySubsidiaryAccountId(Convert.ToInt32(this.SubsidiaryAccountId), session: session);
                    // personnel = personnel.Load(Convert.ToInt32(this.SubsidiaryAccountId));
                    this.VoucherHeaderName = subSidiaryAccount.AccountName;
                }
            }

            if (this.Particulars != null)
                if (this.Particulars.Length > 0)
                    VoucherHeader.Particulars = this.Particulars.Substring(0, Math.Min(this.Particulars.Length, Globals.VoucherHeaderParticularsLength) );

            VoucherHeader.Name = this.VoucherHeaderName;
            VoucherHeader.PreparedBy = Enterprise.Controls.Globals.LoggedPersonnel.Username;
            VoucherHeader.VoucherNumber = docLog.DocNo;
            VoucherHeader.TransactionId = Convert.ToInt32(this.TransactionId);
            VoucherHeader.IsValidated = isValidated;

            // if (isValidated)
            //   VoucherHeader.IsApproved = true;
            VoucherHeader.IsCancelled = false;
            if (this.CostCenterId != null)
                if (Convert.ToInt32(this.CostCenterId) > 0)
                    VoucherHeader.CostCenterId = Convert.ToInt32(this.CostCenterId);

            int docReferenceLength = (int)McREAD.Utilities.Database.CFunctions.GetMaxColumnLength("VoucherHeader", "DocReference", sqlConn: Enterprise.Controls.Globals.DefaultSqlConnection) / 2;
            if (this.DocReference != null)
                VoucherHeader.DocReference = this.DocReference.Substring(0, Math.Min(this.DocReference.Length, docReferenceLength) - 1);
            VoucherHeader.TotalAmount = Convert.ToDecimal(this.TotalAmount);
            VoucherHeader.HostBranchId = hostBranchId;
            VoucherHeader.StatusId = Convert.ToByte(Enterprise.Types.Enum.DocumentStatusActionTaken.Pending);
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

        public VoucherHeader Save(VoucherHeader VoucherHeader, string actionTaken, bool isValidated = false, int? transactionId = null, Session session = null, string forcedDocNo = null, string ReferenceDoc1 = null, string referenceDoc2 = null)
        {
            if (session == null)
                session = new Session();

            DocumentLog docLog = new DocumentLog(session);
            docLog = docLog.Load(Convert.ToInt32(this.VoucherHeader.DocumentId));
            docLog.CreatedBy = Enterprise.Controls.Globals.LoggedPersonnel.PersonnelId;
            docLog.HostBranchId = hostBranchId;
            docLog.ReferenceDoc = ReferenceDoc1;
            docLog.ReferenceDoc2 = referenceDoc2;
            docLog.Save();
            TransactionLog transLog = new TransactionLog(session);
            Personnel pers = this.Tag as Personnel;
            // this.DocumentId = docLog.GetNextDocNo(this.DocCode, Convert.ToInt32(pers.PersonnelId), this.TransactionDate);
            if (transactionId == null)
            {
                transLog.GetTransactionLogId(Convert.ToInt32(Enterprise.Controls.Globals.LoggedPersonnel.PersonnelId), this.TransactionDate, Convert.ToString(docLog.DocNo) + "  " + Convert.ToString(this.TotalAmount), actionTaken, hostBranch: Enterprise.Controls.Globals.DefaultBranch, MACAddress: Enterprise.Controls.Globals.System_MAC_Address, documentId: docLog.DocumentId);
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

            if (this.BranchId > 0)
            {
                VoucherHeader.BranchId = this.BranchId;
                if (this.VoucherHeaderName == "")
                {
                    Branch branch = new Branch(session);
                    branch = Branch.GetByBranchId(Convert.ToInt32(this.BranchId));
                    this.VoucherHeaderName = branch.BranchName;
                }
            }

            if (this.CustomerId > 0)
            {
                VoucherHeader.CustomerId = this.CustomerId;
                if (this.VoucherHeaderName == "")
                {
                    Customer custo = new Customer(session);
                    custo = custo.Load(Convert.ToInt32(this.CustomerId));
                    this.VoucherHeaderName = custo.CustomerName;
                }
            }
            if (this.ContactId > 0)
            {
                VoucherHeader.ContactId = this.ContactId;
                if (this.VoucherHeaderName == "")
                {
                    Contact contact = new Contact(session);
                    contact = contact.Load(Convert.ToInt32(this.ContactId));
                    this.VoucherHeaderName = contact.ContactName;
                }
            }
            if (this.ProviderId > 0)
            {
                VoucherHeader.ProviderId = this.ProviderId;
                if (this.VoucherHeaderName == "")
                {
                    Provider provider = new Provider(session);
                    provider = provider.Load(Convert.ToInt32(this.ProviderId));
                    this.VoucherHeaderName = provider.ProviderName;
                }
            }
            if (this.MemberId > 0)
            {
                VoucherHeader.MemberId = this.MemberId;
                if (this.VoucherHeaderName == "")
                {
                    Client client = new Client(session);
                    client = client.Load(Convert.ToInt32(this.MemberId));
                    this.VoucherHeaderName = client.ClientName;
                }
            }
            if (this.PersonnelId > 0)
            {
                VoucherHeader.PersonnelId = this.PersonnelId;
                if (this.VoucherHeaderName == "")
                {
                    Personnel personnel = new Personnel(session);
                    personnel = personnel.Load(Convert.ToInt32(this.PersonnelId));
                    this.VoucherHeaderName = personnel.PersonName;
                }
            }
            if (this.SubsidiaryAccountId > 0)
            {
                VoucherHeader.SubsidiaryAccountId = this.SubsidiaryAccountId;
                if (this.VoucherHeaderName == "")
                {
                    SubsidiaryAccount subSidiaryAccount = SubsidiaryAccount.GetBySubsidiaryAccountId(Convert.ToInt32(this.SubsidiaryAccountId), session: session);
                    // personnel = personnel.Load(Convert.ToInt32(this.SubsidiaryAccountId));
                    this.VoucherHeaderName = subSidiaryAccount.AccountName;
                }
            }

            if (this.Particulars != null)
                VoucherHeader.Particulars = this.Particulars;

            VoucherHeader.Name = this.VoucherHeaderName;
            VoucherHeader.PreparedBy = Enterprise.Controls.Globals.LoggedPersonnel.Username;
            VoucherHeader.VoucherNumber = docLog.DocNo;
            VoucherHeader.TransactionId = Convert.ToInt32(this.TransactionId);
            VoucherHeader.IsValidated = isValidated;
            VoucherHeader.IsCancelled = false;
            if (this.CostCenterId != null)
                VoucherHeader.CostCenterId = Convert.ToInt32(this.CostCenterId);
            VoucherHeader.DocReference = this.DocReference;
            VoucherHeader.TotalAmount = Convert.ToDecimal(this.TotalAmount);

            VoucherHeader.HostBranchId = hostBranchId;

            if (this.CostCenterId != null)
            {
                if (Convert.ToInt32(this.CostCenterId) > 0)
                    VoucherHeader.CostCenterId = Convert.ToInt32(this.CostCenterId);
                else
                {
                    VoucherHeader.CostCenterId = null;
                }

            }
            else 
            {
                VoucherHeader.CostCenterId = null;
            }           
            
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

        //public void DisplayVoucherHeader()
        //{
        //    if (this.VoucherHeader != null)
        //    {
        //        this.ContactId = null;
        //        this.PersonnelId = null;
        //        this.ProviderId = null;
        //        this.BranchId = null;
        //        this.CustomerId = null;
        //        this.MemberId = null;

        //        this.TransactionDate = this.VoucherHeader.TransactionDate;
        //        //voucherHeader.DatePrepared = DateTime.Now;
        //        this.DocumentId = this.VoucherHeader.DocumentId;
        //        this.VoucherHeaderName = VoucherHeader.Name;
        //        this.lookUpEditDocNo.EditValue = this.DocumentId;
        //        this.lookUpEditCostCenter.EditValue = VoucherHeader.CostCenterId;
        //        this.lookUpEditContact.Properties.DataSource = Globals.ContactLookUp;
        //        this.lookUpEditProvider.Properties.DataSource = Globals.ProviderLookUp;
        //        this.lookUpEditPersonnel.Properties.DataSource = Globals.PersonnelLookUp;
        //        this.lookUpEditCustomer.Properties.DataSource = Globals.CustomerLookUp;
        //        this.lookUpEditMember.Properties.DataSource = Globals.MemberLookUp;
        //        if (this.VoucherHeader.CustomerId != null)
        //        {
        //            //this.xctlNameType1.SetDefaultNameClass("Customer");
        //            SetDefaultNameClass("Customer");
        //             this.xctlNameType1.SetCustomerId(Convert.ToInt32(this.VoucherHeader.CustomerId));
        //           this.CustomerId = Convert.ToInt32(this.VoucherHeader.CustomerId);
        //            this.lookUpEditCustomer.EditValue = this.CustomerId;
        //            this.radioGroupNameType.EditValue = "Customer";
        //            this.radioGroupNameType.Refresh();
        //            this.lookUpEditCustomer.Enabled = true;
        //            this.lookUpEditCustomer.Refresh();

        //            this.layoutControlItemCustomer.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Always;
        //            this.layoutControlItemSupplier.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Never;
        //            this.layoutControlItemPersonnel.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Never;
        //            this.layoutControlItemContact.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Never;
        //            this.layoutControlItemMember.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Never;
        //        }
        //        if (this.VoucherHeader.ContactId != null)
        //        {
        //            //this.xctlNameType1.SetDefaultNameClass("Contact");
        //            SetDefaultNameClass("Contact");
        //             this.xctlNameType1.SetContactId(Convert.ToInt32(this.VoucherHeader.ContactId));
        //           this.ContactId = Convert.ToInt32(VoucherHeader.ContactId);
        //            this.lookUpEditContact.EditValue = this.ContactId;
        //            this.radioGroupNameType.EditValue = "Contact";
        //            this.radioGroupNameType.Refresh();

        //            this.lookUpEditContact.Enabled = true;
        //            this.lookUpEditContact.Refresh();
        //            this.CustomerId = 0;
        //            this.PersonnelId = 0;
        //            this.ProviderId = 0;
        //            this.MemberId = 0;
        //            this.layoutControlItemContact.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Always;
        //            this.layoutControlItemPersonnel.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Never;
        //            this.layoutControlItemCustomer.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Never;
        //            this.layoutControlItemSupplier.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Never;
        //            this.layoutControlItemMember.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Never;

        //        }
        //        if (this.VoucherHeader.ProviderId != null)
        //        {
        //           // this.xctlNameType1.SetDefaultNameClass("Supplier");

        //            SetDefaultNameClass("Provider");
        //            this.xctlNameType1.SetProviderId(Convert.ToInt32(this.VoucherHeader.ProviderId));
        //            this.ProviderId = Convert.ToInt32(VoucherHeader.ProviderId);
        //            this.lookUpEditProvider.EditValue = this.ProviderId;
        //            this.radioGroupNameType.EditValue = "Supplier";
        //            this.radioGroupNameType.Refresh();

        //            this.lookUpEditProvider.Enabled = true;
        //            this.lookUpEditProvider.Refresh();
        //            this.ContactId = 0;
        //            this.PersonnelId = 0;
        //            this.CustomerId = 0;
        //            this.MemberId = 0;
        //            this.layoutControlItemSupplier.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Always;
        //            this.layoutControlItemCustomer.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Never;
        //            this.layoutControlItemPersonnel.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Never;
        //            this.layoutControlItemContact.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Never;
        //            this.layoutControlItemMember.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Never;


        //        }

        //        if (this.VoucherHeader.MemberId != null)
        //        {
        //            //this.xctlNameType1.SetDefaultNameClass("Member");

        //            this.MemberId = Convert.ToInt32(VoucherHeader.MemberId);
        //            SetDefaultNameClass("Member");
        //             this.xctlNameType1.SetMemberId(Convert.ToInt32(this.VoucherHeader.MemberId));
        //           this.MemberId = Convert.ToInt32(VoucherHeader.MemberId);
        //            this.lookUpEditMember.EditValue = this.MemberId;
        //            this.radioGroupNameType.EditValue = "Member";
        //            this.radioGroupNameType.Refresh();

        //            this.lookUpEditMember.Enabled = true;
        //            this.lookUpEditMember.Refresh();
        //            this.ContactId = 0;
        //            this.PersonnelId = 0;
        //            this.CustomerId = 0;
        //            this.ProviderId = 0;
        //            this.layoutControlItemSupplier.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Never;
        //            this.layoutControlItemCustomer.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Never;
        //            this.layoutControlItemPersonnel.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Never;
        //            this.layoutControlItemContact.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Never;
        //            this.layoutControlItemMember.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Always;

        //        }

        //        if (this.VoucherHeader.PersonnelId != null)
        //        {
        //            //this.xctlNameType1.SetDefaultNameClass("Personnel");

        //            SetDefaultNameClass("Personnel");
        //             this.xctlNameType1.SetPersonnelId(Convert.ToInt32(this.VoucherHeader.PersonnelId));
        //           this.PersonnelId = Convert.ToInt32(VoucherHeader.PersonnelId);
        //            this.radioGroupNameType.EditValue = "Personnel";
        //            this.radioGroupNameType.Refresh();

        //            this.lookUpEditPersonnel.Enabled = true;
        //            this.lookUpEditPersonnel.EditValue = this.PersonnelId;
        //            this.lookUpEditPersonnel.Refresh();
        //            this.ContactId = 0;
        //            this.CustomerId = 0;
        //            this.ProviderId = 0;
        //            this.MemberId = 0;
        //            this.layoutControlItemPersonnel.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Always;
        //            this.layoutControlItemCustomer.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Never;
        //            this.layoutControlItemSupplier.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Never;
        //            this.layoutControlItemContact.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Never;
        //            this.layoutControlItemMember.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Never;

        //        }

        //        if (this.VoucherHeader.BranchId != null)
        //        {
        //            this.xctlNameType1.SetDefaultNameClass("Branch");
        //            this.xctlNameType1.SetBranchId(Convert.ToInt32(this.VoucherHeader.BranchId));
        //        }

        //        if (this.VoucherHeader.SubsidiaryAccountId != null)
        //        {
        //            this.xctlNameType1.SetDefaultNameClass("SubsidiaryAccount");
        //            this.xctlNameType1.SetSubsidiaryAccountId(Convert.ToInt32(this.VoucherHeader.SubsidiaryAccountId));
        //        }

        //        this.Particulars = this.VoucherHeader.Particulars;
        //        this.textEditParticulars.EditValue = this.Particulars;
        //        this.DocReference = this.VoucherHeader.DocReference;
        //        this.textEditDocReference.EditValue = this.VoucherHeader.DocReference;

        //        this.TransactionDate = this.VoucherHeader.TransactionDate;
        //        this.dateEditTransactionDate.EditValue = this.TransactionDate;

        //    }
        //}

        public void SetVoucherDocumentId(int documentId)
        {
            this.lookUpEditDocNo.EditValue = documentId;
        }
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
                this.BranchId = null;
                this.SubsidiaryAccountId = null;
                this.TransactionDate = this.VoucherHeader.TransactionDate;
                //voucherHeader.DatePrepared = DateTime.Now;
                this.DocumentId = this.VoucherHeader.DocumentId;
                this.VoucherHeaderName = VoucherHeader.Name;
                this.lookUpEditDocNo.Properties.NullText = VoucherHeader.VoucherNumber;
                this.lookUpEditDocNo.EditValue = this.DocumentId;
                this.lookUpEditCostCenter.EditValue = VoucherHeader.CostCenterId;
                if (this.VoucherHeader.CustomerId != null)
                {


                    SetDefaultNameClass("Customer");
                    this.CustomerId = Convert.ToInt32(this.VoucherHeader.CustomerId);
                    this.lookUpEditCustomer.EditValue = this.CustomerId;
                    this.radioGroupNameType.EditValue = "Customer";
                    this.lookUpEditCustomer.Enabled = true;
                    this.xctlNameType1.SetCustomerId(Convert.ToInt32(this.CustomerId));

                    // this.lookUpEditCustomer.EditValue = this.CustomerId;

                    if (this.layoutControlItemEntityType.Visible)
                        this.layoutControlItemCustomer.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Never;
                    else
                        this.layoutControlItemCustomer.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Always;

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
                    this.xctlNameType1.SetContactId(Convert.ToInt32(this.ContactId));
                    if (this.layoutControlItemEntityType.Visible)
                        this.layoutControlItemContact.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Never;
                    else
                        this.layoutControlItemContact.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Always;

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
                    this.xctlNameType1.SetProviderId(Convert.ToInt32(this.ProviderId));

                    //  this.lookUpEditProvider.EditValue=this.ProviderId ;
                    if (this.layoutControlItemEntityType.Visible)
                        this.layoutControlItemSupplier.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Never;
                    else
                        this.layoutControlItemSupplier.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Always;

                    this.layoutControlItemCustomer.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Never;
                    this.layoutControlItemPersonnel.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Never;
                    this.layoutControlItemContact.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Never;


                }
                if (this.VoucherHeader.MemberId != null)
                {
                    this.MemberId = Convert.ToInt32(VoucherHeader.MemberId);
                    this.xctlNameType1.SetDefaultNameClass("Member");
                    this.xctlNameType1.SetMemberId(Convert.ToInt32(this.MemberId));


                }
                if (this.VoucherHeader.PersonnelId != null)
                {
                    SetDefaultNameClass("Personnel");
                    this.PersonnelId = Convert.ToInt32(VoucherHeader.PersonnelId);
                    this.radioGroupNameType.EditValue = "Personnel";
                    this.lookUpEditPersonnel.Enabled = true;
                    this.lookUpEditPersonnel.EditValue = this.PersonnelId;

                    this.xctlNameType1.SetPersonnelId(Convert.ToInt32(this.PersonnelId));
                    if (this.layoutControlItemEntityType.Visible)
                        this.layoutControlItemPersonnel.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Never;
                    else
                         this.layoutControlItemPersonnel.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Always;
                   this.layoutControlItemCustomer.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Never;
                    this.layoutControlItemSupplier.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Never;
                    this.layoutControlItemContact.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Never;

                }

                if (this.VoucherHeader.BranchId != null)
                {
                    this.BranchId = Convert.ToInt32(VoucherHeader.BranchId);
                    this.xctlNameType1.SetDefaultNameClass("Branch");
                    this.xctlNameType1.SetBranchId(Convert.ToInt32(this.BranchId));
                }
                if (this.VoucherHeader.SubsidiaryAccountId != null)
                {
                    this.SubsidiaryAccountId = Convert.ToInt32(VoucherHeader.SubsidiaryAccountId);
                    this.xctlNameType1.SetDefaultNameClass("Subsidiary");
                    this.xctlNameType1.SetSubsidiaryAccountId(Convert.ToInt32(this.SubsidiaryAccountId));
                }



                this.Particulars = this.VoucherHeader.Particulars;
                this.textEditParticulars.EditValue = this.Particulars;
                this.DocReference = this.VoucherHeader.DocReference;
                this.textEditDocReference.EditValue = this.VoucherHeader.DocReference;

                this.TransactionDate = this.VoucherHeader.TransactionDate;
                this.dateEditTransactionDate.EditValue = this.TransactionDate;
                this.CostCenterId = this.VoucherHeader.CostCenterId;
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
            this.SubsidiaryAccountId = null;
            this.lookUpEditContact.Text = null;
            this.lookUpEditProvider.Text = null;
            this.lookUpEditPersonnel.Text = null;
            this.lookUpEditCustomer.Text = null;
            this.lookUpEditContact.EditValue = null;
            this.lookUpEditProvider.EditValue = null;
            this.lookUpEditPersonnel.EditValue = null;
            this.lookUpEditCustomer.EditValue = null;

            this.xctlNameType1.ClearEntries();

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
            if (voucherHeader.MemberId > 0)
                cashReceipt.ClientId = Convert.ToInt32(voucherHeader.MemberId);
            if (voucherHeader.CustomerId > 0)
                cashReceipt.CustomerId = voucherHeader.CustomerId;
            if (voucherHeader.ContactId > 0)
                cashReceipt.ContactId = Convert.ToInt32(voucherHeader.ContactId);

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
            this.DocumentId = docLog.GetNextDocNo(docCode, Convert.ToInt32(Globals.LoggedPersonnel.PersonnelId), this.TransactionDate, Globals.DefaultBranch.BranchId,lastDocReference:this.DocReference);

            transLog.GetTransactionLogId(Convert.ToInt32(Enterprise.Controls.Globals.LoggedPersonnel.PersonnelId), this.TransactionDate, Convert.ToString(docLog.DocNo) + "  " + Convert.ToString(this.TotalAmount), actionTaken, hostBranch: Enterprise.Controls.Globals.DefaultBranch, MACAddress: Enterprise.Controls.Globals.System_MAC_Address,documentId:this.DocumentId);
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
            begBal.EncodedBy = Enterprise.Controls.Globals.LoggedPersonnel.PersonnelId;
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

            voucherHeader.PreparedBy = Enterprise.Controls.Globals.LoggedPersonnel.Username;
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

            if (this.layoutControlItemNameType.Visibility == DevExpress.XtraLayout.Utils.LayoutVisibility.Always)
            {
                switch (radioGroupNameType.EditValue.ToString())
                {
                    case "Supplier":
                        this.layoutControlItemSupplier.RestoreFromCustomization();
                        this.layoutControlItemSupplier.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Always;
                        this.layoutControlItemCustomer.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Never;
                        this.layoutControlItemPersonnel.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Never;
                        this.layoutControlItemContact.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Never;
                        this.layoutControlItemMember.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Never;
                        Enterprise.Controls.Globals.ProviderClass = "GS";
                        this.lookUpEditProvider.Properties.DataSource = Globals.ProviderLookUp;
                        break;
                    case "Customer":
                        this.layoutControlItemCustomer.RestoreFromCustomization();
                        this.layoutControlItemCustomer.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Always;
                        this.layoutControlItemSupplier.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Never;
                        this.layoutControlItemPersonnel.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Never;
                        this.layoutControlItemContact.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Never;
                        this.layoutControlItemMember.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Never;
                        this.lookUpEditCustomer.Properties.DataSource = Globals.CustomerLookUp;
                        break;
                    case "Personnel":
                        this.layoutControlItemPersonnel.RestoreFromCustomization();
                        this.layoutControlItemPersonnel.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Always;
                        this.layoutControlItemCustomer.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Never;
                        this.layoutControlItemSupplier.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Never;
                        this.layoutControlItemContact.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Never;
                        this.layoutControlItemMember.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Never;
                        this.lookUpEditPersonnel.Properties.DataSource = Globals.PersonnelLookUp;
                        break;
                    case "Contact":
                        this.layoutControlItemContact.RestoreFromCustomization();
                        this.layoutControlItemContact.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Always;
                        this.layoutControlItemPersonnel.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Never;
                        this.layoutControlItemCustomer.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Never;
                        this.layoutControlItemSupplier.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Never;
                        this.layoutControlItemMember.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Never;
                        this.lookUpEditContact.Properties.DataSource = Globals.ContactLookUp;
                        break;
                    case "Member":
                        this.layoutControlItemMember.RestoreFromCustomization();
                        this.layoutControlItemMember.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Always;
                        this.layoutControlItemCustomer.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Never;
                        this.layoutControlItemPersonnel.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Never;
                        this.layoutControlItemContact.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Never;
                        this.layoutControlItemSupplier.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Never;
                       //Enterprise.Controls.Globals.ProviderClass = "GS";
                        this.lookUpEditMember.Properties.DataSource = Globals.MemberLookUp;
                        break;
                    case "":
                        //this.layoutControlItemMember.RestoreFromCustomization();
                        this.layoutControlItemMember.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Never;
                        this.layoutControlItemCustomer.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Never;
                        this.layoutControlItemPersonnel.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Never;
                        this.layoutControlItemContact.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Never;
                        this.layoutControlItemSupplier.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Never;
                       //Enterprise.Controls.Globals.ProviderClass = "GS";
                        //this.lookUpEditMember.Properties.DataSource = Globals.MemberLookUp;
                        break;
                       

                }
            }
        }

        private void lookUpEditDocNo_EditValueChanged(object sender, EventArgs e)
        {

            McSearchLookUpEdit lok = sender as McSearchLookUpEdit;
            this.DocumentId = Convert.ToInt32(lok.EditValue);
            //if (this.VoucherHeader == null)
            //{
            //this.VoucherHeader = new VoucherHeader();
            this.VoucherHeader = VoucherHeader.GetByDocumentId(Convert.ToInt32(lok.EditValue));
            if (VoucherHeader != null)
                if (this.VoucherHeader.VoucherId > 0)
                {
                    this.VoucherId = VoucherHeader.VoucherId;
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

        private void lookUpEditProvider_DoubleClick(object sender, EventArgs e)
        {
            xfrmProvider xfrm = new xfrmProvider();
            xfrm.Tag = this.Tag;
            xfrm.ShowDialog();
            if (xfrm.DialogResult == System.Windows.Forms.DialogResult.OK)
            {
                if (xfrm.Provider != null)
                {
                    Enterprise.Controls.Globals.ProviderLookUpRefresh();
                    this.lookUpEditProvider.Properties.DataSource = Enterprise.Controls.Globals.ProviderLookUp;
                    //this.xpDataViewProviders1.LoadData();
                    //this.lookUpEditProvider.Properties.DataSource = this.xpDataViewProviders1;
                    this.lookUpEditProvider.EditValue = Convert.ToInt32(xfrm.Provider.ProviderId);
                    this.lookUpEditProvider.Refresh();
                }
            }
        }

        private void lookUpEditCustomer_DoubleClick(object sender, EventArgs e)
        {
            xfrmCustomer xfrm = new xfrmCustomer();
            xfrm.Tag = this.Tag;
            xfrm.ShowDialog();
            if (xfrm.DialogResult == System.Windows.Forms.DialogResult.OK)
            {
                if (xfrm.Customer != null)
                {
                         Enterprise.Controls.Globals.CustomerLookUpRefresh();
               this.lookUpEditCustomer.Properties.DataSource = Enterprise.Controls.Globals.CustomerLookUp;
                    //this.xpDataViewCustomer1.LoadData();
                    //this.lookUpEditCustomer.Properties.DataSource = this.xpDataViewCustomer1;
                    this.lookUpEditCustomer.EditValue = xfrm.Customer.CustomerId;
                    this.lookUpEditCustomer.Refresh();
                }
            }
        }

        private void lookUpEditContact_DoubleClick(object sender, EventArgs e)
        {
            Enterprise.UI.Dialogs.xfrmContact xfrm = new UI.Dialogs.xfrmContact();
            xfrm.Tag = this.Tag;
            xfrm.ShowDialog();
            if (xfrm.DialogResult == System.Windows.Forms.DialogResult.OK)
            {
                if (xfrm.Contact != null)
                {
                    Enterprise.Controls.Globals.ContactLookUpRefresh();
                    this.lookUpEditContact.Properties.DataSource = Enterprise.Controls.Globals.ContactLookUp;
                    //this.xpDataViewContact1.LoadData();
                    //this.lookUpEditContact.Properties.DataSource = this.xpDataViewContact1;
                    this.lookUpEditContact.EditValue = xfrm.Contact.ContactId;
                    this.lookUpEditContact.Refresh();
                }
            }
        }

        private void lookUpEditPersonnel_DoubleClick(object sender, EventArgs e)
        {
            Enterprise.UI.Dialogs.xfrmPerson xfrm = new UI.Dialogs.xfrmPerson();
            xfrm.Tag = this.Tag;
            xfrm.ShowDialog();
            if (xfrm.DialogResult == System.Windows.Forms.DialogResult.OK)
            {
                if (xfrm.Person != null)
                {
                    Enterprise.Controls.Globals.PersonnelLookUpRefresh();

                    this.lookUpEditPersonnel.Properties.DataSource = Enterprise.Controls.Globals.PersonnelLookUp;
                    //this.xpDataViewPersonnel1.LoadData();
                    //this.lookUpEditPersonnel.Properties.DataSource = this.xpDataViewPersonnel1;
                    this.lookUpEditPersonnel.EditValue = xfrm.Person.PersonnelId;
                    this.lookUpEditPersonnel.Refresh();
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

            transLog.GetTransactionLogId(Convert.ToInt32(Enterprise.Controls.Globals.LoggedPersonnel.PersonnelId), this.TransactionDate, Convert.ToString(docLog.DocNo) + "  " + Convert.ToString(this.TotalAmount), actionTaken, hostBranch: Enterprise.Controls.Globals.DefaultBranch, MACAddress: Enterprise.Controls.Globals.System_MAC_Address, documentId: docLog.DocumentId);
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

                this.JournalHeader = journalHeader;

                voucherHeader.JournalHeaderId = journalHeader.JournalHeaderId;
                voucherHeader.Save();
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
                    this.lookUpEditCostCenter.EditValue = costcenter.CostCenterId;
                    CostCenterId = costcenter.CostCenterId;
                    this.xpDataViewCostCenter1.LoadData();
                    e.Handled = true;
                } 
            }

            this.lookUpEditCostCenter.Properties.TextEditStyle = DevExpress.XtraEditors.Controls.TextEditStyles.DisableTextEditor;
        }

        private void lookUpEditCostCenter_EditValueChanged(object sender, EventArgs e)
        {
            LookUpEdit lok = sender as LookUpEdit;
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

        public void RestoreLayout(XtraForm frm)
        {
            //FormHelper.RestoreChildControlSettings(this);
            
            var ly = this.layoutControl00 as DevExpress.XtraLayout.LayoutControl;
            ly.OptionsCustomizationForm.ShowPropertyGrid = true;
            McREAD.Utilities.CFunctions.RestoreLayoutFromXML(frm, ref ly, HomeFolder: Enterprise.Controls.Globals.SettingsFolder);
            this.xctlNameType1.RestoreLayout(frm.Name);
            McREAD.Utilities.CFunctions.RestoreAppearanceLayoutFromXML(frm.Name,   this.layoutControl00, HomeFolder: Enterprise.Controls.Globals.SettingsFolder);
            RegistryTools.LoadChildSettings(Application.CompanyName + "\\" + Application.ProductName, this);

        }
        public void RestoreLayout(string frmName, bool IsRestoreFromCommon = false)
        {
           // FormHelper.RestoreChildControlSettings(this);

            var ly = this.layoutControl00 as DevExpress.XtraLayout.LayoutControl;
            ly.OptionsCustomizationForm.ShowPropertyGrid = true;
            McREAD.Utilities.CFunctions.RestoreLayoutFromXML(frmName + this.Name, ref ly, HomeFolder: Enterprise.Controls.Globals.SettingsFolder, IsRestoreFromCommon: IsRestoreFromCommon);
            McREAD.Utilities.CFunctions.RestoreAppearanceLayoutFromXML(frmName + this.Name, ly, HomeFolder: Enterprise.Controls.Globals.SettingsFolder, IsRestoreFromCommon: IsRestoreFromCommon);
            this.xctlNameType1.RestoreLayout(frmName + this.Name, IsRestoreFromCommon: IsRestoreFromCommon);
            RegistryTools.LoadChildSettings(Application.CompanyName + "\\" + Application.ProductName, this);

        }
        public void SaveLayout(string frmName, bool IsSaveToCommon = false)
        {
            //FormHelper.SaveChildControlSettings(this);
            //RegistryTools.SaveChildSettings(Application.CompanyName + "\\" + Application.ProductName, this);

            var ly = this.layoutControl00 as DevExpress.XtraLayout.LayoutControl;
            
            McREAD.Utilities.CFunctions.SaveLayoutToXML(frmName + this.Name, this.layoutControl00, HomeFolder: Enterprise.Controls.Globals.SettingsFolder, IsSaveToCommon: IsSaveToCommon);
            McREAD.Utilities.CFunctions.SaveAppearanceLayoutToXML(frmName+ this.Name, ly, HomeFolder: Enterprise.Controls.Globals.SettingsFolder, IsSaveToCommon: IsSaveToCommon);
             this.xctlNameType1.SaveLayout(frmName+ this.Name, IsSaveToCommon: IsSaveToCommon);
       }
        public void SaveLayout(XtraForm frm, bool IsSaveToCommon = false)
        {
           // FormHelper.SaveChildControlSettings(this);
            //RegistryTools.SaveChildSettings(Application.CompanyName + "\\" + Application.ProductName, this);

            var ly = this.layoutControl00 as DevExpress.XtraLayout.LayoutControl;

            McREAD.Utilities.CFunctions.SaveLayoutToXML(frm, this.layoutControl00, HomeFolder: Enterprise.Controls.Globals.SettingsFolder);
            McREAD.Utilities.CFunctions.SaveAppearanceLayoutToXML(frm.Name, ly, HomeFolder: Enterprise.Controls.Globals.SettingsFolder);
             this.xctlNameType1.SaveLayout(frm, IsSaveToCommon: IsSaveToCommon);

        }

        public bool IsDefaultNameClassSet
        {
            get;
            set;
        }
        public object DepartmentId { get; internal set; }
        public object DivisionId { get; internal set; }
        public object SectionId { get; internal set; }

        public void SetDefaultNameClass(string classname)
        {
            this.radioGroupNameType.EditValue = classname;
            this.xctlNameType1.SetDefaultNameClass(classname.ToLower());
            this.xctlNameType1.Refresh();
           // IsDefaultNameClassSet = true;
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
            if (e.DisplayValue.ToString().Length != 0)
                if (char.IsDigit(e.DisplayValue.ToString(), 0))
                {
                    currentSeries = Convert.ToInt32(e.DisplayValue);
                    DocumentType docType = new DocumentType();
                    string nextDocNo = docType.GetNextDocNo(this.DocCode, currentSeries);
                    this.lookUpEditDocNo.Properties.NullText = nextDocNo;
                    e.Handled = true;
                    docType = null;
                    //  e.DisplayValue = nextDocNo;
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
                this.layoutControlItemMember.AppearanceItemCaption.Font = new Font(currentCaptionFont.Name, currentCaptionSize, currentCaptionFont.Style, currentCaptionFont.Unit);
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
            this.lookUpEditMember.Properties.Appearance.Font = new Font(currentDataFont.Name, currentDataFontSize, currentDataFont.Style, currentDataFont.Unit);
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
        }
  public void PutMemberId(int memberId)
        {
            this.lookUpEditMember.EditValue = memberId;            
        }

        private void lookUpEditBranch_EditValueChanged(object sender, EventArgs e)
        {
            LookUpEdit sndr = sender as LookUpEdit;
            hostBranchId = Convert.ToInt32(sndr.EditValue);
            var branch = new Session().GetObjectByKey(typeof(Branch),
                Convert.ToInt32(hostBranchId)) as Branch;
            if (branch != null)
                this.Text = branch.BranchCode + " - " + this.DocCode;
            else
                this.Text = this.DocCode;
            branch = null;
        }

        public bool IsValid()
        {
            bool retVal = true;
            if (this.lookUpEditCostCenter.EditValue == null)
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

                        if ((string)this.radioGroupNameType.EditValue == "Member")
                            if (this.lookUpEditMember.EditValue == null)
                            {
                                this.lookUpEditMember.BackColor = Color.LightPink;
                                this.lookUpEditMember.Properties.NullText = "please choose one from the drop down";
                                retVal = false;
                            }
                            else
                                this.lookUpEditMember.BackColor = Color.LightGreen;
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

        private void changeCaptionFontToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.SetLayoutControlFont();
        }

        private void makeCaptionSmallerToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.SetFontSmaller();
        }

        private void makeCaptionBiggerToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.SetFontBigger();
        }

        private void lookUpEditMember_EditValueChanged(object sender, EventArgs e)
        {
            SearchLookUpEdit lok = sender as SearchLookUpEdit;
            if (lok.EditValue != null)
                if (Convert.ToInt32(lok.EditValue) > 0)
                {
                    this.MemberId = Convert.ToInt32(lok.EditValue);
                    this.VoucherHeaderName = lok.Text;
                    if (this.VoucherHeaderName == "")
                    {
                        Member member = Member.GetByMemberId(Convert.ToInt32(this.MemberId));
                        this.VoucherHeaderName = member.MemberName;
                    }
                    RaiseOnMemberSelectedEvent();
                }
        }

        private void lookUpEditMember_DoubleClick(object sender, EventArgs e)
        {
            xfrmMember xfrm = new xfrmMember();
            xfrm.Tag = this.Tag;
            xfrm.ShowDialog();
            if (xfrm.DialogResult == System.Windows.Forms.DialogResult.OK)
            {
                if (xfrm.Member != null)
                {
                    Enterprise.Controls.Globals.MemberLookUpRefresh();
                    this.lookUpEditMember.Properties.DataSource = Enterprise.Controls.Globals.MemberLookUp;
                    //this.xpDataViewMembers1.LoadData();
                    //this.lookUpEditMember.Properties.DataSource = this.xpDataViewMembers1;
                    this.lookUpEditMember.EditValue = Convert.ToInt32(xfrm.Member.MemberId);
                    this.lookUpEditMember.Refresh();
                }
            }
        }

        private void lookUpEditMember_CloseUp(object sender, DevExpress.XtraEditors.Controls.CloseUpEventArgs e)
        {
            lookUpEditMember.SaveGridLayout(this.Name);
        }

        private void lookUpEditMember_Popup(object sender, EventArgs e)
        {
            lookUpEditMember.RestoreGridLayout(this.Name);

        }

        

        private void lookUpEditDocNo_DoubleClick(object sender, EventArgs e)
        {
            lookUpEditDocNo.Properties.TextEditStyle = DevExpress.XtraEditors.Controls.TextEditStyles.Standard;
           // lookUpEditDocNo.Properties.AcceptEditorTextAsNewValue = DevExpress.Utils.DefaultBoolean.True;
        }

        private void xctlNameType1_OnBranchSelectedEvent(object sender, EventArgs e)
        {
            this.Customer = null;
            this.Member = null;
            this.Personnel = null;
            this.Contact = null;
            this.Provider = null;
            this.SubsidiaryAccount = null;

            ContactInfo BranchAddress;

            if (this.xctlNameType1.BranchId != null)
            {
                Branch = Branch.GetByBranchId(Convert.ToInt32(this.xctlNameType1.BranchId));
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
            this.SubsidiaryAccount = null;
            ContactInfo ContactAddress;

            if (this.xctlNameType1.ContactId != null)
            {
                Contact = Contact.GetByContactId(Convert.ToInt32(this.xctlNameType1.ContactId));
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
                   RaiseOnContactSelectedEvent();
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
            this.SubsidiaryAccount = null;
            ContactInfo MemberAddress;

            if (this.xctlNameType1.MemberId != null)
            {
                Member = Member.GetByMemberId(Convert.ToInt32(this.xctlNameType1.MemberId));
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
            this.SubsidiaryAccount = null;
            ContactInfo PersonnelAddress;

            if (this.xctlNameType1.PersonnelId != null)
            {
                Personnel = Personnel.GetByPersonnelId(Convert.ToInt32(this.xctlNameType1.PersonnelId));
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
            this.SubsidiaryAccount = null;

            ContactInfo ProviderAddress;

            if (this.xctlNameType1.ProviderId != null)
            {
                Provider = Provider.GetByProviderId(Convert.ToInt32(this.xctlNameType1.ProviderId));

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
                    RaiseOnProviderSelectedEvent();
                }
            }
        }


        private void makeCaptionSmaller(object sender, EventArgs e)
        {
            this.SetFontSmaller();
        }

        private void makeCaptionBigger(object sender, EventArgs e)
        {
            this.SetFontBigger();
        }

       private void changeAppearance(object sender, EventArgs e)
        {
           // this.ChangeAppearance();
        }
        private void changeCaptionFont(object sender, EventArgs e)
        {
            this.SetLayoutControlFont();
        }

        private void layoutControlHeader_PopupMenuShowing(object sender, DevExpress.XtraLayout.PopupMenuShowingEventArgs e)
        {

            e.Menu.Items.Add(new DXMenuItem("Set Caption Fonts Larger", makeCaptionBigger) { BeginGroup = true });
            e.Menu.Items.Add(new DXMenuItem("Set Caption Fonts Smaller", makeCaptionSmaller));
            e.Menu.Items.Add(new DXMenuItem("Set Caption Font", changeCaptionFont));
            e.Menu.Items.Add(new DXMenuItem("Change Appearance", changeAppearance) { BeginGroup = true });

        }

        private void layoutControl_LayoutUpgrade(object sender, DevExpress.Utils.LayoutUpgradeEventArgs e)
        {
            if (this.xctlNameType1.Visible)
                this.layoutControlItemSupplier.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Never;
            else
                this.layoutControlItemSupplier.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Always;

        }

        public object GetDefaultNameClass()
        {
            return this.radioGroupNameType.EditValue;
        }
        private void radioGroupNameType_VisibleChanged(object sender, EventArgs e)
        {
            RadioGroup rg = sender as RadioGroup;
            if (!rg.Visible)
                rg.EditValue = "";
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

            ContactInfo SubsidiaryAccountAddress;

            if (this.xctlNameType1.SubsidiaryAccountId != null)
            {
                SubsidiaryAccount = SubsidiaryAccount.GetBySubsidiaryAccountId(Convert.ToInt32(this.xctlNameType1.SubsidiaryAccountId));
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

                     RaiseOnSubsidiaryAccountSelectedEvent();
                }
            }


        }       

        public void ShowEntities()
        {
            this.xctlNameType1.ShowDefinedEntity();
        }

        private void xctlCashReceiptDocument1_OnDocCodeChangedEvent(object sender, EventArgs e)
        {
            this.DocCode = xctlCashReceiptDocument1.DocCode;
            this.GetNextDocNo();
        }
    }

}
