using DevExpress.XtraReports.UI;
using Enterprise.Types.GeneratedTypes.XPO;
using System;
using System.Collections;
using System.ComponentModel;
using System.Drawing;

namespace Enterprise.Reports.Accounting
{
    public partial class xrptCashReceipt0 : McREAD.Utilities.McXtraReport
    {
        public Personnel preparedBy
        { get; set; }

        public xrptCashReceipt0()
        {
            InitializeComponent();
        }

        private void PrepareBySign_BeforePrint(object sender, CancelEventArgs e)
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

        private void xrLabel_BeforePrint(object sender, CancelEventArgs e)
        {
            XRLabel val = (XRLabel)sender;
            if (!string.IsNullOrEmpty(val.Text))
                if (Convert.ToDecimal(val.Text) == 0)
                    ((XRLabel)sender).Text = "-";
        }
    }
}
