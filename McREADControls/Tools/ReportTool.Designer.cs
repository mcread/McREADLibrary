namespace Enterprise.Controls.Tools
{
    partial class ReportTool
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
            this.bindingSource1 = new System.Windows.Forms.BindingSource(this.components);
            this.enterpriseDataset = new Enterprise.Controls.EnterpriseDataset();
            this.documentInfoViewTableAdapter = new Enterprise.Controls.EnterpriseDatasetTableAdapters.DocumentInfoViewTableAdapter();
            this.voucherHeaderViewTableAdapter = new Enterprise.Controls.EnterpriseDatasetTableAdapters.VoucherHeaderViewTableAdapter();
            this.voucherDetailViewTableAdapter = new Enterprise.Controls.EnterpriseDatasetTableAdapters.VoucherDetailViewTableAdapter();
            this.managersViewTableAdapter = new Enterprise.Controls.EnterpriseDatasetTableAdapters.ManagersViewTableAdapter();
            this.cashReceiptViewTableAdapter = new Enterprise.Controls.EnterpriseDatasetTableAdapters.CashReceiptViewTableAdapter();
            this.cashReceiptTableAdapter = new Enterprise.Controls.EnterpriseDatasetTableAdapters.CashReceiptTableAdapter();
            this.cashReceiptDetailTableAdapter = new Enterprise.Controls.EnterpriseDatasetTableAdapters.CashReceiptDetailTableAdapter();
            this.pOHeaderViewTableAdapter = new Enterprise.Controls.EnterpriseDatasetTableAdapters.POHeaderViewTableAdapter();
            this.purchaseOrderDetailForStockTableAdapter = new Enterprise.Controls.EnterpriseDatasetTableAdapters.PurchaseOrderDetailForStockTableAdapter();
            this.purchaseOrderDetailforStockViewTableAdapter = new Enterprise.Controls.EnterpriseDatasetTableAdapters.PurchaseOrderDetailforStockViewTableAdapter();
            ((System.ComponentModel.ISupportInitialize)(this.Root)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControl)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.bindingSource1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.enterpriseDataset)).BeginInit();
            this.SuspendLayout();
            // 
            // Root
            // 
            this.Root.Size = new System.Drawing.Size(1110, 259);
            // 
            // layoutControl
            // 
            this.layoutControl.OptionsCustomizationForm.ShowPropertyGrid = true;
            this.layoutControl.OptionsPrint.AppearanceGroupCaption.BackColor = System.Drawing.Color.LightGray;
            this.layoutControl.OptionsPrint.AppearanceGroupCaption.Font = new System.Drawing.Font("Tahoma", 10.25F);
            this.layoutControl.OptionsPrint.AppearanceGroupCaption.Options.UseBackColor = true;
            this.layoutControl.OptionsPrint.AppearanceGroupCaption.Options.UseFont = true;
            this.layoutControl.OptionsPrint.AppearanceGroupCaption.Options.UseTextOptions = true;
            this.layoutControl.OptionsPrint.AppearanceGroupCaption.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.layoutControl.OptionsPrint.AppearanceGroupCaption.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Center;
            this.layoutControl.OptionsSerialization.RestoreAppearanceItemCaption = true;
            this.layoutControl.OptionsSerialization.RestoreAppearanceTabPage = true;
            this.layoutControl.OptionsSerialization.RestoreGroupEnabled = true;
            this.layoutControl.OptionsSerialization.RestoreGroupPadding = true;
            this.layoutControl.OptionsSerialization.RestoreGroupSpacing = true;
            this.layoutControl.OptionsSerialization.RestoreLayoutGroupAppearanceGroup = true;
            this.layoutControl.OptionsSerialization.RestoreLayoutItemEnabled = true;
            this.layoutControl.OptionsSerialization.RestoreLayoutItemPadding = true;
            this.layoutControl.OptionsSerialization.RestoreLayoutItemSpacing = true;
            this.layoutControl.OptionsSerialization.RestoreRootGroupPadding = true;
            this.layoutControl.OptionsSerialization.RestoreRootGroupSpacing = true;
            this.layoutControl.OptionsSerialization.RestoreTabbedGroupPadding = true;
            this.layoutControl.OptionsSerialization.RestoreTabbedGroupSpacing = true;
            this.layoutControl.OptionsSerialization.RestoreTextToControlDistance = true;
            this.layoutControl.OptionsSerialization.StoreAppearance = DevExpress.Utils.DefaultBoolean.True;
            this.layoutControl.OptionsSerialization.StoreEnabledState = DevExpress.Utils.DefaultBoolean.True;
            this.layoutControl.OptionsSerialization.StorePrintOptions = DevExpress.Utils.DefaultBoolean.True;
            this.layoutControl.OptionsSerialization.StoreSpaceOptions = DevExpress.Utils.DefaultBoolean.True;
            this.layoutControl.OptionsSerialization.StoreText = DevExpress.Utils.DefaultBoolean.True;
            this.layoutControl.OptionsView.AllowGlyphSkinning = true;
            this.layoutControl.Size = new System.Drawing.Size(1110, 259);
            // 
            // bindingSource1
            // 
            this.bindingSource1.DataMember = "PurchaseOrderDetailforStockView";
            this.bindingSource1.DataSource = this.enterpriseDataset;
            // 
            // enterpriseDataset
            // 
            this.enterpriseDataset.DataSetName = "EnterpriseDataset";
            this.enterpriseDataset.EnforceConstraints = false;
            this.enterpriseDataset.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // documentInfoViewTableAdapter
            // 
            this.documentInfoViewTableAdapter.ClearBeforeFill = true;
            // 
            // voucherHeaderViewTableAdapter
            // 
            this.voucherHeaderViewTableAdapter.ClearBeforeFill = true;
            // 
            // voucherDetailViewTableAdapter
            // 
            this.voucherDetailViewTableAdapter.ClearBeforeFill = true;
            // 
            // managersViewTableAdapter
            // 
            this.managersViewTableAdapter.ClearBeforeFill = true;
            // 
            // cashReceiptViewTableAdapter
            // 
            this.cashReceiptViewTableAdapter.ClearBeforeFill = true;
            // 
            // cashReceiptTableAdapter
            // 
            this.cashReceiptTableAdapter.ClearBeforeFill = true;
            // 
            // cashReceiptDetailTableAdapter
            // 
            this.cashReceiptDetailTableAdapter.ClearBeforeFill = true;
            // 
            // pOHeaderViewTableAdapter
            // 
            this.pOHeaderViewTableAdapter.ClearBeforeFill = true;
            // 
            // purchaseOrderDetailForStockTableAdapter
            // 
            this.purchaseOrderDetailForStockTableAdapter.ClearBeforeFill = true;
            // 
            // purchaseOrderDetailforStockViewTableAdapter
            // 
            this.purchaseOrderDetailforStockViewTableAdapter.ClearBeforeFill = true;
            // 
            // ReportTool
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.Name = "ReportTool";
            this.Size = new System.Drawing.Size(1110, 259);
            ((System.ComponentModel.ISupportInitialize)(this.Root)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControl)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.bindingSource1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.enterpriseDataset)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.BindingSource bindingSource1;
        private EnterpriseDataset enterpriseDataset;
        private EnterpriseDatasetTableAdapters.DocumentInfoViewTableAdapter documentInfoViewTableAdapter;
        private EnterpriseDatasetTableAdapters.VoucherHeaderViewTableAdapter voucherHeaderViewTableAdapter;
        private EnterpriseDatasetTableAdapters.VoucherDetailViewTableAdapter voucherDetailViewTableAdapter;
        private EnterpriseDatasetTableAdapters.ManagersViewTableAdapter managersViewTableAdapter;
        private EnterpriseDatasetTableAdapters.CashReceiptViewTableAdapter cashReceiptViewTableAdapter;
        private EnterpriseDatasetTableAdapters.CashReceiptTableAdapter cashReceiptTableAdapter;
        private EnterpriseDatasetTableAdapters.CashReceiptDetailTableAdapter cashReceiptDetailTableAdapter;
        private EnterpriseDatasetTableAdapters.POHeaderViewTableAdapter pOHeaderViewTableAdapter;
        private EnterpriseDatasetTableAdapters.PurchaseOrderDetailForStockTableAdapter purchaseOrderDetailForStockTableAdapter;
        private EnterpriseDatasetTableAdapters.PurchaseOrderDetailforStockViewTableAdapter purchaseOrderDetailforStockViewTableAdapter;
    }
}
