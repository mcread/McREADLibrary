namespace Enterprise.Reports
{
    partial class InventoryPrintTool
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
            this.accountingDataset1 = new Enterprise.Reports.AccountingDataset();
            this.voucherHeaderViewTableAdapter = new Enterprise.Reports.AccountingDatasetTableAdapters.VoucherHeaderViewTableAdapter();
            this.documentInfoViewTableAdapter1 = new Enterprise.Reports.AccountingDatasetTableAdapters.DocumentInfoViewTableAdapter();
            this.voucherDetailViewTableAdapter = new Enterprise.Reports.AccountingDatasetTableAdapters.VoucherDetailViewTableAdapter();
            this.bindingSource1 = new System.Windows.Forms.BindingSource(this.components);
            this.inventoryDataset1 = new Enterprise.Reports.InventoryDataset();
            this.documentInfoViewTableAdapter = new Enterprise.Reports.InventoryDatasetTableAdapters.DocumentInfoViewTableAdapter();
            this.stockIssuanceDetailViewTableAdapter = new Enterprise.Reports.InventoryDatasetTableAdapters.StockIssuanceDetailViewTableAdapter();
            this.stockIssuanceTableAdapter = new Enterprise.Reports.InventoryDatasetTableAdapters.StockIssuanceTableAdapter();
            this.stockIssuanceHeaderViewTableAdapter = new Enterprise.Reports.InventoryDatasetTableAdapters.StockIssuanceHeaderViewTableAdapter();
            this.stockReceiptViewTableAdapter = new Enterprise.Reports.InventoryDatasetTableAdapters.StockReceiptViewTableAdapter();
            this.stockReceiptHeaderViewTableAdapter = new Enterprise.Reports.InventoryDatasetTableAdapters.StockReceiptHeaderViewTableAdapter();
            this.stockReceiptDetailViewTableAdapter = new Enterprise.Reports.InventoryDatasetTableAdapters.StockReceiptDetailViewTableAdapter();
            this.sOAHeaderViewTableAdapter = new Enterprise.Reports.InventoryDatasetTableAdapters.SOAHeaderViewTableAdapter();
            this.sOADetailViewTableAdapter = new Enterprise.Reports.InventoryDatasetTableAdapters.SOADetailViewTableAdapter();
            this.pOHeaderViewTableAdapter = new Enterprise.Reports.InventoryDatasetTableAdapters.POHeaderViewTableAdapter();
            this.purchaseOrderDetailforStockViewTableAdapter = new Enterprise.Reports.InventoryDatasetTableAdapters.PurchaseOrderDetailforStockViewTableAdapter();
            this.dRHeaderEntityViewTableAdapter = new Enterprise.Reports.InventoryDatasetTableAdapters.DRHeaderEntityViewTableAdapter();
            this.deliveryDetailViewTableAdapter = new Enterprise.Reports.InventoryDatasetTableAdapters.DeliveryDetailViewTableAdapter();
            this.bindingSource2 = new System.Windows.Forms.BindingSource(this.components);
            this.salesHeaderViewTableAdapter = new Enterprise.Reports.InventoryDatasetTableAdapters.SalesHeaderViewTableAdapter();
            this.salesViewByStockItemTableAdapter = new Enterprise.Reports.InventoryDatasetTableAdapters.SalesViewByStockItemTableAdapter();
            this.salesReturnHeaderViewTableAdapter = new Enterprise.Reports.InventoryDatasetTableAdapters.SalesReturnHeaderViewTableAdapter();
            this.salesReturnDetailViewTableAdapter = new Enterprise.Reports.InventoryDatasetTableAdapters.SalesReturnDetailViewTableAdapter();
            this.pRStockDetailsViewTableAdapter = new Enterprise.Reports.InventoryDatasetTableAdapters.PRStockDetailsViewTableAdapter();
            this.pRHeaderViewTableAdapter = new Enterprise.Reports.InventoryDatasetTableAdapters.PRHeaderViewTableAdapter();
            this.salesOrderDetailViewTableAdapter = new Enterprise.Reports.InventoryDatasetTableAdapters.SalesOrderDetailViewTableAdapter();
            this.salesOrderHeaderViewTableAdapter = new Enterprise.Reports.InventoryDatasetTableAdapters.SalesOrderHeaderViewTableAdapter();
            this.xpDataViewDocumentInfoView = new Enterprise.Controls.InheritedControls.XPDataView();
            this.xpDataViewPOHeaderView = new Enterprise.Controls.InheritedControls.XPDataView();
            this.xpDataViewPurchaseOrderDetailforStockView = new Enterprise.Controls.InheritedControls.XPDataView();
            ((System.ComponentModel.ISupportInitialize)(this.accountingDataset1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.bindingSource1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.inventoryDataset1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.bindingSource2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.xpDataViewDocumentInfoView)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.xpDataViewPOHeaderView)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.xpDataViewPurchaseOrderDetailforStockView)).BeginInit();
            this.SuspendLayout();
            // 
            // accountingDataset1
            // 
            this.accountingDataset1.DataSetName = "AccountingDataset";
            this.accountingDataset1.EnforceConstraints = false;
            this.accountingDataset1.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // voucherHeaderViewTableAdapter
            // 
            this.voucherHeaderViewTableAdapter.ClearBeforeFill = true;
            // 
            // documentInfoViewTableAdapter1
            // 
            this.documentInfoViewTableAdapter1.ClearBeforeFill = true;
            // 
            // voucherDetailViewTableAdapter
            // 
            this.voucherDetailViewTableAdapter.ClearBeforeFill = true;
            // 
            // bindingSource1
            // 
            this.bindingSource1.DataMember = "SalesReturnDetailView";
            this.bindingSource1.DataSource = this.inventoryDataset1;
            // 
            // inventoryDataset1
            // 
            this.inventoryDataset1.DataSetName = "InventoryDataset";
            this.inventoryDataset1.EnforceConstraints = false;
            this.inventoryDataset1.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // documentInfoViewTableAdapter
            // 
            this.documentInfoViewTableAdapter.ClearBeforeFill = true;
            // 
            // stockIssuanceDetailViewTableAdapter
            // 
            this.stockIssuanceDetailViewTableAdapter.ClearBeforeFill = true;
            // 
            // stockIssuanceTableAdapter
            // 
            this.stockIssuanceTableAdapter.ClearBeforeFill = true;
            // 
            // stockIssuanceHeaderViewTableAdapter
            // 
            this.stockIssuanceHeaderViewTableAdapter.ClearBeforeFill = true;
            // 
            // stockReceiptViewTableAdapter
            // 
            this.stockReceiptViewTableAdapter.ClearBeforeFill = true;
            // 
            // stockReceiptHeaderViewTableAdapter
            // 
            this.stockReceiptHeaderViewTableAdapter.ClearBeforeFill = true;
            // 
            // stockReceiptDetailViewTableAdapter
            // 
            this.stockReceiptDetailViewTableAdapter.ClearBeforeFill = true;
            // 
            // sOAHeaderViewTableAdapter
            // 
            this.sOAHeaderViewTableAdapter.ClearBeforeFill = true;
            // 
            // sOADetailViewTableAdapter
            // 
            this.sOADetailViewTableAdapter.ClearBeforeFill = true;
            // 
            // pOHeaderViewTableAdapter
            // 
            this.pOHeaderViewTableAdapter.ClearBeforeFill = true;
            // 
            // purchaseOrderDetailforStockViewTableAdapter
            // 
            this.purchaseOrderDetailforStockViewTableAdapter.ClearBeforeFill = true;
            // 
            // dRHeaderEntityViewTableAdapter
            // 
            this.dRHeaderEntityViewTableAdapter.ClearBeforeFill = true;
            // 
            // deliveryDetailViewTableAdapter
            // 
            this.deliveryDetailViewTableAdapter.ClearBeforeFill = true;
            // 
            // bindingSource2
            // 
            this.bindingSource2.DataMember = "SalesOrderHeaderView";
            this.bindingSource2.DataSource = this.inventoryDataset1;
            // 
            // salesHeaderViewTableAdapter
            // 
            this.salesHeaderViewTableAdapter.ClearBeforeFill = true;
            // 
            // salesViewByStockItemTableAdapter
            // 
            this.salesViewByStockItemTableAdapter.ClearBeforeFill = true;
            // 
            // salesReturnHeaderViewTableAdapter
            // 
            this.salesReturnHeaderViewTableAdapter.ClearBeforeFill = true;
            // 
            // salesReturnDetailViewTableAdapter
            // 
            this.salesReturnDetailViewTableAdapter.ClearBeforeFill = true;
            // 
            // pRStockDetailsViewTableAdapter
            // 
            this.pRStockDetailsViewTableAdapter.ClearBeforeFill = true;
            // 
            // pRHeaderViewTableAdapter
            // 
            this.pRHeaderViewTableAdapter.ClearBeforeFill = true;
            // 
            // salesOrderDetailViewTableAdapter
            // 
            this.salesOrderDetailViewTableAdapter.ClearBeforeFill = true;
            // 
            // salesOrderHeaderViewTableAdapter
            // 
            this.salesOrderHeaderViewTableAdapter.ClearBeforeFill = true;
            // 
            // xpDataViewDocumentInfoView
            // 
            this.xpDataViewDocumentInfoView.Properties.AddRange(new DevExpress.Xpo.DataViewProperty[] {
            new DevExpress.Xpo.DataViewProperty("CompanyId", typeof(int)),
            new DevExpress.Xpo.DataViewProperty("DocCode", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("TransactionDate", typeof(System.DateTime)),
            new DevExpress.Xpo.DataViewProperty("DocNo", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("DocumentTitle", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("DepartmentId", typeof(int)),
            new DevExpress.Xpo.DataViewProperty("DocumentId", typeof(int)),
            new DevExpress.Xpo.DataViewProperty("Phone", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("Fax", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("Email", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("PostalCode", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("CreatedBy", typeof(int)),
            new DevExpress.Xpo.DataViewProperty("Username", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("IsCancelled", typeof(bool)),
            new DevExpress.Xpo.DataViewProperty("BranchId", typeof(int)),
            new DevExpress.Xpo.DataViewProperty("BranchCode", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("OfficeCode", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("BranchName", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("BranchAddress", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("ContactPersonName", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("ContactPersonTitle", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("ContactInfoId", typeof(int)),
            new DevExpress.Xpo.DataViewProperty("CompanyName", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("CompanyAddress", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("PersonName", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("ReferenceDoc", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("ReferenceDoc2", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("Created", typeof(System.DateTime)),
            new DevExpress.Xpo.DataViewProperty("Address1", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("Address2", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("TIN", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("SSS_EmployerId", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("PHIC_EmployerId", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("GSIS_EmployerId", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("HDMF_EmployerId", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("CompanyLogo", typeof(byte[])),
            new DevExpress.Xpo.DataViewProperty("CompanyAddress2", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("MainDocNO", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("HostBranchId", typeof(int))});
            this.xpDataViewDocumentInfoView.session = null;
            this.xpDataViewDocumentInfoView.ViewName = "DocumentInfoView";
            this.xpDataViewDocumentInfoView.WhereClause = null;
            // 
            // xpDataViewPOHeaderView
            // 
            this.xpDataViewPOHeaderView.Properties.AddRange(new DevExpress.Xpo.DataViewProperty[] {
            new DevExpress.Xpo.DataViewProperty("PONo", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("DocumentId", typeof(int)),
            new DevExpress.Xpo.DataViewProperty("ProviderId", typeof(int)),
            new DevExpress.Xpo.DataViewProperty("TransactionDate", typeof(System.DateTime)),
            new DevExpress.Xpo.DataViewProperty("IsCancelled", typeof(bool)),
            new DevExpress.Xpo.DataViewProperty("ProviderName", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("ContactInfoId", typeof(int)),
            new DevExpress.Xpo.DataViewProperty("PurchaseOrderId", typeof(int)),
            new DevExpress.Xpo.DataViewProperty("ContactPerson", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("ContactTitle", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("Address1", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("Address2", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("Phone", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("Fax", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("Email", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("DateAwarded", typeof(System.DateTime)),
            new DevExpress.Xpo.DataViewProperty("TotalAmount", typeof(decimal)),
            new DevExpress.Xpo.DataViewProperty("PaymentTerm", typeof(int)),
            new DevExpress.Xpo.DataViewProperty("POStatus", typeof(byte)),
            new DevExpress.Xpo.DataViewProperty("IsApproved", typeof(bool)),
            new DevExpress.Xpo.DataViewProperty("ApprovedBy", typeof(int)),
            new DevExpress.Xpo.DataViewProperty("LastName", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("FirstName", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("MiddleName", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("NameSuffix", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("PersonName", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("Signature", typeof(byte[])),
            new DevExpress.Xpo.DataViewProperty("DateOfApproval", typeof(System.DateTime)),
            new DevExpress.Xpo.DataViewProperty("BranchId", typeof(int)),
            new DevExpress.Xpo.DataViewProperty("HostBranchId", typeof(int)),
            new DevExpress.Xpo.DataViewProperty("Remarks", typeof(string))});
            this.xpDataViewPOHeaderView.session = null;
            this.xpDataViewPOHeaderView.ViewName = "POHeaderView";
            this.xpDataViewPOHeaderView.WhereClause = null;
            // 
            // xpDataViewPurchaseOrderDetailforStockView
            // 
            this.xpDataViewPurchaseOrderDetailforStockView.Properties.AddRange(new DevExpress.Xpo.DataViewProperty[] {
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
            this.xpDataViewPurchaseOrderDetailforStockView.session = null;
            this.xpDataViewPurchaseOrderDetailforStockView.ViewName = "PurchaseOrderDetailforStockView";
            this.xpDataViewPurchaseOrderDetailforStockView.WhereClause = null;
            // 
            // InventoryPrintTool
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Name = "InventoryPrintTool";
            this.Size = new System.Drawing.Size(603, 276);
            ((System.ComponentModel.ISupportInitialize)(this.accountingDataset1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.bindingSource1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.inventoryDataset1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.bindingSource2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.xpDataViewDocumentInfoView)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.xpDataViewPOHeaderView)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.xpDataViewPurchaseOrderDetailforStockView)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private InventoryDataset inventoryDataset1;
        private System.Windows.Forms.BindingSource bindingSource1;
        private InventoryDatasetTableAdapters.DocumentInfoViewTableAdapter documentInfoViewTableAdapter;
        private InventoryDatasetTableAdapters.StockIssuanceDetailViewTableAdapter stockIssuanceDetailViewTableAdapter;
        private InventoryDatasetTableAdapters.StockIssuanceTableAdapter stockIssuanceTableAdapter;
        private InventoryDatasetTableAdapters.StockIssuanceHeaderViewTableAdapter stockIssuanceHeaderViewTableAdapter;
        private InventoryDatasetTableAdapters.StockReceiptViewTableAdapter stockReceiptViewTableAdapter;
        private InventoryDatasetTableAdapters.StockReceiptHeaderViewTableAdapter stockReceiptHeaderViewTableAdapter;
        private InventoryDatasetTableAdapters.StockReceiptDetailViewTableAdapter stockReceiptDetailViewTableAdapter;
        private InventoryDatasetTableAdapters.SOAHeaderViewTableAdapter sOAHeaderViewTableAdapter;
        private InventoryDatasetTableAdapters.SOADetailViewTableAdapter sOADetailViewTableAdapter;
        private InventoryDatasetTableAdapters.POHeaderViewTableAdapter pOHeaderViewTableAdapter;
        private InventoryDatasetTableAdapters.PurchaseOrderDetailforStockViewTableAdapter purchaseOrderDetailforStockViewTableAdapter;
        private Enterprise.Reports.AccountingDataset accountingDataset1;
        private Enterprise.Reports.AccountingDatasetTableAdapters.VoucherHeaderViewTableAdapter voucherHeaderViewTableAdapter;
        private Enterprise.Reports.AccountingDatasetTableAdapters.DocumentInfoViewTableAdapter documentInfoViewTableAdapter1;
        private Enterprise.Reports.AccountingDatasetTableAdapters.VoucherDetailViewTableAdapter voucherDetailViewTableAdapter;
        private InventoryDatasetTableAdapters.DRHeaderEntityViewTableAdapter dRHeaderEntityViewTableAdapter;
        private InventoryDatasetTableAdapters.DeliveryDetailViewTableAdapter deliveryDetailViewTableAdapter;
        private System.Windows.Forms.BindingSource bindingSource2;
        private InventoryDatasetTableAdapters.SalesHeaderViewTableAdapter salesHeaderViewTableAdapter;
        private InventoryDatasetTableAdapters.SalesViewByStockItemTableAdapter salesViewByStockItemTableAdapter;
        private InventoryDatasetTableAdapters.SalesReturnHeaderViewTableAdapter salesReturnHeaderViewTableAdapter;
        private InventoryDatasetTableAdapters.SalesReturnDetailViewTableAdapter salesReturnDetailViewTableAdapter;
        private InventoryDatasetTableAdapters.PRStockDetailsViewTableAdapter pRStockDetailsViewTableAdapter;
        private InventoryDatasetTableAdapters.PRHeaderViewTableAdapter pRHeaderViewTableAdapter;
        private InventoryDatasetTableAdapters.SalesOrderDetailViewTableAdapter salesOrderDetailViewTableAdapter;
        private InventoryDatasetTableAdapters.SalesOrderHeaderViewTableAdapter salesOrderHeaderViewTableAdapter;
        private Enterprise.Controls.InheritedControls.XPDataView xpDataViewDocumentInfoView;
        private Enterprise.Controls.InheritedControls.XPDataView xpDataViewPOHeaderView;
        private Enterprise.Controls.InheritedControls.XPDataView xpDataViewPurchaseOrderDetailforStockView;
    }
}
