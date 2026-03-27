namespace Enterprise.Controls.Reports
{
    partial class XtraReport1
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary> 
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.Detail = new DevExpress.XtraReports.UI.DetailBand();
            this.TopMargin = new DevExpress.XtraReports.UI.TopMarginBand();
            this.BottomMargin = new DevExpress.XtraReports.UI.BottomMarginBand();
            this.xrPageInfoPageNumber = new DevExpress.XtraReports.UI.XRPageInfo();
            this.xrPageInfoTimePrinted = new DevExpress.XtraReports.UI.XRPageInfo();
            this.xrPageInfoUserName = new DevExpress.XtraReports.UI.XRPageInfo();
            this.PageHeader = new DevExpress.XtraReports.UI.PageHeaderBand();
            this.xrLabelCompanyName = new DevExpress.XtraReports.UI.XRLabel();
            this.xrLabelBranchName = new DevExpress.XtraReports.UI.XRLabel();
            this.xrLabelReportSubHeader = new DevExpress.XtraReports.UI.XRLabel();
            this.xrLabelReportTitle = new DevExpress.XtraReports.UI.XRLabel();
            this.xrLabelAddress = new DevExpress.XtraReports.UI.XRLabel();
            this.xrPictureBoxLogo = new DevExpress.XtraReports.UI.XRPictureBox();
            this.subBand1 = new DevExpress.XtraReports.UI.SubBand();
            this.ReportHeader = new DevExpress.XtraReports.UI.ReportHeaderBand();
            this.ReportFooter = new DevExpress.XtraReports.UI.ReportFooterBand();
            this.PageFooter = new DevExpress.XtraReports.UI.PageFooterBand();
            ((System.ComponentModel.ISupportInitialize)(this)).BeginInit();
            // 
            // Detail
            // 
            this.Detail.HeightF = 21.70843F;
            this.Detail.Name = "Detail";
            this.Detail.Padding = new DevExpress.XtraPrinting.PaddingInfo(0, 0, 0, 0, 100F);
            this.Detail.TextAlignment = DevExpress.XtraPrinting.TextAlignment.TopLeft;
            // 
            // TopMargin
            // 
            this.TopMargin.HeightF = 20.83333F;
            this.TopMargin.Name = "TopMargin";
            this.TopMargin.Padding = new DevExpress.XtraPrinting.PaddingInfo(0, 0, 0, 0, 100F);
            this.TopMargin.TextAlignment = DevExpress.XtraPrinting.TextAlignment.TopLeft;
            // 
            // BottomMargin
            // 
            this.BottomMargin.Controls.AddRange(new DevExpress.XtraReports.UI.XRControl[] {
            this.xrPageInfoPageNumber,
            this.xrPageInfoTimePrinted,
            this.xrPageInfoUserName});
            this.BottomMargin.HeightF = 25F;
            this.BottomMargin.Name = "BottomMargin";
            this.BottomMargin.Padding = new DevExpress.XtraPrinting.PaddingInfo(0, 0, 0, 0, 100F);
            this.BottomMargin.TextAlignment = DevExpress.XtraPrinting.TextAlignment.TopLeft;
            // 
            // xrPageInfoPageNumber
            // 
            this.xrPageInfoPageNumber.AnchorHorizontal = DevExpress.XtraReports.UI.HorizontalAnchorStyles.Right;
            this.xrPageInfoPageNumber.Font = new DevExpress.Drawing.DXFont("Tahoma", 9.75F, DevExpress.Drawing.DXFontStyle.Bold, DevExpress.Drawing.DXGraphicsUnit.Point, new DevExpress.Drawing.DXFontAdditionalProperty[] {
            new DevExpress.Drawing.DXFontAdditionalProperty("GdiCharSet", ((byte)(0)))});
            this.xrPageInfoPageNumber.LocationFloat = new DevExpress.Utils.PointFloat(644.7917F, 1.999982F);
            this.xrPageInfoPageNumber.Name = "xrPageInfoPageNumber";
            this.xrPageInfoPageNumber.Padding = new DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100F);
            this.xrPageInfoPageNumber.SizeF = new System.Drawing.SizeF(155.2083F, 23F);
            this.xrPageInfoPageNumber.StylePriority.UseFont = false;
            this.xrPageInfoPageNumber.StylePriority.UseTextAlignment = false;
            this.xrPageInfoPageNumber.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleRight;
            this.xrPageInfoPageNumber.TextFormatString = "Page {0}of {1}";
            // 
            // xrPageInfoTimePrinted
            // 
            this.xrPageInfoTimePrinted.Font = new DevExpress.Drawing.DXFont("Tahoma", 9.75F, DevExpress.Drawing.DXFontStyle.Regular, DevExpress.Drawing.DXGraphicsUnit.Point, new DevExpress.Drawing.DXFontAdditionalProperty[] {
            new DevExpress.Drawing.DXFontAdditionalProperty("GdiCharSet", ((byte)(0)))});
            this.xrPageInfoTimePrinted.LocationFloat = new DevExpress.Utils.PointFloat(0F, 1.999982F);
            this.xrPageInfoTimePrinted.Name = "xrPageInfoTimePrinted";
            this.xrPageInfoTimePrinted.Padding = new DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100F);
            this.xrPageInfoTimePrinted.PageInfo = DevExpress.XtraPrinting.PageInfo.DateTime;
            this.xrPageInfoTimePrinted.SizeF = new System.Drawing.SizeF(179.1666F, 23F);
            this.xrPageInfoTimePrinted.StylePriority.UseFont = false;
            this.xrPageInfoTimePrinted.TextFormatString = "Printed :{0}";
            // 
            // xrPageInfoUserName
            // 
            this.xrPageInfoUserName.Font = new DevExpress.Drawing.DXFont("Tahoma", 9.75F, DevExpress.Drawing.DXFontStyle.Regular, DevExpress.Drawing.DXGraphicsUnit.Point, new DevExpress.Drawing.DXFontAdditionalProperty[] {
            new DevExpress.Drawing.DXFontAdditionalProperty("GdiCharSet", ((byte)(0)))});
            this.xrPageInfoUserName.LocationFloat = new DevExpress.Utils.PointFloat(207.2917F, 1.999919F);
            this.xrPageInfoUserName.Name = "xrPageInfoUserName";
            this.xrPageInfoUserName.Padding = new DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100F);
            this.xrPageInfoUserName.PageInfo = DevExpress.XtraPrinting.PageInfo.UserName;
            this.xrPageInfoUserName.SizeF = new System.Drawing.SizeF(210.4167F, 23F);
            this.xrPageInfoUserName.StylePriority.UseFont = false;
            this.xrPageInfoUserName.TextFormatString = "Username : {0}";
            this.xrPageInfoUserName.BeforePrint += new DevExpress.XtraReports.UI.BeforePrintEventHandler(this.xrPageInfoUserName_BeforePrint);
            // 
            // PageHeader
            // 
            this.PageHeader.Controls.AddRange(new DevExpress.XtraReports.UI.XRControl[] {
            this.xrLabelCompanyName,
            this.xrLabelBranchName,
            this.xrLabelReportSubHeader,
            this.xrLabelReportTitle,
            this.xrLabelAddress,
            this.xrPictureBoxLogo});
            this.PageHeader.HeightF = 117.1667F;
            this.PageHeader.Name = "PageHeader";
            this.PageHeader.SubBands.AddRange(new DevExpress.XtraReports.UI.SubBand[] {
            this.subBand1});
            // 
            // xrLabelCompanyName
            // 
            this.xrLabelCompanyName.AutoWidth = true;
            this.xrLabelCompanyName.Font = new DevExpress.Drawing.DXFont("Tahoma", 12F, DevExpress.Drawing.DXFontStyle.Bold, DevExpress.Drawing.DXGraphicsUnit.Point, new DevExpress.Drawing.DXFontAdditionalProperty[] {
            new DevExpress.Drawing.DXFontAdditionalProperty("GdiCharSet", ((byte)(0)))});
            this.xrLabelCompanyName.LocationFloat = new DevExpress.Utils.PointFloat(0F, 0F);
            this.xrLabelCompanyName.Name = "xrLabelCompanyName";
            this.xrLabelCompanyName.Padding = new DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100F);
            this.xrLabelCompanyName.SizeF = new System.Drawing.SizeF(800F, 23F);
            this.xrLabelCompanyName.StylePriority.UseFont = false;
            this.xrLabelCompanyName.StylePriority.UseTextAlignment = false;
            this.xrLabelCompanyName.Text = "Company Header";
            this.xrLabelCompanyName.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleCenter;
            // 
            // xrLabelBranchName
            // 
            this.xrLabelBranchName.AutoWidth = true;
            this.xrLabelBranchName.Font = new DevExpress.Drawing.DXFont("Tahoma", 9.75F, DevExpress.Drawing.DXFontStyle.Bold, DevExpress.Drawing.DXGraphicsUnit.Point, new DevExpress.Drawing.DXFontAdditionalProperty[] {
            new DevExpress.Drawing.DXFontAdditionalProperty("GdiCharSet", ((byte)(0)))});
            this.xrLabelBranchName.LocationFloat = new DevExpress.Utils.PointFloat(0F, 22.99999F);
            this.xrLabelBranchName.Name = "xrLabelBranchName";
            this.xrLabelBranchName.Padding = new DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100F);
            this.xrLabelBranchName.SizeF = new System.Drawing.SizeF(800F, 25.1667F);
            this.xrLabelBranchName.StylePriority.UseFont = false;
            this.xrLabelBranchName.StylePriority.UseTextAlignment = false;
            this.xrLabelBranchName.Text = "BranchName";
            this.xrLabelBranchName.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleCenter;
            // 
            // xrLabelReportSubHeader
            // 
            this.xrLabelReportSubHeader.AutoWidth = true;
            this.xrLabelReportSubHeader.Font = new DevExpress.Drawing.DXFont("Tahoma", 9.75F, DevExpress.Drawing.DXFontStyle.Regular, DevExpress.Drawing.DXGraphicsUnit.Point, new DevExpress.Drawing.DXFontAdditionalProperty[] {
            new DevExpress.Drawing.DXFontAdditionalProperty("GdiCharSet", ((byte)(0)))});
            this.xrLabelReportSubHeader.LocationFloat = new DevExpress.Utils.PointFloat(0F, 94.16669F);
            this.xrLabelReportSubHeader.Name = "xrLabelReportSubHeader";
            this.xrLabelReportSubHeader.Padding = new DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100F);
            this.xrLabelReportSubHeader.SizeF = new System.Drawing.SizeF(800F, 23F);
            this.xrLabelReportSubHeader.StylePriority.UseFont = false;
            this.xrLabelReportSubHeader.StylePriority.UseTextAlignment = false;
            this.xrLabelReportSubHeader.Text = "Sub Header";
            this.xrLabelReportSubHeader.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleCenter;
            // 
            // xrLabelReportTitle
            // 
            this.xrLabelReportTitle.AutoWidth = true;
            this.xrLabelReportTitle.CanShrink = true;
            this.xrLabelReportTitle.Font = new DevExpress.Drawing.DXFont("Tahoma", 12F, DevExpress.Drawing.DXFontStyle.Bold, DevExpress.Drawing.DXGraphicsUnit.Point, new DevExpress.Drawing.DXFontAdditionalProperty[] {
            new DevExpress.Drawing.DXFontAdditionalProperty("GdiCharSet", ((byte)(0)))});
            this.xrLabelReportTitle.LocationFloat = new DevExpress.Utils.PointFloat(0F, 71.1667F);
            this.xrLabelReportTitle.Name = "xrLabelReportTitle";
            this.xrLabelReportTitle.Padding = new DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100F);
            this.xrLabelReportTitle.SizeF = new System.Drawing.SizeF(800F, 23F);
            this.xrLabelReportTitle.StylePriority.UseFont = false;
            this.xrLabelReportTitle.StylePriority.UseTextAlignment = false;
            this.xrLabelReportTitle.Text = "Report Title";
            this.xrLabelReportTitle.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleCenter;
            // 
            // xrLabelAddress
            // 
            this.xrLabelAddress.AutoWidth = true;
            this.xrLabelAddress.Font = new DevExpress.Drawing.DXFont("Tahoma", 8.25F, DevExpress.Drawing.DXFontStyle.Regular, DevExpress.Drawing.DXGraphicsUnit.Point, new DevExpress.Drawing.DXFontAdditionalProperty[] {
            new DevExpress.Drawing.DXFontAdditionalProperty("GdiCharSet", ((byte)(0)))});
            this.xrLabelAddress.LocationFloat = new DevExpress.Utils.PointFloat(0F, 48.16669F);
            this.xrLabelAddress.Name = "xrLabelAddress";
            this.xrLabelAddress.Padding = new DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100F);
            this.xrLabelAddress.SizeF = new System.Drawing.SizeF(800F, 23F);
            this.xrLabelAddress.StylePriority.UseFont = false;
            this.xrLabelAddress.StylePriority.UseTextAlignment = false;
            this.xrLabelAddress.Text = "Address Header";
            this.xrLabelAddress.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleCenter;
            // 
            // xrPictureBoxLogo
            // 
            this.xrPictureBoxLogo.ImageAlignment = DevExpress.XtraPrinting.ImageAlignment.MiddleCenter;
            this.xrPictureBoxLogo.LocationFloat = new DevExpress.Utils.PointFloat(113.5416F, 10.00001F);
            this.xrPictureBoxLogo.Name = "xrPictureBoxLogo";
            this.xrPictureBoxLogo.SizeF = new System.Drawing.SizeF(100F, 100F);
            this.xrPictureBoxLogo.Sizing = DevExpress.XtraPrinting.ImageSizeMode.StretchImage;
            this.xrPictureBoxLogo.Visible = false;
            this.xrPictureBoxLogo.BeforePrint += new DevExpress.XtraReports.UI.BeforePrintEventHandler(this.xrPictureBoxLogo_BeforePrint);
            // 
            // subBand1
            // 
            this.subBand1.HeightF = 49.49996F;
            this.subBand1.Name = "subBand1";
            // 
            // ReportHeader
            // 
            this.ReportHeader.HeightF = 0F;
            this.ReportHeader.Name = "ReportHeader";
            // 
            // ReportFooter
            // 
            this.ReportFooter.Expanded = false;
            this.ReportFooter.HeightF = 25F;
            this.ReportFooter.Name = "ReportFooter";
            // 
            // PageFooter
            // 
            this.PageFooter.HeightF = 23.95831F;
            this.PageFooter.Name = "PageFooter";
            // 
            // XtraReport1
            // 
            this.Bands.AddRange(new DevExpress.XtraReports.UI.Band[] {
            this.Detail,
            this.TopMargin,
            this.BottomMargin,
            this.PageHeader,
            this.ReportHeader,
            this.ReportFooter,
            this.PageFooter});
            this.HorizontalContentSplitting = DevExpress.XtraPrinting.HorizontalContentSplitting.Smart;
            this.Margins = new DevExpress.Drawing.DXMargins(25F, 25F, 20.83333F, 25F);
            this.Version = "24.2";
            this.VerticalContentSplitting = DevExpress.XtraPrinting.VerticalContentSplitting.Smart;
            this.BeforePrint += new DevExpress.XtraReports.UI.BeforePrintEventHandler(this.XtraReport1_BeforePrint);
            ((System.ComponentModel.ISupportInitialize)(this)).EndInit();

        }

        #endregion

        private DevExpress.XtraReports.UI.DetailBand Detail;
        private DevExpress.XtraReports.UI.TopMarginBand TopMargin;
        private DevExpress.XtraReports.UI.BottomMarginBand BottomMargin;
        private DevExpress.XtraReports.UI.PageHeaderBand PageHeader;
        private DevExpress.XtraReports.UI.ReportHeaderBand ReportHeader;
        private DevExpress.XtraReports.UI.ReportFooterBand ReportFooter;
        private DevExpress.XtraReports.UI.XRLabel xrLabelAddress;
        private DevExpress.XtraReports.UI.XRLabel xrLabelCompanyName;
        private DevExpress.XtraReports.UI.XRLabel xrLabelReportSubHeader;
        private DevExpress.XtraReports.UI.XRLabel xrLabelReportTitle;
        private DevExpress.XtraReports.UI.PageFooterBand PageFooter;
        private DevExpress.XtraReports.UI.XRPageInfo xrPageInfoTimePrinted;
        private DevExpress.XtraReports.UI.XRPageInfo xrPageInfoPageNumber;
        private DevExpress.XtraReports.UI.XRPageInfo xrPageInfoUserName;
        private DevExpress.XtraReports.UI.XRLabel xrLabelBranchName;
        private DevExpress.XtraReports.UI.XRPictureBox xrPictureBoxLogo;
        private DevExpress.XtraReports.UI.SubBand subBand1;
    }
}
