namespace Enterprise.Controls.Dialogs
{
    partial class xdlgSoldItems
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(xdlgSoldItems));
            DevExpress.XtraPrinting.Drawing.Watermark watermark1 = new DevExpress.XtraPrinting.Drawing.Watermark();
            this.gridControl1 = new Enterprise.Controls.DerivedClasses.McGridControl();
            this.xpDataViewSoldItemsView1 = new Enterprise.Controls.InheritedControls.XPDataView();
            this.gridView1 = new Enterprise.Controls.DerivedClasses.McGridView();
            this.colStockInventoryId = new Enterprise.Controls.DerivedClasses.McGridColumn();
            this.colUnitCost = new Enterprise.Controls.DerivedClasses.McGridColumn();
            this.colLocation = new Enterprise.Controls.DerivedClasses.McGridColumn();
            this.colPackageId = new Enterprise.Controls.DerivedClasses.McGridColumn();
            this.colStockPackageType = new Enterprise.Controls.DerivedClasses.McGridColumn();
            this.colUnitOfMeasure = new Enterprise.Controls.DerivedClasses.McGridColumn();
            this.colDocNo = new Enterprise.Controls.DerivedClasses.McGridColumn();
            this.colClassName = new Enterprise.Controls.DerivedClasses.McGridColumn();
            this.colDocumentId = new Enterprise.Controls.DerivedClasses.McGridColumn();
            this.colNameOfBuyer = new Enterprise.Controls.DerivedClasses.McGridColumn();
            this.colQuantity = new Enterprise.Controls.DerivedClasses.McGridColumn();
            this.colSalesHeaderId = new Enterprise.Controls.DerivedClasses.McGridColumn();
            this.colSerialNumbers = new Enterprise.Controls.DerivedClasses.McGridColumn();
            this.colTotalPriceTaxExcluded = new Enterprise.Controls.DerivedClasses.McGridColumn();
            this.colTotalPriceTaxIncluded = new Enterprise.Controls.DerivedClasses.McGridColumn();
            this.colTotalSalesTax = new Enterprise.Controls.DerivedClasses.McGridColumn();
            this.colTransactionDate = new Enterprise.Controls.DerivedClasses.McGridColumn();
            this.colUnitPrice = new Enterprise.Controls.DerivedClasses.McGridColumn();
            this.colInventoryId = new Enterprise.Controls.DerivedClasses.McGridColumn();
            this.colTotalAmount = new Enterprise.Controls.DerivedClasses.McGridColumn();
            this.colStockDescription = new Enterprise.Controls.DerivedClasses.McGridColumn();
            this.colReferenceDoc = new Enterprise.Controls.DerivedClasses.McGridColumn();
            this.colReferenceDoc2 = new Enterprise.Controls.DerivedClasses.McGridColumn();
            this.colSalesDetailId = new Enterprise.Controls.DerivedClasses.McGridColumn();
            this.repositoryItemMemoExEdit1 = new DevExpress.XtraEditors.Repository.RepositoryItemMemoExEdit();
            this.xpDataViewStockByDescription1 = new Enterprise.Controls.InheritedControls.xpDataViewStockByDescription();
            ((System.ComponentModel.ISupportInitialize)(this.barAndDockingController0)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.defaultBarAndDockingController0.Controller)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.printingSystem0)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.ribbonControl0)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.panelControl0)).BeginInit();
            this.panelControl0.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.progressBarControl0.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridControl1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.xpDataViewSoldItemsView1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridView1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.repositoryItemMemoExEdit1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.xpDataViewStockByDescription1)).BeginInit();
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
            // ribbonControl0
            // 
            this.ribbonControl0.ExpandCollapseItem.Id = 0;
            this.ribbonControl0.Margin = new System.Windows.Forms.Padding(3, 5, 3, 5);
            this.ribbonControl0.Size = new System.Drawing.Size(1091, 150);
            // 
            // panelControl0
            // 
            this.panelControl0.Controls.Add(this.gridControl1);
            this.panelControl0.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.panelControl0.Size = new System.Drawing.Size(1091, 414);
            // 
            // ribbonStatusBar0
            // 
            this.ribbonStatusBar0.Location = new System.Drawing.Point(0, 564);
            this.ribbonStatusBar0.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.ribbonStatusBar0.Size = new System.Drawing.Size(1091, 27);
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
            this.gridControl1.DataSource = this.xpDataViewSoldItemsView1;
            this.gridControl1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.gridControl1.GridViewWidth = 0;
            this.gridControl1.Location = new System.Drawing.Point(2, 2);
            this.gridControl1.MainView = this.gridView1;
            this.gridControl1.MenuManager = this.ribbonControl0;
            this.gridControl1.Name = "gridControl1";
            this.gridControl1.ParentFormName = null;
            this.gridControl1.RepositoryItems.AddRange(new DevExpress.XtraEditors.Repository.RepositoryItem[] {
            this.repositoryItemMemoExEdit1});
            this.gridControl1.session = null;
            this.gridControl1.Size = new System.Drawing.Size(1087, 410);
            this.gridControl1.TabIndex = 0;
            this.gridControl1.ViewCollection.AddRange(new DevExpress.XtraGrid.Views.Base.BaseView[] {
            this.gridView1});
            // 
            // xpDataViewSoldItemsView1
            // 
            this.xpDataViewSoldItemsView1.Properties.AddRange(new DevExpress.Xpo.DataViewProperty[] {
            new DevExpress.Xpo.DataViewProperty("InventoryId", typeof(int)),
            new DevExpress.Xpo.DataViewProperty("StockDescription", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("UnitPrice", typeof(decimal)),
            new DevExpress.Xpo.DataViewProperty("ClassName", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("NameOfBuyer", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("SalesHeaderId", typeof(int)),
            new DevExpress.Xpo.DataViewProperty("DocNo", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("TransactionDate", typeof(System.DateTime)),
            new DevExpress.Xpo.DataViewProperty("SerialNumbers", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("ReferenceDoc", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("ReferenceDoc2", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("TotalAmount", typeof(decimal)),
            new DevExpress.Xpo.DataViewProperty("TotalPriceTaxIncluded", typeof(decimal)),
            new DevExpress.Xpo.DataViewProperty("TotalPriceTaxExcluded", typeof(decimal)),
            new DevExpress.Xpo.DataViewProperty("TotalSalesTax", typeof(decimal)),
            new DevExpress.Xpo.DataViewProperty("Quantity", typeof(decimal)),
            new DevExpress.Xpo.DataViewProperty("UnitOfMeasure", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("DocumentId", typeof(int)),
            new DevExpress.Xpo.DataViewProperty("SalesDetailId", typeof(int))});
            this.xpDataViewSoldItemsView1.session = null;
            this.xpDataViewSoldItemsView1.ViewName = "SoldItemsView";
            this.xpDataViewSoldItemsView1.WhereClause = null;
            // 
            // gridView1
            // 
            this.gridView1.Appearance.ColumnFilterButton.Font = new System.Drawing.Font("Tahoma", 11.25F);
            this.gridView1.Appearance.ColumnFilterButton.Options.UseFont = true;
            this.gridView1.Appearance.ColumnFilterButtonActive.Font = new System.Drawing.Font("Tahoma", 11.25F);
            this.gridView1.Appearance.ColumnFilterButtonActive.Options.UseFont = true;
            this.gridView1.Appearance.CustomizationFormHint.Font = new System.Drawing.Font("Tahoma", 11.25F);
            this.gridView1.Appearance.CustomizationFormHint.Options.UseFont = true;
            this.gridView1.Appearance.DetailTip.Font = new System.Drawing.Font("Tahoma", 11.25F);
            this.gridView1.Appearance.DetailTip.Options.UseFont = true;
            this.gridView1.Appearance.Empty.Font = new System.Drawing.Font("Tahoma", 11.25F);
            this.gridView1.Appearance.Empty.Options.UseFont = true;
            this.gridView1.Appearance.EvenRow.Font = new System.Drawing.Font("Tahoma", 11.25F);
            this.gridView1.Appearance.EvenRow.Options.UseFont = true;
            this.gridView1.Appearance.FilterCloseButton.Font = new System.Drawing.Font("Tahoma", 11.25F);
            this.gridView1.Appearance.FilterCloseButton.Options.UseFont = true;
            this.gridView1.Appearance.FilterPanel.Font = new System.Drawing.Font("Tahoma", 11.25F);
            this.gridView1.Appearance.FilterPanel.Options.UseFont = true;
            this.gridView1.Appearance.FixedLine.Font = new System.Drawing.Font("Tahoma", 11.25F);
            this.gridView1.Appearance.FixedLine.Options.UseFont = true;
            this.gridView1.Appearance.FocusedCell.Font = new System.Drawing.Font("Tahoma", 11.25F);
            this.gridView1.Appearance.FocusedCell.Options.UseFont = true;
            this.gridView1.Appearance.FocusedRow.Font = new System.Drawing.Font("Tahoma", 11.25F);
            this.gridView1.Appearance.FocusedRow.Options.UseFont = true;
            this.gridView1.Appearance.FooterPanel.Font = new System.Drawing.Font("Tahoma", 11.25F);
            this.gridView1.Appearance.FooterPanel.Options.UseFont = true;
            this.gridView1.Appearance.GroupButton.Font = new System.Drawing.Font("Tahoma", 11.25F);
            this.gridView1.Appearance.GroupButton.Options.UseFont = true;
            this.gridView1.Appearance.GroupFooter.Font = new System.Drawing.Font("Tahoma", 11.25F);
            this.gridView1.Appearance.GroupFooter.Options.UseFont = true;
            this.gridView1.Appearance.GroupPanel.Font = new System.Drawing.Font("Tahoma", 11.25F);
            this.gridView1.Appearance.GroupPanel.Options.UseFont = true;
            this.gridView1.Appearance.GroupRow.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Bold);
            this.gridView1.Appearance.GroupRow.ForeColor = System.Drawing.Color.Black;
            this.gridView1.Appearance.GroupRow.Options.UseFont = true;
            this.gridView1.Appearance.GroupRow.Options.UseForeColor = true;
            this.gridView1.Appearance.HeaderPanel.Font = new System.Drawing.Font("Tahoma", 11.25F);
            this.gridView1.Appearance.HeaderPanel.Options.UseFont = true;
            this.gridView1.Appearance.HeaderPanel.TextOptions.Trimming = DevExpress.Utils.Trimming.Word;
            this.gridView1.Appearance.HeaderPanel.TextOptions.WordWrap = DevExpress.Utils.WordWrap.Wrap;
            this.gridView1.Appearance.HideSelectionRow.Font = new System.Drawing.Font("Tahoma", 11.25F);
            this.gridView1.Appearance.HideSelectionRow.Options.UseFont = true;
            this.gridView1.Appearance.HorzLine.Font = new System.Drawing.Font("Tahoma", 11.25F);
            this.gridView1.Appearance.HorzLine.Options.UseFont = true;
            this.gridView1.Appearance.OddRow.Font = new System.Drawing.Font("Tahoma", 11.25F);
            this.gridView1.Appearance.OddRow.Options.UseFont = true;
            this.gridView1.Appearance.Preview.Font = new System.Drawing.Font("Tahoma", 11.25F);
            this.gridView1.Appearance.Preview.Options.UseFont = true;
            this.gridView1.Appearance.Row.Font = new System.Drawing.Font("Tahoma", 11.25F);
            this.gridView1.Appearance.Row.Options.UseFont = true;
            this.gridView1.Appearance.RowSeparator.Font = new System.Drawing.Font("Tahoma", 11.25F);
            this.gridView1.Appearance.RowSeparator.Options.UseFont = true;
            this.gridView1.Appearance.SelectedRow.Font = new System.Drawing.Font("Tahoma", 11.25F);
            this.gridView1.Appearance.SelectedRow.Options.UseFont = true;
            this.gridView1.Appearance.TopNewRow.Font = new System.Drawing.Font("Tahoma", 11.25F);
            this.gridView1.Appearance.TopNewRow.Options.UseFont = true;
            this.gridView1.Appearance.VertLine.Font = new System.Drawing.Font("Tahoma", 11.25F);
            this.gridView1.Appearance.VertLine.Options.UseFont = true;
            this.gridView1.Appearance.ViewCaption.Font = new System.Drawing.Font("Tahoma", 11.25F);
            this.gridView1.Appearance.ViewCaption.Options.UseFont = true;
            this.gridView1.AppearancePrint.Row.Options.UseBorderColor = true;
            this.gridView1.AppearancePrint.Row.TextOptions.WordWrap = DevExpress.Utils.WordWrap.Wrap;
            this.gridView1.Columns.AddRange(new DevExpress.XtraGrid.Columns.GridColumn[] {
            this.colStockInventoryId,
            this.colUnitCost,
            this.colLocation,
            this.colPackageId,
            this.colStockPackageType,
            this.colUnitOfMeasure,
            this.colDocNo,
            this.colClassName,
            this.colDocumentId,
            this.colNameOfBuyer,
            this.colQuantity,
            this.colSalesHeaderId,
            this.colSerialNumbers,
            this.colTotalPriceTaxExcluded,
            this.colTotalPriceTaxIncluded,
            this.colTotalSalesTax,
            this.colTransactionDate,
            this.colUnitPrice,
            this.colInventoryId,
            this.colTotalAmount,
            this.colStockDescription,
            this.colReferenceDoc,
            this.colReferenceDoc2,
            this.colSalesDetailId});
            this.gridView1.FixedLineWidth = 1;
            this.gridView1.GridControl = this.gridControl1;
            this.gridView1.GridViewVisibleWidth = 0;
            this.gridView1.GroupCount = 1;
            this.gridView1.IsLandscape = false;
            this.gridView1.IsLayoutChanged = false;
            this.gridView1.Name = "gridView1";
            this.gridView1.OptionsBehavior.AutoExpandAllGroups = true;
            this.gridView1.OptionsBehavior.Editable = false;
            this.gridView1.OptionsMenu.EnableGroupRowMenu = true;
            this.gridView1.OptionsMenu.ShowConditionalFormattingItem = true;
            this.gridView1.OptionsMenu.ShowFooterItem = true;
            this.gridView1.OptionsMenu.ShowGroupSummaryEditorItem = true;
            this.gridView1.OptionsPrint.AutoWidth = false;
            this.gridView1.OptionsPrint.SplitDataCellAcrossPages = true;
            this.gridView1.OptionsView.AutoCalcPreviewLineCount = true;
            this.gridView1.OptionsView.ColumnAutoWidth = false;
            this.gridView1.OptionsView.ColumnHeaderAutoHeight = DevExpress.Utils.DefaultBoolean.True;
            this.gridView1.OptionsView.RowAutoHeight = true;
            this.gridView1.OptionsView.ShowAutoFilterRow = true;
            this.gridView1.OptionsView.ShowFooter = true;
            this.gridView1.OptionsView.ShowGroupedColumns = true;
            this.gridView1.OptionsView.ShowGroupPanel = false;
            this.gridView1.ParentFormName = null;
            this.gridView1.ReportName = null;
            this.gridView1.session = null;
            this.gridView1.SortInfo.AddRange(new DevExpress.XtraGrid.Columns.GridColumnSortInfo[] {
            new DevExpress.XtraGrid.Columns.GridColumnSortInfo(this.colDocNo, DevExpress.Data.ColumnSortOrder.Ascending),
            new DevExpress.XtraGrid.Columns.GridColumnSortInfo(this.colNameOfBuyer, DevExpress.Data.ColumnSortOrder.Ascending)});
            this.gridView1.SourceViewName = null;
            this.gridView1.ViewSubTitle = null;
            this.gridView1.ViewTitle = null;
            this.gridView1.XMLGridLayoutPath = null;
            this.gridView1.FocusedRowChanged += new DevExpress.XtraGrid.Views.Base.FocusedRowChangedEventHandler(this.gridView1_FocusedRowChanged);
            this.gridView1.KeyDown += new System.Windows.Forms.KeyEventHandler(this.gridView1_KeyDown);
            this.gridView1.DoubleClick += new System.EventHandler(this.gridView1_DoubleClick);
            // 
            // colStockInventoryId
            // 
            this.colStockInventoryId.AccessRoleIds = null;
            this.colStockInventoryId.ColumnWidthRate = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.colStockInventoryId.FieldName = "StockInventoryId";
            this.colStockInventoryId.IsVariableDisplayFormat = false;
            this.colStockInventoryId.Name = "colStockInventoryId";
            this.colStockInventoryId.Width = 55;
            // 
            // colUnitCost
            // 
            this.colUnitCost.AccessRoleIds = null;
            this.colUnitCost.ColumnWidthRate = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.colUnitCost.DisplayFormat.FormatString = "{0:n2}";
            this.colUnitCost.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Custom;
            this.colUnitCost.FieldName = "UnitCost";
            this.colUnitCost.IsVariableDisplayFormat = false;
            this.colUnitCost.Name = "colUnitCost";
            this.colUnitCost.Width = 55;
            // 
            // colLocation
            // 
            this.colLocation.AccessRoleIds = null;
            this.colLocation.ColumnWidthRate = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.colLocation.FieldName = "Location";
            this.colLocation.IsVariableDisplayFormat = false;
            this.colLocation.Name = "colLocation";
            this.colLocation.Width = 53;
            // 
            // colPackageId
            // 
            this.colPackageId.AccessRoleIds = null;
            this.colPackageId.ColumnWidthRate = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.colPackageId.FieldName = "PackageId";
            this.colPackageId.IsVariableDisplayFormat = false;
            this.colPackageId.Name = "colPackageId";
            // 
            // colStockPackageType
            // 
            this.colStockPackageType.AccessRoleIds = null;
            this.colStockPackageType.ColumnWidthRate = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.colStockPackageType.FieldName = "StockPackageType";
            this.colStockPackageType.IsVariableDisplayFormat = false;
            this.colStockPackageType.Name = "colStockPackageType";
            // 
            // colUnitOfMeasure
            // 
            this.colUnitOfMeasure.AccessRoleIds = null;
            this.colUnitOfMeasure.AppearanceCell.Options.UseTextOptions = true;
            this.colUnitOfMeasure.AppearanceCell.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.colUnitOfMeasure.AppearanceHeader.Options.UseTextOptions = true;
            this.colUnitOfMeasure.AppearanceHeader.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.colUnitOfMeasure.Caption = "Unit Of Measure";
            this.colUnitOfMeasure.ColumnWidthRate = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.colUnitOfMeasure.FieldName = "UnitOfMeasure";
            this.colUnitOfMeasure.IsVariableDisplayFormat = false;
            this.colUnitOfMeasure.Name = "colUnitOfMeasure";
            this.colUnitOfMeasure.Tag = true;
            this.colUnitOfMeasure.Visible = true;
            this.colUnitOfMeasure.VisibleIndex = 4;
            this.colUnitOfMeasure.Width = 91;
            // 
            // colDocNo
            // 
            this.colDocNo.AccessRoleIds = null;
            this.colDocNo.Caption = "Doc No";
            this.colDocNo.ColumnWidthRate = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.colDocNo.FieldName = "DocNo";
            this.colDocNo.IsVariableDisplayFormat = false;
            this.colDocNo.Name = "colDocNo";
            this.colDocNo.Tag = true;
            this.colDocNo.Visible = true;
            this.colDocNo.VisibleIndex = 1;
            this.colDocNo.Width = 121;
            // 
            // colClassName
            // 
            this.colClassName.AccessRoleIds = null;
            this.colClassName.ColumnWidthRate = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.colClassName.FieldName = "ClassName";
            this.colClassName.IsVariableDisplayFormat = false;
            this.colClassName.Name = "colClassName";
            this.colClassName.Width = 84;
            // 
            // colDocumentId
            // 
            this.colDocumentId.AccessRoleIds = null;
            this.colDocumentId.AppearanceCell.Options.UseTextOptions = true;
            this.colDocumentId.AppearanceCell.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.colDocumentId.AppearanceHeader.Options.UseTextOptions = true;
            this.colDocumentId.AppearanceHeader.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.colDocumentId.Caption = "Doc Id";
            this.colDocumentId.ColumnWidthRate = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.colDocumentId.FieldName = "DocumentId";
            this.colDocumentId.IsVariableDisplayFormat = false;
            this.colDocumentId.Name = "colDocumentId";
            this.colDocumentId.Width = 85;
            // 
            // colNameOfBuyer
            // 
            this.colNameOfBuyer.AccessRoleIds = null;
            this.colNameOfBuyer.ColumnWidthRate = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.colNameOfBuyer.FieldName = "NameOfBuyer";
            this.colNameOfBuyer.IsVariableDisplayFormat = false;
            this.colNameOfBuyer.Name = "colNameOfBuyer";
            this.colNameOfBuyer.Visible = true;
            this.colNameOfBuyer.VisibleIndex = 0;
            this.colNameOfBuyer.Width = 143;
            // 
            // colQuantity
            // 
            this.colQuantity.AccessRoleIds = null;
            this.colQuantity.AppearanceCell.Options.UseTextOptions = true;
            this.colQuantity.AppearanceCell.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.colQuantity.AppearanceHeader.Options.UseTextOptions = true;
            this.colQuantity.AppearanceHeader.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.colQuantity.Caption = "Qty";
            this.colQuantity.ColumnWidthRate = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.colQuantity.DisplayFormat.FormatString = "{0:n2}";
            this.colQuantity.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Custom;
            this.colQuantity.FieldName = "Quantity";
            this.colQuantity.IsVariableDisplayFormat = false;
            this.colQuantity.Name = "colQuantity";
            this.colQuantity.Tag = true;
            this.colQuantity.Visible = true;
            this.colQuantity.VisibleIndex = 5;
            this.colQuantity.Width = 86;
            // 
            // colSalesHeaderId
            // 
            this.colSalesHeaderId.AccessRoleIds = null;
            this.colSalesHeaderId.AppearanceCell.Options.UseTextOptions = true;
            this.colSalesHeaderId.AppearanceCell.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.colSalesHeaderId.AppearanceHeader.Options.UseTextOptions = true;
            this.colSalesHeaderId.AppearanceHeader.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.colSalesHeaderId.ColumnWidthRate = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.colSalesHeaderId.FieldName = "SalesHeaderId";
            this.colSalesHeaderId.IsVariableDisplayFormat = false;
            this.colSalesHeaderId.Name = "colSalesHeaderId";
            this.colSalesHeaderId.Width = 50;
            // 
            // colSerialNumbers
            // 
            this.colSerialNumbers.AccessRoleIds = null;
            this.colSerialNumbers.ColumnWidthRate = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.colSerialNumbers.FieldName = "SerialNumbers";
            this.colSerialNumbers.IsVariableDisplayFormat = false;
            this.colSerialNumbers.Name = "colSerialNumbers";
            this.colSerialNumbers.Visible = true;
            this.colSerialNumbers.VisibleIndex = 6;
            this.colSerialNumbers.Width = 215;
            // 
            // colTotalPriceTaxExcluded
            // 
            this.colTotalPriceTaxExcluded.AccessRoleIds = null;
            this.colTotalPriceTaxExcluded.AppearanceCell.Options.UseTextOptions = true;
            this.colTotalPriceTaxExcluded.AppearanceCell.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far;
            this.colTotalPriceTaxExcluded.AppearanceHeader.Options.UseTextOptions = true;
            this.colTotalPriceTaxExcluded.AppearanceHeader.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far;
            this.colTotalPriceTaxExcluded.ColumnWidthRate = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.colTotalPriceTaxExcluded.DisplayFormat.FormatString = "{0:n2}";
            this.colTotalPriceTaxExcluded.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Custom;
            this.colTotalPriceTaxExcluded.FieldName = "TotalPriceTaxExcluded";
            this.colTotalPriceTaxExcluded.IsVariableDisplayFormat = false;
            this.colTotalPriceTaxExcluded.Name = "colTotalPriceTaxExcluded";
            this.colTotalPriceTaxExcluded.Visible = true;
            this.colTotalPriceTaxExcluded.VisibleIndex = 9;
            this.colTotalPriceTaxExcluded.Width = 113;
            // 
            // colTotalPriceTaxIncluded
            // 
            this.colTotalPriceTaxIncluded.AccessRoleIds = null;
            this.colTotalPriceTaxIncluded.AppearanceCell.Options.UseTextOptions = true;
            this.colTotalPriceTaxIncluded.AppearanceCell.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far;
            this.colTotalPriceTaxIncluded.AppearanceHeader.Options.UseTextOptions = true;
            this.colTotalPriceTaxIncluded.AppearanceHeader.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far;
            this.colTotalPriceTaxIncluded.ColumnWidthRate = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.colTotalPriceTaxIncluded.DisplayFormat.FormatString = "{0:n2}";
            this.colTotalPriceTaxIncluded.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Custom;
            this.colTotalPriceTaxIncluded.FieldName = "TotalPriceTaxIncluded";
            this.colTotalPriceTaxIncluded.IsVariableDisplayFormat = false;
            this.colTotalPriceTaxIncluded.Name = "colTotalPriceTaxIncluded";
            this.colTotalPriceTaxIncluded.Visible = true;
            this.colTotalPriceTaxIncluded.VisibleIndex = 11;
            this.colTotalPriceTaxIncluded.Width = 91;
            // 
            // colTotalSalesTax
            // 
            this.colTotalSalesTax.AccessRoleIds = null;
            this.colTotalSalesTax.AppearanceCell.Options.UseTextOptions = true;
            this.colTotalSalesTax.AppearanceCell.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far;
            this.colTotalSalesTax.AppearanceHeader.Options.UseTextOptions = true;
            this.colTotalSalesTax.AppearanceHeader.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far;
            this.colTotalSalesTax.ColumnWidthRate = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.colTotalSalesTax.DisplayFormat.FormatString = "{0:n2}";
            this.colTotalSalesTax.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Custom;
            this.colTotalSalesTax.FieldName = "TotalSalesTax";
            this.colTotalSalesTax.IsVariableDisplayFormat = false;
            this.colTotalSalesTax.Name = "colTotalSalesTax";
            this.colTotalSalesTax.Visible = true;
            this.colTotalSalesTax.VisibleIndex = 10;
            this.colTotalSalesTax.Width = 84;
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
            this.colTransactionDate.VisibleIndex = 2;
            this.colTransactionDate.Width = 99;
            // 
            // colUnitPrice
            // 
            this.colUnitPrice.AccessRoleIds = null;
            this.colUnitPrice.AppearanceCell.Options.UseTextOptions = true;
            this.colUnitPrice.AppearanceCell.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far;
            this.colUnitPrice.AppearanceHeader.Options.UseTextOptions = true;
            this.colUnitPrice.AppearanceHeader.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far;
            this.colUnitPrice.ColumnWidthRate = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.colUnitPrice.DisplayFormat.FormatString = "{0:n2}";
            this.colUnitPrice.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Custom;
            this.colUnitPrice.FieldName = "UnitPrice";
            this.colUnitPrice.IsVariableDisplayFormat = false;
            this.colUnitPrice.Name = "colUnitPrice";
            this.colUnitPrice.Visible = true;
            this.colUnitPrice.VisibleIndex = 7;
            this.colUnitPrice.Width = 98;
            // 
            // colInventoryId
            // 
            this.colInventoryId.AccessRoleIds = null;
            this.colInventoryId.AppearanceCell.Options.UseTextOptions = true;
            this.colInventoryId.AppearanceCell.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.colInventoryId.AppearanceHeader.Options.UseTextOptions = true;
            this.colInventoryId.AppearanceHeader.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.colInventoryId.ColumnWidthRate = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.colInventoryId.FieldName = "InventoryId";
            this.colInventoryId.IsVariableDisplayFormat = false;
            this.colInventoryId.Name = "colInventoryId";
            this.colInventoryId.Visible = true;
            this.colInventoryId.VisibleIndex = 12;
            this.colInventoryId.Width = 87;
            // 
            // colTotalAmount
            // 
            this.colTotalAmount.AccessRoleIds = null;
            this.colTotalAmount.AppearanceCell.Options.UseTextOptions = true;
            this.colTotalAmount.AppearanceCell.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far;
            this.colTotalAmount.AppearanceHeader.Options.UseTextOptions = true;
            this.colTotalAmount.AppearanceHeader.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far;
            this.colTotalAmount.Caption = "Total Price";
            this.colTotalAmount.ColumnWidthRate = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.colTotalAmount.DisplayFormat.FormatString = "{0:n2}";
            this.colTotalAmount.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Custom;
            this.colTotalAmount.FieldName = "TotalAmount";
            this.colTotalAmount.IsVariableDisplayFormat = false;
            this.colTotalAmount.Name = "colTotalAmount";
            this.colTotalAmount.Visible = true;
            this.colTotalAmount.VisibleIndex = 8;
            this.colTotalAmount.Width = 95;
            // 
            // colStockDescription
            // 
            this.colStockDescription.AccessRoleIds = null;
            this.colStockDescription.ColumnWidthRate = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.colStockDescription.FieldName = "StockDescription";
            this.colStockDescription.IsVariableDisplayFormat = false;
            this.colStockDescription.Name = "colStockDescription";
            this.colStockDescription.Visible = true;
            this.colStockDescription.VisibleIndex = 3;
            this.colStockDescription.Width = 341;
            // 
            // colReferenceDoc
            // 
            this.colReferenceDoc.AccessRoleIds = null;
            this.colReferenceDoc.ColumnWidthRate = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.colReferenceDoc.FieldName = "ReferenceDoc";
            this.colReferenceDoc.IsVariableDisplayFormat = false;
            this.colReferenceDoc.Name = "colReferenceDoc";
            this.colReferenceDoc.Visible = true;
            this.colReferenceDoc.VisibleIndex = 13;
            this.colReferenceDoc.Width = 107;
            // 
            // colReferenceDoc2
            // 
            this.colReferenceDoc2.AccessRoleIds = null;
            this.colReferenceDoc2.ColumnWidthRate = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.colReferenceDoc2.FieldName = "ReferenceDoc2";
            this.colReferenceDoc2.IsVariableDisplayFormat = false;
            this.colReferenceDoc2.Name = "colReferenceDoc2";
            this.colReferenceDoc2.Visible = true;
            this.colReferenceDoc2.VisibleIndex = 14;
            this.colReferenceDoc2.Width = 95;
            // 
            // colSalesDetailId
            // 
            this.colSalesDetailId.AccessRoleIds = null;
            this.colSalesDetailId.ColumnWidthRate = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.colSalesDetailId.FieldName = "SalesDetailId";
            this.colSalesDetailId.IsVariableDisplayFormat = false;
            this.colSalesDetailId.Name = "colSalesDetailId";
            this.colSalesDetailId.Visible = true;
            this.colSalesDetailId.VisibleIndex = 15;
            // 
            // repositoryItemMemoExEdit1
            // 
            this.repositoryItemMemoExEdit1.AutoHeight = false;
            this.repositoryItemMemoExEdit1.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.repositoryItemMemoExEdit1.Name = "repositoryItemMemoExEdit1";
            // 
            // xpDataViewStockByDescription1
            // 
            this.xpDataViewStockByDescription1.Properties.AddRange(new DevExpress.Xpo.DataViewProperty[] {
            new DevExpress.Xpo.DataViewProperty("StockId", typeof(int)),
            new DevExpress.Xpo.DataViewProperty("Description", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("StockId", typeof(int)),
            new DevExpress.Xpo.DataViewProperty("Description", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("StockId", typeof(int)),
            new DevExpress.Xpo.DataViewProperty("Description", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("StockId", typeof(int)),
            new DevExpress.Xpo.DataViewProperty("Description", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("StockId", typeof(int)),
            new DevExpress.Xpo.DataViewProperty("Description", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("StockId", typeof(int)),
            new DevExpress.Xpo.DataViewProperty("Description", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("StockId", typeof(int)),
            new DevExpress.Xpo.DataViewProperty("Description", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("StockId", typeof(int)),
            new DevExpress.Xpo.DataViewProperty("Description", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("StockId", typeof(int)),
            new DevExpress.Xpo.DataViewProperty("Description", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("StockId", typeof(int)),
            new DevExpress.Xpo.DataViewProperty("Description", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("StockId", typeof(int)),
            new DevExpress.Xpo.DataViewProperty("Description", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("StockId", typeof(int)),
            new DevExpress.Xpo.DataViewProperty("Description", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("StockId", typeof(int)),
            new DevExpress.Xpo.DataViewProperty("Description", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("StockId", typeof(int)),
            new DevExpress.Xpo.DataViewProperty("Description", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("StockId", typeof(int)),
            new DevExpress.Xpo.DataViewProperty("Description", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("StockId", typeof(int)),
            new DevExpress.Xpo.DataViewProperty("Description", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("StockId", typeof(int)),
            new DevExpress.Xpo.DataViewProperty("Description", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("StockId", typeof(int)),
            new DevExpress.Xpo.DataViewProperty("Description", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("StockId", typeof(int)),
            new DevExpress.Xpo.DataViewProperty("Description", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("StockId", typeof(int)),
            new DevExpress.Xpo.DataViewProperty("Description", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("StockId", typeof(int)),
            new DevExpress.Xpo.DataViewProperty("Description", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("StockId", typeof(int)),
            new DevExpress.Xpo.DataViewProperty("Description", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("StockId", typeof(int)),
            new DevExpress.Xpo.DataViewProperty("Description", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("StockId", typeof(int)),
            new DevExpress.Xpo.DataViewProperty("Description", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("StockId", typeof(int)),
            new DevExpress.Xpo.DataViewProperty("Description", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("StockId", typeof(int)),
            new DevExpress.Xpo.DataViewProperty("StockInventoryId", typeof(int)),
            new DevExpress.Xpo.DataViewProperty("Description", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("OnHand", typeof(decimal)),
            new DevExpress.Xpo.DataViewProperty("UnitCost", typeof(decimal)),
            new DevExpress.Xpo.DataViewProperty("RetailPrice", typeof(decimal)),
            new DevExpress.Xpo.DataViewProperty("WholesalePrice", typeof(decimal)),
            new DevExpress.Xpo.DataViewProperty("IsConsigned", typeof(bool)),
            new DevExpress.Xpo.DataViewProperty("CashPrice", typeof(decimal)),
            new DevExpress.Xpo.DataViewProperty("ClassName", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("GenericName", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("FamilyName", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("CategoryName", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("Location", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("TermPrice", typeof(decimal)),
            new DevExpress.Xpo.DataViewProperty("WarehouseId", typeof(int)),
            new DevExpress.Xpo.DataViewProperty("UnitOfMeasure", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("Tag", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("ItemCode", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("StockPackageType", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("PackageId", typeof(int)),
            new DevExpress.Xpo.DataViewProperty("ShortDescription", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("IsForSale", typeof(bool)),
            new DevExpress.Xpo.DataViewProperty("IsDerivedStock", typeof(bool)),
            new DevExpress.Xpo.DataViewProperty("IsActive", typeof(bool)),
            new DevExpress.Xpo.DataViewProperty("IsQtyOnHandWeightBased", typeof(bool)),
            new DevExpress.Xpo.DataViewProperty("IsOnline", typeof(bool)),
            new DevExpress.Xpo.DataViewProperty("StockCategoryId", typeof(int)),
            new DevExpress.Xpo.DataViewProperty("StockFamilyId", typeof(int)),
            new DevExpress.Xpo.DataViewProperty("PartNumber", typeof(string))});
            this.xpDataViewStockByDescription1.WhereClause = null;
            // 
            // xdlgSoldItems
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1091, 591);
            this.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.Name = "xdlgSoldItems";
            this.ReportHeader = "";
            this.Text = "Stock Selection Dialog";
            this.OnRestoreLayoutActivatedEvent += new McREAD.Utilities.xfrmBaseForm.OnRestoreLayoutActivatedEventHandler(this.xdlgStockInventoryView_OnRestoreLayoutActivatedEvent);
            this.OnSaveLayoutActivatedEvent += new McREAD.Utilities.xfrmBaseForm.OnSaveLayoutActivatedEventHandler(this.xdlgStockInventoryView_OnSaveLayoutActivatedEvent);
            this.OnAcceptActivatedEvent += new McREAD.Utilities.xfrmBaseForm.OnAcceptActivatedEventHandler(this.xdlgStockInventoryView_OnAcceptActivatedEvent);
            this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.xdlgStockInventoryView_KeyDown);
            ((System.ComponentModel.ISupportInitialize)(this.barAndDockingController0)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.defaultBarAndDockingController0.Controller)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.printingSystem0)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.ribbonControl0)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.panelControl0)).EndInit();
            this.panelControl0.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.progressBarControl0.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridControl1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.xpDataViewSoldItemsView1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridView1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.repositoryItemMemoExEdit1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.xpDataViewStockByDescription1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private Enterprise.Controls.DerivedClasses.McGridControl gridControl1;
        private Enterprise.Controls.DerivedClasses.McGridView gridView1;
        private Controls.InheritedControls.xpDataViewStockByDescription xpDataViewStockByDescription1;
        private InheritedControls.XPDataView xpDataViewSoldItemsView1;
        private Enterprise.Controls.DerivedClasses.McGridColumn colStockInventoryId;
        private Enterprise.Controls.DerivedClasses.McGridColumn colUnitCost;
        private Enterprise.Controls.DerivedClasses.McGridColumn colLocation;
        private DerivedClasses.McGridColumn colPackageId;
        private DerivedClasses.McGridColumn colStockPackageType;
        private DerivedClasses.McGridColumn colUnitOfMeasure;
        private DevExpress.XtraEditors.Repository.RepositoryItemMemoExEdit repositoryItemMemoExEdit1;
        private DerivedClasses.McGridColumn colDocNo;
        private DerivedClasses.McGridColumn colClassName;
        private DerivedClasses.McGridColumn colDocumentId;
        private DerivedClasses.McGridColumn colNameOfBuyer;
        private DerivedClasses.McGridColumn colQuantity;
        private DerivedClasses.McGridColumn colSalesHeaderId;
        private DerivedClasses.McGridColumn colSerialNumbers;
        private DerivedClasses.McGridColumn colTotalPriceTaxExcluded;
        private DerivedClasses.McGridColumn colTotalPriceTaxIncluded;
        private DerivedClasses.McGridColumn colTotalSalesTax;
        private DerivedClasses.McGridColumn colTransactionDate;
        private DerivedClasses.McGridColumn colUnitPrice;
        private DerivedClasses.McGridColumn colInventoryId;
        private DerivedClasses.McGridColumn colTotalAmount;
        private DerivedClasses.McGridColumn colStockDescription;
        private DerivedClasses.McGridColumn colReferenceDoc;
        private DerivedClasses.McGridColumn colReferenceDoc2;
        private DerivedClasses.McGridColumn colSalesDetailId;
    }
}