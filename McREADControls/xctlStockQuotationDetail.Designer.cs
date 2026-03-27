namespace Enterprise.Controls
{
    partial class xctlStockQuotationDetail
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

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            DevExpress.XtraGrid.StyleFormatCondition styleFormatCondition1 = new DevExpress.XtraGrid.StyleFormatCondition();
            DevExpress.XtraGrid.StyleFormatCondition styleFormatCondition2 = new DevExpress.XtraGrid.StyleFormatCondition();
            this.colUnitOfMeasure = new DevExpress.XtraGrid.Columns.GridColumn();
            this.repositoryItemLookUpEditUoM = new DevExpress.XtraEditors.Repository.RepositoryItemLookUpEdit();
            this.measurementUnitBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.enterpriseDataset = new Enterprise.Controls.EnterpriseDataset();
            this.repositoryItemCalcEditQty = new DevExpress.XtraEditors.Repository.RepositoryItemCalcEdit();
            this.gridControl1 = new DevExpress.XtraGrid.GridControl();
            this.contextMenuStrip1 = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.toolStripDeleteItem = new System.Windows.Forms.ToolStripMenuItem();
            this.clearItemsToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.stockTransactionDetailBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.gridView1 = new DevExpress.XtraGrid.Views.Grid.GridView();
            this.colIsSelected = new DevExpress.XtraGrid.Columns.GridColumn();
            this.repositoryItemCheckEditPQItemSelected = new DevExpress.XtraEditors.Repository.RepositoryItemCheckEdit();
            this.colDescription = new DevExpress.XtraGrid.Columns.GridColumn();
            this.repositoryItemMemoEdit1 = new DevExpress.XtraEditors.Repository.RepositoryItemMemoEdit();
            this.colOrderNumber = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colBrandId = new DevExpress.XtraGrid.Columns.GridColumn();
            this.repositoryItemLookUpEditStockBrand = new DevExpress.XtraEditors.Repository.RepositoryItemLookUpEdit();
            this.bindingSourceBrand = new System.Windows.Forms.BindingSource(this.components);
            this.colStockPackageType = new DevExpress.XtraGrid.Columns.GridColumn();
            this.repositoryItemLookUpEditPackageType = new DevExpress.XtraEditors.Repository.RepositoryItemLookUpEdit();
            this.packageTypeBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.colPackageId = new DevExpress.XtraGrid.Columns.GridColumn();
            this.repositoryItemLookUpEditPackage = new DevExpress.XtraEditors.Repository.RepositoryItemLookUpEdit();
            this.packageBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.colStockId = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colPackedQty = new DevExpress.XtraGrid.Columns.GridColumn();
            this.repositoryItemSpinEditPackedQty = new DevExpress.XtraEditors.Repository.RepositoryItemSpinEdit();
            this.colQuantity = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colPackedUnitCost = new DevExpress.XtraGrid.Columns.GridColumn();
            this.repositoryItemCalcEditPackedUCost = new DevExpress.XtraEditors.Repository.RepositoryItemCalcEdit();
            this.colPackedTotalCost = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colUnitCost = new DevExpress.XtraGrid.Columns.GridColumn();
            this.repositoryItemCalcEditUnitCost = new DevExpress.XtraEditors.Repository.RepositoryItemCalcEdit();
            this.colTotalCost = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colQtyPerItem = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colTotalCostTaxIncluded = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colTotalCostTaxExcluded = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colUnitCostIsTaxIncluded = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colUnitCostTax = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colUnitCostTaxExcluded = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colUnitCostTaxIncluded = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colIsTaxIncluded = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colVAT_InputAmount = new DevExpress.XtraGrid.Columns.GridColumn();
            this.repositoryItemLookUpEdit1 = new DevExpress.XtraEditors.Repository.RepositoryItemLookUpEdit();
            this.stockInventoryLookUpBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.repositoryItemCheckEdit1 = new DevExpress.XtraEditors.Repository.RepositoryItemCheckEdit();
            this.repositoryItemLookUpEditPRStockDetails = new DevExpress.XtraEditors.Repository.RepositoryItemLookUpEdit();
            this.stockQuotationViewBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.repositoryItemComboBox1 = new DevExpress.XtraEditors.Repository.RepositoryItemComboBox();
            this.repositoryItemCheckEditSelect = new DevExpress.XtraEditors.Repository.RepositoryItemCheckEdit();
            this.stockClassBrandBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.stockClassBrandViewBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.pRStockDetailsViewBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.stockInventoryView1BindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.stockInventoryView1TableAdapter = new Enterprise.Controls.EnterpriseDatasetTableAdapters.StockInventoryView1TableAdapter();
            this.stockInventoryLookUpTableAdapter = new Enterprise.Controls.EnterpriseDatasetTableAdapters.StockInventoryLookUpTableAdapter();
            this.packageTypeTableAdapter = new Enterprise.Controls.EnterpriseDatasetTableAdapters.PackageTypeTableAdapter();
            this.packageTableAdapter = new Enterprise.Controls.EnterpriseDatasetTableAdapters.PackageTableAdapter();
            this.pRStockDetailsViewTableAdapter = new Enterprise.Controls.EnterpriseDatasetTableAdapters.PRStockDetailsViewTableAdapter();
            this.stockQuotationBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.stockQuotationTableAdapter = new Enterprise.Controls.EnterpriseDatasetTableAdapters.StockQuotationTableAdapter();
            this.stockQuotationViewTableAdapter = new Enterprise.Controls.EnterpriseDatasetTableAdapters.StockQuotationViewTableAdapter();
            this.stockClassBrandTableAdapter = new Enterprise.Controls.EnterpriseDatasetTableAdapters.StockClassBrandTableAdapter();
            this.stockClassBrandViewTableAdapter = new Enterprise.Controls.EnterpriseDatasetTableAdapters.StockClassBrandViewTableAdapter();
            this.stockGenericDescriptionViewTableAdapter = new Enterprise.Controls.EnterpriseDatasetTableAdapters.StockGenericDescriptionViewTableAdapter();
            this.pRStockDetailsByGenericDescriptionViewTableAdapter = new Enterprise.Controls.EnterpriseDatasetTableAdapters.PRStockDetailsByGenericDescriptionViewTableAdapter();
            this.pRStockGenericDescriptionBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.brandTableAdapter = new Enterprise.Controls.EnterpriseDatasetTableAdapters.BrandTableAdapter();
            this.measurementUnitTableAdapter = new Enterprise.Controls.EnterpriseDatasetTableAdapters.MeasurementUnitTableAdapter();
            this.packageTypeBindingSource1 = new System.Windows.Forms.BindingSource(this.components);
            ((System.ComponentModel.ISupportInitialize)(this.repositoryItemLookUpEditUoM)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.measurementUnitBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.enterpriseDataset)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.repositoryItemCalcEditQty)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridControl1)).BeginInit();
            this.contextMenuStrip1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.stockTransactionDetailBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridView1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.repositoryItemCheckEditPQItemSelected)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.repositoryItemMemoEdit1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.repositoryItemLookUpEditStockBrand)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.bindingSourceBrand)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.repositoryItemLookUpEditPackageType)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.packageTypeBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.repositoryItemLookUpEditPackage)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.packageBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.repositoryItemSpinEditPackedQty)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.repositoryItemCalcEditPackedUCost)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.repositoryItemCalcEditUnitCost)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.repositoryItemLookUpEdit1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.stockInventoryLookUpBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.repositoryItemCheckEdit1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.repositoryItemLookUpEditPRStockDetails)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.stockQuotationViewBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.repositoryItemComboBox1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.repositoryItemCheckEditSelect)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.stockClassBrandBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.stockClassBrandViewBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pRStockDetailsViewBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.stockInventoryView1BindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.stockQuotationBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pRStockGenericDescriptionBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.packageTypeBindingSource1)).BeginInit();
            this.SuspendLayout();
            // 
            // colUnitOfMeasure
            // 
            this.colUnitOfMeasure.AppearanceCell.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F);
            this.colUnitOfMeasure.AppearanceCell.Options.UseFont = true;
            this.colUnitOfMeasure.AppearanceCell.Options.UseTextOptions = true;
            this.colUnitOfMeasure.AppearanceCell.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.colUnitOfMeasure.AppearanceHeader.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold);
            this.colUnitOfMeasure.AppearanceHeader.Options.UseFont = true;
            this.colUnitOfMeasure.AppearanceHeader.Options.UseTextOptions = true;
            this.colUnitOfMeasure.AppearanceHeader.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.colUnitOfMeasure.Caption = "UoM";
            this.colUnitOfMeasure.ColumnEdit = this.repositoryItemLookUpEditUoM;
            this.colUnitOfMeasure.FieldName = "UnitOfMeasure";
            this.colUnitOfMeasure.MinWidth = 37;
            this.colUnitOfMeasure.Name = "colUnitOfMeasure";
            this.colUnitOfMeasure.OptionsColumn.AllowSort = DevExpress.Utils.DefaultBoolean.False;
            this.colUnitOfMeasure.ToolTip = "select UoM from list or type New UoM and press ENTER. Do not leave empty";
            this.colUnitOfMeasure.Visible = true;
            this.colUnitOfMeasure.VisibleIndex = 3;
            this.colUnitOfMeasure.Width = 132;
            // 
            // repositoryItemLookUpEditUoM
            // 
            this.repositoryItemLookUpEditUoM.AutoHeight = false;
            this.repositoryItemLookUpEditUoM.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.repositoryItemLookUpEditUoM.Columns.AddRange(new DevExpress.XtraEditors.Controls.LookUpColumnInfo[] {
            new DevExpress.XtraEditors.Controls.LookUpColumnInfo("Abbrevation", "Abbrevation", 69, DevExpress.Utils.FormatType.None, "", true, DevExpress.Utils.HorzAlignment.Near, DevExpress.Data.ColumnSortOrder.None, DevExpress.Utils.DefaultBoolean.Default),
            new DevExpress.XtraEditors.Controls.LookUpColumnInfo("UnitOfMeasure", "Unit Of Measure", 101, DevExpress.Utils.FormatType.None, "", true, DevExpress.Utils.HorzAlignment.Near, DevExpress.Data.ColumnSortOrder.None, DevExpress.Utils.DefaultBoolean.Default)});
            this.repositoryItemLookUpEditUoM.DataSource = this.measurementUnitBindingSource;
            this.repositoryItemLookUpEditUoM.DisplayMember = "UnitOfMeasure";
            this.repositoryItemLookUpEditUoM.Name = "repositoryItemLookUpEditUoM";
            this.repositoryItemLookUpEditUoM.NullText = "-";
            this.repositoryItemLookUpEditUoM.TextEditStyle = DevExpress.XtraEditors.Controls.TextEditStyles.Standard;
            this.repositoryItemLookUpEditUoM.ValueMember = "UnitOfMeasure";
            this.repositoryItemLookUpEditUoM.ProcessNewValue += new DevExpress.XtraEditors.Controls.ProcessNewValueEventHandler(this.repositoryItemLookUpEditUoM_ProcessNewValue);
            // 
            // measurementUnitBindingSource
            // 
            this.measurementUnitBindingSource.DataMember = "MeasurementUnit";
            this.measurementUnitBindingSource.DataSource = this.enterpriseDataset;
            // 
            // enterpriseDataset
            // 
            this.enterpriseDataset.DataSetName = "EnterpriseDataset";
            this.enterpriseDataset.EnforceConstraints = false;
            this.enterpriseDataset.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // repositoryItemCalcEditQty
            // 
            this.repositoryItemCalcEditQty.AutoHeight = false;
            this.repositoryItemCalcEditQty.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.repositoryItemCalcEditQty.Name = "repositoryItemCalcEditQty";
            this.repositoryItemCalcEditQty.NullText = "-";
            this.repositoryItemCalcEditQty.ValueChanged += new System.EventHandler(this.repositoryItemCalcEditQty_ValueChanged);
            // 
            // gridControl1
            // 
            this.gridControl1.ContextMenuStrip = this.contextMenuStrip1;
            this.gridControl1.DataSource = this.stockTransactionDetailBindingSource;
            this.gridControl1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.gridControl1.EmbeddedNavigator.Margin = new System.Windows.Forms.Padding(5, 6, 5, 6);
            this.gridControl1.Location = new System.Drawing.Point(0, 0);
            this.gridControl1.MainView = this.gridView1;
            this.gridControl1.Margin = new System.Windows.Forms.Padding(5, 6, 5, 6);
            this.gridControl1.Name = "gridControl1";
            this.gridControl1.RepositoryItems.AddRange(new DevExpress.XtraEditors.Repository.RepositoryItem[] {
            this.repositoryItemLookUpEdit1,
            this.repositoryItemCalcEditQty,
            this.repositoryItemCalcEditUnitCost,
            this.repositoryItemLookUpEditPackageType,
            this.repositoryItemLookUpEditPackage,
            this.repositoryItemCheckEdit1,
            this.repositoryItemLookUpEditPRStockDetails,
            this.repositoryItemSpinEditPackedQty,
            this.repositoryItemCalcEditPackedUCost,
            this.repositoryItemLookUpEditStockBrand,
            this.repositoryItemComboBox1,
            this.repositoryItemCheckEditSelect,
            this.repositoryItemCheckEditPQItemSelected,
            this.repositoryItemLookUpEditUoM,
            this.repositoryItemMemoEdit1});
            this.gridControl1.Size = new System.Drawing.Size(2418, 618);
            this.gridControl1.TabIndex = 2;
            this.gridControl1.ViewCollection.AddRange(new DevExpress.XtraGrid.Views.Base.BaseView[] {
            this.gridView1});
            // 
            // contextMenuStrip1
            // 
            this.contextMenuStrip1.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.contextMenuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.toolStripDeleteItem,
            this.clearItemsToolStripMenuItem});
            this.contextMenuStrip1.Name = "contextMenuStrip1";
            this.contextMenuStrip1.Size = new System.Drawing.Size(262, 68);
            // 
            // toolStripDeleteItem
            // 
            this.toolStripDeleteItem.Name = "toolStripDeleteItem";
            this.toolStripDeleteItem.Size = new System.Drawing.Size(261, 32);
            this.toolStripDeleteItem.Text = "Delete Selected Item/s";
            this.toolStripDeleteItem.Click += new System.EventHandler(this.toolStripDeleteItem_Click);
            // 
            // clearItemsToolStripMenuItem
            // 
            this.clearItemsToolStripMenuItem.Name = "clearItemsToolStripMenuItem";
            this.clearItemsToolStripMenuItem.Size = new System.Drawing.Size(261, 32);
            this.clearItemsToolStripMenuItem.Text = "Clear Items";
            // 
            // stockTransactionDetailBindingSource
            // 
            this.stockTransactionDetailBindingSource.DataMember = "StockTransactionDetail";
            this.stockTransactionDetailBindingSource.DataSource = this.enterpriseDataset;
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
            this.gridView1.Appearance.HeaderPanel.Font = new System.Drawing.Font("Tahoma", 9.75F);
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
            this.colIsSelected,
            this.colDescription,
            this.colOrderNumber,
            this.colBrandId,
            this.colStockPackageType,
            this.colPackageId,
            this.colStockId,
            this.colUnitOfMeasure,
            this.colPackedQty,
            this.colQuantity,
            this.colPackedUnitCost,
            this.colPackedTotalCost,
            this.colUnitCost,
            this.colTotalCost,
            this.colQtyPerItem,
            this.colTotalCostTaxIncluded,
            this.colTotalCostTaxExcluded,
            this.colUnitCostIsTaxIncluded,
            this.colUnitCostTax,
            this.colUnitCostTaxExcluded,
            this.colUnitCostTaxIncluded,
            this.colIsTaxIncluded,
            this.colVAT_InputAmount});
            this.gridView1.CustomizationFormBounds = new System.Drawing.Rectangle(1064, 407, 396, 432);
            this.gridView1.DetailHeight = 647;
            this.gridView1.FixedLineWidth = 3;
            styleFormatCondition1.Appearance.BackColor = System.Drawing.Color.Aquamarine;
            styleFormatCondition1.Appearance.Options.UseBackColor = true;
            styleFormatCondition1.Condition = DevExpress.XtraGrid.FormatConditionEnum.Expression;
            styleFormatCondition1.Expression = " [IsSelected] == True";
            styleFormatCondition2.Appearance.BackColor = System.Drawing.Color.Red;
            styleFormatCondition2.Appearance.BackColor2 = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            styleFormatCondition2.Appearance.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.ForwardDiagonal;
            styleFormatCondition2.Appearance.Options.UseBackColor = true;
            styleFormatCondition2.ApplyToRow = true;
            styleFormatCondition2.Column = this.colUnitOfMeasure;
            styleFormatCondition2.Condition = DevExpress.XtraGrid.FormatConditionEnum.Expression;
            styleFormatCondition2.Expression = "IsNullOrEmpty([UnitOfMeasure])==true";
            this.gridView1.FormatConditions.AddRange(new DevExpress.XtraGrid.StyleFormatCondition[] {
            styleFormatCondition1,
            styleFormatCondition2});
            this.gridView1.GridControl = this.gridControl1;
            this.gridView1.Name = "gridView1";
            this.gridView1.OptionsCustomization.AllowGroup = false;
            this.gridView1.OptionsCustomization.AllowRowSizing = true;
            this.gridView1.OptionsCustomization.AllowSort = false;
            this.gridView1.OptionsLayout.StoreAllOptions = true;
            this.gridView1.OptionsPrint.PrintPreview = true;
            this.gridView1.OptionsView.ColumnAutoWidth = false;
            this.gridView1.OptionsView.ColumnHeaderAutoHeight = DevExpress.Utils.DefaultBoolean.True;
            this.gridView1.OptionsView.NewItemRowPosition = DevExpress.XtraGrid.Views.Grid.NewItemRowPosition.Bottom;
            this.gridView1.OptionsView.RowAutoHeight = true;
            this.gridView1.OptionsView.ShowFooter = true;
            this.gridView1.OptionsView.ShowGroupPanel = false;
            this.gridView1.PaintStyleName = "Skin";
            this.gridView1.SortInfo.AddRange(new DevExpress.XtraGrid.Columns.GridColumnSortInfo[] {
            new DevExpress.XtraGrid.Columns.GridColumnSortInfo(this.colOrderNumber, DevExpress.Data.ColumnSortOrder.Ascending)});
            this.gridView1.RowClick += new DevExpress.XtraGrid.Views.Grid.RowClickEventHandler(this.gridView1_RowClick);
            this.gridView1.CellValueChanged += new DevExpress.XtraGrid.Views.Base.CellValueChangedEventHandler(this.gridView1_CellValueChanged);
            // 
            // colIsSelected
            // 
            this.colIsSelected.AppearanceCell.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F);
            this.colIsSelected.AppearanceCell.Options.UseFont = true;
            this.colIsSelected.AppearanceCell.Options.UseTextOptions = true;
            this.colIsSelected.AppearanceCell.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.colIsSelected.AppearanceHeader.Options.UseTextOptions = true;
            this.colIsSelected.AppearanceHeader.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.colIsSelected.ColumnEdit = this.repositoryItemCheckEditPQItemSelected;
            this.colIsSelected.FieldName = "IsSelected";
            this.colIsSelected.MinWidth = 37;
            this.colIsSelected.Name = "colIsSelected";
            this.colIsSelected.ToolTip = "Check to inlcude in Price Quotation";
            this.colIsSelected.Visible = true;
            this.colIsSelected.VisibleIndex = 1;
            this.colIsSelected.Width = 88;
            // 
            // repositoryItemCheckEditPQItemSelected
            // 
            this.repositoryItemCheckEditPQItemSelected.AutoHeight = false;
            this.repositoryItemCheckEditPQItemSelected.Name = "repositoryItemCheckEditPQItemSelected";
            this.repositoryItemCheckEditPQItemSelected.EditValueChanged += new System.EventHandler(this.repositoryItemCheckEditPQItemSelected_EditValueChanged);
            // 
            // colDescription
            // 
            this.colDescription.AppearanceCell.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F);
            this.colDescription.AppearanceCell.Options.UseFont = true;
            this.colDescription.AppearanceCell.Options.UseTextOptions = true;
            this.colDescription.AppearanceCell.TextOptions.WordWrap = DevExpress.Utils.WordWrap.Wrap;
            this.colDescription.AppearanceHeader.Font = new System.Drawing.Font("Tahoma", 9.75F, System.Drawing.FontStyle.Bold);
            this.colDescription.AppearanceHeader.Options.UseFont = true;
            this.colDescription.Caption = "Stock Description";
            this.colDescription.ColumnEdit = this.repositoryItemMemoEdit1;
            this.colDescription.FieldName = "Description";
            this.colDescription.MinWidth = 37;
            this.colDescription.Name = "colDescription";
            this.colDescription.OptionsColumn.AllowEdit = false;
            this.colDescription.OptionsColumn.AllowSort = DevExpress.Utils.DefaultBoolean.False;
            this.colDescription.OptionsColumn.FixedWidth = true;
            this.colDescription.OptionsColumn.ReadOnly = true;
            this.colDescription.ToolTip = "Select Stock From List Or Type part of Description to search";
            this.colDescription.Visible = true;
            this.colDescription.VisibleIndex = 2;
            this.colDescription.Width = 518;
            // 
            // repositoryItemMemoEdit1
            // 
            this.repositoryItemMemoEdit1.Name = "repositoryItemMemoEdit1";
            // 
            // colOrderNumber
            // 
            this.colOrderNumber.AppearanceCell.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F);
            this.colOrderNumber.AppearanceCell.Options.UseFont = true;
            this.colOrderNumber.Caption = "#";
            this.colOrderNumber.FieldName = "OrderNumber";
            this.colOrderNumber.MinWidth = 37;
            this.colOrderNumber.Name = "colOrderNumber";
            this.colOrderNumber.Visible = true;
            this.colOrderNumber.VisibleIndex = 0;
            this.colOrderNumber.Width = 92;
            // 
            // colBrandId
            // 
            this.colBrandId.AppearanceCell.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F);
            this.colBrandId.AppearanceCell.Options.UseFont = true;
            this.colBrandId.Caption = "Brand";
            this.colBrandId.ColumnEdit = this.repositoryItemLookUpEditStockBrand;
            this.colBrandId.FieldName = "BrandId";
            this.colBrandId.MinWidth = 37;
            this.colBrandId.Name = "colBrandId";
            this.colBrandId.ToolTip = "Select Brand from List or Type New BrandName and press Enter";
            this.colBrandId.Width = 81;
            // 
            // repositoryItemLookUpEditStockBrand
            // 
            this.repositoryItemLookUpEditStockBrand.Appearance.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.repositoryItemLookUpEditStockBrand.Appearance.Options.UseFont = true;
            this.repositoryItemLookUpEditStockBrand.AppearanceDropDown.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.repositoryItemLookUpEditStockBrand.AppearanceDropDown.Options.UseFont = true;
            this.repositoryItemLookUpEditStockBrand.AppearanceDropDownHeader.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.repositoryItemLookUpEditStockBrand.AppearanceDropDownHeader.Options.UseFont = true;
            this.repositoryItemLookUpEditStockBrand.AutoHeight = false;
            this.repositoryItemLookUpEditStockBrand.BestFitMode = DevExpress.XtraEditors.Controls.BestFitMode.BestFitResizePopup;
            this.repositoryItemLookUpEditStockBrand.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.repositoryItemLookUpEditStockBrand.Columns.AddRange(new DevExpress.XtraEditors.Controls.LookUpColumnInfo[] {
            new DevExpress.XtraEditors.Controls.LookUpColumnInfo("BrandName", "Brand Name", 97, DevExpress.Utils.FormatType.None, "", true, DevExpress.Utils.HorzAlignment.Near, DevExpress.Data.ColumnSortOrder.None, DevExpress.Utils.DefaultBoolean.Default)});
            this.repositoryItemLookUpEditStockBrand.DataSource = this.bindingSourceBrand;
            this.repositoryItemLookUpEditStockBrand.DisplayMember = "BrandName";
            this.repositoryItemLookUpEditStockBrand.Name = "repositoryItemLookUpEditStockBrand";
            this.repositoryItemLookUpEditStockBrand.NullText = "-";
            this.repositoryItemLookUpEditStockBrand.TextEditStyle = DevExpress.XtraEditors.Controls.TextEditStyles.Standard;
            this.repositoryItemLookUpEditStockBrand.ValueMember = "BrandId";
            this.repositoryItemLookUpEditStockBrand.ProcessNewValue += new DevExpress.XtraEditors.Controls.ProcessNewValueEventHandler(this.repositoryItemLookUpEditStockBrand_ProcessNewValue);
            // 
            // bindingSourceBrand
            // 
            this.bindingSourceBrand.DataMember = "Brand";
            this.bindingSourceBrand.DataSource = this.enterpriseDataset;
            // 
            // colStockPackageType
            // 
            this.colStockPackageType.AppearanceCell.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F);
            this.colStockPackageType.AppearanceCell.Options.UseFont = true;
            this.colStockPackageType.AppearanceCell.Options.UseTextOptions = true;
            this.colStockPackageType.AppearanceCell.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.colStockPackageType.AppearanceHeader.Font = new System.Drawing.Font("Tahoma", 9.75F, System.Drawing.FontStyle.Bold);
            this.colStockPackageType.AppearanceHeader.Options.UseFont = true;
            this.colStockPackageType.AppearanceHeader.Options.UseTextOptions = true;
            this.colStockPackageType.AppearanceHeader.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.colStockPackageType.Caption = "Item Type";
            this.colStockPackageType.ColumnEdit = this.repositoryItemLookUpEditPackageType;
            this.colStockPackageType.FieldName = "StockPackageType";
            this.colStockPackageType.MinWidth = 37;
            this.colStockPackageType.Name = "colStockPackageType";
            this.colStockPackageType.OptionsColumn.AllowSort = DevExpress.Utils.DefaultBoolean.False;
            this.colStockPackageType.ToolTip = "Select from List of type NEW item type and press ENTER";
            this.colStockPackageType.Width = 142;
            // 
            // repositoryItemLookUpEditPackageType
            // 
            this.repositoryItemLookUpEditPackageType.Appearance.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.repositoryItemLookUpEditPackageType.Appearance.Options.UseFont = true;
            this.repositoryItemLookUpEditPackageType.AppearanceDropDown.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.repositoryItemLookUpEditPackageType.AppearanceDropDown.Options.UseFont = true;
            this.repositoryItemLookUpEditPackageType.AppearanceDropDownHeader.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.repositoryItemLookUpEditPackageType.AppearanceDropDownHeader.Options.UseFont = true;
            this.repositoryItemLookUpEditPackageType.AutoHeight = false;
            this.repositoryItemLookUpEditPackageType.BestFitMode = DevExpress.XtraEditors.Controls.BestFitMode.BestFitResizePopup;
            this.repositoryItemLookUpEditPackageType.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.repositoryItemLookUpEditPackageType.Columns.AddRange(new DevExpress.XtraEditors.Controls.LookUpColumnInfo[] {
            new DevExpress.XtraEditors.Controls.LookUpColumnInfo("StockPackageType", "Stock Package Type", 119, DevExpress.Utils.FormatType.None, "", true, DevExpress.Utils.HorzAlignment.Near, DevExpress.Data.ColumnSortOrder.None, DevExpress.Utils.DefaultBoolean.Default)});
            this.repositoryItemLookUpEditPackageType.DataSource = this.packageTypeBindingSource;
            this.repositoryItemLookUpEditPackageType.DisplayMember = "StockPackageType";
            this.repositoryItemLookUpEditPackageType.Name = "repositoryItemLookUpEditPackageType";
            this.repositoryItemLookUpEditPackageType.NullText = "-";
            this.repositoryItemLookUpEditPackageType.TextEditStyle = DevExpress.XtraEditors.Controls.TextEditStyles.Standard;
            this.repositoryItemLookUpEditPackageType.ValueMember = "StockPackageType";
            this.repositoryItemLookUpEditPackageType.ProcessNewValue += new DevExpress.XtraEditors.Controls.ProcessNewValueEventHandler(this.repositoryItemLookUpEditPackageType_ProcessNewValue);
            this.repositoryItemLookUpEditPackageType.EditValueChanged += new System.EventHandler(this.repositoryItemLookUpEditPackageType_EditValueChanged);
            // 
            // packageTypeBindingSource
            // 
            this.packageTypeBindingSource.DataMember = "PackageType";
            this.packageTypeBindingSource.DataSource = this.enterpriseDataset;
            // 
            // colPackageId
            // 
            this.colPackageId.AppearanceCell.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F);
            this.colPackageId.AppearanceCell.Options.UseFont = true;
            this.colPackageId.AppearanceCell.Options.UseTextOptions = true;
            this.colPackageId.AppearanceCell.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.colPackageId.AppearanceHeader.Font = new System.Drawing.Font("Tahoma", 9.75F, System.Drawing.FontStyle.Bold);
            this.colPackageId.AppearanceHeader.Options.UseFont = true;
            this.colPackageId.AppearanceHeader.Options.UseTextOptions = true;
            this.colPackageId.AppearanceHeader.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.colPackageId.Caption = "# UoM/ Item Type";
            this.colPackageId.ColumnEdit = this.repositoryItemLookUpEditPackage;
            this.colPackageId.DisplayFormat.FormatString = "{0:n0}";
            this.colPackageId.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Custom;
            this.colPackageId.FieldName = "PackageId";
            this.colPackageId.MinWidth = 37;
            this.colPackageId.Name = "colPackageId";
            this.colPackageId.OptionsColumn.AllowFocus = false;
            this.colPackageId.OptionsColumn.AllowSort = DevExpress.Utils.DefaultBoolean.False;
            this.colPackageId.ToolTip = "select fromn list or type the number of UoM and press ENTER in item type";
            this.colPackageId.Width = 116;
            // 
            // repositoryItemLookUpEditPackage
            // 
            this.repositoryItemLookUpEditPackage.Appearance.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.repositoryItemLookUpEditPackage.Appearance.Options.UseFont = true;
            this.repositoryItemLookUpEditPackage.AppearanceDropDown.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.repositoryItemLookUpEditPackage.AppearanceDropDown.Options.UseFont = true;
            this.repositoryItemLookUpEditPackage.AppearanceDropDownHeader.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.repositoryItemLookUpEditPackage.AppearanceDropDownHeader.Options.UseFont = true;
            this.repositoryItemLookUpEditPackage.AutoHeight = false;
            this.repositoryItemLookUpEditPackage.BestFitMode = DevExpress.XtraEditors.Controls.BestFitMode.BestFitResizePopup;
            this.repositoryItemLookUpEditPackage.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.repositoryItemLookUpEditPackage.Columns.AddRange(new DevExpress.XtraEditors.Controls.LookUpColumnInfo[] {
            new DevExpress.XtraEditors.Controls.LookUpColumnInfo("StockPackageType", "Item Type", 106, DevExpress.Utils.FormatType.None, "", true, DevExpress.Utils.HorzAlignment.Near, DevExpress.Data.ColumnSortOrder.None, DevExpress.Utils.DefaultBoolean.Default),
            new DevExpress.XtraEditors.Controls.LookUpColumnInfo("NumberOfContents", "# UoM", 109, DevExpress.Utils.FormatType.None, "", true, DevExpress.Utils.HorzAlignment.Near, DevExpress.Data.ColumnSortOrder.None, DevExpress.Utils.DefaultBoolean.Default),
            new DevExpress.XtraEditors.Controls.LookUpColumnInfo("StockId", "Stock Id", 49, DevExpress.Utils.FormatType.None, "", false, DevExpress.Utils.HorzAlignment.Near, DevExpress.Data.ColumnSortOrder.None, DevExpress.Utils.DefaultBoolean.Default)});
            this.repositoryItemLookUpEditPackage.DataSource = this.packageBindingSource;
            this.repositoryItemLookUpEditPackage.DisplayMember = "NumberOfContents";
            this.repositoryItemLookUpEditPackage.Name = "repositoryItemLookUpEditPackage";
            this.repositoryItemLookUpEditPackage.NullText = "-";
            this.repositoryItemLookUpEditPackage.TextEditStyle = DevExpress.XtraEditors.Controls.TextEditStyles.Standard;
            this.repositoryItemLookUpEditPackage.ValueMember = "PackageId";
            this.repositoryItemLookUpEditPackage.ProcessNewValue += new DevExpress.XtraEditors.Controls.ProcessNewValueEventHandler(this.repositoryItemLookUpEditPackage_ProcessNewValue);
            this.repositoryItemLookUpEditPackage.EditValueChanged += new System.EventHandler(this.repositoryItemLookUpEditPackage_EditValueChanged);
            // 
            // packageBindingSource
            // 
            this.packageBindingSource.DataMember = "Package";
            this.packageBindingSource.DataSource = this.enterpriseDataset;
            // 
            // colStockId
            // 
            this.colStockId.AppearanceCell.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F);
            this.colStockId.AppearanceCell.Options.UseFont = true;
            this.colStockId.AppearanceHeader.Font = new System.Drawing.Font("Tahoma", 9.75F, System.Drawing.FontStyle.Bold);
            this.colStockId.AppearanceHeader.Options.UseFont = true;
            this.colStockId.Caption = "Stock Id";
            this.colStockId.FieldName = "StockId";
            this.colStockId.MinWidth = 37;
            this.colStockId.Name = "colStockId";
            this.colStockId.Width = 115;
            // 
            // colPackedQty
            // 
            this.colPackedQty.AppearanceCell.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F);
            this.colPackedQty.AppearanceCell.Options.UseFont = true;
            this.colPackedQty.AppearanceCell.Options.UseTextOptions = true;
            this.colPackedQty.AppearanceCell.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.colPackedQty.AppearanceHeader.Options.UseTextOptions = true;
            this.colPackedQty.AppearanceHeader.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.colPackedQty.Caption = "# Items";
            this.colPackedQty.ColumnEdit = this.repositoryItemSpinEditPackedQty;
            this.colPackedQty.DisplayFormat.FormatString = "{0:n0}";
            this.colPackedQty.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Custom;
            this.colPackedQty.FieldName = "PackedQty";
            this.colPackedQty.MinWidth = 37;
            this.colPackedQty.Name = "colPackedQty";
            this.colPackedQty.Summary.AddRange(new DevExpress.XtraGrid.GridSummaryItem[] {
            new DevExpress.XtraGrid.GridColumnSummaryItem(DevExpress.Data.SummaryItemType.Sum, "PackedQty", "{0:n2}")});
            this.colPackedQty.ToolTip = "Enter Qty per Item type indicated";
            this.colPackedQty.Width = 98;
            // 
            // repositoryItemSpinEditPackedQty
            // 
            this.repositoryItemSpinEditPackedQty.AutoHeight = false;
            this.repositoryItemSpinEditPackedQty.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton()});
            this.repositoryItemSpinEditPackedQty.Name = "repositoryItemSpinEditPackedQty";
            this.repositoryItemSpinEditPackedQty.NullText = "-";
            this.repositoryItemSpinEditPackedQty.EditValueChanged += new System.EventHandler(this.repositoryItemSpinEditPackedQty_EditValueChanged_1);
            // 
            // colQuantity
            // 
            this.colQuantity.AppearanceCell.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F);
            this.colQuantity.AppearanceCell.Options.UseFont = true;
            this.colQuantity.AppearanceCell.Options.UseTextOptions = true;
            this.colQuantity.AppearanceCell.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.colQuantity.AppearanceHeader.Font = new System.Drawing.Font("Tahoma", 9.75F, System.Drawing.FontStyle.Bold);
            this.colQuantity.AppearanceHeader.Options.UseFont = true;
            this.colQuantity.AppearanceHeader.Options.UseTextOptions = true;
            this.colQuantity.AppearanceHeader.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.colQuantity.Caption = "# UoM";
            this.colQuantity.ColumnEdit = this.repositoryItemCalcEditQty;
            this.colQuantity.DisplayFormat.FormatString = "{0:n0}";
            this.colQuantity.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Custom;
            this.colQuantity.FieldName = "Quantity";
            this.colQuantity.MinWidth = 37;
            this.colQuantity.Name = "colQuantity";
            this.colQuantity.OptionsColumn.AllowSort = DevExpress.Utils.DefaultBoolean.False;
            this.colQuantity.Summary.AddRange(new DevExpress.XtraGrid.GridSummaryItem[] {
            new DevExpress.XtraGrid.GridColumnSummaryItem(DevExpress.Data.SummaryItemType.Sum, "Quantity", "{0:n2}")});
            this.colQuantity.ToolTip = "Enter Quantity per UoM";
            this.colQuantity.Visible = true;
            this.colQuantity.VisibleIndex = 4;
            this.colQuantity.Width = 86;
            // 
            // colPackedUnitCost
            // 
            this.colPackedUnitCost.AppearanceCell.Options.UseTextOptions = true;
            this.colPackedUnitCost.AppearanceCell.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far;
            this.colPackedUnitCost.AppearanceHeader.Options.UseTextOptions = true;
            this.colPackedUnitCost.AppearanceHeader.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far;
            this.colPackedUnitCost.Caption = "Item UCost";
            this.colPackedUnitCost.ColumnEdit = this.repositoryItemCalcEditPackedUCost;
            this.colPackedUnitCost.DisplayFormat.FormatString = "{0:n2}";
            this.colPackedUnitCost.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Custom;
            this.colPackedUnitCost.FieldName = "PackedUnitCost";
            this.colPackedUnitCost.MinWidth = 37;
            this.colPackedUnitCost.Name = "colPackedUnitCost";
            this.colPackedUnitCost.Summary.AddRange(new DevExpress.XtraGrid.GridSummaryItem[] {
            new DevExpress.XtraGrid.GridColumnSummaryItem(DevExpress.Data.SummaryItemType.Average)});
            this.colPackedUnitCost.ToolTip = "Enter Unit Cost Per Item Type";
            this.colPackedUnitCost.Width = 127;
            // 
            // repositoryItemCalcEditPackedUCost
            // 
            this.repositoryItemCalcEditPackedUCost.AutoHeight = false;
            this.repositoryItemCalcEditPackedUCost.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.repositoryItemCalcEditPackedUCost.Name = "repositoryItemCalcEditPackedUCost";
            this.repositoryItemCalcEditPackedUCost.NullText = "-";
            this.repositoryItemCalcEditPackedUCost.EditValueChanged += new System.EventHandler(this.repositoryItemCalcEditPackedUCost_EditValueChanged);
            // 
            // colPackedTotalCost
            // 
            this.colPackedTotalCost.AppearanceCell.Options.UseTextOptions = true;
            this.colPackedTotalCost.AppearanceCell.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far;
            this.colPackedTotalCost.AppearanceHeader.Options.UseTextOptions = true;
            this.colPackedTotalCost.AppearanceHeader.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far;
            this.colPackedTotalCost.Caption = "Item Total Cost";
            this.colPackedTotalCost.DisplayFormat.FormatString = "{0:n2}";
            this.colPackedTotalCost.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Custom;
            this.colPackedTotalCost.FieldName = "PackedTotalCost";
            this.colPackedTotalCost.MinWidth = 37;
            this.colPackedTotalCost.Name = "colPackedTotalCost";
            this.colPackedTotalCost.OptionsColumn.AllowEdit = false;
            this.colPackedTotalCost.OptionsColumn.ReadOnly = true;
            this.colPackedTotalCost.Summary.AddRange(new DevExpress.XtraGrid.GridSummaryItem[] {
            new DevExpress.XtraGrid.GridColumnSummaryItem(DevExpress.Data.SummaryItemType.Sum, "PackedTotalCost", "{0:n2}")});
            this.colPackedTotalCost.Width = 99;
            // 
            // colUnitCost
            // 
            this.colUnitCost.AppearanceCell.Options.UseTextOptions = true;
            this.colUnitCost.AppearanceCell.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far;
            this.colUnitCost.AppearanceHeader.Font = new System.Drawing.Font("Tahoma", 9.75F, System.Drawing.FontStyle.Bold);
            this.colUnitCost.AppearanceHeader.Options.UseFont = true;
            this.colUnitCost.AppearanceHeader.Options.UseTextOptions = true;
            this.colUnitCost.AppearanceHeader.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far;
            this.colUnitCost.Caption = "UoM Cost";
            this.colUnitCost.ColumnEdit = this.repositoryItemCalcEditUnitCost;
            this.colUnitCost.DisplayFormat.FormatString = "{0:n2}";
            this.colUnitCost.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Custom;
            this.colUnitCost.FieldName = "UnitCost";
            this.colUnitCost.MinWidth = 37;
            this.colUnitCost.Name = "colUnitCost";
            this.colUnitCost.OptionsColumn.AllowSort = DevExpress.Utils.DefaultBoolean.False;
            this.colUnitCost.Summary.AddRange(new DevExpress.XtraGrid.GridSummaryItem[] {
            new DevExpress.XtraGrid.GridColumnSummaryItem(DevExpress.Data.SummaryItemType.Average)});
            this.colUnitCost.ToolTip = "Enter Unit Cost per UoM";
            this.colUnitCost.Visible = true;
            this.colUnitCost.VisibleIndex = 7;
            this.colUnitCost.Width = 149;
            // 
            // repositoryItemCalcEditUnitCost
            // 
            this.repositoryItemCalcEditUnitCost.AutoHeight = false;
            this.repositoryItemCalcEditUnitCost.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.repositoryItemCalcEditUnitCost.Name = "repositoryItemCalcEditUnitCost";
            this.repositoryItemCalcEditUnitCost.NullText = "-";
            this.repositoryItemCalcEditUnitCost.ValueChanged += new System.EventHandler(this.repositoryItemCalcEditUnitCost_ValueChanged);
            this.repositoryItemCalcEditUnitCost.EditValueChanged += new System.EventHandler(this.repositoryItemCalcEditUnitCost_EditValueChanged);
            // 
            // colTotalCost
            // 
            this.colTotalCost.AppearanceCell.Options.UseTextOptions = true;
            this.colTotalCost.AppearanceCell.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far;
            this.colTotalCost.AppearanceHeader.Font = new System.Drawing.Font("Tahoma", 9.75F, System.Drawing.FontStyle.Bold);
            this.colTotalCost.AppearanceHeader.Options.UseFont = true;
            this.colTotalCost.AppearanceHeader.Options.UseTextOptions = true;
            this.colTotalCost.AppearanceHeader.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far;
            this.colTotalCost.Caption = "UoM Total Cost";
            this.colTotalCost.DisplayFormat.FormatString = "{0:n2}";
            this.colTotalCost.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Custom;
            this.colTotalCost.FieldName = "TotalCost";
            this.colTotalCost.MinWidth = 37;
            this.colTotalCost.Name = "colTotalCost";
            this.colTotalCost.OptionsColumn.AllowEdit = false;
            this.colTotalCost.OptionsColumn.AllowSort = DevExpress.Utils.DefaultBoolean.False;
            this.colTotalCost.OptionsColumn.ReadOnly = true;
            this.colTotalCost.Summary.AddRange(new DevExpress.XtraGrid.GridSummaryItem[] {
            new DevExpress.XtraGrid.GridColumnSummaryItem(DevExpress.Data.SummaryItemType.Sum, "TotalCost", "{0:n2}")});
            this.colTotalCost.Visible = true;
            this.colTotalCost.VisibleIndex = 9;
            this.colTotalCost.Width = 263;
            // 
            // colQtyPerItem
            // 
            this.colQtyPerItem.AppearanceCell.Options.UseTextOptions = true;
            this.colQtyPerItem.AppearanceCell.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.colQtyPerItem.AppearanceHeader.Options.UseTextOptions = true;
            this.colQtyPerItem.AppearanceHeader.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.colQtyPerItem.Caption = "Qty UoM/ Item";
            this.colQtyPerItem.DisplayFormat.FormatString = "{0:n0}";
            this.colQtyPerItem.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Custom;
            this.colQtyPerItem.FieldName = "QtyPerItem";
            this.colQtyPerItem.MinWidth = 37;
            this.colQtyPerItem.Name = "colQtyPerItem";
            this.colQtyPerItem.Width = 116;
            // 
            // colTotalCostTaxIncluded
            // 
            this.colTotalCostTaxIncluded.AppearanceCell.Options.UseTextOptions = true;
            this.colTotalCostTaxIncluded.AppearanceCell.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far;
            this.colTotalCostTaxIncluded.AppearanceHeader.Options.UseTextOptions = true;
            this.colTotalCostTaxIncluded.AppearanceHeader.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far;
            this.colTotalCostTaxIncluded.DisplayFormat.FormatString = "{0:n2}";
            this.colTotalCostTaxIncluded.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Custom;
            this.colTotalCostTaxIncluded.FieldName = "TotalCostTaxIncluded";
            this.colTotalCostTaxIncluded.MinWidth = 31;
            this.colTotalCostTaxIncluded.Name = "colTotalCostTaxIncluded";
            this.colTotalCostTaxIncluded.OptionsColumn.AllowEdit = false;
            this.colTotalCostTaxIncluded.OptionsColumn.ReadOnly = true;
            this.colTotalCostTaxIncluded.Summary.AddRange(new DevExpress.XtraGrid.GridSummaryItem[] {
            new DevExpress.XtraGrid.GridColumnSummaryItem(DevExpress.Data.SummaryItemType.Sum, "TotalCostTaxIncluded", "{0:n2}")});
            this.colTotalCostTaxIncluded.Visible = true;
            this.colTotalCostTaxIncluded.VisibleIndex = 11;
            this.colTotalCostTaxIncluded.Width = 152;
            // 
            // colTotalCostTaxExcluded
            // 
            this.colTotalCostTaxExcluded.AppearanceCell.Options.UseTextOptions = true;
            this.colTotalCostTaxExcluded.AppearanceCell.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far;
            this.colTotalCostTaxExcluded.AppearanceHeader.Options.UseTextOptions = true;
            this.colTotalCostTaxExcluded.AppearanceHeader.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far;
            this.colTotalCostTaxExcluded.DisplayFormat.FormatString = "{0:n2}";
            this.colTotalCostTaxExcluded.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Custom;
            this.colTotalCostTaxExcluded.FieldName = "TotalCostTaxExcluded";
            this.colTotalCostTaxExcluded.MinWidth = 31;
            this.colTotalCostTaxExcluded.Name = "colTotalCostTaxExcluded";
            this.colTotalCostTaxExcluded.OptionsColumn.AllowEdit = false;
            this.colTotalCostTaxExcluded.OptionsColumn.ReadOnly = true;
            this.colTotalCostTaxExcluded.Summary.AddRange(new DevExpress.XtraGrid.GridSummaryItem[] {
            new DevExpress.XtraGrid.GridColumnSummaryItem(DevExpress.Data.SummaryItemType.Sum, "TotalCostTaxExcluded", "{0:n2}")});
            this.colTotalCostTaxExcluded.Width = 115;
            // 
            // colUnitCostIsTaxIncluded
            // 
            this.colUnitCostIsTaxIncluded.AppearanceCell.Options.UseTextOptions = true;
            this.colUnitCostIsTaxIncluded.AppearanceCell.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far;
            this.colUnitCostIsTaxIncluded.AppearanceHeader.Options.UseTextOptions = true;
            this.colUnitCostIsTaxIncluded.AppearanceHeader.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.colUnitCostIsTaxIncluded.Caption = "UnitCost w/ VAT";
            this.colUnitCostIsTaxIncluded.FieldName = "UnitCostIsTaxIncluded";
            this.colUnitCostIsTaxIncluded.MinWidth = 31;
            this.colUnitCostIsTaxIncluded.Name = "colUnitCostIsTaxIncluded";
            this.colUnitCostIsTaxIncluded.Visible = true;
            this.colUnitCostIsTaxIncluded.VisibleIndex = 6;
            this.colUnitCostIsTaxIncluded.Width = 104;
            // 
            // colUnitCostTax
            // 
            this.colUnitCostTax.AppearanceCell.Options.UseTextOptions = true;
            this.colUnitCostTax.AppearanceCell.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far;
            this.colUnitCostTax.AppearanceHeader.Options.UseTextOptions = true;
            this.colUnitCostTax.AppearanceHeader.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far;
            this.colUnitCostTax.Caption = "UnitCost VAT";
            this.colUnitCostTax.DisplayFormat.FormatString = "{0:n2}";
            this.colUnitCostTax.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Custom;
            this.colUnitCostTax.FieldName = "UnitCostTax";
            this.colUnitCostTax.MinWidth = 31;
            this.colUnitCostTax.Name = "colUnitCostTax";
            this.colUnitCostTax.Summary.AddRange(new DevExpress.XtraGrid.GridSummaryItem[] {
            new DevExpress.XtraGrid.GridColumnSummaryItem(DevExpress.Data.SummaryItemType.Sum, "UnitCostTax", "{0:n2}")});
            this.colUnitCostTax.Visible = true;
            this.colUnitCostTax.VisibleIndex = 8;
            this.colUnitCostTax.Width = 108;
            // 
            // colUnitCostTaxExcluded
            // 
            this.colUnitCostTaxExcluded.AppearanceCell.Options.UseTextOptions = true;
            this.colUnitCostTaxExcluded.AppearanceCell.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far;
            this.colUnitCostTaxExcluded.AppearanceHeader.Options.UseTextOptions = true;
            this.colUnitCostTaxExcluded.AppearanceHeader.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far;
            this.colUnitCostTaxExcluded.DisplayFormat.FormatString = "{0:n2}";
            this.colUnitCostTaxExcluded.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Custom;
            this.colUnitCostTaxExcluded.FieldName = "UnitCostTaxExcluded";
            this.colUnitCostTaxExcluded.MinWidth = 31;
            this.colUnitCostTaxExcluded.Name = "colUnitCostTaxExcluded";
            this.colUnitCostTaxExcluded.OptionsColumn.AllowEdit = false;
            this.colUnitCostTaxExcluded.OptionsColumn.ReadOnly = true;
            this.colUnitCostTaxExcluded.Width = 115;
            // 
            // colUnitCostTaxIncluded
            // 
            this.colUnitCostTaxIncluded.AppearanceCell.Options.UseTextOptions = true;
            this.colUnitCostTaxIncluded.AppearanceCell.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far;
            this.colUnitCostTaxIncluded.AppearanceHeader.Options.UseTextOptions = true;
            this.colUnitCostTaxIncluded.AppearanceHeader.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far;
            this.colUnitCostTaxIncluded.DisplayFormat.FormatString = "{0:n2}";
            this.colUnitCostTaxIncluded.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Custom;
            this.colUnitCostTaxIncluded.FieldName = "UnitCostTaxIncluded";
            this.colUnitCostTaxIncluded.MinWidth = 31;
            this.colUnitCostTaxIncluded.Name = "colUnitCostTaxIncluded";
            this.colUnitCostTaxIncluded.OptionsColumn.AllowEdit = false;
            this.colUnitCostTaxIncluded.OptionsColumn.ReadOnly = true;
            this.colUnitCostTaxIncluded.Width = 115;
            // 
            // colIsTaxIncluded
            // 
            this.colIsTaxIncluded.AppearanceCell.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F);
            this.colIsTaxIncluded.AppearanceCell.Options.UseFont = true;
            this.colIsTaxIncluded.AppearanceCell.Options.UseTextOptions = true;
            this.colIsTaxIncluded.AppearanceCell.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.colIsTaxIncluded.AppearanceHeader.Options.UseTextOptions = true;
            this.colIsTaxIncluded.AppearanceHeader.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.colIsTaxIncluded.Caption = "VAT";
            this.colIsTaxIncluded.FieldName = "IsTaxIncluded";
            this.colIsTaxIncluded.MinWidth = 31;
            this.colIsTaxIncluded.Name = "colIsTaxIncluded";
            this.colIsTaxIncluded.Visible = true;
            this.colIsTaxIncluded.VisibleIndex = 5;
            this.colIsTaxIncluded.Width = 95;
            // 
            // colVAT_InputAmount
            // 
            this.colVAT_InputAmount.Caption = "Total VAT Amount";
            this.colVAT_InputAmount.DisplayFormat.FormatString = "(0:n2}";
            this.colVAT_InputAmount.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Custom;
            this.colVAT_InputAmount.FieldName = "VAT_InputAmount";
            this.colVAT_InputAmount.MinWidth = 31;
            this.colVAT_InputAmount.Name = "colVAT_InputAmount";
            this.colVAT_InputAmount.OptionsColumn.AllowEdit = false;
            this.colVAT_InputAmount.OptionsColumn.ReadOnly = true;
            this.colVAT_InputAmount.Summary.AddRange(new DevExpress.XtraGrid.GridSummaryItem[] {
            new DevExpress.XtraGrid.GridColumnSummaryItem(DevExpress.Data.SummaryItemType.Sum, "VAT_InputAmount", "{0:n2}")});
            this.colVAT_InputAmount.Visible = true;
            this.colVAT_InputAmount.VisibleIndex = 10;
            this.colVAT_InputAmount.Width = 121;
            // 
            // repositoryItemLookUpEdit1
            // 
            this.repositoryItemLookUpEdit1.AutoHeight = false;
            this.repositoryItemLookUpEdit1.BestFitMode = DevExpress.XtraEditors.Controls.BestFitMode.BestFit;
            this.repositoryItemLookUpEdit1.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.repositoryItemLookUpEdit1.Columns.AddRange(new DevExpress.XtraEditors.Controls.LookUpColumnInfo[] {
            new DevExpress.XtraEditors.Controls.LookUpColumnInfo("Description", "Description", 63, DevExpress.Utils.FormatType.None, "", true, DevExpress.Utils.HorzAlignment.Near, DevExpress.Data.ColumnSortOrder.None, DevExpress.Utils.DefaultBoolean.Default),
            new DevExpress.XtraEditors.Controls.LookUpColumnInfo("UnitOfMeasure", "Unit Of Measure", 88, DevExpress.Utils.FormatType.None, "", true, DevExpress.Utils.HorzAlignment.Near, DevExpress.Data.ColumnSortOrder.None, DevExpress.Utils.DefaultBoolean.Default)});
            this.repositoryItemLookUpEdit1.DataSource = this.stockInventoryLookUpBindingSource;
            this.repositoryItemLookUpEdit1.DisplayMember = "Description";
            this.repositoryItemLookUpEdit1.Name = "repositoryItemLookUpEdit1";
            this.repositoryItemLookUpEdit1.NullText = "";
            this.repositoryItemLookUpEdit1.ValueMember = "StockId";
            this.repositoryItemLookUpEdit1.ProcessNewValue += new DevExpress.XtraEditors.Controls.ProcessNewValueEventHandler(this.repositoryItemLookUpEdit1_ProcessNewValue);
            // 
            // stockInventoryLookUpBindingSource
            // 
            this.stockInventoryLookUpBindingSource.DataMember = "StockInventoryLookUp";
            this.stockInventoryLookUpBindingSource.DataSource = this.enterpriseDataset;
            // 
            // repositoryItemCheckEdit1
            // 
            this.repositoryItemCheckEdit1.AutoHeight = false;
            this.repositoryItemCheckEdit1.Name = "repositoryItemCheckEdit1";
            // 
            // repositoryItemLookUpEditPRStockDetails
            // 
            this.repositoryItemLookUpEditPRStockDetails.Appearance.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.repositoryItemLookUpEditPRStockDetails.Appearance.Options.UseFont = true;
            this.repositoryItemLookUpEditPRStockDetails.AppearanceReadOnly.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.repositoryItemLookUpEditPRStockDetails.AppearanceReadOnly.Options.UseFont = true;
            this.repositoryItemLookUpEditPRStockDetails.AutoHeight = false;
            this.repositoryItemLookUpEditPRStockDetails.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.repositoryItemLookUpEditPRStockDetails.Columns.AddRange(new DevExpress.XtraEditors.Controls.LookUpColumnInfo[] {
            new DevExpress.XtraEditors.Controls.LookUpColumnInfo("Description", "Description", 102, DevExpress.Utils.FormatType.None, "", true, DevExpress.Utils.HorzAlignment.Near, DevExpress.Data.ColumnSortOrder.None, DevExpress.Utils.DefaultBoolean.Default),
            new DevExpress.XtraEditors.Controls.LookUpColumnInfo("StockId", "Stock Id", 68, DevExpress.Utils.FormatType.Numeric, "", true, DevExpress.Utils.HorzAlignment.Far, DevExpress.Data.ColumnSortOrder.None, DevExpress.Utils.DefaultBoolean.Default),
            new DevExpress.XtraEditors.Controls.LookUpColumnInfo("Quantity", "Quantity", 70, DevExpress.Utils.FormatType.Numeric, "", false, DevExpress.Utils.HorzAlignment.Far, DevExpress.Data.ColumnSortOrder.None, DevExpress.Utils.DefaultBoolean.Default),
            new DevExpress.XtraEditors.Controls.LookUpColumnInfo("UnitOfMeasure", "Unit Of Measure", 124, DevExpress.Utils.FormatType.None, "", true, DevExpress.Utils.HorzAlignment.Near, DevExpress.Data.ColumnSortOrder.None, DevExpress.Utils.DefaultBoolean.Default),
            new DevExpress.XtraEditors.Controls.LookUpColumnInfo("PurchaseRequestDetailId", "Purchase Request Detail Id", 199, DevExpress.Utils.FormatType.Numeric, "", false, DevExpress.Utils.HorzAlignment.Far, DevExpress.Data.ColumnSortOrder.None, DevExpress.Utils.DefaultBoolean.Default),
            new DevExpress.XtraEditors.Controls.LookUpColumnInfo("PurchaseRequestId", "Purchase Request Id", 154, DevExpress.Utils.FormatType.Numeric, "", false, DevExpress.Utils.HorzAlignment.Far, DevExpress.Data.ColumnSortOrder.None, DevExpress.Utils.DefaultBoolean.Default)});
            this.repositoryItemLookUpEditPRStockDetails.DataSource = this.stockQuotationViewBindingSource;
            this.repositoryItemLookUpEditPRStockDetails.Name = "repositoryItemLookUpEditPRStockDetails";
            this.repositoryItemLookUpEditPRStockDetails.ReadOnly = true;
            // 
            // stockQuotationViewBindingSource
            // 
            this.stockQuotationViewBindingSource.DataMember = "StockQuotationView";
            this.stockQuotationViewBindingSource.DataSource = this.enterpriseDataset;
            // 
            // repositoryItemComboBox1
            // 
            this.repositoryItemComboBox1.AutoHeight = false;
            this.repositoryItemComboBox1.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.repositoryItemComboBox1.Name = "repositoryItemComboBox1";
            // 
            // repositoryItemCheckEditSelect
            // 
            this.repositoryItemCheckEditSelect.Appearance.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.repositoryItemCheckEditSelect.Appearance.Options.UseFont = true;
            this.repositoryItemCheckEditSelect.AutoHeight = false;
            this.repositoryItemCheckEditSelect.Name = "repositoryItemCheckEditSelect";
            // 
            // stockClassBrandBindingSource
            // 
            this.stockClassBrandBindingSource.DataMember = "StockClassBrand";
            this.stockClassBrandBindingSource.DataSource = this.enterpriseDataset;
            // 
            // stockClassBrandViewBindingSource
            // 
            this.stockClassBrandViewBindingSource.DataMember = "Brand";
            this.stockClassBrandViewBindingSource.DataSource = this.enterpriseDataset;
            // 
            // pRStockDetailsViewBindingSource
            // 
            this.pRStockDetailsViewBindingSource.DataMember = "PRStockDetailsView";
            this.pRStockDetailsViewBindingSource.DataSource = this.enterpriseDataset;
            // 
            // stockInventoryView1BindingSource
            // 
            this.stockInventoryView1BindingSource.DataMember = "StockInventoryView1";
            this.stockInventoryView1BindingSource.DataSource = this.enterpriseDataset;
            // 
            // stockInventoryView1TableAdapter
            // 
            this.stockInventoryView1TableAdapter.ClearBeforeFill = true;
            // 
            // stockInventoryLookUpTableAdapter
            // 
            this.stockInventoryLookUpTableAdapter.ClearBeforeFill = true;
            // 
            // packageTypeTableAdapter
            // 
            this.packageTypeTableAdapter.ClearBeforeFill = true;
            // 
            // packageTableAdapter
            // 
            this.packageTableAdapter.ClearBeforeFill = true;
            // 
            // pRStockDetailsViewTableAdapter
            // 
            this.pRStockDetailsViewTableAdapter.ClearBeforeFill = true;
            // 
            // stockQuotationBindingSource
            // 
            this.stockQuotationBindingSource.DataMember = "StockQuotation";
            this.stockQuotationBindingSource.DataSource = this.enterpriseDataset;
            // 
            // stockQuotationTableAdapter
            // 
            this.stockQuotationTableAdapter.ClearBeforeFill = true;
            // 
            // stockQuotationViewTableAdapter
            // 
            this.stockQuotationViewTableAdapter.ClearBeforeFill = true;
            // 
            // stockClassBrandTableAdapter
            // 
            this.stockClassBrandTableAdapter.ClearBeforeFill = true;
            // 
            // stockClassBrandViewTableAdapter
            // 
            this.stockClassBrandViewTableAdapter.ClearBeforeFill = true;
            // 
            // stockGenericDescriptionViewTableAdapter
            // 
            this.stockGenericDescriptionViewTableAdapter.ClearBeforeFill = true;
            // 
            // pRStockDetailsByGenericDescriptionViewTableAdapter
            // 
            this.pRStockDetailsByGenericDescriptionViewTableAdapter.ClearBeforeFill = true;
            // 
            // pRStockGenericDescriptionBindingSource
            // 
            this.pRStockGenericDescriptionBindingSource.DataMember = "PRStockDetailsByGenericDescriptionView";
            this.pRStockGenericDescriptionBindingSource.DataSource = this.enterpriseDataset;
            // 
            // brandTableAdapter
            // 
            this.brandTableAdapter.ClearBeforeFill = true;
            // 
            // measurementUnitTableAdapter
            // 
            this.measurementUnitTableAdapter.ClearBeforeFill = true;
            // 
            // packageTypeBindingSource1
            // 
            this.packageTypeBindingSource1.DataMember = "PackageType";
            this.packageTypeBindingSource1.DataSource = this.enterpriseDataset;
            // 
            // xctlStockQuotationDetail
            // 
            this.Appearance.Font = new System.Drawing.Font("Tahoma", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Appearance.Options.UseFont = true;
            this.AutoScaleDimensions = new System.Drawing.SizeF(11F, 24F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.gridControl1);
            this.Margin = new System.Windows.Forms.Padding(5, 6, 5, 6);
            this.Name = "xctlStockQuotationDetail";
            this.Size = new System.Drawing.Size(2418, 618);
            this.Load += new System.EventHandler(this.xctlStockTransactionDetail_Load);
            ((System.ComponentModel.ISupportInitialize)(this.repositoryItemLookUpEditUoM)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.measurementUnitBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.enterpriseDataset)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.repositoryItemCalcEditQty)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridControl1)).EndInit();
            this.contextMenuStrip1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.stockTransactionDetailBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridView1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.repositoryItemCheckEditPQItemSelected)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.repositoryItemMemoEdit1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.repositoryItemLookUpEditStockBrand)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.bindingSourceBrand)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.repositoryItemLookUpEditPackageType)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.packageTypeBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.repositoryItemLookUpEditPackage)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.packageBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.repositoryItemSpinEditPackedQty)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.repositoryItemCalcEditPackedUCost)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.repositoryItemCalcEditUnitCost)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.repositoryItemLookUpEdit1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.stockInventoryLookUpBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.repositoryItemCheckEdit1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.repositoryItemLookUpEditPRStockDetails)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.stockQuotationViewBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.repositoryItemComboBox1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.repositoryItemCheckEditSelect)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.stockClassBrandBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.stockClassBrandViewBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pRStockDetailsViewBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.stockInventoryView1BindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.stockQuotationBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pRStockGenericDescriptionBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.packageTypeBindingSource1)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private DevExpress.XtraEditors.Repository.RepositoryItemCalcEdit repositoryItemCalcEditQty;
        private DevExpress.XtraGrid.GridControl gridControl1;
        private DevExpress.XtraGrid.Views.Grid.GridView gridView1;
        private DevExpress.XtraGrid.Columns.GridColumn colStockId;
        private DevExpress.XtraEditors.Repository.RepositoryItemLookUpEdit repositoryItemLookUpEdit1;
        private DevExpress.XtraGrid.Columns.GridColumn colUnitOfMeasure;
        private DevExpress.XtraGrid.Columns.GridColumn colQuantity;
        private DevExpress.XtraGrid.Columns.GridColumn colUnitCost;
        private DevExpress.XtraEditors.Repository.RepositoryItemCalcEdit repositoryItemCalcEditUnitCost;
        private EnterpriseDataset enterpriseDataset;
        private DevExpress.XtraGrid.Columns.GridColumn colStockPackageType;
        private DevExpress.XtraGrid.Columns.GridColumn colPackageId;
        private DevExpress.XtraEditors.Repository.RepositoryItemLookUpEdit repositoryItemLookUpEditPackageType;
        private DevExpress.XtraEditors.Repository.RepositoryItemLookUpEdit repositoryItemLookUpEditPackage;
        private DevExpress.XtraGrid.Columns.GridColumn colOrderNumber;
        private DevExpress.XtraEditors.Repository.RepositoryItemCheckEdit repositoryItemCheckEdit1;
        private System.Windows.Forms.BindingSource stockInventoryView1BindingSource;
        private Enterprise.Controls.EnterpriseDatasetTableAdapters.StockInventoryView1TableAdapter stockInventoryView1TableAdapter;
        private System.Windows.Forms.BindingSource stockInventoryLookUpBindingSource;
        private System.Windows.Forms.BindingSource packageTypeBindingSource;
        private System.Windows.Forms.BindingSource packageBindingSource;
        private Enterprise.Controls.EnterpriseDatasetTableAdapters.StockInventoryLookUpTableAdapter stockInventoryLookUpTableAdapter;
        private Enterprise.Controls.EnterpriseDatasetTableAdapters.PackageTypeTableAdapter packageTypeTableAdapter;
        private Enterprise.Controls.EnterpriseDatasetTableAdapters.PackageTableAdapter packageTableAdapter;
        private System.Windows.Forms.BindingSource stockTransactionDetailBindingSource;
        private DevExpress.XtraEditors.Repository.RepositoryItemLookUpEdit repositoryItemLookUpEditPRStockDetails;
        private System.Windows.Forms.BindingSource pRStockDetailsViewBindingSource;
        private EnterpriseDatasetTableAdapters.PRStockDetailsViewTableAdapter pRStockDetailsViewTableAdapter;
        private DevExpress.XtraGrid.Columns.GridColumn colDescription;
        private DevExpress.XtraGrid.Columns.GridColumn colTotalCost;
        private System.Windows.Forms.BindingSource stockQuotationBindingSource;
        private EnterpriseDatasetTableAdapters.StockQuotationTableAdapter stockQuotationTableAdapter;
        private System.Windows.Forms.BindingSource stockQuotationViewBindingSource;
        private EnterpriseDatasetTableAdapters.StockQuotationViewTableAdapter stockQuotationViewTableAdapter;
        private DevExpress.XtraGrid.Columns.GridColumn colPackedUnitCost;
        private DevExpress.XtraGrid.Columns.GridColumn colPackedTotalCost;
        private DevExpress.XtraGrid.Columns.GridColumn colPackedQty;
        private DevExpress.XtraEditors.Repository.RepositoryItemSpinEdit repositoryItemSpinEditPackedQty;
        private DevExpress.XtraEditors.Repository.RepositoryItemCalcEdit repositoryItemCalcEditPackedUCost;
        private DevExpress.XtraGrid.Columns.GridColumn colBrandId;
        private DevExpress.XtraEditors.Repository.RepositoryItemLookUpEdit repositoryItemLookUpEditStockBrand;
        private System.Windows.Forms.BindingSource stockClassBrandBindingSource;
        private EnterpriseDatasetTableAdapters.StockClassBrandTableAdapter stockClassBrandTableAdapter;
        private System.Windows.Forms.BindingSource stockClassBrandViewBindingSource;
        private EnterpriseDatasetTableAdapters.StockClassBrandViewTableAdapter stockClassBrandViewTableAdapter;
        private DevExpress.XtraEditors.Repository.RepositoryItemComboBox repositoryItemComboBox1;
        private EnterpriseDatasetTableAdapters.StockGenericDescriptionViewTableAdapter stockGenericDescriptionViewTableAdapter;
        private EnterpriseDatasetTableAdapters.PRStockDetailsByGenericDescriptionViewTableAdapter pRStockDetailsByGenericDescriptionViewTableAdapter;
        private System.Windows.Forms.BindingSource pRStockGenericDescriptionBindingSource;
        private EnterpriseDatasetTableAdapters.BrandTableAdapter brandTableAdapter;
        private System.Windows.Forms.BindingSource bindingSourceBrand;
        private DevExpress.XtraEditors.Repository.RepositoryItemCheckEdit repositoryItemCheckEditSelect;
        private DevExpress.XtraGrid.Columns.GridColumn colIsSelected;
        private DevExpress.XtraEditors.Repository.RepositoryItemCheckEdit repositoryItemCheckEditPQItemSelected;
        private DevExpress.XtraEditors.Repository.RepositoryItemLookUpEdit repositoryItemLookUpEditUoM;
        private System.Windows.Forms.BindingSource measurementUnitBindingSource;
        private EnterpriseDatasetTableAdapters.MeasurementUnitTableAdapter measurementUnitTableAdapter;
        private System.Windows.Forms.BindingSource packageTypeBindingSource1;
        private System.Windows.Forms.ContextMenuStrip contextMenuStrip1;
        private System.Windows.Forms.ToolStripMenuItem toolStripDeleteItem;
        private System.Windows.Forms.ToolStripMenuItem clearItemsToolStripMenuItem;
        private DevExpress.XtraGrid.Columns.GridColumn colQtyPerItem;
        private DevExpress.XtraEditors.Repository.RepositoryItemMemoEdit repositoryItemMemoEdit1;
        private DevExpress.XtraGrid.Columns.GridColumn colTotalCostTaxIncluded;
        private DevExpress.XtraGrid.Columns.GridColumn colTotalCostTaxExcluded;
        private DevExpress.XtraGrid.Columns.GridColumn colUnitCostIsTaxIncluded;
        private DevExpress.XtraGrid.Columns.GridColumn colUnitCostTax;
        private DevExpress.XtraGrid.Columns.GridColumn colUnitCostTaxExcluded;
        private DevExpress.XtraGrid.Columns.GridColumn colUnitCostTaxIncluded;
        private DevExpress.XtraGrid.Columns.GridColumn colIsTaxIncluded;
        private DevExpress.XtraGrid.Columns.GridColumn colVAT_InputAmount;
    }
}
