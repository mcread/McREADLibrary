using System;
using System.Drawing;
using System.Collections;
using System.ComponentModel;
using DevExpress.XtraReports.UI;

namespace Enterprise.Reports
{
    public partial class xrptStockReceipt2 : DevExpress.XtraReports.UI.XtraReport
    {
        public xrptStockReceipt2()
        {
            InitializeComponent();
        }

        public xrptStockReceipt2(object obj)
        {
            InitializeComponent();
            this.DataSource = obj;
        }

        private Enterprise.Reports.InventoryDatasetTableAdapters.DocumentInfoViewTableAdapter documentInfoViewTableAdapter;
        private Enterprise.Reports.InventoryDatasetTableAdapters.StockReceiptDetailViewTableAdapter stockReceiptDetailViewTableAdapter;
        private Enterprise.Reports.InventoryDataset inventoryDataset1 = null;
        private Enterprise.Reports.InventoryDatasetTableAdapters.StockReceiptHeaderViewTableAdapter stockReceiptHeaderViewTableAdapter;

        public void LoadData(int? DocumentId)
        {

            documentInfoViewTableAdapter = new InventoryDatasetTableAdapters.DocumentInfoViewTableAdapter();
            stockReceiptDetailViewTableAdapter = new InventoryDatasetTableAdapters.StockReceiptDetailViewTableAdapter();
            inventoryDataset1 = new InventoryDataset();
            stockReceiptHeaderViewTableAdapter = new InventoryDatasetTableAdapters.StockReceiptHeaderViewTableAdapter();

            this.documentInfoViewTableAdapter.FillByDocumentId(this.inventoryDataset1.DocumentInfoView, Convert.ToInt32(DocumentId));
            this.stockReceiptHeaderViewTableAdapter.FillByDocumentId(this.inventoryDataset1.StockReceiptHeaderView, DocumentId);
            this.stockReceiptDetailViewTableAdapter.FillByDocumentId(this.inventoryDataset1.StockReceiptDetailView, DocumentId);
            //Enterprise.Controls.InheritedControls.xpDataViewStockMovementLedger xpd = this.xpDataViewStockMovementLedger1;
            this.DataSource = inventoryDataset1;

            documentInfoViewTableAdapter = null; // new InventoryDatasetTableAdapters.DocumentInfoViewTableAdapter();
            stockReceiptDetailViewTableAdapter = null; // new InventoryDatasetTableAdapters.StockReceiptDetailViewTableAdapter();
            stockReceiptHeaderViewTableAdapter = null; // new InventoryDatasetTableAdapters.StockReceiptHeaderViewTableAdapter();


        }

    }
}
