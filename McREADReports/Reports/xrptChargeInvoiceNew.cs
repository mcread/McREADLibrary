using System;
using System.Drawing;
using System.Collections;
using System.ComponentModel;
using DevExpress.XtraReports.UI;
using Enterprise.Types.GeneratedTypes.XPO;
//using Remotion.Mixins.Definitions;

namespace Enterprise.Reports
{
    public partial class xrptChargeInvoice : McREAD.Utilities.McXtraReport
    {
        public Personnel approvedBy1
        { get; set; }
        public Personnel approvedBy2
        { get; set; }
        public Personnel preparedBy
        { get; set; }

        private float previousLabelTop = 0;
        private float previousLabelLeft = 0;
        private float previousLabelBottom = 0;
        private float previousLabelRight = 0;

        private int CurrentPageIndex = 0;
        private int CurrentPageCount = 0;

        public xrptChargeInvoice()
        {
            InitializeComponent();
            
           
        }

        public xrptChargeInvoice(object obj)
        {
            InitializeComponent();
            this.DataSource = obj;
        }

        private Enterprise.Reports.InventoryDatasetTableAdapters.DocumentInfoViewTableAdapter documentInfoViewTableAdapter;
        private Enterprise.Reports.InventoryDatasetTableAdapters.StockReceiptDetailViewTableAdapter stockReceiptDetailViewTableAdapter;
        private Enterprise.Reports.InventoryDataset inventoryDataset1 = null;
        private Enterprise.Reports.InventoryDatasetTableAdapters.StockReceiptHeaderViewTableAdapter stockReceiptHeaderViewTableAdapter;

        private void xrLabelPreparedBy_BeforePrint(object sender, CancelEventArgs e)
        {

        }

        private void xrTableCellStockDescription_BeforePrint(object sender, CancelEventArgs e)
        {
            XRTableCell xRTableCell = (XRTableCell)sender;
            // Get the location of the label
            float currentLabelTop = xRTableCell.BoundsF.Top;
            float currentLabelLeft = xRTableCell.BoundsF.Left;
            float currentLabelBottom = xRTableCell.BoundsF.Bottom;
            float currentLabelRight = xRTableCell.BoundsF.Right;

            // Get the current page number
            int pageNumber = CurrentPageIndex;

            // Check if the current label is printed at the bottom of the detail band
            if (currentLabelTop < previousLabelTop && pageNumber < CurrentPageCount - 1)
            {
                // Force a page break to print the label at the top of the detail band on the next page
                Detail.PageBreak = DevExpress.XtraReports.UI.PageBreak.AfterBand;
            }


            // Check if the current label is printed at the bottom of the detail band
            if (currentLabelTop < previousLabelTop && pageNumber < CurrentPageCount - 1)
            {
                // Force a page break to print the label at the top of the detail band on the next page
                Detail.PageBreak = DevExpress.XtraReports.UI.PageBreak.AfterBand;
            }
            // Do something with the page number (e.g., assign it to a label)
            // xRTableCell.Text = "Page " + pageNumber.ToString();

            // Update the previous label Y position
            previousLabelTop = currentLabelTop;

        }


        private void xrPageInfo2_BeforePrint(object sender, CancelEventArgs e)
        {
            XRPageInfo pgInfo = (XRPageInfo)sender;
            if (pgInfo != null)
            {
              

            }
        }

        private void xrTableCellStockDescription_PrintOnPage(object sender, PrintOnPageEventArgs e)
        {
            CurrentPageIndex = e.PageIndex;
            CurrentPageCount = e.PageCount;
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
            //  = Iif([YourCalculatedField] Mod 1 = 0, FormatString('{0:0}'), FormatString('{0:0.00}'))
        }

          
    }
}
