
namespace Enterprise.Controls.Payroll
{
    partial class xMctlIncome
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
            this.mcGridControl1 = new Enterprise.Controls.DerivedClasses.McGridControl();
            this.mcGridView1 = new Enterprise.Controls.DerivedClasses.McGridView();
            this.layoutControlItem1 = new DevExpress.XtraLayout.LayoutControlItem();
            this.xpDataViewIncomeJournal = new DevExpress.Xpo.XPDataView(this.components);
            this.colOfficeCode = new Enterprise.Controls.DerivedClasses.McGridColumn();
            this.colOfficeName = new Enterprise.Controls.DerivedClasses.McGridColumn();
            this.colPeriod = new Enterprise.Controls.DerivedClasses.McGridColumn();
            this.colPayroll_Id = new Enterprise.Controls.DerivedClasses.McGridColumn();
            this.colStartDate = new Enterprise.Controls.DerivedClasses.McGridColumn();
            this.colEndDate = new Enterprise.Controls.DerivedClasses.McGridColumn();
            this.colProcess_Flag = new Enterprise.Controls.DerivedClasses.McGridColumn();
            this.colShortName = new Enterprise.Controls.DerivedClasses.McGridColumn();
            this.colIsPayrollSpecial = new Enterprise.Controls.DerivedClasses.McGridColumn();
            this.colIs1stHalf = new Enterprise.Controls.DerivedClasses.McGridColumn();
            this.colIs2ndHalf = new Enterprise.Controls.DerivedClasses.McGridColumn();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControl)).BeginInit();
            this.layoutControl.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.Root)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.mcGridControl1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.mcGridView1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.xpDataViewIncomeJournal)).BeginInit();
            this.SuspendLayout();
            // 
            // layoutControl
            // 
            this.layoutControl.Controls.Add(this.mcGridControl1);
            this.layoutControl.OptionsCustomizationForm.ShowPropertyGrid = true;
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
            this.layoutControl.Size = new System.Drawing.Size(912, 375);
            // 
            // Root
            // 
            this.Root.Items.AddRange(new DevExpress.XtraLayout.BaseLayoutItem[] {
            this.layoutControlItem1});
            this.Root.Size = new System.Drawing.Size(912, 375);
            // 
            // mcGridControl1
            // 
            this.mcGridControl1.DataSource = this.xpDataViewIncomeJournal;
            this.mcGridControl1.GridViewWidth = 0;
            this.mcGridControl1.Location = new System.Drawing.Point(12, 12);
            this.mcGridControl1.MainView = this.mcGridView1;
            this.mcGridControl1.Name = "mcGridControl1";
            this.mcGridControl1.Size = new System.Drawing.Size(888, 351);
            this.mcGridControl1.TabIndex = 4;
            this.mcGridControl1.ViewCollection.AddRange(new DevExpress.XtraGrid.Views.Base.BaseView[] {
            this.mcGridView1});
            // 
            // mcGridView1
            // 
            this.mcGridView1.Appearance.HeaderPanel.Options.UseTextOptions = true;
            this.mcGridView1.Appearance.HeaderPanel.TextOptions.Trimming = DevExpress.Utils.Trimming.Word;
            this.mcGridView1.Appearance.HeaderPanel.TextOptions.WordWrap = DevExpress.Utils.WordWrap.Wrap;
            this.mcGridView1.Columns.AddRange(new DevExpress.XtraGrid.Columns.GridColumn[] {
            this.colOfficeCode,
            this.colOfficeName,
            this.colPeriod,
            this.colPayroll_Id,
            this.colStartDate,
            this.colEndDate,
            this.colProcess_Flag,
            this.colShortName,
            this.colIsPayrollSpecial,
            this.colIs1stHalf,
            this.colIs2ndHalf});
            this.mcGridView1.GridControl = this.mcGridControl1;
            this.mcGridView1.GridViewVisibleWidth = 0;
            this.mcGridView1.IsLandscape = false;
            this.mcGridView1.IsLayoutChanged = false;
            this.mcGridView1.Name = "mcGridView1";
            this.mcGridView1.OptionsView.ColumnAutoWidth = false;
            this.mcGridView1.OptionsView.ColumnHeaderAutoHeight = DevExpress.Utils.DefaultBoolean.True;
            this.mcGridView1.SourceViewName = null;
            this.mcGridView1.ReportName = null;
            this.mcGridView1.ViewSubTitle = null;
            this.mcGridView1.ViewTitle = null;
            this.mcGridView1.FocusedRowChanged += new DevExpress.XtraGrid.Views.Base.FocusedRowChangedEventHandler(this.mcGridView1_FocusedRowChanged);
            // 
            // layoutControlItem1
            // 
            this.layoutControlItem1.Control = this.mcGridControl1;
            this.layoutControlItem1.Location = new System.Drawing.Point(0, 0);
            this.layoutControlItem1.Name = "layoutControlItem1";
            this.layoutControlItem1.Size = new System.Drawing.Size(892, 355);
            this.layoutControlItem1.TextSize = new System.Drawing.Size(0, 0);
            this.layoutControlItem1.TextVisible = false;
            // 
            // xpDataViewPayrollSession
            // 
            this.xpDataViewIncomeJournal.Properties.AddRange(new DevExpress.Xpo.DataViewProperty[] {
            new DevExpress.Xpo.DataViewProperty("OfficeCode", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("OfficeName", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("Period", typeof(System.DateTime)),
            new DevExpress.Xpo.DataViewProperty("Payroll_Id", typeof(int)),
            new DevExpress.Xpo.DataViewProperty("StartDate", typeof(System.DateTime)),
            new DevExpress.Xpo.DataViewProperty("EndDate", typeof(System.DateTime)),
            new DevExpress.Xpo.DataViewProperty("Process_Flag", typeof(bool)),
            new DevExpress.Xpo.DataViewProperty("ShortName", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("IsPayrollSpecial", typeof(bool)),
            new DevExpress.Xpo.DataViewProperty("Is1stHalf", typeof(bool)),
            new DevExpress.Xpo.DataViewProperty("Is2ndHalf", typeof(bool))});
            // 
            // colOfficeCode
            // 
            this.colOfficeCode.AccessRoleIds = null;
            this.colOfficeCode.ColumnWidthRate = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.colOfficeCode.FieldName = "OfficeCode";
            this.colOfficeCode.Name = "colOfficeCode";
            this.colOfficeCode.Visible = true;
            this.colOfficeCode.VisibleIndex = 0;
            // 
            // colOfficeName
            // 
            this.colOfficeName.AccessRoleIds = null;
            this.colOfficeName.ColumnWidthRate = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.colOfficeName.FieldName = "OfficeName";
            this.colOfficeName.Name = "colOfficeName";
            this.colOfficeName.Visible = true;
            this.colOfficeName.VisibleIndex = 1;
            // 
            // colPeriod
            // 
            this.colPeriod.AccessRoleIds = null;
            this.colPeriod.ColumnWidthRate = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.colPeriod.FieldName = "Period";
            this.colPeriod.Name = "colPeriod";
            this.colPeriod.Visible = true;
            this.colPeriod.VisibleIndex = 2;
            // 
            // colPayroll_Id
            // 
            this.colPayroll_Id.AccessRoleIds = null;
            this.colPayroll_Id.ColumnWidthRate = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.colPayroll_Id.FieldName = "Payroll_Id";
            this.colPayroll_Id.Name = "colPayroll_Id";
            this.colPayroll_Id.Visible = true;
            this.colPayroll_Id.VisibleIndex = 3;
            // 
            // colStartDate
            // 
            this.colStartDate.AccessRoleIds = null;
            this.colStartDate.ColumnWidthRate = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.colStartDate.FieldName = "StartDate";
            this.colStartDate.Name = "colStartDate";
            this.colStartDate.Visible = true;
            this.colStartDate.VisibleIndex = 4;
            // 
            // colEndDate
            // 
            this.colEndDate.AccessRoleIds = null;
            this.colEndDate.ColumnWidthRate = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.colEndDate.FieldName = "EndDate";
            this.colEndDate.Name = "colEndDate";
            this.colEndDate.Visible = true;
            this.colEndDate.VisibleIndex = 5;
            // 
            // colProcess_Flag
            // 
            this.colProcess_Flag.AccessRoleIds = null;
            this.colProcess_Flag.ColumnWidthRate = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.colProcess_Flag.FieldName = "Process_Flag";
            this.colProcess_Flag.Name = "colProcess_Flag";
            this.colProcess_Flag.Visible = true;
            this.colProcess_Flag.VisibleIndex = 6;
            // 
            // colShortName
            // 
            this.colShortName.AccessRoleIds = null;
            this.colShortName.ColumnWidthRate = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.colShortName.FieldName = "ShortName";
            this.colShortName.Name = "colShortName";
            this.colShortName.Visible = true;
            this.colShortName.VisibleIndex = 7;
            // 
            // colIsPayrollSpecial
            // 
            this.colIsPayrollSpecial.AccessRoleIds = null;
            this.colIsPayrollSpecial.ColumnWidthRate = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.colIsPayrollSpecial.FieldName = "IsPayrollSpecial";
            this.colIsPayrollSpecial.Name = "colIsPayrollSpecial";
            this.colIsPayrollSpecial.Visible = true;
            this.colIsPayrollSpecial.VisibleIndex = 8;
            // 
            // colIs1stHalf
            // 
            this.colIs1stHalf.AccessRoleIds = null;
            this.colIs1stHalf.ColumnWidthRate = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.colIs1stHalf.FieldName = "Is1stHalf";
            this.colIs1stHalf.Name = "colIs1stHalf";
            this.colIs1stHalf.Visible = true;
            this.colIs1stHalf.VisibleIndex = 9;
            // 
            // colIs2ndHalf
            // 
            this.colIs2ndHalf.AccessRoleIds = null;
            this.colIs2ndHalf.ColumnWidthRate = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.colIs2ndHalf.FieldName = "Is2ndHalf";
            this.colIs2ndHalf.Name = "colIs2ndHalf";
            this.colIs2ndHalf.Visible = true;
            this.colIs2ndHalf.VisibleIndex = 10;
            // 
            // xMctlPayrollSession
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Name = "xMctlPayrollSession";
            this.Size = new System.Drawing.Size(912, 375);
            this.Load += new System.EventHandler(this.xMctlIncomeJournal_Load);
            ((System.ComponentModel.ISupportInitialize)(this.layoutControl)).EndInit();
            this.layoutControl.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.Root)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.mcGridControl1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.mcGridView1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.xpDataViewIncomeJournal)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private DerivedClasses.McGridControl mcGridControl1;
        private DerivedClasses.McGridView mcGridView1;
        private DevExpress.XtraLayout.LayoutControlItem layoutControlItem1;
        private DevExpress.Xpo.XPDataView xpDataViewIncomeJournal;
        private DerivedClasses.McGridColumn colOfficeCode;
        private DerivedClasses.McGridColumn colOfficeName;
        private DerivedClasses.McGridColumn colPeriod;
        private DerivedClasses.McGridColumn colPayroll_Id;
        private DerivedClasses.McGridColumn colStartDate;
        private DerivedClasses.McGridColumn colEndDate;
        private DerivedClasses.McGridColumn colProcess_Flag;
        private DerivedClasses.McGridColumn colShortName;
        private DerivedClasses.McGridColumn colIsPayrollSpecial;
        private DerivedClasses.McGridColumn colIs1stHalf;
        private DerivedClasses.McGridColumn colIs2ndHalf;
    }
}
