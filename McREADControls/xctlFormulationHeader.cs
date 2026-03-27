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
using DevExpress.Xpo.DB;
using DevExpress.Data.Filtering;

namespace Enterprise.Controls
{
    public partial class xctlFormulationHeader : DevExpress.XtraEditors.XtraUserControl
    {
        public xctlFormulationHeader()
        {
            InitializeComponent();
        }


        public delegate void OnStockSelectedEventHandler(object sender, EventArgs e);

        // Declare the event.
        public event OnStockSelectedEventHandler OnStockSelectedEvent;

        // Wrap the event in a protected virtual method
        // to enable derived classes to raise the event.
        protected virtual void RaiseOnStockSelectedEvent()
        {
            // Raise the event by using the () operator.
            if (OnStockSelectedEvent != null)
                OnStockSelectedEvent(this, new EventArgs());
        }




        //// Declare the delegate (if using non-generic pattern).
        //public delegate void OnAdjustHeaderUpdatedEventHandler(object sender, EventArgs e);

        //// Declare the event.
        //public event OnAdjustHeaderUpdatedEventHandler OnAdjustHeaderUpdatedEvent;

        //// Wrap the event in a Adjustotected virtual method
        //// to enable derived classes to raise the event.
        //protected virtual void RaiseOnAdjustHeaderUpdatedEvent()
        //{
        //    // Raise the event by using the () operator.
        //    if (OnAdjustHeaderUpdatedEvent != null)
        //        OnAdjustHeaderUpdatedEvent(this, new EventArgs());
        //}
        // Fields...
          private TransactionLog _TransactionLog;
        private Personnel _LoggedUser;
            private DocumentLog _Document;
        private string _DocNo;
        private string _DocumentCode;
        private string _Remarks;
        private DateTime _TransactionDate;
   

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

      public Formulation Formulation
        {
            get;
            set;
        }

        public Stock Product
        {
            get;
            set;
        }

        public DateTime TransactionDate
        {
            get { return _TransactionDate; }
            set { _TransactionDate = value; }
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

            private void dateEditTransactionDate_EditValueChanged(object sender, EventArgs e)
        {
            this.TransactionDate = Convert.ToDateTime(this.dateEditTransactionDate.EditValue);
        }


        public Formulation SaveFormulationHeader(string action, Session session)
        {
            this.Document = new DocumentLog(session);
            this.TransactionLog = new TransactionLog(session);
            if (this.Formulation == null)
            {
                Formulation = new Formulation(session);
                this.Formulation.DocumentId = this.Document.GetNextDocNo(this.DocumentCode, Globals.LoggedPersonnel, this.TransactionDate, Globals.DefaultBranch.BranchId, session);
            }
            this.TransactionLog.GetTransactionLogId(Convert.ToInt32(Globals.LoggedPersonnel.PersonnelId), Convert.ToDateTime(this.dateEditTransactionDate.EditValue), this.Document.DocNo + ", " + Convert.ToString(this.Product.Description),action, hostBranch: Globals.DefaultBranch, MACAddress: Enterprise.Controls.Globals.System_MAC_Address,documentId:Formulation.DocumentId);
            Formulation.IsActive = Convert.ToBoolean(this.checkEditIsActive.EditValue);
            Formulation.StockId = Convert.ToInt32(this.Product.StockId);
            Formulation.TransactionDate = this.TransactionDate;
            Formulation.TransactedBy = Globals.LoggedPersonnel.PersonnelId;

            Formulation.Save();
            this.Product.IsDerivedStock = true;
            this.Product.Save();
            return Formulation;
        }

        private void xctlFormulationHeader_Load(object sender, EventArgs e)
        {
            this.DocumentCode = "PF";
            this.dateEditTransactionDate.EditValue = DateTime.Now;
            //if (Globals.DefaultBranch != null)
            //    this.lookUpEditWarehouse.EditValue = Globals.DefaultBranch.WarehouseId;
        }

        public void RestoreLayout(string rootLayoutControlName, bool IsRestoreFromCommon = false)
        {
            McREAD.Utilities.CFunctions.RestoreLayoutFromXML(rootLayoutControlName+this.Name.ToString() + "-" + this.Name.ToString(), ref this.layoutControl1, HomeFolder: Enterprise.Controls.Globals.SettingsFolder, IsRestoreFromCommon: IsRestoreFromCommon);

        }

        public void SaveLayout(string rootLayoutControlName, bool IsSaveToCommon = false)
        {
            McREAD.Utilities.CFunctions.SaveLayoutToXML(rootLayoutControlName + "-" + this.Name.ToString(), this.layoutControl1, HomeFolder: Enterprise.Controls.Globals.SettingsFolder, IsSaveToCommon: IsSaveToCommon);

        }

        private void lookUpEditWarehouse_EditValueChanged(object sender, EventArgs e)
        {
            LookUpEdit look = (LookUpEdit)sender;
            WarehouseID = (int)look.EditValue;
          //  RaiseOnWarehouseSelectedEvent();
        }

        public void LoadRef()
        {
            this.xpDataViewWarehouse1.LoadData();
            this.xpDataViewStockInventory1.LoadData();

            string strSQL = "SELECT " +
    McREAD.Utilities.MoreFunctions.GetFields(this.xpDataViewStockViewbyDescription) + " FROM StockViewByDescription WHERE IsDerivedStock=1";
            SelectedData viewData = new Session().ExecuteQuery(strSQL);
            this.xpDataViewStockViewbyDescription.LoadData(viewData);
            viewData = null;
        }

        private void lookUpEditStock_Properties_EditValueChanged(object sender, EventArgs e)
        {
            SearchLookUpEdit smdr = sender as SearchLookUpEdit;
            Product = Stock.GetByStockId(Convert.ToInt32(smdr.EditValue));
            Formulation = Formulation.GetByStockId(Product.StockId);
            if (Formulation != null)
                RaiseOnStockSelectedEvent();
        }
    }
}
