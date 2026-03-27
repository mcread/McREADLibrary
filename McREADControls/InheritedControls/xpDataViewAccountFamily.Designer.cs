namespace Enterprise.Controls.InheritedControls
{
    partial class xpDataViewAccountFamily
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
            ((System.ComponentModel.ISupportInitialize)(this)).BeginInit();
            // 
            // xpDataViewAccountFamily
            // 
            dataViewProperty1.Name = "AccountFamilyName";
            dataViewProperty1.ValueType = typeof(string);
            this.Properties.AddRange(new DevExpress.Xpo.DataViewProperty[] {
            dataViewProperty1});
            ((System.ComponentModel.ISupportInitialize)(this)).EndInit();

        }

        #endregion
    }
}
