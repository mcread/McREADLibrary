namespace Enterprise.Controls.InheritedControls
{
    partial class LookUpEditBranch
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
            DevExpress.Xpo.DataViewProperty dataViewProperty3 = new DevExpress.Xpo.DataViewProperty();
            DevExpress.Xpo.DataViewProperty dataViewProperty4 = new DevExpress.Xpo.DataViewProperty();
            this.fProperties = new DevExpress.XtraEditors.Repository.RepositoryItemLookUpEdit();
            this.xpDataViewBranch = new DevExpress.Xpo.XPDataView(this.components);
            ((System.ComponentModel.ISupportInitialize)(this.fProperties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.xpDataViewBranch)).BeginInit();
            this.SuspendLayout();
            // 
            // fProperties
            // 
            this.fProperties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.fProperties.DataSource = this.xpDataViewBranch;
            this.fProperties.DisplayMember = "BranchCode";
            this.fProperties.Name = "fProperties";
            this.fProperties.NullText = "";
            this.fProperties.ValueMember = "BranchId";
            // 
            // xpDataViewBranch
            // 
            dataViewProperty3.Name = "BranchCode";
            dataViewProperty3.ValueType = typeof(string);
            dataViewProperty4.Name = "BranchId";
            dataViewProperty4.ValueType = typeof(int);
            this.xpDataViewBranch.Properties.AddRange(new DevExpress.Xpo.DataViewProperty[] {
            dataViewProperty3,
            dataViewProperty4});
            ((System.ComponentModel.ISupportInitialize)(this.fProperties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.xpDataViewBranch)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private DevExpress.XtraEditors.Repository.RepositoryItemLookUpEdit fProperties;
        private DevExpress.Xpo.XPDataView xpDataViewBranch;
    }
}
