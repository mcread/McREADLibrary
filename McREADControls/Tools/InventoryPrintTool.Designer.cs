namespace Enterprise.Controls.Tools
{
    partial class UserPrintTool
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
            this.accountingDataset1 = new Enterprise.UI.Accounting.AccountingDataset();
            this.voucherHeaderViewTableAdapter = new Enterprise.UI.Accounting.AccountingDatasetTableAdapters.VoucherHeaderViewTableAdapter();
            this.documentInfoViewTableAdapter1 = new Enterprise.UI.Accounting.AccountingDatasetTableAdapters.DocumentInfoViewTableAdapter();
            this.voucherDetailViewTableAdapter = new Enterprise.UI.Accounting.AccountingDatasetTableAdapters.VoucherDetailViewTableAdapter();
            this.bindingSource1 = new System.Windows.Forms.BindingSource(this.components);
            this.inventoryDataset1 = new Enterprise.UI.Inventory.InventoryDataset();
            this.documentInfoViewTableAdapter = new Enterprise.UI.Inventory.InventoryDatasetTableAdapters.DocumentInfoViewTableAdapter();
            this.stockIssuanceDetailViewTableAdapter = new Enterprise.UI.Inventory.InventoryDatasetTableAdapters.StockIssuanceDetailViewTableAdapter();
            this.stockIssuanceTableAdapter = new Enterprise.UI.Inventory.InventoryDatasetTableAdapters.StockIssuanceTableAdapter();
            this.stockIssuanceHeaderViewTableAdapter = new Enterprise.UI.Inventory.InventoryDatasetTableAdapters.StockIssuanceHeaderViewTableAdapter();
            this.stockReceiptViewTableAdapter = new Enterprise.UI.Inventory.InventoryDatasetTableAdapters.StockReceiptViewTableAdapter();
            this.stockReceiptHeaderViewTableAdapter = new Enterprise.UI.Inventory.InventoryDatasetTableAdapters.StockReceiptHeaderViewTableAdapter();
            this.stockReceiptDetailViewTableAdapter = new Enterprise.UI.Inventory.InventoryDatasetTableAdapters.StockReceiptDetailViewTableAdapter();
            this.sOAHeaderViewTableAdapter = new Enterprise.UI.Inventory.InventoryDatasetTableAdapters.SOAHeaderViewTableAdapter();
            this.sOADetailViewTableAdapter = new Enterprise.UI.Inventory.InventoryDatasetTableAdapters.SOADetailViewTableAdapter();
            this.pOHeaderViewTableAdapter = new Enterprise.UI.Inventory.InventoryDatasetTableAdapters.POHeaderViewTableAdapter();
            this.purchaseOrderDetailforStockViewTableAdapter = new Enterprise.UI.Inventory.InventoryDatasetTableAdapters.PurchaseOrderDetailforStockViewTableAdapter();
            this.dRHeaderEntityViewTableAdapter = new Enterprise.UI.Inventory.InventoryDatasetTableAdapters.DRHeaderEntityViewTableAdapter();
            this.deliveryDetailViewTableAdapter = new Enterprise.UI.Inventory.InventoryDatasetTableAdapters.DeliveryDetailViewTableAdapter();
            this.bindingSource2 = new System.Windows.Forms.BindingSource(this.components);
            this.salesHeaderViewTableAdapter = new Enterprise.UI.Inventory.InventoryDatasetTableAdapters.SalesHeaderViewTableAdapter();
            this.salesViewByStockItemTableAdapter = new Enterprise.UI.Inventory.InventoryDatasetTableAdapters.SalesViewByStockItemTableAdapter();
            this.salesReturnHeaderViewTableAdapter = new Enterprise.UI.Inventory.InventoryDatasetTableAdapters.SalesReturnHeaderViewTableAdapter();
            this.salesReturnDetailViewTableAdapter = new Enterprise.UI.Inventory.InventoryDatasetTableAdapters.SalesReturnDetailViewTableAdapter();
            this.pRStockDetailsViewTableAdapter = new Enterprise.UI.Inventory.InventoryDatasetTableAdapters.PRStockDetailsViewTableAdapter();
            this.pRHeaderViewTableAdapter = new Enterprise.UI.Inventory.InventoryDatasetTableAdapters.PRHeaderViewTableAdapter();
            ((System.ComponentModel.ISupportInitialize)(this.accountingDataset1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.bindingSource1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.inventoryDataset1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.bindingSource2)).BeginInit();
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
            this.bindingSource2.DataMember = "PRHeaderView";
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
            // UserPrintTool
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Name = "UserPrintTool";
            this.Size = new System.Drawing.Size(603, 276);
            ((System.ComponentModel.ISupportInitialize)(this.accountingDataset1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.bindingSource1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.inventoryDataset1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.bindingSource2)).EndInit();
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
        private Accounting.AccountingDataset accountingDataset1;
        private Accounting.AccountingDatasetTableAdapters.VoucherHeaderViewTableAdapter voucherHeaderViewTableAdapter;
        private Accounting.AccountingDatasetTableAdapters.DocumentInfoViewTableAdapter documentInfoViewTableAdapter1;
        private Accounting.AccountingDatasetTableAdapters.VoucherDetailViewTableAdapter voucherDetailViewTableAdapter;
        private InventoryDatasetTableAdapters.DRHeaderEntityViewTableAdapter dRHeaderEntityViewTableAdapter;
        private InventoryDatasetTableAdapters.DeliveryDetailViewTableAdapter deliveryDetailViewTableAdapter;
        private System.Windows.Forms.BindingSource bindingSource2;
        private InventoryDatasetTableAdapters.SalesHeaderViewTableAdapter salesHeaderViewTableAdapter;
        private InventoryDatasetTableAdapters.SalesViewByStockItemTableAdapter salesViewByStockItemTableAdapter;
        private InventoryDatasetTableAdapters.SalesReturnHeaderViewTableAdapter salesReturnHeaderViewTableAdapter;
        private InventoryDatasetTableAdapters.SalesReturnDetailViewTableAdapter salesReturnDetailViewTableAdapter;
        private InventoryDatasetTableAdapters.PRStockDetailsViewTableAdapter pRStockDetailsViewTableAdapter;
        private InventoryDatasetTableAdapters.PRHeaderViewTableAdapter pRHeaderViewTableAdapter;
    }
}
