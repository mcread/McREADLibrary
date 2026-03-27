namespace Enterprise.Controls.Payroll
{
    partial class xctlEarnings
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(xctlEarnings));
            DevExpress.Utils.SuperToolTip superToolTip1 = new DevExpress.Utils.SuperToolTip();
            DevExpress.Utils.ToolTipTitleItem toolTipTitleItem1 = new DevExpress.Utils.ToolTipTitleItem();
            DevExpress.Utils.SuperToolTip superToolTip2 = new DevExpress.Utils.SuperToolTip();
            DevExpress.Utils.ToolTipTitleItem toolTipTitleItem2 = new DevExpress.Utils.ToolTipTitleItem();
            this.barManager1 = new DevExpress.XtraBars.BarManager(this.components);
            this.bar1 = new DevExpress.XtraBars.Bar();
            this.barHeaderItemEarnings = new DevExpress.XtraBars.BarHeaderItem();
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
            this.xpDataViewIncome = new Enterprise.Controls.InheritedControls.XPDataView();
            this.mcGridViewEarnings = new Enterprise.Controls.DerivedClasses.McGridView();
            this.colAmount = new Enterprise.Controls.DerivedClasses.McGridColumn();
            this.colEmployee_Id = new Enterprise.Controls.DerivedClasses.McGridColumn();
            this.colIncome_Id = new Enterprise.Controls.DerivedClasses.McGridColumn();
            this.colIsSuspended = new Enterprise.Controls.DerivedClasses.McGridColumn();
            this.colPayroll_Id = new Enterprise.Controls.DerivedClasses.McGridColumn();
            this.colIs1stHalfDeduction = new Enterprise.Controls.DerivedClasses.McGridColumn();
            this.colIs2ndHalfDeduction = new Enterprise.Controls.DerivedClasses.McGridColumn();
            this.colRecord_Id = new Enterprise.Controls.DerivedClasses.McGridColumn();
            this.layoutControlItem1 = new DevExpress.XtraLayout.LayoutControlItem();
            ((System.ComponentModel.ISupportInitialize)(this.Root)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControl)).BeginInit();
            this.layoutControl.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.barManager1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.mcGridControlEarnings)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.xpDataViewIncome)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.mcGridViewEarnings)).BeginInit();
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
            this.barHeaderItemEarnings,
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
            new DevExpress.XtraBars.LinkPersistInfo(this.barHeaderItemEarnings),
            new DevExpress.XtraBars.LinkPersistInfo(this.iNew),
            new DevExpress.XtraBars.LinkPersistInfo(this.iEdit),
            new DevExpress.XtraBars.LinkPersistInfo(this.iRemove),
            new DevExpress.XtraBars.LinkPersistInfo(this.iStopResume),
            new DevExpress.XtraBars.LinkPersistInfo(this.iExpand),
            new DevExpress.XtraBars.LinkPersistInfo(this.iCollapse)});
            this.bar1.Text = "Tools";
            // 
            // barHeaderItemEarnings
            // 
            this.barHeaderItemEarnings.Caption = "Earnings";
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
            this.iExpand.ImageOptions.Image = global::Enterprise.Controls.Properties.Resources.printsortdesc_16x162;
            this.iExpand.ImageOptions.LargeImage = global::Enterprise.Controls.Properties.Resources.printsortdesc_32x322;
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
            this.iCollapse.ImageOptions.Image = global::Enterprise.Controls.Properties.Resources.printsortasc_16x162;
            this.iCollapse.ImageOptions.LargeImage = global::Enterprise.Controls.Properties.Resources.printsortasc_32x322;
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
            this.mcGridControlEarnings.DataSource = this.xpDataViewIncome;
            this.mcGridControlEarnings.GridViewWidth = 0;
            this.mcGridControlEarnings.Location = new System.Drawing.Point(12, 12);
            this.mcGridControlEarnings.MainView = this.mcGridViewEarnings;
            this.mcGridControlEarnings.MenuManager = this.barManager1;
            this.mcGridControlEarnings.Name = "mcGridControlEarnings";
            this.mcGridControlEarnings.ParentFormName = null;
            this.mcGridControlEarnings.session = null;
            this.mcGridControlEarnings.Size = new System.Drawing.Size(1138, 336);
            this.mcGridControlEarnings.TabIndex = 4;
            this.mcGridControlEarnings.ViewCollection.AddRange(new DevExpress.XtraGrid.Views.Base.BaseView[] {
            this.mcGridViewEarnings});
            // 
            // xpDataViewIncome
            // 
            this.xpDataViewIncome.Properties.AddRange(new DevExpress.Xpo.DataViewProperty[] {
            new DevExpress.Xpo.DataViewProperty("Employee_Id", typeof(int)),
            new DevExpress.Xpo.DataViewProperty("EmployeeName", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("Description", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("Amount", typeof(decimal)),
            new DevExpress.Xpo.DataViewProperty("IsSuspended", typeof(bool)),
            new DevExpress.Xpo.DataViewProperty("Payroll_Id", typeof(int)),
            new DevExpress.Xpo.DataViewProperty("Income_Id", typeof(string))});
            this.xpDataViewIncome.session = null;
            this.xpDataViewIncome.ViewName = "IncomeView";
            this.xpDataViewIncome.WhereClause = null;
            // 
            // mcGridViewEarnings
            // 
            this.mcGridViewEarnings.Appearance.HeaderPanel.Options.UseTextOptions = true;
            this.mcGridViewEarnings.Appearance.HeaderPanel.TextOptions.Trimming = DevExpress.Utils.Trimming.Word;
            this.mcGridViewEarnings.Appearance.HeaderPanel.TextOptions.WordWrap = DevExpress.Utils.WordWrap.Wrap;
            this.mcGridViewEarnings.Columns.AddRange(new DevExpress.XtraGrid.Columns.GridColumn[] {
            this.colAmount,
            this.colEmployee_Id,
            this.colIncome_Id,
            this.colIsSuspended,
            this.colPayroll_Id,
            this.colIs1stHalfDeduction,
            this.colIs2ndHalfDeduction,
            this.colRecord_Id});
            this.mcGridViewEarnings.GridControl = this.mcGridControlEarnings;
            this.mcGridViewEarnings.GridViewVisibleWidth = 0;
            this.mcGridViewEarnings.IsLandscape = false;
            this.mcGridViewEarnings.IsLayoutChanged = false;
            this.mcGridViewEarnings.Name = "mcGridViewEarnings";
            this.mcGridViewEarnings.OptionsView.ColumnAutoWidth = false;
            this.mcGridViewEarnings.OptionsView.ColumnHeaderAutoHeight = DevExpress.Utils.DefaultBoolean.True;
            this.mcGridViewEarnings.ParentFormName = null;
            this.mcGridViewEarnings.ReportName = null;
            this.mcGridViewEarnings.session = null;
            this.mcGridViewEarnings.SourceViewName = null;
            this.mcGridViewEarnings.ViewSubTitle = null;
            this.mcGridViewEarnings.ViewTitle = null;
            this.mcGridViewEarnings.XMLGridLayoutPath = null;
            this.mcGridViewEarnings.FocusedRowChanged += new DevExpress.XtraGrid.Views.Base.FocusedRowChangedEventHandler(this.mcGridViewEarnings_FocusedRowChanged);
            // 
            // colAmount
            // 
            this.colAmount.AccessRoleIds = null;
            this.colAmount.ColumnWidthRate = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.colAmount.FieldName = "Amount";
            this.colAmount.IsVariableDisplayFormat = false;
            this.colAmount.MinWidth = 25;
            this.colAmount.Name = "colAmount";
            this.colAmount.Visible = true;
            this.colAmount.VisibleIndex = 1;
            this.colAmount.Width = 111;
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
            this.colEmployee_Id.VisibleIndex = 2;
            this.colEmployee_Id.Width = 127;
            // 
            // colIncome_Id
            // 
            this.colIncome_Id.AccessRoleIds = null;
            this.colIncome_Id.ColumnWidthRate = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.colIncome_Id.FieldName = "Income_Id";
            this.colIncome_Id.IsVariableDisplayFormat = false;
            this.colIncome_Id.MinWidth = 25;
            this.colIncome_Id.Name = "colIncome_Id";
            this.colIncome_Id.Visible = true;
            this.colIncome_Id.VisibleIndex = 0;
            this.colIncome_Id.Width = 146;
            // 
            // colIsSuspended
            // 
            this.colIsSuspended.AccessRoleIds = null;
            this.colIsSuspended.ColumnWidthRate = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.colIsSuspended.FieldName = "IsSuspended";
            this.colIsSuspended.IsVariableDisplayFormat = false;
            this.colIsSuspended.MinWidth = 25;
            this.colIsSuspended.Name = "colIsSuspended";
            this.colIsSuspended.Width = 94;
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
            this.colPayroll_Id.VisibleIndex = 3;
            this.colPayroll_Id.Width = 118;
            // 
            // colIs1stHalfDeduction
            // 
            this.colIs1stHalfDeduction.AccessRoleIds = null;
            this.colIs1stHalfDeduction.ColumnWidthRate = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.colIs1stHalfDeduction.FieldName = "Is1stHalfDeduction";
            this.colIs1stHalfDeduction.IsVariableDisplayFormat = false;
            this.colIs1stHalfDeduction.MinWidth = 25;
            this.colIs1stHalfDeduction.Name = "colIs1stHalfDeduction";
            this.colIs1stHalfDeduction.Width = 94;
            // 
            // colIs2ndHalfDeduction
            // 
            this.colIs2ndHalfDeduction.AccessRoleIds = null;
            this.colIs2ndHalfDeduction.ColumnWidthRate = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.colIs2ndHalfDeduction.FieldName = "Is2ndHalfDeduction";
            this.colIs2ndHalfDeduction.IsVariableDisplayFormat = false;
            this.colIs2ndHalfDeduction.MinWidth = 25;
            this.colIs2ndHalfDeduction.Name = "colIs2ndHalfDeduction";
            this.colIs2ndHalfDeduction.Width = 94;
            // 
            // colRecord_Id
            // 
            this.colRecord_Id.AccessRoleIds = null;
            this.colRecord_Id.ColumnWidthRate = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.colRecord_Id.FieldName = "Record_Id";
            this.colRecord_Id.IsVariableDisplayFormat = false;
            this.colRecord_Id.MinWidth = 25;
            this.colRecord_Id.Name = "colRecord_Id";
            this.colRecord_Id.Width = 94;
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
            // xctlEarnings
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.barDockControlLeft);
            this.Controls.Add(this.barDockControlRight);
            this.Controls.Add(this.barDockControlBottom);
            this.Controls.Add(this.barDockControlTop);
            this.Name = "xctlEarnings";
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
            ((System.ComponentModel.ISupportInitialize)(this.xpDataViewIncome)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.mcGridViewEarnings)).EndInit();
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
        private DerivedClasses.McGridView mcGridViewEarnings;
        private DevExpress.XtraBars.BarHeaderItem barHeaderItemEarnings;
        private DerivedClasses.McGridColumn colAmount;
        private DerivedClasses.McGridColumn colEmployee_Id;
        private DerivedClasses.McGridColumn colIncome_Id;
        private DerivedClasses.McGridColumn colIsSuspended;
        private DerivedClasses.McGridColumn colPayroll_Id;
        private DerivedClasses.McGridColumn colIs1stHalfDeduction;
        private DerivedClasses.McGridColumn colIs2ndHalfDeduction;
        private DerivedClasses.McGridColumn colRecord_Id;
        public InheritedControls.XPDataView xpDataViewIncome;
        private DevExpress.XtraBars.BarButtonItem iExpand;
        private DevExpress.XtraBars.BarButtonItem iCollapse;
    }
}
