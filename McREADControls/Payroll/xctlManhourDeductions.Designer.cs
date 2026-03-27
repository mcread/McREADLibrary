namespace Enterprise.Controls.Payroll
{
    partial class xctlManhourDeductions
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(xctlManhourDeductions));
            DevExpress.Utils.SuperToolTip superToolTip1 = new DevExpress.Utils.SuperToolTip();
            DevExpress.Utils.ToolTipTitleItem toolTipTitleItem1 = new DevExpress.Utils.ToolTipTitleItem();
            DevExpress.Utils.SuperToolTip superToolTip2 = new DevExpress.Utils.SuperToolTip();
            DevExpress.Utils.ToolTipTitleItem toolTipTitleItem2 = new DevExpress.Utils.ToolTipTitleItem();
            this.barManager1 = new DevExpress.XtraBars.BarManager(this.components);
            this.bar1 = new DevExpress.XtraBars.Bar();
            this.barHeaderItemManhourDeductions = new DevExpress.XtraBars.BarHeaderItem();
            this.iNew = new DevExpress.XtraBars.BarButtonItem();
            this.iEdit = new DevExpress.XtraBars.BarButtonItem();
            this.iRemove = new DevExpress.XtraBars.BarButtonItem();
            this.iStopResume = new DevExpress.XtraBars.BarButtonItem();
            this.iExpand = new DevExpress.XtraBars.BarButtonItem();
            this.iCollapse = new DevExpress.XtraBars.BarButtonItem();
            this.barDockControlTop = new DevExpress.XtraBars.BarDockControl();
            this.barDockControlBottom = new DevExpress.XtraBars.BarDockControl();
            this.barDockControlLeft = new DevExpress.XtraBars.BarDockControl();
            this.barDockControlRight = new DevExpress.XtraBars.BarDockControl();
            this.mcGridControlEarnings = new Enterprise.Controls.DerivedClasses.McGridControl();
            this.xpDataViewManhourDeductions = new Enterprise.Controls.InheritedControls.XPDataView();
            this.mcGridViewManhourDeductions = new Enterprise.Controls.DerivedClasses.McGridView();
            this.colEmployee_Id = new Enterprise.Controls.DerivedClasses.McGridColumn();
            this.colEmployeeName = new Enterprise.Controls.DerivedClasses.McGridColumn();
            this.colDescription = new Enterprise.Controls.DerivedClasses.McGridColumn();
            this.colPayroll_Id = new Enterprise.Controls.DerivedClasses.McGridColumn();
            this.colAbsences_Days = new Enterprise.Controls.DerivedClasses.McGridColumn();
            this.colAbsences_Hours = new Enterprise.Controls.DerivedClasses.McGridColumn();
            this.colDeduction_Id = new Enterprise.Controls.DerivedClasses.McGridColumn();
            this.colDurationTicks = new Enterprise.Controls.DerivedClasses.McGridColumn();
            this.colManhourCode = new Enterprise.Controls.DerivedClasses.McGridColumn();
            this.colUndertime_Days = new Enterprise.Controls.DerivedClasses.McGridColumn();
            this.colUndertime_Hours = new Enterprise.Controls.DerivedClasses.McGridColumn();
            this.layoutControlItem1 = new DevExpress.XtraLayout.LayoutControlItem();
            ((System.ComponentModel.ISupportInitialize)(this.Root)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControl)).BeginInit();
            this.layoutControl.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.barManager1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.mcGridControlEarnings)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.xpDataViewManhourDeductions)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.mcGridViewManhourDeductions)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem1)).BeginInit();
            this.SuspendLayout();
            // 
            // Root
            // 
            this.Root.Items.AddRange(new DevExpress.XtraLayout.BaseLayoutItem[] {
            this.layoutControlItem1});
            this.Root.Size = new System.Drawing.Size(1162, 360);
            // 
            // layoutControl
            // 
            this.layoutControl.Controls.Add(this.mcGridControlEarnings);
            this.layoutControl.Location = new System.Drawing.Point(0, 30);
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
            this.layoutControl.Size = new System.Drawing.Size(1162, 360);
            // 
            // barManager1
            // 
            this.barManager1.Bars.AddRange(new DevExpress.XtraBars.Bar[] {
            this.bar1});
            this.barManager1.DockControls.Add(this.barDockControlTop);
            this.barManager1.DockControls.Add(this.barDockControlBottom);
            this.barManager1.DockControls.Add(this.barDockControlLeft);
            this.barManager1.DockControls.Add(this.barDockControlRight);
            this.barManager1.Form = this;
            this.barManager1.Items.AddRange(new DevExpress.XtraBars.BarItem[] {
            this.iNew,
            this.iEdit,
            this.iRemove,
            this.iStopResume,
            this.barHeaderItemManhourDeductions,
            this.iExpand,
            this.iCollapse});
            this.barManager1.MaxItemId = 7;
            // 
            // bar1
            // 
            this.bar1.BarName = "Tools";
            this.bar1.DockCol = 0;
            this.bar1.DockRow = 0;
            this.bar1.DockStyle = DevExpress.XtraBars.BarDockStyle.Top;
            this.bar1.LinksPersistInfo.AddRange(new DevExpress.XtraBars.LinkPersistInfo[] {
            new DevExpress.XtraBars.LinkPersistInfo(this.barHeaderItemManhourDeductions),
            new DevExpress.XtraBars.LinkPersistInfo(this.iNew),
            new DevExpress.XtraBars.LinkPersistInfo(this.iEdit),
            new DevExpress.XtraBars.LinkPersistInfo(this.iRemove),
            new DevExpress.XtraBars.LinkPersistInfo(this.iStopResume),
            new DevExpress.XtraBars.LinkPersistInfo(this.iExpand),
            new DevExpress.XtraBars.LinkPersistInfo(this.iCollapse)});
            this.bar1.Text = "Tools";
            // 
            // barHeaderItemManhourDeductions
            // 
            this.barHeaderItemManhourDeductions.Caption = "Manhour Deduction";
            this.barHeaderItemManhourDeductions.Id = 4;
            this.barHeaderItemManhourDeductions.Name = "barHeaderItemManhourDeductions";
            // 
            // iNew
            // 
            this.iNew.Caption = "New";
            this.iNew.Id = 0;
            this.iNew.ImageOptions.Image = global::Enterprise.Controls.Properties.Resources.addfile_16x16;
            this.iNew.ImageOptions.LargeImage = global::Enterprise.Controls.Properties.Resources.addfile_32x32;
            this.iNew.Name = "iNew";
            this.iNew.PaintStyle = DevExpress.XtraBars.BarItemPaintStyle.CaptionGlyph;
            this.iNew.ItemClick += new DevExpress.XtraBars.ItemClickEventHandler(this.iNew_ItemClick);
            // 
            // iEdit
            // 
            this.iEdit.Caption = "Edit";
            this.iEdit.Id = 1;
            this.iEdit.ImageOptions.Image = global::Enterprise.Controls.Properties.Resources.formatastable_16x16;
            this.iEdit.ImageOptions.LargeImage = global::Enterprise.Controls.Properties.Resources.formatastable_32x32;
            this.iEdit.Name = "iEdit";
            this.iEdit.PaintStyle = DevExpress.XtraBars.BarItemPaintStyle.CaptionGlyph;
            this.iEdit.ItemClick += new DevExpress.XtraBars.ItemClickEventHandler(this.iEdit_ItemClick);
            // 
            // iRemove
            // 
            this.iRemove.Caption = "Remove";
            this.iRemove.Id = 2;
            this.iRemove.ImageOptions.Image = global::Enterprise.Controls.Properties.Resources.removesheetrows_16x16;
            this.iRemove.ImageOptions.LargeImage = global::Enterprise.Controls.Properties.Resources.removesheetrows_32x32;
            this.iRemove.Name = "iRemove";
            this.iRemove.PaintStyle = DevExpress.XtraBars.BarItemPaintStyle.CaptionGlyph;
            this.iRemove.ItemClick += new DevExpress.XtraBars.ItemClickEventHandler(this.iRemove_ItemClick);
            // 
            // iStopResume
            // 
            this.iStopResume.Caption = "Stop / Resume";
            this.iStopResume.Id = 3;
            this.iStopResume.ImageOptions.Image = ((System.Drawing.Image)(resources.GetObject("iStopResume.ImageOptions.Image")));
            this.iStopResume.Name = "iStopResume";
            this.iStopResume.PaintStyle = DevExpress.XtraBars.BarItemPaintStyle.CaptionGlyph;
            this.iStopResume.Visibility = DevExpress.XtraBars.BarItemVisibility.Never;
            this.iStopResume.ItemClick += new DevExpress.XtraBars.ItemClickEventHandler(this.iStopResume_ItemClick);
            // 
            // iExpand
            // 
            this.iExpand.Caption = "Expand";
            this.iExpand.Id = 5;
            this.iExpand.ImageOptions.Image = global::Enterprise.Controls.Properties.Resources.printsortdesc_16x164;
            this.iExpand.ImageOptions.LargeImage = global::Enterprise.Controls.Properties.Resources.printsortdesc_32x324;
            this.iExpand.Name = "iExpand";
            this.iExpand.PaintStyle = DevExpress.XtraBars.BarItemPaintStyle.CaptionGlyph;
            toolTipTitleItem1.Text = "Expand";
            superToolTip1.Items.Add(toolTipTitleItem1);
            this.iExpand.SuperTip = superToolTip1;
            this.iExpand.ItemClick += new DevExpress.XtraBars.ItemClickEventHandler(this.iExpand_ItemClick);
            // 
            // iCollapse
            // 
            this.iCollapse.Caption = "Collapse";
            this.iCollapse.Enabled = false;
            this.iCollapse.Id = 6;
            this.iCollapse.ImageOptions.Image = global::Enterprise.Controls.Properties.Resources.printsortasc_16x164;
            this.iCollapse.ImageOptions.LargeImage = global::Enterprise.Controls.Properties.Resources.printsortasc_32x324;
            this.iCollapse.Name = "iCollapse";
            this.iCollapse.PaintStyle = DevExpress.XtraBars.BarItemPaintStyle.CaptionGlyph;
            toolTipTitleItem2.Text = "Collapse";
            superToolTip2.Items.Add(toolTipTitleItem2);
            this.iCollapse.SuperTip = superToolTip2;
            this.iCollapse.ItemClick += new DevExpress.XtraBars.ItemClickEventHandler(this.iCollapse_ItemClick);
            // 
            // barDockControlTop
            // 
            this.barDockControlTop.CausesValidation = false;
            this.barDockControlTop.Dock = System.Windows.Forms.DockStyle.Top;
            this.barDockControlTop.Location = new System.Drawing.Point(0, 0);
            this.barDockControlTop.Manager = this.barManager1;
            this.barDockControlTop.Size = new System.Drawing.Size(1162, 30);
            // 
            // barDockControlBottom
            // 
            this.barDockControlBottom.CausesValidation = false;
            this.barDockControlBottom.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.barDockControlBottom.Location = new System.Drawing.Point(0, 390);
            this.barDockControlBottom.Manager = this.barManager1;
            this.barDockControlBottom.Size = new System.Drawing.Size(1162, 0);
            // 
            // barDockControlLeft
            // 
            this.barDockControlLeft.CausesValidation = false;
            this.barDockControlLeft.Dock = System.Windows.Forms.DockStyle.Left;
            this.barDockControlLeft.Location = new System.Drawing.Point(0, 30);
            this.barDockControlLeft.Manager = this.barManager1;
            this.barDockControlLeft.Size = new System.Drawing.Size(0, 360);
            // 
            // barDockControlRight
            // 
            this.barDockControlRight.CausesValidation = false;
            this.barDockControlRight.Dock = System.Windows.Forms.DockStyle.Right;
            this.barDockControlRight.Location = new System.Drawing.Point(1162, 30);
            this.barDockControlRight.Manager = this.barManager1;
            this.barDockControlRight.Size = new System.Drawing.Size(0, 360);
            // 
            // mcGridControlEarnings
            // 
            this.mcGridControlEarnings.DatabaseObjectName = null;
            this.mcGridControlEarnings.DatabaseObjectType = null;
            this.mcGridControlEarnings.DataMember = null;
            this.mcGridControlEarnings.DataSource = this.xpDataViewManhourDeductions;
            this.mcGridControlEarnings.GridViewWidth = 0;
            this.mcGridControlEarnings.Location = new System.Drawing.Point(12, 12);
            this.mcGridControlEarnings.MainView = this.mcGridViewManhourDeductions;
            this.mcGridControlEarnings.MenuManager = this.barManager1;
            this.mcGridControlEarnings.Name = "mcGridControlEarnings";
            this.mcGridControlEarnings.ParentFormName = null;
            this.mcGridControlEarnings.session = null;
            this.mcGridControlEarnings.Size = new System.Drawing.Size(1138, 336);
            this.mcGridControlEarnings.TabIndex = 4;
            this.mcGridControlEarnings.ViewCollection.AddRange(new DevExpress.XtraGrid.Views.Base.BaseView[] {
            this.mcGridViewManhourDeductions});
            // 
            // xpDataViewManhourDeductions
            // 
            this.xpDataViewManhourDeductions.Properties.AddRange(new DevExpress.Xpo.DataViewProperty[] {
            new DevExpress.Xpo.DataViewProperty("Employee_Id", typeof(int)),
            new DevExpress.Xpo.DataViewProperty("EmployeeName", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("Description", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("DurationTicks", typeof(long)),
            new DevExpress.Xpo.DataViewProperty("Payroll_Id", typeof(int)),
            new DevExpress.Xpo.DataViewProperty("Deduction_Id", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("ManhourCode", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("Absences_Days", typeof(decimal)),
            new DevExpress.Xpo.DataViewProperty("Absences_Hours", typeof(decimal)),
            new DevExpress.Xpo.DataViewProperty("Undertime_Days", typeof(decimal)),
            new DevExpress.Xpo.DataViewProperty("Undertime_Hours", typeof(decimal))});
            this.xpDataViewManhourDeductions.session = null;
            this.xpDataViewManhourDeductions.ViewName = "ManhourDeductionView";
            this.xpDataViewManhourDeductions.WhereClause = null;
            // 
            // mcGridViewManhourDeductions
            // 
            this.mcGridViewManhourDeductions.Appearance.HeaderPanel.Options.UseTextOptions = true;
            this.mcGridViewManhourDeductions.Appearance.HeaderPanel.TextOptions.Trimming = DevExpress.Utils.Trimming.Word;
            this.mcGridViewManhourDeductions.Appearance.HeaderPanel.TextOptions.WordWrap = DevExpress.Utils.WordWrap.Wrap;
            this.mcGridViewManhourDeductions.Columns.AddRange(new DevExpress.XtraGrid.Columns.GridColumn[] {
            this.colEmployee_Id,
            this.colEmployeeName,
            this.colDescription,
            this.colPayroll_Id,
            this.colAbsences_Days,
            this.colAbsences_Hours,
            this.colDeduction_Id,
            this.colDurationTicks,
            this.colManhourCode,
            this.colUndertime_Days,
            this.colUndertime_Hours});
            this.mcGridViewManhourDeductions.GridControl = this.mcGridControlEarnings;
            this.mcGridViewManhourDeductions.GridViewVisibleWidth = 0;
            this.mcGridViewManhourDeductions.IsLandscape = false;
            this.mcGridViewManhourDeductions.IsLayoutChanged = false;
            this.mcGridViewManhourDeductions.Name = "mcGridViewManhourDeductions";
            this.mcGridViewManhourDeductions.OptionsView.ColumnAutoWidth = false;
            this.mcGridViewManhourDeductions.OptionsView.ColumnHeaderAutoHeight = DevExpress.Utils.DefaultBoolean.True;
            this.mcGridViewManhourDeductions.ParentFormName = null;
            this.mcGridViewManhourDeductions.ReportName = null;
            this.mcGridViewManhourDeductions.session = null;
            this.mcGridViewManhourDeductions.SortInfo.AddRange(new DevExpress.XtraGrid.Columns.GridColumnSortInfo[] {
            new DevExpress.XtraGrid.Columns.GridColumnSortInfo(this.colEmployee_Id, DevExpress.Data.ColumnSortOrder.Descending)});
            this.mcGridViewManhourDeductions.SourceViewName = null;
            this.mcGridViewManhourDeductions.ViewSubTitle = null;
            this.mcGridViewManhourDeductions.ViewTitle = null;
            this.mcGridViewManhourDeductions.XMLGridLayoutPath = null;
            this.mcGridViewManhourDeductions.FocusedRowChanged += new DevExpress.XtraGrid.Views.Base.FocusedRowChangedEventHandler(this.mcGridViewEarnings_FocusedRowChanged);
            // 
            // colEmployee_Id
            // 
            this.colEmployee_Id.AccessRoleIds = null;
            this.colEmployee_Id.Caption = "Employee #";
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
            this.colEmployee_Id.VisibleIndex = 3;
            this.colEmployee_Id.Width = 94;
            // 
            // colEmployeeName
            // 
            this.colEmployeeName.AccessRoleIds = null;
            this.colEmployeeName.Caption = "Employee Name";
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
            this.colEmployeeName.VisibleIndex = 0;
            this.colEmployeeName.Width = 287;
            // 
            // colDescription
            // 
            this.colDescription.AccessRoleIds = null;
            this.colDescription.ColumnWidthRate = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.colDescription.FieldName = "Description";
            this.colDescription.IsVariableDisplayFormat = false;
            this.colDescription.MinWidth = 25;
            this.colDescription.Name = "colDescription";
            this.colDescription.Visible = true;
            this.colDescription.VisibleIndex = 1;
            this.colDescription.Width = 153;
            // 
            // colPayroll_Id
            // 
            this.colPayroll_Id.AccessRoleIds = null;
            this.colPayroll_Id.Caption = "Payroll #";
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
            this.colPayroll_Id.VisibleIndex = 2;
            this.colPayroll_Id.Width = 94;
            // 
            // colAbsences_Days
            // 
            this.colAbsences_Days.AccessRoleIds = null;
            this.colAbsences_Days.Caption = "LWOP Days";
            this.colAbsences_Days.ColumnWidthRate = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.colAbsences_Days.FieldName = "Absences_Days";
            this.colAbsences_Days.IsVariableDisplayFormat = false;
            this.colAbsences_Days.MinWidth = 25;
            this.colAbsences_Days.Name = "colAbsences_Days";
            this.colAbsences_Days.Visible = true;
            this.colAbsences_Days.VisibleIndex = 4;
            this.colAbsences_Days.Width = 124;
            // 
            // colAbsences_Hours
            // 
            this.colAbsences_Hours.AccessRoleIds = null;
            this.colAbsences_Hours.Caption = "LWOP Hours";
            this.colAbsences_Hours.ColumnWidthRate = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.colAbsences_Hours.FieldName = "Absences_Hours";
            this.colAbsences_Hours.IsVariableDisplayFormat = false;
            this.colAbsences_Hours.MinWidth = 25;
            this.colAbsences_Hours.Name = "colAbsences_Hours";
            this.colAbsences_Hours.Visible = true;
            this.colAbsences_Hours.VisibleIndex = 5;
            this.colAbsences_Hours.Width = 124;
            // 
            // colDeduction_Id
            // 
            this.colDeduction_Id.AccessRoleIds = null;
            this.colDeduction_Id.Caption = "Deduction ID";
            this.colDeduction_Id.ColumnWidthRate = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.colDeduction_Id.FieldName = "Deduction_Id";
            this.colDeduction_Id.IsVariableDisplayFormat = false;
            this.colDeduction_Id.MinWidth = 25;
            this.colDeduction_Id.Name = "colDeduction_Id";
            this.colDeduction_Id.Width = 94;
            // 
            // colDurationTicks
            // 
            this.colDurationTicks.AccessRoleIds = null;
            this.colDurationTicks.Caption = "Duration";
            this.colDurationTicks.ColumnWidthRate = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.colDurationTicks.FieldName = "DurationTicks";
            this.colDurationTicks.IsVariableDisplayFormat = false;
            this.colDurationTicks.MinWidth = 25;
            this.colDurationTicks.Name = "colDurationTicks";
            this.colDurationTicks.Width = 94;
            // 
            // colManhourCode
            // 
            this.colManhourCode.AccessRoleIds = null;
            this.colManhourCode.Caption = "Manhour Code";
            this.colManhourCode.ColumnWidthRate = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.colManhourCode.FieldName = "ManhourCode";
            this.colManhourCode.IsVariableDisplayFormat = false;
            this.colManhourCode.MinWidth = 25;
            this.colManhourCode.Name = "colManhourCode";
            this.colManhourCode.Width = 94;
            // 
            // colUndertime_Days
            // 
            this.colUndertime_Days.AccessRoleIds = null;
            this.colUndertime_Days.Caption = "UT Days";
            this.colUndertime_Days.ColumnWidthRate = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.colUndertime_Days.FieldName = "Undertime_Days";
            this.colUndertime_Days.IsVariableDisplayFormat = false;
            this.colUndertime_Days.MinWidth = 25;
            this.colUndertime_Days.Name = "colUndertime_Days";
            this.colUndertime_Days.Visible = true;
            this.colUndertime_Days.VisibleIndex = 6;
            this.colUndertime_Days.Width = 94;
            // 
            // colUndertime_Hours
            // 
            this.colUndertime_Hours.AccessRoleIds = null;
            this.colUndertime_Hours.Caption = "UT Hours";
            this.colUndertime_Hours.ColumnWidthRate = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.colUndertime_Hours.FieldName = "Undertime_Hours";
            this.colUndertime_Hours.IsVariableDisplayFormat = false;
            this.colUndertime_Hours.MinWidth = 25;
            this.colUndertime_Hours.Name = "colUndertime_Hours";
            this.colUndertime_Hours.Visible = true;
            this.colUndertime_Hours.VisibleIndex = 7;
            this.colUndertime_Hours.Width = 94;
            // 
            // layoutControlItem1
            // 
            this.layoutControlItem1.Control = this.mcGridControlEarnings;
            this.layoutControlItem1.Location = new System.Drawing.Point(0, 0);
            this.layoutControlItem1.Name = "layoutControlItem1";
            this.layoutControlItem1.Size = new System.Drawing.Size(1142, 340);
            this.layoutControlItem1.TextSize = new System.Drawing.Size(0, 0);
            this.layoutControlItem1.TextVisible = false;
            // 
            // xctlManhourDeductions
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.barDockControlLeft);
            this.Controls.Add(this.barDockControlRight);
            this.Controls.Add(this.barDockControlBottom);
            this.Controls.Add(this.barDockControlTop);
            this.Name = "xctlManhourDeductions";
            this.Size = new System.Drawing.Size(1162, 390);
            this.Controls.SetChildIndex(this.barDockControlTop, 0);
            this.Controls.SetChildIndex(this.barDockControlBottom, 0);
            this.Controls.SetChildIndex(this.barDockControlRight, 0);
            this.Controls.SetChildIndex(this.barDockControlLeft, 0);
            this.Controls.SetChildIndex(this.layoutControl, 0);
            ((System.ComponentModel.ISupportInitialize)(this.Root)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControl)).EndInit();
            this.layoutControl.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.barManager1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.mcGridControlEarnings)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.xpDataViewManhourDeductions)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.mcGridViewManhourDeductions)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private DevExpress.XtraBars.BarManager barManager1;
        private DevExpress.XtraBars.Bar bar1;
        private DevExpress.XtraBars.BarButtonItem iNew;
        private DevExpress.XtraBars.BarDockControl barDockControlTop;
        private DevExpress.XtraBars.BarDockControl barDockControlBottom;
        private DevExpress.XtraBars.BarDockControl barDockControlLeft;
        private DevExpress.XtraBars.BarDockControl barDockControlRight;
        private DevExpress.XtraBars.BarButtonItem iEdit;
        private DevExpress.XtraBars.BarButtonItem iRemove;
        private DevExpress.XtraBars.BarButtonItem iStopResume;
        private DevExpress.XtraLayout.LayoutControlItem layoutControlItem1;
        private DerivedClasses.McGridControl mcGridControlEarnings;
        private DerivedClasses.McGridView mcGridViewManhourDeductions;
        private DevExpress.XtraBars.BarHeaderItem barHeaderItemManhourDeductions;
        public InheritedControls.XPDataView xpDataViewManhourDeductions;
        private DevExpress.XtraBars.BarButtonItem iExpand;
        private DevExpress.XtraBars.BarButtonItem iCollapse;
        private DerivedClasses.McGridColumn colEmployee_Id;
        private DerivedClasses.McGridColumn colEmployeeName;
        private DerivedClasses.McGridColumn colDescription;
        private DerivedClasses.McGridColumn colPayroll_Id;
        private DerivedClasses.McGridColumn colAbsences_Days;
        private DerivedClasses.McGridColumn colAbsences_Hours;
        private DerivedClasses.McGridColumn colDeduction_Id;
        private DerivedClasses.McGridColumn colDurationTicks;
        private DerivedClasses.McGridColumn colManhourCode;
        private DerivedClasses.McGridColumn colUndertime_Days;
        private DerivedClasses.McGridColumn colUndertime_Hours;
    }
}
