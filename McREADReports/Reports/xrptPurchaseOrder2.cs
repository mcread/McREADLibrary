using System;
using System.Drawing;
using System.Collections;
using System.ComponentModel;
using DevExpress.XtraReports.UI;
using System.IO;
using Enterprise.Types.GeneratedTypes.XPO;
using DevExpress.Xpo;

namespace Enterprise.Reports
{
    public partial class xrptPurchaseOrder : McREAD.Utilities.McXtraReport
    {
       public Personnel approvedBy1
        { get; set; }
        public Personnel approvedBy2
        { get; set; }
        public Personnel preparedBy
        { get; set; }
        
        public xrptPurchaseOrder()
        {
            InitializeComponent();
        }

        private void Section2_BeforePrint(object sender, CancelEventArgs e)
        {
         
        }

        private void xrPictureBox01_BeforePrint(object sender, CancelEventArgs e)
        {
            if (approvedBy1 != null)
            {
                (sender as XRPictureBox).Image = McREAD.Utilities.MoreFunctions.ByteArrayToImage(approvedBy1.Signature);
                (sender as XRPictureBox).Visible = true;
            }
        }

        private void xrPictureBox02_BeforePrint(object sender, CancelEventArgs e)
        {
            if (approvedBy2 != null)
            {
                (sender as XRPictureBox).Image = McREAD.Utilities.MoreFunctions.ByteArrayToImage(approvedBy2.Signature);
                (sender as XRPictureBox).Visible = true;
               // (sender as XRPictureBox).ImageSource
            }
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

        private void xrLabelCVNo_BeforePrint(object sender, CancelEventArgs e)
        {

        }

        private void Quantity1_BeforePrint(object sender, CancelEventArgs e)
        {
            XRLabel val = (XRLabel)sender;
            decimal value = 0;

            if (!string.IsNullOrEmpty(val.Text))
            {
                value = Convert.ToDecimal(val.Text);
            }
          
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
