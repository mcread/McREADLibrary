using DevExpress.XtraPrinting;
using DevExpress.XtraPrinting.Drawing;
using DevExpress.XtraReports.UI;
using Enterprise.Types.GeneratedTypes.XPO;
using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;

namespace Enterprise.Reports.Accounting
{
    public partial class xrptVoucher : XtraReport
    {
        public Personnel approvedBy1
        { get; set; }
        public Personnel approvedBy2
        { get; set; }
        public Personnel preparedBy
        { get; set; }
        public Personnel checkedBy
        { get; set; }

        private readonly Dictionary<string, EventHandler> _controlEventHandlers = new Dictionary<string, EventHandler>();

        public xrptVoucher()
        {
            InitializeComponent();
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

        private void xrPictureBoxApprovedBy1_BeforePrint(object sender, CancelEventArgs e)
        {
            if (approvedBy1 != null)
            {
                (sender as XRPictureBox).Image = McREAD.Utilities.MoreFunctions.ByteArrayToImage(approvedBy1.Signature);
                (sender as XRPictureBox).Visible = true;
            }
        }

        private void xrPictureBoxApprovedBy2_BeforePrint(object sender, CancelEventArgs e)
        {
            if (approvedBy2 != null)
            {
                (sender as XRPictureBox).Image = McREAD.Utilities.MoreFunctions.ByteArrayToImage(approvedBy2.Signature);
                (sender as XRPictureBox).Visible = true;
            }
        }

        private void xrPictureBoxCheckedBy_BeforePrint(object sender, CancelEventArgs e)
        {
            if (checkedBy != null)
            {
                (sender as XRPictureBox).Image = McREAD.Utilities.MoreFunctions.ByteArrayToImage(checkedBy.Signature);
                (sender as XRPictureBox).Visible = true;
            }
        }



        public bool IsPayee
        {
            get; set;
        }
        private void ReportFooterSectionCheck1_BeforePrint(object sender, CancelEventArgs e)
        {
            //SubBand sub = sender as SubBand;
            //    if (!IsPayee)
            //        sub.Borders = DevExpress.XtraPrinting.BorderSide.All;
            //    else
        }

        private void ReportFooterSectionCheck2_BeforePrint(object sender, CancelEventArgs e)
        {

            //SubBand sub = sender as SubBand;
            //if (!IsPayee)
            //    sub.Borders = DevExpress.XtraPrinting.BorderSide.All;
            //else
            //    sub.Borders = DevExpress.XtraPrinting.BorderSide.Bottom;

        }

        private void xrLineTop_BeforePrint(object sender, CancelEventArgs e)
        {
            //XRLine sub = sender as XRLine;
            //if (!IsPayee)
            //    sub.Visible = true;
            //else
            //    sub.Visible = false;

        }

        private void xrLabel_BeforePrint(object sender, CancelEventArgs e)
        {
            XRLabel val = (XRLabel)sender;
            if (!string.IsNullOrEmpty(val.Text))
                if (Convert.ToDecimal(val.Text) == 0)
                    ((XRLabel)sender).Text = "-";
        }
        public void AddTextWaterMark(string text)
        {
            Watermark.Text = text;
            Watermark.Font = new Font("Arial", 75, FontStyle.Bold);
            Watermark.ForeColor = Color.Red;
            Watermark.TextTransparency = 20;
            Watermark.TextDirection = DirectionMode.ForwardDiagonal;
            
        }

        private void xrptVoucher_BeforePrint(object sender, CancelEventArgs e)
        {

        }

        public void SectionHeader_BeforePrint(object sender, CancelEventArgs e)
        {
            float maxHeight = Math.Max(Text1.HeightF, Math.Max(Text9.HeightF, xrRichText1.HeightF));

            Text1.HeightF = maxHeight;
            Text9.HeightF = maxHeight;
            xrRichText1.HeightF = maxHeight;
        }

        public void Text1_SizeChanged(object sender, DevExpress.XtraReports.UI.ChangeEventArgs e)
        {
            float maxHeight = Math.Max(Text1.HeightF, Math.Max(Text9.HeightF, xrRichText1.HeightF));

            Text1.HeightF = maxHeight;
            Text9.HeightF = maxHeight;
            xrRichText1.HeightF = maxHeight;
        }

        public void Text1_BeforePrint(object sender, CancelEventArgs e)
        {
            float maxHeight = Math.Max(Text1.HeightF, Math.Max(Text9.HeightF, xrRichText1.HeightF));

            Text1.HeightF = maxHeight;
            Text9.HeightF = maxHeight;
            xrRichText1.HeightF = maxHeight;
        }

        public void pageHeaderBand1_BeforePrint(object sender, CancelEventArgs e)
        {
            float maxHeight = Math.Max(Text1.HeightF, Math.Max(Text9.HeightF, xrRichText1.HeightF));

            Text1.HeightF = maxHeight;
            Text9.HeightF = maxHeight;
            xrRichText1.HeightF = maxHeight;
        }

        public void Text1_PrintOnPage(object sender, PrintOnPageEventArgs e)
        {
            float maxHeight = Math.Max(Text1.HeightF, Math.Max(Text9.HeightF, xrRichText1.HeightF));

            Text1.HeightF = maxHeight;
            Text9.HeightF = maxHeight;
            xrRichText1.HeightF = maxHeight;
        }
    }
}
