using System;
using System.Drawing;
using System.Collections;
using System.ComponentModel;
using DevExpress.XtraReports.UI;

namespace McREAD.UI.Reports
{
    public partial class xrptBarcodeByStockReceiptDetailId : DevExpress.XtraReports.UI.XtraReport
    {
        public xrptBarcodeByStockReceiptDetailId
()
        {
            InitializeComponent();
        }

        private void Detail_BeforePrint(object sender, CancelEventArgs e)
        {

        }
    }
}
