using System;
using System.Drawing;
using System.Collections;
using System.ComponentModel;
using DevExpress.XtraReports.UI;

namespace Enterprise.Reports.Accounting
{
    public partial class XtraReportARSummaryAccordingToSOA : DevExpress.XtraReports.UI.XtraReport
    {
        public DateTime AsOfDate
        {
            get;
            set;
        }
        public XtraReportARSummaryAccordingToSOA()
        {
            InitializeComponent();
        }

        public XtraReportARSummaryAccordingToSOA(object obj)
        {
            InitializeComponent();
            this.DataSource = obj;
        }

        public void LoadData()
        {

        }
  ////int? DocumentId = null;
  //      private Inventory.InventoryDatasetTableAdapters.DocumentInfoViewTableAdapter documentInfoViewTableAdapter;
  //      private Inventory.InventoryDatasetTableAdapters.StockIssuanceDetailViewTableAdapter stockIssuanceDetailViewTableAdapter;
  //      private Inventory.InventoryDatasetTableAdapters.StockIssuanceTableAdapter stockIssuanceTableAdapter;
  //      private Inventory.InventoryDataset inventoryDataset1=null;
  //      private Inventory.InventoryDatasetTableAdapters.StockIssuanceHeaderViewTableAdapter stockIssuanceHeaderViewTableAdapter;

        
  //    public void LoadData(int? DocumentId)
  //      {

  //          documentInfoViewTableAdapter = new InventoryDatasetTableAdapters.DocumentInfoViewTableAdapter();
  //          stockIssuanceDetailViewTableAdapter = new InventoryDatasetTableAdapters.StockIssuanceDetailViewTableAdapter();
  //          stockIssuanceTableAdapter = new InventoryDatasetTableAdapters.StockIssuanceTableAdapter();
  //          inventoryDataset1 = new InventoryDataset();
  //          stockIssuanceHeaderViewTableAdapter = new InventoryDatasetTableAdapters.StockIssuanceHeaderViewTableAdapter();

  //          this.stockIssuanceTableAdapter.FillByDocumentId(this.inventoryDataset1.StockIssuance, DocumentId);
  //          this.stockIssuanceHeaderViewTableAdapter.FillByDocumentId(this.inventoryDataset1.StockIssuanceHeaderView, DocumentId);
  //          this.stockIssuanceDetailViewTableAdapter.FillByDocumentId(this.inventoryDataset1.StockIssuanceDetailView, DocumentId);
  //          this.documentInfoViewTableAdapter.FillByDocumentId(this.inventoryDataset1.DocumentInfoView, Convert.ToInt32(DocumentId));
  //          //Enterprise.Controls.InheritedControls.xpDataViewStockMovementLedger xpd = this.xpDataViewStockMovementLedger1;
  //          this.DataSource = inventoryDataset1;

  //          documentInfoViewTableAdapter = null; // new InventoryDatasetTableAdapters.DocumentInfoViewTableAdapter();
  //          stockIssuanceDetailViewTableAdapter = null; // new InventoryDatasetTableAdapters.StockIssuanceDetailViewTableAdapter();
  //          stockIssuanceTableAdapter = null; // new InventoryDatasetTableAdapters.StockIssuanceTableAdapter();
  //                                            // inventoryDataset1 = new InventoryDataset();
  //          stockIssuanceHeaderViewTableAdapter = null; // new InventoryDatasetTableAdapters.StockIssuanceHeaderViewTableAdapter();


//        }
    }
}





