
namespace Enterprise.Reports.Accounting
{
    partial class xrptIncomeStatement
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(xrptIncomeStatement));
            this.detailBand1 = new DevExpress.XtraReports.UI.DetailBand();
            this.Text4 = new DevExpress.XtraReports.UI.XRLabel();
            this.EndingBalance_1 = new DevExpress.XtraReports.UI.XRLabel();
            this.groupHeaderBand1 = new DevExpress.XtraReports.UI.GroupHeaderBand();
            this.GroupNameAccountFamilyName1 = new DevExpress.XtraReports.UI.XRLabel();
            this.groupFooterBand1 = new DevExpress.XtraReports.UI.GroupFooterBand();
            this.Text6 = new DevExpress.XtraReports.UI.XRLabel();
            this.SumofEndingBalance2 = new DevExpress.XtraReports.UI.XRLabel();
            this.reportHeaderBand1 = new DevExpress.XtraReports.UI.ReportHeaderBand();
            this.Section1 = new DevExpress.XtraReports.UI.SubBand();
            this.Text7 = new DevExpress.XtraReports.UI.XRLabel();
            this.Text8 = new DevExpress.XtraReports.UI.XRLabel();
            this.Text1 = new DevExpress.XtraReports.UI.XRLabel();
            this.xrPictureBox1 = new DevExpress.XtraReports.UI.XRPictureBox();
            this.ReportHeaderSection1 = new DevExpress.XtraReports.UI.SubBand();
            this.TextPeriod = new DevExpress.XtraReports.UI.XRLabel();
            this.pageHeaderBand1 = new DevExpress.XtraReports.UI.PageHeaderBand();
            this.Text11 = new DevExpress.XtraReports.UI.XRLabel();
            this.Line1 = new DevExpress.XtraReports.UI.XRLine();
            this.Line3 = new DevExpress.XtraReports.UI.XRLine();
            this.Text2 = new DevExpress.XtraReports.UI.XRLabel();
            this.reportFooterBand1 = new DevExpress.XtraReports.UI.ReportFooterBand();
            this.xrLabelNetIncome = new DevExpress.XtraReports.UI.XRLabel();
            this.Line2 = new DevExpress.XtraReports.UI.XRLine();
            this.TextNetIncomeOrLoss = new DevExpress.XtraReports.UI.XRLabel();
            this.pageFooterBand1 = new DevExpress.XtraReports.UI.PageFooterBand();
            this.xrLabel1 = new DevExpress.XtraReports.UI.XRLabel();
            this.Text12 = new DevExpress.XtraReports.UI.XRLabel();
            this.Text13 = new DevExpress.XtraReports.UI.XRLabel();
            this.EndingBalance = new DevExpress.XtraReports.UI.CalculatedField();
            this.NetIncomeLoss = new DevExpress.XtraReports.UI.CalculatedField();
            this.TotalIncome = new DevExpress.XtraReports.UI.CalculatedField();
            this.TotalExpenses = new DevExpress.XtraReports.UI.CalculatedField();
            this.accountingDataset1 = new Enterprise.Reports.AccountingDataset();
            this.aRTradeRegisterViewTableAdapter = new Enterprise.Reports.AccountingDatasetTableAdapters.ARTradeRegisterViewTableAdapter();
            this.topMarginBand1 = new DevExpress.XtraReports.UI.TopMarginBand();
            this.bottomMarginBand1 = new DevExpress.XtraReports.UI.BottomMarginBand();
            this.SubBand1 = new DevExpress.XtraReports.UI.SubBand();
            this.SubBand2 = new DevExpress.XtraReports.UI.SubBand();
            this.SubBand3 = new DevExpress.XtraReports.UI.SubBand();
            this.TextPreparedBy = new DevExpress.XtraReports.UI.XRLabel();
            this.TextCheckBy = new DevExpress.XtraReports.UI.XRLabel();
            this.xrPictureBoxCheckedBy = new DevExpress.XtraReports.UI.XRPictureBox();
            this.xrPictureBoxPreparedBy = new DevExpress.XtraReports.UI.XRPictureBox();
            this.TextCheckedByName = new DevExpress.XtraReports.UI.XRLabel();
            this.txtPreparedBy = new DevExpress.XtraReports.UI.XRLabel();
            this.xrPageInfo1 = new DevExpress.XtraReports.UI.XRPageInfo();
            this.xrPageInfo2 = new DevExpress.XtraReports.UI.XRPageInfo();
            ((System.ComponentModel.ISupportInitialize)(this.accountingDataset1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this)).BeginInit();
            // 
            // detailBand1
            // 
            this.detailBand1.Controls.AddRange(new DevExpress.XtraReports.UI.XRControl[] {
            this.Text4,
            this.EndingBalance_1});
            this.detailBand1.HeightF = 29F;
            this.detailBand1.KeepTogether = true;
            this.detailBand1.Name = "detailBand1";
            this.detailBand1.Padding = new DevExpress.XtraPrinting.PaddingInfo(0, 0, 0, 0, 100F);
            this.detailBand1.TextAlignment = DevExpress.XtraPrinting.TextAlignment.TopLeft;
            // 
            // Text4
            // 
            this.Text4.BackColor = System.Drawing.Color.Transparent;
            this.Text4.BorderColor = System.Drawing.Color.Black;
            this.Text4.Borders = DevExpress.XtraPrinting.BorderSide.Bottom;
            this.Text4.BorderWidth = 1F;
            this.Text4.CanGrow = false;
            this.Text4.ExpressionBindings.AddRange(new DevExpress.XtraReports.UI.ExpressionBinding[] {
            new DevExpress.XtraReports.UI.ExpressionBinding("BeforePrint", "Text", "[TrialBalanceDetailSummary].[AccountName]")});
            this.Text4.Font = new DevExpress.Drawing.DXFont("Arial Narrow", 12F);
            this.Text4.ForeColor = System.Drawing.Color.Black;
            this.Text4.LocationFloat = new DevExpress.Utils.PointFloat(21.875F, 2.916667F);
            this.Text4.Name = "Text4";
            this.Text4.Padding = new DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100F);
            this.Text4.SizeF = new System.Drawing.SizeF(614.5833F, 24.23611F);
            this.Text4.StylePriority.UseTextAlignment = false;
            this.Text4.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleLeft;
            // 
            // EndingBalance_1
            // 
            this.EndingBalance_1.BackColor = System.Drawing.Color.Transparent;
            this.EndingBalance_1.BorderColor = System.Drawing.Color.Black;
            this.EndingBalance_1.Borders = DevExpress.XtraPrinting.BorderSide.Bottom;
            this.EndingBalance_1.BorderWidth = 1F;
            this.EndingBalance_1.CanGrow = false;
            this.EndingBalance_1.ExpressionBindings.AddRange(new DevExpress.XtraReports.UI.ExpressionBinding[] {
            new DevExpress.XtraReports.UI.ExpressionBinding("BeforePrint", "Text", "[EndingBalance]")});
            this.EndingBalance_1.Font = new DevExpress.Drawing.DXFont("Arial", 12F);
            this.EndingBalance_1.ForeColor = System.Drawing.Color.Black;
            this.EndingBalance_1.LocationFloat = new DevExpress.Utils.PointFloat(654.1667F, 1.388906F);
            this.EndingBalance_1.Name = "EndingBalance_1";
            this.EndingBalance_1.Padding = new DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100F);
            this.EndingBalance_1.SizeF = new System.Drawing.SizeF(132.5F, 24.23611F);
            this.EndingBalance_1.StylePriority.UseTextAlignment = false;
            this.EndingBalance_1.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleRight;
            this.EndingBalance_1.TextFormatString = "{0:n2}";
            // 
            // groupHeaderBand1
            // 
            this.groupHeaderBand1.Controls.AddRange(new DevExpress.XtraReports.UI.XRControl[] {
            this.GroupNameAccountFamilyName1});
            this.groupHeaderBand1.GroupFields.AddRange(new DevExpress.XtraReports.UI.GroupField[] {
            new DevExpress.XtraReports.UI.GroupField("AccountFamilyName", DevExpress.XtraReports.UI.XRColumnSortOrder.Descending)});
            this.groupHeaderBand1.HeightF = 47F;
            this.groupHeaderBand1.KeepTogether = true;
            this.groupHeaderBand1.Name = "groupHeaderBand1";
            this.groupHeaderBand1.Padding = new DevExpress.XtraPrinting.PaddingInfo(0, 0, 0, 0, 100F);
            this.groupHeaderBand1.TextAlignment = DevExpress.XtraPrinting.TextAlignment.TopLeft;
            // 
            // GroupNameAccountFamilyName1
            // 
            this.GroupNameAccountFamilyName1.BackColor = System.Drawing.Color.Transparent;
            this.GroupNameAccountFamilyName1.BorderColor = System.Drawing.Color.Black;
            this.GroupNameAccountFamilyName1.Borders = DevExpress.XtraPrinting.BorderSide.Bottom;
            this.GroupNameAccountFamilyName1.BorderWidth = 1F;
            this.GroupNameAccountFamilyName1.CanGrow = false;
            this.GroupNameAccountFamilyName1.ExpressionBindings.AddRange(new DevExpress.XtraReports.UI.ExpressionBinding[] {
            new DevExpress.XtraReports.UI.ExpressionBinding("BeforePrint", "Text", "[TrialBalanceDetailSummary].[AccountFamilyName]")});
            this.GroupNameAccountFamilyName1.Font = new DevExpress.Drawing.DXFont("Arial", 12F, DevExpress.Drawing.DXFontStyle.Bold, DevExpress.Drawing.DXGraphicsUnit.Point, new DevExpress.Drawing.DXFontAdditionalProperty[] {new DevExpress.Drawing.DXFontAdditionalProperty("GdiCharSet", ((byte)(0)))});
            this.GroupNameAccountFamilyName1.ForeColor = System.Drawing.Color.Black;
            this.GroupNameAccountFamilyName1.LocationFloat = new DevExpress.Utils.PointFloat(8.333333F, 13.81938F);
            this.GroupNameAccountFamilyName1.Name = "GroupNameAccountFamilyName1";
            this.GroupNameAccountFamilyName1.Padding = new DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100F);
            this.GroupNameAccountFamilyName1.SizeF = new System.Drawing.SizeF(531.5278F, 24.23611F);
            this.GroupNameAccountFamilyName1.StylePriority.UseFont = false;
            this.GroupNameAccountFamilyName1.StylePriority.UseTextAlignment = false;
            this.GroupNameAccountFamilyName1.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleLeft;
            // 
            // groupFooterBand1
            // 
            this.groupFooterBand1.Controls.AddRange(new DevExpress.XtraReports.UI.XRControl[] {
            this.Text6,
            this.SumofEndingBalance2});
            this.groupFooterBand1.HeightF = 26.75F;
            this.groupFooterBand1.KeepTogether = true;
            this.groupFooterBand1.Name = "groupFooterBand1";
            this.groupFooterBand1.Padding = new DevExpress.XtraPrinting.PaddingInfo(0, 0, 0, 0, 100F);
            this.groupFooterBand1.TextAlignment = DevExpress.XtraPrinting.TextAlignment.TopLeft;
            // 
            // Text6
            // 
            this.Text6.BackColor = System.Drawing.Color.Transparent;
            this.Text6.BorderColor = System.Drawing.Color.Black;
            this.Text6.Borders = DevExpress.XtraPrinting.BorderSide.None;
            this.Text6.BorderWidth = 1F;
            this.Text6.CanGrow = false;
            this.Text6.ExpressionBindings.AddRange(new DevExpress.XtraReports.UI.ExpressionBinding[] {
            new DevExpress.XtraReports.UI.ExpressionBinding("BeforePrint", "Text", "[Total] [[AccountFamilyName]]")});
            this.Text6.Font = new DevExpress.Drawing.DXFont("Arial", 12F, DevExpress.Drawing.DXFontStyle.Bold);
            this.Text6.ForeColor = System.Drawing.Color.Black;
            this.Text6.LocationFloat = new DevExpress.Utils.PointFloat(346.6667F, 0F);
            this.Text6.Name = "Text6";
            this.Text6.Padding = new DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100F);
            this.Text6.SizeF = new System.Drawing.SizeF(289.7917F, 26.04167F);
            this.Text6.StylePriority.UseTextAlignment = false;
            this.Text6.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleLeft;
            // 
            // SumofEndingBalance2
            // 
            this.SumofEndingBalance2.BackColor = System.Drawing.Color.Transparent;
            this.SumofEndingBalance2.BorderColor = System.Drawing.Color.Black;
            this.SumofEndingBalance2.Borders = ((DevExpress.XtraPrinting.BorderSide)((DevExpress.XtraPrinting.BorderSide.Top | DevExpress.XtraPrinting.BorderSide.Bottom)));
            this.SumofEndingBalance2.BorderWidth = 1F;
            this.SumofEndingBalance2.CanGrow = false;
            this.SumofEndingBalance2.ExpressionBindings.AddRange(new DevExpress.XtraReports.UI.ExpressionBinding[] {
            new DevExpress.XtraReports.UI.ExpressionBinding("BeforePrint", "Text", "sumSum([EndingBalance])")});
            this.SumofEndingBalance2.Font = new DevExpress.Drawing.DXFont("Arial", 12F, DevExpress.Drawing.DXFontStyle.Bold);
            this.SumofEndingBalance2.ForeColor = System.Drawing.Color.Black;
            this.SumofEndingBalance2.LocationFloat = new DevExpress.Utils.PointFloat(654.1667F, 0F);
            this.SumofEndingBalance2.Name = "SumofEndingBalance2";
            this.SumofEndingBalance2.Padding = new DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100F);
            this.SumofEndingBalance2.SizeF = new System.Drawing.SizeF(134.375F, 26.04167F);
            this.SumofEndingBalance2.StylePriority.UseTextAlignment = false;
            xrSummary1.Running = DevExpress.XtraReports.UI.SummaryRunning.Group;
            this.SumofEndingBalance2.Summary = xrSummary1;
            this.SumofEndingBalance2.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleRight;
            this.SumofEndingBalance2.TextFormatString = "{0:n2}";
            // 
            // reportHeaderBand1
            // 
            this.reportHeaderBand1.HeightF = 0F;
            this.reportHeaderBand1.Name = "reportHeaderBand1";
            this.reportHeaderBand1.Padding = new DevExpress.XtraPrinting.PaddingInfo(0, 0, 0, 0, 100F);
            this.reportHeaderBand1.SubBands.AddRange(new DevExpress.XtraReports.UI.SubBand[] {
            this.Section1,
            this.ReportHeaderSection1});
            this.reportHeaderBand1.TextAlignment = DevExpress.XtraPrinting.TextAlignment.TopLeft;
            // 
            // Section1
            // 
            this.Section1.Controls.AddRange(new DevExpress.XtraReports.UI.XRControl[] {
            this.Text7,
            this.Text8,
            this.Text1,
            this.xrPictureBox1});
            this.Section1.HeightF = 140F;
            this.Section1.KeepTogether = true;
            this.Section1.Name = "Section1";
            this.Section1.Padding = new DevExpress.XtraPrinting.PaddingInfo(0, 0, 0, 0, 100F);
            this.Section1.TextAlignment = DevExpress.XtraPrinting.TextAlignment.TopLeft;
            // 
            // Text7
            // 
            this.Text7.BackColor = System.Drawing.Color.Transparent;
            this.Text7.BorderColor = System.Drawing.Color.Black;
            this.Text7.Borders = DevExpress.XtraPrinting.BorderSide.None;
            this.Text7.BorderWidth = 1F;
            this.Text7.CanGrow = false;
            this.Text7.ExpressionBindings.AddRange(new DevExpress.XtraReports.UI.ExpressionBinding[] {
            new DevExpress.XtraReports.UI.ExpressionBinding("BeforePrint", "Text", "[DocumentInfoView].[CompanyName]")});
            this.Text7.Font = new DevExpress.Drawing.DXFont("Times New Roman", 15.75F, DevExpress.Drawing.DXFontStyle.Bold, DevExpress.Drawing.DXGraphicsUnit.Point, new DevExpress.Drawing.DXFontAdditionalProperty[] {new DevExpress.Drawing.DXFontAdditionalProperty("GdiCharSet", ((byte)(0)))});
            this.Text7.ForeColor = System.Drawing.Color.Black;
            this.Text7.LocationFloat = new DevExpress.Utils.PointFloat(115.625F, 3.125F);
            this.Text7.Name = "Text7";
            this.Text7.Padding = new DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100F);
            this.Text7.SizeF = new System.Drawing.SizeF(585.4167F, 25F);
            this.Text7.StylePriority.UseFont = false;
            this.Text7.TextAlignment = DevExpress.XtraPrinting.TextAlignment.TopCenter;
            // 
            // Text8
            // 
            this.Text8.BackColor = System.Drawing.Color.Transparent;
            this.Text8.BorderColor = System.Drawing.Color.Black;
            this.Text8.Borders = DevExpress.XtraPrinting.BorderSide.None;
            this.Text8.BorderWidth = 1F;
            this.Text8.CanGrow = false;
            this.Text8.ExpressionBindings.AddRange(new DevExpress.XtraReports.UI.ExpressionBinding[] {
            new DevExpress.XtraReports.UI.ExpressionBinding("BeforePrint", "Text", "[DocumentInfoView].[BranchName]")});
            this.Text8.Font = new DevExpress.Drawing.DXFont("Arial", 12F, DevExpress.Drawing.DXFontStyle.Bold);
            this.Text8.ForeColor = System.Drawing.Color.Black;
            this.Text8.LocationFloat = new DevExpress.Utils.PointFloat(115.625F, 35.41667F);
            this.Text8.Name = "Text8";
            this.Text8.Padding = new DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100F);
            this.Text8.SizeF = new System.Drawing.SizeF(584.375F, 23.95833F);
            this.Text8.TextAlignment = DevExpress.XtraPrinting.TextAlignment.TopCenter;
            // 
            // Text1
            // 
            this.Text1.BackColor = System.Drawing.Color.Transparent;
            this.Text1.BorderColor = System.Drawing.Color.Black;
            this.Text1.Borders = ((DevExpress.XtraPrinting.BorderSide)((DevExpress.XtraPrinting.BorderSide.Top | DevExpress.XtraPrinting.BorderSide.Bottom)));
            this.Text1.BorderWidth = 1F;
            this.Text1.CanGrow = false;
            this.Text1.Font = new DevExpress.Drawing.DXFont("Arial", 16F, DevExpress.Drawing.DXFontStyle.Bold);
            this.Text1.ForeColor = System.Drawing.Color.Black;
            this.Text1.LocationFloat = new DevExpress.Utils.PointFloat(159.375F, 100F);
            this.Text1.Name = "Text1";
            this.Text1.Padding = new DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100F);
            this.Text1.SizeF = new System.Drawing.SizeF(504.1667F, 35.13889F);
            this.Text1.StylePriority.UseTextAlignment = false;
            this.Text1.Text = "I N C O M E  S T A T E M E N T";
            this.Text1.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleCenter;
            // 
            // xrPictureBox1
            // 
            this.xrPictureBox1.ExpressionBindings.AddRange(new DevExpress.XtraReports.UI.ExpressionBinding[] {
            new DevExpress.XtraReports.UI.ExpressionBinding("BeforePrint", "ImageSource", "[DocumentInfoView].[CompanyLogo]")});
            this.xrPictureBox1.LocationFloat = new DevExpress.Utils.PointFloat(89.86109F, 3.125F);
            this.xrPictureBox1.Name = "xrPictureBox1";
            this.xrPictureBox1.SizeF = new System.Drawing.SizeF(95.83334F, 82.16667F);
            this.xrPictureBox1.Sizing = DevExpress.XtraPrinting.ImageSizeMode.Squeeze;
            // 
            // ReportHeaderSection1
            // 
            this.ReportHeaderSection1.Controls.AddRange(new DevExpress.XtraReports.UI.XRControl[] {
            this.TextPeriod});
            this.ReportHeaderSection1.HeightF = 58F;
            this.ReportHeaderSection1.KeepTogether = true;
            this.ReportHeaderSection1.Name = "ReportHeaderSection1";
            this.ReportHeaderSection1.Padding = new DevExpress.XtraPrinting.PaddingInfo(0, 0, 0, 0, 100F);
            this.ReportHeaderSection1.TextAlignment = DevExpress.XtraPrinting.TextAlignment.TopLeft;
            // 
            // TextPeriod
            // 
            this.TextPeriod.BackColor = System.Drawing.Color.Transparent;
            this.TextPeriod.BorderColor = System.Drawing.Color.Black;
            this.TextPeriod.Borders = DevExpress.XtraPrinting.BorderSide.None;
            this.TextPeriod.BorderWidth = 1F;
            this.TextPeriod.CanGrow = false;
            this.TextPeriod.Font = new DevExpress.Drawing.DXFont("Arial", 12F, ((DevExpress.Drawing.DXFontStyle)((DevExpress.Drawing.DXFontStyle.Bold | DevExpress.Drawing.DXFontStyle.Underline))));
            this.TextPeriod.ForeColor = System.Drawing.Color.Black;
            this.TextPeriod.LocationFloat = new DevExpress.Utils.PointFloat(158.3333F, 12.43056F);
            this.TextPeriod.Name = "TextPeriod";
            this.TextPeriod.Padding = new DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100F);
            this.TextPeriod.SizeF = new System.Drawing.SizeF(503.125F, 22.91667F);
            this.TextPeriod.TextAlignment = DevExpress.XtraPrinting.TextAlignment.TopCenter;
            // 
            // pageHeaderBand1
            // 
            this.pageHeaderBand1.Controls.AddRange(new DevExpress.XtraReports.UI.XRControl[] {
            this.Text11,
            this.Line1,
            this.Line3,
            this.Text2});
            this.pageHeaderBand1.HeightF = 41F;
            this.pageHeaderBand1.Name = "pageHeaderBand1";
            this.pageHeaderBand1.Padding = new DevExpress.XtraPrinting.PaddingInfo(0, 0, 0, 0, 100F);
            this.pageHeaderBand1.TextAlignment = DevExpress.XtraPrinting.TextAlignment.TopLeft;
            this.pageHeaderBand1.Visible = false;
            // 
            // Text11
            // 
            this.Text11.BackColor = System.Drawing.Color.Transparent;
            this.Text11.BorderColor = System.Drawing.Color.Black;
            this.Text11.Borders = DevExpress.XtraPrinting.BorderSide.None;
            this.Text11.BorderWidth = 1F;
            this.Text11.CanGrow = false;
            this.Text11.Font = new DevExpress.Drawing.DXFont("Arial", 12F, DevExpress.Drawing.DXFontStyle.Bold);
            this.Text11.ForeColor = System.Drawing.Color.Black;
            this.Text11.LocationFloat = new DevExpress.Utils.PointFloat(8.333333F, 8.333333F);
            this.Text11.Name = "Text11";
            this.Text11.Padding = new DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100F);
            this.Text11.SizeF = new System.Drawing.SizeF(433.3333F, 22.15278F);
            this.Text11.TextAlignment = DevExpress.XtraPrinting.TextAlignment.TopLeft;
            // 
            // Line1
            // 
            this.Line1.BackColor = System.Drawing.Color.Transparent;
            this.Line1.BorderColor = System.Drawing.Color.Black;
            this.Line1.Borders = DevExpress.XtraPrinting.BorderSide.Top;
            this.Line1.BorderWidth = 1F;
            this.Line1.Font = new DevExpress.Drawing.DXFont("Times New Roman", 9.75F);
            this.Line1.ForeColor = System.Drawing.Color.Black;
            this.Line1.LocationFloat = new DevExpress.Utils.PointFloat(8.333333F, 1.319444F);
            this.Line1.Name = "Line1";
            this.Line1.Padding = new DevExpress.XtraPrinting.PaddingInfo(0, 0, 0, 0, 100F);
            this.Line1.SizeF = new System.Drawing.SizeF(779.1667F, 2F);
            // 
            // Line3
            // 
            this.Line3.BackColor = System.Drawing.Color.Transparent;
            this.Line3.BorderColor = System.Drawing.Color.Black;
            this.Line3.Borders = DevExpress.XtraPrinting.BorderSide.Top;
            this.Line3.BorderWidth = 1F;
            this.Line3.Font = new DevExpress.Drawing.DXFont("Times New Roman", 9.75F);
            this.Line3.ForeColor = System.Drawing.Color.Black;
            this.Line3.LocationFloat = new DevExpress.Utils.PointFloat(8.333333F, 36.73611F);
            this.Line3.Name = "Line3";
            this.Line3.Padding = new DevExpress.XtraPrinting.PaddingInfo(0, 0, 0, 0, 100F);
            this.Line3.SizeF = new System.Drawing.SizeF(778.125F, 2F);
            // 
            // Text2
            // 
            this.Text2.BackColor = System.Drawing.Color.Transparent;
            this.Text2.BorderColor = System.Drawing.Color.Black;
            this.Text2.Borders = DevExpress.XtraPrinting.BorderSide.None;
            this.Text2.BorderWidth = 1F;
            this.Text2.CanGrow = false;
            this.Text2.Font = new DevExpress.Drawing.DXFont("Arial", 12F, DevExpress.Drawing.DXFontStyle.Bold);
            this.Text2.ForeColor = System.Drawing.Color.Black;
            this.Text2.LocationFloat = new DevExpress.Utils.PointFloat(610.4167F, 7.569445F);
            this.Text2.Name = "Text2";
            this.Text2.Padding = new DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100F);
            this.Text2.SizeF = new System.Drawing.SizeF(176.25F, 22.15278F);
            this.Text2.TextAlignment = DevExpress.XtraPrinting.TextAlignment.TopRight;
            // 
            // reportFooterBand1
            // 
            this.reportFooterBand1.Controls.AddRange(new DevExpress.XtraReports.UI.XRControl[] {
            this.xrLabelNetIncome,
            this.Line2,
            this.TextNetIncomeOrLoss});
            this.reportFooterBand1.HeightF = 48F;
            this.reportFooterBand1.KeepTogether = true;
            this.reportFooterBand1.Name = "reportFooterBand1";
            this.reportFooterBand1.Padding = new DevExpress.XtraPrinting.PaddingInfo(0, 0, 0, 0, 100F);
            this.reportFooterBand1.PrintAtBottom = true;
            this.reportFooterBand1.SubBands.AddRange(new DevExpress.XtraReports.UI.SubBand[] {
            this.SubBand1,
            this.SubBand2,
            this.SubBand3});
            this.reportFooterBand1.TextAlignment = DevExpress.XtraPrinting.TextAlignment.TopLeft;
            // 
            // xrLabelNetIncome
            // 
            this.xrLabelNetIncome.Borders = ((DevExpress.XtraPrinting.BorderSide)((DevExpress.XtraPrinting.BorderSide.Top | DevExpress.XtraPrinting.BorderSide.Bottom)));
            this.xrLabelNetIncome.Font = new DevExpress.Drawing.DXFont("Arial", 12F, DevExpress.Drawing.DXFontStyle.Bold, DevExpress.Drawing.DXGraphicsUnit.Point, new DevExpress.Drawing.DXFontAdditionalProperty[] {new DevExpress.Drawing.DXFontAdditionalProperty("GdiCharSet", ((byte)(0)))});
            this.xrLabelNetIncome.LocationFloat = new DevExpress.Utils.PointFloat(654.1667F, 10.00004F);
            this.xrLabelNetIncome.Multiline = true;
            this.xrLabelNetIncome.Name = "xrLabelNetIncome";
            this.xrLabelNetIncome.Padding = new DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100F);
            this.xrLabelNetIncome.SizeF = new System.Drawing.SizeF(132.2916F, 27.99997F);
            this.xrLabelNetIncome.StylePriority.UseBorders = false;
            this.xrLabelNetIncome.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleRight;
            this.xrLabelNetIncome.BeforePrint += new DevExpress.XtraReports.UI.BeforePrintEventHandler(this.xrLabelNetIncome_BeforePrint);
            // 
            // Line2
            // 
            this.Line2.BackColor = System.Drawing.Color.Transparent;
            this.Line2.BorderColor = System.Drawing.Color.Black;
            this.Line2.Borders = DevExpress.XtraPrinting.BorderSide.Top;
            this.Line2.BorderWidth = 1F;
            this.Line2.Font = new DevExpress.Drawing.DXFont("Times New Roman", 9.75F);
            this.Line2.ForeColor = System.Drawing.Color.Black;
            this.Line2.LocationFloat = new DevExpress.Utils.PointFloat(7.291667F, 1.666667F);
            this.Line2.Name = "Line2";
            this.Line2.Padding = new DevExpress.XtraPrinting.PaddingInfo(0, 0, 0, 0, 100F);
            this.Line2.SizeF = new System.Drawing.SizeF(781.25F, 2F);
            // 
            // TextNetIncomeOrLoss
            // 
            this.TextNetIncomeOrLoss.BackColor = System.Drawing.Color.Transparent;
            this.TextNetIncomeOrLoss.BorderColor = System.Drawing.Color.Black;
            this.TextNetIncomeOrLoss.Borders = DevExpress.XtraPrinting.BorderSide.None;
            this.TextNetIncomeOrLoss.BorderWidth = 1F;
            this.TextNetIncomeOrLoss.CanGrow = false;
            this.TextNetIncomeOrLoss.Font = new DevExpress.Drawing.DXFont("Arial", 12F, DevExpress.Drawing.DXFontStyle.Bold, DevExpress.Drawing.DXGraphicsUnit.Point, new DevExpress.Drawing.DXFontAdditionalProperty[] {new DevExpress.Drawing.DXFontAdditionalProperty("GdiCharSet", ((byte)(0)))});
            this.TextNetIncomeOrLoss.ForeColor = System.Drawing.Color.Black;
            this.TextNetIncomeOrLoss.LocationFloat = new DevExpress.Utils.PointFloat(346.6667F, 10.91671F);
            this.TextNetIncomeOrLoss.Name = "TextNetIncomeOrLoss";
            this.TextNetIncomeOrLoss.Padding = new DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100F);
            this.TextNetIncomeOrLoss.SizeF = new System.Drawing.SizeF(289.7916F, 27.08333F);
            this.TextNetIncomeOrLoss.StylePriority.UseFont = false;
            this.TextNetIncomeOrLoss.StylePriority.UseTextAlignment = false;
            this.TextNetIncomeOrLoss.Text = "Net Loss -->";
            this.TextNetIncomeOrLoss.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleRight;
            // 
            // pageFooterBand1
            // 
            this.pageFooterBand1.Controls.AddRange(new DevExpress.XtraReports.UI.XRControl[] {
            this.xrPageInfo2,
            this.xrPageInfo1,
            this.xrLabel1,
            this.Text12,
            this.Text13});
            this.pageFooterBand1.HeightF = 32.5417F;
            this.pageFooterBand1.Name = "pageFooterBand1";
            this.pageFooterBand1.Padding = new DevExpress.XtraPrinting.PaddingInfo(0, 0, 0, 0, 100F);
            this.pageFooterBand1.TextAlignment = DevExpress.XtraPrinting.TextAlignment.TopLeft;
            // 
            // xrLabel1
            // 
            this.xrLabel1.ExpressionBindings.AddRange(new DevExpress.XtraReports.UI.ExpressionBinding[] {
            new DevExpress.XtraReports.UI.ExpressionBinding("BeforePrint", "Text", "[TrialBalanceHeader].[TrialBalanceId]")});
            this.xrLabel1.Font = new DevExpress.Drawing.DXFont("Verdana", 9F, DevExpress.Drawing.DXFontStyle.Regular, DevExpress.Drawing.DXGraphicsUnit.Point, new DevExpress.Drawing.DXFontAdditionalProperty[] {new DevExpress.Drawing.DXFontAdditionalProperty("GdiCharSet", ((byte)(0)))});
            this.xrLabel1.LocationFloat = new DevExpress.Utils.PointFloat(60.83333F, 0F);
            this.xrLabel1.Multiline = true;
            this.xrLabel1.Name = "xrLabel1";
            this.xrLabel1.Padding = new DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100F);
            this.xrLabel1.SizeF = new System.Drawing.SizeF(80F, 23F);
            this.xrLabel1.StylePriority.UseFont = false;
            this.xrLabel1.StylePriority.UseTextAlignment = false;
            this.xrLabel1.Text = "xrLabel1";
            this.xrLabel1.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleLeft;
            // 
            // Text12
            // 
            this.Text12.BackColor = System.Drawing.Color.Transparent;
            this.Text12.BorderColor = System.Drawing.Color.Black;
            this.Text12.Borders = DevExpress.XtraPrinting.BorderSide.None;
            this.Text12.BorderWidth = 1F;
            this.Text12.CanGrow = false;
            this.Text12.Font = new DevExpress.Drawing.DXFont("Arial Narrow", 9.75F, DevExpress.Drawing.DXFontStyle.Regular, DevExpress.Drawing.DXGraphicsUnit.Point, new DevExpress.Drawing.DXFontAdditionalProperty[] {new DevExpress.Drawing.DXFontAdditionalProperty("GdiCharSet", ((byte)(0)))});
            this.Text12.ForeColor = System.Drawing.Color.Black;
            this.Text12.LocationFloat = new DevExpress.Utils.PointFloat(15.625F, 4.097239F);
            this.Text12.Name = "Text12";
            this.Text12.Padding = new DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100F);
            this.Text12.SizeF = new System.Drawing.SizeF(34.79172F, 18.90275F);
            this.Text12.StylePriority.UseFont = false;
            this.Text12.Text = "TB#: ";
            this.Text12.TextAlignment = DevExpress.XtraPrinting.TextAlignment.TopLeft;
            // 
            // Text13
            // 
            this.Text13.BackColor = System.Drawing.Color.Transparent;
            this.Text13.BorderColor = System.Drawing.Color.Black;
            this.Text13.Borders = DevExpress.XtraPrinting.BorderSide.None;
            this.Text13.BorderWidth = 1F;
            this.Text13.CanGrow = false;
            this.Text13.ExpressionBindings.AddRange(new DevExpress.XtraReports.UI.ExpressionBinding[] {
            new DevExpress.XtraReports.UI.ExpressionBinding("BeforePrint", "Text", "[Printed:] ")});
            this.Text13.Font = new DevExpress.Drawing.DXFont("Arial", 10F);
            this.Text13.ForeColor = System.Drawing.Color.Black;
            this.Text13.LocationFloat = new DevExpress.Utils.PointFloat(346.6667F, 0F);
            this.Text13.Name = "Text13";
            this.Text13.Padding = new DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100F);
            this.Text13.SizeF = new System.Drawing.SizeF(95F, 22.99999F);
            this.Text13.TextAlignment = DevExpress.XtraPrinting.TextAlignment.TopRight;
            // 
            // EndingBalance
            // 
            this.EndingBalance.DataMember = "TrialBalanceDetailSummary";
            this.EndingBalance.Expression = resources.GetString("EndingBalance.Expression");
            this.EndingBalance.FieldType = DevExpress.XtraReports.UI.FieldType.Decimal;
            this.EndingBalance.Name = "EndingBalance";
            this.EndingBalance.Scripts.OnGetValue = "EndingBalance_GetValue";
            // 
            // NetIncomeLoss
            // 
            this.NetIncomeLoss.Expression = "Iif(True, \'#NOT_SUPPORTED#\', \'formula={#RTotalIncome}-{#RTotalExpenses}\')";
            this.NetIncomeLoss.FieldType = DevExpress.XtraReports.UI.FieldType.Int32;
            this.NetIncomeLoss.Name = "NetIncomeLoss";
            // 
            // TotalIncome
            // 
            this.TotalIncome.Expression = "Iif(True, \'#NOT_SUPPORTED#\', \'if {TrialBalanceDetailSummary.AccountFamilyName}=\"I" +
    "NCOME\" then\r\n   formula={TrialBalanceDetailSummary.CreditBalance}\r\nend if\')";
            this.TotalIncome.FieldType = DevExpress.XtraReports.UI.FieldType.Int32;
            this.TotalIncome.Name = "TotalIncome";
            // 
            // TotalExpenses
            // 
            this.TotalExpenses.Expression = "Iif(True, \'#NOT_SUPPORTED#\', \'if {TrialBalanceDetailSummary.AccountFamilyName}=\"E" +
    "XPENSES\" then\r\n   formula={TrialBalanceDetailSummary.DebitBalance}\r\nend if\')";
            this.TotalExpenses.FieldType = DevExpress.XtraReports.UI.FieldType.Int32;
            this.TotalExpenses.Name = "TotalExpenses";
            // 
            // accountingDataset1
            // 
            this.accountingDataset1.DataSetName = "AccountingDataset";
            this.accountingDataset1.EnforceConstraints = false;
            this.accountingDataset1.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // aRTradeRegisterViewTableAdapter
            // 
            this.aRTradeRegisterViewTableAdapter.ClearBeforeFill = true;
            // 
            // topMarginBand1
            // 
            this.topMarginBand1.HeightF = 50F;
            this.topMarginBand1.Name = "topMarginBand1";
            // 
            // bottomMarginBand1
            // 
            this.bottomMarginBand1.HeightF = 25F;
            this.bottomMarginBand1.Name = "bottomMarginBand1";
            // 
            // SubBand1
            // 
            this.SubBand1.Controls.AddRange(new DevExpress.XtraReports.UI.XRControl[] {
            this.TextPreparedBy,
            this.TextCheckBy});
            this.SubBand1.HeightF = 38.04156F;
            this.SubBand1.Name = "SubBand1";
            // 
            // SubBand2
            // 
            this.SubBand2.Controls.AddRange(new DevExpress.XtraReports.UI.XRControl[] {
            this.xrPictureBoxCheckedBy,
            this.xrPictureBoxPreparedBy});
            this.SubBand2.HeightF = 62.6667F;
            this.SubBand2.Name = "SubBand2";
            // 
            // SubBand3
            // 
            this.SubBand3.Controls.AddRange(new DevExpress.XtraReports.UI.XRControl[] {
            this.TextCheckedByName,
            this.txtPreparedBy});
            this.SubBand3.Name = "SubBand3";
            // 
            // TextPreparedBy
            // 
            this.TextPreparedBy.BackColor = System.Drawing.Color.Transparent;
            this.TextPreparedBy.BorderColor = System.Drawing.Color.Transparent;
            this.TextPreparedBy.Borders = DevExpress.XtraPrinting.BorderSide.None;
            this.TextPreparedBy.BorderWidth = 1F;
            this.TextPreparedBy.CanGrow = false;
            this.TextPreparedBy.Font = new DevExpress.Drawing.DXFont("Arial", 9.75F, DevExpress.Drawing.DXFontStyle.Regular, DevExpress.Drawing.DXGraphicsUnit.Point, new DevExpress.Drawing.DXFontAdditionalProperty[] {new DevExpress.Drawing.DXFontAdditionalProperty("GdiCharSet", ((byte)(0)))});
            this.TextPreparedBy.ForeColor = System.Drawing.Color.Black;
            this.TextPreparedBy.LocationFloat = new DevExpress.Utils.PointFloat(10.625F, 9.166686F);
            this.TextPreparedBy.Name = "TextPreparedBy";
            this.TextPreparedBy.Padding = new DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100F);
            this.TextPreparedBy.SizeF = new System.Drawing.SizeF(92.91669F, 17.22222F);
            this.TextPreparedBy.StylePriority.UseBorderColor = false;
            this.TextPreparedBy.StylePriority.UseFont = false;
            this.TextPreparedBy.Text = "Prepared by :";
            this.TextPreparedBy.TextAlignment = DevExpress.XtraPrinting.TextAlignment.TopLeft;
            // 
            // TextCheckBy
            // 
            this.TextCheckBy.BackColor = System.Drawing.Color.Transparent;
            this.TextCheckBy.BorderColor = System.Drawing.Color.Transparent;
            this.TextCheckBy.Borders = DevExpress.XtraPrinting.BorderSide.None;
            this.TextCheckBy.BorderWidth = 1F;
            this.TextCheckBy.CanGrow = false;
            this.TextCheckBy.Font = new DevExpress.Drawing.DXFont("Arial", 9.75F, DevExpress.Drawing.DXFontStyle.Regular, DevExpress.Drawing.DXGraphicsUnit.Point, new DevExpress.Drawing.DXFontAdditionalProperty[] {new DevExpress.Drawing.DXFontAdditionalProperty("GdiCharSet", ((byte)(0)))});
            this.TextCheckBy.ForeColor = System.Drawing.Color.Black;
            this.TextCheckBy.LocationFloat = new DevExpress.Utils.PointFloat(284.3751F, 10.00001F);
            this.TextCheckBy.Name = "TextCheckBy";
            this.TextCheckBy.Padding = new DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100F);
            this.TextCheckBy.SizeF = new System.Drawing.SizeF(97.5F, 16.38889F);
            this.TextCheckBy.StylePriority.UseBorderColor = false;
            this.TextCheckBy.StylePriority.UseFont = false;
            this.TextCheckBy.Text = "Checked by :";
            this.TextCheckBy.TextAlignment = DevExpress.XtraPrinting.TextAlignment.TopLeft;
            this.TextCheckBy.Visible = false;
            // 
            // xrPictureBoxCheckedBy
            // 
            this.xrPictureBoxCheckedBy.Borders = DevExpress.XtraPrinting.BorderSide.None;
            this.xrPictureBoxCheckedBy.ImageAlignment = DevExpress.XtraPrinting.ImageAlignment.BottomCenter;
            this.xrPictureBoxCheckedBy.LocationFloat = new DevExpress.Utils.PointFloat(284.3751F, 5.375036F);
            this.xrPictureBoxCheckedBy.Name = "xrPictureBoxCheckedBy";
            this.xrPictureBoxCheckedBy.SizeF = new System.Drawing.SizeF(166.6666F, 54.91645F);
            this.xrPictureBoxCheckedBy.Sizing = DevExpress.XtraPrinting.ImageSizeMode.Squeeze;
            this.xrPictureBoxCheckedBy.StylePriority.UseBorders = false;
            this.xrPictureBoxCheckedBy.BeforePrint += new DevExpress.XtraReports.UI.BeforePrintEventHandler(this.xrPictureBoxCheckedBy_BeforePrint);
            // 
            // xrPictureBoxPreparedBy
            // 
            this.xrPictureBoxPreparedBy.Borders = DevExpress.XtraPrinting.BorderSide.None;
            this.xrPictureBoxPreparedBy.ImageAlignment = DevExpress.XtraPrinting.ImageAlignment.BottomCenter;
            this.xrPictureBoxPreparedBy.LocationFloat = new DevExpress.Utils.PointFloat(10.625F, 5.375036F);
            this.xrPictureBoxPreparedBy.Name = "xrPictureBoxPreparedBy";
            this.xrPictureBoxPreparedBy.SizeF = new System.Drawing.SizeF(159.0277F, 54.91645F);
            this.xrPictureBoxPreparedBy.Sizing = DevExpress.XtraPrinting.ImageSizeMode.Squeeze;
            this.xrPictureBoxPreparedBy.StylePriority.UseBorders = false;
            this.xrPictureBoxPreparedBy.BeforePrint += new DevExpress.XtraReports.UI.BeforePrintEventHandler(this.xrPictureBoxPreparedBy_BeforePrint);
            // 
            // TextCheckedByName
            // 
            this.TextCheckedByName.BackColor = System.Drawing.Color.Transparent;
            this.TextCheckedByName.BorderColor = System.Drawing.Color.Black;
            this.TextCheckedByName.Borders = DevExpress.XtraPrinting.BorderSide.Top;
            this.TextCheckedByName.BorderWidth = 1F;
            this.TextCheckedByName.Font = new DevExpress.Drawing.DXFont("Verdana", 9.75F, DevExpress.Drawing.DXFontStyle.Bold, DevExpress.Drawing.DXGraphicsUnit.Point, new DevExpress.Drawing.DXFontAdditionalProperty[] {new DevExpress.Drawing.DXFontAdditionalProperty("GdiCharSet", ((byte)(0)))});
            this.TextCheckedByName.ForeColor = System.Drawing.Color.Black;
            this.TextCheckedByName.LocationFloat = new DevExpress.Utils.PointFloat(284.3751F, 9.999974F);
            this.TextCheckedByName.Name = "TextCheckedByName";
            this.TextCheckedByName.Padding = new DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100F);
            this.TextCheckedByName.SizeF = new System.Drawing.SizeF(284.375F, 16.66667F);
            this.TextCheckedByName.StylePriority.UseBorders = false;
            this.TextCheckedByName.StylePriority.UseFont = false;
            this.TextCheckedByName.StylePriority.UseTextAlignment = false;
            this.TextCheckedByName.TextAlignment = DevExpress.XtraPrinting.TextAlignment.TopCenter;
            this.TextCheckedByName.Visible = false;
            // 
            // txtPreparedBy
            // 
            this.txtPreparedBy.BackColor = System.Drawing.Color.Transparent;
            this.txtPreparedBy.BorderColor = System.Drawing.Color.Black;
            this.txtPreparedBy.Borders = DevExpress.XtraPrinting.BorderSide.Top;
            this.txtPreparedBy.BorderWidth = 1F;
            this.txtPreparedBy.Font = new DevExpress.Drawing.DXFont("Verdana", 9.75F, DevExpress.Drawing.DXFontStyle.Bold, DevExpress.Drawing.DXGraphicsUnit.Point, new DevExpress.Drawing.DXFontAdditionalProperty[] {new DevExpress.Drawing.DXFontAdditionalProperty("GdiCharSet", ((byte)(0)))});
            this.txtPreparedBy.ForeColor = System.Drawing.Color.Black;
            this.txtPreparedBy.LocationFloat = new DevExpress.Utils.PointFloat(10.625F, 9.999974F);
            this.txtPreparedBy.Name = "txtPreparedBy";
            this.txtPreparedBy.Padding = new DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100F);
            this.txtPreparedBy.SizeF = new System.Drawing.SizeF(230.139F, 16.66667F);
            this.txtPreparedBy.StylePriority.UseBorders = false;
            this.txtPreparedBy.StylePriority.UseFont = false;
            this.txtPreparedBy.StylePriority.UseTextAlignment = false;
            this.txtPreparedBy.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleCenter;
            // 
            // xrPageInfo1
            // 
            this.xrPageInfo1.Font = new DevExpress.Drawing.DXFont("Times New Roman", 12F, DevExpress.Drawing.DXFontStyle.Bold, DevExpress.Drawing.DXGraphicsUnit.Point, new DevExpress.Drawing.DXFontAdditionalProperty[] {new DevExpress.Drawing.DXFontAdditionalProperty("GdiCharSet", ((byte)(0)))});
            this.xrPageInfo1.LocationFloat = new DevExpress.Utils.PointFloat(654.1667F, 0F);
            this.xrPageInfo1.Name = "xrPageInfo1";
            this.xrPageInfo1.Padding = new DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 96F);
            this.xrPageInfo1.SizeF = new System.Drawing.SizeF(134.3751F, 23F);
            this.xrPageInfo1.StylePriority.UseFont = false;
            this.xrPageInfo1.StylePriority.UseTextAlignment = false;
            this.xrPageInfo1.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleRight;
            this.xrPageInfo1.TextFormatString = "Page {0}";
            // 
            // xrPageInfo2
            // 
            this.xrPageInfo2.Font = new DevExpress.Drawing.DXFont("Arial Narrow", 9.75F, DevExpress.Drawing.DXFontStyle.Regular, DevExpress.Drawing.DXGraphicsUnit.Point, new DevExpress.Drawing.DXFontAdditionalProperty[] {new DevExpress.Drawing.DXFontAdditionalProperty("GdiCharSet", ((byte)(0)))});
            this.xrPageInfo2.LocationFloat = new DevExpress.Utils.PointFloat(441.6667F, 0F);
            this.xrPageInfo2.Name = "xrPageInfo2";
            this.xrPageInfo2.Padding = new DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 96F);
            this.xrPageInfo2.PageInfo = DevExpress.XtraPrinting.PageInfo.DateTime;
            this.xrPageInfo2.SizeF = new System.Drawing.SizeF(176.25F, 23F);
            this.xrPageInfo2.StylePriority.UseFont = false;
            this.xrPageInfo2.TextFormatString = "{0:MM/dd/yyyy h:mm tt}";
            // 
            // XtraReportIncomeStatement
            // 
            this.Bands.AddRange(new DevExpress.XtraReports.UI.Band[] {
            this.detailBand1,
            this.groupHeaderBand1,
            this.groupFooterBand1,
            this.reportHeaderBand1,
            this.pageHeaderBand1,
            this.reportFooterBand1,
            this.pageFooterBand1,
            this.topMarginBand1,
            this.bottomMarginBand1});
            this.CalculatedFields.AddRange(new DevExpress.XtraReports.UI.CalculatedField[] {
            this.EndingBalance,
            this.NetIncomeLoss,
            this.TotalIncome,
            this.TotalExpenses});
            this.ComponentStorage.AddRange(new System.ComponentModel.IComponent[] {
            this.accountingDataset1});
            this.DataMember = "TrialBalanceDetailSummary";
            this.DataSource = this.accountingDataset1;
            this.Margins = new DevExpress.Drawing.DXMargins(30, 30, 50, 25);
            this.ScriptsSource = "\r\nprivate void EndingBalance_GetValue(object sender, DevExpress.XtraReports.UI.Ge" +
    "tValueEventArgs e) {\r\n\r\n}\r\n";
            this.StyleSheetPath = "";
            this.Version = "19.2";
            ((System.ComponentModel.ISupportInitialize)(this.accountingDataset1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this)).EndInit();

        }

        #endregion

        private DevExpress.XtraReports.UI.DetailBand detailBand1;
        private DevExpress.XtraReports.UI.XRLabel Text4;
        private DevExpress.XtraReports.UI.XRLabel EndingBalance_1;
        private DevExpress.XtraReports.UI.GroupHeaderBand groupHeaderBand1;
        private DevExpress.XtraReports.UI.XRLabel GroupNameAccountFamilyName1;
        private DevExpress.XtraReports.UI.GroupFooterBand groupFooterBand1;
        private DevExpress.XtraReports.UI.XRLabel SumofEndingBalance2;
        private DevExpress.XtraReports.UI.XRLabel Text6;
        private DevExpress.XtraReports.UI.ReportHeaderBand reportHeaderBand1;
        private DevExpress.XtraReports.UI.SubBand Section1;
        private DevExpress.XtraReports.UI.XRLabel Text7;
        private DevExpress.XtraReports.UI.XRLabel Text8;
        private DevExpress.XtraReports.UI.XRLabel Text1;
        private DevExpress.XtraReports.UI.SubBand ReportHeaderSection1;
        private DevExpress.XtraReports.UI.XRLabel TextPeriod;
        private DevExpress.XtraReports.UI.PageHeaderBand pageHeaderBand1;
        private DevExpress.XtraReports.UI.XRLabel Text11;
        private DevExpress.XtraReports.UI.XRLine Line1;
        private DevExpress.XtraReports.UI.XRLine Line3;
        private DevExpress.XtraReports.UI.XRLabel Text2;
        private DevExpress.XtraReports.UI.ReportFooterBand reportFooterBand1;
        private DevExpress.XtraReports.UI.XRLine Line2;
        private DevExpress.XtraReports.UI.XRLabel TextNetIncomeOrLoss;
        private DevExpress.XtraReports.UI.PageFooterBand pageFooterBand1;
        private DevExpress.XtraReports.UI.XRLabel Text12;
        private DevExpress.XtraReports.UI.XRLabel Text13;
        private DevExpress.XtraReports.UI.CalculatedField EndingBalance;
        private DevExpress.XtraReports.UI.CalculatedField NetIncomeLoss;
        private DevExpress.XtraReports.UI.CalculatedField TotalIncome;
        private DevExpress.XtraReports.UI.CalculatedField TotalExpenses;
        private Enterprise.Reports.AccountingDataset accountingDataset1;
        private Enterprise.Reports.AccountingDatasetTableAdapters.ARTradeRegisterViewTableAdapter aRTradeRegisterViewTableAdapter;
        private DevExpress.XtraReports.UI.TopMarginBand topMarginBand1;
        private DevExpress.XtraReports.UI.BottomMarginBand bottomMarginBand1;
        private DevExpress.XtraReports.UI.XRPictureBox xrPictureBox1;
        private DevExpress.XtraReports.UI.XRLabel xrLabel1;
        private DevExpress.XtraReports.UI.XRLabel xrLabelNetIncome;
        private DevExpress.XtraReports.UI.SubBand SubBand1;
        private DevExpress.XtraReports.UI.SubBand SubBand2;
        private DevExpress.XtraReports.UI.SubBand SubBand3;
        private DevExpress.XtraReports.UI.XRLabel TextPreparedBy;
        private DevExpress.XtraReports.UI.XRLabel TextCheckBy;
        private DevExpress.XtraReports.UI.XRPictureBox xrPictureBoxCheckedBy;
        private DevExpress.XtraReports.UI.XRPictureBox xrPictureBoxPreparedBy;
        private DevExpress.XtraReports.UI.XRLabel TextCheckedByName;
        private DevExpress.XtraReports.UI.XRLabel txtPreparedBy;
        private DevExpress.XtraReports.UI.XRPageInfo xrPageInfo2;
        private DevExpress.XtraReports.UI.XRPageInfo xrPageInfo1;
    }
}
