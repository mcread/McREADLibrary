using DevExpress.XtraReports.UI;
using System;
using System.Collections;
using System.ComponentModel;
using System.Drawing;
using Enterprise.Types.GeneratedTypes.XPO;

namespace Enterprise.Controls.Reports
{
    public partial class XtraReportCashReceipt : DevExpress.XtraReports.UI.XtraReport
    {
        public XtraReportCashReceipt()
        {
            InitializeComponent();
        }

        public Personnel preparedBy
        { get; set; }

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
            if (Convert.ToDecimal(val.Text) == 0)
                ((XRLabel)sender).Text = "-";
        }

    }
}
