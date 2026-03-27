namespace McREAD.Utilities
{
    partial class xfrmBaseForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(xfrmBaseForm));
            this.barAndDockingController0 = new DevExpress.XtraBars.BarAndDockingController();
            this.defaultBarAndDockingController0 = new DevExpress.XtraBars.DefaultBarAndDockingController();
            this.ribbonStatusBar0 = new DevExpress.XtraBars.Ribbon.RibbonStatusBar();
            this.ribbonControl0 = new DevExpress.XtraBars.Ribbon.RibbonControl();
            this.iPrintPreview = new DevExpress.XtraBars.BarButtonItem();
            this.iNew = new DevExpress.XtraBars.BarButtonItem();
            this.iClose = new DevExpress.XtraBars.BarButtonItem();
            this.iSave = new DevExpress.XtraBars.BarButtonItem();
            this.iPrint = new DevExpress.XtraBars.BarButtonItem();
            this.bsiUtil = new DevExpress.XtraBars.BarSubItem();
            this.iSaveToXML = new DevExpress.XtraBars.BarButtonItem();
            this.iRestoreLayout = new DevExpress.XtraBars.BarButtonItem();
            this.iDefaultLayout = new DevExpress.XtraBars.BarButtonItem();
            this.iDeleteLayout = new DevExpress.XtraBars.BarButtonItem();
            this.iRefresh = new DevExpress.XtraBars.BarButtonItem();
            this.iOK = new DevExpress.XtraBars.BarButtonItem();
            this.iEdit = new DevExpress.XtraBars.BarButtonItem();
            this.iDelete = new DevExpress.XtraBars.BarButtonItem();
            this.ribbonPage0 = new DevExpress.XtraBars.Ribbon.RibbonPage();
            this.ribbonPageGroup0 = new DevExpress.XtraBars.Ribbon.RibbonPageGroup();
            this.ribbonPageGroup01 = new DevExpress.XtraBars.Ribbon.RibbonPageGroup();
            this.panelControl0 = new DevExpress.XtraEditors.PanelControl();
            this.printingSystem0 = new DevExpress.XtraPrinting.PrintingSystem();
            this.printableComponentLink0 = new DevExpress.XtraPrinting.PrintableComponentLink();
            ((System.ComponentModel.ISupportInitialize)(this.barAndDockingController0)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.defaultBarAndDockingController0.Controller)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.ribbonControl0)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.panelControl0)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.printingSystem0)).BeginInit();
            this.SuspendLayout();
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
            // ribbonStatusBar0
            // 
            resources.ApplyResources(this.ribbonStatusBar0, "ribbonStatusBar0");
            this.ribbonStatusBar0.Name = "ribbonStatusBar0";
            this.ribbonStatusBar0.Ribbon = this.ribbonControl0;
            // 
            // ribbonControl0
            // 
            this.ribbonControl0.AllowCustomization = true;
            resources.ApplyResources(this.ribbonControl0, "ribbonControl0");
            this.ribbonControl0.Controller = this.barAndDockingController0;
            this.ribbonControl0.ExpandCollapseItem.Id = 0;
            this.ribbonControl0.Items.AddRange(new DevExpress.XtraBars.BarItem[] {
            this.ribbonControl0.ExpandCollapseItem,
            this.iPrintPreview,
            this.iNew,
            this.iClose,
            this.iSave,
            this.iPrint,
            this.bsiUtil,
            this.iSaveToXML,
            this.iRestoreLayout,
            this.iRefresh,
            this.iDefaultLayout,
            this.iDeleteLayout,
            this.iOK,
            this.iEdit,
            this.iDelete});
            this.ribbonControl0.MaxItemId = 15;
            this.ribbonControl0.Name = "ribbonControl0";
            this.ribbonControl0.PageHeaderItemLinks.Add(this.bsiUtil, true);
            this.ribbonControl0.Pages.AddRange(new DevExpress.XtraBars.Ribbon.RibbonPage[] {
            this.ribbonPage0});
            this.ribbonControl0.StatusBar = this.ribbonStatusBar0;
            // 
            // iPrintPreview
            // 
            resources.ApplyResources(this.iPrintPreview, "iPrintPreview");
            this.iPrintPreview.Id = 0;
            this.iPrintPreview.ImageOptions.LargeImage = global::McREAD.Utilities.Properties.Resources._007_PrintView_32x32_72;
            this.iPrintPreview.Name = "iPrintPreview";
            this.iPrintPreview.PaintStyle = DevExpress.XtraBars.BarItemPaintStyle.CaptionGlyph;
            this.iPrintPreview.ItemClick += new DevExpress.XtraBars.ItemClickEventHandler(this.iPrintPreview_ItemClick);
            // 
            // iNew
            // 
            resources.ApplyResources(this.iNew, "iNew");
            this.iNew.Id = 1;
            this.iNew.ImageOptions.LargeImage = global::McREAD.Utilities.Properties.Resources.Annotation_New;
            this.iNew.Name = "iNew";
            this.iNew.PaintStyle = DevExpress.XtraBars.BarItemPaintStyle.CaptionGlyph;
            this.iNew.Visibility = DevExpress.XtraBars.BarItemVisibility.Never;
            this.iNew.ItemClick += new DevExpress.XtraBars.ItemClickEventHandler(this.iNew_ItemClick);
            // 
            // iClose
            // 
            resources.ApplyResources(this.iClose, "iClose");
            this.iClose.Id = 3;
            this.iClose.ImageOptions.LargeImage = global::McREAD.Utilities.Properties.Resources._075b_UpFolder_32x32_72;
            this.iClose.Name = "iClose";
            this.iClose.ItemClick += new DevExpress.XtraBars.ItemClickEventHandler(this.iClose_ItemClick);
            // 
            // iSave
            // 
            resources.ApplyResources(this.iSave, "iSave");
            this.iSave.Id = 4;
            this.iSave.ImageOptions.LargeImage = global::McREAD.Utilities.Properties.Resources.base_floppydisk_32;
            this.iSave.Name = "iSave";
            this.iSave.Visibility = DevExpress.XtraBars.BarItemVisibility.Never;
            this.iSave.ItemClick += new DevExpress.XtraBars.ItemClickEventHandler(this.iSave_ItemClick);
            // 
            // iPrint
            // 
            resources.ApplyResources(this.iPrint, "iPrint");
            this.iPrint.Id = 5;
            this.iPrint.ImageOptions.LargeImage = global::McREAD.Utilities.Properties.Resources.Printer;
            this.iPrint.Name = "iPrint";
            this.iPrint.Visibility = DevExpress.XtraBars.BarItemVisibility.Never;
            this.iPrint.ItemClick += new DevExpress.XtraBars.ItemClickEventHandler(this.iPrint_ItemClick);
            // 
            // bsiUtil
            // 
            resources.ApplyResources(this.bsiUtil, "bsiUtil");
            this.bsiUtil.Id = 6;
            this.bsiUtil.ImageOptions.Image = ((System.Drawing.Image)(resources.GetObject("bsiUtil.ImageOptions.Image")));
            this.bsiUtil.ImageOptions.LargeImage = ((System.Drawing.Image)(resources.GetObject("bsiUtil.ImageOptions.LargeImage")));
            this.bsiUtil.LinksPersistInfo.AddRange(new DevExpress.XtraBars.LinkPersistInfo[] {
            new DevExpress.XtraBars.LinkPersistInfo(this.iSaveToXML),
            new DevExpress.XtraBars.LinkPersistInfo(this.iRestoreLayout),
            new DevExpress.XtraBars.LinkPersistInfo(this.iDefaultLayout),
            new DevExpress.XtraBars.LinkPersistInfo(this.iDeleteLayout)});
            this.bsiUtil.Name = "bsiUtil";
            this.bsiUtil.ItemDoubleClick += new DevExpress.XtraBars.ItemClickEventHandler(this.bsiUtil_ItemDoubleClick);
            // 
            // iSaveToXML
            // 
            resources.ApplyResources(this.iSaveToXML, "iSaveToXML");
            this.iSaveToXML.Id = 7;
            this.iSaveToXML.ImageOptions.Image = ((System.Drawing.Image)(resources.GetObject("iSaveToXML.ImageOptions.Image")));
            this.iSaveToXML.ImageOptions.LargeImage = ((System.Drawing.Image)(resources.GetObject("iSaveToXML.ImageOptions.LargeImage")));
            this.iSaveToXML.Name = "iSaveToXML";
            this.iSaveToXML.ItemClick += new DevExpress.XtraBars.ItemClickEventHandler(this.iSaveToXML_ItemClick);
            // 
            // iRestoreLayout
            // 
            resources.ApplyResources(this.iRestoreLayout, "iRestoreLayout");
            this.iRestoreLayout.Id = 8;
            this.iRestoreLayout.ImageOptions.Image = global::McREAD.Utilities.Properties.Resources.OpenSelectedItemHS;
            this.iRestoreLayout.Name = "iRestoreLayout";
            this.iRestoreLayout.ItemClick += new DevExpress.XtraBars.ItemClickEventHandler(this.iRestoreLayout_ItemClick);
            // 
            // iDefaultLayout
            // 
            resources.ApplyResources(this.iDefaultLayout, "iDefaultLayout");
            this.iDefaultLayout.Id = 10;
            this.iDefaultLayout.ImageOptions.Image = global::McREAD.Utilities.Properties.Resources.PreviousPageHS;
            this.iDefaultLayout.Name = "iDefaultLayout";
            this.iDefaultLayout.ItemClick += new DevExpress.XtraBars.ItemClickEventHandler(this.iDefaultLayout_ItemClick);
            // 
            // iDeleteLayout
            // 
            resources.ApplyResources(this.iDeleteLayout, "iDeleteLayout");
            this.iDeleteLayout.Id = 11;
            this.iDeleteLayout.ImageOptions.Image = ((System.Drawing.Image)(resources.GetObject("iDeleteLayout.ImageOptions.Image")));
            this.iDeleteLayout.ImageOptions.LargeImage = ((System.Drawing.Image)(resources.GetObject("iDeleteLayout.ImageOptions.LargeImage")));
            this.iDeleteLayout.Name = "iDeleteLayout";
            this.iDeleteLayout.ItemClick += new DevExpress.XtraBars.ItemClickEventHandler(this.iDeleteLayout_ItemClick);
            // 
            // iRefresh
            // 
            resources.ApplyResources(this.iRefresh, "iRefresh");
            this.iRefresh.Id = 9;
            this.iRefresh.ImageOptions.Image = global::McREAD.Utilities.Properties.Resources.RefreshDocViewHS;
            this.iRefresh.ImageOptions.LargeImage = global::McREAD.Utilities.Properties.Resources.WispRefresh;
            this.iRefresh.Name = "iRefresh";
            this.iRefresh.Visibility = DevExpress.XtraBars.BarItemVisibility.Never;
            this.iRefresh.ItemClick += new DevExpress.XtraBars.ItemClickEventHandler(this.iRefresh_ItemClick);
            // 
            // iOK
            // 
            resources.ApplyResources(this.iOK, "iOK");
            this.iOK.Id = 12;
            this.iOK.ImageOptions.Image = ((System.Drawing.Image)(resources.GetObject("iOK.ImageOptions.Image")));
            this.iOK.ImageOptions.LargeImage = ((System.Drawing.Image)(resources.GetObject("iOK.ImageOptions.LargeImage")));
            this.iOK.Name = "iOK";
            this.iOK.Visibility = DevExpress.XtraBars.BarItemVisibility.Never;
            this.iOK.ItemClick += new DevExpress.XtraBars.ItemClickEventHandler(this.iOK_ItemClick);
            // 
            // iEdit
            // 
            resources.ApplyResources(this.iEdit, "iEdit");
            this.iEdit.Id = 13;
            this.iEdit.ImageOptions.Image = ((System.Drawing.Image)(resources.GetObject("iEdit.ImageOptions.Image")));
            this.iEdit.ImageOptions.LargeImage = ((System.Drawing.Image)(resources.GetObject("iEdit.ImageOptions.LargeImage")));
            this.iEdit.Name = "iEdit";
            this.iEdit.Visibility = DevExpress.XtraBars.BarItemVisibility.Never;
            this.iEdit.ItemClick += new DevExpress.XtraBars.ItemClickEventHandler(this.iEdit_ItemClick);
            // 
            // iDelete
            // 
            resources.ApplyResources(this.iDelete, "iDelete");
            this.iDelete.Id = 14;
            this.iDelete.ImageOptions.Image = ((System.Drawing.Image)(resources.GetObject("iDelete.ImageOptions.Image")));
            this.iDelete.ImageOptions.LargeImage = ((System.Drawing.Image)(resources.GetObject("iDelete.ImageOptions.LargeImage")));
            this.iDelete.Name = "iDelete";
            this.iDelete.Visibility = DevExpress.XtraBars.BarItemVisibility.Never;
            this.iDelete.ItemClick += new DevExpress.XtraBars.ItemClickEventHandler(this.iDelete_ItemClick);
            // 
            // ribbonPage0
            // 
            this.ribbonPage0.Groups.AddRange(new DevExpress.XtraBars.Ribbon.RibbonPageGroup[] {
            this.ribbonPageGroup0,
            this.ribbonPageGroup01});
            this.ribbonPage0.Name = "ribbonPage0";
            // 
            // ribbonPageGroup0
            // 
            this.ribbonPageGroup0.ItemLinks.Add(this.iNew);
            this.ribbonPageGroup0.ItemLinks.Add(this.iSave);
            this.ribbonPageGroup0.ItemLinks.Add(this.iEdit);
            this.ribbonPageGroup0.ItemLinks.Add(this.iDelete);
            this.ribbonPageGroup0.ItemLinks.Add(this.iPrintPreview);
            this.ribbonPageGroup0.ItemLinks.Add(this.iPrint);
            this.ribbonPageGroup0.ItemLinks.Add(this.iRefresh);
            this.ribbonPageGroup0.ItemLinks.Add(this.iOK);
            this.ribbonPageGroup0.Name = "ribbonPageGroup0";
            // 
            // ribbonPageGroup01
            // 
            this.ribbonPageGroup01.ItemLinks.Add(this.iClose);
            this.ribbonPageGroup01.Name = "ribbonPageGroup01";
            // 
            // panelControl0
            // 
            resources.ApplyResources(this.panelControl0, "panelControl0");
            this.panelControl0.Name = "panelControl0";
            // 
            // printingSystem0
            // 
            this.printingSystem0.Links.AddRange(new object[] {
            this.printableComponentLink0});
            this.printingSystem0.BeforeBuildPages += new System.EventHandler(this.printingSystem1_BeforeBuildPages);
            // 
            // printableComponentLink0
            // 
            this.printableComponentLink0.PrintingSystemBase = this.printingSystem0;
            this.printableComponentLink0.CreateMarginalFooterArea += new DevExpress.XtraPrinting.CreateAreaEventHandler(this.printableComponentLink1_CreateMarginalFooterArea);
            this.printableComponentLink0.CreateReportHeaderArea += new DevExpress.XtraPrinting.CreateAreaEventHandler(this.printableComponentLink1_CreateReportHeaderArea);
            // 
            // xfrmBaseForm
            // 
            resources.ApplyResources(this, "$this");
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.panelControl0);
            this.Controls.Add(this.ribbonControl0);
            this.Controls.Add(this.ribbonStatusBar0);
            this.KeyPreview = true;
            this.Name = "xfrmBaseForm";
            this.OnShowWaitFormActivatedEvent += new McREAD.Utilities.xtraForm.OnShowWaitFormActivatedEventHandler(this.xfrmBaseForm_OnShowWaitFormActivatedEvent);
            this.OnCloseWaitFormActivatedEvent += new McREAD.Utilities.xtraForm.OnCloseWaitFormActivatedEventHandler(this.xfrmBaseForm_OnCloseWaitFormActivatedEvent);
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.xfrmBaseForm_FormClosing);
            this.Load += new System.EventHandler(this.xfrmBaseForm_Load);
            this.Shown += new System.EventHandler(this.xfrmBaseForm_Shown);
            this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.xfrmBaseForm_KeyDown);
            ((System.ComponentModel.ISupportInitialize)(this.barAndDockingController0)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.defaultBarAndDockingController0.Controller)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.ribbonControl0)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.panelControl0)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.printingSystem0)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        //public DevExpress.XtraBars.Ribbon.RibbonPageGroup ribbonPageGroup0;
        public DevExpress.XtraBars.BarButtonItem iSaveToXML;
        public DevExpress.XtraBars.BarButtonItem iRestoreLayout;
        public DevExpress.XtraPrinting.PrintableComponentLink printableComponentLink0;
        protected DevExpress.XtraBars.BarAndDockingController barAndDockingController0;
        protected DevExpress.XtraBars.DefaultBarAndDockingController defaultBarAndDockingController0;
        //protected DevExpress.XtraBars.Ribbon.RibbonPage ribbonPage0;
        protected DevExpress.XtraBars.BarButtonItem iPrint;
        protected DevExpress.XtraBars.BarButtonItem iPrintPreview;
        protected DevExpress.XtraBars.BarButtonItem iNew;
        protected DevExpress.XtraBars.BarButtonItem iClose;
        protected DevExpress.XtraBars.BarButtonItem iRefresh;
        protected DevExpress.XtraPrinting.PrintingSystem printingSystem0;
        protected DevExpress.XtraBars.BarSubItem bsiUtil;
        protected DevExpress.XtraBars.BarButtonItem iDefaultLayout;
        private DevExpress.XtraBars.BarButtonItem iDeleteLayout;
        protected DevExpress.XtraBars.BarButtonItem iSave;
        protected DevExpress.XtraBars.BarButtonItem iOK;
        protected DevExpress.XtraBars.BarButtonItem iEdit;
        protected DevExpress.XtraBars.BarButtonItem iDelete;
        public DevExpress.XtraBars.Ribbon.RibbonPageGroup ribbonPageGroup0;
        public DevExpress.XtraBars.Ribbon.RibbonControl ribbonControl0;
        public DevExpress.XtraEditors.PanelControl panelControl0;
        public DevExpress.XtraBars.Ribbon.RibbonStatusBar ribbonStatusBar0;
        public DevExpress.XtraBars.Ribbon.RibbonPage ribbonPage0;
        public DevExpress.XtraBars.Ribbon.RibbonPageGroup ribbonPageGroup01;
    }
}