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
using Enterprise.Controls.Helpers;

namespace Enterprise.Controls
{
    public partial class xctlAdjustHeader : DevExpress.XtraEditors.XtraUserControl
    {
        public xctlAdjustHeader()
        {
            InitializeComponent();
            this.session1 = new Session();
            this.layoutControlAdjustHeader.SetLayoutControlDefaultOptions();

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
        public delegate void OnAdjustHeaderUpdatedEventHandler(object sender, EventArgs e);

        // Declare the event.
        public event OnAdjustHeaderUpdatedEventHandler OnAdjustHeaderUpdatedEvent;

        // Wrap the event in a Adjustotected virtual method
        // to enable derived classes to raise the event.
        protected virtual void RaiseOnAdjustHeaderUpdatedEvent()
        {
            // Raise the event by using the () operator.
            if (OnAdjustHeaderUpdatedEvent != null)
                OnAdjustHeaderUpdatedEvent(this, new EventArgs());
        }
        // Fields...
          private TransactionLog _TransactionLog;
        private Personnel _LoggedUser;
        private Nullable<int> _AdjustdBy;
        private Nullable<int> _AdjustmentTypeId;
        private StockAdjustment _StockAdjustment;
        private DocumentLog _Document;
        private string _DocNo;
        private string _DocumentCode;
        private string _Remarks;
        private int _StockAdjustmentId;
        private DateTime _TransactionDate;
        private string _AdjustToName;
        private Nullable<int> _ProviderId;
        private Nullable<int> _PersonnelId;
        private Nullable<int> _ContactId;
        private Nullable<int> _CustomerId;
        private bool _IsAdjustToPersonnel;
        private bool _IsAdjustToSupplier;
        private bool _IsAdjustToCustomer;
        private bool _IsAdjustToContact;

        public int WarehouseID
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
      
        public string Remarks
        {
            get { return _Remarks; }
            set
            {
                _Remarks = value;
            }
        }

        

        public int StockAdjustmentId
        {
            get { return _StockAdjustmentId; }
            set
            {
                _StockAdjustmentId = value;
            }
        }

        public DateTime TransactionDate
        {
            get { return _TransactionDate; }
            set { _TransactionDate = value; }
        }

        public string AdjustToName
        {
            get { return _AdjustToName; }
            set
            {
                _AdjustToName = value;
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


        public bool IsAdjustToContact
        {
            get { return _IsAdjustToContact; }
            set
            {
                _IsAdjustToContact = value;
                _IsAdjustToCustomer = !value;
                _IsAdjustToPersonnel = !value;
                _IsAdjustToSupplier = !value;
            }
        }


        public bool IsAdjustToCustomer
        {
            get { return _IsAdjustToCustomer; }
            set
            {
                _IsAdjustToCustomer = value;
                _IsAdjustToContact = !value;
                _IsAdjustToPersonnel = !value;
                _IsAdjustToSupplier = !value;
            }
        }


        public bool IsAdjustToSupplier
        {
            get { return _IsAdjustToSupplier; }
            set
            {
                _IsAdjustToSupplier = value;
                _IsAdjustToContact = !value;
                _IsAdjustToCustomer = !value;
                _IsAdjustToPersonnel = !value;
            }
        }


        public bool IsAdjustToPersonnel
        {
            get { return _IsAdjustToPersonnel; }
            set
            {
                _IsAdjustToPersonnel = value;
                _IsAdjustToContact = !value;
                _IsAdjustToCustomer = !value;
                _IsAdjustToSupplier = !value;
            }
        }


        public Nullable<int> AdjustmentTypeId
        {
            get { return _AdjustmentTypeId; }
            set
            {
                _AdjustmentTypeId = value;
            }
        }


        public Nullable<int> AdjustdBy
        {
            get { return _AdjustdBy; }
            set
            {
                _AdjustdBy = value;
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

        public StockAdjustment StockAdjustment
        {
            get { return _StockAdjustment; }
            set { _StockAdjustment = value; }
        }
        private void textEditName_Click(object sender, EventArgs e)
        {

        }
        public void ShowAdjustToDialog()
        {
            if (IsAdjustToContact)
            {
                xdlgContacts xdlg = new xdlgContacts();
                xdlg.ShowDialog();
                if (xdlg.DialogResult == DialogResult.OK)
                {
                    this.ContactId = xdlg.ContactId;
                    this.AdjustToName = xdlg.ContactName;
                }
            }
            if (IsAdjustToCustomer)
            {
                xdlgCustomers xdlg = new xdlgCustomers();
                xdlg.ShowDialog();
                if (xdlg.DialogResult == DialogResult.OK)
                {
                    this.CustomerId = xdlg.CustomerId;
                    this.AdjustToName = xdlg.CustomerName;
                }
            } if (IsAdjustToPersonnel)
            {
                xDlgPersonnel xdlg = new xDlgPersonnel();
                xdlg.ShowDialog();
                if (xdlg.DialogResult == DialogResult.OK)
                {
                    this.PersonnelId = xdlg.PersonnelId;
                    this.AdjustToName = xdlg.PersonName;
                }
            }
            if (IsAdjustToSupplier)
            {
                xdlgProviders xdlg = new xdlgProviders();
                xdlg.ShowDialog();
                if (xdlg.DialogResult == DialogResult.OK)
                {
                    this.ProviderId = xdlg.ProviderId;
                    this.AdjustToName = xdlg.ProviderName;
                }
            }

            this.textEditName.EditValue = this.AdjustToName;

        }

        private void dateEditTransactionDate_EditValueChanged(object sender, EventArgs e)
        {
            this.TransactionDate = Convert.ToDateTime(this.dateEditTransactionDate.EditValue);
        }

        private void lookUpEditAdjustType_EditValueChanged(object sender, EventArgs e)
        {
            this.AdjustmentTypeId = Convert.ToInt32(this.lookUpEditAdjustType.EditValue);
        }

        private void textEditName_DoubleClick(object sender, EventArgs e)
        {
            ShowAdjustToDialog();

        }

        private void radioGroupNameClass_EditValueChanged(object sender, EventArgs e)
        {
            if (radioGroupNameClass.EditValue.ToString() == "customer")
                IsAdjustToCustomer = true;
            if (radioGroupNameClass.EditValue.ToString() == "contact")
                IsAdjustToContact = true;
            if (radioGroupNameClass.EditValue.ToString() == "personnel")
                IsAdjustToPersonnel = true;
            if (radioGroupNameClass.EditValue.ToString() == "provider")
                IsAdjustToSupplier = true;
            ShowAdjustToDialog();


        }

        public StockAdjustment SaveAdjustHeader(Session session)
        {
            this.Document = new DocumentLog(session);
            
            this.TransactionLog = new TransactionLog(session);
            this.StockAdjustment = new StockAdjustment(session);
            this.LoggedUser = this.Tag as Personnel;
            this.StockAdjustment.DocumentId = this.Document.GetNextDocNo(this.DocumentCode, Globals.LoggedPersonnel, this.TransactionDate, Globals.DefaultBranch.BranchId, session);

            this.TransactionLog.GetTransactionLogId(Convert.ToInt32(Globals.LoggedPersonnel.PersonnelId), Convert.ToDateTime(this.dateEditTransactionDate.EditValue), this.Document.DocNo + ", " + Convert.ToString(this.AdjustToName), "Adjustment-Entry",hostBranch: Globals.DefaultBranch, MACAddress: Enterprise.Controls.Globals.System_MAC_Address, documentId:StockAdjustment.DocumentId);

            this.StockAdjustment.TransactionId = this.TransactionLog.TransactionId;
            if (IsAdjustToContact)
                this.StockAdjustment.ContactId = this.ContactId;
            if (IsAdjustToCustomer)
                this.StockAdjustment.CustomerId = this.CustomerId;
            if (IsAdjustToPersonnel)
                this.StockAdjustment.PersonnelId = this.PersonnelId;
            if (IsAdjustToSupplier)
                this.StockAdjustment.ProviderId = this.ProviderId;

            this.StockAdjustment.TransactionDate = this.TransactionDate;

            if (this.AdjustmentTypeId != 0)
                this.StockAdjustment.AdjustmentTypeId = this.AdjustmentTypeId;

            if (this.AdjustdBy != 0)
                this.StockAdjustment.StockAdjustdBy = this.AdjustdBy;
            else
                this.StockAdjustment.StockAdjustdBy = Globals.LoggedPersonnel.PersonnelId;

            if (this.lookUpEditAdjustType.EditValue != null)
                this.AdjustmentTypeId = (int)this.lookUpEditAdjustType.EditValue;

            this.StockAdjustment.Remarks = this.Remarks;
            this.StockAdjustment.HostBranchId = Globals.DefaultBranch.BranchId;
            this.StockAdjustment.Save();
            this.textEditDocNo.EditValue = this.Document.DocNo;
            RaiseOnAdjustHeaderUpdatedEvent();
            return this.StockAdjustment;
        }

        private void lookUpEdit1_EditValueChanged(object sender, EventArgs e)
        {
            this.AdjustdBy = Convert.ToInt32(this.lookUpEditAdjustdBy.EditValue);
        }

        private void textEditRemarks_EditValueChanged(object sender, EventArgs e)
        {
            this.Remarks = Convert.ToString(this.textEditRemarks.Text);
        }

        private void xctlAdjustHeader_Load(object sender, EventArgs e)
        {
            this.dateEditTransactionDate.EditValue = DateTime.Now;
            if (Globals.DefaultBranch != null)
                this.lookUpEditWarehouse.EditValue = Globals.DefaultBranch.WarehouseId;
        }

        public void RestoreLayout(string rootLayoutControlName, bool IsRestoreFromCommon = false)
        {
            McREAD.Utilities.CFunctions.RestoreLayoutFromXML(rootLayoutControlName + "-" + this.Name.ToString(), ref this.layoutControlAdjustHeader, HomeFolder: Enterprise.Controls.Globals.SettingsFolder, IsRestoreFromCommon: IsRestoreFromCommon);

        }

        public void SaveLayout(string rootLayoutControlName, bool IsSaveToCommon = false)
        {
       McREAD.Utilities.CFunctions.SaveLayoutToXML(rootLayoutControlName + "-" + this.Name.ToString(),  this.layoutControlAdjustHeader, HomeFolder: Enterprise.Controls.Globals.SettingsFolder);
            
        }

        private void lookUpEditWarehouse_EditValueChanged(object sender, EventArgs e)
        {
            LookUpEdit look = (LookUpEdit)sender;
            WarehouseID = (int)look.EditValue;
            RaiseOnWarehouseSelectedEvent();
        }

        public void LoadRef()
        {
            this.xpDataViewWarehouse1.LoadData();
 

        }

        public void ChangeCaptionAdjustTo(string caption)
        {
            layoutControlItemAdjustTo.Text = caption;
        }

        public void ChangeCaptionAdjustBy(string caption)
        {
            layoutControlItemAdjustBy.Text = caption;
        }
        public void ChangeCaptionAdjustNo(string caption)
        {
            layoutControlItemAdjustNo.Text = caption;
        }
        public void ChangeCaptionAdjustType(string caption)
        {
            layoutControlItemAdjustType.Text = caption;
        }

        public void ChangeCaptionStockLocation(string caption)
        {
            layoutControlItemWarehouse.Text = caption;
        }
    }
}
