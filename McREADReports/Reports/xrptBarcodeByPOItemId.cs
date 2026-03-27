using System;
using System.Drawing;
using System.Collections;
using System.ComponentModel;
using DevExpress.XtraReports.UI;

namespace Enterprise.Reports
{
    public partial class xrptBarcode : DevExpress.XtraReports.UI.XtraReport
    {
        public xrptBarcode()
        {
            InitializeComponent();
        }

        private void Detail_BeforePrint(object sender, CancelEventArgs e)
        {

        }
    }
}
