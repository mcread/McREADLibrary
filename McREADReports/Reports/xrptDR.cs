using DevExpress.XtraReports.UI;
using Enterprise.Types.GeneratedTypes.XPO;
using System;
using System.Collections;
using System.ComponentModel;
using System.Drawing;

namespace Enterprise.Reports
{
    public partial class xrptDR : DevExpress.XtraReports.UI.XtraReport
    {
        public xrptDR()
        {
            InitializeComponent();
        }


        public Personnel checkedBy
        { get; set; }
        public Personnel approvedBy2
        { get; set; }
        public Personnel preparedBy
        { get; set; }
        public Personnel receivedBy
        { get; set; }



        public xrptDR(object obj)
        {
            InitializeComponent();
            this.DataSource = obj;
        }

        private Enterprise.Reports.InventoryDatasetTableAdapters.DocumentInfoViewTableAdapter documentInfoViewTableAdapter;
        private Enterprise.Reports.InventoryDatasetTableAdapters.StockReceiptDetailViewTableAdapter stockReceiptDetailViewTableAdapter;
        private Enterprise.Reports.InventoryDatasetTableAdapters.StockReceiptHeaderViewTableAdapter stockReceiptHeaderViewTableAdapter;

        public void LoadData(int? DocumentId)
        {

            documentInfoViewTableAdapter = new Enterprise.Reports.InventoryDatasetTableAdapters.DocumentInfoViewTableAdapter();// InventoryDatasetTableAdapters.DocumentInfoViewTableAdapter();
            stockReceiptDetailViewTableAdapter = new Enterprise.Reports.InventoryDatasetTableAdapters.StockReceiptDetailViewTableAdapter();// InventoryDatasetTableAdapters.StockReceiptDetailViewTableAdapter();
            inventoryDataset1 = new Enterprise.Reports.InventoryDataset(); // InventoryDataset();
            stockReceiptHeaderViewTableAdapter = new Enterprise.Reports.InventoryDatasetTableAdapters.StockReceiptHeaderViewTableAdapter();// InventoryDatasetTableAdapters.StockReceiptHeaderViewTableAdapter();

            this.documentInfoViewTableAdapter.FillByDocumentId(this.inventoryDataset1.DocumentInfoView, Convert.ToInt32(DocumentId));
            this.stockReceiptHeaderViewTableAdapter.FillByDocumentId(this.inventoryDataset1.StockReceiptHeaderView, DocumentId);
            this.stockReceiptDetailViewTableAdapter.FillByDocumentId(this.inventoryDataset1.StockReceiptDetailView, DocumentId);
            //  Enterprise.Controls.InheritedControls.xpDataViewStockMovementLedger xpd =  this.xpDataViewStockMovementLedger1;
            this.DataSource = inventoryDataset1;

            documentInfoViewTableAdapter = null; // new InventoryDatasetTableAdapters.DocumentInfoViewTableAdapter();
            stockReceiptDetailViewTableAdapter = null; // new InventoryDatasetTableAdapters.StockReceiptDetailViewTableAdapter();
            stockReceiptHeaderViewTableAdapter = null; // new InventoryDatasetTableAdapters.StockReceiptHeaderViewTableAdapter();


        }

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

        private void xrPictureBoxCheckedBy_BeforePrint(object sender, CancelEventArgs e)
        {
            if (checkedBy != null)
            {
                var image = McREAD.Utilities.MoreFunctions.ByteArrayToImage(checkedBy.Signature);
                if (image != null)
                {
                    (sender as XRPictureBox).Image = image;
                    (sender as XRPictureBox).Visible = true;
                }
            }
        }

        private void xrLabel1_BeforePrint(object sender, CancelEventArgs e)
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
        }
    }
}
