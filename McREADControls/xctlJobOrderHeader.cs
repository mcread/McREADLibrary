using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using DevExpress.Data;
using System.Windows.Forms;
using DevExpress.XtraEditors;
using Enterprise.Types.GeneratedTypes.XPO;
using Enterprise.Types.Generated.XPO.Coop;
using Enterprise.Controls.Helpers;
using McREAD.Utilities;
using Enterprise.Controls.Dialogs;

namespace Enterprise.Controls
{
    public partial class xctlJobOrderHeader : Enterprise.Controls.DerivedClasses.McControl
    {
        public delegate void OnJobOrderHeaderSelectedEventHandler(object sender, EventArgs e);

        // Declare the event.
        public event OnJobOrderHeaderSelectedEventHandler OnJobOrderHeaderSelectedEvent;

        // Wrap the event in a protected virtual method
        // to enable derived classes to raise the event.
        protected virtual void RaiseOnJobOrderHeaderSelectedEvent()
        {
            // Raise the event by using the () operator.
            if (OnJobOrderHeaderSelectedEvent != null)
                OnJobOrderHeaderSelectedEvent(this, new EventArgs());
        }

        #region "Properties"

        private JobOrder _JobOrderHeader;
        private ContactInfo customerAddress;


        int? personnelId;
        int? memberId;
        int? branchId;
        int? contactId;
        int? customerId;
        private int _StockReceiptId;
        private int _StockBeginningBalanceHeaderId;
        private Provider _Provider;
        private PurchaseOrder _POHeader;
        private int _PurchaseOrderId;
        private ContactInfo supplierAddress;
        Customer customer;
        Personnel loggedPersonnel;
        Contact contact;
        Personnel personnel;
        Branch branch;
        Enterprise.Types.Generated.XPO.Coop.Member member;
        Provider supplier;
        SubsidiaryAccount subsidiaryAccount;
        private Nullable<int> _ProviderId;
        private Nullable<int> _PersonnelId;
        private Nullable<int> _ContactId;
        // private Nullable<int> _CustomerId;

        //private ContactInfo customerAddress;
        private bool _IsDRToPersonnel;
        private bool _IsDRToSupplier;
        private bool _IsDRToMember;
        private bool _IsDRToCustomer;
        private bool _IsDRToContact;
        private bool _IsDRToBranch;
        private bool _IsDRToSubsidiary;

        private DateTime _DueDate;
        public DateTime DueDate
        {
            get { return _DueDate; }
            set { _DueDate = value; }
        }


        public bool IsDRToBranch
        {
            get { return _IsDRToBranch; }
            set
            {
                _IsDRToBranch = value;
                _IsDRToContact = !value;
                _IsDRToCustomer = !value;
                _IsDRToPersonnel = !value;
                _IsDRToSupplier = !value;
                _IsDRToMember = !value;
                _IsDRToSubsidiary = !value;
            }
        }

        public bool IsDRToSubsidiary
        {
            get { return _IsDRToSubsidiary; }
            set
            {
                _IsDRToSubsidiary = value;
                _IsDRToContact = !value;
                _IsDRToCustomer = !value;
                _IsDRToPersonnel = !value;
                _IsDRToSupplier = !value;
                _IsDRToMember = !value;
                _IsDRToBranch = !value;
            }
        }
        public bool IsDRToContact
        {
            get { return _IsDRToContact; }
            set
            {
                _IsDRToBranch = !value;
                _IsDRToContact = value;
                _IsDRToCustomer = !value;
                _IsDRToPersonnel = !value;
                _IsDRToSupplier = !value;
                _IsDRToMember = !value;
                _IsDRToSubsidiary = !value;
            }
        }
        public bool IsDRToCustomer
        {
            get { return _IsDRToCustomer; }
            set
            {
                _IsDRToBranch = !value;
                _IsDRToCustomer = value;
                _IsDRToContact = !value;
                _IsDRToPersonnel = !value;
                _IsDRToSupplier = !value;
                _IsDRToMember = !value;
                _IsDRToSubsidiary = !value;
            }
        }


        public bool IsDRToSupplier
        {
            get { return _IsDRToSupplier; }
            set
            {
                _IsDRToSupplier = value;
                _IsDRToContact = !value;
                _IsDRToCustomer = !value;
                _IsDRToPersonnel = !value;
                _IsDRToBranch = !value;
                _IsDRToMember = !value;
                _IsDRToSubsidiary = !value;
            }
        }
        public bool IsDRToMember
        {
            get { return _IsDRToMember; }
            set
            {
                _IsDRToMember = value;
                _IsDRToContact = !value;
                _IsDRToCustomer = !value;
                _IsDRToPersonnel = !value;
                _IsDRToBranch = !value;
                _IsDRToSupplier = !value;
                _IsDRToSubsidiary = !value;
            }
        }
        public bool IsDRToPersonnel
        {
            get { return _IsDRToPersonnel; }
            set
            {
                _IsDRToPersonnel = value;
                _IsDRToContact = !value;
                _IsDRToCustomer = !value;
                _IsDRToSupplier = !value;
                _IsDRToBranch = !value;
                _IsDRToMember = !value;
                _IsDRToSubsidiary = !value;
            }
        }

        public JobOrder JobOrderHeader
        {
            get { return _JobOrderHeader; }
            set
            {
                _JobOrderHeader = value;
            }
        }


        private string _ReferenceDoc;
        public string ReferenceDoc
        {
            get { return _ReferenceDoc; }
            set
            {
                _ReferenceDoc = value;
            }
        }

        private bool _SalesIsCash = true;
        public bool SalesIsCash
        {
            get { return _SalesIsCash; }
            set
            {
                _SalesIsCash = value;
            }
        }

        //private Personnel _Personnel;
        //public Personnel Personnel
        //{
        //    get { return _Personnel; }
        //    set { _Personnel = value; }
        //}

        // public Customer customer;



        public Nullable<int> PersonnelId
        {
            get { return _PersonnelId; }
            set
            {
                _PersonnelId = value;
            }
        }


        public Nullable<int> ProviderId
        {
            get { return _ProviderId; }
            set
            {
                _ProviderId = value;
            }
        }


        public Nullable<int> ContactId
        {
            get { return _ContactId; }
            set
            {
                _ContactId = value;
            }
        }
        public int? HostBranchId
        {
            get { return _BranchId; }
            set
            {
                _BranchId = value;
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

        private int _TransactionId;
        public int TransactionId
        {
            get { return _TransactionId; }
            set
            {
                _TransactionId = value;
            }
        }

        private Decimal _TotalPrice;
        public Decimal TotalPrice
        {
            get { return _TotalPrice; }
            set
            {
                _TotalPrice = value;
            }
        }

        private Decimal _TotalCost;
        public Decimal TotalCost
        {
            get { return _TotalCost; }
            set
            {
                _TotalCost = value;
            }
        }

        private Int32 _DocumentId;
        public Int32 DocumentId
        {
            get { return _DocumentId; }
            set
            {
                _DocumentId = value;
            }
        }

        private String _DocCode;
        public String DocCode
        {
            get { return _DocCode; }
            set
            {
                _DocCode = value;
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

        public int BranchId { get; private set; }

        public Enterprise.Types.Generated.XPO.Coop.Member Member
        {
            get { return member; }
            set
            {
                member = value;
            }
        }

        public SubsidiaryAccount Subsidiary
        {
            get;
            set;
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
            get => supplier;
            set
            {
                supplier = value;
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

        //used by CostCenter
        public string SelectedHostBranchIds
        {
            get;
            set;
        }


        #endregion "Properties"


        #region "Events"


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

        #endregion "Events"

        public xctlJobOrderHeader()
        {
            InitializeComponent();
            layoutControl1.SetLayoutControlDefaultOptions();

        }
        private void lookUpEdit1_EditValueChanged(object sender, EventArgs e)
        {
            LookUpEdit lok = sender as LookUpEdit;
            if (lok.EditValue != null)
            {
                this.customer = null;
                this.customer = new Customer();

                this.CustomerId = Convert.ToInt32(lok.EditValue);

                this.customer.Load(Convert.ToInt32(lok.EditValue));
                customerAddress = new ContactInfo();
                customerAddress.Load(Convert.ToInt32(customer.CustomerContactInfoId));
                this.textEditAddress.Text = customerAddress.Address1 + customerAddress.Address2;
                //customer = null;
            }
        }


        public JobOrder SaveJobOrderHeader()
        {
            DocumentLog docLog = new DocumentLog();
            if (JobOrderHeader == null)
                JobOrderHeader = new JobOrder();
            TransactionLog transLog = new TransactionLog();
            Customer customer = new Customer();
            Personnel personnel1 = new Personnel();
            //Personnel = personnel1.Load(Convert.ToInt32(this.lookUpEditPersonnel.EditValue));
            //  customer = customer.Load(Convert.ToInt32(this.CustomerId));
            //this.customer = customer;
            //this.Personnel = personnel1;
            //JobOrderHeader.TransactionId = transLog.TransactionId;

            JobOrderHeader.TransactedBy = Convert.ToInt32(Enterprise.Controls.Globals.LoggedPersonnel.PersonnelId);
            JobOrderHeader.TransactionDate = Convert.ToDateTime(this.dateEditTransactionDate.EditValue);

            JobOrderHeader.CustomerId = Convert.ToInt32(this.lookUpEditCustomer.EditValue);
            JobOrderHeader.IsCancelled = false;
            //JobOrderHeader.SaleIsCash = this.SalesIsCash;
            //if (this.SalesIsCash)
            //{
            //    JobOrderHeader.SalesType = 'C';
            //}
            //else
            //{
            //    JobOrderHeader.SalesType = 'A';
            //}
            //if (this.textEditReferenceDoc.Text != "")



            {
                JobOrderHeader.ReferenceDoc = this.textEditReferenceDoc.Text;
            }

            JobOrderHeader.DocumentId = docLog.GetNextDocNo(this.DocCode, Convert.ToInt32(Globals.LoggedPersonnel.PersonnelId), Convert.ToDateTime(JobOrderHeader.TransactionDate), Convert.ToInt32(Globals.DefaultBranch.BranchId), null, currentSeries);

            string entityName = "";

            if (IsDRToContact)
            {
                JobOrderHeader.ContactId = this.ContactId;

                entityName = this.Contact.ContactName;
            }
            if (IsDRToCustomer)
            {
                JobOrderHeader.CustomerId = this.CustomerId;
                entityName = this.Customer.CustomerName;
            }

            if (IsDRToPersonnel)
            {
                JobOrderHeader.PersonnelId = this.PersonnelId;
                entityName = this.Personnel.PersonName;
            }
            if (IsDRToSupplier)
            {
                JobOrderHeader.ProviderId = this.ProviderId;
                entityName = this.Provider.ProviderName;
            }
            if (IsDRToBranch)
            {
                JobOrderHeader.BranchId = this.BranchId;
                entityName = this.Branch.BranchName;
            }

            transLog.GetTransactionLogId(Convert.ToInt32(Enterprise.Controls.Globals.LoggedPersonnel.PersonnelId), Convert.ToDateTime(this.dateEditTransactionDate.EditValue), Convert.ToString(entityName) + " Amount: " + Convert.ToString(this.TotalPrice), "Job Order-Entry", hostBranch: Globals.DefaultBranch, MACAddress: Enterprise.Controls.Globals.System_MAC_Address, documentId: JobOrderHeader.DocumentId);
            JobOrderHeader.Reload();
            this.TransactionId = transLog.TransactionId;
            if (this.mcSearchLookUpEditCostCenter.EditValue != null)
                if (!string.IsNullOrEmpty(this.mcSearchLookUpEditCostCenter.EditValue.ToString()))
                    JobOrderHeader.CostCenterId = Convert.ToInt32(this.mcSearchLookUpEditCostCenter.EditValue);
            JobOrderHeader.NameOfBuyer = entityName;
            JobOrderHeader.Status = Convert.ToByte(Enterprise.Types.Enum.DocumentStatusActionTaken.Pending);

            JobOrderHeader.Save();
            JobOrderHeader.Reload();
            this.DocumentId = Convert.ToInt32(JobOrderHeader.DocumentId);
            return JobOrderHeader;

        }

        public JobOrder SaveEditedJobOrderHeader()
        {
            DocumentLog docLog = new DocumentLog();
            JobOrder JobOrderHeader = new JobOrder();
            TransactionLog transLog = new TransactionLog();
            Customer customer = new Customer();
            Personnel personnel1 = new Personnel();
            //Personnel = personnel1.Load(Convert.ToInt32(this.lookUpEditPersonnel.EditValue));
            customer = customer.Load(Convert.ToInt32(this.CustomerId));
            //this.customer = customer;
            //this.Personnel = personnel1;
            string entityName = "";

            if (IsDRToContact)
            {
                JobOrderHeader.ContactId = this.ContactId;
                entityName = this.Contact.ContactName;
            }
            if (IsDRToCustomer)
            {
                JobOrderHeader.CustomerId = this.CustomerId;
                entityName = this.Customer.CustomerName;
            }

            if (IsDRToPersonnel)
            {
                JobOrderHeader.PersonnelId = this.PersonnelId;
                entityName = this.Personnel.PersonName;
            }
            if (IsDRToSupplier)
            {
                JobOrderHeader.ProviderId = this.ProviderId;
                entityName = this.Provider.ProviderName;
            }
            if (IsDRToBranch)
            {
                JobOrderHeader.BranchId = this.BranchId;
                entityName = this.Branch.BranchName;
            }

            transLog.GetTransactionLogId(Convert.ToInt32(Enterprise.Controls.Globals.LoggedPersonnel.PersonnelId), Convert.ToDateTime(this.dateEditTransactionDate.EditValue), Convert.ToString(entityName) + " Amount: " + Convert.ToString(this.TotalPrice), "Job Order-Edit", hostBranch: Globals.DefaultBranch, MACAddress: Enterprise.Controls.Globals.System_MAC_Address);

            //transLog.GetTransactionLogId(Convert.ToInt32(this.lookUpEditPersonnel.EditValue), Convert.ToDateTime(this.dateEditTransactionDate.EditValue), Convert.ToString(customer.CustomerName) + " Amount: " + Convert.ToString(this.TotalPrice), "Edit JobOrder-Entry", hostBranch: Globals.DefaultBranch);
            this.TransactionId = transLog.TransactionId;
            //JobOrderHeader.TransactionId = transLog.TransactionId;
            JobOrderHeader.TransactedBy = Convert.ToInt32(this.Personnel.PersonnelId);
            JobOrderHeader.TransactionDate = Convert.ToDateTime(this.dateEditTransactionDate.EditValue);
            //JobOrderHeader.CustomerId = Convert.ToInt32(this.lookUpEditCustomer.EditValue);
            JobOrderHeader.IsCancelled = false;
            //JobOrderHeader.SaleIsCash = this.SalesIsCash;
            //if (this.SalesIsCash)
            //{
            //    JobOrderHeader.SalesType = 'C';
            //}
            //else
            //{
            //    JobOrderHeader.SalesType = 'A';
            //}
            if (this.mcSearchLookUpEditCostCenter.EditValue != null)
                JobOrderHeader.CostCenterId = Convert.ToInt32(this.mcSearchLookUpEditCostCenter.EditValue);

            if (this.textEditReferenceDoc.Text != "")
            {
                JobOrderHeader.ReferenceDoc = this.textEditReferenceDoc.Text;
            }
            JobOrderHeader.DocumentId = docLog.GetNextDocNo(this.DocCode, Convert.ToInt32(Globals.LoggedPersonnel.PersonnelId), Convert.ToDateTime(JobOrderHeader.TransactionDate), Globals.DefaultBranch.BranchId);
            JobOrderHeader.Save();
            transLog.DocumentId = JobOrderHeader.DocumentId;
            transLog.Save();
            this.DocumentId = Convert.ToInt32(JobOrderHeader.DocumentId);
            return JobOrderHeader;

        }

        public void ClearEntries()
        {
            this.customer = null;
            this.lookUpEditCustomer.EditValue = null;
            this.lookUpEditJobOrderDocNo.EditValue = null;
            this.dateEditTransactionDate.EditValue = null;
            this.textEditReferenceDoc.EditValue = null;
            this.dateEditDueDate.EditValue = null;
            this.lookUpEditJobOrderDocNo.EditValue = null;
            this.ReferenceDoc = null;
            this.DueDate = new DateTime();
            this.textEditAddress.EditValue = null;
            this.textEditRemarks.EditValue = null;
            this.TotalCost = 0;
            this.TotalPrice = 0;
            this.TransactionId = 0;
            this.SalesIsCash = true;
            this.DocumentId = 0;
            this.mcSearchLookUpEditCostCenter.EditValue = null;

        }

        private void textEditReferenceDoc_ParseEditValue(object sender, DevExpress.XtraEditors.Controls.ConvertEditValueEventArgs e)
        {
            if (e.Value != null)
            {
                this.ReferenceDoc = Convert.ToString(e.Value);
            }
        }

        private void dateEditDueDate_ParseEditValue(object sender, DevExpress.XtraEditors.Controls.ConvertEditValueEventArgs e)
        {
            if (e.Value != null)
            {
                this.DueDate = Convert.ToDateTime(e.Value);
            }
        }

        private void checkEditSalesIsCredit_CheckStateChanged(object sender, EventArgs e)
        {
            //if (checkEditSalesIsCredit.Checked)
            //{
            //    this.dateEditDueDate.Enabled = true;
            //    this.SalesIsCash = false;
            //}
            //else
            //{
            //    this.dateEditDueDate.Enabled = false;
            //    this.SalesIsCash = true;
            //}
        }

        public void LoadRef()
        {
            this.DocCode = "JO";
            this.customerTableAdapter.Connection = Globals.DefaultSqlConnection;
            this.customerTableAdapter.Fill(this.enterpriseDataset.Customer);
            this.dateEditTransactionDate.EditValue = DateTime.Now;
            this.GetNextDocNo();
        }
        public void LoadJobOrder()
        {
            this.documentInfoViewTableAdapter.Connection = Globals.DefaultSqlConnection;
            this.documentInfoViewTableAdapter.FillByDocCode(this.enterpriseDataset.DocumentInfoView, "JO");
        }
        private void lookUpEditCustomer_EditValueChanged(object sender, EventArgs e)
        {
            if (sender != null)
            {
                SearchLookUpEdit lok = sender as SearchLookUpEdit;
                if (lok.EditValue != null)
                {
                    IsDRToCustomer = true;
                    this.customer = null;
                    this.customer = new Customer();

                    this.CustomerId = Convert.ToInt32(lok.EditValue);
                    if (this.CustomerId > 0)
                    {
                        this.customer = this.customer.Load(Convert.ToInt32(lok.EditValue));
                        if (customer != null)
                        {
                            customerAddress = new ContactInfo();

                            customerAddress = customerAddress.Load(Convert.ToInt32(customer.CustomerContactInfoId));
                            if (customerAddress != null)
                                this.textEditAddress.Text = customerAddress.Address1 + customerAddress.Address2;
                        }
                    }
                }
            }

        }


        public void GetNextDocNo()
        {
            // DocumentType docType = new DocumentType();
            // string nextDocNo = docType.GetNextDocNo(this.DocCode);
            // this.lookUpEditJobOrderDocNo.Properties.NullText = nextDocNo;
            // this.layoutControlItemDocNo.Text = this.DocCode + " No:";

            DocumentType docType = new DocumentType();
            docType.DocCode = this.DocCode;
            this.lookUpEditJobOrderDocNo.Properties.NullText = docType.GetNextDocNo(ref docType);
            this.lookUpEditJobOrderDocNo.Enabled = true;
        }

        private void lookUpEditJobOrderDocNo_EditValueChanged(object sender, EventArgs e)
        {
            if (sender != null)
            {
                LookUpEdit lok = sender as LookUpEdit;
                if (lok.EditValue != null)
                {
                    this.DocumentId = Convert.ToInt32(lok.EditValue);
                    this.JobOrderHeader = new JobOrder();
                    JobOrderHeader = JobOrderHeader.GetByDocumentId(this.DocumentId);
                    this.CustomerId = Convert.ToInt32(JobOrderHeader.CustomerId);
                    this.customer = new Customer();
                    this.customer = this.customer.Load(this.CustomerId);
                    //this.SalesIsCash = JobOrderHeader.SaleIsCash;
                    //this.checkEditSalesIsCredit.EditValue = !this.SalesIsCash;
                    this.textEditReferenceDoc.EditValue = JobOrderHeader.ReferenceDoc;
                    //this.TransactionId = JobOrderHeader.TransactionId;
                    this.dateEditTransactionDate.EditValue = JobOrderHeader.TransactionDate;
                    lookUpEditCustomer.EditValue = CustomerId;
                    this.mcSearchLookUpEditCostCenter.EditValue = JobOrderHeader.CostCenterId;

                    if (customer.CustomerContactInfoId != null)
                    {
                        customerAddress = new ContactInfo();
                        customerAddress = customerAddress.Load(Convert.ToInt32(customer.CustomerContactInfoId));

                        this.textEditAddress.Text = customerAddress.Address1 + customerAddress.Address2;
                    }
                    RaiseOnJobOrderHeaderSelectedEvent();

                }
            }
        }

        private void lookUpEditCustomer_DoubleClick(object sender, EventArgs e)
        {
            xfrmCustomer xfrm = new xfrmCustomer();
            xfrm.Tag = this.Tag;
            xfrm.ShowDialog();
            if (xfrm.Customer != null)
            {
                // this.xpViewCustomers.Reload();
                this.customerTableAdapter.Fill(this.enterpriseDataset.Customer);
                this.lookUpEditCustomer.EditValue = xfrm.Customer.CustomerId;
                //this.lookUpEditCustomer.Text = xfrm.Customer.CustomerName;
            }
        }

        private int currentSeries = 0;
        private void lookUpEditJobOrderDocNo_TextChanged(object sender, EventArgs e)
        {
        }

        private void lookUpEditJobOrderDocNo_PropertiesChanged(object sender, EventArgs e)
        {

        }

        private void lookUpEditJobOrderDocNo_ProcessNewValue(object sender, DevExpress.XtraEditors.Controls.ProcessNewValueEventArgs e)
        {
            if (e.DisplayValue.ToString().Length != 0)
                if (char.IsDigit(e.DisplayValue.ToString(), 0))
                {
                    currentSeries = Convert.ToInt32(e.DisplayValue);
                    DocumentType docType = new DocumentType();
                    string nextDocNo = docType.GetNextDocNo(this.DocCode, currentSeries);
                    this.lookUpEditJobOrderDocNo.Properties.NullText = nextDocNo;
                    docType = null;
                    e.Handled = true;
                }
        }

        private void lookUpEditJobOrderDocNo_ParseEditValue(object sender, DevExpress.XtraEditors.Controls.ConvertEditValueEventArgs e)
        {

        }
        public void RestoreLayout(string name, bool IsRestoreFromCommon = false)
        {
            //FormHelper.RestoreChildControlSettings(this);
            RegistryTools.LoadChildSettings(Application.CompanyName + "\\" + Application.ProductName, this);
            var layout = this.layoutControl1 as DevExpress.XtraLayout.LayoutControl;
            McREAD.Utilities.CFunctions.RestoreLayoutFromXML(name.ToString() + "-" + this.Name.ToString(), ref layout, HomeFolder: Enterprise.Controls.Globals.SettingsFolder, IsRestoreFromCommon: IsRestoreFromCommon);
            this.xctlEntityType1.RestoreLayout(name);
        }
        public void SaveLayout(string name, bool IsSaveToCommon = false)
        {
            //FormHelper.SaveChildControlSettings(this);
            RegistryTools.SaveChildSettings(Application.CompanyName + "\\" + Application.ProductName, this);
            var layout = this.layoutControl1 as DevExpress.XtraLayout.LayoutControl;
            McREAD.Utilities.CFunctions.SaveLayoutToXML(name.ToString() + "-" + this.Name.ToString(), layout, HomeFolder: Enterprise.Controls.Globals.SettingsFolder, IsSaveToCommon: IsSaveToCommon);   
            this.xctlEntityType1.SaveLayout(name, IsSaveToCommon: IsSaveToCommon);
        }



        #region "OnEvent"

        private void xctlNameType1_OnCustomerSelectedEvent(object sender, EventArgs e)
        {
            this.Provider = null;
            this.Personnel = null;
            this.Contact = null;
            this.Customer = null;
            this.Member = null;
            this.Branch = null;
            this.Subsidiary = null;
            IsDRToContact = false;
            IsDRToPersonnel = false;
            IsDRToBranch = false;
            IsDRToMember = false;
            IsDRToSubsidiary = false;
            IsDRToSupplier = false;            
            IsDRToCustomer = true;

            if (sender != null)
            {
                xctlEntityType lok = sender as xctlEntityType;

                if (lok.CustomerId != null)
                {
                    this.Customer = null;

                    this.CustomerId = Convert.ToInt32(lok.CustomerId);
                    if (this.CustomerId > 0)
                    {
                        this.Customer = Customer.GetByCustomerId(Convert.ToInt32(lok.CustomerId));
                        if (Customer != null)
                        {
                            buyerAddress = null;

                            buyerAddress = ContactInfo.GetByContactInfoId(Convert.ToInt32(Customer.CustomerContactInfoId));
                            if (buyerAddress != null)
                                this.textEditAddress.Text = buyerAddress.Address1 + buyerAddress.Address2;
                            RaiseOnCustomerSelectedEvent();
                        }
                    }
                }
            }


        }

        private void xctlNameType1_OnContactSelectedEvent(object sender, EventArgs e)
        {
            this.Provider = null;
            this.Personnel = null;
            this.Contact = null;
            this.Customer = null;
            this.Member = null;
            this.Branch = null;
            this.Subsidiary = null;

            IsDRToContact = true;


            if (sender != null)
            {
                xctlEntityType lok = sender as xctlEntityType;

                if (lok.ContactId != null)
                {


                    this.Contact = Contact.GetByContactId(Convert.ToInt32(lok.ContactId));
                    if (Contact != null)
                    {
                        buyerAddress = null;

                        buyerAddress = ContactInfo.GetByContactInfoId(Convert.ToInt32(Contact.ContactInfoId));
                        if (buyerAddress != null)
                            this.textEditAddress.Text = buyerAddress.Address1 + buyerAddress.Address2;

                        RaiseOnContactSelectedEvent();
                    }

                }
            }
        }

        private void xctlNameType1_OnMemberSelectedEvent(object sender, EventArgs e)
        {
            this.Provider = null;
            this.Personnel = null;
            this.Contact = null;
            this.Customer = null;
            this.Member = null;
            this.Branch = null;
            this.Subsidiary = null;

            IsDRToMember = true;


            if (sender != null)
            {
                xctlEntityType lok = sender as xctlEntityType;

                if (lok.MemberId != null)
                {
                    this.Member = null;

                    this.Member = Member.GetByMemberId(Convert.ToInt32(lok.MemberId));
                    if (Member != null)
                    {
                        this.MemberId = Member.MemberId;
                        buyerAddress = null;

                        buyerAddress = ContactInfo.GetByContactInfoId(Convert.ToInt32(Member.ContactInfoId));
                        if (buyerAddress != null)
                            this.textEditAddress.Text = buyerAddress.Address1 + buyerAddress.Address2;

                        RaiseOnMemberSelectedEvent();
                    }
                }

            }
        }

        private void xctlNameType1_OnPersonnelSelectedEvent(object sender, EventArgs e)
        {
            this.Provider = null;
            this.Personnel = null;
            this.Contact = null;
            this.Customer = null;
            this.Member = null;
            this.Branch = null;
            this.Subsidiary = null;

            IsDRToPersonnel = true;

            if (sender != null)
            {
                xctlEntityType lok = sender as xctlEntityType;

                if (lok.PersonnelId != null)
                {

                    this.Personnel = Personnel.GetByPersonnelId(Convert.ToInt32(lok.PersonnelId));
                    if (Personnel != null)
                    {
                        buyerAddress = null;

                        buyerAddress = ContactInfo.GetByContactInfoId(Convert.ToInt32(Personnel.ContactInfoId));
                        if (buyerAddress != null)
                            this.textEditAddress.Text = buyerAddress.Address1 + buyerAddress.Address2;

                        RaiseOnPersonnelSelectedEvent();
                    }
                }

            }
        }

        public int MemberId { get; private set; }
        public int SubsidiaryAccountId { get; private set; }

        private ContactInfo buyerAddress = null;
        private int? _BranchId;

        //  private TextEdit textEditAddress;

        private void xctlNameType1_OnProviderSelectedEvent(object sender, EventArgs e)
        {
            this.Provider = null;
            this.Personnel = null;
            this.Contact = null;
            this.Customer = null;
            this.Member = null;
            this.Branch = null;
            this.Subsidiary = null;

            IsDRToSupplier = true;

            if (sender != null)
            {
                xctlEntityType lok = sender as xctlEntityType;

                if (lok.ProviderId != null)
                {
                    this.Provider = null;

                    this.Provider = Provider.GetByProviderId(Convert.ToInt32(lok.ProviderId));
                    if (Provider != null)
                    {
                        buyerAddress = null;

                        buyerAddress = ContactInfo.GetByContactInfoId(Convert.ToInt32(Provider.ContactInfoId));
                        //if (buyerAddress != null)
                        //    this.textEditAddress.Text = buyerAddress.Address1 + buyerAddress.Address2;
                        RaiseOnProviderSelectedEvent();
                    }

                }
            }
        }

        private void xctlNameType1_OnBranchSelectedEvent(object sender, EventArgs e)
        {
            this.Provider = null;
            this.Personnel = null;
            this.Contact = null;
            this.Customer = null;
            this.Member = null;
            this.Branch = null;
            this.Subsidiary = null;

            IsDRToBranch = true;

            if (sender != null)
            {
                xctlEntityType lok = sender as xctlEntityType;

                if (lok.BranchId != null)
                {
                    this.Branch = null;

                    this.BranchId = Convert.ToInt32(lok.BranchId);
                    this.Branch = Branch.GetByBranchId((int)this.BranchId);
                    if (Branch != null)
                    {
                        buyerAddress = null;

                        buyerAddress = ContactInfo.GetByContactInfoId(Convert.ToInt32(Branch.BranchContactInfoId));

                        if (buyerAddress != null)
                            this.textEditAddress.Text = buyerAddress.Address1 + buyerAddress.Address2;

                        RaiseOnBranchSelectedEvent();

                    }

                }
            }

        }


        private void xctlNameType1_OnSubsidiaryAccountSelectedEvent(object sender, EventArgs e)
        {
            this.Provider = null;
            this.Personnel = null;
            this.Contact = null;
            this.Customer = null;
            this.Member = null;
            this.Branch = null;

            this.IsDRToSubsidiary = true;

            if (sender != null)
            {
                xctlEntityType lok = sender as xctlEntityType;

                if (lok.SubsidiaryAccountId != null)
                {
                    this.Subsidiary = null;

                    this.Subsidiary = SubsidiaryAccount.GetBySubsidiaryAccountId(Convert.ToInt32(lok.SubsidiaryAccountId));
                    if (Subsidiary != null)
                    {
                        this.SubsidiaryAccountId = Subsidiary.SubsidiaryAccountId;
                        buyerAddress = null;

                        buyerAddress = ContactInfo.GetByContactInfoId(Convert.ToInt32(Subsidiary.ContactInfoId));
                        if (buyerAddress != null)
                            this.textEditAddress.Text = buyerAddress.Address1 + buyerAddress.Address2;
                        RaiseOnSubsidiarySelectedEvent();

                    }

                }
            }
        }

        #endregion "OnEvent"

        private void mcSearchLookUpEditCostCenter_AddNewValue(object sender, DevExpress.XtraEditors.Controls.AddNewValueEventArgs e)
        {
            xdlgCostCenter xdlg = new xdlgCostCenter();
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

        private void xctlJobOrderHeader_Load(object sender, EventArgs e)
        {
            if (!this.IsInDesignMode())
            {
                this.xctlEntityType1.SetDefaultNameClass("Customer");
                LoadCostCenter();
            }
        }

        public void LoadCostCenter()
        {
            if (string.IsNullOrEmpty(SelectedHostBranchIds))
            {
                this.xpDataViewCostCenter.WhereClause = "IsActive=1 AND HostBranchId=" + Globals.DefaultBranch.BranchId;
            }
            else
            {
                this.xpDataViewCostCenter.WhereClause = "IsActive = 1 AND HostBranchId IN (" + SelectedHostBranchIds +")";
            }
            this.mcSearchLookUpEditCostCenter.Properties.DataSource = this.xpDataViewCostCenter;


            this.xpDataViewCostCenter.LoadData();
            
        }

    }
}