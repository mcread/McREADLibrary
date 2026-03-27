namespace Enterprise.Controls
{
    partial class xctlGridNames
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(xctlGridNames));
            this.gridControl1 = new Enterprise.Controls.DerivedClasses.McGridControl();
            this.xpDataViewUsers = new Enterprise.Controls.InheritedControls.XPDataView();
            this.gridView1 = new Enterprise.Controls.DerivedClasses.McGridView();
            this.colUser_Id = new Enterprise.Controls.DerivedClasses.McGridColumn();
            this.colFullName = new Enterprise.Controls.DerivedClasses.McGridColumn();
            this.colDesignation = new Enterprise.Controls.DerivedClasses.McGridColumn();
            this.colJobStatus = new Enterprise.Controls.DerivedClasses.McGridColumn();
            this.colIsActive = new Enterprise.Controls.DerivedClasses.McGridColumn();
            this.colPhoto = new Enterprise.Controls.DerivedClasses.McGridColumn();
            this.colDateHired = new Enterprise.Controls.DerivedClasses.McGridColumn();
            this.colDateOut = new Enterprise.Controls.DerivedClasses.McGridColumn();
            this.colSectionId = new Enterprise.Controls.DerivedClasses.McGridColumn();
            this.colDivisionId = new Enterprise.Controls.DerivedClasses.McGridColumn();
            this.colDepartmentId = new Enterprise.Controls.DerivedClasses.McGridColumn();
            this.colHostBranchId = new Enterprise.Controls.DerivedClasses.McGridColumn();
            this.repositoryItemCheckEdit1 = new DevExpress.XtraEditors.Repository.RepositoryItemCheckEdit();
            this.winExplorerView1 = new DevExpress.XtraGrid.Views.WinExplorer.WinExplorerView();
            this.gridColumn1 = new Enterprise.Controls.DerivedClasses.McGridColumn();
            this.gridColumn2 = new Enterprise.Controls.DerivedClasses.McGridColumn();
            this.gridColumn3 = new Enterprise.Controls.DerivedClasses.McGridColumn();
            this.gridColumn4 = new Enterprise.Controls.DerivedClasses.McGridColumn();
            this.gridColumn5 = new Enterprise.Controls.DerivedClasses.McGridColumn();
            this.gridColumn6 = new Enterprise.Controls.DerivedClasses.McGridColumn();
            this.gridColumn7 = new Enterprise.Controls.DerivedClasses.McGridColumn();
            this.gridColumn8 = new Enterprise.Controls.DerivedClasses.McGridColumn();
            this.gridColumnPhoto = new Enterprise.Controls.DerivedClasses.McGridColumn();
            this.xpDataViewEmployees = new DevExpress.Xpo.XPDataView(this.components);
            this.xpDataViewNames = new DevExpress.Xpo.XPDataView(this.components);
            this.colOfficeCode = new Enterprise.Controls.DerivedClasses.McGridColumn();
            this.colOfficeName = new Enterprise.Controls.DerivedClasses.McGridColumn();
            ((System.ComponentModel.ISupportInitialize)(this.gridControl1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.xpDataViewUsers)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridView1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.repositoryItemCheckEdit1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.winExplorerView1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.xpDataViewEmployees)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.xpDataViewNames)).BeginInit();
            this.SuspendLayout();
            // 
            // gridControl1
            // 
            this.gridControl1.DatabaseObjectName = null;
            this.gridControl1.DatabaseObjectType = null;
            this.gridControl1.DataSource = this.xpDataViewUsers;
            this.gridControl1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.gridControl1.GridViewWidth = 0;
            this.gridControl1.Location = new System.Drawing.Point(0, 0);
            this.gridControl1.MainView = this.gridView1;
            this.gridControl1.Name = "gridControl1";
            this.gridControl1.ParentFormName = null;
            this.gridControl1.RepositoryItems.AddRange(new DevExpress.XtraEditors.Repository.RepositoryItem[] {
            this.repositoryItemCheckEdit1});
            this.gridControl1.session = null;
            this.gridControl1.Size = new System.Drawing.Size(957, 441);
            this.gridControl1.TabIndex = 0;
            this.gridControl1.ViewCollection.AddRange(new DevExpress.XtraGrid.Views.Base.BaseView[] {
            this.gridView1,
            this.winExplorerView1});
            // 
            // xpDataViewUsers
            // 
            this.xpDataViewUsers.Properties.AddRange(new DevExpress.Xpo.DataViewProperty[] {
            new DevExpress.Xpo.DataViewProperty("User_Id", typeof(int)),
            new DevExpress.Xpo.DataViewProperty("FullName", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("Designation", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("JobStatus", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("IsActive", typeof(bool)),
            new DevExpress.Xpo.DataViewProperty("Photo", typeof(object)),
            new DevExpress.Xpo.DataViewProperty("DateHired", typeof(System.DateTime)),
            new DevExpress.Xpo.DataViewProperty("DateOut", typeof(System.DateTime)),
            new DevExpress.Xpo.DataViewProperty("SectionId", typeof(int)),
            new DevExpress.Xpo.DataViewProperty("DivisionId", typeof(int)),
            new DevExpress.Xpo.DataViewProperty("DepartmentId", typeof(int)),
            new DevExpress.Xpo.DataViewProperty("HostBranchId", typeof(int)),
            new DevExpress.Xpo.DataViewProperty("OfficeCode", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("OfficeName", typeof(string))});
            this.xpDataViewUsers.session = null;
            this.xpDataViewUsers.ViewName = "DeviceUsersView";
            this.xpDataViewUsers.WhereClause = null;
            // 
            // gridView1
            // 
            this.gridView1.Appearance.ColumnFilterButton.Font = new System.Drawing.Font("Tahoma", 9.75F);
            this.gridView1.Appearance.ColumnFilterButton.Options.UseFont = true;
            this.gridView1.Appearance.ColumnFilterButtonActive.Font = new System.Drawing.Font("Tahoma", 9.75F);
            this.gridView1.Appearance.ColumnFilterButtonActive.Options.UseFont = true;
            this.gridView1.Appearance.CustomizationFormHint.Font = new System.Drawing.Font("Tahoma", 9.75F);
            this.gridView1.Appearance.CustomizationFormHint.Options.UseFont = true;
            this.gridView1.Appearance.DetailTip.Font = new System.Drawing.Font("Tahoma", 9.75F);
            this.gridView1.Appearance.DetailTip.Options.UseFont = true;
            this.gridView1.Appearance.Empty.Font = new System.Drawing.Font("Tahoma", 9.75F);
            this.gridView1.Appearance.Empty.Options.UseFont = true;
            this.gridView1.Appearance.EvenRow.Font = new System.Drawing.Font("Tahoma", 9.75F);
            this.gridView1.Appearance.EvenRow.Options.UseFont = true;
            this.gridView1.Appearance.FilterCloseButton.Font = new System.Drawing.Font("Tahoma", 9.75F);
            this.gridView1.Appearance.FilterCloseButton.Options.UseFont = true;
            this.gridView1.Appearance.FilterPanel.Font = new System.Drawing.Font("Tahoma", 9.75F);
            this.gridView1.Appearance.FilterPanel.Options.UseFont = true;
            this.gridView1.Appearance.FixedLine.Font = new System.Drawing.Font("Tahoma", 9.75F);
            this.gridView1.Appearance.FixedLine.Options.UseFont = true;
            this.gridView1.Appearance.FocusedCell.Font = new System.Drawing.Font("Tahoma", 9.75F);
            this.gridView1.Appearance.FocusedCell.Options.UseFont = true;
            this.gridView1.Appearance.FocusedRow.Font = new System.Drawing.Font("Tahoma", 9.75F, System.Drawing.FontStyle.Bold);
            this.gridView1.Appearance.FocusedRow.Options.UseFont = true;
            this.gridView1.Appearance.FooterPanel.Font = new System.Drawing.Font("Tahoma", 9.75F);
            this.gridView1.Appearance.FooterPanel.Options.UseFont = true;
            this.gridView1.Appearance.GroupButton.Font = new System.Drawing.Font("Tahoma", 9.75F);
            this.gridView1.Appearance.GroupButton.Options.UseFont = true;
            this.gridView1.Appearance.GroupFooter.Font = new System.Drawing.Font("Tahoma", 9.75F);
            this.gridView1.Appearance.GroupFooter.Options.UseFont = true;
            this.gridView1.Appearance.GroupPanel.Font = new System.Drawing.Font("Tahoma", 9.75F);
            this.gridView1.Appearance.GroupPanel.Options.UseFont = true;
            this.gridView1.Appearance.GroupRow.Font = new System.Drawing.Font("Tahoma", 9.75F);
            this.gridView1.Appearance.GroupRow.Options.UseFont = true;
            this.gridView1.Appearance.HeaderPanel.Font = new System.Drawing.Font("Tahoma", 9.75F);
            this.gridView1.Appearance.HeaderPanel.Options.UseFont = true;
            this.gridView1.Appearance.HideSelectionRow.Font = new System.Drawing.Font("Tahoma", 9.75F);
            this.gridView1.Appearance.HideSelectionRow.Options.UseFont = true;
            this.gridView1.Appearance.HorzLine.Font = new System.Drawing.Font("Tahoma", 9.75F);
            this.gridView1.Appearance.HorzLine.Options.UseFont = true;
            this.gridView1.Appearance.OddRow.Font = new System.Drawing.Font("Tahoma", 9.75F);
            this.gridView1.Appearance.OddRow.Options.UseFont = true;
            this.gridView1.Appearance.Preview.Font = new System.Drawing.Font("Tahoma", 9.75F);
            this.gridView1.Appearance.Preview.Options.UseFont = true;
            this.gridView1.Appearance.Row.Font = new System.Drawing.Font("Tahoma", 9.75F);
            this.gridView1.Appearance.Row.Options.UseFont = true;
            this.gridView1.Appearance.RowSeparator.Font = new System.Drawing.Font("Tahoma", 9.75F);
            this.gridView1.Appearance.RowSeparator.Options.UseFont = true;
            this.gridView1.Appearance.SelectedRow.BackColor2 = System.Drawing.Color.Aqua;
            this.gridView1.Appearance.SelectedRow.Font = new System.Drawing.Font("Tahoma", 9.75F);
            this.gridView1.Appearance.SelectedRow.Options.UseFont = true;
            this.gridView1.Appearance.TopNewRow.Font = new System.Drawing.Font("Tahoma", 9.75F);
            this.gridView1.Appearance.TopNewRow.Options.UseFont = true;
            this.gridView1.Appearance.VertLine.Font = new System.Drawing.Font("Tahoma", 9.75F);
            this.gridView1.Appearance.VertLine.Options.UseFont = true;
            this.gridView1.Appearance.ViewCaption.Font = new System.Drawing.Font("Tahoma", 9.75F);
            this.gridView1.Appearance.ViewCaption.Options.UseFont = true;
            this.gridView1.Columns.AddRange(new DevExpress.XtraGrid.Columns.GridColumn[] {
            this.colUser_Id,
            this.colFullName,
            this.colDesignation,
            this.colJobStatus,
            this.colIsActive,
            this.colPhoto,
            this.colDateHired,
            this.colDateOut,
            this.colSectionId,
            this.colDivisionId,
            this.colDepartmentId,
            this.colHostBranchId,
            this.colOfficeCode,
            this.colOfficeName});
            this.gridView1.FocusRectStyle = DevExpress.XtraGrid.Views.Grid.DrawFocusRectStyle.RowFocus;
            this.gridView1.GridControl = this.gridControl1;
            this.gridView1.GridViewVisibleWidth = 0;
            this.gridView1.IsLandscape = false;
            this.gridView1.IsLayoutChanged = false;
            this.gridView1.Name = "gridView1";
            this.gridView1.OptionsBehavior.Editable = false;
            this.gridView1.OptionsSelection.MultiSelect = true;
            this.gridView1.OptionsView.EnableAppearanceEvenRow = true;
            this.gridView1.OptionsView.EnableAppearanceOddRow = true;
            this.gridView1.OptionsView.ShowAutoFilterRow = true;
            this.gridView1.OptionsView.ShowFooter = true;
            this.gridView1.OptionsView.ShowGroupPanel = false;
            this.gridView1.ParentFormName = null;
            this.gridView1.ReportName = null;
            this.gridView1.session = null;
            this.gridView1.SortInfo.AddRange(new DevExpress.XtraGrid.Columns.GridColumnSortInfo[] {
            new DevExpress.XtraGrid.Columns.GridColumnSortInfo(this.colUser_Id, DevExpress.Data.ColumnSortOrder.Descending)});
            this.gridView1.SourceViewName = null;
            this.gridView1.ViewSubTitle = null;
            this.gridView1.ViewTitle = null;
            this.gridView1.XMLGridLayoutPath = null;
            this.gridView1.FocusedRowChanged += new DevExpress.XtraGrid.Views.Base.FocusedRowChangedEventHandler(this.gridView1_FocusedRowChanged);
            // 
            // colUser_Id
            // 
            this.colUser_Id.AccessRoleIds = null;
            this.colUser_Id.ColumnWidthRate = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.colUser_Id.FieldName = "User_Id";
            this.colUser_Id.IsVariableDisplayFormat = false;
            this.colUser_Id.Name = "colUser_Id";
            this.colUser_Id.Visible = true;
            this.colUser_Id.VisibleIndex = 0;
            this.colUser_Id.Width = 86;
            // 
            // colFullName
            // 
            this.colFullName.AccessRoleIds = null;
            this.colFullName.ColumnWidthRate = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.colFullName.FieldName = "FullName";
            this.colFullName.IsVariableDisplayFormat = false;
            this.colFullName.Name = "colFullName";
            this.colFullName.Visible = true;
            this.colFullName.VisibleIndex = 1;
            this.colFullName.Width = 440;
            // 
            // colDesignation
            // 
            this.colDesignation.AccessRoleIds = null;
            this.colDesignation.ColumnWidthRate = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.colDesignation.FieldName = "Designation";
            this.colDesignation.IsVariableDisplayFormat = false;
            this.colDesignation.Name = "colDesignation";
            this.colDesignation.Visible = true;
            this.colDesignation.VisibleIndex = 2;
            this.colDesignation.Width = 159;
            // 
            // colJobStatus
            // 
            this.colJobStatus.AccessRoleIds = null;
            this.colJobStatus.ColumnWidthRate = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.colJobStatus.FieldName = "JobStatus";
            this.colJobStatus.IsVariableDisplayFormat = false;
            this.colJobStatus.Name = "colJobStatus";
            this.colJobStatus.Width = 20;
            // 
            // colIsActive
            // 
            this.colIsActive.AccessRoleIds = null;
            this.colIsActive.ColumnWidthRate = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.colIsActive.FieldName = "IsActive";
            this.colIsActive.IsVariableDisplayFormat = false;
            this.colIsActive.Name = "colIsActive";
            this.colIsActive.Width = 20;
            // 
            // colPhoto
            // 
            this.colPhoto.AccessRoleIds = null;
            this.colPhoto.ColumnWidthRate = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.colPhoto.FieldName = "Photo";
            this.colPhoto.IsVariableDisplayFormat = false;
            this.colPhoto.Name = "colPhoto";
            this.colPhoto.Width = 20;
            // 
            // colDateHired
            // 
            this.colDateHired.AccessRoleIds = null;
            this.colDateHired.ColumnWidthRate = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.colDateHired.FieldName = "DateHired";
            this.colDateHired.IsVariableDisplayFormat = false;
            this.colDateHired.Name = "colDateHired";
            this.colDateHired.Width = 20;
            // 
            // colDateOut
            // 
            this.colDateOut.AccessRoleIds = null;
            this.colDateOut.ColumnWidthRate = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.colDateOut.FieldName = "DateOut";
            this.colDateOut.IsVariableDisplayFormat = false;
            this.colDateOut.Name = "colDateOut";
            this.colDateOut.Width = 20;
            // 
            // colSectionId
            // 
            this.colSectionId.AccessRoleIds = null;
            this.colSectionId.ColumnWidthRate = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.colSectionId.FieldName = "SectionId";
            this.colSectionId.IsVariableDisplayFormat = false;
            this.colSectionId.Name = "colSectionId";
            this.colSectionId.Width = 20;
            // 
            // colDivisionId
            // 
            this.colDivisionId.AccessRoleIds = null;
            this.colDivisionId.ColumnWidthRate = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.colDivisionId.FieldName = "DivisionId";
            this.colDivisionId.IsVariableDisplayFormat = false;
            this.colDivisionId.Name = "colDivisionId";
            this.colDivisionId.Width = 20;
            // 
            // colDepartmentId
            // 
            this.colDepartmentId.AccessRoleIds = null;
            this.colDepartmentId.ColumnWidthRate = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.colDepartmentId.FieldName = "DepartmentId";
            this.colDepartmentId.IsVariableDisplayFormat = false;
            this.colDepartmentId.Name = "colDepartmentId";
            this.colDepartmentId.Width = 20;
            // 
            // colHostBranchId
            // 
            this.colHostBranchId.AccessRoleIds = null;
            this.colHostBranchId.ColumnWidthRate = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.colHostBranchId.FieldName = "HostBranchId";
            this.colHostBranchId.IsVariableDisplayFormat = false;
            this.colHostBranchId.Name = "colHostBranchId";
            this.colHostBranchId.Width = 20;
            // 
            // repositoryItemCheckEdit1
            // 
            this.repositoryItemCheckEdit1.AutoHeight = false;
            this.repositoryItemCheckEdit1.Name = "repositoryItemCheckEdit1";
            // 
            // winExplorerView1
            // 
            this.winExplorerView1.Appearance.FilterCloseButton.Font = new System.Drawing.Font("Tahoma", 9.75F);
            this.winExplorerView1.Appearance.FilterCloseButton.Options.UseFont = true;
            this.winExplorerView1.Appearance.FilterPanel.Font = new System.Drawing.Font("Tahoma", 9.75F);
            this.winExplorerView1.Appearance.FilterPanel.Options.UseFont = true;
            this.winExplorerView1.Appearance.ViewCaption.Font = new System.Drawing.Font("Tahoma", 9.75F);
            this.winExplorerView1.Appearance.ViewCaption.Options.UseFont = true;
            this.winExplorerView1.Columns.AddRange(new DevExpress.XtraGrid.Columns.GridColumn[] {
            this.gridColumn1,
            this.gridColumn2,
            this.gridColumn3,
            this.gridColumn4,
            this.gridColumn5,
            this.gridColumn6,
            this.gridColumn7,
            this.gridColumn8,
            this.gridColumnPhoto});
            this.winExplorerView1.ColumnSet.DescriptionColumn = this.gridColumn5;
            this.winExplorerView1.ColumnSet.EnabledColumn = this.gridColumn8;
            this.winExplorerView1.ColumnSet.LargeImageColumn = this.gridColumnPhoto;
            this.winExplorerView1.ColumnSet.MediumImageColumn = this.gridColumnPhoto;
            this.winExplorerView1.ColumnSet.SmallImageColumn = this.gridColumnPhoto;
            this.winExplorerView1.ColumnSet.TextColumn = this.gridColumn5;
            this.winExplorerView1.GridControl = this.gridControl1;
            this.winExplorerView1.Name = "winExplorerView1";
            this.winExplorerView1.OptionsBehavior.Editable = false;
            this.winExplorerView1.OptionsSelection.MultiSelect = true;
            this.winExplorerView1.OptionsView.Style = DevExpress.XtraGrid.Views.WinExplorer.WinExplorerViewStyle.Small;
            this.winExplorerView1.FocusedRowChanged += new DevExpress.XtraGrid.Views.Base.FocusedRowChangedEventHandler(this.winExplorerView1_FocusedRowChanged_1);
            // 
            // gridColumn1
            // 
            this.gridColumn1.AccessRoleIds = null;
            this.gridColumn1.Caption = "OnLine?";
            this.gridColumn1.ColumnEdit = this.repositoryItemCheckEdit1;
            this.gridColumn1.ColumnWidthRate = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.gridColumn1.IsVariableDisplayFormat = false;
            this.gridColumn1.Name = "gridColumn1";
            this.gridColumn1.Visible = true;
            this.gridColumn1.VisibleIndex = 0;
            this.gridColumn1.Width = 53;
            // 
            // gridColumn2
            // 
            this.gridColumn2.AccessRoleIds = null;
            this.gridColumn2.ColumnWidthRate = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.gridColumn2.FieldName = "Office";
            this.gridColumn2.IsVariableDisplayFormat = false;
            this.gridColumn2.Name = "gridColumn2";
            this.gridColumn2.Visible = true;
            this.gridColumn2.VisibleIndex = 1;
            this.gridColumn2.Width = 78;
            // 
            // gridColumn3
            // 
            this.gridColumn3.AccessRoleIds = null;
            this.gridColumn3.ColumnWidthRate = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.gridColumn3.FieldName = "JobStatus";
            this.gridColumn3.IsVariableDisplayFormat = false;
            this.gridColumn3.Name = "gridColumn3";
            this.gridColumn3.Visible = true;
            this.gridColumn3.VisibleIndex = 2;
            this.gridColumn3.Width = 64;
            // 
            // gridColumn4
            // 
            this.gridColumn4.AccessRoleIds = null;
            this.gridColumn4.ColumnWidthRate = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.gridColumn4.FieldName = "Designation";
            this.gridColumn4.IsVariableDisplayFormat = false;
            this.gridColumn4.Name = "gridColumn4";
            this.gridColumn4.Visible = true;
            this.gridColumn4.VisibleIndex = 3;
            this.gridColumn4.Width = 189;
            // 
            // gridColumn5
            // 
            this.gridColumn5.AccessRoleIds = null;
            this.gridColumn5.ColumnWidthRate = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.gridColumn5.FieldName = "UserName";
            this.gridColumn5.IsVariableDisplayFormat = false;
            this.gridColumn5.Name = "gridColumn5";
            this.gridColumn5.Summary.AddRange(new DevExpress.XtraGrid.GridSummaryItem[] {
            new DevExpress.XtraGrid.GridColumnSummaryItem(DevExpress.Data.SummaryItemType.Count, "UserName", "Count={0}")});
            this.gridColumn5.Visible = true;
            this.gridColumn5.VisibleIndex = 4;
            this.gridColumn5.Width = 200;
            // 
            // gridColumn6
            // 
            this.gridColumn6.AccessRoleIds = null;
            this.gridColumn6.ColumnWidthRate = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.gridColumn6.FieldName = "User_Id";
            this.gridColumn6.IsVariableDisplayFormat = false;
            this.gridColumn6.Name = "gridColumn6";
            this.gridColumn6.Visible = true;
            this.gridColumn6.VisibleIndex = 5;
            this.gridColumn6.Width = 59;
            // 
            // gridColumn7
            // 
            this.gridColumn7.AccessRoleIds = null;
            this.gridColumn7.Caption = "Enroll#";
            this.gridColumn7.ColumnWidthRate = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.gridColumn7.FieldName = "EnrollNumber";
            this.gridColumn7.IsVariableDisplayFormat = false;
            this.gridColumn7.Name = "gridColumn7";
            this.gridColumn7.Visible = true;
            this.gridColumn7.VisibleIndex = 6;
            this.gridColumn7.Width = 48;
            // 
            // gridColumn8
            // 
            this.gridColumn8.AccessRoleIds = null;
            this.gridColumn8.Caption = "IsActive";
            this.gridColumn8.ColumnWidthRate = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.gridColumn8.FieldName = "IsActive";
            this.gridColumn8.IsVariableDisplayFormat = false;
            this.gridColumn8.Name = "gridColumn8";
            this.gridColumn8.Visible = true;
            this.gridColumn8.VisibleIndex = 7;
            // 
            // gridColumnPhoto
            // 
            this.gridColumnPhoto.AccessRoleIds = null;
            this.gridColumnPhoto.Caption = "Photo";
            this.gridColumnPhoto.ColumnWidthRate = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.gridColumnPhoto.FieldName = "Photo";
            this.gridColumnPhoto.ImageOptions.Alignment = System.Drawing.StringAlignment.Center;
            this.gridColumnPhoto.ImageOptions.Image = ((System.Drawing.Image)(resources.GetObject("gridColumnPhoto.ImageOptions.Image")));
            this.gridColumnPhoto.IsVariableDisplayFormat = false;
            this.gridColumnPhoto.Name = "gridColumnPhoto";
            this.gridColumnPhoto.UnboundType = DevExpress.Data.UnboundColumnType.Object;
            this.gridColumnPhoto.Visible = true;
            this.gridColumnPhoto.VisibleIndex = 0;
            // 
            // xpDataViewEmployees
            // 
            this.xpDataViewEmployees.Properties.AddRange(new DevExpress.Xpo.DataViewProperty[] {
            new DevExpress.Xpo.DataViewProperty("Employee_Id", typeof(int)),
            new DevExpress.Xpo.DataViewProperty("LastName", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("FirstName", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("MiddleName", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("NameSuffix", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("OfficeCode", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("Office", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("JobPositionCode", typeof(int)),
            new DevExpress.Xpo.DataViewProperty("Designation", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("JobStatus", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("Grade", typeof(short)),
            new DevExpress.Xpo.DataViewProperty("Step", typeof(short)),
            new DevExpress.Xpo.DataViewProperty("Salary", typeof(double)),
            new DevExpress.Xpo.DataViewProperty("Term", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("DateHired", typeof(System.DateTime)),
            new DevExpress.Xpo.DataViewProperty("DateOut", typeof(System.DateTime)),
            new DevExpress.Xpo.DataViewProperty("Remarks", typeof(string))});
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
            this.colOfficeCode.IsVariableDisplayFormat = false;
            this.colOfficeCode.Name = "colOfficeCode";
            this.colOfficeCode.Width = 20;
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
            this.colOfficeName.IsVariableDisplayFormat = false;
            this.colOfficeName.Name = "colOfficeName";
            this.colOfficeName.Width = 20;
            // 
            // xctlGridNames
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.gridControl1);
            this.Name = "xctlGridNames";
            this.Size = new System.Drawing.Size(957, 441);
            this.Load += new System.EventHandler(this.xctlGridNames_Load);
            ((System.ComponentModel.ISupportInitialize)(this.gridControl1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.xpDataViewUsers)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridView1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.repositoryItemCheckEdit1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.winExplorerView1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.xpDataViewEmployees)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.xpDataViewNames)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion
        public Enterprise.Controls.DerivedClasses.McGridControl gridControl1;
        public Enterprise.Controls.DerivedClasses.McGridView gridView1;
        public Enterprise.Controls.InheritedControls.XPDataView xpDataViewUsers;
        private DevExpress.XtraEditors.Repository.RepositoryItemCheckEdit repositoryItemCheckEdit1;
        public DevExpress.Xpo.XPDataView xpDataViewEmployees;
        private DevExpress.XtraGrid.Views.WinExplorer.WinExplorerView winExplorerView1;
        private Enterprise.Controls.DerivedClasses.McGridColumn gridColumn1;
        private Enterprise.Controls.DerivedClasses.McGridColumn gridColumn2;
        private Enterprise.Controls.DerivedClasses.McGridColumn gridColumn3;
        private Enterprise.Controls.DerivedClasses.McGridColumn gridColumn4;
        private Enterprise.Controls.DerivedClasses.McGridColumn gridColumn5;
        private Enterprise.Controls.DerivedClasses.McGridColumn gridColumn6;
        private Enterprise.Controls.DerivedClasses.McGridColumn gridColumn7;
        private Enterprise.Controls.DerivedClasses.McGridColumn gridColumn8;
        private Enterprise.Controls.DerivedClasses.McGridColumn gridColumnPhoto;
        private DerivedClasses.McGridColumn colUser_Id;
        private DerivedClasses.McGridColumn colFullName;
        private DerivedClasses.McGridColumn colDesignation;
        private DerivedClasses.McGridColumn colJobStatus;
        private DerivedClasses.McGridColumn colIsActive;
        private DerivedClasses.McGridColumn colPhoto;
        private DerivedClasses.McGridColumn colDateHired;
        private DerivedClasses.McGridColumn colDateOut;
        private DerivedClasses.McGridColumn colSectionId;
        private DerivedClasses.McGridColumn colDivisionId;
        private DerivedClasses.McGridColumn colDepartmentId;
        private DerivedClasses.McGridColumn colHostBranchId;
        private DevExpress.Xpo.XPDataView xpDataViewNames;
        private DerivedClasses.McGridColumn colOfficeCode;
        private DerivedClasses.McGridColumn colOfficeName;
    }
}
