using System;
using System.Drawing;
using System.Collections;
using System.ComponentModel;
using DevExpress.XtraReports.UI;
using Enterprise.Types.GeneratedTypes.XPO;

namespace Enterprise.Reports
{
    public partial class xrptStockReturn : DevExpress.XtraReports.UI.XtraReport
    {
        public Personnel approvedBy1
        { get; set; }
        public Personnel approvedBy2
        { get; set; }
        public Personnel preparedBy
        { get; set; }

        public Personnel receivedBy
        { get; set; }


        public xrptStockReturn()
        {
            InitializeComponent();
        }

        public xrptStockReturn(object obj)
        {
            InitializeComponent();
            this.DataSource = obj;
        }

        //private Enterprise.Reports.InventoryDatasetTableAdapters.DocumentInfoViewTableAdapter documentInfoViewTableAdapter;
        //private Enterprise.Reports.InventoryDatasetTableAdapters.StockReceiptDetailViewTableAdapter stockReceiptDetailViewTableAdapter;
        //private Enterprise.Reports.InventoryDataset inventoryDataset1 = null;
        //private Enterprise.Reports.InventoryDatasetTableAdapters.StockReceiptHeaderViewTableAdapter stockReceiptHeaderViewTableAdapter;

        //public void LoadData(int? DocumentId)
        //{
        //    documentInfoViewTableAdapter = new InventoryDatasetTableAdapters.DocumentInfoViewTableAdapter();
        //    stockReceiptDetailViewTableAdapter = new InventoryDatasetTableAdapters.StockReceiptDetailViewTableAdapter();
        //    inventoryDataset1 = new InventoryDataset();
        //    stockReceiptHeaderViewTableAdapter = new InventoryDatasetTableAdapters.StockReceiptHeaderViewTableAdapter();

        //    this.stockReceiptHeaderViewTableAdapter.FillByDocumentId(this.inventoryDataset1.StockReceiptHeaderView, DocumentId);
        //    this.stockReceiptDetailViewTableAdapter.FillByDocumentId(this.inventoryDataset1.StockReceiptDetailView, DocumentId);
        //    this.documentInfoViewTableAdapter.FillByDocumentId(this.inventoryDataset1.DocumentInfoView, Convert.ToInt32(DocumentId));
        //    //Enterprise.Controls.InheritedControls.xpDataViewStockMovementLedger xpd = this.xpDataViewStockMovementLedger1;
        //    this.DataSource = inventoryDataset1;

        //    documentInfoViewTableAdapter = null; // new InventoryDatasetTableAdapters.DocumentInfoViewTableAdapter();
        //    stockReceiptDetailViewTableAdapter = null; // new InventoryDatasetTableAdapters.StockReceiptDetailViewTableAdapter();
        //    stockReceiptHeaderViewTableAdapter = null; // new InventoryDatasetTableAdapters.StockReceiptHeaderViewTableAdapter();


        //}


        private void xrPictureBoxPreparedBy_BeforePrint(object sender, CancelEventArgs e)
        {
            if (preparedBy != null)
            {
                var image = McREAD.Utilities.MoreFunctions.ByteArrayToImage(preparedBy.Signature);
                if (image != null)
                {
                    (sender as XRPictureBox).Image = image;
                    (sender as XRPictureBox).Visible = true;
                }
            }
        }

        private void xrPictureBoxReceivedBy_BeforePrint(object sender, CancelEventArgs e)
        {
            if (receivedBy != null)
            {
                var image = McREAD.Utilities.MoreFunctions.ByteArrayToImage(receivedBy.Signature);
                if (image != null)
                {
                    (sender as XRPictureBox).Image = image;
                    (sender as XRPictureBox).Visible = true;
                }
            }
        }

        private void xrTableCell32_BeforePrint(object sender, CancelEventArgs e)
        {
            if (this.GetCurrentColumnValue("LinesField") != null)
            {
                string lines = this.GetCurrentColumnValue("LinesField").ToString();
                XRLabel xrLabel = sender as XRLabel;

                xrLabel.Text = lines;
                if (xrLabel.Lines.Length > 4)
                {
                    xrLabel.Text = xrLabel.Lines[0] + Environment.NewLine + xrLabel.Lines[1];
                    xrLabel.Text += Environment.NewLine + xrLabel.Lines[2] + Environment.NewLine + xrLabel.Lines[3];
                }
            }
        }
    }
}
