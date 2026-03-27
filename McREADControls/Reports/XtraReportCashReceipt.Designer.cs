namespace Enterprise.Controls.Reports
{
    partial class XtraReportCashReceipt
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
            DevExpress.XtraReports.UI.XRSummary xrSummary1 = new DevExpress.XtraReports.UI.XRSummary();
            this.Area3 = new DevExpress.XtraReports.UI.DetailBand();
            this.DetailSection1 = new DevExpress.XtraReports.UI.SubBand();
            this.Remarks1 = new DevExpress.XtraReports.UI.XRLabel();
            this.Amount1 = new DevExpress.XtraReports.UI.XRLabel();
            this.DetailSection2 = new DevExpress.XtraReports.UI.SubBand();
            this.TextDName = new DevExpress.XtraReports.UI.XRLabel();
            this.TextDDebit = new DevExpress.XtraReports.UI.XRLabel();
            this.TextDCredit = new DevExpress.XtraReports.UI.XRLabel();
            this.TextDCode = new DevExpress.XtraReports.UI.XRLabel();
            this.DetailSectionNothingFollows = new DevExpress.XtraReports.UI.SubBand();
            this.Text27 = new DevExpress.XtraReports.UI.XRLabel();
            this.Area1 = new DevExpress.XtraReports.UI.ReportHeaderBand();
            this.Area2 = new DevExpress.XtraReports.UI.PageHeaderBand();
            this.SectionHeader = new DevExpress.XtraReports.UI.SubBand();
            this.Text1 = new DevExpress.XtraReports.UI.XRLabel();
            this.Text9 = new DevExpress.XtraReports.UI.XRLabel();
            this.Text3 = new DevExpress.XtraReports.UI.XRLabel();
            this.Text20 = new DevExpress.XtraReports.UI.XRLabel();
            this.Text22 = new DevExpress.XtraReports.UI.XRLabel();
            this.PageHeaderSection1 = new DevExpress.XtraReports.UI.SubBand();
            this.Text11 = new DevExpress.XtraReports.UI.XRLabel();
            this.Text13 = new DevExpress.XtraReports.UI.XRLabel();
            this.Text14 = new DevExpress.XtraReports.UI.XRLabel();
            this.Area4 = new DevExpress.XtraReports.UI.ReportFooterBand();
            this.ReportFooterSection2 = new DevExpress.XtraReports.UI.SubBand();
            this.Text26 = new DevExpress.XtraReports.UI.XRLabel();
            this.SumofAmount1 = new DevExpress.XtraReports.UI.XRLabel();
            this.SectionTotal = new DevExpress.XtraReports.UI.SubBand();
            this.Text18 = new DevExpress.XtraReports.UI.XRLabel();
            this.ReportFooterSectionCheck = new DevExpress.XtraReports.UI.SubBand();
            this.Text19 = new DevExpress.XtraReports.UI.XRLabel();
            this.Text16 = new DevExpress.XtraReports.UI.XRLabel();
            this.ReportFooterSectionSignature = new DevExpress.XtraReports.UI.SubBand();
            this.Text6 = new DevExpress.XtraReports.UI.XRLabel();
            this.Text5 = new DevExpress.XtraReports.UI.XRLabel();
            this.TextRcvBy = new DevExpress.XtraReports.UI.XRLabel();
            this.Text2 = new DevExpress.XtraReports.UI.XRLabel();
            this.Text15 = new DevExpress.XtraReports.UI.XRLabel();
            this.Line1 = new DevExpress.XtraReports.UI.XRLine();
            this.Line4 = new DevExpress.XtraReports.UI.XRLine();
            this.Line2 = new DevExpress.XtraReports.UI.XRLine();
            this.Text8 = new DevExpress.XtraReports.UI.XRLabel();
            this.Text17 = new DevExpress.XtraReports.UI.XRLabel();
            this.PrepareBySign = new DevExpress.XtraReports.UI.XRPictureBox();
            this.Text24 = new DevExpress.XtraReports.UI.XRLabel();
            this.Reference1 = new DevExpress.XtraReports.UI.XRLabel();
            this.Area5 = new DevExpress.XtraReports.UI.PageFooterBand();
            this.Line6 = new DevExpress.XtraReports.UI.XRLine();
            this.Line7 = new DevExpress.XtraReports.UI.XRCrossBandLine();
            this.Line5 = new DevExpress.XtraReports.UI.XRCrossBandLine();
            this.Box1 = new DevExpress.XtraReports.UI.XRCrossBandBox();
            this.Box2 = new DevExpress.XtraReports.UI.XRCrossBandBox();
            this.InWORDS = new DevExpress.XtraReports.UI.CalculatedField();
            this.subSidiaryName = new DevExpress.XtraReports.UI.CalculatedField();
            this.MiddleInitial = new DevExpress.XtraReports.UI.CalculatedField();
            this.topMarginBand1 = new DevExpress.XtraReports.UI.TopMarginBand();
            this.bottomMarginBand1 = new DevExpress.XtraReports.UI.BottomMarginBand();
            this.enterpriseDataset1 = new Enterprise.Controls.EnterpriseDataset();
            this.packageTableAdapter = new Enterprise.Controls.EnterpriseDatasetTableAdapters.PackageTableAdapter();
            ((System.ComponentModel.ISupportInitialize)(this.enterpriseDataset1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this)).BeginInit();
            // 
            // Area3
            // 
            this.Area3.HeightF = 0F;
            this.Area3.Name = "Area3";
            this.Area3.Padding = new DevExpress.XtraPrinting.PaddingInfo(0, 0, 0, 0, 100F);
            this.Area3.SubBands.AddRange(new DevExpress.XtraReports.UI.SubBand[] {
            this.DetailSection1,
            this.DetailSection2,
            this.DetailSectionNothingFollows});
            this.Area3.TextAlignment = DevExpress.XtraPrinting.TextAlignment.TopLeft;
            // 
            // DetailSection1
            // 
            this.DetailSection1.Controls.AddRange(new DevExpress.XtraReports.UI.XRControl[] {
            this.Remarks1,
            this.Amount1});
            this.DetailSection1.HeightF = 21.38889F;
            this.DetailSection1.KeepTogether = true;
            this.DetailSection1.Name = "DetailSection1";
            this.DetailSection1.Padding = new DevExpress.XtraPrinting.PaddingInfo(0, 0, 0, 0, 100F);
            this.DetailSection1.TextAlignment = DevExpress.XtraPrinting.TextAlignment.TopLeft;
            this.DetailSection1.Visible = false;
            // 
            // Remarks1
            // 
            this.Remarks1.BackColor = System.Drawing.Color.Transparent;
            this.Remarks1.BorderColor = System.Drawing.Color.Black;
            this.Remarks1.Borders = DevExpress.XtraPrinting.BorderSide.None;
            this.Remarks1.BorderWidth = 1F;
            this.Remarks1.CanGrow = false;
            this.Remarks1.ExpressionBindings.AddRange(new DevExpress.XtraReports.UI.ExpressionBinding[] {
            new DevExpress.XtraReports.UI.ExpressionBinding("BeforePrint", "Text", "[Remarks]")});
            this.Remarks1.Font = new DevExpress.Drawing.DXFont("Arial", 12F);
            this.Remarks1.ForeColor = System.Drawing.Color.Black;
            this.Remarks1.LocationFloat = new DevExpress.Utils.PointFloat(69.79166F, 0F);
            this.Remarks1.Name = "Remarks1";
            this.Remarks1.Padding = new DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100F);
            this.Remarks1.SizeF = new System.Drawing.SizeF(526.0417F, 21.38889F);
            this.Remarks1.TextAlignment = DevExpress.XtraPrinting.TextAlignment.TopLeft;
            // 
            // Amount1
            // 
            this.Amount1.BackColor = System.Drawing.Color.Transparent;
            this.Amount1.BorderColor = System.Drawing.Color.Black;
            this.Amount1.Borders = DevExpress.XtraPrinting.BorderSide.None;
            this.Amount1.BorderWidth = 1F;
            this.Amount1.CanGrow = false;
            this.Amount1.ExpressionBindings.AddRange(new DevExpress.XtraReports.UI.ExpressionBinding[] {
            new DevExpress.XtraReports.UI.ExpressionBinding("BeforePrint", "Text", "[Amount]")});
            this.Amount1.Font = new DevExpress.Drawing.DXFont("Arial", 12F);
            this.Amount1.ForeColor = System.Drawing.Color.Black;
            this.Amount1.LocationFloat = new DevExpress.Utils.PointFloat(617.7083F, 0F);
            this.Amount1.Name = "Amount1";
            this.Amount1.Padding = new DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100F);
            this.Amount1.SizeF = new System.Drawing.SizeF(161.4584F, 21.38889F);
            this.Amount1.TextAlignment = DevExpress.XtraPrinting.TextAlignment.TopLeft;
            // 
            // DetailSection2
            // 
            this.DetailSection2.Controls.AddRange(new DevExpress.XtraReports.UI.XRControl[] {
            this.TextDName,
            this.TextDDebit,
            this.TextDCredit,
            this.TextDCode});
            this.DetailSection2.HeightF = 21F;
            this.DetailSection2.KeepTogether = true;
            this.DetailSection2.Name = "DetailSection2";
            this.DetailSection2.Padding = new DevExpress.XtraPrinting.PaddingInfo(0, 0, 0, 0, 100F);
            this.DetailSection2.TextAlignment = DevExpress.XtraPrinting.TextAlignment.TopLeft;
            this.DetailSection2.Visible = false;
            // 
            // TextDName
            // 
            this.TextDName.BackColor = System.Drawing.Color.Transparent;
            this.TextDName.BorderColor = System.Drawing.Color.Black;
            this.TextDName.Borders = DevExpress.XtraPrinting.BorderSide.None;
            this.TextDName.BorderWidth = 1F;
            this.TextDName.CanGrow = false;
            this.TextDName.Font = new DevExpress.Drawing.DXFont("Tahoma", 12F);
            this.TextDName.ForeColor = System.Drawing.Color.Black;
            this.TextDName.LocationFloat = new DevExpress.Utils.PointFloat(12.5F, 0F);
            this.TextDName.Name = "TextDName";
            this.TextDName.Padding = new DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100F);
            this.TextDName.SizeF = new System.Drawing.SizeF(585F, 20.83333F);
            this.TextDName.Text = " {@subSidiaryName}";
            this.TextDName.TextAlignment = DevExpress.XtraPrinting.TextAlignment.TopLeft;
            // 
            // TextDDebit
            // 
            this.TextDDebit.BackColor = System.Drawing.Color.Transparent;
            this.TextDDebit.BorderColor = System.Drawing.Color.Black;
            this.TextDDebit.Borders = DevExpress.XtraPrinting.BorderSide.None;
            this.TextDDebit.BorderWidth = 1F;
            this.TextDDebit.CanGrow = false;
            this.TextDDebit.Font = new DevExpress.Drawing.DXFont("Arial Narrow", 12F);
            this.TextDDebit.ForeColor = System.Drawing.Color.Black;
            this.TextDDebit.LocationFloat = new DevExpress.Utils.PointFloat(601.25F, 0F);
            this.TextDDebit.Name = "TextDDebit";
            this.TextDDebit.Padding = new DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100F);
            this.TextDDebit.SizeF = new System.Drawing.SizeF(83.75F, 20.83333F);
            this.TextDDebit.TextAlignment = DevExpress.XtraPrinting.TextAlignment.TopRight;
            // 
            // TextDCredit
            // 
            this.TextDCredit.BackColor = System.Drawing.Color.Transparent;
            this.TextDCredit.BorderColor = System.Drawing.Color.Black;
            this.TextDCredit.Borders = DevExpress.XtraPrinting.BorderSide.None;
            this.TextDCredit.BorderWidth = 1F;
            this.TextDCredit.CanGrow = false;
            this.TextDCredit.Font = new DevExpress.Drawing.DXFont("Arial Narrow", 12F);
            this.TextDCredit.ForeColor = System.Drawing.Color.Black;
            this.TextDCredit.LocationFloat = new DevExpress.Utils.PointFloat(683.3333F, 0F);
            this.TextDCredit.Name = "TextDCredit";
            this.TextDCredit.Padding = new DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100F);
            this.TextDCredit.SizeF = new System.Drawing.SizeF(99.16666F, 20.83333F);
            this.TextDCredit.TextAlignment = DevExpress.XtraPrinting.TextAlignment.TopRight;
            // 
            // TextDCode
            // 
            this.TextDCode.BackColor = System.Drawing.Color.Transparent;
            this.TextDCode.BorderColor = System.Drawing.Color.Black;
            this.TextDCode.Borders = DevExpress.XtraPrinting.BorderSide.None;
            this.TextDCode.BorderWidth = 1F;
            this.TextDCode.CanGrow = false;
            this.TextDCode.Font = new DevExpress.Drawing.DXFont("Tahoma", 12F);
            this.TextDCode.ForeColor = System.Drawing.Color.Black;
            this.TextDCode.LocationFloat = new DevExpress.Utils.PointFloat(7.5F, 0.2777778F);
            this.TextDCode.Name = "TextDCode";
            this.TextDCode.Padding = new DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100F);
            this.TextDCode.SizeF = new System.Drawing.SizeF(62.5F, 20.83333F);
            this.TextDCode.TextAlignment = DevExpress.XtraPrinting.TextAlignment.TopCenter;
            this.TextDCode.Visible = false;
            // 
            // DetailSectionNothingFollows
            // 
            this.DetailSectionNothingFollows.Controls.AddRange(new DevExpress.XtraReports.UI.XRControl[] {
            this.Text27});
            this.DetailSectionNothingFollows.HeightF = 20F;
            this.DetailSectionNothingFollows.KeepTogether = true;
            this.DetailSectionNothingFollows.Name = "DetailSectionNothingFollows";
            this.DetailSectionNothingFollows.Padding = new DevExpress.XtraPrinting.PaddingInfo(0, 0, 0, 0, 100F);
            this.DetailSectionNothingFollows.TextAlignment = DevExpress.XtraPrinting.TextAlignment.TopLeft;
            this.DetailSectionNothingFollows.Visible = false;
            // 
            // Text27
            // 
            this.Text27.BackColor = System.Drawing.Color.Transparent;
            this.Text27.BorderColor = System.Drawing.Color.Black;
            this.Text27.Borders = DevExpress.XtraPrinting.BorderSide.Top;
            this.Text27.BorderWidth = 1F;
            this.Text27.CanGrow = false;
            this.Text27.Font = new DevExpress.Drawing.DXFont("Arial", 10F);
            this.Text27.ForeColor = System.Drawing.Color.Black;
            this.Text27.LocationFloat = new DevExpress.Utils.PointFloat(27.08333F, 2.777778F);
            this.Text27.Name = "Text27";
            this.Text27.Padding = new DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100F);
            this.Text27.SizeF = new System.Drawing.SizeF(583.3333F, 18.05556F);
            this.Text27.Text = "* * * N O T H I N G  F O L L O W S * * *";
            this.Text27.TextAlignment = DevExpress.XtraPrinting.TextAlignment.TopCenter;
            // 
            // Area1
            // 
            this.Area1.HeightF = 0F;
            this.Area1.KeepTogether = true;
            this.Area1.Name = "Area1";
            this.Area1.Padding = new DevExpress.XtraPrinting.PaddingInfo(0, 0, 0, 0, 100F);
            this.Area1.TextAlignment = DevExpress.XtraPrinting.TextAlignment.TopLeft;
            this.Area1.Visible = false;
            // 
            // Area2
            // 
            this.Area2.HeightF = 0F;
            this.Area2.Name = "Area2";
            this.Area2.Padding = new DevExpress.XtraPrinting.PaddingInfo(0, 0, 0, 0, 100F);
            this.Area2.SubBands.AddRange(new DevExpress.XtraReports.UI.SubBand[] {
            this.SectionHeader,
            this.PageHeaderSection1});
            this.Area2.TextAlignment = DevExpress.XtraPrinting.TextAlignment.TopLeft;
            // 
            // SectionHeader
            // 
            this.SectionHeader.Controls.AddRange(new DevExpress.XtraReports.UI.XRControl[] {
            this.Text1,
            this.Text9,
            this.Text3,
            this.Text20,
            this.Text22});
            this.SectionHeader.HeightF = 107F;
            this.SectionHeader.KeepTogether = true;
            this.SectionHeader.Name = "SectionHeader";
            this.SectionHeader.Padding = new DevExpress.XtraPrinting.PaddingInfo(0, 0, 0, 0, 100F);
            this.SectionHeader.TextAlignment = DevExpress.XtraPrinting.TextAlignment.TopLeft;
            // 
            // Text1
            // 
            this.Text1.BackColor = System.Drawing.Color.Transparent;
            this.Text1.BorderColor = System.Drawing.Color.Black;
            this.Text1.Borders = ((DevExpress.XtraPrinting.BorderSide)(((DevExpress.XtraPrinting.BorderSide.Left | DevExpress.XtraPrinting.BorderSide.Top) 
            | DevExpress.XtraPrinting.BorderSide.Right)));
            this.Text1.BorderWidth = 1F;
            this.Text1.Font = new DevExpress.Drawing.DXFont("Tahoma", 12F);
            this.Text1.ForeColor = System.Drawing.Color.Black;
            this.Text1.LocationFloat = new DevExpress.Utils.PointFloat(2.777778F, 85F);
            this.Text1.Name = "Text1";
            this.Text1.Padding = new DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100F);
            this.Text1.SizeF = new System.Drawing.SizeF(497.2222F, 20.13889F);
            this.Text1.Text = " Name : {VoucherHeaderView.Name}, Phase {SubscribersView.Phase}, Block {Subscribe" +
    "rsView.Block}, Lot {SubscribersView.Lot}";
            this.Text1.TextAlignment = DevExpress.XtraPrinting.TextAlignment.TopLeft;
            // 
            // Text9
            // 
            this.Text9.BackColor = System.Drawing.Color.Transparent;
            this.Text9.BorderColor = System.Drawing.Color.Black;
            this.Text9.Borders = ((DevExpress.XtraPrinting.BorderSide)(((DevExpress.XtraPrinting.BorderSide.Left | DevExpress.XtraPrinting.BorderSide.Top) 
            | DevExpress.XtraPrinting.BorderSide.Right)));
            this.Text9.BorderWidth = 1F;
            this.Text9.CanGrow = false;
            this.Text9.Font = new DevExpress.Drawing.DXFont("Tahoma", 12F);
            this.Text9.ForeColor = System.Drawing.Color.Black;
            this.Text9.LocationFloat = new DevExpress.Utils.PointFloat(505F, 85F);
            this.Text9.Name = "Text9";
            this.Text9.Padding = new DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100F);
            this.Text9.SizeF = new System.Drawing.SizeF(280F, 20.13889F);
            this.Text9.Text = " Transaction Date : {VoucherHeaderView.TransactionDate}";
            this.Text9.TextAlignment = DevExpress.XtraPrinting.TextAlignment.TopRight;
            // 
            // Text3
            // 
            this.Text3.BackColor = System.Drawing.Color.Transparent;
            this.Text3.BorderColor = System.Drawing.Color.Black;
            this.Text3.Borders = DevExpress.XtraPrinting.BorderSide.None;
            this.Text3.BorderWidth = 1F;
            this.Text3.CanGrow = false;
            this.Text3.Font = new DevExpress.Drawing.DXFont("Tahoma", 12F, DevExpress.Drawing.DXFontStyle.Bold);
            this.Text3.ForeColor = System.Drawing.Color.Black;
            this.Text3.LocationFloat = new DevExpress.Utils.PointFloat(82.5F, 2.5F);
            this.Text3.Name = "Text3";
            this.Text3.Padding = new DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100F);
            this.Text3.SizeF = new System.Drawing.SizeF(592.5F, 20F);
            this.Text3.Text = "{VoucherHeaderView.CompanyName}";
            this.Text3.TextAlignment = DevExpress.XtraPrinting.TextAlignment.TopCenter;
            // 
            // Text20
            // 
            this.Text20.BackColor = System.Drawing.Color.Transparent;
            this.Text20.BorderColor = System.Drawing.Color.Black;
            this.Text20.Borders = DevExpress.XtraPrinting.BorderSide.None;
            this.Text20.BorderWidth = 1F;
            this.Text20.CanGrow = false;
            this.Text20.Font = new DevExpress.Drawing.DXFont("Arial Narrow", 10F);
            this.Text20.ForeColor = System.Drawing.Color.Black;
            this.Text20.LocationFloat = new DevExpress.Utils.PointFloat(82.5F, 27.5F);
            this.Text20.Name = "Text20";
            this.Text20.Padding = new DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100F);
            this.Text20.SizeF = new System.Drawing.SizeF(592.5F, 17.5F);
            this.Text20.Text = "{VoucherHeaderView.CompanyAddress}";
            this.Text20.TextAlignment = DevExpress.XtraPrinting.TextAlignment.TopCenter;
            // 
            // Text22
            // 
            this.Text22.BackColor = System.Drawing.Color.Transparent;
            this.Text22.BorderColor = System.Drawing.Color.Black;
            this.Text22.Borders = DevExpress.XtraPrinting.BorderSide.None;
            this.Text22.BorderWidth = 1F;
            this.Text22.Font = new DevExpress.Drawing.DXFont("Microsoft Sans Serif", 18F, DevExpress.Drawing.DXFontStyle.Underline);
            this.Text22.ForeColor = System.Drawing.Color.Black;
            this.Text22.LocationFloat = new DevExpress.Utils.PointFloat(85F, 50F);
            this.Text22.Name = "Text22";
            this.Text22.Padding = new DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100F);
            this.Text22.SizeF = new System.Drawing.SizeF(590F, 29.30556F);
            this.Text22.Text = "{VoucherHeaderView.DocumentTitle}";
            this.Text22.TextAlignment = DevExpress.XtraPrinting.TextAlignment.TopCenter;
            // 
            // PageHeaderSection1
            // 
            this.PageHeaderSection1.Controls.AddRange(new DevExpress.XtraReports.UI.XRControl[] {
            this.Text11,
            this.Text13,
            this.Text14});
            this.PageHeaderSection1.HeightF = 25F;
            this.PageHeaderSection1.KeepTogether = true;
            this.PageHeaderSection1.Name = "PageHeaderSection1";
            this.PageHeaderSection1.Padding = new DevExpress.XtraPrinting.PaddingInfo(0, 0, 0, 0, 100F);
            this.PageHeaderSection1.TextAlignment = DevExpress.XtraPrinting.TextAlignment.TopLeft;
            // 
            // Text11
            // 
            this.Text11.BackColor = System.Drawing.Color.Transparent;
            this.Text11.BorderColor = System.Drawing.Color.Black;
            this.Text11.Borders = ((DevExpress.XtraPrinting.BorderSide)((((DevExpress.XtraPrinting.BorderSide.Left | DevExpress.XtraPrinting.BorderSide.Top) 
            | DevExpress.XtraPrinting.BorderSide.Right) 
            | DevExpress.XtraPrinting.BorderSide.Bottom)));
            this.Text11.BorderWidth = 1F;
            this.Text11.CanGrow = false;
            this.Text11.Font = new DevExpress.Drawing.DXFont("Arial", 10F);
            this.Text11.ForeColor = System.Drawing.Color.Black;
            this.Text11.LocationFloat = new DevExpress.Utils.PointFloat(4.861111F, 2.777778F);
            this.Text11.Name = "Text11";
            this.Text11.Padding = new DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100F);
            this.Text11.SizeF = new System.Drawing.SizeF(62.5F, 20.27778F);
            this.Text11.Text = "Account#";
            this.Text11.TextAlignment = DevExpress.XtraPrinting.TextAlignment.TopCenter;
            this.Text11.Visible = false;
            // 
            // Text13
            // 
            this.Text13.BackColor = System.Drawing.Color.Transparent;
            this.Text13.BorderColor = System.Drawing.Color.Black;
            this.Text13.Borders = ((DevExpress.XtraPrinting.BorderSide)((((DevExpress.XtraPrinting.BorderSide.Left | DevExpress.XtraPrinting.BorderSide.Top) 
            | DevExpress.XtraPrinting.BorderSide.Right) 
            | DevExpress.XtraPrinting.BorderSide.Bottom)));
            this.Text13.BorderWidth = 1F;
            this.Text13.CanGrow = false;
            this.Text13.Font = new DevExpress.Drawing.DXFont("Century Gothic", 12F);
            this.Text13.ForeColor = System.Drawing.Color.Black;
            this.Text13.LocationFloat = new DevExpress.Utils.PointFloat(660.0695F, 2.777778F);
            this.Text13.Name = "Text13";
            this.Text13.Padding = new DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100F);
            this.Text13.SizeF = new System.Drawing.SizeF(124.9306F, 20.27778F);
            this.Text13.Text = "Amount";
            this.Text13.TextAlignment = DevExpress.XtraPrinting.TextAlignment.TopCenter;
            // 
            // Text14
            // 
            this.Text14.BackColor = System.Drawing.Color.Transparent;
            this.Text14.BorderColor = System.Drawing.Color.Black;
            this.Text14.Borders = ((DevExpress.XtraPrinting.BorderSide)((((DevExpress.XtraPrinting.BorderSide.Left | DevExpress.XtraPrinting.BorderSide.Top) 
            | DevExpress.XtraPrinting.BorderSide.Right) 
            | DevExpress.XtraPrinting.BorderSide.Bottom)));
            this.Text14.BorderWidth = 1F;
            this.Text14.CanGrow = false;
            this.Text14.Font = new DevExpress.Drawing.DXFont("Tahoma", 12F);
            this.Text14.ForeColor = System.Drawing.Color.Black;
            this.Text14.LocationFloat = new DevExpress.Utils.PointFloat(2.777778F, 2.777778F);
            this.Text14.Name = "Text14";
            this.Text14.Padding = new DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100F);
            this.Text14.SizeF = new System.Drawing.SizeF(652.7778F, 20.27778F);
            this.Text14.Text = "Description";
            this.Text14.TextAlignment = DevExpress.XtraPrinting.TextAlignment.TopCenter;
            // 
            // Area4
            // 
            this.Area4.HeightF = 0F;
            this.Area4.Name = "Area4";
            this.Area4.Padding = new DevExpress.XtraPrinting.PaddingInfo(0, 0, 0, 0, 100F);
            this.Area4.SubBands.AddRange(new DevExpress.XtraReports.UI.SubBand[] {
            this.ReportFooterSection2,
            this.SectionTotal,
            this.ReportFooterSectionCheck,
            this.ReportFooterSectionSignature});
            this.Area4.TextAlignment = DevExpress.XtraPrinting.TextAlignment.TopLeft;
            // 
            // ReportFooterSection2
            // 
            this.ReportFooterSection2.Controls.AddRange(new DevExpress.XtraReports.UI.XRControl[] {
            this.Text26,
            this.SumofAmount1});
            this.ReportFooterSection2.HeightF = 20F;
            this.ReportFooterSection2.Name = "ReportFooterSection2";
            this.ReportFooterSection2.Padding = new DevExpress.XtraPrinting.PaddingInfo(0, 0, 0, 0, 100F);
            this.ReportFooterSection2.TextAlignment = DevExpress.XtraPrinting.TextAlignment.TopLeft;
            // 
            // Text26
            // 
            this.Text26.BackColor = System.Drawing.Color.Transparent;
            this.Text26.BorderColor = System.Drawing.Color.Black;
            this.Text26.Borders = DevExpress.XtraPrinting.BorderSide.None;
            this.Text26.BorderWidth = 1F;
            this.Text26.CanGrow = false;
            this.Text26.Font = new DevExpress.Drawing.DXFont("Tahoma", 12F, DevExpress.Drawing.DXFontStyle.Bold);
            this.Text26.ForeColor = System.Drawing.Color.Black;
            this.Text26.LocationFloat = new DevExpress.Utils.PointFloat(500F, 0F);
            this.Text26.Name = "Text26";
            this.Text26.Padding = new DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100F);
            this.Text26.SizeF = new System.Drawing.SizeF(129.7917F, 20.20833F);
            this.Text26.Text = "TOTAL :";
            this.Text26.TextAlignment = DevExpress.XtraPrinting.TextAlignment.TopRight;
            // 
            // SumofAmount1
            // 
            this.SumofAmount1.BackColor = System.Drawing.Color.Transparent;
            this.SumofAmount1.BorderColor = System.Drawing.Color.Black;
            this.SumofAmount1.Borders = DevExpress.XtraPrinting.BorderSide.None;
            this.SumofAmount1.BorderWidth = 1F;
            this.SumofAmount1.CanGrow = false;
            this.SumofAmount1.ExpressionBindings.AddRange(new DevExpress.XtraReports.UI.ExpressionBinding[] {
            new DevExpress.XtraReports.UI.ExpressionBinding("BeforePrint", "Text", "sumSum([Amount])")});
            this.SumofAmount1.Font = new DevExpress.Drawing.DXFont("Arial", 12F, DevExpress.Drawing.DXFontStyle.Bold);
            this.SumofAmount1.ForeColor = System.Drawing.Color.Black;
            this.SumofAmount1.LocationFloat = new DevExpress.Utils.PointFloat(643.75F, 0F);
            this.SumofAmount1.Name = "SumofAmount1";
            this.SumofAmount1.Padding = new DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100F);
            this.SumofAmount1.SizeF = new System.Drawing.SizeF(129.7917F, 20.20833F);
            xrSummary1.Running = DevExpress.XtraReports.UI.SummaryRunning.Report;
            this.SumofAmount1.Summary = xrSummary1;
            this.SumofAmount1.TextAlignment = DevExpress.XtraPrinting.TextAlignment.TopLeft;
            // 
            // SectionTotal
            // 
            this.SectionTotal.Controls.AddRange(new DevExpress.XtraReports.UI.XRControl[] {
            this.Text18});
            this.SectionTotal.HeightF = 25F;
            this.SectionTotal.Name = "SectionTotal";
            this.SectionTotal.Padding = new DevExpress.XtraPrinting.PaddingInfo(0, 0, 0, 0, 100F);
            this.SectionTotal.TextAlignment = DevExpress.XtraPrinting.TextAlignment.TopLeft;
            // 
            // Text18
            // 
            this.Text18.BackColor = System.Drawing.Color.Transparent;
            this.Text18.BorderColor = System.Drawing.Color.Black;
            this.Text18.Borders = DevExpress.XtraPrinting.BorderSide.None;
            this.Text18.BorderWidth = 1F;
            this.Text18.CanGrow = false;
            this.Text18.Font = new DevExpress.Drawing.DXFont("Tahoma", 10F);
            this.Text18.ForeColor = System.Drawing.Color.Black;
            this.Text18.LocationFloat = new DevExpress.Utils.PointFloat(3.125F, 0F);
            this.Text18.Name = "Text18";
            this.Text18.Padding = new DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100F);
            this.Text18.SizeF = new System.Drawing.SizeF(775F, 22.5F);
            this.Text18.Text = "Amount in Words : {@InWORDS}";
            this.Text18.TextAlignment = DevExpress.XtraPrinting.TextAlignment.TopRight;
            // 
            // ReportFooterSectionCheck
            // 
            this.ReportFooterSectionCheck.Controls.AddRange(new DevExpress.XtraReports.UI.XRControl[] {
            this.Text19,
            this.Text16});
            this.ReportFooterSectionCheck.HeightF = 58F;
            this.ReportFooterSectionCheck.KeepTogether = true;
            this.ReportFooterSectionCheck.Name = "ReportFooterSectionCheck";
            this.ReportFooterSectionCheck.Padding = new DevExpress.XtraPrinting.PaddingInfo(0, 0, 0, 0, 100F);
            this.ReportFooterSectionCheck.TextAlignment = DevExpress.XtraPrinting.TextAlignment.TopLeft;
            // 
            // Text19
            // 
            this.Text19.BackColor = System.Drawing.Color.Transparent;
            this.Text19.BorderColor = System.Drawing.Color.Black;
            this.Text19.Borders = DevExpress.XtraPrinting.BorderSide.None;
            this.Text19.BorderWidth = 1F;
            this.Text19.CanGrow = false;
            this.Text19.Font = new DevExpress.Drawing.DXFont("Tahoma", 10F);
            this.Text19.ForeColor = System.Drawing.Color.Black;
            this.Text19.LocationFloat = new DevExpress.Utils.PointFloat(5F, 12.5F);
            this.Text19.Name = "Text19";
            this.Text19.Padding = new DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100F);
            this.Text19.SizeF = new System.Drawing.SizeF(627.5F, 18.05556F);
            this.Text19.Text = "Check Amount : {VoucherHeaderView.CheckAmount}  Check Date :{VoucherHeaderView.Ch" +
    "eckDate}  , CN#: {VoucherHeaderView.CheckNumber}\n";
            this.Text19.TextAlignment = DevExpress.XtraPrinting.TextAlignment.TopLeft;
            // 
            // Text16
            // 
            this.Text16.BackColor = System.Drawing.Color.Transparent;
            this.Text16.BorderColor = System.Drawing.Color.Black;
            this.Text16.Borders = DevExpress.XtraPrinting.BorderSide.None;
            this.Text16.BorderWidth = 1F;
            this.Text16.CanGrow = false;
            this.Text16.Font = new DevExpress.Drawing.DXFont("Tahoma", 10F);
            this.Text16.ForeColor = System.Drawing.Color.Black;
            this.Text16.LocationFloat = new DevExpress.Utils.PointFloat(592.5F, 12.5F);
            this.Text16.Name = "Text16";
            this.Text16.Padding = new DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100F);
            this.Text16.SizeF = new System.Drawing.SizeF(187.5F, 18.05556F);
            this.Text16.Text = "Bank : {VoucherHeaderView.PayingBank}";
            this.Text16.TextAlignment = DevExpress.XtraPrinting.TextAlignment.TopRight;
            // 
            // ReportFooterSectionSignature
            // 
            this.ReportFooterSectionSignature.Controls.AddRange(new DevExpress.XtraReports.UI.XRControl[] {
            this.Text6,
            this.Text5,
            this.TextRcvBy,
            this.Text2,
            this.Text15,
            this.Line1,
            this.Line4,
            this.Line2,
            this.Text8,
            this.Text17,
            this.PrepareBySign,
            this.Text24,
            this.Reference1});
            this.ReportFooterSectionSignature.HeightF = 86F;
            this.ReportFooterSectionSignature.KeepTogether = true;
            this.ReportFooterSectionSignature.Name = "ReportFooterSectionSignature";
            this.ReportFooterSectionSignature.Padding = new DevExpress.XtraPrinting.PaddingInfo(0, 0, 0, 0, 100F);
            this.ReportFooterSectionSignature.TextAlignment = DevExpress.XtraPrinting.TextAlignment.TopLeft;
            // 
            // Text6
            // 
            this.Text6.BackColor = System.Drawing.Color.Transparent;
            this.Text6.BorderColor = System.Drawing.Color.Black;
            this.Text6.Borders = DevExpress.XtraPrinting.BorderSide.None;
            this.Text6.BorderWidth = 1F;
            this.Text6.CanGrow = false;
            this.Text6.Font = new DevExpress.Drawing.DXFont("Arial", 10F);
            this.Text6.ForeColor = System.Drawing.Color.Black;
            this.Text6.LocationFloat = new DevExpress.Utils.PointFloat(1.180556F, 0F);
            this.Text6.Name = "Text6";
            this.Text6.Padding = new DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100F);
            this.Text6.SizeF = new System.Drawing.SizeF(89.23611F, 17.22222F);
            this.Text6.Text = "Received by :";
            this.Text6.TextAlignment = DevExpress.XtraPrinting.TextAlignment.TopLeft;
            // 
            // Text5
            // 
            this.Text5.BackColor = System.Drawing.Color.Transparent;
            this.Text5.BorderColor = System.Drawing.Color.Black;
            this.Text5.Borders = DevExpress.XtraPrinting.BorderSide.None;
            this.Text5.BorderWidth = 1F;
            this.Text5.CanGrow = false;
            this.Text5.Font = new DevExpress.Drawing.DXFont("Arial", 10F);
            this.Text5.ForeColor = System.Drawing.Color.Black;
            this.Text5.LocationFloat = new DevExpress.Utils.PointFloat(113.0556F, 0F);
            this.Text5.Name = "Text5";
            this.Text5.Padding = new DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100F);
            this.Text5.SizeF = new System.Drawing.SizeF(97.5F, 16.38889F);
            this.Text5.Text = "Checked by :";
            this.Text5.TextAlignment = DevExpress.XtraPrinting.TextAlignment.TopLeft;
            this.Text5.Visible = false;
            // 
            // TextRcvBy
            // 
            this.TextRcvBy.BackColor = System.Drawing.Color.Transparent;
            this.TextRcvBy.BorderColor = System.Drawing.Color.Black;
            this.TextRcvBy.Borders = DevExpress.XtraPrinting.BorderSide.None;
            this.TextRcvBy.BorderWidth = 1F;
            this.TextRcvBy.CanGrow = false;
            this.TextRcvBy.Font = new DevExpress.Drawing.DXFont("Arial", 10F);
            this.TextRcvBy.ForeColor = System.Drawing.Color.Black;
            this.TextRcvBy.LocationFloat = new DevExpress.Utils.PointFloat(558.3333F, 0F);
            this.TextRcvBy.Name = "TextRcvBy";
            this.TextRcvBy.Padding = new DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100F);
            this.TextRcvBy.SizeF = new System.Drawing.SizeF(181.9444F, 20F);
            this.TextRcvBy.Text = "Paid by :";
            this.TextRcvBy.TextAlignment = DevExpress.XtraPrinting.TextAlignment.TopLeft;
            // 
            // Text2
            // 
            this.Text2.BackColor = System.Drawing.Color.Transparent;
            this.Text2.BorderColor = System.Drawing.Color.Black;
            this.Text2.Borders = DevExpress.XtraPrinting.BorderSide.None;
            this.Text2.BorderWidth = 1F;
            this.Text2.CanGrow = false;
            this.Text2.Font = new DevExpress.Drawing.DXFont("Tahoma", 12F, DevExpress.Drawing.DXFontStyle.Bold);
            this.Text2.ForeColor = System.Drawing.Color.Black;
            this.Text2.LocationFloat = new DevExpress.Utils.PointFloat(547.5F, 65F);
            this.Text2.Name = "Text2";
            this.Text2.Padding = new DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100F);
            this.Text2.SizeF = new System.Drawing.SizeF(235F, 18.05556F);
            this.Text2.Text = "{VoucherHeaderView.DocNo} ";
            this.Text2.TextAlignment = DevExpress.XtraPrinting.TextAlignment.TopRight;
            // 
            // Text15
            // 
            this.Text15.BackColor = System.Drawing.Color.Transparent;
            this.Text15.BorderColor = System.Drawing.Color.Black;
            this.Text15.Borders = DevExpress.XtraPrinting.BorderSide.None;
            this.Text15.BorderWidth = 1F;
            this.Text15.CanGrow = false;
            this.Text15.Font = new DevExpress.Drawing.DXFont("Arial", 10F);
            this.Text15.ForeColor = System.Drawing.Color.Black;
            this.Text15.LocationFloat = new DevExpress.Utils.PointFloat(0F, 66.66666F);
            this.Text15.Name = "Text15";
            this.Text15.Padding = new DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100F);
            this.Text15.SizeF = new System.Drawing.SizeF(541.6667F, 18.05556F);
            this.Text15.Text = "Printed : PrintDate, PrintTime, Encode Date : {CashReceipt.EncodeDate}";
            this.Text15.TextAlignment = DevExpress.XtraPrinting.TextAlignment.TopLeft;
            // 
            // Line1
            // 
            this.Line1.BackColor = System.Drawing.Color.Transparent;
            this.Line1.BorderColor = System.Drawing.Color.Black;
            this.Line1.Borders = DevExpress.XtraPrinting.BorderSide.Left;
            this.Line1.BorderWidth = 1F;
            this.Line1.Font = new DevExpress.Drawing.DXFont("Times New Roman", 9.75F);
            this.Line1.ForeColor = System.Drawing.Color.Black;
            this.Line1.LineDirection = DevExpress.XtraReports.UI.LineDirection.Vertical;
            this.Line1.LineWidth = 2F;
            this.Line1.LocationFloat = new DevExpress.Utils.PointFloat(102.9167F, 2.5F);
            this.Line1.Name = "Line1";
            this.Line1.Padding = new DevExpress.XtraPrinting.PaddingInfo(0, 0, 0, 0, 100F);
            this.Line1.SizeF = new System.Drawing.SizeF(2.083333F, 60.41667F);
            this.Line1.Visible = false;
            // 
            // Line4
            // 
            this.Line4.BackColor = System.Drawing.Color.Transparent;
            this.Line4.BorderColor = System.Drawing.Color.Black;
            this.Line4.Borders = DevExpress.XtraPrinting.BorderSide.Left;
            this.Line4.BorderWidth = 1F;
            this.Line4.Font = new DevExpress.Drawing.DXFont("Times New Roman", 9.75F);
            this.Line4.ForeColor = System.Drawing.Color.Black;
            this.Line4.LineDirection = DevExpress.XtraReports.UI.LineDirection.Vertical;
            this.Line4.LineWidth = 2F;
            this.Line4.LocationFloat = new DevExpress.Utils.PointFloat(220.4167F, 0F);
            this.Line4.Name = "Line4";
            this.Line4.Padding = new DevExpress.XtraPrinting.PaddingInfo(0, 0, 0, 0, 100F);
            this.Line4.SizeF = new System.Drawing.SizeF(2.083333F, 60.41667F);
            // 
            // Line2
            // 
            this.Line2.BackColor = System.Drawing.Color.Transparent;
            this.Line2.BorderColor = System.Drawing.Color.Black;
            this.Line2.Borders = DevExpress.XtraPrinting.BorderSide.Left;
            this.Line2.BorderWidth = 1F;
            this.Line2.Font = new DevExpress.Drawing.DXFont("Times New Roman", 9.75F);
            this.Line2.ForeColor = System.Drawing.Color.Black;
            this.Line2.LineDirection = DevExpress.XtraReports.UI.LineDirection.Vertical;
            this.Line2.LineWidth = 2F;
            this.Line2.LocationFloat = new DevExpress.Utils.PointFloat(541.6667F, 0F);
            this.Line2.Name = "Line2";
            this.Line2.Padding = new DevExpress.XtraPrinting.PaddingInfo(0, 0, 0, 0, 100F);
            this.Line2.SizeF = new System.Drawing.SizeF(2.083333F, 60.41667F);
            // 
            // Text8
            // 
            this.Text8.BackColor = System.Drawing.Color.Transparent;
            this.Text8.BorderColor = System.Drawing.Color.Black;
            this.Text8.Borders = DevExpress.XtraPrinting.BorderSide.None;
            this.Text8.BorderWidth = 1F;
            this.Text8.CanGrow = false;
            this.Text8.Font = new DevExpress.Drawing.DXFont("Arial Narrow", 11F);
            this.Text8.ForeColor = System.Drawing.Color.Black;
            this.Text8.LocationFloat = new DevExpress.Utils.PointFloat(8.333333F, 41.66667F);
            this.Text8.Name = "Text8";
            this.Text8.Padding = new DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100F);
            this.Text8.SizeF = new System.Drawing.SizeF(212.5F, 25F);
            this.Text8.Text = "{VoucherHeaderView.FirstName} {@MiddleInitial} {VoucherHeaderView.LastName} {Vouc" +
    "herHeaderView.NameSuffix}";
            this.Text8.TextAlignment = DevExpress.XtraPrinting.TextAlignment.TopCenter;
            // 
            // Text17
            // 
            this.Text17.BackColor = System.Drawing.Color.Transparent;
            this.Text17.BorderColor = System.Drawing.Color.Black;
            this.Text17.Borders = DevExpress.XtraPrinting.BorderSide.None;
            this.Text17.BorderWidth = 1F;
            this.Text17.CanGrow = false;
            this.Text17.Font = new DevExpress.Drawing.DXFont("Arial Narrow", 11F);
            this.Text17.ForeColor = System.Drawing.Color.Black;
            this.Text17.LocationFloat = new DevExpress.Utils.PointFloat(562.5F, 33.33333F);
            this.Text17.Name = "Text17";
            this.Text17.Padding = new DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100F);
            this.Text17.SizeF = new System.Drawing.SizeF(215F, 24.51389F);
            this.Text17.Text = "{VoucherHeaderView.Name}";
            this.Text17.TextAlignment = DevExpress.XtraPrinting.TextAlignment.TopCenter;
            // 
            // PrepareBySign
            // 
            this.PrepareBySign.BackColor = System.Drawing.Color.Transparent;
            this.PrepareBySign.BorderColor = System.Drawing.Color.Black;
            this.PrepareBySign.Borders = DevExpress.XtraPrinting.BorderSide.None;
            this.PrepareBySign.BorderWidth = 1F;
            this.PrepareBySign.ExpressionBindings.AddRange(new DevExpress.XtraReports.UI.ExpressionBinding[] {
            new DevExpress.XtraReports.UI.ExpressionBinding("BeforePrint", "ImageSource", "[Signature]")});
            this.PrepareBySign.Font = new DevExpress.Drawing.DXFont("Times New Roman", 9.75F);
            this.PrepareBySign.ForeColor = System.Drawing.Color.Black;
            this.PrepareBySign.LocationFloat = new DevExpress.Utils.PointFloat(16.66667F, 8.333333F);
            this.PrepareBySign.Name = "PrepareBySign";
            this.PrepareBySign.Padding = new DevExpress.XtraPrinting.PaddingInfo(0, 0, 0, 0, 100F);
            this.PrepareBySign.SizeF = new System.Drawing.SizeF(191.6667F, 50F);
            this.PrepareBySign.BeforePrint += new DevExpress.XtraReports.UI.BeforePrintEventHandler(this.PrepareBySign_BeforePrint);
            // 
            // Text24
            // 
            this.Text24.BackColor = System.Drawing.Color.Transparent;
            this.Text24.BorderColor = System.Drawing.Color.Black;
            this.Text24.Borders = DevExpress.XtraPrinting.BorderSide.None;
            this.Text24.BorderWidth = 1F;
            this.Text24.CanGrow = false;
            this.Text24.Font = new DevExpress.Drawing.DXFont("Arial", 10F);
            this.Text24.ForeColor = System.Drawing.Color.Black;
            this.Text24.LocationFloat = new DevExpress.Utils.PointFloat(225F, 0F);
            this.Text24.Name = "Text24";
            this.Text24.Padding = new DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100F);
            this.Text24.SizeF = new System.Drawing.SizeF(129.7917F, 15.34722F);
            this.Text24.Text = "Reference Doc# :";
            this.Text24.TextAlignment = DevExpress.XtraPrinting.TextAlignment.TopLeft;
            // 
            // Reference1
            // 
            this.Reference1.BackColor = System.Drawing.Color.Transparent;
            this.Reference1.BorderColor = System.Drawing.Color.Black;
            this.Reference1.Borders = DevExpress.XtraPrinting.BorderSide.None;
            this.Reference1.BorderWidth = 1F;
            this.Reference1.CanGrow = false;
            this.Reference1.ExpressionBindings.AddRange(new DevExpress.XtraReports.UI.ExpressionBinding[] {
            new DevExpress.XtraReports.UI.ExpressionBinding("BeforePrint", "Text", "[Reference]")});
            this.Reference1.Font = new DevExpress.Drawing.DXFont("Tahoma", 14F, DevExpress.Drawing.DXFontStyle.Bold);
            this.Reference1.ForeColor = System.Drawing.Color.Black;
            this.Reference1.LocationFloat = new DevExpress.Utils.PointFloat(283.3333F, 25F);
            this.Reference1.Name = "Reference1";
            this.Reference1.Padding = new DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100F);
            this.Reference1.SizeF = new System.Drawing.SizeF(183.3333F, 25F);
            this.Reference1.TextAlignment = DevExpress.XtraPrinting.TextAlignment.TopCenter;
            // 
            // Area5
            // 
            this.Area5.Controls.AddRange(new DevExpress.XtraReports.UI.XRControl[] {
            this.Line6});
            this.Area5.HeightF = 2.083333F;
            this.Area5.Name = "Area5";
            this.Area5.Padding = new DevExpress.XtraPrinting.PaddingInfo(0, 0, 0, 0, 100F);
            this.Area5.TextAlignment = DevExpress.XtraPrinting.TextAlignment.TopLeft;
            // 
            // Line6
            // 
            this.Line6.BackColor = System.Drawing.Color.Transparent;
            this.Line6.BorderColor = System.Drawing.Color.Black;
            this.Line6.Borders = DevExpress.XtraPrinting.BorderSide.Top;
            this.Line6.BorderWidth = 1F;
            this.Line6.Font = new DevExpress.Drawing.DXFont("Times New Roman", 9.75F);
            this.Line6.ForeColor = System.Drawing.Color.Black;
            this.Line6.LineWidth = 2F;
            this.Line6.LocationFloat = new DevExpress.Utils.PointFloat(0F, 0F);
            this.Line6.Name = "Line6";
            this.Line6.Padding = new DevExpress.XtraPrinting.PaddingInfo(0, 0, 0, 0, 100F);
            this.Line6.SizeF = new System.Drawing.SizeF(786.4583F, 2.083333F);
            // 
            // Line7
            // 
            this.Line7.AnchorVertical = ((DevExpress.XtraReports.UI.VerticalAnchorStyles)((DevExpress.XtraReports.UI.VerticalAnchorStyles.Top | DevExpress.XtraReports.UI.VerticalAnchorStyles.Bottom)));
            this.Line7.EndBand = this.ReportFooterSectionSignature;
            this.Line7.EndPointFloat = new DevExpress.Utils.PointFloat(0F, 58.81944F);
            this.Line7.ForeColor = System.Drawing.Color.Black;
            this.Line7.Name = "Line7";
            this.Line7.StartBand = this.SectionHeader;
            this.Line7.StartPointFloat = new DevExpress.Utils.PointFloat(0F, 85F);
            this.Line7.Visible = false;
            this.Line7.WidthF = 1.388889F;
            // 
            // Line5
            // 
            this.Line5.AnchorVertical = ((DevExpress.XtraReports.UI.VerticalAnchorStyles)((DevExpress.XtraReports.UI.VerticalAnchorStyles.Top | DevExpress.XtraReports.UI.VerticalAnchorStyles.Bottom)));
            this.Line5.EndBand = this.ReportFooterSectionSignature;
            this.Line5.EndPointFloat = new DevExpress.Utils.PointFloat(786.4583F, 61.31944F);
            this.Line5.ForeColor = System.Drawing.Color.Black;
            this.Line5.Name = "Line5";
            this.Line5.StartBand = this.SectionHeader;
            this.Line5.StartPointFloat = new DevExpress.Utils.PointFloat(786.4583F, 85F);
            this.Line5.Visible = false;
            this.Line5.WidthF = 1.388889F;
            // 
            // Box1
            // 
            this.Box1.AnchorVertical = ((DevExpress.XtraReports.UI.VerticalAnchorStyles)((DevExpress.XtraReports.UI.VerticalAnchorStyles.Top | DevExpress.XtraReports.UI.VerticalAnchorStyles.Bottom)));
            this.Box1.BorderColor = System.Drawing.Color.Black;
            this.Box1.EndBand = this.ReportFooterSectionCheck;
            this.Box1.EndPointFloat = new DevExpress.Utils.PointFloat(0F, 58.33333F);
            this.Box1.Name = "Box1";
            this.Box1.StartBand = this.ReportFooterSectionCheck;
            this.Box1.StartPointFloat = new DevExpress.Utils.PointFloat(0F, 1.388889F);
            this.Box1.WidthF = 787.5F;
            // 
            // Box2
            // 
            this.Box2.AnchorVertical = ((DevExpress.XtraReports.UI.VerticalAnchorStyles)((DevExpress.XtraReports.UI.VerticalAnchorStyles.Top | DevExpress.XtraReports.UI.VerticalAnchorStyles.Bottom)));
            this.Box2.BorderColor = System.Drawing.Color.Black;
            this.Box2.EndBand = this.ReportFooterSectionSignature;
            this.Box2.EndPointFloat = new DevExpress.Utils.PointFloat(0F, 64.58334F);
            this.Box2.Name = "Box2";
            this.Box2.StartBand = this.ReportFooterSectionSignature;
            this.Box2.StartPointFloat = new DevExpress.Utils.PointFloat(0F, 0F);
            this.Box2.WidthF = 787.5F;
            // 
            // InWORDS
            // 
            this.InWORDS.Expression = "Iif(True, \'#NOT_SUPPORTED#\', \'FORMULA=ucase(ToWords ({CashReceipt.Amount},2 ))\')";
            this.InWORDS.FieldType = DevExpress.XtraReports.UI.FieldType.String;
            this.InWORDS.Name = "InWORDS";
            // 
            // subSidiaryName
            // 
            this.subSidiaryName.FieldType = DevExpress.XtraReports.UI.FieldType.String;
            this.subSidiaryName.Name = "subSidiaryName";
            // 
            // MiddleInitial
            // 
            this.MiddleInitial.Expression = "Iif(True, \'#NOT_SUPPORTED#\', \'if len({VoucherHeaderView.MiddleName})>0 then \r\n fo" +
    "rmula=UCase(Left({VoucherHeaderView.MiddleName},1))& \".\" \r\nelse\r\n  formula=\"\"\r\ne" +
    "nd if\')";
            this.MiddleInitial.FieldType = DevExpress.XtraReports.UI.FieldType.String;
            this.MiddleInitial.Name = "MiddleInitial";
            // 
            // topMarginBand1
            // 
            this.topMarginBand1.HeightF = 20F;
            this.topMarginBand1.Name = "topMarginBand1";
            // 
            // bottomMarginBand1
            // 
            this.bottomMarginBand1.HeightF = 20F;
            this.bottomMarginBand1.Name = "bottomMarginBand1";
            // 
            // enterpriseDataset1
            // 
            this.enterpriseDataset1.DataSetName = "EnterpriseDataset";
            this.enterpriseDataset1.EnforceConstraints = false;
            this.enterpriseDataset1.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // packageTableAdapter
            // 
            this.packageTableAdapter.ClearBeforeFill = true;
            // 
            // XtraReportCashReceipt
            // 
            this.Bands.AddRange(new DevExpress.XtraReports.UI.Band[] {
            this.Area3,
            this.Area1,
            this.Area2,
            this.Area4,
            this.Area5,
            this.topMarginBand1,
            this.bottomMarginBand1});
            this.CalculatedFields.AddRange(new DevExpress.XtraReports.UI.CalculatedField[] {
            this.InWORDS,
            this.subSidiaryName,
            this.MiddleInitial});
            this.ComponentStorage.AddRange(new System.ComponentModel.IComponent[] {
            this.enterpriseDataset1});
            this.CrossBandControls.AddRange(new DevExpress.XtraReports.UI.XRCrossBandControl[] {
            this.Line7,
            this.Line5,
            this.Box1,
            this.Box2});
            this.DataAdapter = this.packageTableAdapter;
            this.DataMember = "CashReceiptDetail";
            this.DataSource = this.enterpriseDataset1;
            this.Margins = new DevExpress.Drawing.DXMargins(25F, 25F, 20F, 20F);
            this.PageHeight = 550;
            this.PaperKind = DevExpress.Drawing.Printing.DXPaperKind.Custom;
            this.Version = "24.1";
            ((System.ComponentModel.ISupportInitialize)(this.enterpriseDataset1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this)).EndInit();

        }

        #endregion

        private DevExpress.XtraReports.UI.DetailBand Area3;
        private DevExpress.XtraReports.UI.SubBand DetailSection1;
        private DevExpress.XtraReports.UI.XRLabel Remarks1;
        private DevExpress.XtraReports.UI.XRLabel Amount1;
        private DevExpress.XtraReports.UI.SubBand DetailSection2;
        private DevExpress.XtraReports.UI.XRLabel TextDName;
        private DevExpress.XtraReports.UI.XRLabel TextDDebit;
        private DevExpress.XtraReports.UI.XRLabel TextDCredit;
        private DevExpress.XtraReports.UI.XRLabel TextDCode;
        private DevExpress.XtraReports.UI.SubBand DetailSectionNothingFollows;
        private DevExpress.XtraReports.UI.XRLabel Text27;
        private DevExpress.XtraReports.UI.ReportHeaderBand Area1;
        private DevExpress.XtraReports.UI.PageHeaderBand Area2;
        private DevExpress.XtraReports.UI.SubBand SectionHeader;
        private DevExpress.XtraReports.UI.XRLabel Text1;
        private DevExpress.XtraReports.UI.XRLabel Text9;
        private DevExpress.XtraReports.UI.XRLabel Text3;
        private DevExpress.XtraReports.UI.XRLabel Text20;
        private DevExpress.XtraReports.UI.XRLabel Text22;
        private DevExpress.XtraReports.UI.SubBand PageHeaderSection1;
        private DevExpress.XtraReports.UI.XRLabel Text11;
        private DevExpress.XtraReports.UI.XRLabel Text13;
        private DevExpress.XtraReports.UI.XRLabel Text14;
        private DevExpress.XtraReports.UI.ReportFooterBand Area4;
        private DevExpress.XtraReports.UI.SubBand ReportFooterSection2;
        private DevExpress.XtraReports.UI.XRLabel Text26;
        private DevExpress.XtraReports.UI.XRLabel SumofAmount1;
        private DevExpress.XtraReports.UI.SubBand SectionTotal;
        private DevExpress.XtraReports.UI.XRLabel Text18;
        private DevExpress.XtraReports.UI.SubBand ReportFooterSectionCheck;
        private DevExpress.XtraReports.UI.XRLabel Text19;
        private DevExpress.XtraReports.UI.XRLabel Text16;
        private DevExpress.XtraReports.UI.SubBand ReportFooterSectionSignature;
        private DevExpress.XtraReports.UI.XRLabel Text6;
        private DevExpress.XtraReports.UI.XRLabel Text5;
        private DevExpress.XtraReports.UI.XRLabel TextRcvBy;
        private DevExpress.XtraReports.UI.XRLabel Text2;
        private DevExpress.XtraReports.UI.XRLabel Text15;
        private DevExpress.XtraReports.UI.XRLine Line1;
        private DevExpress.XtraReports.UI.XRLine Line4;
        private DevExpress.XtraReports.UI.XRLine Line2;
        private DevExpress.XtraReports.UI.XRLabel Text8;
        private DevExpress.XtraReports.UI.XRLabel Text17;
        private DevExpress.XtraReports.UI.XRPictureBox PrepareBySign;
        private DevExpress.XtraReports.UI.XRLabel Text24;
        private DevExpress.XtraReports.UI.XRLabel Reference1;
        private DevExpress.XtraReports.UI.PageFooterBand Area5;
        private DevExpress.XtraReports.UI.XRLine Line6;
        private DevExpress.XtraReports.UI.XRCrossBandLine Line7;
        private DevExpress.XtraReports.UI.XRCrossBandLine Line5;
        private DevExpress.XtraReports.UI.XRCrossBandBox Box1;
        private DevExpress.XtraReports.UI.XRCrossBandBox Box2;
        private DevExpress.XtraReports.UI.CalculatedField InWORDS;
        private DevExpress.XtraReports.UI.CalculatedField subSidiaryName;
        private DevExpress.XtraReports.UI.CalculatedField MiddleInitial;
        private DevExpress.XtraReports.UI.TopMarginBand topMarginBand1;
        private DevExpress.XtraReports.UI.BottomMarginBand bottomMarginBand1;
        private EnterpriseDataset enterpriseDataset1;
        private EnterpriseDatasetTableAdapters.PackageTableAdapter packageTableAdapter;
    }
}
