using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using DevExpress.Utils.Menu;
using System.Text;
using System.Windows.Forms;
using DevExpress.XtraEditors;
using Enterprise.Types.GeneratedTypes.XPO;
using Enterprise.Types.Generated.XPO.Coop;
using McREAD.Utilities;
using DevExpress.XtraGrid.Views.Grid;
using DevExpress.Xpo;
using DevExpress.Xpo.DB;
using Enterprise.Controls.Helpers;
using Enterprise.Types.Generated.XPO.Database;
using DevExpress.XtraEditors.Controls;
using DevExpress.XtraRichEdit.Model;
using DevExpress.Utils.MVVM;
using Enterprise.Controls.DerivedClasses;
//using xdb=Enterprise.DB;
using xp = Enterprise.Types.GeneratedTypes.XPO;
//using DevExpress.Web.Internal;

namespace Enterprise.Controls
{
    public partial class xctlCustomerHeader : Enterprise.Controls.DerivedClasses.McControl
    {

        #region "Properties"
        //used by CostCenter
        public string SelectedHostBranchIds
        {
            get;
            set;
        }
        public bool IsSalesTransaction
        {
            get;
            set;
        }
        #region "event definition"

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
                OnTransactionDateChangedEvent(this, arg);
        }

        // Declare the delegate (if using non-generic pattern).
        public delegate void OnCashPurchaseTypeChangedEventHandler(object sender, EventArgs e);

        // Declare the event.
        public event OnCashPurchaseTypeChangedEventHandler OnCashPurchaseTypeChangedEvent;

        // Wrap the event in a protected virtual method
        // to enable derived classes to raise the event.
        protected virtual void RaiseOnCashPurchaseTypeChangedEvent()
        {
            // Raise the event by using the () operator.
            if (OnCashPurchaseTypeChangedEvent != null)
                OnCashPurchaseTypeChangedEvent(this, arg);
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

        public delegate void OnJobOrderSelectedEventHandler(object sender, CustomerHeaderEventArgs e);

        // Declare the event.
        public event OnJobOrderSelectedEventHandler OnJobOrderSelectedEvent;

        // Wrap the event in a protected virtual method
        // to enable derived classes to raise the event.
        protected virtual void RaiseOnJobOrderSelectedEvent()
        {
            // Raise the event by using the () operator.
            if (OnJobOrderSelectedEvent != null)
                OnJobOrderSelectedEvent(this, arg);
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


        public delegate void OnSalesHeaderSelectedEventHandler(object sender, EventArgs e);

        // Declare the event.
        public event OnSalesHeaderSelectedEventHandler OnSalesHeaderSelectedEvent;

        // Wrap the event in a protected virtual method
        // to enable derived classes to raise the event.
        protected virtual void RaiseOnSalesHeaderSelectedEvent()
        {
            // Raise the event by using the () operator.
            if (OnSalesHeaderSelectedEvent != null)
                OnSalesHeaderSelectedEvent(this, arg);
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



        public delegate void OnSalesOrderSelectedEventHandler(object sender, EventArgs e);

        // Declare the event.
        public event OnSalesOrderSelectedEventHandler OnSalesOrderSelectedEvent;

        // Wrap the event in a protected virtual method
        // to enable derived classes to raise the event.
        protected virtual void RaiseOnSalesOrderSelectedEvent()
        {
            // Raise the event by using the () operator.
            if (OnSalesOrderSelectedEvent != null)
                OnSalesOrderSelectedEvent(this, arg);
        }

        public delegate void OnDeliveryReceiptSelectedEventHandler(object sender, EventArgs e);

        // Declare the event.
        public event OnDeliveryReceiptSelectedEventHandler OnDeliveryReceiptSelectedEvent;

        // Wrap the event in a protected virtual method
        // to enable derived classes to raise the event.
        protected virtual void RaiseOnDeliveryReceiptSelectedEvent()
        {
            // Raise the event by using the () operator.
            if (OnDeliveryReceiptSelectedEvent != null)
                OnDeliveryReceiptSelectedEvent(this, arg);
        }

        public delegate void OnGiveDiscountEventHandler(object sender, EventArgs e);

        // Declare the event.
        public event OnGiveDiscountEventHandler OnGiveDiscountEvent;

        // Wrap the event in a protected virtual method
        // to enable derived classes to raise the event.
        protected virtual void RaiseOnGiveDiscountEvent()
        {
            // Raise the event by using the () operator.
            if (OnGiveDiscountEvent != null)
                OnGiveDiscountEvent(this, arg);
        }

        #endregion

        Session session = null;

        DocumentType docType = new DocumentType();

        string remarks;
        string customerReferenceDoc;
        Customer customer;
        Personnel loggedPersonnel;
        Contact contact;
        Personnel personnel;
        Branch branch;
        Member member;
        Provider provider;
        private CustomerHeaderEventArgs arg = null;

        private string forcedDocNo = null;

        public bool IsGiveDiscount
        {
            get;
            set;
        }
        public bool IsSalesOrder
        {
            get;
            set;
        }

        public Boolean IsCashPurchaseWithReceipt
        {
            get;
            set;
        }

        public int ExistingDocumentId
        {
            get;
            set;
        }
        public DocumentLog SourceDocInfo
        {
            get;
            set;
        }

        public bool IsWithSalesInvoice
        {
            get;
            set;
        }

        private SalesHeader _SalesHeader = null;
        public SalesOrder salesOrder
        {
            get;
            set;
        }

        public Delivery DeliveryReceipt
        {
            get;
            set;
        }

        private ContactInfo buyerAddress;

        private DateTime _DueDate;
        public DateTime DueDate
        {
            get { return _DueDate; }
            set { _DueDate = value; }
        }

        public DateTime TransactionDate
        {
            get;
            set;
        }

        public SalesHeader salesHeader
        {
            get { return _SalesHeader; }
            set
            {
                _SalesHeader = value;
            }
        }


        public JobOrder jobOrder
        {
            get;
            set;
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

        public bool IsCashSalesOnly
        {
            get;
            set;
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


        public Personnel LoggedPersonnel
        {
            get { return loggedPersonnel; }
            set
            {
                loggedPersonnel = value;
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
        Client client;
        public Client Client
        {
            get { return client; }
            set
            {
                client = value;
            }
        }

        public int? ClientId
        {
            get;
            set;
        }

        public int? ContactId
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
        public int? SubsidiaryAccountId
        {
            get;
            set;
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


        public string CustomerReferenceDoc
        {
            get { return customerReferenceDoc; }
            set
            {
                customerReferenceDoc = value;
            }
        }


        public string Remarks
        {
            get { return remarks; }
            set
            {
                remarks = value;
            }
        }

        public SubsidiaryAccount Subsidiary { get; private set; }
        public int? PersonnelId { get; set; }
        public int? MemberId { get; set; }
        public int? BranchId { get; set; }
        public int? ProviderId { get; set; }

        #endregion "Properties"

        #region "Events"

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

        #endregion

        #region "Methods/Functions"
        public xctlCustomerHeader()
        {
            InitializeComponent();
            if (!Enterprise.Controls.Globals.IsInDesignMode())
            {
                if (Globals.DataSessions.SessionCloud != null)
                    session = Globals.DataSessions.SessionCloud;
                else
                    session = new Session();

                // this.lookUpEditSalesman.Properties.ValueMember = "SellerId";
                this.salesHeader = null;
                this.salesOrder = null;
                this.lookUpEditPreparedBy.Properties.DataSource = Enterprise.Controls.Globals.PersonnelLookUp;
                this.lookUpEditPreparedBy.EditValue = Enterprise.Controls.Globals.LoggedPersonnel.PersonnelId;
                this.layoutControl.SetLayoutControlDefaultOptions();
                this.xctEntityType1.SetControlBackColor((this.BackColor));
                this.checkEditSalesIsCredit.Checked = true;
                this.checkEditSalesIsCredit.CheckState = CheckState.Checked;
            }
        }


        public void LoadSalesPersons()
        {
            if (!this.IsInDesignMode())
            {
                string strSQL = "SELECT " +
  McREAD.Utilities.MoreFunctions.GetFields(this.xpDataViewSalesPersons) + " FROM SalesPersonsView ";
                SelectedData salesPersons = session.ExecuteQuery(strSQL);
                this.xpDataViewSalesPersons.LoadData(salesPersons);
            }
        }

        public void LoadSalesOrders()
        {
            if (!this.IsInDesignMode())
            {
                string strSQL = "SELECT " + McREAD.Utilities.MoreFunctions.GetFields(this.xpDataViewSalesOrderHeaderView) + " FROM SalesOrderHeaderView WHERE HostBranchId=" + Enterprise.Controls.Globals.DefaultBranch.BranchId + " AND IsServed=0";
                SelectedData salesOrders = session.ExecuteQuery(strSQL);
                this.xpDataViewSalesOrderHeaderView.LoadData(salesOrders);
            }
        }

        public void LoadCostCenter()
        {
            if (!this.IsInDesignMode())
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

        }

        public void LoadPRHeaders()
        {
            if (!this.IsInDesignMode())
            {
                this.xpDataViewPRHeader.LoadData();
            }

        }


        public void LoadJobOrders()
        {

            if (!this.IsInDesignMode()) {

                xpDataViewJobOrder.WhereClause = " HostBranchId=" + Enterprise.Controls.Globals.DefaultBranch.BranchId;
                xpDataViewJobOrder.LoadData();
            }
        }

        public void LoadDeliveryReceipts(bool IsGetByEntity = false, int? customerId =null, int? contactId = null, int? personnelId = null, int? providerId = null, int? branchId = null, int? subsidiaryAccountId = null, int? memberId = null, int? clientId = null)
        {
            if (!this.IsInDesignMode())
            {
                string strWhere = "";
                if (customer != null)
                {
                    strWhere = $" AND CustomerId={customerId}";
                }
                if (contact != null)
                {
                    strWhere = $" AND ContactId={contactId}";
                }
                if (Personnel != null)
                {
                    strWhere = $" AND PersonnelId={personnelId}";

                }
                if (Member != null)
                {
                    strWhere = $" AND MemberId={memberId}";

                }

                if (Client != null)
                {
                    strWhere = $" AND ClientId={clientId}";
                }

                if (Branch != null)
                {
                    strWhere = $" AND BranchId={branchId}";
                }
                if (Provider != null)
                {
                    strWhere = $" AND ProviderId={providerId}";

                }

                if (SubsidiaryAccount != null)
                {
                    strWhere = $" AND SubsidiaryAccountId={SubsidiaryAccountId}";

                }


                if (!IsGetByEntity)
                    strWhere = "";

                string strSQL = "SELECT distinct " + McREAD.Utilities.MoreFunctions.GetFields(this.xpDataViewDRHeader, "DRHeaderView.") + " FROM DRHeaderView  inner join DeliveryDetail on DeliveryDetail.DeliveryId=DRHeaderView.DeliveryId left join SalesDetail on SalesDetail.DeliveryDetailId=DeliveryDetail.DeliveryDetailId \r\n    WHERE SalesDetail.DeliveryDetailId is null AND DRHeaderView.HostBranchId=" + Enterprise.Controls.Globals.DefaultBranch.BranchId + " AND DRHeaderView.BranchId Is Null AND DRHeaderView.IssuanceTypeId IN (" + Convert.ToInt32(Enterprise.Controls.StockInventoryMovementMode.CreditPurchase).ToString() + ", " + Convert.ToInt32(Enterprise.Controls.StockInventoryMovementMode.CashPurchase).ToString() + ")" + strWhere;
                SelectedData DeliveryReceipts = session.ExecuteQuery(strSQL);
                this.xpDataViewDRHeader.LoadData(DeliveryReceipts);
            }
        }

        //private void lookUpEdit1_EditValueChanged(object sender, EventArgs e)
        //{
        //    LookUpEdit lok = sender as LookUpEdit;
        //    if (lok.EditValue != null)
        //    {
        //        this.customer = null;
        //        this.customer = new Customer();

        //        this.CustomerId = Convert.ToInt32(lok.EditValue);

        //        this.customer.Load(Convert.ToInt32(lok.EditValue));
        //        buyerAddress = new ContactInfo();
        //        buyerAddress.Load(Convert.ToInt32(customer.CustomerContactInfoId));
        //        this.textEditAddress.Text = buyerAddress.Address1 + buyerAddress.Address2;
        //        //customer = null;
        //    }
        //}

        public SalesHeader SaveSalesHeader(Session session = null)
        {
            if (session == null)
                session = new Session();

            DocumentLog docLog = new DocumentLog(session);
            SalesHeader salesHeader = new SalesHeader(session);
            TransactionLog transLog = new TransactionLog(session);
            // Customer customer = new Customer();
            // Personnel personnel1 = new Personnel();
            //Personnel = personnel1.Load(Convert.ToInt32(this.lookUpEditPersonnel.EditValue));
            //Customer customer = null;
            //if (this.lookUpEditCustomer.EditValue != null)
            //    customer = Customer.GetByCustomerId(Convert.ToInt32(this.lookUpEditCustomer.EditValue));
            //this.customer = customer;
            //this.Personnel = personnel1;
            string buyerName = "";
            if (customer == null)
                buyerName = "Walk_In";
            else
            {
                if (this.textEditBuyerName.EditValue != null)
                    buyerName = this.textEditBuyerName.EditValue.ToString();
                else
                {
                    if (this.xctEntityType1.VoucherHeaderName != null)
                        buyerName = this.xctEntityType1.VoucherHeaderName;
                }
            }

            transLog.GetTransactionLogId(Convert.ToInt32(Globals.LoggedPersonnel.PersonnelId), Convert.ToDateTime(this.dateEditTransactionDate.EditValue), Convert.ToString(buyerName) + " Amount: " + Convert.ToString(this.TotalPrice), "Sales-Entry", hostBranch: Globals.DefaultBranch, MACAddress: Enterprise.Controls.Globals.System_MAC_Address);

            this.TransactionId = transLog.TransactionId;
            salesHeader.TransactionId = transLog.TransactionId;

            if (this.lookUpEditSalesman.EditValue != null)
            {
                var testNum = this.lookUpEditSalesman.EditValue.ToString().GetNumberPart();
                if (testNum > 0)
                    salesHeader.SaleTransactedBy = Convert.ToInt32(lookUpEditSalesman.EditValue);
            }
            if (Convert.ToDateTime(this.dateEditTransactionDate.EditValue).Date == DateTime.Now.Date)
                salesHeader.TransactionDate = DateTime.Now;
            else
                salesHeader.TransactionDate = Convert.ToDateTime(this.dateEditTransactionDate.EditValue);
            if (this.Customer != null)
            {
                salesHeader.CustomerId = Convert.ToInt32(this.Customer.CustomerId);
                salesHeader.NameOfBuyer = buyerName;// this.Customer.CustomerName;

            }
            if (this.Contact != null)
            {
                salesHeader.ContactId = Convert.ToInt32(this.Contact.ContactId);
                salesHeader.NameOfBuyer = this.Contact.ContactName;

            }
            if (this.Personnel != null)
            {
                salesHeader.PersonnelId = Convert.ToInt32(this.Personnel.PersonnelId);
                salesHeader.NameOfBuyer = this.Personnel.PersonName;

            }
            if (this.Member != null)
            {
                salesHeader.MemberId = Convert.ToInt32(this.Member.MemberId);
                salesHeader.NameOfBuyer = this.Member.MemberName;
            }

            if (this.Client != null)
            {
                salesHeader.ClientId = Convert.ToInt32(this.Client.ClientId);
                salesHeader.NameOfBuyer = this.Client.ClientName;
            }

            if (this.Branch != null)
            {
                salesHeader.BranchId = Convert.ToInt32(this.Branch.BranchId);
                salesHeader.NameOfBuyer = this.Branch.BranchCode;
            }
            if (this.Provider != null)
            {
                salesHeader.ProviderId = Convert.ToInt32(this.Provider.ProviderId);
                salesHeader.NameOfBuyer = this.Provider.ProviderName;
            }

            if (this.SubsidiaryAccount != null)
            {
                salesHeader.SubsidiaryAccountId = Convert.ToInt32(this.SubsidiaryAccount.SubsidiaryAccountId);
                salesHeader.NameOfBuyer = this.SubsidiaryAccount.AccountName;
            }

            if (BuyerContactInfoId != null)
                salesHeader.BuyerContactInfoId = Convert.ToInt32(BuyerContactInfoId);

            if (this.DeliveryReceipt != null)
            {
                this.DeliveryReceipt.IsDelivered = true;
                this.DeliveryReceipt.Save();
                this.DeliveryReceipt.Reload();
                salesHeader.DeliveryId = this.DeliveryReceipt.DeliveryId;
                salesHeader.UpdateDR_DocumentIds(this.DeliveryReceipt.DocumentId);
                if (!this.IsWithSalesInvoice)
                {
                    this.DocCode = SourceDocInfo.DocCode;
                    forcedDocNo = SourceDocInfo.BranchDocNo;
                }
            }
            if (this.salesOrder != null)
            {
                //   this.salesOrder.IsDelivered = true;
                //   this.salesOrder.Save();
                salesHeader.SalesOrderId = this.salesOrder.SalesOrderId;
                if (!this.IsWithSalesInvoice)
                {
                    this.DocCode = SourceDocInfo.DocCode;
                    forcedDocNo = SourceDocInfo.BranchDocNo;
                }
            }
            salesHeader.IsCancelled = false;
            salesHeader.SaleIsCash = this.SalesIsCash;

            if (this.SalesIsCash)
            {
                salesHeader.SalesType = 'C';
            }
            else
            {
                salesHeader.SalesType = 'A';
                if (this.spinEditPaymentTerms.EditValue != null)
                    salesHeader.PaymentTerms = Convert.ToInt32(this.spinEditPaymentTerms.EditValue);
            }

            if (this.textEditReferenceDoc.EditValue != null)
            {
                // salesHeader.ReferenceDoc = this.textEditReferenceDoc.EditValue.ToString();
            }

            if (this.textEditCustomerReferenceDoc.EditValue != null)
            {
                salesHeader.ReferenceDoc = this.textEditCustomerReferenceDoc.EditValue.ToString();
                if (dateEditBuyerReferenceDocReceiptDate.EditValue != null)
                    salesHeader.DocReceiptDate = Convert.ToDateTime(dateEditBuyerReferenceDocReceiptDate.EditValue);
            }


            //           if (this.spinEditPaymentTerms.EditValue != null)
            //             salesHeader.PaymentTerms = Convert.ToInt32(this.spinEditPaymentTerms.EditValue);
            //salesHeader.DocumentId = docLog.GetNextDocNo(this.DocCode, Convert.ToInt32(Globals.LoggedPersonnel.PersonnelId), Convert.ToDateTime(salesHeader.TransactionDate), Globals.DefaultBranch.BranchId, session: session);

            if (this.ExistingDocumentId > 0)
                salesHeader.DocumentId = ExistingDocumentId;
            else
            {
                salesHeader.DocumentId = docLog.GetNextDocNo(this.DocCode, Convert.ToInt32(Globals.LoggedPersonnel.PersonnelId), Convert.ToDateTime(salesHeader.TransactionDate), Globals.DefaultBranch.BranchId, session: session, lastDocReference: textEditReferenceDoc.EditValue == null ? null : textEditReferenceDoc.EditValue.ToString(), DocReference2: textEditCustomerReferenceDoc.EditValue == null ? null : textEditCustomerReferenceDoc.EditValue.ToString(), ForcedDocNo: forcedDocNo, currentSeries: currentSeries);
            }
            salesHeader.HostBranchId = Enterprise.Controls.Globals.DefaultBranch.BranchId;

            if (this.textEditRemarks.EditValue != null)
            {
                int dbRemarksLength = (int)McREAD.Utilities.Database.CFunctions.GetMaxColumnLength("SalesHeader", "Remarks", sqlConn: Globals.DefaultSqlConnection);
                int remarksLength = this.textEditRemarks.EditValue.ToString().Length;
                salesHeader.Remarks = this.textEditRemarks.EditValue.ToString().Substring(0, Math.Min(remarksLength, dbRemarksLength));
            }

            if (this.lookUpEditCostCenter.EditValue != null)
                if (!string.IsNullOrEmpty(this.lookUpEditCostCenter.EditValue.ToString()))
                    salesHeader.CostCenterId = Convert.ToInt32(lookUpEditCostCenter.EditValue);


            salesHeader.Save();
            salesHeader.Reload();

            transLog.DocumentId = salesHeader.DocumentId;
            transLog.Save();
            transLog.Reload();

            if (this.salesOrder != null)
            {
                this.salesOrder.SalesHeaderId = salesHeader.SalesHeaderId;
                this.salesOrder.Save();
                this.salesOrder.Reload();
            }


            this.DocumentId = Convert.ToInt32(salesHeader.DocumentId);
            this.textEditDocNo.EditValue = docLog.BranchDocNo;
            this.textEditDocNo.BackColor = Color.Aqua;
            return salesHeader;

        }



        /*
        public static SalesHeader SaveSalesHeader(SalesOrder salesOrder, string DocCode, bool SaleIsCash = true, int? preparedById = null, Session session = null)
        {
            if (session == null)
                session = new Session();
            DocumentInfoView soDocInfo = DocumentInfoView.GetByDocumentId(salesOrder.DocumentId, session);
            DocumentLog docLog = new DocumentLog(session);
            SalesHeader salesHeader = new SalesHeader(session);
            TransactionLog transLog = new TransactionLog(session);
            // Customer customer = new Customer();
            Personnel personnel1 = new Personnel(session);
            //Personnel = personnel1.Load(Convert.ToInt32(this.lookUpEditPersonnel.EditValue));
            Customer customer = null;
            // if (this.lookUpEditCustomer.EditValue != null)
            customer = Customer.GetByCustomerId(Convert.ToInt32(salesOrder.CustomerId), session);
            //this.customer = customer;
            //this.Personnel = personnel1;
            string custName = "";
            if (customer == null)
                custName = "Walk_In";
            else
                custName = customer.CustomerName;
            transLog.GetTransactionLogId(Convert.ToInt32(Globals.LoggedPersonnel.PersonnelId), Convert.ToDateTime(salesOrder.TransactionDate), Convert.ToString(custName) + " Amount: " + Convert.ToString(salesOrder.GrossAmount), "Sales-Entry", hostBranch: Globals.DefaultBranch, MACAddress: Enterprise.Controls.Globals.System_MAC_Address);
            //TransactionId = transLog.TransactionId;
           // salesHeader.TransactionId = transLog.TransactionId;
            if (preparedById != null)
                salesHeader.SaleTransactedBy = Convert.ToInt32(preparedById);
            else
                salesHeader.SaleTransactedBy = Convert.ToInt32(Enterprise.Controls.Globals.LoggedPersonnel.PersonnelId);
            if (Convert.ToDateTime(salesOrder).Date == DateTime.Now.Date)
                salesHeader.TransactionDate = DateTime.Now;
            else
                salesHeader.TransactionDate = Convert.ToDateTime(salesOrder.TransactionDate);
            salesHeader.CustomerId = Convert.ToInt32(salesOrder.CustomerId);
            salesHeader.IsCancelled = false;
            salesHeader.SaleIsCash = SaleIsCash;
            if (SaleIsCash)
            {
                salesHeader.SalesType = 'C';
            }
            else
            {
                salesHeader.SalesType = 'A';
            }

            if (salesOrder.ReferenceDoc != "")
            {
                salesHeader.ReferenceDoc = salesOrder.ReferenceDoc;
            }

            if (salesOrder.CustomerId != null)
            {
                salesHeader.CustomerId = Convert.ToInt32(salesOrder.CustomerId);
                salesHeader.NameOfBuyer = Customer.GetByCustomerId(Convert.ToInt32(salesOrder.CustomerId), session).CustomerName;
            }

            if (salesOrder.ContactId != null)
            {
                salesHeader.ContactId = Convert.ToInt32(salesOrder.ContactId);
                salesHeader.NameOfBuyer = Contact.GetByContactId(Convert.ToInt32(salesOrder.ContactId), session).ContactName;
            }
            if (salesOrder.PersonnelId != null)
            {
                salesHeader.PersonnelId = Convert.ToInt32(salesOrder.PersonnelId);
                salesHeader.NameOfBuyer = Personnel.GetByPersonnelId(Convert.ToInt32(salesOrder.PersonnelId), session).PersonName;

            }

            if (salesOrder.MemberId != null)
            {
                salesHeader.MemberId = Convert.ToInt32(salesOrder.MemberId);
                salesHeader.NameOfBuyer = Member.GetByMemberId(Convert.ToInt32(salesOrder.MemberId), session).MemberName;

            }

            if (salesOrder.BranchId != null)
            {
                salesHeader.BranchId = Convert.ToInt32(salesOrder.BranchId);
                salesHeader.NameOfBuyer = Branch.GetByBranchId(Convert.ToInt32(salesOrder.BranchId), session).BranchCode;

            }

            if (salesOrder.ProviderId != null)
            {
                salesHeader.ProviderId = Convert.ToInt32(salesOrder.ProviderId);
                salesHeader.NameOfBuyer = Provider.GetByProviderId(Convert.ToInt32(salesOrder.ProviderId), session).ProviderName;
            }
            if (salesOrder.SubsidiaryAccountId != null)
            {
                salesHeader.SubsidiaryAccountId = Convert.ToInt32(salesOrder.SubsidiaryAccountId);
                salesHeader.NameOfBuyer = SubsidiaryAccount.GetBySubsidiaryAccountId(Convert.ToInt32(salesOrder.SubsidiaryAccountId), session).AccountName;
            }

            if (salesOrder.ReferenceDoc != null)
                salesHeader.ReferenceDoc = salesOrder.ReferenceDoc;

            if (soDocInfo.ReferenceDoc2 != null)
            {
                if (salesOrder.DocReceiptDate != DateTime.MinValue)
                    salesHeader.DocReceiptDate = salesOrder.DocReceiptDate;

            }
            if (textEditRemarks.EditValue != null)
            {
                salesHeader.Remarks = textEditRemarks.EditValue.ToString().Substring(0, salesHeader.Remarks.Length - 1);
            }

            salesHeader.DocumentId = docLog.GetNextDocNo(DocCode, Convert.ToInt32(Globals.LoggedPersonnel.PersonnelId), Convert.ToDateTime(salesHeader.TransactionDate), Globals.DefaultBranch.BranchId, session: session, lastDocReference: salesOrder.ReferenceDoc == null ? null : salesOrder.ReferenceDoc.ToString(), DocReference2: soDocInfo.ReferenceDoc2 == null ? null : soDocInfo.ReferenceDoc2.ToString());

            salesHeader.Save();
            salesHeader.Reload();

            transLog.DocumentId = salesHeader.DocumentId;
            transLog.Save();
            transLog.Reload();
            // this.DocumentId = Convert.ToInt32(salesHeader.DocumentId);
            // this.textEditDocNo.EditValue = docLog.BranchDocNo;
            // this.textEditDocNo.BackColor = Color.Aqua;
            // SalesHeader = salesHeader;
            return salesHeader;

        }
        */
        public SalesOrder SaveSalesOrder(Session session = null)
        {
            if (session == null)
                session = new Session();

            DocumentLog docLog = new DocumentLog(session);
            SalesOrder salesOrder = new SalesOrder(session);
            TransactionLog transLog = new TransactionLog(session);
            // Customer customer = new Customer();
            // Personnel personnel1 = new Personnel();
            //Personnel = personnel1.Load(Convert.ToInt32(this.lookUpEditPersonnel.EditValue));
            //Customer customer = null;
            //if (this.lookUpEditCustomer.EditValue != null)
            //    customer = Customer.GetByCustomerId(Convert.ToInt32(this.lookUpEditCustomer.EditValue));
            //this.customer = customer;
            //this.Personnel = personnel1;
            string custName = "";
            if (customer == null)
                custName = "Walk_In";
            else
                custName = this.xctEntityType1.VoucherHeaderName;

            transLog.GetTransactionLogId(Convert.ToInt32(Globals.LoggedPersonnel.PersonnelId), Convert.ToDateTime(this.dateEditTransactionDate.EditValue), Convert.ToString(custName) + " Amount: " + Convert.ToString(this.TotalPrice), "Sales-Entry", hostBranch: Globals.DefaultBranch, MACAddress: Enterprise.Controls.Globals.System_MAC_Address);

            this.TransactionId = transLog.TransactionId;

            salesOrder.TransactionId = transLog;
            SalesPerson salesPerson = null;
            if (this.lookUpEditSalesman.EditValue != null)
                if (!string.IsNullOrEmpty(this.lookUpEditSalesman.EditValue.ToString()))
                {
                    salesPerson = SalesPerson.GetBySalesPersonId((int)this.lookUpEditSalesman.EditValue);
                    if (salesPerson != null)
                        salesOrder.SellerPersonnelId = Convert.ToInt32(salesPerson.PersonnelId);
                }

            if (Convert.ToDateTime(this.dateEditTransactionDate.EditValue).Date == DateTime.Now.Date)
                salesOrder.TransactionDate = DateTime.Now;
            else
                salesOrder.TransactionDate = Convert.ToDateTime(this.dateEditTransactionDate.EditValue);
            if (this.lookUpEditCustomer.EditValue != null)
                salesOrder.CustomerId = customer.CustomerId;//Convert.ToInt32(this.lookUpEditCustomer.EditValue);
            salesOrder.IsCancelled = false;

            if (this.textEditReferenceDoc.EditValue != null)
            {
                this.salesOrder.ReferenceDoc = this.textEditReferenceDoc.EditValue.ToString();
                if (dateEditBuyerReferenceDocReceiptDate.EditValue != null)
                    this.salesOrder.DocReceiptDate = Convert.ToDateTime(dateEditBuyerReferenceDocReceiptDate.EditValue);
            }

            if (this.textEditCustomerReferenceDoc.EditValue != null)
            {
                // SalesOrder.ReferenceDoc = this.textEditReferenceDoc.EditValue.ToString();
                if (dateEditBuyerReferenceDocReceiptDate.EditValue != null)
                    salesOrder.DocReceiptDate = Convert.ToDateTime(dateEditBuyerReferenceDocReceiptDate.EditValue);
            }

            if (this.Customer != null)
                salesOrder.CustomerId = this.Customer.CustomerId;

            if (this.Contact != null)
                salesOrder.ContactId = Convert.ToInt32(this.Contact.ContactId);
            if (this.Personnel != null)
                salesOrder.PersonnelId = Convert.ToInt32(this.Personnel.PersonnelId);
            if (this.Member != null)
                salesOrder.MemberId = Convert.ToInt32(this.Member.MemberId);

            if (this.Branch != null)
                salesOrder.BranchId = Convert.ToInt32(this.Branch.BranchId);

            if (this.Provider != null)
                salesOrder.ProviderId = Convert.ToInt32(this.Provider.ProviderId);

            salesOrder.HostBranchId = Enterprise.Controls.Globals.DefaultBranch.BranchId;

            // salesOrder.SaleIsCash = this.SalesIsCash;
            //if (this.SalesIsCash)
            //{
            //    salesOrder.SalesType = 'C';
            //}
            //else
            //{
            //    salesOrder.SalesType = 'A';
            //}
            //if (this.textEditReferenceDoc.Text != "")
            //{
            //    salesOrder.ReferenceDoc = this.textEditReferenceDoc.Text;
            //}

            if (this.textEditRemarks.EditValue != null)
            {
                int dbRemarksLength = (int)McREAD.Utilities.Database.CFunctions.GetMaxColumnLength("SalesOrder", "Remarks", sqlConn: Globals.DefaultSqlConnection);
                int remarksLength = this.textEditRemarks.EditValue.ToString().Length;
                salesOrder.Remarks = this.textEditRemarks.EditValue.ToString().Substring(0, Math.Min(remarksLength, dbRemarksLength));
            }
            if (this.lookUpEditCostCenter.EditValue != null)
                if (!string.IsNullOrEmpty(this.lookUpEditCostCenter.EditValue.ToString()))
                    salesOrder.CostCenterId = Convert.ToInt32(lookUpEditCostCenter.EditValue);

            salesOrder.DocumentId = docLog.GetNextDocNo(this.DocCode, Convert.ToInt32(Globals.LoggedPersonnel.PersonnelId), Convert.ToDateTime(salesOrder.TransactionDate), Globals.DefaultBranch.BranchId, session: session, lastDocReference: textEditReferenceDoc == null ? null : (string)textEditReferenceDoc.EditValue, DocReference2: textEditCustomerReferenceDoc.EditValue == null ? null : (string)textEditCustomerReferenceDoc.EditValue);
            salesOrder.Save();
            salesOrder.Reload();
            transLog.DocumentId = salesOrder.DocumentId;
            transLog.Save();
            transLog.Reload();
            this.DocumentId = Convert.ToInt32(salesOrder.DocumentId);
            this.textEditDocNo.EditValue = docLog.BranchDocNo;
            this.textEditDocNo.BackColor = Color.Aqua;
            return salesOrder;

        }



        public void ClearEntries(bool IsExcludeTransactionDate = false)
        {
            this.lookUpEditCustomer.EditValue = null;
            this.customer = null;
            this.Customer = null;
            this.Personnel = null;
            this.Branch = null;
            this.Contact = null;
            this.Member = null;
            this.Subsidiary = null;
            //this.Personnel = personnel1;
            string custName = "";
            //transLog.GetTransactionLogId(Convert.ToInt32(Globals.LoggedPersonnel.PersonnelId), Convert.ToDateTime(this.dateEditTransactionDate.EditValue), Convert.ToString(custName) + " Amount: " + Convert.ToString(this.TotalPrice), "Sales-Entry");
            //this.TransactionId = transLog.TransactionId;
            // salesHeader.TransactionId = transLog.TransactionId;
            // salesHeader.SaleTransactedBy = Convert.ToInt32(Globals.LoggedPersonnel.PersonnelId);
            if (!IsExcludeTransactionDate)
                this.dateEditTransactionDate.EditValue = DateTime.Now.Date;
            this.checkEditDonotUpdateInventory.CheckState = CheckState.Indeterminate;
            this.checkEditSalesIsCredit.CheckState = CheckState.Unchecked;
            this.lookUpEditSalesDocNo.EditValue = null;
            this.textEditAddress.EditValue = null;
            this.textEditDocNo.EditValue = null;
            this.textEditSalesOrder.EditValue = null;
            this.textEditCustomerReferenceDoc.EditValue = null;
            this.textEditReferenceDoc.EditValue = null;
            this.spinEditPaymentTerms.EditValue = null;
            this.dateEditBuyerReferenceDocReceiptDate.EditValue = null;
            this.searchLookUpEditDRNo.EditValue = null;
            this.textEditBuyerName.EditValue = null;
            radioGroupBuyerAddress.Properties.Items.Clear();
            this.BuyerContactInfoId = null;

            this.xctEntityType1.ClearEntries();
            GetNextDocNo();

        }

        public bool IsValid()
        {
            bool retVal = false;

            if (IsBuyerIdentified())
                retVal = true;
            else
                MessageBox.Show("Please fill-in required fields");

            return retVal;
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


        public SalesHeader SaveEditedSalesHeader(Session session)
        {
            DocumentLog docLog = new DocumentLog(session);
            if (salesOrder == null && salesHeader == null)
                salesHeader = new SalesHeader(session);
            TransactionLog transLog = new TransactionLog(session);
            // Customer customer = new Customer(session);
            Personnel personnel1 = new Personnel(session);
            //Personnel = personnel1.Load(Convert.ToInt32(this.lookUpEditPersonnel.EditValue));
            //  customer = customer.Load(Convert.ToInt32(this.lookUpEditCustomer.EditValue));
            //this.customer = customer;
            //this.Personnel = personnel1;


            // SalesHeader.TransactionId = transLog.TransactionId;
            if (this.lookUpEditSalesman.EditValue != null)
                if (!string.IsNullOrEmpty(this.lookUpEditSalesman.EditValue.ToString()))
                    salesHeader.SaleTransactedBy = Convert.ToInt32(this.lookUpEditSalesman.EditValue);
            salesHeader.TransactionDate = Convert.ToDateTime(this.dateEditTransactionDate.EditValue);
            // salesHeader.CustomerId = Convert.ToInt32(this.lookUpEditCustomer.EditValue);
            salesHeader.IsCancelled = false;

            if (this.Customer != null)
            {
                salesHeader.CustomerId = Convert.ToInt32(this.Customer.CustomerId);
                salesHeader.NameOfBuyer = this.Customer.CustomerName;

            }
            if (this.Contact != null)
            {
                salesHeader.ContactId = Convert.ToInt32(this.Contact.ContactId);
                salesHeader.NameOfBuyer = this.Contact.ContactName;

            }
            if (this.Personnel != null)
            {
                salesHeader.PersonnelId = Convert.ToInt32(this.Personnel.PersonnelId);
                salesHeader.NameOfBuyer = this.Personnel.PersonName;

            }
            if (this.Member != null)
            {
                salesHeader.MemberId = Convert.ToInt32(this.Member.MemberId);
                salesHeader.NameOfBuyer = this.Member.MemberName;
            }

            if (this.Client != null)
            {
                salesHeader.ClientId = Convert.ToInt32(this.Client.ClientId);
                salesHeader.NameOfBuyer = this.Client.ClientName;
            }

            if (this.Branch != null)
            {
                salesHeader.BranchId = Convert.ToInt32(this.Branch.BranchId);
                salesHeader.NameOfBuyer = this.Branch.BranchCode;
            }

            if (BuyerContactInfoId != null)
                salesHeader.BuyerContactInfoId = Convert.ToInt32(BuyerContactInfoId);


            if (this.Provider != null)
            {
                salesHeader.ProviderId = Convert.ToInt32(this.Provider.ProviderId);
                salesHeader.NameOfBuyer = this.Provider.ProviderName;
            }

            if (this.DeliveryReceipt != null)
            {
                this.DeliveryReceipt.IsDelivered = true;
                this.DeliveryReceipt.Save();
                this.DeliveryReceipt.Reload();
                salesHeader.DeliveryId = this.DeliveryReceipt.DeliveryId;
            }
            salesHeader.IsCancelled = false;
            salesHeader.SaleIsCash = this.SalesIsCash;

            if (this.SalesIsCash)
            {
                salesHeader.SalesType = 'C';
            }
            else
            {
                salesHeader.SalesType = 'A';
                if (this.spinEditPaymentTerms.EditValue != null)
                    salesHeader.PaymentTerms = Convert.ToInt32(this.spinEditPaymentTerms.EditValue);
            }

            if (this.textEditReferenceDoc.EditValue != null)
            {

            }

            if (this.textEditCustomerReferenceDoc.EditValue != null)
            {
                salesHeader.ReferenceDoc = this.textEditCustomerReferenceDoc.EditValue.ToString();
                // SalesOrder.ReferenceDoc = this.textEditReferenceDoc.EditValue.ToString();
                if (dateEditBuyerReferenceDocReceiptDate.EditValue != null)
                    salesHeader.DocReceiptDate = Convert.ToDateTime(dateEditBuyerReferenceDocReceiptDate.EditValue);
            }

            DocumentLog.ChangeDocumentInfo(documentId: salesHeader.DocumentId, transactionDate: Convert.ToString(salesHeader.TransactionDate), referenceDoc1: this.textEditReferenceDoc.EditValue == null ? null : this.textEditReferenceDoc.EditValue.ToString(), referenceDoc2: salesHeader.ReferenceDoc);

            salesHeader.Reload();

            transLog.GetTransactionLogId(Convert.ToInt32(this.lookUpEditPersonnel.EditValue == null ? Enterprise.Controls.Globals.LoggedPersonnel.PersonnelId : this.lookUpEditPersonnel.EditValue), Convert.ToDateTime(this.dateEditTransactionDate.EditValue), Convert.ToString(salesHeader.NameOfBuyer) + " Amount: " + Convert.ToString(this.TotalPrice), "Edit Sales-Entry", hostBranch: Globals.DefaultBranch, MACAddress: Enterprise.Controls.Globals.System_MAC_Address, documentId: salesHeader.DocumentId);

            salesHeader.TransactionId = transLog.TransactionId;

            if (this.textEditRemarks.EditValue != null)
            {
                int dbRemarksLength = (int)McREAD.Utilities.Database.CFunctions.GetMaxColumnLength("SalesHeader", "Remarks", sqlConn: Globals.DefaultSqlConnection);
                int remarksLength = this.textEditRemarks.EditValue.ToString().Length;
                salesHeader.Remarks = this.textEditRemarks.EditValue.ToString().Substring(0, Math.Min(remarksLength, dbRemarksLength));
            }

    

            // SalesHeader.DocumentId = docLog.GetNextDocNo(this.DocCode, Convert.ToInt32(Globals.LoggedPersonnel.PersonnelId), Convert.ToDateTime(SalesHeader.TransactionDate), Globals.DefaultBranch.BranchId);
            //SalesHeader.SourceBranchId = Enterprise.Controls.Globals.DefaultBranch.BranchId;

            if (this.lookUpEditCostCenter.EditValue != null)
                if (!string.IsNullOrEmpty(this.lookUpEditCostCenter.EditValue.ToString()))
                    salesHeader.CostCenterId = Convert.ToInt32(lookUpEditCostCenter.EditValue);

            salesHeader.HostBranchId = Enterprise.Controls.Globals.DefaultBranch.BranchId;
            salesHeader.Save();
            salesHeader.Reload();

            this.TransactionId = transLog.TransactionId;

            //transLog.DocumentId = salesHeader.DocumentId;
            transLog.Save();
            transLog.Reload();
            return salesHeader;
        }

        public SalesOrder SaveEditedSalesOrder(Session session = null)
        {
            if (session == null)
                session = new Session();
            DocumentLog docLog = new DocumentLog(session);
            if (salesOrder == null)
                salesOrder = new SalesOrder(session);
            TransactionLog transLog = new TransactionLog(session);
            Customer customer = new Customer(session);
            Personnel personnel1 = new Personnel(session);
            //Personnel = personnel1.Load(Convert.ToInt32(this.lookUpEditPersonnel.EditValue));
            customer = customer.Load(Convert.ToInt32(this.lookUpEditCustomer.EditValue));
            //this.customer = customer;
            //this.Personnel = personnel1;
            if (this.lookUpEditSalesman.EditValue != null)
                if (!string.IsNullOrEmpty(this.lookUpEditSalesman.EditValue.ToString()))
                {
                    var salesPerson = SalesPerson.GetBySalesPersonId((int)this.lookUpEditSalesman.EditValue);
                    if (salesPerson != null)
                        salesOrder.SellerPersonnelId = Convert.ToInt32(salesPerson.PersonnelId);
                }
            transLog.GetTransactionLogId(Convert.ToInt32(this.lookUpEditPersonnel.EditValue), Convert.ToDateTime(this.dateEditTransactionDate.EditValue), Convert.ToString(customer.CustomerName) + " Amount: " + Convert.ToString(this.TotalPrice), "Edit Sales-Entry", hostBranch: Globals.DefaultBranch, MACAddress: Enterprise.Controls.Globals.System_MAC_Address);
            this.TransactionId = transLog.TransactionId;

            salesOrder.TransactionId = TransactionLog.GetByTransactionLogId(transLog.TransactionId, session: salesOrder.Session);
            if (this.lookUpEditSalesman.EditValue != null)
                //if (this.lookUpEditSalesman.EditValue!=null)
                //salesOrder.SellerId = Convert.ToInt32(this.lookUpEditSalesman.EditValue);
                salesOrder.TransactionDate = Convert.ToDateTime(this.dateEditTransactionDate.EditValue);
            salesOrder.CustomerId = Customer.GetByCustomerId(Convert.ToInt32(this.lookUpEditCustomer.EditValue), session: session).CustomerId;
            salesOrder.IsCancelled = false;
            // SalesOrder.SaleIsCash = this.SalesIsCash;
            //if (this.SalesIsCash)
            //{
            //    SalesOrder.SalesType = 'C';
            //}
            //else
            //{
            //    SalesOrder.SalesType = 'A';
            //}
            if (this.textEditCustomerReferenceDoc.Text != "")
            {
                salesOrder.ReferenceDoc = this.textEditCustomerReferenceDoc.Text;
                if (dateEditBuyerReferenceDocReceiptDate.EditValue != null)
                    salesOrder.DocReceiptDate = Convert.ToDateTime(dateEditBuyerReferenceDocReceiptDate.EditValue);
            }

            if (this.textEditRemarks.EditValue != null)
            {
                int dbRemarksLength = (int)McREAD.Utilities.Database.CFunctions.GetMaxColumnLength("SalesOrder", "Remarks", sqlConn: Globals.DefaultSqlConnection);
                int remarksLength = this.textEditRemarks.EditValue.ToString().Length;
                salesOrder.Remarks = this.textEditRemarks.EditValue.ToString().Substring(0, Math.Min(remarksLength, dbRemarksLength));
            }

            //salesHeader.DocumentId = docLog.GetNextDocNo(this.DocCode, Convert.ToInt32(Globals.LoggedPersonnel.PersonnelId), Convert.ToDateTime(salesHeader.TransactionDate), Globals.DefaultBranch.BranchId, session: session);
            if (this.lookUpEditCostCenter.EditValue != null)
                if (!string.IsNullOrEmpty(this.lookUpEditCostCenter.EditValue.ToString()))
                    salesOrder.CostCenterId = Convert.ToInt32(lookUpEditCostCenter.EditValue);


            salesOrder.HostBranchId = Enterprise.Controls.Globals.DefaultBranch.BranchId;
            salesOrder.Save();
            salesOrder.Reload();
            transLog.DocumentId = salesOrder.DocumentId;
            transLog.Save();
            transLog.Reload();
            return salesOrder;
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
            //          this.lookUpEditSalesDocNo.Properties.NullText = docType.GetNextDocNo(this.DocCode);
            GetSalesDocNo();
        }

        public void GetSalesDocNo()
        {
            if (!IsSalesOrder)
            {
                if (checkEditSalesIsCredit.Checked)
                {
                    this.layoutControlItemCashPurchaseType.Enabled = false;

                    this.DocCode = Enterprise.Controls.DocumentTypeCodes.ChargeSalesInvoiceDocumentCode;
                    GetNextDocNo();
                    this.layoutControlItemPaymentTerms.Enabled = true;

                    this.dateEditDueDate.Enabled = true;
                    this.SalesIsCash = false;
                }
                else
                {
                    this.layoutControlItemCashPurchaseType.Enabled = true;
                    if (IsCashPurchaseWithReceipt)
                        this.DocCode = Enterprise.Controls.DocumentTypeCodes.CashSalesInvoiceDocumentCode;
                    else
                        this.DocCode = Enterprise.Controls.DocumentTypeCodes.AcknowledgementReceiptDocumentCode;

                    // this.lookUpEditSalesDocNo.Properties.NullText = docType.GetNextDocNo(this.DocCode);
                    this.layoutControlItemPaymentTerms.Enabled = false;

                    this.dateEditDueDate.Enabled = false;
                    this.SalesIsCash = true;
                    GetNextDocNo();
                }
            }
            else
            {
                this.DocCode = DocumentTypeCodes.SalesOrderDocumentCode;
                GetNextDocNo();

                // this.textEditDocNo.Properties.NullText = docType.GetNextDocNo(this.DocCode);
                if (checkEditSalesIsCredit.Checked)
                {
                    this.layoutControlItemPaymentTerms.Enabled = true;
                    this.dateEditDueDate.Enabled = true;
                    this.SalesIsCash = false;
                }
                else
                {
                    this.layoutControlItemPaymentTerms.Enabled = false;
                    this.dateEditDueDate.Enabled = false;
                    this.SalesIsCash = true;
                }
            }

        }

        public void LoadRef()
        {
            if (!Enterprise.Controls.Globals.IsInDesignMode())
            {
                // this.customerTableAdapter.Fill(this.enterpriseDataset.Customer);
                if (Enterprise.Controls.Globals.IsUpdateInventoryOnSales)
                    checkEditDonotUpdateInventory.Checked = false;
                else
                    checkEditDonotUpdateInventory.Checked = true;

                this.lookUpEditCustomer.Properties.DataSource = Globals.CustomerLookUp;
                this.dateEditTransactionDate.EditValue = DateTime.Now;
                if (Globals.DefaultBranch.DefaultCustomerId != null)
                    this.lookUpEditCustomer.EditValue = (int)Globals.DefaultBranch.DefaultCustomerId;
                if (!IsSalesOrder)
                    this.DocCode = Enterprise.Controls.DocumentTypeCodes.CashSalesInvoiceDocumentCode;

                if (this.layoutControlItemSalesman.Visible)
                    LoadSalesPersons();

                if (this.layoutControlItemSalesOrder.Visible)
                    LoadSalesOrders();

                if (this.layoutControlItemDRNo.Visible)
                    LoadDeliveryReceipts();

                if (this.layoutControlItemPRNo.Visible)
                    LoadPRHeaders();

                if (this.layoutControlItemJobOrder.Visible)
                    LoadJobOrders();

                if (this.layoutControlItemSoldto.Visible)
                    this.lookUpEditCustomer.Properties.DataSource = Globals.CustomerLookUp;

            }
        }

        public new void RestoreLayout(string nameSpace, bool IsRestoreFromCommon = false)
        {
            // FormHelper.RestoreChildControlSettings(this);
            base.RestoreLayout(this.Name, IsRestoreFromCommon: IsRestoreFromCommon);
            //McREAD.Utilities.CFunctions.RestoreLayoutFromXML(nameSpace + this.Name.ToString(), ref this.layoutControl1, HomeFolder: Enterprise.Controls.Globals.SettingsFolder);
            // McREAD.Utilities.CFunctions.RestoreAppearanceLayoutFromXML(nameSpace + this.Name.ToString(),  this.layoutControl1, HomeFolder: Enterprise.Controls.Globals.SettingsFolder);
            this.xctEntityType1.RestoreLayout(this.Name, IsRestoreFromCommon: IsRestoreFromCommon);
            // RegistryTools.LoadChildSettings(Application.CompanyName + "\\" + Application.ProductName + "\\" + this.Name, this);
        }

        public new void SaveLayout(string nameSpace, bool IsSaveToCommon = false)
        {
            //FormHelper.SaveChildControlSettings(this);
            base.SaveLayout(this.Name.ToString(), IsSaveToCommon: IsSaveToCommon);
            // McREAD.Utilities.CFunctions.SaveLayoutToXML(nameSpace + this.Name.ToString(), this.layoutControl, HomeFolder: Enterprise.Controls.Globals.SettingsFolder);
            // McREAD.Utilities.CFunctions.SaveAppearanceLayoutToXML(nameSpace + this.Name.ToString(), this.layoutControl1, HomeFolder: Enterprise.Controls.Globals.SettingsFolder);
            this.xctEntityType1.SaveLayout(this.Name, IsSaveToCommon: IsSaveToCommon);
            // RegistryTools.SaveChildSettings(Application.CompanyName + "\\" + Application.ProductName + "\\" + this.Name, this);
        }
        public void LoadSales()
        {
            this.documentInfoViewTableAdapter.Connection = Globals.DefaultSqlConnection;
            //this.documentInfoViewTableAdapter.Connection = Globals.DefaultSqlConnection;

            this.documentInfoViewTableAdapter.FillByDocCode(this.enterpriseDataset.DocumentInfoView, Enterprise.Controls.DocumentTypeCodes.CashSalesInvoiceDocumentCode);
            this.documentInfoViewTableAdapter.FillByDocCode(this.enterpriseDataset.DocumentInfoView, Enterprise.Controls.DocumentTypeCodes.ChargeSalesInvoiceDocumentCode);
        }
        private void lookUpEditCustomer_EditValueChanged(object sender, EventArgs e)
        {
            if (sender != null)
            {
                this.radioGroupBuyerAddress.Properties.Items.Clear();
                this.BuyerContactInfoId = null;

                SearchLookUpEdit lok = sender as SearchLookUpEdit;
                if (lok.EditValue != null)
                {
                    this.customer = null;
                    this.customer = new Customer();

                    if (lok.EditValue is int)
                        this.CustomerId = (int)lok.EditValue;
                    else
                        this.CustomerId = 0;

                    if (this.CustomerId > 0)
                    {
                        var customerAddress = ContactInfo.GetByCustomerId((int)this.CustomerId);
                        foreach (ContactInfo contactInfo in customerAddress)
                        {
                            RadioGroupItem item = new RadioGroupItem();
                            item.Description = contactInfo.Address1;
                            item.Value = contactInfo.ContactInfoId;
                            item.Tag = contactInfo;

                            this.radioGroupBuyerAddress.Properties.Items.Add(item);
                        }
                        this.customer = this.customer.Load(Convert.ToInt32(lok.EditValue));
                        if (customer != null)
                        {

                            buyerAddress = new ContactInfo();

                            buyerAddress = buyerAddress.Load(Convert.ToInt32(customer.ContactInfoId));
                            if (buyerAddress != null)
                            {
                                BuyerContactInfoId = buyerAddress.ContactInfoId;
                                this.textEditAddress.Text = buyerAddress.Address1 + buyerAddress.Address2;
                            }


                            if (this.layoutControlItemDRNo.Visibility == DevExpress.XtraLayout.Utils.LayoutVisibility.Always)
                                this.LoadDeliveryReceipts(IsGetByEntity: true, customerId: Customer.CustomerId);


                            RaiseOnCustomerSelectedEvent();

                        }
                    }
                }
            }

        }

        public void SetSalesHeaderId(int salesHeaderId)
        {
            if (salesHeaderId > 0)
                this.lookUpEditSalesDocNo.EditValue = salesHeaderId;
        }

        private void lookUpEditSalesDocNo_EditValueChanged(object sender, EventArgs e)
        {
            if (sender != null)
            {
                McSearchLookUpEdit lok = sender as McSearchLookUpEdit;
                if (lok.EditValue != null) {

                    this.salesHeader = SalesHeader.GetBySalesHeaderId(Convert.ToInt32(lok.EditValue));
                    if (this.salesHeader != null)
                    {
                        this.DocumentId = this.salesHeader.DocumentId;

                        this.SalesIsCash = salesHeader.SaleIsCash;
                        this.checkEditSalesIsCredit.Checked = !this.SalesIsCash;
                        this.checkEditSalesIsCredit.EditValue = !this.SalesIsCash;
                        this.textEditCustomerReferenceDoc.EditValue = salesHeader.ReferenceDoc;
                        this.TransactionId = salesHeader.TransactionId;
                        this.dateEditTransactionDate.EditValue = salesHeader.TransactionDate;
                        if (this.salesHeader.Remarks != null)
                            this.textEditRemarks.EditValue = salesHeader.Remarks;

                        if (salesHeader.CustomerId != null)
                        {
                            lookUpEditCustomer.EditValue = salesHeader.CustomerId;
                            CustomerId = salesHeader.CustomerId;
                            this.xctEntityType1.SetCustomerId(salesHeader.CustomerId);
                            if (customer.CustomerContactInfoId != null)
                            {
                                buyerAddress = new ContactInfo();
                                buyerAddress = buyerAddress.Load(Convert.ToInt32(customer.CustomerContactInfoId));

                                this.textEditAddress.Text = buyerAddress.Address1 + buyerAddress.Address2;
                            }
                        }
                        if (salesHeader.ContactId != null)
                        {
                            ContactId = salesHeader.ContactId;
                            Contact = Contact.GetByContactId(Convert.ToInt32(salesHeader.ContactId));
                            this.xctEntityType1.SetContactId(Convert.ToInt32(salesHeader.ContactId));
                            if (Contact.ContactInfoId != null)
                            {
                                buyerAddress = new ContactInfo();
                                buyerAddress = buyerAddress.Load(Convert.ToInt32(Contact.ContactInfoId));

                                this.textEditAddress.Text = buyerAddress.Address1 + buyerAddress.Address2;
                            }
                        }
                        if (salesHeader.PersonnelId != null)
                        {
                            PersonnelId = salesHeader.PersonnelId;
                            this.xctEntityType1.SetPersonnelId(Convert.ToInt32(salesHeader.PersonnelId));
                            Personnel = Personnel.GetByPersonnelId(Convert.ToInt32(salesHeader.PersonnelId));
                            if (Personnel.ContactInfoId != null)
                            {
                                buyerAddress = new ContactInfo();
                                buyerAddress = buyerAddress.Load(Convert.ToInt32(Personnel.ContactInfoId));

                                this.textEditAddress.Text = buyerAddress.Address1 + buyerAddress.Address2;
                            }
                        }
                        if (salesHeader.ClientId != null)
                        {
                            ClientId = salesHeader.ClientId;
                            this.xctEntityType1.SetClientId(Convert.ToInt32(salesHeader.ClientId));
                            Client = Client.GetByClientId(Convert.ToInt32(salesHeader.ClientId));
                            if (Client.ClientContactInfoId > 0)
                            {
                                buyerAddress = new ContactInfo();
                                buyerAddress = buyerAddress.Load(Convert.ToInt32(Client.ClientContactInfoId));

                                this.textEditAddress.Text = buyerAddress.Address1 + buyerAddress.Address2;
                            }
                        }
                        if (salesHeader.SubsidiaryAccountId != null)
                        {
                            SubsidiaryAccountId = salesHeader.SubsidiaryAccountId;
                            this.xctEntityType1.SetSubsidiaryAccountId(Convert.ToInt32(salesHeader.SubsidiaryAccountId));
                            SubsidiaryAccount = SubsidiaryAccount.GetBySubsidiaryAccountId(Convert.ToInt32(salesHeader.SubsidiaryAccountId));
                            if (SubsidiaryAccount.ContactInfoId != null)
                            {
                                buyerAddress = new ContactInfo();
                                buyerAddress = buyerAddress.Load(Convert.ToInt32(SubsidiaryAccount.ContactInfoId));

                                this.textEditAddress.Text = buyerAddress.Address1 + buyerAddress.Address2;
                            }
                        }
                        if (salesHeader.ProviderId != null)
                        {
                            ProviderId = salesHeader.ProviderId;
                            this.xctEntityType1.SetProviderId(Convert.ToInt32(salesHeader.ProviderId));
                            Provider = Provider.GetByProviderId(Convert.ToInt32(salesHeader.ProviderId));
                            if (Provider.ContactInfoId != null)
                            {
                                buyerAddress = new ContactInfo();
                                buyerAddress = buyerAddress.Load(Convert.ToInt32(Provider.ContactInfoId));

                                this.textEditAddress.Text = buyerAddress.Address1 + buyerAddress.Address2;
                            }
                        }

                        if (salesHeader.MemberId != null)
                        {
                            MemberId = salesHeader.MemberId;
                            this.xctEntityType1.SetMemberId(Convert.ToInt32(salesHeader.MemberId));
                            Member = Member.GetByMemberId(Convert.ToInt32(salesHeader.MemberId));
                            if (Member.ContactInfoId != null)
                            {
                                buyerAddress = new ContactInfo();
                                buyerAddress = buyerAddress.Load(Convert.ToInt32(Member.ContactInfoId));

                                this.textEditAddress.Text = buyerAddress.Address1 + buyerAddress.Address2;
                            }
                        }

                        if (salesHeader.SaleTransactedBy > 0)
                            lookUpEditSalesman.EditValue = salesHeader.SaleTransactedBy;

                        //      this.textEditDocNo.EditValue = (DocumentInfoView.GetByDocumentId(salesHeader.DocumentId)).DocNo;
                        //lok.Text = this.textEditDocNo.EditValue.ToString();
                        // SetNameClass(salesHeader);


                        if (arg == null)
                            arg = new Enterprise.Controls.CustomerHeaderEventArgs();
                        arg.SalesHeader = this.salesHeader;
                        RaiseOnSalesHeaderSelectedEvent();
                    }
                }
            }
        }


        private void SetNameClass(SalesHeader SalesHeader)
        {
            if (SalesHeader.CustomerId != null)
            {
                this.CustomerId = Convert.ToInt32(SalesHeader.CustomerId);
                this.customer = new Customer();
                this.customer = this.customer.Load(Convert.ToInt32(this.CustomerId));
                if (this.customer != null)
                    this.xctEntityType1.CustomerName = customer.CustomerName;
                this.xctEntityType1.SetDefaultNameClass("Customer");
                this.xctEntityType1.SetCustomerId(Convert.ToInt32(SalesHeader.CustomerId));
                this.CustomerId = Convert.ToInt32(SalesHeader.CustomerId);


            }
            if (SalesHeader.MemberId != null)
            {
                // this.MemberId = Convert.ToInt32(SalesHeader.MemberId);
                //   this.Member = new Member();
                //   this.Member = this.Member.Load(this.MemberId);
                this.xctEntityType1.SetDefaultNameClass("Member");
                this.xctEntityType1.SetMemberId(Convert.ToInt32(SalesHeader.MemberId));
                // this.MemberId = Convert.ToInt32(SalesHeader.MemberId);

            }

            if (SalesHeader.CustomerId != null)
            {
                // this.CustomerId = Convert.ToInt32(SalesHeader.CustomerId);
                //   this.customer = new Customer();
                //   this.customer = this.customer.Load(this.CustomerId);
                this.xctEntityType1.SetDefaultNameClass("Customer");
                this.xctEntityType1.SetCustomerId(Convert.ToInt32(SalesHeader.CustomerId));
                this.CustomerId = Convert.ToInt32(SalesHeader.CustomerId);

            }

            if (SalesHeader.BranchId != null)
            {
                // this.BranchId = Convert.ToInt32(SalesHeader.BranchId);
                //   this.Branch = new Branch();
                //   this.Branch = this.Branch.Load(this.BranchId);
                this.xctEntityType1.SetDefaultNameClass("Branch");
                this.xctEntityType1.SetBranchId(Convert.ToInt32(SalesHeader.BranchId));
                //this.BranchId = Convert.ToInt32(SalesHeader.BranchId);

            }

            if (SalesHeader.PersonnelId != null)
            {
                // this.PersonnelId = Convert.ToInt32(SalesHeader.PersonnelId);
                //   this.Personnel = new Personnel();
                //   this.Personnel = this.Personnel.Load(this.PersonnelId);
                this.xctEntityType1.SetDefaultNameClass("Personnel");
                this.xctEntityType1.SetPersonnelId(Convert.ToInt32(SalesHeader.PersonnelId));
                //this.PersonnelId = Convert.ToInt32(SalesHeader.PersonnelId);

            }

            if (SalesHeader.ContactId != null)
            {
                // this.ContactId = Convert.ToInt32(SalesHeader.ContactId);
                //   this.Contact = new Contact();
                //   this.Contact = this.Contact.Load(this.ContactId);
                this.xctEntityType1.SetDefaultNameClass("Contact");
                this.xctEntityType1.SetContactId(Convert.ToInt32(SalesHeader.ContactId));
                //this.ContactId = Convert.ToInt32(SalesHeader.ContactId);

            }

            if (SalesHeader.ProviderId != null)
            {
                // this.ProviderId = Convert.ToInt32(SalesHeader.ProviderId);
                //   this.Provider = new Provider();
                //   this.Provider = this.Provider.Load(this.ProviderId);
                this.xctEntityType1.SetDefaultNameClass("Provider");
                this.xctEntityType1.SetProviderId(Convert.ToInt32(SalesHeader.ProviderId));
                //this.ProviderId = Convert.ToInt32(SalesHeader.ProviderId);

            }
            if (SalesHeader.SubsidiaryAccountId != null)
            {
                // this.SubsidiaryAccountId = Convert.ToInt32(SalesHeader.SubsidiaryAccountId);
                //  this.SubsidiaryAccount = new SubsidiaryAccount();
                // this.SubsidiaryAccount = this.SubsidiaryAccount.Load(this.SubsidiaryAccountId);
                this.xctEntityType1.SetDefaultNameClass("Subsidiary");
                this.xctEntityType1.SetSubsidiaryAccountId(Convert.ToInt32(SalesHeader.SubsidiaryAccountId));
                //this.SubsidiaryAccountId = Convert.ToInt32(SalesHeader.SubsidiaryAccountId);

            }
            if (SalesHeader.ClientId != null)
            {
                this.ClientId = Convert.ToInt32(SalesHeader.ClientId);
                this.Client = Client.GetByClientId(Convert.ToInt32(SalesHeader.ClientId));
                this.xctEntityType1.SetDefaultNameClass("Client");
                this.xctEntityType1.SetClientId(Convert.ToInt32(SalesHeader.ClientId));


            }

        }


        private void SetNameClass(SalesOrder salesOrder)
        {
            if (salesOrder.CustomerId != null)
            {
                this.CustomerId = Convert.ToInt32(salesOrder.CustomerId);
                this.customer = new Customer();
                this.customer = this.customer.Load(Convert.ToInt32(this.CustomerId));
                this.xctEntityType1.SetDefaultNameClass("Customer");
                this.xctEntityType1.SetCustomerId(Convert.ToInt32(salesOrder.CustomerId));
                this.CustomerId = Convert.ToInt32(salesOrder.CustomerId);

            }
            if (salesOrder.MemberId != null)
            {
                // this.MemberId = Convert.ToInt32(SalesHeader.MemberId);
                //   this.Member = new Member();
                //   this.Member = this.Member.Load(this.MemberId);
                this.xctEntityType1.SetDefaultNameClass("Member");
                this.xctEntityType1.SetMemberId(Convert.ToInt32(salesOrder.MemberId));
                // this.MemberId = Convert.ToInt32(SalesHeader.MemberId);

            }

            //if (salesOrder.CustomerId != null)
            //{
            //    // this.CustomerId = Convert.ToInt32(SalesHeader.CustomerId);
            //    //   this.customer = new Customer();
            //    //   this.customer = this.customer.Load(this.CustomerId);
            //    this.xctlNameType1.SetDefaultNameClass("Customer");
            //    this.xctlNameType1.SetCustomerId(Convert.ToInt32(salesOrder.CustomerId));
            //    this.CustomerId = Convert.ToInt32(salesOrder.CustomerId);

            //}

            if (salesOrder.BranchId != null)
            {
                // this.BranchId = Convert.ToInt32(SalesHeader.BranchId);
                //   this.Branch = new Branch();
                //   this.Branch = this.Branch.Load(this.BranchId);
                this.xctEntityType1.SetDefaultNameClass("Branch");
                this.xctEntityType1.SetBranchId(Convert.ToInt32(salesOrder.BranchId));
                //this.BranchId = Convert.ToInt32(SalesHeader.BranchId);

            }

            if (salesOrder.PersonnelId != null)
            {
                // this.PersonnelId = Convert.ToInt32(SalesHeader.PersonnelId);
                //   this.Personnel = new Personnel();
                //   this.Personnel = this.Personnel.Load(this.PersonnelId);
                this.xctEntityType1.SetDefaultNameClass("Personnel");
                this.xctEntityType1.SetPersonnelId(Convert.ToInt32(salesOrder.PersonnelId));
                //this.PersonnelId = Convert.ToInt32(SalesHeader.PersonnelId);

            }

            if (salesOrder.ContactId != null)
            {
                // this.ContactId = Convert.ToInt32(SalesHeader.ContactId);
                //   this.Contact = new Contact();
                //   this.Contact = this.Contact.Load(this.ContactId);
                this.xctEntityType1.SetDefaultNameClass("Contact");
                this.xctEntityType1.SetContactId(Convert.ToInt32(salesOrder.ContactId));
                //this.ContactId = Convert.ToInt32(SalesHeader.ContactId);

            }

            if (salesOrder.ProviderId != null)
            {
                // this.ProviderId = Convert.ToInt32(SalesHeader.ProviderId);
                //   this.Provider = new Provider();
                //   this.Provider = this.Provider.Load(this.ProviderId);
                this.xctEntityType1.SetDefaultNameClass("Provider");
                this.xctEntityType1.SetProviderId(Convert.ToInt32(salesOrder.ProviderId));
                //this.ProviderId = Convert.ToInt32(SalesHeader.ProviderId);

            }
            if (salesOrder.SubsidiaryAccountId != null)
            {
                // this.SubsidiaryAccountId = Convert.ToInt32(SalesHeader.SubsidiaryAccountId);
                //   this.SubsidiaryAccount = new SubsidiaryAccount();
                //   this.SubsidiaryAccount = this.SubsidiaryAccount.Load(this.SubsidiaryAccountId);
                this.xctEntityType1.SetDefaultNameClass("Subsidiary");
                this.xctEntityType1.SetSubsidiaryAccountId(Convert.ToInt32(salesOrder.SubsidiaryAccountId));
                //this.SubsidiaryAccountId = Convert.ToInt32(SalesHeader.SubsidiaryAccountId);

            }

        }


        private void SetNameClass(Delivery deliveryReceipt)
        {
            if (deliveryReceipt.CustomerId != null)
            {
                if (deliveryReceipt.CustomerId > 0)
                {
                    this.CustomerId = Convert.ToInt32(deliveryReceipt.CustomerId);
                    this.customer = new Customer();
                    this.customer = this.customer.Load(Convert.ToInt32(this.CustomerId));
                    this.xctEntityType1.SetDefaultNameClass("Customer");
                    this.xctEntityType1.SetCustomerId(Convert.ToInt32(deliveryReceipt.CustomerId));
                    this.CustomerId = Convert.ToInt32(deliveryReceipt.CustomerId);
                }
            }
            if (deliveryReceipt.MemberId != null)
            {
                if (deliveryReceipt.MemberId > 0)
                {
                    // this.MemberId = Convert.ToInt32(SalesHeader.MemberId);
                    //   this.Member = new Member();
                    //   this.Member = this.Member.Load(this.MemberId);
                    this.xctEntityType1.SetDefaultNameClass("Member");
                    this.xctEntityType1.SetMemberId(Convert.ToInt32(deliveryReceipt.MemberId));
                    // this.MemberId = Convert.ToInt32(SalesHeader.MemberId);
                }
            }

            //if (deliveryReceipt.CustomerId != null)
            //{
            //    // this.CustomerId = Convert.ToInt32(SalesHeader.CustomerId);
            //    //   this.customer = new Customer();
            //    //   this.customer = this.customer.Load(this.CustomerId);
            //    this.xctlNameType1.SetDefaultNameClass("Customer");
            //    this.xctlNameType1.SetCustomerId(Convert.ToInt32(deliveryReceipt.CustomerId));
            //    this.CustomerId = Convert.ToInt32(deliveryReceipt.CustomerId);

            //}

            if (deliveryReceipt.BranchId != null)
            {
                if (deliveryReceipt.BranchId > 0)
                {
                    // this.BranchId = Convert.ToInt32(SalesHeader.BranchId);
                    //   this.Branch = new Branch();
                    //   this.Branch = this.Branch.Load(this.BranchId);
                    this.xctEntityType1.SetDefaultNameClass("Branch");
                    this.xctEntityType1.SetBranchId(Convert.ToInt32(deliveryReceipt.BranchId));
                    //this.BranchId = Convert.ToInt32(SalesHeader.BranchId);
                }
            }

            if (deliveryReceipt.PersonnelId != null)
            {
                if (deliveryReceipt.PersonnelId > 0)
                {
                    this.xctEntityType1.SetDefaultNameClass("Personnel");
                    this.xctEntityType1.SetPersonnelId(Convert.ToInt32(deliveryReceipt.PersonnelId));
                }


            }

            if (deliveryReceipt.ContactId != null)
            {
                if (deliveryReceipt.ContactId > 0)
                {
                    this.xctEntityType1.SetDefaultNameClass("Contact");
                    this.xctEntityType1.SetContactId(Convert.ToInt32(deliveryReceipt.ContactId));
                }
            }

            if (deliveryReceipt.ProviderId != null)
            {
                if (deliveryReceipt.ProviderId > 0)
                {
                    // this.ProviderId = Convert.ToInt32(SalesHeader.ProviderId);
                    //   this.Provider = new Provider();
                    //   this.Provider = this.Provider.Load(this.ProviderId);
                    this.xctEntityType1.SetDefaultNameClass("Provider");
                    this.xctEntityType1.SetProviderId(Convert.ToInt32(deliveryReceipt.ProviderId));
                    //this.ProviderId = Convert.ToInt32(SalesHeader.ProviderId);
                }
            }
            if (deliveryReceipt.SubsidiaryAccountId != null)
            {

                if (deliveryReceipt.SubsidiaryAccountId > 0)
                {
                    // this.SubsidiaryAccountId = Convert.ToInt32(SalesHeader.SubsidiaryAccountId);
                    //   this.SubsidiaryAccount = new SubsidiaryAccount();
                    //   this.SubsidiaryAccount = this.SubsidiaryAccount.Load(this.SubsidiaryAccountId);
                    this.xctEntityType1.SetDefaultNameClass("Subsidiary");
                    this.xctEntityType1.SetSubsidiaryAccountId(Convert.ToInt32(deliveryReceipt.SubsidiaryAccountId));
                    //this.SubsidiaryAccountId = Convert.ToInt32(SalesHeader.SubsidiaryAccountId);
                }
            }

        }


        private void dateEditTransactionDate_EditValueChanged(object sender, EventArgs e)
        {
            DateEdit dt = (DateEdit)sender;
            this.TransactionDate = Convert.ToDateTime(dt.EditValue);
            RaiseOnTransactionDateChangedEvent();
        }

        public void LoadSalesOrder(SalesOrder salesOrder)
        {
            if (!this.IsInDesignMode())
            {
                DocumentInfoView soDocLog = DocumentInfoView.GetByDocumentId((int)salesOrder.DocumentId, session);

                // this.DocumentId = Convert.ToInt32(lok.EditValue);
                // this.SalesHeader = new SalesHeader();
                //this.SalesHeader = SalesHeader.GetByDocumentId(this.DocumentId);
                this.salesOrder = salesOrder;
                this.CustomerId = Convert.ToInt32(salesOrder.CustomerId);
                this.customer = new Customer();
                this.customer = this.customer.Load(Convert.ToInt32(this.CustomerId));


                this.SalesIsCash = true;

                this.checkEditSalesIsCredit.EditValue = false;
                this.textEditCustomerReferenceDoc.EditValue = salesOrder.ReferenceDoc;
                this.dateEditBuyerReferenceDocReceiptDate.EditValue = salesOrder.DocReceiptDate;
                //this.TransactionId = SalesHeader.TransactionId;
                this.dateEditTransactionDate.EditValue = salesOrder.TransactionDate;
                lookUpEditCustomer.EditValue = CustomerId;
                if (salesOrder.Remarks != null)
                    this.textEditRemarks.EditValue = salesOrder.Remarks;
                //this.textEditSalesOrder.EditValue = DocumentLog.GetByDocNoByDocumentId(salesOrder.DocumentId);
                if (customer.CustomerContactInfoId != null)
                {
                    buyerAddress = new ContactInfo();
                    buyerAddress = buyerAddress.Load(Convert.ToInt32(customer.CustomerContactInfoId));

                    this.textEditAddress.Text = buyerAddress.Address1 + buyerAddress.Address2;
                }
                if (salesOrder.CostCenterId != null)
                    this.lookUpEditCostCenter.EditValue = salesOrder.CostCenterId;

                SetNameClass(salesOrder);

                if (arg == null)
                    arg = new Enterprise.Controls.CustomerHeaderEventArgs();
                arg.SalesOrder = salesOrder;
                RaiseOnSalesOrderSelectedEvent();
            }

        }

        private void lookUpEditSalesDocNo_CloseUp(object sender, DevExpress.XtraEditors.Controls.CloseUpEventArgs e)
        {
            // if (Globals.IsConfigure)
            // {
            
            McSearchLookUpEdit seacrhLookup = sender as McSearchLookUpEdit;
            seacrhLookup.SaveGridLayout(this.Name);
            // }
        }

        private void lookUpEditSalesDocNo_Popup(object sender, EventArgs e)
        {
            McSearchLookUpEdit seacrhLookup = sender as McSearchLookUpEdit;
            seacrhLookup.RestoreGridLayout(this.Name);
        }

        private void textEditSalesOrder_CloseUp(object sender, DevExpress.XtraEditors.Controls.CloseUpEventArgs e)
        {
            // if (Globals.IsConfigure)
            //  {
            McSearchLookUpEdit seacrhLookup = sender as McSearchLookUpEdit;
            seacrhLookup.SaveGridLayout(this.Name);
            //}
        }

        private void textEditSalesOrder_Popup(object sender, EventArgs e)
        {
            McSearchLookUpEdit seacrhLookup = sender as McSearchLookUpEdit;
            seacrhLookup.RestoreGridLayout(this.Name);
        }

        private void lookUpEditSalesman_CloseUp(object sender, DevExpress.XtraEditors.Controls.CloseUpEventArgs e)
        {
            // if (Globals.IsConfigure)
            // {
            McSearchLookUpEdit seacrhLookup = sender as McSearchLookUpEdit;
            seacrhLookup.SaveGridLayout(this.Name);
            // }
        }

        private void lookUpEditSalesman_Popup(object sender, EventArgs e)
        {
            McSearchLookUpEdit seacrhLookup = sender as McSearchLookUpEdit;
            seacrhLookup.RestoreGridLayout(this.Name);
        }

        private void xctlCustomerHeader_Load(object sender, EventArgs e)
        {
            if (!this.IsInDesignMode())
            {
                this.xpDataViewSalesHeader.WhereClause = "HostBranchId=" + Enterprise.Controls.Globals.DefaultBranch.BranchId;

                this.xpDataViewSalesHeader.PopulateProperties();
                this.xctEntityType1.ChangeCaption("Sold To");
                this.xctEntityType1.SetDefaultNameClass("customer");
                this.IsWithSalesInvoice = true;
                this.radioGroupCreditType.EditValue = true;

                if (Globals.CompanyAccountSetup.DefaultCustomerId != null)
                {
                    if ((int)Globals.CompanyAccountSetup.DefaultCustomerId > 0)
                        this.SetCustomerId((int)Globals.CompanyAccountSetup.DefaultCustomerId);
                }

                if (this.salesHeader == null)
                    this.checkEditSalesIsCredit.Checked = false;
                else
                    this.checkEditSalesIsCredit.Checked = !this.salesHeader.SaleIsCash;

                this.radioGroupCashPurchaseWithReceipt.EditValue = true;
                //if (Enterprise.Controls.Globals.IsUseMember)
                //    this.xctlNameType1.EnableNameClass("member", true);
                //if (Enterprise.Controls.Globals.IsUseBranch)
                //    this.xctlNameType1.EnableNameClass("branch", true);
                this.checkEditSalesIsCredit.CheckState = CheckState.Checked;

                LoadCostCenter();
            }
        }

        private void xctlNameType1_OnCustomerSelectedEvent(object sender, EventArgs e)
        {
            this.Provider = null;
            this.Personnel = null;
            this.Contact = null;
            this.Customer = null;
            this.Member = null;
            this.Branch = null;
            this.Subsidiary = null;
            this.BuyerContactInfoId = null;
            this.Client = null;
            radioGroupBuyerAddress.Properties.Items.Clear();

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


                            var customerAddress = ContactInfo.GetByCustomerId((int)this.CustomerId);

                            foreach (ContactInfo contactInfo in customerAddress)
                            {
                                RadioGroupItem item = new RadioGroupItem();
                                item.Description = contactInfo.Address1;
                                item.Value = contactInfo.ContactInfoId;
                                item.Tag = contactInfo;

                                this.radioGroupBuyerAddress.Properties.Items.Add(item);
                            }

                            this.textEditBuyerName.EditValue = Customer.CustomerName;
                            buyerAddress = null;

                            buyerAddress = ContactInfo.GetByContactInfoId(Convert.ToInt32(Customer.CustomerContactInfoId));
                            if (buyerAddress != null)
                            {
                                BuyerContactInfoId = buyerAddress.ContactInfoId;
                                this.textEditAddress.Text = buyerAddress.Address1 + buyerAddress.Address2;
                            }

                            if (this.layoutControlItemDRNo.Visibility == DevExpress.XtraLayout.Utils.LayoutVisibility.Always)
                                this.LoadDeliveryReceipts(IsGetByEntity: true, customerId: Customer.CustomerId);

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
            this.BuyerContactInfoId = null;
            this.Client = null;
            radioGroupBuyerAddress.Properties.Items.Clear();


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
                        {
                            BuyerContactInfoId = buyerAddress.ContactInfoId;
                            this.textEditAddress.Text = buyerAddress.Address1 + buyerAddress.Address2;
                        }

                        if (this.layoutControlItemDRNo.Visibility == DevExpress.XtraLayout.Utils.LayoutVisibility.Always)
                            this.LoadDeliveryReceipts(IsGetByEntity: true, contactId: Contact.ContactId);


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
            this.BuyerContactInfoId = null;
            this.Client = null;
            radioGroupBuyerAddress.Properties.Items.Clear();


            if (sender != null)
            {
                xctlEntityType lok = sender as xctlEntityType;

                if (lok.MemberId != null)
                {
                    this.Member = null;


                    this.Member = Member.GetByMemberId(Convert.ToInt32(lok.MemberId));
                    if (Member != null)
                    {
                        buyerAddress = null;

                        buyerAddress = ContactInfo.GetByContactInfoId(Convert.ToInt32(Member.ContactInfoId));
                        if (buyerAddress != null)
                        {
                            BuyerContactInfoId = buyerAddress.ContactInfoId;
                            this.textEditAddress.Text = buyerAddress.Address1 + buyerAddress.Address2;
                        }

                        if (this.layoutControlItemDRNo.Visibility == DevExpress.XtraLayout.Utils.LayoutVisibility.Always)
                            this.LoadDeliveryReceipts(IsGetByEntity: true, memberId: Member.MemberId);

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
            this.BuyerContactInfoId = null;
            this.Client = null;
            radioGroupBuyerAddress.Properties.Items.Clear();


            if (sender != null)
            {
                xctlEntityType lok = sender as xctlEntityType;

                if (lok.PersonnelId != null)
                {

                    this.Personnel = Personnel.GetByPersonnelId(Convert.ToInt32(lok.PersonnelId));
                    if (personnel != null)
                    {
                        buyerAddress = null;

                        buyerAddress = ContactInfo.GetByContactInfoId(Convert.ToInt32(Personnel.ContactInfoId));
                        if (buyerAddress != null)
                        {
                            BuyerContactInfoId = buyerAddress.ContactInfoId;
                            this.textEditAddress.Text = buyerAddress.Address1 + buyerAddress.Address2;
                        }

                        if (this.layoutControlItemDRNo.Visibility == DevExpress.XtraLayout.Utils.LayoutVisibility.Always)
                            this.LoadDeliveryReceipts(IsGetByEntity: true, personnelId: Personnel.PersonnelId);

                        RaiseOnPersonnelSelectedEvent();
                    }
                }

            }
        }

        private void xctlNameType1_OnProviderSelectedEvent(object sender, EventArgs e)
        {
            this.Provider = null;
            this.Personnel = null;
            this.Contact = null;
            this.Customer = null;
            this.Member = null;
            this.Branch = null;
            this.Subsidiary = null;
            this.BuyerContactInfoId = null;
            this.Client = null;
            radioGroupBuyerAddress.Properties.Items.Clear();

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
                        if (buyerAddress != null)
                        {
                            BuyerContactInfoId = buyerAddress.ContactInfoId;
                            this.textEditAddress.Text = buyerAddress.Address1 + buyerAddress.Address2;
                        }

                        if (this.layoutControlItemDRNo.Visibility == DevExpress.XtraLayout.Utils.LayoutVisibility.Always)
                            this.LoadDeliveryReceipts(IsGetByEntity: true, providerId: Provider.ProviderId);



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
            this.BuyerContactInfoId = null;
            this.Client = null;
            radioGroupBuyerAddress.Properties.Items.Clear();


            if (sender != null)
            {
                xctlEntityType lok = sender as xctlEntityType;

                if (lok.BranchId != null)
                {
                    this.Branch = null;


                    this.Branch = Branch.GetByBranchId(Convert.ToInt32(lok.BranchId));
                    if (Branch != null)
                    {

                        buyerAddress = null;

                        buyerAddress = ContactInfo.GetByContactInfoId(Convert.ToInt32(Branch.BranchContactInfoId));
                        if (buyerAddress != null)
                        {
                            BuyerContactInfoId = buyerAddress.ContactInfoId;
                            this.textEditAddress.Text = buyerAddress.Address1 + buyerAddress.Address2;
                        }

                        if (this.layoutControlItemDRNo.Visibility == DevExpress.XtraLayout.Utils.LayoutVisibility.Always)
                            this.LoadDeliveryReceipts(IsGetByEntity: true, branchId: branch.BranchId);


                        RaiseOnBranchSelectedEvent();

                    }

                }
            }

        }


        protected override void layoutControl_PopupMenuShowing(object sender, DevExpress.XtraLayout.PopupMenuShowingEventArgs e)
        {
            base.layoutControl_PopupMenuShowing(sender, e);
        }

        private void makeCaptionSmaller(object sender, EventArgs e)
        {
            this.SetFontSmaller();
        }

        private void makeCaptionBigger(object sender, EventArgs e)
        {
            this.SetFontBigger();
        }


        private void changeCaptionFont(object sender, EventArgs e)
        {
            this.SetLayoutControlFont();
        }

        private void textEditCustomeReferenceDoc_ParseEditValue(object sender, DevExpress.XtraEditors.Controls.ConvertEditValueEventArgs e)
        {
            if (e.Value != null)
            {
                this.CustomerReferenceDoc = Convert.ToString(e.Value);
            }
        }

        private void textEditRemarks_ParseEditValue(object sender, DevExpress.XtraEditors.Controls.ConvertEditValueEventArgs e)
        {
            if (e.Value != null)
            {
                this.Remarks = Convert.ToString(e.Value);
            }
        }

        private void lookUpEditCustomer_Properties_CloseUp(object sender, DevExpress.XtraEditors.Controls.CloseUpEventArgs e)
        {
            lookUpEditCustomer.SaveGridLayout(this.Name);
        }

        private void lookUpEditCustomer_Popup(object sender, EventArgs e)
        {
            lookUpEditCustomer.RestoreGridLayout(this.Name);
        }

        private void textEditSalesOrder_EditValueChanged(object sender, EventArgs e)
        {
            SearchLookUpEdit val = sender as SearchLookUpEdit;
            if (val.EditValue != null)
            {
                this.salesOrder = SalesOrder.GetBySalesOrderId(Convert.ToInt32(val.EditValue));
                if (this.salesOrder != null)
                {
                    if (this.DeliveryReceipt != null)
                        SourceDocInfo = DocumentLog.GetByDocumentId(this.DeliveryReceipt.DocumentId);

                    this.LoadSalesOrder(this.salesOrder);
                }
            }
        }

        private void xctlNameType1_OnEntityTypeChangedEvent(object sender, EventArgs e)
        {
            this.Customer = null;
            this.Contact = null;
            this.Personnel = null;
            this.Provider = null;
            this.Branch = null;
            this.Member = null;
            this.Subsidiary = null;

        }

        private void gridView3_PopupMenuShowing(object sender, PopupMenuShowingEventArgs e)
        {
            GridView view = sender as GridView;
            view.GridView_PopupMenuShowing(sender, e);

        }

        private void xctlNameType1_OnSubsidiaryAccountSelectedEvent(object sender, EventArgs e)
        {
            this.Provider = null;
            this.Personnel = null;
            this.Contact = null;
            this.Customer = null;
            this.Member = null;
            this.Branch = null;
            this.Client = null;
            if (sender != null)
            {
                xctlEntityType lok = sender as xctlEntityType;

                if (lok.SubsidiaryAccountId != null)
                {
                    this.Subsidiary = null;

                    this.Subsidiary = SubsidiaryAccount.GetBySubsidiaryAccountId(Convert.ToInt32(lok.SubsidiaryAccountId));
                    if (Subsidiary != null)
                    {

                        buyerAddress = null;

                        buyerAddress = ContactInfo.GetByContactInfoId(Convert.ToInt32(Subsidiary.ContactInfoId));
                        if (buyerAddress != null)
                            this.textEditAddress.Text = buyerAddress.Address1 + buyerAddress.Address2;

                        if (this.layoutControlItemDRNo.Visibility == DevExpress.XtraLayout.Utils.LayoutVisibility.Always)
                            this.LoadDeliveryReceipts(IsGetByEntity: true, subsidiaryAccountId: SubsidiaryAccount.SubsidiaryAccountId);

                        RaiseOnSubsidiarySelectedEvent();

                    }

                }
            }
        }

        private void textEditRemarks_EditValueChanged(object sender, EventArgs e)
        {

        }

        public bool IsAcceptCashSaleOnly
        {
            get;
            set;
        }
        private void searchLookUpEditDRNo_EditValueChanged(object sender, EventArgs e)
        {
            SearchLookUpEdit val = sender as SearchLookUpEdit;
            if (val.EditValue != null)
            {
                this.DeliveryReceipt = Delivery.GetByDeliveryId(Convert.ToInt32(val.EditValue));
                if (this.DeliveryReceipt != null)
                {
                    SourceDocInfo = DocumentLog.GetByDocumentId(this.DeliveryReceipt.DocumentId);



                    IsCashSalesOnly = DeliveryReceipt.IssuanceTypeId == Convert.ToInt32(Globals.StockIssuanceType.CashSale);
                    if (IsCashSalesOnly)
                    {
                        if (DeliveryReceipt.IssuanceTypeId == Convert.ToInt32(Globals.StockIssuanceType.CashSale))
                        {
                            this.LoadDelivery(this.DeliveryReceipt, session);
                            this.layoutControlItemCashPurchaseType.Enabled = true;
                            this.layoutControlItemCashReceiptDoc.Enabled = true;
                            this.checkEditDonotUpdateInventory.Checked = true;
                            this.SalesIsCash = true;
                            this.radioGroupCreditType.Enabled = false;
                            this.radioGroupCashPurchaseWithReceipt.Enabled = true;
                            this.xctlCashReceiptDocument1.Enabled = true;
                        }
                        else
                        {
                            if (DeliveryReceipt.IssuanceTypeId == Convert.ToInt32(Globals.StockIssuanceType.CreditSale))
                            {
                                this.SalesIsCash = false;
                                this.radioGroupCreditType.Enabled = true;
                                this.radioGroupCashPurchaseWithReceipt.Enabled = false;
                                this.xctlCashReceiptDocument1.Enabled = false;
                                this.layoutControlItemCashPurchaseType.Enabled = false;
                                this.layoutControlItemCashReceiptDoc.Enabled = false;

                                MessageBox.Show("This DR is a SALE on credit transaction.");
                            }
                            else
                                MessageBox.Show("This DR is not SALE transaction.");
                        }
                    }
                    else
                    {

                        if (IsAcceptCashSaleOnly)
                            if (this.DeliveryReceipt.IssuanceTypeId != Convert.ToInt32(Globals.StockIssuanceType.CashSale))
                            {
                                MessageBox.Show("This DR is NOT a CASH SALE on transaction.");
                                return;
                            }
                        if (DeliveryReceipt.IssuanceTypeId == Convert.ToInt32(Globals.StockIssuanceType.CashSale) || DeliveryReceipt.IssuanceTypeId == Convert.ToInt32(Globals.StockIssuanceType.CreditSale))
                        {
                            this.SalesIsCash = false;
                            this.radioGroupCreditType.Enabled = true;
                            this.LoadDelivery(this.DeliveryReceipt, session);
                            this.layoutControlItemCashPurchaseType.Enabled = false;
                            this.layoutControlItemCashReceiptDoc.Enabled = false;
                            this.checkEditDonotUpdateInventory.Checked = true;
                            this.radioGroupCashPurchaseWithReceipt.Enabled = false;
                            this.xctlCashReceiptDocument1.Enabled = false;
                        }
                        else
                        {
                            this.layoutControlItemCashPurchaseType.Enabled = false;
                            this.layoutControlItemCashReceiptDoc.Enabled = false;
                            this.checkEditDonotUpdateInventory.Checked = false;
                            this.radioGroupCashPurchaseWithReceipt.Enabled = false;
                            this.xctlCashReceiptDocument1.Enabled = false;

                            MessageBox.Show("This DR is not SALE transaction.");
                        }
                    }


                    if (IsAcceptCashSaleOnly)
                        if (this.DeliveryReceipt.IssuanceTypeId != Convert.ToInt32(Globals.StockIssuanceType.CashSale))
                        {
                            MessageBox.Show("This DR is NOT a CASH SALE on transaction.");
                            return;
                        }
                    //if (IsSalesTransaction)
                    if (this.DeliveryReceipt.ReceiverName == null)
                    {
                        // if (DeliveryDetail.HasSerializedItems(Convert.ToInt32(val.EditValue)))
                        {
                            string receiverName = string.Empty;
                            FormHelper.InputBox("Enter Receiver Name", "Items Received By", ref receiverName);
                            if (!string.IsNullOrEmpty(receiverName))
                            {
                                Dialogs.xdlgAskForDate whatDate = new Dialogs.xdlgAskForDate();
                                whatDate.dateNavigator1.ShowTodayButton = true;
                                whatDate.layoutControlItemRef.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Never;

                                whatDate.ShowDialog();
                                if (whatDate.DialogResult == System.Windows.Forms.DialogResult.OK)
                                {
                                    this.DeliveryReceipt.ReceiverName = receiverName;
                                    this.DeliveryReceipt.ReceiptDate = whatDate.TargetDate.Date;
                                    this.DeliveryReceipt.Save();
                                    this.DeliveryReceipt.Reload();
                                }
                            }
                        }
                    }

                }
            }
        }

        private void LoadDelivery(Delivery deliveryReceipt, Session session)
        {
            if (!this.IsInDesignMode())
            {
                DocumentInfoView drDocLog = DocumentInfoView.GetByDocumentId((int)deliveryReceipt.DocumentId, session);
                // this.DocumentId = Convert.ToInt32(lok.EditValue);
                // this.SalesHeader = new SalesHeader();
                //this.SalesHeader = SalesHeader.GetByDocumentId(this.DocumentId);
                // this.SalesOrder = salesOrder;
                SetNameClass(deliveryReceipt);

                this.CustomerId = Convert.ToInt32(deliveryReceipt.CustomerId);
                this.customer = new Customer();
                this.customer = this.customer.Load(Convert.ToInt32(this.CustomerId));
                this.textEditBuyerName.EditValue = deliveryReceipt.ConsigneeName;
                if (deliveryReceipt.IssuanceTypeId == Convert.ToInt32(Globals.StockIssuanceType.CashSale))
                {
                    this.SalesIsCash = true;
                    this.checkEditSalesIsCredit.EditValue = false;
                }

                if (deliveryReceipt.IssuanceTypeId == Convert.ToInt32(Globals.StockIssuanceType.CreditSale))
                {
                    this.SalesIsCash = false;
                    this.checkEditSalesIsCredit.EditValue = true;
                }
                this.checkEditSalesIsCredit.Enabled = false;

                this.textEditReferenceDoc.EditValue = drDocLog.ReferenceDoc;
                this.textEditCustomerReferenceDoc.EditValue = drDocLog.ReferenceDoc2;
                //this.dateEditBuyerReferenceDocReceiptDate.EditValue = deliveryReceipt.
                //this.TransactionId = SalesHeader.TransactionId;
                this.dateEditTransactionDate.EditValue = deliveryReceipt.DeliveryDate;
                lookUpEditCustomer.EditValue = CustomerId;

                //this.textEditSalesOrder.EditValue = DocumentLog.GetByDocNoByDocumentId(salesOrder.DocumentId);
                if (customer != null)
                    if (customer.CustomerContactInfoId != null)
                    {
                        buyerAddress = new ContactInfo();
                        buyerAddress = buyerAddress.Load(Convert.ToInt32(customer.CustomerContactInfoId));

                        this.textEditAddress.Text = buyerAddress.Address1 + buyerAddress.Address2;
                    }


                if (arg == null)
                    arg = new Enterprise.Controls.CustomerHeaderEventArgs();
                arg.Delivery = deliveryReceipt;

                RaiseOnDeliveryReceiptSelectedEvent();
            }
        }
    
    
    public void SetCustomerId(int customerId)
        {
            this.lookUpEditCustomer.EditValue = Convert.ToInt32(customerId);
            this.xctEntityType1.SetCustomerId((int)customerId);
        }

        public void GetNextDocNo()
        {

            this.docType = new DocumentType();
            DocumentType doctype = new DocumentType();
            BranchDocumentCounter branchDocCounter = new BranchDocumentCounter();
            doctype.DocCode = this.DocCode;
            this.docType.DocCode = this.DocCode;
            // if (branchId == 0 || branchId == null)
          //  int branchId = Globals.DefaultBranch.BranchId;
            string assignedDocNo = branchDocCounter.GetNextDocNo(this.DocCode, Convert.ToInt32(Globals.DefaultBranch.BranchId));

            string nextDocNo = docType.GetNextDocNo(ref doctype);
            this.textEditDocNo.Properties.NullText = assignedDocNo;
            this.layoutControlItemDocNo.Text = this.DocCode + " No:";
            //if (!this.IsEditMode)
            //{
            //    this.dateEditTransactionDate.EditValue = DateTime.Now;
            //    this.textEditDocReference.EditValue = doctype.GetNextDocReference();
            //}
        }

       private  int currentSeries = 0;

        private void textEditDocNo_ParseEditValue(object sender, DevExpress.XtraEditors.Controls.ConvertEditValueEventArgs e)
        {
            if (e.Value != null)
                if (e.Value.ToString().Length != 0)
                    if (char.IsDigit(e.Value.ToString(), 0))
                    {
                        string assignedDocNo = "";
                        currentSeries = Convert.ToInt32(e.Value);
                        BranchDocumentCounter docType = new BranchDocumentCounter();
                        string nextDocNo = docType.GetNextDocNo(this.DocCode, Enterprise.Controls.Globals.DefaultBranch.BranchId, currentSeries);
                        if (!string.IsNullOrEmpty(Enterprise.Controls.Globals.DefaultBranch.OfficeCode))
                            assignedDocNo = Enterprise.Controls.Globals.DefaultBranch.OfficeCode.Trim() + "-" + nextDocNo;
                        else
                            assignedDocNo = nextDocNo;

                        var docInfo = DocumentInfoView.GetByDocNo(assignedDocNo);
                        if (docInfo != null)
                        {
                            var voucherHeader = VoucherHeader.GetByDocumentId(docInfo.DocumentId);
                            salesHeader = SalesHeader.GetByDocumentId(docInfo.DocumentId);
                            if (voucherHeader != null)
                                if (salesHeader == null && voucherHeader != null)
                                {
                                    ExistingDocumentId = docInfo.DocumentId;
                                    var cashReceipt = CashReceipt.GetByVoucherId(voucherHeader.VoucherId);
                                    if (cashReceipt != null)
                                    {
                                        MessageBox.Show("Document: " + assignedDocNo + " already exists in Cash Receipts Register. Only Sales Data will be updated.");
                                    }
                                    this.textEditDocNo.Properties.NullText = nextDocNo;
                                    // this.textEditDocNo.Text = nextDocNo;
                                    // this.textEditDocNo.EditValue = nextDocNo;
                                    // forcedDocNo = nextDocNo;
                                    e.Handled = true;
                                }

                            if (salesHeader != null && voucherHeader != null)
                            {
                                var cashReceipt = CashReceipt.GetByVoucherId(voucherHeader.VoucherId);
                                MessageBox.Show("Sales Document: " + assignedDocNo + " already exists. Cannot use this Doc Number");

                                e.Handled = false;
                            }
                        }
                        else
                        {
                            ExistingDocumentId = 0;
                            // docType.GetNextDocNo(this.DocCode, Convert.ToInt32(branchId));
                            this.textEditDocNo.Properties.NullText = assignedDocNo;
                            this.textEditDocNo.Text = null;
                            this.textEditDocNo.EditValue = null;
                            forcedDocNo = nextDocNo;
                            e.Value = null;
                            e.Handled = true;
                        }
                        docType = null;
                        
                        
                    }

              ((TextEdit)sender).Properties.ReadOnly = true;

            //if (e.Value != null)
            //    if (e.Value.ToString().Length != 0)
            //        if (char.IsDigit(e.Value.ToString(), 0))
            //        {
            //            //  currentSeries = Convert.ToInt32(e.Value);
            //            BranchDocumentCounter branchDocCounter = new BranchDocumentCounter();
            //            string nextDocNo = branchDocCounter.GetNextDocReference();// this.DocCode, currentSeries);
            //            this.textEditDocNo.Properties.NullText = nextDocNo;
            //            e.Handled = true;
            //            branchDocCounter = null;
            //            //  e.DisplayValue = nextDocNo;
            //        }
        }

        private void checkEditSalesIsCredit_CheckedChanged(object sender, EventArgs e)
        {
            this.layoutControlItemCashPurchaseType.Enabled = !((CheckEdit)sender).Checked;
            this.radioGroupCashPurchaseWithReceipt.Enabled=this.layoutControlItemCashPurchaseType.Enabled;

            this.layoutControlItemCashReceiptDoc.Enabled = this.layoutControlItemCashPurchaseType.Enabled;

            this.xctlCashReceiptDocument1.Enabled = this.layoutControlItemCashPurchaseType.Enabled;

            this.layoutControlItemCreditType.Enabled = ((CheckEdit)sender).Checked;

        }

        private void textEditCustomerReferenceDoc_EditValueChanged(object sender, EventArgs e)
        {
            TextEdit txt = (TextEdit)sender;
            if (txt.EditValue != null)
                this.layoutControlItemReferenceDocReceiptDate.Enabled = true;
            else
                this.layoutControlItemReferenceDocReceiptDate.Enabled = false;

        }

        private void checkEditIsGivediscount_CheckedChanged(object sender, EventArgs e)
        {
            this.IsGiveDiscount = ((CheckEdit)sender).Checked;
            RaiseOnGiveDiscountEvent();
        }

        private void radioGroupCashPurchaseWithReceipt_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (!IsSalesOrder)
            {
                if (((RadioGroup)sender).SelectedIndex < 0)
                    return;

                RadioGroupItem item = ((RadioGroup)sender).Properties.Items[((RadioGroup)sender).SelectedIndex];

                if (Convert.ToBoolean(item.Value))
                {
                    IsCashPurchaseWithReceipt = true;
                    this.DocCode = this.xctlCashReceiptDocument1.DocCode;
                }
                else
                {
                    IsCashPurchaseWithReceipt = false;
                    this.DocCode = DocumentTypeCodes.AcknowledgementReceiptDocumentCode;

                }
                GetSalesDocNo();
                RaiseOnCashPurchaseTypeChangedEvent();
            }
        }

        private void textEditDocNo_DoubleClick(object sender, EventArgs e)
        {
            ((TextEdit)sender).Properties.ReadOnly = false;
            ((TextEdit)sender).ToolTip = "Please enter suggested new series document number";
        }

        private void xctlCashReceiptDocument1_OnDocCodeChangedEvent(object sender, EventArgs e)
        {
            this.DocCode = xctlCashReceiptDocument1.DocCode;
            GetNextDocNo();
        }

        private void searchLookUpEditDRNo_CloseUp(object sender, CloseUpEventArgs e)
        {
            SearchLookUpEdit seacrhLookup = sender as SearchLookUpEdit;
            seacrhLookup.SaveGridLayout(this.Name);
        }

        private void searchLookUpEditDRNo_Popup(object sender, EventArgs e)
        {
            SearchLookUpEdit seacrhLookup = sender as SearchLookUpEdit;
            seacrhLookup.RestoreGridLayout(this.Name);
        }

        private void radioGroupCreditType_EditValueChanged(object sender, EventArgs e)
        {
            if (Convert.ToBoolean(((RadioGroup)sender).EditValue))
            {
                this.IsWithSalesInvoice = true;
                this.textEditDocNo.Enabled = true;  
            }
            else
            {
                this.IsWithSalesInvoice = false;
                this.textEditDocNo.Enabled=false;
            }
        }

        private void radioGroupCashPurchaseWithReceipt_EditValueChanged(object sender, EventArgs e)
        {
            RadioGroup rg = sender as RadioGroup;

            this.xctlCashReceiptDocument1.ChangeNonBIRDocStatus(Convert.ToBoolean(rg.EditValue));

        }

        public int? BuyerContactInfoId
        {
            get;
            set;
        }
        private void radioGroupBuyerAddress_EditValueChanged(object sender, EventArgs e)
        {
            RadioGroup radioGroupSddress = (RadioGroup)sender;
            if (radioGroupBuyerAddress.EditValue != null)
            {
                if (Convert.ToInt32(radioGroupBuyerAddress.EditValue) > 0)
                {
                    BuyerContactInfoId = Convert.ToInt32(radioGroupBuyerAddress.EditValue);

                }
            }
        }

        private void mcSearchLookUpEditPRNo_CloseUp(object sender, CloseUpEventArgs e)
        {
            McSearchLookUpEdit seacrhLookup = sender as McSearchLookUpEdit;
            seacrhLookup.SaveGridLayout(this.Name);
        }

        private void mcSearchLookUpEditPRNo_Popup(object sender, EventArgs e)
        {
            McSearchLookUpEdit seacrhLookup = sender as McSearchLookUpEdit;
            seacrhLookup.RestoreGridLayout(this.Name);
        }

        #endregion "Methods/Functions"
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.xpDataViewCustomer1 = new Enterprise.Controls.InheritedControls.xpDataViewCustomer();
            this.xctEntityType1 = new Enterprise.Controls.xctlEntityType();
            this.xpDataViewSalesOrderHeaderView = new DevExpress.Xpo.XPDataView(this.components);
            this.xpDataViewSalesPersons = new DevExpress.Xpo.XPDataView(this.components);
            this.documentInfoViewTableAdapter = new Enterprise.Controls.EnterpriseDatasetTableAdapters.DocumentInfoViewTableAdapter();
            this.enterpriseDataset = new Enterprise.Controls.EnterpriseDataset();
            this.layoutControlItemEntityType = new DevExpress.XtraLayout.LayoutControlItem();
            this.layoutControlItemPersonnel = new DevExpress.XtraLayout.LayoutControlItem();
            this.lookUpEditPersonnel = new DevExpress.XtraEditors.LookUpEdit();
            this.layoutControlItemReferenceDoc = new DevExpress.XtraLayout.LayoutControlItem();
            this.textEditReferenceDoc = new DevExpress.XtraEditors.TextEdit();
            this.layoutControlItemAddress = new DevExpress.XtraLayout.LayoutControlItem();
            this.textEditAddress = new DevExpress.XtraEditors.TextEdit();
            this.layoutControlItemDueDate = new DevExpress.XtraLayout.LayoutControlItem();
            this.dateEditDueDate = new DevExpress.XtraEditors.DateEdit();
            this.layoutControlItemIsDonotUpdateInventory = new DevExpress.XtraLayout.LayoutControlItem();
            this.checkEditDonotUpdateInventory = new DevExpress.XtraEditors.CheckEdit();
            this.layoutControlItemSalesman = new DevExpress.XtraLayout.LayoutControlItem();
            this.lookUpEditSalesman = new DevExpress.XtraEditors.SearchLookUpEdit();
            this.gridView2 = new DevExpress.XtraGrid.Views.Grid.GridView();
            this.layoutControlItemSalesDocNo = new DevExpress.XtraLayout.LayoutControlItem();
            this.lookUpEditSalesDocNo = new Enterprise.Controls.DerivedClasses.McSearchLookUpEdit();
            this.xpDataViewSalesHeader = new Enterprise.Controls.InheritedControls.XPDataView();
            this.mcSearchLookUpEdit1View = new Enterprise.Controls.DerivedClasses.McGridView();
            this.mcGridColumn55 = new Enterprise.Controls.DerivedClasses.McGridColumn();
            this.colDocNo = new Enterprise.Controls.DerivedClasses.McGridColumn();
            this.colNameOfBuyer = new Enterprise.Controls.DerivedClasses.McGridColumn();
            this.mcGridColumn56 = new Enterprise.Controls.DerivedClasses.McGridColumn();
            this.documentInfoViewBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.layoutControlItemSoldto = new DevExpress.XtraLayout.LayoutControlItem();
            this.lookUpEditCustomer = new DevExpress.XtraEditors.SearchLookUpEdit();
            this.gridView3 = new DevExpress.XtraGrid.Views.Grid.GridView();
            this.xpDataViewDRHeader = new DevExpress.Xpo.XPDataView(this.components);
            this.layoutControlItemPaymentTerms = new DevExpress.XtraLayout.LayoutControlItem();
            this.spinEditPaymentTerms = new DevExpress.XtraEditors.SpinEdit();
            this.textEditBuyerName = new DevExpress.XtraEditors.TextEdit();
            this.radioGroupCashPurchaseWithReceipt = new DevExpress.XtraEditors.RadioGroup();
            this.checkEditIsGivediscount = new DevExpress.XtraEditors.CheckEdit();
            this.dateEditBuyerReferenceDocReceiptDate = new DevExpress.XtraEditors.DateEdit();
            this.dateEditTransactionDate = new DevExpress.XtraEditors.DateEdit();
            this.checkEditSalesIsCredit = new DevExpress.XtraEditors.CheckEdit();
            this.textEditDocNo = new DevExpress.XtraEditors.TextEdit();
            this.textEditCustomerReferenceDoc = new DevExpress.XtraEditors.TextEdit();
            this.textEditRemarks = new DevExpress.XtraEditors.TextEdit();
            this.layoutControlItemTransactionDate = new DevExpress.XtraLayout.LayoutControlItem();
            this.layoutControlItemIsSalesCredit = new DevExpress.XtraLayout.LayoutControlItem();
            this.layoutControlItemDRNo = new DevExpress.XtraLayout.LayoutControlItem();
            this.searchLookUpEditDRNo = new Enterprise.Controls.DerivedClasses.McSearchLookUpEdit();
            this.mcGridView3 = new Enterprise.Controls.DerivedClasses.McGridView();
            this.mcGridColumn25 = new Enterprise.Controls.DerivedClasses.McGridColumn();
            this.mcGridColumn26 = new Enterprise.Controls.DerivedClasses.McGridColumn();
            this.mcGridColumn27 = new Enterprise.Controls.DerivedClasses.McGridColumn();
            this.mcGridColumn28 = new Enterprise.Controls.DerivedClasses.McGridColumn();
            this.mcGridColumn29 = new Enterprise.Controls.DerivedClasses.McGridColumn();
            this.mcGridColumn30 = new Enterprise.Controls.DerivedClasses.McGridColumn();
            this.mcGridColumn31 = new Enterprise.Controls.DerivedClasses.McGridColumn();
            this.mcGridColumn32 = new Enterprise.Controls.DerivedClasses.McGridColumn();
            this.mcGridColumn33 = new Enterprise.Controls.DerivedClasses.McGridColumn();
            this.mcGridColumn34 = new Enterprise.Controls.DerivedClasses.McGridColumn();
            this.mcGridColumn35 = new Enterprise.Controls.DerivedClasses.McGridColumn();
            this.mcGridColumn36 = new Enterprise.Controls.DerivedClasses.McGridColumn();
            this.mcGridColumn37 = new Enterprise.Controls.DerivedClasses.McGridColumn();
            this.mcGridColumn38 = new Enterprise.Controls.DerivedClasses.McGridColumn();
            this.mcGridColumn39 = new Enterprise.Controls.DerivedClasses.McGridColumn();
            this.mcGridColumn40 = new Enterprise.Controls.DerivedClasses.McGridColumn();
            this.mcGridColumn41 = new Enterprise.Controls.DerivedClasses.McGridColumn();
            this.mcGridColumn42 = new Enterprise.Controls.DerivedClasses.McGridColumn();
            this.mcGridColumn43 = new Enterprise.Controls.DerivedClasses.McGridColumn();
            this.mcGridColumn44 = new Enterprise.Controls.DerivedClasses.McGridColumn();
            this.mcGridColumn45 = new Enterprise.Controls.DerivedClasses.McGridColumn();
            this.mcGridColumn46 = new Enterprise.Controls.DerivedClasses.McGridColumn();
            this.mcGridColumn47 = new Enterprise.Controls.DerivedClasses.McGridColumn();
            this.mcGridColumn48 = new Enterprise.Controls.DerivedClasses.McGridColumn();
            this.mcGridColumn49 = new Enterprise.Controls.DerivedClasses.McGridColumn();
            this.mcGridColumn50 = new Enterprise.Controls.DerivedClasses.McGridColumn();
            this.mcGridColumn51 = new Enterprise.Controls.DerivedClasses.McGridColumn();
            this.mcGridColumn52 = new Enterprise.Controls.DerivedClasses.McGridColumn();
            this.mcGridColumn53 = new Enterprise.Controls.DerivedClasses.McGridColumn();
            this.mcGridColumn54 = new Enterprise.Controls.DerivedClasses.McGridColumn();
            this.layoutControlItemDocNo = new DevExpress.XtraLayout.LayoutControlItem();
            this.layoutControlItemCustomerReference = new DevExpress.XtraLayout.LayoutControlItem();
            this.layoutControlItemSalesOrder = new DevExpress.XtraLayout.LayoutControlItem();
            this.textEditSalesOrder = new Enterprise.Controls.DerivedClasses.McSearchLookUpEdit();
            this.mcGridView2 = new Enterprise.Controls.DerivedClasses.McGridView();
            this.mcGridColumn1 = new Enterprise.Controls.DerivedClasses.McGridColumn();
            this.mcGridColumn2 = new Enterprise.Controls.DerivedClasses.McGridColumn();
            this.mcGridColumn3 = new Enterprise.Controls.DerivedClasses.McGridColumn();
            this.mcGridColumn4 = new Enterprise.Controls.DerivedClasses.McGridColumn();
            this.mcGridColumn5 = new Enterprise.Controls.DerivedClasses.McGridColumn();
            this.mcGridColumn6 = new Enterprise.Controls.DerivedClasses.McGridColumn();
            this.mcGridColumn7 = new Enterprise.Controls.DerivedClasses.McGridColumn();
            this.mcGridColumn8 = new Enterprise.Controls.DerivedClasses.McGridColumn();
            this.mcGridColumn9 = new Enterprise.Controls.DerivedClasses.McGridColumn();
            this.mcGridColumn10 = new Enterprise.Controls.DerivedClasses.McGridColumn();
            this.mcGridColumn11 = new Enterprise.Controls.DerivedClasses.McGridColumn();
            this.mcGridColumn12 = new Enterprise.Controls.DerivedClasses.McGridColumn();
            this.mcGridColumn13 = new Enterprise.Controls.DerivedClasses.McGridColumn();
            this.mcGridColumn14 = new Enterprise.Controls.DerivedClasses.McGridColumn();
            this.mcGridColumn15 = new Enterprise.Controls.DerivedClasses.McGridColumn();
            this.mcGridColumn16 = new Enterprise.Controls.DerivedClasses.McGridColumn();
            this.mcGridColumn17 = new Enterprise.Controls.DerivedClasses.McGridColumn();
            this.mcGridColumn18 = new Enterprise.Controls.DerivedClasses.McGridColumn();
            this.mcGridColumn19 = new Enterprise.Controls.DerivedClasses.McGridColumn();
            this.mcGridColumn20 = new Enterprise.Controls.DerivedClasses.McGridColumn();
            this.mcGridColumn21 = new Enterprise.Controls.DerivedClasses.McGridColumn();
            this.mcGridColumn22 = new Enterprise.Controls.DerivedClasses.McGridColumn();
            this.mcGridColumn23 = new Enterprise.Controls.DerivedClasses.McGridColumn();
            this.mcGridColumn24 = new Enterprise.Controls.DerivedClasses.McGridColumn();
            this.layoutControlItemRemarks = new DevExpress.XtraLayout.LayoutControlItem();
            this.layoutControlItemReferenceDocReceiptDate = new DevExpress.XtraLayout.LayoutControlItem();
            this.layoutControlItemIsGiveDiscount = new DevExpress.XtraLayout.LayoutControlItem();
            this.layoutControlItemCashPurchaseType = new DevExpress.XtraLayout.LayoutControlItem();
            this.layoutControlItemBuyerName = new DevExpress.XtraLayout.LayoutControlItem();
            this.xctlCashReceiptDocument1 = new Enterprise.Controls.xctlCashReceiptDocument();
            this.layoutControlItemCashReceiptDoc = new DevExpress.XtraLayout.LayoutControlItem();
            this.lookUpEditPreparedBy = new DevExpress.XtraEditors.LookUpEdit();
            this.layoutControlItemPreparedBy = new DevExpress.XtraLayout.LayoutControlItem();
            this.radioGroupCreditType = new DevExpress.XtraEditors.RadioGroup();
            this.layoutControlItemCreditType = new DevExpress.XtraLayout.LayoutControlItem();
            this.radioGroupBuyerAddress = new DevExpress.XtraEditors.RadioGroup();
            this.layoutControlItemBuyerAddresses = new DevExpress.XtraLayout.LayoutControlItem();
            this.mcSearchLookUpEditPRNo = new Enterprise.Controls.DerivedClasses.McSearchLookUpEdit();
            this.xpDataViewPRHeader = new Enterprise.Controls.InheritedControls.XPDataView();
            this.mcGridView1 = new Enterprise.Controls.DerivedClasses.McGridView();
            this.colPRNo = new Enterprise.Controls.DerivedClasses.McGridColumn();
            this.colTransactionDate = new Enterprise.Controls.DerivedClasses.McGridColumn();
            this.colPurchaseRequestId = new Enterprise.Controls.DerivedClasses.McGridColumn();
            this.colDocumentId = new Enterprise.Controls.DerivedClasses.McGridColumn();
            this.colPRStatus = new Enterprise.Controls.DerivedClasses.McGridColumn();
            this.colRequiredDate = new Enterprise.Controls.DerivedClasses.McGridColumn();
            this.colRemarks = new Enterprise.Controls.DerivedClasses.McGridColumn();
            this.layoutControlItemPRNo = new DevExpress.XtraLayout.LayoutControlItem();
            this.xpDataViewCostCenter = new Enterprise.Controls.InheritedControls.XPDataView();
            this.layoutControlItemCostCenter = new DevExpress.XtraLayout.LayoutControlItem();
            this.lookUpEditCostCenter = new Enterprise.Controls.DerivedClasses.McSearchLookUpEdit();
            this.mcGridView4 = new Enterprise.Controls.DerivedClasses.McGridView();
            this.colCostCenterId = new Enterprise.Controls.DerivedClasses.McGridColumn();
            this.colCostCenterName = new Enterprise.Controls.DerivedClasses.McGridColumn();
            this.layoutControlItemJobOrder = new DevExpress.XtraLayout.LayoutControlItem();
            this.mcSearchLookUpEditJobOrder = new Enterprise.Controls.DerivedClasses.McSearchLookUpEdit();
            this.xpDataViewJobOrder = new Enterprise.Controls.InheritedControls.XPDataView();
            this.mcGridViewJobOrder = new Enterprise.Controls.DerivedClasses.McGridView();
            this.colJobOrderId = new Enterprise.Controls.DerivedClasses.McGridColumn();
            this.mcGridColumn57 = new Enterprise.Controls.DerivedClasses.McGridColumn();
            this.mcGridColumn58 = new Enterprise.Controls.DerivedClasses.McGridColumn();
            this.mcGridColumn59 = new Enterprise.Controls.DerivedClasses.McGridColumn();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControl)).BeginInit();
            this.layoutControl.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.Root)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.xpDataViewCustomer1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.xpDataViewSalesOrderHeaderView)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.xpDataViewSalesPersons)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.enterpriseDataset)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItemEntityType)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItemPersonnel)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lookUpEditPersonnel.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItemReferenceDoc)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.textEditReferenceDoc.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItemAddress)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.textEditAddress.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItemDueDate)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dateEditDueDate.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dateEditDueDate.Properties.CalendarTimeProperties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItemIsDonotUpdateInventory)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.checkEditDonotUpdateInventory.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItemSalesman)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lookUpEditSalesman.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridView2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItemSalesDocNo)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lookUpEditSalesDocNo.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.xpDataViewSalesHeader)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.mcSearchLookUpEdit1View)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.documentInfoViewBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItemSoldto)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lookUpEditCustomer.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridView3)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.xpDataViewDRHeader)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItemPaymentTerms)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.spinEditPaymentTerms.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.textEditBuyerName.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.radioGroupCashPurchaseWithReceipt.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.checkEditIsGivediscount.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dateEditBuyerReferenceDocReceiptDate.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dateEditBuyerReferenceDocReceiptDate.Properties.CalendarTimeProperties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dateEditTransactionDate.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dateEditTransactionDate.Properties.CalendarTimeProperties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.checkEditSalesIsCredit.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.textEditDocNo.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.textEditCustomerReferenceDoc.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.textEditRemarks.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItemTransactionDate)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItemIsSalesCredit)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItemDRNo)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.searchLookUpEditDRNo.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.mcGridView3)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItemDocNo)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItemCustomerReference)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItemSalesOrder)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.textEditSalesOrder.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.mcGridView2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItemRemarks)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItemReferenceDocReceiptDate)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItemIsGiveDiscount)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItemCashPurchaseType)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItemBuyerName)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItemCashReceiptDoc)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lookUpEditPreparedBy.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItemPreparedBy)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.radioGroupCreditType.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItemCreditType)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.radioGroupBuyerAddress.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItemBuyerAddresses)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.mcSearchLookUpEditPRNo.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.xpDataViewPRHeader)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.mcGridView1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItemPRNo)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.xpDataViewCostCenter)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItemCostCenter)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lookUpEditCostCenter.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.mcGridView4)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItemJobOrder)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.mcSearchLookUpEditJobOrder.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.xpDataViewJobOrder)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.mcGridViewJobOrder)).BeginInit();
            this.SuspendLayout();
            // 
            // layoutControl
            // 
            this.layoutControl.Controls.Add(this.mcSearchLookUpEditPRNo);
            this.layoutControl.Controls.Add(this.radioGroupBuyerAddress);
            this.layoutControl.Controls.Add(this.radioGroupCreditType);
            this.layoutControl.Controls.Add(this.lookUpEditPreparedBy);
            this.layoutControl.Controls.Add(this.xctlCashReceiptDocument1);
            this.layoutControl.Controls.Add(this.textEditBuyerName);
            this.layoutControl.Controls.Add(this.radioGroupCashPurchaseWithReceipt);
            this.layoutControl.Controls.Add(this.checkEditIsGivediscount);
            this.layoutControl.Controls.Add(this.spinEditPaymentTerms);
            this.layoutControl.Controls.Add(this.dateEditBuyerReferenceDocReceiptDate);
            this.layoutControl.Controls.Add(this.lookUpEditCustomer);
            this.layoutControl.Controls.Add(this.lookUpEditSalesman);
            this.layoutControl.Controls.Add(this.checkEditDonotUpdateInventory);
            this.layoutControl.Controls.Add(this.dateEditDueDate);
            this.layoutControl.Controls.Add(this.dateEditTransactionDate);
            this.layoutControl.Controls.Add(this.textEditAddress);
            this.layoutControl.Controls.Add(this.textEditReferenceDoc);
            this.layoutControl.Controls.Add(this.lookUpEditPersonnel);
            this.layoutControl.Controls.Add(this.checkEditSalesIsCredit);
            this.layoutControl.Controls.Add(this.textEditDocNo);
            this.layoutControl.Controls.Add(this.xctEntityType1);
            this.layoutControl.Controls.Add(this.textEditCustomerReferenceDoc);
            this.layoutControl.Controls.Add(this.textEditRemarks);
            this.layoutControl.Controls.Add(this.lookUpEditSalesDocNo);
            this.layoutControl.Controls.Add(this.textEditSalesOrder);
            this.layoutControl.Controls.Add(this.searchLookUpEditDRNo);
            this.layoutControl.Controls.Add(this.lookUpEditCostCenter);
            this.layoutControl.Controls.Add(this.mcSearchLookUpEditJobOrder);
            this.layoutControl.HiddenItems.AddRange(new DevExpress.XtraLayout.BaseLayoutItem[] {
            this.layoutControlItemPersonnel,
            this.layoutControlItemAddress,
            this.layoutControlItemSalesman,
            this.layoutControlItemSoldto,
            this.layoutControlItemDueDate,
            this.layoutControlItemReferenceDoc,
            this.layoutControlItemPaymentTerms});
            this.layoutControl.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.layoutControl.OptionsCustomizationForm.DesignTimeCustomizationFormPositionAndSize = new System.Drawing.Rectangle(1094, 292, 650, 400);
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
            this.layoutControl.Size = new System.Drawing.Size(1123, 260);
            this.layoutControl.PopupMenuShowing += new DevExpress.XtraLayout.PopupMenuShowingEventHandler(this.layoutControl_PopupMenuShowing);
            // 
            // Root
            // 
            this.Root.Items.AddRange(new DevExpress.XtraLayout.BaseLayoutItem[] {
            this.layoutControlItemEntityType,
            this.layoutControlItemTransactionDate,
            this.layoutControlItemIsSalesCredit,
            this.layoutControlItemDRNo,
            this.layoutControlItemDocNo,
            this.layoutControlItemCustomerReference,
            this.layoutControlItemSalesOrder,
            this.layoutControlItemRemarks,
            this.layoutControlItemReferenceDocReceiptDate,
            this.layoutControlItemIsGiveDiscount,
            this.layoutControlItemCashPurchaseType,
            this.layoutControlItemBuyerName,
            this.layoutControlItemSalesDocNo,
            this.layoutControlItemPreparedBy,
            this.layoutControlItemCreditType,
            this.layoutControlItemBuyerAddresses,
            this.layoutControlItemPRNo,
            this.layoutControlItemCostCenter,
            this.layoutControlItemJobOrder,
            this.layoutControlItemCashReceiptDoc,
            this.layoutControlItemIsDonotUpdateInventory});
            this.Root.Size = new System.Drawing.Size(1123, 260);
            // 
            // xpDataViewCustomer1
            // 
            this.xpDataViewCustomer1.Properties.AddRange(new DevExpress.Xpo.DataViewProperty[] {
            new DevExpress.Xpo.DataViewProperty("CustomerId", typeof(int)),
            new DevExpress.Xpo.DataViewProperty("CustomerName", typeof(string))});
            this.xpDataViewCustomer1.WhereClause = null;
            // 
            // xctEntityType1
            // 
            this.xctEntityType1.Appearance.BackColor = System.Drawing.Color.Gainsboro;
            this.xctEntityType1.Appearance.Options.UseBackColor = true;
            this.xctEntityType1.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.xctEntityType1.BranchId = null;
            this.xctEntityType1.BranchIdColumn = null;
            this.xctEntityType1.ClientId = null;
            this.xctEntityType1.ContactId = null;
            this.xctEntityType1.Cursor = System.Windows.Forms.Cursors.SizeAll;
            this.xctEntityType1.CustomerId = null;
            this.xctEntityType1.CustomerName = null;
            this.xctEntityType1.DateColumn = null;
            this.xctEntityType1.DepartmentId = null;
            this.xctEntityType1.DesignModeActive = false;
            this.xctEntityType1.DivisionId = null;
            this.xctEntityType1.EndDate = new System.DateTime(((long)(0)));
            this.xctEntityType1.IsBranch = false;
            this.xctEntityType1.IsClient = false;
            this.xctEntityType1.IsContact = false;
            this.xctEntityType1.IsCustomer = false;
            this.xctEntityType1.IsDepartment = false;
            this.xctEntityType1.IsDivision = false;
            this.xctEntityType1.IsDoNotRestoreLayout = false;
            this.xctEntityType1.IsInCustomization = false;
            this.xctEntityType1.IsMember = false;
            this.xctEntityType1.IsPersonnel = false;
            this.xctEntityType1.IsProvider = false;
            this.xctEntityType1.IsRestoreFromCommon = false;
            this.xctEntityType1.IsSaveToCommon = false;
            this.xctEntityType1.IsSection = false;
            this.xctEntityType1.IsSelected = false;
            this.xctEntityType1.IsSubsidiary = false;
            this.xctEntityType1.Location = new System.Drawing.Point(12, 12);
            this.xctEntityType1.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.xctEntityType1.MemberId = null;
            this.xctEntityType1.Name = "xctEntityType1";
            this.xctEntityType1.ParentFormName = null;
            this.xctEntityType1.PersonnelId = null;
            this.xctEntityType1.ProviderId = null;
            this.xctEntityType1.SectionId = null;
            this.xctEntityType1.SelectedHostBranchIds = null;
            this.xctEntityType1.Session = null;
            this.xctEntityType1.Size = new System.Drawing.Size(547, 86);
            this.xctEntityType1.StartDate = new System.DateTime(((long)(0)));
            this.xctEntityType1.strAND = null;
            this.xctEntityType1.strRange = null;
            this.xctEntityType1.strWhere = null;
            this.xctEntityType1.SubsidiaryAccountId = null;
            this.xctEntityType1.TabIndex = 18;
            this.xctEntityType1.VoucherHeaderName = null;
            this.xctEntityType1.WhereClause = null;
            this.xctEntityType1.XML_LayoutPath = null;
            this.xctEntityType1.OnCustomerSelectedEvent += new Enterprise.Controls.xctlEntityType.OnCustomerSelectedEventHandler(this.xctlNameType1_OnCustomerSelectedEvent);
            this.xctEntityType1.OnContactSelectedEvent += new Enterprise.Controls.xctlEntityType.OnContactSelectedEventHandler(this.xctlNameType1_OnContactSelectedEvent);
            this.xctEntityType1.OnPersonnelSelectedEvent += new Enterprise.Controls.xctlEntityType.OnPersonnelSelectedEventHandler(this.xctlNameType1_OnPersonnelSelectedEvent);
            this.xctEntityType1.OnProviderSelectedEvent += new Enterprise.Controls.xctlEntityType.OnProviderSelectedEventHandler(this.xctlNameType1_OnProviderSelectedEvent);
            this.xctEntityType1.OnMemberSelectedEvent += new Enterprise.Controls.xctlEntityType.OnMemberSelectedEventHandler(this.xctlNameType1_OnMemberSelectedEvent);
            this.xctEntityType1.OnBranchSelectedEvent += new Enterprise.Controls.xctlEntityType.OnBranchSelectedEventHandler(this.xctlNameType1_OnBranchSelectedEvent);
            this.xctEntityType1.OnClientSelectedEvent += new Enterprise.Controls.xctlEntityType.OnClientSelectedEventHandler(this.xctEntityType1_OnClientSelectedEvent);
            this.xctEntityType1.OnSubsidiaryAccountSelectedEvent += new Enterprise.Controls.xctlEntityType.OnSubsidiaryAccountSelectedEventHandler(this.xctlNameType1_OnSubsidiaryAccountSelectedEvent);
            this.xctEntityType1.OnEntityTypeChangedEvent += new Enterprise.Controls.xctlEntityType.OnEntityTypeChangedEventHandler(this.xctlNameType1_OnEntityTypeChangedEvent);
            this.xctEntityType1.Load += new System.EventHandler(this.xctEntityType1_Load);
            // 
            // xpDataViewSalesOrderHeaderView
            // 
            this.xpDataViewSalesOrderHeaderView.Properties.AddRange(new DevExpress.Xpo.DataViewProperty[] {
            new DevExpress.Xpo.DataViewProperty("SalesOrderId", typeof(int)),
            new DevExpress.Xpo.DataViewProperty("DocumentId", typeof(int)),
            new DevExpress.Xpo.DataViewProperty("CustomerId", typeof(int)),
            new DevExpress.Xpo.DataViewProperty("TransactionLogId", typeof(int)),
            new DevExpress.Xpo.DataViewProperty("HostBranchId", typeof(System.Nullable<int>)),
            new DevExpress.Xpo.DataViewProperty("ReferenceDoc", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("TransactionDate", typeof(System.DateTime)),
            new DevExpress.Xpo.DataViewProperty("GrossAmount", typeof(decimal)),
            new DevExpress.Xpo.DataViewProperty("TotalDiscount", typeof(decimal)),
            new DevExpress.Xpo.DataViewProperty("NetAmount", typeof(decimal)),
            new DevExpress.Xpo.DataViewProperty("SellerId", typeof(int)),
            new DevExpress.Xpo.DataViewProperty("SellerEmpId", typeof(int)),
            new DevExpress.Xpo.DataViewProperty("IsCancelled", typeof(bool)),
            new DevExpress.Xpo.DataViewProperty("TransactionId", typeof(int)),
            new DevExpress.Xpo.DataViewProperty("SalesHeaderId", typeof(int)),
            new DevExpress.Xpo.DataViewProperty("ProviderId", typeof(System.Nullable<int>)),
            new DevExpress.Xpo.DataViewProperty("PersonnelId", typeof(System.Nullable<int>)),
            new DevExpress.Xpo.DataViewProperty("ContactId", typeof(System.Nullable<int>)),
            new DevExpress.Xpo.DataViewProperty("MemberId", typeof(System.Nullable<int>)),
            new DevExpress.Xpo.DataViewProperty("BranchId", typeof(System.Nullable<int>)),
            new DevExpress.Xpo.DataViewProperty("BranchCode", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("BranchName", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("SalesPerson", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("SONo", typeof(string))});
            this.xpDataViewSalesOrderHeaderView.Sorting.AddRange(new DevExpress.Xpo.SortProperty[] {
            new DevExpress.Xpo.SortProperty("[SalesOrderId]", DevExpress.Xpo.DB.SortingDirection.Descending)});
            // 
            // xpDataViewSalesPersons
            // 
            this.xpDataViewSalesPersons.Properties.AddRange(new DevExpress.Xpo.DataViewProperty[] {
            new DevExpress.Xpo.DataViewProperty("SellerId", typeof(int)),
            new DevExpress.Xpo.DataViewProperty("PersonnelId", typeof(int)),
            new DevExpress.Xpo.DataViewProperty("PersonName", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("NickName", typeof(string))});
            // 
            // documentInfoViewTableAdapter
            // 
            this.documentInfoViewTableAdapter.ClearBeforeFill = false;
            // 
            // enterpriseDataset
            // 
            this.enterpriseDataset.DataSetName = "EnterpriseDataset";
            this.enterpriseDataset.EnforceConstraints = false;
            this.enterpriseDataset.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // layoutControlItemEntityType
            // 
            this.layoutControlItemEntityType.Control = this.xctEntityType1;
            this.layoutControlItemEntityType.CustomizationFormText = "EntityType";
            this.layoutControlItemEntityType.Location = new System.Drawing.Point(0, 0);
            this.layoutControlItemEntityType.Name = "layoutControlItemEntityType";
            this.layoutControlItemEntityType.Size = new System.Drawing.Size(551, 90);
            this.layoutControlItemEntityType.TextVisible = false;
            // 
            // layoutControlItemPersonnel
            // 
            this.layoutControlItemPersonnel.Control = this.lookUpEditPersonnel;
            this.layoutControlItemPersonnel.Location = new System.Drawing.Point(0, 124);
            this.layoutControlItemPersonnel.Name = "layoutControlItemPersonnel";
            this.layoutControlItemPersonnel.Size = new System.Drawing.Size(911, 34);
            this.layoutControlItemPersonnel.Text = "Personnel";
            this.layoutControlItemPersonnel.TextSize = new System.Drawing.Size(120, 13);
            // 
            // lookUpEditPersonnel
            // 
            this.lookUpEditPersonnel.Location = new System.Drawing.Point(98, 96);
            this.lookUpEditPersonnel.Name = "lookUpEditPersonnel";
            this.lookUpEditPersonnel.Properties.Appearance.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(224)))), ((int)(((byte)(192)))));
            this.lookUpEditPersonnel.Properties.Appearance.Font = new System.Drawing.Font("Tahoma", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lookUpEditPersonnel.Properties.Appearance.Options.UseBackColor = true;
            this.lookUpEditPersonnel.Properties.Appearance.Options.UseFont = true;
            this.lookUpEditPersonnel.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.lookUpEditPersonnel.Properties.Columns.AddRange(new DevExpress.XtraEditors.Controls.LookUpColumnInfo[] {
            new DevExpress.XtraEditors.Controls.LookUpColumnInfo("LastName", "Last Name", 111, DevExpress.Utils.FormatType.None, "", true, DevExpress.Utils.HorzAlignment.Near, DevExpress.Data.ColumnSortOrder.None, DevExpress.Utils.DefaultBoolean.Default),
            new DevExpress.XtraEditors.Controls.LookUpColumnInfo("FirstName", "First Name", 114, DevExpress.Utils.FormatType.None, "", true, DevExpress.Utils.HorzAlignment.Near, DevExpress.Data.ColumnSortOrder.None, DevExpress.Utils.DefaultBoolean.Default),
            new DevExpress.XtraEditors.Controls.LookUpColumnInfo("MiddleName", "Middle Name", 135, DevExpress.Utils.FormatType.None, "", true, DevExpress.Utils.HorzAlignment.Near, DevExpress.Data.ColumnSortOrder.None, DevExpress.Utils.DefaultBoolean.Default)});
            this.lookUpEditPersonnel.Properties.DisplayMember = "FirstName";
            this.lookUpEditPersonnel.Properties.NullText = "";
            this.lookUpEditPersonnel.Properties.ValueMember = "PersonnelId";
            this.lookUpEditPersonnel.Size = new System.Drawing.Size(821, 30);
            this.lookUpEditPersonnel.StyleController = this.layoutControl;
            this.lookUpEditPersonnel.TabIndex = 11;
            // 
            // layoutControlItemReferenceDoc
            // 
            this.layoutControlItemReferenceDoc.Control = this.textEditReferenceDoc;
            this.layoutControlItemReferenceDoc.Location = new System.Drawing.Point(0, 66);
            this.layoutControlItemReferenceDoc.Name = "layoutControlItemReferenceDoc";
            this.layoutControlItemReferenceDoc.Size = new System.Drawing.Size(345, 30);
            this.layoutControlItemReferenceDoc.Text = "Reference Doc";
            this.layoutControlItemReferenceDoc.TextSize = new System.Drawing.Size(120, 13);
            // 
            // textEditReferenceDoc
            // 
            this.textEditReferenceDoc.Location = new System.Drawing.Point(160, 78);
            this.textEditReferenceDoc.Name = "textEditReferenceDoc";
            this.textEditReferenceDoc.Properties.Appearance.BackColor = System.Drawing.SystemColors.Control;
            this.textEditReferenceDoc.Properties.Appearance.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textEditReferenceDoc.Properties.Appearance.Options.UseBackColor = true;
            this.textEditReferenceDoc.Properties.Appearance.Options.UseFont = true;
            this.textEditReferenceDoc.Size = new System.Drawing.Size(193, 26);
            this.textEditReferenceDoc.StyleController = this.layoutControl;
            this.textEditReferenceDoc.TabIndex = 8;
            this.textEditReferenceDoc.ParseEditValue += new DevExpress.XtraEditors.Controls.ConvertEditValueEventHandler(this.textEditReferenceDoc_ParseEditValue);
            // 
            // layoutControlItemAddress
            // 
            this.layoutControlItemAddress.Control = this.textEditAddress;
            this.layoutControlItemAddress.CustomizationFormText = "Address";
            this.layoutControlItemAddress.Location = new System.Drawing.Point(0, 124);
            this.layoutControlItemAddress.Name = "layoutControlItemAddress";
            this.layoutControlItemAddress.Size = new System.Drawing.Size(911, 30);
            this.layoutControlItemAddress.Text = "Address";
            this.layoutControlItemAddress.TextSize = new System.Drawing.Size(120, 13);
            // 
            // textEditAddress
            // 
            this.textEditAddress.EditValue = "";
            this.textEditAddress.Location = new System.Drawing.Point(98, 36);
            this.textEditAddress.Name = "textEditAddress";
            this.textEditAddress.Properties.Appearance.BackColor = System.Drawing.SystemColors.Control;
            this.textEditAddress.Properties.Appearance.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textEditAddress.Properties.Appearance.Options.UseBackColor = true;
            this.textEditAddress.Properties.Appearance.Options.UseFont = true;
            this.textEditAddress.Size = new System.Drawing.Size(821, 26);
            this.textEditAddress.StyleController = this.layoutControl;
            this.textEditAddress.TabIndex = 6;
            // 
            // layoutControlItemDueDate
            // 
            this.layoutControlItemDueDate.Control = this.dateEditDueDate;
            this.layoutControlItemDueDate.CustomizationFormText = "DueDate";
            this.layoutControlItemDueDate.Location = new System.Drawing.Point(0, 124);
            this.layoutControlItemDueDate.Name = "layoutControlItemDueDate";
            this.layoutControlItemDueDate.Size = new System.Drawing.Size(928, 132);
            this.layoutControlItemDueDate.Text = "DueDate";
            this.layoutControlItemDueDate.TextSize = new System.Drawing.Size(120, 13);
            // 
            // dateEditDueDate
            // 
            this.dateEditDueDate.EditValue = null;
            this.dateEditDueDate.Enabled = false;
            this.dateEditDueDate.Location = new System.Drawing.Point(98, 136);
            this.dateEditDueDate.Name = "dateEditDueDate";
            this.dateEditDueDate.Properties.Appearance.BackColor = System.Drawing.SystemColors.Control;
            this.dateEditDueDate.Properties.Appearance.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dateEditDueDate.Properties.Appearance.Options.UseBackColor = true;
            this.dateEditDueDate.Properties.Appearance.Options.UseFont = true;
            this.dateEditDueDate.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.dateEditDueDate.Properties.CalendarTimeProperties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton()});
            this.dateEditDueDate.Size = new System.Drawing.Size(838, 26);
            this.dateEditDueDate.StyleController = this.layoutControl;
            this.dateEditDueDate.TabIndex = 10;
            this.dateEditDueDate.ParseEditValue += new DevExpress.XtraEditors.Controls.ConvertEditValueEventHandler(this.dateEditDueDate_ParseEditValue);
            // 
            // layoutControlItemIsDonotUpdateInventory
            // 
            this.layoutControlItemIsDonotUpdateInventory.Control = this.checkEditDonotUpdateInventory;
            this.layoutControlItemIsDonotUpdateInventory.CustomizationFormText = "IsDonotUpdateInventory";
            this.layoutControlItemIsDonotUpdateInventory.Location = new System.Drawing.Point(769, 60);
            this.layoutControlItemIsDonotUpdateInventory.Name = "layoutControlItemIsDonotUpdateInventory";
            this.layoutControlItemIsDonotUpdateInventory.Size = new System.Drawing.Size(334, 30);
            this.layoutControlItemIsDonotUpdateInventory.TextVisible = false;
            // 
            // checkEditDonotUpdateInventory
            // 
            this.checkEditDonotUpdateInventory.Location = new System.Drawing.Point(781, 72);
            this.checkEditDonotUpdateInventory.Name = "checkEditDonotUpdateInventory";
            this.checkEditDonotUpdateInventory.Properties.Appearance.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.checkEditDonotUpdateInventory.Properties.Appearance.Options.UseFont = true;
            this.checkEditDonotUpdateInventory.Properties.Caption = "Do Not Update Inventory";
            this.checkEditDonotUpdateInventory.Size = new System.Drawing.Size(330, 24);
            this.checkEditDonotUpdateInventory.StyleController = this.layoutControl;
            this.checkEditDonotUpdateInventory.TabIndex = 13;
            this.checkEditDonotUpdateInventory.ToolTip = "Do Not Update Inventory ";
            this.checkEditDonotUpdateInventory.CheckedChanged += new System.EventHandler(this.checkEditDonotUpdateInventory_CheckedChanged);
            // 
            // layoutControlItemSalesman
            // 
            this.layoutControlItemSalesman.Control = this.lookUpEditSalesman;
            this.layoutControlItemSalesman.CustomizationFormText = "Salesman";
            this.layoutControlItemSalesman.Location = new System.Drawing.Point(0, 182);
            this.layoutControlItemSalesman.Name = "layoutControlItemSalesman";
            this.layoutControlItemSalesman.Size = new System.Drawing.Size(911, 30);
            this.layoutControlItemSalesman.Text = "Salesman";
            this.layoutControlItemSalesman.TextSize = new System.Drawing.Size(120, 13);
            this.layoutControlItemSalesman.Showing += new System.EventHandler(this.layoutControlItemSalesman_Showing);
            // 
            // lookUpEditSalesman
            // 
            this.lookUpEditSalesman.EditValue = "";
            this.lookUpEditSalesman.Location = new System.Drawing.Point(98, 178);
            this.lookUpEditSalesman.Name = "lookUpEditSalesman";
            this.lookUpEditSalesman.Properties.Appearance.BackColor = System.Drawing.SystemColors.Control;
            this.lookUpEditSalesman.Properties.Appearance.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lookUpEditSalesman.Properties.Appearance.Options.UseBackColor = true;
            this.lookUpEditSalesman.Properties.Appearance.Options.UseFont = true;
            this.lookUpEditSalesman.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.lookUpEditSalesman.Properties.DataSource = this.xpDataViewSalesPersons;
            this.lookUpEditSalesman.Properties.DisplayMember = "PersonName";
            this.lookUpEditSalesman.Properties.NullText = "";
            this.lookUpEditSalesman.Properties.PopupView = this.gridView2;
            this.lookUpEditSalesman.Properties.ValueMember = "PersonnelId";
            this.lookUpEditSalesman.Size = new System.Drawing.Size(821, 26);
            this.lookUpEditSalesman.StyleController = this.layoutControl;
            this.lookUpEditSalesman.TabIndex = 17;
            this.lookUpEditSalesman.Popup += new System.EventHandler(this.lookUpEditSalesman_Popup);
            this.lookUpEditSalesman.CloseUp += new DevExpress.XtraEditors.Controls.CloseUpEventHandler(this.lookUpEditSalesman_CloseUp);
            // 
            // gridView2
            // 
            this.gridView2.FocusRectStyle = DevExpress.XtraGrid.Views.Grid.DrawFocusRectStyle.RowFocus;
            this.gridView2.Name = "gridView2";
            this.gridView2.OptionsSelection.EnableAppearanceFocusedCell = false;
            this.gridView2.OptionsView.ShowGroupPanel = false;
            this.gridView2.PopupMenuShowing += new DevExpress.XtraGrid.Views.Grid.PopupMenuShowingEventHandler(this.gridView3_PopupMenuShowing);
            // 
            // layoutControlItemSalesDocNo
            // 
            this.layoutControlItemSalesDocNo.Control = this.lookUpEditSalesDocNo;
            this.layoutControlItemSalesDocNo.CustomizationFormText = "SalesDocNo";
            this.layoutControlItemSalesDocNo.Location = new System.Drawing.Point(654, 90);
            this.layoutControlItemSalesDocNo.Name = "layoutControlItemSalesDocNo";
            this.layoutControlItemSalesDocNo.Size = new System.Drawing.Size(449, 30);
            this.layoutControlItemSalesDocNo.Text = "SalesDocNo";
            this.layoutControlItemSalesDocNo.TextSize = new System.Drawing.Size(139, 13);
            this.layoutControlItemSalesDocNo.Showing += new System.EventHandler(this.layoutControlItemSalesDocNo_Showing);
            // 
            // lookUpEditSalesDocNo
            // 
            this.lookUpEditSalesDocNo.Location = new System.Drawing.Point(817, 102);
            this.lookUpEditSalesDocNo.Name = "lookUpEditSalesDocNo";
            this.lookUpEditSalesDocNo.Properties.Appearance.BackColor = System.Drawing.SystemColors.Control;
            this.lookUpEditSalesDocNo.Properties.Appearance.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lookUpEditSalesDocNo.Properties.Appearance.Options.UseBackColor = true;
            this.lookUpEditSalesDocNo.Properties.Appearance.Options.UseFont = true;
            this.lookUpEditSalesDocNo.Properties.AppearanceDropDown.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lookUpEditSalesDocNo.Properties.AppearanceDropDown.Options.UseFont = true;
            this.lookUpEditSalesDocNo.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.lookUpEditSalesDocNo.Properties.DataSource = this.xpDataViewSalesHeader;
            this.lookUpEditSalesDocNo.Properties.DisplayMember = "DocNo";
            this.lookUpEditSalesDocNo.Properties.NullText = "";
            this.lookUpEditSalesDocNo.Properties.PopupView = this.mcSearchLookUpEdit1View;
            this.lookUpEditSalesDocNo.Properties.ValueMember = "SalesHeaderId";
            this.lookUpEditSalesDocNo.Size = new System.Drawing.Size(294, 26);
            this.lookUpEditSalesDocNo.StyleController = this.layoutControl;
            this.lookUpEditSalesDocNo.TabIndex = 14;
            this.lookUpEditSalesDocNo.Popup += new System.EventHandler(this.lookUpEditSalesDocNo_Popup);
            this.lookUpEditSalesDocNo.CloseUp += new DevExpress.XtraEditors.Controls.CloseUpEventHandler(this.lookUpEditSalesDocNo_CloseUp);
            this.lookUpEditSalesDocNo.EditValueChanged += new System.EventHandler(this.lookUpEditSalesDocNo_EditValueChanged);
            this.lookUpEditSalesDocNo.EditValueChanging += new DevExpress.XtraEditors.Controls.ChangingEventHandler(this.lookUpEditSalesDocNo_EditValueChanging);
            this.lookUpEditSalesDocNo.TextChanged += new System.EventHandler(this.lookUpEditSalesDocNo_TextChanged);
            // 
            // xpDataViewSalesHeader
            // 
            this.xpDataViewSalesHeader.Properties.AddRange(new DevExpress.Xpo.DataViewProperty[] {
            new DevExpress.Xpo.DataViewProperty("SalesHeaderId", typeof(int)),
            new DevExpress.Xpo.DataViewProperty("DocNo", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("NameOfBuyer", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("TransactionDate", typeof(System.DateTime))});
            this.xpDataViewSalesHeader.session = null;
            this.xpDataViewSalesHeader.ViewName = "SalesHeaderView";
            this.xpDataViewSalesHeader.WhereClause = null;
            // 
            // mcSearchLookUpEdit1View
            // 
            this.mcSearchLookUpEdit1View.Columns.AddRange(new DevExpress.XtraGrid.Columns.GridColumn[] {
            this.mcGridColumn55,
            this.colDocNo,
            this.colNameOfBuyer,
            this.mcGridColumn56});
            this.mcSearchLookUpEdit1View.FocusRectStyle = DevExpress.XtraGrid.Views.Grid.DrawFocusRectStyle.RowFocus;
            this.mcSearchLookUpEdit1View.GridViewVisibleWidth = 0;
            this.mcSearchLookUpEdit1View.IsLandscape = false;
            this.mcSearchLookUpEdit1View.IsLayoutChanged = false;
            this.mcSearchLookUpEdit1View.Name = "mcSearchLookUpEdit1View";
            this.mcSearchLookUpEdit1View.OptionsSelection.EnableAppearanceFocusedCell = false;
            this.mcSearchLookUpEdit1View.OptionsView.ShowGroupPanel = false;
            this.mcSearchLookUpEdit1View.ParentFormName = null;
            this.mcSearchLookUpEdit1View.ReportName = null;
            this.mcSearchLookUpEdit1View.session = null;
            this.mcSearchLookUpEdit1View.SourceViewName = null;
            this.mcSearchLookUpEdit1View.ViewSubTitle = null;
            this.mcSearchLookUpEdit1View.ViewTitle = null;
            this.mcSearchLookUpEdit1View.XMLGridLayoutPath = null;
            // 
            // mcGridColumn55
            // 
            this.mcGridColumn55.AccessRoleIds = null;
            this.mcGridColumn55.ColumnWidthRate = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.mcGridColumn55.FieldName = "SalesHeaderId";
            this.mcGridColumn55.IsVariableDisplayFormat = false;
            this.mcGridColumn55.Name = "mcGridColumn55";
            // 
            // colDocNo
            // 
            this.colDocNo.AccessRoleIds = null;
            this.colDocNo.ColumnWidthRate = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.colDocNo.FieldName = "DocNo";
            this.colDocNo.IsVariableDisplayFormat = false;
            this.colDocNo.Name = "colDocNo";
            this.colDocNo.Visible = true;
            this.colDocNo.VisibleIndex = 0;
            this.colDocNo.Width = 126;
            // 
            // colNameOfBuyer
            // 
            this.colNameOfBuyer.AccessRoleIds = null;
            this.colNameOfBuyer.ColumnWidthRate = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.colNameOfBuyer.FieldName = "NameOfBuyer";
            this.colNameOfBuyer.IsVariableDisplayFormat = false;
            this.colNameOfBuyer.Name = "colNameOfBuyer";
            this.colNameOfBuyer.Visible = true;
            this.colNameOfBuyer.VisibleIndex = 1;
            this.colNameOfBuyer.Width = 466;
            // 
            // mcGridColumn56
            // 
            this.mcGridColumn56.AccessRoleIds = null;
            this.mcGridColumn56.ColumnWidthRate = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.mcGridColumn56.FieldName = "TransactionDate";
            this.mcGridColumn56.IsVariableDisplayFormat = false;
            this.mcGridColumn56.Name = "mcGridColumn56";
            this.mcGridColumn56.Visible = true;
            this.mcGridColumn56.VisibleIndex = 2;
            this.mcGridColumn56.Width = 469;
            // 
            // documentInfoViewBindingSource
            // 
            this.documentInfoViewBindingSource.DataMember = "DocumentInfoView";
            // 
            // layoutControlItemSoldto
            // 
            this.layoutControlItemSoldto.Control = this.lookUpEditCustomer;
            this.layoutControlItemSoldto.CustomizationFormText = "Customer";
            this.layoutControlItemSoldto.Location = new System.Drawing.Point(0, 182);
            this.layoutControlItemSoldto.Name = "layoutControlItemSoldto";
            this.layoutControlItemSoldto.Size = new System.Drawing.Size(928, 74);
            this.layoutControlItemSoldto.Text = "Customer";
            this.layoutControlItemSoldto.TextSize = new System.Drawing.Size(120, 13);
            this.layoutControlItemSoldto.Showing += new System.EventHandler(this.layoutControlItemSoldto_Showing);
            // 
            // lookUpEditCustomer
            // 
            this.lookUpEditCustomer.Location = new System.Drawing.Point(98, 194);
            this.lookUpEditCustomer.Name = "lookUpEditCustomer";
            this.lookUpEditCustomer.Properties.Appearance.BackColor = System.Drawing.Color.Transparent;
            this.lookUpEditCustomer.Properties.Appearance.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lookUpEditCustomer.Properties.Appearance.Options.UseBackColor = true;
            this.lookUpEditCustomer.Properties.Appearance.Options.UseFont = true;
            this.lookUpEditCustomer.Properties.AppearanceDropDown.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lookUpEditCustomer.Properties.AppearanceDropDown.Options.UseFont = true;
            this.lookUpEditCustomer.Properties.BestFitMode = DevExpress.XtraEditors.Controls.BestFitMode.BestFitResizePopup;
            this.lookUpEditCustomer.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.lookUpEditCustomer.Properties.DataSource = this.xpDataViewCustomer1;
            this.lookUpEditCustomer.Properties.DisplayMember = "CustomerName";
            this.lookUpEditCustomer.Properties.NullText = "";
            this.lookUpEditCustomer.Properties.PopupView = this.gridView3;
            this.lookUpEditCustomer.Properties.ValueMember = "CustomerId";
            this.lookUpEditCustomer.Properties.CloseUp += new DevExpress.XtraEditors.Controls.CloseUpEventHandler(this.lookUpEditCustomer_Properties_CloseUp);
            this.lookUpEditCustomer.Properties.EditValueChanged += new System.EventHandler(this.lookUpEditCustomer_EditValueChanged);
            this.lookUpEditCustomer.Size = new System.Drawing.Size(838, 26);
            this.lookUpEditCustomer.StyleController = this.layoutControl;
            this.lookUpEditCustomer.TabIndex = 4;
            this.lookUpEditCustomer.Popup += new System.EventHandler(this.lookUpEditCustomer_Popup);
            this.lookUpEditCustomer.EditValueChanged += new System.EventHandler(this.lookUpEditCustomer_EditValueChanged);
            // 
            // gridView3
            // 
            this.gridView3.FocusRectStyle = DevExpress.XtraGrid.Views.Grid.DrawFocusRectStyle.RowFocus;
            this.gridView3.Name = "gridView3";
            this.gridView3.OptionsSelection.EnableAppearanceFocusedCell = false;
            this.gridView3.OptionsView.ShowGroupPanel = false;
            this.gridView3.PopupMenuShowing += new DevExpress.XtraGrid.Views.Grid.PopupMenuShowingEventHandler(this.gridView3_PopupMenuShowing);
            // 
            // xpDataViewDRHeader
            // 
            this.xpDataViewDRHeader.Properties.AddRange(new DevExpress.Xpo.DataViewProperty[] {
            new DevExpress.Xpo.DataViewProperty("DRNo", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("DeliveryId", typeof(int)),
            new DevExpress.Xpo.DataViewProperty("DocumentId", typeof(int)),
            new DevExpress.Xpo.DataViewProperty("DeliveryDate", typeof(System.DateTime)),
            new DevExpress.Xpo.DataViewProperty("PersonnelId", typeof(int)),
            new DevExpress.Xpo.DataViewProperty("ContactId", typeof(int)),
            new DevExpress.Xpo.DataViewProperty("ProviderId", typeof(int)),
            new DevExpress.Xpo.DataViewProperty("CustomerId", typeof(int)),
            new DevExpress.Xpo.DataViewProperty("DocCode", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("TransactionDate", typeof(System.DateTime)),
            new DevExpress.Xpo.DataViewProperty("IsDelivered", typeof(bool)),
            new DevExpress.Xpo.DataViewProperty("IsInTransit", typeof(bool)),
            new DevExpress.Xpo.DataViewProperty("BranchName", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("BranchAddress", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("DRType", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("ContactPersonName", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("ContactPersonTitle", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("IsCancelled", typeof(bool)),
            new DevExpress.Xpo.DataViewProperty("ReferenceDoc", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("ReferenceDoc2", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("BranchId", typeof(System.Nullable<int>)),
            new DevExpress.Xpo.DataViewProperty("ProviderName", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("CustomerName", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("PersonName", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("ContactName", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("MemberName", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("BranchCode", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("HostBranchId", typeof(int)),
            new DevExpress.Xpo.DataViewProperty("TotalAmount", typeof(decimal)),
            new DevExpress.Xpo.DataViewProperty("TotalQuantity", typeof(int)),
            new DevExpress.Xpo.DataViewProperty("IssuanceTypeId", typeof(int))});
            this.xpDataViewDRHeader.Sorting.AddRange(new DevExpress.Xpo.SortProperty[] {
            new DevExpress.Xpo.SortProperty("[DRNo]", DevExpress.Xpo.DB.SortingDirection.Descending)});
            // 
            // layoutControlItemPaymentTerms
            // 
            this.layoutControlItemPaymentTerms.AppearanceItemCaption.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.layoutControlItemPaymentTerms.AppearanceItemCaption.Options.UseFont = true;
            this.layoutControlItemPaymentTerms.Control = this.spinEditPaymentTerms;
            this.layoutControlItemPaymentTerms.CustomizationFormText = "PaymentTerms";
            this.layoutControlItemPaymentTerms.Enabled = false;
            this.layoutControlItemPaymentTerms.Location = new System.Drawing.Point(682, 96);
            this.layoutControlItemPaymentTerms.Name = "layoutControlItemPaymentTerms";
            this.layoutControlItemPaymentTerms.Size = new System.Drawing.Size(302, 33);
            this.layoutControlItemPaymentTerms.Text = "Payment Terms";
            this.layoutControlItemPaymentTerms.TextLocation = DevExpress.Utils.Locations.Left;
            this.layoutControlItemPaymentTerms.TextSize = new System.Drawing.Size(136, 20);
            // 
            // spinEditPaymentTerms
            // 
            this.spinEditPaymentTerms.EditValue = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.spinEditPaymentTerms.Location = new System.Drawing.Point(842, 108);
            this.spinEditPaymentTerms.Name = "spinEditPaymentTerms";
            this.spinEditPaymentTerms.Properties.Appearance.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.spinEditPaymentTerms.Properties.Appearance.Options.UseFont = true;
            this.spinEditPaymentTerms.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.spinEditPaymentTerms.Size = new System.Drawing.Size(150, 26);
            this.spinEditPaymentTerms.StyleController = this.layoutControl;
            this.spinEditPaymentTerms.TabIndex = 23;
            // 
            // textEditBuyerName
            // 
            this.textEditBuyerName.Location = new System.Drawing.Point(163, 102);
            this.textEditBuyerName.Name = "textEditBuyerName";
            this.textEditBuyerName.Properties.Appearance.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textEditBuyerName.Properties.Appearance.Options.UseFont = true;
            this.textEditBuyerName.Size = new System.Drawing.Size(171, 26);
            this.textEditBuyerName.StyleController = this.layoutControl;
            this.textEditBuyerName.TabIndex = 26;
            // 
            // radioGroupCashPurchaseWithReceipt
            // 
            this.radioGroupCashPurchaseWithReceipt.Location = new System.Drawing.Point(318, 162);
            this.radioGroupCashPurchaseWithReceipt.Name = "radioGroupCashPurchaseWithReceipt";
            this.radioGroupCashPurchaseWithReceipt.Properties.Items.AddRange(new DevExpress.XtraEditors.Controls.RadioGroupItem[] {
            new DevExpress.XtraEditors.Controls.RadioGroupItem(true, "w/ BIR Receipt", true, null, "WithReceipt"),
            new DevExpress.XtraEditors.Controls.RadioGroupItem(false, "w/o BIR Receipt", true, null, "WithoutReceipt")});
            this.radioGroupCashPurchaseWithReceipt.Size = new System.Drawing.Size(64, 86);
            this.radioGroupCashPurchaseWithReceipt.StyleController = this.layoutControl;
            this.radioGroupCashPurchaseWithReceipt.TabIndex = 25;
            this.radioGroupCashPurchaseWithReceipt.SelectedIndexChanged += new System.EventHandler(this.radioGroupCashPurchaseWithReceipt_SelectedIndexChanged);
            this.radioGroupCashPurchaseWithReceipt.EditValueChanged += new System.EventHandler(this.radioGroupCashPurchaseWithReceipt_EditValueChanged);
            // 
            // checkEditIsGivediscount
            // 
            this.checkEditIsGivediscount.Location = new System.Drawing.Point(608, 162);
            this.checkEditIsGivediscount.Name = "checkEditIsGivediscount";
            this.checkEditIsGivediscount.Properties.Caption = "Give Discount";
            this.checkEditIsGivediscount.Size = new System.Drawing.Size(98, 20);
            this.checkEditIsGivediscount.StyleController = this.layoutControl;
            this.checkEditIsGivediscount.TabIndex = 24;
            this.checkEditIsGivediscount.CheckedChanged += new System.EventHandler(this.checkEditIsGivediscount_CheckedChanged);
            // 
            // dateEditBuyerReferenceDocReceiptDate
            // 
            this.dateEditBuyerReferenceDocReceiptDate.EditValue = null;
            this.dateEditBuyerReferenceDocReceiptDate.Location = new System.Drawing.Point(861, 162);
            this.dateEditBuyerReferenceDocReceiptDate.Name = "dateEditBuyerReferenceDocReceiptDate";
            this.dateEditBuyerReferenceDocReceiptDate.Properties.Appearance.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dateEditBuyerReferenceDocReceiptDate.Properties.Appearance.Options.UseFont = true;
            this.dateEditBuyerReferenceDocReceiptDate.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.dateEditBuyerReferenceDocReceiptDate.Properties.CalendarTimeProperties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.dateEditBuyerReferenceDocReceiptDate.Size = new System.Drawing.Size(250, 26);
            this.dateEditBuyerReferenceDocReceiptDate.StyleController = this.layoutControl;
            this.dateEditBuyerReferenceDocReceiptDate.TabIndex = 22;
            // 
            // dateEditTransactionDate
            // 
            this.dateEditTransactionDate.AllowDrop = true;
            this.dateEditTransactionDate.EditValue = null;
            this.dateEditTransactionDate.Location = new System.Drawing.Point(868, 12);
            this.dateEditTransactionDate.Name = "dateEditTransactionDate";
            this.dateEditTransactionDate.Properties.Appearance.BackColor = System.Drawing.SystemColors.Control;
            this.dateEditTransactionDate.Properties.Appearance.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dateEditTransactionDate.Properties.Appearance.Options.UseBackColor = true;
            this.dateEditTransactionDate.Properties.Appearance.Options.UseFont = true;
            this.dateEditTransactionDate.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.dateEditTransactionDate.Properties.CalendarTimeProperties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton()});
            this.dateEditTransactionDate.Size = new System.Drawing.Size(243, 26);
            this.dateEditTransactionDate.StyleController = this.layoutControl;
            this.dateEditTransactionDate.TabIndex = 5;
            this.dateEditTransactionDate.EditValueChanged += new System.EventHandler(this.dateEditTransactionDate_EditValueChanged);
            // 
            // checkEditSalesIsCredit
            // 
            this.checkEditSalesIsCredit.EditValue = true;
            this.checkEditSalesIsCredit.Location = new System.Drawing.Point(12, 162);
            this.checkEditSalesIsCredit.Name = "checkEditSalesIsCredit";
            this.checkEditSalesIsCredit.Properties.Appearance.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.checkEditSalesIsCredit.Properties.Appearance.Options.UseFont = true;
            this.checkEditSalesIsCredit.Properties.Caption = "Sales Is Credit";
            this.checkEditSalesIsCredit.Size = new System.Drawing.Size(198, 24);
            this.checkEditSalesIsCredit.StyleController = this.layoutControl;
            this.checkEditSalesIsCredit.TabIndex = 12;
            this.checkEditSalesIsCredit.CheckedChanged += new System.EventHandler(this.checkEditSalesIsCredit_CheckedChanged);
            this.checkEditSalesIsCredit.CheckStateChanged += new System.EventHandler(this.checkEditSalesIsCredit_CheckStateChanged);
            // 
            // textEditDocNo
            // 
            this.textEditDocNo.Location = new System.Drawing.Point(602, 12);
            this.textEditDocNo.Name = "textEditDocNo";
            this.textEditDocNo.Properties.Appearance.BackColor = System.Drawing.SystemColors.Control;
            this.textEditDocNo.Properties.Appearance.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textEditDocNo.Properties.Appearance.Options.UseBackColor = true;
            this.textEditDocNo.Properties.Appearance.Options.UseFont = true;
            this.textEditDocNo.Properties.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.textEditDocNo.Properties.ReadOnly = true;
            this.textEditDocNo.Size = new System.Drawing.Size(175, 26);
            this.textEditDocNo.StyleController = this.layoutControl;
            this.textEditDocNo.TabIndex = 15;
            this.textEditDocNo.ToolTip = "Double Click To Change Series";
            this.textEditDocNo.EditValueChanged += new System.EventHandler(this.textEditDocNo_EditValueChanged);
            this.textEditDocNo.ParseEditValue += new DevExpress.XtraEditors.Controls.ConvertEditValueEventHandler(this.textEditDocNo_ParseEditValue);
            this.textEditDocNo.DoubleClick += new System.EventHandler(this.textEditDocNo_DoubleClick);
            // 
            // textEditCustomerReferenceDoc
            // 
            this.textEditCustomerReferenceDoc.Location = new System.Drawing.Point(861, 132);
            this.textEditCustomerReferenceDoc.Name = "textEditCustomerReferenceDoc";
            this.textEditCustomerReferenceDoc.Properties.Appearance.BackColor = System.Drawing.SystemColors.Control;
            this.textEditCustomerReferenceDoc.Properties.Appearance.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textEditCustomerReferenceDoc.Properties.Appearance.Options.UseBackColor = true;
            this.textEditCustomerReferenceDoc.Properties.Appearance.Options.UseFont = true;
            this.textEditCustomerReferenceDoc.Properties.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.textEditCustomerReferenceDoc.Size = new System.Drawing.Size(250, 26);
            this.textEditCustomerReferenceDoc.StyleController = this.layoutControl;
            this.textEditCustomerReferenceDoc.TabIndex = 19;
            this.textEditCustomerReferenceDoc.EditValueChanged += new System.EventHandler(this.textEditCustomerReferenceDoc_EditValueChanged);
            this.textEditCustomerReferenceDoc.ParseEditValue += new DevExpress.XtraEditors.Controls.ConvertEditValueEventHandler(this.textEditCustomeReferenceDoc_ParseEditValue);
            // 
            // textEditRemarks
            // 
            this.textEditRemarks.Location = new System.Drawing.Point(59, 132);
            this.textEditRemarks.Name = "textEditRemarks";
            this.textEditRemarks.Properties.Appearance.BackColor = System.Drawing.SystemColors.Control;
            this.textEditRemarks.Properties.Appearance.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textEditRemarks.Properties.Appearance.Options.UseBackColor = true;
            this.textEditRemarks.Properties.Appearance.Options.UseFont = true;
            this.textEditRemarks.Size = new System.Drawing.Size(647, 26);
            this.textEditRemarks.StyleController = this.layoutControl;
            this.textEditRemarks.TabIndex = 20;
            this.textEditRemarks.EditValueChanged += new System.EventHandler(this.textEditRemarks_EditValueChanged);
            this.textEditRemarks.ParseEditValue += new DevExpress.XtraEditors.Controls.ConvertEditValueEventHandler(this.textEditRemarks_ParseEditValue);
            // 
            // layoutControlItemTransactionDate
            // 
            this.layoutControlItemTransactionDate.Control = this.dateEditTransactionDate;
            this.layoutControlItemTransactionDate.CustomizationFormText = "TransactionDate";
            this.layoutControlItemTransactionDate.Location = new System.Drawing.Point(769, 0);
            this.layoutControlItemTransactionDate.Name = "layoutControlItemTransactionDate";
            this.layoutControlItemTransactionDate.Size = new System.Drawing.Size(334, 30);
            this.layoutControlItemTransactionDate.Text = "Transaction Date";
            this.layoutControlItemTransactionDate.TextAlignMode = DevExpress.XtraLayout.TextAlignModeItem.AutoSize;
            this.layoutControlItemTransactionDate.TextSize = new System.Drawing.Size(82, 13);
            this.layoutControlItemTransactionDate.TextToControlDistance = 5;
            // 
            // layoutControlItemIsSalesCredit
            // 
            this.layoutControlItemIsSalesCredit.Control = this.checkEditSalesIsCredit;
            this.layoutControlItemIsSalesCredit.CustomizationFormText = "IsSalesCredit";
            this.layoutControlItemIsSalesCredit.Location = new System.Drawing.Point(0, 150);
            this.layoutControlItemIsSalesCredit.Name = "layoutControlItemIsSalesCredit";
            this.layoutControlItemIsSalesCredit.Size = new System.Drawing.Size(202, 28);
            this.layoutControlItemIsSalesCredit.TextVisible = false;
            // 
            // layoutControlItemDRNo
            // 
            this.layoutControlItemDRNo.AppearanceItemCaption.Font = new System.Drawing.Font("Tahoma", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.layoutControlItemDRNo.AppearanceItemCaption.Options.UseFont = true;
            this.layoutControlItemDRNo.Control = this.searchLookUpEditDRNo;
            this.layoutControlItemDRNo.Location = new System.Drawing.Point(551, 30);
            this.layoutControlItemDRNo.Name = "layoutControlItemDRNo";
            this.layoutControlItemDRNo.Size = new System.Drawing.Size(218, 30);
            this.layoutControlItemDRNo.Text = "DR No";
            this.layoutControlItemDRNo.TextAlignMode = DevExpress.XtraLayout.TextAlignModeItem.CustomSize;
            this.layoutControlItemDRNo.TextSize = new System.Drawing.Size(35, 16);
            this.layoutControlItemDRNo.TextToControlDistance = 5;
            // 
            // searchLookUpEditDRNo
            // 
            this.searchLookUpEditDRNo.EditValue = "";
            this.searchLookUpEditDRNo.Location = new System.Drawing.Point(603, 42);
            this.searchLookUpEditDRNo.Name = "searchLookUpEditDRNo";
            this.searchLookUpEditDRNo.Properties.Appearance.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.searchLookUpEditDRNo.Properties.Appearance.Options.UseFont = true;
            this.searchLookUpEditDRNo.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.searchLookUpEditDRNo.Properties.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.searchLookUpEditDRNo.Properties.DataSource = this.xpDataViewDRHeader;
            this.searchLookUpEditDRNo.Properties.DisplayMember = "DRNo";
            this.searchLookUpEditDRNo.Properties.NullText = "No DR Selected";
            this.searchLookUpEditDRNo.Properties.PopupView = this.mcGridView3;
            this.searchLookUpEditDRNo.Properties.ValueMember = "DeliveryId";
            this.searchLookUpEditDRNo.Size = new System.Drawing.Size(174, 26);
            this.searchLookUpEditDRNo.StyleController = this.layoutControl;
            this.searchLookUpEditDRNo.TabIndex = 21;
            this.searchLookUpEditDRNo.Popup += new System.EventHandler(this.searchLookUpEditDRNo_Popup);
            this.searchLookUpEditDRNo.CloseUp += new DevExpress.XtraEditors.Controls.CloseUpEventHandler(this.searchLookUpEditDRNo_CloseUp);
            this.searchLookUpEditDRNo.EditValueChanged += new System.EventHandler(this.searchLookUpEditDRNo_EditValueChanged);
            // 
            // mcGridView3
            // 
            this.mcGridView3.Columns.AddRange(new DevExpress.XtraGrid.Columns.GridColumn[] {
            this.mcGridColumn25,
            this.mcGridColumn26,
            this.mcGridColumn27,
            this.mcGridColumn28,
            this.mcGridColumn29,
            this.mcGridColumn30,
            this.mcGridColumn31,
            this.mcGridColumn32,
            this.mcGridColumn33,
            this.mcGridColumn34,
            this.mcGridColumn35,
            this.mcGridColumn36,
            this.mcGridColumn37,
            this.mcGridColumn38,
            this.mcGridColumn39,
            this.mcGridColumn40,
            this.mcGridColumn41,
            this.mcGridColumn42,
            this.mcGridColumn43,
            this.mcGridColumn44,
            this.mcGridColumn45,
            this.mcGridColumn46,
            this.mcGridColumn47,
            this.mcGridColumn48,
            this.mcGridColumn49,
            this.mcGridColumn50,
            this.mcGridColumn51,
            this.mcGridColumn52,
            this.mcGridColumn53,
            this.mcGridColumn54});
            this.mcGridView3.FocusRectStyle = DevExpress.XtraGrid.Views.Grid.DrawFocusRectStyle.RowFocus;
            this.mcGridView3.GridViewVisibleWidth = 0;
            this.mcGridView3.IsLandscape = false;
            this.mcGridView3.IsLayoutChanged = false;
            this.mcGridView3.Name = "mcGridView3";
            this.mcGridView3.OptionsSelection.EnableAppearanceFocusedCell = false;
            this.mcGridView3.OptionsView.ShowGroupPanel = false;
            this.mcGridView3.ParentFormName = null;
            this.mcGridView3.ReportName = null;
            this.mcGridView3.session = null;
            this.mcGridView3.SortInfo.AddRange(new DevExpress.XtraGrid.Columns.GridColumnSortInfo[] {
            new DevExpress.XtraGrid.Columns.GridColumnSortInfo(this.mcGridColumn54, DevExpress.Data.ColumnSortOrder.Ascending)});
            this.mcGridView3.SourceViewName = null;
            this.mcGridView3.ViewSubTitle = null;
            this.mcGridView3.ViewTitle = null;
            this.mcGridView3.XMLGridLayoutPath = null;
            // 
            // mcGridColumn25
            // 
            this.mcGridColumn25.AccessRoleIds = null;
            this.mcGridColumn25.ColumnWidthRate = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.mcGridColumn25.FieldName = "DRNo";
            this.mcGridColumn25.IsVariableDisplayFormat = false;
            this.mcGridColumn25.Name = "mcGridColumn25";
            this.mcGridColumn25.Visible = true;
            this.mcGridColumn25.VisibleIndex = 0;
            this.mcGridColumn25.Width = 150;
            // 
            // mcGridColumn26
            // 
            this.mcGridColumn26.AccessRoleIds = null;
            this.mcGridColumn26.ColumnWidthRate = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.mcGridColumn26.FieldName = "DeliveryId";
            this.mcGridColumn26.IsVariableDisplayFormat = false;
            this.mcGridColumn26.Name = "mcGridColumn26";
            // 
            // mcGridColumn27
            // 
            this.mcGridColumn27.AccessRoleIds = null;
            this.mcGridColumn27.ColumnWidthRate = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.mcGridColumn27.FieldName = "DocumentId";
            this.mcGridColumn27.IsVariableDisplayFormat = false;
            this.mcGridColumn27.Name = "mcGridColumn27";
            // 
            // mcGridColumn28
            // 
            this.mcGridColumn28.AccessRoleIds = null;
            this.mcGridColumn28.ColumnWidthRate = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.mcGridColumn28.FieldName = "DeliveryDate";
            this.mcGridColumn28.IsVariableDisplayFormat = false;
            this.mcGridColumn28.Name = "mcGridColumn28";
            // 
            // mcGridColumn29
            // 
            this.mcGridColumn29.AccessRoleIds = null;
            this.mcGridColumn29.ColumnWidthRate = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.mcGridColumn29.FieldName = "PersonnelId";
            this.mcGridColumn29.IsVariableDisplayFormat = false;
            this.mcGridColumn29.Name = "mcGridColumn29";
            this.mcGridColumn29.Width = 30;
            // 
            // mcGridColumn30
            // 
            this.mcGridColumn30.AccessRoleIds = null;
            this.mcGridColumn30.ColumnWidthRate = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.mcGridColumn30.FieldName = "ContactId";
            this.mcGridColumn30.IsVariableDisplayFormat = false;
            this.mcGridColumn30.Name = "mcGridColumn30";
            this.mcGridColumn30.Width = 30;
            // 
            // mcGridColumn31
            // 
            this.mcGridColumn31.AccessRoleIds = null;
            this.mcGridColumn31.ColumnWidthRate = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.mcGridColumn31.FieldName = "ProviderId";
            this.mcGridColumn31.IsVariableDisplayFormat = false;
            this.mcGridColumn31.Name = "mcGridColumn31";
            this.mcGridColumn31.Width = 30;
            // 
            // mcGridColumn32
            // 
            this.mcGridColumn32.AccessRoleIds = null;
            this.mcGridColumn32.ColumnWidthRate = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.mcGridColumn32.FieldName = "CustomerId";
            this.mcGridColumn32.IsVariableDisplayFormat = false;
            this.mcGridColumn32.Name = "mcGridColumn32";
            this.mcGridColumn32.Width = 30;
            // 
            // mcGridColumn33
            // 
            this.mcGridColumn33.AccessRoleIds = null;
            this.mcGridColumn33.ColumnWidthRate = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.mcGridColumn33.FieldName = "DocCode";
            this.mcGridColumn33.IsVariableDisplayFormat = false;
            this.mcGridColumn33.Name = "mcGridColumn33";
            this.mcGridColumn33.Width = 30;
            // 
            // mcGridColumn34
            // 
            this.mcGridColumn34.AccessRoleIds = null;
            this.mcGridColumn34.ColumnWidthRate = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.mcGridColumn34.FieldName = "TransactionDate";
            this.mcGridColumn34.IsVariableDisplayFormat = false;
            this.mcGridColumn34.Name = "mcGridColumn34";
            this.mcGridColumn34.Visible = true;
            this.mcGridColumn34.VisibleIndex = 1;
            this.mcGridColumn34.Width = 172;
            // 
            // mcGridColumn35
            // 
            this.mcGridColumn35.AccessRoleIds = null;
            this.mcGridColumn35.ColumnWidthRate = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.mcGridColumn35.FieldName = "IsDelivered";
            this.mcGridColumn35.IsVariableDisplayFormat = false;
            this.mcGridColumn35.Name = "mcGridColumn35";
            this.mcGridColumn35.Width = 30;
            // 
            // mcGridColumn36
            // 
            this.mcGridColumn36.AccessRoleIds = null;
            this.mcGridColumn36.ColumnWidthRate = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.mcGridColumn36.FieldName = "IsInTransit";
            this.mcGridColumn36.IsVariableDisplayFormat = false;
            this.mcGridColumn36.Name = "mcGridColumn36";
            this.mcGridColumn36.Width = 30;
            // 
            // mcGridColumn37
            // 
            this.mcGridColumn37.AccessRoleIds = null;
            this.mcGridColumn37.ColumnWidthRate = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.mcGridColumn37.FieldName = "BranchName";
            this.mcGridColumn37.IsVariableDisplayFormat = false;
            this.mcGridColumn37.Name = "mcGridColumn37";
            this.mcGridColumn37.Width = 30;
            // 
            // mcGridColumn38
            // 
            this.mcGridColumn38.AccessRoleIds = null;
            this.mcGridColumn38.ColumnWidthRate = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.mcGridColumn38.FieldName = "BranchAddress";
            this.mcGridColumn38.IsVariableDisplayFormat = false;
            this.mcGridColumn38.Name = "mcGridColumn38";
            this.mcGridColumn38.Width = 30;
            // 
            // mcGridColumn39
            // 
            this.mcGridColumn39.AccessRoleIds = null;
            this.mcGridColumn39.ColumnWidthRate = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.mcGridColumn39.FieldName = "DRType";
            this.mcGridColumn39.IsVariableDisplayFormat = false;
            this.mcGridColumn39.Name = "mcGridColumn39";
            this.mcGridColumn39.Width = 30;
            // 
            // mcGridColumn40
            // 
            this.mcGridColumn40.AccessRoleIds = null;
            this.mcGridColumn40.ColumnWidthRate = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.mcGridColumn40.FieldName = "ContactPersonName";
            this.mcGridColumn40.IsVariableDisplayFormat = false;
            this.mcGridColumn40.Name = "mcGridColumn40";
            this.mcGridColumn40.Width = 30;
            // 
            // mcGridColumn41
            // 
            this.mcGridColumn41.AccessRoleIds = null;
            this.mcGridColumn41.ColumnWidthRate = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.mcGridColumn41.FieldName = "ContactPersonTitle";
            this.mcGridColumn41.IsVariableDisplayFormat = false;
            this.mcGridColumn41.Name = "mcGridColumn41";
            this.mcGridColumn41.Width = 30;
            // 
            // mcGridColumn42
            // 
            this.mcGridColumn42.AccessRoleIds = null;
            this.mcGridColumn42.ColumnWidthRate = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.mcGridColumn42.FieldName = "IsCancelled";
            this.mcGridColumn42.IsVariableDisplayFormat = false;
            this.mcGridColumn42.Name = "mcGridColumn42";
            this.mcGridColumn42.Width = 30;
            // 
            // mcGridColumn43
            // 
            this.mcGridColumn43.AccessRoleIds = null;
            this.mcGridColumn43.ColumnWidthRate = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.mcGridColumn43.FieldName = "ReferenceDoc";
            this.mcGridColumn43.IsVariableDisplayFormat = false;
            this.mcGridColumn43.Name = "mcGridColumn43";
            this.mcGridColumn43.Width = 30;
            // 
            // mcGridColumn44
            // 
            this.mcGridColumn44.AccessRoleIds = null;
            this.mcGridColumn44.ColumnWidthRate = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.mcGridColumn44.FieldName = "ReferenceDoc2";
            this.mcGridColumn44.IsVariableDisplayFormat = false;
            this.mcGridColumn44.Name = "mcGridColumn44";
            this.mcGridColumn44.Width = 30;
            // 
            // mcGridColumn45
            // 
            this.mcGridColumn45.AccessRoleIds = null;
            this.mcGridColumn45.ColumnWidthRate = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.mcGridColumn45.FieldName = "BranchId";
            this.mcGridColumn45.IsVariableDisplayFormat = false;
            this.mcGridColumn45.Name = "mcGridColumn45";
            this.mcGridColumn45.Width = 30;
            // 
            // mcGridColumn46
            // 
            this.mcGridColumn46.AccessRoleIds = null;
            this.mcGridColumn46.ColumnWidthRate = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.mcGridColumn46.FieldName = "ProviderName";
            this.mcGridColumn46.IsVariableDisplayFormat = false;
            this.mcGridColumn46.Name = "mcGridColumn46";
            this.mcGridColumn46.Width = 30;
            // 
            // mcGridColumn47
            // 
            this.mcGridColumn47.AccessRoleIds = null;
            this.mcGridColumn47.ColumnWidthRate = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.mcGridColumn47.FieldName = "CustomerName";
            this.mcGridColumn47.IsVariableDisplayFormat = false;
            this.mcGridColumn47.Name = "mcGridColumn47";
            this.mcGridColumn47.Width = 30;
            // 
            // mcGridColumn48
            // 
            this.mcGridColumn48.AccessRoleIds = null;
            this.mcGridColumn48.ColumnWidthRate = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.mcGridColumn48.FieldName = "PersonName";
            this.mcGridColumn48.IsVariableDisplayFormat = false;
            this.mcGridColumn48.Name = "mcGridColumn48";
            this.mcGridColumn48.Width = 30;
            // 
            // mcGridColumn49
            // 
            this.mcGridColumn49.AccessRoleIds = null;
            this.mcGridColumn49.ColumnWidthRate = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.mcGridColumn49.FieldName = "ContactName";
            this.mcGridColumn49.IsVariableDisplayFormat = false;
            this.mcGridColumn49.Name = "mcGridColumn49";
            this.mcGridColumn49.Width = 30;
            // 
            // mcGridColumn50
            // 
            this.mcGridColumn50.AccessRoleIds = null;
            this.mcGridColumn50.ColumnWidthRate = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.mcGridColumn50.FieldName = "MemberName";
            this.mcGridColumn50.IsVariableDisplayFormat = false;
            this.mcGridColumn50.Name = "mcGridColumn50";
            this.mcGridColumn50.Width = 30;
            // 
            // mcGridColumn51
            // 
            this.mcGridColumn51.AccessRoleIds = null;
            this.mcGridColumn51.ColumnWidthRate = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.mcGridColumn51.FieldName = "BranchCode";
            this.mcGridColumn51.IsVariableDisplayFormat = false;
            this.mcGridColumn51.Name = "mcGridColumn51";
            this.mcGridColumn51.Width = 30;
            // 
            // mcGridColumn52
            // 
            this.mcGridColumn52.AccessRoleIds = null;
            this.mcGridColumn52.ColumnWidthRate = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.mcGridColumn52.FieldName = "HostBranchId";
            this.mcGridColumn52.IsVariableDisplayFormat = false;
            this.mcGridColumn52.Name = "mcGridColumn52";
            this.mcGridColumn52.Width = 30;
            // 
            // mcGridColumn53
            // 
            this.mcGridColumn53.AccessRoleIds = null;
            this.mcGridColumn53.ColumnWidthRate = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.mcGridColumn53.FieldName = "TotalAmount";
            this.mcGridColumn53.IsVariableDisplayFormat = false;
            this.mcGridColumn53.Name = "mcGridColumn53";
            this.mcGridColumn53.Visible = true;
            this.mcGridColumn53.VisibleIndex = 2;
            this.mcGridColumn53.Width = 172;
            // 
            // mcGridColumn54
            // 
            this.mcGridColumn54.AccessRoleIds = null;
            this.mcGridColumn54.ColumnWidthRate = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.mcGridColumn54.FieldName = "TotalQuantity";
            this.mcGridColumn54.IsVariableDisplayFormat = false;
            this.mcGridColumn54.Name = "mcGridColumn54";
            this.mcGridColumn54.Visible = true;
            this.mcGridColumn54.VisibleIndex = 3;
            this.mcGridColumn54.Width = 351;
            // 
            // layoutControlItemDocNo
            // 
            this.layoutControlItemDocNo.Control = this.textEditDocNo;
            this.layoutControlItemDocNo.CustomizationFormText = "DocNo";
            this.layoutControlItemDocNo.Location = new System.Drawing.Point(551, 0);
            this.layoutControlItemDocNo.Name = "layoutControlItemDocNo";
            this.layoutControlItemDocNo.Size = new System.Drawing.Size(218, 30);
            this.layoutControlItemDocNo.Text = "DocNo";
            this.layoutControlItemDocNo.TextAlignMode = DevExpress.XtraLayout.TextAlignModeItem.AutoSize;
            this.layoutControlItemDocNo.TextSize = new System.Drawing.Size(34, 13);
            this.layoutControlItemDocNo.TextToControlDistance = 5;
            // 
            // layoutControlItemCustomerReference
            // 
            this.layoutControlItemCustomerReference.Control = this.textEditCustomerReferenceDoc;
            this.layoutControlItemCustomerReference.Location = new System.Drawing.Point(698, 120);
            this.layoutControlItemCustomerReference.Name = "layoutControlItemCustomerReference";
            this.layoutControlItemCustomerReference.Size = new System.Drawing.Size(405, 30);
            this.layoutControlItemCustomerReference.Text = "Customer Reference Doc";
            this.layoutControlItemCustomerReference.TextSize = new System.Drawing.Size(139, 13);
            // 
            // layoutControlItemSalesOrder
            // 
            this.layoutControlItemSalesOrder.Control = this.textEditSalesOrder;
            this.layoutControlItemSalesOrder.CustomizationFormText = "SalesOrder";
            this.layoutControlItemSalesOrder.Location = new System.Drawing.Point(769, 30);
            this.layoutControlItemSalesOrder.Name = "layoutControlItemSalesOrder";
            this.layoutControlItemSalesOrder.Size = new System.Drawing.Size(334, 30);
            this.layoutControlItemSalesOrder.Text = "S.O. No";
            this.layoutControlItemSalesOrder.TextAlignMode = DevExpress.XtraLayout.TextAlignModeItem.AutoSize;
            this.layoutControlItemSalesOrder.TextSize = new System.Drawing.Size(38, 13);
            this.layoutControlItemSalesOrder.TextToControlDistance = 5;
            this.layoutControlItemSalesOrder.Showing += new System.EventHandler(this.layoutControlItemSalesOrder_Showing);
            // 
            // textEditSalesOrder
            // 
            this.textEditSalesOrder.EditValue = "";
            this.textEditSalesOrder.Location = new System.Drawing.Point(824, 42);
            this.textEditSalesOrder.Name = "textEditSalesOrder";
            this.textEditSalesOrder.Properties.Appearance.BackColor = System.Drawing.SystemColors.Control;
            this.textEditSalesOrder.Properties.Appearance.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textEditSalesOrder.Properties.Appearance.Options.UseBackColor = true;
            this.textEditSalesOrder.Properties.Appearance.Options.UseFont = true;
            this.textEditSalesOrder.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.textEditSalesOrder.Properties.DataSource = this.xpDataViewSalesOrderHeaderView;
            this.textEditSalesOrder.Properties.DisplayMember = "SONo";
            this.textEditSalesOrder.Properties.NullText = "";
            this.textEditSalesOrder.Properties.PopupView = this.mcGridView2;
            this.textEditSalesOrder.Properties.ValueMember = "SalesOrderId";
            this.textEditSalesOrder.Size = new System.Drawing.Size(287, 26);
            this.textEditSalesOrder.StyleController = this.layoutControl;
            this.textEditSalesOrder.TabIndex = 16;
            this.textEditSalesOrder.Popup += new System.EventHandler(this.textEditSalesOrder_Popup);
            this.textEditSalesOrder.CloseUp += new DevExpress.XtraEditors.Controls.CloseUpEventHandler(this.textEditSalesOrder_CloseUp);
            this.textEditSalesOrder.EditValueChanged += new System.EventHandler(this.textEditSalesOrder_EditValueChanged);
            // 
            // mcGridView2
            // 
            this.mcGridView2.Columns.AddRange(new DevExpress.XtraGrid.Columns.GridColumn[] {
            this.mcGridColumn1,
            this.mcGridColumn2,
            this.mcGridColumn3,
            this.mcGridColumn4,
            this.mcGridColumn5,
            this.mcGridColumn6,
            this.mcGridColumn7,
            this.mcGridColumn8,
            this.mcGridColumn9,
            this.mcGridColumn10,
            this.mcGridColumn11,
            this.mcGridColumn12,
            this.mcGridColumn13,
            this.mcGridColumn14,
            this.mcGridColumn15,
            this.mcGridColumn16,
            this.mcGridColumn17,
            this.mcGridColumn18,
            this.mcGridColumn19,
            this.mcGridColumn20,
            this.mcGridColumn21,
            this.mcGridColumn22,
            this.mcGridColumn23,
            this.mcGridColumn24});
            this.mcGridView2.FocusRectStyle = DevExpress.XtraGrid.Views.Grid.DrawFocusRectStyle.RowFocus;
            this.mcGridView2.GridViewVisibleWidth = 0;
            this.mcGridView2.IsLandscape = false;
            this.mcGridView2.IsLayoutChanged = false;
            this.mcGridView2.Name = "mcGridView2";
            this.mcGridView2.OptionsSelection.EnableAppearanceFocusedCell = false;
            this.mcGridView2.OptionsView.ShowGroupPanel = false;
            this.mcGridView2.ParentFormName = null;
            this.mcGridView2.ReportName = null;
            this.mcGridView2.session = null;
            this.mcGridView2.SortInfo.AddRange(new DevExpress.XtraGrid.Columns.GridColumnSortInfo[] {
            new DevExpress.XtraGrid.Columns.GridColumnSortInfo(this.mcGridColumn20, DevExpress.Data.ColumnSortOrder.Ascending)});
            this.mcGridView2.SourceViewName = null;
            this.mcGridView2.ViewSubTitle = null;
            this.mcGridView2.ViewTitle = null;
            this.mcGridView2.XMLGridLayoutPath = null;
            // 
            // mcGridColumn1
            // 
            this.mcGridColumn1.AccessRoleIds = null;
            this.mcGridColumn1.ColumnWidthRate = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.mcGridColumn1.FieldName = "SalesOrderId";
            this.mcGridColumn1.IsVariableDisplayFormat = false;
            this.mcGridColumn1.Name = "mcGridColumn1";
            // 
            // mcGridColumn2
            // 
            this.mcGridColumn2.AccessRoleIds = null;
            this.mcGridColumn2.ColumnWidthRate = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.mcGridColumn2.FieldName = "DocumentId";
            this.mcGridColumn2.IsVariableDisplayFormat = false;
            this.mcGridColumn2.Name = "mcGridColumn2";
            // 
            // mcGridColumn3
            // 
            this.mcGridColumn3.AccessRoleIds = null;
            this.mcGridColumn3.ColumnWidthRate = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.mcGridColumn3.FieldName = "CustomerId";
            this.mcGridColumn3.IsVariableDisplayFormat = false;
            this.mcGridColumn3.Name = "mcGridColumn3";
            // 
            // mcGridColumn4
            // 
            this.mcGridColumn4.AccessRoleIds = null;
            this.mcGridColumn4.ColumnWidthRate = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.mcGridColumn4.FieldName = "TransactionLogId";
            this.mcGridColumn4.IsVariableDisplayFormat = false;
            this.mcGridColumn4.Name = "mcGridColumn4";
            // 
            // mcGridColumn5
            // 
            this.mcGridColumn5.AccessRoleIds = null;
            this.mcGridColumn5.ColumnWidthRate = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.mcGridColumn5.FieldName = "HostBranchId";
            this.mcGridColumn5.IsVariableDisplayFormat = false;
            this.mcGridColumn5.Name = "mcGridColumn5";
            // 
            // mcGridColumn6
            // 
            this.mcGridColumn6.AccessRoleIds = null;
            this.mcGridColumn6.ColumnWidthRate = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.mcGridColumn6.FieldName = "ReferenceDoc";
            this.mcGridColumn6.IsVariableDisplayFormat = false;
            this.mcGridColumn6.Name = "mcGridColumn6";
            // 
            // mcGridColumn7
            // 
            this.mcGridColumn7.AccessRoleIds = null;
            this.mcGridColumn7.ColumnWidthRate = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.mcGridColumn7.FieldName = "TransactionDate";
            this.mcGridColumn7.IsVariableDisplayFormat = false;
            this.mcGridColumn7.Name = "mcGridColumn7";
            this.mcGridColumn7.Visible = true;
            this.mcGridColumn7.VisibleIndex = 1;
            this.mcGridColumn7.Width = 308;
            // 
            // mcGridColumn8
            // 
            this.mcGridColumn8.AccessRoleIds = null;
            this.mcGridColumn8.ColumnWidthRate = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.mcGridColumn8.FieldName = "GrossAmount";
            this.mcGridColumn8.IsVariableDisplayFormat = false;
            this.mcGridColumn8.Name = "mcGridColumn8";
            // 
            // mcGridColumn9
            // 
            this.mcGridColumn9.AccessRoleIds = null;
            this.mcGridColumn9.ColumnWidthRate = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.mcGridColumn9.FieldName = "TotalDiscount";
            this.mcGridColumn9.IsVariableDisplayFormat = false;
            this.mcGridColumn9.Name = "mcGridColumn9";
            // 
            // mcGridColumn10
            // 
            this.mcGridColumn10.AccessRoleIds = null;
            this.mcGridColumn10.ColumnWidthRate = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.mcGridColumn10.FieldName = "NetAmount";
            this.mcGridColumn10.IsVariableDisplayFormat = false;
            this.mcGridColumn10.Name = "mcGridColumn10";
            // 
            // mcGridColumn11
            // 
            this.mcGridColumn11.AccessRoleIds = null;
            this.mcGridColumn11.ColumnWidthRate = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.mcGridColumn11.FieldName = "SellerId";
            this.mcGridColumn11.IsVariableDisplayFormat = false;
            this.mcGridColumn11.Name = "mcGridColumn11";
            // 
            // mcGridColumn12
            // 
            this.mcGridColumn12.AccessRoleIds = null;
            this.mcGridColumn12.ColumnWidthRate = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.mcGridColumn12.FieldName = "SellerEmpId";
            this.mcGridColumn12.IsVariableDisplayFormat = false;
            this.mcGridColumn12.Name = "mcGridColumn12";
            // 
            // mcGridColumn13
            // 
            this.mcGridColumn13.AccessRoleIds = null;
            this.mcGridColumn13.ColumnWidthRate = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.mcGridColumn13.FieldName = "IsCancelled";
            this.mcGridColumn13.IsVariableDisplayFormat = false;
            this.mcGridColumn13.Name = "mcGridColumn13";
            // 
            // mcGridColumn14
            // 
            this.mcGridColumn14.AccessRoleIds = null;
            this.mcGridColumn14.ColumnWidthRate = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.mcGridColumn14.FieldName = "TransactionId";
            this.mcGridColumn14.IsVariableDisplayFormat = false;
            this.mcGridColumn14.Name = "mcGridColumn14";
            // 
            // mcGridColumn15
            // 
            this.mcGridColumn15.AccessRoleIds = null;
            this.mcGridColumn15.ColumnWidthRate = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.mcGridColumn15.FieldName = "SalesHeaderId";
            this.mcGridColumn15.IsVariableDisplayFormat = false;
            this.mcGridColumn15.Name = "mcGridColumn15";
            // 
            // mcGridColumn16
            // 
            this.mcGridColumn16.AccessRoleIds = null;
            this.mcGridColumn16.ColumnWidthRate = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.mcGridColumn16.FieldName = "ProviderId";
            this.mcGridColumn16.IsVariableDisplayFormat = false;
            this.mcGridColumn16.Name = "mcGridColumn16";
            // 
            // mcGridColumn17
            // 
            this.mcGridColumn17.AccessRoleIds = null;
            this.mcGridColumn17.ColumnWidthRate = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.mcGridColumn17.FieldName = "PersonnelId";
            this.mcGridColumn17.IsVariableDisplayFormat = false;
            this.mcGridColumn17.Name = "mcGridColumn17";
            // 
            // mcGridColumn18
            // 
            this.mcGridColumn18.AccessRoleIds = null;
            this.mcGridColumn18.ColumnWidthRate = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.mcGridColumn18.FieldName = "ContactId";
            this.mcGridColumn18.IsVariableDisplayFormat = false;
            this.mcGridColumn18.Name = "mcGridColumn18";
            // 
            // mcGridColumn19
            // 
            this.mcGridColumn19.AccessRoleIds = null;
            this.mcGridColumn19.ColumnWidthRate = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.mcGridColumn19.FieldName = "MemberId";
            this.mcGridColumn19.IsVariableDisplayFormat = false;
            this.mcGridColumn19.Name = "mcGridColumn19";
            // 
            // mcGridColumn20
            // 
            this.mcGridColumn20.AccessRoleIds = null;
            this.mcGridColumn20.ColumnWidthRate = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.mcGridColumn20.FieldName = "BranchId";
            this.mcGridColumn20.IsVariableDisplayFormat = false;
            this.mcGridColumn20.Name = "mcGridColumn20";
            // 
            // mcGridColumn21
            // 
            this.mcGridColumn21.AccessRoleIds = null;
            this.mcGridColumn21.ColumnWidthRate = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.mcGridColumn21.FieldName = "BranchCode";
            this.mcGridColumn21.IsVariableDisplayFormat = false;
            this.mcGridColumn21.Name = "mcGridColumn21";
            // 
            // mcGridColumn22
            // 
            this.mcGridColumn22.AccessRoleIds = null;
            this.mcGridColumn22.ColumnWidthRate = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.mcGridColumn22.FieldName = "BranchName";
            this.mcGridColumn22.IsVariableDisplayFormat = false;
            this.mcGridColumn22.Name = "mcGridColumn22";
            // 
            // mcGridColumn23
            // 
            this.mcGridColumn23.AccessRoleIds = null;
            this.mcGridColumn23.ColumnWidthRate = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.mcGridColumn23.FieldName = "SalesPerson";
            this.mcGridColumn23.IsVariableDisplayFormat = false;
            this.mcGridColumn23.Name = "mcGridColumn23";
            this.mcGridColumn23.Visible = true;
            this.mcGridColumn23.VisibleIndex = 2;
            this.mcGridColumn23.Width = 336;
            // 
            // mcGridColumn24
            // 
            this.mcGridColumn24.AccessRoleIds = null;
            this.mcGridColumn24.ColumnWidthRate = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.mcGridColumn24.FieldName = "SONo";
            this.mcGridColumn24.IsVariableDisplayFormat = false;
            this.mcGridColumn24.Name = "mcGridColumn24";
            this.mcGridColumn24.Visible = true;
            this.mcGridColumn24.VisibleIndex = 0;
            this.mcGridColumn24.Width = 201;
            // 
            // layoutControlItemRemarks
            // 
            this.layoutControlItemRemarks.Control = this.textEditRemarks;
            this.layoutControlItemRemarks.Location = new System.Drawing.Point(0, 120);
            this.layoutControlItemRemarks.Name = "layoutControlItemRemarks";
            this.layoutControlItemRemarks.Size = new System.Drawing.Size(698, 30);
            this.layoutControlItemRemarks.Text = "Remarks";
            this.layoutControlItemRemarks.TextAlignMode = DevExpress.XtraLayout.TextAlignModeItem.AutoSize;
            this.layoutControlItemRemarks.TextSize = new System.Drawing.Size(42, 13);
            this.layoutControlItemRemarks.TextToControlDistance = 5;
            // 
            // layoutControlItemReferenceDocReceiptDate
            // 
            this.layoutControlItemReferenceDocReceiptDate.Control = this.dateEditBuyerReferenceDocReceiptDate;
            this.layoutControlItemReferenceDocReceiptDate.Enabled = false;
            this.layoutControlItemReferenceDocReceiptDate.Location = new System.Drawing.Point(698, 150);
            this.layoutControlItemReferenceDocReceiptDate.Name = "layoutControlItemReferenceDocReceiptDate";
            this.layoutControlItemReferenceDocReceiptDate.Size = new System.Drawing.Size(405, 30);
            this.layoutControlItemReferenceDocReceiptDate.Text = "Reference Doc Receipt Date";
            this.layoutControlItemReferenceDocReceiptDate.TextSize = new System.Drawing.Size(139, 13);
            // 
            // layoutControlItemIsGiveDiscount
            // 
            this.layoutControlItemIsGiveDiscount.Control = this.checkEditIsGivediscount;
            this.layoutControlItemIsGiveDiscount.Location = new System.Drawing.Point(596, 150);
            this.layoutControlItemIsGiveDiscount.Name = "layoutControlItemIsGiveDiscount";
            this.layoutControlItemIsGiveDiscount.Size = new System.Drawing.Size(102, 24);
            this.layoutControlItemIsGiveDiscount.Text = "IsGiveDiscount";
            this.layoutControlItemIsGiveDiscount.TextVisible = false;
            // 
            // layoutControlItemCashPurchaseType
            // 
            this.layoutControlItemCashPurchaseType.Control = this.radioGroupCashPurchaseWithReceipt;
            this.layoutControlItemCashPurchaseType.Location = new System.Drawing.Point(202, 150);
            this.layoutControlItemCashPurchaseType.Name = "layoutControlItemCashPurchaseType";
            this.layoutControlItemCashPurchaseType.Size = new System.Drawing.Size(172, 90);
            this.layoutControlItemCashPurchaseType.Text = "Cash Purchase Type";
            this.layoutControlItemCashPurchaseType.TextAlignMode = DevExpress.XtraLayout.TextAlignModeItem.AutoSize;
            this.layoutControlItemCashPurchaseType.TextSize = new System.Drawing.Size(99, 13);
            this.layoutControlItemCashPurchaseType.TextToControlDistance = 5;
            // 
            // layoutControlItemBuyerName
            // 
            this.layoutControlItemBuyerName.Control = this.textEditBuyerName;
            this.layoutControlItemBuyerName.CustomizationFormText = "BuyerName";
            this.layoutControlItemBuyerName.Location = new System.Drawing.Point(0, 90);
            this.layoutControlItemBuyerName.Name = "layoutControlItemBuyerName";
            this.layoutControlItemBuyerName.Size = new System.Drawing.Size(326, 30);
            this.layoutControlItemBuyerName.Text = "Name of Buyer";
            this.layoutControlItemBuyerName.TextSize = new System.Drawing.Size(139, 13);
            // 
            // xctlCashReceiptDocument1
            // 
            this.xctlCashReceiptDocument1.BranchIdColumn = null;
            this.xctlCashReceiptDocument1.DateColumn = null;
            this.xctlCashReceiptDocument1.DesignModeActive = false;
            this.xctlCashReceiptDocument1.DocCode = null;
            this.xctlCashReceiptDocument1.EndDate = new System.DateTime(((long)(0)));
            this.xctlCashReceiptDocument1.IsInCustomization = false;
            this.xctlCashReceiptDocument1.IsRestoreFromCommon = false;
            this.xctlCashReceiptDocument1.IsSaveToCommon = false;
            this.xctlCashReceiptDocument1.IsSelected = false;
            this.xctlCashReceiptDocument1.Location = new System.Drawing.Point(537, 162);
            this.xctlCashReceiptDocument1.Margin = new System.Windows.Forms.Padding(2);
            this.xctlCashReceiptDocument1.Name = "xctlCashReceiptDocument1";
            this.xctlCashReceiptDocument1.ParentFormName = null;
            this.xctlCashReceiptDocument1.SelectedHostBranchIds = null;
            this.xctlCashReceiptDocument1.Size = new System.Drawing.Size(67, 86);
            this.xctlCashReceiptDocument1.StartDate = new System.DateTime(((long)(0)));
            this.xctlCashReceiptDocument1.strAND = null;
            this.xctlCashReceiptDocument1.strRange = null;
            this.xctlCashReceiptDocument1.strWhere = null;
            this.xctlCashReceiptDocument1.TabIndex = 27;
            this.xctlCashReceiptDocument1.XML_LayoutPath = null;
            this.xctlCashReceiptDocument1.OnDocCodeChangedEvent += new Enterprise.Controls.xctlCashReceiptDocument.OnDocCodeChangedEventHandler(this.xctlCashReceiptDocument1_OnDocCodeChangedEvent);
            // 
            // layoutControlItemCashReceiptDoc
            // 
            this.layoutControlItemCashReceiptDoc.Control = this.xctlCashReceiptDocument1;
            this.layoutControlItemCashReceiptDoc.CustomizationFormText = "CashReceiptDoc";
            this.layoutControlItemCashReceiptDoc.Location = new System.Drawing.Point(374, 150);
            this.layoutControlItemCashReceiptDoc.Name = "layoutControlItemCashReceiptDoc";
            this.layoutControlItemCashReceiptDoc.OptionsToolTip.ToolTip = "Cash Receipt Doc Type";
            this.layoutControlItemCashReceiptDoc.Size = new System.Drawing.Size(222, 90);
            this.layoutControlItemCashReceiptDoc.Text = "Cash Receipt Doc Type";
            this.layoutControlItemCashReceiptDoc.TextSize = new System.Drawing.Size(139, 13);
            // 
            // lookUpEditPreparedBy
            // 
            this.lookUpEditPreparedBy.Location = new System.Drawing.Point(714, 72);
            this.lookUpEditPreparedBy.Name = "lookUpEditPreparedBy";
            this.lookUpEditPreparedBy.Properties.Appearance.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lookUpEditPreparedBy.Properties.Appearance.Options.UseFont = true;
            this.lookUpEditPreparedBy.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.lookUpEditPreparedBy.Properties.DisplayMember = "PersonName";
            this.lookUpEditPreparedBy.Properties.NullText = "";
            this.lookUpEditPreparedBy.Properties.ValueMember = "PersonnelId";
            this.lookUpEditPreparedBy.Size = new System.Drawing.Size(63, 26);
            this.lookUpEditPreparedBy.StyleController = this.layoutControl;
            this.lookUpEditPreparedBy.TabIndex = 28;
            // 
            // layoutControlItemPreparedBy
            // 
            this.layoutControlItemPreparedBy.Control = this.lookUpEditPreparedBy;
            this.layoutControlItemPreparedBy.Location = new System.Drawing.Point(551, 60);
            this.layoutControlItemPreparedBy.Name = "layoutControlItemPreparedBy";
            this.layoutControlItemPreparedBy.Size = new System.Drawing.Size(218, 30);
            this.layoutControlItemPreparedBy.Text = "Prepared By";
            this.layoutControlItemPreparedBy.TextSize = new System.Drawing.Size(139, 13);
            // 
            // radioGroupCreditType
            // 
            this.radioGroupCreditType.EditValue = true;
            this.radioGroupCreditType.Location = new System.Drawing.Point(71, 190);
            this.radioGroupCreditType.Name = "radioGroupCreditType";
            this.radioGroupCreditType.Properties.Items.AddRange(new DevExpress.XtraEditors.Controls.RadioGroupItem[] {
            new DevExpress.XtraEditors.Controls.RadioGroupItem(true, "With Sales Invoice"),
            new DevExpress.XtraEditors.Controls.RadioGroupItem(false, "No Sales Invoice")});
            this.radioGroupCreditType.Size = new System.Drawing.Size(139, 58);
            this.radioGroupCreditType.StyleController = this.layoutControl;
            this.radioGroupCreditType.TabIndex = 29;
            this.radioGroupCreditType.EditValueChanged += new System.EventHandler(this.radioGroupCreditType_EditValueChanged);
            // 
            // layoutControlItemCreditType
            // 
            this.layoutControlItemCreditType.Control = this.radioGroupCreditType;
            this.layoutControlItemCreditType.Location = new System.Drawing.Point(0, 178);
            this.layoutControlItemCreditType.Name = "layoutControlItemCreditType";
            this.layoutControlItemCreditType.Size = new System.Drawing.Size(202, 62);
            this.layoutControlItemCreditType.Text = "Credit Type";
            this.layoutControlItemCreditType.TextAlignMode = DevExpress.XtraLayout.TextAlignModeItem.AutoSize;
            this.layoutControlItemCreditType.TextSize = new System.Drawing.Size(54, 13);
            this.layoutControlItemCreditType.TextToControlDistance = 5;
            // 
            // radioGroupBuyerAddress
            // 
            this.radioGroupBuyerAddress.Location = new System.Drawing.Point(489, 102);
            this.radioGroupBuyerAddress.Name = "radioGroupBuyerAddress";
            this.radioGroupBuyerAddress.Size = new System.Drawing.Size(173, 26);
            this.radioGroupBuyerAddress.StyleController = this.layoutControl;
            this.radioGroupBuyerAddress.TabIndex = 31;
            this.radioGroupBuyerAddress.EditValueChanged += new System.EventHandler(this.radioGroupBuyerAddress_EditValueChanged);
            // 
            // layoutControlItemBuyerAddresses
            // 
            this.layoutControlItemBuyerAddresses.Control = this.radioGroupBuyerAddress;
            this.layoutControlItemBuyerAddresses.Location = new System.Drawing.Point(326, 90);
            this.layoutControlItemBuyerAddresses.Name = "layoutControlItemBuyerAddresses";
            this.layoutControlItemBuyerAddresses.Size = new System.Drawing.Size(328, 30);
            this.layoutControlItemBuyerAddresses.Text = "Buyer Addresses";
            this.layoutControlItemBuyerAddresses.TextSize = new System.Drawing.Size(139, 13);
            // 
            // mcSearchLookUpEditPRNo
            // 
            this.mcSearchLookUpEditPRNo.Location = new System.Drawing.Point(861, 192);
            this.mcSearchLookUpEditPRNo.Name = "mcSearchLookUpEditPRNo";
            this.mcSearchLookUpEditPRNo.Properties.Appearance.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.mcSearchLookUpEditPRNo.Properties.Appearance.Options.UseFont = true;
            this.mcSearchLookUpEditPRNo.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.mcSearchLookUpEditPRNo.Properties.DataSource = this.xpDataViewPRHeader;
            this.mcSearchLookUpEditPRNo.Properties.DisplayMember = "PRNo";
            this.mcSearchLookUpEditPRNo.Properties.NullText = "";
            this.mcSearchLookUpEditPRNo.Properties.PopupView = this.mcGridView1;
            this.mcSearchLookUpEditPRNo.Properties.ValueMember = "PurchaseRequestId";
            this.mcSearchLookUpEditPRNo.Size = new System.Drawing.Size(250, 26);
            this.mcSearchLookUpEditPRNo.StyleController = this.layoutControl;
            this.mcSearchLookUpEditPRNo.TabIndex = 32;
            this.mcSearchLookUpEditPRNo.Popup += new System.EventHandler(this.mcSearchLookUpEditPRNo_Popup);
            this.mcSearchLookUpEditPRNo.CloseUp += new DevExpress.XtraEditors.Controls.CloseUpEventHandler(this.mcSearchLookUpEditPRNo_CloseUp);
            // 
            // xpDataViewPRHeader
            // 
            this.xpDataViewPRHeader.Properties.AddRange(new DevExpress.Xpo.DataViewProperty[] {
            new DevExpress.Xpo.DataViewProperty("PRNo", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("TransactionDate", typeof(System.DateTime)),
            new DevExpress.Xpo.DataViewProperty("PurchaseRequestId", typeof(int)),
            new DevExpress.Xpo.DataViewProperty("DocumentId", typeof(int)),
            new DevExpress.Xpo.DataViewProperty("PRStatus", typeof(byte)),
            new DevExpress.Xpo.DataViewProperty("RequiredDate", typeof(System.DateTime)),
            new DevExpress.Xpo.DataViewProperty("Remarks", typeof(string))});
            this.xpDataViewPRHeader.session = null;
            this.xpDataViewPRHeader.ViewName = "PRHeaderView";
            this.xpDataViewPRHeader.WhereClause = null;
            // 
            // mcGridView1
            // 
            this.mcGridView1.Appearance.HeaderPanel.TextOptions.Trimming = DevExpress.Utils.Trimming.Word;
            this.mcGridView1.Appearance.HeaderPanel.TextOptions.WordWrap = DevExpress.Utils.WordWrap.Wrap;
            this.mcGridView1.AppearancePrint.Row.Options.UseBorderColor = true;
            this.mcGridView1.Columns.AddRange(new DevExpress.XtraGrid.Columns.GridColumn[] {
            this.colPRNo,
            this.colTransactionDate,
            this.colPurchaseRequestId,
            this.colDocumentId,
            this.colPRStatus,
            this.colRequiredDate,
            this.colRemarks});
            this.mcGridView1.FocusRectStyle = DevExpress.XtraGrid.Views.Grid.DrawFocusRectStyle.RowFocus;
            this.mcGridView1.GridViewVisibleWidth = 0;
            this.mcGridView1.IsLandscape = false;
            this.mcGridView1.IsLayoutChanged = false;
            this.mcGridView1.Name = "mcGridView1";
            this.mcGridView1.OptionsBehavior.AutoExpandAllGroups = true;
            this.mcGridView1.OptionsLayout.Columns.StoreAppearance = true;
            this.mcGridView1.OptionsLayout.StoreAllOptions = true;
            this.mcGridView1.OptionsLayout.StoreAppearance = true;
            this.mcGridView1.OptionsLayout.StoreFormatRules = true;
            this.mcGridView1.OptionsMenu.EnableGroupRowMenu = true;
            this.mcGridView1.OptionsMenu.ShowConditionalFormattingItem = true;
            this.mcGridView1.OptionsMenu.ShowFooterItem = true;
            this.mcGridView1.OptionsMenu.ShowGroupSummaryEditorItem = true;
            this.mcGridView1.OptionsPrint.AutoWidth = false;
            this.mcGridView1.OptionsSelection.EnableAppearanceFocusedCell = false;
            this.mcGridView1.OptionsView.ColumnAutoWidth = false;
            this.mcGridView1.OptionsView.ColumnHeaderAutoHeight = DevExpress.Utils.DefaultBoolean.True;
            this.mcGridView1.OptionsView.RowAutoHeight = true;
            this.mcGridView1.OptionsView.ShowFooter = true;
            this.mcGridView1.OptionsView.ShowGroupedColumns = true;
            this.mcGridView1.OptionsView.ShowGroupPanel = false;
            this.mcGridView1.ParentFormName = null;
            this.mcGridView1.ReportName = null;
            this.mcGridView1.session = null;
            this.mcGridView1.SourceViewName = null;
            this.mcGridView1.ViewSubTitle = null;
            this.mcGridView1.ViewTitle = null;
            this.mcGridView1.XMLGridLayoutPath = null;
            // 
            // colPRNo
            // 
            this.colPRNo.AccessRoleIds = null;
            this.colPRNo.ColumnWidthRate = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.colPRNo.FieldName = "PRNo";
            this.colPRNo.IsVariableDisplayFormat = false;
            this.colPRNo.Name = "colPRNo";
            this.colPRNo.Visible = true;
            this.colPRNo.VisibleIndex = 0;
            this.colPRNo.Width = 103;
            // 
            // colTransactionDate
            // 
            this.colTransactionDate.AccessRoleIds = null;
            this.colTransactionDate.ColumnWidthRate = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.colTransactionDate.FieldName = "TransactionDate";
            this.colTransactionDate.IsVariableDisplayFormat = false;
            this.colTransactionDate.Name = "colTransactionDate";
            this.colTransactionDate.Visible = true;
            this.colTransactionDate.VisibleIndex = 1;
            this.colTransactionDate.Width = 143;
            // 
            // colPurchaseRequestId
            // 
            this.colPurchaseRequestId.AccessRoleIds = null;
            this.colPurchaseRequestId.ColumnWidthRate = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.colPurchaseRequestId.FieldName = "PurchaseRequestId";
            this.colPurchaseRequestId.IsVariableDisplayFormat = false;
            this.colPurchaseRequestId.Name = "colPurchaseRequestId";
            // 
            // colDocumentId
            // 
            this.colDocumentId.AccessRoleIds = null;
            this.colDocumentId.ColumnWidthRate = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.colDocumentId.FieldName = "DocumentId";
            this.colDocumentId.IsVariableDisplayFormat = false;
            this.colDocumentId.Name = "colDocumentId";
            // 
            // colPRStatus
            // 
            this.colPRStatus.AccessRoleIds = null;
            this.colPRStatus.ColumnWidthRate = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.colPRStatus.FieldName = "PRStatus";
            this.colPRStatus.IsVariableDisplayFormat = false;
            this.colPRStatus.Name = "colPRStatus";
            this.colPRStatus.Visible = true;
            this.colPRStatus.VisibleIndex = 2;
            this.colPRStatus.Width = 110;
            // 
            // colRequiredDate
            // 
            this.colRequiredDate.AccessRoleIds = null;
            this.colRequiredDate.ColumnWidthRate = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.colRequiredDate.FieldName = "RequiredDate";
            this.colRequiredDate.IsVariableDisplayFormat = false;
            this.colRequiredDate.Name = "colRequiredDate";
            this.colRequiredDate.Visible = true;
            this.colRequiredDate.VisibleIndex = 3;
            this.colRequiredDate.Width = 130;
            // 
            // colRemarks
            // 
            this.colRemarks.AccessRoleIds = null;
            this.colRemarks.ColumnWidthRate = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.colRemarks.FieldName = "Remarks";
            this.colRemarks.IsVariableDisplayFormat = false;
            this.colRemarks.Name = "colRemarks";
            this.colRemarks.Visible = true;
            this.colRemarks.VisibleIndex = 4;
            this.colRemarks.Width = 262;
            // 
            // layoutControlItemPRNo
            // 
            this.layoutControlItemPRNo.AppearanceItemCaption.Font = new System.Drawing.Font("Tahoma", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.layoutControlItemPRNo.AppearanceItemCaption.Options.UseFont = true;
            this.layoutControlItemPRNo.Control = this.mcSearchLookUpEditPRNo;
            this.layoutControlItemPRNo.Location = new System.Drawing.Point(698, 180);
            this.layoutControlItemPRNo.Name = "layoutControlItemPRNo";
            this.layoutControlItemPRNo.Size = new System.Drawing.Size(405, 30);
            this.layoutControlItemPRNo.Text = "PR No";
            this.layoutControlItemPRNo.TextSize = new System.Drawing.Size(139, 16);
            this.layoutControlItemPRNo.Showing += new System.EventHandler(this.layoutControlItemPRNo_Showing);
            // 
            // xpDataViewCostCenter
            // 
            this.xpDataViewCostCenter.Properties.AddRange(new DevExpress.Xpo.DataViewProperty[] {
            new DevExpress.Xpo.DataViewProperty("CostCenterId", typeof(int)),
            new DevExpress.Xpo.DataViewProperty("CostCenterName", typeof(string))});
            this.xpDataViewCostCenter.session = null;
            this.xpDataViewCostCenter.ViewName = "CostCenterView";
            this.xpDataViewCostCenter.WhereClause = null;
            // 
            // layoutControlItemCostCenter
            // 
            this.layoutControlItemCostCenter.AppearanceItemCaption.Font = new System.Drawing.Font("Tahoma", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.layoutControlItemCostCenter.AppearanceItemCaption.Options.UseFont = true;
            this.layoutControlItemCostCenter.Control = this.lookUpEditCostCenter;
            this.layoutControlItemCostCenter.Location = new System.Drawing.Point(698, 210);
            this.layoutControlItemCostCenter.Name = "layoutControlItemCostCenter";
            this.layoutControlItemCostCenter.Size = new System.Drawing.Size(405, 30);
            this.layoutControlItemCostCenter.Text = "Cost Center";
            this.layoutControlItemCostCenter.TextSize = new System.Drawing.Size(139, 16);
            // 
            // lookUpEditCostCenter
            // 
            this.lookUpEditCostCenter.EditValue = "";
            this.lookUpEditCostCenter.Location = new System.Drawing.Point(861, 222);
            this.lookUpEditCostCenter.Name = "lookUpEditCostCenter";
            this.lookUpEditCostCenter.Properties.Appearance.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lookUpEditCostCenter.Properties.Appearance.Options.UseFont = true;
            this.lookUpEditCostCenter.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.lookUpEditCostCenter.Properties.DataSource = this.xpDataViewCostCenter;
            this.lookUpEditCostCenter.Properties.DisplayMember = "CostCenterName";
            this.lookUpEditCostCenter.Properties.NullText = "No Cost Center Set";
            this.lookUpEditCostCenter.Properties.PopupView = this.mcGridView4;
            this.lookUpEditCostCenter.Properties.ValueMember = "CostCenterId";
            this.lookUpEditCostCenter.Size = new System.Drawing.Size(250, 26);
            this.lookUpEditCostCenter.StyleController = this.layoutControl;
            this.lookUpEditCostCenter.TabIndex = 33;
            // 
            // mcGridView4
            // 
            this.mcGridView4.Appearance.HeaderPanel.TextOptions.Trimming = DevExpress.Utils.Trimming.Word;
            this.mcGridView4.Appearance.HeaderPanel.TextOptions.WordWrap = DevExpress.Utils.WordWrap.Wrap;
            this.mcGridView4.AppearancePrint.Row.Options.UseBorderColor = true;
            this.mcGridView4.AppearancePrint.Row.TextOptions.WordWrap = DevExpress.Utils.WordWrap.Wrap;
            this.mcGridView4.Columns.AddRange(new DevExpress.XtraGrid.Columns.GridColumn[] {
            this.colCostCenterId,
            this.colCostCenterName});
            this.mcGridView4.FocusRectStyle = DevExpress.XtraGrid.Views.Grid.DrawFocusRectStyle.RowFocus;
            this.mcGridView4.GridViewVisibleWidth = 0;
            this.mcGridView4.IsLandscape = false;
            this.mcGridView4.IsLayoutChanged = false;
            this.mcGridView4.Name = "mcGridView4";
            this.mcGridView4.OptionsBehavior.AutoExpandAllGroups = true;
            this.mcGridView4.OptionsLayout.Columns.StoreAppearance = true;
            this.mcGridView4.OptionsLayout.StoreAllOptions = true;
            this.mcGridView4.OptionsLayout.StoreAppearance = true;
            this.mcGridView4.OptionsLayout.StoreFormatRules = true;
            this.mcGridView4.OptionsMenu.EnableGroupRowMenu = true;
            this.mcGridView4.OptionsMenu.ShowConditionalFormattingItem = true;
            this.mcGridView4.OptionsMenu.ShowFooterItem = true;
            this.mcGridView4.OptionsMenu.ShowGroupSummaryEditorItem = true;
            this.mcGridView4.OptionsPrint.AutoWidth = false;
            this.mcGridView4.OptionsSelection.EnableAppearanceFocusedCell = false;
            this.mcGridView4.OptionsView.ColumnAutoWidth = false;
            this.mcGridView4.OptionsView.ColumnHeaderAutoHeight = DevExpress.Utils.DefaultBoolean.True;
            this.mcGridView4.OptionsView.RowAutoHeight = true;
            this.mcGridView4.OptionsView.ShowFooter = true;
            this.mcGridView4.OptionsView.ShowGroupedColumns = true;
            this.mcGridView4.OptionsView.ShowGroupPanel = false;
            this.mcGridView4.ParentFormName = null;
            this.mcGridView4.ReportName = null;
            this.mcGridView4.session = null;
            this.mcGridView4.SourceViewName = null;
            this.mcGridView4.ViewSubTitle = null;
            this.mcGridView4.ViewTitle = null;
            this.mcGridView4.XMLGridLayoutPath = null;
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
            this.colCostCenterId.Width = 93;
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
            this.colCostCenterName.Width = 456;
            // 
            // layoutControlItemJobOrder
            // 
            this.layoutControlItemJobOrder.Control = this.mcSearchLookUpEditJobOrder;
            this.layoutControlItemJobOrder.Location = new System.Drawing.Point(596, 174);
            this.layoutControlItemJobOrder.Name = "layoutControlItemJobOrder";
            this.layoutControlItemJobOrder.Size = new System.Drawing.Size(102, 66);
            this.layoutControlItemJobOrder.Text = "JO No";
            this.layoutControlItemJobOrder.TextAlignMode = DevExpress.XtraLayout.TextAlignModeItem.AutoSize;
            this.layoutControlItemJobOrder.TextSize = new System.Drawing.Size(30, 13);
            this.layoutControlItemJobOrder.TextToControlDistance = 5;
            // 
            // mcSearchLookUpEditJobOrder
            // 
            this.mcSearchLookUpEditJobOrder.Location = new System.Drawing.Point(643, 186);
            this.mcSearchLookUpEditJobOrder.Name = "mcSearchLookUpEditJobOrder";
            this.mcSearchLookUpEditJobOrder.Properties.Appearance.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.mcSearchLookUpEditJobOrder.Properties.Appearance.Options.UseFont = true;
            this.mcSearchLookUpEditJobOrder.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.mcSearchLookUpEditJobOrder.Properties.DataSource = this.xpDataViewJobOrder;
            this.mcSearchLookUpEditJobOrder.Properties.DisplayMember = "DocNo";
            this.mcSearchLookUpEditJobOrder.Properties.NullText = "";
            this.mcSearchLookUpEditJobOrder.Properties.PopupView = this.mcGridViewJobOrder;
            this.mcSearchLookUpEditJobOrder.Properties.ValueMember = "JobOrderId";
            this.mcSearchLookUpEditJobOrder.Size = new System.Drawing.Size(63, 26);
            this.mcSearchLookUpEditJobOrder.StyleController = this.layoutControl;
            this.mcSearchLookUpEditJobOrder.TabIndex = 34;
            this.mcSearchLookUpEditJobOrder.EditValueChanged += new System.EventHandler(this.mcSearchLookUpEditJobOrder_EditValueChanged);
            // 
            // xpDataViewJobOrder
            // 
            this.xpDataViewJobOrder.Properties.AddRange(new DevExpress.Xpo.DataViewProperty[] {
            new DevExpress.Xpo.DataViewProperty("JobOrderId", typeof(int)),
            new DevExpress.Xpo.DataViewProperty("DocNo", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("NameOfBuyer", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("TransactionDate", typeof(System.DateTime))});
            this.xpDataViewJobOrder.session = null;
            this.xpDataViewJobOrder.ViewName = "JobOrderHeaderView";
            this.xpDataViewJobOrder.WhereClause = null;
            // 
            // mcGridViewJobOrder
            // 
            this.mcGridViewJobOrder.Appearance.HeaderPanel.TextOptions.Trimming = DevExpress.Utils.Trimming.Word;
            this.mcGridViewJobOrder.Appearance.HeaderPanel.TextOptions.WordWrap = DevExpress.Utils.WordWrap.Wrap;
            this.mcGridViewJobOrder.AppearancePrint.Row.Options.UseBorderColor = true;
            this.mcGridViewJobOrder.AppearancePrint.Row.TextOptions.WordWrap = DevExpress.Utils.WordWrap.Wrap;
            this.mcGridViewJobOrder.Columns.AddRange(new DevExpress.XtraGrid.Columns.GridColumn[] {
            this.colJobOrderId,
            this.mcGridColumn57,
            this.mcGridColumn58,
            this.mcGridColumn59});
            this.mcGridViewJobOrder.FocusRectStyle = DevExpress.XtraGrid.Views.Grid.DrawFocusRectStyle.RowFocus;
            this.mcGridViewJobOrder.GridViewVisibleWidth = 0;
            this.mcGridViewJobOrder.IsLandscape = false;
            this.mcGridViewJobOrder.IsLayoutChanged = false;
            this.mcGridViewJobOrder.Name = "mcGridViewJobOrder";
            this.mcGridViewJobOrder.OptionsBehavior.AutoExpandAllGroups = true;
            this.mcGridViewJobOrder.OptionsLayout.Columns.StoreAppearance = true;
            this.mcGridViewJobOrder.OptionsLayout.StoreAllOptions = true;
            this.mcGridViewJobOrder.OptionsLayout.StoreAppearance = true;
            this.mcGridViewJobOrder.OptionsLayout.StoreFormatRules = true;
            this.mcGridViewJobOrder.OptionsMenu.EnableGroupRowMenu = true;
            this.mcGridViewJobOrder.OptionsMenu.ShowConditionalFormattingItem = true;
            this.mcGridViewJobOrder.OptionsMenu.ShowFooterItem = true;
            this.mcGridViewJobOrder.OptionsMenu.ShowGroupSummaryEditorItem = true;
            this.mcGridViewJobOrder.OptionsPrint.AutoWidth = false;
            this.mcGridViewJobOrder.OptionsSelection.EnableAppearanceFocusedCell = false;
            this.mcGridViewJobOrder.OptionsView.ColumnAutoWidth = false;
            this.mcGridViewJobOrder.OptionsView.ColumnHeaderAutoHeight = DevExpress.Utils.DefaultBoolean.True;
            this.mcGridViewJobOrder.OptionsView.RowAutoHeight = true;
            this.mcGridViewJobOrder.OptionsView.ShowFooter = true;
            this.mcGridViewJobOrder.OptionsView.ShowGroupedColumns = true;
            this.mcGridViewJobOrder.OptionsView.ShowGroupPanel = false;
            this.mcGridViewJobOrder.ParentFormName = null;
            this.mcGridViewJobOrder.ReportName = null;
            this.mcGridViewJobOrder.session = null;
            this.mcGridViewJobOrder.SortInfo.AddRange(new DevExpress.XtraGrid.Columns.GridColumnSortInfo[] {
            new DevExpress.XtraGrid.Columns.GridColumnSortInfo(this.colJobOrderId, DevExpress.Data.ColumnSortOrder.Ascending)});
            this.mcGridViewJobOrder.SourceViewName = null;
            this.mcGridViewJobOrder.ViewSubTitle = null;
            this.mcGridViewJobOrder.ViewTitle = null;
            this.mcGridViewJobOrder.XMLGridLayoutPath = null;
            // 
            // colJobOrderId
            // 
            this.colJobOrderId.AccessRoleIds = null;
            this.colJobOrderId.ColumnWidthRate = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.colJobOrderId.FieldName = "JobOrderId";
            this.colJobOrderId.IsVariableDisplayFormat = false;
            this.colJobOrderId.Name = "colJobOrderId";
            this.colJobOrderId.Visible = true;
            this.colJobOrderId.VisibleIndex = 3;
            // 
            // mcGridColumn57
            // 
            this.mcGridColumn57.AccessRoleIds = null;
            this.mcGridColumn57.ColumnWidthRate = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.mcGridColumn57.FieldName = "DocNo";
            this.mcGridColumn57.IsVariableDisplayFormat = false;
            this.mcGridColumn57.Name = "mcGridColumn57";
            this.mcGridColumn57.Visible = true;
            this.mcGridColumn57.VisibleIndex = 0;
            this.mcGridColumn57.Width = 118;
            // 
            // mcGridColumn58
            // 
            this.mcGridColumn58.AccessRoleIds = null;
            this.mcGridColumn58.ColumnWidthRate = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.mcGridColumn58.FieldName = "NameOfBuyer";
            this.mcGridColumn58.IsVariableDisplayFormat = false;
            this.mcGridColumn58.Name = "mcGridColumn58";
            this.mcGridColumn58.Visible = true;
            this.mcGridColumn58.VisibleIndex = 1;
            this.mcGridColumn58.Width = 584;
            // 
            // mcGridColumn59
            // 
            this.mcGridColumn59.AccessRoleIds = null;
            this.mcGridColumn59.ColumnWidthRate = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.mcGridColumn59.FieldName = "TransactionDate";
            this.mcGridColumn59.IsVariableDisplayFormat = false;
            this.mcGridColumn59.Name = "mcGridColumn59";
            this.mcGridColumn59.Visible = true;
            this.mcGridColumn59.VisibleIndex = 2;
            this.mcGridColumn59.Width = 108;
            // 
            // xctlCustomerHeader
            // 
            this.Appearance.BackColor = System.Drawing.Color.White;
            this.Appearance.Options.UseBackColor = true;
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.Cursor = System.Windows.Forms.Cursors.SizeAll;
            this.IsInCustomization = true;
            this.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.Name = "xctlCustomerHeader";
            this.Size = new System.Drawing.Size(1123, 260);
            this.Load += new System.EventHandler(this.xctlCustomerHeader_Load);
            ((System.ComponentModel.ISupportInitialize)(this.layoutControl)).EndInit();
            this.layoutControl.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.Root)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.xpDataViewCustomer1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.xpDataViewSalesOrderHeaderView)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.xpDataViewSalesPersons)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.enterpriseDataset)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItemEntityType)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItemPersonnel)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lookUpEditPersonnel.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItemReferenceDoc)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.textEditReferenceDoc.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItemAddress)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.textEditAddress.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItemDueDate)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dateEditDueDate.Properties.CalendarTimeProperties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dateEditDueDate.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItemIsDonotUpdateInventory)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.checkEditDonotUpdateInventory.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItemSalesman)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lookUpEditSalesman.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridView2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItemSalesDocNo)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lookUpEditSalesDocNo.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.xpDataViewSalesHeader)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.mcSearchLookUpEdit1View)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.documentInfoViewBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItemSoldto)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lookUpEditCustomer.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridView3)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.xpDataViewDRHeader)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItemPaymentTerms)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.spinEditPaymentTerms.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.textEditBuyerName.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.radioGroupCashPurchaseWithReceipt.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.checkEditIsGivediscount.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dateEditBuyerReferenceDocReceiptDate.Properties.CalendarTimeProperties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dateEditBuyerReferenceDocReceiptDate.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dateEditTransactionDate.Properties.CalendarTimeProperties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dateEditTransactionDate.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.checkEditSalesIsCredit.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.textEditDocNo.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.textEditCustomerReferenceDoc.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.textEditRemarks.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItemTransactionDate)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItemIsSalesCredit)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItemDRNo)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.searchLookUpEditDRNo.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.mcGridView3)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItemDocNo)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItemCustomerReference)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItemSalesOrder)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.textEditSalesOrder.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.mcGridView2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItemRemarks)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItemReferenceDocReceiptDate)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItemIsGiveDiscount)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItemCashPurchaseType)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItemBuyerName)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItemCashReceiptDoc)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lookUpEditPreparedBy.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItemPreparedBy)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.radioGroupCreditType.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItemCreditType)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.radioGroupBuyerAddress.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItemBuyerAddresses)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.mcSearchLookUpEditPRNo.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.xpDataViewPRHeader)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.mcGridView1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItemPRNo)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.xpDataViewCostCenter)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItemCostCenter)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lookUpEditCostCenter.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.mcGridView4)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItemJobOrder)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.mcSearchLookUpEditJobOrder.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.xpDataViewJobOrder)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.mcGridViewJobOrder)).EndInit();
            this.ResumeLayout(false);

        }

        private void layoutControlItemSalesOrder_Showing(object sender, EventArgs e)
        {
            if (this.xpDataViewSalesOrderHeaderView.Count == 0)
                this.LoadSalesOrders();
        }

        private void layoutControlItemPRNo_Showing(object sender, EventArgs e)
        {
            if (this.xpDataViewPRHeader.Count == 0)
                this.LoadPRHeaders();
        }

        private void layoutControlItemSalesDocNo_Showing(object sender, EventArgs e)
        {
            if (this.xpDataViewSalesHeader.Count == 0)
                this.LoadSales();
        }

        private void layoutControlItemSalesman_Showing(object sender, EventArgs e)
        {
            if (this.xpDataViewSalesPersons.Count == 0)
                this.LoadSalesPersons();
        }

        private void layoutControlItemSoldto_Showing(object sender, EventArgs e)
        {
           this.lookUpEditCustomer.Properties.DataSource = Globals.CustomerLookUp;
        }

        private void lookUpEditSalesDocNo_TextChanged(object sender, EventArgs e)
        {

        }

        private void lookUpEditSalesDocNo_EditValueChanging(object sender, ChangingEventArgs e)
        {

        }

        private void mcSearchLookUpEditJobOrder_EditValueChanged(object sender, EventArgs e)
        {
            if (sender != null)
            {
                McSearchLookUpEdit lok = sender as McSearchLookUpEdit;
                if (lok.EditValue != null)
                {

                    this.jobOrder = JobOrder.GetByJobOrderId(Convert.ToInt32(lok.EditValue));
                    if (this.jobOrder != null)
                    {
                        this.DocumentId = this.jobOrder.DocumentId;

                       // this.SalesIsCash = jobOrder.SaleIsCash;
                        this.checkEditSalesIsCredit.Checked = !this.SalesIsCash;
                        this.checkEditSalesIsCredit.EditValue = !this.SalesIsCash;
                        this.textEditCustomerReferenceDoc.EditValue = jobOrder.ReferenceDoc;
                       // this.TransactionId = jobOrder.TransactionId;
                        this.dateEditTransactionDate.EditValue = jobOrder.TransactionDate;
                        if (this.jobOrder.Remarks != null)
                            this.textEditRemarks.EditValue = jobOrder.Remarks;

                        if (jobOrder.CustomerId != null)
                        {
                            lookUpEditCustomer.EditValue = jobOrder.CustomerId;
                            CustomerId = jobOrder.CustomerId;
                            this.xctEntityType1.SetCustomerId(jobOrder.CustomerId);
                            if (customer.CustomerContactInfoId != null)
                            {
                                buyerAddress = new ContactInfo();
                                buyerAddress = buyerAddress.Load(Convert.ToInt32(customer.CustomerContactInfoId));

                                this.textEditAddress.Text = buyerAddress.Address1 + buyerAddress.Address2;
                            }
                        }
                        if (jobOrder.ContactId != null)
                        {
                            ContactId = jobOrder.ContactId;
                            Contact = Contact.GetByContactId(Convert.ToInt32(jobOrder.ContactId));
                            this.xctEntityType1.SetContactId(Convert.ToInt32(jobOrder.ContactId));
                            if (Contact.ContactInfoId != null)
                            {
                                buyerAddress = new ContactInfo();
                                buyerAddress = buyerAddress.Load(Convert.ToInt32(Contact.ContactInfoId));

                                this.textEditAddress.Text = buyerAddress.Address1 + buyerAddress.Address2;
                            }
                        }
                        if (jobOrder.PersonnelId != null)
                        {
                            PersonnelId = jobOrder.PersonnelId;
                            this.xctEntityType1.SetPersonnelId(Convert.ToInt32(jobOrder.PersonnelId));
                            Personnel = Personnel.GetByPersonnelId(Convert.ToInt32(jobOrder.PersonnelId));
                            if (Personnel.ContactInfoId != null)
                            {
                                buyerAddress = new ContactInfo();
                                buyerAddress = buyerAddress.Load(Convert.ToInt32(Personnel.ContactInfoId));

                                this.textEditAddress.Text = buyerAddress.Address1 + buyerAddress.Address2;
                            }
                        }
                        if (jobOrder.ClientId != null)
                        {
                            ClientId = jobOrder.ClientId;
                            this.xctEntityType1.SetClientId(Convert.ToInt32(jobOrder.ClientId));
                            Client = Client.GetByClientId(Convert.ToInt32(jobOrder.ClientId));
                            if (Client.ClientContactInfoId > 0)
                            {
                                buyerAddress = new ContactInfo();
                                buyerAddress = buyerAddress.Load(Convert.ToInt32(Client.ClientContactInfoId));

                                this.textEditAddress.Text = buyerAddress.Address1 + buyerAddress.Address2;
                            }
                        }
                        if (jobOrder.SubsidiaryAccountId != null)
                        {
                            SubsidiaryAccountId = jobOrder.SubsidiaryAccountId;
                            this.xctEntityType1.SetSubsidiaryAccountId(Convert.ToInt32(jobOrder.SubsidiaryAccountId));
                            SubsidiaryAccount = SubsidiaryAccount.GetBySubsidiaryAccountId(Convert.ToInt32(jobOrder.SubsidiaryAccountId));
                            if (SubsidiaryAccount.ContactInfoId != null)
                            {
                                buyerAddress = new ContactInfo();
                                buyerAddress = buyerAddress.Load(Convert.ToInt32(SubsidiaryAccount.ContactInfoId));

                                this.textEditAddress.Text = buyerAddress.Address1 + buyerAddress.Address2;
                            }
                        }
                        if (jobOrder.ProviderId != null)
                        {
                            ProviderId = jobOrder.ProviderId;
                            this.xctEntityType1.SetProviderId(Convert.ToInt32(jobOrder.ProviderId));
                            Provider = Provider.GetByProviderId(Convert.ToInt32(jobOrder.ProviderId));
                            if (Provider.ContactInfoId != null)
                            {
                                buyerAddress = new ContactInfo();
                                buyerAddress = buyerAddress.Load(Convert.ToInt32(Provider.ContactInfoId));

                                this.textEditAddress.Text = buyerAddress.Address1 + buyerAddress.Address2;
                            }
                        }

                        if (jobOrder.MemberId != null)
                        {
                            MemberId = jobOrder.MemberId;
                            this.xctEntityType1.SetMemberId(Convert.ToInt32(jobOrder.MemberId));
                            Member = Member.GetByMemberId(Convert.ToInt32(jobOrder.MemberId));
                            if (Member.ContactInfoId != null)
                            {
                                buyerAddress = new ContactInfo();
                                buyerAddress = buyerAddress.Load(Convert.ToInt32(Member.ContactInfoId));

                                this.textEditAddress.Text = buyerAddress.Address1 + buyerAddress.Address2;
                            }
                        }

                        if (jobOrder.TransactedBy > 0)
                            lookUpEditSalesman.EditValue = jobOrder.TransactedBy;
                        if (jobOrder.CostCenterId!=null)
                            this.lookUpEditCostCenter.EditValue= jobOrder.CostCenterId;

                        //      this.textEditDocNo.EditValue = (DocumentInfoView.GetByDocumentId(jobOrder.DocumentId)).DocNo;
                        //lok.Text = this.textEditDocNo.EditValue.ToString();
                        // SetNameClass(jobOrder);


                        if (arg == null)
                            arg = new Enterprise.Controls.CustomerHeaderEventArgs();
                        arg.JobOrder = this.jobOrder;
                        RaiseOnJobOrderSelectedEvent();
                    }
                }
            }

        }

        private void xctEntityType1_Load(object sender, EventArgs e)
        {

        }

        private void xctEntityType1_OnClientSelectedEvent(object sender, EventArgs e)
        {

        }

        private void textEditDocNo_EditValueChanged(object sender, EventArgs e)
        {

        }

        private void checkEditDonotUpdateInventory_CheckedChanged(object sender, EventArgs e)
        {
            if (updateInventoryEventArg == null)
                updateInventoryEventArg = new UpdateInventoryEventArgs();
            updateInventoryEventArg.IsDoNotUpdateInventory = this.checkEditDonotUpdateInventory.Checked;
            
            RaiseOnIsDoNotUpdateInventorySelectedEvent();

           
        }
        //protected override void layoutControl_PopupMenuShowing(object sender, DevExpress.XtraLayout.PopupMenuShowingEventArgs e)
        //{
        //    base.layoutControl_PopupMenuShowing(sender, e);
        //}
    }
}