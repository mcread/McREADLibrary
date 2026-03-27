using System;
using System.Drawing;
using System.Collections;
using System.ComponentModel;
using DevExpress.XtraReports.UI;
using Enterprise.Types.GeneratedTypes.XPO;

namespace Enterprise.Reports
{
    public partial class xrptSalesReturn : McREAD.Utilities.McXtraReport
    {
        public Personnel approvedBy1
        { get; set; }
        public Personnel approvedBy2
        { get; set; }
        public Personnel preparedBy
        { get; set; }

        public Personnel receivedBy
        { get; set; }


        public xrptSalesReturn()
        {
            InitializeComponent();
        }

        public xrptSalesReturn(object obj)
        {
            InitializeComponent();
            this.DataSource = obj;
        }

        //private Enterprise.Reports.InventoryDatasetTableAdapters.DocumentInfoViewTableAdapter documentInfoViewTableAdapter;
        //private Enterprise.Reports.InventoryDatasetTableAdapters.SalesReturnDetailViewTableAdapter stockReceiptDetailViewTableAdapter;
        //private Enterprise.Reports.InventoryDataset inventoryDataset1 = null;
        //private Enterprise.Reports.InventoryDatasetTableAdapters.SalesReturnHeaderViewTableAdapter stockReceiptHeaderViewTableAdapter;

        //public void LoadData(int? DocumentId)
        //{
        //    documentInfoViewTableAdapter = new InventoryDatasetTableAdapters.DocumentInfoViewTableAdapter();
        //    stockReceiptDetailViewTableAdapter = new InventoryDatasetTableAdapters.SalesReturnDetailViewTableAdapter();
        //    inventoryDataset1 = new InventoryDataset();
        //    stockReceiptHeaderViewTableAdapter = new InventoryDatasetTableAdapters.SalesReturnHeaderViewTableAdapter();

        //    this.stockReceiptHeaderViewTableAdapter.FillByDocumentId(this.inventoryDataset1.SalesReturnHeaderView, DocumentId);
        //    this.stockReceiptDetailViewTableAdapter.FillByDocumentId(this.inventoryDataset1.SalesReturnDetailView, DocumentId);
        //    this.documentInfoViewTableAdapter.FillByDocumentId(this.inventoryDataset1.DocumentInfoView, Convert.ToInt32(DocumentId));
        //    //Enterprise.Controls.InheritedControls.xpDataViewStockMovementLedger xpd = this.xpDataViewStockMovementLedger1;
        //    this.DataSource = inventoryDataset1;

        //    documentInfoViewTableAdapter = null; // new InventoryDatasetTableAdapters.DocumentInfoViewTableAdapter();
        //    stockReceiptDetailViewTableAdapter = null; // new InventoryDatasetTableAdapters.SalesReturnDetailViewTableAdapter();
        //    stockReceiptHeaderViewTableAdapter = null; // new InventoryDatasetTableAdapters.SalesReturnHeaderViewTableAdapter();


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

        private void xrTableCellQuantity_BeforePrint(object sender, CancelEventArgs e)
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
