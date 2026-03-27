using System;
using System.Drawing;
using System.Collections;
using System.ComponentModel;
using DevExpress.XtraReports.UI;

namespace Enterprise.Reports
{
    public partial class xrptBarcodeSerialNumber : DevExpress.XtraReports.UI.XtraReport
    {
        public xrptBarcodeSerialNumber()
        {
            InitializeComponent();
        }

        private void Detail_BeforePrint(object sender, CancelEventArgs e)
        {

        }
    }
}
