
namespace Enterprise.Controls.Payroll
{
    partial class xctlPayrollJournal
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

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.mcGridControl1 = new Enterprise.Controls.DerivedClasses.McGridControl();
            this.mcGridViewPayrollJournal = new Enterprise.Controls.DerivedClasses.McGridView();
            this.xpDataViewPayrollJournal = new Enterprise.Controls.InheritedControls.XPDataView();
            this.layoutControlItem1 = new DevExpress.XtraLayout.LayoutControlItem();
            this.colPayroll_Id = new Enterprise.Controls.DerivedClasses.McGridColumn();
            this.colEmployee_Id = new Enterprise.Controls.DerivedClasses.McGridColumn();
            this.colEmployeeName = new Enterprise.Controls.DerivedClasses.McGridColumn();
            this.colStartDate = new Enterprise.Controls.DerivedClasses.McGridColumn();
            this.colEndDate = new Enterprise.Controls.DerivedClasses.McGridColumn();
            this.colGrossSalary = new Enterprise.Controls.DerivedClasses.McGridColumn();
            this.colPERA = new Enterprise.Controls.DerivedClasses.McGridColumn();
            this.colOtherIncome = new Enterprise.Controls.DerivedClasses.McGridColumn();
            this.colGrossIncome = new Enterprise.Controls.DerivedClasses.McGridColumn();
            this.colManhourDeduction = new Enterprise.Controls.DerivedClasses.McGridColumn();
            this.colPersonalDeduction = new Enterprise.Controls.DerivedClasses.McGridColumn();
            this.colGrossDeduction = new Enterprise.Controls.DerivedClasses.McGridColumn();
            this.colNetPay = new Enterprise.Controls.DerivedClasses.McGridColumn();
            this.colNetPay1stHalf = new Enterprise.Controls.DerivedClasses.McGridColumn();
            this.colNetPay2ndHalf = new Enterprise.Controls.DerivedClasses.McGridColumn();
            this.colIncomeTaxWithHeld = new Enterprise.Controls.DerivedClasses.McGridColumn();
            this.colGSISSS_EmployerShare = new Enterprise.Controls.DerivedClasses.McGridColumn();
            this.colGSISSS_EmployeeShare = new Enterprise.Controls.DerivedClasses.McGridColumn();
            this.colECC = new Enterprise.Controls.DerivedClasses.McGridColumn();
            this.colPHIC_EmployerShare = new Enterprise.Controls.DerivedClasses.McGridColumn();
            this.colPHIC_EmployeeShare = new Enterprise.Controls.DerivedClasses.McGridColumn();
            this.colHDMF_EmployerShare = new Enterprise.Controls.DerivedClasses.McGridColumn();
            this.colHDMF_EmployeeShare = new Enterprise.Controls.DerivedClasses.McGridColumn();
            ((System.ComponentModel.ISupportInitialize)(this.Root)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControl)).BeginInit();
            this.layoutControl.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.mcGridControl1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.mcGridViewPayrollJournal)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.xpDataViewPayrollJournal)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem1)).BeginInit();
            this.SuspendLayout();
            // 
            // Root
            // 
            this.Root.Items.AddRange(new DevExpress.XtraLayout.BaseLayoutItem[] {
            this.layoutControlItem1});
            this.Root.Size = new System.Drawing.Size(819, 450);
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
            this.layoutControl.Size = new System.Drawing.Size(819, 450);
            // 
            // mcGridControl1
            // 
            this.mcGridControl1.DatabaseObjectName = null;
            this.mcGridControl1.DatabaseObjectType = null;
            this.mcGridControl1.DataSource = this.xpDataViewPayrollJournal;
            this.mcGridControl1.GridViewWidth = 0;
            this.mcGridControl1.Location = new System.Drawing.Point(12, 12);
            this.mcGridControl1.MainView = this.mcGridViewPayrollJournal;
            this.mcGridControl1.Name = "mcGridControl1";
            this.mcGridControl1.ParentFormName = null;
            this.mcGridControl1.session = null;
            this.mcGridControl1.Size = new System.Drawing.Size(795, 426);
            this.mcGridControl1.TabIndex = 0;
            this.mcGridControl1.ViewCollection.AddRange(new DevExpress.XtraGrid.Views.Base.BaseView[] {
            this.mcGridViewPayrollJournal});
            // 
            // mcGridView1
            // 
            this.mcGridViewPayrollJournal.Appearance.HeaderPanel.Options.UseTextOptions = true;
            this.mcGridViewPayrollJournal.Appearance.HeaderPanel.TextOptions.Trimming = DevExpress.Utils.Trimming.Word;
            this.mcGridViewPayrollJournal.Appearance.HeaderPanel.TextOptions.WordWrap = DevExpress.Utils.WordWrap.Wrap;
            this.mcGridViewPayrollJournal.Columns.AddRange(new DevExpress.XtraGrid.Columns.GridColumn[] {
            this.colPayroll_Id,
            this.colEmployee_Id,
            this.colEmployeeName,
            this.colStartDate,
            this.colEndDate,
            this.colGrossSalary,
            this.colPERA,
            this.colOtherIncome,
            this.colGrossIncome,
            this.colManhourDeduction,
            this.colPersonalDeduction,
            this.colGrossDeduction,
            this.colNetPay,
            this.colNetPay1stHalf,
            this.colNetPay2ndHalf,
            this.colIncomeTaxWithHeld,
            this.colGSISSS_EmployerShare,
            this.colGSISSS_EmployeeShare,
            this.colECC,
            this.colPHIC_EmployerShare,
            this.colPHIC_EmployeeShare,
            this.colHDMF_EmployerShare,
            this.colHDMF_EmployeeShare});
            this.mcGridViewPayrollJournal.GridControl = this.mcGridControl1;
            this.mcGridViewPayrollJournal.GridViewVisibleWidth = 0;
            this.mcGridViewPayrollJournal.IsLandscape = false;
            this.mcGridViewPayrollJournal.IsLayoutChanged = false;
            this.mcGridViewPayrollJournal.Name = "mcGridView1";
            this.mcGridViewPayrollJournal.OptionsView.ColumnAutoWidth = false;
            this.mcGridViewPayrollJournal.OptionsView.ColumnHeaderAutoHeight = DevExpress.Utils.DefaultBoolean.True;
            this.mcGridViewPayrollJournal.ParentFormName = null;
            this.mcGridViewPayrollJournal.ReportName = null;
            this.mcGridViewPayrollJournal.session = null;
            this.mcGridViewPayrollJournal.SourceViewName = null;
            this.mcGridViewPayrollJournal.ViewSubTitle = null;
            this.mcGridViewPayrollJournal.ViewTitle = null;
            this.mcGridViewPayrollJournal.XMLGridLayoutPath = null;
            // 
            // xpDataViewPayrollJournal
            // 
            this.xpDataViewPayrollJournal.Properties.AddRange(new DevExpress.Xpo.DataViewProperty[] {
            new DevExpress.Xpo.DataViewProperty("Payroll_Id", typeof(int)),
            new DevExpress.Xpo.DataViewProperty("Employee_Id", typeof(int)),
            new DevExpress.Xpo.DataViewProperty("EmployeeName", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("StartDate", typeof(System.DateTime)),
            new DevExpress.Xpo.DataViewProperty("EndDate", typeof(System.DateTime)),
            new DevExpress.Xpo.DataViewProperty("GrossSalary", typeof(decimal)),
            new DevExpress.Xpo.DataViewProperty("PERA", typeof(decimal)),
            new DevExpress.Xpo.DataViewProperty("OtherIncome", typeof(decimal)),
            new DevExpress.Xpo.DataViewProperty("GrossIncome", typeof(decimal)),
            new DevExpress.Xpo.DataViewProperty("ManhourDeduction", typeof(decimal)),
            new DevExpress.Xpo.DataViewProperty("PersonalDeduction", typeof(decimal)),
            new DevExpress.Xpo.DataViewProperty("GrossDeduction", typeof(decimal)),
            new DevExpress.Xpo.DataViewProperty("NetPay", typeof(decimal)),
            new DevExpress.Xpo.DataViewProperty("NetPay1stHalf", typeof(decimal)),
            new DevExpress.Xpo.DataViewProperty("NetPay2ndHalf", typeof(decimal)),
            new DevExpress.Xpo.DataViewProperty("IncomeTaxWithHeld", typeof(decimal)),
            new DevExpress.Xpo.DataViewProperty("GSISSS_EmployerShare", typeof(decimal)),
            new DevExpress.Xpo.DataViewProperty("GSISSS_EmployeeShare", typeof(decimal)),
            new DevExpress.Xpo.DataViewProperty("ECC", typeof(decimal)),
            new DevExpress.Xpo.DataViewProperty("PHIC_EmployerShare", typeof(decimal)),
            new DevExpress.Xpo.DataViewProperty("PHIC_EmployeeShare", typeof(decimal)),
            new DevExpress.Xpo.DataViewProperty("HDMF_EmployerShare", typeof(decimal)),
            new DevExpress.Xpo.DataViewProperty("HDMF_EmployeeShare", typeof(decimal))});
            this.xpDataViewPayrollJournal.session = null;
            this.xpDataViewPayrollJournal.ViewName = "PayrollJournalView";
            this.xpDataViewPayrollJournal.WhereClause = null;
            // 
            // layoutControlItem1
            // 
            this.layoutControlItem1.Control = this.mcGridControl1;
            this.layoutControlItem1.Location = new System.Drawing.Point(0, 0);
            this.layoutControlItem1.Name = "layoutControlItem1";
            this.layoutControlItem1.Size = new System.Drawing.Size(799, 430);
            this.layoutControlItem1.TextSize = new System.Drawing.Size(0, 0);
            this.layoutControlItem1.TextVisible = false;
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
            this.colPayroll_Id.IsVariableDisplayFormat = false;
            this.colPayroll_Id.MinWidth = 25;
            this.colPayroll_Id.Name = "colPayroll_Id";
            this.colPayroll_Id.Visible = true;
            this.colPayroll_Id.VisibleIndex = 0;
            this.colPayroll_Id.Width = 94;
            // 
            // colEmployee_Id
            // 
            this.colEmployee_Id.AccessRoleIds = null;
            this.colEmployee_Id.ColumnWidthRate = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.colEmployee_Id.FieldName = "Employee_Id";
            this.colEmployee_Id.IsVariableDisplayFormat = false;
            this.colEmployee_Id.MinWidth = 25;
            this.colEmployee_Id.Name = "colEmployee_Id";
            this.colEmployee_Id.Visible = true;
            this.colEmployee_Id.VisibleIndex = 1;
            this.colEmployee_Id.Width = 94;
            // 
            // colEmployeeName
            // 
            this.colEmployeeName.AccessRoleIds = null;
            this.colEmployeeName.ColumnWidthRate = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.colEmployeeName.FieldName = "EmployeeName";
            this.colEmployeeName.IsVariableDisplayFormat = false;
            this.colEmployeeName.MinWidth = 25;
            this.colEmployeeName.Name = "colEmployeeName";
            this.colEmployeeName.Visible = true;
            this.colEmployeeName.VisibleIndex = 2;
            this.colEmployeeName.Width = 94;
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
            this.colStartDate.IsVariableDisplayFormat = false;
            this.colStartDate.MinWidth = 25;
            this.colStartDate.Name = "colStartDate";
            this.colStartDate.Visible = true;
            this.colStartDate.VisibleIndex = 3;
            this.colStartDate.Width = 94;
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
            this.colEndDate.IsVariableDisplayFormat = false;
            this.colEndDate.MinWidth = 25;
            this.colEndDate.Name = "colEndDate";
            this.colEndDate.Visible = true;
            this.colEndDate.VisibleIndex = 4;
            this.colEndDate.Width = 94;
            // 
            // colGrossSalary
            // 
            this.colGrossSalary.AccessRoleIds = null;
            this.colGrossSalary.ColumnWidthRate = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.colGrossSalary.FieldName = "GrossSalary";
            this.colGrossSalary.IsVariableDisplayFormat = false;
            this.colGrossSalary.MinWidth = 25;
            this.colGrossSalary.Name = "colGrossSalary";
            this.colGrossSalary.Visible = true;
            this.colGrossSalary.VisibleIndex = 5;
            this.colGrossSalary.Width = 94;
            // 
            // colPERA
            // 
            this.colPERA.AccessRoleIds = null;
            this.colPERA.ColumnWidthRate = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.colPERA.FieldName = "PERA";
            this.colPERA.IsVariableDisplayFormat = false;
            this.colPERA.MinWidth = 25;
            this.colPERA.Name = "colPERA";
            this.colPERA.Visible = true;
            this.colPERA.VisibleIndex = 6;
            this.colPERA.Width = 94;
            // 
            // colOtherIncome
            // 
            this.colOtherIncome.AccessRoleIds = null;
            this.colOtherIncome.ColumnWidthRate = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.colOtherIncome.FieldName = "OtherIncome";
            this.colOtherIncome.IsVariableDisplayFormat = false;
            this.colOtherIncome.MinWidth = 25;
            this.colOtherIncome.Name = "colOtherIncome";
            this.colOtherIncome.Visible = true;
            this.colOtherIncome.VisibleIndex = 7;
            this.colOtherIncome.Width = 94;
            // 
            // colGrossIncome
            // 
            this.colGrossIncome.AccessRoleIds = null;
            this.colGrossIncome.ColumnWidthRate = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.colGrossIncome.FieldName = "GrossIncome";
            this.colGrossIncome.IsVariableDisplayFormat = false;
            this.colGrossIncome.MinWidth = 25;
            this.colGrossIncome.Name = "colGrossIncome";
            this.colGrossIncome.Visible = true;
            this.colGrossIncome.VisibleIndex = 8;
            this.colGrossIncome.Width = 94;
            // 
            // colManhourDeduction
            // 
            this.colManhourDeduction.AccessRoleIds = null;
            this.colManhourDeduction.ColumnWidthRate = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.colManhourDeduction.FieldName = "ManhourDeduction";
            this.colManhourDeduction.IsVariableDisplayFormat = false;
            this.colManhourDeduction.MinWidth = 25;
            this.colManhourDeduction.Name = "colManhourDeduction";
            this.colManhourDeduction.Visible = true;
            this.colManhourDeduction.VisibleIndex = 9;
            this.colManhourDeduction.Width = 94;
            // 
            // colPersonalDeduction
            // 
            this.colPersonalDeduction.AccessRoleIds = null;
            this.colPersonalDeduction.ColumnWidthRate = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.colPersonalDeduction.FieldName = "PersonalDeduction";
            this.colPersonalDeduction.IsVariableDisplayFormat = false;
            this.colPersonalDeduction.MinWidth = 25;
            this.colPersonalDeduction.Name = "colPersonalDeduction";
            this.colPersonalDeduction.Visible = true;
            this.colPersonalDeduction.VisibleIndex = 10;
            this.colPersonalDeduction.Width = 94;
            // 
            // colGrossDeduction
            // 
            this.colGrossDeduction.AccessRoleIds = null;
            this.colGrossDeduction.ColumnWidthRate = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.colGrossDeduction.FieldName = "GrossDeduction";
            this.colGrossDeduction.IsVariableDisplayFormat = false;
            this.colGrossDeduction.MinWidth = 25;
            this.colGrossDeduction.Name = "colGrossDeduction";
            this.colGrossDeduction.Visible = true;
            this.colGrossDeduction.VisibleIndex = 11;
            this.colGrossDeduction.Width = 94;
            // 
            // colNetPay
            // 
            this.colNetPay.AccessRoleIds = null;
            this.colNetPay.ColumnWidthRate = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.colNetPay.FieldName = "NetPay";
            this.colNetPay.IsVariableDisplayFormat = false;
            this.colNetPay.MinWidth = 25;
            this.colNetPay.Name = "colNetPay";
            this.colNetPay.Visible = true;
            this.colNetPay.VisibleIndex = 12;
            this.colNetPay.Width = 94;
            // 
            // colNetPay1stHalf
            // 
            this.colNetPay1stHalf.AccessRoleIds = null;
            this.colNetPay1stHalf.ColumnWidthRate = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.colNetPay1stHalf.FieldName = "NetPay1stHalf";
            this.colNetPay1stHalf.IsVariableDisplayFormat = false;
            this.colNetPay1stHalf.MinWidth = 25;
            this.colNetPay1stHalf.Name = "colNetPay1stHalf";
            this.colNetPay1stHalf.Visible = true;
            this.colNetPay1stHalf.VisibleIndex = 13;
            this.colNetPay1stHalf.Width = 94;
            // 
            // colNetPay2ndHalf
            // 
            this.colNetPay2ndHalf.AccessRoleIds = null;
            this.colNetPay2ndHalf.ColumnWidthRate = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.colNetPay2ndHalf.FieldName = "NetPay2ndHalf";
            this.colNetPay2ndHalf.IsVariableDisplayFormat = false;
            this.colNetPay2ndHalf.MinWidth = 25;
            this.colNetPay2ndHalf.Name = "colNetPay2ndHalf";
            this.colNetPay2ndHalf.Visible = true;
            this.colNetPay2ndHalf.VisibleIndex = 14;
            this.colNetPay2ndHalf.Width = 94;
            // 
            // colIncomeTaxWithHeld
            // 
            this.colIncomeTaxWithHeld.AccessRoleIds = null;
            this.colIncomeTaxWithHeld.ColumnWidthRate = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.colIncomeTaxWithHeld.FieldName = "IncomeTaxWithHeld";
            this.colIncomeTaxWithHeld.IsVariableDisplayFormat = false;
            this.colIncomeTaxWithHeld.MinWidth = 25;
            this.colIncomeTaxWithHeld.Name = "colIncomeTaxWithHeld";
            this.colIncomeTaxWithHeld.Visible = true;
            this.colIncomeTaxWithHeld.VisibleIndex = 15;
            this.colIncomeTaxWithHeld.Width = 94;
            // 
            // colGSISSS_EmployerShare
            // 
            this.colGSISSS_EmployerShare.AccessRoleIds = null;
            this.colGSISSS_EmployerShare.ColumnWidthRate = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.colGSISSS_EmployerShare.FieldName = "GSISSS_EmployerShare";
            this.colGSISSS_EmployerShare.IsVariableDisplayFormat = false;
            this.colGSISSS_EmployerShare.MinWidth = 25;
            this.colGSISSS_EmployerShare.Name = "colGSISSS_EmployerShare";
            this.colGSISSS_EmployerShare.Visible = true;
            this.colGSISSS_EmployerShare.VisibleIndex = 16;
            this.colGSISSS_EmployerShare.Width = 94;
            // 
            // colGSISSS_EmployeeShare
            // 
            this.colGSISSS_EmployeeShare.AccessRoleIds = null;
            this.colGSISSS_EmployeeShare.ColumnWidthRate = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.colGSISSS_EmployeeShare.FieldName = "GSISSS_EmployeeShare";
            this.colGSISSS_EmployeeShare.IsVariableDisplayFormat = false;
            this.colGSISSS_EmployeeShare.MinWidth = 25;
            this.colGSISSS_EmployeeShare.Name = "colGSISSS_EmployeeShare";
            this.colGSISSS_EmployeeShare.Visible = true;
            this.colGSISSS_EmployeeShare.VisibleIndex = 17;
            this.colGSISSS_EmployeeShare.Width = 94;
            // 
            // colECC
            // 
            this.colECC.AccessRoleIds = null;
            this.colECC.ColumnWidthRate = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.colECC.FieldName = "ECC";
            this.colECC.IsVariableDisplayFormat = false;
            this.colECC.MinWidth = 25;
            this.colECC.Name = "colECC";
            this.colECC.Visible = true;
            this.colECC.VisibleIndex = 18;
            this.colECC.Width = 94;
            // 
            // colPHIC_EmployerShare
            // 
            this.colPHIC_EmployerShare.AccessRoleIds = null;
            this.colPHIC_EmployerShare.ColumnWidthRate = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.colPHIC_EmployerShare.FieldName = "PHIC_EmployerShare";
            this.colPHIC_EmployerShare.IsVariableDisplayFormat = false;
            this.colPHIC_EmployerShare.MinWidth = 25;
            this.colPHIC_EmployerShare.Name = "colPHIC_EmployerShare";
            this.colPHIC_EmployerShare.Visible = true;
            this.colPHIC_EmployerShare.VisibleIndex = 19;
            this.colPHIC_EmployerShare.Width = 94;
            // 
            // colPHIC_EmployeeShare
            // 
            this.colPHIC_EmployeeShare.AccessRoleIds = null;
            this.colPHIC_EmployeeShare.ColumnWidthRate = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.colPHIC_EmployeeShare.FieldName = "PHIC_EmployeeShare";
            this.colPHIC_EmployeeShare.IsVariableDisplayFormat = false;
            this.colPHIC_EmployeeShare.MinWidth = 25;
            this.colPHIC_EmployeeShare.Name = "colPHIC_EmployeeShare";
            this.colPHIC_EmployeeShare.Visible = true;
            this.colPHIC_EmployeeShare.VisibleIndex = 20;
            this.colPHIC_EmployeeShare.Width = 94;
            // 
            // colHDMF_EmployerShare
            // 
            this.colHDMF_EmployerShare.AccessRoleIds = null;
            this.colHDMF_EmployerShare.ColumnWidthRate = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.colHDMF_EmployerShare.FieldName = "HDMF_EmployerShare";
            this.colHDMF_EmployerShare.IsVariableDisplayFormat = false;
            this.colHDMF_EmployerShare.MinWidth = 25;
            this.colHDMF_EmployerShare.Name = "colHDMF_EmployerShare";
            this.colHDMF_EmployerShare.Visible = true;
            this.colHDMF_EmployerShare.VisibleIndex = 21;
            this.colHDMF_EmployerShare.Width = 94;
            // 
            // colHDMF_EmployeeShare
            // 
            this.colHDMF_EmployeeShare.AccessRoleIds = null;
            this.colHDMF_EmployeeShare.ColumnWidthRate = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.colHDMF_EmployeeShare.FieldName = "HDMF_EmployeeShare";
            this.colHDMF_EmployeeShare.IsVariableDisplayFormat = false;
            this.colHDMF_EmployeeShare.MinWidth = 25;
            this.colHDMF_EmployeeShare.Name = "colHDMF_EmployeeShare";
            this.colHDMF_EmployeeShare.Visible = true;
            this.colHDMF_EmployeeShare.VisibleIndex = 22;
            this.colHDMF_EmployeeShare.Width = 94;
            // 
            // xctlPayrollJournal
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Name = "xctlPayrollJournal";
            this.Size = new System.Drawing.Size(819, 450);
            this.Load += new System.EventHandler(this.xctlPayrollJournal_Load);
            ((System.ComponentModel.ISupportInitialize)(this.Root)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControl)).EndInit();
            this.layoutControl.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.mcGridControl1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.mcGridViewPayrollJournal)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.xpDataViewPayrollJournal)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem1)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private DerivedClasses.McGridControl mcGridControl1;
        private DerivedClasses.McGridView mcGridViewPayrollJournal;
        private InheritedControls.XPDataView xpDataViewPayrollJournal;
        private DevExpress.XtraLayout.LayoutControlItem layoutControlItem1;
        private DerivedClasses.McGridColumn colPayroll_Id;
        private DerivedClasses.McGridColumn colEmployee_Id;
        private DerivedClasses.McGridColumn colEmployeeName;
        private DerivedClasses.McGridColumn colStartDate;
        private DerivedClasses.McGridColumn colEndDate;
        private DerivedClasses.McGridColumn colGrossSalary;
        private DerivedClasses.McGridColumn colPERA;
        private DerivedClasses.McGridColumn colOtherIncome;
        private DerivedClasses.McGridColumn colGrossIncome;
        private DerivedClasses.McGridColumn colManhourDeduction;
        private DerivedClasses.McGridColumn colPersonalDeduction;
        private DerivedClasses.McGridColumn colGrossDeduction;
        private DerivedClasses.McGridColumn colNetPay;
        private DerivedClasses.McGridColumn colNetPay1stHalf;
        private DerivedClasses.McGridColumn colNetPay2ndHalf;
        private DerivedClasses.McGridColumn colIncomeTaxWithHeld;
        private DerivedClasses.McGridColumn colGSISSS_EmployerShare;
        private DerivedClasses.McGridColumn colGSISSS_EmployeeShare;
        private DerivedClasses.McGridColumn colECC;
        private DerivedClasses.McGridColumn colPHIC_EmployerShare;
        private DerivedClasses.McGridColumn colPHIC_EmployeeShare;
        private DerivedClasses.McGridColumn colHDMF_EmployerShare;
        private DerivedClasses.McGridColumn colHDMF_EmployeeShare;
    }
}