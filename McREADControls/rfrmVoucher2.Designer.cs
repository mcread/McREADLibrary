namespace Enterprise.Controls
{
    partial class rfrmVoucher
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

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            DevExpress.XtraPrinting.Drawing.Watermark watermark3 = new DevExpress.XtraPrinting.Drawing.Watermark();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(rfrmVoucher));
            this.layoutControl1 = new DevExpress.XtraLayout.LayoutControl();
            this.splitContainerControl1 = new DevExpress.XtraEditors.SplitContainerControl();
            this.xctlVoucherHeader1 = new Enterprise.Controls.xctlVoucherHeader();
            this.splitContainerControl2 = new DevExpress.XtraEditors.SplitContainerControl();
            this.xctlAccountDetails1 = new Enterprise.Controls.xctlAccountDetails();
            this.layoutControl2 = new DevExpress.XtraLayout.LayoutControl();
            this.xctlCVFooter1 = new Enterprise.Controls.xctlCheckInfo();
            this.layoutControlGroupCheckInfo = new DevExpress.XtraLayout.LayoutControlGroup();
            this.layoutControlItem1 = new DevExpress.XtraLayout.LayoutControlItem();
            this.layoutControlGroup1 = new DevExpress.XtraLayout.LayoutControlGroup();
            this.layoutControlItem4 = new DevExpress.XtraLayout.LayoutControlItem();
            ((System.ComponentModel.ISupportInitialize)(this.defaultBarAndDockingController1.Controller)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.printingSystem1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.ribbonControl1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.barAndDockingController1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControl1)).BeginInit();
            this.layoutControl1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainerControl1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainerControl1.Panel1)).BeginInit();
            this.splitContainerControl1.Panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainerControl1.Panel2)).BeginInit();
            this.splitContainerControl1.Panel2.SuspendLayout();
            this.splitContainerControl1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainerControl2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainerControl2.Panel1)).BeginInit();
            this.splitContainerControl2.Panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainerControl2.Panel2)).BeginInit();
            this.splitContainerControl2.Panel2.SuspendLayout();
            this.splitContainerControl2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControl2)).BeginInit();
            this.layoutControl2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlGroupCheckInfo)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlGroup1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem4)).BeginInit();
            this.SuspendLayout();
            // 
            // ribbonStatusBar1
            // 
            this.ribbonStatusBar1.Location = new System.Drawing.Point(0, 587);
            this.ribbonStatusBar1.Size = new System.Drawing.Size(1384, 34);
            // 
            // defaultBarAndDockingController1
            // 
            this.defaultBarAndDockingController1.Controller.LookAndFeel.Style = DevExpress.LookAndFeel.LookAndFeelStyle.Flat;
            this.defaultBarAndDockingController1.Controller.LookAndFeel.UseDefaultLookAndFeel = false;
            this.defaultBarAndDockingController1.Controller.LookAndFeel.UseWindowsXPTheme = true;
            // 
            // printingSystem1
            // 
            watermark3.Id = "Watermark1";
            watermark3.Text = "MCREAD";
            this.printingSystem1.Watermarks.AddRange(new DevExpress.XtraPrinting.Drawing.Watermark[] {
            watermark3});
            // 
            // iPrint
            // 
            this.iPrint.ImageOptions.LargeImage = ((System.Drawing.Image)(resources.GetObject("iPrint.ImageOptions.LargeImage")));
            // 
            // iPrintPreview
            // 
            this.iPrintPreview.ImageOptions.LargeImage = ((System.Drawing.Image)(resources.GetObject("iPrintPreview.ImageOptions.LargeImage")));
            // 
            // iNew
            // 
            this.iNew.ImageOptions.LargeImage = ((System.Drawing.Image)(resources.GetObject("iNew.ImageOptions.LargeImage")));
            // 
            // iSave
            // 
            this.iSave.ImageOptions.LargeImage = ((System.Drawing.Image)(resources.GetObject("iSave.ImageOptions.LargeImage")));
            // 
            // iClose
            // 
            this.iClose.ImageOptions.LargeImage = ((System.Drawing.Image)(resources.GetObject("iClose.ImageOptions.LargeImage")));
            // 
            // iSaveToXML
            // 
            this.iSaveToXML.ImageOptions.Image = ((System.Drawing.Image)(resources.GetObject("iSaveToXML.ImageOptions.Image")));
            // 
            // iRestoreLayout
            // 
            this.iRestoreLayout.ImageOptions.Image = ((System.Drawing.Image)(resources.GetObject("iRestoreLayout.ImageOptions.Image")));
            // 
            // iRefresh
            // 
            this.iRefresh.ImageOptions.Image = ((System.Drawing.Image)(resources.GetObject("iRefresh.ImageOptions.Image")));
            this.iRefresh.ImageOptions.LargeImage = ((System.Drawing.Image)(resources.GetObject("iRefresh.ImageOptions.LargeImage")));
            // 
            // ribbonControl1
            // 
            this.ribbonControl1.ExpandCollapseItem.Id = 0;
            this.ribbonControl1.Size = new System.Drawing.Size(1384, 193);
            // 
            // barAndDockingController1
            // 
            this.barAndDockingController1.PropertiesBar.AllowLinkLighting = false;
            // 
            // layoutControl1
            // 
            this.layoutControl1.Controls.Add(this.splitContainerControl1);
            this.layoutControl1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.layoutControl1.Location = new System.Drawing.Point(0, 193);
            this.layoutControl1.Name = "layoutControl1";
            this.layoutControl1.OptionsCustomizationForm.DesignTimeCustomizationFormPositionAndSize = new System.Drawing.Rectangle(-1520, -118, 250, 350);
            this.layoutControl1.Root = this.layoutControlGroup1;
            this.layoutControl1.Size = new System.Drawing.Size(1384, 394);
            this.layoutControl1.TabIndex = 0;
            this.layoutControl1.Text = "layoutControl1";
            // 
            // splitContainerControl1
            // 
            this.splitContainerControl1.Horizontal = false;
            this.splitContainerControl1.Location = new System.Drawing.Point(12, 12);
            this.splitContainerControl1.Name = "splitContainerControl1";
            // 
            // splitContainerControl1.Panel1
            // 
            this.splitContainerControl1.Panel1.Controls.Add(this.xctlVoucherHeader1);
            this.splitContainerControl1.Panel1.Text = "PanelCVHeader";
            // 
            // splitContainerControl1.Panel2
            // 
            this.splitContainerControl1.Panel2.Controls.Add(this.splitContainerControl2);
            this.splitContainerControl1.Panel2.Text = "Panel2";
            this.splitContainerControl1.Size = new System.Drawing.Size(1360, 370);
            this.splitContainerControl1.SplitterPosition = 159;
            this.splitContainerControl1.TabIndex = 7;
            this.splitContainerControl1.Text = "splitContainerControl1";
            // 
            // xctlVoucherHeader1
            // 
            this.xctlVoucherHeader1.Branch = null;
            this.xctlVoucherHeader1.BranchId = null;
            this.xctlVoucherHeader1.BranchIdColumn = null;
            this.xctlVoucherHeader1.ClientId = null;
            this.xctlVoucherHeader1.Company = null;
            this.xctlVoucherHeader1.CompanyAccountingSetup = null;
            this.xctlVoucherHeader1.Contact = null;
            this.xctlVoucherHeader1.ContactId = null;
            this.xctlVoucherHeader1.CostCenterId = null;
            this.xctlVoucherHeader1.Customer = null;
            this.xctlVoucherHeader1.CustomerId = null;
            this.xctlVoucherHeader1.DateColumn = null;
            this.xctlVoucherHeader1.DocCode = "CV";
            this.xctlVoucherHeader1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.xctlVoucherHeader1.DocNo = null;
            this.xctlVoucherHeader1.DocReference = null;
            this.xctlVoucherHeader1.docType = null;
            this.xctlVoucherHeader1.DocumentId = null;
            this.xctlVoucherHeader1.EndDate = new System.DateTime(((long)(0)));
            this.xctlVoucherHeader1.hostBranchId = null;
            this.xctlVoucherHeader1.IsAccountInitialization = false;
            this.xctlVoucherHeader1.IsDefaultNameClassSet = false;
            this.xctlVoucherHeader1.IsEditMode = false;
            this.xctlVoucherHeader1.IsInCustomization = false;
            this.xctlVoucherHeader1.IsRestoreFromCommon = false;
            this.xctlVoucherHeader1.IsSaveToCommon = false;
            this.xctlVoucherHeader1.JournalHeader = null;
            this.xctlVoucherHeader1.Location = new System.Drawing.Point(0, 0);
            this.xctlVoucherHeader1.Member = null;
            this.xctlVoucherHeader1.MemberId = null;
            this.xctlVoucherHeader1.Name = "xctlVoucherHeader1";
            this.xctlVoucherHeader1.ParentFormName = null;
            this.xctlVoucherHeader1.Particulars = null;
            this.xctlVoucherHeader1.Personnel = null;
            this.xctlVoucherHeader1.PersonnelId = null;
            this.xctlVoucherHeader1.Provider = null;
            this.xctlVoucherHeader1.ProviderId = null;
            this.xctlVoucherHeader1.SelectedHostBranchIds = null;
            this.xctlVoucherHeader1.Size = new System.Drawing.Size(1360, 159);
            this.xctlVoucherHeader1.StartDate = new System.DateTime(((long)(0)));
            this.xctlVoucherHeader1.strAND = null;
            this.xctlVoucherHeader1.strRange = null;
            this.xctlVoucherHeader1.strWhere = null;
            this.xctlVoucherHeader1.SubsidiaryAccount = null;
            this.xctlVoucherHeader1.SubsidiaryAccountId = null;
            this.xctlVoucherHeader1.TabIndex = 4;
            this.xctlVoucherHeader1.TotalAmount = 0D;
            this.xctlVoucherHeader1.TransactionDate = new System.DateTime(2013, 4, 18, 10, 46, 11, 725);
            this.xctlVoucherHeader1.TransactionId = null;
            this.xctlVoucherHeader1.VoucherHeader = null;
            this.xctlVoucherHeader1.VoucherHeaderName = null;
            this.xctlVoucherHeader1.VoucherId = null;
            this.xctlVoucherHeader1.XML_LayoutPath = null;
            this.xctlVoucherHeader1.OnCustomerSelectedEvent += new Enterprise.Controls.xctlVoucherHeader.OnCustomerSelectedEventHandler(this.xctlVoucherHeader1_OnCustomerSelectedEvent);
            this.xctlVoucherHeader1.OnContactSelectedEvent += new Enterprise.Controls.xctlVoucherHeader.OnContactSelectedEventHandler(this.xctlVoucherHeader1_OnContactSelectedEvent);
            this.xctlVoucherHeader1.OnPersonnelSelectedEvent += new Enterprise.Controls.xctlVoucherHeader.OnPersonnelSelectedEventHandler(this.xctlVoucherHeader1_OnPersonnelSelectedEvent);
            this.xctlVoucherHeader1.OnProviderSelectedEvent += new Enterprise.Controls.xctlVoucherHeader.OnProviderSelectedEventHandler(this.xctlVoucherHeader1_OnProviderSelectedEvent);
            this.xctlVoucherHeader1.OnVoucherIdSelectedEvent += new Enterprise.Controls.xctlVoucherHeader.OnVoucherIdSelectedEventHandler(this.xctlVoucherHeader1_OnVoucherIdSelectedEvent);
            this.xctlVoucherHeader1.Load += new System.EventHandler(this.xctlVoucherHeader1_Load);
            // 
            // splitContainerControl2
            // 
            this.splitContainerControl2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitContainerControl2.Horizontal = false;
            this.splitContainerControl2.Location = new System.Drawing.Point(0, 0);
            this.splitContainerControl2.Name = "splitContainerControl2";
            // 
            // splitContainerControl2.Panel1
            // 
            this.splitContainerControl2.Panel1.Controls.Add(this.xctlAccountDetails1);
            this.splitContainerControl2.Panel1.Text = "PanelAccountDetails";
            // 
            // splitContainerControl2.Panel2
            // 
            this.splitContainerControl2.Panel2.Controls.Add(this.layoutControl2);
            this.splitContainerControl2.Panel2.ShowCaption = true;
            this.splitContainerControl2.Panel2.Text = "PanelCVFooter";
            this.splitContainerControl2.Size = new System.Drawing.Size(1360, 202);
            this.splitContainerControl2.SplitterPosition = 147;
            this.splitContainerControl2.TabIndex = 6;
            this.splitContainerControl2.Text = "splitContainerControl2";
            // 
            // xctlAccountDetails1
            // 
            this.xctlAccountDetails1.AccountingSetup = null;
            this.xctlAccountDetails1.apConfig = null;
            this.xctlAccountDetails1.arConfig = null;
            this.xctlAccountDetails1.bank = null;
            this.xctlAccountDetails1.CashAmount = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.xctlAccountDetails1.CheckAmount = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.xctlAccountDetails1.DocCode = null;
            this.xctlAccountDetails1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.xctlAccountDetails1.IsByPassCashRegister = false;
            this.xctlAccountDetails1.IsCheckTransaction = false;
            this.xctlAccountDetails1.IsFundTransfer = false;
            this.xctlAccountDetails1.LastAccountIsExpense = false;
            this.xctlAccountDetails1.Location = new System.Drawing.Point(0, 0);
            this.xctlAccountDetails1.LookUpSession = null;
            this.xctlAccountDetails1.Margin = new System.Windows.Forms.Padding(5, 5, 5, 5);
            this.xctlAccountDetails1.Name = "xctlAccountDetails1";
            this.xctlAccountDetails1.Size = new System.Drawing.Size(1360, 147);
            this.xctlAccountDetails1.TabIndex = 5;
            this.xctlAccountDetails1.TotalAmount = 0D;
            this.xctlAccountDetails1.OnVoucherDetailSavedEvent += new Enterprise.Controls.xctlAccountDetails.OnVoucherDetailSavedEventHandler(this.xctlAccountDetails21_OnVoucherDetailSavedEvent);
            this.xctlAccountDetails1.OnCheckIssuanceDisabledEvent += new Enterprise.Controls.xctlAccountDetails.OnCheckIssuanceDisabledEventHandler(this.xctlAccountDetails21_OnCheckIssuanceDisabledEvent);
            this.xctlAccountDetails1.OnCheckIssuanceEnabledEvent += new Enterprise.Controls.xctlAccountDetails.OnCheckIssuanceEnabledEventHandler(this.xctlAccountDetails21_OnCheckIssuanceEnabledEvent);
            this.xctlAccountDetails1.OnBothSidesBalancedUpdatedEvent += new Enterprise.Controls.xctlAccountDetails.OnBothSidesBalancedUpdatedEventHandler(this.xctlAccountDetails21_OnBothSidesBalancedUpdatedEvent);
            this.xctlAccountDetails1.OnBothSidesNotBalancedUpdatedEvent += new Enterprise.Controls.xctlAccountDetails.OnBothSidesNotBalancedUpdatedEventHandler(this.xctlAccountDetails21_OnBothSidesNotBalancedUpdatedEvent);
            // 
            // layoutControl2
            // 
            this.layoutControl2.Controls.Add(this.xctlCVFooter1);
            this.layoutControl2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.layoutControl2.Location = new System.Drawing.Point(0, 0);
            this.layoutControl2.Name = "layoutControl2";
            this.layoutControl2.Root = this.layoutControlGroupCheckInfo;
            this.layoutControl2.Size = new System.Drawing.Size(1360, 46);
            this.layoutControl2.TabIndex = 7;
            this.layoutControl2.Text = "layoutControl2";
            // 
            // xctlCVFooter1
            // 
            this.xctlCVFooter1.AccountId = 0;
            this.xctlCVFooter1.Bank = null;
            this.xctlCVFooter1.BankId = 0;
            this.xctlCVFooter1.CashMovement = null;
            this.xctlCVFooter1.Check = null;
            this.xctlCVFooter1.CheckAmount = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.xctlCVFooter1.CheckDate = new System.DateTime(((long)(0)));
            this.xctlCVFooter1.CheckDocInfo = null;
            this.xctlCVFooter1.CheckNo = null;
            this.xctlCVFooter1.CheckVoucher = null;
            this.xctlCVFooter1.ContactId = 0;
            this.xctlCVFooter1.CustomerId = 0;
            this.xctlCVFooter1.DateCredited = new System.DateTime(((long)(0)));
            this.xctlCVFooter1.DocCode = "CV";
            this.xctlCVFooter1.DocNo = null;
            this.xctlCVFooter1.DocumentId = 0;
            this.xctlCVFooter1.IsButtonClicked = false;
            this.xctlCVFooter1.IsEditMode = false;
            this.xctlCVFooter1.Location = new System.Drawing.Point(12, 42);
            this.xctlCVFooter1.Name = "xctlCVFooter1";
            this.xctlCVFooter1.Payee = null;
            this.xctlCVFooter1.PayingBank = null;
            this.xctlCVFooter1.PersonnelId = 0;
            this.xctlCVFooter1.ProviderId = 0;
            this.xctlCVFooter1.Size = new System.Drawing.Size(1310, 121);
            this.xctlCVFooter1.TabIndex = 6;
            this.xctlCVFooter1.TransactionId = 0;
            this.xctlCVFooter1.VoucherDetailId = 0;
            this.xctlCVFooter1.VoucherHeaderName = null;
            this.xctlCVFooter1.VoucherId = 0;
            this.xctlCVFooter1.OnCheckSavedEvent += new Enterprise.Controls.xctlCheckInfo.OnCheckSavedEventHandler(this.xctlCVFooter1_OnCheckSavedEvent);
            // 
            // layoutControlGroupCheckInfo
            // 
            this.layoutControlGroupCheckInfo.CustomizationFormText = "layoutControlGroup2";
            this.layoutControlGroupCheckInfo.EnableIndentsWithoutBorders = DevExpress.Utils.DefaultBoolean.True;
            this.layoutControlGroupCheckInfo.ExpandButtonMode = DevExpress.Utils.Controls.ExpandButtonMode.Inverted;
            this.layoutControlGroupCheckInfo.ExpandButtonVisible = true;
            this.layoutControlGroupCheckInfo.HeaderButtonsLocation = DevExpress.Utils.GroupElementLocation.BeforeText;
            this.layoutControlGroupCheckInfo.Items.AddRange(new DevExpress.XtraLayout.BaseLayoutItem[] {
            this.layoutControlItem1});
            this.layoutControlGroupCheckInfo.Name = "layoutControlGroupCheckInfo";
            this.layoutControlGroupCheckInfo.OptionsItemText.TextToControlDistance = 5;
            this.layoutControlGroupCheckInfo.Size = new System.Drawing.Size(1334, 175);
            this.layoutControlGroupCheckInfo.Text = "Check Details";
            this.layoutControlGroupCheckInfo.Showing += new System.EventHandler(this.layoutControlGroupCheckInfo_Showing);
            this.layoutControlGroupCheckInfo.Hiding += new System.EventHandler(this.layoutControlGroupCheckInfo_Hiding);
            // 
            // layoutControlItem1
            // 
            this.layoutControlItem1.Control = this.xctlCVFooter1;
            this.layoutControlItem1.CustomizationFormText = "layoutControlItem1";
            this.layoutControlItem1.Location = new System.Drawing.Point(0, 0);
            this.layoutControlItem1.Name = "layoutControlItem1";
            this.layoutControlItem1.Size = new System.Drawing.Size(1314, 125);
            this.layoutControlItem1.TextVisible = false;
            // 
            // layoutControlGroup1
            // 
            this.layoutControlGroup1.CustomizationFormText = "layoutControlGroup1";
            this.layoutControlGroup1.EnableIndentsWithoutBorders = DevExpress.Utils.DefaultBoolean.True;
            this.layoutControlGroup1.GroupBordersVisible = false;
            this.layoutControlGroup1.Items.AddRange(new DevExpress.XtraLayout.BaseLayoutItem[] {
            this.layoutControlItem4});
            this.layoutControlGroup1.Name = "layoutControlGroup1";
            this.layoutControlGroup1.OptionsItemText.TextToControlDistance = 5;
            this.layoutControlGroup1.Size = new System.Drawing.Size(1384, 394);
            this.layoutControlGroup1.TextVisible = false;
            // 
            // layoutControlItem4
            // 
            this.layoutControlItem4.Control = this.splitContainerControl1;
            this.layoutControlItem4.CustomizationFormText = "layoutControlItem4";
            this.layoutControlItem4.Location = new System.Drawing.Point(0, 0);
            this.layoutControlItem4.Name = "layoutControlItem4";
            this.layoutControlItem4.Size = new System.Drawing.Size(1364, 374);
            this.layoutControlItem4.TextVisible = false;
            // 
            // rfrmVoucher
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1384, 621);
            this.Controls.Add(this.layoutControl1);
            this.Name = "rfrmVoucher";
            this.Text = "Voucher";
            this.OnSaveActivatedEvent += new McREAD.Utilities.rfrmGridBaseForm.OnSaveActivatedEventHandler(this.rfrmVoucher_OnSaveActivatedEvent);
            this.Load += new System.EventHandler(this.xfrmVoucher_Load);
            this.Controls.SetChildIndex(this.ribbonStatusBar1, 0);
            this.Controls.SetChildIndex(this.ribbonControl1, 0);
            this.Controls.SetChildIndex(this.layoutControl1, 0);
            ((System.ComponentModel.ISupportInitialize)(this.defaultBarAndDockingController1.Controller)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.printingSystem1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.ribbonControl1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.barAndDockingController1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControl1)).EndInit();
            this.layoutControl1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.splitContainerControl1.Panel1)).EndInit();
            this.splitContainerControl1.Panel1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.splitContainerControl1.Panel2)).EndInit();
            this.splitContainerControl1.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.splitContainerControl1)).EndInit();
            this.splitContainerControl1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.splitContainerControl2.Panel1)).EndInit();
            this.splitContainerControl2.Panel1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.splitContainerControl2.Panel2)).EndInit();
            this.splitContainerControl2.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.splitContainerControl2)).EndInit();
            this.splitContainerControl2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.layoutControl2)).EndInit();
            this.layoutControl2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlGroupCheckInfo)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlGroup1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem4)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        public DevExpress.XtraLayout.LayoutControl layoutControl1;
        public DevExpress.XtraLayout.LayoutControlGroup layoutControlGroup1;
        private DevExpress.XtraEditors.SplitContainerControl splitContainerControl1;
        public xctlVoucherHeader xctlVoucherHeader1;
        public xctlAccountDetails xctlAccountDetails1;
        private DevExpress.XtraEditors.SplitContainerControl splitContainerControl2;
        public xctlCheckInfo xctlCVFooter1;
        private DevExpress.XtraLayout.LayoutControl layoutControl2;
        private DevExpress.XtraLayout.LayoutControlGroup layoutControlGroupCheckInfo;
        private DevExpress.XtraLayout.LayoutControlItem layoutControlItem1;
        private DevExpress.XtraLayout.LayoutControlItem layoutControlItem4;
    }
}