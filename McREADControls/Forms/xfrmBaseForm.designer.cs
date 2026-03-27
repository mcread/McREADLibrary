namespace Enterprise.Controls.Forms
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
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(xfrmBaseForm));
            DevExpress.XtraPrinting.Drawing.Watermark watermark1 = new DevExpress.XtraPrinting.Drawing.Watermark();
            DevExpress.Skins.SkinPaddingEdges skinPaddingEdges1 = new DevExpress.Skins.SkinPaddingEdges();
            this.ribbonPageGroup2 = new DevExpress.XtraBars.Ribbon.RibbonPageGroup();
            this.ribbonPageGroup3 = new DevExpress.XtraBars.Ribbon.RibbonPageGroup();
            this.ribbonPageGroupFonts = new DevExpress.XtraBars.Ribbon.RibbonPageGroup();
            this.barButtonItemFontBig = new DevExpress.XtraBars.BarButtonItem();
            this.barButtonItemFontSmall = new DevExpress.XtraBars.BarButtonItem();
            this.barStaticItemStatus = new DevExpress.XtraBars.BarStaticItem();
            this.iDeleteLayout = new DevExpress.XtraBars.BarButtonItem();
            this.ribbonPageGroupGridViewOptions = new DevExpress.XtraBars.Ribbon.RibbonPageGroup();
            this.iShowFooter = new DevExpress.XtraBars.BarCheckItem();
            this.iShowGroupFooter = new DevExpress.XtraBars.BarCheckItem();
            this.iSendSMS = new DevExpress.XtraBars.BarButtonItem();
            this.barManager0 = new DevExpress.XtraBars.BarManager(this.components);
            this.bar1 = new DevExpress.XtraBars.Bar();
            this.bar2 = new DevExpress.XtraBars.Bar();
            this.bar3 = new DevExpress.XtraBars.Bar();
            this.barDockControlTop = new DevExpress.XtraBars.BarDockControl();
            this.barDockControlBottom = new DevExpress.XtraBars.BarDockControl();
            this.barDockControlLeft = new DevExpress.XtraBars.BarDockControl();
            this.barDockControlRight = new DevExpress.XtraBars.BarDockControl();
            this.ribbonPageGroupPeriodCovered = new DevExpress.XtraBars.Ribbon.RibbonPageGroup();
            this.biStartingDate = new DevExpress.XtraBars.BarEditItem();
            this.repositoryItemDateEdit1 = new DevExpress.XtraEditors.Repository.RepositoryItemDateEdit();
            this.biEndingDate = new DevExpress.XtraBars.BarEditItem();
            this.repositoryItemDateEdit2 = new DevExpress.XtraEditors.Repository.RepositoryItemDateEdit();
            this.ribbonPageGroupSkins = new DevExpress.XtraBars.Ribbon.RibbonPageGroup();
            this.skinRibbonGalleryBarItem1 = new DevExpress.XtraBars.SkinRibbonGalleryBarItem();
            this.iClearSkin = new DevExpress.XtraBars.BarButtonItem();
            this.iSaveLayoutToCommon = new DevExpress.XtraBars.BarButtonItem();
            this.iRestoreLayoutFromCommon = new DevExpress.XtraBars.BarButtonItem();
            this.ribbonPageGroupBranchSelection = new DevExpress.XtraBars.Ribbon.RibbonPageGroup();
            this.iBranchSelection = new DevExpress.XtraBars.BarEditItem();
            this.repositoryItemCheckedComboBoxEdit1 = new DevExpress.XtraEditors.Repository.RepositoryItemCheckedComboBoxEdit();
            this.iSaveAsNewLayout = new DevExpress.XtraBars.BarButtonItem();
            this.iDesignMode = new DevExpress.XtraBars.BarEditItem();
            this.repositoryItemCheckEdit1 = new DevExpress.XtraEditors.Repository.RepositoryItemCheckEdit();
            this.iChangeFormCaption = new DevExpress.XtraBars.BarButtonItem();
            ((System.ComponentModel.ISupportInitialize)(this.barAndDockingController0)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.defaultBarAndDockingController0.Controller)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.printingSystem0)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.ribbonControl0)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.panelControl0)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.progressBarControl0.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.barManager0)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.repositoryItemDateEdit1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.repositoryItemDateEdit1.CalendarTimeProperties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.repositoryItemDateEdit2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.repositoryItemDateEdit2.CalendarTimeProperties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.repositoryItemCheckedComboBoxEdit1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.repositoryItemCheckEdit1)).BeginInit();
            this.SuspendLayout();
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
            // printableComponentLink0
            // 
            this.printableComponentLink0.CreateMarginalFooterArea += new DevExpress.XtraPrinting.CreateAreaEventHandler(this.printableComponentLink1_CreateMarginalFooterArea);
            this.printableComponentLink0.CreateReportHeaderArea += new DevExpress.XtraPrinting.CreateAreaEventHandler(this.printableComponentLink1_CreateReportHeaderArea_1);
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
            // printingSystem0
            // 
            watermark1.Id = "Watermark1";
            this.printingSystem0.Watermarks.AddRange(new DevExpress.XtraPrinting.Drawing.Watermark[] {
            watermark1});
            // 
            // bsiUtil
            // 
            this.bsiUtil.ImageOptions.Image = ((System.Drawing.Image)(resources.GetObject("bsiUtil.ImageOptions.Image")));
            this.bsiUtil.ImageOptions.LargeImage = ((System.Drawing.Image)(resources.GetObject("bsiUtil.ImageOptions.LargeImage")));
            this.bsiUtil.LinksPersistInfo.AddRange(new DevExpress.XtraBars.LinkPersistInfo[] {
            new DevExpress.XtraBars.LinkPersistInfo(DevExpress.XtraBars.BarLinkUserDefines.PaintStyle, this.iSendSMS, DevExpress.XtraBars.BarItemPaintStyle.CaptionGlyph),
            new DevExpress.XtraBars.LinkPersistInfo(this.iSaveLayoutToCommon),
            new DevExpress.XtraBars.LinkPersistInfo(this.iRestoreLayoutFromCommon),
            new DevExpress.XtraBars.LinkPersistInfo(this.iSaveAsNewLayout),
            new DevExpress.XtraBars.LinkPersistInfo(this.iDesignMode),
            new DevExpress.XtraBars.LinkPersistInfo(this.iChangeFormCaption)});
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
            this.ribbonControl0.AllowCustomization = false;
            this.ribbonControl0.ExpandCollapseItem.Id = 0;
            this.ribbonControl0.Items.AddRange(new DevExpress.XtraBars.BarItem[] {
            this.barButtonItemFontBig,
            this.barButtonItemFontSmall,
            this.barStaticItemStatus,
            this.iDeleteLayout,
            this.iShowFooter,
            this.iShowGroupFooter,
            this.iSendSMS,
            this.biStartingDate,
            this.biEndingDate,
            this.skinRibbonGalleryBarItem1,
            this.iClearSkin,
            this.iSaveLayoutToCommon,
            this.iRestoreLayoutFromCommon,
            this.iBranchSelection,
            this.iSaveAsNewLayout,
            this.iDesignMode,
            this.iChangeFormCaption});
            resources.ApplyResources(this.ribbonControl0, "ribbonControl0");
            this.ribbonControl0.MaxItemId = 30;
            this.ribbonControl0.RepositoryItems.AddRange(new DevExpress.XtraEditors.Repository.RepositoryItem[] {
            this.repositoryItemDateEdit1,
            this.repositoryItemDateEdit2,
            this.repositoryItemCheckedComboBoxEdit1,
            this.repositoryItemCheckEdit1});
            this.ribbonControl0.ShowCustomizationMenu += new DevExpress.XtraBars.Ribbon.RibbonCustomizationMenuEventHandler(this.ribbonControl0_ShowCustomizationMenu);
            this.ribbonControl0.ScreenModeChanged += new DevExpress.XtraBars.Ribbon.RibbonScreenModeChangedEventHandler(this.ribbonControl0_ScreenModeChanged);
            this.ribbonControl0.CustomizeQatMenu += new DevExpress.XtraBars.Ribbon.CustomizeQatMenuEventHandler(this.ribbonControl0_CustomizeQatMenu);
            this.ribbonControl0.DoubleClick += new System.EventHandler(this.ribbonControl1_DoubleClick);
            // 
            // panelControl0
            // 
            resources.ApplyResources(this.panelControl0, "panelControl0");
            // 
            // ribbonStatusBar0
            // 
            this.ribbonStatusBar0.ItemLinks.Add(this.barStaticItemStatus);
            resources.ApplyResources(this.ribbonStatusBar0, "ribbonStatusBar0");
            // 
            // ribbonPage0
            // 
            this.ribbonPage0.Groups.AddRange(new DevExpress.XtraBars.Ribbon.RibbonPageGroup[] {
            this.ribbonPageGroupPeriodCovered,
            this.ribbonPageGroupBranchSelection,
            this.ribbonPageGroupSkins});
            // 
            // progressBarControl0
            // 
            resources.ApplyResources(this.progressBarControl0, "progressBarControl0");
            this.progressBarControl0.Properties.LookAndFeel.UseDefaultLookAndFeel = false;
            // 
            // ribbonPageGroup2
            // 
            this.ribbonPageGroup2.AllowTextClipping = false;
            this.ribbonPageGroup2.Name = "ribbonPageGroup2";
            resources.ApplyResources(this.ribbonPageGroup2, "ribbonPageGroup2");
            // 
            // ribbonPageGroup3
            // 
            this.ribbonPageGroup3.AllowTextClipping = false;
            this.ribbonPageGroup3.Name = "ribbonPageGroup3";
            resources.ApplyResources(this.ribbonPageGroup3, "ribbonPageGroup3");
            // 
            // ribbonPageGroupFonts
            // 
            this.ribbonPageGroupFonts.ItemLinks.Add(this.barButtonItemFontBig);
            this.ribbonPageGroupFonts.ItemLinks.Add(this.barButtonItemFontSmall);
            this.ribbonPageGroupFonts.Name = "ribbonPageGroupFonts";
            resources.ApplyResources(this.ribbonPageGroupFonts, "ribbonPageGroupFonts");
            this.ribbonPageGroupFonts.Visible = false;
            // 
            // barButtonItemFontBig
            // 
            resources.ApplyResources(this.barButtonItemFontBig, "barButtonItemFontBig");
            this.barButtonItemFontBig.Id = 11;
            this.barButtonItemFontBig.Name = "barButtonItemFontBig";
            this.barButtonItemFontBig.ItemClick += new DevExpress.XtraBars.ItemClickEventHandler(this.barButtonItemFontBig_ItemClick);
            // 
            // barButtonItemFontSmall
            // 
            resources.ApplyResources(this.barButtonItemFontSmall, "barButtonItemFontSmall");
            this.barButtonItemFontSmall.Id = 12;
            this.barButtonItemFontSmall.Name = "barButtonItemFontSmall";
            this.barButtonItemFontSmall.ItemClick += new DevExpress.XtraBars.ItemClickEventHandler(this.barButtonItemFontSmall_ItemClick);
            // 
            // barStaticItemStatus
            // 
            this.barStaticItemStatus.Id = 13;
            this.barStaticItemStatus.Name = "barStaticItemStatus";
            // 
            // iDeleteLayout
            // 
            resources.ApplyResources(this.iDeleteLayout, "iDeleteLayout");
            this.iDeleteLayout.Id = 14;
            this.iDeleteLayout.ImageOptions.Image = ((System.Drawing.Image)(resources.GetObject("iDeleteLayout.ImageOptions.Image")));
            this.iDeleteLayout.ImageOptions.LargeImage = ((System.Drawing.Image)(resources.GetObject("iDeleteLayout.ImageOptions.LargeImage")));
            this.iDeleteLayout.Name = "iDeleteLayout";
            // 
            // ribbonPageGroupGridViewOptions
            // 
            this.ribbonPageGroupGridViewOptions.ItemLinks.Add(this.iShowFooter);
            this.ribbonPageGroupGridViewOptions.ItemLinks.Add(this.iShowGroupFooter);
            this.ribbonPageGroupGridViewOptions.Name = "ribbonPageGroupGridViewOptions";
            resources.ApplyResources(this.ribbonPageGroupGridViewOptions, "ribbonPageGroupGridViewOptions");
            this.ribbonPageGroupGridViewOptions.Visible = false;
            // 
            // iShowFooter
            // 
            resources.ApplyResources(this.iShowFooter, "iShowFooter");
            this.iShowFooter.CheckBoxVisibility = DevExpress.XtraBars.CheckBoxVisibility.BeforeText;
            this.iShowFooter.Id = 16;
            this.iShowFooter.Name = "iShowFooter";
            this.iShowFooter.CheckedChanged += new DevExpress.XtraBars.ItemClickEventHandler(this.iShowFooter_CheckedChanged);
            // 
            // iShowGroupFooter
            // 
            resources.ApplyResources(this.iShowGroupFooter, "iShowGroupFooter");
            this.iShowGroupFooter.CheckBoxVisibility = DevExpress.XtraBars.CheckBoxVisibility.BeforeText;
            this.iShowGroupFooter.Id = 18;
            this.iShowGroupFooter.Name = "iShowGroupFooter";
            this.iShowGroupFooter.CheckedChanged += new DevExpress.XtraBars.ItemClickEventHandler(this.iShowGroupFooter_CheckedChanged);
            // 
            // iSendSMS
            // 
            resources.ApplyResources(this.iSendSMS, "iSendSMS");
            this.iSendSMS.Id = 19;
            this.iSendSMS.ImageOptions.Image = ((System.Drawing.Image)(resources.GetObject("iSendSMS.ImageOptions.Image")));
            this.iSendSMS.ImageOptions.LargeImage = ((System.Drawing.Image)(resources.GetObject("iSendSMS.ImageOptions.LargeImage")));
            this.iSendSMS.Name = "iSendSMS";
            this.iSendSMS.Visibility = DevExpress.XtraBars.BarItemVisibility.OnlyInCustomizing;
            this.iSendSMS.ItemClick += new DevExpress.XtraBars.ItemClickEventHandler(this.iSendSMS_ItemClick);
            // 
            // barManager0
            // 
            this.barManager0.Bars.AddRange(new DevExpress.XtraBars.Bar[] {
            this.bar1,
            this.bar2,
            this.bar3});
            this.barManager0.Controller = this.barAndDockingController0;
            this.barManager0.DockControls.Add(this.barDockControlTop);
            this.barManager0.DockControls.Add(this.barDockControlBottom);
            this.barManager0.DockControls.Add(this.barDockControlLeft);
            this.barManager0.DockControls.Add(this.barDockControlRight);
            this.barManager0.Form = this;
            this.barManager0.StatusBar = this.bar3;
            // 
            // bar1
            // 
            this.bar1.BarName = "Tools";
            this.bar1.DockCol = 0;
            this.bar1.DockRow = 1;
            this.bar1.DockStyle = DevExpress.XtraBars.BarDockStyle.Top;
            resources.ApplyResources(this.bar1, "bar1");
            this.bar1.Visible = false;
            // 
            // bar2
            // 
            this.bar2.BarName = "Main menu";
            this.bar2.DockCol = 0;
            this.bar2.DockRow = 0;
            this.bar2.DockStyle = DevExpress.XtraBars.BarDockStyle.Top;
            this.bar2.OptionsBar.MultiLine = true;
            this.bar2.OptionsBar.UseWholeRow = true;
            resources.ApplyResources(this.bar2, "bar2");
            this.bar2.Visible = false;
            // 
            // bar3
            // 
            this.bar3.BarName = "Status bar";
            this.bar3.CanDockStyle = DevExpress.XtraBars.BarCanDockStyle.Bottom;
            this.bar3.DockCol = 0;
            this.bar3.DockRow = 0;
            this.bar3.DockStyle = DevExpress.XtraBars.BarDockStyle.Bottom;
            this.bar3.OptionsBar.AllowQuickCustomization = false;
            this.bar3.OptionsBar.DrawDragBorder = false;
            this.bar3.OptionsBar.UseWholeRow = true;
            resources.ApplyResources(this.bar3, "bar3");
            // 
            // barDockControlTop
            // 
            this.barDockControlTop.CausesValidation = false;
            resources.ApplyResources(this.barDockControlTop, "barDockControlTop");
            this.barDockControlTop.Manager = this.barManager0;
            // 
            // barDockControlBottom
            // 
            this.barDockControlBottom.CausesValidation = false;
            resources.ApplyResources(this.barDockControlBottom, "barDockControlBottom");
            this.barDockControlBottom.Manager = this.barManager0;
            // 
            // barDockControlLeft
            // 
            this.barDockControlLeft.CausesValidation = false;
            resources.ApplyResources(this.barDockControlLeft, "barDockControlLeft");
            this.barDockControlLeft.Manager = this.barManager0;
            // 
            // barDockControlRight
            // 
            this.barDockControlRight.CausesValidation = false;
            resources.ApplyResources(this.barDockControlRight, "barDockControlRight");
            this.barDockControlRight.Manager = this.barManager0;
            // 
            // ribbonPageGroupPeriodCovered
            // 
            this.ribbonPageGroupPeriodCovered.ItemLinks.Add(this.biStartingDate);
            this.ribbonPageGroupPeriodCovered.ItemLinks.Add(this.biEndingDate);
            this.ribbonPageGroupPeriodCovered.Name = "ribbonPageGroupPeriodCovered";
            resources.ApplyResources(this.ribbonPageGroupPeriodCovered, "ribbonPageGroupPeriodCovered");
            this.ribbonPageGroupPeriodCovered.Visible = false;
            // 
            // biStartingDate
            // 
            resources.ApplyResources(this.biStartingDate, "biStartingDate");
            this.biStartingDate.Edit = this.repositoryItemDateEdit1;
            this.biStartingDate.Id = 20;
            this.biStartingDate.ImageOptions.Image = ((System.Drawing.Image)(resources.GetObject("biStartingDate.ImageOptions.Image")));
            this.biStartingDate.ImageOptions.LargeImage = ((System.Drawing.Image)(resources.GetObject("biStartingDate.ImageOptions.LargeImage")));
            this.biStartingDate.Name = "biStartingDate";
            this.biStartingDate.EditValueChanged += new System.EventHandler(this.biStartingDate_EditValueChanged);
            // 
            // repositoryItemDateEdit1
            // 
            resources.ApplyResources(this.repositoryItemDateEdit1, "repositoryItemDateEdit1");
            this.repositoryItemDateEdit1.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(((DevExpress.XtraEditors.Controls.ButtonPredefines)(resources.GetObject("repositoryItemDateEdit1.Buttons"))))});
            this.repositoryItemDateEdit1.CalendarTimeProperties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(((DevExpress.XtraEditors.Controls.ButtonPredefines)(resources.GetObject("repositoryItemDateEdit1.CalendarTimeProperties.Buttons"))))});
            this.repositoryItemDateEdit1.Name = "repositoryItemDateEdit1";
            // 
            // biEndingDate
            // 
            resources.ApplyResources(this.biEndingDate, "biEndingDate");
            this.biEndingDate.Edit = this.repositoryItemDateEdit2;
            this.biEndingDate.Id = 21;
            this.biEndingDate.ImageOptions.Image = ((System.Drawing.Image)(resources.GetObject("biEndingDate.ImageOptions.Image")));
            this.biEndingDate.ImageOptions.LargeImage = ((System.Drawing.Image)(resources.GetObject("biEndingDate.ImageOptions.LargeImage")));
            this.biEndingDate.Name = "biEndingDate";
            this.biEndingDate.EditValueChanged += new System.EventHandler(this.biEndingDate_EditValueChanged);
            // 
            // repositoryItemDateEdit2
            // 
            resources.ApplyResources(this.repositoryItemDateEdit2, "repositoryItemDateEdit2");
            this.repositoryItemDateEdit2.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(((DevExpress.XtraEditors.Controls.ButtonPredefines)(resources.GetObject("repositoryItemDateEdit2.Buttons"))))});
            this.repositoryItemDateEdit2.CalendarTimeProperties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(((DevExpress.XtraEditors.Controls.ButtonPredefines)(resources.GetObject("repositoryItemDateEdit2.CalendarTimeProperties.Buttons"))))});
            this.repositoryItemDateEdit2.Name = "repositoryItemDateEdit2";
            // 
            // ribbonPageGroupSkins
            // 
            this.ribbonPageGroupSkins.Alignment = DevExpress.XtraBars.Ribbon.RibbonPageGroupAlignment.Far;
            this.ribbonPageGroupSkins.ItemLinks.Add(this.skinRibbonGalleryBarItem1);
            this.ribbonPageGroupSkins.ItemLinks.Add(this.iClearSkin);
            this.ribbonPageGroupSkins.Name = "ribbonPageGroupSkins";
            resources.ApplyResources(this.ribbonPageGroupSkins, "ribbonPageGroupSkins");
            // 
            // skinRibbonGalleryBarItem1
            // 
            resources.ApplyResources(this.skinRibbonGalleryBarItem1, "skinRibbonGalleryBarItem1");
            // 
            // 
            // 
            this.skinRibbonGalleryBarItem1.Gallery.AllowHoverImages = true;
            this.skinRibbonGalleryBarItem1.Gallery.ColumnCount = 4;
            this.skinRibbonGalleryBarItem1.Gallery.FixedHoverImageSize = false;
            this.skinRibbonGalleryBarItem1.Gallery.ImageSize = new System.Drawing.Size(16, 16);
            this.skinRibbonGalleryBarItem1.Gallery.ItemCheckMode = DevExpress.XtraBars.Ribbon.Gallery.ItemCheckMode.SingleRadio;
            this.skinRibbonGalleryBarItem1.Gallery.ItemImageLayout = DevExpress.Utils.Drawing.ImageLayoutMode.Squeeze;
            this.skinRibbonGalleryBarItem1.Gallery.ItemImageLocation = DevExpress.Utils.Locations.Top;
            skinPaddingEdges1.Left = 8;
            skinPaddingEdges1.Right = 8;
            this.skinRibbonGalleryBarItem1.Gallery.ItemImagePadding = skinPaddingEdges1;
            this.skinRibbonGalleryBarItem1.Id = 22;
            this.skinRibbonGalleryBarItem1.ImageOptions.Image = ((System.Drawing.Image)(resources.GetObject("skinRibbonGalleryBarItem1.ImageOptions.Image")));
            this.skinRibbonGalleryBarItem1.ImageOptions.LargeImage = ((System.Drawing.Image)(resources.GetObject("skinRibbonGalleryBarItem1.ImageOptions.LargeImage")));
            this.skinRibbonGalleryBarItem1.Name = "skinRibbonGalleryBarItem1";
            this.skinRibbonGalleryBarItem1.GalleryItemClick += new DevExpress.XtraBars.Ribbon.GalleryItemClickEventHandler(this.skinRibbonGalleryBarItem1_GalleryItemClick);
            // 
            // iClearSkin
            // 
            resources.ApplyResources(this.iClearSkin, "iClearSkin");
            this.iClearSkin.Id = 23;
            this.iClearSkin.ImageOptions.Image = ((System.Drawing.Image)(resources.GetObject("iClearSkin.ImageOptions.Image")));
            this.iClearSkin.ImageOptions.LargeImage = ((System.Drawing.Image)(resources.GetObject("iClearSkin.ImageOptions.LargeImage")));
            this.iClearSkin.Name = "iClearSkin";
            this.iClearSkin.ItemClick += new DevExpress.XtraBars.ItemClickEventHandler(this.iClearSkin_ItemClick);
            // 
            // iSaveLayoutToCommon
            // 
            resources.ApplyResources(this.iSaveLayoutToCommon, "iSaveLayoutToCommon");
            this.iSaveLayoutToCommon.Id = 24;
            this.iSaveLayoutToCommon.ImageOptions.Image = ((System.Drawing.Image)(resources.GetObject("iSaveLayoutToCommon.ImageOptions.Image")));
            this.iSaveLayoutToCommon.ImageOptions.LargeImage = ((System.Drawing.Image)(resources.GetObject("iSaveLayoutToCommon.ImageOptions.LargeImage")));
            this.iSaveLayoutToCommon.Name = "iSaveLayoutToCommon";
            this.iSaveLayoutToCommon.Visibility = DevExpress.XtraBars.BarItemVisibility.Never;
            this.iSaveLayoutToCommon.ItemClick += new DevExpress.XtraBars.ItemClickEventHandler(this.iSaveLayoutToCommon_ItemClick);
            // 
            // iRestoreLayoutFromCommon
            // 
            resources.ApplyResources(this.iRestoreLayoutFromCommon, "iRestoreLayoutFromCommon");
            this.iRestoreLayoutFromCommon.Id = 25;
            this.iRestoreLayoutFromCommon.ImageOptions.Image = ((System.Drawing.Image)(resources.GetObject("iRestoreLayoutFromCommon.ImageOptions.Image")));
            this.iRestoreLayoutFromCommon.ImageOptions.LargeImage = ((System.Drawing.Image)(resources.GetObject("iRestoreLayoutFromCommon.ImageOptions.LargeImage")));
            this.iRestoreLayoutFromCommon.Name = "iRestoreLayoutFromCommon";
            this.iRestoreLayoutFromCommon.Visibility = DevExpress.XtraBars.BarItemVisibility.Never;
            this.iRestoreLayoutFromCommon.ItemClick += new DevExpress.XtraBars.ItemClickEventHandler(this.iRestoreFromCommon_ItemClick);
            // 
            // ribbonPageGroupBranchSelection
            // 
            this.ribbonPageGroupBranchSelection.ItemLinks.Add(this.iBranchSelection);
            this.ribbonPageGroupBranchSelection.Name = "ribbonPageGroupBranchSelection";
            resources.ApplyResources(this.ribbonPageGroupBranchSelection, "ribbonPageGroupBranchSelection");
            this.ribbonPageGroupBranchSelection.Visible = false;
            // 
            // iBranchSelection
            // 
            resources.ApplyResources(this.iBranchSelection, "iBranchSelection");
            this.iBranchSelection.Edit = this.repositoryItemCheckedComboBoxEdit1;
            this.iBranchSelection.Id = 26;
            this.iBranchSelection.ImageOptions.Image = ((System.Drawing.Image)(resources.GetObject("iBranchSelection.ImageOptions.Image")));
            this.iBranchSelection.ImageOptions.LargeImage = ((System.Drawing.Image)(resources.GetObject("iBranchSelection.ImageOptions.LargeImage")));
            this.iBranchSelection.Name = "iBranchSelection";
            this.iBranchSelection.EditValueChanged += new System.EventHandler(this.iBranchSelection_EditValueChanged);
            // 
            // repositoryItemCheckedComboBoxEdit1
            // 
            this.repositoryItemCheckedComboBoxEdit1.AllowMultiSelect = true;
            resources.ApplyResources(this.repositoryItemCheckedComboBoxEdit1, "repositoryItemCheckedComboBoxEdit1");
            this.repositoryItemCheckedComboBoxEdit1.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(((DevExpress.XtraEditors.Controls.ButtonPredefines)(resources.GetObject("repositoryItemCheckedComboBoxEdit1.Buttons"))))});
            this.repositoryItemCheckedComboBoxEdit1.DisplayMember = "BranchCode";
            this.repositoryItemCheckedComboBoxEdit1.Name = "repositoryItemCheckedComboBoxEdit1";
            this.repositoryItemCheckedComboBoxEdit1.ValueMember = "BranchId";
            // 
            // iSaveAsNewLayout
            // 
            resources.ApplyResources(this.iSaveAsNewLayout, "iSaveAsNewLayout");
            this.iSaveAsNewLayout.Id = 27;
            this.iSaveAsNewLayout.ImageOptions.Image = ((System.Drawing.Image)(resources.GetObject("iSaveAsNewLayout.ImageOptions.Image")));
            this.iSaveAsNewLayout.ImageOptions.LargeImage = ((System.Drawing.Image)(resources.GetObject("iSaveAsNewLayout.ImageOptions.LargeImage")));
            this.iSaveAsNewLayout.Name = "iSaveAsNewLayout";
            this.iSaveAsNewLayout.ItemClick += new DevExpress.XtraBars.ItemClickEventHandler(this.iSaveAsNewLayout_ItemClick);
            // 
            // iDesignMode
            // 
            resources.ApplyResources(this.iDesignMode, "iDesignMode");
            this.iDesignMode.Edit = this.repositoryItemCheckEdit1;
            this.iDesignMode.Id = 28;
            this.iDesignMode.Name = "iDesignMode";
            this.iDesignMode.EditValueChanged += new System.EventHandler(this.iDesignMode_EditValueChanged);
            // 
            // repositoryItemCheckEdit1
            // 
            resources.ApplyResources(this.repositoryItemCheckEdit1, "repositoryItemCheckEdit1");
            this.repositoryItemCheckEdit1.Name = "repositoryItemCheckEdit1";
            // 
            // iChangeFormCaption
            // 
            resources.ApplyResources(this.iChangeFormCaption, "iChangeFormCaption");
            this.iChangeFormCaption.Id = 29;
            this.iChangeFormCaption.Name = "iChangeFormCaption";
            this.iChangeFormCaption.ItemClick += new DevExpress.XtraBars.ItemClickEventHandler(this.iChangeFormCaption_ItemClick);
            // 
            // xfrmBaseForm
            // 
            resources.ApplyResources(this, "$this");
            this.Controls.Add(this.barDockControlLeft);
            this.Controls.Add(this.barDockControlRight);
            this.Controls.Add(this.barDockControlBottom);
            this.Controls.Add(this.barDockControlTop);
            this.Name = "xfrmBaseForm";
            this.ReportHeader = "";
            this.OnShowWaitFormActivatedEvent += new McREAD.Utilities.xtraForm.OnShowWaitFormActivatedEventHandler(this.xfrmBaseForm_OnShowWaitFormActivatedEvent);
            this.OnCloseWaitFormActivatedEvent += new McREAD.Utilities.xtraForm.OnCloseWaitFormActivatedEventHandler(this.xfrmBaseForm_OnCloseWaitFormActivatedEvent);
            this.OnSaveLayoutActivatedEvent += new McREAD.Utilities.xfrmBaseForm.OnSaveLayoutActivatedEventHandler(this.xfrmBaseForm_OnSaveLayoutActivatedEvent);
            this.OnPrintPreviewActivatedEvent += new McREAD.Utilities.xfrmBaseForm.OnPrintPreviewActivatedEventHandler(this.xfrmBaseForm_OnPrintPreviewActivatedEvent);
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.xfrmBaseForm_FormClosing);
            this.Load += new System.EventHandler(this.xfrmBaseForm_Load);
            this.Shown += new System.EventHandler(this.xfrmBaseForm_Shown);
            this.Controls.SetChildIndex(this.barDockControlTop, 0);
            this.Controls.SetChildIndex(this.barDockControlBottom, 0);
            this.Controls.SetChildIndex(this.barDockControlRight, 0);
            this.Controls.SetChildIndex(this.barDockControlLeft, 0);
            this.Controls.SetChildIndex(this.ribbonStatusBar0, 0);
            this.Controls.SetChildIndex(this.ribbonControl0, 0);
            this.Controls.SetChildIndex(this.panelControl0, 0);
            ((System.ComponentModel.ISupportInitialize)(this.barAndDockingController0)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.defaultBarAndDockingController0.Controller)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.printingSystem0)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.ribbonControl0)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.panelControl0)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.progressBarControl0.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.barManager0)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.repositoryItemDateEdit1.CalendarTimeProperties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.repositoryItemDateEdit1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.repositoryItemDateEdit2.CalendarTimeProperties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.repositoryItemDateEdit2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.repositoryItemCheckedComboBoxEdit1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.repositoryItemCheckEdit1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private DevExpress.XtraBars.Ribbon.RibbonPageGroup ribbonPageGroup2;
        private DevExpress.XtraBars.Ribbon.RibbonPageGroup ribbonPageGroup3;
        private DevExpress.XtraBars.Ribbon.RibbonPageGroup ribbonPageGroupFonts;
        private DevExpress.XtraBars.BarButtonItem barButtonItemFontBig;
        private DevExpress.XtraBars.BarButtonItem barButtonItemFontSmall;
        protected internal DevExpress.XtraBars.BarStaticItem barStaticItemStatus;
        private DevExpress.XtraBars.BarButtonItem iDeleteLayout;
        public DevExpress.XtraBars.BarCheckItem iShowFooter;
        public DevExpress.XtraBars.BarCheckItem iShowGroupFooter;
        public DevExpress.XtraBars.Ribbon.RibbonPageGroup ribbonPageGroupGridViewOptions;
        private DevExpress.XtraBars.BarButtonItem iSendSMS;
        private DevExpress.XtraBars.BarManager barManager0;
        private DevExpress.XtraBars.Bar bar1;
        private DevExpress.XtraBars.Bar bar2;
        private DevExpress.XtraBars.Bar bar3;
        private DevExpress.XtraBars.BarDockControl barDockControlTop;
        private DevExpress.XtraBars.BarDockControl barDockControlBottom;
        private DevExpress.XtraBars.BarDockControl barDockControlLeft;
        private DevExpress.XtraBars.BarDockControl barDockControlRight;
        private DevExpress.XtraEditors.Repository.RepositoryItemDateEdit repositoryItemDateEdit1;
        private DevExpress.XtraEditors.Repository.RepositoryItemDateEdit repositoryItemDateEdit2;
        protected DevExpress.XtraBars.Ribbon.RibbonPageGroup ribbonPageGroupPeriodCovered;
        private DevExpress.XtraBars.SkinRibbonGalleryBarItem skinRibbonGalleryBarItem1;
        private DevExpress.XtraBars.Ribbon.RibbonPageGroup ribbonPageGroupSkins;
        private DevExpress.XtraBars.BarButtonItem iClearSkin;
        protected DevExpress.XtraBars.BarButtonItem iSaveLayoutToCommon;
        protected DevExpress.XtraBars.BarButtonItem iRestoreLayoutFromCommon;
        private DevExpress.XtraEditors.Repository.RepositoryItemCheckedComboBoxEdit repositoryItemCheckedComboBoxEditBranchSelection;
        private DevExpress.XtraEditors.Repository.RepositoryItemCheckedComboBoxEdit repositoryItemCheckedComboBoxEdit1;
        protected DevExpress.XtraBars.BarEditItem iBranchSelection;
        protected DevExpress.XtraBars.Ribbon.RibbonPageGroup ribbonPageGroupBranchSelection;
        private DevExpress.XtraBars.BarButtonItem iSaveAsNewLayout;
        private DevExpress.XtraBars.BarEditItem iDesignMode;
        private DevExpress.XtraEditors.Repository.RepositoryItemCheckEdit repositoryItemCheckEdit1;
        protected DevExpress.XtraBars.BarEditItem biStartingDate;
        protected DevExpress.XtraBars.BarEditItem biEndingDate;
        private DevExpress.XtraBars.BarButtonItem iChangeFormCaption;
    }
}
