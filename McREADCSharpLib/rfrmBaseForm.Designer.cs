namespace McREAD.Utilities
{
    partial class rfrmBaseForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(rfrmBaseForm));
            this.barAndDockingController1 = new DevExpress.XtraBars.BarAndDockingController(this.components);
            this.defaultBarAndDockingController1 = new DevExpress.XtraBars.DefaultBarAndDockingController(this.components);
            this.ribbonStatusBar1 = new DevExpress.XtraBars.Ribbon.RibbonStatusBar();
            this.ribbonControl1 = new DevExpress.XtraBars.Ribbon.RibbonControl();
            this.iPrintPreview = new DevExpress.XtraBars.BarButtonItem();
            this.iNew = new DevExpress.XtraBars.BarButtonItem();
            this.iClose = new DevExpress.XtraBars.BarButtonItem();
            this.iSave = new DevExpress.XtraBars.BarButtonItem();
            this.iPrint = new DevExpress.XtraBars.BarButtonItem();
            this.barSubItem1 = new DevExpress.XtraBars.BarSubItem();
            this.iSaveToXML = new DevExpress.XtraBars.BarButtonItem();
            this.iRestoreLayout = new DevExpress.XtraBars.BarButtonItem();
            this.iChangeFormCaption = new DevExpress.XtraBars.BarButtonItem();
            this.iRefresh = new DevExpress.XtraBars.BarButtonItem();
            this.barCheckItemTopMost = new DevExpress.XtraBars.BarCheckItem();
            this.ribbonPage1 = new DevExpress.XtraBars.Ribbon.RibbonPage();
            this.ribbonPageGroup1 = new DevExpress.XtraBars.Ribbon.RibbonPageGroup();
            this.ribbonPageGroup2 = new DevExpress.XtraBars.Ribbon.RibbonPageGroup();
            this.printingSystem1 = new DevExpress.XtraPrinting.PrintingSystem(this.components);
            ((System.ComponentModel.ISupportInitialize)(this.barAndDockingController1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.defaultBarAndDockingController1.Controller)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.ribbonControl1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.printingSystem1)).BeginInit();
            this.SuspendLayout();
            // 
            // barAndDockingController1
            // 
            this.barAndDockingController1.PropertiesBar.AllowLinkLighting = false;
            // 
            // defaultBarAndDockingController1
            // 
            this.defaultBarAndDockingController1.Controller.LookAndFeel.Style = DevExpress.LookAndFeel.LookAndFeelStyle.Flat;
            this.defaultBarAndDockingController1.Controller.LookAndFeel.UseDefaultLookAndFeel = false;
            this.defaultBarAndDockingController1.Controller.LookAndFeel.UseWindowsXPTheme = true;
            // 
            // ribbonStatusBar1
            // 
            this.ribbonStatusBar1.Location = new System.Drawing.Point(0, 610);
            this.ribbonStatusBar1.Name = "ribbonStatusBar1";
            this.ribbonStatusBar1.Ribbon = this.ribbonControl1;
            this.ribbonStatusBar1.Size = new System.Drawing.Size(1061, 27);
            // 
            // ribbonControl1
            // 
            this.ribbonControl1.AllowCustomization = true;
            this.ribbonControl1.ApplicationButtonText = null;
            this.ribbonControl1.Controller = this.barAndDockingController1;
            this.ribbonControl1.ExpandCollapseItem.Id = 0;
            this.ribbonControl1.Items.AddRange(new DevExpress.XtraBars.BarItem[] {
            this.ribbonControl1.ExpandCollapseItem,
            this.iPrintPreview,
            this.iNew,
            this.iClose,
            this.iSave,
            this.iPrint,
            this.barSubItem1,
            this.iSaveToXML,
            this.iRestoreLayout,
            this.iRefresh,
            this.barCheckItemTopMost,
            this.iChangeFormCaption});
            this.ribbonControl1.Location = new System.Drawing.Point(0, 0);
            this.ribbonControl1.MaxItemId = 12;
            this.ribbonControl1.Name = "ribbonControl1";
            this.ribbonControl1.PageHeaderItemLinks.Add(this.barSubItem1);
            this.ribbonControl1.PageHeaderItemLinks.Add(this.barCheckItemTopMost);
            this.ribbonControl1.Pages.AddRange(new DevExpress.XtraBars.Ribbon.RibbonPage[] {
            this.ribbonPage1});
            this.ribbonControl1.Size = new System.Drawing.Size(1061, 150);
            this.ribbonControl1.StatusBar = this.ribbonStatusBar1;
            // 
            // iPrintPreview
            // 
            this.iPrintPreview.Caption = "Print Preview";
            this.iPrintPreview.Id = 0;
            this.iPrintPreview.ImageOptions.LargeImage = global::McREAD.Utilities.Properties.Resources._007_PrintView_32x32_72;
            this.iPrintPreview.Name = "iPrintPreview";
            this.iPrintPreview.PaintStyle = DevExpress.XtraBars.BarItemPaintStyle.CaptionGlyph;
            this.iPrintPreview.ItemClick += new DevExpress.XtraBars.ItemClickEventHandler(this.iPrintPreview_ItemClick);
            // 
            // iNew
            // 
            this.iNew.Caption = "New";
            this.iNew.Id = 1;
            this.iNew.ImageOptions.LargeImage = global::McREAD.Utilities.Properties.Resources.Annotation_New;
            this.iNew.Name = "iNew";
            this.iNew.PaintStyle = DevExpress.XtraBars.BarItemPaintStyle.CaptionGlyph;
            this.iNew.Visibility = DevExpress.XtraBars.BarItemVisibility.Never;
            this.iNew.ItemClick += new DevExpress.XtraBars.ItemClickEventHandler(this.iNew_ItemClick);
            // 
            // iClose
            // 
            this.iClose.Caption = "Close";
            this.iClose.Id = 3;
            this.iClose.ImageOptions.LargeImage = global::McREAD.Utilities.Properties.Resources._075b_UpFolder_32x32_72;
            this.iClose.Name = "iClose";
            this.iClose.ItemClick += new DevExpress.XtraBars.ItemClickEventHandler(this.iClose_ItemClick);
            // 
            // iSave
            // 
            this.iSave.Caption = "Save";
            this.iSave.Id = 4;
            this.iSave.ImageOptions.LargeImage = global::McREAD.Utilities.Properties.Resources.base_floppydisk_32;
            this.iSave.Name = "iSave";
            this.iSave.Visibility = DevExpress.XtraBars.BarItemVisibility.Never;
            this.iSave.ItemClick += new DevExpress.XtraBars.ItemClickEventHandler(this.iSave_ItemClick);
            // 
            // iPrint
            // 
            this.iPrint.Caption = "Print";
            this.iPrint.Id = 5;
            this.iPrint.ImageOptions.LargeImage = global::McREAD.Utilities.Properties.Resources.Printer;
            this.iPrint.Name = "iPrint";
            this.iPrint.Visibility = DevExpress.XtraBars.BarItemVisibility.Never;
            this.iPrint.ItemClick += new DevExpress.XtraBars.ItemClickEventHandler(this.iPrint_ItemClick);
            // 
            // barSubItem1
            // 
            this.barSubItem1.Caption = "barSubItem1";
            this.barSubItem1.Id = 6;
            this.barSubItem1.LinksPersistInfo.AddRange(new DevExpress.XtraBars.LinkPersistInfo[] {
            new DevExpress.XtraBars.LinkPersistInfo(this.iSaveToXML),
            new DevExpress.XtraBars.LinkPersistInfo(this.iRestoreLayout),
            new DevExpress.XtraBars.LinkPersistInfo(this.iChangeFormCaption)});
            this.barSubItem1.Name = "barSubItem1";
            // 
            // iSaveToXML
            // 
            this.iSaveToXML.Caption = "Save Layout";
            this.iSaveToXML.Id = 7;
            this.iSaveToXML.ImageOptions.Image = global::McREAD.Utilities.Properties.Resources.SaveFormDesign;
            this.iSaveToXML.Name = "iSaveToXML";
            this.iSaveToXML.ItemClick += new DevExpress.XtraBars.ItemClickEventHandler(this.iSaveToXML_ItemClick);
            // 
            // iRestoreLayout
            // 
            this.iRestoreLayout.Caption = "Restore Layout";
            this.iRestoreLayout.Id = 8;
            this.iRestoreLayout.ImageOptions.Image = global::McREAD.Utilities.Properties.Resources.OpenSelectedItemHS;
            this.iRestoreLayout.Name = "iRestoreLayout";
            this.iRestoreLayout.ItemClick += new DevExpress.XtraBars.ItemClickEventHandler(this.iRestoreLayout_ItemClick);
            // 
            // iChangeFormCaption
            // 
            this.iChangeFormCaption.Caption = "Change Form Caption";
            this.iChangeFormCaption.Id = 11;
            this.iChangeFormCaption.ImageOptions.Image = ((System.Drawing.Image)(resources.GetObject("iChangeFormCaption.ImageOptions.Image")));
            this.iChangeFormCaption.ImageOptions.LargeImage = ((System.Drawing.Image)(resources.GetObject("iChangeFormCaption.ImageOptions.LargeImage")));
            this.iChangeFormCaption.Name = "iChangeFormCaption";
            this.iChangeFormCaption.ItemClick += new DevExpress.XtraBars.ItemClickEventHandler(this.iChangeFormCaption_ItemClick);
            // 
            // iRefresh
            // 
            this.iRefresh.Caption = "Refresh";
            this.iRefresh.Id = 9;
            this.iRefresh.ImageOptions.Image = global::McREAD.Utilities.Properties.Resources.RefreshDocViewHS;
            this.iRefresh.ImageOptions.LargeImage = global::McREAD.Utilities.Properties.Resources.WispRefresh;
            this.iRefresh.Name = "iRefresh";
            this.iRefresh.Visibility = DevExpress.XtraBars.BarItemVisibility.Never;
            this.iRefresh.ItemClick += new DevExpress.XtraBars.ItemClickEventHandler(this.iRefresh_ItemClick);
            // 
            // barCheckItemTopMost
            // 
            this.barCheckItemTopMost.Caption = "barCheckItem1";
            this.barCheckItemTopMost.Id = 10;
            this.barCheckItemTopMost.Name = "barCheckItemTopMost";
            this.barCheckItemTopMost.CheckedChanged += new DevExpress.XtraBars.ItemClickEventHandler(this.barCheckItemTopMost_CheckedChanged);
            // 
            // ribbonPage1
            // 
            this.ribbonPage1.Groups.AddRange(new DevExpress.XtraBars.Ribbon.RibbonPageGroup[] {
            this.ribbonPageGroup1,
            this.ribbonPageGroup2});
            this.ribbonPage1.Name = "ribbonPage1";
            // 
            // ribbonPageGroup1
            // 
            this.ribbonPageGroup1.ItemLinks.Add(this.iNew);
            this.ribbonPageGroup1.ItemLinks.Add(this.iSave);
            this.ribbonPageGroup1.ItemLinks.Add(this.iPrintPreview);
            this.ribbonPageGroup1.ItemLinks.Add(this.iPrint);
            this.ribbonPageGroup1.ItemLinks.Add(this.iRefresh);
            this.ribbonPageGroup1.Name = "ribbonPageGroup1";
            // 
            // ribbonPageGroup2
            // 
            this.ribbonPageGroup2.ItemLinks.Add(this.iClose);
            this.ribbonPageGroup2.Name = "ribbonPageGroup2";
            // 
            // rfrmBaseForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1061, 637);
            this.Controls.Add(this.ribbonControl1);
            this.Controls.Add(this.ribbonStatusBar1);
            this.Name = "rfrmBaseForm";
            ((System.ComponentModel.ISupportInitialize)(this.barAndDockingController1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.defaultBarAndDockingController1.Controller)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.ribbonControl1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.printingSystem1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        public DevExpress.XtraBars.Ribbon.RibbonStatusBar ribbonStatusBar1;
        public DevExpress.XtraBars.DefaultBarAndDockingController defaultBarAndDockingController1;
        protected DevExpress.XtraPrinting.PrintingSystem printingSystem1;
        public DevExpress.XtraBars.Ribbon.RibbonPageGroup ribbonPageGroup1;
        public DevExpress.XtraBars.Ribbon.RibbonPage ribbonPage1;
        public DevExpress.XtraBars.BarSubItem barSubItem1;
        public DevExpress.XtraBars.BarButtonItem iPrint;
        public DevExpress.XtraBars.BarButtonItem iPrintPreview;
        public DevExpress.XtraBars.BarButtonItem iNew;
        public DevExpress.XtraBars.BarButtonItem iSave;
        public DevExpress.XtraBars.BarButtonItem iClose;
        public DevExpress.XtraBars.BarButtonItem iSaveToXML;
        public DevExpress.XtraBars.BarButtonItem iRestoreLayout;
        public DevExpress.XtraBars.BarButtonItem iRefresh;
        private DevExpress.XtraBars.BarCheckItem barCheckItemTopMost;
        protected DevExpress.XtraBars.Ribbon.RibbonControl ribbonControl1;
        protected DevExpress.XtraBars.BarAndDockingController barAndDockingController1;
        private DevExpress.XtraBars.Ribbon.RibbonPageGroup ribbonPageGroup2;
        private DevExpress.XtraBars.BarButtonItem iChangeFormCaption;
    }
}