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

namespace Enterprise.Controls
{
    public partial class xctlStockConversionHeader : DerivedClasses.McControl
    {
        public xctlStockConversionHeader()
        {
            InitializeComponent();
        }

        public int WarehouseID
        {
            get;
            set;
        }

        public void LoadWarehouse()
        {
            if (!Globals.IsInDesignMode())
                this.xpDataViewWarehouse1.LoadData();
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
        public delegate void OnWholesaleToRetailHeaderUpdatedEventHandler(object sender, EventArgs e);

        // Declare the event.
        public event OnWholesaleToRetailHeaderUpdatedEventHandler OnWholesaleToRetailHeaderUpdatedEvent;

        // Wrap the event in a WholesaleToRetailotected virtual method
        // to enable derived classes to raise the event.
        protected virtual void RaiseOnWholesaleToRetailHeaderUpdatedEvent()
        {
            // Raise the event by using the () operator.
            if (OnWholesaleToRetailHeaderUpdatedEvent != null)
                OnWholesaleToRetailHeaderUpdatedEvent(this, new EventArgs());
        }
        // Fields...
        private StockConversion  _RetailWithdrawalHeader;
        private TransactionLog _TransactionLog;
        private Personnel _LoggedUser;
        private int _transactedBy;
        private int _IssuanceTypeId;
     //   private StockIssuance _StockIssuance;
        private DocumentLog _Document;
        private string _DocNo;
        private string _DocumentCode;
        private string _Remarks;
        private int _wholesaleToRetailId;
        private DateTime _TransactionDate;

        public DocumentType docType
        {
            get;
            set;
        }

        public string DocCode
        {
            get;
            set;
        }
  
        public StockConversion  stockConversion
        {
            get { return _RetailWithdrawalHeader; }
            set
            {
                _RetailWithdrawalHeader = value;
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


        public int WholesaletoRetailId
        {
            get { return _wholesaleToRetailId; }
            set
            {
                _wholesaleToRetailId = value;
            }
        }

        public DateTime TransactionDate
        {
            get { return _TransactionDate; }
            set { _TransactionDate = value; }
        }

   
        public int TransactedBy
        {
            get { return _transactedBy; }
            set
            {
                _transactedBy = value;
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

         private void textEditName_Click(object sender, EventArgs e)
        {

        }
   
        private void dateEditTransactionDate_EditValueChanged(object sender, EventArgs e)
        {
            this.TransactionDate = Convert.ToDateTime(this.dateEditTransactionDate.EditValue);
        }

        public int? IssuanceTypeId
        {
            get;
            set;
        }
        private void lookUpEditIssueType_EditValueChanged(object sender, EventArgs e)
        {
      //      IssuanceTypeId = Convert.ToInt32(((LookUpEdit)sender).EditValue);
        }

   
         private void lookUpEdit1_EditValueChanged(object sender, EventArgs e)
        {
            this.TransactedBy = Convert.ToInt32(this.lookUpEditIssuedBy.EditValue);
        }

        private void textEditRemarks_EditValueChanged(object sender, EventArgs e)
        {
            this.Remarks = Convert.ToString(this.textEditRemarks.Text);
        }

        private void xctlWholesaleToRetailHeader_Load(object sender, EventArgs e)
        {
            this.dateEditTransactionDate.EditValue = DateTime.Now;
            //  this.GetNextDocNo();
            if (!this.IsInDesignMode())
            {
                this.lookUpEditIssuedBy.Properties.DataSource = Globals.PersonnelLookUp;
                this.lookUpEditIssuedBy.Properties.DisplayMember = "PersonName";
                this.lookUpEditIssuedBy.Properties.ValueMember = "PersonnelId";
                this.lookUpEditWarehouse.EditValue = Globals.DefaultBranch.WarehouseId;
            }
        }

        public StockConversion SaveStockConversion()
        {
            this.Document = new DocumentLog();
            this.TransactionLog = new TransactionLog();
            stockConversion = new StockConversion();
            //this.LoggedUser = this.Tag as Personnel;
            stockConversion.TransactionDate = this.TransactionDate;
            stockConversion.TransactedBy = this.LoggedUser.PersonnelId;
            stockConversion.DocumentId = this.Document.GetNextDocNo(this.DocumentCode, Globals.LoggedPersonnel.PersonnelId, this.TransactionDate, Globals.DefaultBranch.BranchId);
            this.TransactionLog.GetTransactionLogId(Convert.ToInt32(this.LoggedUser.PersonnelId), Convert.ToDateTime(this.dateEditTransactionDate.EditValue), this.Document.DocNo + ", " + Convert.ToString(this.LoggedUser.PersonName), "Stock Coversion-Entry", hostBranch: Enterprise.Controls.Globals.DefaultBranch, MACAddress: Enterprise.Controls.Globals.System_MAC_Address,documentId:stockConversion.DocumentId);
            stockConversion.TransactionId = this.TransactionLog.TransactionId;
            if (this.textEditRemarks.EditValue != null)
                stockConversion.Remarks = this.textEditRemarks.EditValue.ToString();
            if (this.checkEditDoNotUpdateInventory.EditValue != null)
                stockConversion.IsDoNotUpdateInventory = Convert.ToBoolean(this.checkEditDoNotUpdateInventory.EditValue);
            stockConversion.HostBranchId = Enterprise.Controls.Globals.DefaultBranch.BranchId;
            stockConversion.Save();
            stockConversion.Reload();

            return stockConversion;
        }

        public void GetNextDocNo()
        {
            this.docType = new DocumentType();
            string nextDocNo = docType.GetNextDocNo(this.DocCode);
            this.textEditDocNo.Properties.NullText = nextDocNo;
            this.layoutControlItemDocNo.Text = this.DocCode + " No:";
            this.dateEditTransactionDate.EditValue = DateTime.Now;
        }

        private void lookUpEditWarehouse_EditValueChanged(object sender, EventArgs e)
        {
            LookUpEdit look = (LookUpEdit)sender;
            WarehouseID = (int)look.EditValue;
            RaiseOnWarehouseSelectedEvent();
        }

        public new void  SaveLayout(string formName, bool IsSaveToCommon=false)
        {
            base.SaveLayout(formName, IsSaveToCommon: IsSaveToCommon);
        }

        public new void RestoreLayout(string formName, bool IsRestoreFromCommon=false)
        {
            base.RestoreLayout(formName, IsRestoreFromCommon: IsRestoreFromCommon);
        }

        private void textEditDocNo_EditValueChanged(object sender, EventArgs e)
        {

        }
    }
}
