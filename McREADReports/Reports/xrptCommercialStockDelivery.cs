using System;
using System.Drawing;
using System.Collections;
using System.ComponentModel;
using DevExpress.XtraReports.UI;
using Enterprise.Types.GeneratedTypes.XPO;
using DevExpress.XtraPrinting.Drawing;
using McREAD.Utilities;

namespace Enterprise.Reports
{
    public partial class xrptCommercialStockDelivery : DevExpress.XtraReports.UI.XtraReport
    {
        public Personnel approvedBy1
        { get; set; }
        public Personnel approvedBy2
        { get; set; }
        public Personnel preparedBy
        { get; set; }

        public xrptCommercialStockDelivery()
        {
            InitializeComponent();
        }

        public xrptCommercialStockDelivery(object obj)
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

            documentInfoViewTableAdapter = new Enterprise.Reports.InventoryDatasetTableAdapters.DocumentInfoViewTableAdapter();
            stockReceiptDetailViewTableAdapter = new Enterprise.Reports.InventoryDatasetTableAdapters.StockReceiptDetailViewTableAdapter();
            inventoryDataset1 = new Enterprise.Reports.InventoryDataset();
            stockReceiptHeaderViewTableAdapter = new Enterprise.Reports.InventoryDatasetTableAdapters.StockReceiptHeaderViewTableAdapter();

            this.documentInfoViewTableAdapter.FillByDocumentId(this.inventoryDataset1.DocumentInfoView, Convert.ToInt32(DocumentId));
            this.stockReceiptHeaderViewTableAdapter.FillByDocumentId(this.inventoryDataset1.StockReceiptHeaderView, DocumentId);
            this.stockReceiptDetailViewTableAdapter.FillByDocumentId(this.inventoryDataset1.StockReceiptDetailView, DocumentId);
            //Enterprise.Controls.InheritedControls.xpDataViewStockMovementLedger xpd = this.xpDataViewStockMovementLedger1;
            this.DataSource = inventoryDataset1;

            documentInfoViewTableAdapter = null; // new InventoryDatasetTableAdapters.DocumentInfoViewTableAdapter();
            stockReceiptDetailViewTableAdapter = null; // new InventoryDatasetTableAdapters.StockReceiptDetailViewTableAdapter();
            stockReceiptHeaderViewTableAdapter = null; // new InventoryDatasetTableAdapters.StockReceiptHeaderViewTableAdapter();


        }

        private void reportFooterBand1_BeforePrint(object sender, CancelEventArgs e)
        {

        }

        private void xrptCommercialStockDelivery_BeforePrint(object sender, CancelEventArgs e)
        {
            // Define the top margin for the watermark
            float topMargin = 50; // Adjust this value as needed
                                  // Access the watermark

        }

        private void xrTableCellUnitPrice_BeforePrint(object sender, CancelEventArgs e)
        {
            XRTableCell val = (XRTableCell)sender;
            if (string.IsNullOrEmpty(val.Text))
            {
                ((XRLabel)sender).Text = "-";
                return;
            }
            else
            {
                decimal value = Convert.ToDecimal(val.Text);
                var diff = Math.Floor(value);
                if (value - diff == 0)
                {
                    ((XRLabel)sender).Text = string.Format("{0:N2}", value);
                }
                else
                {
                    ((XRLabel)sender).Text = string.Format("{0:0.00}", value);
                }
            }
            //if (Convert.ToDecimal(val.Text) == 0)
            //    ((XRLabel)sender).Text = "-";
        }

        private void xrTableCellTotalPrice_BeforePrint(object sender, CancelEventArgs e)
        {
            XRTableCell val = (XRTableCell)sender;
            if (string.IsNullOrEmpty(val.Text))
            {
                ((XRLabel)sender).Text = "-";
                return;
            }
            else
            {
                decimal value = Convert.ToDecimal(val.Text);
                var diff = Math.Floor(value);
                if (value - diff == 0)
                {
                    ((XRLabel)sender).Text = string.Format("{0:n2}", value);
                }
                else
                {
                    ((XRLabel)sender).Text = string.Format("{0:0.00}", value);
                }
            }
            //if (Convert.ToDecimal(val.Text) == 0)
            //    ((XRLabel)sender).Text = "-";
        }

        private void xrTableCellQuantity_BeforePrint(object sender, CancelEventArgs e)
        {
            XRLabel val = (XRLabel)sender;
            if (string.IsNullOrEmpty(val.Text))
            {
                ((XRLabel)sender).Text = "-";
                return;
            }
            else
            {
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
}
