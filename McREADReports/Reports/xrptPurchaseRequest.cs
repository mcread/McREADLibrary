using DevExpress.XtraReports.UI;
using System;
using System.Collections;
using System.ComponentModel;
using System.Drawing;
using Enterprise.Types.GeneratedTypes.XPO;
using McREAD.Utilities;
using Enterprise.Types.Generated.XPO.Database;

namespace Enterprise.Reports
{
    public partial class xrptPurchaseRequest : DevExpress.XtraReports.UI.XtraReport
    {
        public Personnel approvedBy1
        { get; set; }
        public Personnel approvedBy2
        { get; set; }
        public Personnel preparedBy
        { get; set; }

        public Personnel receivedBy
        { get; set; }

        public DocumentInfoView Doc_Info
        {
            get;
            set;
        }

        public bool HasRemarks
        {
            get;set;
        }

        public xrptPurchaseRequest()
        {
            InitializeComponent();
        }

        private void xrPictureBoxPreparedBySign_BeforePrint(object sender, CancelEventArgs e)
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

        private void xrTableCell10_BeforePrint(object sender, CancelEventArgs e)
        {
            if ((sender as XRLabel).Value is Boolean)
            {
                bool value = Convert.ToBoolean((sender as XRLabel).Value);
                (sender as XRLabel).Text = value.ToYesNoString();
            }
        }

        private void xrTableCell_PrintedTimeStamp_BeforePrint(object sender, CancelEventArgs e)
        {
            if (Enterprise.Controls.Globals.LoggedPersonnel != null)
                (sender as XRTableCell).Text = $"Printed: {DateTime.Now.ToString()}, By:{Enterprise.Controls.Globals.LoggedPersonnel.Username}";
        }

        private void xrTableCell_Doc_Info_BeforePrint(object sender, CancelEventArgs e)
        {
            if (Doc_Info != null)
            {
                (sender as XRTableCell).Text = $"Doc #:{Doc_Info.DocumentId}, Created: {Doc_Info.Created.ToString()}";
            }
        }

        private void reportFooterBand1_BeforePrint(object sender, CancelEventArgs e)
        {      
            
        }

        private void xrLabelRemarks_BeforePrint(object sender, CancelEventArgs e)
        {
            ((XRLabel)sender).Visible = HasRemarks;
        }

        private void xrPictureBoxApprovedBy1_BeforePrint(object sender, CancelEventArgs e)
        {
            if (approvedBy1 != null)
            {
                var image = McREAD.Utilities.MoreFunctions.ByteArrayToImage(approvedBy1.Signature);
                if (image != null)
                {
                    (sender as XRPictureBox).Image = image;
                    (sender as XRPictureBox).Visible = true;
                }
            }
        }

        private void xrTableCell1_BeforePrint(object sender, CancelEventArgs e)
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
