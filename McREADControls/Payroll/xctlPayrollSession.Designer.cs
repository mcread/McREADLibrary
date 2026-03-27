namespace Enterprise.Controls.Payroll
{
    partial class xctlPayrollSession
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(xctlPayrollSession));
            DevExpress.Utils.SuperToolTip superToolTip3 = new DevExpress.Utils.SuperToolTip();
            DevExpress.Utils.ToolTipTitleItem toolTipTitleItem3 = new DevExpress.Utils.ToolTipTitleItem();
            DevExpress.Utils.SuperToolTip superToolTip4 = new DevExpress.Utils.SuperToolTip();
            DevExpress.Utils.ToolTipTitleItem toolTipTitleItem4 = new DevExpress.Utils.ToolTipTitleItem();
            this.barManager1 = new DevExpress.XtraBars.BarManager(this.components);
            this.bar1 = new DevExpress.XtraBars.Bar();
            this.barHeaderItemEarnings = new DevExpress.XtraBars.BarHeaderItem();
            this.iNew = new DevExpress.XtraBars.BarButtonItem();
            this.iEdit = new DevExpress.XtraBars.BarButtonItem();
            this.iRemove = new DevExpress.XtraBars.BarButtonItem();
            this.iStopResume = new DevExpress.XtraBars.BarButtonItem();
            this.iExpand = new DevExpress.XtraBars.BarButtonItem();
            this.iCollapse = new DevExpress.XtraBars.BarButtonItem();
            this.iImportManhours = new DevExpress.XtraBars.BarButtonItem();
            this.barDockControlTop = new DevExpress.XtraBars.BarDockControl();
            this.barDockControlBottom = new DevExpress.XtraBars.BarDockControl();
            this.barDockControlLeft = new DevExpress.XtraBars.BarDockControl();
            this.barDockControlRight = new DevExpress.XtraBars.BarDockControl();
            this.xpDataViewPayrollSessions = new Enterprise.Controls.InheritedControls.XPDataView();
            this.mcGridControlPayrollSession = new Enterprise.Controls.DerivedClasses.McGridControl();
            this.mcGridViewPayrollSession = new Enterprise.Controls.DerivedClasses.McGridView();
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
            this.layoutControlItem1 = new DevExpress.XtraLayout.LayoutControlItem();
            ((System.ComponentModel.ISupportInitialize)(this.Root)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControl)).BeginInit();
            this.layoutControl.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.barManager1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.xpDataViewPayrollSessions)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.mcGridControlPayrollSession)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.mcGridViewPayrollSession)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem1)).BeginInit();
            this.SuspendLayout();
            // 
            // Root
            // 
            this.Root.Items.AddRange(new DevExpress.XtraLayout.BaseLayoutItem[] {
            this.layoutControlItem1});
            this.Root.Size = new System.Drawing.Size(1162, 364);
            // 
            // layoutControl
            // 
            this.layoutControl.Controls.Add(this.mcGridControlPayrollSession);
            this.layoutControl.Location = new System.Drawing.Point(0, 26);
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
            this.layoutControl.Size = new System.Drawing.Size(1162, 364);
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
            this.barHeaderItemEarnings,
            this.iExpand,
            this.iCollapse,
            this.iImportManhours});
            this.barManager1.MaxItemId = 8;
            // 
            // bar1
            // 
            this.bar1.BarName = "Tools";
            this.bar1.DockCol = 0;
            this.bar1.DockRow = 0;
            this.bar1.DockStyle = DevExpress.XtraBars.BarDockStyle.Top;
            this.bar1.LinksPersistInfo.AddRange(new DevExpress.XtraBars.LinkPersistInfo[] {
            new DevExpress.XtraBars.LinkPersistInfo(this.barHeaderItemEarnings),
            new DevExpress.XtraBars.LinkPersistInfo(this.iNew),
            new DevExpress.XtraBars.LinkPersistInfo(this.iEdit),
            new DevExpress.XtraBars.LinkPersistInfo(this.iRemove),
            new DevExpress.XtraBars.LinkPersistInfo(this.iStopResume),
            new DevExpress.XtraBars.LinkPersistInfo(this.iExpand),
            new DevExpress.XtraBars.LinkPersistInfo(this.iCollapse),
            new DevExpress.XtraBars.LinkPersistInfo(this.iImportManhours)});
            this.bar1.Text = "Tools";
            // 
            // barHeaderItemEarnings
            // 
            this.barHeaderItemEarnings.Caption = "Payroll Sessions";
            this.barHeaderItemEarnings.Id = 4;
            this.barHeaderItemEarnings.Name = "barHeaderItemEarnings";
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
            this.iExpand.ImageOptions.Image = global::Enterprise.Controls.Properties.Resources.printsortdesc_16x165;
            this.iExpand.ImageOptions.LargeImage = global::Enterprise.Controls.Properties.Resources.printsortdesc_32x325;
            this.iExpand.Name = "iExpand";
            this.iExpand.PaintStyle = DevExpress.XtraBars.BarItemPaintStyle.CaptionGlyph;
            toolTipTitleItem3.Text = "Expand";
            superToolTip3.Items.Add(toolTipTitleItem3);
            this.iExpand.SuperTip = superToolTip3;
            this.iExpand.ItemClick += new DevExpress.XtraBars.ItemClickEventHandler(this.iExpand_ItemClick);
            // 
            // iCollapse
            // 
            this.iCollapse.Caption = "Collapse";
            this.iCollapse.Enabled = false;
            this.iCollapse.Id = 6;
            this.iCollapse.ImageOptions.Image = global::Enterprise.Controls.Properties.Resources.printsortasc_16x165;
            this.iCollapse.ImageOptions.LargeImage = global::Enterprise.Controls.Properties.Resources.printsortasc_32x325;
            this.iCollapse.Name = "iCollapse";
            this.iCollapse.PaintStyle = DevExpress.XtraBars.BarItemPaintStyle.CaptionGlyph;
            toolTipTitleItem4.Text = "Collapse";
            superToolTip4.Items.Add(toolTipTitleItem4);
            this.iCollapse.SuperTip = superToolTip4;
            this.iCollapse.ItemClick += new DevExpress.XtraBars.ItemClickEventHandler(this.iCollapse_ItemClick);
            // 
            // iImportManhours
            // 
            this.iImportManhours.Caption = "Import";
            this.iImportManhours.Id = 7;
            this.iImportManhours.ImageOptions.Image = global::Enterprise.Controls.Properties.Resources.importmap_16x16;
            this.iImportManhours.ImageOptions.LargeImage = global::Enterprise.Controls.Properties.Resources.importmap_32x32;
            this.iImportManhours.Name = "iImportManhours";
            this.iImportManhours.PaintStyle = DevExpress.XtraBars.BarItemPaintStyle.CaptionGlyph;
            this.iImportManhours.ItemClick += new DevExpress.XtraBars.ItemClickEventHandler(this.iImportManhours_ItemClick);
            // 
            // barDockControlTop
            // 
            this.barDockControlTop.CausesValidation = false;
            this.barDockControlTop.Dock = System.Windows.Forms.DockStyle.Top;
            this.barDockControlTop.Location = new System.Drawing.Point(0, 0);
            this.barDockControlTop.Manager = this.barManager1;
            this.barDockControlTop.Size = new System.Drawing.Size(1162, 26);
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
            this.barDockControlLeft.Location = new System.Drawing.Point(0, 26);
            this.barDockControlLeft.Manager = this.barManager1;
            this.barDockControlLeft.Size = new System.Drawing.Size(0, 364);
            // 
            // barDockControlRight
            // 
            this.barDockControlRight.CausesValidation = false;
            this.barDockControlRight.Dock = System.Windows.Forms.DockStyle.Right;
            this.barDockControlRight.Location = new System.Drawing.Point(1162, 26);
            this.barDockControlRight.Manager = this.barManager1;
            this.barDockControlRight.Size = new System.Drawing.Size(0, 364);
            // 
            // xpDataViewPayrollSessions
            // 
            this.xpDataViewPayrollSessions.Properties.AddRange(new DevExpress.Xpo.DataViewProperty[] {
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
            this.xpDataViewPayrollSessions.session = null;
            this.xpDataViewPayrollSessions.ViewName = "PayrollSessionsView";
            this.xpDataViewPayrollSessions.WhereClause = null;
            // 
            // mcGridControlPayrollSession
            // 
            this.mcGridControlPayrollSession.DatabaseObjectName = null;
            this.mcGridControlPayrollSession.DatabaseObjectType = null;
            this.mcGridControlPayrollSession.DataSource = this.xpDataViewPayrollSessions;
            this.mcGridControlPayrollSession.GridViewWidth = 0;
            this.mcGridControlPayrollSession.Location = new System.Drawing.Point(12, 12);
            this.mcGridControlPayrollSession.MainView = this.mcGridViewPayrollSession;
            this.mcGridControlPayrollSession.MenuManager = this.barManager1;
            this.mcGridControlPayrollSession.Name = "mcGridControlPayrollSession";
            this.mcGridControlPayrollSession.ParentFormName = null;
            this.mcGridControlPayrollSession.session = null;
            this.mcGridControlPayrollSession.Size = new System.Drawing.Size(1138, 340);
            this.mcGridControlPayrollSession.TabIndex = 4;
            this.mcGridControlPayrollSession.ViewCollection.AddRange(new DevExpress.XtraGrid.Views.Base.BaseView[] {
            this.mcGridViewPayrollSession});
            // 
            // mcGridViewPayrollSession
            // 
            this.mcGridViewPayrollSession.Appearance.HeaderPanel.Options.UseTextOptions = true;
            this.mcGridViewPayrollSession.Appearance.HeaderPanel.TextOptions.Trimming = DevExpress.Utils.Trimming.Word;
            this.mcGridViewPayrollSession.Appearance.HeaderPanel.TextOptions.WordWrap = DevExpress.Utils.WordWrap.Wrap;
            this.mcGridViewPayrollSession.Columns.AddRange(new DevExpress.XtraGrid.Columns.GridColumn[] {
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
            this.mcGridViewPayrollSession.GridControl = this.mcGridControlPayrollSession;
            this.mcGridViewPayrollSession.GridViewVisibleWidth = 0;
            this.mcGridViewPayrollSession.IsLandscape = false;
            this.mcGridViewPayrollSession.IsLayoutChanged = false;
            this.mcGridViewPayrollSession.Name = "mcGridViewPayrollSession";
            this.mcGridViewPayrollSession.OptionsView.ColumnAutoWidth = false;
            this.mcGridViewPayrollSession.OptionsView.ColumnHeaderAutoHeight = DevExpress.Utils.DefaultBoolean.True;
            this.mcGridViewPayrollSession.ParentFormName = null;
            this.mcGridViewPayrollSession.ReportName = null;
            this.mcGridViewPayrollSession.session = null;
            this.mcGridViewPayrollSession.SortInfo.AddRange(new DevExpress.XtraGrid.Columns.GridColumnSortInfo[] {
            new DevExpress.XtraGrid.Columns.GridColumnSortInfo(this.colIsPayrollSpecial, DevExpress.Data.ColumnSortOrder.Ascending)});
            this.mcGridViewPayrollSession.SourceViewName = null;
            this.mcGridViewPayrollSession.ViewSubTitle = null;
            this.mcGridViewPayrollSession.ViewTitle = null;
            this.mcGridViewPayrollSession.XMLGridLayoutPath = null;
            this.mcGridViewPayrollSession.FocusedRowChanged += new DevExpress.XtraGrid.Views.Base.FocusedRowChangedEventHandler(this.mcGridViewPayrollSession_FocusedRowChanged);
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
            this.colOfficeCode.Visible = true;
            this.colOfficeCode.VisibleIndex = 0;
            this.colOfficeCode.Width = 72;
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
            this.colOfficeName.Visible = true;
            this.colOfficeName.VisibleIndex = 1;
            this.colOfficeName.Width = 352;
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
            this.colPeriod.IsVariableDisplayFormat = false;
            this.colPeriod.Name = "colPeriod";
            this.colPeriod.Visible = true;
            this.colPeriod.VisibleIndex = 2;
            this.colPeriod.Width = 113;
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
            this.colPayroll_Id.Name = "colPayroll_Id";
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
            this.colStartDate.Name = "colStartDate";
            this.colStartDate.Visible = true;
            this.colStartDate.VisibleIndex = 3;
            this.colStartDate.Width = 120;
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
            this.colEndDate.Name = "colEndDate";
            this.colEndDate.Visible = true;
            this.colEndDate.VisibleIndex = 4;
            this.colEndDate.Width = 106;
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
            this.colProcess_Flag.IsVariableDisplayFormat = false;
            this.colProcess_Flag.Name = "colProcess_Flag";
            this.colProcess_Flag.Visible = true;
            this.colProcess_Flag.VisibleIndex = 8;
            this.colProcess_Flag.Width = 100;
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
            this.colShortName.IsVariableDisplayFormat = false;
            this.colShortName.Name = "colShortName";
            this.colShortName.Width = 162;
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
            this.colIsPayrollSpecial.IsVariableDisplayFormat = false;
            this.colIsPayrollSpecial.Name = "colIsPayrollSpecial";
            this.colIsPayrollSpecial.Visible = true;
            this.colIsPayrollSpecial.VisibleIndex = 5;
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
            this.colIs1stHalf.IsVariableDisplayFormat = false;
            this.colIs1stHalf.Name = "colIs1stHalf";
            this.colIs1stHalf.Visible = true;
            this.colIs1stHalf.VisibleIndex = 6;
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
            this.colIs2ndHalf.IsVariableDisplayFormat = false;
            this.colIs2ndHalf.Name = "colIs2ndHalf";
            this.colIs2ndHalf.Visible = true;
            this.colIs2ndHalf.VisibleIndex = 7;
            // 
            // layoutControlItem1
            // 
            this.layoutControlItem1.Control = this.mcGridControlPayrollSession;
            this.layoutControlItem1.Location = new System.Drawing.Point(0, 0);
            this.layoutControlItem1.Name = "layoutControlItem1";
            this.layoutControlItem1.Size = new System.Drawing.Size(1142, 344);
            this.layoutControlItem1.TextVisible = false;
            // 
            // xctlPayrollSession
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.barDockControlLeft);
            this.Controls.Add(this.barDockControlRight);
            this.Controls.Add(this.barDockControlBottom);
            this.Controls.Add(this.barDockControlTop);
            this.Name = "xctlPayrollSession";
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
            ((System.ComponentModel.ISupportInitialize)(this.xpDataViewPayrollSessions)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.mcGridControlPayrollSession)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.mcGridViewPayrollSession)).EndInit();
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
        private DevExpress.XtraBars.BarHeaderItem barHeaderItemEarnings;
        private DevExpress.XtraBars.BarButtonItem iExpand;
        private DevExpress.XtraBars.BarButtonItem iCollapse;
        private InheritedControls.XPDataView xpDataViewPayrollSessions;
        private DevExpress.XtraLayout.LayoutControlItem layoutControlItem1;
        private DerivedClasses.McGridControl mcGridControlPayrollSession;
        private DerivedClasses.McGridView mcGridViewPayrollSession;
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
        private DevExpress.XtraBars.BarButtonItem iImportManhours;
    }
}
