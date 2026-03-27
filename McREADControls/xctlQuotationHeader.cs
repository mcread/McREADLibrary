using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using DevExpress.XtraEditors;
using Enterprise.Types.GeneratedTypes.XPO ;
using DevExpress.XtraEditors.Controls ;
using DevExpress.XtraGrid.Views.Grid;
using Enterprise.Controls.Helpers;
using McREAD.Utilities;

namespace Enterprise.Controls
{
    public partial class xctlQuotationHeader : Enterprise.Controls.DerivedClasses.McControl
    {

        private DateTime _DueDate;
        private PriceQuotation priceQuotation;
        private DocumentLog docLog;
        private ContactInfo supplierAddress;
        private DocumentType docType;
  


        public DateTime DueDate
        {
            get { return _DueDate; }
            set { _DueDate = value; }
        }

        private string _PQ_DocNo;
        public string PQ_DocNo
        {
            get { return _PQ_DocNo; }
            set
            {
                _PQ_DocNo = value;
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

        
        private int _PurchaseRequestId;
        public int PurchaseRequestId
        {
            get { return _PurchaseRequestId; }
            set
            {
                _PurchaseRequestId = value;
            }
        }

         private int _priceQuotationId;
        public int PriceQuotationId
        {
            get { return _priceQuotationId; }
            set
            {
                _priceQuotationId = value;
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

        // Declare the delegate (if using non-generic pattern).
        public delegate void OnPRHeaderUpdatedEventHandler(object sender, EventArgs e);

        // Declare the event.
        public event OnPRHeaderUpdatedEventHandler OnPRHeaderUpdatedEvent;

        // Wrap the event in a protected virtual method
        // to enable derived classes to raise the event.
        protected virtual void RaiseOnPRHeaderUpdatedEvent()
        {
            // Raise the event by using the () operator.
            if ( OnPRHeaderUpdatedEvent!=null)
            OnPRHeaderUpdatedEvent(this, new EventArgs());
        }
        
        // Declare the delegate (if using non-generic pattern).
        public delegate void OnPQHeaderUpdatedEventHandler(object sender, EventArgs e);

        // Declare the event.
        public event OnPQHeaderUpdatedEventHandler OnPQHeaderUpdatedEvent;

        // Wrap the event in a protected virtual method
        // to enable derived classes to raise the event.
        protected virtual void RaiseOnPQHeaderUpdatedEvent()
        {
            // Raise the event by using the () operator.
            if ((OnPQHeaderUpdatedEvent!=null))
            OnPQHeaderUpdatedEvent(this, new EventArgs());
        }       
        
        public xctlQuotationHeader()
        {
            InitializeComponent();
            this.layoutControl.SetLayoutControlDefaultOptions();
            this.layoutControl1.SetLayoutControlDefaultOptions();
        }
        private void lookUpEdit1_EditValueChanged(object sender, EventArgs e)
        {
            LookUpEdit lok = sender as LookUpEdit;
            if (lok.EditValue != null)
            {
                provider = null;
                provider = new Provider();
                
                this.ProviderId = Convert.ToInt32(lok.EditValue);

                provider=provider.Load(Convert.ToInt32(lok.EditValue));
                
                supplierAddress = new ContactInfo();
                supplierAddress= supplierAddress.Load(Convert.ToInt32(provider.ContactInfoId));
                //this.textEditAddress.Text = supplierAddress.Address1 + supplierAddress.Address2;
                //provider = null;
            }
        }


        public PriceQuotation SavePriceQuotation()
        {
            if (priceQuotation == null)
            {
                docLog = new DocumentLog();
                priceQuotation = new PriceQuotation();
                priceQuotation.TransactionDate = Convert.ToDateTime( this.dateEditTransactionDate.EditValue);
                priceQuotation.DocumentId = docLog.GetNextDocNo(this.DocCode, Convert.ToInt32(Globals.LoggedPersonnel.PersonnelId), Convert.ToDateTime(priceQuotation.TransactionDate), Convert.ToInt32(Globals.DefaultBranch.BranchId),null, currentSeries);
            }
            TransactionLog transLog = new TransactionLog();
            Provider provider = new Provider();


            transLog.GetTransactionLogId(Convert.ToInt32(this.personnel.PersonnelId), Convert.ToDateTime(this.dateEditTransactionDate.EditValue), Convert.ToString(provider.ProviderName) + " Amount: " + Convert.ToString(this.TotalCost), "PQ-Entry", hostBranch: Globals.DefaultBranch,MACAddress: Enterprise.Controls.Globals.System_MAC_Address);
            this.TransactionId = transLog.TransactionId;
            priceQuotation.PurchaseRequestId = this.PurchaseRequestId;
            priceQuotation.TransactionId = transLog.TransactionId;
            priceQuotation.TransactionDate = Convert.ToDateTime(this.dateEditTransactionDate.EditValue);
            priceQuotation.ProviderId = Convert.ToInt32(this.lookUpEditProvider.EditValue);
            priceQuotation.PaymentTerm = Convert.ToSByte(this.radiopGroupPaymentTerm.EditValue);
            if (this.dateEditPriceValidityDate.EditValue != null)
                priceQuotation.PriceValidityDate = Convert.ToDateTime(this.dateEditPriceValidityDate.EditValue);

            priceQuotation.IsCancelled = false;


            priceQuotation.Save();
            this.PriceQuotationId = priceQuotation.PriceQuotationId;
            this.DocumentId = Convert.ToInt32(priceQuotation.DocumentId);
            transLog.DocumentId = priceQuotation.DocumentId;
            transLog.Save();

            return priceQuotation;

        }


        private void textEditReferenceDoc_ParseEditValue(object sender, DevExpress.XtraEditors.Controls.ConvertEditValueEventArgs e)
        {
            if (e.Value!=null)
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

 
        public void LoadRef()
        {
            this.personnelViewTableAdapter.Connection = Enterprise.Controls.Globals.DefaultSqlConnection;
            this.pRHeaderViewTableAdapter.Connection = Enterprise.Controls.Globals.DefaultSqlConnection;
            this.pQHeaderViewTableAdapter.Connection = Enterprise.Controls.Globals.DefaultSqlConnection;
            this.purchaseRequestTableAdapter.Connection = Enterprise.Controls.Globals.DefaultSqlConnection;

            Enterprise.Controls.Globals.ProviderClass = "GS";
            this.providerBindingSource.DataSource = Globals.ProviderLookUp;
            //this.providerTableAdapter.Fill(this.enterpriseDataset.Provider);
            this.personnelViewTableAdapter.Fill(this.enterpriseDataset.PersonnelView);
            this.pRHeaderViewTableAdapter.Fill(this.enterpriseDataset.PRHeaderView);
            this.pQHeaderViewTableAdapter.Fill(this.enterpriseDataset.PQHeaderView);
        }


        private void xctlQuotationHeader_Load(object sender, EventArgs e)
        {
            if (!Enterprise.Controls.Globals.IsInDesignMode())
            {
                // LoadRef(); 
                this.DocCode = "PQ";
                this.personnel = this.Tag as Personnel;
                this.dateEditTransactionDate.EditValue = DateTime.Now;
                //this.lookUpEditPriceQuotation.Properties.NullText = docType.GetNextDocNo("PQ"); 
            }
        }
        private void lookUpEditPRNumber_EditValueChanged(object sender, EventArgs e)
        {

            SearchLookUpEdit lok = sender as SearchLookUpEdit;
            if (lok.EditValue != null)
            {

                docType = new DocumentType();
                this.PurchaseRequestId = Convert.ToInt32(lok.EditValue);
                PurchaseRequest pr = new PurchaseRequest();
                pr.PurchaseRequestId = this.PurchaseRequestId;
                pr = pr.Load(this.PurchaseRequestId);
                Personnel pers = Personnel.GetByPersonnelId(Convert.ToInt32(pr.RequestedBy));
                if (pers != null)
                    this.TextEditRequestedBy.Text = pers.Fullname;
                pers = Personnel.GetByPersonnelId(Convert.ToInt32(pr.PurchaserPersonnelId));
                if (pers != null)
                    this.TextEditPurchaser.Text = pers.Fullname;
                this.textEditRemarks.Text = pr.Remarks;
                this.dateEditRequiredDate.EditValue = pr.RequiredDate;
                this.lookUpEditPriceQuotation.EditValue = null;
                this.lookUpEditPriceQuotation.Properties.NullText = docType.GetNextDocNo("PQ");
                this.purchaseRequestTableAdapter.FillByPurchaseRequestId(this.enterpriseDataset.PurchaseRequest, this.PurchaseRequestId);
                pr = null;
                pers = null;
                RaiseOnPRHeaderUpdatedEvent();
                //this.pRHeaderViewTableAdapter.
            }
        }

        private void lookUpEditProvider_EditValueChanged(object sender, EventArgs e)
        {
           SearchLookUpEdit lok = sender as SearchLookUpEdit;
             if (lok.EditValue != null)
             {
                 this.ProviderId= Convert.ToInt32(lok.EditValue);
                 this.provider = new Provider();
                 this.provider = this.provider.Load(this.ProviderId);
                 //this.providerTableAdapter.
                 //this.textEditAddress.Text=
                 //OnPRHeaderUpdatedEvent(this, new EventArgs());
                 //this.purchaseRequestTableAdapter.FillByPurchaseRequestId(this.enterpriseDataset.PurchaseRequest,this.PurchaseRequestId);
                 //this.pRHeaderViewTableAdapter.
             }
        }

        public new void RestoreLayout(string frmName)
        {
            //FormHelper.RestoreChildControlSettings(this);
            RegistryTools.LoadChildSettings(Application.CompanyName + "\\" + Application.ProductName, this);
            base.RestoreLayout(frmName);
           // McREAD.Utilities.CFunctions.RestoreLayoutFromXML(this.Name, ref this.layoutControl1, HomeFolder: Enterprise.Controls.Globals.SettingsFolder);
          //  McREAD.Utilities.CFunctions.RestoreAppearanceLayoutFromXML(frmName + this.Name, this.layoutControl1, HomeFolder: Enterprise.Controls.Globals.SettingsFolder);
        }
        public new void SaveLayout(string name)
        {
            //FormHelper.SaveChildControlSettings(this);
            RegistryTools.SaveChildSettings(Application.CompanyName + "\\" + Application.ProductName, this);
            base.SaveLayout(name);
            //this.gridView1.FindFilterText = null;
           // McREAD.Utilities.CFunctions.SaveLayoutToXML(name + this.Name, this.layoutControl1, HomeFolder: Enterprise.Controls.Globals.SettingsFolder);
           // McREAD.Utilities.CFunctions.SaveAppearanceLayoutToXML(name + this.Name, this.layoutControl1, HomeFolder: Enterprise.Controls.Globals.SettingsFolder);


        }

        private void lookUpEditPriceQuotation_EditValueChanged(object sender, EventArgs e)
        {
            SearchLookUpEdit lok = sender as SearchLookUpEdit;
            if (lok.EditValue != null)
            {
                priceQuotation = new PriceQuotation();
                priceQuotation = priceQuotation.Load(Convert.ToInt32(lok.EditValue));
                this.PriceQuotationId = priceQuotation.PriceQuotationId;
                this.DocumentId = Convert.ToInt32(priceQuotation.DocumentId);
                PurchaseRequest pr = new PurchaseRequest();
                pr = pr.Load(Convert.ToInt32(priceQuotation.PurchaseRequestId));
                this.PurchaseRequestId = Convert.ToInt32(priceQuotation.PurchaseRequestId);
                docLog = new DocumentLog();
                if (pr != null)
                {
                    docLog = docLog.Load(Convert.ToInt32(pr.DocumentId));
                    this.lookUpEditPRNumber.Properties.NullText = docLog.DocNo;
                    this.textEditRemarks.Text = pr.Remarks;
                    this.dateEditRequiredDate.EditValue = pr.RequiredDate;
                    // this.radiopGroupPaymentTerm.EditValue = priceQuotation.PaymentTerm;
                }
                Personnel pers = new Personnel();
                pers = pers.Load(Convert.ToInt32(pr.RequestedBy));
                if (pers != null)
                    this.TextEditRequestedBy.Text = pers.Fullname;
                if (pr.PurchaserPersonnelId > 0)
                    pers = pers.Load(Convert.ToInt32(pr.PurchaserPersonnelId));
                if (pers != null)
                    if (pers.Fullname != null)
                        this.TextEditPurchaser.Text = pers.Fullname;
                this.lookUpEditProvider.EditValue = priceQuotation.ProviderId;
                this.dateEditPriceValidityDate.EditValue = priceQuotation.PriceValidityDate;
                //this.lookUpEditPRNumber.EditValue = priceQuotation.PurchaseRequestId;
                this.enterpriseDataset.PRHeaderView.FindByPurchaseRequestId(Convert.ToInt32(priceQuotation.PurchaseRequestId));
                //this.dateEditRequiredDate.EditValue
                this.radiopGroupPaymentTerm.EditValue = priceQuotation.PaymentTerm;
                this.radiopGroupPaymentTerm.Refresh();
                this.stockQuotationTableAdapter.FillByPriceQuotationId(this.enterpriseDataset.StockQuotation, priceQuotation.PriceQuotationId);
                RaiseOnPQHeaderUpdatedEvent();
            }
        }
        
        private int currentSeries = 0;
        private void lookUpEditPriceQuotation_ProcessNewValue(object sender, ProcessNewValueEventArgs e)
        {
            if (e.DisplayValue.ToString().Length != 0)
                if (char.IsDigit(e.DisplayValue.ToString(), 0))
                {
                    currentSeries = Convert.ToInt32(e.DisplayValue);
                    DocumentType docType = new DocumentType();
                    string nextDocNo = docType.GetNextDocNo(this.DocCode, currentSeries);
                    this.lookUpEditPriceQuotation.Properties.NullText = nextDocNo;
                    e.Handled = true;
                }
        }

        private void lookUpEditPriceQuotation_CloseUp(object sender, CloseUpEventArgs e)
        {
            if (Globals.IsConfigure)
            {
                SearchLookUpEdit seacrhLookup = sender as SearchLookUpEdit;
                seacrhLookup.SaveGridLayout(this.Name);
            }
        }

        private void lookUpEditPRNumber_CloseUp(object sender, CloseUpEventArgs e)
        {
            if (Globals.IsConfigure)
            {
                SearchLookUpEdit seacrhLookup = sender as SearchLookUpEdit;
                seacrhLookup.SaveGridLayout(this.Name);
            }
        }

        private void lookUpEditPriceQuotation_Popup(object sender, EventArgs e)
        {
            SearchLookUpEdit seacrhLookup = sender as SearchLookUpEdit;
            seacrhLookup.RestoreGridLayout(this.Name);
        }

        private void lookUpEditPRNumber_Popup(object sender, EventArgs e)
        {
            SearchLookUpEdit seacrhLookup = sender as SearchLookUpEdit;
            seacrhLookup.RestoreGridLayout(this.Name);

        }

    }
}