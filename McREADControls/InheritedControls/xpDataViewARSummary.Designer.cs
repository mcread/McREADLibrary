namespace Enterprise.Controls.InheritedControls
{
    partial class xpDataViewARSummary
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
            DevExpress.Xpo.DataViewProperty dataViewProperty1 = new DevExpress.Xpo.DataViewProperty();
            DevExpress.Xpo.DataViewProperty dataViewProperty2 = new DevExpress.Xpo.DataViewProperty();
            DevExpress.Xpo.DataViewProperty dataViewProperty3 = new DevExpress.Xpo.DataViewProperty();
            DevExpress.Xpo.DataViewProperty dataViewProperty4 = new DevExpress.Xpo.DataViewProperty();
            DevExpress.Xpo.DataViewProperty dataViewProperty5 = new DevExpress.Xpo.DataViewProperty();
            DevExpress.Xpo.DataViewProperty dataViewProperty6 = new DevExpress.Xpo.DataViewProperty();
            DevExpress.Xpo.DataViewProperty dataViewProperty7 = new DevExpress.Xpo.DataViewProperty();
            DevExpress.Xpo.DataViewProperty dataViewProperty8 = new DevExpress.Xpo.DataViewProperty();
            ((System.ComponentModel.ISupportInitialize)(this)).BeginInit();
            // 
            // xpDataViewARSummary
            // 
            dataViewProperty1.Name = "MonthYear";
            dataViewProperty1.ValueType = typeof(string);
            dataViewProperty2.Name = "SortBy";
            dataViewProperty2.ValueType = typeof(string);
            dataViewProperty3.Name = "Debit";
            dataViewProperty3.ValueType = typeof(decimal);
            dataViewProperty4.Name = "Credit";
            dataViewProperty4.ValueType = typeof(decimal);
            dataViewProperty5.Name = "Balance";
            dataViewProperty5.ValueType = typeof(decimal);
            dataViewProperty6.Name = "CustomerName";
            dataViewProperty6.ValueType = typeof(string);
            dataViewProperty7.Name = "CustomerId";
            dataViewProperty7.ValueType = typeof(int);
            dataViewProperty8.Name = "YearMonth";
            dataViewProperty8.ValueType = typeof(int);
            this.Properties.AddRange(new DevExpress.Xpo.DataViewProperty[] {
            dataViewProperty1,
            dataViewProperty2,
            dataViewProperty3,
            dataViewProperty4,
            dataViewProperty5,
            dataViewProperty6,
            dataViewProperty7,
            dataViewProperty8});
            this.Sorting.AddRange(new DevExpress.Xpo.SortProperty[] {
            new DevExpress.Xpo.SortProperty("[CustomerName]", DevExpress.Xpo.DB.SortingDirection.Ascending),
            new DevExpress.Xpo.SortProperty("[SortBy]", DevExpress.Xpo.DB.SortingDirection.Ascending)});
            ((System.ComponentModel.ISupportInitialize)(this)).EndInit();

        }

        #endregion
    }
}
