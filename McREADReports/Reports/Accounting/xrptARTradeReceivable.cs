using System;
using System.Drawing;
using System.Collections;
using System.ComponentModel;
using DevExpress.XtraReports.UI;

namespace Enterprise.UI.Inventory
{
    public partial class xrptARTradeRegister : DevExpress.XtraReports.UI.XtraReport
    {
        public xrptARTradeRegister()
        {
            InitializeComponent();
        }

public xrptARTradeRegister(object obj)
        {
            InitializeComponent();
            this.DataSource = obj;
        }

        //private Inventory.InventoryDatasetTableAdapters.DocumentInfoViewTableAdapter documentInfoViewTableAdapter;
        //private Inventory.InventoryDatasetTableAdapters.StockReceiptDetailViewTableAdapter stockReceiptDetailViewTableAdapter;
        // private Inventory.InventoryDataset inventoryDataset1 = null;
        //private Inventory.InventoryDatasetTableAdapters.StockReceiptHeaderViewTableAdapter stockReceiptHeaderViewTableAdapter;

        public void LoadData(int? DocumentId)
        {
            //documentInfoViewTableAdapter = new InventoryDatasetTableAdapters.DocumentInfoViewTableAdapter();
            //stockReceiptDetailViewTableAdapter = new InventoryDatasetTableAdapters.StockReceiptDetailViewTableAdapter();
            //inventoryDataset1 = new InventoryDataset();
            //stockReceiptHeaderViewTableAdapter = new InventoryDatasetTableAdapters.StockReceiptHeaderViewTableAdapter();

            //this.stockReceiptHeaderViewTableAdapter.FillByDocumentId(this.inventoryDataset1.StockReceiptHeaderView, DocumentId);
            //this.stockReceiptDetailViewTableAdapter.FillByDocumentId(this.inventoryDataset1.StockReceiptDetailView, DocumentId);
            //this.documentInfoViewTableAdapter.FillByDocumentId(this.inventoryDataset1.DocumentInfoView, Convert.ToInt32(DocumentId));
            ////Enterprise.Controls.InheritedControls.xpDataViewStockMovementLedger xpd = this.xpDataViewStockMovementLedger1;
           // this.DataSource = inventoryDataset1;

            //documentInfoViewTableAdapter = null; // new InventoryDatasetTableAdapters.DocumentInfoViewTableAdapter();
            //stockReceiptDetailViewTableAdapter = null; // new InventoryDatasetTableAdapters.StockReceiptDetailViewTableAdapter();
            //stockReceiptHeaderViewTableAdapter = null; // new InventoryDatasetTableAdapters.StockReceiptHeaderViewTableAdapter();


        }

    }
}
