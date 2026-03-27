using System;
using System.Drawing;
using System.Collections;
using System.ComponentModel;
using DevExpress.XtraReports.UI;
using McREAD.Types.GeneratedTypes.XPO;

namespace McREAD.Reports
{
    public partial class xrptCashSalesInvoice : DevExpress.XtraReports.UI.XtraReport
    {
        public Personnel approvedBy1
        { get; set; }
        public Personnel approvedBy2
        { get; set; }
        public Personnel preparedBy
        { get; set; }

        public xrptCashSalesInvoice()
        {
            InitializeComponent();
        }

        public xrptCashSalesInvoice(object obj)
        {
            InitializeComponent();
            this.DataSource = obj;
        }

        private McREAD.Reports.InventoryDatasetTableAdapters.DocumentInfoViewTableAdapter documentInfoViewTableAdapter;
        private McREAD.Reports.InventoryDatasetTableAdapters.StockReceiptDetailViewTableAdapter stockReceiptDetailViewTableAdapter;
        private McREAD.Reports.InventoryDataset inventoryDataset1 = null;
        private McREAD.Reports.InventoryDatasetTableAdapters.StockReceiptHeaderViewTableAdapter stockReceiptHeaderViewTableAdapter;

       

    }
}
