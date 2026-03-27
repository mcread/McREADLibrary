namespace Enterprise.Reports
{
    partial class AccountingPrintTool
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
            //this.trialBalanceSummaryByDocCodeViewTableAdapter = new  EnterpriseReportsDatasetTableAdapters.TrialBalanceSummaryByDocCodeViewTableAdapter();
           // this.trialBalanceDetailViewTableAdapter = new EnterpriseReportsDatasetTableAdapters.TrialBalanceDetailViewTableAdapter();
            //this.trialBalanceDetailSummaryTableAdapter = new  EnterpriseReportsDatasetTableAdapters.TrialBalanceDetailSummaryTableAdapter();
            //this.trialBalanceHeaderTableAdapter = new  EnterpriseReportsDatasetTableAdapters.TrialBalanceHeaderTableAdapter();
            this.xpDataViewDocumentInfoView = new DevExpress.Xpo.XPDataView(this.components);
            this.accountingDataset1 = new Enterprise.Reports.Accounting.AccountingDataset();
            this.bindingSource1 = new System.Windows.Forms.BindingSource(this.components);
            this.aRTradeSummaryByCustomerMonthYearTableAdapter = new Enterprise.Reports.Accounting.AccountingDatasetTableAdapters.ARTradeSummaryByCustomerMonthYearTableAdapter();
            this.customerViewTableAdapter = new Enterprise.Reports.Accounting.AccountingDatasetTableAdapters.CustomerViewTableAdapter();
            this.documentInfoViewTableAdapter = new Enterprise.Reports.Accounting.AccountingDatasetTableAdapters.DocumentInfoViewTableAdapter();
            this.aRTradeSummaryByCustomerMonthYearAccordingToStatementOfAccountViewTableAdapter = new Enterprise.Reports.Accounting.AccountingDatasetTableAdapters.ARTradeSummaryByCustomerMonthYearAccordingToStatementOfAccountViewTableAdapter();
            this.voucherHeaderViewTableAdapter = new Enterprise.Reports.Accounting.AccountingDatasetTableAdapters.VoucherHeaderViewTableAdapter();
            this.voucherDetailViewTableAdapter = new Enterprise.Reports.Accounting.AccountingDatasetTableAdapters.VoucherDetailViewTableAdapter();
            this.cashReceiptViewTableAdapter = new Enterprise.Reports.Accounting.AccountingDatasetTableAdapters.CashReceiptViewTableAdapter();
            this.cashReceiptTableAdapter = new Enterprise.Reports.Accounting.AccountingDatasetTableAdapters.CashReceiptTableAdapter();
            this.cashReceiptDetailTableAdapter = new Enterprise.Reports.Accounting.AccountingDatasetTableAdapters.CashReceiptDetailTableAdapter();
            this.managersViewTableAdapter = new Enterprise.Reports.Accounting.AccountingDatasetTableAdapters.ManagersViewTableAdapter();
            this.cashReceiptDetailViewTableAdapter = new Enterprise.Reports.Accounting.AccountingDatasetTableAdapters.CashReceiptDetailViewTableAdapter();
            this.checkRegisterTableAdapter = new Enterprise.Reports.Accounting.AccountingDatasetTableAdapters.CheckRegisterTableAdapter();
            ((System.ComponentModel.ISupportInitialize)(this.xpDataViewDocumentInfoView)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.accountingDataset1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.bindingSource1)).BeginInit();
            this.SuspendLayout();
            // 
            // trialBalanceSummaryByDocCodeViewTableAdapter
            // 
           // this.trialBalanceSummaryByDocCodeViewTableAdapter.ClearBeforeFill = true;
            // 
            // trialBalanceDetailViewTableAdapter
            // 
            //this.trialBalanceDetailViewTableAdapter.ClearBeforeFill = true;
            // 
            // trialBalanceDetailSummaryTableAdapter
            // 
            //this.trialBalanceDetailSummaryTableAdapter.ClearBeforeFill = true;
            // 
            // trialBalanceHeaderTableAdapter
            // 
           // this.trialBalanceHeaderTableAdapter.ClearBeforeFill = true;
            // 
            // xpDataViewDocumentInfoView
            // 
            this.xpDataViewDocumentInfoView.Properties.AddRange(new DevExpress.Xpo.DataViewProperty[] {
            new DevExpress.Xpo.DataViewProperty("CompanyId", typeof(int)),
            new DevExpress.Xpo.DataViewProperty("CompanyName", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("CompanyAddress", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("ContactPersonName", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("ContactPersonTitle", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("DocCode", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("TransactionDate", typeof(System.DateTime)),
            new DevExpress.Xpo.DataViewProperty("DocNo", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("DocumentTitle", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("DepartmentId", typeof(int)),
            new DevExpress.Xpo.DataViewProperty("DocumentId", typeof(int)),
            new DevExpress.Xpo.DataViewProperty("CompanyLogo", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("ContactInfoId", typeof(int)),
            new DevExpress.Xpo.DataViewProperty("Phone", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("Fax", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("Email", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("PostalCode", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("[Personnel Name]", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("CreatedBy", typeof(int)),
            new DevExpress.Xpo.DataViewProperty("Username", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("BranchCode", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("BranchName", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("BranchAddress", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("IsCancelled", typeof(bool)),
            new DevExpress.Xpo.DataViewProperty("BranchId", typeof(int))});
            // 
            // accountingDataset1
            // 
            this.accountingDataset1.DataSetName = "AccountingDataset";
            this.accountingDataset1.EnforceConstraints = false;
            this.accountingDataset1.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // bindingSource1
            // 
            this.bindingSource1.DataMember = "CheckRegister";
            this.bindingSource1.DataSource = this.accountingDataset1;
            // 
            // aRTradeSummaryByCustomerMonthYearTableAdapter
            // 
            this.aRTradeSummaryByCustomerMonthYearTableAdapter.ClearBeforeFill = true;
            // 
            // customerViewTableAdapter
            // 
            this.customerViewTableAdapter.ClearBeforeFill = true;
            // 
            // documentInfoViewTableAdapter
            // 
            this.documentInfoViewTableAdapter.ClearBeforeFill = true;
            // 
            // aRTradeSummaryByCustomerMonthYearAccordingToStatementOfAccountViewTableAdapter
            // 
            this.aRTradeSummaryByCustomerMonthYearAccordingToStatementOfAccountViewTableAdapter.ClearBeforeFill = true;
            // 
            // voucherHeaderViewTableAdapter
            // 
            this.voucherHeaderViewTableAdapter.ClearBeforeFill = true;
            // 
            // voucherDetailViewTableAdapter
            // 
            this.voucherDetailViewTableAdapter.ClearBeforeFill = true;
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
            // managersViewTableAdapter
            // 
            this.managersViewTableAdapter.ClearBeforeFill = true;
            // 
            // cashReceiptDetailViewTableAdapter
            // 
            this.cashReceiptDetailViewTableAdapter.ClearBeforeFill = true;
            // 
            // checkRegisterTableAdapter
            // 
            this.checkRegisterTableAdapter.ClearBeforeFill = true;
            // 
            // AccountingPrintTool
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Name = "AccountingPrintTool";
            this.Size = new System.Drawing.Size(661, 150);
            this.Load += new System.EventHandler(this.AccountingPrintTool_Load);
            ((System.ComponentModel.ISupportInitialize)(this.xpDataViewDocumentInfoView)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.accountingDataset1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.bindingSource1)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private Enterprise.Reports.Accounting.AccountingDataset accountingDataset1;
        private System.Windows.Forms.BindingSource bindingSource1;
        private Enterprise.Reports.Accounting.AccountingDatasetTableAdapters.ARTradeSummaryByCustomerMonthYearTableAdapter aRTradeSummaryByCustomerMonthYearTableAdapter;
        private Enterprise.Reports.Accounting.AccountingDatasetTableAdapters.CustomerViewTableAdapter customerViewTableAdapter;
        private Enterprise.Reports.Accounting.AccountingDatasetTableAdapters.DocumentInfoViewTableAdapter documentInfoViewTableAdapter;
        private Enterprise.Reports.Accounting.AccountingDatasetTableAdapters.ARTradeSummaryByCustomerMonthYearAccordingToStatementOfAccountViewTableAdapter aRTradeSummaryByCustomerMonthYearAccordingToStatementOfAccountViewTableAdapter;
        private Enterprise.Reports.Accounting.AccountingDatasetTableAdapters.VoucherHeaderViewTableAdapter voucherHeaderViewTableAdapter;
        private Enterprise.Reports.Accounting.AccountingDatasetTableAdapters.VoucherDetailViewTableAdapter voucherDetailViewTableAdapter;
    //    private Enterprise.Reports.EnterpriseReportsDatasetTableAdapters.TrialBalanceSummaryByDocCodeViewTableAdapter trialBalanceSummaryByDocCodeViewTableAdapter;
     //   private Enterprise.Reports.EnterpriseReportsDatasetTableAdapters.TrialBalanceDetailViewTableAdapter trialBalanceDetailViewTableAdapter;
     //   private Enterprise.Reports.EnterpriseReportsDatasetTableAdapters.TrialBalanceDetailSummaryTableAdapter trialBalanceDetailSummaryTableAdapter;
     //   private Enterprise.Reports.EnterpriseReportsDatasetTableAdapters.TrialBalanceHeaderTableAdapter trialBalanceHeaderTableAdapter;
        private DevExpress.Xpo.XPDataView xpDataViewDocumentInfoView;
        private Enterprise.Reports.Accounting.AccountingDatasetTableAdapters.CashReceiptViewTableAdapter cashReceiptViewTableAdapter;
        private Enterprise.Reports.Accounting.AccountingDatasetTableAdapters.CashReceiptTableAdapter cashReceiptTableAdapter;
        private Enterprise.Reports.Accounting.AccountingDatasetTableAdapters.CashReceiptDetailTableAdapter cashReceiptDetailTableAdapter;
        private Enterprise.Reports.Accounting.AccountingDatasetTableAdapters.ManagersViewTableAdapter managersViewTableAdapter;
        private Enterprise.Reports.Accounting.AccountingDatasetTableAdapters.CashReceiptDetailViewTableAdapter cashReceiptDetailViewTableAdapter;
        private Enterprise.Reports.Accounting.AccountingDatasetTableAdapters.CheckRegisterTableAdapter checkRegisterTableAdapter;
    }
}
