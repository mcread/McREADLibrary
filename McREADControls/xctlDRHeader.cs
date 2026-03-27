
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Text;
using System.Windows.Forms;
using DevExpress.XtraEditors;
using DevExpress.Xpo;
using DevExpress.Xpo.DB;
using System.Configuration;
using Enterprise.Types.GeneratedTypes.XPO;
using Enterprise.Types.Generated.XPO.Coop;
using Enterprise.Controls.Helpers;
using McREAD.Utilities;
using Enterprise.Types.Generated.XPO.Database;
using Enterprise.Controls.DerivedClasses;
//using DevExpress.ExpressApp.Security.Strategy.PermissionMatrix;

namespace Enterprise.Controls
{
    public partial class xctlDRHeader : Enterprise.Controls.DerivedClasses.McControl
    {
        public xctlDRHeader()
        {
            InitializeComponent();

            // this.layoutControl.SetLayoutControlDefaultOptions();
            this.xctlEntityType1.SetControlBackColor((this.BackColor));

        }

        public delegate void OnWarehouseSelectedEventHandler(object sender, EventArgs e);

        // Declare the event.
        public event OnWarehouseSelectedEventHandler OnWarehouseSelectedEvent;

        // Wrap the event in a protected virtual method
        // to enable derived classes to raise the event.
        protected virtual void RaiseOnWarehouseSelectedEvent()
        {
            // Raise the event by using the () operator.
            if (OnWarehouseSelectedEvent != null)
                OnWarehouseSelectedEvent(this, new EventArgs());
        }

        // Declare the delegate (if using non-generic pattern).
        public delegate void OnDRHeaderUpdatedEventHandler(object sender, EventArgs e);

        // Declare the event.
        public event OnDRHeaderUpdatedEventHandler OnDRHeaderUpdatedEvent;

        // Wrap the event in a DRotected virtual method
        // to enable derived classes to raise the event.
        protected virtual void RaiseOnDRHeaderUpdatedEvent()
        {
            // Raise the event by using the () operator.
            if (OnDRHeaderUpdatedEvent != null)
                OnDRHeaderUpdatedEvent(this, new EventArgs());
        }

        // Declare the delegate (if using non-generic pattern).
        public delegate void OnPurchaseReturnUpdatedEventHandler(object sender, EventArgs e);

        // Declare the event.
        public event OnPurchaseReturnUpdatedEventHandler OnPurchaseReturnUpdatedEvent;

        // Wrap the event in a DRotected virtual method
        // to enable derived classes to raise the event.
        protected virtual void RaiseOnPurchaseReturnUpdatedEvent()
        {
            // Raise the event by using the () operator.
            if (OnPurchaseReturnUpdatedEvent != null)
                OnPurchaseReturnUpdatedEvent(this, new EventArgs());
        }


        // Declare the delegate (if using non-generic pattern).
        public delegate void OnSRRUpdatedEventHandler(object sender, EventArgs e);

        // Declare the event.
        public event OnSRRUpdatedEventHandler OnSRRUpdatedEvent;

        // Wrap the event in a DRotected virtual method
        // to enable derived classes to raise the event.
        protected virtual void RaiseOnSRRUpdatedEvent()
        {
            // Raise the event by using the () operator.
            if (OnSRRUpdatedEvent != null)
                OnSRRUpdatedEvent(this, new EventArgs());
        }

        // Declare the delegate (if using non-generic pattern).
        public delegate void OnSalesOrderSelectedEventHandler(object sender, EventArgs e);

        // Declare the event.
        public event OnSalesOrderSelectedEventHandler OnSalesOrderSelectedEvent;

        // Wrap the event in a DRotected virtual method
        // to enable derived classes to raise the event.
        protected virtual void RaiseOnSalesOrderSelectedEvent()
        {
            // Raise the event by using the () operator.
            if (OnSalesOrderSelectedEvent != null)
                OnSalesOrderSelectedEvent(this, new EventArgs());
        }

        // Declare the delegate (if using non-generic pattern).
        public delegate void OnDeliveryReceiptSelectedEventHandler(object sender, EventArgs e);

        // Declare the event.
        public event OnDeliveryReceiptSelectedEventHandler OnDeliveryReceiptSelectedEvent;

        // Wrap the event in a DRotected virtual method
        // to enable derived classes to raise the event.
        protected virtual void RaiseOnDeliveryReceiptSelectedEvent()
        {
            // Raise the event by using the () operator.
            if (OnDeliveryReceiptSelectedEvent != null)
                OnDeliveryReceiptSelectedEvent(this, new EventArgs());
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
        public delegate void OnSubsidiarySelectedEventHandler(object sender, EventArgs e);

        // Declare the event.
        public event OnSubsidiarySelectedEventHandler OnSubsidiarySelectedEvent;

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

        // Declare the delegate (if using non-generic pattern).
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

        // Declare the delegate (if using non-generic pattern).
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





        // Wrap the event in a protected virtual method
        // to enable derived classes to raise the event.
        protected virtual void RaiseOnSubsidiarySelectedEvent()
        {
            // Raise the event by using the () operator.
            if (OnSubsidiarySelectedEvent != null)
                OnSubsidiarySelectedEvent(this, new EventArgs());
        }

        // Declare the delegate (if using non-generic pattern).
        public delegate void OnSalesTransactionActivatedEventHandler(object sender, EventArgs e);

        // Declare the event.
        public event OnSalesTransactionActivatedEventHandler OnSalesTransactionActivatedEvent;

        // Wrap the event in a protected virtual method
        // to enable derived classes to raise the event.
        protected virtual void RaiseOnSalesTransactionActivatedEvent()
        {
            // Raise the event by using the () operator.
            if (OnSalesTransactionActivatedEvent != null)
                OnSalesTransactionActivatedEvent(this, new EventArgs());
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
        public delegate void OnJobOrderSelectedEventHandler(object sender, EventArgs e);

        // Declare the event.
        public event OnJobOrderSelectedEventHandler OnJobOrderSelectedEvent;

        // Wrap the event in a DRotected virtual method
        // to enable derived classes to raise the event.
        protected virtual void RaiseOnJobOrderSelectedEvent()
        {
            // Raise the event by using the () operator.
            if (OnJobOrderSelectedEvent != null)
                OnJobOrderSelectedEvent(this, new EventArgs());
        }


        public delegate void OnPurchaseRequestSelectedEventHandler(object sender, EventArgs e);

        // Declare the event.
        public event OnPurchaseRequestSelectedEventHandler OnPurchaseRequestSelectedEvent;

        // Wrap the event in a protected virtual method
        // to enable derived classes to raise the event.
        protected virtual void RaiseOnPurchaseRequestSelectedEvent()
        {
            // Raise the event by using the () operator.
            if (OnPurchaseRequestSelectedEvent != null)
                OnPurchaseRequestSelectedEvent(this, arg);
        }


        public delegate void OnIssuanceTypeSelectedEventHandler(object sender, EventArgs e);

        // Declare the event.
        public event OnIssuanceTypeSelectedEventHandler OnIssuanceTypeSelectedEvent;

        // Wrap the event in a protected virtual method
        // to enable derived classes to raise the event.
        protected virtual void RaiseOnIssuanceTypeSelectedEvent()
        {
            // Raise the event by using the () operator.
            if (OnIssuanceTypeSelectedEvent != null)
                OnIssuanceTypeSelectedEvent(this, arg);
        }


        // Declare the delegate (if using non-generic pattern).
        public delegate void OnIsDoNotUpdateInventorySelectedEventHandler(object sender, UpdateInventoryEventArgs e);

        // Declare the event.
        public event OnIsDoNotUpdateInventorySelectedEventHandler OnIsDoNotUpdateInventorySelectedEvent;

        UpdateInventoryEventArgs updateInventoryEventArg = null;

        // Wrap the event in a protected virtual method
        // to enable derived classes to raise the event.
        protected virtual void RaiseOnIsDoNotUpdateInventorySelectedEvent()
        {
            // Raise the event by using the () operator.
            if (OnIsDoNotUpdateInventorySelectedEvent != null)
                OnIsDoNotUpdateInventorySelectedEvent(this, updateInventoryEventArg);
        }


        // Fields...
        private TransactionLog _TransactionLog;
        private Personnel _LoggedUser;
        private Nullable<int> _DRdBy;
        private Nullable<int> _DeliveryTypeId;
        private Delivery _Delivery;
        private DocumentLog _Document;
        private string _DocNo;
        private string _DocumentCode;
        private string _Remarks;
        private int _DeliveryId;
        private DateTime _TransactionDate;
        private string _DRToName;
     

        public int WarehouseID
        {
            get;
            set;
        }

        public int? DestinationWarehouseId
        {
            get;

            set;
        }

        public void LoadWarehouse()
        {
            this.xpDataViewWarehouse1.LoadData();
        }
        public DocumentLog Document
        {
            get { return _Document; }
            set { _Document = value; }
        }

        public DocumentInfoView DRDocInfo
        {
            get;
            set;
        }

        public DocumentInfoView PurchaseReturnDocInfoLog
        {
            get;
            set;
        }


        public string Remarks
        {
            get { return _Remarks; }
            set
            {
                _Remarks = value;
            }
        }

        public int StockDeliveryId
        {
            get { return _DeliveryId; }
            set
            {
                _DeliveryId = value;
            }
        }

        public DateTime TransactionDate
        {
            get { return _TransactionDate; }
            set { _TransactionDate = value; }
        }

        public string DRToName
        {
            get { return _DRToName; }
            set
            {
                _DRToName = value;
            }
        }

        #region "destination entity"

        private Nullable<int> _ProviderId;
        private Nullable<int> _PersonnelId;
        private Nullable<int> _ContactId;
        private Nullable<int> _CustomerId;
        private bool _IsDRToPersonnel;
        private bool _IsDRToSupplier;
        private bool _IsDRToCustomer;
        private bool _IsDRToContact;
        private bool _IsDRToBranch;
        private bool _IsDRToMember;
        private bool _IsDRToClient;
        private bool _IsDRToSubsidiary;
        private int? _HostBranchId;
        private bool _IsDRToDepartment;
        private bool _IsDRToDivision;
        private bool _IsDRToSection;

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

        public int? ClientId
        { get; set; }

        public Nullable<int> CustomerId
        {
            get { return _CustomerId; }
            set
            {
                _CustomerId = value;
            }
        }

        public int? CostCenterId
        {
            get;
            set;
        }
        public int? BranchId { get; set; }
        public int? MemberId { get; set; }
        public int? DepartmentId { get; set; }
        public int? DivisionId { get; set; }
        public int? SectionId { get; set; }

        public int? SubsidiaryAccountId { get; set; }

           public bool IsDRToBranch
        {
            get { 
                return _IsDRToBranch;
            }
            set
            {
                _IsDRToBranch = value;
                _IsDRToContact = false;
                _IsDRToCustomer = false;
                _IsDRToPersonnel = false;
                _IsDRToSupplier = false;
                _IsDRToClient = false;
                _IsDRToMember = false;
                _IsDRToSubsidiary = false;
                _IsDRToDepartment = false;
                _IsDRToDivision = false;   
                _IsDRToSection = false;
                this.radioGroupDRDocType.EditValue = false;
            }
        }
        public bool IsDRToMember
        {
            get { return _IsDRToMember; }
            set
            {
                _IsDRToBranch = false;
                _IsDRToContact = false;
                _IsDRToCustomer = false;
                _IsDRToPersonnel = false;
                _IsDRToSupplier = false;
                _IsDRToClient = false;
                _IsDRToMember = value;
                _IsDRToSubsidiary = false;
                _IsDRToDepartment = false;
                _IsDRToDivision = false;
                _IsDRToSection = false;
            }
        }
        public bool IsDRToContact
        {
            get { return _IsDRToContact; }
            set
            {
                _IsDRToBranch = false;
                _IsDRToContact = value;
                _IsDRToCustomer = false;
                _IsDRToPersonnel = false;
                _IsDRToSupplier = false;
                _IsDRToClient = false;
                _IsDRToMember = false;
                _IsDRToSubsidiary = false;
                _IsDRToDepartment = false;
                _IsDRToDivision = false;
                _IsDRToSection = false;
            }
        }
        public bool IsDRToCustomer
        {
            get { return _IsDRToCustomer; }
            set
            {
                _IsDRToBranch = false;
                _IsDRToCustomer = value;
                _IsDRToContact = false;
                _IsDRToPersonnel = false;
                _IsDRToSupplier = false;
                _IsDRToClient = false;
                _IsDRToMember = false;
                _IsDRToSubsidiary = false;
                _IsDRToDepartment = false;
                _IsDRToDivision = false;
                _IsDRToSection = false;
            }
        }


        public bool IsDRToSupplier
        {
            get { return _IsDRToSupplier; }
            set
            {
                _IsDRToSupplier = value;
                _IsDRToContact = false;
                _IsDRToCustomer = false;
                _IsDRToPersonnel = false;
                _IsDRToBranch = false;
                _IsDRToClient = false;
                _IsDRToMember = false;
                _IsDRToSubsidiary = false;
                _IsDRToDepartment = false;
                _IsDRToDivision = false;
                _IsDRToSection = false;
            }
        }

        public bool IsDRToSubsidiary
        {
            get { return _IsDRToSubsidiary; }
            set
            {
                _IsDRToSupplier = false;
                _IsDRToContact = false;
                _IsDRToCustomer = false;
                _IsDRToPersonnel = false;
                _IsDRToBranch = false;
                _IsDRToClient = false;
                _IsDRToMember = false;
                _IsDRToSubsidiary = value;
                _IsDRToDepartment = false;
                _IsDRToDivision = false;
                _IsDRToSection = false;
            }
        }
        public bool IsDRToPersonnel
        {
            get { return _IsDRToPersonnel; }
            set
            {
                _IsDRToPersonnel = value;
                _IsDRToContact = false;
                _IsDRToCustomer = false;
                _IsDRToSupplier = false;
                _IsDRToBranch = false;
                _IsDRToClient = false;
                _IsDRToMember = false;
                _IsDRToSubsidiary = false;
                _IsDRToDepartment = false;
                _IsDRToDivision = false;
                _IsDRToSection = false;
            }
        }
        public bool IsDRToClient
        {
            get { return _IsDRToClient; }
            set
            {
                _IsDRToPersonnel = false;
                _IsDRToContact = false;
                _IsDRToCustomer = false;
                _IsDRToSupplier = false;
                _IsDRToBranch = false;
                _IsDRToClient = value;
                _IsDRToMember = false;
                _IsDRToSubsidiary = false;
                _IsDRToDepartment = false;
                _IsDRToDivision = false;
                _IsDRToSection = false;
            }
        }

        public bool IsDRToDepartment
        {
            get { return _IsDRToDepartment; }
            set
            {
                _IsDRToPersonnel = false;
                _IsDRToContact = false;
                _IsDRToCustomer = false;
                _IsDRToSupplier = false;
                _IsDRToBranch = false;
                _IsDRToClient = false;
                _IsDRToMember = false;
                _IsDRToSubsidiary = false;
                _IsDRToDepartment = value;
                _IsDRToDivision = false;
                _IsDRToSection = false;
            }
        }

        public bool IsDRToDivision
        {
            get { return _IsDRToDivision; }
            set
            {
                _IsDRToPersonnel = false;
                _IsDRToContact = false;
                _IsDRToCustomer = false;
                _IsDRToSupplier = false;
                _IsDRToBranch = false;
                _IsDRToClient = false;
                _IsDRToMember = false;
                _IsDRToSubsidiary = false;
                _IsDRToDepartment = false;
                _IsDRToDivision = value;
                _IsDRToSection = false;
            }
        }

        public bool IsDRToSection
        {
            get { return _IsDRToSection; }
            set
            {
                _IsDRToPersonnel = false;
                _IsDRToContact = false;
                _IsDRToCustomer = false;
                _IsDRToSupplier = false;
                _IsDRToBranch = false;
                _IsDRToClient = false;
                _IsDRToMember = false;
                _IsDRToSubsidiary = false;
                _IsDRToDepartment = false;
                _IsDRToDivision = false;
                _IsDRToSection = value;
            }
        }

        #endregion "destination entity"


        public int? HostBranchId
        {
            get { return _HostBranchId; }
            set
            {
                _HostBranchId = value;
            }
        }



        public int? DestinationBranchId
        {
            get;
            set;
        }

        public Nullable<int> DeliveryTypeId
        {
            get { return _DeliveryTypeId; }
            set
            {
                _DeliveryTypeId = value;
            }
        }


        public Nullable<int> DRdBy
        {
            get { return _DRdBy; }
            set
            {
                _DRdBy = value;
            }
        }


        public string DocumentCode
        {
            get { return _DocumentCode; }
            set
            {
                _DocumentCode = value;
            }
        }

        public string DocNo
        {
            get { return _DocNo; }
            set
            {
                _DocNo = value;
            }
        }


        public TransactionLog TransactionLog
        {
            get { return _TransactionLog; }
            set { _TransactionLog = value; }
        }

        public Personnel LoggedUser
        {
            get { return _LoggedUser; }
            set { _LoggedUser = value; }
        }

        public Delivery Delivery
        {
            get { return _Delivery; }
            set { _Delivery = value; }
        }

        public JobOrder JobOrder
        {
            get;
            set;
        }


        PurchaseReturn _PurchaseReturn;

        public PurchaseReturn PurchaseReturn
        {
            get { return _PurchaseReturn; }
            set { _PurchaseReturn = value; }
        }


        public Branch Branch
        { get; set; }


        public bool IsDelivery
        { get; set; }

        private void textEditName_Click(object sender, EventArgs e)
        {

        }

        public StockRequest StockRequest
        {
            get;
            set;
        }

        public bool IsEditMode
        {
            get;
            set;
        }


        public bool IsEditingDone
        {
            get;
            set;
        }

        public Customer Customer { get; private set; }

        public Client Client { get; private set; }
        public Contact Contact { get; private set; }
        public Personnel Personnel { get; private set; }
        public Enterprise.Types.Generated.XPO.Coop.Member Member { get; private set; }
        public Provider Provider { get; private set; }
        public SubsidiaryAccount Subsidiary { get; private set; }

        public Department Department { get; set; }
        public Division Division { get; set; }
        public Section Section { get; set; }

        public void ShowDRToDialog()
        {
            if (IsDRToContact && this.ContactId == null)
            {
                xdlgContacts xdlg = new xdlgContacts();
                xdlg.ShowDialog();
                if (xdlg.DialogResult == DialogResult.OK)
                {
                    this.ContactId = xdlg.ContactId;
                    this.DRToName = xdlg.ContactName;
                    this.IsDRToContact = true;
                    this.Contact = Contact.GetByContactId((int)this.ContactId);
                    RaiseOnContactSelectedEvent();
                }
            }
            if (IsDRToCustomer && this.CustomerId == null)
            {
                xdlgCustomers xdlg = new xdlgCustomers();
                xdlg.ShowDialog();
                if (xdlg.DialogResult == DialogResult.OK)
                {
                    this.CustomerId = xdlg.CustomerId;
                    this.DRToName = xdlg.CustomerName;
                    this.IsDRToCustomer = true;
                    this.Customer = Customer.GetByCustomerId((int)this.CustomerId);
                    RaiseOnCustomerSelectedEvent();
                }
            }
            if (IsDRToPersonnel && this.PersonnelId == null)
            {
                xDlgPersonnel xdlg = new xDlgPersonnel();
                xdlg.ShowDialog();
                if (xdlg.DialogResult == DialogResult.OK)
                {
                    this.PersonnelId = xdlg.PersonnelId;
                    this.DRToName = xdlg.PersonName;
                    this.IsDRToPersonnel = true;
                    this.Personnel = Personnel.GetByPersonnelId((int)this.PersonnelId);
                    RaiseOnPersonnelSelectedEvent();
                }
            }
            if (IsDRToSupplier && this.ProviderId == null)
            {
                xdlgProviders xdlg = new xdlgProviders();
                xdlg.ShowDialog();
                if (xdlg.DialogResult == DialogResult.OK)
                {
                    this.ProviderId = xdlg.ProviderId;
                    this.DRToName = xdlg.ProviderName;
                    this.IsDRToSupplier = true;
                    this.Provider = Provider.GetByProviderId((int)this.ProviderId);
                    RaiseOnProviderSelectedEvent();
                }
            }
            if (IsDRToBranch && this.BranchId == null)
            {
                xdlgBranch xdlg = new xdlgBranch();
                xdlg.ShowDialog();
                if (xdlg.DialogResult == DialogResult.OK)
                {
                    this.BranchId = xdlg.BranchId;
                    this.DRToName = xdlg.branch.BranchName;
                    this._IsDRToBranch = true;
                    this.Branch = Branch.GetByBranchId((int)xdlg.BranchId);
                    if (this.Branch != null)
                        if (!IsDelivery)
                        {
                            this.lookUpEditWarehouse.EditValue = Branch.WarehouseId;
                            this.WarehouseID = Branch.WarehouseId;
                            this.LoadStockRequest(true, this.Branch.BranchId);
                            RaiseOnWarehouseSelectedEvent();
                        }
                        else
                            RaiseOnBranchSelectedEvent();
                }
            }
            this.textEditName.EditValue = this.DRToName;

        }

        private void dateEditTransactionDate_EditValueChanged(object sender, EventArgs e)
        {
            this.TransactionDate = Convert.ToDateTime(this.dateEditTransactionDate.EditValue);
            RaiseOnTransactionDateChangedEvent();
        }

        private void lookUpEditDRType_EditValueChanged(object sender, EventArgs e)
        {
            this.DeliveryTypeId = Convert.ToInt32(this.lookUpEditDRType.EditValue);
            if (this.DeliveryTypeId == Convert.ToInt32(Enterprise.Controls.StockInventoryMovementMode.CashPurchase) || this.DeliveryTypeId == Convert.ToInt32(Enterprise.Controls.StockInventoryMovementMode.CreditPurchase))
            {
                RaiseOnSalesTransactionActivatedEvent();
            }

            RaiseOnIssuanceTypeSelectedEvent();
        }

        private void textEditName_DoubleClick(object sender, EventArgs e)
        {
            // IsDRToBranch = true;
            ShowDRToDialog();
        }

        public void SetDefaultBranch(int branch = 0)
        {
            if (branch == 0)
            {
                this.HostBranchId = Globals.DefaultBranch.BranchId;
                this.DRToName = Globals.DefaultBranch.BranchName;
                this.textEditName.Text = this.DRToName;
                this.Branch = Globals.DefaultBranch;
                if (this.Branch != null)
                    if (!IsDelivery)
                    {
                        this.lookUpEditWarehouse.EditValue = Branch.WarehouseId;
                        this.WarehouseID = Branch.WarehouseId;
                        this.LoadStockRequest(true, this.Branch.BranchId);
                        RaiseOnWarehouseSelectedEvent();
                    }
            }
            else
            {


            }
        }
        private void radioGroupNameClass_EditValueChanged(object sender, EventArgs e)
        {
            if (radioGroupNameClass.EditValue.ToString() == "customer")
            {
                IsDRToCustomer = true;
                this.DocCode = Enterprise.Controls.DocumentTypeCodes.CommercialDeliveryReceiptDocumentCode;

            }
            //if (radioGroupNameClass.EditValue.ToString() == "contact")
            //    IsDRToContact = true;
            //if (radioGroupNameClass.EditValue.ToString() == "personnel")
            //    IsDRToPersonnel = true;
            //if (radioGroupNameClass.EditValue.ToString() == "provider")
            //    IsDRToSupplier = true;
            //if (radioGroupNameClass.EditValue.ToString() == "branch")
            //    IsDRToBranch = true;

            this.GetNextDocNo();
            ShowDRToDialog();


        }

        public Delivery SaveDRHeader(string action = "DR Entry", Session session = null)
        {
            if (session == null)
                session = new Session();

            if (this.Delivery != null)
            {
                this.Document = DocumentLog.GetByDocumentId((int)this.Delivery.DocumentId);
                this.DRDocInfo = DocumentInfoView.GetByDocumentId((int)this.Delivery.DocumentId);
            }
            else
                this.Document = new DocumentLog(session);

            this.TransactionLog = new TransactionLog(session);

          

            if (this.Delivery == null)
            {
                this.Delivery = new Delivery(session);
                this.LoggedUser = this.Tag as Personnel;

                // this.Delivery.DocumentId = this.Document.GetNextDocNo(this.DocumentCode, Globals.LoggedPersonnel, this.TransactionDate, Globals.DefaultBranch.BranchId, session, ForcedDocNo: this.textEditDocNo.Properties.NullText); this.DocumentId = docLog.GetNextDocNo(this.DocCode, Convert.ToInt32(Globals.LoggedPersonnel.PersonnelId), this.TransactionDate, Convert.ToInt32(branchId), session, currentSeries, ForcedDocNo: forcedDocNo); this.DocumentId = docLog.GetNextDocNo(this.DocCode, Convert.ToInt32(Globals.LoggedPersonnel.PersonnelId), this.TransactionDate, Convert.ToInt32(branchId), session, currentSeries, ForcedDocNo: forcedDocNo);
                // this.Delivery.DocumentId = this.Document.GetNextDocNo(this.DocCode, Convert.ToInt32(Globals.LoggedPersonnel.PersonnelId), this.TransactionDate, Convert.ToInt32(Enterprise.Controls.Globals.DefaultBranch.BranchId), session, currentSeries, ForcedDocNo: this.textEditDocNo.Properties.NullText);
                this.Delivery.DocumentId = this.Document.GetNextDocNo(this.DocCode, Convert.ToInt32(Globals.LoggedPersonnel.PersonnelId), Convert.ToDateTime(this.dateEditTransactionDate.EditValue), Convert.ToInt32(Globals.DefaultBranch.BranchId), session, currentSeries, lastDocReference: this.textEditReferenceDoc.EditValue == null ? null : this.textEditReferenceDoc.EditValue.ToString(), DocReference2: this.textEditBuyerReferenceDoc.EditValue == null ? null : this.textEditBuyerReferenceDoc.EditValue== null ? this.textEditReferenceDoc.EditValue.ToString() : this.textEditBuyerReferenceDoc.EditValue.ToString());

                this.DRDocInfo = DocumentInfoView.GetByDocumentId((int)this.Delivery.DocumentId);

            }
            else
            {
                var docLog = DocumentLog.GetByDocumentId(this.Delivery.DocumentId, session);
                bool isDocModified = false;
                if (docLog != null)
                {
                    if (this.textEditReferenceDoc.EditValue != null)
                    {
                        docLog.ReferenceDoc = this.textEditReferenceDoc.EditValue.ToString();
                        isDocModified = true;
                    }
                    if (this.textEditBuyerReferenceDoc.EditValue != null)
                    {
                        docLog.ReferenceDoc2 = this.textEditBuyerReferenceDoc.EditValue.ToString();
                        isDocModified = true;
                    }

                    if (docLog.TransactionDate != this.TransactionDate)
                    {
                        docLog.TransactionDate = this.TransactionDate;
                        isDocModified = true;
                    }

                    if (isDocModified)
                    {
                        docLog.Save();
                        docLog.Reload();
                    }
                    this.DRDocInfo = DocumentInfoView.GetByDocumentId((int)this.Delivery.DocumentId);

                }
            }

            if (this.DeliveryTypeId == Convert.ToInt32(Enterprise.Controls.StockInventoryMovementMode.PurchaseReturn))
            {
                if (!IsEditMode)
                {
                    this.PurchaseReturn = new PurchaseReturn(session);
                    //this.LoggedUser = this.Tag as Personnel;

                    // this.Delivery.DocumentId = this.Document.GetNextDocNo(this.DocumentCode, Globals.LoggedPersonnel, this.TransactionDate, Globals.DefaultBranch.BranchId, session, ForcedDocNo: this.textEditDocNo.Properties.NullText); this.DocumentId = docLog.GetNextDocNo(this.DocCode, Convert.ToInt32(Globals.LoggedPersonnel.PersonnelId), this.TransactionDate, Convert.ToInt32(branchId), session, currentSeries, ForcedDocNo: forcedDocNo); this.DocumentId = docLog.GetNextDocNo(this.DocCode, Convert.ToInt32(Globals.LoggedPersonnel.PersonnelId), this.TransactionDate, Convert.ToInt32(branchId), session, currentSeries, ForcedDocNo: forcedDocNo);
                    // this.Delivery.DocumentId = this.Document.GetNextDocNo(this.DocCode, Convert.ToInt32(Globals.LoggedPersonnel.PersonnelId), this.TransactionDate, Convert.ToInt32(Enterprise.Controls.Globals.DefaultBranch.BranchId), session, currentSeries, ForcedDocNo: this.textEditDocNo.Properties.NullText);
                    this.PurchaseReturn.DocumentId = this.Document.GetNextDocNo(Enterprise.Controls.DocumentTypeCodes.PurchaseReturnDocumentCode, Convert.ToInt32(Globals.LoggedPersonnel.PersonnelId), Convert.ToDateTime(this.dateEditTransactionDate.EditValue), Convert.ToInt32(Globals.DefaultBranch.BranchId), session, currentSeries, lastDocReference: this.textEditReferenceDoc.EditValue == null ? null : this.textEditReferenceDoc.EditValue.ToString(), DocReference2: this.textEditBuyerReferenceDoc.EditValue == null ? null : this.textEditBuyerReferenceDoc.EditValue.ToString());
                }
                this.PurchaseReturnDocInfoLog = DocumentInfoView.GetByDocumentId((int)this.PurchaseReturn.DocumentId);

                if (IsDRToContact)
                    this.PurchaseReturn.ContactId = this.ContactId;
                if (IsDRToCustomer)
                    this.PurchaseReturn.CustomerId = this.CustomerId;
                if (IsDRToPersonnel)
                    this.PurchaseReturn.PersonnelId = this.PersonnelId;
                if (IsDRToSupplier)
                    this.PurchaseReturn.ProviderId = this.ProviderId;
                if (IsDRToBranch)
                {
                    this.PurchaseReturn.BranchId = this.BranchId;
                    //this.PurchaseReturn.IsDelivered = false;
                    //this.PurchaseReturn.IsInTransit = true;
                    this.PurchaseReturn.Status = Convert.ToByte(Enterprise.Controls.Globals.ItemStatus.InTransit);
                  
                }



                this.PurchaseReturn.TransactionDate = this.TransactionDate;

                this.PurchaseReturn.Remarks = this.Remarks;

                this.TransactionLog.GetTransactionLogId(Convert.ToInt32(Globals.LoggedPersonnel.PersonnelId), Convert.ToDateTime(this.dateEditTransactionDate.EditValue), this.Document.DocNo + ", " + Convert.ToString(this.DRToName), "Pur-Ret",hostBranch: Globals.DefaultBranch, MACAddress: Enterprise.Controls.Globals.System_MAC_Address, documentId: DRDocInfo.DocumentId);


                this.PurchaseReturn.TransactionId = this.TransactionLog.TransactionId;
                this.PurchaseReturn.HostBranchId = Enterprise.Controls.Globals.DefaultBranch.BranchId;
                if (this.lookUpEditCostCenter.EditValue != null)
                    if (!string.IsNullOrEmpty(this.lookUpEditCostCenter.EditValue.ToString()))
                        this.PurchaseReturn.CostCenterId = Convert.ToInt32(this.lookUpEditCostCenter.EditValue);

                this.PurchaseReturn.Save();
                this.PurchaseReturn.Reload();

            }

            if (IsEditMode)
                this.TransactionLog.GetTransactionLogId(Convert.ToInt32(Globals.LoggedPersonnel.PersonnelId), Convert.ToDateTime(this.dateEditTransactionDate.EditValue), this.Document.DocNo + ", " + Convert.ToString(this.DRToName), "Edit-DR", hostBranch: Globals.DefaultBranch, MACAddress: Enterprise.Controls.Globals.System_MAC_Address, documentId: DRDocInfo.DocumentId);
            else
                this.TransactionLog.GetTransactionLogId(Convert.ToInt32(Globals.LoggedPersonnel.PersonnelId), Convert.ToDateTime(this.dateEditTransactionDate.EditValue), this.DRDocInfo.DocNo + ", " + Convert.ToString(this.DRToName), action, hostBranch: Globals.DefaultBranch, MACAddress: Enterprise.Controls.Globals.System_MAC_Address, documentId: DRDocInfo.DocumentId);

            //  this.Delivery.TransactionId = this.TransactionLog.TransactionId;
            if (IsDRToContact)
                this.Delivery.ContactId = this.ContactId;
            if (IsDRToCustomer)
            {
                if (this.CustomerId != null)
                    this.Delivery.CustomerId = this.CustomerId;
                else
                    this.Delivery.CustomerId = Enterprise.Controls.Globals.CompanyAccountSetup.DefaultCustomerId;
            }
            if (IsDRToPersonnel)
                this.Delivery.PersonnelId = this.PersonnelId;
            if (IsDRToSupplier)
                this.Delivery.ProviderId = this.ProviderId;
           
            if (IsDRToBranch)
            {
                this.Delivery.BranchId = this.BranchId;
                this.Delivery.IsDelivered = false;
                this.Delivery.IsInTransit = true;
                this.Delivery.Status = Convert.ToByte(Enterprise.Controls.Globals.ItemStatus.InTransit);

                Branch destinationBranch = null;
                if (this.Delivery.BranchId != null)
                {
                    destinationBranch = Branch.GetByBranchId((int)this.Delivery.BranchId, session);
                    this.Delivery.DestinationBranchId = this.BranchId;
                    this.Delivery.DestinationWarehouseId = destinationBranch.WarehouseId;
                }
                if (this.StockRequest != null)
                {
                    this.Delivery.StockRequestId = this.StockRequest.StockRequestId;
                    this.StockRequest.IsInTransit = true;
                    this.StockRequest.Status = Convert.ToByte(Enterprise.Controls.Globals.ItemStatus.InTransit);
                    this.StockRequest.Save();
                    this.StockRequest.Reload();
                }

                if (this.PurchaseReturn != null)
                {
                    this.Delivery.PurchaseReturnId = this.PurchaseReturn.PurchaseReturnId;
                }
            }
            else
                this.Delivery.IsDelivered = false;



            this.Delivery.DeliveryDate = this.TransactionDate;

            if (this.DeliveryTypeId != 0)
                this.Delivery.IssuanceTypeId = this.DeliveryTypeId;

            this.Delivery.ConsigneeName = this.textEditName.EditValue.ToString();

            //if (this.By != null)
            //    this.Delivery.StockDRdBy = this.DRdBy;
            //else
            //    this.Delivery.StockDRdBy = Globals.LoggedPersonnel.PersonnelId;

            this.Delivery.Remarks = this.Remarks;
            this.Delivery.TransactionId = this.TransactionLog.TransactionId;
            //this.Delivery.BranchId = this.BranchId;
            this.Delivery.HostBranchId = Enterprise.Controls.Globals.DefaultBranch.BranchId;
       
            if (this.lookUpEditCostCenter.EditValue != null)
                if (!string.IsNullOrEmpty(this.lookUpEditCostCenter.EditValue.ToString()))
                    this.Delivery.CostCenterId = Convert.ToInt32(this.lookUpEditCostCenter.EditValue);

            this.Delivery.Save();
            this.Delivery.Reload();
       
            if (this.JobOrder != null)
            {
                this.JobOrder.UpdateDeliveryDocumentIds(this.Delivery.DocumentId, isRemove: false);
            }
            this.textEditDocNo.EditValue = DocumentInfoView.GetByDocumentId(this.Document.DocumentId).DocNo;

            this.IsEditingDone = true;
            RaiseOnDRHeaderUpdatedEvent();

            return this.Delivery;

        }


        public PurchaseReturn SavePurchaserReturn(string action = "PurchaesReturn Entry", Session session = null)
        {
            if (session == null)
                session = new Session();
            if (this.PurchaseReturn != null)
            {
                this.Document = DocumentLog.GetByDocumentId((int)this.PurchaseReturn.DocumentId);
                this.DRDocInfo = DocumentInfoView.GetByDocumentId((int)this.PurchaseReturn.DocumentId);
            }
            else
                this.Document = new DocumentLog(session);

            this.TransactionLog = new TransactionLog(session);
            if (this.PurchaseReturn == null)
            {
                this.PurchaseReturn = new PurchaseReturn(session);
                this.LoggedUser = this.Tag as Personnel;

                // this.PurchaseReturn.DocumentId = this.Document.GetNextDocNo(this.DocumentCode, Globals.LoggedPersonnel, this.TransactionDate, Globals.DefaultBranch.BranchId, session, ForcedDocNo: this.textEditDocNo.Properties.NullText); this.DocumentId = docLog.GetNextDocNo(this.DocCode, Convert.ToInt32(Globals.LoggedPersonnel.PersonnelId), this.TransactionDate, Convert.ToInt32(branchId), session, currentSeries, ForcedDocNo: forcedDocNo); this.DocumentId = docLog.GetNextDocNo(this.DocCode, Convert.ToInt32(Globals.LoggedPersonnel.PersonnelId), this.TransactionDate, Convert.ToInt32(branchId), session, currentSeries, ForcedDocNo: forcedDocNo);
                // this.PurchaseReturn.DocumentId = this.Document.GetNextDocNo(this.DocCode, Convert.ToInt32(Globals.LoggedPersonnel.PersonnelId), this.TransactionDate, Convert.ToInt32(Enterprise.Controls.Globals.DefaultBranch.BranchId), session, currentSeries, ForcedDocNo: this.textEditDocNo.Properties.NullText);
                this.PurchaseReturn.DocumentId = this.Document.GetNextDocNo(this.DocCode, Convert.ToInt32(Globals.LoggedPersonnel.PersonnelId), Convert.ToDateTime(this.dateEditTransactionDate.EditValue), Convert.ToInt32(Globals.DefaultBranch.BranchId), session, currentSeries, lastDocReference: this.textEditReferenceDoc.EditValue == null ? null : this.textEditReferenceDoc.EditValue.ToString(), DocReference2: this.textEditBuyerReferenceDoc.EditValue == null ? null : this.textEditBuyerReferenceDoc.EditValue.ToString());

                this.DRDocInfo = DocumentInfoView.GetByDocumentId((int)this.PurchaseReturn.DocumentId);
            }
            else
            {
                var docLog = DocumentLog.GetByDocumentId(this.PurchaseReturn.DocumentId, session);
                bool isDocModified = false;
                if (docLog != null)
                {
                    if (this.textEditReferenceDoc.EditValue != null)
                    {
                        docLog.ReferenceDoc = this.textEditReferenceDoc.EditValue.ToString();
                        isDocModified = true;
                    }
                    if (docLog.TransactionDate != this.TransactionDate)
                    {
                        docLog.TransactionDate = this.TransactionDate;
                        isDocModified = true;
                    }

                    if (isDocModified)
                    {
                        docLog.Save();
                        docLog.Reload();
                    }
                    this.DRDocInfo = DocumentInfoView.GetByDocumentId((int)this.PurchaseReturn.DocumentId);

                }
            }

            if (IsEditMode)
                this.TransactionLog.GetTransactionLogId(Convert.ToInt32(Globals.LoggedPersonnel.PersonnelId), Convert.ToDateTime(this.dateEditTransactionDate.EditValue), this.Document.DocNo + ", " + Convert.ToString(this.DRToName), "Edit-DR", hostBranch: Globals.DefaultBranch, MACAddress: Enterprise.Controls.Globals.System_MAC_Address, documentId: DRDocInfo.DocumentId);
            else
                this.TransactionLog.GetTransactionLogId(Convert.ToInt32(Globals.LoggedPersonnel.PersonnelId), Convert.ToDateTime(this.dateEditTransactionDate.EditValue), this.DRDocInfo.DocNo + ", " + Convert.ToString(this.DRToName), action, hostBranch: Globals.DefaultBranch, MACAddress: Enterprise.Controls.Globals.System_MAC_Address, documentId: DRDocInfo.DocumentId);

            //  this.PurchaseReturn.TransactionId = this.TransactionLog.TransactionId;
            if (IsDRToContact)
                this.PurchaseReturn.ContactId = this.ContactId;
            if (IsDRToCustomer)
                this.PurchaseReturn.CustomerId = this.CustomerId;
            if (IsDRToPersonnel)
                this.PurchaseReturn.PersonnelId = this.PersonnelId;
            if (IsDRToSupplier)
                this.PurchaseReturn.ProviderId = this.ProviderId;
           

            this.PurchaseReturn.TransactionDate = this.TransactionDate;

            //if (this.PurchaseReturnTypeId != 0)
            //    this.PurchaseReturn.IssuanceTypeId = this.PurchaseReturnTypeId;

            //this.PurchaseReturn.ConsigneeName = this.textEditName.EditValue.ToString();

            //if (this.By != null)
            //    this.PurchaseReturn.StockDRdBy = this.DRdBy;
            //else
            //    this.PurchaseReturn.StockDRdBy = Globals.LoggedPersonnel.PersonnelId;

            this.PurchaseReturn.Remarks = this.Remarks;
            this.PurchaseReturn.TransactionId = this.TransactionLog.TransactionId;
            //this.PurchaseReturn.BranchId = this.BranchId;
            this.PurchaseReturn.HostBranchId = Enterprise.Controls.Globals.DefaultBranch.BranchId;
            if (this.lookUpEditCostCenter.EditValue != null)
                if (!string.IsNullOrEmpty(this.lookUpEditCostCenter.EditValue.ToString()))
                    this.PurchaseReturn.CostCenterId = Convert.ToInt32(this.lookUpEditCostCenter.EditValue);

            this.PurchaseReturn.Save();
            this.PurchaseReturn.Reload();
           
            this.textEditDocNo.EditValue = DocumentInfoView.GetByDocumentId(this.Document.DocumentId).DocNo;

            this.IsEditingDone = true;

            RaiseOnPurchaseReturnUpdatedEvent();

            return this.PurchaseReturn;

        }




        public class DRHeaderSaveRequest
        {
            public Delivery Delivery { get; internal set; }
            public DocumentLog Document { get; internal set; }
            public DocumentInfoView DocInfoLog { get; internal set; }
            public TransactionLog TransactionLog { get; internal set; }
            public Personnel LoggedUser { get; internal set; }
            public string textEditReferenceDoc { get; internal set; }
            public bool IsEditMode { get; internal set; }
            public StockRequest StockRequest { get; internal set; }
            public int DeliveryTypeId { get; internal set; }
            public DateTime TransactionDate { get; internal set; }
            public string Remarks { get; internal set; }
            public string textEditDocNo { get; internal set; }
            public bool IsEditingDone { get; internal set; }
            public int ContactId { get; internal set; }
            public int CustomerId { get; internal set; }
            public int PersonnelId { get; internal set; }
            public int ProviderId { get; internal set; }
            public int BranchId { get; internal set; }
        }

        //public static Delivery SaveDRHeader(DRHeaderSaveRequest drSaveRequest, string action = "Delivery Entry", Session session = null)
        //{
        //    if (session == null)
        //        session = new Session();
        //    if (drSaveRequest.Delivery != null)
        //    {
        //        drSaveRequest.Document = DocumentLog.GetByDocumentId((int)drSaveRequest.Delivery.DocumentId);
        //        drSaveRequest.DocInfoLog = DocumentInfoView.GetByDocumentId((int)drSaveRequest.Delivery.DocumentId);
        //    }
        //    else
        //        drSaveRequest.Document = new DocumentLog(session);
        //    drSaveRequest.TransactionLog = new TransactionLog(session);
        //    if (drSaveRequest.Delivery == null)
        //    {
        //        drSaveRequest.Delivery = new Delivery(session);
        //       // drSaveRequest.LoggedUser = drSaveRequest.LoggedPersonnel as Personnel;
        //        // drSaveRequest.Delivery.DocumentId = drSaveRequest.Document.GetNextDocNo(drSaveRequest.DocumentCode, Globals.LoggedPersonnel, drSaveRequest.TransactionDate, Globals.DefaultBranch.BranchId, session, ForcedDocNo: drSaveRequest.textEditDocNo.Properties.NullText); drSaveRequest.DocumentId = docLog.GetNextDocNo(drSaveRequest.DocCode, Convert.ToInt32(Globals.LoggedPersonnel.PersonnelId), drSaveRequest.TransactionDate, Convert.ToInt32(branchId), session, currentSeries, ForcedDocNo: forcedDocNo); drSaveRequest.DocumentId = docLog.GetNextDocNo(drSaveRequest.DocCode, Convert.ToInt32(Globals.LoggedPersonnel.PersonnelId), drSaveRequest.TransactionDate, Convert.ToInt32(branchId), session, currentSeries, ForcedDocNo: forcedDocNo);
        //        // drSaveRequest.Delivery.DocumentId = drSaveRequest.Document.GetNextDocNo(drSaveRequest.DocCode, Convert.ToInt32(Globals.LoggedPersonnel.PersonnelId), drSaveRequest.TransactionDate, Convert.ToInt32(Enterprise.Controls.Globals.DefaultBranch.BranchId), session, currentSeries, ForcedDocNo: drSaveRequest.textEditDocNo.Properties.NullText);
        //        drSaveRequest.Delivery.DocumentId = drSaveRequest.Document.GetNextDocNo(drSaveRequest.DocCode, Convert.ToInt32(Globals.LoggedPersonnel.PersonnelId), Convert.ToDateTime(drSaveRequest.dateEditTransactionDate.EditValue), Convert.ToInt32(Globals.DefaultBranch.BranchId), session, currentSeries, lastDocReference: drSaveRequest.textEditReferenceDoc.EditValue == null ? null : drSaveRequest.textEditReferenceDoc.EditValue.ToString());
        //        drSaveRequest.DocInfoLog = DocumentInfoView.GetByDocumentId((int)drSaveRequest.Delivery.DocumentId);
        //    }
        //    else
        //    {
        //        var docLog = DocumentLog.GetByDocumentId(drSaveRequest.Delivery.DocumentId, session);
        //        if (docLog != null)
        //        {
        //            if (drSaveRequest.textEditReferenceDoc != null)
        //            {
        //                docLog.ReferenceDoc = drSaveRequest.textEditReferenceDoc.EditValue.ToString();
        //                docLog.Save();
        //            }
        //        }
        //    }
        //    if (drSaveRequest.IsEditMode)
        //        drSaveRequest.TransactionLog.GetTransactionLogId(Convert.ToInt32(Globals.LoggedPersonnel.PersonnelId), Convert.ToDateTime(drSaveRequest.dateEditTransactionDate.EditValue), drSaveRequest.Document.DocNo + ", " + Convert.ToString(drSaveRequest.DRToName), "Edit-DR", hostBranch: Globals.DefaultBranch, MACAddress: Enterprise.Controls.Globals.System_MAC_Address);
        //    else
        //        drSaveRequest.TransactionLog.GetTransactionLogId(Convert.ToInt32(Globals.LoggedPersonnel.PersonnelId), Convert.ToDateTime(drSaveRequest.dateEditTransactionDate.EditValue), drSaveRequest.DocInfoLog.DocNo + ", " + Convert.ToString(drSaveRequest.DRToName), action, hostBranch: Globals.DefaultBranch, MACAddress: Enterprise.Controls.Globals.System_MAC_Address);

        //    //  drSaveRequest.Delivery.TransactionId = drSaveRequest.TransactionLog.TransactionId;
        //    if (drSaveRequest.ContactId > 0)
        //        drSaveRequest.Delivery.ContactId = drSaveRequest.ContactId;
        //    if (drSaveRequest.CustomerId > 0)
        //        drSaveRequest.Delivery.CustomerId = drSaveRequest.CustomerId;
        //    if (drSaveRequest.PersonnelId > 0)
        //        drSaveRequest.Delivery.PersonnelId = drSaveRequest.PersonnelId;
        //    if (drSaveRequest.ProviderId > 0)
        //        drSaveRequest.Delivery.ProviderId = drSaveRequest.ProviderId;
        //    if (drSaveRequest.BranchId > 0)
        //    {
        //        drSaveRequest.Delivery.BranchId = drSaveRequest.BranchId;
        //        drSaveRequest.Delivery.IsDelivered = false;
        //        drSaveRequest.Delivery.IsInTransit = true;
        //        Branch destinationBranch = Branch.GetByBranchId((int)drSaveRequest.Delivery.BranchId, session);
        //        drSaveRequest.Delivery.DestinationBranchId = drSaveRequest.BranchId;
        //        drSaveRequest.Delivery.DestinationWarehouseId = destinationBranch.WarehouseId;
        //        if (drSaveRequest.StockRequest != null)
        //        {
        //            drSaveRequest.Delivery.StockRequestId = drSaveRequest.StockRequest.StockRequestId;
        //            drSaveRequest.StockRequest.IsInTransit = true;
        //            drSaveRequest.StockRequest.Save();
        //        }
        //    }
        //    else
        //        drSaveRequest.Delivery.IsDelivered = true;

        //    drSaveRequest.Delivery.DeliveryDate = drSaveRequest.TransactionDate;

        //    if (drSaveRequest.DeliveryTypeId != 0)
        //        drSaveRequest.Delivery.IssuanceTypeId = drSaveRequest.DeliveryTypeId;

        //    //if (drSaveRequest.By != null)
        //    //    drSaveRequest.Delivery.StockDRdBy = drSaveRequest.DRdBy;
        //    //else
        //    //    drSaveRequest.Delivery.StockDRdBy = Globals.LoggedPersonnel.PersonnelId;

        //    drSaveRequest.Delivery.Remarks = drSaveRequest.Remarks;
        //    drSaveRequest.Delivery.TransactionId = drSaveRequest.TransactionLog.TransactionId;
        //    //drSaveRequest.Delivery.BranchId = drSaveRequest.BranchId;
        //    drSaveRequest.Delivery.HostBranchId = Enterprise.Controls.Globals.DefaultBranch.BranchId;
        //    drSaveRequest.Delivery.Save();
        //    drSaveRequest.textEditDocNo = drSaveRequest.Document.DocNo;


        //    drSaveRequest.IsEditingDone = true;
        //   // RaiseOnDRHeaderUpdatedEvent();

        //    return drSaveRequest.Delivery;

        //}



        public StockRequest SaveSRHeader(string action = "Stock Request Entry", Session session = null)
        {
            this.Document = new DocumentLog(session);
            this.TransactionLog = new TransactionLog(session);
            this.StockRequest = new StockRequest(session);
            this.LoggedUser = this.Tag as Personnel;
            this.StockRequest.DocumentId = this.Document.GetNextDocNo(this.DocumentCode, Globals.LoggedPersonnel, this.TransactionDate, Globals.DefaultBranch.BranchId, session);


            this.TransactionLog.GetTransactionLogId(Convert.ToInt32(Globals.LoggedPersonnel.PersonnelId), Convert.ToDateTime(this.dateEditTransactionDate.EditValue), this.Document.DocNo + ", " + Convert.ToString(this.DRToName), action, hostBranch: Globals.DefaultBranch, MACAddress: Enterprise.Controls.Globals.System_MAC_Address, documentId: StockRequest.DocumentId);

            //  this.StockRequest.TransactionId = this.TransactionLog.TransactionId;
            if (IsDRToContact)
                this.StockRequest.ContactId = this.ContactId;
            if (IsDRToCustomer)
                this.StockRequest.CustomerId = this.CustomerId;
            if (IsDRToPersonnel)
                this.StockRequest.PersonnelId = this.PersonnelId;
            if (IsDRToSupplier)
                this.StockRequest.ProviderId = this.ProviderId;
            if (IsDRToBranch)
                this.StockRequest.BranchId = this.BranchId;

            this.StockRequest.StockRequestDate = this.TransactionDate;

            //if (this.StockRequestTypeId != 0)
            //    this.StockRequest.StockRequestTypeId = this.StockRequestTypeId;

            //if (this.By != null)
            //    this.StockRequest.StockDRdBy = this.DRdBy;
            //else
            //    this.StockRequest.StockDRdBy = Globals.LoggedPersonnel.PersonnelId;

            //this.StockRequest.Remarks = this.Remarks;
            this.StockRequest.TransactionId = this.TransactionLog.TransactionId;
            this.StockRequest.HostBranchId = this.HostBranchId;
            this.StockRequest.Remarks = this.Remarks;

            this.StockRequest.Save();
            this.textEditDocNo.EditValue = this.Document.DocNo;

            this.IsEditingDone = true;
            RaiseOnDRHeaderUpdatedEvent();
            return this.StockRequest;
        }
        private void lookUpEdit1_EditValueChanged(object sender, EventArgs e)
        {
            this.DRdBy = Convert.ToInt32(this.lookUpEditDRdBy.EditValue);
        }

        private void textEditRemarks_EditValueChanged(object sender, EventArgs e)
        {
            this.Remarks = Convert.ToString(this.textEditRemarks.Text);
        }

        private void xctlDRHeader_Load(object sender, EventArgs e)
        {
            if (!Enterprise.Controls.Globals.IsInDesignMode())
            {
                 if (this.Branch == null && this.Personnel == null && this.Customer == null && this.Contact == null && this.Provider == null && this.Member == null && this.Subsidiary == null)
                {
                    this.xctlEntityType1.SetDefaultNameClass("Customer");
                    this.DocCode = Enterprise.Controls.DocumentTypeCodes.CommercialDeliveryReceiptDocumentCode;

                }
                this.lookUpEditDRdBy.EditValue = Enterprise.Controls.Globals.LoggedPersonnel.PersonnelId;
                this.lookUpEditDRdBy.Refresh();
                this.textEditDocNo.Properties.ReadOnly = true;
                GetNextDocNo();
                LoadCostCenter();
            }
        }

        public void SetDefaultDeliveryType(int? IssueTypeId = null)
        {
            if (IssueTypeId != null)
                this.lookUpEditDRType.EditValue = IssueTypeId;
        }

        public new void RestoreLayout(string rootLayoutControlName, bool IsRestoreFromCommon = false)
        {
            //FormHelper.RestoreChildControlSettings(this);
            //  RegistryTools.LoadChildSettings(Application.CompanyName + "\\" + Application.ProductName + "\\" + this.Name, this);
            //this.layoutControl1.ParentFormName = rootLayoutControlName;
            this.layoutControl1.RestoreLayout(rootLayoutControlName + "_" + this.Name.ToString(), settingsFolder: Enterprise.Controls.Globals.SettingsFolder, IsRestoreFromCommon: IsRestoreFromCommon);
            this.layoutControlItemReferenceDoc.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Never;
            this.xctlEntityType1.RestoreLayout(rootLayoutControlName, IsRestoreFromCommon: IsRestoreFromCommon);
        }

        public new void SaveLayout(string rootLayoutControlName, bool IsSaveToCommon)
        {
            //FormHelper.SaveChildControlSettings(this);
            // RegistryTools.SaveChildSettings(Application.CompanyName + "\\" + Application.ProductName + "\\" + this.Name, this);

            this.xctlEntityType1.SaveLayout(rootLayoutControlName, IsSaveToCommon: IsSaveToCommon);
            // this.layoutControl1.ParentFormName = rootLayoutControlName;
            this.layoutControl1.SaveLayout(rootLayoutControlName + "_" + this.Name.ToString(), settingsFolder: Enterprise.Controls.Globals.SettingsFolder, IsSaveToCommon: IsSaveToCommon);
        }

        private void lookUpEditWarehouse_EditValueChanged(object sender, EventArgs e)
        {
            LookUpEdit look = (LookUpEdit)sender;
            WarehouseID = (int)look.EditValue;
            RaiseOnWarehouseSelectedEvent();

        }

        public void LoadSalesOrders()
        {
            if (!this.IsInDesignMode())
            {
                Session session = new Session();
                string strSQL = "SELECT " + McREAD.Utilities.MoreFunctions.GetFields(this.xpDataViewSalesOrderHeaderView) + " FROM SalesOrderHeaderView WHERE HostBranchId=" + Enterprise.Controls.Globals.DefaultBranch.BranchId + " AND IsServed=0";
                SelectedData salesOrders = session.ExecuteQuery(strSQL);
                this.xpDataViewSalesOrderHeaderView.LoadData(salesOrders);
            }
        }

        public void LoadRef()
        {
            if (!this.IsInDesignMode())
            {
                //string whse = ConfigurationManager.AppSettings["WarehouseID"];
                //if (whse != null)
                //{            
                this.lookUpEditWarehouse.EditValue = Enterprise.Controls.Globals.DefaultBranch.WarehouseId;
                this.layoutControlItemWarehouse.Enabled = true;
                //}
                this.xpCollectionDRType = new XPCollection(new Session(), typeof(Enterprise.Types.GeneratedTypes.XPO.StockIssuanceType));
                if (this.dateEditTransactionDate.EditValue == null)
                    this.dateEditTransactionDate.EditValue = DateTime.Now;
                this.xpDataViewWarehouse1.LoadData();

                if (this.layoutControlItemSalesOrder.Visible)
                    LoadSalesOrders();

                //if (this.IsDelivery)
                // {
                //            string strSQL = "SELECT " +
                //McREAD.Utilities.MoreFunctions.GetFields(xpDataViewStockRequest1) + " FROM DRHeaderView Where IsInTransit=0 AND IsDelivered=0 ";
                //            SelectedData DRs = new Session().ExecuteQuery(strSQL);
                //            this.xpDataViewStockRequest1.LoadData(DRs);
                //  }

                if (this.layoutControlItemSRRNo.Visible)
                    LoadStockRequest(false);

                //this._IsDRToCustomer = false;
                //this._IsDRToBranch = false;
                //this._IsDRToContact = false;
                //this._IsDRToPersonnel = false;
                //this._IsDRToSupplier = false;
                //this._IsDRToMember = false;
                //this._IsDRToSubsidiary = false;
                //this._IsDRToClient = false;
                //this._IsDRToDepartment = false;
                //this._IsDRToDivision = false;
                //this._IsDRToSection = false; 

                if (this.layoutControlItemPRNo.Visible)
                    this.LoadPRHeaders();
            }
        }

        public void LoadPRHeaders()
        {
            if (!this.IsInDesignMode())
            {
                this.xpDataViewPRHeader.LoadData();
            }

        }
        public void LoadDeliveryReceipts()
        {
            if (!Globals.IsInDesignMode())
            {
                // string strSQL = "SELECT " + McREAD.Utilities.MoreFunctions.GetFields(this.xpDataViewDRHeader) + " FROM DRHeaderEntityView WHERE HostBranchId=" + Enterprise.Controls.Globals.DefaultBranch.BranchId + " AND BranchId Is Null AND IsDelivered=0 AND IssuanceTypeId IN (" + Convert.ToInt32(Enterprise.Controls.StockInventoryMovementMode.CreditPurchase).ToString() + ", " + Convert.ToInt32(Enterprise.Controls.StockInventoryMovementMode.CashPurchase).ToString() + ")";
                string strSQL = "SELECT " + McREAD.Utilities.MoreFunctions.GetFields(this.xpDataViewDRHeader) + " FROM DRHeaderEntityView WHERE HostBranchId=" + Enterprise.Controls.Globals.DefaultBranch.BranchId + " AND BranchId Is Null";
                SelectedData DeliveryReceipts = new Session().ExecuteQuery(strSQL);
                this.xpDataViewDRHeader.LoadData(DeliveryReceipts);
            }
        }

        public void LoadStockRequest(bool IsDelivered, int branchId = 0)
        {
            string strSQL;
            if (!IsDelivered)
            {
                strSQL = "SELECT " +
             McREAD.Utilities.MoreFunctions.GetFields(xpDataViewStockRequest1) + " FROM SRHeaderView Where IsInTransit=0 AND IsDelivered=0"; // AND BranchId=" + branchId.ToString();
                if (branchId != 0)
                    strSQL += " HostBranchId=" + branchId.ToString();
            }
            else
            {
                strSQL = "SELECT " +
                  McREAD.Utilities.MoreFunctions.GetFields(xpDataViewStockRequest1) + " FROM SRHeaderView";
                if (branchId != 0)
                    strSQL += " Where HostBranchId=" + branchId.ToString();
            }
            SelectedData DRs = new Session().ExecuteQuery(strSQL);
            this.xpDataViewStockRequest1.LoadData(DRs);
            this.lookUpEditSRRNo.Properties.DataSource = this.xpDataViewStockRequest1;
            this.lookUpEditSRRNo.Properties.DisplayMember = "SRNo";
            this.lookUpEditSRRNo.Properties.ValueMember = "StockRequestId";

        }
        public void ChangeCaptionIssueTo(string caption)
        {
            layoutControlItemIssueTo.Text = caption;
        }

        public void ChangeCaptionIssueBy(string caption)
        {
            layoutControlItemIssueBy.Text = caption;
        }
        public void ChangeCaptionIssueNo(string caption)
        {
            layoutControlItemIssueNo.Text = caption;
        }
        public void ChangeCaptionIssueType(string caption)
        {
            layoutControlItemIssueType.Text = caption;
        }

        public void ChangeCaptionStockLocation(string caption)
        {
            layoutControlItemWarehouse.Text = caption;
        }

        private void lookUpEditSRRNo_EditValueChanged(object sender, EventArgs e)
        {
            LookUpEdit lok = (LookUpEdit)sender;
            this.StockDeliveryId = (int)lok.EditValue;
            StockRequest = StockRequest.GetByStockRequestId(this.StockDeliveryId);
            if (StockRequest.BranchId != null)
            {
                Branch = Branch.GetByBranchId((int)StockRequest.BranchId);
                if (Branch != null)
                {
                    this.textEditName.EditValue = Branch.BranchCode;
                    this.BranchId = Branch.BranchId;
                    // this.lookUpEditWarehouse.EditValue = Branch.WarehouseId;
                    //this.WarehouseID = Branch.WarehouseId;
                }

                RaiseOnSRRUpdatedEvent();
            }
        }

        public void LoadDelivery(int deliveryId, bool IsDisplay = false)
        {

            this._IsDRToBranch = false;
            this._IsDRToClient = false;
            this._IsDRToContact = false;
            this._IsDRToCustomer = false;
            this._IsDRToDepartment = false;
            this._IsDRToDivision = false;
            this._IsDRToMember = false;
            this._IsDRToPersonnel = false;
            this._IsDRToSection = false;
            this._IsDRToSubsidiary = false;
            this._IsDRToSupplier = false;
            
            this.Delivery = Delivery.GetByDeliveryId(deliveryId);
            if (this.Delivery != null)
            {
                this.SetNameClass(Delivery);
                this.DeliveryTypeId = (int)this.Delivery.IssuanceTypeId;

                if (this.Delivery.BranchId != null)
                {
                    if (this.Delivery.BranchId > 0)
                    {
                        this.xctlEntityType1.SetBranchId((int)this.Delivery.BranchId);
                        this.Branch = (Branch)Branch.GetByBranchId((int)this.Delivery.BranchId);
                        this.DRToName = this.Branch.BranchCode;
                        this.IsDRToBranch = true;
                        this.radioGroupNameClass.EditValue = "branch";
                        this.layoutControlItemReferenceDoc.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Always;
                        this.layoutControlItemBuyerReferenceDoc.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Never;
                    }
                }
                if (this.Delivery.CustomerId != null)
                {
                    if (this.Delivery.CustomerId > 0)
                    {
                        this.Customer = Customer.GetByCustomerId(Convert.ToInt32(this.Delivery.CustomerId));
                        this.xctlEntityType1.SetCustomerId((int)this.Delivery.CustomerId);
                        this.DRToName = this.Delivery.ConsigneeName;
                        this.IsDRToCustomer = true;
                        this.radioGroupNameClass.EditValue = "customer";
                        this.layoutControlItemReferenceDoc.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Never;
                        this.layoutControlItemBuyerReferenceDoc.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Always;

                    }
                }
                if (this.Delivery.MemberId != null)
                {
                    if (this.Delivery.MemberId > 0)
                    {
                        this.Member = Member.GetByMemberId(Convert.ToInt32(this.Delivery.MemberId));
                        this.xctlEntityType1.SetMemberId((int)this.Delivery.MemberId);
                        this.DRToName = this.Delivery.ConsigneeName;
                        this.IsDRToMember = true;
                        this.radioGroupNameClass.EditValue = "member";
                    }
                }
                if (this.Delivery.ClientId != null)
                {
                    if (this.Delivery.ClientId > 0)
                    {
                        this.Client = Client.GetByClientId(Convert.ToInt32(this.Delivery.ClientId));
                        this.xctlEntityType1.SetClientId((int)this.Delivery.ClientId);
                        this.DRToName = this.Delivery.ConsigneeName;
                        this.IsDRToClient = true;
                        this.radioGroupNameClass.EditValue = "client";
                        this.layoutControlItemReferenceDoc.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Never;
                        this.layoutControlItemBuyerReferenceDoc.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Always;
                    }
                }
                if (this.Delivery.PersonnelId != null)
                {
                    if (this.Delivery.PersonnelId > 0)
                    {
                        this.xctlEntityType1.SetPersonnelId((int)this.Delivery.PersonnelId);

                        this.Personnel = Personnel.GetByPersonnelId(Convert.ToInt32(this.Delivery.PersonnelId));
                        this.DRToName = this.Personnel.PersonName;
                        this.IsDRToPersonnel = true;
                        this.radioGroupNameClass.EditValue = "personnel";
                        this.layoutControlItemReferenceDoc.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Never;
                        this.layoutControlItemBuyerReferenceDoc.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Always;
                    }
                }
                //if (this.Delivery.ClientId != null)
                //{
                //    this.Client = Client.GetByClientId(Convert.ToInt32(this.Delivery.ClientId));
                //    this.DRToName = this.Client.ClientName;
                //    this.IsDRToClient = true;
                //}

                if (this.Delivery.SubsidiaryAccountId != null)
                    if (Convert.ToInt32(Delivery.SubsidiaryAccountId) > 0)
                    {
                        this.xctlEntityType1.SetSubsidiaryAccountId((int)this.Delivery.SubsidiaryAccountId);

                        this.Subsidiary = SubsidiaryAccount.GetBySubsidiaryAccountId(Convert.ToInt32(this.Delivery.SubsidiaryAccountId));
                        this.DRToName = this.Subsidiary.AccountName;
                        this.IsDRToSubsidiary = true;
                        this.radioGroupNameClass.EditValue = "subsidiary";
                        this.layoutControlItemReferenceDoc.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Never;
                        this.layoutControlItemBuyerReferenceDoc.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Always;

                    }

                if (this.Delivery.ProviderId != null)
                    if (Convert.ToInt32(Delivery.ProviderId) > 0)
                    {
                        this.xctlEntityType1.SetProviderId((int)this.Delivery.ProviderId);

                        this.Provider = Provider.GetByProviderId(Convert.ToInt32(this.Delivery.ProviderId));
                        this.DRToName = this.Provider.ProviderName;
                        this.IsDRToSupplier = true;
                        this.radioGroupNameClass.EditValue = "supplier";
                        this.layoutControlItemReferenceDoc.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Never;
                        this.layoutControlItemBuyerReferenceDoc.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Always;

                    }

                if (this.Delivery.ContactId != null)
                    if (Convert.ToInt32(Delivery.ContactId) > 0)
                    {
                        this.xctlEntityType1.SetContactId((int)this.Delivery.ContactId);

                        this.Contact = Contact.GetByContactId(Convert.ToInt32(this.Delivery.ContactId));
                        this.DRToName = this.Contact.ContactName;
                        this.IsDRToSupplier = true;
                        this.radioGroupNameClass.EditValue = "contact";
                        this.layoutControlItemReferenceDoc.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Never;
                        this.layoutControlItemBuyerReferenceDoc.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Always;

                    }

                if (this.Delivery.DivisionId != null)
                    if (Convert.ToInt32(Delivery.DivisionId) > 0)
                    {
                        this.xctlEntityType1.SetDivisionId((int)this.Delivery.DivisionId);

                        this.Division = Division.GetByDivisionId(Convert.ToInt32(this.Delivery.DivisionId));
                        this.DRToName = this.Division.DivisionName;
                        this.IsDRToSupplier = true;
                        this.radioGroupNameClass.EditValue = "division";
                        this.layoutControlItemReferenceDoc.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Never;
                        this.layoutControlItemBuyerReferenceDoc.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Always;

                    }

                if (this.Delivery.DepartmentId != null)
                    if (Convert.ToInt32(Delivery.DepartmentId) > 0)
                    {
                        this.xctlEntityType1.SetDepartmentId((int)this.Delivery.DepartmentId);

                        this.Department = Department.GetByDepartmentId(Convert.ToInt32(this.Delivery.DepartmentId));
                        this.DRToName = this.Department.DepartmentName;
                        this.IsDRToSupplier = true;
                        this.radioGroupNameClass.EditValue = "department";
                        this.layoutControlItemReferenceDoc.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Never;
                        this.layoutControlItemBuyerReferenceDoc.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Always;

                    }

                if (this.Delivery.SectionId != null)
                    if (Convert.ToInt32(Delivery.SectionId) > 0)
                    {
                        this.xctlEntityType1.SetSectionId((int)this.Delivery.SectionId);

                        this.Section = Section.GetBySectionId(Convert.ToInt32(this.Delivery.SectionId));
                        this.DRToName = this.Section.SectionName;
                        this.IsDRToSupplier = true;
                        this.radioGroupNameClass.EditValue = "section";
                        this.layoutControlItemReferenceDoc.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Never;
                        this.layoutControlItemBuyerReferenceDoc.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Always;

                    }

                this.HostBranchId = (int)this.Delivery.HostBranchId;
                this.Remarks = this.Delivery.Remarks;
                DocumentLog docLog = new DocumentLog();
                docLog = docLog.Load(this.Delivery.DocumentId);
                this.DocCode = docLog.DocCode;
                if (IsDisplay)
                {
                    this.textEditName.EditValue = DRToName;
                    this.dateEditTransactionDate.EditValue = Delivery.DeliveryDate;
                    this.lookUpEditDRType.EditValue = Delivery.IssuanceTypeId;
                    this.lookUpEditDRdBy.EditValue = Delivery.PersonnelId;
                    this.textEditDocNo.EditValue = docLog.BranchDocNo;
                    this.textEditRemarks.EditValue = Delivery.Remarks;
                    if (docLog.ReferenceDoc != null)
                    {
                        if (this.IsDRToBranch)
                            this.layoutControlItemReferenceDoc.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Always;
                        else
                            this.layoutControlItemBuyerReferenceDoc.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Always;
                    }
                    if (docLog.ReferenceDoc2 != null)
                    {
                        if (this.IsDRToBranch)
                        {
                            this.layoutControlItemBuyerReferenceDoc.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Never;
                            this.layoutControlItemReferenceDoc.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Always;
                        }
                        else
                        {
                            this.layoutControlItemBuyerReferenceDoc.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Always;
                            this.layoutControlItemReferenceDoc.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Never;
                        }
                    }
                    this.textEditBuyerReferenceDoc.EditValue = docLog.ReferenceDoc2;
                    this.textEditReferenceDoc.EditValue = docLog.ReferenceDoc;
                }
                docLog = null;
            }
        }

        public void LoadRequest(int requestId, bool IsDisplay = false)
        {
            this.StockRequest = StockRequest.GetByStockRequestId(requestId);
            if (this.StockRequest != null)
            {
                // this.rTypeId = (int)this.StockRequest.IssuanceTypeId;
                this.Branch = (Branch)Branch.GetByBranchId((int)this.StockRequest.BranchId);
                this.HostBranchId = (int)this.StockRequest.BranchId;
                this.DRToName = this.Branch.BranchCode;
                this.IsDRToBranch = true;
                if (IsDisplay)
                {
                    this.textEditName.EditValue = Branch.BranchCode;
                    this.dateEditTransactionDate.EditValue = StockRequest.StockRequestDate;
                    // this.lookUpEditDRType.EditValue = StockRequest.IssuanceTypeId;
                    this.lookUpEditDRdBy.EditValue = StockRequest.PersonnelId;
                    this.lookUpEditSRRNo.EditValue = requestId;
                    DocumentLog docLog = new DocumentLog();
                    docLog = docLog.Load(this.StockRequest.DocumentId);
                    this.textEditDocNo.EditValue = docLog.DocNo;
                }

            }
        }


        private bool IsBuyerIdentified()
        {
            bool retVal = false;

            if (this.Customer != null)
            {
                if (this.Customer.CustomerId > 0)
                    retVal = true;
            }


            if (this.Contact != null)
                retVal = true;

            if (this.Personnel != null)
                retVal = true;

            if (this.Member != null)
                retVal = true;

            if (this.Branch != null)
                retVal = true;

            if (this.Provider != null)
                retVal = true;
            if (this.Subsidiary != null)
                retVal = true;

            return retVal;

        }


        public bool IsValid()
        {

            bool IsValid = true;

            if (this.radioGroupDRDocType.EditValue == null)
            {
                IsValid = false;

                MessageBox.Show("DR Type Not Selected");
            }
            else
            {
                if (lookUpEditDRType.EditValue != null)
                {
                    if ((DateTime)dateEditTransactionDate.EditValue != DateTime.MinValue)
                    {
                        if (!this.layoutControlItemReferenceDoc.Visible)
                        {
                            IsValid = true;
                        }
                    }
                    else
                    {
                        IsValid = false;
                        MessageBox.Show("Transaction Date Not Filled");
                    }

                    if ( this.layoutControlItemReferenceDoc.Visibility== DevExpress.XtraLayout.Utils.LayoutVisibility.Always && this.textEditReferenceDoc.EditValue != null)
                    {

                    }
                    else
                    { 
                       
                        if (this.layoutControlItemReferenceDoc.Visibility == DevExpress.XtraLayout.Utils.LayoutVisibility.Never)
                            IsValid = true;
                        else
                            MessageBox.Show("Reference Doc Not Filled");
                    }

                    if (!this.xctlEntityType1.IsEntitySelected)
                    {
                        IsValid = false;
                        MessageBox.Show("Consignee Not Yet Identified");
                    }
                }
                else
                {
                    IsValid = false;
                    MessageBox.Show("Delivery Type Not Selected");
                }
            }
           


            return IsValid;
        }

        //public void GetNextDocNo()
        //{
        //    DocumentType docType = new DocumentType();
        //    docType.DocCode = this.DocumentCode;
        //    this.textEditDocNo.Properties.NullText = docType.GetNextDocNo(ref docType);
        //    this.textEditDocNo.Enabled = true;
        //}

        private void xctlNameType1_OnCustomerSelectedEvent(object sender, EventArgs e)
        {
            this.Provider = null;
            this.Client = null;
            this.Personnel = null;
            this.Contact = null;
            this.Customer = null;
            this.Member = null;
            this.Branch = null;
            this.Subsidiary = null;
            this.Department = null;
            this.Division = null;
            this.Section = null;

            IsDRToCustomer = true;
            this.DocCode = Enterprise.Controls.DocumentTypeCodes.CommercialDeliveryReceiptDocumentCode;
            this.GetNextDocNo();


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
                            this.CustomerId = Customer.CustomerId;
                            buyerAddress = null;
                            this.radioGroupNameClass.EditValue = "customer";
                            this.textEditName.EditValue = Customer.CustomerName;
                            buyerAddress = ContactInfo.GetByContactInfoId(Convert.ToInt32(Customer.CustomerContactInfoId));
                            if (buyerAddress != null)
                            {
                                if (this.textEditAddress == null)
                                    this.textEditAddress = new TextEdit();
                                this.textEditAddress.Text = buyerAddress.Address1 + buyerAddress.Address2;
                            }
                            this.layoutControlItemReferenceDoc.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Never;
                            this.layoutControlItemBuyerReferenceDoc.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Always;

                            RaiseOnCustomerSelectedEvent();
                        }
                    }
                }
            }


        }

        private void xctlNameType1_OnContactSelectedEvent(object sender, EventArgs e)
        {
            this.Provider = null;
            this.Client = null;
            this.Personnel = null;
            this.Contact = null;
            this.Customer = null;
            this.Member = null;
            this.Branch = null;
            this.Subsidiary = null;
            this.Department = null;
            this.Division = null;
            this.Section = null;

            IsDRToContact = true;


            if (sender != null)
            {
                xctlEntityType lok = sender as xctlEntityType;

                if (lok.ContactId != null)
                {

                    this.Contact = Contact.GetByContactId(Convert.ToInt32(lok.ContactId));
                    if (Contact != null)
                    {
                        this.ContactId = Contact.ContactId;
                        this.textEditName.EditValue = this.Contact.ContactName;
                        this.radioGroupNameClass.EditValue = "contact";

                        buyerAddress = null;

                        buyerAddress = ContactInfo.GetByContactInfoId(Convert.ToInt32(Contact.ContactInfoId));
                        if (buyerAddress != null)
                        {
                            if (this.textEditAddress == null)
                                this.textEditAddress = new TextEdit();
                            this.textEditAddress.Text = buyerAddress.Address1 + buyerAddress.Address2;
                        }
                        this.layoutControlItemReferenceDoc.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Never;
                        this.layoutControlItemBuyerReferenceDoc.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Always;

                        RaiseOnContactSelectedEvent();
                    }

                }
            }
        }

        private void xctlNameType1_OnMemberSelectedEvent(object sender, EventArgs e)
        {
            this.Provider = null;
            this.Client = null;
            this.Personnel = null;
            this.Contact = null;
            this.Customer = null;
            this.Member = null;
            this.Branch = null;
            this.Subsidiary = null;
            this.Department = null;
            this.Division = null;
            this.Section = null;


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
                        this.textEditName.EditValue = this.Member.MemberName;
                        this.radioGroupNameClass.EditValue = "member";

                        buyerAddress = ContactInfo.GetByContactInfoId(Convert.ToInt32(Member.ContactInfoId));
                        if (buyerAddress != null)
                        {
                            if (this.textEditAddress == null)
                                this.textEditAddress = new TextEdit();
                            this.textEditAddress.Text = buyerAddress.Address1 + buyerAddress.Address2;
                        }
                        this.layoutControlItemReferenceDoc.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Never;
                        this.layoutControlItemBuyerReferenceDoc.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Always;

                        RaiseOnMemberSelectedEvent();
                    }
                }

            }
        }

        private void xctlNameType1_OnPersonnelSelectedEvent(object sender, EventArgs e)
        {
            this.Provider = null;
            this.Client = null;
            this.Personnel = null;
            this.Contact = null;
            this.Customer = null;
            this.Member = null;
            this.Branch = null;
            this.Subsidiary = null;
            this.Department = null;
            this.Division = null;
            this.Section = null;

            IsDRToPersonnel = true;

            if (sender != null)
            {
                xctlEntityType lok = sender as xctlEntityType;

                if (lok.PersonnelId != null)
                {

                    this.Personnel = Personnel.GetByPersonnelId(Convert.ToInt32(lok.PersonnelId));
                    if (Personnel != null)
                    {
                        this.PersonnelId = this.Personnel.PersonnelId;
                        this.textEditName.EditValue = this.Personnel.PersonName;
                        this.radioGroupNameClass.EditValue = "personnel";

                        buyerAddress = null;

                        buyerAddress = ContactInfo.GetByContactInfoId(Convert.ToInt32(Personnel.ContactInfoId));
                        if (buyerAddress != null)
                        {
                            if (this.textEditAddress == null)
                                this.textEditAddress = new TextEdit();
                            this.textEditAddress.Text = buyerAddress.Address1 + buyerAddress.Address2;
                        }
                        this.layoutControlItemReferenceDoc.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Never;
                        this.layoutControlItemBuyerReferenceDoc.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Always;

                        RaiseOnPersonnelSelectedEvent();
                    }
                }

            }
        }

        private ContactInfo buyerAddress = null;
        private TextEdit textEditAddress;

        private void xctlNameType1_OnProviderSelectedEvent(object sender, EventArgs e)
        {
            this.Provider = null;
            this.Client = null;
            this.Personnel = null;
            this.Contact = null;
            this.Customer = null;
            this.Member = null;
            this.Branch = null;
            this.Subsidiary = null;
            this.Department = null;
            this.Division = null;
            this.Section = null;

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
                        this.ProviderId = Provider.ProviderId;
                        this.textEditName.EditValue = this.Provider.ProviderName;
                        this.radioGroupNameClass.EditValue = "supplier";

                        buyerAddress = null;

                        buyerAddress = ContactInfo.GetByContactInfoId(Convert.ToInt32(Provider.ContactInfoId));
                        if (buyerAddress != null)
                        {
                            if (this.textEditAddress == null)
                                this.textEditAddress = new TextEdit();
                            this.textEditAddress.Text = buyerAddress.Address1 + buyerAddress.Address2;
                        }
                        this.layoutControlItemReferenceDoc.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Always;
                        this.layoutControlItemBuyerReferenceDoc.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Always;

                        RaiseOnProviderSelectedEvent();
                    }


                }
            }
        }

        private void xctlNameType1_OnBranchSelectedEvent(object sender, EventArgs e)
        {
            this.Branch = null;
            this.Client = null;
            this.Contact = null;
            this.Customer = null;
            this.Member = null;
            this.Provider = null;
            this.Personnel = null;
            this.Subsidiary = null;
            this.Department = null;
            this.Division = null;
            this.Section = null;

            this.DocCode = Enterprise.Controls.DocumentTypeCodes.DeliveryReceiptDocumentCode;
            this.GetNextDocNo();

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
                        this.layoutControlItemReferenceDoc.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Always;
                        this.layoutControlItemBuyerReferenceDoc.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Never;
                        this.textEditName.EditValue = this.Branch.BranchCode;
                        this.radioGroupNameClass.EditValue = "branch";
                        buyerAddress = null;

                        buyerAddress = ContactInfo.GetByContactInfoId(Convert.ToInt32(Branch.BranchContactInfoId));

                        if (buyerAddress != null)
                        {
                            if (this.textEditAddress == null)
                                this.textEditAddress = new TextEdit();
                            this.textEditAddress.Text = buyerAddress.Address1 + buyerAddress.Address2;
                        }

                        this.xpDataViewPRHeader.WhereClause = "HostBranchId=" + this.BranchId.ToString();
                        this.LoadPRHeaders();
                        RaiseOnBranchSelectedEvent();

                    }

                }
            }

        }

        private void xctlNameType1_OnSubsidiaryAccountSelectedEvent(object sender, EventArgs e)
        {
            this.Client = null;
            this.Provider = null;
            this.Personnel = null;
            this.Contact = null;
            this.Customer = null;
            this.Member = null;
            this.Branch = null;
            this.Department = null;
            this.Division = null;
            this.Section = null;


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
                        this.textEditName.EditValue = this.Subsidiary.AccountName;
                        this.radioGroupNameClass.EditValue = "subsidiary";

                        buyerAddress = null;

                        buyerAddress = ContactInfo.GetByContactInfoId(Convert.ToInt32(Subsidiary.ContactInfoId));
                        if (buyerAddress != null)
                        {
                            if (this.textEditAddress == null)
                                this.textEditAddress = new TextEdit();
                            this.textEditAddress.Text = buyerAddress.Address1 + buyerAddress.Address2;
                        }
                        this.layoutControlItemReferenceDoc.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Never;
                        this.layoutControlItemBuyerReferenceDoc.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Always;

                        RaiseOnSubsidiarySelectedEvent();

                    }

                }
            }
        }

        private void xctlNameType1_OnDepartmentSelectedEvent(object sender, EventArgs e)
        {
            this.Department = null;
            this.Client = null;
            this.Personnel = null;
            this.Contact = null;
            this.Provider = null;
            this.Customer = null;
            this.Member = null;
            this.Branch = null;
            this.Subsidiary = null;
            this.Department = null;
            this.Division = null;
            this.Section = null;

            IsDRToSupplier = true;

            if (sender != null)
            {
                xctlEntityType lok = sender as xctlEntityType;

                if (lok.DepartmentId != null)
                {
                    this.Department = null;

                    this.Department = Department.GetByDepartmentId(Convert.ToInt32(lok.DepartmentId));
                    if (Department != null)
                    {
                        this.DepartmentId = Department.DepartmentId;
                        this.textEditName.EditValue = this.Department.DepartmentName;
                        this.radioGroupNameClass.EditValue = "supplier";

                        buyerAddress = null;

                        buyerAddress = ContactInfo.GetByContactInfoId(Convert.ToInt32(Department.ContactInfoId));
                        if (buyerAddress != null)
                        {
                            if (this.textEditAddress == null)
                                this.textEditAddress = new TextEdit();
                            this.textEditAddress.Text = buyerAddress.Address1 + buyerAddress.Address2;
                        }
                        this.layoutControlItemReferenceDoc.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Always;
                        this.layoutControlItemBuyerReferenceDoc.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Always;

                        RaiseOnDepartmentSelectedEvent();
                    }


                }
            }
        }

        private void xctlNameType1_OnDivisionSelectedEvent(object sender, EventArgs e)
        {
            this.Division = null;
            this.Client = null;
            this.Personnel = null;
            this.Contact = null;
            this.Provider = null;
            this.Customer = null;
            this.Member = null;
            this.Branch = null;
            this.Subsidiary = null;
            this.Department = null;
            this.Division = null;
            this.Section = null;

            IsDRToSupplier = true;

            if (sender != null)
            {
                xctlEntityType lok = sender as xctlEntityType;

                if (lok.DivisionId != null)
                {
                    this.Division = null;

                    this.Division = Division.GetByDivisionId(Convert.ToInt32(lok.DivisionId));
                    if (Division != null)
                    {
                        this.DivisionId = Division.DivisionId;
                        this.textEditName.EditValue = this.Division.DivisionName;
                        this.radioGroupNameClass.EditValue = "supplier";

                        buyerAddress = null;

                        buyerAddress = ContactInfo.GetByContactInfoId(Convert.ToInt32(Division.ContactInfoId));
                        if (buyerAddress != null)
                        {
                            if (this.textEditAddress == null)
                                this.textEditAddress = new TextEdit();
                            this.textEditAddress.Text = buyerAddress.Address1 + buyerAddress.Address2;
                        }
                        this.layoutControlItemReferenceDoc.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Always;
                        this.layoutControlItemBuyerReferenceDoc.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Always;

                        RaiseOnDivisionSelectedEvent();
                    }


                }
            }
        }

        private void xctlNameType1_OnSectionSelectedEvent(object sender, EventArgs e)
        {
            this.Section = null;
            this.Client = null;
            this.Personnel = null;
            this.Contact = null;
            this.Provider = null;
            this.Customer = null;
            this.Member = null;
            this.Branch = null;
            this.Subsidiary = null;
            this.Department = null;
            this.Division = null;
            this.Section = null;

            IsDRToSupplier = true;

            if (sender != null)
            {
                xctlEntityType lok = sender as xctlEntityType;

                if (lok.SectionId != null)
                {
                    this.Section = null;

                    this.Section = Section.GetBySectionId(Convert.ToInt32(lok.SectionId));
                    if (Section != null)
                    {
                        this.SectionId = Section.SectionId;
                        this.textEditName.EditValue = this.Section.SectionName;
                        this.radioGroupNameClass.EditValue = "supplier";

                        buyerAddress = null;

                        buyerAddress = ContactInfo.GetByContactInfoId(Convert.ToInt32(Section.ContactInfoId));
                        if (buyerAddress != null)
                        {
                            if (this.textEditAddress == null)
                                this.textEditAddress = new TextEdit();
                            this.textEditAddress.Text = buyerAddress.Address1 + buyerAddress.Address2;
                        }
                        this.layoutControlItemReferenceDoc.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Always;
                        this.layoutControlItemBuyerReferenceDoc.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Always;

                        RaiseOnSectionSelectedEvent();
                    }


                }
            }
        }

        private void xctlNameType1_OnClientSelectedEvent(object sender, EventArgs e)
        {
            this.Client = null;
            this.Client = null;
            this.Personnel = null;
            this.Contact = null;
            this.Customer = null;
            this.Member = null;
            this.Branch = null;
            this.Provider = null;
            this.Subsidiary = null;
            this.Department = null;
            this.Division = null;
            this.Section = null;

            IsDRToSupplier = true;

            if (sender != null)
            {
                xctlEntityType lok = sender as xctlEntityType;

                if (lok.ClientId != null)
                {
                    this.Client = null;

                    this.Client = Client.GetByClientId(Convert.ToInt32(lok.ClientId));
                    if (Client != null)
                    {
                        this.ClientId = Client.ClientId;
                        this.textEditName.EditValue = this.Client.ClientName;
                        this.radioGroupNameClass.EditValue = "supplier";

                        buyerAddress = null;

                        buyerAddress = ContactInfo.GetByContactInfoId(Convert.ToInt32(Client.ClientContactInfoId));
                        if (buyerAddress != null)
                        {
                            if (this.textEditAddress == null)
                                this.textEditAddress = new TextEdit();
                            this.textEditAddress.Text = buyerAddress.Address1 + buyerAddress.Address2;
                        }
                        this.layoutControlItemReferenceDoc.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Always;
                        this.layoutControlItemBuyerReferenceDoc.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Always;

                        RaiseOnClientSelectedEvent();
                    }


                }
            }
        }

        public void ClearEntries(bool IsExcludeTransactionDate = false)
        {
            //this.lookUpEditCustomer.EditValue = null;
            this.Customer = null;
            this.CustomerId = null;
            this.Personnel = null;
            this.PersonnelId = null;
            this.Contact = null;
            this.ContactId = null;
            this.Branch = null;
            this.HostBranchId = null;
            this.DRToName = null;
            this.Delivery = null;
            this.StockRequest = null;
            this.Provider = null;
            this.ProviderId = null;
            currentSeries = 0;
            // string custName = "";
            //transLog.GetTransactionLogId(Convert.ToInt32(Globals.LoggedPersonnel.PersonnelId), Convert.ToDateTime(this.dateEditTransactionDate.EditValue), Convert.ToString(custName) + " Amount: " + Convert.ToString(this.TotalPrice), "Sales-Entry");
            //this.TransactionId = transLog.TransactionId;
            // salesHeader.TransactionId = transLog.TransactionId;
            // salesHeader.SaleTransactedBy = Convert.ToInt32(Globals.LoggedPersonnel.PersonnelId);
            if (!IsExcludeTransactionDate)
                this.dateEditTransactionDate.EditValue = DateTime.Now.Date;
            // this.checkEditDonotUpdateInventory.CheckState = CheckState.Indeterminate;
            // this.checkEditSalesIsCredit.CheckState = CheckState.Unchecked;
            this.textEditDocNo.EditValue = null;
            this.textEditDocNo.Properties.ReadOnly = true;
            //this.textEditAddress.EditValue = null;
            this.textEditDocNo.EditValue = null;
            this.textEditName.EditValue = null;
            this.Remarks = string.Empty;
            this.textEditRemarks.EditValue = null;
            this.textEditBuyerReferenceDoc.EditValue = null;
            this.textEditReferenceDoc.EditValue = null;
            this.lookUpEditDRs.EditValue = null;
            this.xctlEntityType1.ClearEntries();


        }
        int currentSeries = 0;
        public string DocCode
        {
            get; set;
        }

           public SalesOrder SalesOrder { get; set; }

        private void textEditDocNo_EditValueChanged(object sender, EventArgs e)
        {
            TextEdit txt = sender as TextEdit;
            if (txt.EditValue != null)
                if (txt.EditValue.ToString().Length != 0)
                    if (char.IsDigit(txt.EditValue.ToString(), 0))
                    {
                        currentSeries = Convert.ToInt32(txt.EditValue);
                        DocumentType docType = new DocumentType();
                        string nextDocNo = docType.GetNextDocNo(this.DocCode, currentSeries);
                        this.textEditDocNo.Properties.NullText = nextDocNo;
                        // e.Handled = true;
                        docType = null;
                        //  e.DisplayValue = nextDocNo;
                    }
        }

        private void SetNameClass(Delivery Delivery)
        {
            if (Delivery.CustomerId != null)
                if (Convert.ToInt32(Delivery.CustomerId) > 0)
                {
                    this.xctlEntityType1.SetDefaultNameClass("Customer");
                    this.CustomerId = Convert.ToInt32(Delivery.CustomerId);
                    this.xctlEntityType1.SetCustomerId(customerId: Convert.ToInt32(Delivery.CustomerId));
                    this.xctlEntityType1.SetBranchId(BranchId: null);
                    //this.xctlEntityType1.SetCustomerId(customerId: null);
                    this.xctlEntityType1.SetClientId(ClientId: null);
                    this.xctlEntityType1.SetMemberId(MemberId: null);
                    this.xctlEntityType1.SetPersonnelId(PersonnelId: null);
                    this.xctlEntityType1.SetContactId(ContactId: null);
                    this.xctlEntityType1.SetProviderId(ProviderId: null);
                    this.xctlEntityType1.SetSubsidiaryAccountId(SubsidiaryAccountId: null);
                    this.xctlEntityType1.SetDepartmentId(DepartmentId: null);
                    this.xctlEntityType1.SetDivisionId(DivisionId: null);
                    this.xctlEntityType1.SetSectionId(SectionId: null);
                }
            if (Delivery.MemberId != null)
            {
                if (Convert.ToInt32(Delivery.MemberId) > 0)
                {
                    this.MemberId = Convert.ToInt32(Delivery.MemberId);
                    this.xctlEntityType1.SetDefaultNameClass("Member");
                    this.xctlEntityType1.SetMemberId(MemberId: Convert.ToInt32(Delivery.MemberId));
                    this.xctlEntityType1.SetBranchId(BranchId: null);
                    this.xctlEntityType1.SetClientId(ClientId: null);
                    //this.xctlEntityType1.SetMemberId(MemberId: null);
                    this.xctlEntityType1.SetPersonnelId(PersonnelId: null);
                    this.xctlEntityType1.SetContactId(ContactId: null);
                    this.xctlEntityType1.SetProviderId(ProviderId: null);
                    this.xctlEntityType1.SetSubsidiaryAccountId(SubsidiaryAccountId: null);
                    this.xctlEntityType1.SetDepartmentId(DepartmentId: null);
                    this.xctlEntityType1.SetDivisionId(DivisionId: null);
                    this.xctlEntityType1.SetSectionId(SectionId: null);
                }

            }


            if (Delivery.BranchId != null)
            {
                if (Convert.ToInt32(Delivery.BranchId) > 0)
                {
                    this.BranchId = Convert.ToInt32(Delivery.BranchId);
                    this.xctlEntityType1.SetDefaultNameClass("Branch");
                    this.xctlEntityType1.SetBranchId(BranchId: Convert.ToInt32(Delivery.BranchId));
                    this.xctlEntityType1.SetCustomerId(customerId: null);
                    this.xctlEntityType1.SetClientId(ClientId: null);
                    this.xctlEntityType1.SetMemberId(MemberId: null);
                    this.xctlEntityType1.SetPersonnelId(PersonnelId: null);
                    this.xctlEntityType1.SetContactId(ContactId: null);
                    this.xctlEntityType1.SetProviderId(ProviderId: null);
                    this.xctlEntityType1.SetSubsidiaryAccountId(SubsidiaryAccountId: null);
                    this.xctlEntityType1.SetDepartmentId(DepartmentId: null);
                    this.xctlEntityType1.SetDivisionId(DivisionId: null);
                    this.xctlEntityType1.SetSectionId(SectionId: null);
                }
            }

            if (Delivery.PersonnelId != null)
                if (Convert.ToInt32(Delivery.PersonnelId) > 0)
                {
                    this.PersonnelId = Convert.ToInt32(Delivery.PersonnelId);
                    this.xctlEntityType1.SetDefaultNameClass("Personnel");
                    this.xctlEntityType1.SetPersonnelId(PersonnelId: Convert.ToInt32(Delivery.PersonnelId));
                    this.xctlEntityType1.SetBranchId(BranchId: null);
                    this.xctlEntityType1.SetCustomerId(customerId: null);
                    this.xctlEntityType1.SetClientId(ClientId: null);
                    this.xctlEntityType1.SetMemberId(MemberId: null);
                    //this.xctlEntityType1.SetPersonnelId(PersonnelId: null);
                    this.xctlEntityType1.SetContactId(ContactId: null);
                    this.xctlEntityType1.SetProviderId(ProviderId: null);
                    this.xctlEntityType1.SetSubsidiaryAccountId(SubsidiaryAccountId: null);
                    this.xctlEntityType1.SetDepartmentId(DepartmentId: null);
                    this.xctlEntityType1.SetDivisionId(DivisionId: null);
                    this.xctlEntityType1.SetSectionId(SectionId: null);

                }

            if (Delivery.ContactId != null)
                if (Delivery.ContactId > 0)
                {
                    this.ContactId = Convert.ToInt32(Delivery.ContactId);
                    this.xctlEntityType1.SetDefaultNameClass("Contact");
                    this.xctlEntityType1.SetContactId(ContactId: Convert.ToInt32(Delivery.ContactId));
                    this.xctlEntityType1.SetBranchId(BranchId: null);
                    this.xctlEntityType1.SetCustomerId(customerId: null);
                    this.xctlEntityType1.SetClientId(ClientId: null);
                    this.xctlEntityType1.SetMemberId(MemberId: null);
                    this.xctlEntityType1.SetPersonnelId(PersonnelId: null);
                    //this.xctlEntityType1.SetContactId(ContactId: null);
                    this.xctlEntityType1.SetProviderId(ProviderId: null);
                    this.xctlEntityType1.SetSubsidiaryAccountId(SubsidiaryAccountId: null);
                    this.xctlEntityType1.SetDepartmentId(DepartmentId: null);
                    this.xctlEntityType1.SetDivisionId(DivisionId: null);
                    this.xctlEntityType1.SetSectionId(SectionId: null);
                }

            if (Delivery.ProviderId != null)
            {
                if (Convert.ToInt32(Delivery.ProviderId) > 0)
                {
                    this.ProviderId = Convert.ToInt32(Delivery.ProviderId);
                    this.xctlEntityType1.SetDefaultNameClass("Provider");
                    this.xctlEntityType1.SetProviderId(ProviderId: Convert.ToInt32(Delivery.ProviderId));
                    this.xctlEntityType1.SetBranchId(BranchId: null);
                    this.xctlEntityType1.SetCustomerId(customerId: null);
                    this.xctlEntityType1.SetClientId(ClientId: null);
                    this.xctlEntityType1.SetContactId(ContactId: null);
                    this.xctlEntityType1.SetMemberId(MemberId: null);
                    this.xctlEntityType1.SetPersonnelId(PersonnelId: null);
                    //this.xctlEntityType1.SetProviderId(ProviderId: null);
                    this.xctlEntityType1.SetSubsidiaryAccountId(SubsidiaryAccountId: null);
                    this.xctlEntityType1.SetDepartmentId(DepartmentId: null);
                    this.xctlEntityType1.SetDivisionId(DivisionId: null);
                    this.xctlEntityType1.SetSectionId(SectionId: null);

                }
            }
            if (Delivery.SubsidiaryAccountId != null)
            {
                if (Convert.ToInt32(Delivery.SubsidiaryAccountId) > 0)
                {
                    this.SubsidiaryAccountId = Convert.ToInt32(Delivery.SubsidiaryAccountId);
                    this.xctlEntityType1.SetDefaultNameClass("Subsidiary");
                    this.xctlEntityType1.SetSubsidiaryAccountId(Convert.ToInt32(Delivery.SubsidiaryAccountId));
                    this.xctlEntityType1.SetBranchId(BranchId: null);
                    this.xctlEntityType1.SetCustomerId(customerId: null);
                    this.xctlEntityType1.SetClientId(ClientId: null);
                    this.xctlEntityType1.SetContactId(ContactId: null);
                    this.xctlEntityType1.SetMemberId(MemberId: null);
                    this.xctlEntityType1.SetPersonnelId(PersonnelId: null);
                    this.xctlEntityType1.SetProviderId(ProviderId: null);
                    //this.xctlEntityType1.SetSubsidiaryAccountId(SubsidiaryAccountId: null);
                    this.xctlEntityType1.SetDepartmentId(DepartmentId: null);
                    this.xctlEntityType1.SetDivisionId(DivisionId: null);
                    this.xctlEntityType1.SetSectionId(SectionId: null);
                }
            }

            if (Delivery.DepartmentId != null)
            {
                if (Convert.ToInt32(Delivery.DepartmentId) > 0)
                {
                    this.DepartmentId = Convert.ToInt32(Delivery.DepartmentId);
                    this.xctlEntityType1.SetDefaultNameClass("Department");
                    this.xctlEntityType1.SetDepartmentId(DepartmentId: Convert.ToInt32(Delivery.DepartmentId));
                    this.xctlEntityType1.SetBranchId(BranchId: null);
                    this.xctlEntityType1.SetCustomerId(customerId: null);
                    this.xctlEntityType1.SetClientId(ClientId: null);
                    this.xctlEntityType1.SetContactId(ContactId: null);
                    this.xctlEntityType1.SetMemberId(MemberId: null);
                    this.xctlEntityType1.SetPersonnelId(PersonnelId: null);
                    this.xctlEntityType1.SetProviderId(ProviderId: null);
                    this.xctlEntityType1.SetSubsidiaryAccountId(SubsidiaryAccountId: null);
                    //this.xctlEntityType1.SetDepartmentId(DepartmentId: null);
                    this.xctlEntityType1.SetDivisionId(DivisionId: null);
                    this.xctlEntityType1.SetSectionId(SectionId: null);

                }
            }

            if (Delivery.DivisionId != null)
            {
                if (Convert.ToInt32(Delivery.DivisionId) > 0)
                {
                    this.DivisionId = Convert.ToInt32(Delivery.DivisionId);
                    this.xctlEntityType1.SetDefaultNameClass("Division");
                    this.xctlEntityType1.SetDivisionId(DivisionId: Convert.ToInt32(Delivery.DivisionId));
                    this.xctlEntityType1.SetBranchId(BranchId: null);
                    this.xctlEntityType1.SetCustomerId(customerId: null);
                    this.xctlEntityType1.SetClientId(ClientId: null);
                    this.xctlEntityType1.SetContactId(ContactId: null);
                    this.xctlEntityType1.SetMemberId(MemberId: null);
                    this.xctlEntityType1.SetPersonnelId(PersonnelId: null);
                    this.xctlEntityType1.SetProviderId(ProviderId: null);
                    this.xctlEntityType1.SetSubsidiaryAccountId(SubsidiaryAccountId: null);
                    this.xctlEntityType1.SetDepartmentId(DepartmentId: null);
                    //this.xctlEntityType1.SetDivisionId(DivisionId: null);
                    this.xctlEntityType1.SetSectionId(SectionId: null);

                }
            }

            if (Delivery.SectionId != null)
            {
                if (Convert.ToInt32(Delivery.SectionId) > 0)
                {
                    this.SectionId = Convert.ToInt32(Delivery.SectionId);
                    this.xctlEntityType1.SetDefaultNameClass("Section");
                    this.xctlEntityType1.SetSectionId(SectionId: Convert.ToInt32(Delivery.SectionId));
                    this.xctlEntityType1.SetBranchId(BranchId: null);
                    this.xctlEntityType1.SetCustomerId(customerId: null);
                    this.xctlEntityType1.SetClientId(ClientId: null);
                    this.xctlEntityType1.SetContactId(ContactId: null);
                    this.xctlEntityType1.SetMemberId(MemberId: null);
                    this.xctlEntityType1.SetPersonnelId(PersonnelId: null);
                    this.xctlEntityType1.SetProviderId(ProviderId: null);
                    this.xctlEntityType1.SetSubsidiaryAccountId(SubsidiaryAccountId: null);
                    this.xctlEntityType1.SetDepartmentId(DepartmentId: null);
                    this.xctlEntityType1.SetDivisionId(DivisionId: null);
                    //this.xctlEntityType1.SetSectionId(SectionId: null);

                }
            }

            this.GetNextDocNo();
        }

        private void textEditDocNo_DoubleClick(object sender, EventArgs e)
        {
            this.textEditDocNo.Properties.ReadOnly = false; // DevExpress.XtraEditors.Controls.TextEditStyles.Standard;

        }

        private void textEditDocNo_ParseEditValue(object sender, DevExpress.XtraEditors.Controls.ConvertEditValueEventArgs e)
        {
            if (e.Value != null)
                if (e.Value.ToString().Length != 0)
                    if (char.IsDigit(e.Value.ToString(), 0))
                    {
                        currentSeries = Convert.ToInt32(e.Value);
                        this.GetNextDocNo();
                        //DocumentType docType = new DocumentType();
                        //string nextDocNo = docType.GetNextDocNo(this.DocCode, currentSeries);
                        //branchDocCounter.GetNextDocNo(this.DocCode, Convert.ToInt32(branchId));
                        //this.textEditDocNo.Properties.NullText = nextDocNo;
                        //this.textEditDocNo.EditValue = null;
                        e.Handled = true;
                        // docType = null;
                        //  e.DisplayValue = nextDocNo;
                    }
        }
        int branchId = 0;
        private CustomerHeaderEventArgs arg;

        public void GetNextDocNo()
        {
            // this.docType = new DocumentType();
            DocumentType docType = new DocumentType();
            BranchDocumentCounter branchDocCounter = new BranchDocumentCounter();

            // DocumentType docType = new DocumentType();
            docType.DocCode = this.DocCode;
            // if (branchId == 0 || branchId == null)
            //      branchId = Globals.DefaultBranch.BranchId;
            string assignedDocNo = branchDocCounter.GetNextDocNo(this.DocCode, Convert.ToInt32(Globals.DefaultBranch.BranchId), NextSeries: currentSeries);

            string nextDocNo = docType.GetNextDocNo(ref docType, suggestedNextSeries: currentSeries);
            this.textEditDocNo.Properties.NullText = assignedDocNo;
            // docType.GetNextDocNo(ref docType);
            //  this.lookUpEditDocNo.Properties.NullText = assignedDocNo;
            //   this.layoutControlItemDocNo.Text = this.DocCode + " No:";
            //  this.textEditDocNo.Properties.NullText = assignedDocNo;
            if (this.dateEditTransactionDate.EditValue == null)
                this.dateEditTransactionDate.EditValue = DateTime.Now;

            //   this.textEditDocReference.EditValue = doctype.GetNextDocReference();

        }

        public void ShowEntity()
        {
            this.xctlEntityType1.ShowDefinedEntity();
        }

        private void textEditReferenceDoc_Leave(object sender, EventArgs e)
        {

        }

        private void textEditReferenceDoc_Validating(object sender, CancelEventArgs e)
        {
            e.Cancel = false;
            TextEdit txt = sender as TextEdit;
            if (txt.EditValue != null && this.IsEditMode == false && !IsEditingDone && this.layoutControlItemReferenceDoc.Visible)
            {
                if (!string.IsNullOrEmpty(txt.EditValue.ToString()))
                    if (txt.EditValue.ToString().ToLower() != "n/a")
                    {
                        Enterprise.Types.GeneratedTypes.XPO.DocumentLog docLog = Enterprise.Types.GeneratedTypes.XPO.DocumentLog.GetByReferenceDoc(Enterprise.Controls.Globals.DefaultBranch.BranchId, this.DocCode, txt.EditValue.ToString());
                        if (docLog != null)
                            if (!docLog.IsCancelled)
                            {
                                e.Cancel = true;
                                if (MessageBox.Show($"Reference indicated already used by {docLog.BranchDocNo}. Allow Duplicate Entry?", "Duplicate Entry", MessageBoxButtons.YesNo) == DialogResult.Yes)
                                {
                                    e.Cancel = false;
                                }
                            }
                    }
            }

        }

        private void textEditReferenceDoc2_Validating(object sender, CancelEventArgs e)
        {
            e.Cancel = false;
            TextEdit txt = sender as TextEdit;
            if (txt.EditValue != null && this.IsEditMode == false && !IsEditingDone && this.layoutControlItemReferenceDoc.Visible)
            {
                if (!string.IsNullOrEmpty(txt.EditValue.ToString()))
                    if (txt.EditValue.ToString().ToLower() != "n/a")
                    {
                        Enterprise.Types.GeneratedTypes.XPO.DocumentLog docLog = Enterprise.Types.GeneratedTypes.XPO.DocumentLog.GetByReferenceDoc2(Enterprise.Controls.Globals.DefaultBranch.BranchId, this.DocCode, txt.EditValue.ToString());
                        if (docLog != null)
                            if (!docLog.IsCancelled)
                            {
                                e.Cancel = true;
                                if (MessageBox.Show($"Reference indicated already used by {docLog.BranchDocNo}. Allow Duplicate Entry?", "Duplicate Entry", MessageBoxButtons.YesNo) == DialogResult.Yes)
                                {
                                    e.Cancel = false;
                                }
                            }
                    }
            }

        }

        private void searchLookUpEditSalesOrder_EditValueChanged(object sender, EventArgs e)
        {
            SearchLookUpEdit val = sender as SearchLookUpEdit;
            if (val.EditValue != null)
            {
                this.SalesOrder = SalesOrder.GetBySalesOrderId(Convert.ToInt32(val.EditValue));
                if (this.SalesOrder != null)
                {
                    this.LoadSalesOrder(this.SalesOrder);
                }
            }
        }


        public void LoadSalesOrder(SalesOrder salesOrder)
        {

            // this.DocumentId = Convert.ToInt32(lok.EditValue);
            // this.SalesHeader = new SalesHeader();
            //this.SalesHeader = SalesHeader.GetByDocumentId(this.DocumentId);
            this.SalesOrder = salesOrder;
            this.CustomerId = Convert.ToInt32(salesOrder.CustomerId);
            //this.customer = new Customer();
            //this.customer = this.customer.Load(this.CustomerId);
            //this.SalesIsCash = true;
            //this.checkEditSalesIsCredit.EditValue = false;
            this.textEditReferenceDoc.EditValue = salesOrder.ReferenceDoc;
            //this.TransactionId = SalesHeader.TransactionId;
            this.dateEditTransactionDate.EditValue = salesOrder.TransactionDate;
            //lookUpEditCustomer.EditValue = CustomerId;
            //this.textEditSalesOrder.EditValue = DocumentLog.GetByDocNoByDocumentId(salesOrder.DocumentId);
            //if (customer.CustomerContactInfoId != null)
            //{
            //    buyerAddress = new ContactInfo();
            //    buyerAddress = buyerAddress.Load(Convert.ToInt32(customer.CustomerContactInfoId));

            //    this.textEditAddress.Text = buyerAddress.Address1 + buyerAddress.Address2;
            //}

            //  SetNameClass(salesOrder);

            if (arg == null)
                arg = new Enterprise.Controls.CustomerHeaderEventArgs();
            arg.SalesOrder = salesOrder;
            arg.WarehouseId = this.WarehouseID;
            RaiseOnSalesOrderSelectedEvent();
        }

        private void textEditName_EditValueChanged(object sender, EventArgs e)
        {
            if (this.DRToName != null)
            {
                if (this.DRToName.Trim() != ((TextEdit)sender).EditValue.ToString().Trim())
                    this.DRToName = ((TextEdit)sender).EditValue.ToString();
            }
            else
            {
                if (((TextEdit)sender).EditValue != null)
                    this.DRToName = ((TextEdit)sender).EditValue.ToString();
            }
        }

        private void xctlEntityType1_OnEntityTypeChangedEvent(object sender, EventArgs e)
        {
        }

        private void lookUpEditDRs_EditValueChanged(object sender, EventArgs e)
        {
            SearchLookUpEdit sndr = sender as SearchLookUpEdit;
            if (sndr.EditValue != null)
            {
                this.LoadDelivery((int)sndr.EditValue, IsDisplay: true);
                if (this.Delivery!=null)
                {
                    this.PurchaseReturn = PurchaseReturn.GetByPurchaseReturnId((int)this.Delivery.PurchaseReturnId);
                }
                RaiseOnDeliveryReceiptSelectedEvent();
            }
        }

        private void lookUpEditDRs_CloseUp(object sender, DevExpress.XtraEditors.Controls.CloseUpEventArgs e)
        {
            ((SearchLookUpEdit)sender).SaveGridLayout(this.Name);
        }

        private void lookUpEditDRs_Popup(object sender, EventArgs e)
        {
            ((SearchLookUpEdit)sender).RestoreGridLayout(this.Name);
        }

        private void xctlEntityType1_Leave(object sender, EventArgs e)
        {
            if (this.xctlEntityType1.VoucherHeaderName != null)
                this.textEditName.EditValue = this.xctlEntityType1.VoucherHeaderName;
        }

        private void mcSearchLookUpEditJobOrder_EditValueChanged(object sender, EventArgs e)
        {
            SearchLookUpEdit sndr = sender as SearchLookUpEdit;
            if (sndr.EditValue != null)
            {
                this.JobOrder = JobOrder.GetByJobOrderId(Convert.ToInt32(sndr.EditValue));
                RaiseOnJobOrderSelectedEvent();
            }

        }

        private void mcSearchLookUpEditJobOrder_CloseUp(object sender, DevExpress.XtraEditors.Controls.CloseUpEventArgs e)
        {
            McSearchLookUpEdit rcvr = sender as McSearchLookUpEdit;
            rcvr.SaveGridLayout(this.Name);
        }

        private void mcSearchLookUpEditJobOrder_Popup(object sender, EventArgs e)
        {
            McSearchLookUpEdit rcvr = sender as McSearchLookUpEdit;
            rcvr.RestoreGridLayout(this.Name);
        }

        private void radioGroupDRDocType_EditValueChanged(object sender, EventArgs e)
        {
            RadioGroup rcvr = (RadioGroup)sender;
            if (rcvr.EditValue != null)
            {
                if (Convert.ToBoolean(rcvr.EditValue))
                    this.DocCode = Enterprise.Controls.DocumentTypeCodes.CommercialDeliveryReceiptDocumentCode;
                else
                    this.DocCode = Enterprise.Controls.DocumentTypeCodes.DeliveryReceiptDocumentCode;
            }
            else
                this.DocCode = Enterprise.Controls.DocumentTypeCodes.CommercialDeliveryReceiptDocumentCode;
            this.GetNextDocNo();
        }

        private void mcSearchLookUpEditPRNo_CloseUp(object sender, DevExpress.XtraEditors.Controls.CloseUpEventArgs e)
        {
            McSearchLookUpEdit seacrhLookup = sender as McSearchLookUpEdit;
            seacrhLookup.SaveGridLayout(this.Name);
        }

        private void mcSearchLookUpEditPRNo_Popup(object sender, EventArgs e)
        {
            McSearchLookUpEdit seacrhLookup = sender as McSearchLookUpEdit;
            seacrhLookup.RestoreGridLayout(this.Name);

        }

        public int? PurchaseRequestId
        {
            get;
            set;
        }

        private void mcSearchLookUpEditPRNo_EditValueChanged(object sender, EventArgs e)
        {
            McSearchLookUpEdit lok = sender as McSearchLookUpEdit;
            if (lok != null)
                if (lok.EditValue != null)
                {
                    PurchaseRequest pr = PurchaseRequest.GetByPurchaseRequestId(Convert.ToInt32(lok.EditValue));
                    if (pr != null)
                    {
                        this.PurchaseRequestId = pr.PurchaseRequestId;
                        // this.pQHeaderViewTableAdapter.FillByPurchaseRequestId(this.enterpriseDataset.PQHeaderView, pr.PurchaseRequestId);

                        //if (pr.RequestedBy > 0)
                        //{
                        //    Personnel pers = Personnel.GetByPersonnelId(Convert.ToInt32(pr.RequestedBy));
                        //    this.comboBoxEditPurchaser.Properties.NullText = pers.Fullname;
                        //}

                        RaiseOnPurchaseRequestSelectedEvent();
                    }
                }

        }

        public string SelectedHostBranchIds
        {
            get;
            set;
        }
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

        }

       
        private void checkEditIsDoNotUpdateInventory_CheckedChanged(object sender, EventArgs e)
        {
            if (updateInventoryEventArg == null)
                updateInventoryEventArg = new UpdateInventoryEventArgs();
            updateInventoryEventArg.IsDoNotUpdateInventory = this.checkEditIsDoNotUpdateInventory.Checked;

            RaiseOnIsDoNotUpdateInventorySelectedEvent();

        }

        private void xctlEntityType1_OnClientSelectedEvent(object sender, EventArgs e)
        {
            this.Provider = null;
            this.Personnel = null;
            this.Contact = null;
            this.Client = null;
            this.Customer = null;
            this.Member = null;
            this.Branch = null;
            this.Subsidiary = null;
            this.Department = null;
            this.Division = null;
            this.Section = null;

            IsDRToClient = true;


            if (sender != null)
            {
                xctlEntityType lok = sender as xctlEntityType;

                if (lok.ClientId != null)
                {

                    this.Client = Client.GetByClientId(Convert.ToInt32(lok.ClientId));
                    if (Client != null)
                    {
                        this.ClientId = Client.ClientId;
                        this.textEditName.EditValue = this.Client.ClientName;
                        this.radioGroupNameClass.EditValue = "client";

                        buyerAddress = null;

                        buyerAddress = ContactInfo.GetByContactInfoId(Convert.ToInt32(Client.ClientContactInfoId));
                        if (buyerAddress != null)
                        {
                            if (this.textEditAddress == null)
                                this.textEditAddress = new TextEdit();
                            this.textEditAddress.Text = buyerAddress.Address1 + buyerAddress.Address2;
                        }
                        RaiseOnClientSelectedEvent();
                    }

                }
            }
        }

        private void xctlEntityType1_OnDepartmentSelectedEvent(object sender, EventArgs e)
        {

            this.Provider = null;
            this.Personnel = null;
            this.Contact = null;
            this.Client = null;
            this.Customer = null;
            this.Member = null;
            this.Branch = null;
            this.Subsidiary = null;
            this.Department = null;
            this.Division = null;
            this.Section = null;

            IsDRToDepartment = true;


            if (sender != null)
            {
                xctlEntityType lok = sender as xctlEntityType;

                if (lok.DepartmentId != null)
                {

                    this.Department = Department.GetByDepartmentId(Convert.ToInt32(lok.DepartmentId));
                    if (Department != null)
                    {
                        this.DepartmentId = Department.DepartmentId;
                        this.textEditName.EditValue = this.Department.DepartmentName;
                        this.radioGroupNameClass.EditValue = "department";

                        buyerAddress = null;

                        buyerAddress = ContactInfo.GetByContactInfoId(Convert.ToInt32(Department.ContactInfoId));
                        if (buyerAddress != null)
                        {
                            if (this.textEditAddress == null)
                                this.textEditAddress = new TextEdit();
                            this.textEditAddress.Text = buyerAddress.Address1 + buyerAddress.Address2;
                        }
                        RaiseOnDepartmentSelectedEvent();
                    }

                }
            }


        }

        private void xctlEntityType1_OnDivisionSelectedEvent(object sender, EventArgs e)
        {
            this.Provider = null;
            this.Personnel = null;
            this.Contact = null;
            this.Client = null;
            this.Customer = null;
            this.Member = null;
            this.Branch = null;
            this.Subsidiary = null;
            this.Department = null;
            this.Division = null;
            this.Section = null;

            IsDRToDivision = true;


            if (sender != null)
            {
                xctlEntityType lok = sender as xctlEntityType;

                if (lok.DivisionId != null)
                {

                    this.Division = Division.GetByDivisionId(Convert.ToInt32(lok.DivisionId));
                    if (Division != null)
                    {
                        this.DivisionId = Division.DivisionId;
                        this.textEditName.EditValue = this.Division.DivisionName;
                        this.radioGroupNameClass.EditValue = "division";

                        buyerAddress = null;

                        buyerAddress = ContactInfo.GetByContactInfoId(Convert.ToInt32(Division.ContactInfoId));
                        if (buyerAddress != null)
                        {
                            if (this.textEditAddress == null)
                                this.textEditAddress = new TextEdit();
                            this.textEditAddress.Text = buyerAddress.Address1 + buyerAddress.Address2;
                        }
                        RaiseOnDivisionSelectedEvent();
                    }

                }
            }

        }

        private void xctlEntityType1_OnSectionSelectedEvent(object sender, EventArgs e)
        {
            this.Provider = null;
            this.Personnel = null;
            this.Contact = null;
            this.Client = null;
            this.Customer = null;
            this.Member = null;
            this.Branch = null;
            this.Subsidiary = null;
            this.Department = null;
            this.Division = null;
            this.Section = null;

            IsDRToSection = true;


            if (sender != null)
            {
                xctlEntityType lok = sender as xctlEntityType;

                if (lok.SectionId != null)
                {

                    this.Section = Section.GetBySectionId(Convert.ToInt32(lok.SectionId));
                    if (Section != null)
                    {
                        this.SectionId = Section.SectionId;
                        this.textEditName.EditValue = this.Section.SectionName;
                        this.radioGroupNameClass.EditValue = "section";

                        buyerAddress = null;

                        buyerAddress = ContactInfo.GetByContactInfoId(Convert.ToInt32(Section.ContactInfoId));
                        if (buyerAddress != null)
                        {
                            if (this.textEditAddress == null)
                                this.textEditAddress = new TextEdit();
                            this.textEditAddress.Text = buyerAddress.Address1 + buyerAddress.Address2;
                        }
                        RaiseOnSectionSelectedEvent();
                    }

                }
            }

        }
    }
}


