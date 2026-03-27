using System;
using System.Drawing;
using System.Collections;
using System.ComponentModel;
using DevExpress.XtraReports.UI;

namespace Enterprise.Reports
{
    public partial class XtraReportWithdrawal : McREAD.Utilities.McXtraReport
    {
        public XtraReportWithdrawal()
        {
            InitializeComponent();
        }

        public XtraReportWithdrawal(object obj)
        {
            InitializeComponent();
            this.DataSource = obj;
        }

        //int? DocumentId = null;
        private Enterprise.Reports.InventoryDatasetTableAdapters.DocumentInfoViewTableAdapter documentInfoViewTableAdapter;
        private Enterprise.Reports.InventoryDatasetTableAdapters.StockIssuanceDetailViewTableAdapter stockIssuanceDetailViewTableAdapter;
        private Enterprise.Reports.InventoryDatasetTableAdapters.StockIssuanceTableAdapter stockIssuanceTableAdapter;
        private Enterprise.Reports.InventoryDataset inventoryDataset1=null;
        private Enterprise.Reports.InventoryDatasetTableAdapters.StockIssuanceHeaderViewTableAdapter stockIssuanceHeaderViewTableAdapter;

        public void LoadData(int? DocumentId)
        {

            documentInfoViewTableAdapter = new InventoryDatasetTableAdapters.DocumentInfoViewTableAdapter();
            stockIssuanceDetailViewTableAdapter = new InventoryDatasetTableAdapters.StockIssuanceDetailViewTableAdapter();
            stockIssuanceTableAdapter = new InventoryDatasetTableAdapters.StockIssuanceTableAdapter();
            inventoryDataset1 = new InventoryDataset();
            stockIssuanceHeaderViewTableAdapter = new InventoryDatasetTableAdapters.StockIssuanceHeaderViewTableAdapter();

            this.stockIssuanceTableAdapter.FillByDocumentId(this.inventoryDataset1.StockIssuance, DocumentId);
            this.stockIssuanceHeaderViewTableAdapter.FillByDocumentId(this.inventoryDataset1.StockIssuanceHeaderView, DocumentId);
            this.stockIssuanceDetailViewTableAdapter.FillByDocumentId(this.inventoryDataset1.StockIssuanceDetailView, DocumentId);
            this.documentInfoViewTableAdapter.FillByDocumentId(this.inventoryDataset1.DocumentInfoView, Convert.ToInt32(DocumentId));
            //Enterprise.Controls.InheritedControls.xpDataViewStockMovementLedger xpd = this.xpDataViewStockMovementLedger1;
            this.DataSource = inventoryDataset1;

            documentInfoViewTableAdapter = null; // new InventoryDatasetTableAdapters.DocumentInfoViewTableAdapter();
            stockIssuanceDetailViewTableAdapter = null; // new InventoryDatasetTableAdapters.StockIssuanceDetailViewTableAdapter();
            stockIssuanceTableAdapter = null; // new InventoryDatasetTableAdapters.StockIssuanceTableAdapter();
                                              // inventoryDataset1 = new InventoryDataset();
            stockIssuanceHeaderViewTableAdapter = null; // new InventoryDatasetTableAdapters.StockIssuanceHeaderViewTableAdapter();


        }

        private void xrTableCell18_BeforePrint(object sender, CancelEventArgs e)
        {
            XRLabel val = (XRLabel)sender;
            decimal value = Convert.ToDecimal(val.Text);
            var diff = Math.Floor(value);
            if (value - diff == 0)
            {
                ((XRLabel)sender).Text = string.Format("{0:0}", value);
            }
            else
            {
                ((XRLabel)sender).Text = string.Format("{0:0.00}", value);

            }
            //  = Iif([YourCalculatedField] Mod 1 = 0, FormatString('{0:0}'), FormatString('{0:0.00}'))
        }
    }
}





