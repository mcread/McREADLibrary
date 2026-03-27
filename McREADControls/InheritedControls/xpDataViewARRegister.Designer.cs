namespace Enterprise.Controls.InheritedControls
{
    partial class xpDataViewARRegister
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
            ((System.ComponentModel.ISupportInitialize)(this)).BeginInit();
            // 
            // xpDataViewARRegister
            // 
            this.Properties.AddRange(new DevExpress.Xpo.DataViewProperty[] {
            new DevExpress.Xpo.DataViewProperty("DocumentId", typeof(int)),
            new DevExpress.Xpo.DataViewProperty("SalesHeaderId", typeof(int)),
            new DevExpress.Xpo.DataViewProperty("ContactId", typeof(int)),
            new DevExpress.Xpo.DataViewProperty("DocNo", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("TransactionDate", typeof(System.DateTime)),
            new DevExpress.Xpo.DataViewProperty("CustomerId", typeof(int)),
            new DevExpress.Xpo.DataViewProperty("CollectorId", typeof(int)),
            new DevExpress.Xpo.DataViewProperty("PaymentInterval", typeof(byte)),
            new DevExpress.Xpo.DataViewProperty("DueDate", typeof(System.DateTime)),
            new DevExpress.Xpo.DataViewProperty("Amount", typeof(decimal)),
            new DevExpress.Xpo.DataViewProperty("SalesTaxAmount", typeof(decimal)),
            new DevExpress.Xpo.DataViewProperty("SalesDiscount", typeof(decimal)),
            new DevExpress.Xpo.DataViewProperty("Reference", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("AmountPaid", typeof(decimal)),
            new DevExpress.Xpo.DataViewProperty("Balance", typeof(decimal)),
            new DevExpress.Xpo.DataViewProperty("AmountPending", typeof(decimal)),
            new DevExpress.Xpo.DataViewProperty("DateLastPaid", typeof(System.DateTime)),
            new DevExpress.Xpo.DataViewProperty("IsCancelled", typeof(bool)),
            new DevExpress.Xpo.DataViewProperty("AccountId", typeof(int)),
            new DevExpress.Xpo.DataViewProperty("CustomerName", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("CustomerReference", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("AccountsReceivableId", typeof(int))});
            ((System.ComponentModel.ISupportInitialize)(this)).EndInit();

        }

        #endregion
    }
}
