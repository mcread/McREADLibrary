namespace Enterprise.Controls.Dialogs
{
    partial class xfrmAR_Invoices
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(xfrmAR_Invoices));
            DevExpress.Utils.SuperToolTip superToolTip1 = new DevExpress.Utils.SuperToolTip();
            DevExpress.Utils.ToolTipItem toolTipItem1 = new DevExpress.Utils.ToolTipItem();
            this.xctlAREntry1 = new Enterprise.Controls.xctlAREntry();
            this.ribbonControl1 = new DevExpress.XtraBars.Ribbon.RibbonControl();
            this.iNewAR = new DevExpress.XtraBars.BarButtonItem();
            this.iEditAR = new DevExpress.XtraBars.BarButtonItem();
            this.iClearEntries = new DevExpress.XtraBars.BarButtonItem();
            this.iPaidAccountsOnly = new DevExpress.XtraBars.BarCheckItem();
            this.iCancelAR = new DevExpress.XtraBars.BarButtonItem();
            this.iSaveLayout = new DevExpress.XtraBars.BarButtonItem();
            this.barSubItem1 = new DevExpress.XtraBars.BarSubItem();
            this.iRestoreDefaultLayout = new DevExpress.XtraBars.BarButtonItem();
            this.ribbonPage1 = new DevExpress.XtraBars.Ribbon.RibbonPage();
            this.ribbonPageGroup1 = new DevExpress.XtraBars.Ribbon.RibbonPageGroup();
            this.panelControl1 = new DevExpress.XtraEditors.PanelControl();
            this.splitContainerControl1 = new DevExpress.XtraEditors.SplitContainerControl();
            this.splitContainerControl2 = new DevExpress.XtraEditors.SplitContainerControl();
            this.xctlCashReceiptDetails1 = new Enterprise.Controls.xctlCashReceiptDetails();
            this.splitContainerControlData = new DevExpress.XtraEditors.SplitContainerControl();
            this.gridControl1 = new Enterprise.Controls.DerivedClasses.McGridControl();
            this.contextMenuStrip1 = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.viewUnpaidAccountsToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.viewCustomerLedgerToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.xpDataViewARRegister1 = new Enterprise.Controls.InheritedControls.xpDataViewARRegister();
            this.gridView1 = new Enterprise.Controls.DerivedClasses.McGridView();
            this.colDocumentId = new Enterprise.Controls.DerivedClasses.McGridColumn();
            this.colSalesHeaderId = new Enterprise.Controls.DerivedClasses.McGridColumn();
            this.colContactId = new Enterprise.Controls.DerivedClasses.McGridColumn();
            this.colDocNo = new Enterprise.Controls.DerivedClasses.McGridColumn();
            this.colTransactionDate = new Enterprise.Controls.DerivedClasses.McGridColumn();
            this.colCustomerId = new Enterprise.Controls.DerivedClasses.McGridColumn();
            this.colCollectorId = new Enterprise.Controls.DerivedClasses.McGridColumn();
            this.colPaymentInterval = new Enterprise.Controls.DerivedClasses.McGridColumn();
            this.colDueDate = new Enterprise.Controls.DerivedClasses.McGridColumn();
            this.colAmount = new Enterprise.Controls.DerivedClasses.McGridColumn();
            this.colSalesTaxAmount = new Enterprise.Controls.DerivedClasses.McGridColumn();
            this.colSalesDiscount = new Enterprise.Controls.DerivedClasses.McGridColumn();
            this.colReference = new Enterprise.Controls.DerivedClasses.McGridColumn();
            this.colAmountPaid = new Enterprise.Controls.DerivedClasses.McGridColumn();
            this.colBalance = new Enterprise.Controls.DerivedClasses.McGridColumn();
            this.colAmountPending = new Enterprise.Controls.DerivedClasses.McGridColumn();
            this.colDateLastPaid = new Enterprise.Controls.DerivedClasses.McGridColumn();
            this.colIsCancelled = new Enterprise.Controls.DerivedClasses.McGridColumn();
            this.colAccountId = new Enterprise.Controls.DerivedClasses.McGridColumn();
            this.colCustomerName = new Enterprise.Controls.DerivedClasses.McGridColumn();
            this.colShortname = new Enterprise.Controls.DerivedClasses.McGridColumn();
            this.colCustomerReference = new Enterprise.Controls.DerivedClasses.McGridColumn();
            this.gridControl2 = new Enterprise.Controls.DerivedClasses.McGridControl();
            this.customerLedgerViewBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.gridView2 = new Enterprise.Controls.DerivedClasses.McGridView();
            this.gridColumn1 = new Enterprise.Controls.DerivedClasses.McGridColumn();
            this.colPreviousBalance = new Enterprise.Controls.DerivedClasses.McGridColumn();
            this.colDebit = new Enterprise.Controls.DerivedClasses.McGridColumn();
            this.colCredit = new Enterprise.Controls.DerivedClasses.McGridColumn();
            this.colCurrentBalance = new Enterprise.Controls.DerivedClasses.McGridColumn();
            this.colDocReference = new Enterprise.Controls.DerivedClasses.McGridColumn();
            this.colPostedBy = new Enterprise.Controls.DerivedClasses.McGridColumn();
            this.colPosted = new Enterprise.Controls.DerivedClasses.McGridColumn();
            this.colRemarks = new Enterprise.Controls.DerivedClasses.McGridColumn();
            this.colCustomerLedgerId = new Enterprise.Controls.DerivedClasses.McGridColumn();
            this.colCustomerId1 = new Enterprise.Controls.DerivedClasses.McGridColumn();
            this.colLastCustomerLedgerId = new Enterprise.Controls.DerivedClasses.McGridColumn();
            this.colDocumentId1 = new Enterprise.Controls.DerivedClasses.McGridColumn();
            this.accountsReceivableTradeBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.xpDataViewCustomerLedger = new DevExpress.Xpo.XPDataView(this.components);
            ((System.ComponentModel.ISupportInitialize)(this.barAndDockingController0)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.defaultBarAndDockingController0.Controller)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.printingSystem0)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.ribbonControl0)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.panelControl0)).BeginInit();
            this.panelControl0.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.progressBarControl0.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.ribbonControl1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.panelControl1)).BeginInit();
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
            ((System.ComponentModel.ISupportInitialize)(this.splitContainerControlData)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainerControlData.Panel1)).BeginInit();
            this.splitContainerControlData.Panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainerControlData.Panel2)).BeginInit();
            this.splitContainerControlData.Panel2.SuspendLayout();
            this.splitContainerControlData.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gridControl1)).BeginInit();
            this.contextMenuStrip1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.xpDataViewARRegister1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridView1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridControl2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.customerLedgerViewBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridView2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.accountsReceivableTradeBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.xpDataViewCustomerLedger)).BeginInit();
            this.SuspendLayout();
            // 
            // iSaveLayoutToCommon
            // 
            this.iSaveLayoutToCommon.ImageOptions.Image = ((System.Drawing.Image)(resources.GetObject("iSaveLayoutToCommon.ImageOptions.Image")));
            this.iSaveLayoutToCommon.ImageOptions.LargeImage = ((System.Drawing.Image)(resources.GetObject("iSaveLayoutToCommon.ImageOptions.LargeImage")));
            // 
            // iRestoreLayoutFromCommon
            // 
            this.iRestoreLayoutFromCommon.ImageOptions.Image = ((System.Drawing.Image)(resources.GetObject("iRestoreLayoutFromCommon.ImageOptions.Image")));
            this.iRestoreLayoutFromCommon.ImageOptions.LargeImage = ((System.Drawing.Image)(resources.GetObject("iRestoreLayoutFromCommon.ImageOptions.LargeImage")));
            // 
            // iBranchSelection
            // 
            this.iBranchSelection.ImageOptions.Image = ((System.Drawing.Image)(resources.GetObject("iBranchSelection.ImageOptions.Image")));
            this.iBranchSelection.ImageOptions.LargeImage = ((System.Drawing.Image)(resources.GetObject("iBranchSelection.ImageOptions.LargeImage")));
            // 
            // biStartingDate
            // 
            this.biStartingDate.ImageOptions.Image = ((System.Drawing.Image)(resources.GetObject("biStartingDate.ImageOptions.Image")));
            this.biStartingDate.ImageOptions.LargeImage = ((System.Drawing.Image)(resources.GetObject("biStartingDate.ImageOptions.LargeImage")));
            // 
            // biEndingDate
            // 
            this.biEndingDate.ImageOptions.Image = ((System.Drawing.Image)(resources.GetObject("biEndingDate.ImageOptions.Image")));
            this.biEndingDate.ImageOptions.LargeImage = ((System.Drawing.Image)(resources.GetObject("biEndingDate.ImageOptions.LargeImage")));
            // 
            // iSaveToXML
            // 
            this.iSaveToXML.ImageOptions.Image = ((System.Drawing.Image)(resources.GetObject("iSaveToXML.ImageOptions.Image")));
            this.iSaveToXML.ImageOptions.LargeImage = ((System.Drawing.Image)(resources.GetObject("iSaveToXML.ImageOptions.LargeImage")));
            // 
            // iRestoreLayout
            // 
            this.iRestoreLayout.ImageOptions.Image = ((System.Drawing.Image)(resources.GetObject("iRestoreLayout.ImageOptions.Image")));
            // 
            // barAndDockingController0
            // 
            this.barAndDockingController0.PropertiesBar.AllowLinkLighting = false;
            // 
            // defaultBarAndDockingController0
            // 
            this.defaultBarAndDockingController0.Controller.LookAndFeel.Style = DevExpress.LookAndFeel.LookAndFeelStyle.Flat;
            this.defaultBarAndDockingController0.Controller.LookAndFeel.UseDefaultLookAndFeel = false;
            this.defaultBarAndDockingController0.Controller.LookAndFeel.UseWindowsXPTheme = true;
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
            // iClose
            // 
            this.iClose.ImageOptions.LargeImage = ((System.Drawing.Image)(resources.GetObject("iClose.ImageOptions.LargeImage")));
            // 
            // iRefresh
            // 
            this.iRefresh.ImageOptions.Image = ((System.Drawing.Image)(resources.GetObject("iRefresh.ImageOptions.Image")));
            this.iRefresh.ImageOptions.LargeImage = ((System.Drawing.Image)(resources.GetObject("iRefresh.ImageOptions.LargeImage")));
            // 
            // bsiUtil
            // 
            this.bsiUtil.ImageOptions.Image = ((System.Drawing.Image)(resources.GetObject("bsiUtil.ImageOptions.Image")));
            this.bsiUtil.ImageOptions.LargeImage = ((System.Drawing.Image)(resources.GetObject("bsiUtil.ImageOptions.LargeImage")));
            // 
            // iDefaultLayout
            // 
            this.iDefaultLayout.ImageOptions.Image = ((System.Drawing.Image)(resources.GetObject("iDefaultLayout.ImageOptions.Image")));
            // 
            // iSave
            // 
            this.iSave.ImageOptions.LargeImage = ((System.Drawing.Image)(resources.GetObject("iSave.ImageOptions.LargeImage")));
            // 
            // iOK
            // 
            this.iOK.ImageOptions.Image = ((System.Drawing.Image)(resources.GetObject("iOK.ImageOptions.Image")));
            this.iOK.ImageOptions.LargeImage = ((System.Drawing.Image)(resources.GetObject("iOK.ImageOptions.LargeImage")));
            // 
            // iEdit
            // 
            this.iEdit.ImageOptions.Image = ((System.Drawing.Image)(resources.GetObject("iEdit.ImageOptions.Image")));
            this.iEdit.ImageOptions.LargeImage = ((System.Drawing.Image)(resources.GetObject("iEdit.ImageOptions.LargeImage")));
            // 
            // iDelete
            // 
            this.iDelete.ImageOptions.Image = ((System.Drawing.Image)(resources.GetObject("iDelete.ImageOptions.Image")));
            this.iDelete.ImageOptions.LargeImage = ((System.Drawing.Image)(resources.GetObject("iDelete.ImageOptions.LargeImage")));
            // 
            // ribbonControl0
            // 
            this.ribbonControl0.ExpandCollapseItem.Id = 0;
            this.ribbonControl0.Location = new System.Drawing.Point(0, 150);
            this.ribbonControl0.Margin = new System.Windows.Forms.Padding(4, 7, 4, 7);
            this.ribbonControl0.Size = new System.Drawing.Size(1310, 150);
            // 
            // panelControl0
            // 
            this.panelControl0.Controls.Add(this.splitContainerControl1);
            this.panelControl0.Location = new System.Drawing.Point(0, 300);
            this.panelControl0.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
            this.panelControl0.Size = new System.Drawing.Size(1310, 335);
            // 
            // ribbonStatusBar0
            // 
            this.ribbonStatusBar0.Location = new System.Drawing.Point(0, 635);
            this.ribbonStatusBar0.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
            this.ribbonStatusBar0.Size = new System.Drawing.Size(1310, 27);
            // 
            // progressBarControl0
            // 
            this.progressBarControl0.Properties.LookAndFeel.UseDefaultLookAndFeel = false;
            // 
            // xctlAREntry1
            // 
            this.xctlAREntry1.Appearance.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(192)))), ((int)(((byte)(192)))));
            this.xctlAREntry1.Appearance.Options.UseBackColor = true;
            this.xctlAREntry1.AR_Amount = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.xctlAREntry1.arConfig = null;
            this.xctlAREntry1.ARNonTradeList = null;
            this.xctlAREntry1.ARTradeList = null;
            this.xctlAREntry1.Branch = null;
            this.xctlAREntry1.BranchId = null;
            this.xctlAREntry1.Client = null;
            this.xctlAREntry1.Contact = null;
            this.xctlAREntry1.ContactId = null;
            this.xctlAREntry1.CurrentARNonTrade = null;
            this.xctlAREntry1.CurrentARTrade = null;
            this.xctlAREntry1.Customer = null;
            this.xctlAREntry1.CustomerId = 0;
            this.xctlAREntry1.CustomerReference = null;
            this.xctlAREntry1.Department = null;
            this.xctlAREntry1.DepartmentId = null;
            this.xctlAREntry1.Division = null;
            this.xctlAREntry1.DivisionId = null;
            this.xctlAREntry1.DocCode = null;
            this.xctlAREntry1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.xctlAREntry1.DocumentId = 0;
            this.xctlAREntry1.DueDate = new System.DateTime(((long)(0)));
            this.xctlAREntry1.IsInEditMode = false;
            this.xctlAREntry1.Location = new System.Drawing.Point(0, 0);
            this.xctlAREntry1.Margin = new System.Windows.Forms.Padding(4);
            this.xctlAREntry1.Member = null;
            this.xctlAREntry1.MemberId = null;
            this.xctlAREntry1.Name = "xctlAREntry1";
            this.xctlAREntry1.ParentName = null;
            this.xctlAREntry1.Personnel = null;
            this.xctlAREntry1.PersonnelId = null;
            this.xctlAREntry1.Provider = null;
            this.xctlAREntry1.ProviderId = null;
            this.xctlAREntry1.ReferenceDoc = null;
            this.xctlAREntry1.Remarks = null;
            this.xctlAREntry1.SalesIsCash = true;
            this.xctlAREntry1.Section = null;
            this.xctlAREntry1.SectionId = null;
            this.xctlAREntry1.SelectedHostBranchIds = null;
            this.xctlAREntry1.Size = new System.Drawing.Size(881, 177);
            this.xctlAREntry1.SubsidiaryAccount = null;
            this.xctlAREntry1.TabIndex = 0;
            this.xctlAREntry1.TotalCost = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.xctlAREntry1.TotalPrice = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.xctlAREntry1.TransactionId = 0;
            this.xctlAREntry1.OnCustomerSelectedEvent += new Enterprise.Controls.xctlAREntry.OnCustomerSelectedEventHandler(this.xctlAREntry1_OnCustomerSelectedEvent_1);
            this.xctlAREntry1.OnContactSelectedEvent += new Enterprise.Controls.xctlAREntry.OnContactSelectedEventHandler(this.xctlAREntry1_OnContactSelectedEvent);
            this.xctlAREntry1.OnPersonnelSelectedEvent += new Enterprise.Controls.xctlAREntry.OnPersonnelSelectedEventHandler(this.xctlAREntry1_OnPersonnelSelectedEvent);
            this.xctlAREntry1.OnProviderSelectedEvent += new Enterprise.Controls.xctlAREntry.OnProviderSelectedEventHandler(this.xctlAREntry1_OnProviderSelectedEvent);
            this.xctlAREntry1.OnMemberSelectedEvent += new Enterprise.Controls.xctlAREntry.OnMemberSelectedEventHandler(this.xctlAREntry1_OnMemberSelectedEvent);
            this.xctlAREntry1.OnBranchSelectedEvent += new Enterprise.Controls.xctlAREntry.OnBranchSelectedEventHandler(this.xctlAREntry1_OnBranchSelectedEvent);
            this.xctlAREntry1.OnClearEntryEvent += new Enterprise.Controls.xctlAREntry.OnClearEntryEventHandler(this.xctlAREntry1_OnClearEntryEvent);
            // 
            // ribbonControl1
            // 
            this.ribbonControl1.ApplicationButtonText = null;
            this.ribbonControl1.ExpandCollapseItem.Id = 0;
            this.ribbonControl1.Items.AddRange(new DevExpress.XtraBars.BarItem[] {
            this.ribbonControl1.ExpandCollapseItem,
            this.iNewAR,
            this.iEditAR,
            this.iClearEntries,
            this.iPaidAccountsOnly,
            this.iCancelAR,
            this.iSaveLayout,
            this.barSubItem1,
            this.iRestoreDefaultLayout});
            this.ribbonControl1.Location = new System.Drawing.Point(0, 0);
            this.ribbonControl1.MaxItemId = 13;
            this.ribbonControl1.Name = "ribbonControl1";
            this.ribbonControl1.PageHeaderItemLinks.Add(this.barSubItem1);
            this.ribbonControl1.Pages.AddRange(new DevExpress.XtraBars.Ribbon.RibbonPage[] {
            this.ribbonPage1});
            this.ribbonControl1.Size = new System.Drawing.Size(1310, 150);
            this.ribbonControl1.Visible = false;
            // 
            // iNewAR
            // 
            this.iNewAR.Caption = "New A/R";
            this.iNewAR.Enabled = false;
            this.iNewAR.Id = 3;
            this.iNewAR.Name = "iNewAR";
            this.iNewAR.ItemClick += new DevExpress.XtraBars.ItemClickEventHandler(this.iNewAR_ItemClick);
            // 
            // iEditAR
            // 
            this.iEditAR.Caption = "Edit";
            this.iEditAR.Id = 4;
            this.iEditAR.ImageOptions.Image = ((System.Drawing.Image)(resources.GetObject("iEditAR.ImageOptions.Image")));
            this.iEditAR.ImageOptions.LargeImage = ((System.Drawing.Image)(resources.GetObject("iEditAR.ImageOptions.LargeImage")));
            this.iEditAR.Name = "iEditAR";
            this.iEditAR.ItemClick += new DevExpress.XtraBars.ItemClickEventHandler(this.iEditAR_ItemClick);
            // 
            // iClearEntries
            // 
            this.iClearEntries.Caption = "Clear Entries";
            this.iClearEntries.Id = 5;
            this.iClearEntries.ImageOptions.Image = ((System.Drawing.Image)(resources.GetObject("iClearEntries.ImageOptions.Image")));
            this.iClearEntries.ImageOptions.LargeImage = ((System.Drawing.Image)(resources.GetObject("iClearEntries.ImageOptions.LargeImage")));
            this.iClearEntries.Name = "iClearEntries";
            this.iClearEntries.ItemClick += new DevExpress.XtraBars.ItemClickEventHandler(this.iClearEntries_ItemClick);
            // 
            // iPaidAccountsOnly
            // 
            this.iPaidAccountsOnly.Caption = "Paid Accounts Only";
            this.iPaidAccountsOnly.CheckBoxVisibility = DevExpress.XtraBars.CheckBoxVisibility.BeforeText;
            this.iPaidAccountsOnly.Id = 7;
            this.iPaidAccountsOnly.Name = "iPaidAccountsOnly";
            // 
            // iCancelAR
            // 
            this.iCancelAR.Caption = "Cancel A/R Entry";
            this.iCancelAR.Id = 8;
            this.iCancelAR.ImageOptions.Image = ((System.Drawing.Image)(resources.GetObject("iCancelAR.ImageOptions.Image")));
            this.iCancelAR.ImageOptions.LargeImage = ((System.Drawing.Image)(resources.GetObject("iCancelAR.ImageOptions.LargeImage")));
            this.iCancelAR.Name = "iCancelAR";
            toolTipItem1.Text = "Cancel selected A/R entry";
            superToolTip1.Items.Add(toolTipItem1);
            this.iCancelAR.SuperTip = superToolTip1;
            this.iCancelAR.ItemClick += new DevExpress.XtraBars.ItemClickEventHandler(this.iCancelAR_ItemClick);
            // 
            // iSaveLayout
            // 
            this.iSaveLayout.Caption = "Save Layout";
            this.iSaveLayout.Id = 9;
            this.iSaveLayout.Name = "iSaveLayout";
            this.iSaveLayout.ItemClick += new DevExpress.XtraBars.ItemClickEventHandler(this.iSaveLayout_ItemClick);
            // 
            // barSubItem1
            // 
            this.barSubItem1.Caption = "barSubItem1";
            this.barSubItem1.Id = 10;
            this.barSubItem1.LinksPersistInfo.AddRange(new DevExpress.XtraBars.LinkPersistInfo[] {
            new DevExpress.XtraBars.LinkPersistInfo(this.iSaveLayout),
            new DevExpress.XtraBars.LinkPersistInfo(DevExpress.XtraBars.BarLinkUserDefines.PaintStyle, this.iRestoreLayout, DevExpress.XtraBars.BarItemPaintStyle.CaptionGlyph),
            new DevExpress.XtraBars.LinkPersistInfo(this.iRestoreDefaultLayout)});
            this.barSubItem1.Name = "barSubItem1";
            // 
            // iRestoreDefaultLayout
            // 
            this.iRestoreDefaultLayout.Caption = "Restore Default";
            this.iRestoreDefaultLayout.Id = 12;
            this.iRestoreDefaultLayout.Name = "iRestoreDefaultLayout";
            this.iRestoreDefaultLayout.ItemClick += new DevExpress.XtraBars.ItemClickEventHandler(this.iRestoreDefaultLayout_ItemClick);
            // 
            // ribbonPage1
            // 
            this.ribbonPage1.Groups.AddRange(new DevExpress.XtraBars.Ribbon.RibbonPageGroup[] {
            this.ribbonPageGroup1});
            this.ribbonPage1.Name = "ribbonPage1";
            this.ribbonPage1.Text = "A/R Entry";
            // 
            // ribbonPageGroup1
            // 
            this.ribbonPageGroup1.ItemLinks.Add(this.iNewAR);
            this.ribbonPageGroup1.ItemLinks.Add(this.iSave);
            this.ribbonPageGroup1.ItemLinks.Add(this.iClose);
            this.ribbonPageGroup1.ItemLinks.Add(this.iEditAR);
            this.ribbonPageGroup1.ItemLinks.Add(this.iClearEntries);
            this.ribbonPageGroup1.ItemLinks.Add(this.iRefresh);
            this.ribbonPageGroup1.ItemLinks.Add(this.iPaidAccountsOnly);
            this.ribbonPageGroup1.ItemLinks.Add(this.iCancelAR);
            this.ribbonPageGroup1.Name = "ribbonPageGroup1";
            this.ribbonPageGroup1.Text = "A/R Entry";
            // 
            // panelControl1
            // 
            this.panelControl1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelControl1.Location = new System.Drawing.Point(0, 150);
            this.panelControl1.Name = "panelControl1";
            this.panelControl1.Size = new System.Drawing.Size(1310, 512);
            this.panelControl1.TabIndex = 3;
            this.panelControl1.Visible = false;
            // 
            // splitContainerControl1
            // 
            this.splitContainerControl1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitContainerControl1.Horizontal = false;
            this.splitContainerControl1.Location = new System.Drawing.Point(2, 2);
            this.splitContainerControl1.Name = "splitContainerControl1";
            // 
            // splitContainerControl1.Panel1
            // 
            this.splitContainerControl1.Panel1.Controls.Add(this.splitContainerControl2);
            this.splitContainerControl1.Panel1.Text = "Panel1";
            // 
            // splitContainerControl1.Panel2
            // 
            this.splitContainerControl1.Panel2.Controls.Add(this.splitContainerControlData);
            this.splitContainerControl1.Panel2.Text = "Panel2";
            this.splitContainerControl1.Size = new System.Drawing.Size(1306, 331);
            this.splitContainerControl1.SplitterPosition = 177;
            this.splitContainerControl1.TabIndex = 1;
            this.splitContainerControl1.Text = "splitContainerControl1";
            // 
            // splitContainerControl2
            // 
            this.splitContainerControl2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitContainerControl2.Location = new System.Drawing.Point(0, 0);
            this.splitContainerControl2.Name = "splitContainerControl2";
            // 
            // splitContainerControl2.Panel1
            // 
            this.splitContainerControl2.Panel1.Controls.Add(this.xctlAREntry1);
            this.splitContainerControl2.Panel1.Text = "Panel1";
            // 
            // splitContainerControl2.Panel2
            // 
            this.splitContainerControl2.Panel2.Controls.Add(this.xctlCashReceiptDetails1);
            this.splitContainerControl2.Panel2.Text = "Panel2";
            this.splitContainerControl2.Size = new System.Drawing.Size(1306, 177);
            this.splitContainerControl2.SplitterPosition = 881;
            this.splitContainerControl2.TabIndex = 1;
            this.splitContainerControl2.Text = "splitContainerControl2";
            // 
            // xctlCashReceiptDetails1
            // 
            this.xctlCashReceiptDetails1.AccountingSetup = null;
            this.xctlCashReceiptDetails1.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.xctlCashReceiptDetails1.bank = null;
            this.xctlCashReceiptDetails1.BranchIdColumn = null;
            this.xctlCashReceiptDetails1.CheckAmount = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.xctlCashReceiptDetails1.currentFocusedRow = null;
            this.xctlCashReceiptDetails1.DateColumn = null;
            this.xctlCashReceiptDetails1.DesignModeActive = false;
            this.xctlCashReceiptDetails1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.xctlCashReceiptDetails1.EndDate = new System.DateTime(((long)(0)));
            this.xctlCashReceiptDetails1.IsInCustomization = false;
            this.xctlCashReceiptDetails1.IsRestoreFromCommon = false;
            this.xctlCashReceiptDetails1.IsSaveToCommon = false;
            this.xctlCashReceiptDetails1.IsSelected = false;
            this.xctlCashReceiptDetails1.Location = new System.Drawing.Point(0, 0);
            this.xctlCashReceiptDetails1.Margin = new System.Windows.Forms.Padding(4);
            this.xctlCashReceiptDetails1.Name = "xctlCashReceiptDetails1";
            this.xctlCashReceiptDetails1.ParentFormName = null;
            this.xctlCashReceiptDetails1.SelectedHostBranchIds = null;
            this.xctlCashReceiptDetails1.Size = new System.Drawing.Size(415, 177);
            this.xctlCashReceiptDetails1.StartDate = new System.DateTime(((long)(0)));
            this.xctlCashReceiptDetails1.strAND = null;
            this.xctlCashReceiptDetails1.strRange = null;
            this.xctlCashReceiptDetails1.strWhere = null;
            this.xctlCashReceiptDetails1.TabIndex = 0;
            this.xctlCashReceiptDetails1.TotalAmount = 0D;
            this.xctlCashReceiptDetails1.XML_LayoutPath = null;
            // 
            // splitContainerControlData
            // 
            this.splitContainerControlData.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitContainerControlData.Horizontal = false;
            this.splitContainerControlData.Location = new System.Drawing.Point(0, 0);
            this.splitContainerControlData.Name = "splitContainerControlData";
            // 
            // splitContainerControlData.Panel1
            // 
            this.splitContainerControlData.Panel1.Controls.Add(this.gridControl1);
            this.splitContainerControlData.Panel1.ShowCaption = true;
            this.splitContainerControlData.Panel1.Text = "Unpaid Accounts";
            // 
            // splitContainerControlData.Panel2
            // 
            this.splitContainerControlData.Panel2.Controls.Add(this.gridControl2);
            this.splitContainerControlData.Panel2.ShowCaption = true;
            this.splitContainerControlData.Panel2.Text = "Customer Ledger";
            this.splitContainerControlData.Size = new System.Drawing.Size(1306, 144);
            this.splitContainerControlData.SplitterPosition = 170;
            this.splitContainerControlData.TabIndex = 2;
            this.splitContainerControlData.Text = "splitContainerControl2";
            // 
            // gridControl1
            // 
            this.gridControl1.ContextMenuStrip = this.contextMenuStrip1;
            this.gridControl1.DatabaseObjectName = null;
            this.gridControl1.DatabaseObjectType = null;
            this.gridControl1.DataSource = this.xpDataViewARRegister1;
            this.gridControl1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.gridControl1.GridViewWidth = 0;
            this.gridControl1.Location = new System.Drawing.Point(0, 0);
            this.gridControl1.MainView = this.gridView1;
            this.gridControl1.Name = "gridControl1";
            this.gridControl1.ParentFormName = "xfrmBaseForm";
            this.gridControl1.session = null;
            this.gridControl1.Size = new System.Drawing.Size(1306, 134);
            this.gridControl1.TabIndex = 1;
            this.gridControl1.ViewCollection.AddRange(new DevExpress.XtraGrid.Views.Base.BaseView[] {
            this.gridView1});
            // 
            // contextMenuStrip1
            // 
            this.contextMenuStrip1.ImageScalingSize = new System.Drawing.Size(24, 24);
            this.contextMenuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.viewUnpaidAccountsToolStripMenuItem,
            this.viewCustomerLedgerToolStripMenuItem});
            this.contextMenuStrip1.Name = "contextMenuStrip1";
            this.contextMenuStrip1.Size = new System.Drawing.Size(198, 48);
            // 
            // viewUnpaidAccountsToolStripMenuItem
            // 
            this.viewUnpaidAccountsToolStripMenuItem.CheckOnClick = true;
            this.viewUnpaidAccountsToolStripMenuItem.Name = "viewUnpaidAccountsToolStripMenuItem";
            this.viewUnpaidAccountsToolStripMenuItem.Size = new System.Drawing.Size(197, 22);
            this.viewUnpaidAccountsToolStripMenuItem.Text = "Show Unpaid Accounts";
            this.viewUnpaidAccountsToolStripMenuItem.Click += new System.EventHandler(this.viewUnpaidAccountsToolStripMenuItem_Click);
            // 
            // viewCustomerLedgerToolStripMenuItem
            // 
            this.viewCustomerLedgerToolStripMenuItem.CheckOnClick = true;
            this.viewCustomerLedgerToolStripMenuItem.Name = "viewCustomerLedgerToolStripMenuItem";
            this.viewCustomerLedgerToolStripMenuItem.Size = new System.Drawing.Size(197, 22);
            this.viewCustomerLedgerToolStripMenuItem.Text = "Show Customer Ledger";
            this.viewCustomerLedgerToolStripMenuItem.Click += new System.EventHandler(this.viewCustomerLedgerToolStripMenuItem_Click);
            // 
            // xpDataViewARRegister1
            // 
            this.xpDataViewARRegister1.Properties.AddRange(new DevExpress.Xpo.DataViewProperty[] {
            new DevExpress.Xpo.DataViewProperty("DocumentId", typeof(int)),
            new DevExpress.Xpo.DataViewProperty("SalesHeaderId", typeof(int)),
            new DevExpress.Xpo.DataViewProperty("ContactId", typeof(int)),
            new DevExpress.Xpo.DataViewProperty("DocNo", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("TransactionDate", typeof(System.DateTime)),
            new DevExpress.Xpo.DataViewProperty("CustomerId", typeof(int)),
            new DevExpress.Xpo.DataViewProperty("CollectorId", typeof(int)),
            new DevExpress.Xpo.DataViewProperty("PaymentInterval", typeof(byte)),
            new DevExpress.Xpo.DataViewProperty("DueDate", typeof(System.DateTime)),
            new DevExpress.Xpo.DataViewProperty("Amount", typeof(decimal)),
            new DevExpress.Xpo.DataViewProperty("SalesTaxAmount", typeof(decimal)),
            new DevExpress.Xpo.DataViewProperty("SalesDiscount", typeof(decimal)),
            new DevExpress.Xpo.DataViewProperty("Reference", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("AmountPaid", typeof(decimal)),
            new DevExpress.Xpo.DataViewProperty("Balance", typeof(decimal)),
            new DevExpress.Xpo.DataViewProperty("AmountPending", typeof(decimal)),
            new DevExpress.Xpo.DataViewProperty("DateLastPaid", typeof(System.DateTime)),
            new DevExpress.Xpo.DataViewProperty("IsCancelled", typeof(bool)),
            new DevExpress.Xpo.DataViewProperty("AccountId", typeof(int)),
            new DevExpress.Xpo.DataViewProperty("CustomerName", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("CustomerReference", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("AccountsReceivableId", typeof(int)),
            new DevExpress.Xpo.DataViewProperty("DocumentId", typeof(int)),
            new DevExpress.Xpo.DataViewProperty("SalesHeaderId", typeof(int)),
            new DevExpress.Xpo.DataViewProperty("ContactId", typeof(int)),
            new DevExpress.Xpo.DataViewProperty("DocNo", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("TransactionDate", typeof(System.DateTime)),
            new DevExpress.Xpo.DataViewProperty("CustomerId", typeof(int)),
            new DevExpress.Xpo.DataViewProperty("CollectorId", typeof(int)),
            new DevExpress.Xpo.DataViewProperty("PaymentInterval", typeof(byte)),
            new DevExpress.Xpo.DataViewProperty("DueDate", typeof(System.DateTime)),
            new DevExpress.Xpo.DataViewProperty("Amount", typeof(decimal)),
            new DevExpress.Xpo.DataViewProperty("SalesTaxAmount", typeof(decimal)),
            new DevExpress.Xpo.DataViewProperty("SalesDiscount", typeof(decimal)),
            new DevExpress.Xpo.DataViewProperty("Reference", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("AmountPaid", typeof(decimal)),
            new DevExpress.Xpo.DataViewProperty("Balance", typeof(decimal)),
            new DevExpress.Xpo.DataViewProperty("AmountPending", typeof(decimal)),
            new DevExpress.Xpo.DataViewProperty("DateLastPaid", typeof(System.DateTime)),
            new DevExpress.Xpo.DataViewProperty("IsCancelled", typeof(bool)),
            new DevExpress.Xpo.DataViewProperty("AccountId", typeof(int)),
            new DevExpress.Xpo.DataViewProperty("CustomerName", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("CustomerReference", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("AccountsReceivableId", typeof(int)),
            new DevExpress.Xpo.DataViewProperty("DocumentId", typeof(int)),
            new DevExpress.Xpo.DataViewProperty("SalesHeaderId", typeof(int)),
            new DevExpress.Xpo.DataViewProperty("ContactId", typeof(int)),
            new DevExpress.Xpo.DataViewProperty("DocNo", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("TransactionDate", typeof(System.DateTime)),
            new DevExpress.Xpo.DataViewProperty("CustomerId", typeof(int)),
            new DevExpress.Xpo.DataViewProperty("CollectorId", typeof(int)),
            new DevExpress.Xpo.DataViewProperty("PaymentInterval", typeof(byte)),
            new DevExpress.Xpo.DataViewProperty("DueDate", typeof(System.DateTime)),
            new DevExpress.Xpo.DataViewProperty("Amount", typeof(decimal)),
            new DevExpress.Xpo.DataViewProperty("SalesTaxAmount", typeof(decimal)),
            new DevExpress.Xpo.DataViewProperty("SalesDiscount", typeof(decimal)),
            new DevExpress.Xpo.DataViewProperty("Reference", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("AmountPaid", typeof(decimal)),
            new DevExpress.Xpo.DataViewProperty("Balance", typeof(decimal)),
            new DevExpress.Xpo.DataViewProperty("AmountPending", typeof(decimal)),
            new DevExpress.Xpo.DataViewProperty("DateLastPaid", typeof(System.DateTime)),
            new DevExpress.Xpo.DataViewProperty("IsCancelled", typeof(bool)),
            new DevExpress.Xpo.DataViewProperty("AccountId", typeof(int)),
            new DevExpress.Xpo.DataViewProperty("CustomerName", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("CustomerReference", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("AccountsReceivableId", typeof(int)),
            new DevExpress.Xpo.DataViewProperty("DocumentId", typeof(int)),
            new DevExpress.Xpo.DataViewProperty("SalesHeaderId", typeof(int)),
            new DevExpress.Xpo.DataViewProperty("ContactId", typeof(int)),
            new DevExpress.Xpo.DataViewProperty("DocNo", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("TransactionDate", typeof(System.DateTime)),
            new DevExpress.Xpo.DataViewProperty("CustomerId", typeof(int)),
            new DevExpress.Xpo.DataViewProperty("CollectorId", typeof(int)),
            new DevExpress.Xpo.DataViewProperty("PaymentInterval", typeof(byte)),
            new DevExpress.Xpo.DataViewProperty("DueDate", typeof(System.DateTime)),
            new DevExpress.Xpo.DataViewProperty("Amount", typeof(decimal)),
            new DevExpress.Xpo.DataViewProperty("SalesTaxAmount", typeof(decimal)),
            new DevExpress.Xpo.DataViewProperty("SalesDiscount", typeof(decimal)),
            new DevExpress.Xpo.DataViewProperty("Reference", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("AmountPaid", typeof(decimal)),
            new DevExpress.Xpo.DataViewProperty("Balance", typeof(decimal)),
            new DevExpress.Xpo.DataViewProperty("AmountPending", typeof(decimal)),
            new DevExpress.Xpo.DataViewProperty("DateLastPaid", typeof(System.DateTime)),
            new DevExpress.Xpo.DataViewProperty("IsCancelled", typeof(bool)),
            new DevExpress.Xpo.DataViewProperty("AccountId", typeof(int)),
            new DevExpress.Xpo.DataViewProperty("CustomerName", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("CustomerReference", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("AccountsReceivableId", typeof(int)),
            new DevExpress.Xpo.DataViewProperty("DocumentId", typeof(int)),
            new DevExpress.Xpo.DataViewProperty("SalesHeaderId", typeof(int)),
            new DevExpress.Xpo.DataViewProperty("ContactId", typeof(int)),
            new DevExpress.Xpo.DataViewProperty("DocNo", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("TransactionDate", typeof(System.DateTime)),
            new DevExpress.Xpo.DataViewProperty("CustomerId", typeof(int)),
            new DevExpress.Xpo.DataViewProperty("CollectorId", typeof(int)),
            new DevExpress.Xpo.DataViewProperty("PaymentInterval", typeof(byte)),
            new DevExpress.Xpo.DataViewProperty("DueDate", typeof(System.DateTime)),
            new DevExpress.Xpo.DataViewProperty("Amount", typeof(decimal)),
            new DevExpress.Xpo.DataViewProperty("SalesTaxAmount", typeof(decimal)),
            new DevExpress.Xpo.DataViewProperty("SalesDiscount", typeof(decimal)),
            new DevExpress.Xpo.DataViewProperty("Reference", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("AmountPaid", typeof(decimal)),
            new DevExpress.Xpo.DataViewProperty("Balance", typeof(decimal)),
            new DevExpress.Xpo.DataViewProperty("AmountPending", typeof(decimal)),
            new DevExpress.Xpo.DataViewProperty("DateLastPaid", typeof(System.DateTime)),
            new DevExpress.Xpo.DataViewProperty("IsCancelled", typeof(bool)),
            new DevExpress.Xpo.DataViewProperty("AccountId", typeof(int)),
            new DevExpress.Xpo.DataViewProperty("CustomerName", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("CustomerReference", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("AccountsReceivableId", typeof(int)),
            new DevExpress.Xpo.DataViewProperty("DocumentId", typeof(int)),
            new DevExpress.Xpo.DataViewProperty("SalesHeaderId", typeof(int)),
            new DevExpress.Xpo.DataViewProperty("ContactId", typeof(int)),
            new DevExpress.Xpo.DataViewProperty("DocNo", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("TransactionDate", typeof(System.DateTime)),
            new DevExpress.Xpo.DataViewProperty("CustomerId", typeof(int)),
            new DevExpress.Xpo.DataViewProperty("CollectorId", typeof(int)),
            new DevExpress.Xpo.DataViewProperty("PaymentInterval", typeof(byte)),
            new DevExpress.Xpo.DataViewProperty("DueDate", typeof(System.DateTime)),
            new DevExpress.Xpo.DataViewProperty("Amount", typeof(decimal)),
            new DevExpress.Xpo.DataViewProperty("SalesTaxAmount", typeof(decimal)),
            new DevExpress.Xpo.DataViewProperty("SalesDiscount", typeof(decimal)),
            new DevExpress.Xpo.DataViewProperty("Reference", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("AmountPaid", typeof(decimal)),
            new DevExpress.Xpo.DataViewProperty("Balance", typeof(decimal)),
            new DevExpress.Xpo.DataViewProperty("AmountPending", typeof(decimal)),
            new DevExpress.Xpo.DataViewProperty("DateLastPaid", typeof(System.DateTime)),
            new DevExpress.Xpo.DataViewProperty("IsCancelled", typeof(bool)),
            new DevExpress.Xpo.DataViewProperty("AccountId", typeof(int)),
            new DevExpress.Xpo.DataViewProperty("CustomerName", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("CustomerReference", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("AccountsReceivableId", typeof(int))});
            this.xpDataViewARRegister1.WhereClause = null;
            // 
            // gridView1
            // 
            this.gridView1.Appearance.ColumnFilterButton.BackColor = System.Drawing.Color.Orange;
            this.gridView1.Appearance.ColumnFilterButton.BorderColor = System.Drawing.Color.Orange;
            this.gridView1.Appearance.ColumnFilterButton.ForeColor = System.Drawing.Color.DarkOrange;
            this.gridView1.Appearance.ColumnFilterButton.Options.UseBackColor = true;
            this.gridView1.Appearance.ColumnFilterButton.Options.UseBorderColor = true;
            this.gridView1.Appearance.ColumnFilterButton.Options.UseForeColor = true;
            this.gridView1.Appearance.ColumnFilterButtonActive.BackColor = System.Drawing.Color.DarkOrange;
            this.gridView1.Appearance.ColumnFilterButtonActive.BorderColor = System.Drawing.Color.DarkOrange;
            this.gridView1.Appearance.ColumnFilterButtonActive.ForeColor = System.Drawing.Color.White;
            this.gridView1.Appearance.ColumnFilterButtonActive.Options.UseBackColor = true;
            this.gridView1.Appearance.ColumnFilterButtonActive.Options.UseBorderColor = true;
            this.gridView1.Appearance.ColumnFilterButtonActive.Options.UseForeColor = true;
            this.gridView1.Appearance.Empty.BackColor = System.Drawing.Color.LightSkyBlue;
            this.gridView1.Appearance.Empty.BackColor2 = System.Drawing.Color.SkyBlue;
            this.gridView1.Appearance.Empty.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.BackwardDiagonal;
            this.gridView1.Appearance.Empty.Options.UseBackColor = true;
            this.gridView1.Appearance.EvenRow.BackColor = System.Drawing.Color.Linen;
            this.gridView1.Appearance.EvenRow.BackColor2 = System.Drawing.Color.AntiqueWhite;
            this.gridView1.Appearance.EvenRow.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.ForwardDiagonal;
            this.gridView1.Appearance.EvenRow.Options.UseBackColor = true;
            this.gridView1.Appearance.FilterCloseButton.BackColor = System.Drawing.Color.Orange;
            this.gridView1.Appearance.FilterCloseButton.BorderColor = System.Drawing.Color.Orange;
            this.gridView1.Appearance.FilterCloseButton.Options.UseBackColor = true;
            this.gridView1.Appearance.FilterCloseButton.Options.UseBorderColor = true;
            this.gridView1.Appearance.FilterPanel.BackColor = System.Drawing.Color.DarkOrange;
            this.gridView1.Appearance.FilterPanel.BackColor2 = System.Drawing.Color.Orange;
            this.gridView1.Appearance.FilterPanel.Font = new System.Drawing.Font("Tahoma", 12F);
            this.gridView1.Appearance.FilterPanel.ForeColor = System.Drawing.Color.Black;
            this.gridView1.Appearance.FilterPanel.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.BackwardDiagonal;
            this.gridView1.Appearance.FilterPanel.Options.UseBackColor = true;
            this.gridView1.Appearance.FilterPanel.Options.UseFont = true;
            this.gridView1.Appearance.FilterPanel.Options.UseForeColor = true;
            this.gridView1.Appearance.FocusedRow.BackColor = System.Drawing.Color.RoyalBlue;
            this.gridView1.Appearance.FocusedRow.BackColor2 = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(192)))));
            this.gridView1.Appearance.FocusedRow.Font = new System.Drawing.Font("Tahoma", 12F);
            this.gridView1.Appearance.FocusedRow.ForeColor = System.Drawing.Color.White;
            this.gridView1.Appearance.FocusedRow.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.Vertical;
            this.gridView1.Appearance.FocusedRow.Options.UseBackColor = true;
            this.gridView1.Appearance.FocusedRow.Options.UseFont = true;
            this.gridView1.Appearance.FocusedRow.Options.UseForeColor = true;
            this.gridView1.Appearance.FooterPanel.BackColor = System.Drawing.Color.Orange;
            this.gridView1.Appearance.FooterPanel.BorderColor = System.Drawing.Color.Orange;
            this.gridView1.Appearance.FooterPanel.Font = new System.Drawing.Font("Tahoma", 12F);
            this.gridView1.Appearance.FooterPanel.Options.UseBackColor = true;
            this.gridView1.Appearance.FooterPanel.Options.UseBorderColor = true;
            this.gridView1.Appearance.FooterPanel.Options.UseFont = true;
            this.gridView1.Appearance.GroupButton.BackColor = System.Drawing.Color.Wheat;
            this.gridView1.Appearance.GroupButton.BorderColor = System.Drawing.Color.Wheat;
            this.gridView1.Appearance.GroupButton.Options.UseBackColor = true;
            this.gridView1.Appearance.GroupButton.Options.UseBorderColor = true;
            this.gridView1.Appearance.GroupFooter.BackColor = System.Drawing.Color.Wheat;
            this.gridView1.Appearance.GroupFooter.BorderColor = System.Drawing.Color.Wheat;
            this.gridView1.Appearance.GroupFooter.Font = new System.Drawing.Font("Tahoma", 12F);
            this.gridView1.Appearance.GroupFooter.Options.UseBackColor = true;
            this.gridView1.Appearance.GroupFooter.Options.UseBorderColor = true;
            this.gridView1.Appearance.GroupFooter.Options.UseFont = true;
            this.gridView1.Appearance.GroupPanel.BackColor = System.Drawing.Color.RoyalBlue;
            this.gridView1.Appearance.GroupPanel.ForeColor = System.Drawing.Color.White;
            this.gridView1.Appearance.GroupPanel.Options.UseBackColor = true;
            this.gridView1.Appearance.GroupPanel.Options.UseForeColor = true;
            this.gridView1.Appearance.GroupRow.BackColor = System.Drawing.Color.Wheat;
            this.gridView1.Appearance.GroupRow.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Bold);
            this.gridView1.Appearance.GroupRow.Options.UseBackColor = true;
            this.gridView1.Appearance.GroupRow.Options.UseFont = true;
            this.gridView1.Appearance.HeaderPanel.BackColor = System.Drawing.Color.Orange;
            this.gridView1.Appearance.HeaderPanel.BorderColor = System.Drawing.Color.Orange;
            this.gridView1.Appearance.HeaderPanel.Font = new System.Drawing.Font("Tahoma", 12F);
            this.gridView1.Appearance.HeaderPanel.Options.UseBackColor = true;
            this.gridView1.Appearance.HeaderPanel.Options.UseBorderColor = true;
            this.gridView1.Appearance.HeaderPanel.Options.UseFont = true;
            this.gridView1.Appearance.HideSelectionRow.BackColor = System.Drawing.Color.LightSlateGray;
            this.gridView1.Appearance.HideSelectionRow.Options.UseBackColor = true;
            this.gridView1.Appearance.HorzLine.BackColor = System.Drawing.Color.Tan;
            this.gridView1.Appearance.HorzLine.Options.UseBackColor = true;
            this.gridView1.Appearance.OddRow.BackColor = System.Drawing.Color.White;
            this.gridView1.Appearance.OddRow.Options.UseBackColor = true;
            this.gridView1.Appearance.Preview.BackColor = System.Drawing.Color.Khaki;
            this.gridView1.Appearance.Preview.BackColor2 = System.Drawing.Color.Cornsilk;
            this.gridView1.Appearance.Preview.Font = new System.Drawing.Font("Tahoma", 7.5F);
            this.gridView1.Appearance.Preview.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.BackwardDiagonal;
            this.gridView1.Appearance.Preview.Options.UseBackColor = true;
            this.gridView1.Appearance.Preview.Options.UseFont = true;
            this.gridView1.Appearance.Row.BackColor = System.Drawing.Color.White;
            this.gridView1.Appearance.Row.Font = new System.Drawing.Font("Tahoma", 12F);
            this.gridView1.Appearance.Row.Options.UseBackColor = true;
            this.gridView1.Appearance.Row.Options.UseFont = true;
            this.gridView1.Appearance.RowSeparator.BackColor = System.Drawing.Color.LightSkyBlue;
            this.gridView1.Appearance.RowSeparator.Options.UseBackColor = true;
            this.gridView1.Appearance.VertLine.BackColor = System.Drawing.Color.Tan;
            this.gridView1.Appearance.VertLine.Options.UseBackColor = true;
            this.gridView1.Columns.AddRange(new DevExpress.XtraGrid.Columns.GridColumn[] {
            this.colDocumentId,
            this.colSalesHeaderId,
            this.colContactId,
            this.colDocNo,
            this.colTransactionDate,
            this.colCustomerId,
            this.colCollectorId,
            this.colPaymentInterval,
            this.colDueDate,
            this.colAmount,
            this.colSalesTaxAmount,
            this.colSalesDiscount,
            this.colReference,
            this.colAmountPaid,
            this.colBalance,
            this.colAmountPending,
            this.colDateLastPaid,
            this.colIsCancelled,
            this.colAccountId,
            this.colCustomerName,
            this.colShortname,
            this.colCustomerReference});
            this.gridView1.GridControl = this.gridControl1;
            this.gridView1.GridViewVisibleWidth = 0;
            this.gridView1.IsLandscape = false;
            this.gridView1.IsLayoutChanged = false;
            this.gridView1.Name = "gridView1";
            this.gridView1.OptionsBehavior.Editable = false;
            this.gridView1.OptionsCustomization.AllowGroup = false;
            this.gridView1.OptionsPrint.PrintFilterInfo = true;
            this.gridView1.OptionsView.ShowFooter = true;
            this.gridView1.OptionsView.ShowGroupPanel = false;
            this.gridView1.ParentFormName = "xfrmBaseForm";
            this.gridView1.ReportName = null;
            this.gridView1.session = null;
            this.gridView1.SourceViewName = null;
            this.gridView1.ViewSubTitle = null;
            this.gridView1.ViewTitle = null;
            this.gridView1.XMLGridLayoutPath = null;
            this.gridView1.FocusedRowChanged += new DevExpress.XtraGrid.Views.Base.FocusedRowChangedEventHandler(this.gridView1_FocusedRowChanged);
            // 
            // colDocumentId
            // 
            this.colDocumentId.AccessRoleIds = null;
            this.colDocumentId.ColumnWidthRate = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.colDocumentId.FieldName = "DocumentId";
            this.colDocumentId.IsVariableDisplayFormat = false;
            this.colDocumentId.Name = "colDocumentId";
            // 
            // colSalesHeaderId
            // 
            this.colSalesHeaderId.AccessRoleIds = null;
            this.colSalesHeaderId.ColumnWidthRate = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.colSalesHeaderId.FieldName = "SalesHeaderId";
            this.colSalesHeaderId.IsVariableDisplayFormat = false;
            this.colSalesHeaderId.Name = "colSalesHeaderId";
            // 
            // colContactId
            // 
            this.colContactId.AccessRoleIds = null;
            this.colContactId.ColumnWidthRate = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.colContactId.FieldName = "ContactId";
            this.colContactId.IsVariableDisplayFormat = false;
            this.colContactId.Name = "colContactId";
            // 
            // colDocNo
            // 
            this.colDocNo.AccessRoleIds = null;
            this.colDocNo.ColumnWidthRate = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.colDocNo.FieldName = "DocNo";
            this.colDocNo.IsVariableDisplayFormat = false;
            this.colDocNo.Name = "colDocNo";
            // 
            // colTransactionDate
            // 
            this.colTransactionDate.AccessRoleIds = null;
            this.colTransactionDate.ColumnWidthRate = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.colTransactionDate.FieldName = "TransactionDate";
            this.colTransactionDate.IsVariableDisplayFormat = false;
            this.colTransactionDate.Name = "colTransactionDate";
            this.colTransactionDate.Visible = true;
            this.colTransactionDate.VisibleIndex = 0;
            this.colTransactionDate.Width = 134;
            // 
            // colCustomerId
            // 
            this.colCustomerId.AccessRoleIds = null;
            this.colCustomerId.ColumnWidthRate = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.colCustomerId.FieldName = "CustomerId";
            this.colCustomerId.IsVariableDisplayFormat = false;
            this.colCustomerId.Name = "colCustomerId";
            // 
            // colCollectorId
            // 
            this.colCollectorId.AccessRoleIds = null;
            this.colCollectorId.ColumnWidthRate = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.colCollectorId.FieldName = "CollectorId";
            this.colCollectorId.IsVariableDisplayFormat = false;
            this.colCollectorId.Name = "colCollectorId";
            // 
            // colPaymentInterval
            // 
            this.colPaymentInterval.AccessRoleIds = null;
            this.colPaymentInterval.ColumnWidthRate = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.colPaymentInterval.FieldName = "PaymentInterval";
            this.colPaymentInterval.IsVariableDisplayFormat = false;
            this.colPaymentInterval.Name = "colPaymentInterval";
            // 
            // colDueDate
            // 
            this.colDueDate.AccessRoleIds = null;
            this.colDueDate.ColumnWidthRate = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.colDueDate.FieldName = "DueDate";
            this.colDueDate.IsVariableDisplayFormat = false;
            this.colDueDate.Name = "colDueDate";
            // 
            // colAmount
            // 
            this.colAmount.AccessRoleIds = null;
            this.colAmount.ColumnWidthRate = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.colAmount.DisplayFormat.FormatString = "{0:n2}";
            this.colAmount.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Custom;
            this.colAmount.FieldName = "Amount";
            this.colAmount.IsVariableDisplayFormat = false;
            this.colAmount.Name = "colAmount";
            this.colAmount.Summary.AddRange(new DevExpress.XtraGrid.GridSummaryItem[] {
            new DevExpress.XtraGrid.GridColumnSummaryItem(DevExpress.Data.SummaryItemType.Sum, "Amount", "{0:n2)")});
            this.colAmount.Visible = true;
            this.colAmount.VisibleIndex = 1;
            this.colAmount.Width = 114;
            // 
            // colSalesTaxAmount
            // 
            this.colSalesTaxAmount.AccessRoleIds = null;
            this.colSalesTaxAmount.ColumnWidthRate = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.colSalesTaxAmount.DisplayFormat.FormatString = "{0:n2}";
            this.colSalesTaxAmount.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Custom;
            this.colSalesTaxAmount.FieldName = "SalesTaxAmount";
            this.colSalesTaxAmount.IsVariableDisplayFormat = false;
            this.colSalesTaxAmount.Name = "colSalesTaxAmount";
            this.colSalesTaxAmount.Summary.AddRange(new DevExpress.XtraGrid.GridSummaryItem[] {
            new DevExpress.XtraGrid.GridColumnSummaryItem(DevExpress.Data.SummaryItemType.Sum, "SalesTaxAmount", "{0:n2)")});
            // 
            // colSalesDiscount
            // 
            this.colSalesDiscount.AccessRoleIds = null;
            this.colSalesDiscount.ColumnWidthRate = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.colSalesDiscount.DisplayFormat.FormatString = "{0:n2}";
            this.colSalesDiscount.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Custom;
            this.colSalesDiscount.FieldName = "SalesDiscount";
            this.colSalesDiscount.IsVariableDisplayFormat = false;
            this.colSalesDiscount.Name = "colSalesDiscount";
            this.colSalesDiscount.Summary.AddRange(new DevExpress.XtraGrid.GridSummaryItem[] {
            new DevExpress.XtraGrid.GridColumnSummaryItem(DevExpress.Data.SummaryItemType.Sum, "SalesDiscount", "{0:n2)")});
            // 
            // colReference
            // 
            this.colReference.AccessRoleIds = null;
            this.colReference.ColumnWidthRate = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.colReference.FieldName = "Reference";
            this.colReference.IsVariableDisplayFormat = false;
            this.colReference.Name = "colReference";
            this.colReference.Visible = true;
            this.colReference.VisibleIndex = 4;
            this.colReference.Width = 106;
            // 
            // colAmountPaid
            // 
            this.colAmountPaid.AccessRoleIds = null;
            this.colAmountPaid.ColumnWidthRate = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.colAmountPaid.DisplayFormat.FormatString = "{0:n2}";
            this.colAmountPaid.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Custom;
            this.colAmountPaid.FieldName = "AmountPaid";
            this.colAmountPaid.IsVariableDisplayFormat = false;
            this.colAmountPaid.Name = "colAmountPaid";
            this.colAmountPaid.Summary.AddRange(new DevExpress.XtraGrid.GridSummaryItem[] {
            new DevExpress.XtraGrid.GridColumnSummaryItem(DevExpress.Data.SummaryItemType.Sum, "AmountPaid", "{0:n2)")});
            this.colAmountPaid.Visible = true;
            this.colAmountPaid.VisibleIndex = 2;
            this.colAmountPaid.Width = 120;
            // 
            // colBalance
            // 
            this.colBalance.AccessRoleIds = null;
            this.colBalance.ColumnWidthRate = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.colBalance.DisplayFormat.FormatString = "{0:n2}";
            this.colBalance.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Custom;
            this.colBalance.FieldName = "Balance";
            this.colBalance.IsVariableDisplayFormat = false;
            this.colBalance.Name = "colBalance";
            this.colBalance.Summary.AddRange(new DevExpress.XtraGrid.GridSummaryItem[] {
            new DevExpress.XtraGrid.GridColumnSummaryItem(DevExpress.Data.SummaryItemType.Sum, "Balance", "{0:n2}")});
            this.colBalance.Visible = true;
            this.colBalance.VisibleIndex = 3;
            this.colBalance.Width = 106;
            // 
            // colAmountPending
            // 
            this.colAmountPending.AccessRoleIds = null;
            this.colAmountPending.ColumnWidthRate = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.colAmountPending.DisplayFormat.FormatString = "{0:n2}";
            this.colAmountPending.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Custom;
            this.colAmountPending.FieldName = "AmountPending";
            this.colAmountPending.IsVariableDisplayFormat = false;
            this.colAmountPending.Name = "colAmountPending";
            this.colAmountPending.Summary.AddRange(new DevExpress.XtraGrid.GridSummaryItem[] {
            new DevExpress.XtraGrid.GridColumnSummaryItem(DevExpress.Data.SummaryItemType.Sum, "AmountPending", "{0:n2)")});
            // 
            // colDateLastPaid
            // 
            this.colDateLastPaid.AccessRoleIds = null;
            this.colDateLastPaid.ColumnWidthRate = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.colDateLastPaid.FieldName = "DateLastPaid";
            this.colDateLastPaid.IsVariableDisplayFormat = false;
            this.colDateLastPaid.Name = "colDateLastPaid";
            // 
            // colIsCancelled
            // 
            this.colIsCancelled.AccessRoleIds = null;
            this.colIsCancelled.ColumnWidthRate = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.colIsCancelled.FieldName = "IsCancelled";
            this.colIsCancelled.IsVariableDisplayFormat = false;
            this.colIsCancelled.Name = "colIsCancelled";
            // 
            // colAccountId
            // 
            this.colAccountId.AccessRoleIds = null;
            this.colAccountId.ColumnWidthRate = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.colAccountId.FieldName = "AccountId";
            this.colAccountId.IsVariableDisplayFormat = false;
            this.colAccountId.Name = "colAccountId";
            // 
            // colCustomerName
            // 
            this.colCustomerName.AccessRoleIds = null;
            this.colCustomerName.ColumnWidthRate = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.colCustomerName.FieldName = "CustomerName";
            this.colCustomerName.IsVariableDisplayFormat = false;
            this.colCustomerName.Name = "colCustomerName";
            // 
            // colShortname
            // 
            this.colShortname.AccessRoleIds = null;
            this.colShortname.ColumnWidthRate = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.colShortname.FieldName = "Shortname";
            this.colShortname.IsVariableDisplayFormat = false;
            this.colShortname.Name = "colShortname";
            // 
            // colCustomerReference
            // 
            this.colCustomerReference.AccessRoleIds = null;
            this.colCustomerReference.ColumnWidthRate = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.colCustomerReference.FieldName = "CustomerReference";
            this.colCustomerReference.IsVariableDisplayFormat = false;
            this.colCustomerReference.Name = "colCustomerReference";
            this.colCustomerReference.Visible = true;
            this.colCustomerReference.VisibleIndex = 5;
            this.colCustomerReference.Width = 112;
            // 
            // gridControl2
            // 
            this.gridControl2.ContextMenuStrip = this.contextMenuStrip1;
            this.gridControl2.DatabaseObjectName = null;
            this.gridControl2.DatabaseObjectType = null;
            this.gridControl2.DataSource = this.customerLedgerViewBindingSource;
            this.gridControl2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.gridControl2.GridViewWidth = 0;
            this.gridControl2.Location = new System.Drawing.Point(0, 0);
            this.gridControl2.MainView = this.gridView2;
            this.gridControl2.Name = "gridControl2";
            this.gridControl2.ParentFormName = "xfrmBaseForm";
            this.gridControl2.session = null;
            this.gridControl2.Size = new System.Drawing.Size(0, 0);
            this.gridControl2.TabIndex = 1;
            this.gridControl2.ViewCollection.AddRange(new DevExpress.XtraGrid.Views.Base.BaseView[] {
            this.gridView2});
            // 
            // gridView2
            // 
            this.gridView2.Appearance.ColumnFilterButton.BackColor = System.Drawing.Color.Orange;
            this.gridView2.Appearance.ColumnFilterButton.BorderColor = System.Drawing.Color.Orange;
            this.gridView2.Appearance.ColumnFilterButton.ForeColor = System.Drawing.Color.DarkOrange;
            this.gridView2.Appearance.ColumnFilterButton.Options.UseBackColor = true;
            this.gridView2.Appearance.ColumnFilterButton.Options.UseBorderColor = true;
            this.gridView2.Appearance.ColumnFilterButton.Options.UseForeColor = true;
            this.gridView2.Appearance.ColumnFilterButtonActive.BackColor = System.Drawing.Color.DarkOrange;
            this.gridView2.Appearance.ColumnFilterButtonActive.BorderColor = System.Drawing.Color.DarkOrange;
            this.gridView2.Appearance.ColumnFilterButtonActive.ForeColor = System.Drawing.Color.White;
            this.gridView2.Appearance.ColumnFilterButtonActive.Options.UseBackColor = true;
            this.gridView2.Appearance.ColumnFilterButtonActive.Options.UseBorderColor = true;
            this.gridView2.Appearance.ColumnFilterButtonActive.Options.UseForeColor = true;
            this.gridView2.Appearance.Empty.BackColor = System.Drawing.Color.LightSkyBlue;
            this.gridView2.Appearance.Empty.BackColor2 = System.Drawing.Color.SkyBlue;
            this.gridView2.Appearance.Empty.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.BackwardDiagonal;
            this.gridView2.Appearance.Empty.Options.UseBackColor = true;
            this.gridView2.Appearance.EvenRow.BackColor = System.Drawing.Color.Linen;
            this.gridView2.Appearance.EvenRow.BackColor2 = System.Drawing.Color.AntiqueWhite;
            this.gridView2.Appearance.EvenRow.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.ForwardDiagonal;
            this.gridView2.Appearance.EvenRow.Options.UseBackColor = true;
            this.gridView2.Appearance.FilterCloseButton.BackColor = System.Drawing.Color.Orange;
            this.gridView2.Appearance.FilterCloseButton.BorderColor = System.Drawing.Color.Orange;
            this.gridView2.Appearance.FilterCloseButton.Options.UseBackColor = true;
            this.gridView2.Appearance.FilterCloseButton.Options.UseBorderColor = true;
            this.gridView2.Appearance.FilterPanel.BackColor = System.Drawing.Color.DarkOrange;
            this.gridView2.Appearance.FilterPanel.BackColor2 = System.Drawing.Color.Orange;
            this.gridView2.Appearance.FilterPanel.Font = new System.Drawing.Font("Tahoma", 12F);
            this.gridView2.Appearance.FilterPanel.ForeColor = System.Drawing.Color.Black;
            this.gridView2.Appearance.FilterPanel.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.BackwardDiagonal;
            this.gridView2.Appearance.FilterPanel.Options.UseBackColor = true;
            this.gridView2.Appearance.FilterPanel.Options.UseFont = true;
            this.gridView2.Appearance.FilterPanel.Options.UseForeColor = true;
            this.gridView2.Appearance.FocusedRow.BackColor = System.Drawing.Color.RoyalBlue;
            this.gridView2.Appearance.FocusedRow.BackColor2 = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(192)))));
            this.gridView2.Appearance.FocusedRow.Font = new System.Drawing.Font("Tahoma", 12F);
            this.gridView2.Appearance.FocusedRow.ForeColor = System.Drawing.Color.White;
            this.gridView2.Appearance.FocusedRow.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.Vertical;
            this.gridView2.Appearance.FocusedRow.Options.UseBackColor = true;
            this.gridView2.Appearance.FocusedRow.Options.UseFont = true;
            this.gridView2.Appearance.FocusedRow.Options.UseForeColor = true;
            this.gridView2.Appearance.FooterPanel.BackColor = System.Drawing.Color.Orange;
            this.gridView2.Appearance.FooterPanel.BorderColor = System.Drawing.Color.Orange;
            this.gridView2.Appearance.FooterPanel.Font = new System.Drawing.Font("Tahoma", 12F);
            this.gridView2.Appearance.FooterPanel.Options.UseBackColor = true;
            this.gridView2.Appearance.FooterPanel.Options.UseBorderColor = true;
            this.gridView2.Appearance.FooterPanel.Options.UseFont = true;
            this.gridView2.Appearance.GroupButton.BackColor = System.Drawing.Color.Wheat;
            this.gridView2.Appearance.GroupButton.BorderColor = System.Drawing.Color.Wheat;
            this.gridView2.Appearance.GroupButton.Options.UseBackColor = true;
            this.gridView2.Appearance.GroupButton.Options.UseBorderColor = true;
            this.gridView2.Appearance.GroupFooter.BackColor = System.Drawing.Color.Wheat;
            this.gridView2.Appearance.GroupFooter.BorderColor = System.Drawing.Color.Wheat;
            this.gridView2.Appearance.GroupFooter.Font = new System.Drawing.Font("Tahoma", 12F);
            this.gridView2.Appearance.GroupFooter.Options.UseBackColor = true;
            this.gridView2.Appearance.GroupFooter.Options.UseBorderColor = true;
            this.gridView2.Appearance.GroupFooter.Options.UseFont = true;
            this.gridView2.Appearance.GroupPanel.BackColor = System.Drawing.Color.RoyalBlue;
            this.gridView2.Appearance.GroupPanel.ForeColor = System.Drawing.Color.White;
            this.gridView2.Appearance.GroupPanel.Options.UseBackColor = true;
            this.gridView2.Appearance.GroupPanel.Options.UseForeColor = true;
            this.gridView2.Appearance.GroupRow.BackColor = System.Drawing.Color.Wheat;
            this.gridView2.Appearance.GroupRow.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Bold);
            this.gridView2.Appearance.GroupRow.Options.UseBackColor = true;
            this.gridView2.Appearance.GroupRow.Options.UseFont = true;
            this.gridView2.Appearance.HeaderPanel.BackColor = System.Drawing.Color.Orange;
            this.gridView2.Appearance.HeaderPanel.BorderColor = System.Drawing.Color.Orange;
            this.gridView2.Appearance.HeaderPanel.Font = new System.Drawing.Font("Tahoma", 12F);
            this.gridView2.Appearance.HeaderPanel.Options.UseBackColor = true;
            this.gridView2.Appearance.HeaderPanel.Options.UseBorderColor = true;
            this.gridView2.Appearance.HeaderPanel.Options.UseFont = true;
            this.gridView2.Appearance.HideSelectionRow.BackColor = System.Drawing.Color.LightSlateGray;
            this.gridView2.Appearance.HideSelectionRow.Options.UseBackColor = true;
            this.gridView2.Appearance.HorzLine.BackColor = System.Drawing.Color.Tan;
            this.gridView2.Appearance.HorzLine.Options.UseBackColor = true;
            this.gridView2.Appearance.OddRow.BackColor = System.Drawing.Color.White;
            this.gridView2.Appearance.OddRow.Options.UseBackColor = true;
            this.gridView2.Appearance.Preview.BackColor = System.Drawing.Color.Khaki;
            this.gridView2.Appearance.Preview.BackColor2 = System.Drawing.Color.Cornsilk;
            this.gridView2.Appearance.Preview.Font = new System.Drawing.Font("Tahoma", 7.5F);
            this.gridView2.Appearance.Preview.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.BackwardDiagonal;
            this.gridView2.Appearance.Preview.Options.UseBackColor = true;
            this.gridView2.Appearance.Preview.Options.UseFont = true;
            this.gridView2.Appearance.Row.BackColor = System.Drawing.Color.White;
            this.gridView2.Appearance.Row.Font = new System.Drawing.Font("Tahoma", 12F);
            this.gridView2.Appearance.Row.Options.UseBackColor = true;
            this.gridView2.Appearance.Row.Options.UseFont = true;
            this.gridView2.Appearance.RowSeparator.BackColor = System.Drawing.Color.LightSkyBlue;
            this.gridView2.Appearance.RowSeparator.Options.UseBackColor = true;
            this.gridView2.Appearance.VertLine.BackColor = System.Drawing.Color.Tan;
            this.gridView2.Appearance.VertLine.Options.UseBackColor = true;
            this.gridView2.Columns.AddRange(new DevExpress.XtraGrid.Columns.GridColumn[] {
            this.gridColumn1,
            this.colPreviousBalance,
            this.colDebit,
            this.colCredit,
            this.colCurrentBalance,
            this.colDocReference,
            this.colPostedBy,
            this.colPosted,
            this.colRemarks,
            this.colCustomerLedgerId,
            this.colCustomerId1,
            this.colLastCustomerLedgerId,
            this.colDocumentId1});
            this.gridView2.GridControl = this.gridControl2;
            this.gridView2.GridViewVisibleWidth = 0;
            this.gridView2.IsLandscape = false;
            this.gridView2.IsLayoutChanged = false;
            this.gridView2.Name = "gridView2";
            this.gridView2.OptionsBehavior.Editable = false;
            this.gridView2.OptionsCustomization.AllowGroup = false;
            this.gridView2.OptionsPrint.PrintFilterInfo = true;
            this.gridView2.ParentFormName = "xfrmBaseForm";
            this.gridView2.ReportName = null;
            this.gridView2.session = null;
            this.gridView2.SortInfo.AddRange(new DevExpress.XtraGrid.Columns.GridColumnSortInfo[] {
            new DevExpress.XtraGrid.Columns.GridColumnSortInfo(this.colCustomerLedgerId, DevExpress.Data.ColumnSortOrder.Descending)});
            this.gridView2.SourceViewName = null;
            this.gridView2.ViewSubTitle = null;
            this.gridView2.ViewTitle = null;
            this.gridView2.XMLGridLayoutPath = null;
            // 
            // gridColumn1
            // 
            this.gridColumn1.AccessRoleIds = null;
            this.gridColumn1.AppearanceCell.Options.UseTextOptions = true;
            this.gridColumn1.AppearanceCell.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.gridColumn1.ColumnWidthRate = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.gridColumn1.DisplayFormat.FormatString = "d";
            this.gridColumn1.DisplayFormat.FormatType = DevExpress.Utils.FormatType.DateTime;
            this.gridColumn1.FieldName = "TransactionDate";
            this.gridColumn1.IsVariableDisplayFormat = false;
            this.gridColumn1.Name = "gridColumn1";
            this.gridColumn1.Visible = true;
            this.gridColumn1.VisibleIndex = 0;
            this.gridColumn1.Width = 115;
            // 
            // colPreviousBalance
            // 
            this.colPreviousBalance.AccessRoleIds = null;
            this.colPreviousBalance.AppearanceCell.Options.UseTextOptions = true;
            this.colPreviousBalance.AppearanceCell.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far;
            this.colPreviousBalance.AppearanceHeader.Options.UseTextOptions = true;
            this.colPreviousBalance.AppearanceHeader.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far;
            this.colPreviousBalance.ColumnWidthRate = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.colPreviousBalance.DisplayFormat.FormatString = "{0:n2}";
            this.colPreviousBalance.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Custom;
            this.colPreviousBalance.FieldName = "PreviousBalance";
            this.colPreviousBalance.IsVariableDisplayFormat = false;
            this.colPreviousBalance.Name = "colPreviousBalance";
            this.colPreviousBalance.Visible = true;
            this.colPreviousBalance.VisibleIndex = 1;
            this.colPreviousBalance.Width = 132;
            // 
            // colDebit
            // 
            this.colDebit.AccessRoleIds = null;
            this.colDebit.AppearanceCell.Options.UseTextOptions = true;
            this.colDebit.AppearanceCell.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far;
            this.colDebit.AppearanceHeader.Options.UseTextOptions = true;
            this.colDebit.AppearanceHeader.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far;
            this.colDebit.ColumnWidthRate = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.colDebit.DisplayFormat.FormatString = "{0:n2}";
            this.colDebit.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Custom;
            this.colDebit.FieldName = "Debit";
            this.colDebit.IsVariableDisplayFormat = false;
            this.colDebit.Name = "colDebit";
            this.colDebit.Summary.AddRange(new DevExpress.XtraGrid.GridSummaryItem[] {
            new DevExpress.XtraGrid.GridColumnSummaryItem(DevExpress.Data.SummaryItemType.Sum, "Debit", "{0:n2}")});
            this.colDebit.Visible = true;
            this.colDebit.VisibleIndex = 2;
            this.colDebit.Width = 132;
            // 
            // colCredit
            // 
            this.colCredit.AccessRoleIds = null;
            this.colCredit.AppearanceCell.Options.UseTextOptions = true;
            this.colCredit.AppearanceCell.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far;
            this.colCredit.AppearanceHeader.Options.UseTextOptions = true;
            this.colCredit.AppearanceHeader.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far;
            this.colCredit.ColumnWidthRate = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.colCredit.DisplayFormat.FormatString = "{0:n2}";
            this.colCredit.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Custom;
            this.colCredit.FieldName = "Credit";
            this.colCredit.IsVariableDisplayFormat = false;
            this.colCredit.Name = "colCredit";
            this.colCredit.Summary.AddRange(new DevExpress.XtraGrid.GridSummaryItem[] {
            new DevExpress.XtraGrid.GridColumnSummaryItem(DevExpress.Data.SummaryItemType.Sum, "Credit", "{0:n2}")});
            this.colCredit.Visible = true;
            this.colCredit.VisibleIndex = 3;
            this.colCredit.Width = 132;
            // 
            // colCurrentBalance
            // 
            this.colCurrentBalance.AccessRoleIds = null;
            this.colCurrentBalance.AppearanceCell.Options.UseTextOptions = true;
            this.colCurrentBalance.AppearanceCell.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far;
            this.colCurrentBalance.AppearanceHeader.Options.UseTextOptions = true;
            this.colCurrentBalance.AppearanceHeader.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far;
            this.colCurrentBalance.ColumnWidthRate = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.colCurrentBalance.DisplayFormat.FormatString = "{0:n2}";
            this.colCurrentBalance.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Custom;
            this.colCurrentBalance.FieldName = "CurrentBalance";
            this.colCurrentBalance.IsVariableDisplayFormat = false;
            this.colCurrentBalance.Name = "colCurrentBalance";
            this.colCurrentBalance.Visible = true;
            this.colCurrentBalance.VisibleIndex = 4;
            this.colCurrentBalance.Width = 132;
            // 
            // colDocReference
            // 
            this.colDocReference.AccessRoleIds = null;
            this.colDocReference.ColumnWidthRate = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.colDocReference.FieldName = "DocReference";
            this.colDocReference.IsVariableDisplayFormat = false;
            this.colDocReference.Name = "colDocReference";
            this.colDocReference.Visible = true;
            this.colDocReference.VisibleIndex = 5;
            this.colDocReference.Width = 132;
            // 
            // colPostedBy
            // 
            this.colPostedBy.AccessRoleIds = null;
            this.colPostedBy.ColumnWidthRate = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.colPostedBy.FieldName = "PostedBy";
            this.colPostedBy.IsVariableDisplayFormat = false;
            this.colPostedBy.Name = "colPostedBy";
            this.colPostedBy.Visible = true;
            this.colPostedBy.VisibleIndex = 6;
            this.colPostedBy.Width = 132;
            // 
            // colPosted
            // 
            this.colPosted.AccessRoleIds = null;
            this.colPosted.ColumnWidthRate = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.colPosted.FieldName = "Posted";
            this.colPosted.IsVariableDisplayFormat = false;
            this.colPosted.Name = "colPosted";
            this.colPosted.Visible = true;
            this.colPosted.VisibleIndex = 7;
            this.colPosted.Width = 113;
            // 
            // colRemarks
            // 
            this.colRemarks.AccessRoleIds = null;
            this.colRemarks.ColumnWidthRate = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.colRemarks.FieldName = "Remarks";
            this.colRemarks.IsVariableDisplayFormat = false;
            this.colRemarks.Name = "colRemarks";
            this.colRemarks.Visible = true;
            this.colRemarks.VisibleIndex = 8;
            this.colRemarks.Width = 136;
            // 
            // colCustomerLedgerId
            // 
            this.colCustomerLedgerId.AccessRoleIds = null;
            this.colCustomerLedgerId.Caption = "Ledger#";
            this.colCustomerLedgerId.ColumnWidthRate = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.colCustomerLedgerId.FieldName = "CustomerLedgerId";
            this.colCustomerLedgerId.IsVariableDisplayFormat = false;
            this.colCustomerLedgerId.Name = "colCustomerLedgerId";
            this.colCustomerLedgerId.Visible = true;
            this.colCustomerLedgerId.VisibleIndex = 9;
            this.colCustomerLedgerId.Width = 42;
            // 
            // colCustomerId1
            // 
            this.colCustomerId1.AccessRoleIds = null;
            this.colCustomerId1.ColumnWidthRate = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.colCustomerId1.FieldName = "CustomerId";
            this.colCustomerId1.IsVariableDisplayFormat = false;
            this.colCustomerId1.Name = "colCustomerId1";
            // 
            // colLastCustomerLedgerId
            // 
            this.colLastCustomerLedgerId.AccessRoleIds = null;
            this.colLastCustomerLedgerId.ColumnWidthRate = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.colLastCustomerLedgerId.FieldName = "LastCustomerLedgerId";
            this.colLastCustomerLedgerId.IsVariableDisplayFormat = false;
            this.colLastCustomerLedgerId.Name = "colLastCustomerLedgerId";
            // 
            // colDocumentId1
            // 
            this.colDocumentId1.AccessRoleIds = null;
            this.colDocumentId1.ColumnWidthRate = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.colDocumentId1.FieldName = "DocumentId";
            this.colDocumentId1.IsVariableDisplayFormat = false;
            this.colDocumentId1.Name = "colDocumentId1";
            // 
            // accountsReceivableTradeBindingSource
            // 
            this.accountsReceivableTradeBindingSource.DataSource = this.xpDataViewARRegister1;
            this.accountsReceivableTradeBindingSource.Filter = "Balance <> 0";
            this.accountsReceivableTradeBindingSource.Position = 0;
            this.accountsReceivableTradeBindingSource.Sort = "";
            // 
            // xpDataViewCustomerLedger
            // 
            this.xpDataViewCustomerLedger.Properties.AddRange(new DevExpress.Xpo.DataViewProperty[] {
            new DevExpress.Xpo.DataViewProperty("CustomerLedgerId", typeof(int)),
            new DevExpress.Xpo.DataViewProperty("DocumentId", typeof(int)),
            new DevExpress.Xpo.DataViewProperty("CustomerId", typeof(int)),
            new DevExpress.Xpo.DataViewProperty("TransactionDate", typeof(System.DateTime)),
            new DevExpress.Xpo.DataViewProperty("PreviousBalance", typeof(decimal)),
            new DevExpress.Xpo.DataViewProperty("Debit", typeof(decimal)),
            new DevExpress.Xpo.DataViewProperty("Credit", typeof(decimal)),
            new DevExpress.Xpo.DataViewProperty("CurrentBalance", typeof(decimal)),
            new DevExpress.Xpo.DataViewProperty("DocReference", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("PostedBy", typeof(int)),
            new DevExpress.Xpo.DataViewProperty("Posted", typeof(System.DateTime)),
            new DevExpress.Xpo.DataViewProperty("Remarks", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("LastCustomerLedgerId", typeof(int)),
            new DevExpress.Xpo.DataViewProperty("OptimisticLockField", typeof(int)),
            new DevExpress.Xpo.DataViewProperty("GCRecord", typeof(int))});
            // 
            // xfrmAR_Invoices
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1310, 684);
            this.ContextMenuStrip = this.contextMenuStrip1;
            this.Controls.Add(this.panelControl1);
            this.Controls.Add(this.ribbonControl1);
            this.Margin = new System.Windows.Forms.Padding(4, 6, 4, 6);
            this.Name = "xfrmAR_Invoices";
            this.Text = "A/R Entries";
            this.OnRestoreLayoutActivatedEvent += new McREAD.Utilities.xfrmBaseForm.OnRestoreLayoutActivatedEventHandler(this.xfrmAR_Invoices_OnRestoreLayoutActivatedEvent);
            this.OnSaveLayoutActivatedEvent += new McREAD.Utilities.xfrmBaseForm.OnSaveLayoutActivatedEventHandler(this.xfrmAR_Invoices_OnSaveLayoutActivatedEvent);
            this.OnAcceptActivatedEvent += new McREAD.Utilities.xfrmBaseForm.OnAcceptActivatedEventHandler(this.xfrmAR_Invoices_OnAcceptActivatedEvent);
            this.Load += new System.EventHandler(this.xfrmAREntry_Load);
            this.Controls.SetChildIndex(this.ribbonControl1, 0);
            this.Controls.SetChildIndex(this.panelControl1, 0);
            this.Controls.SetChildIndex(this.ribbonStatusBar0, 0);
            this.Controls.SetChildIndex(this.ribbonControl0, 0);
            this.Controls.SetChildIndex(this.panelControl0, 0);
            ((System.ComponentModel.ISupportInitialize)(this.barAndDockingController0)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.defaultBarAndDockingController0.Controller)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.printingSystem0)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.ribbonControl0)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.panelControl0)).EndInit();
            this.panelControl0.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.progressBarControl0.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.ribbonControl1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.panelControl1)).EndInit();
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
            ((System.ComponentModel.ISupportInitialize)(this.splitContainerControlData.Panel1)).EndInit();
            this.splitContainerControlData.Panel1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.splitContainerControlData.Panel2)).EndInit();
            this.splitContainerControlData.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.splitContainerControlData)).EndInit();
            this.splitContainerControlData.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.gridControl1)).EndInit();
            this.contextMenuStrip1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.xpDataViewARRegister1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridView1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridControl2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.customerLedgerViewBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridView2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.accountsReceivableTradeBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.xpDataViewCustomerLedger)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private DevExpress.XtraBars.Ribbon.RibbonControl ribbonControl1;
        private DevExpress.XtraBars.BarButtonItem iSave;
        private DevExpress.XtraBars.BarButtonItem iClose;
        private DevExpress.XtraBars.Ribbon.RibbonPage ribbonPage1;
        private DevExpress.XtraBars.Ribbon.RibbonPageGroup ribbonPageGroup1;
        private DevExpress.XtraEditors.PanelControl panelControl1;
        private DevExpress.XtraEditors.SplitContainerControl splitContainerControl1;
        private Enterprise.Controls.DerivedClasses.McGridView gridView1;
       // private EnterpriseDataset enterpriseDataset;
        private System.Windows.Forms.BindingSource accountsReceivableTradeBindingSource;
       // private EnterpriseDatasetTableAdapters.AccountsReceivableTradeTableAdapter accountsReceivableTradeTableAdapter;
        private DevExpress.XtraEditors.SplitContainerControl splitContainerControlData;
        protected Enterprise.Controls.DerivedClasses.McGridControl gridControl2;
        protected Enterprise.Controls.DerivedClasses.McGridView gridView2;
        private Enterprise.Controls.DerivedClasses.McGridColumn gridColumn1;
        private Enterprise.Controls.DerivedClasses.McGridColumn colPreviousBalance;
        private Enterprise.Controls.DerivedClasses.McGridColumn colDebit;
        private Enterprise.Controls.DerivedClasses.McGridColumn colCredit;
        private Enterprise.Controls.DerivedClasses.McGridColumn colCurrentBalance;
        private Enterprise.Controls.DerivedClasses.McGridColumn colDocReference;
        private Enterprise.Controls.DerivedClasses.McGridColumn colPostedBy;
        private Enterprise.Controls.DerivedClasses.McGridColumn colPosted;
        private Enterprise.Controls.DerivedClasses.McGridColumn colRemarks;
        private Enterprise.Controls.DerivedClasses.McGridColumn colCustomerLedgerId;
        private DevExpress.Xpo.XPDataView xpDataViewCustomerLedger;
        private Enterprise.Controls.DerivedClasses.McGridColumn colCustomerId1;
        private Enterprise.Controls.DerivedClasses.McGridColumn colLastCustomerLedgerId;
        private Enterprise.Controls.DerivedClasses.McGridColumn colDocumentId1;
        private System.Windows.Forms.BindingSource customerLedgerViewBindingSource;
        //private EnterpriseDatasetTableAdapters.CustomerLedgerViewTableAdapter customerLedgerViewTableAdapter;
        private System.Windows.Forms.ContextMenuStrip contextMenuStrip1;
        private System.Windows.Forms.ToolStripMenuItem viewUnpaidAccountsToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem viewCustomerLedgerToolStripMenuItem;
        private DevExpress.XtraBars.BarButtonItem iNewAR;
        private DevExpress.XtraEditors.SplitContainerControl splitContainerControl2;
        private Controls.xctlCashReceiptDetails xctlCashReceiptDetails1;
        private Controls.InheritedControls.xpDataViewARRegister xpDataViewARRegister1;
        private Enterprise.Controls.DerivedClasses.McGridColumn colDocumentId;
        private Enterprise.Controls.DerivedClasses.McGridColumn colSalesHeaderId;
        private Enterprise.Controls.DerivedClasses.McGridColumn colContactId;
        private Enterprise.Controls.DerivedClasses.McGridColumn colDocNo;
        private Enterprise.Controls.DerivedClasses.McGridColumn colTransactionDate;
        private Enterprise.Controls.DerivedClasses.McGridColumn colCustomerId;
        private Enterprise.Controls.DerivedClasses.McGridColumn colCollectorId;
        private Enterprise.Controls.DerivedClasses.McGridColumn colPaymentInterval;
        private Enterprise.Controls.DerivedClasses.McGridColumn colDueDate;
        private Enterprise.Controls.DerivedClasses.McGridColumn colAmount;
        private Enterprise.Controls.DerivedClasses.McGridColumn colSalesTaxAmount;
        private Enterprise.Controls.DerivedClasses.McGridColumn colSalesDiscount;
        private Enterprise.Controls.DerivedClasses.McGridColumn colReference;
        private Enterprise.Controls.DerivedClasses.McGridColumn colAmountPaid;
        private Enterprise.Controls.DerivedClasses.McGridColumn colBalance;
        private Enterprise.Controls.DerivedClasses.McGridColumn colAmountPending;
        private Enterprise.Controls.DerivedClasses.McGridColumn colDateLastPaid;
        private Enterprise.Controls.DerivedClasses.McGridColumn colIsCancelled;
        private Enterprise.Controls.DerivedClasses.McGridColumn colAccountId;
        private Enterprise.Controls.DerivedClasses.McGridColumn colCustomerName;
        private Enterprise.Controls.DerivedClasses.McGridColumn colShortname;
        private Enterprise.Controls.DerivedClasses.McGridColumn colCustomerReference;
        private DevExpress.XtraBars.BarButtonItem iEditAR;
        private DevExpress.XtraBars.BarButtonItem iClearEntries;
        private DevExpress.XtraBars.BarButtonItem iRefresh;
        private DevExpress.XtraBars.BarButtonItem iCancelAR;
        private DevExpress.XtraBars.BarButtonItem iSaveLayout;
        private DevExpress.XtraBars.BarSubItem barSubItem1;
        private DevExpress.XtraBars.BarButtonItem iRestoreLayout;
        private DevExpress.XtraBars.BarButtonItem iRestoreDefaultLayout;
        public DevExpress.XtraBars.BarCheckItem iPaidAccountsOnly;
        public xctlAREntry xctlAREntry1;
        public DerivedClasses.McGridControl gridControl1;
    }
}