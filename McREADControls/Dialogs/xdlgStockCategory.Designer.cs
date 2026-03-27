namespace Enterprise.Controls.Dialogs
{
    partial class xdlgStockCategory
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(xdlgStockCategory));
            DevExpress.XtraPrinting.Drawing.Watermark watermark1 = new DevExpress.XtraPrinting.Drawing.Watermark();
            this.gridControl1 = new Enterprise.Controls.DerivedClasses.McGridControl();
            this.xpDataViewStockCategory = new DevExpress.Xpo.XPDataView(this.components);
            this.gridView1 = new Enterprise.Controls.DerivedClasses.McGridView();
            this.colStockCategoryId = new Enterprise.Controls.DerivedClasses.McGridColumn();
            this.colCategoryName = new Enterprise.Controls.DerivedClasses.McGridColumn();
            this.iSelect = new DevExpress.XtraBars.BarButtonItem();
            ((System.ComponentModel.ISupportInitialize)(this.barAndDockingController0)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.defaultBarAndDockingController0.Controller)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.printingSystem0)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.ribbonControl0)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.panelControl0)).BeginInit();
            this.panelControl0.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.progressBarControl0.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridControl1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.xpDataViewStockCategory)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridView1)).BeginInit();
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
            // ribbonPageGroup0
            // 
            this.ribbonPageGroup0.ItemLinks.Add(this.iSelect);
            // 
            // ribbonControl0
            // 
            this.ribbonControl0.EmptyAreaImageOptions.ImagePadding = new System.Windows.Forms.Padding(20, 21, 20, 21);
            this.ribbonControl0.ExpandCollapseItem.Id = 0;
            this.ribbonControl0.Items.AddRange(new DevExpress.XtraBars.BarItem[] {
            this.iSelect});
            this.ribbonControl0.Margin = new System.Windows.Forms.Padding(6);
            this.ribbonControl0.MaxItemId = 12;
            this.ribbonControl0.OptionsMenuMinWidth = 220;
            this.ribbonControl0.Size = new System.Drawing.Size(709, 150);
            // 
            // panelControl0
            // 
            this.panelControl0.Controls.Add(this.gridControl1);
            this.panelControl0.Margin = new System.Windows.Forms.Padding(4);
            this.panelControl0.Size = new System.Drawing.Size(709, 231);
            // 
            // ribbonStatusBar0
            // 
            this.ribbonStatusBar0.Location = new System.Drawing.Point(0, 381);
            this.ribbonStatusBar0.Margin = new System.Windows.Forms.Padding(4);
            this.ribbonStatusBar0.Size = new System.Drawing.Size(709, 27);
            // 
            // ribbonPageGroup01
            // 
            this.ribbonPageGroup01.Alignment = DevExpress.XtraBars.Ribbon.RibbonPageGroupAlignment.Near;
            // 
            // progressBarControl0
            // 
            // 
            // gridControl1
            // 
            this.gridControl1.DatabaseObjectName = null;
            this.gridControl1.DatabaseObjectType = null;
            this.gridControl1.DataSource = this.xpDataViewStockCategory;
            this.gridControl1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.gridControl1.GridViewWidth = 0;
            this.gridControl1.Location = new System.Drawing.Point(2, 2);
            this.gridControl1.MainView = this.gridView1;
            this.gridControl1.MenuManager = this.ribbonControl0;
            this.gridControl1.Name = "gridControl1";
            this.gridControl1.ParentFormName = "xfrmBaseForm";
            this.gridControl1.session = null;
            this.gridControl1.Size = new System.Drawing.Size(705, 227);
            this.gridControl1.TabIndex = 0;
            this.gridControl1.ViewCollection.AddRange(new DevExpress.XtraGrid.Views.Base.BaseView[] {
            this.gridView1});
            // 
            // xpDataViewStockCategory
            // 
            this.xpDataViewStockCategory.Properties.AddRange(new DevExpress.Xpo.DataViewProperty[] {
            new DevExpress.Xpo.DataViewProperty("StockCategoryId", typeof(int)),
            new DevExpress.Xpo.DataViewProperty("CategoryName", typeof(string))});
            // 
            // gridView1
            // 
            this.gridView1.Appearance.ColumnFilterButton.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.gridView1.Appearance.ColumnFilterButton.Options.UseFont = true;
            this.gridView1.Appearance.ColumnFilterButtonActive.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.gridView1.Appearance.ColumnFilterButtonActive.Options.UseFont = true;
            this.gridView1.Appearance.CustomizationFormHint.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.gridView1.Appearance.CustomizationFormHint.Options.UseFont = true;
            this.gridView1.Appearance.DetailTip.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.gridView1.Appearance.DetailTip.Options.UseFont = true;
            this.gridView1.Appearance.Empty.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.gridView1.Appearance.Empty.Options.UseFont = true;
            this.gridView1.Appearance.EvenRow.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.gridView1.Appearance.EvenRow.Options.UseFont = true;
            this.gridView1.Appearance.FilterCloseButton.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.gridView1.Appearance.FilterCloseButton.Options.UseFont = true;
            this.gridView1.Appearance.FilterPanel.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.gridView1.Appearance.FilterPanel.Options.UseFont = true;
            this.gridView1.Appearance.FixedLine.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.gridView1.Appearance.FixedLine.Options.UseFont = true;
            this.gridView1.Appearance.FocusedCell.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.gridView1.Appearance.FocusedCell.Options.UseFont = true;
            this.gridView1.Appearance.FocusedRow.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.gridView1.Appearance.FocusedRow.Options.UseFont = true;
            this.gridView1.Appearance.FooterPanel.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.gridView1.Appearance.FooterPanel.Options.UseFont = true;
            this.gridView1.Appearance.GroupButton.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.gridView1.Appearance.GroupButton.Options.UseFont = true;
            this.gridView1.Appearance.GroupFooter.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.gridView1.Appearance.GroupFooter.Options.UseFont = true;
            this.gridView1.Appearance.GroupPanel.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.gridView1.Appearance.GroupPanel.Options.UseFont = true;
            this.gridView1.Appearance.GroupRow.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.gridView1.Appearance.GroupRow.Options.UseFont = true;
            this.gridView1.Appearance.HeaderPanel.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.gridView1.Appearance.HeaderPanel.Options.UseFont = true;
            this.gridView1.Appearance.HideSelectionRow.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.gridView1.Appearance.HideSelectionRow.Options.UseFont = true;
            this.gridView1.Appearance.HorzLine.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.gridView1.Appearance.HorzLine.Options.UseFont = true;
            this.gridView1.Appearance.OddRow.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.gridView1.Appearance.OddRow.Options.UseFont = true;
            this.gridView1.Appearance.Preview.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.gridView1.Appearance.Preview.Options.UseFont = true;
            this.gridView1.Appearance.Row.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.gridView1.Appearance.Row.Options.UseFont = true;
            this.gridView1.Appearance.RowSeparator.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.gridView1.Appearance.RowSeparator.Options.UseFont = true;
            this.gridView1.Appearance.SelectedRow.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.gridView1.Appearance.SelectedRow.Options.UseFont = true;
            this.gridView1.Appearance.TopNewRow.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.gridView1.Appearance.TopNewRow.Options.UseFont = true;
            this.gridView1.Appearance.VertLine.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.gridView1.Appearance.VertLine.Options.UseFont = true;
            this.gridView1.Appearance.ViewCaption.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.gridView1.Appearance.ViewCaption.Options.UseFont = true;
            this.gridView1.Columns.AddRange(new DevExpress.XtraGrid.Columns.GridColumn[] {
            this.colStockCategoryId,
            this.colCategoryName});
            this.gridView1.DetailHeight = 359;
            this.gridView1.FixedLineWidth = 3;
            this.gridView1.GridControl = this.gridControl1;
            this.gridView1.GridViewVisibleWidth = 0;
            this.gridView1.IsLandscape = false;
            this.gridView1.IsLayoutChanged = false;
            this.gridView1.Name = "gridView1";
            this.gridView1.OptionsView.ShowAutoFilterRow = true;
            this.gridView1.ParentFormName = "xfrmBaseForm";
            this.gridView1.ReportName = null;
            this.gridView1.session = null;
            this.gridView1.SortInfo.AddRange(new DevExpress.XtraGrid.Columns.GridColumnSortInfo[] {
            new DevExpress.XtraGrid.Columns.GridColumnSortInfo(this.colCategoryName, DevExpress.Data.ColumnSortOrder.Descending)});
            this.gridView1.SourceViewName = null;
            this.gridView1.ViewSubTitle = null;
            this.gridView1.ViewTitle = null;
            this.gridView1.XMLGridLayoutPath = null;
            this.gridView1.RowClick += new DevExpress.XtraGrid.Views.Grid.RowClickEventHandler(this.gridView1_RowClick);
            this.gridView1.RowCellClick += new DevExpress.XtraGrid.Views.Grid.RowCellClickEventHandler(this.gridView1_RowCellClick);
            this.gridView1.PopupMenuShowing += new DevExpress.XtraGrid.Views.Grid.PopupMenuShowingEventHandler(this.gridView1_PopupMenuShowing);
            this.gridView1.FocusedRowChanged += new DevExpress.XtraGrid.Views.Base.FocusedRowChangedEventHandler(this.gridView1_FocusedRowChanged);
            // 
            // colStockCategoryId
            // 
            this.colStockCategoryId.AccessRoleIds = null;
            this.colStockCategoryId.ColumnWidthRate = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.colStockCategoryId.FieldName = "StockCategoryId";
            this.colStockCategoryId.IsVariableDisplayFormat = false;
            this.colStockCategoryId.Name = "colStockCategoryId";
            // 
            // colCategoryName
            // 
            this.colCategoryName.AccessRoleIds = null;
            this.colCategoryName.ColumnWidthRate = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.colCategoryName.FieldName = "CategoryName";
            this.colCategoryName.IsVariableDisplayFormat = false;
            this.colCategoryName.Name = "colCategoryName";
            this.colCategoryName.Visible = true;
            this.colCategoryName.VisibleIndex = 0;
            // 
            // iSelect
            // 
            this.iSelect.Caption = "Select";
            this.iSelect.Id = 11;
            this.iSelect.ImageOptions.Image = ((System.Drawing.Image)(resources.GetObject("iSelect.ImageOptions.Image")));
            this.iSelect.ImageOptions.LargeImage = ((System.Drawing.Image)(resources.GetObject("iSelect.ImageOptions.LargeImage")));
            this.iSelect.Name = "iSelect";
            this.iSelect.ItemClick += new DevExpress.XtraBars.ItemClickEventHandler(this.iSelect_ItemClick);
            // 
            // xdlgStockCategory
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(709, 408);
            this.Margin = new System.Windows.Forms.Padding(4);
            this.Name = "xdlgStockCategory";
            this.ReportHeader = "";
            this.Text = "Stock Category Selection Dialog";
            this.OnRestoreLayoutActivatedEvent += new McREAD.Utilities.xfrmBaseForm.OnRestoreLayoutActivatedEventHandler(this.xdlgStockCategory_OnRestoreLayoutActivatedEvent);
            this.OnSaveLayoutActivatedEvent += new McREAD.Utilities.xfrmBaseForm.OnSaveLayoutActivatedEventHandler(this.xdlgStockCategory_OnSaveLayoutActivatedEvent);
            this.OnSaveActivatedEvent += new McREAD.Utilities.xfrmBaseForm.OnSaveActivatedEventHandler(this.xdlgStockCategory_OnSaveActivatedEvent);
            this.Load += new System.EventHandler(this.xdlgStockCategory_Load);
            this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.xdlgStockCategory_KeyDown);
            ((System.ComponentModel.ISupportInitialize)(this.barAndDockingController0)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.defaultBarAndDockingController0.Controller)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.printingSystem0)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.ribbonControl0)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.panelControl0)).EndInit();
            this.panelControl0.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.progressBarControl0.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridControl1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.xpDataViewStockCategory)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridView1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private Enterprise.Controls.DerivedClasses.McGridControl gridControl1;
        private Enterprise.Controls.DerivedClasses.McGridView gridView1;
        private DevExpress.Xpo.XPDataView xpDataViewStockCategory;
        private Enterprise.Controls.DerivedClasses.McGridColumn colStockCategoryId;
        private Enterprise.Controls.DerivedClasses.McGridColumn colCategoryName;
        private DevExpress.XtraBars.BarButtonItem iSelect;
    }
}