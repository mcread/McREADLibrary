namespace Enterprise.Controls.Payroll
{
    partial class xctlDeductionsJournal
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(xctlDeductionsJournal));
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
            this.iPrintPreview = new DevExpress.XtraBars.BarButtonItem();
            this.iExpand = new DevExpress.XtraBars.BarButtonItem();
            this.iCollapse = new DevExpress.XtraBars.BarButtonItem();
            this.barDockControlTop = new DevExpress.XtraBars.BarDockControl();
            this.barDockControlBottom = new DevExpress.XtraBars.BarDockControl();
            this.barDockControlLeft = new DevExpress.XtraBars.BarDockControl();
            this.barDockControlRight = new DevExpress.XtraBars.BarDockControl();
            this.xpDataViewDeductionsReflected = new Enterprise.Controls.InheritedControls.XPDataView();
            this.mcPivotGridControlDeductionsJournal = new Enterprise.Controls.DerivedClasses.McPivotGridControl();
            this.layoutControlItem1 = new DevExpress.XtraLayout.LayoutControlItem();
            ((System.ComponentModel.ISupportInitialize)(this.Root)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControl)).BeginInit();
            this.layoutControl.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.barManager1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.xpDataViewDeductionsReflected)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.mcPivotGridControlDeductionsJournal)).BeginInit();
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
            this.layoutControl.Controls.Add(this.mcPivotGridControlDeductionsJournal);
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
            this.iCollapse,
            this.iPrintPreview});
            this.barManager1.MaxItemId = 8;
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
            new DevExpress.XtraBars.LinkPersistInfo(this.iPrintPreview),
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
            this.iNew.Visibility = DevExpress.XtraBars.BarItemVisibility.Never;
            // 
            // iEdit
            // 
            this.iEdit.Caption = "Edit";
            this.iEdit.Id = 1;
            this.iEdit.ImageOptions.Image = global::Enterprise.Controls.Properties.Resources.formatastable_16x16;
            this.iEdit.ImageOptions.LargeImage = global::Enterprise.Controls.Properties.Resources.formatastable_32x32;
            this.iEdit.Name = "iEdit";
            this.iEdit.PaintStyle = DevExpress.XtraBars.BarItemPaintStyle.CaptionGlyph;
            this.iEdit.Visibility = DevExpress.XtraBars.BarItemVisibility.Never;
            // 
            // iRemove
            // 
            this.iRemove.Caption = "Remove";
            this.iRemove.Id = 2;
            this.iRemove.ImageOptions.Image = global::Enterprise.Controls.Properties.Resources.removesheetrows_16x161;
            this.iRemove.ImageOptions.LargeImage = global::Enterprise.Controls.Properties.Resources.removesheetrows_32x321;
            this.iRemove.Name = "iRemove";
            this.iRemove.PaintStyle = DevExpress.XtraBars.BarItemPaintStyle.CaptionGlyph;
            this.iRemove.Visibility = DevExpress.XtraBars.BarItemVisibility.Never;
            // 
            // iStopResume
            // 
            this.iStopResume.Caption = "Suspend / Resume";
            this.iStopResume.Id = 3;
            this.iStopResume.ImageOptions.Image = ((System.Drawing.Image)(resources.GetObject("iStopResume.ImageOptions.Image")));
            this.iStopResume.Name = "iStopResume";
            this.iStopResume.PaintStyle = DevExpress.XtraBars.BarItemPaintStyle.CaptionGlyph;
            this.iStopResume.Visibility = DevExpress.XtraBars.BarItemVisibility.Never;
            // 
            // iPrintPreview
            // 
            this.iPrintPreview.Caption = "Preview";
            this.iPrintPreview.Id = 7;
            this.iPrintPreview.ImageOptions.Image = global::Enterprise.Controls.Properties.Resources.printpreview_16x16;
            this.iPrintPreview.ImageOptions.LargeImage = global::Enterprise.Controls.Properties.Resources.printpreview_32x32;
            this.iPrintPreview.Name = "iPrintPreview";
            this.iPrintPreview.PaintStyle = DevExpress.XtraBars.BarItemPaintStyle.CaptionGlyph;
            this.iPrintPreview.ItemClick += new DevExpress.XtraBars.ItemClickEventHandler(this.iPrintPreview_ItemClick);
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
            this.iExpand.Visibility = DevExpress.XtraBars.BarItemVisibility.Never;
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
            this.iCollapse.Visibility = DevExpress.XtraBars.BarItemVisibility.Never;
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
            // xpDataViewDeductionsReflected
            // 
            this.xpDataViewDeductionsReflected.Properties.AddRange(new DevExpress.Xpo.DataViewProperty[] {
            new DevExpress.Xpo.DataViewProperty("EmployeeName", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("Employee_ID", typeof(int)),
            new DevExpress.Xpo.DataViewProperty("Deduction_Id", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("Payroll_ID", typeof(int)),
            new DevExpress.Xpo.DataViewProperty("Period", typeof(System.DateTime)),
            new DevExpress.Xpo.DataViewProperty("Amount", typeof(decimal)),
            new DevExpress.Xpo.DataViewProperty("Description", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("Shortname", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("DJournal_ID", typeof(int)),
            new DevExpress.Xpo.DataViewProperty("StartDate", typeof(System.DateTime)),
            new DevExpress.Xpo.DataViewProperty("EndDate", typeof(System.DateTime))});
            this.xpDataViewDeductionsReflected.session = null;
            this.xpDataViewDeductionsReflected.ViewName = "DeductionJournalView";
            this.xpDataViewDeductionsReflected.WhereClause = null;
            // 
            // mcPivotGridControlDeductionsJournal
            // 
            this.mcPivotGridControlDeductionsJournal.Appearance.FieldHeader.Options.UseTextOptions = true;
            this.mcPivotGridControlDeductionsJournal.Appearance.FieldHeader.TextOptions.Trimming = DevExpress.Utils.Trimming.Word;
            this.mcPivotGridControlDeductionsJournal.Appearance.FieldHeader.TextOptions.WordWrap = DevExpress.Utils.WordWrap.Wrap;
            this.mcPivotGridControlDeductionsJournal.Appearance.FieldValue.Options.UseTextOptions = true;
            this.mcPivotGridControlDeductionsJournal.Appearance.FieldValue.TextOptions.Trimming = DevExpress.Utils.Trimming.Word;
            this.mcPivotGridControlDeductionsJournal.Appearance.FieldValue.TextOptions.WordWrap = DevExpress.Utils.WordWrap.Wrap;
            this.mcPivotGridControlDeductionsJournal.DataSource = this.xpDataViewDeductionsReflected;
            this.mcPivotGridControlDeductionsJournal.Location = new System.Drawing.Point(12, 12);
            this.mcPivotGridControlDeductionsJournal.Name = "mcPivotGridControlDeductionsJournal";
            this.mcPivotGridControlDeductionsJournal.OptionsBehavior.BestFitMode = ((DevExpress.XtraPivotGrid.PivotGridBestFitMode)((DevExpress.XtraPivotGrid.PivotGridBestFitMode.FieldHeader | DevExpress.XtraPivotGrid.PivotGridBestFitMode.Cell)));
            this.mcPivotGridControlDeductionsJournal.OptionsFilter.ShowCustomFunctions = DevExpress.Utils.DefaultBoolean.True;
            this.mcPivotGridControlDeductionsJournal.OptionsLayout.Columns.StoreAppearance = true;
            this.mcPivotGridControlDeductionsJournal.OptionsLayout.StoreAllOptions = true;
            this.mcPivotGridControlDeductionsJournal.OptionsLayout.StoreAppearance = true;
            this.mcPivotGridControlDeductionsJournal.OptionsLayout.StoreFormatRules = true;
            this.mcPivotGridControlDeductionsJournal.OptionsLayout.StoreLayoutOptions = true;
            this.mcPivotGridControlDeductionsJournal.OptionsMenu.EnableFormatRulesMenu = true;
            this.mcPivotGridControlDeductionsJournal.OptionsPrint.PageSettings.Landscape = true;
            this.mcPivotGridControlDeductionsJournal.OptionsPrint.PrintDataHeaders = DevExpress.Utils.DefaultBoolean.False;
            this.mcPivotGridControlDeductionsJournal.OptionsPrint.PrintFilterHeaders = DevExpress.Utils.DefaultBoolean.False;
            this.mcPivotGridControlDeductionsJournal.OptionsPrint.UsePrintAppearance = true;
            this.mcPivotGridControlDeductionsJournal.OptionsSelection.EnableAppearanceFocusedCell = true;
            this.mcPivotGridControlDeductionsJournal.OptionsView.AllowHtmlDrawFieldValues = true;
            this.mcPivotGridControlDeductionsJournal.OptionsView.AllowHtmlDrawHeaders = true;
            this.mcPivotGridControlDeductionsJournal.OptionsView.ShowCustomTotalsForSingleValues = true;
            this.mcPivotGridControlDeductionsJournal.ParentFormName = null;
            this.mcPivotGridControlDeductionsJournal.Size = new System.Drawing.Size(1138, 336);
            this.mcPivotGridControlDeductionsJournal.TabIndex = 4;
            // 
            // layoutControlItem1
            // 
            this.layoutControlItem1.Control = this.mcPivotGridControlDeductionsJournal;
            this.layoutControlItem1.Location = new System.Drawing.Point(0, 0);
            this.layoutControlItem1.Name = "layoutControlItem1";
            this.layoutControlItem1.Size = new System.Drawing.Size(1142, 340);
            this.layoutControlItem1.TextSize = new System.Drawing.Size(0, 0);
            this.layoutControlItem1.TextVisible = false;
            // 
            // xctlDeductionsJournal
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.barDockControlLeft);
            this.Controls.Add(this.barDockControlRight);
            this.Controls.Add(this.barDockControlBottom);
            this.Controls.Add(this.barDockControlTop);
            this.Name = "xctlDeductionsJournal";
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
            ((System.ComponentModel.ISupportInitialize)(this.xpDataViewDeductionsReflected)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.mcPivotGridControlDeductionsJournal)).EndInit();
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
        private DevExpress.XtraBars.BarHeaderItem barHeaderItemDeductions;
        public InheritedControls.XPDataView xpDataViewDeductionsReflected;
        private DevExpress.XtraBars.BarButtonItem iExpand;
        private DevExpress.XtraBars.BarButtonItem iCollapse;
        private DevExpress.XtraLayout.LayoutControlItem layoutControlItem1;
        private DerivedClasses.McPivotGridControl mcPivotGridControlDeductionsJournal;
        private DevExpress.XtraBars.BarButtonItem iPrintPreview;
    }
}
