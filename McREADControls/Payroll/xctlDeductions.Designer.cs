namespace Enterprise.Controls.Payroll
{
    partial class xctlDeductions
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(xctlDeductions));
            DevExpress.Utils.SuperToolTip superToolTip1 = new DevExpress.Utils.SuperToolTip();
            DevExpress.Utils.ToolTipTitleItem toolTipTitleItem1 = new DevExpress.Utils.ToolTipTitleItem();
            DevExpress.Utils.SuperToolTip superToolTip2 = new DevExpress.Utils.SuperToolTip();
            DevExpress.Utils.ToolTipTitleItem toolTipTitleItem2 = new DevExpress.Utils.ToolTipTitleItem();
            this.barManager1 = new DevExpress.XtraBars.BarManager(this.components);
            this.bar1 = new DevExpress.XtraBars.Bar();
            this.barHeaderItemDeductions = new DevExpress.XtraBars.BarHeaderItem();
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
            this.mcGridControlDeductions = new Enterprise.Controls.DerivedClasses.McGridControl();
            this.xpDataViewDeductions = new Enterprise.Controls.InheritedControls.XPDataView();
            this.mcGridViewDeductions = new Enterprise.Controls.DerivedClasses.McGridView();
            this.colEmployee_Id = new Enterprise.Controls.DerivedClasses.McGridColumn();
            this.colEmployeeName = new Enterprise.Controls.DerivedClasses.McGridColumn();
            this.colDescription = new Enterprise.Controls.DerivedClasses.McGridColumn();
            this.colAmount_Billed = new Enterprise.Controls.DerivedClasses.McGridColumn();
            this.colAmount_Deducted = new Enterprise.Controls.DerivedClasses.McGridColumn();
            this.colAmount_Balance = new Enterprise.Controls.DerivedClasses.McGridColumn();
            this.colRecord_Id = new Enterprise.Controls.DerivedClasses.McGridColumn();
            this.colIsExcluded = new Enterprise.Controls.DerivedClasses.McGridColumn();
            this.colDeduction_Id = new Enterprise.Controls.DerivedClasses.McGridColumn();
            this.colIsEditProtected = new Enterprise.Controls.DerivedClasses.McGridColumn();
            this.layoutControlItem1 = new DevExpress.XtraLayout.LayoutControlItem();
            ((System.ComponentModel.ISupportInitialize)(this.Root)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControl)).BeginInit();
            this.layoutControl.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.barManager1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.mcGridControlDeductions)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.xpDataViewDeductions)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.mcGridViewDeductions)).BeginInit();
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
            this.layoutControl.Controls.Add(this.mcGridControlDeductions);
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
            this.barHeaderItemDeductions,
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
            new DevExpress.XtraBars.LinkPersistInfo(this.barHeaderItemDeductions),
            new DevExpress.XtraBars.LinkPersistInfo(this.iNew),
            new DevExpress.XtraBars.LinkPersistInfo(this.iEdit),
            new DevExpress.XtraBars.LinkPersistInfo(this.iRemove),
            new DevExpress.XtraBars.LinkPersistInfo(this.iStopResume),
            new DevExpress.XtraBars.LinkPersistInfo(this.iExpand),
            new DevExpress.XtraBars.LinkPersistInfo(this.iCollapse)});
            this.bar1.Text = "Tools";
            // 
            // barHeaderItemDeductions
            // 
            this.barHeaderItemDeductions.Caption = "Deductions";
            this.barHeaderItemDeductions.Id = 4;
            this.barHeaderItemDeductions.Name = "barHeaderItemDeductions";
            // 
            // iNew
            // 
            this.iNew.Caption = "New";
            this.iNew.Id = 0;
            this.iNew.ImageOptions.AllowGlyphSkinning = DevExpress.Utils.DefaultBoolean.True;
            this.iNew.ImageOptions.Image = global::Enterprise.Controls.Properties.Resources.addfile_16x16;
            this.iNew.ImageOptions.LargeImage = global::Enterprise.Controls.Properties.Resources.addfile_32x32;
            this.iNew.ItemAppearance.Disabled.ForeColor = System.Drawing.Color.Black;
            this.iNew.ItemAppearance.Disabled.Options.UseForeColor = true;
            this.iNew.ItemAppearance.Normal.ForeColor = System.Drawing.Color.Black;
            this.iNew.ItemAppearance.Normal.Options.UseForeColor = true;
            this.iNew.ItemInMenuAppearance.Normal.Options.UseBorderColor = true;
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
            this.iRemove.ImageOptions.Image = global::Enterprise.Controls.Properties.Resources.removesheetrows_16x161;
            this.iRemove.ImageOptions.LargeImage = global::Enterprise.Controls.Properties.Resources.removesheetrows_32x321;
            this.iRemove.Name = "iRemove";
            this.iRemove.PaintStyle = DevExpress.XtraBars.BarItemPaintStyle.CaptionGlyph;
            this.iRemove.ItemClick += new DevExpress.XtraBars.ItemClickEventHandler(this.iRemove_ItemClick);
            // 
            // iStopResume
            // 
            this.iStopResume.Caption = "Suspend / Resume";
            this.iStopResume.Id = 3;
            this.iStopResume.ImageOptions.Image = ((System.Drawing.Image)(resources.GetObject("iStopResume.ImageOptions.Image")));
            this.iStopResume.Name = "iStopResume";
            this.iStopResume.PaintStyle = DevExpress.XtraBars.BarItemPaintStyle.CaptionGlyph;
            this.iStopResume.ItemClick += new DevExpress.XtraBars.ItemClickEventHandler(this.iStopResume_ItemClick);
            // 
            // iExpand
            // 
            this.iExpand.Caption = "Expand";
            this.iExpand.Id = 5;
            this.iExpand.ImageOptions.Image = global::Enterprise.Controls.Properties.Resources.printsortdesc_16x163;
            this.iExpand.ImageOptions.LargeImage = global::Enterprise.Controls.Properties.Resources.printsortdesc_32x323;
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
            this.iCollapse.ImageOptions.Image = global::Enterprise.Controls.Properties.Resources.printsortasc_16x163;
            this.iCollapse.ImageOptions.LargeImage = global::Enterprise.Controls.Properties.Resources.printsortasc_32x323;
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
            // mcGridControlDeductions
            // 
            this.mcGridControlDeductions.DatabaseObjectName = null;
            this.mcGridControlDeductions.DatabaseObjectType = null;
            this.mcGridControlDeductions.DataMember = null;
            this.mcGridControlDeductions.DataSource = this.xpDataViewDeductions;
            this.mcGridControlDeductions.GridViewWidth = 0;
            this.mcGridControlDeductions.Location = new System.Drawing.Point(12, 12);
            this.mcGridControlDeductions.MainView = this.mcGridViewDeductions;
            this.mcGridControlDeductions.MenuManager = this.barManager1;
            this.mcGridControlDeductions.Name = "mcGridControlDeductions";
            this.mcGridControlDeductions.ParentFormName = null;
            this.mcGridControlDeductions.session = null;
            this.mcGridControlDeductions.Size = new System.Drawing.Size(1138, 336);
            this.mcGridControlDeductions.TabIndex = 4;
            this.mcGridControlDeductions.ViewCollection.AddRange(new DevExpress.XtraGrid.Views.Base.BaseView[] {
            this.mcGridViewDeductions});
            // 
            // xpDataViewDeductions
            // 
            this.xpDataViewDeductions.Properties.AddRange(new DevExpress.Xpo.DataViewProperty[] {
            new DevExpress.Xpo.DataViewProperty("Employee_Id", typeof(int)),
            new DevExpress.Xpo.DataViewProperty("EmployeeName", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("Description", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("Amount_Billed", typeof(decimal)),
            new DevExpress.Xpo.DataViewProperty("Amount_Deducted", typeof(decimal)),
            new DevExpress.Xpo.DataViewProperty("Amount_Balance", typeof(decimal)),
            new DevExpress.Xpo.DataViewProperty("Record_Id", typeof(int)),
            new DevExpress.Xpo.DataViewProperty("IsExcluded", typeof(bool)),
            new DevExpress.Xpo.DataViewProperty("Deduction_Id", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("IsEditProtected", typeof(bool))});
            this.xpDataViewDeductions.session = null;
            this.xpDataViewDeductions.ViewName = "DeductionView";
            this.xpDataViewDeductions.WhereClause = null;
            // 
            // mcGridViewDeductions
            // 
            this.mcGridViewDeductions.Appearance.HeaderPanel.Options.UseTextOptions = true;
            this.mcGridViewDeductions.Appearance.HeaderPanel.TextOptions.Trimming = DevExpress.Utils.Trimming.Word;
            this.mcGridViewDeductions.Appearance.HeaderPanel.TextOptions.WordWrap = DevExpress.Utils.WordWrap.Wrap;
            this.mcGridViewDeductions.Columns.AddRange(new DevExpress.XtraGrid.Columns.GridColumn[] {
            this.colEmployee_Id,
            this.colEmployeeName,
            this.colDescription,
            this.colAmount_Billed,
            this.colAmount_Deducted,
            this.colAmount_Balance,
            this.colRecord_Id,
            this.colIsExcluded,
            this.colDeduction_Id,
            this.colIsEditProtected});
            this.mcGridViewDeductions.GridControl = this.mcGridControlDeductions;
            this.mcGridViewDeductions.GridViewVisibleWidth = 0;
            this.mcGridViewDeductions.IsLandscape = false;
            this.mcGridViewDeductions.IsLayoutChanged = false;
            this.mcGridViewDeductions.Name = "mcGridViewDeductions";
            this.mcGridViewDeductions.OptionsView.ColumnAutoWidth = false;
            this.mcGridViewDeductions.OptionsView.ColumnHeaderAutoHeight = DevExpress.Utils.DefaultBoolean.True;
            this.mcGridViewDeductions.ParentFormName = null;
            this.mcGridViewDeductions.ReportName = null;
            this.mcGridViewDeductions.session = null;
            this.mcGridViewDeductions.SourceViewName = null;
            this.mcGridViewDeductions.ViewSubTitle = null;
            this.mcGridViewDeductions.ViewTitle = null;
            this.mcGridViewDeductions.XMLGridLayoutPath = null;
            this.mcGridViewDeductions.FocusedRowChanged += new DevExpress.XtraGrid.Views.Base.FocusedRowChangedEventHandler(this.mcGridViewDeductions_FocusedRowChanged);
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
            this.colEmployee_Id.Width = 122;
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
            this.colEmployeeName.Width = 146;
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
            this.colDescription.VisibleIndex = 0;
            this.colDescription.Width = 204;
            // 
            // colAmount_Billed
            // 
            this.colAmount_Billed.AccessRoleIds = null;
            this.colAmount_Billed.Caption = "Amount Billed";
            this.colAmount_Billed.ColumnWidthRate = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.colAmount_Billed.FieldName = "Amount_Billed";
            this.colAmount_Billed.IsVariableDisplayFormat = false;
            this.colAmount_Billed.MinWidth = 25;
            this.colAmount_Billed.Name = "colAmount_Billed";
            this.colAmount_Billed.Visible = true;
            this.colAmount_Billed.VisibleIndex = 1;
            this.colAmount_Billed.Width = 132;
            // 
            // colAmount_Deducted
            // 
            this.colAmount_Deducted.AccessRoleIds = null;
            this.colAmount_Deducted.Caption = "Amount Deducted";
            this.colAmount_Deducted.ColumnWidthRate = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.colAmount_Deducted.FieldName = "Amount_Deducted";
            this.colAmount_Deducted.IsVariableDisplayFormat = false;
            this.colAmount_Deducted.MinWidth = 25;
            this.colAmount_Deducted.Name = "colAmount_Deducted";
            this.colAmount_Deducted.Visible = true;
            this.colAmount_Deducted.VisibleIndex = 2;
            this.colAmount_Deducted.Width = 158;
            // 
            // colAmount_Balance
            // 
            this.colAmount_Balance.AccessRoleIds = null;
            this.colAmount_Balance.Caption = "Amount Balance";
            this.colAmount_Balance.ColumnWidthRate = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.colAmount_Balance.FieldName = "Amount_Balance";
            this.colAmount_Balance.IsVariableDisplayFormat = false;
            this.colAmount_Balance.MinWidth = 25;
            this.colAmount_Balance.Name = "colAmount_Balance";
            this.colAmount_Balance.Visible = true;
            this.colAmount_Balance.VisibleIndex = 3;
            this.colAmount_Balance.Width = 155;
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
            // colIsExcluded
            // 
            this.colIsExcluded.AccessRoleIds = null;
            this.colIsExcluded.Caption = "Excluded?";
            this.colIsExcluded.ColumnWidthRate = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.colIsExcluded.FieldName = "IsExcluded";
            this.colIsExcluded.IsVariableDisplayFormat = false;
            this.colIsExcluded.MinWidth = 25;
            this.colIsExcluded.Name = "colIsExcluded";
            this.colIsExcluded.Visible = true;
            this.colIsExcluded.VisibleIndex = 4;
            this.colIsExcluded.Width = 94;
            // 
            // colDeduction_Id
            // 
            this.colDeduction_Id.AccessRoleIds = null;
            this.colDeduction_Id.Caption = "Deduction Id";
            this.colDeduction_Id.ColumnWidthRate = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.colDeduction_Id.FieldName = "Deduction_Id";
            this.colDeduction_Id.IsVariableDisplayFormat = false;
            this.colDeduction_Id.MinWidth = 25;
            this.colDeduction_Id.Name = "colDeduction_Id";
            this.colDeduction_Id.Visible = true;
            this.colDeduction_Id.VisibleIndex = 5;
            this.colDeduction_Id.Width = 96;
            // 
            // colIsEditProtected
            // 
            this.colIsEditProtected.AccessRoleIds = null;
            this.colIsEditProtected.Caption = "Protected?";
            this.colIsEditProtected.ColumnWidthRate = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.colIsEditProtected.FieldName = "IsEditProtected";
            this.colIsEditProtected.IsVariableDisplayFormat = false;
            this.colIsEditProtected.MinWidth = 25;
            this.colIsEditProtected.Name = "colIsEditProtected";
            this.colIsEditProtected.Visible = true;
            this.colIsEditProtected.VisibleIndex = 6;
            this.colIsEditProtected.Width = 94;
            // 
            // layoutControlItem1
            // 
            this.layoutControlItem1.Control = this.mcGridControlDeductions;
            this.layoutControlItem1.Location = new System.Drawing.Point(0, 0);
            this.layoutControlItem1.Name = "layoutControlItem1";
            this.layoutControlItem1.Size = new System.Drawing.Size(1142, 340);
            this.layoutControlItem1.TextSize = new System.Drawing.Size(0, 0);
            this.layoutControlItem1.TextVisible = false;
            // 
            // xctlDeductions
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.barDockControlLeft);
            this.Controls.Add(this.barDockControlRight);
            this.Controls.Add(this.barDockControlBottom);
            this.Controls.Add(this.barDockControlTop);
            this.Name = "xctlDeductions";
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
            ((System.ComponentModel.ISupportInitialize)(this.mcGridControlDeductions)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.xpDataViewDeductions)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.mcGridViewDeductions)).EndInit();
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
        private DerivedClasses.McGridControl mcGridControlDeductions;
        private DerivedClasses.McGridView mcGridViewDeductions;
        private DevExpress.XtraBars.BarHeaderItem barHeaderItemDeductions;
        public InheritedControls.XPDataView xpDataViewDeductions;
        private DerivedClasses.McGridColumn colEmployee_Id;
        private DerivedClasses.McGridColumn colEmployeeName;
        private DerivedClasses.McGridColumn colDescription;
        private DerivedClasses.McGridColumn colAmount_Billed;
        private DerivedClasses.McGridColumn colAmount_Deducted;
        private DerivedClasses.McGridColumn colAmount_Balance;
        private DerivedClasses.McGridColumn colRecord_Id;
        private DerivedClasses.McGridColumn colIsExcluded;
        private DerivedClasses.McGridColumn colDeduction_Id;
        private DerivedClasses.McGridColumn colIsEditProtected;
        private DevExpress.XtraBars.BarButtonItem iExpand;
        private DevExpress.XtraBars.BarButtonItem iCollapse;
    }
}
