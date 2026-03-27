using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Threading;
using System.Diagnostics;
using System.Linq;
using System.Threading.Tasks;
using DevExpress.XtraEditors;
using DevExpress.Xpo;
using DevExpress.Xpo.DB;
using Enterprise.Types.GeneratedTypes.XPO ;
using DevExpress.XtraEditors.Controls ;
using Enterprise.Controls.Helpers;
using DevExpress.XtraGrid.Views.Grid;
using McREAD.Utilities;
using System.Windows.Forms;
using DevExpress.Utils.Menu;

namespace Enterprise.Controls
{
    public partial class xctlPRHeader : Enterprise.Controls.DerivedClasses.McControl
    {
        // Declare the delegate (if using non-generic pattern).
        public delegate void OnPRHeaderUpdatedEventHandler(object sender, EventArgs e);

        // Declare the event.
        public event OnPRHeaderUpdatedEventHandler OnPRHeaderUpdatedEvent;

        // Wrap the event in a protected virtual method
        // to enable derived classes to raise the event.
        protected virtual void RaiseOnPRHeaderUpdatedEvent()
        {
            // Raise the event by using the () operator.
            if (OnPRHeaderUpdatedEvent != null)
                OnPRHeaderUpdatedEvent(this, new EventArgs());
        }

        private DocumentLog docLog;
        //private ContactInfo supplierAddress;
        private DocumentType docType;


        public PurchaseRequest PRHeader
        {
            get;
            set;
        }

        public Session Session
        {
            get;
            set;
        }
        private string _PR_DocNo;
        public string PR_DocNo
        {
            get { return _PR_DocNo; }
            set
            {
                _PR_DocNo = value;
            }
        }

        private ContactInfo supplierAddress;

        private DateTime _RequiredDate;
        public DateTime RequiredDate
        {
            get { return _RequiredDate; }
            set { _RequiredDate = value; }
        }

        private string _PODocNumber;
        public string PODocNumber
        {
            get { return _PODocNumber; }
            set
            {
                _PODocNumber = value;
            }
        }

        private bool _IsStockReceiptOnly=false;
        public bool IsStockReceiptOnly
        {
            get { return _IsStockReceiptOnly; }
            set
            {
                _IsStockReceiptOnly = value;
            }
        }
        
        private bool _IsConsignment=false;
        public bool IsConsignment
        {
            get { return _IsConsignment; }
            set
            {
                _IsConsignment = value;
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

        private int _PurchaseRequestId;
        public int PurchaseRequestId
        {
            get { return _PurchaseRequestId; }
            set
            {
                _PurchaseRequestId = value;
            }
        }


        private Personnel _Personnel;
        public Personnel personnel
        {
            get { return _Personnel; }
            set { _Personnel = value; }
        }

        public Provider provider;
     
        private int _ProviderId;
        public int ProviderId
        {
            get { return _ProviderId; }
            set
            {
                _ProviderId = value;
            }
        }

  private int _PurchaserPersonnelId;
        public int PirchaserPersonnelId
        {
            get { return _PurchaserPersonnelId; }
            set
            {
                _PurchaserPersonnelId = value;
            }
        }     
        
        private bool _PurchaseIsCredit=false;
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
         
        private  String _DocCode;
        public  String DocCode
        {
            get { return _DocCode; }
            set
            {
                _DocCode = value;
            }
        }
        
        public xctlPRHeader()
        {
            InitializeComponent();
            //this.layoutControl1.SetLayoutControlDefaultOptions();
            this.layoutControl.SetLayoutControlDefaultOptions();
        
        }
        private void lookUpEditProvider_EditValueChanged(object sender, EventArgs e)
        {

        }



        public PurchaseRequest SavePRHeader(Session session)
        {
            DocumentLog docLog = new DocumentLog(session);
            TransactionLog transLog = new TransactionLog(session);
            // PurchaseRequest PurchaseRequest;

            if (this.PurchaseRequestId > 0)
            {
                if (PRHeader == null)
                    PRHeader = PurchaseRequest.GetByPurchaseRequestId(this.PurchaseRequestId, session);

                Task<int> task = transLog.GetTransLogId(Convert.ToInt32(this.comboBoxEditPersonnel.EditValue), Convert.ToDateTime(this.dateEditTransactionDate.EditValue), "PR-Edit", "PR-Edit", hostBranch: Globals.DefaultBranch, MACAddress: Enterprise.Controls.Globals.System_MAC_Address, documentId: PRHeader.DocumentId);
                
                // task.Start();
                // task.Wait();

            }
            else
            {
                PRHeader = new PurchaseRequest(session);
                PRHeader.TransactionDate = Convert.ToDateTime(this.dateEditTransactionDate.EditValue);

                PRHeader.DocumentId = docLog.GetNextDocNo(this.DocCode, Convert.ToInt32(Globals.LoggedPersonnel.PersonnelId), Convert.ToDateTime(PRHeader.TransactionDate), Convert.ToInt32(Globals.DefaultBranch.BranchId), null, currentSeries);
                transLog.GetTransactionLogId(personnelId:Convert.ToInt32(Globals.LoggedPersonnel.PersonnelId),transactionDate: Convert.ToDateTime(this.dateEditTransactionDate.EditValue),description: "PR-Entry",action: "PR-Entry", hostBranch: Globals.DefaultBranch, documentId: PRHeader.DocumentId,MACAddress: Enterprise.Controls.Globals.System_MAC_Address);
                //task.Start();
                // task.Wait();
            }


            this.TransactionId = transLog.TransactionId;
            if (this.comboBoxEditPersonnel.EditValue != null)
                PRHeader.RequestedBy = Convert.ToInt32(this.comboBoxEditPersonnel.EditValue);
            PRHeader.IsCancelled = false;

            if (this.dateEditRequiredDate.EditValue != null)
            {
                PRHeader.RequiredDate = Convert.ToDateTime(this.dateEditRequiredDate.EditValue);
            }

            PRHeader.Remarks = this.textEditRemarks.Text;

            if (this.lookUpEditPurchaser.EditValue != null)
                PRHeader.PurchaserPersonnelId = Convert.ToInt32(this.lookUpEditPurchaser.EditValue);

            PRHeader.PRStatus = 1;

            // purchaseRequest.ProviderId = Convert.ToInt32(this.lookUpEditProvider.EditValue);
            // purchaseRequest.CustomerId = Convert.ToInt32(this.lookUpEditCustomer.EditValue);
          //  purchaseRequest.HostBranchId = Enterprise.Controls.Globals.DefaultBranch.BranchId;

            PRHeader.HostBranchId = Enterprise.Controls.Globals.DefaultBranch.BranchId;
            PRHeader.Save();
            PRHeader.Reload();
            this.DocumentId = Convert.ToInt32(PRHeader.DocumentId);
            return PRHeader;
        }


        public Enterprise.Types.GeneratedTypes.XPO.PurchaseRequest SavePRHeader(ref Dictionary<int, XPCustomObject> prDict, Session session )
        {

            DocumentLog docLog = new DocumentLog();
            TransactionLog transLog = new TransactionLog();
            // Enterprise.Types.GeneratedTypes.XPO.PurchaseRequest PurchaseRequest;

            if (this.PurchaseRequestId > 0)
            {
                PRHeader = Enterprise.Types.GeneratedTypes.XPO.PurchaseRequest.GetByPurchaseRequestId(this.PurchaseRequestId);
                Task<int> task = transLog.GetTransLogId(Convert.ToInt32(this.comboBoxEditPersonnel.EditValue), Convert.ToDateTime(this.dateEditTransactionDate.EditValue), "PR-Edit", "PR-Edit", hostBranch: Globals.DefaultBranch, documentId: PRHeader.DocumentId, MACAddress: Enterprise.Controls.Globals.System_MAC_Address);

            }
            else
            {
                PRHeader = new PurchaseRequest(session);
                PRHeader.TransactionDate = Convert.ToDateTime(this.dateEditTransactionDate.EditValue);
                PRHeader.DocumentId = docLog.GetNextDocNo(this.DocCode, Convert.ToInt32(Globals.LoggedPersonnel.PersonnelId), Convert.ToDateTime(PRHeader.TransactionDate), Convert.ToInt32(Globals.DefaultBranch.BranchId), null, currentSeries);

                Task<int> task = transLog.GetTransLogId(Convert.ToInt32(Globals.LoggedPersonnel.PersonnelId), Convert.ToDateTime(this.dateEditTransactionDate.EditValue), "PR-Entry", "PR-Entry", hostBranch: Globals.DefaultBranch, documentId: PRHeader.DocumentId, MACAddress: Enterprise.Controls.Globals.System_MAC_Address);

            }

            prDict.Add(transLog.TransactionId, transLog);


            this.TransactionId = transLog.TransactionId;
            if (this.comboBoxEditPersonnel.EditValue != null)
                PRHeader.RequestedBy = Convert.ToInt32(this.comboBoxEditPersonnel.EditValue);
            PRHeader.IsCancelled = false;
            if (this.dateEditRequiredDate.EditValue != null)
            {
                PRHeader.RequiredDate = Convert.ToDateTime(this.dateEditRequiredDate.EditValue);
            }
            PRHeader.Remarks = this.textEditRemarks.Text;
            if (this.lookUpEditPurchaser.EditValue != null)
                PRHeader.PurchaserPersonnelId = Convert.ToInt32(this.lookUpEditPurchaser.EditValue);
            PRHeader.PRStatus = 1;
            // purchaseRequest.ProviderId = Convert.ToInt32(this.lookUpEditProvider.EditValue);
            // purchaseRequest.CustomerId = Convert.ToInt32(this.lookUpEditCustomer.EditValue);
            PRHeader.HostBranchId = Enterprise.Controls.Globals.DefaultBranch.BranchId;
            PRHeader.Save();
            PRHeader.Reload();
            this.DocumentId = Convert.ToInt32(PRHeader.DocumentId);
            return PRHeader;
        }


        private void textEditPODocNumber_ParseEditValue(object sender, DevExpress.XtraEditors.Controls.ConvertEditValueEventArgs e)
        {
            if (e.Value!=null)
            {
                this.PODocNumber = Convert.ToString(e.Value);
            }
        }

        private void dateEditDueDate_ParseEditValue(object sender, DevExpress.XtraEditors.Controls.ConvertEditValueEventArgs e)
        {
            if (e.Value != null)
            {
                this.RequiredDate = Convert.ToDateTime(e.Value);
            }
        }


        public void LoadRef()
        {
            // this.providerTableAdapter.Fill(this.enterpriseDataset.Provider);
           // this.pRHeaderViewTableAdapter.Fill(this.enterpriseDataset.PRHeaderView);
            //this.personnelViewTableAdapter.Fill(this.enterpriseDataset.PersonnelView);
            this.DocCode = "PR";
            this.dateEditTransactionDate.EditValue = DateTime.Now;


            string strSQL = "SELECT " +
            McREAD.Utilities.MoreFunctions.GetFields(this.xpDataViewPRHeaderView) + " FROM PRHeaderView Where HostBranchId=" + Enterprise.Controls.Globals.DefaultBranch.BranchId;
            SelectedData viewData = new Session().ExecuteQuery(strSQL);
            this.xpDataViewPRHeaderView.LoadData(viewData);
            viewData = null;

            strSQL = "SELECT " +
           McREAD.Utilities.MoreFunctions.GetFields(this.xpDataViewPersonnelView) + " FROM PersonnelView ";
            viewData = new Session().ExecuteQuery(strSQL);
            this.xpDataViewPersonnelView.LoadData(viewData);
            viewData = null;
        }

        //public void GetNextDocNo()
        //{
        //         DocumentType docType = new DocumentType();
        //          this.lookUpEditPRNumber.Text = docType.GetNextDocNo("PR");
  
        //}
        public void GetNextDocNo()
        {
         //   DocumentType docType = new DocumentType();
         //   docType.DocCode = this.DocCode;
           // this.lookUpEditPRNumber.Properties.NullText = docType.GetNextDocNo(ref docType);
            // this.lookUpEditPRNumber.Properties.ReadOnly = true;

            this.docType = new DocumentType();
            DocumentType doctype = new DocumentType();
            BranchDocumentCounter branchDocCounter = new BranchDocumentCounter();
            doctype.DocCode = this.DocCode;
            this.docType.DocCode = this.DocCode;
            // if (branchId == 0 || branchId == null)
            //  int branchId = Globals.DefaultBranch.BranchId;
            string assignedDocNo = branchDocCounter.GetNextDocNo(this.DocCode, Convert.ToInt32(Globals.DefaultBranch.BranchId));

            string nextDocNo = docType.GetNextDocNo(ref doctype);
            this.lookUpEditPRNumber.Properties.NullText = assignedDocNo;
          //  this.layoulayoutControlItemDocNo.Text = this.DocCode + " No:";
            //if (!this.IsEditMode)
        }

        public void EnableEdit(bool isEnable)
        {
            if (isEnable)
                this.layoutControl.OptionsView.IsReadOnly = DevExpress.Utils.DefaultBoolean.False;
            else
                this.layoutControl.OptionsView.IsReadOnly = DevExpress.Utils.DefaultBoolean.True;

        }

        private void xctlPRHeader_Load(object sender, EventArgs e)
        {
            if (!Enterprise.Controls.Globals.IsInDesignMode())
            {
                this.DocCode = "PR";
                //LoadRef();
                this.ParentFormName = this.Name;
               // this.xctlEntityType1.SetDefaultNameClass("");
                this.lookUpEditCustomer.Properties.DataSource = Enterprise.Controls.Globals.CustomerLookUp;
                this.lookUpEditProvider.Properties.DataSource = Enterprise.Controls.Globals.ProviderLookUp;
                GetNextDocNo();
                this.purchaseRequestTableAdapter.Connection = Enterprise.Controls.Globals.DefaultSqlConnection;
                this.personnelTableAdapter.Connection = Enterprise.Controls.Globals.DefaultSqlConnection;
            }
            //this.RestoreLayout();
        }

        private void textEditPRNumber_Click(object sender, EventArgs e)
        {
            //this.GetNextDocNo();
        }

        private void lookUpEditPRNumber_EditValueChanged(object sender, EventArgs e)
        {
            SearchLookUpEdit lok = sender as SearchLookUpEdit;
            if (lok.EditValue != null)
            {
                docType = new DocumentType();
                this.PurchaseRequestId = Convert.ToInt32(lok.EditValue);
                PRHeader = new PurchaseRequest();
               // PurchaseRequestion.PurchaseRequestId = this.PurchaseRequestId;
                PRHeader = PurchaseRequest.GetByPurchaseRequestId(this.PurchaseRequestId);
                Personnel pers = new Personnel();
                pers = pers.Load(Convert.ToInt32(PRHeader.RequestedBy));
                this.comboBoxEditPersonnel.EditValue = PRHeader.RequestedBy;
                this.lookUpEditPurchaser.EditValue = PRHeader.PurchaserPersonnelId;
               // pers = pers.Load(Convert.ToInt32(pr.PurchaserPersonnelId));
                this.textEditRemarks.Text = PRHeader.Remarks;
                this.dateEditRequiredDate.EditValue = PRHeader.RequiredDate;
                //if (pers != null)
                //    this.lookUpEditPurchaser.Text = pers.Fullname;
                this.purchaseRequestTableAdapter.FillByPurchaseRequestId(this.enterpriseDataset.PurchaseRequest, this.PurchaseRequestId);
                //PurchaseRequest = null;
                pers = null;
                RaiseOnPRHeaderUpdatedEvent();
                //this.pRHeaderViewTableAdapter.
            }
        }

        private int currentSeries=0;
        private void lookUpEditPRNumber_ProcessNewValue(object sender, DevExpress.XtraEditors.Controls.ProcessNewValueEventArgs e)
        {
            if (e.DisplayValue.ToString().Length != 0)
                if (char.IsDigit(e.DisplayValue.ToString(), 0))
                {
                    currentSeries = Convert.ToInt32(e.DisplayValue);
                    DocumentType docType = new DocumentType();
                    string nextDocNo = docType.GetNextDocNo(this.DocCode, currentSeries);
                    this.lookUpEditPRNumber.Properties.NullText = nextDocNo;
                    e.Handled = true;
                }
        }


        public new void RestoreLayout(string frmName, bool IsRestoreFromCommon = false)
        {
            //FormHelper.RestoreChildControlSettings(this);
            RegistryTools.LoadChildSettings(Application.CompanyName + "\\" + Application.ProductName, this);
            //base.RestoreLayout(frmName);
            //this.xctlEntityType1.RestoreLayout(frmName + this.Name, IsRestoreFromCommon: IsRestoreFromCommon);
            this.layoutControl.RestoreLayout(frmName + this.Name, IsRestoreFromCommon: IsRestoreFromCommon);
            McREAD.Utilities.CFunctions.RestoreAppearanceLayoutFromXML(frmName + this.Name, this.layoutControl, HomeFolder: Enterprise.Controls.Globals.SettingsFolder, IsRestoreFromCommon: IsRestoreFromCommon);
        }


        private void RestoreLayout(object sender, EventArgs e)
        {
            //FormHelper.RestoreChildControlSettings(this);
            RegistryTools.LoadChildSettings(Application.CompanyName + "\\" + Application.ProductName, this);
            //base.RestoreLayout(frmName);
            //this.xctlEntityType1.RestoreLayout(ParentFormName + this.Name, IsRestoreFromCommon: IsRestoreFromCommon);
            this.layoutControl.RestoreLayout(ParentFormName + this.Name, IsRestoreFromCommon: IsRestoreFromCommon);
            McREAD.Utilities.CFunctions.RestoreAppearanceLayoutFromXML(ParentFormName + this.Name, this.layoutControl, HomeFolder: Enterprise.Controls.Globals.SettingsFolder, IsRestoreFromCommon: IsRestoreFromCommon);
        }

        private void SaveLayout(object sender, EventArgs e)
        {
            if (ParentFormName != null)
            {
                //FormHelper.SaveChildControlSettings(this);
                RegistryTools.SaveChildSettings(Application.CompanyName + "\\" + Application.ProductName, this);
                //base.SaveLayout(frmName);
                this.gridView1.FindFilterText = null;
                //this.xctlEntityType1.SaveLayout(ParentFormName + this.Name, IsSaveToCommon: IsSaveToCommon);
                this.layoutControl.SaveLayout(ParentFormName + this.Name, IsSaveToCommon: IsSaveToCommon);
              //  McREAD.Utilities.CFunctions.SaveAppearanceLayoutToXML(ParentFormName + this.Name, this.xctlEntityType1, HomeFolder: Enterprise.Controls.Globals.SettingsFolder, IsSaveToCommon: IsSaveToCommon);

                McREAD.Utilities.CFunctions.SaveAppearanceLayoutToXML(ParentFormName + this.Name, this.layoutControl, HomeFolder: Enterprise.Controls.Globals.SettingsFolder, IsSaveToCommon: IsSaveToCommon);
            }
        }

        public new void SaveLayout(string frmName, bool IsSaveToCommon = false)
        {
            //FormHelper.SaveChildControlSettings(this);
            RegistryTools.SaveChildSettings(Application.CompanyName + "\\" + Application.ProductName, this);
            //base.SaveLayout(frmName);
            this.gridView1.FindFilterText = null;
            //this.xctlEntityType1.SaveLayout(frmName + this.Name, IsSaveToCommon: IsSaveToCommon);
            this.layoutControl.SaveLayout(frmName + this.Name, IsSaveToCommon: IsSaveToCommon);
            McREAD.Utilities.CFunctions.SaveAppearanceLayoutToXML(frmName + this.Name, this.layoutControl, HomeFolder: Enterprise.Controls.Globals.SettingsFolder, IsSaveToCommon: IsSaveToCommon);
        }

        private void comboBoxEditPersonnel_CloseUp(object sender, CloseUpEventArgs e)
        {
            if (Globals.IsConfigure)
                this.comboBoxEditPersonnel.SaveGridLayout(this.Name);
        }

        private void comboBoxEditPersonnel_Popup(object sender, EventArgs e)
        {
            this.comboBoxEditPersonnel.RestoreGridLayout(this.Name);
        }

        private void lookUpEditPurchaser_CloseUp(object sender, CloseUpEventArgs e)
        {
            if (Globals.IsConfigure)
            {
                SearchLookUpEdit seacrhLookup = sender as SearchLookUpEdit;
                seacrhLookup.SaveGridLayout(this.Name);
            }
        }

        private void lookUpEditPurchaser_Popup(object sender, EventArgs e)
        {
            SearchLookUpEdit seacrhLookup = sender as SearchLookUpEdit;
            seacrhLookup.RestoreGridLayout(this.Name);
        }

        private void lookUpEditPRNumber_CloseUp(object sender, CloseUpEventArgs e)
        {
            if (Globals.IsConfigure)
            {
                SearchLookUpEdit seacrhLookup = sender as SearchLookUpEdit;
                seacrhLookup.SaveGridLayout(this.Name);
            }
        }

        private void lookUpEditPRNumber_Popup(object sender, EventArgs e)
        {
            SearchLookUpEdit seacrhLookup = sender as SearchLookUpEdit;
            seacrhLookup.RestoreGridLayout(this.Name);

        }

        private void searchLookUpEditView_PopupMenuShowing(object sender, DevExpress.XtraGrid.Views.Grid.PopupMenuShowingEventArgs e)
        {
            GridView view = sender as GridView;
            view.GridView_PopupMenuShowing(sender, e);
        }

        private void layoutControl1_PopupMenuShowing(object sender, DevExpress.XtraLayout.PopupMenuShowingEventArgs e)
        {
            if (e.Menu != null)
                if (ParentFormName != null)
                {
                    e.Menu.Items.Add(new DXMenuItem("Save Layout", SaveLayout));
                    e.Menu.Items.Add(new DXMenuItem("Restore Layout", RestoreLayout));
                }

        }

       

        public void ResetLayout()
        {
            //FormHelper.SaveChildControlSettings(this);
           // RegistryTools.SaveChildSettings(Application.CompanyName + "\\" + Application.ProductName, this);
            //base.SaveLayout(frmName);
            //this.gridView1.FindFilterText = null;
            this.layoutControl.RestoreDefaultLayout();
            //McREAD.Utilities.CFunctions.SaveAppearanceLayoutToXML(frmName + this.Name, this.layoutControl, HomeFolder: Enterprise.Controls.Globals.SettingsFolder, IsSaveToCommon: IsSaveToCommon);
        }
    }
}