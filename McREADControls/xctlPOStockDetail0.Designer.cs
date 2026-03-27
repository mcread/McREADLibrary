using Enterprise.Controls.DerivedClasses;

namespace Enterprise.Controls
{
    partial class xctlPOStockDetail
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
            this.colIsSelected = new Enterprise.Controls.DerivedClasses.McGridColumn();
            this.repositoryItemCheckEditPOItemsSelected = new DevExpress.XtraEditors.Repository.RepositoryItemCheckEdit();
            this.colUnitOfMeasure = new Enterprise.Controls.DerivedClasses.McGridColumn();
            this.repositoryItemLookUpEditUoM = new DevExpress.XtraEditors.Repository.RepositoryItemLookUpEdit();
            this.bindingSourceUoM = new System.Windows.Forms.BindingSource(this.components);
            this.enterpriseDataset = new Enterprise.Controls.EnterpriseDataset();
            this.repositoryItemCalcEditQty = new DevExpress.XtraEditors.Repository.RepositoryItemCalcEdit();
            this.gridControl1 = new Enterprise.Controls.DerivedClasses.McGridControl();
            this.contextMenuStrip1 = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.toolStripMenuItemAddBrandName = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripMenuItemClearNonPOItems = new System.Windows.Forms.ToolStripMenuItem();
            this.loadStockFromPacakageToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.stockTransactionDetailBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.gridView1 = new Enterprise.Controls.DerivedClasses.McGridView();
            this.colOrderNumber = new Enterprise.Controls.DerivedClasses.McGridColumn();
            this.colPQStockId = new Enterprise.Controls.DerivedClasses.McGridColumn();
            this.repositoryItemLookUpEditPQStock = new DevExpress.XtraEditors.Repository.RepositoryItemLookUpEdit();
            this.stockQuotationDetailedByPQViewBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.colStockId = new Enterprise.Controls.DerivedClasses.McGridColumn();
            this.repositoryItemMcSearchLookUpEditStock = new Enterprise.Controls.DerivedClasses.RepositoryItemMcSearchLookUpEdit();
            this.xpDataViewStock = new DevExpress.Xpo.XPDataView(this.components);
            this.repositoryItemMcSearchLookUpEdit1View = new Enterprise.Controls.DerivedClasses.McGridView();
            this.colDescription1 = new Enterprise.Controls.DerivedClasses.McGridColumn();
            this.colStockId1 = new Enterprise.Controls.DerivedClasses.McGridColumn();
            this.colPartNumber2 = new Enterprise.Controls.DerivedClasses.McGridColumn();
            this.colStockGenericDescriptionId = new Enterprise.Controls.DerivedClasses.McGridColumn();
            this.colDescription = new Enterprise.Controls.DerivedClasses.McGridColumn();
            this.repositoryItemMemoEdit1 = new DevExpress.XtraEditors.Repository.RepositoryItemMemoEdit();
            this.colBrandId = new Enterprise.Controls.DerivedClasses.McGridColumn();
            this.repositoryItemLookUpEditBrandName = new DevExpress.XtraEditors.Repository.RepositoryItemLookUpEdit();
            this.brandBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.colStockPackageType = new Enterprise.Controls.DerivedClasses.McGridColumn();
            this.repositoryItemLookUpEditPackageType = new DevExpress.XtraEditors.Repository.RepositoryItemLookUpEdit();
            this.packageTypeBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.colPackageId = new Enterprise.Controls.DerivedClasses.McGridColumn();
            this.repositoryItemLookUpEditPackage = new DevExpress.XtraEditors.Repository.RepositoryItemLookUpEdit();
            this.packageBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.colPackedQty = new Enterprise.Controls.DerivedClasses.McGridColumn();
            this.repositoryItemCalcEditPackQty = new DevExpress.XtraEditors.Repository.RepositoryItemCalcEdit();
            this.colPackedUnitCost = new Enterprise.Controls.DerivedClasses.McGridColumn();
            this.repositoryItemCalcEditPackUcost = new DevExpress.XtraEditors.Repository.RepositoryItemCalcEdit();
            this.colPackedTotalCost = new Enterprise.Controls.DerivedClasses.McGridColumn();
            this.colPackedUnitCostTaxExcluded = new Enterprise.Controls.DerivedClasses.McGridColumn();
            this.colPackedUnitCostTaxIncluded = new Enterprise.Controls.DerivedClasses.McGridColumn();
            this.colPackedTotalCostTaxExcluded = new Enterprise.Controls.DerivedClasses.McGridColumn();
            this.colPackedUnitCostTax = new Enterprise.Controls.DerivedClasses.McGridColumn();
            this.colPackedTotalCostTaxIncluded = new Enterprise.Controls.DerivedClasses.McGridColumn();
            this.colQuantity = new Enterprise.Controls.DerivedClasses.McGridColumn();
            this.colUnitCost = new Enterprise.Controls.DerivedClasses.McGridColumn();
            this.repositoryItemCalcEditUnitCost = new DevExpress.XtraEditors.Repository.RepositoryItemCalcEdit();
            this.colTotalCost = new Enterprise.Controls.DerivedClasses.McGridColumn();
            this.colSpecs = new Enterprise.Controls.DerivedClasses.McGridColumn();
            this.colStockViewId = new Enterprise.Controls.DerivedClasses.McGridColumn();
            this.repositoryItemSearchLookUpEditGenericStock = new DevExpress.XtraEditors.Repository.RepositoryItemSearchLookUpEdit();
            this.stockViewBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.repositoryItemSearchLookUpEditStockView = new DevExpress.XtraGrid.Views.Grid.GridView();
            this.gridColumn1 = new Enterprise.Controls.DerivedClasses.McGridColumn();
            this.gridColumnStockId = new Enterprise.Controls.DerivedClasses.McGridColumn();
            this.gridColumn3 = new Enterprise.Controls.DerivedClasses.McGridColumn();
            this.gridColumn4 = new Enterprise.Controls.DerivedClasses.McGridColumn();
            this.colStockCategoryId = new Enterprise.Controls.DerivedClasses.McGridColumn();
            this.colStockClassId = new Enterprise.Controls.DerivedClasses.McGridColumn();
            this.colCategoryName = new Enterprise.Controls.DerivedClasses.McGridColumn();
            this.colClassName = new Enterprise.Controls.DerivedClasses.McGridColumn();
            this.colStockViewId1 = new Enterprise.Controls.DerivedClasses.McGridColumn();
            this.colIsForWholsale = new Enterprise.Controls.DerivedClasses.McGridColumn();
            this.colIsForRetail = new Enterprise.Controls.DerivedClasses.McGridColumn();
            this.colInventoryId = new Enterprise.Controls.DerivedClasses.McGridColumn();
            this.colVAT_InputAmount = new Enterprise.Controls.DerivedClasses.McGridColumn();
            this.colFreightIn = new Enterprise.Controls.DerivedClasses.McGridColumn();
            this.colIsTaxIncluded = new Enterprise.Controls.DerivedClasses.McGridColumn();
            this.repositoryItemCheckEditIsTaxIncluded = new DevExpress.XtraEditors.Repository.RepositoryItemCheckEdit();
            this.colTotalCostTaxExcluded = new Enterprise.Controls.DerivedClasses.McGridColumn();
            this.colTotalCostTaxIncluded = new Enterprise.Controls.DerivedClasses.McGridColumn();
            this.colUnitCostTaxExcluded = new Enterprise.Controls.DerivedClasses.McGridColumn();
            this.colUnitCostTaxIncluded = new Enterprise.Controls.DerivedClasses.McGridColumn();
            this.colUnitCostIsTaxIncluded = new Enterprise.Controls.DerivedClasses.McGridColumn();
            this.repositoryItemCheckEditUnitCostIsTaxIncluded = new DevExpress.XtraEditors.Repository.RepositoryItemCheckEdit();
            this.colUnitCostTax = new Enterprise.Controls.DerivedClasses.McGridColumn();
            this.colRemarks = new Enterprise.Controls.DerivedClasses.McGridColumn();
            this.colDeliveryPlace = new Enterprise.Controls.DerivedClasses.McGridColumn();
            this.colDiscount = new Enterprise.Controls.DerivedClasses.McGridColumn();
            this.repositoryItemCalcEditPercentDiscount = new DevExpress.XtraEditors.Repository.RepositoryItemCalcEdit();
            this.colPartNumber1 = new Enterprise.Controls.DerivedClasses.McGridColumn();
            this.colRetailPrice = new Enterprise.Controls.DerivedClasses.McGridColumn();
            this.repositoryItemCalcEditRetailPrice = new DevExpress.XtraEditors.Repository.RepositoryItemCalcEdit();
            this.colUnitPriceDiscount = new Enterprise.Controls.DerivedClasses.McGridColumn();
            this.colPurchaseRequestBranchId = new Enterprise.Controls.DerivedClasses.McGridColumn();
            this.repositoryItemMcSearchLookUpEditPRBranch = new Enterprise.Controls.DerivedClasses.RepositoryItemMcSearchLookUpEdit();
            this.mcGridView1 = new Enterprise.Controls.DerivedClasses.McGridView();
            this.colPurchaseRequestId = new Enterprise.Controls.DerivedClasses.McGridColumn();
            this.colPurchaseRequestDetailId = new Enterprise.Controls.DerivedClasses.McGridColumn();
            this.colPurchasePaymentTerms = new Enterprise.Controls.DerivedClasses.McGridColumn();
            this.colPurchaseOrderId = new Enterprise.Controls.DerivedClasses.McGridColumn();
            this.colPurchaseOrderStockId = new Enterprise.Controls.DerivedClasses.McGridColumn();
            this.colIsPurchaseRequestBranchPaid = new Enterprise.Controls.DerivedClasses.McGridColumn();
            this.colVoucherId = new Enterprise.Controls.DerivedClasses.McGridColumn();
            this.repositoryItemMcSearchLookUpEditPrepaymentVoucher = new Enterprise.Controls.DerivedClasses.RepositoryItemMcSearchLookUpEdit();
            this.xpDataViewPrepaymentVoucher = new Enterprise.Controls.InheritedControls.XPDataView();
            this.mcGridView2 = new Enterprise.Controls.DerivedClasses.McGridView();
            this.colIsPrePayment = new Enterprise.Controls.DerivedClasses.McGridColumn();
            this.colCostCenterId = new Enterprise.Controls.DerivedClasses.McGridColumn();
            this.repositoryItemMcSearchLookUpEditCostCenter = new Enterprise.Controls.DerivedClasses.RepositoryItemMcSearchLookUpEdit();
            this.xpDataViewCostCenter = new Enterprise.Controls.InheritedControls.XPDataView();
            this.mcGridViewCostCenter = new Enterprise.Controls.DerivedClasses.McGridView();
            this.mcGridColumn1 = new Enterprise.Controls.DerivedClasses.McGridColumn();
            this.colCostCenterName = new Enterprise.Controls.DerivedClasses.McGridColumn();
            this.colPrepaymentDocumentIds = new Enterprise.Controls.DerivedClasses.McGridColumn();
            this.colUnitPrice = new Enterprise.Controls.DerivedClasses.McGridColumn();
            this.colUnitPriceIsTaxIncluded = new Enterprise.Controls.DerivedClasses.McGridColumn();
            this.colUnitPriceTaxExcluded = new Enterprise.Controls.DerivedClasses.McGridColumn();
            this.colUnitPriceTaxIncluded = new Enterprise.Controls.DerivedClasses.McGridColumn();
            this.colUnitPriceTax = new Enterprise.Controls.DerivedClasses.McGridColumn();
            this.colTotalPrice = new Enterprise.Controls.DerivedClasses.McGridColumn();
            this.colTotalPriceTaxExcluded = new Enterprise.Controls.DerivedClasses.McGridColumn();
            this.colTotalPriceTaxIncluded = new Enterprise.Controls.DerivedClasses.McGridColumn();
            this.colTotalSalesTaxAmount = new Enterprise.Controls.DerivedClasses.McGridColumn();
            this.repositoryItemLookUpEditStockInventory = new DevExpress.XtraEditors.Repository.RepositoryItemLookUpEdit();
            this.stockViewByDescriptionBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.repositoryItemCheckEdit1 = new DevExpress.XtraEditors.Repository.RepositoryItemCheckEdit();
            this.repositoryItemLookUpEditPRStockDetails = new DevExpress.XtraEditors.Repository.RepositoryItemLookUpEdit();
            this.stockQuotationViewBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.repositoryItemGridLookUpEdit1 = new DevExpress.XtraEditors.Repository.RepositoryItemGridLookUpEdit();
            this.stockQuotationViewBindingSource1 = new System.Windows.Forms.BindingSource(this.components);
            this.repositoryItemGridLookUpEdit1View = new DevExpress.XtraGrid.Views.Grid.GridView();
            this.repositoryItemSpinEdit1 = new DevExpress.XtraEditors.Repository.RepositoryItemSpinEdit();
            this.repositoryItemSearchLookUpEditStock = new DevExpress.XtraEditors.Repository.RepositoryItemSearchLookUpEdit();
            this.repositoryItemSearchLookUpEdit1View = new DevExpress.XtraGrid.Views.Grid.GridView();
            this.gridColumn2 = new Enterprise.Controls.DerivedClasses.McGridColumn();
            this.gridColumn5 = new Enterprise.Controls.DerivedClasses.McGridColumn();
            this.colPartNumber = new Enterprise.Controls.DerivedClasses.McGridColumn();
            this.repositoryItemTextEditSpecs = new DevExpress.XtraEditors.Repository.RepositoryItemTextEdit();
            this.bindingSourceGenericStock = new System.Windows.Forms.BindingSource(this.components);
            this.xpDataViewGenericDescription = new DevExpress.Xpo.XPDataView(this.components);
            this.stockClassBrandViewBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.stockInventoryLookUpBindingSource = new System.Windows.Forms.BindingSource(this.components);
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
            this.stockQuotationDetailedByPQViewTableAdapter = new Enterprise.Controls.EnterpriseDatasetTableAdapters.StockQuotationDetailedByPQViewTableAdapter();
            this.stockViewByDescriptionTableAdapter = new Enterprise.Controls.EnterpriseDatasetTableAdapters.StockViewByDescriptionTableAdapter();
            this.stockClassBrandViewTableAdapter = new Enterprise.Controls.EnterpriseDatasetTableAdapters.StockClassBrandViewTableAdapter();
            this.brandTableAdapter = new Enterprise.Controls.EnterpriseDatasetTableAdapters.BrandTableAdapter();
            this.stockGenericDescriptionViewTableAdapter = new Enterprise.Controls.EnterpriseDatasetTableAdapters.StockGenericDescriptionViewTableAdapter();
            this.measurementUnitTableAdapter = new Enterprise.Controls.EnterpriseDatasetTableAdapters.MeasurementUnitTableAdapter();
            this.bindingSourcePOStockDetails = new System.Windows.Forms.BindingSource(this.components);
            this.purchaseOrderDetailforStockViewTableAdapter = new Enterprise.Controls.EnterpriseDatasetTableAdapters.PurchaseOrderDetailforStockViewTableAdapter();
            this.stockViewTableAdapter = new Enterprise.Controls.EnterpriseDatasetTableAdapters.StockViewTableAdapter();
            this.pRStockDetailsByGenericDescriptionViewTableAdapter = new Enterprise.Controls.EnterpriseDatasetTableAdapters.PRStockDetailsByGenericDescriptionViewTableAdapter();
            this.xpDataViewPODetail = new DevExpress.Xpo.XPDataView(this.components);
            this.xpDataViewPRDetailsView = new DevExpress.Xpo.XPDataView(this.components);
            ((System.ComponentModel.ISupportInitialize)(this.repositoryItemCheckEditPOItemsSelected)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.repositoryItemLookUpEditUoM)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.bindingSourceUoM)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.enterpriseDataset)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.repositoryItemCalcEditQty)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridControl1)).BeginInit();
            this.contextMenuStrip1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.stockTransactionDetailBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridView1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.repositoryItemLookUpEditPQStock)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.stockQuotationDetailedByPQViewBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.repositoryItemMcSearchLookUpEditStock)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.xpDataViewStock)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.repositoryItemMcSearchLookUpEdit1View)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.repositoryItemMemoEdit1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.repositoryItemLookUpEditBrandName)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.brandBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.repositoryItemLookUpEditPackageType)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.packageTypeBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.repositoryItemLookUpEditPackage)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.packageBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.repositoryItemCalcEditPackQty)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.repositoryItemCalcEditPackUcost)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.repositoryItemCalcEditUnitCost)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.repositoryItemSearchLookUpEditGenericStock)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.stockViewBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.repositoryItemSearchLookUpEditStockView)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.repositoryItemCheckEditIsTaxIncluded)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.repositoryItemCheckEditUnitCostIsTaxIncluded)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.repositoryItemCalcEditPercentDiscount)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.repositoryItemCalcEditRetailPrice)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.repositoryItemMcSearchLookUpEditPRBranch)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.mcGridView1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.repositoryItemMcSearchLookUpEditPrepaymentVoucher)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.xpDataViewPrepaymentVoucher)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.mcGridView2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.repositoryItemMcSearchLookUpEditCostCenter)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.xpDataViewCostCenter)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.mcGridViewCostCenter)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.repositoryItemLookUpEditStockInventory)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.stockViewByDescriptionBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.repositoryItemCheckEdit1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.repositoryItemLookUpEditPRStockDetails)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.stockQuotationViewBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.repositoryItemGridLookUpEdit1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.stockQuotationViewBindingSource1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.repositoryItemGridLookUpEdit1View)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.repositoryItemSpinEdit1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.repositoryItemSearchLookUpEditStock)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.repositoryItemSearchLookUpEdit1View)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.repositoryItemTextEditSpecs)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.bindingSourceGenericStock)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.xpDataViewGenericDescription)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.stockClassBrandViewBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.stockInventoryLookUpBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pRStockDetailsViewBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.stockInventoryView1BindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.stockQuotationBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.bindingSourcePOStockDetails)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.xpDataViewPODetail)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.xpDataViewPRDetailsView)).BeginInit();
            this.SuspendLayout();
            // 
            // colIsSelected
            // 
            this.colIsSelected.AccessRoleIds = null;
            this.colIsSelected.AppearanceHeader.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F);
            this.colIsSelected.AppearanceHeader.Options.UseFont = true;
            this.colIsSelected.Caption = "Select";
            this.colIsSelected.ColumnEdit = this.repositoryItemCheckEditPOItemsSelected;
            this.colIsSelected.ColumnWidthRate = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.colIsSelected.FieldName = "IsSelected";
            this.colIsSelected.IsVariableDisplayFormat = false;
            this.colIsSelected.Name = "colIsSelected";
            this.colIsSelected.ToolTip = "Check to include in PO";
            this.colIsSelected.Visible = true;
            this.colIsSelected.VisibleIndex = 1;
            this.colIsSelected.Width = 36;
            // 
            // repositoryItemCheckEditPOItemsSelected
            // 
            this.repositoryItemCheckEditPOItemsSelected.AutoHeight = false;
            this.repositoryItemCheckEditPOItemsSelected.Name = "repositoryItemCheckEditPOItemsSelected";
            this.repositoryItemCheckEditPOItemsSelected.CheckStateChanged += new System.EventHandler(this.repositoryItemCheckEditPOItemsSelected_CheckStateChanged);
            this.repositoryItemCheckEditPOItemsSelected.EditValueChanged += new System.EventHandler(this.repositoryItemCheckEditPOItemsSelected_EditValueChanged);
            // 
            // colUnitOfMeasure
            // 
            this.colUnitOfMeasure.AccessRoleIds = null;
            this.colUnitOfMeasure.AppearanceHeader.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F);
            this.colUnitOfMeasure.AppearanceHeader.Options.UseFont = true;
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
            this.colUnitOfMeasure.ToolTip = "select UoM from list or type New UoM and press Enter to Append";
            this.colUnitOfMeasure.Visible = true;
            this.colUnitOfMeasure.VisibleIndex = 8;
            this.colUnitOfMeasure.Width = 61;
            // 
            // repositoryItemLookUpEditUoM
            // 
            this.repositoryItemLookUpEditUoM.AppearanceDropDown.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.repositoryItemLookUpEditUoM.AppearanceDropDown.Options.UseFont = true;
            this.repositoryItemLookUpEditUoM.AutoHeight = false;
            this.repositoryItemLookUpEditUoM.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.repositoryItemLookUpEditUoM.Columns.AddRange(new DevExpress.XtraEditors.Controls.LookUpColumnInfo[] {
            new DevExpress.XtraEditors.Controls.LookUpColumnInfo("UnitOfMeasure", "Unit Of Measure", 87, DevExpress.Utils.FormatType.None, "", true, DevExpress.Utils.HorzAlignment.Near, DevExpress.Data.ColumnSortOrder.None, DevExpress.Utils.DefaultBoolean.Default)});
            this.repositoryItemLookUpEditUoM.DataSource = this.bindingSourceUoM;
            this.repositoryItemLookUpEditUoM.DisplayMember = "UnitOfMeasure";
            this.repositoryItemLookUpEditUoM.Name = "repositoryItemLookUpEditUoM";
            this.repositoryItemLookUpEditUoM.NullText = "";
            this.repositoryItemLookUpEditUoM.ReadOnly = true;
            this.repositoryItemLookUpEditUoM.TextEditStyle = DevExpress.XtraEditors.Controls.TextEditStyles.Standard;
            this.repositoryItemLookUpEditUoM.ValueMember = "UnitOfMeasure";
            this.repositoryItemLookUpEditUoM.ProcessNewValue += new DevExpress.XtraEditors.Controls.ProcessNewValueEventHandler(this.repositoryItemLookUpEditPackage_ProcessNewValue);
            this.repositoryItemLookUpEditUoM.EditValueChanged += new System.EventHandler(this.repositoryItemLookUpEditUoM_EditValueChanged);
            // 
            // bindingSourceUoM
            // 
            this.bindingSourceUoM.DataMember = "MeasurementUnit";
            this.bindingSourceUoM.DataSource = this.enterpriseDataset;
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
            this.repositoryItemCalcEditQty.EditValueChanged += new System.EventHandler(this.repositoryItemCalcEditQty_EditValueChanged);
            // 
            // gridControl1
            // 
            this.gridControl1.ContextMenuStrip = this.contextMenuStrip1;
            this.gridControl1.DatabaseObjectName = null;
            this.gridControl1.DatabaseObjectType = null;
            this.gridControl1.DataSource = this.stockTransactionDetailBindingSource;
            this.gridControl1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.gridControl1.GridViewWidth = 0;
            this.gridControl1.Location = new System.Drawing.Point(0, 0);
            this.gridControl1.LookAndFeel.SkinName = "Money Twins";
            this.gridControl1.LookAndFeel.UseWindowsXPTheme = true;
            this.gridControl1.MainView = this.gridView1;
            this.gridControl1.Name = "gridControl1";
            this.gridControl1.ParentFormName = null;
            this.gridControl1.RepositoryItems.AddRange(new DevExpress.XtraEditors.Repository.RepositoryItem[] {
            this.repositoryItemLookUpEditStockInventory,
            this.repositoryItemCalcEditQty,
            this.repositoryItemCalcEditUnitCost,
            this.repositoryItemLookUpEditPackageType,
            this.repositoryItemLookUpEditPackage,
            this.repositoryItemCheckEdit1,
            this.repositoryItemLookUpEditPRStockDetails,
            this.repositoryItemGridLookUpEdit1,
            this.repositoryItemLookUpEditPQStock,
            this.repositoryItemCalcEditPackUcost,
            this.repositoryItemSpinEdit1,
            this.repositoryItemLookUpEditBrandName,
            this.repositoryItemSearchLookUpEditStock,
            this.repositoryItemSearchLookUpEditGenericStock,
            this.repositoryItemLookUpEditUoM,
            this.repositoryItemCheckEditPOItemsSelected,
            this.repositoryItemTextEditSpecs,
            this.repositoryItemCalcEditPackQty,
            this.repositoryItemMemoEdit1,
            this.repositoryItemCheckEditIsTaxIncluded,
            this.repositoryItemCheckEditUnitCostIsTaxIncluded,
            this.repositoryItemCalcEditPercentDiscount,
            this.repositoryItemCalcEditRetailPrice,
            this.repositoryItemMcSearchLookUpEditStock,
            this.repositoryItemMcSearchLookUpEditPRBranch,
            this.repositoryItemMcSearchLookUpEditPrepaymentVoucher,
            this.repositoryItemMcSearchLookUpEditCostCenter});
            this.gridControl1.session = null;
            this.gridControl1.Size = new System.Drawing.Size(1290, 203);
            this.gridControl1.TabIndex = 2;
            this.gridControl1.ViewCollection.AddRange(new DevExpress.XtraGrid.Views.Base.BaseView[] {
            this.gridView1});
            this.gridControl1.VisibleChanged += new System.EventHandler(this.gridControl1_VisibleChanged);
            this.gridControl1.Click += new System.EventHandler(this.gridControl1_Click);
            // 
            // contextMenuStrip1
            // 
            this.contextMenuStrip1.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.contextMenuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.toolStripMenuItemAddBrandName,
            this.toolStripMenuItemClearNonPOItems,
            this.loadStockFromPacakageToolStripMenuItem});
            this.contextMenuStrip1.Name = "contextMenuStrip1";
            this.contextMenuStrip1.Size = new System.Drawing.Size(217, 70);
            this.contextMenuStrip1.Text = "PO Utilities";
            this.contextMenuStrip1.ItemClicked += new System.Windows.Forms.ToolStripItemClickedEventHandler(this.contextMenuStrip1_ItemClicked);
            // 
            // toolStripMenuItemAddBrandName
            // 
            this.toolStripMenuItemAddBrandName.Name = "toolStripMenuItemAddBrandName";
            this.toolStripMenuItemAddBrandName.ShortcutKeys = ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Alt | System.Windows.Forms.Keys.B)));
            this.toolStripMenuItemAddBrandName.Size = new System.Drawing.Size(216, 22);
            this.toolStripMenuItemAddBrandName.Text = "Add Brand Name";
            // 
            // toolStripMenuItemClearNonPOItems
            // 
            this.toolStripMenuItemClearNonPOItems.Name = "toolStripMenuItemClearNonPOItems";
            this.toolStripMenuItemClearNonPOItems.ShortcutKeys = ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Alt | System.Windows.Forms.Keys.C)));
            this.toolStripMenuItemClearNonPOItems.Size = new System.Drawing.Size(216, 22);
            this.toolStripMenuItemClearNonPOItems.Text = "Clear Non PO Items";
            // 
            // loadStockFromPacakageToolStripMenuItem
            // 
            this.loadStockFromPacakageToolStripMenuItem.Name = "loadStockFromPacakageToolStripMenuItem";
            this.loadStockFromPacakageToolStripMenuItem.Size = new System.Drawing.Size(216, 22);
            this.loadStockFromPacakageToolStripMenuItem.Text = "Load Stock from Package";
            this.loadStockFromPacakageToolStripMenuItem.Click += new System.EventHandler(this.loadStockFromPacakageToolStripMenuItem_Click);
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
            this.gridView1.Appearance.FilterPanel.ForeColor = System.Drawing.Color.Black;
            this.gridView1.Appearance.FilterPanel.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.BackwardDiagonal;
            this.gridView1.Appearance.FilterPanel.Options.UseBackColor = true;
            this.gridView1.Appearance.FilterPanel.Options.UseForeColor = true;
            this.gridView1.Appearance.FocusedRow.BackColor = System.Drawing.Color.RoyalBlue;
            this.gridView1.Appearance.FocusedRow.BackColor2 = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(192)))));
            this.gridView1.Appearance.FocusedRow.ForeColor = System.Drawing.Color.White;
            this.gridView1.Appearance.FocusedRow.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.Vertical;
            this.gridView1.Appearance.FocusedRow.Options.UseBackColor = true;
            this.gridView1.Appearance.FocusedRow.Options.UseForeColor = true;
            this.gridView1.Appearance.FooterPanel.BackColor = System.Drawing.Color.Orange;
            this.gridView1.Appearance.FooterPanel.BorderColor = System.Drawing.Color.Orange;
            this.gridView1.Appearance.FooterPanel.Options.UseBackColor = true;
            this.gridView1.Appearance.FooterPanel.Options.UseBorderColor = true;
            this.gridView1.Appearance.GroupButton.BackColor = System.Drawing.Color.Wheat;
            this.gridView1.Appearance.GroupButton.BorderColor = System.Drawing.Color.Wheat;
            this.gridView1.Appearance.GroupButton.Options.UseBackColor = true;
            this.gridView1.Appearance.GroupButton.Options.UseBorderColor = true;
            this.gridView1.Appearance.GroupFooter.BackColor = System.Drawing.Color.Wheat;
            this.gridView1.Appearance.GroupFooter.BorderColor = System.Drawing.Color.Wheat;
            this.gridView1.Appearance.GroupFooter.Options.UseBackColor = true;
            this.gridView1.Appearance.GroupFooter.Options.UseBorderColor = true;
            this.gridView1.Appearance.GroupPanel.BackColor = System.Drawing.Color.RoyalBlue;
            this.gridView1.Appearance.GroupPanel.ForeColor = System.Drawing.Color.White;
            this.gridView1.Appearance.GroupPanel.Options.UseBackColor = true;
            this.gridView1.Appearance.GroupPanel.Options.UseForeColor = true;
            this.gridView1.Appearance.GroupRow.BackColor = System.Drawing.Color.Wheat;
            this.gridView1.Appearance.GroupRow.Font = new System.Drawing.Font("Tahoma", 8F, System.Drawing.FontStyle.Bold);
            this.gridView1.Appearance.GroupRow.Options.UseBackColor = true;
            this.gridView1.Appearance.GroupRow.Options.UseFont = true;
            this.gridView1.Appearance.HeaderPanel.BackColor = System.Drawing.Color.Orange;
            this.gridView1.Appearance.HeaderPanel.BorderColor = System.Drawing.Color.Orange;
            this.gridView1.Appearance.HeaderPanel.Options.UseBackColor = true;
            this.gridView1.Appearance.HeaderPanel.Options.UseBorderColor = true;
            this.gridView1.Appearance.HeaderPanel.Options.UseTextOptions = true;
            this.gridView1.Appearance.HeaderPanel.TextOptions.WordWrap = DevExpress.Utils.WordWrap.Wrap;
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
            this.gridView1.Appearance.Row.Options.UseBackColor = true;
            this.gridView1.Appearance.RowSeparator.BackColor = System.Drawing.Color.LightSkyBlue;
            this.gridView1.Appearance.RowSeparator.Options.UseBackColor = true;
            this.gridView1.Appearance.VertLine.BackColor = System.Drawing.Color.Tan;
            this.gridView1.Appearance.VertLine.Options.UseBackColor = true;
            this.gridView1.ColumnPanelRowHeight = 40;
            this.gridView1.Columns.AddRange(new DevExpress.XtraGrid.Columns.GridColumn[] {
            this.colOrderNumber,
            this.colPQStockId,
            this.colStockId,
            this.colStockGenericDescriptionId,
            this.colDescription,
            this.colBrandId,
            this.colUnitOfMeasure,
            this.colStockPackageType,
            this.colPackageId,
            this.colPackedQty,
            this.colPackedUnitCost,
            this.colPackedTotalCost,
            this.colPackedUnitCostTaxExcluded,
            this.colPackedUnitCostTaxIncluded,
            this.colPackedTotalCostTaxExcluded,
            this.colPackedUnitCostTax,
            this.colPackedTotalCostTaxIncluded,
            this.colQuantity,
            this.colUnitCost,
            this.colTotalCost,
            this.colIsSelected,
            this.colSpecs,
            this.colStockViewId,
            this.colIsForWholsale,
            this.colIsForRetail,
            this.colInventoryId,
            this.colVAT_InputAmount,
            this.colFreightIn,
            this.colIsTaxIncluded,
            this.colTotalCostTaxExcluded,
            this.colTotalCostTaxIncluded,
            this.colUnitCostTaxExcluded,
            this.colUnitCostTaxIncluded,
            this.colUnitCostIsTaxIncluded,
            this.colUnitCostTax,
            this.colRemarks,
            this.colDeliveryPlace,
            this.colDiscount,
            this.colPartNumber1,
            this.colRetailPrice,
            this.colUnitPriceDiscount,
            this.colPurchaseRequestBranchId,
            this.colPurchaseRequestId,
            this.colPurchaseRequestDetailId,
            this.colPurchasePaymentTerms,
            this.colPurchaseOrderId,
            this.colPurchaseOrderStockId,
            this.colIsPurchaseRequestBranchPaid,
            this.colVoucherId,
            this.colIsPrePayment,
            this.colCostCenterId,
            this.colPrepaymentDocumentIds,
            this.colUnitPrice,
            this.colUnitPriceIsTaxIncluded,
            this.colUnitPriceTaxExcluded,
            this.colUnitPriceTaxIncluded,
            this.colUnitPriceTax,
            this.colTotalPrice,
            this.colTotalPriceTaxExcluded,
            this.colTotalPriceTaxIncluded,
            this.colTotalSalesTaxAmount});
            this.gridView1.CustomizationFormBounds = new System.Drawing.Rectangle(956, 65, 216, 234);
            styleFormatCondition1.Appearance.BackColor = System.Drawing.Color.SpringGreen;
            styleFormatCondition1.Appearance.Options.UseBackColor = true;
            styleFormatCondition1.ApplyToRow = true;
            styleFormatCondition1.Column = this.colIsSelected;
            styleFormatCondition1.Condition = DevExpress.XtraGrid.FormatConditionEnum.Expression;
            styleFormatCondition1.Expression = "[IsSelected] == True and ([TotalCost] > 0)";
            styleFormatCondition2.Appearance.BackColor = System.Drawing.Color.Red;
            styleFormatCondition2.Appearance.BackColor2 = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            styleFormatCondition2.Appearance.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.ForwardDiagonal;
            styleFormatCondition2.Appearance.Options.UseBackColor = true;
            styleFormatCondition2.Column = this.colUnitOfMeasure;
            styleFormatCondition2.Condition = DevExpress.XtraGrid.FormatConditionEnum.Expression;
            styleFormatCondition2.Expression = "IsNullOrEmpty([UnitOfMeasure])==true";
            this.gridView1.FormatConditions.AddRange(new DevExpress.XtraGrid.StyleFormatCondition[] {
            styleFormatCondition1,
            styleFormatCondition2});
            this.gridView1.GridControl = this.gridControl1;
            this.gridView1.GridViewVisibleWidth = 0;
            this.gridView1.IsLandscape = false;
            this.gridView1.IsLayoutChanged = false;
            this.gridView1.Name = "gridView1";
            this.gridView1.OptionsCustomization.AllowFilter = false;
            this.gridView1.OptionsCustomization.AllowGroup = false;
            this.gridView1.OptionsCustomization.AllowRowSizing = true;
            this.gridView1.OptionsCustomization.AllowSort = false;
            this.gridView1.OptionsPrint.PrintPreview = true;
            this.gridView1.OptionsSelection.MultiSelect = true;
            this.gridView1.OptionsView.AllowHtmlDrawHeaders = true;
            this.gridView1.OptionsView.ColumnAutoWidth = false;
            this.gridView1.OptionsView.ColumnHeaderAutoHeight = DevExpress.Utils.DefaultBoolean.True;
            this.gridView1.OptionsView.NewItemRowPosition = DevExpress.XtraGrid.Views.Grid.NewItemRowPosition.Bottom;
            this.gridView1.OptionsView.RowAutoHeight = true;
            this.gridView1.OptionsView.ShowFooter = true;
            this.gridView1.OptionsView.ShowGroupPanel = false;
            this.gridView1.ParentFormName = null;
            this.gridView1.ReportName = null;
            this.gridView1.RowHeight = 3;
            this.gridView1.session = null;
            this.gridView1.SortInfo.AddRange(new DevExpress.XtraGrid.Columns.GridColumnSortInfo[] {
            new DevExpress.XtraGrid.Columns.GridColumnSortInfo(this.colOrderNumber, DevExpress.Data.ColumnSortOrder.Ascending)});
            this.gridView1.SourceViewName = null;
            this.gridView1.ViewSubTitle = null;
            this.gridView1.ViewTitle = null;
            this.gridView1.XMLGridLayoutPath = null;
            this.gridView1.RowCellClick += new DevExpress.XtraGrid.Views.Grid.RowCellClickEventHandler(this.gridView1_RowCellClick);
            this.gridView1.CustomRowCellEdit += new DevExpress.XtraGrid.Views.Grid.CustomRowCellEditEventHandler(this.gridView1_CustomRowCellEdit);
            this.gridView1.PopupMenuShowing += new DevExpress.XtraGrid.Views.Grid.PopupMenuShowingEventHandler(this.gridView1_PopupMenuShowing);
            this.gridView1.ColumnChanged += new System.EventHandler(this.gridView1_ColumnChanged);
            this.gridView1.FocusedRowChanged += new DevExpress.XtraGrid.Views.Base.FocusedRowChangedEventHandler(this.gridView1_FocusedRowChanged);
            this.gridView1.CellValueChanged += new DevExpress.XtraGrid.Views.Base.CellValueChangedEventHandler(this.gridView1_CellValueChanged);
            this.gridView1.CellValueChanging += new DevExpress.XtraGrid.Views.Base.CellValueChangedEventHandler(this.gridView1_CellValueChanging);
            this.gridView1.ValidateRow += new DevExpress.XtraGrid.Views.Base.ValidateRowEventHandler(this.gridView1_ValidateRow);
            this.gridView1.RowUpdated += new DevExpress.XtraGrid.Views.Base.RowObjectEventHandler(this.gridView1_RowUpdated);
            this.gridView1.Layout += new System.EventHandler(this.gridView1_Layout);
            // 
            // colOrderNumber
            // 
            this.colOrderNumber.AccessRoleIds = null;
            this.colOrderNumber.AppearanceHeader.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F);
            this.colOrderNumber.AppearanceHeader.Options.UseFont = true;
            this.colOrderNumber.Caption = "#";
            this.colOrderNumber.ColumnWidthRate = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.colOrderNumber.FieldName = "OrderNumber";
            this.colOrderNumber.IsVariableDisplayFormat = false;
            this.colOrderNumber.Name = "colOrderNumber";
            this.colOrderNumber.Visible = true;
            this.colOrderNumber.VisibleIndex = 0;
            this.colOrderNumber.Width = 70;
            // 
            // colPQStockId
            // 
            this.colPQStockId.AccessRoleIds = null;
            this.colPQStockId.AppearanceCell.Font = new System.Drawing.Font("Tahoma", 9.75F);
            this.colPQStockId.AppearanceCell.Options.UseFont = true;
            this.colPQStockId.AppearanceHeader.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F);
            this.colPQStockId.AppearanceHeader.Options.UseFont = true;
            this.colPQStockId.Caption = "PQStockId";
            this.colPQStockId.ColumnEdit = this.repositoryItemLookUpEditPQStock;
            this.colPQStockId.ColumnWidthRate = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.colPQStockId.IsVariableDisplayFormat = false;
            this.colPQStockId.Name = "colPQStockId";
            this.colPQStockId.Width = 42;
            // 
            // repositoryItemLookUpEditPQStock
            // 
            this.repositoryItemLookUpEditPQStock.Appearance.Font = new System.Drawing.Font("Tahoma", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.repositoryItemLookUpEditPQStock.Appearance.Options.UseFont = true;
            this.repositoryItemLookUpEditPQStock.AppearanceDropDown.Font = new System.Drawing.Font("Tahoma", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.repositoryItemLookUpEditPQStock.AppearanceDropDown.Options.UseFont = true;
            this.repositoryItemLookUpEditPQStock.AppearanceDropDownHeader.Font = new System.Drawing.Font("Tahoma", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.repositoryItemLookUpEditPQStock.AppearanceDropDownHeader.Options.UseFont = true;
            this.repositoryItemLookUpEditPQStock.AutoHeight = false;
            this.repositoryItemLookUpEditPQStock.BestFitMode = DevExpress.XtraEditors.Controls.BestFitMode.BestFitResizePopup;
            this.repositoryItemLookUpEditPQStock.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.repositoryItemLookUpEditPQStock.Columns.AddRange(new DevExpress.XtraEditors.Controls.LookUpColumnInfo[] {
            new DevExpress.XtraEditors.Controls.LookUpColumnInfo("Description", "Description", 78, DevExpress.Utils.FormatType.None, "", true, DevExpress.Utils.HorzAlignment.Near, DevExpress.Data.ColumnSortOrder.None, DevExpress.Utils.DefaultBoolean.Default),
            new DevExpress.XtraEditors.Controls.LookUpColumnInfo("UnitOfMeasure", "Unit Of Measure", 75, DevExpress.Utils.FormatType.None, "", true, DevExpress.Utils.HorzAlignment.Near, DevExpress.Data.ColumnSortOrder.None, DevExpress.Utils.DefaultBoolean.Default),
            new DevExpress.XtraEditors.Controls.LookUpColumnInfo("PackedUnitCost", "Packed Unit Cost", 78, DevExpress.Utils.FormatType.Numeric, "", true, DevExpress.Utils.HorzAlignment.Far, DevExpress.Data.ColumnSortOrder.None, DevExpress.Utils.DefaultBoolean.Default),
            new DevExpress.XtraEditors.Controls.LookUpColumnInfo("UnitCost", "Unit Cost", 46, DevExpress.Utils.FormatType.Numeric, "", true, DevExpress.Utils.HorzAlignment.Far, DevExpress.Data.ColumnSortOrder.None, DevExpress.Utils.DefaultBoolean.Default),
            new DevExpress.XtraEditors.Controls.LookUpColumnInfo("PackageId", "Package Id", 54, DevExpress.Utils.FormatType.Numeric, "", true, DevExpress.Utils.HorzAlignment.Far, DevExpress.Data.ColumnSortOrder.None, DevExpress.Utils.DefaultBoolean.Default),
            new DevExpress.XtraEditors.Controls.LookUpColumnInfo("StockId", "Stock Id", 42, DevExpress.Utils.FormatType.Numeric, "", true, DevExpress.Utils.HorzAlignment.Far, DevExpress.Data.ColumnSortOrder.None, DevExpress.Utils.DefaultBoolean.Default),
            new DevExpress.XtraEditors.Controls.LookUpColumnInfo("Quantity", "Quantity", 45, DevExpress.Utils.FormatType.Numeric, "", true, DevExpress.Utils.HorzAlignment.Far, DevExpress.Data.ColumnSortOrder.None, DevExpress.Utils.DefaultBoolean.Default),
            new DevExpress.XtraEditors.Controls.LookUpColumnInfo("PackedTotalCost", "Packed Total Cost", 82, DevExpress.Utils.FormatType.Numeric, "", true, DevExpress.Utils.HorzAlignment.Far, DevExpress.Data.ColumnSortOrder.None, DevExpress.Utils.DefaultBoolean.Default),
            new DevExpress.XtraEditors.Controls.LookUpColumnInfo("PackedQty", "Packed Qty", 56, DevExpress.Utils.FormatType.Numeric, "", true, DevExpress.Utils.HorzAlignment.Far, DevExpress.Data.ColumnSortOrder.None, DevExpress.Utils.DefaultBoolean.Default),
            new DevExpress.XtraEditors.Controls.LookUpColumnInfo("StockQuotationId", "Stock Quotation Id", 97, DevExpress.Utils.FormatType.Numeric, "", false, DevExpress.Utils.HorzAlignment.Far, DevExpress.Data.ColumnSortOrder.None, DevExpress.Utils.DefaultBoolean.Default)});
            this.repositoryItemLookUpEditPQStock.DataSource = this.stockQuotationDetailedByPQViewBindingSource;
            this.repositoryItemLookUpEditPQStock.DisplayMember = "Description";
            this.repositoryItemLookUpEditPQStock.Name = "repositoryItemLookUpEditPQStock";
            this.repositoryItemLookUpEditPQStock.NullText = "";
            this.repositoryItemLookUpEditPQStock.ValueMember = "StockQuotationId";
            this.repositoryItemLookUpEditPQStock.CloseUp += new DevExpress.XtraEditors.Controls.CloseUpEventHandler(this.repositoryItemLookUpEdit_CloseUp);
            this.repositoryItemLookUpEditPQStock.Popup += new System.EventHandler(this.repositoryItemLookUpEdit_Popup);
            this.repositoryItemLookUpEditPQStock.EditValueChanged += new System.EventHandler(this.repositoryItemLookUpEditPQStock_EditValueChanged);
            // 
            // stockQuotationDetailedByPQViewBindingSource
            // 
            this.stockQuotationDetailedByPQViewBindingSource.DataMember = "StockQuotationDetailedByPQView";
            this.stockQuotationDetailedByPQViewBindingSource.DataSource = this.enterpriseDataset;
            // 
            // colStockId
            // 
            this.colStockId.AccessRoleIds = null;
            this.colStockId.AppearanceCell.Font = new System.Drawing.Font("Tahoma", 12F);
            this.colStockId.AppearanceCell.Options.UseFont = true;
            this.colStockId.AppearanceHeader.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F);
            this.colStockId.AppearanceHeader.Options.UseFont = true;
            this.colStockId.Caption = "Stock#";
            this.colStockId.ColumnEdit = this.repositoryItemMcSearchLookUpEditStock;
            this.colStockId.ColumnWidthRate = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.colStockId.FieldName = "StockId";
            this.colStockId.IsVariableDisplayFormat = false;
            this.colStockId.Name = "colStockId";
            this.colStockId.Visible = true;
            this.colStockId.VisibleIndex = 4;
            this.colStockId.Width = 47;
            // 
            // repositoryItemMcSearchLookUpEditStock
            // 
            this.repositoryItemMcSearchLookUpEditStock.AutoHeight = false;
            this.repositoryItemMcSearchLookUpEditStock.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.repositoryItemMcSearchLookUpEditStock.DataSource = this.xpDataViewStock;
            this.repositoryItemMcSearchLookUpEditStock.DisplayMember = "StockId";
            this.repositoryItemMcSearchLookUpEditStock.Name = "repositoryItemMcSearchLookUpEditStock";
            this.repositoryItemMcSearchLookUpEditStock.NullText = "";
            this.repositoryItemMcSearchLookUpEditStock.PopupView = this.repositoryItemMcSearchLookUpEdit1View;
            this.repositoryItemMcSearchLookUpEditStock.ShowAddNewButton = true;
            this.repositoryItemMcSearchLookUpEditStock.ValueMember = "StockId";
            this.repositoryItemMcSearchLookUpEditStock.AddNewValue += new DevExpress.XtraEditors.Controls.AddNewValueEventHandler(this.repositoryItemSearchLookUpEditGenericStock_AddNewValue);
            this.repositoryItemMcSearchLookUpEditStock.CloseUp += new DevExpress.XtraEditors.Controls.CloseUpEventHandler(this.repositoryItemLookUpEdit_CloseUp);
            this.repositoryItemMcSearchLookUpEditStock.Popup += new System.EventHandler(this.repositoryItemLookUpEdit_Popup);
            this.repositoryItemMcSearchLookUpEditStock.EditValueChanged += new System.EventHandler(this.repositoryItemSearchLookUpEditStock_EditValueChanged);
            // 
            // xpDataViewStock
            // 
            this.xpDataViewStock.Properties.AddRange(new DevExpress.Xpo.DataViewProperty[] {
            new DevExpress.Xpo.DataViewProperty("Description", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("StockId", typeof(int)),
            new DevExpress.Xpo.DataViewProperty("PartNumber", typeof(string))});
            this.xpDataViewStock.Sorting.AddRange(new DevExpress.Xpo.SortProperty[] {
            new DevExpress.Xpo.SortProperty("[Description]", DevExpress.Xpo.DB.SortingDirection.Ascending)});
            // 
            // repositoryItemMcSearchLookUpEdit1View
            // 
            this.repositoryItemMcSearchLookUpEdit1View.Appearance.HeaderPanel.TextOptions.Trimming = DevExpress.Utils.Trimming.Word;
            this.repositoryItemMcSearchLookUpEdit1View.Appearance.HeaderPanel.TextOptions.WordWrap = DevExpress.Utils.WordWrap.Wrap;
            this.repositoryItemMcSearchLookUpEdit1View.AppearancePrint.Row.Options.UseBorderColor = true;
            this.repositoryItemMcSearchLookUpEdit1View.Columns.AddRange(new DevExpress.XtraGrid.Columns.GridColumn[] {
            this.colDescription1,
            this.colStockId1,
            this.colPartNumber2});
            this.repositoryItemMcSearchLookUpEdit1View.FocusRectStyle = DevExpress.XtraGrid.Views.Grid.DrawFocusRectStyle.RowFocus;
            this.repositoryItemMcSearchLookUpEdit1View.GridViewVisibleWidth = 0;
            this.repositoryItemMcSearchLookUpEdit1View.IsLandscape = false;
            this.repositoryItemMcSearchLookUpEdit1View.IsLayoutChanged = false;
            this.repositoryItemMcSearchLookUpEdit1View.Name = "repositoryItemMcSearchLookUpEdit1View";
            this.repositoryItemMcSearchLookUpEdit1View.OptionsBehavior.AutoExpandAllGroups = true;
            this.repositoryItemMcSearchLookUpEdit1View.OptionsLayout.Columns.StoreAppearance = true;
            this.repositoryItemMcSearchLookUpEdit1View.OptionsLayout.StoreAllOptions = true;
            this.repositoryItemMcSearchLookUpEdit1View.OptionsLayout.StoreAppearance = true;
            this.repositoryItemMcSearchLookUpEdit1View.OptionsLayout.StoreFormatRules = true;
            this.repositoryItemMcSearchLookUpEdit1View.OptionsMenu.EnableGroupRowMenu = true;
            this.repositoryItemMcSearchLookUpEdit1View.OptionsMenu.ShowConditionalFormattingItem = true;
            this.repositoryItemMcSearchLookUpEdit1View.OptionsMenu.ShowFooterItem = true;
            this.repositoryItemMcSearchLookUpEdit1View.OptionsMenu.ShowGroupSummaryEditorItem = true;
            this.repositoryItemMcSearchLookUpEdit1View.OptionsSelection.EnableAppearanceFocusedCell = false;
            this.repositoryItemMcSearchLookUpEdit1View.OptionsView.ColumnAutoWidth = false;
            this.repositoryItemMcSearchLookUpEdit1View.OptionsView.ColumnHeaderAutoHeight = DevExpress.Utils.DefaultBoolean.True;
            this.repositoryItemMcSearchLookUpEdit1View.OptionsView.RowAutoHeight = true;
            this.repositoryItemMcSearchLookUpEdit1View.OptionsView.ShowFooter = true;
            this.repositoryItemMcSearchLookUpEdit1View.OptionsView.ShowGroupedColumns = true;
            this.repositoryItemMcSearchLookUpEdit1View.OptionsView.ShowGroupPanel = false;
            this.repositoryItemMcSearchLookUpEdit1View.ParentFormName = null;
            this.repositoryItemMcSearchLookUpEdit1View.ReportName = null;
            this.repositoryItemMcSearchLookUpEdit1View.session = null;
            this.repositoryItemMcSearchLookUpEdit1View.SourceViewName = null;
            this.repositoryItemMcSearchLookUpEdit1View.ViewSubTitle = null;
            this.repositoryItemMcSearchLookUpEdit1View.ViewTitle = null;
            this.repositoryItemMcSearchLookUpEdit1View.XMLGridLayoutPath = null;
            // 
            // colDescription1
            // 
            this.colDescription1.AccessRoleIds = null;
            this.colDescription1.ColumnWidthRate = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.colDescription1.FieldName = "Description";
            this.colDescription1.IsVariableDisplayFormat = false;
            this.colDescription1.Name = "colDescription1";
            this.colDescription1.Visible = true;
            this.colDescription1.VisibleIndex = 0;
            this.colDescription1.Width = 730;
            // 
            // colStockId1
            // 
            this.colStockId1.AccessRoleIds = null;
            this.colStockId1.ColumnWidthRate = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.colStockId1.FieldName = "StockId";
            this.colStockId1.IsVariableDisplayFormat = false;
            this.colStockId1.Name = "colStockId1";
            this.colStockId1.Visible = true;
            this.colStockId1.VisibleIndex = 2;
            // 
            // colPartNumber2
            // 
            this.colPartNumber2.AccessRoleIds = null;
            this.colPartNumber2.ColumnWidthRate = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.colPartNumber2.FieldName = "PartNumber";
            this.colPartNumber2.IsVariableDisplayFormat = false;
            this.colPartNumber2.Name = "colPartNumber2";
            this.colPartNumber2.Visible = true;
            this.colPartNumber2.VisibleIndex = 1;
            this.colPartNumber2.Width = 144;
            // 
            // colStockGenericDescriptionId
            // 
            this.colStockGenericDescriptionId.AccessRoleIds = null;
            this.colStockGenericDescriptionId.AppearanceHeader.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F);
            this.colStockGenericDescriptionId.AppearanceHeader.Options.UseFont = true;
            this.colStockGenericDescriptionId.Caption = "Stock Generic Description";
            this.colStockGenericDescriptionId.ColumnWidthRate = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.colStockGenericDescriptionId.FieldName = "StockGenericDescriptionId";
            this.colStockGenericDescriptionId.IsVariableDisplayFormat = false;
            this.colStockGenericDescriptionId.Name = "colStockGenericDescriptionId";
            this.colStockGenericDescriptionId.OptionsColumn.AllowMerge = DevExpress.Utils.DefaultBoolean.True;
            this.colStockGenericDescriptionId.ToolTip = "Select Stock Description from List or type part of description to search particul" +
    "ar stock item";
            this.colStockGenericDescriptionId.Width = 28;
            // 
            // colDescription
            // 
            this.colDescription.AccessRoleIds = null;
            this.colDescription.AppearanceCell.Font = new System.Drawing.Font("Tahoma", 9.75F);
            this.colDescription.AppearanceCell.Options.UseFont = true;
            this.colDescription.AppearanceCell.Options.UseTextOptions = true;
            this.colDescription.AppearanceCell.TextOptions.WordWrap = DevExpress.Utils.WordWrap.Wrap;
            this.colDescription.AppearanceHeader.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F);
            this.colDescription.AppearanceHeader.Options.UseFont = true;
            this.colDescription.Caption = "Stock Description";
            this.colDescription.ColumnEdit = this.repositoryItemMemoEdit1;
            this.colDescription.ColumnWidthRate = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.colDescription.FieldName = "Description";
            this.colDescription.FieldNameSortGroup = "Description";
            this.colDescription.IsVariableDisplayFormat = false;
            this.colDescription.Name = "colDescription";
            this.colDescription.OptionsColumn.AllowEdit = false;
            this.colDescription.OptionsColumn.AllowMerge = DevExpress.Utils.DefaultBoolean.True;
            this.colDescription.OptionsColumn.AllowSort = DevExpress.Utils.DefaultBoolean.False;
            this.colDescription.OptionsColumn.FixedWidth = true;
            this.colDescription.ToolTip = "Select Stock Description from List or type part of description to search particul" +
    "ar stock item";
            this.colDescription.Visible = true;
            this.colDescription.VisibleIndex = 6;
            this.colDescription.Width = 411;
            // 
            // repositoryItemMemoEdit1
            // 
            this.repositoryItemMemoEdit1.Name = "repositoryItemMemoEdit1";
            // 
            // colBrandId
            // 
            this.colBrandId.AccessRoleIds = null;
            this.colBrandId.AppearanceHeader.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F);
            this.colBrandId.AppearanceHeader.Options.UseFont = true;
            this.colBrandId.AppearanceHeader.Options.UseTextOptions = true;
            this.colBrandId.AppearanceHeader.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.colBrandId.Caption = "Brand";
            this.colBrandId.ColumnEdit = this.repositoryItemLookUpEditBrandName;
            this.colBrandId.ColumnWidthRate = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.colBrandId.FieldName = "BrandId";
            this.colBrandId.IsVariableDisplayFormat = false;
            this.colBrandId.Name = "colBrandId";
            this.colBrandId.ToolTip = "Select Brand from List or type New Brand and press Enter to add to list";
            this.colBrandId.Visible = true;
            this.colBrandId.VisibleIndex = 9;
            this.colBrandId.Width = 57;
            // 
            // repositoryItemLookUpEditBrandName
            // 
            this.repositoryItemLookUpEditBrandName.Appearance.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.repositoryItemLookUpEditBrandName.Appearance.Options.UseFont = true;
            this.repositoryItemLookUpEditBrandName.AppearanceDropDown.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.repositoryItemLookUpEditBrandName.AppearanceDropDown.Options.UseFont = true;
            this.repositoryItemLookUpEditBrandName.AppearanceDropDownHeader.Font = new System.Drawing.Font("Tahoma", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.repositoryItemLookUpEditBrandName.AppearanceDropDownHeader.Options.UseFont = true;
            this.repositoryItemLookUpEditBrandName.AutoHeight = false;
            this.repositoryItemLookUpEditBrandName.BestFitMode = DevExpress.XtraEditors.Controls.BestFitMode.BestFitResizePopup;
            this.repositoryItemLookUpEditBrandName.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.repositoryItemLookUpEditBrandName.Columns.AddRange(new DevExpress.XtraEditors.Controls.LookUpColumnInfo[] {
            new DevExpress.XtraEditors.Controls.LookUpColumnInfo("BrandName", "Brand Name", 83, DevExpress.Utils.FormatType.None, "", true, DevExpress.Utils.HorzAlignment.Near, DevExpress.Data.ColumnSortOrder.None, DevExpress.Utils.DefaultBoolean.Default)});
            this.repositoryItemLookUpEditBrandName.DataSource = this.brandBindingSource;
            this.repositoryItemLookUpEditBrandName.DisplayMember = "BrandName";
            this.repositoryItemLookUpEditBrandName.Name = "repositoryItemLookUpEditBrandName";
            this.repositoryItemLookUpEditBrandName.NullText = "-";
            this.repositoryItemLookUpEditBrandName.TextEditStyle = DevExpress.XtraEditors.Controls.TextEditStyles.Standard;
            this.repositoryItemLookUpEditBrandName.ValueMember = "BrandId";
            this.repositoryItemLookUpEditBrandName.ProcessNewValue += new DevExpress.XtraEditors.Controls.ProcessNewValueEventHandler(this.repositoryItemLookUpEditBrandName_ProcessNewValue);
            this.repositoryItemLookUpEditBrandName.Popup += new System.EventHandler(this.repositoryItemLookUpEdit_Popup);
            // 
            // brandBindingSource
            // 
            this.brandBindingSource.DataMember = "Brand";
            this.brandBindingSource.DataSource = this.enterpriseDataset;
            // 
            // colStockPackageType
            // 
            this.colStockPackageType.AccessRoleIds = null;
            this.colStockPackageType.AppearanceHeader.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F);
            this.colStockPackageType.AppearanceHeader.Options.UseFont = true;
            this.colStockPackageType.AppearanceHeader.Options.UseTextOptions = true;
            this.colStockPackageType.AppearanceHeader.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.colStockPackageType.AppearanceHeader.TextOptions.WordWrap = DevExpress.Utils.WordWrap.Wrap;
            this.colStockPackageType.Caption = "Item UoM";
            this.colStockPackageType.ColumnEdit = this.repositoryItemLookUpEditPackageType;
            this.colStockPackageType.ColumnWidthRate = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.colStockPackageType.FieldName = "StockPackageType";
            this.colStockPackageType.IsVariableDisplayFormat = false;
            this.colStockPackageType.Name = "colStockPackageType";
            this.colStockPackageType.OptionsColumn.AllowSort = DevExpress.Utils.DefaultBoolean.False;
            this.colStockPackageType.ToolTip = "select Item Unit of Measure from list of type New Packing Type and Press Enter";
            this.colStockPackageType.Visible = true;
            this.colStockPackageType.VisibleIndex = 10;
            this.colStockPackageType.Width = 67;
            // 
            // repositoryItemLookUpEditPackageType
            // 
            this.repositoryItemLookUpEditPackageType.Appearance.Font = new System.Drawing.Font("Tahoma", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.repositoryItemLookUpEditPackageType.Appearance.Options.UseFont = true;
            this.repositoryItemLookUpEditPackageType.AppearanceDropDown.Font = new System.Drawing.Font("Tahoma", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.repositoryItemLookUpEditPackageType.AppearanceDropDown.Options.UseFont = true;
            this.repositoryItemLookUpEditPackageType.AppearanceDropDownHeader.Font = new System.Drawing.Font("Tahoma", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.repositoryItemLookUpEditPackageType.AppearanceDropDownHeader.Options.UseFont = true;
            this.repositoryItemLookUpEditPackageType.AutoHeight = false;
            this.repositoryItemLookUpEditPackageType.BestFitMode = DevExpress.XtraEditors.Controls.BestFitMode.BestFit;
            this.repositoryItemLookUpEditPackageType.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.repositoryItemLookUpEditPackageType.Columns.AddRange(new DevExpress.XtraEditors.Controls.LookUpColumnInfo[] {
            new DevExpress.XtraEditors.Controls.LookUpColumnInfo("StockPackageType", "Bundle UoM", 102, DevExpress.Utils.FormatType.None, "", true, DevExpress.Utils.HorzAlignment.Near, DevExpress.Data.ColumnSortOrder.None, DevExpress.Utils.DefaultBoolean.Default)});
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
            this.colPackageId.AccessRoleIds = null;
            this.colPackageId.AppearanceHeader.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F);
            this.colPackageId.AppearanceHeader.Options.UseFont = true;
            this.colPackageId.AppearanceHeader.Options.UseTextOptions = true;
            this.colPackageId.AppearanceHeader.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.colPackageId.AppearanceHeader.TextOptions.WordWrap = DevExpress.Utils.WordWrap.Wrap;
            this.colPackageId.Caption = "# UoM /Item";
            this.colPackageId.ColumnEdit = this.repositoryItemLookUpEditPackage;
            this.colPackageId.ColumnWidthRate = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.colPackageId.DisplayFormat.FormatString = "#,###";
            this.colPackageId.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
            this.colPackageId.FieldName = "PackageId";
            this.colPackageId.IsVariableDisplayFormat = false;
            this.colPackageId.Name = "colPackageId";
            this.colPackageId.OptionsColumn.AllowSort = DevExpress.Utils.DefaultBoolean.False;
            this.colPackageId.ToolTip = "select number of UoM per packing type or type new Value and press Enter to ADD to" +
    " list";
            this.colPackageId.Visible = true;
            this.colPackageId.VisibleIndex = 11;
            this.colPackageId.Width = 86;
            // 
            // repositoryItemLookUpEditPackage
            // 
            this.repositoryItemLookUpEditPackage.Appearance.Font = new System.Drawing.Font("Tahoma", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.repositoryItemLookUpEditPackage.Appearance.Options.UseFont = true;
            this.repositoryItemLookUpEditPackage.AppearanceDropDown.Font = new System.Drawing.Font("Tahoma", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.repositoryItemLookUpEditPackage.AppearanceDropDown.Options.UseFont = true;
            this.repositoryItemLookUpEditPackage.AppearanceDropDownHeader.Font = new System.Drawing.Font("Tahoma", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.repositoryItemLookUpEditPackage.AppearanceDropDownHeader.Options.UseFont = true;
            this.repositoryItemLookUpEditPackage.AutoHeight = false;
            this.repositoryItemLookUpEditPackage.BestFitMode = DevExpress.XtraEditors.Controls.BestFitMode.BestFit;
            this.repositoryItemLookUpEditPackage.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.repositoryItemLookUpEditPackage.Columns.AddRange(new DevExpress.XtraEditors.Controls.LookUpColumnInfo[] {
            new DevExpress.XtraEditors.Controls.LookUpColumnInfo("UnitOfMeasure", "UoM", 87, DevExpress.Utils.FormatType.None, "", true, DevExpress.Utils.HorzAlignment.Near, DevExpress.Data.ColumnSortOrder.None, DevExpress.Utils.DefaultBoolean.Default),
            new DevExpress.XtraEditors.Controls.LookUpColumnInfo("StockPackageType", "Item Type", 106, DevExpress.Utils.FormatType.None, "", true, DevExpress.Utils.HorzAlignment.Near, DevExpress.Data.ColumnSortOrder.None, DevExpress.Utils.DefaultBoolean.Default),
            new DevExpress.XtraEditors.Controls.LookUpColumnInfo("NumberOfContents", "Qty UoM", 108, DevExpress.Utils.FormatType.Custom, "####", true, DevExpress.Utils.HorzAlignment.Far, DevExpress.Data.ColumnSortOrder.None, DevExpress.Utils.DefaultBoolean.Default)});
            this.repositoryItemLookUpEditPackage.DataSource = this.packageBindingSource;
            this.repositoryItemLookUpEditPackage.DisplayFormat.FormatString = "####";
            this.repositoryItemLookUpEditPackage.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Custom;
            this.repositoryItemLookUpEditPackage.DisplayMember = "NumberOfContents";
            this.repositoryItemLookUpEditPackage.EditFormat.FormatString = "####";
            this.repositoryItemLookUpEditPackage.EditFormat.FormatType = DevExpress.Utils.FormatType.Custom;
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
            // colPackedQty
            // 
            this.colPackedQty.AccessRoleIds = null;
            this.colPackedQty.AppearanceHeader.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F);
            this.colPackedQty.AppearanceHeader.Options.UseFont = true;
            this.colPackedQty.AppearanceHeader.Options.UseTextOptions = true;
            this.colPackedQty.AppearanceHeader.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far;
            this.colPackedQty.AppearanceHeader.TextOptions.WordWrap = DevExpress.Utils.WordWrap.Wrap;
            this.colPackedQty.Caption = "Item Qty";
            this.colPackedQty.ColumnEdit = this.repositoryItemCalcEditPackQty;
            this.colPackedQty.ColumnWidthRate = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.colPackedQty.DisplayFormat.FormatString = "{0:N2}";
            this.colPackedQty.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Custom;
            this.colPackedQty.FieldName = "PackedQty";
            this.colPackedQty.IsVariableDisplayFormat = false;
            this.colPackedQty.Name = "colPackedQty";
            this.colPackedQty.Summary.AddRange(new DevExpress.XtraGrid.GridSummaryItem[] {
            new DevExpress.XtraGrid.GridColumnSummaryItem(DevExpress.Data.SummaryItemType.Sum, "PackedQty", "{0:n2}")});
            this.colPackedQty.ToolTip = "Enter Quantity per packing type";
            this.colPackedQty.Visible = true;
            this.colPackedQty.VisibleIndex = 12;
            this.colPackedQty.Width = 55;
            // 
            // repositoryItemCalcEditPackQty
            // 
            this.repositoryItemCalcEditPackQty.AutoHeight = false;
            this.repositoryItemCalcEditPackQty.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.repositoryItemCalcEditPackQty.Name = "repositoryItemCalcEditPackQty";
            this.repositoryItemCalcEditPackQty.EditValueChanged += new System.EventHandler(this.repositoryItemCalcEditPackQty_EditValueChanged);
            // 
            // colPackedUnitCost
            // 
            this.colPackedUnitCost.AccessRoleIds = null;
            this.colPackedUnitCost.AppearanceHeader.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F);
            this.colPackedUnitCost.AppearanceHeader.Options.UseFont = true;
            this.colPackedUnitCost.AppearanceHeader.Options.UseTextOptions = true;
            this.colPackedUnitCost.AppearanceHeader.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far;
            this.colPackedUnitCost.AppearanceHeader.TextOptions.WordWrap = DevExpress.Utils.WordWrap.Wrap;
            this.colPackedUnitCost.Caption = "Item Unit Cost";
            this.colPackedUnitCost.ColumnEdit = this.repositoryItemCalcEditPackUcost;
            this.colPackedUnitCost.ColumnWidthRate = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.colPackedUnitCost.DisplayFormat.FormatString = "{0:n2}";
            this.colPackedUnitCost.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Custom;
            this.colPackedUnitCost.FieldName = "PackedUnitCost";
            this.colPackedUnitCost.IsVariableDisplayFormat = false;
            this.colPackedUnitCost.Name = "colPackedUnitCost";
            this.colPackedUnitCost.Summary.AddRange(new DevExpress.XtraGrid.GridSummaryItem[] {
            new DevExpress.XtraGrid.GridColumnSummaryItem(DevExpress.Data.SummaryItemType.Average, "PackedUnitCost", "{0:n2}")});
            this.colPackedUnitCost.ToolTip = "Enter cost per packing type";
            this.colPackedUnitCost.Visible = true;
            this.colPackedUnitCost.VisibleIndex = 13;
            this.colPackedUnitCost.Width = 77;
            // 
            // repositoryItemCalcEditPackUcost
            // 
            this.repositoryItemCalcEditPackUcost.AutoHeight = false;
            this.repositoryItemCalcEditPackUcost.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.repositoryItemCalcEditPackUcost.Name = "repositoryItemCalcEditPackUcost";
            this.repositoryItemCalcEditPackUcost.NullText = "-";
            this.repositoryItemCalcEditPackUcost.EditValueChanged += new System.EventHandler(this.repositoryItemCalcEditPackUcost_EditValueChanged);
            // 
            // colPackedTotalCost
            // 
            this.colPackedTotalCost.AccessRoleIds = null;
            this.colPackedTotalCost.AppearanceHeader.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F);
            this.colPackedTotalCost.AppearanceHeader.Options.UseFont = true;
            this.colPackedTotalCost.AppearanceHeader.Options.UseTextOptions = true;
            this.colPackedTotalCost.AppearanceHeader.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far;
            this.colPackedTotalCost.AppearanceHeader.TextOptions.WordWrap = DevExpress.Utils.WordWrap.Wrap;
            this.colPackedTotalCost.Caption = "Item Total Cost";
            this.colPackedTotalCost.ColumnWidthRate = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.colPackedTotalCost.DisplayFormat.FormatString = "{0:N2}";
            this.colPackedTotalCost.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Custom;
            this.colPackedTotalCost.FieldName = "PackedTotalCost";
            this.colPackedTotalCost.IsVariableDisplayFormat = false;
            this.colPackedTotalCost.Name = "colPackedTotalCost";
            this.colPackedTotalCost.OptionsColumn.AllowEdit = false;
            this.colPackedTotalCost.Summary.AddRange(new DevExpress.XtraGrid.GridSummaryItem[] {
            new DevExpress.XtraGrid.GridColumnSummaryItem(DevExpress.Data.SummaryItemType.Sum, "PackedTotalCost", "{0:n2}")});
            this.colPackedTotalCost.Visible = true;
            this.colPackedTotalCost.VisibleIndex = 17;
            this.colPackedTotalCost.Width = 82;
            // 
            // colPackedUnitCostTaxExcluded
            // 
            this.colPackedUnitCostTaxExcluded.AccessRoleIds = null;
            this.colPackedUnitCostTaxExcluded.AppearanceHeader.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F);
            this.colPackedUnitCostTaxExcluded.AppearanceHeader.Options.UseFont = true;
            this.colPackedUnitCostTaxExcluded.Caption = "Item Unit Cost w/o Tax";
            this.colPackedUnitCostTaxExcluded.ColumnWidthRate = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.colPackedUnitCostTaxExcluded.DisplayFormat.FormatString = "{0:n2}";
            this.colPackedUnitCostTaxExcluded.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Custom;
            this.colPackedUnitCostTaxExcluded.FieldName = "PackedUnitCostTaxExcluded";
            this.colPackedUnitCostTaxExcluded.IsVariableDisplayFormat = false;
            this.colPackedUnitCostTaxExcluded.Name = "colPackedUnitCostTaxExcluded";
            this.colPackedUnitCostTaxExcluded.OptionsColumn.AllowEdit = false;
            this.colPackedUnitCostTaxExcluded.Visible = true;
            this.colPackedUnitCostTaxExcluded.VisibleIndex = 14;
            this.colPackedUnitCostTaxExcluded.Width = 119;
            // 
            // colPackedUnitCostTaxIncluded
            // 
            this.colPackedUnitCostTaxIncluded.AccessRoleIds = null;
            this.colPackedUnitCostTaxIncluded.AppearanceHeader.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F);
            this.colPackedUnitCostTaxIncluded.AppearanceHeader.Options.UseFont = true;
            this.colPackedUnitCostTaxIncluded.Caption = "Item Unit Cost w/ Tax";
            this.colPackedUnitCostTaxIncluded.ColumnWidthRate = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.colPackedUnitCostTaxIncluded.DisplayFormat.FormatString = "{0:n2}";
            this.colPackedUnitCostTaxIncluded.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Custom;
            this.colPackedUnitCostTaxIncluded.FieldName = "PackedUnitCostTaxIncluded";
            this.colPackedUnitCostTaxIncluded.IsVariableDisplayFormat = false;
            this.colPackedUnitCostTaxIncluded.Name = "colPackedUnitCostTaxIncluded";
            this.colPackedUnitCostTaxIncluded.OptionsColumn.AllowEdit = false;
            this.colPackedUnitCostTaxIncluded.Visible = true;
            this.colPackedUnitCostTaxIncluded.VisibleIndex = 16;
            this.colPackedUnitCostTaxIncluded.Width = 113;
            // 
            // colPackedTotalCostTaxExcluded
            // 
            this.colPackedTotalCostTaxExcluded.AccessRoleIds = null;
            this.colPackedTotalCostTaxExcluded.AppearanceHeader.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F);
            this.colPackedTotalCostTaxExcluded.AppearanceHeader.Options.UseFont = true;
            this.colPackedTotalCostTaxExcluded.Caption = "Item Total Cost w/o Tax";
            this.colPackedTotalCostTaxExcluded.ColumnWidthRate = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.colPackedTotalCostTaxExcluded.DisplayFormat.FormatString = "{0:n2}";
            this.colPackedTotalCostTaxExcluded.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Custom;
            this.colPackedTotalCostTaxExcluded.FieldName = "PackedTotalCostTaxExcluded";
            this.colPackedTotalCostTaxExcluded.IsVariableDisplayFormat = false;
            this.colPackedTotalCostTaxExcluded.Name = "colPackedTotalCostTaxExcluded";
            this.colPackedTotalCostTaxExcluded.OptionsColumn.AllowEdit = false;
            this.colPackedTotalCostTaxExcluded.Summary.AddRange(new DevExpress.XtraGrid.GridSummaryItem[] {
            new DevExpress.XtraGrid.GridColumnSummaryItem(DevExpress.Data.SummaryItemType.Sum, "PackedTotalCostTaxExcluded", "{0:n2)")});
            this.colPackedTotalCostTaxExcluded.Visible = true;
            this.colPackedTotalCostTaxExcluded.VisibleIndex = 18;
            this.colPackedTotalCostTaxExcluded.Width = 124;
            // 
            // colPackedUnitCostTax
            // 
            this.colPackedUnitCostTax.AccessRoleIds = null;
            this.colPackedUnitCostTax.AppearanceHeader.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F);
            this.colPackedUnitCostTax.AppearanceHeader.Options.UseFont = true;
            this.colPackedUnitCostTax.Caption = "Item Cost Tax";
            this.colPackedUnitCostTax.ColumnWidthRate = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.colPackedUnitCostTax.DisplayFormat.FormatString = "{0:n2}";
            this.colPackedUnitCostTax.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Custom;
            this.colPackedUnitCostTax.FieldName = "PackedUnitCostTax";
            this.colPackedUnitCostTax.IsVariableDisplayFormat = false;
            this.colPackedUnitCostTax.Name = "colPackedUnitCostTax";
            this.colPackedUnitCostTax.OptionsColumn.AllowEdit = false;
            this.colPackedUnitCostTax.Visible = true;
            this.colPackedUnitCostTax.VisibleIndex = 15;
            // 
            // colPackedTotalCostTaxIncluded
            // 
            this.colPackedTotalCostTaxIncluded.AccessRoleIds = null;
            this.colPackedTotalCostTaxIncluded.AppearanceHeader.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F);
            this.colPackedTotalCostTaxIncluded.AppearanceHeader.Options.UseFont = true;
            this.colPackedTotalCostTaxIncluded.Caption = "Item Total Cost w/ Tax";
            this.colPackedTotalCostTaxIncluded.ColumnWidthRate = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.colPackedTotalCostTaxIncluded.DisplayFormat.FormatString = "{0:n2}";
            this.colPackedTotalCostTaxIncluded.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Custom;
            this.colPackedTotalCostTaxIncluded.FieldName = "PackedTotalCostTaxIncluded";
            this.colPackedTotalCostTaxIncluded.IsVariableDisplayFormat = false;
            this.colPackedTotalCostTaxIncluded.Name = "colPackedTotalCostTaxIncluded";
            this.colPackedTotalCostTaxIncluded.OptionsColumn.AllowEdit = false;
            this.colPackedTotalCostTaxIncluded.Summary.AddRange(new DevExpress.XtraGrid.GridSummaryItem[] {
            new DevExpress.XtraGrid.GridColumnSummaryItem(DevExpress.Data.SummaryItemType.Sum, "PackedTotalCostTaxIncluded", "{0:n2)")});
            this.colPackedTotalCostTaxIncluded.Visible = true;
            this.colPackedTotalCostTaxIncluded.VisibleIndex = 19;
            this.colPackedTotalCostTaxIncluded.Width = 118;
            // 
            // colQuantity
            // 
            this.colQuantity.AccessRoleIds = null;
            this.colQuantity.AppearanceHeader.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F);
            this.colQuantity.AppearanceHeader.Options.UseFont = true;
            this.colQuantity.AppearanceHeader.Options.UseTextOptions = true;
            this.colQuantity.AppearanceHeader.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far;
            this.colQuantity.AppearanceHeader.TextOptions.WordWrap = DevExpress.Utils.WordWrap.Wrap;
            this.colQuantity.Caption = "UoM Qty";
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
            this.colQuantity.Summary.AddRange(new DevExpress.XtraGrid.GridSummaryItem[] {
            new DevExpress.XtraGrid.GridColumnSummaryItem(DevExpress.Data.SummaryItemType.Sum, "Quantity", "{0:n2}")});
            this.colQuantity.ToolTip = "Enter Quantity per UoM";
            this.colQuantity.Visible = true;
            this.colQuantity.VisibleIndex = 20;
            this.colQuantity.Width = 59;
            // 
            // colUnitCost
            // 
            this.colUnitCost.AccessRoleIds = null;
            this.colUnitCost.AppearanceHeader.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F);
            this.colUnitCost.AppearanceHeader.Options.UseFont = true;
            this.colUnitCost.AppearanceHeader.Options.UseTextOptions = true;
            this.colUnitCost.AppearanceHeader.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far;
            this.colUnitCost.AppearanceHeader.TextOptions.WordWrap = DevExpress.Utils.WordWrap.Wrap;
            this.colUnitCost.Caption = "UoM Unit Cost";
            this.colUnitCost.ColumnEdit = this.repositoryItemCalcEditUnitCost;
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
            this.colUnitCost.OptionsColumn.AllowSort = DevExpress.Utils.DefaultBoolean.False;
            this.colUnitCost.Summary.AddRange(new DevExpress.XtraGrid.GridSummaryItem[] {
            new DevExpress.XtraGrid.GridColumnSummaryItem(DevExpress.Data.SummaryItemType.Average, "UnitCost", "{0:n2}")});
            this.colUnitCost.ToolTip = "Enter Cost per UoM";
            this.colUnitCost.Visible = true;
            this.colUnitCost.VisibleIndex = 21;
            this.colUnitCost.Width = 93;
            // 
            // repositoryItemCalcEditUnitCost
            // 
            this.repositoryItemCalcEditUnitCost.AutoHeight = false;
            this.repositoryItemCalcEditUnitCost.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.repositoryItemCalcEditUnitCost.Name = "repositoryItemCalcEditUnitCost";
            this.repositoryItemCalcEditUnitCost.NullText = "-";
            this.repositoryItemCalcEditUnitCost.ValueChanged += new System.EventHandler(this.repositoryItemCalcEditUnitCost_ValueChanged);
            this.repositoryItemCalcEditUnitCost.EditValueChanged += new System.EventHandler(this.repositoryItemCalcEditUnitCost_ValueChanged);
            // 
            // colTotalCost
            // 
            this.colTotalCost.AccessRoleIds = null;
            this.colTotalCost.AppearanceHeader.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F);
            this.colTotalCost.AppearanceHeader.Options.UseFont = true;
            this.colTotalCost.AppearanceHeader.Options.UseTextOptions = true;
            this.colTotalCost.AppearanceHeader.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far;
            this.colTotalCost.AppearanceHeader.TextOptions.WordWrap = DevExpress.Utils.WordWrap.Wrap;
            this.colTotalCost.Caption = "UoM Total Cost";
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
            this.colTotalCost.OptionsColumn.AllowSort = DevExpress.Utils.DefaultBoolean.False;
            this.colTotalCost.OptionsColumn.ReadOnly = true;
            this.colTotalCost.Summary.AddRange(new DevExpress.XtraGrid.GridSummaryItem[] {
            new DevExpress.XtraGrid.GridColumnSummaryItem(DevExpress.Data.SummaryItemType.Sum, "TotalCost", "{0:n2}")});
            this.colTotalCost.Visible = true;
            this.colTotalCost.VisibleIndex = 25;
            this.colTotalCost.Width = 99;
            // 
            // colSpecs
            // 
            this.colSpecs.AccessRoleIds = null;
            this.colSpecs.AppearanceHeader.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F);
            this.colSpecs.AppearanceHeader.Options.UseFont = true;
            this.colSpecs.Caption = "Other Specs";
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
            this.colSpecs.VisibleIndex = 7;
            this.colSpecs.Width = 65;
            // 
            // colStockViewId
            // 
            this.colStockViewId.AccessRoleIds = null;
            this.colStockViewId.AppearanceHeader.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F);
            this.colStockViewId.AppearanceHeader.Options.UseFont = true;
            this.colStockViewId.Caption = "StockInv#";
            this.colStockViewId.ColumnEdit = this.repositoryItemSearchLookUpEditGenericStock;
            this.colStockViewId.ColumnWidthRate = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.colStockViewId.FieldName = "StockViewId";
            this.colStockViewId.IsVariableDisplayFormat = false;
            this.colStockViewId.Name = "colStockViewId";
            this.colStockViewId.Visible = true;
            this.colStockViewId.VisibleIndex = 5;
            this.colStockViewId.Width = 57;
            // 
            // repositoryItemSearchLookUpEditGenericStock
            // 
            this.repositoryItemSearchLookUpEditGenericStock.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.repositoryItemSearchLookUpEditGenericStock.DataSource = this.stockViewBindingSource;
            this.repositoryItemSearchLookUpEditGenericStock.DisplayMember = "Description";
            this.repositoryItemSearchLookUpEditGenericStock.Name = "repositoryItemSearchLookUpEditGenericStock";
            this.repositoryItemSearchLookUpEditGenericStock.NullText = "-";
            this.repositoryItemSearchLookUpEditGenericStock.PopupView = this.repositoryItemSearchLookUpEditStockView;
            this.repositoryItemSearchLookUpEditGenericStock.ShowAddNewButton = true;
            this.repositoryItemSearchLookUpEditGenericStock.ValueMember = "StockViewId";
            this.repositoryItemSearchLookUpEditGenericStock.AddNewValue += new DevExpress.XtraEditors.Controls.AddNewValueEventHandler(this.repositoryItemSearchLookUpEditGenericStock_AddNewValue);
            this.repositoryItemSearchLookUpEditGenericStock.CloseUp += new DevExpress.XtraEditors.Controls.CloseUpEventHandler(this.repositoryItemLookUpEdit_CloseUp);
            this.repositoryItemSearchLookUpEditGenericStock.Popup += new System.EventHandler(this.repositoryItemLookUpEdit_Popup);
            this.repositoryItemSearchLookUpEditGenericStock.EditValueChanged += new System.EventHandler(this.repositoryItemSearchLookUpEditGenericStock_EditValueChanged);
            // 
            // stockViewBindingSource
            // 
            this.stockViewBindingSource.DataMember = "StockView";
            this.stockViewBindingSource.DataSource = this.enterpriseDataset;
            this.stockViewBindingSource.Sort = "Description";
            // 
            // repositoryItemSearchLookUpEditStockView
            // 
            this.repositoryItemSearchLookUpEditStockView.Appearance.Row.Font = new System.Drawing.Font("Tahoma", 9.75F);
            this.repositoryItemSearchLookUpEditStockView.Appearance.Row.Options.UseFont = true;
            this.repositoryItemSearchLookUpEditStockView.Columns.AddRange(new DevExpress.XtraGrid.Columns.GridColumn[] {
            this.gridColumn1,
            this.gridColumnStockId,
            this.gridColumn3,
            this.gridColumn4,
            this.colStockCategoryId,
            this.colStockClassId,
            this.colCategoryName,
            this.colClassName,
            this.colStockViewId1});
            this.repositoryItemSearchLookUpEditStockView.DetailHeight = 284;
            this.repositoryItemSearchLookUpEditStockView.FocusRectStyle = DevExpress.XtraGrid.Views.Grid.DrawFocusRectStyle.RowFocus;
            this.repositoryItemSearchLookUpEditStockView.Name = "repositoryItemSearchLookUpEditStockView";
            this.repositoryItemSearchLookUpEditStockView.OptionsSelection.EnableAppearanceFocusedCell = false;
            this.repositoryItemSearchLookUpEditStockView.OptionsView.ShowGroupPanel = false;
            this.repositoryItemSearchLookUpEditStockView.PaintStyleName = "WindowsXP";
            this.repositoryItemSearchLookUpEditStockView.RowClick += new DevExpress.XtraGrid.Views.Grid.RowClickEventHandler(this.repositoryItemSearchLookUpEditStockView_RowClick);
            this.repositoryItemSearchLookUpEditStockView.RowCellClick += new DevExpress.XtraGrid.Views.Grid.RowCellClickEventHandler(this.repositoryItemSearchLookUpEditStockView_RowCellClick);
            // 
            // gridColumn1
            // 
            this.gridColumn1.AccessRoleIds = null;
            this.gridColumn1.Caption = "GenStockID#";
            this.gridColumn1.ColumnWidthRate = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.gridColumn1.FieldName = "StockGenericDescriptionId";
            this.gridColumn1.IsVariableDisplayFormat = false;
            this.gridColumn1.MinWidth = 17;
            this.gridColumn1.Name = "gridColumn1";
            this.gridColumn1.Visible = true;
            this.gridColumn1.VisibleIndex = 0;
            this.gridColumn1.Width = 71;
            // 
            // gridColumnStockId
            // 
            this.gridColumnStockId.AccessRoleIds = null;
            this.gridColumnStockId.Caption = "StockID#";
            this.gridColumnStockId.ColumnWidthRate = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.gridColumnStockId.FieldName = "StockId";
            this.gridColumnStockId.IsVariableDisplayFormat = false;
            this.gridColumnStockId.MinWidth = 17;
            this.gridColumnStockId.Name = "gridColumnStockId";
            this.gridColumnStockId.Visible = true;
            this.gridColumnStockId.VisibleIndex = 1;
            this.gridColumnStockId.Width = 57;
            // 
            // gridColumn3
            // 
            this.gridColumn3.AccessRoleIds = null;
            this.gridColumn3.ColumnWidthRate = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.gridColumn3.FieldName = "Description";
            this.gridColumn3.IsVariableDisplayFormat = false;
            this.gridColumn3.MinWidth = 17;
            this.gridColumn3.Name = "gridColumn3";
            this.gridColumn3.OptionsColumn.ReadOnly = true;
            this.gridColumn3.Visible = true;
            this.gridColumn3.VisibleIndex = 2;
            this.gridColumn3.Width = 585;
            // 
            // gridColumn4
            // 
            this.gridColumn4.AccessRoleIds = null;
            this.gridColumn4.ColumnWidthRate = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.gridColumn4.FieldName = "UnitOfMeasure";
            this.gridColumn4.IsVariableDisplayFormat = false;
            this.gridColumn4.MinWidth = 17;
            this.gridColumn4.Name = "gridColumn4";
            this.gridColumn4.Visible = true;
            this.gridColumn4.VisibleIndex = 3;
            this.gridColumn4.Width = 163;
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
            this.colStockCategoryId.MinWidth = 17;
            this.colStockCategoryId.Name = "colStockCategoryId";
            this.colStockCategoryId.Width = 121;
            // 
            // colStockClassId
            // 
            this.colStockClassId.AccessRoleIds = null;
            this.colStockClassId.ColumnWidthRate = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.colStockClassId.FieldName = "StockClassId";
            this.colStockClassId.IsVariableDisplayFormat = false;
            this.colStockClassId.MinWidth = 17;
            this.colStockClassId.Name = "colStockClassId";
            this.colStockClassId.Width = 121;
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
            this.colCategoryName.MinWidth = 17;
            this.colCategoryName.Name = "colCategoryName";
            this.colCategoryName.Width = 121;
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
            this.colClassName.MinWidth = 17;
            this.colClassName.Name = "colClassName";
            this.colClassName.Width = 138;
            // 
            // colStockViewId1
            // 
            this.colStockViewId1.AccessRoleIds = null;
            this.colStockViewId1.ColumnWidthRate = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.colStockViewId1.FieldName = "StockViewId";
            this.colStockViewId1.IsVariableDisplayFormat = false;
            this.colStockViewId1.MinWidth = 17;
            this.colStockViewId1.Name = "colStockViewId1";
            this.colStockViewId1.Visible = true;
            this.colStockViewId1.VisibleIndex = 4;
            this.colStockViewId1.Width = 64;
            // 
            // colIsForWholsale
            // 
            this.colIsForWholsale.AccessRoleIds = null;
            this.colIsForWholsale.AppearanceHeader.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F);
            this.colIsForWholsale.AppearanceHeader.Options.UseFont = true;
            this.colIsForWholsale.ColumnWidthRate = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.colIsForWholsale.FieldName = "IsForWholsale";
            this.colIsForWholsale.IsVariableDisplayFormat = false;
            this.colIsForWholsale.Name = "colIsForWholsale";
            this.colIsForWholsale.Width = 81;
            // 
            // colIsForRetail
            // 
            this.colIsForRetail.AccessRoleIds = null;
            this.colIsForRetail.AppearanceHeader.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F);
            this.colIsForRetail.AppearanceHeader.Options.UseFont = true;
            this.colIsForRetail.ColumnWidthRate = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.colIsForRetail.FieldName = "IsForRetail";
            this.colIsForRetail.IsVariableDisplayFormat = false;
            this.colIsForRetail.Name = "colIsForRetail";
            this.colIsForRetail.Width = 65;
            // 
            // colInventoryId
            // 
            this.colInventoryId.AccessRoleIds = null;
            this.colInventoryId.AppearanceHeader.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F);
            this.colInventoryId.AppearanceHeader.Options.UseFont = true;
            this.colInventoryId.ColumnWidthRate = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.colInventoryId.FieldName = "InventoryId";
            this.colInventoryId.IsVariableDisplayFormat = false;
            this.colInventoryId.Name = "colInventoryId";
            // 
            // colVAT_InputAmount
            // 
            this.colVAT_InputAmount.AccessRoleIds = null;
            this.colVAT_InputAmount.AppearanceHeader.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F);
            this.colVAT_InputAmount.AppearanceHeader.Options.UseFont = true;
            this.colVAT_InputAmount.Caption = "Input VAT";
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
            this.colVAT_InputAmount.OptionsColumn.AllowEdit = false;
            this.colVAT_InputAmount.Width = 58;
            // 
            // colFreightIn
            // 
            this.colFreightIn.AccessRoleIds = null;
            this.colFreightIn.AppearanceHeader.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F);
            this.colFreightIn.AppearanceHeader.Options.UseFont = true;
            this.colFreightIn.ColumnWidthRate = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.colFreightIn.DisplayFormat.FormatString = "{0:n2}";
            this.colFreightIn.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Custom;
            this.colFreightIn.FieldName = "FreightIn";
            this.colFreightIn.IsVariableDisplayFormat = false;
            this.colFreightIn.Name = "colFreightIn";
            this.colFreightIn.Width = 55;
            // 
            // colIsTaxIncluded
            // 
            this.colIsTaxIncluded.AccessRoleIds = null;
            this.colIsTaxIncluded.AppearanceHeader.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F);
            this.colIsTaxIncluded.AppearanceHeader.Options.UseFont = true;
            this.colIsTaxIncluded.Caption = "Is VAT?";
            this.colIsTaxIncluded.ColumnEdit = this.repositoryItemCheckEditIsTaxIncluded;
            this.colIsTaxIncluded.ColumnWidthRate = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.colIsTaxIncluded.FieldName = "IsTaxIncluded";
            this.colIsTaxIncluded.IsVariableDisplayFormat = false;
            this.colIsTaxIncluded.Name = "colIsTaxIncluded";
            this.colIsTaxIncluded.Visible = true;
            this.colIsTaxIncluded.VisibleIndex = 2;
            this.colIsTaxIncluded.Width = 69;
            // 
            // repositoryItemCheckEditIsTaxIncluded
            // 
            this.repositoryItemCheckEditIsTaxIncluded.AutoHeight = false;
            this.repositoryItemCheckEditIsTaxIncluded.Name = "repositoryItemCheckEditIsTaxIncluded";
            this.repositoryItemCheckEditIsTaxIncluded.CheckStateChanged += new System.EventHandler(this.repositoryItemCheckEditIsTaxIncluded_CheckStateChanged);
            // 
            // colTotalCostTaxExcluded
            // 
            this.colTotalCostTaxExcluded.AccessRoleIds = null;
            this.colTotalCostTaxExcluded.AppearanceHeader.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F);
            this.colTotalCostTaxExcluded.AppearanceHeader.Options.UseFont = true;
            this.colTotalCostTaxExcluded.Caption = "UoM Total Cost w/o Tax";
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
            this.colTotalCostTaxExcluded.OptionsColumn.ReadOnly = true;
            this.colTotalCostTaxExcluded.Summary.AddRange(new DevExpress.XtraGrid.GridSummaryItem[] {
            new DevExpress.XtraGrid.GridColumnSummaryItem(DevExpress.Data.SummaryItemType.Sum, "TotalCostTaxExcluded", "{0:n2}")});
            this.colTotalCostTaxExcluded.Width = 123;
            // 
            // colTotalCostTaxIncluded
            // 
            this.colTotalCostTaxIncluded.AccessRoleIds = null;
            this.colTotalCostTaxIncluded.AppearanceHeader.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F);
            this.colTotalCostTaxIncluded.AppearanceHeader.Options.UseFont = true;
            this.colTotalCostTaxIncluded.Caption = "UoM Total Cost w/ Tax";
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
            this.colTotalCostTaxIncluded.OptionsColumn.ReadOnly = true;
            this.colTotalCostTaxIncluded.Summary.AddRange(new DevExpress.XtraGrid.GridSummaryItem[] {
            new DevExpress.XtraGrid.GridColumnSummaryItem(DevExpress.Data.SummaryItemType.Sum, "TotalCostTaxIncluded", "{0:n2}")});
            this.colTotalCostTaxIncluded.Width = 117;
            // 
            // colUnitCostTaxExcluded
            // 
            this.colUnitCostTaxExcluded.AccessRoleIds = null;
            this.colUnitCostTaxExcluded.AppearanceHeader.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F);
            this.colUnitCostTaxExcluded.AppearanceHeader.Options.UseFont = true;
            this.colUnitCostTaxExcluded.Caption = "UoM Unit Cost w/o Tax";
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
            this.colUnitCostTaxExcluded.OptionsColumn.AllowEdit = false;
            this.colUnitCostTaxExcluded.OptionsColumn.ReadOnly = true;
            this.colUnitCostTaxExcluded.Visible = true;
            this.colUnitCostTaxExcluded.VisibleIndex = 22;
            this.colUnitCostTaxExcluded.Width = 119;
            // 
            // colUnitCostTaxIncluded
            // 
            this.colUnitCostTaxIncluded.AccessRoleIds = null;
            this.colUnitCostTaxIncluded.AppearanceHeader.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F);
            this.colUnitCostTaxIncluded.AppearanceHeader.Options.UseFont = true;
            this.colUnitCostTaxIncluded.Caption = "UoM Unit Cost w/ Tax";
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
            this.colUnitCostTaxIncluded.OptionsColumn.AllowEdit = false;
            this.colUnitCostTaxIncluded.OptionsColumn.ReadOnly = true;
            this.colUnitCostTaxIncluded.Visible = true;
            this.colUnitCostTaxIncluded.VisibleIndex = 24;
            this.colUnitCostTaxIncluded.Width = 113;
            // 
            // colUnitCostIsTaxIncluded
            // 
            this.colUnitCostIsTaxIncluded.AccessRoleIds = null;
            this.colUnitCostIsTaxIncluded.AppearanceHeader.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F);
            this.colUnitCostIsTaxIncluded.AppearanceHeader.Options.UseFont = true;
            this.colUnitCostIsTaxIncluded.Caption = "Unit Cost w/ VAT?";
            this.colUnitCostIsTaxIncluded.ColumnEdit = this.repositoryItemCheckEditUnitCostIsTaxIncluded;
            this.colUnitCostIsTaxIncluded.ColumnWidthRate = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.colUnitCostIsTaxIncluded.FieldName = "UnitCostIsTaxIncluded";
            this.colUnitCostIsTaxIncluded.IsVariableDisplayFormat = false;
            this.colUnitCostIsTaxIncluded.Name = "colUnitCostIsTaxIncluded";
            this.colUnitCostIsTaxIncluded.Visible = true;
            this.colUnitCostIsTaxIncluded.VisibleIndex = 3;
            this.colUnitCostIsTaxIncluded.Width = 69;
            // 
            // repositoryItemCheckEditUnitCostIsTaxIncluded
            // 
            this.repositoryItemCheckEditUnitCostIsTaxIncluded.AutoHeight = false;
            this.repositoryItemCheckEditUnitCostIsTaxIncluded.Name = "repositoryItemCheckEditUnitCostIsTaxIncluded";
            this.repositoryItemCheckEditUnitCostIsTaxIncluded.CheckedChanged += new System.EventHandler(this.repositoryItemCheckEditUnitCostIsTaxIncluded_CheckedChanged);
            this.repositoryItemCheckEditUnitCostIsTaxIncluded.CheckStateChanged += new System.EventHandler(this.repositoryItemCheckEditUnitCostIsTaxIncluded_CheckStateChanged);
            // 
            // colUnitCostTax
            // 
            this.colUnitCostTax.AccessRoleIds = null;
            this.colUnitCostTax.AppearanceHeader.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F);
            this.colUnitCostTax.AppearanceHeader.Options.UseFont = true;
            this.colUnitCostTax.Caption = "UoM Unit Cost Tax";
            this.colUnitCostTax.ColumnWidthRate = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.colUnitCostTax.DisplayFormat.FormatString = "{0:n2}";
            this.colUnitCostTax.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Custom;
            this.colUnitCostTax.FieldName = "UnitCostTax";
            this.colUnitCostTax.IsVariableDisplayFormat = false;
            this.colUnitCostTax.Name = "colUnitCostTax";
            this.colUnitCostTax.OptionsColumn.AllowEdit = false;
            this.colUnitCostTax.Visible = true;
            this.colUnitCostTax.VisibleIndex = 23;
            this.colUnitCostTax.Width = 97;
            // 
            // colRemarks
            // 
            this.colRemarks.AccessRoleIds = null;
            this.colRemarks.AppearanceHeader.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F);
            this.colRemarks.AppearanceHeader.Options.UseFont = true;
            this.colRemarks.ColumnWidthRate = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.colRemarks.FieldName = "Remarks";
            this.colRemarks.IsVariableDisplayFormat = false;
            this.colRemarks.Name = "colRemarks";
            this.colRemarks.Width = 49;
            // 
            // colDeliveryPlace
            // 
            this.colDeliveryPlace.AccessRoleIds = null;
            this.colDeliveryPlace.AppearanceHeader.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F);
            this.colDeliveryPlace.AppearanceHeader.Options.UseFont = true;
            this.colDeliveryPlace.ColumnWidthRate = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.colDeliveryPlace.FieldName = "DeliveryPlace";
            this.colDeliveryPlace.IsVariableDisplayFormat = false;
            this.colDeliveryPlace.Name = "colDeliveryPlace";
            this.colDeliveryPlace.Width = 74;
            // 
            // colDiscount
            // 
            this.colDiscount.AccessRoleIds = null;
            this.colDiscount.AppearanceHeader.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F);
            this.colDiscount.AppearanceHeader.Options.UseFont = true;
            this.colDiscount.ColumnEdit = this.repositoryItemCalcEditPercentDiscount;
            this.colDiscount.ColumnWidthRate = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.colDiscount.FieldName = "Discount";
            this.colDiscount.IsVariableDisplayFormat = false;
            this.colDiscount.Name = "colDiscount";
            this.colDiscount.Width = 49;
            // 
            // repositoryItemCalcEditPercentDiscount
            // 
            this.repositoryItemCalcEditPercentDiscount.AutoHeight = false;
            this.repositoryItemCalcEditPercentDiscount.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.repositoryItemCalcEditPercentDiscount.Name = "repositoryItemCalcEditPercentDiscount";
            this.repositoryItemCalcEditPercentDiscount.EditValueChanged += new System.EventHandler(this.repositoryItemCalcEditPercentDiscount_EditValueChanged);
            // 
            // colPartNumber1
            // 
            this.colPartNumber1.AccessRoleIds = null;
            this.colPartNumber1.ColumnWidthRate = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.colPartNumber1.FieldName = "PartNumber";
            this.colPartNumber1.IsVariableDisplayFormat = false;
            this.colPartNumber1.Name = "colPartNumber1";
            // 
            // colRetailPrice
            // 
            this.colRetailPrice.AccessRoleIds = null;
            this.colRetailPrice.Caption = "Suggest Retail Price";
            this.colRetailPrice.ColumnEdit = this.repositoryItemCalcEditRetailPrice;
            this.colRetailPrice.ColumnWidthRate = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.colRetailPrice.DisplayFormat.FormatString = "{0:n2}";
            this.colRetailPrice.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Custom;
            this.colRetailPrice.FieldName = "RetailPrice";
            this.colRetailPrice.IsVariableDisplayFormat = false;
            this.colRetailPrice.Name = "colRetailPrice";
            // 
            // repositoryItemCalcEditRetailPrice
            // 
            this.repositoryItemCalcEditRetailPrice.AutoHeight = false;
            this.repositoryItemCalcEditRetailPrice.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.repositoryItemCalcEditRetailPrice.Name = "repositoryItemCalcEditRetailPrice";
            this.repositoryItemCalcEditRetailPrice.EditValueChanged += new System.EventHandler(this.repositoryItemCalcEditRetailPrice_EditValueChanged);
            // 
            // colUnitPriceDiscount
            // 
            this.colUnitPriceDiscount.AccessRoleIds = null;
            this.colUnitPriceDiscount.ColumnWidthRate = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.colUnitPriceDiscount.DisplayFormat.FormatString = "{0:n2}";
            this.colUnitPriceDiscount.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Custom;
            this.colUnitPriceDiscount.FieldName = "UnitPriceDiscount";
            this.colUnitPriceDiscount.IsVariableDisplayFormat = false;
            this.colUnitPriceDiscount.Name = "colUnitPriceDiscount";
            // 
            // colPurchaseRequestBranchId
            // 
            this.colPurchaseRequestBranchId.AccessRoleIds = null;
            this.colPurchaseRequestBranchId.Caption = "PR Branch";
            this.colPurchaseRequestBranchId.ColumnEdit = this.repositoryItemMcSearchLookUpEditPRBranch;
            this.colPurchaseRequestBranchId.ColumnWidthRate = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.colPurchaseRequestBranchId.FieldName = "PurchaseRequestBranchId";
            this.colPurchaseRequestBranchId.IsVariableDisplayFormat = false;
            this.colPurchaseRequestBranchId.Name = "colPurchaseRequestBranchId";
            this.colPurchaseRequestBranchId.Visible = true;
            this.colPurchaseRequestBranchId.VisibleIndex = 26;
            // 
            // repositoryItemMcSearchLookUpEditPRBranch
            // 
            this.repositoryItemMcSearchLookUpEditPRBranch.AutoHeight = false;
            this.repositoryItemMcSearchLookUpEditPRBranch.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.repositoryItemMcSearchLookUpEditPRBranch.DisplayMember = "BranchCode";
            this.repositoryItemMcSearchLookUpEditPRBranch.Name = "repositoryItemMcSearchLookUpEditPRBranch";
            this.repositoryItemMcSearchLookUpEditPRBranch.NullText = "";
            this.repositoryItemMcSearchLookUpEditPRBranch.PopupView = this.mcGridView1;
            this.repositoryItemMcSearchLookUpEditPRBranch.ValueMember = "BranchId";
            this.repositoryItemMcSearchLookUpEditPRBranch.EditValueChanging += new DevExpress.XtraEditors.Controls.ChangingEventHandler(this.repositoryItemMcSearchLookUpEditPRBranch_EditValueChanging);
            // 
            // mcGridView1
            // 
            this.mcGridView1.Appearance.HeaderPanel.TextOptions.Trimming = DevExpress.Utils.Trimming.Word;
            this.mcGridView1.Appearance.HeaderPanel.TextOptions.WordWrap = DevExpress.Utils.WordWrap.Wrap;
            this.mcGridView1.AppearancePrint.Row.Options.UseBorderColor = true;
            this.mcGridView1.FocusRectStyle = DevExpress.XtraGrid.Views.Grid.DrawFocusRectStyle.RowFocus;
            this.mcGridView1.GridViewVisibleWidth = 0;
            this.mcGridView1.IsLandscape = false;
            this.mcGridView1.IsLayoutChanged = false;
            this.mcGridView1.Name = "mcGridView1";
            this.mcGridView1.OptionsBehavior.AutoExpandAllGroups = true;
            this.mcGridView1.OptionsLayout.Columns.StoreAppearance = true;
            this.mcGridView1.OptionsLayout.StoreAllOptions = true;
            this.mcGridView1.OptionsLayout.StoreAppearance = true;
            this.mcGridView1.OptionsLayout.StoreFormatRules = true;
            this.mcGridView1.OptionsMenu.EnableGroupRowMenu = true;
            this.mcGridView1.OptionsMenu.ShowConditionalFormattingItem = true;
            this.mcGridView1.OptionsMenu.ShowFooterItem = true;
            this.mcGridView1.OptionsMenu.ShowGroupSummaryEditorItem = true;
            this.mcGridView1.OptionsSelection.EnableAppearanceFocusedCell = false;
            this.mcGridView1.OptionsView.ColumnAutoWidth = false;
            this.mcGridView1.OptionsView.ColumnHeaderAutoHeight = DevExpress.Utils.DefaultBoolean.True;
            this.mcGridView1.OptionsView.RowAutoHeight = true;
            this.mcGridView1.OptionsView.ShowFooter = true;
            this.mcGridView1.OptionsView.ShowGroupedColumns = true;
            this.mcGridView1.OptionsView.ShowGroupPanel = false;
            this.mcGridView1.ParentFormName = null;
            this.mcGridView1.ReportName = null;
            this.mcGridView1.session = null;
            this.mcGridView1.SourceViewName = null;
            this.mcGridView1.ViewSubTitle = null;
            this.mcGridView1.ViewTitle = null;
            this.mcGridView1.XMLGridLayoutPath = null;
            // 
            // colPurchaseRequestId
            // 
            this.colPurchaseRequestId.AccessRoleIds = null;
            this.colPurchaseRequestId.Caption = "PR#";
            this.colPurchaseRequestId.ColumnWidthRate = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.colPurchaseRequestId.FieldName = "PurchaseRequestId";
            this.colPurchaseRequestId.IsVariableDisplayFormat = false;
            this.colPurchaseRequestId.Name = "colPurchaseRequestId";
            // 
            // colPurchaseRequestDetailId
            // 
            this.colPurchaseRequestDetailId.AccessRoleIds = null;
            this.colPurchaseRequestDetailId.Caption = "PRD#";
            this.colPurchaseRequestDetailId.ColumnWidthRate = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.colPurchaseRequestDetailId.FieldName = "PurchaseRequestDetailId";
            this.colPurchaseRequestDetailId.IsVariableDisplayFormat = false;
            this.colPurchaseRequestDetailId.Name = "colPurchaseRequestDetailId";
            // 
            // colPurchasePaymentTerms
            // 
            this.colPurchasePaymentTerms.AccessRoleIds = null;
            this.colPurchasePaymentTerms.ColumnWidthRate = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.colPurchasePaymentTerms.FieldName = "PurchasePaymentTerms";
            this.colPurchasePaymentTerms.IsVariableDisplayFormat = false;
            this.colPurchasePaymentTerms.Name = "colPurchasePaymentTerms";
            // 
            // colPurchaseOrderId
            // 
            this.colPurchaseOrderId.AccessRoleIds = null;
            this.colPurchaseOrderId.ColumnWidthRate = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.colPurchaseOrderId.FieldName = "PurchaseOrderId";
            this.colPurchaseOrderId.IsVariableDisplayFormat = false;
            this.colPurchaseOrderId.Name = "colPurchaseOrderId";
            // 
            // colPurchaseOrderStockId
            // 
            this.colPurchaseOrderStockId.AccessRoleIds = null;
            this.colPurchaseOrderStockId.ColumnWidthRate = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.colPurchaseOrderStockId.FieldName = "PurchaseOrderStockId";
            this.colPurchaseOrderStockId.IsVariableDisplayFormat = false;
            this.colPurchaseOrderStockId.Name = "colPurchaseOrderStockId";
            // 
            // colIsPurchaseRequestBranchPaid
            // 
            this.colIsPurchaseRequestBranchPaid.AccessRoleIds = null;
            this.colIsPurchaseRequestBranchPaid.ColumnWidthRate = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.colIsPurchaseRequestBranchPaid.FieldName = "IsPurchaseRequestBranchPaid";
            this.colIsPurchaseRequestBranchPaid.IsVariableDisplayFormat = false;
            this.colIsPurchaseRequestBranchPaid.Name = "colIsPurchaseRequestBranchPaid";
            this.colIsPurchaseRequestBranchPaid.Visible = true;
            this.colIsPurchaseRequestBranchPaid.VisibleIndex = 28;
            // 
            // colVoucherId
            // 
            this.colVoucherId.AccessRoleIds = null;
            this.colVoucherId.Caption = "Prepayment Voucher Id#";
            this.colVoucherId.ColumnEdit = this.repositoryItemMcSearchLookUpEditPrepaymentVoucher;
            this.colVoucherId.ColumnWidthRate = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.colVoucherId.FieldName = "VoucherId";
            this.colVoucherId.IsVariableDisplayFormat = false;
            this.colVoucherId.Name = "colVoucherId";
            this.colVoucherId.Visible = true;
            this.colVoucherId.VisibleIndex = 29;
            // 
            // repositoryItemMcSearchLookUpEditPrepaymentVoucher
            // 
            this.repositoryItemMcSearchLookUpEditPrepaymentVoucher.AutoHeight = false;
            this.repositoryItemMcSearchLookUpEditPrepaymentVoucher.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.repositoryItemMcSearchLookUpEditPrepaymentVoucher.DataSource = this.xpDataViewPrepaymentVoucher;
            this.repositoryItemMcSearchLookUpEditPrepaymentVoucher.DisplayMember = "DocNo";
            this.repositoryItemMcSearchLookUpEditPrepaymentVoucher.Name = "repositoryItemMcSearchLookUpEditPrepaymentVoucher";
            this.repositoryItemMcSearchLookUpEditPrepaymentVoucher.NullText = "";
            this.repositoryItemMcSearchLookUpEditPrepaymentVoucher.PopupView = this.mcGridView2;
            this.repositoryItemMcSearchLookUpEditPrepaymentVoucher.ReadOnly = true;
            this.repositoryItemMcSearchLookUpEditPrepaymentVoucher.ValueMember = "VoucherId";
            // 
            // xpDataViewPrepaymentVoucher
            // 
            this.xpDataViewPrepaymentVoucher.Properties.AddRange(new DevExpress.Xpo.DataViewProperty[] {
            new DevExpress.Xpo.DataViewProperty("VoucherId", typeof(int)),
            new DevExpress.Xpo.DataViewProperty("DocNo", typeof(string))});
            this.xpDataViewPrepaymentVoucher.session = null;
            this.xpDataViewPrepaymentVoucher.ViewName = "VoucherHeaderView";
            this.xpDataViewPrepaymentVoucher.WhereClause = null;
            // 
            // mcGridView2
            // 
            this.mcGridView2.Appearance.HeaderPanel.TextOptions.Trimming = DevExpress.Utils.Trimming.Word;
            this.mcGridView2.Appearance.HeaderPanel.TextOptions.WordWrap = DevExpress.Utils.WordWrap.Wrap;
            this.mcGridView2.AppearancePrint.Row.Options.UseBorderColor = true;
            this.mcGridView2.FocusRectStyle = DevExpress.XtraGrid.Views.Grid.DrawFocusRectStyle.RowFocus;
            this.mcGridView2.GridViewVisibleWidth = 0;
            this.mcGridView2.IsLandscape = false;
            this.mcGridView2.IsLayoutChanged = false;
            this.mcGridView2.Name = "mcGridView2";
            this.mcGridView2.OptionsBehavior.AutoExpandAllGroups = true;
            this.mcGridView2.OptionsLayout.Columns.StoreAppearance = true;
            this.mcGridView2.OptionsLayout.StoreAllOptions = true;
            this.mcGridView2.OptionsLayout.StoreAppearance = true;
            this.mcGridView2.OptionsLayout.StoreFormatRules = true;
            this.mcGridView2.OptionsMenu.EnableGroupRowMenu = true;
            this.mcGridView2.OptionsMenu.ShowConditionalFormattingItem = true;
            this.mcGridView2.OptionsMenu.ShowFooterItem = true;
            this.mcGridView2.OptionsMenu.ShowGroupSummaryEditorItem = true;
            this.mcGridView2.OptionsSelection.EnableAppearanceFocusedCell = false;
            this.mcGridView2.OptionsView.ColumnAutoWidth = false;
            this.mcGridView2.OptionsView.ColumnHeaderAutoHeight = DevExpress.Utils.DefaultBoolean.True;
            this.mcGridView2.OptionsView.RowAutoHeight = true;
            this.mcGridView2.OptionsView.ShowFooter = true;
            this.mcGridView2.OptionsView.ShowGroupedColumns = true;
            this.mcGridView2.OptionsView.ShowGroupPanel = false;
            this.mcGridView2.ParentFormName = null;
            this.mcGridView2.ReportName = null;
            this.mcGridView2.session = null;
            this.mcGridView2.SourceViewName = null;
            this.mcGridView2.ViewSubTitle = null;
            this.mcGridView2.ViewTitle = null;
            this.mcGridView2.XMLGridLayoutPath = null;
            // 
            // colIsPrePayment
            // 
            this.colIsPrePayment.AccessRoleIds = null;
            this.colIsPrePayment.ColumnWidthRate = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.colIsPrePayment.FieldName = "IsPrePayment";
            this.colIsPrePayment.IsVariableDisplayFormat = false;
            this.colIsPrePayment.Name = "colIsPrePayment";
            this.colIsPrePayment.Visible = true;
            this.colIsPrePayment.VisibleIndex = 27;
            // 
            // colCostCenterId
            // 
            this.colCostCenterId.AccessRoleIds = null;
            this.colCostCenterId.ColumnEdit = this.repositoryItemMcSearchLookUpEditCostCenter;
            this.colCostCenterId.ColumnWidthRate = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.colCostCenterId.FieldName = "CostCenterId";
            this.colCostCenterId.IsVariableDisplayFormat = false;
            this.colCostCenterId.Name = "colCostCenterId";
            this.colCostCenterId.Visible = true;
            this.colCostCenterId.VisibleIndex = 30;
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
            this.repositoryItemMcSearchLookUpEditCostCenter.PopupView = this.mcGridViewCostCenter;
            this.repositoryItemMcSearchLookUpEditCostCenter.ValueMember = "CostCenterId";
            this.repositoryItemMcSearchLookUpEditCostCenter.Closed += new DevExpress.XtraEditors.Controls.ClosedEventHandler(this.repositoryItemMcSearchLookUpEditCostCenter_Closed);
            this.repositoryItemMcSearchLookUpEditCostCenter.BeforePopup += new System.EventHandler(this.repositoryItemMcSearchLookUpEditCostCenter_BeforePopup);
            // 
            // xpDataViewCostCenter
            // 
            this.xpDataViewCostCenter.Properties.AddRange(new DevExpress.Xpo.DataViewProperty[] {
            new DevExpress.Xpo.DataViewProperty("CostCenterId", typeof(int)),
            new DevExpress.Xpo.DataViewProperty("CostCenterName", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("HostBranchId", typeof(int)),
            new DevExpress.Xpo.DataViewProperty("IsActive", typeof(bool))});
            this.xpDataViewCostCenter.session = null;
            this.xpDataViewCostCenter.ViewName = "CostCenterView";
            this.xpDataViewCostCenter.WhereClause = null;
            // 
            // mcGridViewCostCenter
            // 
            this.mcGridViewCostCenter.Appearance.HeaderPanel.TextOptions.Trimming = DevExpress.Utils.Trimming.Word;
            this.mcGridViewCostCenter.Appearance.HeaderPanel.TextOptions.WordWrap = DevExpress.Utils.WordWrap.Wrap;
            this.mcGridViewCostCenter.AppearancePrint.Row.Options.UseBorderColor = true;
            this.mcGridViewCostCenter.AppearancePrint.Row.TextOptions.WordWrap = DevExpress.Utils.WordWrap.Wrap;
            this.mcGridViewCostCenter.Columns.AddRange(new DevExpress.XtraGrid.Columns.GridColumn[] {
            this.mcGridColumn1,
            this.colCostCenterName});
            this.mcGridViewCostCenter.FocusRectStyle = DevExpress.XtraGrid.Views.Grid.DrawFocusRectStyle.RowFocus;
            this.mcGridViewCostCenter.GridViewVisibleWidth = 0;
            this.mcGridViewCostCenter.IsLandscape = false;
            this.mcGridViewCostCenter.IsLayoutChanged = false;
            this.mcGridViewCostCenter.Name = "mcGridViewCostCenter";
            this.mcGridViewCostCenter.OptionsBehavior.AutoExpandAllGroups = true;
            this.mcGridViewCostCenter.OptionsLayout.Columns.StoreAppearance = true;
            this.mcGridViewCostCenter.OptionsLayout.StoreAllOptions = true;
            this.mcGridViewCostCenter.OptionsLayout.StoreAppearance = true;
            this.mcGridViewCostCenter.OptionsLayout.StoreFormatRules = true;
            this.mcGridViewCostCenter.OptionsMenu.EnableGroupRowMenu = true;
            this.mcGridViewCostCenter.OptionsMenu.ShowConditionalFormattingItem = true;
            this.mcGridViewCostCenter.OptionsMenu.ShowFooterItem = true;
            this.mcGridViewCostCenter.OptionsMenu.ShowGroupSummaryEditorItem = true;
            this.mcGridViewCostCenter.OptionsPrint.AutoWidth = false;
            this.mcGridViewCostCenter.OptionsSelection.EnableAppearanceFocusedCell = false;
            this.mcGridViewCostCenter.OptionsView.ColumnAutoWidth = false;
            this.mcGridViewCostCenter.OptionsView.ColumnHeaderAutoHeight = DevExpress.Utils.DefaultBoolean.True;
            this.mcGridViewCostCenter.OptionsView.RowAutoHeight = true;
            this.mcGridViewCostCenter.OptionsView.ShowFooter = true;
            this.mcGridViewCostCenter.OptionsView.ShowGroupedColumns = true;
            this.mcGridViewCostCenter.OptionsView.ShowGroupPanel = false;
            this.mcGridViewCostCenter.ParentFormName = null;
            this.mcGridViewCostCenter.ReportName = null;
            this.mcGridViewCostCenter.session = null;
            this.mcGridViewCostCenter.SourceViewName = null;
            this.mcGridViewCostCenter.ViewSubTitle = null;
            this.mcGridViewCostCenter.ViewTitle = null;
            this.mcGridViewCostCenter.XMLGridLayoutPath = null;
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
            this.colCostCenterName.Width = 484;
            // 
            // colPrepaymentDocumentIds
            // 
            this.colPrepaymentDocumentIds.AccessRoleIds = null;
            this.colPrepaymentDocumentIds.ColumnWidthRate = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.colPrepaymentDocumentIds.FieldName = "PrepaymentDocumentIds";
            this.colPrepaymentDocumentIds.IsVariableDisplayFormat = false;
            this.colPrepaymentDocumentIds.Name = "colPrepaymentDocumentIds";
            // 
            // colUnitPrice
            // 
            this.colUnitPrice.AccessRoleIds = null;
            this.colUnitPrice.ColumnWidthRate = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.colUnitPrice.FieldName = "UnitPrice";
            this.colUnitPrice.IsVariableDisplayFormat = false;
            this.colUnitPrice.Name = "colUnitPrice";
            // 
            // colUnitPriceIsTaxIncluded
            // 
            this.colUnitPriceIsTaxIncluded.AccessRoleIds = null;
            this.colUnitPriceIsTaxIncluded.ColumnWidthRate = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.colUnitPriceIsTaxIncluded.FieldName = "UnitPriceIsTaxIncluded";
            this.colUnitPriceIsTaxIncluded.IsVariableDisplayFormat = false;
            this.colUnitPriceIsTaxIncluded.Name = "colUnitPriceIsTaxIncluded";
            // 
            // colUnitPriceTaxExcluded
            // 
            this.colUnitPriceTaxExcluded.AccessRoleIds = null;
            this.colUnitPriceTaxExcluded.ColumnWidthRate = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.colUnitPriceTaxExcluded.FieldName = "UnitPriceTaxExcluded";
            this.colUnitPriceTaxExcluded.IsVariableDisplayFormat = false;
            this.colUnitPriceTaxExcluded.Name = "colUnitPriceTaxExcluded";
            // 
            // colUnitPriceTaxIncluded
            // 
            this.colUnitPriceTaxIncluded.AccessRoleIds = null;
            this.colUnitPriceTaxIncluded.ColumnWidthRate = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.colUnitPriceTaxIncluded.FieldName = "UnitPriceTaxIncluded";
            this.colUnitPriceTaxIncluded.IsVariableDisplayFormat = false;
            this.colUnitPriceTaxIncluded.Name = "colUnitPriceTaxIncluded";
            // 
            // colUnitPriceTax
            // 
            this.colUnitPriceTax.AccessRoleIds = null;
            this.colUnitPriceTax.ColumnWidthRate = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.colUnitPriceTax.FieldName = "UnitPriceTax";
            this.colUnitPriceTax.IsVariableDisplayFormat = false;
            this.colUnitPriceTax.Name = "colUnitPriceTax";
            // 
            // colTotalPrice
            // 
            this.colTotalPrice.AccessRoleIds = null;
            this.colTotalPrice.ColumnWidthRate = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.colTotalPrice.FieldName = "TotalPrice";
            this.colTotalPrice.IsVariableDisplayFormat = false;
            this.colTotalPrice.Name = "colTotalPrice";
            // 
            // colTotalPriceTaxExcluded
            // 
            this.colTotalPriceTaxExcluded.AccessRoleIds = null;
            this.colTotalPriceTaxExcluded.ColumnWidthRate = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.colTotalPriceTaxExcluded.FieldName = "TotalPriceTaxExcluded";
            this.colTotalPriceTaxExcluded.IsVariableDisplayFormat = false;
            this.colTotalPriceTaxExcluded.Name = "colTotalPriceTaxExcluded";
            // 
            // colTotalPriceTaxIncluded
            // 
            this.colTotalPriceTaxIncluded.AccessRoleIds = null;
            this.colTotalPriceTaxIncluded.ColumnWidthRate = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.colTotalPriceTaxIncluded.FieldName = "TotalPriceTaxIncluded";
            this.colTotalPriceTaxIncluded.IsVariableDisplayFormat = false;
            this.colTotalPriceTaxIncluded.Name = "colTotalPriceTaxIncluded";
            // 
            // colTotalSalesTaxAmount
            // 
            this.colTotalSalesTaxAmount.AccessRoleIds = null;
            this.colTotalSalesTaxAmount.ColumnWidthRate = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.colTotalSalesTaxAmount.FieldName = "TotalSalesTaxAmount";
            this.colTotalSalesTaxAmount.IsVariableDisplayFormat = false;
            this.colTotalSalesTaxAmount.Name = "colTotalSalesTaxAmount";
            // 
            // repositoryItemLookUpEditStockInventory
            // 
            this.repositoryItemLookUpEditStockInventory.Appearance.Font = new System.Drawing.Font("Tahoma", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.repositoryItemLookUpEditStockInventory.Appearance.Options.UseFont = true;
            this.repositoryItemLookUpEditStockInventory.AppearanceDropDown.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.repositoryItemLookUpEditStockInventory.AppearanceDropDown.Options.UseFont = true;
            this.repositoryItemLookUpEditStockInventory.AppearanceDropDownHeader.Font = new System.Drawing.Font("Tahoma", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.repositoryItemLookUpEditStockInventory.AppearanceDropDownHeader.Options.UseFont = true;
            this.repositoryItemLookUpEditStockInventory.BestFitMode = DevExpress.XtraEditors.Controls.BestFitMode.BestFitResizePopup;
            this.repositoryItemLookUpEditStockInventory.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.repositoryItemLookUpEditStockInventory.Columns.AddRange(new DevExpress.XtraEditors.Controls.LookUpColumnInfo[] {
            new DevExpress.XtraEditors.Controls.LookUpColumnInfo("Description", "Description", 54, DevExpress.Utils.FormatType.None, "", true, DevExpress.Utils.HorzAlignment.Near, DevExpress.Data.ColumnSortOrder.None, DevExpress.Utils.DefaultBoolean.Default),
            new DevExpress.XtraEditors.Controls.LookUpColumnInfo("UnitOfMeasure", "Unit Of Measure", 75, DevExpress.Utils.FormatType.None, "", true, DevExpress.Utils.HorzAlignment.Near, DevExpress.Data.ColumnSortOrder.None, DevExpress.Utils.DefaultBoolean.Default)});
            this.repositoryItemLookUpEditStockInventory.DataSource = this.stockViewByDescriptionBindingSource;
            this.repositoryItemLookUpEditStockInventory.DisplayMember = "Description";
            this.repositoryItemLookUpEditStockInventory.Name = "repositoryItemLookUpEditStockInventory";
            this.repositoryItemLookUpEditStockInventory.NullText = "";
            this.repositoryItemLookUpEditStockInventory.ValueMember = "StockId";
            this.repositoryItemLookUpEditStockInventory.ProcessNewValue += new DevExpress.XtraEditors.Controls.ProcessNewValueEventHandler(this.repositoryItemLookUpEdit1_ProcessNewValue);
            this.repositoryItemLookUpEditStockInventory.EditValueChanged += new System.EventHandler(this.repositoryItemLookUpEditStockInventory_EditValueChanged);
            // 
            // stockViewByDescriptionBindingSource
            // 
            this.stockViewByDescriptionBindingSource.DataSource = this.xpDataViewStock;
            this.stockViewByDescriptionBindingSource.Position = 0;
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
            new DevExpress.XtraEditors.Controls.LookUpColumnInfo("Description", "Description", 87, DevExpress.Utils.FormatType.None, "", true, DevExpress.Utils.HorzAlignment.Near, DevExpress.Data.ColumnSortOrder.None, DevExpress.Utils.DefaultBoolean.Default),
            new DevExpress.XtraEditors.Controls.LookUpColumnInfo("StockId", "Stock Id", 58, DevExpress.Utils.FormatType.Numeric, "", true, DevExpress.Utils.HorzAlignment.Far, DevExpress.Data.ColumnSortOrder.None, DevExpress.Utils.DefaultBoolean.Default),
            new DevExpress.XtraEditors.Controls.LookUpColumnInfo("Quantity", "Quantity", 60, DevExpress.Utils.FormatType.Numeric, "", false, DevExpress.Utils.HorzAlignment.Far, DevExpress.Data.ColumnSortOrder.None, DevExpress.Utils.DefaultBoolean.Default),
            new DevExpress.XtraEditors.Controls.LookUpColumnInfo("UnitOfMeasure", "Unit Of Measure", 106, DevExpress.Utils.FormatType.None, "", true, DevExpress.Utils.HorzAlignment.Near, DevExpress.Data.ColumnSortOrder.None, DevExpress.Utils.DefaultBoolean.Default),
            new DevExpress.XtraEditors.Controls.LookUpColumnInfo("PurchaseRequestDetailId", "Purchase Request Detail Id", 171, DevExpress.Utils.FormatType.Numeric, "", false, DevExpress.Utils.HorzAlignment.Far, DevExpress.Data.ColumnSortOrder.None, DevExpress.Utils.DefaultBoolean.Default),
            new DevExpress.XtraEditors.Controls.LookUpColumnInfo("PurchaseRequestId", "Purchase Request Id", 132, DevExpress.Utils.FormatType.Numeric, "", false, DevExpress.Utils.HorzAlignment.Far, DevExpress.Data.ColumnSortOrder.None, DevExpress.Utils.DefaultBoolean.Default)});
            this.repositoryItemLookUpEditPRStockDetails.DataSource = this.stockQuotationViewBindingSource;
            this.repositoryItemLookUpEditPRStockDetails.Name = "repositoryItemLookUpEditPRStockDetails";
            this.repositoryItemLookUpEditPRStockDetails.ReadOnly = true;
            // 
            // stockQuotationViewBindingSource
            // 
            this.stockQuotationViewBindingSource.DataMember = "StockQuotationView";
            this.stockQuotationViewBindingSource.DataSource = this.enterpriseDataset;
            // 
            // repositoryItemGridLookUpEdit1
            // 
            this.repositoryItemGridLookUpEdit1.AutoHeight = false;
            this.repositoryItemGridLookUpEdit1.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.repositoryItemGridLookUpEdit1.DataSource = this.stockQuotationViewBindingSource1;
            this.repositoryItemGridLookUpEdit1.Name = "repositoryItemGridLookUpEdit1";
            this.repositoryItemGridLookUpEdit1.PopupView = this.repositoryItemGridLookUpEdit1View;
            this.repositoryItemGridLookUpEdit1.CloseUp += new DevExpress.XtraEditors.Controls.CloseUpEventHandler(this.repositoryItemLookUpEdit_CloseUp);
            this.repositoryItemGridLookUpEdit1.Popup += new System.EventHandler(this.repositoryItemLookUpEdit_Popup);
            // 
            // stockQuotationViewBindingSource1
            // 
            this.stockQuotationViewBindingSource1.DataMember = "StockQuotationView";
            this.stockQuotationViewBindingSource1.DataSource = this.enterpriseDataset;
            // 
            // repositoryItemGridLookUpEdit1View
            // 
            this.repositoryItemGridLookUpEdit1View.DetailHeight = 284;
            this.repositoryItemGridLookUpEdit1View.FocusRectStyle = DevExpress.XtraGrid.Views.Grid.DrawFocusRectStyle.RowFocus;
            this.repositoryItemGridLookUpEdit1View.Name = "repositoryItemGridLookUpEdit1View";
            this.repositoryItemGridLookUpEdit1View.OptionsSelection.EnableAppearanceFocusedCell = false;
            this.repositoryItemGridLookUpEdit1View.OptionsView.ShowGroupPanel = false;
            // 
            // repositoryItemSpinEdit1
            // 
            this.repositoryItemSpinEdit1.AutoHeight = false;
            this.repositoryItemSpinEdit1.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton()});
            this.repositoryItemSpinEdit1.Name = "repositoryItemSpinEdit1";
            this.repositoryItemSpinEdit1.NullText = "-";
            this.repositoryItemSpinEdit1.EditValueChanged += new System.EventHandler(this.repositoryItemSpinEdit1_EditValueChanged);
            // 
            // repositoryItemSearchLookUpEditStock
            // 
            this.repositoryItemSearchLookUpEditStock.Appearance.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.repositoryItemSearchLookUpEditStock.Appearance.Options.UseFont = true;
            this.repositoryItemSearchLookUpEditStock.AppearanceDropDown.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.repositoryItemSearchLookUpEditStock.AppearanceDropDown.Options.UseFont = true;
            this.repositoryItemSearchLookUpEditStock.AutoHeight = false;
            this.repositoryItemSearchLookUpEditStock.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.repositoryItemSearchLookUpEditStock.DataSource = this.xpDataViewStock;
            this.repositoryItemSearchLookUpEditStock.DisplayMember = "StockId";
            this.repositoryItemSearchLookUpEditStock.Name = "repositoryItemSearchLookUpEditStock";
            this.repositoryItemSearchLookUpEditStock.NullText = "-";
            this.repositoryItemSearchLookUpEditStock.PopupView = this.repositoryItemSearchLookUpEdit1View;
            this.repositoryItemSearchLookUpEditStock.ShowAddNewButton = true;
            this.repositoryItemSearchLookUpEditStock.ValueMember = "StockId";
            this.repositoryItemSearchLookUpEditStock.AddNewValue += new DevExpress.XtraEditors.Controls.AddNewValueEventHandler(this.repositoryItemSearchLookUpEditGenericStock_AddNewValue);
            this.repositoryItemSearchLookUpEditStock.CloseUp += new DevExpress.XtraEditors.Controls.CloseUpEventHandler(this.repositoryItemLookUpEdit_CloseUp);
            this.repositoryItemSearchLookUpEditStock.Popup += new System.EventHandler(this.repositoryItemLookUpEdit_Popup);
            this.repositoryItemSearchLookUpEditStock.EditValueChanged += new System.EventHandler(this.repositoryItemSearchLookUpEditStock_EditValueChanged);
            this.repositoryItemSearchLookUpEditStock.EditValueChanging += new DevExpress.XtraEditors.Controls.ChangingEventHandler(this.repositoryItemSearchLookUpEdit1_EditValueChanging);
            // 
            // repositoryItemSearchLookUpEdit1View
            // 
            this.repositoryItemSearchLookUpEdit1View.Columns.AddRange(new DevExpress.XtraGrid.Columns.GridColumn[] {
            this.gridColumn2,
            this.gridColumn5,
            this.colPartNumber});
            this.repositoryItemSearchLookUpEdit1View.DetailHeight = 284;
            this.repositoryItemSearchLookUpEdit1View.FocusRectStyle = DevExpress.XtraGrid.Views.Grid.DrawFocusRectStyle.RowFocus;
            this.repositoryItemSearchLookUpEdit1View.Name = "repositoryItemSearchLookUpEdit1View";
            this.repositoryItemSearchLookUpEdit1View.OptionsCustomization.AllowSort = false;
            this.repositoryItemSearchLookUpEdit1View.OptionsMenu.ShowConditionalFormattingItem = true;
            this.repositoryItemSearchLookUpEdit1View.OptionsSelection.EnableAppearanceFocusedCell = false;
            this.repositoryItemSearchLookUpEdit1View.OptionsView.ShowGroupPanel = false;
            // 
            // gridColumn2
            // 
            this.gridColumn2.AccessRoleIds = null;
            this.gridColumn2.ColumnWidthRate = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.gridColumn2.FieldName = "Description";
            this.gridColumn2.IsVariableDisplayFormat = false;
            this.gridColumn2.Name = "gridColumn2";
            this.gridColumn2.Visible = true;
            this.gridColumn2.VisibleIndex = 0;
            this.gridColumn2.Width = 635;
            // 
            // gridColumn5
            // 
            this.gridColumn5.AccessRoleIds = null;
            this.gridColumn5.ColumnWidthRate = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.gridColumn5.FieldName = "StockId";
            this.gridColumn5.IsVariableDisplayFormat = false;
            this.gridColumn5.Name = "gridColumn5";
            this.gridColumn5.Visible = true;
            this.gridColumn5.VisibleIndex = 1;
            this.gridColumn5.Width = 320;
            // 
            // colPartNumber
            // 
            this.colPartNumber.AccessRoleIds = null;
            this.colPartNumber.ColumnWidthRate = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.colPartNumber.FieldName = "PartNumber";
            this.colPartNumber.IsVariableDisplayFormat = false;
            this.colPartNumber.Name = "colPartNumber";
            // 
            // repositoryItemTextEditSpecs
            // 
            this.repositoryItemTextEditSpecs.AutoHeight = false;
            this.repositoryItemTextEditSpecs.Name = "repositoryItemTextEditSpecs";
            // 
            // bindingSourceGenericStock
            // 
            this.bindingSourceGenericStock.DataSource = this.xpDataViewGenericDescription;
            this.bindingSourceGenericStock.Position = 0;
            // 
            // xpDataViewGenericDescription
            // 
            this.xpDataViewGenericDescription.Properties.AddRange(new DevExpress.Xpo.DataViewProperty[] {
            new DevExpress.Xpo.DataViewProperty("StockGenericDescription", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("StockGenericDescriptionId", typeof(int)),
            new DevExpress.Xpo.DataViewProperty("Description", typeof(string))});
            // 
            // stockClassBrandViewBindingSource
            // 
            this.stockClassBrandViewBindingSource.DataMember = "StockClassBrandView";
            this.stockClassBrandViewBindingSource.DataSource = this.enterpriseDataset;
            // 
            // stockInventoryLookUpBindingSource
            // 
            this.stockInventoryLookUpBindingSource.DataMember = "StockInventoryLookUp";
            this.stockInventoryLookUpBindingSource.DataSource = this.enterpriseDataset;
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
            // stockQuotationDetailedByPQViewTableAdapter
            // 
            this.stockQuotationDetailedByPQViewTableAdapter.ClearBeforeFill = true;
            // 
            // stockViewByDescriptionTableAdapter
            // 
            this.stockViewByDescriptionTableAdapter.ClearBeforeFill = true;
            // 
            // stockClassBrandViewTableAdapter
            // 
            this.stockClassBrandViewTableAdapter.ClearBeforeFill = true;
            // 
            // brandTableAdapter
            // 
            this.brandTableAdapter.ClearBeforeFill = true;
            // 
            // stockGenericDescriptionViewTableAdapter
            // 
            this.stockGenericDescriptionViewTableAdapter.ClearBeforeFill = true;
            // 
            // measurementUnitTableAdapter
            // 
            this.measurementUnitTableAdapter.ClearBeforeFill = true;
            // 
            // bindingSourcePOStockDetails
            // 
            this.bindingSourcePOStockDetails.DataMember = "PurchaseOrderDetailforStockView";
            this.bindingSourcePOStockDetails.DataSource = this.enterpriseDataset;
            // 
            // purchaseOrderDetailforStockViewTableAdapter
            // 
            this.purchaseOrderDetailforStockViewTableAdapter.ClearBeforeFill = true;
            // 
            // stockViewTableAdapter
            // 
            this.stockViewTableAdapter.ClearBeforeFill = true;
            // 
            // pRStockDetailsByGenericDescriptionViewTableAdapter
            // 
            this.pRStockDetailsByGenericDescriptionViewTableAdapter.ClearBeforeFill = true;
            // 
            // xpDataViewPODetail
            // 
            this.xpDataViewPODetail.Properties.AddRange(new DevExpress.Xpo.DataViewProperty[] {
            new DevExpress.Xpo.DataViewProperty("StockId", typeof(int)),
            new DevExpress.Xpo.DataViewProperty("Description", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("StockGenericDescriptionId", typeof(int)),
            new DevExpress.Xpo.DataViewProperty("StockGenericDescription", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("ItemType", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("Quantity", typeof(decimal)),
            new DevExpress.Xpo.DataViewProperty("NumberOfContents", typeof(decimal)),
            new DevExpress.Xpo.DataViewProperty("PackedQty", typeof(int)),
            new DevExpress.Xpo.DataViewProperty("PackedUnitCost", typeof(decimal)),
            new DevExpress.Xpo.DataViewProperty("PackedTotalCost", typeof(decimal)),
            new DevExpress.Xpo.DataViewProperty("UnitCost", typeof(decimal)),
            new DevExpress.Xpo.DataViewProperty("TotalCost", typeof(decimal)),
            new DevExpress.Xpo.DataViewProperty("PurchaseOrderId", typeof(int)),
            new DevExpress.Xpo.DataViewProperty("PurchaseOrderStockId", typeof(int)),
            new DevExpress.Xpo.DataViewProperty("Specs", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("PackageId", typeof(int)),
            new DevExpress.Xpo.DataViewProperty("StockGenericDescriptionByClass", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("StockGenericDescriptionByCategory", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("StockQuotationId", typeof(int)),
            new DevExpress.Xpo.DataViewProperty("UnitOfMeasure", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("StockBrandId", typeof(int)),
            new DevExpress.Xpo.DataViewProperty("PurchaseRequestDetailId", typeof(int)),
            new DevExpress.Xpo.DataViewProperty("PurchaseOrderDetailId", typeof(int)),
            new DevExpress.Xpo.DataViewProperty("StockPackageType", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("NumberOfItems", typeof(int)),
            new DevExpress.Xpo.DataViewProperty("QuantityServed", typeof(decimal)),
            new DevExpress.Xpo.DataViewProperty("PackedQtyServed", typeof(int)),
            new DevExpress.Xpo.DataViewProperty("PackedUnitCostTax", typeof(decimal)),
            new DevExpress.Xpo.DataViewProperty("UnitCostTax", typeof(decimal)),
            new DevExpress.Xpo.DataViewProperty("VATAmount", typeof(decimal)),
            new DevExpress.Xpo.DataViewProperty("TotalCostTaxIncluded", typeof(decimal)),
            new DevExpress.Xpo.DataViewProperty("TotalCostTaxExcluded", typeof(decimal)),
            new DevExpress.Xpo.DataViewProperty("UnitCostTaxIncluded", typeof(decimal)),
            new DevExpress.Xpo.DataViewProperty("PackedTotalCostTax", typeof(decimal))});
            // 
            // xpDataViewPRDetailsView
            // 
            this.xpDataViewPRDetailsView.Properties.AddRange(new DevExpress.Xpo.DataViewProperty[] {
            new DevExpress.Xpo.DataViewProperty("Description", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("Quantity", typeof(decimal)),
            new DevExpress.Xpo.DataViewProperty("StockId", typeof(int)),
            new DevExpress.Xpo.DataViewProperty("PurchaseRequestId", typeof(int)),
            new DevExpress.Xpo.DataViewProperty("PurchaseRequestDetailId", typeof(int)),
            new DevExpress.Xpo.DataViewProperty("StockGenericDescription", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("UnitOfMeasure", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("StockGenericDescriptionId", typeof(int)),
            new DevExpress.Xpo.DataViewProperty("StockGenericDescriptionByClass", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("StockGenericDescriptionByCategory", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("Specs", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("DocumentId", typeof(int)),
            new DevExpress.Xpo.DataViewProperty("UnitCost", typeof(decimal)),
            new DevExpress.Xpo.DataViewProperty("TotalCost", typeof(decimal)),
            new DevExpress.Xpo.DataViewProperty("UnitCostTax", typeof(decimal)),
            new DevExpress.Xpo.DataViewProperty("IsVAT", typeof(bool)),
            new DevExpress.Xpo.DataViewProperty("UnitPrice", typeof(decimal)),
            new DevExpress.Xpo.DataViewProperty("TotalPrice", typeof(decimal)),
            new DevExpress.Xpo.DataViewProperty("Margin", typeof(decimal)),
            new DevExpress.Xpo.DataViewProperty("CustomerReferenceDoc", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("CustomerDocReceiptDate", typeof(System.DateTime)),
            new DevExpress.Xpo.DataViewProperty("PurchasePaymentTerms", typeof(int)),
            new DevExpress.Xpo.DataViewProperty("DeliveryLeadTime", typeof(int)),
            new DevExpress.Xpo.DataViewProperty("DeliveryPlace", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("QuantityServed", typeof(decimal)),
            new DevExpress.Xpo.DataViewProperty("CustomerName", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("CustomerAlias", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("ProviderId", typeof(int)),
            new DevExpress.Xpo.DataViewProperty("ProviderName", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("ProviderAlias", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("CustomerId", typeof(int)),
            new DevExpress.Xpo.DataViewProperty("HostBranchId", typeof(int)),
            new DevExpress.Xpo.DataViewProperty("BranchCode", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("DeliveryPlace", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("PartNumber", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("CostCenterId", typeof(int)),
            new DevExpress.Xpo.DataViewProperty("UnitPrice", typeof(decimal)),
            new DevExpress.Xpo.DataViewProperty("TotalPrice", typeof(decimal)),
            new DevExpress.Xpo.DataViewProperty("UnitPriceIsTaxIncluded", typeof(bool))});
            // 
            // xctlPOStockDetail
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.gridControl1);
            this.Name = "xctlPOStockDetail";
            this.Size = new System.Drawing.Size(1290, 203);
            this.Load += new System.EventHandler(this.xctlStockTransactionDetail_Load);
            ((System.ComponentModel.ISupportInitialize)(this.repositoryItemCheckEditPOItemsSelected)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.repositoryItemLookUpEditUoM)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.bindingSourceUoM)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.enterpriseDataset)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.repositoryItemCalcEditQty)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridControl1)).EndInit();
            this.contextMenuStrip1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.stockTransactionDetailBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridView1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.repositoryItemLookUpEditPQStock)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.stockQuotationDetailedByPQViewBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.repositoryItemMcSearchLookUpEditStock)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.xpDataViewStock)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.repositoryItemMcSearchLookUpEdit1View)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.repositoryItemMemoEdit1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.repositoryItemLookUpEditBrandName)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.brandBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.repositoryItemLookUpEditPackageType)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.packageTypeBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.repositoryItemLookUpEditPackage)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.packageBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.repositoryItemCalcEditPackQty)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.repositoryItemCalcEditPackUcost)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.repositoryItemCalcEditUnitCost)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.repositoryItemSearchLookUpEditGenericStock)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.stockViewBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.repositoryItemSearchLookUpEditStockView)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.repositoryItemCheckEditIsTaxIncluded)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.repositoryItemCheckEditUnitCostIsTaxIncluded)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.repositoryItemCalcEditPercentDiscount)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.repositoryItemCalcEditRetailPrice)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.repositoryItemMcSearchLookUpEditPRBranch)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.mcGridView1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.repositoryItemMcSearchLookUpEditPrepaymentVoucher)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.xpDataViewPrepaymentVoucher)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.mcGridView2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.repositoryItemMcSearchLookUpEditCostCenter)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.xpDataViewCostCenter)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.mcGridViewCostCenter)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.repositoryItemLookUpEditStockInventory)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.stockViewByDescriptionBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.repositoryItemCheckEdit1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.repositoryItemLookUpEditPRStockDetails)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.stockQuotationViewBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.repositoryItemGridLookUpEdit1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.stockQuotationViewBindingSource1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.repositoryItemGridLookUpEdit1View)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.repositoryItemSpinEdit1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.repositoryItemSearchLookUpEditStock)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.repositoryItemSearchLookUpEdit1View)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.repositoryItemTextEditSpecs)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.bindingSourceGenericStock)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.xpDataViewGenericDescription)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.stockClassBrandViewBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.stockInventoryLookUpBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pRStockDetailsViewBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.stockInventoryView1BindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.stockQuotationBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.bindingSourcePOStockDetails)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.xpDataViewPODetail)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.xpDataViewPRDetailsView)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private DevExpress.XtraEditors.Repository.RepositoryItemCalcEdit repositoryItemCalcEditQty;
        private DevExpress.XtraEditors.Repository.RepositoryItemLookUpEdit repositoryItemLookUpEditStockInventory;
        private DevExpress.XtraEditors.Repository.RepositoryItemCalcEdit repositoryItemCalcEditUnitCost;
        private DevExpress.XtraEditors.Repository.RepositoryItemLookUpEdit repositoryItemLookUpEditPackageType;
        private DevExpress.XtraEditors.Repository.RepositoryItemLookUpEdit repositoryItemLookUpEditPackage;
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
        private System.Windows.Forms.BindingSource stockQuotationBindingSource;
        private EnterpriseDatasetTableAdapters.StockQuotationTableAdapter stockQuotationTableAdapter;
        private System.Windows.Forms.BindingSource stockQuotationViewBindingSource;
        private EnterpriseDatasetTableAdapters.StockQuotationViewTableAdapter stockQuotationViewTableAdapter;
        private DevExpress.XtraEditors.Repository.RepositoryItemLookUpEdit repositoryItemLookUpEditPQStock;
        private DevExpress.XtraEditors.Repository.RepositoryItemGridLookUpEdit repositoryItemGridLookUpEdit1;
        private System.Windows.Forms.BindingSource stockQuotationViewBindingSource1;
        private DevExpress.XtraGrid.Views.Grid.GridView  repositoryItemGridLookUpEdit1View;
        private System.Windows.Forms.BindingSource stockQuotationDetailedByPQViewBindingSource;
        private EnterpriseDatasetTableAdapters.StockQuotationDetailedByPQViewTableAdapter stockQuotationDetailedByPQViewTableAdapter;
        private System.Windows.Forms.BindingSource stockViewByDescriptionBindingSource;
        private EnterpriseDatasetTableAdapters.StockViewByDescriptionTableAdapter stockViewByDescriptionTableAdapter;
        private DevExpress.XtraEditors.Repository.RepositoryItemSpinEdit repositoryItemSpinEdit1;
        private DevExpress.XtraEditors.Repository.RepositoryItemCalcEdit repositoryItemCalcEditPackUcost;
        public McGridColumn colTotalCost;
        public McGridColumn colPackedTotalCost;
        private DevExpress.XtraEditors.Repository.RepositoryItemLookUpEdit repositoryItemLookUpEditBrandName;
        private System.Windows.Forms.BindingSource stockClassBrandViewBindingSource;
        private EnterpriseDatasetTableAdapters.StockClassBrandViewTableAdapter stockClassBrandViewTableAdapter;
        private System.Windows.Forms.BindingSource brandBindingSource;
        private EnterpriseDatasetTableAdapters.BrandTableAdapter brandTableAdapter;
        private System.Windows.Forms.ContextMenuStrip contextMenuStrip1;
        private System.Windows.Forms.ToolStripMenuItem toolStripMenuItemAddBrandName;
        private DevExpress.XtraEditors.Repository.RepositoryItemSearchLookUpEdit repositoryItemSearchLookUpEditStock;
        private DevExpress.XtraGrid.Views.Grid.GridView repositoryItemSearchLookUpEdit1View;
        private DevExpress.Xpo.XPDataView xpDataViewStock;
        private DevExpress.XtraEditors.Repository.RepositoryItemSearchLookUpEdit repositoryItemSearchLookUpEditGenericStock;
        private System.Windows.Forms.BindingSource bindingSourceGenericStock;
        private DevExpress.XtraGrid.Views.Grid.GridView repositoryItemSearchLookUpEditStockView;
        private EnterpriseDatasetTableAdapters.StockGenericDescriptionViewTableAdapter stockGenericDescriptionViewTableAdapter;
        private DevExpress.XtraEditors.Repository.RepositoryItemLookUpEdit repositoryItemLookUpEditUoM;
        private System.Windows.Forms.BindingSource bindingSourceUoM;
        private EnterpriseDatasetTableAdapters.MeasurementUnitTableAdapter measurementUnitTableAdapter;
        private DevExpress.XtraEditors.Repository.RepositoryItemCheckEdit repositoryItemCheckEditPOItemsSelected;
        private System.Windows.Forms.ToolStripMenuItem toolStripMenuItemClearNonPOItems;
        private DevExpress.Xpo.XPDataView xpDataViewGenericDescription;
        private System.Windows.Forms.BindingSource bindingSourcePOStockDetails;
        private EnterpriseDatasetTableAdapters.PurchaseOrderDetailforStockViewTableAdapter purchaseOrderDetailforStockViewTableAdapter;
        private System.Windows.Forms.BindingSource stockViewBindingSource;
        private EnterpriseDatasetTableAdapters.StockViewTableAdapter stockViewTableAdapter;
        private McGridColumn gridColumn1;
        private McGridColumn gridColumnStockId;
        private McGridColumn gridColumn3;
        private McGridColumn gridColumn4;
        private McGridColumn colStockCategoryId;
        private McGridColumn colStockClassId;
        private McGridColumn colCategoryName;
        private McGridColumn colClassName;
        private DevExpress.XtraEditors.Repository.RepositoryItemTextEdit repositoryItemTextEditSpecs;
        private DevExpress.XtraEditors.Repository.RepositoryItemCalcEdit repositoryItemCalcEditPackQty;
        private System.Windows.Forms.ToolStripMenuItem loadStockFromPacakageToolStripMenuItem;
        public McGridControl gridControl1;
        public McGridView gridView1;
        private McGridColumn colStockViewId1;
        private DevExpress.XtraEditors.Repository.RepositoryItemMemoEdit repositoryItemMemoEdit1;
        private EnterpriseDatasetTableAdapters.PRStockDetailsByGenericDescriptionViewTableAdapter pRStockDetailsByGenericDescriptionViewTableAdapter;
        private DevExpress.XtraEditors.Repository.RepositoryItemCheckEdit repositoryItemCheckEditIsTaxIncluded;
        private DevExpress.XtraEditors.Repository.RepositoryItemCheckEdit repositoryItemCheckEditUnitCostIsTaxIncluded;
        private DevExpress.Xpo.XPDataView xpDataViewPODetail;
        public McGridColumn colTotalCostTaxExcluded;
        public McGridColumn colTotalCostTaxIncluded;
        private DevExpress.Xpo.XPDataView xpDataViewPRDetailsView;
        public McGridColumn colVAT_InputAmount;
        public McGridColumn colStockId;
        public McGridColumn colUnitOfMeasure;
        public McGridColumn colQuantity;
        public McGridColumn colUnitCost;
        public McGridColumn colStockPackageType;
        public McGridColumn colPackageId;
        public McGridColumn colOrderNumber;
        public McGridColumn colDescription;
        public McGridColumn colPQStockId;
        public McGridColumn colPackedUnitCost;
        public McGridColumn colPackedQty;
        public McGridColumn colBrandId;
        public McGridColumn colStockGenericDescriptionId;
        public McGridColumn colIsSelected;
        public McGridColumn colSpecs;
        public McGridColumn colStockViewId;
        public McGridColumn colIsForWholsale;
        public McGridColumn colIsForRetail;
        public McGridColumn colInventoryId;
        public McGridColumn colFreightIn;
        public McGridColumn colIsTaxIncluded;
        public McGridColumn colUnitCostTaxExcluded;
        public McGridColumn colUnitCostTaxIncluded;
        public McGridColumn colPackedUnitCostTax;
        public McGridColumn colUnitCostIsTaxIncluded;
        public McGridColumn colUnitCostTax;
        public McGridColumn colRemarks;
        public McGridColumn colDeliveryPlace;
        public McGridColumn colDiscount;
        public McGridColumn colPackedUnitCostTaxExcluded;
        public McGridColumn colPackedUnitCostTaxIncluded;
        public McGridColumn colPackedTotalCostTaxExcluded;
        public McGridColumn colPackedTotalCostTaxIncluded;
        private McGridColumn gridColumn2;
        private McGridColumn gridColumn5;
        private McGridColumn colPartNumber;
        private McGridColumn colPartNumber1;
        private McGridColumn colRetailPrice;
        private DevExpress.XtraEditors.Repository.RepositoryItemCalcEdit repositoryItemCalcEditPercentDiscount;
        private McGridColumn colUnitPriceDiscount;
        private DevExpress.XtraEditors.Repository.RepositoryItemCalcEdit repositoryItemCalcEditRetailPrice;
        private DerivedClasses.RepositoryItemMcSearchLookUpEdit repositoryItemMcSearchLookUpEditStock;
        private DerivedClasses.McGridView repositoryItemMcSearchLookUpEdit1View;
        private DerivedClasses.McGridColumn colDescription1;
        private DerivedClasses.McGridColumn colStockId1;
        private DerivedClasses.McGridColumn colPartNumber2;
        private McGridColumn colPurchaseRequestBranchId;
        private DerivedClasses.RepositoryItemMcSearchLookUpEdit repositoryItemMcSearchLookUpEditPRBranch;
        private DerivedClasses.McGridView mcGridView1;
        private McGridColumn colPurchaseRequestId;
        private McGridColumn colPurchaseRequestDetailId;
        private McGridColumn colPurchasePaymentTerms;
        private McGridColumn colPurchaseOrderId;
        private McGridColumn colPurchaseOrderStockId;
        private McGridColumn colIsPurchaseRequestBranchPaid;
        private McGridColumn colVoucherId;
        public EnterpriseDataset enterpriseDataset;
        private DerivedClasses.RepositoryItemMcSearchLookUpEdit repositoryItemMcSearchLookUpEditPrepaymentVoucher;
        private InheritedControls.XPDataView xpDataViewPrepaymentVoucher;
        private DerivedClasses.McGridView mcGridView2;
        private McGridColumn colIsPrePayment;
        private McGridColumn colCostCenterId;
        private DerivedClasses.RepositoryItemMcSearchLookUpEdit repositoryItemMcSearchLookUpEditCostCenter;
        private InheritedControls.XPDataView xpDataViewCostCenter;
        private DerivedClasses.McGridView mcGridViewCostCenter;
        private DerivedClasses.McGridColumn mcGridColumn1;
        private DerivedClasses.McGridColumn colCostCenterName;
        private McGridColumn colPrepaymentDocumentIds;
        private McGridColumn colUnitPrice;
        private McGridColumn colUnitPriceIsTaxIncluded;
        private McGridColumn colUnitPriceTaxExcluded;
        private McGridColumn colUnitPriceTaxIncluded;
        private McGridColumn colUnitPriceTax;
        private McGridColumn colTotalPrice;
        private McGridColumn colTotalPriceTaxExcluded;
        private McGridColumn colTotalPriceTaxIncluded;
        private McGridColumn colTotalSalesTaxAmount;
    }
}
