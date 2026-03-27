

using DevExpress.CodeParser;
using DevExpress.Web.Internal.XmlProcessor;
using DevExpress.Xpo;
using DevExpress.XtraDiagram.Base;
using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Controls ;
using DevExpress.XtraGrid.Views.Grid;
using DevExpress.XtraLayout;
using DevExpress.XtraReports.UI;
using Enterprise.Controls.Helpers;
using Enterprise.Controls.Liquidation;
using Enterprise.Types.Generated.XPO.Coop;
using Enterprise.Types.Generated.XPO.Database;
using Enterprise.Types.Generated.XPO.HelperClasses;
using Enterprise.Types.GeneratedTypes.XPO;
using McREAD.GlobalClasses;
using McREAD.Utilities;
using McREAD.Utilities.Helpers;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Linq;
using System.Windows.Forms;
using dx1 = DevExpress.XtraEditors;
using Member = Enterprise.Types.Generated.XPO.Coop.Member;
using PopupMenuShowingEventArgs = DevExpress.XtraGrid.Views.Grid.PopupMenuShowingEventArgs;
using VoucherDetail = Enterprise.Types.GeneratedTypes.XPO.VoucherDetail;

namespace Enterprise.Controls
{
    public partial class xctlRRHeader : Enterprise.Controls.DerivedClasses.McControl
    {
        #region "Properties"
        //private bool _IsValid;
        int? personnelId;
        int? memberId;
        int? branchId;
        int? contactId;
        int? customerId;
        int? clientId;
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
        Member member;
        Client client;
        Provider supplier;
        SubsidiaryAccount subsidiaryAccount;

        private ContactInfo customerAddress;
        private DateTime _DueDate;


        //public string DocCode
        //{
        //    get;
        //    set;
        //}
        public bool IsItemsExtractedFrom_PO
        {
            get; set;
        }
        public DateTime DueDate
        {
            get { return _DueDate; }
            set { _DueDate = value; }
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

        public Client Client
        {
            get { return client; }
            set
            {
                client = value;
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


        public int StockReceiptId
        {
            get { return _StockReceiptId; }
            set
            {
                _StockReceiptId = value;
            }
        }
        public int? SalesReturnId
        {
            get;
            set;
        }

        public int StockBeginningBalanceHeaderId
        {
            get { return _StockBeginningBalanceHeaderId; }
            set
            {
                _StockBeginningBalanceHeaderId = value;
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

        private bool _IsStockReceiptOnly = false;
        public bool IsBeginningBalance
        {
            get { return _IsStockReceiptOnly; }
            set
            {
                _IsStockReceiptOnly = value;
            }
        }

        public bool IsStockReplacement { get; private set; }
        public bool IsSalesReturn { get; private set; }

        private bool _IsConsignment = false;
        public bool IsConsignment
        {
            get { return _IsConsignment; }
            set
            {
                _IsConsignment = value;
            }
        }

        public bool IsStockTransfer
        {
            get;
            set;

        }
        public int PurchaseOrderId
        {
            get { return _PurchaseOrderId; }
            set
            {
                _PurchaseOrderId = value;
            }
        }


        private bool _PurchaseIsCash;
        public bool PurchaseIsCash
        {
            get { return _PurchaseIsCash; }
            set
            {
                _PurchaseIsCash = value;
            }
        }


        private Personnel _Personnel;
        public Personnel LoggedPersonnel
        {
            get { return _Personnel; }
            set { _Personnel = value; }
        }


        //public Provider Provider
        //{
        //    get { return _Provider; }
        //    set { _Provider = value; }
        //}

        private int? _ProviderId;
        public int? ProviderId
        {
            get { return _ProviderId; }
            set
            {
                _ProviderId = value;
            }
        }


        public int? CustomerId
        {
            get { return customerId; }
            set
            {
                customerId = value;
            }
        }

        public int? ClientId
        {
            get { return clientId; }
            set
            {
                clientId = value;
            }
        }
        public int? ContactId
        {
            get { return contactId; }
            set
            {
                contactId = value;
            }
        }

        public int? BranchId
        {
            get { return branchId; }
            set
            {
                branchId = value;
            }
        }

        public int? MemberId
        {
            get { return memberId; }
            set
            {
                memberId = value;
            }
        }


        public int? PersonnelId
        {
            get { return personnelId; }
            set
            {
                personnelId = value;
            }
        }

        public int? DepartmentId
        {
            get;
            set;
        }

        public int? DivisionId
        {
            get;
            set;
        }

        public int? SectionId
        {
            get;
            set;
        }


        private bool _PurchaseIsCredit = false;
        public bool PurchaseIsCredit
        {
            get { return _PurchaseIsCredit; }
            set
            {
                _PurchaseIsCredit = value;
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
        private int _TransactionId2;
        public int TransactionIdEdit
        {
            get { return _TransactionId2; }
            set
            {
                _TransactionId2 = value;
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

        public decimal FreightCharge
        {
            get;
            set;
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


        public PurchaseOrder POHeader
        {
            get { return _POHeader; }
            set
            {
                _POHeader = value;
            }
        }

        public int WarehouseID
        {
            get;
            set;
        }

        public int DeliveryId
        {
            get;
            set;
        }

        //public Branch Branch
        //{
        //    get;
        //    set;
        //}

        public Delivery DRHeader
        {
            get;
            set;
        }
        public StockReceipt RRHeader
        {
            get;
            set;
        }

        public SalesReturn SRHeader
        {
            get;
            set;
        }
        public bool IsDoNotUpdateInventory
        {
            get;
            set;
        }
        public int SubsidiaryAccountId { get; private set; }

        public DocumentInfoView DRdocInfo
        {
            get;
            set;
        }

        public DocumentInfoView RRdocInfo
        {
            get;
            set;
        }

        #endregion "Properties"

        #region "Events"
        public delegate void OnStockReceiptSelectedEventHandler(object sender, EventArgs e);

        // Declare the event.
        public event OnStockReceiptSelectedEventHandler OnStockReceiptSelectedEvent;

        // Wrap the event in a protected virtual method
        // to enable derived classes to raise the event.
        protected virtual void RaiseOnStockReceiptSelectedEvent()
        {
            // Raise the event by using the () operator.
            if (OnStockReceiptSelectedEvent != null)
                OnStockReceiptSelectedEvent(this, new EventArgs());
        }

        public delegate void OnDeliverySelectedEventHandler(object sender, EventArgs e);

        // Declare the event.
        public event OnDeliverySelectedEventHandler OnDeliverySelectedEvent;

        // Wrap the event in a protected virtual method
        // to enable derived classes to raise the event.
        protected virtual void RaiseOnDeliverySelectedEvent()
        {
            // Raise the event by using the () operator.
            if (OnDeliverySelectedEvent != null)
                OnDeliverySelectedEvent(this, new EventArgs());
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

        public delegate void OnStockBeginningBalanceHeaderSelectedEventHandler(object sender, EventArgs e);

        // Declare the event.
        public event OnStockBeginningBalanceHeaderSelectedEventHandler OnStockBeginningBalanceHeaderSelectedEvent;

        // Wrap the event in a protected virtual method
        // to enable derived classes to raise the event.
        protected virtual void RaiseOnStockBeginningBalanceHeaderSelectedEvent()
        {
            // Raise the event by using the () operator.
            if (OnStockBeginningBalanceHeaderSelectedEvent != null)
                OnStockBeginningBalanceHeaderSelectedEvent(this, new EventArgs());
        }
        public delegate void OnPurchaseOrderSelectedEventHandler(object sender, EventArgs e);

        // Declare the event.
        public event OnPurchaseOrderSelectedEventHandler OnPurchaseOrderSelectedEvent;

        // Wrap the event in a protected virtual method
        // to enable derived classes to raise the event.
        protected virtual void RaiseOnPurchaseOrderSelectedEvent()
        {
            // Raise the event by using the () operator.
            if (OnPurchaseOrderSelectedEvent != null)
                OnPurchaseOrderSelectedEvent(this, new EventArgs());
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

        public xctlRRHeader()
        {
            InitializeComponent();

        }
        private void lookUpEdit1_EditValueChanged(object sender, EventArgs e)
        {
            LookUpEdit lok = sender as LookUpEdit;
            if (lok.EditValue != null)
            {
                Provider = null;
                Provider = new Provider();

                this.ProviderId = Convert.ToInt32(lok.EditValue);

                Provider = Provider.Load(Convert.ToInt32(lok.EditValue));

                supplierAddress = new ContactInfo();
                supplierAddress = supplierAddress.Load(Convert.ToInt32(Provider.ContactInfoId));
                this.textEditAddress.Text = supplierAddress.Address1 + supplierAddress.Address2;
                RaiseOnProviderSelectedEvent();
                //provider = null;
            }
        }

        public void Clear()
        {
            this.ClearEditItems();
            //foreach (Control child in this.Controls)
            //{
            //    if (child is LayoutControl)
            //    {
            //        LayoutControl layoutControl = child as LayoutControl;

            //        SaveLayoutControlItems(childKey, layoutControl);

            //    }
            //    if (child is SplitContainerControl)
            //    {


            //        dx1.SplitContainerControl ctrl = child as dx1.SplitContainerControl;
            //        if (ctrl.Name != string.Empty)
            //        {

            //        }
            //    }
            //}
        }


        public string SourceEntityName
        {
            get;
            set;
        }

        public int StockReceiptMode
        {
            get;
            set;
        }
        public StockReceipt SaveRRHeader(out int? previousProviderId, out decimal? previousTotalCost, bool IsEditOnly = false, string referenceDoc2 = null, DevExpress.Xpo.Session session = null)
        {
            if (session == null)
            {
                if (XpoDefault.Session == null)
                    session = new Session();
                else
                    session = new Session();
            }

            //using (session)


            // StockReceipt RRHeader;
            DocumentLog docLog;

            previousProviderId = null;
            previousTotalCost = null;

            //  session.BeginNestedUnitOfWork();
            //try
            //{
            if (lookUpEditProvider.EditValue != null || xctlEntityType1.IsEntitySelected)
            {
                if (referenceDoc2 == null)
                {
                    if (this.lookUpEditPONo.EditValue != null)
                        referenceDoc2 = this.lookUpEditPONo.Text;
                    if (this.lookUpEditDRNo.EditValue != null)
                        referenceDoc2 = this.lookUpEditDRNo.Text;
                }

                if (!IsEditOnly)
                {
                    RRHeader = new StockReceipt();
                    docLog = new DocumentLog();
                    RRHeader.TransactionDate = Convert.ToDateTime(this.dateEditTransactionDate.EditValue);

                    RRHeader.DocumentId = docLog.GetNextDocNo(this.DocCode, Convert.ToInt32
                      (Globals.LoggedPersonnel.PersonnelId), Convert.ToDateTime(RRHeader.TransactionDate), Globals.DefaultBranch.BranchId, session: session,
                      currentSeries, lastDocReference: this.textEditReferenceDoc.Text, DocReference2: referenceDoc2);

                    if (RRHeader.DocumentId == 0)
                    {
                        throw new InvalidOperationException();
                    }

                }
                else
                {
                    RRHeader = StockReceipt.GetByStockReceiptId(this.StockReceiptId, session);
                    //stockReceipt.TransactionDate = Convert.ToDateTime(this.dateEditTransactionDate.EditValue);
                    if (RRHeader.ProviderId != Convert.ToInt32(this.lookUpEditProvider.EditValue))
                        previousProviderId = Convert.ToInt32(this.lookUpEditProvider.EditValue);
                    previousTotalCost = RRHeader.TotalCost;
                }

                RRHeader.TotalCost = this.TotalCost;

                RRHeader.FreightCharge = this.FreightCharge;


                RRHeader.TransactionDate = Convert.ToDateTime(this.dateEditTransactionDate.EditValue);

                TransactionLog transLog = new TransactionLog();
                this.Provider = new Provider();
                //if (this.comboBoxEditPersonnel.EditValue != null)
                //{
                //    Personnel personnel1 = new Personnel();
                //    personnel1 = personnel1.Load(Convert.ToInt32(this.comboBoxEditPersonnel.EditValue));
                //    this.LoggedPersonnel = personnel1;
                //}
                //else
                this.LoggedPersonnel = Globals.LoggedPersonnel;

                if (this.lookUpEditProvider.EditValue != null)
                {
                    RRHeader.ProviderId = Convert.ToInt32(this.lookUpEditProvider.EditValue);
                    this.Provider = Provider.Load(Convert.ToInt32(this.lookUpEditProvider.EditValue));
                }

                string stockSourceEntityName = string.Empty;
                if (Provider != null)
                    if (Provider.ProviderName != null)
                    {
                        stockSourceEntityName = Provider.ProviderName;
                        SourceEntityName = Provider.ProviderName.Trim();

                    }
                if (this.xctlEntityType1.IsBranch)
                {
                    stockSourceEntityName = Branch.GetByBranchId((int)this.xctlEntityType1.BranchId).BranchCode;
                    SourceEntityName = stockSourceEntityName;
                }

                // if (this.xctlEntityType1.Visible)
                if (this.xctlEntityType1.IsEntitySelected)
                {
                    stockSourceEntityName = this.xctlEntityType1.VoucherHeaderName;
                    //  SourceEntityName = this.xctlEntityType1.VoucherHeaderName;

                    if (this.xctlEntityType1.ProviderId != null)
                        RRHeader.ProviderId = this.xctlEntityType1.ProviderId;
                    if (this.xctlEntityType1.CustomerId != null)
                        RRHeader.CustomerId = this.xctlEntityType1.CustomerId;
                    if (this.xctlEntityType1.ContactId != null)
                        RRHeader.ContactId = this.xctlEntityType1.ContactId;
                    if (this.xctlEntityType1.PersonnelId != null)
                        RRHeader.PersonnelId = this.xctlEntityType1.PersonnelId;
                    if (this.xctlEntityType1.MemberId != null)
                        RRHeader.MemberId = this.xctlEntityType1.MemberId;
                    if (this.xctlEntityType1.BranchId != null)
                        RRHeader.BranchId = this.xctlEntityType1.BranchId;
                    if (this.xctlEntityType1.SubsidiaryAccountId != null)
                        RRHeader.SubsidiaryAccountId = this.xctlEntityType1.SubsidiaryAccountId;
                    if (this.xctlEntityType1.ClientId != null)
                        RRHeader.ClientId = this.xctlEntityType1.ClientId;

                }


                if (IsEditOnly)
                {

                    this.TransactionIdEdit = transLog.GetTransactionLogId(Convert.ToInt32(Enterprise.Controls.Globals.LoggedPersonnel.PersonnelId), Convert.ToDateTime(this.dateEditTransactionDate.EditValue), stockSourceEntityName + " Amount: " + Convert.ToString(this.TotalCost), "RR-Edit", Globals.DefaultBranch, "RR-Edit", MACAddress: Enterprise.Controls.Globals.System_MAC_Address, documentId: RRHeader.DocumentId);
                    this.TransactionId = transLog.TransactionId;
                }
                else
                {
                    transLog.GetTransactionLogId(Convert.ToInt32(Enterprise.Controls.Globals.LoggedPersonnel.PersonnelId), Convert.ToDateTime(this.dateEditTransactionDate.EditValue), stockSourceEntityName + " Amount: " + Convert.ToString(this.TotalCost), "RR-Entry", hostBranch: Globals.DefaultBranch, MACAddress: Enterprise.Controls.Globals.System_MAC_Address, documentId: RRHeader.DocumentId);
                    this.TransactionId = transLog.TransactionId;
                    RRHeader.TransactionId = this.TransactionId;
                }

                if (this.comboBoxEditPersonnel.EditValue != null)
                    RRHeader.StockReceivedBy = Convert.ToInt32(this.comboBoxEditPersonnel.EditValue);
                else
                    RRHeader.StockReceivedBy = Enterprise.Controls.Globals.LoggedPersonnel.PersonnelId;

                RRHeader.DueDate = Convert.ToDateTime(this.dateEditDueDate.EditValue);

                if (this.PurchaseOrderId > 0)
                    RRHeader.PurchaseOrderId = this.PurchaseOrderId;

                RRHeader.IsCancelled = false;
                RRHeader.IsConsignment = this.IsConsignment;

                if (this.textEditReferenceDoc.Text != "")
                {
                    RRHeader.ReferenceDoc = this.textEditReferenceDoc.Text;
                }

                if (this.DeliveryId > 0)
                {
                    if (DRHeader.Session.Equals(Globals.DataSessions.SessionMain))
                    {
                        RRHeader.DeliveryId = this.DeliveryId;
                        this.DRHeader.IsDelivered = true;
                        this.DRHeader.IsInTransit = false;
                        this.DRHeader.Status = Convert.ToByte(Enterprise.Controls.Globals.ItemStatus.Delivered);

                        if (this.DRHeader.StockRequestId > 0)
                        {
                            StockRequest stockRequest = StockRequest.GetByStockRequestId((int)this.DRHeader.StockRequestId, session: Globals.DataSessions.SessionMain);
                            if (stockRequest != null)
                            {
                                stockRequest.IsDelivered = true;
                                stockRequest.Status = Convert.ToByte(Enterprise.Controls.Globals.ItemStatus.Delivered);

                                stockRequest.IsInTransit = false;
                                stockRequest.Save();
                                stockRequest.Reload();
                            }
                        }

                        DRHeader.Save();
                        DRHeader.Reload();

                        this.DRHeader = Delivery.GetByDeliveryId((int)this.DeliveryId);
                        if (this.DRHeader != null)
                        {
                            this.DRHeader.IsDelivered = true;
                            this.DRHeader.IsInTransit = false;
                            this.DRHeader.Status = Convert.ToByte(Enterprise.Controls.Globals.ItemStatus.Delivered);
                            if (this.DRHeader.StockRequestId > 0)
                            {
                                StockRequest stockRequest = StockRequest.GetByStockRequestId((int)this.DRHeader.StockRequestId);
                                if (stockRequest != null)
                                {
                                    stockRequest.IsDelivered = true;
                                    stockRequest.Status = Convert.ToByte(Enterprise.Controls.Globals.ItemStatus.Delivered);

                                    stockRequest.IsInTransit = false;
                                    stockRequest.Save();
                                    stockRequest.Reload();
                                }
                            }
                            this.DRHeader.Save();
                            this.DRHeader.Reload();
                        }
                    }
                    else
                    {
                        RRHeader.DeliveryId = this.DeliveryId;
                        this.DRHeader.IsDelivered = true;
                        this.DRHeader.IsInTransit = false;
                        this.DRHeader.Status = Convert.ToByte(Enterprise.Controls.Globals.ItemStatus.Delivered);

                        if (this.DRHeader.StockRequestId > 0)
                        {
                            StockRequest stockRequest = StockRequest.GetByStockRequestId((int)this.DRHeader.StockRequestId);
                            stockRequest.IsDelivered = true;
                            stockRequest.Status = Convert.ToByte(Enterprise.Controls.Globals.ItemStatus.Delivered);

                            stockRequest.IsInTransit = false;
                            stockRequest.Save();
                            stockRequest.Reload();
                        }
                        DRHeader.Save();
                        DRHeader.Reload();
                    }
                }
                RRHeader.HostBranchId = Enterprise.Controls.Globals.DefaultBranch.BranchId;
                if (this.textEditRR_Remarks.EditValue != null)
                    RRHeader.Remarks = this.textEditRR_Remarks.EditValue.ToString();
                RRHeader.Save();
                RRHeader.Reload();
                this.DocumentId = Convert.ToInt32(RRHeader.DocumentId);
                return RRHeader;
            }
            else if (this.Branch != null)
            {
                // DocumentLog docLog = new DocumentLog();
                //  StockReceipt stockReceipt = new StockReceipt();
                TransactionLog transLog = new TransactionLog();
                if (!IsEditOnly)
                {
                    RRHeader = new StockReceipt();
                    docLog = new DocumentLog();
                    RRHeader.TransactionDate = Convert.ToDateTime(this.dateEditTransactionDate.EditValue);

                    RRHeader.DocumentId = docLog.GetNextDocNo(this.DocCode, Convert.ToInt32
                  (Globals.LoggedPersonnel.PersonnelId), Convert.ToDateTime(RRHeader.TransactionDate), Globals.DefaultBranch.BranchId, null,
                  currentSeries, lastDocReference: this.textEditReferenceDoc.Text);

                }
                else
                {
                    RRHeader = StockReceipt.GetByStockReceiptId(this.StockReceiptId);
                }
                //if (this.comboBoxEditPersonnel.EditValue != null)
                //{
                //    Personnel personnel1 = new Personnel();
                //    personnel1 = personnel1.Load(Convert.ToInt32(this.comboBoxEditPersonnel.EditValue));
                //    this.LoggedPersonnel = personnel1;
                //}
                //else
                this.LoggedPersonnel = Globals.LoggedPersonnel;
                if (!IsEditOnly)
                {
                    transLog.GetTransactionLogId(Convert.ToInt32(this.comboBoxEditPersonnel.EditValue), Convert.ToDateTime(this.dateEditTransactionDate.EditValue), Convert.ToString(this.Branch.BranchCode) + " Amount: " + Convert.ToString(this.TotalCost), "RR-Entry", hostBranch: Globals.DefaultBranch, MACAddress: Enterprise.Controls.Globals.System_MAC_Address, documentId: RRHeader.DocumentId);
                    this.TransactionId = transLog.TransactionId;
                    RRHeader.TransactionId = this.TransactionId;
                }
                else
                {
                    transLog.GetTransactionLogId(Convert.ToInt32(this.comboBoxEditPersonnel.EditValue), Convert.ToDateTime(this.dateEditTransactionDate.EditValue), Convert.ToString(this.Branch.BranchCode) + " Amount: " + Convert.ToString(this.TotalCost), "RR-Edit", hostBranch: Globals.DefaultBranch, MACAddress: Enterprise.Controls.Globals.System_MAC_Address, documentId: RRHeader.DocumentId);
                    this.TransactionId = Convert.ToInt32(RRHeader.TransactionId);
                    RRHeader.TransactionId = this.TransactionId;
                }

                RRHeader.TotalCost = this.TotalCost;

                if (this.comboBoxEditPersonnel.EditValue != null)
                    RRHeader.StockReceivedBy = Convert.ToInt32(this.comboBoxEditPersonnel.EditValue);
                else
                    RRHeader.StockReceivedBy = this.LoggedPersonnel.PersonnelId;

                RRHeader.DueDate = Convert.ToDateTime(this.dateEditDueDate.EditValue);

                RRHeader.BranchId = Convert.ToInt32(this.Branch.BranchId);

                if (this.DeliveryId > 0)
                {
                    RRHeader.DeliveryId = this.DeliveryId;
                    Delivery dr = Delivery.GetByDeliveryId(this.DeliveryId, session);
                    if (dr != null)
                    {
                        dr.IsDelivered = true;
                        dr.Save();
                    }
                }
                RRHeader.IsCancelled = false;
                RRHeader.IsConsignment = this.IsConsignment;
                if (this.textEditReferenceDoc.Text != "")
                {
                    RRHeader.ReferenceDoc = this.textEditReferenceDoc.Text;
                }
                RRHeader.BranchId = Enterprise.Controls.Globals.DefaultBranch.BranchId;
                RRHeader.Save();
                RRHeader.Reload();
                this.DocumentId = Convert.ToInt32(RRHeader.DocumentId);

                // session.CommitTransactionAsync();
                return RRHeader;

            }
            else
                return null;
            //}
            //catch (Exception err)
            //{
            //    session.DropChanges();
            //    session.RollbackTransaction();
            //    MessageBox.Show(err.Message + "\n Saving Aborted");
            //    return null;
            //}

        }

        public SalesReturn SaveSRHeader(out int? previousProviderId, out decimal? previousTotalCost, bool IsEditOnly = false, string referenceDoc2 = null, DevExpress.Xpo.Session session = null)
        {
            if (session == null)
            {
                if (XpoDefault.Session == null)
                    session = new Session();
                else
                    session = new Session();
            }

            //using (session)


            // SalesReturn SRHeader;
            DocumentLog docLog;

            previousProviderId = null;
            previousTotalCost = null;

            //  session.BeginNestedUnitOfWork();
            //try
            //{
            if (lookUpEditProvider.EditValue != null || xctlEntityType1.IsEntitySelected)
            {
                if (referenceDoc2 == null)
                {
                    if (this.lookUpEditPONo.EditValue != null)
                        referenceDoc2 = this.lookUpEditPONo.Text;
                    if (this.lookUpEditDRNo.EditValue != null)
                        referenceDoc2 = this.lookUpEditDRNo.Text;
                }

                if (!IsEditOnly)
                {
                    SRHeader = new SalesReturn();
                    docLog = new DocumentLog();
                    SRHeader.TransactionDate = Convert.ToDateTime(this.dateEditTransactionDate.EditValue);

                    SRHeader.DocumentId = docLog.GetNextDocNo("SR", Convert.ToInt32
                      (Globals.LoggedPersonnel.PersonnelId), Convert.ToDateTime(SRHeader.TransactionDate), Globals.DefaultBranch.BranchId, session: session,
                      currentSeries, lastDocReference: this.textEditReferenceDoc.Text, DocReference2: referenceDoc2);

                    if (SRHeader.DocumentId == 0)
                    {
                        throw new InvalidOperationException();
                    }

                }
                else
                {
                    SRHeader = SalesReturn.GetBySalesReturnId(Convert.ToInt32(this.SalesReturnId), session);
                    //salesReturn.TransactionDate = Convert.ToDateTime(this.dateEditTransactionDate.EditValue);
                    if (SRHeader.ProviderId != Convert.ToInt32(this.lookUpEditProvider.EditValue))
                        previousProviderId = Convert.ToInt32(this.lookUpEditProvider.EditValue);
                    previousTotalCost = SRHeader.TotalCost;
                }

                SRHeader.TotalCost = this.TotalCost;

                SRHeader.FreightCharge = this.FreightCharge;


                SRHeader.TransactionDate = Convert.ToDateTime(this.dateEditTransactionDate.EditValue);

                TransactionLog transLog = new TransactionLog();
                this.Provider = new Provider();
                //if (this.comboBoxEditPersonnel.EditValue != null)
                //{
                //    Personnel personnel1 = new Personnel();
                //    personnel1 = personnel1.Load(Convert.ToInt32(this.comboBoxEditPersonnel.EditValue));
                //    this.LoggedPersonnel = personnel1;
                //}
                //else
                this.LoggedPersonnel = Globals.LoggedPersonnel;

                if (this.lookUpEditProvider.EditValue != null)
                {
                    SRHeader.ProviderId = Convert.ToInt32(this.lookUpEditProvider.EditValue);
                    this.Provider = Provider.Load(Convert.ToInt32(this.lookUpEditProvider.EditValue));
                }

                string stockSourceEntityName = string.Empty;
                if (Provider != null)
                    if (Provider.ProviderName != null)
                    {
                        stockSourceEntityName = Provider.ProviderName;
                        SourceEntityName = Provider.ProviderName.Trim();

                    }
                if (this.xctlEntityType1.IsBranch)
                {
                    stockSourceEntityName = Branch.GetByBranchId((int)this.xctlEntityType1.BranchId).BranchCode;
                    SourceEntityName = stockSourceEntityName;
                }

                // if (this.xctlEntityType1.Visible)
                if (this.xctlEntityType1.IsEntitySelected)
                {
                    stockSourceEntityName = this.xctlEntityType1.VoucherHeaderName;
                    //  SourceEntityName = this.xctlEntityType1.VoucherHeaderName;

                    if (this.xctlEntityType1.ProviderId != null)
                        SRHeader.ProviderId = this.xctlEntityType1.ProviderId;
                    if (this.xctlEntityType1.CustomerId != null)
                        SRHeader.CustomerId = this.xctlEntityType1.CustomerId;
                    if (this.xctlEntityType1.ContactId != null)
                        SRHeader.ContactId = this.xctlEntityType1.ContactId;
                    if (this.xctlEntityType1.PersonnelId != null)
                        SRHeader.PersonnelId = this.xctlEntityType1.PersonnelId;
                    if (this.xctlEntityType1.MemberId != null)
                        SRHeader.MemberId = this.xctlEntityType1.MemberId;
                    if (this.xctlEntityType1.BranchId != null)
                        SRHeader.BranchId = this.xctlEntityType1.BranchId;
                    if (this.xctlEntityType1.SubsidiaryAccountId != null)
                        SRHeader.SubsidiaryAccountId = this.xctlEntityType1.SubsidiaryAccountId;
                    if (this.xctlEntityType1.ClientId != null)
                        SRHeader.ClientId = this.xctlEntityType1.ClientId;

                }


                if (IsEditOnly)
                {

                    this.TransactionIdEdit = transLog.GetTransactionLogId(Convert.ToInt32(Enterprise.Controls.Globals.LoggedPersonnel.PersonnelId), Convert.ToDateTime(this.dateEditTransactionDate.EditValue), stockSourceEntityName + " Amount: " + Convert.ToString(this.TotalCost), "RR-Edit", Globals.DefaultBranch, "RR-Edit", MACAddress: Enterprise.Controls.Globals.System_MAC_Address, documentId: SRHeader.DocumentId);
                    this.TransactionId = transLog.TransactionId;
                }
                else
                {
                    transLog.GetTransactionLogId(Convert.ToInt32(Enterprise.Controls.Globals.LoggedPersonnel.PersonnelId), Convert.ToDateTime(this.dateEditTransactionDate.EditValue), stockSourceEntityName + " Amount: " + Convert.ToString(this.TotalCost), "RR-Entry", hostBranch: Globals.DefaultBranch, MACAddress: Enterprise.Controls.Globals.System_MAC_Address, documentId: SRHeader.DocumentId);
                    this.TransactionId = transLog.TransactionId;
                    SRHeader.TransactionId = this.TransactionId;
                }

                if (this.comboBoxEditPersonnel.EditValue != null)
                    SRHeader.StockReceivedBy = Convert.ToInt32(this.comboBoxEditPersonnel.EditValue);
                else
                    SRHeader.StockReceivedBy = Enterprise.Controls.Globals.LoggedPersonnel.PersonnelId;

                SRHeader.DueDate = Convert.ToDateTime(this.dateEditDueDate.EditValue);
                if (this.PurchaseOrderId > 0)
                    SRHeader.PurchaseOrderId = this.PurchaseOrderId;
                SRHeader.IsCancelled = false;
                SRHeader.IsConsignment = this.IsConsignment;

                if (this.textEditReferenceDoc.Text != "")
                {
                    SRHeader.ReferenceDoc = this.textEditReferenceDoc.Text;
                }

                if (this.DeliveryId > 0)
                {
                    if (DRHeader.Session.Equals(Globals.DataSessions.SessionMain))
                    {
                        SRHeader.DeliveryId = this.DeliveryId;
                        this.DRHeader.IsDelivered = true;
                        this.DRHeader.IsInTransit = false;
                        this.DRHeader.Status = Convert.ToByte(Enterprise.Controls.Globals.ItemStatus.Delivered);

                        if (this.DRHeader.StockRequestId > 0)
                        {
                            StockRequest stockRequest = StockRequest.GetByStockRequestId((int)this.DRHeader.StockRequestId, session: Globals.DataSessions.SessionMain);
                            if (stockRequest != null)
                            {
                                stockRequest.IsDelivered = true;
                                stockRequest.Status = Convert.ToByte(Enterprise.Controls.Globals.ItemStatus.Delivered);

                                stockRequest.IsInTransit = false;
                                stockRequest.Save();
                                stockRequest.Reload();
                            }
                        }
                        DRHeader.Save();
                        DRHeader.Reload();

                        this.DRHeader = Delivery.GetByDeliveryId((int)this.DeliveryId);
                        if (this.DRHeader != null)
                        {
                            this.DRHeader.IsDelivered = true;
                            this.DRHeader.IsInTransit = false;
                            this.DRHeader.Status = Convert.ToByte(Enterprise.Controls.Globals.ItemStatus.Delivered);
                            if (this.DRHeader.StockRequestId > 0)
                            {
                                StockRequest stockRequest = StockRequest.GetByStockRequestId((int)this.DRHeader.StockRequestId);
                                if (stockRequest != null)
                                {
                                    stockRequest.IsDelivered = true;
                                    stockRequest.Status = Convert.ToByte(Enterprise.Controls.Globals.ItemStatus.Delivered);

                                    stockRequest.IsInTransit = false;
                                    stockRequest.Save();
                                    stockRequest.Reload();
                                }
                            }
                            this.DRHeader.Save();
                            this.DRHeader.Reload();
                        }
                    }
                    else
                    {
                        SRHeader.DeliveryId = this.DeliveryId;
                        this.DRHeader.IsDelivered = true;
                        this.DRHeader.IsInTransit = false;
                        this.DRHeader.Status = Convert.ToByte(Enterprise.Controls.Globals.ItemStatus.Delivered);

                        if (this.DRHeader.StockRequestId > 0)
                        {
                            StockRequest stockRequest = StockRequest.GetByStockRequestId((int)this.DRHeader.StockRequestId);
                            stockRequest.IsDelivered = true;
                            stockRequest.Status = Convert.ToByte(Enterprise.Controls.Globals.ItemStatus.Delivered);

                            stockRequest.IsInTransit = false;
                            stockRequest.Save();
                            stockRequest.Reload();
                        }
                        DRHeader.Save();
                        DRHeader.Reload();
                    }
                }
                SRHeader.HostBranchId = Enterprise.Controls.Globals.DefaultBranch.BranchId;
                if (this.textEditRR_Remarks.EditValue != null)
                    SRHeader.Remarks = this.textEditRR_Remarks.EditValue.ToString();
                SRHeader.Save();
                this.DocumentId = Convert.ToInt32(SRHeader.DocumentId);
                this.SalesReturnId = SRHeader.SalesReturnId;
                return SRHeader;
            }
            else if (this.Branch != null)
            {
                // DocumentLog docLog = new DocumentLog();
                //  SalesReturn salesReturn = new SalesReturn();
                TransactionLog transLog = new TransactionLog();
                if (!IsEditOnly)
                {
                    SRHeader = new SalesReturn();
                    docLog = new DocumentLog();
                    SRHeader.TransactionDate = Convert.ToDateTime(this.dateEditTransactionDate.EditValue);

                    SRHeader.DocumentId = docLog.GetNextDocNo(this.DocCode, Convert.ToInt32
                  (Globals.LoggedPersonnel.PersonnelId), Convert.ToDateTime(SRHeader.TransactionDate), Globals.DefaultBranch.BranchId, null,
                  currentSeries, lastDocReference: this.textEditReferenceDoc.Text);

                }
                else
                {
                    SRHeader = SalesReturn.GetBySalesReturnId(Convert.ToInt32(this.SalesReturnId));
                }
                //if (this.comboBoxEditPersonnel.EditValue != null)
                //{
                //    Personnel personnel1 = new Personnel();
                //    personnel1 = personnel1.Load(Convert.ToInt32(this.comboBoxEditPersonnel.EditValue));
                //    this.LoggedPersonnel = personnel1;
                //}
                //else
                this.LoggedPersonnel = Globals.LoggedPersonnel;
                if (!IsEditOnly)
                {
                    transLog.GetTransactionLogId(Convert.ToInt32(this.comboBoxEditPersonnel.EditValue), Convert.ToDateTime(this.dateEditTransactionDate.EditValue), Convert.ToString(this.Branch.BranchCode) + " Amount: " + Convert.ToString(this.TotalCost), "RR-Entry", hostBranch: Globals.DefaultBranch, MACAddress: Enterprise.Controls.Globals.System_MAC_Address, documentId: SRHeader.DocumentId);
                    this.TransactionId = transLog.TransactionId;
                    SRHeader.TransactionId = this.TransactionId;
                }
                else
                {
                    transLog.GetTransactionLogId(Convert.ToInt32(this.comboBoxEditPersonnel.EditValue), Convert.ToDateTime(this.dateEditTransactionDate.EditValue), Convert.ToString(this.Branch.BranchCode) + " Amount: " + Convert.ToString(this.TotalCost), "RR-Edit", hostBranch: Globals.DefaultBranch, MACAddress: Enterprise.Controls.Globals.System_MAC_Address, documentId: SRHeader.DocumentId);
                    this.TransactionId = Convert.ToInt32(SRHeader.TransactionId);
                    SRHeader.TransactionId = this.TransactionId;
                }

                SRHeader.TotalCost = this.TotalCost;

                if (this.comboBoxEditPersonnel.EditValue != null)
                    SRHeader.StockReceivedBy = Convert.ToInt32(this.comboBoxEditPersonnel.EditValue);
                else
                    SRHeader.StockReceivedBy = this.LoggedPersonnel.PersonnelId;

                SRHeader.DueDate = Convert.ToDateTime(this.dateEditDueDate.EditValue);

                SRHeader.BranchId = Convert.ToInt32(this.Branch.BranchId);

                if (this.DeliveryId > 0)
                {
                    SRHeader.DeliveryId = this.DeliveryId;
                    Delivery dr = Delivery.GetByDeliveryId(this.DeliveryId, session);
                    if (dr != null)
                    {
                        dr.IsDelivered = true;
                        dr.Save();
                    }
                }
                SRHeader.IsCancelled = false;
                SRHeader.IsConsignment = this.IsConsignment;
                if (this.textEditReferenceDoc.Text != "")
                {
                    SRHeader.ReferenceDoc = this.textEditReferenceDoc.Text;
                }
                SRHeader.BranchId = Enterprise.Controls.Globals.DefaultBranch.BranchId;
                SRHeader.Save();
                this.DocumentId = Convert.ToInt32(SRHeader.DocumentId);

                // session.CommitTransactionAsync();
                this.SalesReturnId=SRHeader.SalesReturnId;  
                return SRHeader;

            }
            else
                return null;
            //}
            //catch (Exception err)
            //{
            //    session.DropChanges();
            //    session.RollbackTransaction();
            //    MessageBox.Show(err.Message + "\n Saving Aborted");
            //    return null;
            //}

        }

        public StockBeginningBalanceHeader SaveBBHeader(bool IsEdit = false)
        {
            DocumentLog docLog;
            StockBeginningBalanceHeader stockReceipt;
            if (!IsEdit)
            {
                docLog = new DocumentLog();
                stockReceipt = new StockBeginningBalanceHeader();
                stockReceipt.TransactionDate = Convert.ToDateTime(this.dateEditTransactionDate.EditValue);
                stockReceipt.DocumentId = docLog.GetNextDocNo("BB", Convert.ToInt32(Globals.LoggedPersonnel.PersonnelId), Convert.ToDateTime(stockReceipt.TransactionDate), Globals.DefaultBranch.BranchId, lastDocReference: this.textEditReferenceDoc.Text);

            }
            else
                stockReceipt = StockBeginningBalanceHeader.GetByStockBeginningBalanceHeaderId(this.StockReceiptId);

            TransactionLog transLog = new TransactionLog();
            //this.provider = new Provider();

            this.Provider = new Provider();
            //if (this.comboBoxEditPersonnel.EditValue != null)
            //{
            //    Personnel personnel1 = new Personnel();
            //    personnel1 = personnel1.Load(Convert.ToInt32(this.comboBoxEditPersonnel.EditValue));
            //    this.LoggedPersonnel = personnel1;
            //}
            //else
            this.LoggedPersonnel = Globals.LoggedPersonnel;
            // Personnel personnel1 = new Personnel();
            // personnel1 = personnel1.Load(Convert.ToInt32(comboBoxEditPersonnel.EditValue));
            if (this.lookUpEditProvider.EditValue != null)
                this.Provider = Provider.Load(Convert.ToInt32(this.lookUpEditProvider.EditValue));
            //this.personnel = personnel1;
            if (this.xctlEntityType1.IsEntitySelected)
            {
                //stockSourceEntityName = this.xctlEntityType1.VoucherHeaderName;
                if (this.xctlEntityType1.ProviderId != null)
                    stockReceipt.ProviderId = this.xctlEntityType1.ProviderId;
                if (this.xctlEntityType1.CustomerId != null)
                    stockReceipt.CustomerId = this.xctlEntityType1.CustomerId;
                if (this.xctlEntityType1.ContactId != null)
                    stockReceipt.ContactId = this.xctlEntityType1.ContactId;
                if (this.xctlEntityType1.PersonnelId != null)
                    stockReceipt.PersonnelId = this.xctlEntityType1.PersonnelId;
                if (this.xctlEntityType1.MemberId != null)
                    stockReceipt.MemberId = this.xctlEntityType1.MemberId;
                if (this.xctlEntityType1.BranchId != null)
                    stockReceipt.BranchId = this.xctlEntityType1.BranchId;
                if (this.xctlEntityType1.SubsidiaryAccountId != null)
                    stockReceipt.SubsidiaryAccountId = this.xctlEntityType1.SubsidiaryAccountId;
            }
            transLog.GetTransactionLogId(Convert.ToInt32(this.comboBoxEditPersonnel.EditValue), Convert.ToDateTime(this.dateEditTransactionDate.EditValue), Convert.ToString("this Company ") + " Amount: " + Convert.ToString(this.TotalCost), "BeginningBalance-Edit", hostBranch: Globals.DefaultBranch, MACAddress: Enterprise.Controls.Globals.System_MAC_Address, documentId: stockReceipt.DocumentId);
            this.TransactionId = transLog.TransactionId;

            stockReceipt.StockReceivedBy = Convert.ToInt32(this.LoggedPersonnel.PersonnelId);
            stockReceipt.TransactionDate = Convert.ToDateTime(this.dateEditTransactionDate.EditValue);
            if (this.lookUpEditProvider.EditValue != null)
                stockReceipt.ProviderId = Convert.ToInt32(this.lookUpEditProvider.EditValue);
            stockReceipt.IsCancelled = false;
            stockReceipt.IsConsignment = this.IsConsignment;

            if (this.textEditReferenceDoc.Text != "")
            {
                stockReceipt.ReferenceDoc = this.textEditReferenceDoc.Text;
            }

            stockReceipt.HostBranchId = Enterprise.Controls.Globals.DefaultBranch.BranchId;

            stockReceipt.Save();
            stockReceipt.Reload();
            this.DocumentId = Convert.ToInt32(stockReceipt.DocumentId);
            return stockReceipt;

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

        private void checkEditIsCreditPurchase_CheckedChanged(object sender, EventArgs e)
        {

            RadioGroupItem item = this.radiopGroupRcptMode.Properties.Items[this.radiopGroupRcptMode.SelectedIndex];
            switch (item.Value.ToString())
            {
                case "credit":
                    if ((Convert.ToBoolean(item.Value)))
                    {
                        this.dateEditDueDate.Enabled = true;
                        this.PurchaseIsCash = false;
                        this.PurchaseIsCredit = true;
                        this.IsConsignment = false;
                        this.IsBeginningBalance = false;
                    }

                    break;
                case "cash":
                    {
                        this.dateEditDueDate.Enabled = false;
                        this.PurchaseIsCash = true;
                        this.PurchaseIsCredit = false;
                        this.IsConsignment = false;
                        this.IsBeginningBalance = false;
                    }
                    break;
                case "consign":
                    {
                        this.dateEditDueDate.Enabled = false;
                        this.PurchaseIsCash = false;
                        this.PurchaseIsCredit = false;
                        this.IsConsignment = true;
                        this.IsBeginningBalance = false;
                    }
                    break;
                case "begbal":
                    {
                        this.dateEditDueDate.Enabled = false;
                        this.PurchaseIsCash = false;
                        this.PurchaseIsCredit = false;
                        this.IsConsignment = false;
                        this.IsBeginningBalance = true;
                    }
                    break;
            }

        }

        public void GetNextDocNo()
        {
            // this.docType = new DocumentType();
            DocumentType docType = new DocumentType();
            BranchDocumentCounter branchDocCounter = new BranchDocumentCounter();

            // DocumentType docType = new DocumentType();
            docType.DocCode = this.DocCode;
            docType.DocCode = this.DocCode;

            int hostbranchId = Globals.DefaultBranch.BranchId;
            string assignedDocNo = branchDocCounter.GetNextDocNo(this.DocCode, Convert.ToInt32(hostbranchId));

            string nextDocNo = docType.GetNextDocNo(ref docType);
            this.lookUpEditRRNo.Properties.NullText = assignedDocNo;// docType.GetNextDocNo(ref docType);
                                                                    //  this.lookUpEditDocNo.Properties.NullText = assignedDocNo;
                                                                    //   this.layoutControlItemDocNo.Text = this.DocCode + " No:";
            this.dateEditTransactionDate.EditValue = DateTime.Now;
            //   this.textEditDocReference.EditValue = doctype.GetNextDocReference();

        }

        private CashRegister cashRegister = null;
        public async void LoadRefAsync(bool IsEdit)
        {
            if (!this.IsInDesignMode())
            {
                this.xpDataViewWarehouse1.LoadData();
                if (this.layoutControlItemDRNo.Visibility == DevExpress.XtraLayout.Utils.LayoutVisibility.Always)
                {
                    if (Enterprise.Controls.Globals.DataSessions.SessionMain != null)
                    {
                        this.xpDataViewDR1.LoadData(branchId: Globals.DefaultBranch.BranchId, session: Enterprise.Controls.Globals.DataSessions.SessionMain);
                    }
                    else
                        this.xpDataViewDR1.LoadData(branchId: Globals.DefaultBranch.BranchId);

                }
                if (this.layoutControlItemPONo.Visibility == DevExpress.XtraLayout.Utils.LayoutVisibility.Always)
                {
                    this.xpDataViewPOHeader1.WhereClause = " POStatus <>" + Convert.ToInt32(Enterprise.Types.Enum.DocumentStatusActionTaken.Served).ToString();
                    Application.DoEvents();
                    this.xpDataViewPOHeader1.LoadData();
                }
                // this.xpDataViewProvider1.LoadingEnabled = true;
                // this.xpDataViewProvider1.LoadData();
                Application.DoEvents();

                this.xpDataViewPersonnel1.LoadData();

                string strSQL = "SELECT " + McREAD.Utilities.MoreFunctions.GetFields(this.xpDataViewRRHeader) + " FROM StockReceiptHeaderView ";

                strSQL += " WHERE HostBranchId=" + Enterprise.Controls.Globals.DefaultBranch.BranchId;
                Application.DoEvents();

                this.xpDataViewRRHeader.LoadData(new DevExpress.Xpo.Session().ExecuteQuery(strSQL));

                // this.xpDataViewPersonnel1.LoadProperties();
                //  this.xpDataViewPersonnel1.LoadData();
                // this.pOHeaderViewTableAdapter.Fill(this.enterpriseDataset.POHeaderView);
                // this.providerTableAdapter.Fill(this.enterpriseDataset.Provider);
                // this.personnelViewTableAdapter.Fill(this.enterpriseDataset.PersonnelView);
                this.dateEditTransactionDate.EditValue = DateTime.Now;
                //  this.WarehouseID = Globals.DefaultBranch.WarehouseId;
                this.lookUpEditWarehouse.EditValue = Globals.DefaultBranch.WarehouseId;
                this.lookUpEditRRNo.Enabled = false;

                if (IsEdit)
                {
                    this.xpDataViewDocumentInfo1.WhereClause = "DocCode='BB' And HostBranchId=" + Globals.DefaultBranch.BranchId; ;
                    this.xpDataViewDocumentInfo1.LoadData();
                    this.lookUpEditRRNo.Enabled = true;
                    //this.documentInfoViewTableAdapter.FillByDocCode(this.enterpriseDataset.DocumentInfoView, this.DocCode);

                }
                if (Enterprise.Controls.Globals.LoggedCashier != null)
                {
                    //cashRegister = CashRegister.GetByCashRegisterId(Enterprise.Controls.Globals.LoggedCashier.CashRegisterId);
                    //if (cashRegister.IsOpen)
                    //{

                    //}
                }
                this.xctlEntityType1.EnableNameClass("personnel", false); //exclude Personnel

                if (this.Branch == null && this.Personnel == null && this.Customer == null && this.Contact == null && this.Provider == null && this.Member == null && this.Subsidiary == null && this.Client == null)
                    this.xctlEntityType1.SetDefaultNameClass("Supplier");

                //this.xctlEntityType1.SetDefaultNameClass("supplier");

            }
        }

        //public new void RestoreLayout(string name, bool IsRestoreFromCommon = false)
        //{
        //    //FormHelper.RestoreChildControlSettings(this);
        //    RegistryTools.LoadChildSettings(Application.CompanyName + "\\" + Application.ProductName, this);
        //    //var layout = this.layoutControl as DevExpress.XtraLayout.LayoutControl;
        //    //McREAD.Utilities.CFunctions.RestoreLayoutFromXML(name.ToString() + this.Name.ToString(), ref layout, HomeFolder: Enterprise.Controls.Globals.SettingsFolder, IsRestoreFromCommon: IsRestoreFromCommon);
        //    this.layoutControl.RestoreLayout(name + this.Name, settingsFolder: Enterprise.Controls.Globals.SettingsFolder, IsRestoreFromCommon: IsRestoreFromCommon);
        //    McREAD.Utilities.CFunctions.RestoreAppearanceLayoutFromXML(name + this.Name, this.layoutControl, HomeFolder: Enterprise.Controls.Globals.SettingsFolder, IsRestoreFromCommon: IsRestoreFromCommon);
        //    this.xctlEntityType1.RestoreLayout(name + this.Name, IsRestoreFromCommon: IsRestoreFromCommon);
        //}
        //public new void SaveLayout(string name, bool IsSaveToCommon = false)
        //{
        //    //FormHelper.SaveChildControlSettings(this);
        //    RegistryTools.SaveChildSettings(Application.CompanyName + "\\" + Application.ProductName, this);
        //    //var layout = this.layoutControl as DevExpress.XtraLayout.LayoutControl;
        //    //McREAD.Utilities.CFunctions.SaveLayoutToXML(name.ToString() + "-" + this.Name.ToString(), layout, HomeFolder: Enterprise.Controls.Globals.SettingsFolder,IsSaveToCommon: IsSaveToCommon);
        //    this.layoutControl.SaveLayout(name + this.Name, settingsFolder: Enterprise.Controls.Globals.SettingsFolder, IsSaveToCommon: IsSaveToCommon);
        //    McREAD.Utilities.CFunctions.SaveAppearanceLayoutToXML(name + this.Name, this.layoutControl, HomeFolder: Enterprise.Controls.Globals.SettingsFolder, IsSaveToCommon: IsSaveToCommon);
        //    this.xctlEntityType1.SaveLayout(name + this.Name, IsSaveToCommon: IsSaveToCommon);
        //}

        private void radiopGroupRcptMode_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (this.radiopGroupRcptMode.SelectedIndex < 0)
                return;

            RadioGroupItem item = this.radiopGroupRcptMode.Properties.Items[this.radiopGroupRcptMode.SelectedIndex];
            switch ((int)item.Value)
            {
                case 101:
                    {
                        this.dateEditDueDate.Enabled = true;
                        this.PurchaseIsCash = false;
                        this.PurchaseIsCredit = true;
                        this.IsConsignment = false;
                        this.IsBeginningBalance = false;
                        this.IsStockReplacement = false;
                        this.IsSalesReturn = false;
                        this.checkEditByPassCashRegister.Enabled = false;
                    }
                    break;
                case 100:
                    {
                        this.dateEditDueDate.Enabled = false;
                        this.PurchaseIsCash = true;
                        this.PurchaseIsCredit = false;
                        this.IsConsignment = false;
                        this.IsBeginningBalance = false;
                        this.IsStockReplacement = false;
                        this.IsSalesReturn = false;

                        this.checkEditByPassCashRegister.Enabled = true;
                        this.checkEditByPassCashRegister.Checked = true;
                    }
                    break;
                case 2:
                    {
                        this.dateEditDueDate.Enabled = false;
                        this.PurchaseIsCash = false;
                        this.PurchaseIsCredit = false;
                        this.IsConsignment = true;
                        this.IsBeginningBalance = false;
                        this.IsStockReplacement = false;
                        this.IsSalesReturn = false;

                        this.checkEditByPassCashRegister.Enabled = false;
                    }
                    break;

                case 3:
                    {
                        this.dateEditDueDate.Enabled = false;
                        this.PurchaseIsCash = false;
                        this.PurchaseIsCredit = false;
                        this.IsConsignment = false;
                        this.IsBeginningBalance = true;
                        this.IsStockReplacement = false;
                        this.IsSalesReturn = false;

                        this.checkEditByPassCashRegister.Enabled = false;
                    }

                    break;
                case 4:
                    {
                        this.dateEditDueDate.Enabled = false;
                        this.PurchaseIsCash = false;
                        this.PurchaseIsCredit = false;
                        this.IsConsignment = false;
                        this.IsBeginningBalance = false;
                        this.IsStockReplacement = false;
                        this.IsSalesReturn = false;

                        this.checkEditByPassCashRegister.Enabled = false;
                    }

                    break;
                case 108:
                    {
                        this.dateEditDueDate.Enabled = false;
                        this.PurchaseIsCash = false;
                        this.PurchaseIsCredit = false;
                        this.IsConsignment = false;
                        this.IsBeginningBalance = false;
                        this.IsStockReplacement = false;
                        this.IsSalesReturn = true;

                        this.checkEditByPassCashRegister.Enabled = false;
                    }

                    break;
                case 110:
                    {
                        this.dateEditDueDate.Enabled = false;
                        this.PurchaseIsCash = false;
                        this.PurchaseIsCredit = false;
                        this.IsConsignment = false;
                        this.IsBeginningBalance = false;
                        this.IsStockReplacement = true;
                        this.IsSalesReturn = false;

                        this.checkEditByPassCashRegister.Enabled = false;
                    }

                    break;
            }
        }

        private void lookUpEditPONo_EditValueChanged(object sender, EventArgs e)
        {
            SearchLookUpEdit lok = sender as SearchLookUpEdit;

            if (lok.EditValue == null)
                return;

            if (IsEditRR)
                return;

            IsItemsExtractedFrom_PO = true;


            this.PurchaseOrderId = Convert.ToInt32(lok.EditValue);
            this.POHeader = PurchaseOrder.GetByPurchaseOrderId(this.PurchaseOrderId);
            this.ProviderId = this.POHeader.ProviderId;
            this.Provider = new Provider();
            this.Provider = this.Provider.Load((int)this.POHeader.ProviderId);
            this.lookUpEditProvider.EditValue = POHeader.ProviderId;
            this.xctlEntityType1.SetDefaultNameClass("supplier");
            this.xctlEntityType1.SetProviderId(this.POHeader.ProviderId);
            this.textEditPrepaymentAmount.EditValue = string.Format("{0:n2}", POHeader.PrepaymentAmount);
            this.textEditPORemarks.EditValue = POHeader.Remarks;
            this.textEditPORemarks.ReadOnly = true;

            if (this.POHeader.PaymentTerm > 0)
            {
                this.dateEditDueDate.EditValue = DateTime.Now.AddDays(this.POHeader.PaymentTerm);
                this.radiopGroupRcptMode.EditValue = Convert.ToInt32(Enterprise.Controls.StockInventoryMovementMode.CreditPurchase);
            }
            else
                this.radiopGroupRcptMode.EditValue = Convert.ToInt32(Enterprise.Controls.StockInventoryMovementMode.CashPurchase);

            foreach (RadioGroupItem item in this.radiopGroupRcptMode.Properties.Items)
            {
                if (Convert.ToInt32(item.Value) == Convert.ToInt32(Enterprise.Controls.StockInventoryMovementMode.CreditPurchase) ||
                        Convert.ToInt32(item.Value) == Convert.ToInt32(Enterprise.Controls.StockInventoryMovementMode.CashPurchase))
                {
                    item.Enabled = true;
                }
                else
                    item.Enabled = false;
            }

            if (this.POHeader.POStatus == Convert.ToByte(Enterprise.Types.Enum.DocumentStatusActionTaken.Served))
                MessageBox.Show("PO already marked SERVED");
            else

                RaiseOnPurchaseOrderSelectedEvent();

        }

        private void lookUpEditRRNo_EditValueChanged(object sender, EventArgs e)
        {
            SearchLookUpEdit lok = sender as SearchLookUpEdit;
            if (lok.EditValue != null)
            {
                this.DocumentId = Convert.ToInt32(lok.EditValue);
                //StockReceipt RRHeader = new StockReceipt();
                RRHeader = StockReceipt.GetByDocumentId(this.DocumentId);
                if (RRHeader != null)
                {
                    SetNameClass(RRHeader);

                    IsEditRR = true;

                    this.StockReceiptId = RRHeader.StockReceiptId;
                    var rrDocInfo = DocumentInfoView.GetByDocumentId(RRHeader.DocumentId);
                    string refDoc2 = string.Empty;
                    if (rrDocInfo != null)
                        refDoc2 = rrDocInfo.ReferenceDoc2;
                    if (refDoc2 != null)
                    {
                        var refDocInfo = DocumentInfoView.GetByDocNo(refDoc2);
                        if (refDocInfo != null)
                        {
                            if (refDocInfo.DocCode == "DR")
                            {
                                this.DRHeader = Delivery.GetByDocumentId(refDocInfo.DocumentId);
                                if (this.DRHeader != null)
                                {
                                    this.lookUpEditDRNo.Properties.NullText = refDocInfo.DocNo;
                                }
                            }
                            if (refDocInfo.DocCode == "PO")
                            {
                                this.POHeader = PurchaseOrder.GetByDocumentId(refDocInfo.DocumentId);
                                if (this.POHeader != null)
                                {
                                    this.lookUpEditPONo.Properties.NullText = refDocInfo.DocNo;
                                }
                            }
                        }

                        //this.ProviderId = Convert.ToInt32(stockReceipt.ProviderId);
                        //this.provider = new Provider();
                        //this.provider = this.provider.Load((int)this.ProviderId);
                        this.comboBoxEditPersonnel.EditValue = RRHeader.StockReceivedBy;
                        // this.SalesIsCash = SalesHeader.SaleIsCash;
                        // this.dateEditDueDate.EditValue  = stockReceipt.AfterConstruction !this.SalesIsCash;
                        this.textEditReferenceDoc.EditValue = RRHeader.ReferenceDoc;
                        //his.TransactionId = stockReceipt.tLosactionId;
                        this.dateEditTransactionDate.EditValue = RRHeader.TransactionDate;

                        if (RRHeader.AP_VoucherId != null || !string.IsNullOrEmpty(RRHeader.AP_VoucherIds))
                        {
                            //this.radiopGroupRcptMode.
                        }

                        if (this.Provider != null)
                            lookUpEditProvider.EditValue = Provider.ProviderId;

                        this.textEditRR_Remarks.EditValue = RRHeader.Remarks;

                        if (Provider != null)
                            if (Provider.ContactInfoId != null)
                            {
                                ContactInfo providerAddress = new ContactInfo();
                                providerAddress = providerAddress.Load(Convert.ToInt32(Provider.ContactInfoId));
                                if (providerAddress != null)
                                    this.textEditAddress.Text = providerAddress.Address1;// + providerAddress.Address2;
                            }

                        //  this.textEditRR_Remarks.EditValue = RRHeader.R
                        RaiseOnStockReceiptSelectedEvent();
                    }
                }

            }

        }

        public void SetStatusMessage(int actionTaken, string docType)
        {
            if (actionTaken == Convert.ToInt32(Enterprise.Types.Enum.DocumentStatusActionTaken.Served))
                MessageBox.Show(docType + " is marked SERVED");
            if (actionTaken == Convert.ToInt32(Enterprise.Types.Enum.DocumentStatusActionTaken.Approved))
                MessageBox.Show(docType + " is marked APPROVED");
            if (actionTaken == Convert.ToInt32(Enterprise.Types.Enum.DocumentStatusActionTaken.Pending))
                MessageBox.Show(docType + " is marked PENDING");
            if (actionTaken == Convert.ToInt32(Enterprise.Types.Enum.DocumentStatusActionTaken.Partial))
                MessageBox.Show(docType + " is marked PARTIALLY SERVED");
            if (actionTaken == Convert.ToInt32(Enterprise.Types.Enum.DocumentStatusActionTaken.Cancelled))
                MessageBox.Show(docType + " is marked CANCELLED");
            if (actionTaken == Convert.ToInt32(Enterprise.Types.Enum.DocumentStatusActionTaken.Paid))
                MessageBox.Show(docType + " is marked PAID");
            if (actionTaken == Convert.ToInt32(Enterprise.Types.Enum.DocumentStatusActionTaken.Released))
                MessageBox.Show(docType + " is marked RELEASED");
            if (actionTaken == Convert.ToInt32(Enterprise.Types.Enum.DocumentStatusActionTaken.Audited))
                MessageBox.Show(docType + " is marked AUDITED");
            if (actionTaken == Convert.ToInt32(Enterprise.Types.Enum.DocumentStatusActionTaken.DisApproved))
                MessageBox.Show(docType + " is marked DISAPPROVED");
            if (actionTaken == Convert.ToInt32(Enterprise.Types.Enum.DocumentStatusActionTaken.Checked))
                MessageBox.Show(docType + " is marked CHECKED");
            if (actionTaken == Convert.ToInt32(Enterprise.Types.Enum.DocumentStatusActionTaken.Held))
                MessageBox.Show(docType + " is marked HELD");
            if (actionTaken == Convert.ToInt32(Enterprise.Types.Enum.DocumentStatusActionTaken.Closed))
                MessageBox.Show(docType + " is marked CLOSED");

        }
        private void lookUpEditProvider_EditValueChanged(object sender, EventArgs e)
        {
            SearchLookUpEdit lok = sender as SearchLookUpEdit;
            if (lok.EditValue != null)
            {
                Provider = null;
                Provider = new Provider();

                this.ProviderId = Convert.ToInt32(lok.EditValue);

                Provider = Provider.Load(Convert.ToInt32(lok.EditValue));

                if (Provider.ContactInfoId > 0)
                {
                    supplierAddress = new ContactInfo();
                    supplierAddress = supplierAddress.Load(Convert.ToInt32(Provider.ContactInfoId));
                    if (supplierAddress != null)
                        this.textEditAddress.Text = supplierAddress.Address1 + supplierAddress.Address2;
                }
                if (xctlEntityType1.ProviderId != this.ProviderId)
                    xctlEntityType1.ProviderId = this.ProviderId;
                //provider = null;
            }
        }


        public bool IsValid()
        {
            bool retVal = false;
            if (this.xctlEntityType1.IsEntitySelected || this.lookUpEditProvider.EditValue != null || this.lookUpEditDRNo.EditValue != null || this.IsBeginningBalance)
            {
                if (this.dateEditTransactionDate.EditValue != null)
                    if (this.WarehouseID > 0)
                        if (CheckAccountOk())
                            if (this.textEditReferenceDoc.EditValue != null)
                                retVal = true;
                            else
                            {
                                retVal = this.radiopGroupRcptMode.EditValue != null ? (Convert.ToInt32(this.radiopGroupRcptMode.EditValue) == 3) : false;
                            }
            }
            return retVal;
        }

        public bool CheckAccountOk()
        {
            bool retVal = false;
            if (radiopGroupRcptMode.EditValue != null)

                if ((int)radiopGroupRcptMode.EditValue == Convert.ToInt32(Enterprise.Controls.StockInventoryMovementMode.CreditPurchase))
                {
                    PurchaseIsCash = false;
                    PurchaseIsCredit = true;
                    // if (Enterprise.Controls.Globals.CompanyAccountSetup.PurchasesTradeId != null )
                    if (Enterprise.Controls.Globals.CompanyAccountSetup.AccountsPayableId > 0)
                        retVal = true;
                    else
                        MessageBox.Show("Cannot continue. Purchases Account Not Setup");
                }
                else if ((int)radiopGroupRcptMode.EditValue == Convert.ToInt32(Enterprise.Controls.StockInventoryMovementMode.CashPurchase))
                {
                    PurchaseIsCash = true;
                    PurchaseIsCredit = false;

                    if (Enterprise.Controls.Globals.CompanyAccountSetup.CashPurchasesId != null)
                    {
                        if (Enterprise.Controls.Globals.CompanyAccountSetup.CashPurchasesId > 0)
                            retVal = true;
                    }
                    else
                        MessageBox.Show("Cannot continue. Cash Purchases Account Not Setup");
                }
                else if ((int)radiopGroupRcptMode.EditValue == Convert.ToInt32(Enterprise.Controls.StockInventoryMovementMode.SalesReturn))
                {
                    PurchaseIsCash = false;
                    PurchaseIsCredit = false;

                    if (Enterprise.Controls.Globals.CompanyAccountSetup.SalesReturnAndAllowanceId > 0)
                    {
                        retVal = true;
                    }
                    else
                        MessageBox.Show("Cannot continue. Sales Return and Allowance Account Not Setup");

                }
                else if ((int)radiopGroupRcptMode.EditValue == Convert.ToInt32(Enterprise.Controls.StockInventoryMovementMode.StockReturn))
                {
                    PurchaseIsCash = false;
                    PurchaseIsCredit = false;
                    if (Enterprise.Controls.Globals.CompanyAccountSetup.SalesReturnAndAllowanceId > 0)
                    {
                        retVal = true;
                    }
                    else
                        MessageBox.Show("Cannot continue. Sales Return and Allowance Account Not Setup");

                }
                else if ((int)radiopGroupRcptMode.EditValue == Convert.ToInt32(Enterprise.Controls.StockInventoryMovementMode.StockReplacement))
                {
                    PurchaseIsCash = false;
                    PurchaseIsCredit = false;
                    retVal = true;
                }
                else if ((int)radiopGroupRcptMode.EditValue == 3)
                {
                    if (Enterprise.Controls.Globals.CompanyAccountSetup.MerchandiseInventoryId != null)
                        if (Enterprise.Controls.Globals.CompanyAccountSetup.MerchandiseInventoryId > 0)
                            retVal = true;
                        else
                            MessageBox.Show("Cannot continue. Inventory Account Not Setup");
                }

                else if ((int)radiopGroupRcptMode.EditValue == 2)
                {
                    //if (Enterprise.Controls.Globals.CompanyAccountSetup.MerchandiseInventoryId != null)
                    //    if (Enterprise.Controls.Globals.CompanyAccountSetup.MerchandiseInventoryId > 0)
                    retVal = true;
                    //else
                    //    MessageBox.Show("Cannot continue. Inventory Account Not Setup");
                }
            return retVal;
        }

        private void lookUpEditBegBal_EditValueChanged(object sender, EventArgs e)
        {
            LookUpEdit lok = sender as LookUpEdit;
            if (lok.EditValue != null)
            {
                this.DocumentId = Convert.ToInt32(lok.EditValue);
                StockBeginningBalanceHeader stockReceipt = new StockBeginningBalanceHeader();
                stockReceipt = stockReceipt.GetByDocumentId(this.DocumentId);
                if (stockReceipt != null)
                {
                    this.radiopGroupRcptMode.EditValue = 3;
                    this.StockReceiptId = stockReceipt.StockBeginningBalanceHeaderId;
                    this.StockBeginningBalanceHeaderId = stockReceipt.StockBeginningBalanceHeaderId;
                    //this.ProviderId = Convert.ToInt32(stockReceipt.ProviderId);
                    //this.provider = new Provider();
                    //this.provider = this.provider.Load(this.ProviderId);
                    this.comboBoxEditPersonnel.EditValue = stockReceipt.StockReceivedBy;
                    // this.SalesIsCash = SalesHeader.SaleIsCash;
                    // this.dateEditDueDate.EditValue  = stockReceipt.AfterConstruction !this.SalesIsCash;
                    this.textEditReferenceDoc.EditValue = stockReceipt.ReferenceDoc;
                    //his.TransactionId = stockReceipt.tLosactionId;
                    this.dateEditTransactionDate.EditValue = stockReceipt.TransactionDate;
                    //lookUpEditProvider.EditValue = ProviderId;

                    //if (provider.ContactInfoId != null)
                    //{
                    //    ContactInfo providerAddress = new ContactInfo();
                    //    providerAddress = providerAddress.Load(Convert.ToInt32(provider.ContactInfoId));

                    //    this.textEditAddress.Text = providerAddress.Address1 + providerAddress.Address2;
                    //}
                    RaiseOnStockBeginningBalanceHeaderSelectedEvent();
                }

            }

        }
        private int currentSeries = 0;
        private void lookUpEditRRNo_ProcessNewValue(object sender, ProcessNewValueEventArgs e)
        {
            if (e.DisplayValue.ToString().Length != 0)
                if (char.IsDigit(e.DisplayValue.ToString(), 0))
                {
                    currentSeries = Convert.ToInt32(e.DisplayValue);
                    DocumentType docType = new DocumentType();
                    string nextDocNo = docType.GetNextDocNo(this.DocCode, currentSeries);
                    this.lookUpEditRRNo.Properties.NullText = nextDocNo;
                    e.Handled = true;
                }
        }

        private void lookUpEditWarehouse_EditValueChanged(object sender, EventArgs e)
        {
            LookUpEdit look = (LookUpEdit)sender;
            if (look.EditValue != null)
            {
                WarehouseID = (int)look.EditValue;
                RaiseOnWarehouseSelectedEvent();
            }
        }
        bool IsEditRR = false;
        Branch DestinationBranch = null;
        private void lookUpEditDRNo_EditValueChanged(object sender, EventArgs e)
        {

            SearchLookUpEdit lok = sender as SearchLookUpEdit;

            if (lok.EditValue == null)
                return;

            if (IsEditRR)
                return;

            this.DeliveryId = Convert.ToInt32(lok.EditValue);
            this.DRHeader = Delivery.GetByDeliveryId(this.DeliveryId, session: Globals.DataSessions.SessionMain);
            this.DRdocInfo = DocumentInfoView.GetByDocumentId(DRHeader.DocumentId, session: Globals.DataSessions.SessionMain);
            if (DRdocInfo != null)
                this.textEditReferenceDoc.EditValue = DRdocInfo.DocNo + (DRdocInfo.ReferenceDoc != null ? (" (" + DRdocInfo.ReferenceDoc.Trim() + ")") : "");
            
            this.dateEditTransactionDate.EditValue = DRHeader.DeliveryDate;
            this.xctlEntityType1.SetDefaultNameClass("branch");
            this.xctlEntityType1.SetBranchId(Convert.ToInt32(this.DRHeader.HostBranchId));
            this.Branch = (Branch)Branch.GetByBranchId((int)DRHeader.HostBranchId);
            DestinationBranch = (Branch)Branch.GetByBranchId((int)DRHeader.BranchId);

            if (this.DestinationBranch != null)
            {
                this.textEditName.EditValue = this.Branch.BranchCode;
                this.WarehouseID = DestinationBranch.WarehouseId;
                this.lookUpEditWarehouse.EditValue = DestinationBranch.WarehouseId;
                this.CheckStockReceiptStatus(Enterprise.Controls.StockInventoryMovementMode.StockTransfer, true);
                if (this.DRHeader.IssuanceTypeId == Convert.ToInt32(Enterprise.Controls.StockInventoryMovementMode.CreditPurchase))
                    this.radiopGroupRcptMode.EditValue = Convert.ToInt32(Enterprise.Controls.StockInventoryMovementMode.CreditPurchase);
                else if (this.DRHeader.IssuanceTypeId == Convert.ToInt32(Enterprise.Controls.StockInventoryMovementMode.CashPurchase))
                    this.radiopGroupRcptMode.EditValue = Convert.ToInt32(Enterprise.Controls.StockInventoryMovementMode.CashPurchase);

            }
            if (DRHeader.DestinationBranchId > 0)
            {
                // this.IsStockTransfer = true;

            }

            this.RaiseOnDeliverySelectedEvent();
        }

        public bool IsByPassCashRegister = true;
        private void dateEditTransactionDate_EditValueChanged(object sender, EventArgs e)
        {
            DateEdit dt = (DateEdit)sender;

            if (Convert.ToDateTime(dt.EditValue).Date == DateTime.Now.Date)

                this.checkEditByPassCashRegister.Checked = false;

            else
                this.checkEditByPassCashRegister.Checked = true;

            IsByPassCashRegister = this.checkEditByPassCashRegister.Checked;

        }

        private void checkEditByPassCashRegister_CheckedChanged(object sender, EventArgs e)
        {
            CheckEdit chk = (CheckEdit)sender;
            IsByPassCashRegister = chk.Checked;
        }

        private void checkEditIsDonotUpdateInventory_CheckedChanged(object sender, EventArgs e)
        {
            CheckEdit chk = (CheckEdit)sender;
            IsDoNotUpdateInventory = chk.Checked;
        }

        private void comboBoxEditPersonnel_CloseUp(object sender, CloseUpEventArgs e)
        {
            GridView view = (sender as SearchLookUpEdit).Properties.View;
            McREAD.Utilities.CFunctions.SaveLayoutToXML(this.Name + this.searchLookUpEditPersonnelView.Name, view);

        }

        private void comboBoxEditPersonnel_Popup(object sender, EventArgs e)
        {
            GridView view = (sender as SearchLookUpEdit).Properties.View;
            McREAD.Utilities.CFunctions.RestoreLayoutFromXML(this.Name + this.searchLookUpEditPersonnelView.Name, view);
            //comboBoxEditPersonnel.RestoreGridLayout(this.Name);
        }

        private void lookUpEditProvider_CloseUp(object sender, CloseUpEventArgs e)
        {
            GridView view = (sender as SearchLookUpEdit).Properties.View;
            McREAD.Utilities.CFunctions.SaveLayoutToXML(this.Name + this.searchLookUpEditProviderView.Name, view);
            //lookUpEditProvider.SaveGridLayout(this.Name);

        }

        private void lookUpEditProvider_Popup(object sender, EventArgs e)
        {
            GridView view = (sender as SearchLookUpEdit).Properties.View;
            McREAD.Utilities.CFunctions.RestoreLayoutFromXML(this.Name + this.searchLookUpEditProviderView.Name, view);

        }


        public void SetDefaultReceiptMode(string mode)
        {
            this.radiopGroupRcptMode.EditValue = Convert.ToInt32(mode);
        }

        public void CheckStockReceiptStatus(string statusMode, bool IsDisableRest = false)
        {
            foreach (DevExpress.XtraEditors.Controls.RadioGroupItem item in radiopGroupRcptMode.Properties.Items)
            {
                if (item.Value.ToString().ToLower() == statusMode)
                {
                    if (layoutControlItemDRNo.Visible)
                        item.Enabled = true;
                    else
                        item.Enabled = false;
                }
                else
                {
                    if (IsDisableRest)
                        item.Enabled = false;
                }
            }
        }
        public void CheckStockReceiptStatus(Enterprise.Controls.StockInventoryMovementMode statusMode, bool IsDisableRest = false)
        {
            foreach (DevExpress.XtraEditors.Controls.RadioGroupItem item in radiopGroupRcptMode.Properties.Items)
            {
                if ((int)item.Value == Convert.ToInt32(statusMode))
                {
                    if (layoutControlItemDRNo.Visible)
                        item.Enabled = true;
                    else
                        item.Enabled = false;
                }
                else
                {
                    if (IsDisableRest)
                        item.Enabled = false;
                }
            }
        }

        public void ChangeStockReceiptModeStatus(string statusMode, bool IsShown)
        {
            foreach (DevExpress.XtraEditors.Controls.RadioGroupItem item in radiopGroupRcptMode.Properties.Items)
            {
                if (item.Value.ToString().ToLower() == statusMode)
                    if (IsShown)
                        item.Enabled = true;
                    else
                        item.Enabled = false;
            }

        }

        public void ChangeStockReceiptModeStatus(Enterprise.Controls.StockInventoryMovementMode statusMode, bool IsShown)
        {
            radiopGroupRcptMode.EditValue = Convert.ToInt32(statusMode);


        }

        private void layoutControlItemDRNo_Hiding(object sender, EventArgs e)
        {
            ChangeStockReceiptModeStatus(Enterprise.Controls.StockInventoryMovementMode.StockTransfer, false);
        }

        private void layoutControlItemDRNo_Showing(object sender, EventArgs e)
        {
            //  ChangeStockReceiptModeStatus("transfer", true);
        }
        private void lookUpEditDRNo_CloseUp(object sender, CloseUpEventArgs e)
        {
            lookUpEditDRNo.SaveGridLayout(this.Name);

        }

        private void lookUpEditDRNo_Popup(object sender, EventArgs e)
        {
            lookUpEditDRNo.RestoreGridLayout(this.Name);

        }

        private void lookUpEditRRNo_CloseUp(object sender, CloseUpEventArgs e)
        {
            lookUpEditRRNo.SaveGridLayout(this.Name);

        }

        private void lookUpEditRRNo_Popup(object sender, EventArgs e)
        {
            lookUpEditRRNo.RestoreGridLayout(this.Name);
        }

        private void lookUpEditPONo_CloseUp(object sender, CloseUpEventArgs e)
        {
            lookUpEditPONo.SaveGridLayout(this.Name);
        }

        private void lookUpEditPONo_Popup(object sender, EventArgs e)
        {
            lookUpEditPONo.RestoreGridLayout(this.Name);
        }

        private void gridView1_PopupMenuShowing(object sender, PopupMenuShowingEventArgs e)
        {
            GridView view = sender as GridView;
            view.GridView_PopupMenuShowing(sender, e);

        }

        private void layoutControl1_PopupMenuShowing(object sender, DevExpress.XtraLayout.PopupMenuShowingEventArgs e)
        {

        }

        private void layoutControlItemRcptMode_DoubleClick(object sender, EventArgs e)
        {
            LayoutControlItem layoutItem = sender as LayoutControlItem;
            layoutItem.Enabled = !layoutItem.Enabled;
        }




        private void xctlEntityType1_OnBranchSelectedEvent(object sender, EventArgs e)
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

                    //  this.VoucherHeaderName = Branch.BranchName;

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


                    //this.VoucherHeaderName = Contact.ContactName;
                    RaiseOnContactSelectedEvent();
                }
            }



        }

        public virtual void xctlEntityType1_OnCustomerSelectedEvent(object sender, EventArgs e)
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

                    //if (this.VoucherHeaderName == "")
                    //{
                    //    //Customer custo = new Customer();
                    //    //custo = custo.Load(Convert.ToInt32(this.CustomerId));
                    //    this.VoucherHeaderName = Customer.CustomerName;
                    //    //             
                    //}
                    //else
                    //{
                    //    if (this.VoucherHeaderName.ToString().ToLower().Contains("walk-in"))
                    //    {
                    //        this.layoutControlItemName.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Always;
                    //    }
                    //}
                    //// else

                }

                foreach (RadioGroupItem item in this.radiopGroupRcptMode.Properties.Items)
                {
                    if (Convert.ToInt32(item.Value) == Convert.ToInt32(Enterprise.Controls.StockInventoryMovementMode.SalesReturn))
                    //Convert.ToInt32(item.Value) == Convert.ToInt32(Enterprise.Controls.StockInventoryMovementMode.CashPurchase))
                    {
                        item.Enabled = true;
                    }
                    else
                        item.Enabled = false;
                }

                RaiseOnCustomerSelectedEvent();


            }


        }

        private void xctlEntityType1_OnMemberSelectedEvent(object sender, EventArgs e)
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
                    //this.VoucherHeaderName = Member.MemberName;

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
            this.SubsidiaryAccount = null;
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
                    //this.VoucherHeaderName = Personnel.PersonName;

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

                    //VoucherHeaderName = Provider.ProviderName;

                    this.lookUpEditProvider.EditValue = this.ProviderId;
                    if (!IsItemsExtractedFrom_PO)
                        RaiseOnProviderSelectedEvent();
                }
            }
        }

        private void xctlEntityType1_OnSubsidiaryAccountSelectedEvent(object sender, EventArgs e)
        {
            this.Customer = null;
            this.Member = null;
            this.Branch = null;
            this.Personnel = null;
            this.Contact = null;
            this.Provider = null;
            this.ClientId = null;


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
                            // textEditAddress.Text = SubsidiaryAccountAddress.Address1 + SubsidiaryAccountAddress.Address2;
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

                    //VoucherHeaderName = SubsidiaryAccount.SubsidiaryAccountName;
                    if (!IsItemsExtractedFrom_PO)
                        RaiseOnSubsidiarySelectedEvent();

                }
            }
        }

        private void SetNameClass(StockReceipt StockReceipt)
        {
            if (StockReceipt.CustomerId != null)
            {
                this.CustomerId = Convert.ToInt32(StockReceipt.CustomerId);
                this.xctlEntityType1.SetDefaultNameClass("Customer");
                this.xctlEntityType1.SetCustomerId(Convert.ToInt32(StockReceipt.CustomerId));

            }
            if (StockReceipt.ClientId != null)
            {
                this.ClientId = Convert.ToInt32(StockReceipt.ClientId);
                this.xctlEntityType1.SetDefaultNameClass("Client");
                this.xctlEntityType1.SetClientId(Convert.ToInt32(StockReceipt.ClientId));

            }
            if (StockReceipt.MemberId != null)
            {
                // this.MemberId = Convert.ToInt32(SalesHeader.MemberId);
                //   this.Member = new Member();
                //   this.Member = this.Member.Load(this.MemberId);
                this.xctlEntityType1.SetDefaultNameClass("Member");
                this.xctlEntityType1.SetMemberId(Convert.ToInt32(StockReceipt.MemberId));
                // this.MemberId = Convert.ToInt32(SalesHeader.MemberId);

            }


            if (StockReceipt.BranchId != null)
                if (StockReceipt.BranchId > 0)
                {

                    // this.BranchId = Convert.ToInt32(SalesHeader.BranchId);
                    //   this.Branch = new Branch();
                    //   this.Branch = this.Branch.Load(this.BranchId);
                    this.xctlEntityType1.SetDefaultNameClass("Branch");
                    this.xctlEntityType1.SetBranchId(Convert.ToInt32(StockReceipt.BranchId));
                    //this.BranchId = Convert.ToInt32(SalesHeader.BranchId);

                }

            if (StockReceipt.PersonnelId != null)
                if (StockReceipt.PersonnelId > 0)
                {
                    // this.PersonnelId = Convert.ToInt32(SalesHeader.PersonnelId);
                    //   this.Personnel = new Personnel();
                    //   this.Personnel = this.Personnel.Load(this.PersonnelId);
                    this.xctlEntityType1.SetDefaultNameClass("Personnel");
                    this.xctlEntityType1.SetPersonnelId(Convert.ToInt32(StockReceipt.PersonnelId));
                    //this.PersonnelId = Convert.ToInt32(SalesHeader.PersonnelId);

                }

            if (StockReceipt.ContactId != null)
                if (StockReceipt.ContactId > 0)
                {
                    // this.ContactId = Convert.ToInt32(SalesHeader.ContactId);
                    //   this.Contact = new Contact();
                    //   this.Contact = this.Contact.Load(this.ContactId);
                    this.xctlEntityType1.SetDefaultNameClass("Contact");
                    this.xctlEntityType1.SetContactId(Convert.ToInt32(StockReceipt.ContactId));
                    //this.ContactId = Convert.ToInt32(SalesHeader.ContactId);

                }

            if (StockReceipt.ProviderId != null)
                if (StockReceipt.ProviderId > 0)

                {
                    // this.ProviderId = Convert.ToInt32(SalesHeader.ProviderId);
                    //   this.Provider = new Provider();
                    //   this.Provider = this.Provider.Load(this.ProviderId);
                    this.xctlEntityType1.SetDefaultNameClass("Provider");
                    this.xctlEntityType1.SetProviderId(Convert.ToInt32(StockReceipt.ProviderId));
                    //this.ProviderId = Convert.ToInt32(SalesHeader.ProviderId);

                }
            if (StockReceipt.SubsidiaryAccountId != null)
                if (StockReceipt.SubsidiaryAccountId > 0)
                {
                    // this.SubsidiaryAccountId = Convert.ToInt32(SalesHeader.SubsidiaryAccountId);
                    //   this.SubsidiaryAccount = new SubsidiaryAccount();
                    //   this.SubsidiaryAccount = this.SubsidiaryAccount.Load(this.SubsidiaryAccountId);
                    this.xctlEntityType1.SetDefaultNameClass("Subsidiary");
                    this.xctlEntityType1.SetSubsidiaryAccountId(Convert.ToInt32(StockReceipt.SubsidiaryAccountId));
                    //this.SubsidiaryAccountId = Convert.ToInt32(SalesHeader.SubsidiaryAccountId);

                }

        }


        public void SetReferenceDoc(string ReferenceDoc)
        {
            if (!string.IsNullOrEmpty(this.ReferenceDoc))
            {
                if (!this.ReferenceDoc.Contains(ReferenceDoc))
                    this.ReferenceDoc += (!string.IsNullOrEmpty(this.ReferenceDoc) ? ", " : "") + $"{ReferenceDoc}";
            }
            else
                this.ReferenceDoc = $"{ReferenceDoc}";

            this.textEditReferenceDoc.Text = this.ReferenceDoc;
        }
        private void dateEditTransactionDate_Validating(object sender, CancelEventArgs e)
        {
            DateEdit dateEdit = sender as DateEdit;
            if (Convert.ToDateTime(dateEdit.EditValue).Date > DateTime.Now.Date)
            {
                MessageBox.Show("Cannot set advance date than current date");
                e.Cancel = true;
            }
            else
                e.Cancel = false;
        }
        public void EnablePOReference(bool IsEnable)
        {
            this.lookUpEditPONo.Enabled = IsEnable;
        }

        public void SetDRid(int deliveryId)
        {
            this.lookUpEditDRNo.EditValue = deliveryId;
        }

        //public bool IsValid()
        //{
        //    bool retVal = false;

        //    if (IsSupplierIdentified())
        //        retVal = true;
        //    else
        //        MessageBox.Show("Please fill-in required fields");

        //    return retVal;
        //}

        //private bool IsSupplierIdentified()
        //{
        //    bool retVal = false;

        //    if (this.Customer != null)
        //    {
        //        if (this.Customer.CustomerId > 0)
        //            retVal = true;
        //    }


        //    if (this.Contact != null)
        //        retVal = true;

        //    if (this.Personnel != null)
        //        retVal = true;

        //    if (this.Member != null)
        //        retVal = true;

        //    if (this.Branch != null)
        //        retVal = true;

        //    if (this.Provider != null)
        //        retVal = true;

        //    return retVal;

        //}

        Session session = new Session();
        /// <summary>
        /// Liquidates the prepayment to clear the advances to supplier account 
        /// </summary>
        /// <param name="ctlStockTransDetails"></param>
        /// <param name="stockReceipt"></param>
        /// <param name="po"></param>
        /// <param name="prePaymentVoucherDocumentId"></param>
        /// <param name="netAmountToBeLiquidated"></param>
        /// <param name="hostBranchId"></param>
        /// <param name="VAT_InputAmountToBeLiquidated"></param>
        /// <param name="liquidationDocumentId"></param>
        /// <param name="IsEditRR"></param>
        public void LiquidatePrepayment(zctlStockTransactionDetails ctlStockTransDetails, StockReceipt stockReceipt, PurchaseOrder po, int prePaymentVoucherDocumentId, decimal netAmountToBeLiquidated, out int hostBranchId, decimal VAT_InputAmountToBeLiquidated, out decimal amountNotLiquidated, out int? liquidationDocumentId, bool IsEditRR = false, AccountTransactionDetails supplierAdvancePayableAccountTransactionDetails = null)
        {
            amountNotLiquidated = 0;

            //initialize variables to be used
            #region
            liquidationDocumentId = null;
            bool IsPrepaymentVoucherCancelled = false;
            bool hasPrepayment = false;
            DocumentInfoView ppDocInfo = null;
            DocumentInfoView poDocInfo = null;
            DocumentInfoView old_poLog = null;
            VoucherHeader prePaymentVoucher = null;
            //VoucherHeader voucherHeader = null;
            VoucherHeader vHeader = null;
            JV_Liquidation jvLiquidation = null;
            bool IsBypassLiquidation = false;
            decimal amountAvailableForLiquidation = 0;
            decimal totalLiquidation = 0;
            bool IsProceedLiquidation = false;
            CheckRegister prePaymentChk = null;
            decimal prepaymentBalance = 0;
            List<cVoucher> liquidationVoucherList = new List<cVoucher>();
            StockReceivingCostingInfo currentLiquidation = null;

            VoucherHeader jvHeader = null;

            string explanation = string.Empty;

            #endregion

            //get PO document Info
            poDocInfo = DocumentInfoView.GetByDocumentId((int)po.DocumentId);

            DocumentInfoView rrDocInfo = DocumentInfoView.GetByDocumentId(stockReceipt.DocumentId, session: session);

            ppDocInfo = DocumentInfoView.GetByDocumentId((int)prePaymentVoucherDocumentId);

            CompanyAccountingSetup accSetup = CompanyAccountingSetup.GetByBranchId(ppDocInfo.HostBranchId);

            hostBranchId = ppDocInfo.HostBranchId;

            //if the stock receipt is in edit, get the old PO and cancel the previously performed liquidation
            if (IsEditRR)
            {
                // if Purchase Order was replaced by new Purchase Order then cancel the liquidation vouchers associated with the old PO
                if (ctlStockTransDetails.OldPurchaseOrdersList.Count > 0)
                {
                    // iterate through each old PO list
                    foreach (int poId in ctlStockTransDetails.OldPurchaseOrdersList)
                    {
                        //get the old PO
                        var oldPO = PurchaseOrder.GetByPurchaseOrderId((int)poId);
                        old_poLog = DocumentInfoView.GetByDocumentId((int)oldPO.DocumentId);

                        //cancel the liquidation if there is a liquidation to that old PO
                        if (oldPO != null)
                        {
                            //determine if there is a prepayment voucher field entry
                            if (oldPO.CheckVoucherDocumentId != null)
                            {
                                //get document info for the prepayment voucher
                                ppDocInfo = DocumentInfoView.GetByDocumentId((int)oldPO.CheckVoucherDocumentId);
                                //get the old PO prepayment voucher
                                VoucherHeader oldPrePaymentVoucher = VoucherHeader.GetByDocumentId(ppDocInfo.DocumentId);

                                //get the liquidation info
                                jvLiquidation = JV_Liquidation.GetByReferenceDocumentIdAndServiceDocumentId(oldPO.DocumentId, stockReceipt.DocumentId, session);

                                //if there is already a liquidation performed in the past
                                if (jvLiquidation != null)
                                {
                                    //get the liquidation voucher
                                    var liquidationJV = VoucherHeader.GetByVoucherId((int)jvLiquidation.Liquidation_VoucherId, session);

                                    //if liquidation not cancelled
                                    if (!liquidationJV.IsCancelled)
                                        //cancel the liquidation for reason that PO was replaced by a new one
                                        Enterprise.Controls.xfrmVoucher.CancelVoucher(liquidationJV, $"Liquidation voucher was cancelled reason: PO# {old_poLog.DocNo} was replaced by {poDocInfo.DocNo}"); //cancel the liquidation JV

                                    jvLiquidation.IsCancelled = true;
                                    jvLiquidation.Save();
                                    jvLiquidation.Reload();
                                }
                            }

                        }
                    }
                }

            }

            int liquidationCreditSide = 0;

            decimal totalVAT_input = 0;

            //get the prepayment voucher
   
            prePaymentVoucher = VoucherHeader.GetByDocumentId(ppDocInfo.DocumentId);

            if (prePaymentVoucher != null)
            {
                hasPrepayment = true;

                ////if PO has prepayments from the requesting branches
                //if (po.CheckVoucherDocumentIds != null)
                //    //get the prepayment amount not yet paid for all PR branches
                //    prepaymentBalance = Enterprise.Controls.Globals.GetBalanceAmount(po.CheckVoucherDocumentIds.Split(','), session: new Session());

                //Get amount not yet settled
                //prepaymentBalance = prePaymentVoucher.GetBalanceAmount(session: session).ARBalanceAmount;


                //get info for the current liquidation transaction
                currentLiquidation = ctlStockTransDetails.GetCurrentLiquidation(prePaymentVoucher);

                //get the accounts details of the prepayment voucher
                var prePaymentDetails = VoucherDetail.GetByVoucherId(prePaymentVoucher.VoucherId);

                //iterate through each account
                foreach (VoucherDetail ppDetail in prePaymentDetails)
                {
                    //if the debit side is more than zero, get the suppllier cash advance account to be liquidated
                    if (ppDetail.Debit > 0)
                    {
                        liquidationCreditSide = ppDetail.AccountId;
                        break;
                    }
                }

                //get the check register account 
                prePaymentChk = CheckRegister.GetByVoucherId(prePaymentVoucher.VoucherId);

                //get the list of previous liquidations, if there are any
                XPCollection jvLiquidationList = JV_Liquidation.GetByMotherVoucherId(prePaymentVoucher.VoucherId);

                totalLiquidation = 0;
                decimal totalLiquidatedExcludingCurrentServiceDocument = 0;

          
                //if there are previous liquidations, cancel those liquidation if the this current prepayment voucher is cancelled, if not get the total liquidation
                if (jvLiquidationList.Count > 0)
                {
          
                    foreach (JV_Liquidation JVLiquidation in jvLiquidationList)
                    {
                        jvHeader = VoucherHeader.GetByVoucherId((int)JVLiquidation.Liquidation_VoucherId, session);

                        if (jvHeader != null)
                        {

                            // Using expression-based mapper (compile once, use many times)
                            var jvHeaderPoco = XpoMapper<VoucherHeader, cVoucher>.Map(source: jvHeader);
                            var jvDocInfo = DocumentInfoView.GetByDocumentId((int)jvHeader.DocumentId, session);
                            var serviceDocInfo = DocumentInfoView.GetByDocumentId((int)JVLiquidation.ReferenceServiceDocumentId, session);

                            if (!jvHeader.IsCancelled)
                            {
                                if (JVLiquidation.ReferenceServiceDocumentId != stockReceipt.DocumentId)
                                {

                                    XPCollection jvDetails = VoucherDetail.GetByVoucherId((int)jvHeader.VoucherId, session);

                                    if (jvDetails.Count > 0)
                                    {
                                        foreach (VoucherDetail jvDetail in jvDetails)
                                        {
                                            //if account is cash advance to supplier
                                            if (jvDetail.AccountId == accSetup.AdvancesToSupplierId)
                                            {
                                                totalLiquidatedExcludingCurrentServiceDocument += jvDetail.Credit;
                                                explanation += $"{jvDocInfo.DocNo} for {serviceDocInfo.DocNo} Amount: {string.Format("{0:n2}", jvDetail.Credit)} Trans Date:{jvHeaderPoco.TransactionDate.ToShortDateString()} (VDetail#:{jvDetail.VoucherDetailId}); ";
                                                continue;
                                            }
                                          
                                        }
                                    }
                                }
                            }
                        }
                 
                    
                    
                    }

                      
                    if (totalLiquidatedExcludingCurrentServiceDocument > 0)
                    {
                        //determine the total amount already liquidated excluding the current stock receipt
                        totalLiquidation = totalLiquidatedExcludingCurrentServiceDocument;
                    }
                    //now, process the liquidation for the current stock receipt

                    foreach (JV_Liquidation JVLiquidation in jvLiquidationList)
                    {
                        if (JVLiquidation.ReferenceServiceDocumentId == stockReceipt.DocumentId)
                        {
                            jvHeader = VoucherHeader.GetByVoucherId((int)JVLiquidation.Liquidation_VoucherId, session);

                            // Using expression-based mapper (compile once, use many times)

                            if (jvHeader != null)
                            {
                                var jvHeaderPoco = XpoMapper<VoucherHeader, cVoucher>.Map(source: jvHeader);
                                jvHeaderPoco.Detail = new List<cVoucherDetail>();

                                if (jvHeaderPoco.Particulars == null)
                                    jvHeaderPoco.Particulars = string.Empty;

                                if (explanation != string.Empty)
                                {
                                    jvHeaderPoco.Particulars =  jvHeaderPoco.Particulars.RemoveFrom(" | Previous Liquidations:");
                                    jvHeaderPoco.Particulars += $" | Previous Liquidations: {explanation}";
                                }
                                //if prepayment voucher is cancelled, cancel the liquidation
                                if (prePaymentVoucher.IsCancelled)
                                {
                                    Enterprise.Controls.xfrmVoucher.CancelVoucher(jvHeader, $"Prepayment voucher {prePaymentVoucher.DocNo} was cancelled");
                                    jvHeader.Reload();
                                }
                                //if not cancelled, get the total liquidation amount 
                                else
                                {
                                    if (!jvHeader.IsCancelled)
                                    {
                                        XPCollection jvDetails = VoucherDetail.GetByVoucherId((int)jvHeader.VoucherId, session);
                                        if (jvDetails.Count > 0)
                                        {
                                            foreach (VoucherDetail jvDetail in jvDetails)
                                            {
                                                if (jvDetail.AccountId == accSetup.VAT_InputId)
                                                {
                                                    totalVAT_input += jvDetail.Debit;
                                                    continue;
                                                }
                                            }
                                            foreach (VoucherDetail jvDetail in jvDetails)
                                            {

                                                var jvDetailPoco = XpoMapper<VoucherDetail, cVoucherDetail>.Map(source: jvDetail);

                                                //var jvDet = Globals.CopyToPoco<VoucherDetail>(jvDetail);

                                                //if account is cash advance to supplier
                                                if (jvDetail.AccountId == accSetup.AdvancesToSupplierId)
                                                {
                                                    if (prePaymentChk != null)
                                                        //totalLiquidation += prePaymentChk.CheckAmount != jvDetail.Credit ? prePaymentChk.CheckAmount : jvDetail.Credit;
                                                        totalLiquidation += netAmountToBeLiquidated > prePaymentChk.CheckAmount - totalLiquidatedExcludingCurrentServiceDocument ? prePaymentChk.CheckAmount - totalLiquidatedExcludingCurrentServiceDocument : netAmountToBeLiquidated;
                                                    else
                                                        // totalLiquidation +=  jvDetail.Credit;
                                                        totalLiquidation += netAmountToBeLiquidated > prePaymentVoucher.TotalAmount - totalLiquidatedExcludingCurrentServiceDocument ? prePaymentVoucher.TotalAmount - totalLiquidatedExcludingCurrentServiceDocument : netAmountToBeLiquidated;

                                                    jvDetailPoco.Credit = totalLiquidation;
                                                    jvDetailPoco.Debit = 0;
                                                    //jvDetail.Save();
                                                    //jvDetail.Reload();

                                                    jvHeaderPoco.TotalAmount = Convert.ToDouble(totalLiquidation);
                                                    // jvHeader.Save();
                                                    // jvHeader.Reload();
                                                    // continue;
                                                }
                                                //if accounts is VAT input account
                                                if (jvDetail.AccountId == accSetup.VAT_InputId)
                                                {
                                                    // totalVAT_input += jvDetailPoco.Debit;
                                                    //continue;
                                                }
                                                //if accounts is  Purchases Trade account
                                                if (jvDetail.AccountId == accSetup.PurchasesTradeId)
                                                {
                                                    //check if check amount is less than total purchases amount                                                
                                                    if (prePaymentChk != null)
                                                    {
                                                        var testAmount = prePaymentChk.CheckAmount + (prePaymentVoucher.TotalAmount - (prepaymentBalance + prePaymentChk.CheckAmount));
                                                        if (testAmount < jvDetailPoco.Debit)
                                                        {
                                                            //set the liquidation amount to the check amount, if the check amount was changed
                                                            jvDetailPoco.Debit = prePaymentChk.CheckAmount - totalVAT_input;
                                                            //jvDetail.Save();
                                                            //jvDetail.Reload();
                                                        }
                                                        else
                                                        {
                                                            // set to actual liquidation amount which does not exceed the check amount
                                                            jvDetailPoco.Debit = netAmountToBeLiquidated > prePaymentChk.CheckAmount - totalLiquidatedExcludingCurrentServiceDocument ? prePaymentChk.CheckAmount - totalLiquidatedExcludingCurrentServiceDocument : netAmountToBeLiquidated;
                                                            jvDetailPoco.Debit -= totalVAT_input;
                                                            //jvDetail.Save();
                                                            //jvDetail.Reload();
                                                        }
                                                    }
                                                    else // means the prepayment voucher was not paid by check, and is probably a cash payment voucher (Cash Advance / fund Transfer)
                                                    {
                                                        // set to actual liquidation amount which does not exceed the total prepayment amount
                                                        jvDetailPoco.Debit = netAmountToBeLiquidated > prePaymentVoucher.TotalAmount - totalLiquidatedExcludingCurrentServiceDocument ? prePaymentVoucher.TotalAmount - totalLiquidatedExcludingCurrentServiceDocument : netAmountToBeLiquidated;
                                                        //jvDetail.Save();
                                                        //jvDetail.Reload();
                                                    }
                                                    //continue;
                                                }

                                                jvHeaderPoco.Detail.Add(jvDetailPoco);

                                            }

                                        }
                                        jvDetails.Dispose();
                                        jvDetails = null;
                                        //jvHeader = null;

                                    }
                                }
                        
                            
                                var updatedJVHeader = Globals.GenerateVoucher(jvHeaderPoco, session);

                            }

                        }
                    }

                }

                amountAvailableForLiquidation = prePaymentVoucher.TotalAmount - totalLiquidatedExcludingCurrentServiceDocument;

                //Get total prepayment amount paid
                if (prePaymentChk != null)
                {
                    amountAvailableForLiquidation = prePaymentChk.CheckAmount == prePaymentVoucher.TotalAmount ? prePaymentChk.CheckAmount - totalLiquidatedExcludingCurrentServiceDocument : prePaymentVoucher.TotalAmount - totalLiquidatedExcludingCurrentServiceDocument;

                    //assigned empty value to checknumber
                    if (prePaymentChk.CheckNumber == null)
                        prePaymentChk.CheckNumber = string.Empty;


                    //if prepayment voucher checked or already paid and check number is assigned
                    if (prePaymentVoucher.IsChecked || prePaymentVoucher.IsPaid || prePaymentVoucher.IsValidated || prePaymentChk.CheckNumber != string.Empty)
                    {
                        //excess of liquidation will be charged as A/P and bypass the liquidation
                        if (amountAvailableForLiquidation <= totalLiquidation && netAmountToBeLiquidated > amountAvailableForLiquidation)
                        {
                            netAmountToBeLiquidated -= totalLiquidation;
                            VAT_InputAmountToBeLiquidated -= totalVAT_input;
                            IsProceedLiquidation = false;
                            IsBypassLiquidation = true;
                            amountNotLiquidated = netAmountToBeLiquidated - totalLiquidatedExcludingCurrentServiceDocument;
                            //MessageBox.Show("Amount for liquidation is greater than the check amount, excess will be charge to A / P");
                        }

                        else
                        {
                            //if total liquidation equals totalprepayment Paid...bypass the liquidation
                            if (totalLiquidation >= amountAvailableForLiquidation && totalLiquidation == (currentLiquidation == null ? netAmountToBeLiquidated : currentLiquidation.TotalCostTaxIncluded))
                            {

                                netAmountToBeLiquidated = 0;
                                IsProceedLiquidation = false;
                                IsBypassLiquidation = true;
                            }
                            //Proceed to Liquidation
                            else
                            {
                                IsProceedLiquidation = true;
                                IsBypassLiquidation = false;
                            }
                        }
                    }

                    //Cancel the prepayment voucher if no check number assigned and not yet cancelled already
                    else
                    {
                        if (!prePaymentVoucher.IsCancelled)
                        {
                            //cancel the prepayment voucher
                            Enterprise.Controls.xfrmVoucher.CancelVoucher(prePaymentVoucher, "Prepayment voucher was cancelled reason: not processed");
                            prePaymentVoucher.Reload();
                            IsPrepaymentVoucherCancelled = true;
                        }
                    }


                }
                //if not paid by check
                else
                {
                    //excess of liquidation will be charged as A/P and bypass the liquidation
                    if (amountAvailableForLiquidation <= totalLiquidation && netAmountToBeLiquidated > amountAvailableForLiquidation)
                    {
                        netAmountToBeLiquidated -= totalLiquidation;
                        VAT_InputAmountToBeLiquidated -= totalVAT_input;
                        IsProceedLiquidation = false;
                        IsBypassLiquidation = true;
                         //MessageBox.Show("Amount for liquidation is greater than the check amount, excess will be charge to A / P");
                    }

                    else
                    {
                        //if total liquidation equals totalprepayment Paid...bypass the liquidation
                        if (totalLiquidation >= amountAvailableForLiquidation && totalLiquidation == (currentLiquidation == null ? netAmountToBeLiquidated : currentLiquidation.TotalCostTaxIncluded))
                        {
                            netAmountToBeLiquidated = 0;
                            IsProceedLiquidation = false;
                            IsBypassLiquidation = true;
                        }
                        //Proceed to Liquidation
                        else
                        {
                            IsProceedLiquidation = true;
                            IsBypassLiquidation = false;
                        }
                    }
                }

                IsPrepaymentVoucherCancelled = prePaymentVoucher.IsCancelled;

            }

            //if proceed to Liquidation
            if (IsProceedLiquidation)
            {

                decimal totalCostTaxIncluded = Convert.ToDecimal(netAmountToBeLiquidated) + Convert.ToDecimal(VAT_InputAmountToBeLiquidated);

                string apRemarks = string.Empty;

                if (totalCostTaxIncluded > 0)
                    if (apRemarks == string.Empty)
                        apRemarks = poDocInfo.DocNo + ": " + string.Format("{0:n2}", totalCostTaxIncluded);

                XPCollection vDetails = null;

                var docLog = new DocumentLog(session);

                decimal liquidationAmount = 0;

                if (currentLiquidation != null)
                {
                    if (!string.IsNullOrEmpty(currentLiquidation.LiquidationVoucherIds))
                    {
                        int[] liquidationVoucherIds = Array.ConvertAll(currentLiquidation.LiquidationVoucherIds.Split(','), int.Parse);
                        if (liquidationVoucherIds.Length > 0)
                        {
                            //      liquidationVoucherIds = liquidationVoucherIds.removeDuplicate();
                            //   if (liquidationVoucherIds.Length == 1)
                            var id = liquidationVoucherIds[0];
                            if (Convert.ToInt32(id) > 0)
                                vHeader = VoucherHeader.GetByVoucherId(Convert.ToInt32(id), session);
                        }
                    }

                    if ( jvHeader != null && vHeader== null)
                    {
                        vHeader = jvHeader;
                    }
                }
                else
                {

                    //get liquidation by PO DoumentId and Stock Receipt DocumentId
                    jvLiquidation = JV_Liquidation.GetByReferenceDocumentIdAndServiceDocumentId(poDocInfo.DocumentId, stockReceipt.DocumentId, session);

                    if (jvLiquidation != null)
                        vHeader = VoucherHeader.GetByVoucherId((int)jvLiquidation.Liquidation_VoucherId, session);

                }

                //if liquidation voucher exists
                if (vHeader != null)
                {
                    var vHeaderPoco = XpoMapper<VoucherHeader, cVoucher>.Map(source: vHeader);
                 
                    vHeaderPoco.Detail = new List<cVoucherDetail>();


                    liquidationDocumentId = vHeader.DocumentId;

                    docLog = DocumentLog.GetByDocumentId(vHeader.DocumentId, session);

                    vDetails = VoucherDetail.GetByVoucherId(vHeader.VoucherId, session);

                    IsProceedLiquidation = true;
                    IsBypassLiquidation = false;
                    liquidationAmount = 0;
                    //total amount to be liquidated
                    for (int i = 0; i < vDetails.Count; i++)
                    {
                        VoucherDetail vdtl = vDetails[i] as VoucherDetail;
                      
                        if (vdtl.AccountId == liquidationCreditSide)
                        {
                            liquidationAmount += vdtl.Credit;
                        }
                    }

                    if (totalLiquidation <= liquidationAmount || IsEditRR)
                    {

                    }
                    else
                    {
                        Enterprise.Controls.xfrmVoucher.CancelVoucher(vHeader, "Liquidation voucher exceeded Prepayment amount");
                        IsProceedLiquidation = false;
                    }


                    if (!prePaymentVoucher.IsCancelled && IsProceedLiquidation)
                    {
                        vHeaderPoco.TransactionId = this.TransactionId;
                        vHeaderPoco.TransactionDate = stockReceipt.TransactionDate;
                        vHeaderPoco.ProviderId = stockReceipt.ProviderId;
                        vHeaderPoco.Name = this.Provider.ProviderName;
                        vHeaderPoco.DatePrepared = DateTime.Now;
                        vHeaderPoco.TotalAmount = Convert.ToDouble( currentLiquidation != null ? currentLiquidation.TotalCostTaxIncluded : netAmountToBeLiquidated);
                        vHeaderPoco.HostBranchId = Convert.ToInt32(docLog.HostBranchId);
                        vHeaderPoco.IsValidated = prePaymentVoucher.IsApproved || prePaymentVoucher.IsChecked || prePaymentVoucher.IsPaid;
                        vHeaderPoco.CostCenterId = prePaymentVoucher.CostCenterId;
                        //vHeader.Save();
                       // vHeader.Reload();
                    }
                    else
                    {
                        if (!vHeader.IsCancelled)
                        {
                            Enterprise.Controls.xfrmVoucher.CancelVoucher(vHeader, "Liquidation JV was cancelled because the prepayment voucher was cancelled");
                            vHeader.Reload();
                        }
                        if (!IsProceedLiquidation && !vHeader.IsCancelled)
                        {
                            Enterprise.Controls.xfrmVoucher.CancelVoucher(vHeader, "Liquidation JV was cancelled because the prepayment amount was exceeded");
                            vHeader.Reload();
                        }
                    }
                    if (prePaymentChk != null)
                    {
                        if (prePaymentChk.CheckNumber == null)
                            prePaymentChk.CheckNumber = string.Empty;

                        if (!prePaymentVoucher.IsCancelled || prePaymentChk.CheckNumber != string.Empty)
                        {
                            vHeader.Particulars = "Stock Receipt: " + rrDocInfo.DocNo + "/" + rrDocInfo.ReferenceDoc + ", Liquidation to prepayment made to " + poDocInfo.DocNo + ", " + ppDocInfo.DocNo + " Bank: " + prePaymentChk.PayingBank + ", Check Amount: " + prePaymentChk.CheckAmount.ToString("N2");
                            if (prePaymentChk.CheckNumber != null)
                                vHeader.Particulars += " w/ CN#: " + (prePaymentChk.CheckNumber != null ? prePaymentChk.CheckNumber.Trim() : "") + ", CheckDate: " + prePaymentChk.CheckDate.ToString("dddd, dd MMMM yyyy");
                            if (currentLiquidation != null)
                                vHeader.Particulars += " Details: " + currentLiquidation.ItemDescription;
                        }
                        else
                        {
                            IsPrepaymentVoucherCancelled = true;
                            vHeader.Particulars = "Stock Receipt:" + rrDocInfo.DocNo + "/" + rrDocInfo.ReferenceDoc;
                        }
                    }
                    else
                    {
                        IsPrepaymentVoucherCancelled = true;
                        vHeader.Particulars = "Stock Receipt:" + rrDocInfo.DocNo + "/" + rrDocInfo.ReferenceDoc;
                    }
                    //   }
                    //  else
                    //      vHeader.Particulars = "Stock Receipt:" + rrDocLog.DocNo + "/" + rrDocLog.ReferenceDoc;


                    decimal LiquidationVATAmount = 0;
                    if (!IsPrepaymentVoucherCancelled && IsProceedLiquidation)
                    {
                        // vHeader.IsValidated = vHeader.IsApproved;
                        vHeader.IsCancelled = false;
                        vHeader.PreparedBy = this.LoggedPersonnel.Fullname;
                        if (this.ReferenceDoc != null)
                            vHeader.DocReference = this.ReferenceDoc.Trim();

                        vHeaderPoco.DocReference += (vHeader.DocReference == string.Empty ? "" : " / ") + rrDocInfo.DocNo;
                        //vHeader.Save();
                        //vHeader.Reload();

                        vDetails = VoucherDetail.GetByVoucherId(vHeader.VoucherId, session);
                        decimal vat_Input = VAT_InputAmountToBeLiquidated;

                        bool isNoVAT = true;
                        foreach (VoucherDetail voucherDetail in vDetails)
                        {

                            var vDetailPoco = XpoMapper<VoucherDetail, cVoucherDetail>.Map(source: voucherDetail);

                            if (voucherDetail.AccountId == accSetup.PurchasesTradeId)
                            {
                                vDetailPoco.TransactionDate = vHeader.TransactionDate;
                                vDetailPoco.ProviderId = vHeader.ProviderId;
                                vDetailPoco.IsCancelled = false;
                                vDetailPoco.Debit = Convert.ToDecimal(currentLiquidation != null ? currentLiquidation.TotalCostTaxIncluded : netAmountToBeLiquidated) - Convert.ToDecimal(currentLiquidation != null ? currentLiquidation.VAT_InputAmount : VAT_InputAmountToBeLiquidated);
                                vDetailPoco.Credit = 0;
                                vDetailPoco.AccountId = accSetup.PurchasesTradeId;
                                //voucherDetail.Save();
                                //voucherDetail.Reload();
                            }

                            if (voucherDetail.AccountId == accSetup.VAT_InputId)
                            {
                                isNoVAT = false;

                                vDetailPoco.Credit = 0;
                                vDetailPoco.Debit = Convert.ToDecimal(currentLiquidation != null ? currentLiquidation.VAT_InputAmount : VAT_InputAmountToBeLiquidated);
                                vDetailPoco.ProviderId = vHeader.ProviderId;
                                //voucherDetail.Save();
                                //voucherDetail.Reload();
                                VAT_InputAmountToBeLiquidated -= voucherDetail.Debit;

                                // LiquidationVATAmount = vat_Input;
                            }

                            if (voucherDetail.AccountId == liquidationCreditSide)
                            {
                                vDetailPoco.Credit = Convert.ToDecimal(Math.Min(prePaymentChk.CheckAmount, currentLiquidation != null ? currentLiquidation.TotalCostTaxIncluded : netAmountToBeLiquidated));
                                vDetailPoco.ProviderId = vHeader.ProviderId;
                                //voucherDetail.Save();
                                //voucherDetail.Reload();

                                netAmountToBeLiquidated -= voucherDetail.Credit;
                                // LiquidationAmount = voucherDetail.Credit;
                            }
                            vHeaderPoco.Detail.Add(vDetailPoco);
                        }

                        if (isNoVAT && vat_Input > 0)
                        {
                            cVoucherDetail voucherDetail = new cVoucherDetail();
                            voucherDetail.VoucherId = vHeader.VoucherId;
                            voucherDetail.AccountId = (int)accSetup.VAT_InputId;
                            voucherDetail.TransactionDate = vHeader.TransactionDate;
                            voucherDetail.Credit = 0;
                            voucherDetail.Debit = Convert.ToDecimal(currentLiquidation != null ? currentLiquidation.VAT_InputAmount : VAT_InputAmountToBeLiquidated);
                            voucherDetail.ProviderId = vHeader.ProviderId;
                            //voucherDetail.Save();
                            //voucherDetail.Reload();
                            LiquidationVATAmount = vat_Input;

                            VAT_InputAmountToBeLiquidated -= voucherDetail.Debit;
                            vHeaderPoco.Detail.Add(voucherDetail);
                        }

                        vHeader = Globals.GenerateVoucher(voucherStruct: vHeaderPoco, session: session);

                        //Globals.UpdateSubsidiaryLedgers(vHeader.VoucherId);

                    }
                    else
                    {
                        if (!vHeader.IsCancelled)
                        {
                            Enterprise.Controls.xfrmVoucher.CancelVoucher(vHeader, "Prepayment voucher was cancelled");
                            vHeader.Reload();
                            IsPrepaymentVoucherCancelled = true;
                        }
                    }
                }
                //if there is no liquidation voucher assigned and prepayment is not cancelled, liquidate
                else
                {
                    if (!IsPrepaymentVoucherCancelled)
                    {
                        VoucherHeader liquidationVoucher = null;

                        cVoucher voucherHeader = new cVoucher();
                      
                        voucherHeader.DocCode = Enterprise.Controls.DocumentTypeCodes.GeneralJournalDocumentCode;

                        voucherHeader.TransactionDate = stockReceipt.TransactionDate;
                        voucherHeader.ProviderId = stockReceipt.ProviderId;
                        voucherHeader.TotalAmount = Convert.ToDouble(netAmountToBeLiquidated + VAT_InputAmountToBeLiquidated); // currentLiquidation != null ? currentLiquidation.TotalCostTaxIncluded : AmountToBeLiquidated;
                        voucherHeader.HostBranchId = hostBranchId;
                        voucherHeader.CostCenterId = prePaymentVoucher.CostCenterId;
                        voucherHeader.IsValidate = prePaymentVoucher.IsPaid || prePaymentVoucher.IsChecked || prePaymentVoucher.IsApproved || prePaymentVoucher.IsValidated;

                        string ppChkDetails = string.Empty;
                        if (prePaymentChk != null)
                        {
                            ppChkDetails = $"Bank: {prePaymentChk.PayingBank}, Check Amount:" + prePaymentChk.CheckAmount.ToString("N2");
                            if (prePaymentChk.CheckNumber != null)
                                ppChkDetails += " w/ CN#: " + (prePaymentChk.CheckNumber != null ? prePaymentChk.CheckNumber.Trim() : "") + ", CheckDate: " + prePaymentChk.CheckDate.ToString("dddd, dd MMMM yyyy");
                        }

                        voucherHeader.Particulars = $"Stock Receipt: {rrDocInfo.DocNo} / {rrDocInfo.ReferenceDoc}, Liquidation to prepayment made to {poDocInfo.DocNo}, {ppDocInfo.DocNo} {ppChkDetails}";

                        if (currentLiquidation != null)
                            voucherHeader.Particulars += " Details: " + currentLiquidation.ItemDescription;

                        if (explanation != string.Empty)
                        {
                            voucherHeader.Particulars = voucherHeader.Particulars.RemoveFrom(" | Previous Liquidations:");
                            voucherHeader.Particulars += $" | Previous Liquidations: {explanation}";
                        }

                        voucherHeader.IsCancelled = false;

                        if (this.ReferenceDoc != null)
                            voucherHeader.DocReference = this.ReferenceDoc.Trim();

                        voucherHeader.DocReference += " / " + rrDocInfo.DocNo;

                        var voucherDetails = new List<cVoucherDetail>();

                        cVoucherDetail voucherDetailDebit = new cVoucherDetail();
                        cVoucherDetail voucherDetailDebitVAT = new cVoucherDetail();
                        cVoucherDetail voucherDetailCredit = new cVoucherDetail();

                        //liquidate the purchases trade account
                        voucherDetailDebit.VoucherId = voucherHeader.VoucherId;
                        voucherDetailDebit.TransactionDate = voucherHeader.TransactionDate;
                        voucherDetailDebit.ProviderId = voucherHeader.ProviderId;
                        voucherDetailDebit.IsCancelled = false;
                        voucherDetailDebit.Debit = netAmountToBeLiquidated;
                        voucherDetailDebit.Credit = 0;
                        voucherDetailDebit.AccountId = accSetup.PurchasesTradeId;
                        voucherDetailDebit.SetJournalEntity(accountId: voucherDetailDebit.AccountId, branchId: Enterprise.Controls.Globals.DefaultBranch.BranchId);
                        voucherDetails.Add(voucherDetailDebit);

                        if (Convert.ToDecimal(currentLiquidation != null ? currentLiquidation.VAT_InputAmount : VAT_InputAmountToBeLiquidated) > 0)
                        {
                            voucherDetailDebitVAT.VoucherDetailId = 0;
                            voucherDetailDebitVAT.Credit = 0;
                            voucherDetailDebitVAT.Debit = VAT_InputAmountToBeLiquidated;

                            //voucherDetailDebitVAT.Debit = Convert.ToDecimal(currentLiquidation != null ? currentLiquidation.VAT_InputAmount : VAT_InputAmountToBeLiquidated);
                            voucherDetailDebitVAT.AccountId = (int)accSetup.VAT_InputId;
                            voucherDetailDebitVAT.ProviderId = voucherHeader.ProviderId;
                            voucherDetails.Add(voucherDetailDebitVAT);
                        }

                        if (liquidationCreditSide > 0)
                        {
                            voucherDetailCredit.VoucherDetailId = 0;
                            voucherDetailCredit.Debit = 0;

                            voucherDetailCredit.AccountId = liquidationCreditSide;
                            voucherDetailCredit.SetJournalEntity(accountId: voucherDetailCredit.AccountId,
                                 contactId: voucherHeader.ContactId,
                        customerId: voucherHeader.CustomerId,
                        providerId: voucherHeader.ProviderId,
                        personnelId: voucherHeader.PersonnelId,
                        clientId: voucherHeader.ClientId,
                        branchId: voucherHeader.BranchId,
                        subsidiaryAccountId: voucherHeader.SubsidiaryAccountId,
                        memberId: voucherHeader.MemberId,
                        departmentId: voucherHeader.DepartmentId,
                        divisionId: voucherHeader.DivisionId,
                        sectionId: voucherHeader.SectionId);

                            voucherDetailCredit.Credit = netAmountToBeLiquidated + VAT_InputAmountToBeLiquidated;
                            //voucherDetailCredit.Credit = Convert.ToDecimal(Math.Min(prePaymentChk.CheckAmount, currentLiquidation != null ? currentLiquidation.TotalCostTaxIncluded : netAmountToBeLiquidated));
                            voucherDetails.Add(voucherDetailCredit);
                        }

                        voucherHeader.Detail = voucherDetails;

                        liquidationVoucher = Globals.GenerateVoucher(voucherStruct: voucherHeader, session: session);

                        //Save JVLiquadation
                        jvLiquidation = JV_Liquidation.GetByLiquidationVoucherId(liquidationVoucherId: liquidationVoucher.VoucherId, session: session);

                        if (jvLiquidation == null)
                            jvLiquidation = new JV_Liquidation(session);

                        jvLiquidation.ReferenceDocumentId = poDocInfo.DocumentId; //PO that contains the voucher number of supplier advance
                        jvLiquidation.ReferenceServiceDocumentId = stockReceipt.DocumentId;
                        jvLiquidation.Mother_VoucherId = prePaymentVoucher.VoucherId; //supplier advance voucher

                        jvLiquidation.Liquidation_VoucherId = (liquidationVoucher != null ? liquidationVoucher.VoucherId : 0); //liquidation voucher

                        if (currentLiquidation != null)
                        {
                            int[] Detailds = Array.ConvertAll(currentLiquidation.StockReceiptDetailIds.Split(','), int.Parse);
                            foreach (int detailId in Detailds)
                            {
                                if (detailId > 0)
                                    jvLiquidation.UpdateReferenceServiceDetailIds(detailId);
                            }
                        }

                        jvLiquidation.Save();
                        jvLiquidation.Reload();

                        //  AmountToBeLiquidated -= liquidationVoucher.TotalAmount;

                        if (liquidationVoucher != null)
                            liquidationDocumentId = liquidationVoucher.DocumentId;


                    }
                }
            }

            // }
            if (vHeader != null)
                liquidationDocumentId = vHeader.DocumentId;

        }


        public void AdjustSales(zctlStockTransactionDetails ctlStockTransDetails, SalesReturn salesReturn, SalesHeader salesHeader, int salesVoucherDocumentId, ref decimal AmountToBeAdjusted, out int hostBranchId, ref decimal VAT_OutputAmount, out int? adjustmentVoucherId, bool IsEditRR = false)
        {
            adjustmentVoucherId = null;
            bool IsSalesVoucherCancelled = false;
            bool hasPrepayment = false;
            DocumentInfoView salesVoucherDocInfo = null;
            DocumentInfoView salesDocInfo = null;
            VoucherHeader salesVoucher = null;
            VoucherHeader voucherHeader = null;
            VoucherHeader vHeader = null;
            JV_Liquidation jvLiquidation = null;
            bool IsBypassAdjustment = false;
            decimal SalesAmount = 0;
            decimal totalAdjustment = 0;
            bool IsProceedAdjustment = false;
            CheckRegister prePaymentChk = null;
            StockReceivingCostingInfo currentAdjustment = null;
            DocumentInfoView salesReturnDocInfo = DocumentInfoView.GetByDocumentId(salesReturn.DocumentId, session: session);

            salesVoucherDocInfo = DocumentInfoView.GetByDocumentId((int)salesVoucherDocumentId);

            CompanyAccountingSetup accSetup = CompanyAccountingSetup.GetByBranchId(salesVoucherDocInfo.HostBranchId);

            hostBranchId = salesVoucherDocInfo.HostBranchId;

            AccountsReceivableConfig ARConfig = null;

            if (Enterprise.Controls.Globals.DefaultAccountsReceivableTradeConfigId != null)
                ARConfig = AccountsReceivableConfig.GetByAccountsReceivableConfigId(Convert.ToInt32(Enterprise.Controls.Globals.DefaultAccountsReceivableTradeConfigId));
            else
                ARConfig = AccountsReceivableConfig.GetByCreditAccountId((int)Enterprise.Controls.Globals.CompanyAccountSetup.SalesOfStockId);

            if (IsEditRR)
            {
                // if Purchase Order was replaced by new Purchase Order then cancel the liquidation vouchers associated with the old PO
                if (ctlStockTransDetails.OldSalesHeaderList.Count > 0)
                {
                    foreach (int salesHeaderId in ctlStockTransDetails.OldSalesHeaderList)
                    {
                        var oldSalesHeader = SalesHeader.GetBySalesHeaderId((int)salesHeaderId);
                        if (oldSalesHeader != null)
                        {
                            if (oldSalesHeader.VoucherId > 0)
                            {
                                // salesVoucherDocInfo = DocumentInfoView.GetByDocumentId((int)oldSalesHeader.CheckVoucherDocumentId);
                                //VoucherHeader oldSalesHeaderVoucher = VoucherHeader.GetByVoucherId(oldSalesHeader.VoucherId);

                                //jvLiquidation = JV_Liquidation.GetByReferenceDocumentIdAndServiceDocumentId(oldSalesHeader.DocumentId, salesReturn.DocumentId, session);

                                //if (jvLiquidation != null)
                                //{
                                //    var liquidationJV = VoucherHeader.GetByVoucherId((int)jvLiquidation.Liquidation_VoucherId, session);
                                //    if (!liquidationJV.IsCancelled)
                                //        Enterprise.Controls.xfrmVoucher.CancelVoucher(liquidationJV, "Liquidation voucher was cancelled reason: PO# was replaced"); //cancel the liquidation JV

                                //    jvLiquidation.IsCancelled = true;
                                //    jvLiquidation.Save();
                                //}
                                /*
                                #region "OldCode"
                                //if (oldPrePaymentVoucher != null)
                                //{
                                //    var prePaymentChk = CheckRegister.GetByVoucherId((int)oldPrePaymentVoucher.VoucherId);

                                //    XPCollection jvLiquidationList = JV_Liquidation.GetByMotherVoucherId(oldPrePaymentVoucher.VoucherId);

                                //    totalLiquidation = 0;
                                //    if (jvLiquidationList.Count > 0)
                                //    {
                                //        foreach (JV_Liquidation JVLiquidation in jvLiquidationList)
                                //        {
                                //            VoucherHeader jvHeader = VoucherHeader.GetByVoucherId((int)JVLiquidation.Liquidation_VoucherId, session);
                                //            if (!jvHeader.IsCancelled)
                                //            {
                                //                XPCollection jvDetails = VoucherDetail.GetByVoucherId((int)jvHeader.VoucherId, session);
                                //                foreach (VoucherDetail jvDetail in jvDetails)
                                //                {
                                //                    if (jvDetail.AccountId == accSetup.AdvancesToSupplierId)
                                //                    {
                                //                        totalLiquidation += jvDetail.Credit;
                                //                    }
                                //                }
                                //                jvDetails.Dispose();
                                //                jvDetails = null;
                                //                jvHeader = null;
                                //            }
                                //        }
                                //    }




                                //    if (prePaymentChk.CheckNumber == null)
                                //        prePaymentChk.CheckNumber = string.Empty;
                                //    if (prePaymentVoucher.IsChecked || prePaymentChk.CheckNumber != string.Empty)
                                //    {
                                //        if (prePaymentChk.CheckAmount >= totalLiquidation)
                                //            IsProceedLiquidation = false;
                                //        else
                                //            IsProceedLiquidation = true;

                                //    }
                                //    else
                                //    {
                                //        if (!oldPrePaymentVoucher.IsCancelled)
                                //        {
                                //            Enterprise.Controls.xfrmVoucher.CancelVoucher(oldPrePaymentVoucher, "Prepayment voucher was cancelled reason: not processed");
                                //            oldPrePaymentVoucher.Reload();
                                //           // IsPrepaymentVoucherCancelled = true;
                                //        }
                                //    }
                                //}
                                #endregion "oldCode"
                                */
                            }

                        }
                    }
                }



            }

            int adjustmentCreditSide = 0;
            int? accountsReceivableId = 0;
            decimal totalVAT_output = 0;
            salesVoucher = VoucherHeader.GetByDocumentId(salesVoucherDocInfo.DocumentId);
            if (salesVoucher != null)
            {
                IsProceedAdjustment = true;

                currentAdjustment = ctlStockTransDetails.GetCurrentAdjustment(salesVoucher.VoucherId);

                var salesTransactionDetails = VoucherDetail.GetByVoucherId(salesVoucher.VoucherId);
                foreach (VoucherDetail ppDetail in salesTransactionDetails)
                {
                    if (ppDetail.Debit > 0)
                    {
                        adjustmentCreditSide = ppDetail.AccountId;
                        accountsReceivableId = ppDetail.AccountsReceivableId;
                        break;
                    }
                }

                /*
                XPCollection jvLiquidationList = JV_Liquidation.GetByMotherVoucherId(salesVoucher.VoucherId);

                totalAdjustment = 0;
                if (jvLiquidationList.Count > 0)
                {
                    foreach (JV_Liquidation JVLiquidation in jvLiquidationList)
                    {
                        VoucherHeader jvHeader = VoucherHeader.GetByVoucherId((int)JVLiquidation.Liquidation_VoucherId, session);
                        if (jvHeader != null)
                        {
                            if (salesVoucher.IsCancelled)
                            {
                                Enterprise.Controls.xfrmVoucher.CancelVoucher(jvHeader, "Prepayment voucher was cancelled");
                                jvHeader.Reload();
                            }
                            else
                            {
                                if (!jvHeader.IsCancelled)
                                {
                                    XPCollection jvDetails = VoucherDetail.GetByVoucherId((int)jvHeader.VoucherId, session);
                                    if (jvDetails.Count > 0)
                                        foreach (VoucherDetail jvDetail in jvDetails)
                                        {
                                            if (jvDetail.AccountId == accSetup.AdvancesToSupplierId)
                                            {
                                                totalAdjustment += jvDetail.Credit;
                                            }
                                            if (jvDetail.AccountId == accSetup.VAT_InputId)
                                            {
                                                totalVAT_output += jvDetail.Debit;
                                            }
                                            if (jvDetail.AccountId == accSetup.PurchasesTradeId)
                                            {
                                                prePaymentChk = CheckRegister.GetByVoucherId(salesVoucher.VoucherId);
                                                if (prePaymentChk.CheckAmount < jvDetail.Debit)
                                                {
                                                    jvDetail.Debit = prePaymentChk.CheckAmount;
                                                    jvDetail.Save();
                                                    jvDetail.Reload();
                                                }
                                            }
                                        }
                                    jvDetails.Dispose();
                                    jvDetails = null;
                                    jvHeader = null;

                                }
                            }
                        }
                    }
                }
                */

                /*
                 prePaymentChk = CheckRegister.GetByVoucherId(salesVoucher.VoucherId);
                 if (prePaymentChk != null)
                     SalesAmount = prePaymentChk.CheckAmount;

                 if (prePaymentChk.CheckNumber == null)
                     prePaymentChk.CheckNumber = string.Empty;

                 if (salesVoucher.IsChecked || salesVoucher.IsPaid || prePaymentChk.CheckNumber != string.Empty)
                 {
                     if (prePaymentChk.CheckAmount <= totalAdjustment && AmountToBeAdjusted > prePaymentChk.CheckAmount)
                     {
                         AmountToBeAdjusted -= totalAdjustment;
                         VAT_OutputAmount -= totalVAT_output;
                         IsProceedAdjustment = false;
                         IsBypassAdjustment = true;
                         MessageBox.Show("Amount for liquidation is greater than the check amount, excess will be charge to A / P");
                     }
                     else
                     {
                         if (totalAdjustment >= prePaymentChk.CheckAmount && totalAdjustment == (currentAdjustment == null ? AmountToBeAdjusted : currentAdjustment.TotalCostTaxIncluded))
                         {
                             AmountToBeAdjusted = 0;
                             IsProceedAdjustment = false;
                             IsBypassAdjustment = true;
                         }
                         else
                         {
                             IsProceedAdjustment = true;
                             IsBypassAdjustment = false;
                         }
                     }
                 }
                 else
                 {
                     if (!salesVoucher.IsCancelled)
                     {
                         Enterprise.Controls.xfrmVoucher.CancelVoucher(salesVoucher, "Prepayment voucher was cancelled reason: not processed");
                         salesVoucher.Reload();
                         IsSalesVoucherCancelled = true;
                     }
                 }

                 IsSalesVoucherCancelled = salesVoucher.IsCancelled;
                 */
            }

            if (IsProceedAdjustment)
            {

                salesDocInfo = DocumentInfoView.GetByDocumentId((int)salesHeader.DocumentId);

                decimal totalCostTaxIncluded = Convert.ToDecimal(AmountToBeAdjusted);

                string apRemarks = string.Empty;

                if (totalCostTaxIncluded > 0)
                    if (apRemarks == string.Empty)
                        apRemarks = salesDocInfo.DocNo + ": " + string.Format("{0:n2}", totalCostTaxIncluded);


                XPCollection vDetails = null;

                var docLog = new DocumentLog(session);

                decimal adjustmentAmount = 0;

                if (currentAdjustment != null)
                {
                    if (!string.IsNullOrEmpty(currentAdjustment.AdjustmentVoucherIds))
                    {
                        int[] adjustmentVoucherIds = Array.ConvertAll(currentAdjustment.AdjustmentVoucherIds.Split(','), int.Parse);
                        if (adjustmentVoucherIds.Length > 0)
                        {                       //      liquidationVoucherIds = liquidationVoucherIds.removeDuplicate();
                                                //   if (liquidationVoucherIds.Length == 1)
                            var id = adjustmentVoucherIds[0];
                            if (Convert.ToInt32(id) > 0)
                                vHeader = VoucherHeader.GetByVoucherId(Convert.ToInt32(id), session);
                        }
                    }
                }
                else
                {
                    //    //get liquidation by PO DoumentId and Stock Receipt DocumentId
                    //    jvLiquidation = JV_Liquidation.GetByReferenceDocumentIdAndServiceDocumentId(salesDocInfo.DocumentId, salesReturn.DocumentId, session);
                    //    if (jvLiquidation != null)
                    //        vHeader = VoucherHeader.GetByVoucherId((int)jvLiquidation.Liquidation_VoucherId, session);
                }

                //if prepayment voucher exists
                if (vHeader != null)
                {
                    adjustmentVoucherId = vHeader.VoucherId;

                    docLog = DocumentLog.GetByDocumentId(vHeader.DocumentId, session);

                    vDetails = VoucherDetail.GetByVoucherId(vHeader.VoucherId, session);
                    IsProceedAdjustment = true;
                    IsBypassAdjustment = false;
                    adjustmentAmount = 0;
                    //total amount to be liquidated
                    foreach (VoucherDetail vdtl in vDetails)
                    {
                        if (vdtl.AccountId == adjustmentCreditSide)
                        {
                            adjustmentAmount += vdtl.Credit;
                        }
                    }

                    if (totalAdjustment <= adjustmentAmount || IsEditRR)
                    {

                    }
                    else
                    {
                        Enterprise.Controls.xfrmVoucher.CancelVoucher(vHeader, "Liquidation voucher exceeded Prepayment amount");
                        IsProceedAdjustment = false;
                    }

                    //if sales voucher is not cancelled
                    if (!salesVoucher.IsCancelled && IsProceedAdjustment)
                    {
                        vHeader.TransactionId = this.TransactionId;
                        vHeader.TransactionDate = salesReturn.TransactionDate;
                        vHeader.ProviderId = salesReturn.ProviderId;
                        vHeader.Name = this.Provider.ProviderName;
                        vHeader.DatePrepared = DateTime.Now;
                        vHeader.TotalAmount = currentAdjustment != null ? currentAdjustment.TotalCostTaxIncluded : AmountToBeAdjusted;
                        vHeader.HostBranchId = docLog.HostBranchId;
                        vHeader.IsValidated = salesVoucher.IsApproved || salesVoucher.IsChecked || salesVoucher.IsPaid;
                        vHeader.CostCenterId = salesVoucher.CostCenterId;
                    }
                    else
                    {
                        if (!vHeader.IsCancelled)
                        {
                            Enterprise.Controls.xfrmVoucher.CancelVoucher(vHeader, "Liquidation JV was cancelled because the prepayment voucher was cancelled");
                            vHeader.Reload();
                        }
                        if (!IsProceedAdjustment && !vHeader.IsCancelled)
                        {
                            Enterprise.Controls.xfrmVoucher.CancelVoucher(vHeader, "Liquidation JV was cancelled because the prepayment amount was exceeded");
                            vHeader.Reload();
                        }
                    }

                    if (prePaymentChk.CheckNumber == null)
                        prePaymentChk.CheckNumber = string.Empty;
                    if (!salesVoucher.IsCancelled || prePaymentChk.CheckNumber != string.Empty)
                    {
                        vHeader.Particulars = "Stock Receipt: " + salesReturnDocInfo.DocNo + "/" + salesReturnDocInfo.ReferenceDoc + ", Liquidation to prepayment made to " + salesDocInfo.DocNo + ", " + salesVoucherDocInfo.DocNo + " Bank: " + prePaymentChk.PayingBank + ", Check Amount: " + prePaymentChk.CheckAmount.ToString("N2");
                        if (prePaymentChk.CheckNumber != null)
                            vHeader.Particulars += " w/ CN#: " + (prePaymentChk.CheckNumber != null ? prePaymentChk.CheckNumber.Trim() : "") + ", CheckDate: " + prePaymentChk.CheckDate.ToString("dddd, dd MMMM yyyy");
                        if (currentAdjustment != null)
                            vHeader.Particulars += " Details: " + currentAdjustment.ItemDescription;
                    }
                    else
                    {
                        IsSalesVoucherCancelled = true;
                        vHeader.Particulars = "Stock Receipt:" + salesReturnDocInfo.DocNo + "/" + salesReturnDocInfo.ReferenceDoc;
                    }
                    //   }
                    //  else
                    //      vHeader.Particulars = "Stock Receipt:" + rrDocLog.DocNo + "/" + rrDocLog.ReferenceDoc;


                    decimal LiquidationVATAmount = 0;
                    if (!IsSalesVoucherCancelled && IsProceedAdjustment)
                    {
                        // vHeader.IsValidated = vHeader.IsApproved;
                        vHeader.IsCancelled = false;
                        vHeader.PreparedBy = this.LoggedPersonnel.Fullname;
                        if (this.ReferenceDoc != null)
                            vHeader.DocReference = this.ReferenceDoc.Trim();

                        vHeader.DocReference += (vHeader.DocReference == string.Empty ? "" : " / ") + salesReturnDocInfo.DocNo;
                        vHeader.Save();
                        vHeader.Reload();

                        vDetails = VoucherDetail.GetByVoucherId(vHeader.VoucherId, session);
                        decimal vat_Input = VAT_OutputAmount;

                        bool isNoVAT = true;
                        foreach (VoucherDetail voucherDetail in vDetails)
                        {
                            if (voucherDetail.AccountId == accSetup.PurchasesTradeId)
                            {
                                voucherDetail.TransactionDate = vHeader.TransactionDate;
                                voucherDetail.ProviderId = vHeader.ProviderId;
                                voucherDetail.IsCancelled = false;
                                voucherDetail.Debit = Convert.ToDecimal(currentAdjustment != null ? currentAdjustment.TotalCostTaxIncluded : AmountToBeAdjusted) - Convert.ToDecimal(currentAdjustment != null ? currentAdjustment.VAT_InputAmount : VAT_OutputAmount);
                                voucherDetail.Credit = 0;
                                voucherDetail.AccountId = accSetup.PurchasesTradeId;
                                voucherDetail.Save();
                                voucherDetail.Reload();
                            }

                            if (voucherDetail.AccountId == accSetup.VAT_InputId)
                            {
                                isNoVAT = false;

                                voucherDetail.Credit = 0;
                                voucherDetail.Debit = Convert.ToDecimal(currentAdjustment != null ? currentAdjustment.VAT_InputAmount : VAT_OutputAmount);
                                voucherDetail.ProviderId = vHeader.ProviderId;
                                voucherDetail.Save();
                                voucherDetail.Reload();
                                VAT_OutputAmount -= voucherDetail.Debit;

                                // LiquidationVATAmount = vat_Input;
                            }

                            if (voucherDetail.AccountId == adjustmentCreditSide)
                            {
                                voucherDetail.Credit = Convert.ToDecimal(Math.Min(prePaymentChk.CheckAmount, currentAdjustment != null ? currentAdjustment.TotalCostTaxIncluded : AmountToBeAdjusted));
                                voucherDetail.ProviderId = vHeader.ProviderId;
                                voucherDetail.Save();
                                voucherDetail.Reload();

                                AmountToBeAdjusted -= voucherDetail.Credit;
                                // LiquidationAmount = voucherDetail.Credit;
                            }
                        }

                        if (isNoVAT && vat_Input > 0)
                        {
                            VoucherDetail voucherDetail = new VoucherDetail(session);
                            voucherDetail.VoucherId = vHeader.VoucherId;
                            voucherDetail.AccountId = (int)accSetup.VAT_InputId;
                            voucherDetail.TransactionDate = vHeader.TransactionDate;
                            voucherDetail.Credit = 0;
                            voucherDetail.Debit = Convert.ToDecimal(currentAdjustment != null ? currentAdjustment.VAT_InputAmount : VAT_OutputAmount);
                            voucherDetail.ProviderId = vHeader.ProviderId;
                            voucherDetail.Save();
                            voucherDetail.Reload();
                            LiquidationVATAmount = vat_Input;

                            VAT_OutputAmount -= voucherDetail.Debit;
                        }

                        Globals.UpdateSubsidiaryLedgers(vHeader.VoucherId);

                    }
                    else
                    {
                        if (!vHeader.IsCancelled)
                        {
                            Enterprise.Controls.xfrmVoucher.CancelVoucher(vHeader, "Prepayment voucher was cancelled");
                            vHeader.Reload();
                            IsSalesVoucherCancelled = true;
                        }
                    }
                }
                else  //if there is no prepayment voucher assigned and prepayment is not cancelled
                {
                    if (!IsSalesVoucherCancelled)
                    {

                        docLog = new DocumentLog(session);
                        voucherHeader = new VoucherHeader(session);

                        voucherHeader.DocumentId = docLog.GetNextDocNo(Enterprise.Controls.DocumentTypeCodes.CreditMemoDocumentCode, Convert.ToInt32(Enterprise.Controls.Globals.LoggedPersonnel.PersonnelId), salesReturn.TransactionDate, Convert.ToInt32(hostBranchId), session);

                        voucherHeader.VoucherNumber = docLog.BranchDocNo;
                        voucherHeader.TransactionId = this.TransactionId;
                        voucherHeader.TransactionDate = salesReturn.TransactionDate;
                        if (salesHeader.ProviderId != null)
                            voucherHeader.ProviderId = salesHeader.ProviderId;
                        if (salesHeader.CustomerId != null)
                            voucherHeader.CustomerId = salesHeader.CustomerId;
                        if (salesHeader.ClientId != null)
                            voucherHeader.ClientId = salesHeader.ClientId;
                        if (salesHeader.PersonnelId != null)
                            voucherHeader.PersonnelId = salesHeader.PersonnelId;
                        if (salesHeader.ContactId != null)
                            voucherHeader.ContactId = salesHeader.ContactId;
                        if (salesHeader.MemberId != null)
                            voucherHeader.MemberId = salesHeader.MemberId;
                        if (salesHeader.BranchId != null)
                            voucherHeader.BranchId = salesHeader.BranchId;
                        if (salesHeader.SubsidiaryAccountId != null)
                            voucherHeader.SubsidiaryAccountId = salesHeader.SubsidiaryAccountId;

                        voucherHeader.Name = salesHeader.NameOfBuyer;

                        voucherHeader.DatePrepared = DateTime.Now;
                        voucherHeader.TotalAmount = currentAdjustment != null ? currentAdjustment.TotalPriceTaxIncluded : AmountToBeAdjusted;
                        voucherHeader.HostBranchId = hostBranchId;
                        voucherHeader.CostCenterId = salesVoucher.CostCenterId;
                        voucherHeader.IsValidated = true;

                        voucherHeader.Particulars = $"Sales Return: {salesReturnDocInfo.DocNo}/{salesReturnDocInfo.ReferenceDoc}, adjustment made to {salesDocInfo.DocNo}, {salesVoucherDocInfo.DocNo}";
                        if (currentAdjustment != null)
                            voucherHeader.Particulars += " Details: " + currentAdjustment.ItemDescription;

                        voucherHeader.IsCancelled = false;
                        voucherHeader.PreparedBy = this.LoggedPersonnel.Fullname;
                        if (this.ReferenceDoc != null)
                            voucherHeader.DocReference = this.ReferenceDoc.Trim();
                        voucherHeader.DocReference += " / " + salesReturnDocInfo.DocNo;
                        voucherHeader.Save();
                        voucherHeader.Reload();

                        /*
                        xctlVoucherHeader ctlVoucherHeader1 = new xctlVoucherHeader();
                        //VoucherHeader voucherHeader = null;
                        ctlVoucherHeader1.DocCode = Enterprise.Controls.DocumentTypeCodes.CreditMemoDocumentCode;
                        ctlVoucherHeader1.hostBranchId = salesVoucher.HostBranchId == null ? Enterprise.Controls.Globals.DefaultBranch.BranchId : (int)salesVoucher.HostBranchId;

                        if (salesVoucher.CostCenterId != null)
                            ctlVoucherHeader1.CostCenterId = salesVoucher.CostCenterId;

                        if (salesVoucher.ProviderId > 0)
                        {
                            ctlVoucherHeader1.ProviderId = salesVoucher.ProviderId;

                            var entity = Provider.GetByProviderId((int)salesVoucher.ProviderId);
                            ctlVoucherHeader1.VoucherHeaderName = entity.ProviderName;
                        }
                        if (salesVoucher.CustomerId != null)
                        {
                            ctlVoucherHeader1.CustomerId = salesVoucher.CustomerId;

                            var entity = Customer.GetByCustomerId(Convert.ToInt32(salesVoucher.CustomerId), session: session);
                            ctlVoucherHeader1.VoucherHeaderName = entity.CustomerName;
                        }
                        if (salesVoucher.ContactId != null)
                        {
                            ctlVoucherHeader1.ContactId = salesVoucher.ContactId;

                            var entity = Contact.GetByContactId(Convert.ToInt32(salesVoucher.ContactId), session: session);
                            ctlVoucherHeader1.VoucherHeaderName = entity.ContactName;
                        }
                        if (salesVoucher.PersonnelId != null)
                        {
                            ctlVoucherHeader1.PersonnelId = salesVoucher.PersonnelId;

                            var entity = Personnel.GetByPersonnelId(Convert.ToInt32(salesVoucher.PersonnelId), session: session);
                            ctlVoucherHeader1.VoucherHeaderName = entity.PersonName;
                        }
                        if (salesVoucher.MemberId != null)
                        {
                            ctlVoucherHeader1.MemberId = salesVoucher.MemberId;

                            var entity = Member.GetByMemberId(Convert.ToInt32(salesVoucher.MemberId), session: session);
                            ctlVoucherHeader1.VoucherHeaderName = entity.MemberName;
                        }

                        if (salesVoucher.BranchId != null)
                        {
                            ctlVoucherHeader1.BranchId = salesVoucher.BranchId;

                            var entity = Branch.GetByBranchId(Convert.ToInt32(salesVoucher.BranchId), session: session);
                            ctlVoucherHeader1.VoucherHeaderName = entity.BranchName;
                        }
                        if (salesVoucher.SubsidiaryAccountId != null)
                        {
                            ctlVoucherHeader1.SubsidiaryAccountId = (int)salesVoucher.SubsidiaryAccountId;

                            var entity = SubsidiaryAccount.GetBySubsidiaryAccountId(Convert.ToInt32(salesVoucher.SubsidiaryAccountId), session: session);
                            ctlVoucherHeader1.VoucherHeaderName = entity.AccountName;
                        }
                        ctlVoucherHeader1.TransactionDate = salesVoucher.TransactionDate;
                        ctlVoucherHeader1.TotalAmount = Convert.ToDouble(currentAdjustment != null ? currentAdjustment.TotalCostTaxIncluded : AmountToBeAdjusted);
                      //  ctlVoucherHeader1.Tag = salesVoucher.SessionUser;
                        ctlVoucherHeader1.Particulars = $"Sales Return: {salesReturnDocInfo.DocNo}/{salesReturnDocInfo.ReferenceDoc}, adjustment made to {salesDocInfo.DocNo}, {salesVoucherDocInfo.DocNo}";
                        ctlVoucherHeader1.Particulars += " Details: " + currentAdjustment.ItemDescription;

                       // ctlVoucherHeader1.DocReference = salesVoucher.ReferenceDoc;

                        */



                        VoucherDetail voucherDetail = new VoucherDetail(session);
                        voucherDetail.VoucherId = voucherHeader.VoucherId;
                        voucherDetail.TransactionDate = voucherHeader.TransactionDate;

                        if (voucherHeader.ProviderId != null)
                            voucherDetail.ProviderId = voucherHeader.ProviderId;
                        if (voucherHeader.CustomerId != null)
                            voucherDetail.CustomerId = voucherHeader.CustomerId;
                        if (voucherHeader.ClientId != null)
                            voucherDetail.ClientId = voucherHeader.ClientId;
                        if (voucherHeader.PersonnelId != null)
                            voucherDetail.PersonnelId = voucherHeader.PersonnelId;
                        if (voucherHeader.ContactId != null)
                            voucherDetail.ContactId = voucherHeader.ContactId;
                        if (voucherHeader.MemberId != null)
                            voucherDetail.MemberId = voucherHeader.MemberId;
                        if (voucherHeader.BranchId != null)
                            voucherDetail.BranchId = voucherHeader.BranchId;
                        if (voucherHeader.SubsidiaryAccountId != null)
                            voucherDetail.SubsidiaryAccountId = voucherHeader.SubsidiaryAccountId;

                        voucherDetail.IsCancelled = false;
                        voucherDetail.Debit = Convert.ToDecimal(currentAdjustment != null ? currentAdjustment.TotalPriceTaxExcluded : AmountToBeAdjusted - Convert.ToDecimal(VAT_OutputAmount));
                        voucherDetail.Credit = 0;
                        if (ARConfig != null)
                            voucherDetail.AccountId = Convert.ToInt32(ARConfig.CreditAccountId);
                        else
                            voucherDetail.AccountId = Convert.ToInt32(accSetup.SalesOfStockId);

                        voucherDetail.Save();
                        voucherDetail.Reload();

                        if (Convert.ToDecimal(currentAdjustment != null ? currentAdjustment.VAT_OutputAmount : VAT_OutputAmount) > 0)
                        {
                            voucherDetail.VoucherDetailId = 0;
                            voucherDetail.Credit = 0;
                            voucherDetail.Debit = Convert.ToDecimal(currentAdjustment != null ? currentAdjustment.VAT_OutputAmount : VAT_OutputAmount);
                            voucherDetail.AccountId = (int)accSetup.VAT_OutputId;
                            if (voucherHeader.ProviderId != null)
                                voucherDetail.ProviderId = voucherHeader.ProviderId;
                            if (voucherHeader.CustomerId != null)
                                voucherDetail.CustomerId = voucherHeader.CustomerId;
                            if (voucherHeader.ClientId != null)
                                voucherDetail.ClientId = voucherHeader.ClientId;
                            if (voucherHeader.PersonnelId != null)
                                voucherDetail.PersonnelId = voucherHeader.PersonnelId;
                            if (voucherHeader.ContactId != null)
                                voucherDetail.ContactId = voucherHeader.ContactId;
                            if (voucherHeader.MemberId != null)
                                voucherDetail.MemberId = voucherHeader.MemberId;
                            if (voucherHeader.BranchId != null)
                                voucherDetail.BranchId = voucherHeader.BranchId;
                            if (voucherHeader.SubsidiaryAccountId != null)
                                voucherDetail.SubsidiaryAccountId = voucherHeader.SubsidiaryAccountId;

                            voucherDetail.Save();
                            voucherDetail.Reload();

                            VAT_OutputAmount -= voucherDetail.Debit;
                        }

                        if (adjustmentCreditSide > 0)
                        {
                            voucherDetail.VoucherDetailId = 0;
                            voucherDetail.Debit = 0;

                            voucherDetail.AccountId = adjustmentCreditSide;
                            voucherDetail.AccountsReceivableId = accountsReceivableId;
                            voucherDetail.Credit = Convert.ToDecimal(currentAdjustment != null ? currentAdjustment.TotalPriceTaxIncluded : AmountToBeAdjusted);
                            voucherDetail.Save();
                            voucherDetail.Reload();

                            // AmountToBeAdjusted -= voucherDetail.Credit;
                        }
                        //   Enterprise.Controls.xctlAccountDetails.UpdateOtherLedgers(ref voucherHeader, voucherDetail, voucherHeader.DocReference, voucherHeader.Particulars, session: session);

                        Globals.UpdateSubsidiaryLedgers(voucherHeader.VoucherId);

                        ////Save JVLiquadation
                        //jvLiquidation = new JV_Liquidation(session);
                        //jvLiquidation.ReferenceDocumentId = salesDocInfo.DocumentId; //PO that contains the voucher number of supplier advance
                        //jvLiquidation.ReferenceServiceDocumentId = salesReturn.DocumentId;
                        //jvLiquidation.Mother_VoucherId = salesVoucher.VoucherId; //supplier advance voucher
                        //jvLiquidation.Liquidation_VoucherId = voucherHeader.VoucherId; //liquidation voucher

                        //if (currentAdjustment != null)
                        //    jvLiquidation.ReferenceServiceDetailIds = currentAdjustment.StockReceiptDetailIds;

                        //jvLiquidation.Save();
                        //jvLiquidation.Reload();


                        //if (!this.IsByPassCashRegister)
                        //    if (Enterprise.Controls.Globals.LoggedCashier != null)
                        //    {
                        //        Enterprise.Controls.Globals.CashRegisterCashOUT(cashRegisterId: (int)Enterprise.Controls.Globals.DefaultBranch.CashRegisterId, CashOutAmount: Convert.ToDecimal(AmountToBeAdjusted), voucherHeader: voucherHeader);

                        //        //CashRegister cashRegister = CashRegister.GetByCashRegisterId(Convert.ToInt32(Enterprise.Controls.Globals.DefaultBranch.CashRegisterId), session: session);
                        //        //if (cashRegister.IsOpen)
                        //        //{
                        //        //    CashRegisterTransactionDetail cashTransDetail = new Types.GeneratedTypes.XPO.CashRegisterTransactionDetail(session);
                        //        //    cashTransDetail.DeductCash(Enterprise.Controls.Globals.LoggedCashier.CashierId, Convert.ToDecimal(this.zctlStockTransactionDetails1.colTotalCost.SummaryItem.SummaryValue), ref cashRegister, voucherHeader);
                        //        //}
                        //    }


                    }
                }
            }
            // }
            if (voucherHeader != null)
                adjustmentVoucherId = voucherHeader.VoucherId;
            if (vHeader != null)
                adjustmentVoucherId = vHeader.VoucherId;

            salesReturn.CM_VoucherId = adjustmentVoucherId;
            salesReturn.Save();
            salesReturn.Reload();
        }


        public bool AddAccountsPayable(StockReceipt stockReceipt, DocumentInfoView rrDocLog, DocumentInfoView poDocLog, decimal netCost, decimal VATInputAmount, decimal DiscountAmount, int hostBranchId, ref int? AP_VoucherId,ref AccountTransactionDetails liquidationTransactionAccount, string poReferenceNumbers = null, string apRemarks = null, string vAT_InputRemarks = null, string apDetails = null, int? costCenterId = null, Decimal freightInAmount = 0)
        {
            CompanyAccountingSetup accSetup = CompanyAccountingSetup.GetByBranchId(hostBranchId);

            Enterprise.Controls.APParameter app = new Enterprise.Controls.APParameter();
            app.HostBranchId = hostBranchId;
            app.APAccountId = accSetup.PurchasesTradeId;
            app.APConfig = AccountsPayableConfig.GetByDebitAccountId(Convert.ToInt32(app.APAccountId), session: session);

            app.CostCenterId = costCenterId == 0 ? null : costCenterId;
            app.ServiceDocumentId = stockReceipt.DocumentId;

            if (poDocLog != null)
                if (poDocLog.DocumentId > 0)
                    app.ReferenceDocumentId = poDocLog.DocumentId;


            if (AP_VoucherId != null)
                app.DocumentId = VoucherHeader.GetByVoucherId(Convert.ToInt32(AP_VoucherId)).DocumentId;
            else
            {
                if (stockReceipt.AP_VoucherIds != null)
                {
                    int[] nums = Array.ConvertAll(stockReceipt.AP_VoucherIds.Split(','), int.Parse);
                    if (nums.Length > 0)
                    {
                        foreach (int n in nums)
                        {
                            var vHead = VoucherHeader.GetByVoucherId(Convert.ToInt32(n));
                            if (vHead != null)
                            {
                                if (!vHead.IsCancelled)
                                    if (vHead.HostBranchId == app.HostBranchId && vHead.CostCenterId == app.CostCenterId)
                                    {
                                        //if the same supplier, do not cancel
                                        if (vHead.ProviderId == app.ProviderId)
                                            app.DocumentId = vHead.DocumentId;

                                        //if different supplier, cancel existing AP voucher
                                        else
                                        {
                                            //  Enterprise.Controls.Globals.DefaultDatabaseConnectionProvider.ExplicitBeginTransaction();
                                            //  Enterprise.Controls.Globals.ExplicitTransactionIsInProgress = true;
                                            var xxfrm = new McREAD.Utilities.xtraForm();

                                            xxfrm.ShowWaitForm();
                                            xxfrm.SetWaitFormCaption("Cancelling " + vHead.VoucherNumber + "...");
                                            xxfrm.SetWaitFormDescription("Cancelling " + Convert.ToString(vHead.VoucherNumber) + " entry...");

                                            //VoucherHead.DisApprove(this.Tag as Personnel);
                                            DocumentInfoView voucherDocInfo = DocumentInfoView.GetByDocumentId(vHead.DocumentId, session);
                                            vHead.Particulars = "*** CANCELLED: Reason: supplier was changed to " + this.SourceEntityName + "..." + vHead.Particulars;
                                            vHead.CancelEntry(Enterprise.Controls.Globals.LoggedPersonnel);
                                            Globals.UpdateSubsidiaryLedgers(vHead.VoucherId);


                                            //UpdateSubsidiaryLedgers(vHead.VoucherId, Enterprise.Controls.Globals.LoggedPersonnel);
                                            // CancelSpecialSubsidiary(vHead);
                                            //vHead.Save();

                                            TransactionLog transLog = new TransactionLog();
                                            transLog.GetTransactionLogId(Convert.ToInt32(Enterprise.Controls.Globals.LoggedPersonnel.PersonnelId), DateTime.Now, Convert.ToString(Convert.ToString(vHead.VoucherNumber)) + "  " + Convert.ToString(vHead.Name), "Cancelled " + voucherDocInfo.DocNo, hostBranch: Enterprise.Controls.Globals.DefaultBranch, MACAddress: Enterprise.Controls.Globals.System_MAC_Address, documentId: vHead.DocumentId);

                                            //check if voucher cancelled is prepayment
                                            var po = PurchaseOrder.GetByPrepaymentCheckVoucherDocumentId(vHead.DocumentId, session);

                                            if (po != null)
                                            {
                                                DocumentInfoView poDocInfo = DocumentInfoView.GetByDocumentId(po.DocumentId, session);
                                                po.PrepaymentAmount = 0;
                                                po.CheckVoucherDocumentId = null;
                                                po.UpdateCheckVoucherDocumentIds(voucherDocInfo.DocumentId, isRemove: true);
                                                po.Save();
                                                transLog.GetTransactionLogId(Convert.ToInt32(Enterprise.Controls.Globals.LoggedPersonnel.PersonnelId), DateTime.Now, "Remove prepayment CV from " + Convert.ToString(poDocInfo.DocNo) + "  Re:" + Convert.ToString(voucherDocInfo.DocNo), "Cancelled " + voucherDocInfo.DocNo, hostBranch: Enterprise.Controls.Globals.DefaultBranch, MACAddress: Enterprise.Controls.Globals.System_MAC_Address, documentId: po.DocumentId);
                                            }
                                            // retval = true;
                                            //   Enterprise.Controls.Globals.DefaultDatabaseConnectionProvider.ExplicitCommitTransaction();
                                            //   Enterprise.Controls.Globals.ExplicitTransactionIsInProgress = false;

                                            xxfrm.CloseWaitForm();
                                            //  MessageBox.Show("Cancel Operation Completed Succesfully.");
                                            xxfrm.Dispose();
                                            xxfrm = null;
                                            app.DocumentId = null;
                                            app.IsDoNotCheckForDuplicates = true;
                                        }

                                    }
                                    else
                                    {
                                        if (vHead.Particulars.Contains(apDetails))
                                        {
                                            var xxfrm = new McREAD.Utilities.xtraForm();

                                            xxfrm.ShowWaitForm();
                                            xxfrm.SetWaitFormCaption("Cancelling " + vHead.VoucherNumber + "...");
                                            xxfrm.SetWaitFormDescription("Cancelling " + Convert.ToString(vHead.VoucherNumber) + " entry...");

                                            //VoucherHead.DisApprove(this.Tag as Personnel);
                                            DocumentInfoView voucherDocInfo = DocumentInfoView.GetByDocumentId(vHead.DocumentId, session);
                                            vHead.Particulars = "*** CANCELLED: Reason: wrong host branch or cost center " + this.SourceEntityName + "..." + vHead.Particulars;
                                            vHead.CancelEntry(Enterprise.Controls.Globals.LoggedPersonnel);
                                            Globals.UpdateSubsidiaryLedgers(vHead.VoucherId);

                                        }

                                    }
                            }
                        }
                    }

                }
            }

            if (apRemarks != string.Empty)
                app.AP_Remarks = apRemarks;

            if (vAT_InputRemarks != string.Empty)
                app.VAT_InputRemarks = vAT_InputRemarks;

            // app.ProviderId = this.ProviderId;

            if (this.ProviderId != null)
                app.ProviderId = this.ProviderId == 0 ? null : this.ProviderId;
            if (this.CustomerId != null)
                app.CustomerId = this.CustomerId;
            if (this.ContactId != null)
                app.ContactId = this.ContactId;
            if (this.PersonnelId != null)
                app.PersonnelId = this.PersonnelId;
            if (this.MemberId != null)
                app.MemberId = this.MemberId;
            if (this.Branch != null)
                app.BranchId = this.BranchId;
            if (this.DepartmentId != null)
                app.DepartmentId = this.DepartmentId;
            if (this.DivisionId != null)
                app.DivisionId = this.DivisionId;
            if (this.SectionId != null)
                app.SectionId = this.SectionId;
            if (this.SubsidiaryAccountId > 0)
                app.SubsidiaryAccountId = this.SubsidiaryAccountId;

            app.VATInputAccountId = (int)accSetup.VAT_InputId;
            if (VATInputAmount > 0)
            {
                app.VATInputAmount = VATInputAmount;
            }

            app.DiscountAccountId = (int)accSetup.PurchaseDiscountsId;
            if (DiscountAmount > 0)
            {
                app.Discount = DiscountAmount;
            }

            app.FreightInAccountId = (int)accSetup.FreightHandlingChargesId;
            app.FreightInHandlingPayableAccountId = (int)accSetup.FreightHandlingPayableId;
            if (freightInAmount > 0)
            {
                app.FreightInAmount = freightInAmount;
            }

            //if (this.POHeader != null)
            //{
            //    if (this.POHeader.CheckVoucherDocumentId != null)
            //    {
            //        app.PrePaymentVoucherId = prePaymentVoucher.VoucherId;
            //        app.PrePaymentAmount = this.POHeader.PrepaymentAmount;
            //        app.PrepaymentAccountId = accSetup.AdvancesToSupplierId;
            //    }
            //}
            //app.Provider = this.xctlSupplierHeader1.provider;

            app.IsBeginningBalance = false;

            //if (this.ReferenceDoc != null)
            //{
            //    app.ReferenceDoc = Convert.ToString(this.ReferenceDoc).Trim();
            //    app.ReferenceDoc += " / " +rrDocLog.DocNo;
            //}
            //else

            app.ReferenceDoc = rrDocLog.DocNo; // + ( poDocLog!=null ? ", " + poDocLog.DocNo: string.Empty);

            //if (poReferenceNumbers != null)
            //    app.ReferenceDoc += ", " + poReferenceNumbers;

            if (poDocLog != null)
            {
                app.ReferenceDoc2 = poDocLog.DocNo;
            }

            string sourceEntity = string.Empty;
            //  if (poReferenceNumbers != string.Empty)
            if (DRdocInfo != null)
                sourceEntity = $"{DRdocInfo.BranchCode} as per {DRdocInfo.DocNo}";

            if (!string.IsNullOrEmpty(app.AP_Remarks))
                app.Particulars = $"{app.AP_Remarks}, Stock Receipt  from {sourceEntity} {poReferenceNumbers} , {app.ReferenceDoc}";
            else
                app.Particulars = $"Stock Receipt from {sourceEntity} {poReferenceNumbers} , {app.ReferenceDoc}";
            //  else
            //     app.Particulars = "Stock Receipt " + app.ReferenceDoc + (poDocLog != null ? ", " + poDocLog.DocNo : string.Empty);

            app.Particulars += (apDetails != null ? ", Details: " + apDetails : string.Empty);

            app.TotalAmount = Convert.ToDouble(netCost) + Convert.ToDouble(app.VATInputAmount);
            app.DueDate = this.DueDate;
            app.TransactionDate = stockReceipt.TransactionDate;
            app.SessionUser = Enterprise.Controls.Globals.LoggedPersonnel;
            app.RRTransactionId = this.TransactionId;

            if (liquidationTransactionAccount != null)
                app.LiquidationAccountDetails = liquidationTransactionAccount;

            //  app.APTradeConfig = app.APTradeConfig.GetByDebitAccountId(Convert.ToInt32(app.APAccountId));

            Enterprise.Controls.xctlAPEntry apt = new Enterprise.Controls.xctlAPEntry();

            int? liquidationVoucherId = null;

            VoucherHeader apvHeader = apt.SaveAPTradeEntry(liquidationVoucherId: out liquidationVoucherId, app: app);

            if (app.LiquidationAccountDetails != null)
                app.LiquidationAccountDetails.LiquidationVoucherId = liquidationVoucherId;

            apt = null;
            app = null;

            //iSave.Enabled = false;
            if (apvHeader != null)
            {
                stockReceipt.AP_VoucherId = null;
                stockReceipt.UpdateAP_VoucherIds(apvHeader.VoucherId);

                AP_VoucherId = apvHeader.VoucherId;

                // stockReceipt.Save();
                // stockReceipt.Reload();
            }
            return true;
        }

        public bool UpdateAccountsPayable(int? apVoucherId, StockReceipt stockReceipt, DocumentInfoView rrDocLog, DocumentInfoView poLog, decimal netCost, decimal VATInputAmount, decimal DiscountAmount, int hostBranchId, string poReferenceNumbers = null, string apRemarks = null, string vAT_InputRemarks = null)
        {
            //AP_VoucherId = null;
            CompanyAccountingSetup accSetup = CompanyAccountingSetup.GetByBranchId(hostBranchId);

            Enterprise.Controls.APParameter app = new Enterprise.Controls.APParameter();
            app.HostBranchId = hostBranchId;
            app.APAccountId = accSetup.PurchasesTradeId;

            if (apVoucherId != null)
                app.DocumentId = VoucherHeader.GetByVoucherId(Convert.ToInt32(apVoucherId)).DocumentId;


            if (apRemarks != string.Empty)
                app.AP_Remarks = apRemarks;

            if (vAT_InputRemarks != string.Empty)
                app.VAT_InputRemarks = vAT_InputRemarks;

            // app.ProviderId = this.ProviderId;
            if (this.ProviderId != null)
                app.ProviderId = this.ProviderId == 0 ? null : this.ProviderId;
            if (this.CustomerId != null)
                app.CustomerId = this.CustomerId;
            if (this.ContactId != null)
                app.ContactId = this.ContactId;
            if (this.PersonnelId != null)
                app.PersonnelId = this.PersonnelId;
            if (this.MemberId != null)
                app.MemberId = this.MemberId;
            if (this.Branch != null)
                app.BranchId = this.BranchId;

            if (VATInputAmount > 0)
            {
                app.VATInputAmount = VATInputAmount;
                app.VATInputAccountId = (int)accSetup.VAT_InputId;
            }

            if (DiscountAmount > 0)
            {
                app.Discount = DiscountAmount;
                app.DiscountAccountId = (int)accSetup.PurchaseDiscountsId;
            }

            //if (this.POHeader != null)
            //{
            //    if (this.POHeader.CheckVoucherDocumentId != null)
            //    {
            //        app.PrePaymentVoucherId = prePaymentVoucher.VoucherId;
            //        app.PrePaymentAmount = this.POHeader.PrepaymentAmount;
            //        app.PrepaymentAccountId = accSetup.AdvancesToSupplierId;
            //    }
            //}
            //app.Provider = this.xctlSupplierHeader1.provider;
            app.IsBeginningBalance = false;

            //if (this.ReferenceDoc != null)
            //{
            //    app.ReferenceDoc = Convert.ToString(this.ReferenceDoc).Trim();
            //    app.ReferenceDoc += " / " +rrDocLog.DocNo;
            //}
            //else
            app.ReferenceDoc = rrDocLog.DocNo;

            app.ReferenceDoc += "-" + this.Provider.ProviderName + this.ReferenceDoc != null ? (" " + this.ReferenceDoc) : (" " + poReferenceNumbers);

            if (poLog != null)
            {
                app.ReferenceDoc2 = poLog.DocNo;
            }

            if (poReferenceNumbers != string.Empty)
                app.Particulars = "Stock Receipt " + poReferenceNumbers + ", " + (app.ReferenceDoc);
            else
                app.Particulars = "Stock Receipt" + (poLog != null ? " PO: " + poLog.DocNo : string.Empty) + ", " + (app.ReferenceDoc);

            app.TotalAmount = Convert.ToDouble(netCost) - Convert.ToDouble(app.VATInputAmount);
            app.DueDate = this.DueDate;
            app.TransactionDate = stockReceipt.TransactionDate;
            app.SessionUser = Enterprise.Controls.Globals.LoggedPersonnel;
            app.APConfig = AccountsPayableConfig.GetByDebitAccountId(Convert.ToInt32(app.APAccountId), session: session);
            app.RRTransactionId = this.TransactionId;
            //  app.APTradeConfig = app.APTradeConfig.GetByDebitAccountId(Convert.ToInt32(app.APAccountId));

            Enterprise.Controls.xctlAPEntry apt = new Enterprise.Controls.xctlAPEntry();
            int? liquidationVoucherId = null;
            VoucherHeader apvHeader = apt.SaveAPTradeEntry(liquidationVoucherId: out liquidationVoucherId, app: app, IsEdit: app.DocumentId == null ? false : true);
            apt = null;
            app = null;
            //iSave.Enabled = false;
            if (apvHeader != null)
            {
                // stockReceipt.AP_VoucherId = apvHeader.VoucherId;
                stockReceipt.UpdateAP_VoucherIds(apvHeader.VoucherId);
                apVoucherId = apvHeader.VoucherId;
                // stockReceipt.Save();
                // stockReceipt.Reload();
            }
            
            return true;
        }

        private void xctlRRHeader_Load(object sender, EventArgs e)
        {
            if (!Enterprise.Controls.Globals.IsInDesignMode())
            {
                this.layoutControl.SetLayoutControlDefaultOptions();
                this.checkEditByPassCashRegister.Checked = true;
                this.lookUpEditProvider.Properties.DataSource = Enterprise.Controls.Globals.ProviderLookUp;
            }
        }

        private void xctlEntityType1_OnClientSelectedEvent(object sender, EventArgs e)
        {
            this.Member = null;
            this.Branch = null;
            this.Personnel = null;
            this.Contact = null;
            this.Provider = null;
            this.SubsidiaryAccount = null;
            this.CustomerId = null;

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
                    //            ARTradeList = AccountsReceivableTrade.GetAccountsReceivableTradeByCustomerIdAndAccountId(Customer.CustomerId, Convert.ToInt32(item.DebitAccountId));
                    //            arConfig = item;
                    //            lookUpEditARAccountId.Enabled = false;
                    //        }

                    //    }
                    // this.VoucherHeaderName = lok.Text;

                    //if (this.VoucherHeaderName == "")
                    //{
                    //    //Customer custo = new Customer();
                    //    //custo = custo.Load(Convert.ToInt32(this.CustomerId));
                    //    this.VoucherHeaderName = Customer.CustomerName;
                    //    //             
                    //}
                    //else
                    //{
                    //    if (this.VoucherHeaderName.ToString().ToLower().Contains("walk-in"))
                    //    {
                    //        this.layoutControlItemName.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Always;
                    //    }
                    //}
                    //// else

                }

                foreach (RadioGroupItem item in this.radiopGroupRcptMode.Properties.Items)
                {
                    if (Convert.ToInt32(item.Value) == Convert.ToInt32(Enterprise.Controls.StockInventoryMovementMode.SalesReturn))
                    //Convert.ToInt32(item.Value) == Convert.ToInt32(Enterprise.Controls.StockInventoryMovementMode.CashPurchase))
                    {
                        item.Enabled = true;
                    }
                    else
                        item.Enabled = false;
                }

                RaiseOnClientSelectedEvent();


            }


        }

        private void xctlEntityType1_OnEntityTypeChangedEvent(object sender, EventArgs e)
        {

        }

        private void layoutControlItemRcptMode_DoubleClick_1(object sender, EventArgs e)
        {
            RadioGroup radioGroup = (RadioGroup)this.radiopGroupRcptMode;
            if (radioGroup.Properties.ItemsLayout == RadioGroupItemsLayout.Column || radioGroup.Properties.ItemsLayout == RadioGroupItemsLayout.Default)
            {
                radioGroup.Properties.ItemsLayout = RadioGroupItemsLayout.Flow;
            }
            else
                radioGroup.Properties.ItemsLayout = RadioGroupItemsLayout.Column;
        }

        private void layoutControlItemPONo_DoubleClick(object sender, EventArgs e)
        {
            ((LayoutControlItem)sender).Enabled = !((LayoutControlItem)sender).Enabled;
        }

        public void SetDocumentId(int documentId=0)
        {
            this.lookUpEditRRNo.EditValue = this.DocumentId;
        }


        public new void RestoreLayout(string rootLayoutControlName, bool IsRestoreFromCommon = false)
        {
            
            //FormHelper.RestoreChildControlSettings(this);
            RegistryTools.LoadChildSettings(Application.CompanyName + "\\" + Application.ProductName + "\\" + this.Name, this);
            //this.layoutControl1.ParentFormName = rootLayoutControlName;
            this.layoutControl.RestoreLayout(rootLayoutControlName + "_" + this.Name.ToString(), settingsFolder: Enterprise.Controls.Globals.SettingsFolder, IsRestoreFromCommon: IsRestoreFromCommon);
           // this.layoutControlItemReferenceDoc.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Never;
            this.xctlEntityType1.RestoreLayout(rootLayoutControlName, IsRestoreFromCommon: IsRestoreFromCommon);
        }

        public new void SaveLayout(string rootLayoutControlName, bool IsSaveToCommon)
        {
            //FormHelper.SaveChildControlSettings(this);
            RegistryTools.SaveChildSettings(Application.CompanyName + "\\" + Application.ProductName + "\\" + this.Name, this);
            this.xctlEntityType1.SaveLayout(rootLayoutControlName, IsSaveToCommon: IsSaveToCommon);
            // this.layoutControl1.ParentFormName = rootLayoutControlName;
        }

        /*
        public List<Enterprise.Controls.Liquidation.LiquidationRecord> ProcessNewReceivingReport0(List<StockReceivingCostingInfo> rrLineItems)
        {
            Session session = null;

            try
            {
                session = new Session();

                // Get accounting setup
                var accSetup = Enterprise.Controls.Globals.CompanyAccountSetup; //.CompanyAccountingSetup.GetByBranchId((int)stockReceipt.BranchId);

                // Get RR line items using helper
                //var rrLineItems = StockReceiptHelper.GetRRLineItems(
                //    stockReceipt.StockReceiptId,
                //    session);

                // Create liquidation service
                var liquidationService = new PrepaymentLiquidationService0(session, accSetup);

                // Process liquidations
                var liquidationRecords = liquidationService.ProcessLiquidations(rrLineItems);

                // Validate
                List<string> errors;
                if (!PrepaymentValidationHelper.ValidatePrepaymentAvailability(liquidationRecords, out errors) ||
                    !PrepaymentValidationHelper.ValidateNoDuplicateLiquidations(liquidationRecords, out errors))
                {
                    // Handle validation errors
                    throw new Exception(string.Join(Environment.NewLine, errors));
                }

                return liquidationRecords;
            }
            finally
            {
                if (session != null)
                {
                    session.Dispose();
                }
            }
        }
        */
        public List<Enterprise.Controls.Liquidation.LiquidationRecord> ProcessNewReceivingReport(List<StockReceivingCostingInfo> rrLineItems)
        {
            Session session = null;

            try
            {
                session = new Session();

                

                // Get accounting setup
                var accSetup = Enterprise.Controls.Globals.CompanyAccountSetup; //.CompanyAccountingSetup.GetByBranchId((int)stockReceipt.BranchId);

                // Get RR line items using helper
                //var rrLineItems = StockReceiptHelper.GetRRLineItems(
                //    stockReceipt.StockReceiptId,
                //    session);

                // Create liquidation service
                var liquidationService = new Liquidation.PrepaymentLiquidationService0(session, accSetup);

                List<Enterprise.Controls.Liquidation.PrepaymentState> prepayments = new List<Liquidation.PrepaymentState>();
                List<Liquidation.LiquidationState> liquidations = new List<Liquidation.LiquidationState>();
                List<Liquidation.LiquidationRecord> liquidationRecords = new List<Liquidation.LiquidationRecord>();
                VoucherHeader prePaymentVoucher = null;
                CheckRegister prePaymentChk = null;

                // Process liquidations
                //var liquidationRecords = liquidationService.ProcessLiquidations(rrLineItems);

                foreach (var rrLine in rrLineItems)
                {
                    if (rrLine.StockWithPOItems != null && rrLine.StockWithPOItems.Count > 0)
                        foreach (StockReceivingCostingInfo rrItem in rrLine.StockWithPOItems)
                        {
                            prepayments = new List<Liquidation.PrepaymentState>();
                            decimal totalAdvance = liquidationService.GetAdvanceRecognizedAmount(poItem: rrItem, ref prepayments, isEdit: true);
                            decimal alreadyLiquidated = liquidationService.GetTotalLiquidatedAmount(ppHeader: prePaymentVoucher, out liquidations);

                            // liquidationRecords = liquidationService.ProcessLiquidations(rrLine: rrItem, prepaymentsInPriorityOrder: ref prepayments, liquidationRecords: liquidationRecords, isWithPO: false);
                            liquidationRecords = liquidationService.LiquidateRRLine(rrLine: rrItem, prepaymentsInPriorityOrder: ref prepayments, liquidationRecords: liquidationRecords, isWithPO: false);


                        }

                    if (rrLine.StockWithoutPOItems != null && rrLine.StockWithoutPOItems.Count > 0)
                        foreach (StockReceivingCostingInfo rrItem in rrLine.StockWithoutPOItems)
                        {
                            decimal totalAdvance = liquidationService.GetAdvanceRecognizedAmount(poItem: rrItem, ref prepayments);
                            decimal alreadyLiquidated = liquidationService.GetTotalLiquidatedAmount(ppHeader: prePaymentVoucher, out liquidations);

                            liquidationRecords = liquidationService.LiquidateRRLine(rrLine: rrItem, prepaymentsInPriorityOrder: ref prepayments, liquidationRecords: liquidationRecords, isWithPO: false);

                        }

                }

                #region "processing result"



                var liquidatedRecords = liquidationRecords;
                //.Where(l => l.NetAmount + l.VatAmount > 0)
                //.ToList();



                var templates = new XPCollection<VoucherTemplate>(session: session);

                var templateDetails = new XPCollection<VoucherTemplateDetail>(session: session);

                var existingDetails = new List<cVoucherDetail>();

                var liqServ = new LiquidationVoucherDetailService();

                List<IVoucherContext> voucherContexts = new List<IVoucherContext>();

                var liqGroupByPR = liquidatedRecords.GroupBy(x => x.RRLineInfo.PurchaseRequestBranchId);

                List<VoucherLiquidationRecord> voucherLiquidationRecords = new List<VoucherLiquidationRecord>();

              
                // Group by MotherVoucherId and create VoucherLiquidationRecord instances
                voucherLiquidationRecords = liquidatedRecords
                   .GroupBy(l => new { l.RRLineInfo.PurchaseRequestBranchId, l.MotherVoucherId })
                   .Select(g => new VoucherLiquidationRecord
                   {
                       //Store the grouped liquidation records
                       LiquidationRecords = g.ToList(),

                       // You can calculate properties from the grouped records
                       ItemDescription = string.Join(", ", g.Select(x => x.RRLineInfo.ItemDescription)),
                       // Calculate totals from all records in this group
                       TotalCost = g.Sum(x => x.NetAmount + x.VatAmount),
                       TotalCostTaxExcluded = g.Sum(x => x.NetAmount),
                       TotalCostTaxIncluded = g.Sum(x => x.NetAmount + x.VatAmount),
                       VAT_InputAmount = g.Sum(x => x.VatAmount),
                       Discount = g.Sum(x => x.DiscountAmount),
                       // Merge StockReceiptDetailIds from all items in the group
                       StockReceiptDetailIds = string.Join(", ",
                         g.Select(x => x.RRLineInfo.StockReceiptDetailId)
),                 })
                   .ToList();





                foreach (VoucherLiquidationRecord voucherLiqRecord in voucherLiquidationRecords)
                {
                    IVoucherContext voucherContext = Enterprise.Controls.Liquidation.LiquidationVoucherContextFactory.Create(voucherLiqRecord);
                    voucherContexts.Add(voucherContext);
                }

                var cVoucherList = liqServ.BuildVouchers(
                voucherContexts,
                templates,
                templateDetails);

                var totalLiquidationAmount = voucherLiquidationRecords.Sum(v => v.TotalCostTaxIncluded);

                var totalItemCost = liquidationRecords.Sum(v => v.NetAmount + v.VatAmount);

                if (totalLiquidationAmount != totalItemCost)
                {
                    throw new Exception($"Total liquidation amount {totalLiquidationAmount} does not match total item cost {totalItemCost}");
                }

                liqServ.PostVoucher(cVoucherList, session: session);

                #endregion  "processing result"



                return liquidationRecords;
            }
            finally
            {
                if (session != null)
                {
                    session.Dispose();
                }
            }
        }
        


    }
}