using Enterprise.Controls.DerivedClasses;

namespace Enterprise.Controls
{
    partial class xctlPRDetail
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
            this.stockTransactionDetailBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.enterpriseDataset = new Enterprise.Controls.EnterpriseDataset();
            this.stockInventoryLookUpBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.stockInventoryLookUpTableAdapter = new Enterprise.Controls.EnterpriseDatasetTableAdapters.StockInventoryLookUpTableAdapter();
            this.gridControl1 = new Enterprise.Controls.DerivedClasses.McGridControl();
            this.gridView1 = new Enterprise.Controls.DerivedClasses.McGridView();
            this.colOrderNumber = new Enterprise.Controls.DerivedClasses.McGridColumn();
            this.colStockGenericDescriptionId = new Enterprise.Controls.DerivedClasses.McGridColumn();
            this.repositoryItemSearchLookUpEditGenericDescription = new DevExpress.XtraEditors.Repository.RepositoryItemSearchLookUpEdit();
            this.xpDataViewGenericStocks = new DevExpress.Xpo.XPDataView(this.components);
            this.gridViewLookUp = new DevExpress.XtraGrid.Views.Grid.GridView();
            this.colStockGenericDescription = new Enterprise.Controls.DerivedClasses.McGridColumn();
            this.repositoryItemMemoEdit2 = new DevExpress.XtraEditors.Repository.RepositoryItemMemoEdit();
            this.colStockGenericDescriptionId1 = new Enterprise.Controls.DerivedClasses.McGridColumn();
            this.colStockGenericDescriptionByCategory = new Enterprise.Controls.DerivedClasses.McGridColumn();
            this.colStockGenericDescriptionByClass = new Enterprise.Controls.DerivedClasses.McGridColumn();
            this.colDescription2 = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colSpecs1 = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colUnitOfMeasure = new Enterprise.Controls.DerivedClasses.McGridColumn();
            this.repositoryItemLookUpEditUoM = new DevExpress.XtraEditors.Repository.RepositoryItemLookUpEdit();
            this.measurementUnitBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.colQuantity = new Enterprise.Controls.DerivedClasses.McGridColumn();
            this.repositoryItemCalcEditQty = new DevExpress.XtraEditors.Repository.RepositoryItemCalcEdit();
            this.colQtyRqstd = new Enterprise.Controls.DerivedClasses.McGridColumn();
            this.colSpecs = new Enterprise.Controls.DerivedClasses.McGridColumn();
            this.repositoryItemMemoEdit1 = new DevExpress.XtraEditors.Repository.RepositoryItemMemoEdit();
            this.colInventoryId = new Enterprise.Controls.DerivedClasses.McGridColumn();
            this.repositoryItemSearchLookUpEditInventory = new DevExpress.XtraEditors.Repository.RepositoryItemSearchLookUpEdit();
            this.xpDataViewStockInventoryLookup = new DevExpress.Xpo.XPDataView(this.components);
            this.repositoryItemSearchLookUpEdit1View = new DevExpress.XtraGrid.Views.Grid.GridView();
            this.gridColumn4 = new Enterprise.Controls.DerivedClasses.McGridColumn();
            this.gridColumn5 = new Enterprise.Controls.DerivedClasses.McGridColumn();
            this.colTag = new Enterprise.Controls.DerivedClasses.McGridColumn();
            this.colPackageId = new Enterprise.Controls.DerivedClasses.McGridColumn();
            this.colOnHand = new Enterprise.Controls.DerivedClasses.McGridColumn();
            this.colUnitCost = new Enterprise.Controls.DerivedClasses.McGridColumn();
            this.colRetailPrice = new Enterprise.Controls.DerivedClasses.McGridColumn();
            this.colCashPrice = new Enterprise.Controls.DerivedClasses.McGridColumn();
            this.colTermPrice = new Enterprise.Controls.DerivedClasses.McGridColumn();
            this.colStockInventoryId = new Enterprise.Controls.DerivedClasses.McGridColumn();
            this.gridColumn6 = new Enterprise.Controls.DerivedClasses.McGridColumn();
            this.colLocation = new Enterprise.Controls.DerivedClasses.McGridColumn();
            this.colStockId = new Enterprise.Controls.DerivedClasses.McGridColumn();
            this.repositoryItemSearchLookUpEditStockId = new DevExpress.XtraEditors.Repository.RepositoryItemSearchLookUpEdit();
            this.xpDataViewStockViewbyDescription = new DevExpress.Xpo.XPDataView(this.components);
            this.repositoryItemSearchLookUpEdit2View = new DevExpress.XtraGrid.Views.Grid.GridView();
            this.gridColumn1 = new Enterprise.Controls.DerivedClasses.McGridColumn();
            this.colDescription = new Enterprise.Controls.DerivedClasses.McGridColumn();
            this.gridColumn2 = new Enterprise.Controls.DerivedClasses.McGridColumn();
            this.gridColumn3 = new Enterprise.Controls.DerivedClasses.McGridColumn();
            this.colStockBrandId = new Enterprise.Controls.DerivedClasses.McGridColumn();
            this.colDescription1 = new Enterprise.Controls.DerivedClasses.McGridColumn();
            this.colMargin = new Enterprise.Controls.DerivedClasses.McGridColumn();
            this.colNetPrice = new Enterprise.Controls.DerivedClasses.McGridColumn();
            this.colRetailPrice1 = new Enterprise.Controls.DerivedClasses.McGridColumn();
            this.colUnitCost1 = new Enterprise.Controls.DerivedClasses.McGridColumn();
            this.colTotalCost = new Enterprise.Controls.DerivedClasses.McGridColumn();
            this.colTotalCostTaxExcluded = new Enterprise.Controls.DerivedClasses.McGridColumn();
            this.colTotalCostTaxIncluded = new Enterprise.Controls.DerivedClasses.McGridColumn();
            this.colTotalPrice = new Enterprise.Controls.DerivedClasses.McGridColumn();
            this.colTotalPriceTaxExcluded = new Enterprise.Controls.DerivedClasses.McGridColumn();
            this.colTotalPriceTaxIncluded = new Enterprise.Controls.DerivedClasses.McGridColumn();
            this.colUnitCostIsTaxIncluded = new Enterprise.Controls.DerivedClasses.McGridColumn();
            this.colUnitCostTaxExcluded = new Enterprise.Controls.DerivedClasses.McGridColumn();
            this.colUnitCostTaxIncluded = new Enterprise.Controls.DerivedClasses.McGridColumn();
            this.colUnitPriceTaxIncluded = new Enterprise.Controls.DerivedClasses.McGridColumn();
            this.colUnitPriceTaxExcluded = new Enterprise.Controls.DerivedClasses.McGridColumn();
            this.colUnitPriceIsTaxIncluded = new Enterprise.Controls.DerivedClasses.McGridColumn();
            this.repositoryItemCheckEditUnitPriceIsTaxIncluded = new DevExpress.XtraEditors.Repository.RepositoryItemCheckEdit();
            this.colVAT_InputAmount = new Enterprise.Controls.DerivedClasses.McGridColumn();
            this.colVAT_OutputAmount = new Enterprise.Controls.DerivedClasses.McGridColumn();
            this.colDiscount = new Enterprise.Controls.DerivedClasses.McGridColumn();
            this.colCustomerDocReceivedDate = new Enterprise.Controls.DerivedClasses.McGridColumn();
            this.repositoryItemDateEditDocReceivedDate = new DevExpress.XtraEditors.Repository.RepositoryItemDateEdit();
            this.colCustomerId = new Enterprise.Controls.DerivedClasses.McGridColumn();
            this.repositoryItemSearchLookUpEditCustomer = new DevExpress.XtraEditors.Repository.RepositoryItemSearchLookUpEdit();
            this.gridView3 = new DevExpress.XtraGrid.Views.Grid.GridView();
            this.colCustomerReferenceDoc = new Enterprise.Controls.DerivedClasses.McGridColumn();
            this.colDeliveryLeadTime = new Enterprise.Controls.DerivedClasses.McGridColumn();
            this.repositoryItemSpinEdit1 = new DevExpress.XtraEditors.Repository.RepositoryItemSpinEdit();
            this.colProviderId = new Enterprise.Controls.DerivedClasses.McGridColumn();
            this.repositoryItemSearchLookUpEditProvider = new DevExpress.XtraEditors.Repository.RepositoryItemSearchLookUpEdit();
            this.gridView2 = new DevExpress.XtraGrid.Views.Grid.GridView();
            this.colIsTaxIncluded = new Enterprise.Controls.DerivedClasses.McGridColumn();
            this.repositoryItemCheckEditIsTaxIncluded = new DevExpress.XtraEditors.Repository.RepositoryItemCheckEdit();
            this.colDeliveryPlace = new Enterprise.Controls.DerivedClasses.McGridColumn();
            this.colIsSelected = new Enterprise.Controls.DerivedClasses.McGridColumn();
            this.colWarehouseId = new Enterprise.Controls.DerivedClasses.McGridColumn();
            this.colStockViewId = new Enterprise.Controls.DerivedClasses.McGridColumn();
            this.colPackageId1 = new Enterprise.Controls.DerivedClasses.McGridColumn();
            this.colUnitPrice = new Enterprise.Controls.DerivedClasses.McGridColumn();
            this.colUnitPriceTax = new Enterprise.Controls.DerivedClasses.McGridColumn();
            this.colRemarks = new Enterprise.Controls.DerivedClasses.McGridColumn();
            this.colIsZeroRated = new Enterprise.Controls.DerivedClasses.McGridColumn();
            this.repositoryItemCheckEditIsZeroRate = new DevExpress.XtraEditors.Repository.RepositoryItemCheckEdit();
            this.colCostCenterId = new Enterprise.Controls.DerivedClasses.McGridColumn();
            this.repositoryItemMcSearchLookUpEditCostCenter = new Enterprise.Controls.DerivedClasses.RepositoryItemMcSearchLookUpEdit();
            this.xpDataViewCostCenter = new Enterprise.Controls.InheritedControls.XPDataView();
            this.repositoryItemMcSearchLookUpEditCostCenterView = new Enterprise.Controls.DerivedClasses.McGridView();
            this.mcGridColumn1 = new Enterprise.Controls.DerivedClasses.McGridColumn();
            this.colCostCenterName = new Enterprise.Controls.DerivedClasses.McGridColumn();
            this.repositoryItemLookUpEdit1 = new DevExpress.XtraEditors.Repository.RepositoryItemLookUpEdit();
            this.stockViewByDescriptionBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.repositoryItemCalcEditUnitCost = new DevExpress.XtraEditors.Repository.RepositoryItemCalcEdit();
            this.repositoryItemLookUpEditPackageType = new DevExpress.XtraEditors.Repository.RepositoryItemLookUpEdit();
            this.repositoryItemLookUpEditPackage = new DevExpress.XtraEditors.Repository.RepositoryItemLookUpEdit();
            this.repositoryItemCheckEdit1 = new DevExpress.XtraEditors.Repository.RepositoryItemCheckEdit();
            this.repositoryItemLookUpEditWarehouse = new DevExpress.XtraEditors.Repository.RepositoryItemLookUpEdit();
            this.repositoryItemLookUpEditInvLookUp = new DevExpress.XtraEditors.Repository.RepositoryItemLookUpEdit();
            this.repositoryItemCalcEdit1 = new DevExpress.XtraEditors.Repository.RepositoryItemCalcEdit();
            this.repositoryItemLookUpEditStockGenDesc = new DevExpress.XtraEditors.Repository.RepositoryItemLookUpEdit();
            this.stockGenericDescriptionViewBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.repositoryItemMemoExEdit1 = new DevExpress.XtraEditors.Repository.RepositoryItemMemoExEdit();
            this.repositoryItemMemoEditStockGenericDescription = new DevExpress.XtraEditors.Repository.RepositoryItemMemoEdit();
            this.stockViewByDescriptionTableAdapter = new Enterprise.Controls.EnterpriseDatasetTableAdapters.StockViewByDescriptionTableAdapter();
            this.stockGenericDescriptionViewTableAdapter = new Enterprise.Controls.EnterpriseDatasetTableAdapters.StockGenericDescriptionViewTableAdapter();
            this.measurementUnitTableAdapter = new Enterprise.Controls.EnterpriseDatasetTableAdapters.MeasurementUnitTableAdapter();
            this.bindingSourcePRDetailView = new System.Windows.Forms.BindingSource(this.components);
            this.pRStockDetailsViewTableAdapter = new Enterprise.Controls.EnterpriseDatasetTableAdapters.PRStockDetailsViewTableAdapter();
            this.pRStockDetailsByGenericDescriptionViewTableAdapter = new Enterprise.Controls.EnterpriseDatasetTableAdapters.PRStockDetailsByGenericDescriptionViewTableAdapter();
            this.packageTypeBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.packageBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.behaviorManager1 = new DevExpress.Utils.Behaviors.BehaviorManager(this.components);
            this.packageTableAdapter = new Enterprise.Controls.EnterpriseDatasetTableAdapters.PackageTableAdapter();
            this.mcSearcLookUpEditCostCenter1View = new Enterprise.Controls.DerivedClasses.McGridView();
            ((System.ComponentModel.ISupportInitialize)(this.stockTransactionDetailBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.enterpriseDataset)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.stockInventoryLookUpBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridControl1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridView1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.repositoryItemSearchLookUpEditGenericDescription)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.xpDataViewGenericStocks)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridViewLookUp)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.repositoryItemMemoEdit2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.repositoryItemLookUpEditUoM)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.measurementUnitBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.repositoryItemCalcEditQty)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.repositoryItemMemoEdit1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.repositoryItemSearchLookUpEditInventory)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.xpDataViewStockInventoryLookup)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.repositoryItemSearchLookUpEdit1View)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.repositoryItemSearchLookUpEditStockId)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.xpDataViewStockViewbyDescription)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.repositoryItemSearchLookUpEdit2View)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.repositoryItemCheckEditUnitPriceIsTaxIncluded)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.repositoryItemDateEditDocReceivedDate)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.repositoryItemDateEditDocReceivedDate.CalendarTimeProperties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.repositoryItemSearchLookUpEditCustomer)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridView3)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.repositoryItemSpinEdit1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.repositoryItemSearchLookUpEditProvider)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridView2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.repositoryItemCheckEditIsTaxIncluded)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.repositoryItemCheckEditIsZeroRate)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.repositoryItemMcSearchLookUpEditCostCenter)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.xpDataViewCostCenter)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.repositoryItemMcSearchLookUpEditCostCenterView)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.repositoryItemLookUpEdit1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.stockViewByDescriptionBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.repositoryItemCalcEditUnitCost)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.repositoryItemLookUpEditPackageType)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.repositoryItemLookUpEditPackage)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.repositoryItemCheckEdit1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.repositoryItemLookUpEditWarehouse)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.repositoryItemLookUpEditInvLookUp)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.repositoryItemCalcEdit1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.repositoryItemLookUpEditStockGenDesc)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.stockGenericDescriptionViewBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.repositoryItemMemoExEdit1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.repositoryItemMemoEditStockGenericDescription)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.bindingSourcePRDetailView)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.packageTypeBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.packageBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.behaviorManager1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.mcSearcLookUpEditCostCenter1View)).BeginInit();
            this.SuspendLayout();
            // 
            // stockTransactionDetailBindingSource
            // 
            this.stockTransactionDetailBindingSource.DataMember = "StockTransactionDetail";
            this.stockTransactionDetailBindingSource.DataSource = this.enterpriseDataset;
            // 
            // enterpriseDataset
            // 
            this.enterpriseDataset.DataSetName = "EnterpriseDataset";
            this.enterpriseDataset.EnforceConstraints = false;
            this.enterpriseDataset.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // stockInventoryLookUpBindingSource
            // 
            this.stockInventoryLookUpBindingSource.DataMember = "StockInventoryLookUp";
            this.stockInventoryLookUpBindingSource.DataSource = this.enterpriseDataset;
            // 
            // stockInventoryLookUpTableAdapter
            // 
            this.stockInventoryLookUpTableAdapter.ClearBeforeFill = true;
            // 
            // gridControl1
            // 
            this.gridControl1.DatabaseObjectName = null;
            this.gridControl1.DatabaseObjectType = null;
            this.gridControl1.DataSource = this.stockTransactionDetailBindingSource;
            this.gridControl1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.gridControl1.GridViewWidth = 0;
            this.gridControl1.Location = new System.Drawing.Point(0, 0);
            this.gridControl1.MainView = this.gridView1;
            this.gridControl1.Name = "gridControl1";
            this.gridControl1.ParentFormName = null;
            this.gridControl1.RepositoryItems.AddRange(new DevExpress.XtraEditors.Repository.RepositoryItem[] {
            this.repositoryItemLookUpEdit1,
            this.repositoryItemCalcEditQty,
            this.repositoryItemCalcEditUnitCost,
            this.repositoryItemLookUpEditPackageType,
            this.repositoryItemLookUpEditPackage,
            this.repositoryItemCheckEdit1,
            this.repositoryItemLookUpEditWarehouse,
            this.repositoryItemLookUpEditInvLookUp,
            this.repositoryItemCalcEdit1,
            this.repositoryItemLookUpEditStockGenDesc,
            this.repositoryItemLookUpEditUoM,
            this.repositoryItemSearchLookUpEditGenericDescription,
            this.repositoryItemSearchLookUpEditInventory,
            this.repositoryItemSearchLookUpEditStockId,
            this.repositoryItemMemoExEdit1,
            this.repositoryItemMemoEdit1,
            this.repositoryItemSpinEdit1,
            this.repositoryItemSearchLookUpEditProvider,
            this.repositoryItemSearchLookUpEditCustomer,
            this.repositoryItemDateEditDocReceivedDate,
            this.repositoryItemMemoEditStockGenericDescription,
            this.repositoryItemCheckEditIsZeroRate,
            this.repositoryItemCheckEditUnitPriceIsTaxIncluded,
            this.repositoryItemCheckEditIsTaxIncluded,
            this.repositoryItemMcSearchLookUpEditCostCenter});
            this.gridControl1.session = null;
            this.gridControl1.Size = new System.Drawing.Size(1414, 480);
            this.gridControl1.TabIndex = 4;
            this.gridControl1.ViewCollection.AddRange(new DevExpress.XtraGrid.Views.Base.BaseView[] {
            this.gridView1});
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
            this.colOrderNumber,
            this.colStockGenericDescriptionId,
            this.colUnitOfMeasure,
            this.colQuantity,
            this.colQtyRqstd,
            this.colSpecs,
            this.colInventoryId,
            this.colStockId,
            this.colDescription1,
            this.colMargin,
            this.colNetPrice,
            this.colRetailPrice1,
            this.colUnitCost1,
            this.colTotalCost,
            this.colTotalCostTaxExcluded,
            this.colTotalCostTaxIncluded,
            this.colTotalPrice,
            this.colTotalPriceTaxExcluded,
            this.colTotalPriceTaxIncluded,
            this.colUnitCostIsTaxIncluded,
            this.colUnitCostTaxExcluded,
            this.colUnitCostTaxIncluded,
            this.colUnitPriceTaxIncluded,
            this.colUnitPriceTaxExcluded,
            this.colUnitPriceIsTaxIncluded,
            this.colVAT_InputAmount,
            this.colVAT_OutputAmount,
            this.colDiscount,
            this.colCustomerDocReceivedDate,
            this.colCustomerId,
            this.colCustomerReferenceDoc,
            this.colDeliveryLeadTime,
            this.colProviderId,
            this.colIsTaxIncluded,
            this.colDeliveryPlace,
            this.colIsSelected,
            this.colWarehouseId,
            this.colStockViewId,
            this.colPackageId1,
            this.colUnitPrice,
            this.colUnitPriceTax,
            this.colRemarks,
            this.colIsZeroRated,
            this.colCostCenterId});
            this.gridView1.FixedLineWidth = 3;
            this.gridView1.GridControl = this.gridControl1;
            this.gridView1.GridViewVisibleWidth = 0;
            this.gridView1.IsLandscape = false;
            this.gridView1.IsLayoutChanged = false;
            this.gridView1.Name = "gridView1";
            this.gridView1.OptionsBehavior.AllowDeleteRows = DevExpress.Utils.DefaultBoolean.False;
            this.gridView1.OptionsCustomization.AllowGroup = false;
            this.gridView1.OptionsCustomization.AllowRowSizing = true;
            this.gridView1.OptionsCustomization.AllowSort = false;
            this.gridView1.OptionsPrint.PrintPreview = true;
            this.gridView1.OptionsView.ColumnAutoWidth = false;
            this.gridView1.OptionsView.ColumnHeaderAutoHeight = DevExpress.Utils.DefaultBoolean.True;
            this.gridView1.OptionsView.NewItemRowPosition = DevExpress.XtraGrid.Views.Grid.NewItemRowPosition.Bottom;
            this.gridView1.OptionsView.RowAutoHeight = true;
            this.gridView1.OptionsView.ShowFooter = true;
            this.gridView1.OptionsView.ShowGroupPanel = false;
            this.gridView1.PaintStyleName = "Skin";
            this.gridView1.ParentFormName = null;
            this.gridView1.ReportName = null;
            this.gridView1.RowHeight = 71;
            this.gridView1.session = null;
            this.gridView1.SortInfo.AddRange(new DevExpress.XtraGrid.Columns.GridColumnSortInfo[] {
            new DevExpress.XtraGrid.Columns.GridColumnSortInfo(this.colOrderNumber, DevExpress.Data.ColumnSortOrder.Ascending)});
            this.gridView1.SourceViewName = null;
            this.gridView1.ViewSubTitle = null;
            this.gridView1.ViewTitle = null;
            this.gridView1.XMLGridLayoutPath = null;
            this.gridView1.PopupMenuShowing += new DevExpress.XtraGrid.Views.Grid.PopupMenuShowingEventHandler(this.gridView1_PopupMenuShowing);
            this.gridView1.ShowingEditor += new System.ComponentModel.CancelEventHandler(this.gridView1_ShowingEditor);
            this.gridView1.FocusedRowChanged += new DevExpress.XtraGrid.Views.Base.FocusedRowChangedEventHandler(this.gridView1_FocusedRowChanged);
            this.gridView1.CellValueChanged += new DevExpress.XtraGrid.Views.Base.CellValueChangedEventHandler(this.gridView1_CellValueChanged);
            this.gridView1.CellValueChanging += new DevExpress.XtraGrid.Views.Base.CellValueChangedEventHandler(this.gridView1_CellValueChanging);
            this.gridView1.RowDeleted += new DevExpress.Data.RowDeletedEventHandler(this.gridView1_RowDeleted);
            this.gridView1.ValidateRow += new DevExpress.XtraGrid.Views.Base.ValidateRowEventHandler(this.gridView1_ValidateRow);
            this.gridView1.RowUpdated += new DevExpress.XtraGrid.Views.Base.RowObjectEventHandler(this.gridView1_RowUpdated);
            this.gridView1.CustomColumnDisplayText += new DevExpress.XtraGrid.Views.Base.CustomColumnDisplayTextEventHandler(this.gridView1_CustomColumnDisplayText);
            // 
            // colOrderNumber
            // 
            this.colOrderNumber.AccessRoleIds = null;
            this.colOrderNumber.Caption = "#";
            this.colOrderNumber.ColumnWidthRate = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.colOrderNumber.FieldName = "OrderNumber";
            this.colOrderNumber.IsVariableDisplayFormat = false;
            this.colOrderNumber.Name = "colOrderNumber";
            this.colOrderNumber.OptionsColumn.AllowSort = DevExpress.Utils.DefaultBoolean.False;
            this.colOrderNumber.Visible = true;
            this.colOrderNumber.VisibleIndex = 0;
            this.colOrderNumber.Width = 70;
            // 
            // colStockGenericDescriptionId
            // 
            this.colStockGenericDescriptionId.AccessRoleIds = null;
            this.colStockGenericDescriptionId.Caption = "Generic#";
            this.colStockGenericDescriptionId.ColumnEdit = this.repositoryItemSearchLookUpEditGenericDescription;
            this.colStockGenericDescriptionId.ColumnWidthRate = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.colStockGenericDescriptionId.FieldName = "StockGenericDescriptionId";
            this.colStockGenericDescriptionId.IsVariableDisplayFormat = false;
            this.colStockGenericDescriptionId.Name = "colStockGenericDescriptionId";
            this.colStockGenericDescriptionId.OptionsColumn.AllowSort = DevExpress.Utils.DefaultBoolean.False;
            this.colStockGenericDescriptionId.Visible = true;
            this.colStockGenericDescriptionId.VisibleIndex = 3;
            this.colStockGenericDescriptionId.Width = 133;
            // 
            // repositoryItemSearchLookUpEditGenericDescription
            // 
            this.repositoryItemSearchLookUpEditGenericDescription.Appearance.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.repositoryItemSearchLookUpEditGenericDescription.Appearance.Options.UseFont = true;
            this.repositoryItemSearchLookUpEditGenericDescription.AppearanceDropDown.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.repositoryItemSearchLookUpEditGenericDescription.AppearanceDropDown.Options.UseFont = true;
            this.repositoryItemSearchLookUpEditGenericDescription.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.repositoryItemSearchLookUpEditGenericDescription.DataSource = this.xpDataViewGenericStocks;
            this.repositoryItemSearchLookUpEditGenericDescription.DisplayMember = "StockGenericDescriptionId";
            this.repositoryItemSearchLookUpEditGenericDescription.Name = "repositoryItemSearchLookUpEditGenericDescription";
            this.repositoryItemSearchLookUpEditGenericDescription.NullText = "";
            this.repositoryItemSearchLookUpEditGenericDescription.PopupView = this.gridViewLookUp;
            this.repositoryItemSearchLookUpEditGenericDescription.RepositoryItems.AddRange(new DevExpress.XtraEditors.Repository.RepositoryItem[] {
            this.repositoryItemMemoEdit2});
            this.repositoryItemSearchLookUpEditGenericDescription.ShowAddNewButton = true;
            this.repositoryItemSearchLookUpEditGenericDescription.ValueMember = "StockGenericDescriptionId";
            this.repositoryItemSearchLookUpEditGenericDescription.ViewType = DevExpress.XtraEditors.Repository.GridLookUpViewType.GridView;
            this.repositoryItemSearchLookUpEditGenericDescription.AddNewValue += new DevExpress.XtraEditors.Controls.AddNewValueEventHandler(this.repositoryItemSearchLookUpEditStockId_AddNewValue);
            this.repositoryItemSearchLookUpEditGenericDescription.CloseUp += new DevExpress.XtraEditors.Controls.CloseUpEventHandler(this.repositoryItemSearchLookUpEditGenericDescription_CloseUp);
            this.repositoryItemSearchLookUpEditGenericDescription.Popup += new System.EventHandler(this.repositoryItemSearchLookUpEditGenericDescription_Popup);
            this.repositoryItemSearchLookUpEditGenericDescription.ButtonPressed += new DevExpress.XtraEditors.Controls.ButtonPressedEventHandler(this.repositoryItemSearchLookUpEdit1_ButtonPressed);
            this.repositoryItemSearchLookUpEditGenericDescription.EditValueChanged += new System.EventHandler(this.repositoryItemSearchLookUpEditGenericDescription_EditValueChanged);
            // 
            // xpDataViewGenericStocks
            // 
            this.xpDataViewGenericStocks.Properties.AddRange(new DevExpress.Xpo.DataViewProperty[] {
            new DevExpress.Xpo.DataViewProperty("StockGenericDescription", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("StockGenericDescriptionId", typeof(int)),
            new DevExpress.Xpo.DataViewProperty("StockGenericDescriptionByClass", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("StockGenericDescriptionByCategory", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("Specs", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("Description", typeof(string))});
            // 
            // gridViewLookUp
            // 
            this.gridViewLookUp.Columns.AddRange(new DevExpress.XtraGrid.Columns.GridColumn[] {
            this.colStockGenericDescription,
            this.colStockGenericDescriptionId1,
            this.colStockGenericDescriptionByCategory,
            this.colStockGenericDescriptionByClass,
            this.colDescription2,
            this.colSpecs1});
            this.gridViewLookUp.FocusRectStyle = DevExpress.XtraGrid.Views.Grid.DrawFocusRectStyle.RowFocus;
            this.gridViewLookUp.Name = "gridViewLookUp";
            this.gridViewLookUp.OptionsSelection.EnableAppearanceFocusedCell = false;
            this.gridViewLookUp.OptionsView.ShowGroupPanel = false;
            // 
            // colStockGenericDescription
            // 
            this.colStockGenericDescription.AccessRoleIds = null;
            this.colStockGenericDescription.ColumnEdit = this.repositoryItemMemoEdit2;
            this.colStockGenericDescription.ColumnWidthRate = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.colStockGenericDescription.FieldName = "StockGenericDescription";
            this.colStockGenericDescription.IsVariableDisplayFormat = false;
            this.colStockGenericDescription.Name = "colStockGenericDescription";
            this.colStockGenericDescription.Visible = true;
            this.colStockGenericDescription.VisibleIndex = 1;
            this.colStockGenericDescription.Width = 369;
            // 
            // repositoryItemMemoEdit2
            // 
            this.repositoryItemMemoEdit2.Name = "repositoryItemMemoEdit2";
            // 
            // colStockGenericDescriptionId1
            // 
            this.colStockGenericDescriptionId1.AccessRoleIds = null;
            this.colStockGenericDescriptionId1.Caption = "ID#";
            this.colStockGenericDescriptionId1.ColumnWidthRate = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.colStockGenericDescriptionId1.FieldName = "StockGenericDescriptionId";
            this.colStockGenericDescriptionId1.IsVariableDisplayFormat = false;
            this.colStockGenericDescriptionId1.Name = "colStockGenericDescriptionId1";
            this.colStockGenericDescriptionId1.Visible = true;
            this.colStockGenericDescriptionId1.VisibleIndex = 0;
            this.colStockGenericDescriptionId1.Width = 98;
            // 
            // colStockGenericDescriptionByCategory
            // 
            this.colStockGenericDescriptionByCategory.AccessRoleIds = null;
            this.colStockGenericDescriptionByCategory.ColumnWidthRate = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.colStockGenericDescriptionByCategory.FieldName = "StockGenericDescriptionByCategory";
            this.colStockGenericDescriptionByCategory.IsVariableDisplayFormat = false;
            this.colStockGenericDescriptionByCategory.Name = "colStockGenericDescriptionByCategory";
            this.colStockGenericDescriptionByCategory.Width = 589;
            // 
            // colStockGenericDescriptionByClass
            // 
            this.colStockGenericDescriptionByClass.AccessRoleIds = null;
            this.colStockGenericDescriptionByClass.ColumnWidthRate = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.colStockGenericDescriptionByClass.FieldName = "StockGenericDescriptionByClass";
            this.colStockGenericDescriptionByClass.IsVariableDisplayFormat = false;
            this.colStockGenericDescriptionByClass.Name = "colStockGenericDescriptionByClass";
            this.colStockGenericDescriptionByClass.Width = 521;
            // 
            // colDescription2
            // 
            this.colDescription2.FieldName = "Description";
            this.colDescription2.Name = "colDescription2";
            this.colDescription2.Visible = true;
            this.colDescription2.VisibleIndex = 2;
            this.colDescription2.Width = 292;
            // 
            // colSpecs1
            // 
            this.colSpecs1.FieldName = "Specs";
            this.colSpecs1.Name = "colSpecs1";
            this.colSpecs1.Visible = true;
            this.colSpecs1.VisibleIndex = 3;
            this.colSpecs1.Width = 302;
            // 
            // colUnitOfMeasure
            // 
            this.colUnitOfMeasure.AccessRoleIds = null;
            this.colUnitOfMeasure.AppearanceCell.Options.UseTextOptions = true;
            this.colUnitOfMeasure.AppearanceCell.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.colUnitOfMeasure.AppearanceHeader.Options.UseTextOptions = true;
            this.colUnitOfMeasure.AppearanceHeader.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.colUnitOfMeasure.Caption = "UoM";
            this.colUnitOfMeasure.ColumnEdit = this.repositoryItemLookUpEditUoM;
            this.colUnitOfMeasure.ColumnWidthRate = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.colUnitOfMeasure.FieldName = "UnitOfMeasure";
            this.colUnitOfMeasure.IsVariableDisplayFormat = false;
            this.colUnitOfMeasure.Name = "colUnitOfMeasure";
            this.colUnitOfMeasure.OptionsColumn.AllowSort = DevExpress.Utils.DefaultBoolean.False;
            this.colUnitOfMeasure.Visible = true;
            this.colUnitOfMeasure.VisibleIndex = 6;
            this.colUnitOfMeasure.Width = 72;
            // 
            // repositoryItemLookUpEditUoM
            // 
            this.repositoryItemLookUpEditUoM.Appearance.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.repositoryItemLookUpEditUoM.Appearance.Options.UseFont = true;
            this.repositoryItemLookUpEditUoM.AppearanceDropDown.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.repositoryItemLookUpEditUoM.AppearanceDropDown.Options.UseFont = true;
            this.repositoryItemLookUpEditUoM.AppearanceDropDownHeader.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.repositoryItemLookUpEditUoM.AppearanceDropDownHeader.Options.UseFont = true;
            this.repositoryItemLookUpEditUoM.AutoHeight = false;
            this.repositoryItemLookUpEditUoM.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.repositoryItemLookUpEditUoM.DataSource = this.measurementUnitBindingSource;
            this.repositoryItemLookUpEditUoM.DisplayMember = "UnitOfMeasure";
            this.repositoryItemLookUpEditUoM.DropDownRows = 25;
            this.repositoryItemLookUpEditUoM.Name = "repositoryItemLookUpEditUoM";
            this.repositoryItemLookUpEditUoM.NullText = "";
            this.repositoryItemLookUpEditUoM.TextEditStyle = DevExpress.XtraEditors.Controls.TextEditStyles.Standard;
            this.repositoryItemLookUpEditUoM.ValueMember = "UnitOfMeasure";
            this.repositoryItemLookUpEditUoM.ProcessNewValue += new DevExpress.XtraEditors.Controls.ProcessNewValueEventHandler(this.repositoryItemLookUpEditUoM_ProcessNewValue);
            this.repositoryItemLookUpEditUoM.EditValueChanged += new System.EventHandler(this.repositoryItemLookUpEditUoM_EditValueChanged);
            this.repositoryItemLookUpEditUoM.ParseEditValue += new DevExpress.XtraEditors.Controls.ConvertEditValueEventHandler(this.repositoryItemLookUpEditUoM_ParseEditValue);
            // 
            // measurementUnitBindingSource
            // 
            this.measurementUnitBindingSource.DataMember = "MeasurementUnit";
            this.measurementUnitBindingSource.DataSource = this.enterpriseDataset;
            // 
            // colQuantity
            // 
            this.colQuantity.AccessRoleIds = null;
            this.colQuantity.AppearanceHeader.Options.UseTextOptions = true;
            this.colQuantity.AppearanceHeader.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far;
            this.colQuantity.Caption = "Qty";
            this.colQuantity.ColumnEdit = this.repositoryItemCalcEditQty;
            this.colQuantity.ColumnWidthRate = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.colQuantity.DisplayFormat.FormatString = "{0:n0}";
            this.colQuantity.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Custom;
            this.colQuantity.FieldName = "Quantity";
            this.colQuantity.IsVariableDisplayFormat = false;
            this.colQuantity.Name = "colQuantity";
            this.colQuantity.OptionsColumn.AllowSort = DevExpress.Utils.DefaultBoolean.False;
            this.colQuantity.Visible = true;
            this.colQuantity.VisibleIndex = 7;
            this.colQuantity.Width = 110;
            // 
            // repositoryItemCalcEditQty
            // 
            this.repositoryItemCalcEditQty.AutoHeight = false;
            this.repositoryItemCalcEditQty.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.repositoryItemCalcEditQty.Name = "repositoryItemCalcEditQty";
            // 
            // colQtyRqstd
            // 
            this.colQtyRqstd.AccessRoleIds = null;
            this.colQtyRqstd.AppearanceCell.Options.UseTextOptions = true;
            this.colQtyRqstd.AppearanceCell.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far;
            this.colQtyRqstd.AppearanceHeader.Options.UseTextOptions = true;
            this.colQtyRqstd.AppearanceHeader.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far;
            this.colQtyRqstd.ColumnWidthRate = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.colQtyRqstd.DisplayFormat.FormatString = "{0:n0}";
            this.colQtyRqstd.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Custom;
            this.colQtyRqstd.FieldName = "QtyRqstd";
            this.colQtyRqstd.IsVariableDisplayFormat = false;
            this.colQtyRqstd.Name = "colQtyRqstd";
            this.colQtyRqstd.Width = 91;
            // 
            // colSpecs
            // 
            this.colSpecs.AccessRoleIds = null;
            this.colSpecs.ColumnEdit = this.repositoryItemMemoEdit1;
            this.colSpecs.ColumnWidthRate = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.colSpecs.FieldName = "Specs";
            this.colSpecs.IsVariableDisplayFormat = false;
            this.colSpecs.Name = "colSpecs";
            this.colSpecs.Visible = true;
            this.colSpecs.VisibleIndex = 5;
            this.colSpecs.Width = 127;
            // 
            // repositoryItemMemoEdit1
            // 
            this.repositoryItemMemoEdit1.Name = "repositoryItemMemoEdit1";
            // 
            // colInventoryId
            // 
            this.colInventoryId.AccessRoleIds = null;
            this.colInventoryId.Caption = "Inv#";
            this.colInventoryId.ColumnEdit = this.repositoryItemSearchLookUpEditInventory;
            this.colInventoryId.ColumnWidthRate = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.colInventoryId.FieldName = "InventoryId";
            this.colInventoryId.IsVariableDisplayFormat = false;
            this.colInventoryId.Name = "colInventoryId";
            this.colInventoryId.Width = 117;
            // 
            // repositoryItemSearchLookUpEditInventory
            // 
            this.repositoryItemSearchLookUpEditInventory.AutoHeight = false;
            this.repositoryItemSearchLookUpEditInventory.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.repositoryItemSearchLookUpEditInventory.DataSource = this.xpDataViewStockInventoryLookup;
            this.repositoryItemSearchLookUpEditInventory.DisplayMember = "StockInventoryId";
            this.repositoryItemSearchLookUpEditInventory.Name = "repositoryItemSearchLookUpEditInventory";
            this.repositoryItemSearchLookUpEditInventory.NullText = "";
            this.repositoryItemSearchLookUpEditInventory.PopupView = this.repositoryItemSearchLookUpEdit1View;
            this.repositoryItemSearchLookUpEditInventory.ValueMember = "StockInventoryId";
            this.repositoryItemSearchLookUpEditInventory.CloseUp += new DevExpress.XtraEditors.Controls.CloseUpEventHandler(this.repositoryItemSearchLookUpEditInventory_CloseUp);
            this.repositoryItemSearchLookUpEditInventory.Popup += new System.EventHandler(this.repositoryItemSearchLookUpEditInventory_Popup);
            // 
            // xpDataViewStockInventoryLookup
            // 
            this.xpDataViewStockInventoryLookup.Properties.AddRange(new DevExpress.Xpo.DataViewProperty[] {
            new DevExpress.Xpo.DataViewProperty("Description", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("StockId", typeof(int)),
            new DevExpress.Xpo.DataViewProperty("Tag", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("PackageId", typeof(int)),
            new DevExpress.Xpo.DataViewProperty("OnHand", typeof(decimal)),
            new DevExpress.Xpo.DataViewProperty("UnitCost", typeof(decimal)),
            new DevExpress.Xpo.DataViewProperty("RetailPrice", typeof(decimal)),
            new DevExpress.Xpo.DataViewProperty("CashPrice", typeof(decimal)),
            new DevExpress.Xpo.DataViewProperty("TermPrice", typeof(decimal)),
            new DevExpress.Xpo.DataViewProperty("StockInventoryId", typeof(int)),
            new DevExpress.Xpo.DataViewProperty("UnitOfMeasure", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("Location", typeof(string))});
            this.xpDataViewStockInventoryLookup.Sorting.AddRange(new DevExpress.Xpo.SortProperty[] {
            new DevExpress.Xpo.SortProperty("[Description]", DevExpress.Xpo.DB.SortingDirection.Ascending)});
            // 
            // repositoryItemSearchLookUpEdit1View
            // 
            this.repositoryItemSearchLookUpEdit1View.Columns.AddRange(new DevExpress.XtraGrid.Columns.GridColumn[] {
            this.gridColumn4,
            this.gridColumn5,
            this.colTag,
            this.colPackageId,
            this.colOnHand,
            this.colUnitCost,
            this.colRetailPrice,
            this.colCashPrice,
            this.colTermPrice,
            this.colStockInventoryId,
            this.gridColumn6,
            this.colLocation});
            this.repositoryItemSearchLookUpEdit1View.FocusRectStyle = DevExpress.XtraGrid.Views.Grid.DrawFocusRectStyle.RowFocus;
            this.repositoryItemSearchLookUpEdit1View.Name = "repositoryItemSearchLookUpEdit1View";
            this.repositoryItemSearchLookUpEdit1View.OptionsSelection.EnableAppearanceFocusedCell = false;
            this.repositoryItemSearchLookUpEdit1View.OptionsView.ShowGroupPanel = false;
            // 
            // gridColumn4
            // 
            this.gridColumn4.AccessRoleIds = null;
            this.gridColumn4.ColumnWidthRate = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.gridColumn4.FieldName = "Description";
            this.gridColumn4.IsVariableDisplayFormat = false;
            this.gridColumn4.Name = "gridColumn4";
            this.gridColumn4.Visible = true;
            this.gridColumn4.VisibleIndex = 0;
            this.gridColumn4.Width = 331;
            // 
            // gridColumn5
            // 
            this.gridColumn5.AccessRoleIds = null;
            this.gridColumn5.Caption = "Stock#";
            this.gridColumn5.ColumnWidthRate = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.gridColumn5.FieldName = "StockId";
            this.gridColumn5.IsVariableDisplayFormat = false;
            this.gridColumn5.Name = "gridColumn5";
            this.gridColumn5.Visible = true;
            this.gridColumn5.VisibleIndex = 3;
            this.gridColumn5.Width = 72;
            // 
            // colTag
            // 
            this.colTag.AccessRoleIds = null;
            this.colTag.ColumnWidthRate = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.colTag.FieldName = "Tag";
            this.colTag.IsVariableDisplayFormat = false;
            this.colTag.Name = "colTag";
            this.colTag.Width = 115;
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
            this.colPackageId.Width = 28;
            // 
            // colOnHand
            // 
            this.colOnHand.AccessRoleIds = null;
            this.colOnHand.ColumnWidthRate = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.colOnHand.FieldName = "OnHand";
            this.colOnHand.IsVariableDisplayFormat = false;
            this.colOnHand.Name = "colOnHand";
            this.colOnHand.Width = 28;
            // 
            // colUnitCost
            // 
            this.colUnitCost.AccessRoleIds = null;
            this.colUnitCost.ColumnWidthRate = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.colUnitCost.FieldName = "UnitCost";
            this.colUnitCost.IsVariableDisplayFormat = false;
            this.colUnitCost.Name = "colUnitCost";
            this.colUnitCost.Width = 28;
            // 
            // colRetailPrice
            // 
            this.colRetailPrice.AccessRoleIds = null;
            this.colRetailPrice.ColumnWidthRate = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.colRetailPrice.FieldName = "RetailPrice";
            this.colRetailPrice.IsVariableDisplayFormat = false;
            this.colRetailPrice.Name = "colRetailPrice";
            this.colRetailPrice.Width = 28;
            // 
            // colCashPrice
            // 
            this.colCashPrice.AccessRoleIds = null;
            this.colCashPrice.ColumnWidthRate = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.colCashPrice.FieldName = "CashPrice";
            this.colCashPrice.IsVariableDisplayFormat = false;
            this.colCashPrice.Name = "colCashPrice";
            this.colCashPrice.Width = 28;
            // 
            // colTermPrice
            // 
            this.colTermPrice.AccessRoleIds = null;
            this.colTermPrice.ColumnWidthRate = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.colTermPrice.FieldName = "TermPrice";
            this.colTermPrice.IsVariableDisplayFormat = false;
            this.colTermPrice.Name = "colTermPrice";
            this.colTermPrice.Width = 28;
            // 
            // colStockInventoryId
            // 
            this.colStockInventoryId.AccessRoleIds = null;
            this.colStockInventoryId.Caption = "Inventory#";
            this.colStockInventoryId.ColumnWidthRate = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.colStockInventoryId.FieldName = "StockInventoryId";
            this.colStockInventoryId.IsVariableDisplayFormat = false;
            this.colStockInventoryId.Name = "colStockInventoryId";
            this.colStockInventoryId.Visible = true;
            this.colStockInventoryId.VisibleIndex = 2;
            this.colStockInventoryId.Width = 74;
            // 
            // gridColumn6
            // 
            this.gridColumn6.AccessRoleIds = null;
            this.gridColumn6.ColumnWidthRate = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.gridColumn6.FieldName = "UnitOfMeasure";
            this.gridColumn6.IsVariableDisplayFormat = false;
            this.gridColumn6.Name = "gridColumn6";
            this.gridColumn6.Visible = true;
            this.gridColumn6.VisibleIndex = 1;
            this.gridColumn6.Width = 86;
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
            this.colLocation.Visible = true;
            this.colLocation.VisibleIndex = 4;
            this.colLocation.Width = 137;
            // 
            // colStockId
            // 
            this.colStockId.AccessRoleIds = null;
            this.colStockId.Caption = "Stock#";
            this.colStockId.ColumnEdit = this.repositoryItemSearchLookUpEditStockId;
            this.colStockId.ColumnWidthRate = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.colStockId.FieldName = "StockId";
            this.colStockId.IsVariableDisplayFormat = false;
            this.colStockId.Name = "colStockId";
            this.colStockId.Visible = true;
            this.colStockId.VisibleIndex = 2;
            this.colStockId.Width = 107;
            // 
            // repositoryItemSearchLookUpEditStockId
            // 
            this.repositoryItemSearchLookUpEditStockId.AutoHeight = false;
            this.repositoryItemSearchLookUpEditStockId.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.repositoryItemSearchLookUpEditStockId.DataSource = this.xpDataViewStockViewbyDescription;
            this.repositoryItemSearchLookUpEditStockId.DisplayMember = "StockId";
            this.repositoryItemSearchLookUpEditStockId.Name = "repositoryItemSearchLookUpEditStockId";
            this.repositoryItemSearchLookUpEditStockId.NullText = "";
            this.repositoryItemSearchLookUpEditStockId.PopupView = this.repositoryItemSearchLookUpEdit2View;
            this.repositoryItemSearchLookUpEditStockId.ValueMember = "StockId";
            this.repositoryItemSearchLookUpEditStockId.AddNewValue += new DevExpress.XtraEditors.Controls.AddNewValueEventHandler(this.repositoryItemSearchLookUpEditStock_AddNewValue);
            this.repositoryItemSearchLookUpEditStockId.CloseUp += new DevExpress.XtraEditors.Controls.CloseUpEventHandler(this.repositoryItemSearchLookUpEditStockId_CloseUp);
            this.repositoryItemSearchLookUpEditStockId.Popup += new System.EventHandler(this.repositoryItemSearchLookUpEditStockId_Popup);
            this.repositoryItemSearchLookUpEditStockId.EditValueChanged += new System.EventHandler(this.repositoryItemSearchLookUpEditStockId_EditValueChanged);
            // 
            // xpDataViewStockViewbyDescription
            // 
            this.xpDataViewStockViewbyDescription.Properties.AddRange(new DevExpress.Xpo.DataViewProperty[] {
            new DevExpress.Xpo.DataViewProperty("StockId", typeof(int)),
            new DevExpress.Xpo.DataViewProperty("Description", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("UnitOfMeasure", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("StockGenericDescriptionId", typeof(int)),
            new DevExpress.Xpo.DataViewProperty("StockBrandId", typeof(int))});
            this.xpDataViewStockViewbyDescription.Sorting.AddRange(new DevExpress.Xpo.SortProperty[] {
            new DevExpress.Xpo.SortProperty("[Description]", DevExpress.Xpo.DB.SortingDirection.Ascending)});
            // 
            // repositoryItemSearchLookUpEdit2View
            // 
            this.repositoryItemSearchLookUpEdit2View.Columns.AddRange(new DevExpress.XtraGrid.Columns.GridColumn[] {
            this.gridColumn1,
            this.colDescription,
            this.gridColumn2,
            this.gridColumn3,
            this.colStockBrandId});
            this.repositoryItemSearchLookUpEdit2View.FocusRectStyle = DevExpress.XtraGrid.Views.Grid.DrawFocusRectStyle.RowFocus;
            this.repositoryItemSearchLookUpEdit2View.Name = "repositoryItemSearchLookUpEdit2View";
            this.repositoryItemSearchLookUpEdit2View.OptionsMenu.ShowAddNewSummaryItem = DevExpress.Utils.DefaultBoolean.True;
            this.repositoryItemSearchLookUpEdit2View.OptionsMenu.ShowConditionalFormattingItem = true;
            this.repositoryItemSearchLookUpEdit2View.OptionsSelection.EnableAppearanceFocusedCell = false;
            this.repositoryItemSearchLookUpEdit2View.OptionsView.ShowGroupPanel = false;
            // 
            // gridColumn1
            // 
            this.gridColumn1.AccessRoleIds = null;
            this.gridColumn1.ColumnWidthRate = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.gridColumn1.FieldName = "StockId";
            this.gridColumn1.IsVariableDisplayFormat = false;
            this.gridColumn1.Name = "gridColumn1";
            this.gridColumn1.Visible = true;
            this.gridColumn1.VisibleIndex = 0;
            this.gridColumn1.Width = 49;
            // 
            // colDescription
            // 
            this.colDescription.AccessRoleIds = null;
            this.colDescription.ColumnWidthRate = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.colDescription.FieldName = "Description";
            this.colDescription.IsVariableDisplayFormat = false;
            this.colDescription.Name = "colDescription";
            this.colDescription.Visible = true;
            this.colDescription.VisibleIndex = 1;
            this.colDescription.Width = 364;
            // 
            // gridColumn2
            // 
            this.gridColumn2.AccessRoleIds = null;
            this.gridColumn2.ColumnWidthRate = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.gridColumn2.FieldName = "UnitOfMeasure";
            this.gridColumn2.IsVariableDisplayFormat = false;
            this.gridColumn2.Name = "gridColumn2";
            this.gridColumn2.Visible = true;
            this.gridColumn2.VisibleIndex = 2;
            this.gridColumn2.Width = 95;
            // 
            // gridColumn3
            // 
            this.gridColumn3.AccessRoleIds = null;
            this.gridColumn3.ColumnWidthRate = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.gridColumn3.FieldName = "StockGenericDescriptionId";
            this.gridColumn3.IsVariableDisplayFormat = false;
            this.gridColumn3.Name = "gridColumn3";
            this.gridColumn3.Width = 95;
            // 
            // colStockBrandId
            // 
            this.colStockBrandId.AccessRoleIds = null;
            this.colStockBrandId.ColumnWidthRate = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.colStockBrandId.FieldName = "StockBrandId";
            this.colStockBrandId.IsVariableDisplayFormat = false;
            this.colStockBrandId.Name = "colStockBrandId";
            this.colStockBrandId.Width = 97;
            // 
            // colDescription1
            // 
            this.colDescription1.AccessRoleIds = null;
            this.colDescription1.ColumnEdit = this.repositoryItemMemoEdit1;
            this.colDescription1.ColumnWidthRate = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.colDescription1.FieldName = "Description";
            this.colDescription1.IsVariableDisplayFormat = false;
            this.colDescription1.Name = "colDescription1";
            this.colDescription1.OptionsColumn.AllowEdit = false;
            this.colDescription1.Visible = true;
            this.colDescription1.VisibleIndex = 4;
            this.colDescription1.Width = 260;
            // 
            // colMargin
            // 
            this.colMargin.AccessRoleIds = null;
            this.colMargin.Caption = "Margin";
            this.colMargin.ColumnWidthRate = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.colMargin.DisplayFormat.FormatString = "{0:n2}";
            this.colMargin.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Custom;
            this.colMargin.FieldName = "Margin";
            this.colMargin.IsVariableDisplayFormat = false;
            this.colMargin.Name = "colMargin";
            this.colMargin.OptionsColumn.ReadOnly = true;
            this.colMargin.Summary.AddRange(new DevExpress.XtraGrid.GridSummaryItem[] {
            new DevExpress.XtraGrid.GridColumnSummaryItem(DevExpress.Data.SummaryItemType.Sum, "Margin", "{0:n2}")});
            this.colMargin.Visible = true;
            this.colMargin.VisibleIndex = 15;
            this.colMargin.Width = 106;
            // 
            // colNetPrice
            // 
            this.colNetPrice.AccessRoleIds = null;
            this.colNetPrice.AppearanceCell.Options.UseTextOptions = true;
            this.colNetPrice.AppearanceCell.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far;
            this.colNetPrice.ColumnWidthRate = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.colNetPrice.DisplayFormat.FormatString = "{0:n2}";
            this.colNetPrice.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Custom;
            this.colNetPrice.FieldName = "NetPrice";
            this.colNetPrice.IsVariableDisplayFormat = false;
            this.colNetPrice.Name = "colNetPrice";
            this.colNetPrice.Width = 112;
            // 
            // colRetailPrice1
            // 
            this.colRetailPrice1.AccessRoleIds = null;
            this.colRetailPrice1.AppearanceCell.Options.UseTextOptions = true;
            this.colRetailPrice1.AppearanceCell.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far;
            this.colRetailPrice1.ColumnWidthRate = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.colRetailPrice1.DisplayFormat.FormatString = "{0:n2}";
            this.colRetailPrice1.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Custom;
            this.colRetailPrice1.FieldName = "RetailPrice";
            this.colRetailPrice1.IsVariableDisplayFormat = false;
            this.colRetailPrice1.Name = "colRetailPrice1";
            this.colRetailPrice1.Width = 112;
            // 
            // colUnitCost1
            // 
            this.colUnitCost1.AccessRoleIds = null;
            this.colUnitCost1.AppearanceCell.Options.UseTextOptions = true;
            this.colUnitCost1.AppearanceCell.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far;
            this.colUnitCost1.ColumnWidthRate = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.colUnitCost1.DisplayFormat.FormatString = "{0:n2}";
            this.colUnitCost1.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Custom;
            this.colUnitCost1.FieldName = "UnitCost";
            this.colUnitCost1.IsVariableDisplayFormat = false;
            this.colUnitCost1.Name = "colUnitCost1";
            this.colUnitCost1.Visible = true;
            this.colUnitCost1.VisibleIndex = 8;
            this.colUnitCost1.Width = 112;
            // 
            // colTotalCost
            // 
            this.colTotalCost.AccessRoleIds = null;
            this.colTotalCost.AppearanceCell.Options.UseTextOptions = true;
            this.colTotalCost.AppearanceCell.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far;
            this.colTotalCost.ColumnWidthRate = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.colTotalCost.DisplayFormat.FormatString = "{0:n2}";
            this.colTotalCost.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Custom;
            this.colTotalCost.FieldName = "TotalCost";
            this.colTotalCost.IsVariableDisplayFormat = false;
            this.colTotalCost.Name = "colTotalCost";
            this.colTotalCost.OptionsColumn.AllowEdit = false;
            this.colTotalCost.Summary.AddRange(new DevExpress.XtraGrid.GridSummaryItem[] {
            new DevExpress.XtraGrid.GridColumnSummaryItem(DevExpress.Data.SummaryItemType.Sum, "TotalCost", "{0:n2}")});
            this.colTotalCost.Visible = true;
            this.colTotalCost.VisibleIndex = 9;
            this.colTotalCost.Width = 112;
            // 
            // colTotalCostTaxExcluded
            // 
            this.colTotalCostTaxExcluded.AccessRoleIds = null;
            this.colTotalCostTaxExcluded.AppearanceCell.Options.UseTextOptions = true;
            this.colTotalCostTaxExcluded.AppearanceCell.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far;
            this.colTotalCostTaxExcluded.ColumnWidthRate = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.colTotalCostTaxExcluded.DisplayFormat.FormatString = "{0:n2}";
            this.colTotalCostTaxExcluded.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Custom;
            this.colTotalCostTaxExcluded.FieldName = "TotalCostTaxExcluded";
            this.colTotalCostTaxExcluded.IsVariableDisplayFormat = false;
            this.colTotalCostTaxExcluded.Name = "colTotalCostTaxExcluded";
            this.colTotalCostTaxExcluded.OptionsColumn.AllowEdit = false;
            this.colTotalCostTaxExcluded.Summary.AddRange(new DevExpress.XtraGrid.GridSummaryItem[] {
            new DevExpress.XtraGrid.GridColumnSummaryItem(DevExpress.Data.SummaryItemType.Sum, "TotalCostTaxExcluded", "{0:n2}")});
            this.colTotalCostTaxExcluded.Visible = true;
            this.colTotalCostTaxExcluded.VisibleIndex = 16;
            this.colTotalCostTaxExcluded.Width = 118;
            // 
            // colTotalCostTaxIncluded
            // 
            this.colTotalCostTaxIncluded.AccessRoleIds = null;
            this.colTotalCostTaxIncluded.AppearanceCell.Options.UseTextOptions = true;
            this.colTotalCostTaxIncluded.AppearanceCell.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far;
            this.colTotalCostTaxIncluded.ColumnWidthRate = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.colTotalCostTaxIncluded.DisplayFormat.FormatString = "{0:n2}";
            this.colTotalCostTaxIncluded.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Custom;
            this.colTotalCostTaxIncluded.FieldName = "TotalCostTaxIncluded";
            this.colTotalCostTaxIncluded.IsVariableDisplayFormat = false;
            this.colTotalCostTaxIncluded.Name = "colTotalCostTaxIncluded";
            this.colTotalCostTaxIncluded.OptionsColumn.AllowEdit = false;
            this.colTotalCostTaxIncluded.Summary.AddRange(new DevExpress.XtraGrid.GridSummaryItem[] {
            new DevExpress.XtraGrid.GridColumnSummaryItem(DevExpress.Data.SummaryItemType.Sum, "TotalCostTaxIncluded", "{0:n2}")});
            this.colTotalCostTaxIncluded.Visible = true;
            this.colTotalCostTaxIncluded.VisibleIndex = 17;
            this.colTotalCostTaxIncluded.Width = 117;
            // 
            // colTotalPrice
            // 
            this.colTotalPrice.AccessRoleIds = null;
            this.colTotalPrice.AppearanceCell.Options.UseTextOptions = true;
            this.colTotalPrice.AppearanceCell.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far;
            this.colTotalPrice.ColumnWidthRate = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.colTotalPrice.DisplayFormat.FormatString = "{0:n2}";
            this.colTotalPrice.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Custom;
            this.colTotalPrice.FieldName = "TotalPrice";
            this.colTotalPrice.IsVariableDisplayFormat = false;
            this.colTotalPrice.Name = "colTotalPrice";
            this.colTotalPrice.OptionsColumn.AllowEdit = false;
            this.colTotalPrice.Summary.AddRange(new DevExpress.XtraGrid.GridSummaryItem[] {
            new DevExpress.XtraGrid.GridColumnSummaryItem(DevExpress.Data.SummaryItemType.Sum, "TotalPrice", "{0:n2}")});
            this.colTotalPrice.Visible = true;
            this.colTotalPrice.VisibleIndex = 14;
            this.colTotalPrice.Width = 112;
            // 
            // colTotalPriceTaxExcluded
            // 
            this.colTotalPriceTaxExcluded.AccessRoleIds = null;
            this.colTotalPriceTaxExcluded.AppearanceCell.Options.UseTextOptions = true;
            this.colTotalPriceTaxExcluded.AppearanceCell.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far;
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
            this.colTotalPriceTaxExcluded.OptionsColumn.AllowEdit = false;
            this.colTotalPriceTaxExcluded.Summary.AddRange(new DevExpress.XtraGrid.GridSummaryItem[] {
            new DevExpress.XtraGrid.GridColumnSummaryItem(DevExpress.Data.SummaryItemType.Sum, "TotalPriceTaxExcluded", "{0:n2}")});
            this.colTotalPriceTaxExcluded.Visible = true;
            this.colTotalPriceTaxExcluded.VisibleIndex = 18;
            this.colTotalPriceTaxExcluded.Width = 102;
            // 
            // colTotalPriceTaxIncluded
            // 
            this.colTotalPriceTaxIncluded.AccessRoleIds = null;
            this.colTotalPriceTaxIncluded.AppearanceCell.Options.UseTextOptions = true;
            this.colTotalPriceTaxIncluded.AppearanceCell.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far;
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
            this.colTotalPriceTaxIncluded.OptionsColumn.AllowEdit = false;
            this.colTotalPriceTaxIncluded.Summary.AddRange(new DevExpress.XtraGrid.GridSummaryItem[] {
            new DevExpress.XtraGrid.GridColumnSummaryItem(DevExpress.Data.SummaryItemType.Sum, "TotalPriceTaxIncluded", "{0:n2}")});
            this.colTotalPriceTaxIncluded.Visible = true;
            this.colTotalPriceTaxIncluded.VisibleIndex = 19;
            this.colTotalPriceTaxIncluded.Width = 112;
            // 
            // colUnitCostIsTaxIncluded
            // 
            this.colUnitCostIsTaxIncluded.AccessRoleIds = null;
            this.colUnitCostIsTaxIncluded.ColumnWidthRate = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.colUnitCostIsTaxIncluded.DisplayFormat.FormatString = "{0:n2}";
            this.colUnitCostIsTaxIncluded.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Custom;
            this.colUnitCostIsTaxIncluded.FieldName = "UnitCostIsTaxIncluded";
            this.colUnitCostIsTaxIncluded.IsVariableDisplayFormat = false;
            this.colUnitCostIsTaxIncluded.Name = "colUnitCostIsTaxIncluded";
            this.colUnitCostIsTaxIncluded.Width = 112;
            // 
            // colUnitCostTaxExcluded
            // 
            this.colUnitCostTaxExcluded.AccessRoleIds = null;
            this.colUnitCostTaxExcluded.AppearanceCell.Options.UseTextOptions = true;
            this.colUnitCostTaxExcluded.AppearanceCell.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far;
            this.colUnitCostTaxExcluded.ColumnWidthRate = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.colUnitCostTaxExcluded.DisplayFormat.FormatString = "{0:n2}";
            this.colUnitCostTaxExcluded.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Custom;
            this.colUnitCostTaxExcluded.FieldName = "UnitCostTaxExcluded";
            this.colUnitCostTaxExcluded.IsVariableDisplayFormat = false;
            this.colUnitCostTaxExcluded.Name = "colUnitCostTaxExcluded";
            this.colUnitCostTaxExcluded.Visible = true;
            this.colUnitCostTaxExcluded.VisibleIndex = 20;
            this.colUnitCostTaxExcluded.Width = 112;
            // 
            // colUnitCostTaxIncluded
            // 
            this.colUnitCostTaxIncluded.AccessRoleIds = null;
            this.colUnitCostTaxIncluded.AppearanceCell.Options.UseTextOptions = true;
            this.colUnitCostTaxIncluded.AppearanceCell.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far;
            this.colUnitCostTaxIncluded.ColumnWidthRate = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.colUnitCostTaxIncluded.DisplayFormat.FormatString = "{0:n2}";
            this.colUnitCostTaxIncluded.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Custom;
            this.colUnitCostTaxIncluded.FieldName = "UnitCostTaxIncluded";
            this.colUnitCostTaxIncluded.IsVariableDisplayFormat = false;
            this.colUnitCostTaxIncluded.Name = "colUnitCostTaxIncluded";
            this.colUnitCostTaxIncluded.Visible = true;
            this.colUnitCostTaxIncluded.VisibleIndex = 21;
            this.colUnitCostTaxIncluded.Width = 112;
            // 
            // colUnitPriceTaxIncluded
            // 
            this.colUnitPriceTaxIncluded.AccessRoleIds = null;
            this.colUnitPriceTaxIncluded.AppearanceCell.Options.UseTextOptions = true;
            this.colUnitPriceTaxIncluded.AppearanceCell.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far;
            this.colUnitPriceTaxIncluded.ColumnWidthRate = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.colUnitPriceTaxIncluded.DisplayFormat.FormatString = "{0:n2}";
            this.colUnitPriceTaxIncluded.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Custom;
            this.colUnitPriceTaxIncluded.FieldName = "UnitPriceTaxIncluded";
            this.colUnitPriceTaxIncluded.IsVariableDisplayFormat = false;
            this.colUnitPriceTaxIncluded.Name = "colUnitPriceTaxIncluded";
            this.colUnitPriceTaxIncluded.Visible = true;
            this.colUnitPriceTaxIncluded.VisibleIndex = 22;
            this.colUnitPriceTaxIncluded.Width = 112;
            // 
            // colUnitPriceTaxExcluded
            // 
            this.colUnitPriceTaxExcluded.AccessRoleIds = null;
            this.colUnitPriceTaxExcluded.AppearanceCell.Options.UseTextOptions = true;
            this.colUnitPriceTaxExcluded.AppearanceCell.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far;
            this.colUnitPriceTaxExcluded.ColumnWidthRate = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.colUnitPriceTaxExcluded.DisplayFormat.FormatString = "{0:n2}";
            this.colUnitPriceTaxExcluded.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Custom;
            this.colUnitPriceTaxExcluded.FieldName = "UnitPriceTaxExcluded";
            this.colUnitPriceTaxExcluded.IsVariableDisplayFormat = false;
            this.colUnitPriceTaxExcluded.Name = "colUnitPriceTaxExcluded";
            this.colUnitPriceTaxExcluded.Visible = true;
            this.colUnitPriceTaxExcluded.VisibleIndex = 23;
            this.colUnitPriceTaxExcluded.Width = 112;
            // 
            // colUnitPriceIsTaxIncluded
            // 
            this.colUnitPriceIsTaxIncluded.AccessRoleIds = null;
            this.colUnitPriceIsTaxIncluded.Caption = "U/P w/ Tax?";
            this.colUnitPriceIsTaxIncluded.ColumnEdit = this.repositoryItemCheckEditUnitPriceIsTaxIncluded;
            this.colUnitPriceIsTaxIncluded.ColumnWidthRate = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.colUnitPriceIsTaxIncluded.DisplayFormat.FormatString = "{0:n2}";
            this.colUnitPriceIsTaxIncluded.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Custom;
            this.colUnitPriceIsTaxIncluded.FieldName = "UnitPriceIsTaxIncluded";
            this.colUnitPriceIsTaxIncluded.IsVariableDisplayFormat = false;
            this.colUnitPriceIsTaxIncluded.Name = "colUnitPriceIsTaxIncluded";
            this.colUnitPriceIsTaxIncluded.Visible = true;
            this.colUnitPriceIsTaxIncluded.VisibleIndex = 12;
            this.colUnitPriceIsTaxIncluded.Width = 112;
            // 
            // repositoryItemCheckEditUnitPriceIsTaxIncluded
            // 
            this.repositoryItemCheckEditUnitPriceIsTaxIncluded.AutoHeight = false;
            this.repositoryItemCheckEditUnitPriceIsTaxIncluded.Name = "repositoryItemCheckEditUnitPriceIsTaxIncluded";
            this.repositoryItemCheckEditUnitPriceIsTaxIncluded.CheckStateChanged += new System.EventHandler(this.repositoryItemCheckEditUnitPriceIsTaxIncluded_CheckStateChanged);
            // 
            // colVAT_InputAmount
            // 
            this.colVAT_InputAmount.AccessRoleIds = null;
            this.colVAT_InputAmount.AppearanceCell.Options.UseTextOptions = true;
            this.colVAT_InputAmount.AppearanceCell.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far;
            this.colVAT_InputAmount.ColumnWidthRate = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.colVAT_InputAmount.DisplayFormat.FormatString = "{0:n2}";
            this.colVAT_InputAmount.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Custom;
            this.colVAT_InputAmount.FieldName = "VAT_InputAmount";
            this.colVAT_InputAmount.IsVariableDisplayFormat = false;
            this.colVAT_InputAmount.Name = "colVAT_InputAmount";
            this.colVAT_InputAmount.Summary.AddRange(new DevExpress.XtraGrid.GridSummaryItem[] {
            new DevExpress.XtraGrid.GridColumnSummaryItem(DevExpress.Data.SummaryItemType.Sum, "VAT_InputAmount", "{0:n2}")});
            this.colVAT_InputAmount.Visible = true;
            this.colVAT_InputAmount.VisibleIndex = 24;
            this.colVAT_InputAmount.Width = 112;
            // 
            // colVAT_OutputAmount
            // 
            this.colVAT_OutputAmount.AccessRoleIds = null;
            this.colVAT_OutputAmount.AppearanceCell.Options.UseTextOptions = true;
            this.colVAT_OutputAmount.AppearanceCell.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far;
            this.colVAT_OutputAmount.ColumnWidthRate = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.colVAT_OutputAmount.DisplayFormat.FormatString = "{0:n2}";
            this.colVAT_OutputAmount.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Custom;
            this.colVAT_OutputAmount.FieldName = "VAT_OutputAmount";
            this.colVAT_OutputAmount.IsVariableDisplayFormat = false;
            this.colVAT_OutputAmount.Name = "colVAT_OutputAmount";
            this.colVAT_OutputAmount.Summary.AddRange(new DevExpress.XtraGrid.GridSummaryItem[] {
            new DevExpress.XtraGrid.GridColumnSummaryItem(DevExpress.Data.SummaryItemType.Sum, "VAT_OutputAmount", "{0:n2}")});
            this.colVAT_OutputAmount.Visible = true;
            this.colVAT_OutputAmount.VisibleIndex = 25;
            this.colVAT_OutputAmount.Width = 112;
            // 
            // colDiscount
            // 
            this.colDiscount.AccessRoleIds = null;
            this.colDiscount.AppearanceCell.Options.UseTextOptions = true;
            this.colDiscount.AppearanceCell.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far;
            this.colDiscount.ColumnWidthRate = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.colDiscount.DisplayFormat.FormatString = "{0:n2}";
            this.colDiscount.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Custom;
            this.colDiscount.FieldName = "Discount";
            this.colDiscount.IsVariableDisplayFormat = false;
            this.colDiscount.Name = "colDiscount";
            this.colDiscount.Visible = true;
            this.colDiscount.VisibleIndex = 26;
            // 
            // colCustomerDocReceivedDate
            // 
            this.colCustomerDocReceivedDate.AccessRoleIds = null;
            this.colCustomerDocReceivedDate.ColumnEdit = this.repositoryItemDateEditDocReceivedDate;
            this.colCustomerDocReceivedDate.ColumnWidthRate = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.colCustomerDocReceivedDate.FieldName = "CustomerDocReceiptDate";
            this.colCustomerDocReceivedDate.IsVariableDisplayFormat = false;
            this.colCustomerDocReceivedDate.Name = "colCustomerDocReceivedDate";
            this.colCustomerDocReceivedDate.Visible = true;
            this.colCustomerDocReceivedDate.VisibleIndex = 27;
            // 
            // repositoryItemDateEditDocReceivedDate
            // 
            this.repositoryItemDateEditDocReceivedDate.AutoHeight = false;
            this.repositoryItemDateEditDocReceivedDate.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.repositoryItemDateEditDocReceivedDate.CalendarTimeProperties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.repositoryItemDateEditDocReceivedDate.Name = "repositoryItemDateEditDocReceivedDate";
            // 
            // colCustomerId
            // 
            this.colCustomerId.AccessRoleIds = null;
            this.colCustomerId.Caption = "Customer";
            this.colCustomerId.ColumnEdit = this.repositoryItemSearchLookUpEditCustomer;
            this.colCustomerId.ColumnWidthRate = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.colCustomerId.FieldName = "CustomerId";
            this.colCustomerId.IsVariableDisplayFormat = false;
            this.colCustomerId.Name = "colCustomerId";
            this.colCustomerId.Visible = true;
            this.colCustomerId.VisibleIndex = 28;
            // 
            // repositoryItemSearchLookUpEditCustomer
            // 
            this.repositoryItemSearchLookUpEditCustomer.AutoHeight = false;
            this.repositoryItemSearchLookUpEditCustomer.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.repositoryItemSearchLookUpEditCustomer.DisplayMember = "CustomerName";
            this.repositoryItemSearchLookUpEditCustomer.Name = "repositoryItemSearchLookUpEditCustomer";
            this.repositoryItemSearchLookUpEditCustomer.NullText = "";
            this.repositoryItemSearchLookUpEditCustomer.PopupView = this.gridView3;
            this.repositoryItemSearchLookUpEditCustomer.ShowAddNewButton = true;
            this.repositoryItemSearchLookUpEditCustomer.ValueMember = "CustomerId";
            this.repositoryItemSearchLookUpEditCustomer.AddNewValue += new DevExpress.XtraEditors.Controls.AddNewValueEventHandler(this.repositoryItemSearchLookUpEditCustomer_AddNewValue);
            // 
            // gridView3
            // 
            this.gridView3.FocusRectStyle = DevExpress.XtraGrid.Views.Grid.DrawFocusRectStyle.RowFocus;
            this.gridView3.Name = "gridView3";
            this.gridView3.OptionsSelection.EnableAppearanceFocusedCell = false;
            this.gridView3.OptionsView.ShowGroupPanel = false;
            // 
            // colCustomerReferenceDoc
            // 
            this.colCustomerReferenceDoc.AccessRoleIds = null;
            this.colCustomerReferenceDoc.ColumnWidthRate = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.colCustomerReferenceDoc.FieldName = "CustomerReferenceDoc";
            this.colCustomerReferenceDoc.IsVariableDisplayFormat = false;
            this.colCustomerReferenceDoc.Name = "colCustomerReferenceDoc";
            this.colCustomerReferenceDoc.Visible = true;
            this.colCustomerReferenceDoc.VisibleIndex = 29;
            // 
            // colDeliveryLeadTime
            // 
            this.colDeliveryLeadTime.AccessRoleIds = null;
            this.colDeliveryLeadTime.ColumnEdit = this.repositoryItemSpinEdit1;
            this.colDeliveryLeadTime.ColumnWidthRate = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.colDeliveryLeadTime.FieldName = "DeliveryLeadTime";
            this.colDeliveryLeadTime.IsVariableDisplayFormat = false;
            this.colDeliveryLeadTime.Name = "colDeliveryLeadTime";
            this.colDeliveryLeadTime.Visible = true;
            this.colDeliveryLeadTime.VisibleIndex = 30;
            // 
            // repositoryItemSpinEdit1
            // 
            this.repositoryItemSpinEdit1.AutoHeight = false;
            this.repositoryItemSpinEdit1.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.repositoryItemSpinEdit1.Name = "repositoryItemSpinEdit1";
            // 
            // colProviderId
            // 
            this.colProviderId.AccessRoleIds = null;
            this.colProviderId.Caption = "Suggested Supplier";
            this.colProviderId.ColumnEdit = this.repositoryItemSearchLookUpEditProvider;
            this.colProviderId.ColumnWidthRate = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.colProviderId.FieldName = "ProviderId";
            this.colProviderId.IsVariableDisplayFormat = false;
            this.colProviderId.Name = "colProviderId";
            this.colProviderId.Visible = true;
            this.colProviderId.VisibleIndex = 31;
            // 
            // repositoryItemSearchLookUpEditProvider
            // 
            this.repositoryItemSearchLookUpEditProvider.AutoHeight = false;
            this.repositoryItemSearchLookUpEditProvider.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.repositoryItemSearchLookUpEditProvider.DisplayMember = "ProviderName";
            this.repositoryItemSearchLookUpEditProvider.Name = "repositoryItemSearchLookUpEditProvider";
            this.repositoryItemSearchLookUpEditProvider.NullText = "";
            this.repositoryItemSearchLookUpEditProvider.PopupView = this.gridView2;
            this.repositoryItemSearchLookUpEditProvider.ValueMember = "ProviderId";
            // 
            // gridView2
            // 
            this.gridView2.FocusRectStyle = DevExpress.XtraGrid.Views.Grid.DrawFocusRectStyle.RowFocus;
            this.gridView2.Name = "gridView2";
            this.gridView2.OptionsSelection.EnableAppearanceFocusedCell = false;
            this.gridView2.OptionsView.ShowGroupPanel = false;
            // 
            // colIsTaxIncluded
            // 
            this.colIsTaxIncluded.AccessRoleIds = null;
            this.colIsTaxIncluded.Caption = "Is Tax Included?";
            this.colIsTaxIncluded.ColumnEdit = this.repositoryItemCheckEditIsTaxIncluded;
            this.colIsTaxIncluded.ColumnWidthRate = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.colIsTaxIncluded.FieldName = "IsTaxIncluded";
            this.colIsTaxIncluded.IsVariableDisplayFormat = false;
            this.colIsTaxIncluded.MinWidth = 21;
            this.colIsTaxIncluded.Name = "colIsTaxIncluded";
            this.colIsTaxIncluded.Visible = true;
            this.colIsTaxIncluded.VisibleIndex = 10;
            this.colIsTaxIncluded.Width = 59;
            // 
            // repositoryItemCheckEditIsTaxIncluded
            // 
            this.repositoryItemCheckEditIsTaxIncluded.AutoHeight = false;
            this.repositoryItemCheckEditIsTaxIncluded.Name = "repositoryItemCheckEditIsTaxIncluded";
            this.repositoryItemCheckEditIsTaxIncluded.CheckStateChanged += new System.EventHandler(this.repositoryItemCheckEditIsTaxIncluded_CheckStateChanged);
            // 
            // colDeliveryPlace
            // 
            this.colDeliveryPlace.AccessRoleIds = null;
            this.colDeliveryPlace.ColumnWidthRate = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.colDeliveryPlace.FieldName = "DeliveryPlace";
            this.colDeliveryPlace.IsVariableDisplayFormat = false;
            this.colDeliveryPlace.MinWidth = 21;
            this.colDeliveryPlace.Name = "colDeliveryPlace";
            this.colDeliveryPlace.Visible = true;
            this.colDeliveryPlace.VisibleIndex = 32;
            this.colDeliveryPlace.Width = 81;
            // 
            // colIsSelected
            // 
            this.colIsSelected.AccessRoleIds = null;
            this.colIsSelected.ColumnWidthRate = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.colIsSelected.FieldName = "IsSelected";
            this.colIsSelected.IsVariableDisplayFormat = false;
            this.colIsSelected.MinWidth = 21;
            this.colIsSelected.Name = "colIsSelected";
            this.colIsSelected.Width = 81;
            // 
            // colWarehouseId
            // 
            this.colWarehouseId.AccessRoleIds = null;
            this.colWarehouseId.ColumnWidthRate = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.colWarehouseId.FieldName = "WarehouseId";
            this.colWarehouseId.IsVariableDisplayFormat = false;
            this.colWarehouseId.MinWidth = 21;
            this.colWarehouseId.Name = "colWarehouseId";
            this.colWarehouseId.Width = 81;
            // 
            // colStockViewId
            // 
            this.colStockViewId.AccessRoleIds = null;
            this.colStockViewId.ColumnWidthRate = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.colStockViewId.FieldName = "StockViewId";
            this.colStockViewId.IsVariableDisplayFormat = false;
            this.colStockViewId.MinWidth = 21;
            this.colStockViewId.Name = "colStockViewId";
            this.colStockViewId.Width = 81;
            // 
            // colPackageId1
            // 
            this.colPackageId1.AccessRoleIds = null;
            this.colPackageId1.ColumnWidthRate = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.colPackageId1.FieldName = "PackageId";
            this.colPackageId1.IsVariableDisplayFormat = false;
            this.colPackageId1.MinWidth = 21;
            this.colPackageId1.Name = "colPackageId1";
            this.colPackageId1.Width = 81;
            // 
            // colUnitPrice
            // 
            this.colUnitPrice.AccessRoleIds = null;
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
            this.colUnitPrice.VisibleIndex = 13;
            this.colUnitPrice.Width = 115;
            // 
            // colUnitPriceTax
            // 
            this.colUnitPriceTax.AccessRoleIds = null;
            this.colUnitPriceTax.ColumnWidthRate = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.colUnitPriceTax.DisplayFormat.FormatString = "{0:n2}";
            this.colUnitPriceTax.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Custom;
            this.colUnitPriceTax.FieldName = "UnitPriceTax";
            this.colUnitPriceTax.IsVariableDisplayFormat = false;
            this.colUnitPriceTax.Name = "colUnitPriceTax";
            this.colUnitPriceTax.Visible = true;
            this.colUnitPriceTax.VisibleIndex = 33;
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
            this.colRemarks.VisibleIndex = 34;
            // 
            // colIsZeroRated
            // 
            this.colIsZeroRated.AccessRoleIds = null;
            this.colIsZeroRated.Caption = "Is Zero Rate?";
            this.colIsZeroRated.ColumnEdit = this.repositoryItemCheckEditIsZeroRate;
            this.colIsZeroRated.ColumnWidthRate = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.colIsZeroRated.FieldName = "IsZeroRated";
            this.colIsZeroRated.IsVariableDisplayFormat = false;
            this.colIsZeroRated.Name = "colIsZeroRated";
            this.colIsZeroRated.Visible = true;
            this.colIsZeroRated.VisibleIndex = 11;
            // 
            // repositoryItemCheckEditIsZeroRate
            // 
            this.repositoryItemCheckEditIsZeroRate.AutoHeight = false;
            this.repositoryItemCheckEditIsZeroRate.Name = "repositoryItemCheckEditIsZeroRate";
            this.repositoryItemCheckEditIsZeroRate.CheckStateChanged += new System.EventHandler(this.repositoryItemCheckEditIsZeroRate_CheckStateChanged);
            // 
            // colCostCenterId
            // 
            this.colCostCenterId.AccessRoleIds = null;
            this.colCostCenterId.Caption = "CC#";
            this.colCostCenterId.ColumnEdit = this.repositoryItemMcSearchLookUpEditCostCenter;
            this.colCostCenterId.ColumnWidthRate = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.colCostCenterId.FieldName = "CostCenterId";
            this.colCostCenterId.FilterMode = DevExpress.XtraGrid.ColumnFilterMode.DisplayText;
            this.colCostCenterId.IsVariableDisplayFormat = false;
            this.colCostCenterId.Name = "colCostCenterId";
            this.colCostCenterId.ToolTip = "Cost Center ID#";
            this.colCostCenterId.Visible = true;
            this.colCostCenterId.VisibleIndex = 1;
            // 
            // repositoryItemMcSearchLookUpEditCostCenter
            // 
            this.repositoryItemMcSearchLookUpEditCostCenter.AutoHeight = false;
            this.repositoryItemMcSearchLookUpEditCostCenter.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.repositoryItemMcSearchLookUpEditCostCenter.DataSource = this.xpDataViewCostCenter;
            this.repositoryItemMcSearchLookUpEditCostCenter.DisplayMember = "CostCenterName";
            this.repositoryItemMcSearchLookUpEditCostCenter.Name = "repositoryItemMcSearchLookUpEditCostCenter";
            this.repositoryItemMcSearchLookUpEditCostCenter.NullText = "";
            this.repositoryItemMcSearchLookUpEditCostCenter.PopupView = this.repositoryItemMcSearchLookUpEditCostCenterView;
            this.repositoryItemMcSearchLookUpEditCostCenter.ValueMember = "CostCenterId";
            // 
            // xpDataViewCostCenter
            // 
            this.xpDataViewCostCenter.Properties.AddRange(new DevExpress.Xpo.DataViewProperty[] {
            new DevExpress.Xpo.DataViewProperty("CostCenterId", typeof(int)),
            new DevExpress.Xpo.DataViewProperty("CostCenterName", typeof(string))});
            this.xpDataViewCostCenter.session = null;
            this.xpDataViewCostCenter.ViewName = "CostCenterView";
            this.xpDataViewCostCenter.WhereClause = null;
            // 
            // repositoryItemMcSearchLookUpEditCostCenterView
            // 
            this.repositoryItemMcSearchLookUpEditCostCenterView.Appearance.HeaderPanel.TextOptions.Trimming = DevExpress.Utils.Trimming.Word;
            this.repositoryItemMcSearchLookUpEditCostCenterView.Appearance.HeaderPanel.TextOptions.WordWrap = DevExpress.Utils.WordWrap.Wrap;
            this.repositoryItemMcSearchLookUpEditCostCenterView.AppearancePrint.Row.Options.UseBorderColor = true;
            this.repositoryItemMcSearchLookUpEditCostCenterView.AppearancePrint.Row.TextOptions.WordWrap = DevExpress.Utils.WordWrap.Wrap;
            this.repositoryItemMcSearchLookUpEditCostCenterView.Columns.AddRange(new DevExpress.XtraGrid.Columns.GridColumn[] {
            this.mcGridColumn1,
            this.colCostCenterName});
            this.repositoryItemMcSearchLookUpEditCostCenterView.FocusRectStyle = DevExpress.XtraGrid.Views.Grid.DrawFocusRectStyle.RowFocus;
            this.repositoryItemMcSearchLookUpEditCostCenterView.GridViewVisibleWidth = 0;
            this.repositoryItemMcSearchLookUpEditCostCenterView.IsLandscape = false;
            this.repositoryItemMcSearchLookUpEditCostCenterView.IsLayoutChanged = false;
            this.repositoryItemMcSearchLookUpEditCostCenterView.Name = "repositoryItemMcSearchLookUpEditCostCenterView";
            this.repositoryItemMcSearchLookUpEditCostCenterView.OptionsBehavior.AutoExpandAllGroups = true;
            this.repositoryItemMcSearchLookUpEditCostCenterView.OptionsLayout.Columns.StoreAppearance = true;
            this.repositoryItemMcSearchLookUpEditCostCenterView.OptionsLayout.StoreAllOptions = true;
            this.repositoryItemMcSearchLookUpEditCostCenterView.OptionsLayout.StoreAppearance = true;
            this.repositoryItemMcSearchLookUpEditCostCenterView.OptionsLayout.StoreFormatRules = true;
            this.repositoryItemMcSearchLookUpEditCostCenterView.OptionsMenu.EnableGroupRowMenu = true;
            this.repositoryItemMcSearchLookUpEditCostCenterView.OptionsMenu.ShowConditionalFormattingItem = true;
            this.repositoryItemMcSearchLookUpEditCostCenterView.OptionsMenu.ShowFooterItem = true;
            this.repositoryItemMcSearchLookUpEditCostCenterView.OptionsMenu.ShowGroupSummaryEditorItem = true;
            this.repositoryItemMcSearchLookUpEditCostCenterView.OptionsPrint.AutoWidth = false;
            this.repositoryItemMcSearchLookUpEditCostCenterView.OptionsSelection.EnableAppearanceFocusedCell = false;
            this.repositoryItemMcSearchLookUpEditCostCenterView.OptionsView.ColumnAutoWidth = false;
            this.repositoryItemMcSearchLookUpEditCostCenterView.OptionsView.ColumnHeaderAutoHeight = DevExpress.Utils.DefaultBoolean.True;
            this.repositoryItemMcSearchLookUpEditCostCenterView.OptionsView.RowAutoHeight = true;
            this.repositoryItemMcSearchLookUpEditCostCenterView.OptionsView.ShowFooter = true;
            this.repositoryItemMcSearchLookUpEditCostCenterView.OptionsView.ShowGroupedColumns = true;
            this.repositoryItemMcSearchLookUpEditCostCenterView.OptionsView.ShowGroupPanel = false;
            this.repositoryItemMcSearchLookUpEditCostCenterView.ParentFormName = null;
            this.repositoryItemMcSearchLookUpEditCostCenterView.ReportName = null;
            this.repositoryItemMcSearchLookUpEditCostCenterView.session = null;
            this.repositoryItemMcSearchLookUpEditCostCenterView.SourceViewName = null;
            this.repositoryItemMcSearchLookUpEditCostCenterView.ViewSubTitle = null;
            this.repositoryItemMcSearchLookUpEditCostCenterView.ViewTitle = null;
            this.repositoryItemMcSearchLookUpEditCostCenterView.XMLGridLayoutPath = null;
            // 
            // mcGridColumn1
            // 
            this.mcGridColumn1.AccessRoleIds = null;
            this.mcGridColumn1.ColumnWidthRate = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.mcGridColumn1.FieldName = "CostCenterId";
            this.mcGridColumn1.IsVariableDisplayFormat = false;
            this.mcGridColumn1.Name = "mcGridColumn1";
            this.mcGridColumn1.Visible = true;
            this.mcGridColumn1.VisibleIndex = 1;
            // 
            // colCostCenterName
            // 
            this.colCostCenterName.AccessRoleIds = null;
            this.colCostCenterName.ColumnWidthRate = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.colCostCenterName.FieldName = "CostCenterName";
            this.colCostCenterName.IsVariableDisplayFormat = false;
            this.colCostCenterName.Name = "colCostCenterName";
            this.colCostCenterName.Visible = true;
            this.colCostCenterName.VisibleIndex = 0;
            this.colCostCenterName.Width = 496;
            // 
            // repositoryItemLookUpEdit1
            // 
            this.repositoryItemLookUpEdit1.Appearance.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.repositoryItemLookUpEdit1.Appearance.Options.UseFont = true;
            this.repositoryItemLookUpEdit1.AppearanceDropDown.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.repositoryItemLookUpEdit1.AppearanceDropDown.Options.UseFont = true;
            this.repositoryItemLookUpEdit1.AppearanceDropDownHeader.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.repositoryItemLookUpEdit1.AppearanceDropDownHeader.Options.UseFont = true;
            this.repositoryItemLookUpEdit1.AutoHeight = false;
            this.repositoryItemLookUpEdit1.BestFitMode = DevExpress.XtraEditors.Controls.BestFitMode.BestFit;
            this.repositoryItemLookUpEdit1.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.repositoryItemLookUpEdit1.Columns.AddRange(new DevExpress.XtraEditors.Controls.LookUpColumnInfo[] {
            new DevExpress.XtraEditors.Controls.LookUpColumnInfo("StockId", "Stock Id", 81, DevExpress.Utils.FormatType.Numeric, "", false, DevExpress.Utils.HorzAlignment.Far, DevExpress.Data.ColumnSortOrder.None, DevExpress.Utils.DefaultBoolean.Default),
            new DevExpress.XtraEditors.Controls.LookUpColumnInfo("Description", "Description", 89, DevExpress.Utils.FormatType.None, "", true, DevExpress.Utils.HorzAlignment.Near, DevExpress.Data.ColumnSortOrder.None, DevExpress.Utils.DefaultBoolean.Default),
            new DevExpress.XtraEditors.Controls.LookUpColumnInfo("UnitOfMeasure", "Unit Of Measure", 124, DevExpress.Utils.FormatType.None, "", true, DevExpress.Utils.HorzAlignment.Near, DevExpress.Data.ColumnSortOrder.None, DevExpress.Utils.DefaultBoolean.Default)});
            this.repositoryItemLookUpEdit1.DataSource = this.stockViewByDescriptionBindingSource;
            this.repositoryItemLookUpEdit1.DisplayMember = "Description";
            this.repositoryItemLookUpEdit1.DropDownRows = 15;
            this.repositoryItemLookUpEdit1.Name = "repositoryItemLookUpEdit1";
            this.repositoryItemLookUpEdit1.NullText = "";
            this.repositoryItemLookUpEdit1.ValidateOnEnterKey = true;
            this.repositoryItemLookUpEdit1.ValueMember = "StockId";
            // 
            // stockViewByDescriptionBindingSource
            // 
            this.stockViewByDescriptionBindingSource.DataMember = "StockViewByDescription";
            this.stockViewByDescriptionBindingSource.DataSource = this.enterpriseDataset;
            // 
            // repositoryItemCalcEditUnitCost
            // 
            this.repositoryItemCalcEditUnitCost.AutoHeight = false;
            this.repositoryItemCalcEditUnitCost.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.repositoryItemCalcEditUnitCost.DisplayFormat.FormatString = "{0:n2}";
            this.repositoryItemCalcEditUnitCost.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Custom;
            this.repositoryItemCalcEditUnitCost.EditFormat.FormatString = "{0:n2}";
            this.repositoryItemCalcEditUnitCost.EditFormat.FormatType = DevExpress.Utils.FormatType.Custom;
            this.repositoryItemCalcEditUnitCost.Name = "repositoryItemCalcEditUnitCost";
            // 
            // repositoryItemLookUpEditPackageType
            // 
            this.repositoryItemLookUpEditPackageType.AutoHeight = false;
            this.repositoryItemLookUpEditPackageType.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.repositoryItemLookUpEditPackageType.Columns.AddRange(new DevExpress.XtraEditors.Controls.LookUpColumnInfo[] {
            new DevExpress.XtraEditors.Controls.LookUpColumnInfo("StockPackageType", "Stock Package Type", 119, DevExpress.Utils.FormatType.None, "", true, DevExpress.Utils.HorzAlignment.Near, DevExpress.Data.ColumnSortOrder.None, DevExpress.Utils.DefaultBoolean.Default)});
            this.repositoryItemLookUpEditPackageType.DisplayMember = "StockPackageType";
            this.repositoryItemLookUpEditPackageType.Name = "repositoryItemLookUpEditPackageType";
            this.repositoryItemLookUpEditPackageType.NullText = "";
            this.repositoryItemLookUpEditPackageType.ValueMember = "StockPackageType";
            // 
            // repositoryItemLookUpEditPackage
            // 
            this.repositoryItemLookUpEditPackage.AutoHeight = false;
            this.repositoryItemLookUpEditPackage.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.repositoryItemLookUpEditPackage.Columns.AddRange(new DevExpress.XtraEditors.Controls.LookUpColumnInfo[] {
            new DevExpress.XtraEditors.Controls.LookUpColumnInfo("NumberOfContents", "Number Of Contents", 109, DevExpress.Utils.FormatType.None, "", true, DevExpress.Utils.HorzAlignment.Near, DevExpress.Data.ColumnSortOrder.None, DevExpress.Utils.DefaultBoolean.Default)});
            this.repositoryItemLookUpEditPackage.DisplayMember = "NumberOfContents";
            this.repositoryItemLookUpEditPackage.Name = "repositoryItemLookUpEditPackage";
            this.repositoryItemLookUpEditPackage.NullText = "";
            this.repositoryItemLookUpEditPackage.ValueMember = "PackageId";
            // 
            // repositoryItemCheckEdit1
            // 
            this.repositoryItemCheckEdit1.AutoHeight = false;
            this.repositoryItemCheckEdit1.Name = "repositoryItemCheckEdit1";
            this.repositoryItemCheckEdit1.CheckStateChanged += new System.EventHandler(this.repositoryItemCheckEdit1_CheckStateChanged);
            // 
            // repositoryItemLookUpEditWarehouse
            // 
            this.repositoryItemLookUpEditWarehouse.AutoHeight = false;
            this.repositoryItemLookUpEditWarehouse.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.repositoryItemLookUpEditWarehouse.Columns.AddRange(new DevExpress.XtraEditors.Controls.LookUpColumnInfo[] {
            new DevExpress.XtraEditors.Controls.LookUpColumnInfo("Location", "Location", 50, DevExpress.Utils.FormatType.None, "", true, DevExpress.Utils.HorzAlignment.Near, DevExpress.Data.ColumnSortOrder.None, DevExpress.Utils.DefaultBoolean.Default)});
            this.repositoryItemLookUpEditWarehouse.DisplayMember = "Location";
            this.repositoryItemLookUpEditWarehouse.Name = "repositoryItemLookUpEditWarehouse";
            this.repositoryItemLookUpEditWarehouse.NullText = "";
            this.repositoryItemLookUpEditWarehouse.ValueMember = "WarehouseID";
            // 
            // repositoryItemLookUpEditInvLookUp
            // 
            this.repositoryItemLookUpEditInvLookUp.AppearanceDropDown.Font = new System.Drawing.Font("Tahoma", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.repositoryItemLookUpEditInvLookUp.AppearanceDropDown.Options.UseFont = true;
            this.repositoryItemLookUpEditInvLookUp.AppearanceDropDownHeader.Font = new System.Drawing.Font("Tahoma", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.repositoryItemLookUpEditInvLookUp.AppearanceDropDownHeader.Options.UseFont = true;
            this.repositoryItemLookUpEditInvLookUp.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.repositoryItemLookUpEditInvLookUp.Columns.AddRange(new DevExpress.XtraEditors.Controls.LookUpColumnInfo[] {
            new DevExpress.XtraEditors.Controls.LookUpColumnInfo("Description", "Description", 200, DevExpress.Utils.FormatType.None, "", true, DevExpress.Utils.HorzAlignment.Near, DevExpress.Data.ColumnSortOrder.None, DevExpress.Utils.DefaultBoolean.Default),
            new DevExpress.XtraEditors.Controls.LookUpColumnInfo("StockId", "Stock Id", 49, DevExpress.Utils.FormatType.Numeric, "", false, DevExpress.Utils.HorzAlignment.Far, DevExpress.Data.ColumnSortOrder.None, DevExpress.Utils.DefaultBoolean.Default)});
            this.repositoryItemLookUpEditInvLookUp.DataSource = this.stockViewByDescriptionBindingSource;
            this.repositoryItemLookUpEditInvLookUp.DisplayMember = "Description";
            this.repositoryItemLookUpEditInvLookUp.DropDownRows = 25;
            this.repositoryItemLookUpEditInvLookUp.Name = "repositoryItemLookUpEditInvLookUp";
            this.repositoryItemLookUpEditInvLookUp.NullText = "";
            this.repositoryItemLookUpEditInvLookUp.ValueMember = "StockInventoryId";
            // 
            // repositoryItemCalcEdit1
            // 
            this.repositoryItemCalcEdit1.AutoHeight = false;
            this.repositoryItemCalcEdit1.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.repositoryItemCalcEdit1.DisplayFormat.FormatString = "{0:n2}";
            this.repositoryItemCalcEdit1.EditFormat.FormatString = "{0:n2}";
            this.repositoryItemCalcEdit1.EditFormat.FormatType = DevExpress.Utils.FormatType.Custom;
            this.repositoryItemCalcEdit1.Name = "repositoryItemCalcEdit1";
            // 
            // repositoryItemLookUpEditStockGenDesc
            // 
            this.repositoryItemLookUpEditStockGenDesc.Appearance.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.repositoryItemLookUpEditStockGenDesc.Appearance.Options.UseFont = true;
            this.repositoryItemLookUpEditStockGenDesc.AppearanceDropDown.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.repositoryItemLookUpEditStockGenDesc.AppearanceDropDown.Options.UseFont = true;
            this.repositoryItemLookUpEditStockGenDesc.AppearanceDropDownHeader.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.repositoryItemLookUpEditStockGenDesc.AppearanceDropDownHeader.Options.UseFont = true;
            this.repositoryItemLookUpEditStockGenDesc.AutoHeight = false;
            this.repositoryItemLookUpEditStockGenDesc.BestFitMode = DevExpress.XtraEditors.Controls.BestFitMode.BestFitResizePopup;
            this.repositoryItemLookUpEditStockGenDesc.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.repositoryItemLookUpEditStockGenDesc.Columns.AddRange(new DevExpress.XtraEditors.Controls.LookUpColumnInfo[] {
            new DevExpress.XtraEditors.Controls.LookUpColumnInfo("StockGenericDescriptionId", "Stock Generic Description Id", 223, DevExpress.Utils.FormatType.Numeric, "", false, DevExpress.Utils.HorzAlignment.Far, DevExpress.Data.ColumnSortOrder.None, DevExpress.Utils.DefaultBoolean.Default),
            new DevExpress.XtraEditors.Controls.LookUpColumnInfo("StockGenericDescription", "Stock Generic Description", 190, DevExpress.Utils.FormatType.None, "", true, DevExpress.Utils.HorzAlignment.Near, DevExpress.Data.ColumnSortOrder.None, DevExpress.Utils.DefaultBoolean.Default)});
            this.repositoryItemLookUpEditStockGenDesc.DataSource = this.stockGenericDescriptionViewBindingSource;
            this.repositoryItemLookUpEditStockGenDesc.DisplayMember = "StockGenericDescription";
            this.repositoryItemLookUpEditStockGenDesc.Name = "repositoryItemLookUpEditStockGenDesc";
            this.repositoryItemLookUpEditStockGenDesc.NullText = "";
            this.repositoryItemLookUpEditStockGenDesc.ValueMember = "StockGenericDescriptionId";
            // 
            // stockGenericDescriptionViewBindingSource
            // 
            this.stockGenericDescriptionViewBindingSource.DataMember = "StockGenericDescriptionView";
            this.stockGenericDescriptionViewBindingSource.DataSource = this.enterpriseDataset;
            this.stockGenericDescriptionViewBindingSource.Sort = "";
            // 
            // repositoryItemMemoExEdit1
            // 
            this.repositoryItemMemoExEdit1.AutoHeight = false;
            this.repositoryItemMemoExEdit1.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.repositoryItemMemoExEdit1.Name = "repositoryItemMemoExEdit1";
            this.repositoryItemMemoExEdit1.ReadOnly = true;
            // 
            // repositoryItemMemoEditStockGenericDescription
            // 
            this.repositoryItemMemoEditStockGenericDescription.Name = "repositoryItemMemoEditStockGenericDescription";
            // 
            // stockViewByDescriptionTableAdapter
            // 
            this.stockViewByDescriptionTableAdapter.ClearBeforeFill = true;
            // 
            // stockGenericDescriptionViewTableAdapter
            // 
            this.stockGenericDescriptionViewTableAdapter.ClearBeforeFill = true;
            // 
            // measurementUnitTableAdapter
            // 
            this.measurementUnitTableAdapter.ClearBeforeFill = true;
            // 
            // bindingSourcePRDetailView
            // 
            this.bindingSourcePRDetailView.DataMember = "PRStockDetailsByGenericDescriptionView";
            this.bindingSourcePRDetailView.DataSource = this.enterpriseDataset;
            // 
            // pRStockDetailsViewTableAdapter
            // 
            this.pRStockDetailsViewTableAdapter.ClearBeforeFill = true;
            // 
            // pRStockDetailsByGenericDescriptionViewTableAdapter
            // 
            this.pRStockDetailsByGenericDescriptionViewTableAdapter.ClearBeforeFill = true;
            // 
            // packageTableAdapter
            // 
            this.packageTableAdapter.ClearBeforeFill = true;
            // 
            // mcSearcLookUpEditCostCenter1View
            // 
            this.mcSearcLookUpEditCostCenter1View.GridViewVisibleWidth = 0;
            this.mcSearcLookUpEditCostCenter1View.IsLandscape = false;
            this.mcSearcLookUpEditCostCenter1View.IsLayoutChanged = false;
            this.mcSearcLookUpEditCostCenter1View.Name = "mcSearcLookUpEditCostCenter1View";
            this.mcSearcLookUpEditCostCenter1View.ParentFormName = null;
            this.mcSearcLookUpEditCostCenter1View.ReportName = null;
            this.mcSearcLookUpEditCostCenter1View.session = null;
            this.mcSearcLookUpEditCostCenter1View.SourceViewName = null;
            this.mcSearcLookUpEditCostCenter1View.ViewSubTitle = null;
            this.mcSearcLookUpEditCostCenter1View.ViewTitle = null;
            this.mcSearcLookUpEditCostCenter1View.XMLGridLayoutPath = null;
            // 
            // xctlPRDetail
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.gridControl1);
            this.Name = "xctlPRDetail";
            this.Size = new System.Drawing.Size(1414, 480);
            this.Load += new System.EventHandler(this.xctlPRDetail_Load);
            ((System.ComponentModel.ISupportInitialize)(this.stockTransactionDetailBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.enterpriseDataset)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.stockInventoryLookUpBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridControl1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridView1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.repositoryItemSearchLookUpEditGenericDescription)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.xpDataViewGenericStocks)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridViewLookUp)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.repositoryItemMemoEdit2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.repositoryItemLookUpEditUoM)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.measurementUnitBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.repositoryItemCalcEditQty)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.repositoryItemMemoEdit1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.repositoryItemSearchLookUpEditInventory)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.xpDataViewStockInventoryLookup)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.repositoryItemSearchLookUpEdit1View)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.repositoryItemSearchLookUpEditStockId)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.xpDataViewStockViewbyDescription)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.repositoryItemSearchLookUpEdit2View)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.repositoryItemCheckEditUnitPriceIsTaxIncluded)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.repositoryItemDateEditDocReceivedDate.CalendarTimeProperties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.repositoryItemDateEditDocReceivedDate)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.repositoryItemSearchLookUpEditCustomer)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridView3)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.repositoryItemSpinEdit1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.repositoryItemSearchLookUpEditProvider)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridView2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.repositoryItemCheckEditIsTaxIncluded)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.repositoryItemCheckEditIsZeroRate)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.repositoryItemMcSearchLookUpEditCostCenter)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.xpDataViewCostCenter)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.repositoryItemMcSearchLookUpEditCostCenterView)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.repositoryItemLookUpEdit1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.stockViewByDescriptionBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.repositoryItemCalcEditUnitCost)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.repositoryItemLookUpEditPackageType)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.repositoryItemLookUpEditPackage)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.repositoryItemCheckEdit1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.repositoryItemLookUpEditWarehouse)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.repositoryItemLookUpEditInvLookUp)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.repositoryItemCalcEdit1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.repositoryItemLookUpEditStockGenDesc)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.stockGenericDescriptionViewBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.repositoryItemMemoExEdit1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.repositoryItemMemoEditStockGenericDescription)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.bindingSourcePRDetailView)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.packageTypeBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.packageBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.behaviorManager1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.mcSearcLookUpEditCostCenter1View)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        public System.Windows.Forms.BindingSource stockTransactionDetailBindingSource;
        public System.Windows.Forms.BindingSource stockInventoryLookUpBindingSource;
        public Enterprise.Controls.EnterpriseDatasetTableAdapters.StockInventoryLookUpTableAdapter stockInventoryLookUpTableAdapter;
        public EnterpriseDataset enterpriseDataset;
        public McGridControl gridControl1;
        private McGridView gridView1;
        private DevExpress.XtraEditors.Repository.RepositoryItemLookUpEdit repositoryItemLookUpEdit1;
        private DevExpress.XtraEditors.Repository.RepositoryItemLookUpEdit repositoryItemLookUpEditPackageType;
        private DevExpress.XtraEditors.Repository.RepositoryItemLookUpEdit repositoryItemLookUpEditPackage;
        private DevExpress.XtraEditors.Repository.RepositoryItemCalcEdit repositoryItemCalcEditQty;
        private DevExpress.XtraEditors.Repository.RepositoryItemCalcEdit repositoryItemCalcEditUnitCost;
        private DevExpress.XtraEditors.Repository.RepositoryItemLookUpEdit repositoryItemLookUpEditWarehouse;
        private DevExpress.XtraEditors.Repository.RepositoryItemCheckEdit repositoryItemCheckEdit1;
        private DevExpress.XtraEditors.Repository.RepositoryItemLookUpEdit repositoryItemLookUpEditInvLookUp;
        private DevExpress.XtraEditors.Repository.RepositoryItemCalcEdit repositoryItemCalcEdit1;
        private System.Windows.Forms.BindingSource stockViewByDescriptionBindingSource;
        private EnterpriseDatasetTableAdapters.StockViewByDescriptionTableAdapter stockViewByDescriptionTableAdapter;
        private DevExpress.XtraEditors.Repository.RepositoryItemLookUpEdit repositoryItemLookUpEditStockGenDesc;
        private DevExpress.XtraEditors.Repository.RepositoryItemLookUpEdit repositoryItemLookUpEditUoM;
        private System.Windows.Forms.BindingSource stockGenericDescriptionViewBindingSource;
        private EnterpriseDatasetTableAdapters.StockGenericDescriptionViewTableAdapter stockGenericDescriptionViewTableAdapter;
        private System.Windows.Forms.BindingSource measurementUnitBindingSource;
        private EnterpriseDatasetTableAdapters.MeasurementUnitTableAdapter measurementUnitTableAdapter;
        private McGridColumn colOrderNumber;
        private McGridColumn colUnitOfMeasure;
        private McGridColumn colQuantity;
        private McGridColumn colStockGenericDescriptionId;
        private DevExpress.XtraEditors.Repository.RepositoryItemSearchLookUpEdit repositoryItemSearchLookUpEditGenericDescription;
        private DevExpress.Xpo.XPDataView xpDataViewGenericStocks;
        private DevExpress.XtraGrid.Views.Grid.GridView gridViewLookUp;
        private System.Windows.Forms.BindingSource bindingSourcePRDetailView;
        private EnterpriseDatasetTableAdapters.PRStockDetailsViewTableAdapter pRStockDetailsViewTableAdapter;
        private EnterpriseDatasetTableAdapters.PRStockDetailsByGenericDescriptionViewTableAdapter pRStockDetailsByGenericDescriptionViewTableAdapter;
        private McGridColumn colStockGenericDescription;
        private McGridColumn colStockGenericDescriptionId1;
        private McGridColumn colStockGenericDescriptionByCategory;
        private McGridColumn colStockGenericDescriptionByClass;
        private McGridColumn colQtyRqstd;
        private McGridColumn colSpecs;
        private McGridColumn colInventoryId;
        private DevExpress.Xpo.XPDataView xpDataViewStockViewbyDescription;
        private DevExpress.Xpo.XPDataView xpDataViewStockInventoryLookup;
        private DevExpress.XtraEditors.Repository.RepositoryItemSearchLookUpEdit repositoryItemSearchLookUpEditInventory;
        private DevExpress.XtraGrid.Views.Grid.GridView repositoryItemSearchLookUpEdit1View;
        private McGridColumn gridColumn4;
        private McGridColumn gridColumn5;
        private McGridColumn colTag;
        private McGridColumn colPackageId;
        private McGridColumn colOnHand;
        private McGridColumn colUnitCost;
        private McGridColumn colRetailPrice;
        private McGridColumn colCashPrice;
        private McGridColumn colTermPrice;
        private McGridColumn colStockInventoryId;
        private McGridColumn gridColumn6;
        private McGridColumn colLocation;
        private McGridColumn colStockId;
        private DevExpress.XtraEditors.Repository.RepositoryItemSearchLookUpEdit repositoryItemSearchLookUpEditStockId;
        private DevExpress.XtraGrid.Views.Grid.GridView repositoryItemSearchLookUpEdit2View;
        private McGridColumn gridColumn1;
        private McGridColumn colDescription;
        private McGridColumn gridColumn2;
        private McGridColumn gridColumn3;
        private McGridColumn colStockBrandId;
        private McGridColumn colDescription1;
        private DevExpress.XtraEditors.Repository.RepositoryItemMemoExEdit repositoryItemMemoExEdit1;
        private McGridColumn colMargin;
        private McGridColumn colNetPrice;
        private McGridColumn colRetailPrice1;
        private McGridColumn colUnitCost1;
        private McGridColumn colTotalCost;
        private McGridColumn colTotalCostTaxExcluded;
        private McGridColumn colTotalCostTaxIncluded;
        private McGridColumn colTotalPrice;
        private McGridColumn colTotalPriceTaxExcluded;
        private McGridColumn colTotalPriceTaxIncluded;
        private McGridColumn colUnitCostIsTaxIncluded;
        private McGridColumn colUnitCostTaxExcluded;
        private McGridColumn colUnitCostTaxIncluded;
        private McGridColumn colUnitPriceTaxIncluded;
        private McGridColumn colUnitPriceTaxExcluded;
        private McGridColumn colUnitPriceIsTaxIncluded;
        private McGridColumn colVAT_InputAmount;
        private McGridColumn colVAT_OutputAmount;
        public System.Windows.Forms.BindingSource packageTypeBindingSource;
        public System.Windows.Forms.BindingSource packageBindingSource;
        private McGridColumn colDiscount;
        private DevExpress.XtraEditors.Repository.RepositoryItemMemoEdit repositoryItemMemoEdit1;
        private DevExpress.Utils.Behaviors.BehaviorManager behaviorManager1;
        private McGridColumn colCustomerDocReceivedDate;
        private McGridColumn colCustomerId;
        private DevExpress.XtraEditors.Repository.RepositoryItemSearchLookUpEdit repositoryItemSearchLookUpEditCustomer;
        private DevExpress.XtraGrid.Views.Grid.GridView gridView3;
        private McGridColumn colCustomerReferenceDoc;
        private McGridColumn colDeliveryLeadTime;
        private DevExpress.XtraEditors.Repository.RepositoryItemSpinEdit repositoryItemSpinEdit1;
        private McGridColumn colProviderId;
        private DevExpress.XtraEditors.Repository.RepositoryItemSearchLookUpEdit repositoryItemSearchLookUpEditProvider;
        private DevExpress.XtraGrid.Views.Grid.GridView gridView2;
        private DevExpress.XtraEditors.Repository.RepositoryItemDateEdit repositoryItemDateEditDocReceivedDate;
        private McGridColumn colIsTaxIncluded;
        private McGridColumn colDeliveryPlace;
        private McGridColumn colIsSelected;
        private McGridColumn colWarehouseId;
        private McGridColumn colStockViewId;
        private McGridColumn colPackageId1;
        private EnterpriseDatasetTableAdapters.PackageTableAdapter packageTableAdapter;
        private McGridColumn colUnitPrice;
        private McGridColumn colUnitPriceTax;
        private DevExpress.XtraEditors.Repository.RepositoryItemMemoEdit repositoryItemMemoEditStockGenericDescription;
        private DevExpress.XtraEditors.Repository.RepositoryItemMemoEdit repositoryItemMemoEdit2;
        private McGridColumn colRemarks;
        private DevExpress.XtraGrid.Columns.GridColumn colDescription2;
        private DevExpress.XtraGrid.Columns.GridColumn colSpecs1;
        private DevExpress.XtraEditors.Repository.RepositoryItemCheckEdit repositoryItemCheckEditUnitPriceIsTaxIncluded;
        private DevExpress.XtraEditors.Repository.RepositoryItemCheckEdit repositoryItemCheckEditIsTaxIncluded;
        private McGridColumn colIsZeroRated;
        private DevExpress.XtraEditors.Repository.RepositoryItemCheckEdit repositoryItemCheckEditIsZeroRate;
        private McGridColumn colCostCenterId;
        private InheritedControls.XPDataView xpDataViewCostCenter;
        private McGridView mcSearcLookUpEditCostCenter1View;
        private RepositoryItemMcSearchLookUpEdit repositoryItemMcSearchLookUpEditCostCenter;
        private McGridView repositoryItemMcSearchLookUpEditCostCenterView;
        private McGridColumn mcGridColumn1;
        private McGridColumn colCostCenterName;
    }
}
