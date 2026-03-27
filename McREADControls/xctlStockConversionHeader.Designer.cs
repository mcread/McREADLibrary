namespace Enterprise.Controls
{
    partial class xctlStockConversionHeader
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
            this.lookUpEditWarehouse = new DevExpress.XtraEditors.LookUpEdit();
            this.xpDataViewWarehouse1 = new Enterprise.Controls.InheritedControls.xpDataViewWarehouse();
            this.checkEditDoNotUpdateInventory = new DevExpress.XtraEditors.CheckEdit();
            this.lookUpEditIssuedBy = new DevExpress.XtraEditors.LookUpEdit();
            this.xpCollectionPersonnel = new DevExpress.Xpo.XPCollection(this.components);
            this.dateEditTransactionDate = new DevExpress.XtraEditors.DateEdit();
            this.textEditRemarks = new DevExpress.XtraEditors.TextEdit();
            this.layoutControlItem3 = new DevExpress.XtraLayout.LayoutControlItem();
            this.layoutControlItemRemarks = new DevExpress.XtraLayout.LayoutControlItem();
            this.layoutControlItemDoneBy = new DevExpress.XtraLayout.LayoutControlItem();
            this.layoutControlItemDocNo = new DevExpress.XtraLayout.LayoutControlItem();
            this.layoutControlItemTransactionDate = new DevExpress.XtraLayout.LayoutControlItem();
            this.layoutControlItemWarehouse = new DevExpress.XtraLayout.LayoutControlItem();
            this.xpCollectionIssueType = new DevExpress.Xpo.XPCollection(this.components);
            this.textEditDocNo = new Enterprise.Controls.DerivedClasses.McSearchLookUpEdit();
            this.mcSearchLookUpEdit1View = new Enterprise.Controls.DerivedClasses.McGridView();
            ((System.ComponentModel.ISupportInitialize)(this.Root)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControl)).BeginInit();
            this.layoutControl.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.lookUpEditWarehouse.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.xpDataViewWarehouse1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.checkEditDoNotUpdateInventory.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lookUpEditIssuedBy.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.xpCollectionPersonnel)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dateEditTransactionDate.Properties.CalendarTimeProperties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dateEditTransactionDate.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.textEditRemarks.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem3)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItemRemarks)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItemDoneBy)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItemDocNo)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItemTransactionDate)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItemWarehouse)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.xpCollectionIssueType)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.textEditDocNo.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.mcSearchLookUpEdit1View)).BeginInit();
            this.SuspendLayout();
            // 
            // Root
            // 
            this.Root.CustomizationFormText = "Root";
            this.Root.Items.AddRange(new DevExpress.XtraLayout.BaseLayoutItem[] {
            this.layoutControlItem3,
            this.layoutControlItemRemarks,
            this.layoutControlItemDoneBy,
            this.layoutControlItemDocNo,
            this.layoutControlItemTransactionDate});
            this.Root.OptionsItemText.TextToControlDistance = 3;
            this.Root.Size = new System.Drawing.Size(877, 88);
            // 
            // layoutControl
            // 
            this.layoutControl.Controls.Add(this.textEditRemarks);
            this.layoutControl.Controls.Add(this.dateEditTransactionDate);
            this.layoutControl.Controls.Add(this.lookUpEditIssuedBy);
            this.layoutControl.Controls.Add(this.checkEditDoNotUpdateInventory);
            this.layoutControl.Controls.Add(this.lookUpEditWarehouse);
            this.layoutControl.Controls.Add(this.textEditDocNo);
            this.layoutControl.HiddenItems.AddRange(new DevExpress.XtraLayout.BaseLayoutItem[] {
            this.layoutControlItemWarehouse});
            this.layoutControl.OptionsCustomizationForm.DesignTimeCustomizationFormPositionAndSize = new System.Drawing.Rectangle(716, 0, 650, 400);
            this.layoutControl.OptionsCustomizationForm.ShowPropertyGrid = true;
            this.layoutControl.OptionsFocus.MoveFocusRightToLeft = false;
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
            this.layoutControl.Size = new System.Drawing.Size(898, 84);
            // 
            // lookUpEditWarehouse
            // 
            this.lookUpEditWarehouse.Location = new System.Drawing.Point(122, 12);
            this.lookUpEditWarehouse.Name = "lookUpEditWarehouse";
            this.lookUpEditWarehouse.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.lookUpEditWarehouse.Properties.Columns.AddRange(new DevExpress.XtraEditors.Controls.LookUpColumnInfo[] {
            new DevExpress.XtraEditors.Controls.LookUpColumnInfo("Location", "Location", 50, DevExpress.Utils.FormatType.None, "", true, DevExpress.Utils.HorzAlignment.Near, DevExpress.Data.ColumnSortOrder.None, DevExpress.Utils.DefaultBoolean.Default)});
            this.lookUpEditWarehouse.Properties.DataSource = this.xpDataViewWarehouse1;
            this.lookUpEditWarehouse.Properties.DisplayMember = "Location";
            this.lookUpEditWarehouse.Properties.NullText = "";
            this.lookUpEditWarehouse.Properties.ValueMember = "WarehouseID";
            this.lookUpEditWarehouse.Size = new System.Drawing.Size(764, 23);
            this.lookUpEditWarehouse.StyleController = this.layoutControl;
            this.lookUpEditWarehouse.TabIndex = 12;
            this.lookUpEditWarehouse.EditValueChanged += new System.EventHandler(this.lookUpEditWarehouse_EditValueChanged);
            // 
            // xpDataViewWarehouse1
            // 
            this.xpDataViewWarehouse1.Properties.AddRange(new DevExpress.Xpo.DataViewProperty[] {
            new DevExpress.Xpo.DataViewProperty("WarehouseID", typeof(int)),
            new DevExpress.Xpo.DataViewProperty("Address", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("Location", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("LocationType", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("WarehouseID", typeof(int)),
            new DevExpress.Xpo.DataViewProperty("Address", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("Location", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("LocationType", typeof(string))});
            this.xpDataViewWarehouse1.session = null;
            this.xpDataViewWarehouse1.ViewName = null;
            this.xpDataViewWarehouse1.WhereClause = null;
            // 
            // checkEditDoNotUpdateInventory
            // 
            this.checkEditDoNotUpdateInventory.Location = new System.Drawing.Point(654, 46);
            this.checkEditDoNotUpdateInventory.Name = "checkEditDoNotUpdateInventory";
            this.checkEditDoNotUpdateInventory.Properties.Caption = "Do Not Update Inventory";
            this.checkEditDoNotUpdateInventory.Size = new System.Drawing.Size(211, 19);
            this.checkEditDoNotUpdateInventory.StyleController = this.layoutControl;
            this.checkEditDoNotUpdateInventory.TabIndex = 11;
            // 
            // lookUpEditIssuedBy
            // 
            this.lookUpEditIssuedBy.Location = new System.Drawing.Point(97, 12);
            this.lookUpEditIssuedBy.Name = "lookUpEditIssuedBy";
            this.lookUpEditIssuedBy.Properties.Appearance.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lookUpEditIssuedBy.Properties.Appearance.Options.UseFont = true;
            this.lookUpEditIssuedBy.Properties.AppearanceDropDown.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lookUpEditIssuedBy.Properties.AppearanceDropDown.Options.UseFont = true;
            this.lookUpEditIssuedBy.Properties.BestFitMode = DevExpress.XtraEditors.Controls.BestFitMode.BestFitResizePopup;
            this.lookUpEditIssuedBy.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.lookUpEditIssuedBy.Properties.Columns.AddRange(new DevExpress.XtraEditors.Controls.LookUpColumnInfo[] {
            new DevExpress.XtraEditors.Controls.LookUpColumnInfo("PersonName", "Person Name", 104, DevExpress.Utils.FormatType.None, "", true, DevExpress.Utils.HorzAlignment.Near, DevExpress.Data.ColumnSortOrder.None, DevExpress.Utils.DefaultBoolean.Default),
            new DevExpress.XtraEditors.Controls.LookUpColumnInfo("NickName", "Nick Name", 86, DevExpress.Utils.FormatType.None, "", true, DevExpress.Utils.HorzAlignment.Near, DevExpress.Data.ColumnSortOrder.None, DevExpress.Utils.DefaultBoolean.Default),
            new DevExpress.XtraEditors.Controls.LookUpColumnInfo("PersonnelId", "Personnel Id", 99, DevExpress.Utils.FormatType.Numeric, "", true, DevExpress.Utils.HorzAlignment.Far, DevExpress.Data.ColumnSortOrder.None, DevExpress.Utils.DefaultBoolean.Default)});
            this.lookUpEditIssuedBy.Properties.DataSource = this.xpCollectionPersonnel;
            this.lookUpEditIssuedBy.Properties.DisplayMember = "PersonName";
            this.lookUpEditIssuedBy.Properties.NullText = "";
            this.lookUpEditIssuedBy.Properties.ValueMember = "PersonnelId";
            this.lookUpEditIssuedBy.Size = new System.Drawing.Size(339, 30);
            this.lookUpEditIssuedBy.StyleController = this.layoutControl;
            this.lookUpEditIssuedBy.TabIndex = 10;
            this.lookUpEditIssuedBy.EditValueChanged += new System.EventHandler(this.lookUpEdit1_EditValueChanged);
            // 
            // xpCollectionPersonnel
            // 
            this.xpCollectionPersonnel.ObjectType = typeof(Enterprise.Types.GeneratedTypes.XPO.Personnel);
            // 
            // dateEditTransactionDate
            // 
            this.dateEditTransactionDate.EditValue = null;
            this.dateEditTransactionDate.Location = new System.Drawing.Point(739, 12);
            this.dateEditTransactionDate.Name = "dateEditTransactionDate";
            this.dateEditTransactionDate.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.dateEditTransactionDate.Properties.CalendarTimeProperties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton()});
            this.dateEditTransactionDate.Size = new System.Drawing.Size(126, 23);
            this.dateEditTransactionDate.StyleController = this.layoutControl;
            this.dateEditTransactionDate.TabIndex = 5;
            this.dateEditTransactionDate.EditValueChanged += new System.EventHandler(this.dateEditTransactionDate_EditValueChanged);
            // 
            // textEditRemarks
            // 
            this.textEditRemarks.Location = new System.Drawing.Point(97, 46);
            this.textEditRemarks.Name = "textEditRemarks";
            this.textEditRemarks.Properties.Appearance.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textEditRemarks.Properties.Appearance.Options.UseFont = true;
            this.textEditRemarks.Size = new System.Drawing.Size(553, 30);
            this.textEditRemarks.StyleController = this.layoutControl;
            this.textEditRemarks.TabIndex = 7;
            this.textEditRemarks.EditValueChanged += new System.EventHandler(this.textEditRemarks_EditValueChanged);
            // 
            // layoutControlItem3
            // 
            this.layoutControlItem3.Control = this.checkEditDoNotUpdateInventory;
            this.layoutControlItem3.ControlAlignment = System.Drawing.ContentAlignment.TopLeft;
            this.layoutControlItem3.CustomizationFormText = "layoutControlItem3";
            this.layoutControlItem3.Location = new System.Drawing.Point(642, 34);
            this.layoutControlItem3.Name = "layoutControlItem3";
            this.layoutControlItem3.Size = new System.Drawing.Size(215, 34);
            this.layoutControlItem3.TextSize = new System.Drawing.Size(0, 0);
            this.layoutControlItem3.TextVisible = false;
            // 
            // layoutControlItemRemarks
            // 
            this.layoutControlItemRemarks.Control = this.textEditRemarks;
            this.layoutControlItemRemarks.ControlAlignment = System.Drawing.ContentAlignment.TopLeft;
            this.layoutControlItemRemarks.CustomizationFormText = "Remarks";
            this.layoutControlItemRemarks.Location = new System.Drawing.Point(0, 34);
            this.layoutControlItemRemarks.Name = "layoutControlItemRemarks";
            this.layoutControlItemRemarks.Size = new System.Drawing.Size(642, 34);
            this.layoutControlItemRemarks.Text = "Remarks";
            this.layoutControlItemRemarks.TextSize = new System.Drawing.Size(82, 13);
            // 
            // layoutControlItemDoneBy
            // 
            this.layoutControlItemDoneBy.Control = this.lookUpEditIssuedBy;
            this.layoutControlItemDoneBy.ControlAlignment = System.Drawing.ContentAlignment.TopLeft;
            this.layoutControlItemDoneBy.CustomizationFormText = "Done By";
            this.layoutControlItemDoneBy.Location = new System.Drawing.Point(0, 0);
            this.layoutControlItemDoneBy.Name = "layoutControlItemDoneBy";
            this.layoutControlItemDoneBy.Size = new System.Drawing.Size(428, 34);
            this.layoutControlItemDoneBy.Text = "Done By";
            this.layoutControlItemDoneBy.TextSize = new System.Drawing.Size(82, 13);
            // 
            // layoutControlItemDocNo
            // 
            this.layoutControlItemDocNo.Control = this.textEditDocNo;
            this.layoutControlItemDocNo.ControlAlignment = System.Drawing.ContentAlignment.TopLeft;
            this.layoutControlItemDocNo.CustomizationFormText = "SSW No:";
            this.layoutControlItemDocNo.Location = new System.Drawing.Point(428, 0);
            this.layoutControlItemDocNo.Name = "layoutControlItemDocNo";
            this.layoutControlItemDocNo.Size = new System.Drawing.Size(214, 34);
            this.layoutControlItemDocNo.Text = "SC No:";
            this.layoutControlItemDocNo.TextSize = new System.Drawing.Size(82, 13);
            // 
            // layoutControlItemTransactionDate
            // 
            this.layoutControlItemTransactionDate.Control = this.dateEditTransactionDate;
            this.layoutControlItemTransactionDate.ControlAlignment = System.Drawing.ContentAlignment.TopLeft;
            this.layoutControlItemTransactionDate.CustomizationFormText = "Transaction Date";
            this.layoutControlItemTransactionDate.Location = new System.Drawing.Point(642, 0);
            this.layoutControlItemTransactionDate.Name = "layoutControlItemTransactionDate";
            this.layoutControlItemTransactionDate.Size = new System.Drawing.Size(215, 34);
            this.layoutControlItemTransactionDate.Text = "Transaction Date";
            this.layoutControlItemTransactionDate.TextSize = new System.Drawing.Size(82, 13);
            // 
            // layoutControlItemWarehouse
            // 
            this.layoutControlItemWarehouse.Control = this.lookUpEditWarehouse;
            this.layoutControlItemWarehouse.ControlAlignment = System.Drawing.ContentAlignment.TopLeft;
            this.layoutControlItemWarehouse.CustomizationFormText = "Warehouse Location";
            this.layoutControlItemWarehouse.Location = new System.Drawing.Point(0, 0);
            this.layoutControlItemWarehouse.Name = "layoutControlItemWarehouse";
            this.layoutControlItemWarehouse.Size = new System.Drawing.Size(662, 24);
            this.layoutControlItemWarehouse.Text = "Warehouse Location";
            this.layoutControlItemWarehouse.TextSize = new System.Drawing.Size(98, 13);
            // 
            // xpCollectionIssueType
            // 
            this.xpCollectionIssueType.BindingBehavior = DevExpress.Xpo.CollectionBindingBehavior.AllowNone;
            this.xpCollectionIssueType.ObjectType = typeof(Enterprise.Types.GeneratedTypes.XPO.StockIssuanceType);
            // 
            // textEditDocNo
            // 
            this.textEditDocNo.Location = new System.Drawing.Point(525, 12);
            this.textEditDocNo.Name = "textEditDocNo";
            this.textEditDocNo.Properties.Appearance.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textEditDocNo.Properties.Appearance.Options.UseFont = true;
            this.textEditDocNo.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.textEditDocNo.Properties.NullText = "";
            this.textEditDocNo.Properties.PopupView = this.mcSearchLookUpEdit1View;
            this.textEditDocNo.Size = new System.Drawing.Size(125, 30);
            this.textEditDocNo.StyleController = this.layoutControl;
            this.textEditDocNo.TabIndex = 4;
            this.textEditDocNo.EditValueChanged += new System.EventHandler(this.textEditDocNo_EditValueChanged);
            // 
            // mcSearchLookUpEdit1View
            // 
            this.mcSearchLookUpEdit1View.Appearance.HeaderPanel.TextOptions.Trimming = DevExpress.Utils.Trimming.Word;
            this.mcSearchLookUpEdit1View.Appearance.HeaderPanel.TextOptions.WordWrap = DevExpress.Utils.WordWrap.Wrap;
            this.mcSearchLookUpEdit1View.AppearancePrint.Row.Options.UseBorderColor = true;
            this.mcSearchLookUpEdit1View.AppearancePrint.Row.TextOptions.WordWrap = DevExpress.Utils.WordWrap.Wrap;
            this.mcSearchLookUpEdit1View.FocusRectStyle = DevExpress.XtraGrid.Views.Grid.DrawFocusRectStyle.RowFocus;
            this.mcSearchLookUpEdit1View.GridViewVisibleWidth = 0;
            this.mcSearchLookUpEdit1View.IsLandscape = false;
            this.mcSearchLookUpEdit1View.IsLayoutChanged = false;
            this.mcSearchLookUpEdit1View.Name = "mcSearchLookUpEdit1View";
            this.mcSearchLookUpEdit1View.OptionsBehavior.AutoExpandAllGroups = true;
            this.mcSearchLookUpEdit1View.OptionsLayout.Columns.StoreAppearance = true;
            this.mcSearchLookUpEdit1View.OptionsLayout.StoreAllOptions = true;
            this.mcSearchLookUpEdit1View.OptionsLayout.StoreAppearance = true;
            this.mcSearchLookUpEdit1View.OptionsLayout.StoreFormatRules = true;
            this.mcSearchLookUpEdit1View.OptionsMenu.EnableGroupRowMenu = true;
            this.mcSearchLookUpEdit1View.OptionsMenu.ShowConditionalFormattingItem = true;
            this.mcSearchLookUpEdit1View.OptionsMenu.ShowFooterItem = true;
            this.mcSearchLookUpEdit1View.OptionsMenu.ShowGroupSummaryEditorItem = true;
            this.mcSearchLookUpEdit1View.OptionsPrint.AutoWidth = false;
            this.mcSearchLookUpEdit1View.OptionsSelection.EnableAppearanceFocusedCell = false;
            this.mcSearchLookUpEdit1View.OptionsView.ColumnAutoWidth = false;
            this.mcSearchLookUpEdit1View.OptionsView.ColumnHeaderAutoHeight = DevExpress.Utils.DefaultBoolean.True;
            this.mcSearchLookUpEdit1View.OptionsView.RowAutoHeight = true;
            this.mcSearchLookUpEdit1View.OptionsView.ShowFooter = true;
            this.mcSearchLookUpEdit1View.OptionsView.ShowGroupedColumns = true;
            this.mcSearchLookUpEdit1View.OptionsView.ShowGroupPanel = false;
            this.mcSearchLookUpEdit1View.ParentFormName = null;
            this.mcSearchLookUpEdit1View.ReportName = null;
            this.mcSearchLookUpEdit1View.SourceViewName = null;
            this.mcSearchLookUpEdit1View.ViewSubTitle = null;
            this.mcSearchLookUpEdit1View.ViewTitle = null;
            this.mcSearchLookUpEdit1View.XMLGridLayoutPath = null;
            // 
            // xctlStockConversionHeader
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Name = "xctlStockConversionHeader";
            this.Size = new System.Drawing.Size(898, 84);
            this.Load += new System.EventHandler(this.xctlWholesaleToRetailHeader_Load);
            ((System.ComponentModel.ISupportInitialize)(this.Root)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControl)).EndInit();
            this.layoutControl.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.lookUpEditWarehouse.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.xpDataViewWarehouse1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.checkEditDoNotUpdateInventory.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lookUpEditIssuedBy.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.xpCollectionPersonnel)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dateEditTransactionDate.Properties.CalendarTimeProperties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dateEditTransactionDate.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.textEditRemarks.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem3)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItemRemarks)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItemDoneBy)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItemDocNo)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItemTransactionDate)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItemWarehouse)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.xpCollectionIssueType)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.textEditDocNo.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.mcSearchLookUpEdit1View)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion
        private DevExpress.XtraEditors.TextEdit textEditRemarks;
        private DevExpress.XtraEditors.LookUpEdit lookUpEditIssuedBy;
        private DevExpress.Xpo.XPCollection xpCollectionPersonnel;
        private DevExpress.Xpo.XPCollection xpCollectionIssueType;
        public DevExpress.XtraEditors.CheckEdit checkEditDoNotUpdateInventory;
        private DevExpress.XtraEditors.LookUpEdit lookUpEditWarehouse;
        private InheritedControls.xpDataViewWarehouse xpDataViewWarehouse1;
        private DevExpress.XtraLayout.LayoutControlItem layoutControlItemWarehouse;
        private DevExpress.XtraLayout.LayoutControlItem layoutControlItem3;
        private DevExpress.XtraLayout.LayoutControlItem layoutControlItemRemarks;
        private DevExpress.XtraLayout.LayoutControlItem layoutControlItemDoneBy;
        private DevExpress.XtraLayout.LayoutControlItem layoutControlItemDocNo;
        private DevExpress.XtraLayout.LayoutControlItem layoutControlItemTransactionDate;
        public DevExpress.XtraEditors.DateEdit dateEditTransactionDate;
        private DerivedClasses.McSearchLookUpEdit textEditDocNo;
        private DerivedClasses.McGridView mcSearchLookUpEdit1View;
    }
}
