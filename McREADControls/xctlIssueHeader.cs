using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Text;
using System.Windows.Forms;
using DevExpress.XtraEditors;
using DevExpress.Xpo;
using Enterprise.Types.GeneratedTypes.XPO;
using Enterprise.Types.Generated.XPO.Coop;
using DevExpress.Xpo.DB;
using DevExpress.XtraGrid.Views.Grid;
using Enterprise.Controls.Helpers;
using McREAD.Utilities;

namespace Enterprise.Controls
{
    public partial class xctlIssueHeader : DevExpress.XtraEditors.XtraUserControl
    {


        public xctlIssueHeader()
        {
            InitializeComponent();
            this.session1 = new Session();
            this.layoutControl1.SetLayoutControlDefaultOptions();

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


        public delegate void OnIssuanceTypeSetEventHandler(object sender, EventArgs e);

        // Declare the event.
        public event OnIssuanceTypeSetEventHandler OnIssuanceTypeSetEvent;

        // Wrap the event in a protected virtual method
        // to enable derived classes to raise the event.
        protected virtual void RaiseOnIssuanceTypeSetEvent()
        {
            // Raise the event by using the () operator.
            if (OnIssuanceTypeSetEvent != null)
                OnIssuanceTypeSetEvent(this, new EventArgs());
        }

        // Declare the delegate (if using non-generic pattern).
        public delegate void OnIssueHeaderUpdatedEventHandler(object sender, EventArgs e);

        // Declare the event.
        public event OnIssueHeaderUpdatedEventHandler OnIssueHeaderUpdatedEvent;

        // Wrap the event in a Issueotected virtual method
        // to enable derived classes to raise the event.
        protected virtual void RaiseOnIssueHeaderUpdatedEvent()
        {
            // Raise the event by using the () operator.
            if (OnIssueHeaderUpdatedEvent != null)
                OnIssueHeaderUpdatedEvent(this, new EventArgs());
        }
        // Declare the delegate (if using non-generic pattern).
        public delegate void OnVATableUpdatedEventHandler(object sender, EventArgs e);

        // Declare the event.
        public event OnVATableUpdatedEventHandler OnVATableUpdatedEvent;

        // Wrap the event in a Issueotected virtual method
        // to enable derived classes to raise the event.
        protected virtual void RaiseOnVATableUpdatedEvent()
        {
            // Raise the event by using the () operator.
            if (OnVATableUpdatedEvent != null)
                OnVATableUpdatedEvent(this, new EventArgs());
        }       // Fields...


        #region "event definition"

        //// Declare the delegate (if using non-generic pattern).
        //public delegate void OnTransactionDateChangedEventHandler(object sender, EventArgs e);

        //// Declare the event.
        //public event OnTransactionDateChangedEventHandler OnTransactionDateChangedEvent;

        //// Wrap the event in a protected virtual method
        //// to enable derived classes to raise the event.
        //protected virtual void RaiseOnTransactionDateChangedEvent()
        //{
        //    // Raise the event by using the () operator.
        //    if (OnTransactionDateChangedEvent != null)
        //        OnTransactionDateChangedEvent(this, arg);
        //}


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

        #endregion



        private TransactionLog _TransactionLog;
        private Personnel _LoggedUser;
        private Nullable<int> _IssuedBy;
        private Nullable<int> _IssuanceTypeId;
        private StockIssuance _StockIssuance;
        private DocumentLog _Document;
        private string _DocNo;
        private string _DocumentCode;
        private string _Remarks;
        private int _StockIssuanceId;
        private DateTime _TransactionDate;
        private string _IssueToName;
        private Nullable<int> _ProviderId;
        private Nullable<int> _PersonnelId;
        private Nullable<int> _ContactId;
        private Nullable<int> _CustomerId;
        private bool _IsIssueToPersonnel;
        private bool _IsIssueToSupplier;
        private bool _IsIssueToCustomer;
        private bool _IsIssueToContact;
        private bool _IsIssueToMember;

        public bool IsEdit
        {
            get;
            set;
        }
        //public string DocCode
        //{
        //    get;
        //    set;
        //}

        public int? BranchId
        {
            get;
            set;
        }
        public int WarehouseID
        {
            get;
            set;
        }

        public void LoadWarehouse()
        {
            if (!Enterprise.Controls.Globals.IsInDesignMode())
                this.xpDataViewWarehouse1.LoadData();
        }

        public void LoadSalesPersons()
        {
            if (!this.IsInDesignMode())
            {
                string strSQL = "SELECT " +
  McREAD.Utilities.MoreFunctions.GetFields(this.xpDataViewSalesPersons) + " FROM SalesPersonsView ";
                SelectedData salesPersons = new Session().ExecuteQuery(strSQL);
                this.xpDataViewSalesPersons.LoadData(salesPersons);
            }
        }
        public DocumentLog Document
        {
            get { return _Document; }
            set { _Document = value; }
        }

        public string Remarks
        {
            get { return _Remarks; }
            set
            {
                _Remarks = value;
            }
        }

        public int StockIssuanceId
        {
            get { return _StockIssuanceId; }
            set
            {
                _StockIssuanceId = value;
            }
        }

        public DateTime TransactionDate
        {
            get { return _TransactionDate; }
            set { _TransactionDate = value; }
        }

        public string IssueToName
        {
            get { return _IssueToName; }
            set
            {
                _IssueToName = value;
            }
        }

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

        public Nullable<int> CustomerId
        {
            get { return _CustomerId; }
            set
            {
                _CustomerId = value;
            }
        }

        public bool IsIssueToContact
        {
            get { return _IsIssueToContact; }
            set
            {
                _IsIssueToContact = value;
                _IsIssueToCustomer = !value;
                _IsIssueToPersonnel = !value;
                _IsIssueToSupplier = !value;
                _IsIssueToMember = !value;
                _IsIssueToBranch = !value;
            }
        }

        public bool IsIssueToCustomer
        {
            get { return _IsIssueToCustomer; }
            set
            {
                _IsIssueToCustomer = value;
                _IsIssueToContact = !value;
                _IsIssueToPersonnel = !value;
                _IsIssueToSupplier = !value;
                _IsIssueToMember = !value;
                _IsIssueToBranch = !value;
            }
        }

        public bool IsIssueToSupplier
        {
            get { return _IsIssueToSupplier; }
            set
            {
                _IsIssueToSupplier = value;
                _IsIssueToContact = !value;
                _IsIssueToCustomer = !value;
                _IsIssueToPersonnel = !value;
                _IsIssueToMember = !value;
                _IsIssueToBranch = !value;
            }
        }


        public bool IsIssueToPersonnel
        {
            get { return _IsIssueToPersonnel; }
            set
            {
                _IsIssueToPersonnel = value;
                _IsIssueToContact = !value;
                _IsIssueToCustomer = !value;
                _IsIssueToSupplier = !value;
                _IsIssueToMember = !value;
                _IsIssueToBranch = !value;
            }
        }
        public bool IsIssueToMember
        {
            get { return _IsIssueToMember; }
            set
            {
                _IsIssueToMember = value;
                _IsIssueToPersonnel = !value;
                _IsIssueToContact = !value;
                _IsIssueToCustomer = !value;
                _IsIssueToSupplier = !value;
                _IsIssueToBranch = !value;
            }
        }

        bool _IsIssueToBranch;
        public bool IsIssueToBranch
        {
            get { return _IsIssueToBranch; }
            set
            {
                _IsIssueToBranch = value;
                _IsIssueToMember = !value;
                _IsIssueToPersonnel = !value;
                _IsIssueToContact = !value;
                _IsIssueToCustomer = !value;
                _IsIssueToSupplier = !value;
            }
        }
        public Nullable<int> IssuanceTypeId
        {
            get { return _IssuanceTypeId; }
            set
            {
                _IssuanceTypeId = value;
            }
        }


        public Nullable<int> IssuedBy
        {
            get { return _IssuedBy; }
            set
            {
                _IssuedBy = value;
            }
        }

        int? _RequestedBy;
        public int? RequestedBy
        {
            get { return _RequestedBy; }
            set { _RequestedBy = value; }
        }

        public string DocCode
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

        public string ReferenceDoc
        {
            get;
            set;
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

        public StockIssuance StockIssuance
        {
            get { return _StockIssuance; }
            set { _StockIssuance = value; }
        }
        private void textEditName_Click(object sender, EventArgs e)
        {

        }
        public void ShowIssueToDialog()
        {
            if (IsIssueToContact)
            {
                xdlgContacts xdlg = new xdlgContacts();
                xdlg.ShowDialog();
                if (xdlg.DialogResult == DialogResult.OK)
                {
                    this.ContactId = xdlg.ContactId;
                    this.IssueToName = xdlg.ContactName;
                }
            }
            if (IsIssueToCustomer)
            {
                xdlgCustomers xdlg = new xdlgCustomers();
                xdlg.ShowDialog();
                if (xdlg.DialogResult == DialogResult.OK)
                {
                    this.CustomerId = xdlg.CustomerId;
                    this.IssueToName = xdlg.CustomerName;
                }
            }
            if (IsIssueToPersonnel)
            {
                xDlgPersonnel xdlg = new xDlgPersonnel();
                xdlg.ShowDialog();
                if (xdlg.DialogResult == DialogResult.OK)
                {
                    this.PersonnelId = xdlg.PersonnelId;
                    this.IssueToName = xdlg.PersonName;
                }
            }
            if (IsIssueToSupplier)
            {
                xdlgProviders xdlg = new xdlgProviders();
                xdlg.ShowDialog();
                if (xdlg.DialogResult == DialogResult.OK)
                {
                    this.ProviderId = xdlg.ProviderId;
                    this.IssueToName = xdlg.ProviderName;
                }
            }

            this.textEditName.EditValue = this.IssueToName;
        }

        private void dateEditTransactionDate_EditValueChanged(object sender, EventArgs e)
        {
            this.TransactionDate = Convert.ToDateTime(this.dateEditTransactionDate.EditValue);
            RaiseOnTransactionDateChangedEvent();
        }

        private void lookUpEditIssueType_EditValueChanged(object sender, EventArgs e)
        {
            this.IssuanceTypeId = Convert.ToInt32(this.lookUpEditIssueType.EditValue);
            //  StockIssuanceType issueType = StockIssuanceType.GetByIssuanceTypeId(Convert.ToInt32(this.IssuanceTypeId));

            RaiseOnIssuanceTypeSetEvent();
        }

        private void textEditName_DoubleClick(object sender, EventArgs e)
        {
            ShowIssueToDialog();

        }

        private void radioGroupNameClass_EditValueChanged(object sender, EventArgs e)
        {
            if (radioGroupNameClass.EditValue.ToString().ToLower() == "customer")
                IsIssueToCustomer = true;
            if (radioGroupNameClass.EditValue.ToString().ToLower() == "contact")
                IsIssueToContact = true;
            if (radioGroupNameClass.EditValue.ToString().ToLower() == "personnel")
                IsIssueToPersonnel = true;
            if (radioGroupNameClass.EditValue.ToString().ToLower() == "provider")
                IsIssueToSupplier = true;
            ShowIssueToDialog();


        }

        public StockIssuance SaveIssueHeader(bool IsEditOnly = false)
        {
            if (!IsEditOnly)
            {
                this.Document = new DocumentLog();
                this.TransactionLog = new TransactionLog();
                this.StockIssuance = new StockIssuance();
                this.LoggedUser = this.Tag as Personnel;
                this.StockIssuance.IssueToName = this.IssueToName;
                this.StockIssuance.DocumentId = this.Document.GetNextDocNo(this.DocCode, Globals.LoggedPersonnel.PersonnelId, this.TransactionDate, Globals.DefaultBranch.BranchId, XpoDefault.Session, 0, Convert.ToString(this.textEditReferenceDoc.EditValue), Convert.ToString(this.textEditReferenceDoc2.EditValue));

                this.TransactionLog.GetTransactionLogId(Convert.ToInt32(Globals.LoggedPersonnel.PersonnelId), Convert.ToDateTime(this.dateEditTransactionDate.EditValue), this.Document.DocNo + ", " + Convert.ToString(this.IssueToName), "Issuance-Entry", hostBranch: Globals.DefaultBranch, MACAddress: Enterprise.Controls.Globals.System_MAC_Address, documentId: StockIssuance.DocumentId);
                this.StockIssuance.HostBranchId = Enterprise.Controls.Globals.DefaultBranch.BranchId;
                this.StockIssuance.TransactionId = this.TransactionLog.TransactionId;
            }

            this.StockIssuance.IsVATable = this.checkEditIsVATable.Checked;

            if (IsIssueToContact)

                this.StockIssuance.ContactId = this.ContactId;

            if (IsIssueToCustomer)
                this.StockIssuance.CustomerId = this.CustomerId;
            if (IsIssueToPersonnel)
                this.StockIssuance.PersonnelId = this.PersonnelId;
            if (IsIssueToSupplier)
                this.StockIssuance.ProviderId = this.ProviderId;

            if (IsIssueToBranch)
                this.StockIssuance.BranchId = this.BranchId;

            this.StockIssuance.TransactionDate = this.TransactionDate;

            if (this.IssuanceTypeId != 0)
                this.StockIssuance.IssuanceTypeId = this.IssuanceTypeId;

            if (this.IssuedBy != null)
                this.StockIssuance.StockIssuedBy = this.IssuedBy;
            else
                this.StockIssuance.StockIssuedBy = Globals.LoggedPersonnel.PersonnelId;

            this.StockIssuance.Remarks = this.Remarks;
            this.StockIssuance.IssueToName = this.IssueToName;
            if (this.textEditReferenceDoc.EditValue != null)
                this.StockIssuance.ReferenceDoc = this.textEditReferenceDoc.EditValue.ToString();
            if (this.lookUpEditReqstdBy.EditValue != null)
                this.StockIssuance.SellerId = Convert.ToInt32(this.lookUpEditReqstdBy.EditValue);
            this.StockIssuance.Save();
            if (!IsEditOnly)
                //           this.textEditDocNo.EditValue = this.Document.DocumentId;
                this.textEditDocNo.EditValue = this.StockIssuance.StockIssuanceId;
            // RaiseOnIssueHeaderUpdatedEvent();
            return this.StockIssuance;
        }

        private void lookUpEdit1_EditValueChanged(object sender, EventArgs e)
        {
            this.IssuedBy = Convert.ToInt32(this.lookUpEditIssuedBy.EditValue);
        }

        private void textEditRemarks_EditValueChanged(object sender, EventArgs e)
        {
            this.Remarks = Convert.ToString(this.textEditRemarks.Text);
        }

        private void xctlIssueHeader_Load(object sender, EventArgs e)
        {
            this.DocCode = Enterprise.Controls.DocumentTypeCodes.WithdrawalSlipDocumentCode;
            this.dateEditTransactionDate.EditValue = DateTime.Now;
            if (!this.IsInDesignMode())
            {
                this.lookUpEditWarehouse.EditValue = Globals.DefaultBranch.WarehouseId;

            }
        }

        public void RestoreLayout(string rootLayoutControlName, bool IsRestoreFromCommon = false)
        {
            //FormHelper.RestoreChildControlSettings(this);
            RegistryTools.LoadChildSettings(Application.CompanyName + "\\" + Application.ProductName, this);

            McREAD.Utilities.CFunctions.RestoreLayoutFromXML(rootLayoutControlName + this.Name.ToString(), ref this.layoutControl1, HomeFolder: Enterprise.Controls.Globals.SettingsFolder, IsRestoreFromCommon: IsRestoreFromCommon);

        }

        public void SaveLayout(string rootLayoutControlName, bool IsSaveToCommon = false)
        {
            FormHelper.SaveChildControlSettings(this);
            RegistryTools.SaveChildSettings(Application.CompanyName + "\\" + Application.ProductName, this);

            McREAD.Utilities.CFunctions.SaveLayoutToXML(rootLayoutControlName + this.Name.ToString(), this.layoutControl1, HomeFolder: Enterprise.Controls.Globals.SettingsFolder, IsSaveToCommon: IsSaveToCommon);


        }

        private void lookUpEditWarehouse_EditValueChanged(object sender, EventArgs e)
        {
            LookUpEdit look = (LookUpEdit)sender;
            WarehouseID = (int)look.EditValue;
            RaiseOnWarehouseSelectedEvent();

        }

        public void LoadRef()
        {
            if (!Enterprise.Controls.Globals.IsInDesignMode())
            {
                this.xpDataViewWarehouse1.LoadData();
                this.xpCollectionIssueType = new XPCollection(new Session(), typeof(Enterprise.Types.GeneratedTypes.XPO.StockIssuanceType));
                this.xpCollectionPersonnel = new XPCollection(new Session(), typeof(Enterprise.Types.GeneratedTypes.XPO.Personnel));
                this.LoadSalesPersons();
                this.LoadIssuanceHeader();
                this.xpDataViewSalesHeader.session = new Session();
                this.xpDataViewSalesHeader.PopulateProperties();
                this.lookUpEditSalesHeader.Properties.DataSource = this.xpDataViewSalesHeader;
            }

        }


        public string WhereClause = null;
        public void LoadIssuanceHeader()
        {
            if (!this.IsInDesignMode())
            {
                string strSQL = "SELECT " +
    McREAD.Utilities.MoreFunctions.GetFields(this.xpDataViewStockIssuanceHeader) + " FROM StockIssuanceHeaderView ";
                if (WhereClause != null)
                    strSQL += " WHERE " + WhereClause;

                SelectedData stockIssuanceHeaders = new Session().ExecuteQuery(strSQL);


                this.xpDataViewStockIssuanceHeader.LoadData(stockIssuanceHeaders);
            }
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


        public void SaveIssuanceToVoucher(xctlIssueHeader xctlIssueHeader1, xctlIssueDetail xctlIssueDetail1)
        {
            VoucherHeader voucherHeader = new VoucherHeader();
            voucherHeader.DocumentId = xctlIssueHeader1.StockIssuance.DocumentId;
            voucherHeader.TransactionId = xctlIssueHeader1.StockIssuance.TransactionId;
            voucherHeader.TransactionDate = xctlIssueHeader1.StockIssuance.TransactionDate;
            voucherHeader.CustomerId = xctlIssueHeader1.StockIssuance.CustomerId;
            voucherHeader.PersonnelId = xctlIssueHeader1.StockIssuance.PersonnelId;
            voucherHeader.ContactId = xctlIssueHeader1.StockIssuance.ContactId;
            voucherHeader.ProviderId = xctlIssueHeader1.StockIssuance.ProviderId;
            voucherHeader.HostBranchId = Enterprise.Controls.Globals.DefaultBranch.BranchId;
            voucherHeader.Name = xctlIssueHeader1.IssueToName;
            voucherHeader.DatePrepared = DateTime.Now;
            voucherHeader.Particulars = "Stock Issuance";
            voucherHeader.IsValidated = true;
            voucherHeader.IsCancelled = false;
            voucherHeader.PreparedBy = Enterprise.Controls.Globals.LoggedPersonnel.PersonName;
            voucherHeader.Save();

            VoucherDetail voucherDetail = new VoucherDetail();
            voucherDetail.VoucherId = voucherHeader.VoucherId;
            voucherDetail.TransactionDate = voucherHeader.TransactionDate;
            voucherDetail.CustomerId = voucherHeader.CustomerId;
            voucherDetail.PersonnelId = xctlIssueHeader1.StockIssuance.PersonnelId;
            voucherDetail.ContactId = xctlIssueHeader1.StockIssuance.ContactId;
            voucherDetail.ProviderId = xctlIssueHeader1.StockIssuance.ProviderId;
            voucherDetail.IsCancelled = false;
            voucherDetail.Debit = Math.Abs(Convert.ToDecimal(xctlIssueDetail1.TotalCost));
            voucherDetail.Credit = 0;
            voucherDetail.AccountId = Convert.ToInt32(Globals.CompanyAccountSetup.CostOfGoodsSoldId);
            voucherDetail.Save();
            // voucherDetail.Commit();


            //if (xctlSalesFooter1.TotalDiscount > 0)
            //{
            //    voucherDetail.VoucherDetailId = 0;
            //    voucherDetail.Debit = Convert.ToDecimal(xctlSalesFooter1.TotalDiscount);
            //    voucherDetail.Credit = 0;
            //    voucherDetail.AccountId = accSetup.SalesDiscountsId;
            //    voucherDetail.Save();
            //    // voucherDetail.Commit();
            //}


            voucherDetail.VoucherDetailId = 0;
            voucherDetail.Debit = 0;
            voucherDetail.Credit = Math.Abs(Convert.ToDecimal(xctlIssueDetail1.TotalCost));
            voucherDetail.AccountId = (int)Enterprise.Controls.Globals.CompanyAccountSetup.MerchandiseInventoryId;
            voucherDetail.Save();

        }

        public void ClearItems()
        {
            this.CustomerId = null;
            this.ContactId = null;
            this.ProviderId = null;
            this.PersonnelId = null;
            this.textEditDocNo.EditValue = null;
            this.textEditName.EditValue = null;
            this.textEditReferenceDoc.EditValue = null;
            this.textEditReferenceDoc2.EditValue = "PO ";
            this.lookUpEditIssuedBy.EditValue = null;
            this.lookUpEditIssueType.EditValue = null;
            this.lookUpEditWarehouse.EditValue = Globals.DefaultBranch.WarehouseId;

        }

        public bool IsValid()
        {
            if (IssueToName != null)
                if (IssuanceTypeId != 0)
                    return true;
                else
                    this.lookUpEditIssueType.BackColor = Color.Azure;
            else
                this.textEditName.BackColor = Color.Azure;

            MessageBox.Show("Please supply required fields");
            return false;
        }

        private void lookUpEditReqstdBy_EditValueChanged(object sender, EventArgs e)
        {
            SearchLookUpEdit look = (SearchLookUpEdit)sender;
            _RequestedBy = (int)look.EditValue;
        }

        public void SetDefaultNameClass(string classname)
        {
            this.radioGroupNameClass.EditValue = classname;
        }

        public void SetDefaultIssueType(int? IssueTypeId = null)
        {
            if (IssueTypeId != null)
                this.lookUpEditIssueType.EditValue = IssueTypeId;
        }

        private void lookUpEditReqstdBy_CloseUp(object sender, DevExpress.XtraEditors.Controls.CloseUpEventArgs e)
        {
            GridView view = (sender as SearchLookUpEdit).Properties.View;
            view.ClearColumnsFilter();
            this.searchLookUpEditRequestedByView.ClearColumnsFilter();
            McREAD.Utilities.CFunctions.SaveLayoutToXML(this.Name + this.searchLookUpEditRequestedByView.Name, view);
            //this.searchLookUpEditRequestedByView.ClearColumnsFilter();
        }

        private void lookUpEditReqstdBy_Popup(object sender, EventArgs e)
        {
            GridView view = (sender as SearchLookUpEdit).Properties.View;
            //McREAD.Utilities.CFunctions.RestoreLayoutFromXML(this.Name + this.searchLookUpEditRequestedByView.Name, view);
            //this.searchLookUpEditRequestedByView.filter
        }

        private void textEditName_EditValueChanged(object sender, EventArgs e)
        {
            TextEdit txt = (TextEdit)sender;
            if (txt.EditValue != null)
                this.IssueToName = txt.EditValue.ToString();
        }

        private void textEditReferenceDoc_EditValueChanged(object sender, EventArgs e)
        {
            TextEdit txt = (TextEdit)sender;
            if (txt.EditValue != null)
                this.ReferenceDoc = txt.EditValue.ToString();

        }

        public void GetNextDocNo()
        {
            DocumentType docType = new DocumentType();
            docType.DocCode = this.DocCode;
            this.textEditDocNo.Properties.NullText = docType.GetNextDocNo(ref docType);
        }

        // public StockIssuance StockIssuance = null;
        private void textEditDocNo_EditValueChanged(object sender, EventArgs e)
        {
            if (IsEdit)
            {
                SearchLookUpEdit snd = (SearchLookUpEdit)sender;
                this.StockIssuance = StockIssuance.GetByStockIssuanceId(Convert.ToInt32(snd.EditValue));
                RaiseOnIssueHeaderUpdatedEvent();
            }
        }

        public void LoadStockIssuanceHeaderEntries()
        {
            if (this.StockIssuance != null)
            {
                this.textEditName.EditValue = this.StockIssuance.IssueToName;
                this.dateEditTransactionDate.EditValue = this.StockIssuance.TransactionDate;
                this.lookUpEditReqstdBy.EditValue = this.StockIssuance.SellerId;
                this.lookUpEditIssuedBy.EditValue = this.StockIssuance.StockIssuedBy;
                this.lookUpEditIssueType.EditValue = this.StockIssuance.IssuanceTypeId;
                this.textEditReferenceDoc.EditValue = this.StockIssuance.ReferenceDoc;
                this.checkEditIsVATable.Checked = this.StockIssuance.IsVATable;
                this.textEditRemarks.EditValue = this.StockIssuance.Remarks;
                DocumentLog docLog = DocumentLog.GetByDocumentId((int)this.StockIssuance.DocumentId);
                if (docLog != null)
                {
                    this.textEditReferenceDoc.EditValue = docLog.ReferenceDoc;
                    this.textEditReferenceDoc2.EditValue = docLog.ReferenceDoc2;
                }
            }
        }

        public bool IsVATable
        {
            get;
            set;
        }
        private void checkEditIsVATable_CheckedChanged(object sender, EventArgs e)
        {
            CheckEdit sndr = (CheckEdit)sender;
            this.IsVATable = sndr.Checked;
            RaiseOnVATableUpdatedEvent();
        }

        private void searchLookUpEditView_PopupMenuShowing(object sender, PopupMenuShowingEventArgs e)
        {
            GridView view = sender as GridView;
            view.GridView_PopupMenuShowing(sender, e);
        }

        #region "EntitySelection"

        private ContactInfo buyerAddress;
        private TextEdit textEditAddress;

        public Branch Branch
        { get; set; }

        public Customer Customer { get; private set; }
        public Contact Contact { get; private set; }
        public Personnel Personnel { get; private set; }
        public Enterprise.Types.Generated.XPO.Coop.Member Member { get; private set; }
        public Provider Provider { get; private set; }
        public SubsidiaryAccount Subsidiary { get; private set; }

        private void xctlNameType1_OnContactSelectedEvent(object sender, EventArgs e)
        {
            this.Provider = null;
            this.Personnel = null;
            this.Contact = null;
            this.Customer = null;
            this.Member = null;
            this.Branch = null;
            this.Subsidiary = null;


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

        private void xctlNameType1_OnProviderSelectedEvent(object sender, EventArgs e)
        {
            this.Provider = null;
            this.Personnel = null;
            this.Contact = null;
            this.Customer = null;
            this.Member = null;
            this.Branch = null;
            this.Subsidiary = null;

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
                            this.textEditAddress.Text = buyerAddress.Address1 + buyerAddress.Address2;
                        RaiseOnProviderSelectedEvent();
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
                        RaiseOnSubsidiarySelectedEvent();

                    }

                }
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

        private void xctlNameType1_OnBranchSelectedEvent(object sender, EventArgs e)
        {
            this.Provider = null;
            this.Personnel = null;
            this.Contact = null;
            this.Customer = null;
            this.Member = null;
            this.Branch = null;
            this.Subsidiary = null;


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
                            this.textEditAddress.Text = buyerAddress.Address1 + buyerAddress.Address2;
                        RaiseOnBranchSelectedEvent();

                    }

                }
            }

        }
        #endregion "Entity Selection"
        private CustomerHeaderEventArgs arg = null;

        private void lookUpEditSalesHeader_EditValueChanged(object sender, EventArgs e)
        {
            if (sender != null)
            {
                SearchLookUpEdit lok = sender as SearchLookUpEdit;
                if (lok.EditValue != null)
                {
                    if (arg == null)
                        arg = new Enterprise.Controls.CustomerHeaderEventArgs();
                    arg.SalesHeader = SalesHeader.GetBySalesHeaderId(Convert.ToInt32(lok.EditValue));
                    arg.WarehouseId = this.WarehouseID;

                    this.dateEditTransactionDate.EditValue = arg.SalesHeader.TransactionDate;
                    this.CustomerId = CustomerId;

                    this.xctlEntityType1.SetCustomerId((int)arg.SalesHeader.CustomerId);
                    //if (customer.CustomerContactInfoId != null)
                    //{
                    //    buyerAddress = new ContactInfo();
                    //    buyerAddress = buyerAddress.Load(Convert.ToInt32(customer.CustomerContactInfoId));

                    //    this.textEditAddress.Text = buyerAddress.Address1 + buyerAddress.Address2;
                    //}
                    RaiseOnSalesHeaderSelectedEvent();

                }
            }
        }


    }
}
